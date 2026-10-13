using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using FIX_API_Library;
using FXCommonObjects;
using Newtonsoft.Json.Linq;

// CLI commands to add / remove FIX sessions and edit their symbol lists (session-add,
// session-remove, session-symbol-add, session-symbol-remove). They mirror the session list's
// own "Add session" / "Remove session" handlers (toolStripMenuItem_1_Click / _3_Click in H.cs):
// mutate list_0, then method_33() rewrites all sessions to the registry. Passwords are never
// echoed back in a reply.
public sealed partial class MainForm
{
	private static JArray Cli_SessionSymbolRows(FXSession f)
	{
		JArray arr = new JArray();
		if (f.QuotesSession is FIXConnect q)
		{
			foreach (GClass47 g in q.SymbolsList.ToArray())
			{
				arr.Add(new JObject(new JProperty("id", g.UnicId), new JProperty("name", g.Name), new JProperty("digits", g.NumDigits)));
			}
		}
		return arr;
	}

	private static string Cli_Str(JObject req, string field, string def = "")
	{
		string v = ((string)req[field])?.Trim();
		return string.IsNullOrEmpty(v) ? def : v;
	}

	private JObject Cli_SessionAdd(JObject req)
	{
		string name = Cli_Str(req, "name");
		if (name.Length == 0 || GClass30.smethod_1(name))
		{
			return LocalControl.Error("invalid session name '" + name + "'");
		}
		foreach (FXSession x in list_0)
		{
			if (string.Equals(x.SessionName, name, StringComparison.OrdinalIgnoreCase))
			{
				return LocalControl.Error("a session named '" + x.SessionName + "' already exists");
			}
		}
		string host = Cli_Str(req, "host");
		int port = (int?)req["port"] ?? 0;
		string user = Cli_Str(req, "user");
		string password = (string)req["password"] ?? string.Empty;
		string senderComp = Cli_Str(req, "sender_comp");
		string targetComp = Cli_Str(req, "target_comp");
		if (host.Length == 0 || port <= 0 || user.Length == 0 || password.Length == 0 || senderComp.Length == 0 || targetComp.Length == 0)
		{
			return LocalControl.Error("host, port (>0), user, password, sender_comp and target_comp are required");
		}
		string providerName = Cli_Str(req, "provider", "CTRADER");
		if (!Enum.TryParse(providerName, ignoreCase: true, out FIXProvider provider) || !Enum.IsDefined(typeof(FIXProvider), provider))
		{
			return LocalControl.Error("unknown provider '" + providerName + "' (valid: " + string.Join(", ", Enum.GetNames(typeof(FIXProvider))) + ")");
		}
		bool ssl = (bool?)req["ssl"] ?? false;
		string senderSub = Cli_Str(req, "sender_sub", "QUOTE");
		string targetSub = Cli_Str(req, "target_sub", "QUOTE");
		string account = Cli_Str(req, "account");

		// Symbols are validated before anything is created.
		List<GClass47> symbols = new List<GClass47>();
		if (req["symbols"] is JArray arr)
		{
			foreach (JToken t in arr)
			{
				string error = Cli_SymbolCheck(symbols, (int?)t["id"], Cli_Str(t as JObject ?? new JObject(), "name"), (int?)t["digits"], out GClass47 g);
				if (error != null)
				{
					return LocalControl.Error(error);
				}
				symbols.Add(g);
			}
		}

		// The constructor does not copy the account into _Account, so it is set explicitly.
		FIXConnect quote = new FIXConnect(provider, SessionQualifier.QUOTE, string.Empty, host, port, ssl, user, password, senderComp, senderSub, targetComp, targetSub, account);
		quote._Account = account;
		// Dummy trading leg, like the FEED session: a session needs one, but nothing trades through it.
		FIXConnect trade = new FIXConnect(FIXProvider.AAA_TRADE, SessionQualifier.TRADE, string.Empty, "x", 443, false, "x", "x", "x", "xx", "x", "x", "x");
		trade.SendOrdersInQuery = true;
		foreach (GClass47 g in symbols)
		{
			quote.SymbolsList.Add(g);
		}
		quote.SymbolsList.SortAsc();

		FXSession s = new FXSession();
		s.SessionName = name;
		s.QuotesSession = quote;
		s.TradeSession = trade;
		s.quoteConnectionType = SessionType.FIX;
		s.tradeConnectionType = SessionType.FIX;
		s.ConnectOnStartup = (bool?)req["connect_on_startup"] ?? false;

		// As the UI add flow (toolStripMenuItem_1_Click).
		list_0.Add(s);
		method_33();
		method_36(s);
		fxsession_0 = s;
		method_39(s);

		JObject o = new JObject();
		o["name"] = name;
		o["provider"] = provider.ToString();
		o["host"] = host;
		o["port"] = port;
		o["ssl"] = ssl;
		o["user"] = user;
		o["password"] = "***";
		o["sender_comp"] = senderComp;
		o["sender_sub"] = senderSub;
		o["target_comp"] = targetComp;
		o["target_sub"] = targetSub;
		o["account"] = account;
		o["connect_on_startup"] = s.ConnectOnStartup;
		o["symbols"] = Cli_SessionSymbolRows(s);
		return Cli_Ok(o);
	}

	// Validates a new symbol against the ones already collected / in the list.
	private static string Cli_SymbolCheck(IEnumerable<GClass47> existing, int? id, string name, int? digits, out GClass47 symbol)
	{
		symbol = null;
		if (id == null || name.Length == 0 || digits == null)
		{
			return "a symbol needs id (int), name and digits (int)";
		}
		if (digits < 0 || digits > 10)
		{
			return "digits must be 0..10";
		}
		foreach (GClass47 g in existing)
		{
			if (g.UnicId == id)
			{
				return "symbol id " + id + " is already used by '" + g.Name + "'";
			}
			if (string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				return "symbol '" + g.Name + "' already exists (id " + g.UnicId + ")";
			}
		}
		symbol = new GClass47(id.Value, name, 0.0, digits.Value);
		return null;
	}

