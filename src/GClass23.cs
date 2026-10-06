using System;
using System.IO;
using System.Reflection;

public static class GClass23
{
	public static void smethod_0<T>(T gparam_0, string string_0) where T : struct
	{
		StreamWriter streamWriter = new StreamWriter(string_0);
		try
		{
			streamWriter.WriteLine(Class439.smethod_0(-435387982) + typeof(T).Name);
			FieldInfo[] fields = typeof(T).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				object value = fieldInfo.GetValue(gparam_0);
				streamWriter.WriteLine(string.Format(Class439.smethod_0(-435388019), fieldInfo.Name, value));
			}
		}
		finally
		{
			((IDisposable)streamWriter).Dispose();
		}
	}
}
