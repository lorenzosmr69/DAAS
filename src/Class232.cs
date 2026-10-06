using System;
using System.Runtime.CompilerServices;

internal sealed class Class232 : Class205
{
	private long long_0;

	public Class232()
		: base(13)
	{
	}

	public Class232(long long_1)
		: this()
	{
		long_0 = long_1;
	}

	public long method_3()
	{
		return long_0;
	}

	public void method_4(long long_1)
	{
		long_0 = long_1;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		if (object_0 is ulong)
		{
			method_4((long)(ulong)object_0);
		}
		else if (object_0 is float)
		{
			method_4((long)(float)object_0);
		}
		else if (object_0 is double)
		{
			method_4((long)(double)object_0);
		}
		else
		{
			method_4(Convert.ToInt64(object_0));
		}
	}

	public override Class205 vmethod_3()
	{
		Class232 @class = new Class232();
		@class.method_4(long_0);
		@class.method_2(method_1());
		return @class;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 0:
			method_4((long)((Class218)class205_0).method_3());
			break;
		case 1:
			method_4(((Class228)class205_0).method_3());
			break;
		case 3:
			method_4(((Class221)class205_0).method_3());
			break;
		case 7:
			method_4(Convert.ToInt64(((Class223)class205_0).method_3()));
			break;
		case 8:
			method_4((long)((Class227)class205_0).method_3());
			break;
		case 12:
			method_4(((Class231)class205_0).method_3());
			break;
		case 13:
			method_4(((Class232)class205_0).method_3());
			break;
		case 14:
			method_4((long)((Class222)class205_0).method_3());
			break;
		case 15:
			method_4(Convert.ToByte(((Class226)class205_0).method_3()));
			break;
		case 16:
			method_4(((Class219)class205_0).method_3());
			break;
		case 17:
			method_4(((Class217)class205_0).method_3());
			break;
		case 19:
			method_4(Convert.ToInt64(((Class220)class205_0).method_3()));
			break;
		case 20:
			method_4((long)(ulong)((Class229)class205_0).method_3());
			break;
		case 22:
			method_4((long)((Class207)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 26:
			method_4(((Class206)class205_0).method_3());
			break;
		}
		return this;
	}
}
