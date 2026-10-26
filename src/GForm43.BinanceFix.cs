using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using FXCommonObjects;

// Session window: the Binance FIX tab (built in code like the TradeLocker and DXtrade tabs).
public sealed partial class GForm43
{
	private const string BNType = "BINANCE_FIX";

	private const string BNSymFile = "sym files\\Binance.sym";

	private TabPage bnTab;

	private ComboBox bnServer;

	private NumericUpDown bnPort;

	private CheckBox bnTls;

	private TextBox bnApiKey;

	private TextBox bnPrivateKey;

	private NumericUpDown bnHeartbeat;

	private TextBox bnQuoteFilter;

	private Button bnTest;

	private Button bnFill;

	private TextBox bnResult;

	private List<string[]> bnInstruments = new List<string[]>();

	private void BN_Init()
	{
		bnTab = new TabPage("Binance FIX")
		{
			Padding = new Padding(3),
			UseVisualStyleBackColor = true
		};
		int y = 14;
		bnServer = new ComboBox
		{
			DropDownStyle = ComboBoxStyle.DropDown,
			Text = BinanceFixConnector.LiveServer
		};
		bnServer.Items.Add(BinanceFixConnector.LiveServer);
		bnServer.Items.Add(BinanceFixConnector.TestnetServer);
		BN_Row("Server", bnServer, ref y, "live, or the testnet");
		bnPort = new NumericUpDown
		{
			Minimum = 1m,
			Maximum = 65535m,
			Value = 9000m
		};
		BN_Row("Port", bnPort, ref y, "9000 (FIX)", 80);
		bnTls = new CheckBox
		{
			Checked = true
		};
		BN_Row("TLS", bnTls, ref y, "off only for a local TLS proxy (stunnel)", 20);
		bnApiKey = new TextBox();
		BN_Row("API key", bnApiKey, ref y, "an Ed25519 API key");
		bnPrivateKey = new TextBox
		{
			UseSystemPasswordChar = true
		};
		BN_Row("Private key", bnPrivateKey, ref y, null);
		Button keyFile = new Button
		{
			Text = "Key file...",
			Location = new Point(bnPrivateKey.Right + 6, bnPrivateKey.Top - 1),
			Size = new Size(80, 23)
		};
		keyFile.Click += BN_KeyFileClick;
		bnTab.Controls.Add(keyFile);
		bnTab.Controls.Add(new Label
		{
			Text = "encrypted",
			Location = new Point(keyFile.Right + 6, bnPrivateKey.Top + 3),
			Size = new Size(460 - keyFile.Right - 6, 15),
			ForeColor = SystemColors.GrayText,
			AutoEllipsis = true
		});
		bnHeartbeat = new NumericUpDown
		{
			Minimum = 5m,
			Maximum = 60m,
			Value = 10m
		};
		BN_Row("Heartbeat (s)", bnHeartbeat, ref y, "5-60; a dead link is found in ~2x", 80);
		bnQuoteFilter = new TextBox
		{
			Text = "USDT"
		};
		BN_Row("Quote asset", bnQuoteFilter, ref y, "for 'Add instruments' (empty = all)", 80);
		bnTest = new Button
		{
			Text = "Test login",
			Location = new Point(14, y + 4),
			Size = new Size(110, 25)
		};
		bnTest.Click += BN_TestClick;
		bnFill = new Button
		{
			Text = "Add instruments to symbol list",
			Location = new Point(132, y + 4),
			Size = new Size(200, 25),
			Enabled = false
		};
		bnFill.Click += BN_FillClick;
		bnTab.Controls.Add(bnTest);
		bnTab.Controls.Add(bnFill);
		y += 36;
		bnResult = new TextBox
		{
			Location = new Point(14, y),
			Size = new Size(440, Math.Max(370 - y, 80)),
			Multiline = true,
			ReadOnly = true,
			ScrollBars = ScrollBars.Vertical,
			Text = "Binance spot FIX API, market data session: a price feed only (use it as a strategy's Fast session; orders on it are refused)." + Environment.NewLine + "Key: Binance FIX accepts only Ed25519 API keys with the FIX_API or FIX_API_READ_ONLY permission. Paste the private key file's content (or its base64 line), or load the .pem with 'Key file...'; it is stored encrypted for this Windows user." + Environment.NewLine + "Prices: the book ticker (best bid / ask, real time) of every ticked symbol; symbol names as on Binance (BTCUSDT). Digits must match Binance's tick size: 'Add instruments' fills them in." + Environment.NewLine + "Maintenance: when Binance announces it, a new connection takes over before the old one is closed."
		};
		bnTab.Controls.Add(bnResult);
		comboBox_0.Items.Add(BNType);
		comboBox_1.Items.Add(BNType);
	}

