using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using FXCommonObjects;
using Microsoft.Win32;

public sealed class GClass47
{
	private bool bool_0;

	private int int_0;

	private string string_0;

	private double double_0;

	private int int_1;

	public double double_1 = 1E-05;

	private int int_2;

	private int int_3;

	private int int_4;

	private int int_5;

	private double double_2;

	private double double_3;

	private string string_1;

	private string string_2;

	public double double_4;

	public double double_5;

	public double double_6;

	public double double_7;

	public GClass21 gclass21_0;

	public GClass21 gclass21_1;

	public DateTime dateTime_0 = DateTime.MinValue;

	public DateTime dateTime_1 = DateTime.MinValue;

	public DateTime dateTime_2 = DateTime.MinValue;

	public bool bool_1;

	public string string_3 = string.Empty;

	public string string_4 = string.Empty;

	public string string_5 = string.Empty;

	public string string_6 = string.Empty;

	public long long_0;

	public string string_7 = string.Empty;

	public List<FXTick> list_0 = new List<FXTick>();

	public List<GClass15> list_1 = new List<GClass15>();

	public int int_6;

	public long long_1;

	public bool bool_2;

	public bool bool_3;

	public List<object> list_2 = new List<object>();

	private int int_7 = 200;

	private DateTime dateTime_3 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public TimeSpan timeSpan_0 = TimeSpan.Zero;

	public TimeSpan timeSpan_1 = TimeSpan.Zero;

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

	public int UnicId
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

	public double LotMultiplier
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

	public int NumDigits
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

	public double Spread => (double_5 - double_4) / double_1;

	public int SsboeBid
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

	public int UsecsBid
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

	public int SsboeAsk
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

	public int UsecsAsk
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

