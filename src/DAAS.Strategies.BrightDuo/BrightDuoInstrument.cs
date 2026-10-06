using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace DAAS.Strategies.BrightDuo;

public class BrightDuoInstrument
{
	private bool bool_0;

	private string string_0;

	private string string_1 = string.Empty;

	private double double_0;

	private double double_1;

	private double double_2;

	private double double_3;

	private int int_0;

	private double double_4;

	private double double_5;

	private double double_6;

	private double double_7;

	private bool bool_1 = true;

	private string string_2 = DiffCalcMethod.Standard.ToString();

	private double double_8;

	private double double_9;

	private double double_10;

	private double double_11;

	private double double_12;

	private double double_13;

	private double double_14;

	private double double_15;

	private double double_16;

	private bool bool_2;

	private string string_3;

	private int int_1;

	private string string_4 = InitialDirection.Neutral.ToString();

	private double double_17;

	private double double_18;

	private double double_19 = 0.01;

	private double double_20 = 0.01;

	private double double_21 = 0.01;

	private double double_22 = 0.01;

	public OrderManagmentOptions trailingOptions1 = new OrderManagmentOptions();

	public OrderManagmentOptions trailingOptions2 = new OrderManagmentOptions();

	public OrderManagmentOptions trailingOptions3 = new OrderManagmentOptions();

	public double CurrBuyDiff1;

	public double CurrBuyDiff2;

	public double CurrSellDiff1;

	public double CurrSellDiff2;

	public double MaxDiff1;

	public double MaxDiff2;

	public double CurrSpreadSlow1;

	public double CurrSpreadSlow2;

	public double CurrSpreadFast;

	public double CurrBid1;

	public double CurrAsk1;

	public double CurrBid2;

	public double CurrAsk2;

	public volatile bool ProcessingOrder1;

	public volatile bool ProcessingOrder2;

	public List<Tick> TicksFast1;

	public List<Tick> TicksFast2;

	public List<Tick> TicksSlow1;

	public List<Tick> TicksSlow2;

	public DateTime OffsetCalcTimeLast1 = DateTime.MinValue;

	public DateTime OffsetCalcTimeLast2 = DateTime.MinValue;

	public DateTime OffsetCalcTimeStart1;

	public DateTime OffsetCalcTimeStart2;

	public bool OffsetsetsRecalculated1;

	public bool OffsetsetsRecalculated2;

	public bool CloseAll;

	public string tempId1 = string.Empty;

	public string tempId2 = string.Empty;

	public DateTime lastTickReceiveTime1 = DateTime.MinValue;

	public DateTime lastTickReceiveTime2 = DateTime.MinValue;

	internal DateTime dateTime_0;

	public FixedSizeList spreads1 = new FixedSizeList();

	public FixedSizeList spreads2 = new FixedSizeList();

	public DateTime lastNegativeTime1 = DateTime.MinValue;

	public DateTime lastNegativeTime2 = DateTime.MinValue;

	public int randomShiftOpen;

	public bool Enabled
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

	public string Name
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

	public string TradingName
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

	public double TradingLot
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

	public double InitialLot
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

	public double LotMultiplier1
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

	public double LotMultiplier2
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

	public int Digits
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

	public double Slippage1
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

	public double Slippage2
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

	public double Comission1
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

	public double Comission2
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

	public bool IncludeSpreadInDiffCalc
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

	public string CalcMethod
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

	public double DiffToOpen1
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

	public double DiffToOpen2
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

	public double MaxSpreadSlow1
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

	public double MaxSpreadSlow2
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

	public double MaxSpreadFast
	{
		[CompilerGenerated]
		get
		{
			return double_12;
		}
		[CompilerGenerated]
		set
		{
			double_12 = value;
		}
	}

	public double SlowBidOffset1
	{
		[CompilerGenerated]
		get
		{
			return double_13;
		}
		[CompilerGenerated]
		set
		{
			double_13 = value;
		}
	}

	public double SlowAskOffset1
	{
		[CompilerGenerated]
		get
		{
			return double_14;
		}
		[CompilerGenerated]
		set
		{
			double_14 = value;
		}
	}

	public double SlowBidOffset2
	{
		[CompilerGenerated]
		get
		{
			return double_15;
		}
		[CompilerGenerated]
		set
		{
			double_15 = value;
		}
	}

	public double SlowAskOffset2
	{
		[CompilerGenerated]
		get
		{
			return double_16;
		}
		[CompilerGenerated]
		set
		{
			double_16 = value;
		}
	}

	public bool OffsetCalc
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

	public int DiffLimit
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

	public string initialSide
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

