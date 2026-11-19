using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using FXCommonObjects;
using mtapi.mt5;
using Newtonsoft.Json.Linq;

// Broker account views (balance, equity, open positions, closed-trade history) for Telegram and
// the CLI, read from DAAS's own connections: MT5 sessions through their MT5API object, other
// connectors through GInterface0's balance/equity.
//
// Threading: Acct_Snapshot runs on the UI thread (it walks list_0/list_1); everything that talks
// to the broker server (history download) runs afterwards on the caller's background thread, via
// TelegramView.Deferred (bot) or Cli_Deferred (CLI), so a slow server never freezes the app.
public sealed partial class MainForm
{
	internal sealed class AcctSource
	{
		public string Session;

		public string Platform;

		public GInterface0 Conn;

		public MT5API Api;

		// TradeLocker sessions: balance / positions from the connector's own 2-second poll.
		public TradeLockerConnector Tl;

		// DXtrade sessions: open positions from the connector; balance / equity are not decoded yet.
		public DXtradeConnector Dx;

		public string Currency;
	}

	internal sealed class AcctSnapshot
	{
		public List<AcctSource> Accounts = new List<AcctSource>();

		// Order comment -> label of the strategy that uses it (DAAS tags its orders this way, but
		// some brokers, e.g. Pepperstone, store no comment).
		public Dictionary<string, string> Owners = new Dictionary<string, string>(StringComparer.Ordinal);

		// Broker ticket -> strategy label: the strategies' open / in-memory orders, plus their
		// saved closed orders (Deals\<label>\closed_orders*.csv, first column = ticket).
		public Dictionary<long, string> Tickets = new Dictionary<long, string>();

		public List<string> Labels = new List<string>();

		public string DealsDir;

		private bool dealsLoaded;

		// File reads: called on the background side, never on the UI thread.
		public void LoadDeals()
		{
			if (dealsLoaded)
			{
				return;
			}
			dealsLoaded = true;
			foreach (string label in Labels)
			{
				try
				{
					string dir = System.IO.Path.Combine(DealsDir, label);
					if (!System.IO.Directory.Exists(dir))
					{
						continue;
					}
					foreach (string file in System.IO.Directory.GetFiles(dir, "closed_orders*.csv"))
					{
						foreach (string line in System.IO.File.ReadLines(file))
						{
							int cut = line.IndexOf(';');
							if (cut > 0 && long.TryParse(line.Substring(0, cut), NumberStyles.Integer, CultureInfo.InvariantCulture, out long ticket) && !Tickets.ContainsKey(ticket))
							{
								Tickets[ticket] = label;
							}
						}
					}
				}
				catch
				{
				}
			}
		}

		public string Owner(long ticket, string comment)
		{
			if (Tickets.TryGetValue(ticket, out string byTicket))
			{
				return byTicket;
			}
			if (string.IsNullOrEmpty(comment))
			{
				return null;
			}
			if (Owners.TryGetValue(comment, out string label))
			{
				return label;
			}
			// Brokers may truncate comments.
			foreach (KeyValuePair<string, string> kv in Owners)
			{
				if (kv.Key.StartsWith(comment, StringComparison.Ordinal) || comment.StartsWith(kv.Key, StringComparison.Ordinal))
				{
					return kv.Value;
				}
			}
			return null;
		}
	}

