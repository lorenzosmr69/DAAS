using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

// Finds a feed's own name for an instrument when the two feeds spell it differently:
// a broker suffix (XAUUSD.r, US30.cash, EURUSDm, GER40_i), a slash (EUR/USD), or another
// common name for the same market (DJ30 = US30 = WS30, NAS100 = US100 = USTEC, GOLD = XAUUSD).
public static class SymbolAutoMap
{
	private static readonly string[][] Aliases = new string[][]
	{
		new string[] { "US30", "DJ30", "WS30", "DJI", "DJI30", "DOW", "DOW30", "DOWJONES", "USA30", "YM" },
		new string[] { "US500", "SPX500", "SP500", "SPX", "USA500", "US500USD", "SPXUSD", "SP", "ES" },
		new string[] { "US100", "NAS100", "USTEC", "NDX", "NDX100", "NQ100", "USA100", "USTECH", "USTECH100", "NASDAQ", "NASDAQ100", "NSDQ", "NSDQ100", "NAS", "NQ" },
		new string[] { "US2000", "RUSSELL2000", "RUSSELL", "RUT", "US2K", "RTY" },
		new string[] { "DE40", "DE30", "GER40", "GER30", "DAX", "DAX40", "DAX30", "GERMANY40", "GERMANY30", "DEU40" },
		new string[] { "UK100", "FTSE100", "FTSE", "GB100", "UKX" },
		new string[] { "JP225", "JPN225", "NIKKEI", "NIKKEI225", "NI225", "JAPAN225", "N225" },
		new string[] { "FR40", "FRA40", "CAC40", "CAC", "F40", "FRANCE40" },
		new string[] { "EU50", "EUSTX50", "STOXX50", "ESTX50", "SX5E", "EURO50", "STOXX50E" },
		new string[] { "AUS200", "AU200", "ASX200", "AUS", "AUSTRALIA200" },
		new string[] { "HK50", "HSI", "HK33", "HKG33", "HSI50", "HONGKONG50" },
		new string[] { "ES35", "SPA35", "IBEX35", "IBEX", "SPAIN35" },
		new string[] { "XAUUSD", "GOLD", "GOLDUSD" },
		new string[] { "XAGUSD", "SILVER", "SILVERUSD" },
		new string[] { "USOIL", "WTI", "XTIUSD", "USOUSD", "OILUSD", "CRUDEOIL", "CRUDE", "WTIUSD", "CL" },
		new string[] { "UKOIL", "BRENT", "XBRUSD", "UKOUSD", "BRENTUSD", "BRN" },
		new string[] { "XNGUSD", "NATGAS", "NGAS", "NG", "NATURALGAS" },
		new string[] { "BTCUSD", "BITCOIN", "XBTUSD" },
		new string[] { "ETHUSD", "ETHEREUM" }
	};

	private static readonly string[] SuffixWords = new string[] { "CASH", "SPOT", "MINI", "MICRO", "ECN", "PRO", "RAW", "STD", "ROLL" };

	private static readonly Dictionary<string, int> AliasGroup = BuildAliases();

	private static Dictionary<string, int> BuildAliases()
	{
		Dictionary<string, int> d = new Dictionary<string, int>(StringComparer.Ordinal);
		for (int i = 0; i < Aliases.Length; i++)
		{
			foreach (string a in Aliases[i])
			{
				d[a] = i;
			}
		}
		return d;
	}

	// The market part of a symbol name: no slash, no broker suffix, upper case.
	public static string Core(string name)
	{
		string s = (name ?? string.Empty).Trim().Replace("/", string.Empty);
		int start = 0;
		while (start < s.Length && !char.IsLetterOrDigit(s[start]))
		{
			start++;
		}
		s = s.Substring(start);
		int cut = s.IndexOfAny(new char[] { '.', '_', '#', '!', '-', ' ', '+', '@', '$', ':' });
		if (cut > 0)
		{
			s = s.Substring(0, cut);
		}
		string upper = s.ToUpperInvariant();
		foreach (string w in SuffixWords)
		{
			if (upper.Length > w.Length + 1 && upper.EndsWith(w, StringComparison.Ordinal))
			{
				s = s.Substring(0, s.Length - w.Length);
				upper = s.ToUpperInvariant();
				break;
			}
		}
		// A lower-case tail after an upper-case name is a broker suffix: EURUSDm, XAUUSDc.
		int end = s.Length;
		while (end > 0 && char.IsLower(s[end - 1]))
		{
			end--;
		}
		if (end >= 3 && end < s.Length && s.Take(end).Any(char.IsUpper))
		{
			s = s.Substring(0, end);
		}
		StringBuilder sb = new StringBuilder();
		foreach (char ch in s)
		{
			if (char.IsLetterOrDigit(ch))
			{
				sb.Append(char.ToUpperInvariant(ch));
			}
		}
		return sb.ToString();
	}

	public static bool SameMarket(string a, string b)
	{
		string ca = Core(a);
		string cb = Core(b);
		if (ca.Length == 0 || cb.Length == 0)
		{
			return false;
		}
		if (ca == cb)
		{
			return true;
		}
		return AliasGroup.TryGetValue(ca, out int ga) && AliasGroup.TryGetValue(cb, out int gb) && ga == gb;
	}

	// The candidate naming the same market as `name`, or null. Prefers the exact name, then the
	// same name without slash/case, then the same market without a suffix, then any suffix,
	// then an alias; ties go to the shortest name.
	public static string Find(string name, IEnumerable<string> candidates)
	{
		if (string.IsNullOrEmpty(name) || candidates == null)
		{
			return null;
		}
		List<string> list = candidates.Where(c => !string.IsNullOrEmpty(c)).Distinct(StringComparer.Ordinal).ToList();
		if (list.Contains(name))
		{
			return name;
		}
		string flat = name.Replace("/", string.Empty);
		string hit = list.FirstOrDefault(c => c.Replace("/", string.Empty).Equals(flat, StringComparison.OrdinalIgnoreCase));
		if (hit != null)
		{
			return hit;
		}
		string core = Core(name);
		if (core.Length == 0)
		{
			return null;
		}
		List<string> same = list.Where(c => Core(c) == core).OrderBy(c => c.Length).ThenBy(c => c, StringComparer.Ordinal).ToList();
		if (same.Count > 0)
		{
			return same.FirstOrDefault(c => c.Replace("/", string.Empty).Equals(core, StringComparison.OrdinalIgnoreCase)) ?? same[0];
		}
		if (!AliasGroup.TryGetValue(core, out int group))
		{
			return null;
		}
		// The alias listed first wins (the most common name), then the shortest spelling.
		return list.Select(c => new { c, core = Core(c) }).Where(x => AliasGroup.TryGetValue(x.core, out int g) && g == group).OrderBy(x => Array.IndexOf(Aliases[group], x.core)).ThenBy(x => x.c.Length).Select(x => x.c).FirstOrDefault();
	}
}
