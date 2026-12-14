using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using DAAS.Strategies;
using DAAS.Strategies.OneLeg;
using FXCommonObjects;

// One Leg order handling against fake sessions (no real connection): broker refusals (MARKET_CLOSED),
// a fill that arrives before the strategy has recorded the order, requests without answer, closes
// without answer, MaxErrors. Every case seen in the JustMarkets logs of 8-11 Dec 2026. Run: see README.md.

class FakeSession : GInterface0
{
	public List<string> Calls = new List<string>();
	int n;
	// Called inside SendOrder after the id is set (the race test answers from another thread there).
	public Action<FXOrder> AfterSend;
	public string SymbolsFilePath { get; set; }
	public FXSymbolList SymbolsList { get; set; } = new FXSymbolList();
	public List<GClass36> indicesList { get; set; } = new List<GClass36>();
	public List<string> ConnectionLog { get; set; } = new List<string>();
	public ConnectionStatus Status { get; set; } = ConnectionStatus.CONNECTED;
	public DateTime LastOrderSendTime { get; set; }
	public bool ProcessingOrder { get; set; }
	public string Host => "fake";
	public event GDelegate2 OnNewQuote;
	public event GDelegate7 OnOrderUpdate;
	public event GDelegate5 OnConnectionStatusChanged;
	public Task Connect() => Task.CompletedTask;
	public Task Disconnect() => Task.CompletedTask;
	public void SubcribeSymbol(string s) { }
	public void UnsubcribeSymbol(string s) { }
	public bool SendOrder(FXOrder o)
	{
		o.ClientOrderId = "open" + (++n);
		Calls.Add("open " + o.Side + " " + o.ClientOrderId);
		AfterSend?.Invoke(o);
		return true;
	}
	public bool CloseOrder(FXOrder o) { o.ClientOrderId = "cl" + (++n); Calls.Add("close #" + o.ExchangeOrderId + " " + o.ClientOrderId); return true; }
	public bool CancelOrder(FXOrder o) => true;
	public bool CloseOrderPart(FXOrder o, double v) => false;
	public void SaveToRegistry(string k) { }
	public void LoadFromRegistry(string k) { }
	public GClass47 GetSymbolByName(string s) => null;
	public void WriteToLog(string m) { }
	public double GetBalance() => 10000; public double GetEquity() => 10000; public double GetMargin() => 0; public double GetLeverage() => 100;
}

static class P
{
	static int fails;
	const double Pt = 0.00001;

	static void Check(bool ok, string what) { Console.WriteLine((ok ? "  PASS " : "  FAIL ") + what); if (!ok) fails++; }

	static object Call(object o, string method, params object[] args)
	{
		MethodInfo m = o.GetType().GetMethod(method, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
		return m.Invoke(o, args);
	}

	sealed class Rig
	{
		public OneLegStrategy S;
		public FakeSession FastQ = new FakeSession(), SlowQ = new FakeSession(), SlowT = new FakeSession();
		public TInstrument Ins;
		public bool Has(string text) => S.ActivityLog.Any(l => l.Contains(text));
		public int Count(string text) => S.ActivityLog.Count(l => l.Contains(text));
		// The newest matching line (ActivityLog keeps the newest first).
		public string Last(string text) => S.ActivityLog.FirstOrDefault(l => l.Contains(text)) ?? "(none)";
	}

	static Rig Make()
	{
		Rig r = new Rig();
		var s = new OneLegStrategy(new List<PendingAlert>());
		var fast = new FXSession { SessionName = "FEED" };
		fast.QuotesSession = r.FastQ; fast.TradeSession = r.FastQ;
		fast.quoteConnectionType = SessionType.FIX; fast.tradeConnectionType = SessionType.FIX;
		var slow = new FXSession { SessionName = "Broker" };
		slow.QuotesSession = r.SlowQ; slow.TradeSession = r.SlowT;
		slow.quoteConnectionType = SessionType.FIX; slow.tradeConnectionType = SessionType.FIX;
		s.FastSession = fast; s.SlowSession = slow; s.FastSessionName = "FEED"; s.SlowSessionName = "Broker";
		s.arbStrategies = new List<object>();
		s.AutoMapping = false;
		s.CandleFilters = false;
		s.enabled = true;
		var ins = new TInstrument { Name = "EURUSD", Digits = 5, Comment = "c1", DiffToOpen = 30 };
		s.lstInstruments.Add(ins);
		r.S = s; r.Ins = ins;
		SetSlow(r, 1.10000, 1.10002);
		return r;
	}

