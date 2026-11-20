using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DAAS.Strategies;
using DAAS.Strategies.OneLeg;
using FXCommonObjects;

// One Leg market filters and logs against fake sessions (no real connection). Run: see README.md.

class FakeSession : GInterface0
{
	public List<string> Calls = new List<string>();
	int n;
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
	public bool SendOrder(FXOrder o) { o.ClientOrderId = "open" + (++n); Calls.Add("open " + o.Side + " " + o.Volume + " px=" + o.RequestedPrice.ToString(CultureInfo.InvariantCulture)); return true; }
	public bool CloseOrder(FXOrder o) { o.ClientOrderId = "cl" + (++n); Calls.Add("close #" + o.ExchangeOrderId); return true; }
	public bool CancelOrder(FXOrder o) => true;
	public bool CloseOrderPart(FXOrder o, double v) => false;
	public void SaveToRegistry(string k) { }
	public void LoadFromRegistry(string k) { }
	public GClass47 GetSymbolByName(string s) => null;
	public void WriteToLog(string m) { }
	public double Equity = 9998.5;
	public double GetBalance() => 10000; public double GetEquity() => Equity; public double GetMargin() => 0; public double GetLeverage() => 100;
}

static class P
{
	static int fails;
	static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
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
		public string Log => string.Join("\n", S.ActivityLog);
		public bool Has(string text) => S.ActivityLog.Any(l => l.Contains(text));
		public int Count(string text) => S.ActivityLog.Count(l => l.Contains(text));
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
		s.CandleFilters = true; // the box switched on: the tests below switch the features themselves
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

	// A signal of `points` on one side, the way OnFastNewQuote leaves it (fast spread 2 points).
	static void Signal(Rig r, double buyDiff, double sellDiff)
	{
		r.Ins.CurrBuyDiff = buyDiff; r.Ins.CurrSellDiff = sellDiff; r.Ins.CurrSpreadFast = 2;
		r.Ins.ProcessingOrder = false;
		r.S.CheckForOpen(r.Ins, r.Ins.CurrBid, r.Ins.CurrAsk);
	}

	// Candles of 60 s, each from 4 ticks (open, high, low, close), oldest first, in the past.
	static readonly DateTime T0 = new DateTime(2026, 1, 5, 8, 0, 0, DateTimeKind.Utc);

	static void Feed(MarketCandles c, IList<double[]> ohlc, DateTime? start = null)
	{
		DateTime t = start ?? T0;
		foreach (double[] k in ohlc)
		{
			c.Add(t, k[0]); c.Add(t.AddSeconds(10), k[1]); c.Add(t.AddSeconds(20), k[2]); c.Add(t.AddSeconds(50), k[3]);
			t = t.AddSeconds(60);
		}
		c.Add(t, ohlc.Last()[3]); // closes the last candle
	}

	// Rising (dir 1, 10 points a candle) / falling (-1) / flat (0) market with a zigzag of +-40 points
	// every 8 candles, so that a trend has real pullbacks (swing highs and lows).
	static List<double[]> Trend(int candles, int dir, double start = 1.10000)
	{
		var list = new List<double[]>();
		double prevClose = start;
		for (int i = 0; i < candles; i++)
		{
			int phase = i % 8;
			double zig = (phase < 4 ? phase : 8 - phase) * 0.00020 - 0.00040;
			double close = Math.Round(start + dir * i * 0.00010 + zig, 5);
			double open = prevClose;
			list.Add(new[] { open, Math.Round(Math.Max(open, close) + 0.00003, 5), Math.Round(Math.Min(open, close) - 0.00003, 5), close });
			prevClose = close;
		}
		return list;
	}

	static void Main()
	{
		System.IO.Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);

		Console.WriteLine("1) candles: aggregation, gaps, true range");
		{
			var c = new MarketCandles();
			c.Configure(60, 3, 3, "SMA", 1, 0.5);
			DateTime t = T0;
			Check(!c.Add(t, 1.0) && !c.Add(t.AddSeconds(30), 1.5) && !c.Add(t.AddSeconds(31), 0.8) && !c.Add(t.AddSeconds(59), 1.2), "ticks inside one minute do not close a candle");
			Check(c.Add(t.AddSeconds(60), 1.3), "first tick of the next minute closes it");
			var k = c.ClosedCandles()[0];
			Check(k.Open == 1.0 && k.High == 1.5 && k.Low == 0.8 && k.Close == 1.2 && k.Ticks == 4, "OHLC 1.0/1.5/0.8/1.2 from 4 ticks");
			c.Add(t.AddSeconds(70), 1.4);
			c.Add(t.AddSeconds(600), 2.0); // gap of 8 minutes
			c.Add(t.AddSeconds(610), 2.1);
			c.Add(t.AddSeconds(660), 2.1);
			var all = c.ClosedCandles();
			Check(all.Length == 3, "3 closed candles (empty minutes are not candles): " + all.Length);
			Check(Math.Abs(MarketCandles.TrueRange(all, 1) - Math.Max(1.4 - 1.3, Math.Max(Math.Abs(1.4 - 1.2), Math.Abs(1.3 - 1.2)))) < 1e-12, "true range uses the previous close when candles follow each other");
			Check(Math.Abs(MarketCandles.TrueRange(all, 2) - (2.1 - 2.0)) < 1e-12, "after a gap the true range is high - low only (no weekend-gap candle)");
			c.Configure(120, 3, 3, "SMA", 1, 0.5);
			Check(c.ClosedCandles().Length == 0, "a new timeframe drops the candles");
		}

