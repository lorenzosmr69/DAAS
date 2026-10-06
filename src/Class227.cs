using System;
using System.Runtime.CompilerServices;

internal sealed class Class227 : Class205
{
	private double double_0;

	public Class227()
		: base(8)
	{
	}

	public double method_3()
	{
		return double_0;
	}

	public void method_4(double double_1)
	{
		double_0 = double_1;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		method_4(Convert.ToDouble(object_0));
	}

	public override Class205 vmethod_3()
	{
		Class227 @class = new Class227();
		@class.method_4(double_0);
		@class.method_2(method_1());
		return @class;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 26:
			method_4(((Class206)class205_0).method_3());
			break;
		case 22:
			method_4(((Class207)class205_0).method_3());
			break;
		case 1:
			method_4(((Class228)class205_0).method_3());
			break;
		case 3:
			method_4(((Class221)class205_0).method_3());
			break;
		case 7:
			method_4((double)((Class223)class205_0).method_3());
			break;
		case 8:
			method_4(((Class227)class205_0).method_3());
			break;
		case 12:
			method_4((int)((Class231)class205_0).method_3());
			break;
		case 13:
			method_4(((Class232)class205_0).method_3());
			break;
		case 14:
			method_4(((Class222)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 16:
			method_4((int)((Class219)class205_0).method_3());
			break;
		case 17:
			method_4(((Class217)class205_0).method_3());
			break;
		}
		return this;
	}
}
