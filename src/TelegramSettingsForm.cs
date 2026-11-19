using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

// Main menu → Telegram → Telegram settings. One place for the bot token, the Telegram user IDs
// allowed to use the bot (they also receive the alerts), remote control on/off and which alerts
// are sent. Replaces the old "Configure Telegram alerts" dialog (GForm47). On OK the caller saves
// the alert flags (GClass32) and reloads the bot; the rest is written to telegram_config.json here.
internal sealed class TelegramSettingsForm : Form
{
	private static readonly Color Muted = Color.FromArgb(110, 110, 110);

	private static readonly Color Good = Color.FromArgb(0, 128, 60);

	private static readonly Color Bad = Color.FromArgb(190, 30, 30);

	private readonly MainForm main;

	private readonly GClass32 alerts;

	private readonly TextBox txtToken = new TextBox();

	private readonly Button btnCheck = new Button();

	private readonly Label lblBot = new Label();

	private readonly TextBox txtIds = new TextBox();

	private readonly Button btnDetect = new Button();

	private readonly Label lblDetect = new Label();

	private readonly CheckBox chkRemote = new CheckBox();

	private readonly CheckBox chkConnected = new CheckBox();

	private readonly CheckBox chkDisconnected = new CheckBox();

	private readonly CheckBox chkFreeze = new CheckBox();

	private readonly CheckBox chkEquity = new CheckBox();

	private readonly CheckBox chkFill = new CheckBox();

	private readonly CheckBox chkReject = new CheckBox();

	private readonly CheckBox chkNoResponse = new CheckBox();

	private readonly Button btnTest = new Button();

	private readonly Label lblTest = new Label();

	// Session name, its "Price feed" and "Trading" alert checkboxes.
	private readonly List<Tuple<string, CheckBox, CheckBox>> sessionChecks = new List<Tuple<string, CheckBox, CheckBox>>();

	private CancellationTokenSource detectCts;

	private TelegramControl detectBot;

	public TelegramSettingsForm(MainForm owner, GClass32 alertSettings)
	{
		main = owner;
		alerts = alertSettings;
		BuildUi();
		LoadValues();
	}

