using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;
using FXCommonObjects;

namespace DAAS.Strategies.OneLeg;

// Entry filters with a reason, order list saved as soon as it changes, and the price handlers under the
// order lock.
//
//  * Every filter that stops an entry (spreads, MaxDelay, TradePause, offset not ready, AllowedTradeInterval,
//    MaxAccumulatedLots, MaxErrors, trading switched off, DiffLimit) used to return without a word: a strategy
//    that "does not open" gave no clue. Now, when the difference is over DiffToOpen and a filter stops it, the
//    log says which one, at most once a minute per instrument and filter (MarketSkip).
//  * The open orders were written to the registry only by the periodic save (every 5 minutes): after a crash
//    the orders opened since then were not reloaded and stayed on the account unmanaged. Now the list is
//    written within a second of any change.
//  * The trade account's quote handler (method_2) and the fast feed's (OnFastNewQuote) changed the spread and
//    offset lists while the other thread read them: the exception skipped the hidden SL / trailing check of
//    that quote, or stopped the strategy (MT5 fast feed). Both now run under the order lock.
public partial class OneLegStrategy
{
	private readonly object ordersSaveSync = new object();

	// The strategy's registry key, from the last load or save (the periodic save passes it).
	private string registryKey;

	private string savedOrdersSig;

	private void method_2(GClass47 gclass47_0)
	{
		lock (orderSync)
		{
			method_2Core(gclass47_0);
		}
	}

	public void OnFastNewQuote(GClass47 Symbol)
	{
		lock (orderSync)
		{
			OnFastNewQuoteCore(Symbol);
		}
	}

