using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FXCommonObjects;
using Newtonsoft.Json.Linq;

// TradeLocker push channel, as the web terminal uses it: fills, positions, realized P/L and the
// account balance are pushed (PFIX over websockets) instead of polled.
//   1. Keycloak login (auth.tradelocker.com, authorization code + PKCE, refresh token 30 days)
//   2. GET <cluster>/backend-api/user/me/pfix-token          -> PFIX token
//   3. wss://<cluster>-ep.tradelocker.com/websocket: HELLO, LOGON -> node address + node token
//   4. wss://<node>/websocket: HELLO, LOGON, INIT_DATA_REQUEST -> live pushes; PING every 5 s
// Orders are still placed over REST. When the push channel is down, the REST polling of the
// connector confirms fills as before.
public sealed partial class TradeLockerConnector
{
	private sealed class PushClose
	{
		public double Pnl;

		public bool HasPnl;

		public double ClosePrice;

		public double CloseQty;

		public DateTime At = DateTime.Now;
	}

	private const string KcBase = "https://auth.tradelocker.com/realms/tradelocker/protocol/openid-connect";

	private const string BrowserUa = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0 Safari/537.36";

	private volatile bool pushUp;

	private readonly object kcLock = new object();

	private string kcAccess = string.Empty;

	private string kcRefresh = string.Empty;

	private DateTime kcAccessExpires = DateTime.MinValue;

	private string kcFailure = string.Empty;

	private DateTime kcFailedAt = DateTime.MinValue;

	private long pushSeq;

	// Order pushes that arrived before the REST reply gave us the order id.
	private readonly Dictionary<long, KeyValuePair<DateTime, Pfix.Msg>> earlyOrders = new Dictionary<long, KeyValuePair<DateTime, Pfix.Msg>>();

	// Closing fills by position id, waiting for CLOSEPOSITION (commission) to complete them.
	private readonly Dictionary<long, PushClose> pushCloses = new Dictionary<long, PushClose>();

	public bool PushConnected => pushUp;

	private bool IsLive => BaseUrl.IndexOf("://live.", StringComparison.OrdinalIgnoreCase) >= 0;

	private string Cluster => IsLive ? "bsa" : "bsb";

	private string KcClient => "frontend-web-" + (IsLive ? "live" : "demo");

	private string KcRedirect => "https://" + (IsLive ? "live" : "demo") + ".tradelocker.com/en/auth/login";

	private string WebOrigin => "https://" + (IsLive ? "live" : "demo") + ".tradelocker.com";

	private string TlApi => "https://" + Cluster + ".tradelocker.com/backend-api";

	private void StartPush(int gen)
	{
		pushUp = false;
		if (!Pfix.Ready)
		{
			WriteToLog("Order push channel: field table missing, using polling");
			return;
		}
		new Thread(() => PushLoop(gen))
		{
			IsBackground = true,
			Name = "TradeLocker push"
		}.Start();
	}

	private void PushLoop(int gen)
	{
		int backoff = 1000;
		int failures = 0;
		while (gen == generation)
		{
			DateTime started = DateTime.Now;
			try
			{
				PushSession(gen);
			}
			catch (Exception ex)
			{
				if (gen != generation)
				{
					break;
				}
				if (failures++ < 3 || failures % 20 == 0)
				{
					WriteToLog("Order push channel: " + ex.Message + (pushUp ? string.Empty : ", confirming orders by polling meanwhile"));
				}
			}
			if (pushUp)
			{
				pushUp = false;
				if (gen == generation)
				{
					WriteToLog("Order push channel down, confirming orders by polling");
				}
			}
			if (gen != generation)
			{
				break;
			}
			if ((DateTime.Now - started).TotalSeconds > 60.0)
			{
				backoff = 1000;
			}
			Thread.Sleep(backoff);
			backoff = Math.Min(60000, backoff * 2);
		}
		pushUp = false;
	}

	// ------------------------------------------------------------------ Keycloak

