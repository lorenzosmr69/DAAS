using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAAS.Strategies;
using DAAS.Strategies.OneLeg;
using Microsoft.Win32;

namespace InstrumentsManagement;

public class TLockInstrument
{
	private bool bool_0;

	private string string_0;

	private string string_1 = string.Empty;

	private double double_0;

	private double double_1;

	private int int_0;

	private bool bool_1;

	private double double_2;

	private double double_3;

	private double double_4;

	private double double_5;

	private double double_6;

	private string string_2 = Class439.smethod_0(-435348897);

	private int int_1;

	private double double_7;

	private double double_8;

	private double double_9;

	private double double_10;

	private bool bool_2 = true;

	private string string_3 = DiffCalcMethod.Standard.ToString();

	private double double_11;

	private double double_12;

	private double double_13;

	private double double_14;

	private double double_15;

	private double double_16;

	private double double_17;

	private double double_18;

	private bool bool_3;

	private string string_4;

	private int int_2;

	private int int_3 = 300;

	private int int_4;

	private string string_5 = InitialDirection.Neutral.ToString();

	private double double_19;

	private double double_20;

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

	public volatile bool processingCloseAll;

	public bool lotsGenerated;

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

	public double Lots1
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

	public double Lots2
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

	public bool SpreadSL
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

	public double StopLoss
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

	public double TakeProfit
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

	public double MinProfit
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

	public double PipsForMinProfit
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

	public double TrailingStep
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

	public string TrailingUnits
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

	public int OrderLifeTime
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

	public double Slippage1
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

	public double Slippage2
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

	public double Comission1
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

	public double Comission2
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

	public bool IncludeSpreadInDiffCalc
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

	public string CalcMethod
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

	public double DiffToOpen1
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

	public double DiffToOpen2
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

	public double MaxSpreadSlow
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

	public double MaxSpreadFast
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

	public double SlowBidOffset1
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

	public double SlowAskOffset1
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

	public double SlowBidOffset2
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

	public double SlowAskOffset2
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

	public bool OffsetCalc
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

	public string Comment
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

	public int DiffLimit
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

	public int MinTime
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

	public int MinPips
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

	public string initialSide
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

	public double MinSpreadSlow1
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

	public double MinSpreadSlow2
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

