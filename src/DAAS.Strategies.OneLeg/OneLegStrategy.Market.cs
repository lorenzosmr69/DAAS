using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using FXCommonObjects;
using Microsoft.Win32;

namespace DAAS.Strategies.OneLeg;

// Market filters and diagnostics of One Leg.
//
// CandleFilters ("Use candles & trend", off for a new strategy) switches 1. and 2. on and off as a whole,
// keeping their settings; when it is off no candles are built.
//
// Candles (MarketCandles) are built per instrument from the fast feed's mid price, CandleTimeframeSec
// long. They are fed while the strategy is stopped too (MainForm calls FeedIdleQuote), so a strategy
// that starts has its candles already.
//
// 1. DiffToOpen floor. Trades stay open for a minute or two, so a price difference smaller than the
//    normal movement of a candle is noise. With CandleDiffFactor > 0 the difference needed to open is
//    at least CandleDiffFactor x ATR(CandleAtrPeriod) of the candles (the average candle size), in the
//    instrument's units (points, or percent of the price). The instrument's DiffToOpen stays the
//    minimum. 0 = off (the default).
//
// 2. Trend filter (TrendFilter). Each closed candle classifies the market (MarketCandles): BULLISH ->
//    buy only, BEARISH -> sell only, NEUTRAL -> both. Combined with the instrument's own allowed
//    direction (both have to allow a side). While there are not enough candles for the moving average
//    and the ATR the filter does not restrict anything (logged).
//
// 3. Entry filters checked once a signal is there: trading hours (TimeToStartTrade/TimeToStopTrade,
//    PC clock; equal times, e.g. both 00:00, = no limit) and the news filter. A signal a filter
//    blocks is logged (at most once a minute per instrument and reason), and every change of a
//    filter's state is logged by the 1 s timer.
//
// 4. Logs: P/L of every new order at the moment it opened (points, money, spread, slippage, and what
//    it makes at the fast feed's price), the result of every close, connection changes of the fast
//    feed and of the trade account (prices and orders separately), and prices that stop coming while
//    the connection says it is up.
public partial class OneLegStrategy
{
	private const int FastSilenceSec = 30;

	private const int SlowSilenceSec = 60;

	// Price gaps: a short gap is logged at most once every SilenceReportSec per instrument and source; the
	// gaps in between are counted and written as one summary line (a feed that pauses every minute used to
	// write two lines a minute and bury the rest of the log). A gap that lasts LongSilenceSec is always logged.
	private const int SilenceReportSec = 900;

	private const int LongSilenceSec = 300;

	private const int SkipLogSec = 60;

	private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

	private int int_CandleTimeframeSec = 60;

	private int int_CandleAtrPeriod = 14;

	private double double_CandleDiffFactor;

	private string string_TrendMaType = "EMA";

	private int int_TrendMaPeriod = 50;

	private int int_TrendSwingBars = 3;

	private double double_TrendStrengthAtr = 0.5;

	// Test seams: news lookups instead of the main window's news list (null = main window).
	public Func<string[], NewsHit> NewsNowSource;

	public Func<string[], NewsHit> NewsNextSource;

	public Func<int> NewsCountSource;

	// Test seam: the clock of the trading-hours filter (null = DateTime.Now).
	public Func<DateTime> ClockSource;

	private sealed class ConnWatch
	{
		public bool Known;

		public ConnectionStatus Last;

		public DateTime Since;
	}

	private readonly ConnWatch watchFastQuotes = new ConnWatch();

	private readonly ConnWatch watchSlowQuotes = new ConnWatch();

	private readonly ConnWatch watchSlowTrade = new ConnWatch();

	private DateTime marketStartTime = DateTime.MinValue;

	private bool? timeFilterInside;

	private bool equityUnknownLogged;

	// ---- Settings (strategy level, saved with the other strategy settings).

	// Candle length in seconds (5 s to 1 h). Trades are held for a minute or two: 60 s by default.
	public int CandleTimeframeSec
	{
		get
		{
			return int_CandleTimeframeSec;
		}
		set
		{
			int_CandleTimeframeSec = Math.Max(5, Math.Min(3600, value));
		}
	}

	// Candles of the ATR, the average candle size (14 = ATR(14)).
	public int CandleAtrPeriod
	{
		get
		{
			return int_CandleAtrPeriod;
		}
		set
		{
			int_CandleAtrPeriod = Math.Max(1, Math.Min(200, value));
		}
	}

	// DiffToOpen is at least this many ATRs (average candle sizes). 0 = off.
	public double CandleDiffFactor
	{
		get
		{
			return double_CandleDiffFactor;
		}
		set
		{
			double_CandleDiffFactor = Math.Max(0.0, Math.Min(100.0, value));
		}
	}

	// Trend filter on / off (off = the instrument's allowed direction only, as before).
	public bool TrendFilter { get; set; }

	// Master switch of the Candles & trend box: off = no candles, no DiffToOpen floor, no trend filter
	// (their settings are kept). A configuration saved before it existed loads it as on when it uses
	// either feature.
	public bool CandleFilters { get; set; }

	// "EMA" or "SMA".
	public string TrendMaType
	{
		get
		{
			return string_TrendMaType;
		}
		set
		{
			string_TrendMaType = string.Equals((value ?? string.Empty).Trim(), "SMA", StringComparison.OrdinalIgnoreCase) ? "SMA" : "EMA";
		}
	}

	// Candles of the moving average.
	public int TrendMaPeriod
	{
		get
		{
			return int_TrendMaPeriod;
		}
		set
		{
			int_TrendMaPeriod = Math.Max(2, Math.Min(500, value));
		}
	}

	// Candles on each side of a swing high / low.
	public int TrendSwingBars
	{
		get
		{
			return int_TrendSwingBars;
		}
		set
		{
			int_TrendSwingBars = Math.Max(1, Math.Min(20, value));
		}
	}

