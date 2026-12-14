using System;
using System.Collections.Generic;
using System.Linq;
using FXCommonObjects;
using MT5ConnectorClass;
using MT5Order = mtapi.mt5.Order;

namespace DAAS.Strategies.OneLeg;

// Order watchdog. Every order the strategy sends leaves the instrument "busy" (ProcessingOrder) until the
// connection answers with a fill or a rejection. Before this file an answer that never came (or came in a
// form the connector did not recognise, such as MT5's MARKET_CLOSED) left the instrument busy forever:
// no new orders and nothing in the log. Clone / restart were the only ways out.
//
// What this adds:
//  * one lock (orderSync) around sending an order, handling an order event and the timers that touch the
//    order lists, so a fill can no longer arrive before the strategy has recorded what it sent;
//  * a timeout for opening orders: after SentOrderTimeoutSeconds the account is checked (MT5) and a
//    position found there is taken over (so its hidden SL/TP and trailing work); otherwise the instrument
//    is released;
//  * an answer that arrives after that release is still matched to its instrument;
//  * a refused opening order is never sent again: the signal is gone, the log says why it failed;
//  * a refused close is retried at most every CloseRetrySeconds (the position must still be closed, but
//    not with one request per tick while the market is closed);
//  * a close without answer no longer switches the whole strategy off for good: new entries pause for
//    HangEntryPauseSeconds.
// Every one of these raises the strategy's error counter (the Errors column turns red) and writes an
// "ERROR:" line with the reason to the strategy log. No Telegram alerts.
public partial class OneLegStrategy
{
	private const int SentOrderTimeoutSeconds = 30;

	private const int CloseRetrySeconds = 1;

	private const int HangEntryPauseSeconds = 60;

	private readonly object orderSync = new object();

	// Close refused (e.g. market closed): exchange order id -> earliest time of the next close attempt.
	private readonly Dictionary<string, DateTime> closeRetryAfter = new Dictionary<string, DateTime>();

	// Order requests released by the watchdog: client order id -> instrument, for an answer that comes late.
	private readonly Dictionary<string, TInstrument> lateIds = new Dictionary<string, TInstrument>();

	// When an instrument was first seen busy without a matching sent order (fallback for the timeout).
	private readonly Dictionary<TInstrument, DateTime> busySince = new Dictionary<TInstrument, DateTime>();

	private DateTime entryPauseUntil = DateTime.MinValue;

	public bool ProcessOrder(FXSession session, FXOrder order)
	{
		lock (orderSync)
		{
			try
			{
				MatchLateAnswer(order);
				return ProcessOrderCore(session, order);
			}
			catch (Exception ex)
			{
				// Used to be swallowed by the main window's empty catch: the fill was lost without a trace.
				WriteLog("Error handling order event " + order?.ToString() + ": " + ex.Message);
				return false;
			}
		}
	}

	public void CheckForOpen(TInstrument Instrument, double Bid, double Ask, TInstrument masterInstrument = null, string masterDirection = "", double masterDiff = 0.0)
	{
		if (DateTime.Now < entryPauseUntil)
		{
			return;
		}
		lock (orderSync)
		{
			CheckForOpenCore(Instrument, Bid, Ask, masterInstrument, masterDirection, masterDiff);
		}
	}

	private void method_3(TInstrument tinstrument_0, string string_9, double double_5, double double_6)
	{
		lock (orderSync)
		{
			method_3Core(tinstrument_0, string_9, double_5, double_6);
		}
	}

	private void WatchdogReset()
	{
		lock (orderSync)
		{
			closeRetryAfter.Clear();
			lateIds.Clear();
			busySince.Clear();
			entryPauseUntil = DateTime.MinValue;
			ErrorCounter = 0;
			int_21 = 0;
		}
	}

	// An order problem: shown in the Errors column of the strategies list and explained in the log.
	private void Fault(string text)
	{
		errorCounter++;
		WriteLog("ERROR: " + text);
	}

	private static string Ms(DateTime from)
	{
		return ((int)(DateTime.Now - from).TotalMilliseconds).ToString() + " ms";
	}

