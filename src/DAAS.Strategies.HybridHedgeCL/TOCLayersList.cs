using System;
using System.Collections.Generic;
using Microsoft.Win32;

namespace DAAS.Strategies.HybridHedgeCL;

[Serializable]
public class TOCLayersList : List<TOCLevel>
{
	[Serializable]
	private sealed class Class612
	{
		public static readonly Class612 class612_0 = new Class612();

		public static Comparison<TOCLevel> comparison_0;

		internal int method_0(TOCLevel toclevel_0, TOCLevel toclevel_1)
		{
			return toclevel_0.NumLayer.CompareTo(toclevel_1.NumLayer);
		}
	}

	public TOCLayersList()
	{
	}

	public TOCLayersList(List<TOCLevel> srcList)
	{
		foreach (TOCLevel src in srcList)
		{
			Add(new TOCLevel(src));
		}
	}

	public void SaveToRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(AppKey + Class439.smethod_0(-435330447), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
		}
		for (int i = 0; i < base.Count; i++)
		{
			base[i].method_0(AppKey + Class439.smethod_0(-435330472) + i);
		}
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(AppKey + Class439.smethod_0(-435330447));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Length; i++)
			{
				TOCLevel tOCLevel = new TOCLevel();
				tOCLevel.method_2(AppKey + Class439.smethod_0(-435330502) + subKeyNames[i]);
				Add(tOCLevel);
			}
			Sort(Class612.class612_0.method_0);
		}
	}
}
