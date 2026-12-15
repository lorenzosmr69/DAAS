using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using FXCommonObjects;
using Newtonsoft.Json.Linq;

// Command surface for the local `daas` command-line client (transport: LocalControl). Runs on the
// UI thread and reuses the Telegram helpers (status, PnL, start/stop) and the Telegram settings
// editor (discovery, parsing, side effects, debounced registry save), so the CLI, the bot and
// the app's own dialogs all change strategies the same way.
public sealed partial class MainForm
{
	private LocalControl localControl_0;

	// Undo slot of the shared settings editor used for CLI edits (Telegram uses real chat ids).
	private const long CliChatId = -1L;

	// lab_config.json as read at the start of the current request.
	private LabConfig cliLab = new LabConfig();

	// Set by the "exit" command: close without the confirmation box (see H_FormClosing).
	internal bool cliExitRequested;

	// Writes strategies' in-memory closed orders and log to Deals\<label>\closed_orders.csv and
	// Logs\<label>\current_logs.txt, as DAAS's own save does (only OneLeg keeps them this way).
	private JObject Cli_Flush(string name)
	{
		JArray flushed = new JArray();
		for (int i = 0; i < list_1.Count; i++)
		{
			if (list_1[i] is DAAS.Strategies.OneLeg.OneLegStrategy one && (string.IsNullOrEmpty(name) || string.Equals(one.label, name, StringComparison.OrdinalIgnoreCase)))
			{
				try
				{
					one.SaveClosedOrders(auto: true);
					GClass30.smethod_12(one.label, one.ActivityLog, Class439.smethod_0(-435360175), bool_0: false);
					flushed.Add(one.label);
				}
				catch
				{
				}
			}
		}
		return Cli_Ok(new JObject(new JProperty("flushed", flushed)));
	}

	// Called from the constructor right after TelegramControlStart().
	private void CliServerStart()
	{
		try
		{
			localControl_0 = new LocalControl(this);
			localControl_0.Start();
		}
		catch
		{
			// The CLI is optional: never let it break application startup.
		}
	}

