using System;
using System.Collections.Generic;
using Microsoft.Win32;

namespace DAAS.Strategies.HybridHedgeCL;

[Serializable]
public class TOpenCloseEntryList : List<TOpenCloseEntry>
{
	public void SaveToRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(AppKey + Class439.smethod_0(-435329565), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
		}
		for (int i = 0; i < base.Count; i++)
		{
			base[i].method_0(AppKey + Class439.smethod_0(-435329589) + i);
		}
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(AppKey + Class439.smethod_0(-435329565));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Length; i++)
			{
				TOpenCloseEntry tOpenCloseEntry = new TOpenCloseEntry();
				tOpenCloseEntry.method_2(AppKey + Class439.smethod_0(-435329579) + subKeyNames[i]);
				Add(tOpenCloseEntry);
			}
		}
	}
}
