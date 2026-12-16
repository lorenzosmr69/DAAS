using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FXCommonObjects;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// DXtrade (Devexperts) connector: talks to the broker's DXtrade web platform the way its web page does (no public API
// key needed). Protocol as used by the friend's EasyFIX bridge (dxdirect.py / dxapi.py / dxlive.py):
//   login      POST /api/auth/login {username, domain, password} -> session cookies; GET / -> <meta name="csrf">
//   requests   x-csrf-token + x-requested-with: XMLHttpRequest + the session cookies
//   websocket  /client/connector (Atmosphere, messages "length|json"): ACCOUNTS (account id, currency),
//              INSTRUMENTS / TRADE_STATUSES (symbol <-> instrument id, lot size), QUOTE (bid/ask batches every
//              ~750 ms), chartFeedSubtopic (chart channel, one bid or ask price every ~300 ms), POSITIONS, ORDERS
//   prices     PUT /api/marketdata {symbolsToAdd}; fast quotes PUT /api/charts (1-minute bid and ask charts)
//   open       POST /api/orders/single (market, signed quantity in lots, requestId) -> empty reply
//   close      POST /api/positions/close (positionCode, quantity of the opposite sign) -> empty reply
//   outcome    ORDERS on the websocket: status COMPLETED/FILLED or REJECTED/..., requestId, averagePrice,
//              legs[].positionCode (OPENING / CLOSING)
// Fills are reported like the other connectors: ExchangeOrderId = PositionId = DXtrade positionCode.
// An order is never sent twice. When its outcome does not arrive it is looked for on the websocket (reconnected
// once to get the order and position lists again, and matched by symbol, side and quantity when the result has no
// requestId); after OpenGiveUpMs it is reported as rejected with "check at the broker".
// Not supported (yet): partial close, broker-side SL/TP, balance/equity, lot rules (DXtrade does not send them:
// quantities are rounded to 0.01 lots). Only market orders go out (LIMIT orders are guarded by their price).
// Every callback into DAAS is wrapped: an exception on a connector thread must never take the process down.
// Not sealed: PepperstoneConnector (Pepperstone platform = white-label DXtrade) only changes how the session is obtained.
public partial class DXtradeConnector : GInterface0
{
	private sealed class DxInstrument
	{
		public string Symbol;
		// Instrument id as DXtrade sends it (number or string); IdText for lookups.
		public JToken Id;
		public string IdText;
		public int Digits = -1;
		public double LotSize;
		public double Multiplier = 1.0;
		public string Currency = string.Empty;
		public string Type = string.Empty;
	}

	private sealed class DxPosition
	{
		public string Code;
		public string Symbol;
		public JToken InstrumentId;
		// Signed: > 0 long, < 0 short (lots).
		public double Qty;
		public double Price;
		public long TimeMs;
	}

	private sealed class DxPending
	{
		public bool Close;
		public string ClientId;
		public FXOrder Order;
		public DxInstrument Inst;
		public double Qty;
		public string Side;
		public string RequestId = string.Empty;
		public string PositionCode = string.Empty;
		public long SentMs;
		public string AccountId = string.Empty;
		// The request is on the wire (or was): the order may exist at the broker, so it is never rejected without proof.
		public bool Posting;
		// Accepted by DXtrade (2xx) or outcome unknown (timeout, network error, 5xx): the websocket must tell.
		public bool Placed;
		public bool Unknown;
		public bool Done;
		public bool Cancelled;
		// Positions that existed before the open was sent: a position matched by shape must be a new one.
		public HashSet<string> PositionsBefore = new HashSet<string>(StringComparer.Ordinal);
		public double RefPrice;
		// Observation of an unconfirmed order only counts while connected: set again after every reconnect.
		public long GraceFromMs;
		public bool LongWarned;
		public long PositionGoneMs;
	}

	private sealed class Book
	{
		// Chart (fast) channel, one side per chart.
		public double Bid;
		public double Ask;
		public DateTime BidUtc;
		public DateTime AskUtc;
		// Quote (normal) channel.
		public double QBid;
		public double QAsk;
		public DateTime QUtc;
		public bool FallbackLogged;
	}

	private sealed class DxHttpException : Exception
	{
		public readonly int Code;

		// The request never reached DXtrade (not connected, connection could not be opened): not executed.
		public bool NotSent;

		public DxHttpException(int code, string message)
			: base(message)
		{
			Code = code;
		}
	}

	private sealed class DxReply
	{
		public int Code;
		public string Text;
		public long Ms;
	}

	// ---------------------------------------------------------------- settings (saved)

	// Address of the broker's DXtrade web platform, e.g. https://dx.broker.com (only scheme and host are used).
	public string PlatformUrl = string.Empty;

	public string Domain = "default";

	public string Username = string.Empty;

	public string Password = string.Empty;

	// Chart channel prices (~300 ms) instead of the quote channel batches (~750 ms); the quote channel stays the check.
	public bool FastQuotes = true;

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

	private const string AtmosphereQuery = "X-Atmosphere-tracking-id=0&X-Atmosphere-Framework=2.3.2-javascript&X-Atmosphere-Transport=websocket&X-Atmosphere-TrackMessageSize=true&Content-Type=text/x-gwt-rpc;%20charset=UTF-8&X-atmo-protocol=true&sessionState=dx-new&guest-mode=false";

	private const string BrowserUa = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0 Safari/537.36";

	// User agent sent with every request; a session taken over from a browser (Pepperstone) uses that browser's own.
	private string userAgent = BrowserUa;

	// Set by PepperstoneConnector: the session (cookies, csrf) comes from a browser login instead of /api/auth/login.
	internal PepperstoneLogin Sso;

	// Pepperstone: the websocket address the platform page itself used, and the text frames it sent right after opening
	// it (replayed in the same order on every socket DAAS opens). Empty = the standard /client/connector address.
	private string wsUrlOverride = string.Empty;

	private List<string> wsHello = new List<string>();

	private static readonly Regex CsrfA = new Regex("name=\"csrf\"\\s+content=\"([^\"]+)\"", RegexOptions.Compiled);

	private static readonly Regex CsrfB = new Regex("content=\"([^\"]+)\"\\s+name=\"csrf\"", RegexOptions.Compiled);

	private static readonly Regex ChartTopic = new Regex("symbol=([^|]+)\\|.*priceType=(bid|ask)$", RegexOptions.Compiled);