	internal JObject Cli_Handle(JObject req)
	{
		string cmd = ((string)req["cmd"] ?? string.Empty).ToLowerInvariant();
		cliLab = LabConfig.Load();
		switch (cmd)
		{
		case "ping":
			return Cli_Ok(Cli_Ping());
		case "status":
			return Cli_Ok(Cli_Status());
		case "sessions":
			return Cli_Ok(Cli_Sessions());
		case "stopall":
			return Cli_StopAll();
		case "lab":
			return Cli_Ok(cliLab.ToJson());
		case "flush":
			return Cli_Flush((string)req["strategy"]);
		case "types":
			return Cli_Types();
		case "create":
			return Cli_Create(req);
		case "session-add":
			return Cli_SessionAdd(req);
		case "session-remove":
			return Cli_SessionRemove(req);
		case "session-symbol-add":
			return Cli_SessionSymbolAdd(req);
		case "session-symbol-remove":
			return Cli_SessionSymbolRemove(req);
		case "symbols":
			return Cli_Symbols((string)req["session"], (string)req["filter"], (int?)req["limit"] ?? 0);
		case "scan-discover":
			return Cli_ScanDiscover(req);
		case "scan-start":
			return Cli_ScanStart(req);
		case "scan-stop":
			return Cli_ScanStop();
		case "scan-status":
			return Cli_ScanStatus();
		case "exit":
			// Normal shutdown (saves settings, stops strategies, writes closed orders) without the
			// "are you sure" box; after this reply has been sent.
			cliExitRequested = true;
			BeginInvoke(new Action(Close));
			return Cli_Ok(new JObject(new JProperty("message", "DAAS is closing")));
		case "connect":
		case "disconnect":
			return Cli_Connect((string)req["session"], cmd == "connect");
		case "log":
			if (req["session"] != null)
			{
				return Cli_SessionLog((string)req["session"], (int?)req["lines"] ?? 200);
			}
			break;
		case "show":
		case "start":
		case "stop":
		case "flatten":
		case "settings":
		case "set":
		case "clone":
		case "delete":
		case "add-item":
		case "remove-item":
			break;
		default:
			return LocalControl.Error("unknown command '" + cmd + "'");
		}
		GInterface3 s = Cli_Find((string)req["strategy"], out string error);
		if (s == null)
		{
			return LocalControl.Error(error);
		}
		bool running = s.status == DAAS.Strategies.StrategyStatus.Running;
		switch (cmd)
		{
		case "show":
			return Cli_Ok(Cli_Strategy(s, 0, detail: true));
		case "log":
		{
			JObject o = new JObject();
			o["strategy"] = s.label;
			o["lines"] = new JArray(Cli_Head(Cli_Member(s, "ActivityLog") as List<string>, (int?)req["lines"] ?? 200));
			return Cli_Ok(o);
		}
		case "clone":
			return Cli_Clone(s, req, cliLab);
		case "add-item":
			return Cli_AddItem(s, req);
		case "remove-item":
			return Cli_RemoveItem(s, req);
		case "delete":
			return Cli_Delete(s, cliLab);
		case "start":
			if (running)
			{
				return Cli_Ok(Cli_Result(s, "'" + s.label + "' is already running"));
			}
			if (cliLab.IsLab(s.label))
			{
				List<string> problems = Lab_Violations(s, cliLab);
				if (cliLab.Sessions.Count == 0)
				{
					problems.Insert(0, "no lab Sessions configured in " + LabConfig.FilePath);
				}
				if (problems.Count > 0)
				{
					return LocalControl.Error("lab limits: " + string.Join("; ", problems));
				}
			}
			s.start();
			return Cli_Ok(Cli_Result(s, "Started '" + s.label + "'"));
		case "stop":
			if (!running)
			{
				return Cli_Ok(Cli_Result(s, "'" + s.label + "' is already stopped"));
			}
			s.stop();
			return Cli_Ok(Cli_Result(s, "Stopped '" + s.label + "'"));
		case "flatten":
		{
			int orders = Telegram_Orders(s);
			s.CloseAllPositions();
			return Cli_Ok(Cli_Result(s, "Close-all sent for '" + s.label + "' (" + orders + " open order(s))"));
		}
		case "settings":
			return Cli_Settings(s, req);
		default:
			return Cli_Set(s, req);
		}
	}

	private static JObject Cli_Ok(JToken data)
	{
		return new JObject(new JProperty("ok", true), new JProperty("data", data));
	}

	private JObject Cli_Result(GInterface3 s, string message)
	{
		JObject o = Cli_Strategy(s, 0, detail: false);
		o["message"] = message;
		return o;
	}

