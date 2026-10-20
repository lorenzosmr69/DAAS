using System;
using System.Collections.Generic;
using System.Linq;
using FXCommonObjects;

namespace DAAS.Strategies.Statistical;

// Automatic symbol mapping of the pairs' names to the two trading sessions (shared logic: StrategyAutoMap).
// Session 1 maps the pairs' Name1 values, session 2 the Name2 values, so each side has its own helper.
// An explicit Mapping entry always wins.
public partial class StatisticalStrategy
{
	// A property, so the clone copy (reflection over properties) keeps it and the registry save/load
	// (also reflection over properties) stores it under "AutoMapping".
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
			string[] kv = (entry ?? string.Empty).Split('=');
			if (kv.Length == 2 && kv[0] == flatName)
			{
				return true;
			}
		}
		return false;
	}

	// The broker name GetNameForInstrument gives without a Mapping line.
	private static string ClassicSlowName(string name, string suffix, bool useSlash)
	{
		if (string.IsNullOrEmpty(name))
		{
			return string.Empty;
		}
		return (useSlash && name.Length >= 6) ? (name.Substring(0, 3) + "/" + name.Substring(3, 3) + suffix) : (name + suffix);
	}

	public void RefreshAutoMapping()
	{
		StatisticalPair[] pairs = lstPairs.ToArray();
		AutoMap1.Refresh(AutoMapping, pairs.Select(p => p?.Name1), null, null, new[]
		{
			new StrategyAutoMap.Side
			{
				Session = SlowSession1,
				SessionName = SlowSessionName1,
				ClassicName = n => ClassicSlowName(n, suffix1, useSlash1),
				HasExplicitMapping = n => HasExplicitMapping(MappingList1, n)
			}
		});
		AutoMap2.Refresh(AutoMapping, pairs.Select(p => p?.Name2), null, null, new[]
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

	// Rebuilds the mapping when due (symbol lists can change while running) and moves a running pair
	// to the auto name once the session lists it. Called on the quote thread: never throws.
	private void AutoMapTick()
	{
		try
		{
			if (!AutoMap1.Due && !AutoMap2.Due)
			{
				return;
			}
			RefreshAutoMapping();
			if (!AutoMapping || status != StrategyStatus.Running)
			{
				return;
			}
			foreach (StatisticalPair pair in lstPairs.ToArray())
			{
				if (pair == null)
				{
					continue;
				}
				if (!string.IsNullOrEmpty(pair.RealName1) && AutoMap1.SlowName(0, pair.Name1) != null)
				{
					pair.RealName1 = GetNameForInstrument(pair.Name1, suffix1, MappingList1, useSlash1);
				}
				if (!string.IsNullOrEmpty(pair.RealName2) && AutoMap2.SlowName(0, pair.Name2) != null)
				{
					pair.RealName2 = GetNameForInstrument(pair.Name2, suffix2, MappingList2, useSlash2);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	// The auto name for an instrument on the side the Mapping list belongs to, else null.
	private string AutoSlowName(string name, List<string> mappingList)
	{
		if (!AutoMapping)
		{
			return null;
		}
		if (mappingList == MappingList1)
		{
			return AutoMap1.SlowName(0, name);
		}
		if (mappingList == MappingList2)
		{
			return AutoMap2.SlowName(0, name);
		}
		return null;
	}
}
