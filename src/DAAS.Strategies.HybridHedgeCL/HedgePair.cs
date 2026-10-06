using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using FXCommonObjects;
using Microsoft.Win32;

namespace DAAS.Strategies.HybridHedgeCL;

[Serializable]
public class HedgePair
{
	public TOpenCloseEntryList lstOpenCloseEntry = new TOpenCloseEntryList();

	public TOCLayersList lstOCLayers = new TOCLayersList();

	public StatisticsRecorder sRecorder = new StatisticsRecorder();

	public OrderManagmentOptions orderMngOptSide1 = new OrderManagmentOptions();

	public OrderManagmentOptions orderMngOptSide2 = new OrderManagmentOptions();

	public SpreadControl spreadControl1 = new SpreadControl();

	public SpreadControl spreadControl2 = new SpreadControl();

	public bool Blocked;

	public double MaxDiff1 = -2147483647.0;

	public double MaxDiff2 = -2147483647.0;

	public double CurrDiffSell1;

	public double CurrDiffBuy1;

	public double CurrDiffSell2;

	public double CurrDiffBuy2;

	public double CurrSpread1;

	public double CurrSpread2;

	public DateTime LastTradeTime = DateTime.MinValue;

	public DateTime LastErrorTime = DateTime.MinValue;

	public int errorCounter1;

	public int errorCounter2;

	public List<FXTick> TicksFast = new List<FXTick>();

	public List<FXTick> TicksSlow1 = new List<FXTick>();

	public List<FXTick> TicksSlow2 = new List<FXTick>();

	public bool Recalculating;

	public object LockObject = new object();

	public FixedSizeList spreads1 = new FixedSizeList();

	public FixedSizeList spreads2 = new FixedSizeList();

	public double OffsetDeviation;

	public DateTime LastOffsetCalculationTime = DateTime.Now;

	public bool offsetsRecalculated;

	public bool lotsGenerated;

	private Random random = new Random(Environment.TickCount);

	public bool Enabled { get; set; }

	public string PairLabel { get; set; } = string.Empty;


	public string SymbolNameOn1 { get; set; }

	public string SymbolNameOn2 { get; set; }

	public string FastSymbolName { get; set; }

	public double DiffToOpen { get; set; }

	public double DiffToClose { get; set; }

	public double MaxDiffToOpen { get; set; }

	public double MaxDiffToClose { get; set; }

	public double Offset1 { get; set; }

	public double Offset2 { get; set; }

	public double MaxOffsetDeviationOpen { get; set; }

	public double MaxOffsetDeviationClose { get; set; }

	public bool CloseIfsymbolDisabled { get; set; }

	public int MagicNumber1 { get; set; }

	public int MagicNumber2 { get; set; }

	public string Comment1 { get; set; }

	public string Comment2 { get; set; }

	public double SlippageOpen1 { get; set; } = 3.0;


	public double SlippageOpen2 { get; set; } = 3.0;


	public double SlippageClose1 { get; set; } = 3.0;


	public double SlippageClose2 { get; set; } = 3.0;


	public bool DynamicSlippageOpen1 { get; set; }

	public bool DynamicSlippageClose1 { get; set; }

	public bool DynamicSlippageOpen2 { get; set; }

	public bool DynamicSlippageClose2 { get; set; }

	public double MinProfit { get; set; }

	public double MaxProfit { get; set; }

	public double Lots1 { get; set; }

	public double Lots2 { get; set; }

	public bool AllowBuy1 { get; set; } = true;


	public bool AllowSell1 { get; set; } = true;


	public bool AllowBuy2 { get; set; } = true;


	public bool AllowSell2 { get; set; } = true;


	public double MaxSpread1 { get; set; } = 20.0;


	public double MaxSpread2 { get; set; } = 20.0;


	public double MinSpread1 { get; set; }

	public double MinSpread2 { get; set; }

	public bool ReverseTrading { get; set; }

	[DefaultValue(false)]
	public bool ReverseTradingClose { get; set; }

	[DefaultValue(false)]
	public int MaxDealsAtTheSameTime { get; set; }

	[DefaultValue(0)]
	public double MaxLotSizeTotal { get; set; }

	[DefaultValue(false)]
	public bool CloseMultiplyDeals { get; set; }