	private void BN_Row(string caption, Control input, ref int y, string hint, int width = 180)
	{
		bnTab.Controls.Add(new Label
		{
			Text = caption,
			Location = new Point(14, y + 3),
			Size = new Size(110, 15)
		});
		input.Location = new Point(130, y);
		input.Size = new Size(width, 21);
		bnTab.Controls.Add(input);
		if (hint != null)
		{
			bnTab.Controls.Add(new Label
			{
				Text = hint,
				Location = new Point(input.Right + 6, y + 3),
				Size = new Size(Math.Max(460 - input.Right - 6, 40), 15),
				ForeColor = SystemColors.GrayText,
				AutoEllipsis = true
			});
		}
		y += 28;
	}

	private bool BN_Selected => (comboBox_0.SelectedItem as string) == BNType;

	// Called by comboBox_0_SelectedIndexChanged. True when Binance FIX is selected (nothing else to do).
	private bool BN_TypeChanged()
	{
		if (bnTab == null)
		{
			return false;
		}
		if (!BN_Selected)
		{
			bnTab.Parent = null;
			return false;
		}
		toolStripMenuItem_3.Visible = false;
		foreach (TabPage page in new TabPage[12] { tabPage_0, tabPage_1, tabPage_2, tabPage_4, tabPage_5, tabPage_6, tabPage_7, tabPage_8, tabPage_9, tabPage_11, tabPage_12, tabPage_13 })
		{
			page.Parent = null;
		}
		bnTab.Parent = tabControl_0;
		comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(BNType);
		comboBox_1.Enabled = false;
		// A new session starts on the designer's default file (mt4.sym): use the Binance list instead. Editing keeps the
		// session's own file (method_3 sets it after this runs).
		if (fxsession_0.QuotesSession == null || !comboBox_11.Text.EndsWith(".sym", StringComparison.OrdinalIgnoreCase))
		{
			comboBox_11.Text = BNSymFile;
			BN_EnsureSymFile();
			method_6(comboBox_11.Text, dataGridView_0, (fxsession_0.QuotesSession as GInterface0)?.SymbolsList);
		}
		return true;
	}

