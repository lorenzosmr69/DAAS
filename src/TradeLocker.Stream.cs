using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FXCommonObjects;

// TradeLocker price stream: the RSocket-over-WebSocket feed the TradeLocker web terminal uses
// (wss://bsb.tradelocker.com/rsocket for demo, bsa for live). It needs no login: each symbol is one
// REQUEST_STREAM on route "quotes.<INFO route id>.<tradableInstrumentId>" (both from the REST
// instrument list) and every tick arrives as a protobuf PAYLOAD {1: epoch ms, 2: bid, 3: ask}.
// Symbols the stream cannot serve (route error, stream down) fall back to REST polling; subscribed symbols
// that merely stay silent (closed market) are polled only every SilentPollMs as a safety net.
public sealed partial class TradeLockerConnector
{
	// "stream" (default: stream, polling as fallback), "polling", or a wss:// URL to stream from.
	public string QuoteFeed = "stream";

	private const int StreamCredit = 100;

	private long pollSlowUntil;

	private int rateLimitedPolls;

	private int rateLimitedWork;

	private double stateEveryMs = 2000.0;

	// Symbol name -> when the stream last priced it. A symbol counts as streamed (and is not polled)
	// while it got a stream price in the last minute: a wrong route gets no error, only silence.
	private readonly System.Collections.Concurrent.ConcurrentDictionary<string, DateTime> streamQuotedAt = new System.Collections.Concurrent.ConcurrentDictionary<string, DateTime>(StringComparer.Ordinal);

	private volatile bool streamUp;

	// True while the stream socket is connected (set before the first price arrives, so a closed market
	// that stays silent does not look like a dead stream).
	private volatile bool streamSocketUp;

	// Symbols the live session has subscribed and the server has not refused (route error / COMPLETE).
	private readonly System.Collections.Concurrent.ConcurrentDictionary<string, byte> streamSubscribed = new System.Collections.Concurrent.ConcurrentDictionary<string, byte>(StringComparer.Ordinal);

	// The host that delivered prices in this connection: it is the right one even when the market is quiet.
	private volatile string streamGoodUrl;

	// A subscribed symbol that stays silent (closed market) is only polled this often.
	private const int SilentPollMs = 15000;

	private int streamUrlIndex;

	private bool StreamWanted => !(QuoteFeed ?? string.Empty).Trim().Equals("polling", StringComparison.OrdinalIgnoreCase);

	private bool StreamCovers(string symbol)
	{
		return streamUp && streamQuotedAt.TryGetValue(symbol, out DateTime at) && (DateTime.UtcNow - at).TotalSeconds < 60.0;
	}

	// The stream socket is up and the symbol is subscribed without a route error, but it has been silent
	// for a minute: closed market. REST polling is only a slow safety net for it.
	private bool StreamSilent(string symbol)
	{
		return streamSocketUp && streamSubscribed.ContainsKey(symbol);
	}

	// Inner message of wrapped exceptions ("One or more errors occurred." hides the cause).
	internal static string ErrText(Exception ex)
	{
		AggregateException ae = ex as AggregateException;
		if (ae != null)
		{
			ae = ae.Flatten();
			if (ae.InnerExceptions.Count > 0)
			{
				ex = ae.InnerExceptions[0];
			}
		}
		string text = ex.GetType().Name + ": " + ex.Message;
		if (ex.InnerException != null && ex.InnerException.Message != ex.Message)
		{
			text += " (" + ex.InnerException.Message + ")";
		}
		return text;
	}

	public string QuoteSourceText
	{
		get
		{
			if (!StreamWanted)
			{
				return "polling";
			}
			int n = SymbolsList.ToArray().Count(s => s != null && (StreamCovers(s.Name) || StreamSilent(s.Name)));
			return streamSocketUp ? ("stream (" + n + " symbol" + (n == 1 ? "" : "s") + ")") : "stream down, polling";
		}
	}

	private List<string> StreamUrls()
	{
		string f = (QuoteFeed ?? string.Empty).Trim();
		if (f.StartsWith("ws", StringComparison.OrdinalIgnoreCase))
		{
			return new List<string> { f };
		}
		bool live = BaseUrl.IndexOf("://live.", StringComparison.OrdinalIgnoreCase) >= 0;
		return live ? new List<string> { "wss://bsa.tradelocker.com/rsocket", "wss://bsb.tradelocker.com/rsocket" } : new List<string> { "wss://bsb.tradelocker.com/rsocket", "wss://bsa.tradelocker.com/rsocket" };
	}

