using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

// Wire layer of the XTB connector (src/Xtb.cs): the private protocol of the xStation5 web platform, as captured from
// xStation 2.113.1 on 14 Dec 2026 (research/xtb/XTB-PROTOCOL.md, schemas in research/xtb/xtb-protocol.tgz).
//   login     POST https://xstation.xtb.com/signon/v2/tickets {username, password, fingerprint, rememberMe}
//             -> {loginPhase: "TGT_CREATED", ticket: "TGT-..."} plus a session cookie on .xtb.com
//   token     gRPC-web AuthService/CreateAccessToken {tgt, account {number, server}} -> JWT (refresh: no tgt, cookie)
//   calls     gRPC-web POST https://ipax.xtb.com/<package>.<Service>/<Method>, "authorization: Bearer <JWT>",
//             body = 1 byte flag + 4 byte big endian length + protobuf; replies end with a trailer frame (flag 0x80)
// Only what the connector needs is here: a small protobuf writer / reader (no generated code, no extra library).

// ---------------------------------------------------------------- protobuf

public sealed class PbWriter
{
	private readonly MemoryStream ms = new MemoryStream();

	private void Raw(ulong v)
	{
		while (v >= 0x80)
		{
			ms.WriteByte((byte)(v | 0x80));
			v >>= 7;
		}
		ms.WriteByte((byte)v);
	}

	private void Tag(int field, int wire)
	{
		Raw((ulong)((field << 3) | wire));
	}

	// int32 / int64 / enum / bool. Zero is the proto3 default and is left out, as the platform's own client does.
	public PbWriter Int(int field, long v)
	{
		if (v != 0)
		{
			Tag(field, 0);
			Raw((ulong)v);
		}
		return this;
	}

	// double (wire type 1); zero left out like the other defaults.
	public PbWriter Double(int field, double v)
	{
		if (v != 0.0)
		{
			Tag(field, 1);
			byte[] b = BitConverter.GetBytes(v);
			ms.Write(b, 0, 8);
		}
		return this;
	}

	public PbWriter Str(int field, string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			byte[] b = Encoding.UTF8.GetBytes(s);
			Tag(field, 2);
			Raw((ulong)b.Length);
			ms.Write(b, 0, b.Length);
		}
		return this;
	}

	// A sub-message, written even when empty (an empty message still selects a oneof case).
	public PbWriter Msg(int field, PbWriter inner)
	{
		byte[] b = inner.ToArray();
		Tag(field, 2);
		Raw((ulong)b.Length);
		ms.Write(b, 0, b.Length);
		return this;
	}

	public byte[] ToArray()
	{
		return ms.ToArray();
	}
}

public sealed class PbMsg
{
	// field -> values in arrival order: ulong (varint, fixed64 bits, fixed32 bits) or byte[] (length delimited).
	private readonly Dictionary<int, List<object>> fields = new Dictionary<int, List<object>>();

	private readonly Dictionary<int, int> wires = new Dictionary<int, int>();

	public static readonly PbMsg Empty = new PbMsg();

	public static PbMsg Parse(byte[] b)
	{
		return Parse(b, 0, b?.Length ?? 0);
	}

	public static PbMsg Parse(byte[] b, int offset, int count)
	{
		PbMsg m = new PbMsg();
		int i = offset;
		int end = offset + count;
		while (i < end)
		{
			ulong key = Varint(b, ref i, end);
			int field = (int)(key >> 3);
			int wire = (int)(key & 7);
			if (field <= 0)
			{
				throw new FormatException("protobuf: field 0");
			}
			object v;
			switch (wire)
			{
			case 0:
				v = Varint(b, ref i, end);
				break;
			case 1:
				if (i + 8 > end)
				{
					throw new FormatException("protobuf: truncated fixed64");
				}
				v = BitConverter.ToUInt64(b, i);
				i += 8;
				break;
			case 5:
				if (i + 4 > end)
				{
					throw new FormatException("protobuf: truncated fixed32");
				}
				v = (ulong)BitConverter.ToUInt32(b, i);
				i += 4;
				break;
			case 2:
			{
				ulong n = Varint(b, ref i, end);
				if (n > (ulong)(end - i))
				{
					throw new FormatException("protobuf: truncated bytes");
				}
				byte[] sub = new byte[n];
				Buffer.BlockCopy(b, i, sub, 0, (int)n);
				i += (int)n;
				v = sub;
				break;
			}
			default:
				throw new FormatException("protobuf: wire type " + wire);
			}
			if (!m.fields.TryGetValue(field, out List<object> list))
			{
				list = new List<object>();
				m.fields[field] = list;
			}
			list.Add(v);
			m.wires[field] = wire;
		}
		return m;
	}

