using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using DAAS.Strategies;
using DAAS.Strategies.BrightDuo;
using DAAS.Strategies.BrightTrio;
using DAAS.Strategies.Hedge;
using DAAS.Strategies.HybridHedge;
using DAAS.Strategies.HybridHedgeCL;
using DAAS.Strategies.LPooling;
using DAAS.Strategies.Lock;
using DAAS.Strategies.MultiHedge;
using DAAS.Strategies.OneLeg;
using DAAS.Strategies.OneLegMartingale;
using DAAS.Strategies.Statistical;
using DAAS.Strategies.Triangular;
using FXCommonObjects;
using Newtonsoft.Json.Linq;

// Strategy setup from the command line: create a strategy of any built-in type without the
// parameter dialog, add/remove its instruments (pairs, rings), list sessions' symbols.
// Mirrors what the "Add strategy" menu and each type's parameter dialog do (see the notes at
// each step); settings are then changed with "set" like everything else.
public sealed partial class MainForm
{
	private static Type Setup_ClassOf(StrategyType t)
	{
		switch (t)
		{
		case StrategyType.OneLeg:
			return typeof(OneLegStrategy);
		case StrategyType.OneLegRC:
			return typeof(OneLegRCStrategy);
		case StrategyType.Lock:
		case StrategyType.LockCL:
		case StrategyType.LockCL2:
		case StrategyType.LockCL3:
			return typeof(LockStrategy);
		case StrategyType.CryptoLock:
			return typeof(ns0.CryptoLockStrategy);
		case StrategyType.Hedge:
			return typeof(HedgeStrategy);
		case StrategyType.HybridHedge:
			return typeof(HybridHedgeStrategy);
		case StrategyType.HybridHedgeCL:
			return typeof(HybridHedgeCLStrategy);
		case StrategyType.MultiHedge:
			return typeof(MultiHedgeStrategy);
		case StrategyType.Statistical:
			return typeof(StatisticalStrategy);
		case StrategyType.Triangular:
			return typeof(TriangularStrategy);
		case StrategyType.LPooling:
			return typeof(LPoolingStrategy);
		case StrategyType.BrightTrio:
			return typeof(BrightTrioStrategy);
		case StrategyType.BrightDuo:
			return typeof(BrightDuoStrategy);
		default:
			return null; // ProfitTrailing: declared but never implemented
		}
	}

	// Symbol members of an item, longest set first (an item class may also have a plain Name).
	private static readonly string[][] SetupSymbolSets = new string[][]
	{
		new string[] { "SymbolNameOn1", "SymbolNameOn2", "FastSymbolName" },
		new string[] { "Symbol1", "Symbol2", "Symbol3" },
		new string[] { "SymbolName1", "SymbolName2" },
		new string[] { "Name1", "Name2" },
		new string[] { "Name" }
	};

	private static MemberInfo Setup_Member(Type t, string name)
	{
		MemberInfo[] ms = t.GetMember(name, BindingFlags.Instance | BindingFlags.Public);
		foreach (MemberInfo m in ms)
		{
			if (m is FieldInfo || (m is PropertyInfo p && p.GetIndexParameters().Length == 0))
			{
				return m;
			}
		}
		return null;
	}

	private static Type Setup_MemberType(MemberInfo m)
	{
		return (m is PropertyInfo p) ? p.PropertyType : ((FieldInfo)m).FieldType;
	}

	private static void Setup_SetMember(object target, string name, object value)
	{
		MemberInfo m = Setup_Member(target.GetType(), name);
		if (m is PropertyInfo p && p.CanWrite)
		{
			p.SetValue(target, value);
		}
		else if (m is FieldInfo f)
		{
			f.SetValue(target, value);
		}
	}

	private static object Setup_GetMember(object target, string name)
	{
		MemberInfo m = Setup_Member(target.GetType(), name);
		if (m is PropertyInfo p)
		{
			return p.GetValue(target);
		}
		return (m as FieldInfo)?.GetValue(target);
	}

	private static string[] Setup_SymbolMembers(Type itemType)
	{
		foreach (string[] set in SetupSymbolSets)
		{
			bool all = true;
			foreach (string n in set)
			{
				MemberInfo m = Setup_Member(itemType, n);
				all &= m != null && Setup_MemberType(m) == typeof(string);
			}
			if (all)
			{
				return set;
			}
		}
		return null;
	}

