using System;
using System.Collections.Generic;
using System.Linq;
using FXCommonObjects;

namespace DAAS.Strategies.OneLeg;

// Automatic symbol mapping between the fast and the slow feed (shared logic: StrategyAutoMap).
// An explicit Mapping entry always wins.
public partial class OneLegStrategy
{
	// A property, so the clone copy (reflection over properties) keeps it.
	public bool AutoMapping { get; set; } = true;

	private StrategyAutoMap autoMap;

	private StrategyAutoMap AutoMap => autoMap ?? (autoMap = new StrategyAutoMap(WriteLog));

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
		AutoMap.Refresh(AutoMapping, lstInstruments.ToArray().Select(i => i?.Name), FastSession, FastSessionName, new[]
		{
			new StrategyAutoMap.Side { Session = SlowSession, SessionName = SlowSessionName, ClassicName = ClassicSlowName, HasExplicitMapping = HasExplicitMapping }
		});
	}

	// Instrument name a fast-feed symbol stands for when the feed spells it differently, else null.
	private string AutoFastInstrument(string fastSymbol)
	{
		if (AutoMap.Due)
		{
			RefreshAutoMapping();
		}
		return AutoMap.FastInstrument(fastSymbol);
	}

	private string AutoSlowName(string flatName)
	{
		return AutoMap.SlowName(0, flatName);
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
