using System;
using System.Runtime.CompilerServices;

internal sealed class Class231 : Class205
{
	private byte byte_0;

	public Class231()
		: base(12)
	{
	}

	public byte method_3()
	{
		return byte_0;
	}

	public void method_4(byte byte_1)
	{
		byte_0 = byte_1;
	}

	public override Class205 vmethod_3()
	{
		Class231 @class = new Class231();
		@class.method_4(byte_0);
		@class.method_2(method_1());
		return @class;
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
			method_4((byte)(short)object_0);
		}
		else if (object_0 is int)
		{
			method_4((byte)(int)object_0);
		}
		else if (object_0 is long)
		{
			method_4((byte)(long)object_0);
		}
		else if (object_0 is ushort)
		{
			method_4((byte)(ushort)object_0);
		}
		else if (object_0 is uint)
		{
			method_4((byte)(uint)object_0);
		}
		else if (object_0 is ulong)
		{
			method_4((byte)(ulong)object_0);
		}
		else if (object_0 is float)
		{
			method_4((byte)(float)object_0);
		}
		else if (object_0 is double)
		{
			method_4((byte)(double)object_0);
		}
		else
		{
			method_4(Convert.ToByte(object_0));
		}
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 0:
			method_4((byte)(int)((Class218)class205_0).method_3());
			break;
		case 1:
			method_4((byte)((Class228)class205_0).method_3());
			break;
		case 3:
			method_4((byte)((Class221)class205_0).method_3());
			break;
		case 7:
			method_4(Convert.ToByte(((Class223)class205_0).method_3()));
			break;
		case 8:
			method_4((byte)((Class227)class205_0).method_3());
			break;
		case 12:
			method_4(((Class231)class205_0).method_3());
			break;
		case 13:
			method_4((byte)((Class232)class205_0).method_3());
			break;
		case 14:
			method_4((byte)((Class222)class205_0).method_3());
			break;
		case 15:
			method_4(Convert.ToByte(((Class226)class205_0).method_3()));
			break;
		case 16:
			method_4((byte)((Class219)class205_0).method_3());
			break;
		case 17:
			method_4((byte)((Class217)class205_0).method_3());
			break;
		case 19:
			method_4(Convert.ToByte(((Class220)class205_0).method_3()));
			break;
		case 20:
			method_4((byte)(uint)((Class229)class205_0).method_3());
			break;
		case 22:
			method_4((byte)((Class207)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 26:
			method_4((byte)((Class206)class205_0).method_3());
			break;
		}
		return this;
	}
}
