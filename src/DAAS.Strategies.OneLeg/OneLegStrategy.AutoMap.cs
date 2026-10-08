using System;
using System.Collections.Generic;
using System.Linq;
using FXCommonObjects;

namespace DAAS.Strategies.OneLeg;

// Automatic symbol mapping between the fast and the slow feed. An instrument's name is matched
// to each feed's own symbol list (suffixes, slashes, common aliases: see SymbolAutoMap) when the
// feed does not list it under that exact name. An explicit Mapping entry always wins.
public partial class OneLegStrategy
{
	public bool AutoMapping = true;

	// Fast feed symbol -> instrument name, and instrument name -> slow feed symbol.
	private volatile Dictionary<string, string> autoFast = new Dictionary<string, string>(StringComparer.Ordinal);

	private volatile Dictionary<string, string> autoSlow = new Dictionary<string, string>(StringComparer.Ordinal);

	private DateTime autoMapBuiltAt = DateTime.MinValue;

	private string autoMapLogged = string.Empty;

	private static List<string> SymbolNames(FXSession session)
	{
		try
		{
			GInterface0 q = session?.QuotesSession as GInterface0;
			return q?.SymbolsList?.ToArray().Where(s => s != null).Select(s => s.Name).ToList() ?? new List<string>();
		}
		catch
		{
			return new List<string>();
		}
	}

	private bool HasExplicitMapping(string flatName)
	{
		foreach (string entry in MappingList.ToArray())
		{
			string[] kv = smethod_0(entry ?? string.Empty, '=');
			if (kv.Length == 2 && kv[0] == flatName)
			{
				return true;
			}
		}
		return false;
	}

	// The broker (slow) name the classic rules give: suffix, slash, explicit mapping.
	private string ClassicSlowName(string name)
	{
		string flat = name.Replace("/", string.Empty);
		return (useSlash && flat.Length == 6) ? (flat.Substring(0, 3) + "/" + flat.Substring(3, 3) + suffix) : (flat + suffix);
	}

	public void RefreshAutoMapping()
	{
		autoMapBuiltAt = DateTime.Now;
		Dictionary<string, string> fast = new Dictionary<string, string>(StringComparer.Ordinal);
		Dictionary<string, string> slow = new Dictionary<string, string>(StringComparer.Ordinal);
		if (AutoMapping)
		{
			List<string> fastNames = SymbolNames(FastSession);
			List<string> slowNames = SymbolNames(SlowSession);
			HashSet<string> fastSet = new HashSet<string>(fastNames, StringComparer.Ordinal);
			HashSet<string> slowSet = new HashSet<string>(slowNames, StringComparer.Ordinal);
			foreach (TInstrument inst in lstInstruments.ToArray())
			{
				string name = inst?.Name;
				if (string.IsNullOrEmpty(name))
				{
					continue;
				}
				string flat = name.Replace("/", string.Empty);
				if (fastNames.Count > 0 && !fastSet.Contains(name) && !fastSet.Contains(flat) && !fastNames.Any(n => n.Replace("/", string.Empty) == name))
				{
					string f = SymbolAutoMap.Find(name, fastNames);
					if (f != null && !fast.ContainsKey(f))
					{
						fast[f] = name;
					}
				}
				if (slowNames.Count > 0 && !HasExplicitMapping(flat) && !slowSet.Contains(ClassicSlowName(name)))
				{
					// The suffix may already be part of the right name: try with it first.
					string s = SymbolAutoMap.Find(ClassicSlowName(name), slowNames) ?? SymbolAutoMap.Find(name, slowNames);
					if (s != null)
					{
						slow[name] = s;
					}
				}
			}
		}
		autoFast = fast;
		autoSlow = slow;
		string text = string.Join(", ", fast.Select(kv => kv.Value + " = " + kv.Key + " on " + FastSessionName).Concat(slow.Select(kv => kv.Key + " = " + kv.Value + " on " + SlowSessionName)));
		if (text != autoMapLogged)
		{
			autoMapLogged = text;
			if (text.Length > 0)
			{
				WriteLog("Auto mapping: " + text);
			}
		}
	}

	// Rebuilt now and then: a feed's symbol list can change while the strategy runs.
	private void AutoMapTick()
	{
		if ((DateTime.Now - autoMapBuiltAt).TotalSeconds >= 30.0)
		{
			RefreshAutoMapping();
		}
	}

	// Instrument name a fast-feed symbol stands for when the feed spells it differently, else null.
	private string AutoFastInstrument(string fastSymbol)
	{
		AutoMapTick();
		return autoFast.TryGetValue(fastSymbol, out string n) ? n : null;
	}

	private string AutoSlowName(string flatName)
	{
		return autoSlow.TryGetValue(flatName, out string n) ? n : null;
	}

	// Max diff of every instrument back to "not seen yet".
	public void ClearMaxDiff(IEnumerable<int> rows = null)
	{
		TInstrument[] all = lstInstruments.ToArray();
		foreach (int i in rows ?? Enumerable.Range(0, all.Length))
		{
			if (i >= 0 && i < all.Length && all[i] != null)
			{
				all[i].MaxBuyDiff = -2147483647.0;
				all[i].MaxSellDiff = -2147483647.0;
			}
		}
	}
}
