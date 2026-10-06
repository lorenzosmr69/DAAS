using System;
using System.Linq;
using System.Text;
using FXCommonObjects;
using com.omnesys.rapi;

internal sealed class Class183 : RCallbacks
{
	public GClass67 gclass67_0;

	private AccountInfo accountInfo_0;

	private string string_0;

	private string string_1;

	private bool bool_0;

	private bool bool_1;

	private bool bool_2;

	private bool bool_3;

	private bool bool_4;

	public Class183(GClass67 gclass67_1)
	{
		accountInfo_0 = null;
		bool_0 = false;
		bool_1 = false;
		bool_2 = false;
		bool_3 = false;
		bool_4 = false;
		string_0 = string.Empty;
		string_1 = string.Empty;
		gclass67_0 = gclass67_1;
	}

	public AccountInfo method_0()
	{
		return accountInfo_0;
	}

	public bool method_1()
	{
		return bool_0;
	}

	public bool method_2()
	{
		return bool_1;
	}

	public bool method_3()
	{
		return bool_2;
	}

	public bool method_4()
	{
		return bool_3;
	}

	public void method_5(bool bool_5)
	{
		bool_3 = bool_5;
	}

	public bool method_6()
	{
		return bool_4;
	}

	public string method_7()
	{
		return string_0;
	}

	public void method_8(string string_2)
	{
		string_0 = string_2;
	}

	public string method_9()
	{
		return string_1;
	}

	public void method_10(string string_2)
	{
		string_1 = string_2;
	}

	public override void Alert(AlertInfo oInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		oInfo.Dump(stringBuilder);
		Console.Out.Write(stringBuilder);
		if (oInfo.AlertType == AlertType.LoginComplete && oInfo.ConnectionId == ConnectionId.MarketData)
		{
			bool_2 = true;
		}
		if (oInfo.AlertType == AlertType.LoginComplete && oInfo.ConnectionId == ConnectionId.TradingSystem)
		{
			bool_3 = true;
		}
		if (bool_2 && bool_3)
		{
			gclass67_0.timer_0.Enabled = false;
		}
		if ((oInfo.AlertType == AlertType.ConnectionClosed || oInfo.AlertType == AlertType.ConnectionBroken || oInfo.AlertType == AlertType.LoginFailed || oInfo.AlertType == AlertType.ServiceError || oInfo.AlertType == AlertType.ForcedLogout || oInfo.AlertType == AlertType.ShutdownSignal) && oInfo.ConnectionId == ConnectionId.MarketData)
		{
			if (gclass67_0.Status != ConnectionStatus.BROKEN)
			{
				gclass67_0.WriteToLog(Class439.smethod_0(-435259190));
			}
			bool_2 = false;
			gclass67_0.Status = ConnectionStatus.BROKEN;
			if (!gclass67_0.timer_0.Enabled)
			{
				gclass67_0.timer_0.Enabled = true;
			}
		}
		if ((oInfo.AlertType == AlertType.ConnectionClosed || oInfo.AlertType == AlertType.ConnectionBroken || oInfo.AlertType == AlertType.LoginFailed || oInfo.AlertType == AlertType.ServiceError || oInfo.AlertType == AlertType.ForcedLogout || oInfo.AlertType == AlertType.ShutdownSignal) && oInfo.ConnectionId == ConnectionId.TradingSystem)
		{
			if (gclass67_0.Status != ConnectionStatus.BROKEN)
			{
				gclass67_0.WriteToLog(Class439.smethod_0(-435259224));
			}
			bool_3 = false;
			gclass67_0.Status = ConnectionStatus.BROKEN;
			if (!gclass67_0.timer_0.Enabled)
			{
				gclass67_0.timer_0.Enabled = true;
			}
		}
	}

	public override void AskQuote(AskInfo oInfo)
	{
	}

	public override void BestAskQuote(AskInfo oInfo)
	{
		GClass47 symbolByName = gclass67_0.GetSymbolByName(oInfo.Symbol + Class439.smethod_0(-435407579) + oInfo.Exchange);
		if (symbolByName != null)
		{
			if (!double.IsNaN(oInfo.Price))
			{
				symbolByName.double_5 = (float)oInfo.Price;
			}
			else
			{
				symbolByName.double_5 = 0.0;
			}
			symbolByName.dateTime_1 = DateTime.Now;
			gclass67_0.method_17(symbolByName);
			gclass67_0.method_16(symbolByName.Name, 0.0, symbolByName.double_5, oInfo.Ssboe, oInfo.Usecs);
		}
	}

