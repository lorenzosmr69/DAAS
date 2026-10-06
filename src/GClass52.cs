using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using FXNews;

public sealed class GClass52 : List<GClass68>
{
	public void method_0(string string_0)
	{
		string text = string.Empty;
		if (!(string_0 == string.Empty))
		{
			for (int i = 0; i < base.Count; i++)
			{
				text = text + base[i].bool_0 + Class439.smethod_0(-435414108) + base[i].string_0 + Class439.smethod_0(-435414108) + base[i].string_1 + Class439.smethod_0(-435414108) + base[i].double_0.ToString(Class439.smethod_0(-435394372)) + Class439.smethod_0(-435414108) + base[i].double_1.ToString(Class439.smethod_0(-435394372)) + Class439.smethod_0(-435414108) + base[i].string_2 + Class439.smethod_0(-435414108) + base[i].double_2.ToString(Class439.smethod_0(-435282019)) + Class439.smethod_0(-435414108) + base[i].direction_0.ToString() + Class439.smethod_0(-435405166);
			}
			File.WriteAllText(string_0, text, Encoding.ASCII);
		}
	}

	public void method_1(string string_0, GClass38 gclass38_0)
	{
		if (File.Exists(string_0))
		{
			string[] array = File.ReadAllLines(string_0, Encoding.ASCII);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				GClass68 gClass = new GClass68();
				gClass.bool_0 = bool.Parse(array2[0]);
				gClass.string_0 = array2[1];
				gClass.string_1 = array2[2];
				gClass.gclass85_0 = GClass6.smethod_1(gClass.string_0, gClass.string_1, IndicatorSource.Haawks, gclass38_0);
				gClass.double_0 = double.Parse(array2[3]);
				gClass.double_1 = double.Parse(array2[4]);
				gClass.string_2 = array2[5];
				gClass.double_2 = double.Parse(array2[6]);
				gClass.direction_0 = (Direction)Enum.Parse(typeof(Direction), array2[7]);
				Add(gClass);
			}
		}
	}
}