	// UI thread. Trading accounts: every MT5 session, plus other sessions that report a balance.
	internal AcctSnapshot Acct_Snapshot()
	{
		AcctSnapshot snap = new AcctSnapshot();
		foreach (FXSession f in list_0)
		{
			GInterface0 conn = f.tradeSession ?? f.quoteSession;
			if (conn == null)
			{
				continue;
			}
			MT5API api = (conn as GClass31)?.mt5API_0;
			TradeLockerConnector tl = conn as TradeLockerConnector;
			DXtradeConnector dx = conn as DXtradeConnector;
			double balance = 0.0;
			try
			{
				balance = conn.GetBalance();
			}
			catch
			{
			}
			if (api == null && tl == null && dx == null && !(balance > 0.0))
			{
				continue;
			}
			bool separate = f.TradeSession != null && f.TradeSession != f.QuotesSession;
			snap.Accounts.Add(new AcctSource
			{
				Session = f.SessionName,
				Platform = Safe(() => FXSession.getTypeApp(separate ? f.tradeConnectionType : f.quoteConnectionType)) ?? "?",
				Conn = conn,
				Api = api,
				Tl = tl,
				Dx = dx,
				Currency = string.IsNullOrEmpty(f.AccountCurrency) ? (tl != null ? tl.AccountCurrency : (dx != null ? dx.AccountCurrency : f.AccountCurrency)) : f.AccountCurrency
			});
		}
		snap.DealsDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Deals");
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s == null)
			{
				continue;
			}
			snap.Labels.Add(s.label);
			foreach (object target in Lab_Targets(list_1[i]))
			{
				Acct_CollectTickets(target, s.label, snap.Tickets);
				foreach (string member in new[] { "Comment", "Comment1", "Comment2" })
				{
					System.Reflection.PropertyInfo p = target.GetType().GetProperty(member);
					if (p != null && p.PropertyType == typeof(string) && p.CanRead && p.GetIndexParameters().Length == 0)
					{
						string c = Safe(() => (string)p.GetValue(target));
						if (!string.IsNullOrEmpty(c) && !snap.Owners.ContainsKey(c))
						{
							snap.Owners[c] = s.label;
						}
					}
				}
			}
		}
		return snap;
	}

	// Tickets of every FXOrder list a strategy / instrument holds (open, sent, closed history).
	private static void Acct_CollectTickets(object target, string label, Dictionary<long, string> tickets)
	{
		const System.Reflection.BindingFlags all = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
		foreach (System.Reflection.FieldInfo fi in target.GetType().GetFields(all))
		{
			if (!typeof(System.Collections.IEnumerable).IsAssignableFrom(fi.FieldType) || !fi.FieldType.IsGenericType || fi.FieldType.GetGenericArguments()[0] != typeof(FXOrder))
			{
				continue;
			}
			try
			{
				if (!(fi.GetValue(target) is System.Collections.IEnumerable orders))
				{
					continue;
				}
				foreach (object o in orders)
				{
					if (o is FXOrder order && long.TryParse(order.ExchangeOrderId, NumberStyles.Integer, CultureInfo.InvariantCulture, out long ticket) && !tickets.ContainsKey(ticket))
					{
						tickets[ticket] = label;
					}
				}
			}
			catch
			{
				// A list being modified by a strategy thread: skip it this time.
			}
		}
	}

	private static bool Acct_Connected(AcctSource a)
	{
		try
		{
			return a.Api != null ? a.Api.Connected : a.Conn.Status == ConnectionStatus.CONNECTED;
		}
		catch
		{
			return false;
		}
	}

	// Broker times are server time; shown in this PC's local time like the rest of DAAS.
	private static DateTime Acct_ToLocal(MT5API api, DateTime server)
	{
		return DateTime.SpecifyKind(server.AddMinutes(-api.ServerTimeZoneInMinutes), DateTimeKind.Utc).ToLocalTime();
	}

	private static DateTime Acct_ToServer(MT5API api, DateTime local)
	{
		return DateTime.SpecifyKind(local.ToUniversalTime().AddMinutes(api.ServerTimeZoneInMinutes), DateTimeKind.Unspecified);
	}

	private static string Acct_Side(OrderType t)
	{
		return t == OrderType.Buy ? "BUY" : t == OrderType.Sell ? "SELL" : t.ToString().ToUpperInvariant();
	}

	private static JToken Acct_Num(double v, int digits = 2)
	{
		return (double.IsNaN(v) || double.IsInfinity(v)) ? JValue.CreateNull() : new JValue(Math.Round(v, digits));
	}

	private static string Acct_Time(DateTime t)
	{
		return t.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
	}

	// ---------------------------------------------------------------- data (any thread)

	internal static JObject Acct_Account(AcctSnapshot snap, AcctSource a, bool withHistory)
	{
		JObject o = new JObject();
		o["session"] = a.Session;
		o["platform"] = a.Platform;
		bool connected = Acct_Connected(a);
		o["connected"] = connected;
		MT5API api = a.Api;
		if (a.Tl != null)
		{
			TradeLockerConnector tl = a.Tl;
			o["login"] = tl.AccNumText;
			o["company"] = tl.AccountName;
			o["server"] = tl.Server;
			o["currency"] = string.IsNullOrEmpty(tl.AccountCurrency) ? a.Currency : tl.AccountCurrency;
			if (!connected)
			{
				return o;
			}
			List<TradeLockerConnector.TlPositionView> open = tl.PositionsSnapshot();
			o["balance"] = Acct_Num(tl.GetBalance());
			o["equity"] = Acct_Num(tl.GetEquity());
			o["floating"] = Acct_Num(tl.FloatingPnl);
			o["margin"] = Acct_Num(tl.GetMargin());
			o["free_margin"] = Acct_Num(tl.GetEquity() - tl.GetMargin());
			o["margin_level"] = (tl.GetMargin() > 0.0) ? Acct_Num(tl.GetEquity() / tl.GetMargin() * 100.0) : JValue.CreateNull();
			o["positions"] = open.Count;
			o["pending"] = 0;
			return o;
		}
		if (a.Dx != null)
		{
			DXtradeConnector dx = a.Dx;
			o["login"] = dx.AccountName;
			o["server"] = dx.BaseUrl;
			o["currency"] = string.IsNullOrEmpty(dx.AccountCurrency) ? a.Currency : dx.AccountCurrency;
			if (!connected)
			{
				return o;
			}
			o["balance_note"] = "not available on DXtrade yet";
			o["floating"] = Acct_Num(dx.FloatingPnl);
			o["positions"] = dx.PositionsSnapshot().Count;
			o["pending"] = 0;
			return o;
		}
		if (api == null)
		{
			o["currency"] = a.Currency;
			o["balance"] = Cli_Number(() => a.Conn.GetBalance());
			o["equity"] = Cli_Number(() => a.Conn.GetEquity());
			o["margin"] = Cli_Number(() => a.Conn.GetMargin());
			o["leverage"] = Cli_Number(() => a.Conn.GetLeverage());
			return o;
		}
		AccountRec acc = api.Account;
		o["login"] = (long)api.User;
		o["company"] = Safe(() => api.AccountCompanyName);
		o["server"] = Safe(() => api.Server) ?? Safe(() => api.Host);
		o["currency"] = Safe(() => api.AccountCurrency) ?? a.Currency;
		o["leverage"] = (acc != null) ? acc.Leverage : 0;
		if (!connected || acc == null)
		{
			return o;
		}
		double credit = acc.Credit;
		o["balance"] = Acct_Num(acc.Balance);
		o["credit"] = Acct_Num(credit);
		o["equity"] = Acct_Num(api.AccountEquity);
		o["floating"] = Acct_Num(api.AccountProfit);
		o["margin"] = Acct_Num(api.AccountMargin);
		o["free_margin"] = Acct_Num(api.AccountFreeMargin);
		o["margin_level"] = (api.AccountMargin > 0.0) ? Acct_Num(api.MarginLevel) : JValue.CreateNull();
		o["positions"] = Acct_OpenOrders(api).Count(x => x.OrderType == OrderType.Buy || x.OrderType == OrderType.Sell);
		o["pending"] = Acct_OpenOrders(api).Count(x => x.OrderType != OrderType.Buy && x.OrderType != OrderType.Sell);
		if (withHistory)
		{
			DateTime today = DateTime.Today;
			JObject week = Acct_History(snap, a, today.AddDays(-6.0), DateTime.Now, listTrades: false);
			if (week["error"] == null)
			{
				JObject day = Acct_Summary((JArray)week["trades_all"], today);
				o["today"] = new JObject(new JProperty("net", day["net"]), new JProperty("trades", day["trades"]));
				o["last_7_days"] = new JObject(new JProperty("net", week["summary"]["net"]), new JProperty("trades", week["summary"]["trades"]));
			}
			else
			{
				o["history_error"] = week["error"];
			}
		}
		return o;
	}

	private static Order[] Acct_OpenOrders(MT5API api)
	{
		try
		{
			return api.GetOpenedOrders(OrderSort.OpenTime, ascending: true) ?? new Order[0];
		}
		catch
		{
			return new Order[0];
		}
	}

	internal static JArray Acct_Positions(AcctSnapshot snap, AcctSource a)
	{
		JArray arr = new JArray();
		if ((a.Tl != null || a.Dx != null) && Acct_Connected(a))
		{
			DateTime at = DateTime.Now;
			foreach (TradeLockerConnector.TlPositionView x in (a.Tl != null ? a.Tl.PositionsSnapshot() : a.Dx.PositionsSnapshot()))
			{
				long.TryParse(x.Id, NumberStyles.Integer, CultureInfo.InvariantCulture, out long ticket);
				JObject o = new JObject();
				o["session"] = a.Session;
				o["ticket"] = x.Id;
				o["symbol"] = x.Symbol;
				o["side"] = x.Side;
				o["kind"] = "position";
				o["lots"] = Acct_Num(x.Lots, 4);
				o["open_price"] = Acct_Num(x.OpenPrice, 5);
				o["price"] = (x.Price > 0.0) ? Acct_Num(x.Price, 5) : JValue.CreateNull();
				o["sl"] = JValue.CreateNull();
				o["tp"] = JValue.CreateNull();
				o["profit"] = Acct_Num(x.Profit);
				o["swap"] = 0.0;
				o["commission"] = 0.0;
				o["net"] = Acct_Num(x.Profit);
				o["open_time"] = (x.OpenTimeLocal > DateTime.MinValue) ? Acct_Time(x.OpenTimeLocal) : string.Empty;
				o["age_seconds"] = (x.OpenTimeLocal > DateTime.MinValue) ? (long)Math.Max(0.0, (at - x.OpenTimeLocal).TotalSeconds) : 0L;
				o["comment"] = x.StrategyId;
				o["strategy"] = snap.Owner(ticket, x.StrategyId ?? string.Empty);
				arr.Add(o);
			}
			return arr;
		}
		if (a.Api == null || !Acct_Connected(a))
		{
			return arr;
		}
		DateTime now = DateTime.Now;
		foreach (Order x in Acct_OpenOrders(a.Api))
		{
			bool market = x.OrderType == OrderType.Buy || x.OrderType == OrderType.Sell;
			JObject o = new JObject();
			o["session"] = a.Session;
			o["ticket"] = x.Ticket;
			o["symbol"] = x.Symbol;
			o["side"] = Acct_Side(x.OrderType);
			o["kind"] = market ? "position" : "pending";
			o["lots"] = Acct_Num(x.Lots, 4);
			o["open_price"] = Acct_Num(x.OpenPrice, Math.Max(x.Digits, 0));
			o["price"] = (market && x.ClosePrice > 0.0) ? Acct_Num(x.ClosePrice, Math.Max(x.Digits, 0)) : JValue.CreateNull();
			o["sl"] = (x.StopLoss > 0.0) ? Acct_Num(x.StopLoss, Math.Max(x.Digits, 0)) : JValue.CreateNull();
			o["tp"] = (x.TakeProfit > 0.0) ? Acct_Num(x.TakeProfit, Math.Max(x.Digits, 0)) : JValue.CreateNull();
			o["profit"] = Acct_Num(x.Profit);
			o["swap"] = Acct_Num(x.Swap);
			o["commission"] = Acct_Num(x.Commission + x.Fee);
			o["net"] = Acct_Num(x.Profit + x.Swap + x.Commission + x.Fee);
			DateTime opened = Acct_ToLocal(a.Api, x.OpenTime);
			o["open_time"] = Acct_Time(opened);
			o["age_seconds"] = (long)Math.Max(0.0, (now - opened).TotalSeconds);
			o["comment"] = x.Comment;
			o["strategy"] = snap.Owner(x.Ticket, x.Comment);
			arr.Add(o);
		}
		return arr;
	}

	// Closed trades whose close time (local) is in [from, to], newest first, with a summary.
	// "trades_all" keeps every trade for callers that summarise sub-periods; "trades" is omitted
	// unless listTrades.
	internal static JObject Acct_History(AcctSnapshot snap, AcctSource a, DateTime from, DateTime to, bool listTrades)
	{
		JObject o = new JObject();
		o["session"] = a.Session;
		o["from"] = Acct_Time(from);
		o["to"] = Acct_Time(to);
		if (a.Api == null)
		{
			o["error"] = a.Platform + " history is not available";
			return o;
		}
		if (!Acct_Connected(a))
		{
			o["error"] = a.Session + " is not connected";
			return o;
		}
		List<Order> orders;
		try
		{
			// One extra day each side: server and local days differ; filtered exactly below.
			OrderHistoryEventArgs h = a.Api.DownloadOrderHistory(Acct_ToServer(a.Api, from).AddDays(-1.0), Acct_ToServer(a.Api, to).AddDays(1.0), OrderSort.CloseTime, ascending: false);
			orders = h?.Orders ?? new List<Order>();
		}
		catch (Exception ex)
		{
			o["error"] = "history download failed: " + ex.Message;
			return o;
		}
		snap.LoadDeals();
		JArray trades = new JArray();
		JArray cash = new JArray();
		foreach (Order x in orders)
		{
			DateTime closed = Acct_ToLocal(a.Api, x.CloseTime);
			if (closed < from || closed > to)
			{
				continue;
			}
			double net = x.Profit + x.Swap + x.Commission + x.Fee;
			if (x.OrderType != OrderType.Buy && x.OrderType != OrderType.Sell)
			{
				cash.Add(new JObject(
					new JProperty("time", Acct_Time(closed)),
					new JProperty("type", x.DealType.ToString()),
					new JProperty("amount", Acct_Num(net)),
					new JProperty("comment", x.Comment)));
				continue;
			}
			DateTime opened = Acct_ToLocal(a.Api, x.OpenTime);
			JObject t = new JObject();
			t["ticket"] = x.Ticket;
			t["symbol"] = x.Symbol;
			t["side"] = Acct_Side(x.OrderType);
			t["lots"] = Acct_Num(x.Lots, 4);
			t["open_time"] = Acct_Time(opened);
			t["close_time"] = Acct_Time(closed);
			t["duration_seconds"] = (long)Math.Max(0.0, (closed - opened).TotalSeconds);
			t["open_price"] = Acct_Num(x.OpenPrice, Math.Max(x.Digits, 0));
			t["close_price"] = Acct_Num(x.ClosePrice, Math.Max(x.Digits, 0));
			t["profit"] = Acct_Num(x.Profit);
			t["swap"] = Acct_Num(x.Swap);
			t["commission"] = Acct_Num(x.Commission + x.Fee);
			t["net"] = Acct_Num(net);
			t["comment"] = x.Comment;
			t["strategy"] = snap.Owner(x.Ticket, x.Comment);
			trades.Add(t);
		}
		o["currency"] = Safe(() => a.Api.AccountCurrency) ?? a.Currency;
		o["summary"] = Acct_Summary(trades, from);
		o["deposits_withdrawals"] = cash;
		o["trades_all"] = trades;
		if (listTrades)
		{
			o["trades"] = trades;
		}
		return o;
	}

	// Win rate, net, profit factor... over the trades closed at or after `since`.
	private static JObject Acct_Summary(JArray trades, DateTime since)
	{
		int n = 0;
		int wins = 0;
		int losses = 0;
		double net = 0.0;
		double grossWin = 0.0;
		double grossLoss = 0.0;
		double costs = 0.0;
		double lots = 0.0;
		double best = double.NaN;
		double worst = double.NaN;
		Dictionary<string, double[]> byStrategy = new Dictionary<string, double[]>();
		foreach (JToken t in trades)
		{
			if (DateTime.ParseExact((string)t["close_time"], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) < since)
			{
				continue;
			}
			double v = (double)t["net"];
			n++;
			net += v;
			lots += (double)t["lots"];
			costs += (double)t["swap"] + (double)t["commission"];
			if (v > 0.0)
			{
				wins++;
				grossWin += v;
			}
			else if (v < 0.0)
			{
				losses++;
				grossLoss -= v;
			}
			best = double.IsNaN(best) ? v : Math.Max(best, v);
			worst = double.IsNaN(worst) ? v : Math.Min(worst, v);
			string key = (string)t["strategy"] ?? "(other)";
			if (!byStrategy.TryGetValue(key, out double[] agg))
			{
				agg = new double[2];
				byStrategy[key] = agg;
			}
			agg[0] += v;
			agg[1] += 1.0;
		}
		JObject s = new JObject();
		s["trades"] = n;
		s["wins"] = wins;
		s["losses"] = losses;
		s["win_rate"] = (n > 0) ? Acct_Num(100.0 * wins / n, 1) : JValue.CreateNull();
		s["net"] = Acct_Num(net);
		s["gross_profit"] = Acct_Num(grossWin);
		s["gross_loss"] = Acct_Num(-grossLoss);
		s["profit_factor"] = (grossLoss > 0.0) ? Acct_Num(grossWin / grossLoss) : JValue.CreateNull();
		s["costs"] = Acct_Num(costs);
		s["lots"] = Acct_Num(lots, 4);
		s["best"] = double.IsNaN(best) ? JValue.CreateNull() : Acct_Num(best);
		s["worst"] = double.IsNaN(worst) ? JValue.CreateNull() : Acct_Num(worst);
		s["by_strategy"] = new JArray(byStrategy.OrderByDescending(kv => kv.Value[1]).Select(kv =>
			new JObject(new JProperty("strategy", kv.Key), new JProperty("net", Acct_Num(kv.Value[0])), new JProperty("trades", (int)kv.Value[1]))));
		return s;
	}

	// ---------------------------------------------------------------- CLI

	// UI thread: snapshot now, broker calls later on the pipe's worker thread (see LocalControl).
	internal Func<JObject> Cli_Deferred(JObject req)
	{
		string cmd = ((string)req["cmd"] ?? string.Empty).ToLowerInvariant();
		if (cmd == "tg")
		{
			return Cli_TgPreview(req);
		}
		AcctSnapshot snap = Acct_Snapshot();
		string session = (string)req["session"];
		List<AcctSource> accounts = snap.Accounts.Where(a => string.IsNullOrEmpty(session) || string.Equals(a.Session, session, StringComparison.OrdinalIgnoreCase)).ToList();
		if (accounts.Count == 0)
		{
			return () => LocalControl.Error(string.IsNullOrEmpty(session) ? "no trading account sessions" : ("no trading account session '" + session + "'"));
		}
		switch (cmd)
		{
		case "account":
			return () => Cli_Ok(new JArray(accounts.Select(a => Acct_Account(snap, a, withHistory: true))));
		case "positions":
			return () => Cli_Ok(new JArray(accounts.SelectMany(a => Acct_Positions(snap, a))));
		case "history":
		{
			DateTime to = DateTime.Now;
			DateTime from = DateTime.Today;
			if (req["from"] != null)
			{
				from = DateTime.Parse((string)req["from"], CultureInfo.InvariantCulture);
			}
			else if (req["days"] != null)
			{
				from = DateTime.Today.AddDays(1 - (int)req["days"]);
			}
			if (req["to"] != null)
			{
				to = DateTime.Parse((string)req["to"], CultureInfo.InvariantCulture);
			}
			return () =>
			{
				JArray arr = new JArray();
				foreach (AcctSource a in accounts)
				{
					JObject h = Acct_History(snap, a, from, to, listTrades: true);
					h.Remove("trades_all");
					arr.Add(h);
				}
				return Cli_Ok(arr);
			};
		}
		default:
			return () => LocalControl.Error("unknown command '" + cmd + "'");
		}
	}

	// Screens `daas tg` may show: they only read. Everything else (start, stop, flatten, set, typed values,
	// update, undo, stop-to-edit) changes something and would bypass the CLI's own confirmations and the lab limits.
	private static readonly HashSet<string> TgPreviewButtons = new HashSet<string>(StringComparer.Ordinal) { "h", "c", "st", "il", "it", "sg", "se", "ac", "ps", "hy", "sa?", "f?", "up?", "upc" };

	private static readonly HashSet<string> TgPreviewCommands = new HashSet<string>(StringComparer.Ordinal) { "/start", "/status", "/menu", "/help", "/ping", "/settings", "/account", "/balance", "/positions", "/history", "/update", "/stopall" };

	private static bool Cli_TgPreviewAllowed(string text, string button)
	{
		if (!string.IsNullOrEmpty(button))
		{
			return TgPreviewButtons.Contains(button.Split(':')[0]);
		}
		text = (text ?? "/help").Trim();
		if (text == MenuDashboard || text == MenuHelp || text == MenuSettings || text == MenuAccount || text == MenuStopAll)
		{
			return true;
		}
		string cmd = text.Split(' ')[0].ToLowerInvariant();
		int at = cmd.IndexOf('@');
		if (at > 0)
		{
			cmd = cmd.Substring(0, at);
		}
		return TgPreviewCommands.Contains(cmd);
	}

	// `daas tg TEXT` / `daas tg --button DATA`: what the bot would answer, without sending it. Only screens
	// that read (TgPreviewButtons / TgPreviewCommands): a preview never starts, stops, closes or edits anything.
	private Func<JObject> Cli_TgPreview(JObject req)
	{
		string button = (string)req["button"];
		if (!Cli_TgPreviewAllowed((string)req["text"], button))
		{
			string what = string.IsNullOrEmpty(button) ? ("'" + (string)req["text"] + "'") : ("button '" + button + "'");
			return () => LocalControl.Error("daas tg only previews screens that read; " + what + " would change something. Use the daas command for it (start, stop, flatten, set, update) or Telegram itself.");
		}
		TelegramView v = string.IsNullOrEmpty(button) ? Telegram_Handle(CliChatId, (string)req["text"] ?? "/help") : Telegram_Callback(CliChatId, button);
		return () =>
		{
			TelegramView view = TelegramControl.Complete(v);
			JObject o = new JObject();
			o["text"] = view?.Text;
			o["toast"] = view?.Toast;
			JArray buttons = new JArray();
			if (view?.Markup?["inline_keyboard"] is JArray rows)
			{
				foreach (JToken row in rows)
				{
					buttons.Add(new JArray(row.Select(b => (string)b["text"] + " -> " + (string)b["callback_data"])));
				}
			}
			else if (view?.Markup?["keyboard"] is JArray keys)
			{
				foreach (JToken row in keys)
				{
					buttons.Add(new JArray(row.Select(b => (string)b["text"])));
				}
			}
			o["buttons"] = buttons;
			return Cli_Ok(o);
		};
	}

	// ---------------------------------------------------------------- Telegram

	private const string MenuAccount = "💼 Account";

	// /account, /positions, /history and their buttons: "ac", "ps", "hy:<days>".
	// Returns null when the command is not an account command.
	private TelegramView Acct_TgRoute(string action, string arg)
	{
		switch (action)
		{
		case "ac":
		{
			AcctSnapshot snap = Acct_Snapshot();
			return new TelegramView(null) { Deferred = () => Acct_TgAccountView(snap) };
		}
		case "ps":
		{
			AcctSnapshot snap = Acct_Snapshot();
			return new TelegramView(null) { Deferred = () => Acct_TgPositionsView(snap) };
		}
		case "hy":
		{
			int days = 1;
			int.TryParse(arg, NumberStyles.Integer, CultureInfo.InvariantCulture, out days);
			days = Math.Max(1, Math.Min(days, 90));
			AcctSnapshot snap = Acct_Snapshot();
			return new TelegramView(null) { Deferred = () => Acct_TgHistoryView(snap, days) };
		}
		default:
			return null;
		}
	}

	private static string Amt(JToken v)
	{
		return (v == null || v.Type == JTokenType.Null) ? "–" : ((double)v).ToString("#,##0.00", CultureInfo.InvariantCulture);
	}

	private static string SAmt(JToken v)
	{
		return (v == null || v.Type == JTokenType.Null) ? "–" : ((double)v).ToString("+#,##0.00;-#,##0.00;0.00", CultureInfo.InvariantCulture);
	}

	private static string Dot(JToken v)
	{
		if (v == null || v.Type == JTokenType.Null)
		{
			return "⚪";
		}
		double d = (double)v;
		return d > 0.0 ? "🟢" : d < 0.0 ? "🔴" : "⚪";
	}

	private static string Age(long seconds)
	{
		if (seconds < 60)
		{
			return seconds + "s";
		}
		if (seconds < 3600)
		{
			return (seconds / 60) + "m";
		}
		if (seconds < 86400)
		{
			return (seconds / 3600) + "h " + (seconds % 3600 / 60) + "m";
		}
		return (seconds / 86400) + "d " + (seconds % 86400 / 3600) + "h";
	}

	private static string Updated()
	{
		return "<i>Updated " + DateTime.Now.ToString("HH:mm:ss") + "</i>";
	}

	private static TelegramView Acct_TgAccountView(AcctSnapshot snap)
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("💼 <b>Account</b>");
		int positions = 0;
		if (snap.Accounts.Count == 0)
		{
			sb.AppendLine();
			sb.AppendLine("No trading account session is configured.");
		}
		foreach (AcctSource a in snap.Accounts)
		{
			JObject o = Acct_Account(snap, a, withHistory: true);
			string cur = (string)o["currency"] ?? string.Empty;
			sb.AppendLine();
			string id = (o["login"] != null) ? (a.Platform + " #" + o["login"]) : a.Platform;
			sb.AppendLine("<b>" + Esc(a.Session) + "</b> · " + Esc(id) + (string.IsNullOrEmpty((string)o["company"]) ? string.Empty : " · " + Esc((string)o["company"])));
			if (!(bool)o["connected"])
			{
				sb.AppendLine("⚠️ Not connected");
				if (o["balance"] == null)
				{
					continue;
				}
			}
			if (o["balance_note"] != null)
			{
				sb.AppendLine("Balance / equity: <i>" + Esc((string)o["balance_note"]) + "</i>");
			}
			else
			{
				sb.AppendLine("Balance: <b>" + Amt(o["balance"]) + " " + Esc(cur) + "</b>");
				if (o["credit"] != null && (double)o["credit"] != 0.0)
				{
					sb.AppendLine("Credit: " + Amt(o["credit"]));
				}
				sb.AppendLine("Equity: <b>" + Amt(o["equity"]) + "</b>");
			}
			if (o["floating"] != null)
			{
				int n = (int?)o["positions"] ?? 0;
				positions += n;
				sb.AppendLine("Floating P/L: " + Dot(o["floating"]) + " <b>" + SAmt(o["floating"]) + "</b> · " + n + (n == 1 ? " position" : " positions") + (((int?)o["pending"] ?? 0) > 0 ? " · " + o["pending"] + " pending" : string.Empty));
				if (o["margin"] != null)
				{
					sb.AppendLine("Margin: " + Amt(o["margin"]) + " · free " + Amt(o["free_margin"]) + ((o["margin_level"] != null && o["margin_level"].Type != JTokenType.Null) ? " · level " + ((double)o["margin_level"]).ToString("#,##0", CultureInfo.InvariantCulture) + "%" : string.Empty));
				}
			}
			else if (o["margin"] != null && o["margin"].Type != JTokenType.Null)
			{
				sb.AppendLine("Margin: " + Amt(o["margin"]));
			}
			if (o["leverage"] != null && o["leverage"].Type != JTokenType.Null && (double)o["leverage"] > 0.0)
			{
				sb.AppendLine("Leverage: 1:" + ((double)o["leverage"]).ToString("0", CultureInfo.InvariantCulture));
			}
			if (o["today"] != null)
			{
				sb.AppendLine("Closed today: " + Dot(o["today"]["net"]) + " <b>" + SAmt(o["today"]["net"]) + "</b> · " + o["today"]["trades"] + " trades");
				sb.AppendLine("Last 7 days: " + Dot(o["last_7_days"]["net"]) + " <b>" + SAmt(o["last_7_days"]["net"]) + "</b> · " + o["last_7_days"]["trades"] + " trades");
			}
			else if (o["history_error"] != null)
			{
				sb.AppendLine("<i>" + Esc((string)o["history_error"]) + "</i>");
			}
		}
		sb.AppendLine();
		sb.Append(Updated());
		JArray rows = new JArray(
			new JArray(Button("📈 Positions (" + positions + ")", "ps"), Button("📜 History", "hy:1")),
			new JArray(Button("🔄 Refresh", "ac"), Button("📊 Dashboard", "h")));
		return new TelegramView(sb.ToString(), Inline(rows), html: true);
	}

	private static TelegramView Acct_TgPositionsView(AcctSnapshot snap)
	{
		List<JToken> all = new List<JToken>();
		List<string> problems = new List<string>();
		foreach (AcctSource a in snap.Accounts)
		{
			if (a.Api == null && a.Tl == null && a.Dx == null)
			{
				continue;
			}
			if (!Acct_Connected(a))
			{
				problems.Add("⚠️ " + Esc(a.Session) + " is not connected");
				continue;
			}
			all.AddRange(Acct_Positions(snap, a));
		}
		bool manySessions = snap.Accounts.Count(a => a.Api != null || a.Tl != null || a.Dx != null) > 1;
		List<JToken> market = all.Where(p => (string)p["kind"] == "position").ToList();
		List<JToken> pending = all.Where(p => (string)p["kind"] != "position").ToList();
		double floating = market.Sum(p => (double)p["net"]);
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("📈 <b>Open positions</b> · " + market.Count);
		if (market.Count > 0)
		{
			sb.AppendLine("Floating P/L: " + Dot(floating) + " <b>" + SAmt(floating) + "</b>");
		}
		foreach (string p in problems)
		{
			sb.AppendLine(p);
		}
		const int max = 15;
		foreach (JToken p in market.OrderByDescending(p => (string)p["open_time"]).Take(max))
		{
			sb.AppendLine();
			sb.AppendLine(Dot(p["net"]) + " <b>" + p["side"] + " " + p["lots"] + " " + Esc((string)p["symbol"]) + "</b> · <b>" + SAmt(p["net"]) + "</b>");
			sb.AppendLine("     " + p["open_price"] + ((p["price"].Type != JTokenType.Null) ? " → " + p["price"] : string.Empty) + " · " + Age((long)p["age_seconds"]));
			List<string> extra = new List<string>();
			if (p["sl"].Type != JTokenType.Null)
			{
				extra.Add("SL " + p["sl"]);
			}
			if (p["tp"].Type != JTokenType.Null)
			{
				extra.Add("TP " + p["tp"]);
			}
			if ((double)p["swap"] != 0.0 || (double)p["commission"] != 0.0)
			{
				extra.Add("swap+comm " + SAmt((double)p["swap"] + (double)p["commission"]));
			}
			extra.Add("#" + p["ticket"]);
			sb.AppendLine("     " + string.Join(" · ", extra));
			string who = (string)p["strategy"];
			if (who != null || manySessions)
			{
				sb.AppendLine("     " + (who != null ? "🤖 " + Esc(who) : string.Empty) + (manySessions ? " @ " + Esc((string)p["session"]) : string.Empty));
			}
		}
		if (market.Count > max)
		{
			sb.AppendLine();
			sb.AppendLine("… and " + (market.Count - max) + " more");
		}
		if (market.Count == 0 && problems.Count == 0)
		{
			sb.AppendLine();
			sb.AppendLine("No open positions.");
		}
		if (pending.Count > 0)
		{
			sb.AppendLine();
			sb.AppendLine("⏳ <b>Pending orders</b> · " + pending.Count);
			foreach (JToken p in pending.Take(10))
			{
				sb.AppendLine(p["side"] + " " + p["lots"] + " " + Esc((string)p["symbol"]) + " @ " + p["open_price"] + " · #" + p["ticket"]);
			}
		}
		sb.AppendLine();
		sb.Append(Updated());
		JArray rows = new JArray(
			new JArray(Button("🔄 Refresh", "ps"), Button("📜 History", "hy:1")),
			new JArray(Button("💼 Account", "ac"), Button("📊 Dashboard", "h")));
		return new TelegramView(sb.ToString(), Inline(rows), html: true);
	}

	private static TelegramView Acct_TgHistoryView(AcctSnapshot snap, int days)
	{
		DateTime from = DateTime.Today.AddDays(1 - days);
		string period = days == 1 ? "Today" : ("Last " + days + " days");
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("📜 <b>History</b> · " + period);
		List<JToken> trades = new List<JToken>();
		List<JToken> cash = new List<JToken>();
		bool manySessions = snap.Accounts.Count(a => a.Api != null) > 1;
		string cur = string.Empty;
		foreach (AcctSource a in snap.Accounts)
		{
			if (a.Api == null)
			{
				continue;
			}
			JObject h = Acct_History(snap, a, from, DateTime.Now, listTrades: false);
			if (h["error"] != null)
			{
				sb.AppendLine("⚠️ " + Esc(a.Session) + ": " + Esc((string)h["error"]));
				continue;
			}
			cur = (string)h["currency"] ?? cur;
			foreach (JToken t in (JArray)h["trades_all"])
			{
				t["session"] = a.Session;
				trades.Add(t);
			}
			cash.AddRange((JArray)h["deposits_withdrawals"]);
		}
		JArray sorted = new JArray(trades.OrderByDescending(t => (string)t["close_time"]));
		JObject s = Acct_Summary(sorted, from);
		int n = (int)s["trades"];
		sb.AppendLine();
		if (n == 0)
		{
			sb.AppendLine("No closed trades.");
		}
		else
		{
			sb.AppendLine("Net: " + Dot(s["net"]) + " <b>" + SAmt(s["net"]) + " " + Esc(cur) + "</b>");
			sb.AppendLine("Trades: " + n + " · won " + s["wins"] + " · lost " + s["losses"] + " · win rate " + ((double)s["win_rate"]).ToString("0.#", CultureInfo.InvariantCulture) + "%");
			sb.AppendLine("Gross: " + SAmt(s["gross_profit"]) + " / " + SAmt(s["gross_loss"]) + ((s["profit_factor"].Type != JTokenType.Null) ? " · PF " + ((double)s["profit_factor"]).ToString("0.00", CultureInfo.InvariantCulture) : string.Empty));
			sb.AppendLine("Best " + SAmt(s["best"]) + " · worst " + SAmt(s["worst"]) + " · swap+comm " + SAmt(s["costs"]));
			JArray by = (JArray)s["by_strategy"];
			if (by.Count > 1 || (by.Count == 1 && (string)by[0]["strategy"] != "(other)"))
			{
				sb.AppendLine();
				foreach (JToken b in by)
				{
					string name = (string)b["strategy"] == "(other)" ? "not in DAAS records" : (string)b["strategy"];
					sb.AppendLine("🤖 " + Esc(name) + ": " + SAmt(b["net"]) + " · " + b["trades"]);
				}
			}
			sb.AppendLine();
			const int max = 15;
			sb.AppendLine("<b>Last " + Math.Min(max, n) + "</b>");
			foreach (JToken t in sorted.Take(max))
			{
				DateTime closed = DateTime.ParseExact((string)t["close_time"], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
				string when = closed.Date == DateTime.Today ? closed.ToString("HH:mm") : closed.ToString("dd.MM HH:mm");
				sb.AppendLine(Dot(t["net"]) + " " + when + " " + t["side"] + " " + t["lots"] + " " + Esc((string)t["symbol"]) + " <b>" + SAmt(t["net"]) + "</b> · " + Age((long)t["duration_seconds"]) + (manySessions ? " @ " + Esc((string)t["session"]) : string.Empty));
			}
		}
		if (cash.Count > 0)
		{
			sb.AppendLine();
			foreach (JToken c in cash)
			{
				sb.AppendLine("💵 " + DateTime.ParseExact((string)c["time"], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture).ToString("dd.MM HH:mm") + " " + Esc((string)c["type"]) + " " + SAmt(c["amount"]) + (string.IsNullOrEmpty((string)c["comment"]) ? string.Empty : " · " + Esc((string)c["comment"])));
			}
		}
		sb.AppendLine();
		sb.Append(Updated());
		Func<int, string, JObject> periodButton = (d, label) => Button((d == days ? "✅ " : string.Empty) + label, "hy:" + d);
		JArray rows = new JArray(
			new JArray(periodButton(1, "Today"), periodButton(7, "7 days"), periodButton(30, "30 days")),
			new JArray(Button("🔄 Refresh", "hy:" + days), Button("💼 Account", "ac"), Button("📊 Dashboard", "h")));
		return new TelegramView(sb.ToString(), Inline(rows), html: true);
	}

	// One line for the top of the dashboard: balance / equity / floating of each MT5 account.
	// Reads only values the connection already holds (no server request), so it is UI-thread safe.
	private string Acct_DashboardLine()
	{
		StringBuilder sb = new StringBuilder();
		foreach (FXSession f in list_0)
		{
			if ((f.tradeSession ?? f.quoteSession) is TradeLockerConnector tl)
			{
				if (!tl.IsConnected)
				{
					sb.AppendLine("💼 " + Esc(f.SessionName) + ": ⚠️ not connected");
					continue;
				}
				double pl = tl.FloatingPnl;
				sb.AppendLine("💼 " + Esc(f.SessionName) + ": balance <b>" + tl.GetBalance().ToString("#,##0.00", CultureInfo.InvariantCulture) + "</b> · equity " + tl.GetEquity().ToString("#,##0.00", CultureInfo.InvariantCulture) + (pl != 0.0 ? " · " + Dot(pl) + " " + pl.ToString("+#,##0.00;-#,##0.00", CultureInfo.InvariantCulture) : string.Empty));
				continue;
			}
			if ((f.tradeSession ?? f.quoteSession) is DXtradeConnector dx)
			{
				if (!dx.IsConnected)
				{
					sb.AppendLine("💼 " + Esc(f.SessionName) + ": ⚠️ not connected");
					continue;
				}
				double dxPl = dx.FloatingPnl;
				sb.AppendLine("💼 " + Esc(f.SessionName) + ": balance / equity not available on DXtrade yet" + (dxPl != 0.0 ? " · " + Dot(dxPl) + " " + dxPl.ToString("+#,##0.00;-#,##0.00", CultureInfo.InvariantCulture) : string.Empty));
				continue;
			}
			MT5API api = ((f.tradeSession ?? f.quoteSession) as GClass31)?.mt5API_0;
			if (api == null)
			{
				continue;
			}
			try
			{
				if (!api.Connected || api.Account == null)
				{
					sb.AppendLine("💼 " + Esc(f.SessionName) + ": ⚠️ not connected");
					continue;
				}
				double floating = api.AccountProfit;
				sb.AppendLine("💼 " + Esc(f.SessionName) + ": balance <b>" + api.Account.Balance.ToString("#,##0.00", CultureInfo.InvariantCulture) + "</b> · equity " + api.AccountEquity.ToString("#,##0.00", CultureInfo.InvariantCulture) + (floating != 0.0 ? " · " + Dot(floating) + " " + floating.ToString("+#,##0.00;-#,##0.00", CultureInfo.InvariantCulture) : string.Empty));
			}
			catch
			{
			}
		}
		return sb.ToString();
	}
}
