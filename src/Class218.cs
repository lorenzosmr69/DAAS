using System;
using System.Runtime.CompilerServices;

internal sealed class Class218 : Class205
{
	private IntPtr intptr_0;

	public Class218()
		: base(0)
	{
	}

	public IntPtr method_3()
	{
		return intptr_0;
	}

	public void method_4(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	public override Class205 vmethod_3()
	{
		Class218 @class = new Class218();
		@class.method_4(intptr_0);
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
		method_4((IntPtr)object_0);
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 0:
			method_4(((Class218)class205_0).method_3());
			break;
		case 1:
			method_4((IntPtr)((Class228)class205_0).method_3());
			break;
		case 3:
			method_4((IntPtr)((Class221)class205_0).method_3());
			break;
		case 7:
			method_4((IntPtr)((Class223)class205_0).method_3());
			break;
		case 8:
			method_4((IntPtr)(long)((Class227)class205_0).method_3());
			break;
		case 12:
			method_4((IntPtr)((Class231)class205_0).method_3());
			break;
		case 13:
			method_4((IntPtr)((Class232)class205_0).method_3());
			break;
		case 14:
			method_4((IntPtr)(long)((Class222)class205_0).method_3());
			break;
		case 16:
			method_4((IntPtr)((Class219)class205_0).method_3());
			break;
		case 17:
			method_4((IntPtr)((Class217)class205_0).method_3());
			break;
		case 19:
			method_4(new IntPtr(Convert.ToInt64(((Class220)class205_0).method_3())));
			break;
		case 21:
		{
			Class225 @class = (Class225)class205_0;
			method_4(@class.method_5());
			break;
		}
		case 22:
			method_4((IntPtr)(long)((Class207)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 26:
			method_4((IntPtr)((Class206)class205_0).method_3());
			break;
		}
		return this;
	}
}
