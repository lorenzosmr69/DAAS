using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

// One screen the bot shows: message text plus an optional reply_markup (inline buttons or the
// persistent bottom keyboard). Toast is the short popup shown when a button is pressed.
internal sealed class TelegramView
{
	public string Text;

	public JObject Markup;

	public bool Html;

	public string Toast;

	// Work that talks to a broker server: built on the UI thread, run afterwards on the bot's
	// thread (TelegramControl.Complete) so a slow server never freezes the app. Its view replaces
	// this one.
	public Func<TelegramView> Deferred;

	public TelegramView(string text, JObject markup = null, bool html = false)
	{
		Text = text;
		Markup = markup;
		Html = html;
	}
}

// telegram_config.json next to DAAS.exe: bot token, the Telegram user IDs allowed to use the bot
// (they also receive the alerts), and whether remote control is on.
internal sealed class TelegramConfig
{
	public bool Enabled;

	public string BotToken = string.Empty;

	public List<long> AllowedChatIds = new List<long>();

	// Session connection alerts switched off, as "<session name>|price" or "<session name>|trade".
	public List<string> MutedSessionAlerts = new List<string>();

	public static string FilePath => System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "telegram_config.json");

	public static TelegramConfig Load()
	{
		TelegramConfig c = new TelegramConfig();
		try
		{
			if (!System.IO.File.Exists(FilePath))
			{
				return c;
			}
			JObject j = JObject.Parse(System.IO.File.ReadAllText(FilePath));
			c.Enabled = j["Enabled"] != null && (bool)j["Enabled"];
			c.BotToken = ((string)j["BotToken"] ?? string.Empty).Trim();
			if (j["AllowedChatIds"] is JArray arr)
			{
				foreach (JToken t in arr)
				{
					c.AllowedChatIds.Add((long)t);
				}
			}
			if (j["MutedSessionAlerts"] is JArray muted)
			{
				foreach (JToken t in muted)
				{
					c.MutedSessionAlerts.Add((string)t);
				}
			}
		}
		catch
		{
		}
		return c;
	}

	public void Save()
	{
		JObject j = new JObject(
			new JProperty("Enabled", Enabled),
			new JProperty("BotToken", BotToken ?? string.Empty),
			new JProperty("AllowedChatIds", JArray.FromObject(AllowedChatIds)),
			new JProperty("MutedSessionAlerts", JArray.FromObject(MutedSessionAlerts)));
		System.IO.File.WriteAllText(FilePath, j.ToString(Newtonsoft.Json.Formatting.Indented));
	}
}

// Remote control of DAAS over a Telegram bot.
//
// Implemented directly against the Telegram Bot HTTP API (getUpdates / sendMessage /
// editMessageText / answerCallbackQuery) using HttpClient + Newtonsoft.Json, so it carries no
// dependency on the shipped Telegram.Bot.dll (whose exact 15.7.1 API could not be reliably
// introspected in this environment).
//
// Threading: this runs a single background long-polling thread. Every received command or button
// press is executed on the WinForms UI thread via MainForm.Invoke, so the strategy collection and
// all UI/strategy state are only ever touched on the UI thread.
internal sealed class TelegramControl
{
	private readonly MainForm mainForm_0;
	private readonly string token;
	private readonly HashSet<long> allowed;
	private readonly HttpClient http;
	private int offset;
	private volatile bool running;

	// A command older than this when it arrives (DAAS was closed, updating or offline) is not executed.
	private const double MaxCommandAgeSeconds = 120.0;

	// Last time getUpdates answered. Button presses carry no time of their own: after a longer gap the
	// presses in the batch may be from long ago, so they are not executed either.
	private DateTime lastPollUtc = DateTime.MinValue;

	// First getUpdates 409 of the current run of conflicts; null while polling works.
	private DateTime? conflictSince;

	private bool conflictReported;

	public TelegramControl(MainForm form, string botToken, IEnumerable<long> allowedChatIds)
	{
		mainForm_0 = form;
		token = botToken;
		allowed = new HashSet<long>(allowedChatIds ?? new long[0]);
		http = new HttpClient();
		http.Timeout = TimeSpan.FromSeconds(50.0);
	}