	private string PkceVerifier()
	{
		byte[] b = new byte[64];
		using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
		{
			rng.GetBytes(b);
		}
		return B64Url(b);
	}

	private static string B64Url(byte[] b)
	{
		return Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');
	}

	private static string Form(params string[] kv)
	{
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i + 1 < kv.Length; i += 2)
		{
			if (sb.Length > 0)
			{
				sb.Append('&');
			}
			sb.Append(Uri.EscapeDataString(kv[i])).Append('=').Append(Uri.EscapeDataString(kv[i + 1] ?? string.Empty));
		}
		return sb.ToString();
	}

	private string KeycloakToken()
	{
		lock (kcLock)
		{
			if (kcAccess.Length > 0 && DateTime.UtcNow < kcAccessExpires.AddSeconds(-60.0))
			{
				return kcAccess;
			}
			if (kcRefresh.Length > 0)
			{
				try
				{
					KcTokenRequest(Form("grant_type", "refresh_token", "client_id", KcClient, "refresh_token", kcRefresh));
					return kcAccess;
				}
				catch (Exception ex)
				{
					WriteToLog("Order push channel: token refresh failed (" + ex.Message + "), logging in again");
					kcRefresh = string.Empty;
				}
			}
			// A failed login is not retried for 5 minutes (it would hold up order confirmations).
			if ((DateTime.UtcNow - kcFailedAt).TotalMinutes < 5.0)
			{
				throw new IOException("login failed recently: " + kcFailure);
			}
			try
			{
				KcLogin();
			}
			catch (Exception ex)
			{
				kcFailedAt = DateTime.UtcNow;
				kcFailure = ex.Message;
				throw;
			}
			return kcAccess;
		}
	}

	private void KcTokenRequest(string form)
	{
		using (HttpClient c = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(20.0) })
		using (HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, KcBase + "/token"))
		{
			req.Headers.TryAddWithoutValidation("User-Agent", BrowserUa);
			req.Headers.TryAddWithoutValidation("Origin", "https://" + (IsLive ? "live" : "demo") + ".tradelocker.com");
			req.Content = new StringContent(form, Encoding.UTF8, "application/x-www-form-urlencoded");
			using (HttpResponseMessage r = c.SendAsync(req).GetAwaiter().GetResult())
			{
				string text = r.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				if (!r.IsSuccessStatusCode)
				{
					throw new IOException("token endpoint HTTP " + (int)r.StatusCode);
				}
				JObject t = JObject.Parse(text);
				kcAccess = S(t["access_token"]);
				if (S(t["refresh_token"]).Length > 0)
				{
					kcRefresh = S(t["refresh_token"]);
				}
				kcAccessExpires = DateTime.UtcNow.AddSeconds(Math.Max(60L, L(t["expires_in"])));
				if (kcAccess.Length == 0)
				{
					throw new IOException("no access token in reply");
				}
			}
		}
	}

	// Authorization code + PKCE with the login form, as the browser does it.
	private void KcLogin()
	{
		if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
		{
			throw new IOException("no login");
		}
		string verifier = PkceVerifier();
		string challenge;
		using (SHA256 sha = SHA256.Create())
		{
			challenge = B64Url(sha.ComputeHash(Encoding.ASCII.GetBytes(verifier)));
		}
		CookieContainer jar = new CookieContainer();
		using (HttpClient c = new HttpClient(new HttpClientHandler { CookieContainer = jar, AllowAutoRedirect = false, UseCookies = true }) { Timeout = TimeSpan.FromSeconds(20.0) })
		{
			c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", BrowserUa);
			string authUrl = KcBase + "/auth?" + Form("client_id", KcClient, "redirect_uri", KcRedirect, "scope", "openid", "response_type", "code", "ui_locales", "en", "state", B64Url(Guid.NewGuid().ToByteArray()), "nonce", B64Url(Guid.NewGuid().ToByteArray()), "code_challenge", challenge, "code_challenge_method", "S256");
			string page;
			using (HttpResponseMessage r = c.GetAsync(authUrl).GetAwaiter().GetResult())
			{
				page = r.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				if (!r.IsSuccessStatusCode)
				{
					throw new IOException("login page HTTP " + (int)r.StatusCode);
				}
			}
			Match m = Regex.Match(page, "\"loginAction\"\\s*:\\s*\"([^\"]+)\"");
			if (!m.Success)
			{
				m = Regex.Match(page, "action=\"([^\"]*login-actions/authenticate[^\"]*)\"");
			}
			if (!m.Success)
			{
				throw new IOException(page.IndexOf("Just a moment", StringComparison.OrdinalIgnoreCase) >= 0 ? "login page blocked by Cloudflare" : "login form not found");
			}
			string action = WebUtility.HtmlDecode(m.Groups[1].Value).Replace("\\u0026", "&").Replace("\\/", "/");
			string code;
			using (HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, action))
			{
				req.Headers.TryAddWithoutValidation("Origin", "https://auth.tradelocker.com");
				req.Content = new StringContent(Form("rememberMe", "on", "email", Email, "password", Password, "server", Server, "credentialId", string.Empty), Encoding.UTF8, "application/x-www-form-urlencoded");
				using (HttpResponseMessage r = c.SendAsync(req).GetAwaiter().GetResult())
				{
					string loc = r.Headers.Location?.ToString() ?? string.Empty;
					Match cm = Regex.Match(loc, "[?&]code=([^&]+)");
					if (!cm.Success)
					{
						throw new IOException("login refused (wrong email, password or server?) HTTP " + (int)r.StatusCode);
					}
					code = Uri.UnescapeDataString(cm.Groups[1].Value);
				}
			}
			KcTokenRequest(Form("code", code, "grant_type", "authorization_code", "client_id", KcClient, "redirect_uri", KcRedirect, "code_verifier", verifier));
		}
	}

	private JObject TlApiGet(string pathAndQuery)
	{
		string token = KeycloakToken();
		using (HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, TlApi + pathAndQuery))
		{
			req.Headers.TryAddWithoutValidation("Authorization", "Bearer " + token);
			req.Headers.TryAddWithoutValidation("accNum", accNum);
			req.Headers.TryAddWithoutValidation("Accept", "application/json");
			using (HttpResponseMessage r = http.SendAsync(req).GetAwaiter().GetResult())
			{
				string text = r.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				if (!r.IsSuccessStatusCode)
				{
					throw new IOException(pathAndQuery.Split('?')[0] + " HTTP " + (int)r.StatusCode);
				}
				return JObject.Parse(text);
			}
		}
	}

	// Realized result of a closed position from TradeLocker's report: close price, gross profit,
	// commission (negative), swap. Null when the report does not list it (yet).
	private double[] ClosedPositionReport(string positionId)
	{
		try
		{
			JObject r = TlApiGet("/user/me/reports/closed-positions-history?accNum=" + accNum);
			foreach (JToken t in (r["data"] as JArray) ?? new JArray())
			{
				if (S(t["positionId"]) == positionId)
				{
					return new double[4] { D(t["closePrice"]), D(t["profit"]), D(t["commission"]), D(t["swap"]) };
				}
			}
		}
		catch (Exception ex)
		{
			WriteToLog("closed positions report: " + ex.Message);
		}
		return null;
	}

	// ------------------------------------------------------------------ websocket session

	private static byte[] Hello(long seq)
	{
		return new Pfix.Writer().Int(Pfix.RequestId, (int)seq).Int(248, 934).Str(94, "1.11").Str(Pfix.Password, "hello").Long(Pfix.SequenceId, seq).Short(Pfix.MsgType, Pfix.CodeHello).Frame();
	}

	private static byte[] Logon(string token, string challenge, int mode, long seq)
	{
		return new Pfix.Writer().Str(96, "1.12.2022").Byte(16, (byte)(mode == 2 ? 1 : 0)).Int(98, 15).Int(Pfix.ConnectionMode, mode).Str(238, Pfix.BrandingKey(challenge)).Str(Pfix.AccessToken, token).Str(3, string.Empty).Long(Pfix.SequenceId, seq).Short(Pfix.MsgType, Pfix.CodeLogon).Frame();
	}

	private static byte[] InitData(long seq)
	{
		return new Pfix.Writer().Int(248, 934).Long(Pfix.SequenceId, seq).Short(Pfix.MsgType, Pfix.CodeInitData).Frame();
	}

	private static byte[] Ping(long seq)
	{
		return new Pfix.Writer().Int(Pfix.RequestId, (int)seq).Long(Pfix.SequenceId, seq).Short(Pfix.MsgType, Pfix.CodePing).Frame();
	}

	private static byte[] Logout(long seq)
	{
		return new Pfix.Writer().Str(Pfix.Text, "Disconnect.").Long(Pfix.SequenceId, seq).Short(Pfix.MsgType, Pfix.CodeLogout).Frame();
	}

	private sealed class PfixSocket : IDisposable
	{
		public readonly ClientWebSocket Ws = new ClientWebSocket();

		private readonly byte[] buffer = new byte[256 * 1024];

		private readonly MemoryStream message = new MemoryStream();

		private Task<WebSocketReceiveResult> pending;

		public void Open(string url, string origin)
		{
			Ws.Options.KeepAliveInterval = TimeSpan.Zero;
			Ws.Options.SetRequestHeader("Origin", origin);
			using (CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(15.0)))
			{
				Ws.ConnectAsync(new Uri(url), cts.Token).GetAwaiter().GetResult();
			}
		}

		public void Send(byte[] frame)
		{
			Ws.SendAsync(new ArraySegment<byte>(frame), WebSocketMessageType.Binary, endOfMessage: true, CancellationToken.None).GetAwaiter().GetResult();
		}

		// One whole websocket message, or null when nothing arrived within `waitMs`.
		public List<Pfix.Msg> Receive(int waitMs)
		{
			DateTime until = DateTime.Now.AddMilliseconds(waitMs);
			while (true)
			{
				if (pending == null)
				{
					pending = Ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
				}
				int left = (int)(until - DateTime.Now).TotalMilliseconds;
				if (!pending.Wait(Math.Max(0, left)))
				{
					return null;
				}
				WebSocketReceiveResult r = pending.GetAwaiter().GetResult();
				pending = null;
				if (r.MessageType == WebSocketMessageType.Close)
				{
					throw new IOException("closed by server" + (string.IsNullOrEmpty(r.CloseStatusDescription) ? string.Empty : (" (" + r.CloseStatusDescription + ")")));
				}
				message.Write(buffer, 0, r.Count);
				if (r.EndOfMessage)
				{
					byte[] m = message.ToArray();
					message.SetLength(0L);
					return Pfix.Decode(m, m.Length);
				}
			}
		}

		public Pfix.Msg Expect(short type, int waitMs)
		{
			DateTime until = DateTime.Now.AddMilliseconds(waitMs);
			while (DateTime.Now < until)
			{
				List<Pfix.Msg> ms = Receive((int)Math.Max(1.0, (until - DateTime.Now).TotalMilliseconds));
				if (ms == null)
				{
					break;
				}
				Pfix.Msg hit = ms.FirstOrDefault(x => x.Type == type);
				if (hit != null)
				{
					return hit;
				}
			}
			throw new IOException("no reply " + type + " from " + Ws.State);
		}

		public void Dispose()
		{
			try
			{
				Ws.Abort();
			}
			catch
			{
			}
			Ws.Dispose();
		}
	}

	private static string FindNode(Pfix.Msg m)
	{
		foreach (KeyValuePair<int, Pfix.Msg> g in m.Groups)
		{
			if (g.Value.L(Pfix.ConnectionMode) == 2L)
			{
				foreach (Pfix.Msg sub in g.Value.Self())
				{
					if (sub.L(Pfix.AddressProtocol) == 1L && sub.S(Pfix.Value).Length > 0)
					{
						return sub.S(Pfix.Value);
					}
				}
			}
			string deeper = FindNode(g.Value);
			if (deeper != null)
			{
				return deeper;
			}
		}
		return null;
	}

	private void PushSession(int gen)
	{
		JObject pt = TlApiGet("/user/me/pfix-token?accNum=" + accNum);
		string pfixToken = S(pt["accessToken"]);
		if (pfixToken.Length == 0)
		{
			throw new IOException("no push token in reply");
		}
		string nodeToken;
		string node;
		using (PfixSocket ep = new PfixSocket())
		{
			ep.Open("wss://" + Cluster + "-ep.tradelocker.com/websocket", WebOrigin);
			ep.Send(Hello(Interlocked.Increment(ref pushSeq)));
			string challenge = ep.Expect(Pfix.CodeHello, 10000).S(Pfix.Password);
			ep.Send(Logon(pfixToken, challenge, 0, Interlocked.Increment(ref pushSeq)));
			Pfix.Msg logon = ep.Expect(Pfix.CodeLogon, 10000);
			nodeToken = logon.S(Pfix.AccessToken);
			node = FindNode(logon);
			if (nodeToken.Length == 0 || string.IsNullOrEmpty(node))
			{
				throw new IOException("entry point gave no trading node" + (logon.S(Pfix.Text).Length > 0 ? (": " + logon.S(Pfix.Text)) : string.Empty));
			}
		}
		string host = node.Split(':')[0];
		using (PfixSocket ws = new PfixSocket())
		{
			ws.Open("wss://" + host + "/websocket", WebOrigin);
			ws.Send(Hello(Interlocked.Increment(ref pushSeq)));
			string challenge = ws.Expect(Pfix.CodeHello, 10000).S(Pfix.Password);
			ws.Send(Logon(nodeToken, challenge, 2, Interlocked.Increment(ref pushSeq)));
			Pfix.Msg logon = ws.Expect(Pfix.CodeLogon, 10000);

			ws.Send(InitData(Interlocked.Increment(ref pushSeq)));
			DateTime lastPing = DateTime.Now;
			DateTime lastAny = DateTime.Now;
			bool announced = false;
			while (gen == generation)
			{
				if ((DateTime.Now - lastPing).TotalSeconds >= 5.0)
				{
					lastPing = DateTime.Now;
					ws.Send(Ping(Interlocked.Increment(ref pushSeq)));
				}
				if ((DateTime.Now - lastAny).TotalSeconds >= 30.0)
				{
					throw new IOException("silent for 30 s");
				}
				List<Pfix.Msg> ms = ws.Receive(250);
				if (ms == null)
				{
					continue;
				}
				lastAny = DateTime.Now;
				foreach (Pfix.Msg m in ms)
				{
					if (!announced && (m.Type == Pfix.CodeProperty || m.Type == Pfix.CodePing || m.Type == Pfix.CodeCompressed))
					{
						announced = true;
						pushUp = true;
						WriteToLog("Order push channel connected (" + host + "): fills, positions and balance are pushed");
					}
					try
					{
						OnPush(m);
					}
					catch (Exception ex)
					{
						WriteToLog("push message " + m.Type + ": " + ex.Message);
					}
				}
			}
			try
			{
				ws.Send(Logout(Interlocked.Increment(ref pushSeq)));
			}
			catch
			{
			}
		}
	}

	// ------------------------------------------------------------------ events

	private bool OurAccount(Pfix.Msg m)
	{
		long acc = m.L(Pfix.AccountId);
		return acc == 0L || acc.ToString(CultureInfo.InvariantCulture) == accountId;
	}

	private void OnPush(Pfix.Msg m)
	{
		if (m.Inner != null)
		{
			foreach (Pfix.Msg inner in m.Inner)
			{
				OnPush(inner);
			}
		}
		if (!OurAccount(m))
		{
			return;
		}
		switch (m.Type)
		{
		case Pfix.CodeOpenOrder:
			OnPushOrder(m);
			break;
		case Pfix.CodeTrade:
			OnPushTrade(m);
			break;
		case Pfix.CodeClosePosition:
			OnPushClosePosition(m);
			break;
		case Pfix.CodeOpenPosition:
			OnPushOpenPosition(m);
			break;
		case Pfix.CodeAccountStatus:
			OnPushAccount(m);
			break;
		}
	}

	private void OnPushOrder(Pfix.Msg m)
	{
		long orderId = m.L(Pfix.OrderId);
		int st = (int)m.L(Pfix.OrderStatus);
		if (orderId == 0L)
		{
			return;
		}
		bool opening = !m.Has(Pfix.IsOpen) || m.B(Pfix.IsOpen);
		if (!opening)
		{
			// The closing order of a position: its fill price; the P/L comes with TRADE / CLOSEPOSITION.
			if (st == Pfix.StatusFilled)
			{
				long pos = m.L(Pfix.PositionId);
				lock (pushCloses)
				{
					if (!pushCloses.TryGetValue(pos, out PushClose c))
					{
						c = pushCloses[pos] = new PushClose();
					}
					c.ClosePrice = m.D(Pfix.AverageFilledPrice);
					c.CloseQty = m.D(Pfix.FilledAmount);
				}
			}
			return;
		}
		string id = orderId.ToString(CultureInfo.InvariantCulture);
		TlPending p;
		lock (pending)
		{
			p = pending.FirstOrDefault(x => !x.Close && !x.Done && x.OrderId == id);
		}
		if (p == null)
		{
			if (st == Pfix.StatusFilled || st == Pfix.StatusRefused || st == Pfix.StatusCanceled || st == Pfix.StatusUnplaced || st == Pfix.StatusRemoved)
			{
				lock (earlyOrders)
				{
					earlyOrders[orderId] = new KeyValuePair<DateTime, Pfix.Msg>(DateTime.Now, m);
					foreach (long old in earlyOrders.Where(kv => (DateTime.Now - kv.Value.Key).TotalSeconds > 60.0).Select(kv => kv.Key).ToList())
					{
						earlyOrders.Remove(old);
					}
				}
			}
			return;
		}
		ApplyOrderPush(p, m);
	}

	private void ApplyOrderPush(TlPending p, Pfix.Msg m)
	{
		int st = (int)m.L(Pfix.OrderStatus);
		double filled = m.D(Pfix.FilledAmount);
		if (st == Pfix.StatusFilled || (st == Pfix.StatusPartFilled && filled >= p.Qty - 1E-09))
		{
			string positionId = m.L(Pfix.PositionId).ToString(CultureInfo.InvariantCulture);
			Filled(p, positionId == "0" ? string.Empty : positionId, m.D(Pfix.AverageFilledPrice), filled, "push");
		}
		else if ((st == Pfix.StatusRefused || st == Pfix.StatusCanceled || st == Pfix.StatusUnplaced || st == Pfix.StatusRemoved) && filled <= 0.0)
		{
			string why = m.S(Pfix.Text);
			WriteToLog("Order " + p.ClientId + " refused by TradeLocker" + (why.Length > 0 ? (": " + why) : string.Empty));
			Reject(p, "TradeLocker: " + (why.Length > 0 ? why : ("status " + st)));
		}
	}

	// Called by PlaceOpen once the REST reply gave the order id.
	private void CheckEarlyPush(TlPending p)
	{
		if (!long.TryParse(p.OrderId, NumberStyles.Integer, CultureInfo.InvariantCulture, out long id))
		{
			return;
		}
		Pfix.Msg m = null;
		lock (earlyOrders)
		{
			if (earlyOrders.TryGetValue(id, out KeyValuePair<DateTime, Pfix.Msg> kv))
			{
				m = kv.Value;
				earlyOrders.Remove(id);
			}
		}
		if (m != null)
		{
			ApplyOrderPush(p, m);
		}
	}

	private void OnPushTrade(Pfix.Msg m)
	{
		if (!m.Has(Pfix.Pnl))
		{
			return;
		}
		long pos = m.L(Pfix.PositionId);
		double pnl = m.D(Pfix.Pnl);
		if (pnl == 0.0 && !IsClosingTrade(pos))
		{
			return;
		}
		lock (pushCloses)
		{
			if (!pushCloses.TryGetValue(pos, out PushClose c))
			{
				c = pushCloses[pos] = new PushClose();
			}
			c.Pnl += pnl;
			c.HasPnl = true;
		}
	}

	private bool IsClosingTrade(long pos)
	{
		string id = pos.ToString(CultureInfo.InvariantCulture);
		lock (pending)
		{
			return pending.Any(x => x.Close && !x.Done && x.PositionId == id);
		}
	}

	private void OnPushClosePosition(Pfix.Msg m)
	{
		long pos = m.L(Pfix.PositionId);
		string id = pos.ToString(CultureInfo.InvariantCulture);
		PushClose c;
		lock (pushCloses)
		{
			pushCloses.TryGetValue(pos, out c);
			pushCloses.Remove(pos);
			foreach (long old in pushCloses.Where(kv => (DateTime.Now - kv.Value.At).TotalMinutes > 10.0).Select(kv => kv.Key).ToList())
			{
				pushCloses.Remove(old);
			}
		}
		positions = positions.Where(x => x.Id != id).ToList();
		TlPending p;
		lock (pending)
		{
			p = pending.FirstOrDefault(x => x.Close && !x.Done && x.PositionId == id);
		}
		double price = (c != null && c.ClosePrice > 0.0) ? c.ClosePrice : m.D(Pfix.Price);
		double commission = Math.Abs(m.D(Pfix.Commission));
		double swap = m.D(Pfix.Swap);
		if (p == null)
		{
			WriteToLog("Position " + id + " closed at " + Num(price) + " outside DAAS" + ((c != null && c.HasPnl) ? (", P/L " + Num(c.Pnl)) : string.Empty));
			return;
		}
		double qty = (c != null && c.CloseQty > 0.0) ? c.CloseQty : p.Qty;
		if (c != null && c.HasPnl)
		{
			Filled(p, id, price, qty, "push", c.Pnl + swap, -commission);
		}
		else
		{
			Filled(p, id, price, qty, "push");
		}
	}

	private void OnPushOpenPosition(Pfix.Msg m)
	{
		long pos = m.L(Pfix.PositionId);
		if (pos == 0L)
		{
			return;
		}
		string id = pos.ToString(CultureInfo.InvariantCulture);
		TlPosition p = new TlPosition
		{
			Id = id,
			InstrumentId = m.L(Pfix.TradableInstrumentId),
			Side = m.L(Pfix.OperationType) == 1L ? "sell" : "buy",
			Qty = m.D(Pfix.Amount),
			AvgPrice = m.D(Pfix.OpenPrice),
			OpenMs = m.L(Pfix.Date)
		};
		List<TlPosition> list = positions.Where(x => x.Id != id).ToList();
		list.Add(p);
		positions = list;
	}

	private void OnPushAccount(Pfix.Msg m)
	{
		if (m.DeepHas(Pfix.Balance))
		{
			balance = m.DeepD(Pfix.Balance);
		}
		if (m.DeepHas(Pfix.ProjectedBalance))
		{
			equity = m.DeepD(Pfix.ProjectedBalance);
		}
		if (m.DeepHas(Pfix.UsedMargin))
		{
			margin = m.DeepD(Pfix.UsedMargin);
		}
	}
}