	// method_4 waits SLDelay ms before setting the hidden SL / TP of a new order; that wait runs inside an
	// order event, so the lock is let go meanwhile (ticks and other orders must not wait for it).
	private void SleepUnlocked(int ms)
	{
		bool held = System.Threading.Monitor.IsEntered(orderSync);
		if (held)
		{
			System.Threading.Monitor.Exit(orderSync);
		}
		try
		{
			System.Threading.Thread.Sleep(ms);
		}
		finally
		{
			if (held)
			{
				System.Threading.Monitor.Enter(orderSync);
			}
		}
	}

	// The broker says the position does not exist any more: closed outside DAAS (by hand, stop out, the
	// broker's own SL) or while DAAS was off.
	private static readonly string[] PositionGoneParts = new string[] { "NOT_EXISTS", "NOT EXIST", "NOT_FOUND", "NOT FOUND", "NO SUCH POSITION", "INVALID_TICKET", "INVALID TICKET", "UNKNOWN POSITION", "ALREADY CLOSED" };

	private static bool IsPositionGone(string comment)
	{
		string c = (comment ?? string.Empty).ToUpperInvariant();
		return PositionGoneParts.Any((string p) => c.Contains(p));
	}

	private static bool IsMarketClosed(string comment)
	{
		string c = (comment ?? string.Empty).ToUpperInvariant();
		return c.Contains("MARKET_CLOSED") || c.Contains("MARKET IS CLOSED") || c.Contains("MARKET CLOSED");
	}

	// A close the broker refused: wait CloseRetrySeconds before the next attempt (on every tick it would
	// send a request per quote for as long as the market stays closed).
	private void CloseRefused(FXOrder order, string reason)
	{
		if (order == null || string.IsNullOrEmpty(order.ExchangeOrderId))
		{
			return;
		}
		if (IsPositionGone(reason))
		{
			// Retrying could never work (it used to go on forever, and the 10 s account check never removed it
			// because every attempt counted as a fresh request): the order leaves the list.
			lstOpenedOrders.Remove(order);
			closeRetryAfter.Remove(order.ExchangeOrderId);
			NewOrder = true;
			Fault("position #" + order.ExchangeOrderId + " [" + order.Symbol + "] removed externally, order removed (broker answer: " + reason + ")");
			return;
		}
		bool first = !closeRetryAfter.ContainsKey(order.ExchangeOrderId);
		closeRetryAfter[order.ExchangeOrderId] = DateTime.Now.AddSeconds(CloseRetrySeconds);
		if (first)
		{
			Fault("close of order #" + order.ExchangeOrderId + " [" + order.Symbol + "] refused by the broker: " + reason + " (answer after " + Ms(order.TimeSent) + "). The position is still open: the close is tried again at most every " + CloseRetrySeconds + " s while its exit condition holds");
		}
	}

	// A refused OPENING order: not sent again (the opportunity was at that moment). Logged with the reason.
	private void OpenRefused(TInstrument instrument, FXOrder sent, string reason)
	{
		string what = (sent != null) ? (sent.Side.ToString() + " " + sent.Volume.ToString("0.##") + " " + sent.Symbol + " at " + sent.RequestedPrice.ToString("0.#####")) : (instrument?.Name ?? "?");
		string when = (sent != null) ? (", answer after " + Ms(sent.TimeSent)) : string.Empty;
		Fault("entry " + what + " refused by the broker: " + (string.IsNullOrEmpty(reason) ? "no reason given" : reason) + when + ". Not retried: the next signal opens normally");
	}

	// True while a refused close has to wait. Called from the close path in method_3Core.
	private bool CloseRetryWait(FXOrder order)
	{
		if (order == null || string.IsNullOrEmpty(order.ExchangeOrderId))
		{
			return false;
		}
		if (!closeRetryAfter.TryGetValue(order.ExchangeOrderId, out DateTime after))
		{
			return false;
		}
		return DateTime.Now < after;
	}

	// The close went through: forget its retry state.
	private void CloseDone(FXOrder order)
	{
		if (order != null && !string.IsNullOrEmpty(order.ExchangeOrderId) && closeRetryAfter.Remove(order.ExchangeOrderId))
		{
			WriteLog("Order #" + order.ExchangeOrderId + " closed after refused attempts");
		}
	}

