using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

// Limits for "lab" strategies: the variants the command line creates for automated
// improvement experiments (daas lab ...). Stored in lab_config.json next to DAAS.exe and
// enforced here, inside DAAS, so a script or agent driving the CLI cannot exceed them.
internal sealed class LabConfig
{
	// Lab strategies are recognised by this name prefix.
	public string Prefix = "lab_";

	// How many lab strategies may exist at once.
	public int MaxStrategies = 6;

	// Upper bound for every trade-size setting (Lots, Lots1, TradingLot, ...) of a lab strategy.
	public double MaxLots = 0.1;

	// Sessions a lab strategy may use. Empty = lab strategies cannot be started.
	public List<string> Sessions = new List<string>();

	public static string FilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lab_config.json");

	public static LabConfig Load()
	{
		LabConfig c = new LabConfig();
		try
		{
			if (!File.Exists(FilePath))
			{
				return c;
			}
			JObject j = JObject.Parse(File.ReadAllText(FilePath));
			if (!string.IsNullOrWhiteSpace((string)j["Prefix"]))
			{
				c.Prefix = ((string)j["Prefix"]).Trim();
			}
			if (j["MaxStrategies"] != null)
			{
				c.MaxStrategies = (int)j["MaxStrategies"];
			}
			if (j["MaxLots"] != null)
			{
				c.MaxLots = (double)j["MaxLots"];
			}
			if (j["Sessions"] is JArray arr)
			{
				foreach (JToken t in arr)
				{
					c.Sessions.Add((string)t);
				}
			}
		}
		catch
		{
			// A broken file keeps the safe defaults (lab strategies cannot start).
		}
		return c;
	}

