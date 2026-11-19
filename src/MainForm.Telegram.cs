using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Newtonsoft.Json.Linq;

// Telegram remote-control command surface for the main form. All methods here run on the UI
// thread (TelegramControl marshals every command through MainForm.Invoke), so they may freely
// read/iterate list_1 and call strategy start()/stop()/CloseAllPositions() without locking.
public sealed partial class MainForm
{
	private TelegramControl telegramControl_0;

	// Called from the constructor once list_1 has been populated by method_41().
	private void TelegramControlStart()
	{
		Telegram_Reload();
	}

	internal TelegramControl Telegram_Current => telegramControl_0;

	// (Re)applies telegram_config.json: the bot sends alerts whenever a token is set, and polls
	// for commands only when remote control is enabled and at least one user ID is allowed.
	internal void Telegram_Reload()
	{
		try
		{
			telegramControl_0?.Stop();
			telegramControl_0 = null;
			TelegramConfig cfg = TelegramConfig.Load();
			lock (telegramAlertLock)
			{
				telegramMutedSessionAlerts = new HashSet<string>(cfg.MutedSessionAlerts, StringComparer.OrdinalIgnoreCase);
			}
			if (string.IsNullOrWhiteSpace(cfg.BotToken))
			{
				return;
			}
			telegramControl_0 = new TelegramControl(this, cfg.BotToken, cfg.AllowedChatIds);
			if (cfg.Enabled && cfg.AllowedChatIds.Count > 0)
			{
				telegramControl_0.Start();
			}
		}
		catch
		{
			// Never let Telegram configuration problems break application startup.
		}
	}

	private readonly object telegramAlertLock = new object();

	private HashSet<string> telegramMutedSessionAlerts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private sealed class SessionAlertState
	{
		public bool Up;

		public bool Suppressed;

		public DateTime LastDownAlert = DateTime.MinValue;
	}

	// "<session>|price" / "<session>|trade" -> last known state of that connection.
	private readonly Dictionary<string, SessionAlertState> telegramSessionAlerts = new Dictionary<string, SessionAlertState>(StringComparer.OrdinalIgnoreCase);

	// Session names and whether each has a trading connection separate from its price feed
	// (a feed-only session, e.g. a FIX price feed, has nothing to alert about on the trading side).
	internal List<Tuple<string, bool>> Telegram_Sessions()
	{
		List<Tuple<string, bool>> list = new List<Tuple<string, bool>>();
		foreach (FXCommonObjects.FXSession s in list_0)
		{
			list.Add(Tuple.Create(s.SessionName, s.TradeSession != null && s.TradeSession != s.QuotesSession));
		}
		return list;
	}

	// Called from the connectors' status callbacks (any thread). False when this session's price /
	// trading alerts are switched off, or when the alert would be noise:
	//  - a reconnect loop reports DISCONNECTED/BROKEN on every failed attempt -> only the change
	//    from up to down (and back up) is sent;
	//  - a connection that drops again within 5 minutes of the last "down" alert (flapping) stays
	//    quiet, and so does its matching "back up";
	//  - "connected" at start-up is not news.
	internal bool Telegram_SessionAlertAllowed(string session, bool trade, FXCommonObjects.ConnectionStatus status)
	{
		string key = session + "|" + (trade ? "trade" : "price");
		bool up = status == FXCommonObjects.ConnectionStatus.CONNECTED;
		lock (telegramAlertLock)
		{
			if (telegramMutedSessionAlerts.Contains(key))
			{
				return false;
			}
			if (!telegramSessionAlerts.TryGetValue(key, out SessionAlertState st))
			{
				st = new SessionAlertState { Up = up };
				telegramSessionAlerts[key] = st;
				if (up)
				{
					return false;
				}
				st.LastDownAlert = DateTime.Now;
				return true;
			}
			if (st.Up == up)
			{
				return false;
			}
			st.Up = up;
			if (!up)
			{
				if (DateTime.Now - st.LastDownAlert < TimeSpan.FromMinutes(5.0))
				{
					st.Suppressed = true;
					return false;
				}
				st.LastDownAlert = DateTime.Now;
				st.Suppressed = false;
				return true;
			}
			if (st.Suppressed)
			{
				st.Suppressed = false;
				return false;
			}
			return true;
		}
	}

