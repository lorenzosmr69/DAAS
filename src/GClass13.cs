using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FIX_API_Library;
using FXCommonObjects;
using MT4ConnectorClass;
using MT5ConnectorClass;
using TradingAPI.MT4Server;
using mtapi.mt5;

public static class GClass13
{
	private sealed class Class172
	{
		public FXOrder fxorder_0;

		internal bool method_0(GClass36 gclass36_0)
		{
			return gclass36_0.string_0 == fxorder_0.Symbol;
		}
	}

	[Serializable]
	private sealed class Class173
	{
		public static readonly Class173 class173_0 = new Class173();

		public static Func<char, bool> func_0;

		internal bool method_0(char char_0)
		{
			if (!char.IsLetterOrDigit(char_0) && char_0 != '_')
			{
				return char_0 != '-';
			}
			return false;
		}
	}

	private sealed class Class174
	{
		public FXOrder fxorder_0;

		internal bool method_0(mtapi.mt5.Order order_0)
		{
			return order_0.Ticket.ToString() == fxorder_0.ExchangeOrderId;
		}
	}

	private sealed class Class175
	{
		public GClass36 gclass36_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			if (gclass47_0.Name.Contains(gclass36_0.string_1))
			{
				return gclass47_0.Name.Contains(Class439.smethod_0(-435390424));
			}
			return false;
		}
	}

	public static string[] smethod_0(this FXOrder fxorder_0)
	{
		string text = Class439.smethod_0(-435410623);
		if (fxorder_0.Side == ordSide.SELL)
		{
			text = Class439.smethod_0(-435410593);
		}
		string[] array = new string[13];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[3] = string.Empty;
		array[4] = string.Empty;
		array[5] = string.Empty;
		array[6] = string.Empty;
		array[7] = string.Empty;
		array[8] = string.Empty;
		array[9] = string.Empty;
		array[10] = string.Empty;
		array[11] = string.Empty;
		array[12] = Class439.smethod_0(-435319864);
		array[0] = fxorder_0.ExchangeOrderId;
		array[1] = fxorder_0.CreationDate.ToString(Class439.smethod_0(-435319872));
		array[2] = text;
		array[3] = fxorder_0.Volume.ToString(Class439.smethod_0(-435391441));
		array[4] = fxorder_0.Symbol;
		array[5] = fxorder_0.Comment;
		array[6] = fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649));
		array[7] = fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435410649));
		array[8] = fxorder_0.HiddenTakeProfit.ToString(Class439.smethod_0(-435410649));
		array[9] = fxorder_0.ExecutionTimeOpen.ToString();
		array[10] = fxorder_0.SlippageOpen.ToString();
		array[11] = fxorder_0.Profit.ToString(Class439.smethod_0(-435391441));
		return array;
	}

	public static string[] smethod_1(this FXOrder fxorder_0)
	{
		string text = Class439.smethod_0(-435410623);
		if (fxorder_0.Side == ordSide.SELL)
		{
			text = Class439.smethod_0(-435410593);
		}
		string[] array = new string[9];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[3] = string.Empty;
		array[4] = string.Empty;
		array[5] = string.Empty;
		array[6] = string.Empty;
		array[7] = string.Empty;
		array[8] = string.Empty;
		array[0] = fxorder_0.ExchangeOrderId;
		array[1] = fxorder_0.CreationDate.ToString(Class439.smethod_0(-435319872));
		array[2] = text;
		array[3] = fxorder_0.Volume.ToString(Class439.smethod_0(-435391441));
		array[4] = fxorder_0.Symbol;
		array[5] = fxorder_0.Comment;
		array[6] = fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649));
		array[7] = fxorder_0.Profit.ToString(Class439.smethod_0(-435391441));
		array[8] = Class439.smethod_0(-435408758);
		return array;
	}

	public static string[] smethod_2(this FXOrder fxorder_0)
	{
		string text = Class439.smethod_0(-435410623);
		if (fxorder_0.Side == ordSide.SELL)
		{
			text = Class439.smethod_0(-435410593);
		}
		string[] array = new string[11];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[3] = string.Empty;
		array[4] = string.Empty;
		array[5] = string.Empty;
		array[6] = string.Empty;
		array[7] = string.Empty;
		array[8] = string.Empty;
		array[9] = string.Empty;
		array[10] = Class439.smethod_0(-435319864);
		array[0] = fxorder_0.ExchangeOrderId;
		array[1] = fxorder_0.CreationDate.ToString(Class439.smethod_0(-435319872));
		array[2] = text;
		array[3] = fxorder_0.Volume.ToString(Class439.smethod_0(-435391441));
		array[4] = fxorder_0.Symbol;
		array[5] = fxorder_0.Comment;
		array[6] = fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649));
		array[7] = fxorder_0.ExecutionTimeOpen.ToString();
		array[8] = fxorder_0.SlippageOpen.ToString();
		array[9] = fxorder_0.Profit.ToString(Class439.smethod_0(-435391441));
		return array;
	}

	public static string[] smethod_3(this FXOrder fxorder_0)
	{
		string text = Class439.smethod_0(-435410623);
		if (fxorder_0.Side == ordSide.SELL)
		{
			text = Class439.smethod_0(-435410593);
		}
		string[] array = new string[14];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[3] = string.Empty;
		array[4] = string.Empty;
		array[5] = string.Empty;
		array[6] = string.Empty;
		array[7] = string.Empty;
		array[8] = string.Empty;
		array[9] = string.Empty;
		array[10] = string.Empty;
		array[11] = string.Empty;
		array[12] = string.Empty;
		array[13] = string.Empty;
		array[0] = fxorder_0.ExchangeOrderId;
		array[1] = fxorder_0.CreationDate.ToString(Class439.smethod_0(-435319872));
		array[2] = text;
		array[3] = fxorder_0.Volume.ToString(Class439.smethod_0(-435391441));
		array[4] = fxorder_0.Symbol;
		array[5] = fxorder_0.Comment;
		array[6] = fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649));
		array[7] = fxorder_0.ExecutionTimeOpen.ToString();
		array[8] = fxorder_0.SlippageOpen.ToString();
		array[9] = fxorder_0.CloseDate.ToString(Class439.smethod_0(-435319872));
		array[10] = fxorder_0.ClosePrice.ToString(Class439.smethod_0(-435410649));
		array[11] = fxorder_0.ExecutionTimeClose.ToString();
		array[12] = fxorder_0.SlippageClose.ToString();
		array[13] = fxorder_0.Profit.ToString(Class439.smethod_0(-435391441));
		return array;
	}

	public static string[] smethod_4(this FXOrder fxorder_0)
	{
		string text = Class439.smethod_0(-435410623);
		if (fxorder_0.Side == ordSide.SELL)
		{
			text = Class439.smethod_0(-435410593);
		}
		string[] array = new string[10];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[3] = string.Empty;
		array[4] = string.Empty;
		array[5] = string.Empty;
		array[6] = string.Empty;
		array[7] = string.Empty;
		array[8] = string.Empty;
		array[9] = string.Empty;
		array[0] = fxorder_0.ExchangeOrderId;
		array[1] = fxorder_0.CreationDate.ToString(Class439.smethod_0(-435319872));
		array[2] = text;
		array[3] = fxorder_0.Volume.ToString(Class439.smethod_0(-435391441));
		array[4] = fxorder_0.Symbol;
		array[5] = fxorder_0.Comment;
		array[6] = fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649));
		array[7] = fxorder_0.CloseDate.ToString(Class439.smethod_0(-435319872));
		array[8] = fxorder_0.ClosePrice.ToString(Class439.smethod_0(-435410649));
		array[9] = fxorder_0.Profit.ToString(Class439.smethod_0(-435391441));
		return array;
	}

	public static bool smethod_5(this FXOrder fxorder_0, FXSession fxsession_0, double double_0)
	{
		Class172 @class = new Class172();
		@class.fxorder_0 = fxorder_0;
		if (fxsession_0 == null)
		{
			return false;
		}
		if (fxsession_0.QuotesSession == null)
		{
			return false;
		}
		double num = 0.0;
		try
		{
			Class175 class2 = new Class175();
			if (fxsession_0.quoteConnectionType == SessionType.MT4 && !@class.fxorder_0.IsVirtual)
			{
				double profit = @class.fxorder_0.Profit;
				bool flag = false;
				TradingAPI.MT4Server.Order[] array = null;
				if ((fxsession_0.QuotesSession as GClass28).mt4ConnectionType_0 == MT4ConnectionType.Direct)
				{
					QuoteClient quoteClient_ = (fxsession_0.QuotesSession as GClass28).quoteClient_0;
					if (quoteClient_ == null || !quoteClient_.Connected)
					{
						return false;
					}
					array = quoteClient_.GetOpenedOrders();
				}
				if ((fxsession_0.QuotesSession as GClass28).mt4ConnectionType_0 == MT4ConnectionType.Terminal)
				{
					if ((fxsession_0.QuotesSession as GClass28).gclass50_0 == null)
					{
						return false;
					}
					if ((fxsession_0.QuotesSession as GClass28).gclass50_0.gclass39_0 == null || !(fxsession_0.QuotesSession as GClass28).gclass50_0.gclass39_0.bool_0)
					{
						return false;
					}
					array = (fxsession_0.QuotesSession as GClass28).gclass50_0.gclass39_0.method_0();
				}
				try
				{
					TradingAPI.MT4Server.Order[] array2 = array;
					foreach (TradingAPI.MT4Server.Order order in array2)
					{
						if (order.Ticket.ToString() == @class.fxorder_0.ExchangeOrderId)
						{
							@class.fxorder_0.Profit = order.Profit;
							@class.fxorder_0.Comission = order.Commission;
							flag = true;
						}
					}
				}
				catch (Exception)
				{
					@class.fxorder_0.Profit = profit;
					return false;
				}
				if (flag)
				{
					return true;
				}
			}
			if (fxsession_0.quoteConnectionType == SessionType.MT5 && !@class.fxorder_0.IsVirtual && (fxsession_0.QuotesSession as GClass31).mt5ConnectionType_0 == MT5ConnectionType.Direct)
			{
				double profit2 = @class.fxorder_0.Profit;
				MT5API mt5API_ = (fxsession_0.QuotesSession as GClass31).mt5API_0;
				if (mt5API_ == null || !mt5API_.Connected)
				{
					return false;
				}
				bool flag2 = false;
				try
				{
					mtapi.mt5.Order[] openedOrders = mt5API_.GetOpenedOrders();
					foreach (mtapi.mt5.Order order2 in openedOrders)
					{
						if (order2.Ticket.ToString() == @class.fxorder_0.ExchangeOrderId)
						{
							@class.fxorder_0.Profit = order2.Profit;
							@class.fxorder_0.Comission = order2.Commission;
							flag2 = true;
						}
					}
				}
				catch (Exception)
				{
					@class.fxorder_0.Profit = profit2;
					return false;
				}
				if (flag2)
				{
					return true;
				}
				// Position already closed: MT5's own profit formula (contract size, profit currency
				// conversion) instead of the name-based estimate below, which fails on indices.
				if (@class.fxorder_0.ClosePrice > 0.0 && @class.fxorder_0.FillPrice > 0.0 && @class.fxorder_0.Volume > 0.0)
				{
					try
					{
						// Profit already in account currency: exact from the contract size (the library's
						// own formula rounds US30 to 106.20 where MT5 books 106.25); else let it convert.
						double move = (@class.fxorder_0.Side == ordSide.BUY) ? (@class.fxorder_0.ClosePrice - @class.fxorder_0.FillPrice) : (@class.fxorder_0.FillPrice - @class.fxorder_0.ClosePrice);
						mtapi.mt5.SymbolInfo info = mt5API_.Symbols?.GetInfo(@class.fxorder_0.Symbol);
						double mt5Profit = (info != null && info.ContractSize > 0.0 && !string.IsNullOrEmpty(info.ProfitCurrency) && string.Equals(info.ProfitCurrency, mt5API_.AccountCurrency, StringComparison.OrdinalIgnoreCase)) ? (move * @class.fxorder_0.Volume * info.ContractSize) : mt5API_.CalculateOrderProfit(@class.fxorder_0.Symbol, @class.fxorder_0.FillPrice, @class.fxorder_0.ClosePrice, @class.fxorder_0.Volume, @class.fxorder_0.Side == ordSide.BUY);
						if (!double.IsNaN(mt5Profit) && !double.IsInfinity(mt5Profit))
						{
							@class.fxorder_0.Profit = Math.Round(mt5Profit, 2);
							return true;
						}
					}
					catch (Exception)
					{
					}
				}
			}
			if (fxsession_0.quoteConnectionType == SessionType.TRADELOCKER || fxsession_0.quoteConnectionType == SessionType.DXTRADE || fxsession_0.quoteConnectionType == SessionType.XTB)
			{
				FXOrder tlOrder = @class.fxorder_0;
				bool tlConn = BrokerConnectorLoaded(fxsession_0);
				// Closed trade P/L the broker reported (push / closed-positions report) is exact: keep it. Strategies call
				// this again on the same order (floating P/L, then the close), so only a Profit that still equals the
				// broker's figure counts; a DAAS estimate from an earlier call is recomputed.
				if (tlConn && !tlOrder.IsVirtual && BrokerHasProfit(fxsession_0, tlOrder))
				{
					return true;
				}
				if (tlConn)
				{
					// Contract size (units per lot) from the instrument details; indices / CFDs have no usable name-based
					// estimate below (it throws on DAX.C, NSDQ.C and left 0.00). Without details, non-FX names assume 1 unit per lot.
					double tlContract = BrokerContractSize(fxsession_0, tlOrder.Symbol);
					bool tlKnown = tlContract > 0.0;
					if (!tlKnown && !TlFxLikeName(tlOrder.Symbol))
					{
						tlContract = 1.0;
					}
					if (tlContract > 0.0)
					{
						double tlClose = tlOrder.ClosePrice;
						if (tlClose == 0.0)
						{
							GClass47 tlSymbol = (fxsession_0.QuotesSession as GInterface0).SymbolsList.GetSymbolByName(tlOrder.Symbol, partialMatch: true);
							if (tlSymbol != null)
							{
								tlClose = (tlOrder.Side == ordSide.SELL) ? tlSymbol.double_5 : tlSymbol.double_4;
							}
						}
						if (tlClose > 0.0 && tlOrder.FillPrice > 0.0 && tlOrder.Volume > 0.0)
						{
							double tlMove = (tlOrder.Side == ordSide.SELL) ? (tlOrder.FillPrice - tlClose) : (tlClose - tlOrder.FillPrice);
							double tlProfit = tlMove * tlOrder.Volume * tlContract;
							if (tlKnown)
							{
								tlProfit = TlToAccountCurrency(fxsession_0, tlOrder.Symbol, tlProfit);
							}
							if (!double.IsNaN(tlProfit) && !double.IsInfinity(tlProfit))
							{
								tlOrder.Profit = Math.Round(tlProfit, 2);
								return true;
							}
						}
					}
				}
			}
			if (fxsession_0.quoteConnectionType == SessionType.MT5 || fxsession_0.quoteConnectionType == SessionType.MT4 || fxsession_0.quoteConnectionType == SessionType.TRADELOCKER || fxsession_0.quoteConnectionType == SessionType.DXTRADE || fxsession_0.quoteConnectionType == SessionType.XTB)
			{
				double_0 = 100000.0;
				if (@class.fxorder_0.Symbol.Contains(Class439.smethod_0(-435319890)) || @class.fxorder_0.Symbol.Contains(Class439.smethod_0(-435319900)))
				{
					double_0 = 100.0;
				}
			}
			if (fxsession_0.quoteConnectionType == SessionType.FIX && fxsession_0.QuotesSession != null && (fxsession_0.QuotesSession as FIXConnect)._Provider == FIXProvider.LMAX)
			{
				double_0 = 10000.0;
			}
			if (fxsession_0.quoteConnectionType == SessionType.FIX && fxsession_0.QuotesSession != null && (fxsession_0.QuotesSession as FIXConnect)._Provider == FIXProvider.BJF)
			{
				double_0 = 100000.0;
			}
			if (@class.fxorder_0.Symbol.Length < 6 && fxsession_0.quoteConnectionType != 0 && fxsession_0.quoteConnectionType != SessionType.MT4 && fxsession_0.quoteConnectionType != SessionType.MT5 && fxsession_0.quoteConnectionType != SessionType.TRADELOCKER && fxsession_0.quoteConnectionType != SessionType.DXTRADE && fxsession_0.quoteConnectionType != SessionType.XTB)
			{
				@class.fxorder_0.Profit = 0.0;
				return false;
			}
			GClass47 symbolByName = (fxsession_0.QuotesSession as GInterface0).SymbolsList.GetSymbolByName(@class.fxorder_0.Symbol, partialMatch: true);
			if (symbolByName == null)
			{
				return false;
			}
			double num2 = @class.fxorder_0.ClosePrice;
			if (num2 == 0.0)
			{
				num2 = ((@class.fxorder_0.Side == ordSide.SELL) ? symbolByName.double_5 : symbolByName.double_4);
			}
			if (num2 == 0.0)
			{
				return false;
			}
			string text = symbolByName.Name;
			class2.gclass36_0 = (fxsession_0.QuotesSession as GInterface0).indicesList.FirstOrDefault(@class.method_0);
			if (class2.gclass36_0 != null)
			{
				double_0 = 1.0;
				if (class2.gclass36_0.string_1 == Class439.smethod_0(-435390424))
				{
					num = ((@class.fxorder_0.Side != ordSide.SELL) ? Math.Round(double_0 * @class.fxorder_0.Volume * (num2 - @class.fxorder_0.FillPrice), 2) : Math.Round(double_0 * @class.fxorder_0.Volume * (@class.fxorder_0.FillPrice - num2), 2));
					@class.fxorder_0.Profit = num;
					return true;
				}
				symbolByName = (fxsession_0.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(class2.method_0);
				if (symbolByName == null)
				{
					return false;
				}
				@class.fxorder_0.Comission = -2.0 * class2.gclass36_0.double_0 * @class.fxorder_0.Volume;
				double_0 = ((@class.fxorder_0.Side == ordSide.SELL) ? symbolByName.double_5 : symbolByName.double_4);
				if (symbolByName.Name.StartsWith(Class439.smethod_0(-435390424)))
				{
					double_0 = 1.0 / double_0;
				}
				text = symbolByName.Name + Class439.smethod_0(-435319885);
			}
			if (text.Contains(Class439.smethod_0(-435390424)))
			{
				num = ((@class.fxorder_0.Side != ordSide.SELL) ? Math.Round(double_0 * @class.fxorder_0.Volume * (num2 - @class.fxorder_0.FillPrice), 2) : Math.Round(double_0 * @class.fxorder_0.Volume * (@class.fxorder_0.FillPrice - num2), 2));
				if (text.StartsWith(Class439.smethod_0(-435390424)))
				{
					num = Math.Round(num / num2, 2);
				}
			}
			else
			{
				string text2 = text.Replace(Class439.smethod_0(-435380371), string.Empty).Replace(Class439.smethod_0(-435412735), string.Empty).Replace(Class439.smethod_0(-435407579), string.Empty)
					.Replace(Class439.smethod_0(-435414108), string.Empty)
					.Substring(3, 3);
				string text3 = string.Empty;
				if (text.Contains(Class439.smethod_0(-435412735)))
				{
					text3 = Class439.smethod_0(-435412735);
				}
				string text4 = string.Empty;
				if (text3 == string.Empty && text.Length > 6)
				{
					text4 = text.Substring(6, text.Length - 6);
				}
				GClass47 symbolByName2 = (fxsession_0.QuotesSession as GInterface0).SymbolsList.GetSymbolByName(text2 + text3 + Class439.smethod_0(-435390424) + text4, partialMatch: true);
				if (symbolByName2 != null)
				{
					num = ((@class.fxorder_0.Side != ordSide.SELL) ? Math.Round(double_0 * @class.fxorder_0.Volume * (num2 - @class.fxorder_0.FillPrice) * symbolByName2.double_4, 2) : Math.Round(double_0 * @class.fxorder_0.Volume * (@class.fxorder_0.FillPrice - num2) * symbolByName2.double_5, 2));
				}
				if (symbolByName2 == null)
				{
					symbolByName2 = (fxsession_0.QuotesSession as GInterface0).SymbolsList.GetSymbolByName(Class439.smethod_0(-435390424) + text3 + text2 + text4, partialMatch: true);
					if (symbolByName2 != null)
					{
						num = ((@class.fxorder_0.Side != ordSide.SELL) ? Math.Round(double_0 * @class.fxorder_0.Volume * (num2 - @class.fxorder_0.FillPrice) / symbolByName2.double_4, 2) : Math.Round(double_0 * @class.fxorder_0.Volume * (@class.fxorder_0.FillPrice - num2) / symbolByName2.double_5, 2));
					}
				}
			}
		}
		catch
		{
			return false;
		}
		if (!double.IsInfinity(num) && !double.IsNaN(num) && !double.IsNegativeInfinity(num) && !double.IsPositiveInfinity(num))
		{
			@class.fxorder_0.Profit = num;
			return true;
		}
		return false;
	}

	public static void smethod_6(this FXOrder fxorder_0, FXSession fxsession_0, double double_0)
	{
		if (fxsession_0 == null || fxsession_0.QuotesSession == null || fxorder_0.IsVirtual || Math.Abs(fxorder_0.Comission) > 0.01)
		{
			return;
		}
		if (fxsession_0.quoteConnectionType == SessionType.MT4)
		{
			QuoteClient quoteClient_ = (fxsession_0.QuotesSession as GClass28).quoteClient_0;
			if (quoteClient_ == null || !quoteClient_.Connected)
			{
				return;
			}
			try
			{
				TradingAPI.MT4Server.Order[] openedOrders = quoteClient_.GetOpenedOrders();
				foreach (TradingAPI.MT4Server.Order order in openedOrders)
				{
					if (order.Ticket.ToString() == fxorder_0.ExchangeOrderId)
					{
						fxorder_0.Comission = order.Commission;
					}
				}
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		if (fxsession_0.quoteConnectionType == SessionType.MT5 && !fxorder_0.IsVirtual && (fxsession_0.QuotesSession as GClass31).mt5ConnectionType_0 == MT5ConnectionType.Direct)
		{
			MT5API mt5API_ = (fxsession_0.QuotesSession as GClass31).mt5API_0;
			if (mt5API_ == null || !mt5API_.Connected)
			{
				return;
			}
			try
			{
				mtapi.mt5.Order[] openedOrders2 = mt5API_.GetOpenedOrders();
				foreach (mtapi.mt5.Order order2 in openedOrders2)
				{
					if (order2.Ticket.ToString() == fxorder_0.ExchangeOrderId)
					{
						fxorder_0.Comission = order2.Commission;
					}
				}
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		if (fxsession_0.quoteConnectionType == SessionType.TRADELOCKER || fxsession_0.quoteConnectionType == SessionType.DXTRADE || fxsession_0.quoteConnectionType == SessionType.XTB)
		{
			// Round-turn commission on the notional from the instrument's contract size (the estimate below
			// assumes 100000 units per lot, 1000x too much for gold, and cannot handle index names).
			bool tlConn = BrokerConnectorLoaded(fxsession_0);
			double tlContract = tlConn ? BrokerContractSize(fxsession_0, fxorder_0.Symbol) : 0.0;
			if (tlContract > 0.0 && fxorder_0.FillPrice > 0.0 && fxorder_0.Volume > 0.0)
			{
				double tlNotional = TlToAccountCurrency(fxsession_0, fxorder_0.Symbol, fxorder_0.Volume * tlContract * fxorder_0.FillPrice);
				if (!double.IsNaN(tlNotional) && !double.IsInfinity(tlNotional))
				{
					fxorder_0.Comission = -2.0 * Math.Round(tlNotional * double_0 / 1000000.0, 2);
					return;
				}
			}
		}
		double num = 1.0;
		if (fxsession_0.quoteConnectionType == SessionType.MT4 || fxsession_0.quoteConnectionType == SessionType.MT5 || fxsession_0.quoteConnectionType == SessionType.TRADELOCKER || fxsession_0.quoteConnectionType == SessionType.DXTRADE || fxsession_0.quoteConnectionType == SessionType.XTB)
		{
			num = 100000.0;
		}
		if ((fxsession_0.quoteConnectionType == SessionType.TRADELOCKER || fxsession_0.quoteConnectionType == SessionType.DXTRADE || fxsession_0.quoteConnectionType == SessionType.XTB) && (fxorder_0.Symbol.Contains(Class439.smethod_0(-435319890)) || fxorder_0.Symbol.Contains(Class439.smethod_0(-435319900))))
		{
			// Same gold rule as the profit estimate in smethod_5 (contract size not loaded).
			num = 100.0;
		}
		if (fxsession_0.quoteConnectionType == SessionType.FIX && fxsession_0.QuotesSession != null && (fxsession_0.QuotesSession as FIXConnect)._Provider == FIXProvider.LMAX)
		{
			num = 10000.0;
		}
		GClass47 symbolByName = (fxsession_0.QuotesSession as GInterface0).SymbolsList.GetSymbolByName(fxorder_0.Symbol, partialMatch: true);
		if (symbolByName == null)
		{
			return;
		}
		if (fxorder_0.Symbol.Length < 6)
		{
			fxorder_0.Comission = 0.0;
			return;
		}
		double num2 = 0.0;
		try
		{
			if (symbolByName.Name.Contains(Class439.smethod_0(-435390424)))
			{
				num2 = Math.Round(num * fxorder_0.Volume * fxorder_0.FillPrice * double_0 / 1000000.0, 2);
				if (symbolByName.Name.StartsWith(Class439.smethod_0(-435390424)))
				{
					num2 = ((fxorder_0.Side != ordSide.SELL) ? Math.Round(num2 / fxorder_0.FillPrice, 2) : Math.Round(num2 / fxorder_0.FillPrice, 2));
				}
			}
			else
			{
				string text = symbolByName.Name.Replace(Class439.smethod_0(-435380371), string.Empty).Replace(Class439.smethod_0(-435412735), string.Empty).Replace(Class439.smethod_0(-435407579), string.Empty)
					.Replace(Class439.smethod_0(-435414108), string.Empty)
					.Substring(3, 3);
				string text2 = string.Empty;
				if (symbolByName.Name.Contains(Class439.smethod_0(-435412735)))
				{
					text2 = Class439.smethod_0(-435412735);
				}
				string text3 = string.Empty;
				if (text2 == string.Empty && symbolByName.Name.Length > 6)
				{
					text3 = symbolByName.Name.Substring(6, symbolByName.Name.Length - 6);
				}
				GClass47 symbolByName2 = (fxsession_0.QuotesSession as GInterface0).SymbolsList.GetSymbolByName(text + text2 + Class439.smethod_0(-435390424) + text3, partialMatch: true);
				if (symbolByName2 != null)
				{
					num2 = Math.Round(num * fxorder_0.Volume * fxorder_0.FillPrice * symbolByName2.double_4 * double_0 / 1000000.0, 2);
				}
				if (symbolByName2 == null)
				{
					symbolByName2 = (fxsession_0.QuotesSession as GInterface0).SymbolsList.GetSymbolByName(Class439.smethod_0(-435390424) + text2 + text + text3, partialMatch: true);
					if (symbolByName2 != null)
					{
						num2 = Math.Round(num * fxorder_0.Volume * fxorder_0.FillPrice / symbolByName2.double_4 * double_0 / 1000000.0, 2);
					}
				}
			}
		}
		catch
		{
		}
		fxorder_0.Comission = -2.0 * num2;
	}

	// TradeLocker / DXtrade names that look like a currency pair (6 letters before any suffix such as ".C").
	private static bool TlFxLikeName(string symbol)
	{
		string token = (symbol ?? string.Empty).Split('.')[0];
		if (token.Length != 6)
		{
			return false;
		}
		foreach (char c in token)
		{
			if (!char.IsLetter(c))
			{
				return false;
			}
		}
		return true;
	}

	// The TradeLocker or DXtrade connector of the session is loaded (both expose the same instrument data).
	private static bool BrokerConnectorLoaded(FXSession fxsession_0)
	{
		return fxsession_0.QuotesSession is TradeLockerConnector || fxsession_0.QuotesSession is DXtradeConnector || fxsession_0.QuotesSession is XtbConnector;
	}

	// Units per 1.0 lot of the symbol, 0 if unknown.
	private static double BrokerContractSize(FXSession fxsession_0, string symbol)
	{
		if (fxsession_0.QuotesSession is TradeLockerConnector tl)
		{
			return tl.ContractSize(symbol);
		}
		if (fxsession_0.QuotesSession is DXtradeConnector dx)
		{
			return dx.ContractSize(symbol);
		}
		if (fxsession_0.QuotesSession is XtbConnector xt)
		{
			return xt.ContractSize(symbol);
		}
		return 0.0;
	}

	// True when the broker reported the closed trade's P/L (exact: kept instead of estimated).
	private static bool BrokerHasProfit(FXSession fxsession_0, FXOrder order)
	{
		if (fxsession_0.QuotesSession is TradeLockerConnector tl)
		{
			return tl.HasBrokerProfit(order);
		}
		if (fxsession_0.QuotesSession is DXtradeConnector dx)
		{
			return dx.HasBrokerProfit(order);
		}
		if (fxsession_0.QuotesSession is XtbConnector xt)
		{
			return xt.HasBrokerProfit(order);
		}
		return false;
	}

	// TradeLocker / DXtrade: an amount in the instrument's quoting currency in the account currency, using a pair quoted on the
	// session (mid price). Unchanged when the currencies match; also unchanged (approximation) when the quoting
	// currency is unknown or no conversion pair is in the session's symbol list.
	private static double TlToAccountCurrency(FXSession fxsession_0, string symbol, double amount)
	{
		string quote = string.Empty;
		string accountCurrency = string.Empty;
		if (fxsession_0.QuotesSession is TradeLockerConnector tl)
		{
			quote = tl.QuotingCurrency(symbol);
			accountCurrency = tl.AccountCurrency;
		}
		else if (fxsession_0.QuotesSession is DXtradeConnector dx)
		{
			quote = dx.QuotingCurrency(symbol);
			accountCurrency = dx.AccountCurrency;
		}
		quote = quote ?? string.Empty;
		string account = (accountCurrency ?? string.Empty).Trim().ToUpperInvariant();
		if (quote.Length == 0 || account.Length == 0 || quote == account)
		{
			return amount;
		}
		FXSymbolList list = (fxsession_0.QuotesSession as GInterface0).SymbolsList;
		GClass47 direct = list.GetSymbolByName(quote + account, partialMatch: true);
		if (direct != null)
		{
			double rate = (direct.double_4 > 0.0 && direct.double_5 > 0.0) ? ((direct.double_4 + direct.double_5) / 2.0) : Math.Max(direct.double_4, direct.double_5);
			if (rate > 0.0)
			{
				return amount * rate;
			}
		}
		GClass47 inverse = list.GetSymbolByName(account + quote, partialMatch: true);
		if (inverse != null)
		{
			double rate = (inverse.double_4 > 0.0 && inverse.double_5 > 0.0) ? ((inverse.double_4 + inverse.double_5) / 2.0) : Math.Max(inverse.double_4, inverse.double_5);
			if (rate > 0.0)
			{
				return amount / rate;
			}
		}
		return amount;
	}

	public static bool smethod_7(this string string_0)
	{
		return string_0.Any(Class173.class173_0.method_0);
	}

	public static bool smethod_8(GClass28 gclass28_0, FXOrder fxorder_0, List<FXOrder> list_0)
	{
		if (fxorder_0.IsVirtual)
		{
			return false;
		}
		if (fxorder_0.StopPrice > 0.0)
		{
			return false;
		}
		bool flag = true;
		if ((DateTime.Now - gclass28_0.method_1()).TotalSeconds < 10.0)
		{
			return false;
		}
		if ((DateTime.Now - fxorder_0.CreationDate).TotalSeconds < 20.0)
		{
			return false;
		}
		if ((DateTime.Now - fxorder_0.TimeSent).TotalSeconds < 20.0)
		{
			return false;
		}
		TradingAPI.MT4Server.Order[] array = null;
		if (gclass28_0.mt4ConnectionType_0 == MT4ConnectionType.Direct)
		{
			QuoteClient quoteClient_ = gclass28_0.quoteClient_0;
			if (quoteClient_ == null || !quoteClient_.Connected)
			{
				return false;
			}
			array = quoteClient_.GetOpenedOrders();
		}
		if (gclass28_0.mt4ConnectionType_0 == MT4ConnectionType.Terminal)
		{
			if (gclass28_0.gclass50_0 == null)
			{
				return false;
			}
			if (gclass28_0.gclass50_0.gclass39_0 == null || !gclass28_0.gclass50_0.gclass39_0.bool_0)
			{
				return false;
			}
			array = gclass28_0.gclass50_0.gclass39_0.method_0();
		}
		try
		{
			TradingAPI.MT4Server.Order[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i].Ticket.ToString() == fxorder_0.ExchangeOrderId)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list_0?.Remove(fxorder_0);
			}
		}
		catch
		{
			return false;
		}
		return flag;
	}

	public static bool smethod_9(GClass31 gclass31_0, FXOrder fxorder_0, List<FXOrder> list_0)
	{
		Class174 @class = new Class174();
		@class.fxorder_0 = fxorder_0;
		if (gclass31_0.mt5ConnectionType_0 != MT5ConnectionType.Direct)
		{
			return false;
		}
		if (gclass31_0.mt5API_0 == null)
		{
			return false;
		}
		if (!gclass31_0.mt5API_0.Connected)
		{
			return false;
		}
		if (@class.fxorder_0.IsVirtual)
		{
			return false;
		}
		if (@class.fxorder_0.StopPrice > 0.0)
		{
			return false;
		}
		if ((DateTime.Now - gclass31_0.method_1()).TotalSeconds < 10.0)
		{
			return false;
		}
		if ((DateTime.Now - @class.fxorder_0.CreationDate).TotalSeconds < 20.0)
		{
			return false;
		}
		if ((DateTime.Now - @class.fxorder_0.TimeSent).TotalSeconds < 20.0)
		{
			return false;
		}
		try
		{
			if (gclass31_0.mt5API_0.GetOpenedOrders().FirstOrDefault(@class.method_0) == null)
			{
				list_0?.Remove(@class.fxorder_0);
				return true;
			}
		}
		catch
		{
			return false;
		}
		return false;
	}

	// The selected session is a price feed only (it cannot trade): BJF feed, Binance FIX market data.
	public static bool smethod_10(this ComboBox comboBox_0)
	{
		SessionType type = (comboBox_0.SelectedItem as FXSession).quoteConnectionType;
		if (type == SessionType.BJF_FEED || type == SessionType.BINANCE_FIX)
		{
			return true;
		}
		return false;
	}

	public static void smethod_11(this BindingSource bindingSource_0)
	{
		List<object> list = new List<object>();
		for (int i = 0; i < bindingSource_0.Count; i++)
		{
			if ((bindingSource_0[i] as FXSession).quoteConnectionType == SessionType.BJF_FEED)
			{
				list.Add(bindingSource_0[i]);
			}
		}
		foreach (object item in list)
		{
			bindingSource_0.Remove(item);
		}
	}
}