	// An answer for an order request the watchdog had already released: give the instrument its id back
	// so the normal handling below records the fill (or the rejection).
	private void MatchLateAnswer(FXOrder order)
	{
		if (order == null || string.IsNullOrEmpty(order.ClientOrderId) || lateIds.Count == 0)
		{
			return;
		}
		if (!lateIds.TryGetValue(order.ClientOrderId, out TInstrument instrument))
		{
			return;
		}
		lateIds.Remove(order.ClientOrderId);
		if (order.Status != ordStatus.FILLED)
		{
			WriteLog("Late answer for order request " + order.ClientOrderId + ": " + order.Status.ToString().ToLower() + " " + order.Comment + " (instrument was already released)");
			return;
		}
		if (instrument.tempId != string.Empty)
		{
			// Another order of this instrument is in flight; its id cannot be replaced.
			Fault("late fill for order request " + order.ClientOrderId + " (" + order.Symbol + " #" + order.ExchangeOrderId + ") could not be taken over while another order is in flight: the position is NOT managed, check the account");
			return;
		}
		WriteLog("Late fill for order request " + order.ClientOrderId + " (" + order.Symbol + "): taken over");
		instrument.tempId = order.ClientOrderId;
		instrument.ProcessingOrder = true;
	}

	// Close / partial requests without answer (lstOpenedOrders): used to switch the strategy off for good and,
	// because the order's id was cleared before the instrument was looked up, to free the wrong instrument.
	public void CheckForHangedOrders()
	{
		if (!enabled || !AllConnected())
		{
			return;
		}
		lock (orderSync)
		{
			lstOpenedOrders.RemoveAll((FXOrder o) => o == null);
			foreach (FXOrder order in lstOpenedOrders)
			{
				if ((order.ClientOrderId == string.Empty && order.CloseOrderId == string.Empty) || (DateTime.Now - order.TimeSent).TotalSeconds <= 120.0)
				{
					continue;
				}
				string id = order.ClientOrderId;
				TInstrument instrument = (id == string.Empty) ? null : lstInstruments.FirstOrDefault((TInstrument t) => t.tempId == id);
				int_21++;
				order.ClientOrderId = string.Empty;
				order.CloseOrderId = string.Empty;
				order.errorCounter++;
				if (instrument != null)
				{
					instrument.ProcessingOrder = false;
					instrument.tempId = string.Empty;
				}
				entryPauseUntil = DateTime.Now.AddSeconds(HangEntryPauseSeconds);
				Fault("no response from the broker in 2 minutes for request " + id + " on order #" + order.ExchangeOrderId + " [" + order.Symbol + "] (sent " + order.TimeSent.ToString("HH:mm:ss.fff") + "): request released, the exit is tried again on its next trigger; new entries paused for " + HangEntryPauseSeconds + " s");
			}
			int_21 = 0;
		}
	}

