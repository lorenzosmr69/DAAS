using System;
using System.Threading;
using TradingAPI.MT4Server;

public sealed class GClass79
{
	public GClass65 gclass65_0;

	public GClass39 gclass39_0;

	public GClass1 gclass1_0;

	public int int_0 = 40000;

	public bool bool_0;

	public ConnectEventHandler connectEventHandler_0;

	public DisconnectEventHandler disconnectEventHandler_0;

	public OrderProgressEventHandler orderProgressEventHandler_0;

	private volatile int int_1 = 1;

	public bool bool_1;

	public int method_0(string string_0, Op op_0, double double_0, double double_1, int int_2, double double_2, double double_3, string string_1, int int_3, DateTime dateTime_0)
	{
		if (bool_1)
		{
			throw new Exception(Class439.smethod_0(-435287440));
		}
		int result = int_1++;
		string text = Class439.smethod_0(-435287512);
		string text2 = text;
		string text3 = Class439.smethod_0(-435287327);
		int num = (int)op_0;
		text = text2 + text3 + num + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287300) + string_0 + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287349) + double_0.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287354) + int_3 + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287331) + string_1 + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287384) + double_2.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435279077) + double_3.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287385) + double_1.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435279517) + result + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287451) + int_2 + Class439.smethod_0(-435388342);
		text += Class439.smethod_0(-435405166);
		if (!gclass65_0.method_0(text))
		{
			throw new Exception(Class439.smethod_0(-435287516));
		}
		bool_1 = true;
		return result;
	}

	public Order method_1(string string_0, Op op_0, double double_0, double double_1, int int_2, double double_2, double double_3, string string_1, int int_3, DateTime dateTime_0)
	{
		int num = method_0(string_0, op_0, double_0, double_1, int_2, double_2, double_3, string_1, int_3, dateTime_0);
		if (num < 0)
		{
			return null;
		}
		DateTime now = DateTime.Now;
		while (true)
		{
			if ((DateTime.Now - now).TotalMilliseconds < (double)int_0)
			{
				if (gclass1_0 != null && gclass1_0.int_0 == num)
				{
					break;
				}
				Thread.Sleep(10);
				continue;
			}
			return null;
		}
		if (gclass1_0.int_1 == 11)
		{
			return gclass1_0;
		}
		return null;
	}

	public int method_2(string string_0, int int_2, double double_0, double double_1, int int_3)
	{
		if (bool_1)
		{
			throw new Exception(Class439.smethod_0(-435287440));
		}
		int result = int_1++;
		string text = Class439.smethod_0(-435287552);
		text = text + Class439.smethod_0(-435282295) + int_2 + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287300) + string_0 + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287349) + double_0.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287415) + double_1.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435279517) + result + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287451) + int_3 + Class439.smethod_0(-435388342);
		text += Class439.smethod_0(-435405166);
		if (!gclass65_0.method_0(text))
		{
			throw new Exception(Class439.smethod_0(-435287516));
		}
		bool_1 = true;
		return result;
	}

	public Order method_3(string string_0, int int_2, double double_0, double double_1, int int_3)
	{
		int num = method_2(string_0, int_2, double_0, double_1, int_3);
		if (num < 0)
		{
			return null;
		}
		DateTime now = DateTime.Now;
		while (true)
		{
			if ((DateTime.Now - now).TotalMilliseconds < (double)int_0)
			{
				if (gclass1_0 != null && gclass1_0.int_0 == num)
				{
					break;
				}
				Thread.Sleep(10);
				continue;
			}
			return null;
		}
		if (gclass1_0.int_1 == 12)
		{
			return gclass1_0;
		}
		return null;
	}

	public int method_4(Op op_0, int int_2, double double_0, double double_1, double double_2, DateTime dateTime_0)
	{
		if (bool_1)
		{
			throw new Exception(Class439.smethod_0(-435287440));
		}
		int result = int_1++;
		string text = Class439.smethod_0(-435287524);
		text = text + Class439.smethod_0(-435282295) + int_2 + Class439.smethod_0(-435388342);
		string text2 = text;
		string text3 = Class439.smethod_0(-435287327);
		int num = (int)op_0;
		text = text2 + text3 + num + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287384) + double_1.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435279077) + double_2.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287385) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435279517) + result + Class439.smethod_0(-435388342);
		text += Class439.smethod_0(-435405166);
		if (!gclass65_0.method_0(text))
		{
			throw new Exception(Class439.smethod_0(-435287516));
		}
		bool_1 = true;
		return result;
	}

	public int method_5(string string_0, int int_2, int int_3)
	{
		int result = int_1++;
		string text = Class439.smethod_0(-435286552);
		text = text + Class439.smethod_0(-435282295) + int_2 + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435287300) + string_0 + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435282300) + int_3 + Class439.smethod_0(-435388342);
		text = text + Class439.smethod_0(-435279517) + result + Class439.smethod_0(-435388342);
		text += Class439.smethod_0(-435405166);
		if (!gclass65_0.method_0(text))
		{
			return -1;
		}
		bool_1 = true;
		return result;
	}
}
