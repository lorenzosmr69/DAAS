using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FXCommonObjects;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// TradeLocker connector (public REST API, https://public-api.tradelocker.com) plus the web
// terminal's push channel (TradeLocker.Push.cs: fills, positions, realized P/L, balance) and price
// stream (TradeLocker.Stream.cs). Quotes fall back to REST polling at the rate the account's
// /trade/config allows. Orders are market IOC over REST; DELETE /trade/positions/{id} closes.
// Neither call returns a fill, so fills are confirmed from the push channel, /ordersHistory and the
// positions list, and reported like the MT connectors report theirs:
//   open  fill: ClientOrderId = id returned by SendOrder, ExchangeOrderId = PositionId = TL position id
//   close fill: ClientOrderId = id returned by CloseOrder, Side = closing side
//   broker-side close (SL/TP, web terminal, stop-out) of a tracked position: the same close fill with
//     a fresh ClientOrderId ("TLX..."), ExchangeOrderId = PositionId, close price and broker P/L
// Limit orders: LIMIT orders are sent as market orders guarded by their limit price (rejected locally
// when the market is already beyond it); nothing rests at the broker, so CancelOrder only cancels an
// order that has not been sent yet. Other order types (stop) are sent as market orders.
// An order whose outcome is unknown (timeout, network error, 5xx, connection lost mid-request) is
// never reported as rejected while it may have filled: it is matched in /ordersHistory and the
// positions list (instrument, side, quantity, strategyId, time with the server clock skew) and a late
// FILLED is reported. Orders in flight survive a reconnect and are confirmed after it.
// Quantities are lots. Every callback into DAAS is wrapped: an exception on a connector thread
// must never take the process down.
public sealed partial class TradeLockerConnector : GInterface0
{
	private sealed class TlInstrument
	{
		public long Id;
		public string Name;
		public string Type;
		public List<string> InfoRoutes = new List<string>();
		public List<string> TradeRoutes = new List<string>();
		// Lot rules from the instrument details; 0 = not given. LotRulesKnown = they were loaded (no invented defaults).
		public double LotStep;
		public double MinLot;
		public double MaxLot;
		public int TickDigits = -1;
		public bool DetailsLoaded;
		public bool LotRulesKnown;
		// Units per 1.0 lot ("lotSize" in the instrument details; 0 = not loaded / unknown).
		public double ContractSize;
		// Currency the price is quoted in (P/L currency before the broker's conversion to the account currency).
		public string QuotingCurrency = string.Empty;
		// Retry state while the details cannot be loaded yet (rate limit / network): failures so far, and the NowMs() before which not to retry.
		public int DetailsFailures;
		public long DetailsRetryAtMs;
	}

	private sealed class TlPending
	{
		public bool Close;
		public string ClientId;
		public FXOrder Order;
		public TlInstrument Inst;
		public double Qty;
		public string OrderId;
		public string PositionId;
		public string Side;
		// PC clock at send, and the same instant on the broker's clock (PC clock + measured skew).
		public long SentMs;
		public long SentServerMs;
		// Account the order belongs to: orders in flight survive a reconnect, not an account change.
		public string AccountId = string.Empty;
		// The request is on the wire (or was): the order may exist at the broker, so it is never rejected without proof.
		public bool Posting;
		// Accepted by the broker (open: has OrderId) or outcome unknown (timeout, network error, 5xx): confirmation polls it.
		public bool Placed;
		public bool Unknown;
		public bool Done;
		public bool Cancelled;
		// Observation of an unconfirmed order only counts while connected: set again after every reconnect.
		public long GraceFromMs;
		public bool LongWarned;
		public long LastPositionCheckMs;
		// A push said the order filled but gave no position id; the OPENPOSITION push or the REST poll completes it.
		public bool PushFilled;
		public double PushPrice;
		public double PushQty;
		public DateTime PositionGoneAt = DateTime.MinValue;

		public bool ReportChecked;
	}

	private sealed class TlPosition
	{
		public string Id;
		public long InstrumentId;
		public string Side;
		public double Qty;
		public double AvgPrice;
		public long OpenMs;
		public double UnrealizedPl;
		public string StrategyId;
		// Added by the push channel; kept by a REST refresh that started before the push arrived.
		public DateTime PushAt = DateTime.MinValue;
	}

	public sealed class TlAccount
	{
		public string Id;
		public string AccNum;
		public string Name;
		public string Currency;
		public string Balance;
		public string Status;

		public override string ToString()
		{
			return "#" + AccNum + "  id " + Id + "  " + Name + "  " + Balance + " " + Currency + (string.IsNullOrEmpty(Status) ? string.Empty : ("  " + Status));
		}
	}

	// Requests allowed per window, from /trade/config rateLimits.
	private sealed class TlLimiter
	{
		private readonly Dictionary<string, int[]> rules = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<string, Queue<long>> hits = new Dictionary<string, Queue<long>>(StringComparer.OrdinalIgnoreCase);

		private readonly Stopwatch clock = Stopwatch.StartNew();

		public void Set(string type, int limit, int windowMs)
		{
			lock (this)
			{
				rules[type] = new int[2] { Math.Max(1, limit), Math.Max(1, windowMs) };
			}
		}

		public int[] Rule(string type)
		{
			lock (this)
			{
				return rules.TryGetValue(type, out int[] r) ? r : new int[2] { 2, 1000 };
			}
		}

		public void Wait(string type)
		{
			if (type == null)
			{
				return;
			}
			while (true)
			{
				long sleep;
				lock (this)
				{
					int[] rule = rules.TryGetValue(type, out int[] r) ? r : new int[2] { 2, 1000 };
					// 5% + 15 ms of headroom: the server counts by its own clock.
					long window = rule[1] + rule[1] / 20 + 15;
					if (!hits.TryGetValue(type, out Queue<long> q))
					{
						q = (hits[type] = new Queue<long>());
					}
					long now = clock.ElapsedMilliseconds;
					while (q.Count > 0 && now - q.Peek() >= window)
					{
						q.Dequeue();
					}
					if (q.Count < rule[0])
					{
						q.Enqueue(now);
						return;
					}
					sleep = window - (now - q.Peek());
				}
				Thread.Sleep((int)Math.Max(1L, Math.Min(sleep, 5000L)));
			}
		}
	}

	private sealed class TlHttpException : Exception
	{
		public readonly int Code;

		// The request never reached the broker (login/limiter stage, or the connection could not be opened): not executed.
		public bool NotSent;

		public TlHttpException(int code, string message)
			: base(message)
		{
			Code = code;
		}
	}

	// ---------------------------------------------------------------- settings (saved)

	// "demo", "live", or a full base URL ending in /backend-api.
	public string Environment = "demo";

	public string Email = string.Empty;

	public string Password = string.Empty;

	public string Server = string.Empty;

	// Account to trade: its id, its accNum, or its name. Empty = the first account.
	public string Account = string.Empty;

	public string DeveloperKey = string.Empty;

	// Minimum milliseconds between two quote requests for the same symbol (0 = as fast as allowed).
	public int QuoteIntervalMs;

	// ---------------------------------------------------------------- GInterface0 state

	private readonly List<GClass36> indices = new List<GClass36>();

	private FXSymbolList symbols = new FXSymbolList();

	private List<string> log = new List<string>();

	private volatile ConnectionStatus status = ConnectionStatus.DISCONNECTED;

	public event GDelegate2 OnNewQuote;

	public event GDelegate7 OnOrderUpdate;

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

	public string Host => BaseUrl;

	// ---------------------------------------------------------------- runtime

	private static readonly HashSet<string> FinalStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Filled", "Cancelled", "Canceled", "Refused", "Rejected", "Unplaced", "Removed", "Expired" };

	private readonly object connectLock = new object();

	private readonly TlLimiter limiter = new TlLimiter();

	private readonly List<TlPending> pending = new List<TlPending>();

	private readonly HashSet<string> reportedPositions = new HashSet<string>();

	// Order events are raised one at a time, whichever thread (push, polling, order tasks) produces them.
	private readonly object raiseLock = new object();

	// Writers of `positions` (REST refresh, push). Readers use the volatile snapshot.
	private readonly object positionsLock = new object();

	private readonly object closeLock = new object();

	// Broker order ids already attributed to an order of ours (a late match must not take one twice).
	private readonly HashSet<string> usedOrderIds = new HashSet<string>();

	// Position id -> (when, lots) of closes already reported to the strategies (lots = double.MaxValue: all).
	private readonly Dictionary<string, KeyValuePair<DateTime, double>> closeBooked = new Dictionary<string, KeyValuePair<DateTime, double>>();

	private sealed class TlVanished
	{
		public TlPosition Pos;
		public DateTime At = DateTime.Now;
		public DateTime LastTry = DateTime.MinValue;
		// Reported closed by the push channel, with its price and P/L (NaN = none).
		public bool Pushed;
		public double PushPrice;
		public double PushPnl = double.NaN;
		public double PushCommission;
	}

	// Tracked positions that disappeared from /positions and have not been reported closed yet.
	private readonly Dictionary<string, TlVanished> vanished = new Dictionary<string, TlVanished>();

	// Positions this connector reported as opened (filled) in this run. With positions carrying a strategyId
	// (survivors of a DAAS restart) these are the ones DAAS opened: only their closes are reported as events.
	private readonly HashSet<string> daasPositions = new HashSet<string>();

	private bool IsDaasPosition(TlPosition pos)
	{
		if (!string.IsNullOrEmpty(pos.StrategyId))
		{
			return true;
		}
		lock (closeLock)
		{
			return daasPositions.Contains(pos.Id);
		}
	}

	// Broker clock minus PC clock, from the Date header of the replies (ms; 0 until known).
	private long clockSkewMs;

	// Unconfirmed orders are given up on only after this long, observed while connected.
	private const long OpenGiveUpMs = 90000L;

	private const long OpenWarnMs = 60000L;

	private HttpClient http;

	private string accessToken = string.Empty;

	private string refreshToken = string.Empty;

	private DateTime accessExpiresUtc = DateTime.MinValue;

	private string accountId = string.Empty;

	private string accNum = string.Empty;

	private Dictionary<string, TlInstrument> instrumentsByName = new Dictionary<string, TlInstrument>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<long, TlInstrument> instrumentsById = new Dictionary<long, TlInstrument>();

	private Dictionary<string, TlInstrument> symbolMap = new Dictionary<string, TlInstrument>(StringComparer.Ordinal);

	private Dictionary<string, Dictionary<string, int>> columns = new Dictionary<string, Dictionary<string, int>>(StringComparer.Ordinal);

	private volatile List<TlPosition> positions = new List<TlPosition>();

	private DateTime positionsAt = DateTime.MinValue;

	private int generation;

	private bool userDisconnected = true;

	private Timer reconnectTimer;

	// Reconnect backoff state (guarded by reconnectLock): consecutive failed or short-lived sessions, NowMs() of the last
	// successful connect (0 = none since the last schedule), and whether the last login was refused (401/403).
	private readonly object reconnectLock = new object();

	private int reconnectFailures;

	private long connectedAtMs;

	private volatile bool authFailed;

	private int clientSeq = Environment_TickSeed();

	private int quoteErrors;

	private double balance;

	private double equity;

	private double margin;

	private double openPnl;

	public string AccountCurrency { get; private set; } = string.Empty;

	public string AccountName { get; private set; } = string.Empty;

	public string AccountIdText => accountId;

	public string AccNumText => accNum;

	private static int Environment_TickSeed()
	{
		return (System.Environment.TickCount & 0xFFFFF) * 10;
	}

	public string BaseUrl
	{
		get
		{
			string e = (Environment ?? string.Empty).Trim();
			if (e.StartsWith("http", StringComparison.OrdinalIgnoreCase))
			{
				return e.TrimEnd('/');
			}
			if (e.Equals("live", StringComparison.OrdinalIgnoreCase))
			{
				return "https://live.tradelocker.com/backend-api";
			}
			return "https://demo.tradelocker.com/backend-api";
		}
	}

	public TradeLockerConnector()
	{
	}

	// ---------------------------------------------------------------- logging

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

	private void SetStatus(ConnectionStatus s)
	{
		status = s;
		try
		{
			OnConnectionStatusChanged?.Invoke(this, s);
		}
		catch (Exception ex)
		{
			WriteToLog("status handler error: " + ex.Message);
		}
	}