	private JObject Cli_Ping()
	{
		Process p = Process.GetCurrentProcess();
		return new JObject(
			new JProperty("app", "DAAS by @MelodyTrady"),
			new JProperty("title", Text),
			new JProperty("version", AppVersion),
			new JProperty("pid", p.Id),
			new JProperty("started", p.StartTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
			new JProperty("base_dir", AppDomain.CurrentDomain.BaseDirectory),
			new JProperty("strategies", list_1.Count),
			new JProperty("sessions", list_0.Count),
			new JProperty("telegram", telegramControl_0 == null ? "off" : (telegramControl_0.IsPolling ? "remote control" : "alerts only")),
			new JProperty("lab", cliLab.ToJson()),
			new JProperty("time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)));
	}

	private JObject Cli_Status()
	{
		JArray strategies = new JArray();
		int running = 0;
		double total = 0.0;
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s == null)
			{
				continue;
			}
			JObject o = Cli_Strategy(s, i + 1, detail: false);
			if ((bool)o["running"])
			{
				running++;
			}
			total += (double)o["pnl"];
			strategies.Add(o);
		}
		return new JObject(
			new JProperty("time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
			new JProperty("running", running),
			new JProperty("stopped", strategies.Count - running),
			new JProperty("total_pnl", Math.Round(total, 2)),
			new JProperty("strategies", strategies),
			new JProperty("sessions", Cli_Sessions()));
	}

	// health: "ok" running+connected+trading, "warning" running but disconnected or trading
	// disabled (the phantom-running case), "stopped".
	private JObject Cli_Strategy(GInterface3 s, int index, bool detail)
	{
		bool running = s.status == DAAS.Strategies.StrategyStatus.Running;
		bool? connected;
		try
		{
			connected = s.AllConnected();
		}
		catch
		{
			connected = null;
		}
		JObject o = new JObject();
		if (index > 0)
		{
			o["index"] = index;
		}
		o["label"] = s.label;
		o["lab"] = cliLab.IsLab(s.label);
		o["type"] = s.type.ToString();
		o["status"] = s.status.ToString();
		o["running"] = running;
		o["health"] = !running ? "stopped" : ((connected == true && s.enabled) ? "ok" : "warning");
		o["trading_enabled"] = s.enabled;
		o["autorun"] = s.autorun;
		o["connected"] = connected.HasValue ? new JValue(connected.Value) : JValue.CreateNull();
		o["route"] = Safe(() => s.connectionsInfo()) ?? string.Empty;
		o["pnl"] = Math.Round(Telegram_PnL(s), 2);
		o["orders"] = Telegram_Orders(s);
		o["errors"] = s.errorCounter;
		if (detail)
		{
			o["equity"] = Cli_Plain(Safe(() => s.getEquityPerBroker()) ?? string.Empty);
			o["equity_pct"] = Cli_Plain(Safe(() => s.getEquityPercentPerBroker()) ?? string.Empty);
			JArray items = new JArray();
			IList list = Tg_ItemList(s, out string _);
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					items.Add(Tg_ItemName(list[i], i));
				}
			}
			o["items"] = items;
			if (s is DAAS.Strategies.OneLeg.OneLegStrategy oneLeg)
			{
				// Entry filters right now: trading hours, news, trend, DiffToOpen from the candles.
				try
				{
					o["market"] = new JArray(oneLeg.MarketStatusLines());
				}
				catch
				{
				}
			}
		}
		return o;
	}

	private JArray Cli_Sessions()
	{
		JArray arr = new JArray();
		foreach (FXSession f in list_0)
		{
			bool separate = f.TradeSession != null && f.TradeSession != f.QuotesSession;
			JObject o = new JObject();
			o["name"] = f.SessionName;
			o["quote_type"] = FXSession.getTypeApp(f.quoteConnectionType);
			o["quote"] = Cli_ConnStatus(f.quoteSession);
			o["trade_type"] = separate ? FXSession.getTypeApp(f.tradeConnectionType) : null;
			o["trade"] = separate ? Cli_ConnStatus(f.tradeSession) : null;
			GInterface0 account = f.tradeSession ?? f.quoteSession;
			// DXtrade does not report balance / equity yet and a Binance FIX session is a price feed (GetBalance is a
			// constant 0): null, not a misleading 0.
			bool noAccount = account is DXtradeConnector || account is BinanceFixConnector || account is XtbConnector;
			o["balance"] = noAccount ? JValue.CreateNull() : Cli_Number(() => account.GetBalance());
			o["equity"] = noAccount ? JValue.CreateNull() : Cli_Number(() => account.GetEquity());
			o["currency"] = f.AccountCurrency;
			// LastTickTime starts one day in the future until the first quote arrives.
			o["last_tick"] = (f.LastTickTime > DateTime.Now.AddHours(1.0)) ? null : f.LastTickTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
			arr.Add(o);
		}
		return arr;
	}

	private static string Cli_ConnStatus(GInterface0 c)
	{
		if (c == null)
		{
			return "none";
		}
		try
		{
			return c.Status.ToString();
		}
		catch
		{
			return "unknown";
		}
	}

	private static JToken Cli_Number(Func<double> f)
	{
		try
		{
			double v = f();
			return (double.IsNaN(v) || double.IsInfinity(v)) ? JValue.CreateNull() : new JValue(Math.Round(v, 2));
		}
		catch
		{
			return JValue.CreateNull();
		}
	}