	// The item class of a strategy class's instrument list (lstInstruments, PairsList, ...).
	private static Type Setup_ItemType(Type strategyClass, out string listName)
	{
		listName = null;
		foreach (string[] entry in TgItemLists)
		{
			MemberInfo m = Setup_Member(strategyClass, entry[0]);
			if (m == null)
			{
				continue;
			}
			for (Type t = Setup_MemberType(m); t != null && t != typeof(object); t = t.BaseType)
			{
				if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>))
				{
					listName = entry[0];
					return t.GetGenericArguments()[0];
				}
			}
		}
		return null;
	}

	// Session-name members of a strategy class (FastSessionName, SlowSessionName1, FXSession1Name, ...).
	private static List<string> Setup_SessionMembers(Type strategyClass)
	{
		List<string> names = new List<string>();
		foreach (MemberInfo m in strategyClass.GetMembers(BindingFlags.Instance | BindingFlags.Public))
		{
			if (!(m is FieldInfo || m is PropertyInfo) || Setup_MemberType(m) != typeof(string))
			{
				continue;
			}
			string n = m.Name;
			int s = n.IndexOf("Session", StringComparison.Ordinal);
			if (s >= 0 && n.IndexOf("Name", StringComparison.Ordinal) > s && !names.Contains(n))
			{
				names.Add(n);
			}
		}
		names.Sort(StringComparer.Ordinal);
		return names;
	}

	// What the dialogs' Apply does after sessions/mappings change, and what loading does:
	// resolve session names to FXSession objects and rebuild the symbol mapping lists.
	private void Setup_Wire(object strategy)
	{
		Type t = strategy.GetType();
		foreach (string name in new string[] { "AssignSessions", "AssignSessionsAndSymbols" })
		{
			MethodInfo assign = t.GetMethod(name, BindingFlags.Instance | BindingFlags.Public, null, new Type[] { typeof(List<FXSession>) }, null);
			if (assign != null)
			{
				try
				{
					assign.Invoke(strategy, new object[] { list_0 });
				}
				catch
				{
				}
				break;
			}
		}
		try
		{
			MethodInfo noArg = t.GetMethod("CreateMappingList", BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
			if (noArg != null)
			{
				noArg.Invoke(strategy, null);
				return;
			}
			MethodInfo twoArg = t.GetMethod("CreateMappingList", BindingFlags.Instance | BindingFlags.Public, null, new Type[] { typeof(List<string>), typeof(string) }, null);
			if (twoArg == null)
			{
				return;
			}
			for (int i = 1; i <= 3; i++)
			{
				if (Setup_GetMember(strategy, "MappingList" + i) is List<string> list && Setup_GetMember(strategy, "Mapping" + i) is string mapping)
				{
					twoArg.Invoke(strategy, new object[] { list, mapping });
				}
			}
		}
		catch
		{
		}
	}

	// Save now (so the new strategy/item's setting names exist for the settings editor) and
	// forget cached setting lists, which are derived from what is saved.
	private void Setup_Persist()
	{
		method_44();
		tgSettingsCache.Clear();
	}

	private JObject Cli_Types()
	{
		JArray arr = new JArray();
		foreach (StrategyType t in Enum.GetValues(typeof(StrategyType)))
		{
			Type cls = Setup_ClassOf(t);
			JObject o = new JObject();
			o["type"] = t.ToString();
			o["available"] = cls != null;
			if (cls != null)
			{
				o["class"] = cls.Name;
				o["sessions"] = new JArray(Setup_SessionMembers(cls));
				o["single_session_option"] = Setup_Member(cls, "singleSession") != null;
				Type item = Setup_ItemType(cls, out string listName);
				string[] symbols = (item == null) ? null : Setup_SymbolMembers(item);
				o["items"] = listName;
				o["item_symbols"] = (symbols == null) ? new JArray() : new JArray(symbols);
				o["items_supported"] = item != null && symbols != null && t != StrategyType.MultiHedge;
			}
			arr.Add(o);
		}
		return Cli_Ok(arr);
	}

	private JObject Cli_Create(JObject req)
	{
		string typeName = ((string)req["type"] ?? string.Empty).Trim();
		StrategyType type;
		try
		{
			type = (StrategyType)Enum.Parse(typeof(StrategyType), typeName, ignoreCase: true);
		}
		catch
		{
			return LocalControl.Error("unknown strategy type '" + typeName + "' (see: daas types)");
		}
		Type cls = Setup_ClassOf(type);
		if (cls == null)
		{
			return LocalControl.Error(type + " is not implemented in DAAS");
		}
		string name = ((string)req["name"] ?? string.Empty).Trim();
		if (name.Length == 0 || GClass30.smethod_1(name))
		{
			return LocalControl.Error("invalid name '" + name + "'");
		}
		if (Telegram_Find(name) != null)
		{
			return LocalControl.Error("a strategy named '" + name + "' already exists");
		}
		if (cliLab.IsLab(name) && Lab_Count(cliLab) >= cliLab.MaxStrategies)
		{
			return LocalControl.Error("lab is full (" + cliLab.MaxStrategies + " lab strategies)");
		}
		// As the "Add strategy" menu handlers: new X(alerts), type / singleSession for the
		// variants that share a class, arbStrategies for the OneLeg family.
		object strategy;
		try
		{
			strategy = Activator.CreateInstance(cls, list_3);
		}
		catch (Exception ex)
		{
			return LocalControl.Error("could not create " + type + ": " + (ex.InnerException ?? ex).Message);
		}
		GInterface3 s = GClass10.smethod_0(strategy);
		s.type = type;
		if (Setup_Member(cls, "singleSession") != null)
		{
			Setup_SetMember(strategy, "singleSession", (bool?)req["single"] ?? false);
		}
		if (Setup_Member(cls, "arbStrategies") != null)
		{
			Setup_SetMember(strategy, "arbStrategies", list_1);
		}
		s.label = name;
		s.autorun = false;
		list_1.Add(strategy);
		method_42(strategy);
		Setup_Persist();
		JObject o = Cli_Strategy(s, list_1.Count, detail: false);
		o["sessions"] = new JArray(Setup_SessionMembers(cls));
		o["message"] = "Created " + type + " '" + name + "' (stopped, no instruments). Next: set its sessions, add instruments, review settings.";
		return Cli_Ok(o);
	}

	private JObject Cli_AddItem(GInterface3 s, JObject req)
	{
		if (s.status == DAAS.Strategies.StrategyStatus.Running)
		{
			return LocalControl.Error("'" + s.label + "' is running; stop it first");
		}
		if (s.type == StrategyType.MultiHedge)
		{
			return LocalControl.Error("MultiHedge pairs depend on its session-combination tables; add them in the app");
		}
		IList list = Tg_ItemList(s, out string _);
		Type itemType = Setup_ItemType(s.GetType(), out string listName);
		string[] members = (itemType == null) ? null : Setup_SymbolMembers(itemType);
		if (list == null || members == null)
		{
			return LocalControl.Error(s.type + " has no instrument list the command line can fill");
		}
		List<string> symbols = new List<string>();
		foreach (JToken t in (req["symbols"] as JArray) ?? new JArray())
		{
			string sym = ((string)t ?? string.Empty).Trim();
			if (sym.Length > 0)
			{
				symbols.Add(sym);
			}
		}
		if (symbols.Count != members.Length)
		{
			return LocalControl.Error(s.type + " items need " + members.Length + " symbol(s): " + string.Join(", ", members));
		}
		object item;
		try
		{
			item = Activator.CreateInstance(itemType);
		}
		catch (Exception ex)
		{
			return LocalControl.Error("could not create a " + itemType.Name + ": " + (ex.InnerException ?? ex).Message);
		}
		for (int i = 0; i < members.Length; i++)
		{
			Setup_SetMember(item, members[i], symbols[i]);
		}
		string label = ((string)req["label"] ?? string.Empty).Trim();
		if (label.Length == 0)
		{
			label = string.Join("/", symbols);
		}
		foreach (string labelMember in new string[] { "PairLabel", "label" })
		{
			if (Setup_Member(itemType, labelMember) != null && Setup_MemberType(Setup_Member(itemType, labelMember)) == typeof(string))
			{
				Setup_SetMember(item, labelMember, label);
			}
		}
		// Most item classes give themselves a random order comment; hedge pairs leave it to the
		// user, so give each leg a unique one (the strategy matches its orders by comment).
		foreach (string c in new string[] { "Comment1", "Comment2" })
		{
			MemberInfo m = Setup_Member(itemType, c);
			if (m != null && Setup_MemberType(m) == typeof(string) && string.IsNullOrEmpty(Setup_GetMember(item, c) as string))
			{
				Setup_SetMember(item, c, "c_" + Guid.NewGuid().GetHashCode().ToString(CultureInfo.InvariantCulture));
			}
		}
		list.Add(item);
		List<string> capped = cliLab.IsLab(s.label) ? Lab_CapLots(s, cliLab.MaxLots) : new List<string>();
		Setup_Wire(s);
		Setup_Persist();
		JObject o = new JObject();
		o["strategy"] = s.label;
		o["item"] = list.Count;
		o["name"] = Tg_ItemName(item, list.Count - 1);
		o["symbols"] = new JArray(members);
		o["capped"] = new JArray(capped);
		o["warnings"] = new JArray(Setup_UnknownSymbols(s, symbols));
		o["message"] = "Added item " + list.Count + " '" + Tg_ItemName(item, list.Count - 1) + "' to '" + s.label + "'";
		return Cli_Ok(o);
	}

	// A strategy only receives prices for symbols in its sessions' symbol lists (connectors
	// subscribe their whole list on connect). Mapping/suffix settings may rename symbols per
	// session, so this is a warning, not an error.
	private List<string> Setup_UnknownSymbols(GInterface3 s, List<string> symbols)
	{
		HashSet<string> known = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<string> sessions = new List<string>();
		foreach (string member in Setup_SessionMembers(s.GetType()))
		{
			string name = Setup_GetMember(s, member) as string;
			FXSession f = string.IsNullOrEmpty(name) ? null : list_0.Find((FXSession x) => x.SessionName == name);
			if (f == null || sessions.Contains(f.SessionName))
			{
				continue;
			}
			sessions.Add(f.SessionName);
			foreach (GInterface0 c in new GInterface0[] { f.quoteSession, f.tradeSession })
			{
				try
				{
					foreach (GClass47 g in c?.SymbolsList ?? new FXSymbolList())
					{
						known.Add(g.Name);
					}
				}
				catch
				{
				}
			}
		}
		List<string> warnings = new List<string>();
		if (sessions.Count == 0)
		{
			warnings.Add("no sessions set yet: symbols not checked");
			return warnings;
		}
		foreach (string sym in symbols)
		{
			if (!known.Contains(sym))
			{
				warnings.Add("'" + sym + "' is not in the symbol lists of " + string.Join(", ", sessions) + " (fine only if a mapping/suffix translates it)");
			}
		}
		return warnings;
	}

	private JObject Cli_RemoveItem(GInterface3 s, JObject req)
	{
		if (s.status == DAAS.Strategies.StrategyStatus.Running)
		{
			return LocalControl.Error("'" + s.label + "' is running; stop it first");
		}
		if (Telegram_Orders(s) > 0)
		{
			return LocalControl.Error("'" + s.label + "' has open orders");
		}
		string scope = Cli_Scope(s, req, out string error);
		if (scope == null || scope == "s")
		{
			return LocalControl.Error(error ?? "which item? (number or name)");
		}
		IList list = Tg_ItemList(s, out string _);
		int index = int.Parse(scope.Substring(1), CultureInfo.InvariantCulture);
		string name = Tg_ItemName(list[index], index);
		list.RemoveAt(index);
		Setup_Persist();
		return Cli_Ok(new JObject(new JProperty("message", "Removed item " + (index + 1) + " '" + name + "' from '" + s.label + "'")));
	}

	private JObject Cli_Symbols(string session, string filter, int limit)
	{
		FXSession f = Cli_FindSession(session ?? string.Empty, out string error);
		if (f == null)
		{
			return LocalControl.Error(error);
		}
		JObject o = new JObject();
		o["session"] = f.SessionName;
		bool separate = f.TradeSession != null && f.TradeSession != f.QuotesSession;
		o["quote"] = Setup_SymbolRows(f.quoteSession, filter, limit);
		o["trade"] = separate ? Setup_SymbolRows(f.tradeSession, filter, limit) : new JArray();
		return Cli_Ok(o);
	}

	private static JArray Setup_SymbolRows(GInterface0 c, string filter, int limit)
	{
		JArray arr = new JArray();
		if (c?.SymbolsList == null)
		{
			return arr;
		}
		foreach (GClass47 g in c.SymbolsList.ToArray())
		{
			if (!string.IsNullOrEmpty(filter) && (g.Name ?? string.Empty).IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
			{
				continue;
			}
			JObject o = new JObject();
			o["name"] = g.Name;
			o["enabled"] = g.Enabled;
			o["digits"] = g.NumDigits;
			o["bid"] = g.double_4;
			o["ask"] = g.double_5;
			o["min_size"] = g.MinOrderSize;
			o["max_size"] = g.MaxOrderSize;
			arr.Add(o);
			if (limit > 0 && arr.Count >= limit)
			{
				break;
			}
		}
		return arr;
	}
}