	private static readonly HashSet<string> FilledStates = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "COMPLETED", "FILLED" };

	private static readonly HashSet<string> RefusedStates = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "REJECTED", "CANCELED", "CANCELLED", "EXPIRED", "FAILED" };

	// An open whose outcome never arrives is given up on after this long (observed while connected).
	private const long OpenGiveUpMs = 90000L;

	private const long OpenWarnMs = 60000L;

	// After this long without an order message the websocket is reconnected once, so DXtrade sends its lists again.
	private const long OutcomeReloadMs = 3000L;

	private const long CloseGiveUpMs = 20000L;

	private readonly object connectLock = new object();

	private readonly object reconnectLock = new object();

	private readonly object raiseLock = new object();

	private readonly object positionsLock = new object();

	private readonly object wsLock = new object();

	private readonly List<DxPending> pending = new List<DxPending>();

	// Positions DAAS opened in this run (code -> last known state): only their broker-side closes are reported.
	private readonly Dictionary<string, DxPosition> daasPositions = new Dictionary<string, DxPosition>(StringComparer.Ordinal);

	// Positions whose close was already reported (by our close or as a broker-side close).
	private readonly HashSet<string> closeBooked = new HashSet<string>(StringComparer.Ordinal);

	// Positions linked to an open of ours (by requestId or by shape): a shape match must not take one twice.
	private readonly HashSet<string> claimed = new HashSet<string>(StringComparer.Ordinal);

	private readonly ConcurrentDictionary<string, DxInstrument> instrumentsBySymbol = new ConcurrentDictionary<string, DxInstrument>(StringComparer.OrdinalIgnoreCase);

	private readonly ConcurrentDictionary<string, DxInstrument> instrumentsById = new ConcurrentDictionary<string, DxInstrument>(StringComparer.Ordinal);

	// DAAS symbol name -> instrument (copy-on-write).
	private volatile Dictionary<string, DxInstrument> symbolMap = new Dictionary<string, DxInstrument>(StringComparer.Ordinal);

	private readonly ConcurrentDictionary<string, Book> books = new ConcurrentDictionary<string, Book>(StringComparer.OrdinalIgnoreCase);

	// DXtrade symbol -> when its prices were last asked for on the current websocket.
	private readonly ConcurrentDictionary<string, DateTime> askedAt = new ConcurrentDictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, DxPosition> positions = new Dictionary<string, DxPosition>(StringComparer.Ordinal);

	// The next POSITIONS message is the full list (right after the websocket opened), not an update.
	private bool freshPositions;

	private HttpClient http;

	private CookieContainer cookies = new CookieContainer();

	private string csrf;

	private RawWebSocket ws;

	private readonly StringBuilder atmBuffer = new StringBuilder();

	private DateTime wsLastRxUtc = DateTime.UtcNow;

	// Last frame actually received (wsLastRxUtc is also set when a socket opens, to restart the silence timer).
	private DateTime wsLastDataUtc = DateTime.MinValue;

	private DateTime lastOrderMsgUtc = DateTime.MinValue;

	private long lastApiMs;

	private readonly ManualResetEvent accountReady = new ManualResetEvent(false);

	private DateTime instrumentsAtUtc = DateTime.MinValue;

	private string accountId = string.Empty;

	private int generation;

	private bool userDisconnected = true;

	private Timer reconnectTimer;

	private int reconnectFailures;

	private long connectedAtMs;

	private volatile bool authFailed;

	private int clientSeq = (Environment.TickCount & 0xFFFFF) * 10;

	private int requestSeq;

	private int chartSeq;

	public string AccountCurrency { get; private set; } = string.Empty;

	public string AccountName => accountId;

	public bool IsConnected => status == ConnectionStatus.CONNECTED;

	public string BaseUrl
	{
		get
		{
			Match m = Regex.Match((PlatformUrl ?? string.Empty).Trim(), "^(https?://[^/?#]+)", RegexOptions.IgnoreCase);
			return m.Success ? m.Groups[1].Value : string.Empty;
		}
	}

	public string QuoteSourceText
	{
		get
		{
			if (status != ConnectionStatus.CONNECTED)
			{
				return "down";
			}
			return FastQuotes ? "chart channel (~300 ms), quote channel as check" : "quote channel (~750 ms batches)";
		}
	}

	public DXtradeConnector()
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

	private void SetStatus(ConnectionStatus s)
	{
		status = s;
		try
		{
			OnConnectionStatusChanged?.Invoke(this, s);
		}
		catch (Exception ex)
		{
			WriteToLog("status handler error: " + Detail(ex));
		}
	}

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
		return double.TryParse(t.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : 0.0;
	}

	private static string S(JToken t)
	{
		return (t == null || t.Type == JTokenType.Null) ? string.Empty : t.ToString();
	}

	private static long NowMs()
	{
		return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
	}

	private static string Trim(string s)
	{
		s = (s ?? string.Empty).Replace("\r", " ").Replace("\n", " ");
		return s.Length > 300 ? (s.Substring(0, 300) + "...") : s;
	}

	private static string Detail(Exception ex)
	{
		return System.Environment.GetEnvironmentVariable("DAAS_CONNECTOR_DEBUG") == "1" ? ex.ToString() : ex.Message;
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

	// ---------------------------------------------------------------- HTTP

	private HttpClient NewHttp(CookieContainer jar)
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
			CookieContainer = jar,
			UseCookies = true,
			AllowAutoRedirect = true,
			AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
		};
		HttpClient c = new HttpClient(handler)
		{
			Timeout = TimeSpan.FromSeconds(20.0)
		};
		c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", userAgent);
		c.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "*/*");
		return c;
	}

	// One request with the session's headers. Throws DxHttpException on network errors (NotSent when the connection
	// could not be opened); any HTTP status is returned to the caller.
	private DxReply Api(HttpClient c, HttpMethod method, string path, JToken body)
	{
		if (c == null)
		{
			throw new DxHttpException(0, "not connected")
			{
				NotSent = true
			};
		}
		using (HttpRequestMessage req = new HttpRequestMessage(method, BaseUrl + path))
		{
			req.Headers.TryAddWithoutValidation("Origin", BaseUrl);
			req.Headers.TryAddWithoutValidation("Referer", BaseUrl + "/");
			req.Headers.TryAddWithoutValidation("x-requested-with", "XMLHttpRequest");
			if (!string.IsNullOrEmpty(csrf))
			{
				req.Headers.TryAddWithoutValidation("x-csrf-token", csrf);
			}
			if (body != null)
			{
				req.Content = new StringContent(body.ToString(Formatting.None), Encoding.UTF8, "application/json");
				req.Content.Headers.ContentType.CharSet = "UTF-8";
			}
			long t0 = NowMs();
			HttpResponseMessage resp;
			try
			{
				resp = c.SendAsync(req).GetAwaiter().GetResult();
			}
			catch (TaskCanceledException)
			{
				throw new DxHttpException(0, "timeout: " + method.Method + " " + path);
			}
			catch (HttpRequestException ex)
			{
				DxHttpException de = new DxHttpException(0, "network: " + (ex.InnerException?.Message ?? ex.Message));
				if (ex.InnerException is WebException we && (we.Status == WebExceptionStatus.ConnectFailure || we.Status == WebExceptionStatus.NameResolutionFailure || we.Status == WebExceptionStatus.ProxyNameResolutionFailure))
				{
					de.NotSent = true;
				}
				throw de;
			}
			catch (Exception ex) when (!(ex is DxHttpException))
			{
				throw new DxHttpException(0, "network: " + ex.Message);
			}
			using (resp)
			{
				string text;
				try
				{
					text = (resp.Content == null) ? string.Empty : resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				}
				catch (Exception ex)
				{
					throw new DxHttpException(0, "network: " + (ex.InnerException?.Message ?? ex.Message));
				}
				lastApiMs = NowMs();
				return new DxReply
				{
					Code = (int)resp.StatusCode,
					Text = text ?? string.Empty,
					Ms = NowMs() - t0
				};
			}
		}
	}

	private static string ErrorText(DxReply r)
	{
		try
		{
			if (JToken.Parse(r.Text) is JObject j)
			{
				string m = S(j["errorMessage"]);
				if (m.Length == 0)
				{
					m = S(j["message"]);
				}
				if (m.Length == 0)
				{
					m = S(j["error"]);
				}
				if (m.Length == 0)
				{
					m = S(j["statusDescription"]);
				}
				if (m.Length > 0)
				{
					return m;
				}
			}
		}
		catch (JsonException)
		{
		}
		return Trim(r.Text);
	}

	// ---------------------------------------------------------------- login and websocket

	// Logs in with a fresh cookie jar and reads the csrf token of the web page. Throws DxHttpException; 401 = refused.
	private void Login()
	{
		if (Sso != null)
		{
			LoginSso();
			return;
		}
		if (BaseUrl.Length == 0)
		{
			throw new DxHttpException(400, "the platform address is missing or not valid (e.g. https://dx.broker.com)")
			{
				NotSent = true
			};
		}
		if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrEmpty(Password))
		{
			throw new DxHttpException(401, "username or password missing in the session settings")
			{
				NotSent = true
			};
		}
		CookieContainer jar = new CookieContainer();
		HttpClient c = NewHttp(jar);
		csrf = null;
		JObject body = new JObject
		{
			["username"] = Username.Trim(),
			["domain"] = string.IsNullOrWhiteSpace(Domain) ? "default" : Domain.Trim(),
			["password"] = Password
		};
		DxReply r = Api(c, HttpMethod.Post, "/api/auth/login", body);
		if (r.Code != 200 || jar.Count == 0)
		{
			string low = r.Text.ToLowerInvariant();
			c.Dispose();
			if (low.Contains("just a moment") || low.Contains("cf-ray"))
			{
				throw new DxHttpException(r.Code, "login blocked by the platform's bot protection (Cloudflare)");
			}
			if (r.Code == 401 || r.Code == 403 || (r.Code == 200 && jar.Count == 0))
			{
				throw new DxHttpException(401, "login refused (" + r.Code + "): wrong username, password or domain");
			}
			throw new DxHttpException(r.Code, "login failed (" + r.Code + "): " + ErrorText(r));
		}
		DxReply page = Api(c, HttpMethod.Get, "/", null);
		Match m = CsrfA.Match(page.Text);
		if (!m.Success)
		{
			m = CsrfB.Match(page.Text);
		}
		if (!m.Success)
		{
			c.Dispose();
			throw new DxHttpException(page.Code, "logged in, but the page has no csrf token (HTTP " + page.Code + ")");
		}
		csrf = m.Groups[1].Value;
		HttpClient old = http;
		cookies = jar;
		http = c;
		old?.Dispose();
	}

	// Pepperstone: the platform session is opened by the person in a Chrome window (Pepperstone's own login, Auth0,
	// then 'Launch' on the account); its cookies, csrf token and user agent are then used here exactly like a
	// /api/auth/login session. Checked with /api/auth/status; a stale session is taken again from Chrome once.
	private void LoginSso()
	{
		for (int attempt = 0; ; attempt++)
		{
			PepperstoneSession ps = Sso.GetSession(attempt > 0, WriteToLog);
			CookieContainer jar = new CookieContainer();
			foreach (PepperstoneCookie k in ps.Cookies)
			{
				try
				{
					jar.Add(new Cookie(k.Name, k.Value, string.IsNullOrEmpty(k.Path) ? "/" : k.Path, k.Domain));
				}
				catch (Exception ex)
				{
					WriteToLog("cookie " + k.Name + " skipped: " + ex.Message);
				}
			}
			PlatformUrl = ps.BaseUrl;
			if (!string.IsNullOrEmpty(ps.UserAgent))
			{
				userAgent = ps.UserAgent;
			}
			csrf = ps.Csrf;
			wsUrlOverride = ps.WsUrl ?? string.Empty;
			wsHello = ps.WsSent ?? new List<string>();
			WriteToLog("Pepperstone page websocket: " + (wsUrlOverride.Length > 0 ? LogUrl(wsUrlOverride) : "not seen") + "; " + ps.WsSeen);
			for (int i = 0; i < wsHello.Count; i++)
			{
				WriteToLog("Pepperstone page sent #" + (i + 1) + ": " + Trim(wsHello[i]));
			}
			HttpClient c = NewHttp(jar);
			DxReply r = Api(c, HttpMethod.Get, "/api/auth/status", null);
			if (r.Code == 200)
			{
				string user = string.Empty;
				try
				{
					user = S(JObject.Parse(r.Text)["userName"]);
				}
				catch (JsonException)
				{
				}
				if (user.Length > 0)
				{
					Username = user;
				}
				HttpClient old = http;
				cookies = jar;
				http = c;
				old?.Dispose();
				return;
			}
			c.Dispose();
			string low = (r.Text ?? string.Empty).ToLowerInvariant();
			if (r.Code == 202 || r.Code == 405 || low.Contains("awswaf") || low.Contains("captcha"))
			{
				throw new DxHttpException(403, "Pepperstone's firewall (AWS WAF) answered " + r.Code + " to DAAS while the browser session is valid: requests from outside the browser are refused");
			}
			if (attempt >= 1)
			{
				throw new DxHttpException(r.Code == 401 || r.Code == 403 ? 401 : r.Code, "the Pepperstone platform session was refused outside the browser (HTTP " + r.Code + "): " + ErrorText(r));
			}
			WriteToLog("Platform session refused (HTTP " + r.Code + "): taking it again from Chrome");
		}
	}

	// An address for the log: path and parameter names with their values, except long values (ids, tokens) shortened.
	private static string LogUrl(string url)
	{
		int q = url.IndexOf('?');
		if (q < 0)
		{
			return url;
		}
		IEnumerable<string> parts = url.Substring(q + 1).Split('&').Select(delegate(string kv)
		{
			int e = kv.IndexOf('=');
			if (e < 0)
			{
				return kv;
			}
			string v = kv.Substring(e + 1);
			return kv.Substring(0, e) + "=" + (v.Length > 24 ? (v.Substring(0, 4) + "...(" + v.Length + ")") : v);
		});
		return url.Substring(0, q) + "?" + string.Join("&", parts);
	}

	private string WsUrl()
	{
		if (wsUrlOverride.Length > 0)
		{
			return wsUrlOverride;
		}
		string b = BaseUrl;
		string url = (b.StartsWith("https", StringComparison.OrdinalIgnoreCase) ? "wss://" : "ws://") + b.Substring(b.IndexOf("://", StringComparison.Ordinal) + 3) + "/client/connector?" + AtmosphereQuery;
		// Pepperstone's platform closes the socket at once (code 1000) unless the csrf token is in the address, as its
		// page sends it: used when the page's own address was not captured.
		if (Sso != null && !string.IsNullOrEmpty(csrf))
		{
			url += "&X-CSRF-Token=" + Uri.EscapeDataString(csrf);
		}
		return url;
	}

	private void OpenWs()
	{
		Dictionary<string, string> headers = new Dictionary<string, string>
		{
			["Origin"] = BaseUrl,
			["Cookie"] = cookies.GetCookieHeader(new Uri(BaseUrl))
		};
		RawWebSocket s = RawWebSocket.Connect(WsUrl(), headers, 15000, userAgent);
		foreach (string hello in wsHello)
		{
			s.Send(Encoding.UTF8.GetBytes(hello), RawWebSocket.OpText);
		}
		lock (wsLock)
		{
			try
			{
				ws?.Close();
			}
			catch
			{
			}
			ws = s;
			lock (atmBuffer)
			{
				atmBuffer.Clear();
			}
			lock (positionsLock)
			{
				freshPositions = true;
			}
			wsLastRxUtc = DateTime.UtcNow;
		}
		askedAt.Clear();
	}

	private void CloseWs()
	{
		lock (wsLock)
		{
			try
			{
				ws?.Close();
			}
			catch
			{
			}
			ws = null;
		}
	}

	// Closes the websocket on purpose: the reader opens it again and DXtrade sends its lists again.
	private void ReloadWs(string why)
	{
		WriteToLog("Reconnecting the websocket: " + why);
		lock (wsLock)
		{
			try
			{
				ws?.Close();
			}
			catch
			{
			}
		}
	}

	private void WsLoop(int gen)
	{
		int failures = 0;
		// Sockets that open but are closed again within seconds (maintenance, duplicate session): back off
		// like failed opens, up to 30 s, instead of reconnecting every 200 ms.
		int quickCloses = 0;
		DateTime openedUtc = DateTime.UtcNow;
		while (gen == generation)
		{
			RawWebSocket cur;
			lock (wsLock)
			{
				cur = ws;
			}
			string why = "closed";
			if (cur != null)
			{
				try
				{
					ReadWs(cur, gen);
				}
				catch (Exception ex)
				{
					why = ex.Message;
				}
			}
			if (gen != generation)
			{
				return;
			}
			quickCloses = ((DateTime.UtcNow - openedUtc).TotalSeconds < 10.0) ? Math.Min(quickCloses + 1, 6) : 0;
			try
			{
				int wait = (failures > 0) ? Math.Min(500 << failures, 8000) : ((quickCloses > 1) ? Math.Min(500 << quickCloses, 30000) : 200);
				Thread.Sleep(wait);
				if (gen != generation)
				{
					return;
				}
				OpenWs();
				openedUtc = DateTime.UtcNow;
				failures = 0;
				WriteToLog("Websocket reconnected (" + why + ")");
				if (status == ConnectionStatus.CONNECTED)
				{
					RequestPrices(gen, symbolMap.Values.Select(i => i.Symbol).Distinct(StringComparer.OrdinalIgnoreCase).ToList());
				}
			}
			catch (WebSocketRefusedException ex) when (ex.StatusLine.Contains(" 401") || ex.StatusLine.Contains(" 403"))
			{
				Broken(gen, "session expired (websocket " + ex.StatusLine + ")");
				return;
			}
			catch (Exception ex)
			{
				failures++;
				if (failures >= 4)
				{
					Broken(gen, "the websocket does not reopen: " + ex.Message);
					return;
				}
			}
		}
	}

	private void ReadWs(RawWebSocket s, int gen)
	{
		while (gen == generation)
		{
			int op;
			byte[] m = s.Receive(out op);
			wsLastRxUtc = DateTime.UtcNow;
			wsLastDataUtc = wsLastRxUtc;
			if (op == RawWebSocket.OpPing)
			{
				s.Send(m, RawWebSocket.OpPong);
				continue;
			}
			if (op == RawWebSocket.OpClose)
			{
				int code = (m.Length >= 2) ? ((m[0] << 8) | m[1]) : 0;
				throw new IOException("closed by the server (code " + code + ")");
			}
			if (op != RawWebSocket.OpText && op != RawWebSocket.OpBinary)
			{
				continue;
			}
			foreach (string msg in SplitAtmosphere(Encoding.UTF8.GetString(m)))
			{
				if (msg.Length == 0 || (msg[0] != '{' && msg[0] != '['))
				{
					continue;
				}
				JObject o;
				try
				{
					o = JToken.Parse(msg) as JObject;
				}
				catch (JsonException)
				{
					continue;
				}
				if (o == null)
				{
					continue;
				}
				try
				{
					Handle(o);
				}
				catch (Exception ex)
				{
					WriteToLog("message " + S(o["type"]) + " not understood: " + Detail(ex));
				}
			}
		}
	}

	// Atmosphere messages "length|content": several in one frame, or one split across frames. JSON content is cut by
	// its own brackets (the length is in characters of the original text and is only used for non-JSON content).
	internal List<string> SplitAtmosphere(string txt)
	{
		List<string> list = new List<string>();
		lock (atmBuffer)
		{
			atmBuffer.Append(txt);
			string buf = atmBuffer.ToString();
			int i = 0;
			int n = buf.Length;
			while (i < n)
			{
				int bar = i;
				while (bar < n && char.IsDigit(buf[bar]))
				{
					bar++;
				}
				if (bar == i || bar >= n || buf[bar] != '|')
				{
					if (bar >= n && bar > i)
					{
						break;
					}
					Match next = Regex.Match(buf.Substring(i + 1), "\\d+\\|");
					i = next.Success ? (i + 1 + next.Index) : n;
					continue;
				}
				int len;
				if (!int.TryParse(buf.Substring(i, bar - i), NumberStyles.None, CultureInfo.InvariantCulture, out len))
				{
					i = bar + 1;
					continue;
				}
				int start = bar + 1;
				if (start < n && (buf[start] == '{' || buf[start] == '['))
				{
					int end = JsonEnd(buf, start);
					if (end < 0)
					{
						break;
					}
					list.Add(buf.Substring(start, end - start));
					i = end;
					continue;
				}
				if (n - start < len)
				{
					break;
				}
				list.Add(buf.Substring(start, len));
				i = start + len;
			}
			atmBuffer.Clear();
			if (i < n)
			{
				string rest = buf.Substring(i);
				atmBuffer.Append((rest.Length > 2000000) ? rest.Substring(rest.Length - 2000000) : rest);
			}
		}
		return list;
	}

	// End index (exclusive) of the JSON value starting at s, or -1 when it is not complete yet.
	private static int JsonEnd(string b, int s)
	{
		int depth = 0;
		bool inString = false;
		for (int i = s; i < b.Length; i++)
		{
			char c = b[i];
			if (inString)
			{
				if (c == '\\')
				{
					i++;
				}
				else if (c == '"')
				{
					inString = false;
				}
				continue;
			}
			switch (c)
			{
			case '"':
				inString = true;
				break;
			case '{':
			case '[':
				depth++;
				break;
			case '}':
			case ']':
				depth--;
				if (depth == 0)
				{
					return i + 1;
				}
				break;
			}
		}
		return -1;
	}

	// ---------------------------------------------------------------- websocket messages

	private void Handle(JObject msg)
	{
		string type = S(msg["type"]);
		JToken body = msg["body"];
		switch (type)
		{
		case "QUOTE":
			if (body is JArray qa)
			{
				foreach (JToken q in qa)
				{
					OnQuoteChannel(q);
				}
			}
			break;
		case "chartFeedSubtopic":
			if (body is JObject cb)
			{
				OnChartChannel(cb);
			}
			break;
		case "ACCOUNTS":
		{
			JToken cur = body?["currentAccount"];
			if (cur != null && S(cur["id"]).Length > 0)
			{
				SetAccount(S(cur["id"]), S(cur["baseCurrencyISO"]));
			}
			break;
		}
		case "USER_LOGIN_INFO":
			if (accountId.Length == 0 && S(body?["accountId"]).Length > 0)
			{
				SetAccount(S(body["accountId"]), string.Empty);
			}
			break;
		case "INSTRUMENTS":
		case "TRADE_STATUSES":
			if (body is JArray ia)
			{
				foreach (JToken r in ia)
				{
					NoteInstrument(r["instrumentId"] ?? r["id"], S(r["symbol"]), r);
				}
				instrumentsAtUtc = DateTime.UtcNow;
			}
			break;
		case "POSITIONS":
			if (body is JArray pa)
			{
				OnPositions(pa);
			}
			break;
		case "ORDERS":
			if (body is JArray oa)
			{
				lastOrderMsgUtc = DateTime.UtcNow;
				OnOrders(oa);
			}
			break;
		}
	}

	private void SetAccount(string id, string currency)
	{
		if (accountId.Length > 0 && accountId != id)
		{
			ForgetAccount("the account changed (" + accountId + " -> " + id + ")");
		}
		bool first = !accountReady.WaitOne(0) || accountId != id;
		accountId = id;
		if (currency.Length > 0)
		{
			AccountCurrency = currency.ToUpperInvariant();
		}
		if (first)
		{
			WriteToLog("Account " + id + (AccountCurrency.Length > 0 ? (" " + AccountCurrency) : string.Empty));
		}
		accountReady.Set();
	}

	private void NoteInstrument(JToken id, string symbol, JToken row)
	{
		if (id == null || id.Type == JTokenType.Null || symbol.Length == 0)
		{
			return;
		}
		DxInstrument inst = instrumentsBySymbol.GetOrAdd(symbol, _ => new DxInstrument
		{
			Symbol = symbol
		});
		inst.Id = id;
		inst.IdText = id.ToString();
		instrumentsById[inst.IdText] = inst;
		if (row == null)
		{
			return;
		}
		if (row["precision"] != null && int.TryParse(S(row["precision"]), NumberStyles.Integer, CultureInfo.InvariantCulture, out int digits))
		{
			inst.Digits = digits;
		}
		if (D(row["lotSize"]) > 0.0)
		{
			inst.LotSize = D(row["lotSize"]);
		}
		if (D(row["multiplier"]) > 0.0)
		{
			inst.Multiplier = D(row["multiplier"]);
		}
		if (S(row["currency"]).Length > 0)
		{
			inst.Currency = S(row["currency"]).ToUpperInvariant();
		}
		if (S(row["type"]).Length > 0)
		{
			inst.Type = S(row["type"]);
		}
	}

	private void OnQuoteChannel(JToken q)
	{
		if (q["stale"] != null && q["stale"].Type == JTokenType.Boolean && (bool)q["stale"])
		{
			return;
		}
		string sym = S(q["symbol"]);
		double bid = D(q["bid"]);
		double ask = D(q["ask"]);
		if (sym.Length == 0 || bid <= 0.0 || ask <= 0.0)
		{
			return;
		}
		Book bk = books.GetOrAdd(sym, _ => new Book());
		bk.QBid = bid;
		bk.QAsk = ask;
		bk.QUtc = DateTime.UtcNow;
		if (!FastQuotes || bk.Bid <= 0.0 || bk.Ask <= 0.0)
		{
			Publish(sym, bid, ask);
			return;
		}
		// With fast quotes only the chart channel is forwarded (no back and forth between the two channels).
		// The quote channel takes over while a chart side has been silent for 3 s although the price moved.
		DateTime now = DateTime.UtcNow;
		bool bidStuck = (now - bk.BidUtc).TotalSeconds > 3.0 && Math.Abs(bid - bk.Bid) > 1E-12;
		bool askStuck = (now - bk.AskUtc).TotalSeconds > 3.0 && Math.Abs(ask - bk.Ask) > 1E-12;
		if (bidStuck || askStuck)
		{
			if (!bk.FallbackLogged)
			{
				bk.FallbackLogged = true;
				WriteToLog("Fast quotes for " + sym + " stopped (" + (bidStuck ? "bid" : "ask") + " chart silent for 3 s while the price moved): using the quote channel until they resume");
			}
			Publish(sym, bid, ask);
		}
	}

	private void OnChartChannel(JObject cb)
	{
		if (!FastQuotes || S(cb["candleUpdateType"]) != "UPDATE" || !(cb["data"] is JArray data) || data.Count == 0)
		{
			return;
		}
		Match m = ChartTopic.Match(S(cb["subtopic"]));
		double px = D(data[data.Count - 1]["close"]);
		if (!m.Success || px <= 0.0)
		{
			return;
		}
		string sym = m.Groups[1].Value;
		Book bk = books.GetOrAdd(sym, _ => new Book());
		DateTime now = DateTime.UtcNow;
		if (m.Groups[2].Value == "bid")
		{
			bk.Bid = px;
			bk.BidUtc = now;
		}
		else
		{
			bk.Ask = px;
			bk.AskUtc = now;
		}
		if (bk.FallbackLogged && (now - bk.BidUtc).TotalSeconds < 1.0 && (now - bk.AskUtc).TotalSeconds < 1.0)
		{
			bk.FallbackLogged = false;
			WriteToLog("Fast quotes for " + sym + " resumed");
		}
		if (bk.Bid > 0.0 && bk.Ask > 0.0 && bk.Bid <= bk.Ask)
		{
			Publish(sym, bk.Bid, bk.Ask);
		}
	}

	// A DXtrade price goes to every DAAS symbol mapped to that instrument.
	private void Publish(string dxSymbol, double bid, double ask)
	{
		foreach (KeyValuePair<string, DxInstrument> kv in symbolMap)
		{
			if (!kv.Value.Symbol.Equals(dxSymbol, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			GClass47 sym = GetSymbolByName(kv.Key);
			if (sym != null)
			{
				ApplyQuote(sym, bid, ask);
			}
		}
	}

	private void ApplyQuote(GClass47 sym, double bid, double ask)
	{
		double oldBid = sym.double_4;
		double oldAsk = sym.double_5;
		sym.double_4 = bid;
		sym.double_5 = ask;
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

	private void OnPositions(JArray pa)
	{
		lock (positionsLock)
		{
			Dictionary<string, DxPosition> next = freshPositions ? new Dictionary<string, DxPosition>(StringComparer.Ordinal) : new Dictionary<string, DxPosition>(positions, StringComparer.Ordinal);
			freshPositions = false;
			foreach (JToken p in pa)
			{
				JToken key = p["positionKey"] ?? new JObject();
				string code = S(key["positionCode"]);
				if (code.Length == 0)
				{
					code = S(p["uid"]);
				}
				if (code.Length == 0)
				{
					continue;
				}
				double qty = D(p["quantity"]);
				bool removed = (p["removed"]?.Type == JTokenType.Boolean && (bool)p["removed"]) || (p["closed"]?.Type == JTokenType.Boolean && (bool)p["closed"]);
				if (qty == 0.0 || removed)
				{
					next.Remove(code);
					continue;
				}
				JToken iid = key["instrumentId"];
				string symbol = string.Empty;
				if (iid != null && instrumentsById.TryGetValue(iid.ToString(), out DxInstrument inst))
				{
					symbol = inst.Symbol;
				}
				if (symbol.Length == 0)
				{
					symbol = S(p["symbol"]);
				}
				next[code] = new DxPosition
				{
					Code = code,
					Symbol = symbol,
					InstrumentId = iid,
					Qty = qty,
					Price = D(p["costBasis"]),
					TimeMs = (long)D(p["time"])
				};
			}
			positions = next;
			lock (pending)
			{
				foreach (KeyValuePair<string, DxPosition> kv in next)
				{
					if (daasPositions.ContainsKey(kv.Key))
					{
						daasPositions[kv.Key] = kv.Value;
					}
				}
			}
		}
		ClaimByShape();
	}

	private void OnOrders(JArray oa)
	{
		foreach (JToken o in oa)
		{
			if (o["instruments"] is JObject ins)
			{
				foreach (JProperty pr in ins.Properties())
				{
					if (pr.Value is JObject io && io["id"] != null)
					{
						NoteInstrument(io["id"], pr.Name, null);
					}
				}
			}
			string state = S(o["status"]);
			bool ok = FilledStates.Contains(state);
			bool refused = RefusedStates.Contains(state);
			if (!ok && !refused)
			{
				continue;
			}
			string reason = S(o["statusDescription"]);
			if (reason.Length == 0)
			{
				reason = S(o["reason"]);
			}
			if (reason.Length == 0)
			{
				reason = state;
			}
			double avg = D(o["averagePrice"]);
			string rid = S(o["requestId"]);
			JArray legs = (o["legs"] as JArray) ?? new JArray();
			DxPending open = null;
			if (rid.Length > 0)
			{
				lock (pending)
				{
					open = pending.FirstOrDefault(x => !x.Close && !x.Done && x.RequestId == rid);
				}
			}
			if (open != null)
			{
				if (ok)
				{
					string code = legs.Where(l => S(l["positionEffect"]).Equals("OPENING", StringComparison.OrdinalIgnoreCase)).Select(l => S(l["positionCode"])).FirstOrDefault(c => c.Length > 0) ?? string.Empty;
					if (code.Length == 0)
					{
						// Filled, but which position? The position list (by shape) completes it.
						WriteToLog("Order " + open.ClientId + " filled without a position code, matching it in the position list");
						open.RefPrice = (avg > 0.0) ? avg : open.RefPrice;
						continue;
					}
					double filled = Math.Abs(D(o["filledQuantity"]));
					Filled(open, code, (avg > 0.0) ? avg : open.RefPrice, (filled > 0.0) ? filled : open.Qty, "push");
				}
				else
				{
					WriteToLog("Order " + open.ClientId + " refused by DXtrade: " + reason);
					Reject(open, "DXtrade: " + reason);
				}
				continue;
			}
			foreach (JToken l in legs)
			{
				if (!S(l["positionEffect"]).Equals("CLOSING", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string code = S(l["positionCode"]);
				if (code.Length == 0)
				{
					continue;
				}
				DxPending close;
				lock (pending)
				{
					close = pending.FirstOrDefault(x => x.Close && !x.Done && x.PositionCode == code);
				}
				if (close != null)
				{
					if (ok)
					{
						Filled(close, code, (avg > 0.0) ? avg : close.RefPrice, close.Qty, "push");
					}
					else
					{
						WriteToLog("Close " + close.ClientId + " refused by DXtrade: " + reason);
						Reject(close, "DXtrade refused the close: " + reason);
					}
				}
				else if (ok)
				{
					// Closed at the broker (web platform, broker SL/TP, stop-out): reported if DAAS opened it.
					BrokerClose(code, avg, "order message");
				}
			}
		}
	}

	// An open whose result had no requestId: a position born after the order with the same symbol, side and quantity,
	// not linked to anything yet, and only when there are not more candidates than such orders waiting.
	private void ClaimByShape()
	{
		List<DxPending> waiting;
		long now = NowMs();
		lock (pending)
		{
			waiting = pending.Where(x => !x.Close && !x.Done && (x.Placed || x.Posting) && now - x.SentMs > 300L).OrderBy(x => x.SentMs).ToList();
		}
		if (waiting.Count == 0)
		{
			return;
		}
		List<DxPosition> free;
		lock (positionsLock)
		{
			lock (pending)
			{
				free = positions.Values.Where(x => !claimed.Contains(x.Code)).OrderBy(x => x.TimeMs).ToList();
			}
		}
		foreach (DxPending p in waiting)
		{
			List<DxPosition> cand = free.Where(x => !p.PositionsBefore.Contains(x.Code) && x.Symbol.Equals(p.Inst.Symbol, StringComparison.OrdinalIgnoreCase) && (x.Qty > 0.0) == (p.Side == "buy") && Math.Abs(Math.Abs(x.Qty) - p.Qty) < 1E-09 && (x.TimeMs <= 1000L || x.TimeMs >= p.SentMs - 5000L)).ToList();
			int twins = waiting.Count(x => x.Inst.Symbol.Equals(p.Inst.Symbol, StringComparison.OrdinalIgnoreCase) && x.Side == p.Side && Math.Abs(x.Qty - p.Qty) < 1E-09);
			if (cand.Count == 0 || cand.Count > twins)
			{
				continue;
			}
			DxPosition pos = cand[0];
			free.Remove(pos);
			WriteToLog("Position " + pos.Code + " linked to order " + p.ClientId + " by symbol, side and quantity (its result had no request id)");
			Filled(p, pos.Code, (pos.Price > 0.0) ? pos.Price : p.RefPrice, Math.Abs(pos.Qty), "positions");
		}
	}

	// ---------------------------------------------------------------- connect

	// For the session window's Test button (blocking, worker thread): a separate login and websocket, so a live
	// session of this connector is not disturbed.
	public string Probe(out List<string[]> instruments)
	{
		DXtradeConnector t = new DXtradeConnector
		{
			PlatformUrl = PlatformUrl,
			Domain = Domain,
			Username = Username,
			Password = Password,
			Sso = Sso
		};
		if (Sso != null)
		{
			// Pepperstone: the probe's login steps (Chrome, waiting for Launch) are shown by the caller.
			t.log = log;
		}
		int gen = Interlocked.Increment(ref t.generation);
		try
		{
			t.Login();
			t.OpenWs();
			Thread reader = new Thread(() => t.WsLoop(gen))
			{
				IsBackground = true,
				Name = "DXtrade probe"
			};
			reader.Start();
			if (!t.accountReady.WaitOne(15000))
			{
				throw new Exception("logged in, but DXtrade sent no account data within 15 s");
			}
			DateTime until = DateTime.UtcNow.AddSeconds(10.0);
			while (DateTime.UtcNow < until && (t.instrumentsAtUtc == DateTime.MinValue || (DateTime.UtcNow - t.instrumentsAtUtc).TotalSeconds < 1.5))
			{
				Thread.Sleep(100);
			}
			instruments = t.instrumentsBySymbol.Values.OrderBy(i => i.Symbol, StringComparer.OrdinalIgnoreCase).Select(i => new string[3]
			{
				i.Symbol,
				i.Type,
				(i.Digits >= 0) ? i.Digits.ToString(CultureInfo.InvariantCulture) : string.Empty
			}).ToList();
			return "OK: account " + t.accountId + (t.AccountCurrency.Length > 0 ? (" (" + t.AccountCurrency + ")") : string.Empty) + ", " + instruments.Count + " instruments";
		}
		finally
		{
			Interlocked.Increment(ref t.generation);
			t.CloseWs();
			t.http?.Dispose();
			if (Sso != null && t.PlatformUrl.Length > 0)
			{
				PlatformUrl = t.PlatformUrl;
			}
		}
	}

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
			WriteToLog(Sso != null ? ("Connecting to the Pepperstone platform (" + Sso.Describe() + ")") : ("Connecting to " + BaseUrl + " (user " + Username + ", domain " + (string.IsNullOrWhiteSpace(Domain) ? "default" : Domain.Trim()) + ")"));
			CloseWs();
			Login();
			authFailed = false;
			accountReady.Reset();
			OpenWs();
			new Thread(() => WsLoop(gen))
			{
				IsBackground = true,
				Name = "DXtrade websocket"
			}.Start();
			if (!accountReady.WaitOne(15000))
			{
				throw new DxHttpException(0, "logged in, but DXtrade sent no account data within 15 s");
			}
			// The instrument list arrives in one or more messages right after the account.
			DateTime until = DateTime.UtcNow.AddSeconds(5.0);
			while (DateTime.UtcNow < until && gen == generation && (instrumentsAtUtc == DateTime.MinValue || (DateTime.UtcNow - instrumentsAtUtc).TotalMilliseconds < 700.0))
			{
				Thread.Sleep(50);
			}
			MapSymbols();
			if (gen != generation)
			{
				return;
			}
			lock (pending)
			{
				long now = NowMs();
				foreach (DxPending x in pending)
				{
					x.GraceFromMs = now;
				}
				if (pending.Count > 0)
				{
					WriteToLog("Reconnected with " + pending.Count + " order(s) in flight, waiting for their results");
				}
			}
			lock (reconnectLock)
			{
				connectedAtMs = NowMs();
			}
			SetStatus(ConnectionStatus.CONNECTED);
			WriteToLog("Connected");
			RequestPrices(gen, symbolMap.Values.Select(i => i.Symbol).Distinct(StringComparer.OrdinalIgnoreCase).ToList());
			new Thread(() => MonitorLoop(gen))
			{
				IsBackground = true,
				Name = "DXtrade monitor"
			}.Start();
		}
		catch (Exception ex)
		{
			if (ex is DxHttpException refused && (refused.Code == 401 || refused.Code == 403))
			{
				authFailed = true;
			}
			WriteToLog("Connect failed: " + Detail(ex));
			if (gen == generation)
			{
				Interlocked.Increment(ref generation);
				CloseWs();
				SetStatus(ConnectionStatus.BROKEN);
				ScheduleReconnect();
			}
		}
	}

	// New account: forget everything that belonged to the old one.
	private void ForgetAccount(string why)
	{
		List<DxPending> old;
		lock (pending)
		{
			old = pending.Where(x => !x.Done).ToList();
			foreach (DxPending x in old)
			{
				x.Done = true;
			}
			pending.Clear();
			daasPositions.Clear();
			closeBooked.Clear();
			claimed.Clear();
		}
		lock (positionsLock)
		{
			positions = new Dictionary<string, DxPosition>(StringComparer.Ordinal);
		}
		if (old.Count > 0)
		{
			WriteToLog("Dropping " + old.Count + " unconfirmed order(s) of the previous account (" + why + ")");
			Task.Run(delegate
			{
				foreach (DxPending x in old)
				{
					RejectEvent(x, "DXtrade: " + why + " before the order was confirmed", ordStatus.REJECTED);
				}
			});
		}
	}

	private void MapSymbols()
	{
		Dictionary<string, DxInstrument> map = new Dictionary<string, DxInstrument>(StringComparer.Ordinal);
		List<string> missing = new List<string>();
		foreach (GClass47 s in SymbolsList.ToArray())
		{
			DxInstrument inst = FindInstrument(s.Name);
			if (inst == null)
			{
				missing.Add(s.Name);
				continue;
			}
			map[s.Name] = inst;
			if (!inst.Symbol.Equals(s.Name, StringComparison.Ordinal))
			{
				WriteToLog(s.Name + " -> DXtrade " + inst.Symbol);
			}
		}
		symbolMap = map;
		WriteToLog("Symbols: " + map.Count + " mapped" + (missing.Count > 0 ? (", not on this account: " + string.Join(", ", missing)) : string.Empty));
	}

	private DxInstrument FindInstrument(string symbol)
	{
		if (string.IsNullOrEmpty(symbol))
		{
			return null;
		}
		if (instrumentsBySymbol.TryGetValue(symbol, out DxInstrument inst))
		{
			return inst;
		}
		string n = Norm(symbol);
		List<DxInstrument> same = instrumentsBySymbol.Values.Where(i => Norm(i.Symbol) == n).ToList();
		if (same.Count == 1)
		{
			return same[0];
		}
		List<DxInstrument> prefixed = instrumentsBySymbol.Values.Where(i => Norm(i.Symbol).StartsWith(n, StringComparison.Ordinal)).ToList();
		return (prefixed.Count == 1) ? prefixed[0] : null;
	}

	private DxInstrument Resolve(string symbol)
	{
		if (symbol != null && symbolMap.TryGetValue(symbol, out DxInstrument inst))
		{
			return inst;
		}
		inst = FindInstrument(symbol);
		if (inst != null && symbol != null)
		{
			Dictionary<string, DxInstrument> map = new Dictionary<string, DxInstrument>(symbolMap, StringComparer.Ordinal);
			map[symbol] = inst;
			symbolMap = map;
		}
		return inst;
	}

	// Asks DXtrade for the prices of these instruments on the current websocket: the quote channel always, the chart
	// channel (bid and ask) with fast quotes.
	private void RequestPrices(int gen, List<string> dxSymbols)
	{
		if (dxSymbols.Count == 0 || gen != generation)
		{
			return;
		}
		try
		{
			DxReply r = Api(http, HttpMethod.Put, "/api/marketdata", new JObject
			{
				["symbolsToAdd"] = new JArray(dxSymbols),
				["symbolsToRemove"] = new JArray()
			});
			if (r.Code == 401 || r.Code == 403)
			{
				Broken(gen, "session expired (" + r.Code + " on the price request)");
				return;
			}
			if (r.Code >= 400)
			{
				WriteToLog("price request refused (" + r.Code + "): " + ErrorText(r));
				return;
			}
			if (FastQuotes)
			{
				JArray req = new JArray();
				foreach (string s in dxSymbols)
				{
					foreach (string side in new string[2] { "bid", "ask" })
					{
						req.Add(new JObject
						{
							["symbol"] = s,
							["aggregationPeriodSeconds"] = 60,
							["extendedSession"] = true,
							["forexPriceField"] = side,
							["id"] = Interlocked.Increment(ref chartSeq),
							["maxBarsCount"] = 2,
							["range"] = 600,
							["studySubscription"] = new JArray(),
							["subtopic"] = "symbol=" + s + "|period=1m|extendedHours=false|candleAlignment=midnight|priceType=" + side
						});
					}
				}
				DxReply c = Api(http, HttpMethod.Put, "/api/charts", new JObject
				{
					["chartIds"] = new JArray(),
					["requests"] = req
				});
				if (c.Code >= 400)
				{
					WriteToLog("fast quotes refused (" + c.Code + "): " + ErrorText(c) + "; prices come from the quote channel");
				}
			}
			DateTime now = DateTime.UtcNow;
			foreach (string s in dxSymbols)
			{
				askedAt[s] = now;
			}
			WriteToLog("Prices requested: " + string.Join(", ", dxSymbols) + (FastQuotes ? " (quote channel + fast chart channel)" : " (quote channel)"));
		}
		catch (Exception ex)
		{
			WriteToLog("price request failed: " + Detail(ex));
		}
	}

	public Task Disconnect()
	{
		userDisconnected = true;
		Interlocked.Increment(ref generation);
		StopReconnect();
		CloseWs();
		FailUnsent("disconnected before the order was sent");
		lock (pending)
		{
			if (pending.Count > 0)
			{
				WriteToLog("Disconnect with " + pending.Count + " order(s) in flight: kept, their results are looked for after the next connect (check them at the broker meanwhile)");
			}
		}
		status = ConnectionStatus.DISCONNECTED;
		WriteToLog("Disconnected");
		SetStatus(ConnectionStatus.DISCONNECTED);
		return Task.CompletedTask;
	}

	// Delay before reconnect attempt number `failures` (0 = first): 0.5 s, 1 s, 2 s ... capped at 30 s; after a refused
	// login at least 60 s, so wrong credentials do not hammer the broker's login.
	private static int ReconnectDelayMs(int failures, bool refused)
	{
		int delay = (failures >= 6) ? 30000 : Math.Min(500 << Math.Max(failures, 0), 30000);
		return refused ? Math.Max(delay, 60000) : delay;
	}

	private void ScheduleReconnect()
	{
		if (userDisconnected)
		{
			return;
		}
		StopReconnect();
		int delay;
		bool refused;
		lock (reconnectLock)
		{
			if (connectedAtMs != 0L && NowMs() - connectedAtMs >= 30000L)
			{
				reconnectFailures = 0;
			}
			connectedAtMs = 0L;
			refused = authFailed;
			delay = ReconnectDelayMs(reconnectFailures, refused);
			reconnectFailures++;
		}
		WriteToLog("Reconnecting in " + (delay / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + " s" + (refused ? " (login was refused: waiting at least 60 s between attempts)" : string.Empty));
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
		CloseWs();
		FailUnsent("connection lost before the order was sent");
		SetStatus(ConnectionStatus.BROKEN);
		ScheduleReconnect();
	}

	// ---------------------------------------------------------------- orders

	private string NextClientId(string prefix)
	{
		return prefix + Interlocked.Increment(ref clientSeq).ToString(CultureInfo.InvariantCulture);
	}

	private double Mark(string dxSymbol, bool buy)
	{
		if (books.TryGetValue(dxSymbol, out Book b))
		{
			double bid = (FastQuotes && b.Bid > 0.0) ? b.Bid : b.QBid;
			double ask = (FastQuotes && b.Ask > 0.0) ? b.Ask : b.QAsk;
			return buy ? ask : bid;
		}
		return 0.0;
	}

	// LIMIT orders are guarded by their price (DXtrade orders go out at market): refused here when the market is
	// already beyond the limit. Null = go ahead.
	private string LimitGuard(FXOrder o, bool buy)
	{
		if (o.Type != ordType.LIMIT || o.LimitPrice <= 0.0)
		{
			return null;
		}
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

	public bool SendOrder(FXOrder Order)
	{
		if (status != ConnectionStatus.CONNECTED)
		{
			return false;
		}
		DxInstrument inst = Resolve(Order.Symbol);
		if (inst == null)
		{
			WriteToLog("SendOrder: " + Order.Symbol + " is not on this DXtrade account");
			return false;
		}
		LastOrderSendTime = DateTime.Now;
		Order.TimeSent = DateTime.Now;
		Order.ClientOrderId = NextClientId("DX");
		bool buy = Order.Side != ordSide.SELL;
		DxPending p = new DxPending
		{
			ClientId = Order.ClientOrderId,
			Order = new FXOrder(Order),
			Inst = inst,
			Side = buy ? "buy" : "sell",
			SentMs = NowMs(),
			AccountId = accountId
		};
		// DXtrade sends no lot rules: rounded to 0.01 lots, refused when that is 0.
		if (!TlLots.Snap(Order.Volume, false, 0.0, 0.0, 0.0, out double qty, out string lotWhy))
		{
			RejectLocally(p, "DXtrade: order not sent: " + lotWhy);
			return true;
		}
		p.Qty = qty;
		string guard = LimitGuard(Order, buy);
		if (guard != null)
		{
			RejectLocally(p, guard);
			return true;
		}
		if (Order.Type != ordType.MARKET && Order.Type != ordType.LIMIT)
		{
			WriteToLog("note: DXtrade " + Order.Type + " orders are not supported, " + Order.ClientOrderId + " is sent as a market order");
		}
		if (Order.RealStopLoss > 0.0 || Order.RealTakeProfit > 0.0)
		{
			WriteToLog("note: broker SL/TP are not sent to DXtrade for " + Order.ClientOrderId + " (DAAS hidden SL/TP still apply)");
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
		WriteToLog("Send " + p.ClientId + " " + p.Side + " " + Num(p.Qty) + " " + Order.Symbol + (inst.Symbol.Equals(Order.Symbol, StringComparison.Ordinal) ? string.Empty : (" (" + inst.Symbol + ")")) + " @ " + Num(Order.RequestedPrice));
		return true;
	}

	// The request may go out now. Marks the order as on the wire under the lock the disconnect handling takes to
	// reject orders that were not sent: an order is either rejected before this or never rejected without proof.
	private bool BeginPost(DxPending p, int gen)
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
		Reject(p, "DXtrade: connection lost before the order was sent");
		return false;
	}

	private void PlaceOpen(DxPending p, int gen)
	{
		long started = NowMs();
		try
		{
			p.RequestId = "gwt-uid-" + Interlocked.Increment(ref requestSeq).ToString(CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString();
			lock (positionsLock)
			{
				p.PositionsBefore = new HashSet<string>(positions.Keys, StringComparer.Ordinal);
			}
			bool buy = p.Side == "buy";
			p.RefPrice = Mark(p.Inst.Symbol, buy);
			if (p.RefPrice <= 0.0)
			{
				p.RefPrice = p.Order.RequestedPrice;
			}
			JObject body = new JObject
			{
				["directExchange"] = false,
				["legs"] = new JArray(new JObject
				{
					["instrumentId"] = p.Inst.Id,
					["positionEffect"] = "OPENING",
					["ratioQuantity"] = 1,
					["symbol"] = p.Inst.Symbol
				}),
				["limitPrice"] = (p.RefPrice > 0.0) ? ((JToken)p.RefPrice) : JValue.CreateNull(),
				["orderSide"] = buy ? "BUY" : "SELL",
				["orderType"] = "MARKET",
				["quantity"] = buy ? p.Qty : (-p.Qty),
				["requestId"] = p.RequestId,
				["timeInForce"] = "GTC"
			};
			if (!BeginPost(p, gen))
			{
				return;
			}
			DxReply r = Api(http, HttpMethod.Post, "/api/orders/single", body);
			if (r.Code == 401 || r.Code == 403)
			{
				// Refused before execution: the session is gone.
				WriteToLog("Order " + p.ClientId + " refused: session expired (" + r.Code + ")");
				Reject(p, "DXtrade: session expired, the order was not executed");
				Broken(gen, "session expired (" + r.Code + " on an order)");
				return;
			}
			if (r.Code >= 500)
			{
				p.Unknown = true;
				p.Placed = true;
				WriteToLog("Order " + p.ClientId + " outcome unknown (HTTP " + r.Code + ": " + ErrorText(r) + "), waiting for its result on the websocket; it is NOT sent again");
				return;
			}
			if (r.Code >= 400)
			{
				WriteToLog("Order " + p.ClientId + " refused (" + r.Code + "): " + ErrorText(r));
				Reject(p, "DXtrade (" + r.Code + "): " + ErrorText(r));
				return;
			}
			p.Placed = true;
			WriteToLog("Order " + p.ClientId + " accepted by DXtrade (" + (NowMs() - p.SentMs) + " ms: queued " + (started - p.SentMs) + ", request " + r.Ms + "), waiting for the fill");
		}
		catch (Exception ex)
		{
			if (ex is DxHttpException h && h.NotSent)
			{
				WriteToLog("Order " + p.ClientId + " not sent: " + Detail(ex));
				Reject(p, "DXtrade: " + ex.Message);
				return;
			}
			// The request may have reached DXtrade: never rejected without proof, the websocket decides.
			p.Unknown = true;
			p.Placed = true;
			WriteToLog("Order " + p.ClientId + " outcome unknown (" + Detail(ex) + "), waiting for its result on the websocket; it is NOT sent again");
		}
	}

	public bool CloseOrder(FXOrder Order)
	{
		if (status != ConnectionStatus.CONNECTED)
		{
			return false;
		}
		string code = string.IsNullOrEmpty(Order.ExchangeOrderId) ? Order.PositionId : Order.ExchangeOrderId;
		if (string.IsNullOrEmpty(code))
		{
			WriteToLog("CloseOrder: no position id on " + Order.Symbol + " order");
			return false;
		}
		DxPosition pos;
		lock (positionsLock)
		{
			positions.TryGetValue(code, out pos);
		}
		DxInstrument inst = Resolve(Order.Symbol);
		if (inst == null && pos?.InstrumentId != null)
		{
			instrumentsById.TryGetValue(pos.InstrumentId.ToString(), out inst);
		}
		if (inst == null)
		{
			WriteToLog("CloseOrder: " + Order.Symbol + " is not on this DXtrade account");
			return false;
		}
		lock (pending)
		{
			if (pending.Any(x => x.Close && !x.Done && x.PositionCode == code))
			{
				WriteToLog("CloseOrder: position " + code + " is already being closed");
				return false;
			}
		}
		LastOrderSendTime = DateTime.Now;
		Order.ClientOrderId = NextClientId("DXC");
		// Without the position in the list (yet), the order's side tells long/short. Strategies pass the
		// closing order (side already reversed, as TradeLocker and FIX expect): a SELL closes a long.
		bool isLong = (pos != null) ? (pos.Qty > 0.0) : (Order.Side == ordSide.SELL);
		DxPending p = new DxPending
		{
			Close = true,
			ClientId = Order.ClientOrderId,
			Order = new FXOrder(Order),
			Inst = inst,
			Qty = (pos != null) ? Math.Abs(pos.Qty) : Order.Volume,
			PositionCode = code,
			Side = isLong ? "sell" : "buy",
			SentMs = NowMs(),
			AccountId = accountId
		};
		lock (pending)
		{
			pending.Add(p);
		}
		int gen = generation;
		Task.Run(delegate
		{
			PlaceClose(p, gen, isLong);
		});
		WriteToLog("Close " + p.ClientId + " position " + code + " " + Order.Symbol + " " + Num(p.Qty) + " lots @ " + Num(Order.RequestedPrice));
		return true;
	}

	// Partial closes are not supported on DXtrade yet (the close request's behaviour with a smaller quantity is unverified).
	public bool CloseOrderPart(FXOrder Order, double volume)
	{
		WriteToLog("CloseOrderPart: partial closes are not supported on DXtrade (" + Order.Symbol + " " + Num(volume) + " lots not closed)");
		return false;
	}

	private static bool PositionNotFound(string text)
	{
		return text.IndexOf("not found", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("does not exist", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("already closed", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private void PlaceClose(DxPending p, int gen, bool isLong)
	{
		long started = NowMs();
		try
		{
			p.RefPrice = Mark(p.Inst.Symbol, !isLong);
			if (p.RefPrice <= 0.0)
			{
				p.RefPrice = p.Order.RequestedPrice;
			}
			JObject body = new JObject();
			foreach (string k in new string[13] { "additionalParameters", "alertExpression", "directExchange", "expireAt", "ocoGroupCode", "orderSide", "refOrderChainId", "requestId", "stopLoss", "stopPrice", "stopPriceOffset", "takeProfit", "traderSelectedMarginRate" })
			{
				body[k] = JValue.CreateNull();
			}
			body["accountId"] = accountId;
			body["orderType"] = "MARKET";
			body["timeInForce"] = "GTC";
			body["legs"] = new JArray(new JObject
			{
				["instrumentId"] = p.Inst.Id,
				["symbol"] = p.Inst.Symbol,
				["positionEffect"] = "CLOSING",
				["positionCode"] = p.PositionCode,
				["ratioQuantity"] = 1
			});
			body["limitPrice"] = (p.RefPrice > 0.0) ? ((JToken)p.RefPrice) : JValue.CreateNull();
			// The opposite sign of the position (DXtrade refuses a close in the position's own direction).
			body["quantity"] = isLong ? (-p.Qty) : p.Qty;
			if (!BeginPost(p, gen))
			{
				return;
			}
			DxReply r = Api(http, HttpMethod.Post, "/api/positions/close", body);
			if (r.Code == 401 || r.Code == 403)
			{
				WriteToLog("Close " + p.ClientId + " refused: session expired (" + r.Code + ")");
				Reject(p, "DXtrade: session expired, the position was not closed");
				Broken(gen, "session expired (" + r.Code + " on a close)");
				return;
			}
			if (r.Code >= 400 && r.Code < 500)
			{
				string why = ErrorText(r);
				if (PositionNotFound(why))
				{
					// Already closed (by the broker, or a close that went through): the position list decides.
					p.Placed = true;
					WriteToLog("Close " + p.ClientId + ": position " + p.PositionCode + " is no longer open (" + why + "), checking how it closed");
					return;
				}
				WriteToLog("Close " + p.ClientId + " refused (" + r.Code + "): " + why);
				Reject(p, "DXtrade (" + r.Code + "): " + why);
				return;
			}
			p.Placed = true;
			p.Unknown = r.Code >= 500;
			WriteToLog("Close " + p.ClientId + (p.Unknown ? (" outcome unknown (HTTP " + r.Code + "), checking the position") : " accepted") + " (" + (NowMs() - p.SentMs) + " ms: queued " + (started - p.SentMs) + ", request " + r.Ms + ")");
		}
		catch (Exception ex)
		{
			if (ex is DxHttpException h && h.NotSent)
			{
				WriteToLog("Close " + p.ClientId + " not sent: " + Detail(ex));
				Reject(p, "DXtrade: " + ex.Message);
				return;
			}
			p.Unknown = true;
			p.Placed = true;
			WriteToLog("Close " + p.ClientId + " outcome unknown (" + Detail(ex) + "), checking the position");
		}
	}

	// Orders go out at market (nothing rests at the broker), so only an order whose request has not gone out yet can
	// still be cancelled.
	public bool CancelOrder(FXOrder Order)
	{
		DxPending p;
		lock (pending)
		{
			p = pending.FirstOrDefault(x => !x.Close && !x.Done && !x.Posting && !x.Placed && x.ClientId == Order.ClientOrderId);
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

	// An order refused here, before anything is sent: logged and reported as REJECTED like any other refusal.
	private void RejectLocally(DxPending p, string why)
	{
		WriteToLog((p.Close ? "Close " : "Order ") + p.ClientId + " " + why);
		Task.Run(delegate
		{
			Reject(p, why);
		});
	}

	private void Reject(DxPending p, string why, ordStatus st = ordStatus.REJECTED)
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

	// The rejection (or cancellation) event of an order already marked done.
	private void RejectEvent(DxPending p, string why, ordStatus st)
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
			f.ExchangeOrderId = p.Close ? p.PositionCode : string.Empty;
			f.PositionId = p.Close ? p.PositionCode : string.Empty;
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
			WriteToLog("order event error: " + Detail(ex));
		}
	}

	// A connection loss or disconnect: orders whose request has not gone out yet are rejected. Orders already on the
	// wire (or accepted) stay and are resolved after the reconnect.
	private void FailUnsent(string why)
	{
		List<DxPending> list;
		lock (pending)
		{
			list = pending.Where(x => !x.Done && !x.Posting && !x.Placed).ToList();
			foreach (DxPending x in list)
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
			foreach (DxPending x in list)
			{
				RejectEvent(x, "DXtrade: " + why, ordStatus.REJECTED);
			}
		});
	}

	private void Filled(DxPending p, string code, double price, double qty, string via)
	{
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
				closeBooked.Add(code);
				daasPositions.Remove(code);
				claimed.Remove(code);
			}
			else
			{
				claimed.Add(code);
				if (!daasPositions.ContainsKey(code))
				{
					daasPositions[code] = new DxPosition
					{
						Code = code,
						Symbol = p.Inst.Symbol,
						InstrumentId = p.Inst.Id,
						Qty = (p.Side == "buy") ? qty : (-qty),
						Price = price,
						TimeMs = NowMs()
					};
				}
			}
		}
		FXOrder f = new FXOrder();
		f.ClientOrderId = p.ClientId;
		f.ExchangeOrderId = code;
		f.PositionId = code;
		f.Symbol = p.Order.Symbol;
		f.Side = (p.Side == "sell") ? ordSide.SELL : ordSide.BUY;
		double lots = (qty > 0.0) ? qty : p.Qty;
		f.Volume = lots;
		f.FilledQty = lots;
		f.FillPrice = price;
		f.Status = ordStatus.FILLED;
		f.Comment = p.Order.Comment;
		f.RealStopLoss = p.Order.RealStopLoss;
		f.RealTakeProfit = p.Order.RealTakeProfit;
		f.CreationDate = DateTime.Now;
		bool byBroker = p.ClientId.StartsWith("DXX", StringComparison.Ordinal);
		WriteToLog((p.Close ? (byBroker ? "Closed by broker " : "Closed ") : "Filled ") + p.ClientId + " " + p.Side + " " + Num(lots) + " " + f.Symbol + " @ " + Num(price) + " position " + code + " (" + (NowMs() - p.SentMs) + " ms, " + via + ")");
		Raise(f);
	}

	// A position DAAS opened was closed at the broker (web platform, broker SL/TP, stop-out): reported as the close fill
	// a DAAS close produces, with a fresh client id. price <= 0: the last price seen.
	private void BrokerClose(string code, double price, string via)
	{
		DxPosition pos;
		lock (pending)
		{
			if (closeBooked.Contains(code) || !daasPositions.TryGetValue(code, out pos) || pending.Any(x => x.Close && !x.Done && x.PositionCode == code))
			{
				return;
			}
		}
		bool isLong = pos.Qty > 0.0;
		if (price <= 0.0)
		{
			price = Mark(pos.Symbol, !isLong);
		}
		string daasSymbol = symbolMap.FirstOrDefault(kv => kv.Value.Symbol.Equals(pos.Symbol, StringComparison.OrdinalIgnoreCase)).Key ?? pos.Symbol;
		instrumentsBySymbol.TryGetValue(pos.Symbol, out DxInstrument inst);
		DxPending p = new DxPending
		{
			Close = true,
			ClientId = NextClientId("DXX"),
			Order = new FXOrder
			{
				Symbol = daasSymbol,
				Side = isLong ? ordSide.BUY : ordSide.SELL,
				Volume = Math.Abs(pos.Qty)
			},
			Inst = inst ?? new DxInstrument
			{
				Symbol = pos.Symbol
			},
			Qty = Math.Abs(pos.Qty),
			PositionCode = code,
			Side = isLong ? "sell" : "buy",
			SentMs = NowMs(),
			AccountId = accountId
		};
		Filled(p, code, price, p.Qty, via);
	}

	// One order event at a time, whichever thread produced it (websocket, order tasks, monitor, disconnect).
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

	// ---------------------------------------------------------------- monitor

	private void MonitorLoop(int gen)
	{
		DateTime lastReload = DateTime.MinValue;
		DateTime lastPriceCheck = DateTime.MinValue;
		double silenceLimitS = 30.0;
		DateTime silenceSince = DateTime.MinValue;
		while (gen == generation)
		{
			Thread.Sleep(100);
			try
			{
				ClaimByShape();
				long now = NowMs();
				DateTime utc = DateTime.UtcNow;
				List<DxPending> open;
				lock (pending)
				{
					open = pending.Where(x => !x.Done && x.Placed).ToList();
				}
				foreach (DxPending p in open)
				{
					long age = now - Math.Max(p.SentMs, p.GraceFromMs);
					if (p.Close)
					{
						CheckClose(p, age, now, ref lastReload);
						continue;
					}
					if (age > OpenGiveUpMs)
					{
						WriteToLog("Order " + p.ClientId + ": no result from DXtrade after " + (OpenGiveUpMs / 1000L) + " s");
						Reject(p, "DXtrade: no result after " + (OpenGiveUpMs / 1000L) + " s, CHECK THE POSITION AT THE BROKER (the order was not sent again)");
					}
					else if (age > OpenWarnMs && !p.LongWarned)
					{
						p.LongWarned = true;
						WriteToLog("Order " + p.ClientId + ": still no result after " + (OpenWarnMs / 1000L) + " s");
					}
					else if (age > OutcomeReloadMs && (utc - lastReload).TotalSeconds > 10.0)
					{
						lastReload = utc;
						ReloadWs("the result of order " + p.ClientId + " has not arrived after " + (age / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + " s (the order is NOT sent again)");
					}
				}
				ReportVanished(now);
				// Back to 30 s only when something really arrived after the last silence reconnect (the reopen
				// itself sets wsLastRxUtc, which used to undo the backoff at once).
				if (wsLastDataUtc > silenceSince)
				{
					silenceLimitS = 30.0;
				}
				if ((utc - wsLastRxUtc).TotalSeconds > silenceLimitS && (utc - lastReload).TotalSeconds > silenceLimitS)
				{
					lastReload = utc;
					silenceSince = utc;
					ReloadWs("nothing received for " + silenceLimitS.ToString("0", CultureInfo.InvariantCulture) + " s");
					// A quiet market stays quiet: wait longer before the next silence reconnect (up to 5 minutes).
					silenceLimitS = Math.Min(300.0, silenceLimitS * 2.0);
				}
				if ((utc - lastPriceCheck).TotalSeconds >= 1.0)
				{
					lastPriceCheck = utc;
					ReaskSilentPrices(gen, utc);
					KeepAlive(gen, now);
				}
			}
			catch (Exception ex)
			{
				if (gen != generation)
				{
					return;
				}
				WriteToLog("monitor: " + Detail(ex));
				Thread.Sleep(500);
			}
		}
	}

	private void CheckClose(DxPending p, long age, long now, ref DateTime lastReload)
	{
		bool gone;
		lock (positionsLock)
		{
			gone = !positions.ContainsKey(p.PositionCode);
		}
		if (gone)
		{
			if (p.PositionGoneMs == 0L)
			{
				p.PositionGoneMs = now;
			}
			// The position is gone but no order message said at which price: booked at the last price after 2 s.
			if (now - p.PositionGoneMs > 2000L)
			{
				WriteToLog("Close " + p.ClientId + ": no order message, but position " + p.PositionCode + " is gone: booked at the last price seen");
				Filled(p, p.PositionCode, (Mark(p.Inst.Symbol, p.Side == "buy") > 0.0) ? Mark(p.Inst.Symbol, p.Side == "buy") : p.RefPrice, p.Qty, "positions");
			}
			return;
		}
		p.PositionGoneMs = 0L;
		if (age > CloseGiveUpMs)
		{
			WriteToLog("Close " + p.ClientId + ": not confirmed after " + (CloseGiveUpMs / 1000L) + " s and position " + p.PositionCode + " is still open");
			Reject(p, "DXtrade: close not confirmed, position " + p.PositionCode + " is STILL OPEN");
		}
		else if (age > OutcomeReloadMs && (DateTime.UtcNow - lastReload).TotalSeconds > 10.0)
		{
			lastReload = DateTime.UtcNow;
			ReloadWs("the result of close " + p.ClientId + " has not arrived");
		}
	}

	// Positions DAAS opened that left the position list without any close message: closed at the broker.
	private readonly Dictionary<string, long> vanishedAt = new Dictionary<string, long>(StringComparer.Ordinal);

	private void ReportVanished(long now)
	{
		List<string> gone = new List<string>();
		lock (positionsLock)
		{
			lock (pending)
			{
				foreach (string code in daasPositions.Keys)
				{
					if (positions.ContainsKey(code) || closeBooked.Contains(code))
					{
						vanishedAt.Remove(code);
						continue;
					}
					if (!vanishedAt.TryGetValue(code, out long at))
					{
						vanishedAt[code] = now;
					}
					else if (now - at > 2000L)
					{
						gone.Add(code);
					}
				}
			}
		}
		foreach (string code in gone)
		{
			vanishedAt.Remove(code);
			BrokerClose(code, 0.0, "position list");
		}
	}

	// Symbols without a price for 5 s are asked for again (at most every 30 s): DXtrade may drop a subscription.
	private void ReaskSilentPrices(int gen, DateTime utc)
	{
		List<string> again = new List<string>();
		foreach (string s in symbolMap.Values.Select(i => i.Symbol).Distinct(StringComparer.OrdinalIgnoreCase))
		{
			books.TryGetValue(s, out Book b);
			DateTime last = (b == null) ? DateTime.MinValue : new DateTime(Math.Max(b.QUtc.Ticks, Math.Max(b.BidUtc.Ticks, b.AskUtc.Ticks)), DateTimeKind.Utc);
			bool asked = askedAt.TryGetValue(s, out DateTime at) && (utc - at).TotalSeconds < 30.0;
			if ((utc - last).TotalSeconds > 5.0 && !asked)
			{
				again.Add(s);
			}
		}
		if (again.Count > 0)
		{
			RequestPrices(gen, again);
		}
	}

	// A light request every 5 s when nothing else went out: keeps the order connection warm and notices an expired
	// session before an order does.
	private void KeepAlive(int gen, long now)
	{
		if (now - lastApiMs < 5000L)
		{
			return;
		}
		DxReply r = Api(http, HttpMethod.Get, "/api/headerCurrencies", null);
		if (r.Code == 401 || r.Code == 403)
		{
			Broken(gen, "session expired (" + r.Code + " on the keepalive)");
		}
	}

	// ---------------------------------------------------------------- account views

	// Units per 1.0 lot (lotSize x multiplier from the instrument list), 0 when unknown.
	public double ContractSize(string daasSymbol)
	{
		DxInstrument inst = Lookup(daasSymbol);
		return (inst != null && inst.LotSize > 0.0) ? (inst.LotSize * ((inst.Multiplier > 0.0) ? inst.Multiplier : 1.0)) : 0.0;
	}

	public string QuotingCurrency(string daasSymbol)
	{
		DxInstrument inst = Lookup(daasSymbol);
		return (inst != null) ? inst.Currency : string.Empty;
	}

	// DXtrade sends no lot rules: always false (quantities are rounded to 0.01 lots).
	public bool LotRules(string daasSymbol, out double step, out double min, out double max)
	{
		step = 0.0;
		min = 0.0;
		max = 0.0;
		return false;
	}

	// DXtrade's close messages carry no P/L: DAAS estimates it.
	public bool HasBrokerProfit(FXOrder o)
	{
		return false;
	}

	private DxInstrument Lookup(string daasSymbol)
	{
		if (string.IsNullOrEmpty(daasSymbol))
		{
			return null;
		}
		if (symbolMap.TryGetValue(daasSymbol, out DxInstrument inst))
		{
			return inst;
		}
		return FindInstrument(daasSymbol);
	}

	// Floating P/L of a position in account currency, NaN when it cannot be computed (unknown lot size, or the
	// instrument is quoted in another currency).
	private double PositionPnl(DxPosition p, out double mark)
	{
		mark = Mark(p.Symbol, p.Qty < 0.0);
		instrumentsBySymbol.TryGetValue(p.Symbol, out DxInstrument inst);
		if (inst == null || inst.LotSize <= 0.0 || mark <= 0.0 || p.Price <= 0.0 || (inst.Currency.Length > 0 && AccountCurrency.Length > 0 && inst.Currency != AccountCurrency))
		{
			return double.NaN;
		}
		return (mark - p.Price) * p.Qty * inst.LotSize * ((inst.Multiplier > 0.0) ? inst.Multiplier : 1.0);
	}

	public double FloatingPnl
	{
		get
		{
			double sum = 0.0;
			List<DxPosition> list;
			lock (positionsLock)
			{
				list = positions.Values.ToList();
			}
			foreach (DxPosition p in list)
			{
				double pnl = PositionPnl(p, out double _);
				if (!double.IsNaN(pnl))
				{
					sum += pnl;
				}
			}
			return Math.Round(sum, 2);
		}
	}

	// Open positions as last sent by DXtrade, for the Account views (P/L 0 when it cannot be computed).
	public List<TradeLockerConnector.TlPositionView> PositionsSnapshot()
	{
		List<DxPosition> list;
		lock (positionsLock)
		{
			list = positions.Values.ToList();
		}
		List<TradeLockerConnector.TlPositionView> views = new List<TradeLockerConnector.TlPositionView>();
		foreach (DxPosition p in list)
		{
			double pnl = PositionPnl(p, out double mark);
			string daasSymbol = symbolMap.FirstOrDefault(kv => kv.Value.Symbol.Equals(p.Symbol, StringComparison.OrdinalIgnoreCase)).Key;
			views.Add(new TradeLockerConnector.TlPositionView
			{
				Id = p.Code,
				Symbol = daasSymbol ?? p.Symbol,
				Side = (p.Qty > 0.0) ? "BUY" : "SELL",
				Lots = Math.Abs(p.Qty),
				OpenPrice = p.Price,
				Price = mark,
				Profit = double.IsNaN(pnl) ? 0.0 : Math.Round(pnl, 2),
				OpenTimeLocal = (p.TimeMs > 1000L) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(p.TimeMs).ToLocalTime() : DateTime.MinValue,
				StrategyId = string.Empty
			});
		}
		return views;
	}

	// Balance, equity and margin are not decoded from DXtrade yet.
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

	// Prices are asked for every session symbol at connect (and again after a websocket reconnect).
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
			key.SetValue("DXPlatformUrl", PlatformUrl ?? string.Empty);
			key.SetValue("DXDomain", Domain ?? "default");
			key.SetValue("DXUsername", Username ?? string.Empty);
			string secret = TradeLockerConnector.Protect(Password);
			if (secret == null)
			{
				WriteToLog("save failed: the password could not be encrypted for this Windows user (DPAPI); it was NOT saved, the previous saved value is kept");
			}
			else
			{
				key.SetValue("DXPassword", secret);
			}
			key.SetValue("DXFastQuotes", FastQuotes ? 1 : 0);
			Sso?.Save(key);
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
			PlatformUrl = key.GetValue("DXPlatformUrl", string.Empty).ToString();
			Domain = key.GetValue("DXDomain", "default").ToString();
			Username = key.GetValue("DXUsername", string.Empty).ToString();
			string stored = key.GetValue("DXPassword", string.Empty).ToString();
			Password = TradeLockerConnector.Unprotect(stored);
			if (Password.Length == 0 && stored.StartsWith("dpapi:", StringComparison.Ordinal))
			{
				WriteToLog("load: the saved password could not be decrypted (saved by another Windows user?); enter it again");
			}
			FastQuotes = key.GetValue("DXFastQuotes", 1).ToString() != "0";
			Sso?.Load(key);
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
