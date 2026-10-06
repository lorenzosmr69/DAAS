using System;
using System.Collections.Generic;
using System.Reflection;

internal static class Class200
{
	private sealed class Class201
	{
		private readonly string string_0;

		private volatile Assembly assembly_0;

		internal Class201(string string_1)
		{
			string_0 = string_1;
		}

		internal Assembly method_0()
		{
			if ((object)assembly_0 == null)
			{
				lock (this)
				{
					if ((object)assembly_0 == null)
					{
						assembly_0 = smethod_0(string_0);
					}
				}
			}
			return assembly_0;
		}

		private static Assembly smethod_0(string string_1)
		{
			return Class431.smethod_3(string_1) ?? Assembly.Load(string_1);
		}
	}

	private static readonly Assembly assembly_0;

	private static volatile Dictionary<string, Class201> dictionary_0;

	[ThreadStatic]
	private static bool bool_0;

	static Class200()
	{
		assembly_0 = typeof(Class200).Assembly;
	}

	internal static void smethod_0()
	{
		AppDomain.CurrentDomain.ResourceResolve += smethod_1;
	}

	private static Assembly smethod_1(object object_0, ResolveEventArgs resolveEventArgs_0)
	{
		if ((object)resolveEventArgs_0.RequestingAssembly != assembly_0)
		{
			return null;
		}
		if (bool_0)
		{
			return null;
		}
		return smethod_2(resolveEventArgs_0.Name);
	}

	private static Assembly smethod_2(string string_0)
	{
		bool_0 = true;
		try
		{
			smethod_3();
			if (!dictionary_0.TryGetValue(string_0, out var value))
			{
				return null;
			}
			return value.method_0();
		}
		finally
		{
			bool_0 = false;
		}
	}

	private static void smethod_3()
	{
		if (dictionary_0 != null)
		{
			return;
		}
		lock (assembly_0)
		{
			if (dictionary_0 != null)
			{
				return;
			}
			string text = Class439.smethod_0(-435268332);
			string[] array = text.Split(':');
			int num = array.Length;
			Dictionary<string, Class201> dictionary = new Dictionary<string, Class201>(76, StringComparer.Ordinal);
			for (int i = 0; i != num; i++)
			{
				string text2 = array[i];
				string[] array2 = text2.Split('|');
				Class201 value = new Class201(array2[0]);
				int num2 = array2.Length;
				for (int j = 1; j != num2; j++)
				{
					string key = array2[j];
					dictionary.Add(key, value);
				}
			}
			dictionary_0 = dictionary;
		}
	}
}
