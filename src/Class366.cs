using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

internal sealed class Class366 : IDisposable, Interface6
{
	private Class99 class99_0;

	private byte[] byte_0;

	private readonly int int_0;

	private readonly int int_1;

	public Class366(Class99 class99_1)
	{
		if (class99_1 == null)
		{
			throw new ArgumentNullException();
		}
		if (class99_1.method_0())
		{
			throw new NotSupportedException();
		}
		class99_0 = class99_1;
		byte_0 = new byte[class99_1.imethod_1()];
		int_0 = method_0();
		int_1 = method_1();
	}

	private int method_0()
	{
		return class99_0.imethod_0();
	}

	private int method_1()
	{
		return class99_0.imethod_1() - 10;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_0()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_1()
	{
		return int_1;
	}

	public int imethod_2(byte[] byte_1, int int_2, int int_3, byte[] byte_2, int int_4, RandomNumberGenerator randomNumberGenerator_0)
	{
		return method_2(byte_1, int_2, int_3, byte_2, int_4, randomNumberGenerator_0);
	}

	private int method_2(byte[] byte_1, int int_2, int int_3, byte[] byte_2, int int_4, RandomNumberGenerator randomNumberGenerator_0)
	{
		int num = class99_0.imethod_1();
		byte[] array = byte_0;
		class99_0.imethod_2(byte_1, int_2, int_3, array, 0, randomNumberGenerator_0);
		byte num2 = array[0];
		bool flag = num2 != 2;
		int num3 = smethod_0(num2, array, 0, num);
		num3++;
		if (flag || num3 < 10)
		{
			throw new InvalidOperationException(Class439.smethod_0(-435408735));
		}
		int num4 = num - num3;
		Buffer.BlockCopy(array, num3, byte_2, int_4, num4);
		return num4;
	}

	private static int smethod_0(byte byte_1, byte[] byte_2, int int_2, int int_3)
	{
		int num = int_2 + 1;
		while (true)
		{
			if (num != int_2 + int_3)
			{
				if (byte_2[num] == 0)
				{
					break;
				}
				num++;
				continue;
			}
			return -1;
		}
		return num;
	}

	public void Dispose()
	{
		if (class99_0 != null)
		{
			class99_0.Dispose();
			class99_0 = null;
		}
	}
}