	[DefaultValue(false)]
	public bool TradeOnlyAvailableQuantity { get; set; }

	public bool RecalcOffsets { get; set; }

	public int LeverageOpen1 { get; set; }

	public int LeverageOpen2 { get; set; }

	public int LeverageClose1 { get; set; }

	public int LeverageClose2 { get; set; }

	public bool CheckQuantity1 { get; set; }

	public bool CheckQuantity2 { get; set; }

	public DiffInputMethod diffInputMethod { get; set; }

	public SlippageInputMethod slippInputMethod { get; set; }

	public ProfitCalcMethod profitCalcMethod { get; set; }

	public double TradeComission1 { get; set; } = 0.3;


	public double TradeComission2 { get; set; } = 0.3;


	public double PipMultiplier { get; set; } = 100.0;


	public bool DynamicClose { get; set; }

	public double Target { get; set; }

	public bool EmulatorMode { get; set; }

	public int EmulatorSlippageOpenOn1 { get; set; }

	public int EmulatorSlippageOpenOn2 { get; set; }

	public int EmulatorSlippageCloseOn1 { get; set; }

	public int EmulatorSlippageCloseOn2 { get; set; }

	public int PendingSpread { get; set; } = 300;


	public int PendingStep { get; set; } = 100;


	public double MinFillSize { get; set; }

	[DefaultValue(false)]
	public bool AutoStop { get; set; }

	[DefaultValue(20)]
	public int FixedSL { get; set; }

	[DefaultValue(10)]
	public int FixedProfit { get; set; }

	[DefaultValue(0)]
	public int Pips4FixedProfit { get; set; }

	[DefaultValue(10)]
	public int TrailingStep { get; set; }

	[DefaultValue(0)]
	public bool ShowProfitIndicator { get; set; }

	public string offsetGroup { get; set; }

	[DefaultValue("")]
	public string ProfitCurrency { get; set; }

	public int ProfitableDealsNumber { get; set; }

	public bool CheckDirection { get; set; }

	public bool randomLots { get; set; }

	public double minRandomLot { get; set; }

	public double maxRandomLot { get; set; }

	public double stepRandomLot { get; set; }

	public HedgePair()
	{
		spreads1.Capacity = 10;
		spreads2.Capacity = 10;
		MaxDealsAtTheSameTime = 1;
		TradeComission1 = 0.3;
		TradeComission2 = 0.3;
		Offset1 = 0.0;
		Offset2 = 0.0;
	}

	public HedgePair(HedgePair srcPair)
	{
		PropertyInfo[] properties = typeof(HedgePair).GetProperties();
		foreach (PropertyInfo obj in properties)
		{
			object value = obj.GetValue(srcPair);
			obj.SetValue(this, value);
		}
		orderMngOptSide1 = new OrderManagmentOptions(srcPair.orderMngOptSide1);
		orderMngOptSide2 = new OrderManagmentOptions(srcPair.orderMngOptSide2);
		spreadControl1 = new SpreadControl(srcPair.spreadControl1);
		spreadControl2 = new SpreadControl(srcPair.spreadControl2);
		lstOCLayers = new TOCLayersList(srcPair.lstOCLayers);
		if (srcPair.PairLabel != string.Empty)
		{
			PairLabel = srcPair.PairLabel + Class439.smethod_0(-435366409);
		}
	}