	// ---------------------------------------------------------------- HTTP

	private static string Num(double v)
	{
		return v.ToString("0.########", CultureInfo.InvariantCulture);
	}

	private static double D(JToken t)
	{
		if (t == null || t.Type == JTokenType.Null)
		{
			return 0.0;
		}
		if (t.Type == JTokenType.Float || t.Type == JTokenType.Integer)
		{
			return (double)t;
		}
		double.TryParse(t.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double v);
		return v;
	}

	private static long L(JToken t)
	{
		if (t == null || t.Type == JTokenType.Null)
		{
			return 0L;
		}
		if (t.Type == JTokenType.Integer)
		{
			return (long)t;
		}
		long.TryParse(t.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long v);
		return v;
	}

	private static string S(JToken t)
	{
		return (t == null || t.Type == JTokenType.Null) ? string.Empty : t.ToString();
	}

	private static long NowMs()
	{
		return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
	}

	// The broker's clock now, from the PC clock and the skew measured on the Date header of its replies.
	private long ServerNowMs()
	{
		return NowMs() + Interlocked.Read(ref clockSkewMs);
	}

	// The Date header has whole-second resolution (the true time is within the following second):
	// aim for the middle, smooth over a few replies. Matching windows are wider than the residual error.
	private void NoteServerTime(DateTimeOffset date)
	{
		try
		{
			long server = (long)(date.UtcDateTime - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds + 500L;
			long sample = server - NowMs();
			long old = Interlocked.Read(ref clockSkewMs);
			Interlocked.Exchange(ref clockSkewMs, (old == 0L) ? sample : ((old * 7L + sample * 3L) / 10L));
		}
		catch
		{
		}
	}

	private HttpClient NewHttp()
	{
		try
		{
			ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		}
		catch
		{
		}
		try
		{
			ServicePoint sp = ServicePointManager.FindServicePoint(new Uri(BaseUrl));
			sp.UseNagleAlgorithm = false;
			sp.Expect100Continue = false;
			sp.ConnectionLimit = Math.Max(sp.ConnectionLimit, 16);
		}
		catch
		{
		}
		HttpClientHandler handler = new HttpClientHandler
		{
			AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
		};
		HttpClient c = new HttpClient(handler)
		{
			Timeout = TimeSpan.FromSeconds(20.0)
		};
		c.DefaultRequestHeaders.UserAgent.ParseAdd("DAAS-TradeLocker/1.0");
		return c;
	}

	private JObject Send(HttpMethod method, string path, JObject body, string limitType, bool auth = true, bool withAccount = true, bool retryAuth = true)
	{
		HttpClient c = http;
		if (c == null)
		{
			throw new InvalidOperationException("not connected");
		}
		if (auth)
		{
			try
			{
				EnsureToken();
			}
			catch (TlHttpException ex)
			{
				ex.NotSent = true;
				throw;
			}
		}
		limiter.Wait(limitType);
		using (HttpRequestMessage req = new HttpRequestMessage(method, BaseUrl + path))
		{
			if (auth)
			{
				req.Headers.TryAddWithoutValidation("Authorization", "Bearer " + accessToken);
			}
			if (withAccount && !string.IsNullOrEmpty(accNum))
			{
				req.Headers.TryAddWithoutValidation("accNum", accNum);
			}
			if (!string.IsNullOrWhiteSpace(DeveloperKey))
			{
				req.Headers.TryAddWithoutValidation("developer-api-key", DeveloperKey.Trim());
			}
			if (body != null)
			{
				req.Content = new StringContent(body.ToString(Formatting.None), Encoding.UTF8, "application/json");
			}
			HttpResponseMessage resp;
			try
			{
				resp = c.SendAsync(req).GetAwaiter().GetResult();
			}
			catch (TaskCanceledException)
			{
				throw new TlHttpException(0, "timeout: " + method.Method + " " + path);
			}
			catch (HttpRequestException ex)
			{
				TlHttpException te = new TlHttpException(0, "network: " + (ex.InnerException?.Message ?? ex.Message));
				if (ex.InnerException is WebException we && (we.Status == WebExceptionStatus.ConnectFailure || we.Status == WebExceptionStatus.NameResolutionFailure || we.Status == WebExceptionStatus.ProxyNameResolutionFailure))
				{
					te.NotSent = true;
				}
				throw te;
			}
			catch (Exception ex) when (!(ex is TlHttpException))
			{
				// Client disposed by a reconnect, aborted request: the broker may or may not have received it.
				throw new TlHttpException(0, "network: " + ex.Message);
			}
			using (resp)
			{
				if (resp.Headers.Date.HasValue)
				{
					NoteServerTime(resp.Headers.Date.Value);
				}
				string text;
				try
				{
					text = resp.Content == null ? string.Empty : resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				}
				catch (Exception ex)
				{
					throw new TlHttpException(0, "network: " + (ex.InnerException?.Message ?? ex.Message));
				}
				int code = (int)resp.StatusCode;
				if (code == 401 && auth && retryAuth)
				{
					WriteToLog("token rejected, logging in again");
					try
					{
						Login();
					}
					catch (TlHttpException lex)
					{
						// The 401 means this request was not executed.
						lex.NotSent = true;
						throw;
					}
					return Send(method, path, body, limitType, auth, withAccount, retryAuth: false);
				}
				if (code == 429)
				{
					throw new TlHttpException(429, "rate limited on " + path);
				}
				if (code < 200 || code >= 300)
				{
					throw new TlHttpException(code, "HTTP " + code + " " + path + ": " + Trim(text));
				}
				if (string.IsNullOrWhiteSpace(text))
				{
					return new JObject();
				}
				JObject o;
				try
				{
					o = JObject.Parse(text);
				}
				catch
				{
					// A success status with an unusable body: whether the request was executed is unknown (code 0).
					throw new TlHttpException(0, "bad JSON from " + path + ": " + Trim(text));
				}
				string s = S(o["s"]);
				if (s.Length > 0 && !s.Equals("ok", StringComparison.OrdinalIgnoreCase))
				{
					throw new TlHttpException(code, path + ": " + (S(o["errmsg"]).Length > 0 ? S(o["errmsg"]) : Trim(text)));
				}
				return o;
			}
		}
	}

	private static string Trim(string s)
	{
		s = (s ?? string.Empty).Replace("\r", " ").Replace("\n", " ");
		return s.Length > 300 ? (s.Substring(0, 300) + "...") : s;
	}

	// DAAS_CONNECTOR_DEBUG=1: connect and order errors are logged with the full exception (type, stack, inner exceptions)
	// instead of just the message.
	private static string Detail(Exception ex)
	{
		return System.Environment.GetEnvironmentVariable("DAAS_CONNECTOR_DEBUG") == "1" ? ex.ToString() : ex.Message;
	}

	private static DateTime JwtExpiry(string token)
	{
		try
		{
			string[] parts = token.Split('.');
			string p = parts[1].Replace('-', '+').Replace('_', '/');
			p = p.PadRight(p.Length + (4 - p.Length % 4) % 4, '=');
			JObject payload = JObject.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(p)));
			long exp = L(payload["exp"]);
			if (exp > 0)
			{
				return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(exp);
			}
		}
		catch
		{
		}
		return DateTime.UtcNow.AddMinutes(30.0);
	}

	private void Login()
	{
		JObject body = new JObject
		{
			["email"] = Email.Trim(),
			["password"] = Password,
			["server"] = Server.Trim()
		};
		JObject r = Send(HttpMethod.Post, "/auth/jwt/token", body, null, auth: false, withAccount: false);
		accessToken = S(r["accessToken"]);
		refreshToken = S(r["refreshToken"]);
		if (accessToken.Length == 0)
		{
			throw new TlHttpException(0, "login failed: no access token returned");
		}
		accessExpiresUtc = JwtExpiry(accessToken);
	}

	private void EnsureToken()
	{
		if (accessToken.Length == 0)
		{
			Login();
			return;
		}
		if (accessExpiresUtc - DateTime.UtcNow > TimeSpan.FromMinutes(5.0))
		{
			return;
		}
		lock (connectLock)
		{
			if (accessExpiresUtc - DateTime.UtcNow > TimeSpan.FromMinutes(5.0))
			{
				return;
			}
			try
			{
				JObject r = Send(HttpMethod.Post, "/auth/jwt/refresh", new JObject { ["refreshToken"] = refreshToken }, null, auth: false, withAccount: false);
				string a = S(r["accessToken"]);
				if (a.Length > 0)
				{
					accessToken = a;
					refreshToken = S(r["refreshToken"]).Length > 0 ? S(r["refreshToken"]) : refreshToken;
					accessExpiresUtc = JwtExpiry(accessToken);
					return;
				}
			}
			catch (Exception ex)
			{
				WriteToLog("token refresh failed (" + ex.Message + "), logging in again");
			}
			Login();
		}
	}

	private List<TlAccount> FetchAccounts()
	{
		JObject r = Send(HttpMethod.Get, "/auth/jwt/all-accounts", null, "GET_ACCOUNTS", auth: true, withAccount: false);
		List<TlAccount> list = new List<TlAccount>();
		foreach (JToken a in (r["accounts"] as JArray) ?? new JArray())
		{
			list.Add(new TlAccount
			{
				Id = S(a["id"]),
				AccNum = S(a["accNum"]),
				Name = S(a["name"]),
				Currency = S(a["currency"]),
				Balance = S(a["accountBalance"]),
				Status = S(a["status"])
			});
		}
		return list;
	}

	private TlAccount PickAccount(List<TlAccount> list)
	{
		if (list.Count == 0)
		{
			throw new TlHttpException(0, "this login has no TradeLocker accounts on server " + Server);
		}
		string want = (Account ?? string.Empty).Trim().TrimStart('#');
		if (want.Length == 0)
		{
			return list[0];
		}
		return list.FirstOrDefault(a => a.Id == want) ?? list.FirstOrDefault(a => a.AccNum == want) ?? list.FirstOrDefault(a => a.Name.Equals(want, StringComparison.OrdinalIgnoreCase)) ?? throw new TlHttpException(0, "account '" + want + "' not found; available: " + string.Join(" | ", list.Select(a => a.ToString())));
	}

	// Login and list the accounts (and the chosen account's instruments) without connecting.
	// For the session window's Test button; runs on a worker thread.
	public string Probe(out List<TlAccount> accounts, out List<string[]> instruments)
	{
		accounts = new List<TlAccount>();
		instruments = new List<string[]>();
		HttpClient old = http;
		http = NewHttp();
		try
		{
			accessToken = string.Empty;
			Login();
			accounts = FetchAccounts();
			TlAccount acc = PickAccount(accounts);
			accountId = acc.Id;
			accNum = acc.AccNum;
			JObject r = Send(HttpMethod.Get, "/trade/accounts/" + accountId + "/instruments", null, "GET_INSTRUMENTS");
			foreach (JToken t in (r["d"]?["instruments"] as JArray) ?? new JArray())
			{
				instruments.Add(new string[2] { S(t["name"]), S(t["type"]) });
			}
			return "OK: account #" + acc.AccNum + " (" + acc.Name + ", " + acc.Currency + "), " + instruments.Count + " instruments";
		}
		finally
		{
			http?.Dispose();
			http = old;
			accessToken = string.Empty;
		}
	}

	// ---------------------------------------------------------------- connect

	public Task Connect()
	{
		userDisconnected = false;
		// "Connect all" on a session that is already live must not tear it down (that drops orders in flight).
		if (status == ConnectionStatus.CONNECTED || status == ConnectionStatus.CONNECTING)
		{
			return Task.CompletedTask;
		}
		lock (reconnectLock)
		{
			reconnectFailures = 0;
		}
		return Task.Run((Action)ConnectCore);
	}

	// A request refused for rate limiting was not executed: during connect it is simply tried again.
	private T RetryRateLimited<T>(int gen, Func<T> f)
	{
		for (int attempt = 0; ; attempt++)
		{
			try
			{
				return f();
			}
			catch (TlHttpException ex) when (ex.Code == 429 && attempt < 6 && gen == generation)
			{
				if (attempt == 0)
				{
					WriteToLog("Connect: " + ex.Message + ", retrying");
				}
				Thread.Sleep(1500 * (attempt + 1));
			}
		}
	}

	private void RetryRateLimitedAction(int gen, Action a)
	{
		RetryRateLimited<bool>(gen, delegate
		{
			a();
			return true;
		});
	}

	private void ConnectCore()
	{
		int gen;
		lock (connectLock)
		{
			if (status == ConnectionStatus.CONNECTING)
			{
				return;
			}
			gen = Interlocked.Increment(ref generation);
			StopReconnect();
			status = ConnectionStatus.CONNECTING;
		}
		SetStatus(ConnectionStatus.CONNECTING);
		bool loginDone = false;
		try
		{
			WriteToLog("Connecting to " + BaseUrl + " (server " + Server + ")");
			http?.Dispose();
			http = NewHttp();
			accessToken = string.Empty;
			RetryRateLimitedAction(gen, Login);
			authFailed = false;
			loginDone = true;
			List<TlAccount> accounts = RetryRateLimited(gen, FetchAccounts);
			TlAccount acc = PickAccount(accounts);
			if (accountId.Length > 0 && accountId != acc.Id)
			{
				// Another account: orders and positions of the old one mean nothing here.
				ForgetAccount("the account changed");
			}
			accountId = acc.Id;
			accNum = acc.AccNum;
			AccountCurrency = acc.Currency;
			AccountName = acc.Name;
			WriteToLog("Logged in. Account #" + acc.AccNum + " id " + acc.Id + " " + acc.Name + " " + acc.Currency + " (" + accounts.Count + " account(s) on this login)");
			RetryRateLimitedAction(gen, LoadConfig);
			RetryRateLimitedAction(gen, LoadInstruments);
			MapSymbols();
			quoteErrors = 0;
			RetryRateLimitedAction(gen, RefreshAccountState);
			RetryRateLimitedAction(gen, RefreshPositions);
			lock (pending)
			{
				// Orders in flight stay (they are confirmed after the reconnect), and so do the positions they may have opened.
				long now = NowMs();
				foreach (TlPending x in pending)
				{
					x.GraceFromMs = now;
				}
				foreach (TlPosition p in positions)
				{
					if (!pending.Any(x => !x.Close && !x.Done && PositionMatches(x, p)))
					{
						reportedPositions.Add(p.Id);
					}
				}
				if (pending.Count > 0)
				{
					WriteToLog("Reconnected with " + pending.Count + " order(s) in flight, confirming them now");
				}
			}
			if (gen != generation)
			{
				return;
			}
			lock (reconnectLock)
			{
				connectedAtMs = NowMs();
			}
			SetStatus(ConnectionStatus.CONNECTED);
			WriteToLog("Connected");
			StartStream(gen);
			StartPush(gen);
			new Thread(() => QuoteLoop(gen))
			{
				IsBackground = true,
				Name = "TradeLocker quotes"
			}.Start();
			new Thread(() => WorkLoop(gen))
			{
				IsBackground = true,
				Name = "TradeLocker orders"
			}.Start();
		}
		catch (Exception ex)
		{
			// TradeLocker refuses a wrong email/password/server with HTTP 400 on /auth/jwt/token, so any
			// 4xx before the login succeeded (except rate limit / timeout) counts as refused credentials.
			if (ex is TlHttpException refused && (refused.Code == 401 || refused.Code == 403 || (!loginDone && refused.Code >= 400 && refused.Code < 500 && refused.Code != 408 && refused.Code != 429)))
			{
				authFailed = true;
			}
			WriteToLog("Connect failed: " + Detail(ex));
			if (gen == generation)
			{
				SetStatus(ConnectionStatus.BROKEN);
				ScheduleReconnect();
			}
		}
	}

	// New account: forget everything that belonged to the old one.
	private void ForgetAccount(string why)
	{
		List<TlPending> old;
		lock (pending)
		{
			old = pending.Where(x => !x.Done).ToList();
			foreach (TlPending x in old)
			{
				x.Done = true;
			}
			pending.Clear();
			reportedPositions.Clear();
			usedOrderIds.Clear();
		}
		lock (closeLock)
		{
			closeBooked.Clear();
			daasPositions.Clear();
			vanished.Clear();
		}
		lock (positionsLock)
		{
			positions = new List<TlPosition>();
		}
		if (old.Count > 0)
		{
			WriteToLog("Dropping " + old.Count + " unconfirmed order(s) of the previous account (" + why + ")");
			Task.Run(delegate
			{
				foreach (TlPending x in old)
				{
					RejectEvent(x, "TradeLocker: " + why + " before the order was confirmed", ordStatus.REJECTED);
				}
			});
		}
	}

	public Task Disconnect()
	{
		userDisconnected = true;
		Interlocked.Increment(ref generation);
		StopReconnect();
		FailUnsent("disconnected before the order was sent");
		lock (pending)
		{
			if (pending.Count > 0)
			{
				WriteToLog("Disconnect with " + pending.Count + " order(s) in flight: kept, they are confirmed after the next connect (check them at the broker meanwhile)");
			}
		}
		status = ConnectionStatus.DISCONNECTED;
		WriteToLog("Disconnected");
		SetStatus(ConnectionStatus.DISCONNECTED);
		return Task.CompletedTask;
	}

	// Delay before reconnect attempt number `failures` (0 = first): 0.5 s, 1 s, 2 s ... capped at 30 s. After a refused login
	// (401/403) at least 60 s, so wrong credentials do not hammer the broker's login rate limit.
	private static int ReconnectDelayMs(int failures, bool authFailed)
	{
		int delay = (failures >= 6) ? 30000 : Math.Min(500 << Math.Max(failures, 0), 30000);
		return authFailed ? Math.Max(delay, 60000) : delay;
	}

	private void ScheduleReconnect()
	{
		if (userDisconnected)
		{
			return;
		}
		StopReconnect();
		int delay;
		bool auth;
		lock (reconnectLock)
		{
			// A session that stayed up for a while starts over at 0.5 s; one that broke right after connecting keeps backing off.
			if (connectedAtMs != 0L && NowMs() - connectedAtMs >= 30000L)
			{
				reconnectFailures = 0;
			}
			connectedAtMs = 0L;
			auth = authFailed;
			delay = ReconnectDelayMs(reconnectFailures, auth);
			reconnectFailures++;
		}
		WriteToLog("Reconnecting in " + (delay / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + " s" + (auth ? " (login was refused: waiting at least 60 s between attempts)" : string.Empty));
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

	private void Broken(int gen, string why)
	{
		lock (connectLock)
		{
			if (gen != generation || status != ConnectionStatus.CONNECTED)
			{
				return;
			}
			Interlocked.Increment(ref generation);
			status = ConnectionStatus.BROKEN;
		}
		WriteToLog("Connection broken: " + why);
		FailUnsent("connection lost before the order was sent");
		SetStatus(ConnectionStatus.BROKEN);
		ScheduleReconnect();
	}

	private void LoadConfig()
	{
		JObject r = Send(HttpMethod.Get, "/trade/config", null, "GET_CONFIG");
		JObject d = r["d"] as JObject ?? new JObject();
		columns = new Dictionary<string, Dictionary<string, int>>(StringComparer.Ordinal);
		foreach (string cfg in new string[5] { "positionsConfig", "ordersConfig", "ordersHistoryConfig", "filledOrdersConfig", "accountDetailsConfig" })
		{
			Dictionary<string, int> map = new Dictionary<string, int>(StringComparer.Ordinal);
			JArray cols = d[cfg]?["columns"] as JArray;
			if (cols != null)
			{
				for (int i = 0; i < cols.Count; i++)
				{
					string id = S(cols[i]["id"]);
					if (id.Length > 0 && !map.ContainsKey(id))
					{
						map[id] = i;
					}
				}
			}
			columns[cfg] = map;
		}
		List<string> shown = new List<string>();
		foreach (JToken rl in (d["rateLimits"] as JArray) ?? new JArray())
		{
			string type = S(rl["rateLimitType"]);
			int limit = (int)L(rl["limit"]);
			int num = (int)Math.Max(1L, L(rl["intervalNum"]));
			int unitMs = S(rl["measure"]).Equals("MINUTES", StringComparison.OrdinalIgnoreCase) ? 60000 : 1000;
			if (type.Length > 0 && limit > 0)
			{
				limiter.Set(type, limit, num * unitMs);
				if (type == "QUOTES" || type == "PLACE_ORDER" || type == "GET_ORDERS_HISTORY" || type == "GET_POSITIONS")
				{
					shown.Add(type + " " + limit + "/" + num + (unitMs == 1000 ? "s" : "min"));
				}
			}
		}
		if (shown.Count > 0)
		{
			WriteToLog("Rate limits: " + string.Join(", ", shown));
		}
	}

	private void LoadInstruments()
	{
		JObject r = Send(HttpMethod.Get, "/trade/accounts/" + accountId + "/instruments", null, "GET_INSTRUMENTS");
		Dictionary<string, TlInstrument> byName = new Dictionary<string, TlInstrument>(StringComparer.OrdinalIgnoreCase);
		Dictionary<long, TlInstrument> byId = new Dictionary<long, TlInstrument>();
		foreach (JToken t in (r["d"]?["instruments"] as JArray) ?? new JArray())
		{
			TlInstrument inst = new TlInstrument
			{
				Id = L(t["tradableInstrumentId"]),
				Name = S(t["name"]),
				Type = S(t["type"])
			};
			foreach (JToken route in (t["routes"] as JArray) ?? new JArray())
			{
				string type = S(route["type"]);
				string id = S(route["id"]);
				if (type.Equals("INFO", StringComparison.OrdinalIgnoreCase))
				{
					inst.InfoRoutes.Add(id);
				}
				else if (type.Equals("TRADE", StringComparison.OrdinalIgnoreCase))
				{
					inst.TradeRoutes.Add(id);
				}
			}
			if (inst.Id == 0L || inst.Name.Length == 0)
			{
				continue;
			}
			if (!byName.ContainsKey(inst.Name))
			{
				byName[inst.Name] = inst;
			}
			byId[inst.Id] = inst;
		}
		instrumentsByName = byName;
		instrumentsById = byId;
		WriteToLog(byName.Count + " instruments available");
	}

	private static string Norm(string s)
	{
		StringBuilder sb = new StringBuilder();
		foreach (char ch in s ?? string.Empty)
		{
			if (char.IsLetterOrDigit(ch))
			{
				sb.Append(char.ToUpperInvariant(ch));
			}
		}
		return sb.ToString();
	}

	private TlInstrument FindInstrument(string symbol)
	{
		if (string.IsNullOrEmpty(symbol))
		{
			return null;
		}
		if (instrumentsByName.TryGetValue(symbol, out TlInstrument inst))
		{
			return inst;
		}
		string n = Norm(symbol);
		List<TlInstrument> same = instrumentsByName.Values.Where(i => Norm(i.Name) == n).ToList();
		if (same.Count == 1)
		{
			return same[0];
		}
		List<TlInstrument> prefixed = instrumentsByName.Values.Where(i => Norm(i.Name).StartsWith(n, StringComparison.Ordinal)).ToList();
		return prefixed.Count == 1 ? prefixed[0] : null;
	}

	private void MapSymbols()
	{
		Dictionary<string, TlInstrument> map = new Dictionary<string, TlInstrument>(StringComparer.Ordinal);
		List<string> missing = new List<string>();
		foreach (GClass47 s in SymbolsList.ToArray())
		{
			TlInstrument inst = FindInstrument(s.Name);
			if (inst == null)
			{
				missing.Add(s.Name);
				continue;
			}
			map[s.Name] = inst;
			if (!inst.Name.Equals(s.Name, StringComparison.Ordinal))
			{
				WriteToLog(s.Name + " -> TradeLocker " + inst.Name);
			}
		}
		symbolMap = map;
		WriteToLog("Symbols: " + map.Count + " mapped" + (missing.Count > 0 ? (", not on this account: " + string.Join(", ", missing)) : string.Empty));
	}

	private TlInstrument Resolve(string symbol)
	{
		if (symbol != null && symbolMap.TryGetValue(symbol, out TlInstrument inst))
		{
			return inst;
		}
		inst = FindInstrument(symbol);
		if (inst != null && symbol != null)
		{
			Dictionary<string, TlInstrument> map = new Dictionary<string, TlInstrument>(symbolMap, StringComparer.Ordinal);
			map[symbol] = inst;
			symbolMap = map;
		}
		return inst;
	}

	private void LoadDetails(TlInstrument inst)
	{
		if (inst.DetailsLoaded)
		{
			return;
		}
		if (inst.InfoRoutes.Count == 0)
		{
			// Nothing to ask: permanent for this instrument.
			inst.DetailsLoaded = true;
			WriteToLog("details for " + inst.Name + " not available: no INFO route");
			return;
		}
		// Throws on HTTP/network errors; the caller (LoadNextDetails) decides between retry and giving up.
		JObject r = Send(HttpMethod.Get, "/trade/instruments/" + inst.Id + "?routeId=" + inst.InfoRoutes[0] + "&locale=en", null, "GET_INSTRUMENT_DETAILS");
		JObject d = r["d"] as JObject;
		if (d == null)
		{
			inst.DetailsLoaded = true;
			WriteToLog("details for " + inst.Name + " not available: response without details");
			return;
		}
		if (D(d["lotStep"]) > 0.0)
		{
			inst.LotStep = D(d["lotStep"]);
		}
		if (D(d["minLot"]) > 0.0)
		{
			inst.MinLot = D(d["minLot"]);
		}
		if (D(d["maxLot"]) > 0.0)
		{
			inst.MaxLot = D(d["maxLot"]);
		}
		// Without a step or a minimum the platform gave no lot rules: they stay unknown.
		inst.LotRulesKnown = inst.LotStep > 0.0 || inst.MinLot > 0.0;
		// tickSize is a list of price bands; the first band's size is the quoting precision.
		JToken tick = d["tickSize"];
		if (tick is JArray arr && arr.Count > 0)
		{
			tick = (arr[0] is JObject band) ? (band["tickSize"] ?? band["value"] ?? band["size"]) : arr[0];
		}
		double tickValue = D(tick);
		if (tickValue > 0.0 && tickValue < 1.0)
		{
			inst.TickDigits = (int)Math.Round(-Math.Log10(tickValue));
		}
		else if (tickValue >= 1.0)
		{
			inst.TickDigits = 0;
		}
		// Units per 1.0 lot: "lotSize" in the TradeLocker API ("contractSize" accepted as well).
		double contract = D(d["lotSize"]);
		if (!(contract > 0.0))
		{
			contract = D(d["contractSize"]);
		}
		if (contract > 0.0)
		{
			inst.ContractSize = contract;
		}
		string quoting = S(d["quotingCurrency"]);
		if (quoting.Length > 0)
		{
			inst.QuotingCurrency = quoting.Trim().ToUpperInvariant();
		}
		inst.DetailsLoaded = true;
	}

	// ---------------------------------------------------------------- quotes

	private void QuoteLoop(int gen)
	{
		Dictionary<string, long> lastPoll = new Dictionary<string, long>();
		Stopwatch sw = Stopwatch.StartNew();
		int index = 0;
		int limitStreak = 0;
		int gapMs = 0;
		int okStreak = 0;
		while (gen == generation)
		{
			try
			{
				// Symbols the price stream delivers are not polled. Subscribed symbols that stay silent
				// (closed market) are polled slowly, everything else at the normal rate.
				GClass47[] list = SymbolsList.ToArray().Where(s => s != null && symbolMap.ContainsKey(s.Name) && !StreamCovers(s.Name)).ToArray();
				if (list.Length == 0)
				{
					Thread.Sleep(200);
					continue;
				}
				if (pollSlowUntil > sw.ElapsedMilliseconds)
				{
					Thread.Sleep(50);
					continue;
				}
				GClass47 sym = null;
				for (int k = 0; k < list.Length; k++)
				{
					GClass47 cand = list[(index + k) % list.Length];
					int every = StreamSilent(cand.Name) ? Math.Max(QuoteIntervalMs, SilentPollMs) : QuoteIntervalMs;
					if (every <= 0 || !lastPoll.TryGetValue(cand.Name, out long last) || sw.ElapsedMilliseconds - last >= every)
					{
						sym = cand;
						index = (index + k + 1) % list.Length;
						break;
					}
				}
				if (sym == null)
				{
					Thread.Sleep(20);
					continue;
				}
				lastPoll[sym.Name] = sw.ElapsedMilliseconds;
				PollQuote(sym, symbolMap[sym.Name]);
				quoteErrors = 0;
				limitStreak = 0;
				if (gapMs > 0)
				{
					// Recover the request rate slowly after the server limited us.
					if (++okStreak >= 20)
					{
						okStreak = 0;
						gapMs = gapMs <= 250 ? 0 : gapMs / 2;
					}
					if (gapMs > 0)
					{
						Thread.Sleep(gapMs);
					}
				}
			}
			catch (ThreadAbortException)
			{
				return;
			}
			catch (Exception ex)
			{
				if (gen != generation)
				{
					return;
				}
				if (ex is TlHttpException h && h.Code == 429)
				{
					// Rate limited: back off exponentially (1.5 s doubling to 30 s, reset by the next success)
					// and keep a gap between requests afterwards; not a broken connection.
					int backoff = Math.Min(30000, 1500 << Math.Min(limitStreak, 5));
					limitStreak++;
					pollSlowUntil = sw.ElapsedMilliseconds + backoff;
					gapMs = Math.Min(2000, Math.Max(250, gapMs * 2));
					okStreak = 0;
					if (++rateLimitedPolls == 1 || rateLimitedPolls % 50 == 0)
					{
						WriteToLog("price polling rate limited (" + rateLimitedPolls + "x so far), pausing " + (backoff / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + " s");
					}
					continue;
				}
				int n = Interlocked.Increment(ref quoteErrors);
				if (n == 1 || n % 20 == 0)
				{
					WriteToLog("quote error (" + n + "): " + ErrText(ex));
				}
				if (n >= 30)
				{
					Broken(gen, "30 quote requests failed in a row");
					return;
				}
				Thread.Sleep(Math.Min(2000, 100 * n));
			}
		}
	}

	private void PollQuote(GClass47 sym, TlInstrument inst)
	{
		if (inst.InfoRoutes.Count == 0)
		{
			return;
		}
		JObject r;
		try
		{
			r = Send(HttpMethod.Get, "/trade/quotes?routeId=" + inst.InfoRoutes[0] + "&tradableInstrumentId=" + inst.Id, null, "QUOTES");
		}
		catch (TlHttpException ex) when (ex.Code >= 400 && ex.Code != 429 && inst.InfoRoutes.Count > 1)
		{
			// Some accounts list several INFO routes and only one answers; rotate to the next.
			inst.InfoRoutes.Add(inst.InfoRoutes[0]);
			inst.InfoRoutes.RemoveAt(0);
			throw;
		}
		JObject d = r["d"] as JObject;
		if (d == null)
		{
			return;
		}
		ApplyQuote(sym, D(d["bp"]), D(d["ap"]), D(d["bs"]), D(d["as"]));
	}

	// Sizes below 0 = not given (the stream has none).
	private void ApplyQuote(GClass47 sym, double bid, double ask, double bidSize, double askSize)
	{
		if (bid <= 0.0 || ask <= 0.0)
		{
			return;
		}
		double oldBid = sym.double_4;
		double oldAsk = sym.double_5;
		sym.double_4 = bid;
		sym.double_5 = ask;
		if (bidSize >= 0.0)
		{
			sym.double_6 = bidSize;
		}
		if (askSize >= 0.0)
		{
			sym.double_7 = askSize;
		}
		sym.dateTime_0 = DateTime.Now;
		sym.dateTime_1 = DateTime.Now;
		double eps = Math.Pow(10.0, -Math.Max(sym.NumDigits, 0) - 1);
		if (Math.Abs(bid - oldBid) <= eps && Math.Abs(ask - oldAsk) <= eps)
		{
			return;
		}
		try
		{
			OnNewQuote?.Invoke(this, sym);
		}
		catch (Exception ex)
		{
			WriteToLog("quote handler error on " + sym.Name + ": " + ex.Message);
		}
	}

	// ---------------------------------------------------------------- orders

	private string NextClientId(string prefix)
	{
		return prefix + Interlocked.Increment(ref clientSeq).ToString(CultureInfo.InvariantCulture);
	}

	// Lot size for the instrument. While its lot rules are unknown: rounded to 0.01, no min/max (no invented defaults).
	// Below the minimum lot it fails (why = reason) instead of being raised to the minimum.
	private static bool SnapLots(double lots, TlInstrument inst, out double qty, out string why)
	{
		return TlLots.Snap(lots, inst.LotRulesKnown, inst.LotStep, inst.MinLot, inst.MaxLot, out qty, out why);
	}

	// An order that is refused here, before anything is sent: logged, and reported as REJECTED like any other refusal.
	private void RejectLocally(TlPending p, string why)
	{
		WriteToLog((p.Close ? "Close " : "Order ") + p.ClientId + " " + why);
		Task.Run(delegate
		{
			Reject(p, why);
		});
	}

	private static string Strategy(string comment)
	{
		string s = new string((comment ?? string.Empty).Where(ch => ch >= ' ' && ch < '\u007f').ToArray()).Trim();
		return s.Length > 31 ? s.Substring(0, 31) : s;
	}

	public bool SendOrder(FXOrder Order)
	{
		if (status != ConnectionStatus.CONNECTED)
		{
			return false;
		}
		TlInstrument inst = Resolve(Order.Symbol);
		if (inst == null || inst.TradeRoutes.Count == 0)
		{
			WriteToLog("SendOrder: " + Order.Symbol + " is not tradable on this TradeLocker account");
			return false;
		}
		LastOrderSendTime = DateTime.Now;
		Order.TimeSent = DateTime.Now;
		Order.ClientOrderId = NextClientId("TL");
		double qty;
		string lotWhy;
		bool lotsOk = SnapLots(Order.Volume, inst, out qty, out lotWhy);
		TlPending p = new TlPending
		{
			ClientId = Order.ClientOrderId,
			Order = new FXOrder(Order),
			Inst = inst,
			Qty = qty,
			Side = (Order.Side == ordSide.SELL) ? "sell" : "buy",
			SentMs = NowMs(),
			SentServerMs = ServerNowMs(),
			AccountId = accountId
		};
		if (!lotsOk)
		{
			RejectLocally(p, "TradeLocker: order not sent: " + lotWhy);
			return true;
		}
		if (Order.Type == ordType.LIMIT)
		{
			WriteToLog("note: " + Order.ClientOrderId + " is a limit order at " + Num(Order.LimitPrice) + ": sent as a market order if the market is not beyond the limit, rejected otherwise");
		}
		else if (Order.Type != ordType.MARKET)
		{
			WriteToLog("note: TradeLocker " + Order.Type + " orders are not supported, " + Order.ClientOrderId + " is sent as a market order");
		}
		lock (pending)
		{
			pending.Add(p);
		}
		int gen = generation;
		Task.Run(delegate
		{
			PlaceOpen(p, gen);
		});
		WriteToLog("Send " + p.ClientId + " " + p.Side + " " + Num(p.Qty) + " " + Order.Symbol + " @ " + Num(Order.RequestedPrice));
		return true;
	}

	// Orders are market IOC (nothing rests at the broker), so a LIMIT order is guarded by its price instead:
	// when the market is already beyond the limit it is refused here rather than sent at market.
	// Null = go ahead.
	private string LimitGuard(TlPending p)
	{
		FXOrder o = p.Order;
		if (o.Type != ordType.LIMIT || o.LimitPrice <= 0.0)
		{
			return null;
		}
		bool buy = p.Side == "buy";
		GClass47 sym = GetSymbolByName(o.Symbol);
		double px = (sym == null) ? 0.0 : (buy ? sym.double_5 : sym.double_4);
		if (px <= 0.0 || (DateTime.Now - sym.dateTime_0).TotalSeconds > 120.0)
		{
			return o.TimeInForce + " limit " + Num(o.LimitPrice) + " not checked: no current price for " + o.Symbol;
		}
		double eps = Math.Pow(10.0, -Math.Max(sym.NumDigits, 0) - 1);
		if (buy ? (px > o.LimitPrice + eps) : (px < o.LimitPrice - eps))
		{
			return o.TimeInForce + " limit not filled: " + (buy ? "ask " : "bid ") + Num(px) + " is beyond the limit " + Num(o.LimitPrice);
		}
		return null;
	}

	// The request may go out now. Marks the order as on the wire under the lock the disconnect handling takes to
	// reject orders that were not sent: an order is either rejected before this or never rejected without proof.
	private bool BeginPost(TlPending p, int gen)
	{
		lock (pending)
		{
			if (p.Done)
			{
				return false;
			}
			if (gen == generation && status == ConnectionStatus.CONNECTED)
			{
				p.Posting = true;
				return true;
			}
		}
		Reject(p, "TradeLocker: connection lost before the order was sent");
		return false;
	}

	// The reply to the request was lost or is not understood (timeout, network error, 5xx, 2xx without a usable body):
	// the broker may have executed it. A refusal (4xx) or a request that never left (login, connect failure) is not.
	private static bool OutcomeUnknown(Exception ex)
	{
		return ex is TlHttpException h && !h.NotSent && (h.Code == 0 || h.Code >= 500);
	}

	private void PlaceOpen(TlPending p, int gen)
	{
		// Where the placement time goes: waiting for a thread-pool thread, then the request(s) (rate limiter, token, HTTP).
		long started = NowMs();
		long requestMs = 0L;
		int rateLimited = 0;
		try
		{
			string guard = LimitGuard(p);
			if (guard != null)
			{
				WriteToLog("Order " + p.ClientId + " not sent: " + guard);
				Reject(p, guard);
				return;
			}
			JObject body = new JObject
			{
				["qty"] = Num(p.Qty),
				["routeId"] = p.Inst.TradeRoutes[0],
				["side"] = p.Side,
				["validity"] = "IOC",
				["type"] = "market",
				["tradableInstrumentId"] = p.Inst.Id.ToString(CultureInfo.InvariantCulture)
			};
			if (p.Order.RealStopLoss > 0.0)
			{
				body["stopLoss"] = Num(p.Order.RealStopLoss);
				body["stopLossType"] = "absolute";
			}
			if (p.Order.RealTakeProfit > 0.0)
			{
				body["takeProfit"] = Num(p.Order.RealTakeProfit);
				body["takeProfitType"] = "absolute";
			}
			string sid = Strategy(p.Order.Comment);
			if (sid.Length > 0)
			{
				body["strategyId"] = sid;
			}
			JObject r = null;
			for (int attempt = 0; ; attempt++)
			{
				if (!BeginPost(p, gen))
				{
					return;
				}
				long t0 = NowMs();
				try
				{
					r = Send(HttpMethod.Post, "/trade/accounts/" + accountId + "/orders", body, "PLACE_ORDER");
					requestMs += NowMs() - t0;
					break;
				}
				catch (TlHttpException rl) when (rl.Code == 429 && attempt < 3)
				{
					// Refused for rate limiting: not executed, so it is tried again.
					requestMs += NowMs() - t0;
					rateLimited++;
					lock (pending)
					{
						p.Posting = false;
					}
					Thread.Sleep(150 * (attempt + 1));
				}
			}
			string orderId = S(r["d"]?["orderId"]);
			if (orderId.Length == 0)
			{
				throw new TlHttpException(0, "no orderId in reply: " + Trim(r.ToString(Formatting.None)));
			}
			p.OrderId = orderId;
			UseOrder(orderId);
			p.Placed = true;
			WriteToLog("Order " + p.ClientId + " placed, TradeLocker order " + orderId + " (" + (NowMs() - p.SentMs) + " ms: queued " + (started - p.SentMs) + ", request " + requestMs + (rateLimited > 0 ? (", " + rateLimited + "x rate limited (429) and retried") : string.Empty) + ")");
			CheckEarlyPush(p);
		}
		catch (Exception ex)
		{
			if (OutcomeUnknown(ex))
			{
				// Never rejected while it may have filled: matched in the history and positions, a late fill is reported.
				p.Unknown = true;
				p.Placed = true;
				WriteToLog("Order " + p.ClientId + " outcome unknown (" + Detail(ex) + "), looking for it in the order history and positions");
				return;
			}
			WriteToLog("Order " + p.ClientId + " failed: " + Detail(ex));
			Reject(p, ex.Message);
		}
	}

	public bool CloseOrder(FXOrder Order)
	{
		return Close(Order, 0.0);
	}

	public bool CloseOrderPart(FXOrder Order, double volume)
	{
		return Close(Order, volume);
	}

	private bool Close(FXOrder Order, double partLots)
	{
		if (status != ConnectionStatus.CONNECTED)
		{
			return false;
		}
		string positionId = string.IsNullOrEmpty(Order.ExchangeOrderId) ? Order.PositionId : Order.ExchangeOrderId;
		if (string.IsNullOrEmpty(positionId))
		{
			WriteToLog("CloseOrder: no position id on " + Order.Symbol + " order");
			return false;
		}
		TlInstrument inst = Resolve(Order.Symbol);
		TlPosition pos = positions.FirstOrDefault(x => x.Id == positionId);
		if (inst == null && pos != null)
		{
			instrumentsById.TryGetValue(pos.InstrumentId, out inst);
		}
		if (inst == null)
		{
			WriteToLog("CloseOrder: " + Order.Symbol + " is not on this TradeLocker account");
			return false;
		}
		lock (pending)
		{
			if (pending.Any(x => x.Close && !x.Done && x.PositionId == positionId))
			{
				WriteToLog("CloseOrder: position " + positionId + " is already being closed");
				return false;
			}
		}
		LastOrderSendTime = DateTime.Now;
		Order.ClientOrderId = NextClientId("TLC");
		string closingSide = (pos != null) ? (pos.Side.Equals("buy", StringComparison.OrdinalIgnoreCase) ? "sell" : "buy") : ((Order.Side == ordSide.SELL) ? "sell" : "buy");
		TlPending p = new TlPending
		{
			Close = true,
			ClientId = Order.ClientOrderId,
			Order = new FXOrder(Order),
			Inst = inst,
			Qty = 0.0,
			PositionId = positionId,
			Side = closingSide,
			SentMs = NowMs(),
			SentServerMs = ServerNowMs(),
			AccountId = accountId
		};
		if (partLots > 0.0)
		{
			// A partial close is never turned into a full close: below the minimum it is rejected.
			if (!SnapLots(partLots, inst, out double partQty, out string partWhy))
			{
				RejectLocally(p, "TradeLocker: partial close not sent: " + partWhy);
				return true;
			}
			p.Qty = partQty;
		}
		lock (pending)
		{
			pending.Add(p);
		}
		int gen = generation;
		Task.Run(delegate
		{
			PlaceClose(p, gen);
		});
		WriteToLog("Close " + p.ClientId + " position " + positionId + " " + Order.Symbol + (p.Qty > 0.0 ? (" " + Num(p.Qty) + " lots") : " (all)") + " @ " + Num(Order.RequestedPrice));
		return true;
	}

	private static bool PositionNotFound(Exception ex)
	{
		if (ex is TlHttpException h && h.Code == 404)
		{
			return true;
		}
		string m = ex.Message;
		return m.IndexOf("not found", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("does not exist", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("already closed", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private void PlaceClose(TlPending p, int gen)
	{
		// A close is never handed back to the strategy because of a rate limit: retried here.
		for (int attempt = 0; ; attempt++)
		{
			if (!BeginPost(p, gen))
			{
				return;
			}
			try
			{
				// /trade/config has no rate limit for closing; don't delay it behind another bucket.
				Send(HttpMethod.Delete, "/trade/positions/" + p.PositionId, new JObject { ["qty"] = Num(p.Qty) }, null);
				p.Placed = true;
				WriteToLog("Close " + p.ClientId + " accepted (" + (NowMs() - p.SentMs) + " ms" + (attempt > 0 ? (", after " + attempt + " rate-limited tries") : string.Empty) + ")");
				return;
			}
			catch (Exception ex)
			{
				if (ex is TlHttpException rl && rl.Code == 429 && attempt < 8)
				{
					lock (pending)
					{
						p.Posting = false;
					}
					Thread.Sleep(150 * (attempt + 1));
					continue;
				}
				// Already closed (e.g. by the broker, or a close that went through): find how it closed.
				// Only "not found" means that; any other refusal (a rejected partial close) is a rejection.
				if (PositionNotFound(ex))
				{
					WriteToLog("Close " + p.ClientId + ": position " + p.PositionId + " is no longer open (" + ex.Message + "), looking up how it closed");
					p.Placed = true;
					return;
				}
				if (OutcomeUnknown(ex))
				{
					// The close may have been executed: the position list decides.
					p.Unknown = true;
					p.Placed = true;
					WriteToLog("Close " + p.ClientId + " outcome unknown (" + Detail(ex) + "), checking the position");
					return;
				}
				WriteToLog("Close " + p.ClientId + " failed: " + Detail(ex));
				Reject(p, ex.Message);
				return;
			}
		}
	}

	// Nothing rests at the broker (orders are market IOC), so the only order that can still be cancelled is
	// one whose request has not gone out yet. Anything else is already final at the broker: false.
	public bool CancelOrder(FXOrder Order)
	{
		TlPending p;
		lock (pending)
		{
			p = pending.FirstOrDefault(x => !x.Close && !x.Done && !x.Posting && !x.Placed && (x.ClientId == Order.ClientOrderId || (!string.IsNullOrEmpty(Order.ExchangeOrderId) && x.OrderId == Order.ExchangeOrderId)));
			if (p == null)
			{
				return false;
			}
			p.Cancelled = true;
			p.Done = true;
			pending.Remove(p);
		}
		WriteToLog("Order " + p.ClientId + " cancelled before it was sent");
		Task.Run(delegate
		{
			RejectEvent(p, "cancelled", ordStatus.CANCELED);
		});
		return true;
	}

	private void Reject(TlPending p, string why, ordStatus status = ordStatus.REJECTED)
	{
		lock (pending)
		{
			if (p.Done)
			{
				return;
			}
			p.Done = true;
			pending.Remove(p);
		}
		RejectEvent(p, why, status);
	}

	// The rejection (or cancellation) event of an order already marked done.
	private void RejectEvent(TlPending p, string why, ordStatus status)
	{
		try
		{
			// Never report before SendOrder/CloseOrder has returned to the strategy.
			long wait = 50L - (NowMs() - p.SentMs);
			if (wait > 0L)
			{
				Thread.Sleep((int)wait);
			}
			FXOrder f = new FXOrder();
			f.ClientOrderId = p.ClientId;
			f.ExchangeOrderId = p.Close ? p.PositionId : string.Empty;
			f.PositionId = p.Close ? p.PositionId : string.Empty;
			f.Symbol = p.Order.Symbol;
			f.Side = p.Order.Side;
			f.Volume = p.Order.Volume;
			f.FilledQty = 0.0;
			f.Status = status;
			f.Comment = why ?? "rejected";
			f.CreationDate = DateTime.Now;
			Raise(f);
		}
		catch (Exception ex)
		{
			WriteToLog("order event error: " + Detail(ex));
		}
	}

	// A connection loss or disconnect: orders whose request has not gone out yet are rejected, so the strategies are
	// told. Orders already on the wire (or accepted) stay and are confirmed after the reconnect.
	private void FailUnsent(string why)
	{
		List<TlPending> list;
		lock (pending)
		{
			list = pending.Where(x => !x.Done && !x.Posting && !x.Placed).ToList();
			foreach (TlPending x in list)
			{
				x.Done = true;
				pending.Remove(x);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		WriteToLog(list.Count + " order(s) not sent yet are rejected: " + why);
		Task.Run(delegate
		{
			foreach (TlPending x in list)
			{
				RejectEvent(x, "TradeLocker: " + why, ordStatus.REJECTED);
			}
		});
	}

	// profit: realized gross P/L of a close in account currency (NaN = unknown; the strategy then
	// estimates it); commission: negative, the position's total.
	private void Filled(TlPending p, string positionId, double price, double qty, string via = "poll", double profit = double.NaN, double commission = 0.0)
	{
		lock (pending)
		{
			if (p.Done)
			{
				return;
			}
			p.Done = true;
			pending.Remove(p);
			if (!p.Close && positionId.Length > 0)
			{
				reportedPositions.Add(positionId);
			}
		}
		if (p.Close)
		{
			// Booked: a later disappearance of the position is not a broker-side close. A partial close takes the
			// P/L pushed for it, so the final close does not count it again.
			NoteClose(positionId, p.Qty);
			if (p.Qty > 0.0)
			{
				TakePushClose(positionId);
			}
		}
		else
		{
			UseOrder(p.OrderId);
			if (positionId.Length > 0)
			{
				lock (closeLock)
				{
					daasPositions.Add(positionId);
				}
			}
		}
		FXOrder f = new FXOrder();
		f.ClientOrderId = p.ClientId;
		f.ExchangeOrderId = positionId;
		f.PositionId = positionId;
		f.Symbol = p.Order.Symbol;
		f.Side = p.Side.Equals("sell", StringComparison.OrdinalIgnoreCase) ? ordSide.SELL : ordSide.BUY;
		double lots = (qty > 0.0) ? qty : ((p.Qty > 0.0) ? p.Qty : p.Order.Volume);
		f.Volume = lots;
		f.FilledQty = lots;
		f.FillPrice = price;
		f.Status = ordStatus.FILLED;
		f.Comment = p.Order.Comment;
		f.RealStopLoss = p.Order.RealStopLoss;
		f.RealTakeProfit = p.Order.RealTakeProfit;
		f.CreationDate = DateTime.Now;
		if (!double.IsNaN(profit))
		{
			// The strategy books Profit + Comission; a 0.00 profit would make it estimate instead.
			f.Profit = (profit == 0.0) ? 1E-09 : profit;
			f.Comission = commission;
			RememberBrokerProfit(f);
		}
		bool byBroker = p.ClientId.StartsWith("TLX", StringComparison.Ordinal);
		WriteToLog((p.Close ? (byBroker ? "Closed by broker " : "Closed ") : "Filled ") + p.ClientId + " " + p.Side + " " + Num(lots) + " " + f.Symbol + " @ " + Num(price) + " position " + positionId + (double.IsNaN(profit) ? string.Empty : (" P/L " + Num(Math.Round(profit, 2)) + " commission " + Num(Math.Round(commission, 2)))) + " (" + (NowMs() - p.SentMs) + " ms, " + via + ")");
		Raise(f);
	}

	// One order event at a time, whichever thread produced it (push, polling, order tasks, disconnect).
	private void Raise(FXOrder f)
	{
		lock (raiseLock)
		{
			try
			{
				OnOrderUpdate?.Invoke(this, f);
			}
			catch (Exception ex)
			{
				WriteToLog("order handler error: " + Detail(ex));
			}
		}
	}

	// ---------------------------------------------------------------- confirmations, account

	private void WorkLoop(int gen)
	{
		DateTime lastState = DateTime.MinValue;
		DateTime lastHistory = DateTime.MinValue;
		DateTime lastVanish = DateTime.MinValue;
		bool detailsDone = false;
		while (gen == generation)
		{
			try
			{
				TlPending[] open;
				// With the push channel up, fills arrive pushed; polling only backs up what is late
				// (an open whose reply was lost has no order id to be pushed for: polled at once).
				bool push = pushUp;
				long now = NowMs();
				lock (pending)
				{
					open = pending.Where(x => x.Placed && !x.Done && (!push || now - x.SentMs > 2500L || (!x.Close && string.IsNullOrEmpty(x.OrderId)))).ToArray();
				}
				// Floating P/L and the position list: every 2 s (5 s with the push channel, which carries fills and balance),
				// slower while the server is rate limiting.
				double stateEvery = push ? Math.Max(5000.0, stateEveryMs) : stateEveryMs;
				if (open.Length > 0 && (DateTime.Now - lastHistory).TotalMilliseconds >= (push ? 1000.0 : 150.0))
				{
					lastHistory = DateTime.Now;
					Confirm(open);
				}
				else if ((DateTime.Now - lastState).TotalMilliseconds >= stateEvery)
				{
					lastState = DateTime.Now;
					RefreshAccountState();
					RefreshPositions();
					stateEveryMs = Math.Max(2000.0, stateEveryMs * 0.92);
				}
				else if ((DateTime.Now - lastVanish).TotalMilliseconds >= 500.0)
				{
					lastVanish = DateTime.Now;
					ReportBrokerCloses();
				}
				else if (!detailsDone)
				{
					detailsDone = LoadNextDetails();
				}
				else
				{
					Thread.Sleep(open.Length > 0 ? 20 : 100);
				}
			}
			catch (ThreadAbortException)
			{
				return;
			}
			catch (Exception ex)
			{
				if (gen != generation)
				{
					return;
				}
				if (ex is TlHttpException h && h.Code == 429)
				{
					// Account refreshes give way when the server is limiting: every 2 s up to every 12 s.
					stateEveryMs = Math.Min(12000.0, stateEveryMs * 1.7);
					if (++rateLimitedWork == 1 || rateLimitedWork % 50 == 0)
					{
						WriteToLog("account refresh rate limited (" + rateLimitedWork + "x so far), now every " + (stateEveryMs / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + " s");
					}
					Thread.Sleep(1000);
					continue;
				}
				WriteToLog("work loop: " + ex.Message);
				Thread.Sleep(300);
			}
		}
	}

	// Lot step / min lot / tick size / contract size for the session's symbols, one per pass.
	// A rate limit or network error is retried 10-30 s later (the instrument stays "not loaded", so its lot rules
	// stay unknown meanwhile); only a permanent error (404 and the like) gives up, with a log line.
	// Returns true when every instrument is settled.
	private bool LoadNextDetails()
	{
		bool waiting = false;
		long now = NowMs();
		foreach (KeyValuePair<string, TlInstrument> kv in symbolMap.ToArray())
		{
			TlInstrument inst = kv.Value;
			if (inst.DetailsLoaded)
			{
				continue;
			}
			if (now < inst.DetailsRetryAtMs)
			{
				waiting = true;
				continue;
			}
			try
			{
				LoadDetails(inst);
			}
			catch (Exception ex)
			{
				TlHttpException he = ex as TlHttpException;
				if (he != null && he.Code >= 400 && he.Code < 500 && he.Code != 401 && he.Code != 408 && he.Code != 429)
				{
					inst.DetailsLoaded = true;
					WriteToLog("details for " + inst.Name + " not available (" + ex.Message + "), lot rules unknown: sizes are rounded to 0.01 without min/max");
					return false;
				}
				inst.DetailsFailures++;
				inst.DetailsRetryAtMs = NowMs() + 10000L * Math.Min(inst.DetailsFailures, 3);
				if (inst.DetailsFailures == 1 || inst.DetailsFailures % 10 == 0)
				{
					WriteToLog("details for " + inst.Name + " not loaded yet (" + ex.Message + "), retrying in " + (10 * Math.Min(inst.DetailsFailures, 3)) + " s (" + inst.DetailsFailures + "x)");
				}
				return false;
			}
			GClass47 sym = SymbolsList.ToArray().FirstOrDefault(s => s.Name == kv.Key);
			if (sym != null && inst.TickDigits >= 0 && inst.TickDigits != sym.NumDigits)
			{
				WriteToLog("note: " + kv.Key + " has " + sym.NumDigits + " digits in DAAS, TradeLocker quotes it with " + inst.TickDigits);
			}
			return false;
		}
		if (waiting)
		{
			// Only instruments waiting for their retry are left: don't spin the work loop meanwhile.
			Thread.Sleep(50);
			return false;
		}
		return true;
	}

	// Units per 1.0 lot of a DAAS symbol (from the instrument details), or 0.0 when unknown / not loaded yet.
	public double ContractSize(string daasSymbol)
	{
		TlInstrument inst = LookupInstrument(daasSymbol);
		return (inst != null && inst.ContractSize > 0.0) ? inst.ContractSize : 0.0;
	}

	// The lot rules of a DAAS symbol, true only when the instrument's lot details were loaded from the platform
	// (max = 0: unlimited). While false the quantity is sent rounded to 0.01 without min/max enforcement.
	public bool LotRules(string daasSymbol, out double step, out double min, out double max)
	{
		step = 0.0;
		min = 0.0;
		max = 0.0;
		TlInstrument inst = LookupInstrument(daasSymbol);
		if (inst == null || !inst.LotRulesKnown)
		{
			return false;
		}
		step = inst.LotStep > 0.0 ? inst.LotStep : 0.01;
		min = inst.MinLot;
		max = inst.MaxLot;
		return true;
	}

	// Currency the symbol's price (and so its raw P/L) is quoted in, upper case; empty when unknown.
	public string QuotingCurrency(string daasSymbol)
	{
		TlInstrument inst = LookupInstrument(daasSymbol);
		return inst != null ? (inst.QuotingCurrency ?? string.Empty) : string.Empty;
	}

	// Read-only lookup for callers on other threads (Resolve also extends the symbol map).
	private TlInstrument LookupInstrument(string daasSymbol)
	{
		if (string.IsNullOrEmpty(daasSymbol))
		{
			return null;
		}
		return symbolMap.TryGetValue(daasSymbol, out TlInstrument inst) ? inst : FindInstrument(daasSymbol);
	}

	// Orders raised with a broker-supplied P/L (Filled): by instance, and by ClientOrderId for copies. Strategies call
	// GClass13.smethod_5 again on the same orders (floating P/L, then the close), which must not mistake their own
	// estimate for the broker's figure: HasBrokerProfit is true only while Profit still equals what the broker gave.
	private readonly System.Runtime.CompilerServices.ConditionalWeakTable<FXOrder, object> brokerProfitByOrder = new System.Runtime.CompilerServices.ConditionalWeakTable<FXOrder, object>();

	private readonly Dictionary<string, double> brokerProfitById = new Dictionary<string, double>(StringComparer.Ordinal);

	private readonly Queue<string> brokerProfitIds = new Queue<string>();

	private void RememberBrokerProfit(FXOrder f)
	{
		if (f == null)
		{
			return;
		}
		lock (brokerProfitById)
		{
			brokerProfitByOrder.Remove(f);
			brokerProfitByOrder.Add(f, f.Profit);
			if (!string.IsNullOrEmpty(f.ClientOrderId))
			{
				if (!brokerProfitById.ContainsKey(f.ClientOrderId))
				{
					brokerProfitIds.Enqueue(f.ClientOrderId);
					while (brokerProfitIds.Count > 2000)
					{
						brokerProfitById.Remove(brokerProfitIds.Dequeue());
					}
				}
				brokerProfitById[f.ClientOrderId] = f.Profit;
			}
		}
	}

	// True when o carries the P/L the broker reported for it (push / closed-positions report), not a DAAS estimate.
	public bool HasBrokerProfit(FXOrder o)
	{
		if (o == null)
		{
			return false;
		}
		lock (brokerProfitById)
		{
			if (brokerProfitByOrder.TryGetValue(o, out object known) && (double)known == o.Profit)
			{
				return true;
			}
			return !string.IsNullOrEmpty(o.ClientOrderId) && brokerProfitById.TryGetValue(o.ClientOrderId, out double byId) && byId == o.Profit;
		}
	}

	private Dictionary<string, int> Cols(string cfg)
	{
		return columns.TryGetValue(cfg, out Dictionary<string, int> m) ? m : new Dictionary<string, int>();
	}

	private static JToken Cell(JToken row, Dictionary<string, int> cols, string name)
	{
		if (row is JArray arr)
		{
			return (cols.TryGetValue(name, out int i) && i < arr.Count) ? arr[i] : null;
		}
		return row?[name];
	}

	private bool OrderUsed(string id)
	{
		lock (pending)
		{
			return usedOrderIds.Contains(id);
		}
	}

	private void UseOrder(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return;
		}
		lock (pending)
		{
			if (usedOrderIds.Count > 5000)
			{
				usedOrderIds.Clear();
			}
			usedOrderIds.Add(id);
		}
	}

	private void Confirm(TlPending[] open)
	{
		long from = open.Min(x => (x.SentServerMs > 0L) ? x.SentServerMs : x.SentMs) - 60000L;
		JObject r = Send(HttpMethod.Get, "/trade/accounts/" + accountId + "/ordersHistory?from=" + from.ToString(CultureInfo.InvariantCulture), null, "GET_ORDERS_HISTORY");
		JArray rows = (r["d"]?["ordersHistory"] as JArray) ?? new JArray();
		Dictionary<string, int> c = Cols("ordersHistoryConfig");
		foreach (TlPending p in open)
		{
			if (p.Done)
			{
				continue;
			}
			if (!p.Close)
			{
				ConfirmOpen(p, rows, c);
			}
			else
			{
				ConfirmClose(p, rows, c);
			}
		}
	}

	// The history row of an open whose reply never arrived (timeout, network error, 5xx): same instrument and side,
	// ordered quantity, created after the send time (broker clock, with margin), not already taken by another order of ours.
	private JToken FindHistoryRow(TlPending p, JArray rows, Dictionary<string, int> c)
	{
		long lo = p.SentServerMs - 10000L;
		string tag = Strategy(p.Order.Comment);
		JToken best = null;
		double bestScore = double.MaxValue;
		foreach (JToken x in rows)
		{
			string id = S(Cell(x, c, "id"));
			if (id.Length == 0 || OrderUsed(id))
			{
				continue;
			}
			long ins = L(Cell(x, c, "tradableInstrumentId"));
			if (ins != 0L && ins != p.Inst.Id)
			{
				continue;
			}
			if (!S(Cell(x, c, "side")).Equals(p.Side, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			long created = L(Cell(x, c, "createdDate"));
			if (created != 0L && created < lo)
			{
				continue;
			}
			double q = D(Cell(x, c, "qty"));
			if (q > 0.0 && Math.Abs(q - p.Qty) > 1E-06)
			{
				continue;
			}
			string stg = S(Cell(x, c, "strategyId"));
			double score = Math.Abs(created - p.SentServerMs) + ((tag.Length > 0 && stg.Length > 0 && !stg.Equals(tag, StringComparison.Ordinal)) ? 1E+09 : 0.0);
			if (score < bestScore)
			{
				bestScore = score;
				best = x;
			}
		}
		return best;
	}

	private void ConfirmOpen(TlPending p, JArray rows, Dictionary<string, int> c)
	{
		long nowMs = NowMs();
		if (p.PushFilled)
		{
			TlPosition np = FindNewPosition(p);
			if (np != null)
			{
				Filled(p, np.Id, p.PushPrice, p.PushQty, "push");
				return;
			}
		}
		bool unknown = string.IsNullOrEmpty(p.OrderId);
		JToken row = null;
		if (!unknown)
		{
			row = rows.FirstOrDefault(x => S(Cell(x, c, "id")) == p.OrderId);
		}
		else
		{
			row = FindHistoryRow(p, rows, c);
			if (row != null)
			{
				p.OrderId = S(Cell(row, c, "id"));
				UseOrder(p.OrderId);
				unknown = false;
				WriteToLog("Order " + p.ClientId + ": found as TradeLocker order " + p.OrderId + " after its reply was lost");
			}
		}
		if (row != null)
		{
			string st = S(Cell(row, c, "status"));
			if (FinalStatuses.Contains(st))
			{
				double filled = D(Cell(row, c, "filledQty"));
				string positionId = S(Cell(row, c, "positionId"));
				if (filled > 0.0 || st.Equals("Filled", StringComparison.OrdinalIgnoreCase))
				{
					if (positionId.Length == 0 || positionId == "0")
					{
						positionId = FindNewPosition(p)?.Id ?? string.Empty;
					}
					Filled(p, positionId, D(Cell(row, c, "avgPrice")), filled, unknown ? "late" : "poll");
				}
				else
				{
					// The broker positively shows it was not executed.
					Reject(p, "TradeLocker: " + st);
				}
				return;
			}
		}
		// Not in the history (yet), or not final: a position may still have been opened.
		long basis = Math.Max(p.SentMs, p.GraceFromMs);
		long age = nowMs - basis;
		if (age > (unknown ? 2500L : 20000L) && nowMs - p.LastPositionCheckMs >= (unknown ? 2000L : 5000L))
		{
			p.LastPositionCheckMs = nowMs;
			if ((DateTime.Now - positionsAt).TotalMilliseconds > 1000.0)
			{
				RefreshPositions();
			}
			TlPosition pos = FindNewPosition(p);
			if (pos != null)
			{
				Filled(p, pos.Id, pos.AvgPrice, pos.Qty, unknown ? "late" : "positions");
				return;
			}
		}
		if (age > OpenWarnMs && !p.LongWarned)
		{
			p.LongWarned = true;
			WriteToLog("WARNING: order " + p.ClientId + (unknown ? " (outcome unknown)" : (" (TradeLocker " + p.OrderId + ")")) + " not confirmed after " + (age / 1000L) + " s; still looking for it");
		}
		if (age > OpenGiveUpMs)
		{
			// Last look at the positions, then give up: neither the history nor the positions show an order.
			if ((DateTime.Now - positionsAt).TotalMilliseconds > 1000.0)
			{
				RefreshPositions();
			}
			TlPosition last = FindNewPosition(p);
			if (last != null)
			{
				Filled(p, last.Id, last.AvgPrice, last.Qty, "late");
				return;
			}
			WriteToLog("WARNING: order " + p.ClientId + (unknown ? " (outcome unknown)" : (" (TradeLocker " + p.OrderId + ")")) + " not found in the order history or the positions after " + (age / 1000L) + " s of observation; reporting it as rejected. Check the account for an unmanaged position");
			Reject(p, "not confirmed by TradeLocker");
		}
	}

	private void ConfirmClose(TlPending p, JArray rows, Dictionary<string, int> c)
	{
		bool partial = p.Qty > 0.0;
		long lo = ((p.SentServerMs > 0L) ? p.SentServerMs : p.SentMs) - 10000L;
		JToken closeRow = rows.Where(x => S(Cell(x, c, "positionId")) == p.PositionId && S(Cell(x, c, "side")).Equals(p.Side, StringComparison.OrdinalIgnoreCase) && (L(Cell(x, c, "createdDate")) == 0L || L(Cell(x, c, "createdDate")) >= lo) && D(Cell(x, c, "filledQty")) > 0.0 && (!partial || Math.Abs(D(Cell(x, c, "filledQty")) - p.Qty) < 1E-06) && !OrderUsed(S(Cell(x, c, "id")))).OrderByDescending(x => L(Cell(x, c, "createdDate"))).FirstOrDefault();
		if (closeRow != null)
		{
			UseOrder(S(Cell(closeRow, c, "id")));
			double price = D(Cell(closeRow, c, "avgPrice"));
			double qty = D(Cell(closeRow, c, "filledQty"));
			if (partial)
			{
				// A partial close leaves the position open: the P/L pushed so far belongs to this close, not to the final one.
				PushClose pc = TakePushClose(p.PositionId);
				if (pc != null && pc.HasPnl)
				{
					Filled(p, p.PositionId, price, qty, "poll", pc.Pnl, 0.0);
				}
				else
				{
					Filled(p, p.PositionId, price, qty);
				}
				return;
			}
			// The order history has no P/L: take it from the closed positions report when listed.
			double[] rep = ClosedPositionReport(p.PositionId);
			if (rep != null)
			{
				Filled(p, p.PositionId, price, qty, "poll", rep[1] + rep[3], rep[2]);
			}
			else
			{
				Filled(p, p.PositionId, price, qty);
			}
			return;
		}
		// No closing order in the history: rely on the position list.
		if ((DateTime.Now - positionsAt).TotalMilliseconds > 1000.0)
		{
			RefreshPositions();
		}
		bool gone = positions.All(x => x.Id != p.PositionId);
		if (gone)
		{
			if (p.PositionGoneAt == DateTime.MinValue)
			{
				p.PositionGoneAt = DateTime.Now;
			}
			else if ((DateTime.Now - p.PositionGoneAt).TotalSeconds > 1.5 && !p.ReportChecked)
			{
				// TradeLocker's closed-positions report has the real close price and P/L.
				p.ReportChecked = true;
				double[] rep = ClosedPositionReport(p.PositionId);
				if (rep != null && rep[0] > 0.0)
				{
					WriteToLog("Close " + p.ClientId + ": position " + p.PositionId + " found in the closed positions report");
					Filled(p, p.PositionId, rep[0], p.Qty, "report", rep[1] + rep[3], rep[2]);
				}
			}
			else if ((DateTime.Now - p.PositionGoneAt).TotalSeconds > 3.0 && !p.Done)
			{
				GClass47 sym = GetSymbolByName(p.Order.Symbol);
				double px = (sym == null) ? p.Order.RequestedPrice : (p.Side == "sell" ? sym.double_4 : sym.double_5);
				WriteToLog("Close " + p.ClientId + ": position " + p.PositionId + " is closed but its closing order was not found, using the current price");
				Filled(p, p.PositionId, px, p.Qty);
			}
		}
		else if (NowMs() - Math.Max(p.SentMs, p.GraceFromMs) > 120000L)
		{
			WriteToLog("WARNING: close " + p.ClientId + " of position " + p.PositionId + " not confirmed after 120 s (the position is still open)");
			Reject(p, "close not confirmed by TradeLocker");
		}
	}

	// A position can be the one an order opened: same instrument and side, opened after the order was sent
	// (broker clock, with margin for the skew estimate).
	private static bool PositionMatches(TlPending p, TlPosition x)
	{
		return x.InstrumentId == p.Inst.Id && x.Side.Equals(p.Side, StringComparison.OrdinalIgnoreCase) && (x.OpenMs == 0L || x.OpenMs >= p.SentServerMs - 10000L);
	}

	private TlPosition FindNewPosition(TlPending p)
	{
		lock (pending)
		{
			// An order with a known TradeLocker id resolves first; an unknown one takes what is left.
			if (string.IsNullOrEmpty(p.OrderId) && pending.Any(o => o != p && !o.Close && !o.Done && !string.IsNullOrEmpty(o.OrderId) && o.Inst == p.Inst && o.Side == p.Side))
			{
				return null;
			}
			string tag = Strategy(p.Order.Comment);
			return positions.Where(x => PositionMatches(p, x) && !reportedPositions.Contains(x.Id)).OrderBy(x => (tag.Length > 0 && tag.Equals(x.StrategyId, StringComparison.Ordinal)) ? 0 : 1).ThenBy(x => Math.Abs(x.Qty - p.Qty)).ThenBy(x => Math.Abs(x.OpenMs - p.SentServerMs)).FirstOrDefault();
		}
	}

	private void RefreshPositions()
	{
		DateTime started = DateTime.Now;
		JObject r = Send(HttpMethod.Get, "/trade/accounts/" + accountId + "/positions", null, "GET_POSITIONS");
		Dictionary<string, int> c = Cols("positionsConfig");
		List<TlPosition> list = new List<TlPosition>();
		// A reply without the list (empty body, gateway page) is a failed refresh, not "no positions":
		// read as empty it marked every position as closed by the broker.
		if (!(r["d"]?["positions"] is JArray rows))
		{
			throw new System.IO.IOException("positions reply without a position list");
		}
		foreach (JToken row in rows)
		{
			TlPosition np = new TlPosition
			{
				Id = S(Cell(row, c, "id")),
				InstrumentId = L(Cell(row, c, "tradableInstrumentId")),
				Side = S(Cell(row, c, "side")),
				Qty = D(Cell(row, c, "qty")),
				AvgPrice = D(Cell(row, c, "avgPrice")),
				OpenMs = L(Cell(row, c, "openDate")),
				UnrealizedPl = D(Cell(row, c, "unrealizedPl")),
				StrategyId = S(Cell(row, c, "strategyId"))
			};
			// Closed by a close of ours or by the push channel while this reply was on its way.
			if (np.Id.Length > 0 && !FullyClosed(np.Id))
			{
				list.Add(np);
			}
		}
		lock (positionsLock)
		{
			List<TlPosition> old = positions;
			// Positions the push channel announced after this request started are not in its reply yet.
			foreach (TlPosition o in old)
			{
				if (o.PushAt > started && !FullyClosed(o.Id) && list.All(x => x.Id != o.Id))
				{
					list.Add(o);
				}
			}
			// Tracked positions that vanished: the broker closed them (SL/TP, web terminal, stop-out) unless a close of ours did.
			foreach (TlPosition o in old)
			{
				if (list.Any(x => x.Id == o.Id))
				{
					lock (closeLock)
					{
						vanished.Remove(o.Id);
					}
					continue;
				}
				lock (closeLock)
				{
					if (!vanished.ContainsKey(o.Id) && !(closeBooked.TryGetValue(o.Id, out KeyValuePair<DateTime, double> kv) && kv.Value == double.MaxValue))
					{
						vanished[o.Id] = new TlVanished
						{
							Pos = o
						};
					}
				}
			}
			positions = list;
		}
		positionsAt = DateTime.Now;
	}

	// A close of this position was booked (by us or the broker): all of it, or `lots` of it.
	private void NoteClose(string positionId, double lots)
	{
		if (string.IsNullOrEmpty(positionId))
		{
			return;
		}
		lock (closeLock)
		{
			closeBooked[positionId] = new KeyValuePair<DateTime, double>(DateTime.Now, lots > 0.0 ? lots : double.MaxValue);
			if (closeBooked.Count > 2000)
			{
				foreach (string old in closeBooked.Where(kv => (DateTime.Now - kv.Value.Key).TotalHours > 12.0).Select(kv => kv.Key).ToList())
				{
					closeBooked.Remove(old);
				}
			}
		}
	}

	private bool FullyClosed(string positionId)
	{
		lock (closeLock)
		{
			return FullyClosedLocked(positionId);
		}
	}

	// With closeLock held.
	private bool FullyClosedLocked(string positionId)
	{
		return closeBooked.TryGetValue(positionId, out KeyValuePair<DateTime, double> kv) && kv.Value == double.MaxValue;
	}

	// True when the broker's close of the position still has to be reported: no close of ours covers `remaining` lots of it.
	private bool ClaimBrokerClose(string positionId, double remaining)
	{
		lock (closeLock)
		{
			if (closeBooked.TryGetValue(positionId, out KeyValuePair<DateTime, double> kv))
			{
				if (kv.Value == double.MaxValue)
				{
					return false;
				}
				// A partial close of ours that just emptied the position.
				if ((DateTime.Now - kv.Key).TotalSeconds < 30.0 && kv.Value >= remaining - 1E-09)
				{
					return false;
				}
			}
			closeBooked[positionId] = new KeyValuePair<DateTime, double>(DateTime.Now, double.MaxValue);
			return true;
		}
	}

	// The close event of a position the broker closed, shaped like the one a DAAS-initiated close produces.
	private void RaiseBrokerClose(TlPosition pos, double price, double profit, double commission, string via)
	{
		TlInstrument inst;
		instrumentsById.TryGetValue(pos.InstrumentId, out inst);
		GClass47 sym = SymbolsList.ToArray().FirstOrDefault(s => s != null && symbolMap.TryGetValue(s.Name, out TlInstrument i) && i.Id == pos.InstrumentId);
		bool buy = pos.Side.Equals("buy", StringComparison.OrdinalIgnoreCase);
		string closing = buy ? "sell" : "buy";
		if (price <= 0.0)
		{
			// No close price from the broker: the current quote on the closing side.
			price = (sym == null) ? 0.0 : (buy ? sym.double_4 : sym.double_5);
			if (price <= 0.0)
			{
				price = pos.AvgPrice;
			}
		}
		FXOrder o = new FXOrder();
		o.Symbol = sym?.Name ?? inst?.Name ?? pos.InstrumentId.ToString(CultureInfo.InvariantCulture);
		o.Side = buy ? ordSide.SELL : ordSide.BUY;
		o.Volume = pos.Qty;
		o.Comment = pos.StrategyId ?? string.Empty;
		TlPending p = new TlPending
		{
			Close = true,
			ClientId = NextClientId("TLX"),
			Order = o,
			Inst = inst,
			Qty = 0.0,
			PositionId = pos.Id,
			Side = closing,
			SentMs = NowMs(),
			Placed = true,
			AccountId = accountId
		};
		Filled(p, pos.Id, price, pos.Qty, via, profit, commission);
	}

	// Positions that vanished from /positions and were not closed by us nor by a push: reported once the
	// push channel has had its chance (it carries the price and P/L) and the closed-positions report is
	// consulted. Runs on the work loop.
	private void ReportBrokerCloses()
	{
		TlVanished[] list;
		lock (closeLock)
		{
			if (vanished.Count == 0)
			{
				return;
			}
			list = vanished.Values.ToArray();
		}
		foreach (TlVanished v in list)
		{
			string id = v.Pos.Id;
			if (FullyClosed(id))
			{
				lock (closeLock)
				{
					vanished.Remove(id);
				}
				continue;
			}
			bool closing;
			lock (pending)
			{
				closing = pending.Any(x => x.Close && !x.Done && x.PositionId == id);
			}
			if (closing)
			{
				continue;
			}
			if (!IsDaasPosition(v.Pos))
			{
				// Not opened by DAAS (a manual web-terminal trade): no strategy holds it, no event.
				lock (closeLock)
				{
					vanished.Remove(id);
				}
				WriteToLog("Position " + id + " closed outside DAAS (not opened by DAAS)");
				continue;
			}
			if (v.Pushed)
			{
				// The push channel reported the close (with price and P/L). Make sure the position is really gone:
				// the same message could describe a partial close.
				if (positionsAt <= v.At)
				{
					RefreshPositions();
				}
				bool stillOpen = positions.Any(x => x.Id == id);
				lock (closeLock)
				{
					vanished.Remove(id);
				}
				if (!stillOpen && ClaimBrokerClose(id, v.Pos.Qty))
				{
					RaiseBrokerClose(v.Pos, v.PushPrice, v.PushPnl, v.PushCommission, "push");
				}
				continue;
			}
			if (positions.Any(x => x.Id == id))
			{
				lock (closeLock)
				{
					vanished.Remove(id);
				}
				continue;
			}
			double age = (DateTime.Now - v.At).TotalSeconds;
			if (age < (pushUp ? 4.0 : 1.5))
			{
				continue;
			}
			double[] rep = null;
			if ((DateTime.Now - v.LastTry).TotalSeconds >= 2.0)
			{
				v.LastTry = DateTime.Now;
				rep = ClosedPositionReport(id);
				if (rep != null && rep[0] <= 0.0)
				{
					rep = null;
				}
			}
			if (rep == null && age < 10.0)
			{
				continue;
			}
			lock (closeLock)
			{
				vanished.Remove(id);
			}
			if (!ClaimBrokerClose(id, v.Pos.Qty))
			{
				continue;
			}
			if (rep != null)
			{
				RaiseBrokerClose(v.Pos, rep[0], rep[1] + rep[3], rep[2], "report");
			}
			else
			{
				RaiseBrokerClose(v.Pos, 0.0, double.NaN, 0.0, "poll");
			}
		}
	}

	private void RefreshAccountState()
	{
		JObject r = Send(HttpMethod.Get, "/trade/accounts/" + accountId + "/state", null, "GET_ACCOUNTS_STATE");
		JToken row = r["d"]?["accountDetailsData"];
		Dictionary<string, int> c = Cols("accountDetailsConfig");
		balance = D(Cell(row, c, "balance"));
		openPnl = D(Cell(row, c, "openNetPnL"));
		double projected = D(Cell(row, c, "projectedBalance"));
		equity = (projected != 0.0) ? projected : (balance + openPnl);
		margin = D(Cell(row, c, "initialMarginReq"));
	}

	public sealed class TlPositionView
	{
		public string Id;
		public string Symbol;
		public string Side;
		public double Lots;
		public double OpenPrice;
		public double Price;
		public double Profit;
		public DateTime OpenTimeLocal;
		public string StrategyId;
	}

	// Open positions as of the last poll (every 2 s), for the Account views.
	public List<TlPositionView> PositionsSnapshot()
	{
		List<TlPositionView> list = new List<TlPositionView>();
		foreach (TlPosition p in positions)
		{
			string name = instrumentsById.TryGetValue(p.InstrumentId, out TlInstrument inst) ? inst.Name : p.InstrumentId.ToString(CultureInfo.InvariantCulture);
			GClass47 sym = SymbolsList.ToArray().FirstOrDefault(s => symbolMap.TryGetValue(s.Name, out TlInstrument i) && i.Id == p.InstrumentId);
			bool buy = p.Side.Equals("buy", StringComparison.OrdinalIgnoreCase);
			list.Add(new TlPositionView
			{
				Id = p.Id,
				Symbol = sym?.Name ?? name,
				Side = buy ? "BUY" : "SELL",
				Lots = p.Qty,
				OpenPrice = p.AvgPrice,
				Price = (sym == null) ? 0.0 : (buy ? sym.double_4 : sym.double_5),
				Profit = p.UnrealizedPl,
				OpenTimeLocal = (p.OpenMs > 0L) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(p.OpenMs).ToLocalTime() : DateTime.MinValue,
				StrategyId = p.StrategyId
			});
		}
		return list;
	}

	public bool IsConnected => status == ConnectionStatus.CONNECTED;

	public double FloatingPnl => openPnl;

	public double GetBalance()
	{
		return balance;
	}

	public double GetEquity()
	{
		return equity;
	}

	public double GetMargin()
	{
		return margin;
	}

	public double GetLeverage()
	{
		return 0.0;
	}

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

	internal static string Protect(string plain)
	{
		if (string.IsNullOrEmpty(plain))
		{
			return string.Empty;
		}
		try
		{
			return "dpapi:" + Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(plain), null, DataProtectionScope.CurrentUser));
		}
		catch
		{
			// Never fall back to storing the secret in plain text.
			return null;
		}
	}

	// Stores a DPAPI-protected secret. When DPAPI fails nothing is written (the previously saved value stays) and it is logged.
	private void SaveSecret(RegistryKey key, string name, string plain)
	{
		string protectedValue = Protect(plain);
		if (protectedValue == null)
		{
			WriteToLog("save failed: " + name + " could not be encrypted for this Windows user (DPAPI); it was NOT saved, the previous saved value is kept");
			return;
		}
		key.SetValue(name, protectedValue);
	}

	internal static string Unprotect(string stored)
	{
		if (string.IsNullOrEmpty(stored) || !stored.StartsWith("dpapi:", StringComparison.Ordinal))
		{
			return stored ?? string.Empty;
		}
		try
		{
			return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(stored.Substring(6)), null, DataProtectionScope.CurrentUser));
		}
		catch
		{
			return string.Empty;
		}
	}

	public void SaveToRegistry(string AppKey)
	{
		try
		{
			RegistryKey currentUser = Registry.CurrentUser;
			RegistryKey key = currentUser.CreateSubKey(AppKey);
			key.SetValue("TLEnvironment", Environment ?? "demo");
			key.SetValue("TLEmail", Email ?? string.Empty);
			SaveSecret(key, "TLPassword", Password);
			key.SetValue("TLServer", Server ?? string.Empty);
			key.SetValue("TLAccount", Account ?? string.Empty);
			SaveSecret(key, "TLDeveloperKey", DeveloperKey);
			key.SetValue("TLQuoteIntervalMs", QuoteIntervalMs);
			key.SetValue("TLQuoteFeed", QuoteFeed ?? "stream");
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
			Environment = key.GetValue("TLEnvironment", "demo").ToString();
			Email = key.GetValue("TLEmail", string.Empty).ToString();
			Password = Unprotect(key.GetValue("TLPassword", string.Empty).ToString());
			Server = key.GetValue("TLServer", string.Empty).ToString();
			Account = key.GetValue("TLAccount", string.Empty).ToString();
			DeveloperKey = Unprotect(key.GetValue("TLDeveloperKey", string.Empty).ToString());
			if ((Password.Length == 0 && key.GetValue("TLPassword", string.Empty).ToString().StartsWith("dpapi:", StringComparison.Ordinal)) || (DeveloperKey.Length == 0 && key.GetValue("TLDeveloperKey", string.Empty).ToString().StartsWith("dpapi:", StringComparison.Ordinal)))
			{
				WriteToLog("load: the saved password or developer key could not be decrypted (saved by another Windows user?); enter it again");
			}
			int.TryParse(key.GetValue("TLQuoteIntervalMs", "0").ToString(), out QuoteIntervalMs);
			QuoteFeed = key.GetValue("TLQuoteFeed", "stream").ToString();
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
