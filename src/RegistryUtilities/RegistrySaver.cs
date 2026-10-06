using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

namespace RegistryUtilities;

public class RegistrySaver
{
	public void method_0(string string_0)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_0);
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (!propertyInfo.PropertyType.IsGenericType || !(propertyInfo.PropertyType.GetGenericTypeDefinition() == typeof(List<>)))
			{
				object obj = propertyInfo.GetValue(this);
				if (propertyInfo.PropertyType == typeof(string) && obj == null)
				{
					obj = string.Empty;
				}
				registryKey.SetValue(propertyInfo.Name, obj);
			}
		}
	}

	public void method_1(string string_0)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_0);
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			MessageBox.Show(propertyInfo.Name);
			object obj = propertyInfo.GetValue(this);
			if (propertyInfo.PropertyType == typeof(string) && obj == null)
			{
				obj = string.Empty;
			}
			registryKey.SetValue(propertyInfo.Name, obj);
		}
	}

	public void method_2(string string_0)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_0);
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if ((propertyInfo.PropertyType.IsGenericType && propertyInfo.PropertyType.GetGenericTypeDefinition() == typeof(List<>)) || propertyInfo.SetMethod == null)
			{
				continue;
			}
			object value = registryKey.GetValue(propertyInfo.Name);
			if (value != null)
			{
				if (propertyInfo.PropertyType == typeof(bool))
				{
					bool.TryParse((string)value, out var result);
					propertyInfo.SetValue(this, result);
				}
				else if (propertyInfo.PropertyType == typeof(double))
				{
					propertyInfo.SetValue(this, double.Parse(value.ToString()));
				}
				else if (propertyInfo.PropertyType == typeof(long))
				{
					propertyInfo.SetValue(this, long.Parse(value.ToString()));
				}
				else if (propertyInfo.PropertyType == typeof(ulong))
				{
					propertyInfo.SetValue(this, ulong.Parse(value.ToString()));
				}
				else if (propertyInfo.PropertyType == typeof(TimeSpan))
				{
					propertyInfo.SetValue(this, TimeSpan.Parse((string)value));
				}
				else if (propertyInfo.PropertyType.IsEnum)
				{
					propertyInfo.SetValue(this, Enum.Parse(propertyInfo.PropertyType, (string)value));
				}
				else
				{
					propertyInfo.SetValue(this, value);
				}
			}
		}
	}
}
