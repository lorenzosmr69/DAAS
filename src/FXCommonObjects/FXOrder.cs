using System;
using System.Runtime.CompilerServices;
using Microsoft.Win32;

namespace FXCommonObjects;

public class FXOrder
{
	private string string_0 = string.Empty;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private double double_0;

	private double double_1;

	private double double_2;

	private double double_3;

	private double double_4;

	private double double_5;

	private ordSide ordSide_0;

	private ordType ordType_0;

	private ordTimeInForce ordTimeInForce_0;

	private string string_3 = string.Empty;

	private int int_0;

	private DateTime dateTime_0 = DateTime.Now;

	private ordStatus ordStatus_0;

	private string string_4 = string.Empty;

	private int int_1;

	private string string_5 = string.Empty;

	private int int_2;

	private bool bool_0;

	private bool bool_1;

	private double double_6;

	private double double_7;

	private int int_3;

	private double double_8;

	private bool bool_2;

	private bool bool_3;

	private string string_6 = string.Empty;

	private double double_9;

	private string string_7 = string.Empty;

	private string string_8 = string.Empty;

	private double double_10;

	private int int_4;

	private DateTime dateTime_1 = DateTime.Now;

	private double double_11;

	private string string_9 = string.Empty;

	private string string_10 = string.Empty;

	private bool bool_4;

	public int errorCounter;

	public bool blocked;

	public int MaxProfit;

	public object lockObj = new object();

	public double HiddenStopLoss;

	public double HiddenTakeProfit;

	public double RealStopLoss;

	public double RealTakeProfit;

	public DateTime TimeSent = DateTime.Now;

	private int int_5;

	private int int_6;

	private int int_7;

	private int int_8;

	private int int_9;

	private DateTime dateTime_2 = DateTime.MinValue;

	private DateTime dateTime_3 = DateTime.MinValue;

	public double WaitProfit;

	// Partial-close state (One Leg partial closes). PartialsDone and InitialVolume are saved with the
	// open order; the others are runtime only.
	public int PartialsDone;

	public double InitialVolume;

	public DateTime LastPartialTime = DateTime.MinValue;

	public DateTime LastPartialAttempt = DateTime.MinValue;

	// Volume of the partial close in flight (0 = none, or the pending close is a full close).
	public double PartialRequestedVolume;

	// A partial-close request (partial or finishing full close) is waiting for the broker.
	public bool PartialPending;

	// Refused partial-close requests for this order; at the cap the order gets no more partials.
	public int PartialRejects;

	// No more partial closes for this order (below the minimum lot, or refused too often).
	public bool PartialStopped;

	// History record of a partial close (the order itself is still open).
	public bool IsPartialClose;

	// Last reason logged for not doing a partial close (logged once per reason and order).
	public string PartialSkipReason = string.Empty;

	internal int int_10;

	internal int int_11;

	private DateTime dateTime_4 = DateTime.MinValue;

