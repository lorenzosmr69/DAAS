using System;
using System.Globalization;
using System.Threading;
using DAAS.Strategies;
using DAAS.Strategies.HybridHedge;
using FXCommonObjects;
using Newtonsoft.Json;

public sealed class GClass78
{
	private sealed class Class534
	{
		public GClass78 gclass78_0;

		public HybridHedgeStrategy hybridHedgeStrategy_0;

		public double double_0;

		public double double_1;

		public bool bool_0;

		public double double_2;

		public double double_3;

		public int int_0;

		internal void method_0()
		{
			try
			{
				gclass78_0.method_19(hybridHedgeStrategy_0, double_0, double_1, int_0, bool_0, double_2, double_3);
			}
			catch
			{
			}
			gclass78_0.hedgePair_0.processingDeal = false;
		}
	}

	private sealed class Class535
	{
		public GClass78 gclass78_0;

		public HybridHedgeStrategy hybridHedgeStrategy_0;

		public int int_0;

		internal void method_0()
		{
			try
			{
				gclass78_0.method_16(hybridHedgeStrategy_0, int_0);
			}
			catch
			{
			}
			gclass78_0.hedgePair_0.processingDeal = false;
		}
	}

	public string string_0 = string.Empty;

	public int int_0;

	public string string_1;

	public string string_2;

	public string string_3;

	public string string_4;

	public string string_5;

	public string string_6;

	public double double_0;

	public double double_1;

	public string string_7;

	public string string_8;

	public DateTime dateTime_0;

	public DateTime dateTime_1;

	public double double_2;

	public double double_3;

	public double double_4;

	public double double_5;

	public int int_1;

	public int int_2;

	public double double_6;

	public double double_7;

	public DateTime dateTime_2;

	public DateTime dateTime_3;

	public string string_9;

	public string string_10;

	public double double_8;

	public double double_9;

	public double double_10;

	public double double_11;

	public int int_3;

	public int int_4;

	public double double_12;

	public double double_13;

	public double double_14;

	public double double_15;

	public double double_16;

	public string string_11;

	public double double_17;

	public double double_18;

	public double double_19;

	public double double_20;

	public double double_21;

	public DealStatus dealStatus_0;

	public HedgePair hedgePair_0;

	public FXOrder fxorder_0;

	public FXOrder fxorder_1;

	public FXOrder fxorder_2;

	public FXOrder fxorder_3;

	public FXSession fxsession_0;

	public FXSession fxsession_1;

	public string string_12;

	public double double_22;

	public double double_23;

	public bool bool_0;

	public DateTime dateTime_4 = DateTime.Now;

	public bool bool_1;

	public DateTime dateTime_5 = DateTime.MinValue;

	public double double_24;

	public double double_25;

	public double double_26;

	public double double_27;

	public bool bool_2;

	public bool bool_3;

	public int int_5 = 1;

	public GClass78(HedgePair hedgePair_1)
	{
		hedgePair_0 = hedgePair_1;
		fxsession_0 = null;
		fxsession_1 = null;
		fxorder_0 = null;
		fxorder_1 = null;
		fxorder_2 = null;
		fxorder_3 = null;
		dealStatus_0 = DealStatus.PENDING_DEAL;
		string_11 = string.Empty;
		double_14 = 0.0;
		double_16 = 0.0;
		method_0(hedgePair_1.PairLabel);
		double_22 = 0.0;
		double_23 = 0.0;
		bool_0 = false;
		dateTime_4 = DateTime.Now;
		int_5 = 1;
	}

	public GClass78()
	{
		fxorder_1 = null;
		fxsession_0 = null;
		fxsession_1 = null;
		fxorder_2 = null;
		fxorder_3 = null;
		dealStatus_0 = DealStatus.PENDING_DEAL;
		string_11 = string.Empty;
		double_14 = 0.0;
		double_16 = 0.0;
		double_22 = 0.0;
		double_23 = 0.0;
		bool_0 = false;
		dateTime_4 = DateTime.Now;
		int_5 = 1;
	}

	public GClass78(GClass78 gclass78_0)
	{
		string_0 = gclass78_0.string_0;
		int_0 = gclass78_0.int_0;
		string_1 = gclass78_0.string_1;
		string_2 = gclass78_0.string_2;
		fxsession_0 = gclass78_0.fxsession_0;
		fxsession_1 = gclass78_0.fxsession_1;
		string_3 = gclass78_0.string_3;
		string_4 = gclass78_0.string_4;
		string_5 = gclass78_0.string_5;
		string_6 = gclass78_0.string_6;
		double_0 = gclass78_0.double_0;
		double_1 = gclass78_0.double_1;
		string_7 = gclass78_0.string_7;
		string_8 = gclass78_0.string_8;
		dateTime_0 = gclass78_0.dateTime_0;
		dateTime_1 = gclass78_0.dateTime_1;
		double_2 = gclass78_0.double_2;
		double_3 = gclass78_0.double_3;
		double_4 = gclass78_0.double_4;
		double_5 = gclass78_0.double_5;
		int_1 = gclass78_0.int_1;
		int_2 = gclass78_0.int_2;
		double_6 = gclass78_0.double_6;
		double_7 = gclass78_0.double_7;
		dateTime_2 = gclass78_0.dateTime_2;
		dateTime_3 = gclass78_0.dateTime_3;
		string_9 = gclass78_0.string_9;
		string_10 = gclass78_0.string_10;
		double_8 = gclass78_0.double_8;
		double_9 = gclass78_0.double_9;
		double_10 = gclass78_0.double_10;
		double_11 = gclass78_0.double_11;
		int_3 = gclass78_0.int_3;
		int_4 = gclass78_0.int_4;
		double_12 = gclass78_0.double_12;
		double_13 = gclass78_0.double_13;
		double_14 = gclass78_0.double_14;
		double_16 = gclass78_0.double_16;
		double_18 = gclass78_0.double_18;
		double_19 = gclass78_0.double_19;
		double_20 = gclass78_0.double_20;
		double_21 = gclass78_0.double_21;
		dealStatus_0 = gclass78_0.dealStatus_0;
		hedgePair_0 = gclass78_0.hedgePair_0;
		if (gclass78_0.fxorder_0 != null)
		{
			fxorder_0 = new FXOrder(gclass78_0.fxorder_0);
		}
		else
		{
			fxorder_0 = null;
		}
		if (gclass78_0.fxorder_1 != null)
		{
			fxorder_1 = new FXOrder(gclass78_0.fxorder_1);
		}
		else
		{
			gclass78_0.fxorder_1 = null;
		}
		if (gclass78_0.fxorder_2 != null)
		{
			fxorder_2 = new FXOrder(gclass78_0.fxorder_2);
		}
		else
		{
			fxorder_2 = null;
		}
		if (gclass78_0.fxorder_3 != null)
		{
			fxorder_3 = new FXOrder(gclass78_0.fxorder_3);
		}
		else
		{
			fxorder_3 = null;
		}
		string_12 = gclass78_0.string_12 + Class439.smethod_0(-435352104);
		double_22 = 0.0;
		double_23 = 0.0;
		bool_0 = false;
		dateTime_4 = DateTime.Now;
		int_5 = 1;
	}

