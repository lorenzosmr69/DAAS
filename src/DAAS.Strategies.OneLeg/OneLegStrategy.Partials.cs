using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using FXCommonObjects;

namespace DAAS.Strategies.OneLeg;

// Partial closes. Same entry signal as One Leg; only the management of an open order changes.
//
// Strategy settings (Settings tab, "Partials" box): close part of every order PartialCount times,
// each time PartialPercent of the INITIAL volume, the first one PartialDelaySec after the order was
// opened and the next ones PartialIntervalSec after the previous partial fill. With
// PartialOnlyInProfit a partial waits until the order is at least PartialMinProfit points in profit.
// After the first partial the hidden stop can move to break-even (+ PartialBEOffset). PartialCount = 0
// (the default) switches the feature off.
//
// The normal exits are never suspended: the hidden SL/TP, the instrument's order lifetime, min
// profit and trailing keep working from the moment the order is opened, so the hidden SL stays a
// backstop. A partial is not sent while one of those exits is due, and the exit closes the whole
// remaining volume as usual.
//
// The broker side uses the connectors' native partial close (GInterface0.CloseOrderPart): MT4, MT5,
// TradeLocker and FIX. MT4 gives the remaining volume a new ticket ("to #<ticket>" in the close
// comment): the open order follows it.
//
// A partial smaller than the minimum lot of the symbol (after rounding down to the lot step) is
// never raised to the minimum and never turned into a full close: partials stop for that order and
// the reason is logged once. The same when the rest would be smaller than the minimum lot. A partial
// that is as large as the remaining volume (for example the last of two 50 % partials) closes the
// order with a normal full close.
//
// A refused partial is retried (one try per second) up to PartialMaxRejects times per order, then
// the order gets no more partials. Refusals do not count towards MaxErrors.
public partial class OneLegStrategy
{
	private const int PartialMaxRejects = 3;

	private static readonly TimeSpan PartialFillMemory = TimeSpan.FromSeconds(60.0);

	private static readonly Regex regex_PartialNewTicket = new Regex("to #(\\d+)", RegexOptions.Compiled);

	private bool bool_PartialUnsupportedLogged;

	public delegate bool PartialLotRulesFunc(string symbol, out double step, out double min, out double max);

	// Source of the lot rules instead of the trade session's connector (null = use the connector). Test seam.
	public PartialLotRulesFunc PartialLotRulesSource;

	// Close request ids of partial closes already booked, to ignore a repeated fill event.
	private readonly Dictionary<string, DateTime> partialFillIds = new Dictionary<string, DateTime>();

	private int int_PartialCount;

	private double double_PartialPercent = 50.0;

	private int int_PartialDelaySec = 10;

	private int int_PartialIntervalSec = 10;

	private double double_PartialMinProfit;

	// ---- Settings (strategy level, saved with the other strategy settings). PartialCount = 0: off.
	public int PartialCount
	{
		get
		{
			return int_PartialCount;
		}
		set
		{
			int_PartialCount = Math.Max(0, value);
		}
	}

	public double PartialPercent
	{
		get
		{
			return double_PartialPercent;
		}
		set
		{
			double_PartialPercent = Math.Max(0.0, Math.Min(100.0, value));
		}
	}

	public int PartialDelaySec
	{
		get
		{
			return int_PartialDelaySec;
		}
		set
		{
			int_PartialDelaySec = Math.Max(0, value);
		}
	}

	public int PartialIntervalSec
	{
		get
		{
			return int_PartialIntervalSec;
		}
		set
		{
			int_PartialIntervalSec = Math.Max(0, value);
		}
	}

	public bool PartialOnlyInProfit { get; set; }

	public double PartialMinProfit
	{
		get
		{
			return double_PartialMinProfit;
		}
		set
		{
			double_PartialMinProfit = Math.Max(0.0, value);
		}
	}

	public bool PartialBreakEven { get; set; }

	public double PartialBEOffset { get; set; }

