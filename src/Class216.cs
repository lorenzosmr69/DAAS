using System;
using System.Runtime.CompilerServices;

internal sealed class Class216 : Class205
{
	private Array array_0;

	public Class216()
		: base(9)
	{
	}

	public Array method_3()
	{
		return array_0;
	}

	public void method_4(Array array_1)
	{
		array_0 = array_1;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		method_4((Array)object_0);
	}

	public override Class205 vmethod_3()
	{
		Class216 @class = new Class216();
		@class.method_4(array_0);
		@class.method_2(method_1());
		return @class;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 9:
			method_4(((Class216)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 7:
			method_4((Array)((Class223)class205_0).method_3());
			break;
		}
		return this;
	}
}
