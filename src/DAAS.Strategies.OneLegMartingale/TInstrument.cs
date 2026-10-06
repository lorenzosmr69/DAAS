using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using RegistryUtilities;

namespace DAAS.Strategies.OneLegMartingale;

public class TInstrument : RegistrySaver
{
	private bool bool_0;

	private string string_0;

	private double double_0;

	private int int_0;

	private int int_1;

	private double double_1;

	private double double_2;

	private double double_3;

	private double double_4;

	private double double_5;

	private string string_1 = Class439.smethod_0(-435348897);

	private string string_2 = Class439.smethod_0(-435348897);

	private int int_2;

	private double double_6;

	private double double_7;

	private double double_8;

	private double double_9;

	private double double_10;

	private double double_11;

	private double double_12;

	private double double_13;

	private double double_14;

	private bool bool_1;

	private string string_3;

	private int int_3;

	private bool bool_2;

	private bool bool_3 = true;

	private string string_4 = DiffCalcMethod.Standard.ToString();

	private bool bool_4;

	private int int_4 = 5;

	private int int_5;

	private int int_6 = 2;

	private int int_7;

	private bool bool_5 = true;

	private bool bool_6 = true;

	private bool bool_7;

	private AllowedOpenDirection allowedOpenDirection_0;

	private bool bool_8;

	private int int_8 = 1;

	private double double_15 = 1.0;

	private double double_16 = 50.0;

	private double double_17 = 50.0;

	private double double_18 = 100.0;

	private double double_19 = 100.0;

	public double MaxBuyDiff;

	public double MaxSellDiff;

	public double CurrSpreadSlow;

	public double CurrSpreadFast;

	public double CurrBuyDiff;

	public double CurrSellDiff;

	public double CurrBid;

	public double CurrAsk;

	public volatile bool ProcessingOrder;

	public volatile bool lotsGenerated;

	public List<Tick> TicksFast;

	public List<Tick> TicksSlow;

	public DateTime OffsetCalcTimeLast = DateTime.MinValue;

	public DateTime OffsetCalcTimeStart;

	public bool CloseAll;

	public List<DelayedEntry> DelayedEntriesList;

	public string tempId = string.Empty;

	public DateTime lastTickReceiveTime = DateTime.MinValue;

	public FixedSizeList spreads = new FixedSizeList();

	public volatile bool processingCloseAll;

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

	public double Lots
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

	public int LotType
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

	public int Digits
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

	public double StopLoss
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

	public double TakeProfit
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

	public double MinProfit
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

	public double PipsForMinProfit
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

	public double TrailingStep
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

	public string TrailingUnits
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