		Console.WriteLine("2) ATR(14) Wilder, EMA / SMA against an independent calculation");
		{
			var c = new MarketCandles();
			c.Configure(60, 14, 20, "EMA", 3, 0.5);
			var data = Trend(40, 1);
			Feed(c, data);
			var candles = c.ClosedCandles();
			Check(candles.Length == 40, "40 candles");
			double atr = 0;
			for (int i = 0; i < candles.Length; i++)
			{
				double tr = candles[i].High - candles[i].Low;
				if (i > 0) tr = Math.Max(tr, Math.Max(Math.Abs(candles[i].High - candles[i - 1].Close), Math.Abs(candles[i].Low - candles[i - 1].Close)));
				atr = i < 14 ? atr + tr / 14 : (atr * 13 + tr) / 14;
			}
			var s = c.Get();
			Check(Math.Abs(s.Atr - atr) < 1e-12, "ATR " + (s.Atr / Pt).ToString("0.00", Inv) + " points = reference " + (atr / Pt).ToString("0.00", Inv));
			double ema = candles.Take(20).Average(x => x.Close);
			for (int i = 20; i < 40; i++) ema = candles[i].Close * 2.0 / 21 + ema * (1 - 2.0 / 21);
			Check(Math.Abs(s.Ma - ema) < 1e-12, "EMA20 = reference");
			c.Configure(60, 14, 20, "SMA", 3, 0.5);
			Check(Math.Abs(c.Get().Ma - candles.Skip(20).Average(x => x.Close)) < 1e-12, "SMA20 = average of the last 20 closes");
			var few = new MarketCandles();
			few.Configure(60, 14, 20, "EMA", 3, 0.5);
			Feed(few, Trend(10, 1));
			Check(few.Get().Atr == 0 && few.Get().Trend == MarketCandles.TrendState.WarmingUp, "10 candles: no ATR yet, trend warming up");
		}

		Console.WriteLine("3) swing points and trend");
		{
			var up = new MarketCandles(); up.Configure(60, 14, 50, "EMA", 3, 0.5); Feed(up, Trend(120, 1));
			var su = up.Get();
			Check(su.Trend == MarketCandles.TrendState.Bullish, "rising market: BULLISH (" + su.Structure + ": " + su.StructureWhy + ", " + su.DistanceAtr.ToString("0.0", Inv) + " ATR)");
			Check(!double.IsNaN(su.SwingHigh) && !double.IsNaN(su.PrevSwingHigh) && su.SwingHigh > su.PrevSwingHigh && su.SwingLow > su.PrevSwingLow, "higher swing highs and lows found");
			var dn = new MarketCandles(); dn.Configure(60, 14, 50, "EMA", 3, 0.5); Feed(dn, Trend(120, -1, 1.20000));
			var sd = dn.Get();
			Check(sd.Trend == MarketCandles.TrendState.Bearish, "falling market: BEARISH (" + sd.Structure + ": " + sd.StructureWhy + ")");
			var flat = new MarketCandles(); flat.Configure(60, 14, 50, "EMA", 3, 0.5); Feed(flat, Trend(120, 0));
			var sf = flat.Get();
			Check(sf.Trend == MarketCandles.TrendState.Neutral, "range: NEUTRAL (" + sf.Structure + ", " + sf.DistanceAtr.ToString("0.0", Inv) + " ATR)");
			var warm = new MarketCandles(); warm.Configure(60, 14, 50, "EMA", 3, 0.5); Feed(warm, Trend(49, 1));
			Check(warm.Get().Trend == MarketCandles.TrendState.WarmingUp && warm.Get().Needed == 50, "49 of 50 candles: warming up");
			// Hysteresis: a trend in place holds down to half the strength; a new one needs the full strength.
			double d = su.DistanceAtr;
			up.Configure(60, 14, 50, "EMA", 3, d * 1.5);
			Check(up.Get().Trend == MarketCandles.TrendState.Bullish, "in place: holds at " + d.ToString("0.0", Inv) + " ATR with strength " + (d * 1.5).ToString("0.0", Inv) + " (above half)");
			var fresh = new MarketCandles(); fresh.Configure(60, 14, 50, "EMA", 3, 1000); Feed(fresh, Trend(120, 1));
			fresh.Configure(60, 14, 50, "EMA", 3, d * 1.5);
			Check(fresh.Get().Trend == MarketCandles.TrendState.Neutral, "new: not BULLISH below the full strength");
			up.Configure(60, 14, 50, "EMA", 3, d * 2.5);
			Check(up.Get().Trend == MarketCandles.TrendState.Neutral, "in place: ends below half the strength");
			// Structure: a close above the last swing high is a break up even without HH/HL.
			var bk = new MarketCandles(); bk.Configure(60, 3, 3, "SMA", 1, 0.0);
			Feed(bk, new List<double[]> { new[] { 1.0, 1.0, 1.0, 1.0 }, new[] { 1.0, 1.2, 1.0, 1.1 }, new[] { 1.1, 1.1, 0.9, 1.0 }, new[] { 1.0, 1.1, 1.0, 1.05 }, new[] { 1.05, 1.3, 1.05, 1.25 } });
			Check(bk.Get().Structure == "up" && bk.Get().StructureWhy.Contains("broke above"), "close 1.25 above swing high 1.2: structure up (" + bk.Get().StructureWhy + ")");
		}