	private void method_0(string string_13)
	{
		Random random = new Random((int)DateTime.Now.Ticks);
		string_12 = string_13 + Class439.smethod_0(-435413699) + DateTime.Now.Ticks + Class439.smethod_0(-435413699) + random.Next(1, 10000);
	}

	public bool method_1(HybridHedgeStrategy hybridHedgeStrategy_0)
	{
		if (fxorder_0 != null && fxorder_1 == null && hybridHedgeStrategy_0.openMethod == OpenMethod.TRAIL_1LEG)
		{
			return false;
		}
		if (fxorder_1 != null && fxorder_0 == null && hybridHedgeStrategy_0.openMethod == OpenMethod.TRAIL_2LEG)
		{
			return false;
		}
		if (fxorder_0 != null && fxorder_0.Status == ordStatus.FILLED && fxorder_1 == null && fxorder_3 == null && fxorder_2 == null)
		{
			return true;
		}
		if (fxorder_1 != null && fxorder_1.Status == ordStatus.FILLED && fxorder_0 == null && fxorder_2 == null && fxorder_3 == null)
		{
			return true;
		}
		if (fxorder_2 != null && fxorder_3 == null && hybridHedgeStrategy_0.closeMethod == CloseMethod.TRAIL_2LEG)
		{
			return false;
		}
		if (fxorder_3 != null && fxorder_2 == null && hybridHedgeStrategy_0.closeMethod == CloseMethod.TRAIL_1LEG)
		{
			return false;
		}
		if (fxorder_2 != null && fxorder_2.Status == ordStatus.FILLED && fxorder_1 != null && fxorder_3 == null)
		{
			return true;
		}
		if (fxorder_3 != null && fxorder_3.Status == ordStatus.FILLED && fxorder_0 != null && fxorder_2 == null)
		{
			return true;
		}
		return false;
	}

	public bool method_2()
	{
		if (fxorder_0 != null && fxorder_0.Status == ordStatus.FILLED && fxorder_2 != null && fxorder_2.Status == ordStatus.FILLED && fxorder_1 == null)
		{
			return true;
		}
		if (fxorder_1 != null && fxorder_1.Status == ordStatus.FILLED && fxorder_3 != null && fxorder_3.Status == ordStatus.FILLED && fxorder_0 == null)
		{
			return true;
		}
		if (fxorder_0 != null && fxorder_0.Status == ordStatus.FILLED && fxorder_2 != null && fxorder_2.Status == ordStatus.FILLED && fxorder_1 != null && fxorder_1.Status == ordStatus.FILLED && fxorder_3 != null && fxorder_3.Status == ordStatus.FILLED)
		{
			return true;
		}
		return false;
	}

	public bool method_3()
	{
		if (fxorder_0 != null && fxorder_0.Status == ordStatus.PENDING)
		{
			return true;
		}
		if (fxorder_1 != null && fxorder_1.Status == ordStatus.PENDING)
		{
			return true;
		}
		if (fxorder_2 != null && fxorder_2.Status == ordStatus.PENDING)
		{
			return true;
		}
		if (fxorder_3 != null && fxorder_3.Status == ordStatus.PENDING)
		{
			return true;
		}
		return false;
	}

	public bool method_4()
	{
		if ((fxorder_0 != null && fxorder_0.Status == ordStatus.PENDING) || (fxorder_1 != null && fxorder_1.Status == ordStatus.PENDING))
		{
			return true;
		}
		return false;
	}

	public bool method_5()
	{
		if ((fxorder_2 != null && fxorder_2.Status == ordStatus.PENDING) || (fxorder_3 != null && fxorder_3.Status == ordStatus.PENDING))
		{
			return true;
		}
		return false;
	}

	public void method_6(HybridHedgeStrategy hybridHedgeStrategy_0)
	{
		GClass47 symbolByName = (fxsession_0.QuotesSession as GInterface0).GetSymbolByName(string_7);
		GClass47 symbolByName2 = (fxsession_1.QuotesSession as GInterface0).GetSymbolByName(string_8);
		if (symbolByName != null && symbolByName2 != null)
		{
			double num = Math.Min(symbolByName.double_1, symbolByName2.double_1);
			double num2 = ((string_5 == Class439.smethod_0(-435416937)) ? double_2 : double_3);
			double num3 = ((string_5 == Class439.smethod_0(-435416935)) ? double_2 : double_3);
			double_14 = (int)((num2 - num3) / num);
			if (hedgePair_0 != null && hedgePair_0.diffInputMethod == DiffInputMethod.dimPercents)
			{
				double_14 = 100.0 * (num2 - num3) / Math.Max(num2, num3);
			}
			double num4 = ((string_5 == Class439.smethod_0(-435416937)) ? double_9 : double_8);
			double num5 = ((string_5 == Class439.smethod_0(-435416935)) ? double_9 : double_8);
			double_15 = (int)((num4 - num5) / num);
			if (hedgePair_0 != null && hedgePair_0.diffInputMethod == DiffInputMethod.dimPercents)
			{
				double_15 = 100.0 * (num4 - num5) / Math.Max(num4, num5);
			}
		}
	}