	// Opening requests without answer (lstOrdersSent): nothing looked at these before.
	private void CheckSentOrders()
	{
		if (SlowSession == null)
		{
			return;
		}
		lock (orderSync)
		{
			foreach (TInstrument instrument in lstInstruments)
			{
				if (!instrument.ProcessingOrder || instrument.tempId == string.Empty)
				{
					busySince.Remove(instrument);
					continue;
				}
				string id = instrument.tempId;
				// A close in flight belongs to an open order: CheckForHangedOrders handles it.
				if (lstOpenedOrders.Exists((FXOrder o) => o != null && o.ClientOrderId == id))
				{
					busySince.Remove(instrument);
					continue;
				}
				FXOrder sent = lstOrdersSent.LastOrDefault((FXOrder o) => o != null && o.ClientOrderId == id);
				// The time the request was sent; without a matching sent order, when the instrument was first seen busy.
				DateTime since;
				if (sent != null)
				{
					since = sent.TimeSent;
				}
				else if (!busySince.TryGetValue(instrument, out since))
				{
					since = DateTime.Now;
					busySince[instrument] = since;
				}
				if ((DateTime.Now - since).TotalSeconds < SentOrderTimeoutSeconds)
				{
					continue;
				}
				busySince.Remove(instrument);
				string what = (sent != null) ? (sent.Side.ToString() + " " + sent.Volume.ToString("0.##") + " " + sent.Symbol) : instrument.Name;
				FXOrder found = (sent != null) ? FindUnmanagedPosition(sent) : null;
				if (found != null)
				{
					found.ClientOrderId = id;
					Fault("no answer in " + SentOrderTimeoutSeconds + " s for entry request " + id + " (" + what + ", sent " + since.ToString("HH:mm:ss.fff") + "), but position #" + found.ExchangeOrderId + " is open on the account at " + found.FillPrice.ToString("0.#####") + ": taken over, its exits are managed from now");
					ProcessOrderCore(SlowSession, found);
					if (instrument.ProcessingOrder && instrument.tempId == id)
					{
						instrument.ProcessingOrder = false;
						instrument.tempId = string.Empty;
					}
				}
				else
				{
					instrument.ProcessingOrder = false;
					instrument.tempId = string.Empty;
					lateIds[id] = instrument;
					if (sent != null)
					{
						lstOrdersSent.Remove(sent);
					}
					Fault("no answer in " + SentOrderTimeoutSeconds + " s for entry request " + id + " (" + what + ", sent " + since.ToString("HH:mm:ss.fff") + ") and no matching position found on the account" + ((SlowSession.quoteConnectionType == SessionType.MT5) ? string.Empty : " (account not checked: MT5 direct only)") + ": instrument released, see the connection log for request " + id);
				}
			}
		}
	}

	// MT5 (direct connection) only: a position on the account that matches the order sent (symbol, side,
	// volume, opened around the time it was sent) and that no One Leg strategy manages.
	private FXOrder FindUnmanagedPosition(FXOrder sent)
	{
		try
		{
			if (SlowSession.quoteConnectionType != SessionType.MT5 || !(SlowSession.QuotesSession is GClass31 mt5) || mt5.mt5ConnectionType_0 != MT5ConnectionType.Direct || mt5.mt5API_0 == null || !mt5.mt5API_0.Connected)
			{
				return null;
			}
			double shift = mt5.ServerTimeShift;
			if (shift == -2147483648.0)
			{
				return null;
			}
			HashSet<string> managed = new HashSet<string>();
			foreach (object s in arbStrategies ?? new List<object>())
			{
				if (s is OneLegStrategy ol && ol.lstOpenedOrders != null)
				{
					foreach (FXOrder o in ol.lstOpenedOrders.ToArray())
					{
						if (o != null && !string.IsNullOrEmpty(o.ExchangeOrderId))
						{
							managed.Add(o.ExchangeOrderId);
						}
					}
				}
			}
			DateTime sentServer = sent.TimeSent.AddSeconds(shift);
			List<MT5Order> matches = new List<MT5Order>();
			foreach (MT5Order p in mt5.mt5API_0.GetOpenedOrders())
			{
				ordSide side = (p.OrderType == mtapi.mt5.OrderType.Sell) ? ordSide.SELL : ordSide.BUY;
				if (p.Symbol == sent.Symbol && side == sent.Side && Math.Abs(p.Lots - sent.Volume) < 1E-06 && !managed.Contains(p.Ticket.ToString()) && Math.Abs((p.OpenTime - sentServer).TotalSeconds) <= 60.0)
				{
					matches.Add(p);
				}
			}
			if (matches.Count != 1)
			{
				if (matches.Count > 1)
				{
					Fault(matches.Count + " unmanaged positions match entry request " + sent.ClientOrderId + " (" + sent.Symbol + "): none taken over, check the account");
				}
				return null;
			}
			MT5Order m = matches[0];
			FXOrder fill = new FXOrder();
			fill.CreationDate = DateTime.Now;
			fill.ExchangeOrderId = m.Ticket.ToString();
			fill.Symbol = m.Symbol;
			fill.Side = sent.Side;
			fill.Volume = m.Lots;
			fill.FilledQty = m.Lots;
			fill.FillPrice = m.OpenPrice;
			fill.Comment = m.Comment ?? string.Empty;
			fill.Status = ordStatus.FILLED;
			return fill;
		}
		catch (Exception ex)
		{
			WriteLog("Account check for entry request " + sent.ClientOrderId + " failed: " + ex.Message);
			return null;
		}
	}
}