	private string StreamOrigin()
	{
		try
		{
			Uri u = new Uri(BaseUrl);
			return u.Scheme + "://" + u.Host;
		}
		catch
		{
			return "https://demo.tradelocker.com";
		}
	}

	private void StartStream(int gen)
	{
		streamUp = false;
		streamSocketUp = false;
		streamGoodUrl = null;
		streamSubscribed.Clear();
		streamQuotedAt.Clear();
		pollSlowUntil = 0L;
		stateEveryMs = 2000.0;
		if (!StreamWanted)
		{
			WriteToLog("Prices: polling (stream switched off in the session settings)");
			return;
		}
		new Thread(() => StreamLoop(gen))
		{
			IsBackground = true,
			Name = "TradeLocker stream"
		}.Start();
	}

	private void StreamLoop(int gen)
	{
		const int baseBackoffMs = 1000;
		int backoffMs = baseBackoffMs;
		int failures = 0;
		int emptySessions = 0;
		DateTime lastLog = DateTime.MinValue;
		while (gen == generation && StreamWanted)
		{
			List<string> urls = StreamUrls();
			string url = urls[streamUrlIndex % urls.Count];
			long quotes = 0;
			try
			{
				StreamSession(gen, url, ref quotes);
			}
			catch (Exception ex)
			{
				if (gen != generation)
				{
					break;
				}
				failures++;
				if ((failures <= 3 || failures % 20 == 0) && (DateTime.Now - lastLog).TotalSeconds >= 5.0)
				{
					lastLog = DateTime.Now;
					WriteToLog("price stream " + url + " dropped after " + quotes + " prices: " + ErrText(ex) + ", polling meanwhile");
				}
			}
			streamUp = false;
			streamSocketUp = false;
			streamSubscribed.Clear();
			streamQuotedAt.Clear();
			if (gen != generation)
			{
				break;
			}
			int sleepMs;
			if (quotes > 0)
			{
				// The session worked: reconnect this host quickly and start the backoff over.
				failures = 0;
				emptySessions = 0;
				backoffMs = baseBackoffMs;
				sleepMs = baseBackoffMs;
			}
			else
			{
				// Nothing came through. The other host serves the other environment, so try it, but a host
				// that delivered prices earlier is not abandoned for a single dead session.
				emptySessions++;
				if (urls.Count > 1 && (!string.Equals(url, streamGoodUrl, StringComparison.Ordinal) || emptySessions >= 3))
				{
					streamUrlIndex++;
					emptySessions = 0;
				}
				sleepMs = backoffMs;
				backoffMs = Math.Min(15000, backoffMs * 2);
			}
			for (int slept = 0; slept < sleepMs && gen == generation; slept += 250)
			{
				Thread.Sleep(250);
			}
		}
		streamUp = false;
		streamSocketUp = false;
		streamSubscribed.Clear();
	}

	// Once a minute while the stream delivers: how late the prices are (PC time minus the server's timestamp, on the
	// PC clock: the skew measured from the Date header of REST replies has whole-second resolution and would only add
	// noise, so it is used just to warn when the PC clock is clearly off).
	// TradeLocker stamps its prices to the whole second, so one price's lag is somewhere in (raw - 1000, raw]. Over a
	// minute of prices the earliest arrival after a second starts (min raw) and the latest arrival after a second ended
	// (max raw - 1000) both approach the true delay; that range is reported. Millisecond timestamps are reported as is.
	private void ReportQuoteLag(List<long> lag, bool wholeSeconds)
	{
		if (lag.Count == 0)
		{
			return;
		}
		long[] s = lag.ToArray();
		Array.Sort(s);
		string text;
		if (wholeSeconds)
		{
			long early = s[0];
			long late = s[s.Length - 1] - 1000L;
			text = late < 0L
				? string.Format(CultureInfo.InvariantCulture, "Price delay, last minute: at most {0} ms, {1} prices (server timestamps are whole seconds)", early, s.Length)
				: string.Format(CultureInfo.InvariantCulture, "Price delay, last minute: about {0}-{1} ms, {2} prices (server timestamps are whole seconds: from the earliest and latest arrival within a second)", Math.Min(early, late), Math.Max(early, late), s.Length);
		}
		else
		{
			text = string.Format(CultureInfo.InvariantCulture, "Price delay, last minute (PC time minus server time): median {0} ms, 95% {1} ms, min {2} ms, max {3} ms, {4} prices", s[s.Length / 2], s[Math.Min(s.Length - 1, s.Length * 95 / 100)], s[0], s[s.Length - 1], s.Length);
		}
		long skew = Interlocked.Read(ref clockSkewMs);
		if (Math.Abs(skew) > 1500L)
		{
			text += string.Format(CultureInfo.InvariantCulture, "; the PC clock is about {0} ms {1} the broker's, the figures are off by that much: synchronize it", Math.Abs(skew), (skew < 0L) ? "ahead of" : "behind");
		}
		WriteToLog(text);
	}

