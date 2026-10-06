using System;
using System.Runtime.CompilerServices;

internal sealed class Class214 : Class213
{
	private Array array_0;

	private int[] int_1;

	public Class214()
		: base(11)
	{
	}

	public Array method_5()
	{
		return array_0;
	}

	public void method_6(Array array_1)
	{
		array_0 = array_1;
	}

	public int[] method_7()
	{
		return int_1;
	}

	public void method_8(int[] int_2)
	{
		int_1 = int_2;
	}

	[SpecialName]
	public override object vmethod_4()
	{
		return method_5().GetValue(method_7());
	}

	[SpecialName]
	public override void vmethod_5(object object_0)
	{
		method_5().SetValue(object_0, method_7());
	}

	public override Class205 vmethod_3()
	{
		Class214 @class = new Class214();
		@class.method_6(method_5());
		@class.method_8(method_7());
		@class.method_4(method_3());
		@class.method_2(method_1());
		return @class;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		if (class205_0.method_0() != 11)
		{
			throw new ArgumentOutOfRangeException();
		}
		Class214 @class = (Class214)class205_0;
		method_6(@class.method_5());
		method_8(@class.method_7());
		method_4(@class.method_3());
		return this;
	}

	public override bool vmethod_6(Class213 class213_0)
	{
		Class214 @class = (Class214)class213_0;
		if (method_5() == @class.method_5())
		{
			return Class512.smethod_0(method_7(), @class.method_7());
		}
		return false;
	}
}
