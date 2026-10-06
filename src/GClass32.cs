using Microsoft.Win32;

public sealed class GClass32
{
	public long long_0;

	public string string_0 = string.Empty;

	public bool bool_0 = true;

	public bool bool_1;

	public bool bool_2;

	public bool bool_3;

	public bool bool_4 = true;

	public bool bool_5;

	public bool bool_6;

	public void method_0(string string_1)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_1);
		registryKey.SetValue(Class439.smethod_0(-435405643), string_0);
		registryKey.SetValue(Class439.smethod_0(-435405692), long_0);
		registryKey.SetValue(Class439.smethod_0(-435405679), bool_0);
		registryKey.SetValue(Class439.smethod_0(-435405697), bool_1);
		registryKey.SetValue(Class439.smethod_0(-435405755), bool_2);
		registryKey.SetValue(Class439.smethod_0(-435405789), bool_3);
		registryKey.SetValue(Class439.smethod_0(-435405810), bool_4);
		registryKey.SetValue(Class439.smethod_0(-435404824), bool_5);
		registryKey.SetValue(Class439.smethod_0(-435404813), bool_6);
	}

	public void method_1(string string_1)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_1);
		string_0 = registryKey.GetValue(Class439.smethod_0(-435405643), string.Empty).ToString();
		long_0 = long.Parse(registryKey.GetValue(Class439.smethod_0(-435405692), Class439.smethod_0(-435408758)).ToString());
		bool_0 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435405679), Class439.smethod_0(-435404838)).ToString());
		bool_1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435405697), Class439.smethod_0(-435404847)).ToString());
		bool_2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435405755), Class439.smethod_0(-435404847)).ToString());
		bool_3 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435405789), Class439.smethod_0(-435404847)).ToString());
		bool_4 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435405810), Class439.smethod_0(-435404838)).ToString());
		bool_5 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435404824), Class439.smethod_0(-435404847)).ToString());
		bool_6 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435404813), Class439.smethod_0(-435404847)).ToString());
	}
}
