using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public sealed class GClass51 : List<GClass66>
{
	public void method_0(string string_0)
	{
		if (!File.Exists(string_0))
		{
			return;
		}
		Clear();
		string[] array = File.ReadAllLines(string_0, Encoding.ASCII);
		foreach (string text in array)
		{
			if (text.IndexOf(';') == -1)
			{
				string[] array2 = text.Split(',');
				try
				{
					Add(new GClass66(array2[0].Trim(), array2[1].Trim(), array2[2].Trim(), array2[3].Trim(), array2[4].Trim(), array2[5].Trim(), array2[6].Trim()));
				}
				catch (Exception)
				{
				}
			}
		}
	}
}
