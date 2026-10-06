using System;
using Microsoft.Win32;

public sealed class GClass11
{
	private string string_0 = string.Empty;

	private string string_1 = Class439.smethod_0(-435311354);

	private string string_2 = string.Empty;

	private double double_0 = 0.002;

	public string method_0()
	{
		return string_0;
	}

	public void method_1(string string_3)
	{
		string_0 = string_3;
	}

	public string method_2()
	{
		return string_1;
	}

	public void method_3(string string_3)
	{
		string_1 = string_3;
	}

	public string method_4()
	{
		return string_2;
	}

	public void method_5(string string_3)
	{
		string_2 = string_3;
	}

	public double method_6()
	{
		return double_0;
	}

	public void method_7(double double_1)
	{
		double_0 = double_1;
	}

	public string[] method_8()
	{
		string[] array = new string[4];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[3] = string.Empty;
		array[0] = method_0();
		array[1] = method_2();
		array[2] = method_4();
		array[3] = method_6().ToString(Class439.smethod_0(-435401266));
		return array;
	}

	public string method_9(string string_3)
	{
		if (string_3 == string.Empty)
		{
			return string.Empty;
		}
		string[] array = method_4().Split(',');
		int num = 0;
		string[] array2;
		while (true)
		{
			if (num < array.Length)
			{
				array2 = array[num].Split('=');
				if (array2[0] == string_3)
				{
					break;
				}
				num++;
				continue;
			}
			return string_3;
		}
		return array2[1];
	}

	public void method_10(string string_3)
	{
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_3);
			registryKey.SetValue(Class439.smethod_0(-435291142), method_0().ToString());
			registryKey.SetValue(Class439.smethod_0(-435291191), method_2());
			registryKey.SetValue(Class439.smethod_0(-435291172), method_4());
			registryKey.SetValue(Class439.smethod_0(-435291231), method_6());
		}
		catch (Exception)
		{
		}
	}

	public void method_11(string string_3)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_3);
		method_1(registryKey.GetValue(Class439.smethod_0(-435291142), string.Empty).ToString());
		method_3(registryKey.GetValue(Class439.smethod_0(-435291191), Class439.smethod_0(-435311354)).ToString());
		method_5(registryKey.GetValue(Class439.smethod_0(-435291172), string.Empty).ToString());
		method_7(double.Parse(registryKey.GetValue(Class439.smethod_0(-435291231), Class439.smethod_0(-435408758)).ToString()));
	}
}
