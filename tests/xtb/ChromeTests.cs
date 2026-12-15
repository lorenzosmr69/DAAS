using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using FXCommonObjects;
using Newtonsoft.Json.Linq;

// The Chrome transport (src/XtbChrome.cs) with a real Chrome (headless, own temporary profile) against a local web
// server on 127.0.0.1 that plays xStation5: the page, the signon and the gRPC-web calls and streams, answered by the
// same FakeXtb as the other cases. Skipped (not failed) when Chrome is not installed.
internal static partial class XtbTest
{
	// Minimal HTTP/1.1 server: one request per connection, streams as chunked replies.
	private sealed class MiniXstation : IDisposable
	{
		private readonly TcpListener listener = new TcpListener(IPAddress.Loopback, 0);

		private readonly FakeXtb fake;

		public readonly ConcurrentQueue<string> LoginBodies = new ConcurrentQueue<string>();

		public string Root;

		// The firewall's refusal page instead of xStation.
		public volatile bool BlockPage;

		// The firewall's refusal as the answer to the login request.
		public volatile bool BlockSignon;

		// A person logs in on the page (fills the form and sends it) a moment after it opens; false = nobody does.
		public volatile bool Human = true;

		private volatile bool stop;

		private string LoginPage => LoginPageBase.Replace("HUMAN", Human ? "true" : "false");

		private const string LoginPageBase = "<html><head><title>fake xStation</title></head><body><div id=root><form id=f><div class=field-error-holder><label>EMAIL</label><input type=email id=u placeholder=Email><label>PASSWORD</label><input type=password id=p></div><button type=submit>Login</button><div class=error id=e style=display:none></div></form></div>"
			+ "<script>document.getElementById('f').onsubmit = ev => { ev.preventDefault(); const x = new XMLHttpRequest(); x.open('POST', '/signon/v2/tickets'); x.setRequestHeader('Content-Type', 'application/json');"
			+ " x.onload = () => { let j = {}; try { j = JSON.parse(x.responseText); } catch (e) {}"
			+ " if (j.success) { document.getElementById('root').innerHTML = '<div id=app>platform</div>'; }"
			+ " else if (j.loginPhase === 'TWO_FACTOR_REQUIRED') { document.getElementById('root').innerHTML = '<form><input type=text name=code autocomplete=one-time-code></form>'; if (HUMAN) setTimeout(() => { document.getElementById('root').innerHTML = '<div id=app>platform</div>'; }, 800); }"
			+ " else { const e = document.getElementById('e'); e.style.display = 'block'; e.textContent = j.message || 'Invalid login or password'; } };"
			+ " x.send(JSON.stringify({username: document.getElementById('u').value, password: document.getElementById('p').value, fingerprint: 'page', rememberMe: false})); };"
			+ " if (HUMAN) setTimeout(() => { document.getElementById('u').value = 'user@example.com'; document.getElementById('p').value = 'p@ss'; document.getElementById('f').requestSubmit(); }, 1500);</script></body></html>";

		public MiniXstation(FakeXtb fake)
		{
			this.fake = fake;
			listener.Start();
			Root = "http://127.0.0.1:" + ((IPEndPoint)listener.LocalEndpoint).Port + "/";
			new Thread(Accept)
			{
				IsBackground = true
			}.Start();
		}

		private void Accept()
		{
			while (!stop)
			{
				try
				{
					TcpClient c = listener.AcceptTcpClient();
					new Thread(() => Serve(c))
					{
						IsBackground = true
					}.Start();
				}
				catch
				{
				}
			}
		}

		private static string ReadLine(Stream s)
		{
			StringBuilder sb = new StringBuilder();
			int b;
			while ((b = s.ReadByte()) >= 0)
			{
				if (b == '\n')
				{
					break;
				}
				if (b != '\r')
				{
					sb.Append((char)b);
				}
			}
			return sb.ToString();
		}

