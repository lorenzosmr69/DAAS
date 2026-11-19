using System;
using System.Collections.Generic;
using System.Globalization;

namespace DAAS.Strategies.OneLeg;

// Candles of one instrument, built from the fast feed's mid price (bid + ask) / 2, with the
// indicators the One Leg market filters use:
//
// - ATR (Wilder, AtrPeriod candles): the average candle size. A candle that does not follow the
//   previous one directly (no prices in between: market closed, feed down) has no previous close,
//   so a weekend gap does not count as one huge candle.
// - Moving average of the closes (EMA or SMA, MaPeriod candles).
// - Swing points ("dynamic highs and lows"): a candle whose high is above the SwingBars candles
//   before it and not below the SwingBars after it is a swing high (lows mirrored). A swing is
//   known SwingBars candles after it formed. The last two of each give the market structure.
// - Trend, decided on every closed candle:
//     BULLISH  close above the MA by at least StrengthAtr x ATR, and structure up: the close broke
//              above the last swing high, or the last swing high and low are higher than the ones
//              before them (higher highs and higher lows).
//     BEARISH  the mirror: below the MA by StrengthAtr x ATR, and structure down.
//     NEUTRAL  anything else (the "standard" market).
//   A trend already in place holds while the close stays at least half that distance beyond the MA
//   and the structure has not turned the other way, so it does not flip on every candle.
//
// Everything is recomputed from the stored candles when a candle closes (at most MaxCandles, a few
// hundred numbers, once per candle), so changing a period simply applies to the next candle.
// Thread safe: ticks come in on the feed's thread, the strategy reads from its timer thread.
public sealed class MarketCandles
{
	public enum TrendState
	{
		WarmingUp,
		Neutral,
		Bullish,
		Bearish
	}

	public sealed class Candle
	{
		public long Period;

		public DateTime StartUtc;

		public double Open;

		public double High;

		public double Low;

		public double Close;

		public int Ticks;
	}

	// What the strategy needs from the candles at one moment.
	public sealed class Snapshot
	{
		public int Candles;

		public int Needed;

		public int TimeframeSec;

		public int AtrPeriod;

		public int MaPeriod;

		public string MaType;

		// 0 while not enough candles.
		public double Atr;

		public double Ma;

		public double Close;

		public double SwingHigh = double.NaN;

		public double PrevSwingHigh = double.NaN;

		public double SwingLow = double.NaN;

		public double PrevSwingLow = double.NaN;

		// "up", "down" or "none", with the reason ("broke above swing high", "higher highs and higher lows").
		public string Structure = "none";

		public string StructureWhy = string.Empty;

		public TrendState Trend = TrendState.WarmingUp;

		// Distance of the close from the MA in ATRs (signed).
		public double DistanceAtr;

		public DateTime LastCloseUtc = DateTime.MinValue;

		public bool AtrReady => Atr > 0.0;

		public bool TrendReady => Trend != TrendState.WarmingUp;
	}

	public const int MaxCandles = 600;

	private readonly object sync = new object();

	private readonly List<Candle> closed = new List<Candle>();

	private Candle current;

	private Snapshot snapshot = new Snapshot();

	private int timeframeSec = 60;

	private int atrPeriod = 14;

	private int maPeriod = 50;

	private bool maIsEma = true;

	private int swingBars = 3;

	private double strengthAtr = 0.5;

	public int TimeframeSec => timeframeSec;

	// Settings of the strategy. A new timeframe drops the candles (they no longer fit); the other
	// settings apply from the next closed candle on.
	public void Configure(int timeframe, int atr, int ma, string maType, int swing, double strength)
	{
		lock (sync)
		{
			timeframe = Math.Max(1, timeframe);
			if (timeframe != timeframeSec)
			{
				timeframeSec = timeframe;
				closed.Clear();
				current = null;
			}
			atrPeriod = Math.Max(1, atr);
			maPeriod = Math.Max(1, ma);
			maIsEma = !string.Equals(maType, "SMA", StringComparison.OrdinalIgnoreCase);
			swingBars = Math.Max(1, swing);
			strengthAtr = Math.Max(0.0, strength);
			snapshot = Compute(snapshot.Trend);
		}
	}

