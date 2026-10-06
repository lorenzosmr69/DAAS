using System;
using System.Globalization;
using DAAS.Strategies;
using DAAS.Strategies.Triangular;
using FXCommonObjects;

public sealed class GClass64
{
	public string string_0 = string.Empty;

	public string string_1;

	public string string_2;

	public string string_3;

	public string string_4;

	public string string_5;

	public string string_6;

	public string string_7;

	public string string_8;

	public string string_9;

	public double double_0;

	public double double_1;

	public double double_2;

	public string string_10;

	public string string_11;

	public string string_12;

	public DateTime dateTime_0;

	public DateTime dateTime_1;

	public DateTime dateTime_2;

	public double double_3;

	public double double_4;

	public double double_5;

	public double double_6;

	public double double_7;

	public double double_8;

	public int int_0;

	public int int_1;

	public int int_2;

	public double double_9;

	public double double_10;

	public double double_11;

	public DateTime dateTime_3;

	public DateTime dateTime_4;

	public DateTime dateTime_5;

	public string string_13;

	public string string_14;

	public string string_15;

	public double double_12;

	public double double_13;

	public double double_14;

	public double double_15;

	public double double_16;

	public double double_17;

	public int int_3;

	public int int_4;

	public int int_5;

	public double double_18;

	public double double_19;

	public double double_20;

	public double double_21;

	public double double_22;

	public volatile string string_16;

	public double double_23;

	public double double_24;

	public double double_25;

	public double double_26;

	public double double_27;

	public double double_28;

	public double double_29;

	public double double_30;

	public double double_31;

	public double double_32;

	public DealStatus dealStatus_0;

	public Ring ring_0;

	public FXOrder fxorder_0;

	public FXOrder fxorder_1;

	public FXOrder fxorder_2;

	public FXOrder fxorder_3;

	public FXOrder fxorder_4;

	public FXOrder fxorder_5;

	public string string_17;

	public double double_33;

	public double double_34;

	public bool bool_0;

	public DateTime dateTime_6 = DateTime.Now;

	public bool bool_1;

	public GClass64(Ring ring_1)
	{
		ring_0 = ring_1;
		fxorder_0 = null;
		fxorder_1 = null;
		fxorder_2 = null;
		fxorder_3 = null;
		fxorder_4 = null;
		fxorder_5 = null;
		dealStatus_0 = DealStatus.PENDING_DEAL;
		string_16 = string.Empty;
		double_21 = 0.0;
		method_0(ring_0.label);
		double_33 = 0.0;
		double_34 = 0.0;
		bool_0 = false;
		dateTime_6 = DateTime.Now;
	}

	public GClass64()
	{
		fxorder_0 = null;
		fxorder_1 = null;
		fxorder_2 = null;
		fxorder_3 = null;
		fxorder_4 = null;
		fxorder_5 = null;
		dealStatus_0 = DealStatus.PENDING_DEAL;
		string_16 = string.Empty;
		double_21 = 0.0;
		method_0(string_0);
		double_33 = 0.0;
		double_34 = 0.0;
		bool_0 = false;
		dateTime_6 = DateTime.Now;
	}

	private void method_0(string string_18)
	{
		Random random = new Random((int)DateTime.Now.Ticks);
		string_17 = string_18 + Class439.smethod_0(-435413699) + DateTime.Now.Ticks + Class439.smethod_0(-435413699) + random.Next(1, 10000);
	}

