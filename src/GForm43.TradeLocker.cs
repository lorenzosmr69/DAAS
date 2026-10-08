using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using FXCommonObjects;

// Session window: the TradeLocker tab (built in code; the designer part of this form is decompiled).
public sealed partial class GForm43
{
	private const string TLType = "TRADELOCKER";

	private const string TLSymFile = "sym files\\TradeLocker.sym";

	private TabPage tlTab;

	private ComboBox tlEnv;

	private TextBox tlEmail;

	private TextBox tlPassword;

	private TextBox tlServer;

	private TextBox tlAccount;

	private TextBox tlDevKey;

	private NumericUpDown tlInterval;

	private ComboBox tlFeed;

	private Button tlTest;

	private Button tlFill;

	private TextBox tlResult;

	private List<string[]> tlInstruments = new List<string[]>();

	private void TL_Init()
	{
		tlTab = new TabPage("TradeLocker")
		{
			Padding = new Padding(3),
			UseVisualStyleBackColor = true
		};
		int y = 14;
		tlEnv = new ComboBox
		{
			DropDownStyle = ComboBoxStyle.DropDown
		};
		tlEnv.Items.AddRange(new object[2] { "demo", "live" });
		tlEnv.Text = "demo";
		TL_Row("Environment", tlEnv, ref y, "demo, live, or an API URL");
		tlEmail = new TextBox();
		TL_Row("Email", tlEmail, ref y, null);
		tlPassword = new TextBox
		{
			UseSystemPasswordChar = true
		};
		TL_Row("Password", tlPassword, ref y, "stored encrypted");
		tlServer = new TextBox();
		TL_Row("Server", tlServer, ref y, "as on the login page");
		tlAccount = new TextBox();
		TL_Row("Account", tlAccount, ref y, "id or #; empty = first");
		tlDevKey = new TextBox();
		TL_Row("Developer API key", tlDevKey, ref y, "optional");
		tlInterval = new NumericUpDown
		{
			Minimum = 0m,
			Maximum = 10000m,
			Increment = 50m,
			Width = 80
		};
		TL_Row("Min ms per symbol", tlInterval, ref y, "polling only; 0 = as fast as allowed");
		tlFeed = new ComboBox
		{
			DropDownStyle = ComboBoxStyle.DropDown
		};
		tlFeed.Items.AddRange(new object[2] { "stream", "polling" });
		tlFeed.Text = "stream";
		TL_Row("Prices", tlFeed, ref y, "stream = live push, or a wss:// URL");
		tlTest = new Button
		{
			Text = "Test login",
			Location = new Point(14, y + 4),
			Size = new Size(110, 25)
		};
		tlTest.Click += TL_TestClick;
		tlFill = new Button
		{
			Text = "Add instruments to symbol list",
			Location = new Point(132, y + 4),
			Size = new Size(200, 25),
			Enabled = false
		};
		tlFill.Click += TL_FillClick;
		tlTab.Controls.Add(tlTest);
		tlTab.Controls.Add(tlFill);
		y += 36;
		tlResult = new TextBox
		{
			Location = new Point(14, y),
			Size = new Size(440, 370 - y),
			Multiline = true,
			ReadOnly = true,
			ScrollBars = ScrollBars.Vertical,
			Text = "Prices: 'stream' uses the live price feed of the TradeLocker web terminal (every tick, no rate limit); symbols it cannot serve are polled. 'polling' asks the REST API, which TradeLocker limits to a few requests per second for the whole session: tick only the symbols you trade on the Symbols tab." + System.Environment.NewLine + "Orders: market IOC. Closing: by position. Stop loss / take profit are sent with the order when the strategy sets them."
		};
		tlTab.Controls.Add(tlResult);
		comboBox_0.Items.Add(TLType);
		comboBox_1.Items.Add(TLType);
	}

	private void TL_Row(string caption, Control input, ref int y, string hint)
	{
		tlTab.Controls.Add(new Label
		{
			Text = caption,
			Location = new Point(14, y + 3),
			Size = new Size(110, 15)
		});
		input.Location = new Point(130, y);
		if (!(input is NumericUpDown))
		{
			input.Size = new Size(180, 21);
		}
		tlTab.Controls.Add(input);
		if (hint != null)
		{
			tlTab.Controls.Add(new Label
			{
				Text = hint,
				Location = new Point(input.Right + 6, y + 3),
				Size = new Size(460 - input.Right - 6, 15),
				ForeColor = SystemColors.GrayText,
				AutoEllipsis = true
			});
		}
		y += 28;
	}

	private bool TL_Selected => (comboBox_0.SelectedItem as string) == TLType;

