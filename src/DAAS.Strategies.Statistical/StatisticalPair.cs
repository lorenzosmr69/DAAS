using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using FXCommonObjects;
using RegistryUtilities;

namespace DAAS.Strategies.Statistical;

public class StatisticalPair : RegistrySaver
{
	private bool bool_0;

	private string string_0;

	private string string_1;

	private double double_0;

	private double double_1;

	private int int_0;

	private double double_2;

	private double double_3;

	private double double_4;

	private double double_5;

	private string string_2 = Class439.smethod_0(-435417848);

	private int int_1;

	private double double_6;

	private double double_7;

	private double double_8;

	private string string_3;

	private int int_2 = 50;

	private int int_3 = 20;

	private double double_9 = 2.0;

	private string string_4 = InitialDirection.Neutral.ToString();

	public double CurrCorrelation;

	public double MaxCorrelation;

	public double MinCorrelation = 1.0;

	public double CurrSpreadSlow1;

	public double CurrSpreadSlow2;

	public double CurrBid1;

	public double CurrAsk1;

	public double CurrBid2;

	public double CurrAsk2;

	public volatile bool ProcessingOrder1;

	public volatile bool ProcessingOrder2;

	public List<Tick> TicksSlow1;

	public List<Tick> TicksSlow2;

	public bool CloseAll;

	public string tempId1 = string.Empty;

	public string tempId2 = string.Empty;

	public DateTime lastTickReceiveTime1 = DateTime.MinValue;

	public DateTime lastTickReceiveTime2 = DateTime.MinValue;

	internal DateTime dateTime_0;

	public FixedSizeList spreads1 = new FixedSizeList();

	public FixedSizeList spreads2 = new FixedSizeList();

	public MT4HistIO history1 = new MT4HistIO();

	public MT4HistIO history2 = new MT4HistIO();

	public double[] gd_SpreadMA;

	public double[] gd_SpreadPlusSTD;

	public double[] gd_SpreadMinusSTD;

	public double[] gd_STD;

	public double[] gd_Spread;

	private DateTime dateTime_1 = DateTime.MinValue;

	private DateTime dateTime_2 = DateTime.MinValue;

	public string RealName1 = string.Empty;

	public string RealName2 = string.Empty;

	public bool NewBar1;

	public bool NewBar2;

	public double MaxBasketProfit;

	public double CurrBasketProfit;

	public double CurrBasketStop;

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

	public string Name1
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

	public string Name2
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

	public double StrongCorr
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

	public double MaxSpreadSlow1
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

	public double MaxSpreadSlow2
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

	public int CorrelationPeriod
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

	public int MAPeriod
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

	public double SpreadSTD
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

