using System;
using System.Runtime.CompilerServices;

internal sealed class Class221 : Class205
{
	private uint uint_0;

	public Class221()
		: base(3)
	{
	}

	public uint method_3()
	{
		return uint_0;
	}

	public void method_4(uint uint_1)
	{
		uint_0 = uint_1;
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
			method_4((uint)(short)object_0);
		}
		else if (object_0 is int)
		{
			method_4((uint)(int)object_0);
		}
		else if (object_0 is long)
		{
			method_4((uint)(long)object_0);
		}
		else if (object_0 is ulong)
		{
			method_4((uint)(ulong)object_0);
		}
		else if (object_0 is float)
		{
			method_4((uint)(float)object_0);
		}
		else if (object_0 is double)
		{
			method_4((uint)(double)object_0);
		}
		else
		{
			method_4(Convert.ToUInt32(object_0));
		}
	}

	public override Class205 vmethod_3()
	{
		Class221 @class = new Class221();
		@class.method_4(uint_0);
		@class.method_2(method_1());
		return @class;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 0:
			method_4((uint)(int)((Class218)class205_0).method_3());
			break;
		case 1:
			method_4((uint)((Class228)class205_0).method_3());
			break;
		case 3:
			method_4(((Class221)class205_0).method_3());
			break;
		case 7:
			method_4(Convert.ToUInt32(((Class223)class205_0).method_3()));
			break;
		case 8:
			method_4((uint)((Class227)class205_0).method_3());
			break;
		case 12:
			method_4(((Class231)class205_0).method_3());
			break;
		case 13:
			method_4((uint)((Class232)class205_0).method_3());
			break;
		case 14:
			method_4((uint)((Class222)class205_0).method_3());
			break;
		case 15:
			method_4(Convert.ToByte(((Class226)class205_0).method_3()));
			break;
		case 16:
			method_4(((Class219)class205_0).method_3());
			break;
		case 17:
			method_4((uint)((Class217)class205_0).method_3());
			break;
		case 19:
			method_4(Convert.ToUInt32(((Class220)class205_0).method_3()));
			break;
		case 20:
			method_4((uint)((Class229)class205_0).method_3());
			break;
		case 22:
			method_4((uint)((Class207)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 26:
			method_4((uint)((Class206)class205_0).method_3());
			break;
		}
		return this;
	}
}