	public void Clear()
	{
		lock (sync)
		{
			closed.Clear();
			current = null;
			snapshot = Compute(TrendState.WarmingUp);
		}
	}

	// One price. True when it closed a candle (the snapshot is new).
	public bool Add(DateTime utc, double price)
	{
		if (!(price > 0.0) || double.IsInfinity(price))
		{
			return false;
		}
		lock (sync)
		{
			long period = (long)Math.Floor((utc - DateTime.MinValue).TotalSeconds / timeframeSec);
			if (current != null && period <= current.Period)
			{
				// Same candle (or a clock step back: still the same candle).
				current.High = Math.Max(current.High, price);
				current.Low = Math.Min(current.Low, price);
				current.Close = price;
				current.Ticks++;
				return false;
			}
			bool closedOne = false;
			if (current != null)
			{
				closed.Add(current);
				if (closed.Count > MaxCandles)
				{
					closed.RemoveRange(0, closed.Count - MaxCandles);
				}
				snapshot = Compute(snapshot.Trend);
				closedOne = true;
			}
			current = new Candle
			{
				Period = period,
				StartUtc = DateTime.MinValue.AddSeconds((double)period * timeframeSec),
				Open = price,
				High = price,
				Low = price,
				Close = price,
				Ticks = 1
			};
			return closedOne;
		}
	}

	public Snapshot Get()
	{
		lock (sync)
		{
			return snapshot;
		}
	}

	public Candle[] ClosedCandles()
	{
		lock (sync)
		{
			return closed.ToArray();
		}
	}

	private Snapshot Compute(TrendState previous)
	{
		Snapshot s = new Snapshot
		{
			Candles = closed.Count,
			Needed = Math.Max(atrPeriod, maPeriod),
			TimeframeSec = timeframeSec,
			AtrPeriod = atrPeriod,
			MaPeriod = maPeriod,
			MaType = maIsEma ? "EMA" : "SMA"
		};
		int n = closed.Count;
		if (n == 0)
		{
			return s;
		}
		s.Close = closed[n - 1].Close;
		s.LastCloseUtc = closed[n - 1].StartUtc.AddSeconds(timeframeSec);
		s.Atr = Atr(closed, atrPeriod);
		s.Ma = maIsEma ? Ema(closed, maPeriod) : Sma(closed, maPeriod);
		Swings(closed, swingBars, s);
		if (n < s.Needed)
		{
			s.Trend = TrendState.WarmingUp;
			return s;
		}
		if (!(s.Atr > 0.0))
		{
			// Candles without any movement: no trend to measure.
			s.Trend = TrendState.Neutral;
			return s;
		}
		s.DistanceAtr = (s.Close - s.Ma) / s.Atr;
		bool up = s.Structure == "up";
		bool down = s.Structure == "down";
		if (previous == TrendState.Bullish && s.DistanceAtr >= strengthAtr / 2.0 && !down)
		{
			s.Trend = TrendState.Bullish;
		}
		else if (previous == TrendState.Bearish && s.DistanceAtr <= (0.0 - strengthAtr) / 2.0 && !up)
		{
			s.Trend = TrendState.Bearish;
		}
		else if (s.DistanceAtr >= strengthAtr && up)
		{
			s.Trend = TrendState.Bullish;
		}
		else if (s.DistanceAtr <= 0.0 - strengthAtr && down)
		{
			s.Trend = TrendState.Bearish;
		}
		else
		{
			s.Trend = TrendState.Neutral;
		}
		return s;
	}

	// Wilder's ATR: the first value is the average true range of the first `period` candles, then
	// ATR = (ATR * (period - 1) + TR) / period. 0 until `period` candles exist.
	public static double Atr(IList<Candle> candles, int period)
	{
		if (candles.Count < period || period < 1)
		{
			return 0.0;
		}
		double atr = 0.0;
		for (int i = 0; i < candles.Count; i++)
		{
			double tr = TrueRange(candles, i);
			if (i < period)
			{
				atr += tr / period;
			}
			else
			{
				atr = (atr * (period - 1) + tr) / period;
			}
		}
		return atr;
	}

