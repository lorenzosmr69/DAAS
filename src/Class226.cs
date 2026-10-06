using System;
using System.Runtime.CompilerServices;

internal sealed class Class226 : Class205
{
	private bool bool_0;

	public Class226()
		: base(15)
	{
	}

	public bool method_3()
	{
		return bool_0;
	}

	public void method_4(bool bool_1)
	{
		bool_0 = bool_1;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		method_4(Convert.ToBoolean(object_0));
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 26:
			method_4(Convert.ToBoolean(((Class206)class205_0).method_3()));
			break;
		case 0:
			method_4(Convert.ToBoolean(((Class218)class205_0).method_3()));
			break;
		case 1:
			method_4(Convert.ToBoolean(((Class228)class205_0).method_3()));
			break;
		case 3:
			method_4(Convert.ToBoolean(((Class221)class205_0).method_3()));
			break;
		case 7:
			method_4(Convert.ToBoolean(((Class223)class205_0).method_3()));
			break;
		case 12:
			method_4(Convert.ToBoolean(((Class231)class205_0).method_3()));
			break;
		case 13:
			method_4(Convert.ToBoolean(((Class232)class205_0).method_3()));
			break;
		case 14:
			method_4(Convert.ToBoolean(((Class222)class205_0).method_3()));
			break;
		case 15:
			method_4(((Class226)class205_0).method_3());
			break;
		case 16:
			method_4(Convert.ToBoolean(((Class219)class205_0).method_3()));
			break;
		case 17:
			method_4(Convert.ToBoolean(((Class217)class205_0).method_3()));
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 19:
			method_4(Convert.ToBoolean(((Class220)class205_0).method_3()));
			break;
		case 20:
			method_4(Convert.ToBoolean(((Class229)class205_0).method_3()));
			break;
		}
		return this;
	}

	public override Class205 vmethod_3()
	{
		Class226 @class = new Class226();
		@class.method_4(bool_0);
		@class.method_2(method_1());
		return @class;
	}
}