	public void method_7(HybridHedgeStrategy hybridHedgeStrategy_0)
	{
		double_17 = 0.0;
		double num = 0.0;
		double num2 = 0.0;
		GClass47 symbolByName = (fxsession_0.QuotesSession as GInterface0).GetSymbolByName(string_7);
		GClass47 symbolByName2 = (fxsession_1.QuotesSession as GInterface0).GetSymbolByName(string_8);
		if (symbolByName == null || symbolByName2 == null)
		{
			return;
		}
		double num3 = Math.Min(symbolByName.double_1, symbolByName2.double_1);
		if (dealStatus_0 != DealStatus.CLOSED_DEAL && dealStatus_0 != DealStatus.OPENED_DEAL)
		{
			return;
		}
		double num4 = 0.0;
		num4 = ((fxorder_2 != null && fxorder_2.Status == ordStatus.FILLED) ? fxorder_2.FillPrice : ((!(string_5 == Class439.smethod_0(-435416935))) ? symbolByName.double_5 : symbolByName.double_4));
		if (fxorder_3 != null && fxorder_3.Status == ordStatus.FILLED)
		{
			double_9 = fxorder_3.FillPrice;
		}
		else if (string_6 == Class439.smethod_0(-435416935))
		{
			double_9 = symbolByName2.double_4;
		}
		else
		{
			double_9 = symbolByName2.double_5;
		}
		if (hedgePair_0.profitCalcMethod == ProfitCalcMethod.pcmPoints)
		{
			try
			{
				if (string_5 == Class439.smethod_0(-435416935))
				{
					if (fxorder_0 != null)
					{
						num += Math.Round((num4 - fxorder_0.FillPrice) / num3, 0);
					}
					if (fxorder_1 != null)
					{
						num2 += Math.Round((fxorder_1.FillPrice - double_9) / num3, 0);
					}
				}
				else
				{
					if (fxorder_1 != null)
					{
						num2 += Math.Round((double_9 - fxorder_1.FillPrice) / num3, 0);
					}
					if (fxorder_0 != null)
					{
						num += Math.Round((fxorder_0.FillPrice - num4) / num3, 0);
					}
				}
				if (!bool_2 && hedgePair_0.VirtualMode1)
				{
					num = 0.0;
				}
				if (!bool_3 && hedgePair_0.VirtualMode2)
				{
					num2 = 0.0;
				}
				double_17 = num + num2 - 2.0 * hedgePair_0.TradeComission1 - 2.0 * hedgePair_0.TradeComission2;
			}
			catch (Exception)
			{
				double_17 = 0.0;
				num = 0.0;
				num2 = 0.0;
			}
			string_11 = double_17.ToString(Class439.smethod_0(-435420124));
		}
		if (hedgePair_0.profitCalcMethod == ProfitCalcMethod.pcmCurrency)
		{
			try
			{
				double num5 = ((fxorder_0 != null) ? ((num4 + fxorder_0.FillPrice) * fxorder_0.Volume * hedgePair_0.TradeComission1 / 100.0) : 0.0);
				double num6 = ((fxorder_1 != null) ? ((double_9 + fxorder_1.FillPrice) * fxorder_1.Volume * hedgePair_0.TradeComission2 / 100.0) : 0.0);
				if (string_5 == Class439.smethod_0(-435416935))
				{
					if (fxorder_0 != null)
					{
						num += (num4 - fxorder_0.FillPrice) * fxorder_0.Volume;
					}
					if (fxorder_1 != null)
					{
						num2 += (fxorder_1.FillPrice - double_9) * fxorder_1.Volume;
					}
				}
				else
				{
					if (fxorder_1 != null)
					{
						num2 += (double_9 - fxorder_1.FillPrice) * fxorder_1.Volume;
					}
					if (fxorder_0 != null)
					{
						num += (fxorder_0.FillPrice - num4) * fxorder_0.Volume;
					}
				}
				if (!bool_2 && hedgePair_0.VirtualMode1)
				{
					num = 0.0;
				}
				if (!bool_3 && hedgePair_0.VirtualMode2)
				{
					num2 = 0.0;
				}
				double_17 = num + num2 - num5 - num6;
				string text = symbolByName.Name.Replace(Class439.smethod_0(-435405027), string.Empty).Replace(Class439.smethod_0(-435413699), string.Empty).Replace(Class439.smethod_0(-435412735), string.Empty)
					.Replace(Class439.smethod_0(-435380371), string.Empty);
				string text2 = symbolByName2.Name.Replace(Class439.smethod_0(-435405027), string.Empty).Replace(Class439.smethod_0(-435413699), string.Empty).Replace(Class439.smethod_0(-435412735), string.Empty)
					.Replace(Class439.smethod_0(-435380371), string.Empty);
				string text3 = ((text.Length < text2.Length) ? text : text2).Substring(3);
				if (hedgePair_0.ProfitCurrency != string.Empty)
				{
					text3 = hedgePair_0.ProfitCurrency;
				}
				string_11 = double_17.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435356964) + text3;
			}
			catch (Exception)
			{
			}
		}
		if (double_17 > 0.0)
		{
			hedgePair_0.ProfitableDealsNumber++;
		}
		else if (double_17 < 0.0)
		{
			hedgePair_0.ProfitableDealsNumber--;
		}
	}

	public string method_8()
	{
		return string_1 + Class439.smethod_0(-435414108) + string_2 + Class439.smethod_0(-435414108) + string_7 + Class439.smethod_0(-435414108) + string_8 + Class439.smethod_0(-435414108) + string_5 + Class439.smethod_0(-435414108) + string_6 + Class439.smethod_0(-435414108) + double_0.ToString(Class439.smethod_0(-435393634)) + Class439.smethod_0(-435414108) + double_1.ToString(Class439.smethod_0(-435393634)) + Class439.smethod_0(-435414108) + dateTime_0.ToString(Class439.smethod_0(-435352111)) + Class439.smethod_0(-435414108) + dateTime_1.ToString(Class439.smethod_0(-435352111)) + Class439.smethod_0(-435414108) + string_3 + Class439.smethod_0(-435414108) + string_4 + Class439.smethod_0(-435414108) + double_2.ToString(Class439.smethod_0(-435352141)) + Class439.smethod_0(-435414108) + double_3.ToString(Class439.smethod_0(-435352141)) + Class439.smethod_0(-435414108) + int_1 + Class439.smethod_0(-435414108) + int_2 + Class439.smethod_0(-435414108) + double_4.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435414108) + double_5.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435414108) + dateTime_2.ToString(Class439.smethod_0(-435352111)) + Class439.smethod_0(-435414108) + dateTime_3.ToString(Class439.smethod_0(-435352111)) + Class439.smethod_0(-435414108) + string_9 + Class439.smethod_0(-435414108) + string_10 + Class439.smethod_0(-435414108) + double_8.ToString(Class439.smethod_0(-435352141)) + Class439.smethod_0(-435414108) + double_9.ToString(Class439.smethod_0(-435352141)) + Class439.smethod_0(-435414108) + int_3 + Class439.smethod_0(-435414108) + int_4 + Class439.smethod_0(-435414108) + double_10.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435414108) + double_11.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435414108) + string_11 + Class439.smethod_0(-435414108) + hedgePair_0.PairLabel + Class439.smethod_0(-435414108) + double_14.ToString(Class439.smethod_0(-435401266)) + Class439.smethod_0(-435414108) + string_12 + Class439.smethod_0(-435414108) + int_5 + Class439.smethod_0(-435414108) + double_24 + Class439.smethod_0(-435414108) + double_25 + Class439.smethod_0(-435414108) + bool_2 + Class439.smethod_0(-435414108) + bool_3 + Class439.smethod_0(-435414108) + double_16.ToString(Class439.smethod_0(-435409158));
	}

	public string method_9()
	{
		string text = Class439.smethod_0(-435352183);
		return JsonConvert.SerializeObject(new Class155<string, string, string, string, string, string, string, string, string, string, string, string, string, int, int, string, string, string, string, string, string, string, string, string, string, string>(string_12, string_1, string_2, string_7, string_8, string_5, string_6, double_0.ToString(Class439.smethod_0(-435393634)), double_1.ToString(Class439.smethod_0(-435393634)), dateTime_0.ToString(text), dateTime_1.ToString(text), double_2.ToString(Class439.smethod_0(-435410649)), double_3.ToString(Class439.smethod_0(-435410649)), int_1, int_2, double_4.ToString(Class439.smethod_0(-435409158)), double_5.ToString(Class439.smethod_0(-435409158)), dateTime_2.ToString(text), dateTime_3.ToString(text), double_8.ToString(Class439.smethod_0(-435410649)), double_9.ToString(Class439.smethod_0(-435410649)), int_3.ToString(), int_4.ToString(), double_10.ToString(Class439.smethod_0(-435409158)), double_11.ToString(Class439.smethod_0(-435409158)), string_11));
	}

	public void method_10(string[] string_13)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string format = Class439.smethod_0(-435352169);
		string format2 = Class439.smethod_0(-435352111);
		string_1 = string_13[0];
		string_2 = string_13[1];
		string_7 = string_13[2];
		string_8 = string_13[3];
		string_5 = string_13[4];
		string_6 = string_13[5];
		if (string_13[6] != string.Empty)
		{
			double_0 = double.Parse(string_13[6]);
		}
		if (string_13[7] != string.Empty)
		{
			double_1 = double.Parse(string_13[7]);
		}
		if (string_13[8] != string.Empty)
		{
			if (string_13[8].Length == 12)
			{
				dateTime_0 = DateTime.ParseExact(string_13[8], format, invariantCulture);
			}
			else
			{
				dateTime_0 = DateTime.ParseExact(string_13[8], format2, invariantCulture);
			}
		}
		if (string_13[9] != string.Empty)
		{
			if (string_13[9].Length == 12)
			{
				dateTime_1 = DateTime.ParseExact(string_13[9], format, invariantCulture);
			}
			else
			{
				dateTime_1 = DateTime.ParseExact(string_13[9], format2, invariantCulture);
			}
		}
		string_3 = string_13[10];
		string_4 = string_13[11];
		if (string_13[12] != string.Empty)
		{
			double_2 = double.Parse(string_13[12]);
		}
		if (string_13[13] != string.Empty)
		{
			double_3 = double.Parse(string_13[13]);
		}
		if (string_13[14] != string.Empty)
		{
			int_1 = int.Parse(string_13[14]);
		}
		if (string_13[15] != string.Empty)
		{
			int_2 = int.Parse(string_13[15]);
		}
		if (string_13[16] != string.Empty)
		{
			double_4 = double.Parse(string_13[16]);
		}
		if (string_13[17] != string.Empty)
		{
			double_5 = double.Parse(string_13[17]);
		}
		if (string_13[18] != string.Empty)
		{
			if (string_13[18].Length == 12)
			{
				dateTime_2 = DateTime.ParseExact(string_13[18], format, invariantCulture);
			}
			else
			{
				dateTime_2 = DateTime.ParseExact(string_13[18], format2, invariantCulture);
			}
		}
		if (string_13[19] != string.Empty)
		{
			if (string_13[19].Length == 12)
			{
				dateTime_3 = DateTime.ParseExact(string_13[19], format, invariantCulture);
			}
			else
			{
				dateTime_3 = DateTime.ParseExact(string_13[19], format2, invariantCulture);
			}
		}
		string_9 = string_13[20];
		string_10 = string_13[21];
		if (string_13[22] != string.Empty)
		{
			double_8 = double.Parse(string_13[22]);
		}
		if (string_13[23] != string.Empty)
		{
			double_9 = double.Parse(string_13[23]);
		}
		if (string_13[24] != string.Empty)
		{
			int_3 = int.Parse(string_13[24]);
		}
		if (string_13[25] != string.Empty)
		{
			int_4 = int.Parse(string_13[25]);
		}
		if (string_13[26] != string.Empty)
		{
			double_10 = double.Parse(string_13[26]);
		}
		if (string_13[27] != string.Empty)
		{
			double_11 = double.Parse(string_13[27]);
		}
		if (string_13[28] != string.Empty)
		{
			string_11 = string_13[28];
		}
		string_0 = string_13[29];
		try
		{
			if (string_13[30] != string.Empty)
			{
				double_14 = double.Parse(string_13[30]);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			string_12 = string_13[31];
		}
		catch (Exception)
		{
		}
		try
		{
			if (string_13[32] != string.Empty)
			{
				int_5 = int.Parse(string_13[32]);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (string_13[33] != string.Empty)
			{
				double_24 = double.Parse(string_13[33]);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (string_13[34] != string.Empty)
			{
				double_25 = double.Parse(string_13[34]);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (string_13[35] != string.Empty)
			{
				bool_2 = bool.Parse(string_13[35]);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (string_13[36] != string.Empty)
			{
				bool_3 = bool.Parse(string_13[36]);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (string_13[37] != string.Empty)
			{
				double_16 = double.Parse(string_13[37]);
			}
		}
		catch (Exception)
		{
		}
	}

	public string[] method_11()
	{
		string[] array = new string[15];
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
		array[0] = string_12;
		array[1] = string_0;
		array[2] = int_5.ToString();
		array[3] = string_1 + Class439.smethod_0(-435393553) + string_2;
		array[4] = string_7 + Class439.smethod_0(-435393553) + string_8;
		array[5] = string_5 + Class439.smethod_0(-435393553) + string_6;
		array[6] = double_0.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435393553) + double_1.ToString(Class439.smethod_0(-435420124));
		array[7] = dateTime_0.ToString(Class439.smethod_0(-435352198)) + Class439.smethod_0(-435393553) + dateTime_1.ToString(Class439.smethod_0(-435352198));
		array[8] = string_3 + Class439.smethod_0(-435393553) + string_4;
		array[9] = double_2.ToString(Class439.smethod_0(-435352252)) + Class439.smethod_0(-435393553) + double_3.ToString(Class439.smethod_0(-435352252));
		array[10] = double_16.ToString(Class439.smethod_0(-435409158));
		array[11] = double_14.ToString(Class439.smethod_0(-435394372));
		array[12] = int_1 + Class439.smethod_0(-435393553) + int_2;
		array[13] = double_4.ToString(Class439.smethod_0(-435352279)) + Class439.smethod_0(-435393553) + double_5.ToString(Class439.smethod_0(-435352279));
		array[14] = string_11;
		return array;
	}

	public string[] method_12()
	{
		string[] array = new string[21];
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
		array[0] = string_12;
		array[1] = string_0;
		array[2] = int_5.ToString();
		array[3] = string_1 + Class439.smethod_0(-435393553) + string_2;
		array[4] = string_7 + Class439.smethod_0(-435393553) + string_8;
		array[5] = string_5 + Class439.smethod_0(-435393553) + string_6;
		array[6] = double_0.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435393553) + double_1.ToString(Class439.smethod_0(-435420124));
		array[7] = dateTime_0.ToString(Class439.smethod_0(-435352198)) + Class439.smethod_0(-435393553) + dateTime_1.ToString(Class439.smethod_0(-435352198));
		array[8] = string_3 + Class439.smethod_0(-435393553) + string_4;
		array[9] = double_2.ToString(Class439.smethod_0(-435352252)) + Class439.smethod_0(-435393553) + double_3.ToString(Class439.smethod_0(-435352252));
		array[10] = double_16.ToString(Class439.smethod_0(-435409158));
		array[11] = double_14.ToString(Class439.smethod_0(-435394372));
		array[12] = int_1 + Class439.smethod_0(-435393553) + int_2;
		array[13] = double_4.ToString(Class439.smethod_0(-435352279)) + Class439.smethod_0(-435393553) + double_5.ToString(Class439.smethod_0(-435352279));
		array[14] = dateTime_2.ToString(Class439.smethod_0(-435352198)) + Class439.smethod_0(-435393553) + dateTime_3.ToString(Class439.smethod_0(-435352198));
		array[15] = string_9 + Class439.smethod_0(-435393553) + string_10;
		array[16] = double_8.ToString(Class439.smethod_0(-435352252)) + Class439.smethod_0(-435393553) + double_9.ToString(Class439.smethod_0(-435352252));
		array[17] = double_15.ToString(Class439.smethod_0(-435394372));
		array[18] = int_3 + Class439.smethod_0(-435393553) + int_4;
		array[19] = double_10.ToString(Class439.smethod_0(-435352279)) + Class439.smethod_0(-435393553) + double_11.ToString(Class439.smethod_0(-435352279));
		array[20] = string_11;
		return array;
	}

	public string[] method_13()
	{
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
		array[0] = string_12;
		array[1] = string_0;
		array[2] = int_0.ToString();
		array[3] = string_1 + Class439.smethod_0(-435393553) + string_2;
		array[4] = string_7 + Class439.smethod_0(-435393553) + string_8;
		array[5] = string_5 + Class439.smethod_0(-435393553) + string_6;
		array[6] = double_0.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435393553) + double_1.ToString(Class439.smethod_0(-435420124));
		array[7] = dateTime_0.ToString(Class439.smethod_0(-435352198)) + Class439.smethod_0(-435393553) + dateTime_1.ToString(Class439.smethod_0(-435352198));
		array[8] = string_3 + Class439.smethod_0(-435393553) + string_4;
		array[9] = double_2.ToString(Class439.smethod_0(-435352252)) + Class439.smethod_0(-435393553) + double_3.ToString(Class439.smethod_0(-435352252));
		array[10] = int_1 + Class439.smethod_0(-435393553) + int_2;
		array[11] = double_4.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435393553) + double_5.ToString(Class439.smethod_0(-435410750));
		array[12] = string_11;
		return array;
	}

	public bool method_14(HybridHedgeStrategy hybridHedgeStrategy_0, bool bool_4)
	{
		double slippageClose = hedgePair_0.SlippageClose1;
		double slippageClose2 = hedgePair_0.SlippageClose2;
		if ((fxsession_0.TradeSession as GInterface0).Status == ConnectionStatus.DISCONNECTED)
		{
			return false;
		}
		if ((fxsession_1.TradeSession as GInterface0).Status == ConnectionStatus.DISCONNECTED)
		{
			return false;
		}
		GClass47 symbolByName = (fxsession_0.QuotesSession as GInterface0).GetSymbolByName(string_7);
		GClass47 symbolByName2 = (fxsession_1.QuotesSession as GInterface0).GetSymbolByName(string_8);
		if (symbolByName != null && symbolByName2 != null)
		{
			double num = (symbolByName.double_5 - symbolByName.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
			double num2 = (symbolByName2.double_5 - symbolByName2.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
			if (string_5 == Class439.smethod_0(-435416935))
			{
				double_20 = symbolByName.double_4;
				double_21 = symbolByName2.double_5;
			}
			else
			{
				double_20 = symbolByName.double_5;
				double_21 = symbolByName2.double_4;
			}
			int diff = (int)(Math.Abs(double_20 - double_21) / Math.Min(symbolByName.double_1, symbolByName2.double_1));
			double res_slip = 0.0;
			double res_time = 0.0;
			double res_slip2 = 0.0;
			double res_time2 = 0.0;
			int num3 = hedgePair_0.EmulatorSlippageCloseOn1;
			int num4 = hedgePair_0.EmulatorSlippageCloseOn2;
			string exchangeOrderId = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			string exchangeOrderId2 = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			if (bool_4)
			{
				HedgePair.EmulateSlippageAndExecTime(diff, ref res_slip, ref res_time);
				HedgePair.EmulateSlippageAndExecTime(diff, ref res_slip2, ref res_time2);
				num3 = (int)res_slip;
				int_3 = (int)res_time;
				num4 = (int)res_slip2;
				int_4 = (int)res_time2;
				exchangeOrderId = Guid.NewGuid().ToString().Replace(Class439.smethod_0(-435405027), string.Empty);
				exchangeOrderId2 = Guid.NewGuid().ToString().Replace(Class439.smethod_0(-435405027), string.Empty);
			}
			if (fxorder_0 != null && fxorder_2 == null)
			{
				FXOrder fXOrder = new FXOrder(fxorder_0);
				fXOrder.Side = ((fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
				fXOrder.Type = ordType.MARKET;
				fXOrder.Slippage = slippageClose;
				double_12 = num;
				if (fXOrder.Side == ordSide.BUY)
				{
					fXOrder.RequestedPrice = symbolByName.double_5;
					fXOrder.FillPrice = symbolByName.double_5 + (double)num3 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
				}
				else
				{
					fXOrder.RequestedPrice = symbolByName.double_4;
					fXOrder.FillPrice = symbolByName.double_4 - (double)num3 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
				}
				fXOrder.Status = ordStatus.FILLED;
				double_10 = num3;
				dateTime_2 = DateTime.Now;
				fXOrder.ExchangeOrderId = exchangeOrderId;
				string_9 = fXOrder.ExchangeOrderId;
				double_8 = fXOrder.FillPrice;
				fXOrder.CreationDate = DateTime.Now;
				hedgePair_0.LastTradeTime = DateTime.Now;
				fxorder_2 = fXOrder;
			}
			if (fxorder_1 != null && fxorder_3 == null)
			{
				FXOrder fXOrder2 = new FXOrder(fxorder_1);
				fXOrder2.Side = ((fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
				fXOrder2.Type = ordType.MARKET;
				fXOrder2.Slippage = slippageClose2;
				double_13 = num2;
				if (fXOrder2.Side == ordSide.BUY)
				{
					fXOrder2.RequestedPrice = symbolByName2.double_5;
					fXOrder2.FillPrice = symbolByName2.double_5 + (double)num4 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
				}
				else
				{
					fXOrder2.RequestedPrice = symbolByName2.double_4;
					fXOrder2.FillPrice = symbolByName2.double_4 - (double)num4 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
				}
				fXOrder2.Status = ordStatus.FILLED;
				double_11 = num4;
				dateTime_3 = DateTime.Now;
				fXOrder2.ExchangeOrderId = exchangeOrderId2;
				string_10 = fXOrder2.ExchangeOrderId;
				double_9 = fXOrder2.FillPrice;
				fXOrder2.CreationDate = DateTime.Now;
				hedgePair_0.LastTradeTime = DateTime.Now;
				fxorder_3 = fXOrder2;
			}
			dealStatus_0 = DealStatus.CLOSED_DEAL;
			method_7(hybridHedgeStrategy_0);
			return true;
		}
		return false;
	}

	public bool method_15(HybridHedgeStrategy hybridHedgeStrategy_0)
	{
		Class535 @class = new Class535();
		@class.gclass78_0 = this;
		@class.hybridHedgeStrategy_0 = hybridHedgeStrategy_0;
		if ((hedgePair_0.orderMngOptSide1.Enabled && hedgePair_0.orderMngOptSide1.CloseDelay != 0) || (hedgePair_0.orderMngOptSide2.Enabled && hedgePair_0.orderMngOptSide2.CloseDelay != 0))
		{
			hedgePair_0.processingDeal = true;
			@class.int_0 = Math.Max(hedgePair_0.orderMngOptSide1.CloseDelay, hedgePair_0.orderMngOptSide2.CloseDelay) * 1000;
			new Thread(@class.method_0).Start();
		}
		else
		{
			method_16(@class.hybridHedgeStrategy_0, 0);
		}
		return true;
	}

	public bool method_16(HybridHedgeStrategy hybridHedgeStrategy_0, int int_6)
	{
		double slippageClose = hedgePair_0.SlippageClose1;
		double slippageClose2 = hedgePair_0.SlippageClose2;
		if ((fxsession_0.TradeSession as GInterface0).Status == ConnectionStatus.DISCONNECTED)
		{
			return false;
		}
		if ((fxsession_1.TradeSession as GInterface0).Status == ConnectionStatus.DISCONNECTED)
		{
			return false;
		}
		GClass47 symbolByName = (fxsession_0.QuotesSession as GInterface0).GetSymbolByName(string_7);
		GClass47 symbolByName2 = (fxsession_1.QuotesSession as GInterface0).GetSymbolByName(string_8);
		if (symbolByName != null && symbolByName2 != null)
		{
			double num = (symbolByName.double_5 - symbolByName.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
			double num2 = (symbolByName2.double_5 - symbolByName2.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
			if (string_5 == Class439.smethod_0(-435416935))
			{
				double_20 = symbolByName.double_4;
				double_21 = symbolByName2.double_5;
			}
			else
			{
				double_20 = symbolByName.double_5;
				double_21 = symbolByName2.double_4;
			}
			if (fxorder_0 != null && fxorder_2 == null)
			{
				if (hedgePair_0.VirtualMode1 && !bool_2)
				{
					int_6 = 0;
					string exchangeOrderId = Class439.smethod_0(-435352267) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
					FXOrder fXOrder = new FXOrder(fxorder_0);
					fXOrder.Side = ((fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
					fXOrder.Type = ordType.MARKET;
					fXOrder.Slippage = slippageClose;
					double_12 = num;
					if (fXOrder.Side == ordSide.BUY)
					{
						fXOrder.RequestedPrice = symbolByName.double_5;
						fXOrder.FillPrice = symbolByName.double_5 + hedgePair_0.SlippageClose1 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
					}
					else
					{
						fXOrder.RequestedPrice = symbolByName.double_4;
						fXOrder.FillPrice = symbolByName.double_4 - hedgePair_0.SlippageClose1 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
					}
					fXOrder.Status = ordStatus.FILLED;
					double_10 = hedgePair_0.SlippageClose1;
					dateTime_2 = DateTime.Now;
					fXOrder.ExchangeOrderId = exchangeOrderId;
					string_9 = fXOrder.ExchangeOrderId;
					double_8 = fXOrder.FillPrice;
					fXOrder.CreationDate = DateTime.Now;
					hedgePair_0.LastTradeTime = DateTime.Now;
					fxorder_2 = fXOrder;
				}
				else
				{
					FXOrder fXOrder2 = new FXOrder(fxorder_0);
					fXOrder2.ClientOrderId = string.Empty;
					fXOrder2.Status = ordStatus.PENDING;
					fXOrder2.LimitPrice = 0.0;
					fXOrder2.StopPrice = 0.0;
					fXOrder2.TimeInForce = ordTimeInForce.GTC;
					fXOrder2.Side = ((fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
					fXOrder2.Type = ordType.MARKET;
					fXOrder2.Slippage = slippageClose;
					double_12 = num;
					if (fXOrder2.Side == ordSide.BUY)
					{
						fXOrder2.RequestedPrice = symbolByName.double_5;
					}
					else
					{
						fXOrder2.RequestedPrice = symbolByName.double_4;
					}
					fXOrder2.Comment = hedgePair_0.Comment1;
					fXOrder2.CreationDate = DateTime.Now;
					fXOrder2.Margin = hedgePair_0.LeverageClose1;
					fXOrder2.TTL = hybridHedgeStrategy_0.TTL1;
					hedgePair_0.LastTradeTime = DateTime.Now;
					fxorder_2 = fXOrder2;
					if (symbolByName.string_7 != string.Empty)
					{
						fXOrder2.Comment = symbolByName.string_7;
					}
					if (!(fxsession_0.TradeSession as GInterface0).CloseOrderPart(fXOrder2, fXOrder2.Volume))
					{
						hedgePair_0.errorCounter1++;
						fxorder_2 = null;
						return false;
					}
				}
			}
			if (fxorder_1 != null && fxorder_3 == null)
			{
				if (hedgePair_0.VirtualMode2 && !bool_3)
				{
					string exchangeOrderId2 = Class439.smethod_0(-435352267) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
					FXOrder fXOrder3 = new FXOrder(fxorder_1);
					fXOrder3.Side = ((fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
					fXOrder3.Type = ordType.MARKET;
					fXOrder3.Slippage = slippageClose2;
					double_13 = num2;
					if (fXOrder3.Side == ordSide.BUY)
					{
						fXOrder3.RequestedPrice = symbolByName2.double_5;
						fXOrder3.FillPrice = symbolByName2.double_5 + hedgePair_0.SlippageClose2 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
					}
					else
					{
						fXOrder3.RequestedPrice = symbolByName2.double_4;
						fXOrder3.FillPrice = symbolByName2.double_4 - hedgePair_0.SlippageClose2 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
					}
					fXOrder3.Status = ordStatus.FILLED;
					double_11 = hedgePair_0.SlippageClose2;
					dateTime_3 = DateTime.Now;
					fXOrder3.ExchangeOrderId = exchangeOrderId2;
					string_10 = fXOrder3.ExchangeOrderId;
					double_9 = fXOrder3.FillPrice;
					fXOrder3.CreationDate = DateTime.Now;
					hedgePair_0.LastTradeTime = DateTime.Now;
					fxorder_3 = fXOrder3;
				}
				else
				{
					FXOrder fXOrder4 = new FXOrder(fxorder_1);
					fXOrder4.ClientOrderId = string.Empty;
					fXOrder4.Status = ordStatus.PENDING;
					fXOrder4.LimitPrice = 0.0;
					fXOrder4.StopPrice = 0.0;
					fXOrder4.TimeInForce = ordTimeInForce.GTC;
					fXOrder4.Side = ((fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
					fXOrder4.Type = ordType.MARKET;
					fXOrder4.Slippage = slippageClose2;
					double_13 = num2;
					fXOrder4.Comment = hedgePair_0.Comment2;
					fXOrder4.CreationDate = DateTime.Now;
					fXOrder4.Margin = hedgePair_0.LeverageClose2;
					fXOrder4.TTL = hybridHedgeStrategy_0.TTL2;
					hedgePair_0.LastTradeTime = DateTime.Now;
					fxorder_3 = fXOrder4;
					if (symbolByName2.string_7 != string.Empty)
					{
						fXOrder4.Comment = symbolByName2.string_7;
					}
					if (int_6 > 0)
					{
						fxorder_3.Status = ordStatus.PENDING;
						Thread.Sleep(int_6);
					}
					fxorder_3.CreationDate = DateTime.Now;
					if (fXOrder4.Side == ordSide.BUY)
					{
						fXOrder4.RequestedPrice = symbolByName2.double_5;
					}
					else
					{
						fXOrder4.RequestedPrice = symbolByName2.double_4;
					}
					if (!(fxsession_1.TradeSession as GInterface0).CloseOrderPart(fXOrder4, fXOrder4.Volume))
					{
						hedgePair_0.errorCounter2++;
						fxorder_3 = null;
					}
				}
			}
			return true;
		}
		return false;
	}

	public bool method_17()
	{
		if (fxorder_0 != null && fxorder_0.CancelationRequested)
		{
			return true;
		}
		if (fxorder_1 != null && fxorder_1.CancelationRequested)
		{
			return true;
		}
		if (fxorder_2 != null && fxorder_2.CancelationRequested)
		{
			return true;
		}
		if (fxorder_3 != null && fxorder_3.CancelationRequested)
		{
			return true;
		}
		return false;
	}

	public void method_18(HybridHedgeStrategy hybridHedgeStrategy_0, double double_28, double double_29, bool bool_4, double double_30, double double_31)
	{
		Class534 @class = new Class534();
		@class.gclass78_0 = this;
		@class.hybridHedgeStrategy_0 = hybridHedgeStrategy_0;
		@class.double_0 = double_28;
		@class.double_1 = double_29;
		@class.bool_0 = bool_4;
		@class.double_2 = double_30;
		@class.double_3 = double_31;
		if ((hedgePair_0.orderMngOptSide1.Enabled && hedgePair_0.orderMngOptSide1.CloseDelay != 0) || (hedgePair_0.orderMngOptSide2.Enabled && hedgePair_0.orderMngOptSide2.CloseDelay != 0))
		{
			hedgePair_0.processingDeal = true;
			@class.int_0 = Math.Max(hedgePair_0.orderMngOptSide1.CloseDelay, hedgePair_0.orderMngOptSide2.CloseDelay) * 1000;
			new Thread(@class.method_0).Start();
		}
		else
		{
			method_19(@class.hybridHedgeStrategy_0, @class.double_0, @class.double_1, 0, @class.bool_0, @class.double_2, @class.double_3);
		}
	}

	public void method_19(HybridHedgeStrategy hybridHedgeStrategy_0, double double_28, double double_29, int int_6, bool bool_4, double double_30, double double_31)
	{
		bool_1 = true;
		GClass47 symbolByName = (fxsession_0.QuotesSession as GInterface0).GetSymbolByName(string_7);
		GClass47 symbolByName2 = (fxsession_1.QuotesSession as GInterface0).GetSymbolByName(string_8);
		if (symbolByName == null || symbolByName2 == null)
		{
			return;
		}
		double num = (symbolByName.double_5 - symbolByName.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
		double num2 = (symbolByName2.double_5 - symbolByName2.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
		if (string_5 == Class439.smethod_0(-435416935))
		{
			double_20 = symbolByName.double_4;
			double_21 = symbolByName2.double_5;
		}
		else
		{
			double_20 = symbolByName.double_5;
			double_21 = symbolByName2.double_4;
		}
		bool num3 = ((hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_BOTH || hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_1LEG || hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_1LEG_PENDING || hybridHedgeStrategy_0.closeMethod == CloseMethod.TRAIL_2LEG) && !bool_4) || ((hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_2LEG || hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_2LEG_PENDING || hybridHedgeStrategy_0.closeMethod == CloseMethod.TRAIL_1LEG) && bool_4);
		bool flag = ((hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_BOTH || hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_2LEG || hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_2LEG_PENDING || hybridHedgeStrategy_0.closeMethod == CloseMethod.TRAIL_1LEG) && !bool_4) || ((hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_1LEG || hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_1LEG_PENDING || hybridHedgeStrategy_0.closeMethod == CloseMethod.TRAIL_2LEG) && bool_4);
		if (num3 && fxorder_0 != null && fxorder_2 == null)
		{
			if (hedgePair_0.VirtualMode1 && !bool_2)
			{
				int_6 = 0;
				string exchangeOrderId = Class439.smethod_0(-435352267) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
				FXOrder fXOrder = new FXOrder(fxorder_0);
				if (double_30 != 0.0)
				{
					fXOrder.Volume = double_30;
				}
				fXOrder.Side = ((fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
				fXOrder.Type = ordType.MARKET;
				fXOrder.Slippage = double_28;
				double_12 = num;
				if (fXOrder.Side == ordSide.BUY)
				{
					fXOrder.RequestedPrice = symbolByName.double_5;
					fXOrder.FillPrice = symbolByName.double_5 + hedgePair_0.SlippageClose1 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
				}
				else
				{
					fXOrder.RequestedPrice = symbolByName.double_4;
					fXOrder.FillPrice = symbolByName.double_4 - hedgePair_0.SlippageClose2 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
				}
				fXOrder.Status = ordStatus.FILLED;
				double_10 = hedgePair_0.SlippageClose1;
				dateTime_2 = DateTime.Now;
				fXOrder.ExchangeOrderId = exchangeOrderId;
				string_9 = fXOrder.ExchangeOrderId;
				double_8 = fXOrder.FillPrice;
				fXOrder.CreationDate = DateTime.Now;
				hedgePair_0.LastTradeTime = DateTime.Now;
				fxorder_2 = fXOrder;
			}
			else
			{
				FXOrder fXOrder2 = new FXOrder(fxorder_0);
				if (double_30 != 0.0)
				{
					fXOrder2.Volume = double_30;
				}
				fXOrder2.ClientOrderId = string.Empty;
				fXOrder2.Status = ordStatus.PENDING;
				fXOrder2.FillPrice = 0.0;
				fXOrder2.LimitPrice = 0.0;
				fXOrder2.StopPrice = 0.0;
				fXOrder2.TimeInForce = ordTimeInForce.GTC;
				fXOrder2.Side = ((fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
				fXOrder2.Type = ordType.MARKET;
				fXOrder2.Slippage = double_28;
				double_12 = num;
				double num4 = hedgePair_0.SlippageClose1 * symbolByName.double_1;
				if (fxsession_0.quoteConnectionType == SessionType.MT4)
				{
					num4 = 0.0;
				}
				if (fXOrder2.Side == ordSide.BUY)
				{
					fXOrder2.RequestedPrice = symbolByName.double_5;
					fXOrder2.LimitPrice = symbolByName.double_5 + num4;
				}
				else
				{
					fXOrder2.RequestedPrice = symbolByName.double_4;
					fXOrder2.LimitPrice = symbolByName.double_4 - num4;
				}
				if (hybridHedgeStrategy_0.CloseWithLimitOrders1 && !bool_4)
				{
					fXOrder2.Type = ordType.LIMIT;
					fXOrder2.TimeInForce = ordTimeInForce.FOK;
					if (fXOrder2.Side == ordSide.BUY)
					{
						fXOrder2.LimitPrice = ((hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints) ? (symbolByName.double_5 + double_28 * symbolByName.double_1) : (symbolByName.double_5 + symbolByName.double_5 * double_28 / 100.0));
					}
					else
					{
						fXOrder2.LimitPrice = ((hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints) ? (symbolByName.double_4 - double_28 * symbolByName.double_1) : (symbolByName.double_4 - symbolByName.double_4 * double_28 / 100.0));
					}
					if (hybridHedgeStrategy_0.LimitOrdersTypeClose1 == Class439.smethod_0(-435410784))
					{
						fXOrder2.TimeInForce = ordTimeInForce.FOK;
					}
					else if (hybridHedgeStrategy_0.LimitOrdersTypeClose1 == Class439.smethod_0(-435410754))
					{
						fXOrder2.TimeInForce = ordTimeInForce.IOC;
					}
					else
					{
						fXOrder2.TimeInForce = ordTimeInForce.GTC;
					}
					fXOrder2.TTL = hybridHedgeStrategy_0.TTL1;
				}
				if (hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_1LEG_PENDING)
				{
					num4 = (double)hedgePair_0.PendingStep * symbolByName.double_1;
					if (num < (double)hedgePair_0.PendingSpread)
					{
						num4 = 0.0;
					}
					fXOrder2.Type = ordType.LIMIT;
					fXOrder2.TimeInForce = ordTimeInForce.GTC;
					if (fXOrder2.Side == ordSide.BUY)
					{
						fXOrder2.LimitPrice = symbolByName.double_4 + num4;
					}
					else
					{
						fXOrder2.LimitPrice = symbolByName.double_5 - num4;
					}
				}
				fXOrder2.Comment = hedgePair_0.Comment1;
				fXOrder2.CreationDate = DateTime.Now;
				fXOrder2.Margin = hedgePair_0.LeverageClose1;
				fXOrder2.TTL = hybridHedgeStrategy_0.TTL1;
				hedgePair_0.LastTradeTime = DateTime.Now;
				fxorder_2 = fXOrder2;
				if (symbolByName.string_7 != string.Empty)
				{
					fXOrder2.Comment = symbolByName.string_7;
				}
				if (!(fxsession_0.TradeSession as GInterface0).CloseOrderPart(fXOrder2, double_30))
				{
					bool_1 = false;
					hedgePair_0.errorCounter1++;
					fxorder_2 = null;
				}
			}
		}
		if (!flag || fxorder_1 == null || fxorder_3 != null)
		{
			return;
		}
		if (hedgePair_0.VirtualMode2 && !bool_3)
		{
			string exchangeOrderId2 = Class439.smethod_0(-435352267) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			FXOrder fXOrder3 = new FXOrder(fxorder_1);
			if (double_31 != 0.0)
			{
				fXOrder3.Volume = double_31;
			}
			fXOrder3.Side = ((fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
			fXOrder3.Type = ordType.MARKET;
			fXOrder3.Slippage = double_29;
			double_13 = num2;
			if (fXOrder3.Side == ordSide.BUY)
			{
				fXOrder3.RequestedPrice = symbolByName2.double_5;
				fXOrder3.FillPrice = symbolByName2.double_5 + hedgePair_0.SlippageClose2 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
			}
			else
			{
				fXOrder3.RequestedPrice = symbolByName2.double_4;
				fXOrder3.FillPrice = symbolByName2.double_4 - hedgePair_0.SlippageClose2 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
			}
			fXOrder3.Status = ordStatus.FILLED;
			double_11 = hedgePair_0.SlippageClose2;
			dateTime_3 = DateTime.Now;
			fXOrder3.ExchangeOrderId = exchangeOrderId2;
			string_10 = fXOrder3.ExchangeOrderId;
			double_9 = fXOrder3.FillPrice;
			fXOrder3.CreationDate = DateTime.Now;
			hedgePair_0.LastTradeTime = DateTime.Now;
			fxorder_3 = fXOrder3;
			return;
		}
		FXOrder fXOrder4 = new FXOrder(fxorder_1);
		if (int_6 > 0)
		{
			fxorder_3.Status = ordStatus.PENDING;
			Thread.Sleep(int_6);
			fxorder_3.CreationDate = DateTime.Now;
		}
		if (double_31 != 0.0)
		{
			fXOrder4.Volume = double_31;
		}
		fXOrder4.ClientOrderId = string.Empty;
		fXOrder4.Status = ordStatus.PENDING;
		fXOrder4.FillPrice = 0.0;
		fXOrder4.LimitPrice = 0.0;
		fXOrder4.StopPrice = 0.0;
		fXOrder4.TimeInForce = ordTimeInForce.GTC;
		fXOrder4.Side = ((fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
		fXOrder4.Type = ordType.MARKET;
		fXOrder4.Slippage = double_29;
		double_13 = num2;
		double num5 = hedgePair_0.SlippageClose2 * symbolByName2.double_1;
		if (fxsession_1.quoteConnectionType == SessionType.MT4)
		{
			num5 = 0.0;
		}
		if (fXOrder4.Side == ordSide.BUY)
		{
			fXOrder4.RequestedPrice = symbolByName2.double_5;
			fXOrder4.LimitPrice = symbolByName2.double_5 + num5;
		}
		else
		{
			fXOrder4.RequestedPrice = symbolByName2.double_4;
			fXOrder4.LimitPrice = symbolByName2.double_4 - num5;
		}
		if (hybridHedgeStrategy_0.CloseWithLimitOrders2 && !bool_4)
		{
			fXOrder4.Type = ordType.LIMIT;
			fXOrder4.TimeInForce = ordTimeInForce.FOK;
			if (fXOrder4.Side == ordSide.BUY)
			{
				fXOrder4.LimitPrice = ((hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints) ? (symbolByName2.double_5 + double_29 * symbolByName2.double_1) : (symbolByName2.double_5 + symbolByName2.double_5 * double_29 / 100.0));
			}
			else
			{
				fXOrder4.LimitPrice = ((hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints) ? (symbolByName2.double_4 - double_29 * symbolByName2.double_1) : (symbolByName2.double_4 - symbolByName2.double_4 * double_29 / 100.0));
			}
			if (hybridHedgeStrategy_0.LimitOrdersTypeClose2 == Class439.smethod_0(-435410784))
			{
				fXOrder4.TimeInForce = ordTimeInForce.FOK;
			}
			else if (hybridHedgeStrategy_0.LimitOrdersTypeClose2 == Class439.smethod_0(-435410754))
			{
				fXOrder4.TimeInForce = ordTimeInForce.IOC;
			}
			else
			{
				fXOrder4.TimeInForce = ordTimeInForce.GTC;
			}
			fXOrder4.TTL = hybridHedgeStrategy_0.TTL2;
		}
		if (hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_2LEG_PENDING)
		{
			num5 = (double)hedgePair_0.PendingStep * symbolByName2.double_1;
			if (num2 < (double)hedgePair_0.PendingSpread)
			{
				num5 = 0.0;
			}
			fXOrder4.Type = ordType.LIMIT;
			fXOrder4.TimeInForce = ordTimeInForce.GTC;
			if (fXOrder4.Side == ordSide.BUY)
			{
				fXOrder4.LimitPrice = symbolByName2.double_4 + num5;
			}
			else
			{
				fXOrder4.LimitPrice = symbolByName2.double_5 - num5;
			}
		}
		fXOrder4.Comment = hedgePair_0.Comment2;
		fXOrder4.Margin = hedgePair_0.LeverageClose2;
		fXOrder4.CreationDate = DateTime.Now;
		fXOrder4.TTL = hybridHedgeStrategy_0.TTL2;
		hedgePair_0.LastTradeTime = DateTime.Now;
		fxorder_3 = fXOrder4;
		if (symbolByName2.string_7 != string.Empty)
		{
			fXOrder4.Comment = symbolByName2.string_7;
		}
		if (!(fxsession_1.TradeSession as GInterface0).CloseOrderPart(fXOrder4, double_31))
		{
			bool_1 = false;
			hedgePair_0.errorCounter2++;
			fxorder_3 = null;
		}
	}
}
