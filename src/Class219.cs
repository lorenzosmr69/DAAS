using System;
using System.Runtime.CompilerServices;

internal sealed class Class219 : Class205
{
	private ushort ushort_0;

	public Class219()
		: base(16)
	{
	}

	public ushort method_3()
	{
		return ushort_0;
	}

	public void method_4(ushort ushort_1)
	{
		ushort_0 = ushort_1;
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
			method_4((ushort)(short)object_0);
		}
		else if (object_0 is int)
		{
			method_4((ushort)(int)object_0);
		}
		else if (object_0 is long)
		{
			method_4((ushort)(long)object_0);
		}
		else if (object_0 is uint)
		{
			method_4((ushort)(uint)object_0);
		}
		else if (object_0 is ulong)
		{
			method_4((ushort)(ulong)object_0);
		}
		else if (object_0 is float)
		{
			method_4((ushort)(float)object_0);
		}
		else if (object_0 is double)
		{
			method_4((ushort)(double)object_0);
		}
		else
		{
			method_4(Convert.ToUInt16(object_0));
		}
	}

	public override Class205 vmethod_3()
	{
		Class219 @class = new Class219();
		@class.method_4(ushort_0);
		@class.method_2(method_1());
		return @class;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 0:
			method_4((ushort)(int)((Class218)class205_0).method_3());
			break;
		case 1:
			method_4((ushort)((Class228)class205_0).method_3());
			break;
		case 3:
			method_4((ushort)((Class221)class205_0).method_3());
			break;
		case 7:
			method_4(Convert.ToUInt16(((Class223)class205_0).method_3()));
			break;
		case 8:
			method_4((ushort)((Class227)class205_0).method_3());
			break;
		case 12:
			method_4(((Class231)class205_0).method_3());
			break;
		case 13:
			method_4((ushort)((Class232)class205_0).method_3());
			break;
		case 14:
			method_4((ushort)((Class222)class205_0).method_3());
			break;
		case 15:
			method_4(Convert.ToByte(((Class226)class205_0).method_3()));
			break;
		case 16:
			method_4(((Class219)class205_0).method_3());
			break;
		case 17:
			method_4((ushort)((Class217)class205_0).method_3());
			break;
		case 19:
			method_4(Convert.ToUInt16(((Class220)class205_0).method_3()));
			break;
		case 20:
			method_4((ushort)(uint)((Class229)class205_0).method_3());
			break;
		case 22:
			method_4((ushort)((Class207)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 26:
			method_4((ushort)((Class206)class205_0).method_3());
			break;
		}
		return this;
	}
}
