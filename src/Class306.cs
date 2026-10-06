using System;
using System.IO;
using System.IO.Compression;
using System.Text;

internal sealed class Class306
{
	public static string smethod_0(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0) && string_0.Length != 0)
		{
			return Convert.ToBase64String(smethod_2(Encoding.UTF8.GetBytes(string_0.ToString())));
		}
		return string.Empty;
	}

	public static string smethod_1(byte[] byte_0)
	{
		return Encoding.UTF8.GetString(smethod_3(byte_0));
	}

	public static byte[] smethod_2(byte[] byte_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, leaveOpen: true);
		gZipStream.Write(byte_0, 0, byte_0.Length);
		gZipStream.Close();
		return memoryStream.ToArray();
	}

	public static byte[] smethod_3(byte[] byte_0)
	{
		GZipStream gZipStream = new GZipStream(new MemoryStream(byte_0), CompressionMode.Decompress);
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[1024];
		while (true)
		{
			int num = gZipStream.Read(array, 0, array.Length);
			if (num <= 0)
			{
				break;
			}
			memoryStream.Write(array, 0, num);
		}
		gZipStream.Close();
		return memoryStream.ToArray();
	}
}
