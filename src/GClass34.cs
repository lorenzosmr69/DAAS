using System;

public static class GClass34
{
	public static DateTime smethod_0(double double_0)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		long num = (long)(double_0 * 10000000.0);
		return new DateTime(dateTime.Ticks + num, DateTimeKind.Utc);
	}

	public static double smethod_1(DateTime dateTime_0)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
		return (double)(dateTime_0 - dateTime).Ticks / 10000000.0;
	}
}