	private static ulong Varint(byte[] b, ref int i, int end)
	{
		ulong r = 0;
		for (int shift = 0; shift < 70; shift += 7)
		{
			if (i >= end)
			{
				throw new FormatException("protobuf: truncated varint");
			}
			byte x = b[i++];
			r |= (ulong)(x & 0x7F) << shift;
			if (x < 0x80)
			{
				return r;
			}
		}
		throw new FormatException("protobuf: varint too long");
	}

	public bool Has(int field)
	{
		return fields.ContainsKey(field);
	}

	private object Last(int field)
	{
		return fields.TryGetValue(field, out List<object> l) ? l[l.Count - 1] : null;
	}

	public long Long(int field)
	{
		return Last(field) is ulong u ? (long)u : 0L;
	}

	public int Int(int field)
	{
		return (int)Long(field);
	}

	public bool Bool(int field)
	{
		return Long(field) != 0;
	}

	// double field (wire type 1).
	public double Double(int field)
	{
		return (Last(field) is ulong u && wires.TryGetValue(field, out int w) && w == 1) ? BitConverter.Int64BitsToDouble((long)u) : 0.0;
	}

	public string Str(int field)
	{
		return Last(field) is byte[] b ? Encoding.UTF8.GetString(b) : string.Empty;
	}

	public PbMsg Msg(int field)
	{
		return Last(field) is byte[] b ? Parse(b) : null;
	}

	public List<PbMsg> Msgs(int field)
	{
		List<PbMsg> r = new List<PbMsg>();
		if (fields.TryGetValue(field, out List<object> l))
		{
			foreach (object o in l)
			{
				if (o is byte[] b)
				{
					r.Add(Parse(b));
				}
			}
		}
		return r;
	}

	// {value int64, scale int32} as XTB sends prices, volumes and decimals.
	public static double Scaled(PbMsg m)
	{
		if (m == null)
		{
			return 0.0;
		}
		return (double)((decimal)m.Long(1) / Pow10(m.Int(2)));
	}

	private static decimal Pow10(int scale)
	{
		decimal p = 1m;
		for (int i = 0; i < scale && i < 20; i++)
		{
			p *= 10m;
		}
		return p;
	}

	public static PbWriter ScaledWriter(double v, int scale)
	{
		decimal d = Math.Round((decimal)v * Pow10(scale), 0, MidpointRounding.AwayFromZero);
		return new PbWriter().Int(1, (long)d).Int(2, scale);
	}
}

// ---------------------------------------------------------------- gRPC-web framing

public static class GrpcWeb
{
	public static byte[] Frame(byte[] message)
	{
		byte[] b = new byte[5 + message.Length];
		int n = message.Length;
		b[1] = (byte)(n >> 24);
		b[2] = (byte)(n >> 16);
		b[3] = (byte)(n >> 8);
		b[4] = (byte)n;
		Buffer.BlockCopy(message, 0, b, 5, n);
		return b;
	}

	// "grpc-status:0\r\ngrpc-message:...\r\n" -> lower-case keys.
	public static Dictionary<string, string> ParseTrailer(byte[] b)
	{
		Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string line in Encoding.UTF8.GetString(b).Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
		{
			int c = line.IndexOf(':');
			if (c > 0)
			{
				d[line.Substring(0, c).Trim()] = Uri.UnescapeDataString(line.Substring(c + 1).Trim());
			}
		}
		return d;
	}

