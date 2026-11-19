using System;
using System.Collections.Generic;
using System.Globalization;

// One news event as the news filter sees it: its time (PC clock) and the window around it.
public sealed class NewsHit
{
	public string Title = string.Empty;

	public string Currency = string.Empty;

	public DateTime Time;

	public DateTime WindowStart;

	public DateTime WindowEnd;

	// Same event = same key (title, currency and time).
	public string Key => Title + "|" + Currency + "|" + Time.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture);

	public string Describe()
	{
		CultureInfo inv = CultureInfo.InvariantCulture;
		return "'" + Title + "' (" + Currency + ") at " + Time.ToString("dd.MM HH:mm", inv) + ", window " + WindowStart.ToString("HH:mm:ss", inv) + "-" + WindowEnd.ToString("HH:mm:ss", inv);
	}
}

// Which instruments a news event of a currency affects (news filter, MainForm.NewsEventNow).
//
// As before, a symbol whose name contains the currency matches (EURUSD for USD and EUR). Indices,
// metals and oil carry no currency in their name, so they are matched by the start of the name:
// US30 / NAS100 / UsaInd / GOLD for USD, DE40 / GER40 / EU50 for EUR, UK100 for GBP, JP225 for JPY,
// and so on. The name is compared without broker decorations (case, '/', '.', '_', '-', '#').
// Event currency "ALL" matches everything.
public static class NewsMatch
{
	private static readonly Dictionary<string, string[]> Prefixes = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
	{
		{ "USD", new string[] {
			"US30", "US100", "US500", "US2000", "USTEC", "USTECH", "USIND", "USA", "USSPX", "US2K", "WS30", "DJ", "DOW", "NAS", "NDX", "SPX", "SP500", "SPY", "RTY", "RUSSELL",
			"XAU", "GOLD", "XAG", "SILVER", "XPT", "XPD", "WTI", "XTI", "USOIL", "CRUDE", "OIL", "BRENT", "XBR", "UKOIL", "NATGAS", "XNG", "DXY", "USDX" } },
		{ "EUR", new string[] { "DE30", "DE40", "GER", "DAX", "EU50", "EUSTX", "STOXX", "ESTX", "SX5E", "FRA40", "FR40", "CAC", "SPA35", "ES35", "IBEX", "IT40", "ITA40", "FTMIB", "NETH25", "AEX" } },
		{ "GBP", new string[] { "UK100", "FTSE", "GB100" } },
		{ "JPY", new string[] { "JP225", "JPN225", "JAP225", "J225", "NIKKEI", "NIK", "NI225" } },
		{ "AUD", new string[] { "AUS200", "AU200", "ASX" } },
		{ "CAD", new string[] { "CAN60", "CA60", "TSX" } },
		{ "CHF", new string[] { "SWI20", "SUI20", "CH20", "SMI" } },
		{ "CNY", new string[] { "CHINA50", "CHINAA50", "CN50", "CHN50", "A50" } },
		{ "HKD", new string[] { "HK50", "HKG33", "HSI", "HANGSENG" } },
		{ "NZD", new string[] { "NZ50" } }
	};

	public static bool Affects(string symbol, string currency)
	{
		if (string.IsNullOrWhiteSpace(symbol) || string.IsNullOrWhiteSpace(currency))
		{
			return false;
		}
		string cur = currency.Trim().ToUpperInvariant();
		if (cur == "ALL")
		{
			return true;
		}
		string name = Normalize(symbol);
		if (name.Contains(cur))
		{
			return true;
		}
		if (Prefixes.TryGetValue(cur, out string[] list))
		{
			foreach (string p in list)
			{
				if (name.StartsWith(p, StringComparison.Ordinal))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static string Normalize(string symbol)
	{
		char[] buf = new char[symbol.Length];
		int n = 0;
		foreach (char c in symbol)
		{
			if (c == '/' || c == '.' || c == '_' || c == '-' || c == '#' || c == ' ')
			{
				continue;
			}
			buf[n++] = char.ToUpperInvariant(c);
		}
		return new string(buf, 0, n);
	}
}