	private void PartialSave(Microsoft.Win32.RegistryKey key)
	{
		CultureInfo inv = CultureInfo.InvariantCulture;
		key.SetValue("PartialCount", PartialCount.ToString(inv));
		key.SetValue("PartialPercent", PartialPercent.ToString(inv));
		key.SetValue("PartialDelaySec", PartialDelaySec.ToString(inv));
		key.SetValue("PartialIntervalSec", PartialIntervalSec.ToString(inv));
		key.SetValue("PartialOnlyInProfit", PartialOnlyInProfit.ToString());
		key.SetValue("PartialMinProfit", PartialMinProfit.ToString(inv));
		key.SetValue("PartialBreakEven", PartialBreakEven.ToString());
		key.SetValue("PartialBEOffset", PartialBEOffset.ToString(inv));
	}

	// Values missing from an older configuration keep the defaults (partials off).
	private void PartialLoad(Microsoft.Win32.RegistryKey key)
	{
		PartialCount = (int)PartialRead(key, "PartialCount", 0.0);
		PartialPercent = PartialRead(key, "PartialPercent", 50.0);
		PartialDelaySec = (int)PartialRead(key, "PartialDelaySec", 10.0);
		PartialIntervalSec = (int)PartialRead(key, "PartialIntervalSec", 10.0);
		PartialOnlyInProfit = string.Equals(key.GetValue("PartialOnlyInProfit", "False").ToString(), "True", StringComparison.OrdinalIgnoreCase);
		PartialMinProfit = PartialRead(key, "PartialMinProfit", 0.0);
		PartialBreakEven = string.Equals(key.GetValue("PartialBreakEven", "False").ToString(), "True", StringComparison.OrdinalIgnoreCase);
		PartialBEOffset = PartialRead(key, "PartialBEOffset", 0.0);
	}

	private static double PartialRead(Microsoft.Win32.RegistryKey key, string name, double def)
	{
		object value = key.GetValue(name);
		if (value == null)
		{
			return def;
		}
		string text = value.ToString().Replace(',', '.');
		if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
		{
			return result;
		}
		return def;
	}

	// Called when an order is added to the open list (real fill or emulator).
	private static void PartialInit(FXOrder order)
	{
		order.InitialVolume = order.Volume;
		order.PartialsDone = 0;
		order.LastPartialTime = DateTime.MinValue;
		order.LastPartialAttempt = DateTime.MinValue;
		order.PartialRequestedVolume = 0.0;
		order.PartialPending = false;
		order.PartialRejects = 0;
		order.PartialStopped = false;
		order.PartialSkipReason = string.Empty;
	}

	// An exit (full close of the remaining volume) is sent: no partial is in flight any more.
	private static void PartialClearInFlight(FXOrder order)
	{
		order.PartialRequestedVolume = 0.0;
		order.PartialPending = false;
	}

	// Driver of the partials on the FAST feed, which ticks continuously. The slow feed of some
	// brokers is sparse on some symbols, so "PartialDelaySec = 2" would otherwise mean "2 s, at the
	// next slow tick". On every fast tick of the instrument the due partials are tried with the last
	// known slow price. Whether and when a partial is sent is decided in PartialCheck only.
	// Not used in emulator mode (its bookkeeping runs on the slow tick).
	private void PartialFastDue(TInstrument instrument)
	{
		if (instrument == null || PartialCount <= 0 || PartialPercent <= 0.0 || emulatorMode)
		{
			return;
		}
		double bid = instrument.CurrBid;
		double ask = instrument.CurrAsk;
		if (bid <= 1E-09 || ask <= 1E-09)
		{
			return;
		}
		double point = Math.Pow(10.0, -instrument.Digits);
		string sym = GetNameForInstrument(instrument.Name);
		try
		{
			for (int i = 0; i < lstOpenedOrders.Count; i++)
			{
				FXOrder order = lstOpenedOrders[i];
				if (order == null || order.Symbol != sym || order.ClientOrderId != string.Empty)
				{
					continue;
				}
				if (order.IsVirtual || order.PartialStopped || order.PartialsDone >= PartialCount)
				{
					continue;
				}
				double closeNow = (order.Side == ordSide.BUY) ? bid : ask;
				double profitNow = (order.Side == ordSide.BUY) ? ((bid - order.FillPrice) / point) : ((order.FillPrice - ask) / point);
				lock (order.lockObj)
				{
					if (order.ClientOrderId == string.Empty && !order.PartialStopped && order.PartialsDone < PartialCount)
					{
						PartialCheck(order, instrument, closeNow, profitNow, ask, bid);
					}
				}
			}
		}
		catch
		{
		}
	}