	public override void BestBidAskQuote(BidInfo oBid, AskInfo oAsk)
	{
		GClass47 symbolByName = gclass67_0.GetSymbolByName(oAsk.Symbol + Class439.smethod_0(-435407579) + oAsk.Exchange);
		if (symbolByName != null)
		{
			int int_ = 0;
			int int_2 = 0;
			if (!double.IsNaN(oAsk.Price))
			{
				symbolByName.double_5 = (float)oAsk.Price;
				int_ = oAsk.Ssboe;
				int_2 = oAsk.Usecs;
			}
			else
			{
				symbolByName.double_5 = 0.0;
			}
			if (!double.IsNaN(oBid.Price))
			{
				symbolByName.double_4 = (float)oBid.Price;
				int_ = oBid.Ssboe;
				int_2 = oBid.Usecs;
			}
			else
			{
				symbolByName.double_4 = 0.0;
			}
			symbolByName.dateTime_1 = DateTime.Now;
			symbolByName.dateTime_0 = DateTime.Now;
			gclass67_0.method_17(symbolByName);
			gclass67_0.method_16(symbolByName.Name, symbolByName.double_4, symbolByName.double_5, int_, int_2);
		}
	}

	public override void BestBidQuote(BidInfo oInfo)
	{
		GClass47 symbolByName = gclass67_0.GetSymbolByName(oInfo.Symbol + Class439.smethod_0(-435407579) + oInfo.Exchange);
		if (symbolByName != null)
		{
			if (!double.IsNaN(oInfo.Price))
			{
				symbolByName.double_4 = (float)oInfo.Price;
			}
			else
			{
				symbolByName.double_4 = 0.0;
			}
			symbolByName.dateTime_0 = DateTime.Now;
			gclass67_0.method_17(symbolByName);
			gclass67_0.method_16(symbolByName.Name, symbolByName.double_4, 0.0, oInfo.Ssboe, oInfo.Usecs);
		}
	}

	public override void BidQuote(BidInfo oInfo)
	{
	}

	public override void BinaryContractList(BinaryContractListInfo oInfo)
	{
	}

	public override void ClosePrice(ClosePriceInfo oInfo)
	{
	}

	public override void ClosingIndicator(ClosingIndicatorInfo oInfo)
	{
	}

	public override void EndQuote(EndQuoteInfo oInfo)
	{
	}

	public override void EquityOptionStrategyList(EquityOptionStrategyListInfo oInfo)
	{
	}

	public override void ExchangeList(ExchangeListInfo oInfo)
	{
	}

	public override void HighPrice(HighPriceInfo oInfo)
	{
	}

	public override void InstrumentByUnderlying(InstrumentByUnderlyingInfo oInfo)
	{
	}

	public override void InstrumentSearch(InstrumentSearchInfo oInfo)
	{
	}

	public override void LimitOrderBook(OrderBookInfo oInfo)
	{
	}

	public override void LowPrice(LowPriceInfo oInfo)
	{
	}

	public override void MarketMode(MarketModeInfo oInfo)
	{
	}

	public override void OpenInterest(OpenInterestInfo oInfo)
	{
	}

	public override void OpenPrice(OpenPriceInfo oInfo)
	{
	}

	public override void OptionList(OptionListInfo oInfo)
	{
	}

	public override void OpeningIndicator(OpeningIndicatorInfo oInfo)
	{
	}

	public override void PriceIncrUpdate(PriceIncrInfo oInfo)
	{
	}

	public override void RefData(RefDataInfo oInfo)
	{
	}

	public override void SettlementPrice(SettlementPriceInfo oInfo)
	{
	}

	public override void Strategy(StrategyInfo oInfo)
	{
	}

	public override void StrategyList(StrategyListInfo oInfo)
	{
	}

	public override void TradeCondition(TradeInfo oInfo)
	{
	}

