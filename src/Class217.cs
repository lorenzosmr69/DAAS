using System;
using System.Runtime.CompilerServices;

internal sealed class Class217 : Class205
{
	private sbyte sbyte_0;

	public Class217()
		: base(17)
	{
	}

	public sbyte method_3()
	{
		return sbyte_0;
	}

	public void method_4(sbyte sbyte_1)
	{
		sbyte_0 = sbyte_1;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		if (object_0 is byte)
		{
			method_4((sbyte)(byte)object_0);
		}
		else if (object_0 is short)
		{
			method_4((sbyte)(short)object_0);
		}
		else if (object_0 is int)
		{
			method_4((sbyte)(int)object_0);
		}
		else if (object_0 is long)
		{
			method_4((sbyte)(long)object_0);
		}
		else if (object_0 is ushort)
		{
			method_4((sbyte)(ushort)object_0);
		}
		else if (object_0 is uint)
		{
			method_4((sbyte)(uint)object_0);
		}
		else if (object_0 is ulong)
		{
			method_4((sbyte)(ulong)object_0);
		}
		else if (object_0 is float)
		{
			method_4((sbyte)(float)object_0);
		}
		else if (object_0 is double)
		{
			method_4((sbyte)(double)object_0);
		}
		else
		{
			method_4(Convert.ToSByte(object_0));
		}
	}

	public override Class205 vmethod_3()
	{
		Class217 @class = new Class217();
		@class.method_4(sbyte_0);
		@class.method_2(method_1());
		return @class;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 0:
			method_4((sbyte)(int)((Class218)class205_0).method_3());
			break;
		case 1:
			method_4((sbyte)((Class228)class205_0).method_3());
			break;
		case 3:
			method_4((sbyte)((Class221)class205_0).method_3());
			break;
		case 7:
			method_4(Convert.ToSByte(((Class223)class205_0).method_3()));
			break;
		case 8:
			method_4((sbyte)((Class227)class205_0).method_3());
			break;
		case 12:
			method_4((sbyte)((Class231)class205_0).method_3());
			break;
		case 13:
			method_4((sbyte)((Class232)class205_0).method_3());
			break;
		case 14:
			method_4((sbyte)((Class222)class205_0).method_3());
			break;
		case 15:
			method_4(Convert.ToSByte(((Class226)class205_0).method_3()));
			break;
		case 16:
			method_4((sbyte)((Class219)class205_0).method_3());
			break;
		case 17:
			method_4(((Class217)class205_0).method_3());
			break;
		case 19:
			method_4(Convert.ToSByte(((Class220)class205_0).method_3()));
			break;
		case 22:
			method_4((sbyte)((Class207)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 26:
			method_4((sbyte)((Class206)class205_0).method_3());
			break;
		}
		return this;
	}
}
