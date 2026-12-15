using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// XTB transport through a real Chrome window: XTB's web firewall refuses logins that do not come from a browser, so
// DAAS opens xStation5 in Chrome (its own profile per account, window minimized) and makes every call from inside that
// page with the page's own fetch, cookies and session, through Chrome's DevTools port on 127.0.0.1.
// Nothing hides that the browser is remote controlled: if XTB starts refusing this too, the connector stops and says so.
//   login    done by the person in the Chrome window (XTB's firewall refuses logins typed by a program); DAAS waits
//   calls    the page fetches https://ipax.xtb.com/... (gRPC-web), bodies passed as base64
//   streams  the page reads the reply stream and hands every piece to DAAS through a DevTools binding
// Chrome stays open when DAAS closes; the next start attaches to it again (DevToolsActivePort in its profile folder).
public sealed class XtbChromeTransport : IXtbTransport
{
	public string PageUrl = "https://xstation5.xtb.com/";

	public string SignonUrl = "https://xstation.xtb.com/signon/v2/";

	public string ApiUrl = "https://ipax.xtb.com/";

	// Chrome executable; empty = the usual install folders.
	public string ChromePath = string.Empty;

	// Profile folder name (one per XTB login, so cookies and the remembered device survive restarts).
	public string Profile = "default";