	static void SetSlow(Rig r, double bid, double ask)
	{
		r.Ins.CurrBid = bid; r.Ins.CurrAsk = ask; r.Ins.CurrSpreadSlow = Math.Round((ask - bid) / Pt);
		r.Ins.lastTickReceiveTime = DateTime.Now;
	}

	// A buy signal of `points` (fast spread 2 points), the way OnFastNewQuote leaves it.
	static void Signal(Rig r, double points)
	{
		r.Ins.CurrBuyDiff = points; r.Ins.CurrSellDiff = 0; r.Ins.CurrSpreadFast = 2;
		r.S.CheckForOpen(r.Ins, r.Ins.CurrBid, r.Ins.CurrAsk);
	}

	static FXOrder Fill(string clientId, string ticket, ordSide side, double price) =>
		new FXOrder { ClientOrderId = clientId, Status = ordStatus.FILLED, ExchangeOrderId = ticket, Symbol = "EURUSD", Side = side, Volume = 1, FilledQty = 1, FillPrice = price, Comment = "" };

	static FXOrder Reject(string clientId, string why, string ticket = "") =>
		new FXOrder { ClientOrderId = clientId, Status = ordStatus.REJECTED, ExchangeOrderId = ticket, Symbol = "EURUSD", Side = ordSide.BUY, Volume = 1, FilledQty = 0, Comment = why };

	// An open BUY #501 at 1.10002 managed by the strategy.
	static FXOrder OpenOne(Rig r)
	{
		Signal(r, 40);
		string id = r.Ins.tempId;
		r.S.ProcessOrder(r.S.SlowSession, Fill(id, "501", ordSide.BUY, 1.10002));
		return r.S.lstOpenedOrders.Single();
	}

	// A slow quote on the trade account: hidden SL / TP, trailing and closes run here.
	static void SlowTick(Rig r) => Call(r.S, "method_3", r.Ins, "EURUSD", r.Ins.CurrAsk, r.Ins.CurrBid);

	static void Main()
	{
		System.IO.Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);

		Console.WriteLine("1) MT5 trade results: which ones end a request without execution");
		{
			Type g31 = typeof(OneLegStrategy).Assembly.GetType("GClass31");
			MethodInfo fin = g31.GetMethod("IsFinalFailure", BindingFlags.NonPublic | BindingFlags.Static);
			Func<string, bool> F = st => (bool)fin.Invoke(null, new object[] { st });
			foreach (string st in new[] { "MARKET_CLOSED", "TRADE_DISABLED", "OFF_QUOTES", "PRICE_CHANGED", "INVALID_VOLUME", "TRADE_TIMEOUT", "NO_MONEY", "REQUEST_REJECTED", "REQUEST_CANCELLED", "REQUOTE", "POSITION_NOT_EXISTS", "TOO_MANY_TRADE_REQUESTS", "AUTOTRADE_DISABLE_CLIENT" })
			{
				Check(F(st), st + " = refused");
			}
			foreach (string st in new[] { "REQUEST_EXECUTED", "REQUEST_ACCEPTED", "REQUEST_ON_WAY", "REQUEST_PROCESSED", "REQUEST_EXECUTED_PARTIALLY", "ORDER_PLACED", "ORDER_ACCEPTED", "DONE", "REQUEST_RETURNED_IN_QUEUE" })
			{
				Check(!F(st), st + " = not a refusal");
			}
		}

		Console.WriteLine("2) entry refused with MARKET_CLOSED (NDX 10/12 16:58, SPX 10/12 18:00)");
		{
			var r = Make();
			Signal(r, 40);
			string id = r.Ins.tempId;
			Check(r.SlowT.Calls.Count == 1 && r.Ins.ProcessingOrder && id == "open1", "entry sent, instrument busy");
			bool handled = r.S.ProcessOrder(r.S.SlowSession, Reject(id, "MARKET_CLOSED"));
			Check(handled && !r.Ins.ProcessingOrder && r.Ins.tempId == "", "refusal frees the instrument (it used to stay busy for good)");
			Check(r.S.errorCounter == 1, "Errors column: 1");
			Check(r.Last("ERROR: entry").Contains("entry BUY") && r.Last("ERROR: entry").Contains("EURUSD") && r.Last("ERROR: entry").Contains("refused by the broker: MARKET_CLOSED") && r.Last("ERROR: entry").Contains("Not retried"), "log explains it: " + r.Last("ERROR: entry"));
			Check(r.S.ErrorCounter == 0 && r.S.enabled, "market closed does not count towards MaxErrors, trading stays on");
			Check(r.SlowT.Calls.Count == 1, "the refused entry is not sent again");
			Signal(r, 40);
			Check(r.SlowT.Calls.Count == 2, "the next signal opens normally (no pause)");
		}

