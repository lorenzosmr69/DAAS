using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Pepperstone platform login. The "Pepperstone platform" (WebTrader) is a white-label DXtrade 5 (uk-demo.oms.pepperstone.com,
// /wl/pst/, /dxtrade5/): once a session is open, DXtradeConnector speaks to it unchanged. What differs is the login:
// there is no DXtrade username / password, the session is opened from Pepperstone's client area (secure.pepperstone.com,
// Auth0 login on auth.pepperstone.com, then 'Launch' on the account card), which opens the platform with its own cookies.
// So, as for XTB (XtbChrome.cs on feature/xtb-connector), the login is done by the person in a real Chrome window that
// DAAS opens with its own profile and a DevTools port on 127.0.0.1; DAAS types nothing. When a platform tab is open and
// logged in, DAAS reads from it (DevTools, watching only): the csrf token of the page, the browser's user agent and the
// platform's cookies. DXtradeConnector then uses them for its own HTTP requests and websocket.
// Chrome stays open (minimized) and keeps the Pepperstone login in its profile, so a later reconnect usually needs nothing
// from the person; when the platform session has expired the window comes up again on the client area.
public sealed class PepperstoneSession
{
	public string BaseUrl = string.Empty;

	public string Csrf = string.Empty;

	public string UserAgent = string.Empty;

	public List<PepperstoneCookie> Cookies = new List<PepperstoneCookie>();

	// The platform page's own websocket (captured while the tab reloads): its address and the text frames the page sends
	// right after opening it. Empty when nothing was captured (DXtradeConnector then uses its standard address).
	public string WsUrl = string.Empty;

	public List<string> WsSent = new List<string>();

	// What the page's socket received in the capture window (count and message types), for the log.
	public string WsSeen = string.Empty;
}

public sealed class PepperstoneCookie
{
	public string Name;

	public string Value;

	public string Domain;

	public string Path;
}

public sealed class PepperstoneLogin
{
	public const string ClientArea = "https://secure.pepperstone.com/accounts/";

	public const string PlatformHostSuffix = ".oms.pepperstone.com";

	// "demo" or "live": which tab of the client area is opened for the login.
	public string AccountKind = "demo";

	// Chrome executable; empty = the usual install folders.
	public string ChromePath = string.Empty;

	// Chrome profile folder name under pepperstone-chrome\ (one per Pepperstone login).
	public string Profile = "default";

	// Platform host of the last session (e.g. uk-demo.oms.pepperstone.com): preferred when several platform tabs are open.
	public string LastHost = string.Empty;

	// How long DAAS waits for the person to log in and press Launch.
	public int ManualLoginWaitMs = 600000;

	public string ProfileRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pepperstone-chrome");

	private readonly object sync = new object();

	private Action<string> log;

	public string Describe()
	{
		return (AccountKind == "live" ? "live" : "demo") + " account, Chrome profile '" + (string.IsNullOrWhiteSpace(Profile) ? "default" : Profile.Trim()) + "'" + (LastHost.Length > 0 ? (", last platform " + LastHost) : string.Empty);
	}

	private void Say(string s)
	{
		try
		{
			log?.Invoke("Pepperstone: " + s);
		}
		catch
		{
		}
	}

	// ---------------------------------------------------------------- settings

	public void Save(RegistryKey key)
	{
		key.SetValue("PSAccountKind", AccountKind ?? "demo");
		key.SetValue("PSChromePath", ChromePath ?? string.Empty);
		key.SetValue("PSProfile", Profile ?? "default");
		key.SetValue("PSLastHost", LastHost ?? string.Empty);
	}

	public void Load(RegistryKey key)
	{
		AccountKind = key.GetValue("PSAccountKind", "demo").ToString() == "live" ? "live" : "demo";
		ChromePath = key.GetValue("PSChromePath", string.Empty).ToString();
		Profile = key.GetValue("PSProfile", "default").ToString();
		LastHost = key.GetValue("PSLastHost", string.Empty).ToString();
	}

	// ---------------------------------------------------------------- session

	// Returns a logged-in platform session. fresh = the previous one was refused: the platform tab is reloaded first.
	// Waits (up to ManualLoginWaitMs) for the person to log in and press Launch when there is no live platform tab.
	public PepperstoneSession GetSession(bool fresh, Action<string> logger)
	{
		lock (sync)
		{
			log = logger;
			int port = RunningPort();
			if (port == 0)
			{
				port = Launch();
			}
			string why;
			if (fresh)
			{
				ReloadPlatformTabs(port);
			}
			PepperstoneSession s = TryRead(port, out why);
			if (s != null)
			{
				return s;
			}
			Say("no logged-in platform tab (" + why + "): log in in the Chrome window and press 'Launch' on the Pepperstone platform account; DAAS waits up to " + (ManualLoginWaitMs / 60000) + " min");
			ShowClientArea(port);
			Stopwatch sw = Stopwatch.StartNew();
			string lastWhy = why;
			while (sw.ElapsedMilliseconds < ManualLoginWaitMs)
			{
				Thread.Sleep(2000);
				if (RunningPort() != port)
				{
					throw new IOException("the Chrome window was closed before the platform was opened");
				}
				s = TryRead(port, out why);
				if (s != null)
				{
					Say("platform session found on " + LastHost);
					return s;
				}
				if (why != lastWhy)
				{
					Say(why);
					lastWhy = why;
				}
			}
			throw new TimeoutException("no Pepperstone platform session after " + (ManualLoginWaitMs / 60000) + " min (log in in the Chrome window and press 'Launch' on the account)");
		}
	}

	// Reads the session from a platform tab, null (with the reason) when none is logged in.
	private PepperstoneSession TryRead(int port, out string why)
	{
		List<JObject> tabs = PlatformTabs(port);
		if (tabs.Count == 0)
		{
			why = "no platform tab open";
			return null;
		}
		why = "the platform tab is not logged in";
		foreach (JObject t in tabs)
		{
			try
			{
				using (Cdp c = new Cdp())
				{
					c.Open(t.Value<string>("webSocketDebuggerUrl"));
					JObject r = c.Call("Runtime.evaluate", new JObject
					{
						["expression"] = StateScript,
						["awaitPromise"] = true,
						["returnByValue"] = true
					}, 15000);
					JObject st = JObject.Parse(r["result"]?.Value<string>("value") ?? "{}");
					if (st.Value<bool?>("ok") != true)
					{
						why = "platform tab " + st.Value<string>("origin") + ": " + st.Value<string>("why");
						continue;
					}
					string origin = st.Value<string>("origin");
					CapturedWs cap = CaptureWebSocket(c, origin);
					if (cap.Reloaded)
					{
						// The csrf token is read again from the reloaded page.
						JObject r2 = c.Call("Runtime.evaluate", new JObject
						{
							["expression"] = StateScript,
							["awaitPromise"] = true,
							["returnByValue"] = true
						}, 15000);
						JObject st2 = JObject.Parse(r2["result"]?.Value<string>("value") ?? "{}");
						if (st2.Value<bool?>("ok") == true)
						{
							st = st2;
						}
					}
					JObject ck = c.Call("Network.getCookies", new JObject { ["urls"] = new JArray(origin + "/") }, 10000);
					PepperstoneSession s = new PepperstoneSession
					{
						BaseUrl = origin,
						Csrf = st.Value<string>("csrf"),
						UserAgent = st.Value<string>("ua"),
						WsUrl = cap.Url,
						WsSent = cap.Sent,
						WsSeen = cap.Seen
					};
					foreach (JToken k in (ck["cookies"] as JArray) ?? new JArray())
					{
						s.Cookies.Add(new PepperstoneCookie
						{
							Name = k.Value<string>("name"),
							Value = k.Value<string>("value"),
							Domain = k.Value<string>("domain"),
							Path = k.Value<string>("path")
						});
					}
					if (s.Cookies.Count == 0)
					{
						why = "platform tab " + origin + " has no cookies";
						continue;
					}
					LastHost = new Uri(origin).Host;
					Minimize(c);
					return s;
				}
			}
			catch (Exception ex)
			{
				why = "platform tab not readable: " + ex.GetBaseException().Message;
			}
		}
		return null;
	}

	private sealed class CapturedWs
	{
		public bool Reloaded;

		public string Url = string.Empty;

		public List<string> Sent = new List<string>();

		public string Seen = string.Empty;
	}

	// Reloads the platform tab with DevTools network events on and records the websocket the page opens to its own
	// host, the text frames it sends in the first seconds and what it receives (watching only, nothing is changed).
	private CapturedWs CaptureWebSocket(Cdp c, string origin)
	{
		CapturedWs cap = new CapturedWs();
		string host = new Uri(origin).Host;
		object gate = new object();
		string wsId = null;
		DateTime openedUtc = DateTime.MinValue;
		int received = 0;
		Dictionary<string, int> types = new Dictionary<string, int>(StringComparer.Ordinal);
		c.OnEvent = delegate(JObject e)
		{
			string m = e.Value<string>("method");
			JObject p = e["params"] as JObject;
			if (p == null)
			{
				return;
			}
			lock (gate)
			{
				if (m == "Network.webSocketCreated")
				{
					string u = p.Value<string>("url") ?? string.Empty;
					if (wsId == null && Uri.TryCreate(u, UriKind.Absolute, out Uri uu) && uu.Host.Equals(host, StringComparison.OrdinalIgnoreCase))
					{
						wsId = p.Value<string>("requestId");
						cap.Url = u;
						openedUtc = DateTime.UtcNow;
					}
				}
				else if (wsId != null && p.Value<string>("requestId") == wsId)
				{
					JToken resp = p["response"];
					string data = resp?.Value<string>("payloadData") ?? string.Empty;
					bool text = resp?.Value<int?>("opcode") == 1;
					if (m == "Network.webSocketFrameSent" && text && cap.Sent.Count < 20 && (DateTime.UtcNow - openedUtc).TotalSeconds < 8.0)
					{
						cap.Sent.Add(data);
					}
					else if (m == "Network.webSocketFrameReceived")
					{
						received++;
						foreach (System.Text.RegularExpressions.Match t in System.Text.RegularExpressions.Regex.Matches(data, "\"type\"\\s*:\\s*\"([A-Za-z_]+)\""))
						{
							types.TryGetValue(t.Groups[1].Value, out int n);
							types[t.Groups[1].Value] = n + 1;
						}
					}
				}
			}
		};
		try
		{
			c.Call("Network.enable", null, 5000);
			c.Call("Page.reload", new JObject { ["ignoreCache"] = false }, 10000);
			cap.Reloaded = true;
			Stopwatch sw = Stopwatch.StartNew();
			while (sw.ElapsedMilliseconds < 20000)
			{
				Thread.Sleep(250);
				lock (gate)
				{
					if (wsId != null && (DateTime.UtcNow - openedUtc).TotalSeconds >= 8.0)
					{
						break;
					}
				}
			}
			lock (gate)
			{
				cap.Seen = wsId == null ? "the page opened no websocket to " + host + " within 20 s" : (received + " frames received in 8 s" + (types.Count > 0 ? ": " + string.Join(", ", types.Select(kv => kv.Key + " x" + kv.Value)) : string.Empty));
			}
			// Let the reloaded page finish.
			while (sw.ElapsedMilliseconds < 25000)
			{
				JObject r = c.Call("Runtime.evaluate", new JObject { ["expression"] = "document.readyState", ["returnByValue"] = true }, 3000);
				if (r["result"]?.Value<string>("value") == "complete")
				{
					break;
				}
				Thread.Sleep(250);
			}
		}
		catch (Exception ex)
		{
			cap.Seen = "websocket capture failed: " + ex.GetBaseException().Message;
		}
		finally
		{
			c.OnEvent = null;
			try
			{
				c.Call("Network.disable", null, 3000);
			}
			catch
			{
			}
		}
		return cap;
	}

	// Run in the platform page: logged in = it has the csrf meta and /api/auth/status answers 200 (read-only call).
	private const string StateScript = @"(async () => {
const m = document.querySelector('meta[name=csrf]');
const o = location.origin;
if (document.readyState !== 'complete') return JSON.stringify({ok: false, origin: o, why: 'still loading'});
if (!m || !m.content) return JSON.stringify({ok: false, origin: o, why: 'no csrf token on the page (login page?)'});
try {
  const r = await fetch('/api/auth/status', {credentials: 'include', headers: {'x-csrf-token': m.content, 'x-requested-with': 'XMLHttpRequest'}});
  if (r.status !== 200) return JSON.stringify({ok: false, origin: o, why: 'session status HTTP ' + r.status});
  return JSON.stringify({ok: true, origin: o, csrf: m.content, ua: navigator.userAgent});
} catch (e) { return JSON.stringify({ok: false, origin: o, why: String(e)}); }
})()";

	// ---------------------------------------------------------------- Chrome process and tabs

	private string ProfileDir()
	{
		string name = new string((Profile ?? "default").Trim().Select(ch => char.IsLetterOrDigit(ch) ? ch : '_').ToArray());
		return Path.Combine(ProfileRoot, name.Length > 0 ? name : "default");
	}

	private string StartUrl => ClientArea + (AccountKind == "live" ? "live" : "demo");

	private static string GetText(string url, int timeoutMs, string method = "GET")
	{
		HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
		req.Method = method;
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
		foreach (RegistryHive hive in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser })
		{
			foreach (RegistryView view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
			{
				try
				{
					using (RegistryKey b = RegistryKey.OpenBaseKey(hive, view))
					using (RegistryKey k = b.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\App Paths\\chrome.exe"))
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

	private int Launch()
	{
		string exe = (!string.IsNullOrWhiteSpace(ChromePath) && File.Exists(ChromePath)) ? ChromePath : ChromeCandidates().FirstOrDefault(File.Exists);
		if (exe == null)
		{
			throw new IOException("Chrome not found (looked in: " + string.Join("; ", ChromeCandidates()) + ")");
		}
		string dir = ProfileDir();
		Directory.CreateDirectory(dir);
		try
		{
			File.Delete(Path.Combine(dir, "DevToolsActivePort"));
		}
		catch
		{
		}
		// Port 0: Chrome picks a free one and writes it to DevToolsActivePort. The background flags keep the minimized
		// platform tab as alive as a visible one.
		string args = "--remote-debugging-port=0 --user-data-dir=\"" + dir + "\" --no-first-run --no-default-browser-check --disable-background-timer-throttling --disable-renderer-backgrounding --disable-backgrounding-occluded-windows \"" + StartUrl + "\"";
		Process.Start(new ProcessStartInfo(exe, args)
		{
			UseShellExecute = false
		});
		Say("started Chrome (profile " + dir + ")");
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

	private List<JObject> Pages(int port)
	{
		return JArray.Parse(GetText("http://127.0.0.1:" + port + "/json/list", 3000)).OfType<JObject>().Where(t => t.Value<string>("type") == "page").ToList();
	}

	private static string HostOf(JObject t)
	{
		return Uri.TryCreate(t.Value<string>("url") ?? string.Empty, UriKind.Absolute, out Uri u) ? u.Host : string.Empty;
	}

	// Tabs on a Pepperstone platform host, the last used host first.
	private List<JObject> PlatformTabs(int port)
	{
		return Pages(port).Where(t => HostOf(t).EndsWith(PlatformHostSuffix, StringComparison.OrdinalIgnoreCase)).OrderBy(t => HostOf(t).Equals(LastHost, StringComparison.OrdinalIgnoreCase) ? 0 : 1).ToList();
	}

	private void ReloadPlatformTabs(int port)
	{
		foreach (JObject t in PlatformTabs(port))
		{
			try
			{
				using (Cdp c = new Cdp())
				{
					c.Open(t.Value<string>("webSocketDebuggerUrl"));
					c.Call("Page.reload", new JObject { ["ignoreCache"] = false }, 10000);
				}
				Say("platform tab reloaded (" + HostOf(t) + ")");
			}
			catch (Exception ex)
			{
				Say("platform tab reload failed: " + ex.GetBaseException().Message);
			}
		}
		Thread.Sleep(6000);
	}

	// Brings the client area to the front (opening it when its tab was closed) so the person can log in and press Launch.
	private void ShowClientArea(int port)
	{
		try
		{
			JObject tab = Pages(port).FirstOrDefault(t => HostOf(t).EndsWith("pepperstone.com", StringComparison.OrdinalIgnoreCase) && !HostOf(t).EndsWith(PlatformHostSuffix, StringComparison.OrdinalIgnoreCase));
			if (tab == null)
			{
				tab = JObject.Parse(GetText("http://127.0.0.1:" + port + "/json/new?" + StartUrl, 5000, "PUT"));
			}
			using (Cdp c = new Cdp())
			{
				c.Open(tab.Value<string>("webSocketDebuggerUrl"));
				c.Call("Page.bringToFront", null, 5000);
				JObject w = c.Call("Browser.getWindowForTarget", null, 5000);
				c.Call("Browser.setWindowBounds", new JObject { ["windowId"] = w["windowId"], ["bounds"] = new JObject { ["windowState"] = "normal" } }, 5000);
			}
		}
		catch (Exception ex)
		{
			Say("could not bring the Chrome window up: " + ex.GetBaseException().Message);
		}
	}

	private static void Minimize(Cdp c)
	{
		try
		{
			JObject w = c.Call("Browser.getWindowForTarget", null, 5000);
			c.Call("Browser.setWindowBounds", new JObject { ["windowId"] = w["windowId"], ["bounds"] = new JObject { ["windowState"] = "minimized" } }, 5000);
		}
		catch
		{
		}
	}

	// ---------------------------------------------------------------- DevTools client (one page, short-lived)

	private sealed class Cdp : IDisposable
	{
		private readonly ClientWebSocket ws = new ClientWebSocket();

		private readonly ConcurrentDictionary<int, TaskCompletionSource<JObject>> calls = new ConcurrentDictionary<int, TaskCompletionSource<JObject>>();

		private readonly SemaphoreSlim sendLock = new SemaphoreSlim(1, 1);

		private int seq;

		private volatile string dead;

		// DevTools events (messages without an id); called on the reader thread.
		public volatile Action<JObject> OnEvent;

		public void Open(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new IOException("the tab has no DevTools address (another DevTools window attached to it?)");
			}
			using (CancellationTokenSource cts = new CancellationTokenSource(10000))
			{
				ws.ConnectAsync(new Uri(url), cts.Token).GetAwaiter().GetResult();
			}
			new Thread(ReadLoop)
			{
				IsBackground = true,
				Name = "Pepperstone chrome devtools"
			}.Start();
		}

		private void ReadLoop()
		{
			byte[] buf = new byte[1 << 16];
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
					try
					{
						JObject j = JObject.Parse(text);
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
					catch (JsonException)
					{
					}
				}
			}
			catch (Exception ex)
			{
				why = "DevTools connection lost: " + ex.GetBaseException().Message;
			}
			dead = why;
			foreach (int k in calls.Keys.ToList())
			{
				if (calls.TryRemove(k, out TaskCompletionSource<JObject> t))
				{
					t.TrySetException(new IOException(why));
				}
			}
		}

		public JObject Call(string method, JObject prms, int timeoutMs)
		{
			if (dead != null)
			{
				throw new IOException(dead);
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
				ws.SendAsync(new ArraySegment<byte>(b), WebSocketMessageType.Text, true, CancellationToken.None).GetAwaiter().GetResult();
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
}