	// How far (in ATRs) the close must be beyond the moving average for a trend.
	public double TrendStrengthAtr
	{
		get
		{
			return double_TrendStrengthAtr;
		}
		set
		{
			double_TrendStrengthAtr = Math.Max(0.0, Math.Min(20.0, value));
		}
	}

	// The two features as they apply: switched on and the box switched on.
	private bool DiffFloorOn => CandleFilters && CandleDiffFactor > 0.0;

	private bool TrendOn => CandleFilters && TrendFilter;

	private bool MarketCandlesUsed => DiffFloorOn || TrendOn;

	private void MarketSave(RegistryKey key)
	{
		key.SetValue("CandleFilters", CandleFilters.ToString());
		key.SetValue("CandleTimeframeSec", CandleTimeframeSec.ToString(Inv));
		key.SetValue("CandleAtrPeriod", CandleAtrPeriod.ToString(Inv));
		key.SetValue("CandleDiffFactor", CandleDiffFactor.ToString(Inv));
		key.SetValue("TrendFilter", TrendFilter.ToString());
		key.SetValue("TrendMaType", TrendMaType);
		key.SetValue("TrendMaPeriod", TrendMaPeriod.ToString(Inv));
		key.SetValue("TrendSwingBars", TrendSwingBars.ToString(Inv));
		key.SetValue("TrendStrengthAtr", TrendStrengthAtr.ToString(Inv));
	}

	// Values missing from an older configuration keep the defaults (both features off).
	private void MarketLoad(RegistryKey key)
	{
		CandleTimeframeSec = (int)PartialRead(key, "CandleTimeframeSec", 60.0);
		CandleAtrPeriod = (int)PartialRead(key, "CandleAtrPeriod", 14.0);
		CandleDiffFactor = PartialRead(key, "CandleDiffFactor", 0.0);
		TrendFilter = string.Equals(key.GetValue("TrendFilter", "False").ToString(), "True", StringComparison.OrdinalIgnoreCase);
		TrendMaType = key.GetValue("TrendMaType", "EMA").ToString();
		TrendMaPeriod = (int)PartialRead(key, "TrendMaPeriod", 50.0);
		TrendSwingBars = (int)PartialRead(key, "TrendSwingBars", 3.0);
		TrendStrengthAtr = PartialRead(key, "TrendStrengthAtr", 0.5);
		object master = key.GetValue("CandleFilters");
		CandleFilters = (master != null) ? string.Equals(master.ToString(), "True", StringComparison.OrdinalIgnoreCase) : (CandleDiffFactor > 0.0 || TrendFilter);
	}

	// ---------------------------------------------------------------- candles

	private void MarketConfigure(InstrumentMarket m)
	{
		if (m.ConfTimeframe == CandleTimeframeSec && m.ConfAtr == CandleAtrPeriod && m.ConfMa == TrendMaPeriod && m.ConfMaType == TrendMaType && m.ConfSwing == TrendSwingBars && m.ConfStrength == TrendStrengthAtr)
		{
			return;
		}
		m.Candles.Configure(CandleTimeframeSec, CandleAtrPeriod, TrendMaPeriod, TrendMaType, TrendSwingBars, TrendStrengthAtr);
		m.ConfTimeframe = CandleTimeframeSec;
		m.ConfAtr = CandleAtrPeriod;
		m.ConfMa = TrendMaPeriod;
		m.ConfMaType = TrendMaType;
		m.ConfSwing = TrendSwingBars;
		m.ConfStrength = TrendStrengthAtr;
	}

	// Every fast-feed quote of the instrument (running strategy).
	private void MarketFastQuote(TInstrument ins, double bid, double ask)
	{
		InstrumentMarket m = ins.Market;
		m.LastFastTick = DateTime.Now;
		m.FastBid = bid;
		m.FastAsk = ask;
		if (!MarketCandlesUsed || !(bid > 0.0) || !(ask > 0.0))
		{
			return;
		}
		MarketConfigure(m);
		if (m.Candles.Add(DateTime.UtcNow, (bid + ask) / 2.0))
		{
			MarketOnCandle(ins);
		}
	}

	// A fast quote while the trade account's prices are down (running strategy): candles and the
	// fast-feed watch only, no trading decision.
	private void MarketFastOnly(GClass47 symbol)
	{
		if (symbol == null)
		{
			return;
		}
		string name = symbol.Name ?? string.Empty;
		string flat = name.Replace("/", string.Empty);
		string autoName = AutoMapping ? AutoFastInstrument(name) : null;
		foreach (TInstrument ins in lstInstruments.ToArray())
		{
			if (ins != null && (ins.Name == flat || ins.Name == name || (autoName != null && ins.Name == autoName)))
			{
				MarketFastQuote(ins, symbol.double_4, symbol.double_5);
			}
		}
	}

	// Quotes of every session while the strategy is stopped (MainForm): only the candles are built.
	public void FeedIdleQuote(FXSession session, GClass47 symbol)
	{
		if (!MarketCandlesUsed || session == null || session != FastSession || symbol == null || !(symbol.double_4 > 0.0) || !(symbol.double_5 > 0.0))
		{
			return;
		}
		string name = symbol.Name ?? string.Empty;
		string flat = name.Replace("/", string.Empty);
		string autoName = AutoMapping ? AutoFastInstrument(name) : null;
		foreach (TInstrument ins in lstInstruments.ToArray())
		{
			if (ins == null || (ins.Name != flat && ins.Name != name && (autoName == null || ins.Name != autoName)))
			{
				continue;
			}
			InstrumentMarket m = ins.Market;
			m.FastBid = symbol.double_4;
			m.FastAsk = symbol.double_5;
			MarketConfigure(m);
			m.Candles.Add(DateTime.UtcNow, (symbol.double_4 + symbol.double_5) / 2.0);
		}
	}

