using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using FXCommonObjects;

// Session window: the DXtrade tab (built in code like the TradeLocker tab; the designer part of this form is decompiled).
public sealed partial class GForm43
{
	private const string DXType = "DXTRADE";

	private const string DXSymFile = "sym files\\DXtrade.sym";

	private TabPage dxTab;

	private TextBox dxUrl;

	private TextBox dxDomain;

	private TextBox dxUser;

	private TextBox dxPassword;

	private CheckBox dxFast;

	private Button dxTest;

	private Button dxFill;

	private TextBox dxResult;

	private List<string[]> dxInstruments = new List<string[]>();

	private void DX_Init()
	{
		dxTab = new TabPage("DXtrade")
		{
			Padding = new Padding(3),
			UseVisualStyleBackColor = true
		};
		int y = 14;
		dxUrl = new TextBox();
		DX_Row("Platform URL", dxUrl, ref y, "https://dx.broker.com");
		dxDomain = new TextBox
		{
			Text = "default"
		};
		DX_Row("Domain", dxDomain, ref y, "almost always 'default'");
		dxUser = new TextBox();
		DX_Row("Username", dxUser, ref y, null);
		dxPassword = new TextBox
		{
			UseSystemPasswordChar = true
		};
		DX_Row("Password", dxPassword, ref y, "stored encrypted");
		dxFast = new CheckBox
		{
			Checked = true
		};
		DX_Row("Fast quotes", dxFast, ref y, "chart channel ~300 ms; off = ~750 ms");
		dxTest = new Button
		{
			Text = "Test login",
			Location = new Point(14, y + 4),
			Size = new Size(110, 25)
		};
		dxTest.Click += DX_TestClick;
		dxFill = new Button
		{
			Text = "Add instruments to symbol list",
			Location = new Point(132, y + 4),
			Size = new Size(200, 25),
			Enabled = false
		};
		dxFill.Click += DX_FillClick;
		dxTab.Controls.Add(dxTest);
		dxTab.Controls.Add(dxFill);
		y += 36;
		dxResult = new TextBox
		{
			Location = new Point(14, y),
			Size = new Size(440, 370 - y),
			Multiline = true,
			ReadOnly = true,
			ScrollBars = ScrollBars.Vertical,
			Text = "Login: the platform address, domain, username and password of the DXtrade web platform. Prices and order results come over its websocket." + System.Environment.NewLine + "Fast quotes: prices from the chart channel (about every 300 ms). Off: the normal quote channel (batches about every 750 ms)." + System.Environment.NewLine + "Orders: market orders only, quantity in lots. No partial close and no broker stop loss / take profit: DAAS hidden SL/TP work. Balance and equity are not shown yet. An order is never resent: if DXtrade does not answer, its outcome is looked up on the websocket, and after 90 s it is reported as 'check at the broker'." + System.Environment.NewLine + "Tested only against a mock server so far: try it on a demo account first."
		};
		dxTab.Controls.Add(dxResult);
		comboBox_0.Items.Add(DXType);
		comboBox_1.Items.Add(DXType);
	}