		Console.WriteLine("3) close refused with MARKET_CLOSED (DE40 10/12 18:01, SPX and US30 9/12 18:00)");
		{
			var r = Make();
			var o = OpenOne(r);
			Check(r.S.lstOpenedOrders.Count == 1 && !r.Ins.ProcessingOrder, "order #501 open and managed");
			o.HiddenStopLoss = 1.10010; // bid 1.10000: the hidden SL is hit
			r.SlowT.Calls.Clear();
			SlowTick(r);
			string closeId = o.ClientOrderId;
			Check(r.SlowT.Calls.Count == 1 && r.SlowT.Calls[0].StartsWith("close #501") && r.Ins.ProcessingOrder, "hidden SL sends the close");
			r.S.ProcessOrder(r.S.SlowSession, Reject(closeId, "MARKET_CLOSED", "501"));
			Check(r.S.lstOpenedOrders.Contains(o) && o.ClientOrderId == "" && !r.Ins.ProcessingOrder, "position still open and managed, request freed (it used to wait 2 min for 'No response')");
			Check(r.S.errorCounter == 1 && r.Last("ERROR: close of order #501").Contains("MARKET_CLOSED"), "Errors column 1 and log: " + r.Last("ERROR: close"));
			Check(r.S.enabled && r.S.ErrorCounter == 0, "trading stays on, not counted towards MaxErrors");
			SlowTick(r);
			SlowTick(r);
			Check(r.SlowT.Calls.Count == 1, "no new close within 1 s (no request per quote while the market is closed)");
			Thread.Sleep(1100);
			SlowTick(r);
			Check(r.SlowT.Calls.Count == 2, "after 1 s the next quote sends the close again");
			r.S.ProcessOrder(r.S.SlowSession, Reject(o.ClientOrderId, "MARKET_CLOSED", "501"));
			Check(r.S.errorCounter == 1, "a second refusal of the same close is not counted again");
			Thread.Sleep(1100);
			SlowTick(r);
			var cf = new FXOrder { ClientOrderId = o.ClientOrderId, Status = ordStatus.FILLED, ExchangeOrderId = "501", Symbol = "EURUSD", Side = ordSide.SELL, Volume = 1, FilledQty = 1, FillPrice = 1.10000, Profit = -2 };
			r.S.ProcessOrder(r.S.SlowSession, cf);
			Check(r.S.lstOpenedOrders.Count == 0 && r.Has("Order #501 closed after refused attempts"), "the close goes through at the reopen and is logged");
		}

		Console.WriteLine("4) fill arriving before the strategy has recorded the order (US30 11/12 09:56, US100 9/12 16:42)");
		{
			var r = Make();
			Thread answer = null;
			r.SlowT.AfterSend = o =>
			{
				// The broker answers while SendOrder has not returned yet (it took 47 ms that time).
				var fill = Fill(o.ClientOrderId, "777", ordSide.BUY, 1.10002);
				answer = new Thread(() => r.S.ProcessOrder(r.S.SlowSession, fill));
				answer.Start();
				answer.Join(300);
			};
			Signal(r, 40);
			bool done = answer.Join(5000);
			Check(done, "the fill was handled (no deadlock)");
			Check(r.S.lstOpenedOrders.Count == 1 && r.S.lstOpenedOrders[0].ExchangeOrderId == "777", "position #777 is managed by the strategy (it used to be lost: open on the account with no SL)");
			Check(!r.Ins.ProcessingOrder && r.Ins.tempId == "", "instrument free for the next signal");
		}