	public bool IsLab(string label)
	{
		return label != null && label.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase);
	}

	public bool SessionAllowed(string session)
	{
		foreach (string s in Sessions)
		{
			if (string.Equals(s, session, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public JObject ToJson()
	{
		return new JObject(
			new JProperty("file", FilePath),
			new JProperty("prefix", Prefix),
			new JProperty("max_strategies", MaxStrategies),
			new JProperty("max_lots", MaxLots),
			new JProperty("sessions", new JArray(Sessions)));
	}
}

public sealed partial class MainForm
{
	// Trade-size settings capped by LabConfig.MaxLots (not minimums, steps or multipliers).
	private static readonly Regex LabLotSetting = new Regex("^(Lots?\\d*|TradingLot|InitialLot|maxRandomLot|MaxLotSizeTotal)$", RegexOptions.IgnoreCase);

	private int Cli_IndexOf(GInterface3 s)
	{
		for (int i = 0; i < list_1.Count; i++)
		{
			if (ReferenceEquals(list_1[i], s))
			{
				return i;
			}
		}
		return -1;
	}

	private int Lab_Count(LabConfig lab)
	{
		int n = 0;
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s != null && lab.IsLab(s.label))
			{
				n++;
			}
		}
		return n;
	}

	// The strategy object followed by the items of its instrument/pair list.
	private static List<object> Lab_Targets(object strategy)
	{
		List<object> targets = new List<object> { strategy };
		IList items = Tg_ItemList(GClass10.smethod_0(strategy), out string _);
		if (items != null)
		{
			foreach (object item in items)
			{
				targets.Add(item);
			}
		}
		return targets;
	}

	// Lowers every trade-size setting above max; returns what changed.
	private List<string> Lab_CapLots(object strategy, double max)
	{
		List<string> changed = new List<string>();
		List<object> targets = Lab_Targets(strategy);
		for (int t = 0; t < targets.Count; t++)
		{
			foreach (TgSetting st in Tg_Settings(targets[t].GetType(), t > 0))
			{
				if (!LabLotSetting.IsMatch(st.Member.Name) || !(st.Type == typeof(double) || st.Type == typeof(decimal) || st.Type == typeof(int)))
				{
					continue;
				}
				double v = Convert.ToDouble(Tg_Get(st, targets[t]) ?? 0, CultureInfo.InvariantCulture);
				if (v > max)
				{
					Tg_RawSet(st, targets[t], Convert.ChangeType(max, st.Type, CultureInfo.InvariantCulture));
					changed.Add(st.Member.Name + ((t > 0) ? " [" + Tg_ItemName(targets[t], t - 1) + "]" : string.Empty) + ": " + Tg_Format(v) + " -> " + Tg_Format(max));
				}
			}
		}
		return changed;
	}

	// Lot settings above the cap and sessions outside the allow-list; empty when the strategy may run.
	private List<string> Lab_Violations(GInterface3 s, LabConfig lab)
	{
		List<string> problems = new List<string>();
		List<object> targets = Lab_Targets(s);
		for (int t = 0; t < targets.Count; t++)
		{
			foreach (TgSetting st in Tg_Settings(targets[t].GetType(), t > 0))
			{
				object v = Tg_Get(st, targets[t]);
				if (Tg_IsSession(st))
				{
					string name = v as string;
					if (!string.IsNullOrEmpty(name) && !lab.SessionAllowed(name))
					{
						problems.Add("session '" + name + "' (" + st.Member.Name + ") is not in lab Sessions");
					}
				}
				else if (LabLotSetting.IsMatch(st.Member.Name) && v != null && !(v is string) && !(v is bool) && Convert.ToDouble(v, CultureInfo.InvariantCulture) > lab.MaxLots)
				{
					problems.Add(st.Member.Name + " " + Tg_Format(v) + " exceeds lab MaxLots " + Tg_Format(lab.MaxLots));
				}
			}
		}
		return problems;
	}

	// Guard for "set": lab strategies keep their prefix, lot cap and session allow-list, and
	// ordinary strategies cannot be renamed into the lab. Null when allowed.
	private string Lab_CheckSet(GInterface3 s, TgSetting st, object value, LabConfig lab)
	{
		bool isLab = lab.IsLab(s.label);
		if (st.Member.Name == "label")
		{
			bool toLab = lab.IsLab(value as string);
			if (isLab && !toLab)
			{
				return "lab strategies must keep the '" + lab.Prefix + "' prefix";
			}
			if (!isLab && toLab)
			{
				return "the '" + lab.Prefix + "' prefix is reserved for lab strategies (use 'daas clone')";
			}
			return null;
		}
		if (!isLab)
		{
			return null;
		}
		if (Tg_IsSession(st) && !lab.SessionAllowed(value as string))
		{
			return "lab strategies may only use sessions listed in lab_config.json: " + string.Join(", ", lab.Sessions);
		}
		if (LabLotSetting.IsMatch(st.Member.Name) && value != null && !(value is string) && Convert.ToDouble(value, CultureInfo.InvariantCulture) > lab.MaxLots)
		{
			return st.Member.Name + " is capped at " + Tg_Format(lab.MaxLots) + " for lab strategies (lab_config.json MaxLots)";
		}
		return null;
	}

	// New instruments' order comments, so the clone's orders are never mistaken for its source's.
	private static void Lab_FreshComments(object strategy)
	{
		foreach (object target in Lab_Targets(strategy))
		{
			System.Reflection.PropertyInfo p = target.GetType().GetProperty("Comment");
			if (p == null || p.PropertyType != typeof(string) || !p.CanWrite || !p.CanRead)
			{
				continue;
			}
			string old = p.GetValue(target) as string;
			if (string.IsNullOrEmpty(old))
			{
				continue;
			}
			// Keep the format ("c_1352992017" -> "c_<new number>").
			int cut = 0;
			while (cut < old.Length && !char.IsDigit(old[cut]) && old[cut] != '-')
			{
				cut++;
			}
			p.SetValue(target, old.Substring(0, cut) + Guid.NewGuid().GetHashCode().ToString(CultureInfo.InvariantCulture));
		}
	}

	private JObject Cli_Clone(GInterface3 src, JObject req, LabConfig lab)
	{
		string name = ((string)req["name"] ?? string.Empty).Trim();
		if (!lab.IsLab(name))
		{
			name = lab.Prefix + name;
		}
		if (name.Length <= lab.Prefix.Length || GClass30.smethod_1(name))
		{
			return LocalControl.Error("invalid name '" + name + "'");
		}
		if (Telegram_Find(name) != null)
		{
			return LocalControl.Error("a strategy named '" + name + "' already exists");
		}
		int count = Lab_Count(lab);
		if (count >= lab.MaxStrategies)
		{
			return LocalControl.Error("lab is full: " + count + " of " + lab.MaxStrategies + " lab strategies exist (delete one, or raise MaxStrategies in lab_config.json)");
		}
		int index = Cli_IndexOf(src);
		object clone = (index < 0) ? null : CloneStrategyObject(list_1[index]);
		if (clone == null)
		{
			return LocalControl.Error(src.type + " strategies cannot be cloned");
		}
		GInterface3 c = GClass10.smethod_0(clone);
		c.label = name;
		c.autorun = false;
		// The copy constructors copy every property, including the source's results.
		c.PnL = 0.0;
		c.errorCounter = 0;
		Lab_FreshComments(clone);
		List<string> capped = Lab_CapLots(clone, lab.MaxLots);
		list_1.Add(clone);
		method_42(clone);
		Tg_ScheduleSave();
		JObject o = Cli_Strategy(c, list_1.Count, detail: false);
		o["parent"] = src.label;
		o["capped"] = new JArray(capped);
		o["message"] = "Created '" + name + "' from '" + src.label + "' (stopped)" + ((capped.Count > 0) ? "; lots capped: " + string.Join(", ", capped) : string.Empty);
		return Cli_Ok(o);
	}

	private JObject Cli_Delete(GInterface3 s, LabConfig lab)
	{
		if (!lab.IsLab(s.label))
		{
			return LocalControl.Error("only lab strategies ('" + lab.Prefix + "...') can be deleted from the command line; delete '" + s.label + "' in the app");
		}
		if (s.status == DAAS.Strategies.StrategyStatus.Running)
		{
			return LocalControl.Error("'" + s.label + "' is running; stop it first");
		}
		int orders = Telegram_Orders(s);
		if (orders > 0)
		{
			return LocalControl.Error("'" + s.label + "' still has " + orders + " open order(s)");
		}
		int index = Cli_IndexOf(s);
		if (index < 0)
		{
			return LocalControl.Error("strategy not found");
		}
		// Keep its record: closed orders and log are otherwise only in memory.
		Cli_Flush(s.label);
		dataGridView_1.Rows.RemoveAt(index);
		list_1.RemoveAt(index);
		method_44();
		return Cli_Ok(new JObject(new JProperty("message", "Deleted '" + s.label + "'"), new JProperty("label", s.label)));
	}
}