	private void DX_Row(string caption, Control input, ref int y, string hint)
	{
		dxTab.Controls.Add(new Label
		{
			Text = caption,
			Location = new Point(14, y + 3),
			Size = new Size(110, 15)
		});
		input.Location = new Point(130, y);
		input.Size = new Size(180, 21);
		dxTab.Controls.Add(input);
		if (hint != null)
		{
			dxTab.Controls.Add(new Label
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

	private bool DX_Selected => (comboBox_0.SelectedItem as string) == DXType;

	// Called by comboBox_0_SelectedIndexChanged after TL_TypeChanged. True when DXtrade is selected (nothing else to do).
	private bool DX_TypeChanged()
	{
		if (dxTab == null)
		{
			return false;
		}
		if (!DX_Selected)
		{
			dxTab.Parent = null;
			return false;
		}
		toolStripMenuItem_3.Visible = false;
		foreach (TabPage page in new TabPage[12] { tabPage_0, tabPage_1, tabPage_2, tabPage_4, tabPage_5, tabPage_6, tabPage_7, tabPage_8, tabPage_9, tabPage_11, tabPage_12, tabPage_13 })
		{
			page.Parent = null;
		}
		dxTab.Parent = tabControl_0;
		comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(DXType);
		comboBox_1.Enabled = false;
		// A new session starts on the designer's default file (mt4.sym): use the DXtrade list
		// instead. Editing keeps the session's own file (method_3 sets it after this runs).
		if (fxsession_0.QuotesSession == null || !comboBox_11.Text.EndsWith(".sym", StringComparison.OrdinalIgnoreCase))
		{
			comboBox_11.Text = DXSymFile;
			DX_EnsureSymFile();
			method_6(comboBox_11.Text, dataGridView_0, (fxsession_0.QuotesSession as GInterface0)?.SymbolsList);
		}
		return true;
	}

	// A starter symbol file next to the others the first time DXtrade is used (same list as TradeLocker's).
	private static void DX_EnsureSymFile()
	{
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DXSymFile);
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

	private void DX_ComboTradeChanged()
	{
		if ((comboBox_1.SelectedItem as string) == DXType)
		{
			tabPage_1.Parent = null;
			tabPage_5.Parent = null;
		}
	}

	private DXtradeConnector DX_FromScreen(DXtradeConnector c)
	{
		c.PlatformUrl = dxUrl.Text.Trim();
		c.Domain = dxDomain.Text.Trim().Length == 0 ? "default" : dxDomain.Text.Trim();
		c.Username = dxUser.Text.Trim();
		c.Password = dxPassword.Text;
		c.FastQuotes = dxFast.Checked;
		return c;
	}

	private static bool DX_UrlOk(string url)
	{
		return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
	}

	private bool DX_Validate()
	{
		if (!DX_Selected)
		{
			return true;
		}
		if (!DX_UrlOk(dxUrl.Text.Trim()))
		{
			MessageBox.Show("DXtrade needs the platform address, starting with http:// or https:// (for example https://dx.broker.com).");
			tabControl_0.SelectedTab = dxTab;
			return false;
		}
		if (dxUser.Text.Trim().Length == 0 || dxPassword.Text.Length == 0)
		{
			MessageBox.Show("DXtrade needs the username and password you log in with.");
			tabControl_0.SelectedTab = dxTab;
			return false;
		}
		return true;
	}

	// From method_2 (OK pressed).
	private void DX_Apply()
	{
		if (comboBox_0.Text != DXType)
		{
			return;
		}
		fxsession_0.quoteConnectionType = SessionType.DXTRADE;
		fxsession_0.tradeConnectionType = SessionType.DXTRADE;
		// Exact type: a Pepperstone session is a DXtradeConnector too, and is replaced when the type is changed to DXTRADE.
		if (fxsession_0.QuotesSession == null || fxsession_0.QuotesSession.GetType() != typeof(DXtradeConnector))
		{
			fxsession_0.QuotesSession = new DXtradeConnector();
		}
		DXtradeConnector c = DX_FromScreen((DXtradeConnector)fxsession_0.QuotesSession);
		c.SymbolsFilePath = comboBox_11.Text;
		c.SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
		fxsession_0.TradeSession = fxsession_0.QuotesSession;
	}

	// From method_3 (editing an existing session).
	private void DX_Load()
	{
		if (!(fxsession_0.QuotesSession is DXtradeConnector c) || c is PepperstoneConnector)
		{
			return;
		}
		dxTab.Parent = tabControl_0;
		comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(DXType);
		comboBox_1.Enabled = false;
		dxUrl.Text = c.PlatformUrl;
		dxDomain.Text = string.IsNullOrWhiteSpace(c.Domain) ? "default" : c.Domain;
		dxUser.Text = c.Username;
		dxPassword.Text = c.Password;
		dxFast.Checked = c.FastQuotes;
		if (c.IsConnected)
		{
			dxResult.Text = "Connected: account " + c.AccountName + " (" + c.AccountCurrency + "), prices: " + c.QuoteSourceText + System.Environment.NewLine + dxResult.Text;
		}
	}

	private void DX_TestClick(object sender, EventArgs e)
	{
		if (!DX_UrlOk(dxUrl.Text.Trim()) || dxUser.Text.Trim().Length == 0 || dxPassword.Text.Length == 0)
		{
			dxResult.Text = "Fill in the platform URL (http:// or https://), username and password first.";
			return;
		}
		DXtradeConnector probe = DX_FromScreen(new DXtradeConnector());
		dxTest.Enabled = false;
		dxFill.Enabled = false;
		dxResult.Text = "Logging in to " + probe.BaseUrl + " ...";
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
					dxInstruments = instruments ?? new List<string[]>();
					dxResult.Text = text;
					dxTest.Enabled = true;
					dxFill.Enabled = dxInstruments.Count > 0;
				});
			}
			catch
			{
			}
		});
	}

	// Adds the account's instruments (not stocks) to the Symbols tab, unticked: tick the ones to trade.
	private void DX_FillClick(object sender, EventArgs e)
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
		int guessed = 0;
		foreach (string[] inst in dxInstruments.OrderBy(x => x[0], StringComparer.OrdinalIgnoreCase))
		{
			string type = inst.Length > 1 ? (inst[1] ?? string.Empty) : string.Empty;
			if (have.Contains(inst[0]) || type.IndexOf("EQUIT", StringComparison.OrdinalIgnoreCase) >= 0 || type.IndexOf("STOCK", StringComparison.OrdinalIgnoreCase) >= 0 || type.IndexOf("ETF", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				continue;
			}
			int digits;
			if (inst.Length < 3 || !int.TryParse(inst[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out digits) || digits < 0)
			{
				digits = TL_GuessDigits(inst[0], type);
				guessed++;
			}
			int index = dataGridView_0.Rows.Add();
			dataGridView_0.Rows[index].Cells[0].Value = false;
			dataGridView_0.Rows[index].Cells[1].Value = (++maxId).ToString(CultureInfo.InvariantCulture);
			dataGridView_0.Rows[index].Cells[2].Value = inst[0];
			dataGridView_0.Rows[index].Cells[3].Value = digits.ToString(CultureInfo.InvariantCulture);
			have.Add(inst[0]);
			added++;
		}
		dxResult.Text = added + " instruments added to the Symbols tab (unticked" + (guessed > 0 ? (", digits of " + guessed + " guessed: check them") : string.Empty) + "). Tick only what you trade." + System.Environment.NewLine + System.Environment.NewLine + dxResult.Text;
	}
}
