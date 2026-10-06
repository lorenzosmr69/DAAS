using System;
using System.Collections.Generic;
using System.IO;

public sealed class GClass48 : List<GClass26>
{
	public void method_0(string string_0, string string_1)
	{
		GClass26 gClass = new GClass26();
		gClass.dateTime_0 = DateTime.Now;
		gClass.string_0 = string_0;
		gClass.string_1 = string_1;
		Insert(0, gClass);
	}

	public void method_1(string string_0)
	{
		string text = string.Empty;
		try
		{
			for (int i = 0; i < base.Count; i++)
			{
				text = text + base[i].method_0() + Class439.smethod_0(-435405166);
			}
			File.WriteAllText(string_0, text);
		}
		catch (Exception)
		{
		}
	}
}
