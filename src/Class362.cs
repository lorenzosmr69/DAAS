using System;
using System.Reflection;

internal static class Class362
{
	private static readonly Assembly assembly_0;

	static Class362()
	{
		assembly_0 = typeof(Class362).Assembly;
	}

	private static string[] smethod_0(Assembly assembly_1)
	{
		string[] array = assembly_1.GetManifestResourceNames();
		if ((object)assembly_1 != assembly_0)
		{
			return array;
		}
		string text = Class439.smethod_0(-435268327);
		string[] array2 = text.Split('|');
		int num = array.Length;
		int num2 = array2.Length;
		Array.Resize(ref array, num + num2);
		for (int i = 0; i != num2; i++)
		{
			array[num + i] = array2[i];
		}
		return array;
	}

	internal static string[] smethod_1(Assembly assembly_1)
	{
		return smethod_0(assembly_1);
	}
}