	// DAAS alerts (connection, fills, rejections, freeze, equity): to every allowed user ID, or the
	// legacy alerts chat id if none is configured.
	internal void Telegram_SendAlert(string text)
	{
		try
		{
			telegramControl_0?.Notify(text, Telegram_AlertFallback());
		}
		catch
		{
		}
	}

	// Same recipients as Telegram_SendAlert, for a full view (HTML text and buttons).
	internal void Telegram_SendView(TelegramView view)
	{
		try
		{
			telegramControl_0?.Notify(view, Telegram_AlertFallback());
		}
		catch
		{
		}
	}

	private long[] Telegram_AlertFallback()
	{
		return (gclass32_0 != null && gclass32_0.long_0 != 0L) ? new long[1] { gclass32_0.long_0 } : null;
	}

	private const string MenuDashboard = "📊 Dashboard";

	private const string MenuStopAll = "🛑 Stop all";

	private const string MenuHelp = "❓ Help";

	private const string MenuSettings = "⚙️ Settings";

	// Persistent keyboard at the bottom of the chat.
	internal static JObject Telegram_MenuKeyboard()
	{
		return new JObject(
			new JProperty("keyboard", new JArray(
				new JArray(new JObject(new JProperty("text", MenuDashboard)), new JObject(new JProperty("text", MenuAccount))),
				new JArray(new JObject(new JProperty("text", MenuSettings)), new JObject(new JProperty("text", MenuStopAll)), new JObject(new JProperty("text", MenuHelp))))),
			new JProperty("resize_keyboard", true),
			new JProperty("is_persistent", true));
	}

	// Entry point called (on the UI thread) by TelegramControl for each incoming text message.
	internal TelegramView Telegram_Handle(long chatId, string text)
	{
		string cmd = (text ?? string.Empty).Split(' ')[0].ToLowerInvariant();
		int at = cmd.IndexOf('@');
		if (at > 0)
		{
			cmd = cmd.Substring(0, at);
		}
		bool isMenu = text == MenuDashboard || text == MenuStopAll || text == MenuHelp || text == MenuSettings || text == MenuAccount;
		// A value typed while a setting's editor is open goes to that setting.
		if (!isMenu && !cmd.StartsWith("/") && tgPendingInput.TryGetValue(chatId, out string pending))
		{
			return Tg_ApplyTyped(chatId, pending, text);
		}
		tgPendingInput.Remove(chatId);
		if (text == MenuSettings || cmd == "/settings")
		{
			return Tg_SettingsPicker(chatId);
		}
		if (text == MenuAccount || cmd == "/account" || cmd == "/balance")
		{
			return Acct_TgRoute("ac", null);
		}
		if (cmd == "/positions")
		{
			return Acct_TgRoute("ps", null);
		}
		if (cmd == "/history")
		{
			// "/history", "/history 7", "/history 30"
			string[] words = text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			return Acct_TgRoute("hy", (words.Length > 1) ? words[1] : "1");
		}
		if (text == MenuDashboard || cmd == "/start" || cmd == "/status" || cmd == "/menu")
		{
			return Telegram_HomeView();
		}
		if (text == MenuStopAll || cmd == "/stopall")
		{
			return Telegram_StopAllConfirmView();
		}
		if (cmd == "/update")
		{
			return Update_View();
		}
		if (text == MenuHelp || cmd == "/help")
		{
			return new TelegramView(Telegram_Help(), Telegram_MenuKeyboard());
		}
		return new TelegramView(Telegram_Execute(text));
	}

