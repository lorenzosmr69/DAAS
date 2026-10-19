using System;
using System.Globalization;

// Order size rounding for TradeLocker. No dependency on the rest of the app, so tests/tradelocker-lotstep
// compiles this file on its own.
internal static class TlLots
{
	// Quantity used while the instrument's lot rules are unknown: rounded to 0.01, no min/max enforced.
	private const double UnknownRulesStep = 0.01;

	// Rounds `lots` to the instrument's lot step. Returns false (qty = 0, why = reason) when the size cannot be
	// sent: it rounds to nothing, or is below the minimum lot. A below-minimum size is never raised to the
	// minimum (that would trade more than the strategy asked for). A size above the maximum is cut to it.
	// known = the lot rules were loaded from the platform; step/min/max <= 0 mean "not given" (max 0 = unlimited).
	public static bool Snap(double lots, bool known, double step, double min, double max, out double qty, out string why)
	{
		qty = 0.0;
		why = null;
		if (double.IsNaN(lots) || double.IsInfinity(lots) || lots <= 0.0)
		{
			why = "invalid size " + Fmt(lots) + " lots";
			return false;
		}
		if (!known)
		{
			qty = Math.Round(lots, 2);
			if (qty <= 0.0)
			{
				qty = 0.0;
				why = "size " + Fmt(lots) + " lots rounds to 0 at 0.01 (lot rules not loaded yet)";
				return false;
			}
			return true;
		}
		double s = step > 0.0 ? step : UnknownRulesStep;
		double q = Math.Round(Math.Round(lots / s) * s, 8);
		if (q <= 0.0 || (min > 0.0 && q < min - 1e-9))
		{
			why = "size " + Fmt(lots) + " lots " + (min > 0.0 ? ("is below the minimum " + Fmt(min)) : "rounds to 0") + " (lot step " + Fmt(s) + ")";
			return false;
		}
		if (max > 0.0 && q > max)
		{
			q = max;
		}
		qty = q;
		return true;
	}

	private static string Fmt(double v)
	{
		return v.ToString("0.########", CultureInfo.InvariantCulture);
	}
}