	public string ClientOrderId
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public string ExchangeOrderId
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = value;
		}
	}

	public double Volume
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public double RequestedPrice
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	public double FillPrice
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = value;
		}
	}

	public double LimitPrice
	{
		[CompilerGenerated]
		get
		{
			return double_3;
		}
		[CompilerGenerated]
		set
		{
			double_3 = value;
		}
	}

	public double StopPrice
	{
		[CompilerGenerated]
		get
		{
			return double_4;
		}
		[CompilerGenerated]
		set
		{
			double_4 = value;
		}
	}

	public double Slippage
	{
		[CompilerGenerated]
		get
		{
			return double_5;
		}
		[CompilerGenerated]
		set
		{
			double_5 = value;
		}
	}

	public ordSide Side
	{
		[CompilerGenerated]
		get
		{
			return ordSide_0;
		}
		[CompilerGenerated]
		set
		{
			ordSide_0 = value;
		}
	}

	public ordType Type
	{
		[CompilerGenerated]
		get
		{
			return ordType_0;
		}
		[CompilerGenerated]
		set
		{
			ordType_0 = value;
		}
	}

	public ordTimeInForce TimeInForce
	{
		[CompilerGenerated]
		get
		{
			return ordTimeInForce_0;
		}
		[CompilerGenerated]
		set
		{
			ordTimeInForce_0 = value;
		}
	}

	public string Comment
	{
		[CompilerGenerated]
		get
		{
			return string_3;
		}
		[CompilerGenerated]
		set
		{
			string_3 = value;
		}
	}

	public int Magic
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public DateTime CreationDate
	{
		[CompilerGenerated]
		get
		{
			return dateTime_0;
		}
		[CompilerGenerated]
		set
		{
			dateTime_0 = value;
		}
	}

	public ordStatus Status
	{
		[CompilerGenerated]
		get
		{
			return ordStatus_0;
		}
		[CompilerGenerated]
		set
		{
			ordStatus_0 = value;
		}
	}

	public string Account
	{
		[CompilerGenerated]
		get
		{
			return string_4;
		}
		[CompilerGenerated]
		set
		{
			string_4 = value;
		}
	}

	public int TTL
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	public string PositionId
	{
		[CompilerGenerated]
		get
		{
			return string_5;
		}
		[CompilerGenerated]
		set
		{
			string_5 = value;
		}
	}

	public int Margin
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			int_2 = value;
		}
	}

	public bool IsVirtual
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public bool Manual
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	public double Comission
	{
		[CompilerGenerated]
		get
		{
			return double_6;
		}
		[CompilerGenerated]
		set
		{
			double_6 = value;
		}
	}

	public double FilledQty
	{
		[CompilerGenerated]
		get
		{
			return double_7;
		}
		[CompilerGenerated]
		set
		{
			double_7 = value;
		}
	}

	public int NumberOfFills
	{
		[CompilerGenerated]
		get
		{
			return int_3;
		}
		[CompilerGenerated]
		set
		{
			int_3 = value;
		}
	}

	public double AccPrice
	{
		[CompilerGenerated]
		get
		{
			return double_8;
		}
		[CompilerGenerated]
		set
		{
			double_8 = value;
		}
	}

	public bool PostOnly
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	public bool CancelationRequested
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	public string ParentExchange
	{
		[CompilerGenerated]
		get
		{
			return string_6;
		}
		[CompilerGenerated]
		set
		{
			string_6 = value;
		}
	}

	public double RealVolume
	{
		[CompilerGenerated]
		get
		{
			return double_9;
		}
		[CompilerGenerated]
		set
		{
			double_9 = value;
		}
	}

	public string APIclientId
	{
		[CompilerGenerated]
		get
		{
			return string_7;
		}
		[CompilerGenerated]
		set
		{
			string_7 = value;
		}
	}

	public string StrategyId
	{
		[CompilerGenerated]
		get
		{
			return string_8;
		}
		[CompilerGenerated]
		set
		{
			string_8 = value;
		}
	}

	public double Profit
	{
		[CompilerGenerated]
		get
		{
			return double_10;
		}
		[CompilerGenerated]
		set
		{
			double_10 = value;
		}
	}

	public int ProfitInPoints
	{
		[CompilerGenerated]
		get
		{
			return int_4;
		}
		[CompilerGenerated]
		set
		{
			int_4 = value;
		}
	}

	public DateTime CloseDate
	{
		[CompilerGenerated]
		get
		{
			return dateTime_1;
		}
		[CompilerGenerated]
		set
		{
			dateTime_1 = value;
		}
	}

	public double ClosePrice
	{
		[CompilerGenerated]
		get
		{
			return double_11;
		}
		[CompilerGenerated]
		set
		{
			double_11 = value;
		}
	}

	public string CloseOrderId
	{
		[CompilerGenerated]
		get
		{
			return string_9;
		}
		[CompilerGenerated]
		set
		{
			string_9 = value;
		}
	}

	public string LockOrderId
	{
		[CompilerGenerated]
		get
		{
			return string_10;
		}
		[CompilerGenerated]
		set
		{
			string_10 = value;
		}
	}

	public bool Closing
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	public int ExecutionTimeClose
	{
		[CompilerGenerated]
		get
		{
			return int_5;
		}
		[CompilerGenerated]
		set
		{
			int_5 = value;
		}
	}

	public int ExecutionTimeOpen
	{
		[CompilerGenerated]
		get
		{
			return int_6;
		}
		[CompilerGenerated]
		set
		{
			int_6 = value;
		}
	}

	public int SlippageClose
	{
		[CompilerGenerated]
		get
		{
			return int_7;
		}
		[CompilerGenerated]
		set
		{
			int_7 = value;
		}
	}

	public int SlippageOpen
	{
		[CompilerGenerated]
		get
		{
			return int_8;
		}
		[CompilerGenerated]
		set
		{
			int_8 = value;
		}
	}

	public int level
	{
		[CompilerGenerated]
		get
		{
			return int_9;
		}
		[CompilerGenerated]
		set
		{
			int_9 = value;
		}
	}

	public DateTime StartTrailingDate
	{
		[CompilerGenerated]
		get
		{
			return dateTime_2;
		}
		[CompilerGenerated]
		set
		{
			dateTime_2 = value;
		}
	}

	public DateTime LastNegativeProfitDate
	{
		[CompilerGenerated]
		get
		{
			return dateTime_3;
		}
		[CompilerGenerated]
		set
		{
			dateTime_3 = value;
		}
	}

	public DateTime ProfitWaitDate
	{
		[CompilerGenerated]
		get
		{
			return dateTime_4;
		}
		[CompilerGenerated]
		set
		{
			dateTime_4 = value;
		}
	}

	public FXOrder()
	{
		CreationDate = DateTime.Now.AddHours(-20.0);
		Status = ordStatus.PENDING;
		Margin = 0;
		IsVirtual = false;
		Manual = false;
		Comission = 0.0;
		ParentExchange = string.Empty;
		CancelationRequested = false;
		TTL = 0;
		PositionId = string.Empty;
		APIclientId = string.Empty;
		StrategyId = string.Empty;
	}

	public FXOrder(FXOrder Order)
	{
		ClientOrderId = Order.ClientOrderId;
		ExchangeOrderId = Order.ExchangeOrderId;
		Symbol = Order.Symbol;
		Volume = Order.Volume;
		RequestedPrice = Order.RequestedPrice;
		FillPrice = Order.FillPrice;
		LimitPrice = Order.LimitPrice;
		StopPrice = Order.StopPrice;
		Slippage = Order.Slippage;
		Side = Order.Side;
		Type = Order.Type;
		TimeInForce = Order.TimeInForce;
		Comment = Order.Comment;
		CreationDate = Order.CreationDate;
		Status = Order.Status;
		Account = Order.Account;
		ParentExchange = Order.ParentExchange;
		PostOnly = Order.PostOnly;
		CancelationRequested = false;
		TTL = Order.TTL;
		PositionId = Order.PositionId;
		RealVolume = Order.RealVolume;
		Margin = Order.Margin;
		APIclientId = Order.APIclientId;
		StrategyId = Order.StrategyId;
		Profit = Order.Profit;
		CloseDate = Order.CloseDate;
		ClosePrice = Order.ClosePrice;
		Comission = Order.Comission;
	}

	public double CalcProfit()
	{
		if (Side == ordSide.BUY)
		{
			return ClosePrice - FillPrice;
		}
		return FillPrice - ClosePrice;
	}

	public double CalcPipsProfit(double CurrPrice, int Digits)
	{
		double num = 0.0;
		if (Side == ordSide.BUY)
		{
			return (CurrPrice - FillPrice) / Math.Pow(10.0, -Digits);
		}
		return (FillPrice - CurrPrice) / Math.Pow(10.0, -Digits);
	}

	public void WriteToRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(AppKey);
		registryKey.SetValue(Class439.smethod_0(-435285999), ClientOrderId);
		registryKey.SetValue(Class439.smethod_0(-435285019), ExchangeOrderId);
		registryKey.SetValue(Class439.smethod_0(-435341934), Symbol);
		registryKey.SetValue(Class439.smethod_0(-435376175), Volume);
		registryKey.SetValue(Class439.smethod_0(-435285041), RequestedPrice.ToString(Class439.smethod_0(-435411075)));
		registryKey.SetValue(Class439.smethod_0(-435285040), FillPrice.ToString(Class439.smethod_0(-435411075)));
		registryKey.SetValue(Class439.smethod_0(-435285088), LimitPrice.ToString(Class439.smethod_0(-435411075)));
		registryKey.SetValue(Class439.smethod_0(-435285071), StopPrice.ToString(Class439.smethod_0(-435411075)));
		registryKey.SetValue(Class439.smethod_0(-435322588), Slippage.ToString(Class439.smethod_0(-435391441)));
		registryKey.SetValue(Class439.smethod_0(-435336395), Side);
		registryKey.SetValue(Class439.smethod_0(-435386416), Type);
		registryKey.SetValue(Class439.smethod_0(-435285119), TimeInForce);
		registryKey.SetValue(Class439.smethod_0(-435341956), Comment);
		registryKey.SetValue(Class439.smethod_0(-435328180), Magic);
		registryKey.SetValue(Class439.smethod_0(-435285097), CreationDate);
		registryKey.SetValue(Class439.smethod_0(-435398239), Status);
		registryKey.SetValue(Class439.smethod_0(-435305931), Account);
		if (PositionId != null)
		{
			registryKey.SetValue(Class439.smethod_0(-435285126), PositionId);
		}
		if (StrategyId != null)
		{
			registryKey.SetValue(Class439.smethod_0(-435285173), StrategyId);
		}
		registryKey.SetValue(Class439.smethod_0(-435285160), IsVirtual);
		registryKey.SetValue(Class439.smethod_0(-435322620), Comission.ToString(Class439.smethod_0(-435391441)));
		registryKey.SetValue(Class439.smethod_0(-435285208), CloseDate);
		registryKey.SetValue(Class439.smethod_0(-435285192), ClosePrice.ToString(Class439.smethod_0(-435411075)));
		registryKey.SetValue(Class439.smethod_0(-435285239), CloseOrderId);
		registryKey.SetValue(Class439.smethod_0(-435342126), Profit.ToString(Class439.smethod_0(-435411075)));
		registryKey.SetValue(Class439.smethod_0(-435285220), HiddenStopLoss.ToString(Class439.smethod_0(-435411075)));
		registryKey.SetValue(Class439.smethod_0(-435285279), HiddenTakeProfit.ToString(Class439.smethod_0(-435411075)));
		registryKey.SetValue(Class439.smethod_0(-435285304), ExecutionTimeClose);
		registryKey.SetValue(Class439.smethod_0(-435285295), ExecutionTimeOpen);
		registryKey.SetValue(Class439.smethod_0(-435285319), SlippageClose);
		registryKey.SetValue(Class439.smethod_0(-435285363), SlippageOpen);
		registryKey.SetValue(Class439.smethod_0(-435285360), LockOrderId);
		registryKey.SetValue(Class439.smethod_0(-435321449), level);
		registryKey.SetValue("PartialsDone", PartialsDone);
		registryKey.SetValue("InitialVolume", InitialVolume.ToString("F8", System.Globalization.CultureInfo.InvariantCulture));
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(AppKey);
		ClientOrderId = registryKey.GetValue(Class439.smethod_0(-435285999), string.Empty).ToString();
		ExchangeOrderId = registryKey.GetValue(Class439.smethod_0(-435285019), string.Empty).ToString();
		Symbol = registryKey.GetValue(Class439.smethod_0(-435341934), string.Empty).ToString();
		Volume = double.Parse(registryKey.GetValue(Class439.smethod_0(-435376175), Class439.smethod_0(-435408758)).ToString());
		RequestedPrice = double.Parse(registryKey.GetValue(Class439.smethod_0(-435285041), Class439.smethod_0(-435408758)).ToString());
		FillPrice = double.Parse(registryKey.GetValue(Class439.smethod_0(-435285040), Class439.smethod_0(-435408758)).ToString());
		LimitPrice = double.Parse(registryKey.GetValue(Class439.smethod_0(-435285088), Class439.smethod_0(-435408758)).ToString());
		StopPrice = double.Parse(registryKey.GetValue(Class439.smethod_0(-435285071), Class439.smethod_0(-435408758)).ToString());
		Slippage = double.Parse(registryKey.GetValue(Class439.smethod_0(-435322588), Class439.smethod_0(-435408758)).ToString());
		Side = (ordSide)Enum.Parse(typeof(ordSide), registryKey.GetValue(Class439.smethod_0(-435336395), Class439.smethod_0(-435416935)).ToString());
		Type = (ordType)Enum.Parse(typeof(ordType), registryKey.GetValue(Class439.smethod_0(-435386416), Class439.smethod_0(-435416990)).ToString());
		TimeInForce = (ordTimeInForce)Enum.Parse(typeof(ordTimeInForce), registryKey.GetValue(Class439.smethod_0(-435285119), ordTimeInForce.FOK).ToString());
		Comment = registryKey.GetValue(Class439.smethod_0(-435341956), string.Empty).ToString();
		Magic = int.Parse(registryKey.GetValue(Class439.smethod_0(-435328180), Class439.smethod_0(-435408758)).ToString());
		CreationDate = DateTime.Parse(registryKey.GetValue(Class439.smethod_0(-435285097), DateTime.Now).ToString());
		Status = (ordStatus)Enum.Parse(typeof(ordStatus), registryKey.GetValue(Class439.smethod_0(-435398239), ordStatus.FILLED).ToString());
		Account = registryKey.GetValue(Class439.smethod_0(-435305931), string.Empty).ToString();
		PositionId = registryKey.GetValue(Class439.smethod_0(-435285126), string.Empty).ToString();
		StrategyId = registryKey.GetValue(Class439.smethod_0(-435285173), string.Empty).ToString();
		IsVirtual = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435285160), false).ToString());
		Comission = double.Parse(registryKey.GetValue(Class439.smethod_0(-435322620), Class439.smethod_0(-435408758)).ToString());
		CloseDate = DateTime.Parse(registryKey.GetValue(Class439.smethod_0(-435285208), DateTime.Now).ToString());
		ClosePrice = double.Parse(registryKey.GetValue(Class439.smethod_0(-435285192), Class439.smethod_0(-435408758)).ToString());
		CloseOrderId = registryKey.GetValue(Class439.smethod_0(-435285239), string.Empty).ToString();
		Profit = double.Parse(registryKey.GetValue(Class439.smethod_0(-435342126), Class439.smethod_0(-435408758)).ToString());
		HiddenStopLoss = double.Parse(registryKey.GetValue(Class439.smethod_0(-435285220), Class439.smethod_0(-435408758)).ToString());
		HiddenTakeProfit = double.Parse(registryKey.GetValue(Class439.smethod_0(-435285279), Class439.smethod_0(-435408758)).ToString());
		ExecutionTimeClose = int.Parse(registryKey.GetValue(Class439.smethod_0(-435285304), Class439.smethod_0(-435408758)).ToString());
		ExecutionTimeOpen = int.Parse(registryKey.GetValue(Class439.smethod_0(-435285295), Class439.smethod_0(-435408758)).ToString());
		SlippageClose = int.Parse(registryKey.GetValue(Class439.smethod_0(-435285319), Class439.smethod_0(-435408758)).ToString());
		SlippageOpen = int.Parse(registryKey.GetValue(Class439.smethod_0(-435285363), Class439.smethod_0(-435408758)).ToString());
		LockOrderId = registryKey.GetValue(Class439.smethod_0(-435285360), string.Empty).ToString();
		level = int.Parse(registryKey.GetValue(Class439.smethod_0(-435321449), Class439.smethod_0(-435408758)).ToString());
		int.TryParse(registryKey.GetValue("PartialsDone", "0").ToString(), out PartialsDone);
		double.TryParse(registryKey.GetValue("InitialVolume", "0").ToString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out InitialVolume);
	}

	public override string ToString()
	{
		string text = Class439.smethod_0(-435285402);
		if (ClientOrderId != string.Empty)
		{
			text = text + Class439.smethod_0(-435285389) + ClientOrderId;
		}
		if (ExchangeOrderId != string.Empty)
		{
			text = text + Class439.smethod_0(-435285427) + ExchangeOrderId;
		}
		text = ((Side != 0) ? (text + Class439.smethod_0(-435285461)) : (text + Class439.smethod_0(-435285409)));
		text = text + Type.ToString() + Class439.smethod_0(-435356964);
		text += Volume.ToString(Class439.smethod_0(-435411092));
		text = text + Class439.smethod_0(-435356964) + Symbol + Class439.smethod_0(-435285468);
		switch (Type)
		{
		case ordType.MARKET:
			text = ((Status == ordStatus.FILLED || Status == ordStatus.PARTIALY_FILLED || !(FilledQty <= 0.0)) ? (text + FillPrice.ToString(Class439.smethod_0(-435411092))) : (text + RequestedPrice.ToString(Class439.smethod_0(-435411092))));
			break;
		case ordType.LIMIT:
			text = ((Status == ordStatus.FILLED || Status == ordStatus.PARTIALY_FILLED || !(FilledQty <= 0.0)) ? (text + LimitPrice.ToString(Class439.smethod_0(-435411092)) + Class439.smethod_0(-435285453) + FillPrice.ToString(Class439.smethod_0(-435411092)) + Class439.smethod_0(-435406992)) : (text + LimitPrice.ToString(Class439.smethod_0(-435411092))));
			break;
		case ordType.STOP:
			text += StopPrice.ToString(Class439.smethod_0(-435411092));
			break;
		}
		return text;
	}

	public string[] ToOpenedGridRow()
	{
		string text = Class439.smethod_0(-435410623);
		if (Side == ordSide.SELL)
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
		array[0] = ParentExchange.ToString();
		array[1] = StrategyId;
		array[2] = ExchangeOrderId.ToString();
		array[3] = CreationDate.ToString(Class439.smethod_0(-435319872));
		array[4] = Type.ToString();
		array[5] = text;
		array[6] = Volume.ToString(Class439.smethod_0(-435391441));
		array[7] = Symbol;
		array[8] = FillPrice.ToString(Class439.smethod_0(-435410750));
		array[9] = StopPrice.ToString(Class439.smethod_0(-435410750));
		array[10] = LimitPrice.ToString(Class439.smethod_0(-435410750));
		array[11] = Profit.ToString(Class439.smethod_0(-435391441));
		return array;
	}

	public string[] ToClosedGridRow()
	{
		string text = Class439.smethod_0(-435410623);
		if (Side == ordSide.SELL)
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
		array[12] = string.Empty;
		array[0] = ParentExchange.ToString();
		array[1] = StrategyId;
		array[2] = ExchangeOrderId.ToString();
		array[3] = CreationDate.ToString(Class439.smethod_0(-435319872));
		array[4] = Type.ToString();
		array[5] = text;
		array[6] = Volume.ToString(Class439.smethod_0(-435391441));
		array[7] = Symbol;
		array[8] = FillPrice.ToString(Class439.smethod_0(-435410750));
		array[9] = CloseOrderId;
		array[10] = CloseDate.ToString(Class439.smethod_0(-435319872));
		array[11] = ClosePrice.ToString(Class439.smethod_0(-435410750));
		array[12] = Profit.ToString(Class439.smethod_0(-435391441));
		return array;
	}

	public string[] ToRejectedGridRow()
	{
		string text = Class439.smethod_0(-435410623);
		if (Side == ordSide.SELL)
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
		array[0] = ParentExchange.ToString();
		array[1] = StrategyId;
		array[2] = ClientOrderId.ToString();
		array[3] = CreationDate.ToString(Class439.smethod_0(-435319872));
		array[4] = Type.ToString();
		array[5] = text;
		array[6] = Volume.ToString(Class439.smethod_0(-435391441));
		array[7] = Symbol;
		array[8] = RequestedPrice.ToString(Class439.smethod_0(-435410750));
		return array;
	}

	public string ToFileLine(string separator = ";")
	{
		string text = Class439.smethod_0(-435410623);
		if (Side == ordSide.SELL)
		{
			text = Class439.smethod_0(-435410593);
		}
		return string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Empty + ExchangeOrderId.ToString() + separator, CreationDate.ToString(Class439.smethod_0(-435319872)), separator), Type.ToString(), separator), text, separator), Volume.ToString(Class439.smethod_0(-435391441)), separator), Symbol, separator), FillPrice.ToString(Class439.smethod_0(-435410750)), separator), CloseDate.ToString(Class439.smethod_0(-435319872)), separator), ClosePrice.ToString(Class439.smethod_0(-435410750)), separator), Profit.ToString(Class439.smethod_0(-435391441)), separator);
	}

	public int CalcSlippage(double requestedPrice, double PointValue)
	{
		int num = 0;
		try
		{
			if (Math.Abs(requestedPrice) > 1E-05)
			{
				num = (int)((FillPrice - requestedPrice) / PointValue);
				if (Side == ordSide.SELL)
				{
					num = -num;
				}
			}
		}
		catch (Exception)
		{
			num = 0;
		}
		return num;
	}

	public double CalcSlippageInPercents(double requestedPrice)
	{
		double num = 0.0;
		try
		{
			if (Math.Abs(requestedPrice) > 1E-05)
			{
				num = (FillPrice - requestedPrice) / requestedPrice;
				if (Side == ordSide.SELL)
				{
					num = 0.0 - num;
				}
			}
		}
		catch (Exception)
		{
			num = 0.0;
		}
		return num * 100.0;
	}

	public double PipsProfit(double bid, double ask, double pointValue)
	{
		double num = 0.0;
		num = ((Side != 0) ? ((FillPrice - ask) / pointValue) : ((bid - FillPrice) / pointValue));
		return Math.Abs(num);
	}

	public static double NormalizeLots(double lots, double lotStep, double minLot, double maxLot = double.MaxValue)
	{
		lots = Math.Round(lots / lotStep) * lotStep;
		if (lots < minLot)
		{
			lots = minLot;
		}
		if (lots > maxLot)
		{
			lots = maxLot;
		}
		return lots;
	}
}