	public TLockInstrument(TLockInstrument srcInstrument)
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
		TicksFast1 = new List<Tick>();
		TicksFast2 = new List<Tick>();
		TicksSlow1 = new List<Tick>();
		TicksSlow2 = new List<Tick>();
		CloseAll = false;
		spreads1.Capacity = 10;
		spreads2.Capacity = 10;
	}

	public TLockInstrument(TInstrument srcInstrument)
	{
		PropertyInfo[] properties = srcInstrument.GetType().GetProperties();
		PropertyInfo[] properties2 = srcInstrument.GetType().GetProperties();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			PropertyInfo[] array2 = properties2;
			foreach (PropertyInfo propertyInfo2 in array2)
			{
				if (propertyInfo2.Name == propertyInfo.Name || propertyInfo2.Name == propertyInfo.Name + Class439.smethod_0(-435416498) || propertyInfo2.Name == propertyInfo.Name + Class439.smethod_0(-435416458))
				{
					object obj = propertyInfo.GetValue(srcInstrument);
					if (propertyInfo.PropertyType == typeof(string) && obj == null)
					{
						obj = string.Empty;
					}
					if (propertyInfo2.GetValue(this) != null)
					{
						propertyInfo2.SetValue(this, obj);
					}
				}
			}
		}
		TicksFast1 = new List<Tick>();
		TicksFast2 = new List<Tick>();
		TicksSlow1 = new List<Tick>();
		TicksSlow2 = new List<Tick>();
		CloseAll = false;
		spreads1.Capacity = 10;
		spreads2.Capacity = 10;
	}

	public TLockInstrument()
	{
		Enabled = true;
		Name = string.Empty;
		TradingName = string.Empty;
		Lots1 = 0.01;
		Lots2 = 0.01;
		Digits = 5;
		StopLoss = 50.0;
		TakeProfit = 300.0;
		MinProfit = 10.0;
		PipsForMinProfit = 0.0;
		TrailingStep = 20.0;
		TrailingUnits = Class439.smethod_0(-435348897);
		OrderLifeTime = 60;
		Slippage1 = 50.0;
		Slippage2 = 50.0;
		DiffToOpen1 = 30.0;
		DiffToOpen2 = 30.0;
		MaxSpreadSlow = -1.0;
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
		SpreadSL = false;
		spreads1.Capacity = 10;
		spreads2.Capacity = 10;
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
	}

	public string[] SplitInfo()
	{
		string[] array = new string[45];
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
		array[36] = string.Empty;
		array[37] = string.Empty;
		array[38] = string.Empty;
		array[39] = string.Empty;
		array[40] = string.Empty;
		array[41] = string.Empty;
		array[42] = string.Empty;
		array[43] = string.Empty;
		array[44] = string.Empty;
		array[0] = Enabled.ToString();
		array[1] = Name;
		array[2] = TradingName;
		array[3] = Lots1.ToString(Class439.smethod_0(-435391441));
		array[4] = Lots2.ToString(Class439.smethod_0(-435391441));
		array[5] = Digits.ToString();
		array[6] = SpreadSL.ToString();
		array[7] = StopLoss.ToString(Class439.smethod_0(-435367051));
		array[8] = TakeProfit.ToString(Class439.smethod_0(-435367051));
		array[9] = MinProfit.ToString(Class439.smethod_0(-435367051));
		array[10] = PipsForMinProfit.ToString(Class439.smethod_0(-435367051));
		array[11] = TrailingStep.ToString(Class439.smethod_0(-435367051));
		array[12] = TrailingUnits;
		array[13] = OrderLifeTime.ToString();
		array[14] = Slippage1.ToString(Class439.smethod_0(-435367051));
		array[15] = Slippage2.ToString(Class439.smethod_0(-435367051));
		array[16] = Comission1.ToString(Class439.smethod_0(-435367051));
		array[17] = Comission2.ToString(Class439.smethod_0(-435367051));
		array[18] = initialSide.ToString();
		array[19] = CalcMethod;
		array[20] = IncludeSpreadInDiffCalc.ToString();
		array[21] = DiffToOpen1.ToString(Class439.smethod_0(-435367051));
		array[22] = DiffToOpen2.ToString(Class439.smethod_0(-435367051));
		array[23] = MinSpreadSlow1.ToString(Class439.smethod_0(-435367051));
		array[24] = MinSpreadSlow2.ToString(Class439.smethod_0(-435367051));
		array[25] = MaxSpreadSlow.ToString(Class439.smethod_0(-435367051));
		array[26] = MaxSpreadFast.ToString(Class439.smethod_0(-435367051));
		array[27] = SlowBidOffset1.ToString(Class439.smethod_0(-435367051));
		array[28] = SlowAskOffset1.ToString(Class439.smethod_0(-435367051));
		array[29] = SlowBidOffset2.ToString(Class439.smethod_0(-435367051));
		array[30] = SlowAskOffset2.ToString(Class439.smethod_0(-435367051));
		array[31] = OffsetCalc.ToString();
		array[32] = Comment;
		array[33] = DiffLimit.ToString();
		array[34] = MinTime.ToString();
		array[35] = MinPips.ToString();
		array[36] = CurrBuyDiff1.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + CurrSellDiff1.ToString(Class439.smethod_0(-435367051));
		array[37] = CurrBuyDiff2.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + CurrSellDiff2.ToString(Class439.smethod_0(-435367051));
		array[38] = MaxDiff1.ToString(Class439.smethod_0(-435367051));
		array[39] = MaxDiff2.ToString(Class439.smethod_0(-435367051));
		array[40] = CurrSpreadSlow1.ToString(Class439.smethod_0(-435367051));
		array[41] = CurrSpreadSlow2.ToString(Class439.smethod_0(-435367051));
		array[42] = CurrSpreadFast.ToString(Class439.smethod_0(-435367051));
		return array;
	}

	public void ReadFromString(string line)
	{
		try
		{
			string[] array = line.Split(',');
			Name = array[0];
			Lots1 = double.Parse(array[1]);
			Lots2 = double.Parse(array[1]);
			Digits = int.Parse(array[3]);
			SpreadSL = bool.Parse(array[4]);
			StopLoss = double.Parse(array[5]);
			TakeProfit = double.Parse(array[6]);
			MinProfit = double.Parse(array[7]);
			PipsForMinProfit = double.Parse(array[8]);
			TrailingStep = double.Parse(array[9]);
			TrailingUnits = array[10];
			OrderLifeTime = int.Parse(array[11]);
			Slippage1 = double.Parse(array[12]);
			Slippage2 = double.Parse(array[13]);
			CalcMethod = array[14];
			IncludeSpreadInDiffCalc = bool.Parse(array[15]);
			DiffToOpen1 = double.Parse(array[16]);
			DiffToOpen2 = double.Parse(array[16]);
			MaxSpreadSlow = double.Parse(array[17]);
			MaxSpreadFast = double.Parse(array[18]);
			Comment = array[19];
			MinTime = int.Parse(array[20]);
			MinPips = int.Parse(array[21]);
			if (array.Length > 22)
			{
				initialSide = array[22];
			}
		}
		catch (Exception)
		{
			MessageBox.Show(Class439.smethod_0(-435367102) + line);
		}
	}

	public string WriteToString()
	{
		return Name + Class439.smethod_0(-435414108) + Lots1.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + Lots2.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + Digits + Class439.smethod_0(-435414108) + SpreadSL + Class439.smethod_0(-435414108) + StopLoss.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + TakeProfit.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + MinProfit.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + PipsForMinProfit.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + TrailingStep.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + TrailingUnits + Class439.smethod_0(-435414108) + OrderLifeTime + Class439.smethod_0(-435414108) + Slippage1.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + Slippage2.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + CalcMethod + Class439.smethod_0(-435414108) + IncludeSpreadInDiffCalc + Class439.smethod_0(-435414108) + DiffToOpen1.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + MaxSpreadSlow.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + MaxSpreadFast.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435414108) + Comment + Class439.smethod_0(-435414108) + MinTime + Class439.smethod_0(-435414108) + MinPips + Class439.smethod_0(-435414108) + initialSide + Class439.smethod_0(-435414108);
	}

	private void method_0(List<Tick> list_0, out double double_21, out double double_22)
	{
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			Tick tick = list_0[i];
			if (tick != null)
			{
				num += tick.Bid;
				num2 += tick.Ask;
			}
		}
		double_21 = num2 / (double)list_0.Count;
		double_22 = num / (double)list_0.Count;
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
			try
			{
				method_0(list, out double_, out double_2);
				method_0(list2, out double_3, out double_4);
			}
			catch (Exception ex)
			{
				Message = Class439.smethod_0(-435301400) + Name + Class439.smethod_0(-435406984) + Comment + Class439.smethod_0(-435312387) + ex.Message;
				return false;
			}
			if (side == 1)
			{
				SlowBidOffset1 = (double_2 - double_4) / Math.Pow(10.0, -Digits);
				SlowAskOffset1 = (double_ - double_3) / Math.Pow(10.0, -Digits);
				Message = Class439.smethod_0(-435301434) + Name + Class439.smethod_0(-435367288) + list.Count + Class439.smethod_0(-435367264) + list2.Count + Class439.smethod_0(-435367313) + SlowBidOffset1.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435367308) + SlowAskOffset1.ToString(Class439.smethod_0(-435367051));
			}
			else
			{
				SlowBidOffset2 = (double_2 - double_4) / Math.Pow(10.0, -Digits);
				SlowAskOffset2 = (double_ - double_3) / Math.Pow(10.0, -Digits);
				Message = Class439.smethod_0(-435301453) + Name + Class439.smethod_0(-435367288) + list.Count + Class439.smethod_0(-435367264) + list2.Count + Class439.smethod_0(-435367313) + SlowBidOffset2.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435367308) + SlowAskOffset2.ToString(Class439.smethod_0(-435367051));
			}
			list.Clear();
			list2.Clear();
			if (side == 1)
			{
				OffsetsetsRecalculated1 = true;
			}
			if (side == 2)
			{
				OffsetsetsRecalculated2 = true;
			}
			return true;
		}
		Message = Class439.smethod_0(-435367106) + Name + Class439.smethod_0(-435367138) + MinTicksNumber + Class439.smethod_0(-435367208) + list.Count + Class439.smethod_0(-435367264) + list2.Count;
		list.Clear();
		list2.Clear();
		return false;
	}
}