	public override void TradePrint(TradeInfo oInfo)
	{
	}

	public override void TradeVolume(TradeVolumeInfo oInfo)
	{
	}

	public override void Bar(BarInfo oInfo)
	{
	}

	public override void BarReplay(BarReplayInfo oInfo)
	{
	}

	public override void TradeReplay(TradeReplayInfo oInfo)
	{
	}

	public override void AccountList(AccountListInfo oInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		oInfo.Dump(stringBuilder);
		stringBuilder.AppendFormat(Class439.smethod_0(-435393553));
		Console.Out.Write(stringBuilder);
		bool_0 = true;
		if (oInfo.Accounts.Count <= 0)
		{
			return;
		}
		if (gclass67_0.string_4 != string.Empty)
		{
			AccountInfo accountInfo = oInfo.Accounts.FirstOrDefault(method_11);
			if (accountInfo != null)
			{
				accountInfo_0 = new AccountInfo(accountInfo.FcmId, accountInfo.IbId, accountInfo.AccountId);
			}
			else
			{
				bool_0 = false;
			}
		}
		else
		{
			accountInfo_0 = new AccountInfo(oInfo.Accounts[0].FcmId, oInfo.Accounts[0].IbId, oInfo.Accounts[0].AccountId);
		}
	}

	public override void PasswordChange(PasswordChangeInfo oInfo)
	{
	}

	public override void ProductRmsList(ProductRmsListInfo oInfo)
	{
	}

	public override void ExecutionReplay(ExecutionReplayInfo oInfo)
	{
	}

	public override void LineUpdate(LineInfo oInfo)
	{
	}

	public override void OpenOrderReplay(OrderReplayInfo oInfo)
	{
	}

	public override void OrderReplay(OrderReplayInfo oInfo)
	{
	}

	public override void SingleOrderReplay(SingleOrderReplayInfo oInfo)
	{
	}

	public override void TradeRoute(TradeRouteInfo oInfo)
	{
	}

	public override void TradeRouteList(TradeRouteListInfo oInfo)
	{
		for (int i = 0; i < oInfo.TradeRoutes.Count; i++)
		{
			if (oInfo.TradeRoutes[i].FcmId == accountInfo_0.FcmId && oInfo.TradeRoutes[i].IbId == accountInfo_0.IbId && oInfo.TradeRoutes[i].Status == Constants.TRADE_ROUTE_STATUS_UP && !gclass67_0.dictionary_0.ContainsKey(oInfo.TradeRoutes[i].Exchange))
			{
				gclass67_0.dictionary_0.Add(oInfo.TradeRoutes[i].Exchange, oInfo.TradeRoutes[i].TradeRoute);
			}
		}
		bool_1 = true;
	}

	public override void PnlReplay(PnlReplayInfo oInfo)
	{
	}

	public override void PnlUpdate(PnlInfo oInfo)
	{
	}

	public override void SodUpdate(SodReport oReport)
	{
	}

	public override void BustReport(OrderBustReport oReport)
	{
	}

	public override void CancelReport(OrderCancelReport oReport)
	{
		FXOrder fXOrder = new FXOrder();
		fXOrder.Side = ((!(oReport.BuySellType == Class439.smethod_0(-435374718))) ? ordSide.SELL : ordSide.BUY);
		fXOrder.Symbol = oReport.Symbol + Class439.smethod_0(-435407579) + oReport.Exchange;
		fXOrder.ClientOrderId = oReport.Tag;
		fXOrder.CreationDate = DateTime.Now;
		fXOrder.Status = ordStatus.CANCELED;
		fXOrder.Comment = ((oReport.Text != null) ? oReport.Text : string.Empty);
		fXOrder.Volume = oReport.CancelledSize;
		gclass67_0.WriteToLog(Class439.smethod_0(-435259249) + fXOrder.ClientOrderId + Class439.smethod_0(-435259245) + fXOrder.Comment);
		gclass67_0.method_18(fXOrder);
	}