	// Entry point called (on the UI thread) by TelegramControl for each button press.
	// Callback data is "<action>" or "<action>:<strategy key>[:args...]" (see Telegram_Key).
	internal TelegramView Telegram_Callback(long chatId, string data)
	{
		string[] parts = data.Split(':');
		string action = parts[0];
		string key = (parts.Length > 1) ? parts[1] : string.Empty;
		tgPendingInput.Remove(chatId);
		if (action == "h")
		{
			return Telegram_HomeView();
		}
		if (action == "sa?")
		{
			return Telegram_StopAllConfirmView();
		}
		if (action == "sa!")
		{
			TelegramView home = Telegram_HomeView();
			home.Toast = Telegram_StopAll();
			return home;
		}
		TelegramView update = Update_TgCallback(action);
		if (update != null)
		{
			return update;
		}
		TelegramView account = Acct_TgRoute(action, key);
		if (account != null)
		{
			return account;
		}
		GInterface3 s = Telegram_FindByKey(key);
		if (s == null)
		{
			TelegramView home = Telegram_HomeView();
			home.Toast = "Strategy not found, list refreshed";
			return home;
		}
		TelegramView settingsView = Tg_SettingsCallback(parts, s, chatId);
		if (settingsView != null)
		{
			return settingsView;
		}
		string toast = null;
		switch (action)
		{
		case "r":
			// A double tap or an old card must not restart a running strategy (that resets its in-flight orders).
			if (s.status != DAAS.Strategies.StrategyStatus.Stopped)
			{
				toast = "Already running";
				break;
			}
			s.start();
			toast = "▶️ Started";
			break;
		case "x?":
			if (Telegram_Orders(s) > 0)
			{
				return Telegram_ConfirmView(s, "⏹ Stop <b>" + Esc(s.label) + "</b>?\n\n⚠️ It has " + Telegram_Orders(s) + " open order(s).", "✅ Yes, stop", "x!");
			}
			s.stop();
			toast = "⏹ Stopped";
			break;
		case "x!":
			s.stop();
			toast = "⏹ Stopped";
			break;
		case "f?":
			return Telegram_ConfirmView(s, "🧹 Close <b>all positions</b> of <b>" + Esc(s.label) + "</b> now?\n\nOpen orders: " + Telegram_Orders(s), "✅ Yes, close all", "f!");
		case "f!":
			s.CloseAllPositions();
			toast = "🧹 Close-all sent";
			break;
		}
		TelegramView card = Telegram_CardView(s);
		card.Toast = toast;
		return card;
	}