		Console.WriteLine("4) DiffToOpen raised to the average candle size");
		{
			var r = Make();
			r.S.CandleDiffFactor = 1.0;
			r.Ins.DiffToOpen = 10;
			Feed(r.Ins.Market.Candles, Trend(20, 0));
			double atrPts = r.Ins.Market.Candles.Get().Atr / Pt;
			Check(atrPts > 10, "average candle " + atrPts.ToString("0.0", Inv) + " points > DiffToOpen 10");
			Signal(r, atrPts - 1, 0);
			Check(r.SlowT.Calls.Count == 0, "signal of ATR - 1 points: not opened");
			Signal(r, atrPts + 1, 0);
			Check(r.SlowT.Calls.Count == 1 && r.SlowT.Calls[0].StartsWith("open BUY"), "signal of ATR + 1 points: BUY sent");
			string sig = r.S.ActivityLog.First(l => l.Contains("difference"));
			Check(sig.Contains("(" + atrPts.ToString("F1") + ")") && sig.Contains("raised to the candle size"), "signal line shows the effective DiffToOpen: " + sig.Substring(sig.IndexOf("Buy")).Substring(0, 60));
			var pySignal = new Regex(@"(Buy|Sell) difference (-?\d+(?:\.\d+)?)\((-?\d+(?:\.\d+)?)\) points detected on (\S+?)\[.*?Spread Fast/Slow:\s*(-?\d+(?:\.\d+)?)/(-?\d+(?:\.\d+)?)", RegexOptions.IgnoreCase);
			Check(pySignal.IsMatch(sig), "signal line still matches cli/daaslab.py's _SIGNAL");
			var r2 = Make();
			r2.S.CandleDiffFactor = 0.0;
			Feed(r2.Ins.Market.Candles, Trend(20, 0));
			Signal(r2, 31, 0);
			Check(r2.SlowT.Calls.Count == 1, "factor 0 (off): DiffToOpen 30 as configured, 31 opens");
			var r3 = Make();
			r3.S.CandleDiffFactor = 1.0;
			Signal(r3, 31, 0);
			Check(r3.SlowT.Calls.Count == 1, "no candles yet: configured DiffToOpen applies");
			var r4 = Make();
			r4.S.CandleDiffFactor = 0.5;
			r4.Ins.DiffUnits = "Percent"; r4.Ins.DiffToOpen = 0.0001;
			Feed(r4.Ins.Market.Candles, Trend(20, 0));
			var s4 = r4.Ins.Market.Candles.Get();
			double pct = 0.5 * s4.Atr / s4.Close * 100.0;
			Signal(r4, pct * 0.9, 0);
			Check(r4.SlowT.Calls.Count == 0, "percent units: below 0.5 x ATR in % (" + pct.ToString("0.#####", Inv) + "%) not opened");
			Signal(r4, pct * 1.1, 0);
			Check(r4.SlowT.Calls.Count == 1, "percent units: above it opened");
		}

		Console.WriteLine("5) trend filter: sides, combination with the instrument's direction, skipped signals logged");
		{
			var r = Make();
			r.S.TrendFilter = true;
			Feed(r.Ins.Market.Candles, Trend(120, 1));
			Signal(r, 0, 50);
			Check(r.SlowT.Calls.Count == 0, "BULLISH: SELL signal not opened");
			Check(r.Has("Sell signal 50.0 points on EURUSD not opened: trend BULLISH, buy only."), "skip logged: " + r.S.ActivityLog.FirstOrDefault());
			Signal(r, 0, 51);
			Check(r.Count("not opened: trend") == 1, "skip logged at most once a minute");
			Signal(r, 50, 0);
			Check(r.SlowT.Calls.Count == 1 && r.SlowT.Calls[0].StartsWith("open BUY"), "BULLISH: BUY signal opened");
			Check(r.S.ActivityLog.First(l => l.Contains("difference")).Contains("Trend: BULLISH"), "signal line names the trend");
			var b = Make();
			b.S.TrendFilter = true;
			Feed(b.Ins.Market.Candles, Trend(120, -1, 1.20000));
			Signal(b, 50, 0);
			Check(b.SlowT.Calls.Count == 0, "BEARISH: BUY not opened");
			Signal(b, 0, 50);
			Check(b.SlowT.Calls.Count == 1 && b.SlowT.Calls[0].StartsWith("open SELL"), "BEARISH: SELL opened");
			var n = Make();
			n.S.TrendFilter = true;
			Feed(n.Ins.Market.Candles, Trend(120, 0));
			Signal(n, 0, 50);
			Check(n.SlowT.Calls.Count == 1, "NEUTRAL: SELL opened");
			n.Ins.ProcessingOrder = false; n.S.lstOpenedOrders.Clear();
			Signal(n, 50, 0);
			Check(n.SlowT.Calls.Count == 2, "NEUTRAL: BUY opened");
			var w = Make();
			w.S.TrendFilter = true;
			Feed(w.Ins.Market.Candles, Trend(10, 1));
			Signal(w, 0, 50);
			Check(w.SlowT.Calls.Count == 1, "warming up: no restriction");
			var m = Make();
			m.S.TrendFilter = true;
			m.Ins.allowedDirection = AllowedOpenDirection.SellOnly;
			Feed(m.Ins.Market.Candles, Trend(120, 1));
			Signal(m, 50, 0);
			Signal(m, 0, 50);
			Check(m.SlowT.Calls.Count == 0, "instrument SellOnly + trend BULLISH: nothing opens (both must allow a side)");
			Check(!m.Has("Buy signal"), "a BUY the instrument itself forbids is not reported as a trend skip");
			var off = Make();
			Feed(off.Ins.Market.Candles, Trend(120, 1));
			Signal(off, 0, 50);
			Check(off.SlowT.Calls.Count == 1, "TrendFilter off: SELL opens in a rising market (as before)");
		}

		Console.WriteLine("6) trading hours (PC clock)");
		{
			Func<string, string, string, bool> opens = (start, stop, now) =>
			{
				var r = Make();
				r.S.TimeToStartTrade = TimeSpan.Parse(start, Inv); r.S.TimeToStopTrade = TimeSpan.Parse(stop, Inv);
				DateTime clock = DateTime.Today.Add(TimeSpan.Parse(now, Inv));
				r.S.ClockSource = () => clock;
				Signal(r, 50, 0);
				return r.SlowT.Calls.Count == 1;
			};
			Check(opens("00:00", "00:00", "03:00"), "00:00-00:00: no limit");
			Check(opens("00:00", "08:00", "07:59"), "00:00-08:00 at 07:59: opens (00:00 used to switch the filter off)");
			Check(!opens("00:00", "08:00", "08:01"), "00:00-08:00 at 08:01: blocked (used to open)");
			Check(opens("22:00", "00:00", "23:00") && !opens("22:00", "00:00", "21:00"), "22:00-00:00: 23:00 opens, 21:00 blocked");
			Check(opens("22:00", "06:00", "02:00") && !opens("22:00", "06:00", "12:00"), "overnight 22:00-06:00: 02:00 opens, 12:00 blocked");
			Check(opens("08:00", "20:00", "08:00") && opens("08:00", "20:00", "20:00") && !opens("08:00", "20:00", "20:00:01"), "08:00-20:00: both ends inclusive");
			Check(opens("09:00", "09:00", "15:00"), "start = stop (09:00-09:00): no limit");
			var r2 = Make();
			r2.S.TimeToStartTrade = TimeSpan.FromHours(8); r2.S.TimeToStopTrade = TimeSpan.FromHours(20);
			DateTime c2 = DateTime.Today.AddHours(21);
			r2.S.ClockSource = () => c2;
			Signal(r2, 50, 0);
			Check(r2.Has("Buy signal 50.0 points on EURUSD not opened: outside the trading hours 08:00-20:00"), "blocked signal logged with the hours");
		}

