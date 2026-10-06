using System;
using System.Collections;
using System.IO;

internal static class Class182
{
	private static readonly Class157 class157_0 = Class157.smethod_18(65537uL);

	private static readonly byte[] byte_0 = smethod_1();

	private static Class99 class99_0;

	private static readonly object object_0 = new object();

	private static bool bool_0;

	private static void smethod_0()
	{
		if (bool_0)
		{
			return;
		}
		lock (object_0)
		{
			if (!bool_0)
			{
				Class157 class157_ = new Class157(1, byte_0);
				Class399 class399_ = new Class399(bool_1: false, class157_, class157_0);
				class99_0 = new Class99(bool_3: true, class399_);
				bool_0 = true;
			}
		}
	}

	private static byte[] smethod_1()
	{
		return null;
	}

	public static bool smethod_2(object object_1, byte[] byte_1, ulong ulong_0, int int_0)
	{
		if (byte_1 == null)
		{
			return false;
		}
		if (smethod_5(object_1))
		{
			return int_0 switch
			{
				0 => false, 
				1 => throw new ArgumentNullException(Class439.smethod_0(-435406139)), 
				2 => throw new NullReferenceException(Class439.smethod_0(-435406139)), 
				_ => throw new ArgumentOutOfRangeException(Class439.smethod_0(-435406127)), 
			};
		}
		smethod_0();
		byte[] byte_2 = Class496.smethod_0(object_1, ulong_0, class99_0, null);
		return smethod_3(byte_1, byte_2);
	}

	private static bool smethod_3(byte[] byte_1, byte[] byte_2)
	{
		if (byte_1.Length != byte_2.Length)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < byte_1.Length)
			{
				if (byte_1[num] != byte_2[num])
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	public static byte[] smethod_4(object[] object_1, byte[] byte_1, ulong ulong_0)
	{
		if (object_1 == null)
		{
			throw new ArgumentNullException(Class439.smethod_0(-435406152));
		}
		if (byte_1 == null)
		{
			throw new ArgumentNullException(Class439.smethod_0(-435406153));
		}
		byte[] array2;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			for (int i = 0; i < object_1.Length; i++)
			{
				byte[] array = Class496.smethod_3(object_1[i]);
				memoryStream.Write(array, 0, array.Length);
			}
			array2 = memoryStream.ToArray();
		}
		return new Class251(array2, (long)ulong_0).method_2(byte_1);
	}

	internal static bool smethod_5(object object_1)
	{
		if (object_1 == null)
		{
			return true;
		}
		if (!(object_1 is string) && object_1 is IEnumerable enumerable)
		{
			foreach (object item in enumerable)
			{
				if (smethod_5(item))
				{
					return true;
				}
			}
		}
		return false;
	}
}
