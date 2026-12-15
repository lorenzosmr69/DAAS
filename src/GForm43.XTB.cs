using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using FXCommonObjects;

// Session window: the XTB tab (built in code like the DXtrade tab).
public sealed partial class GForm43
{
	private const string XTType = "XTB";

	private const string XTSymFile = "sym files\\XTB.sym";

	private TabPage xtTab;

	private TextBox xtUser;

	private TextBox xtAccount;

	private TextBox xtServer;

	private Button xtTest;

	private TextBox xtResult;

	private void XT_Init()
	{
		xtTab = new TabPage("XTB")
		{
			Padding = new Padding(3),
			UseVisualStyleBackColor = true
		};
		int y = 14;
		xtUser = new TextBox();
		XT_Row("Login (email)", xtUser, ref y, "as on xstation5.xtb.com");
		xtAccount = new TextBox();
		XT_Row("Account number", xtAccount, ref y, "under the balance in xStation, e.g. 23731368");
		xtServer = new TextBox
		{
			Text = "XS-demo1"
		};
		XT_Row("Server", xtServer, ref y, "XS-demo1 for demo accounts");
		xtTest = new Button
		{
			Text = "Test login",
			Location = new Point(14, y + 4),
			Size = new Size(110, 25)
		};
		xtTest.Click += XT_TestClick;
		xtTab.Controls.Add(xtTest);
		y += 36;
		xtResult = new TextBox
		{
			Location = new Point(14, y),
			Size = new Size(440, 370 - y),
			Multiline = true,
			ReadOnly = true,
			ScrollBars = ScrollBars.Vertical,
			Text = "Trades through the xStation5 web platform in a Chrome window that DAAS opens (XTB has no public API since March 2025): XTB can change it without notice, and automated trading is not in XTB's terms. Try it on a demo account first." + System.Environment.NewLine + "LOGIN BY HAND: XTB's firewall refuses logins typed by a program, so DAAS types nothing. At connect (and when the session has expired) the Chrome window comes up on the xStation login: log in yourself, DAAS waits up to 10 minutes and then minimizes it. If XTB's firewall refuses a login, DAAS stops and does not retry on its own." + System.Environment.NewLine + "Symbols: the names in the Symbols tab are looked up on XTB (XAUUSD = GOLD, BTCUSD = BITCOIN, ETHUSD = ETHEREUM, NAS100 = US100, GER40 = DE40 also work). Test login lists what was found." + System.Environment.NewLine + "Orders: market orders only, sizes on XTB's lot step. No partial close, no broker SL/TP (DAAS hidden SL/TP work), no two-factor login. When XTB says the market is closed (or close only), orders are refused here without being sent, as MARKET_CLOSED. An order is never resent: if XTB does not answer, it is looked for in the open positions, and after 90 s it is reported as 'check at the broker'."
		};
		xtTab.Controls.Add(xtResult);
		comboBox_0.Items.Add(XTType);
		comboBox_1.Items.Add(XTType);
	}