		Console.WriteLine("5) entry without any answer: released after 30 s, a late fill is still taken over");
		{
			var r = Make();
			Signal(r, 40);
			string id = r.Ins.tempId;
			r.S.lstOrdersSent.Single().TimeSent = DateTime.Now.AddSeconds(-10);
			Call(r.S, "CheckSentOrders");
			Check(r.Ins.ProcessingOrder && r.S.errorCounter == 0, "10 s: still waiting");
			r.S.lstOrdersSent.Single().TimeSent = DateTime.Now.AddSeconds(-31);
			Call(r.S, "CheckSentOrders");
			Check(!r.Ins.ProcessingOrder && r.Ins.tempId == "" && r.S.lstOrdersSent.Count == 0, "31 s: instrument released");
			Check(r.S.errorCounter == 1 && r.Last("ERROR: no answer in 30 s for entry request " + id).Contains("BUY"), "Errors column 1 and log: " + r.Last("ERROR: no answer"));
			r.S.ProcessOrder(r.S.SlowSession, Fill(id, "888", ordSide.BUY, 1.10003));
			Check(r.S.lstOpenedOrders.Count == 1 && r.S.lstOpenedOrders[0].ExchangeOrderId == "888" && r.Has("Late fill for order request " + id), "the late fill is taken over and managed");
			Check(!r.Ins.ProcessingOrder, "instrument free again");
		}

		Console.WriteLine("6) close without answer for 2 minutes: the right instrument is freed, trading stays on");
		{
			var r = Make();
			var o = OpenOne(r);
			var ins2 = new TInstrument { Name = "GBPUSD", Digits = 5, Comment = "c2", DiffToOpen = 30 };
			r.S.lstInstruments.Add(ins2);
			ins2.ProcessingOrder = true; ins2.tempId = "other";
			o.ClientOrderId = "cl9"; o.TimeSent = DateTime.Now.AddSeconds(-121);
			r.Ins.ProcessingOrder = true; r.Ins.tempId = "cl9";
			r.S.CheckForHangedOrders();
			Check(!r.Ins.ProcessingOrder && r.Ins.tempId == "" && o.ClientOrderId == "", "EURUSD (the one waiting) is freed");
			Check(ins2.ProcessingOrder && ins2.tempId == "other", "GBPUSD is not touched (the old code freed the wrong instrument)");
			Check(r.S.enabled && r.S.lstOpenedOrders.Contains(o), "trading stays on, the position stays managed (the old code switched the strategy off for good)");
			Check(r.S.errorCounter == 1 && r.Has("ERROR: no response from the broker in 2 minutes for request cl9 on order #501"), "Errors column 1 and log: " + r.Last("ERROR: no response"));
			r.SlowT.Calls.Clear();
			r.S.lstOpenedOrders.Clear();
			Signal(r, 40);
			Check(r.SlowT.Calls.Count == 0, "new entries paused for 60 s");
			Call(r.S, "WatchdogReset");
			Signal(r, 40);
			Check(r.SlowT.Calls.Count == 1, "after the pause entries open again");
		}

		Console.WriteLine("7) MaxErrors on refused entries: visible, not silent");
		{
			var r = Make();
			r.S.MaxErrors = 2;
			Signal(r, 40);
			r.S.ProcessOrder(r.S.SlowSession, Reject(r.Ins.tempId, "MARKET_CLOSED"));
			Signal(r, 40);
			r.S.ProcessOrder(r.S.SlowSession, Reject(r.Ins.tempId, "MARKET_CLOSED"));
			Check(r.S.enabled && r.S.ErrorCounter == 0, "market closed refusals do not count");
			Signal(r, 40);
			r.S.ProcessOrder(r.S.SlowSession, Reject(r.Ins.tempId, "INVALID_PRICE"));
			Check(r.S.enabled && r.S.ErrorCounter == 1, "1st real refusal counted");
			Signal(r, 40);
			r.S.ProcessOrder(r.S.SlowSession, Reject(r.Ins.tempId, "INVALID_PRICE"));
			Check(!r.S.enabled, "2nd: trading switched off (the old code kept it on and silently stopped opening)");
			Check(r.Has("ERROR: trading disabled after 2 consecutive refused entries (MaxErrors)"), "and the log says why");
			r.S.ErrorCounter = 1;
			r.S.status = StrategyStatus.Stopped;
			r.S.start();
			r.S.stop();
			Check(r.S.ErrorCounter == 0, "Stop / Start resets the counter (it used to need a clone)");
		}

