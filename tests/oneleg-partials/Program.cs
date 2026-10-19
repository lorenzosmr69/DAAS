using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using DAAS.Strategies;
using DAAS.Strategies.OneLeg;
using FXCommonObjects;

// Fake broker (no real connection) for the One Leg partial closes. Run: see README.md.

class FakeTrade : GInterface0
{
	public List<string> Calls = new List<string>();
	public int FailSends;
	int n;
	public string SymbolsFilePath { get; set; }
	public FXSymbolList SymbolsList { get; set; } = new FXSymbolList();
	public List<GClass36> indicesList { get; set; }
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
	public bool SendOrder(FXOrder o) { o.ClientOrderId = "open" + (++n); Calls.Add("open " + o.Volume); return true; }
	public bool CloseOrder(FXOrder o) { if (FailSends > 0) { FailSends--; return false; } o.ClientOrderId = "cl" + (++n); Calls.Add($"close #{o.ExchangeOrderId} {o.Volume:0.##} side={o.Side} px={o.RequestedPrice}"); return true; }
	public bool CancelOrder(FXOrder o) => true;
	public bool CloseOrderPart(FXOrder o, double v) { if (FailSends > 0) { FailSends--; return false; } o.ClientOrderId = "pc" + (++n); Calls.Add($"part #{o.ExchangeOrderId} {v:0.##} side={o.Side} px={o.RequestedPrice}"); return true; }
	public void SaveToRegistry(string k) { }
	public void LoadFromRegistry(string k) { }
	public GClass47 GetSymbolByName(string s) => null;
	public void WriteToLog(string m) { }
	public double GetBalance() => 10000; public double GetEquity() => 10000; public double GetMargin() => 0; public double GetLeverage() => 100;
}

static class P
{
	static int fails;
	static void Check(bool ok, string what) { Console.WriteLine((ok ? "  PASS " : "  FAIL ") + what); if (!ok) fails++; }
	static MethodInfo m3 = typeof(OneLegStrategy).GetMethod("method_3", BindingFlags.NonPublic | BindingFlags.Instance);
	static MethodInfo partialCheck = typeof(OneLegStrategy).GetMethod("PartialCheck", BindingFlags.NonPublic | BindingFlags.Instance);

	static (OneLegStrategy, FakeTrade, TInstrument) Make(SessionType trade = SessionType.MT4, bool emulator = false)
	{
		var s = new OneLegStrategy(new List<PendingAlert>());
		var ft = new FakeTrade();
		var sess = new FXSession();
		sess.QuotesSession = ft; sess.TradeSession = ft;
		sess.quoteConnectionType = SessionType.FIX; sess.tradeConnectionType = trade;
		s.SlowSession = sess; s.FastSession = sess; s.arbStrategies = new List<object>();
		s.emulatorMode = emulator;
		var ins = new TInstrument { Name = "EURUSD", Digits = 5, Comment = "c1" };
		s.lstInstruments.Add(ins);
		return (s, ft, ins);
	}

	static FXOrder Open(OneLegStrategy s, TInstrument ins, string ticket, double vol, ordSide side = ordSide.BUY, double px = 1.10000)
	{
		ins.tempId = "T" + ticket;
		var fill = new FXOrder { ClientOrderId = "T" + ticket, Status = ordStatus.FILLED, ExchangeOrderId = ticket, Symbol = "EURUSD", Side = side, Volume = vol, FilledQty = vol, FillPrice = px, Comment = "" };
		s.ProcessOrder(s.SlowSession, fill);
		var o = s.lstOpenedOrders.First(x => x.ExchangeOrderId == ticket);
		o.CreationDate = DateTime.Now.AddSeconds(-11); o.TimeSent = DateTime.Now.AddSeconds(-11);
		return o;
	}

	static void Tick(OneLegStrategy s, TInstrument ins, double bid, double ask) => m3.Invoke(s, new object[] { ins, "EURUSD", ask, bid });

	static bool Fill(OneLegStrategy s, FXOrder o, double qty, double px, string ticket, string comment = "", double profit = 1.0, string clientId = null)
	{
		var f = new FXOrder { ClientOrderId = clientId ?? o.ClientOrderId, Status = ordStatus.FILLED, ExchangeOrderId = ticket, Symbol = "EURUSD", Side = o.Side == ordSide.BUY ? ordSide.SELL : ordSide.BUY, Volume = qty, FilledQty = qty, FillPrice = px, Comment = comment, Profit = profit };
		return s.ProcessOrder(s.SlowSession, f);
	}