	// A candle closed (running strategy): log what changed for the trading decisions.
	private void MarketOnCandle(TInstrument ins)
	{
		InstrumentMarket m = ins.Market;
		MarketCandles.Snapshot s = m.Candles.Get();
		if (TrendOn)
		{
			if (s.Trend != m.LoggedTrend)
			{
				if (m.LoggedTrend == MarketCandles.TrendState.WarmingUp && s.Trend != MarketCandles.TrendState.WarmingUp)
				{
					WriteLog("Trend " + ins.Name + ": enough candles (" + s.Candles + "), the trend filter is active.");
				}
				if (s.Trend != MarketCandles.TrendState.WarmingUp)
				{
					WriteLog("Trend " + ins.Name + ": " + TrendName(m.LoggedTrend) + " -> " + TrendName(s.Trend) + ", " + TrendSides(s.Trend) + ". " + MarketDescribe(ins, s));
				}
				m.LoggedTrend = s.Trend;
			}
		}
		if (DiffFloorOn)
		{
			double diff = MarketDiffToOpen(ins, s, out double floor);
			bool raised = diff > ins.DiffToOpen + 1E-09;
			bool changed = m.LoggedDiff < 0.0 || raised != m.LoggedRaised || (raised && Math.Abs(diff - m.LoggedDiff) > 0.1 * Math.Max(m.LoggedDiff, 1E-09));
			if (changed && s.AtrReady)
			{
				string units = DiffUnitsText(ins);
				if (raised)
				{
					WriteLog("DiffToOpen " + ins.Name + ": " + DiffText(ins, diff) + " " + units + " = " + CandleDiffFactor.ToString("0.##", Inv) + " x average candle " + DiffText(ins, floor / CandleDiffFactor) + " (ATR" + s.AtrPeriod + " of " + s.TimeframeSec + " s candles); configured " + DiffText(ins, ins.DiffToOpen) + ".");
				}
				else
				{
					WriteLog("DiffToOpen " + ins.Name + ": configured " + DiffText(ins, ins.DiffToOpen) + " " + units + " (" + CandleDiffFactor.ToString("0.##", Inv) + " x average candle = " + DiffText(ins, floor) + " is smaller).");
				}
				m.LoggedDiff = diff;
				m.LoggedRaised = raised;
			}
		}
	}

	// The difference needed to open now: the instrument's DiffToOpen, raised to CandleDiffFactor x ATR.
	// floor = the candle-based value (0 when off or not enough candles).
	private double MarketDiffToOpen(TInstrument ins, MarketCandles.Snapshot s, out double floor)
	{
		floor = 0.0;
		if (!DiffFloorOn || s == null || !s.AtrReady)
		{
			return ins.DiffToOpen;
		}
		double atr = s.Atr;
		if (ins.DiffUnits == "Percent")
		{
			floor = (s.Close > 0.0) ? (CandleDiffFactor * atr / s.Close * 100.0) : 0.0;
		}
		else
		{
			floor = CandleDiffFactor * atr / Math.Pow(10.0, -ins.Digits);
		}
		return Math.Max(ins.DiffToOpen, floor);
	}

	// Sides the trend filter lets open (both while it is off or warming up).
	private void MarketTrendSides(MarketCandles.Snapshot s, out bool buy, out bool sell)
	{
		buy = true;
		sell = true;
		if (!TrendOn || s == null)
		{
			return;
		}
		if (s.Trend == MarketCandles.TrendState.Bullish)
		{
			sell = false;
		}
		else if (s.Trend == MarketCandles.TrendState.Bearish)
		{
			buy = false;
		}
	}

	private static string TrendName(MarketCandles.TrendState t)
	{
		switch (t)
		{
		case MarketCandles.TrendState.Bullish:
			return "BULLISH";
		case MarketCandles.TrendState.Bearish:
			return "BEARISH";
		case MarketCandles.TrendState.Neutral:
			return "NEUTRAL";
		default:
			return "WARMING UP";
		}
	}

	private static string TrendSides(MarketCandles.TrendState t)
	{
		switch (t)
		{
		case MarketCandles.TrendState.Bullish:
			return "buy only";
		case MarketCandles.TrendState.Bearish:
			return "sell only";
		default:
			return "buy and sell";
		}
	}

	private string MarketDescribe(TInstrument ins, MarketCandles.Snapshot s)
	{
		string f = "F" + Math.Max(0, ins.Digits);
		double point = Math.Pow(10.0, -ins.Digits);
		StringBuilder sb = new StringBuilder();
		sb.Append("Close ").Append(s.Close.ToString(f, Inv));
		if (s.Ma > 0.0)
		{
			sb.Append(", ").Append(s.MaType).Append(s.MaPeriod).Append(' ').Append(s.Ma.ToString(f, Inv));
		}
		if (s.AtrReady)
		{
			sb.Append(" (").Append(s.DistanceAtr >= 0.0 ? "+" : string.Empty).Append(s.DistanceAtr.ToString("0.00", Inv)).Append(" ATR, trend needs ").Append(TrendStrengthAtr.ToString("0.##", Inv)).Append(')');
			sb.Append(", ATR").Append(s.AtrPeriod).Append(' ').Append((s.Atr / point).ToString("0.#", Inv)).Append(" points");
		}
		sb.Append(", swing high ").Append(double.IsNaN(s.SwingHigh) ? "-" : s.SwingHigh.ToString(f, Inv));
		sb.Append(" low ").Append(double.IsNaN(s.SwingLow) ? "-" : s.SwingLow.ToString(f, Inv));
		sb.Append(", structure ").Append(s.Structure).Append(" (").Append(s.StructureWhy).Append(").");
		return sb.ToString();
	}

	private static string DiffUnitsText(TInstrument ins)
	{
		return (ins.DiffUnits == "Percent") ? "%" : "points";
	}

	private static string DiffText(TInstrument ins, double v)
	{
		return v.ToString((ins.DiffUnits == "Percent") ? "0.####" : "0.0", Inv);
	}

	// ---------------------------------------------------------------- entry filters

