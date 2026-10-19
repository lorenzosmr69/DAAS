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
// Orders are still placed over REST. The push channel counts as up (pushUp) only after a decoded order,
// position or account message, not on PING/PROPERTY. When it is down the REST polling of the connector
// confirms fills as before. Closes the broker made itself (SL/TP, web terminal, stop-out) are reported to
// the strategies from here (CLOSEPOSITION) and from the position poll.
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

	// The login (KcIdentity) the cached tokens above were obtained for.
	private string kcFor = string.Empty;

	// One web login/refresh at a time, without holding kcLock while it talks to the network.
	private readonly SemaphoreSlim kcGate = new SemaphoreSlim(1, 1);

	// 1 while a background web login (started by a caller that must not wait) runs.
	private int kcBackground;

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

	// pushUp belongs to the connection generation that set it: a stale push thread (sleeping out its backoff after the
	// connection was replaced) must not switch off the new connection's push state.
	private readonly object pushStateLock = new object();

	private int pushUpGen;

	private void SetPushUp(int gen, bool up)
	{
		lock (pushStateLock)
		{
			if (up)
			{
				if (gen != generation)
				{
					return;
				}
				pushUpGen = gen;
				pushUp = true;
			}
			else if (pushUpGen == gen)
			{
				pushUp = false;
			}
		}
	}

	private void StartPush(int gen)
	{
		lock (pushStateLock)
		{
			pushUpGen = gen;
			pushUp = false;
		}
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
			bool wasUp = false;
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
			lock (pushStateLock)
			{
				wasUp = pushUp && pushUpGen == gen;
			}
			if (wasUp)
			{
				SetPushUp(gen, false);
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
		SetPushUp(gen, false);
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

	// The login the cached tokens belong to. The tokens are dropped when Email, Server or the environment change
	// (an account number means something else on another login).
	private string KcIdentity()
	{
		return BaseUrl + "|" + (Email ?? string.Empty).Trim() + "|" + (Server ?? string.Empty).Trim();
	}

	// Web-terminal token. Never holds kcLock during network I/O. `wait` = false (order confirmation, which must
	// not stall): only a cached or quickly refreshable token is returned; a full login is left to a background task.
	private string KeycloakToken(bool wait = true)
	{
		string identity = KcIdentity();
		lock (kcLock)
		{
			if (kcFor != identity)
			{
				kcAccess = string.Empty;
				kcRefresh = string.Empty;
				kcAccessExpires = DateTime.MinValue;
				kcFailure = string.Empty;
				kcFailedAt = DateTime.MinValue;
				kcFor = identity;
			}
			if (kcAccess.Length > 0 && DateTime.UtcNow < kcAccessExpires.AddSeconds(-60.0))
			{
				return kcAccess;
			}
		}
		if (!kcGate.Wait(wait ? 90000 : 0))
		{
			throw new IOException("web login in progress");
		}
		try
		{
			string refresh;
			lock (kcLock)
			{
				if (kcFor != identity)
				{
					throw new IOException("login changed during the web login");
				}
				if (kcAccess.Length > 0 && DateTime.UtcNow < kcAccessExpires.AddSeconds(-60.0))
				{
					return kcAccess;
				}
				refresh = kcRefresh;
			}
			int timeout = wait ? 20 : 6;
			if (refresh.Length > 0)
			{
				try
				{
					KcTokenRequest(Form("grant_type", "refresh_token", "client_id", KcClient, "refresh_token", refresh), identity, timeout);
					lock (kcLock)
					{
						return kcAccess;
					}
				}
				catch (Exception ex)
				{
					WriteToLog("Order push channel: token refresh failed (" + ex.Message + "), logging in again");
					lock (kcLock)
					{
						if (kcFor == identity)
						{
							kcRefresh = string.Empty;
						}
					}
				}
			}
			// A failed login is not retried for 5 minutes (it would hold up order confirmations).
			lock (kcLock)
			{
				if ((DateTime.UtcNow - kcFailedAt).TotalMinutes < 5.0)
				{
					throw new IOException("login failed recently: " + kcFailure);
				}
			}
			if (!wait)
			{
				// The three-step login (up to 20 s per step) runs elsewhere; the caller goes on without the report.
				if (Interlocked.CompareExchange(ref kcBackground, 1, 0) == 0)
				{
					Task.Run(delegate
					{
						try
						{
							KeycloakToken(true);
						}
						catch
						{
						}
						finally
						{
							Interlocked.Exchange(ref kcBackground, 0);
						}
					});
				}
				throw new IOException("web login started in the background");
			}
			try
			{
				KcLogin(identity, (Email ?? string.Empty).Trim(), Password ?? string.Empty, (Server ?? string.Empty).Trim());
			}
			catch (Exception ex)
			{
				lock (kcLock)
				{
					if (kcFor == identity)
					{
						kcFailedAt = DateTime.UtcNow;
						kcFailure = ex.Message;
					}
				}
				throw;
			}
			lock (kcLock)
			{
				return kcAccess;
			}
		}
		finally
		{
			kcGate.Release();
		}
	}

	private void KcTokenRequest(string form, string identity, int timeoutSec)
	{
		using (HttpClient c = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(timeoutSec) })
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
				string access = S(t["access_token"]);
				if (access.Length == 0)
				{
					throw new IOException("no access token in reply");
				}
				lock (kcLock)
				{
					if (kcFor != identity)
					{
						throw new IOException("login changed during the web login");
					}
					kcAccess = access;
					if (S(t["refresh_token"]).Length > 0)
					{
						kcRefresh = S(t["refresh_token"]);
					}
					kcAccessExpires = DateTime.UtcNow.AddSeconds(Math.Max(60L, L(t["expires_in"])));
				}
			}
		}
	}

	// Authorization code + PKCE with the login form, as the browser does it.
	private void KcLogin(string identity, string email, string password, string server)
	{
		if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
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
				req.Content = new StringContent(Form("rememberMe", "on", "email", email, "password", password, "server", server, "credentialId", string.Empty), Encoding.UTF8, "application/x-www-form-urlencoded");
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
			KcTokenRequest(Form("code", code, "grant_type", "authorization_code", "client_id", KcClient, "redirect_uri", KcRedirect, "code_verifier", verifier), identity, 20);
		}
	}

	// `fast`: for order confirmation (see KeycloakToken(wait)): no waiting for a login, a 6 s request limit.
	private JObject TlApiGet(string pathAndQuery, bool fast = false)
	{
		string token = KeycloakToken(!fast);
		HttpClient c = http;
		if (c == null)
		{
			throw new IOException("not connected");
		}
		using (HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, TlApi + pathAndQuery))
		using (CancellationTokenSource cts = new CancellationTokenSource(fast ? TimeSpan.FromSeconds(6.0) : TimeSpan.FromSeconds(30.0)))
		{
			req.Headers.TryAddWithoutValidation("Authorization", "Bearer " + token);
			req.Headers.TryAddWithoutValidation("accNum", accNum);
			req.Headers.TryAddWithoutValidation("Accept", "application/json");
			using (HttpResponseMessage r = c.SendAsync(req, cts.Token).GetAwaiter().GetResult())
			{
				string text = r.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				if (!r.IsSuccessStatusCode)
				{
					if ((int)r.StatusCode == 401)
					{
						// The web token was refused: the next call refreshes it.
						lock (kcLock)
						{
							kcAccessExpires = DateTime.MinValue;
						}
					}
					throw new IOException(pathAndQuery.Split('?')[0] + " HTTP " + (int)r.StatusCode);
				}
				return JObject.Parse(text);
			}
		}
	}

	private string lastReportError = string.Empty;

	private DateTime lastReportErrorAt = DateTime.MinValue;

	// Realized result of a closed position from TradeLocker's report: close price, gross profit,
	// commission (negative), swap. Null when the report does not list it (yet), or cannot be fetched right now:
	// it never waits for a web login (order confirmation must not stall on it).
	private double[] ClosedPositionReport(string positionId)
	{
		try
		{
			JObject r = TlApiGet("/user/me/reports/closed-positions-history?accNum=" + accNum, fast: true);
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
			// Logged when it changes or once a minute, not on every confirmation pass.
			if (ex.Message != lastReportError || (DateTime.Now - lastReportErrorAt).TotalSeconds > 60.0)
			{
				lastReportError = ex.Message;
				lastReportErrorAt = DateTime.Now;
				WriteToLog("closed positions report: " + ex.Message);
			}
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
			bool silentWarned = false;
			DateTime sessionStart = DateTime.Now;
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
					try
					{
						OnPush(m);
					}
					catch (Exception ex)
					{
						WriteToLog("push message " + m.Type + ": " + ex.Message);
					}
					// Only a decoded order/account/position message proves the channel delivers data: PING and PROPERTY
					// arrive on a channel whose payload could not be decoded, and polling must not be relaxed for that.
					if (!announced && HasStateEvent(m) && gen == generation)
					{
						announced = true;
						SetPushUp(gen, true);
						WriteToLog("Order push channel connected (" + host + "): fills, positions and balance are pushed");
					}
				}
				if (!announced && !silentWarned && (DateTime.Now - sessionStart).TotalSeconds > 15.0)
				{
					silentWarned = true;
					WriteToLog("Order push channel (" + host + ") connected but no order/account data decoded yet, still confirming orders by polling");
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

	// A message (or an inner message of a compressed block) that carries order, position or account state.
	private static bool HasStateEvent(Pfix.Msg m)
	{
		switch (m.Type)
		{
		case Pfix.CodeOpenOrder:
		case Pfix.CodeTrade:
		case Pfix.CodeClosePosition:
		case Pfix.CodeOpenPosition:
		case Pfix.CodeAccountStatus:
			return true;
		}
		return m.Inner != null && m.Inner.Any(HasStateEvent);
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
			long posId = m.L(Pfix.PositionId);
			double price = m.D(Pfix.AverageFilledPrice);
			if (posId == 0L)
			{
				// No position id in the fill: resolve the position like the REST path does. Until it is known (the
				// OPENPOSITION push or the next REST poll) the fill is held, never reported with an empty id.
				p.PushPrice = price;
				p.PushQty = filled;
				p.PushFilled = true;
				TlPosition np = FindNewPosition(p);
				if (np != null)
				{
					Filled(p, np.Id, price, filled, "push");
				}
				return;
			}
			Filled(p, posId.ToString(CultureInfo.InvariantCulture), price, filled, "push");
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

	// The P/L, close price and size accumulated by pushes for a position; removed, so that it is counted once
	// (a partial close takes its share, the final close starts from zero). Null when none.
	private PushClose TakePushClose(string positionId)
	{
		if (!long.TryParse(positionId, NumberStyles.Integer, CultureInfo.InvariantCulture, out long pos))
		{
			return null;
		}
		lock (pushCloses)
		{
			if (pushCloses.TryGetValue(pos, out PushClose c))
			{
				pushCloses.Remove(pos);
				return c;
			}
		}
		return null;
	}

	// The position as the push channel describes it (CLOSEPOSITION and OPENPOSITION carry the same fields); null without an instrument.
	private static TlPosition PositionFromPush(Pfix.Msg m)
	{
		long pos = m.L(Pfix.PositionId);
		long ins = m.L(Pfix.TradableInstrumentId);
		if (pos == 0L || ins == 0L)
		{
			return null;
		}
		return new TlPosition
		{
			Id = pos.ToString(CultureInfo.InvariantCulture),
			InstrumentId = ins,
			Side = m.L(Pfix.OperationType) == 1L ? "sell" : "buy",
			Qty = m.D(Pfix.Amount),
			AvgPrice = m.D(Pfix.OpenPrice),
			OpenMs = m.L(Pfix.Date),
			StrategyId = m.S(Pfix.StrategyId),
			PushAt = DateTime.Now
		};
	}

	private TlPosition RemovePosition(string id)
	{
		lock (positionsLock)
		{
			TlPosition old = positions.FirstOrDefault(x => x.Id == id);
			if (old != null)
			{
				positions = positions.Where(x => x.Id != id).ToList();
			}
			return old;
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
			// Not a close of ours: the broker closed it (SL/TP, web terminal, stop-out). The work loop reports it to the
			// strategies once the position list confirms it is gone (a partial close must not be taken for a full one).
			TlPosition known = positions.FirstOrDefault(x => x.Id == id) ?? PositionFromPush(m);
			WriteToLog("Position " + id + " closed at " + Num(price) + " outside DAAS" + ((c != null && c.HasPnl) ? (", P/L " + Num(c.Pnl)) : string.Empty));
			// Only positions DAAS opened produce an event (a manual web-terminal trade is just logged above).
			if (known == null || !(IsDaasPosition(known) || m.S(Pfix.StrategyId).Length > 0))
			{
				return;
			}
			lock (closeLock)
			{
				if (!vanished.ContainsKey(id) && !FullyClosedLocked(id))
				{
					vanished[id] = new TlVanished
					{
						Pos = known,
						Pushed = true,
						PushPrice = price,
						PushPnl = (c != null && c.HasPnl) ? (c.Pnl + swap) : double.NaN,
						PushCommission = (c != null && c.HasPnl) ? -commission : 0.0
					};
				}
			}
			return;
		}
		RemovePosition(id);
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
		TlPosition np = PositionFromPush(m);
		if (np == null)
		{
			return;
		}
		if (FullyClosed(np.Id))
		{
			return;
		}
		lock (positionsLock)
		{
			// A push describes the position without its floating P/L; keep what the REST poll knows.
			TlPosition old = positions.FirstOrDefault(x => x.Id == np.Id);
			if (old != null)
			{
				np.UnrealizedPl = old.UnrealizedPl;
				if (string.IsNullOrEmpty(np.StrategyId))
				{
					np.StrategyId = old.StrategyId;
				}
				if (np.Qty <= 0.0)
				{
					np.Qty = old.Qty;
				}
				if (np.AvgPrice <= 0.0)
				{
					np.AvgPrice = old.AvgPrice;
				}
				if (np.OpenMs == 0L)
				{
					np.OpenMs = old.OpenMs;
				}
			}
			List<TlPosition> list = positions.Where(x => x.Id != np.Id).ToList();
			list.Add(np);
			positions = list;
		}
		// A fill pushed without its position id waits for exactly this message.
		TlPending[] waiting;
		lock (pending)
		{
			waiting = pending.Where(x => !x.Close && !x.Done && x.PushFilled).ToArray();
		}
		foreach (TlPending w in waiting)
		{
			TlPosition found = FindNewPosition(w);
			if (found != null)
			{
				Filled(w, found.Id, w.PushPrice, w.PushQty, "push");
			}
		}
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