	// Splits a gRPC-web body that arrives in pieces into messages and the trailer.
	public sealed class Reader
	{
		private byte[] buf = new byte[0];

		public void Feed(byte[] data, int count, Action<byte[]> onMessage, Action<Dictionary<string, string>> onTrailer)
		{
			byte[] nb = new byte[buf.Length + count];
			Buffer.BlockCopy(buf, 0, nb, 0, buf.Length);
			Buffer.BlockCopy(data, 0, nb, buf.Length, count);
			buf = nb;
			int i = 0;
			while (buf.Length - i >= 5)
			{
				int n = (buf[i + 1] << 24) | (buf[i + 2] << 16) | (buf[i + 3] << 8) | buf[i + 4];
				if (n < 0 || buf.Length - i - 5 < n)
				{
					break;
				}
				byte flag = buf[i];
				byte[] payload = new byte[n];
				Buffer.BlockCopy(buf, i + 5, payload, 0, n);
				i += 5 + n;
				if ((flag & 0x80) != 0)
				{
					onTrailer?.Invoke(ParseTrailer(payload));
				}
				else
				{
					onMessage?.Invoke(payload);
				}
			}
			if (i > 0)
			{
				byte[] rest = new byte[buf.Length - i];
				Buffer.BlockCopy(buf, i, rest, 0, rest.Length);
				buf = rest;
			}
		}
	}
}

// ---------------------------------------------------------------- transport

public sealed class XtbLogin
{
	public int Http;

	public string Phase = string.Empty;

	public string Ticket = string.Empty;

	public string Error = string.Empty;
}

public sealed class XtbCall
{
	// HTTP status, 0 when no reply came back.
	public int Http;

	// gRPC status from the trailer or headers, -1 when unknown.
	public int Grpc = -1;

	public string GrpcMessage = string.Empty;

	public List<byte[]> Messages = new List<byte[]>();

	public long Ms;

	// The request did not leave this PC (connection could not be opened): certainly not executed.
	public bool NotSent;

	// Exception text when the call failed after it may have reached XTB (timeout, connection dropped).
	public string Error = string.Empty;

	public bool Ok => Http == 200 && Grpc == 0;

	public PbMsg First => Messages.Count > 0 ? PbMsg.Parse(Messages[0]) : null;
}

// The connector talks to XTB only through this, so the tests can replace XTB with a fake.
public interface IXtbTransport
{
	// Forgets cookies and connections (a fresh login follows).
	void Reset();

	XtbLogin Login(string username, string password, string fingerprint);

	// method = "pl.xtb.ipax.pub.grpc.<package>.<Service>/<Method>"; token null = no authorization header.
	XtbCall Unary(string method, byte[] request, string token, int timeoutMs);

	// Server stream: onMessage for every message, onEnd once (reason text) when it stops for any reason.
	IDisposable Stream(string method, byte[] request, string token, Action<byte[]> onMessage, Action<string> onEnd);
}

public sealed class XtbHttpTransport : IXtbTransport
{
	public string SignonUrl = "https://xstation.xtb.com/signon/v2/";

	public string ApiUrl = "https://ipax.xtb.com/";

	private const string Ua = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0 Safari/537.36";

	private HttpClient http;

	private HttpClient streamHttp;

	private readonly object sync = new object();

	public XtbHttpTransport()
	{
		Reset();
	}

	public void Reset()
	{
		lock (sync)
		{
			ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
			// Every price stream holds a connection open: the default of 2 per host would starve the orders.
			foreach (string u in new[] { ApiUrl, SignonUrl })
			{
				ServicePoint sp = ServicePointManager.FindServicePoint(new Uri(u));
				sp.ConnectionLimit = Math.Max(sp.ConnectionLimit, 64);
				sp.Expect100Continue = false;
				sp.UseNagleAlgorithm = false;
			}
			CookieContainer jar = new CookieContainer();
			try
			{
				http?.Dispose();
				streamHttp?.Dispose();
			}
			catch
			{
			}
			http = new HttpClient(new HttpClientHandler { CookieContainer = jar, UseCookies = true, AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate })
			{
				Timeout = Timeout.InfiniteTimeSpan
			};
			// Streams on their own client (same cookies): a stream never waits behind an order or the other way round.
			streamHttp = new HttpClient(new HttpClientHandler { CookieContainer = jar, UseCookies = true })
			{
				Timeout = Timeout.InfiniteTimeSpan
			};
		}
	}