	static bool Reject(OneLegStrategy s, FXOrder o, string why = "off quotes")
	{
		var rej = new FXOrder { ClientOrderId = o.ClientOrderId, Status = ordStatus.REJECTED, ExchangeOrderId = o.ExchangeOrderId, Symbol = "EURUSD", FilledQty = 0, Comment = why };
		return s.ProcessOrder(s.SlowSession, rej);
	}

	static void Rules(OneLegStrategy s, double step, double min, double max)
	{
		s.PartialLotRulesSource = (string sym, out double st, out double mn, out double mx) => { st = step; mn = min; mx = max; return true; };
	}

	static void Main()
	{
		Console.WriteLine("0) defaults: partials off");
		{
			var s0 = new OneLegStrategy(new List<PendingAlert>());
			Check(s0.PartialCount == 0 && s0.PartialPercent == 50 && s0.PartialDelaySec == 10 && s0.PartialIntervalSec == 10 && !s0.PartialOnlyInProfit && s0.PartialMinProfit == 0 && !s0.PartialBreakEven && s0.PartialBEOffset == 0, "PartialCount 0, other defaults 50 / 10 / 10 / off / 0 / off / 0");
		}
		Console.WriteLine("1) MT4: 1 partial 50% after 10 s, new ticket, then TP closes the rest");
		{
			var (s, ft, ins) = Make();
			s.PartialCount = 1; s.PartialPercent = 50; s.PartialDelaySec = 10; ins.TakeProfit = 30;
			var o = Open(s, ins, "1001", 1.0);
			Check(o.InitialVolume == 1.0 && o.PartialsDone == 0, "open order initialised (InitialVolume=1)");
			o.CreationDate = DateTime.Now.AddSeconds(-5);
			Tick(s, ins, 1.10010, 1.10012);
			Check(ft.Calls.Count == 0, "no partial before 10 s");
			o.CreationDate = DateTime.Now.AddSeconds(-11);
			Tick(s, ins, 1.10010, 1.10012);
			Check(ft.Calls.Count == 1 && ft.Calls[0].StartsWith("part #1001 0.5 side=SELL"), "partial 0.5 sent: " + string.Join("|", ft.Calls));
			Check(ins.ProcessingOrder && o.PartialRequestedVolume == 0.5, "order busy while partial in flight");
			Tick(s, ins, 1.10010, 1.10012);
			Check(ft.Calls.Count == 1, "nothing else sent while in flight");
			Check(Fill(s, o, 0.5, 1.10009, "1001", "to #1002", 4.5), "fill processed");
			Check(Math.Abs(o.Volume - 0.5) < 1e-9 && o.ExchangeOrderId == "1002" && o.PartialsDone == 1 && o.ClientOrderId == "", "remaining 0.5 now ticket #1002");
			Check(s.lstHistoryOrders.Count == 1 && s.lstHistoryOrders[0].Volume == 0.5 && s.lstHistoryOrders[0].IsPartialClose && s.lstHistoryOrders[0].ExchangeOrderId == "1001", "history record of 0.5 lots");
			Check(Math.Abs(s.PnL - 4.5) < 1e-9 && !ins.ProcessingOrder, "PnL booked, instrument free");
			o.LastPartialAttempt = DateTime.MinValue;
			Tick(s, ins, 1.10020, 1.10022);
			Check(ft.Calls.Count == 1, "no second partial (depth 1)");
			Tick(s, ins, 1.10031, 1.10033);
			Check(ft.Calls.Count == 2 && ft.Calls[1].StartsWith("close #1002 0.5"), "TP closes the remaining 0.5 on the new ticket: " + ft.Calls.Last());
			Check(Fill(s, o, 0.5, 1.10030, "1002", "", 15) && s.lstOpenedOrders.Count == 0 && s.lstHistoryOrders.Count == 2, "final close processed, order gone");
		}
		Console.WriteLine("2) MT5-style (same ticket): partial, then the final close must not be swallowed as duplicate");
		{
			var (s, ft, ins) = Make(SessionType.MT5);
			s.PartialCount = 1; s.PartialPercent = 50; ins.TakeProfit = 30;
			var o = Open(s, ins, "2001", 0.2);
			Tick(s, ins, 1.10010, 1.10012);
			Fill(s, o, 0.1, 1.10010, "2001");
			Check(Math.Abs(o.Volume - 0.1) < 1e-9 && o.ExchangeOrderId == "2001", "0.1 left on #2001");
			Tick(s, ins, 1.10031, 1.10033);
			Check(Fill(s, o, 0.1, 1.10030, "2001") && s.lstOpenedOrders.Count == 0, "final close on same ticket processed");
		}
		Console.WriteLine("3) depth 2 x 50% every 5 s: second partial = as large as the rest, full close");
		{
			var (s, ft, ins) = Make(SessionType.FIX);
			s.PartialCount = 2; s.PartialPercent = 50; s.PartialIntervalSec = 5;
			var o = Open(s, ins, "3001", 1.0);
			Tick(s, ins, 1.10010, 1.10012); Fill(s, o, 0.5, 1.1001, "3001");
			o.LastPartialAttempt = DateTime.MinValue;
			Tick(s, ins, 1.10010, 1.10012);
			Check(ft.Calls.Count == 1, "waits the 5 s interval");
			o.LastPartialTime = DateTime.Now.AddSeconds(-6);
			Tick(s, ins, 1.10010, 1.10012);
			Check(ft.Calls.Count == 2 && ft.Calls[1].StartsWith("close #3001 0.5"), "2nd partial = whole rest via CloseOrder: " + ft.Calls.Last());
			Check(Fill(s, o, 0.5, 1.1001, "3001") && s.lstOpenedOrders.Count == 0, "order closed");
		}
		Console.WriteLine("4) 3 x 33%");
		{
			var (s, ft, ins) = Make(SessionType.FIX);
			s.PartialCount = 3; s.PartialPercent = 33; s.PartialIntervalSec = 0;
			var o = Open(s, ins, "4001", 1.0);
			for (int i = 0; i < 3; i++) { o.LastPartialAttempt = DateTime.MinValue; Tick(s, ins, 1.1001, 1.10012); if (o.ClientOrderId != "") Fill(s, o, o.PartialRequestedVolume, 1.1001, "4001"); }
			Check(string.Join("|", ft.Calls.Select(c => c.Split(' ')[2])) == "0.33|0.33|0.33" && Math.Abs(o.Volume - 0.01) < 1e-9, "0.33, 0.33, 0.33 -> 0.01 left: " + string.Join("|", ft.Calls));
		}
		Console.WriteLine("5) TradeLocker: only in profit (min 20 points), break-even +2 after first partial");
		{
			var (s, ft, ins) = Make(SessionType.TRADELOCKER);
			s.PartialCount = 1; s.PartialOnlyInProfit = true; s.PartialMinProfit = 20; s.PartialBreakEven = true; s.PartialBEOffset = 2;
			var o = Open(s, ins, "5001", 1.0);
			Tick(s, ins, 1.09990, 1.09992);
			Check(ft.Calls.Count == 0, "in loss: waits");
			o.LastPartialAttempt = DateTime.MinValue;
			Tick(s, ins, 1.10010, 1.10012);
			Check(ft.Calls.Count == 0, "+10 points < 20: waits");
			o.LastPartialAttempt = DateTime.MinValue;
			Tick(s, ins, 1.10025, 1.10027);
			Check(ft.Calls.Count == 1, "+25 points: partial sent");
			Fill(s, o, 0.5, 1.10025, "5001");
			Check(Math.Abs(o.HiddenStopLoss - 1.10002) < 1e-9, "hidden S/L moved to 1.10002, was 1.09950: " + o.HiddenStopLoss);
		}
		Console.WriteLine("6) SELL order, break-even refused when the price has not passed it");
		{
			var (s, ft, ins) = Make(SessionType.MT5);
			s.PartialCount = 1; s.PartialBreakEven = true; s.PartialBEOffset = 5;
			var o = Open(s, ins, "6001", 1.0, ordSide.SELL, 1.10000);
			Tick(s, ins, 1.09998, 1.10000);
			Check(ft.Calls.Count == 1 && ft.Calls[0].Contains("side=BUY") && ft.Calls[0].Contains("px=1.1"), "SELL partial closes with BUY at ask");
			double sl = o.HiddenStopLoss;
			Fill(s, o, 0.5, 1.10000, "6001");
			Check(o.HiddenStopLoss == sl, "BE (1.09995) not applied with price 1.10000");
		}
		Console.WriteLine("7) refused partials: retried, capped at 3 per order, not counted as errors");
		{
			var (s, ft, ins) = Make(SessionType.MT4);
			s.PartialCount = 1; s.MaxErrors = 2;
			var o = Open(s, ins, "7001", 1.0);
			Tick(s, ins, 1.1001, 1.10012);
			Check(ft.Calls.Count == 1 && o.PartialPending, "partial sent");
			Check(Reject(s, o), "rejection handled");
			Check(o.ClientOrderId == "" && !ins.ProcessingOrder && o.PartialsDone == 0 && !o.PartialPending && s.ErrorCounter == 0, "rejection frees the order, ErrorCounter still 0");
			Tick(s, ins, 1.1001, 1.10012);
			Check(ft.Calls.Count == 1, "no retry within 1 s");
			o.LastPartialAttempt = DateTime.Now.AddSeconds(-2);
			Tick(s, ins, 1.1001, 1.10012);
			Check(ft.Calls.Count == 2 && ft.Calls[1].StartsWith("part #7001 0.5"), "retried after 1 s");
			Reject(s, o);
			o.LastPartialAttempt = DateTime.Now.AddSeconds(-2);
			Tick(s, ins, 1.1001, 1.10012);
			Check(ft.Calls.Count == 3, "third try");
			Reject(s, o);
			Check(o.PartialStopped && s.ErrorCounter == 0 && !ins.ProcessingOrder, "3rd refusal: no more partials for this order, no errors counted (MaxErrors 2 not reached)");
			o.LastPartialAttempt = DateTime.Now.AddSeconds(-2);
			Tick(s, ins, 1.1001, 1.10012);
			Check(ft.Calls.Count == 3, "no fourth try");
			Check(s.ActivityLog.Count(l => l.Contains("No more partial closes for this order")) == 1, "stop logged once");
			var (s2, ft2, ins2) = Make(SessionType.MT5);
			s2.PartialCount = 1;
			var o2 = Open(s2, ins2, "7002", 1.0);
			ft2.FailSends = 5;
			for (int i = 0; i < 5; i++) { o2.LastPartialAttempt = DateTime.MinValue; Tick(s2, ins2, 1.1001, 1.10012); }
			Check(ft2.Calls.Count == 0 && ft2.FailSends == 2 && o2.PartialStopped && !ins2.ProcessingOrder && o2.ClientOrderId == "" && s2.ErrorCounter == 0, "connector refusing to send: 3 attempts, then stopped");
			var (s3, ft3, ins3) = Make(SessionType.MT4);
			s3.PartialCount = 1;
			var o3 = Open(s3, ins3, "7003", 1.0);
			Tick(s3, ins3, 1.1001, 1.10012);
			Check(Fill(s3, o3, 0.5, 1.1001, "7003", "to #7004") && o3.Volume == 0.5 && o3.PartialsDone == 1 && o3.PartialRejects == 0, "an accepted partial fills normally");
		}
		Console.WriteLine("8) minimum lot: a partial under it is skipped, never raised, never a full close");
		{
			var (s, ft, ins) = Make(SessionType.MT4);
			s.PartialCount = 1; Rules(s, 0.01, 0.01, 100);
			var o = Open(s, ins, "8001", 0.01);
			Tick(s, ins, 1.1001, 1.10012);
			o.LastPartialAttempt = DateTime.MinValue;
			Tick(s, ins, 1.1001, 1.10012);
			Check(ft.Calls.Count == 0 && o.PartialStopped && o.PartialsDone == 0 && o.Volume == 0.01 && s.lstOpenedOrders.Count == 1, "0.01 lot x 50%: no call at all (no full close), order untouched");
			Check(s.ActivityLog.Count(l => l.Contains("below the minimum lot")) == 1, "logged once");
			var o2 = Open(s, ins, "8002", 0.03);
			Tick(s, ins, 1.1001, 1.10012);
			Check(ft.Calls.Count == 1 && ft.Calls[0].StartsWith("part #8002 0.01"), "0.03 -> partial 0.01: " + string.Join("|", ft.Calls));

			var (sa, fta, insa) = Make(SessionType.TRADELOCKER);
			sa.PartialCount = 1; sa.PartialLotRulesSource = (string sym, out double st, out double mn, out double mx) => { st = 0.01; mn = 0; mx = 0; return false; };
			var oa = Open(sa, insa, "8003", 0.01);
			Tick(sa, insa, 1.1001, 1.10012);
			Check(fta.Calls.Count == 0 && oa.PartialStopped && sa.lstOpenedOrders.Count == 1, "unknown rules: step 0.01, 0.01 x 50% skipped, not rounded up");
			var ob = Open(sa, insa, "8004", 0.03);
			Tick(sa, insa, 1.1001, 1.10012);
			Check(fta.Calls.Count == 1 && fta.Calls[0].StartsWith("part #8004 0.01"), "unknown rules: 0.03 -> 0.01");

			var (sc, ftc, insc) = Make(SessionType.TRADELOCKER);
			sc.PartialCount = 1; Rules(sc, 0.1, 0.1, 0);
			var oc = Open(sc, insc, "8005", 0.3);
			Tick(sc, insc, 1.1001, 1.10012);
			Check(ftc.Calls.Count == 1 && ftc.Calls[0].StartsWith("part #8005 0.1 "), "step 0.1, min 0.1: 0.3 x 50% = 0.15 -> 0.1 (rounded down to the step): " + string.Join("|", ftc.Calls));

			var (sd, ftd, insd) = Make(SessionType.MT5);
			sd.PartialCount = 1; Rules(sd, 0.01, 0.1, 0);
			var od = Open(sd, insd, "8006", 0.15);
			Tick(sd, insd, 1.1001, 1.10012);
			Check(ftd.Calls.Count == 0 && od.PartialStopped, "min 0.1: 0.15 x 50% = 0.07 is below the minimum: skipped");
			sd.PartialPercent = 80; od.PartialStopped = false; od.LastPartialAttempt = DateTime.MinValue;
			var od2 = Open(sd, insd, "8007", 0.3);
			Tick(sd, insd, 1.1001, 1.10012);
			Check(ftd.Calls.Count == 0 && od2.PartialStopped && sd.lstOpenedOrders.Count == 2, "0.3 x 80% would leave 0.06 < min 0.1: skipped, not closed");

			var (se, fte, inse) = Make(SessionType.MT5);
			se.PartialCount = 1; se.PartialPercent = 100; Rules(se, 0.01, 0.01, 0);
			var oe = Open(se, inse, "8008", 0.5);
			Tick(se, inse, 1.1001, 1.10012);
			Check(fte.Calls.Count == 1 && fte.Calls[0].StartsWith("close #8008 0.5"), "100%: as large as the volume = normal full close");
		}
		Console.WriteLine("9) emulator mode");
		{
			var (s, ft, ins) = Make(SessionType.MT4, emulator: true);
			s.PartialCount = 2; s.PartialIntervalSec = 0;
			var o = new FXOrder { ExchangeOrderId = "e_1", Symbol = "EURUSD", Side = ordSide.BUY, Volume = 1.0, FillPrice = 1.1, Status = ordStatus.FILLED, Comment = "c1", ClientOrderId = "" };
			o.InitialVolume = 1.0; o.CreationDate = DateTime.Now.AddSeconds(-11);
			s.lstOpenedOrders.Add(o);
			Tick(s, ins, 1.1001, 1.10012);
			Check(o.Volume == 0.5 && s.lstHistoryOrders.Count == 1 && ft.Calls.Count == 0, "emulated partial");
			o.LastPartialAttempt = DateTime.MinValue;
			Tick(s, ins, 1.1001, 1.10012);
			Check(s.lstOpenedOrders.Count == 0 && s.lstHistoryOrders.Count == 2, "emulated last partial closes the order");
		}
		Console.WriteLine("10) unsupported trade session (CRYPTO_REST) and partials off");
		{
			var (s, ft, ins) = Make(SessionType.CRYPTO_REST);
			s.PartialCount = 1;
			var o = Open(s, ins, "10001", 1.0);
			Tick(s, ins, 1.1001, 1.10012); o.LastPartialAttempt = DateTime.MinValue; Tick(s, ins, 1.1001, 1.10012);
			Check(ft.Calls.Count == 0 && s.ActivityLog.Count(l => l.Contains("not supported")) == 1, "no partial, logged once");
			var (s2, ft2, ins2) = Make(SessionType.MT4);
			var o2 = Open(s2, ins2, "10002", 1.0);
			Tick(s2, ins2, 1.1001, 1.10012);
			Check(ft2.Calls.Count == 0 && o2.Volume == 1.0, "PartialCount=0: classic One Leg, nothing sent");
		}
		Console.WriteLine("11) strategy settings saved and loaded with the strategy");
		{
			var (s, ft, ins) = Make(SessionType.MT4);
			s.PartialCount = 2; s.PartialPercent = 33.5; s.PartialDelaySec = 7; s.PartialIntervalSec = 4;
			s.PartialOnlyInProfit = true; s.PartialMinProfit = 12.5; s.PartialBreakEven = true; s.PartialBEOffset = -1.5;
			string key = "Software\\DAAS_partials_test\\Strategy0";
			s.saveToRegistry(key);
			var s2 = new OneLegStrategy(new List<PendingAlert>());
			s2.loadFromRegistry(key);
			Check(s2.PartialCount == 2 && s2.PartialPercent == 33.5 && s2.PartialDelaySec == 7 && s2.PartialIntervalSec == 4 && s2.PartialOnlyInProfit && s2.PartialMinProfit == 12.5 && s2.PartialBreakEven && s2.PartialBEOffset == -1.5, "all 8 settings round-trip");
			var s3 = new OneLegStrategy(s2);
			Check(s3.PartialCount == 2 && s3.PartialBEOffset == -1.5, "cloned strategy keeps them");
			try { Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree("Software\\DAAS_partials_test", false); } catch { }
		}
		Console.WriteLine("12) hidden SL/TP are never suspended while partials are on");
		{
			var (s, ft, ins) = Make(SessionType.MT4);
			s.PartialCount = 1; s.PartialDelaySec = 10; s.MinOrdLifetime = 0;
			var o = Open(s, ins, "12001", 1.0);
			o.CreationDate = DateTime.Now.AddSeconds(-5);
			Check(Math.Abs(o.HiddenStopLoss - 1.0995) < 1e-9, "hidden SL set at open (1.09950)");
			Tick(s, ins, 1.09940, 1.09942);
			Check(ft.Calls.Count == 1 && ft.Calls[0].StartsWith("close #12001 1 "), "SL hit before the partial delay: whole order closed at once: " + string.Join("|", ft.Calls));
			var (s2, ft2, ins2) = Make(SessionType.MT4);
			s2.PartialCount = 1; s2.PartialDelaySec = 0;
			var o2 = Open(s2, ins2, "12002", 1.0);
			bool sent = (bool)partialCheck.Invoke(s2, new object[] { o2, ins2, 1.09940, -60.0, 1.09942, 1.09940 });
			Check(!sent && ft2.Calls.Count == 0 && o2.ClientOrderId == "", "partial is not sent while the hidden SL is due (the exit has priority)");
			sent = (bool)partialCheck.Invoke(s2, new object[] { o2, ins2, 1.10010, 10.0, 1.10012, 1.10010 });
			Check(sent && ft2.Calls.Count == 1 && ft2.Calls[0].StartsWith("part #12002 0.5"), "partial goes out once the SL is not due");
		}
		Console.WriteLine("13) repeated fill event of a partial is ignored");
		{
			var (s, ft, ins) = Make(SessionType.MT5);
			s.PartialCount = 1; s.PartialPercent = 50;
			var o = Open(s, ins, "13001", 0.4);
			Tick(s, ins, 1.10010, 1.10012);
			string cid = o.ClientOrderId;
			Check(Fill(s, o, 0.2, 1.10010, "13001"), "first fill booked");
			Check(!Fill(s, o, 0.2, 1.10010, "13001", clientId: cid) && Math.Abs(o.Volume - 0.2) < 1e-9 && s.lstHistoryOrders.Count == 1, "same fill again: ignored, volume still 0.2, one history record");
		}
		Console.WriteLine("14) disconnected trade session: waits, retries are not used up");
		{
			var (s, ft, ins) = Make(SessionType.MT4);
			s.PartialCount = 1;
			var o = Open(s, ins, "14001", 1.0);
			ft.Status = ConnectionStatus.DISCONNECTED;
			for (int i = 0; i < 5; i++) { o.LastPartialAttempt = DateTime.MinValue; Tick(s, ins, 1.1001, 1.10012); }
			Check(ft.Calls.Count == 0 && o.PartialRejects == 0 && !o.PartialStopped, "nothing sent, no attempt counted");
			ft.Status = ConnectionStatus.CONNECTED;
			o.LastPartialAttempt = DateTime.MinValue;
			Tick(s, ins, 1.1001, 1.10012);
			Check(ft.Calls.Count == 1, "sent after reconnect");
		}
		Console.WriteLine(fails == 0 ? "ALL PASSED" : fails + " FAILED");
		Environment.Exit(fails == 0 ? 0 : 1);
	}
}