	// Trading hours: null when entries are allowed now, else the reason.
	private string EntryTimeBlock()
	{
		if (TimeToStartTrade == TimeToStopTrade)
		{
			return null;
		}
		DateTime now = (ClockSource != null) ? ClockSource() : DateTime.Now;
		TimeSpan t = new TimeSpan(0, now.Hour, now.Minute, now.Second);
		bool inside = (TimeToStartTrade < TimeToStopTrade) ? (t >= TimeToStartTrade && t <= TimeToStopTrade) : (t >= TimeToStartTrade || t <= TimeToStopTrade);
		if (inside)
		{
			return null;
		}
		return "outside the trading hours " + HoursText() + " (PC clock " + now.ToString("HH:mm:ss", Inv) + ")";
	}

	private string HoursText()
	{
		return TimeToStartTrade.ToString("hh\\:mm", Inv) + "-" + TimeToStopTrade.ToString("hh\\:mm", Inv);
	}

	private string[] NewsNames(TInstrument ins)
	{
		string slow = string.Empty;
		try
		{
			slow = GetNameForInstrument(ins.Name);
		}
		catch
		{
		}
		return new string[] { ins.Name ?? string.Empty, slow ?? string.Empty };
	}

	// The main window that holds the news list. A reference set by the main window itself: Application.OpenForms
	// is neither thread safe nor cheap, and this is asked from the feed threads.
	private static global::MainForm MainWindow()
	{
		return global::MainForm.NewsInstance;
	}

	// Throws when the news list cannot be asked: the filter then blocks entries instead of letting them through.
	private NewsHit NewsNow(TInstrument ins)
	{
		if (NewsNowSource != null)
		{
			return NewsNowSource(NewsNames(ins));
		}
		global::MainForm main = MainWindow();
		if (main == null)
		{
			throw new InvalidOperationException("the news list is not available");
		}
		return main.NewsEventNow(NewsNames(ins));
	}

	private NewsHit NewsNext(TInstrument ins)
	{
		if (NewsNextSource != null)
		{
			return NewsNextSource(NewsNames(ins));
		}
		return MainWindow()?.NewsEventNext(NewsNames(ins));
	}

	private int NewsCount()
	{
		if (NewsCountSource != null)
		{
			return NewsCountSource();
		}
		return MainWindow()?.NewsEventCount() ?? 0;
	}

	// News filter: null when entries are allowed now, else the reason.
	// NewsAction 1 = "Don't trade on news", 0 = "Trade on news" (entries only inside news windows).
	private string EntryNewsBlock(TInstrument ins)
	{
		if (!UseNewsFilter)
		{
			return null;
		}
		NewsHit hit;
		try
		{
			hit = NewsNow(ins);
		}
		catch (Exception ex)
		{
			// Fail closed: an unknown news state never lets an entry through.
			return "the news filter could not be checked (" + ex.Message + ")";
		}
		if (NewsAction == 1 && hit != null)
		{
			return "news " + hit.Describe();
		}
		if (NewsAction == 0 && hit == null)
		{
			return "no news now (news filter set to 'Trade on news': entries only around news)";
		}
		return null;
	}

	// Orders open on the instrument (same comment and symbol); -1 when the list changed while counting.
	private int OpenOrdersFor(string comment, string symbol)
	{
		int n = 0;
		try
		{
			for (int j = 0; j < lstOpenedOrders.Count; j++)
			{
				if (GClass86.smethod_2(lstOpenedOrders[j].Comment, comment) && lstOpenedOrders[j].Symbol == symbol)
				{
					n++;
				}
			}
		}
		catch
		{
			return -1;
		}
		return n;
	}

	// Appended to the signal line (after the fields cli/daaslab.py parses).
	private string MarketSignalNote(TInstrument ins, MarketCandles.Snapshot s, double floor)
	{
		if (s == null)
		{
			return string.Empty;
		}
		StringBuilder sb = new StringBuilder();
		if (TrendOn)
		{
			sb.Append(". Trend: ").Append(TrendName(s.Trend));
		}
		if (DiffFloorOn && floor > ins.DiffToOpen + 1E-09)
		{
			sb.Append(". DiffToOpen ").Append(DiffText(ins, ins.DiffToOpen)).Append(" raised to the candle size ").Append(DiffText(ins, floor));
		}
		return sb.ToString();
	}

	// A signal a filter blocked: logged at most once a minute per instrument and reason.
	private void MarketSkip(TInstrument ins, string side, double diff, string kind, string reason)
	{
		InstrumentMarket m = ins.Market;
		DateTime now = DateTime.Now;
		lock (m.SkipLogged)
		{
			if (m.SkipLogged.TryGetValue(kind, out DateTime last) && (now - last).TotalSeconds < SkipLogSec)
			{
				return;
			}
			m.SkipLogged[kind] = now;
		}
		WriteLog(side + " signal " + DiffText(ins, diff) + " " + DiffUnitsText(ins) + " on " + ins.Name + " not opened: " + reason + ".");
	}

