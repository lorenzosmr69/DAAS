using System;

// Lot rounding of the TradeLocker connector (src/TradeLockerLots.cs). Standalone: compiles that one file,
// no connection and no DAAS build needed. From the repository root:
//   C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /out:%TEMP%\lotstep.exe tests\tradelocker-lotstep\Program.cs src\TradeLockerLots.cs && %TEMP%\lotstep.exe
// Expected last line: ALL PASSED (exit code 0).
internal static class LotStepTest
{
	private static int fails;

	private static void Check(bool ok, string what)
	{
		Console.Error.WriteLine((ok ? "  PASS " : "  FAIL ") + what);
		if (!ok)
		{
			fails++;
		}
	}

	private static bool Same(double a, double b)
	{
		return Math.Abs(a - b) < 1e-9;
	}

	// Snaps and checks: expect = -1 means "must be rejected" (a reason is given, qty is 0).
	private static void Case(string what, double lots, bool known, double step, double min, double max, double expect)
	{
		double q;
		string why;
		bool ok = TlLots.Snap(lots, known, step, min, max, out q, out why);
		if (expect < 0.0)
		{
			Check(!ok && q == 0.0 && !string.IsNullOrEmpty(why), what + " -> rejected" + (why == null ? string.Empty : " (" + why + ")"));
		}
		else
		{
			Check(ok && why == null && Same(q, expect), what + " -> " + expect + " (got " + q + ")");
		}
	}

	private static int Main()
	{
		// step 1, min 1, max 100
		Case("step 1: 0.01 is below min 1", 0.01, true, 1, 1, 100, -1);
		Case("step 1: 0.4 rounds to 0, rejected", 0.4, true, 1, 1, 100, -1);
		Case("step 1: 10", 10, true, 1, 1, 100, 10);
		Case("step 1: 2.6 rounds to 3", 2.6, true, 1, 1, 100, 3);
		Case("step 1: 250 is cut to max 100", 250, true, 1, 1, 100, 100);
		// step 0.1, min 0.1
		Case("step 0.1: 0.01 is below min 0.1", 0.01, true, 0.1, 0.1, 50, -1);
		Case("step 0.1: 0.33 rounds to 0.3", 0.33, true, 0.1, 0.1, 50, 0.3);
		Case("step 0.1: 1.0", 1.0, true, 0.1, 0.1, 50, 1.0);
		// step 0.01, min 0.01
		Case("step 0.01: 0.1 stays", 0.1, true, 0.01, 0.01, 1000, 0.1);
		Case("step 0.01: 10 stays", 10, true, 0.01, 0.01, 1000, 10);
		Case("step 0.01: 0.004 rounds to 0, rejected", 0.004, true, 0.01, 0.01, 1000, -1);
		Case("step 0.01: 0.006 rounds to 0.01", 0.006, true, 0.01, 0.01, 1000, 0.01);
		// min 5
		Case("min 5: 3 is below the minimum, not raised to 5", 3, true, 1, 5, 100, -1);
		Case("min 5: 5", 5, true, 1, 5, 100, 5);
		// no maximum (0 = unlimited)
		Case("max 0 = unlimited", 5000, true, 0.01, 0.01, 0, 5000);
		// minimum not given: only "rounds to nothing" is rejected
		Case("min unknown: tiny size rounds to 0, rejected", 0.000333, true, 0.01, 0, 1000, -1);
		Case("min unknown: 0.01", 0.01, true, 0.01, 0, 1000, 0.01);
		// step not given: 0.01 steps
		Case("step unknown (min given): 0.123 rounds to 0.12", 0.123, true, 0, 0.01, 0, 0.12);
		// rules not loaded: rounded to 0.01, nothing else enforced
		Case("unknown rules: 0.37 unchanged", 0.37, false, 0, 0, 0, 0.37);
		Case("unknown rules: 0.3712 rounds to 0.37", 0.3712, false, 0, 0, 0, 0.37);
		Case("unknown rules: 5000 unchanged (no max)", 5000, false, 0, 0, 0, 5000);
		Case("unknown rules: 0.004 rounds to 0, rejected", 0.004, false, 0, 0, 0, -1);
		Case("unknown rules: stale step/min/max are ignored", 0.5, false, 1, 5, 2, 0.5);
		// invalid input
		Case("zero size rejected", 0, true, 0.01, 0.01, 100, -1);
		Case("negative size rejected", -1, false, 0, 0, 0, -1);
		Case("NaN rejected", double.NaN, true, 0.01, 0.01, 100, -1);
		Console.Error.WriteLine(fails == 0 ? "ALL PASSED" : (fails + " FAILED"));
		return fails == 0 ? 0 : 1;
	}
}
