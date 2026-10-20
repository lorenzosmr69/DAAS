using System;
using System.Collections.Generic;
using System.Linq;
using FXCommonObjects;

namespace DAAS.Strategies.BrightDuo;

// Automatic symbol mapping between the fast feed and the two slow feeds (shared logic: StrategyAutoMap).
// An explicit Mapping entry always wins.
public partial class BrightDuoStrategy
{
	// A property, so the clone copy (reflection over properties) keeps it.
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

	// Instrument names (with and without slash) plus their trading names, in this order.
	private IEnumerable<string> AutoMapNames(BrightDuoInstrument[] all)
	{
		foreach (BrightDuoInstrument inst in all)
		{
			if (inst?.Name != null)
			{
				yield return inst.Name;
				yield return inst.Name.Replace("/", string.Empty);
			}
		}
		foreach (BrightDuoInstrument inst in all)
		{
			if (inst?.TradingName != null)
			{
				yield return inst.TradingName;
				yield return inst.TradingName.Replace("/", string.Empty);
			}
		}
	}

	public void RefreshAutoMapping()
	{
		try
		{
			BrightDuoInstrument[] all = lstInstruments.ToArray();
			AutoMap.Refresh(AutoMapping, AutoMapNames(all), FastSession, FastSessionName, new[]
			{
				new StrategyAutoMap.Side { Session = SlowSession1, SessionName = SlowSessionName1, ClassicName = n => ClassicSlowName(n, suffix1, useSlash1), HasExplicitMapping = n => HasExplicitMapping(MappingList1, n) },
				new StrategyAutoMap.Side { Session = SlowSession2, SessionName = SlowSessionName2, ClassicName = n => ClassicSlowName(n, suffix2, useSlash2), HasExplicitMapping = n => HasExplicitMapping(MappingList2, n) }
			});
		}
		catch (Exception ex)
		{
			WriteLog("Auto mapping refresh failed: " + ex.Message);
		}
	}

	private void RefreshAutoMappingIfDue()
	{
		if (AutoMap.Due)
		{
			RefreshAutoMapping();
		}
	}

	// Instrument name a fast-feed symbol stands for when the feed spells it differently, else null.
	private string AutoFastInstrument(string fastSymbol)
	{
		RefreshAutoMappingIfDue();
		return AutoMap.FastInstrument(fastSymbol);
	}

	// The slow side's symbol for a (slash-free) instrument name; the side is identified by its mapping list.
	private string AutoSlowName(string flatName, List<string> mappingList)
	{
		int side = mappingList == MappingList1 ? 0 : (mappingList == MappingList2 ? 1 : -1);
		return AutoMap.SlowName(side, flatName);
	}
}
