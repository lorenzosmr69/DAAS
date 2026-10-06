using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using Microsoft.Win32;

namespace DAAS.Strategies.HybridHedgeCL;

public class OffsetGroup
{
	private string string_0;

	private Color color_0;

	[DefaultValue("")]
	public string Name
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	[DefaultValue("White")]
	public Color color
	{
		[CompilerGenerated]
		get
		{
			return color_0;
		}
		[CompilerGenerated]
		set
		{
			color_0 = value;
		}
	}

	public OffsetGroup()
	{
		Name = string.Empty;
		color = Color.White;
	}

	public void SaveToRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(AppKey);
		registryKey.SetValue(Class439.smethod_0(-435359983), Name);
		registryKey.SetValue(Class439.smethod_0(-435330351), color.ToArgb());
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(AppKey);
		Name = registryKey.GetValue(Class439.smethod_0(-435359983), string.Empty).ToString();
		try
		{
			color = Color.FromArgb(int.Parse(registryKey.GetValue(Class439.smethod_0(-435330351), Class439.smethod_0(-435330387)).ToString()));
		}
		catch (Exception)
		{
			color = Color.White;
		}
	}
}