	// Strategies and connectors keep their log in memory (newest first) and write it to
	// Logs\...\current_logs.txt only every ~1000 lines or on stop, so the files lag behind.
	private static List<string> Cli_Head(List<string> log, int lines)
	{
		List<string> copy = new List<string>();
		if (log == null)
		{
			return copy;
		}
		// Other threads insert at the front while we copy: retry on a torn read.
		for (int attempt = 0; attempt < 3; attempt++)
		{
			try
			{
				copy = log.GetRange(0, Math.Min(Math.Max(lines, 0), log.Count));
				break;
			}
			catch
			{
			}
		}
		return copy;
	}

	private static object Cli_Member(object target, string name)
	{
		System.Reflection.FieldInfo f = target.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
		if (f != null)
		{
			return f.GetValue(target);
		}
		System.Reflection.PropertyInfo p = target.GetType().GetProperty(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
		return (p != null && p.GetIndexParameters().Length == 0) ? p.GetValue(target) : null;
	}

	private FXSession Cli_FindSession(string name, out string error)
	{
		error = null;
		List<string> names = new List<string>();
		foreach (FXSession f in list_0)
		{
			if (string.Equals(f.SessionName, name, StringComparison.OrdinalIgnoreCase))
			{
				return f;
			}
			names.Add(f.SessionName);
		}
		error = "no session named '" + name + "' (have: " + string.Join(", ", names) + ")";
		return null;
	}

	private JObject Cli_SessionLog(string name, int lines)
	{
		FXSession f = Cli_FindSession(name, out string error);
		if (f == null)
		{
			return LocalControl.Error(error);
		}
		JObject o = new JObject();
		o["session"] = f.SessionName;
		o["quote"] = new JArray(Cli_Head(f.quoteSession?.ConnectionLog, lines));
		bool separate = f.TradeSession != null && f.TradeSession != f.QuotesSession;
		o["trade"] = separate ? new JArray(Cli_Head(f.tradeSession?.ConnectionLog, lines)) : new JArray();
		return Cli_Ok(o);
	}

	// Like the session list's Connect / Disconnect; connecting runs in the background.
	private JObject Cli_Connect(string name, bool connect)
	{
		FXSession f = Cli_FindSession(name ?? string.Empty, out string error);
		if (f == null)
		{
			return LocalControl.Error(error);
		}
		if (connect)
		{
			System.Threading.Tasks.Task.Run(delegate
			{
				try
				{
					f.Connect();
				}
				catch
				{
				}
			});
			return Cli_Ok(new JObject(new JProperty("message", "Connecting '" + f.SessionName + "' (check: daas sessions)")));
		}
		f.Disconnect();
		return Cli_Ok(new JObject(new JProperty("message", "Disconnecting '" + f.SessionName + "'")));
	}