	// Why no entry may be sent on this instrument now, or null. Same conditions, in the same order, as the
	// checks at the top of CheckForOpen used to be.
	private string EntryGate(TInstrument ins, out string kind)
	{
		kind = null;
		DateTime now = DateTime.Now;
		if ((SlowSession.QuotesSession as GInterface0).Status != ConnectionStatus.CONNECTED)
		{
			kind = "slowprices";
			return "the trade account " + SlowSessionName + " prices are not connected";
		}
		if (ins.ProcessingOrder)
		{
			kind = "busy";
			// A fill normally takes a few ms: only a wait over 2 s is worth a line.
			return ((now - orderLastSentTime).TotalSeconds < 2.0) ? string.Empty : "the previous order of this instrument is still waiting for the broker";
		}
		if (ins.CloseAll)
		{
			kind = "closeall";
			return "all orders are being closed";
		}
		if (ins.MaxSpreadFast >= 0.0 && ins.CurrSpreadFast >= ins.MaxSpreadFast)
		{
			kind = "spreadfast";
			return "fast spread " + ins.CurrSpreadFast.ToString("0.#", Inv) + " at or above MaxSpreadFast " + ins.MaxSpreadFast.ToString("0.#", Inv);
		}
		if (ins.MaxSpreadSlow >= 0.0 && ins.CurrSpreadSlow >= ins.MaxSpreadSlow)
		{
			kind = "spreadslow";
			return "slow spread " + ins.CurrSpreadSlow.ToString("0.#", Inv) + " at or above MaxSpreadSlow " + ins.MaxSpreadSlow.ToString("0.#", Inv);
		}
		if (ins.MinSpreadSlow > 0.0 && ins.CurrSpreadSlow < ins.MinSpreadSlow)
		{
			kind = "spreadmin";
			return "slow spread " + ins.CurrSpreadSlow.ToString("0.#", Inv) + " below MinSpreadSlow " + ins.MinSpreadSlow.ToString("0.#", Inv);
		}
		if (ins.MinSpreadSlow < 0.0)
		{
			// Average() of an empty list threw (right after Start, before the trade account's first price).
			double[] spreads = ins.spreads.ToArray();
			if (spreads.Length == 0)
			{
				kind = "spreadavg";
				return "the average slow spread is not known yet (no trade account price since the start)";
			}
			double avg = spreads.Average();
			if (ins.CurrSpreadSlow < avg + ins.MinSpreadSlow)
			{
				kind = "spreadavg";
				return "slow spread " + ins.CurrSpreadSlow.ToString("0.#", Inv) + " below the average " + avg.ToString("0.#", Inv) + " + MinSpreadSlow " + ins.MinSpreadSlow.ToString("0.#", Inv);
			}
		}
		if (TradePause > 0 && (now - orderLastSentTime).TotalSeconds < (double)(TradePause + 1))
		{
			kind = "tradepause";
			return "TradePause " + TradePause + " s: last order " + (now - orderLastSentTime).TotalSeconds.ToString("0", Inv) + " s ago";
		}
		if (MaxDelay > 0 && (now - ins.lastTickReceiveTime).TotalMilliseconds > (double)MaxDelay)
		{
			kind = "maxdelay";
			return "the trade account price is " + ((ins.lastTickReceiveTime == DateTime.MinValue) ? "missing" : (DurationText(now - ins.lastTickReceiveTime) + " old")) + " (MaxDelay " + MaxDelay + " ms)";
		}
		if (MaxErrors > 0 && ErrorCounter >= MaxErrors)
		{
			kind = "maxerrors";
			return "MaxErrors reached (" + ErrorCounter + " of " + MaxErrors + ")";
		}
		if (ins.OffsetCalc && ins.OffsetCalcTimeLast == DateTime.MinValue)
		{
			kind = "offset";
			return "the offset is not calculated yet (first calculation " + OffsetCalcInterval + " s after prices start)";
		}
		if (SlowSession.AllowedTradeInterval > 0)
		{
			double since = (now - (SlowSession.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds;
			if (since < (double)SlowSession.AllowedTradeInterval)
			{
				kind = "interval";
				return "AllowedTradeInterval " + SlowSession.AllowedTradeInterval + " s of the session: last order " + since.ToString("0", Inv) + " s ago";
			}
		}
		try
		{
			if (MaxAccumulatedLots > 0.0)
			{
				if (lstInstruments.Exists((TInstrument t) => t.ProcessingOrder))
				{
					kind = "lots";
					return "an order of another instrument is in progress (MaxAccumulatedLots)";
				}
				double open = lstOpenedOrders.Sum((FXOrder o) => o.Volume);
				if (open + ins.Lots > MaxAccumulatedLots)
				{
					kind = "lots";
					return "open lots " + open.ToString("0.##", Inv) + " + " + ins.Lots.ToString("0.##", Inv) + " above MaxAccumulatedLots " + MaxAccumulatedLots.ToString("0.##", Inv);
				}
			}
		}
		catch
		{
		}
		return null;
	}

	// A filter stopped the entry: one line with the reason if the difference is over DiffToOpen right now
	// (no line for quotes without a signal). At most once a minute per instrument and filter.
	private void SkipIfSignal(TInstrument ins, string kind, string reason)
	{
		if (string.IsNullOrEmpty(reason))
		{
			return;
		}
		double d = ins.DiffToOpen;
		bool buyOk = ins.allowedDirection == AllowedOpenDirection.Both || ins.allowedDirection == AllowedOpenDirection.BuyOnly;
		bool sellOk = ins.allowedDirection == AllowedOpenDirection.Both || ins.allowedDirection == AllowedOpenDirection.SellOnly;
		string side = null;
		double diff = 0.0;
		if (!ReverseTrading)
		{
			if (ins.CurrBuyDiff > d && buyOk)
			{
				side = "Buy";
				diff = ins.CurrBuyDiff;
			}
			else if (ins.CurrSellDiff > d && sellOk)
			{
				side = "Sell";
				diff = ins.CurrSellDiff;
			}
		}
		else if (ins.CurrSellDiff > d)
		{
			side = "Buy";
			diff = ins.CurrSellDiff;
		}
		else if (ins.CurrBuyDiff > d)
		{
			side = "Sell";
			diff = ins.CurrBuyDiff;
		}
		if (side != null)
		{
			MarketSkip(ins, side, diff, kind, reason);
		}
	}

	// Writes the open orders as soon as the list changes (called by the 1 s timer).
	private void SaveOrdersIfChanged()
	{
		string key = registryKey;
		if (string.IsNullOrEmpty(key))
		{
			return;
		}
		FXOrder[] snapshot;
		lock (orderSync)
		{
			snapshot = lstOpenedOrders.Where((FXOrder o) => o != null).ToArray();
		}
		string sig = string.Join(",", snapshot.Select((FXOrder o) => o.ExchangeOrderId));
		if (sig == savedOrdersSig)
		{
			return;
		}
		if (WriteOrders(key, snapshot))
		{
			savedOrdersSig = sig;
		}
	}

	// The Orders subkey: what method_6 (the periodic save) wrote, from a copy of the list and never by two
	// threads at once.
	private bool WriteOrders(string key, FXOrder[] orders)
	{
		lock (ordersSaveSync)
		{
			try
			{
				Registry.CurrentUser.DeleteSubKeyTree(key + "\\Orders", throwOnMissingSubKey: false);
			}
			catch (Exception)
			{
				return false;
			}
			for (int i = 0; i < orders.Length; i++)
			{
				try
				{
					orders[i].WriteToRegistry(key + "\\Orders\\Order_" + i);
				}
				catch
				{
				}
			}
			return true;
		}
	}
}
