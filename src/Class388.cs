using System;
using System.Threading;

internal static class Class388
{
	public static Interface0 smethod_0()
	{
		return smethod_1() ?? new Class169();
	}

	private static Interface0 smethod_1()
	{
		try
		{
			Class544 @class = new Class544();
			if (!smethod_3(@class))
			{
				@class.Dispose();
				return null;
			}
			return @class;
		}
		catch (Exception exception_) when (!smethod_2(exception_))
		{
			return null;
		}
	}

	private static bool smethod_2(Exception exception_0)
	{
		if (!(exception_0 is ThreadAbortException))
		{
			return exception_0 is ThreadInterruptedException;
		}
		return true;
	}

	private static bool smethod_3(Interface0 interface0_0)
	{
		byte[] array = new byte[3] { 0, 130, 255 };
		for (int i = 0; i < array.Length; i++)
		{
			byte byte_ = array[i];
			interface0_0.imethod_2(i, ref byte_);
		}
		if (interface0_0.imethod_0() != array.Length)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < array.Length)
			{
				interface0_0.imethod_1(num, out var byte_2);
				if (byte_2 != array[num])
				{
					break;
				}
				num++;
				continue;
			}
			interface0_0.imethod_3();
			if (interface0_0.imethod_0() != 0)
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