		Console.WriteLine("8) price gaps: one line, then a summary, not two lines a minute");
		{
			var r = Make();
			r.S.status = StrategyStatus.Running;
			Call(r.S, "MarketStart");
			typeof(OneLegStrategy).GetField("marketStartTime", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(r.S, DateTime.Now.AddMinutes(-20));
			var m = r.Ins.Market;
			m.LastFastTick = DateTime.Now; r.Ins.lastTickReceiveTime = DateTime.Now;
			Call(r.S, "MarketTimer");
			for (int k = 0; k < 6; k++)
			{
				// The fast feed pauses 31 s, then sends again (the pattern that filled the log every minute).
				m.LastFastTick = DateTime.Now.AddSeconds(-31); r.Ins.lastTickReceiveTime = DateTime.Now;
				Call(r.S, "MarketTimer");
				m.LastFastTick = DateTime.Now;
				Call(r.S, "MarketTimer");
			}
			Check(r.Count("Prices: no price for EURUSD from the fast feed") == 1, "6 gaps in a row: the first one logged, " + r.Count("Prices: no price for EURUSD from the fast feed") + " line(s)");
			Check(r.Count("prices from the fast feed FEED are back. Gap:") == 1, "and its end, once");
			Check(!r.Has("more gaps"), "no summary before 15 minutes");
			m.FastWatch.LastReport = DateTime.Now.AddMinutes(-16);
			Call(r.S, "MarketTimer");
			Check(r.Last("more gaps").Contains("EURUSD from the fast feed FEED: 5 more gaps over 30 s") && r.Last("more gaps").Contains("longest"), "after 15 min one summary line: " + r.Last("more gaps"));
			Call(r.S, "MarketTimer");
			Check(r.Count("more gaps") == 1, "summary written once");
			m.LastFastTick = DateTime.Now.AddSeconds(-31);
			Call(r.S, "MarketTimer");
			Check(r.Count("Prices: no price for EURUSD from the fast feed") == 1, "a new short gap right after the summary is only counted");
			m.LastFastTick = DateTime.Now.AddSeconds(-301);
			Call(r.S, "MarketTimer");
			Check(r.Count("Prices: no price for EURUSD from the fast feed") == 2 && r.Last("Prices: no price for EURUSD from the fast feed").Contains("for 5 min"), "a gap of 5 minutes is a real outage: always logged: " + r.Last("Prices: no price for EURUSD"));
			m.LastFastTick = DateTime.Now;
			Call(r.S, "MarketTimer");
			Check(r.Count("prices from the fast feed FEED are back. Gap:") == 2, "and its end too");
			r.Ins.lastTickReceiveTime = DateTime.Now.AddSeconds(-61);
			Call(r.S, "MarketTimer");
			Check(r.Count("Prices: no price for EURUSD from the trade account Broker") == 1, "the trade account (e.g. ACY) has its own counter: its first gap is logged");
		}

		Console.WriteLine("9) close refused because the position is gone (closed by hand, stop out, broker SL)");
		{
			var r = Make();
			var o = OpenOne(r);
			o.HiddenStopLoss = 1.10010;
			r.SlowT.Calls.Clear();
			SlowTick(r);
			r.S.ProcessOrder(r.S.SlowSession, Reject(o.ClientOrderId, "POSITION_NOT_EXISTS", "501"));
			Check(r.S.lstOpenedOrders.Count == 0 && !r.Ins.ProcessingOrder, "order removed from management, instrument free");
			Check(r.Last("ERROR: position #501").Contains("position #501 [EURUSD] removed externally, order removed (broker answer: POSITION_NOT_EXISTS)"), "log: " + r.Last("ERROR: position #501"));
			Check(r.S.errorCounter == 1 && r.S.ErrorCounter == 0 && r.S.enabled, "Errors column 1, not counted towards MaxErrors");
			Thread.Sleep(1100);
			SlowTick(r);
			Check(r.SlowT.Calls.Count == 1, "no more close attempts (it used to retry forever)");
			Signal(r, 40);
			Check(r.SlowT.Calls.Count == 2 && r.SlowT.Calls[1].StartsWith("open"), "the instrument opens again on the next signal");
		}

		Console.WriteLine("10) MinSpreadSlow below 0 right after Start (no trade account price yet)");
		{
			var r = Make();
			r.Ins.MinSpreadSlow = -5;
			r.Ins.spreads.Clear();
			bool threw = false;
			try { Signal(r, 40); } catch (Exception) { threw = true; }
			Check(!threw && r.SlowT.Calls.Count == 0, "no exception (it threw: signal lost, or the strategy stopped with an MT5 fast feed), no entry");
			Check(r.Has("not opened: the average slow spread is not known yet"), "log: " + r.Last("not opened"));
			r.Ins.spreads.AddRecord(2);
			Signal(r, 40);
			Check(r.SlowT.Calls.Count == 1, "with the first trade account price it opens");
		}

		Console.WriteLine("11) a filter stops a signal over DiffToOpen: the log says which one");
		{
			var r = Make();
			r.Ins.MaxSpreadFast = 1;
			Signal(r, 40);
			Signal(r, 40);
			Check(r.SlowT.Calls.Count == 0 && r.Count("not opened: fast spread 2 at or above MaxSpreadFast 1") == 1, "MaxSpreadFast: one line a minute, not one per quote: " + r.Last("not opened"));
			var q = Make();
			q.Ins.MaxSpreadFast = 1;
			Signal(q, 20);
			Check(!q.Has("not opened"), "no line when the difference is under DiffToOpen (no signal)");
			var d = Make();
			d.S.MaxDelay = 1000;
			d.Ins.lastTickReceiveTime = DateTime.Now.AddSeconds(-5);
			Signal(d, 40);
			Check(d.SlowT.Calls.Count == 0 && d.Last("not opened").Contains("the trade account price is 5") && d.Last("not opened").Contains("(MaxDelay 1000 ms)"), "MaxDelay: " + d.Last("not opened"));
			var e = Make();
			e.S.enabled = false;
			Signal(e, 40);
			Check(e.Has("not opened: trading is switched off for this strategy"), "strategy unticked: " + e.Last("not opened"));
			var p = Make();
			p.Ins.OffsetCalc = true;
			Signal(p, 40);
			Check(p.Has("not opened: the offset is not calculated yet"), "offset not ready: " + p.Last("not opened"));
			var t = Make();
			t.S.TradePause = 30;
			t.S.orderLastSentTime = DateTime.Now.AddSeconds(-5);
			Signal(t, 40);
			Check(t.Last("not opened").Contains("TradePause 30 s: last order 5 s ago"), "TradePause: " + t.Last("not opened"));
		}

		Console.WriteLine("12) open orders saved as soon as the list changes (not only every 5 minutes)");
		{
			const string key = "Software\\DAAS_orders_test\\S";
			try { Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree("Software\\DAAS_orders_test", false); } catch { }
			var r = Make();
			typeof(OneLegStrategy).GetField("registryKey", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(r.S, key);
			OpenOne(r);
			Call(r.S, "SaveOrdersIfChanged");
			Func<int> saved = () => { using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(key + "\\Orders")) { return (k == null) ? -1 : k.GetSubKeyNames().Length; } };
			Check(saved() == 1, "after the open: 1 order in the registry");
			r.S.lstOpenedOrders.Clear();
			Call(r.S, "SaveOrdersIfChanged");
			Check(saved() <= 0, "after the close: none (the Orders key is emptied or removed, as the periodic save does)");
			try { Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree("Software\\DAAS_orders_test", false); } catch { }
		}

		Console.WriteLine("13) trade account and fast feed quotes at the same time");
		{
			var r = Make();
			r.Ins.MinSpreadSlow = -1;
			r.Ins.OffsetCalc = true;
			r.Ins.DiffToOpen = 1E9; // no entries: only the shared lists are exercised
			int errors = 0;
			DateTime until = DateTime.Now.AddMilliseconds(400);
			var slow = new Thread(() =>
			{
				int i = 0;
				while (DateTime.Now < until)
				{
					double b = 1.10000 + (i++ % 7) * 0.00001;
					try { Call(r.S, "method_2", new GClass47(1, "EURUSD", 1, 5) { double_4 = b, double_5 = b + 0.00002 }); } catch (Exception) { Interlocked.Increment(ref errors); }
				}
			});
			var fast = new Thread(() =>
			{
				int i = 0;
				while (DateTime.Now < until)
				{
					double b = 1.10001 + (i++ % 5) * 0.00001;
					try { r.S.OnFastNewQuote(new GClass47(1, "EURUSD", 1, 5) { double_4 = b, double_5 = b + 0.00002 }); } catch (Exception) { Interlocked.Increment(ref errors); }
				}
			});
			slow.Start(); fast.Start(); slow.Join(); fast.Join();
			Check(errors == 0, "no exception from either handler (" + errors + ")");
		}

		Console.WriteLine(fails == 0 ? "ALL PASSED" : (fails + " FAILED"));
		Environment.Exit(fails == 0 ? 0 : 1);
	}
}
