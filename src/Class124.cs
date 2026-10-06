using System;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal sealed class Class124
{
	private uint uint_0 = (uint)Marshal.SizeOf(typeof(Class124));

	private IntPtr intptr_0;

	private IntPtr intptr_1 = IntPtr.Zero;

	private IntPtr intptr_2 = IntPtr.Zero;

	public Class124(string string_0)
	{
		intptr_0 = Marshal.StringToCoTaskMemAuto(string_0);
	}

	public void method_0()
	{
		if (intptr_0 != IntPtr.Zero)
		{
			Marshal.FreeCoTaskMem(intptr_0);
			intptr_0 = IntPtr.Zero;
		}
	}
}