		private void Serve(TcpClient c)
		{
			using (c)
			{
				NetworkStream s = c.GetStream();
				try
				{
					string first = ReadLine(s);
					if (first.Length == 0)
					{
						return;
					}
					string[] parts = first.Split(' ');
					string path = parts[1];
					Dictionary<string, string> h = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					for (string line = ReadLine(s); line.Length > 0; line = ReadLine(s))
					{
						int i = line.IndexOf(':');
						if (i > 0)
						{
							h[line.Substring(0, i).Trim()] = line.Substring(i + 1).Trim();
						}
					}
					byte[] body = new byte[h.TryGetValue("Content-Length", out string cl) ? int.Parse(cl) : 0];
					for (int got = 0; got < body.Length;)
					{
						int n = s.Read(body, got, body.Length - got);
						if (n <= 0)
						{
							return;
						}
						got += n;
					}
					bool session = h.TryGetValue("Cookie", out string ck) && ck.Contains("XSESS=ok");
					if (parts[0] == "GET")
					{
						string page = BlockPage ? "<html><body>The requested URL was rejected. Please consult with your administrator.</body></html>" : (session ? "<html><body><div id=app>platform</div></body></html>" : LoginPage);
						Reply(s, path == "/" ? 200 : 404, "text/html", Encoding.UTF8.GetBytes(page));
						return;
					}
					if (path.StartsWith("/signon/v2/tickets"))
					{
						LoginBodies.Enqueue(Encoding.UTF8.GetString(body));
						if (BlockSignon)
						{
							Reply(s, 200, "text/html", Encoding.UTF8.GetBytes("<html><head><title>Request Rejected</title></head><body>The requested URL was rejected. Please consult with your administrator.<br><br>Your support ID is: 123</body></html>"));
							return;
						}
						XtbLogin l = fake.Login(null, null, null);
						bool ok = l.Http < 400 && l.Ticket.Length > 0 && l.Phase == "TGT_CREATED";
						JObject j = new JObject { ["success"] = ok, ["loginPhase"] = l.Phase, ["ticket"] = l.Ticket };
						if (!ok && l.Phase != "TWO_FACTOR_REQUIRED")
						{
							j["message"] = "Invalid login or password";
						}
						Reply(s, l.Http, "application/json", Encoding.UTF8.GetBytes(j.ToString()), ok ? "Set-Cookie: XSESS=ok; Path=/\r\n" : string.Empty);
						return;
					}
					if (path.StartsWith("/api/"))
					{
						string method = path.Substring(5);
						byte[] payload = body.Skip(5).ToArray();
						string token = h.TryGetValue("authorization", out string a) && a.StartsWith("Bearer ") ? a.Substring(7) : null;
						if (method == XtbConnector.MQuotes || method == XtbConnector.MPositions)
						{
							ServeStream(s, method, payload, token);
							return;
						}
						if (method == XtbConnector.MAuth && !PbMsg.Parse(payload).Has(1) && !session)
						{
							// Token from the session cookie only: no cookie, no token.
							XtbCall na = new XtbCall { Http = 200, Grpc = 0, Messages = new List<byte[]> { new PbWriter().Msg(2, new PbWriter().Int(1, 1).Str(2, "no session cookie")).ToArray() } };
							SendCall(s, na);
							return;
						}
						XtbCall r = fake.Unary(method, payload, token, 15000);
						if (r.Http == 0)
						{
							// A reply that never comes back.
							return;
						}
						SendCall(s, r);
					}
				}
				catch
				{
				}
			}
		}

		private static void SendCall(Stream s, XtbCall r)
		{
			MemoryStream ms = new MemoryStream();
			foreach (byte[] m in r.Messages)
			{
				byte[] f = GrpcWeb.Frame(m);
				ms.Write(f, 0, f.Length);
			}
			byte[] tr = GrpcWeb.Frame(Encoding.ASCII.GetBytes("grpc-status:" + Math.Max(0, r.Grpc) + "\r\ngrpc-message:" + Uri.EscapeDataString(r.GrpcMessage ?? string.Empty) + "\r\n"));
			tr[0] = 0x80;
			ms.Write(tr, 0, tr.Length);
			Reply(s, r.Http, "application/grpc-web+proto", ms.ToArray());
		}

		private static void Reply(Stream s, int code, string type, byte[] body, string extraHeaders = "")
		{
			byte[] head = Encoding.ASCII.GetBytes("HTTP/1.1 " + code + " X\r\nContent-Type: " + type + "\r\nContent-Length: " + body.Length + "\r\n" + extraHeaders + "Connection: close\r\n\r\n");
			s.Write(head, 0, head.Length);
			s.Write(body, 0, body.Length);
			s.Flush();
		}

