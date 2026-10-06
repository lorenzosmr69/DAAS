using System;
using System.IO;

internal static class Class120
{
	private static readonly Class157 class157_0 = Class157.smethod_18(65537uL);

	private static readonly Class533 class533_0 = new Class533();

	public static Stream smethod_0(Stream stream_0, byte[] byte_0, string string_0)
	{
		byte[] array = Convert.FromBase64String(string_0);
		byte[] array2 = new byte[byte_0.Length + array.Length];
		Buffer.BlockCopy(byte_0, 0, array2, 0, byte_0.Length);
		Buffer.BlockCopy(array, 0, array2, byte_0.Length, array.Length);
		Class157 class157_ = new Class157(1, array2);
		Class399 class399_ = new Class399(bool_1: false, class157_, class157_0);
		Class366 @class = new Class366(new Class99(bool_3: false, class399_));
		Class361 class2 = new Class361();
		class2.method_1(@class.imethod_1());
		Class361 class361_ = class2;
		return new Stream1(new Stream0(stream_0, @class), class361_, class533_0);
	}
}
