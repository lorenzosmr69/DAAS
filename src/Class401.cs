using System;
using System.Runtime.InteropServices;
using Security.WinTrust;

internal sealed class Class401
{
	private static readonly IntPtr intptr_0 = new IntPtr(-1);

	private Class401()
	{
	}

	[DllImport("wintrust.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern WinVerifyTrustResult WinVerifyTrust([In] IntPtr intptr_1, [In][MarshalAs(UnmanagedType.LPStruct)] Guid guid_0, [In] Class257 class257_0);

	public static bool smethod_0(string string_0)
	{
		Class124 @class = new Class124(string_0);
		Class257 class2 = new Class257(@class);
		bool result = WinVerifyTrust(guid_0: new Guid(Class439.smethod_0(-435268112)), intptr_1: intptr_0, class257_0: class2) == WinVerifyTrustResult.Success;
		@class.method_0();
		class2.method_0();
		return result;
	}
}