		private void ServeStream(NetworkStream s, string method, byte[] payload, string token)
		{
			object w = new object();
			ManualResetEvent done = new ManualResetEvent(false);
			bool broken = false;
			void Chunk(byte[] b)
			{
				lock (w)
				{
					if (broken)
					{
						return;
					}
					try
					{
						byte[] head = Encoding.ASCII.GetBytes(b.Length.ToString("x") + "\r\n");
						s.Write(head, 0, head.Length);
						s.Write(b, 0, b.Length);
						s.Write(new byte[] { 13, 10 }, 0, 2);
						s.Flush();
					}
					catch
					{
						broken = true;
						done.Set();
					}
				}
			}
			byte[] start = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: application/grpc-web+proto\r\nTransfer-Encoding: chunked\r\nConnection: close\r\n\r\n");
			s.Write(start, 0, start.Length);
			s.Flush();
			IDisposable fs = fake.Stream(method, payload, token, m => Chunk(GrpcWeb.Frame(m)), why =>
			{
				byte[] tr = GrpcWeb.Frame(Encoding.ASCII.GetBytes("grpc-status:14\r\ngrpc-message:" + Uri.EscapeDataString(why) + "\r\n"));
				tr[0] = 0x80;
				Chunk(tr);
				lock (w)
				{
					try
					{
						s.Write(Encoding.ASCII.GetBytes("0\r\n\r\n"), 0, 5);
					}
					catch
					{
					}
					broken = true;
				}
				done.Set();
			});
			// Notice a client that went away (stream cancelled, Chrome closed): a read returns 0.
			new Thread((ThreadStart)delegate
			{
				try
				{
					while (s.Read(new byte[1], 0, 1) > 0)
					{
					}
				}
				catch
				{
				}
				done.Set();
			})
			{
				IsBackground = true
			}.Start();
			done.WaitOne();
			fs.Dispose();
		}

		public void Dispose()
		{
			stop = true;
			listener.Stop();
		}
	}

	private static string ChromeExe()
	{
		return XtbChromeTransport.FindChromeExe();
	}

	private static XtbChromeTransport ChromeFor(MiniXstation srv, string profileRoot)
	{
		return new XtbChromeTransport
		{
			PageUrl = srv.Root,
			SignonUrl = srv.Root + "signon/v2/",
			ApiUrl = srv.Root + "api/",
			Headless = true,
			ProfileRoot = profileRoot
		};
	}

