using System;
using System.Collections.Generic;
using System.Linq;
using FXCommonObjects;

namespace ns0;

// Automatic symbol mapping between the fast feed and the two slow sessions (shared logic: StrategyAutoMap).
// One helper per side: AutoMap1 maps the rows' Name1 (SlowSession1), AutoMap2 the rows' Name2 (SlowSession2);
// each also maps its own names to the fast session. An explicit Mapping entry always wins.
public partial class CryptoLockStrategy
{
	// A property, so the clone copy (reflection over properties) keeps it.
	public bool AutoMapping { get; set; } = true;

	private StrategyAutoMap autoMap1;

	private StrategyAutoMap autoMap2;

	private StrategyAutoMap AutoMap1 => autoMap1 ?? (autoMap1 = new StrategyAutoMap(WriteLog));

	private StrategyAutoMap AutoMap2 => autoMap2 ?? (autoMap2 = new StrategyAutoMap(WriteLog));

	private static bool HasExplicitMapping(List<string> mappingList, string flatName)
	{
		if (mappingList == null)
		{
			return false;
		}
		foreach (string entry in mappingList.ToArray())
		{
			if (string.IsNullOrWhiteSpace(entry))
			{
				continue;
			}
			string[] kv = entry.Split('=');
			if (kv.Length == 2 && kv[0] == flatName)
			{
				return true;
			}
		}
		return false;
	}

	// The broker (slow) name the classic rules give: suffix, slash.
	private static string ClassicSlowName(string name, string suffix, bool slash)
	{
		string flat = name.Replace("/", string.Empty);
		return (slash && flat.Length == 6) ? (flat.Substring(0, 3) + "/" + flat.Substring(3, 3) + suffix) : (flat + suffix);
	}

	public void RefreshAutoMapping()
	{
		try
		{
			TLockInstrument[] rows = lstInstruments.ToArray();
			AutoMap1.Refresh(AutoMapping, rows.Select(i => i?.Name1), FastSession, FastSessionName, new[]
			{
				new StrategyAutoMap.Side
				{
					Session = SlowSession1,
					SessionName = SlowSessionName1,
					ClassicName = n => ClassicSlowName(n, suffix1, useSlash1),
					HasExplicitMapping = n => HasExplicitMapping(MappingList1, n)
				}
			});
			AutoMap2.Refresh(AutoMapping, rows.Select(i => i?.Name2), FastSession, FastSessionName, new[]
			{
				new StrategyAutoMap.Side
				{
					Session = SlowSession2,
					SessionName = SlowSessionName2,
					ClassicName = n => ClassicSlowName(n, suffix2, useSlash2),
					HasExplicitMapping = n => HasExplicitMapping(MappingList2, n)
				}
			});
		}
		catch (Exception)
		{
		}
	}

	// Instrument name a fast-feed symbol stands for as Name1 (side 0) or Name2 (side 1) of a row when the feed
	// spells it differently, else null.
	private string AutoFastInstrument(int side, string fastSymbol)
	{
		if (AutoMap1.Due || AutoMap2.Due)
		{
			RefreshAutoMapping();
		}
		return (side == 0 ? AutoMap1 : AutoMap2).FastInstrument(fastSymbol);
	}

	// The slow name for an instrument name when the mapping list of the given side has no line for it, else null.
	private string AutoSlowName(List<string> mappingList, string flatName)
	{
		if (mappingList == MappingList1)
		{
			return AutoMap1.SlowName(0, flatName);
		}
		return mappingList == MappingList2 ? AutoMap2.SlowName(0, flatName) : null;
	}
}
