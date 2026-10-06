using System;
using System.Runtime.CompilerServices;
using APIConnectors;

public sealed class GClass82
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

	private double double_6;

	private double double_7;

	private DateTime dateTime_1 = DateTime.Now;

	private double double_8;

	private string string_6 = string.Empty;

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

	public double Profit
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

	public double Comission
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
			return double_8;
		}
		[CompilerGenerated]
		set
		{
			double_8 = value;
		}
	}

	public string CloseOrderId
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

	public GClass82()
	{
		CreationDate = DateTime.Now.AddHours(-20.0);
		Status = ordStatus.PENDING;
		TTL = 0;
		PositionId = string.Empty;
	}

	public GClass82(GClass82 gclass82_0)
	{
		ClientOrderId = gclass82_0.ClientOrderId;
		ExchangeOrderId = gclass82_0.ExchangeOrderId;
		Symbol = gclass82_0.Symbol;
		Volume = gclass82_0.Volume;
		RequestedPrice = gclass82_0.RequestedPrice;
		FillPrice = gclass82_0.FillPrice;
		LimitPrice = gclass82_0.LimitPrice;
		StopPrice = gclass82_0.StopPrice;
		Slippage = gclass82_0.Slippage;
		Side = gclass82_0.Side;
		Type = gclass82_0.Type;
		TimeInForce = gclass82_0.TimeInForce;
		Comment = gclass82_0.Comment;
		CreationDate = gclass82_0.CreationDate;
		Status = gclass82_0.Status;
		Account = gclass82_0.Account;
		TTL = gclass82_0.TTL;
		PositionId = gclass82_0.PositionId;
		Profit = gclass82_0.Profit;
		CloseDate = gclass82_0.CloseDate;
		ClosePrice = gclass82_0.ClosePrice;
		Comission = gclass82_0.Comission;
	}
}