	public string ProfileRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "xtb-chrome");

	// Tests only: no window.
	public bool Headless;

	public Action<string> Log;

	private const string Binding = "__daasXtbEmit";

	private readonly object sync = new object();

	private Cdp cdp;

	private Process chrome;

	private int streamSeq;

	private readonly ConcurrentDictionary<string, StreamState> streams = new ConcurrentDictionary<string, StreamState>();

	// The answer to the page's own login request, read from Chrome's network events (the page is not touched).
	private sealed class LoginAnswer
	{
		public string RequestId;

		public int Status;

		public volatile bool Finished;

		public volatile bool Failed;
	}

	private volatile LoginAnswer loginAnswer;

	private sealed class StreamState
	{
		public string Id;

		public GrpcWeb.Reader Reader = new GrpcWeb.Reader();

		public Action<byte[]> OnMessage;

		public Action<string> OnEnd;

		public string Why;

		public int Ended;

		public Cdp Owner;
	}

	private void Say(string s)
	{
		try
		{
			Log?.Invoke("chrome: " + s);
		}
		catch
		{
		}
	}

	// ---------------------------------------------------------------- DevTools client

	private sealed class Cdp : IDisposable
	{
		private readonly ClientWebSocket ws = new ClientWebSocket();

		private readonly SemaphoreSlim sendLock = new SemaphoreSlim(1, 1);

		private readonly ConcurrentDictionary<int, TaskCompletionSource<JObject>> calls = new ConcurrentDictionary<int, TaskCompletionSource<JObject>>();

		private int seq;

		public volatile bool Dead;

		public string DeadWhy = string.Empty;

		public Action<JObject> OnEvent;

		public Action<string> OnDead;

		public void Open(string url)
		{
			ws.Options.KeepAliveInterval = TimeSpan.FromSeconds(15);
			using (CancellationTokenSource cts = new CancellationTokenSource(10000))
			{
				ws.ConnectAsync(new Uri(url), cts.Token).GetAwaiter().GetResult();
			}
			new Thread(ReadLoop)
			{
				IsBackground = true,
				Name = "XTB chrome devtools"
			}.Start();
		}

		private void ReadLoop()
		{
			byte[] buf = new byte[1 << 20];
			MemoryStream msg = new MemoryStream();
			string why = "closed";
			try
			{
				while (ws.State == WebSocketState.Open)
				{
					WebSocketReceiveResult r = ws.ReceiveAsync(new ArraySegment<byte>(buf), CancellationToken.None).GetAwaiter().GetResult();
					if (r.MessageType == WebSocketMessageType.Close)
					{
						why = "Chrome closed the DevTools connection";
						break;
					}
					msg.Write(buf, 0, r.Count);
					if (!r.EndOfMessage)
					{
						continue;
					}
					string text = Encoding.UTF8.GetString(msg.GetBuffer(), 0, (int)msg.Length);
					msg.SetLength(0);
					JObject j;
					try
					{
						j = JObject.Parse(text);
					}
					catch
					{
						continue;
					}
					if (j["id"] != null && calls.TryRemove(j.Value<int>("id"), out TaskCompletionSource<JObject> tcs))
					{
						tcs.TrySetResult(j);
					}
					else if (j["method"] != null)
					{
						try
						{
							OnEvent?.Invoke(j);
						}
						catch
						{
						}
					}
				}
			}
			catch (Exception ex)
			{
				why = "DevTools connection lost: " + ex.GetBaseException().Message;
			}
			Kill(why);
		}

		public void Kill(string why)
		{
			if (Dead)
			{
				return;
			}
			Dead = true;
			DeadWhy = why;
			foreach (int k in calls.Keys.ToList())
			{
				if (calls.TryRemove(k, out TaskCompletionSource<JObject> t))
				{
					t.TrySetException(new IOException(why));
				}
			}
			try
			{
				OnDead?.Invoke(why);
			}
			catch
			{
			}
		}

		// Throws IOException with sent = false when the command never reached Chrome.
		public JObject Call(string method, JObject prms, int timeoutMs, out bool sent)
		{
			sent = false;
			if (Dead)
			{
				throw new IOException(DeadWhy);
			}
			int id = Interlocked.Increment(ref seq);
			TaskCompletionSource<JObject> tcs = new TaskCompletionSource<JObject>(TaskCreationOptions.RunContinuationsAsynchronously);
			calls[id] = tcs;
			byte[] b = Encoding.UTF8.GetBytes(new JObject
			{
				["id"] = id,
				["method"] = method,
				["params"] = prms ?? new JObject()
			}.ToString(Formatting.None));
			sendLock.Wait();
			try
			{
				if (Dead)
				{
					throw new IOException(DeadWhy);
				}
				ws.SendAsync(new ArraySegment<byte>(b), WebSocketMessageType.Text, true, CancellationToken.None).GetAwaiter().GetResult();
				sent = true;
			}
			catch (Exception ex) when (!(ex is IOException))
			{
				calls.TryRemove(id, out _);
				Kill("DevTools send failed: " + ex.GetBaseException().Message);
				throw new IOException(DeadWhy);
			}
			finally
			{
				sendLock.Release();
			}
			if (!tcs.Task.Wait(timeoutMs))
			{
				calls.TryRemove(id, out _);
				throw new TimeoutException(method + ": no answer from Chrome in " + timeoutMs + " ms");
			}
			JObject r = tcs.Task.Result;
			if (r["error"] != null)
			{
				throw new InvalidOperationException(method + ": " + r["error"].Value<string>("message"));
			}
			return (JObject)r["result"] ?? new JObject();
		}

		public void Dispose()
		{
			Kill("closed");
			try
			{
				ws.Abort();
				ws.Dispose();
			}
			catch
			{
			}
		}
	}

	// ---------------------------------------------------------------- Chrome process and page

	// Where Chrome is usually installed. DAAS runs as a 32-bit process, where %ProgramFiles% is "Program Files (x86)":
	// the 64-bit folder comes from %ProgramW6432%, and Chrome's own App Paths registration is checked too.
	public static List<string> ChromeCandidates()
	{
		List<string> r = new List<string>();
		void Add(string p)
		{
			if (!string.IsNullOrWhiteSpace(p) && !r.Contains(p, StringComparer.OrdinalIgnoreCase))
			{
				r.Add(p);
			}
		}
		foreach (string root in new[] { Environment.GetEnvironmentVariable("ProgramW6432"), Environment.GetEnvironmentVariable("ProgramFiles"), Environment.GetEnvironmentVariable("ProgramFiles(x86)"), Environment.GetEnvironmentVariable("LOCALAPPDATA") })
		{
			if (!string.IsNullOrEmpty(root))
			{
				Add(Path.Combine(root, "Google", "Chrome", "Application", "chrome.exe"));
			}
		}
		foreach (Microsoft.Win32.RegistryHive hive in new[] { Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryHive.CurrentUser })
		{
			foreach (Microsoft.Win32.RegistryView view in new[] { Microsoft.Win32.RegistryView.Registry64, Microsoft.Win32.RegistryView.Registry32 })
			{
				try
				{
					using (Microsoft.Win32.RegistryKey b = Microsoft.Win32.RegistryKey.OpenBaseKey(hive, view))
					using (Microsoft.Win32.RegistryKey k = b.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\App Paths\\chrome.exe"))
					{
						Add(k?.GetValue(string.Empty) as string);
					}
				}
				catch
				{
				}
			}
		}
		return r;
	}

	public static string FindChromeExe(string configured = null)
	{
		if (!string.IsNullOrWhiteSpace(configured) && File.Exists(configured))
		{
			return configured;
		}
		return ChromeCandidates().FirstOrDefault(File.Exists);
	}

	private string FindChrome()
	{
		string p = FindChromeExe(ChromePath);
		if (p == null)
		{
			throw new IOException("Chrome not found (looked in: " + string.Join("; ", ChromeCandidates()) + ")");
		}
		return p;
	}

	private string ProfileDir()
	{
		string name = new string((Profile ?? "default").Select(ch => char.IsLetterOrDigit(ch) ? ch : '_').ToArray());
		return Path.Combine(ProfileRoot, name.Length > 0 ? name : "default");
	}

	private static string GetText(string url, int timeoutMs)
	{
		HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
		req.Timeout = timeoutMs;
		req.Proxy = null;
		using (WebResponse resp = req.GetResponse())
		using (StreamReader sr = new StreamReader(resp.GetResponseStream()))
		{
			return sr.ReadToEnd();
		}
	}

	// Port of a Chrome already running on this profile (written by Chrome itself), 0 when none answers.
	private int RunningPort()
	{
		try
		{
			string f = Path.Combine(ProfileDir(), "DevToolsActivePort");
			if (!File.Exists(f))
			{
				return 0;
			}
			int port = int.Parse(File.ReadAllLines(f)[0].Trim(), CultureInfo.InvariantCulture);
			GetText("http://127.0.0.1:" + port + "/json/version", 1500);
			return port;
		}
		catch
		{
			return 0;
		}
	}

	private int Launch()
	{
		string exe = FindChrome();
		string dir = ProfileDir();
		Directory.CreateDirectory(dir);
		try
		{
			File.Delete(Path.Combine(dir, "DevToolsActivePort"));
		}
		catch
		{
		}
		// Port 0: Chrome picks a free one and writes it to DevToolsActivePort. The background flags keep a minimized
		// window as fast as a visible one (no timer throttling of the page).
		string args = "--remote-debugging-port=0 --user-data-dir=\"" + dir + "\" --no-first-run --no-default-browser-check --disable-background-timer-throttling --disable-renderer-backgrounding --disable-backgrounding-occluded-windows " + (Headless ? "--headless=new " : "--start-minimized ") + "\"" + PageUrl + "\"";
		chrome = Process.Start(new ProcessStartInfo(exe, args)
		{
			UseShellExecute = false,
			WindowStyle = Headless ? ProcessWindowStyle.Hidden : ProcessWindowStyle.Minimized
		});
		Say("started " + exe + " (profile " + dir + ")");
		Stopwatch sw = Stopwatch.StartNew();
		while (sw.ElapsedMilliseconds < 20000)
		{
			int port = RunningPort();
			if (port > 0)
			{
				return port;
			}
			Thread.Sleep(200);
		}
		throw new IOException("Chrome started but its DevTools port did not open within 20 s (is a Chrome window already open on the profile " + dir + " without DAAS? close it)");
	}

	private string PageSocket(int port)
	{
		Uri want = new Uri(PageUrl);
		JArray list = JArray.Parse(GetText("http://127.0.0.1:" + port + "/json/list", 3000));
		foreach (JToken t in list)
		{
			if (t.Value<string>("type") == "page" && Uri.TryCreate(t.Value<string>("url") ?? string.Empty, UriKind.Absolute, out Uri u) && u.Host.Equals(want.Host, StringComparison.OrdinalIgnoreCase) && u.Port == want.Port)
			{
				return t.Value<string>("webSocketDebuggerUrl");
			}
		}
		// No xStation tab (closed by hand): open one.
		HttpWebRequest req = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:" + port + "/json/new?" + PageUrl);
		req.Method = "PUT";
		req.Proxy = null;
		req.Timeout = 5000;
		using (WebResponse resp = req.GetResponse())
		using (StreamReader sr = new StreamReader(resp.GetResponseStream()))
		{
			return JObject.Parse(sr.ReadToEnd()).Value<string>("webSocketDebuggerUrl");
		}
	}

	private const string Helper = @"(() => {
if (window.__daasXtb) return 'ok';
const S = {};
const b64 = u8 => { let s = ''; for (let i = 0; i < u8.length; i += 0x8000) s += String.fromCharCode.apply(null, u8.subarray(i, i + 0x8000)); return btoa(s); };
const raw = s => Uint8Array.from(atob(s), c => c.charCodeAt(0));
const hdr = tok => { const h = {'content-type': 'application/grpc-web+proto', 'x-grpc-web': '1', 'x-user-agent': 'connect-es/2.1.1'}; if (tok) h['authorization'] = 'Bearer ' + tok; return h; };
window.__daasXtb = {
  vis: el => !!el && el.offsetParent !== null && !el.disabled,
  find: kind => { const all = Array.from(document.querySelectorAll('input')).filter(window.__daasXtb.vis); if (kind === 'pw') return all.find(i => i.type === 'password'); if (kind === 'code') return all.find(i => i.type !== 'password' && (i.autocomplete === 'one-time-code' || /code|otp|token|pin/i.test((i.name || '') + ' ' + (i.id || '') + ' ' + (i.placeholder || '')))); return all.find(i => i.type === 'email' || i.type === 'text'); },
  state: () => { const d = window.__daasXtb; const t = (document.body ? document.body.innerText : '') || ''; const errs = Array.from(document.querySelectorAll('[role=alert], [class*=error], [class*=Error], [class*=alert]')).filter(d.vis).map(e => (e.innerText || '').trim()).filter(x => x.length > 0 && x.length < 300); return JSON.stringify({ready: document.readyState, pw: !!d.find('pw'), user: !!d.find('user'), code: !!d.find('code'), err: errs.join(' | '), blocked: /URL was rejected|You have been blocked/i.test(t) ? t.replace(/\s+/g, ' ').slice(0, 200) : ''}); },
  focus: kind => { const el = window.__daasXtb.find(kind); if (!el) return 'no'; el.focus(); el.select && el.select(); return 'ok'; },
  unary: async (url, body, tok, ms) => { const ac = new AbortController(); const t = setTimeout(() => ac.abort(), ms); try { const r = await fetch(url, {method: 'POST', credentials: 'include', headers: hdr(tok), body: raw(body), signal: ac.signal}); const ab = new Uint8Array(await r.arrayBuffer()); return JSON.stringify({http: r.status, gs: r.headers.get('grpc-status'), gm: r.headers.get('grpc-message'), b: b64(ab)}); } catch (e) { return JSON.stringify({http: 0, err: ac.signal.aborted ? 'timeout' : String(e)}); } finally { clearTimeout(t); } },
  stream: (id, url, body, tok) => { const ac = new AbortController(); S[id] = ac; (async () => { let why = 'stream ended'; try { const r = await fetch(url, {method: 'POST', credentials: 'include', headers: hdr(tok), body: raw(body), signal: ac.signal}); const gs = r.headers.get('grpc-status'); if (r.status !== 200 || (gs && gs !== '0')) { why = 'HTTP ' + r.status + (gs ? ' grpc ' + gs + ' ' + (r.headers.get('grpc-message') || '') : ''); } else { const rd = r.body.getReader(); for (;;) { const x = await rd.read(); if (x.done) break; window." + Binding + @"(JSON.stringify({id, b: b64(x.value)})); } } } catch (e) { why = ac.signal.aborted ? 'closed' : String(e); } delete S[id]; window." + Binding + @"(JSON.stringify({id, end: why})); })(); return 'ok'; },
  cancel: id => { const a = S[id]; if (a) a.abort(); return 'ok'; }
};
return 'ok'; })()";

	private Cdp Attach()
	{
		int port = RunningPort();
		if (port == 0)
		{
			port = Launch();
		}
		Cdp c = new Cdp();
		c.OnEvent = OnEvent;
		c.OnDead = why => EndAll(c, "Chrome: " + why);
		c.Open(PageSocket(port));
		c.Call("Runtime.enable", null, 5000, out _);
		c.Call("Page.enable", null, 5000, out _);
		c.Call("Runtime.addBinding", new JObject { ["name"] = Binding }, 5000, out _);
		Say("attached to the xStation page (DevTools port " + port + ")");
		return c;
	}

	private Cdp Live()
	{
		lock (sync)
		{
			if (cdp == null || cdp.Dead)
			{
				cdp?.Dispose();
				cdp = Attach();
			}
			return cdp;
		}
	}

	// Fresh page: reloaded, loaded, helper installed (cookies and the remembered device stay in the profile).
	public void Reset()
	{
		lock (sync)
		{
			Cdp c = Live();
			foreach (StreamState s in streams.Values.ToList())
			{
				End(s, "page reloaded");
			}
			c.Call("Page.navigate", new JObject { ["url"] = PageUrl }, 15000, out _);
			Stopwatch sw = Stopwatch.StartNew();
			while (sw.ElapsedMilliseconds < 30000)
			{
				Thread.Sleep(250);
				try
				{
					JObject r = c.Call("Runtime.evaluate", new JObject { ["expression"] = "document.readyState", ["returnByValue"] = true }, 3000, out _);
					if (r["result"]?.Value<string>("value") == "complete")
					{
						break;
					}
				}
				catch (TimeoutException)
				{
				}
			}
			Helper_(c);
		}
	}

	private static void Helper_(Cdp c)
	{
		JObject r = c.Call("Runtime.evaluate", new JObject { ["expression"] = Helper, ["returnByValue"] = true }, 5000, out _);
		if (r["exceptionDetails"] != null)
		{
			throw new IOException("helper script failed in the page: " + r["exceptionDetails"].ToString(Formatting.None));
		}
	}

	// Runs an async helper call in the page and returns its JSON string. sent = the call reached Chrome.
	private JObject Run(string expr, int timeoutMs, out bool sent)
	{
		Cdp c = Live();
		JObject r = c.Call("Runtime.evaluate", new JObject
		{
			["expression"] = "(window.__daasXtb ? 1 : (" + Helper + ", 1)) && " + expr,
			["awaitPromise"] = true,
			["returnByValue"] = true
		}, timeoutMs, out sent);
		if (r["exceptionDetails"] != null)
		{
			throw new IOException("page script error: " + (r["exceptionDetails"]["exception"]?.Value<string>("description") ?? r["exceptionDetails"].ToString(Formatting.None)));
		}
		return JObject.Parse(r["result"]?.Value<string>("value") ?? "{}");
	}

	private static string Js(string s)
	{
		return JsonConvert.ToString(s ?? string.Empty);
	}

	// ---------------------------------------------------------------- IXtbTransport

	// How long DAAS waits for the login done by hand in the Chrome window.
	public int ManualLoginWaitMs = 600000;

	private JObject PageState()
	{
		return Run("window.__daasXtb.state()", 5000, out _);
	}

	// Brings the Chrome window up (it starts minimized) so the login form is in front of the person.
	private void ShowWindow()
	{
		try
		{
			Cdp c = Live();
			c.Call("Page.bringToFront", null, 5000, out _);
			JObject w = c.Call("Browser.getWindowForTarget", null, 5000, out _);
			c.Call("Browser.setWindowBounds", new JObject { ["windowId"] = w["windowId"], ["bounds"] = new JObject { ["windowState"] = "normal" } }, 5000, out _);
		}
		catch
		{
		}
	}

	private void MinimizeWindow()
	{
		try
		{
			Cdp c = Live();
			JObject w = c.Call("Browser.getWindowForTarget", null, 5000, out _);
			c.Call("Browser.setWindowBounds", new JObject { ["windowId"] = w["windowId"], ["bounds"] = new JObject { ["windowState"] = "minimized" } }, 5000, out _);
		}
		catch
		{
		}
	}

	// XTB's answer to a login sent from the page, read from Chrome's network events (watching only).
	private string ReadLoginAnswer(LoginAnswer ans, out bool firewall)
	{
		firewall = false;
		string text = string.Empty;
		if (!ans.Failed)
		{
			try
			{
				JObject b = Live().Call("Network.getResponseBody", new JObject { ["requestId"] = ans.RequestId }, 5000, out _);
				text = b.Value<string>("body") ?? string.Empty;
				if (b.Value<bool?>("base64Encoded") == true)
				{
					text = Encoding.UTF8.GetString(Convert.FromBase64String(text));
				}
			}
			catch
			{
			}
		}
		try
		{
			JObject j = JObject.Parse(text);
			if (j.Value<bool?>("success") == true)
			{
				return null;
			}
			string phase = j.Value<string>("loginPhase") ?? string.Empty;
			if (System.Text.RegularExpressions.Regex.IsMatch(phase, "TWO|2FA|OTP|CODE|MFA", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
			{
				Say("XTB asks for a second login step (" + phase + "): complete it in the Chrome window");
				return null;
			}
			string why = j.Value<string>("message") ?? j.Value<string>("errorMessage") ?? j.Value<string>("error") ?? j.Value<string>("errorCode") ?? j.Value<string>("code") ?? phase;
			return why.Length > 0 ? why : "HTTP " + ans.Status;
		}
		catch
		{
		}
		string flat = System.Text.RegularExpressions.Regex.Replace(System.Text.RegularExpressions.Regex.Replace(text, "<[^>]+>", " "), "\\s+", " ").Trim();
		firewall = flat.IndexOf("rejected", StringComparison.OrdinalIgnoreCase) >= 0 || flat.IndexOf("blocked", StringComparison.OrdinalIgnoreCase) >= 0;
		return (flat.Length > 200 ? flat.Substring(0, 200) : flat) + (ans.Failed ? "request failed" : string.Empty);
	}

	// The login is done by the person, by hand, in the Chrome window: DAAS types nothing. It opens xStation, brings the
	// window up and waits until the login form is gone (two-factor codes and the like included). With the session
	// still valid in this Chrome profile there is no form and nothing to wait for.
	// Phase "SESSION" = logged in (the token comes from the session cookie). Http 403 = XTB's firewall refused it.
	public XtbLogin Login(string username, string password, string fingerprint)
	{
		try
		{
			JObject st = null;
			Stopwatch sw = Stopwatch.StartNew();
			while (sw.ElapsedMilliseconds < 15000)
			{
				st = PageState();
				if (st.Value<string>("blocked").Length > 0 || st.Value<bool>("pw"))
				{
					break;
				}
				Thread.Sleep(300);
			}
			if (st.Value<string>("blocked").Length > 0)
			{
				return new XtbLogin { Http = 403, Error = "XTB's firewall blocked the page: " + st.Value<string>("blocked") };
			}
			if (!st.Value<bool>("pw") && !st.Value<bool>("code"))
			{
				Say("no login form on the page: already logged in");
				return new XtbLogin { Http = 200, Phase = "SESSION" };
			}
			loginAnswer = null;
			Live().Call("Network.enable", null, 5000, out _);
			try
			{
				ShowWindow();
				Say("LOG IN BY HAND in the Chrome window (xStation5, " + (string.IsNullOrEmpty(username) ? "your XTB login" : username) + "): DAAS waits up to " + (ManualLoginWaitMs / 60000) + " min and types nothing");
				sw.Restart();
				string lastAnswerId = null;
				while (sw.ElapsedMilliseconds < ManualLoginWaitMs)
				{
					Thread.Sleep(500);
					LoginAnswer ans = loginAnswer;
					if (ans != null && ans.Finished && ans.RequestId != lastAnswerId)
					{
						lastAnswerId = ans.RequestId;
						string why = ReadLoginAnswer(ans, out bool firewall);
						if (firewall)
						{
							return new XtbLogin { Http = 403, Error = "XTB's firewall refused the login: " + why };
						}
						if (why != null)
						{
							Say("login refused by XTB: " + why + " (try again in the Chrome window)");
						}
					}
					st = PageState();
					if (st.Value<string>("blocked").Length > 0)
					{
						return new XtbLogin { Http = 403, Error = "XTB's firewall blocked the page: " + st.Value<string>("blocked") };
					}
					if (!st.Value<bool>("pw") && !st.Value<bool>("code"))
					{
						Say("logged in, DAAS takes over (window minimized again)");
						MinimizeWindow();
						return new XtbLogin { Http = 200, Phase = "SESSION" };
					}
				}
				return new XtbLogin { Http = 408, Error = "nobody logged in in the Chrome window within " + (ManualLoginWaitMs / 60000) + " min" };
			}
			finally
			{
				try
				{
					Live().Call("Network.disable", null, 5000, out _);
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			return new XtbLogin { Http = 0, Error = ex.GetBaseException().Message };
		}
	}

	public XtbCall Unary(string method, byte[] request, string token, int timeoutMs)
	{
		XtbCall c = new XtbCall();
		Stopwatch sw = Stopwatch.StartNew();
		bool sent = false;
		try
		{
			JObject r = Run("window.__daasXtb.unary(" + Js(ApiUrl + method) + ", " + Js(Convert.ToBase64String(GrpcWeb.Frame(request ?? new byte[0]))) + ", " + Js(token) + ", " + timeoutMs + ")", timeoutMs + 5000, out sent);
			c.Http = r.Value<int?>("http") ?? 0;
			if (c.Http == 0)
			{
				c.Error = r.Value<string>("err") ?? "no reply";
			}
			if (int.TryParse(r.Value<string>("gs") ?? string.Empty, out int g))
			{
				c.Grpc = g;
			}
			c.GrpcMessage = Uri.UnescapeDataString(r.Value<string>("gm") ?? string.Empty);
			string b = r.Value<string>("b");
			if (!string.IsNullOrEmpty(b))
			{
				byte[] body = Convert.FromBase64String(b);
				new GrpcWeb.Reader().Feed(body, body.Length, m => c.Messages.Add(m), t =>
				{
					if (t.TryGetValue("grpc-status", out string gs) && int.TryParse(gs, out int gg))
					{
						c.Grpc = gg;
					}
					if (t.TryGetValue("grpc-message", out string gm))
					{
						c.GrpcMessage = gm;
					}
				});
			}
		}
		catch (Exception ex)
		{
			c.Http = 0;
			c.Error = ex.GetBaseException().Message;
			// Not handed to Chrome at all: certainly not sent to XTB.
			c.NotSent = !sent;
		}
		c.Ms = sw.ElapsedMilliseconds;
		return c;
	}

	// HTTP version Chrome used for the XTB API (h2 for ipax.xtb.com; "http/1.1" would allow only 6 connections, and every
	// price stream holds one). Empty when unknown. From the page's own timing entries of finished calls.
	public string ApiProtocol()
	{
		try
		{
			JObject r = Run("JSON.stringify({p: (performance.getEntriesByType('resource').filter(e => e.name.indexOf(" + Js(ApiUrl) + ") === 0 && e.nextHopProtocol).map(e => e.nextHopProtocol).pop() || '')})", 5000, out _);
			return r.Value<string>("p") ?? string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	private sealed class StreamHandle : IDisposable
	{
		public XtbChromeTransport Owner;

		public StreamState State;

		public void Dispose()
		{
			Owner.Cancel(State);
		}
	}

	public IDisposable Stream(string method, byte[] request, string token, Action<byte[]> onMessage, Action<string> onEnd)
	{
		StreamState s = new StreamState
		{
			Id = "s" + Interlocked.Increment(ref streamSeq).ToString(CultureInfo.InvariantCulture),
			OnMessage = onMessage,
			OnEnd = onEnd
		};
		streams[s.Id] = s;
		try
		{
			Cdp c = Live();
			s.Owner = c;
			JObject r = c.Call("Runtime.evaluate", new JObject
			{
				["expression"] = "(window.__daasXtb ? 1 : (" + Helper + ", 1)) && window.__daasXtb.stream(" + Js(s.Id) + ", " + Js(ApiUrl + method) + ", " + Js(Convert.ToBase64String(GrpcWeb.Frame(request ?? new byte[0]))) + ", " + Js(token) + ")",
				["returnByValue"] = true
			}, 10000, out _);
			if (r["exceptionDetails"] != null)
			{
				throw new IOException("page script error starting the stream");
			}
		}
		catch (Exception ex)
		{
			ThreadPool.QueueUserWorkItem(_ => End(s, ex.GetBaseException().Message));
		}
		return new StreamHandle
		{
			Owner = this,
			State = s
		};
	}

	private void Cancel(StreamState s)
	{
		if (Interlocked.CompareExchange(ref s.Ended, 1, 0) != 0)
		{
			return;
		}
		// Closed by DAAS: no end callback (the caller asked for it).
		streams.TryRemove(s.Id, out _);
		try
		{
			Cdp c = s.Owner;
			if (c != null && !c.Dead)
			{
				c.Call("Runtime.evaluate", new JObject { ["expression"] = "window.__daasXtb && window.__daasXtb.cancel(" + Js(s.Id) + ")", ["returnByValue"] = true }, 3000, out _);
			}
		}
		catch
		{
		}
	}

	private void End(StreamState s, string why)
	{
		if (Interlocked.CompareExchange(ref s.Ended, 1, 0) != 0)
		{
			return;
		}
		streams.TryRemove(s.Id, out _);
		try
		{
			s.OnEnd?.Invoke(why);
		}
		catch
		{
		}
	}

	private void EndAll(Cdp c, string why)
	{
		foreach (StreamState s in streams.Values.ToList())
		{
			if (s.Owner == null || s.Owner == c)
			{
				End(s, why);
			}
		}
	}

	private void OnEvent(JObject e)
	{
		string m = e.Value<string>("method");
		if (m == "Runtime.bindingCalled")
		{
			JObject p = (JObject)e["params"];
			if (p?.Value<string>("name") != Binding)
			{
				return;
			}
			JObject d = JObject.Parse(p.Value<string>("payload"));
			if (!streams.TryGetValue(d.Value<string>("id") ?? string.Empty, out StreamState s) || s.Ended != 0)
			{
				return;
			}
			if (d["end"] != null)
			{
				End(s, s.Why ?? d.Value<string>("end"));
				return;
			}
			byte[] b = Convert.FromBase64String(d.Value<string>("b") ?? string.Empty);
			s.Reader.Feed(b, b.Length, s.OnMessage, t =>
			{
				t.TryGetValue("grpc-status", out string gs);
				t.TryGetValue("grpc-message", out string gm);
				s.Why = "stream closed by XTB (grpc " + (gs ?? "?") + (string.IsNullOrEmpty(gm) ? string.Empty : (" " + gm)) + ")";
			});
		}
		else if (m == "Network.responseReceived")
		{
			JObject p = (JObject)e["params"];
			string url = p?["response"]?.Value<string>("url") ?? string.Empty;
			if (url.IndexOf("signon/v2/tickets", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				loginAnswer = new LoginAnswer { RequestId = p.Value<string>("requestId"), Status = p["response"].Value<int?>("status") ?? 0 };
			}
		}
		else if (m == "Network.loadingFinished" || m == "Network.loadingFailed")
		{
			LoginAnswer a = loginAnswer;
			if (a != null && a.RequestId == e["params"]?.Value<string>("requestId"))
			{
				a.Failed = m == "Network.loadingFailed";
				a.Finished = true;
			}
		}
		else if (m == "Runtime.executionContextsCleared" || m == "Inspector.detached" || m == "Inspector.targetCrashed")
		{
			// Page reloaded, closed or crashed: every stream of it is gone.
			foreach (StreamState s in streams.Values.ToList())
			{
				End(s, m == "Runtime.executionContextsCleared" ? "xStation page reloaded" : ("Chrome: xStation page " + (m == "Inspector.targetCrashed" ? "crashed" : "closed")));
			}
			if (m != "Runtime.executionContextsCleared")
			{
				// No lock here: this runs on the DevTools reader thread, which a caller holding the lock may be waiting for.
				cdp?.Kill(m);
			}
		}
	}
}