	public string[] method_1()
	{
		string[] array = new string[12]
		{
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty
		};
		array[0] = string_17;
		array[1] = string_0;
		array[2] = string_1 + Class439.smethod_0(-435393553) + string_2 + Class439.smethod_0(-435393553) + string_3;
		array[3] = string_10 + Class439.smethod_0(-435393553) + string_11 + Class439.smethod_0(-435393553) + string_12;
		array[4] = string_7 + Class439.smethod_0(-435393553) + string_8 + Class439.smethod_0(-435393553) + string_9;
		array[5] = double_0.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435393553) + double_1.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435393553) + double_2.ToString(Class439.smethod_0(-435420124));
		array[6] = dateTime_0.ToString(Class439.smethod_0(-435352198)) + Class439.smethod_0(-435393553) + dateTime_1.ToString(Class439.smethod_0(-435352198)) + Class439.smethod_0(-435393553) + dateTime_2.ToString(Class439.smethod_0(-435352198));
		array[7] = string_4 + Class439.smethod_0(-435393553) + string_5 + Class439.smethod_0(-435393553) + string_6;
		array[8] = double_3.ToString(Class439.smethod_0(-435352252)) + Class439.smethod_0(-435393553) + double_4.ToString(Class439.smethod_0(-435352252)) + Class439.smethod_0(-435393553) + double_5.ToString(Class439.smethod_0(-435352252));
		array[9] = int_0 + Class439.smethod_0(-435393553) + int_1 + Class439.smethod_0(-435393553) + int_2;
		array[10] = double_6.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435393553) + double_7.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435393553) + double_8.ToString(Class439.smethod_0(-435409158));
		array[11] = string_16;
		return array;
	}

	public string[] method_2()
	{
		string[] array = new string[17]
		{
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty
		};
		array[0] = string_17;
		array[1] = string_0;
		array[2] = string_1 + Class439.smethod_0(-435393553) + string_2 + Class439.smethod_0(-435393553) + string_3;
		array[3] = string_10 + Class439.smethod_0(-435393553) + string_11 + Class439.smethod_0(-435393553) + string_12;
		array[4] = string_7 + Class439.smethod_0(-435393553) + string_8 + Class439.smethod_0(-435393553) + string_9;
		array[5] = double_0.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435393553) + double_1.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435393553) + double_2.ToString(Class439.smethod_0(-435420124));
		array[6] = dateTime_0.ToString(Class439.smethod_0(-435352198)) + Class439.smethod_0(-435393553) + dateTime_1.ToString(Class439.smethod_0(-435352198)) + Class439.smethod_0(-435393553) + dateTime_2.ToString(Class439.smethod_0(-435352198));
		array[7] = string_4 + Class439.smethod_0(-435393553) + string_5 + Class439.smethod_0(-435393553) + string_6;
		array[8] = double_3.ToString(Class439.smethod_0(-435352252)) + Class439.smethod_0(-435393553) + double_4.ToString(Class439.smethod_0(-435352252)) + Class439.smethod_0(-435393553) + double_5.ToString(Class439.smethod_0(-435352252));
		array[9] = int_0 + Class439.smethod_0(-435393553) + int_1 + Class439.smethod_0(-435393553) + int_2;
		array[10] = double_6.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435393553) + double_7.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435393553) + double_8.ToString(Class439.smethod_0(-435409158));
		array[11] = dateTime_3.ToString(Class439.smethod_0(-435352198)) + Class439.smethod_0(-435393553) + dateTime_4.ToString(Class439.smethod_0(-435352198)) + Class439.smethod_0(-435393553) + dateTime_5.ToString(Class439.smethod_0(-435352198));
		array[12] = string_13 + Class439.smethod_0(-435393553) + string_14 + Class439.smethod_0(-435393553) + string_15;
		array[13] = double_12.ToString(Class439.smethod_0(-435352252)) + Class439.smethod_0(-435393553) + double_13.ToString(Class439.smethod_0(-435352252)) + Class439.smethod_0(-435393553) + double_14.ToString(Class439.smethod_0(-435352252));
		array[14] = int_3 + Class439.smethod_0(-435393553) + int_4 + Class439.smethod_0(-435393553) + int_5;
		array[15] = double_15.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435393553) + double_16.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435393553) + double_17.ToString(Class439.smethod_0(-435409158));
		array[16] = string_16;
		return array;
	}

	public string method_3()
	{
		return string_1 + Class439.smethod_0(-435414108) + string_2 + Class439.smethod_0(-435414108) + string_3 + Class439.smethod_0(-435414108) + string_10 + Class439.smethod_0(-435414108) + string_11 + Class439.smethod_0(-435414108) + string_12 + Class439.smethod_0(-435414108) + string_7 + Class439.smethod_0(-435414108) + string_8 + Class439.smethod_0(-435414108) + string_9 + Class439.smethod_0(-435414108) + double_0.ToString(Class439.smethod_0(-435393634)) + Class439.smethod_0(-435414108) + double_1.ToString(Class439.smethod_0(-435393634)) + Class439.smethod_0(-435414108) + double_2.ToString(Class439.smethod_0(-435393634)) + Class439.smethod_0(-435414108) + dateTime_0.ToString(Class439.smethod_0(-435352111)) + Class439.smethod_0(-435414108) + dateTime_1.ToString(Class439.smethod_0(-435352111)) + Class439.smethod_0(-435414108) + dateTime_2.ToString(Class439.smethod_0(-435352111)) + Class439.smethod_0(-435414108) + string_4 + Class439.smethod_0(-435414108) + string_5 + Class439.smethod_0(-435414108) + string_6 + Class439.smethod_0(-435414108) + double_3.ToString(Class439.smethod_0(-435352141)) + Class439.smethod_0(-435414108) + double_4.ToString(Class439.smethod_0(-435352141)) + Class439.smethod_0(-435414108) + double_5.ToString(Class439.smethod_0(-435352141)) + Class439.smethod_0(-435414108) + int_0 + Class439.smethod_0(-435414108) + int_1 + Class439.smethod_0(-435414108) + int_2 + Class439.smethod_0(-435414108) + double_6.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435414108) + double_7.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435414108) + double_8.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435414108) + dateTime_3.ToString(Class439.smethod_0(-435352111)) + Class439.smethod_0(-435414108) + dateTime_4.ToString(Class439.smethod_0(-435352111)) + Class439.smethod_0(-435414108) + dateTime_5.ToString(Class439.smethod_0(-435352111)) + Class439.smethod_0(-435414108) + string_13 + Class439.smethod_0(-435414108) + string_14 + Class439.smethod_0(-435414108) + string_15 + Class439.smethod_0(-435414108) + double_12.ToString(Class439.smethod_0(-435352141)) + Class439.smethod_0(-435414108) + double_13.ToString(Class439.smethod_0(-435352141)) + Class439.smethod_0(-435414108) + double_14.ToString(Class439.smethod_0(-435352141)) + Class439.smethod_0(-435414108) + int_3 + Class439.smethod_0(-435414108) + int_4 + Class439.smethod_0(-435414108) + int_5 + Class439.smethod_0(-435414108) + double_15.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435414108) + double_16.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435414108) + double_17.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435414108) + string_16 + Class439.smethod_0(-435414108) + ring_0.label + Class439.smethod_0(-435414108) + double_21.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435414108) + string_17;
	}

	public void method_4(string[] string_18)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string format = Class439.smethod_0(-435352111);
		string_1 = string_18[0];
		string_2 = string_18[1];
		string_3 = string_18[2];
		string_10 = string_18[3];
		string_11 = string_18[4];
		string_12 = string_18[5];
		string_7 = string_18[6];
		string_8 = string_18[7];
		string_9 = string_18[8];
		if (string_18[9] != string.Empty)
		{
			double_0 = double.Parse(string_18[9]);
		}
		if (string_18[10] != string.Empty)
		{
			double_1 = double.Parse(string_18[10]);
		}
		if (string_18[11] != string.Empty)
		{
			double_2 = double.Parse(string_18[11]);
		}
		if (string_18[12] != string.Empty)
		{
			dateTime_0 = DateTime.ParseExact(string_18[12], format, invariantCulture);
		}
		if (string_18[13] != string.Empty)
		{
			dateTime_1 = DateTime.ParseExact(string_18[13], format, invariantCulture);
		}
		if (string_18[14] != string.Empty)
		{
			dateTime_2 = DateTime.ParseExact(string_18[14], format, invariantCulture);
		}
		string_4 = string_18[15];
		string_5 = string_18[16];
		string_6 = string_18[17];
		if (string_18[18] != string.Empty)
		{
			double_3 = double.Parse(string_18[18]);
		}
		if (string_18[19] != string.Empty)
		{
			double_4 = double.Parse(string_18[19]);
		}
		if (string_18[20] != string.Empty)
		{
			double_5 = double.Parse(string_18[20]);
		}
		int_0 = int.Parse(string_18[21]);
		int_1 = int.Parse(string_18[22]);
		int_2 = int.Parse(string_18[23]);
		if (string_18[24] != string.Empty)
		{
			double_6 = double.Parse(string_18[24]);
		}
		if (string_18[25] != string.Empty)
		{
			double_7 = double.Parse(string_18[25]);
		}
		if (string_18[26] != string.Empty)
		{
			double_8 = double.Parse(string_18[26]);
		}
		if (string_18[27] != string.Empty)
		{
			dateTime_3 = DateTime.ParseExact(string_18[27], format, invariantCulture);
		}
		if (string_18[28] != string.Empty)
		{
			dateTime_4 = DateTime.ParseExact(string_18[28], format, invariantCulture);
		}
		if (string_18[29] != string.Empty)
		{
			dateTime_5 = DateTime.ParseExact(string_18[29], format, invariantCulture);
		}
		string_13 = string_18[30];
		string_14 = string_18[31];
		string_15 = string_18[32];
		if (string_18[33] != string.Empty)
		{
			double_12 = double.Parse(string_18[33]);
		}
		if (string_18[34] != string.Empty)
		{
			double_13 = double.Parse(string_18[34]);
		}
		if (string_18[35] != string.Empty)
		{
			double_14 = double.Parse(string_18[35]);
		}
		if (string_18[36] != string.Empty)
		{
			int_3 = int.Parse(string_18[36]);
		}
		if (string_18[37] != string.Empty)
		{
			int_4 = int.Parse(string_18[37]);
		}
		if (string_18[38] != string.Empty)
		{
			int_5 = int.Parse(string_18[38]);
		}
		if (string_18[39] != string.Empty)
		{
			double_15 = double.Parse(string_18[39]);
		}
		if (string_18[40] != string.Empty)
		{
			double_16 = double.Parse(string_18[40]);
		}
		if (string_18[41] != string.Empty)
		{
			double_17 = double.Parse(string_18[41]);
		}
		if (string_18[42] != string.Empty)
		{
			string_16 = string_18[42];
		}
		string_0 = string_18[43];
		if (string_18[44] != string.Empty)
		{
			double_21 = double.Parse(string_18[44]);
		}
		try
		{
			string_17 = string_18[45];
		}
		catch (Exception)
		{
		}
	}

	public static bool smethod_0(FXOrder fxorder_6)
	{
		if (fxorder_6 != null && fxorder_6.Status == ordStatus.FILLED)
		{
			return true;
		}
		return false;
	}

	public bool method_5()
	{
		if (smethod_0(fxorder_0) && fxorder_3 == null && fxorder_1 == null && fxorder_4 == null && fxorder_2 == null && fxorder_5 == null)
		{
			return true;
		}
		if (smethod_0(fxorder_1) && fxorder_4 == null && fxorder_0 == null && fxorder_3 == null && fxorder_2 == null && fxorder_5 == null)
		{
			return true;
		}
		if (smethod_0(fxorder_2) && fxorder_5 == null && fxorder_0 == null && fxorder_3 == null && fxorder_1 == null && fxorder_4 == null)
		{
			return true;
		}
		if (smethod_0(fxorder_0) && fxorder_3 == null && smethod_0(fxorder_1) && fxorder_4 == null && fxorder_2 == null && fxorder_5 == null)
		{
			return true;
		}
		if (smethod_0(fxorder_0) && fxorder_3 == null && smethod_0(fxorder_2) && fxorder_5 == null && fxorder_1 == null && fxorder_4 == null)
		{
			return true;
		}
		if (smethod_0(fxorder_1) && fxorder_4 == null && smethod_0(fxorder_2) && fxorder_5 == null && fxorder_0 == null && fxorder_3 == null)
		{
			return true;
		}
		if (smethod_0(fxorder_0) && smethod_0(fxorder_1) && smethod_0(fxorder_2))
		{
			if (smethod_0(fxorder_3) && fxorder_4 == null && fxorder_5 == null)
			{
				return true;
			}
			if (smethod_0(fxorder_4) && fxorder_3 == null && fxorder_5 == null)
			{
				return true;
			}
			if (smethod_0(fxorder_5) && fxorder_3 == null && fxorder_4 == null)
			{
				return true;
			}
			if (smethod_0(fxorder_3) && smethod_0(fxorder_4) && fxorder_5 == null)
			{
				return true;
			}
			if (smethod_0(fxorder_3) && smethod_0(fxorder_5) && fxorder_4 == null)
			{
				return true;
			}
			if (smethod_0(fxorder_4) && smethod_0(fxorder_5) && fxorder_3 == null)
			{
				return true;
			}
		}
		return false;
	}

	public bool method_6()
	{
		bool num = smethod_0(fxorder_0) && smethod_0(fxorder_1) && smethod_0(fxorder_2) && smethod_0(fxorder_3) && smethod_0(fxorder_4) && smethod_0(fxorder_5);
		bool flag = smethod_0(fxorder_0) && smethod_0(fxorder_3) && fxorder_1 == null && fxorder_4 == null && fxorder_2 == null && fxorder_5 == null;
		bool flag2 = smethod_0(fxorder_1) && smethod_0(fxorder_4) && fxorder_0 == null && fxorder_3 == null && fxorder_2 == null && fxorder_5 == null;
		bool flag3 = smethod_0(fxorder_2) && smethod_0(fxorder_5) && fxorder_0 == null && fxorder_3 == null && fxorder_1 == null && fxorder_4 == null;
		bool flag4 = smethod_0(fxorder_0) && smethod_0(fxorder_3) && smethod_0(fxorder_1) && smethod_0(fxorder_4) && fxorder_2 == null && fxorder_5 == null;
		bool flag5 = smethod_0(fxorder_0) && smethod_0(fxorder_3) && smethod_0(fxorder_2) && smethod_0(fxorder_5) && fxorder_1 == null && fxorder_4 == null;
		bool flag6 = smethod_0(fxorder_1) && smethod_0(fxorder_4) && smethod_0(fxorder_2) && smethod_0(fxorder_5) && fxorder_0 == null && fxorder_3 == null;
		return num || flag || flag2 || flag3 || flag4 || flag5 || flag6;
	}

	public bool method_7()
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
		if (fxorder_4 != null && fxorder_4.Status == ordStatus.PENDING)
		{
			return true;
		}
		if (fxorder_5 != null && fxorder_5.Status == ordStatus.PENDING)
		{
			return true;
		}
		return false;
	}

	public bool method_8()
	{
		if ((fxorder_0 != null && fxorder_0.Status == ordStatus.PENDING) || (fxorder_1 != null && fxorder_1.Status == ordStatus.PENDING) || (fxorder_2 != null && fxorder_2.Status == ordStatus.PENDING))
		{
			return true;
		}
		return false;
	}

	public bool method_9()
	{
		if ((fxorder_3 != null && fxorder_3.Status == ordStatus.PENDING) || (fxorder_4 != null && fxorder_4.Status == ordStatus.PENDING) || (fxorder_5 != null && fxorder_5.Status == ordStatus.PENDING))
		{
			return true;
		}
		return false;
	}

	public bool method_10(TriangularStrategy triangularStrategy_0, bool bool_2)
	{
		double slippage = 0.0;
		double slippage2 = 0.0;
		if ((triangularStrategy_0.SlowSession1.TradeSession as GInterface0).Status == ConnectionStatus.DISCONNECTED)
		{
			return false;
		}
		if ((triangularStrategy_0.SlowSession2.TradeSession as GInterface0).Status == ConnectionStatus.DISCONNECTED)
		{
			return false;
		}
		if ((triangularStrategy_0.SlowSession3.TradeSession as GInterface0).Status == ConnectionStatus.DISCONNECTED)
		{
			return false;
		}
		GClass47 symbolByName = (triangularStrategy_0.SlowSession1.QuotesSession as GInterface0).GetSymbolByName(string_10);
		GClass47 symbolByName2 = (triangularStrategy_0.SlowSession2.QuotesSession as GInterface0).GetSymbolByName(string_11);
		GClass47 symbolByName3 = (triangularStrategy_0.SlowSession3.QuotesSession as GInterface0).GetSymbolByName(string_12);
		if (symbolByName != null && symbolByName2 != null)
		{
			double num = (symbolByName.double_5 - symbolByName.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
			double num2 = (symbolByName2.double_5 - symbolByName2.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
			double num3 = (symbolByName3.double_5 - symbolByName3.double_4) / Math.Min(symbolByName.double_1, symbolByName3.double_1);
			double_27 = ((string_7 == Class439.smethod_0(-435416935)) ? symbolByName.double_4 : symbolByName.double_5);
			double_28 = ((string_8 == Class439.smethod_0(-435416935)) ? symbolByName2.double_4 : symbolByName2.double_5);
			double_29 = ((string_9 == Class439.smethod_0(-435416935)) ? symbolByName3.double_4 : symbolByName3.double_5);
			_ = Math.Abs(double_27 - double_28) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
			int num4 = 0;
			int num5 = 0;
			string exchangeOrderId = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			string exchangeOrderId2 = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			string exchangeOrderId3 = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			if (fxorder_0 != null && fxorder_3 == null)
			{
				FXOrder fXOrder = new FXOrder(fxorder_0);
				fXOrder.Side = ((fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
				fXOrder.Type = ordType.MARKET;
				fXOrder.Slippage = slippage;
				double_18 = num;
				if (fXOrder.Side == ordSide.BUY)
				{
					fXOrder.RequestedPrice = symbolByName.double_5;
					fXOrder.FillPrice = symbolByName.double_5 + (double)num4 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
				}
				else
				{
					fXOrder.RequestedPrice = symbolByName.double_4;
					fXOrder.FillPrice = symbolByName.double_4 - (double)num4 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
				}
				fXOrder.Status = ordStatus.FILLED;
				double_15 = num4;
				dateTime_3 = DateTime.Now;
				fXOrder.ExchangeOrderId = exchangeOrderId;
				string_13 = fXOrder.ExchangeOrderId;
				double_12 = fXOrder.FillPrice;
				fXOrder.CreationDate = DateTime.Now;
				ring_0.LastTradeTime = DateTime.Now;
				fxorder_3 = fXOrder;
				fxorder_0.ClosePrice = double_12;
				fxorder_0.smethod_5(triangularStrategy_0.SlowSession1, 1.0);
				double_30 = fxorder_0.Profit;
			}
			if (fxorder_1 != null && fxorder_4 == null)
			{
				FXOrder fXOrder2 = new FXOrder(fxorder_1);
				fXOrder2.Side = ((fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
				fXOrder2.Type = ordType.MARKET;
				fXOrder2.Slippage = slippage2;
				double_19 = num2;
				if (fXOrder2.Side == ordSide.BUY)
				{
					fXOrder2.RequestedPrice = symbolByName2.double_5;
					fXOrder2.FillPrice = symbolByName2.double_5 + (double)num5 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
				}
				else
				{
					fXOrder2.RequestedPrice = symbolByName2.double_4;
					fXOrder2.FillPrice = symbolByName2.double_4 - (double)num5 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
				}
				fXOrder2.Status = ordStatus.FILLED;
				double_16 = num5;
				dateTime_4 = DateTime.Now;
				fXOrder2.ExchangeOrderId = exchangeOrderId2;
				string_14 = fXOrder2.ExchangeOrderId;
				double_13 = fXOrder2.FillPrice;
				fXOrder2.CreationDate = DateTime.Now;
				ring_0.LastTradeTime = DateTime.Now;
				fxorder_4 = fXOrder2;
				fxorder_1.ClosePrice = double_13;
				fxorder_1.smethod_5(triangularStrategy_0.SlowSession2, 1.0);
				double_31 = fxorder_1.Profit;
			}
			if (fxorder_2 != null && fxorder_5 == null)
			{
				FXOrder fXOrder3 = new FXOrder(fxorder_2);
				fXOrder3.Side = ((fxorder_2.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
				fXOrder3.Type = ordType.MARKET;
				fXOrder3.Slippage = slippage2;
				double_20 = num3;
				if (fXOrder3.Side == ordSide.BUY)
				{
					fXOrder3.RequestedPrice = symbolByName3.double_5;
					fXOrder3.FillPrice = symbolByName3.double_5 + (double)num5 * Math.Min(symbolByName.double_1, symbolByName3.double_1);
				}
				else
				{
					fXOrder3.RequestedPrice = symbolByName3.double_4;
					fXOrder3.FillPrice = symbolByName3.double_4 - (double)num5 * Math.Min(symbolByName.double_1, symbolByName3.double_1);
				}
				fXOrder3.Status = ordStatus.FILLED;
				double_17 = num5;
				dateTime_5 = DateTime.Now;
				fXOrder3.ExchangeOrderId = exchangeOrderId3;
				string_15 = fXOrder3.ExchangeOrderId;
				double_14 = fXOrder3.FillPrice;
				fXOrder3.CreationDate = DateTime.Now;
				ring_0.LastTradeTime = DateTime.Now;
				fxorder_4 = fXOrder3;
				fxorder_2.ClosePrice = double_14;
				fxorder_2.smethod_5(triangularStrategy_0.SlowSession3, 1.0);
				double_32 = fxorder_2.Profit;
			}
			dealStatus_0 = DealStatus.CLOSED_DEAL;
			method_13(triangularStrategy_0);
			return true;
		}
		return false;
	}

	public bool method_11(TriangularStrategy triangularStrategy_0, out string string_18)
	{
		double slippage = 100.0;
		double slippage2 = 100.0;
		double slippage3 = 100.0;
		string_18 = Class439.smethod_0(-435291293);
		if ((triangularStrategy_0.SlowSession1.TradeSession as GInterface0).Status == ConnectionStatus.DISCONNECTED)
		{
			return false;
		}
		if ((triangularStrategy_0.SlowSession2.TradeSession as GInterface0).Status == ConnectionStatus.DISCONNECTED)
		{
			return false;
		}
		if ((triangularStrategy_0.SlowSession3.TradeSession as GInterface0).Status == ConnectionStatus.DISCONNECTED)
		{
			return false;
		}
		string_18 = Class439.smethod_0(-435291315);
		GClass47 symbolByName = (triangularStrategy_0.SlowSession1.QuotesSession as GInterface0).GetSymbolByName(string_10);
		GClass47 symbolByName2 = (triangularStrategy_0.SlowSession2.QuotesSession as GInterface0).GetSymbolByName(string_11);
		GClass47 symbolByName3 = (triangularStrategy_0.SlowSession3.QuotesSession as GInterface0).GetSymbolByName(string_12);
		if (symbolByName != null && symbolByName2 != null)
		{
			double num = (symbolByName.double_5 - symbolByName.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
			double num2 = (symbolByName2.double_5 - symbolByName2.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
			double num3 = (symbolByName3.double_5 - symbolByName3.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
			double_27 = ((string_7 == Class439.smethod_0(-435416935)) ? symbolByName.double_4 : symbolByName.double_5);
			double_28 = ((string_8 == Class439.smethod_0(-435416935)) ? symbolByName2.double_4 : symbolByName2.double_5);
			double_29 = ((string_9 == Class439.smethod_0(-435416935)) ? symbolByName3.double_4 : symbolByName3.double_5);
			if (fxorder_0 != null && fxorder_3 == null)
			{
				FXOrder fXOrder = new FXOrder(fxorder_0);
				fXOrder.ClientOrderId = string.Empty;
				fXOrder.Status = ordStatus.PENDING;
				fXOrder.LimitPrice = 0.0;
				fXOrder.StopPrice = 0.0;
				fXOrder.TimeInForce = ordTimeInForce.GTC;
				fXOrder.Side = ((fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
				fXOrder.Type = ordType.MARKET;
				fXOrder.Slippage = slippage;
				double_18 = num;
				if (fXOrder.Side == ordSide.BUY)
				{
					fXOrder.RequestedPrice = symbolByName.double_5;
				}
				else
				{
					fXOrder.RequestedPrice = symbolByName.double_4;
				}
				fXOrder.Comment = triangularStrategy_0.Comment1;
				fXOrder.CreationDate = DateTime.Now;
				ring_0.LastTradeTime = DateTime.Now;
				fxorder_3 = fXOrder;
				if (symbolByName.string_7 != string.Empty)
				{
					fXOrder.Comment = symbolByName.string_7;
				}
				if (!(triangularStrategy_0.SlowSession1.TradeSession as GInterface0).CloseOrder(fXOrder))
				{
					string_18 = Class439.smethod_0(-435291334);
					triangularStrategy_0.errorCounter++;
					fxorder_3 = null;
					return false;
				}
			}
			if (fxorder_1 != null && fxorder_4 == null)
			{
				FXOrder fXOrder2 = new FXOrder(fxorder_1);
				fXOrder2.ClientOrderId = string.Empty;
				fXOrder2.Status = ordStatus.PENDING;
				fXOrder2.LimitPrice = 0.0;
				fXOrder2.StopPrice = 0.0;
				fXOrder2.TimeInForce = ordTimeInForce.GTC;
				fXOrder2.Side = ((fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
				fXOrder2.Type = ordType.MARKET;
				fXOrder2.Slippage = slippage2;
				double_19 = num2;
				if (fXOrder2.Side == ordSide.BUY)
				{
					fXOrder2.RequestedPrice = symbolByName2.double_5;
				}
				else
				{
					fXOrder2.RequestedPrice = symbolByName2.double_4;
				}
				fXOrder2.Comment = triangularStrategy_0.Comment2;
				fXOrder2.CreationDate = DateTime.Now;
				ring_0.LastTradeTime = DateTime.Now;
				fxorder_4 = fXOrder2;
				if (symbolByName2.string_7 != string.Empty)
				{
					fXOrder2.Comment = symbolByName2.string_7;
				}
				if (!(triangularStrategy_0.SlowSession2.TradeSession as GInterface0).CloseOrder(fXOrder2))
				{
					string_18 = Class439.smethod_0(-435291365);
					triangularStrategy_0.errorCounter++;
					fxorder_4 = null;
				}
			}
			if (fxorder_2 != null && fxorder_5 == null)
			{
				FXOrder fXOrder3 = new FXOrder(fxorder_2);
				fXOrder3.ClientOrderId = string.Empty;
				fXOrder3.Status = ordStatus.PENDING;
				fXOrder3.LimitPrice = 0.0;
				fXOrder3.StopPrice = 0.0;
				fXOrder3.TimeInForce = ordTimeInForce.GTC;
				fXOrder3.Side = ((fxorder_2.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
				fXOrder3.Type = ordType.MARKET;
				fXOrder3.Slippage = slippage3;
				double_20 = num3;
				if (fXOrder3.Side == ordSide.BUY)
				{
					fXOrder3.RequestedPrice = symbolByName3.double_5;
				}
				else
				{
					fXOrder3.RequestedPrice = symbolByName3.double_4;
				}
				fXOrder3.Comment = triangularStrategy_0.Comment3;
				fXOrder3.CreationDate = DateTime.Now;
				ring_0.LastTradeTime = DateTime.Now;
				fxorder_5 = fXOrder3;
				if (symbolByName3.string_7 != string.Empty)
				{
					fXOrder3.Comment = symbolByName2.string_7;
				}
				if (!(triangularStrategy_0.SlowSession3.TradeSession as GInterface0).CloseOrder(fXOrder3))
				{
					string_18 = Class439.smethod_0(-435291399);
					triangularStrategy_0.errorCounter++;
					fxorder_5 = null;
				}
			}
			return true;
		}
		return false;
	}

	public void method_12(TriangularStrategy triangularStrategy_0)
	{
		double_23 = 0.0;
		if (!fxorder_0.smethod_5(triangularStrategy_0.SlowSession1, 1.0))
		{
			double_23 = -2147483648.0;
			string_16 = Class439.smethod_0(-435291426);
			return;
		}
		if (!fxorder_1.smethod_5(triangularStrategy_0.SlowSession2, 1.0))
		{
			double_23 = -2147483648.0;
			string_16 = Class439.smethod_0(-435291477);
			return;
		}
		if (!fxorder_2.smethod_5(triangularStrategy_0.SlowSession3, 1.0))
		{
			double_23 = -2147483648.0;
			string_16 = Class439.smethod_0(-435291484);
			return;
		}
		fxorder_0.smethod_6(triangularStrategy_0.SlowSession1, 0.0);
		fxorder_1.smethod_6(triangularStrategy_0.SlowSession2, 0.0);
		fxorder_2.smethod_6(triangularStrategy_0.SlowSession3, 0.0);
		double_23 = fxorder_0.Profit + fxorder_1.Profit + fxorder_2.Profit;
		string_16 = double_23.ToString(Class439.smethod_0(-435391441));
	}

	internal void method_13(TriangularStrategy triangularStrategy_0)
	{
		double_23 = double_30 + double_31 + double_32;
		string_16 = double_23.ToString(Class439.smethod_0(-435391441));
	}
}
