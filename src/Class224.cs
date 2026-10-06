using System;
using System.Runtime.CompilerServices;

internal sealed class Class224 : Class205
{
	private string string_0;

	public Class224()
		: base(10)
	{
	}

	public string method_3()
	{
		return string_0;
	}

	public void method_4(string string_1)
	{
		string_0 = string_1;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		method_4((string)object_0);
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 10:
			method_4(((Class224)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 7:
			method_4((string)((Class223)class205_0).method_3());
			break;
		}
		return this;
	}

	public override Class205 vmethod_3()
	{
		Class224 @class = new Class224();
		@class.method_4(string_0);
		@class.method_2(method_1());
		return @class;
	}
}
