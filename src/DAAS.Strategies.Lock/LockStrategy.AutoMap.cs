using System;
using System.Collections.Generic;
using System.Linq;
using FXCommonObjects;

namespace DAAS.Strategies.Lock;

// Automatic symbol mapping between the fast feed and the two slow sessions (shared logic: StrategyAutoMap).
// An explicit Mapping entry always wins.
public partial class LockStrategy
{
	// A property, so the clone copy (reflection over properties) keeps it.
	public bool AutoMapping { get; set; } = true;

	private StrategyAutoMap autoMap;

	private StrategyAutoMap AutoMap => autoMap ?? (autoMap = new StrategyAutoMap(WriteLog));

	private static bool HasExplicitMapping(List<string> mappingList, string flatName)
	{
		foreach (string entry in mappingList.ToArray())
		{
			string[] kv = smethod_0(entry ?? string.Empty, '=');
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
		try
		{
			// Names and trading names: orders and quotes of a side use the trading name when one is set.
			string[] names = lstInstruments.ToArray().SelectMany(i => new[] { i?.Name, i?.TradingName }).ToArray();
			AutoMap.Refresh(AutoMapping, names, FastSession, FastSessionName, new[]
			{
				new StrategyAutoMap.Side { Session = SlowSession1, SessionName = SlowSessionName1, ClassicName = n => ClassicSlowName(n, suffix1, useSlash1), HasExplicitMapping = n => HasExplicitMapping(MappingList1, n) },
				new StrategyAutoMap.Side { Session = SlowSession2, SessionName = SlowSessionName2, ClassicName = n => ClassicSlowName(n, suffix2, useSlash2), HasExplicitMapping = n => HasExplicitMapping(MappingList2, n) }
			});
		}
		catch (Exception ex)
		{
			WriteLog("Auto mapping failed: " + ex.Message);
		}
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

	// The side's symbol for an instrument (the side is identified by its mapping list), else null.
	private string AutoSlowName(List<string> mappingList, string name)
	{
		int side = (mappingList == MappingList1) ? 0 : ((mappingList == MappingList2) ? 1 : (-1));
		return side < 0 ? null : AutoMap.SlowName(side, name);
	}
}