	public string[] SplitInfo()
	{
		string text = Class439.smethod_0(-435409158);
		string text2 = Class439.smethod_0(-435409158);
		if (slippInputMethod == SlippageInputMethod.simPercents)
		{
			text2 = Class439.smethod_0(-435393536);
		}
		if (diffInputMethod == DiffInputMethod.dimCurrency)
		{
			text = Class439.smethod_0(-435391441);
		}
		if (diffInputMethod == DiffInputMethod.dimPercents)
		{
			text = Class439.smethod_0(-435393536);
		}
		string[] array = new string[23];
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
		array[0] = Enabled.ToString();
		array[1] = RecalcOffsets.ToString();
		array[2] = ((PairLabel != null) ? PairLabel.ToString() : string.Empty);
		array[3] = SymbolNameOn1;
		array[4] = SymbolNameOn2;
		array[5] = Lots1.ToString(Class439.smethod_0(-435410649));
		array[6] = Lots2.ToString(Class439.smethod_0(-435410649));
		array[7] = DiffToOpen.ToString(text);
		array[8] = DiffToClose.ToString(text);
		array[9] = SlippageOpen1.ToString(text2);
		array[10] = SlippageOpen2.ToString(text2);
		array[11] = MaxSpread1.ToString(Class439.smethod_0(-435409158));
		array[12] = MaxSpread2.ToString(Class439.smethod_0(-435409158));
		array[13] = MinSpread1.ToString(Class439.smethod_0(-435409158));
		array[14] = MinSpread2.ToString(Class439.smethod_0(-435409158));
		array[15] = Offset1.ToString(Class439.smethod_0(-435409158));
		array[16] = Offset2.ToString(Class439.smethod_0(-435409158));
		array[17] = CurrDiffSell1.ToString(text) + Class439.smethod_0(-435412735) + CurrDiffBuy1.ToString(text);
		array[18] = CurrDiffSell2.ToString(text) + Class439.smethod_0(-435412735) + CurrDiffBuy2.ToString(text);
		array[19] = MaxDiff1.ToString(text);
		array[20] = MaxDiff2.ToString(text);
		array[21] = CurrSpread1.ToString(text);
		array[22] = CurrSpread2.ToString(text);
		return array;
	}