	// A starter symbol file the first time Binance FIX is used: a few large USDT pairs with their tick-size digits.
	private static void BN_EnsureSymFile()
	{
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, BNSymFile);
			if (File.Exists(path))
			{
				return;
			}
			string[][] rows = new string[8][]
			{
				new string[2] { "BTCUSDT", "2" },
				new string[2] { "ETHUSDT", "2" },
				new string[2] { "BNBUSDT", "2" },
				new string[2] { "SOLUSDT", "2" },
				new string[2] { "XRPUSDT", "4" },
				new string[2] { "DOGEUSDT", "5" },
				new string[2] { "ADAUSDT", "4" },
				new string[2] { "LTCUSDT", "2" }
			};
			List<string> lines = new List<string>();
			for (int i = 0; i < rows.Length; i++)
			{
				lines.Add((i + 1) + "," + rows[i][0] + ",0," + rows[i][1]);
			}
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllLines(path, lines);
		}
		catch
		{
		}
	}

	private void BN_ComboTradeChanged()
	{
		if ((comboBox_1.SelectedItem as string) == BNType)
		{
			tabPage_1.Parent = null;
			tabPage_5.Parent = null;
		}
	}

	private BinanceFixConnector BN_FromScreen(BinanceFixConnector c)
	{
		c.Server = bnServer.Text.Trim().Length == 0 ? BinanceFixConnector.LiveServer : bnServer.Text.Trim();
		c.Port = (int)bnPort.Value;
		c.UseTls = bnTls.Checked;
		c.ApiKey = bnApiKey.Text.Trim();
		// Stored in one form (the PEM file's base64 line), whatever was pasted.
		byte[] seed = Ed25519.ParsePrivateKey(bnPrivateKey.Text, out string _);
		c.PrivateKey = (seed != null) ? Ed25519.ToPkcs8Base64(seed) : bnPrivateKey.Text.Trim();
		c.HeartbeatSec = (int)bnHeartbeat.Value;
		return c;
	}

	private bool BN_Validate()
	{
		if (!BN_Selected)
		{
			return true;
		}
		if (bnServer.Text.Trim().Length == 0)
		{
			MessageBox.Show("Binance FIX needs the server (" + BinanceFixConnector.LiveServer + ", or " + BinanceFixConnector.TestnetServer + " for testnet keys).");
			tabControl_0.SelectedTab = bnTab;
			return false;
		}
		if (bnApiKey.Text.Trim().Length == 0)
		{
			MessageBox.Show("Binance FIX needs the API key (an Ed25519 key with the FIX_API or FIX_API_READ_ONLY permission).");
			tabControl_0.SelectedTab = bnTab;
			return false;
		}
		if (Ed25519.ParsePrivateKey(bnPrivateKey.Text, out string why) == null)
		{
			MessageBox.Show("Binance FIX private key: " + why + ".");
			tabControl_0.SelectedTab = bnTab;
			return false;
		}
		return true;
	}

	// From method_2 (OK pressed).
	private void BN_Apply()
	{
		if (comboBox_0.Text != BNType)
		{
			return;
		}
		fxsession_0.quoteConnectionType = SessionType.BINANCE_FIX;
		fxsession_0.tradeConnectionType = SessionType.BINANCE_FIX;
		if (!(fxsession_0.QuotesSession is BinanceFixConnector))
		{
			fxsession_0.QuotesSession = new BinanceFixConnector();
		}
		BinanceFixConnector c = BN_FromScreen((BinanceFixConnector)fxsession_0.QuotesSession);
		c.SymbolsFilePath = comboBox_11.Text;
		c.SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
		fxsession_0.TradeSession = fxsession_0.QuotesSession;
	}

	// From method_3 (editing an existing session).
	private void BN_Load()
	{
		if (!(fxsession_0.QuotesSession is BinanceFixConnector c))
		{
			return;
		}
		bnTab.Parent = tabControl_0;
		comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(BNType);
		comboBox_1.Enabled = false;
		bnServer.Text = c.Server;
		bnPort.Value = Math.Min(Math.Max(c.Port, 1), 65535);
		bnTls.Checked = c.UseTls;
		bnApiKey.Text = c.ApiKey;
		bnPrivateKey.Text = c.PrivateKey;
		bnHeartbeat.Value = Math.Min(Math.Max(c.HeartbeatSec, 5), 60);
		if (c.IsConnected)
		{
			bnResult.Text = "Connected: " + c.SessionInfo + Environment.NewLine + bnResult.Text;
		}
	}

	private void BN_KeyFileClick(object sender, EventArgs e)
	{
		using (OpenFileDialog dlg = new OpenFileDialog
		{
			Title = "Ed25519 private key (the file you did NOT upload to Binance)",
			Filter = "Key files (*.pem;*.key;*.txt)|*.pem;*.key;*.txt|All files (*.*)|*.*"
		})
		{
			if (dlg.ShowDialog(this) != DialogResult.OK)
			{
				return;
			}
			string text;
			try
			{
				FileInfo info = new FileInfo(dlg.FileName);
				if (info.Length > 64 * 1024)
				{
					bnResult.Text = "That file is too large to be a key file.";
					return;
				}
				text = File.ReadAllText(dlg.FileName);
			}
			catch (Exception ex)
			{
				bnResult.Text = "Cannot read the key file: " + ex.Message;
				return;
			}
			byte[] seed = Ed25519.ParsePrivateKey(text, out string why);
			if (seed == null)
			{
				bnResult.Text = "Not used: " + why + ".";
				return;
			}
			bnPrivateKey.Text = Ed25519.ToPkcs8Base64(seed);
			bnResult.Text = "Private key loaded (it is saved with the session, encrypted). Its public key, which must be the one registered with the API key at Binance:" + Environment.NewLine + Ed25519.PublicKeyPemBody(seed);
		}
	}

	private void BN_TestClick(object sender, EventArgs e)
	{
		bool keyOk = Ed25519.ParsePrivateKey(bnPrivateKey.Text, out string why) != null;
		if (bnApiKey.Text.Trim().Length == 0 || !keyOk)
		{
			bnResult.Text = "Fill in the API key and the private key first." + ((!keyOk && bnPrivateKey.Text.Trim().Length > 0) ? (" Private key: " + why + ".") : string.Empty);
			return;
		}
		BinanceFixConnector probe = BN_FromScreen(new BinanceFixConnector());
		bnTest.Enabled = false;
		bnFill.Enabled = false;
		bnResult.Text = "Logging on to " + probe.Server + ":" + probe.Port + " ...";
		Task.Run(delegate
		{
			string text;
			List<string[]> instruments = new List<string[]>();
			try
			{
				text = probe.Probe(out instruments);
			}
			catch (Exception ex)
			{
				text = "Failed: " + ex.Message;
			}
			try
			{
				BeginInvoke((Action)delegate
				{
					bnInstruments = instruments ?? new List<string[]>();
					bnResult.Text = text;
					bnTest.Enabled = true;
					bnFill.Enabled = bnInstruments.Count > 0;
				});
			}
			catch
			{
			}
		});
	}

	// Adds Binance's instruments with the chosen quote asset to the Symbols tab, unticked: tick the ones to price.
	private void BN_FillClick(object sender, EventArgs e)
	{
		string quote = bnQuoteFilter.Text.Trim();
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
		int unknownDigits = 0;
		List<string> mismatched = new List<string>();
		Dictionary<string, int> digitsByName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (string[] inst in bnInstruments)
		{
			if (int.TryParse(inst[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int d) && d >= 0)
			{
				digitsByName[inst[0]] = d;
			}
		}
		// Rows already in the list are left as they are; only digits that differ from Binance's tick size are named.
		for (int i = 0; i < dataGridView_0.RowCount; i++)
		{
			string name = dataGridView_0.Rows[i].Cells[2].Value?.ToString();
			string current = dataGridView_0.Rows[i].Cells[3].Value?.ToString();
			if (name != null && digitsByName.TryGetValue(BinanceFixConnector.BinanceName(name), out int d) && current != d.ToString(CultureInfo.InvariantCulture))
			{
				mismatched.Add(name + " " + current + " (Binance " + d + ")");
			}
		}
		foreach (string[] inst in bnInstruments.OrderBy(x => x[0], StringComparer.Ordinal))
		{
			if (have.Contains(inst[0]) || (quote.Length > 0 && !string.Equals(inst[1], quote, StringComparison.OrdinalIgnoreCase)))
			{
				continue;
			}
			if (!digitsByName.TryGetValue(inst[0], out int digits))
			{
				digits = 8;
				unknownDigits++;
			}
			int index = dataGridView_0.Rows.Add();
			dataGridView_0.Rows[index].Cells[0].Value = false;
			dataGridView_0.Rows[index].Cells[1].Value = (++maxId).ToString(CultureInfo.InvariantCulture);
			dataGridView_0.Rows[index].Cells[2].Value = inst[0];
			dataGridView_0.Rows[index].Cells[3].Value = digits.ToString(CultureInfo.InvariantCulture);
			have.Add(inst[0]);
			added++;
		}
		bnResult.Text = added + " instruments" + (quote.Length > 0 ? (" quoted in " + quote) : string.Empty) + " added to the Symbols tab (unticked" + (unknownDigits > 0 ? (", " + unknownDigits + " without a tick size got 8 digits: check them") : string.Empty) + "). Tick only what you need: every ticked symbol is one Binance stream (at most 1000 per connection)." + (mismatched.Count > 0 ? (Environment.NewLine + "Rows already in the list with other Digits than Binance's tick size (not changed): " + string.Join(", ", mismatched.Take(20)) + (mismatched.Count > 20 ? ", ..." : string.Empty)) : string.Empty) + Environment.NewLine + Environment.NewLine + bnResult.Text;
	}
}
