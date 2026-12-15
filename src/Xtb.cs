using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FXCommonObjects;
using Microsoft.Win32;

// XTB connector: trades through the xStation5 web platform the way its own page does (XTB closed its public xAPI on
// 14 March 2025). Wire format in XtbWire.cs, protocol notes in research/xtb/XTB-PROTOCOL.md. The calls are made
// from inside a real Chrome window on xStation5 (XtbChrome.cs): XTB's firewall refuses logins from anything else.
//   login      signon/v2/tickets (username, password) -> TGT; AuthService/CreateAccessToken (TGT, account) -> JWT,
//              refreshed every TokenRefreshMs (the platform does it every 240 s)
//   symbols    InstrumentSearchService/Search (exact ticker, with aliases: XAUUSD -> GOLD, BTCUSD -> BITCOIN ...),
//              CfdTradingNewOrderTicketService/GetTicketConfiguration (lot min / max / step, contract size)
//   prices     SubscribeClickTradeMarketOrderDetails, one stream per instrument: buy price = ask, sell price = bid,
//              plus the platform's own trading state (market closed, close only, no price, trading disabled)
//   positions  PositionService/SubscribePositionGroups: first message = all open positions, then UPDATE (new
//              position with its details, or valuation only) and CLOSE (position ids that left)
//   open       CfdTradingNewOrderService/NewMarketOrder -> orderId; the fill is the position whose order_id is it
//   close      CfdTradingNewOrderService/ClosePositions (position id, full volume); the fill is its CLOSE event
// Fills are reported like the other connectors: ExchangeOrderId = PositionId = XTB position id.
// An order is never sent twice. When its outcome does not arrive (timeout, connection lost after sending) it is
// looked for in the position list (by order id, or by symbol, side and size), and after OpenGiveUpMs it is reported
// as rejected with "check at the broker". A refused order is reported at once with the broker's reason.
// Not supported: partial close, broker-side SL/TP (DAAS hidden SL/TP work), limit/stop orders, two-factor login.
// Every callback into DAAS is wrapped: an exception on a connector thread must never take the process down.
public sealed class XtbConnector : GInterface0
{
	public const string MAuth = "pl.xtb.ipax.pub.grpc.auth.v2.AuthService/CreateAccessToken";

	public const string MSearch = "pl.xtb.ipax.pub.grpc.trading.instrumentsearch.v2.InstrumentSearchService/Search";

	public const string MTicket = "pl.xtb.ipax.pub.grpc.cfdtradingneworderticket.v1.CfdTradingNewOrderTicketService/GetTicketConfiguration";

	public const string MQuotes = "pl.xtb.ipax.pub.grpc.cfdtradingneworderticket.v1.CfdTradingNewOrderTicketService/SubscribeClickTradeMarketOrderDetails";

	public const string MPositions = "pl.xtb.ipax.pub.grpc.trading.portfolio.position.v2.PositionService/SubscribePositionGroups";

	public const string MOpen = "pl.xtb.ipax.pub.grpc.cfdtradingneworder.v1.CfdTradingNewOrderService/NewMarketOrder";

	public const string MClose = "pl.xtb.ipax.pub.grpc.cfdtradingneworder.v1.CfdTradingNewOrderService/ClosePositions";

	private sealed class XInst
	{
		public int Id;

		public string Ticker = string.Empty;

		public double Min;

		public double Max;

		public double Step;

		public int VolScale = 2;

		public double ContractSize;

		public int Digits = -1;

		// null = tradable; otherwise the platform's reason (MARKET_CLOSED, CLOSE_ONLY, ...).
		public volatile string Blocked;

		public double Bid;

		public double Ask;

		public DateTime QuoteUtc = DateTime.MinValue;

		public IDisposable Stream;

		public int StreamSeq;

		public DateTime StreamOpenedUtc = DateTime.MinValue;

		public bool StreamEnded;

		public bool DigitsChecked;
	}

	private sealed class XPos
	{
		public long Id;

		public long OrderId;

		public int InstId;

		public bool Buy;

		public double Lots;

		public double OpenPrice;

		public long OpenMs;

		public double Market;

		// Net P/L in account currency (the platform sends cents).
		public double Profit;

		public bool HasProfit;
	}

	private sealed class XPending
	{
		public bool Close;

		public string ClientId;

		public FXOrder Order;

		public XInst Inst;

		public double Qty;

		public bool Buy;

		public long OrderId;

		public long PositionId;

		public long SentMs;

		// The request is on the wire (or was): the order may exist at XTB, so it is never rejected without proof.
		public bool Posting;

		// Accepted by XTB, or outcome unknown: the position list decides.
		public bool Placed;

		public bool Unknown;

		public bool Done;

		public HashSet<long> Before = new HashSet<long>();

		public long GraceFromMs;

		public bool LongWarned;

		public long GoneMs;
	}

	private sealed class XtbException : Exception
	{
		public readonly bool Auth;

		public XtbException(string message, bool auth = false)
			: base(message)
		{
			Auth = auth;
		}
	}

	// ---------------------------------------------------------------- settings (saved)

	public string Username = string.Empty;

	public string Password = string.Empty;

	// Trading account number (xStation shows it under the balance, e.g. 23731368) and its server code.
	public string AccountNumber = string.Empty;

	public string Server = "XS-demo1";

	// Device id sent at login, kept per session (the web platform keeps one per browser).
	public string Fingerprint = string.Empty;

	// ---------------------------------------------------------------- timings (the tests shorten them)

	internal long TokenRefreshMs = 200000L;

	internal long OpenGiveUpMs = 90000L;

	internal long OpenWarnMs = 30000L;

	internal long CloseGiveUpMs = 20000L;

	// A position that left the list without a CLOSE event (reopened stream) is reported after this long.
	internal long VanishMs = 2000L;

	internal int CallTimeoutMs = 15000;

	internal long QuoteSilenceMs = 30000L;

	internal int ReconnectBaseMs = 2000;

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

	public string Host => "xstation5.xtb.com";

	// ---------------------------------------------------------------- runtime

	private readonly IXtbTransport transport;

	private readonly object connectLock = new object();

	private readonly object reconnectLock = new object();

	private readonly object raiseLock = new object();

	private readonly object positionsLock = new object();

	private readonly List<XPending> pending = new List<XPending>();

	// Positions DAAS opened in this run: only their broker-side closes are reported.
	private readonly Dictionary<long, XPos> daasPositions = new Dictionary<long, XPos>();

	private readonly HashSet<long> closeBooked = new HashSet<long>();

	private readonly HashSet<long> claimed = new HashSet<long>();

	private Dictionary<long, XPos> positions = new Dictionary<long, XPos>();

	// The position stream sent its first message (the full list) since it was opened.
	private bool positionsLoaded;

	private IDisposable positionsStream;

	private int positionsSeq;

	private volatile bool positionsEnded;

	private DateTime positionsOpenedUtc = DateTime.MinValue;

	private readonly ManualResetEvent positionsReady = new ManualResetEvent(false);

	// Positions that left the list while the stream was reopened (id -> first time missed).
	private readonly Dictionary<long, long> vanishedAt = new Dictionary<long, long>();

	private readonly Dictionary<string, double> brokerProfitById = new Dictionary<string, double>(StringComparer.Ordinal);

	// DAAS symbol name -> instrument (copy-on-write).
	private volatile Dictionary<string, XInst> symbolMap = new Dictionary<string, XInst>(StringComparer.Ordinal);

	private volatile Dictionary<int, XInst> instById = new Dictionary<int, XInst>();

	private volatile string token;

	private long tokenAtMs;

	private string tgt = string.Empty;

	private int generation;

	private bool userDisconnected = true;

	private Timer reconnectTimer;

	private int reconnectFailures;

	private volatile bool authFailed;

	// XTB's firewall refused the login: never retried on its own (only a Connect by hand starts again).
	private volatile bool firewallStop;

	private int clientSeq = (Environment.TickCount & 0xFFFFF) * 10;

	public string AccountCurrency { get; private set; } = string.Empty;

	public string AccountName => AccountNumber;

	public bool IsConnected => status == ConnectionStatus.CONNECTED;

