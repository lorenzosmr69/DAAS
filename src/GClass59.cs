using System;
using System.IO;
using System.Text;
using FIX_API_Library;

public sealed class GClass59
{
	public string string_0 = Class439.smethod_0(-435285821);

	public int int_0 = 30;

	public bool bool_0 = true;

	public bool bool_1 = true;

	public int int_1;

	public int int_2 = 1;

	public int int_3 = 2;

	public void method_0(FIXProvider fixprovider_0)
	{
		string path = fixprovider_0.ToString() + Class439.smethod_0(-435285795);
		if (!File.Exists(path))
		{
			return;
		}
		string[] array = File.ReadAllLines(path, Encoding.ASCII);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=');
			try
			{
				if (array2[0] == Class439.smethod_0(-435285848))
				{
					string_0 = array2[1];
				}
				if (array2[0] == Class439.smethod_0(-435285838))
				{
					int_0 = int.Parse(array2[1]);
				}
				if (array2[0] == Class439.smethod_0(-435285862))
				{
					bool_0 = bool.Parse(array2[1]);
				}
				if (array2[0] == Class439.smethod_0(-435285918))
				{
					bool_1 = bool.Parse(array2[1]);
				}
				if (array2[0] == Class439.smethod_0(-435280815))
				{
					int_1 = int.Parse(array2[1]);
				}
				if (array2[0] == Class439.smethod_0(-435378890))
				{
					int_2 = int.Parse(array2[1]);
				}
				if (array2[0] == Class439.smethod_0(-435285942))
				{
					int_3 = int.Parse(array2[1]);
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