	private void XT_Row(string caption, Control input, ref int y, string hint)
	{
		xtTab.Controls.Add(new Label
		{
			Text = caption,
			Location = new Point(14, y + 3),
			Size = new Size(110, 15)
		});
		input.Location = new Point(130, y);
		input.Size = new Size(180, 21);
		xtTab.Controls.Add(input);
		if (hint != null)
		{
			xtTab.Controls.Add(new Label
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

	private bool XT_Selected => (comboBox_0.SelectedItem as string) == XTType;

	// Called by comboBox_0_SelectedIndexChanged. True when XTB is selected (nothing else to do).
	private bool XT_TypeChanged()
	{
		if (xtTab == null)
		{
			return false;
		}
		if (!XT_Selected)
		{
			xtTab.Parent = null;
			return false;
		}
		toolStripMenuItem_3.Visible = false;
		foreach (TabPage page in new TabPage[12] { tabPage_0, tabPage_1, tabPage_2, tabPage_4, tabPage_5, tabPage_6, tabPage_7, tabPage_8, tabPage_9, tabPage_11, tabPage_12, tabPage_13 })
		{
			page.Parent = null;
		}
		xtTab.Parent = tabControl_0;
		comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(XTType);
		comboBox_1.Enabled = false;
		if (fxsession_0.QuotesSession == null || !comboBox_11.Text.EndsWith(".sym", StringComparison.OrdinalIgnoreCase))
		{
			comboBox_11.Text = XTSymFile;
			XT_EnsureSymFile();
			method_6(comboBox_11.Text, dataGridView_0, (fxsession_0.QuotesSession as GInterface0)?.SymbolsList);
		}
		return true;
	}

	// A starter symbol file the first time XTB is used (digits as XTB quotes them; the log warns if one is off).
	private static void XT_EnsureSymFile()
	{
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, XTSymFile);
			if (File.Exists(path))
			{
				return;
			}
			string[] lines = new string[6] { "1,US30,0,1", "2,US100,0,1", "3,DE40,0,1", "4,XAUUSD,0,2", "5,BTCUSD,0,1", "6,ETHUSD,0,2" };
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllLines(path, lines);
		}
		catch
		{
		}
	}

	private void XT_ComboTradeChanged()
	{
		if ((comboBox_1.SelectedItem as string) == XTType)
		{
			tabPage_1.Parent = null;
			tabPage_5.Parent = null;
		}
	}

	private XtbConnector XT_FromScreen(XtbConnector c)
	{
		c.Username = xtUser.Text.Trim();
		c.AccountNumber = xtAccount.Text.Trim();
		c.Server = xtServer.Text.Trim().Length == 0 ? "XS-demo1" : xtServer.Text.Trim();
		return c;
	}

	private bool XT_Validate()
	{
		if (!XT_Selected)
		{
			return true;
		}
		if (xtUser.Text.Trim().Length == 0)
		{
			MessageBox.Show("XTB needs the login (email) of xStation5 (it names the Chrome profile; you type the password yourself in Chrome).");
			tabControl_0.SelectedTab = xtTab;
			return false;
		}
		if (!long.TryParse(xtAccount.Text.Trim(), out long n) || n <= 0)
		{
			MessageBox.Show("XTB needs the account number (shown under the balance in xStation5).");
			tabControl_0.SelectedTab = xtTab;
			return false;
		}
		return true;
	}

	// From method_2 (OK pressed).
	private void XT_Apply()
	{
		if (comboBox_0.Text != XTType)
		{
			return;
		}
		fxsession_0.quoteConnectionType = SessionType.XTB;
		fxsession_0.tradeConnectionType = SessionType.XTB;
		if (!(fxsession_0.QuotesSession is XtbConnector))
		{
			fxsession_0.QuotesSession = new XtbConnector();
		}
		XtbConnector c = XT_FromScreen((XtbConnector)fxsession_0.QuotesSession);
		c.SymbolsFilePath = comboBox_11.Text;
		c.SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
		fxsession_0.TradeSession = fxsession_0.QuotesSession;
	}

	// From method_3 (editing an existing session).
	private void XT_Load()
	{
		if (!(fxsession_0.QuotesSession is XtbConnector c))
		{
			return;
		}
		xtTab.Parent = tabControl_0;
		comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(XTType);
		comboBox_1.Enabled = false;
		xtUser.Text = c.Username;
		xtAccount.Text = c.AccountNumber;
		xtServer.Text = string.IsNullOrWhiteSpace(c.Server) ? "XS-demo1" : c.Server;
		if (c.IsConnected)
		{
			xtResult.Text = "Connected: account " + c.AccountName + " (" + c.AccountCurrency + ")" + System.Environment.NewLine + xtResult.Text;
		}
	}

	private void XT_TestClick(object sender, EventArgs e)
	{
		if (xtUser.Text.Trim().Length == 0 || xtAccount.Text.Trim().Length == 0)
		{
			xtResult.Text = "Fill in login and account number first.";
			return;
		}
		XtbConnector probe = XT_FromScreen(new XtbConnector());
		if (fxsession_0.QuotesSession is XtbConnector saved)
		{
			probe.Fingerprint = saved.Fingerprint;
		}
		probe.SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
		xtTest.Enabled = false;
		xtResult.Text = "Opening xStation5 in Chrome: log in there by hand (DAAS waits up to 10 minutes) ...";
		Task.Run(delegate
		{
			string text;
			try
			{
				text = probe.Probe();
			}
			catch (Exception ex)
			{
				text = "Failed: " + ex.Message;
			}
			try
			{
				BeginInvoke((Action)delegate
				{
					xtResult.Text = text;
					xtTest.Enabled = true;
				});
			}
			catch
			{
			}
		});
	}
}
