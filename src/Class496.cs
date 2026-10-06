using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Text;

internal static class Class496
{
	public static byte[] smethod_0(object object_0, ulong ulong_0, Interface6 interface6_0, RandomNumberGenerator randomNumberGenerator_0)
	{
		return smethod_1(smethod_3(object_0), smethod_9(ulong_0), interface6_0, randomNumberGenerator_0);
	}

	public static byte[] smethod_1(byte[] byte_0, byte[] byte_1, Interface6 interface6_0, RandomNumberGenerator randomNumberGenerator_0)
	{
		int num = byte_0.Length;
		if (num == 0)
		{
			throw new ArgumentException();
		}
		int num2 = interface6_0.imethod_0();
		int num3 = interface6_0.imethod_1();
		int num4 = num % num2;
		int num5 = (num + (num2 - 1)) / num2;
		byte[] array;
		if (num4 == 0)
		{
			array = new byte[num];
			Buffer.BlockCopy(byte_0, 0, array, 0, num);
		}
		else
		{
			int int_ = smethod_2(num4);
			byte[] bytes = new Class484(byte_0, byte_1, int_).GetBytes(num2);
			if (num5 == 1)
			{
				array = bytes;
			}
			else
			{
				array = new byte[num2 * num5];
				Buffer.BlockCopy(bytes, 0, array, num2 * (num5 - 1), num2);
			}
			Buffer.BlockCopy(byte_0, 0, array, 0, byte_0.Length);
		}
		Class460.smethod_1(array, 0, array.Length / 4 * 4, byte_1);
		byte[] array2 = new byte[interface6_0.imethod_1() * num5];
		for (int i = 0; i < num5; i++)
		{
			interface6_0.imethod_2(array, num2 * i, num2, array2, num3 * i, randomNumberGenerator_0);
		}
		return array2;
	}

	private static int smethod_2(int int_0)
	{
		if (int_0 < 8)
		{
			return 200;
		}
		return 1;
	}

	public static byte[] smethod_3(object object_0)
	{
		if (object_0 is sbyte b2)
		{
			return new byte[1] { (byte)b2 };
		}
		if (object_0 is byte b3)
		{
			return new byte[1] { b3 };
		}
		if (object_0 is short short_)
		{
			return smethod_4(short_);
		}
		if (object_0 is ushort ushort_)
		{
			return smethod_5(ushort_);
		}
		if (object_0 is int int_)
		{
			return smethod_6(int_);
		}
		if (object_0 is uint uint_)
		{
			return smethod_7(uint_);
		}
		if (object_0 is long long_)
		{
			return smethod_8(long_);
		}
		if (object_0 is ulong ulong_)
		{
			return smethod_9(ulong_);
		}
		if (!(object_0 is byte[] result))
		{
			if (!(object_0 is string s))
			{
				if (!(object_0 is IEnumerable enumerable))
				{
					throw new ArgumentOutOfRangeException(Class439.smethod_0(-435408840));
				}
				MemoryStream memoryStream = new MemoryStream();
				foreach (object item in enumerable)
				{
					byte[] array = smethod_3(item);
					memoryStream.Write(array, 0, array.Length);
				}
				return memoryStream.ToArray();
			}
			return Encoding.Unicode.GetBytes(s);
		}
		return result;
	}

	private static byte[] smethod_4(short short_0)
	{
		return smethod_5((ushort)short_0);
	}

	private static byte[] smethod_5(ushort ushort_0)
	{
		byte[] array = new byte[2];
		array[1] = (byte)ushort_0;
		array[0] = (byte)(ushort_0 >> 8);
		return array;
	}

	private static byte[] smethod_6(int int_0)
	{
		return smethod_7((uint)int_0);
	}

	private static byte[] smethod_7(uint uint_0)
	{
		byte[] array = new byte[4];
		array[3] = (byte)uint_0;
		array[2] = (byte)(uint_0 >> 8);
		array[1] = (byte)(uint_0 >> 16);
		array[0] = (byte)(uint_0 >> 24);
		return array;
	}

	private static byte[] smethod_8(long long_0)
	{
		return smethod_9((ulong)long_0);
	}

	private static byte[] smethod_9(ulong ulong_0)
	{
		byte[] array = new byte[8];
		array[7] = (byte)ulong_0;
		array[6] = (byte)(ulong_0 >> 8);
		array[5] = (byte)(ulong_0 >> 16);
		array[4] = (byte)(ulong_0 >> 24);
		array[3] = (byte)(ulong_0 >> 32);
		array[2] = (byte)(ulong_0 >> 40);
		array[1] = (byte)(ulong_0 >> 48);
		array[0] = (byte)(ulong_0 >> 56);
		return array;
	}
}