	private static void KillChrome(XtbChromeTransport t)
	{
		Process p = (Process)typeof(XtbChromeTransport).GetField("chrome", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(t);
		try
		{
			// The whole process tree: the browser and its renderers.
			Process.Start(new ProcessStartInfo("taskkill", "/F /T /PID " + p.Id) { UseShellExecute = false, CreateNoWindow = true }).WaitForExit();
		}
		catch
		{
		}
	}

	private static void ChromeCases()
	{
		Console.Error.WriteLine("21a. Chrome found where DAAS (32-bit) looks");
		{
			string w64 = Environment.GetEnvironmentVariable("ProgramW6432");
			List<string> cands = XtbChromeTransport.ChromeCandidates();
			Check(string.IsNullOrEmpty(w64) || cands.Contains(Path.Combine(w64, "Google", "Chrome", "Application", "chrome.exe")), "64-bit Program Files searched also from a 32-bit process (%ProgramW6432%)");
			string exe = ChromeExe();
			Check(exe == null || File.Exists(exe), "found path exists (" + (exe ?? "none") + ")");
		}
		if (ChromeExe() == null)
		{
			Console.Error.WriteLine("21-24. Chrome transport: SKIPPED (Chrome not installed)");
			return;
		}
		string profiles = Path.Combine(Path.GetTempPath(), "daas-xtb-chrome-test-" + Guid.NewGuid().ToString("N").Substring(0, 8));
		List<XtbChromeTransport> started = new List<XtbChromeTransport>();
		try
		{
			Console.Error.WriteLine("21. Chrome transport: page, login, calls and streams made by the page");
			{
				FakeXtb f = new FakeXtb();
				using (MiniXstation srv = new MiniXstation(f))
				{
					XtbChromeTransport t = ChromeFor(srv, profiles);
					t.Profile = "t21";
					started.Add(t);
					t.Reset();
					XtbLogin l = t.Login("user@example.com", "p@ss", "ab12");
					Check(l.Http == 200 && l.Phase == "SESSION", "logged in by the person on the page, DAAS waited (" + l.Http + " " + l.Phase + " " + l.Error + ")");
					srv.LoginBodies.TryPeek(out string lb);
					Check(lb != null && JObject.Parse(lb).Value<string>("username") == "user@example.com" && srv.LoginBodies.Count == 1, "one login, sent by the page");
					t.Reset();
					XtbLogin again = t.Login("user@example.com", "p@ss", "ab12");
					Check(again.Phase == "SESSION" && srv.LoginBodies.Count == 1, "page reloaded with the session cookie: already logged in, form not sent again");
					XtbCall c = t.Unary(XtbConnector.MSearch, new PbWriter().Str(1, "US100").ToArray(), "jwt-x", 5000);
					Check(c.Ok && c.First?.Msg(1)?.Msgs(1).Any(i => i.Str(2) == "US100") == true && f.LastToken == "jwt-x", "unary call: reply decoded, Bearer token sent");
					List<PbMsg> got = new List<PbMsg>();
					string ended = null;
					IDisposable h = t.Stream(XtbConnector.MQuotes, new PbWriter().Int(2, 4128).ToArray(), "jwt-x", b => { lock (got) got.Add(PbMsg.Parse(b)); }, why => ended = why);
					Check(WaitFor(() => f.Quotes(4128) != null), "stream opened by the page");
					f.Quote(4128, 26285.5, 26287.0);
					f.Quote(4128, 26285.6, 26287.1);
					Check(WaitFor(() => { lock (got) return got.Count == 2; }), "two stream messages received, in pieces as they come");
					h.Dispose();
					Thread.Sleep(300);
					Check(ended == null, "stream closed by DAAS: no end callback");
					IDisposable h2 = t.Stream(XtbConnector.MQuotes, new PbWriter().Int(2, 4129).ToArray(), "jwt-x", b => { }, why => ended = why);
					WaitFor(() => f.Quotes(4129) != null);
					f.Quotes(4129).End("server shutdown");
					Check(WaitFor(() => ended != null) && ended.Contains("server shutdown"), "stream ended by the server: end callback with the reason (" + ended + ")");
				}
			}

			Console.Error.WriteLine("22. Chrome transport: login by hand: refused, firewall, second step, nobody there");
			{
				FakeXtb f = new FakeXtb { LoginResult = new XtbLogin { Http = 403 } };
				using (MiniXstation srv = new MiniXstation(f))
				{
					XtbChromeTransport t = ChromeFor(srv, profiles);
					t.Profile = "t22";
					started.Add(t);
					List<string> said = new List<string>();
					t.Log = x => { lock (said) said.Add(x); };
					Func<string, bool> saidIt = x => { lock (said) return said.Any(y => y.Contains(x)); };
					t.ManualLoginWaitMs = 3000;
					t.Reset();
					XtbLogin l = t.Login("user@example.com", null, null);
					Check(saidIt("LOG IN BY HAND"), "log asks to log in by hand in the Chrome window");
					Check(saidIt("login refused by XTB: Invalid login or password"), "a refused login is logged with XTB's reason, and DAAS keeps waiting");
					Check(l.Http == 408 && l.Error.Contains("nobody logged in"), "no successful login within the wait: reported (" + l.Http + " " + l.Error + ")");
					XtbCall c = t.Unary("pl.xtb.unknown/Nope", new byte[0], "jwt-x", 5000);
					Check(c.Http == 404 && !c.Ok, "unknown call: HTTP 404, not OK");
					srv.BlockPage = true;
					t.Reset();
					l = t.Login("user@example.com", null, null);
					Check(l.Http == 403 && l.Error.Contains("firewall") && l.Error.Contains("URL was rejected"), "firewall page instead of xStation: reported at once");
					srv.BlockPage = false;
					srv.BlockSignon = true;
					t.Reset();
					l = t.Login("user@example.com", null, null);
					Check(l.Http == 403 && l.Error.Contains("firewall refused the login"), "firewall answer to the login: reported at once (" + l.Error + ")");
					srv.BlockSignon = false;
					f.LoginResult = new XtbLogin { Http = 201, Phase = "TWO_FACTOR_REQUIRED" };
					t.ManualLoginWaitMs = 8000;
					t.Reset();
					l = t.Login("user@example.com", null, null);
					Check(l.Phase == "SESSION", "second step (code) done by the person: logged in");
					srv.Human = false;
					f.LoginResult = new XtbLogin { Http = 201, Phase = "TGT_CREATED", Ticket = "TGT-1-test" };
					t.ManualLoginWaitMs = 1500;
					t.Reset();
					l = t.Login("user@example.com", null, null);
					Check(l.Http == 408 && srv.LoginBodies.Count == 3, "nobody at the window: nothing sent by DAAS, reported after the wait");
				}
			}

			Console.Error.WriteLine("22b. firewall refusal: the connector stops and does not retry on its own");
			{
				FakeXtb f = new FakeXtb();
				using (MiniXstation srv = new MiniXstation(f))
				{
					srv.BlockSignon = true;
					XtbChromeTransport t = ChromeFor(srv, profiles);
					started.Add(t);
					XtbConnector c = NewConnectorWith(t, new ConcurrentQueue<FXOrder>(), twoSymbols: true);
					c.Connect();
					Check(WaitFor(() => c.Status == ConnectionStatus.BROKEN && Log(c, "NOT retried"), 30000), "BROKEN, log says it is not retried");
					Thread.Sleep(1500);
					int tries;
					lock (c.ConnectionLog)
					{
						tries = c.ConnectionLog.Count(x => x.Contains("Connecting to XTB"));
					}
					Check(tries == 1 && Log(c, "Not reconnecting") && srv.LoginBodies.Count == 1, "one login attempt only (" + tries + ")");
					c.Disconnect();
				}
			}

			Console.Error.WriteLine("23. connector over Chrome: connect, open, close, market closed");
			{
				FakeXtb f = new FakeXtb();
				using (MiniXstation srv = new MiniXstation(f))
				{
					XtbChromeTransport t = ChromeFor(srv, profiles);
					started.Add(t);
					ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
					// Two symbols: the local test server speaks HTTP/1.1 (6 connections per site in Chrome); XTB serves HTTP/2.
					XtbConnector c = NewConnectorWith(t, ev, twoSymbols: true);
					c.Connect();
					Check(WaitFor(() => c.IsConnected, 30000), "connected through Chrome");
					Check(WaitFor(() => Log(c, "XTB API over http/1.1, 3 streams open")) && !Log(c, "WARNING: over HTTP/1.1"), "protocol logged, no warning with 3 streams");
					Check(WaitFor(() => f.Quotes(4128) != null && f.Positionsstream() != null), "price and position streams open");
					f.Quote(4128, 26285.5, 26287.0);
					Check(WaitFor(() => c.GetSymbolByName("US100").double_4 == 26285.5), "price reaches DAAS");
					c.SendOrder(Order("US100", ordSide.BUY, 0.01));
					FXOrder fill = Next(ev, 8000);
					Check(fill != null && fill.Status == ordStatus.FILLED && fill.FillPrice == 26289.7, "open FILLED");
					FXOrder cl = Order("US100", ordSide.SELL, 0.01);
					cl.ExchangeOrderId = fill?.PositionId;
					c.CloseOrder(cl);
					FXOrder done = Next(ev, 8000);
					Check(done != null && done.Status == ordStatus.FILLED && done.PositionId == fill?.PositionId, "close FILLED");
					f.Quote(4128, 26285.5, 26287.0, disabledReason: 4);
					Check(WaitFor(() => c.TradingBlocked("US100") == "MARKET_CLOSED"), "market closed state read through Chrome");
					f.Quote(4128, 26285.5, 26287.0);
					WaitFor(() => c.TradingBlocked("US100") == null);
					Console.Error.WriteLine("24. Chrome closed while connected: relaunched, positions picked up again");
					c.SendOrder(Order("DE40", ordSide.SELL, 0.01));
					FXOrder open2 = Next(ev, 8000);
					Check(open2 != null && open2.Status == ordStatus.FILLED, "DE40 open FILLED");
					if (open2 == null)
					{
						c.Disconnect();
						return;
					}
					Func<int> connects = () => { lock (c.ConnectionLog) return c.ConnectionLog.Count(x => x.Contains("Connected (account currency")); };
					int before = connects();
					KillChrome(t);
					Check(WaitFor(() => !c.IsConnected, 10000), "connection reported lost");
					Check(WaitFor(() => c.IsConnected && connects() > before, 45000), "Chrome relaunched, logged in again (form or kept session)");
					Check(Log(c, "chrome: started"), "log says Chrome was started again");
					Thread.Sleep(1000);
					Check(ev.IsEmpty, "the open DE40 position is still known (no false close)");
					f.RemovePosition(long.Parse(open2.PositionId));
					FXOrder r = Next(ev, 8000);
					Check(r != null && r.Status == ordStatus.FILLED && r.PositionId == open2.PositionId, "its later close is reported");
					c.Disconnect();
				}
			}

			Console.Error.WriteLine("25. HTTP/1.1 with six symbols: warned that orders would wait");
			{
				FakeXtb f = new FakeXtb();
				using (MiniXstation srv = new MiniXstation(f))
				{
					XtbChromeTransport t = ChromeFor(srv, profiles);
					started.Add(t);
					XtbConnector c = NewConnectorWith(t, new ConcurrentQueue<FXOrder>());
					c.Connect();
					Check(WaitFor(() => c.IsConnected, 30000) && WaitFor(() => Log(c, "WARNING: over HTTP/1.1 Chrome keeps at most 6 connections")), "warning logged with 7 streams");
					c.Disconnect();
				}
			}
		}
		finally
		{
			foreach (XtbChromeTransport t in started)
			{
				KillChrome(t);
			}
			Thread.Sleep(500);
			try
			{
				Directory.Delete(profiles, true);
			}
			catch
			{
			}
		}
	}
}
