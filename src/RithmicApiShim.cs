using System;
using System.Reflection;
using System.Runtime.ExceptionServices;
using com.omnesys.rapi;

// Compatibility shim between DAAS and the Rithmic R|API+ (rapiplus.dll).
//
// The original DAAS binary was built against a newer R|API+ whose REngine exposes
// setEnvironmentVariable(string, string, string) and a 14-argument login(...). Older rapiplus.dll
// builds only offer login(RCallbacks, 10 strings) and have no setEnvironmentVariable. Running a
// binary built for one API next to a DLL of the other kind fails with
//   Method not found: 'Void com.omnesys.rapi.REngine.setEnvironmentVariable(...)'.
//
// The call sites in GClass67 bind to these extension methods (the DLL this source is compiled
// against has no such instance members). The newer members are looked up at run time: when the
// rapiplus.dll next to DAAS.exe has them they are used, otherwise the call falls back to the older
// API instead of crashing.
internal static class RithmicApiShim
{
	private static readonly MethodInfo setEnvMethod = typeof(REngine).GetMethod(
		"setEnvironmentVariable",
		BindingFlags.Instance | BindingFlags.Public,
		null,
		new[] { typeof(string), typeof(string), typeof(string) },
		null);

	private static readonly MethodInfo login14Method = FindLogin14();

	private static MethodInfo FindLogin14()
	{
		foreach (MethodInfo m in typeof(REngine).GetMethods(BindingFlags.Instance | BindingFlags.Public))
		{
			if (m.Name != "login")
			{
				continue;
			}
			ParameterInfo[] p = m.GetParameters();
			if (p.Length != 14 || !typeof(RCallbacks).IsAssignableFrom(p[0].ParameterType))
			{
				continue;
			}
			bool allStrings = true;
			for (int i = 1; i < p.Length; i++)
			{
				if (p[i].ParameterType != typeof(string))
				{
					allStrings = false;
					break;
				}
			}
			if (allStrings)
			{
				return m;
			}
		}
		return null;
	}

	/// <summary>True when the loaded rapiplus.dll has the newer API (setEnvironmentVariable + 14-argument login).</summary>
	public static bool HasNewApi
	{
		get { return setEnvMethod != null && login14Method != null; }
	}

	public static void login(this REngine engine, RCallbacks cb,
		string s1, string s2, string s3, string s4, string s5, string s6,
		string s7, string s8, string s9, string s10, string s11, string s12, string s13)
	{
		if (login14Method != null)
		{
			Invoke(login14Method, engine, cb, s1, s2, s3, s4, s5, s6, s7, s8, s9, s10, s11, s12, s13);
			return;
		}
		// Older R|API+: no history (Ih) connection parameters - drop the 3 trailing ones.
		engine.login(cb, s1, s2, s3, s4, s5, s6, s7, s8, s9, s10);
	}

	public static void setEnvironmentVariable(this REngine engine, string a, string b, string c)
	{
		if (setEnvMethod != null)
		{
			Invoke(setEnvMethod, engine, a, b, c);
		}
		// Older R|API+ has no environment variables: nothing to set.
	}

	private static void Invoke(MethodInfo method, object target, params object[] args)
	{
		try
		{
			method.Invoke(target, args);
		}
		catch (TargetInvocationException ex) when (ex.InnerException != null)
		{
			// Surface the real R|API+ exception (e.g. OMException) instead of the reflection wrapper.
			ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
		}
	}
}
