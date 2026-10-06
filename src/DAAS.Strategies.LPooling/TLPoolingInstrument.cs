using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using RegistryUtilities;

namespace DAAS.Strategies.LPooling;

public class TLPoolingInstrument : RegistrySaver
{
	private sealed class Class620
	{
		public DateTime dateTime_0;

		internal bool method_0(ArbitrageEntry arbitrageEntry_0)
		{
			if (arbitrageEntry_0.entryTime > dateTime_0)
			{
				return arbitrageEntry_0.entryDirection == 0;
			}
			return false;
		}

		internal bool method_1(ArbitrageEntry arbitrageEntry_0)
		{
			if (arbitrageEntry_0.entryTime > dateTime_0)
			{
				return arbitrageEntry_0.entryDirection == 1;
			}
			return false;
		}

		internal bool method_2(ArbitrageEntry arbitrageEntry_0)
		{
			if (arbitrageEntry_0.entryTime > dateTime_0)
			{
				return arbitrageEntry_0.entryDirection == 0;
			}
			return false;
		}

		internal bool method_3(ArbitrageEntry arbitrageEntry_0)
		{
			if (arbitrageEntry_0.entryTime > dateTime_0)
			{
				return arbitrageEntry_0.entryDirection == 1;
			}
			return false;
		}
	}

	private bool bool_0;

	private string string_0;

	private double double_0;

	private double double_1;

	private int int_0;

	private string string_1 = InitialDirection.Neutral.ToString();

	private double double_2;

	private int int_1 = 1;

	private int int_2 = 10;

	private double double_3 = 1.0;

	private double double_4 = 10.0;

	private string string_2 = Class439.smethod_0(-435333279);

	private double double_5;

	private double double_6;

	private double double_7;

	private double double_8;

	private string string_3;

	private int int_3 = 300;

	private int int_4;

	private double double_9;

	private double double_10;

	private bool bool_1;

	private double double_11;

	private double double_12;

	private double double_13;

	private double double_14;

	public DateTime OffsetCalcTimeLast1 = DateTime.MinValue;

	public DateTime OffsetCalcTimeLast2 = DateTime.MinValue;

	public DateTime OffsetCalcTimeStart1 = DateTime.MinValue;

	public DateTime OffsetCalcTimeStart2 = DateTime.MinValue;

	public bool OffsetsetsRecalculated;

	public List<Tick> TicksFast1;

	public List<Tick> TicksFast2;

	public List<Tick> TicksSlow1;

	public List<Tick> TicksSlow2;

	public double CurrSpreadSlow1;

	public double CurrSpreadSlow2;

	public double CurrSpreadFast;

	public double CurrBid1;

	public double CurrAsk1;

	public double CurrBid2;

	public double CurrAsk2;

	public volatile bool ProcessingOrder1;

	public volatile bool ProcessingOrder2;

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

	public List<ArbitrageEntry> lstArbEntries1 = new List<ArbitrageEntry>();

	public List<ArbitrageEntry> lstArbEntries2 = new List<ArbitrageEntry>();

	private int int_5;

	private int int_6;

	private int int_7;

	private int int_8;

	private int int_9;

	private int int_10;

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

	public string initialSide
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

	public double DiffToOpen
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

	public int ArbCheckPeriod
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

	public int EntryTrigger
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

	public double MaxEquityLoss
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

	public double MaxEquityProfit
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

	public string EquityLossUnits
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

	public double MinSpreadSlow1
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

	public double MinSpreadSlow2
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

	public double MaxSpreadSlow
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

	public double MaxSpreadFast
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

	public double OpenEquity1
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

	public double OpenEquity2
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

	public bool OffsetCalc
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

	public double SlowBidOffset1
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

	public double SlowAskOffset1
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

	public double SlowBidOffset2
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

	public double SlowAskOffset2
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

	public TLPoolingInstrument(TLPoolingInstrument srcInstrument)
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