		Console.WriteLine("7) news filter");
		{
			var hit = new NewsHit { Title = "Non-Farm Employment Change", Currency = "USD", Time = DateTime.Now, WindowStart = DateTime.Now.AddMinutes(-3), WindowEnd = DateTime.Now.AddMinutes(3) };
			Func<int, bool, Rig> run = (action, inNews) =>
			{
				var r = Make();
				r.S.UseNewsFilter = true; r.S.NewsAction = action;
				r.S.NewsNowSource = names => inNews ? hit : null;
				Signal(r, 50, 0);
				return r;
			};
			Check(run(1, true).SlowT.Calls.Count == 0, "Don't trade on news, inside a window: blocked");
			Check(run(1, true).Has("not opened: news 'Non-Farm Employment Change' (USD)"), "blocked signal logged with the event");
			Check(run(1, false).SlowT.Calls.Count == 1, "Don't trade on news, no news: opens");
			Check(run(0, false).SlowT.Calls.Count == 0 && run(0, false).Has("entries only around news"), "Trade on news, no news: blocked and logged");
			Check(run(0, true).SlowT.Calls.Count == 1, "Trade on news, inside a window: opens");
			var names = new List<string>();
			var r3 = Make();
			r3.S.UseNewsFilter = true; r3.S.NewsAction = 1; r3.S.suffix = ".cash"; r3.Ins.Name = "US30";
			r3.S.NewsNowSource = x => { names.AddRange(x); return null; };
			Signal(r3, 50, 0);
			Check(names.Contains("US30") && names.Contains("US30.cash"), "asks with the instrument name and the broker symbol: " + string.Join(",", names));
		}

		Console.WriteLine("8) news matching (indices, metals, oil) and calendar parsing");
		{
			Check(NewsMatch.Affects("EURUSD", "USD") && NewsMatch.Affects("EURUSD", "EUR") && !NewsMatch.Affects("EURUSD", "JPY"), "FX pair: both currencies, nothing else");
			Check(new[] { "US30", "US30.cash", "NAS100", "UsaInd", "UsaTec", "Usa500", "US500", "SPX500", "XAUUSD", "GOLD", "XAGUSD", "USOIL", "WTI", "DJ30" }.All(x => NewsMatch.Affects(x, "USD")), "USD news: US indices, gold, silver, oil");
			Check(!NewsMatch.Affects("AUS200", "USD") && NewsMatch.Affects("AUS200", "AUD") && !NewsMatch.Affects("GER40", "USD") && NewsMatch.Affects("GER40", "EUR") && NewsMatch.Affects("DE40", "EUR") && NewsMatch.Affects("UK100", "GBP") && NewsMatch.Affects("JP225", "JPY"), "AUS200 is AUD not USD; GER40/DE40 EUR; UK100 GBP; JP225 JPY");
			Check(!NewsMatch.Affects("ES35", "USD") && !NewsMatch.Affects("UKOIL", "GBP") && NewsMatch.Affects("anything", "All"), "no short-code false matches (ES35, UKOIL); ALL matches everything");
			string xml = "<weeklyevents>"
				+ Ev("Non-Farm Employment Change", "USD", "11-06-2026", "1:30pm", "High", "65K", "29K")
				+ Ev("Bank Holiday", "JPY", "11-03-2026", "All Day", "Holiday", "", "")
				+ Ev("Trade Talks", "CNY", "11-04-2026", "Tentative", "Medium", "", "")
				+ Ev("FOMC Member Speaks", "USD", "11-05-2026", "4:00pm", "Non-Economic", "", "")
				+ Ev("CPI m/m", "EUR", "11-05-2026", "10:00am", "Medium", "&lt;0.3%", "0.2%")
				+ "</weeklyevents>";
			var cal = new GClass6();
			Check(cal.Parse(xml, out string err) && cal.Count == 3 && cal.Skipped == 2, "All Day / Tentative skipped, the other 3 kept (used to abort the load): " + cal.Count + " kept, " + cal.Skipped + " skipped " + err);
			var nfp = cal.First(e => e.string_0.StartsWith("Non-Farm"));
			DateTime local = TimeZoneInfo.ConvertTimeFromUtc(new DateTime(2026, 11, 6, 13, 30, 0, DateTimeKind.Utc), TimeZoneInfo.Local);
			Check(nfp.dateTime_0 == local && nfp.string_1 == "USD" && nfp.impact_0.ToString() == "High" && nfp.double_0 == 65 && nfp.double_1 == 29, "NFP 13:30 UTC = " + nfp.dateTime_0.ToString("dd.MM HH:mm", Inv) + " PC time, High, 65 / 29");
			Check(cal.First(e => e.string_0.StartsWith("FOMC")).impact_0.ToString() == "None", "unknown impact (Non-Economic) -> None instead of an error");
			Check(cal.First(e => e.string_0.StartsWith("CPI")).double_0 == 0.3, "forecast '<0.3%' read as 0.3");
			Check(!new GClass6().Parse("<broken", out string e2) && e2.Length > 0, "broken XML reported, not thrown");
		}

