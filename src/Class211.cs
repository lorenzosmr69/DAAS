using System;

internal sealed class Class211 : Class209
{
	private int int_1;

	public Class211()
		: base(23)
	{
	}

	public int method_3()
	{
		return int_1;
	}

	public void method_4(int int_2)
	{
		int_1 = int_2;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		if (class205_0.method_0() != 23)
		{
			throw new ArgumentOutOfRangeException();
		}
		method_4(((Class211)class205_0).method_3());
		return this;
	}

	public override Class205 vmethod_3()
	{
		Class211 @class = new Class211();
		@class.method_4(int_1);
		@class.method_2(method_1());
		return @class;
	}
}