	// One line per enabled instrument with what the entry filters decide right now (daas show).
	public List<string> MarketStatusLines()
	{
		List<string> lines = new List<string>();
		string hours = (TimeToStartTrade == TimeToStopTrade) ? "no limit" : (HoursText() + ((EntryTimeBlock() == null) ? " (inside)" : " (outside: no new entries)"));
		lines.Add("Trading hours: " + hours + "; news filter " + (UseNewsFilter ? ((NewsAction == 1) ? "on (don't trade on news)" : "on (trade only on news)") : "off") + (CandleFilters ? ("; trend filter " + (TrendOn ? "on" : "off") + "; DiffToOpen from candles " + (DiffFloorOn ? (CandleDiffFactor.ToString("0.##", Inv) + " x ATR" + CandleAtrPeriod) : "off")) : "; candles & trend off"));
		foreach (TInstrument ins in lstInstruments.ToArray())
		{
			if (ins == null || !ins.Enabled)
			{
				continue;
			}
			StringBuilder sb = new StringBuilder(ins.Name + ": ");
			MarketCandles.Snapshot s = ins.Market.Candles.Get();
			if (MarketCandlesUsed)
			{
				sb.Append(s.Candles).Append(" candles of ").Append(s.TimeframeSec).Append(" s");
				if (s.AtrReady)
				{
					sb.Append(", average candle ").Append((s.Atr / Math.Pow(10.0, -ins.Digits)).ToString("0.0", Inv)).Append(" points");
				}
				if (TrendOn)
				{
					sb.Append(", trend ").Append(TrendName(s.Trend)).Append(" (").Append(s.TrendReady ? TrendSides(s.Trend) : (s.Candles + "/" + s.Needed + " candles, both sides")).Append(')');
				}
				sb.Append(", ");
			}
			double diff = MarketDiffToOpen(ins, MarketCandlesUsed ? s : null, out double _);
			sb.Append("DiffToOpen ").Append(DiffText(ins, diff)).Append(' ').Append(DiffUnitsText(ins));
			if (diff > ins.DiffToOpen + 1E-09)
			{
				sb.Append(" (configured ").Append(DiffText(ins, ins.DiffToOpen)).Append(')');
			}
			sb.Append(", direction ").Append(ins.allowedDirection);
			if (UseNewsFilter)
			{
				NewsHit now = null;
				NewsHit next = null;
				try
				{
					now = NewsNow(ins);
					next = (now == null) ? NewsNext(ins) : null;
				}
				catch
				{
				}
				sb.Append(", news ").Append((now != null) ? ("NOW " + now.Describe()) : ((next != null) ? ("next " + next.Describe()) : "none coming"));
			}
			lines.Add(sb.ToString());
		}
		return lines;
	}

	// ---------------------------------------------------------------- start / timer

	private void MarketStart()
	{
		marketStartTime = DateTime.Now;
		watchFastQuotes.Known = false;
		watchSlowQuotes.Known = false;
		watchSlowTrade.Known = false;
		timeFilterInside = null;
		equityUnknownLogged = false;
		foreach (TInstrument ins in lstInstruments.ToArray())
		{
			if (ins == null)
			{
				continue;
			}
			InstrumentMarket m = ins.Market;
			m.FastWatch = new SilenceWatch();
			m.SlowWatch = new SilenceWatch();
			m.NewsKnown = false;
			m.NewsKey = null;
			m.LoggedDiff = -1.0;
			m.LoggedRaised = false;
			lock (m.SkipLogged)
			{
				m.SkipLogged.Clear();
			}
			if (MarketCandlesUsed)
			{
				MarketConfigure(m);
			}
		}
		try
		{
			WriteLog("Connections at start: " + ConnText());
		}
		catch
		{
		}
		if (TimeToStartTrade == TimeToStopTrade)
		{
			WriteLog("Trading hours: no limit (start = stop" + ((TimeToStartTrade == TimeSpan.Zero) ? " = 00:00" : string.Empty) + ").");
		}
		else
		{
			WriteLog("Trading hours: " + HoursText() + " on the PC clock (now " + DateTime.Now.ToString("HH:mm", Inv) + "); open orders are managed outside these hours too.");
		}
		if (!CandleFilters && (CandleDiffFactor > 0.0 || TrendFilter))
		{
			WriteLog("Candles & trend is switched off: no DiffToOpen floor and no trend filter (their settings are kept).");
		}
		if (UseNewsFilter)
		{
			int count = NewsCount();
			string mode = (NewsAction == 1) ? "don't trade on news" : "trade ONLY on news";
			WriteLog("News filter on (" + mode + "): " + count + " news event" + ((count == 1) ? string.Empty : "s") + " loaded." + ((count == 0) ? " No events: open News > Configure news filter, or wait for the automatic download." : string.Empty));
		}
		foreach (TInstrument ins in lstInstruments.ToArray())
		{
			if (ins == null || !ins.Enabled)
			{
				continue;
			}
			if (UseNewsFilter)
			{
				NewsHit next = null;
				try
				{
					next = NewsNext(ins);
				}
				catch
				{
				}
				WriteLog("News filter " + ins.Name + ": " + ((next != null) ? ("next " + next.Describe()) : "no coming news for this instrument") + ".");
			}
			if (!MarketCandlesUsed)
			{
				continue;
			}
			InstrumentMarket m = ins.Market;
			MarketCandles.Snapshot s = m.Candles.Get();
			StringBuilder sb = new StringBuilder("Market " + ins.Name + ": " + s.Candles + " candles of " + s.TimeframeSec + " s");
			if (TrendOn)
			{
				if (s.TrendReady)
				{
					sb.Append(", trend ").Append(TrendName(s.Trend)).Append(" (").Append(TrendSides(s.Trend)).Append("). ").Append(MarketDescribe(ins, s));
				}
				else
				{
					sb.Append(", trend filter waits for ").Append(s.Needed).Append(" candles (about ").Append(DurationText(TimeSpan.FromSeconds((double)Math.Max(0, s.Needed - s.Candles) * s.TimeframeSec))).Append("); until then both sides open.");
				}
			}
			m.LoggedTrend = s.Trend;
			if (DiffFloorOn)
			{
				if (s.AtrReady)
				{
					double diff = MarketDiffToOpen(ins, s, out double floor);
					m.LoggedDiff = diff;
					m.LoggedRaised = diff > ins.DiffToOpen + 1E-09;
					sb.Append(" DiffToOpen ").Append(DiffText(ins, diff)).Append(' ').Append(DiffUnitsText(ins)).Append(" (configured ").Append(DiffText(ins, ins.DiffToOpen)).Append(", ").Append(CandleDiffFactor.ToString("0.##", Inv)).Append(" x average candle = ").Append(DiffText(ins, floor)).Append(").");
				}
				else
				{
					sb.Append(" DiffToOpen stays ").Append(DiffText(ins, ins.DiffToOpen)).Append(" until ").Append(s.AtrPeriod).Append(" candles give the average candle size.");
				}
			}
			WriteLog(sb.ToString());
		}
	}

