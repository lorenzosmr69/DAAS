using System;
using IBApi;

internal sealed class Class521 : Class520
{
	private long long_0;

	public Class521(int int_2, long long_1, double double_4, double double_5, double double_6, double double_7, decimal decimal_2, decimal decimal_3, int int_3)
		: base(int_2, new Bar(smethod_0(long_1).ToString(Class439.smethod_0(-435278083)), double_4, double_5, double_6, double_7, decimal_2, int_3, decimal_3))
	{
		method_21(long_1);
	}

	public long method_20()
	{
		return long_0;
	}

	public void method_21(long long_1)
	{
		long_0 = long_1;
	}

	private static DateTime smethod_0(long long_1)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(long_1);
	}
}