	public override void FailureReport(OrderFailureReport oReport)
	{
		FXOrder fXOrder = new FXOrder();
		fXOrder.Side = ((!(oReport.BuySellType == Class439.smethod_0(-435374718))) ? ordSide.SELL : ordSide.BUY);
		fXOrder.Symbol = oReport.Symbol + Class439.smethod_0(-435407579) + oReport.Exchange;
		fXOrder.ClientOrderId = oReport.Tag;
		fXOrder.CreationDate = DateTime.Now;
		fXOrder.Status = ordStatus.REJECTED;
		fXOrder.Comment = ((oReport.Text != null) ? oReport.Text : string.Empty);
		fXOrder.Volume = oReport.CancelledSize;
		gclass67_0.WriteToLog(Class439.smethod_0(-435259249) + fXOrder.ClientOrderId + Class439.smethod_0(-435259265) + fXOrder.Comment);
		gclass67_0.method_18(fXOrder);
	}

	public override void FillReport(OrderFillReport oReport)
	{
		FXOrder fXOrder = new FXOrder();
		fXOrder.ExchangeOrderId = oReport.ExchOrdId;
		fXOrder.Side = ((!(oReport.BuySellType == Class439.smethod_0(-435374718))) ? ordSide.SELL : ordSide.BUY);
		fXOrder.Symbol = oReport.Symbol + Class439.smethod_0(-435407579) + oReport.Exchange;
		fXOrder.ClientOrderId = oReport.Tag;
		fXOrder.CreationDate = DateTime.Now;
		if (((OrderReport)oReport).TotalUnfilled == 0L)
		{
			fXOrder.Status = ordStatus.FILLED;
		}
		else
		{
			fXOrder.Status = ordStatus.PARTIALY_FILLED;
		}
		fXOrder.Comment = ((oReport.Text != null) ? oReport.Text : string.Empty);
		if (((OrderReport)oReport).TotalUnfilled != 0L)
		{
			fXOrder.Volume = ((OrderReport)oReport).FillSize;
		}
		else
		{
			fXOrder.Volume = ((OrderReport)oReport).TotalFilled;
		}
		if (((OrderReport)oReport).TotalUnfilled == 0L)
		{
			fXOrder.FillPrice = oReport.AvgFillPrice;
		}
		else
		{
			fXOrder.FillPrice = oReport.FillPrice;
		}
		gclass67_0.WriteToLog(string.Format(Class439.smethod_0(-435259301), fXOrder.ClientOrderId, fXOrder.ExchangeOrderId, fXOrder.Status.ToString().ToLower(), fXOrder.Volume) + fXOrder.FillPrice.ToString(Class439.smethod_0(-435410750)));
		gclass67_0.method_18(fXOrder);
	}

	public override void ModifyReport(OrderModifyReport oReport)
	{
	}

	public override void NotCancelledReport(OrderNotCancelledReport oReport)
	{
	}

	public override void NotModifiedReport(OrderNotModifiedReport oReport)
	{
	}

	public override void OtherReport(OrderReport oReport)
	{
	}

	public override void RejectReport(OrderRejectReport oReport)
	{
		FXOrder fXOrder = new FXOrder();
		fXOrder.Side = ((!(oReport.BuySellType == Class439.smethod_0(-435374718))) ? ordSide.SELL : ordSide.BUY);
		fXOrder.Symbol = oReport.Symbol + Class439.smethod_0(-435407579) + oReport.Exchange;
		fXOrder.ClientOrderId = oReport.Tag;
		fXOrder.CreationDate = DateTime.Now;
		fXOrder.Status = ordStatus.REJECTED;
		fXOrder.Comment = oReport.Text;
		fXOrder.Volume = oReport.RejectedSize;
		gclass67_0.WriteToLog(Class439.smethod_0(-435259249) + fXOrder.ClientOrderId + Class439.smethod_0(-435259265) + fXOrder.Comment);
		gclass67_0.method_18(fXOrder);
	}

	public override void StatusReport(OrderStatusReport oReport)
	{
	}

	public override void TradeCorrectReport(OrderTradeCorrectReport oReport)
	{
	}

	public override void TriggerPulledReport(OrderTriggerPulledReport oReport)
	{
	}

	public override void TriggerReport(OrderTriggerReport oReport)
	{
	}

	private bool method_11(AccountInfo accountInfo_1)
	{
		return accountInfo_1.AccountId == gclass67_0.string_4;
	}
}
