using System;
using System.Collections.Generic;
using System.Linq;
using FXCommonObjects;

// Automatic symbol mapping for strategies that trade one instrument name on several sessions (OneLeg,
// OneLegRC, Lock*, CryptoLock, BrightDuo, BrightTrio, LPooling, Statistical). An instrument's name is
// matched to each session's own symbol list (suffixes, slashes, common aliases: see SymbolAutoMap) when
// the session does not list it under the name the classic rules (suffix, slash) give. An explicit
// Mapping entry always wins. Built from the sessions' symbol lists and rebuilt every 30 s (a list can
// change while the strategy runs); lookups are lock-free reads of the last build.
internal sealed class StrategyAutoMap
{
	// One slow (trading) side of the strategy.
	internal sealed class Side
	{
		public FXSession Session;
		public string SessionName;
		// The name the classic rules give for an instrument on this side (suffix, slash).
		public Func<string, string> ClassicName;
		// True when the side's Mapping box has a line for this (slash-free) instrument name.
		public Func<string, bool> HasExplicitMapping;
	}

	private const double RebuildSeconds = 30.0;

	private readonly Action<string> log;

	// Fast session symbol -> instrument name.
	private volatile Dictionary<string, string> fast = new Dictionary<string, string>(StringComparer.Ordinal);

	// Per side: instrument name -> that session's symbol.
	private volatile Dictionary<string, string>[] slow = new Dictionary<string, string>[0];

	private DateTime builtAt = DateTime.MinValue;

	private string logged = string.Empty;

	public StrategyAutoMap(Action<string> log)
	{
		this.log = log;
	}

	public bool Due => (DateTime.Now - builtAt).TotalSeconds >= RebuildSeconds;

	public static List<string> SymbolNames(FXSession session)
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

	// Matches every instrument to the fast session (null when the strategy has none) and to each side.
	public void Refresh(bool enabled, IEnumerable<string> instruments, FXSession fastSession, string fastSessionName, IList<Side> sides)
	{
		builtAt = DateTime.Now;
		Dictionary<string, string> f = new Dictionary<string, string>(StringComparer.Ordinal);
		Dictionary<string, string>[] s = new Dictionary<string, string>[sides?.Count ?? 0];
		for (int i = 0; i < s.Length; i++)
		{
			s[i] = new Dictionary<string, string>(StringComparer.Ordinal);
		}
		if (enabled)
		{
			List<string> fastNames = fastSession == null ? new List<string>() : SymbolNames(fastSession);
			HashSet<string> fastSet = new HashSet<string>(fastNames, StringComparer.Ordinal);
			List<string>[] sideNames = new List<string>[s.Length];
			HashSet<string>[] sideSets = new HashSet<string>[s.Length];
			for (int i = 0; i < s.Length; i++)
			{
				sideNames[i] = SymbolNames(sides[i].Session);
				sideSets[i] = new HashSet<string>(sideNames[i], StringComparer.Ordinal);
			}
			foreach (string name in (instruments ?? Enumerable.Empty<string>()).Where(n => !string.IsNullOrEmpty(n)).Distinct(StringComparer.Ordinal))
			{
				string flat = name.Replace("/", string.Empty);
				if (fastNames.Count > 0 && !fastSet.Contains(name) && !fastSet.Contains(flat) && !fastNames.Any(n => n.Replace("/", string.Empty) == name))
				{
					string hit = SymbolAutoMap.Find(name, fastNames);
					if (hit != null && !f.ContainsKey(hit))
					{
						f[hit] = name;
					}
				}
				for (int i = 0; i < s.Length; i++)
				{
					Side side = sides[i];
					string classic = side.ClassicName?.Invoke(name) ?? name;
					if (sideNames[i].Count == 0 || (side.HasExplicitMapping?.Invoke(flat) ?? false) || sideSets[i].Contains(classic))
					{
						continue;
					}
					// The suffix may already be part of the right name: try with it first.
					string hit = SymbolAutoMap.Find(classic, sideNames[i]) ?? SymbolAutoMap.Find(name, sideNames[i]);
					if (hit != null)
					{
						s[i][name] = hit;
					}
				}
			}
		}
		fast = f;
		slow = s;
		string text = string.Join(", ", f.Select(kv => kv.Value + " = " + kv.Key + " on " + fastSessionName)
			.Concat(s.SelectMany((m, i) => m.Select(kv => kv.Key + " = " + kv.Value + " on " + sides[i].SessionName))));
		if (text != logged)
		{
			logged = text;
			if (text.Length > 0)
			{
				log?.Invoke("Auto mapping: " + text);
			}
		}
	}

	// Instrument name a fast-session symbol stands for when that session spells it differently, else null.
	public string FastInstrument(string fastSymbol)
	{
		return fastSymbol != null && fast.TryGetValue(fastSymbol, out string n) ? n : null;
	}

	// The next Due check rebuilds (e.g. after the Mapping box changed).
	public void Invalidate()
	{
		builtAt = DateTime.MinValue;
	}

	// The side's symbol for an instrument when that session spells it differently, else null. Strategies look
	// it up by the stored instrument name or by the slash-free one (EUR/USD or EURUSD).
	public string SlowName(int side, string instrument)
	{
		Dictionary<string, string>[] s = slow;
		if (instrument == null || side < 0 || side >= s.Length)
		{
			return null;
		}
		if (s[side].TryGetValue(instrument, out string n))
		{
			return n;
		}
		foreach (KeyValuePair<string, string> kv in s[side])
		{
			if (kv.Key.Replace("/", string.Empty) == instrument)
			{
				return kv.Value;
			}
		}
		return null;
	}
}
