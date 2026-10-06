using com.omnesys.rapi;

// Compatibility shim. The DAAS source was built against a newer Rithmic R|API+ whose
// REngine exposed setEnvironmentVariable(...) and a 14-argument login(...). The rapiplus.dll
// shipped with this build only exposes login(RCallbacks, 10 strings) and has no
// setEnvironmentVariable. These extension methods let the original call sites compile against
// the shipped DLL by dropping the 3 trailing (history/Ih-connection) login parameters and
// no-opping the environment-variable calls.
//
// NOTE: Rithmic connectivity therefore runs against the OLDER rapiplus API. If the Rithmic
// connector must be used in production, replace rapiplus.dll with the matching R|API+ version
// and remove this shim.
internal static class RithmicApiShim
{
	public static void login(this REngine engine, RCallbacks cb,
		string s1, string s2, string s3, string s4, string s5, string s6,
		string s7, string s8, string s9, string s10, string s11, string s12, string s13)
	{
		engine.login(cb, s1, s2, s3, s4, s5, s6, s7, s8, s9, s10);
	}

	public static void setEnvironmentVariable(this REngine engine, string a, string b, string c)
	{
		// Not supported by the shipped rapiplus.dll; intentionally a no-op.
	}
}
