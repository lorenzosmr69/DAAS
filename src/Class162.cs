using System;
using System.IO;
using System.IO.Compression;
using System.Text;

internal sealed class Class162
{
	public static string smethod_0(string string_0)
	{
		byte[] bytes = smethod_2(Convert.FromBase64String(string_0));
		return Encoding.UTF8.GetString(bytes);
	}

	public static string smethod_1(string string_0)
	{
		return Convert.ToBase64String(smethod_3(Encoding.UTF8.GetBytes(string_0)));
	}

	public static byte[] smethod_2(byte[] byte_0)
	{
		MemoryStream memoryStream = new MemoryStream(byte_0);
		try
		{
			byte[] array = new byte[4];
			memoryStream.Read(array, 0, 4);
			int num = BitConverter.ToInt32(array, 0);
			GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
			try
			{
				byte[] array2 = new byte[num];
				gZipStream.Read(array2, 0, num);
				return array2;
			}
			finally
			{
				((IDisposable)gZipStream).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	public static byte[] smethod_3(byte[] byte_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			byte[] bytes = BitConverter.GetBytes(byte_0.Length);
			memoryStream.Write(bytes, 0, 4);
			GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress);
			try
			{
				gZipStream.Write(byte_0, 0, byte_0.Length);
				gZipStream.Flush();
			}
			finally
			{
				((IDisposable)gZipStream).Dispose();
			}
			return memoryStream.ToArray();
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}
}