	// Trade sessions whose connector sends a partial close by volume (GInterface0.CloseOrderPart):
	// MT4, MT5, TradeLocker and FIX (an opposite-side market order of the partial volume, like the
	// normal FIX close). The other connectors either ignore the volume or do nothing.
	private bool PartialSessionSupported()
	{
		if (emulatorMode)
		{
			return true;
		}
		if (SlowSession == null || SlowSession.TradeSession == null)
		{
			return false;
		}
		switch (SlowSession.tradeConnectionType)
		{
		case SessionType.MT4:
		case SessionType.MT5:
		case SessionType.FIX:
		case SessionType.TRADELOCKER:
			return true;
		default:
			return false;
		}
	}

	// Lot rules of the trade account for a symbol. False when the connector does not publish them
	// (FIX, rules not loaded yet): step is then 0.01 and there is no minimum or maximum.
	// max = 0 means no upper limit.
	private bool PartialLotRules(string symbol, out double step, out double min, out double max)
	{
		step = 0.01;
		min = 0.0;
		max = 0.0;
		try
		{
			object trade = (SlowSession != null) ? SlowSession.TradeSession : null;
			double s = 0.0;
			double mn = 0.0;
			double mx = 0.0;
			bool known = false;
			if (PartialLotRulesSource != null)
			{
				known = PartialLotRulesSource(symbol, out s, out mn, out mx);
			}
			else if (trade is TradeLockerConnector tradeLocker)
			{
				known = tradeLocker.LotRules(symbol, out s, out mn, out mx);
			}
			else if (trade is GClass28 mt4)
			{
				known = mt4.LotRules(symbol, out s, out mn, out mx);
			}
			else if (trade is GClass31 mt5)
			{
				known = mt5.LotRules(symbol, out s, out mn, out mx);
			}
			if (!known)
			{
				return false;
			}
			if (s > 0.001)
			{
				step = s;
			}
			min = Math.Max(0.0, mn);
			max = Math.Max(0.0, mx);
			return true;
		}
		catch
		{
			step = 0.01;
			min = 0.0;
			max = 0.0;
			return false;
		}
	}

	// Rounded DOWN to the lot step, never up to the minimum lot. A result under the minimum lot is
	// returned as is: the caller skips it.
	private static double PartialRoundLots(double lots, double step, double max)
	{
		double rounded = Math.Round(Math.Floor(lots / step + 1E-06) * step, 8);
		if (max > 0.0 && rounded > max)
		{
			rounded = max;
		}
		return rounded;
	}

	// Logs the reason once per order and reason, so a waiting order does not fill the log.
	private void PartialSkip(FXOrder order, string reason)
	{
		try
		{
			if (order.PartialSkipReason == reason)
			{
				return;
			}
			order.PartialSkipReason = reason;
			WriteLog("Partial close of order #" + order.ExchangeOrderId + "[" + order.Symbol + "] not done: " + reason);
		}
		catch
		{
		}
	}

	// No more partials for this order.
	private void PartialStop(FXOrder order, string reason)
	{
		order.PartialStopped = true;
		WriteLog("Partial close of order #" + order.ExchangeOrderId + "[" + order.Symbol + "] not done: " + reason + ". No more partial closes for this order.");
	}

	// An exit of the normal One Leg logic is due (hidden SL or TP reached, instrument order lifetime
	// elapsed). It has priority: the partial waits and the exit closes everything that is left.
	private static bool PartialExitDue(FXOrder order, TInstrument instrument, double closePrice, double age)
	{
		if (instrument.OrderLifeTime > 0 && age >= (double)instrument.OrderLifeTime)
		{
			return true;
		}
		if (order.HiddenStopLoss > 1E-05 && ((order.Side == ordSide.BUY && !(order.HiddenStopLoss < closePrice)) || (order.Side == ordSide.SELL && order.HiddenStopLoss <= closePrice)))
		{
			return true;
		}
		if (order.HiddenTakeProfit > 1E-05 && ((order.Side == ordSide.BUY && !(closePrice < order.HiddenTakeProfit)) || (order.Side == ordSide.SELL && closePrice <= order.HiddenTakeProfit)))
		{
			return true;
		}
		return false;
	}

