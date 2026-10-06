using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

// Original Agile.NET string decryptor replaced with a static lookup table.
// The original decryption was keyed to the assembly's metadata tokens (and guarded by
// anti-reflection / anti-tamper checks), so it cannot be reproduced in a recompiled assembly.
// All 5754 strings were recovered from the original binary and are embedded in "daas_strings.dat";
// smethod_0(id) now simply returns the recovered string for that id.
internal static class Class439
{
	private static readonly Dictionary<int, string> dictionary_0 = smethod_6();

	private static Dictionary<int, string> smethod_6()
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("daas_strings.dat");
		if (manifestResourceStream == null)
		{
			return dictionary;
		}
		using (BinaryReader binaryReader = new BinaryReader(manifestResourceStream))
		{
			int num = binaryReader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				int key = binaryReader.ReadInt32();
				int count = binaryReader.ReadInt32();
				byte[] bytes = binaryReader.ReadBytes(count);
				dictionary[key] = Encoding.Unicode.GetString(bytes);
			}
		}
		return dictionary;
	}

	internal static string smethod_0(int int_3)
	{
		if (dictionary_0.TryGetValue(int_3, out var value))
		{
			return value;
		}
		return string.Empty;
	}
}
