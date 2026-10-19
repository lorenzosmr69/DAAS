using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using FXCommonObjects;
using Microsoft.Win32;
using Newtonsoft.Json.Linq;

// DXtrade connector (src/DXtrade.cs) against the fake platform tests/dxtrade/mock_dxtrade.py: login, prices (quote and
// chart channel), open/close fills, refusals, results without requestId, lost results, broker-side closes, session
// expiry, settings. No real broker is contacted. From the repository root, after .\build.ps1:
//   dotnet build tests\dxtrade -o %TEMP%\dxtest && %TEMP%\dxtest\dxtrade-tests.exe
// (python on PATH). Expected last line: ALL PASSED (exit code 0).
internal static class DxTradeTest
{
	private static int fails;

	private static string mockUrl;

	private static void Check(bool ok, string what)
	{
		Console.Error.WriteLine((ok ? "  PASS " : "  FAIL ") + what);
		if (!ok)
		{
			fails++;
		}
	}

	private static bool WaitFor(Func<bool> cond, int ms)
	{
		Stopwatch sw = Stopwatch.StartNew();
		while (sw.ElapsedMilliseconds < ms)
		{
			if (cond())
			{
				return true;
			}
			Thread.Sleep(20);
		}
		return cond();
	}

	private static JObject State()
	{
		using (WebClient w = new WebClient())
		{
			return JObject.Parse(w.DownloadString(mockUrl + "/_test/state"));
		}
	}

	private static void Control(string what, JObject body)
	{
		using (WebClient w = new WebClient())
		{
			w.Headers[HttpRequestHeader.ContentType] = "application/json";
			w.UploadString(mockUrl + "/_test/" + what, body.ToString());
		}
	}

	private static DXtradeConnector NewConnector(string password = "secret")
	{
		DXtradeConnector c = new DXtradeConnector
		{
			PlatformUrl = mockUrl + "/",
			Username = "user",
			Password = password,
			Domain = "default"
		};
		c.SymbolsList.Add(new GClass47(1870, "BTCUSD", 1.0, 2));
		return c;
	}

	private static bool LogHas(DXtradeConnector c, string text)
	{
		lock (c.ConnectionLog)
		{
			return c.ConnectionLog.Any(l => l.Contains(text));
		}
	}

	private static FXOrder Order(ordSide side, double lots)
	{
		return new FXOrder
		{
			Symbol = "BTCUSD",
			Side = side,
			Volume = lots,
			Type = ordType.MARKET,
			RequestedPrice = 84700.0,
			Comment = "c_test"
		};
	}

	private static FXOrder WaitEvent(ConcurrentQueue<FXOrder> events, string clientId, int ms)
	{
		FXOrder found = null;
		WaitFor(() => (found = events.FirstOrDefault(e => e.ClientOrderId == clientId)) != null, ms);
		return found;
	}

	private static int Main()
	{
		int port;
		TcpListener probe = new TcpListener(IPAddress.Loopback, 0);
		probe.Start();
		port = ((IPEndPoint)probe.LocalEndpoint).Port;
		probe.Stop();
		mockUrl = "http://127.0.0.1:" + port;
		string script = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mock_dxtrade.py");
		if (!File.Exists(script))
		{
			script = Path.GetFullPath(Path.Combine("tests", "dxtrade", "mock_dxtrade.py"));
		}
		Process mock = Process.Start(new ProcessStartInfo("python", "\"" + script + "\" " + port)
		{
			UseShellExecute = false,
			RedirectStandardOutput = true,
			CreateNoWindow = true
		});
		try
		{
			if (mock.StandardOutput.ReadLine() != "ready")
			{
				Console.Error.WriteLine("mock did not start");
				return 2;
			}
			Run();
		}
		finally
		{
			try
			{
				mock.Kill();
			}
			catch
			{
			}
		}
		Console.Error.WriteLine(fails == 0 ? "ALL PASSED" : (fails + " FAILED"));
		return fails == 0 ? 0 : 1;
	}