	public void Start()
	{
		if (string.IsNullOrWhiteSpace(token))
		{
			return;
		}
		running = true;
		Thread thread = new Thread(Run);
		thread.IsBackground = true;
		thread.Name = "TelegramControl";
		thread.Start();
	}

	public void Stop()
	{
		running = false;
		try
		{
			// Ends the pending long poll now, so a replacement instance doesn't get 409 Conflict.
			http.CancelPendingRequests();
		}
		catch
		{
		}
	}

	public string Token => token;

	public bool IsPolling => running;

	// Raised (on the polling thread) for every incoming message: chat id and sender's name.
	public event Action<long, string> ChatSeen;

	// Sends a plain-text alert to every allowed chat. Safe to call from any thread; never throws.
	public void Notify(string text, IEnumerable<long> fallbackChats = null)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		List<long> chats = new List<long>(allowed);
		if (chats.Count == 0 && fallbackChats != null)
		{
			chats.AddRange(fallbackChats);
		}
		foreach (long c in chats)
		{
			long chat = c;
			Task.Run(() => TrySendAsync(chat, new TelegramView(text)));
		}
	}

	// Same as above for a full view (HTML text and buttons).
	public void Notify(TelegramView view, IEnumerable<long> fallbackChats = null)
	{
		if (view == null || string.IsNullOrWhiteSpace(view.Text))
		{
			return;
		}
		List<long> chats = new List<long>(allowed);
		if (chats.Count == 0 && fallbackChats != null)
		{
			chats.AddRange(fallbackChats);
		}
		foreach (long c in chats)
		{
			long chat = c;
			Task.Run(() => TrySendAsync(chat, view));
		}
	}

	private void Run()
	{
		try
		{
			RunAsync().GetAwaiter().GetResult();
		}
		catch
		{
			// Background thread: never allow it to crash the process.
		}
	}

	private async Task RunAsync()
	{
		try
		{
			await SetCommandsAsync();
		}
		catch
		{
		}
		// Commands and button presses queued while DAAS was not polling (closed, updating, offline) are
		// dropped, not executed against today's market: Telegram keeps them for up to 24 hours.
		int skipped = 0;
		try
		{
			skipped = await SkipBacklogAsync();
		}
		catch
		{
		}
		lastPollUtc = DateTime.UtcNow;
		foreach (long c in allowed)
		{
			try
			{
				await SendAsync(c, new TelegramView("🟢 DAAS by @MelodyTrady v" + MainForm.AppVersion + InstanceSeparation.Label() + " is online." + ((skipped > 0) ? ("\n" + skipped + " command(s) sent while it was offline were ignored: send them again if still wanted.") : string.Empty), MainForm.Telegram_MenuKeyboard()));
				TelegramView home = Dispatch(() => mainForm_0.Telegram_Handle(c, "/status"));
				if (home != null)
				{
					await SendAsync(c, home);
				}
			}
			catch
			{
			}
		}
		while (running)
		{
			try
			{
				// Edited messages are not asked for: editing an old "/flatten X" must not run it again.
				string url = "https://api.telegram.org/bot" + token + "/getUpdates?timeout=30&offset=" + offset +
					"&allowed_updates=" + Uri.EscapeDataString("[\"message\",\"callback_query\"]");
				string json = await http.GetStringAsync(url);
				conflictSince = null;
				DateTime polledUtc = DateTime.UtcNow;
				bool afterGap = (polledUtc - lastPollUtc).TotalSeconds > 90.0;
				lastPollUtc = polledUtc;
				JObject root = JObject.Parse(json);
				if (root["ok"] == null || !(bool)root["ok"])
				{
					await Task.Delay(2000);
					continue;
				}
				JArray results = root["result"] as JArray;
				if (results == null)
				{
					continue;
				}
				foreach (JToken upd in results)
				{
					int updateId = (int)upd["update_id"];
					if (updateId >= offset)
					{
						offset = updateId + 1;
					}
					if (upd["callback_query"] != null)
					{
						await HandleCallbackAsync(upd["callback_query"], afterGap);
						continue;
					}
					JToken msg = upd["message"];
					if (msg == null)
					{
						continue;
					}
					JToken chat = msg["chat"];
					JToken textTok = msg["text"];
					if (chat == null || textTok == null)
					{
						continue;
					}
					long chatId = (long)chat["id"];
					long fromId = (msg["from"]?["id"] != null) ? (long)msg["from"]["id"] : 0L;
					string text = (string)textTok;
					try
					{
						// "Detect my ID": people writing in a private chat, never a group.
						if ((string)chat["type"] == "private" && fromId != 0L)
						{
							ChatSeen?.Invoke(fromId, (string)msg["from"]?["first_name"] ?? string.Empty);
						}
					}
					catch
					{
					}
					if (string.IsNullOrWhiteSpace(text))
					{
						continue;
					}
					if (!IsAllowed(chatId, fromId))
					{
						await TrySendAsync(chatId, new TelegramView("👋 Your Telegram ID is <code>" + fromId + "</code>" + ((fromId != chatId) ? (" (this chat: <code>" + chatId + "</code>)") : string.Empty) + "\n\nTo control DAAS from here, add it in DAAS → <b>Telegram</b> → <b>Telegram settings</b> → User IDs.", html: true));
						continue;
					}
					double age = (msg["date"] != null) ? (DateTimeOffset.UtcNow.ToUnixTimeSeconds() - (long)msg["date"]) : 0.0;
					if (age > MaxCommandAgeSeconds)
					{
						await TrySendAsync(chatId, new TelegramView("⌛ Not executed: \"" + text.Trim() + "\" was sent " + ((int)age) + " s ago (DAAS was not reachable). Send it again if still wanted."));
						continue;
					}
					TelegramView reply = Dispatch(() => mainForm_0.Telegram_Handle(chatId, text.Trim()));
					if (reply != null && !string.IsNullOrEmpty(reply.Text))
					{
						await TrySendAsync(chatId, reply);
					}
				}
			}
			catch (Exception ex)
			{
				if (IsConflict(ex))
				{
					// Another poller on this token (a second DAAS copy?): Telegram answers one of the two
					// getUpdates calls with 409 every time. Right after a restart the old long poll can
					// still be pending for a few seconds, so only a lasting conflict is reported.
					await Task.Delay(5000);
					ReportConflict();
					continue;
				}
				// Network/parse hiccup: back off and keep polling.
				await Task.Delay(3000);
			}
		}
	}

	private static bool IsConflict(Exception ex)
	{
		return ex is HttpRequestException && ex.Message.IndexOf("409", StringComparison.Ordinal) >= 0;
	}

	private void ReportConflict()
	{
		DateTime now = DateTime.UtcNow;
		if (conflictSince == null)
		{
			conflictSince = now;
		}
		if (conflictReported || now - conflictSince.Value < TimeSpan.FromSeconds(60.0))
		{
			return;
		}
		conflictReported = true;
		string text = "⚠️ Telegram conflict" + InstanceSeparation.Label() + ": another program is reading the same bot (409 Conflict), "
			+ "most likely a second DAAS copy with the same bot token. Commands will reach only one of them and may be missed. "
			+ "Give each DAAS copy its own bot token (Telegram → Telegram settings).";
		System.Diagnostics.Trace.WriteLine("telegram: " + text);
		Notify(text);
	}

	// A button press: run the action, show its toast, then redraw the same message in place.
	private async Task HandleCallbackAsync(JToken cb, bool afterGap)
	{
		string cbId = (string)cb["id"];
		string data = (string)cb["data"] ?? string.Empty;
		JToken msg = cb["message"];
		long fromId = (long)cb["from"]["id"];
		long chatId = (msg != null && msg["chat"] != null) ? (long)msg["chat"]["id"] : fromId;
		if (!IsAllowed(chatId, fromId))
		{
			await TryAnswerAsync(cbId, "Unauthorized");
			return;
		}
		if (afterGap)
		{
			await TryAnswerAsync(cbId, "Expired (DAAS was not reachable): press again");
			return;
		}
		TelegramView view = Dispatch(() => mainForm_0.Telegram_Callback(chatId, data));
		await TryAnswerAsync(cbId, view?.Toast);
		if (view == null || msg == null)
		{
			return;
		}
		try
		{
			await EditAsync(chatId, (long)msg["message_id"], view);
		}
		catch (Exception ex)
		{
			// A double tap leaves the message unchanged, which Telegram rejects: nothing to do.
			// Anything else (e.g. a message too old to edit): send the screen as a new message.
			if (ex.Message.IndexOf("not modified", StringComparison.OrdinalIgnoreCase) < 0)
			{
				await TrySendAsync(chatId, view);
			}
		}
	}

	// An empty allow-list allows nobody (everyone just gets told their ID). Both the chat and the person
	// must be listed: in a private chat they are the same ID; in a listed group (for the alerts) only
	// listed users are obeyed, not every member of the group.
	private bool IsAllowed(long chatId, long fromId)
	{
		return allowed.Contains(chatId) && allowed.Contains(fromId);
	}

	// Confirms everything queued for the bot without running it; returns how many were dropped.
	private async Task<int> SkipBacklogAsync()
	{
		int skipped = 0;
		for (int round = 0; round < 50; round++)
		{
			JObject root = JObject.Parse(await http.GetStringAsync("https://api.telegram.org/bot" + token + "/getUpdates?timeout=0&offset=" + offset));
			JArray results = root["result"] as JArray;
			if (results == null || results.Count == 0)
			{
				break;
			}
			foreach (JToken upd in results)
			{
				int updateId = (int)upd["update_id"];
				if (updateId >= offset)
				{
					offset = updateId + 1;
				}
				if (upd["callback_query"] != null || upd["message"]?["text"] != null)
				{
					skipped++;
				}
			}
		}
		return skipped;
	}

	// "@botname" for a token, via getMe. Throws with Telegram's description when the token is bad.
	public static async Task<string> GetBotNameAsync(string botToken)
	{
		using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(15.0) })
		{
			HttpResponseMessage resp = await client.GetAsync("https://api.telegram.org/bot" + botToken + "/getMe");
			JObject root = JObject.Parse(await resp.Content.ReadAsStringAsync());
			if (root["ok"] == null || !(bool)root["ok"])
			{
				throw new InvalidOperationException((string)root["description"] ?? ("HTTP " + (int)resp.StatusCode));
			}
			return "@" + (string)root["result"]["username"];
		}
	}

	// Waits for the next message sent to the bot and returns its chat id and sender name, or null
	// on timeout. Only for when no TelegramControl is polling this token (Telegram allows one poller).
	public static async Task<Tuple<long, string>> WaitForChatAsync(string botToken, TimeSpan timeout, CancellationToken ct)
	{
		using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(40.0) })
		{
			string baseUrl = "https://api.telegram.org/bot" + botToken + "/getUpdates";
			// Skip anything sent before we started waiting.
			JObject last = JObject.Parse(await client.GetStringAsync(baseUrl + "?offset=-1&timeout=0"));
			long offset = 0;
			foreach (JToken u in (last["result"] as JArray) ?? new JArray())
			{
				offset = (long)u["update_id"] + 1;
			}
			DateTime until = DateTime.UtcNow + timeout;
			while (DateTime.UtcNow < until && !ct.IsCancellationRequested)
			{
				JObject root = JObject.Parse(await client.GetStringAsync(baseUrl + "?timeout=10&offset=" + offset));
				foreach (JToken u in (root["result"] as JArray) ?? new JArray())
				{
					offset = (long)u["update_id"] + 1;
					JToken msg = u["message"];
					// Private chats only: "Detect my ID" adds a person, never a whole group.
					if (msg?["chat"] != null && (string)msg["chat"]["type"] == "private" && msg["from"]?["id"] != null)
					{
						// Acknowledge it so the bot does not process it again later.
						await client.GetStringAsync(baseUrl + "?timeout=0&offset=" + offset);
						return Tuple.Create((long)msg["from"]["id"], (string)msg["from"]["first_name"] ?? string.Empty);
					}
				}
			}
			return null;
		}
	}

	private TelegramView Dispatch(Func<TelegramView> action)
	{
		MainForm f = mainForm_0;
		if (f == null || f.IsDisposed || !f.IsHandleCreated)
		{
			return new TelegramView("DAAS is still starting up, please retry shortly.") { Toast = "DAAS is starting up" };
		}
		TelegramView view;
		try
		{
			view = (TelegramView)f.Invoke(action);
		}
		catch (Exception ex)
		{
			return new TelegramView("Error: " + ex.Message) { Toast = "Error" };
		}
		return Complete(view);
	}

	// Runs a view's Deferred part on the calling (non-UI) thread.
	internal static TelegramView Complete(TelegramView view)
	{
		if (view?.Deferred == null)
		{
			return view;
		}
		try
		{
			TelegramView done = view.Deferred();
			if (done != null && done.Toast == null)
			{
				done.Toast = view.Toast;
			}
			return done;
		}
		catch (Exception ex)
		{
			return new TelegramView("Error: " + (ex.InnerException ?? ex).Message) { Toast = "Error" };
		}
	}

	private async Task SetCommandsAsync()
	{
		JArray commands = new JArray(
			new JObject(new JProperty("command", "status"), new JProperty("description", "Dashboard")),
			new JObject(new JProperty("command", "account"), new JProperty("description", "Balance, equity, profit")),
			new JObject(new JProperty("command", "positions"), new JProperty("description", "Open positions")),
			new JObject(new JProperty("command", "history"), new JProperty("description", "Closed trades: today, 7 or 30 days")),
			new JObject(new JProperty("command", "settings"), new JProperty("description", "Edit strategy settings")),
			new JObject(new JProperty("command", "stopall"), new JProperty("description", "Stop all strategies")),
			new JObject(new JProperty("command", "ping"), new JProperty("description", "Is DAAS alive")),
			new JObject(new JProperty("command", "help"), new JProperty("description", "All commands")));
		await PostAsync("setMyCommands", new Dictionary<string, string> { { "commands", commands.ToString(Newtonsoft.Json.Formatting.None) } });
	}

	private async Task SendAsync(long chatId, TelegramView view)
	{
		List<string> chunks = new List<string>(Chunk(view.Text, 3900));
		for (int i = 0; i < chunks.Count; i++)
		{
			Dictionary<string, string> p = new Dictionary<string, string>
			{
				{ "chat_id", chatId.ToString() },
				{ "text", chunks[i] }
			};
			if (view.Html)
			{
				p["parse_mode"] = "HTML";
			}
			// Buttons go on the last chunk only.
			if (view.Markup != null && i == chunks.Count - 1)
			{
				p["reply_markup"] = view.Markup.ToString(Newtonsoft.Json.Formatting.None);
			}
			await PostAsync("sendMessage", p);
		}
	}

	private async Task TrySendAsync(long chatId, TelegramView view)
	{
		try
		{
			await SendAsync(chatId, view);
		}
		catch
		{
		}
	}

	private async Task EditAsync(long chatId, long messageId, TelegramView view)
	{
		Dictionary<string, string> p = new Dictionary<string, string>
		{
			{ "chat_id", chatId.ToString() },
			{ "message_id", messageId.ToString() },
			{ "text", view.Text.Length > 3900 ? view.Text.Substring(0, 3900) : view.Text }
		};
		if (view.Html)
		{
			p["parse_mode"] = "HTML";
		}
		if (view.Markup != null)
		{
			p["reply_markup"] = view.Markup.ToString(Newtonsoft.Json.Formatting.None);
		}
		await PostAsync("editMessageText", p);
	}

	private async Task TryAnswerAsync(string callbackId, string toast)
	{
		try
		{
			Dictionary<string, string> p = new Dictionary<string, string> { { "callback_query_id", callbackId } };
			if (!string.IsNullOrEmpty(toast))
			{
				p["text"] = toast;
			}
			await PostAsync("answerCallbackQuery", p);
		}
		catch
		{
		}
	}

	// Throws when Telegram rejects the call, so callers can fall back (see HandleCallbackAsync).
	private async Task PostAsync(string method, Dictionary<string, string> parameters)
	{
		using (HttpResponseMessage resp = await http.PostAsync("https://api.telegram.org/bot" + token + "/" + method, new FormUrlEncodedContent(parameters)))
		{
			if (!resp.IsSuccessStatusCode)
			{
				string body = await resp.Content.ReadAsStringAsync();
				throw new InvalidOperationException(method + " failed: " + body);
			}
		}
	}

	private static IEnumerable<string> Chunk(string s, int size)
	{
		if (string.IsNullOrEmpty(s))
		{
			yield return string.Empty;
			yield break;
		}
		for (int i = 0; i < s.Length; i += size)
		{
			yield return s.Substring(i, Math.Min(size, s.Length - i));
		}
	}
}