	// Strategies that reference the session by name: the session-name members of the strategy,
	// and for MultiHedge also the session-combination / session-mapping tables.
	private List<string> Cli_StrategiesUsingSession(FXSession s)
	{
		List<string> used = new List<string>();
		foreach (object o in list_1.ToArray())
		{
			try
			{
				GInterface3 st = GClass10.smethod_0(o);
				bool hit = false;
				foreach (string member in Setup_SessionMembers(o.GetType()))
				{
					hit |= string.Equals(Setup_GetMember(o, member) as string, s.SessionName, StringComparison.OrdinalIgnoreCase);
				}
				foreach (string table in new string[] { "lstSessionCombination", "lstSessionMappings" })
				{
					if (Setup_GetMember(o, table) is IList list)
					{
						foreach (object item in list)
						{
							hit |= Cli_ItemUsesSession(item, s);
						}
					}
				}
				if (hit && !used.Contains(st.label))
				{
					used.Add(st.label);
				}
			}
			catch
			{
			}
		}
		return used;
	}

	// Any string member of the item equal to the session name (leftSessionName, sessionName, ...),
	// or any FXSession member that is this session.
	private static bool Cli_ItemUsesSession(object item, FXSession s)
	{
		if (item == null)
		{
			return false;
		}
		foreach (MemberInfo m in item.GetType().GetMembers(BindingFlags.Instance | BindingFlags.Public))
		{
			object v = null;
			if (m is FieldInfo f)
			{
				v = f.GetValue(item);
			}
			else if (m is PropertyInfo p && p.GetIndexParameters().Length == 0 && p.CanRead)
			{
				v = p.GetValue(item);
			}
			if ((v is string str && string.Equals(str, s.SessionName, StringComparison.OrdinalIgnoreCase)) || v == s)
			{
				return true;
			}
		}
		return false;
	}

	private JObject Cli_SessionRemove(JObject req)
	{
		FXSession s = Cli_FindSession(Cli_Str(req, "name"), out string error);
		if (s == null)
		{
			return LocalControl.Error(error);
		}
		if (SessionConnectedOrConnecting(s))
		{
			return LocalControl.Error("session " + s.SessionName + " is connected; disconnect first: daas disconnect " + s.SessionName);
		}
		List<string> used = Cli_StrategiesUsingSession(s);
		if (used.Count > 0)
		{
			return LocalControl.Error("session " + s.SessionName + " is used by strategies: " + string.Join(", ", used));
		}
		// As the UI remove flow (toolStripMenuItem_3_Click), without its message boxes.
		int index = list_0.IndexOf(s);
		fxsession_0 = null;
		list_0.RemoveAt(index);
		if (index < dataGridView_0.Rows.Count)
		{
			dataGridView_0.Rows.RemoveAt(index);
		}
		method_33();
		if (list_0.Count > 0)
		{
			dataGridView_0.CurrentCell = dataGridView_0.Rows[0].Cells[0];
			dataGridView_0.Rows[0].Selected = true;
			fxsession_0 = list_0[0];
		}
		return Cli_Ok(new JObject(new JProperty("removed", s.SessionName)));
	}

	// Shared checks of the symbol commands: FIX session, not connected.
	private FXSession Cli_SessionForSymbols(JObject req, out FIXConnect quote, out string error)
	{
		quote = null;
		FXSession s = Cli_FindSession(Cli_Str(req, "session"), out error);
		if (s == null)
		{
			return null;
		}
		quote = s.QuotesSession as FIXConnect;
		if (quote == null)
		{
			error = "session " + s.SessionName + " is not a FIX session";
			return null;
		}
		if (SessionConnectedOrConnecting(s))
		{
			error = "session " + s.SessionName + " is connected; disconnect first: daas disconnect " + s.SessionName;
			return null;
		}
		return s;
	}

	private JObject Cli_SessionSymbolAdd(JObject req)
	{
		FXSession s = Cli_SessionForSymbols(req, out FIXConnect quote, out string error);
		if (s == null)
		{
			return LocalControl.Error(error);
		}
		error = Cli_SymbolCheck(quote.SymbolsList, (int?)req["id"], Cli_Str(req, "name"), (int?)req["digits"], out GClass47 g);
		if (error != null)
		{
			return LocalControl.Error(error);
		}
		quote.SymbolsList.Add(g);
		quote.SymbolsList.SortAsc();
		method_33();
		return Cli_Ok(new JObject(new JProperty("session", s.SessionName), new JProperty("symbols", Cli_SessionSymbolRows(s))));
	}

	private JObject Cli_SessionSymbolRemove(JObject req)
	{
		FXSession s = Cli_SessionForSymbols(req, out FIXConnect quote, out string error);
		if (s == null)
		{
			return LocalControl.Error(error);
		}
		string key = Cli_Str(req, "symbol");
		GClass47 found = null;
		foreach (GClass47 g in quote.SymbolsList)
		{
			if (string.Equals(g.Name, key, StringComparison.OrdinalIgnoreCase))
			{
				found = g;
				break;
			}
		}
		if (found == null && int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
		{
			found = quote.SymbolsList.GetSymbolByUnicnum(id);
		}
		if (found == null)
		{
			return LocalControl.Error("no symbol '" + key + "' in session " + s.SessionName);
		}
		quote.SymbolsList.Remove(found);
		method_33();
		return Cli_Ok(new JObject(new JProperty("session", s.SessionName), new JProperty("symbols", Cli_SessionSymbolRows(s))));
	}
}