	public double MaxOrderSize
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		internal set
		{
			double_2 = value;
		}
	}

	public double MinOrderSize
	{
		[CompilerGenerated]
		get
		{
			return double_3;
		}
		[CompilerGenerated]
		internal set
		{
			double_3 = value;
		}
	}

	public string PriceRouteBuy
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		internal set
		{
			string_1 = value;
		}
	}

	public string PriceRouteSell
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		internal set
		{
			string_2 = value;
		}
	}

	public GClass47()
	{
		dateTime_0 = DateTime.Now.AddHours(-12.0);
		dateTime_1 = DateTime.Now.AddHours(-12.0);
		gclass21_0 = new GClass21();
		gclass21_1 = new GClass21();
	}

	public GClass47(int int_8, string string_8, double double_8, int int_9)
		: this()
	{
		UnicId = int_8;
		Name = string_8;
		LotMultiplier = double_8;
		NumDigits = int_9;
		double_1 = Math.Pow(10.0, -NumDigits);
		gclass21_0 = new GClass21();
	}

	public GClass47(GClass47 gclass47_0)
		: this()
	{
		UnicId = gclass47_0.UnicId;
		Name = gclass47_0.Name;
		LotMultiplier = gclass47_0.LotMultiplier;
		NumDigits = gclass47_0.NumDigits;
		double_1 = Math.Pow(10.0, -NumDigits);
		gclass21_0 = new GClass21();
	}

	public void method_0(double double_8, double double_9)
	{
		try
		{
			FXTick item = new FXTick(double_8, double_9);
			if (list_0.Count >= int_7)
			{
				list_0.RemoveAt(list_0.Count - 1);
			}
			list_0.Insert(0, item);
		}
		catch
		{
		}
	}

	public double method_1(int int_8)
	{
		double result = double_4;
		int num = 0;
		while (true)
		{
			if (num < list_0.Count)
			{
				long num2 = (long)(DateTime.Now - dateTime_3).TotalMilliseconds;
				long num3 = (long)(list_0[num].TickDate - dateTime_3).TotalMilliseconds;
				if (num2 - num3 >= int_8)
				{
					break;
				}
				num++;
				continue;
			}
			return result;
		}
		return list_0[num].Bid;
	}

	public double method_2(int int_8)
	{
		double result = double_5;
		int num = 0;
		while (true)
		{
			if (num < list_0.Count)
			{
				long num2 = (long)(DateTime.Now - dateTime_3).TotalMilliseconds;
				long num3 = (long)(list_0[num].TickDate - dateTime_3).TotalMilliseconds;
				if (num2 - num3 >= int_8)
				{
					break;
				}
				num++;
				continue;
			}
			return result;
		}
		return list_0[num].Ask;
	}

	public string method_3()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(UnicId);
		stringBuilder.Append(',');
		stringBuilder.Append(Name);
		stringBuilder.Append(',');
		stringBuilder.Append(LotMultiplier.ToString(Class439.smethod_0(-435409158)));
		stringBuilder.Append(',');
		stringBuilder.Append(NumDigits.ToString());
		stringBuilder.Append(',');
		return stringBuilder.ToString();
	}

	public string[] method_4()
	{
		string[] array = new string[6];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[3] = string.Empty;
		array[4] = string.Empty;
		array[5] = string.Empty;
		array[0] = Name;
		array[1] = double_4.ToString(Class439.smethod_0(-435409133) + NumDigits);
		array[2] = double_5.ToString(Class439.smethod_0(-435409133) + NumDigits);
		array[3] = double_6.ToString(Class439.smethod_0(-435393536));
		array[4] = double_7.ToString(Class439.smethod_0(-435393536));
		array[5] = dateTime_0.ToString(Class439.smethod_0(-435350607));
		return array;
	}

	public bool method_5()
	{
		if (double_4 != 0.0 && double_5 != 0.0)
		{
			return true;
		}
		return false;
	}

	public bool method_6(int int_8)
	{
		if (dateTime_0 != DateTime.MinValue && (DateTime.Now - dateTime_0).TotalMilliseconds > (double)int_8)
		{
			return true;
		}
		if (dateTime_1 != DateTime.MinValue && (DateTime.Now - dateTime_1).TotalMilliseconds > (double)int_8)
		{
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return Name + Class439.smethod_0(-435406247) + double_4.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + double_5.ToString(Class439.smethod_0(-435410649));
	}

	public string method_7()
	{
		return Name + Class439.smethod_0(-435406247) + double_4.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + double_5.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435406984) + dateTime_1.ToString(Class439.smethod_0(-435411601)) + Class439.smethod_0(-435406992);
	}

	public void method_8(string string_8)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_8);
		registryKey.SetValue(Class439.smethod_0(-435340321), Enabled);
		registryKey.SetValue(Class439.smethod_0(-435284852), UnicId);
		registryKey.SetValue(Class439.smethod_0(-435359983), Name);
		registryKey.SetValue(Class439.smethod_0(-435284839), LotMultiplier);
		registryKey.SetValue(Class439.smethod_0(-435284883), NumDigits);
		registryKey.SetValue(Class439.smethod_0(-435284867), string_5);
	}

	public void method_9(string string_8)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_8);
		Enabled = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435340321), Class439.smethod_0(-435413510)).ToString());
		UnicId = int.Parse(registryKey.GetValue(Class439.smethod_0(-435284852), Class439.smethod_0(-435408758)).ToString());
		Name = registryKey.GetValue(Class439.smethod_0(-435359983), string.Empty).ToString();
		LotMultiplier = double.Parse(registryKey.GetValue(Class439.smethod_0(-435284839), Class439.smethod_0(-435408758)).ToString());
		NumDigits = int.Parse(registryKey.GetValue(Class439.smethod_0(-435284883), Class439.smethod_0(-435416490)).ToString());
		string_5 = registryKey.GetValue(Class439.smethod_0(-435284867), Class439.smethod_0(-435284920)).ToString();
		double_1 = Math.Pow(10.0, -NumDigits);
	}

	public bool method_10()
	{
		double num = double_4;
		double num2 = double_5;
		double num3 = double_6;
		double num4 = double_7;
		if (gclass21_0.list_0.Count > 0)
		{
			gclass21_0.method_1(out double_4, out double_6);
		}
		if (gclass21_0.list_1.Count > 0)
		{
			gclass21_0.method_2(out double_5, out double_7);
		}
		if (Math.Abs(double_4) < 1E-06)
		{
			double_4 = num;
			double_6 = num3;
		}
		if (Math.Abs(double_5) < 1E-06)
		{
			double_5 = num2;
			double_7 = num4;
		}
		if (!(Math.Abs(double_4 - num) > 1E-06) && !(Math.Abs(double_5 - num2) > 1E-06) && !(Math.Abs(double_7 - num4) > 1E-06) && Math.Abs(double_6 - num3) <= 1E-06)
		{
			return false;
		}
		dateTime_0 = DateTime.Now;
		dateTime_1 = DateTime.Now;
		return true;
	}
}