	public TLPoolingInstrument()
	{
		Enabled = true;
		Name = string.Empty;
		Lots1 = 0.01;
		Lots2 = 0.01;
		Digits = 5;
		DiffToOpen = 30.0;
		MaxSpreadSlow = -1.0;
		MaxSpreadFast = 20.0;
		ProcessingOrder1 = false;
		ProcessingOrder2 = false;
		CurrSpreadSlow1 = 0.0;
		CurrSpreadSlow2 = 0.0;
		CurrSpreadFast = 0.0;
		EquityLossUnits = Class439.smethod_0(-435333279);
		Comment = Class439.smethod_0(-435366914) + Guid.NewGuid().GetHashCode();
		CloseAll = false;
		TicksFast1 = new List<Tick>();
		TicksFast2 = new List<Tick>();
		TicksSlow1 = new List<Tick>();
		TicksSlow2 = new List<Tick>();
		spreads1.Capacity = 10;
		spreads2.Capacity = 10;
	}

	public string GetCounterString(int side)
	{
		List<ArbitrageEntry> list = ((side == 1) ? lstArbEntries1 : lstArbEntries2);
		int num = 0;
		int num2 = 0;
		DateTime dateTime = DateTime.Now.AddMinutes(-ArbCheckPeriod);
		int num3 = list.Count - 1;
		while (num3 >= 0 && !(list[num3].entryTime < dateTime))
		{
			if (list[num3].entryDirection == 0)
			{
				num++;
			}
			else
			{
				num2++;
			}
			num3--;
		}
		return num + Class439.smethod_0(-435412735) + num2;
	}

	public int GetTrend()
	{
		Class620 @class = new Class620();
		int_5 = 0;
		int_6 = 0;
		int_7 = 0;
		int_8 = 0;
		int_9 = 0;
		int_10 = 0;
		@class.dateTime_0 = DateTime.Now.AddMinutes(-ArbCheckPeriod);
		try
		{
			int_7 = lstArbEntries1.Where(@class.method_0).Count();
			int_8 = lstArbEntries1.Where(@class.method_1).Count();
			int_9 = lstArbEntries2.Where(@class.method_2).Count();
			int_10 = lstArbEntries2.Where(@class.method_3).Count();
			int_5 = Math.Max(int_7, int_9);
			int_6 = Math.Max(int_8, int_10);
			if (int_5 >= EntryTrigger && int_5 >= 2 * int_6)
			{
				return 0;
			}
			if (int_6 >= EntryTrigger && int_6 >= 2 * int_5)
			{
				return 1;
			}
		}
		catch
		{
		}
		return -1;
	}

