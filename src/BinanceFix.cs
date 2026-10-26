using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FXCommonObjects;
using Microsoft.Win32;

// Binance spot FIX API, Market Data session, as a price feed (session type BINANCE_FIX). Protocol: Binance's FIX API
// documentation (fix-api.md) and QuickFIX schema spot-fix-md.xml:
//   connection  tcp+tls://fix-md.binance.com:9000 (testnet fix-md.testnet.binance.vision:9000), FIX.4.4, TLS with SNI
//   logon       35=A, TargetCompID SPOT, Username(553) = API key, RawData(96) = base64 Ed25519 signature of
//               "A<SOH>SenderCompID<SOH>SPOT<SOH>MsgSeqNum<SOH>SendingTime"; ResetSeqNumFlag Y, MessageHandling 2.
//               Only Ed25519 API keys with FIX_API or FIX_API_READ_ONLY permission are accepted.
//   prices      MarketDataRequest (V) per symbol for the book ticker (MarketDepth 1, BID + OFFER): one snapshot (W),
//               then incremental refreshes (X) where NEW / CHANGE replaces that side's best price and DELETE empties it.
//   symbols     InstrumentListRequest (x) -> InstrumentList (y): quote asset, tick size (digits), lot filters.
//   sessions    Heartbeat / TestRequest; News (B) announces maintenance: a second connection is opened, subscribed,
//               and replaces the first before it is closed, so prices keep coming.
// A quote is raised once per FIX message (never with only one side updated), never crossed, and only when a price
// changed. Entries older than the symbol's last applied book update id are dropped (two connections overlap during
// maintenance). Every SenderCompID is new (random), as Binance requires it to be unique among the account's sessions.
// Orders are refused: this session type only provides prices (use it as the Fast / feed session).
public sealed partial class BinanceFixConnector : GInterface0
{
	public const string LiveServer = "fix-md.binance.com";

	public const string TestnetServer = "fix-md.testnet.binance.vision";

	private sealed class BnLink
	{
		public int No;

		public string SenderCompId;

		public NetConnection Conn;

		public readonly object SendLock = new object();

		// One SyncSubscriptions at a time (monitor, connect, scan): two would subscribe the same symbol twice.
		public readonly object SyncLock = new object();

		// Last MsgSeqNum sent (the first message, the logon, is 1).
		public int OutSeq;

		// 64-bit fields read by the monitor thread while the reader / senders write them (DAAS runs as a 32-bit process).
		private long lastRx;

		private long lastTx;

		private long testReqSent;

		public long LastRxMs
		{
			get
			{
				return Interlocked.Read(ref lastRx);
			}
			set
			{
				Interlocked.Exchange(ref lastRx, value);
			}
		}

		public long LastTxMs
		{
			get
			{
				return Interlocked.Read(ref lastTx);
			}
			set
			{
				Interlocked.Exchange(ref lastTx, value);
			}
		}

		public long TestReqSentMs
		{
			get
			{
				return Interlocked.Read(ref testReqSent);
			}
			set
			{
				Interlocked.Exchange(ref testReqSent, value);
			}
		}

		public volatile string TestReqId;

		public volatile bool LoggedOn;

		public volatile bool LogoutSent;

		public volatile bool Closed;

		public readonly ManualResetEventSlim LogonDone = new ManualResetEventSlim(false);

		public string LogonError;

		public int LogonErrorCode;

		// Binance's clock minus the PC's, measured on a logon refused for its SendingTime.
		public long? ServerOffsetMs;

		public string ClosedWhy;

		// Guarded by Subs: Binance symbol -> MDReqID of its book ticker subscription on this connection.
		public readonly Dictionary<string, string> Subs = new Dictionary<string, string>(StringComparer.Ordinal);

		public readonly Dictionary<string, string> SymbolByReq = new Dictionary<string, string>(StringComparer.Ordinal);

		// MsgSeqNum of a MarketDataRequest -> symbol and MDReqID, for a Reject's RefSeqNum(45).
		public readonly Dictionary<int, string> SymbolBySeq = new Dictionary<int, string>();

		public readonly Dictionary<int, string> ReqBySeq = new Dictionary<int, string>();

		public readonly HashSet<string> Snapshots = new HashSet<string>(StringComparer.Ordinal);

		// Send times of the last 60 s (Binance: at most 2000 messages per 60 s on a market data connection).
		public readonly Queue<long> Sent = new Queue<long>();

		public bool NewsLogged;
	}

	private sealed class BnBook
	{
		public double Bid;

		public double Ask;

		public long UpdateId = -1L;

		public double PubBid;

		public double PubAsk;

		public long CrossedLoggedMs;
	}

	internal sealed class BnInstrument
	{
		public string Symbol;

		public string Currency = string.Empty;

		public int Digits = -1;

		public double MinQty;

		public double MaxQty;

		public double QtyStep;
	}

	private sealed class BnInstrumentRequest
	{
		public readonly List<BnInstrument> Items = new List<BnInstrument>();

		public readonly ManualResetEventSlim Done = new ManualResetEventSlim(false);
	}

	// ---------------------------------------------------------------- settings

	public string Server = LiveServer;

	public int Port = 9000;

	// Off only for a local TLS proxy (stunnel), as Binance's documentation suggests for clients without TLS.
	public bool UseTls = true;

	public string ApiKey = string.Empty;

	// The Ed25519 private key as pasted (PEM, its base64 line, raw base64 or hex); stored DPAPI-encrypted.
	public string PrivateKey = string.Empty;

	public int HeartbeatSec = 10;

	// ---------------------------------------------------------------- GInterface0 state

	private readonly List<GClass36> indices = new List<GClass36>();

	private FXSymbolList symbols = new FXSymbolList();

	private List<string> log = new List<string>();

	private volatile ConnectionStatus status = ConnectionStatus.DISCONNECTED;

	public event GDelegate2 OnNewQuote;

#pragma warning disable CS0067 // a price feed has no orders to report
	public event GDelegate7 OnOrderUpdate;
#pragma warning restore CS0067

	public event GDelegate5 OnConnectionStatusChanged;

	public string SymbolsFilePath { get; set; } = string.Empty;

	public FXSymbolList SymbolsList
	{
		get
		{
			return symbols;
		}
		set
		{
			symbols = value ?? new FXSymbolList();
		}
	}

	public List<GClass36> indicesList
	{
		get
		{
			return indices;
		}
		set
		{
			indices.Clear();
			if (value != null)
			{
				indices.AddRange(value);
			}
		}
	}

	public List<string> ConnectionLog
	{
		get
		{
			return log;
		}
		set
		{
			log = value ?? new List<string>();
		}
	}

	public ConnectionStatus Status
	{
		get
		{
			return status;
		}
		set
		{
			status = value;
		}
	}

	public DateTime LastOrderSendTime { get; set; } = DateTime.MinValue;

	public bool ProcessingOrder { get; set; }

	public string Host => Server;

	// ---------------------------------------------------------------- runtime

	private const char Soh = '\u0001';

	private const int MaxStreamsPerConnection = 1000;

	private const int MessageBudget = 1800;

	private const int LogonTimeoutMs = 10000;

	private readonly object connectLock = new object();

	private readonly object reconnectLock = new object();

	private readonly object raiseLock = new object();

	private readonly object quoteLock = new object();

	private readonly object delayLock = new object();

	private volatile BnLink link;

	// The connection replacing `link` during maintenance (News), until it has its snapshots.
	private volatile BnLink spare;

	private volatile bool replacing;

	private volatile bool replaceWanted;

	private int linkSeq;

	private int generation;

	private volatile bool userDisconnected = true;

	private Timer reconnectTimer;

	private int reconnectFailures;

	private long connectedAtMs;

	private volatile bool authFailed;

	private long clockOffsetMs;

	private int reqSeq;

	private readonly ConcurrentDictionary<string, BnBook> books = new ConcurrentDictionary<string, BnBook>(StringComparer.Ordinal);

	// Binance symbol -> the session's symbol objects priced by it (copy-on-write, rebuilt when SymbolsList changes).
	private volatile Dictionary<string, GClass47[]> targets = new Dictionary<string, GClass47[]>(StringComparer.Ordinal);

