using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using FXCommonObjects;
using Microsoft.Win32;

namespace DAAS.Strategies.MultiHedge;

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

	public double MaxDiffLeft = -2147483647.0;

	public double MaxDiffRight = -2147483647.0;

	public int bestIndexLeft = -1;

	public int bestIndexRight = -1;

	public int maxIndexLeft = -1;

	public int maxIndexRight = -1;

	public DateTime LastTradeTime = DateTime.MinValue;

	public DateTime LastErrorTime = DateTime.MinValue;

	public int errorCounter1;

	public int errorCounter2;

	public object LockObject = new object();

	public volatile bool processingDeal;

	public double PointValue = 1E-05;

	public List<CombinationStatistics> lstCombinationStatistics = new List<CombinationStatistics>();

	public bool Enabled { get; set; }

	public string PairLabel { get; set; } = string.Empty;


	public string SymbolName1 { get; set; }

	public string SymbolName2 { get; set; }

	public int Digits { get; set; } = 5;


	public double DiffToOpen { get; set; }

	public double DiffToClose { get; set; }

	public double MaxDiffToOpen { get; set; }

	public double MaxDiffToClose { get; set; }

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

	[DefaultValue(false)]
	public bool VirtualMode1 { get; set; }

	[DefaultValue(false)]
	public bool VirtualMode2 { get; set; }

	[DefaultValue("")]
	public string ProfitCurrency { get; set; }

	public int ProfitableDealsNumber { get; set; }

	public bool CheckDirection { get; set; }

	public HedgePair()
	{
		MaxDealsAtTheSameTime = 1;
		TradeComission1 = 0.3;
		TradeComission2 = 0.3;
		VirtualMode1 = false;
		VirtualMode2 = false;
		Digits = 5;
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
		array[0] = Enabled.ToString();
		array[1] = RecalcOffsets.ToString();
		array[2] = ((PairLabel != null) ? PairLabel.ToString() : string.Empty);
		array[3] = SymbolName1;
		array[4] = SymbolName2;
		array[5] = Digits.ToString();
		array[6] = Lots1.ToString(Class439.smethod_0(-435410649));
		array[7] = Lots2.ToString(Class439.smethod_0(-435410649));
		array[8] = DiffToOpen.ToString(text);
		array[9] = DiffToClose.ToString(text);
		array[10] = SlippageOpen1.ToString(text2);
		array[11] = SlippageOpen2.ToString(text2);
		array[12] = MaxDiffLeft.ToString(text);
		array[13] = MaxDiffRight.ToString(text);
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

	public bool AddStatRecord(MultiHedgeStrategy strategy)
	{
		return true;
	}
}
