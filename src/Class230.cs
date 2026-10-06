using System;
using System.Runtime.CompilerServices;

internal sealed class Class230 : Class205
{
	private char char_0;

	public Class230()
		: base(6)
	{
	}

	public char method_3()
	{
		return char_0;
	}

	public void method_4(char char_1)
	{
		char_0 = char_1;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		method_4(Convert.ToChar(object_0));
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 0:
			method_4((char)(int)((Class218)class205_0).method_3());
			break;
		case 1:
			method_4((char)((Class228)class205_0).method_3());
			break;
		case 3:
			method_4((char)((Class221)class205_0).method_3());
			break;
		case 6:
			method_4(((Class230)class205_0).method_3());
			break;
		case 7:
			method_4(Convert.ToChar(((Class223)class205_0).method_3()));
			break;
		case 12:
			method_4((char)((Class231)class205_0).method_3());
			break;
		case 13:
			method_4((char)((Class232)class205_0).method_3());
			break;
		case 14:
			method_4((char)((Class222)class205_0).method_3());
			break;
		case 15:
			method_4(Convert.ToChar(((Class226)class205_0).method_3()));
			break;
		case 16:
			method_4((char)((Class219)class205_0).method_3());
			break;
		case 17:
			method_4((char)((Class217)class205_0).method_3());
			break;
		case 19:
			method_4(Convert.ToChar(((Class220)class205_0).method_3()));
			break;
		case 20:
			method_4((char)(uint)((Class229)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 26:
			method_4((char)((Class206)class205_0).method_3());
			break;
		}
		return this;
	}

	public override Class205 vmethod_3()
	{
		Class230 @class = new Class230();
		@class.method_4(char_0);
		@class.method_2(method_1());
		return @class;
	}
}
