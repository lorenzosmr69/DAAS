using System;
using System.Collections.Generic;
using System.Linq;

internal static class Class333
{
	private static readonly List<short> list_0;

	private static List<short> list_1;

	private static int int_0;

	private static readonly Random random_0;

	static Class333()
	{
		random_0 = new Random();
		list_0 = new List<short>();
		list_1 = new List<short>();
		for (int i = 0; i <= 32767; i++)
		{
			list_0.Add((short)i);
		}
	}

	public static int smethod_0()
	{
		if (list_1.Count == 0)
		{
			if (list_0.Count == 0)
			{
				throw new Exception(Class439.smethod_0(-435401081));
			}
			int index = random_0.Next(list_0.Count);
			int_0 = list_0[index];
			list_0.RemoveAt(index);
			list_1 = new List<short>();
			for (int i = 0; i <= 32767; i++)
			{
				list_1.Add((short)i);
			}
		}
		int index2 = random_0.Next(list_1.Count);
		short num = list_1[index2];
		list_1.RemoveAt(index2);
		return BitConverter.ToInt32(BitConverter.GetBytes(num + int_0 * 32768).Reverse().ToArray(), 0);
	}
}
