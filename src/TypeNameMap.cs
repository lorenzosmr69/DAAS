using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

// Maps an ORIGINAL (Agile.NET) obfuscated type name to the de4dot-renamed name used in this
// rebuilt assembly.
//
// Why this is needed: dozens of methods in the original binary are *code-virtualized* by Agile.NET.
// Their real bodies live in an encrypted embedded blob that the Class284 VM deserializes and
// interprets at runtime (see Class557 / H.method_13 and friends). That blob references application
// types by their ORIGINAL obfuscated names, which are invisible/whitespace strings such as " ",
// "​", "  ", etc. de4dot renamed every such type to a valid identifier (Class0, Class1, ...),
// so the VM's Type.GetType(<whitespace name>) now fails with "Cannot load type ' , DAAS, ...'".
//
// "typemap.dat" holds the exact original->deob name mapping (built by token-matching the original
// DAAS.exe against the de4dot output). The Class284 type resolver consults Resolve() before giving
// up, so every virtualized method can find its types again. The map values already account for the
// one manual rename we made in source (H -> MainForm).
internal static class TypeNameMap
{
	private static readonly Dictionary<string, string> dictionary_0 = Load();

	private static Dictionary<string, string> Load()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		try
		{
			Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("typemap.dat");
			if (stream == null)
			{
				return dictionary;
			}
			using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
			{
				string line;
				while ((line = reader.ReadLine()) != null)
				{
					if (line.Length == 0)
					{
						continue;
					}
					int tab = line.IndexOf('\t');
					if (tab <= 0)
					{
						continue;
					}
					string key = Encoding.Unicode.GetString(Convert.FromBase64String(line.Substring(0, tab)));
					string value = line.Substring(tab + 1);
					dictionary[key] = value;
				}
			}
		}
		catch
		{
			// A missing/corrupt map must never crash the app; the resolver simply falls back.
		}
		return dictionary;
	}

	// Returns the current-assembly name for an original obfuscated type name, or the input unchanged
	// if there is no mapping (e.g. it is already a current name or a framework type).
	internal static string Resolve(string originalName)
	{
		if (originalName != null && dictionary_0.TryGetValue(originalName, out var value))
		{
			return value;
		}
		return originalName;
	}
}
