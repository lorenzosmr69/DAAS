using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using FXCommonObjects;

namespace DAAS.Strategies.MultiHedge;

public class CombinationStatistics
{
	private double double_0;

	public double MaxDiff1 = -2147483647.0;

	public double MaxDiff2 = -2147483647.0;

	public double CurrDiff1;

	public double CurrDiff2;

	public double CurrSpread1;

	public double CurrSpread2;

	public List<FXTick> Ticks1 = new List<FXTick>();

	public List<FXTick> Ticks2 = new List<FXTick>();

	public bool Recalculating;

	public FixedSizeList spreads1 = new FixedSizeList();

	public FixedSizeList spreads2 = new FixedSizeList();

	public double OffsetDeviation;

	public DateTime LastOffsetCalculationTime = DateTime.Now;

	public bool offsetsRecalculated;

	public double Offset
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

	public CombinationStatistics()
	{
		spreads1.Capacity = 10;
		spreads2.Capacity = 10;
	}

	private bool method_0(MultiHedgeStrategy multiHedgeStrategy_0, List<FXTick> list_0, out double double_1, out double double_2, int int_0)
	{
		double_2 = 0.0;
		double_1 = 0.0;
		if (list_0.Count < 2)
		{
			return false;
		}
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		DateTime dateTime = LastOffsetCalculationTime.AddMinutes(multiHedgeStrategy_0.OffsetCalcPeriod);
		try
		{
			double num4 = multiHedgeStrategy_0.OffsetCalcInterval * 1000;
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
			double_2 = num / (double)num3;
			double_1 = num2 / (double)num3;
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	public bool RecalculateOffsets(MultiHedgeStrategy strategy, int MinTicksNumber, int Digits, out string Message)
	{
		if (Ticks1.Count >= 2 && Ticks2.Count >= 2 && Ticks1.Count >= MinTicksNumber && Ticks2.Count >= MinTicksNumber)
		{
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			if (strategy.OffsetUnits == 0)
			{
				if (!method_0(strategy, Ticks1, out double_, out double_2, strategy.OffsetCalcInterval) || !method_0(strategy, Ticks2, out double_3, out double_4, strategy.OffsetCalcInterval))
				{
					Message = Class439.smethod_0(-435351978) + Ticks1.Count + Class439.smethod_0(-435351990) + Ticks2.Count;
					Ticks1.Clear();
					Ticks2.Clear();
					LastOffsetCalculationTime = DateTime.Now;
					return false;
				}
			}
			else if (!method_0(strategy, Ticks1, out double_, out double_2, strategy.OffsetUnits) || !method_0(strategy, Ticks2, out double_3, out double_4, strategy.OffsetUnits))
			{
				Message = Class439.smethod_0(-435351978) + Ticks1.Count + Class439.smethod_0(-435351990) + Ticks2.Count;
				Ticks1.Clear();
				Ticks2.Clear();
				return false;
			}
			Offset = (int)((double_2 - double_3 - (double_4 - double_)) / 2.0 / Math.Pow(10.0, -Digits));
			if (Math.Abs(Offset) >= 2147483647.0)
			{
				Message = Class439.smethod_0(-435326514) + Offset + Class439.smethod_0(-435351954) + Ticks1.Count + Class439.smethod_0(-435351990) + Ticks2.Count;
				Ticks1.Clear();
				Ticks2.Clear();
				LastOffsetCalculationTime = DateTime.Now;
				return false;
			}
			Message = Class439.smethod_0(-435326542) + Ticks1.Count + Class439.smethod_0(-435351990) + Ticks2.Count + Class439.smethod_0(-435326599) + double_2.ToString(Class439.smethod_0(-435409133) + Digits) + Class439.smethod_0(-435326644) + double_.ToString(Class439.smethod_0(-435409133) + Digits) + Class439.smethod_0(-435326637) + double_4.ToString(Class439.smethod_0(-435409133) + Digits) + Class439.smethod_0(-435326682) + double_3.ToString(Class439.smethod_0(-435409133) + Digits) + Class439.smethod_0(-435326667) + (double_2 - double_3).ToString(Class439.smethod_0(-435409133) + Digits) + Class439.smethod_0(-435326715) + (double_4 - double_).ToString(Class439.smethod_0(-435409133) + Digits) + Class439.smethod_0(-435326699) + Offset.ToString(Class439.smethod_0(-435409158));
			Ticks1.Clear();
			Ticks2.Clear();
			LastOffsetCalculationTime = DateTime.Now;
			return true;
		}
		Message = Class439.smethod_0(-435351846) + MinTicksNumber + Class439.smethod_0(-435351954) + Ticks1.Count + Class439.smethod_0(-435351990) + Ticks2.Count;
		Ticks1.Clear();
		Ticks2.Clear();
		LastOffsetCalculationTime = DateTime.Now;
		return false;
	}
}