	public string DiffUnits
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
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			int_2 = value;
		}
	}

	public double Slippage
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

	public double DiffToOpen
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

	public double DiffToClose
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

	public double MinSpreadSlow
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

	public double MaxSpreadSlow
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

	public double SlowBidOffset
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

	public double SlowAskOffset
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
			return int_3;
		}
		[CompilerGenerated]
		set
		{
			int_3 = value;
		}
	}

	public bool SpreadSL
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

	public bool IncludeSpreadInDiffCalc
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

	public string CalcMethod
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

	public bool DealyedEntry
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

	public int MaxSecondsToEntry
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

	public int PreExitTolerance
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

	public int PostExitTolerance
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

	public int DynamicTolerance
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

	public bool PreExitToleranceEnabled
	{
		[CompilerGenerated]
		get
		{
			return bool_5;
		}
		[CompilerGenerated]
		set
		{
			bool_5 = value;
		}
	}

	public bool PostExitToleranceEnabled
	{
		[CompilerGenerated]
		get
		{
			return bool_6;
		}
		[CompilerGenerated]
		set
		{
			bool_6 = value;
		}
	}

	public bool DynamicToleranceEnabled
	{
		[CompilerGenerated]
		get
		{
			return bool_7;
		}
		[CompilerGenerated]
		set
		{
			bool_7 = value;
		}
	}

	public AllowedOpenDirection allowedDirection
	{
		[CompilerGenerated]
		get
		{
			return allowedOpenDirection_0;
		}
		[CompilerGenerated]
		set
		{
			allowedOpenDirection_0 = value;
		}
	}

	public bool IsMartingale
	{
		[CompilerGenerated]
		get
		{
			return bool_8;
		}
		[CompilerGenerated]
		set
		{
			bool_8 = value;
		}
	}

	public int TradesDeep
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

	public double LotMultiplier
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

	public double MaxLossMartingale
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

	public double MaxProfitMartingale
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

	public double MaxLossLastOrder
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

	public double MaxProfitLastOrder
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

	public TInstrument(TInstrument srcInstrument)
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
		TicksFast = new List<Tick>();
		TicksSlow = new List<Tick>();
		CloseAll = false;
		DelayedEntriesList = new List<DelayedEntry>();
		spreads.Capacity = 10;
	}

	public TInstrument()
	{
		Enabled = true;
		Name = string.Empty;
		Lots = 0.01;
		LotType = 0;
		Digits = 5;
		StopLoss = 50.0;
		TakeProfit = 300.0;
		MinProfit = 10.0;
		PipsForMinProfit = 0.0;
		TrailingStep = 20.0;
		TrailingUnits = Class439.smethod_0(-435348897);
		DiffUnits = Class439.smethod_0(-435348897);
		allowedDirection = AllowedOpenDirection.Both;
		OrderLifeTime = 60;
		Slippage = 50.0;
		DiffToOpen = 30.0;
		MaxSpreadSlow = -1.0;
		MaxSpreadFast = 20.0;
		SlowBidOffset = 0.0;
		SlowAskOffset = 0.0;
		OffsetCalc = false;
		CurrBuyDiff = 0.0;
		CurrSellDiff = 0.0;
		MaxBuyDiff = -2147483647.0;
		MaxSellDiff = -2147483647.0;
		ProcessingOrder = false;
		CurrSpreadSlow = 0.0;
		CurrSpreadFast = 0.0;
		Comment = Class439.smethod_0(-435366914) + Guid.NewGuid().GetHashCode();
		DiffLimit = 0;
		TicksFast = new List<Tick>();
		TicksSlow = new List<Tick>();
		CloseAll = false;
		DelayedEntriesList = new List<DelayedEntry>();
		DealyedEntry = false;
		MaxSecondsToEntry = 5;
		PreExitTolerance = 0;
		PostExitTolerance = 2;
		DynamicTolerance = 0;
		PreExitToleranceEnabled = true;
		PostExitToleranceEnabled = true;
		DynamicToleranceEnabled = false;
		SpreadSL = false;
		spreads.Capacity = 10;
	}

	public string[] SplitInfo()
	{
		string text = ((DiffUnits == Class439.smethod_0(-435348897)) ? Class439.smethod_0(-435409158) : Class439.smethod_0(-435393536));
		string[] array = new string[43];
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
		array[0] = Enabled.ToString();
		array[1] = Name;
		array[2] = Lots.ToString(Class439.smethod_0(-435394372));
		array[3] = ((LotType == 0) ? Class439.smethod_0(-435316370) : Class439.smethod_0(-435316322));
		array[4] = Digits.ToString();
		array[5] = SpreadSL.ToString();
		array[6] = StopLoss.ToString(text);
		array[7] = TakeProfit.ToString(text);
		array[8] = MinProfit.ToString(text);
		array[9] = PipsForMinProfit.ToString(text);
		array[10] = TrailingStep.ToString(text);
		array[11] = TrailingUnits;
		array[12] = OrderLifeTime.ToString();
		array[13] = Slippage.ToString(text);
		array[14] = Comission.ToString(Class439.smethod_0(-435393536));
		array[15] = CalcMethod;
		array[16] = IncludeSpreadInDiffCalc.ToString();
		array[17] = DiffToOpen.ToString(text);
		array[18] = DiffToClose.ToString(text);
		array[19] = DiffUnits;
		array[20] = allowedDirection.ToString();
		array[21] = IsMartingale.ToString();
		array[22] = TradesDeep.ToString();
		array[23] = LotMultiplier.ToString(Class439.smethod_0(-435391441));
		array[24] = MaxLossMartingale.ToString(Class439.smethod_0(-435409158));
		array[25] = MaxProfitMartingale.ToString(Class439.smethod_0(-435409158));
		array[26] = MaxLossLastOrder.ToString(Class439.smethod_0(-435409158));
		array[27] = MaxProfitLastOrder.ToString(Class439.smethod_0(-435409158));
		array[28] = MinSpreadSlow.ToString(Class439.smethod_0(-435367051));
		array[29] = MaxSpreadSlow.ToString(Class439.smethod_0(-435367051));
		array[30] = MaxSpreadFast.ToString(Class439.smethod_0(-435367051));
		array[31] = SlowBidOffset.ToString(Class439.smethod_0(-435367051));
		array[32] = SlowAskOffset.ToString(Class439.smethod_0(-435367051));
		array[33] = OffsetCalc.ToString();
		array[34] = Comment;
		array[35] = DiffLimit.ToString();
		array[36] = CurrBuyDiff.ToString(Class439.smethod_0(-435367051));
		array[37] = CurrSellDiff.ToString(Class439.smethod_0(-435367051));
		array[38] = MaxBuyDiff.ToString(Class439.smethod_0(-435367051));
		array[39] = MaxSellDiff.ToString(Class439.smethod_0(-435367051));
		array[40] = CurrSpreadSlow.ToString(Class439.smethod_0(-435367051));
		array[41] = CurrSpreadFast.ToString(Class439.smethod_0(-435367051));
		return array;
	}

	public void ReadFromString(string line)
	{
		try
		{
			string[] array = line.Split(',');
			Name = array[0];
			Lots = double.Parse(array[1]);
			Digits = int.Parse(array[2]);
			SpreadSL = bool.Parse(array[3]);
			StopLoss = double.Parse(array[4]);
			TakeProfit = double.Parse(array[5]);
			MinProfit = double.Parse(array[6]);
			PipsForMinProfit = double.Parse(array[7]);
			TrailingStep = double.Parse(array[8]);
			TrailingUnits = array[9];
			OrderLifeTime = int.Parse(array[10]);
			Slippage = double.Parse(array[11]);
			CalcMethod = array[12];
			IncludeSpreadInDiffCalc = bool.Parse(array[13]);
			DiffToOpen = double.Parse(array[14]);
			MaxSpreadSlow = double.Parse(array[15]);
			MaxSpreadFast = double.Parse(array[16]);
			Comment = array[17];
			if (array.Length > 18)
			{
				DiffUnits = array[18];
			}
		}
		catch (Exception)
		{
			MessageBox.Show(Class439.smethod_0(-435367102) + line);
		}
	}

	public string WriteToString()
	{
		string text = string.Empty;
		try
		{
			text = Name + Class439.smethod_0(-435414108) + Lots.ToString(Class439.smethod_0(-435393634)) + Class439.smethod_0(-435414108) + Digits + Class439.smethod_0(-435414108) + SpreadSL + Class439.smethod_0(-435414108) + StopLoss.ToString(Class439.smethod_0(-435393634)) + Class439.smethod_0(-435414108) + TakeProfit.ToString(Class439.smethod_0(-435393634)) + Class439.smethod_0(-435414108) + MinProfit.ToString(Class439.smethod_0(-435393634)) + Class439.smethod_0(-435414108) + PipsForMinProfit.ToString(Class439.smethod_0(-435393634)) + Class439.smethod_0(-435414108) + TrailingStep.ToString(Class439.smethod_0(-435393634)) + Class439.smethod_0(-435414108) + TrailingUnits + Class439.smethod_0(-435414108) + OrderLifeTime + Class439.smethod_0(-435414108) + Slippage + Class439.smethod_0(-435414108) + CalcMethod + Class439.smethod_0(-435414108) + IncludeSpreadInDiffCalc + Class439.smethod_0(-435414108) + DiffToOpen + Class439.smethod_0(-435414108) + MaxSpreadSlow.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435414108) + MaxSpreadFast.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435414108) + Comment + Class439.smethod_0(-435414108) + DiffUnits;
		}
		catch (Exception)
		{
			MessageBox.Show(Class439.smethod_0(-435367102) + text);
		}
		return text;
	}

	private void method_3(List<Tick> list_0, out double double_20, out double double_21)
	{
		double num = 0.0;
		double num2 = 0.0;
		foreach (Tick item in list_0)
		{
			num += item.Bid;
			num2 += item.Ask;
		}
		double_20 = num2 / (double)list_0.Count;
		double_21 = num / (double)list_0.Count;
	}

	public bool RecalculateOffsets(int side, int MinTicksNumber, out string Message)
	{
		OffsetCalcTimeLast = DateTime.Now;
		Message = string.Empty;
		if (TicksFast.Count >= 1 && TicksSlow.Count >= 1 && TicksFast.Count >= MinTicksNumber && TicksSlow.Count >= MinTicksNumber)
		{
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			method_3(TicksFast, out double_, out double_2);
			method_3(TicksSlow, out double_3, out double_4);
			SlowBidOffset = (double_2 - double_4) / Math.Pow(10.0, -Digits);
			SlowAskOffset = (double_ - double_3) / Math.Pow(10.0, -Digits);
			Message = Class439.smethod_0(-435367106) + Name + Class439.smethod_0(-435367288) + TicksFast.Count + Class439.smethod_0(-435367264) + TicksSlow.Count + Class439.smethod_0(-435367313) + SlowBidOffset.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435367308) + SlowAskOffset.ToString(Class439.smethod_0(-435367051));
			TicksFast.Clear();
			TicksSlow.Clear();
			return true;
		}
		Message = Class439.smethod_0(-435367106) + Name + Class439.smethod_0(-435316358) + MinTicksNumber + Class439.smethod_0(-435367208) + TicksFast.Count + Class439.smethod_0(-435367264) + TicksSlow.Count;
		TicksFast.Clear();
		TicksSlow.Clear();
		return false;
	}
}
