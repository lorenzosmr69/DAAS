using System;
using System.Runtime.CompilerServices;

internal sealed class Class206 : Class205
{
	private short short_0;

	public Class206()
		: base(26)
	{
	}

	public short method_3()
	{
		return short_0;
	}

	public void method_4(short short_1)
	{
		short_0 = short_1;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		if (object_0 is int)
		{
			method_4((short)(int)object_0);
		}
		else if (object_0 is long)
		{
			method_4((short)(long)object_0);
		}
		else if (object_0 is ushort)
		{
			method_4((short)(ushort)object_0);
		}
		else if (object_0 is uint)
		{
			method_4((short)(uint)object_0);
		}
		else if (object_0 is ulong)
		{
			method_4((short)(ulong)object_0);
		}
		else if (object_0 is float)
		{
			method_4((short)(float)object_0);
		}
		else if (object_0 is double)
		{
			method_4((short)(double)object_0);
		}
		else
		{
			method_4(Convert.ToInt16(object_0));
		}
	}

	public override Class205 vmethod_3()
	{
		Class206 @class = new Class206();
		@class.method_4(short_0);
		@class.method_2(method_1());
		return @class;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 0:
			method_4((short)(int)((Class218)class205_0).method_3());
			break;
		case 1:
			method_4((short)((Class228)class205_0).method_3());
			break;
		case 3:
			method_4((short)((Class221)class205_0).method_3());
			break;
		case 7:
			method_4(Convert.ToInt16(((Class223)class205_0).method_3()));
			break;
		case 8:
			method_4((short)((Class227)class205_0).method_3());
			break;
		case 12:
			method_4(((Class231)class205_0).method_3());
			break;
		case 13:
			method_4((short)((Class232)class205_0).method_3());
			break;
		case 14:
			method_4((short)((Class222)class205_0).method_3());
			break;
		case 15:
			method_4(Convert.ToByte(((Class226)class205_0).method_3()));
			break;
		case 16:
			method_4((short)((Class219)class205_0).method_3());
			break;
		case 17:
			method_4(((Class217)class205_0).method_3());
			break;
		case 19:
			method_4(Convert.ToInt16(((Class220)class205_0).method_3()));
			break;
		case 22:
			method_4((short)((Class207)class205_0).method_3());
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
