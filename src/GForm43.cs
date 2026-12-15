using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using CryptoConnectors;
using CryptoWebSocketAPI;
using FIX_API_Library;
using FXCommonObjects;
using MT4ConnectorClass;
using MT5ConnectorClass;
using Rithmic;

public sealed partial class GForm43 : Form
{
	[Serializable]
	private sealed class Class490
	{
		public static readonly Class490 class490_0 = new Class490();

		public static Func<FIXProvider, bool> func_0;

		public static Func<FXSession, bool> func_1;

		public static Func<FXSession, int> func_2;

		internal bool method_0(FIXProvider fixprovider_0)
		{
			return fixprovider_0 != FIXProvider.DXTRADE;
		}

		internal bool method_1(FXSession fxsession_0)
		{
			return fxsession_0.quoteConnectionType == SessionType.MT5;
		}

		internal int method_2(FXSession fxsession_0)
		{
			return (fxsession_0.QuotesSession as GClass31).int_0;
		}
	}

	private FXSession fxsession_0;

	private string string_0;

	private string string_1;

	private GClass35 gclass35_0;

	private GClass35 gclass35_1;

	private GClass57 gclass57_0;

	private List<FXSession> list_0;

	private static string string_2 = Class439.smethod_0(-435290624);

	private IContainer icontainer_0;

	public Label label_0;

	public ComboBox comboBox_0;

	public TabControl tabControl_0;

	public TabPage tabPage_0;

	public TabPage tabPage_1;

	public ComboBox comboBox_1;

	public Label label_1;

	public TabPage tabPage_2;

	public ComboBox comboBox_2;

	public Label label_2;

	public ComboBox comboBox_3;

	public Label label_3;

	public NumericUpDown numericUpDown_0;

	public Label label_4;

	public TextBox textBox_0;

	public Label label_5;

	public Label label_6;

	public TextBox textBox_1;

	public Label label_7;

	public TextBox textBox_2;

	public CheckBox checkBox_0;

	public Label label_8;

	public TextBox textBox_3;

	public Label label_9;

	public TextBox textBox_4;

	public Label label_10;

	public TextBox textBox_5;

	public Label label_11;

	public TextBox textBox_6;

	public Label label_12;

	public TextBox textBox_7;

	public Label label_13;

	public TextBox textBox_8;

	public Label label_14;

	public TextBox textBox_9;

	public Label label_15;

	public TextBox textBox_10;

	public Label label_16;

	public TextBox textBox_11;

	public CheckBox checkBox_1;

	public Label label_17;

	public TextBox textBox_12;

	public NumericUpDown numericUpDown_1;

	public Label label_18;

	public TextBox textBox_13;

	public Label label_19;

	private Button button_0;

	private Button button_1;

	private Label label_20;

	private TextBox textBox_14;

	private TabPage tabPage_3;

	public Label label_21;

	private Button button_2;

	private Button button_3;

	private Button button_4;

	private OpenFileDialog openFileDialog_0;

	private ComboBox comboBox_4;

	private NumericUpDown numericUpDown_2;

	private Label label_22;

	private TextBox textBox_15;

	private Label label_23;

	private TextBox textBox_16;

	private Label label_24;

	private TextBox textBox_17;

	private Label label_25;

	private TextBox textBox_18;

	private Label label_26;

	private TabPage tabPage_4;

	private TabPage tabPage_5;

	public Label label_27;

	public ComboBox comboBox_5;

	public Label label_28;

	public NumericUpDown numericUpDown_3;

	public Label label_29;

	public NumericUpDown numericUpDown_4;

	public Label label_30;

	private TextBox textBox_19;

	public Label label_31;

	private TextBox textBox_20;

	public Label label_32;

	public ComboBox comboBox_6;

	private TextBox textBox_21;

	public Label label_33;

	private TextBox textBox_22;

	public Label label_34;

	private DataGridView dataGridView_0;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	private CheckBox checkBox_2;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private TabPage tabPage_6;

	public ComboBox comboBox_7;

	public Label label_35;

	private TextBox textBox_23;

	public Label label_36;

	private TextBox textBox_24;

	public Label label_37;

	public Label label_38;

	public TextBox textBox_25;

	public Label label_39;

	public TextBox textBox_26;

	private CheckBox checkBox_5;

	private TextBox textBox_27;

	public Label label_40;

	private TabPage tabPage_7;

	public NumericUpDown numericUpDown_5;

	public Label label_41;

	public NumericUpDown numericUpDown_6;

	public Label label_42;

	public TextBox textBox_28;

	public Label label_43;

	private CheckBox checkBox_6;

	private Button button_5;

	private Button button_6;

	private SaveFileDialog saveFileDialog_0;

	private OpenFileDialog openFileDialog_1;

	private CheckBox checkBox_7;

	private Button button_7;

	private Label label_44;

	private TabPage tabPage_8;

	private NumericUpDown numericUpDown_7;

	private Label label_45;

	private GroupBox groupBox_0;

	private ComboBox comboBox_8;

	private Label label_46;

	private ComboBox comboBox_9;

	private Label label_47;

	private ComboBox comboBox_10;

	private NumericUpDown numericUpDown_8;

	private Label label_48;

	private TextBox textBox_29;

	private Label label_49;

	private TextBox textBox_30;

	private Label label_50;

	private TextBox textBox_31;

	private Label label_51;

	private TabPage tabPage_9;

	private NumericUpDown numericUpDown_9;

	private Label label_52;

	private TextBox textBox_32;

	private Label label_53;

	private TextBox textBox_33;

	private Label label_54;

	private TextBox textBox_34;

	private Label label_55;

	private TabPage tabPage_10;

	private CheckBox checkBox_8;

	private NumericUpDown numericUpDown_10;

	private Label label_56;

	private Label label_57;

	private NumericUpDown numericUpDown_11;

	private Label label_58;

	public CheckBox checkBox_9;

	private NumericUpDown numericUpDown_12;

	private Label label_59;

	private CheckBox checkBox_10;

	private ComboBox comboBox_11;

	private TextBox textBox_35;

	private Label label_60;

	private Button button_8;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

	private ToolStripMenuItem toolStripMenuItem_1;

	private ToolStripMenuItem toolStripMenuItem_2;

	private ComboBox comboBox_12;

	private Label label_61;

	private TextBox textBox_36;

	private Label label_62;

	private TextBox textBox_37;

	private Label label_63;

	private TextBox textBox_38;

	private Label label_64;

	private ComboBox comboBox_13;

	private Label label_65;

	private TextBox textBox_39;

	private Label label_66;

	private NumericUpDown numericUpDown_13;

	private Label label_67;

	private TabPage tabPage_11;

	private TextBox textBox_40;

	private Label label_68;

	private TextBox textBox_41;

	private Label label_69;

	private CheckBox checkBox_11;

	private TextBox textBox_42;

	private Label label_70;

	private LinkLabel linkLabel_0;

	private PictureBox pictureBox_0;

	private PictureBox pictureBox_1;

	private ComboBox comboBox_14;

	private Label label_71;

	private ComboBox comboBox_15;

	private Label label_72;

	private TextBox textBox_43;

	private Label label_73;

	private TabPage tabPage_12;

	public DataGridView dataGridView_1;

	private Button button_9;

	private Button button_10;

	private ToolStripMenuItem toolStripMenuItem_3;

	private Button button_11;

	private Button button_12;

	private OpenFileDialog openFileDialog_2;

	private SaveFileDialog saveFileDialog_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_4;

	private CheckBox checkBox_12;

	private CheckBox checkBox_13;

	private CheckBox checkBox_14;

	private ToolStripMenuItem toolStripMenuItem_4;

	private TabPage tabPage_13;

	private Label label_74;

	private ComboBox comboBox_16;

	private CheckBox checkBox_15;

	private Label label_75;

	private ComboBox comboBox_17;

	private CheckBox checkBox_16;

	private Label label_76;

	private ComboBox comboBox_18;

	private CheckBox checkBox_17;

	private Label label_77;

	private ComboBox comboBox_19;

	private CheckBox checkBox_18;

	private Label label_78;

	private Label label_79;

	private ComboBox comboBox_20;

	private CheckBox checkBox_19;

	private CheckBox checkBox_20;

	private Label label_80;

	private NumericUpDown numericUpDown_14;

	public GForm43(List<FXSession> list_1, FXSession fxsession_1, string string_3, string string_4, GClass57 gclass57_1)
	{
		string_1 = string_4;
		gclass35_0 = new GClass35();
		gclass35_1 = new GClass35();
		fxsession_0 = fxsession_1;
		string_0 = string_3;
		list_0 = list_1;
		method_9();
		gclass57_0 = gclass57_1;
		method_1();
		comboBox_2.DataSource = Enum.GetValues(typeof(FIXProvider));
		comboBox_3.DataSource = Enum.GetValues(typeof(FIXProvider));
		if (string_3[35] == '0')
		{
			FIXProvider[] dataSource = Enum.GetValues(typeof(FIXProvider)).Cast<FIXProvider>().Where(Class490.class490_0.method_0)
				.ToArray();
			comboBox_2.DataSource = dataSource;
			comboBox_3.DataSource = dataSource;
		}
		comboBox_6.DataSource = Enum.GetValues(typeof(WebAPIProvider));
		comboBox_5.DataSource = Enum.GetValues(typeof(WebAPIProvider));
		comboBox_7.DataSource = Enum.GetValues(typeof(CryptoWebSocketExchange));
		comboBox_14.DataSource = Enum.GetValues(typeof(RithmicSystems));
		tabPage_8.Parent = null;
		tabPage_2.Parent = null;
		tabPage_0.Parent = null;
		tabPage_12.Parent = null;
		tabPage_1.Parent = null;
		tabPage_4.Parent = null;
		tabPage_6.Parent = null;
		tabPage_5.Parent = null;
		tabPage_7.Parent = null;
		tabPage_9.Parent = null;
		tabPage_11.Parent = null;
		tabPage_13.Parent = null;
		string text = smethod_0();
		if (!text.StartsWith(Class439.smethod_0(-435299055)) && !text.StartsWith(Class439.smethod_0(-435299102)) && !text.StartsWith(Class439.smethod_0(-435299073)) && !text.StartsWith(Class439.smethod_0(-435357421)) && !text.StartsWith(Class439.smethod_0(-435357470)) && !text.StartsWith(Class439.smethod_0(-435357453)))
		{
			checkBox_9.Visible = false;
		}
		method_0();
		comboBox_12.SelectedIndex = 0;
		if (string_0[10] == '0')
		{
			int index = comboBox_0.Items.IndexOf(Class439.smethod_0(-435299124));
			comboBox_0.Items.RemoveAt(index);
			index = comboBox_1.Items.IndexOf(Class439.smethod_0(-435299124));
			comboBox_1.Items.RemoveAt(index);
		}
		if (string_0[15] == '1')
		{
			base.Icon = Class492.smethod_3();
		}
		if (string_0[24] == '1')
		{
			base.Icon = Class492.smethod_10();
		}
		TL_Init();
		DX_Init();
		BN_Init();
		PS_Init();
		// Symbols tab: tick / digits on several rows at once (columns Active and Digits).
		GridMultiEdit.Attach(dataGridView_0, (int col) => col == 0 || col == 3);
	}

