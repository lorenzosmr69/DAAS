using System;
using FXCommonObjects;

public sealed class GClass76
{
	public string string_0;

	public string string_1;

	public string string_2;

	public string string_3;

	public ordSide ordSide_0;

	public ordType ordType_0;

	public ordTimeInForce ordTimeInForce_0;

	public double double_0;

	public double double_1;

	public double double_2;

	public double double_3;

	public double double_4;

	public double double_5;

	public double double_6;

	public double double_7;

	public double double_8;

	public ordStatus ordStatus_0;

	public ExecType execType_0;

	public string string_4;

	public string string_5;

	public DateTime dateTime_0;

	public DateTime dateTime_1;

	public int int_0;

	public int int_1;

	public string string_6 = string.Empty;

	public double double_9;

	public double double_10;

	public double double_11;

	public double double_12;

	public GClass76(FXOrder fxorder_0)
	{
		string_0 = fxorder_0.Symbol;
		string_1 = fxorder_0.ClientOrderId;
		string_2 = fxorder_0.ExchangeOrderId;
		ordSide_0 = fxorder_0.Side;
		ordType_0 = fxorder_0.Type;
		ordTimeInForce_0 = fxorder_0.TimeInForce;
		double_0 = fxorder_0.Volume;
		double_4 = fxorder_0.RequestedPrice;
		double_7 = fxorder_0.StopPrice;
		double_8 = fxorder_0.LimitPrice;
		string_5 = fxorder_0.Account;
		int_1 = fxorder_0.TTL;
		string_6 = fxorder_0.PositionId;
		double_9 = fxorder_0.Slippage;
		string_4 = fxorder_0.Comment;
	}

	public GClass76()
	{
		string_0 = string.Empty;
		string_1 = string.Empty;
		string_2 = string.Empty;
		string_3 = string.Empty;
		ordType_0 = ordType.MARKET;
		ordTimeInForce_0 = ordTimeInForce.DAY;
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		double_3 = 0.0;
		double_4 = 0.0;
		double_5 = 0.0;
		double_6 = 0.0;
		double_7 = 0.0;
		double_8 = 0.0;
		ordStatus_0 = ordStatus.PENDING;
		string_4 = string.Empty;
		string_5 = string.Empty;
		dateTime_0 = DateTime.Now;
		dateTime_1 = DateTime.Now;
		int_0 = 0;
		double_9 = 0.0;
	}

	public FXOrder method_0()
	{
		FXOrder fXOrder = new FXOrder();
		fXOrder.Symbol = string_0;
		fXOrder.ClientOrderId = string_1;
		if (string_3 != string.Empty && ordStatus_0 != ordStatus.FILLED)
		{
			fXOrder.ClientOrderId = string_3;
		}
		fXOrder.ExchangeOrderId = string_2;
		fXOrder.Side = ordSide_0;
		fXOrder.Type = ordType_0;
		fXOrder.TimeInForce = ordTimeInForce_0;
		fXOrder.Status = ordStatus_0;
		fXOrder.Comment = string_4;
		fXOrder.TTL = int_1;
		fXOrder.PositionId = string_6;
		fXOrder.Volume = double_0;
		fXOrder.FillPrice = double_6;
		if (ordStatus_0 == ordStatus.FILLED)
		{
			fXOrder.Volume = ((double_0 > 0.0) ? double_0 : double_3);
			fXOrder.FillPrice = double_6;
		}
		if (ordStatus_0 == ordStatus.PARTIALY_FILLED)
		{
			fXOrder.Volume = double_1;
			fXOrder.FillPrice = double_5;
		}
		fXOrder.FilledQty = double_3;
		fXOrder.StopPrice = double_7;
		fXOrder.LimitPrice = double_8;
		fXOrder.Account = string_5;
		fXOrder.CreationDate = dateTime_0;
		fXOrder.Comission = double_10;
		fXOrder.Profit = double_11;
		return fXOrder;
	}
}
