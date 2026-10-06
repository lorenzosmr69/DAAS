using System;
using System.Reflection;
using System.Security;

internal static class Class161
{
	private static readonly bool bool_0;

	static Class161()
	{
		bool_0 = smethod_0();
	}

	private static bool smethod_0()
	{
		try
		{
			if (Environment.Version.Major < 4)
			{
				return false;
			}
			Assembly assembly = typeof(Class284).Assembly;
			Assembly assembly2 = typeof(SecurityCriticalAttribute).Assembly;
			bool result = false;
			object[] customAttributes = assembly.GetCustomAttributes(inherit: false);
			int num = 0;
			while (true)
			{
				if (num < customAttributes.Length)
				{
					object obj = customAttributes[num];
					if (obj is AllowPartiallyTrustedCallersAttribute)
					{
						result = true;
					}
					else
					{
						Type type = obj.GetType();
						if (type.Assembly == assembly2 && Class439.smethod_0(-435405890).Equals(type.FullName, StringComparison.Ordinal) && (byte)type.GetProperty(Class439.smethod_0(-435405973)).GetValue(obj, null) != 2)
						{
							break;
						}
					}
					num++;
					continue;
				}
				return result;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static bool smethod_1()
	{
		return bool_0;
	}
}
