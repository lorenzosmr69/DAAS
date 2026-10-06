using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using FXCommonObjects;

public sealed class GClass57 : Dictionary<string, string>
{
	private InterfaceLanguage interfaceLanguage_0;

	private string string_0 = Class439.smethod_0(-435406225);

	private int int_0 = 8678;

	public bool bool_0 = true;

	public void method_0()
	{
		Clear();
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = Class362.smethod_1(executingAssembly).Single(method_4);
		using Stream stream = executingAssembly.GetManifestResourceStream(name);
		StreamReader streamReader = new StreamReader(stream);
		try
		{
			string[] array = streamReader.ReadToEnd().Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('=');
				Add(array2[0], array2[1]);
			}
		}
		finally
		{
			((IDisposable)streamReader).Dispose();
		}
	}

	public void method_1(string string_1)
	{
		Clear();
		string[] separator = new string[1] { Class439.smethod_0(-435405166) };
		string[] array = string_1.Split(separator, StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=');
			try
			{
				Add(array2[0].TrimEnd(), array2[1].TrimStart());
			}
			catch (Exception)
			{
			}
		}
	}

	public void method_2(InterfaceLanguage interfaceLanguage_1)
	{
		string name = string.Empty;
		interfaceLanguage_0 = interfaceLanguage_1;
		switch (interfaceLanguage_1)
		{
		case InterfaceLanguage.EN:
			name = Class439.smethod_0(-435367479);
			break;
		case InterfaceLanguage.RU:
			name = Class439.smethod_0(-435283966);
			break;
		case InterfaceLanguage.JA:
			name = Class439.smethod_0(-435283941);
			break;
		case InterfaceLanguage.ES:
			name = Class439.smethod_0(-435283952);
			break;
		case InterfaceLanguage.ZH:
		case InterfaceLanguage.ZHX:
			name = Class439.smethod_0(-435283920);
			break;
		case InterfaceLanguage.PT:
			name = Class439.smethod_0(-435282967);
			break;
		case InterfaceLanguage.THA:
			name = Class439.smethod_0(-435282971);
			break;
		}
		try
		{
			NumberFormatInfo numberFormat = CultureInfo.CreateSpecificCulture(Class439.smethod_0(-435367479)).NumberFormat;
			CultureInfo cultureInfo = new CultureInfo(name);
			cultureInfo.NumberFormat = numberFormat;
			cultureInfo.DateTimeFormat.DateSeparator = Class439.smethod_0(-435405027);
			cultureInfo.DateTimeFormat.ShortDatePattern = Class439.smethod_0(-435282959);
			try
			{
				CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
				CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
			}
			catch (Exception)
			{
			}
			try
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
				Thread.CurrentThread.CurrentUICulture = cultureInfo;
			}
			catch (Exception)
			{
			}
			if (bool_0)
			{
				method_0();
			}
		}
		catch (Exception)
		{
		}
	}

	public string method_3(string string_1)
	{
		string value = string.Empty;
		if (!TryGetValue(string_1, out value))
		{
			return string.Empty;
		}
		return value;
	}

	private bool method_4(string string_1)
	{
		return string_1.EndsWith(Class439.smethod_0(-435283002) + interfaceLanguage_0.ToString() + Class439.smethod_0(-435380404));
	}
}
