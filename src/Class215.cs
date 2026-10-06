using System;
using System.Runtime.CompilerServices;

internal sealed class Class215 : Class213
{
	private Array array_0;

	private long long_0;

	public Class215()
		: base(24)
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

	public long method_7()
	{
		return long_0;
	}

	public void method_8(long long_1)
	{
		long_0 = long_1;
	}

	[SpecialName]
	public override object vmethod_4()
	{
		return array_0.GetValue(long_0);
	}

	[SpecialName]
	public override void vmethod_5(object object_0)
	{
		array_0.SetValue(object_0, long_0);
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		if (class205_0.method_0() != 24)
		{
			throw new ArgumentOutOfRangeException();
		}
		Class215 @class = (Class215)class205_0;
		method_6(@class.method_5());
		method_8(@class.method_7());
		method_4(@class.method_3());
		return this;
	}

	public override Class205 vmethod_3()
	{
		Class215 @class = new Class215();
		@class.method_6(array_0);
		@class.method_8(long_0);
		@class.method_4(method_3());
		@class.method_2(method_1());
		return @class;
	}

	public override bool vmethod_6(Class213 class213_0)
	{
		Class215 @class = (Class215)class213_0;
		if (method_7() == @class.method_7())
		{
			return method_5() == @class.method_5();
		}
		return false;
	}
}
