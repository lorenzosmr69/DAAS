using System;

public sealed class GClass26
{
	public DateTime dateTime_0;

	public string string_0;

	public string string_1;

	public string method_0()
	{
		return dateTime_0.ToString(Class439.smethod_0(-435387385)) + Class439.smethod_0(-435389691) + string_0 + Class439.smethod_0(-435389691) + string_1;
	}

	public string[] method_1()
	{
		string[] array = new string[3];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[0] = dateTime_0.ToString(Class439.smethod_0(-435387385));
		array[1] = string_0;
		array[2] = string_1;
		return array;
	}
}
