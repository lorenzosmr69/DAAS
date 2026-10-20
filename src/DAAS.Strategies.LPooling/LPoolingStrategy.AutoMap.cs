using System;
using System.Collections.Generic;
using System.Linq;
using FXCommonObjects;

namespace DAAS.Strategies.LPooling;

// Automatic symbol mapping between the fast feed and the two slow feeds (shared logic: StrategyAutoMap).
// An explicit Mapping entry always wins.
public partial class LPoolingStrategy
{
	// A property, so the clone copy and the registry saver (reflection over properties) keep it.
	public bool AutoMapping { get; set; } = true;

	private StrategyAutoMap autoMap;

	private StrategyAutoMap AutoMap => autoMap ?? (autoMap = new StrategyAutoMap(WriteLog));

	private static bool HasExplicitMapping(List<string> mappingList, string flatName)
	{
		foreach (string entry in mappingList.ToArray())
		{
			string[] kv = (entry ?? string.Empty).Split('=');
			if (kv.Length == 2 && kv[0] == flatName)
			{
				return true;
			}
		}
		return false;
	}

	// The broker (slow) name the classic rules give: suffix, slash.
	private static string ClassicSlowName(string name, string suffix, bool useSlash)
	{
		string flat = name.Replace("/", string.Empty);
		return (useSlash && flat.Length == 6) ? (flat.Substring(0, 3) + "/" + flat.Substring(3, 3) + suffix) : (flat + suffix);
	}

	public void RefreshAutoMapping()
	{
		AutoMap.Refresh(AutoMapping, lstInstruments.ToArray().Select(i => i?.Name), FastSession, FastSessionName, new[]
		{
			new StrategyAutoMap.Side { Session = SlowSession1, SessionName = SlowSessionName1, ClassicName = (string n) => ClassicSlowName(n, suffix1, useSlash1), HasExplicitMapping = (string n) => HasExplicitMapping(MappingList1, n) },
			new StrategyAutoMap.Side { Session = SlowSession2, SessionName = SlowSessionName2, ClassicName = (string n) => ClassicSlowName(n, suffix2, useSlash2), HasExplicitMapping = (string n) => HasExplicitMapping(MappingList2, n) }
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

	// The slow side is told apart by its mapping list (GetNameForInstrument gets the list, not the side).
	private string AutoSlowName(List<string> mappingList, string flatName)
	{
		int side = (mappingList == MappingList1) ? 0 : ((mappingList == MappingList2) ? 1 : (-1));
		return side < 0 ? null : AutoMap.SlowName(side, flatName);
	}
}