	public void SaveToRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(AppKey);
		PropertyInfo[] properties = typeof(HedgePair).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object obj = propertyInfo.GetValue(this);
			if (propertyInfo.PropertyType == typeof(string) && obj == null)
			{
				obj = string.Empty;
			}
			registryKey.SetValue(propertyInfo.Name, obj);
		}
		lstOpenCloseEntry.SaveToRegistry(AppKey);
		lstOCLayers.SaveToRegistry(AppKey);
		sRecorder.method_0(AppKey + Class439.smethod_0(-435352429));
		orderMngOptSide1.SaveToRegistry(AppKey + Class439.smethod_0(-435352450));
		orderMngOptSide2.SaveToRegistry(AppKey + Class439.smethod_0(-435352486));
		spreadControl1.method_0(AppKey + Class439.smethod_0(-435352538));
		spreadControl2.method_0(AppKey + Class439.smethod_0(-435352568));
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(AppKey);
		PropertyInfo[] properties = typeof(HedgePair).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			try
			{
				object value = registryKey.GetValue(propertyInfo.Name);
				if (value == null && (propertyInfo.Name == Class439.smethod_0(-435352558) || propertyInfo.Name == Class439.smethod_0(-435351578)))
				{
					value = registryKey.GetValue(Class439.smethod_0(-435351605));
				}
				if (value == null && (propertyInfo.Name == Class439.smethod_0(-435351589) || propertyInfo.Name == Class439.smethod_0(-435351633)))
				{
					value = registryKey.GetValue(Class439.smethod_0(-435351632));
				}
				if (value == null && (propertyInfo.Name == Class439.smethod_0(-435366636) || propertyInfo.Name == Class439.smethod_0(-435366669)))
				{
					value = registryKey.GetValue(Class439.smethod_0(-435351680));
				}
				if (value == null && (propertyInfo.Name == Class439.smethod_0(-435366778) || propertyInfo.Name == Class439.smethod_0(-435366803)))
				{
					value = registryKey.GetValue(Class439.smethod_0(-435351701));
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
						propertyInfo.SetValue(this, double.Parse((string)value));
					}
					else if (propertyInfo.PropertyType == typeof(TimeSpan))
					{
						propertyInfo.SetValue(this, TimeSpan.Parse((string)value));
					}
					else if (propertyInfo.PropertyType == typeof(OpenMethod))
					{
						propertyInfo.SetValue(this, (OpenMethod)Enum.Parse(typeof(OpenMethod), (string)value));
					}
					else if (propertyInfo.PropertyType == typeof(CloseMethod))
					{
						propertyInfo.SetValue(this, (CloseMethod)Enum.Parse(typeof(CloseMethod), (string)value));
					}
					else if (propertyInfo.PropertyType == typeof(ProfitCalcMethod))
					{
						propertyInfo.SetValue(this, (ProfitCalcMethod)Enum.Parse(typeof(ProfitCalcMethod), (string)value));
					}
					else if (propertyInfo.PropertyType == typeof(DiffInputMethod))
					{
						propertyInfo.SetValue(this, (DiffInputMethod)Enum.Parse(typeof(DiffInputMethod), (string)value));
					}
					else if (propertyInfo.PropertyType == typeof(SlippageInputMethod))
					{
						propertyInfo.SetValue(this, (SlippageInputMethod)Enum.Parse(typeof(SlippageInputMethod), (string)value));
					}
					else
					{
						propertyInfo.SetValue(this, value);
					}
				}
			}
			catch (Exception)
			{
			}
		}
		lstOpenCloseEntry.LoadFromRegistry(AppKey);
		lstOCLayers.LoadFromRegistry(AppKey);
		sRecorder.method_2(AppKey + Class439.smethod_0(-435352429));
		orderMngOptSide1.LoadFromRegistry(AppKey + Class439.smethod_0(-435352450));
		orderMngOptSide2.LoadFromRegistry(AppKey + Class439.smethod_0(-435352486));
		spreadControl1.method_2(AppKey + Class439.smethod_0(-435352538));
		spreadControl2.method_2(AppKey + Class439.smethod_0(-435352568));
	}

	private void method_0(List<FXTick> list_0, out double double_0, out double double_1)
	{
		double num = 0.0;
		double num2 = 0.0;
		foreach (FXTick item in list_0)
		{
			num += item.Bid;
			num2 += item.Ask;
		}
		double_0 = num2 / (double)list_0.Count;
		double_1 = num / (double)list_0.Count;
	}

	private bool method_1(HybridHedgeCLStrategy hybridHedgeCLStrategy_0, List<FXTick> list_0, out double double_0, out double double_1, int int_0)
	{
		double_1 = 0.0;
		double_0 = 0.0;
		if (list_0.Count < 2)
		{
			return false;
		}
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		LastOffsetCalculationTime.AddMinutes(hybridHedgeCLStrategy_0.OffsetCalcPeriod);
		try
		{
			double num4 = (list_0.Last().TickDate - list_0.First().TickDate).TotalMilliseconds / (double)int_0;
			if (num4 == 0.0)
			{
				return false;
			}
			DateTime dateTime = list_0.First().TickDate;
			DateTime tickDate = list_0.Last().TickDate;
			DateTime dateTime2 = list_0.First().TickDate.AddMilliseconds(num4);
			double bid = list_0.First().Bid;
			double ask = list_0.First().Ask;
			int num5 = 0;
			double num6 = 0.0;
			double num7 = 0.0;
			while (dateTime2 <= tickDate)
			{
				num5 = 1;
				num6 = bid;
				num7 = ask;
				for (int i = 0; i < list_0.Count; i++)
				{
					if (!(list_0[i].TickDate < dateTime))
					{
						if (!(list_0[i].TickDate > dateTime2))
						{
							bid = list_0[i].Bid;
							ask = list_0[i].Ask;
							num5++;
							num6 += bid;
							num7 += ask;
						}
						break;
					}
				}
				num += num6 / (double)num5;
				num2 += num7 / (double)num5;
				num3++;
				dateTime = dateTime2;
				dateTime2 = dateTime2.AddMilliseconds(num4);
			}
			if (num3 == 0)
			{
				return false;
			}
			double_1 = num / (double)num3;
			double_0 = num2 / (double)num3;
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	private bool method_2(HybridHedgeCLStrategy hybridHedgeCLStrategy_0, List<FXTick> list_0, out double double_0, out double double_1, int int_0)
	{
		double_1 = 0.0;
		double_0 = 0.0;
		if (list_0.Count < 2)
		{
			return false;
		}
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		DateTime dateTime = LastOffsetCalculationTime.AddMinutes(hybridHedgeCLStrategy_0.OffsetCalcPeriod);
		try
		{
			double num4 = hybridHedgeCLStrategy_0.OffsetCalcInterval * 1000;
			DateTime dateTime2 = dateTime.AddMilliseconds(0.0 - num4);
			DateTime dateTime3 = dateTime;
			double num5 = num4 / (double)int_0;
			if (num5 < 1.0)
			{
				return false;
			}
			DateTime dateTime4 = dateTime2.AddMilliseconds(num5);
			double bid = list_0.First().Bid;
			double ask = list_0.First().Ask;
			int num6 = 0;
			while (dateTime4 <= dateTime3)
			{
				num6++;
				if (num6 <= 10000)
				{
					for (int i = 0; i < list_0.Count; i++)
					{
						if (!(list_0[i].TickDate < dateTime2))
						{
							if (!(list_0[i].TickDate > dateTime4))
							{
								bid = list_0[i].Bid;
								ask = list_0[i].Ask;
							}
							break;
						}
					}
					num += bid;
					num2 += ask;
					num3++;
					dateTime2 = dateTime4;
					dateTime4 = dateTime4.AddMilliseconds(num5);
					continue;
				}
				MessageBox.Show(Class439.smethod_0(-435351694) + list_0.First().TickDate.ToString(Class439.smethod_0(-435351752)) + Class439.smethod_0(-435351783) + list_0.Last().TickDate.ToString(Class439.smethod_0(-435351752)) + Class439.smethod_0(-435351840) + dateTime4.ToString(Class439.smethod_0(-435351752)) + Class439.smethod_0(-435351818) + num5);
				break;
			}
			if (num3 == 0)
			{
				return false;
			}
			double_1 = num / (double)num3;
			double_0 = num2 / (double)num3;
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	private void method_3(List<FXTick> list_0, out double double_0, out double double_1, DateTime dateTime_0, DateTime dateTime_1)
	{
		double num = 0.0;
		double num2 = 0.0;
		double_0 = 0.0;
		double_1 = 0.0;
		int num3 = 0;
		for (int i = 0; i < list_0.Count; i++)
		{
			if (!(list_0[i].TickDate < dateTime_0))
			{
				if (list_0[i].TickDate >= dateTime_1)
				{
					break;
				}
				num += list_0[i].Bid;
				num2 += list_0[i].Ask;
				num3++;
			}
		}
		if (num3 != 0)
		{
			double_0 = num2 / (double)num3;
			double_1 = num / (double)num3;
		}
	}

	public bool RecalculateOffsets(HybridHedgeCLStrategy strategy, int MinTicksNumber, int Digits, out string Message)
	{
		if (TicksFast.Count >= 2 && TicksSlow1.Count >= 2 && TicksSlow2.Count >= 2 && TicksSlow1.Count >= MinTicksNumber && TicksSlow2.Count >= MinTicksNumber && TicksFast.Count >= MinTicksNumber)
		{
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			double double_5 = 0.0;
			double double_6 = 0.0;
			if (strategy.OffsetUnits == 0)
			{
				if (!method_2(strategy, TicksFast, out double_, out double_2, strategy.OffsetCalcInterval) || !method_2(strategy, TicksSlow1, out double_3, out double_4, strategy.OffsetCalcInterval) || !method_2(strategy, TicksSlow2, out double_5, out double_6, strategy.OffsetCalcInterval))
				{
					Message = PairLabel + Class439.smethod_0(-435307924) + TicksFast.Count + Class439.smethod_0(-435351954) + TicksSlow1.Count + Class439.smethod_0(-435351990) + TicksSlow2.Count;
					TicksFast.Clear();
					TicksSlow1.Clear();
					TicksSlow2.Clear();
					LastOffsetCalculationTime = DateTime.Now;
					return false;
				}
			}
			else if (!method_2(strategy, TicksFast, out double_, out double_2, strategy.OffsetUnits) || !method_2(strategy, TicksSlow1, out double_3, out double_4, strategy.OffsetUnits) || !method_2(strategy, TicksSlow2, out double_5, out double_6, strategy.OffsetUnits))
			{
				Message = PairLabel + Class439.smethod_0(-435307924) + TicksFast.Count + Class439.smethod_0(-435351954) + TicksSlow1.Count + Class439.smethod_0(-435351990) + TicksSlow2.Count;
				TicksFast.Clear();
				TicksSlow1.Clear();
				TicksSlow2.Clear();
				return false;
			}
			Offset1 = (int)((double_2 - double_3 - (double_4 - double_)) / 2.0 / Math.Pow(10.0, -Digits));
			Offset2 = (int)((double_2 - double_5 - (double_6 - double_)) / 2.0 / Math.Pow(10.0, -Digits));
			if (Math.Abs(Offset1) >= 2147483647.0)
			{
				Message = PairLabel + Class439.smethod_0(-435326514) + Offset1 + Class439.smethod_0(-435367208) + TicksFast.Count + Class439.smethod_0(-435351954) + TicksSlow1.Count;
				TicksFast.Clear();
				TicksSlow1.Clear();
				TicksSlow2.Clear();
				LastOffsetCalculationTime = DateTime.Now;
				return false;
			}
			if (Math.Abs(Offset2) >= 2147483647.0)
			{
				Message = PairLabel + Class439.smethod_0(-435326514) + Offset1 + Class439.smethod_0(-435367208) + TicksFast.Count + Class439.smethod_0(-435351990) + TicksSlow1.Count;
				TicksFast.Clear();
				TicksSlow1.Clear();
				TicksSlow2.Clear();
				LastOffsetCalculationTime = DateTime.Now;
				return false;
			}
			Message = PairLabel + Class439.smethod_0(-435308032) + TicksFast.Count + Class439.smethod_0(-435351954) + TicksSlow1.Count + Class439.smethod_0(-435351990) + TicksSlow2.Count + Class439.smethod_0(-435307061) + Offset1.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435307054) + Offset1.ToString(Class439.smethod_0(-435409158));
			TicksFast.Clear();
			TicksSlow1.Clear();
			TicksSlow2.Clear();
			LastOffsetCalculationTime = DateTime.Now;
			return true;
		}
		Message = PairLabel + Class439.smethod_0(-435351846) + MinTicksNumber + Class439.smethod_0(-435367208) + TicksFast.Count + Class439.smethod_0(-435351954) + TicksSlow1.Count + Class439.smethod_0(-435351990) + TicksSlow2.Count;
		TicksSlow1.Clear();
		TicksSlow2.Clear();
		TicksFast.Clear();
		LastOffsetCalculationTime = DateTime.Now;
		return false;
	}

	public double GetLotRatio()
	{
		if (Lots1 == Lots2)
		{
			return 1.0;
		}
		return Lots1 / Lots2;
	}

	public static void EmulateSlippageAndExecTime(int diff, ref double res_slip, ref double res_time)
	{
		int maxValue = Math.Max((int)Math.Round((double)diff / 10.0), 2);
		double num = 0.00233;
		double num2 = 50.0;
		if (diff > 100 && diff < 500)
		{
			num = 0.0233;
			num2 = 20.0;
		}
		else if (diff < 100)
		{
			num = 0.175;
			num2 = 20.0;
		}
		res_slip = new Random(Guid.NewGuid().GetHashCode()).Next(1, maxValue);
		res_time = num * res_slip * res_slip + res_slip / num2;
		res_time = Math.Max(res_time, new Random(Guid.NewGuid().GetHashCode()).Next(100, 200));
	}

	public string GetStatHeader()
	{
		string text = Class439.smethod_0(-435386383) + sRecorder.Separator;
		if (sRecorder.IncludeBid1)
		{
			text = text + Class439.smethod_0(-435326721) + sRecorder.Separator;
		}
		if (sRecorder.IncludeBidVolume1)
		{
			text = text + Class439.smethod_0(-435326774) + sRecorder.Separator;
		}
		if (sRecorder.IncludeAsk1)
		{
			text = text + Class439.smethod_0(-435326757) + sRecorder.Separator;
		}
		if (sRecorder.IncludeAskVolume1)
		{
			text = text + Class439.smethod_0(-435326762) + sRecorder.Separator;
		}
		if (sRecorder.IncludeBid2)
		{
			text = text + Class439.smethod_0(-435326809) + sRecorder.Separator;
		}
		if (sRecorder.IncludeBidVolume2)
		{
			text = text + Class439.smethod_0(-435326798) + sRecorder.Separator;
		}
		if (sRecorder.IncludeAsk2)
		{
			text = text + Class439.smethod_0(-435326845) + sRecorder.Separator;
		}
		if (sRecorder.IncludeAskVolume2)
		{
			text = text + Class439.smethod_0(-435326818) + sRecorder.Separator;
		}
		if (sRecorder.IncludeOffset)
		{
			text = text + Class439.smethod_0(-435326865) + sRecorder.Separator;
		}
		if (sRecorder.IncludeCurrDiff1)
		{
			text = text + Class439.smethod_0(-435326856) + sRecorder.Separator;
		}
		if (sRecorder.IncludeCurrDiff2)
		{
			text = text + Class439.smethod_0(-435326860) + sRecorder.Separator;
		}
		return text;
	}

	public bool AddStatRecord(HybridHedgeCLStrategy strategy)
	{
		if (!sRecorder.Enabled)
		{
			return true;
		}
		try
		{
			if (sRecorder.Records.Count == 0)
			{
				sRecorder.FirstRecordTime = DateTime.Now;
				if (sRecorder.LastSaveTime == DateTime.MinValue)
				{
					sRecorder.LastSaveTime = DateTime.Now;
				}
			}
			GClass47 symbolByName = (strategy.FXSession1.QuotesSession as GInterface0).GetSymbolByName(SymbolNameOn1);
			GClass47 symbolByName2 = (strategy.FXSession2.QuotesSession as GInterface0).GetSymbolByName(SymbolNameOn2);
			string text = DateTime.Now.ToString(sRecorder.DateFormat) + sRecorder.Separator;
			if (symbolByName != null && sRecorder.IncludeBid1)
			{
				text = text + symbolByName.double_4.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + sRecorder.Separator;
			}
			if (symbolByName != null && sRecorder.IncludeBidVolume1)
			{
				text = text + symbolByName.double_6.ToString(Class439.smethod_0(-435391441)) + sRecorder.Separator;
			}
			if (symbolByName != null && sRecorder.IncludeAsk1)
			{
				text = text + symbolByName.double_5.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + sRecorder.Separator;
			}
			if (symbolByName != null && sRecorder.IncludeAskVolume1)
			{
				text = text + symbolByName.double_7.ToString(Class439.smethod_0(-435391441)) + sRecorder.Separator;
			}
			if (symbolByName2 != null && sRecorder.IncludeBid2)
			{
				text = text + symbolByName2.double_4.ToString(Class439.smethod_0(-435409133) + symbolByName2.NumDigits) + sRecorder.Separator;
			}
			if (symbolByName2 != null && sRecorder.IncludeBidVolume2)
			{
				text = text + symbolByName2.double_6.ToString(Class439.smethod_0(-435391441)) + sRecorder.Separator;
			}
			if (symbolByName2 != null && sRecorder.IncludeAsk2)
			{
				text = text + symbolByName2.double_5.ToString(Class439.smethod_0(-435409133) + symbolByName2.NumDigits) + sRecorder.Separator;
			}
			if (symbolByName2 != null && sRecorder.IncludeAskVolume2)
			{
				text = text + symbolByName2.double_7.ToString(Class439.smethod_0(-435391441)) + sRecorder.Separator;
			}
			if (sRecorder.IncludeOffset)
			{
				text = text + Offset1.ToString(Class439.smethod_0(-435391441)) + sRecorder.Separator;
			}
			if (sRecorder.IncludeCurrDiff1)
			{
				text = text + CurrDiffBuy1.ToString(Class439.smethod_0(-435401266)) + sRecorder.Separator + Class439.smethod_0(-435412735) + CurrDiffSell1.ToString(Class439.smethod_0(-435401266));
			}
			if (sRecorder.IncludeCurrDiff2)
			{
				text = text + CurrDiffBuy2.ToString(Class439.smethod_0(-435401266)) + sRecorder.Separator + Class439.smethod_0(-435412735) + CurrDiffSell2.ToString(Class439.smethod_0(-435401266));
			}
			text = text.Remove(text.Length - 1);
			sRecorder.LastRecordTime = DateTime.Now;
			sRecorder.Records.Add(text);
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	public double getRandomLot()
	{
		int minValue = (int)(minRandomLot * 100.0);
		int maxValue = (int)(maxRandomLot * 100.0);
		return Math.Round((double)random.Next(minValue, maxValue) / 100.0 / stepRandomLot) * stepRandomLot;
	}
}
