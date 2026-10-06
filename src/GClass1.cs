using System;
using System.Linq;
using TradingAPI.MT4Server;

public sealed class GClass1 : Order
{
	[Serializable]
	private sealed class Class121
	{
		public static readonly Class121 class121_0 = new Class121();

		public static Func<string, bool> func_0;

		public static Func<string, bool> func_1;

		public static Func<string, bool> func_2;

		public static Func<string, bool> func_3;

		public static Func<string, bool> func_4;

		public static Func<string, bool> func_5;

		public static Func<string, bool> func_6;

		public static Func<string, bool> func_7;

		public static Func<string, bool> func_8;

		public static Func<string, bool> func_9;

		public static Func<string, bool> func_10;

		public static Func<string, bool> func_11;

		public static Func<string, bool> func_12;

		public static Func<string, bool> func_13;

		public static Func<string, bool> func_14;

		public static Func<string, bool> func_15;

		public static Func<string, bool> func_16;

		public static Func<string, bool> func_17;

		public static Func<string, bool> func_18;

		public static Func<string, bool> func_19;

		internal bool method_0(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282295));
		}

		internal bool method_1(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287327));
		}

		internal bool method_2(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287300));
		}

		internal bool method_3(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287349));
		}

		internal bool method_4(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287354));
		}

		internal bool method_5(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287331));
		}

		internal bool method_6(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287384));
		}

		internal bool method_7(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435279077));
		}

		internal bool method_8(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287385));
		}

		internal bool method_9(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287374));
		}

		internal bool method_10(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287415));
		}

		internal bool method_11(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435279905));
		}

		internal bool method_12(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287420));
		}

		internal bool method_13(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287405));
		}

		internal bool method_14(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435279207));
		}

		internal bool method_15(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287442));
		}

		internal bool method_16(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435279517));
		}

		internal bool method_17(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282285));
		}

		internal bool method_18(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282322));
		}

		internal bool method_19(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435287451));
		}
	}

	public int int_0;

	public int int_1;

	public string string_0 = string.Empty;

	public int int_2;

	public void method_0(string[] string_1)
	{
		string empty = string.Empty;
		string text = string_1.FirstOrDefault(Class121.class121_0.method_0);
		if (text == null)
		{
			Ticket = 0;
		}
		else if (!int.TryParse(text.Split('=')[1], out Ticket))
		{
			Ticket = 0;
		}
		string text2 = string_1.FirstOrDefault(Class121.class121_0.method_1);
		if (text2 != null)
		{
			if (!int.TryParse(text2.Split('=')[1], out var result))
			{
				Type = Op.Buy;
			}
			else
			{
				Type = (Op)result;
			}
		}
		empty = string_1.FirstOrDefault(Class121.class121_0.method_2);
		if (empty != null)
		{
			Symbol = empty.Split('=')[1];
		}
		string text3 = string_1.FirstOrDefault(Class121.class121_0.method_3);
		if (text3 != string.Empty)
		{
			Lots = 0.0;
			if (!double.TryParse(text3.Split('=')[1], out Lots))
			{
				Lots = 0.0;
			}
		}
		string text4 = string_1.FirstOrDefault(Class121.class121_0.method_4);
		if (text4 == null)
		{
			MagicNumber = 0;
		}
		else if (!int.TryParse(text4.Split('=')[1], out MagicNumber))
		{
			MagicNumber = 0;
		}
		empty = string_1.FirstOrDefault(Class121.class121_0.method_5);
		if (empty != null)
		{
			Comment = empty.Split('=')[1];
		}
		string text5 = string_1.FirstOrDefault(Class121.class121_0.method_6);
		if (text5 != string.Empty)
		{
			StopLoss = 0.0;
			if (!double.TryParse(text5.Split('=')[1], out StopLoss))
			{
				StopLoss = 0.0;
			}
		}
		string text6 = string_1.FirstOrDefault(Class121.class121_0.method_7);
		if (text6 != string.Empty)
		{
			TakeProfit = 0.0;
			if (!double.TryParse(text6.Split('=')[1], out TakeProfit))
			{
				TakeProfit = 0.0;
			}
		}
		string text7 = string_1.FirstOrDefault(Class121.class121_0.method_8);
		if (text7 != string.Empty)
		{
			OpenPrice = 0.0;
			if (!double.TryParse(text7.Split('=')[1], out OpenPrice))
			{
				OpenPrice = 0.0;
			}
		}
		string text8 = string_1.FirstOrDefault(Class121.class121_0.method_9);
		if (text8 != null)
		{
			int result2 = 0;
			if (!int.TryParse(text8.Split('=')[1], out result2))
			{
				OpenTime = DateTime.MinValue;
			}
			else
			{
				OpenTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
				OpenTime = OpenTime.AddSeconds(result2).ToUniversalTime();
			}
		}
		string text9 = string_1.FirstOrDefault(Class121.class121_0.method_10);
		if (text9 != string.Empty)
		{
			ClosePrice = 0.0;
			if (!double.TryParse(text9.Split('=')[1], out ClosePrice))
			{
				ClosePrice = 0.0;
			}
		}
		string text10 = string_1.FirstOrDefault(Class121.class121_0.method_11);
		if (text10 != null)
		{
			int result3 = 0;
			if (int.TryParse(text10.Split('=')[1], out result3) && result3 != 0)
			{
				CloseTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
				CloseTime = CloseTime.AddSeconds(result3).ToUniversalTime();
			}
			else
			{
				CloseTime = DateTime.MinValue;
			}
		}
		string text11 = string_1.FirstOrDefault(Class121.class121_0.method_12);
		if (text11 != string.Empty)
		{
			Commission = 0.0;
			if (!double.TryParse(text11.Split('=')[1], out Commission))
			{
				Commission = 0.0;
			}
		}
		string text12 = string_1.FirstOrDefault(Class121.class121_0.method_13);
		if (text12 != null)
		{
			if (!int.TryParse(text12.Split('=')[1], out var result4))
			{
				Expiration = DateTime.MinValue;
			}
			else
			{
				Expiration = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
				Expiration = Expiration.AddSeconds(result4).ToLocalTime();
			}
		}
		string text13 = string_1.FirstOrDefault(Class121.class121_0.method_14);
		if (text13 != string.Empty)
		{
			Profit = 0.0;
			if (!double.TryParse(text13.Split('=')[1], out Profit))
			{
				Profit = 0.0;
			}
		}
		string text14 = string_1.FirstOrDefault(Class121.class121_0.method_15);
		if (text14 != string.Empty)
		{
			Swap = 0.0;
			if (!double.TryParse(text14.Split('=')[1], out Swap))
			{
				Swap = 0.0;
			}
		}
		string text15 = string_1.FirstOrDefault(Class121.class121_0.method_16);
		if (text15 == null)
		{
			int_0 = 0;
		}
		else if (!int.TryParse(text15.Split('=')[1], out int_0))
		{
			int_0 = 0;
		}
		string text16 = string_1.FirstOrDefault(Class121.class121_0.method_17);
		if (text16 == null)
		{
			int_1 = 0;
		}
		else if (!int.TryParse(text16.Split('=')[1], out int_1))
		{
			int_1 = 0;
		}
		empty = string_1.FirstOrDefault(Class121.class121_0.method_18);
		if (empty != null)
		{
			string_0 = empty.Split('=')[1];
		}
		string text17 = string_1.FirstOrDefault(Class121.class121_0.method_19);
		if (text17 == null)
		{
			int_2 = 0;
		}
		else if (!int.TryParse(text17.Split('=')[1], out int_2))
		{
			int_2 = 0;
		}
	}

	public bool method_1(GClass1 gclass1_0)
	{
		if (ClosePrice == gclass1_0.ClosePrice && !(Expiration != gclass1_0.Expiration) && Lots == gclass1_0.Lots && OpenPrice == gclass1_0.OpenPrice && StopLoss == gclass1_0.StopLoss)
		{
			return TakeProfit != gclass1_0.TakeProfit;
		}
		return true;
	}
}
