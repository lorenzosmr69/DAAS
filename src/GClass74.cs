using System;
using System.Collections.Generic;
using FXCommonObjects;

public sealed class GClass74
{
	private string string_0 = string.Empty;

	private string string_1 = string.Empty;

	private double double_0;

	private ordSide ordSide_0;

	private double double_1;

	private double double_2;

	private double double_3;

	private double double_4;

	private DateTime dateTime_0 = DateTime.Now;

	private DateTime dateTime_1 = DateTime.Now;

	private string string_2 = string.Empty;

	private string string_3 = Class439.smethod_0(-435283935);

	private double double_5;

	public List<FXOrder> list_0 = new List<FXOrder>();

	public string method_0()
	{
		return string_0;
	}

	public void method_1(string string_4)
	{
		string_0 = string_4;
	}

	public string method_2()
	{
		return string_1;
	}

	public void method_3(string string_4)
	{
		string_1 = string_4;
	}

	public double method_4()
	{
		return double_0;
	}

	public void method_5(double double_6)
	{
		double_0 = double_6;
	}

	public ordSide method_6()
	{
		return ordSide_0;
	}

	public void method_7(ordSide ordSide_1)
	{
		ordSide_0 = ordSide_1;
	}

	public double method_8()
	{
		return double_1;
	}

	public void method_9(double double_6)
	{
		double_1 = double_6;
	}

	public double method_10()
	{
		return double_2;
	}

	public void method_11(double double_6)
	{
		double_2 = double_6;
	}

	public double method_12()
	{
		return double_3;
	}

	public void method_13(double double_6)
	{
		double_3 = double_6;
	}

	public double method_14()
	{
		return double_4;
	}

	public void method_15(double double_6)
	{
		double_4 = double_6;
	}

	public DateTime method_16()
	{
		return dateTime_0;
	}

	public void method_17(DateTime dateTime_2)
	{
		dateTime_0 = dateTime_2;
	}

	public DateTime method_18()
	{
		return dateTime_1;
	}

	public void method_19(DateTime dateTime_2)
	{
		dateTime_1 = dateTime_2;
	}

	public string method_20()
	{
		return string_2;
	}

	public void method_21(string string_4)
	{
		string_2 = string_4;
	}

	public string method_22()
	{
		return string_3;
	}

	public void method_23(string string_4)
	{
		string_3 = string_4;
	}

	public double method_24()
	{
		return double_5;
	}

	public void method_25(double double_6)
	{
		double_5 = double_6;
	}

	public void method_26()
	{
		double num = 0.0;
		double num2 = 0.0;
		method_9(0.0);
		method_5(0.0);
		for (int i = 0; i < list_0.Count; i++)
		{
			num += list_0[i].FillPrice * list_0[i].Volume;
			num2 += list_0[i].Volume;
			method_5(method_4() + ((list_0[i].Side == ordSide.BUY) ? list_0[i].Volume : (0.0 - list_0[i].Volume)));
		}
		if (num2 != 0.0)
		{
			method_9(num / num2);
		}
	}
}
