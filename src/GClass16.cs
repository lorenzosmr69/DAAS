using System;
using System.Globalization;
using FXNews;

public sealed class GClass16
{
	public DateTime dateTime_0;

	public string string_0;

	public string string_1;

	public Impact impact_0;

	public double double_0;

	public double double_1;

	public bool bool_0;

	public double double_2;

	private bool bool_1;

	public string[] method_0()
	{
		string[] array = new string[8];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[3] = string.Empty;
		array[4] = string.Empty;
		array[5] = string.Empty;
		array[6] = string.Empty;
		array[7] = string.Empty;
		array[0] = bool_0.ToString();
		array[1] = dateTime_0.ToString(Class439.smethod_0(-435282013));
		array[2] = string_1;
		array[3] = impact_0.ToString();
		array[4] = string_0;
		array[5] = double_0.ToString(Class439.smethod_0(-435394372));
		array[6] = double_1.ToString(Class439.smethod_0(-435394372));
		return array;
	}

	public string method_1()
	{
		return bool_0 + Class439.smethod_0(-435389691) + dateTime_0.ToString(Class439.smethod_0(-435282038)) + Class439.smethod_0(-435389691) + string_0 + Class439.smethod_0(-435389691) + string_1 + Class439.smethod_0(-435389691) + impact_0.ToString() + Class439.smethod_0(-435389691) + double_0 + Class439.smethod_0(-435389691) + double_1;
	}

	public bool method_2(string string_2)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		try
		{
			string[] array = string_2.Split(';');
			bool_0 = bool.Parse(array[0]);
			dateTime_0 = DateTime.ParseExact(array[1], Class439.smethod_0(-435282038), invariantCulture);
			string_0 = array[2];
			string_1 = array[3];
			impact_0 = (Impact)Enum.Parse(typeof(Impact), array[4]);
			double_0 = double.Parse(array[5]);
			double_1 = double.Parse(array[6]);
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}
}
