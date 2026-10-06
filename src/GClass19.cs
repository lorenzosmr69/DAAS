using System;
using System.IO;
using System.IO.Compression;

public static class GClass19
{
	public static void smethod_0(this ZipArchive zipArchive_0, string string_0, bool bool_0)
	{
		if (!bool_0)
		{
			zipArchive_0.ExtractToDirectory(string_0);
			return;
		}
		string fullName = Directory.CreateDirectory(string_0).FullName;
		foreach (ZipArchiveEntry entry in zipArchive_0.Entries)
		{
			string fullPath = Path.GetFullPath(Path.Combine(fullName, entry.FullName));
			if (fullPath.StartsWith(fullName, StringComparison.OrdinalIgnoreCase))
			{
				if (entry.Name == string.Empty)
				{
					Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
				}
				else
				{
					entry.ExtractToFile(fullPath, overwrite: true);
				}
				continue;
			}
			throw new IOException(Class439.smethod_0(-435286556));
		}
	}
}
