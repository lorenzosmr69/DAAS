using System;
using System.Runtime.InteropServices;
using Security.WinTrust;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal sealed class Class257
{
	private uint uint_0 = (uint)Marshal.SizeOf(typeof(Class257));

	private IntPtr intptr_0 = IntPtr.Zero;

	private IntPtr intptr_1 = IntPtr.Zero;

	private WinTrustDataUIChoice winTrustDataUIChoice_0 = WinTrustDataUIChoice.None;

	private WinTrustDataRevocationChecks winTrustDataRevocationChecks_0;

	private WinTrustDataChoice winTrustDataChoice_0 = WinTrustDataChoice.File;

	private IntPtr intptr_2;

	private WinTrustDataStateAction winTrustDataStateAction_0;

	private IntPtr intptr_3 = IntPtr.Zero;

	private string string_0;

	private WinTrustDataProvFlags winTrustDataProvFlags_0 = WinTrustDataProvFlags.RevocationCheckChainExcludeRoot;

	private WinTrustDataUIContext winTrustDataUIContext_0;

	public Class257(Class124 class124_0)
	{
		if (Environment.OSVersion.Version.Major > 6 || (Environment.OSVersion.Version.Major == 6 && Environment.OSVersion.Version.Minor > 1) || (Environment.OSVersion.Version.Major == 6 && Environment.OSVersion.Version.Minor == 1 && !string.IsNullOrEmpty(Environment.OSVersion.ServicePack)))
		{
			winTrustDataProvFlags_0 |= WinTrustDataProvFlags.DisableMD2andMD4;
		}
		intptr_2 = Marshal.AllocCoTaskMem(Marshal.SizeOf(typeof(Class124)));
		Marshal.StructureToPtr(class124_0, intptr_2, fDeleteOld: false);
	}

	public void method_0()
	{
		if (intptr_2 != IntPtr.Zero)
		{
			Marshal.FreeCoTaskMem(intptr_2);
			intptr_2 = IntPtr.Zero;
		}
	}
}
