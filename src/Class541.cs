using System;
using System.Runtime.InteropServices;

internal static class Class541
{
	[DllImport("kernel32.dll")]
	public static extern IntPtr LoadLibrary(string string_0);

	[DllImport("kernel32.dll")]
	public static extern IntPtr GetProcAddress(IntPtr intptr_0, string string_0);

	[DllImport("kernel32.dll")]
	public static extern bool FreeLibrary(IntPtr intptr_0);

	[DllImport("kernel32.dll")]
	public static extern void RaiseException(uint uint_0, uint uint_1, uint uint_2, IntPtr intptr_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DeleteFile(string string_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DeleteFileA([MarshalAs(UnmanagedType.LPStr)] string string_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DeleteFileW([MarshalAs(UnmanagedType.LPWStr)] string string_0);

	[DllImport("kernel32.dll")]
	public static extern int GetFileAttributesW([MarshalAs(UnmanagedType.LPWStr)] string string_0);
}