	public void method_0()
	{
		string[] files = Directory.GetFiles(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435299106), Class439.smethod_0(-435299153));
		foreach (string path in files)
		{
			comboBox_11.Items.Add(Class439.smethod_0(-435299141) + Path.GetFileName(path));
		}
	}

	public static string smethod_0()
	{
		try
		{
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			foreach (IPAddress iPAddress in addressList)
			{
				if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
				{
					return iPAddress.ToString();
				}
			}
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	private void method_1()
	{
		tabPage_10.Text = gclass57_0.method_3(Class439.smethod_0(-435329774));
		tabPage_0.Text = gclass57_0.method_3(Class439.smethod_0(-435299192));
		tabPage_1.Text = gclass57_0.method_3(Class439.smethod_0(-435299199));
		tabPage_2.Text = gclass57_0.method_3(Class439.smethod_0(-435349527));
		tabPage_3.Text = gclass57_0.method_3(Class439.smethod_0(-435332244));
		tabPage_4.Text = gclass57_0.method_3(Class439.smethod_0(-435299170));
		tabPage_5.Text = gclass57_0.method_3(Class439.smethod_0(-435299177));
		tabPage_6.Text = gclass57_0.method_3(Class439.smethod_0(-435299220));
		tabPage_7.Text = gclass57_0.method_3(Class439.smethod_0(-435299227));
		tabPage_8.Text = gclass57_0.method_3(Class439.smethod_0(-435299214));
		tabPage_9.Text = gclass57_0.method_3(Class439.smethod_0(-435299253));
		label_20.Text = gclass57_0.method_3(Class439.smethod_0(-435332875));
		label_0.Text = gclass57_0.method_3(Class439.smethod_0(-435350512));
		label_1.Text = gclass57_0.method_3(Class439.smethod_0(-435299264));
		button_5.Text = gclass57_0.method_3(Class439.smethod_0(-435299239));
		button_6.Text = gclass57_0.method_3(Class439.smethod_0(-435299242));
		checkBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435299281));
		label_57.Text = gclass57_0.method_3(Class439.smethod_0(-435299292));
		label_56.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_58.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_2.Text = gclass57_0.method_3(Class439.smethod_0(-435299267));
		label_5.Text = gclass57_0.method_3(Class439.smethod_0(-435299318));
		label_4.Text = gclass57_0.method_3(Class439.smethod_0(-435349530));
		label_6.Text = gclass57_0.method_3(Class439.smethod_0(-435299325));
		label_7.Text = gclass57_0.method_3(Class439.smethod_0(-435299304));
		checkBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435299311));
		label_3.Text = gclass57_0.method_3(Class439.smethod_0(-435299267));
		label_19.Text = gclass57_0.method_3(Class439.smethod_0(-435299318));
		label_18.Text = gclass57_0.method_3(Class439.smethod_0(-435349530));
		label_17.Text = gclass57_0.method_3(Class439.smethod_0(-435299325));
		label_16.Text = gclass57_0.method_3(Class439.smethod_0(-435299304));
		checkBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435299311));
		checkBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435298322));
		label_23.Text = gclass57_0.method_3(Class439.smethod_0(-435299318));
		label_22.Text = gclass57_0.method_3(Class439.smethod_0(-435349530));
		label_26.Text = gclass57_0.method_3(Class439.smethod_0(-435299325));
		label_25.Text = gclass57_0.method_3(Class439.smethod_0(-435299304));
		checkBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435299311));
		label_61.Text = gclass57_0.method_3(Class439.smethod_0(-435298329));
		label_21.Text = gclass57_0.method_3(Class439.smethod_0(-435298308));
		button_4.Text = gclass57_0.method_3(Class439.smethod_0(-435298315));
		button_3.Text = gclass57_0.method_3(Class439.smethod_0(-435298366));
		dataGridViewCheckBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435298341));
		dataGridViewTextBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435298352));
		dataGridViewTextBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368622));
		dataGridViewTextBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368661));
		button_8.Text = gclass57_0.method_3(Class439.smethod_0(-435298391));
		label_60.Text = gclass57_0.method_3(Class439.smethod_0(-435369368));
		label_27.Text = gclass57_0.method_3(Class439.smethod_0(-435298393));
		label_29.Text = gclass57_0.method_3(Class439.smethod_0(-435298372));
		label_31.Text = gclass57_0.method_3(Class439.smethod_0(-435298379));
		label_28.Text = gclass57_0.method_3(Class439.smethod_0(-435298393));
		label_30.Text = gclass57_0.method_3(Class439.smethod_0(-435298372));
		label_32.Text = gclass57_0.method_3(Class439.smethod_0(-435298379));
		label_33.Text = gclass57_0.method_3(Class439.smethod_0(-435298430));
		label_34.Text = gclass57_0.method_3(Class439.smethod_0(-435298405));
		label_35.Text = gclass57_0.method_3(Class439.smethod_0(-435298393));
		label_37.Text = gclass57_0.method_3(Class439.smethod_0(-435298379));
		label_36.Text = gclass57_0.method_3(Class439.smethod_0(-435298430));
		label_40.Text = gclass57_0.method_3(Class439.smethod_0(-435298405));
		label_43.Text = gclass57_0.method_3(Class439.smethod_0(-435299318));
		label_42.Text = gclass57_0.method_3(Class439.smethod_0(-435349530));
		label_45.Text = gclass57_0.method_3(Class439.smethod_0(-435298416));
		label_49.Text = gclass57_0.method_3(Class439.smethod_0(-435299318));
		label_48.Text = gclass57_0.method_3(Class439.smethod_0(-435349530));
		label_51.Text = gclass57_0.method_3(Class439.smethod_0(-435299325));
		label_50.Text = gclass57_0.method_3(Class439.smethod_0(-435299304));
		label_47.Text = gclass57_0.method_3(Class439.smethod_0(-435298329));
		label_46.Text = gclass57_0.method_3(Class439.smethod_0(-435298455));
		checkBox_10.Text = gclass57_0.method_3(Class439.smethod_0(-435299311));
		label_53.Text = gclass57_0.method_3(Class439.smethod_0(-435299318));
		label_52.Text = gclass57_0.method_3(Class439.smethod_0(-435349530));
		label_54.Text = gclass57_0.method_3(Class439.smethod_0(-435299325));
		checkBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435349505));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435329109));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435329119));
		checkBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435298458));
	}

	private void label_4_Click(object sender, EventArgs e)
	{
	}

	private void comboBox_0_SelectedIndexChanged(object sender, EventArgs e)
	{
		checkBox_13.Visible = false;
		bool tlSelected = TL_TypeChanged();
		bool dxSelected = DX_TypeChanged();
		bool bnSelected = BN_TypeChanged();
		bool psSelected = PS_TypeChanged();
		if (tlSelected || dxSelected || bnSelected || psSelected)
		{
			return;
		}
		if (comboBox_0.SelectedItem == Class439.smethod_0(-435298436))
		{
			toolStripMenuItem_3.Visible = false;
			tabPage_9.Parent = tabControl_0;
			tabPage_2.Parent = null;
			tabPage_0.Parent = null;
			tabPage_1.Parent = null;
			tabPage_12.Parent = null;
			tabPage_4.Parent = null;
			tabPage_6.Parent = null;
			tabPage_5.Parent = null;
			tabPage_7.Parent = null;
			tabPage_8.Parent = null;
			tabPage_11.Parent = null;
			tabPage_13.Parent = null;
			comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(Class439.smethod_0(-435298436));
			comboBox_1.Enabled = false;
			textBox_33.Text = string_1;
			comboBox_11.Text = Class439.smethod_0(-435298481);
		}
		if (comboBox_0.SelectedItem == Class439.smethod_0(-435357577))
		{
			checkBox_13.Visible = true;
			toolStripMenuItem_3.Visible = true;
			tabPage_12.Parent = tabControl_0;
			tabPage_0.Parent = tabControl_0;
			tabPage_2.Parent = null;
			tabPage_8.Parent = null;
			tabPage_4.Parent = null;
			tabPage_6.Parent = null;
			tabPage_7.Parent = null;
			comboBox_1.Enabled = true;
			tabPage_9.Parent = null;
			tabPage_11.Parent = null;
			tabPage_13.Parent = null;
		}
		if (comboBox_0.SelectedItem == Class439.smethod_0(-435298478))
		{
			toolStripMenuItem_3.Visible = false;
			tabPage_2.Parent = tabControl_0;
			tabPage_12.Parent = tabControl_0;
			tabPage_0.Parent = null;
			tabPage_1.Parent = null;
			tabPage_4.Parent = null;
			tabPage_6.Parent = null;
			tabPage_5.Parent = null;
			tabPage_7.Parent = null;
			tabPage_8.Parent = null;
			tabPage_9.Parent = null;
			tabPage_11.Parent = null;
			tabPage_13.Parent = null;
			comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(Class439.smethod_0(-435298478));
			comboBox_1.Enabled = false;
			if (string_0[23] == '1')
			{
				tabPage_13.Parent = tabControl_0;
				checkBox_15.Visible = true;
				comboBox_16.Visible = true;
				label_74.Visible = true;
			}
		}
		if (comboBox_0.SelectedItem == Class439.smethod_0(-435298520))
		{
			toolStripMenuItem_3.Visible = false;
			tabPage_8.Parent = tabControl_0;
			tabPage_12.Parent = tabControl_0;
			tabPage_0.Parent = null;
			tabPage_1.Parent = null;
			tabPage_4.Parent = null;
			tabPage_6.Parent = null;
			tabPage_5.Parent = null;
			tabPage_7.Parent = null;
			tabPage_2.Parent = null;
			tabPage_9.Parent = null;
			tabPage_11.Parent = null;
			tabPage_13.Parent = null;
			comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(Class439.smethod_0(-435298520));
			comboBox_1.Enabled = false;
			numericUpDown_7.Value = 7001m;
			try
			{
				numericUpDown_7.Value = list_0.Where(Class490.class490_0.method_1).Max((Func<FXSession, int>)Class490.class490_0.method_2) + 1;
			}
			catch
			{
			}
			if (string_0[23] == '1')
			{
				tabPage_13.Parent = tabControl_0;
				checkBox_15.Visible = false;
				comboBox_16.Visible = false;
				label_74.Visible = false;
			}
		}
		if (comboBox_0.SelectedItem == Class439.smethod_0(-435298522))
		{
			toolStripMenuItem_3.Visible = false;
			tabPage_4.Parent = tabControl_0;
			tabPage_2.Parent = null;
			tabPage_8.Parent = null;
			tabPage_0.Parent = null;
			tabPage_12.Parent = null;
			tabPage_6.Parent = null;
			tabPage_7.Parent = null;
			tabPage_9.Parent = null;
			tabPage_11.Parent = null;
			tabPage_13.Parent = null;
			comboBox_1.Enabled = true;
		}
		if (comboBox_0.SelectedItem == Class439.smethod_0(-435298508))
		{
			toolStripMenuItem_3.Visible = false;
			tabPage_6.Parent = tabControl_0;
			tabPage_2.Parent = null;
			tabPage_8.Parent = null;
			tabPage_0.Parent = null;
			tabPage_12.Parent = null;
			tabPage_4.Parent = null;
			tabPage_7.Parent = null;
			tabPage_9.Parent = null;
			tabPage_11.Parent = null;
			tabPage_13.Parent = null;
			comboBox_1.Enabled = true;
		}
		if (comboBox_0.SelectedItem == Class439.smethod_0(-435298556))
		{
			toolStripMenuItem_3.Visible = false;
			tabPage_7.Parent = tabControl_0;
			tabPage_6.Parent = null;
			tabPage_2.Parent = null;
			tabPage_8.Parent = null;
			tabPage_0.Parent = null;
			tabPage_12.Parent = null;
			tabPage_4.Parent = null;
			tabPage_9.Parent = null;
			tabPage_11.Parent = null;
			tabPage_13.Parent = null;
			comboBox_1.Enabled = true;
		}
		if (comboBox_0.SelectedItem == Class439.smethod_0(-435299124))
		{
			toolStripMenuItem_3.Visible = false;
			tabPage_11.Parent = tabControl_0;
			tabPage_2.Parent = null;
			tabPage_0.Parent = null;
			tabPage_1.Parent = null;
			tabPage_12.Parent = null;
			tabPage_4.Parent = null;
			tabPage_6.Parent = null;
			tabPage_5.Parent = null;
			tabPage_7.Parent = null;
			tabPage_8.Parent = null;
			tabPage_9.Parent = null;
			tabPage_13.Parent = null;
			comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(Class439.smethod_0(-435299124));
			comboBox_1.Enabled = false;
		}
	}

	private void comboBox_1_SelectedIndexChanged(object sender, EventArgs e)
	{
		TL_ComboTradeChanged();
		DX_ComboTradeChanged();
		BN_ComboTradeChanged();
		PS_ComboTradeChanged();
		if (comboBox_1.SelectedItem == Class439.smethod_0(-435357577))
		{
			tabPage_1.Parent = tabControl_0;
			tabPage_5.Parent = null;
		}
		if (comboBox_1.SelectedItem == Class439.smethod_0(-435298478))
		{
			tabPage_1.Parent = null;
			tabPage_5.Parent = null;
		}
		if (comboBox_1.SelectedItem == Class439.smethod_0(-435298520))
		{
			tabPage_1.Parent = null;
			tabPage_5.Parent = null;
		}
		if (comboBox_1.SelectedItem == Class439.smethod_0(-435298522))
		{
			tabPage_5.Parent = tabControl_0;
			tabPage_1.Parent = null;
		}
		if (comboBox_1.SelectedItem == Class439.smethod_0(-435299124))
		{
			tabPage_1.Parent = null;
			tabPage_5.Parent = null;
		}
	}

	public void method_2()
	{
		fxsession_0.SessionName = textBox_14.Text;
		fxsession_0.ConnectOnStartup = checkBox_7.Checked;
		fxsession_0.ReconnectAfterFreeze = checkBox_8.Checked;
		fxsession_0.MaxFreezeInterval = (int)numericUpDown_10.Value;
		fxsession_0.AllowedTradeInterval = (int)numericUpDown_11.Value;
		fxsession_0.JforexBridge = checkBox_13.Checked;
		fxsession_0.limitOrdersAllowed = checkBox_14.Checked;
		if (comboBox_0.Text == Class439.smethod_0(-435357577))
		{
			Enum.TryParse<FIXProvider>(comboBox_2.Text, out var result);
			fxsession_0.quoteConnectionType = SessionType.FIX;
			if (fxsession_0.QuotesSession == null)
			{
				fxsession_0.QuotesSession = new FIXConnect(result, SessionQualifier.QUOTE, comboBox_11.Text, textBox_0.Text, (int)numericUpDown_0.Value, checkBox_0.Checked, textBox_1.Text, textBox_2.Text, textBox_6.Text, textBox_5.Text, textBox_4.Text, textBox_3.Text, textBox_26.Text);
			}
			(fxsession_0.QuotesSession as FIXConnect)._Provider = result;
			(fxsession_0.QuotesSession as FIXConnect)._host = textBox_0.Text.Trim();
			(fxsession_0.QuotesSession as FIXConnect)._port = (int)numericUpDown_0.Value;
			(fxsession_0.QuotesSession as FIXConnect)._useSSL = checkBox_0.Checked;
			(fxsession_0.QuotesSession as FIXConnect)._username = textBox_1.Text.Trim();
			(fxsession_0.QuotesSession as FIXConnect)._password = textBox_2.Text.Trim();
			(fxsession_0.QuotesSession as FIXConnect)._senderCompID = textBox_6.Text.Trim();
			(fxsession_0.QuotesSession as FIXConnect)._senderSubID = textBox_5.Text.Trim();
			(fxsession_0.QuotesSession as FIXConnect)._targetCompID = textBox_4.Text.Trim();
			(fxsession_0.QuotesSession as FIXConnect)._targetSubID = textBox_3.Text.Trim();
			(fxsession_0.QuotesSession as FIXConnect)._Account = textBox_26.Text.Trim();
			(fxsession_0.QuotesSession as FIXConnect).fullLog = checkBox_5.Checked;
			(fxsession_0.QuotesSession as GInterface0).SymbolsFilePath = comboBox_11.Text;
			(fxsession_0.QuotesSession as GInterface0).SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
			(fxsession_0.QuotesSession as FIXConnect).indicesList.Clear();
			for (int i = 0; i < dataGridView_1.RowCount; i++)
			{
				GClass36 gClass = new GClass36();
				gClass.string_0 = dataGridView_1.Rows[i].Cells[0].Value.ToString();
				gClass.string_1 = dataGridView_1.Rows[i].Cells[1].Value.ToString();
				gClass.double_0 = double.Parse(dataGridView_1.Rows[i].Cells[2].Value.ToString());
				(fxsession_0.QuotesSession as FIXConnect).indicesList.Add(gClass);
			}
		}
		if (comboBox_1.Text == Class439.smethod_0(-435357577))
		{
			Enum.TryParse<FIXProvider>(comboBox_3.Text, out var result2);
			fxsession_0.tradeConnectionType = SessionType.FIX;
			if (fxsession_0.TradeSession == null)
			{
				fxsession_0.TradeSession = new FIXConnect(result2, SessionQualifier.TRADE, comboBox_11.Text, textBox_13.Text, (int)numericUpDown_1.Value, checkBox_1.Checked, textBox_12.Text, textBox_11.Text, textBox_10.Text, textBox_9.Text, textBox_8.Text, textBox_7.Text, textBox_25.Text);
			}
			(fxsession_0.TradeSession as FIXConnect)._Provider = result2;
			(fxsession_0.TradeSession as FIXConnect)._host = textBox_13.Text.Trim();
			(fxsession_0.TradeSession as FIXConnect)._port = (int)numericUpDown_1.Value;
			(fxsession_0.TradeSession as FIXConnect)._useSSL = checkBox_1.Checked;
			(fxsession_0.TradeSession as FIXConnect)._username = textBox_12.Text.Trim();
			(fxsession_0.TradeSession as FIXConnect)._password = textBox_11.Text.Trim();
			(fxsession_0.TradeSession as FIXConnect)._senderCompID = textBox_10.Text.Trim();
			(fxsession_0.TradeSession as FIXConnect)._senderSubID = textBox_9.Text.Trim();
			(fxsession_0.TradeSession as FIXConnect)._targetCompID = textBox_8.Text.Trim();
			(fxsession_0.TradeSession as FIXConnect)._targetSubID = textBox_7.Text.Trim();
			(fxsession_0.TradeSession as FIXConnect)._Account = textBox_25.Text.Trim();
			(fxsession_0.TradeSession as FIXConnect)._HedgingAccount = checkBox_6.Checked;
			(fxsession_0.TradeSession as GInterface0).SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
		}
		if (comboBox_0.Text == Class439.smethod_0(-435299124))
		{
			fxsession_0.quoteConnectionType = SessionType.RITHMIC;
			fxsession_0.tradeConnectionType = SessionType.RITHMIC;
			if (fxsession_0.QuotesSession == null)
			{
				fxsession_0.QuotesSession = new GClass67();
			}
			(fxsession_0.QuotesSession as GClass67).method_1(textBox_41.Text);
			(fxsession_0.QuotesSession as GClass67).method_3(textBox_40.Text);
			(fxsession_0.QuotesSession as GClass67).string_4 = textBox_43.Text;
			(fxsession_0.QuotesSession as GClass67).method_11(checkBox_12.Checked);
			(fxsession_0.QuotesSession as GClass67).method_7((RithmicSystems)comboBox_14.SelectedItem);
			(fxsession_0.QuotesSession as GClass67).SymbolsFilePath = comboBox_11.Text;
			(fxsession_0.QuotesSession as GClass67).SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
			fxsession_0.TradeSession = fxsession_0.QuotesSession;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298436))
		{
			fxsession_0.quoteConnectionType = SessionType.BJF_FEED;
			fxsession_0.tradeConnectionType = SessionType.BJF_FEED;
			if (fxsession_0.QuotesSession == null)
			{
				fxsession_0.QuotesSession = new GClass87(textBox_32.Text, (int)numericUpDown_9.Value, textBox_33.Text);
			}
			(fxsession_0.QuotesSession as GClass87).string_1 = textBox_32.Text;
			(fxsession_0.QuotesSession as GClass87).int_0 = (int)numericUpDown_9.Value;
			(fxsession_0.QuotesSession as GClass87).string_2 = textBox_33.Text;
			(fxsession_0.QuotesSession as GClass87).bool_4 = checkBox_9.Checked;
			(fxsession_0.QuotesSession as GClass87).SymbolsFilePath = comboBox_11.Text;
			(fxsession_0.QuotesSession as GClass87).SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
			fxsession_0.TradeSession = fxsession_0.QuotesSession;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298478))
		{
			fxsession_0.quoteConnectionType = SessionType.MT4;
			fxsession_0.tradeConnectionType = SessionType.MT4;
			if (fxsession_0.QuotesSession == null)
			{
				fxsession_0.QuotesSession = new GClass28(uint.Parse(textBox_18.Text), textBox_17.Text, textBox_15.Text, (int)numericUpDown_2.Value, textBox_16.Text);
			}
			(fxsession_0.QuotesSession as GClass28).uint_0 = uint.Parse(textBox_18.Text);
			(fxsession_0.QuotesSession as GClass28).string_6 = textBox_17.Text.Trim();
			(fxsession_0.QuotesSession as GClass28).method_0(textBox_15.Text.Trim());
			(fxsession_0.QuotesSession as GClass28).int_1 = (int)numericUpDown_2.Value;
			(fxsession_0.QuotesSession as GClass28).string_8 = textBox_16.Text.Trim();
			(fxsession_0.QuotesSession as GClass28).double_3 = (double)numericUpDown_12.Value;
			if (numericUpDown_12.Value == 0m)
			{
				(fxsession_0.QuotesSession as GClass28).double_1 = 0.0;
			}
			(fxsession_0.QuotesSession as GClass28).mt4ConnectionType_0 = (MT4ConnectionType)Enum.Parse(typeof(MT4ConnectionType), comboBox_12.SelectedItem.ToString());
			if (comboBox_13.SelectedItem != null)
			{
				(fxsession_0.QuotesSession as GClass28).string_0 = comboBox_13.SelectedItem.ToString();
			}
			(fxsession_0.QuotesSession as GClass28).string_1 = textBox_38.Text;
			(fxsession_0.QuotesSession as GClass28).string_2 = textBox_37.Text;
			(fxsession_0.QuotesSession as GClass28).string_3 = textBox_36.Text;
			(fxsession_0.QuotesSession as GClass28).string_4 = textBox_39.Text;
			(fxsession_0.QuotesSession as GClass28).int_0 = (int)numericUpDown_13.Value;
			(fxsession_0.QuotesSession as GInterface0).SymbolsFilePath = comboBox_11.Text;
			(fxsession_0.QuotesSession as GInterface0).SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
			fxsession_0.TradeSession = fxsession_0.QuotesSession;
			(fxsession_0.QuotesSession as GClass28).indicesList.Clear();
			for (int j = 0; j < dataGridView_1.RowCount; j++)
			{
				GClass36 gClass2 = new GClass36();
				gClass2.string_0 = dataGridView_1.Rows[j].Cells[0].Value.ToString();
				gClass2.string_1 = dataGridView_1.Rows[j].Cells[1].Value.ToString();
				gClass2.double_0 = double.Parse(dataGridView_1.Rows[j].Cells[2].Value.ToString());
				(fxsession_0.QuotesSession as GClass28).indicesList.Add(gClass2);
			}
			if (tabPage_13.Parent != null)
			{
				(fxsession_0.QuotesSession as GClass28).gclass92_0.enabled = checkBox_20.Checked;
				(fxsession_0.QuotesSession as GClass28).gclass92_0.ManualEnabled = checkBox_19.Checked;
				if (checkBox_19.Checked)
				{
					(fxsession_0.QuotesSession as GClass28).gclass92_0.ManualPercent = int.Parse(comboBox_20.SelectedItem.ToString());
				}
				(fxsession_0.QuotesSession as GClass28).gclass92_0.ExpertEnabled = checkBox_18.Checked;
				if (checkBox_18.Checked)
				{
					(fxsession_0.QuotesSession as GClass28).gclass92_0.ExpertPercent = int.Parse(comboBox_19.SelectedItem.ToString());
				}
				(fxsession_0.QuotesSession as GClass28).gclass92_0.MobileEnabled = checkBox_17.Checked;
				if (checkBox_17.Checked)
				{
					(fxsession_0.QuotesSession as GClass28).gclass92_0.MobilePercent = int.Parse(comboBox_18.SelectedItem.ToString());
				}
				(fxsession_0.QuotesSession as GClass28).gclass92_0.WebEnabled = checkBox_16.Checked;
				if (checkBox_16.Checked)
				{
					(fxsession_0.QuotesSession as GClass28).gclass92_0.WebPercent = int.Parse(comboBox_17.SelectedItem.ToString());
				}
				(fxsession_0.QuotesSession as GClass28).gclass92_0.SignalEnabled = checkBox_15.Checked;
				if (checkBox_15.Checked)
				{
					(fxsession_0.QuotesSession as GClass28).gclass92_0.SignalPercent = int.Parse(comboBox_16.SelectedItem.ToString());
				}
				(fxsession_0.QuotesSession as GClass28).gclass92_0.ExpertId = (int)numericUpDown_14.Value;
			}
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298520))
		{
			fxsession_0.quoteConnectionType = SessionType.MT5;
			fxsession_0.tradeConnectionType = SessionType.MT5;
			if (fxsession_0.QuotesSession == null)
			{
				fxsession_0.QuotesSession = new GClass31(ulong.Parse(textBox_31.Text), textBox_30.Text, textBox_29.Text, (int)numericUpDown_8.Value);
			}
			(fxsession_0.QuotesSession as GClass31).ulong_0 = ulong.Parse(textBox_31.Text);
			(fxsession_0.QuotesSession as GClass31).string_2 = textBox_30.Text.Trim();
			(fxsession_0.QuotesSession as GClass31).method_0(textBox_29.Text.Trim());
			(fxsession_0.QuotesSession as GClass31).int_1 = (int)numericUpDown_8.Value;
			(fxsession_0.QuotesSession as GClass31).string_4 = textBox_34.Text;
			(fxsession_0.QuotesSession as GClass31).mt5ConnectionType_0 = (MT5ConnectionType)Enum.Parse(typeof(MT5ConnectionType), comboBox_9.SelectedItem.ToString());
			(fxsession_0.QuotesSession as GClass31).fillType_0 = (FillType)Enum.Parse(typeof(FillType), comboBox_8.SelectedItem.ToString());
			(fxsession_0.QuotesSession as GClass31).mt5ExecutionType_0 = (MT5ExecutionType)Enum.Parse(typeof(MT5ExecutionType), comboBox_15.SelectedItem.ToString());
			(fxsession_0.QuotesSession as GClass31).int_0 = (int)numericUpDown_7.Value;
			(fxsession_0.QuotesSession as GInterface0).SymbolsFilePath = comboBox_11.Text;
			(fxsession_0.QuotesSession as GInterface0).SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
			fxsession_0.TradeSession = fxsession_0.QuotesSession;
			(fxsession_0.QuotesSession as GClass31).indicesList.Clear();
			for (int k = 0; k < dataGridView_1.RowCount; k++)
			{
				GClass36 gClass3 = new GClass36();
				gClass3.string_0 = dataGridView_1.Rows[k].Cells[0].Value.ToString();
				gClass3.string_1 = dataGridView_1.Rows[k].Cells[1].Value.ToString();
				gClass3.double_0 = double.Parse(dataGridView_1.Rows[k].Cells[2].Value.ToString());
				(fxsession_0.QuotesSession as GClass31).indicesList.Add(gClass3);
			}
			if (tabPage_13.Parent != null)
			{
				(fxsession_0.QuotesSession as GClass31).gclass92_0.enabled = checkBox_20.Checked;
				(fxsession_0.QuotesSession as GClass31).gclass92_0.ManualEnabled = checkBox_19.Checked;
				if (checkBox_19.Checked)
				{
					(fxsession_0.QuotesSession as GClass31).gclass92_0.ManualPercent = int.Parse(comboBox_20.SelectedItem.ToString());
				}
				(fxsession_0.QuotesSession as GClass31).gclass92_0.ExpertEnabled = checkBox_18.Checked;
				if (checkBox_18.Checked)
				{
					(fxsession_0.QuotesSession as GClass31).gclass92_0.ExpertPercent = int.Parse(comboBox_19.SelectedItem.ToString());
				}
				(fxsession_0.QuotesSession as GClass31).gclass92_0.MobileEnabled = checkBox_17.Checked;
				if (checkBox_17.Checked)
				{
					(fxsession_0.QuotesSession as GClass31).gclass92_0.MobilePercent = int.Parse(comboBox_18.SelectedItem.ToString());
				}
				(fxsession_0.QuotesSession as GClass31).gclass92_0.WebEnabled = checkBox_16.Checked;
				if (checkBox_16.Checked)
				{
					(fxsession_0.QuotesSession as GClass31).gclass92_0.WebPercent = int.Parse(comboBox_17.SelectedItem.ToString());
				}
				(fxsession_0.QuotesSession as GClass31).gclass92_0.SignalEnabled = checkBox_15.Checked;
				if (checkBox_15.Checked)
				{
					(fxsession_0.QuotesSession as GClass31).gclass92_0.SignalPercent = int.Parse(comboBox_16.SelectedItem.ToString());
				}
				(fxsession_0.QuotesSession as GClass31).gclass92_0.ExpertId = (int)numericUpDown_14.Value;
			}
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298522))
		{
			Enum.TryParse<WebAPIProvider>(comboBox_6.Text, out var result3);
			SessionType sessionType = ((fxsession_0 == null) ? SessionType.CRYPTO_REST : fxsession_0.quoteConnectionType);
			fxsession_0.quoteConnectionType = SessionType.CRYPTO_REST;
			bool flag = false;
			if (fxsession_0.QuotesSession == null)
			{
				flag = true;
			}
			if (fxsession_0.quoteConnectionType != sessionType)
			{
				flag = true;
			}
			if (fxsession_0.QuotesSession != null && fxsession_0.quoteConnectionType == sessionType && fxsession_0.QuotesSession is Class485 @class && @class.method_15() != result3)
			{
				flag = true;
			}
			if (flag)
			{
				fxsession_0.QuotesSession = new Class485(result3, SessionQualifier.QUOTE, (int)numericUpDown_3.Value, textBox_19.Text, string.Empty, string.Empty);
			}
			(fxsession_0.QuotesSession as Class485).method_5(textBox_19.Text);
			(fxsession_0.QuotesSession as Class485).method_1((int)numericUpDown_3.Value);
			(fxsession_0.QuotesSession as Class485).method_16(result3);
			(fxsession_0.QuotesSession as GInterface0).SymbolsFilePath = comboBox_11.Text;
			(fxsession_0.QuotesSession as GInterface0).SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298508))
		{
			Enum.TryParse<CryptoWebSocketExchange>(comboBox_7.Text, out var result4);
			SessionType sessionType2 = ((fxsession_0 == null) ? SessionType.CRYPTO_WS : fxsession_0.quoteConnectionType);
			fxsession_0.quoteConnectionType = SessionType.CRYPTO_WS;
			bool flag2 = false;
			if (fxsession_0.QuotesSession == null)
			{
				flag2 = true;
			}
			if (fxsession_0.quoteConnectionType != sessionType2)
			{
				flag2 = true;
			}
			if (fxsession_0.QuotesSession != null && fxsession_0.quoteConnectionType == sessionType2 && fxsession_0.QuotesSession is Class363 class2 && class2.method_8() != result4)
			{
				flag2 = true;
			}
			if (flag2)
			{
				fxsession_0.QuotesSession = new Class363(result4, SessionQualifier.QUOTE, string.Empty, string.Empty, string.Empty);
			}
			(fxsession_0.QuotesSession as Class363).method_3(textBox_24.Text);
			(fxsession_0.QuotesSession as Class363).method_5(textBox_23.Text);
			(fxsession_0.QuotesSession as Class363).method_7(textBox_27.Text);
			(fxsession_0.QuotesSession as Class363).method_9(result4);
			(fxsession_0.QuotesSession as Class363).method_11(5);
			(fxsession_0.QuotesSession as Class363).double_0 = 0.5;
			(fxsession_0.QuotesSession as GInterface0).SymbolsFilePath = comboBox_11.Text;
			(fxsession_0.QuotesSession as GInterface0).SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298556))
		{
			SessionType sessionType3 = ((fxsession_0 == null) ? SessionType.IBAPI : fxsession_0.quoteConnectionType);
			fxsession_0.quoteConnectionType = SessionType.IBAPI;
			bool flag3 = false;
			if (fxsession_0.QuotesSession == null)
			{
				flag3 = true;
			}
			if (fxsession_0.quoteConnectionType != sessionType3)
			{
				flag3 = true;
			}
			if (flag3)
			{
				fxsession_0.QuotesSession = new Class510();
			}
			(fxsession_0.QuotesSession as Class510).string_0 = textBox_28.Text;
			(fxsession_0.QuotesSession as Class510).int_0 = (int)numericUpDown_6.Value;
			(fxsession_0.QuotesSession as Class510).int_1 = (int)numericUpDown_5.Value;
			(fxsession_0.QuotesSession as GInterface0).SymbolsFilePath = comboBox_11.Text;
			(fxsession_0.QuotesSession as GInterface0).SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
		}
		if (comboBox_1.Text == Class439.smethod_0(-435298522))
		{
			Enum.TryParse<WebAPIProvider>(comboBox_5.Text, out var result5);
			fxsession_0.tradeConnectionType = SessionType.CRYPTO_REST;
			if (fxsession_0.TradeSession == null)
			{
				fxsession_0.TradeSession = new Class485(result5, SessionQualifier.TRADE, (int)numericUpDown_4.Value, textBox_20.Text, textBox_21.Text, textBox_22.Text);
			}
			(fxsession_0.TradeSession as Class485).method_5(textBox_20.Text);
			(fxsession_0.TradeSession as Class485).method_7(textBox_21.Text);
			(fxsession_0.TradeSession as Class485).method_9(textBox_22.Text);
			(fxsession_0.TradeSession as Class485).method_1((int)numericUpDown_4.Value);
			(fxsession_0.TradeSession as Class485).method_16(result5);
			(fxsession_0.TradeSession as Class485).method_30();
			(fxsession_0.TradeSession as GInterface0).SymbolsFilePath = comboBox_11.Text;
			(fxsession_0.TradeSession as GInterface0).SymbolsList.LoadSymbolsListFromScreen(dataGridView_0);
		}
		TL_Apply();
		DX_Apply();
		BN_Apply();
		PS_Apply();
	}

	public void method_3()
	{
		textBox_14.Text = fxsession_0.SessionName;
		comboBox_0.SelectedIndex = comboBox_0.Items.IndexOf(fxsession_0.quoteConnectionType.ToString());
		comboBox_0.Enabled = false;
		checkBox_7.Checked = fxsession_0.ConnectOnStartup;
		comboBox_11.Text = (fxsession_0.QuotesSession as GInterface0).SymbolsFilePath;
		checkBox_8.Checked = fxsession_0.ReconnectAfterFreeze;
		numericUpDown_10.Value = fxsession_0.MaxFreezeInterval;
		numericUpDown_11.Value = fxsession_0.AllowedTradeInterval;
		checkBox_13.Checked = fxsession_0.JforexBridge;
		checkBox_14.Checked = fxsession_0.limitOrdersAllowed;
		method_6(comboBox_11.Text, dataGridView_0, (fxsession_0.QuotesSession as GInterface0).SymbolsList);
		if (fxsession_0.quoteConnectionType == SessionType.FIX)
		{
			tabPage_0.Parent = tabControl_0;
			comboBox_2.SelectedItem = (fxsession_0.QuotesSession as FIXConnect)._Provider;
			textBox_0.Text = (fxsession_0.QuotesSession as FIXConnect)._host;
			numericUpDown_0.Value = (fxsession_0.QuotesSession as FIXConnect)._port;
			checkBox_0.Checked = (fxsession_0.QuotesSession as FIXConnect)._useSSL;
			textBox_1.Text = (fxsession_0.QuotesSession as FIXConnect)._username;
			textBox_2.Text = (fxsession_0.QuotesSession as FIXConnect)._password;
			textBox_6.Text = (fxsession_0.QuotesSession as FIXConnect)._senderCompID;
			textBox_5.Text = (fxsession_0.QuotesSession as FIXConnect)._senderSubID;
			textBox_4.Text = (fxsession_0.QuotesSession as FIXConnect)._targetCompID;
			textBox_3.Text = (fxsession_0.QuotesSession as FIXConnect)._targetSubID;
			textBox_26.Text = (fxsession_0.QuotesSession as FIXConnect)._Account;
			dataGridView_1.Rows.Clear();
			for (int i = 0; i < (fxsession_0.QuotesSession as FIXConnect).indicesList.Count; i++)
			{
				GClass36 gClass = (fxsession_0.QuotesSession as FIXConnect).indicesList[i];
				dataGridView_1.Rows.Add();
				dataGridView_1.Rows[i].Cells[0].Value = gClass.string_0;
				dataGridView_1.Rows[i].Cells[1].Value = gClass.string_1;
				dataGridView_1.Rows[i].Cells[2].Value = gClass.double_0.ToString(Class439.smethod_0(-435391441));
			}
		}
		if (fxsession_0.quoteConnectionType == SessionType.CRYPTO_REST)
		{
			tabPage_4.Parent = tabControl_0;
			comboBox_6.SelectedItem = (fxsession_0.QuotesSession as Class485).method_15();
			textBox_19.Text = (fxsession_0.QuotesSession as Class485).method_4();
			textBox_21.Text = (fxsession_0.TradeSession as Class485).method_6();
			textBox_22.Text = (fxsession_0.TradeSession as Class485).method_8();
			numericUpDown_3.Value = (fxsession_0.QuotesSession as Class485).method_0();
		}
		if (fxsession_0.quoteConnectionType == SessionType.CRYPTO_WS)
		{
			tabPage_6.Parent = tabControl_0;
			comboBox_7.SelectedItem = (fxsession_0.QuotesSession as Class363).method_8();
			textBox_24.Text = (fxsession_0.QuotesSession as Class363).method_2();
			textBox_23.Text = (fxsession_0.QuotesSession as Class363).method_4();
			textBox_27.Text = (fxsession_0.QuotesSession as Class363).method_6();
		}
		if (fxsession_0.quoteConnectionType == SessionType.IBAPI)
		{
			tabPage_7.Parent = tabControl_0;
			textBox_28.Text = (fxsession_0.QuotesSession as Class510).string_0;
			numericUpDown_6.Value = (fxsession_0.QuotesSession as Class510).int_0;
			numericUpDown_5.Value = (fxsession_0.QuotesSession as Class510).int_1;
		}
		comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(fxsession_0.tradeConnectionType.ToString());
		comboBox_1.Enabled = false;
		if (fxsession_0.tradeConnectionType == SessionType.FIX)
		{
			tabPage_1.Parent = tabControl_0;
			comboBox_3.SelectedItem = (fxsession_0.TradeSession as FIXConnect)._Provider;
			textBox_13.Text = (fxsession_0.TradeSession as FIXConnect)._host;
			numericUpDown_1.Value = (fxsession_0.TradeSession as FIXConnect)._port;
			checkBox_1.Checked = (fxsession_0.TradeSession as FIXConnect)._useSSL;
			textBox_12.Text = (fxsession_0.TradeSession as FIXConnect)._username;
			textBox_11.Text = (fxsession_0.TradeSession as FIXConnect)._password;
			textBox_10.Text = (fxsession_0.TradeSession as FIXConnect)._senderCompID;
			textBox_9.Text = (fxsession_0.TradeSession as FIXConnect)._senderSubID;
			textBox_8.Text = (fxsession_0.TradeSession as FIXConnect)._targetCompID;
			textBox_7.Text = (fxsession_0.TradeSession as FIXConnect)._targetSubID;
			textBox_25.Text = (fxsession_0.TradeSession as FIXConnect)._Account;
			checkBox_6.Checked = (fxsession_0.TradeSession as FIXConnect)._HedgingAccount;
		}
		if (fxsession_0.quoteConnectionType == SessionType.BJF_FEED)
		{
			tabPage_9.Parent = tabControl_0;
			comboBox_1.Enabled = false;
			comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(Class439.smethod_0(-435298436));
			textBox_33.Text = (fxsession_0.QuotesSession as GClass87).string_2;
			textBox_32.Text = (fxsession_0.QuotesSession as GClass87).string_1;
			numericUpDown_9.Value = (fxsession_0.QuotesSession as GClass87).int_0;
			checkBox_9.Checked = (fxsession_0.QuotesSession as GClass87).bool_4;
		}
		if (fxsession_0.quoteConnectionType == SessionType.RITHMIC)
		{
			tabPage_11.Parent = tabControl_0;
			comboBox_1.Enabled = false;
			comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(Class439.smethod_0(-435299124));
			textBox_41.Text = (fxsession_0.QuotesSession as GClass67).method_0();
			textBox_40.Text = (fxsession_0.QuotesSession as GClass67).method_2();
			textBox_43.Text = (fxsession_0.QuotesSession as GClass67).string_4;
			checkBox_12.Checked = (fxsession_0.QuotesSession as GClass67).method_10();
			comboBox_14.SelectedIndex = comboBox_14.Items.IndexOf((fxsession_0.QuotesSession as GClass67).method_6());
		}
		if (fxsession_0.quoteConnectionType == SessionType.MT4)
		{
			tabPage_2.Parent = tabControl_0;
			comboBox_1.Enabled = false;
			comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(Class439.smethod_0(-435298478));
			textBox_18.Text = (fxsession_0.QuotesSession as GClass28).uint_0.ToString();
			textBox_17.Text = (fxsession_0.QuotesSession as GClass28).string_6;
			textBox_15.Text = (fxsession_0.QuotesSession as GClass28).Host;
			numericUpDown_2.Value = (fxsession_0.QuotesSession as GClass28).int_1;
			textBox_16.Text = (fxsession_0.QuotesSession as GClass28).string_8;
			numericUpDown_12.Value = (decimal)(fxsession_0.QuotesSession as GClass28).double_3;
			double num = (fxsession_0.QuotesSession as GClass28).double_3 * (fxsession_0.QuotesSession as GClass28).double_1 / 100.0;
			label_44.Text = Class439.smethod_0(-435298544) + num.ToString(Class439.smethod_0(-435391441));
			comboBox_12.SelectedItem = (fxsession_0.QuotesSession as GClass28).mt4ConnectionType_0.ToString();
			if ((fxsession_0.QuotesSession as GClass28).string_0 != string.Empty)
			{
				comboBox_13.SelectedItem = (fxsession_0.QuotesSession as GClass28).string_0;
			}
			textBox_38.Text = (fxsession_0.QuotesSession as GClass28).string_1;
			textBox_37.Text = (fxsession_0.QuotesSession as GClass28).string_2;
			textBox_36.Text = (fxsession_0.QuotesSession as GClass28).string_3;
			textBox_39.Text = (fxsession_0.QuotesSession as GClass28).string_4;
			numericUpDown_13.Value = (fxsession_0.QuotesSession as GClass28).int_0;
			dataGridView_1.Rows.Clear();
			for (int j = 0; j < (fxsession_0.QuotesSession as GClass28).indicesList.Count; j++)
			{
				GClass36 gClass2 = (fxsession_0.QuotesSession as GClass28).indicesList[j];
				dataGridView_1.Rows.Add();
				dataGridView_1.Rows[j].Cells[0].Value = gClass2.string_0;
				dataGridView_1.Rows[j].Cells[1].Value = gClass2.string_1;
				dataGridView_1.Rows[j].Cells[2].Value = gClass2.double_0.ToString(Class439.smethod_0(-435391441));
			}
			if (tabPage_13.Parent != null)
			{
				checkBox_20.Checked = (fxsession_0.QuotesSession as GClass28).gclass92_0.enabled;
				checkBox_19.Checked = (fxsession_0.QuotesSession as GClass28).gclass92_0.ManualEnabled;
				if (checkBox_19.Checked)
				{
					comboBox_20.SelectedIndex = comboBox_20.Items.IndexOf((fxsession_0.QuotesSession as GClass28).gclass92_0.ManualPercent.ToString());
				}
				checkBox_18.Checked = (fxsession_0.QuotesSession as GClass28).gclass92_0.ExpertEnabled;
				if (checkBox_18.Checked)
				{
					comboBox_19.SelectedIndex = comboBox_19.Items.IndexOf((fxsession_0.QuotesSession as GClass28).gclass92_0.ExpertPercent.ToString());
				}
				checkBox_17.Checked = (fxsession_0.QuotesSession as GClass28).gclass92_0.MobileEnabled;
				if (checkBox_17.Checked)
				{
					comboBox_18.SelectedIndex = comboBox_18.Items.IndexOf((fxsession_0.QuotesSession as GClass28).gclass92_0.MobilePercent.ToString());
				}
				checkBox_16.Checked = (fxsession_0.QuotesSession as GClass28).gclass92_0.WebEnabled;
				if (checkBox_16.Checked)
				{
					comboBox_17.SelectedIndex = comboBox_17.Items.IndexOf((fxsession_0.QuotesSession as GClass28).gclass92_0.WebPercent.ToString());
				}
				checkBox_15.Checked = (fxsession_0.QuotesSession as GClass28).gclass92_0.SignalEnabled;
				if (checkBox_15.Checked)
				{
					comboBox_16.SelectedIndex = comboBox_16.Items.IndexOf((fxsession_0.QuotesSession as GClass28).gclass92_0.SignalPercent.ToString());
				}
				numericUpDown_14.Value = (fxsession_0.QuotesSession as GClass28).gclass92_0.ExpertId;
			}
		}
		if (fxsession_0.quoteConnectionType == SessionType.MT5)
		{
			tabPage_8.Parent = tabControl_0;
			comboBox_1.Enabled = false;
			comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(Class439.smethod_0(-435298520));
			textBox_31.Text = (fxsession_0.QuotesSession as GClass31).ulong_0.ToString();
			textBox_30.Text = (fxsession_0.QuotesSession as GClass31).string_2;
			textBox_29.Text = (fxsession_0.QuotesSession as GClass31).Host;
			numericUpDown_8.Value = (fxsession_0.QuotesSession as GClass31).int_1;
			textBox_34.Text = (fxsession_0.QuotesSession as GClass31).string_4;
			comboBox_9.SelectedItem = (fxsession_0.QuotesSession as GClass31).mt5ConnectionType_0.ToString();
			comboBox_8.SelectedItem = (fxsession_0.QuotesSession as GClass31).fillType_0.ToString();
			comboBox_15.SelectedItem = (fxsession_0.QuotesSession as GClass31).mt5ExecutionType_0.ToString();
			numericUpDown_7.Value = (fxsession_0.QuotesSession as GClass31).int_0;
			dataGridView_1.Rows.Clear();
			for (int k = 0; k < (fxsession_0.QuotesSession as GClass31).indicesList.Count; k++)
			{
				GClass36 gClass3 = (fxsession_0.QuotesSession as GClass31).indicesList[k];
				dataGridView_1.Rows.Add();
				dataGridView_1.Rows[k].Cells[0].Value = gClass3.string_0;
				dataGridView_1.Rows[k].Cells[1].Value = gClass3.string_1;
				dataGridView_1.Rows[k].Cells[2].Value = gClass3.double_0.ToString(Class439.smethod_0(-435391441));
			}
			if (tabPage_13.Parent != null)
			{
				checkBox_20.Checked = (fxsession_0.QuotesSession as GClass31).gclass92_0.enabled;
				checkBox_19.Checked = (fxsession_0.QuotesSession as GClass31).gclass92_0.ManualEnabled;
				if (checkBox_19.Checked)
				{
					comboBox_20.SelectedIndex = comboBox_20.Items.IndexOf((fxsession_0.QuotesSession as GClass31).gclass92_0.ManualPercent.ToString());
				}
				checkBox_18.Checked = (fxsession_0.QuotesSession as GClass31).gclass92_0.ExpertEnabled;
				if (checkBox_18.Checked)
				{
					comboBox_19.SelectedIndex = comboBox_19.Items.IndexOf((fxsession_0.QuotesSession as GClass31).gclass92_0.ExpertPercent.ToString());
				}
				checkBox_17.Checked = (fxsession_0.QuotesSession as GClass31).gclass92_0.MobileEnabled;
				if (checkBox_17.Checked)
				{
					comboBox_18.SelectedIndex = comboBox_18.Items.IndexOf((fxsession_0.QuotesSession as GClass31).gclass92_0.MobilePercent.ToString());
				}
				checkBox_16.Checked = (fxsession_0.QuotesSession as GClass31).gclass92_0.WebEnabled;
				if (checkBox_16.Checked)
				{
					comboBox_17.SelectedIndex = comboBox_17.Items.IndexOf((fxsession_0.QuotesSession as GClass31).gclass92_0.WebPercent.ToString());
				}
				checkBox_15.Checked = (fxsession_0.QuotesSession as GClass31).gclass92_0.SignalEnabled;
				if (checkBox_15.Checked)
				{
					comboBox_16.SelectedIndex = comboBox_16.Items.IndexOf((fxsession_0.QuotesSession as GClass31).gclass92_0.SignalPercent.ToString());
				}
				numericUpDown_14.Value = (fxsession_0.QuotesSession as GClass31).gclass92_0.ExpertId;
			}
		}
		if (fxsession_0.tradeConnectionType == SessionType.CRYPTO_REST)
		{
			tabPage_5.Parent = tabControl_0;
			comboBox_5.SelectedItem = (fxsession_0.TradeSession as Class485).method_15();
			textBox_20.Text = (fxsession_0.TradeSession as Class485).method_4();
			textBox_21.Text = (fxsession_0.TradeSession as Class485).method_6();
			textBox_22.Text = (fxsession_0.TradeSession as Class485).method_8();
			numericUpDown_4.Value = (fxsession_0.TradeSession as Class485).method_0();
		}
		TL_Load();
		DX_Load();
		BN_Load();
		PS_Load();
	}

	private bool method_4()
	{
		int num = 0;
		if (checkBox_19.Checked)
		{
			if (comboBox_20.SelectedItem == null)
			{
				return false;
			}
			num += int.Parse(comboBox_20.SelectedItem.ToString());
		}
		if (checkBox_18.Checked)
		{
			if (comboBox_19.SelectedItem == null)
			{
				return false;
			}
			num += int.Parse(comboBox_19.SelectedItem.ToString());
		}
		if (checkBox_17.Checked)
		{
			if (comboBox_18.SelectedItem == null)
			{
				return false;
			}
			num += int.Parse(comboBox_18.SelectedItem.ToString());
		}
		if (checkBox_16.Checked)
		{
			if (comboBox_17.SelectedItem == null)
			{
				return false;
			}
			num += int.Parse(comboBox_17.SelectedItem.ToString());
		}
		if (checkBox_15.Checked)
		{
			if (comboBox_16.SelectedItem == null)
			{
				return false;
			}
			num += int.Parse(comboBox_16.SelectedItem.ToString());
		}
		if (num != 100)
		{
			return false;
		}
		return true;
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (textBox_14.Text == string.Empty)
		{
			MessageBox.Show(Class439.smethod_0(-435298566));
			textBox_14.Focus();
			return;
		}
		if (tabPage_13.Parent != null && checkBox_20.Checked && !method_4())
		{
			MessageBox.Show(Class439.smethod_0(-435298599));
			return;
		}
		if (!comboBox_11.Text.EndsWith(Class439.smethod_0(-435298709)))
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298714)));
			tabControl_0.SelectedTab = tabPage_3;
			comboBox_11.Focus();
			return;
		}
		if (comboBox_0.SelectedIndex == -1)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435365976)));
			return;
		}
		if (comboBox_1.SelectedIndex == -1)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298692)));
			return;
		}
		if (!TL_Validate() || !DX_Validate() || !BN_Validate() || !PS_Validate())
		{
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435357577) && comboBox_2.SelectedIndex == -1)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298742)));
			return;
		}
		if (comboBox_1.Text == Class439.smethod_0(-435357577) && comboBox_3.SelectedIndex == -1)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298752)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298478) && textBox_17.Text == string.Empty)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298722)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298478) && textBox_18.Text == string.Empty)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298732)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298478) && textBox_15.Text == string.Empty)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298782)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298478) && comboBox_12.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298760)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298520) && textBox_30.Text == string.Empty)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298722)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298520) && textBox_31.Text == string.Empty)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298732)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298520) && textBox_29.Text == string.Empty)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298782)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298520) && comboBox_9.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298760)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298520) && comboBox_8.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298762)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298520) && comboBox_15.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298762)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298436) && textBox_33.Text == string.Empty)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298804)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435357577) && (textBox_0.Text == string.Empty || textBox_6.Text == string.Empty || textBox_4.Text == string.Empty))
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298790)));
			return;
		}
		if (comboBox_1.Text == Class439.smethod_0(-435357577) && (textBox_13.Text == string.Empty || textBox_13.Text == string.Empty || textBox_10.Text == string.Empty || textBox_8.Text == string.Empty))
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298800)));
			return;
		}
		if (comboBox_1.Text == Class439.smethod_0(-435298522) && (WebAPIProvider)comboBox_5.SelectedItem == WebAPIProvider.GDAX && textBox_22.Text == string.Empty)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435306002)));
			return;
		}
		if (comboBox_1.Text == Class439.smethod_0(-435298522) && (WebAPIProvider)comboBox_5.SelectedItem == WebAPIProvider.BITSTAMP && textBox_22.Text == string.Empty)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435306012)));
			return;
		}
		if (comboBox_1.Text == Class439.smethod_0(-435298522) && (WebAPIProvider)comboBox_5.SelectedItem == WebAPIProvider.BITFINEX_V2)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435305998)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298522) && ((WebAPIProvider)comboBox_6.SelectedItem == WebAPIProvider.BITFINEX_V1 || (WebAPIProvider)comboBox_6.SelectedItem == WebAPIProvider.BITFINEX_V2))
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435306040)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298522) && (WebAPIProvider)comboBox_6.SelectedItem == WebAPIProvider.BITSTAMP)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435306042)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298522) && (WebAPIProvider)comboBox_6.SelectedItem == WebAPIProvider.GDAX)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435306020)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298522) && (WebAPIProvider)comboBox_6.SelectedItem == WebAPIProvider.BINANCE)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435306070)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298522) && (WebAPIProvider)comboBox_6.SelectedItem == WebAPIProvider.BITMEX)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435306080)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298522) && (WebAPIProvider)comboBox_6.SelectedItem == WebAPIProvider.HUOBI)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435306050)));
			return;
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298508) && (CryptoWebSocketExchange)comboBox_7.SelectedItem == CryptoWebSocketExchange.WS_CEX_IO)
		{
			if (textBox_24.Text == string.Empty)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435306060)));
				return;
			}
			if (textBox_23.Text == string.Empty)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435306110)));
				return;
			}
			if (textBox_27.Text == string.Empty)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435306088)));
				return;
			}
		}
		if (dataGridView_0.RowCount > 0 && dataGridView_0.Rows[0].Cells[1].Value != null)
		{
			method_5(comboBox_11.Text, dataGridView_0);
		}
		base.DialogResult = DialogResult.OK;
	}

	private void textBox_14_TextChanged(object sender, EventArgs e)
	{
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void comboBox_2_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (comboBox_0.Text == Class439.smethod_0(-435357577) && comboBox_11.Text == string.Empty)
		{
			comboBox_11.Text = comboBox_2.Text + Class439.smethod_0(-435298709);
		}
	}

	private void comboBox_3_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void button_4_Click(object sender, EventArgs e)
	{
		if (File.Exists(comboBox_11.Text))
		{
			method_6(comboBox_11.Text, dataGridView_0, (fxsession_0.QuotesSession == null) ? null : (fxsession_0.QuotesSession as GInterface0).SymbolsList);
		}
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		method_5(comboBox_11.Text, dataGridView_0);
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		if (openFileDialog_0.ShowDialog() == DialogResult.OK)
		{
			comboBox_11.Text = openFileDialog_0.FileName;
		}
	}

	private void method_5(string string_3, DataGridView dataGridView_2)
	{
		string text = string.Empty;
		if (string_3 == string.Empty)
		{
			return;
		}
		for (int i = 0; i < dataGridView_2.RowCount - 1; i++)
		{
			text = text + dataGridView_2.Rows[i].Cells[1].Value?.ToString() + Class439.smethod_0(-435414108) + dataGridView_2.Rows[i].Cells[2].Value?.ToString() + Class439.smethod_0(-435306090) + dataGridView_2.Rows[i].Cells[3].Value?.ToString() + Class439.smethod_0(-435405166);
		}
		try
		{
			File.WriteAllText(string_3, text, Encoding.Unicode);
		}
		catch (Exception ex)
		{
			MessageBox.Show(Class439.smethod_0(-435306132) + ex.Message);
		}
	}

	private void method_6(string string_3, DataGridView dataGridView_2, FXSymbolList fxsymbolList_0)
	{
		if (!File.Exists(string_3))
		{
			return;
		}
		Encoding encoding = GClass25.smethod_0(string_3);
		string[] array = File.ReadAllLines(string_3, encoding);
		dataGridView_2.RowCount = 1;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split(',');
			try
			{
				int index = dataGridView_2.Rows.Add();
				dataGridView_2.Rows[index].Cells[1].Value = array3[0];
				dataGridView_2.Rows[index].Cells[2].Value = array3[1];
				dataGridView_2.Rows[index].Cells[3].Value = array3[3];
				if (fxsymbolList_0 != null)
				{
					dataGridView_2.Rows[index].Cells[0].Value = fxsymbolList_0.GetSymbolByName(array3[1]) != null;
				}
				else
				{
					dataGridView_2.Rows[index].Cells[0].Value = false;
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void textBox_15_DoubleClick(object sender, EventArgs e)
	{
		if (gclass35_0.Count == 0)
		{
			Cursor.Current = Cursors.WaitCursor;
			comboBox_4.Items.Clear();
			gclass35_0.method_0(0);
			foreach (GClass12 item in gclass35_0)
			{
				comboBox_4.Items.Add(item.string_0);
			}
			Cursor.Current = Cursors.Default;
		}
		comboBox_4.Visible = true;
		base.ActiveControl = comboBox_4;
		comboBox_4.DroppedDown = true;
	}

	private void comboBox_4_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass12 gClass = gclass35_0.FirstOrDefault(method_10);
		if (gClass != null)
		{
			textBox_15.Text = gClass.string_1;
			numericUpDown_2.Value = gClass.int_0;
		}
	}

	private void method_7(object sender, EventArgs e)
	{
	}

	private void method_8(object sender, KeyEventArgs e)
	{
	}

	private void comboBox_10_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			(sender as ComboBox).Visible = false;
		}
	}

	private void comboBox_6_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void comboBox_5_SelectedIndexChanged(object sender, EventArgs e)
	{
		if ((WebAPIProvider)comboBox_5.SelectedValue == WebAPIProvider.BYBIT_USDT_PERPERTUAL)
		{
			// Bybit needs no passphrase: this field chooses the server instead (BybitServers.cs): empty = Bybit,
			// hyro = HyroTrader simulator, demo, testnet, or an https:// address.
			label_34.Visible = true;
			textBox_22.Visible = true;
			label_34.Text = "Server";
			return;
		}
		if ((WebAPIProvider)comboBox_5.SelectedValue == WebAPIProvider.BITSTAMP)
		{
			label_34.Visible = true;
			textBox_22.Visible = true;
			label_34.Text = Class439.smethod_0(-435306172);
		}
		else if ((WebAPIProvider)comboBox_5.SelectedValue != WebAPIProvider.GDAX && (WebAPIProvider)comboBox_5.SelectedValue != WebAPIProvider.OKEX_V5 && (WebAPIProvider)comboBox_5.SelectedValue != WebAPIProvider.KUKOIN_FUTURES && (WebAPIProvider)comboBox_5.SelectedValue != WebAPIProvider.POLONIEX_FUTURES)
		{
			if ((WebAPIProvider)comboBox_5.SelectedValue == WebAPIProvider.CEX_IO)
			{
				label_34.Visible = true;
				textBox_22.Visible = true;
				label_34.Text = Class439.smethod_0(-435306181);
			}
			else
			{
				label_34.Visible = false;
				textBox_22.Visible = false;
			}
		}
		else
		{
			label_34.Visible = true;
			textBox_22.Visible = true;
			label_34.Text = Class439.smethod_0(-435306198);
		}
	}

	private void checkBox_2_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_2.Checked)
		{
			textBox_17.PasswordChar = '\0';
		}
		else
		{
			textBox_17.PasswordChar = '*';
		}
	}

	private void checkBox_3_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_3.Checked)
		{
			textBox_11.PasswordChar = '\0';
		}
		else
		{
			textBox_11.PasswordChar = '*';
		}
	}

	private void checkBox_4_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_4.Checked)
		{
			textBox_2.PasswordChar = '\0';
		}
		else
		{
			textBox_2.PasswordChar = '*';
		}
	}

	private void comboBox_7_SelectedIndexChanged(object sender, EventArgs e)
	{
		bool visible = false;
		if (comboBox_7.Text == Class439.smethod_0(-435306187) || comboBox_7.Text == Class439.smethod_0(-435306235) || comboBox_7.Text == Class439.smethod_0(-435306270))
		{
			visible = true;
		}
		textBox_24.Visible = visible;
		textBox_23.Visible = visible;
		textBox_27.Visible = visible;
		label_36.Visible = visible;
		label_37.Visible = visible;
		label_40.Visible = visible;
		label_36.Text = Class439.smethod_0(-435306244);
		if (comboBox_7.Text == Class439.smethod_0(-435306235))
		{
			label_36.Text = Class439.smethod_0(-435306291);
			textBox_27.Visible = false;
			label_40.Visible = false;
		}
		label_37.Text = gclass57_0.method_3(Class439.smethod_0(-435298379));
		if (comboBox_7.Text == "WS_BYBIT_USDT_PERPETUAL")
		{
			// Bybit's public stream needs no API key: this field chooses the server instead (BybitServers.cs): empty = Bybit,
			// hyro = HyroTrader simulator, testnet, or a wss:// address.
			textBox_24.Visible = true;
			label_37.Visible = true;
			label_37.Text = "Server";
		}
	}

	private void label_2_DoubleClick(object sender, EventArgs e)
	{
		checkBox_5.Visible = true;
	}

	private void button_5_Click(object sender, EventArgs e)
	{
		saveFileDialog_0.FileName = textBox_14.Text + Class439.smethod_0(-435306280);
		if (saveFileDialog_0.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435306324));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(Class439.smethod_0(-435306308) + textBox_14.Text);
		stringBuilder.AppendLine(Class439.smethod_0(-435306360));
		stringBuilder.AppendLine(Class439.smethod_0(-435306348) + comboBox_0.Text);
		stringBuilder.AppendLine(Class439.smethod_0(-435306400) + comboBox_11.Text);
		string text = string.Empty;
		for (int i = 0; i < dataGridView_0.RowCount; i++)
		{
			if (dataGridView_0.Rows[i].Cells[0] is DataGridViewCheckBoxCell { Value: not null } dataGridViewCheckBoxCell && (bool)dataGridViewCheckBoxCell.Value)
			{
				text = text + dataGridView_0.Rows[i].Cells[2].Value.ToString() + Class439.smethod_0(-435414108);
			}
		}
		stringBuilder.AppendLine(Class439.smethod_0(-435306422) + text);
		if (comboBox_0.Text == Class439.smethod_0(-435357577))
		{
			stringBuilder.AppendLine(Class439.smethod_0(-435306427) + comboBox_2.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306412) + textBox_0.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306464) + numericUpDown_0.Value);
			stringBuilder.AppendLine(Class439.smethod_0(-435306436) + checkBox_0.Checked);
			stringBuilder.AppendLine(Class439.smethod_0(-435306485) + textBox_1.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306469) + textBox_2.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305493) + textBox_6.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305473) + textBox_4.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305533) + textBox_5.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305514) + textBox_3.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305563) + textBox_26.Text);
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298478))
		{
			stringBuilder.AppendLine(Class439.smethod_0(-435306412) + textBox_15.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306464) + numericUpDown_2.Value);
			stringBuilder.AppendLine(Class439.smethod_0(-435306485) + textBox_18.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306469) + textBox_17.Text);
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298520))
		{
			stringBuilder.AppendLine(Class439.smethod_0(-435306412) + textBox_29.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306464) + numericUpDown_8.Value);
			stringBuilder.AppendLine(Class439.smethod_0(-435306485) + textBox_31.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306469) + textBox_30.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305548) + (MT5ConnectionType)Enum.Parse(typeof(MT5ConnectionType), comboBox_9.SelectedItem.ToString()));
			stringBuilder.AppendLine(Class439.smethod_0(-435305570) + (FillType)Enum.Parse(typeof(FillType), comboBox_8.SelectedItem.ToString()));
			stringBuilder.AppendLine(Class439.smethod_0(-435305619) + numericUpDown_7.Value);
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298522))
		{
			stringBuilder.AppendLine(Class439.smethod_0(-435305613) + comboBox_6.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305661) + numericUpDown_3.Value);
		}
		if (comboBox_0.Text == Class439.smethod_0(-435298508))
		{
			stringBuilder.AppendLine(Class439.smethod_0(-435305613) + comboBox_7.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305686) + textBox_24.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305692) + textBox_23.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305675) + textBox_27.Text);
		}
		stringBuilder.AppendLine(Class439.smethod_0(-435305701));
		stringBuilder.AppendLine(Class439.smethod_0(-435306348) + comboBox_1.Text);
		if (comboBox_1.Text == Class439.smethod_0(-435357577))
		{
			stringBuilder.AppendLine(Class439.smethod_0(-435306427) + comboBox_3.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306412) + textBox_13.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306464) + numericUpDown_1.Value);
			stringBuilder.AppendLine(Class439.smethod_0(-435306436) + checkBox_1.Checked);
			stringBuilder.AppendLine(Class439.smethod_0(-435306485) + textBox_12.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306469) + textBox_11.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305493) + textBox_10.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305473) + textBox_8.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305533) + textBox_9.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305514) + textBox_7.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305563) + textBox_25.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305757) + checkBox_6.Checked);
		}
		if (comboBox_1.Text == Class439.smethod_0(-435298478))
		{
			stringBuilder.AppendLine(Class439.smethod_0(-435306412) + textBox_15.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306464) + numericUpDown_2.Value);
			stringBuilder.AppendLine(Class439.smethod_0(-435306485) + textBox_18.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306469) + textBox_17.Text);
		}
		if (comboBox_1.Text == Class439.smethod_0(-435298520))
		{
			stringBuilder.AppendLine(Class439.smethod_0(-435306412) + textBox_29.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306464) + numericUpDown_8.Value);
			stringBuilder.AppendLine(Class439.smethod_0(-435306485) + textBox_31.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435306469) + textBox_30.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305548) + (MT5ConnectionType)Enum.Parse(typeof(MT5ConnectionType), comboBox_9.SelectedItem.ToString()));
			stringBuilder.AppendLine(Class439.smethod_0(-435305570) + (FillType)Enum.Parse(typeof(FillType), comboBox_8.SelectedItem.ToString()));
			stringBuilder.AppendLine(Class439.smethod_0(-435305619) + numericUpDown_7.Value);
		}
		if (comboBox_1.Text == Class439.smethod_0(-435298522))
		{
			stringBuilder.AppendLine(Class439.smethod_0(-435305613) + comboBox_5.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305661) + numericUpDown_4.Value);
			stringBuilder.AppendLine(Class439.smethod_0(-435305686) + textBox_20.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305692) + textBox_21.Text);
			stringBuilder.AppendLine(Class439.smethod_0(-435305675) + textBox_22.Text);
		}
		File.WriteAllText(saveFileDialog_0.FileName, stringBuilder.ToString());
	}

	private void button_6_Click(object sender, EventArgs e)
	{
		if (openFileDialog_1.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		try
		{
			GClass14 gClass = new GClass14(openFileDialog_1.FileName);
			textBox_14.Text = gClass.method_0(Class439.smethod_0(-435305742), Class439.smethod_0(-435359983));
			comboBox_0.SelectedIndex = comboBox_0.Items.IndexOf(gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435386416)));
			comboBox_11.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305814));
			button_4_Click(null, null);
			string[] array = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305793)).Split(',');
			foreach (string text in array)
			{
				for (int j = 0; j < dataGridView_0.RowCount - 1; j++)
				{
					if (dataGridView_0.Rows[j].Cells[2].Value.ToString() == text)
					{
						(dataGridView_0.Rows[j].Cells[0] as DataGridViewCheckBoxCell).Value = true;
					}
				}
			}
			if (comboBox_0.Text == Class439.smethod_0(-435357577))
			{
				comboBox_2.SelectedItem = Enum.Parse(typeof(FIXProvider), gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305847)));
				textBox_0.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435306291));
				numericUpDown_0.Value = int.Parse(gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305829)));
				checkBox_0.Checked = bool.Parse(gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305834)));
				textBox_1.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305876));
				textBox_2.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435388141));
				textBox_6.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305857));
				textBox_4.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305918));
				textBox_5.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305903));
				textBox_3.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305945));
				textBox_26.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305931));
			}
			if (comboBox_0.Text == Class439.smethod_0(-435298478))
			{
				textBox_15.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435306291));
				numericUpDown_2.Value = int.Parse(gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305829)));
				textBox_18.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305876));
				textBox_17.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435388141));
			}
			if (comboBox_0.Text == Class439.smethod_0(-435298520))
			{
				textBox_29.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435306291));
				numericUpDown_8.Value = int.Parse(gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305829)));
				textBox_31.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305876));
				textBox_30.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435388141));
				comboBox_9.SelectedItem = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435305977));
				comboBox_8.SelectedItem = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435304984));
				numericUpDown_7.Value = int.Parse(gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435304962)));
			}
			if (comboBox_0.Text == Class439.smethod_0(-435298522))
			{
				comboBox_6.SelectedItem = Enum.Parse(typeof(WebAPIProvider), gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435406351)));
				numericUpDown_3.Value = int.Parse(gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435389092)));
			}
			if (comboBox_0.Text == Class439.smethod_0(-435298508))
			{
				comboBox_7.SelectedItem = Enum.Parse(typeof(CryptoWebSocketExchange), gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435406351)));
				textBox_24.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435389369));
				textBox_23.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435389133));
				textBox_27.Text = gClass.method_0(Class439.smethod_0(-435305780), Class439.smethod_0(-435306198));
			}
			comboBox_1.SelectedIndex = comboBox_1.Items.IndexOf(gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435386416)));
			if (comboBox_1.Text == Class439.smethod_0(-435357577))
			{
				comboBox_3.SelectedItem = Enum.Parse(typeof(FIXProvider), gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305847)));
				textBox_13.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435306291));
				numericUpDown_1.Value = int.Parse(gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305829)));
				checkBox_1.Checked = bool.Parse(gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305834)));
				textBox_12.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305876));
				textBox_11.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435388141));
				textBox_10.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305857));
				textBox_8.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305918));
				textBox_9.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305903));
				textBox_7.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305945));
				textBox_25.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305931));
				checkBox_6.Checked = bool.Parse(gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305007)));
			}
			if (comboBox_1.Text == Class439.smethod_0(-435298478))
			{
				textBox_15.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435306291));
				numericUpDown_2.Value = int.Parse(gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305829)));
				textBox_18.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435305876));
				textBox_17.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435388141));
			}
			if (comboBox_1.Text == Class439.smethod_0(-435298522))
			{
				comboBox_5.SelectedItem = Enum.Parse(typeof(WebAPIProvider), gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435406351)));
				numericUpDown_4.Value = int.Parse(gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435389092)));
				textBox_20.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435389369));
				textBox_21.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435389133));
				textBox_20.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435389369));
				textBox_22.Text = gClass.method_0(Class439.smethod_0(-435305009), Class439.smethod_0(-435306198));
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(Class439.smethod_0(-435305053) + ex.Message);
		}
	}

	private void button_7_Click(object sender, EventArgs e)
	{
		if (fxsession_0 == null)
		{
			MessageBox.Show(Class439.smethod_0(-435305073));
		}
		else if (!(fxsession_0.QuotesSession is GClass28))
		{
			MessageBox.Show(Class439.smethod_0(-435305073));
		}
		else if ((fxsession_0.QuotesSession as GClass28).quoteClient_0 == null)
		{
			MessageBox.Show(Class439.smethod_0(-435305073));
		}
		else if ((fxsession_0.QuotesSession as GClass28).Status != 0)
		{
			MessageBox.Show(Class439.smethod_0(-435305073));
		}
		else
		{
			(fxsession_0.QuotesSession as GClass28).double_1 = (fxsession_0.QuotesSession as GClass28).quoteClient_0.AccountEquity;
		}
	}

	private void comboBox_10_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass12 gClass = gclass35_1.FirstOrDefault(method_11);
		if (gClass != null)
		{
			textBox_29.Text = gClass.string_1;
			numericUpDown_8.Value = gClass.int_0;
		}
	}

	private void textBox_29_DoubleClick(object sender, EventArgs e)
	{
		if (gclass35_1.Count == 0)
		{
			Cursor.Current = Cursors.WaitCursor;
			comboBox_10.Items.Clear();
			gclass35_1.method_0(1);
			foreach (GClass12 item in gclass35_1)
			{
				comboBox_10.Items.Add(item.string_0);
			}
			Cursor.Current = Cursors.Default;
		}
		comboBox_10.Visible = true;
		base.ActiveControl = comboBox_10;
		comboBox_10.DroppedDown = true;
	}

	private void checkBox_10_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_10.Checked)
		{
			textBox_30.PasswordChar = '\0';
		}
		else
		{
			textBox_30.PasswordChar = '*';
		}
	}

	private void button_8_Click(object sender, EventArgs e)
	{
		if (File.Exists(comboBox_11.Text))
		{
			method_6(comboBox_11.Text, dataGridView_0, (fxsession_0.QuotesSession == null) ? null : (fxsession_0.QuotesSession as GInterface0).SymbolsList);
			for (int i = 0; i < dataGridView_0.RowCount - 1; i++)
			{
				dataGridView_0.Rows[i].Cells[2].Value = dataGridView_0.Rows[i].Cells[2].Value.ToString() + textBox_35.Text;
			}
			comboBox_11.Text = (comboBox_11.Text.Replace(Class439.smethod_0(-435298709), string.Empty) + Class439.smethod_0(-435413699) + textBox_35.Text).Replace(Class439.smethod_0(-435407579), string.Empty).Replace(Class439.smethod_0(-435406277), string.Empty).Replace(Class439.smethod_0(-435389691), string.Empty)
				.Replace(Class439.smethod_0(-435412735), string.Empty) + Class439.smethod_0(-435298709);
			method_5(comboBox_11.Text, dataGridView_0);
		}
		else
		{
			MessageBox.Show(Class439.smethod_0(-435305109));
		}
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		bool flag = sender == toolStripMenuItem_0;
		for (int i = 0; i < dataGridView_0.RowCount - 1; i++)
		{
			dataGridView_0.Rows[i].Cells[0].Value = flag;
		}
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < dataGridView_0.RowCount - 1; i++)
		{
			if (dataGridView_0.Rows[i].Cells[2].Value != null)
			{
				dataGridView_0.Rows[i].Cells[0].Value = dataGridView_0.Rows[i].Cells[2].Value != null && dataGridView_0.Rows[i].Cells[2].Value.ToString().Length >= 6 && string_2.Contains(dataGridView_0.Rows[i].Cells[2].Value.ToString().Replace(Class439.smethod_0(-435412735), string.Empty).ToUpper()
					.Substring(0, 6));
			}
		}
	}

	private void comboBox_12_SelectedIndexChanged(object sender, EventArgs e)
	{
		comboBox_13.Visible = comboBox_12.SelectedIndex == 1;
		textBox_38.Visible = comboBox_12.SelectedIndex == 1;
		textBox_37.Visible = comboBox_12.SelectedIndex == 1;
		textBox_36.Visible = comboBox_12.SelectedIndex == 1;
		textBox_39.Visible = comboBox_12.SelectedIndex == 1;
		numericUpDown_13.Visible = comboBox_12.SelectedIndex == 1;
		label_65.Visible = comboBox_12.SelectedIndex == 1;
		label_64.Visible = comboBox_12.SelectedIndex == 1;
		label_63.Visible = comboBox_12.SelectedIndex == 1;
		label_62.Visible = comboBox_12.SelectedIndex == 1;
		label_66.Visible = comboBox_12.SelectedIndex == 1;
		label_67.Visible = comboBox_12.SelectedIndex == 1;
	}

	private void checkBox_11_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_11.Checked)
		{
			textBox_40.PasswordChar = '\0';
		}
		else
		{
			textBox_40.PasswordChar = '*';
		}
	}

	private void linkLabel_0_Click(object sender, EventArgs e)
	{
		Process.Start(((LinkLabel)sender).Text);
	}

	private void button_10_Click(object sender, EventArgs e)
	{
		dataGridView_1.Rows.Add();
	}

	private void button_9_Click(object sender, EventArgs e)
	{
		if (dataGridView_1.SelectedRows.Count != 0)
		{
			int index = dataGridView_1.SelectedRows[0].Index;
			dataGridView_1.Rows.RemoveAt(index);
		}
	}

	private void button_11_Click(object sender, EventArgs e)
	{
		if (openFileDialog_2.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		Encoding encoding = GClass25.smethod_0(openFileDialog_2.FileName);
		string[] array = File.ReadAllLines(openFileDialog_2.FileName, encoding);
		dataGridView_1.RowCount = 1;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split(',');
			try
			{
				int index = dataGridView_1.Rows.Add();
				dataGridView_1.Rows[index].Cells[0].Value = array3[0];
				dataGridView_1.Rows[index].Cells[1].Value = array3[1];
			}
			catch (Exception)
			{
			}
		}
	}

	private void button_12_Click(object sender, EventArgs e)
	{
		if (saveFileDialog_1.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string fileName = saveFileDialog_1.FileName;
		if (fileName == string.Empty)
		{
			return;
		}
		string text = string.Empty;
		for (int i = 0; i < dataGridView_1.RowCount - 1; i++)
		{
			text = text + dataGridView_1.Rows[i].Cells[0].Value?.ToString() + Class439.smethod_0(-435414108) + dataGridView_1.Rows[i].Cells[1].Value?.ToString() + Class439.smethod_0(-435405166);
		}
		try
		{
			File.WriteAllText(fileName, text, Encoding.Unicode);
		}
		catch (Exception ex)
		{
			MessageBox.Show(Class439.smethod_0(-435306132) + ex.Message);
		}
	}

	private void toolStripMenuItem_3_Click(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedCells.Count != 0)
		{
			string text = dataGridView_0.Rows[dataGridView_0.SelectedCells[0].RowIndex].Cells[2].Value.ToString();
			string text2 = GClass36.smethod_0(text);
			dataGridView_1.Rows.Add(text, text2, Class439.smethod_0(-435408758));
		}
	}

	private void toolStripMenuItem_4_Click(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedCells.Count == 0)
		{
			return;
		}
		try
		{
			dataGridView_0.Rows.RemoveAt(dataGridView_0.SelectedCells[0].RowIndex);
		}
		catch
		{
		}
	}

	private void checkBox_20_CheckedChanged(object sender, EventArgs e)
	{
		foreach (Control control in tabPage_13.Controls)
		{
			if (control != checkBox_20)
			{
				control.Enabled = checkBox_20.Checked;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_9()
	{
		icontainer_0 = new Container();
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm43));
		label_0 = new Label();
		comboBox_0 = new ComboBox();
		tabControl_0 = new TabControl();
		tabPage_10 = new TabPage();
		checkBox_14 = new CheckBox();
		checkBox_13 = new CheckBox();
		label_58 = new Label();
		label_57 = new Label();
		numericUpDown_11 = new NumericUpDown();
		label_56 = new Label();
		numericUpDown_10 = new NumericUpDown();
		checkBox_8 = new CheckBox();
		tabPage_3 = new TabPage();
		textBox_35 = new TextBox();
		label_60 = new Label();
		button_8 = new Button();
		comboBox_11 = new ComboBox();
		dataGridView_0 = new DataGridView();
		dataGridViewCheckBoxColumn_0 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		toolStripMenuItem_2 = new ToolStripMenuItem();
		toolStripMenuItem_3 = new ToolStripMenuItem();
		toolStripMenuItem_4 = new ToolStripMenuItem();
		button_4 = new Button();
		button_3 = new Button();
		button_2 = new Button();
		label_21 = new Label();
		tabPage_12 = new TabPage();
		button_11 = new Button();
		button_12 = new Button();
		button_9 = new Button();
		button_10 = new Button();
		dataGridView_1 = new DataGridView();
		dataGridViewTextBoxColumn_3 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_0 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_4 = new DataGridViewTextBoxColumn();
		tabPage_0 = new TabPage();
		checkBox_5 = new CheckBox();
		label_39 = new Label();
		textBox_26 = new TextBox();
		checkBox_4 = new CheckBox();
		label_8 = new Label();
		textBox_3 = new TextBox();
		label_9 = new Label();
		textBox_4 = new TextBox();
		label_10 = new Label();
		textBox_5 = new TextBox();
		label_11 = new Label();
		textBox_6 = new TextBox();
		label_7 = new Label();
		textBox_2 = new TextBox();
		checkBox_0 = new CheckBox();
		label_6 = new Label();
		textBox_1 = new TextBox();
		numericUpDown_0 = new NumericUpDown();
		label_4 = new Label();
		textBox_0 = new TextBox();
		label_5 = new Label();
		comboBox_2 = new ComboBox();
		label_2 = new Label();
		tabPage_1 = new TabPage();
		checkBox_6 = new CheckBox();
		label_38 = new Label();
		textBox_25 = new TextBox();
		checkBox_3 = new CheckBox();
		label_12 = new Label();
		textBox_7 = new TextBox();
		label_13 = new Label();
		textBox_8 = new TextBox();
		label_14 = new Label();
		textBox_9 = new TextBox();
		label_15 = new Label();
		textBox_10 = new TextBox();
		label_16 = new Label();
		textBox_11 = new TextBox();
		checkBox_1 = new CheckBox();
		label_17 = new Label();
		textBox_12 = new TextBox();
		numericUpDown_1 = new NumericUpDown();
		label_18 = new Label();
		textBox_13 = new TextBox();
		label_19 = new Label();
		comboBox_3 = new ComboBox();
		label_3 = new Label();
		tabPage_2 = new TabPage();
		numericUpDown_13 = new NumericUpDown();
		label_67 = new Label();
		textBox_39 = new TextBox();
		label_66 = new Label();
		textBox_36 = new TextBox();
		label_62 = new Label();
		textBox_37 = new TextBox();
		label_63 = new Label();
		textBox_38 = new TextBox();
		label_64 = new Label();
		comboBox_13 = new ComboBox();
		label_65 = new Label();
		comboBox_12 = new ComboBox();
		label_61 = new Label();
		label_44 = new Label();
		button_7 = new Button();
		numericUpDown_12 = new NumericUpDown();
		label_59 = new Label();
		checkBox_2 = new CheckBox();
		comboBox_4 = new ComboBox();
		numericUpDown_2 = new NumericUpDown();
		label_22 = new Label();
		textBox_15 = new TextBox();
		label_23 = new Label();
		textBox_16 = new TextBox();
		label_24 = new Label();
		textBox_17 = new TextBox();
		label_25 = new Label();
		textBox_18 = new TextBox();
		label_26 = new Label();
		tabPage_4 = new TabPage();
		comboBox_6 = new ComboBox();
		textBox_19 = new TextBox();
		label_31 = new Label();
		numericUpDown_3 = new NumericUpDown();
		label_29 = new Label();
		label_27 = new Label();
		tabPage_5 = new TabPage();
		textBox_22 = new TextBox();
		label_34 = new Label();
		textBox_21 = new TextBox();
		label_33 = new Label();
		textBox_20 = new TextBox();
		label_32 = new Label();
		numericUpDown_4 = new NumericUpDown();
		label_30 = new Label();
		comboBox_5 = new ComboBox();
		label_28 = new Label();
		tabPage_6 = new TabPage();
		textBox_27 = new TextBox();
		label_40 = new Label();
		textBox_23 = new TextBox();
		label_36 = new Label();
		textBox_24 = new TextBox();
		label_37 = new Label();
		comboBox_7 = new ComboBox();
		label_35 = new Label();
		tabPage_7 = new TabPage();
		numericUpDown_5 = new NumericUpDown();
		label_41 = new Label();
		numericUpDown_6 = new NumericUpDown();
		label_42 = new Label();
		textBox_28 = new TextBox();
		label_43 = new Label();
		tabPage_8 = new TabPage();
		numericUpDown_7 = new NumericUpDown();
		label_45 = new Label();
		groupBox_0 = new GroupBox();
		comboBox_15 = new ComboBox();
		label_72 = new Label();
		checkBox_10 = new CheckBox();
		textBox_34 = new TextBox();
		label_55 = new Label();
		comboBox_8 = new ComboBox();
		label_46 = new Label();
		comboBox_9 = new ComboBox();
		label_47 = new Label();
		comboBox_10 = new ComboBox();
		numericUpDown_8 = new NumericUpDown();
		label_48 = new Label();
		textBox_29 = new TextBox();
		label_49 = new Label();
		textBox_30 = new TextBox();
		label_50 = new Label();
		textBox_31 = new TextBox();
		label_51 = new Label();
		tabPage_9 = new TabPage();
		checkBox_9 = new CheckBox();
		numericUpDown_9 = new NumericUpDown();
		label_52 = new Label();
		textBox_32 = new TextBox();
		label_53 = new Label();
		textBox_33 = new TextBox();
		label_54 = new Label();
		tabPage_11 = new TabPage();
		checkBox_12 = new CheckBox();
		textBox_43 = new TextBox();
		label_73 = new Label();
		comboBox_14 = new ComboBox();
		label_71 = new Label();
		linkLabel_0 = new LinkLabel();
		pictureBox_0 = new PictureBox();
		pictureBox_1 = new PictureBox();
		checkBox_11 = new CheckBox();
		textBox_42 = new TextBox();
		label_70 = new Label();
		textBox_40 = new TextBox();
		label_68 = new Label();
		textBox_41 = new TextBox();
		label_69 = new Label();
		tabPage_13 = new TabPage();
		numericUpDown_14 = new NumericUpDown();
		label_80 = new Label();
		checkBox_20 = new CheckBox();
		label_74 = new Label();
		comboBox_16 = new ComboBox();
		checkBox_15 = new CheckBox();
		label_75 = new Label();
		comboBox_17 = new ComboBox();
		checkBox_16 = new CheckBox();
		label_76 = new Label();
		comboBox_18 = new ComboBox();
		checkBox_17 = new CheckBox();
		label_77 = new Label();
		comboBox_19 = new ComboBox();
		checkBox_18 = new CheckBox();
		label_78 = new Label();
		label_79 = new Label();
		comboBox_20 = new ComboBox();
		checkBox_19 = new CheckBox();
		comboBox_1 = new ComboBox();
		label_1 = new Label();
		button_0 = new Button();
		button_1 = new Button();
		label_20 = new Label();
		textBox_14 = new TextBox();
		openFileDialog_0 = new OpenFileDialog();
		button_5 = new Button();
		button_6 = new Button();
		saveFileDialog_0 = new SaveFileDialog();
		openFileDialog_1 = new OpenFileDialog();
		checkBox_7 = new CheckBox();
		openFileDialog_2 = new OpenFileDialog();
		saveFileDialog_1 = new SaveFileDialog();
		tabControl_0.SuspendLayout();
		tabPage_10.SuspendLayout();
		((ISupportInitialize)numericUpDown_11).BeginInit();
		((ISupportInitialize)numericUpDown_10).BeginInit();
		tabPage_3.SuspendLayout();
		((ISupportInitialize)dataGridView_0).BeginInit();
		contextMenuStrip_0.SuspendLayout();
		tabPage_12.SuspendLayout();
		((ISupportInitialize)dataGridView_1).BeginInit();
		tabPage_0.SuspendLayout();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		tabPage_1.SuspendLayout();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		tabPage_2.SuspendLayout();
		((ISupportInitialize)numericUpDown_13).BeginInit();
		((ISupportInitialize)numericUpDown_12).BeginInit();
		((ISupportInitialize)numericUpDown_2).BeginInit();
		tabPage_4.SuspendLayout();
		((ISupportInitialize)numericUpDown_3).BeginInit();
		tabPage_5.SuspendLayout();
		((ISupportInitialize)numericUpDown_4).BeginInit();
		tabPage_6.SuspendLayout();
		tabPage_7.SuspendLayout();
		((ISupportInitialize)numericUpDown_5).BeginInit();
		((ISupportInitialize)numericUpDown_6).BeginInit();
		tabPage_8.SuspendLayout();
		((ISupportInitialize)numericUpDown_7).BeginInit();
		groupBox_0.SuspendLayout();
		((ISupportInitialize)numericUpDown_8).BeginInit();
		tabPage_9.SuspendLayout();
		((ISupportInitialize)numericUpDown_9).BeginInit();
		tabPage_11.SuspendLayout();
		((ISupportInitialize)pictureBox_0).BeginInit();
		((ISupportInitialize)pictureBox_1).BeginInit();
		tabPage_13.SuspendLayout();
		((ISupportInitialize)numericUpDown_14).BeginInit();
		SuspendLayout();
		label_0.AutoSize = true;
		label_0.Location = new Point(43, 37);
		label_0.Name = Class439.smethod_0(-435305173);
		label_0.Size = new Size(110, 13);
		label_0.TabIndex = 0;
		label_0.Text = Class439.smethod_0(-435305154);
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Items.AddRange(new object[8]
		{
			Class439.smethod_0(-435357577),
			Class439.smethod_0(-435298478),
			Class439.smethod_0(-435298520),
			Class439.smethod_0(-435298522),
			Class439.smethod_0(-435298508),
			Class439.smethod_0(-435298556),
			Class439.smethod_0(-435298436),
			Class439.smethod_0(-435299124)
		});
		comboBox_0.Location = new Point(159, 32);
		comboBox_0.Name = Class439.smethod_0(-435305190);
		comboBox_0.Size = new Size(128, 21);
		comboBox_0.TabIndex = 1;
		comboBox_0.SelectedIndexChanged += comboBox_0_SelectedIndexChanged;
		tabControl_0.Controls.Add(tabPage_10);
		tabControl_0.Controls.Add(tabPage_3);
		tabControl_0.Controls.Add(tabPage_12);
		tabControl_0.Controls.Add(tabPage_0);
		tabControl_0.Controls.Add(tabPage_1);
		tabControl_0.Controls.Add(tabPage_2);
		tabControl_0.Controls.Add(tabPage_4);
		tabControl_0.Controls.Add(tabPage_5);
		tabControl_0.Controls.Add(tabPage_6);
		tabControl_0.Controls.Add(tabPage_7);
		tabControl_0.Controls.Add(tabPage_8);
		tabControl_0.Controls.Add(tabPage_9);
		tabControl_0.Controls.Add(tabPage_11);
		tabControl_0.Controls.Add(tabPage_13);
		tabControl_0.Location = new Point(2, 89);
		tabControl_0.Name = Class439.smethod_0(-435305239);
		tabControl_0.SelectedIndex = 0;
		tabControl_0.Size = new Size(479, 405);
		tabControl_0.TabIndex = 2;
		tabPage_10.Controls.Add(checkBox_14);
		tabPage_10.Controls.Add(checkBox_13);
		tabPage_10.Controls.Add(label_58);
		tabPage_10.Controls.Add(label_57);
		tabPage_10.Controls.Add(numericUpDown_11);
		tabPage_10.Controls.Add(label_56);
		tabPage_10.Controls.Add(numericUpDown_10);
		tabPage_10.Controls.Add(checkBox_8);
		tabPage_10.Location = new Point(4, 22);
		tabPage_10.Name = Class439.smethod_0(-435305220);
		tabPage_10.Padding = new Padding(3);
		tabPage_10.Size = new Size(471, 379);
		tabPage_10.TabIndex = 12;
		tabPage_10.Text = Class439.smethod_0(-435305265);
		tabPage_10.UseVisualStyleBackColor = true;
		checkBox_14.AutoSize = true;
		checkBox_14.Location = new Point(51, 101);
		checkBox_14.Name = Class439.smethod_0(-435305256);
		checkBox_14.Size = new Size(103, 17);
		checkBox_14.TabIndex = 84;
		checkBox_14.Text = Class439.smethod_0(-435305305);
		checkBox_14.UseVisualStyleBackColor = true;
		checkBox_14.Visible = false;
		checkBox_13.AutoSize = true;
		checkBox_13.Location = new Point(51, 78);
		checkBox_13.Name = Class439.smethod_0(-435305332);
		checkBox_13.Size = new Size(112, 17);
		checkBox_13.TabIndex = 6;
		checkBox_13.Text = Class439.smethod_0(-435305327);
		checkBox_13.UseVisualStyleBackColor = true;
		checkBox_13.Visible = false;
		label_58.AutoSize = true;
		label_58.Location = new Point(278, 51);
		label_58.Name = Class439.smethod_0(-435345492);
		label_58.Size = new Size(53, 13);
		label_58.TabIndex = 5;
		label_58.Text = Class439.smethod_0(-435305351);
		label_57.AutoSize = true;
		label_57.Location = new Point(13, 51);
		label_57.Name = Class439.smethod_0(-435305399);
		label_57.Size = new Size(201, 13);
		label_57.TabIndex = 4;
		label_57.Text = Class439.smethod_0(-435305429);
		numericUpDown_11.Location = new Point(223, 49);
		numericUpDown_11.Name = Class439.smethod_0(-435305467);
		numericUpDown_11.Size = new Size(48, 20);
		numericUpDown_11.TabIndex = 3;
		label_56.AutoSize = true;
		label_56.Location = new Point(278, 20);
		label_56.Name = Class439.smethod_0(-435344500);
		label_56.Size = new Size(53, 13);
		label_56.TabIndex = 2;
		label_56.Text = Class439.smethod_0(-435305351);
		numericUpDown_10.Location = new Point(223, 18);
		numericUpDown_10.Maximum = new decimal(new int[4] { 5000000, 0, 0, 0 });
		numericUpDown_10.Name = Class439.smethod_0(-435304474);
		numericUpDown_10.Size = new Size(51, 20);
		numericUpDown_10.TabIndex = 1;
		numericUpDown_10.Value = new decimal(new int[4] { 600, 0, 0, 0 });
		checkBox_8.AutoSize = true;
		checkBox_8.Location = new Point(51, 19);
		checkBox_8.Name = Class439.smethod_0(-435304500);
		checkBox_8.Size = new Size(171, 17);
		checkBox_8.TabIndex = 0;
		checkBox_8.Text = Class439.smethod_0(-435304535);
		checkBox_8.UseVisualStyleBackColor = true;
		tabPage_3.Controls.Add(textBox_35);
		tabPage_3.Controls.Add(label_60);
		tabPage_3.Controls.Add(button_8);
		tabPage_3.Controls.Add(comboBox_11);
		tabPage_3.Controls.Add(dataGridView_0);
		tabPage_3.Controls.Add(button_4);
		tabPage_3.Controls.Add(button_3);
		tabPage_3.Controls.Add(button_2);
		tabPage_3.Controls.Add(label_21);
		tabPage_3.Location = new Point(4, 22);
		tabPage_3.Name = Class439.smethod_0(-435304574);
		tabPage_3.Padding = new Padding(3);
		tabPage_3.Size = new Size(471, 379);
		tabPage_3.TabIndex = 4;
		tabPage_3.Text = Class439.smethod_0(-435305793);
		tabPage_3.UseVisualStyleBackColor = true;
		textBox_35.Location = new Point(151, 345);
		textBox_35.Name = Class439.smethod_0(-435320881);
		textBox_35.Size = new Size(40, 20);
		textBox_35.TabIndex = 17;
		label_60.AutoSize = true;
		label_60.Location = new Point(112, 349);
		label_60.Name = Class439.smethod_0(-435320871);
		label_60.Size = new Size(33, 13);
		label_60.TabIndex = 16;
		label_60.Text = Class439.smethod_0(-435346320);
		button_8.Location = new Point(10, 344);
		button_8.Name = Class439.smethod_0(-435304553);
		button_8.Size = new Size(94, 23);
		button_8.TabIndex = 15;
		button_8.Text = Class439.smethod_0(-435304578);
		button_8.UseVisualStyleBackColor = true;
		button_8.Click += button_8_Click;
		comboBox_11.FormattingEnabled = true;
		comboBox_11.Location = new Point(99, 14);
		comboBox_11.Name = Class439.smethod_0(-435304640);
		comboBox_11.Size = new Size(317, 21);
		comboBox_11.TabIndex = 14;
		comboBox_11.Text = Class439.smethod_0(-435304661);
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewCheckBoxColumn_0, dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2);
		dataGridView_0.ContextMenuStrip = contextMenuStrip_0;
		dataGridView_0.Location = new Point(10, 41);
		dataGridView_0.Name = Class439.smethod_0(-435304653);
		dataGridView_0.RowHeadersWidth = 51;
		dataGridView_0.Size = new Size(449, 287);
		dataGridView_0.TabIndex = 13;
		dataGridViewCheckBoxColumn_0.HeaderText = Class439.smethod_0(-435304700);
		dataGridViewCheckBoxColumn_0.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_0.Name = Class439.smethod_0(-435304687);
		dataGridViewCheckBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_0.Width = 50;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435304736);
		dataGridViewTextBoxColumn_0.MinimumWidth = 6;
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435304718);
		dataGridViewTextBoxColumn_0.Width = 80;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435359983);
		dataGridViewTextBoxColumn_1.MinimumWidth = 6;
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435339778);
		dataGridViewTextBoxColumn_1.Width = 220;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435340000);
		dataGridViewTextBoxColumn_2.MinimumWidth = 6;
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435339971);
		dataGridViewTextBoxColumn_2.Width = 50;
		contextMenuStrip_0.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[5] { toolStripMenuItem_0, toolStripMenuItem_1, toolStripMenuItem_2, toolStripMenuItem_3, toolStripMenuItem_4 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_0.Size = new Size(160, 114);
		toolStripMenuItem_0.Name = Class439.smethod_0(-435387038);
		toolStripMenuItem_0.Size = new Size(159, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435387069);
		toolStripMenuItem_0.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_1.Name = Class439.smethod_0(-435304766);
		toolStripMenuItem_1.Size = new Size(159, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435304799);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_2.Name = Class439.smethod_0(-435304780);
		toolStripMenuItem_2.Size = new Size(159, 22);
		toolStripMenuItem_2.Text = Class439.smethod_0(-435304849);
		toolStripMenuItem_2.Click += toolStripMenuItem_2_Click;
		toolStripMenuItem_3.Name = Class439.smethod_0(-435304841);
		toolStripMenuItem_3.Size = new Size(159, 22);
		toolStripMenuItem_3.Text = Class439.smethod_0(-435304917);
		toolStripMenuItem_3.Click += toolStripMenuItem_3_Click;
		toolStripMenuItem_4.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_4.Size = new Size(159, 22);
		toolStripMenuItem_4.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_4.Click += toolStripMenuItem_4_Click;
		button_4.Location = new Point(219, 344);
		button_4.Name = Class439.smethod_0(-435304900);
		button_4.Size = new Size(112, 23);
		button_4.TabIndex = 12;
		button_4.Text = Class439.smethod_0(-435292187);
		button_4.UseVisualStyleBackColor = true;
		button_4.Click += button_4_Click;
		button_3.Location = new Point(337, 344);
		button_3.Name = Class439.smethod_0(-435304959);
		button_3.Size = new Size(130, 23);
		button_3.TabIndex = 11;
		button_3.Text = Class439.smethod_0(-435303958);
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		button_2.Location = new Point(422, 12);
		button_2.Name = Class439.smethod_0(-435303943);
		button_2.Size = new Size(37, 23);
		button_2.TabIndex = 9;
		button_2.Text = Class439.smethod_0(-435406285);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		label_21.AutoSize = true;
		label_21.Location = new Point(7, 17);
		label_21.Name = Class439.smethod_0(-435303985);
		label_21.Size = new Size(86, 13);
		label_21.TabIndex = 6;
		label_21.Text = Class439.smethod_0(-435303980);
		tabPage_12.Controls.Add(button_11);
		tabPage_12.Controls.Add(button_12);
		tabPage_12.Controls.Add(button_9);
		tabPage_12.Controls.Add(button_10);
		tabPage_12.Controls.Add(dataGridView_1);
		tabPage_12.Location = new Point(4, 22);
		tabPage_12.Margin = new Padding(2);
		tabPage_12.Name = Class439.smethod_0(-435304004);
		tabPage_12.Padding = new Padding(2);
		tabPage_12.Size = new Size(471, 379);
		tabPage_12.TabIndex = 14;
		tabPage_12.Text = Class439.smethod_0(-435304061);
		tabPage_12.UseVisualStyleBackColor = true;
		button_11.Location = new Point(214, 352);
		button_11.Name = Class439.smethod_0(-435304035);
		button_11.Size = new Size(112, 23);
		button_11.TabIndex = 14;
		button_11.Text = Class439.smethod_0(-435292187);
		button_11.UseVisualStyleBackColor = true;
		button_11.Click += button_11_Click;
		button_12.Location = new Point(338, 352);
		button_12.Name = Class439.smethod_0(-435304090);
		button_12.Size = new Size(130, 23);
		button_12.TabIndex = 13;
		button_12.Text = Class439.smethod_0(-435303958);
		button_12.UseVisualStyleBackColor = true;
		button_12.Click += button_12_Click;
		button_9.Location = new Point(74, 352);
		button_9.Margin = new Padding(2);
		button_9.Name = Class439.smethod_0(-435304117);
		button_9.Size = new Size(56, 23);
		button_9.TabIndex = 8;
		button_9.Text = Class439.smethod_0(-435342236);
		button_9.UseVisualStyleBackColor = true;
		button_9.Click += button_9_Click;
		button_10.Location = new Point(8, 352);
		button_10.Margin = new Padding(2);
		button_10.Name = Class439.smethod_0(-435304109);
		button_10.Size = new Size(56, 23);
		button_10.TabIndex = 7;
		button_10.Text = Class439.smethod_0(-435407359);
		button_10.UseVisualStyleBackColor = true;
		button_10.Click += button_10_Click;
		dataGridView_1.AllowUserToAddRows = false;
		dataGridView_1.AllowUserToDeleteRows = false;
		dataGridView_1.AllowUserToResizeRows = false;
		dataGridView_1.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_1.ColumnHeadersHeight = 42;
		dataGridView_1.Columns.AddRange(dataGridViewTextBoxColumn_3, dataGridViewComboBoxColumn_0, dataGridViewTextBoxColumn_4);
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = SystemColors.Window;
		dataGridViewCellStyle.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.False;
		dataGridView_1.DefaultCellStyle = dataGridViewCellStyle;
		dataGridView_1.Dock = DockStyle.Top;
		dataGridView_1.GridColor = SystemColors.ButtonHighlight;
		dataGridView_1.Location = new Point(2, 2);
		dataGridView_1.MultiSelect = false;
		dataGridView_1.Name = Class439.smethod_0(-435304156);
		dataGridView_1.RowHeadersVisible = false;
		dataGridView_1.RowHeadersWidth = 51;
		dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_1.ShowCellToolTips = false;
		dataGridView_1.Size = new Size(467, 344);
		dataGridView_1.TabIndex = 6;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435359983);
		dataGridViewTextBoxColumn_3.MinimumWidth = 6;
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435304178);
		dataGridViewTextBoxColumn_3.Width = 125;
		dataGridViewComboBoxColumn_0.HeaderText = Class439.smethod_0(-435304164);
		dataGridViewComboBoxColumn_0.Items.AddRange(Class439.smethod_0(-435390424), Class439.smethod_0(-435390426), Class439.smethod_0(-435304223), Class439.smethod_0(-435304193), Class439.smethod_0(-435304203), Class439.smethod_0(-435304253));
		dataGridViewComboBoxColumn_0.MinimumWidth = 6;
		dataGridViewComboBoxColumn_0.Name = Class439.smethod_0(-435304231);
		dataGridViewComboBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_0.Width = 90;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435304285);
		dataGridViewTextBoxColumn_4.MinimumWidth = 6;
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435304312);
		dataGridViewTextBoxColumn_4.Width = 80;
		tabPage_0.Controls.Add(checkBox_5);
		tabPage_0.Controls.Add(label_39);
		tabPage_0.Controls.Add(textBox_26);
		tabPage_0.Controls.Add(checkBox_4);
		tabPage_0.Controls.Add(label_8);
		tabPage_0.Controls.Add(textBox_3);
		tabPage_0.Controls.Add(label_9);
		tabPage_0.Controls.Add(textBox_4);
		tabPage_0.Controls.Add(label_10);
		tabPage_0.Controls.Add(textBox_5);
		tabPage_0.Controls.Add(label_11);
		tabPage_0.Controls.Add(textBox_6);
		tabPage_0.Controls.Add(label_7);
		tabPage_0.Controls.Add(textBox_2);
		tabPage_0.Controls.Add(checkBox_0);
		tabPage_0.Controls.Add(label_6);
		tabPage_0.Controls.Add(textBox_1);
		tabPage_0.Controls.Add(numericUpDown_0);
		tabPage_0.Controls.Add(label_4);
		tabPage_0.Controls.Add(textBox_0);
		tabPage_0.Controls.Add(label_5);
		tabPage_0.Controls.Add(comboBox_2);
		tabPage_0.Controls.Add(label_2);
		tabPage_0.Location = new Point(4, 22);
		tabPage_0.Name = Class439.smethod_0(-435304304);
		tabPage_0.Padding = new Padding(3);
		tabPage_0.Size = new Size(471, 379);
		tabPage_0.TabIndex = 0;
		tabPage_0.Text = Class439.smethod_0(-435304351);
		tabPage_0.UseVisualStyleBackColor = true;
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(87, 298);
		checkBox_5.Name = Class439.smethod_0(-435304329);
		checkBox_5.Size = new Size(122, 17);
		checkBox_5.TabIndex = 43;
		checkBox_5.Text = Class439.smethod_0(-435304377);
		checkBox_5.UseVisualStyleBackColor = true;
		checkBox_5.Visible = false;
		label_39.AutoSize = true;
		label_39.Location = new Point(26, 264);
		label_39.Name = Class439.smethod_0(-435304413);
		label_39.Size = new Size(47, 13);
		label_39.TabIndex = 42;
		label_39.Text = Class439.smethod_0(-435305931);
		textBox_26.Location = new Point(88, 261);
		textBox_26.Name = Class439.smethod_0(-435304439);
		textBox_26.Size = new Size(321, 20);
		textBox_26.TabIndex = 41;
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(335, 111);
		checkBox_4.Name = Class439.smethod_0(-435304432);
		checkBox_4.Size = new Size(101, 17);
		checkBox_4.TabIndex = 39;
		checkBox_4.Text = Class439.smethod_0(-435303426);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_4.CheckedChanged += checkBox_4_CheckedChanged;
		label_8.AutoSize = true;
		label_8.Location = new Point(12, 234);
		label_8.Name = Class439.smethod_0(-435303486);
		label_8.Size = new Size(68, 13);
		label_8.TabIndex = 20;
		label_8.Text = Class439.smethod_0(-435305945);
		textBox_3.Location = new Point(87, 232);
		textBox_3.Name = Class439.smethod_0(-435303506);
		textBox_3.Size = new Size(321, 20);
		textBox_3.TabIndex = 19;
		label_9.AutoSize = true;
		label_9.Location = new Point(29, 203);
		label_9.Name = Class439.smethod_0(-435303499);
		label_9.Size = new Size(49, 13);
		label_9.TabIndex = 18;
		label_9.Text = Class439.smethod_0(-435303534);
		textBox_4.Location = new Point(89, 200);
		textBox_4.Name = Class439.smethod_0(-435303571);
		textBox_4.Size = new Size(319, 20);
		textBox_4.TabIndex = 17;
		label_10.AutoSize = true;
		label_10.Location = new Point(14, 172);
		label_10.Name = Class439.smethod_0(-435303563);
		label_10.Size = new Size(71, 13);
		label_10.TabIndex = 16;
		label_10.Text = Class439.smethod_0(-435305903);
		textBox_5.Location = new Point(89, 170);
		textBox_5.Name = Class439.smethod_0(-435303599);
		textBox_5.Size = new Size(321, 20);
		textBox_5.TabIndex = 15;
		label_11.AutoSize = true;
		label_11.Location = new Point(31, 141);
		label_11.Name = Class439.smethod_0(-435303620);
		label_11.Size = new Size(52, 13);
		label_11.TabIndex = 14;
		label_11.Text = Class439.smethod_0(-435303675);
		textBox_6.Location = new Point(91, 138);
		textBox_6.Name = Class439.smethod_0(-435303660);
		textBox_6.Size = new Size(319, 20);
		textBox_6.TabIndex = 13;
		label_7.AutoSize = true;
		label_7.Location = new Point(13, 109);
		label_7.Name = Class439.smethod_0(-435303684);
		label_7.Size = new Size(53, 13);
		label_7.TabIndex = 12;
		label_7.Text = Class439.smethod_0(-435388141);
		textBox_2.Location = new Point(74, 109);
		textBox_2.Name = Class439.smethod_0(-435303717);
		textBox_2.PasswordChar = '*';
		textBox_2.Size = new Size(251, 20);
		textBox_2.TabIndex = 11;
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(414, 48);
		checkBox_0.Name = Class439.smethod_0(-435303773);
		checkBox_0.Size = new Size(46, 17);
		checkBox_0.TabIndex = 10;
		checkBox_0.Text = Class439.smethod_0(-435305834);
		checkBox_0.UseVisualStyleBackColor = true;
		label_6.AutoSize = true;
		label_6.Location = new Point(13, 83);
		label_6.Name = Class439.smethod_0(-435303756);
		label_6.Size = new Size(55, 13);
		label_6.TabIndex = 9;
		label_6.Text = Class439.smethod_0(-435305876);
		textBox_1.Location = new Point(74, 83);
		textBox_1.Name = Class439.smethod_0(-435303789);
		textBox_1.Size = new Size(334, 20);
		textBox_1.TabIndex = 8;
		numericUpDown_0.Location = new Point(333, 47);
		numericUpDown_0.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435303813);
		numericUpDown_0.Size = new Size(75, 20);
		numericUpDown_0.TabIndex = 7;
		numericUpDown_0.Value = new decimal(new int[4] { 443, 0, 0, 0 });
		label_4.AutoSize = true;
		label_4.Location = new Point(299, 49);
		label_4.Name = Class439.smethod_0(-435303858);
		label_4.Size = new Size(26, 13);
		label_4.TabIndex = 6;
		label_4.Text = Class439.smethod_0(-435305829);
		label_4.Click += label_4_Click;
		textBox_0.Location = new Point(57, 46);
		textBox_0.Name = Class439.smethod_0(-435303855);
		textBox_0.Size = new Size(236, 20);
		textBox_0.TabIndex = 5;
		label_5.AutoSize = true;
		label_5.Location = new Point(20, 48);
		label_5.Name = Class439.smethod_0(-435303899);
		label_5.Size = new Size(29, 13);
		label_5.TabIndex = 4;
		label_5.Text = Class439.smethod_0(-435306291);
		comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_2.FormattingEnabled = true;
		comboBox_2.Items.AddRange(new object[1] { Class439.smethod_0(-435303924) });
		comboBox_2.Location = new Point(187, 7);
		comboBox_2.Name = Class439.smethod_0(-435303909);
		comboBox_2.Size = new Size(121, 21);
		comboBox_2.TabIndex = 3;
		comboBox_2.SelectedIndexChanged += comboBox_2_SelectedIndexChanged;
		label_2.AutoSize = true;
		label_2.Location = new Point(117, 10);
		label_2.Name = Class439.smethod_0(-435302932);
		label_2.Size = new Size(64, 13);
		label_2.TabIndex = 2;
		label_2.Text = Class439.smethod_0(-435302965);
		label_2.DoubleClick += label_2_DoubleClick;
		tabPage_1.Controls.Add(checkBox_6);
		tabPage_1.Controls.Add(label_38);
		tabPage_1.Controls.Add(textBox_25);
		tabPage_1.Controls.Add(checkBox_3);
		tabPage_1.Controls.Add(label_12);
		tabPage_1.Controls.Add(textBox_7);
		tabPage_1.Controls.Add(label_13);
		tabPage_1.Controls.Add(textBox_8);
		tabPage_1.Controls.Add(label_14);
		tabPage_1.Controls.Add(textBox_9);
		tabPage_1.Controls.Add(label_15);
		tabPage_1.Controls.Add(textBox_10);
		tabPage_1.Controls.Add(label_16);
		tabPage_1.Controls.Add(textBox_11);
		tabPage_1.Controls.Add(checkBox_1);
		tabPage_1.Controls.Add(label_17);
		tabPage_1.Controls.Add(textBox_12);
		tabPage_1.Controls.Add(numericUpDown_1);
		tabPage_1.Controls.Add(label_18);
		tabPage_1.Controls.Add(textBox_13);
		tabPage_1.Controls.Add(label_19);
		tabPage_1.Controls.Add(comboBox_3);
		tabPage_1.Controls.Add(label_3);
		tabPage_1.Location = new Point(4, 22);
		tabPage_1.Name = Class439.smethod_0(-435302946);
		tabPage_1.Padding = new Padding(3);
		tabPage_1.Size = new Size(471, 379);
		tabPage_1.TabIndex = 1;
		tabPage_1.Text = Class439.smethod_0(-435302993);
		tabPage_1.UseVisualStyleBackColor = true;
		checkBox_6.AutoSize = true;
		checkBox_6.Location = new Point(88, 293);
		checkBox_6.Name = Class439.smethod_0(-435302979);
		checkBox_6.Size = new Size(108, 17);
		checkBox_6.TabIndex = 41;
		checkBox_6.Text = Class439.smethod_0(-435303036);
		checkBox_6.UseVisualStyleBackColor = true;
		label_38.AutoSize = true;
		label_38.Location = new Point(13, 255);
		label_38.Name = Class439.smethod_0(-435336881);
		label_38.Size = new Size(47, 13);
		label_38.TabIndex = 40;
		label_38.Text = Class439.smethod_0(-435305931);
		textBox_25.Location = new Point(88, 253);
		textBox_25.Name = Class439.smethod_0(-435303058);
		textBox_25.Size = new Size(321, 20);
		textBox_25.TabIndex = 39;
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(334, 106);
		checkBox_3.Name = Class439.smethod_0(-435303055);
		checkBox_3.Size = new Size(101, 17);
		checkBox_3.TabIndex = 38;
		checkBox_3.Text = Class439.smethod_0(-435303426);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_3.CheckedChanged += checkBox_3_CheckedChanged;
		label_12.AutoSize = true;
		label_12.Location = new Point(13, 229);
		label_12.Name = Class439.smethod_0(-435349467);
		label_12.Size = new Size(68, 13);
		label_12.TabIndex = 37;
		label_12.Text = Class439.smethod_0(-435305945);
		textBox_7.Location = new Point(88, 227);
		textBox_7.Name = Class439.smethod_0(-435303079);
		textBox_7.Size = new Size(321, 20);
		textBox_7.TabIndex = 36;
		label_13.AutoSize = true;
		label_13.Location = new Point(30, 198);
		label_13.Name = Class439.smethod_0(-435349498);
		label_13.Size = new Size(49, 13);
		label_13.TabIndex = 35;
		label_13.Text = Class439.smethod_0(-435303534);
		textBox_8.Location = new Point(90, 195);
		textBox_8.Name = Class439.smethod_0(-435303132);
		textBox_8.Size = new Size(319, 20);
		textBox_8.TabIndex = 34;
		label_14.AutoSize = true;
		label_14.Location = new Point(15, 167);
		label_14.Name = Class439.smethod_0(-435348486);
		label_14.Size = new Size(71, 13);
		label_14.TabIndex = 33;
		label_14.Text = Class439.smethod_0(-435305903);
		textBox_9.Location = new Point(90, 165);
		textBox_9.Name = Class439.smethod_0(-435303156);
		textBox_9.Size = new Size(321, 20);
		textBox_9.TabIndex = 32;
		label_15.AutoSize = true;
		label_15.Location = new Point(32, 136);
		label_15.Name = Class439.smethod_0(-435348517);
		label_15.Size = new Size(52, 13);
		label_15.TabIndex = 31;
		label_15.Text = Class439.smethod_0(-435303675);
		textBox_10.Location = new Point(92, 133);
		textBox_10.Name = Class439.smethod_0(-435303189);
		textBox_10.Size = new Size(319, 20);
		textBox_10.TabIndex = 30;
		label_16.AutoSize = true;
		label_16.Location = new Point(14, 104);
		label_16.Name = Class439.smethod_0(-435303181);
		label_16.Size = new Size(53, 13);
		label_16.TabIndex = 29;
		label_16.Text = Class439.smethod_0(-435388141);
		textBox_11.Location = new Point(75, 104);
		textBox_11.Name = Class439.smethod_0(-435303207);
		textBox_11.PasswordChar = '*';
		textBox_11.Size = new Size(251, 20);
		textBox_11.TabIndex = 28;
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(415, 43);
		checkBox_1.Name = Class439.smethod_0(-435303263);
		checkBox_1.Size = new Size(46, 17);
		checkBox_1.TabIndex = 27;
		checkBox_1.Text = Class439.smethod_0(-435305834);
		checkBox_1.UseVisualStyleBackColor = true;
		label_17.AutoSize = true;
		label_17.Location = new Point(14, 78);
		label_17.Name = Class439.smethod_0(-435303286);
		label_17.Size = new Size(55, 13);
		label_17.TabIndex = 26;
		label_17.Text = Class439.smethod_0(-435305876);
		textBox_12.Location = new Point(75, 78);
		textBox_12.Name = Class439.smethod_0(-435303280);
		textBox_12.Size = new Size(334, 20);
		textBox_12.TabIndex = 25;
		numericUpDown_1.Location = new Point(334, 42);
		numericUpDown_1.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435303304);
		numericUpDown_1.Size = new Size(75, 20);
		numericUpDown_1.TabIndex = 24;
		numericUpDown_1.Value = new decimal(new int[4] { 443, 0, 0, 0 });
		label_18.AutoSize = true;
		label_18.Location = new Point(300, 44);
		label_18.Name = Class439.smethod_0(-435303345);
		label_18.Size = new Size(26, 13);
		label_18.TabIndex = 23;
		label_18.Text = Class439.smethod_0(-435305829);
		textBox_13.Location = new Point(58, 41);
		textBox_13.Name = Class439.smethod_0(-435303343);
		textBox_13.Size = new Size(236, 20);
		textBox_13.TabIndex = 22;
		label_19.AutoSize = true;
		label_19.Location = new Point(21, 43);
		label_19.Name = Class439.smethod_0(-435303387);
		label_19.Size = new Size(29, 13);
		label_19.TabIndex = 21;
		label_19.Text = Class439.smethod_0(-435306291);
		comboBox_3.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_3.FormattingEnabled = true;
		comboBox_3.Items.AddRange(new object[1] { Class439.smethod_0(-435303924) });
		comboBox_3.Location = new Point(195, 6);
		comboBox_3.Name = Class439.smethod_0(-435303409);
		comboBox_3.Size = new Size(121, 21);
		comboBox_3.TabIndex = 5;
		comboBox_3.SelectedIndexChanged += comboBox_3_SelectedIndexChanged;
		label_3.AutoSize = true;
		label_3.Location = new Point(125, 9);
		label_3.Name = Class439.smethod_0(-435303407);
		label_3.Size = new Size(64, 13);
		label_3.TabIndex = 4;
		label_3.Text = Class439.smethod_0(-435302965);
		tabPage_2.Controls.Add(numericUpDown_13);
		tabPage_2.Controls.Add(label_67);
		tabPage_2.Controls.Add(textBox_39);
		tabPage_2.Controls.Add(label_66);
		tabPage_2.Controls.Add(textBox_36);
		tabPage_2.Controls.Add(label_62);
		tabPage_2.Controls.Add(textBox_37);
		tabPage_2.Controls.Add(label_63);
		tabPage_2.Controls.Add(textBox_38);
		tabPage_2.Controls.Add(label_64);
		tabPage_2.Controls.Add(comboBox_13);
		tabPage_2.Controls.Add(label_65);
		tabPage_2.Controls.Add(comboBox_12);
		tabPage_2.Controls.Add(label_61);
		tabPage_2.Controls.Add(label_44);
		tabPage_2.Controls.Add(button_7);
		tabPage_2.Controls.Add(numericUpDown_12);
		tabPage_2.Controls.Add(label_59);
		tabPage_2.Controls.Add(checkBox_2);
		tabPage_2.Controls.Add(comboBox_4);
		tabPage_2.Controls.Add(numericUpDown_2);
		tabPage_2.Controls.Add(label_22);
		tabPage_2.Controls.Add(textBox_15);
		tabPage_2.Controls.Add(label_23);
		tabPage_2.Controls.Add(textBox_16);
		tabPage_2.Controls.Add(label_24);
		tabPage_2.Controls.Add(textBox_17);
		tabPage_2.Controls.Add(label_25);
		tabPage_2.Controls.Add(textBox_18);
		tabPage_2.Controls.Add(label_26);
		tabPage_2.Location = new Point(4, 22);
		tabPage_2.Name = Class439.smethod_0(-435302401);
		tabPage_2.Padding = new Padding(3);
		tabPage_2.Size = new Size(471, 379);
		tabPage_2.TabIndex = 2;
		tabPage_2.Text = Class439.smethod_0(-435302452);
		tabPage_2.UseVisualStyleBackColor = true;
		numericUpDown_13.Location = new Point(96, 128);
		numericUpDown_13.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_13.Name = Class439.smethod_0(-435302446);
		numericUpDown_13.Size = new Size(61, 20);
		numericUpDown_13.TabIndex = 69;
		numericUpDown_13.Value = new decimal(new int[4] { 9101, 0, 0, 0 });
		numericUpDown_13.Visible = false;
		label_67.AutoSize = true;
		label_67.Location = new Point(30, 131);
		label_67.Name = Class439.smethod_0(-435302492);
		label_67.Size = new Size(62, 13);
		label_67.TabIndex = 68;
		label_67.Text = Class439.smethod_0(-435302517);
		label_67.Visible = false;
		textBox_39.Location = new Point(122, 264);
		textBox_39.Name = Class439.smethod_0(-435302503);
		textBox_39.Size = new Size(242, 20);
		textBox_39.TabIndex = 67;
		textBox_39.Visible = false;
		label_66.AutoSize = true;
		label_66.Location = new Point(6, 267);
		label_66.Name = Class439.smethod_0(-435302558);
		label_66.Size = new Size(108, 13);
		label_66.TabIndex = 66;
		label_66.Text = Class439.smethod_0(-435302539);
		label_66.Visible = false;
		textBox_36.Location = new Point(95, 238);
		textBox_36.Name = Class439.smethod_0(-435302573);
		textBox_36.Size = new Size(242, 20);
		textBox_36.TabIndex = 65;
		textBox_36.Visible = false;
		label_62.AutoSize = true;
		label_62.Location = new Point(6, 241);
		label_62.Name = Class439.smethod_0(-435302620);
		label_62.Size = new Size(81, 13);
		label_62.TabIndex = 64;
		label_62.Text = Class439.smethod_0(-435302641);
		label_62.Visible = false;
		textBox_37.Location = new Point(95, 212);
		textBox_37.Name = Class439.smethod_0(-435302640);
		textBox_37.Size = new Size(242, 20);
		textBox_37.TabIndex = 63;
		textBox_37.Visible = false;
		label_63.AutoSize = true;
		label_63.Location = new Point(30, 215);
		label_63.Name = Class439.smethod_0(-435302682);
		label_63.Size = new Size(58, 13);
		label_63.TabIndex = 62;
		label_63.Text = Class439.smethod_0(-435302710);
		label_63.Visible = false;
		textBox_38.Location = new Point(96, 186);
		textBox_38.Name = Class439.smethod_0(-435302696);
		textBox_38.Size = new Size(330, 20);
		textBox_38.TabIndex = 61;
		textBox_38.Visible = false;
		label_64.AutoSize = true;
		label_64.Location = new Point(15, 189);
		label_64.Name = Class439.smethod_0(-435302737);
		label_64.Size = new Size(73, 13);
		label_64.TabIndex = 60;
		label_64.Text = Class439.smethod_0(-435302735);
		label_64.Visible = false;
		comboBox_13.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_13.FormattingEnabled = true;
		comboBox_13.Items.AddRange(new object[3]
		{
			Class439.smethod_0(-435302779),
			Class439.smethod_0(-435302762),
			Class439.smethod_0(-435302813)
		});
		comboBox_13.Location = new Point(96, 155);
		comboBox_13.Name = Class439.smethod_0(-435302786);
		comboBox_13.Size = new Size(78, 21);
		comboBox_13.TabIndex = 59;
		comboBox_13.Visible = false;
		label_65.AutoSize = true;
		label_65.Location = new Point(34, 158);
		label_65.Name = Class439.smethod_0(-435302836);
		label_65.Size = new Size(56, 13);
		label_65.TabIndex = 58;
		label_65.Text = Class439.smethod_0(-435302829);
		label_65.Visible = false;
		comboBox_12.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_12.FormattingEnabled = true;
		comboBox_12.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435302880),
			Class439.smethod_0(-435302851)
		});
		comboBox_12.Location = new Point(96, 99);
		comboBox_12.Name = Class439.smethod_0(-435302900);
		comboBox_12.Size = new Size(121, 21);
		comboBox_12.TabIndex = 57;
		comboBox_12.SelectedIndexChanged += comboBox_12_SelectedIndexChanged;
		label_61.AutoSize = true;
		label_61.Location = new Point(6, 102);
		label_61.Name = Class439.smethod_0(-435277334);
		label_61.Size = new Size(84, 13);
		label_61.TabIndex = 56;
		label_61.Text = Class439.smethod_0(-435277327);
		label_44.AutoSize = true;
		label_44.Location = new Point(359, 336);
		label_44.Name = Class439.smethod_0(-435277349);
		label_44.Size = new Size(81, 13);
		label_44.TabIndex = 27;
		label_44.Text = Class439.smethod_0(-435277406);
		label_44.Visible = false;
		button_7.Location = new Point(362, 297);
		button_7.Name = Class439.smethod_0(-435388246);
		button_7.Size = new Size(98, 23);
		button_7.TabIndex = 26;
		button_7.Text = Class439.smethod_0(-435277387);
		button_7.UseVisualStyleBackColor = true;
		button_7.Visible = false;
		button_7.Click += button_7_Click;
		numericUpDown_12.DecimalPlaces = 1;
		numericUpDown_12.Increment = new decimal(new int[4] { 1, 0, 0, 65536 });
		numericUpDown_12.Location = new Point(291, 328);
		numericUpDown_12.Name = Class439.smethod_0(-435277422);
		numericUpDown_12.Size = new Size(47, 20);
		numericUpDown_12.TabIndex = 25;
		numericUpDown_12.Visible = false;
		label_59.AutoSize = true;
		label_59.Location = new Point(188, 331);
		label_59.Name = Class439.smethod_0(-435277448);
		label_59.Size = new Size(97, 13);
		label_59.TabIndex = 24;
		label_59.Text = Class439.smethod_0(-435277494);
		label_59.Visible = false;
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(286, 69);
		checkBox_2.Name = Class439.smethod_0(-435277488);
		checkBox_2.Size = new Size(101, 17);
		checkBox_2.TabIndex = 23;
		checkBox_2.Text = Class439.smethod_0(-435303426);
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_2.CheckedChanged += checkBox_2_CheckedChanged;
		comboBox_4.FormattingEnabled = true;
		comboBox_4.Location = new Point(78, 36);
		comboBox_4.Name = Class439.smethod_0(-435277512);
		comboBox_4.Size = new Size(274, 21);
		comboBox_4.TabIndex = 22;
		comboBox_4.Visible = false;
		comboBox_4.SelectedIndexChanged += comboBox_4_SelectedIndexChanged;
		comboBox_4.KeyDown += comboBox_10_KeyDown;
		numericUpDown_2.Location = new Point(369, 17);
		numericUpDown_2.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_2.Name = Class439.smethod_0(-435277556);
		numericUpDown_2.Size = new Size(71, 20);
		numericUpDown_2.TabIndex = 21;
		numericUpDown_2.Value = new decimal(new int[4] { 443, 0, 0, 0 });
		label_22.AutoSize = true;
		label_22.Location = new Point(337, 20);
		label_22.Name = Class439.smethod_0(-435277538);
		label_22.Size = new Size(26, 13);
		label_22.TabIndex = 20;
		label_22.Text = Class439.smethod_0(-435305829);
		textBox_15.Location = new Point(78, 17);
		textBox_15.Name = Class439.smethod_0(-435277585);
		textBox_15.Size = new Size(253, 20);
		textBox_15.TabIndex = 19;
		textBox_15.DoubleClick += textBox_15_DoubleClick;
		label_23.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		label_23.AutoSize = true;
		label_23.Location = new Point(37, 20);
		label_23.Name = Class439.smethod_0(-435277576);
		label_23.Size = new Size(29, 13);
		label_23.TabIndex = 18;
		label_23.Text = Class439.smethod_0(-435306291);
		textBox_16.Location = new Point(78, 297);
		textBox_16.Name = Class439.smethod_0(-435277623);
		textBox_16.Size = new Size(175, 20);
		textBox_16.TabIndex = 17;
		textBox_16.Visible = false;
		label_24.AutoSize = true;
		label_24.Location = new Point(37, 300);
		label_24.Name = Class439.smethod_0(-435277613);
		label_24.Size = new Size(39, 13);
		label_24.TabIndex = 16;
		label_24.Text = Class439.smethod_0(-435277651);
		label_24.Visible = false;
		textBox_17.Location = new Point(95, 69);
		textBox_17.Name = Class439.smethod_0(-435277636);
		textBox_17.PasswordChar = '*';
		textBox_17.Size = new Size(175, 20);
		textBox_17.TabIndex = 15;
		label_25.AutoSize = true;
		label_25.Location = new Point(33, 73);
		label_25.Name = Class439.smethod_0(-435277683);
		label_25.Size = new Size(53, 13);
		label_25.TabIndex = 14;
		label_25.Text = Class439.smethod_0(-435388141);
		textBox_18.Location = new Point(96, 45);
		textBox_18.Name = Class439.smethod_0(-435277674);
		textBox_18.Size = new Size(175, 20);
		textBox_18.TabIndex = 13;
		label_26.AutoSize = true;
		label_26.Location = new Point(34, 49);
		label_26.Name = Class439.smethod_0(-435277725);
		label_26.Size = new Size(55, 13);
		label_26.TabIndex = 12;
		label_26.Text = Class439.smethod_0(-435305876);
		tabPage_4.Controls.Add(comboBox_6);
		tabPage_4.Controls.Add(textBox_19);
		tabPage_4.Controls.Add(label_31);
		tabPage_4.Controls.Add(numericUpDown_3);
		tabPage_4.Controls.Add(label_29);
		tabPage_4.Controls.Add(label_27);
		tabPage_4.Location = new Point(4, 22);
		tabPage_4.Name = Class439.smethod_0(-435277708);
		tabPage_4.Padding = new Padding(3);
		tabPage_4.Size = new Size(471, 379);
		tabPage_4.TabIndex = 6;
		tabPage_4.Text = Class439.smethod_0(-435277729);
		tabPage_4.UseVisualStyleBackColor = true;
		comboBox_6.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_6.FormattingEnabled = true;
		comboBox_6.Items.AddRange(new object[1] { Class439.smethod_0(-435303924) });
		comboBox_6.Location = new Point(200, 10);
		comboBox_6.Name = Class439.smethod_0(-435277765);
		comboBox_6.Size = new Size(249, 21);
		comboBox_6.TabIndex = 12;
		comboBox_6.SelectedIndexChanged += comboBox_6_SelectedIndexChanged;
		textBox_19.Location = new Point(113, 71);
		textBox_19.Name = Class439.smethod_0(-435277799);
		textBox_19.Size = new Size(336, 20);
		textBox_19.TabIndex = 11;
		textBox_19.Visible = false;
		label_31.AutoSize = true;
		label_31.Location = new Point(58, 74);
		label_31.Name = Class439.smethod_0(-435276829);
		label_31.Size = new Size(44, 13);
		label_31.TabIndex = 10;
		label_31.Text = Class439.smethod_0(-435276864);
		label_31.Visible = false;
		numericUpDown_3.Increment = new decimal(new int[4] { 100, 0, 0, 0 });
		numericUpDown_3.Location = new Point(114, 45);
		numericUpDown_3.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_3.Name = Class439.smethod_0(-435276846);
		numericUpDown_3.Size = new Size(51, 20);
		numericUpDown_3.TabIndex = 9;
		numericUpDown_3.Value = new decimal(new int[4] { 1500, 0, 0, 0 });
		label_29.AutoSize = true;
		label_29.Location = new Point(27, 47);
		label_29.Name = Class439.smethod_0(-435276874);
		label_29.Size = new Size(81, 13);
		label_29.TabIndex = 8;
		label_29.Text = Class439.smethod_0(-435276948);
		label_27.AutoSize = true;
		label_27.Location = new Point(139, 13);
		label_27.Name = Class439.smethod_0(-435276937);
		label_27.Size = new Size(55, 13);
		label_27.TabIndex = 4;
		label_27.Text = Class439.smethod_0(-435406351);
		tabPage_5.Controls.Add(textBox_22);
		tabPage_5.Controls.Add(label_34);
		tabPage_5.Controls.Add(textBox_21);
		tabPage_5.Controls.Add(label_33);
		tabPage_5.Controls.Add(textBox_20);
		tabPage_5.Controls.Add(label_32);
		tabPage_5.Controls.Add(numericUpDown_4);
		tabPage_5.Controls.Add(label_30);
		tabPage_5.Controls.Add(comboBox_5);
		tabPage_5.Controls.Add(label_28);
		tabPage_5.Location = new Point(4, 22);
		tabPage_5.Name = Class439.smethod_0(-435277014);
		tabPage_5.Padding = new Padding(3);
		tabPage_5.Size = new Size(471, 379);
		tabPage_5.TabIndex = 7;
		tabPage_5.Text = Class439.smethod_0(-435276999);
		tabPage_5.UseVisualStyleBackColor = true;
		textBox_22.Location = new Point(95, 121);
		textBox_22.Name = Class439.smethod_0(-435277054);
		textBox_22.Size = new Size(336, 20);
		textBox_22.TabIndex = 17;
		label_34.AutoSize = true;
		label_34.Location = new Point(26, 124);
		label_34.Name = Class439.smethod_0(-435277034);
		label_34.Size = new Size(62, 13);
		label_34.TabIndex = 16;
		label_34.Text = Class439.smethod_0(-435306198);
		textBox_21.Location = new Point(95, 95);
		textBox_21.Name = Class439.smethod_0(-435277065);
		textBox_21.Size = new Size(336, 20);
		textBox_21.TabIndex = 15;
		label_33.AutoSize = true;
		label_33.Location = new Point(26, 98);
		label_33.Name = Class439.smethod_0(-435277092);
		label_33.Size = new Size(58, 13);
		label_33.TabIndex = 14;
		label_33.Text = Class439.smethod_0(-435306244);
		textBox_20.Location = new Point(95, 69);
		textBox_20.Name = Class439.smethod_0(-435277124);
		textBox_20.Size = new Size(336, 20);
		textBox_20.TabIndex = 13;
		label_32.AutoSize = true;
		label_32.Location = new Point(40, 72);
		label_32.Name = Class439.smethod_0(-435277178);
		label_32.Size = new Size(44, 13);
		label_32.TabIndex = 12;
		label_32.Text = Class439.smethod_0(-435276864);
		numericUpDown_4.Increment = new decimal(new int[4] { 100, 0, 0, 0 });
		numericUpDown_4.Location = new Point(95, 43);
		numericUpDown_4.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435277213);
		numericUpDown_4.Size = new Size(51, 20);
		numericUpDown_4.TabIndex = 11;
		numericUpDown_4.Value = new decimal(new int[4] { 1500, 0, 0, 0 });
		label_30.AutoSize = true;
		label_30.Location = new Point(8, 45);
		label_30.Name = Class439.smethod_0(-435277241);
		label_30.Size = new Size(81, 13);
		label_30.TabIndex = 10;
		label_30.Text = Class439.smethod_0(-435276948);
		comboBox_5.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_5.FormattingEnabled = true;
		comboBox_5.Items.AddRange(new object[1] { Class439.smethod_0(-435303924) });
		comboBox_5.Location = new Point(201, 10);
		comboBox_5.Name = Class439.smethod_0(-435277255);
		comboBox_5.Size = new Size(230, 21);
		comboBox_5.TabIndex = 7;
		comboBox_5.SelectedIndexChanged += comboBox_5_SelectedIndexChanged;
		label_28.AutoSize = true;
		label_28.Location = new Point(140, 13);
		label_28.Name = Class439.smethod_0(-435277285);
		label_28.Size = new Size(55, 13);
		label_28.TabIndex = 6;
		label_28.Text = Class439.smethod_0(-435406351);
		tabPage_6.Controls.Add(textBox_27);
		tabPage_6.Controls.Add(label_40);
		tabPage_6.Controls.Add(textBox_23);
		tabPage_6.Controls.Add(label_36);
		tabPage_6.Controls.Add(textBox_24);
		tabPage_6.Controls.Add(label_37);
		tabPage_6.Controls.Add(comboBox_7);
		tabPage_6.Controls.Add(label_35);
		tabPage_6.Location = new Point(4, 22);
		tabPage_6.Name = Class439.smethod_0(-435276294);
		tabPage_6.Padding = new Padding(3);
		tabPage_6.Size = new Size(471, 379);
		tabPage_6.TabIndex = 8;
		tabPage_6.Text = Class439.smethod_0(-435276345);
		tabPage_6.UseVisualStyleBackColor = true;
		textBox_27.Location = new Point(118, 111);
		textBox_27.Name = Class439.smethod_0(-435276358);
		textBox_27.Size = new Size(336, 20);
		textBox_27.TabIndex = 21;
		label_40.AutoSize = true;
		label_40.Location = new Point(49, 114);
		label_40.Name = Class439.smethod_0(-435276415);
		label_40.Size = new Size(62, 13);
		label_40.TabIndex = 20;
		label_40.Text = Class439.smethod_0(-435306198);
		textBox_23.Location = new Point(118, 85);
		textBox_23.Name = Class439.smethod_0(-435276444);
		textBox_23.Size = new Size(336, 20);
		textBox_23.TabIndex = 19;
		label_36.AutoSize = true;
		label_36.Location = new Point(54, 88);
		label_36.Name = Class439.smethod_0(-435276477);
		label_36.Size = new Size(58, 13);
		label_36.TabIndex = 18;
		label_36.Text = Class439.smethod_0(-435306244);
		label_36.TextAlign = ContentAlignment.MiddleRight;
		textBox_24.Location = new Point(118, 59);
		textBox_24.Name = Class439.smethod_0(-435276511);
		textBox_24.Size = new Size(336, 20);
		textBox_24.TabIndex = 17;
		label_37.AutoSize = true;
		label_37.Location = new Point(68, 62);
		label_37.Name = Class439.smethod_0(-435276535);
		label_37.Size = new Size(44, 13);
		label_37.TabIndex = 16;
		label_37.Text = Class439.smethod_0(-435276864);
		comboBox_7.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_7.FormattingEnabled = true;
		comboBox_7.Items.AddRange(new object[1] { Class439.smethod_0(-435303924) });
		comboBox_7.Location = new Point(189, 16);
		comboBox_7.Name = Class439.smethod_0(-435276568);
		comboBox_7.Size = new Size(265, 21);
		comboBox_7.TabIndex = 14;
		comboBox_7.SelectedIndexChanged += comboBox_7_SelectedIndexChanged;
		label_35.AutoSize = true;
		label_35.Location = new Point(128, 19);
		label_35.Name = Class439.smethod_0(-435276600);
		label_35.Size = new Size(55, 13);
		label_35.TabIndex = 13;
		label_35.Text = Class439.smethod_0(-435406351);
		tabPage_7.Controls.Add(numericUpDown_5);
		tabPage_7.Controls.Add(label_41);
		tabPage_7.Controls.Add(numericUpDown_6);
		tabPage_7.Controls.Add(label_42);
		tabPage_7.Controls.Add(textBox_28);
		tabPage_7.Controls.Add(label_43);
		tabPage_7.Location = new Point(4, 22);
		tabPage_7.Name = Class439.smethod_0(-435276631);
		tabPage_7.Padding = new Padding(3);
		tabPage_7.Size = new Size(471, 379);
		tabPage_7.TabIndex = 9;
		tabPage_7.Text = Class439.smethod_0(-435276622);
		tabPage_7.UseVisualStyleBackColor = true;
		numericUpDown_5.Location = new Point(82, 55);
		numericUpDown_5.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_5.Name = Class439.smethod_0(-435276666);
		numericUpDown_5.Size = new Size(43, 20);
		numericUpDown_5.TabIndex = 16;
		numericUpDown_5.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		label_41.AutoSize = true;
		label_41.Location = new Point(22, 57);
		label_41.Name = Class439.smethod_0(-435276690);
		label_41.Size = new Size(42, 13);
		label_41.TabIndex = 15;
		label_41.Text = Class439.smethod_0(-435276680);
		numericUpDown_6.Location = new Point(342, 21);
		numericUpDown_6.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_6.Name = Class439.smethod_0(-435276725);
		numericUpDown_6.Size = new Size(75, 20);
		numericUpDown_6.TabIndex = 13;
		numericUpDown_6.Value = new decimal(new int[4] { 7497, 0, 0, 0 });
		label_42.AutoSize = true;
		label_42.Location = new Point(308, 23);
		label_42.Name = Class439.smethod_0(-435276705);
		label_42.Size = new Size(26, 13);
		label_42.TabIndex = 12;
		label_42.Text = Class439.smethod_0(-435305829);
		textBox_28.Location = new Point(66, 20);
		textBox_28.Name = Class439.smethod_0(-435276763);
		textBox_28.Size = new Size(236, 20);
		textBox_28.TabIndex = 11;
		textBox_28.Text = Class439.smethod_0(-435406225);
		label_43.AutoSize = true;
		label_43.Location = new Point(29, 22);
		label_43.Name = Class439.smethod_0(-435276792);
		label_43.Size = new Size(29, 13);
		label_43.TabIndex = 10;
		label_43.Text = Class439.smethod_0(-435306291);
		tabPage_8.Controls.Add(numericUpDown_7);
		tabPage_8.Controls.Add(label_45);
		tabPage_8.Controls.Add(groupBox_0);
		tabPage_8.Location = new Point(4, 22);
		tabPage_8.Name = Class439.smethod_0(-435276778);
		tabPage_8.Padding = new Padding(3);
		tabPage_8.Size = new Size(471, 379);
		tabPage_8.TabIndex = 10;
		tabPage_8.Text = Class439.smethod_0(-435275803);
		tabPage_8.UseVisualStyleBackColor = true;
		numericUpDown_7.Location = new Point(237, 14);
		numericUpDown_7.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_7.Name = Class439.smethod_0(-435275829);
		numericUpDown_7.Size = new Size(71, 20);
		numericUpDown_7.TabIndex = 67;
		numericUpDown_7.Value = new decimal(new int[4] { 6001, 0, 0, 0 });
		label_45.AutoSize = true;
		label_45.Location = new Point(170, 16);
		label_45.Name = Class439.smethod_0(-435275810);
		label_45.Size = new Size(62, 13);
		label_45.TabIndex = 66;
		label_45.Text = Class439.smethod_0(-435302517);
		groupBox_0.Controls.Add(comboBox_15);
		groupBox_0.Controls.Add(label_72);
		groupBox_0.Controls.Add(checkBox_10);
		groupBox_0.Controls.Add(textBox_34);
		groupBox_0.Controls.Add(label_55);
		groupBox_0.Controls.Add(comboBox_8);
		groupBox_0.Controls.Add(label_46);
		groupBox_0.Controls.Add(comboBox_9);
		groupBox_0.Controls.Add(label_47);
		groupBox_0.Controls.Add(comboBox_10);
		groupBox_0.Controls.Add(numericUpDown_8);
		groupBox_0.Controls.Add(label_48);
		groupBox_0.Controls.Add(textBox_29);
		groupBox_0.Controls.Add(label_49);
		groupBox_0.Controls.Add(textBox_30);
		groupBox_0.Controls.Add(label_50);
		groupBox_0.Controls.Add(textBox_31);
		groupBox_0.Controls.Add(label_51);
		groupBox_0.Location = new Point(-4, 36);
		groupBox_0.Name = Class439.smethod_0(-435349999);
		groupBox_0.Size = new Size(479, 230);
		groupBox_0.TabIndex = 63;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435275848);
		comboBox_15.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_15.FormattingEnabled = true;
		comboBox_15.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435419863),
			Class439.smethod_0(-435275900)
		});
		comboBox_15.Location = new Point(128, 187);
		comboBox_15.Name = Class439.smethod_0(-435275882);
		comboBox_15.Size = new Size(72, 21);
		comboBox_15.TabIndex = 62;
		label_72.AutoSize = true;
		label_72.Location = new Point(38, 191);
		label_72.Name = Class439.smethod_0(-435387769);
		label_72.Size = new Size(77, 13);
		label_72.TabIndex = 61;
		label_72.Text = Class439.smethod_0(-435275905);
		checkBox_10.AutoSize = true;
		checkBox_10.Location = new Point(256, 71);
		checkBox_10.Name = Class439.smethod_0(-435275968);
		checkBox_10.Size = new Size(101, 17);
		checkBox_10.TabIndex = 60;
		checkBox_10.Text = Class439.smethod_0(-435303426);
		checkBox_10.UseVisualStyleBackColor = true;
		checkBox_10.CheckedChanged += checkBox_10_CheckedChanged;
		textBox_34.Location = new Point(75, 97);
		textBox_34.Name = Class439.smethod_0(-435275992);
		textBox_34.Size = new Size(175, 20);
		textBox_34.TabIndex = 59;
		label_55.AutoSize = true;
		label_55.Location = new Point(16, 100);
		label_55.Name = Class439.smethod_0(-435275982);
		label_55.Size = new Size(39, 13);
		label_55.TabIndex = 58;
		label_55.Text = Class439.smethod_0(-435277651);
		comboBox_8.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_8.FormattingEnabled = true;
		comboBox_8.Items.AddRange(new object[3]
		{
			Class439.smethod_0(-435410784),
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435276020)
		});
		comboBox_8.Location = new Point(128, 160);
		comboBox_8.Name = Class439.smethod_0(-435276007);
		comboBox_8.Size = new Size(72, 21);
		comboBox_8.TabIndex = 57;
		label_46.AutoSize = true;
		label_46.Location = new Point(63, 164);
		label_46.Name = Class439.smethod_0(-435276064);
		label_46.Size = new Size(56, 13);
		label_46.TabIndex = 56;
		label_46.Text = Class439.smethod_0(-435276093);
		comboBox_9.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_9.FormattingEnabled = true;
		comboBox_9.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435302851),
			Class439.smethod_0(-435302880)
		});
		comboBox_9.Location = new Point(128, 133);
		comboBox_9.Name = Class439.smethod_0(-435276074);
		comboBox_9.Size = new Size(121, 21);
		comboBox_9.TabIndex = 55;
		label_47.AutoSize = true;
		label_47.Location = new Point(38, 136);
		label_47.Name = Class439.smethod_0(-435276100);
		label_47.Size = new Size(84, 13);
		label_47.TabIndex = 54;
		label_47.Text = Class439.smethod_0(-435277327);
		comboBox_10.FormattingEnabled = true;
		comboBox_10.Location = new Point(96, 38);
		comboBox_10.Name = Class439.smethod_0(-435276142);
		comboBox_10.Size = new Size(274, 21);
		comboBox_10.TabIndex = 11;
		comboBox_10.Visible = false;
		comboBox_10.SelectedIndexChanged += comboBox_10_SelectedIndexChanged;
		comboBox_10.KeyDown += comboBox_10_KeyDown;
		numericUpDown_8.Location = new Point(387, 19);
		numericUpDown_8.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_8.Name = Class439.smethod_0(-435276186);
		numericUpDown_8.Size = new Size(71, 20);
		numericUpDown_8.TabIndex = 9;
		numericUpDown_8.Value = new decimal(new int[4] { 443, 0, 0, 0 });
		label_48.AutoSize = true;
		label_48.Location = new Point(355, 22);
		label_48.Name = Class439.smethod_0(-435276170);
		label_48.Size = new Size(26, 13);
		label_48.TabIndex = 8;
		label_48.Text = Class439.smethod_0(-435305829);
		textBox_29.Location = new Point(75, 19);
		textBox_29.Name = Class439.smethod_0(-435276194);
		textBox_29.Size = new Size(274, 20);
		textBox_29.TabIndex = 7;
		textBox_29.DoubleClick += textBox_29_DoubleClick;
		label_49.AutoSize = true;
		label_49.Location = new Point(40, 22);
		label_49.Name = Class439.smethod_0(-435276247);
		label_49.Size = new Size(29, 13);
		label_49.TabIndex = 6;
		label_49.Text = Class439.smethod_0(-435306291);
		textBox_30.Location = new Point(75, 71);
		textBox_30.Name = Class439.smethod_0(-435276239);
		textBox_30.Size = new Size(175, 20);
		textBox_30.TabIndex = 3;
		label_50.AutoSize = true;
		label_50.Location = new Point(16, 74);
		label_50.Name = Class439.smethod_0(-435276284);
		label_50.Size = new Size(53, 13);
		label_50.TabIndex = 2;
		label_50.Text = Class439.smethod_0(-435388141);
		textBox_31.Location = new Point(74, 48);
		textBox_31.Name = Class439.smethod_0(-435275296);
		textBox_31.Size = new Size(175, 20);
		textBox_31.TabIndex = 1;
		label_51.AutoSize = true;
		label_51.Location = new Point(40, 48);
		label_51.Name = Class439.smethod_0(-435275277);
		label_51.Size = new Size(29, 13);
		label_51.TabIndex = 0;
		label_51.Text = Class439.smethod_0(-435275297);
		tabPage_9.Controls.Add(checkBox_9);
		tabPage_9.Controls.Add(numericUpDown_9);
		tabPage_9.Controls.Add(label_52);
		tabPage_9.Controls.Add(textBox_32);
		tabPage_9.Controls.Add(label_53);
		tabPage_9.Controls.Add(textBox_33);
		tabPage_9.Controls.Add(label_54);
		tabPage_9.Location = new Point(4, 22);
		tabPage_9.Name = Class439.smethod_0(-435275350);
		tabPage_9.Padding = new Padding(3);
		tabPage_9.Size = new Size(471, 379);
		tabPage_9.TabIndex = 11;
		tabPage_9.Text = Class439.smethod_0(-435275334);
		tabPage_9.UseVisualStyleBackColor = true;
		checkBox_9.AutoSize = true;
		checkBox_9.Location = new Point(336, 50);
		checkBox_9.Name = Class439.smethod_0(-435275339);
		checkBox_9.Size = new Size(106, 17);
		checkBox_9.TabIndex = 54;
		checkBox_9.Text = Class439.smethod_0(-435275388);
		checkBox_9.UseVisualStyleBackColor = true;
		numericUpDown_9.Location = new Point(365, 18);
		numericUpDown_9.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_9.Name = Class439.smethod_0(-435275410);
		numericUpDown_9.Size = new Size(71, 20);
		numericUpDown_9.TabIndex = 15;
		numericUpDown_9.Value = new decimal(new int[4] { 11036, 0, 0, 0 });
		label_52.AutoSize = true;
		label_52.Location = new Point(333, 21);
		label_52.Name = Class439.smethod_0(-435275406);
		label_52.Size = new Size(26, 13);
		label_52.TabIndex = 14;
		label_52.Text = Class439.smethod_0(-435305829);
		textBox_32.Location = new Point(53, 18);
		textBox_32.Name = Class439.smethod_0(-435275449);
		textBox_32.Size = new Size(274, 20);
		textBox_32.TabIndex = 13;
		textBox_32.Text = Class439.smethod_0(-435404980);
		label_53.AutoSize = true;
		label_53.Location = new Point(18, 21);
		label_53.Name = Class439.smethod_0(-435275478);
		label_53.Size = new Size(29, 13);
		label_53.TabIndex = 12;
		label_53.Text = Class439.smethod_0(-435306291);
		textBox_33.Location = new Point(79, 47);
		textBox_33.Name = Class439.smethod_0(-435275457);
		textBox_33.Size = new Size(251, 20);
		textBox_33.TabIndex = 11;
		label_54.AutoSize = true;
		label_54.Location = new Point(18, 51);
		label_54.Name = Class439.smethod_0(-435275518);
		label_54.Size = new Size(55, 13);
		label_54.TabIndex = 10;
		label_54.Text = Class439.smethod_0(-435305876);
		tabPage_11.Controls.Add(checkBox_12);
		tabPage_11.Controls.Add(textBox_43);
		tabPage_11.Controls.Add(label_73);
		tabPage_11.Controls.Add(comboBox_14);
		tabPage_11.Controls.Add(label_71);
		tabPage_11.Controls.Add(linkLabel_0);
		tabPage_11.Controls.Add(pictureBox_0);
		tabPage_11.Controls.Add(pictureBox_1);
		tabPage_11.Controls.Add(checkBox_11);
		tabPage_11.Controls.Add(textBox_42);
		tabPage_11.Controls.Add(label_70);
		tabPage_11.Controls.Add(textBox_40);
		tabPage_11.Controls.Add(label_68);
		tabPage_11.Controls.Add(textBox_41);
		tabPage_11.Controls.Add(label_69);
		tabPage_11.Location = new Point(4, 22);
		tabPage_11.Name = Class439.smethod_0(-435275541);
		tabPage_11.Padding = new Padding(3);
		tabPage_11.Size = new Size(471, 379);
		tabPage_11.TabIndex = 13;
		tabPage_11.Text = Class439.smethod_0(-435275525);
		tabPage_11.UseVisualStyleBackColor = true;
		checkBox_12.AutoSize = true;
		checkBox_12.Location = new Point(82, 128);
		checkBox_12.Margin = new Padding(2);
		checkBox_12.Name = Class439.smethod_0(-435275531);
		checkBox_12.Size = new Size(76, 17);
		checkBox_12.TabIndex = 32;
		checkBox_12.Text = Class439.smethod_0(-435275560);
		checkBox_12.UseVisualStyleBackColor = true;
		textBox_43.Location = new Point(82, 96);
		textBox_43.Name = Class439.smethod_0(-435275607);
		textBox_43.Size = new Size(175, 20);
		textBox_43.TabIndex = 31;
		label_73.AutoSize = true;
		label_73.Location = new Point(21, 100);
		label_73.Name = Class439.smethod_0(-435344796);
		label_73.Size = new Size(47, 13);
		label_73.TabIndex = 30;
		label_73.Text = Class439.smethod_0(-435305931);
		comboBox_14.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_14.FormattingEnabled = true;
		comboBox_14.Location = new Point(82, 69);
		comboBox_14.Name = Class439.smethod_0(-435275597);
		comboBox_14.Size = new Size(282, 21);
		comboBox_14.TabIndex = 29;
		label_71.AutoSize = true;
		label_71.Location = new Point(30, 73);
		label_71.Name = Class439.smethod_0(-435387676);
		label_71.Size = new Size(41, 13);
		label_71.TabIndex = 28;
		label_71.Text = Class439.smethod_0(-435408068);
		linkLabel_0.AutoSize = true;
		linkLabel_0.Location = new Point(180, 355);
		linkLabel_0.Name = Class439.smethod_0(-435412217);
		linkLabel_0.Size = new Size(87, 13);
		linkLabel_0.TabIndex = 27;
		linkLabel_0.TabStop = true;
		linkLabel_0.Text = Class439.smethod_0(-435275643);
		linkLabel_0.Click += linkLabel_0_Click;
		pictureBox_0.BackgroundImageLayout = ImageLayout.None;
		pictureBox_0.Image = (Image)componentResourceManager.GetObject(Class439.smethod_0(-435412309));
		pictureBox_0.InitialImage = (Image)componentResourceManager.GetObject(Class439.smethod_0(-435275665));
		pictureBox_0.Location = new Point(273, 323);
		pictureBox_0.Name = Class439.smethod_0(-435412301);
		pictureBox_0.Size = new Size(192, 21);
		pictureBox_0.TabIndex = 26;
		pictureBox_0.TabStop = false;
		pictureBox_1.Image = (Image)componentResourceManager.GetObject(Class439.smethod_0(-435412227));
		pictureBox_1.InitialImage = (Image)componentResourceManager.GetObject(Class439.smethod_0(-435275698));
		pictureBox_1.Location = new Point(25, 316);
		pictureBox_1.Name = Class439.smethod_0(-435412283);
		pictureBox_1.Size = new Size(192, 32);
		pictureBox_1.TabIndex = 25;
		pictureBox_1.TabStop = false;
		checkBox_11.AutoSize = true;
		checkBox_11.Location = new Point(263, 44);
		checkBox_11.Name = Class439.smethod_0(-435275735);
		checkBox_11.Size = new Size(101, 17);
		checkBox_11.TabIndex = 24;
		checkBox_11.Text = Class439.smethod_0(-435303426);
		checkBox_11.UseVisualStyleBackColor = true;
		checkBox_11.CheckedChanged += checkBox_11_CheckedChanged;
		textBox_42.Location = new Point(117, 233);
		textBox_42.Name = Class439.smethod_0(-435275723);
		textBox_42.Size = new Size(328, 20);
		textBox_42.TabIndex = 21;
		textBox_42.Text = Class439.smethod_0(-435275760);
		textBox_42.Visible = false;
		label_70.AutoSize = true;
		label_70.Location = new Point(8, 237);
		label_70.Name = Class439.smethod_0(-435387473);
		label_70.Size = new Size(103, 13);
		label_70.TabIndex = 20;
		label_70.Text = Class439.smethod_0(-435274753);
		label_70.Visible = false;
		textBox_40.Location = new Point(82, 42);
		textBox_40.Name = Class439.smethod_0(-435274789);
		textBox_40.PasswordChar = '*';
		textBox_40.Size = new Size(175, 20);
		textBox_40.TabIndex = 19;
		label_68.AutoSize = true;
		label_68.Location = new Point(20, 46);
		label_68.Name = Class439.smethod_0(-435411506);
		label_68.Size = new Size(53, 13);
		label_68.TabIndex = 18;
		label_68.Text = Class439.smethod_0(-435388141);
		textBox_41.Location = new Point(82, 18);
		textBox_41.Name = Class439.smethod_0(-435274846);
		textBox_41.Size = new Size(175, 20);
		textBox_41.TabIndex = 17;
		label_69.AutoSize = true;
		label_69.Location = new Point(21, 22);
		label_69.Name = Class439.smethod_0(-435387401);
		label_69.Size = new Size(55, 13);
		label_69.TabIndex = 16;
		label_69.Text = Class439.smethod_0(-435305876);
		tabPage_13.Controls.Add(numericUpDown_14);
		tabPage_13.Controls.Add(label_80);
		tabPage_13.Controls.Add(checkBox_20);
		tabPage_13.Controls.Add(label_74);
		tabPage_13.Controls.Add(comboBox_16);
		tabPage_13.Controls.Add(checkBox_15);
		tabPage_13.Controls.Add(label_75);
		tabPage_13.Controls.Add(comboBox_17);
		tabPage_13.Controls.Add(checkBox_16);
		tabPage_13.Controls.Add(label_76);
		tabPage_13.Controls.Add(comboBox_18);
		tabPage_13.Controls.Add(checkBox_17);
		tabPage_13.Controls.Add(label_77);
		tabPage_13.Controls.Add(comboBox_19);
		tabPage_13.Controls.Add(checkBox_18);
		tabPage_13.Controls.Add(label_78);
		tabPage_13.Controls.Add(label_79);
		tabPage_13.Controls.Add(comboBox_20);
		tabPage_13.Controls.Add(checkBox_19);
		tabPage_13.Location = new Point(4, 22);
		tabPage_13.Name = Class439.smethod_0(-435274827);
		tabPage_13.Padding = new Padding(3);
		tabPage_13.Size = new Size(471, 379);
		tabPage_13.TabIndex = 15;
		tabPage_13.Text = Class439.smethod_0(-435274856);
		tabPage_13.UseVisualStyleBackColor = true;
		numericUpDown_14.Location = new Point(254, 97);
		numericUpDown_14.Maximum = new decimal(new int[4] { 32000, 0, 0, 0 });
		numericUpDown_14.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_14.Name = Class439.smethod_0(-435274898);
		numericUpDown_14.Size = new Size(53, 20);
		numericUpDown_14.TabIndex = 19;
		numericUpDown_14.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		label_80.AutoSize = true;
		label_80.Location = new Point(200, 99);
		label_80.Name = Class439.smethod_0(-435348550);
		label_80.Size = new Size(48, 13);
		label_80.TabIndex = 18;
		label_80.Text = Class439.smethod_0(-435274881);
		checkBox_20.AutoSize = true;
		checkBox_20.Location = new Point(24, 15);
		checkBox_20.Name = Class439.smethod_0(-435274929);
		checkBox_20.Size = new Size(113, 17);
		checkBox_20.TabIndex = 17;
		checkBox_20.Text = Class439.smethod_0(-435274923);
		checkBox_20.UseVisualStyleBackColor = true;
		checkBox_20.CheckedChanged += checkBox_20_CheckedChanged;
		label_74.AutoSize = true;
		label_74.Enabled = false;
		label_74.Location = new Point(166, 181);
		label_74.Name = Class439.smethod_0(-435274958);
		label_74.Size = new Size(15, 13);
		label_74.TabIndex = 16;
		label_74.Text = Class439.smethod_0(-435369017);
		comboBox_16.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_16.Enabled = false;
		comboBox_16.FormattingEnabled = true;
		comboBox_16.Items.AddRange(new object[10]
		{
			Class439.smethod_0(-435357727),
			Class439.smethod_0(-435357917),
			Class439.smethod_0(-435358125),
			Class439.smethod_0(-435385586),
			Class439.smethod_0(-435356985),
			Class439.smethod_0(-435350512),
			Class439.smethod_0(-435349527),
			Class439.smethod_0(-435349530),
			Class439.smethod_0(-435368622),
			Class439.smethod_0(-435349505)
		});
		comboBox_16.Location = new Point(86, 177);
		comboBox_16.Name = Class439.smethod_0(-435275003);
		comboBox_16.Size = new Size(74, 21);
		comboBox_16.TabIndex = 15;
		checkBox_15.AutoSize = true;
		checkBox_15.Enabled = false;
		checkBox_15.Location = new Point(24, 180);
		checkBox_15.Name = Class439.smethod_0(-435274987);
		checkBox_15.Size = new Size(55, 17);
		checkBox_15.TabIndex = 14;
		checkBox_15.Text = Class439.smethod_0(-435275036);
		checkBox_15.UseVisualStyleBackColor = true;
		label_75.AutoSize = true;
		label_75.Enabled = false;
		label_75.Location = new Point(166, 154);
		label_75.Name = Class439.smethod_0(-435349327);
		label_75.Size = new Size(15, 13);
		label_75.TabIndex = 13;
		label_75.Text = Class439.smethod_0(-435369017);
		comboBox_17.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_17.Enabled = false;
		comboBox_17.FormattingEnabled = true;
		comboBox_17.Items.AddRange(new object[10]
		{
			Class439.smethod_0(-435357727),
			Class439.smethod_0(-435357917),
			Class439.smethod_0(-435358125),
			Class439.smethod_0(-435385586),
			Class439.smethod_0(-435356985),
			Class439.smethod_0(-435350512),
			Class439.smethod_0(-435349527),
			Class439.smethod_0(-435349530),
			Class439.smethod_0(-435368622),
			Class439.smethod_0(-435349505)
		});
		comboBox_17.Location = new Point(86, 150);
		comboBox_17.Name = Class439.smethod_0(-435275023);
		comboBox_17.Size = new Size(74, 21);
		comboBox_17.TabIndex = 12;
		checkBox_16.AutoSize = true;
		checkBox_16.Enabled = false;
		checkBox_16.Location = new Point(24, 153);
		checkBox_16.Name = Class439.smethod_0(-435275070);
		checkBox_16.Size = new Size(49, 17);
		checkBox_16.TabIndex = 11;
		checkBox_16.Text = Class439.smethod_0(-435275042);
		checkBox_16.UseVisualStyleBackColor = true;
		label_76.AutoSize = true;
		label_76.Enabled = false;
		label_76.Location = new Point(166, 127);
		label_76.Name = Class439.smethod_0(-435349231);
		label_76.Size = new Size(15, 13);
		label_76.TabIndex = 10;
		label_76.Text = Class439.smethod_0(-435369017);
		comboBox_18.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_18.Enabled = false;
		comboBox_18.FormattingEnabled = true;
		comboBox_18.Items.AddRange(new object[10]
		{
			Class439.smethod_0(-435357727),
			Class439.smethod_0(-435357917),
			Class439.smethod_0(-435358125),
			Class439.smethod_0(-435385586),
			Class439.smethod_0(-435356985),
			Class439.smethod_0(-435350512),
			Class439.smethod_0(-435349527),
			Class439.smethod_0(-435349530),
			Class439.smethod_0(-435368622),
			Class439.smethod_0(-435349505)
		});
		comboBox_18.Location = new Point(86, 123);
		comboBox_18.Name = Class439.smethod_0(-435275052);
		comboBox_18.Size = new Size(74, 21);
		comboBox_18.TabIndex = 9;
		checkBox_17.AutoSize = true;
		checkBox_17.Enabled = false;
		checkBox_17.Location = new Point(24, 126);
		checkBox_17.Name = Class439.smethod_0(-435275100);
		checkBox_17.Size = new Size(57, 17);
		checkBox_17.TabIndex = 8;
		checkBox_17.Text = Class439.smethod_0(-435275081);
		checkBox_17.UseVisualStyleBackColor = true;
		label_77.AutoSize = true;
		label_77.Enabled = false;
		label_77.Location = new Point(166, 100);
		label_77.Name = Class439.smethod_0(-435349193);
		label_77.Size = new Size(15, 13);
		label_77.TabIndex = 7;
		label_77.Text = Class439.smethod_0(-435369017);
		comboBox_19.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_19.Enabled = false;
		comboBox_19.FormattingEnabled = true;
		comboBox_19.Items.AddRange(new object[10]
		{
			Class439.smethod_0(-435357727),
			Class439.smethod_0(-435357917),
			Class439.smethod_0(-435358125),
			Class439.smethod_0(-435385586),
			Class439.smethod_0(-435356985),
			Class439.smethod_0(-435350512),
			Class439.smethod_0(-435349527),
			Class439.smethod_0(-435349530),
			Class439.smethod_0(-435368622),
			Class439.smethod_0(-435349505)
		});
		comboBox_19.Location = new Point(86, 96);
		comboBox_19.Name = Class439.smethod_0(-435275136);
		comboBox_19.Size = new Size(74, 21);
		comboBox_19.TabIndex = 6;
		checkBox_18.AutoSize = true;
		checkBox_18.Enabled = false;
		checkBox_18.Location = new Point(24, 99);
		checkBox_18.Name = Class439.smethod_0(-435275120);
		checkBox_18.Size = new Size(56, 17);
		checkBox_18.TabIndex = 5;
		checkBox_18.Text = Class439.smethod_0(-435275165);
		checkBox_18.UseVisualStyleBackColor = true;
		label_78.AutoSize = true;
		label_78.Enabled = false;
		label_78.Location = new Point(166, 73);
		label_78.Name = Class439.smethod_0(-435344866);
		label_78.Size = new Size(15, 13);
		label_78.TabIndex = 4;
		label_78.Text = Class439.smethod_0(-435369017);
		label_79.AutoSize = true;
		label_79.Enabled = false;
		label_79.Location = new Point(158, 39);
		label_79.Name = Class439.smethod_0(-435343935);
		label_79.Size = new Size(149, 13);
		label_79.TabIndex = 3;
		label_79.Text = Class439.smethod_0(-435275140);
		comboBox_20.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_20.Enabled = false;
		comboBox_20.FormattingEnabled = true;
		comboBox_20.Items.AddRange(new object[10]
		{
			Class439.smethod_0(-435357727),
			Class439.smethod_0(-435357917),
			Class439.smethod_0(-435358125),
			Class439.smethod_0(-435385586),
			Class439.smethod_0(-435356985),
			Class439.smethod_0(-435350512),
			Class439.smethod_0(-435349527),
			Class439.smethod_0(-435349530),
			Class439.smethod_0(-435368622),
			Class439.smethod_0(-435349505)
		});
		comboBox_20.Location = new Point(86, 69);
		comboBox_20.Name = Class439.smethod_0(-435275178);
		comboBox_20.Size = new Size(74, 21);
		comboBox_20.TabIndex = 2;
		checkBox_19.AutoSize = true;
		checkBox_19.Enabled = false;
		checkBox_19.Location = new Point(24, 72);
		checkBox_19.Name = Class439.smethod_0(-435275226);
		checkBox_19.Size = new Size(61, 17);
		checkBox_19.TabIndex = 0;
		checkBox_19.Text = Class439.smethod_0(-435275215);
		checkBox_19.UseVisualStyleBackColor = true;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Items.AddRange(new object[6]
		{
			Class439.smethod_0(-435357577),
			Class439.smethod_0(-435298478),
			Class439.smethod_0(-435298520),
			Class439.smethod_0(-435298522),
			Class439.smethod_0(-435298436),
			Class439.smethod_0(-435299124)
		});
		comboBox_1.Location = new Point(159, 59);
		comboBox_1.Name = Class439.smethod_0(-435275262);
		comboBox_1.Size = new Size(128, 21);
		comboBox_1.TabIndex = 4;
		comboBox_1.SelectedIndexChanged += comboBox_1_SelectedIndexChanged;
		label_1.AutoSize = true;
		label_1.Location = new Point(36, 61);
		label_1.Name = Class439.smethod_0(-435275248);
		label_1.Size = new Size(114, 13);
		label_1.TabIndex = 3;
		label_1.Text = Class439.smethod_0(-435274265);
		button_0.Location = new Point(329, 500);
		button_0.Name = Class439.smethod_0(-435388222);
		button_0.Size = new Size(73, 25);
		button_0.TabIndex = 5;
		button_0.Text = Class439.smethod_0(-435391000);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(408, 500);
		button_1.Name = Class439.smethod_0(-435388174);
		button_1.Size = new Size(73, 25);
		button_1.TabIndex = 6;
		button_1.Text = Class439.smethod_0(-435380492);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		label_20.AutoSize = true;
		label_20.Location = new Point(77, 9);
		label_20.Name = Class439.smethod_0(-435274301);
		label_20.Size = new Size(73, 13);
		label_20.TabIndex = 7;
		label_20.Text = Class439.smethod_0(-435274284);
		textBox_14.Location = new Point(159, 6);
		textBox_14.Name = Class439.smethod_0(-435274309);
		textBox_14.Size = new Size(305, 20);
		textBox_14.TabIndex = 8;
		textBox_14.TextChanged += textBox_14_TextChanged;
		openFileDialog_0.DefaultExt = Class439.smethod_0(-435274356);
		openFileDialog_0.Filter = Class439.smethod_0(-435274342);
		openFileDialog_0.RestoreDirectory = true;
		button_5.Location = new Point(389, 30);
		button_5.Name = Class439.smethod_0(-435274374);
		button_5.Size = new Size(75, 23);
		button_5.TabIndex = 9;
		button_5.Text = Class439.smethod_0(-435274422);
		button_5.UseVisualStyleBackColor = true;
		button_5.Click += button_5_Click;
		button_6.Location = new Point(389, 60);
		button_6.Name = Class439.smethod_0(-435274425);
		button_6.Size = new Size(75, 23);
		button_6.TabIndex = 10;
		button_6.Text = Class439.smethod_0(-435274409);
		button_6.UseVisualStyleBackColor = true;
		button_6.Click += button_6_Click;
		saveFileDialog_0.FileName = Class439.smethod_0(-435274464);
		saveFileDialog_0.Filter = Class439.smethod_0(-435274441);
		openFileDialog_1.Filter = Class439.smethod_0(-435274441);
		openFileDialog_1.RestoreDirectory = true;
		checkBox_7.AutoSize = true;
		checkBox_7.Location = new Point(5, 505);
		checkBox_7.Name = Class439.smethod_0(-435274475);
		checkBox_7.Size = new Size(116, 17);
		checkBox_7.TabIndex = 52;
		checkBox_7.Text = Class439.smethod_0(-435274510);
		checkBox_7.UseVisualStyleBackColor = true;
		openFileDialog_2.DefaultExt = Class439.smethod_0(-435274533);
		openFileDialog_2.Filter = Class439.smethod_0(-435274543);
		openFileDialog_2.RestoreDirectory = true;
		saveFileDialog_1.Filter = Class439.smethod_0(-435274543);
		saveFileDialog_1.RestoreDirectory = true;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(484, 530);
		base.Controls.Add(checkBox_7);
		base.Controls.Add(button_6);
		base.Controls.Add(button_5);
		base.Controls.Add(textBox_14);
		base.Controls.Add(label_20);
		base.Controls.Add(button_1);
		base.Controls.Add(button_0);
		base.Controls.Add(comboBox_1);
		base.Controls.Add(label_1);
		base.Controls.Add(tabControl_0);
		base.Controls.Add(comboBox_0);
		base.Controls.Add(label_0);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435274570);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435274593);
		tabControl_0.ResumeLayout(performLayout: false);
		tabPage_10.ResumeLayout(performLayout: false);
		tabPage_10.PerformLayout();
		((ISupportInitialize)numericUpDown_11).EndInit();
		((ISupportInitialize)numericUpDown_10).EndInit();
		tabPage_3.ResumeLayout(performLayout: false);
		tabPage_3.PerformLayout();
		((ISupportInitialize)dataGridView_0).EndInit();
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		tabPage_12.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_1).EndInit();
		tabPage_0.ResumeLayout(performLayout: false);
		tabPage_0.PerformLayout();
		((ISupportInitialize)numericUpDown_0).EndInit();
		tabPage_1.ResumeLayout(performLayout: false);
		tabPage_1.PerformLayout();
		((ISupportInitialize)numericUpDown_1).EndInit();
		tabPage_2.ResumeLayout(performLayout: false);
		tabPage_2.PerformLayout();
		((ISupportInitialize)numericUpDown_13).EndInit();
		((ISupportInitialize)numericUpDown_12).EndInit();
		((ISupportInitialize)numericUpDown_2).EndInit();
		tabPage_4.ResumeLayout(performLayout: false);
		tabPage_4.PerformLayout();
		((ISupportInitialize)numericUpDown_3).EndInit();
		tabPage_5.ResumeLayout(performLayout: false);
		tabPage_5.PerformLayout();
		((ISupportInitialize)numericUpDown_4).EndInit();
		tabPage_6.ResumeLayout(performLayout: false);
		tabPage_6.PerformLayout();
		tabPage_7.ResumeLayout(performLayout: false);
		tabPage_7.PerformLayout();
		((ISupportInitialize)numericUpDown_5).EndInit();
		((ISupportInitialize)numericUpDown_6).EndInit();
		tabPage_8.ResumeLayout(performLayout: false);
		tabPage_8.PerformLayout();
		((ISupportInitialize)numericUpDown_7).EndInit();
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		((ISupportInitialize)numericUpDown_8).EndInit();
		tabPage_9.ResumeLayout(performLayout: false);
		tabPage_9.PerformLayout();
		((ISupportInitialize)numericUpDown_9).EndInit();
		tabPage_11.ResumeLayout(performLayout: false);
		tabPage_11.PerformLayout();
		((ISupportInitialize)pictureBox_0).EndInit();
		((ISupportInitialize)pictureBox_1).EndInit();
		tabPage_13.ResumeLayout(performLayout: false);
		tabPage_13.PerformLayout();
		((ISupportInitialize)numericUpDown_14).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	private bool method_10(GClass12 gclass12_0)
	{
		return gclass12_0.string_0 == comboBox_4.Text;
	}

	private bool method_11(GClass12 gclass12_0)
	{
		return gclass12_0.string_0 == comboBox_10.Text;
	}
}