	private string targetsSignature = string.Empty;

	// Symbols Binance refused (unknown, delisted): not asked for again until the next Connect.
	private readonly ConcurrentDictionary<string, string> refused = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);

	private volatile Dictionary<string, BnInstrument> catalog;

	private DateTime catalogAtUtc = DateTime.MinValue;

	private int catalogAsked;

	private readonly ConcurrentDictionary<string, BnInstrumentRequest> instrumentRequests = new ConcurrentDictionary<string, BnInstrumentRequest>(StringComparer.Ordinal);

	private readonly HashSet<string> loggedOnce = new HashSet<string>(StringComparer.Ordinal);

	private List<long> delays = new List<long>();

	private long delaysSinceMs;

	private bool orderRefusalLogged;

	private ConnectionStatus raisedStatus = ConnectionStatus.DISCONNECTED;

	public bool IsConnected => status == ConnectionStatus.CONNECTED;

	public string SessionInfo
	{
		get
		{
			BnLink l = link;
			if (l == null || status != ConnectionStatus.CONNECTED)
			{
				return "not connected";
			}
			int n;
			lock (l.Subs)
			{
				n = l.Subs.Count;
			}
			return "connection #" + l.No + " (" + l.SenderCompId + "), " + n + " book ticker stream(s)";
		}
	}

	public BinanceFixConnector()
	{
	}

	// ---------------------------------------------------------------- helpers

	public void WriteToLog(string message)
	{
		string line = DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) + " " + message;
		for (int i = 0; i < 3; i++)
		{
			try
			{
				lock (log)
				{
					log.Insert(0, line);
					if (log.Count > 5000)
					{
						log.RemoveRange(4000, log.Count - 4000);
					}
				}
				return;
			}
			catch
			{
				Thread.Sleep(1);
			}
		}
	}

	private void LogOnce(string key, string message)
	{
		lock (loggedOnce)
		{
			if (!loggedOnce.Add(key))
			{
				return;
			}
		}
		WriteToLog(message);
	}

	private void SetStatus(ConnectionStatus s)
	{
		status = s;
		RaiseStatus();
	}

	// Raises the status as it is now (not as it was when it was set): two threads changing it at once (an old connection
	// closing while its replacement takes over) still leave the session window showing the final state.
	private void RaiseStatus()
	{
		lock (raiseLock)
		{
			ConnectionStatus s = status;
			if (s == raisedStatus)
			{
				return;
			}
			raisedStatus = s;
			try
			{
				OnConnectionStatusChanged?.Invoke(this, s);
			}
			catch (Exception ex)
			{
				WriteToLog("status handler error: " + ex.Message);
			}
		}
	}

	private static long NowMs()
	{
		return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
	}

	private static string Detail(Exception ex)
	{
		if (Environment.GetEnvironmentVariable("DAAS_CONNECTOR_DEBUG") == "1")
		{
			return ex.ToString();
		}
		Exception e = ex;
		while (e.InnerException != null && (e is AggregateException || e is IOException))
		{
			e = e.InnerException;
		}
		return (e == ex) ? ex.Message : (ex.Message + " (" + e.Message + ")");
	}

	private string MaskedKey
	{
		get
		{
			string k = (ApiKey ?? string.Empty).Trim();
			return (k.Length <= 8) ? "***" : (k.Substring(0, 6) + "...");
		}
	}

	// A DAAS symbol name as Binance spells it: BTCUSDT for BTCUSDT, BTC/USDT, btc-usdt.
	internal static string BinanceName(string daasName)
	{
		StringBuilder sb = new StringBuilder();
		foreach (char c in (daasName ?? string.Empty).Trim())
		{
			if (c != '/' && c != '-' && c != '_' && c != ' ')
			{
				sb.Append(char.ToUpperInvariant(c));
			}
		}
		return sb.ToString();
	}

	// Decimals of a tick size such as "0.01000000" (2); -1 when not a positive number.
	internal static int DigitsOf(string tick)
	{
		if (!double.TryParse(tick, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) || !(v > 0.0))
		{
			return -1;
		}
		string t = (tick ?? string.Empty).Trim();
		if (t.IndexOf('e') >= 0 || t.IndexOf('E') >= 0)
		{
			t = v.ToString("0.##############", CultureInfo.InvariantCulture);
		}
		int dot = t.IndexOf('.');
		if (dot < 0)
		{
			return 0;
		}
		return t.Substring(dot + 1).TrimEnd('0').Length;
	}

	private static double Num(string s)
	{
		return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : 0.0;
	}

	// UTCTIMESTAMP (yyyyMMdd-HH:mm:ss[.fff[fff]]) as Unix milliseconds; 0 when malformed. Runs for every market data
	// message, so it parses the digits in place.
	internal static long ParseUtcMs(string s)
	{
		if (s == null || s.Length < 17 || s[8] != '-' || s[11] != ':' || s[14] != ':')
		{
			return 0L;
		}
		int y = Digits(s, 0, 4);
		int mo = Digits(s, 4, 2);
		int d = Digits(s, 6, 2);
		int h = Digits(s, 9, 2);
		int mi = Digits(s, 12, 2);
		int se = Digits(s, 15, 2);
		int ms = (s.Length >= 21 && s[17] == '.') ? Digits(s, 18, 3) : 0;
		if (y < 1970 || mo < 1 || mo > 12 || d < 1 || d > DateTime.DaysInMonth(y, mo) || h > 23 || mi > 59 || se > 60 || ms < 0)
		{
			return 0L;
		}
		long days = (long)(new DateTime(y, mo, d, 0, 0, 0, DateTimeKind.Utc) - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalDays;
		return ((days * 24L + h) * 60L + mi) * 60000L + se * 1000L + ms;
	}

	private static int Digits(string s, int start, int count)
	{
		int v = 0;
		for (int i = start; i < start + count; i++)
		{
			char c = s[i];
			if (c < '0' || c > '9')
			{
				return -1;
			}
			v = v * 10 + (c - '0');
		}
		return v;
	}

	private string SendingTime()
	{
		return DateTime.UtcNow.AddMilliseconds(Interlocked.Read(ref clockOffsetMs)).ToString("yyyyMMdd-HH:mm:ss.fff", CultureInfo.InvariantCulture);
	}

	private static readonly Random Rnd = new Random();

	private static string NewCompId()
	{
		const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
		StringBuilder sb = new StringBuilder("DS");
		lock (Rnd)
		{
			for (int i = 0; i < 6; i++)
			{
				sb.Append(chars[Rnd.Next(chars.Length)]);
			}
		}
		return sb.ToString();
	}

	private string NewReqId(string prefix, string symbol)
	{
		string id = prefix + Interlocked.Increment(ref reqSeq).ToString(CultureInfo.InvariantCulture) + "_";
		foreach (char c in symbol ?? string.Empty)
		{
			if (id.Length >= 36)
			{
				break;
			}
			if (char.IsLetterOrDigit(c) && c < 128)
			{
				id += c;
			}
		}
		return id;
	}

	// ---------------------------------------------------------------- FIX encoding

	// One complete message: header (BeginString, BodyLength, MsgType, MsgSeqNum, SenderCompID, SendingTime,
	// TargetCompID), body (fields ending with SOH) and checksum. UTF-8: Binance has symbols with non-ASCII names, and
	// BodyLength and CheckSum count bytes.
	internal static byte[] Encode(string msgType, int seq, string sender, string sendingTime, string body)
	{
		byte[] inner = Encoding.UTF8.GetBytes("35=" + msgType + Soh + "34=" + seq.ToString(CultureInfo.InvariantCulture) + Soh + "49=" + sender + Soh + "52=" + sendingTime + Soh + "56=SPOT" + Soh + body);
		byte[] head = Encoding.ASCII.GetBytes("8=FIX.4.4" + Soh + "9=" + inner.Length.ToString(CultureInfo.InvariantCulture) + Soh);
		int sum = 0;
		foreach (byte b in head)
		{
			sum += b;
		}
		foreach (byte b in inner)
		{
			sum += b;
		}
		byte[] tail = Encoding.ASCII.GetBytes("10=" + (sum % 256).ToString("000", CultureInfo.InvariantCulture) + Soh);
		byte[] msg = new byte[head.Length + inner.Length + tail.Length];
		Buffer.BlockCopy(head, 0, msg, 0, head.Length);
		Buffer.BlockCopy(inner, 0, msg, head.Length, inner.Length);
		Buffer.BlockCopy(tail, 0, msg, head.Length + inner.Length, tail.Length);
		return msg;
	}

	internal static string LogonBody(byte[] seed, string apiKey, string sender, int seq, string sendingTime, int heartbeatSec)
	{
		string payload = "A" + Soh + sender + Soh + "SPOT" + Soh + seq.ToString(CultureInfo.InvariantCulture) + Soh + sendingTime;
		string signature = Convert.ToBase64String(Ed25519.Sign(seed, Encoding.ASCII.GetBytes(payload)));
		return "95=" + signature.Length.ToString(CultureInfo.InvariantCulture) + Soh + "96=" + signature + Soh + "98=0" + Soh + "108=" + heartbeatSec.ToString(CultureInfo.InvariantCulture) + Soh + "141=Y" + Soh + "553=" + apiKey + Soh + "25035=2" + Soh;
	}

	internal static string BookTickerRequestBody(string reqId, string symbol, bool subscribe)
	{
		if (!subscribe)
		{
			return "262=" + reqId + Soh + "263=2" + Soh + "264=1" + Soh;
		}
		return "262=" + reqId + Soh + "263=1" + Soh + "264=1" + Soh + "266=Y" + Soh + "146=1" + Soh + "55=" + symbol + Soh + "267=2" + Soh + "269=0" + Soh + "269=1" + Soh;
	}

	// Sends one message on the connection; the sequence number and the write are atomic, so numbers go out in order.
	private bool Send(BnLink l, string msgType, Func<int, string, string> body, out int seq)
	{
		seq = 0;
		if (l == null || l.Closed)
		{
			return false;
		}
		try
		{
			lock (l.SendLock)
			{
				seq = l.OutSeq + 1;
				string time = SendingTime();
				byte[] bytes = Encode(msgType, seq, l.SenderCompId, time, body(seq, time));
				l.Conn.Write(bytes, 0, bytes.Length);
				l.OutSeq = seq;
				long now = NowMs();
				l.LastTxMs = now;
				l.Sent.Enqueue(now);
				while (l.Sent.Count > 0 && now - l.Sent.Peek() > 60000L)
				{
					l.Sent.Dequeue();
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			CloseLink(l, "send failed: " + Detail(ex));
			return false;
		}
	}

	private bool Send(BnLink l, string msgType, string body)
	{
		return Send(l, msgType, (int s, string t) => body, out int _);
	}

	private int SentLastMinute(BnLink l)
	{
		lock (l.SendLock)
		{
			long now = NowMs();
			while (l.Sent.Count > 0 && now - l.Sent.Peek() > 60000L)
			{
				l.Sent.Dequeue();
			}
			return l.Sent.Count;
		}
	}

	// ---------------------------------------------------------------- FIX decoding

	private static string ReadField(NetConnection c, byte[] one, StringBuilder sb)
	{
		sb.Clear();
		while (true)
		{
			c.ReadExact(one, 0, 1);
			if (one[0] == 1)
			{
				return sb.ToString();
			}
			if (sb.Length > 64)
			{
				throw new IOException("malformed FIX header from the server");
			}
			sb.Append((char)one[0]);
		}
	}

	// The fields of the next message (BeginString and BodyLength checked, the checksum verified and dropped).
	private static List<KeyValuePair<int, string>> ReadMessage(NetConnection c, byte[] one, StringBuilder sb)
	{
		string begin = ReadField(c, one, sb);
		if (begin != "8=FIX.4.4")
		{
			throw new IOException("unexpected data from the server: '" + begin + "'");
		}
		string lenField = ReadField(c, one, sb);
		if (!lenField.StartsWith("9=", StringComparison.Ordinal) || !int.TryParse(lenField.Substring(2), NumberStyles.None, CultureInfo.InvariantCulture, out int bodyLen) || bodyLen <= 0 || bodyLen > 32 * 1024 * 1024)
		{
			throw new IOException("malformed BodyLength '" + lenField + "'");
		}
		byte[] body = new byte[bodyLen + 7];
		c.ReadExact(body, 0, body.Length);
		if (body[bodyLen] != (byte)'1' || body[bodyLen + 1] != (byte)'0' || body[bodyLen + 2] != (byte)'=' || body[bodyLen + 6] != 1)
		{
			throw new IOException("malformed FIX trailer from the server");
		}
		int sum = 0;
		foreach (char ch in begin)
		{
			sum += (byte)ch;
		}
		foreach (char ch in lenField)
		{
			sum += (byte)ch;
		}
		sum += 2;
		for (int i = 0; i < bodyLen; i++)
		{
			sum += body[i];
		}
		int expected = (body[bodyLen + 3] - '0') * 100 + (body[bodyLen + 4] - '0') * 10 + (body[bodyLen + 5] - '0');
		if (sum % 256 != expected)
		{
			throw new IOException("FIX checksum mismatch");
		}
		return SplitFields(body, 0, bodyLen);
	}

	internal static List<KeyValuePair<int, string>> SplitFields(byte[] b, int offset, int count)
	{
		List<KeyValuePair<int, string>> fields = new List<KeyValuePair<int, string>>(24);
		int end = offset + count;
		int i = offset;
		while (i < end)
		{
			int tag = 0;
			int j = i;
			while (j < end && b[j] != (byte)'=')
			{
				tag = tag * 10 + (b[j] - '0');
				j++;
			}
			int k = j + 1;
			while (k < end && b[k] != 1)
			{
				k++;
			}
			if (j < end)
			{
				fields.Add(new KeyValuePair<int, string>(tag, Encoding.UTF8.GetString(b, j + 1, Math.Max(k - j - 1, 0))));
			}
			i = k + 1;
		}
		return fields;
	}

	private static string Get(List<KeyValuePair<int, string>> f, int tag)
	{
		for (int i = 0; i < f.Count; i++)
		{
			if (f[i].Key == tag)
			{
				return f[i].Value;
			}
		}
		return null;
	}

	// ---------------------------------------------------------------- connections

	private byte[] Seed(out string why)
	{
		return Ed25519.ParsePrivateKey(PrivateKey, out why);
	}

	// Opens a connection and logs on. Null (with why) when that failed; refusedCredentials when Binance refused the
	// key (wrong key, signature, permissions or IP).
	private BnLink OpenLink(int gen, out string why, out bool refusedCredentials)
	{
		refusedCredentials = false;
		byte[] seed = Seed(out why);
		if (seed == null)
		{
			refusedCredentials = true;
			why = "private key: " + why;
			return null;
		}
		if ((ApiKey ?? string.Empty).Trim().Length == 0)
		{
			refusedCredentials = true;
			why = "no API key";
			return null;
		}
		for (int attempt = 0; attempt < 2; attempt++)
		{
			BnLink l = new BnLink
			{
				No = Interlocked.Increment(ref linkSeq),
				SenderCompId = NewCompId()
			};
			try
			{
				l.Conn = new NetConnection(Server.Trim(), Port, UseTls, 10000);
			}
			catch (Exception ex)
			{
				why = "cannot reach " + Server + ":" + Port + ": " + Detail(ex);
				return null;
			}
			l.LastRxMs = l.LastTxMs = NowMs();
			l.Conn.SetTimeout(Math.Max(HeartbeatSec, 5) * 3000 + 5000);
			new Thread(() => ReadLoop(l, gen))
			{
				IsBackground = true,
				Name = "Binance FIX reader #" + l.No
			}.Start();
			string key = ApiKey.Trim();
			int hb = Math.Min(Math.Max(HeartbeatSec, 5), 60);
			if (!Send(l, "A", (int s, string t) => LogonBody(seed, key, l.SenderCompId, s, t, hb), out int _))
			{
				why = "logon not sent: " + (l.ClosedWhy ?? "connection closed");
				CloseLink(l, null);
				return null;
			}
			if (!l.LogonDone.Wait(LogonTimeoutMs))
			{
				why = "no logon reply within " + (LogonTimeoutMs / 1000) + " s";
				CloseLink(l, null);
				return null;
			}
			if (l.LoggedOn)
			{
				return l;
			}
			CloseLink(l, null);
			why = l.LogonError ?? l.ClosedWhy ?? "logon refused";
			if (l.LogonErrorCode == -1021 && l.ServerOffsetMs.HasValue && attempt == 0)
			{
				long off = l.ServerOffsetMs.Value;
				Interlocked.Exchange(ref clockOffsetMs, off);
				WriteToLog("The PC clock is " + (Math.Abs(off) / 1000.0).ToString("0.0", CultureInfo.InvariantCulture) + " s " + (off < 0 ? "ahead of" : "behind") + " Binance's: logging on again with corrected times. Synchronize the PC clock (Windows time settings): price delays are measured with it.");
				continue;
			}
			refusedCredentials = l.LogonErrorCode == -2015 || l.LogonErrorCode == -1022 || l.LogonErrorCode == -2014 || l.LogonErrorCode == -1002;
			why += Hint(l.LogonErrorCode);
			return null;
		}
		return null;
	}

	private string Hint(int code)
	{
		switch (code)
		{
		case -2015:
			return " (check the API key, that it is an Ed25519 key with the FIX_API or FIX_API_READ_ONLY permission, its IP restriction, and live vs testnet server)";
		case -1022:
		{
			byte[] seed = Seed(out string _);
			return " (the private key does not belong to this API key" + (seed != null ? ("; its public key is " + Ed25519.PublicKeyPemBody(seed)) : string.Empty) + ")";
		}
		default:
			return string.Empty;
		}
	}

	private void CloseLink(BnLink l, string why)
	{
		if (l == null)
		{
			return;
		}
		lock (l)
		{
			if (l.Closed)
			{
				return;
			}
			l.Closed = true;
			l.ClosedWhy = why;
		}
		try
		{
			l.Conn?.Dispose();
		}
		catch
		{
		}
		l.LogonDone.Set();
	}

	// Logout, then the connection is closed when Binance answers (or after waitMs).
	private void LogoutLink(BnLink l, int waitMs)
	{
		if (l == null || l.Closed)
		{
			return;
		}
		l.LogoutSent = true;
		Send(l, "5", string.Empty);
		Task.Run(delegate
		{
			WaitUntil(waitMs, () => l.Closed);
			CloseLink(l, null);
		});
	}

	private static void WaitUntil(int ms, Func<bool> done)
	{
		System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
		while (sw.ElapsedMilliseconds < ms && !done())
		{
			Thread.Sleep(20);
		}
	}

	private void ReadLoop(BnLink l, int gen)
	{
		string why = null;
		byte[] one = new byte[1];
		StringBuilder sb = new StringBuilder();
		try
		{
			while (!l.Closed)
			{
				List<KeyValuePair<int, string>> f = ReadMessage(l.Conn, one, sb);
				l.LastRxMs = NowMs();
				try
				{
					Handle(l, gen, f);
				}
				catch (Exception ex)
				{
					WriteToLog("message handling error: " + Detail(ex));
				}
			}
		}
		catch (Exception ex)
		{
			if (!l.Closed)
			{
				why = (ex is EndOfStreamException) ? "connection closed by Binance" : Detail(ex);
			}
		}
		CloseLink(l, why);
		LinkEnded(l, gen, l.ClosedWhy ?? why);
	}

	private void Handle(BnLink l, int gen, List<KeyValuePair<int, string>> f)
	{
		string type = Get(f, 35) ?? string.Empty;
		switch (type)
		{
		case "W":
		case "X":
			OnMarketData(l, f, type == "W");
			break;
		case "0":
		{
			string id = Get(f, 112);
			if (id != null && id == l.TestReqId)
			{
				l.TestReqId = null;
			}
			break;
		}
		case "1":
		{
			string id = Get(f, 112) ?? string.Empty;
			Send(l, "0", "112=" + id + Soh);
			break;
		}
		case "A":
			l.LoggedOn = true;
			l.LogonDone.Set();
			break;
		case "3":
			OnReject(l, f);
			break;
		case "5":
		{
			string text = Get(f, 58) ?? string.Empty;
			if (!l.LoggedOn)
			{
				if (l.LogonError == null)
				{
					l.LogonError = "logon refused: " + (text.Length > 0 ? text : "logout");
				}
				l.LogonDone.Set();
			}
			else if (!l.LogoutSent)
			{
				WriteToLog("Connection #" + l.No + ": Binance logged out" + (text.Length > 0 ? (": " + text) : string.Empty));
				l.LogoutSent = true;
				Send(l, "5", string.Empty);
			}
			CloseLink(l, "logged out" + (text.Length > 0 ? (": " + text) : string.Empty));
			break;
		}
		case "B":
		{
			string headline = Get(f, 148) ?? string.Empty;
			if (!l.NewsLogged)
			{
				l.NewsLogged = true;
				WriteToLog("Connection #" + l.No + ": Binance maintenance: " + headline);
			}
			if (l == link)
			{
				replaceWanted = true;
			}
			break;
		}
		case "Y":
		{
			string req = Get(f, 262) ?? string.Empty;
			string text = Get(f, 58) ?? "refused";
			string sym = SymbolOfReq(l, req);
			if (sym != null)
			{
				Refuse(l, sym, req, "subscription refused (" + (Get(f, 25016) ?? Get(f, 281) ?? "?") + "): " + text);
			}
			else
			{
				WriteToLog("Market data request " + req + " refused: " + text);
			}
			break;
		}
		case "y":
			OnInstrumentList(f);
			break;
		}
	}

	private void OnReject(BnLink l, List<KeyValuePair<int, string>> f)
	{
		string text = Get(f, 58) ?? "rejected";
		int.TryParse(Get(f, 25016), NumberStyles.Integer, CultureInfo.InvariantCulture, out int code);
		if (!l.LoggedOn)
		{
			l.LogonError = "logon refused: " + text + (code != 0 ? (" (" + code.ToString(CultureInfo.InvariantCulture) + ")") : string.Empty);
			l.LogonErrorCode = code;
			long server = ParseUtcMs(Get(f, 52));
			if (server > 0L)
			{
				l.ServerOffsetMs = server - NowMs();
			}
			l.LogonDone.Set();
			return;
		}
		string sym = null;
		string req = null;
		if (int.TryParse(Get(f, 45), NumberStyles.Integer, CultureInfo.InvariantCulture, out int refSeq))
		{
			lock (l.Subs)
			{
				if (l.SymbolBySeq.TryGetValue(refSeq, out sym))
				{
					l.ReqBySeq.TryGetValue(refSeq, out req);
				}
			}
		}
		if (sym != null)
		{
			Refuse(l, sym, req, text);
		}
		else
		{
			WriteToLog("Binance rejected message " + (Get(f, 45) ?? "?") + " (" + (Get(f, 372) ?? "?") + "): " + text);
		}
	}

	// A refused subscription request: the symbol gets no prices until the next Connect. Only when req is the symbol's
	// current subscription on this connection (a refusal of an older request must not cancel a working one).
	private void Refuse(BnLink l, string sym, string req, string text)
	{
		lock (l.Subs)
		{
			if (!l.Subs.TryGetValue(sym, out string current) || (req != null && current != req))
			{
				WriteToLog(sym + ": an older subscription request was refused (" + text + "), the current one is kept");
				return;
			}
			l.Subs.Remove(sym);
			l.SymbolByReq.Remove(current);
		}
		refused[sym] = text;
		WriteToLog(sym + ": no prices, Binance refused it: " + text + (catalog != null && !catalog.ContainsKey(sym) ? " (not a Binance spot symbol)" : string.Empty));
	}

	private string SymbolOfReq(BnLink l, string req)
	{
		if (string.IsNullOrEmpty(req))
		{
			return null;
		}
		lock (l.Subs)
		{
			if (l.SymbolByReq.TryGetValue(req, out string sym))
			{
				return sym;
			}
			int cut = req.LastIndexOf('_');
			if (cut > 0 && l.SymbolByReq.TryGetValue(req.Substring(0, cut), out sym))
			{
				return sym;
			}
		}
		return null;
	}

	// The primary connection ended: report the session broken and reconnect, unless a replacement (maintenance) is
	// under way, which then becomes the connection or schedules the reconnect itself.
	private void LinkEnded(BnLink l, int gen, string why)
	{
		if (l == spare)
		{
			if (why != null)
			{
				WriteToLog("New connection #" + l.No + " lost while replacing the old one: " + why);
			}
			return;
		}
		bool duringReplace;
		lock (connectLock)
		{
			if (l != link || gen != generation)
			{
				return;
			}
			link = null;
			duringReplace = replacing;
			if (!duringReplace)
			{
				Interlocked.Increment(ref generation);
			}
			status = ConnectionStatus.BROKEN;
		}
		if (duringReplace)
		{
			WriteToLog("Connection #" + l.No + " closed (" + (why ?? "closed") + ") before the new connection took over");
			RaiseStatus();
			return;
		}
		WriteToLog("Connection broken: " + (why ?? "closed"));
		RaiseStatus();
		ScheduleReconnect();
	}

	public Task Connect()
	{
		userDisconnected = false;
		// "Connect all" on a session that is already live must not tear it down.
		if (status == ConnectionStatus.CONNECTED || status == ConnectionStatus.CONNECTING)
		{
			return Task.CompletedTask;
		}
		lock (reconnectLock)
		{
			reconnectFailures = 0;
		}
		refused.Clear();
		lock (loggedOnce)
		{
			loggedOnce.Clear();
		}
		return Task.Run((Action)ConnectCore);
	}

	private void ConnectCore()
	{
		int gen;
		// A replacement still running from before (Disconnect, then Connect during maintenance) belongs to an older
		// generation: it logs its connection out instead of taking over.
		lock (connectLock)
		{
			if (status == ConnectionStatus.CONNECTING || userDisconnected)
			{
				return;
			}
			gen = Interlocked.Increment(ref generation);
			StopReconnect();
			status = ConnectionStatus.CONNECTING;
		}
		SetStatus(ConnectionStatus.CONNECTING);
		WriteToLog("Connecting to " + Server + ":" + Port + (UseTls ? string.Empty : " (no TLS)") + " with API key " + MaskedKey);
		BnLink l = OpenLink(gen, out string why, out bool refusedKey);
		bool current;
		lock (connectLock)
		{
			current = gen == generation && !userDisconnected;
			if (l != null && current)
			{
				link = l;
				status = ConnectionStatus.CONNECTED;
			}
		}
		if (l == null || !current)
		{
			if (l != null)
			{
				LogoutLink(l, 1000);
			}
			if (!current)
			{
				return;
			}
			authFailed = refusedKey;
			WriteToLog("Connect failed: " + why);
			lock (connectLock)
			{
				if (gen != generation)
				{
					return;
				}
				Interlocked.Increment(ref generation);
				status = ConnectionStatus.BROKEN;
			}
			SetStatus(ConnectionStatus.BROKEN);
			ScheduleReconnect();
			return;
		}
		authFailed = false;
		lock (reconnectLock)
		{
			connectedAtMs = NowMs();
		}
		WriteToLog("Connected: connection #" + l.No + " (SenderCompID " + l.SenderCompId + ")");
		SetStatus(ConnectionStatus.CONNECTED);
		RefreshTargets(true);
		SyncSubscriptions(l);
		AskCatalog(l, false);
		new Thread(() => MonitorLoop(gen))
		{
			IsBackground = true,
			Name = "Binance FIX monitor"
		}.Start();
	}

	public Task Disconnect()
	{
		userDisconnected = true;
		BnLink a;
		BnLink b;
		lock (connectLock)
		{
			Interlocked.Increment(ref generation);
			a = link;
			b = spare;
			link = null;
			spare = null;
			status = ConnectionStatus.DISCONNECTED;
		}
		StopReconnect();
		LogoutLink(a, 1000);
		LogoutLink(b, 1000);
		WriteToLog("Disconnected");
		SetStatus(ConnectionStatus.DISCONNECTED);
		return Task.CompletedTask;
	}

	// Delay before reconnect attempt number `failures` (0 = first): 0.5 s, 1 s, 2 s ... capped at 30 s; after a refused
	// key at least 60 s, so a wrong key does not hammer Binance's logon.
	private static int ReconnectDelayMs(int failures, bool refusedKey)
	{
		int delay = (failures >= 6) ? 30000 : Math.Min(500 << Math.Max(failures, 0), 30000);
		return refusedKey ? Math.Max(delay, 60000) : delay;
	}

	private void ScheduleReconnect()
	{
		if (userDisconnected)
		{
			return;
		}
		StopReconnect();
		int delay;
		bool refusedKey;
		lock (reconnectLock)
		{
			if (connectedAtMs != 0L && NowMs() - connectedAtMs >= 30000L)
			{
				reconnectFailures = 0;
			}
			connectedAtMs = 0L;
			refusedKey = authFailed;
			delay = ReconnectDelayMs(reconnectFailures, refusedKey);
			reconnectFailures++;
		}
		WriteToLog("Reconnecting in " + (delay / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + " s" + (refusedKey ? " (the key was refused: waiting at least 60 s between attempts)" : string.Empty));
		reconnectTimer = new Timer(delegate
		{
			if (!userDisconnected && status != ConnectionStatus.CONNECTED)
			{
				ConnectCore();
			}
		}, null, delay, Timeout.Infinite);
	}

	private void StopReconnect()
	{
		try
		{
			reconnectTimer?.Dispose();
		}
		catch
		{
		}
		reconnectTimer = null;
	}

	// Maintenance (News): a new connection gets every subscription and its snapshots, then replaces the old one.
	private void Replace(int gen)
	{
		try
		{
			BnLink old = link;
			WriteToLog("Opening a new connection" + (old != null ? (" to replace #" + old.No) : string.Empty) + " (maintenance announced)");
			BnLink n = OpenLink(gen, out string why, out bool _);
			if (n == null)
			{
				WriteToLog("New connection failed: " + why + (link != null ? "; the current one is kept, retried at the next announcement" : string.Empty));
				FinishReplace(gen, null);
				return;
			}
			spare = n;
			SyncSubscriptions(n);
			int wanted;
			lock (n.Subs)
			{
				wanted = n.Subs.Count;
			}
			WaitUntil(5000, delegate
			{
				lock (n.Subs)
				{
					return n.Closed || n.Snapshots.Count >= wanted;
				}
			});
			FinishReplace(gen, n);
		}
		catch (Exception ex)
		{
			WriteToLog("replacement error: " + Detail(ex));
			FinishReplace(gen, null);
		}
	}

	private void FinishReplace(int gen, BnLink n)
	{
		BnLink old;
		bool promoted = false;
		bool lost;
		lock (connectLock)
		{
			old = link;
			if (n != null && !n.Closed && gen == generation && !userDisconnected)
			{
				link = n;
				promoted = true;
				status = ConnectionStatus.CONNECTED;
			}
			spare = null;
			replacing = false;
			replaceWanted = false;
			lost = !promoted && link == null && gen == generation && !userDisconnected;
			if (lost)
			{
				Interlocked.Increment(ref generation);
				status = ConnectionStatus.BROKEN;
			}
		}
		if (promoted)
		{
			if (old != null && old != n)
			{
				LogoutLink(old, 2000);
			}
			WriteToLog("Switched to connection #" + n.No + " (SenderCompID " + n.SenderCompId + ")" + (old != null ? ("; #" + old.No + " logged out") : string.Empty));
			lock (reconnectLock)
			{
				connectedAtMs = NowMs();
			}
			RaiseStatus();
			return;
		}
		if (n != null)
		{
			LogoutLink(n, 1000);
		}
		if (lost)
		{
			WriteToLog("Connection broken: the old connection closed and the new one did not take over");
			RaiseStatus();
			ScheduleReconnect();
		}
	}

	private void MonitorLoop(int gen)
	{
		long lastTargetsMs = 0L;
		while (gen == generation && !userDisconnected)
		{
			try
			{
				long now = NowMs();
				KeepAlive(link, now);
				KeepAlive(spare, now);
				if (now - lastTargetsMs >= 1000L)
				{
					lastTargetsMs = now;
					RefreshTargets(false);
					BnLink l = link;
					if (l != null && l.LoggedOn)
					{
						SyncSubscriptions(l);
					}
				}
				if (replaceWanted && !replacing && link != null)
				{
					lock (connectLock)
					{
						if (!replacing && gen == generation)
						{
							replacing = true;
							new Thread(() => Replace(gen))
							{
								IsBackground = true,
								Name = "Binance FIX replace"
							}.Start();
						}
					}
				}
				ReportDelays(now);
			}
			catch (Exception ex)
			{
				WriteToLog("monitor error: " + Detail(ex));
			}
			Thread.Sleep(200);
		}
	}

	private void KeepAlive(BnLink l, long now)
	{
		if (l == null || l.Closed || !l.LoggedOn)
		{
			return;
		}
		long hbMs = Math.Min(Math.Max(HeartbeatSec, 5), 60) * 1000L;
		if (l.TestReqId != null)
		{
			// Anything received after the TestRequest shows the connection is alive.
			if (l.LastRxMs > l.TestReqSentMs)
			{
				l.TestReqId = null;
			}
			else if (now - l.TestReqSentMs > hbMs)
			{
				CloseLink(l, "no answer to a TestRequest within " + (hbMs / 1000) + " s");
			}
		}
		else if (now - l.LastRxMs > hbMs + 2000L)
		{
			string id = "T" + now.ToString(CultureInfo.InvariantCulture);
			l.TestReqSentMs = now;
			l.TestReqId = id;
			Send(l, "1", "112=" + id + Soh);
		}
		if (!l.Closed && now - l.LastTxMs >= hbMs)
		{
			Send(l, "0", string.Empty);
		}
	}

	// ---------------------------------------------------------------- subscriptions

	// Rebuilds the Binance symbol -> session symbols map when the session's symbol list changed.
	private void RefreshTargets(bool force)
	{
		GClass47[] list;
		try
		{
			list = SymbolsList.ToArray();
		}
		catch
		{
			return;
		}
		StringBuilder sig = new StringBuilder();
		foreach (GClass47 s in list)
		{
			if (s != null)
			{
				sig.Append(s.Name).Append('\u0002').Append(System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(s)).Append('\u0003');
			}
		}
		string signature = sig.ToString();
		if (!force && signature == targetsSignature)
		{
			return;
		}
		targetsSignature = signature;
		Dictionary<string, List<GClass47>> map = new Dictionary<string, List<GClass47>>(StringComparer.Ordinal);
		foreach (GClass47 s in list)
		{
			if (s == null || string.IsNullOrWhiteSpace(s.Name))
			{
				continue;
			}
			string b = BinanceName(s.Name);
			if (!map.TryGetValue(b, out List<GClass47> l))
			{
				map[b] = l = new List<GClass47>();
			}
			l.Add(s);
			if (b != s.Name)
			{
				LogOnce("map:" + s.Name, s.Name + " -> Binance " + b);
			}
		}
		targets = map.ToDictionary(kv => kv.Key, kv => kv.Value.ToArray(), StringComparer.Ordinal);
		CheckSymbols();
	}

	private IEnumerable<string> WantedSymbols()
	{
		HashSet<string> wanted = new HashSet<string>(targets.Keys, StringComparer.Ordinal);
		foreach (string s in scanSymbols.Keys)
		{
			wanted.Add(s);
		}
		wanted.RemoveWhere(s => refused.ContainsKey(s));
		return wanted;
	}

	// Subscribes what the session (and a running scan) needs and is not subscribed on this connection; unsubscribes
	// what is no longer needed. Stays within Binance's message (2000 per 60 s) and stream (1000) limits.
	private void SyncSubscriptions(BnLink l)
	{
		if (l == null || l.Closed || !l.LoggedOn)
		{
			return;
		}
		lock (l.SyncLock)
		{
			SyncSubscriptionsLocked(l);
		}
	}

	private void SyncSubscriptionsLocked(BnLink l)
	{
		HashSet<string> wanted = new HashSet<string>(WantedSymbols(), StringComparer.Ordinal);
		List<KeyValuePair<string, string>> drop = new List<KeyValuePair<string, string>>();
		List<string> add = new List<string>();
		lock (l.Subs)
		{
			foreach (KeyValuePair<string, string> kv in l.Subs)
			{
				if (!wanted.Contains(kv.Key))
				{
					drop.Add(kv);
				}
			}
			foreach (string s in wanted.OrderBy(x => x, StringComparer.Ordinal))
			{
				if (!l.Subs.ContainsKey(s))
				{
					add.Add(s);
				}
			}
		}
		foreach (KeyValuePair<string, string> kv in drop)
		{
			lock (l.Subs)
			{
				l.Subs.Remove(kv.Key);
				l.SymbolByReq.Remove(kv.Value);
				l.Snapshots.Remove(kv.Key);
			}
			if (l == link)
			{
				books.TryRemove(kv.Key, out BnBook _);
			}
			Send(l, "V", BookTickerRequestBody(kv.Value, kv.Key, false));
		}
		foreach (string s in add)
		{
			int count;
			lock (l.Subs)
			{
				count = l.Subs.Count;
			}
			if (count >= MaxStreamsPerConnection)
			{
				LogOnce("maxstreams", "Binance allows " + MaxStreamsPerConnection + " streams per connection: " + (add.Count - add.IndexOf(s)) + " symbol(s) get no prices");
				break;
			}
			if (SentLastMinute(l) >= MessageBudget)
			{
				LogOnce("budget" + l.No, "Connection #" + l.No + ": near Binance's limit of 2000 messages per minute, the remaining subscriptions follow shortly");
				break;
			}
			string req = NewReqId("bt", s);
			lock (l.Subs)
			{
				l.Subs[s] = req;
				l.SymbolByReq[req] = s;
			}
			if (Send(l, "V", (int seq, string t) =>
			{
				lock (l.Subs)
				{
					l.SymbolBySeq[seq] = s;
					l.ReqBySeq[seq] = req;
				}
				return BookTickerRequestBody(req, s, true);
			}, out int _))
			{
				continue;
			}
			break;
		}
	}

	// ---------------------------------------------------------------- prices

	private void OnMarketData(BnLink l, List<KeyValuePair<int, string>> f, bool snapshot)
	{
		long serverMs = ParseUtcMs(Get(f, 52));
		if (serverMs > 0L)
		{
			NoteDelay(l.LastRxMs - serverMs);
		}
		string req = Get(f, 262);
		string reqSymbol = SymbolOfReq(l, req);
		List<string> touched = new List<string>(2);
		if (snapshot)
		{
			string sym = Get(f, 55) ?? reqSymbol;
			if (sym == null || (!books.ContainsKey(sym) && !IsWanted(sym)))
			{
				return;
			}
			long.TryParse(Get(f, 25044), NumberStyles.Integer, CultureInfo.InvariantCulture, out long upd);
			double bid = 0.0;
			double ask = 0.0;
			int type = -1;
			foreach (KeyValuePair<int, string> kv in f)
			{
				if (kv.Key == 269)
				{
					type = (kv.Value == "0") ? 0 : ((kv.Value == "1") ? 1 : 2);
				}
				else if (kv.Key == 270)
				{
					if (type == 0 && bid == 0.0)
					{
						bid = Num(kv.Value);
					}
					else if (type == 1 && ask == 0.0)
					{
						ask = Num(kv.Value);
					}
				}
			}
			lock (l.Subs)
			{
				l.Snapshots.Add(sym);
			}
			BnBook book = books.GetOrAdd(sym, _ => new BnBook());
			lock (book)
			{
				// A new subscription's snapshot is the current book: it also resets the update id.
				book.Bid = bid;
				book.Ask = ask;
				book.UpdateId = upd;
			}
			touched.Add(sym);
		}
		else
		{
			string sym = reqSymbol;
			long upd = -1L;
			int action = -1;
			int type = -1;
			double px = 0.0;
			bool inEntry = false;
			for (int i = 0; i <= f.Count; i++)
			{
				int tag = (i < f.Count) ? f[i].Key : 279;
				if (tag == 279)
				{
					if (inEntry)
					{
						ApplyEntry(sym, upd, action, type, px, touched);
					}
					if (i == f.Count)
					{
						break;
					}
					inEntry = true;
					action = (f[i].Value == "0") ? 0 : ((f[i].Value == "1") ? 1 : ((f[i].Value == "2") ? 2 : -1));
					type = -1;
					px = 0.0;
					continue;
				}
				if (!inEntry)
				{
					continue;
				}
				switch (tag)
				{
				case 269:
					type = (f[i].Value == "0") ? 0 : ((f[i].Value == "1") ? 1 : 2);
					break;
				case 270:
					px = Num(f[i].Value);
					break;
				case 55:
					sym = f[i].Value;
					break;
				case 25044:
					long.TryParse(f[i].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out upd);
					break;
				}
			}
		}
		foreach (string sym in touched)
		{
			Publish(sym);
		}
	}

	private bool IsWanted(string sym)
	{
		return targets.ContainsKey(sym) || scanSymbols.ContainsKey(sym);
	}

	private void ApplyEntry(string sym, long upd, int action, int type, double px, List<string> touched)
	{
		if (sym == null || (type != 0 && type != 1) || action < 0)
		{
			return;
		}
		if (!books.TryGetValue(sym, out BnBook book))
		{
			if (!IsWanted(sym))
			{
				return;
			}
			book = books.GetOrAdd(sym, _ => new BnBook());
		}
		lock (book)
		{
			if (upd >= 0L && book.UpdateId > upd)
			{
				return;
			}
			if (action == 2)
			{
				if (type == 0 && book.Bid == px)
				{
					book.Bid = 0.0;
				}
				else if (type == 1 && book.Ask == px)
				{
					book.Ask = 0.0;
				}
			}
			else if (px > 0.0)
			{
				if (type == 0)
				{
					book.Bid = px;
				}
				else
				{
					book.Ask = px;
				}
			}
			if (upd >= 0L)
			{
				book.UpdateId = upd;
			}
		}
		if (!touched.Contains(sym))
		{
			touched.Add(sym);
		}
	}

	// Raises the symbol's quote when both sides are known, not crossed, and a price changed since the last one raised.
	private void Publish(string sym)
	{
		if (!books.TryGetValue(sym, out BnBook book))
		{
			return;
		}
		double bid;
		double ask;
		lock (quoteLock)
		{
			lock (book)
			{
				bid = book.Bid;
				ask = book.Ask;
				if (!(bid > 0.0) || !(ask > 0.0))
				{
					return;
				}
				if (bid >= ask)
				{
					long now = NowMs();
					if (now - book.CrossedLoggedMs > 60000L)
					{
						book.CrossedLoggedMs = now;
						WriteToLog(sym + ": crossed book ticker (bid " + bid.ToString(CultureInfo.InvariantCulture) + " >= ask " + ask.ToString(CultureInfo.InvariantCulture) + ") not passed on");
					}
					return;
				}
				if (bid == book.PubBid && ask == book.PubAsk)
				{
					return;
				}
				book.PubBid = bid;
				book.PubAsk = ask;
			}
			if (targets.TryGetValue(sym, out GClass47[] syms))
			{
				foreach (GClass47 s in syms)
				{
					ApplyQuote(s, bid, ask);
				}
			}
			if (scanSymbols.TryGetValue(sym, out GClass47 scan))
			{
				scan.double_4 = bid;
				scan.double_5 = ask;
				scan.dateTime_0 = scan.dateTime_1 = DateTime.Now;
				try
				{
					scanQuoteHandlers?.Invoke(this, scan);
				}
				catch (Exception ex)
				{
					WriteToLog("scan quote handler error on " + sym + ": " + ex.Message);
				}
			}
		}
	}

	private void ApplyQuote(GClass47 sym, double bid, double ask)
	{
		sym.double_4 = bid;
		sym.double_5 = ask;
		sym.dateTime_0 = DateTime.Now;
		sym.dateTime_1 = DateTime.Now;
		try
		{
			OnNewQuote?.Invoke(this, sym);
		}
		catch (Exception ex)
		{
			WriteToLog("quote handler error on " + sym.Name + ": " + ex.Message);
		}
	}

	private void NoteDelay(long ms)
	{
		lock (delayLock)
		{
			if (delays.Count < 200000)
			{
				delays.Add(ms);
			}
		}
	}

	// Once a minute while prices come: PC receive time minus Binance's SendingTime of the market data messages.
	private void ReportDelays(long now)
	{
		List<long> d;
		lock (delayLock)
		{
			if (delaysSinceMs == 0L)
			{
				delaysSinceMs = now;
			}
			if (now - delaysSinceMs < 60000L)
			{
				return;
			}
			delaysSinceMs = now;
			d = delays;
			delays = new List<long>();
		}
		if (d.Count == 0)
		{
			return;
		}
		d.Sort();
		long off = Interlocked.Read(ref clockOffsetMs);
		WriteToLog("Price delay, last minute: median " + d[d.Count / 2] + " / 95% " + d[Math.Min(d.Count - 1, d.Count * 95 / 100)] + " / min " + d[0] + " / max " + d[d.Count - 1] + " ms over " + d.Count + " updates (PC time minus Binance's send time" + (Math.Abs(off) > 500L ? ("; the PC clock is " + (Math.Abs(off) / 1000.0).ToString("0.0", CultureInfo.InvariantCulture) + " s off, so these are off by as much") : string.Empty) + ")");
	}

	// ---------------------------------------------------------------- instruments

	// Asks for the instrument list (once per run unless forced): tick sizes for the digits check and the scan catalog.
	private string AskCatalog(BnLink l, bool force)
	{
		if (l == null || (!force && Interlocked.Exchange(ref catalogAsked, 1) == 1))
		{
			return null;
		}
		string id = NewReqId("il", "ALL");
		instrumentRequests[id] = new BnInstrumentRequest();
		if (!Send(l, "x", "320=" + id + Soh + "559=4" + Soh))
		{
			instrumentRequests.TryRemove(id, out BnInstrumentRequest _);
			Interlocked.Exchange(ref catalogAsked, 0);
			return null;
		}
		return id;
	}

	private void OnInstrumentList(List<KeyValuePair<int, string>> f)
	{
		string id = Get(f, 320) ?? string.Empty;
		List<BnInstrument> items = ParseInstruments(f);
		if (instrumentRequests.TryGetValue(id, out BnInstrumentRequest r))
		{
			lock (r.Items)
			{
				r.Items.AddRange(items);
			}
			r.Done.Set();
		}
		if (items.Count > 1)
		{
			Dictionary<string, BnInstrument> map = new Dictionary<string, BnInstrument>(catalog ?? new Dictionary<string, BnInstrument>(), StringComparer.Ordinal);
			foreach (BnInstrument i in items)
			{
				map[i.Symbol] = i;
			}
			catalog = map;
			catalogAtUtc = DateTime.UtcNow;
			LogOnce("catalog", "Binance lists " + map.Count + " spot instruments");
			CheckSymbols();
		}
	}

	internal static List<BnInstrument> ParseInstruments(List<KeyValuePair<int, string>> f)
	{
		List<BnInstrument> items = new List<BnInstrument>();
		BnInstrument cur = null;
		foreach (KeyValuePair<int, string> kv in f)
		{
			switch (kv.Key)
			{
			case 55:
				cur = new BnInstrument
				{
					Symbol = kv.Value
				};
				items.Add(cur);
				break;
			case 15:
				if (cur != null)
				{
					cur.Currency = kv.Value;
				}
				break;
			case 969:
				if (cur != null)
				{
					cur.Digits = DigitsOf(kv.Value);
				}
				break;
			case 562:
				if (cur != null)
				{
					cur.MinQty = Num(kv.Value);
				}
				break;
			case 1140:
				if (cur != null)
				{
					cur.MaxQty = Num(kv.Value);
				}
				break;
			case 25039:
				if (cur != null)
				{
					cur.QtyStep = Num(kv.Value);
				}
				break;
			}
		}
		return items;
	}

	// Logs session symbols Binance does not list and Digits that differ from Binance's tick size.
	private void CheckSymbols()
	{
		Dictionary<string, BnInstrument> cat = catalog;
		if (cat == null || cat.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, GClass47[]> kv in targets)
		{
			if (!cat.TryGetValue(kv.Key, out BnInstrument inst))
			{
				// A symbol Binance already refused has its log line.
				if (!refused.ContainsKey(kv.Key))
				{
					LogOnce("unknown:" + kv.Key, kv.Key + ": not a Binance spot symbol on this server (no prices)");
				}
				continue;
			}
			foreach (GClass47 s in kv.Value)
			{
				if (inst.Digits >= 0 && s.NumDigits != inst.Digits)
				{
					LogOnce("digits:" + s.Name + ":" + s.NumDigits, s.Name + ": Digits " + s.NumDigits + " in the session's symbol list, Binance's tick size has " + inst.Digits);
				}
			}
		}
	}

	// Test login from the session window: logs on with a separate connection, lists the instruments, logs out.
	// instruments: [symbol, quote asset, digits].
	public string Probe(out List<string[]> instruments)
	{
		instruments = new List<string[]>();
		StringBuilder sb = new StringBuilder();
		byte[] seed = Seed(out string keyWhy);
		if (seed == null)
		{
			return "Private key: " + keyWhy;
		}
		sb.AppendLine("Public key of this private key (it must be the one registered with the API key at Binance):");
		sb.AppendLine(Ed25519.PublicKeyPemBody(seed));
		System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
		BnLink l = OpenLink(-1, out string why, out bool _);
		if (l == null)
		{
			return "Failed: " + why + Environment.NewLine + Environment.NewLine + sb;
		}
		try
		{
			long logonMs = sw.ElapsedMilliseconds;
			string id = NewReqId("il", "ALL");
			BnInstrumentRequest r = new BnInstrumentRequest();
			instrumentRequests[id] = r;
			sw.Restart();
			Send(l, "x", "320=" + id + Soh + "559=4" + Soh);
			bool got = r.Done.Wait(20000);
			// More InstrumentList messages may follow the first one.
			WaitUntil(500, () => l.Closed);
			instrumentRequests.TryRemove(id, out BnInstrumentRequest _);
			List<BnInstrument> items;
			lock (r.Items)
			{
				items = r.Items.ToList();
			}
			sb.Insert(0, "Logged on to " + Server + ":" + Port + " in " + logonMs + " ms (SenderCompID " + l.SenderCompId + ")." + Environment.NewLine + (got ? (items.Count + " instruments listed in " + sw.ElapsedMilliseconds + " ms.") : "No instrument list within 20 s.") + Environment.NewLine + Environment.NewLine);
			foreach (BnInstrument i in items.OrderBy(x => x.Symbol, StringComparer.Ordinal))
			{
				instruments.Add(new string[3]
				{
					i.Symbol,
					i.Currency,
					i.Digits.ToString(CultureInfo.InvariantCulture)
				});
			}
			if (items.Count > 1)
			{
				catalog = items.GroupBy(x => x.Symbol, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
				catalogAtUtc = DateTime.UtcNow;
			}
		}
		finally
		{
			LogoutLink(l, 1000);
		}
		return sb.ToString();
	}

	public int TickDigits(string daasSymbol)
	{
		Dictionary<string, BnInstrument> cat = catalog;
		return (cat != null && cat.TryGetValue(BinanceName(daasSymbol), out BnInstrument i)) ? i.Digits : -1;
	}

	// ---------------------------------------------------------------- GInterface0: no trading

	private bool RefuseOrder(FXOrder order, string what)
	{
		if (!orderRefusalLogged)
		{
			orderRefusalLogged = true;
			WriteToLog(what + " refused" + (order != null ? (" (" + order.Symbol + ")") : string.Empty) + ": a Binance FIX session is a price feed only. Use it as the strategy's Fast (feed) session and trade on another session.");
		}
		return false;
	}

	public bool SendOrder(FXOrder Order)
	{
		return RefuseOrder(Order, "Order");
	}

	public bool CloseOrder(FXOrder Order)
	{
		return RefuseOrder(Order, "Close");
	}

	public bool CancelOrder(FXOrder Order)
	{
		return RefuseOrder(Order, "Cancel");
	}

	public bool CloseOrderPart(FXOrder Order, double volume)
	{
		return RefuseOrder(Order, "Partial close");
	}

	public double GetBalance()
	{
		return 0.0;
	}

	public double GetEquity()
	{
		return 0.0;
	}

	public double GetMargin()
	{
		return 0.0;
	}

	public double GetLeverage()
	{
		return 0.0;
	}

	// Book tickers follow the session's symbol list (checked every second while connected).
	public void SubcribeSymbol(string SymbName)
	{
	}

	public void UnsubcribeSymbol(string SymbName)
	{
	}

	public GClass47 GetSymbolByName(string SymbName)
	{
		try
		{
			foreach (GClass47 s in SymbolsList)
			{
				if (s.Name == SymbName)
				{
					return s;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	// ---------------------------------------------------------------- registry

	public void SaveToRegistry(string AppKey)
	{
		try
		{
			RegistryKey currentUser = Registry.CurrentUser;
			RegistryKey key = currentUser.CreateSubKey(AppKey);
			key.SetValue("BNServer", Server ?? LiveServer);
			key.SetValue("BNPort", Port);
			key.SetValue("BNTls", UseTls ? 1 : 0);
			key.SetValue("BNApiKey", ApiKey ?? string.Empty);
			key.SetValue("BNHeartbeat", HeartbeatSec);
			string secret = TradeLockerConnector.Protect(PrivateKey);
			if (secret == null)
			{
				WriteToLog("save failed: the private key could not be encrypted for this Windows user (DPAPI); it was NOT saved, the previous saved value is kept");
			}
			else
			{
				key.SetValue("BNPrivateKey", secret);
			}
			key.SetValue("SymbolsFilePath", SymbolsFilePath ?? string.Empty);
			try
			{
				currentUser.DeleteSubKeyTree(AppKey + "\\Instruments");
			}
			catch
			{
			}
			foreach (GClass47 s in SymbolsList)
			{
				s.method_8(AppKey + "\\Instruments\\Instrument_" + s.UnicId);
			}
			try
			{
				currentUser.DeleteSubKeyTree(AppKey + "\\Indices");
			}
			catch
			{
			}
			foreach (GClass36 i in indicesList)
			{
				i.method_2(AppKey + "\\Indices\\" + i.string_0);
			}
		}
		catch (Exception ex)
		{
			WriteToLog("save failed: " + ex.Message);
		}
	}

	public void LoadFromRegistry(string AppKey)
	{
		try
		{
			RegistryKey currentUser = Registry.CurrentUser;
			RegistryKey key = currentUser.CreateSubKey(AppKey);
			Server = key.GetValue("BNServer", LiveServer).ToString();
			Port = int.TryParse(key.GetValue("BNPort", 9000).ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int port) ? port : 9000;
			UseTls = key.GetValue("BNTls", 1).ToString() != "0";
			ApiKey = key.GetValue("BNApiKey", string.Empty).ToString();
			HeartbeatSec = int.TryParse(key.GetValue("BNHeartbeat", 10).ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int hb) ? hb : 10;
			string stored = key.GetValue("BNPrivateKey", string.Empty).ToString();
			PrivateKey = TradeLockerConnector.Unprotect(stored);
			if (PrivateKey.Length == 0 && stored.StartsWith("dpapi:", StringComparison.Ordinal))
			{
				WriteToLog("load: the saved private key could not be decrypted (saved by another Windows user?); enter it again");
			}
			SymbolsFilePath = key.GetValue("SymbolsFilePath", string.Empty).ToString();
			RegistryKey inst = currentUser.OpenSubKey(AppKey + "\\Instruments");
			if (inst != null)
			{
				foreach (string sub in inst.GetSubKeyNames())
				{
					GClass47 g = new GClass47();
					g.method_9(AppKey + "\\Instruments\\" + sub);
					SymbolsList.Add(g);
				}
			}
			RegistryKey idx = currentUser.OpenSubKey(AppKey + "\\Indices");
			if (idx != null)
			{
				foreach (string sub in idx.GetSubKeyNames())
				{
					GClass36 g = new GClass36();
					g.method_3(AppKey + "\\Indices\\" + sub);
					indicesList.Add(g);
				}
			}
		}
		catch (Exception ex)
		{
			WriteToLog("load failed: " + ex.Message);
		}
	}
}