	public static double TrueRange(IList<Candle> candles, int i)
	{
		Candle c = candles[i];
		double tr = c.High - c.Low;
		if (i > 0 && candles[i - 1].Period == c.Period - 1)
		{
			double prevClose = candles[i - 1].Close;
			tr = Math.Max(tr, Math.Max(Math.Abs(c.High - prevClose), Math.Abs(c.Low - prevClose)));
		}
		return tr;
	}

	// EMA seeded with the SMA of the first `period` closes. 0 until `period` candles exist.
	public static double Ema(IList<Candle> candles, int period)
	{
		if (candles.Count < period || period < 1)
		{
			return 0.0;
		}
		double k = 2.0 / (period + 1);
		double ema = 0.0;
		for (int i = 0; i < period; i++)
		{
			ema += candles[i].Close / period;
		}
		for (int i = period; i < candles.Count; i++)
		{
			ema = candles[i].Close * k + ema * (1.0 - k);
		}
		return ema;
	}

	public static double Sma(IList<Candle> candles, int period)
	{
		if (candles.Count < period || period < 1)
		{
			return 0.0;
		}
		double sum = 0.0;
		for (int i = candles.Count - period; i < candles.Count; i++)
		{
			sum += candles[i].Close;
		}
		return sum / period;
	}

	// Last two swing highs / lows and the structure they make with the last close.
	public static void Swings(IList<Candle> candles, int bars, Snapshot s)
	{
		int n = candles.Count;
		for (int i = n - 1 - bars; i >= bars; i--)
		{
			bool high = double.IsNaN(s.PrevSwingHigh);
			bool low = double.IsNaN(s.PrevSwingLow);
			if (!high && !low)
			{
				break;
			}
			bool isHigh = high;
			bool isLow = low;
			for (int j = 1; j <= bars && (isHigh || isLow); j++)
			{
				if (isHigh && (!(candles[i].High > candles[i - j].High) || candles[i].High < candles[i + j].High))
				{
					isHigh = false;
				}
				if (isLow && (!(candles[i].Low < candles[i - j].Low) || candles[i].Low > candles[i + j].Low))
				{
					isLow = false;
				}
			}
			if (isHigh)
			{
				if (double.IsNaN(s.SwingHigh))
				{
					s.SwingHigh = candles[i].High;
				}
				else
				{
					s.PrevSwingHigh = candles[i].High;
				}
			}
			if (isLow)
			{
				if (double.IsNaN(s.SwingLow))
				{
					s.SwingLow = candles[i].Low;
				}
				else
				{
					s.PrevSwingLow = candles[i].Low;
				}
			}
		}
		if (n == 0)
		{
			return;
		}
		double close = candles[n - 1].Close;
		CultureInfo inv = CultureInfo.InvariantCulture;
		if (!double.IsNaN(s.SwingHigh) && close > s.SwingHigh)
		{
			s.Structure = "up";
			s.StructureWhy = "broke above the swing high " + s.SwingHigh.ToString("0.#####", inv);
		}
		else if (!double.IsNaN(s.SwingLow) && close < s.SwingLow)
		{
			s.Structure = "down";
			s.StructureWhy = "broke below the swing low " + s.SwingLow.ToString("0.#####", inv);
		}
		else if (!double.IsNaN(s.PrevSwingHigh) && !double.IsNaN(s.PrevSwingLow) && s.SwingHigh > s.PrevSwingHigh && s.SwingLow > s.PrevSwingLow)
		{
			s.Structure = "up";
			s.StructureWhy = "higher highs and higher lows";
		}
		else if (!double.IsNaN(s.PrevSwingHigh) && !double.IsNaN(s.PrevSwingLow) && s.SwingHigh < s.PrevSwingHigh && s.SwingLow < s.PrevSwingLow)
		{
			s.Structure = "down";
			s.StructureWhy = "lower highs and lower lows";
		}
		else
		{
			s.Structure = "none";
			s.StructureWhy = "no clear structure";
		}
	}
}