	public StatisticalPair(StatisticalPair srcPair)
	{
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo obj in properties)
		{
			object obj2 = obj.GetValue(srcPair);
			if (obj.PropertyType == typeof(string) && obj2 == null)
			{
				obj2 = string.Empty;
			}
			obj.SetValue(this, obj2);
		}
		TicksSlow1 = new List<Tick>();
		TicksSlow2 = new List<Tick>();
		CloseAll = false;
		spreads1.Capacity = 10;
		spreads2.Capacity = 10;
	}

	public StatisticalPair()
	{
		Enabled = true;
		Name1 = string.Empty;
		Name2 = string.Empty;
		Lots1 = 0.01;
		Lots2 = 0.01;
		Digits = 5;
		StopLoss = 50.0;
		TakeProfit = 300.0;
		MinProfit = 10.0;
		TrailingStep = 20.0;
		TrailingUnits = Class439.smethod_0(-435417848);
		OrderLifeTime = 0;
		StrongCorr = 0.8;
		MaxSpreadSlow1 = -1.0;
		MaxSpreadSlow2 = -1.0;
		CurrCorrelation = 0.0;
		MinCorrelation = 1.0;
		MaxCorrelation = 0.0;
		ProcessingOrder1 = false;
		ProcessingOrder2 = false;
		CurrSpreadSlow1 = 0.0;
		CurrSpreadSlow2 = 0.0;
		Comment = Class439.smethod_0(-435366914) + Guid.NewGuid().GetHashCode();
		TicksSlow1 = new List<Tick>();
		TicksSlow2 = new List<Tick>();
		CloseAll = false;
	}

	public string[] SplitInfo()
	{
		string[] array = new string[20];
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
		array[0] = Enabled.ToString();
		array[1] = Name1;
		array[2] = Name2;
		array[3] = Lots1.ToString(Class439.smethod_0(-435391441));
		array[4] = Lots2.ToString(Class439.smethod_0(-435391441));
		array[5] = Digits.ToString();
		array[6] = StopLoss.ToString(Class439.smethod_0(-435367051));
		array[7] = TakeProfit.ToString(Class439.smethod_0(-435367051));
		array[8] = MinProfit.ToString(Class439.smethod_0(-435367051));
		array[9] = TrailingStep.ToString(Class439.smethod_0(-435367051));
		array[10] = TrailingUnits;
		array[11] = OrderLifeTime.ToString();
		array[12] = StrongCorr.ToString(Class439.smethod_0(-435391441));
		array[13] = MaxSpreadSlow1.ToString(Class439.smethod_0(-435367051));
		array[14] = MaxSpreadSlow2.ToString(Class439.smethod_0(-435367051));
		array[15] = Comment;
		array[16] = initialSide;
		array[17] = CorrelationPeriod.ToString();
		array[18] = MAPeriod.ToString();
		array[19] = SpreadSTD.ToString(Class439.smethod_0(-435367051));
		return array;
	}

	public void ReadFromString(string line)
	{
		try
		{
			string[] array = line.Split(',');
			Name1 = array[0];
			Name2 = array[1];
			Lots1 = double.Parse(array[2]);
			Lots2 = double.Parse(array[3]);
			Digits = int.Parse(array[4]);
			StopLoss = double.Parse(array[5]);
			TakeProfit = double.Parse(array[6]);
			MinProfit = double.Parse(array[7]);
			TrailingStep = double.Parse(array[8]);
			TrailingUnits = array[9];
			OrderLifeTime = int.Parse(array[10]);
			StrongCorr = double.Parse(array[11]);
			MaxSpreadSlow1 = double.Parse(array[12]);
			MaxSpreadSlow2 = double.Parse(array[13]);
			Comment = array[14];
			CorrelationPeriod = int.Parse(array[15]);
			MAPeriod = int.Parse(array[16]);
			SpreadSTD = double.Parse(array[17]);
		}
		catch (Exception)
		{
			MessageBox.Show(Class439.smethod_0(-435367102) + line);
		}
	}

	public string GetDescription()
	{
		return Name1 + Class439.smethod_0(-435369519) + Name2 + Class439.smethod_0(-435323240) + Comment + Class439.smethod_0(-435406992);
	}

	public void InitArrays()
	{
		gd_SpreadMA = new double[CorrelationPeriod + 1];
		gd_SpreadPlusSTD = new double[CorrelationPeriod + 1];
		gd_SpreadMinusSTD = new double[CorrelationPeriod + 1];
		gd_STD = new double[CorrelationPeriod + 1];
		gd_Spread = new double[CorrelationPeriod + MAPeriod + 1];
		dateTime_1 = DateTime.MinValue;
		dateTime_2 = DateTime.MinValue;
	}

	private void method_3()
	{
		for (int num = CorrelationPeriod - 1; num > 0; num--)
		{
			gd_SpreadMA[num] = gd_SpreadMA[num - 1];
			gd_SpreadPlusSTD[num] = gd_SpreadPlusSTD[num - 1];
			gd_SpreadMinusSTD[num] = gd_SpreadMinusSTD[num - 1];
			gd_STD[num] = gd_STD[num - 1];
			gd_Spread[num] = gd_Spread[num - 1];
		}
	}

	public void DeinitArrays()
	{
		gd_SpreadMA = null;
		gd_SpreadPlusSTD = null;
		gd_SpreadMinusSTD = null;
		gd_STD = null;
		gd_Spread = null;
		dateTime_1 = DateTime.MinValue;
		dateTime_2 = DateTime.MinValue;
	}

	private int method_4()
	{
		if (history1.bars.Count >= CorrelationPeriod + MAPeriod && history2.bars.Count >= CorrelationPeriod + MAPeriod)
		{
			int num = 0;
			while (true)
			{
				if (num < CorrelationPeriod)
				{
					if (history1.bars[num].time == dateTime_2)
					{
						break;
					}
					num++;
					continue;
				}
				return CorrelationPeriod;
			}
			return num;
		}
		return 0;
	}

	public void CalcIndicators()
	{
		try
		{
			if (history1.bars.Count >= CorrelationPeriod + MAPeriod + 1 && history2.bars.Count >= CorrelationPeriod + MAPeriod + 1 && history1.bars[0].time.Hour == history2.bars[0].time.Hour)
			{
				if (history1.bars[0].time.Hour != dateTime_2.Hour && history2.bars[0].time.Hour != dateTime_2.Hour && dateTime_2 != DateTime.MinValue)
				{
					method_3();
				}
				int num = method_4();
				for (int i = 0; i <= num + MAPeriod; i++)
				{
					gd_Spread[i] = history1.bars[i].close - history2.bars[i].close;
				}
				for (int i = 0; i <= num; i++)
				{
					gd_SpreadMA[i] = GClass9.smethod_1(i, MAPeriod, gd_Spread);
				}
				for (int i = 0; i <= num; i++)
				{
					gd_STD[i] = GClass9.smethod_0(i, gd_Spread, gd_SpreadMA, MAPeriod);
					gd_SpreadPlusSTD[i] = gd_SpreadMA[i] + SpreadSTD * gd_STD[i];
					gd_SpreadMinusSTD[i] = gd_SpreadMA[i] - SpreadSTD * gd_STD[i];
				}
				dateTime_2 = history1.bars[0].time;
			}
		}
		catch (Exception)
		{
		}
	}

	public bool CheckForArfitrage(ref string message, ref ordSide side1, ref ordSide side2)
	{
		if (NewBar1 && NewBar2)
		{
			NewBar1 = false;
			NewBar2 = false;
			CalcIndicators();
			CurrCorrelation = CalcCorellation();
			double num = gd_Spread[1];
			double num2 = gd_Spread[2];
			double num3 = gd_SpreadPlusSTD[1];
			double num4 = gd_SpreadPlusSTD[2];
			double num5 = gd_SpreadMinusSTD[1];
			double num6 = gd_SpreadMinusSTD[2];
			bool flag = false;
			if (CurrCorrelation != double.MinValue && CurrCorrelation >= StrongCorr)
			{
				flag = true;
			}
			if (CurrCorrelation < MinCorrelation)
			{
				MinCorrelation = CurrCorrelation;
			}
			if (CurrCorrelation > MaxCorrelation)
			{
				MaxCorrelation = CurrCorrelation;
			}
			if (num2 < num4 && num > num3 && flag)
			{
				side1 = ordSide.SELL;
				side2 = ordSide.BUY;
				message = Class439.smethod_0(-435320035) + CurrCorrelation.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320090) + num2.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320126) + num4.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320152) + num.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320136) + num3.ToString(Class439.smethod_0(-435391441));
				return true;
			}
			if (num2 > num6 && num < num5 && flag)
			{
				side1 = ordSide.BUY;
				side2 = ordSide.SELL;
				message = Class439.smethod_0(-435320035) + CurrCorrelation.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320090) + num2.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320186) + num6.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320152) + num.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320211) + num5.ToString(Class439.smethod_0(-435391441));
				return true;
			}
			message = Class439.smethod_0(-435373624) + Name1 + Class439.smethod_0(-435369519) + Name2 + Class439.smethod_0(-435320248) + CurrCorrelation.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320279) + num.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320267) + num2.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320211) + num5.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320186) + num6.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320315) + num3.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435320126) + num4.ToString(Class439.smethod_0(-435391441));
			return false;
		}
		return false;
	}

	public double CalcCorellation()
	{
		if (history1.bars.Count >= CorrelationPeriod && history2.bars.Count >= CorrelationPeriod)
		{
			try
			{
				double num = 0.0;
				double num2 = 0.0;
				for (int i = 1; i <= CorrelationPeriod; i++)
				{
					num += history1.bars[i].close;
					num2 += history2.bars[i].close;
				}
				num /= (double)CorrelationPeriod;
				num2 /= (double)CorrelationPeriod;
				if (num != 0.0 && num2 != 0.0)
				{
					double num3 = 0.0;
					double num4 = 0.0;
					double num5 = 0.0;
					for (int j = 0; j < CorrelationPeriod; j++)
					{
						num3 += (history1.bars[j].close - num) * (history2.bars[j].close - num2);
						num4 += Math.Pow(history1.bars[j].close - num, 2.0);
						num5 += Math.Pow(history2.bars[j].close - num2, 2.0);
					}
					num4 = Math.Sqrt(num4);
					num5 = Math.Sqrt(num5);
					if (num4 * num5 == 0.0)
					{
						return double.MinValue;
					}
					double value = num3 / (num4 * num5);
					return CurrCorrelation = Math.Round(value, 2);
				}
				return double.MinValue;
			}
			catch (Exception)
			{
			}
			return double.MinValue;
		}
		return double.MinValue;
	}
}