	// Called first by comboBox_0_SelectedIndexChanged. True when TradeLocker is selected (nothing else to do).
	private bool TL_TypeChanged()
	{
		if (tlTab == null)
		{
			return false;
		}
		if (!TL_Selected)
		{
			tlTab.Parent = null;
			return false;
		}
		toolStripMenuItem_3.Visible = false;
		foreach (TabPage page in new TabPage[12] { tabPage_0, tabPage_1, tabPage_2, tabPage_4, tabPage_5, tabPage_6, tabPage_7, tabPage_8, tabPage_9, tabPage_11, tabPage_12, tabPage_13 })
		{
			page.Parent = null;
		}
		tlTab.Parent = tabControl_0;
		comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(TLType);
		comboBox_1.Enabled = false;
		// A new session starts on the designer's default file (mt4.sym): use the TradeLocker list
		// instead. Editing keeps the session's own file (method_3 sets it after this runs).
		if (fxsession_0.QuotesSession == null || !comboBox_11.Text.EndsWith(".sym", StringComparison.OrdinalIgnoreCase))
		{
			comboBox_11.Text = TLSymFile;
			TL_EnsureSymFile();
			method_6(comboBox_11.Text, dataGridView_0, (fxsession_0.QuotesSession as GInterface0)?.SymbolsList);
		}
		return true;
	}

