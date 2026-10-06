using System;
using System.Runtime.CompilerServices;

internal sealed class Class222 : Class205
{
	private ulong ulong_0;

	public Class222()
		: base(14)
	{
	}

	public ulong method_3()
	{
		return ulong_0;
	}

	public void method_4(ulong ulong_1)
	{
		ulong_0 = ulong_1;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		if (object_0 is short)
		{
			method_4((ulong)(short)object_0);
		}
		else if (object_0 is int)
		{
			method_4((ulong)(int)object_0);
		}
		else if (object_0 is long)
		{
			method_4((ulong)(long)object_0);
		}
		else if (object_0 is float)
		{
			method_4((ulong)(float)object_0);
		}
		else if (object_0 is double)
		{
			method_4((ulong)(double)object_0);
		}
		else
		{
			method_4(Convert.ToUInt64(object_0));
		}
	}

	public override Class205 vmethod_3()
	{
		Class222 @class = new Class222();
		@class.method_4(ulong_0);
		@class.method_2(method_1());
		return @class;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 0:
			method_4((ulong)(long)((Class218)class205_0).method_3());
			break;
		case 1:
			method_4((ulong)((Class228)class205_0).method_3());
			break;
		case 3:
			method_4(((Class221)class205_0).method_3());
			break;
		case 7:
			method_4(Convert.ToUInt64(((Class223)class205_0).method_3()));
			break;
		case 8:
			method_4((ulong)((Class227)class205_0).method_3());
			break;
		case 12:
			method_4(((Class231)class205_0).method_3());
			break;
		case 13:
			method_4((ulong)((Class232)class205_0).method_3());
			break;
		case 14:
			method_4(((Class222)class205_0).method_3());
			break;
		case 15:
			method_4(Convert.ToByte(((Class226)class205_0).method_3()));
			break;
		case 16:
			method_4(((Class219)class205_0).method_3());
			break;
		case 17:
			method_4((ulong)((Class217)class205_0).method_3());
			break;
		case 19:
			method_4(Convert.ToUInt64(((Class220)class205_0).method_3()));
			break;
		case 20:
			method_4((ulong)((Class229)class205_0).method_3());
			break;
		case 22:
			method_4((ulong)((Class207)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 26:
			method_4((ulong)((Class206)class205_0).method_3());
			break;
		}
		return this;
	}
}