	public double MinSpreadSlow1
	{
		[CompilerGenerated]
		get
		{
			return double_17;
		}
		[CompilerGenerated]
		set
		{
			double_17 = value;
		}
	}

	public double MinSpreadSlow2
	{
		[CompilerGenerated]
		get
		{
			return double_18;
		}
		[CompilerGenerated]
		set
		{
			double_18 = value;
		}
	}

	public double MinLot1
	{
		[CompilerGenerated]
		get
		{
			return double_19;
		}
		[CompilerGenerated]
		set
		{
			double_19 = value;
		}
	}

	public double LotStep1
	{
		[CompilerGenerated]
		get
		{
			return double_20;
		}
		[CompilerGenerated]
		set
		{
			double_20 = value;
		}
	}

	public double MinLot2
	{
		[CompilerGenerated]
		get
		{
			return double_21;
		}
		[CompilerGenerated]
		set
		{
			double_21 = value;
		}
	}

	public double LotStep2
	{
		[CompilerGenerated]
		get
		{
			return double_22;
		}
		[CompilerGenerated]
		set
		{
			double_22 = value;
		}
	}

	public BrightDuoInstrument(BrightDuoInstrument srcInstrument)
	{
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo obj in properties)
		{
			object obj2 = obj.GetValue(srcInstrument);
			if (obj.PropertyType == typeof(string) && obj2 == null)
			{
				obj2 = string.Empty;
			}
			obj.SetValue(this, obj2);
		}
		trailingOptions1 = new OrderManagmentOptions(srcInstrument.trailingOptions1);
		trailingOptions2 = new OrderManagmentOptions(srcInstrument.trailingOptions2);
		trailingOptions3 = new OrderManagmentOptions(srcInstrument.trailingOptions3);
		TicksFast1 = new List<Tick>();
		TicksFast2 = new List<Tick>();
		TicksSlow1 = new List<Tick>();
		TicksSlow2 = new List<Tick>();
		CloseAll = false;
		spreads1.Capacity = 10;
		spreads2.Capacity = 10;
	}

	public BrightDuoInstrument()
	{
		Enabled = true;
		Name = string.Empty;
		TradingName = string.Empty;
		TradingLot = 0.05;
		InitialLot = 0.1;
		LotMultiplier1 = 1.0;
		LotMultiplier2 = 1.0;
		Digits = 5;
		Slippage1 = 50.0;
		Slippage2 = 50.0;
		DiffToOpen1 = 30.0;
		DiffToOpen2 = 30.0;
		MaxSpreadSlow1 = -1.0;
		MaxSpreadSlow2 = -1.0;
		MaxSpreadFast = 20.0;
		SlowBidOffset1 = 0.0;
		SlowAskOffset1 = 0.0;
		SlowBidOffset2 = 0.0;
		SlowAskOffset2 = 0.0;
		OffsetCalc = false;
		CurrBuyDiff1 = 0.0;
		CurrSellDiff1 = 0.0;
		CurrBuyDiff2 = 0.0;
		CurrSellDiff2 = 0.0;
		MaxDiff1 = -2147483647.0;
		MaxDiff2 = -2147483647.0;
		ProcessingOrder1 = false;
		ProcessingOrder2 = false;
		CurrSpreadSlow1 = 0.0;
		CurrSpreadSlow2 = 0.0;
		CurrSpreadFast = 0.0;
		Comment = Class439.smethod_0(-435366914) + Guid.NewGuid().GetHashCode();
		DiffLimit = 0;
		TicksFast1 = new List<Tick>();
		TicksFast2 = new List<Tick>();
		TicksSlow1 = new List<Tick>();
		TicksSlow2 = new List<Tick>();
		CloseAll = false;
		spreads1.Capacity = 10;
		spreads2.Capacity = 10;
		trailingOptions1 = new OrderManagmentOptions();
		trailingOptions1.Enabled = true;
		trailingOptions1.PercentsToClose = 50;
		trailingOptions2 = new OrderManagmentOptions();
		trailingOptions2.Enabled = true;
		trailingOptions2.PercentsToClose = 30;
		trailingOptions3 = new OrderManagmentOptions();
		trailingOptions3.Enabled = true;
		trailingOptions3.PercentsToClose = 20;
	}

	public void SaveToRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(AppKey);
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object obj = propertyInfo.GetValue(this);
			if (propertyInfo.PropertyType == typeof(string) && obj == null)
			{
				obj = string.Empty;
			}
			registryKey.SetValue(propertyInfo.Name, obj);
		}
		trailingOptions1.method_0(AppKey + Class439.smethod_0(-435366921));
		trailingOptions2.method_0(AppKey + Class439.smethod_0(-435366952));
		trailingOptions3.method_0(AppKey + Class439.smethod_0(-435366995));
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(AppKey);
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = registryKey.GetValue(propertyInfo.Name);
			if (value == null && (propertyInfo.Name == Class439.smethod_0(-435366986) || propertyInfo.Name == Class439.smethod_0(-435367036)))
			{
				value = registryKey.GetValue(Class439.smethod_0(-435367062));
			}
			if (value == null && propertyInfo.Name == Class439.smethod_0(-435367062))
			{
				value = registryKey.GetValue(Class439.smethod_0(-435366986));
			}
			if (value != null)
			{
				if (propertyInfo.PropertyType == typeof(bool))
				{
					bool.TryParse((string)value, out var result);
					propertyInfo.SetValue(this, result);
				}
				else if (propertyInfo.PropertyType == typeof(double))
				{
					propertyInfo.SetValue(this, double.Parse(value.ToString()));
				}
				else if (propertyInfo.PropertyType == typeof(long))
				{
					propertyInfo.SetValue(this, long.Parse(value.ToString()));
				}
				else if (propertyInfo.PropertyType == typeof(TimeSpan))
				{
					propertyInfo.SetValue(this, TimeSpan.Parse((string)value));
				}
				else if (propertyInfo.PropertyType.IsEnum)
				{
					propertyInfo.SetValue(this, Enum.Parse(propertyInfo.PropertyType, (string)value));
				}
				else
				{
					propertyInfo.SetValue(this, value);
				}
			}
		}
		trailingOptions1.method_2(AppKey + Class439.smethod_0(-435366921));
		trailingOptions2.method_2(AppKey + Class439.smethod_0(-435366952));
		trailingOptions3.method_2(AppKey + Class439.smethod_0(-435366995));
	}

	public string[] SplitInfo()
	{
		string[] array = new string[36];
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
		array[14] = string.Empty;
		array[15] = string.Empty;
		array[16] = string.Empty;
		array[17] = string.Empty;
		array[18] = string.Empty;
		array[19] = string.Empty;
		array[20] = string.Empty;
		array[21] = string.Empty;
		array[22] = string.Empty;
		array[23] = string.Empty;
		array[24] = string.Empty;
		array[25] = string.Empty;
		array[26] = string.Empty;
		array[27] = string.Empty;
		array[28] = string.Empty;
		array[29] = string.Empty;
		array[30] = string.Empty;
		array[31] = string.Empty;
		array[32] = string.Empty;
		array[33] = string.Empty;
		array[34] = string.Empty;
		array[35] = string.Empty;
		array[0] = Enabled.ToString();
		array[1] = Name;
		array[2] = InitialLot.ToString(Class439.smethod_0(-435391441));
		array[3] = TradingLot.ToString(Class439.smethod_0(-435391441));
		array[4] = LotMultiplier1.ToString(Class439.smethod_0(-435391441));
		array[5] = LotMultiplier2.ToString(Class439.smethod_0(-435391441));
		array[6] = Digits.ToString();
		array[7] = Class439.smethod_0(-435367045);
		array[8] = Slippage1.ToString(Class439.smethod_0(-435367051));
		array[9] = Slippage2.ToString(Class439.smethod_0(-435367051));
		array[10] = Comission1.ToString(Class439.smethod_0(-435367051));
		array[11] = Comission2.ToString(Class439.smethod_0(-435367051));
		array[12] = initialSide.ToString();
		array[13] = CalcMethod;
		array[14] = IncludeSpreadInDiffCalc.ToString();
		array[15] = DiffToOpen1.ToString(Class439.smethod_0(-435367051));
		array[16] = DiffToOpen2.ToString(Class439.smethod_0(-435367051));
		array[17] = MinSpreadSlow1.ToString(Class439.smethod_0(-435367051));
		array[18] = MinSpreadSlow2.ToString(Class439.smethod_0(-435367051));
		array[19] = MaxSpreadSlow1.ToString(Class439.smethod_0(-435367051));
		array[20] = MaxSpreadSlow2.ToString(Class439.smethod_0(-435367051));
		array[21] = MaxSpreadFast.ToString(Class439.smethod_0(-435367051));
		array[22] = SlowBidOffset1.ToString(Class439.smethod_0(-435367051));
		array[23] = SlowAskOffset1.ToString(Class439.smethod_0(-435367051));
		array[24] = SlowBidOffset2.ToString(Class439.smethod_0(-435367051));
		array[25] = SlowAskOffset2.ToString(Class439.smethod_0(-435367051));
		array[26] = OffsetCalc.ToString();
		array[27] = Comment;
		array[28] = DiffLimit.ToString();
		array[29] = CurrBuyDiff1.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + CurrSellDiff1.ToString(Class439.smethod_0(-435367051));
		array[30] = CurrBuyDiff2.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + CurrSellDiff2.ToString(Class439.smethod_0(-435367051));
		array[31] = MaxDiff1.ToString(Class439.smethod_0(-435367051));
		array[32] = MaxDiff2.ToString(Class439.smethod_0(-435367051));
		array[33] = CurrSpreadSlow1.ToString(Class439.smethod_0(-435367051));
		array[34] = CurrSpreadSlow2.ToString(Class439.smethod_0(-435367051));
		array[35] = CurrSpreadFast.ToString(Class439.smethod_0(-435367051));
		return array;
	}

	public void ReadFromString(string line)
	{
		try
		{
			string[] array = line.Split(',');
			Name = array[0];
			InitialLot = double.Parse(array[1]);
			TradingLot = double.Parse(array[2]);
			LotMultiplier1 = double.Parse(array[3]);
			LotMultiplier2 = double.Parse(array[4]);
			Digits = int.Parse(array[5]);
			Slippage1 = double.Parse(array[6]);
			Slippage2 = double.Parse(array[7]);
			CalcMethod = array[8];
			IncludeSpreadInDiffCalc = bool.Parse(array[9]);
			DiffToOpen1 = double.Parse(array[10]);
			DiffToOpen2 = double.Parse(array[10]);
			MaxSpreadSlow1 = double.Parse(array[11]);
			MaxSpreadSlow2 = double.Parse(array[11]);
			MaxSpreadFast = double.Parse(array[12]);
			Comment = array[13];
		}
		catch (Exception)
		{
			MessageBox.Show(Class439.smethod_0(-435367102) + line);
		}
	}

	private void method_0(List<Tick> list_0, out double double_23, out double double_24)
	{
		double num = 0.0;
		double num2 = 0.0;
		foreach (Tick item in list_0)
		{
			num += item.Bid;
			num2 += item.Ask;
		}
		double_23 = num2 / (double)list_0.Count;
		double_24 = num / (double)list_0.Count;
	}

	public bool RecalculateOffsets(int side, int MinTicksNumber, out string Message)
	{
		List<Tick> list = null;
		List<Tick> list2 = null;
		Message = string.Empty;
		if (side == 1)
		{
			list = TicksFast1;
			list2 = TicksSlow1;
			OffsetCalcTimeLast1 = DateTime.Now;
		}
		else
		{
			if (side != 2)
			{
				return false;
			}
			list = TicksFast2;
			list2 = TicksSlow2;
			OffsetCalcTimeLast2 = DateTime.Now;
		}
		if (list.Count >= 1 && list2.Count >= 1 && list.Count >= MinTicksNumber && list2.Count >= MinTicksNumber)
		{
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			method_0(list, out double_, out double_2);
			method_0(list2, out double_3, out double_4);
			if (side == 1)
			{
				SlowBidOffset1 = (double_2 - double_4) / Math.Pow(10.0, -Digits);
				SlowAskOffset1 = (double_ - double_3) / Math.Pow(10.0, -Digits);
				Message = Class439.smethod_0(-435367106) + Name + Class439.smethod_0(-435367288) + list.Count + Class439.smethod_0(-435367264) + list2.Count + Class439.smethod_0(-435367313) + SlowBidOffset1.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435367308) + SlowAskOffset1.ToString(Class439.smethod_0(-435367051));
				OffsetsetsRecalculated1 = true;
			}
			else
			{
				SlowBidOffset2 = (double_2 - double_4) / Math.Pow(10.0, -Digits);
				SlowAskOffset2 = (double_ - double_3) / Math.Pow(10.0, -Digits);
				Message = Class439.smethod_0(-435367106) + Name + Class439.smethod_0(-435367288) + list.Count + Class439.smethod_0(-435367264) + list2.Count + Class439.smethod_0(-435367313) + SlowBidOffset2.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435367308) + SlowAskOffset2.ToString(Class439.smethod_0(-435367051));
				OffsetsetsRecalculated2 = true;
			}
			list.Clear();
			list2.Clear();
			return true;
		}
		Message = Class439.smethod_0(-435367106) + Name + Class439.smethod_0(-435367138) + MinTicksNumber + Class439.smethod_0(-435367208) + list.Count + Class439.smethod_0(-435367264) + list2.Count;
		list.Clear();
		list2.Clear();
		return false;
	}
}