	private static void Browserish(HttpRequestMessage req)
	{
		req.Headers.TryAddWithoutValidation("User-Agent", Ua);
		req.Headers.TryAddWithoutValidation("Origin", "https://xstation5.xtb.com");
		req.Headers.TryAddWithoutValidation("Referer", "https://xstation5.xtb.com/");
	}

	public XtbLogin Login(string username, string password, string fingerprint)
	{
		XtbLogin r = new XtbLogin();
		JObject body = new JObject
		{
			["username"] = username,
			["password"] = password,
			["fingerprint"] = fingerprint,
			["rememberMe"] = false
		};
		HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, SignonUrl + "tickets")
		{
			Content = new StringContent(body.ToString(Newtonsoft.Json.Formatting.None), Encoding.UTF8, "application/json")
		};
		Browserish(req);
		req.Headers.TryAddWithoutValidation("Accept", "*/*");
		req.Headers.TryAddWithoutValidation("Time-Zone", ((int)TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalMinutes).ToString(CultureInfo.InvariantCulture));
		try
		{
			using (CancellationTokenSource cts = new CancellationTokenSource(20000))
			using (HttpResponseMessage resp = http.SendAsync(req, cts.Token).GetAwaiter().GetResult())
			{
				r.Http = (int)resp.StatusCode;
				string text = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				try
				{
					JObject j = JObject.Parse(text);
					r.Phase = j.Value<string>("loginPhase") ?? string.Empty;
					r.Ticket = j.Value<string>("ticket") ?? string.Empty;
					if (!(j.Value<bool?>("success") ?? false))
					{
						r.Error = (j.Value<string>("message") ?? j.Value<string>("error") ?? j.Value<string>("code") ?? text).Trim();
					}
				}
				catch
				{
					r.Error = text.Length > 200 ? text.Substring(0, 200) : text;
				}
			}
		}
		catch (Exception ex)
		{
			r.Error = ex.GetBaseException().Message;
		}
		return r;
	}

	private HttpRequestMessage GrpcRequest(string method, byte[] request, string token)
	{
		HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, ApiUrl + method);
		ByteArrayContent content = new ByteArrayContent(GrpcWeb.Frame(request ?? new byte[0]));
		content.Headers.ContentType = new MediaTypeHeaderValue("application/grpc-web+proto");
		req.Content = content;
		Browserish(req);
		req.Headers.TryAddWithoutValidation("x-grpc-web", "1");
		req.Headers.TryAddWithoutValidation("x-user-agent", "connect-es/2.1.1");
		if (!string.IsNullOrEmpty(token))
		{
			req.Headers.TryAddWithoutValidation("authorization", "Bearer " + token);
		}
		return req;
	}

	private static void HeaderStatus(HttpResponseMessage resp, XtbCall c)
	{
		// Errors before any message come as headers ("trailers-only" reply).
		if (resp.Headers.TryGetValues("grpc-status", out IEnumerable<string> s))
		{
			foreach (string v in s)
			{
				if (int.TryParse(v, out int g))
				{
					c.Grpc = g;
				}
			}
		}
		if (resp.Headers.TryGetValues("grpc-message", out IEnumerable<string> m))
		{
			c.GrpcMessage = Uri.UnescapeDataString(string.Join(" ", m));
		}
	}

	public XtbCall Unary(string method, byte[] request, string token, int timeoutMs)
	{
		XtbCall c = new XtbCall();
		DateTime t0 = DateTime.UtcNow;
		bool sent = false;
		try
		{
			using (CancellationTokenSource cts = new CancellationTokenSource(timeoutMs))
			{
				HttpRequestMessage req = GrpcRequest(method, request, token);
				Task<HttpResponseMessage> task = http.SendAsync(req, HttpCompletionOption.ResponseContentRead, cts.Token);
				sent = true;
				using (HttpResponseMessage resp = task.GetAwaiter().GetResult())
				{
					c.Http = (int)resp.StatusCode;
					HeaderStatus(resp, c);
					byte[] body = resp.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
					new GrpcWeb.Reader().Feed(body, body.Length, m => c.Messages.Add(m), t =>
					{
						if (t.TryGetValue("grpc-status", out string gs) && int.TryParse(gs, out int g))
						{
							c.Grpc = g;
						}
						if (t.TryGetValue("grpc-message", out string gm))
						{
							c.GrpcMessage = gm;
						}
					});
				}
			}
		}
		catch (Exception ex)
		{
			Exception b = ex.GetBaseException();
			c.Error = b.Message;
			// Name resolution / connect failures happen before a byte of the request is sent.
			c.NotSent = !sent || (b is WebException we && (we.Status == WebExceptionStatus.NameResolutionFailure || we.Status == WebExceptionStatus.ConnectFailure)) || (b is System.Net.Sockets.SocketException se && (se.SocketErrorCode == System.Net.Sockets.SocketError.ConnectionRefused || se.SocketErrorCode == System.Net.Sockets.SocketError.HostNotFound || se.SocketErrorCode == System.Net.Sockets.SocketError.NetworkUnreachable));
		}
		c.Ms = (long)(DateTime.UtcNow - t0).TotalMilliseconds;
		return c;
	}

	private sealed class StreamHandle : IDisposable
	{
		public readonly CancellationTokenSource Cts = new CancellationTokenSource();

		public void Dispose()
		{
			try
			{
				Cts.Cancel();
			}
			catch
			{
			}
		}
	}

	public IDisposable Stream(string method, byte[] request, string token, Action<byte[]> onMessage, Action<string> onEnd)
	{
		StreamHandle h = new StreamHandle();
		Thread t = new Thread((ThreadStart)delegate
		{
			string why = "stream ended";
			try
			{
				HttpRequestMessage req = GrpcRequest(method, request, token);
				using (HttpResponseMessage resp = streamHttp.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, h.Cts.Token).GetAwaiter().GetResult())
				using (h.Cts.Token.Register(delegate
				{
					// A read waiting for data does not always notice the cancel: closing the response ends it.
					try
					{
						resp.Dispose();
					}
					catch
					{
					}
				}))
				{
					XtbCall hs = new XtbCall
					{
						Http = (int)resp.StatusCode
					};
					HeaderStatus(resp, hs);
					if (hs.Http != 200 || (hs.Grpc > 0))
					{
						why = "HTTP " + hs.Http + (hs.Grpc > 0 ? (" grpc " + hs.Grpc + " " + hs.GrpcMessage) : string.Empty);
						return;
					}
					using (System.IO.Stream s = resp.Content.ReadAsStreamAsync().GetAwaiter().GetResult())
					{
						GrpcWeb.Reader reader = new GrpcWeb.Reader();
						byte[] buf = new byte[16384];
						while (!h.Cts.IsCancellationRequested)
						{
							int n = s.ReadAsync(buf, 0, buf.Length, h.Cts.Token).GetAwaiter().GetResult();
							if (n <= 0)
							{
								break;
							}
							reader.Feed(buf, n, onMessage, tr =>
							{
								tr.TryGetValue("grpc-status", out string gs);
								tr.TryGetValue("grpc-message", out string gm);
								why = "stream closed by XTB (grpc " + (gs ?? "?") + (string.IsNullOrEmpty(gm) ? string.Empty : (" " + gm)) + ")";
							});
						}
					}
				}
			}
			catch (Exception ex)
			{
				why = h.Cts.IsCancellationRequested ? "closed" : ex.GetBaseException().Message;
			}
			finally
			{
				try
				{
					onEnd?.Invoke(why);
				}
				catch
				{
				}
			}
		})
		{
			IsBackground = true,
			Name = "XTB stream " + method.Substring(method.LastIndexOf('/') + 1)
		};
		t.Start();
		return h;
	}
}
