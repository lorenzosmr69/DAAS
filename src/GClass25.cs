using System;
using System.IO;
using System.Text;

public static class GClass25
{
	public static Encoding smethod_0(string string_0)
	{
		byte[] array = new byte[4];
		FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read);
		try
		{
			fileStream.Read(array, 0, 4);
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
		if (array[0] == 43 && array[1] == 47 && array[2] == 118)
		{
			return Encoding.UTF7;
		}
		if (array[0] == 239 && array[1] == 187 && array[2] == 191)
		{
			return Encoding.UTF8;
		}
		if (array[0] == byte.MaxValue && array[1] == 254 && array[2] == 0 && array[3] == 0)
		{
			return Encoding.UTF32;
		}
		if (array[0] == byte.MaxValue && array[1] == 254)
		{
			return Encoding.Unicode;
		}
		if (array[0] == 254 && array[1] == byte.MaxValue)
		{
			return Encoding.BigEndianUnicode;
		}
		if (array[0] == 0 && array[1] == 0 && array[2] == 254 && array[3] == byte.MaxValue)
		{
			return new UTF32Encoding(bigEndian: true, byteOrderMark: true);
		}
		return Encoding.ASCII;
	}
}
