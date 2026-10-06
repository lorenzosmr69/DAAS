using System.Collections.Generic;
using System.IO;
using System.Text;

public sealed class GClass38 : List<GClass85>
{
	public void method_0()
	{
		string path = Class439.smethod_0(-435281981);
		Clear();
		if (File.Exists(path))
		{
			string[] array = File.ReadAllLines(path, Encoding.ASCII);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(';');
				GClass85 gClass = new GClass85();
				gClass.string_0 = array2[0];
				gClass.string_2 = array2[1];
				gClass.string_1 = array2[2];
				Add(gClass);
			}
		}
	}
}
