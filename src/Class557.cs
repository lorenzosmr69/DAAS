using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Lec787cf62814252c91aa0f65LaLa895;

internal static class Class557
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 128)]
	internal struct a1
	{
	}

	private static Class309 class309_0;

	[ThreadStatic]
	private static Stream stream_0;

	internal static a1 a1_data;

	public static string smethod_0()
	{
		return Class439.smethod_0(-435408870);
	}

	public static Stream smethod_1()
	{
		if (stream_0 == null)
		{
			stream_0 = Class120.smethod_0(typeof(Class557).Assembly.GetManifestResourceStream(L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20294\u20290".Replace("\u2029", "")), bool_0: true)), new byte[128]
			{
				201, 22, 170, 108, 169, 50, 28, 155, 103, 53,
				105, 37, 46, 152, 138, 109, 167, 123, 80, 130,
				74, 151, 215, 120, 185, 233, 202, 42, 119, 98,
				241, 111, 62, 97, 53, 165, 11, 185, 179, 70,
				152, 64, 139, 121, 168, 14, 25, 146, 93, 127,
				142, 60, 30, 194, 223, 52, 32, 245, 242, 230,
				244, 107, 170, 255, 226, 249, 18, 210, 167, 159,
				194, 226, 231, 102, 42, 203, 250, 55, 182, 182,
				178, 244, 7, 44, 119, 28, 91, 13, 193, 185,
				133, 96, 205, 211, 197, 198, 22, 218, 119, 71,
				44, 82, 104, 76, 158, 202, 80, 172, 233, 100,
				192, 12, 84, 83, 47, 99, 42, 97, 19, 106,
				111, 109, 183, 54, 243, 88, 227, 225
			}, smethod_0());
		}
		return stream_0;
	}

	internal static void smethod_2(Class284 class284_0)
	{
		object[] object_ = new object[1] { class284_0 };
		smethod_3().method_86(smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20294\u20291".Replace("\u2029", "")), bool_0: true), object_);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static Class284 smethod_3()
	{
		bool flag = default(bool);
		if (class309_0 == null)
		{
			class309_0 = new Class309();
			flag = true;
		}
		Class284 @class = new Class284(class309_0);
		if (flag)
		{
			smethod_2(@class);
		}
		return @class;
	}
}
