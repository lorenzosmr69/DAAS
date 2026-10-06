using System;

internal sealed class Class210 : Class209
{
	private Class205 class205_0;

	public Class210()
		: base(2)
	{
	}

	public Class205 method_3()
	{
		return class205_0;
	}

	public void method_4(Class205 class205_1)
	{
		class205_0 = class205_1;
	}

	public override Class205 vmethod_2(Class205 class205_1)
	{
		method_2(class205_1.method_1());
		if (class205_1.method_0() != 2)
		{
			throw new ArgumentOutOfRangeException();
		}
		method_4(((Class210)class205_1).method_3());
		return this;
	}

	public override Class205 vmethod_3()
	{
		Class210 @class = new Class210();
		@class.method_4(method_3());
		@class.method_2(method_1());
		return @class;
	}
}