	private JObject Cli_StopAll()
	{
		JArray stopped = new JArray();
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s != null && s.status == DAAS.Strategies.StrategyStatus.Running)
			{
				try
				{
					s.stop();
					stopped.Add(s.label);
				}
				catch
				{
				}
			}
		}
		return Cli_Ok(new JObject(
			new JProperty("message", "Stopped " + stopped.Count + " running strategy(ies)"),
			new JProperty("stopped", stopped)));
	}

	// By exact name, list number (1-based), Telegram key, or a unique part of the name.
	private GInterface3 Cli_Find(string name, out string error)
	{
		error = null;
		name = (name ?? string.Empty).Trim();
		if (name.Length == 0)
		{
			error = "strategy name required";
			return null;
		}
		List<GInterface3> all = new List<GInterface3>();
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s != null)
			{
				all.Add(s);
			}
		}
		foreach (GInterface3 s in all)
		{
			if (string.Equals(s.label, name, StringComparison.OrdinalIgnoreCase))
			{
				return s;
			}
		}
		if (int.TryParse(name, NumberStyles.None, CultureInfo.InvariantCulture, out int n) && n >= 1 && n <= list_1.Count)
		{
			GInterface3 s = GClass10.smethod_0(list_1[n - 1]);
			if (s != null)
			{
				return s;
			}
		}
		List<GInterface3> partial = new List<GInterface3>();
		foreach (GInterface3 s in all)
		{
			if (Telegram_Key(s.label) == name)
			{
				return s;
			}
			if ((s.label ?? string.Empty).IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				partial.Add(s);
			}
		}
		if (partial.Count == 1)
		{
			return partial[0];
		}
		List<string> names = new List<string>();
		foreach (GInterface3 s in (partial.Count > 1) ? partial : all)
		{
			names.Add(s.label);
		}
		error = (partial.Count > 1)
			? "'" + name + "' matches several strategies: " + string.Join(", ", names)
			: "no strategy named '" + name + "'" + ((names.Count > 0) ? " (have: " + string.Join(", ", names) + ")" : " (no strategies configured)");
		return null;
	}

	// Settings scope: the strategy itself ("s"), or one of its instruments/pairs ("i<n>") chosen
	// by request field "item" = 1-based number or name.
	private string Cli_Scope(GInterface3 s, JObject req, out string error)
	{
		error = null;
		string item = ((string)req["item"] ?? string.Empty).Trim();
		if (item.Length == 0)
		{
			return "s";
		}
		IList list = Tg_ItemList(s, out string _);
		if (list == null || list.Count == 0)
		{
			error = "'" + s.label + "' has no instruments/pairs";
			return null;
		}
		if (int.TryParse(item, NumberStyles.None, CultureInfo.InvariantCulture, out int n) && n >= 1 && n <= list.Count)
		{
			return "i" + (n - 1);
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (string.Equals(Tg_ItemName(list[i], i), item, StringComparison.OrdinalIgnoreCase))
			{
				return "i" + i;
			}
		}
		List<string> names = new List<string>();
		for (int i = 0; i < list.Count; i++)
		{
			names.Add((i + 1) + "=" + Tg_ItemName(list[i], i));
		}
		error = "no item '" + item + "' (have: " + string.Join(", ", names) + ")";
		return null;
	}

	private JObject Cli_Settings(GInterface3 s, JObject req)
	{
		string scope = Cli_Scope(s, req, out string error);
		object target = (scope == null) ? null : Tg_Target(s, scope);
		if (target == null)
		{
			return LocalControl.Error(error ?? "item not found");
		}
		List<TgSetting> all = Tg_Settings(target.GetType(), scope != "s");
		JArray arr = new JArray();
		for (int i = 0; i < all.Count; i++)
		{
			TgSetting st = all[i];
			object v = Tg_Get(st, target);
			JObject o = new JObject();
			o["index"] = i + 1;
			o["member"] = st.Member.Name;
			o["name"] = st.Name;
			o["section"] = Cli_Plain(Tg_SectionTitle(st.Section));
			o["type"] = Tg_TypeHint(st);
			o["value"] = Cli_Plain(Tg_Format(v));
			o["raw"] = Cli_Raw(v);
			o["locked"] = Tg_Locked(s, st);
			JArray choices = Cli_Choices(st);
			if (choices != null)
			{
				o["choices"] = choices;
			}
			arr.Add(o);
		}
		JObject data = new JObject();
		data["strategy"] = s.label;
		data["running"] = s.status == DAAS.Strategies.StrategyStatus.Running;
		data["scope"] = (scope == "s") ? "strategy" : Tg_ItemName(target, int.Parse(scope.Substring(1), CultureInfo.InvariantCulture));
		data["settings"] = arr;
		if (scope == "s")
		{
			JArray items = new JArray();
			IList list = Tg_ItemList(s, out string _);
			for (int i = 0; list != null && i < list.Count; i++)
			{
				items.Add(Tg_ItemName(list[i], i));
			}
			data["items"] = items;
		}
		return Cli_Ok(data);
	}

	private JObject Cli_Set(GInterface3 s, JObject req)
	{
		string scope = Cli_Scope(s, req, out string error);
		object target = (scope == null) ? null : Tg_Target(s, scope);
		if (target == null)
		{
			return LocalControl.Error(error ?? "item not found");
		}
		string key = ((string)req["setting"] ?? string.Empty).Trim();
		string text = ((string)req["value"] ?? string.Empty).Trim();
		List<TgSetting> all = Tg_Settings(target.GetType(), scope != "s");
		int index = -1;
		for (int i = 0; i < all.Count && index < 0; i++)
		{
			if (string.Equals(all[i].Member.Name, key, StringComparison.OrdinalIgnoreCase) || string.Equals(all[i].Name, key, StringComparison.OrdinalIgnoreCase))
			{
				index = i;
			}
		}
		if (index < 0 && int.TryParse(key.TrimStart('#'), NumberStyles.None, CultureInfo.InvariantCulture, out int n) && n >= 1 && n <= all.Count)
		{
			index = n - 1;
		}
		if (index < 0)
		{
			return LocalControl.Error("'" + s.label + "' has no setting '" + key + "' (see: daas settings \"" + s.label + "\")");
		}
		TgSetting st = all[index];
		if (!Tg_TryParse(st, text, out object value, out string parseError))
		{
			return LocalControl.Error(st.Member.Name + ": " + parseError + " Expected " + Tg_TypeHint(st) + ".");
		}
		string refused = Lab_CheckSet(s, st, value, cliLab);
		if (refused != null)
		{
			return LocalControl.Error(st.Member.Name + ": " + refused);
		}
		object old = Tg_Get(st, target);
		string result = Tg_SetValue(s, scope, index, st, target, value, CliChatId);
		bool ok = result.StartsWith("✅", StringComparison.Ordinal) || result == "No change";
		if (!ok)
		{
			return LocalControl.Error(st.Member.Name + ": " + Cli_Plain(result));
		}
		string member = st.Member.Name;
		if (scope == "s" && (member.IndexOf("Session", StringComparison.Ordinal) >= 0 || member.IndexOf("Mapping", StringComparison.OrdinalIgnoreCase) >= 0 || member.Equals("suffix", StringComparison.OrdinalIgnoreCase)))
		{
			Setup_Wire(s);
		}
		JObject data = new JObject();
		data["strategy"] = s.label;
		data["member"] = st.Member.Name;
		data["name"] = st.Name;
		data["old"] = Cli_Plain(Tg_Format(old));
		data["new"] = Cli_Plain(Tg_Format(Tg_Get(st, target)));
		data["changed"] = result != "No change";
		data["message"] = Cli_Plain(result) + ((result == "No change") ? string.Empty : " (saved to registry in a few seconds)");
		return Cli_Ok(data);
	}

	private JArray Cli_Choices(TgSetting st)
	{
		string[] names = null;
		if (st.Type.IsEnum)
		{
			names = Enum.GetNames(st.Type);
		}
		else if (Tg_IsSession(st))
		{
			names = new string[list_0.Count];
			for (int i = 0; i < list_0.Count; i++)
			{
				names[i] = list_0[i].SessionName;
			}
		}
		else if (st.Type == typeof(string))
		{
			names = TgStringChoices(st.Member.Name);
		}
		return (names == null) ? null : new JArray(names);
	}

	private static JToken Cli_Raw(object v)
	{
		if (v == null)
		{
			return JValue.CreateNull();
		}
		if (v is bool || v is int || v is long || v is double || v is decimal || v is string)
		{
			return new JValue(v);
		}
		if (v is TimeSpan ts)
		{
			return ts.ToString("c", CultureInfo.InvariantCulture);
		}
		return Convert.ToString(v, CultureInfo.InvariantCulture);
	}

	// Telegram texts carry emoji and typographic symbols; terminals get plain ASCII-ish text.
	private static string Cli_Plain(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text ?? string.Empty;
		}
		text = text.Replace("→", "->").Replace("—", "-").Replace("…", "...").Replace("−", "-").Replace("·", "|");
		StringBuilder sb = new StringBuilder(text.Length);
		foreach (char c in text)
		{
			if (char.IsSurrogate(c) || c == '️' || c == '‍' || (c >= '←' && c <= '⯿'))
			{
				continue;
			}
			sb.Append(c);
		}
		return sb.ToString().Trim();
	}
}
