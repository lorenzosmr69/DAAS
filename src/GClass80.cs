using FXCommonObjects;
using Microsoft.Win32;

public sealed class GClass80
{
	public FXSymbolList fxsymbolList_0 = new FXSymbolList();

	public string string_0 = string.Empty;

	public string string_1 = string.Empty;

	public string string_2 = string.Empty;

	public bool bool_0;

	public void method_0(string string_3)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_3);
		registryKey.SetValue(Class439.smethod_0(-435283738), string_0);
		registryKey.SetValue(Class439.smethod_0(-435346320), string_1);
		registryKey.SetValue(Class439.smethod_0(-435283727), bool_0);
		registryKey.SetValue(Class439.smethod_0(-435283769), string_2);
		foreach (GClass47 item in fxsymbolList_0)
		{
			item.method_8(string_3 + Class439.smethod_0(-435283798) + item.UnicId);
		}
	}

	public void method_1(string string_3)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(string_3);
		string_0 = registryKey.GetValue(Class439.smethod_0(-435283738), string.Empty).ToString();
		string_1 = registryKey.GetValue(Class439.smethod_0(-435346320), string.Empty).ToString();
		string_2 = registryKey.GetValue(Class439.smethod_0(-435283769), string.Empty).ToString();
		bool_0 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435283727), Class439.smethod_0(-435413510)).ToString());
		RegistryKey registryKey2 = currentUser.OpenSubKey(string_3 + Class439.smethod_0(-435283789));
		if (registryKey2 != null)
		{
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Length; i++)
			{
				GClass47 gClass = new GClass47();
				gClass.method_9(string_3 + Class439.smethod_0(-435283834) + subKeyNames[i]);
				fxsymbolList_0.Add(gClass);
			}
		}
	}
}