	// A starter symbol file next to the others the first time TradeLocker is used.
	private static void TL_EnsureSymFile()
	{
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, TLSymFile);
			if (File.Exists(path))
			{
				return;
			}
			string[] names = new string[16] { "EURUSD", "GBPUSD", "USDJPY", "USDCHF", "USDCAD", "AUDUSD", "NZDUSD", "EURGBP", "EURJPY", "GBPJPY", "EURCHF", "AUDJPY", "XAUUSD", "XAGUSD", "US30", "NAS100" };
			List<string> lines = new List<string>();
			for (int i = 0; i < names.Length; i++)
			{
				lines.Add((i + 1) + "," + names[i] + ",0," + TL_GuessDigits(names[i], "FOREX"));
			}
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllLines(path, lines);
		}
		catch
		{
		}
	}

	private static int TL_GuessDigits(string name, string type)
	{
		string n = (name ?? string.Empty).ToUpperInvariant();
		if (n.StartsWith("XAU", StringComparison.Ordinal))
		{
			return 2;
		}
		if (n.StartsWith("XAG", StringComparison.Ordinal) || n.Contains("JPY"))
		{
			return 3;
		}
		if ((type ?? string.Empty).Equals("FOREX", StringComparison.OrdinalIgnoreCase) || (n.Length == 6 && n.All(char.IsLetter)))
		{
			return 5;
		}
		return 2;
	}

	private void TL_ComboTradeChanged()
	{
		if ((comboBox_1.SelectedItem as string) == TLType)
		{
			tabPage_1.Parent = null;
			tabPage_5.Parent = null;
		}
	}

	private TradeLockerConnector TL_FromScreen(TradeLockerConnector c)
	{
		c.Environment = tlEnv.Text.Trim().Length == 0 ? "demo" : tlEnv.Text.Trim();
		c.Email = tlEmail.Text.Trim();
		c.Password = tlPassword.Text;
		c.Server = tlServer.Text.Trim();
		c.Account = tlAccount.Text.Trim();
		c.DeveloperKey = tlDevKey.Text.Trim();
		c.QuoteIntervalMs = (int)tlInterval.Value;
		c.QuoteFeed = tlFeed.Text.Trim().Length == 0 ? "stream" : tlFeed.Text.Trim();
		return c;
	}

	private bool TL_Validate()
	{
		if (!TL_Selected)
		{
			return true;
		}
		if (tlEmail.Text.Trim().Length == 0 || tlPassword.Text.Length == 0 || tlServer.Text.Trim().Length == 0)
		{
			MessageBox.Show("TradeLocker needs the email, password and server you log in with.");
			tabControl_0.SelectedTab = tlTab;
			return false;
		}
		return true;
	}

	// From method_2 (OK pressed).
	private void TL_Apply()
	{
		if (comboBox_0.Text != TLType)
		{
			return;
		}
		fxsession_0.quoteConnectionType = SessionType.TRADELOCKER;
		fxsession_0.tradeConnectionType = SessionType.TRADELOCKER;
		if (!(fxsession_0.QuotesSession is TradeLockerConnector))
		{
			fxsession_0.QuotesSession = new TradeLockerConnector();
		}
		TradeLockerConnector c = TL_FromScreen((TradeLockerConnector)fxsession_0.QuotesSession);
		c.SymbolsFilePath = comboBox_11.Text;
		c.SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
		fxsession_0.TradeSession = fxsession_0.QuotesSession;
	}

	// From method_3 (editing an existing session).
	private void TL_Load()
	{
		if (!(fxsession_0.QuotesSession is TradeLockerConnector c))
		{
			return;
		}
		tlTab.Parent = tabControl_0;
		comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(TLType);
		comboBox_1.Enabled = false;
		tlEnv.Text = c.Environment;
		tlEmail.Text = c.Email;
		tlPassword.Text = c.Password;
		tlServer.Text = c.Server;
		tlAccount.Text = c.Account;
		tlDevKey.Text = c.DeveloperKey;
		tlInterval.Value = Math.Max(tlInterval.Minimum, Math.Min(tlInterval.Maximum, c.QuoteIntervalMs));
		tlFeed.Text = string.IsNullOrWhiteSpace(c.QuoteFeed) ? "stream" : c.QuoteFeed;
		if (c.Status == ConnectionStatus.CONNECTED)
		{
			tlResult.Text = "Connected: account #" + c.AccNumText + " (" + c.AccountName + ", " + c.AccountCurrency + "), balance " + c.GetBalance().ToString("0.00", CultureInfo.InvariantCulture) + ", prices: " + c.QuoteSourceText + System.Environment.NewLine + tlResult.Text;
		}
	}

	private void TL_TestClick(object sender, EventArgs e)
	{
		if (tlEmail.Text.Trim().Length == 0 || tlPassword.Text.Length == 0 || tlServer.Text.Trim().Length == 0)
		{
			tlResult.Text = "Fill in email, password and server first.";
			return;
		}
		TradeLockerConnector probe = TL_FromScreen(new TradeLockerConnector());
		tlTest.Enabled = false;
		tlFill.Enabled = false;
		tlResult.Text = "Logging in to " + probe.BaseUrl + " ...";
		Task.Run(delegate
		{
			string text;
			List<string[]> instruments = new List<string[]>();
			try
			{
				string summary = probe.Probe(out List<TradeLockerConnector.TlAccount> accounts, out instruments);
				text = summary + System.Environment.NewLine + System.Environment.NewLine + "Accounts on this login:" + System.Environment.NewLine + string.Join(System.Environment.NewLine, accounts.Select(a => "  " + a.ToString()));
			}
			catch (Exception ex)
			{
				text = "Failed: " + ex.Message;
			}
			try
			{
				BeginInvoke((Action)delegate
				{
					tlInstruments = instruments;
					tlResult.Text = text;
					tlTest.Enabled = true;
					tlFill.Enabled = instruments.Count > 0;
				});
			}
			catch
			{
			}
		});
	}

	// Adds the account's instruments (not stocks) to the Symbols tab, unticked: tick the ones to trade.
	private void TL_FillClick(object sender, EventArgs e)
	{
		HashSet<string> have = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		int maxId = 0;
		for (int i = 0; i < dataGridView_0.RowCount; i++)
		{
			object name = dataGridView_0.Rows[i].Cells[2].Value;
			if (name != null)
			{
				have.Add(name.ToString());
			}
			if (int.TryParse(dataGridView_0.Rows[i].Cells[1].Value?.ToString(), out int id))
			{
				maxId = Math.Max(maxId, id);
			}
		}
		int added = 0;
		foreach (string[] inst in tlInstruments.OrderBy(x => x[0], StringComparer.OrdinalIgnoreCase))
		{
			string type = inst[1] ?? string.Empty;
			if (have.Contains(inst[0]) || type.IndexOf("EQUIT", StringComparison.OrdinalIgnoreCase) >= 0 || type.IndexOf("STOCK", StringComparison.OrdinalIgnoreCase) >= 0 || type.IndexOf("ETF", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				continue;
			}
			int index = dataGridView_0.Rows.Add();
			dataGridView_0.Rows[index].Cells[0].Value = false;
			dataGridView_0.Rows[index].Cells[1].Value = (++maxId).ToString(CultureInfo.InvariantCulture);
			dataGridView_0.Rows[index].Cells[2].Value = inst[0];
			dataGridView_0.Rows[index].Cells[3].Value = TL_GuessDigits(inst[0], type).ToString(CultureInfo.InvariantCulture);
			have.Add(inst[0]);
			added++;
		}
		tlResult.Text = added + " instruments added to the Symbols tab (unticked, digits guessed: check them). Tick only what you trade." + System.Environment.NewLine + System.Environment.NewLine + tlResult.Text;
	}
}