	private static void Run()
	{
		Console.Error.WriteLine("login refused");
		DXtradeConnector bad = NewConnector("wrong");
		bad.Connect().Wait();
		Check(WaitFor(() => bad.Status == ConnectionStatus.BROKEN, 5000), "wrong password -> BROKEN");
		Check(LogHas(bad, "login refused (401)"), "log says the login was refused");
		Check(LogHas(bad, "at least 60 s"), "refused login backs off at least 60 s");
		bad.Disconnect().Wait();

		Console.Error.WriteLine("probe");
		string summary = NewConnector().Probe(out List<string[]> instruments);
		Check(summary == "OK: account 21351 (USD), 4 instruments", "probe summary: " + summary);
		Check(instruments.Any(i => i[0] == "BTCUSD" && i[2] == "2"), "probe lists BTCUSD with 2 digits");

		Console.Error.WriteLine("connect and prices");
		DXtradeConnector c = NewConnector();
		ConcurrentQueue<FXOrder> events = new ConcurrentQueue<FXOrder>();
		ConcurrentQueue<string> quotes = new ConcurrentQueue<string>();
		c.OnOrderUpdate += (s, o) => events.Enqueue(o);
		c.OnNewQuote += (s, sym) => quotes.Enqueue(sym.double_4.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
		c.Connect().Wait();
		Check(WaitFor(() => c.Status == ConnectionStatus.CONNECTED, 10000), "connected");
		Check(c.AccountName == "21351" && c.AccountCurrency == "USD", "account 21351 USD");
		Check(LogHas(c, "Symbols: 1 mapped"), "BTCUSD mapped");
		JObject st = State();
		Check(st["puts"].Any(p => p["symbolsToAdd"].Any(s => (string)s == "BTCUSD")), "prices asked with PUT /api/marketdata");
		Check(st["chart_puts"].SelectMany(p => p["requests"]).Select(r => (string)r["subtopic"]).Distinct().Count() == 2, "bid and ask charts asked");
		Check(WaitFor(() => quotes.Count(q => q.EndsWith(".25")) >= 3, 3000), "prices come from the chart channel (end in .25)");
		Check(c.ContractSize("BTCUSD") == 1.0 && c.QuotingCurrency("BTCUSD") == "USD", "contract size and currency from the instrument list");

		Console.Error.WriteLine("open and close");
		FXOrder buy = Order(ordSide.BUY, 0.01);
		Check(c.SendOrder(buy), "SendOrder accepted");
		FXOrder fill = WaitEvent(events, buy.ClientOrderId, 3000);
		Check(fill != null && fill.Status == ordStatus.FILLED && fill.FillPrice == 100.5 && fill.ExchangeOrderId.Length > 0 && fill.ExchangeOrderId == fill.PositionId, "buy filled at 100.5 with the position code");
		JObject post = (JObject)State()["posts"].Last();
		Check((double)post["quantity"] == 0.01 && (string)post["orderSide"] == "BUY" && (string)post["orderType"] == "MARKET" && ((string)post["requestId"]).StartsWith("gwt-uid-") && (int)post["legs"][0]["instrumentId"] == 1870 && (string)post["legs"][0]["positionEffect"] == "OPENING", "open request body");
		Check(WaitFor(() => c.PositionsSnapshot().Any(p => p.Id == fill.ExchangeOrderId && p.Side == "BUY" && p.Lots == 0.01), 2000), "position listed for the account views");
		FXOrder close = new FXOrder(fill);
		Check(c.CloseOrder(close), "CloseOrder accepted");
		FXOrder closed = WaitEvent(events, close.ClientOrderId, 3000);
		Check(closed != null && closed.Status == ordStatus.FILLED && closed.FillPrice == 101.25 && closed.Side == ordSide.SELL && closed.PositionId == fill.ExchangeOrderId, "close filled at 101.25 (sell)");
		JObject cl = (JObject)State()["closes"].Last();
		Check((double)cl["quantity"] == -0.01 && (string)cl["legs"][0]["positionCode"] == fill.ExchangeOrderId && (string)cl["accountId"] == "21351", "close request: opposite sign, position code, account");
		Check(WaitFor(() => !c.PositionsSnapshot().Any(p => p.Id == fill.ExchangeOrderId), 2000), "closed position leaves the list");

		FXOrder sell = Order(ordSide.SELL, 0.02);
		c.SendOrder(sell);
		FXOrder sfill = WaitEvent(events, sell.ClientOrderId, 3000);
		Check(sfill != null && sfill.Status == ordStatus.FILLED && sfill.Side == ordSide.SELL && (double)State()["posts"].Last()["quantity"] == -0.02, "sell sends a negative quantity");
		FXOrder sclose = new FXOrder(sfill);
		c.CloseOrder(sclose);
		FXOrder sclosed = WaitEvent(events, sclose.ClientOrderId, 3000);
		Check(sclosed != null && sclosed.Status == ordStatus.FILLED && sclosed.Side == ordSide.BUY && (double)State()["closes"].Last()["quantity"] == 0.02, "short closed with a positive quantity");

		Console.Error.WriteLine("refusals");
		Control("set", new JObject { ["reject"] = true });
		FXOrder rej = Order(ordSide.BUY, 0.01);
		c.SendOrder(rej);
		FXOrder rejected = WaitEvent(events, rej.ClientOrderId, 3000);
		Check(rejected != null && rejected.Status == ordStatus.REJECTED && rejected.Comment.Contains("Not enough margin"), "refused order -> REJECTED with the reason");
		Control("set", new JObject { ["reject"] = false });
		int posts = State()["posts"].Count();
		FXOrder lim = Order(ordSide.BUY, 0.01);
		lim.Type = ordType.LIMIT;
		lim.LimitPrice = 1.0;
		c.SendOrder(lim);
		FXOrder limRej = WaitEvent(events, lim.ClientOrderId, 2000);
		Check(limRej != null && limRej.Status == ordStatus.REJECTED && limRej.Comment.Contains("beyond the limit") && State()["posts"].Count() == posts, "limit beyond the market refused without sending");
		FXOrder tiny = Order(ordSide.BUY, 0.004);
		c.SendOrder(tiny);
		FXOrder tinyRej = WaitEvent(events, tiny.ClientOrderId, 2000);
		Check(tinyRej != null && tinyRej.Status == ordStatus.REJECTED && State()["posts"].Count() == posts, "0.004 lots (rounds to 0) refused without sending");
		Check(!c.CloseOrderPart(new FXOrder(fill), 0.01), "partial close not supported");

		Console.Error.WriteLine("result without requestId");
		Control("set", new JObject { ["no_rid"] = true });
		FXOrder nr = Order(ordSide.BUY, 0.01);
		c.SendOrder(nr);
		FXOrder nrFill = WaitEvent(events, nr.ClientOrderId, 3000);
		Check(nrFill != null && nrFill.Status == ordStatus.FILLED && nrFill.ExchangeOrderId.Length > 0 && LogHas(c, "by symbol, side and quantity"), "linked to its position by shape");
		Control("set", new JObject { ["no_rid"] = false });

		Console.Error.WriteLine("lost result");
		int opens = (int)State()["ws_opens"];
		Control("set", new JObject { ["silent"] = true });
		FXOrder lost = Order(ordSide.BUY, 0.01);
		c.SendOrder(lost);
		FXOrder lostFill = WaitEvent(events, lost.ClientOrderId, 8000);
		Check(lostFill != null && lostFill.Status == ordStatus.FILLED && (int)State()["ws_opens"] > opens, "websocket reconnected after 3 s, fill found in the new position list");
		Check(State()["posts"].Count(p => (string)p["requestId"] != null) == State()["posts"].Count() && State()["posts"].Count() == posts + 2, "the order was not sent again");
		Control("set", new JObject { ["silent"] = false });

		Console.Error.WriteLine("broker-side closes");
		Control("brokerclose", new JObject { ["code"] = nrFill.ExchangeOrderId });
		Check(WaitFor(() => events.Any(e => e.ClientOrderId.StartsWith("DXX") && e.PositionId == nrFill.ExchangeOrderId && e.FillPrice == 101.25 && e.Side == ordSide.SELL), 3000), "close by the broker (order message) reported with its price");
		JObject s2 = State();
		((JObject)s2["positions"]).Remove(lostFill.ExchangeOrderId);
		Control("set", new JObject { ["positions"] = s2["positions"] });
		Control("kick", new JObject());
		Check(WaitFor(() => events.Any(e => e.ClientOrderId.StartsWith("DXX") && e.PositionId == lostFill.ExchangeOrderId && e.FillPrice > 0), 6000), "position gone from the list -> reported closed at the last price");
		int before = events.Count;
		Thread.Sleep(3000);
		Check(events.Count == before, "each broker close reported once");

		Console.Error.WriteLine("session expiry");
		int logins = (int)State()["logins"];
		Control("set", new JObject { ["expire"] = true });
		Check(WaitFor(() => c.Status != ConnectionStatus.CONNECTED, 8000), "expired session noticed (keepalive / websocket)");
		Check(WaitFor(() => c.Status == ConnectionStatus.CONNECTED && (int)State()["logins"] > logins, 10000), "logged in again and reconnected");
		FXOrder after = Order(ordSide.BUY, 0.01);
		c.SendOrder(after);
		FXOrder afterFill = WaitEvent(events, after.ClientOrderId, 3000);
		Check(afterFill != null && afterFill.Status == ordStatus.FILLED, "orders work after the new login");
		c.Disconnect().Wait();
		Check(c.Status == ConnectionStatus.DISCONNECTED && WaitFor(() => (int)State()["ws_count"] == 0, 3000), "disconnect closes the websocket");

		Console.Error.WriteLine("settings");
		string key = "Software\\DAAS_dxtrade_test";
		try
		{
			DXtradeConnector a = NewConnector("p@ss wörd");
			a.FastQuotes = false;
			a.Domain = "brokerdomain";
			a.SaveToRegistry(key);
			string stored = Registry.CurrentUser.OpenSubKey(key).GetValue("DXPassword").ToString();
			DXtradeConnector b = new DXtradeConnector();
			b.LoadFromRegistry(key);
			Check(stored.StartsWith("dpapi:") && !stored.Contains("p@ss"), "password stored encrypted");
			Check(b.PlatformUrl == a.PlatformUrl && b.Username == "user" && b.Password == "p@ss wörd" && b.Domain == "brokerdomain" && !b.FastQuotes && b.SymbolsList.Count == 1, "settings and symbols load back");
		}
		finally
		{
			Registry.CurrentUser.DeleteSubKeyTree(key, false);
		}
	}
}