	private TelegramView Telegram_HomeView()
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("<b>DAAS by @MelodyTrady</b>");
		sb.Append(Acct_DashboardLine());
		JArray rows = new JArray();
		int running = 0;
		int stopped = 0;
		double total = 0.0;
		StringBuilder lines = new StringBuilder();
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s == null)
			{
				continue;
			}
			if (s.status == DAAS.Strategies.StrategyStatus.Running)
			{
				running++;
			}
			else
			{
				stopped++;
			}
			double pnl = Telegram_PnL(s);
			total += pnl;
			int orders = Telegram_Orders(s);
			lines.AppendLine();
			lines.AppendLine(Telegram_Icon(s) + " <b>" + Esc(s.label) + "</b>");
			lines.AppendLine("     " + s.type + Telegram_Route(s, " · "));
			lines.AppendLine("     PnL " + Money(pnl) + " · " + orders + (orders == 1 ? " order" : " orders"));
			rows.Add(new JArray(Button(Telegram_Icon(s) + " " + s.label + "  " + Money(pnl), "c:" + Telegram_Key(s.label))));
		}
		if (running + stopped == 0)
		{
			sb.AppendLine("No strategies configured.");
		}
		else
		{
			sb.AppendLine("🟢 " + running + " running · ⚪ " + stopped + " stopped");
			sb.AppendLine("Total PnL: <b>" + Money(total) + "</b>");
			sb.Append(lines);
		}
		sb.AppendLine();
		sb.Append("<i>Updated " + DateTime.Now.ToString("HH:mm:ss") + "</i>");
		rows.Add(new JArray(Button("💼 Account", "ac"), Button("📈 Positions", "ps")));
		rows.Add(new JArray(Button("🔄 Refresh", "h"), Button("🛑 Stop all", "sa?")));
		return new TelegramView(sb.ToString(), Inline(rows), html: true);
	}

	private TelegramView Telegram_CardView(GInterface3 s)
	{
		string key = Telegram_Key(s.label);
		bool isRunning = s.status == DAAS.Strategies.StrategyStatus.Running;
		StringBuilder sb = new StringBuilder();
		sb.AppendLine(Telegram_Icon(s) + " <b>" + Esc(s.label) + "</b>");
		sb.AppendLine(s.type + Telegram_Route(s, " · "));
		sb.AppendLine();
		sb.AppendLine("Status: <b>" + s.status + "</b>");
		if (isRunning && !s.enabled)
		{
			sb.AppendLine("⚠️ Trading is disabled (e.g. after a disconnect)");
		}
		sb.AppendLine("Connection: " + Telegram_Connection(s));
		sb.AppendLine("PnL: <b>" + Money(Telegram_PnL(s)) + "</b>");
		sb.AppendLine("Open orders: " + Telegram_Orders(s));
		string equity = Safe(() => s.getEquityPerBroker());
		if (!string.IsNullOrWhiteSpace(equity))
		{
			sb.AppendLine("Equity: " + Esc(equity));
		}
		sb.AppendLine("Errors: " + s.errorCounter);
		if (s is DAAS.Strategies.OneLeg.OneLegStrategy oneLeg)
		{
			try
			{
				List<string> market = oneLeg.MarketStatusLines();
				sb.AppendLine();
				sb.AppendLine("🎯 <b>Entry filters</b>");
				foreach (string line in market)
				{
					sb.AppendLine(Esc(line));
				}
			}
			catch
			{
			}
		}
		sb.AppendLine();
		sb.Append("<i>Updated " + DateTime.Now.ToString("HH:mm:ss") + "</i>");
		JArray rows = new JArray(
			new JArray(isRunning ? Button("⏹ Stop", "x?:" + key) : Button("▶️ Start", "r:" + key), Button("🧹 Flatten", "f?:" + key)),
			new JArray(Button("⚙️ Settings", "st:" + key)),
			new JArray(Button("🔄 Refresh", "c:" + key), Button("⬅️ Back", "h")));
		return new TelegramView(sb.ToString(), Inline(rows), html: true);
	}

	private TelegramView Telegram_ConfirmView(GInterface3 s, string question, string yes, string yesAction)
	{
		string key = Telegram_Key(s.label);
		JArray rows = new JArray(new JArray(Button(yes, yesAction + ":" + key), Button("❌ Cancel", "c:" + key)));
		return new TelegramView(question, Inline(rows), html: true);
	}

	private TelegramView Telegram_StopAllConfirmView()
	{
		int running = 0;
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s != null && s.status == DAAS.Strategies.StrategyStatus.Running)
			{
				running++;
			}
		}
		if (running == 0)
		{
			TelegramView home = Telegram_HomeView();
			home.Toast = "Nothing is running";
			return home;
		}
		JArray rows = new JArray(new JArray(Button("✅ Yes, stop all", "sa!"), Button("❌ Cancel", "h")));
		return new TelegramView("🛑 Stop <b>all " + running + "</b> running strategy(ies)?", Inline(rows), html: true);
	}

	// 🟢 running and trading, 🟠 running but disconnected or trading disabled, ⚪ stopped.
	private static string Telegram_Icon(GInterface3 s)
	{
		if (s.status != DAAS.Strategies.StrategyStatus.Running)
		{
			return "⚪";
		}
		bool connected;
		try
		{
			connected = s.AllConnected();
		}
		catch
		{
			connected = false;
		}
		return (connected && s.enabled) ? "🟢" : "🟠";
	}

	private static string Telegram_Connection(GInterface3 s)
	{
		try
		{
			return s.AllConnected() ? "connected" : "⚠️ DISCONNECTED";
		}
		catch
		{
			return "unknown";
		}
	}

	// e.g. " · FEED vs Pepper" (the strategy's sessions), or "" if unavailable.
	private static string Telegram_Route(GInterface3 s, string prefix)
	{
		string route = Safe(() => s.connectionsInfo());
		return string.IsNullOrWhiteSpace(route) ? string.Empty : prefix + Esc(route);
	}

	private static double Telegram_PnL(GInterface3 s)
	{
		try
		{
			return s.getCurrentPnL();
		}
		catch
		{
			return 0.0;
		}
	}

	private static int Telegram_Orders(GInterface3 s)
	{
		try
		{
			return s.ordersCount();
		}
		catch
		{
			return 0;
		}
	}

	// Short stable id for a strategy label, so callback data stays under Telegram's 64-byte limit.
	private static string Telegram_Key(string label)
	{
		uint h = 2166136261u;
		foreach (char c in label ?? string.Empty)
		{
			h = (h ^ c) * 16777619u;
		}
		return h.ToString("x8");
	}

	private GInterface3 Telegram_FindByKey(string key)
	{
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s != null && Telegram_Key(s.label) == key)
			{
				return s;
			}
		}
		return null;
	}

	private static JObject Button(string text, string data)
	{
		return new JObject(new JProperty("text", text), new JProperty("callback_data", data));
	}

	private static JObject Inline(JArray rows)
	{
		return new JObject(new JProperty("inline_keyboard", rows));
	}

	private static string Money(double v)
	{
		return v.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
	}

	private static string Esc(string s)
	{
		return (s ?? string.Empty).Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
	}

	private static string Safe(Func<string> f)
	{
		try
		{
			return f();
		}
		catch
		{
			return null;
		}
	}

	// Plain-text commands (/run, /stop, /flatten, /set, /ping); returns the reply text.
	internal string Telegram_Execute(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return "Empty command. " + Telegram_Help();
		}
		string[] parts = text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		string cmd = parts[0].ToLowerInvariant();
		int at = cmd.IndexOf('@');
		if (at > 0)
		{
			cmd = cmd.Substring(0, at);
		}
		switch (cmd)
		{
		case "/ping":
			return "pong — DAAS by @MelodyTrady is running (" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ").";
		case "/status":
			return Telegram_Status();
		case "/help":
			return Telegram_Help();
		case "/run":
		case "/startstrategy":
			return (parts.Length < 2) ? "Usage: /run <label>" : Telegram_SetRunning(JoinFrom(parts, 1), start: true);
		case "/stop":
			return (parts.Length < 2) ? "Usage: /stop <label>" : Telegram_SetRunning(JoinFrom(parts, 1), start: false);
		case "/stopall":
			return Telegram_StopAll();
		case "/flatten":
			return (parts.Length < 2) ? "Usage: /flatten <label>" : Telegram_Flatten(JoinFrom(parts, 1));
		case "/set":
			return (parts.Length < 4) ? "Usage: /set <label> <property> <value>" : Telegram_Set(parts[1], parts[2], JoinFrom(parts, 3));
		default:
			return "Unknown command '" + cmd + "'.\n" + Telegram_Help();
		}
	}

	private static string Telegram_Help()
	{
		return "DAAS by @MelodyTrady\n" +
			"Tap 📊 Dashboard to see and control your strategies with buttons.\n" +
			"Tap 💼 Account for balance, equity, open positions and closed-trade history.\n" +
			"Tap ⚙️ Settings to change any strategy or instrument setting.\n\n" +
			"Text commands:\n" +
			"/ping — is the app alive\n" +
			"/status — dashboard\n" +
			"/account — balance, equity, margin, profit today / 7 days\n" +
			"/positions — open positions with live P/L\n" +
			"/history [days] — closed trades (today, or the last N days)\n" +
			"/run <label> — start a strategy\n" +
			"/stop <label> — stop a strategy\n" +
			"/stopall — stop all strategies\n" +
			"/settings — edit strategy settings\n" +
			"/flatten <label> — close all positions of a strategy\n" +
			"/set <label> <property> <value> — change a setting (live)\n" +
			"/update — check for / install a DAAS update";
	}

	private string Telegram_Status()
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("DAAS by @MelodyTrady status (" + DateTime.Now.ToString("HH:mm:ss") + "):");
		if (list_1.Count == 0)
		{
			sb.AppendLine("(no strategies configured)");
			return sb.ToString();
		}
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s == null)
			{
				continue;
			}
			string conn;
			try
			{
				conn = (s.AllConnected() ? "connected" : "DISCONNECTED");
			}
			catch
			{
				conn = "conn?";
			}
			string pnl;
			try
			{
				pnl = s.getCurrentPnL().ToString("0.00", CultureInfo.InvariantCulture);
			}
			catch
			{
				pnl = "?";
			}
			int orders;
			try
			{
				orders = s.ordersCount();
			}
			catch
			{
				orders = -1;
			}
			sb.AppendLine(string.Format("{0}. {1} [{2}] {3}{4} | {5} | PnL {6} | orders {7} | err {8}",
				i + 1, s.label, s.type, s.status, (s.enabled ? "" : " (disabled)"), conn, pnl, orders, s.errorCounter));
		}
		return sb.ToString();
	}

	private string Telegram_SetRunning(string label, bool start)
	{
		GInterface3 s = Telegram_Find(label);
		if (s == null)
		{
			return "No strategy named '" + label + "'.";
		}
		if (start)
		{
			if (s.status != DAAS.Strategies.StrategyStatus.Stopped)
			{
				return "'" + s.label + "' is already running.";
			}
			s.start();
			return "Started '" + s.label + "'. Status: " + s.status;
		}
		s.stop();
		return "Stopped '" + s.label + "'. Status: " + s.status;
	}

	private string Telegram_StopAll()
	{
		int n = 0;
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s != null && s.status == DAAS.Strategies.StrategyStatus.Running)
			{
				try
				{
					s.stop();
					n++;
				}
				catch
				{
				}
			}
		}
		return "Stopped " + n + " running strategy(ies).";
	}

	private string Telegram_Flatten(string label)
	{
		GInterface3 s = Telegram_Find(label);
		if (s == null)
		{
			return "No strategy named '" + label + "'.";
		}
		s.CloseAllPositions();
		return "Requested close-all-positions for '" + s.label + "'.";
	}

	private string Telegram_Set(string label, string prop, string value)
	{
		GInterface3 s = Telegram_Find(label);
		if (s == null)
		{
			return "No strategy named '" + label + "'.";
		}
		object target = s;
		PropertyInfo pi = target.GetType().GetProperty(prop,
			BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
		if (pi == null || !pi.CanWrite)
		{
			return "Strategy '" + s.label + "' has no writable property '" + prop + "'.";
		}
		try
		{
			Type pt = Nullable.GetUnderlyingType(pi.PropertyType) ?? pi.PropertyType;
			object converted = (pt.IsEnum
				? Enum.Parse(pt, value, ignoreCase: true)
				: Convert.ChangeType(value, pt, CultureInfo.InvariantCulture));
			pi.SetValue(target, converted);
		}
		catch (Exception ex)
		{
			return "Could not set " + prop + " = '" + value + "': " + ex.Message;
		}
		return "Set '" + s.label + "'." + pi.Name + " = " + value + " (live; may not persist across restart).";
	}

	private GInterface3 Telegram_Find(string label)
	{
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s != null && string.Equals(s.label, label, StringComparison.OrdinalIgnoreCase))
			{
				return s;
			}
		}
		return null;
	}

	private static string JoinFrom(string[] parts, int index)
	{
		return string.Join(" ", parts, index, parts.Length - index);
	}
}