	private static string StatusText(ConnectionStatus st)
	{
		return st.ToString();
	}

	private string ConnText()
	{
		GInterface0 fq = FastSession?.QuotesSession as GInterface0;
		GInterface0 sq = SlowSession?.QuotesSession as GInterface0;
		GInterface0 st = SlowSession?.TradeSession as GInterface0;
		string text = "fast feed " + FastSessionName + " prices " + ((fq != null) ? StatusText(fq.Status) : "none") + "; trade account " + SlowSessionName + " prices " + ((sq != null) ? StatusText(sq.Status) : "none");
		if (st != null && st != sq)
		{
			text = text + ", orders " + StatusText(st.Status);
		}
		return text;
	}

	// 1 s timer of the running strategy.
	private void MarketTimer()
	{
		DateTime now = DateTime.Now;
		GInterface0 fq = FastSession?.QuotesSession as GInterface0;
		GInterface0 sq = SlowSession?.QuotesSession as GInterface0;
		GInterface0 st = SlowSession?.TradeSession as GInterface0;
		if (fq != null && fq != sq)
		{
			WatchConnection(watchFastQuotes, fq, "fast feed " + FastSessionName + " (prices)", "no fast prices: no new entries");
		}
		if (sq != null)
		{
			WatchConnection(watchSlowQuotes, sq, ((fq == sq) ? "fast feed and " : string.Empty) + "trade account " + SlowSessionName + " (prices)", "no prices from the trade account: no new entries, and open orders are not managed (hidden SL/TP, trailing, lifetime) until they come back");
		}
		if (st != null && st != sq)
		{
			WatchConnection(watchSlowTrade, st, "trade account " + SlowSessionName + " (orders)", "orders can be neither opened nor closed");
		}
		bool fastUp = fq != null && fq.Status == ConnectionStatus.CONNECTED;
		bool slowUp = sq != null && sq.Status == ConnectionStatus.CONNECTED;
		foreach (TInstrument ins in lstInstruments.ToArray())
		{
			if (ins == null || !ins.Enabled)
			{
				continue;
			}
			InstrumentMarket m = ins.Market;
			WatchSilence(ins, fastUp, m.LastFastTick, FastSilenceSec, m.FastWatch, "fast feed " + FastSessionName, "No new entries on it until they come back (signals need fast prices).");
			WatchSilence(ins, slowUp, ins.lastTickReceiveTime, SlowSilenceSec, m.SlowWatch, "trade account " + SlowSessionName, (MaxDelay > 0 && MaxDelay <= SlowSilenceSec * 1000) ? ("No new entries on it until they come back (MaxDelay " + MaxDelay + " ms); open orders are managed on the last price.") : ("MaxDelay is " + ((MaxDelay > 0) ? (MaxDelay + " ms") : "off") + ", so signals still compare against this old price; open orders are managed on it."));
			if (UseNewsFilter)
			{
				WatchNews(ins, m);
			}
		}
		string block = EntryTimeBlock();
		bool inside = block == null;
		if (timeFilterInside != inside)
		{
			if (TimeToStartTrade != TimeToStopTrade && timeFilterInside.HasValue)
			{
				WriteLog(inside ? ("Trading hours " + HoursText() + " started: new entries allowed.") : ("Trading hours " + HoursText() + " ended: no new entries until " + TimeToStartTrade.ToString("hh\\:mm", Inv) + " (open orders are still managed)."));
			}
			else if (!inside)
			{
				WriteLog("Trading hours " + HoursText() + ": now " + now.ToString("HH:mm", Inv) + " is outside, no new entries until " + TimeToStartTrade.ToString("hh\\:mm", Inv) + ".");
			}
			timeFilterInside = inside;
		}
	}

	// Equity protection is on but the trade account reports no equity (DXtrade does not decode it, or the
	// account has not sent it yet): the equity limits cannot fire, so say so once per run instead of
	// staying silent. 30 s after the start, so a connector that sends equity a little later is not reported.
	private void MarketEquityUnknown()
	{
		if (equityUnknownLogged || (DateTime.Now - marketStartTime).TotalSeconds < 30.0)
		{
			return;
		}
		equityUnknownLogged = true;
		WriteLog("WARNING Equity protection is INACTIVE: the trade account " + SlowSessionName + " (" + (SlowSession?.quoteConnectionType.ToString() ?? "?") + ") reports no equity, so MaxEquityLossPercent / MaxEquityLossValue / EquityLowBarrier cannot trigger.");
	}

	private void WatchConnection(ConnWatch w, GInterface0 c, string what, string downEffect)
	{
		ConnectionStatus st;
		try
		{
			st = c.Status;
		}
		catch
		{
			return;
		}
		DateTime now = DateTime.Now;
		if (!w.Known)
		{
			w.Known = true;
			w.Last = st;
			w.Since = now;
			return;
		}
		if (st == w.Last)
		{
			return;
		}
		TimeSpan lasted = now - w.Since;
		int open = lstOpenedOrders.Count;
		string orders = (open == 0) ? "no open orders" : (open + " open order" + ((open == 1) ? string.Empty : "s"));
		if (st == ConnectionStatus.CONNECTED)
		{
			WriteLog("Connection: " + what + " CONNECTED again after " + DurationText(lasted) + " " + StatusText(w.Last) + ". " + orders + ".");
		}
		else if (w.Last == ConnectionStatus.CONNECTED)
		{
			WriteLog("Connection: " + what + " " + StatusText(st) + " (was connected for " + DurationText(lasted) + "): " + downEffect + ". " + orders + ".");
		}
		else
		{
			WriteLog("Connection: " + what + " " + StatusText(w.Last) + " -> " + StatusText(st) + " (" + DurationText(lasted) + ").");
		}
		w.Last = st;
		w.Since = now;
	}