		Console.WriteLine("9) main window news list: window, matching, count");
		{
			var mf = (MainForm)FormatterServices.GetUninitializedObject(typeof(MainForm));
			GC.SuppressFinalize(mf);
			var list = new List<GClass16>();
			var opts = new GClass88 { SecondsPrior = 180, SecondsAfter = 120 };
			typeof(MainForm).GetField("list_2", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(mf, list);
			typeof(MainForm).GetField("gclass88_0", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(mf, opts);
			DateTime now = DateTime.Now;
			list.Add(new GClass16 { bool_0 = true, string_0 = "NFP", string_1 = "USD", dateTime_0 = now.AddSeconds(100) });
			list.Add(new GClass16 { bool_0 = true, string_0 = "ECB", string_1 = "EUR", dateTime_0 = now.AddSeconds(-100) });
			list.Add(new GClass16 { bool_0 = false, string_0 = "BoJ", string_1 = "JPY", dateTime_0 = now });
			list.Add(new GClass16 { bool_0 = true, string_0 = "RBA", string_1 = "AUD", dateTime_0 = now.AddHours(5) });
			Check(mf.NewsEventNow(new[] { "UsaInd" })?.Title == "NFP", "100 s before NFP (window 180 s): UsaInd blocked (used to need 'USD' in the name)");
			Check(mf.NewsEventNow(new[] { "GER40" })?.Title == "ECB", "100 s after ECB (window 120 s): GER40 blocked");
			Check(mf.NewsEventNow(new[] { "USDJPY" })?.Title == "NFP", "USDJPY: NFP (BoJ is switched off)");
			Check(mf.NewsEventNow(new[] { "AUS200" }) == null, "AUS200: RBA is in 5 h, nothing now");
			Check(mf.NewsEventNext(new[] { "AUS200" })?.Title == "RBA", "next for AUS200: RBA");
			Check(mf.method_32("EURUSD"), "method_32 (other strategy types) uses the same lookup");
			Check(mf.NewsEventCount() == 3, "3 switched-on events not over yet");
			opts.UnitsAfter = 1; // milliseconds
			Check(mf.NewsEventNow(new[] { "GER40" }) == null, "after window in ms (120 ms): ECB 100 s ago is over");
		}

		Console.WriteLine("10) trade logs: P/L at open, result at close");
		{
			var r = Make();
			SetSlow(r, 1.10000, 1.10002);
			r.Ins.Market.FastBid = 1.10040; r.Ins.Market.FastAsk = 1.10042;
			r.Ins.tempId = "T1";
			r.S.lstOrdersSent.Add(new FXOrder { ClientOrderId = "T1", RequestedPrice = 1.10002, Side = ordSide.BUY, TimeSent = DateTime.Now });
			var fill = new FXOrder { ClientOrderId = "T1", Status = ordStatus.FILLED, ExchangeOrderId = "501", Symbol = "EURUSD", Side = ordSide.BUY, Volume = 1, FilledQty = 1, FillPrice = 1.10003, Comment = "" };
			r.S.ProcessOrder(r.S.SlowSession, fill);
			string open = r.S.ActivityLog.FirstOrDefault(l => l.Contains("P/L at open")) ?? "(none)";
			Check(open.Contains("Order #501[EURUSD] P/L at open: -3.0 points") && open.Contains("spread 2.0, slippage 1") && open.Contains("at the fast feed's price +37.0 points") && open.Contains("Balance 10000.00, equity 9998.50"), "open: " + open.Substring(open.IndexOf("Order")));
			string opened = r.S.ActivityLog.First(l => l.Contains("was opened"));
			var pyOpened = new Regex(@"exoid:(\d+) (buy|sell) (\w+) (\d+(?:\.\d+)?) (\S+) at (\d+(?:\.\d+)?) was opened.*?Execution time:\s*(\d+) ms\.\s*Slippage:\s*(-?\d+(?:\.\d+)?)", RegexOptions.IgnoreCase);
			Check(pyOpened.IsMatch(opened) && !pyOpened.IsMatch(open), "'was opened' line unchanged for daaslab, the P/L line does not look like one");
			var o = r.S.lstOpenedOrders.Single();
			o.CreationDate = DateTime.Now.AddSeconds(-75);
			o.ClientOrderId = "close1"; o.TimeSent = DateTime.Now; o.RequestedPrice = 1.10020; r.Ins.tempId = "close1";
			var cfill = new FXOrder { ClientOrderId = "close1", Status = ordStatus.FILLED, ExchangeOrderId = "501", Symbol = "EURUSD", Side = ordSide.SELL, Volume = 1, FilledQty = 1, FillPrice = 1.10021, Profit = 18.0, Comission = -0.7 };
			r.S.ProcessOrder(r.S.SlowSession, cfill);
			string res = r.S.ActivityLog.FirstOrDefault(l => l.Contains("result:")) ?? "(none)";
			Check(res.Contains("Order #501[EURUSD] result: +18.0 points = +18.00") && res.Contains(", commission -0.70, open for 1 min 1") && res.Contains("Strategy P/L 17.30"), "close: " + res.Substring(res.IndexOf("Order")));
			var pyClosed = new Regex(@"Order #(\d+) was closed at price (\d+(?:\.\d+)?).*?Execution time:\s*(\d+) ms\.\s*Slippage:\s*(-?\d+(?:\.\d+)?)", RegexOptions.IgnoreCase);
			Check(r.S.ActivityLog.Any(l => pyClosed.IsMatch(l)) && !pyClosed.IsMatch(res), "'was closed at price' line unchanged, the result line does not look like one");
			var e = Make();
			e.S.emulatorMode = true;
			e.Ins.Market.FastBid = 1.10040; e.Ins.Market.FastAsk = 1.10042;
			Signal(e, 40, 0);
			Check(e.Has("P/L at open: -2.0 points"), "emulator open: P/L at open logged too");
		}

		Console.WriteLine("11) connection and price logs");
		{
			var r = Make();
			r.S.status = StrategyStatus.Running;
			Call(r.S, "MarketStart");
			typeof(OneLegStrategy).GetField("marketStartTime", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(r.S, DateTime.Now.AddMinutes(-2));
			Check(r.Has("Connections at start: fast feed FEED prices CONNECTED; trade account Broker prices CONNECTED, orders CONNECTED"), "connections logged at start");
			Check(r.Has("Trading hours: no limit"), "trading hours logged at start");
			r.Ins.Market.LastFastTick = DateTime.Now; r.Ins.lastTickReceiveTime = DateTime.Now;
			Call(r.S, "MarketTimer");
			r.FastQ.Status = ConnectionStatus.DISCONNECTED;
			Call(r.S, "MarketTimer");
			Check(r.Has("Connection: fast feed FEED (prices) DISCONNECTED (was connected for") && r.Has("no fast prices: no new entries"), "fast feed drop logged with the effect");
			r.FastQ.Status = ConnectionStatus.CONNECTED;
			Call(r.S, "MarketTimer");
			Check(r.Has("Connection: fast feed FEED (prices) CONNECTED again after"), "fast feed back logged with the down time");
			r.S.lstOpenedOrders.Add(new FXOrder { ExchangeOrderId = "9", Symbol = "EURUSD" });
			r.SlowT.Status = ConnectionStatus.BROKEN;
			Call(r.S, "MarketTimer");
			Check(r.Has("Connection: trade account Broker (orders) BROKEN") && r.Has("orders can be neither opened nor closed. 1 open order."), "trade connection drop logged with the open orders");
			r.SlowQ.Status = ConnectionStatus.DISCONNECTED;
			Call(r.S, "MarketTimer");
			Check(r.Has("trade account Broker (prices) DISCONNECTED") && r.Has("open orders are not managed"), "trade account prices drop logged");
			r.SlowQ.Status = ConnectionStatus.CONNECTED; r.SlowT.Status = ConnectionStatus.CONNECTED;
			Call(r.S, "MarketTimer");
			r.Ins.Market.LastFastTick = DateTime.Now.AddSeconds(-31);
			Call(r.S, "MarketTimer");
			Check(r.Has("Prices: no price for EURUSD from the fast feed FEED for 31"), "fast prices silent for 30 s while connected: logged");
			Call(r.S, "MarketTimer");
			Check(r.Count("Prices: no price for EURUSD from the fast feed") == 1, "logged once");
			r.Ins.Market.LastFastTick = DateTime.Now;
			Call(r.S, "MarketTimer");
			Check(r.Has("Prices: EURUSD prices from the fast feed FEED are back."), "prices back logged");
			r.S.TimeToStartTrade = TimeSpan.FromHours(8); r.S.TimeToStopTrade = TimeSpan.FromHours(20);
			DateTime clock = DateTime.Today.AddHours(19).AddMinutes(59);
			r.S.ClockSource = () => clock;
			Call(r.S, "MarketTimer");
			clock = DateTime.Today.AddHours(20).AddMinutes(1);
			Call(r.S, "MarketTimer");
			Check(r.Has("Trading hours 08:00-20:00 ended: no new entries until 08:00"), "end of trading hours logged");
			var hit = new NewsHit { Title = "NFP", Currency = "USD", Time = DateTime.Now, WindowStart = DateTime.Now.AddMinutes(-3), WindowEnd = DateTime.Now.AddMinutes(3) };
			NewsHit current = null;
			r.S.UseNewsFilter = true; r.S.NewsAction = 1;
			r.S.NewsNowSource = x => current;
			Call(r.S, "MarketTimer");
			current = hit;
			Call(r.S, "MarketTimer");
			Check(r.Has("News filter: no new entries on EURUSD until"), "news window start logged");
			current = null;
			Call(r.S, "MarketTimer");
			Check(r.Has("News filter: news window over, entries on EURUSD allowed again."), "news window end logged");
		}

		Console.WriteLine("12) settings: defaults, limits, registry round trip, clone");
		{
			var s0 = new OneLegStrategy(new List<PendingAlert>());
			Check(s0.CandleTimeframeSec == 60 && s0.CandleAtrPeriod == 14 && s0.CandleDiffFactor == 0 && !s0.TrendFilter && s0.TrendMaType == "EMA" && s0.TrendMaPeriod == 50 && s0.TrendSwingBars == 3 && s0.TrendStrengthAtr == 0.5 && !s0.CandleFilters, "defaults box off / 60 s / ATR14 / factor 0 (off) / trend off / EMA50 / 3 bars / 0.5 ATR");
			s0.CandleTimeframeSec = 1; s0.TrendMaType = "wma"; s0.TrendMaPeriod = 9999; s0.CandleDiffFactor = -1;
			Check(s0.CandleTimeframeSec == 5 && s0.TrendMaType == "EMA" && s0.TrendMaPeriod == 500 && s0.CandleDiffFactor == 0, "limits: timeframe >= 5 s, MA type EMA/SMA, MA <= 500, factor >= 0");
			var s = new OneLegStrategy(new List<PendingAlert>()) { label = "market_test" };
			s.CandleFilters = true; s.CandleTimeframeSec = 120; s.CandleAtrPeriod = 10; s.CandleDiffFactor = 1.25; s.TrendFilter = true; s.TrendMaType = "SMA"; s.TrendMaPeriod = 30; s.TrendSwingBars = 2; s.TrendStrengthAtr = 0.75;
			string key = "Software\\DAAS_market_test\\Strategy0";
			s.saveToRegistry(key);
			var s2 = new OneLegStrategy(new List<PendingAlert>());
			s2.loadFromRegistry(key);
			Check(s2.CandleFilters && s2.CandleTimeframeSec == 120 && s2.CandleAtrPeriod == 10 && s2.CandleDiffFactor == 1.25 && s2.TrendFilter && s2.TrendMaType == "SMA" && s2.TrendMaPeriod == 30 && s2.TrendSwingBars == 2 && s2.TrendStrengthAtr == 0.75, "saved and loaded");
			var c = new OneLegStrategy(s2);
			Check(c.CandleFilters && c.CandleDiffFactor == 1.25 && c.TrendFilter && c.TrendMaType == "SMA", "clone copies the settings");
			try { Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree("Software\\DAAS_market_test", false); } catch { }
			var old = new OneLegStrategy(new List<PendingAlert>());
			using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\DAAS_market_test\\Old")) { k.SetValue("label", "old"); }
			old.loadFromRegistry("Software\\DAAS_market_test\\Old");
			Check(old.CandleDiffFactor == 0 && !old.TrendFilter && old.CandleTimeframeSec == 60 && !old.CandleFilters, "an older configuration loads with both features off (box off)");
			var oldTrend = new OneLegStrategy(new List<PendingAlert>());
			using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\DAAS_market_test\\OldTrend")) { k.SetValue("label", "oldtrend"); k.SetValue("TrendFilter", "True"); }
			oldTrend.loadFromRegistry("Software\\DAAS_market_test\\OldTrend");
			Check(oldTrend.TrendFilter && oldTrend.CandleFilters, "a configuration from before the checkbox that uses the trend filter loads with the box on");
			var saidOff = new OneLegStrategy(new List<PendingAlert>());
			using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\DAAS_market_test\\Off")) { k.SetValue("label", "off"); k.SetValue("TrendFilter", "True"); k.SetValue("CandleFilters", "False"); }
			saidOff.loadFromRegistry("Software\\DAAS_market_test\\Off");
			Check(saidOff.TrendFilter && !saidOff.CandleFilters, "box saved as off stays off (trend setting kept)");
			try { Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree("Software\\DAAS_market_test", false); } catch { }
		}

		Console.WriteLine("13) candles while stopped, and from the running fast feed");
		{
			var r = Make();
			r.S.TrendFilter = true;
			var sym = new GClass47(1, "EURUSD", 1, 5) { double_4 = 1.10010, double_5 = 1.10012 };
			r.S.FeedIdleQuote(r.S.FastSession, sym);
			Check(r.Ins.Market.FastBid == 1.10010 && r.Ins.Market.LastFastTick == DateTime.MinValue, "stopped: quote goes into the candles only");
			r.S.FeedIdleQuote(r.S.SlowSession, new GClass47(1, "EURUSD", 1, 5) { double_4 = 2, double_5 = 2 });
			Check(r.Ins.Market.FastBid == 1.10010, "quotes of other sessions ignored");
			var off = Make();
			off.S.FeedIdleQuote(off.S.FastSession, sym);
			Check(off.Ins.Market.FastBid == 0, "both features off: nothing is built");
			var run = Make();
			run.S.TrendFilter = true;
			run.S.OnFastNewQuote(sym);
			Check(run.Ins.Market.LastFastTick > DateTime.Now.AddSeconds(-5) && run.Ins.Market.FastAsk == 1.10012, "running: fast quote recorded for candles and logs");
		}

		Console.WriteLine("14) daas show / Telegram card lines, Telegram + CLI settings section");
		{
			var r = Make();
			r.S.TrendFilter = true; r.S.CandleDiffFactor = 1.0; r.Ins.DiffToOpen = 10;
			r.S.TimeToStartTrade = TimeSpan.FromHours(8); r.S.TimeToStopTrade = TimeSpan.FromHours(20);
			DateTime clock = DateTime.Today.AddHours(21);
			r.S.ClockSource = () => clock;
			r.S.UseNewsFilter = true; r.S.NewsAction = 1;
			r.S.NewsNowSource = x => null;
			r.S.NewsNextSource = x => new NewsHit { Title = "CPI", Currency = "USD", Time = DateTime.Today.AddDays(1).AddHours(13.5), WindowStart = DateTime.Today.AddDays(1).AddHours(13.45), WindowEnd = DateTime.Today.AddDays(1).AddHours(13.55) };
			Feed(r.Ins.Market.Candles, Trend(120, 1));
			var lines = r.S.MarketStatusLines();
			Console.WriteLine("     " + string.Join("\n     ", lines));
			Check(lines[0].Contains("Trading hours: 08:00-20:00 (outside: no new entries); news filter on (don't trade on news); trend filter on; DiffToOpen from candles 1 x ATR14"), "summary line");
			Check(lines[1].StartsWith("EURUSD: 120 candles of 60 s, average candle ") && lines[1].Contains("trend BULLISH (buy only)") && lines[1].Contains("(configured 10.0)") && lines[1].Contains("news next 'CPI' (USD)"), "instrument line");
			var sec = typeof(MainForm).GetMethod("Tg_SectionOf", BindingFlags.NonPublic | BindingFlags.Static);
			Check(new[] { "CandleFilters", "CandleTimeframeSec", "CandleAtrPeriod", "CandleDiffFactor", "TrendFilter", "TrendMaType", "TrendMaPeriod", "TrendSwingBars", "TrendStrengthAtr" }.All(n => (string)sec.Invoke(null, new object[] { n }) == "market"), "all 9 settings in the Telegram section 'Candles & trend' (not Timing / Entry)");
			var choices = (string[])typeof(MainForm).GetMethod("TgStringChoices", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { "TrendMaType" });
			Check(choices != null && choices.SequenceEqual(new[] { "EMA", "SMA" }), "TrendMaType offers EMA / SMA");
			var always = (string[])typeof(MainForm).GetField("TgAlwaysPersisted", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
			Check(always.Contains("CandleFilters") && always.Contains("CandleDiffFactor") && always.Contains("TrendStrengthAtr"), "listed by daas settings before the first save");
		}

		Console.WriteLine("15) safety fixes: news fails closed, no restart, one close per order, candles while the trade account is down, equity warning, load errors");
		{
			typeof(MainForm).GetField("NewsInstance", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, null);
			var n = Make();
			n.S.UseNewsFilter = true; n.S.NewsAction = 1;
			Signal(n, 50, 0);
			Check(n.SlowT.Calls.Count == 0 && n.Has("the news filter could not be checked"), "news filter without a news list blocks the entry (fails closed)");

			var st = Make();
			st.S.status = StrategyStatus.Running;
			st.Ins.ProcessingOrder = true; st.Ins.tempId = "T9";
			st.S.start();
			Check(st.Ins.ProcessingOrder && st.Ins.tempId == "T9" && st.Has("Start ignored"), "start() on a running strategy keeps the order in flight");

			var c = Make();
			c.SlowQ.SymbolsList.Add(new GClass47(1, "EURUSD", 1, 5) { double_4 = 1.10000, double_5 = 1.10002 });
			var o = new FXOrder { ExchangeOrderId = "700", Symbol = "EURUSD", Side = ordSide.BUY, Volume = 1, FillPrice = 1.10000, ClientOrderId = string.Empty, Comment = "c1" };
			c.S.lstOpenedOrders.Add(o);
			bool first = c.S.CloseOrderByMarket(o);
			bool second = c.S.CloseOrderByMarket(o);
			Check(first && !second && c.SlowT.Calls.Count(x => x.StartsWith("close")) == 1, "two close requests for one order send one close: " + string.Join(",", c.SlowT.Calls));
			var f = Make();
			f.SlowQ.SymbolsList.Add(new GClass47(1, "EURUSD", 1, 5) { double_4 = 1.10000, double_5 = 1.10002 });
			var fo = new FXOrder { ExchangeOrderId = "701", Symbol = "EURUSD", Side = ordSide.BUY, Volume = 1, FillPrice = 1.10000, ClientOrderId = string.Empty, Comment = "c1" };
			f.S.lstOpenedOrders.Add(fo);
			f.SlowT.Calls.Clear();
			Check(f.S.CloseOrderByMarket(fo) && fo.ClientOrderId.StartsWith("cl"), "the close's id is kept on the order (fills still match)");

			var d = Make();
			d.S.TrendFilter = true;
			d.SlowQ.Status = ConnectionStatus.DISCONNECTED;
			d.S.OnFastNewQuote(new GClass47(1, "EURUSD", 1, 5) { double_4 = 1.10010, double_5 = 1.10012 });
			Check(d.Ins.Market.LastFastTick > DateTime.Now.AddSeconds(-5) && d.Ins.Market.FastBid == 1.10010 && d.SlowT.Calls.Count == 0, "trade account prices down: fast quotes still build candles, nothing is traded");

			var e = Make();
			e.S.EnableEquityControl = true; e.S.MaxEquityLossPercent = 5; e.S.enabled = true;
			e.SlowQ.Equity = 0;
			typeof(OneLegStrategy).GetField("marketStartTime", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(e.S, DateTime.Now.AddMinutes(-2));
			e.S.CheckEquity();
			e.S.CheckEquity();
			Check(e.Count("Equity protection is INACTIVE") == 1, "equity protection without equity: warned once");
			var e2 = Make();
			e2.S.EnableEquityControl = true; e2.S.enabled = true;
			typeof(OneLegStrategy).GetField("marketStartTime", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(e2.S, DateTime.Now.AddMinutes(-2));
			e2.S.CheckEquity();
			Check(!e2.Has("INACTIVE"), "no warning while the account reports equity");

			using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\DAAS_market_test\\Bad")) { k.SetValue("label", "bad"); k.SetValue("LevelStart", "not a number"); }
			bool threw = false;
			try { new OneLegStrategy(new List<PendingAlert>()).loadFromRegistry("Software\\DAAS_market_test\\Bad"); } catch (Exception) { threw = true; }
			Check(threw, "a load error is passed on (MainForm then saves nothing), not swallowed");
			try { Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree("Software\\DAAS_market_test", false); } catch { }
		}

		Console.WriteLine("16) 'Use candles & trend' unticked: nothing built, nothing filtered, settings kept");
		{
			var r = Make();
			r.S.CandleFilters = false; r.S.TrendFilter = true; r.S.CandleDiffFactor = 2.0;
			var sym = new GClass47(1, "EURUSD", 1, 5) { double_4 = 1.10010, double_5 = 1.10012 };
			r.S.FeedIdleQuote(r.S.FastSession, sym);
			r.S.OnFastNewQuote(sym);
			Check(r.Ins.Market.Candles.ClosedCandles().Length == 0 && r.Ins.Market.Candles.Get().Candles == 0, "no candles are built");
			// A bearish market would stop buys and a 2 x ATR floor would raise DiffToOpen: with the box off neither applies.
			Feed(r.Ins.Market.Candles, Trend(80, -1));
			SetSlow(r, 1.10000, 1.10002);
			r.SlowT.Calls.Clear();
			Signal(r, 31, 0);
			Check(r.SlowT.Calls.Count == 1 && r.SlowT.Calls[0].StartsWith("open BUY"), "a buy just over the configured DiffToOpen opens: " + string.Join(",", r.SlowT.Calls));
			Check(r.S.MarketStatusLines()[0].Contains("candles & trend off"), "daas show / Telegram card say the box is off");
			r.S.status = StrategyStatus.Running;
			Call(r.S, "MarketStart");
			Check(r.Has("Candles & trend is switched off"), "start log says it is off while trend / factor are set");
			Check(r.S.TrendFilter && r.S.CandleDiffFactor == 2.0, "the trend and factor settings are kept");
		}

		Console.WriteLine(fails == 0 ? "ALL PASSED" : (fails + " FAILED"));
		Environment.Exit(fails == 0 ? 0 : 1);
	}

	static string Ev(string title, string country, string date, string time, string impact, string forecast, string previous)
	{
		return "<event><title>" + title + "</title><country>" + country + "</country><date><![CDATA[" + date + "]]></date><time><![CDATA[" + time + "]]></time><impact><![CDATA[" + impact + "]]></impact><forecast><![CDATA[" + forecast + "]]></forecast><previous><![CDATA[" + previous + "]]></previous><url>x</url></event>";
	}
}
