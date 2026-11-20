using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using FXCommonObjects;
using Microsoft.Win32;
using Newtonsoft.Json.Linq;

// Telegram strategy-settings editor.
//
// Works for every strategy type without per-type code: a strategy's settings are its public
// members of simple types (bool/int/double/string/TimeSpan/enum) whose names the strategy also
// writes to the registry in saveToRegistry, i.e. exactly what DAAS persists. Per-instrument (or
// per-pair / per-ring) settings are found the same way on the items of the strategy's item list.
//
// Screens: Settings home (sections) -> Section (settings with values, 8 per page) -> Editor (one
// setting). Booleans toggle with one tap from the section; numbers have +/- nudges; choices are
// buttons; anything can also be typed into the chat while its editor is open. Like the app's own
// dialog, settings are locked while the strategy is running (except Trading enabled / Auto-start).
// Changes are saved to the registry through method_44 a few seconds after the last edit.
public sealed partial class MainForm
{
	private sealed class TgSetting
	{
		public MemberInfo Member;

		public Type Type;

		public string Name;

		public string Section;
	}

	private sealed class TgUndo
	{
		public string Key;

		public string Scope;

		public int Index;

		public object OldValue;
	}

	private const int TgPageSize = 8;

	// Members never offered for editing (identity/runtime state that DAAS also writes to the registry).
	private static readonly HashSet<string> TgExcluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "type", "status", "errorCounter", "PnL", "tempId", "Recalculating", "offsetsRecalculated", "lotsGenerated", "Blocked", "CloseAll" };

	// Editable even while the strategy is running.
	private static readonly HashSet<string> TgLiveEditable = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "enabled", "autorun" };

	// Collections holding per-instrument / per-pair settings, with the button caption for them.
	private static readonly string[][] TgItemLists = new string[][]
	{
		new string[] { "lstInstruments", "📈 Instruments" },
		new string[] { "PairsList", "📈 Pairs" },
		new string[] { "lstPairs", "📈 Pairs" },
		new string[] { "rings", "📈 Rings" }
	};

	// Sections, in display order. A setting goes to the first section whose keywords match its name.
	private static readonly string[][] TgSections = new string[][]
	{
		new string[] { "general", "⚙️ General", "" },
		new string[] { "conn", "🔌 Connection", "session mapping suffix master copyfrom symbol name1 name2" },
		new string[] { "size", "📦 Size", "lot leverage accumulated maxorders volume" },
		new string[] { "entry", "🎯 Entry", "diff open entry direction calcmethod usedprice level reverse" },
		new string[] { "exit", "🚪 Exit", "stoploss takeprofit profit trail close exit tolerance" },
		new string[] { "partial", "✂️ Partial closes", "" },
		new string[] { "market", "🕯 Candles & trend", "" },
		new string[] { "spread", "📐 Spread & offsets", "spread offset slippage comission commission bid ask" },
		new string[] { "risk", "🛡 Risk", "equity maxerrors maxdelay loss lose hardsl disabletrading consecutive mintimesl sldelay" },
		new string[] { "time", "⏰ Timing", "time pause lifetime delay" },
		new string[] { "news", "📰 News", "news" },
		new string[] { "random", "🎲 Randomizer", "random" }
	};

	private static readonly Dictionary<string, string> TgFriendly = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "autorun", "Auto-start with DAAS" },
		{ "enabled", "Trading enabled" },
		{ "label", "Strategy name" },
		{ "FastSessionName", "Fast feed" },
		{ "SlowSessionName", "Trade account" },
		{ "SlowSessionName1", "Trade account 1" },
		{ "SlowSessionName2", "Trade account 2" },
		{ "SlowSessionName3", "Trade account 3" },
		{ "FXSession1Name", "Trade account 1" },
		{ "FXSession2Name", "Trade account 2" },
		{ "TimeToStartTrade", "Trading starts at" },
		{ "TimeToStopTrade", "Trading stops at" },
		{ "Lots", "Lot size" },
		{ "DiffToOpen", "Min difference to open" },
		{ "StopLoss", "Stop loss" },
		{ "TakeProfit", "Take profit" },
		{ "MaxOrdersTotal", "Max open orders" },
		{ "MaxEquityLossPercent", "Max equity loss %" },
		{ "MaxEquityLossValue", "Max equity loss (amount)" },
		{ "EquityLowBarrrier", "Equity low barrier" },
		{ "TotalInitialEquity", "Initial equity" },
		{ "UseNewsFilter", "News filter" },
		{ "usedPrice", "Price used" },
		{ "allowedDirection", "Allowed direction" },
		{ "Comission", "Commission" },
		{ "DealyedEntry", "Delayed entry" },
		{ "MaxConsecutiveLoseOrders", "Max consecutive losses" },
		{ "copyFrom", "Copy from master" },
		{ "masterStrategy", "Master strategy" },
		{ "Mapping", "Symbol mapping" },
		{ "suffix", "Symbol suffix" },
		{ "OffsetCalc", "Auto offset calculation" },
		{ "SlowBidOffset", "Bid offset" },
		{ "SlowAskOffset", "Ask offset" },
		{ "MinOrdLifetime", "Min order lifetime" },
		{ "HardSLFactor", "Hard SL factor" },
		{ "SLDelay", "SL delay" },
		{ "IgnoreMinTimeSL", "Ignore min time for SL" },
		{ "RealComments", "Real order comments" },
		{ "PartialCount", "Partial closes per order (0 = off)" },
		{ "PartialPercent", "Partial size (% of initial lot)" },
		{ "PartialDelaySec", "First partial after (s)" },
		{ "PartialIntervalSec", "Next partial every (s)" },
		{ "PartialOnlyInProfit", "Partial only in profit" },
		{ "PartialMinProfit", "Partial min profit (points)" },
		{ "PartialBreakEven", "Break-even after 1st partial" },
		{ "PartialBEOffset", "Break-even offset (points)" },
		{ "CandleTimeframeSec", "Candle length (s)" },
		{ "CandleAtrPeriod", "Average candle: ATR period" },
		{ "CandleFilters", "Use candles & trend (ATR / moving average)" },
		{ "CandleDiffFactor", "DiffToOpen at least x avg candles (0 = off)" },
		{ "TrendFilter", "Trend filter (up: buy only, down: sell only)" },
		{ "TrendMaType", "Trend moving average type" },
		{ "TrendMaPeriod", "Trend moving average (candles)" },
		{ "TrendSwingBars", "Swing high/low: candles each side" },
		{ "TrendStrengthAtr", "Trend strength (ATR from the MA)" }
	};

	// Quick-pick values for string settings whose valid values are known from the app's dialogs.
	private static string[] TgStringChoices(string name)
	{
		if (name.StartsWith("LimitOrdersType", StringComparison.OrdinalIgnoreCase))
		{
			return new string[] { "FOK", "IOC" };
		}
		if (name.EndsWith("Units", StringComparison.OrdinalIgnoreCase))
		{
			return new string[] { "Points", "Percent" };
		}
		if (name.Equals("TrendMaType", StringComparison.OrdinalIgnoreCase))
		{
			return new string[] { "EMA", "SMA" };
		}
		return null;
	}

	// Strategy settings DAAS persists but that an older registry may not hold yet (OneLeg partial
	// closes, candles & trend).
	private static readonly string[] TgAlwaysPersisted = new string[]
	{
		"PartialCount", "PartialPercent", "PartialDelaySec", "PartialIntervalSec",
		"PartialOnlyInProfit", "PartialMinProfit", "PartialBreakEven", "PartialBEOffset",
		"CandleFilters", "CandleTimeframeSec", "CandleAtrPeriod", "CandleDiffFactor", "TrendFilter",
		"TrendMaType", "TrendMaPeriod", "TrendSwingBars", "TrendStrengthAtr"
	};

	private readonly Dictionary<Type, List<TgSetting>> tgSettingsCache = new Dictionary<Type, List<TgSetting>>();

	// chat id -> setting that the next typed message will change ("<key>:<scope>:<index>").
	private readonly Dictionary<long, string> tgPendingInput = new Dictionary<long, string>();

	private readonly Dictionary<long, TgUndo> tgLastChange = new Dictionary<long, TgUndo>();

	private System.Windows.Forms.Timer tgSaveTimer;

	// ---------------------------------------------------------------- discovery

	private List<TgSetting> Tg_Settings(Type type, bool item)
	{
		if (tgSettingsCache.TryGetValue(type, out List<TgSetting> cached))
		{
			return cached;
		}
		Dictionary<string, int> persisted = Tg_PersistedNames(item);
		List<MemberInfo> members = new List<MemberInfo>();
		foreach (PropertyInfo p in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
		{
			if (p.CanRead && p.CanWrite && p.GetIndexParameters().Length == 0 && p.GetSetMethod() != null)
			{
				members.Add(p);
			}
		}
		foreach (FieldInfo f in type.GetFields(BindingFlags.Instance | BindingFlags.Public))
		{
			if (!f.IsInitOnly && !f.IsLiteral)
			{
				members.Add(f);
			}
		}
		members.Sort((a, b) => a.MetadataToken.CompareTo(b.MetadataToken));
		List<TgSetting> list = new List<TgSetting>();
		foreach (MemberInfo m in members)
		{
			Type t = (m is PropertyInfo pi) ? pi.PropertyType : ((FieldInfo)m).FieldType;
			if (!Tg_IsSimple(t) || TgExcluded.Contains(m.Name))
			{
				continue;
			}
			// Only what DAAS itself persists; fields are only trusted when confirmed that way.
			if (persisted.Count > 0 ? !persisted.ContainsKey(m.Name) : (m is FieldInfo))
			{
				continue;
			}
			string name = (item && m.Name.Equals("enabled", StringComparison.OrdinalIgnoreCase)) ? "Enabled" : Tg_Friendly(m.Name);
			list.Add(new TgSetting { Member = m, Type = t, Name = name, Section = Tg_SectionOf(m.Name) });
		}
		if (persisted.Count > 0)
		{
			// Same order as DAAS writes them (which follows its own settings dialog).
			list = list.OrderBy((TgSetting x) => persisted[x.Member.Name]).ToList();
			tgSettingsCache[type] = list;
		}
		return list;
	}

	// Value names DAAS wrote under Strategies\Strategy<n> (item = false) or one level deeper
	// (item = true), mapped to the position they were first written at.
	private Dictionary<string, int> Tg_PersistedNames(bool item)
	{
		Dictionary<string, int> names = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		Action<string[]> add = delegate(string[] valueNames)
		{
			foreach (string v in valueNames)
			{
				if (!names.ContainsKey(v))
				{
					names[v] = names.Count;
				}
			}
		};
		try
		{
			using (RegistryKey root = Registry.CurrentUser.OpenSubKey(string_3 + Class439.smethod_0(-435357638)))
			{
				if (root == null)
				{
					return names;
				}
				foreach (string sName in root.GetSubKeyNames())
				{
					using (RegistryKey sKey = root.OpenSubKey(sName))
					{
						if (sKey == null)
						{
							continue;
						}
						if (!item)
						{
							add(sKey.GetValueNames());
							continue;
						}
						foreach (string listName in sKey.GetSubKeyNames())
						{
							using (RegistryKey listKey = sKey.OpenSubKey(listName))
							{
								foreach (string itemName in listKey?.GetSubKeyNames() ?? new string[0])
								{
									using (RegistryKey itemKey = listKey.OpenSubKey(itemName))
									{
										if (itemKey != null)
										{
											add(itemKey.GetValueNames());
										}
									}
								}
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		if (!item && names.Count > 0)
		{
			// Saved by OneLegStrategy.saveToRegistry, but absent from a registry written by an older
			// version until the strategy is saved once: list them anyway.
			foreach (string v in TgAlwaysPersisted)
			{
				if (!names.ContainsKey(v))
				{
					names[v] = names.Count;
				}
			}
		}
		return names;
	}

	private static bool Tg_IsSimple(Type t)
	{
		return t == typeof(bool) || t == typeof(int) || t == typeof(double) || t == typeof(decimal) || t == typeof(long) || t == typeof(string) || t == typeof(TimeSpan) || t.IsEnum;
	}

	private static string Tg_SectionOf(string member)
	{
		string n = member.ToLowerInvariant();
		if (n.Contains("random"))
		{
			return "random";
		}
		if (n.Contains("news"))
		{
			return "news";
		}
		if (n == "spreadsl")
		{
			return "exit";
		}
		if (n.StartsWith("partial"))
		{
			return "partial";
		}
		if (n.StartsWith("candle") || n.StartsWith("trend"))
		{
			return "market";
		}
		for (int i = 1; i < TgSections.Length; i++)
		{
			foreach (string kw in TgSections[i][2].Split(' '))
			{
				if (kw.Length > 0 && n.Contains(kw))
				{
					return TgSections[i][0];
				}
			}
		}
		return "general";
	}

	private static string Tg_SectionTitle(string id)
	{
		foreach (string[] s in TgSections)
		{
			if (s[0] == id)
			{
				return s[1];
			}
		}
		return id;
	}

	// "MaxEquityLossPercent" -> "Max equity loss percent", unless a friendlier name is known.
	private static string Tg_Friendly(string member)
	{
		if (TgFriendly.TryGetValue(member, out string f))
		{
			return f;
		}
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < member.Length; i++)
		{
			char c = member[i];
			if (c == '_')
			{
				sb.Append(' ');
				continue;
			}
			bool boundary = i > 0 && ((char.IsUpper(c) && (char.IsLower(member[i - 1]) || (i + 1 < member.Length && char.IsLower(member[i + 1]) && char.IsUpper(member[i - 1])))) || (char.IsDigit(c) && !char.IsDigit(member[i - 1])));
			if (boundary)
			{
				sb.Append(' ');
			}
			sb.Append(c);
		}
		string[] words = sb.ToString().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int w = 0; w < words.Length; w++)
		{
			bool acronym = words[w].Length > 1 && words[w].All(char.IsUpper);
			if (!acronym)
			{
				words[w] = (w == 0) ? char.ToUpperInvariant(words[w][0]) + words[w].Substring(1).ToLowerInvariant() : words[w].ToLowerInvariant();
			}
		}
		return string.Join(" ", words);
	}

	// The strategy's per-instrument (pair, ring) list and its button caption, or null.
	private static IList Tg_ItemList(GInterface3 s, out string caption)
	{
		caption = null;
		Type t = s.GetType();
		foreach (string[] entry in TgItemLists)
		{
			object value = null;
			FieldInfo f = t.GetField(entry[0], BindingFlags.Instance | BindingFlags.Public);
			if (f != null)
			{
				value = f.GetValue(s);
			}
			else
			{
				PropertyInfo p = t.GetProperty(entry[0], BindingFlags.Instance | BindingFlags.Public);
				if (p != null && p.GetIndexParameters().Length == 0)
				{
					value = p.GetValue(s);
				}
			}
			if (value is IList list)
			{
				caption = entry[1];
				return list;
			}
		}
		return null;
	}

	private static string Tg_ItemName(object item, int index)
	{
		foreach (string n in new string[] { "Name", "PairLabel", "label", "getSymbolChain", "Name1", "SymbolName1", "SymbolNameOn1", "Symbol1" })
		{
			try
			{
				MemberInfo[] ms = item.GetType().GetMember(n, BindingFlags.Instance | BindingFlags.Public);
				if (ms.Length == 0)
				{
					continue;
				}
				object v = (ms[0] is PropertyInfo p) ? p.GetValue(item) : (ms[0] as FieldInfo)?.GetValue(item);
				string text = v as string;
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text;
				}
			}
			catch
			{
			}
		}
		return "#" + (index + 1);
	}

	// Scope "s" = the strategy itself, "i<n>" = item n of its item list.
	private object Tg_Target(GInterface3 s, string scope)
	{
		if (scope == "s")
		{
			return s;
		}
		if (scope.StartsWith("i") && int.TryParse(scope.Substring(1), out int n))
		{
			IList list = Tg_ItemList(s, out string _);
			if (list != null && n >= 0 && n < list.Count)
			{
				return list[n];
			}
		}
		return null;
	}

	private static object Tg_Get(TgSetting st, object target)
	{
		try
		{
			return (st.Member is PropertyInfo p) ? p.GetValue(target) : ((FieldInfo)st.Member).GetValue(target);
		}
		catch
		{
			return null;
		}
	}

	private static void Tg_RawSet(TgSetting st, object target, object value)
	{
		if (st.Member is PropertyInfo p)
		{
			p.SetValue(target, value);
		}
		else
		{
			((FieldInfo)st.Member).SetValue(target, value);
		}
	}

	private static string Tg_Format(object v)
	{
		if (v == null)
		{
			return "—";
		}
		if (v is bool b)
		{
			return b ? "ON" : "OFF";
		}
		if (v is double d)
		{
			return d.ToString("0.#####", CultureInfo.InvariantCulture);
		}
		if (v is decimal m)
		{
			return m.ToString("0.#####", CultureInfo.InvariantCulture);
		}
		if (v is TimeSpan ts)
		{
			return ts.ToString((ts.Seconds == 0) ? "hh\\:mm" : "hh\\:mm\\:ss", CultureInfo.InvariantCulture);
		}
		string s = Convert.ToString(v, CultureInfo.InvariantCulture);
		return (s.Length == 0) ? "(empty)" : s;
	}

	private static string Tg_TypeHint(TgSetting st)
	{
		Type t = st.Type;
		if (t == typeof(int) || t == typeof(long))
		{
			return "whole number";
		}
		if (t == typeof(double) || t == typeof(decimal))
		{
			return "number";
		}
		if (t == typeof(TimeSpan))
		{
			return "time like 08:30 on the PC clock; start = stop (e.g. both 00:00) = no limit";
		}
		if (t == typeof(bool))
		{
			return "on / off";
		}
		if (t.IsEnum)
		{
			return "choice";
		}
		return "text";
	}

	private static bool Tg_IsSession(TgSetting st)
	{
		// FastSessionName, SlowSessionName1, FXSession1Name, ...
		string n = st.Member.Name;
		return st.Type == typeof(string) && n.IndexOf("Session", StringComparison.Ordinal) >= 0 && n.IndexOf("Name", StringComparison.Ordinal) > n.IndexOf("Session", StringComparison.Ordinal);
	}

	private static string Tg_Short(string text, int max)
	{
		text = (text ?? string.Empty).Replace('\n', ' ');
		return (text.Length <= max) ? text : text.Substring(0, max - 1) + "…";
	}

	// ---------------------------------------------------------------- screens

	// Settings home: sections with their setting counts, the instrument list, and the lock state.
	private TelegramView Tg_SettingsHome(GInterface3 s, long chatId)
	{
		tgPendingInput.Remove(chatId);
		string key = Telegram_Key(s.label);
		bool running = s.status == DAAS.Strategies.StrategyStatus.Running;
		List<TgSetting> settings = Tg_Settings(s.GetType(), item: false);
		IList items = Tg_ItemList(s, out string itemsCaption);
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("⚙️ <b>" + Esc(s.label) + "</b>");
		sb.AppendLine(s.type + Telegram_Route(s, " · ") + " · " + (running ? "🟢 Running" : "⚪ Stopped"));
		sb.AppendLine();
		if (running)
		{
			sb.AppendLine("🔒 Settings are locked while the strategy runs (same as in the app). You can still browse them.");
			sb.AppendLine();
		}
		sb.Append("Choose what to change:");
		JArray rows = new JArray();
		JArray row = new JArray();
		foreach (string[] sec in TgSections)
		{
			int n = settings.Count((TgSetting x) => x.Section == sec[0]);
			if (n == 0)
			{
				continue;
			}
			row.Add(Button(sec[1], "sg:" + key + ":s:" + sec[0] + ":0"));
			if (row.Count == 2)
			{
				rows.Add(row);
				row = new JArray();
			}
		}
		if (row.Count > 0)
		{
			rows.Add(row);
		}
		if (items != null && items.Count > 0)
		{
			rows.Add(new JArray(Button(itemsCaption + " (" + items.Count + ")", (items.Count == 1) ? ("it:" + key + ":0") : ("il:" + key + ":0"))));
		}
		if (running)
		{
			rows.Add(new JArray(Button("⏹ Stop to edit", "xe?:" + key)));
		}
		rows.Add(new JArray(Button("⬅️ Back", "c:" + key)));
		return new TelegramView(sb.ToString(), Inline(rows), html: true);
	}

	private TelegramView Tg_ItemListView(GInterface3 s, int page, long chatId)
	{
		tgPendingInput.Remove(chatId);
		string key = Telegram_Key(s.label);
		IList items = Tg_ItemList(s, out string caption);
		if (items == null || items.Count == 0)
		{
			return Tg_SettingsHome(s, chatId);
		}
		int pages = (items.Count + TgPageSize - 1) / TgPageSize;
		page = Math.Max(0, Math.Min(page, pages - 1));
		StringBuilder sb = new StringBuilder();
		sb.AppendLine(caption + " · <b>" + Esc(s.label) + "</b>");
		sb.AppendLine();
		sb.Append("Pick one to edit its settings:");
		JArray rows = new JArray();
		for (int i = page * TgPageSize; i < Math.Min(items.Count, (page + 1) * TgPageSize); i++)
		{
			string state = Tg_ItemEnabledIcon(items[i]);
			rows.Add(new JArray(Button(state + Tg_ItemName(items[i], i), "it:" + key + ":" + i)));
		}
		Tg_AddPager(rows, pages, page, "il:" + key + ":");
		rows.Add(new JArray(Button("⬅️ Back", "st:" + key)));
		return new TelegramView(sb.ToString(), Inline(rows), html: true);
	}

	private static string Tg_ItemEnabledIcon(object item)
	{
		foreach (string n in new string[] { "Enabled", "enabled" })
		{
			MemberInfo[] ms = item.GetType().GetMember(n, BindingFlags.Instance | BindingFlags.Public);
			if (ms.Length > 0)
			{
				try
				{
					object v = (ms[0] is PropertyInfo p) ? p.GetValue(item) : (ms[0] as FieldInfo)?.GetValue(item);
					if (v is bool b)
					{
						return b ? "🟢 " : "⚪ ";
					}
				}
				catch
				{
				}
			}
		}
		return string.Empty;
	}

	// One instrument: its sections (same layout as the strategy's settings home).
	private TelegramView Tg_ItemHome(GInterface3 s, int index, long chatId)
	{
		tgPendingInput.Remove(chatId);
		string key = Telegram_Key(s.label);
		IList items = Tg_ItemList(s, out string caption);
		object item = Tg_Target(s, "i" + index);
		if (item == null)
		{
			return Tg_SettingsHome(s, chatId);
		}
		List<TgSetting> settings = Tg_Settings(item.GetType(), item: true);
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("📈 <b>" + Esc(Tg_ItemName(item, index)) + "</b> · " + Esc(s.label));
		sb.AppendLine();
		foreach (string n in new string[] { "Lots", "DiffToOpen", "StopLoss", "TakeProfit" })
		{
			TgSetting st = settings.FirstOrDefault((TgSetting x) => x.Member.Name == n);
			if (st != null)
			{
				sb.AppendLine(st.Name + ": <b>" + Esc(Tg_Format(Tg_Get(st, item))) + "</b>");
			}
		}
		sb.AppendLine();
		sb.Append("Choose what to change:");
		JArray rows = new JArray();
		JArray row = new JArray();
		foreach (string[] sec in TgSections)
		{
			if (!settings.Any((TgSetting x) => x.Section == sec[0]))
			{
				continue;
			}
			row.Add(Button(sec[1], "sg:" + key + ":i" + index + ":" + sec[0] + ":0"));
			if (row.Count == 2)
			{
				rows.Add(row);
				row = new JArray();
			}
		}
		if (row.Count > 0)
		{
			rows.Add(row);
		}
		rows.Add(new JArray(Button("⬅️ Back", (items != null && items.Count > 1) ? ("il:" + key + ":0") : ("st:" + key))));
		return new TelegramView(sb.ToString(), Inline(rows), html: true);
	}

	// A section: every setting with its current value; booleans toggle in place.
	private TelegramView Tg_SectionView(GInterface3 s, string scope, string section, int page, long chatId)
	{
		tgPendingInput.Remove(chatId);
		string key = Telegram_Key(s.label);
		object target = Tg_Target(s, scope);
		if (target == null)
		{
			return Tg_SettingsHome(s, chatId);
		}
		List<TgSetting> all = Tg_Settings(target.GetType(), scope != "s");
		List<int> idx = new List<int>();
		for (int i = 0; i < all.Count; i++)
		{
			if (all[i].Section == section)
			{
				idx.Add(i);
			}
		}
		int pages = Math.Max(1, (idx.Count + TgPageSize - 1) / TgPageSize);
		page = Math.Max(0, Math.Min(page, pages - 1));
		StringBuilder sb = new StringBuilder();
		string where = (scope == "s") ? Esc(s.label) : (Esc(Tg_ItemName(target, int.Parse(scope.Substring(1)))) + " · " + Esc(s.label));
		sb.AppendLine(Tg_SectionTitle(section) + " · <b>" + where + "</b>");
		if (s.status == DAAS.Strategies.StrategyStatus.Running)
		{
			sb.AppendLine("🔒 Locked while running");
		}
		sb.AppendLine();
		JArray rows = new JArray();
		for (int k = page * TgPageSize; k < Math.Min(idx.Count, (page + 1) * TgPageSize); k++)
		{
			TgSetting st = all[idx[k]];
			object v = Tg_Get(st, target);
			string data = (st.Type == typeof(bool)) ? ("sv:" + key + ":" + scope + ":" + idx[k] + ":t") : ("se:" + key + ":" + scope + ":" + idx[k]);
			if (st.Type == typeof(bool))
			{
				rows.Add(new JArray(Button(((v is bool b && b) ? "✅ " : "⬜ ") + st.Name, data)));
			}
			else
			{
				rows.Add(new JArray(Button(st.Name + " · " + Tg_Short(Tg_Format(v), 22), data)));
			}
		}
		sb.Append((page == 0 && idx.Count > 1) ? "Tap a setting to change it. Checkboxes switch with one tap." : "Tap a setting to change it.");
		Tg_AddPager(rows, pages, page, "sg:" + key + ":" + scope + ":" + section + ":");
		rows.Add(new JArray(Button("⬅️ Back", (scope == "s") ? ("st:" + key) : ("it:" + key + ":" + scope.Substring(1)))));
		return new TelegramView(sb.ToString(), Inline(rows), html: true);
	}

	// One setting: current value, quick buttons, and "type a new value".
	private TelegramView Tg_EditorView(GInterface3 s, string scope, int index, long chatId, string notice = null)
	{
		string key = Telegram_Key(s.label);
		object target = Tg_Target(s, scope);
		List<TgSetting> all = (target == null) ? null : Tg_Settings(target.GetType(), scope != "s");
		if (all == null || index < 0 || index >= all.Count)
		{
			return Tg_SettingsHome(s, chatId);
		}
		TgSetting st = all[index];
		object v = Tg_Get(st, target);
		bool locked = Tg_Locked(s, st);
		string self = key + ":" + scope + ":" + index;
		StringBuilder sb = new StringBuilder();
		if (notice != null)
		{
			sb.AppendLine(notice);
			sb.AppendLine();
		}
		sb.AppendLine("<b>" + Esc(st.Name) + "</b>");
		sb.AppendLine((scope == "s") ? Esc(s.label) : (Esc(Tg_ItemName(target, int.Parse(scope.Substring(1)))) + " · " + Esc(s.label)));
		sb.AppendLine();
		sb.AppendLine("Current: <code>" + Esc(Tg_Format(v)) + "</code>");
		JArray rows = new JArray();
		if (locked)
		{
			tgPendingInput.Remove(chatId);
			sb.AppendLine();
			sb.Append("🔒 Stop the strategy to change this.");
			rows.Add(new JArray(Button("⏹ Stop to edit", "xe?:" + key)));
		}
		else
		{
			List<string[]> choices = Tg_Choices(st, v);
			if (st.Type == typeof(bool))
			{
				// "T" toggles and stays in the editor ("t" from a section list returns to the list).
				rows.Add(new JArray(Button((v is bool b && b) ? "Turn OFF" : "Turn ON", "sv:" + self + ":T")));
			}
			else if (choices != null)
			{
				// Number nudges sit on one row (−10 −1 +1 +10); choices two per row.
				int perRow = choices.All((string[] c) => c[1].StartsWith("d")) ? 4 : 2;
				JArray row = new JArray();
				foreach (string[] c in choices)
				{
					row.Add(Button(c[0], "sv:" + self + ":" + c[1]));
					if (row.Count == perRow)
					{
						rows.Add(row);
						row = new JArray();
					}
				}
				if (row.Count > 0)
				{
					rows.Add(row);
				}
			}
			if (st.Type != typeof(bool) && !st.Type.IsEnum && !Tg_IsSession(st))
			{
				tgPendingInput[chatId] = self;
				sb.AppendLine();
				sb.Append("✏️ Type a new value (" + Tg_TypeHint(st) + ")" + ((choices != null) ? " or tap a button." : "."));
			}
			else
			{
				tgPendingInput.Remove(chatId);
			}
		}
		if (tgLastChange.TryGetValue(chatId, out TgUndo u) && u.Key == key && u.Scope == scope && u.Index == index)
		{
			rows.Add(new JArray(Button("↩️ Undo (" + Tg_Short(Tg_Format(u.OldValue), 20) + ")", "su:" + key)));
		}
		rows.Add(new JArray(Button("⬅️ Back", "sg:" + key + ":" + scope + ":" + st.Section + ":" + Tg_PageOf(all, index))));
		return new TelegramView(sb.ToString(), Inline(rows), html: true);
	}

	private static int Tg_PageOf(List<TgSetting> all, int index)
	{
		int pos = 0;
		for (int i = 0; i < index; i++)
		{
			if (all[i].Section == all[index].Section)
			{
				pos++;
			}
		}
		return pos / TgPageSize;
	}

	// Quick buttons for a setting as {caption, op}; null when it only takes typed input.
	private List<string[]> Tg_Choices(TgSetting st, object v)
	{
		List<string[]> list = new List<string[]>();
		if (st.Type.IsEnum)
		{
			string[] names = Enum.GetNames(st.Type);
			for (int i = 0; i < names.Length; i++)
			{
				list.Add(new string[] { ((v != null && v.ToString() == names[i]) ? "● " : "") + names[i], "o" + i });
			}
			return list;
		}
		if (Tg_IsSession(st))
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				string name = list_0[i].SessionName;
				list.Add(new string[] { ((v as string) == name ? "● " : "") + name, "o" + i });
			}
			return list;
		}
		if (st.Type == typeof(string))
		{
			string[] known = TgStringChoices(st.Member.Name);
			if (known == null)
			{
				return null;
			}
			for (int i = 0; i < known.Length; i++)
			{
				list.Add(new string[] { ((v as string) == known[i] ? "● " : "") + known[i], "o" + i });
			}
			return list;
		}
		if (st.Type == typeof(TimeSpan))
		{
			list.Add(new string[] { "00:00 (off)", "z" });
			return list;
		}
		if (st.Type == typeof(int) || st.Type == typeof(long))
		{
			long cur = Convert.ToInt64(v ?? 0, CultureInfo.InvariantCulture);
			long big = (Math.Abs(cur) >= 1000) ? 1000 : ((Math.Abs(cur) >= 100) ? 100 : 10);
			list.Add(new string[] { "−" + big, "d-" + big });
			list.Add(new string[] { "−1", "d-1" });
			list.Add(new string[] { "+1", "d1" });
			list.Add(new string[] { "+" + big, "d" + big });
			return list;
		}
		if (st.Type == typeof(double) || st.Type == typeof(decimal))
		{
			double cur = Math.Abs(Convert.ToDouble(v ?? 0.0, CultureInfo.InvariantCulture));
			double small = (cur >= 1000) ? 10 : ((cur >= 100) ? 1 : ((cur >= 1 || cur == 0) ? 0.1 : 0.01));
			if (st.Member.Name.IndexOf("lot", StringComparison.OrdinalIgnoreCase) >= 0 && cur < 10)
			{
				small = 0.01;
			}
			double big = small * 10;
			list.Add(new string[] { "−" + Tg_Num(big), "d-" + Tg_Num(big) });
			list.Add(new string[] { "−" + Tg_Num(small), "d-" + Tg_Num(small) });
			list.Add(new string[] { "+" + Tg_Num(small), "d" + Tg_Num(small) });
			list.Add(new string[] { "+" + Tg_Num(big), "d" + Tg_Num(big) });
			return list;
		}
		return null;
	}

	private static string Tg_Num(double d)
	{
		return d.ToString("0.#####", CultureInfo.InvariantCulture);
	}

	private static void Tg_AddPager(JArray rows, int pages, int page, string prefix)
	{
		if (pages <= 1)
		{
			return;
		}
		JArray nav = new JArray();
		nav.Add(Button((page > 0) ? "◀️" : "·", prefix + Math.Max(0, page - 1)));
		nav.Add(Button((page + 1) + " / " + pages, prefix + page));
		nav.Add(Button((page < pages - 1) ? "▶️" : "·", prefix + Math.Min(pages - 1, page + 1)));
		rows.Add(nav);
	}

	private static bool Tg_Locked(GInterface3 s, TgSetting st)
	{
		return s.status == DAAS.Strategies.StrategyStatus.Running && !TgLiveEditable.Contains(st.Member.Name);
	}

	// ---------------------------------------------------------------- changing values

	// Applies a button op ("t" toggle, "d<delta>", "o<choice>", "z" zero time) to one setting.
	private string Tg_ApplyOp(GInterface3 s, string scope, int index, string op, long chatId)
	{
		object target = Tg_Target(s, scope);
		List<TgSetting> all = (target == null) ? null : Tg_Settings(target.GetType(), scope != "s");
		if (all == null || index < 0 || index >= all.Count)
		{
			return "Setting not found";
		}
		TgSetting st = all[index];
		object cur = Tg_Get(st, target);
		object next;
		try
		{
			if (op == "t" || op == "T")
			{
				next = !(cur is bool b && b);
			}
			else if (op == "z")
			{
				next = TimeSpan.Zero;
			}
			else if (op.StartsWith("d"))
			{
				double delta = double.Parse(op.Substring(1), CultureInfo.InvariantCulture);
				double value = Math.Round(Convert.ToDouble(cur ?? 0, CultureInfo.InvariantCulture) + delta, 8);
				next = Convert.ChangeType(value, st.Type, CultureInfo.InvariantCulture);
			}
			else if (op.StartsWith("o"))
			{
				int i = int.Parse(op.Substring(1), CultureInfo.InvariantCulture);
				if (st.Type.IsEnum)
				{
					next = Enum.Parse(st.Type, Enum.GetNames(st.Type)[i]);
				}
				else if (Tg_IsSession(st))
				{
					next = list_0[i].SessionName;
				}
				else
				{
					next = TgStringChoices(st.Member.Name)[i];
				}
			}
			else
			{
				return "Unknown action";
			}
		}
		catch
		{
			return "Invalid value";
		}
		return Tg_SetValue(s, scope, index, st, target, next, chatId);
	}

	// A typed reply to an open editor. Returns the editor redrawn with the outcome on top.
	private TelegramView Tg_ApplyTyped(long chatId, string pending, string text)
	{
		string[] p = pending.Split(':');
		GInterface3 s = Telegram_FindByKey(p[0]);
		int index = int.Parse(p[2], CultureInfo.InvariantCulture);
		if (s == null)
		{
			tgPendingInput.Remove(chatId);
			return Telegram_HomeView();
		}
		object target = Tg_Target(s, p[1]);
		List<TgSetting> all = (target == null) ? null : Tg_Settings(target.GetType(), p[1] != "s");
		if (all == null || index >= all.Count)
		{
			return Tg_SettingsHome(s, chatId);
		}
		TgSetting st = all[index];
		if (!Tg_TryParse(st, text.Trim(), out object value, out string error))
		{
			return Tg_EditorView(s, p[1], index, chatId, "⚠️ " + Esc(error));
		}
		string result = Tg_SetValue(s, p[1], index, st, target, value, chatId);
		return Tg_EditorView(s, p[1], index, chatId, Esc(result));
	}

	private static bool Tg_TryParse(TgSetting st, string text, out object value, out string error)
	{
		value = null;
		error = null;
		Type t = st.Type;
		try
		{
			if (t == typeof(bool))
			{
				string l = text.ToLowerInvariant();
				if (l == "on" || l == "yes" || l == "true" || l == "1")
				{
					value = true;
				}
				else if (l == "off" || l == "no" || l == "false" || l == "0")
				{
					value = false;
				}
				else
				{
					error = "Send on or off.";
					return false;
				}
				return true;
			}
			if (t == typeof(int) || t == typeof(long) || t == typeof(double) || t == typeof(decimal))
			{
				string n = text.Replace(" ", "").Replace(',', '.');
				if (!double.TryParse(n, NumberStyles.Float, CultureInfo.InvariantCulture, out double d))
				{
					error = "'" + text + "' is not a number.";
					return false;
				}
				if ((t == typeof(int) || t == typeof(long)) && d != Math.Floor(d))
				{
					error = "Send a whole number.";
					return false;
				}
				value = Convert.ChangeType(d, t, CultureInfo.InvariantCulture);
				return true;
			}
			if (t == typeof(TimeSpan))
			{
				if (text == "0" || text.Equals("off", StringComparison.OrdinalIgnoreCase))
				{
					value = TimeSpan.Zero;
					return true;
				}
				if (TimeSpan.TryParseExact(text, new string[] { "h\\:mm", "hh\\:mm", "h\\:mm\\:ss", "hh\\:mm\\:ss" }, CultureInfo.InvariantCulture, out TimeSpan ts) && ts < TimeSpan.FromDays(1))
				{
					value = ts;
					return true;
				}
				error = "Send a time like 08:30.";
				return false;
			}
			if (t.IsEnum)
			{
				value = Enum.Parse(t, text, ignoreCase: true);
				return true;
			}
			value = text;
			return true;
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return false;
		}
	}

	// Sets one value with the same side effects the app's dialog has, remembers it for Undo and
	// schedules the registry save. Returns a one-line outcome.
	private string Tg_SetValue(GInterface3 s, string scope, int index, TgSetting st, object target, object value, long chatId)
	{
		if (Tg_Locked(s, st))
		{
			return "🔒 Stop the strategy first";
		}
		object old = Tg_Get(st, target);
		if (Equals(old, value))
		{
			return "No change";
		}
		string name = st.Member.Name;
		if (scope == "s" && name == "label")
		{
			string label = ((value as string) ?? string.Empty).Trim();
			if (label.Length == 0 || GClass30.smethod_1(label))
			{
				return "⚠️ Invalid name";
			}
			if (Telegram_Find(label) != null)
			{
				return "⚠️ A strategy with that name already exists";
			}
			value = label;
		}
		FXSession session = null;
		if (Tg_IsSession(st))
		{
			session = list_0.FirstOrDefault((FXSession x) => x.SessionName == (value as string));
			if (session == null)
			{
				return "⚠️ No session named '" + value + "'";
			}
		}
		try
		{
			Tg_RawSet(st, target, value);
		}
		catch (Exception ex)
		{
			return "⚠️ " + ((ex.InnerException ?? ex).Message);
		}
		// Side effects mirrored from the strategy dialogs.
		try
		{
			if (session != null)
			{
				// FastSessionName -> FastSession, SlowSessionName1 -> SlowSession1, FXSession1Name -> FXSession1.
				int at = name.LastIndexOf("Name", StringComparison.Ordinal);
				string objName = name.Remove(at, 4);
				MemberInfo[] ms = target.GetType().GetMember(objName, BindingFlags.Instance | BindingFlags.Public);
				if (ms.Length > 0)
				{
					if (ms[0] is FieldInfo f && f.FieldType == typeof(FXSession))
					{
						f.SetValue(target, session);
					}
					else if (ms[0] is PropertyInfo p && p.PropertyType == typeof(FXSession) && p.CanWrite)
					{
						p.SetValue(target, session);
					}
				}
			}
			if (name.IndexOf("Mapping", StringComparison.OrdinalIgnoreCase) >= 0 || name.Equals("suffix", StringComparison.OrdinalIgnoreCase))
			{
				target.GetType().GetMethod("CreateMappingList", BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null)?.Invoke(target, null);
			}
			if (name == "EnableEquityControl" && scope == "s")
			{
				FieldInfo init = target.GetType().GetField("TotalInitialEquity", BindingFlags.Instance | BindingFlags.Public);
				if (init != null && init.FieldType == typeof(double))
				{
					init.SetValue(target, (value is bool on && on) ? s.GetTotalEquity() : 0.0);
				}
			}
		}
		catch
		{
		}
		tgLastChange[chatId] = new TgUndo
		{
			Key = Telegram_Key(s.label),
			Scope = scope,
			Index = index,
			OldValue = old
		};
		Tg_ScheduleSave();
		return "✅ " + st.Name + ": " + Tg_Format(old) + " → " + Tg_Format(value);
	}

	// Registry save shortly after the last change, so a burst of taps writes (and backs up) once.
	private void Tg_ScheduleSave()
	{
		if (tgSaveTimer == null)
		{
			tgSaveTimer = new System.Windows.Forms.Timer();
			tgSaveTimer.Interval = 4000;
			tgSaveTimer.Tick += delegate
			{
				tgSaveTimer.Stop();
				try
				{
					method_44();
				}
				catch
				{
				}
			};
		}
		tgSaveTimer.Stop();
		tgSaveTimer.Start();
	}

	// ---------------------------------------------------------------- routing

	// Settings-related button presses. Returns null when the action is not a settings action.
	private TelegramView Tg_SettingsCallback(string[] parts, GInterface3 s, long chatId)
	{
		string action = parts[0];
		switch (action)
		{
		case "st":
			return Tg_SettingsHome(s, chatId);
		case "il":
			return Tg_ItemListView(s, Tg_Int(parts, 2), chatId);
		case "it":
			return Tg_ItemHome(s, Tg_Int(parts, 2), chatId);
		case "sg":
			return Tg_SectionView(s, parts[2], parts[3], Tg_Int(parts, 4), chatId);
		case "se":
			return Tg_EditorView(s, parts[2], Tg_Int(parts, 3), chatId);
		case "sv":
		{
			string scope = parts[2];
			int index = Tg_Int(parts, 3);
			string result = Tg_ApplyOp(s, scope, index, parts[4], chatId);
			object target = Tg_Target(s, scope);
			List<TgSetting> all = (target == null) ? null : Tg_Settings(target.GetType(), scope != "s");
			TelegramView view;
			// Toggles tapped in a section redraw that section; everything else stays in the editor.
			if (parts[4] == "t" && all != null && index < all.Count)
			{
				view = Tg_SectionView(s, scope, all[index].Section, Tg_PageOf(all, index), chatId);
			}
			else
			{
				view = Tg_EditorView(s, scope, index, chatId);
			}
			view.Toast = result;
			return view;
		}
		case "su":
		{
			if (!tgLastChange.TryGetValue(chatId, out TgUndo u) || u.Key != Telegram_Key(s.label))
			{
				TelegramView home = Tg_SettingsHome(s, chatId);
				home.Toast = "Nothing to undo";
				return home;
			}
			object target = Tg_Target(s, u.Scope);
			List<TgSetting> all = (target == null) ? null : Tg_Settings(target.GetType(), u.Scope != "s");
			if (all == null || u.Index >= all.Count)
			{
				return Tg_SettingsHome(s, chatId);
			}
			string result = Tg_SetValue(s, u.Scope, u.Index, all[u.Index], target, u.OldValue, chatId);
			tgLastChange.Remove(chatId);
			TelegramView view = Tg_EditorView(s, u.Scope, u.Index, chatId);
			view.Toast = "↩️ " + result.TrimStart('✅', ' ');
			return view;
		}
		case "xe?":
			if (Telegram_Orders(s) > 0)
			{
				string key = Telegram_Key(s.label);
				JArray rows = new JArray(new JArray(Button("✅ Yes, stop", "xe!:" + key), Button("❌ Cancel", "st:" + key)));
				return new TelegramView("⏹ Stop <b>" + Esc(s.label) + "</b> to edit its settings?\n\n⚠️ It has " + Telegram_Orders(s) + " open order(s). They stay open; their hidden SL/TP are not managed while stopped.", Inline(rows), html: true);
			}
			goto case "xe!";
		case "xe!":
		{
			s.stop();
			TelegramView view = Tg_SettingsHome(s, chatId);
			view.Toast = "⏹ Stopped — settings unlocked";
			return view;
		}
		default:
			return null;
		}
	}

	private static int Tg_Int(string[] parts, int i)
	{
		return (parts.Length > i && int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int v)) ? v : 0;
	}

	// "⚙️ Settings" from the bottom menu: straight to the only strategy, or a picker.
	private TelegramView Tg_SettingsPicker(long chatId)
	{
		List<GInterface3> all = new List<GInterface3>();
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s != null)
			{
				all.Add(s);
			}
		}
		if (all.Count == 1)
		{
			return Tg_SettingsHome(all[0], chatId);
		}
		if (all.Count == 0)
		{
			return new TelegramView("No strategies configured.");
		}
		JArray rows = new JArray();
		foreach (GInterface3 s in all)
		{
			rows.Add(new JArray(Button(Telegram_Icon(s) + " " + s.label, "st:" + Telegram_Key(s.label))));
		}
		return new TelegramView("⚙️ <b>Settings</b>\n\nWhich strategy?", Inline(rows), html: true);
	}
}
