using System.Runtime.InteropServices;
using System.Security;

public static class GClass4
{
	[DllImport("winmm.dll", SetLastError = true)]
	[SuppressUnmanagedCodeSecurity]
	public static extern uint timeBeginPeriod(uint uint_0);

	[DllImport("winmm.dll", SetLastError = true)]
	[SuppressUnmanagedCodeSecurity]
	public static extern uint timeEndPeriod(uint uint_0);
}