	// Prices of an instrument that stop while the session says it is connected.
	private void WatchSilence(TInstrument ins, bool connected, DateTime lastTick, int limitSec, SilenceWatch w, string source, string effect)
	{
		DateTime now = DateTime.Now;
		bool noneSinceStart = lastTick == DateTime.MinValue || lastTick < marketStartTime;
		DateTime since = noneSinceStart ? marketStartTime : lastTick;
		double age = (now - since).TotalSeconds;
		if (!w.Silent)
		{
			if (connected && age >= limitSec)
			{
				w.Silent = true;
				w.GapStart = since;
				w.Reported = w.LastReport == DateTime.MinValue || (now - w.LastReport).TotalSeconds >= SilenceReportSec;
				if (w.Reported)
				{
					w.LastReport = now;
					WriteLog("Prices: no price for " + ins.Name + " from the " + source + " for " + DurationText(now - since) + (noneSinceStart ? " (none since the start: check the symbol / mapping, or the market is closed)" : string.Empty) + " although it is connected. " + effect);
				}
			}
		}
		else if (!noneSinceStart && age < limitSec)
		{
			w.Silent = false;
			TimeSpan gap = lastTick - w.GapStart;
			if (w.Reported)
			{
				WriteLog("Prices: " + ins.Name + " prices from the " + source + " are back. Gap: " + DurationText(gap) + ".");
			}
			else
			{
				if (w.Unreported == 0)
				{
					w.SummaryFrom = w.GapStart;
				}
				w.Unreported++;
				w.Total += gap;
				if (gap > w.Longest)
				{
					w.Longest = gap;
				}
			}
		}
		// A gap not logged because of the interval, but long enough to be a real outage: logged now.
		if (w.Silent && !w.Reported && age >= LongSilenceSec)
		{
			w.Reported = true;
			w.LastReport = now;
			WriteLog("Prices: no price for " + ins.Name + " from the " + source + " for " + DurationText(now - since) + " although it is connected. " + effect);
		}
		if (!w.Silent && w.Unreported > 0 && (now - w.LastReport).TotalSeconds >= SilenceReportSec)
		{
			WriteLog("Prices: " + ins.Name + " from the " + source + ": " + w.Unreported + " more gap" + ((w.Unreported == 1) ? string.Empty : "s") + " over " + limitSec + " s since " + w.SummaryFrom.ToString("HH:mm", Inv) + ", longest " + DurationText(w.Longest) + ", " + DurationText(w.Total) + " in total (not logged one by one).");
			w.LastReport = now;
			w.Unreported = 0;
			w.Longest = TimeSpan.Zero;
			w.Total = TimeSpan.Zero;
		}
	}

	private void WatchNews(TInstrument ins, InstrumentMarket m)
	{
		NewsHit hit = null;
		try
		{
			hit = NewsNow(ins);
		}
		catch
		{
		}
		string key = hit?.Key;
		if (m.NewsKnown && key == m.NewsKey)
		{
			return;
		}
		bool first = !m.NewsKnown;
		m.NewsKnown = true;
		m.NewsKey = key;
		if (hit != null)
		{
			WriteLog((NewsAction == 1) ? ("News filter: no new entries on " + ins.Name + " until " + hit.WindowEnd.ToString("HH:mm:ss", Inv) + ", " + hit.Describe() + ".") : ("News filter ('Trade on news'): entries on " + ins.Name + " allowed until " + hit.WindowEnd.ToString("HH:mm:ss", Inv) + ", " + hit.Describe() + "."));
		}
		else if (!first)
		{
			WriteLog((NewsAction == 1) ? ("News filter: news window over, entries on " + ins.Name + " allowed again.") : ("News filter ('Trade on news'): news window over, no new entries on " + ins.Name + " until the next news."));
		}
		else if (NewsAction == 0)
		{
			WriteLog("News filter ('Trade on news'): no news window now, no new entries on " + ins.Name + " until the next news.");
		}
	}

	public static string DurationText(TimeSpan t)
	{
		if (t < TimeSpan.Zero)
		{
			t = TimeSpan.Zero;
		}
		if (t.TotalSeconds < 60.0)
		{
			return t.TotalSeconds.ToString("0.#", Inv) + " s";
		}
		if (t.TotalMinutes < 60.0)
		{
			return (int)t.TotalMinutes + " min " + t.Seconds.ToString("00", Inv) + " s";
		}
		if (t.TotalHours < 24.0)
		{
			return (int)t.TotalHours + " h " + t.Minutes.ToString("00", Inv) + " min";
		}
		return (int)t.TotalDays + " d " + t.Hours + " h";
	}

	// ---------------------------------------------------------------- trade logs

	private string MoneyText(double v)
	{
		string cur = SlowSession?.AccountCurrency;
		return (v >= 0.0 ? "+" : string.Empty) + v.ToString("0.00", Inv) + (string.IsNullOrEmpty(cur) ? string.Empty : (" " + cur));
	}

	private static string SignedText(double v)
	{
		return (v >= 0.0 ? "+" : string.Empty) + v.ToString("0.0", Inv);
	}

	// Profit of the order if it were closed at closePrice (account currency), NaN when unknown.
	// MT5, TradeLocker and DXtrade use their formula from the price (contract size, currency) instead
	// of the broker's figure of the moment, which can still be 0 on a position that just opened.
	private double MarketProfitAt(FXOrder order, double closePrice)
	{
		try
		{
			if (SlowSession == null || !(closePrice > 0.0))
			{
				return double.NaN;
			}
			FXOrder probe = new FXOrder(order);
			probe.ClosePrice = closePrice;
			probe.Profit = 0.0;
			probe.Comission = 0.0;
			SessionType t = SlowSession.quoteConnectionType;
			if (t == SessionType.MT5 || t == SessionType.TRADELOCKER || t == SessionType.DXTRADE || t == SessionType.XTB)
			{
				probe.ExchangeOrderId = string.Empty;
			}
			if (!probe.smethod_5(SlowSession, 1.0))
			{
				return double.NaN;
			}
			return probe.Profit;
		}
		catch
		{
			return double.NaN;
		}
	}