	// XTB's firewall refuses logins that do not come from a browser: the real connector works through Chrome.
	public XtbConnector()
		: this(new XtbChromeTransport())
	{
	}

	public XtbConnector(IXtbTransport transport)
	{
		this.transport = transport;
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

	private static string Num(double v)
	{
		return v.ToString("0.########", CultureInfo.InvariantCulture);
	}

	private static long NowMs()
	{
		return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
	}

	public static string Norm(string s)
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

	// XTB tickers for the names DAAS sessions usually carry. The exact name is always tried first.
	public static List<string> TickerCandidates(string daasSymbol)
	{
		List<string> r = new List<string>();
		string raw = (daasSymbol ?? string.Empty).Trim();
		string n = Norm(raw.Split('.')[0]);
		void Add(string s)
		{
			if (!string.IsNullOrEmpty(s) && !r.Contains(s))
			{
				r.Add(s);
			}
		}
		Add(raw.ToUpperInvariant());
		Add(n);
		Dictionary<string, string> alias = new Dictionary<string, string>
		{
			["XAUUSD"] = "GOLD",
			["XAU"] = "GOLD",
			["GOLD"] = "GOLD",
			["XAGUSD"] = "SILVER",
			["XAG"] = "SILVER",
			["BTCUSD"] = "BITCOIN",
			["BTC"] = "BITCOIN",
			["XBTUSD"] = "BITCOIN",
			["ETHUSD"] = "ETHEREUM",
			["ETH"] = "ETHEREUM",
			["NAS100"] = "US100",
			["NSDQ"] = "US100",
			["USTEC"] = "US100",
			["NDX"] = "US100",
			["DJ30"] = "US30",
			["DOW"] = "US30",
			["DJI"] = "US30",
			["GER40"] = "DE40",
			["DAX"] = "DE40",
			["DAX40"] = "DE40",
			["SPX500"] = "US500",
			["SPX"] = "US500",
			["SP500"] = "US500",
			["USOIL"] = "OIL.WTI",
			["WTI"] = "OIL.WTI"
		};
		if (alias.TryGetValue(n, out string a))
		{
			Add(a);
		}
		return r;
	}

	private string NextClientId(string prefix)
	{
		return prefix + Interlocked.Increment(ref clientSeq).ToString(CultureInfo.InvariantCulture);
	}

	private XtbCall Call(string method, PbWriter req, bool auth = true)
	{
		return transport.Unary(method, req?.ToArray() ?? new byte[0], auth ? token : null, CallTimeoutMs);
	}

	private static string CallText(XtbCall c)
	{
		if (c.Http == 0)
		{
			return c.NotSent ? ("not sent: " + c.Error) : ("no reply: " + c.Error);
		}
		return "HTTP " + c.Http + ((c.Grpc > 0) ? (" grpc " + c.Grpc + (string.IsNullOrEmpty(c.GrpcMessage) ? string.Empty : (" " + c.GrpcMessage))) : string.Empty);
	}

	// gRPC UNAUTHENTICATED (16) / PERMISSION_DENIED (7), or HTTP 401 / 403: the token is no longer accepted.
	private static bool AuthRefused(XtbCall c)
	{
		return c.Http == 401 || c.Http == 403 || c.Grpc == 16 || c.Grpc == 7;
	}

	// ---------------------------------------------------------------- login and token

	private void Login()
	{
		if (string.IsNullOrEmpty(Fingerprint))
		{
			byte[] b = new byte[32];
			using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
			{
				rng.GetBytes(b);
			}
			Fingerprint = string.Concat(b.Select(x => x.ToString("x2")));
		}
		if (transport is XtbChromeTransport chrome)
		{
			chrome.Profile = Norm(Username);
			chrome.Log = WriteToLog;
		}
		transport.Reset();
		XtbLogin l = transport.Login(Username.Trim(), Password, Fingerprint);
		if (l.Http == 0)
		{
			throw new XtbException("login: XTB not reachable (" + l.Error + ")");
		}
		if (l.Http >= 500)
		{
			throw new XtbException("login: XTB answered HTTP " + l.Http + " " + l.Error);
		}
		if (l.Http == 403 && l.Error.IndexOf("firewall", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			firewallStop = true;
			throw new XtbException(l.Error + ". NOT retried: a blocked login is logged by XTB, so DAAS stops here; reconnect by hand", auth: true);
		}
		if (l.Http >= 400 || (string.IsNullOrEmpty(l.Ticket) && l.Phase.Length == 0))
		{
			throw new XtbException("login refused (HTTP " + l.Http + "): " + (l.Error.Length > 0 ? l.Error : "wrong username or password"), auth: true);
		}
		if (l.Phase.Equals("SESSION", StringComparison.OrdinalIgnoreCase))
		{
			// Logged in by the xStation page in Chrome: the session cookie gives the token, there is no ticket.
			tgt = string.Empty;
			return;
		}
		if (!l.Phase.Equals("TGT_CREATED", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(l.Ticket))
		{
			// Two-factor login, password change, accepting terms...: only possible in the web platform.
			throw new XtbException("login needs another step (" + (l.Phase.Length > 0 ? l.Phase : "no ticket") + "): finish it in xStation5 in a browser (two-factor login is not supported here)", auth: true);
		}
		tgt = l.Ticket;
	}

	private long AccountNo()
	{
		if (!long.TryParse((AccountNumber ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long n) || n <= 0)
		{
			throw new XtbException("account number missing or not a number (xStation shows it under the balance)", auth: true);
		}
		return n;
	}

	// withTgt: the first token after login; a refresh relies on the session cookie, as the web platform does.
	private void NewToken(bool withTgt)
	{
		PbWriter req = new PbWriter();
		if (withTgt && !string.IsNullOrEmpty(tgt))
		{
			req.Str(1, tgt);
		}
		req.Msg(2, new PbWriter().Int(1, AccountNo()).Str(2, (Server ?? string.Empty).Trim()));
		XtbCall c = transport.Unary(MAuth, req.ToArray(), null, CallTimeoutMs);
		if (!c.Ok || c.First == null)
		{
			throw new XtbException("access token: " + CallText(c));
		}
		PbMsg m = c.First;
		PbMsg ok = m.Msg(1);
		if (ok != null && ok.Str(1).Length > 0)
		{
			token = ok.Str(1);
			Interlocked.Exchange(ref tokenAtMs, NowMs());
			return;
		}
		PbMsg err = m.Msg(2);
		int code = err?.Int(1) ?? 0;
		string text = code switch
		{
			1 => "not authenticated",
			2 => "account " + AccountNumber + " on server " + Server + " is not one of this login's accounts",
			3 => "too many requests",
			_ => "error " + code,
		};
		throw new XtbException("access token refused: " + text + ((err != null && err.Str(2).Length > 0) ? (" (" + err.Str(2) + ")") : string.Empty), code == 1 || code == 2);
	}

	private void RefreshToken(int gen)
	{
		try
		{
			NewToken(withTgt: false);
		}
		catch (Exception first)
		{
			if (string.IsNullOrEmpty(tgt))
			{
				WriteToLog("token renewal failed: " + first.Message);
				Broken(gen, "token could not be renewed (logging in again)");
				return;
			}
			try
			{
				NewToken(withTgt: true);
				WriteToLog("token renewed with the login ticket (" + first.Message + ")");
			}
			catch (Exception ex)
			{
				WriteToLog("token renewal failed: " + ex.Message);
				Broken(gen, "token could not be renewed");
			}
		}
	}

	// ---------------------------------------------------------------- symbols

	private Dictionary<string, int> SearchTickers(string query)
	{
		Dictionary<string, int> r = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		XtbCall c = Call(MSearch, new PbWriter().Str(1, query));
		PbMsg ok = c.Ok ? c.First?.Msg(1) : null;
		if (ok == null)
		{
			if (!c.Ok)
			{
				WriteToLog("search " + query + ": " + CallText(c));
			}
			return r;
		}
		foreach (PbMsg inst in ok.Msgs(1))
		{
			PbMsg cfd = inst.Msg(1)?.Msg(2);
			if (cfd == null)
			{
				continue;
			}
			string ticker = inst.Str(2);
			if (ticker.Length > 0 && !r.ContainsKey(ticker))
			{
				r[ticker] = cfd.Int(1);
			}
		}
		return r;
	}

	private XInst LoadInstrument(int id, string ticker)
	{
		XInst x = new XInst
		{
			Id = id,
			Ticker = ticker
		};
		XtbCall c = Call(MTicket, new PbWriter().Int(1, id));
		PbMsg m = c.Ok ? c.First : null;
		if (m == null)
		{
			WriteToLog(ticker + ": ticket configuration not loaded (" + CallText(c) + "), sizes rounded to 0.01 lots");
			return x;
		}
		PbMsg vol = m.Msg(2)?.Msg(1)?.Msg(1)?.Msg(1);
		PbMsg stepper = vol?.Msg(2);
		if (stepper != null)
		{
			x.Min = stepper.Double(1);
			x.Max = stepper.Double(2);
			x.Step = stepper.Double(3);
		}
		if (vol != null && vol.Has(3))
		{
			x.VolScale = Math.Max(0, Math.Min(8, vol.Int(3)));
		}
		else if (x.Step > 0.0)
		{
			x.VolScale = Math.Max(0, (int)Math.Ceiling(-Math.Log10(x.Step) - 1e-9));
		}
		string ccy = m.Msg(4)?.Str(1) ?? string.Empty;
		if (ccy.Length > 0)
		{
			AccountCurrency = ccy;
		}
		PbMsg cfg = m.Msg(5);
		if (cfg != null)
		{
			x.ContractSize = PbMsg.Scaled(cfg.Msg(6));
		}
		return x;
	}

	private void MapSymbols()
	{
		Dictionary<string, XInst> map = new Dictionary<string, XInst>(StringComparer.Ordinal);
		Dictionary<int, XInst> byId = new Dictionary<int, XInst>(instById);
		Dictionary<string, XInst> byTicker = byId.Values.ToDictionary(i => i.Ticker, StringComparer.OrdinalIgnoreCase);
		List<string> missing = new List<string>();
		foreach (GClass47 s in SymbolsList.ToArray())
		{
			XInst found = null;
			foreach (string cand in TickerCandidates(s.Name))
			{
				if (byTicker.TryGetValue(cand, out found))
				{
					break;
				}
				Dictionary<string, int> hits = SearchTickers(cand);
				KeyValuePair<string, int> hit = hits.FirstOrDefault(h => Norm(h.Key) == Norm(cand));
				if (hit.Key == null)
				{
					continue;
				}
				found = LoadInstrument(hit.Value, hit.Key);
				byId[found.Id] = found;
				byTicker[found.Ticker] = found;
				break;
			}
			if (found == null)
			{
				missing.Add(s.Name);
				continue;
			}
			map[s.Name] = found;
			WriteToLog(s.Name + " -> XTB " + found.Ticker + " (id " + found.Id + ", lots " + Num(found.Min) + " to " + Num(found.Max) + " step " + Num(found.Step) + (found.ContractSize > 0.0 ? (", contract " + Num(found.ContractSize)) : string.Empty) + ")");
		}
		instById = byId;
		symbolMap = map;
		WriteToLog("Symbols: " + map.Count + " mapped" + (missing.Count > 0 ? (", not found on XTB: " + string.Join(", ", missing)) : string.Empty));
	}

	private XInst Resolve(string symbol)
	{
		if (symbol != null && symbolMap.TryGetValue(symbol, out XInst inst))
		{
			return inst;
		}
		return null;
	}

	// ---------------------------------------------------------------- prices

	private static readonly string[] DisabledReasons = new string[16]
	{
		null, "INVALID_SIZE", "CLOSE_ONLY", "MARKET_PRE_OPEN", "MARKET_CLOSED", "NO_COVERAGE_IN_STOCK", "NO_PRICE", "INSUFFICIENT_LIQUIDITY",
		"INVALID_SL", "INVALID_TP", "INVALID_PRICE", "SHORT_SELLING_DISABLED", "SL_OR_TP_INDICATES_OTHER_SIDE", "TRADING_DISABLED", "INVALID_BOTH_SL_TP", "INVALID_EXPIRATION_DATE"
	};

	// Reasons that stop every market order of the instrument (the others are about the ticket's own inputs).
	private static readonly HashSet<string> BlockingReasons = new HashSet<string> { "CLOSE_ONLY", "MARKET_PRE_OPEN", "MARKET_CLOSED", "NO_PRICE", "INSUFFICIENT_LIQUIDITY", "TRADING_DISABLED" };

	private void OpenQuotes(XInst inst, int gen)
	{
		int seq;
		lock (inst)
		{
			try
			{
				inst.Stream?.Dispose();
			}
			catch
			{
			}
			seq = ++inst.StreamSeq;
			inst.StreamEnded = false;
			inst.StreamOpenedUtc = DateTime.UtcNow;
		}
		double size = inst.Min > 0.0 ? inst.Min : 0.01;
		PbWriter req = new PbWriter().Msg(1, new PbWriter().Msg(2, SizeWriter(size, Math.Max(inst.VolScale, 2)))).Int(2, inst.Id);
		IDisposable h = transport.Stream(MQuotes, req.ToArray(), token, delegate(byte[] b)
		{
			if (gen == generation && seq == inst.StreamSeq)
			{
				OnQuote(inst, b);
			}
		}, delegate(string why)
		{
			if (gen == generation && seq == inst.StreamSeq)
			{
				inst.StreamEnded = true;
				WriteToLog(inst.Ticker + " prices: " + why);
			}
		});
		lock (inst)
		{
			if (seq == inst.StreamSeq)
			{
				inst.Stream = h;
			}
			else
			{
				h.Dispose();
			}
		}
	}

	private void OnQuote(XInst inst, byte[] b)
	{
		PbMsg m;
		try
		{
			m = PbMsg.Parse(b);
		}
		catch (Exception ex)
		{
			WriteToLog(inst.Ticker + " prices: unreadable message (" + ex.Message + ")");
			return;
		}
		string blocked = null;
		PbMsg ok = m.Msg(1);
		if (ok != null)
		{
			PbMsg buy = ok.Msg(3);
			PbMsg sell = ok.Msg(4);
			blocked = ButtonBlock(buy?.Msg(2)) ?? ButtonBlock(sell?.Msg(2));
			if (ok.Int(1) == 3 && blocked == null)
			{
				blocked = "MARKET_CLOSED";
			}
			PbMsg ap = buy?.Msg(1);
			PbMsg bp = sell?.Msg(1);
			if (ap != null && bp != null)
			{
				double ask = PbMsg.Scaled(ap);
				double bid = PbMsg.Scaled(bp);
				if (bid > 0.0 && ask > 0.0)
				{
					inst.Digits = Math.Max(ap.Int(2), bp.Int(2));
					if (!inst.DigitsChecked)
					{
						inst.DigitsChecked = true;
						CheckDigits(inst);
					}
					inst.Bid = bid;
					inst.Ask = ask;
					inst.QuoteUtc = DateTime.UtcNow;
					Publish(inst, bid, ask);
				}
			}
		}
		else if (m.Has(3))
		{
			PbMsg d = m.Msg(3);
			blocked = d.Has(3) ? "CLOSE_ONLY" : (d.Int(1) == 3 ? "MARKET_CLOSED" : "TRADING_DISABLED");
			inst.QuoteUtc = DateTime.UtcNow;
		}
		else if (m.Has(2))
		{
			blocked = "NO_PRICE";
		}
		if (blocked != inst.Blocked)
		{
			WriteToLog(inst.Ticker + (blocked == null ? ": trading open again" : (": trading blocked by XTB (" + blocked + ")")));
			inst.Blocked = blocked;
		}
	}

	// DAAS computes points with the symbol list's digits: a mismatch with XTB's prices is worth a warning.
	private void CheckDigits(XInst inst)
	{
		foreach (KeyValuePair<string, XInst> kv in symbolMap)
		{
			GClass47 sym = (kv.Value == inst) ? GetSymbolByName(kv.Key) : null;
			if (sym != null && sym.NumDigits != inst.Digits)
			{
				WriteToLog("WARNING " + kv.Key + ": XTB prices have " + inst.Digits + " decimals, the symbol list says " + sym.NumDigits + " (set Digits to " + inst.Digits + " in the session's Symbols tab)");
			}
		}
	}

	private static string ButtonBlock(PbMsg state)
	{
		PbMsg dis = state?.Msg(2);
		if (dis == null)
		{
			return null;
		}
		int r = dis.Int(1);
		string name = (r > 0 && r < DisabledReasons.Length) ? DisabledReasons[r] : ("REASON_" + r);
		return BlockingReasons.Contains(name) ? name : null;
	}

	private void Publish(XInst inst, double bid, double ask)
	{
		foreach (KeyValuePair<string, XInst> kv in symbolMap)
		{
			if (kv.Value != inst)
			{
				continue;
			}
			GClass47 sym = GetSymbolByName(kv.Key);
			if (sym == null)
			{
				continue;
			}
			double oldBid = sym.double_4;
			double oldAsk = sym.double_5;
			sym.double_4 = bid;
			sym.double_5 = ask;
			sym.dateTime_0 = DateTime.Now;
			sym.dateTime_1 = DateTime.Now;
			double eps = Math.Pow(10.0, -Math.Max(sym.NumDigits, 0) - 1);
			if (Math.Abs(bid - oldBid) <= eps && Math.Abs(ask - oldAsk) <= eps)
			{
				continue;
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
	}

	// Every blocking state reads as MARKET_CLOSED to the strategies (OneLeg: no error count, closes retried after 1 s):
	// the platform itself refuses market orders in these states.
	private static string BlockedText(XInst inst, string blocked)
	{
		return "XTB: not sent, " + inst.Ticker + " MARKET_CLOSED (platform state " + blocked + ")";
	}

	// Smallest scale that writes the size exactly (0.01 -> 1 / 2, as the web platform sends it).
	public static PbWriter SizeWriter(double lots, int maxScale)
	{
		int scale = 0;
		while (scale < maxScale && Math.Abs(Math.Round(lots * Math.Pow(10.0, scale)) - lots * Math.Pow(10.0, scale)) > 1e-6)
		{
			scale++;
		}
		return PbMsg.ScaledWriter(lots, scale);
	}

	// Last price to close at: bid for a long, ask for a short (0 when none yet).
	private static double Mark(XInst inst, bool closeLong)
	{
		if (inst == null)
		{
			return 0.0;
		}
		return closeLong ? inst.Bid : inst.Ask;
	}

	// ---------------------------------------------------------------- positions

	private void OpenPositions(int gen)
	{
		int seq;
		lock (positionsLock)
		{
			try
			{
				positionsStream?.Dispose();
			}
			catch
			{
			}
			seq = ++positionsSeq;
			positionsLoaded = false;
			positionsEnded = false;
			positionsOpenedUtc = DateTime.UtcNow;
			positionsReady.Reset();
		}
		IDisposable h = transport.Stream(MPositions, new byte[0], token, delegate(byte[] b)
		{
			if (gen == generation && seq == positionsSeq)
			{
				OnPositions(b);
			}
		}, delegate(string why)
		{
			if (gen == generation && seq == positionsSeq)
			{
				WriteToLog("positions: " + why);
				if (why.StartsWith("Chrome:", StringComparison.Ordinal))
				{
					// The browser or its xStation page is gone: start again from the login (Chrome is relaunched).
					Task.Run(delegate
					{
						Broken(gen, why);
					});
					return;
				}
				positionsEnded = true;
			}
		});
		lock (positionsLock)
		{
			if (seq == positionsSeq)
			{
				positionsStream = h;
			}
			else
			{
				h.Dispose();
			}
		}
	}

	private void OnPositions(byte[] b)
	{
		PbMsg ok;
		try
		{
			PbMsg m = PbMsg.Parse(b);
			ok = m.Msg(1);
			if (ok == null)
			{
				WriteToLog("positions: XTB sent an error" + (m.Has(2) ? string.Empty : " (empty message)"));
				return;
			}
		}
		catch (Exception ex)
		{
			WriteToLog("positions: unreadable message (" + ex.Message + ")");
			return;
		}
		bool close = ok.Int(1) == 2;
		List<long> closedIds = new List<long>();
		bool first;
		lock (positionsLock)
		{
			first = !positionsLoaded;
			Dictionary<long, XPos> next = first ? new Dictionary<long, XPos>() : new Dictionary<long, XPos>(positions);
			foreach (PbMsg g in ok.Msgs(2))
			{
				int instId = g.Msg(1)?.Msg(2)?.Int(1) ?? 0;
				PbMsg grp = g.Msg(3);
				if (grp == null)
				{
					continue;
				}
				foreach (PbMsg p in grp.Msgs(2))
				{
					long id = p.Long(1);
					if (id == 0)
					{
						continue;
					}
					if (close)
					{
						next.Remove(id);
						closedIds.Add(id);
						continue;
					}
					if (!next.TryGetValue(id, out XPos x))
					{
						x = (positions.TryGetValue(id, out XPos old) ? old : new XPos { Id = id, InstId = instId });
						next[id] = x;
					}
					PbMsg d = p.Msg(3);
					if (d != null)
					{
						x.InstId = instId;
						x.Lots = PbMsg.Scaled(d.Msg(1));
						x.Buy = d.Int(7) != 2;
						x.OpenPrice = d.Double(9);
						x.OpenMs = d.Long(11);
						x.OrderId = d.Long(14);
					}
					PbMsg v = p.Msg(2);
					if (v != null)
					{
						if (v.Has(4))
						{
							x.Market = v.Double(4);
						}
						if (v.Has(1) || v.Has(3))
						{
							x.Profit = v.Long(1) / 100.0;
							x.HasProfit = true;
						}
					}
				}
			}
			positions = next;
			positionsLoaded = true;
		}
		if (first)
		{
			positionsReady.Set();
		}
		foreach (long id in closedIds)
		{
			PositionClosed(id, "close event");
		}
		MatchOpens();
	}

	// Pending opens find their position: by XTB order id, or (outcome unknown) by symbol, side and size.
	private void MatchOpens()
	{
		List<Tuple<XPending, XPos>> fills = new List<Tuple<XPending, XPos>>();
		lock (positionsLock)
		{
			lock (pending)
			{
				foreach (XPending p in pending.Where(x => !x.Close && !x.Done && x.Placed))
				{
					XPos pos = null;
					if (p.OrderId != 0)
					{
						pos = positions.Values.FirstOrDefault(x => x.OrderId == p.OrderId && !claimed.Contains(x.Id));
					}
					else if (p.Unknown)
					{
						List<XPos> shape = positions.Values.Where(x => x.InstId == p.Inst.Id && x.Buy == p.Buy && Math.Abs(x.Lots - p.Qty) < 1e-9 && !claimed.Contains(x.Id) && !p.Before.Contains(x.Id) && x.OrderId != 0).ToList();
						if (shape.Count == 1)
						{
							pos = shape[0];
						}
						else if (shape.Count > 1 && !p.LongWarned)
						{
							WriteToLog("Order " + p.ClientId + ": " + shape.Count + " new positions look like it, not guessing which one");
						}
					}
					if (pos != null)
					{
						claimed.Add(pos.Id);
						fills.Add(Tuple.Create(p, pos));
					}
				}
			}
		}
		foreach (Tuple<XPending, XPos> f in fills)
		{
			Filled(f.Item1, f.Item2.Id, f.Item2.OpenPrice, f.Item2.Lots, f.Item1.OrderId != 0 ? "order id" : "symbol, side and size", 0.0, false);
		}
	}

	private void PositionClosed(long id, string via)
	{
		XPending close;
		XPos known;
		lock (positionsLock)
		{
			lock (pending)
			{
				close = pending.FirstOrDefault(x => x.Close && !x.Done && x.PositionId == id);
				daasPositions.TryGetValue(id, out known);
				if (close == null && (known == null || closeBooked.Contains(id)))
				{
					return;
				}
			}
		}
		XPos last = known;
		bool isLong = (close != null) ? !close.Buy : (last?.Buy ?? true);
		XInst inst = close?.Inst ?? ((last != null && instById.TryGetValue(last.InstId, out XInst i)) ? i : null);
		double price = Mark(inst, isLong);
		if (price <= 0.0 && last != null)
		{
			price = last.Market;
		}
		double profit = (last != null && last.HasProfit) ? last.Profit : double.NaN;
		if (close != null)
		{
			Filled(close, id, price, close.Qty, via, profit, true);
		}
		else
		{
			BrokerClose(id, price, profit, via);
		}
	}

	// ---------------------------------------------------------------- connect

	public Task Connect()
	{
		userDisconnected = false;
		firewallStop = false;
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
			WriteToLog("Connecting to XTB (user " + Username + ", account " + AccountNumber + " on " + Server + ")");
			CloseStreams();
			Login();
			NewToken(withTgt: tgt.Length > 0);
			authFailed = false;
			MapSymbols();
			OpenPositions(gen);
			if (!positionsReady.WaitOne(15000))
			{
				throw new XtbException("logged in, but XTB sent no position list within 15 s");
			}
			if (gen != generation)
			{
				return;
			}
			foreach (XInst inst in symbolMap.Values.Distinct())
			{
				OpenQuotes(inst, gen);
			}
			lock (pending)
			{
				long now = NowMs();
				foreach (XPending x in pending)
				{
					x.GraceFromMs = now;
				}
				if (pending.Count > 0)
				{
					WriteToLog("Reconnected with " + pending.Count + " order(s) in flight, waiting for their results");
				}
			}
			SetStatus(ConnectionStatus.CONNECTED);
			WriteToLog("Connected (account currency " + (AccountCurrency.Length > 0 ? AccountCurrency : "?") + ")");
			CheckProtocol(symbolMap.Values.Distinct().Count() + 1);
			MatchOpens();
			new Thread(() => MonitorLoop(gen))
			{
				IsBackground = true,
				Name = "XTB monitor"
			}.Start();
		}
		catch (Exception ex)
		{
			if (ex is XtbException xe && xe.Auth)
			{
				authFailed = true;
			}
			WriteToLog("Connect failed: " + ex.Message);
			if (gen == generation)
			{
				Interlocked.Increment(ref generation);
				CloseStreams();
				SetStatus(ConnectionStatus.BROKEN);
				ScheduleReconnect();
			}
		}
	}

	// Over HTTP/1.1 Chrome opens at most 6 connections per site and every stream keeps one: with 6 or more streams an
	// order would wait for a free connection forever. XTB serves HTTP/2 (one connection for everything) today.
	private void CheckProtocol(int streamCount)
	{
		if (!(transport is XtbChromeTransport chrome))
		{
			return;
		}
		string proto = chrome.ApiProtocol();
		WriteToLog("XTB API over " + (proto.Length > 0 ? proto : "?") + ", " + streamCount + " streams open");
		if (proto.Equals("http/1.1", StringComparison.OrdinalIgnoreCase) && streamCount >= 6)
		{
			WriteToLog("WARNING: over HTTP/1.1 Chrome keeps at most 6 connections to XTB and " + streamCount + " streams take them all: orders would wait. Use at most 4 symbols on this session");
		}
	}

	private void CloseStreams()
	{
		lock (positionsLock)
		{
			try
			{
				positionsStream?.Dispose();
			}
			catch
			{
			}
			positionsStream = null;
		}
		foreach (XInst inst in instById.Values)
		{
			lock (inst)
			{
				try
				{
					inst.Stream?.Dispose();
				}
				catch
				{
				}
				inst.Stream = null;
				inst.StreamSeq++;
			}
		}
	}

	public Task Disconnect()
	{
		userDisconnected = true;
		Interlocked.Increment(ref generation);
		StopReconnect();
		CloseStreams();
		FailUnsent("disconnected");
		SetStatus(ConnectionStatus.DISCONNECTED);
		WriteToLog("Disconnected");
		return Task.CompletedTask;
	}

	private int ReconnectDelayMs(int failures, bool refused)
	{
		int baseMs = refused ? Math.Max(ReconnectBaseMs, 60000) : ReconnectBaseMs;
		return (int)Math.Min(refused ? 900000.0 : 60000.0, baseMs * Math.Pow(2.0, Math.Min(failures, 8)));
	}

	private void ScheduleReconnect()
	{
		if (userDisconnected)
		{
			return;
		}
		if (firewallStop)
		{
			WriteToLog("Not reconnecting: XTB's firewall refused the login. Reconnect the session by hand when you want to try again");
			return;
		}
		lock (reconnectLock)
		{
			int delay = ReconnectDelayMs(reconnectFailures, authFailed);
			reconnectFailures++;
			reconnectTimer?.Dispose();
			reconnectTimer = new Timer(delegate
			{
				if (!userDisconnected && status != ConnectionStatus.CONNECTED)
				{
					ConnectCore();
				}
			}, null, delay, Timeout.Infinite);
			WriteToLog("Reconnecting in " + (delay / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + " s" + (authFailed ? " (login refused: check username, password, account and server)" : string.Empty));
		}
	}

	private void StopReconnect()
	{
		lock (reconnectLock)
		{
			reconnectTimer?.Dispose();
			reconnectTimer = null;
		}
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
		}
		WriteToLog("Connection lost: " + why);
		CloseStreams();
		FailUnsent(why);
		SetStatus(ConnectionStatus.BROKEN);
		lock (reconnectLock)
		{
			reconnectFailures = 0;
		}
		ScheduleReconnect();
	}

	// ---------------------------------------------------------------- orders

	public bool SendOrder(FXOrder Order)
	{
		if (status != ConnectionStatus.CONNECTED)
		{
			return false;
		}
		XInst inst = Resolve(Order.Symbol);
		if (inst == null)
		{
			WriteToLog("SendOrder: " + Order.Symbol + " is not mapped to an XTB instrument");
			return false;
		}
		LastOrderSendTime = DateTime.Now;
		Order.TimeSent = DateTime.Now;
		Order.ClientOrderId = NextClientId("XT");
		bool buy = Order.Side != ordSide.SELL;
		XPending p = new XPending
		{
			ClientId = Order.ClientOrderId,
			Order = new FXOrder(Order),
			Inst = inst,
			Buy = buy,
			SentMs = NowMs()
		};
		string blocked = inst.Blocked;
		if (blocked != null)
		{
			// Same words as MT5's MARKET_CLOSED, so the strategies treat it the same way (no error count, no retry storm).
			RejectLocally(p, BlockedText(inst, blocked));
			return true;
		}
		bool known = inst.Step > 0.0 || inst.Min > 0.0;
		if (!TlLots.Snap(Order.Volume, known, inst.Step, inst.Min, inst.Max, out double qty, out string lotWhy))
		{
			RejectLocally(p, "XTB: order not sent: " + lotWhy);
			return true;
		}
		p.Qty = qty;
		if (Order.Type != ordType.MARKET)
		{
			WriteToLog("note: XTB " + Order.Type + " orders are not supported, " + Order.ClientOrderId + " is sent as a market order");
		}
		if (Order.RealStopLoss > 0.0 || Order.RealTakeProfit > 0.0)
		{
			WriteToLog("note: broker SL/TP are not sent to XTB for " + Order.ClientOrderId + " (DAAS hidden SL/TP still apply)");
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
		WriteToLog("Send " + p.ClientId + " " + (buy ? "buy" : "sell") + " " + Num(qty) + " " + Order.Symbol + (inst.Ticker.Equals(Order.Symbol, StringComparison.Ordinal) ? string.Empty : (" (" + inst.Ticker + ")")) + " @ " + Num(Order.RequestedPrice));
		return true;
	}

	// The request may go out now. Marks the order as on the wire under the lock the disconnect handling takes to
	// reject orders that were not sent: an order is either rejected before this or never rejected without proof.
	private bool BeginPost(XPending p, int gen)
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
		Reject(p, "XTB: connection lost before the order was sent");
		return false;
	}

	private void PlaceOpen(XPending p, int gen)
	{
		long queued = NowMs() - p.SentMs;
		lock (positionsLock)
		{
			p.Before = new HashSet<long>(positions.Keys);
		}
		PbWriter req = new PbWriter().Int(1, p.Inst.Id).Msg(2, new PbWriter().Msg(2, SizeWriter(p.Qty, Math.Max(p.Inst.VolScale, 2)))).Int(3, p.Buy ? 1 : 2);
		if (!BeginPost(p, gen))
		{
			return;
		}
		XtbCall c = Call(MOpen, req);
		string timing = " (" + (NowMs() - p.SentMs) + " ms: queued " + queued + ", request " + c.Ms + ")";
		if (c.NotSent)
		{
			WriteToLog("Order " + p.ClientId + " not sent: " + c.Error);
			Reject(p, "XTB: order not sent (" + c.Error + ")");
			return;
		}
		if (AuthRefused(c))
		{
			// Refused before it reached the order service: not executed.
			WriteToLog("Order " + p.ClientId + " refused: session expired (" + CallText(c) + ")");
			Reject(p, "XTB: session expired, the order was not executed");
			Broken(gen, "session expired on an order");
			return;
		}
		if (c.Ok && c.First != null)
		{
			PbMsg m = c.First;
			PbMsg ok = m.Msg(2);
			if (ok != null && ok.Long(1) != 0)
			{
				p.OrderId = ok.Long(1);
				p.Placed = true;
				WriteToLog("Order " + p.ClientId + " accepted by XTB, order " + p.OrderId + timing + ", waiting for the position");
				MatchOpens();
				return;
			}
			PbMsg err = m.Msg(3);
			if (err != null)
			{
				string why = OpenError(err);
				WriteToLog("Order " + p.ClientId + " refused by XTB: " + why + timing);
				Reject(p, "XTB: " + why);
				return;
			}
		}
		if (c.Http == 400 || c.Grpc == 3 || c.Grpc == 9 || c.Grpc == 11 || c.Grpc == 12)
		{
			// INVALID_ARGUMENT, FAILED_PRECONDITION, OUT_OF_RANGE, UNIMPLEMENTED: refused before execution.
			WriteToLog("Order " + p.ClientId + " refused: " + CallText(c) + timing);
			Reject(p, "XTB: refused (" + CallText(c) + ")");
			return;
		}
		// Timeout, dropped connection, 5xx, unexpected reply: the order may exist. The position list decides.
		p.Unknown = true;
		p.Placed = true;
		WriteToLog("Order " + p.ClientId + " outcome unknown (" + CallText(c) + ")" + timing + ", looking for it in the positions; it is NOT sent again");
		MatchOpens();
	}

	private static string OpenError(PbMsg err)
	{
		PbMsg other = err.Msg(1);
		if (other != null)
		{
			string msg = other.Str(2);
			return (msg.Length > 0 ? msg : "refused") + (other.Int(1) != 0 ? (" (code " + other.Int(1) + ")") : string.Empty);
		}
		if (err.Has(3))
		{
			PbMsg min = err.Msg(3);
			return "order value lower than the minimum " + min.Int(1) + " " + min.Str(2);
		}
		if (err.Has(2))
		{
			return err.Int(2) == 1 ? "order value lower than the minimum" : ("error type " + err.Int(2));
		}
		return "refused (no reason given)";
	}

	public bool CloseOrder(FXOrder Order)
	{
		if (status != ConnectionStatus.CONNECTED)
		{
			return false;
		}
		string code = string.IsNullOrEmpty(Order.ExchangeOrderId) ? Order.PositionId : Order.ExchangeOrderId;
		if (!long.TryParse(code, NumberStyles.Integer, CultureInfo.InvariantCulture, out long id) || id <= 0)
		{
			WriteToLog("CloseOrder: no XTB position id on " + Order.Symbol + " order");
			return false;
		}
		XPos pos;
		lock (positionsLock)
		{
			positions.TryGetValue(id, out pos);
		}
		XInst inst = Resolve(Order.Symbol);
		if (inst == null && pos != null)
		{
			instById.TryGetValue(pos.InstId, out inst);
		}
		if (inst == null)
		{
			WriteToLog("CloseOrder: " + Order.Symbol + " is not mapped to an XTB instrument");
			return false;
		}
		lock (pending)
		{
			if (pending.Any(x => x.Close && !x.Done && x.PositionId == id))
			{
				WriteToLog("CloseOrder: position " + id + " is already being closed");
				return false;
			}
		}
		LastOrderSendTime = DateTime.Now;
		Order.ClientOrderId = NextClientId("XTC");
		string blocked = inst.Blocked;
		// Strategies pass the closing order (side already reversed): a SELL closes a long.
		bool isLong = (pos != null) ? pos.Buy : (Order.Side == ordSide.SELL);
		XPending p = new XPending
		{
			Close = true,
			ClientId = Order.ClientOrderId,
			Order = new FXOrder(Order),
			Inst = inst,
			Qty = (pos != null && pos.Lots > 0.0) ? pos.Lots : Order.Volume,
			PositionId = id,
			Buy = !isLong,
			SentMs = NowMs()
		};
		if (blocked != null && blocked != "CLOSE_ONLY")
		{
			RejectLocally(p, BlockedText(inst, blocked) + ", position " + id + " is STILL OPEN");
			return true;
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
		WriteToLog("Close " + p.ClientId + " position " + id + " " + Order.Symbol + " " + Num(p.Qty) + " lots @ " + Num(Order.RequestedPrice));
		return true;
	}

	public bool CloseOrderPart(FXOrder Order, double volume)
	{
		WriteToLog("CloseOrderPart: partial closes are not supported on XTB (" + Order.Symbol + " " + Num(volume) + " lots not closed)");
		return false;
	}

	private void PlaceClose(XPending p, int gen)
	{
		long queued = NowMs() - p.SentMs;
		PbWriter req = new PbWriter().Msg(1, new PbWriter().Int(1, p.PositionId).Msg(2, SizeWriter(p.Qty, Math.Max(p.Inst.VolScale, 2))));
		if (!BeginPost(p, gen))
		{
			return;
		}
		XtbCall c = Call(MClose, req);
		string timing = " (" + (NowMs() - p.SentMs) + " ms: queued " + queued + ", request " + c.Ms + ")";
		if (c.NotSent)
		{
			WriteToLog("Close " + p.ClientId + " not sent: " + c.Error);
			Reject(p, "XTB: close not sent (" + c.Error + ")");
			return;
		}
		if (AuthRefused(c))
		{
			WriteToLog("Close " + p.ClientId + " refused: session expired (" + CallText(c) + ")");
			Reject(p, "XTB: session expired, position " + p.PositionId + " was not closed");
			Broken(gen, "session expired on a close");
			return;
		}
		if (c.Ok && c.First != null)
		{
			PbMsg m = c.First;
			PbMsg ok = m.Msg(1);
			if (ok != null)
			{
				PbMsg r = ok.Msgs(1).FirstOrDefault(x => x.Long(1) == p.PositionId) ?? ok.Msgs(1).FirstOrDefault();
				if (r != null && r.Has(4))
				{
					WriteToLog("Close " + p.ClientId + ": XTB did not close position " + p.PositionId + timing);
					Reject(p, "XTB: position " + p.PositionId + " was not closed by the broker, it is STILL OPEN");
					return;
				}
				p.Placed = true;
				if (r != null && r.Has(3))
				{
					WriteToLog("Close " + p.ClientId + ": position " + p.PositionId + " not found at XTB" + timing + ", checking the position list");
				}
				else
				{
					WriteToLog("Close " + p.ClientId + " accepted by XTB" + timing + ", waiting for the position to close");
				}
				CheckCloseNow(p);
				return;
			}
			PbMsg err = m.Msg(2);
			if (err != null)
			{
				// ALL_POSITIONS_NOT_FOUND: already closed (by the broker, or a close that went through).
				p.Placed = true;
				WriteToLog("Close " + p.ClientId + ": position " + p.PositionId + " not found at XTB" + timing + ", checking the position list");
				CheckCloseNow(p);
				return;
			}
		}
		if (c.Http == 400 || c.Grpc == 3 || c.Grpc == 9 || c.Grpc == 11 || c.Grpc == 12)
		{
			WriteToLog("Close " + p.ClientId + " refused: " + CallText(c) + timing);
			Reject(p, "XTB: close refused (" + CallText(c) + "), position " + p.PositionId + " is STILL OPEN");
			return;
		}
		p.Placed = true;
		p.Unknown = true;
		WriteToLog("Close " + p.ClientId + " outcome unknown (" + CallText(c) + ")" + timing + ", checking the position");
		CheckCloseNow(p);
	}

	// The CLOSE event can arrive before the reply: a position already gone is booked by the monitor.
	private void CheckCloseNow(XPending p)
	{
		lock (positionsLock)
		{
			if (positionsLoaded && !positions.ContainsKey(p.PositionId) && p.GoneMs == 0L)
			{
				p.GoneMs = NowMs();
			}
		}
	}

	// Market orders rest nowhere: only an order whose request has not gone out yet can still be cancelled.
	public bool CancelOrder(FXOrder Order)
	{
		XPending p;
		lock (pending)
		{
			p = pending.FirstOrDefault(x => !x.Close && !x.Done && !x.Posting && !x.Placed && x.ClientId == Order.ClientOrderId);
			if (p == null)
			{
				return false;
			}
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

	private void RejectLocally(XPending p, string why)
	{
		WriteToLog((p.Close ? "Close " : "Order ") + p.ClientId + " " + why);
		Task.Run(delegate
		{
			Reject(p, why);
		});
	}

	private void Reject(XPending p, string why, ordStatus st = ordStatus.REJECTED)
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
		RejectEvent(p, why, st);
	}

	private void RejectEvent(XPending p, string why, ordStatus st)
	{
		try
		{
			// Never report before SendOrder/CloseOrder has returned to the strategy.
			long wait = 50L - (NowMs() - p.SentMs);
			if (wait > 0L)
			{
				Thread.Sleep((int)wait);
			}
			string pid = p.Close ? p.PositionId.ToString(CultureInfo.InvariantCulture) : string.Empty;
			FXOrder f = new FXOrder();
			f.ClientOrderId = p.ClientId;
			f.ExchangeOrderId = pid;
			f.PositionId = pid;
			f.Symbol = p.Order.Symbol;
			f.Side = p.Order.Side;
			f.Volume = p.Order.Volume;
			f.FilledQty = 0.0;
			f.Status = st;
			f.Comment = why ?? "rejected";
			f.CreationDate = DateTime.Now;
			Raise(f);
		}
		catch (Exception ex)
		{
			WriteToLog("order event error: " + ex.Message);
		}
	}

	// A connection loss or disconnect: orders whose request has not gone out yet are rejected. Orders already on the
	// wire stay and are resolved from the position list after the reconnect.
	private void FailUnsent(string why)
	{
		List<XPending> list;
		lock (pending)
		{
			list = pending.Where(x => !x.Done && !x.Posting && !x.Placed).ToList();
			foreach (XPending x in list)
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
			foreach (XPending x in list)
			{
				RejectEvent(x, "XTB: " + why, ordStatus.REJECTED);
			}
		});
	}

	private void Filled(XPending p, long positionId, double price, double qty, string via, double profit, bool hasProfitField)
	{
		// Lock order everywhere: positionsLock, then pending.
		XPos snap = null;
		if (!p.Close)
		{
			lock (positionsLock)
			{
				positions.TryGetValue(positionId, out snap);
			}
		}
		lock (pending)
		{
			if (p.Done)
			{
				return;
			}
			p.Done = true;
			pending.Remove(p);
			if (p.Close)
			{
				closeBooked.Add(positionId);
				daasPositions.Remove(positionId);
				claimed.Remove(positionId);
			}
			else
			{
				claimed.Add(positionId);
				daasPositions[positionId] = snap ?? new XPos
				{
					Id = positionId,
					InstId = p.Inst.Id,
					Buy = p.Buy,
					Lots = qty,
					OpenPrice = price
				};
			}
		}
		string pid = positionId.ToString(CultureInfo.InvariantCulture);
		FXOrder f = new FXOrder();
		f.ClientOrderId = p.ClientId;
		f.ExchangeOrderId = pid;
		f.PositionId = pid;
		f.Symbol = p.Order.Symbol;
		f.Side = p.Buy ? ordSide.BUY : ordSide.SELL;
		double lots = (qty > 0.0) ? qty : p.Qty;
		f.Volume = lots;
		f.FilledQty = lots;
		f.FillPrice = price;
		f.Status = ordStatus.FILLED;
		f.Comment = p.Order.Comment;
		f.RealStopLoss = p.Order.RealStopLoss;
		f.RealTakeProfit = p.Order.RealTakeProfit;
		f.CreationDate = DateTime.Now;
		if (p.Close && hasProfitField && !double.IsNaN(profit))
		{
			// XTB's own net P/L of the position (last valuation before the close, account currency).
			f.Profit = Math.Round(profit, 2);
			lock (brokerProfitById)
			{
				brokerProfitById[p.ClientId] = f.Profit;
			}
		}
		bool byBroker = p.ClientId.StartsWith("XTX", StringComparison.Ordinal);
		WriteToLog((p.Close ? (byBroker ? "Closed by broker " : "Closed ") : "Filled ") + p.ClientId + " " + (p.Buy ? "buy" : "sell") + " " + Num(lots) + " " + f.Symbol + " @ " + Num(price) + " position " + pid + (p.Close && !double.IsNaN(profit) ? (" P/L " + Num(Math.Round(profit, 2)) + " " + AccountCurrency) : string.Empty) + " (" + (NowMs() - p.SentMs) + " ms, " + via + ")");
		Raise(f);
	}

	// A position DAAS opened was closed at the broker (web platform, broker SL/TP, stop-out): reported as the close fill a
	// DAAS close produces, with a fresh client id.
	private void BrokerClose(long id, double price, double profit, string via)
	{
		XPos pos;
		lock (pending)
		{
			if (closeBooked.Contains(id) || !daasPositions.TryGetValue(id, out pos) || pending.Any(x => x.Close && !x.Done && x.PositionId == id))
			{
				return;
			}
		}
		instById.TryGetValue(pos.InstId, out XInst inst);
		string daasSymbol = symbolMap.FirstOrDefault(kv => kv.Value == inst).Key ?? inst?.Ticker ?? pos.InstId.ToString(CultureInfo.InvariantCulture);
		XPending p = new XPending
		{
			Close = true,
			ClientId = NextClientId("XTX"),
			Order = new FXOrder
			{
				Symbol = daasSymbol,
				Side = pos.Buy ? ordSide.BUY : ordSide.SELL,
				Volume = pos.Lots
			},
			Inst = inst,
			Qty = pos.Lots,
			PositionId = id,
			Buy = !pos.Buy,
			SentMs = NowMs()
		};
		WriteToLog("position " + id + " " + daasSymbol + " was closed outside DAAS (" + via + ")");
		Filled(p, id, price, p.Qty, via, profit, true);
	}

	// One order event at a time, whichever thread produced it.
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
				WriteToLog("order handler error: " + ex.Message);
			}
		}
	}

	// ---------------------------------------------------------------- monitor

	private void MonitorLoop(int gen)
	{
		DateTime lastPosReopen = DateTime.MinValue;
		while (gen == generation)
		{
			Thread.Sleep(100);
			try
			{
				long now = NowMs();
				DateTime utc = DateTime.UtcNow;
				if (now - Interlocked.Read(ref tokenAtMs) > TokenRefreshMs)
				{
					RefreshToken(gen);
					if (gen != generation)
					{
						return;
					}
				}
				if (positionsEnded && (utc - lastPosReopen).TotalMilliseconds > 2000.0)
				{
					lastPosReopen = utc;
					WriteToLog("positions: reopening the stream");
					OpenPositions(gen);
				}
				List<XPending> open;
				lock (pending)
				{
					open = pending.Where(x => !x.Done && x.Placed).ToList();
				}
				foreach (XPending p in open)
				{
					long age = now - Math.Max(p.SentMs, p.GraceFromMs);
					if (p.Close)
					{
						CheckClose(p, age, now);
					}
					else if (age > OpenGiveUpMs)
					{
						WriteToLog("Order " + p.ClientId + ": no position for it after " + (OpenGiveUpMs / 1000L) + " s");
						Reject(p, "XTB: no result after " + (OpenGiveUpMs / 1000L) + " s, CHECK THE POSITION AT THE BROKER (the order was not sent again)");
					}
					else if (age > OpenWarnMs && !p.LongWarned)
					{
						p.LongWarned = true;
						WriteToLog("Order " + p.ClientId + ": still no position after " + (OpenWarnMs / 1000L) + " s, reopening the position stream");
						if ((utc - lastPosReopen).TotalMilliseconds > 2000.0)
						{
							lastPosReopen = utc;
							OpenPositions(gen);
						}
					}
				}
				ReportVanished(now);
				foreach (XInst inst in symbolMap.Values.Distinct())
				{
					bool silent = inst.StreamEnded || ((utc - inst.StreamOpenedUtc).TotalMilliseconds > QuoteSilenceMs && (utc - inst.QuoteUtc).TotalMilliseconds > QuoteSilenceMs);
					if (silent && (utc - inst.StreamOpenedUtc).TotalMilliseconds > 2000.0)
					{
						WriteToLog(inst.Ticker + " prices: " + (inst.StreamEnded ? "stream ended" : ("nothing for " + (QuoteSilenceMs / 1000L) + " s")) + ", reopening");
						OpenQuotes(inst, gen);
					}
				}
			}
			catch (Exception ex)
			{
				if (gen != generation)
				{
					return;
				}
				WriteToLog("monitor: " + ex.Message);
				Thread.Sleep(500);
			}
		}
	}

	private void CheckClose(XPending p, long age, long now)
	{
		bool gone;
		lock (positionsLock)
		{
			gone = positionsLoaded && !positions.ContainsKey(p.PositionId);
		}
		if (gone)
		{
			if (p.GoneMs == 0L)
			{
				p.GoneMs = now;
			}
			// Gone without a CLOSE event (stream reopened meanwhile): booked at the last price.
			if (now - p.GoneMs > VanishMs)
			{
				PositionClosed(p.PositionId, "position list");
			}
			return;
		}
		p.GoneMs = 0L;
		if (age > CloseGiveUpMs)
		{
			WriteToLog("Close " + p.ClientId + ": not confirmed after " + (CloseGiveUpMs / 1000L) + " s and position " + p.PositionId + " is still open");
			Reject(p, "XTB: close not confirmed, position " + p.PositionId + " is STILL OPEN");
		}
	}

	// Positions DAAS opened that left the list without a CLOSE event (stream reopened, reconnect): closed at the broker.
	private void ReportVanished(long now)
	{
		List<long> gone = new List<long>();
		lock (positionsLock)
		{
			if (!positionsLoaded)
			{
				return;
			}
			lock (pending)
			{
				foreach (long id in daasPositions.Keys)
				{
					if (positions.ContainsKey(id) || closeBooked.Contains(id) || pending.Any(x => x.Close && !x.Done && x.PositionId == id))
					{
						vanishedAt.Remove(id);
						continue;
					}
					if (!vanishedAt.TryGetValue(id, out long at))
					{
						vanishedAt[id] = now;
					}
					else if (now - at > VanishMs)
					{
						gone.Add(id);
					}
				}
			}
		}
		foreach (long id in gone)
		{
			vanishedAt.Remove(id);
			PositionClosed(id, "position list");
		}
	}

	// ---------------------------------------------------------------- account views

	public double ContractSize(string daasSymbol)
	{
		return Resolve(daasSymbol)?.ContractSize ?? 0.0;
	}

	// XTB does not send the instrument's quoting currency on these calls: P/L comes from XTB itself.
	public string QuotingCurrency(string daasSymbol)
	{
		return string.Empty;
	}

	public bool LotRules(string daasSymbol, out double step, out double min, out double max)
	{
		XInst inst = Resolve(daasSymbol);
		step = inst?.Step ?? 0.0;
		min = inst?.Min ?? 0.0;
		max = inst?.Max ?? 0.0;
		return inst != null && (step > 0.0 || min > 0.0);
	}

	public bool HasBrokerProfit(FXOrder o)
	{
		if (o == null || string.IsNullOrEmpty(o.ClientOrderId))
		{
			return false;
		}
		lock (brokerProfitById)
		{
			return brokerProfitById.TryGetValue(o.ClientOrderId, out double v) && v == o.Profit;
		}
	}

	// Market state for the strategies' logs: null when tradable.
	public string TradingBlocked(string daasSymbol)
	{
		return Resolve(daasSymbol)?.Blocked;
	}

	public double FloatingPnl
	{
		get
		{
			lock (positionsLock)
			{
				return Math.Round(positions.Values.Where(p => p.HasProfit).Sum(p => p.Profit), 2);
			}
		}
	}

	public List<TradeLockerConnector.TlPositionView> PositionsSnapshot()
	{
		List<XPos> list;
		lock (positionsLock)
		{
			list = positions.Values.ToList();
		}
		List<TradeLockerConnector.TlPositionView> views = new List<TradeLockerConnector.TlPositionView>();
		foreach (XPos p in list)
		{
			instById.TryGetValue(p.InstId, out XInst inst);
			string daasSymbol = symbolMap.FirstOrDefault(kv => kv.Value == inst).Key;
			views.Add(new TradeLockerConnector.TlPositionView
			{
				Id = p.Id.ToString(CultureInfo.InvariantCulture),
				Symbol = daasSymbol ?? inst?.Ticker ?? p.InstId.ToString(CultureInfo.InvariantCulture),
				Side = p.Buy ? "BUY" : "SELL",
				Lots = p.Lots,
				OpenPrice = p.OpenPrice,
				Price = p.Market,
				Profit = p.HasProfit ? Math.Round(p.Profit, 2) : 0.0,
				OpenTimeLocal = (p.OpenMs > 1000L) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(p.OpenMs).ToLocalTime() : DateTime.MinValue,
				StrategyId = string.Empty
			});
		}
		return views;
	}

	// Balance and equity are not decoded from XTB yet.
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

	// Prices are streamed for every session symbol from the connect.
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

	// Login and symbol check for the session window's Test button (does not stream anything).
	public string Probe()
	{
		StringBuilder sb = new StringBuilder();
		Login();
		sb.AppendLine("Login OK.");
		NewToken(withTgt: tgt.Length > 0);
		sb.AppendLine("Account " + AccountNumber + " on " + Server + " OK.");
		MapSymbols();
		foreach (GClass47 s in SymbolsList.ToArray())
		{
			XInst i = Resolve(s.Name);
			sb.AppendLine(s.Name + ": " + (i == null ? "NOT FOUND on XTB" : (i.Ticker + " (id " + i.Id + ", lots " + Num(i.Min) + " to " + Num(i.Max) + " step " + Num(i.Step) + ")")));
		}
		if (AccountCurrency.Length > 0)
		{
			sb.AppendLine("Account currency: " + AccountCurrency);
		}
		return sb.ToString();
	}

	// ---------------------------------------------------------------- registry

	public void SaveToRegistry(string AppKey)
	{
		try
		{
			RegistryKey currentUser = Registry.CurrentUser;
			RegistryKey key = currentUser.CreateSubKey(AppKey);
			key.SetValue("XTBUsername", Username ?? string.Empty);
			string secret = TradeLockerConnector.Protect(Password);
			if (secret == null)
			{
				WriteToLog("save failed: the password could not be encrypted for this Windows user (DPAPI); it was NOT saved, the previous saved value is kept");
			}
			else
			{
				key.SetValue("XTBPassword", secret);
			}
			key.SetValue("XTBAccount", AccountNumber ?? string.Empty);
			key.SetValue("XTBServer", Server ?? string.Empty);
			key.SetValue("XTBFingerprint", Fingerprint ?? string.Empty);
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
			Username = key.GetValue("XTBUsername", string.Empty).ToString();
			string stored = key.GetValue("XTBPassword", string.Empty).ToString();
			Password = TradeLockerConnector.Unprotect(stored);
			if (Password.Length == 0 && stored.StartsWith("dpapi:", StringComparison.Ordinal))
			{
				WriteToLog("load: the saved password could not be decrypted (saved by another Windows user?); enter it again");
			}
			AccountNumber = key.GetValue("XTBAccount", string.Empty).ToString();
			Server = key.GetValue("XTBServer", "XS-demo1").ToString();
			Fingerprint = key.GetValue("XTBFingerprint", string.Empty).ToString();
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
