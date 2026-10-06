using System;
using System.Reflection;

public static class GClass8
{
	public static void smethod_0()
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		try
		{
			Assembly[] array = assemblies;
			foreach (Assembly assembly in array)
			{
				if ((assembly.FullName.Contains(Class439.smethod_0(-435367605)) || assembly.FullName.Contains(Class439.smethod_0(-435367586))) && !assembly.FullName.Contains(Class439.smethod_0(-435285946)))
				{
					break;
				}
			}
		}
		catch
		{
		}
	}

	public static void smethod_1()
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		try
		{
			Assembly[] array = assemblies;
			foreach (Assembly assembly in array)
			{
				if (!assembly.FullName.Contains(Class439.smethod_0(-435367635)) || assembly.FullName.Contains(Class439.smethod_0(-435285933)))
				{
				}
			}
		}
		catch
		{
		}
	}
}