	// One socket's life; it only ends by throwing (or at shutdown). quotes counts the prices it delivered,
	// also when it throws, so the caller can tell a working host from a dead one.
	private void StreamSession(int gen, string url, ref long quotes)
	{
		using (ClientWebSocket ws = new ClientWebSocket())
		{
			ws.Options.SetRequestHeader("Origin", StreamOrigin());
			ws.Options.KeepAliveInterval = TimeSpan.Zero;
			using (CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(10.0)))
			{
				ws.ConnectAsync(new Uri(url), cts.Token).GetAwaiter().GetResult();
			}
			WsSend(ws, Setup());
			streamSocketUp = true;
			Dictionary<int, string> bySid = new Dictionary<int, string>();
			Dictionary<string, int> bySymbol = new Dictionary<string, int>(StringComparer.Ordinal);
			Dictionary<int, int> received = new Dictionary<int, int>();
			HashSet<string> refused = new HashSet<string>(StringComparer.Ordinal);
			int nextSid = 1;
			DateTime lastFrame = DateTime.Now;
			DateTime lastKeepAlive = DateTime.Now;
			DateTime lastSubscribe = DateTime.MinValue;
			DateTime firstSubscribe = DateTime.MinValue;
			List<long> lag = new List<long>();
			bool lagWholeSeconds = true;
			DateTime lagReportAt = DateTime.Now;
			byte[] buffer = new byte[64 * 1024];
			MemoryStream message = new MemoryStream();
			Task<WebSocketReceiveResult> pendingReceive = null;
			while (gen == generation && StreamWanted)
			{
				// Housekeeping between frames.
				if ((DateTime.Now - lagReportAt).TotalSeconds >= 60.0)
				{
					lagReportAt = DateTime.Now;
					ReportQuoteLag(lag, lagWholeSeconds);
					lag.Clear();
					lagWholeSeconds = true;
				}
				ScanSendCancels(ws, bySid, bySymbol, received);
				if ((DateTime.Now - lastSubscribe).TotalMilliseconds >= 1000.0)
				{
					lastSubscribe = DateTime.Now;
					foreach (GClass47 sym in SymbolsList.ToArray())
					{
						if (sym == null || bySymbol.ContainsKey(sym.Name) || refused.Contains(sym.Name) || !symbolMap.TryGetValue(sym.Name, out TlInstrument inst) || inst.InfoRoutes.Count == 0)
						{
							continue;
						}
						int sid = nextSid;
						nextSid += 2;
						WsSend(ws, RequestStream(sid, "quotes." + inst.InfoRoutes[0] + "." + inst.Id));
						bySid[sid] = sym.Name;
						bySymbol[sym.Name] = sid;
						streamSubscribed[sym.Name] = 0;
						received[sid] = 0;
						if (firstSubscribe == DateTime.MinValue)
						{
							firstSubscribe = DateTime.Now;
						}
					}
					ScanSubscribePass(ws, bySid, bySymbol, received, refused, ref nextSid, ref firstSubscribe);
				}
				if ((DateTime.Now - lastKeepAlive).TotalSeconds >= 5.0)
				{
					lastKeepAlive = DateTime.Now;
					WsSend(ws, KeepAlive(respond: true));
				}
				if ((DateTime.Now - lastFrame).TotalSeconds >= 25.0)
				{
					throw new IOException("silent for 25 s");
				}
				if (quotes == 0 && firstSubscribe != DateTime.MinValue && (DateTime.Now - firstSubscribe).TotalSeconds >= 20.0 && !string.Equals(url, streamGoodUrl, StringComparison.Ordinal))
				{
					// Only a host that never priced anything counts as wrong: on a known-good host silence is a closed market.
					throw new IOException("no prices 20 s after subscribing");
				}
				if (pendingReceive == null)
				{
					pendingReceive = ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
				}
				if (!pendingReceive.Wait(250))
				{
					continue;
				}
				WebSocketReceiveResult r = pendingReceive.GetAwaiter().GetResult();
				pendingReceive = null;
				if (r.MessageType == WebSocketMessageType.Close)
				{
					throw new IOException("closed by server" + (string.IsNullOrEmpty(r.CloseStatusDescription) ? "" : (": " + r.CloseStatusDescription)));
				}
				message.Write(buffer, 0, r.Count);
				if (!r.EndOfMessage)
				{
					continue;
				}
				byte[] m = message.ToArray();
				message.SetLength(0L);
				lastFrame = DateTime.Now;
				if (m.Length < 6)
				{
					continue;
				}
				int streamId = ((m[0] & 0x7F) << 24) | (m[1] << 16) | (m[2] << 8) | m[3];
				int type = m[4] >> 2;
				int flags = ((m[4] & 3) << 8) | m[5];
				switch (type)
				{
				case 3:
					// KEEPALIVE: answer when asked.
					if ((flags & 0x80) != 0)
					{
						WsSend(ws, KeepAlive(respond: false));
					}
					break;
				case 10:
				{
					if (!bySid.TryGetValue(streamId, out string name))
					{
						break;
					}
					int at = 6;
					if ((flags & 0x100) != 0 && m.Length >= 9)
					{
						at = 9 + ((m[6] << 16) | (m[7] << 8) | m[8]);
					}
					if (TryDecodeQuote(m, at, out double bid, out double ask, out long serverMs))
					{
						if (IsScanKey(name))
						{
							ApplyScanQuote(name, bid, ask);
						}
						else
						{
							GClass47 sym = GetSymbolByName(name);
							if (sym != null)
							{
								ApplyQuote(sym, bid, ask, -1.0, -1.0);
							}
						}
						if (quotes++ == 0)
						{
							streamGoodUrl = url;
							WriteToLog("Prices: streaming from " + url);
						}
						streamQuotedAt[name] = DateTime.UtcNow;
						streamUp = true;
						if (serverMs > 1000000000000L && lag.Count < 20000)
						{
							// PC time minus server time (see ReportQuoteLag).
							lag.Add(NowMs() - serverMs);
							lagWholeSeconds &= serverMs % 1000L == 0L;
						}
						int n = received[streamId] + 1;
						if (n >= StreamCredit / 2)
						{
							n = 0;
							WsSend(ws, RequestN(streamId, StreamCredit));
						}
						received[streamId] = n;
					}
					if ((flags & 0x40) != 0)
					{
						// COMPLETE: the server ended this stream; ask again on the next pass.
						Unsubscribed(streamId, bySid, bySymbol, received);
					}
					break;
				}
				case 11:
				{
					string text = m.Length > 10 ? Encoding.UTF8.GetString(m, 10, m.Length - 10) : string.Empty;
					if (streamId == 0)
					{
						throw new IOException("stream error: " + text);
					}
					if (bySid.TryGetValue(streamId, out string name))
					{
						refused.Add(name);
						WriteToLog(IsScanKey(name) ? ("scan: price stream refused " + name.Substring(ScanKeyPrefix.Length) + " (" + text + ")") : ("price stream refused " + name + " (" + text + "), polling it instead"));
					}
					Unsubscribed(streamId, bySid, bySymbol, received);
					break;
				}
				}
			}
			try
			{
				ws.Abort();
			}
			catch
			{
			}
		}
	}

	private void Unsubscribed(int sid, Dictionary<int, string> bySid, Dictionary<string, int> bySymbol, Dictionary<int, int> received)
	{
		if (bySid.TryGetValue(sid, out string name))
		{
			bySid.Remove(sid);
			bySymbol.Remove(name);
			received.Remove(sid);
			streamQuotedAt.TryRemove(name, out DateTime _);
			streamSubscribed.TryRemove(name, out byte _);
		}
	}

	private static void WsSend(ClientWebSocket ws, byte[] frame)
	{
		ws.SendAsync(new ArraySegment<byte>(frame), WebSocketMessageType.Binary, endOfMessage: true, CancellationToken.None).GetAwaiter().GetResult();
	}

	private static byte[] Setup()
	{
		byte[] meta = Encoding.ASCII.GetBytes("message/x.rsocket.composite-metadata.v0");
		byte[] data = Encoding.ASCII.GetBytes("application/x-protobuf");
		List<byte> b = new List<byte>
		{
			0, 0, 0, 0,
			4, 0,
			0, 1, 0, 0,
			0, 0, 0x13, 0x88,
			0, 0, 0x3A, 0x98,
			(byte)meta.Length
		};
		b.AddRange(meta);
		b.Add((byte)data.Length);
		b.AddRange(data);
		return b.ToArray();
	}

	// REQUEST_STREAM with composite metadata holding one routing entry and no data.
	private static byte[] RequestStream(int sid, string route)
	{
		byte[] r = Encoding.UTF8.GetBytes(route);
		int tagLen = 1 + r.Length;
		int metaLen = 4 + tagLen;
		List<byte> b = new List<byte>();
		b.AddRange(BE32(sid));
		b.Add(0x19);
		b.Add(0x00);
		b.AddRange(BE32(StreamCredit));
		b.Add((byte)(metaLen >> 16));
		b.Add((byte)(metaLen >> 8));
		b.Add((byte)metaLen);
		b.Add(0xFE);
		b.Add((byte)(tagLen >> 16));
		b.Add((byte)(tagLen >> 8));
		b.Add((byte)tagLen);
		b.Add((byte)r.Length);
		b.AddRange(r);
		return b.ToArray();
	}

	private static byte[] RequestN(int sid, int n)
	{
		List<byte> b = new List<byte>();
		b.AddRange(BE32(sid));
		b.Add(0x20);
		b.Add(0x00);
		b.AddRange(BE32(n));
		return b.ToArray();
	}

	private static byte[] KeepAlive(bool respond)
	{
		byte[] b = new byte[14];
		b[4] = 0x0C;
		b[5] = (byte)(respond ? 0x80 : 0x00);
		return b;
	}

	private static byte[] BE32(int v)
	{
		return new byte[4]
		{
			(byte)(v >> 24),
			(byte)(v >> 16),
			(byte)(v >> 8),
			(byte)v
		};
	}

	// Protobuf {1: varint epoch ms (server clock), 2: double bid, 3: double ask}; unknown fields are skipped.
	// serverMs is 0 when the message carries no timestamp.
	internal static bool TryDecodeQuote(byte[] m, int at, out double bid, out double ask, out long serverMs)
	{
		bid = 0.0;
		ask = 0.0;
		serverMs = 0L;
		int i = at;
		try
		{
			while (i < m.Length)
			{
				ulong key = Varint(m, ref i);
				int wire = (int)(key & 7);
				int field = (int)(key >> 3);
				switch (wire)
				{
				case 0:
				{
					ulong v = Varint(m, ref i);
					if (field == 1)
					{
						serverMs = (long)v;
					}
					break;
				}
				case 1:
					if (i + 8 > m.Length)
					{
						return false;
					}
					if (field == 2)
					{
						bid = BitConverter.ToDouble(m, i);
					}
					else if (field == 3)
					{
						ask = BitConverter.ToDouble(m, i);
					}
					i += 8;
					break;
				case 2:
					i += (int)Varint(m, ref i);
					break;
				case 5:
					i += 4;
					break;
				default:
					return false;
				}
			}
		}
		catch (IndexOutOfRangeException)
		{
			return false;
		}
		return bid > 0.0 && ask >= bid;
	}

	private static ulong Varint(byte[] m, ref int i)
	{
		ulong v = 0uL;
		int shift = 0;
		while (true)
		{
			byte x = m[i++];
			v |= (ulong)(x & 0x7F) << shift;
			if ((x & 0x80) == 0)
			{
				return v;
			}
			shift += 7;
			if (shift > 63)
			{
				throw new IndexOutOfRangeException();
			}
		}
	}
}