	// Order management hook (slow tick, inside the order lock; fast tick through PartialFastDue).
	// closePrice / profitPoints are the price the order would close at now and its profit in points.
	// Returns true when a partial close was sent (the caller stops managing orders for this tick, as
	// it does after a close).
	private bool PartialCheck(FXOrder order, TInstrument instrument, double closePrice, double profitPoints, double ask, double bid)
	{
		if (PartialCount <= 0 || PartialPercent <= 0.0 || order.PartialsDone >= PartialCount || order.PartialStopped)
		{
			return false;
		}
		try
		{
			return PartialCheckCore(order, instrument, closePrice, profitPoints, ask, bid);
		}
		catch (Exception ex)
		{
			order.PartialStopped = true;
			order.PartialPending = false;
			WriteLog("Partial close of order #" + order.ExchangeOrderId + "[" + order.Symbol + "] failed: " + ex.GetType().Name + " - " + ex.Message + ". No more partial closes for this order.");
			return false;
		}
	}

	private bool PartialCheckCore(FXOrder order, TInstrument instrument, double closePrice, double profitPoints, double ask, double bid)
	{
		if (order.IsVirtual)
		{
			PartialSkip(order, "virtual order (partial closes do not apply to emulated orders)");
			return false;
		}
		DateTime now = DateTime.Now;
		double age = (now - order.CreationDate).TotalSeconds;
		if (PartialExitDue(order, instrument, closePrice, age))
		{
			return false;
		}
		if ((now - order.LastPartialAttempt).TotalMilliseconds < 1000.0)
		{
			return false;
		}
		if (order.PartialsDone == 0)
		{
			if (age < (double)PartialDelaySec)
			{
				return false;
			}
		}
		else
		{
			double since = ((order.LastPartialTime == DateTime.MinValue) ? (age - (double)PartialDelaySec - (double)((order.PartialsDone - 1) * PartialIntervalSec)) : (now - order.LastPartialTime).TotalSeconds);
			if (since < (double)PartialIntervalSec)
			{
				return false;
			}
		}
		if (PartialOnlyInProfit)
		{
			double minPoints = PartialMinProfit;
			if (instrument.DiffUnits == "Percent")
			{
				minPoints = order.FillPrice * PartialMinProfit / 100.0 / Math.Pow(10.0, -instrument.Digits);
			}
			if (profitPoints <= 0.0 || profitPoints < minPoints)
			{
				PartialSkip(order, "waiting for the order to be in profit by at least " + minPoints.ToString("F1", CultureInfo.InvariantCulture) + " points (PartialOnlyInProfit / PartialMinProfit)");
				return false;
			}
		}
		if (!PartialSessionSupported())
		{
			if (!bool_PartialUnsupportedLogged)
			{
				bool_PartialUnsupportedLogged = true;
				WriteLog("Partial closes are not supported on " + ((SlowSession != null) ? SlowSession.tradeConnectionType.ToString() : "this") + " trade sessions (supported: MT4, MT5, TradeLocker, FIX): orders are managed without partials");
			}
			return false;
		}
		GInterface0 trade = (SlowSession != null) ? (SlowSession.TradeSession as GInterface0) : null;
		if (!emulatorMode)
		{
			// A disconnected trade session is not a refusal: wait for it, do not use up the retries.
			if (trade == null || trade.Status != ConnectionStatus.CONNECTED)
			{
				return false;
			}
			if (SlowSession.AllowedTradeInterval > 0 && (now - trade.LastOrderSendTime).TotalSeconds < (double)SlowSession.AllowedTradeInterval)
			{
				return false;
			}
		}
		double volume = order.Volume;
		double initial = ((order.InitialVolume > 0.0) ? order.InitialVolume : volume);
		double requested = initial * PartialPercent / 100.0;
		bool rulesKnown = PartialLotRules(order.Symbol, out double step, out double minLot, out double maxLot);
		double part = PartialRoundLots(requested, step, maxLot);
		if (part <= 1E-09 || part < minLot - 1E-09)
		{
			PartialStop(order, "requested " + requested.ToString("0.####", CultureInfo.InvariantCulture) + " lots (" + PartialPercent.ToString("0.##", CultureInfo.InvariantCulture) + "% of " + initial.ToString("0.####", CultureInfo.InvariantCulture) + " initial) is " + part.ToString("0.####", CultureInfo.InvariantCulture) + " after rounding down to the lot step " + step.ToString("0.####", CultureInfo.InvariantCulture) + ", below the minimum lot" + (rulesKnown ? (" " + minLot.ToString("0.####", CultureInfo.InvariantCulture)) : string.Empty));
			return false;
		}
		bool closeAll = false;
		if (part >= volume - 1E-06)
		{
			part = volume;
			closeAll = true;
		}
		else
		{
			double rest = Math.Round(volume - part, 8);
			if (rest < minLot - 1E-09)
			{
				PartialStop(order, "the remaining " + rest.ToString("0.####", CultureInfo.InvariantCulture) + " lots would be below the minimum lot " + minLot.ToString("0.####", CultureInfo.InvariantCulture));
				return false;
			}
		}
		order.LastPartialAttempt = now;
		double price = Math.Round((order.Side == ordSide.BUY) ? bid : ask, instrument.Digits);
		string text = "[Tick " + int_20 + "] Partial close " + (order.PartialsDone + 1) + "/" + PartialCount + " of order #" + order.ExchangeOrderId + "[" + order.Symbol + "]: " + part.ToString("0.####", CultureInfo.InvariantCulture) + " of " + volume.ToString("0.####", CultureInfo.InvariantCulture) + " lots, " + age.ToString("F0", CultureInfo.InvariantCulture) + " s after opening, profit " + profitPoints.ToString("F1", CultureInfo.InvariantCulture) + " points";
		if (closeAll)
		{
			text += " (as large as the remaining volume: closing the whole order)";
		}
		if (emulatorMode)
		{
			WriteLog(text);
			PartialApply(order, instrument, part, price, 0.0, 0.0, 0, 0, null);
			return true;
		}
		FXOrder fXOrder = new FXOrder(order);
		fXOrder.ClientOrderId = Environment.TickCount + "_@_" + order.ExchangeOrderId;
		fXOrder.Status = ordStatus.PENDING;
		fXOrder.LimitPrice = 0.0;
		fXOrder.StopPrice = 0.0;
		fXOrder.TimeInForce = ordTimeInForce.GTC;
		fXOrder.Side = ((order.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
		fXOrder.Type = ordType.MARKET;
		fXOrder.Slippage = 100000.0;
		fXOrder.CreationDate = now;
		fXOrder.Margin = Leverage;
		fXOrder.RequestedPrice = price;
		order.RequestedPrice = price;
		instrument.ProcessingOrder = true;
		order.ClientOrderId = "1";
		order.TimeSent = now;
		order.PartialPending = true;
		order.PartialRequestedVolume = (closeAll ? 0.0 : part);
		orderLastSentTime = now;
		bool sent;
		string error = string.Empty;
		try
		{
			sent = (closeAll ? trade.CloseOrder(fXOrder) : trade.CloseOrderPart(fXOrder, part));
		}
		catch (Exception ex)
		{
			sent = false;
			error = ex.GetType().Name + " - " + ex.Message + ((ex.InnerException != null) ? (" | inner: " + ex.InnerException.Message) : string.Empty);
		}
		WriteLog(text);
		if (!sent)
		{
			instrument.ProcessingOrder = false;
			PartialRefused(order, "the connector refused to send it" + ((error.Length > 0) ? (" (" + error + ")") : string.Empty) + ": " + ((order.Side == ordSide.BUY) ? "SELL " : "BUY ") + part.ToString("0.####", CultureInfo.InvariantCulture) + " of " + volume.ToString("0.####", CultureInfo.InvariantCulture) + " lots @ " + price.ToString("F" + instrument.Digits, CultureInfo.InvariantCulture) + ", closeAll=" + closeAll + ", session " + SlowSession.tradeConnectionType);
		}
		else
		{
			order.ClientOrderId = fXOrder.ClientOrderId;
			instrument.tempId = order.ClientOrderId;
		}
		return true;
	}

	// A partial-close request was refused (not sent, or REJECTED/CANCELED by the broker): free the
	// order, try again later, give up on partials for this order after PartialMaxRejects refusals.
	// This is not an order error: it does not count towards MaxErrors.
	private void PartialRefused(FXOrder order, string reason)
	{
		order.ClientOrderId = string.Empty;
		order.PartialPending = false;
		order.PartialRequestedVolume = 0.0;
		order.PartialRejects++;
		if (order.PartialRejects >= PartialMaxRejects)
		{
			order.PartialStopped = true;
			WriteLog("Partial close " + (order.PartialsDone + 1) + "/" + PartialCount + " of order #" + order.ExchangeOrderId + "[" + order.Symbol + "] refused " + order.PartialRejects + " times, last: " + reason + ". No more partial closes for this order.");
		}
		else
		{
			WriteLog("Partial close " + (order.PartialsDone + 1) + "/" + PartialCount + " of order #" + order.ExchangeOrderId + "[" + order.Symbol + "] refused (" + order.PartialRejects + "/" + PartialMaxRejects + "), will retry: " + reason);
		}
	}

	// REJECTED / CANCELED event of a partial-close request (ProcessOrder, trade session).
	private void PartialOnReject(FXOrder reject, FXOrder order, TInstrument instrument)
	{
		if (instrument != null)
		{
			instrument.ProcessingOrder = false;
			instrument.tempId = string.Empty;
		}
		PartialRefused(order, "rejected by the broker: " + reject.Comment);
	}

	// True when this fill event repeats the fill of a partial close that was already booked.
	private bool PartialRepeatedFill(FXOrder fill)
	{
		if (string.IsNullOrEmpty(fill.ClientOrderId))
		{
			return false;
		}
		lock (partialFillIds)
		{
			if (partialFillIds.Count == 0)
			{
				return false;
			}
			DateTime now = DateTime.Now;
			List<string> old = null;
			foreach (KeyValuePair<string, DateTime> pair in partialFillIds)
			{
				if (now - pair.Value > PartialFillMemory)
				{
					if (old == null)
					{
						old = new List<string>();
					}
					old.Add(pair.Key);
				}
			}
			if (old != null)
			{
				foreach (string key in old)
				{
					partialFillIds.Remove(key);
				}
			}
			return partialFillIds.ContainsKey(fill.ClientOrderId);
		}
	}

	// Close fill hook (ProcessOrder, trade session, FILLED with a matching open order). Returns true
	// when the fill was a partial close and has been fully handled here.
	private bool PartialOnFill(FXOrder fill, FXOrder order, TInstrument instrument)
	{
		if (order.PartialRequestedVolume <= 0.0 || instrument == null)
		{
			return false;
		}
		double closed = ((fill.FilledQty > 0.0) ? fill.FilledQty : order.PartialRequestedVolume);
		if (closed >= order.Volume - 0.0001)
		{
			PartialClearInFlight(order);
			return false;
		}
		if (!string.IsNullOrEmpty(fill.ClientOrderId))
		{
			lock (partialFillIds)
			{
				partialFillIds[fill.ClientOrderId] = DateTime.Now;
			}
		}
		ErrorCounter = 0;
		double point = Math.Pow(10.0, -instrument.Digits);
		int executionTime = (int)(DateTime.Now - order.TimeSent).TotalMilliseconds;
		int slippage = ((fill.Side != ordSide.BUY) ? ((int)((order.RequestedPrice - fill.FillPrice) / point)) : ((int)((fill.FillPrice - order.RequestedPrice) / point)));
		string newTicket = null;
		if (!string.IsNullOrEmpty(fill.Comment))
		{
			Match match = regex_PartialNewTicket.Match(fill.Comment);
			if (match.Success)
			{
				newTicket = match.Groups[1].Value;
			}
		}
		instrument.ProcessingOrder = false;
		instrument.tempId = string.Empty;
		PartialApply(order, instrument, closed, fill.FillPrice, fill.Profit, fill.Comission, executionTime, slippage, newTicket);
		return true;
	}

	// Books a partial close: history record for the closed part, PnL, remaining volume, new MT4
	// ticket, break-even. A "partial" covering the whole volume (emulator) closes the order.
	private void PartialApply(FXOrder order, TInstrument instrument, double closed, double price, double profit, double commission, int executionTime, int slippage, string newTicket)
	{
		DateTime now = DateTime.Now;
		string format = "F" + instrument.Digits;
		if (closed >= order.Volume - 0.0001)
		{
			order.ClosePrice = price;
			order.CloseDate = now;
			order.ClientOrderId = string.Empty;
			PartialClearInFlight(order);
			lstHistoryOrders.Add(order);
			lstOpenedOrders.Remove(order);
			orderLastSentTime = now;
			NewOrder = true;
			order.smethod_5(SlowSession, 1.0);
			PnL += order.Profit;
			WriteLog("Order #" + order.ExchangeOrderId + " was closed by emulator at price " + price.ToString(format, CultureInfo.InvariantCulture));
			return;
		}
		FXOrder record = new FXOrder(order);
		record.IsPartialClose = true;
		record.ClientOrderId = string.Empty;
		record.Volume = closed;
		record.ClosePrice = price;
		record.CloseDate = now;
		record.ExecutionTimeOpen = order.ExecutionTimeOpen;
		record.SlippageOpen = order.SlippageOpen;
		record.ExecutionTimeClose = executionTime;
		record.SlippageClose = slippage;
		if (profit != 0.0)
		{
			record.Profit = profit;
			record.Comission = commission;
			PnL += profit + commission;
		}
		else
		{
			record.Comission = 0.0;
			record.smethod_5(SlowSession, 1.0);
			if (!emulatorMode)
			{
				record.smethod_6(SlowSession, instrument.Comission);
			}
			PnL += record.Profit;
		}
		lstHistoryOrders.Add(record);
		string oldId = order.ExchangeOrderId;
		order.Volume = Math.Round(order.Volume - closed, 8);
		order.PartialsDone++;
		order.PartialRejects = 0;
		order.LastPartialTime = now;
		PartialClearInFlight(order);
		order.ClientOrderId = string.Empty;
		if (!string.IsNullOrEmpty(newTicket) && newTicket != order.ExchangeOrderId)
		{
			order.ExchangeOrderId = newTicket;
		}
		orderLastSentTime = now;
		NewOrder = true;
		WriteLog("Partial close " + order.PartialsDone + "/" + PartialCount + " of order #" + oldId + "[" + order.Symbol + "]: " + closed.ToString("0.####", CultureInfo.InvariantCulture) + " lots closed at " + price.ToString(format, CultureInfo.InvariantCulture) + ", " + order.Volume.ToString("0.####", CultureInfo.InvariantCulture) + " lots still open" + ((oldId != order.ExchangeOrderId) ? (" as order #" + order.ExchangeOrderId) : string.Empty) + ". <<Execution time: " + executionTime + " ms. Slippage: " + slippage + ">>");
		if (!PartialBreakEven || order.PartialsDone != 1)
		{
			return;
		}
		double point = Math.Pow(10.0, -instrument.Digits);
		double offsetPoints = PartialBEOffset;
		if (instrument.DiffUnits == "Percent")
		{
			offsetPoints = order.FillPrice * PartialBEOffset / 100.0 / point;
		}
		double stop = Math.Round((order.Side == ordSide.BUY) ? (order.FillPrice + offsetPoints * point) : (order.FillPrice - offsetPoints * point), instrument.Digits);
		bool tighter = ((order.Side == ordSide.BUY) ? (order.HiddenStopLoss < stop) : (order.HiddenStopLoss < 1E-05 || order.HiddenStopLoss > stop));
		if (!tighter)
		{
			return;
		}
		// Never put the stop on the wrong side of the market: it would close the rest at once.
		if ((order.Side == ordSide.BUY && price <= stop) || (order.Side == ordSide.SELL && price >= stop))
		{
			WriteLog("Break-even S/L for order #" + order.ExchangeOrderId + " not applied: price " + price.ToString(format, CultureInfo.InvariantCulture) + " has not passed " + stop.ToString(format, CultureInfo.InvariantCulture));
			return;
		}
		order.HiddenStopLoss = stop;
		WriteLog("Break-even S/L for order #" + order.ExchangeOrderId + "[" + order.Symbol + "] applied at " + stop.ToString(format, CultureInfo.InvariantCulture) + " after partial close");
	}
}