	// Right after "... was opened": what the new order makes at this moment.
	private void MarketLogOpen(FXOrder order, TInstrument ins)
	{
		try
		{
			if (order == null || ins == null || !(order.FillPrice > 0.0))
			{
				return;
			}
			double point = Math.Pow(10.0, -ins.Digits);
			bool buy = order.Side == ordSide.BUY;
			double bid = ins.CurrBid;
			double ask = ins.CurrAsk;
			StringBuilder sb = new StringBuilder();
			sb.Append("Order #").Append(order.ExchangeOrderId).Append('[').Append(order.Symbol).Append("] P/L at open: ");
			double points = 0.0;
			double money = double.NaN;
			if (bid > 0.0 && ask > 0.0)
			{
				double closeNow = buy ? bid : ask;
				points = (buy ? (bid - order.FillPrice) : (order.FillPrice - ask)) / point;
				sb.Append(SignedText(points)).Append(" points");
				money = MarketProfitAt(order, closeNow);
				if (!double.IsNaN(money))
				{
					sb.Append(" = ").Append(MoneyText(money));
				}
				sb.Append(" (spread ").Append(((ask - bid) / point).ToString("0.0", Inv)).Append(", slippage ").Append(order.SlippageOpen).Append(')');
			}
			else
			{
				sb.Append("no current price of the trade account");
			}
			InstrumentMarket m = ins.Market;
			if (m.FastBid > 0.0 && m.FastAsk > 0.0)
			{
				// Where the slow price should go: the fast price, corrected by the instrument's offsets.
				double target = buy ? (m.FastBid - ins.SlowBidOffset * point) : (m.FastAsk - ins.SlowAskOffset * point);
				double gap = (buy ? (target - order.FillPrice) : (order.FillPrice - target)) / point;
				sb.Append("; at the fast feed's price ").Append(SignedText(gap)).Append(" points");
				double gapMoney = MarketProfitAt(order, target);
				if (SlowSession?.quoteConnectionType == SessionType.MT4)
				{
					// MT4 gives the broker's floating P/L of the ticket, whatever the price asked: scale the
					// money at the current price to the fast price (P/L is linear in the price).
					gapMoney = (!double.IsNaN(money) && Math.Abs(points) > 1E-09) ? (money * gap / points) : double.NaN;
				}
				if (!double.IsNaN(gapMoney))
				{
					sb.Append(" = ").Append(MoneyText(gapMoney));
				}
			}
			try
			{
				GInterface0 account = (SlowSession?.TradeSession ?? SlowSession?.QuotesSession) as GInterface0;
				double balance = account?.GetBalance() ?? 0.0;
				double equity = account?.GetEquity() ?? 0.0;
				if (balance > 0.0 || equity > 0.0)
				{
					sb.Append(". Balance ").Append(balance.ToString("0.00", Inv)).Append(", equity ").Append(equity.ToString("0.00", Inv));
				}
			}
			catch
			{
			}
			sb.Append('.');
			WriteLog(sb.ToString());
		}
		catch
		{
		}
	}

	// The instrument trading a broker symbol (null when none does).
	private TInstrument MarketInstrumentFor(string symbol)
	{
		try
		{
			foreach (TInstrument ins in lstInstruments.ToArray())
			{
				if (ins != null && GetNameForInstrument(ins.Name) == symbol)
				{
					return ins;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	// After a close was booked (profit known): the result of the order. commission = the close's
	// commission as booked (the broker's figure when it sent one).
	private void MarketLogClose(FXOrder order, TInstrument ins, double commission)
	{
		try
		{
			if (order == null || !(order.FillPrice > 0.0) || !(order.ClosePrice > 0.0))
			{
				return;
			}
			int digits = (ins != null) ? ins.Digits : 5;
			double points = order.CalcProfit() / Math.Pow(10.0, -digits);
			StringBuilder sb = new StringBuilder();
			sb.Append("Order #").Append(order.ExchangeOrderId).Append('[').Append(order.Symbol).Append("] result: ").Append(SignedText(points)).Append(" points");
			sb.Append(" = ").Append(MoneyText(order.Profit));
			if (Math.Abs(commission) > 1E-09)
			{
				sb.Append(", commission ").Append(commission.ToString("0.00", Inv));
			}
			if (order.CreationDate > DateTime.MinValue && order.CloseDate >= order.CreationDate)
			{
				sb.Append(", open for ").Append(DurationText(order.CloseDate - order.CreationDate));
			}
			sb.Append(". Strategy P/L ").Append(PnL.ToString("0.00", Inv)).Append('.');
			WriteLog(sb.ToString());
		}
		catch
		{
		}
	}
}

// Runtime state of an instrument for the market filters and logs (not saved).
public sealed class InstrumentMarket
{
	public readonly MarketCandles Candles = new MarketCandles();

	public DateTime LastFastTick = DateTime.MinValue;

	public double FastBid;

	public double FastAsk;

	public SilenceWatch FastWatch = new SilenceWatch();

	public SilenceWatch SlowWatch = new SilenceWatch();

	public MarketCandles.TrendState LoggedTrend = MarketCandles.TrendState.WarmingUp;

	public double LoggedDiff = -1.0;

	public bool LoggedRaised;

	public bool NewsKnown;

	public string NewsKey;

	public readonly Dictionary<string, DateTime> SkipLogged = new Dictionary<string, DateTime>();

	public int ConfTimeframe = -1;

	public int ConfAtr = -1;

	public int ConfMa = -1;

	public string ConfMaType = string.Empty;

	public int ConfSwing = -1;

	public double ConfStrength = -1.0;
}

// Price gap state of one instrument and one source (fast feed or trade account), for OneLegStrategy.WatchSilence.
public sealed class SilenceWatch
{
	public bool Silent;

	public bool Reported;

	public DateTime GapStart;

	public DateTime LastReport = DateTime.MinValue;

	public int Unreported;

	public DateTime SummaryFrom;

	public TimeSpan Longest;

	public TimeSpan Total;
}
