using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using FXCommonObjects;

// Session window: the Pepperstone tab (built in code like the DXtrade and XTB tabs). The instrument list from Test login
// goes to the Symbols tab with the DXtrade tab's button logic (DX_FillClick works on dxInstruments).
public sealed partial class GForm43
{
	private const string PSType = "PEPPERSTONE";

	private TabPage psTab;

	private ComboBox psKind;

	private TextBox psProfile;

	private TextBox psChrome;

	private CheckBox psFast;

	private Button psTest;

	private Button psFill;

	private TextBox psResult;

	private void PS_Init()
	{
		psTab = new TabPage("Pepperstone")
		{
			Padding = new Padding(3),
			UseVisualStyleBackColor = true
		};
		int y = 14;
		psKind = new ComboBox
		{
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		psKind.Items.AddRange(new object[2] { "demo", "live" });
		psKind.SelectedIndex = 0;
		PS_Row("Account", psKind, ref y, "client area tab opened for the login");
		psProfile = new TextBox
		{
			Text = "default"
		};
		PS_Row("Chrome profile", psProfile, ref y, "one per Pepperstone login");
		psChrome = new TextBox();
		PS_Row("Chrome path", psChrome, ref y, "empty = installed Chrome");
		psFast = new CheckBox
		{
			Checked = true
		};
		PS_Row("Fast quotes", psFast, ref y, "chart channel ~300 ms; off = ~750 ms");
		psTest = new Button
		{
			Text = "Test login",
			Location = new Point(14, y + 4),
			Size = new Size(110, 25)
		};
		psTest.Click += PS_TestClick;
		psFill = new Button
		{
			Text = "Add instruments to symbol list",
			Location = new Point(132, y + 4),
			Size = new Size(200, 25),
			Enabled = false
		};
		psFill.Click += delegate(object s, EventArgs e)
		{
			TextBox keep = dxResult;
			dxResult = psResult;
			try
			{
				DX_FillClick(s, e);
			}
			finally
			{
				dxResult = keep;
			}
		};
		psTab.Controls.Add(psTest);
		psTab.Controls.Add(psFill);
		y += 36;
		psResult = new TextBox
		{
			Location = new Point(14, y),
			Size = new Size(440, 370 - y),
			Multiline = true,
			ReadOnly = true,
			ScrollBars = ScrollBars.Vertical,
			Text = "Trades on the Pepperstone platform (WebTrader, a white-label DXtrade) the way its own page does: Pepperstone has no public API for it, can change it without notice, and automated trading may not be allowed by its terms. Try it on a demo account first." + Environment.NewLine + "LOGIN BY HAND: DAAS opens a Chrome window with its own profile on secure.pepperstone.com. Log in there yourself and press 'Launch' on the Pepperstone platform account to trade: DAAS waits up to 10 minutes, takes the platform session from that tab and minimizes Chrome. Leave that Chrome open; DAAS types nothing and never sees your password." + Environment.NewLine + "Orders and prices as on DXtrade: market orders only, quantity in lots (0.01 steps), no partial close, no broker SL/TP (DAAS hidden SL/TP work). An order is never resent: if the platform does not answer, it is looked up on the websocket and after 90 s reported as 'check at the broker'."
		};
		psTab.Controls.Add(psResult);
		comboBox_0.Items.Add(PSType);
		comboBox_1.Items.Add(PSType);
	}

	private void PS_Row(string caption, Control input, ref int y, string hint)
	{
		psTab.Controls.Add(new Label
		{
			Text = caption,
			Location = new Point(14, y + 3),
			Size = new Size(110, 15)
		});
		input.Location = new Point(130, y);
		input.Size = new Size(180, 21);
		psTab.Controls.Add(input);
		if (hint != null)
		{
			psTab.Controls.Add(new Label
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

	private bool PS_Selected => (comboBox_0.SelectedItem as string) == PSType;

	private bool PS_TypeChanged()
	{
		if (psTab == null)
		{
			return false;
		}
		if (!PS_Selected)
		{
			psTab.Parent = null;
			return false;
		}
		toolStripMenuItem_3.Visible = false;
		foreach (TabPage page in new TabPage[12] { tabPage_0, tabPage_1, tabPage_2, tabPage_4, tabPage_5, tabPage_6, tabPage_7, tabPage_8, tabPage_9, tabPage_11, tabPage_12, tabPage_13 })
		{
			page.Parent = null;
		}
		psTab.Parent = tabControl_0;
		comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(PSType);
		comboBox_1.Enabled = false;
		// Same starter symbol file as DXtrade (same platform, same names).
		if (fxsession_0.QuotesSession == null || !comboBox_11.Text.EndsWith(".sym", StringComparison.OrdinalIgnoreCase))
		{
			comboBox_11.Text = DXSymFile;
			DX_EnsureSymFile();
			method_6(comboBox_11.Text, dataGridView_0, (fxsession_0.QuotesSession as GInterface0)?.SymbolsList);
		}
		return true;
	}

	private void PS_ComboTradeChanged()
	{
		if ((comboBox_1.SelectedItem as string) == PSType)
		{
			tabPage_1.Parent = null;
			tabPage_5.Parent = null;
		}
	}

	private PepperstoneConnector PS_FromScreen(PepperstoneConnector c)
	{
		c.Pepper.AccountKind = (psKind.SelectedItem as string) == "live" ? "live" : "demo";
		c.Pepper.Profile = psProfile.Text.Trim().Length == 0 ? "default" : psProfile.Text.Trim();
		c.Pepper.ChromePath = psChrome.Text.Trim();
		c.FastQuotes = psFast.Checked;
		return c;
	}

	private bool PS_Validate()
	{
		if (!PS_Selected)
		{
			return true;
		}
		if (psChrome.Text.Trim().Length > 0 && !System.IO.File.Exists(psChrome.Text.Trim()))
		{
			MessageBox.Show("Chrome path: the file does not exist. Leave it empty to use the installed Chrome.");
			tabControl_0.SelectedTab = psTab;
			return false;
		}
		return true;
	}

	private void PS_Apply()
	{
		if (comboBox_0.Text != PSType)
		{
			return;
		}
		fxsession_0.quoteConnectionType = SessionType.PEPPERSTONE;
		fxsession_0.tradeConnectionType = SessionType.PEPPERSTONE;
		if (!(fxsession_0.QuotesSession is PepperstoneConnector))
		{
			fxsession_0.QuotesSession = new PepperstoneConnector();
		}
		PepperstoneConnector c = PS_FromScreen((PepperstoneConnector)fxsession_0.QuotesSession);
		c.SymbolsFilePath = comboBox_11.Text;
		c.SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
		fxsession_0.TradeSession = fxsession_0.QuotesSession;
	}

	private void PS_Load()
	{
		if (!(fxsession_0.QuotesSession is PepperstoneConnector c))
		{
			return;
		}
		psTab.Parent = tabControl_0;
		comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(PSType);
		comboBox_1.Enabled = false;
		psKind.SelectedItem = c.Pepper.AccountKind == "live" ? "live" : "demo";
		psProfile.Text = string.IsNullOrWhiteSpace(c.Pepper.Profile) ? "default" : c.Pepper.Profile;
		psChrome.Text = c.Pepper.ChromePath;
		psFast.Checked = c.FastQuotes;
		if (c.IsConnected)
		{
			psResult.Text = "Connected: account " + c.AccountName + " (" + c.AccountCurrency + ") on " + c.BaseUrl + ", prices: " + c.QuoteSourceText + Environment.NewLine + psResult.Text;
		}
	}

	private void PS_TestClick(object sender, EventArgs e)
	{
		PepperstoneConnector probe = PS_FromScreen(new PepperstoneConnector());
		if (fxsession_0.QuotesSession is PepperstoneConnector live)
		{
			probe.Pepper.LastHost = live.Pepper.LastHost;
		}
		psTest.Enabled = false;
		psFill.Enabled = false;
		psResult.Text = "Opening Chrome on the Pepperstone client area: log in there and press 'Launch' on the account (DAAS waits up to 10 min) ...";
		Task.Run(delegate
		{
			string text;
			List<string[]> instruments = new List<string[]>();
			try
			{
				text = probe.Probe(out instruments) + " on " + probe.BaseUrl;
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
					psResult.Text = text + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, probe.ConnectionLog);
					psTest.Enabled = true;
					psFill.Enabled = dxInstruments.Count > 0;
				});
			}
			catch
			{
			}
		});
	}
}