	private void BuildUi()
	{
		Text = "Telegram";
		Font = new Font("Segoe UI", 9f);
		FormBorderStyle = FormBorderStyle.FixedDialog;
		MaximizeBox = false;
		MinimizeBox = false;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.CenterParent;
		AutoScaleMode = AutoScaleMode.Font;
		AutoSize = true;
		AutoSizeMode = AutoSizeMode.GrowAndShrink;
		Padding = new Padding(14);

		FlowLayoutPanel page = new FlowLayoutPanel
		{
			FlowDirection = FlowDirection.TopDown,
			WrapContents = false,
			AutoSize = true,
			AutoSizeMode = AutoSizeMode.GrowAndShrink,
			Dock = DockStyle.Fill
		};
		Controls.Add(page);

		page.Controls.Add(new Label { Text = "Telegram", Font = new Font("Segoe UI Semibold", 13f), AutoSize = true, Margin = new Padding(0, 0, 0, 2) });
		page.Controls.Add(Hint("Control DAAS and receive its alerts from your phone.", 0));

		// 1. Bot
		TableLayoutPanel bot = Section(page, "1   Bot");
		txtToken.Width = 380;
		btnCheck.Text = "Check";
		btnCheck.AutoSize = true;
		btnCheck.Click += BtnCheck_Click;
		bot.Controls.Add(FieldLabel("Bot token"), 0, 0);
		bot.Controls.Add(txtToken, 1, 0);
		bot.Controls.Add(btnCheck, 2, 0);
		lblBot.AutoSize = true;
		bot.Controls.Add(lblBot, 1, 1);
		bot.SetColumnSpan(lblBot, 2);
		Label botHint = Hint("In Telegram, open @BotFather → /newbot, then paste the token it gives you.", 0);
		bot.Controls.Add(botHint, 1, 2);
		bot.SetColumnSpan(botHint, 2);

		// 2. Users
		TableLayoutPanel users = Section(page, "2   Who can use it");
		txtIds.Width = 380;
		btnDetect.Text = "Detect my ID";
		btnDetect.AutoSize = true;
		btnDetect.Click += BtnDetect_Click;
		users.Controls.Add(FieldLabel("User IDs"), 0, 0);
		users.Controls.Add(txtIds, 1, 0);
		users.Controls.Add(btnDetect, 2, 0);
		lblDetect.AutoSize = true;
		users.Controls.Add(lblDetect, 1, 1);
		users.SetColumnSpan(lblDetect, 2);
		Label usersHint = Hint("Only these Telegram users can control DAAS, and they all get the alerts.\nSeparate several IDs with commas. Not sure of yours? Press Detect my ID (in a private chat with the bot).\nA group ID listed here gets the alerts; in it only the listed users can give commands.", 0);
		users.Controls.Add(usersHint, 1, 2);
		users.SetColumnSpan(usersHint, 2);

		// 3. Remote control
		TableLayoutPanel remote = Section(page, "3   Remote control");
		chkRemote.Text = "Allow control from Telegram (dashboard, start / stop, strategy settings)";
		chkRemote.AutoSize = true;
		remote.Controls.Add(chkRemote, 0, 0);
		remote.SetColumnSpan(chkRemote, 3);

		// 4. Alerts
		TableLayoutPanel al = Section(page, "4   Alerts");
		AlertRow(al, 0, "Sessions", Check(chkConnected, "Connected"), Check(chkDisconnected, "Disconnected"), null);
		AlertRow(al, 1, "Prices", Check(chkFreeze, "Feed freeze"), Check(chkEquity, "Equity control"), null);
		AlertRow(al, 2, "Orders", Check(chkFill, "Filled"), Check(chkReject, "Rejected"), Check(chkNoResponse, "No response"));

		// Per session: watch its price feed and/or its trading connection.
		List<Tuple<string, bool>> sessions = main.Telegram_Sessions();
		if (sessions.Count > 0)
		{
			TableLayoutPanel watch = Section(page, "5   Session alerts");
			Label watchHint = Hint("Untick a connection you don't use, e.g. the trading side of a price-only FIX feed.", 0);
			watch.Controls.Add(watchHint, 0, 0);
			watch.SetColumnSpan(watchHint, 3);
			int row = 1;
			foreach (Tuple<string, bool> s in sessions)
			{
				CheckBox price = Check(new CheckBox(), "Price feed");
				CheckBox trade = Check(new CheckBox(), s.Item2 ? "Trading" : "Trading (same connection)");
				trade.Enabled = s.Item2;
				sessionChecks.Add(Tuple.Create(s.Item1, price, trade));
				AlertRow(watch, row++, s.Item1, price, trade, null);
			}
		}

		// Buttons
		TableLayoutPanel bottom = new TableLayoutPanel { ColumnCount = 4, RowCount = 2, AutoSize = true, Margin = new Padding(0, 16, 0, 0) };
		bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250f));
		bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		btnTest.Text = "Send test message";
		btnTest.AutoSize = true;
		btnTest.Click += BtnTest_Click;
		lblTest.AutoSize = true;
		Button ok = new Button { Text = "Save", Width = 84, DialogResult = DialogResult.None };
		ok.Click += BtnSave_Click;
		Button cancel = new Button { Text = "Cancel", Width = 84, DialogResult = DialogResult.Cancel };
		bottom.Controls.Add(btnTest, 0, 0);
		bottom.Controls.Add(ok, 2, 0);
		bottom.Controls.Add(cancel, 3, 0);
		bottom.Controls.Add(lblTest, 0, 1);
		bottom.SetColumnSpan(lblTest, 4);
		page.Controls.Add(bottom);
		AcceptButton = ok;
		CancelButton = cancel;
		FormClosed += delegate
		{
			StopDetect();
		};
	}

	private static TableLayoutPanel Section(FlowLayoutPanel page, string title)
	{
		page.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI Semibold", 10f), AutoSize = true, Margin = new Padding(0, 14, 0, 4) });
		TableLayoutPanel t = new TableLayoutPanel { ColumnCount = 3, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = new Padding(8, 0, 0, 0) };
		t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80f));
		t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		page.Controls.Add(t);
		return t;
	}

	private static Label FieldLabel(string text)
	{
		return new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 6, 0) };
	}

	private static Label Hint(string text, int left)
	{
		return new Label { Text = text, AutoSize = true, ForeColor = Muted, Margin = new Padding(left, 0, 0, 2) };
	}

	private static CheckBox Check(CheckBox c, string text)
	{
		c.Text = text;
		c.AutoSize = true;
		c.Margin = new Padding(0, 2, 18, 2);
		return c;
	}

	private static void AlertRow(TableLayoutPanel t, int row, string title, CheckBox a, CheckBox b, CheckBox c)
	{
		t.Controls.Add(FieldLabel(title), 0, row);
		FlowLayoutPanel f = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
		f.Controls.Add(a);
		f.Controls.Add(b);
		if (c != null)
		{
			f.Controls.Add(c);
		}
		t.Controls.Add(f, 1, row);
		t.SetColumnSpan(f, 2);
	}

	private void LoadValues()
	{
		TelegramConfig cfg = TelegramConfig.Load();
		string token = cfg.BotToken;
		List<long> ids = new List<long>(cfg.AllowedChatIds);
		// Carry over a bot set up in the old "Configure Telegram alerts" dialog.
		if (string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(alerts.string_0))
		{
			token = alerts.string_0;
		}
		if (ids.Count == 0 && alerts.long_0 != 0L)
		{
			ids.Add(alerts.long_0);
		}
		txtToken.Text = token;
		txtIds.Text = string.Join(", ", ids);
		chkRemote.Checked = cfg.Enabled || string.IsNullOrEmpty(cfg.BotToken);
		chkConnected.Checked = alerts.bool_3;
		chkDisconnected.Checked = alerts.bool_4;
		chkFreeze.Checked = alerts.bool_5;
		chkEquity.Checked = alerts.bool_6;
		chkFill.Checked = alerts.bool_0;
		chkReject.Checked = alerts.bool_1;
		chkNoResponse.Checked = alerts.bool_2;
		HashSet<string> muted = new HashSet<string>(cfg.MutedSessionAlerts, StringComparer.OrdinalIgnoreCase);
		foreach (Tuple<string, CheckBox, CheckBox> s in sessionChecks)
		{
			s.Item2.Checked = !muted.Contains(s.Item1 + "|price");
			s.Item3.Checked = s.Item3.Enabled && !muted.Contains(s.Item1 + "|trade");
		}
		SetStatus(lblDetect, string.Empty, Muted);
		SetStatus(lblTest, string.Empty, Muted);
		if (token.Length > 0)
		{
			CheckToken();
		}
		else
		{
			SetStatus(lblBot, "No bot yet.", Muted);
		}
	}

	private static void SetStatus(Label l, string text, Color color)
	{
		l.Text = text;
		l.ForeColor = color;
	}

	private string Token => txtToken.Text.Trim();

	// Parses the IDs box; returns null (and shows why) if something is not a number.
	private List<long> ParseIds(bool showErrors)
	{
		List<long> ids = new List<long>();
		foreach (string part in txtIds.Text.Split(new char[] { ',', ';', ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries))
		{
			if (!long.TryParse(part, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long id))
			{
				if (showErrors)
				{
					SetStatus(lblDetect, "✗ '" + part + "' is not a Telegram user ID (numbers only).", Bad);
					txtIds.Focus();
				}
				return null;
			}
			if (!ids.Contains(id))
			{
				ids.Add(id);
			}
		}
		return ids;
	}

	// ------------------------------------------------------------ bot token

	private void BtnCheck_Click(object sender, EventArgs e)
	{
		CheckToken();
	}

	private async void CheckToken()
	{
		string token = Token;
		if (token.Length == 0)
		{
			SetStatus(lblBot, "Paste the bot token first.", Bad);
			return;
		}
		SetStatus(lblBot, "Checking…", Muted);
		btnCheck.Enabled = false;
		try
		{
			string name = await TelegramControl.GetBotNameAsync(token);
			if (!IsDisposed && token == Token)
			{
				SetStatus(lblBot, "✓ Connected to " + name, Good);
			}
		}
		catch (Exception ex)
		{
			if (!IsDisposed && token == Token)
			{
				SetStatus(lblBot, "✗ " + Friendly(ex), Bad);
			}
		}
		finally
		{
			if (!IsDisposed)
			{
				btnCheck.Enabled = true;
			}
		}
	}

	private static string Friendly(Exception ex)
	{
		string m = (ex.InnerException ?? ex).Message;
		if (m.IndexOf("Unauthorized", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("Not Found", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "Telegram does not accept this token. Copy it again from @BotFather.";
		}
		if (ex is HttpRequestException || ex is TaskCanceledException)
		{
			return "Cannot reach Telegram. Check the internet connection.";
		}
		return m;
	}

	// ------------------------------------------------------------ detect my ID

	private async void BtnDetect_Click(object sender, EventArgs e)
	{
		if (detectCts != null)
		{
			StopDetect();
			SetStatus(lblDetect, "Stopped.", Muted);
			return;
		}
		string token = Token;
		if (token.Length == 0)
		{
			SetStatus(lblDetect, "Paste the bot token first.", Bad);
			return;
		}
		detectCts = new CancellationTokenSource();
		btnDetect.Text = "Stop";
		string botName;
		try
		{
			botName = await TelegramControl.GetBotNameAsync(token);
		}
		catch (Exception ex)
		{
			StopDetect();
			SetStatus(lblDetect, "✗ " + Friendly(ex), Bad);
			return;
		}
		SetStatus(lblDetect, "Now open " + botName + " in Telegram and send it any message…", Color.FromArgb(0, 90, 170));
		TelegramControl running = main.Telegram_Current;
		if (running != null && running.IsPolling && running.Token == token)
		{
			// The bot is already listening (only one listener is allowed): ask it.
			detectBot = running;
			detectBot.ChatSeen += Bot_ChatSeen;
			try
			{
				await Task.Delay(TimeSpan.FromMinutes(2.0), detectCts.Token);
				StopDetect();
				SetStatus(lblDetect, "No message received. Press Detect my ID to try again.", Bad);
			}
			catch (TaskCanceledException)
			{
			}
			return;
		}
		try
		{
			Tuple<long, string> who = await TelegramControl.WaitForChatAsync(token, TimeSpan.FromMinutes(2.0), detectCts.Token);
			if (IsDisposed || detectCts == null)
			{
				return;
			}
			StopDetect();
			if (who == null)
			{
				SetStatus(lblDetect, "No message received. Press Detect my ID to try again.", Bad);
			}
			else
			{
				AddDetected(who.Item1, who.Item2);
			}
		}
		catch (Exception ex)
		{
			if (!IsDisposed && detectCts != null)
			{
				StopDetect();
				SetStatus(lblDetect, "✗ " + Friendly(ex), Bad);
			}
		}
	}

	private void Bot_ChatSeen(long chatId, string name)
	{
		try
		{
			BeginInvoke((Action)delegate
			{
				if (detectCts == null)
				{
					return;
				}
				StopDetect();
				AddDetected(chatId, name);
			});
		}
		catch
		{
		}
	}

	private void AddDetected(long id, string name)
	{
		List<long> ids = ParseIds(showErrors: false) ?? new List<long>();
		string who = string.IsNullOrEmpty(name) ? id.ToString(CultureInfo.InvariantCulture) : (name + " (" + id + ")");
		if (ids.Contains(id))
		{
			SetStatus(lblDetect, "✓ " + who + " is already in the list.", Good);
			return;
		}
		ids.Add(id);
		txtIds.Text = string.Join(", ", ids);
		SetStatus(lblDetect, "✓ Added " + who + ". Press Save to apply.", Good);
	}

	private void StopDetect()
	{
		if (detectBot != null)
		{
			detectBot.ChatSeen -= Bot_ChatSeen;
			detectBot = null;
		}
		if (detectCts != null)
		{
			detectCts.Cancel();
			detectCts = null;
		}
		if (!IsDisposed)
		{
			btnDetect.Text = "Detect my ID";
		}
	}

	// ------------------------------------------------------------ test + save

	private async void BtnTest_Click(object sender, EventArgs e)
	{
		string token = Token;
		List<long> ids = ParseIds(showErrors: true);
		if (token.Length == 0 || ids == null || ids.Count == 0)
		{
			SetStatus(lblTest, (token.Length == 0) ? "Paste the bot token first." : "Add a user ID first.", Bad);
			return;
		}
		btnTest.Enabled = false;
		SetStatus(lblTest, "Sending…", Muted);
		List<string> failed = new List<string>();
		using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(15.0) })
		{
			foreach (long id in ids)
			{
				try
				{
					HttpResponseMessage r = await client.PostAsync("https://api.telegram.org/bot" + token + "/sendMessage", new FormUrlEncodedContent(new Dictionary<string, string>
					{
						{ "chat_id", id.ToString(CultureInfo.InvariantCulture) },
						{ "text", "✅ Test message from DAAS by @MelodyTrady — alerts will arrive here." }
					}));
					if (!r.IsSuccessStatusCode)
					{
						failed.Add(id.ToString(CultureInfo.InvariantCulture));
					}
				}
				catch
				{
					failed.Add(id.ToString(CultureInfo.InvariantCulture));
				}
			}
		}
		if (IsDisposed)
		{
			return;
		}
		btnTest.Enabled = true;
		if (failed.Count == 0)
		{
			SetStatus(lblTest, "✓ Sent. Check Telegram.", Good);
		}
		else
		{
			SetStatus(lblTest, "✗ Not delivered to " + string.Join(", ", failed) + " (send /start to the bot first).", Bad);
		}
	}

	private void BtnSave_Click(object sender, EventArgs e)
	{
		List<long> ids = ParseIds(showErrors: true);
		if (ids == null)
		{
			return;
		}
		string token = Token;
		if (chkRemote.Checked && token.Length > 0 && ids.Count == 0)
		{
			SetStatus(lblDetect, "✗ Add at least one user ID, or nobody can use the bot.", Bad);
			txtIds.Focus();
			return;
		}
		try
		{
			TelegramConfig cfg = new TelegramConfig
			{
				Enabled = chkRemote.Checked,
				BotToken = token,
				AllowedChatIds = ids
			};
			// Keep mutes for sessions not currently loaded; replace the ones shown here.
			foreach (string m in TelegramConfig.Load().MutedSessionAlerts)
			{
				if (!sessionChecks.Exists((Tuple<string, CheckBox, CheckBox> s) => m.StartsWith(s.Item1 + "|", StringComparison.OrdinalIgnoreCase)))
				{
					cfg.MutedSessionAlerts.Add(m);
				}
			}
			foreach (Tuple<string, CheckBox, CheckBox> s in sessionChecks)
			{
				if (!s.Item2.Checked)
				{
					cfg.MutedSessionAlerts.Add(s.Item1 + "|price");
				}
				if (s.Item3.Enabled && !s.Item3.Checked)
				{
					cfg.MutedSessionAlerts.Add(s.Item1 + "|trade");
				}
			}
			cfg.Save();
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, "Could not save " + TelegramConfig.FilePath + ":\n" + ex.Message, "Telegram", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		alerts.string_0 = token;
		alerts.long_0 = (ids.Count > 0) ? ids[0] : 0L;
		alerts.bool_3 = chkConnected.Checked;
		alerts.bool_4 = chkDisconnected.Checked;
		alerts.bool_5 = chkFreeze.Checked;
		alerts.bool_6 = chkEquity.Checked;
		alerts.bool_0 = chkFill.Checked;
		alerts.bool_1 = chkReject.Checked;
		alerts.bool_2 = chkNoResponse.Checked;
		StopDetect();
		DialogResult = DialogResult.OK;
	}
}
