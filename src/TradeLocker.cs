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

// TradeLocker connector (public REST API, https://public-api.tradelocker.com).
//
// TradeLocker has no public price stream: quotes are polled per instrument at the rate the
// account's /trade/config allows (typically 10 requests/second shared by all symbols, so keep the
// session's symbol list to what is traded). Orders are market IOC; DELETE /trade/positions/{id}
// closes. Neither call returns a fill, so fills are confirmed from /ordersHistory (and the
// positions list as a fallback) and reported like the MT connectors report theirs:
//   open  fill: ClientOrderId = id returned by SendOrder, ExchangeOrderId = PositionId = TL position id
//   close fill: ClientOrderId = id returned by CloseOrder, Side = closing side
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
		public double LotStep = 0.01;
		public double MinLot = 0.01;
		public double MaxLot;
		public int TickDigits = -1;
		public bool DetailsLoaded;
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
		public long SentMs;
		public bool Placed;
		public bool Done;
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
			EnsureToken();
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
				throw new TlHttpException(0, "network: " + (ex.InnerException?.Message ?? ex.Message));
			}
			using (resp)
			{
				string text = resp.Content == null ? string.Empty : resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				int code = (int)resp.StatusCode;
				if (code == 401 && auth && retryAuth)
				{
					WriteToLog("token rejected, logging in again");
					Login();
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
					throw new TlHttpException(code, "bad JSON from " + path + ": " + Trim(text));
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
		return Task.Run((Action)ConnectCore);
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
		try
		{
			WriteToLog("Connecting to " + BaseUrl + " (server " + Server + ")");
			http?.Dispose();
			http = NewHttp();
			accessToken = string.Empty;
			Login();
			List<TlAccount> accounts = FetchAccounts();
			TlAccount acc = PickAccount(accounts);
			accountId = acc.Id;
			accNum = acc.AccNum;
			AccountCurrency = acc.Currency;
			AccountName = acc.Name;
			WriteToLog("Logged in. Account #" + acc.AccNum + " id " + acc.Id + " " + acc.Name + " " + acc.Currency + " (" + accounts.Count + " account(s) on this login)");
			LoadConfig();
			LoadInstruments();
			MapSymbols();
			lock (pending)
			{
				pending.Clear();
				reportedPositions.Clear();
			}
			quoteErrors = 0;
			RefreshAccountState();
			RefreshPositions();
			foreach (TlPosition p in positions)
			{
				reportedPositions.Add(p.Id);
			}
			if (gen != generation)
			{
				return;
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
			WriteToLog("Connect failed: " + ex.Message);
			if (gen == generation)
			{
				SetStatus(ConnectionStatus.BROKEN);
				ScheduleReconnect();
			}
		}
	}

	public Task Disconnect()
	{
		userDisconnected = true;
		Interlocked.Increment(ref generation);
		StopReconnect();
		lock (pending)
		{
			if (pending.Count > 0)
			{
				WriteToLog("Disconnect with " + pending.Count + " order(s) still unconfirmed: check them at the broker");
			}
			pending.Clear();
		}
		status = ConnectionStatus.DISCONNECTED;
		WriteToLog("Disconnected");
		SetStatus(ConnectionStatus.DISCONNECTED);
		return Task.CompletedTask;
	}

	private void ScheduleReconnect()
	{
		if (userDisconnected)
		{
			return;
		}
		StopReconnect();
		WriteToLog("Reconnecting in 15 s");
		reconnectTimer = new Timer(delegate
		{
			if (!userDisconnected && status != ConnectionStatus.CONNECTED)
			{
				ConnectCore();
			}
		}, null, 15000, Timeout.Infinite);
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
		if (inst.DetailsLoaded || inst.InfoRoutes.Count == 0)
		{
			return;
		}
		JObject r = Send(HttpMethod.Get, "/trade/instruments/" + inst.Id + "?routeId=" + inst.InfoRoutes[0] + "&locale=en", null, "GET_INSTRUMENT_DETAILS");
		JObject d = r["d"] as JObject;
		if (d == null)
		{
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
		inst.DetailsLoaded = true;
	}

	// ---------------------------------------------------------------- quotes

	private void QuoteLoop(int gen)
	{
		Dictionary<string, long> lastPoll = new Dictionary<string, long>();
		Stopwatch sw = Stopwatch.StartNew();
		int index = 0;
		while (gen == generation)
		{
			try
			{
				// Symbols the price stream delivers are not polled.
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
				index %= list.Length;
				GClass47 sym = list[index++];
				if (QuoteIntervalMs > 0 && lastPoll.TryGetValue(sym.Name, out long last) && sw.ElapsedMilliseconds - last < QuoteIntervalMs)
				{
					Thread.Sleep(5);
					continue;
				}
				lastPoll[sym.Name] = sw.ElapsedMilliseconds;
				PollQuote(sym, symbolMap[sym.Name]);
				quoteErrors = 0;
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
					// Rate limited: back off without counting it as a broken connection.
					pollSlowUntil = sw.ElapsedMilliseconds + 1500;
					if (++rateLimitedPolls == 1 || rateLimitedPolls % 50 == 0)
					{
						WriteToLog("price polling rate limited (" + rateLimitedPolls + "x so far)");
					}
					continue;
				}
				int n = Interlocked.Increment(ref quoteErrors);
				if (n == 1 || n % 20 == 0)
				{
					WriteToLog("quote error (" + n + "): " + ex.Message);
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

	private static double RoundLots(double lots, TlInstrument inst)
	{
		double step = inst.LotStep > 0.0 ? inst.LotStep : 0.01;
		double q = Math.Round(Math.Round(lots / step) * step, 8);
		if (q < inst.MinLot)
		{
			q = inst.MinLot;
		}
		if (inst.MaxLot > 0.0 && q > inst.MaxLot)
		{
			q = inst.MaxLot;
		}
		return q;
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
		TlPending p = new TlPending
		{
			ClientId = Order.ClientOrderId,
			Order = new FXOrder(Order),
			Inst = inst,
			Qty = RoundLots(Order.Volume, inst),
			Side = (Order.Side == ordSide.SELL) ? "sell" : "buy",
			SentMs = NowMs()
		};
		if (Order.Type != ordType.MARKET)
		{
			WriteToLog("note: TradeLocker limit orders cannot be IOC/FOK, " + Order.ClientOrderId + " is sent as a market order");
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

	private void PlaceOpen(TlPending p, int gen)
	{
		try
		{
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
			JObject r = Send(HttpMethod.Post, "/trade/accounts/" + accountId + "/orders", body, "PLACE_ORDER");
			string orderId = S(r["d"]?["orderId"]);
			if (orderId.Length == 0)
			{
				throw new TlHttpException(0, "no orderId in reply: " + Trim(r.ToString(Formatting.None)));
			}
			p.OrderId = orderId;
			p.Placed = true;
			WriteToLog("Order " + p.ClientId + " placed, TradeLocker order " + orderId + " (" + (NowMs() - p.SentMs) + " ms)");
			CheckEarlyPush(p);
		}
		catch (Exception ex)
		{
			if (gen != generation)
			{
				return;
			}
			WriteToLog("Order " + p.ClientId + " failed: " + ex.Message);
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
			Qty = (partLots > 0.0) ? RoundLots(partLots, inst) : 0.0,
			PositionId = positionId,
			Side = closingSide,
			SentMs = NowMs()
		};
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

	private void PlaceClose(TlPending p, int gen)
	{
		// A close is never handed back to the strategy because of a rate limit: retried here.
		for (int attempt = 0; ; attempt++)
		{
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
				if (gen != generation)
				{
					return;
				}
				if (ex is TlHttpException rl && rl.Code == 429 && attempt < 8)
				{
					Thread.Sleep(150 * (attempt + 1));
					continue;
				}
				// Already closed (e.g. by the broker, or a close that went through): find how it closed.
				if ((ex is TlHttpException h && (h.Code == 404 || h.Code == 400)) || ex.Message.IndexOf("not found", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					WriteToLog("Close " + p.ClientId + ": position " + p.PositionId + " is no longer open (" + ex.Message + "), looking up how it closed");
					p.Placed = true;
					return;
				}
				WriteToLog("Close " + p.ClientId + " failed: " + ex.Message);
				Reject(p, ex.Message);
				return;
			}
		}
	}

	public bool CancelOrder(FXOrder Order)
	{
		return true;
	}

	private void Reject(TlPending p, string why)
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
		f.Status = ordStatus.REJECTED;
		f.Comment = why ?? "rejected";
		f.CreationDate = DateTime.Now;
		Raise(f);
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
		}
		WriteToLog((p.Close ? "Closed " : "Filled ") + p.ClientId + " " + p.Side + " " + Num(lots) + " " + f.Symbol + " @ " + Num(price) + " position " + positionId + (double.IsNaN(profit) ? string.Empty : (" P/L " + Num(Math.Round(profit, 2)) + " commission " + Num(Math.Round(commission, 2)))) + " (" + (NowMs() - p.SentMs) + " ms, " + via + ")");
		Raise(f);
	}

	private void Raise(FXOrder f)
	{
		try
		{
			OnOrderUpdate?.Invoke(this, f);
		}
		catch (Exception ex)
		{
			WriteToLog("order handler error: " + ex.Message);
		}
	}

	// ---------------------------------------------------------------- confirmations, account

	private void WorkLoop(int gen)
	{
		DateTime lastState = DateTime.MinValue;
		DateTime lastHistory = DateTime.MinValue;
		bool detailsDone = false;
		while (gen == generation)
		{
			try
			{
				TlPending[] open;
				// With the push channel up, fills arrive pushed; polling only backs up what is late.
				bool push = pushUp;
				long now = NowMs();
				lock (pending)
				{
					open = pending.Where(x => x.Placed && !x.Done && (!push || now - x.SentMs > 2500L)).ToArray();
				}
				if (open.Length > 0 && (DateTime.Now - lastHistory).TotalMilliseconds >= (push ? 1000.0 : 150.0))
				{
					lastHistory = DateTime.Now;
					Confirm(open);
				}
				else if ((DateTime.Now - lastState).TotalMilliseconds >= (push ? 30000.0 : stateEveryMs))
				{
					lastState = DateTime.Now;
					RefreshAccountState();
					RefreshPositions();
					stateEveryMs = Math.Max(2000.0, stateEveryMs * 0.92);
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

	// Lot step / min lot / tick size for the session's symbols, one per pass.
	private bool LoadNextDetails()
	{
		foreach (KeyValuePair<string, TlInstrument> kv in symbolMap.ToArray())
		{
			if (kv.Value.DetailsLoaded)
			{
				continue;
			}
			try
			{
				LoadDetails(kv.Value);
			}
			catch (Exception ex)
			{
				kv.Value.DetailsLoaded = true;
				WriteToLog("details for " + kv.Value.Name + " not available: " + ex.Message);
				return false;
			}
			GClass47 sym = SymbolsList.ToArray().FirstOrDefault(s => s.Name == kv.Key);
			if (sym != null && kv.Value.TickDigits >= 0 && kv.Value.TickDigits != sym.NumDigits)
			{
				WriteToLog("note: " + kv.Key + " has " + sym.NumDigits + " digits in DAAS, TradeLocker quotes it with " + kv.Value.TickDigits);
			}
			return false;
		}
		return true;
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

	private void Confirm(TlPending[] open)
	{
		long from = open.Min(x => x.SentMs) - 15000L;
		JObject r = Send(HttpMethod.Get, "/trade/accounts/" + accountId + "/ordersHistory?from=" + from.ToString(CultureInfo.InvariantCulture), null, "GET_ORDERS_HISTORY");
		JArray rows = (r["d"]?["ordersHistory"] as JArray) ?? new JArray();
		Dictionary<string, int> c = Cols("ordersHistoryConfig");
		foreach (TlPending p in open)
		{
			if (!p.Close)
			{
				JToken row = rows.FirstOrDefault(x => S(Cell(x, c, "id")) == p.OrderId);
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
							Filled(p, positionId, D(Cell(row, c, "avgPrice")), filled);
						}
						else
						{
							Reject(p, "TradeLocker: " + st);
						}
					}
				}
				else if (NowMs() - p.SentMs > 20000L)
				{
					// Not in the history yet: a position may still have been opened.
					RefreshPositions();
					TlPosition pos = FindNewPosition(p);
					if (pos != null)
					{
						Filled(p, pos.Id, pos.AvgPrice, pos.Qty);
					}
					else if (NowMs() - p.SentMs > 60000L)
					{
						WriteToLog("WARNING: order " + p.ClientId + " (TradeLocker " + p.OrderId + ") not confirmed after 60 s; check the account for an unmanaged position");
						Reject(p, "not confirmed by TradeLocker");
					}
				}
				continue;
			}
			JToken closeRow = rows.Where(x => S(Cell(x, c, "positionId")) == p.PositionId && S(Cell(x, c, "side")).Equals(p.Side, StringComparison.OrdinalIgnoreCase) && L(Cell(x, c, "createdDate")) >= p.SentMs - 3000L && D(Cell(x, c, "filledQty")) > 0.0).OrderByDescending(x => L(Cell(x, c, "createdDate"))).FirstOrDefault();
			if (closeRow != null)
			{
				// The order history has no P/L: take it from the closed positions report when listed.
				double[] rep = ClosedPositionReport(p.PositionId);
				if (rep != null)
				{
					Filled(p, p.PositionId, D(Cell(closeRow, c, "avgPrice")), D(Cell(closeRow, c, "filledQty")), "poll", rep[1] + rep[3], rep[2]);
				}
				else
				{
					Filled(p, p.PositionId, D(Cell(closeRow, c, "avgPrice")), D(Cell(closeRow, c, "filledQty")));
				}
				continue;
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
			else if (NowMs() - p.SentMs > 120000L)
			{
				WriteToLog("WARNING: close " + p.ClientId + " of position " + p.PositionId + " not confirmed after 120 s");
				Reject(p, "close not confirmed by TradeLocker");
			}
		}
	}

	private TlPosition FindNewPosition(TlPending p)
	{
		lock (pending)
		{
			return positions.Where(x => x.InstrumentId == p.Inst.Id && x.Side.Equals(p.Side, StringComparison.OrdinalIgnoreCase) && !reportedPositions.Contains(x.Id) && (x.OpenMs == 0L || x.OpenMs >= p.SentMs - 5000L)).OrderBy(x => Math.Abs(x.Qty - p.Qty)).FirstOrDefault();
		}
	}

	private void RefreshPositions()
	{
		JObject r = Send(HttpMethod.Get, "/trade/accounts/" + accountId + "/positions", null, "GET_POSITIONS");
		Dictionary<string, int> c = Cols("positionsConfig");
		List<TlPosition> list = new List<TlPosition>();
		foreach (JToken row in (r["d"]?["positions"] as JArray) ?? new JArray())
		{
			list.Add(new TlPosition
			{
				Id = S(Cell(row, c, "id")),
				InstrumentId = L(Cell(row, c, "tradableInstrumentId")),
				Side = S(Cell(row, c, "side")),
				Qty = D(Cell(row, c, "qty")),
				AvgPrice = D(Cell(row, c, "avgPrice")),
				OpenMs = L(Cell(row, c, "openDate")),
				UnrealizedPl = D(Cell(row, c, "unrealizedPl")),
				StrategyId = S(Cell(row, c, "strategyId"))
			});
		}
		positions = list;
		positionsAt = DateTime.Now;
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

	private static string Protect(string plain)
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
			return plain;
		}
	}

	private static string Unprotect(string stored)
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
			key.SetValue("TLPassword", Protect(Password));
			key.SetValue("TLServer", Server ?? string.Empty);
			key.SetValue("TLAccount", Account ?? string.Empty);
			key.SetValue("TLDeveloperKey", Protect(DeveloperKey));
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