	public string[] SplitInfo()
	{
		string[] array = new string[29];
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
		array[0] = Enabled.ToString();
		array[1] = Name;
		array[2] = Lots1.ToString(Class439.smethod_0(-435391441));
		array[3] = Lots2.ToString(Class439.smethod_0(-435391441));
		array[4] = Digits.ToString();
		array[5] = initialSide.ToString();
		array[6] = DiffToOpen.ToString(Class439.smethod_0(-435367051));
		array[7] = ArbCheckPeriod.ToString();
		array[8] = EntryTrigger.ToString();
		array[9] = MaxEquityLoss.ToString(Class439.smethod_0(-435391441));
		array[10] = MaxEquityProfit.ToString(Class439.smethod_0(-435391441));
		array[11] = EquityLossUnits;
		array[12] = MinSpreadSlow1.ToString(Class439.smethod_0(-435367051));
		array[13] = MinSpreadSlow2.ToString(Class439.smethod_0(-435367051));
		array[14] = MaxSpreadSlow.ToString(Class439.smethod_0(-435367051));
		array[15] = MaxSpreadFast.ToString(Class439.smethod_0(-435367051));
		array[16] = Comment;
		array[17] = MinTime.ToString();
		array[18] = MinPips.ToString();
		array[19] = SlowBidOffset1.ToString(Class439.smethod_0(-435367051));
		array[20] = SlowAskOffset1.ToString(Class439.smethod_0(-435367051));
		array[21] = SlowBidOffset2.ToString(Class439.smethod_0(-435367051));
		array[22] = SlowAskOffset2.ToString(Class439.smethod_0(-435367051));
		array[23] = OffsetCalc.ToString();
		array[24] = Class439.smethod_0(-435314552);
		array[25] = Class439.smethod_0(-435314552);
		array[26] = CurrSpreadSlow1.ToString(Class439.smethod_0(-435367051));
		array[27] = CurrSpreadSlow2.ToString(Class439.smethod_0(-435367051));
		array[28] = CurrSpreadFast.ToString(Class439.smethod_0(-435367051));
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
			initialSide = array[4];
			DiffToOpen = double.Parse(array[5]);
			ArbCheckPeriod = int.Parse(array[6]);
			EntryTrigger = int.Parse(array[7]);
			MaxEquityLoss = double.Parse(array[8]);
			MaxEquityProfit = double.Parse(array[9]);
			EquityLossUnits = array[10];
			MinSpreadSlow1 = double.Parse(array[11]);
			MinSpreadSlow2 = double.Parse(array[12]);
			MaxSpreadSlow = double.Parse(array[13]);
			MaxSpreadFast = double.Parse(array[14]);
			Comment = array[15];
		}
		catch (Exception)
		{
			MessageBox.Show(Class439.smethod_0(-435367102) + line);
		}
	}

	private void method_3(List<Tick> list_0, out double double_15, out double double_16)
	{
		double num = 0.0;
		double num2 = 0.0;
		foreach (Tick item in list_0)
		{
			num += item.Bid;
			num2 += item.Ask;
		}
		double_15 = num2 / (double)list_0.Count;
		double_16 = num / (double)list_0.Count;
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
			OffsetCalcTimeStart1 = DateTime.MinValue;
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
			OffsetCalcTimeStart2 = DateTime.MinValue;
		}
		if (list.Count >= 1 && list2.Count >= 1 && list.Count >= MinTicksNumber && list2.Count >= MinTicksNumber)
		{
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			method_3(list, out double_, out double_2);
			method_3(list2, out double_3, out double_4);
			if (side == 1)
			{
				SlowBidOffset1 = (double_2 - double_4) / Math.Pow(10.0, -Digits);
				SlowAskOffset1 = (double_ - double_3) / Math.Pow(10.0, -Digits);
				Message = Class439.smethod_0(-435367106) + Name + string.Format(Class439.smethod_0(-435314593), side) + Class439.smethod_0(-435367208) + list.Count + Class439.smethod_0(-435367264) + list2.Count + Class439.smethod_0(-435367313) + SlowBidOffset1.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435367308) + SlowAskOffset1.ToString(Class439.smethod_0(-435367051));
			}
			else
			{
				SlowBidOffset2 = (double_2 - double_4) / Math.Pow(10.0, -Digits);
				SlowAskOffset2 = (double_ - double_3) / Math.Pow(10.0, -Digits);
				Message = Class439.smethod_0(-435367106) + Name + string.Format(Class439.smethod_0(-435314593), side) + Class439.smethod_0(-435367208) + list.Count + Class439.smethod_0(-435367264) + list2.Count + Class439.smethod_0(-435367313) + SlowBidOffset2.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435367308) + SlowAskOffset2.ToString(Class439.smethod_0(-435367051));
			}
			list.Clear();
			list2.Clear();
			OffsetsetsRecalculated = true;
			return true;
		}
		Message = Class439.smethod_0(-435367106) + Name + string.Format(Class439.smethod_0(-435314554), side) + MinTicksNumber + Class439.smethod_0(-435367208) + list.Count + Class439.smethod_0(-435367264) + list2.Count;
		list.Clear();
		list2.Clear();
		return false;
	}
}
