using Microsoft.Win32;

public sealed class GClass36
{
	public string string_0 = string.Empty;

	public string string_1 = string.Empty;

	public double double_0;

	public string method_0()
	{
		return string_0 + Class439.smethod_0(-435389691) + string_1 + Class439.smethod_0(-435389691) + double_0.ToString(Class439.smethod_0(-435391441));
	}

	public void method_1(string string_2)
	{
		string[] array = string_2.Split(';');
		string_0 = array[0];
		string_1 = array[1];
		double_0 = double.Parse(array[2]);
	}

	public void method_2(string string_2)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_2);
		registryKey.SetValue(Class439.smethod_0(-435417449), string_0);
		registryKey.SetValue(Class439.smethod_0(-435284229), string_1);
		registryKey.SetValue(Class439.smethod_0(-435284277), double_0);
	}

	public void method_3(string string_2)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_2);
		string_0 = registryKey.GetValue(Class439.smethod_0(-435417449), string.Empty).ToString();
		string_1 = registryKey.GetValue(Class439.smethod_0(-435284229), string.Empty).ToString();
		double_0 = double.Parse(registryKey.GetValue(Class439.smethod_0(-435284277), Class439.smethod_0(-435408758)).ToString());
	}

	public static string smethod_0(string string_2)
	{
		if (string_2.ToUpper().Contains(Class439.smethod_0(-435284266)))
		{
			return Class439.smethod_0(-435304223);
		}
		if (!string_2.ToUpper().Contains(Class439.smethod_0(-435319328)) && !string_2.ToUpper().Contains(Class439.smethod_0(-435284305)) && !string_2.ToUpper().Contains(Class439.smethod_0(-435284315)) && !string_2.ToUpper().Contains(Class439.smethod_0(-435284302)) && !string_2.ToUpper().Contains(Class439.smethod_0(-435284344)))
		{
			if (string_2.ToUpper().Contains(Class439.smethod_0(-435284346)))
			{
				return Class439.smethod_0(-435304253);
			}
			if (!string_2.ToUpper().Contains(Class439.smethod_0(-435284321)) && !string_2.ToUpper().Contains(Class439.smethod_0(-435340697)) && !string_2.ToUpper().Contains(Class439.smethod_0(-435284332)) && !string_2.ToUpper().Contains(Class439.smethod_0(-435284382)))
			{
				if (!string_2.ToUpper().Contains(Class439.smethod_0(-435284357)) && !string_2.ToUpper().Contains(Class439.smethod_0(-435284367)))
				{
					if (!string_2.ToUpper().Contains(Class439.smethod_0(-435284402)) && !string_2.ToUpper().Contains(Class439.smethod_0(-435284409)))
					{
						if (!string_2.ToUpper().Contains(Class439.smethod_0(-435284387)) && !string_2.ToUpper().Contains(Class439.smethod_0(-435284439)))
						{
							return Class439.smethod_0(-435390424);
						}
						return Class439.smethod_0(-435304203);
					}
					return Class439.smethod_0(-435284409);
				}
				return Class439.smethod_0(-435304193);
			}
			return Class439.smethod_0(-435390424);
		}
		return Class439.smethod_0(-435390426);
	}
}
