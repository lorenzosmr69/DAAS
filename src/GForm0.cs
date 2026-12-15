using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAAS.Strategies;
using DAAS.Strategies.Triangular;
using FXCommonObjects;

public sealed class GForm0 : Form
{
	private sealed class Class106
	{
		public string string_0;

		public string string_1;

		public string string_2;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_0;
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_1;
		}

		internal bool method_2(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_2;
		}
	}

	[Serializable]
	private sealed class Class107
	{
		public static readonly Class107 class107_0 = new Class107();

		public static WebBrowserNavigatingEventHandler webBrowserNavigatingEventHandler_0;

		internal void method_0(object sender, WebBrowserNavigatingEventArgs e)
		{
			e.Cancel = true;
			Process.Start(e.Url.AbsoluteUri);
		}
	}

	private TriangularStrategy triangularStrategy_0;

	private string string_0;

	private List<FXSession> list_0;

	private GClass57 gclass57_0;

	private BindingSource bindingSource_0;

	private BindingSource bindingSource_1;

	private BindingSource bindingSource_2;

	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private static string string_1 = Class439.smethod_0(-435290624);

	private IContainer icontainer_0;

	private ComboBox comboBox_0;

	private TextBox textBox_0;

	private TabPage tabPage_0;

	private ComboBox comboBox_1;

	private Label label_0;

	private ComboBox comboBox_2;

	private Label label_1;

	private Label label_2;

	private Label label_3;

	private GroupBox groupBox_0;

	private RadioButton radioButton_0;

	private RadioButton radioButton_1;

	private CheckBox checkBox_0;

	private Label label_4;

	private NumericUpDown numericUpDown_0;

	private Label label_5;

	private Label label_6;

	private NumericUpDown numericUpDown_1;

	private Label label_7;

	public DateTimePicker dateTimePicker_0;

	public DateTimePicker dateTimePicker_1;

	private Label label_8;

	private Label label_9;

	private TabControl tabControl_0;

	private TabPage tabPage_1;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

	private ToolStripMenuItem toolStripMenuItem_1;

	private ToolStripMenuItem toolStripMenuItem_2;

	private ToolStripMenuItem toolStripMenuItem_3;

	private TabPage tabPage_2;

	public ListBox listBox_0;

	private Splitter splitter_0;

	private Panel panel_0;

	private TextBox textBox_1;

	private Label label_10;

	private Timer timer_0;

	private Panel panel_1;

	private CheckBox checkBox_1;

	private Button button_0;

	private Button button_1;

	private Button button_2;

	private Button button_3;

	private CheckBox checkBox_2;

	private TextBox textBox_2;

	private Label label_11;

	private TextBox textBox_3;

	private Label label_12;

	private GroupBox groupBox_1;

	private ComboBox comboBox_3;

	private Label label_13;

	private ComboBox comboBox_4;

	private Label label_14;

	private ComboBox comboBox_5;

	private Label label_15;

	private GroupBox groupBox_2;

	private Label label_16;

	private RichTextBox richTextBox_0;

	private Label label_17;

	private RichTextBox richTextBox_1;

	private Label label_18;

	private RichTextBox richTextBox_2;

	private Panel panel_2;

	private Splitter splitter_1;

	private Splitter splitter_2;

	public DataGridView dataGridView_0;

	private Panel panel_3;

	private Splitter splitter_3;

	private Panel panel_4;

	private TabControl tabControl_1;

	private TabPage tabPage_3;

	private Panel panel_5;

	private TabPage tabPage_4;

	private Button button_4;

	private ContextMenuStrip contextMenuStrip_1;

	private CheckBox checkBox_3;

	private GroupBox groupBox_3;

	private GroupBox groupBox_4;

	private NumericUpDown numericUpDown_2;

	private Label label_19;

	private NumericUpDown numericUpDown_3;

	private Label label_20;

	private NumericUpDown numericUpDown_4;

	private Label label_21;

	private NumericUpDown numericUpDown_5;

	private Label label_22;

	private GroupBox groupBox_5;

	private NumericUpDown numericUpDown_6;

	private Label label_23;

	private NumericUpDown numericUpDown_7;

	private Label label_24;

	private NumericUpDown numericUpDown_8;

	private Label label_25;

	private NumericUpDown numericUpDown_9;

	private Label label_26;

	private NumericUpDown numericUpDown_10;

	private Label label_27;

	private NumericUpDown numericUpDown_11;

	private Label label_28;

	private NumericUpDown numericUpDown_12;

	private Label label_29;

	private NumericUpDown numericUpDown_13;

	private Label label_30;

	private CheckBox checkBox_4;

	public DataGridView dataGridView_1;

	public DataGridView dataGridView_2;

	private ContextMenuStrip contextMenuStrip_2;

	private ToolStripMenuItem toolStripMenuItem_4;

	private ToolStripMenuItem toolStripMenuItem_5;

	private ToolStripMenuItem toolStripMenuItem_6;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_5;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_6;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_7;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_8;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_9;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_10;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_11;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_12;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_13;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_14;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_15;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_16;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_17;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_18;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_19;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_20;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_21;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_22;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_23;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_24;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_25;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_26;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_27;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_28;

	private NumericUpDown numericUpDown_14;

	private Label label_31;

	private ToolStripMenuItem toolStripMenuItem_7;

	private ToolStripMenuItem toolStripMenuItem_8;

	private NumericUpDown numericUpDown_15;

	private Label label_32;

	private ToolStripMenuItem toolStripMenuItem_9;

	private ToolStripMenuItem toolStripMenuItem_10;

	private ContextMenuStrip contextMenuStrip_3;

	private ToolStripMenuItem toolStripMenuItem_11;

	private ToolStripMenuItem toolStripMenuItem_12;

	private ToolStripMenuItem toolStripMenuItem_13;

	private ToolStripMenuItem toolStripMenuItem_14;

	private GroupBox groupBox_6;

	private RadioButton radioButton_2;

	private RadioButton radioButton_3;

	private RadioButton radioButton_4;

	private ToolStripMenuItem toolStripMenuItem_15;

	private ToolStripMenuItem toolStripMenuItem_16;

	private WebBrowser webBrowser_0;

	private GroupBox groupBox_7;

	public DateTimePicker dateTimePicker_2;

	private Label label_33;

	private CheckBox checkBox_5;

	private CheckBox checkBox_6;

	private CheckBox checkBox_7;

	private CheckBox checkBox_8;

	private CheckBox checkBox_9;

	private CheckBox checkBox_10;

	private CheckBox checkBox_11;

	private Label label_34;

	private Label label_35;

	public DateTimePicker dateTimePicker_3;

	public DateTimePicker dateTimePicker_4;

	private NumericUpDown numericUpDown_16;

	private Label label_36;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_29;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_30;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_31;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_32;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_33;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_34;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_35;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_36;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_37;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_38;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_39;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_40;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_41;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_42;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_43;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_44;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_45;

	private CheckBox checkBox_12;

	private GroupBox groupBox_8;

	private TextBox textBox_4;

	private Label label_37;

	private TextBox textBox_5;

	private Label label_38;

	private TextBox textBox_6;

	private Label label_39;

	private Label label_40;

	private NumericUpDown numericUpDown_17;

	private Label label_41;

	public GForm0(TriangularStrategy triangularStrategy_1, string string_2, List<FXSession> list_1, GClass57 gclass57_1)
	{
		triangularStrategy_0 = triangularStrategy_1;
		string_0 = string_2;
		gclass57_0 = gclass57_1;
		list_0 = list_1;
		method_4();
		method_0();
		Text = Class439.smethod_0(-435290583) + triangularStrategy_1.label;
		GClass30.smethod_10(dataGridView_0);
		comboBox_0.SelectedValueChanged -= comboBox_0_SelectedValueChanged;
		comboBox_2.SelectedValueChanged -= comboBox_2_SelectedValueChanged;
		comboBox_1.SelectedValueChanged -= comboBox_1_SelectedValueChanged;
		bindingSource_0 = new BindingSource();
		bindingSource_1 = new BindingSource();
		bindingSource_2 = new BindingSource();
		bindingSource_0.DataSource = list_1;
		bindingSource_1.DataSource = list_1;
		bindingSource_2.DataSource = list_1;
		comboBox_0.DataSource = bindingSource_0;
		comboBox_2.DataSource = bindingSource_1;
		comboBox_1.DataSource = bindingSource_2;
		comboBox_0.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_0.ValueMember = Class439.smethod_0(-435369967);
		comboBox_2.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_2.ValueMember = Class439.smethod_0(-435369967);
		comboBox_1.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_1.ValueMember = Class439.smethod_0(-435369967);
		if (triangularStrategy_0 != null)
		{
			Text = triangularStrategy_0.type.ToString() + Class439.smethod_0(-435368985) + gclass57_0.method_3(Class439.smethod_0(-435358168)) + Class439.smethod_0(-435406247) + triangularStrategy_0.label + Class439.smethod_0(-435388342) + gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435406247) + triangularStrategy_0.connectionsInfo();
			button_0.Enabled = triangularStrategy_0.status == StrategyStatus.Stopped;
			button_1.Enabled = triangularStrategy_0.status == StrategyStatus.Running;
			toolStripMenuItem_8.Enabled = triangularStrategy_0.status == StrategyStatus.Running;
			toolStripMenuItem_12.Enabled = triangularStrategy_0.status == StrategyStatus.Running;
			if (triangularStrategy_0.status == StrategyStatus.Running)
			{
				tabPage_0.smethod_0(bool_0: false);
			}
			checkBox_2.Checked = triangularStrategy_0.singleSession;
			checkBox_1.Checked = triangularStrategy_0.autorun;
			textBox_0.Text = triangularStrategy_0.label;
			comboBox_0.SelectedItem = triangularStrategy_0.SlowSession1;
			comboBox_2.SelectedItem = triangularStrategy_0.SlowSession2;
			comboBox_1.SelectedItem = triangularStrategy_0.SlowSession3;
			dateTimePicker_1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, triangularStrategy_0.TimeToStartTrade.Hours, triangularStrategy_0.TimeToStartTrade.Minutes, 0);
			dateTimePicker_0.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, triangularStrategy_0.TimeToStopTrade.Hours, triangularStrategy_0.TimeToStopTrade.Minutes, 0);
			numericUpDown_1.Value = triangularStrategy_0.MinOrdLifetime;
			numericUpDown_17.Value = triangularStrategy_0.MaxOrdLifetime;
			numericUpDown_0.Value = triangularStrategy_0.TradePause;
			checkBox_0.Checked = triangularStrategy_0.UseNewsFilter;
			radioButton_0.Checked = triangularStrategy_0.NewsAction == 1;
			radioButton_1.Checked = triangularStrategy_0.NewsAction == 0;
			checkBox_3.Checked = triangularStrategy_0.TradeRealVolume;
			checkBox_4.Checked = triangularStrategy_0.EmulatorMode;
			numericUpDown_14.Value = triangularStrategy_0.MaxErrors;
			numericUpDown_15.Value = Math.Max(triangularStrategy_0.MaxDeals, 1m);
			numericUpDown_16.Value = triangularStrategy_0.MaxDealsTotal;
			checkBox_12.Checked = triangularStrategy_0.AllowHedging;
			comboBox_3.Text = triangularStrategy_0.symbolFormat1;
			comboBox_5.Text = triangularStrategy_0.symbolFormat2;
			comboBox_4.Text = triangularStrategy_0.symbolFormat3;
			textBox_6.Text = triangularStrategy_0.Comment1;
			textBox_5.Text = triangularStrategy_0.Comment2;
			textBox_4.Text = triangularStrategy_0.Comment3;
			richTextBox_2.Text = triangularStrategy_0.Mapping1;
			richTextBox_1.Text = triangularStrategy_0.Mapping2;
			richTextBox_0.Text = triangularStrategy_0.Mapping3;
			numericUpDown_13.Value = (decimal)triangularStrategy_0.lotOptions1.minLot;
			numericUpDown_11.Value = (decimal)triangularStrategy_0.lotOptions1.maxLot;
			numericUpDown_12.Value = (decimal)triangularStrategy_0.lotOptions1.lotStep;
			numericUpDown_10.Value = (decimal)triangularStrategy_0.lotOptions1.lotMultiplier;
			numericUpDown_9.Value = (decimal)triangularStrategy_0.lotOptions2.minLot;
			numericUpDown_7.Value = (decimal)triangularStrategy_0.lotOptions2.maxLot;
			numericUpDown_8.Value = (decimal)triangularStrategy_0.lotOptions2.lotStep;
			numericUpDown_6.Value = (decimal)triangularStrategy_0.lotOptions2.lotMultiplier;
			numericUpDown_5.Value = (decimal)triangularStrategy_0.lotOptions3.minLot;
			numericUpDown_3.Value = (decimal)triangularStrategy_0.lotOptions3.maxLot;
			numericUpDown_4.Value = (decimal)triangularStrategy_0.lotOptions3.lotStep;
			numericUpDown_2.Value = (decimal)triangularStrategy_0.lotOptions3.lotMultiplier;
			if (triangularStrategy_0.closeOption == CloseOptions.Disabled)
			{
				radioButton_4.Checked = true;
			}
			if (triangularStrategy_0.closeOption == CloseOptions.EndOfDay)
			{
				radioButton_3.Checked = true;
			}
			if (triangularStrategy_0.closeOption == CloseOptions.Profitable)
			{
				radioButton_2.Checked = true;
			}
			dateTimePicker_4.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, triangularStrategy_0.CloseTimeS.Hours, triangularStrategy_0.CloseTimeS.Minutes, 0);
			dateTimePicker_3.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, triangularStrategy_0.CloseTimeF.Hours, triangularStrategy_0.CloseTimeF.Minutes, 0);
			checkBox_10.Checked = triangularStrategy_0.CloseOnMonday;
			checkBox_9.Checked = triangularStrategy_0.CloseOnTuesday;
			checkBox_8.Checked = triangularStrategy_0.CloseOnWednesday;
			checkBox_7.Checked = triangularStrategy_0.CloseOnThursday;
			checkBox_6.Checked = triangularStrategy_0.CloseOnFriday;
			checkBox_5.Checked = triangularStrategy_0.CloseOnSaturday;
			dateTimePicker_2.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, triangularStrategy_0.CloseTime.Hours, triangularStrategy_0.CloseTime.Minutes, 0);
			checkBox_11.Checked = triangularStrategy_0.UseTimeForClose;
			for (int i = 0; i < triangularStrategy_0.rings.Count; i++)
			{
				DataGridViewRowCollection rows = dataGridView_0.Rows;
				object[] values = triangularStrategy_0.rings[i].toGridRow();
				rows.Add(values);
			}
		}
		timer_0.Enabled = true;
		GClass17.smethod_1(button_3);
		button_3.Enabled = false;
		comboBox_0.SelectedValueChanged += comboBox_0_SelectedValueChanged;
		comboBox_2.SelectedValueChanged += comboBox_2_SelectedValueChanged;
		comboBox_1.SelectedValueChanged += comboBox_1_SelectedValueChanged;
		webBrowser_0.Navigating += Class107.class107_0.method_0;
	}

	private void method_0()
	{
		checkBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435357974));
		checkBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369125));
		button_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369135));
		button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369169));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369179));
		tabPage_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369165));
		tabPage_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369207));
		tabPage_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369209));
		button_4.Text = gclass57_0.method_3(Class439.smethod_0(-435297830));
		dataGridViewCheckBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368514));
		dataGridViewTextBoxColumn_29.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358168));
		dataGridViewTextBoxColumn_30.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_31.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_32.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839)) + Class439.smethod_0(-435355336);
		dataGridViewTextBoxColumn_33.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435297840));
		dataGridViewTextBoxColumn_34.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435329636)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_35.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435329636)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_36.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435329636)) + Class439.smethod_0(-435355336);
		dataGridViewTextBoxColumn_37.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355373)) + Class439.smethod_0(-435292753);
		dataGridViewTextBoxColumn_38.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435329803)) + Class439.smethod_0(-435292753);
		dataGridViewTextBoxColumn_39.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435297874));
		dataGridViewTextBoxColumn_40.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435297884));
		dataGridViewTextBoxColumn_41.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332154)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_42.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332154)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_43.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332154)) + Class439.smethod_0(-435355336);
		dataGridViewTextBoxColumn_44.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435297870));
		dataGridViewTextBoxColumn_45.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435297912));
		dataGridViewTextBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332200));
		dataGridViewTextBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358175));
		dataGridViewTextBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435369079));
		dataGridViewTextBoxColumn_5.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_6.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_7.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_8.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_9.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_10.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_11.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_13.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332200));
		dataGridViewTextBoxColumn_14.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358175));
		dataGridViewTextBoxColumn_15.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332244));
		dataGridViewTextBoxColumn_16.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435369079));
		dataGridViewTextBoxColumn_17.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_18.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_19.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_20.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_21.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_22.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_23.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368476));
		dataGridViewTextBoxColumn_24.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_25.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368913));
		dataGridViewTextBoxColumn_26.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368923));
		dataGridViewTextBoxColumn_27.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368909));
		dataGridViewTextBoxColumn_28.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		label_2.Text = gclass57_0.method_3(Class439.smethod_0(-435358168));
		label_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435369081);
		label_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435369060);
		label_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435355336);
		groupBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369247));
		checkBox_11.Text = gclass57_0.method_3(Class439.smethod_0(-435333094));
		checkBox_12.Text = gclass57_0.method_3(Class439.smethod_0(-435297914));
		label_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		checkBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435329871));
		label_32.Text = gclass57_0.method_3(Class439.smethod_0(-435297892));
		label_36.Text = gclass57_0.method_3(Class439.smethod_0(-435297942));
		label_12.Text = gclass57_0.method_3(Class439.smethod_0(-435332251));
		label_11.Text = gclass57_0.method_3(Class439.smethod_0(-435297952));
		groupBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435297922));
		label_13.Text = gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435369081);
		label_15.Text = gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435369060);
		label_14.Text = gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435355336);
		groupBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435368749));
		label_39.Text = gclass57_0.method_3(Class439.smethod_0(-435368749)) + Class439.smethod_0(-435369081);
		label_38.Text = gclass57_0.method_3(Class439.smethod_0(-435368749)) + Class439.smethod_0(-435369060);
		label_37.Text = gclass57_0.method_3(Class439.smethod_0(-435368749)) + Class439.smethod_0(-435355336);
		groupBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369326));
		label_18.Text = gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435369081);
		label_17.Text = gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435369060);
		label_16.Text = gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435355336);
		groupBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369438));
		checkBox_10.Text = gclass57_0.method_3(Class439.smethod_0(-435369416));
		checkBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435369418));
		checkBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435369460));
		checkBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369446));
		checkBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369456));
		checkBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435368466));
		label_33.Text = gclass57_0.method_3(Class439.smethod_0(-435368476));
		groupBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435297932));
		label_30.Text = gclass57_0.method_3(Class439.smethod_0(-435297982));
		label_28.Text = gclass57_0.method_3(Class439.smethod_0(-435297960));
		label_29.Text = gclass57_0.method_3(Class439.smethod_0(-435297962));
		label_27.Text = gclass57_0.method_3(Class439.smethod_0(-435298004));
		groupBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435297990));
		label_26.Text = gclass57_0.method_3(Class439.smethod_0(-435297982));
		label_24.Text = gclass57_0.method_3(Class439.smethod_0(-435297960));
		label_25.Text = gclass57_0.method_3(Class439.smethod_0(-435297962));
		label_23.Text = gclass57_0.method_3(Class439.smethod_0(-435298004));
		groupBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435298000));
		label_22.Text = gclass57_0.method_3(Class439.smethod_0(-435297982));
		label_20.Text = gclass57_0.method_3(Class439.smethod_0(-435297960));
		label_21.Text = gclass57_0.method_3(Class439.smethod_0(-435297962));
		label_19.Text = gclass57_0.method_3(Class439.smethod_0(-435298004));
		label_35.Text = gclass57_0.method_3(Class439.smethod_0(-435298034));
		label_34.Text = gclass57_0.method_3(Class439.smethod_0(-435298044));
		label_9.Text = gclass57_0.method_3(Class439.smethod_0(-435369217));
		label_8.Text = gclass57_0.method_3(Class439.smethod_0(-435369227));
		checkBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368552));
		label_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369277));
		radioButton_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368554));
		radioButton_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368596));
		label_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369255));
		label_31.Text = gclass57_0.method_3(Class439.smethod_0(-435315638));
		tabPage_3.Text = gclass57_0.method_3(Class439.smethod_0(-435368592));
		tabPage_4.Text = gclass57_0.method_3(Class439.smethod_0(-435368626));
		label_10.Text = gclass57_0.method_3(Class439.smethod_0(-435368636));
		groupBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435292681));
		radioButton_4.Text = gclass57_0.method_3(Class439.smethod_0(-435292723));
		radioButton_3.Text = gclass57_0.method_3(Class439.smethod_0(-435292709));
		radioButton_2.Text = gclass57_0.method_3(Class439.smethod_0(-435292719));
		toolStripMenuItem_4.Text = gclass57_0.method_3(Class439.smethod_0(-435368019));
		toolStripMenuItem_6.Text = gclass57_0.method_3(Class439.smethod_0(-435368005));
		toolStripMenuItem_5.Text = gclass57_0.method_3(Class439.smethod_0(-435368015));
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		if (triangularStrategy_0.status == StrategyStatus.Running)
		{
			triangularStrategy_0.stop();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
			button_1.Enabled = false;
			toolStripMenuItem_8.Enabled = false;
			toolStripMenuItem_12.Enabled = false;
			button_0.Enabled = true;
			tabPage_0.smethod_0(bool_0: true);
		}
		else if (triangularStrategy_0.status == StrategyStatus.Stopped && (!button_3.Enabled || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368374)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes))
		{
			triangularStrategy_0.start();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369043));
			button_0.Enabled = false;
			button_1.Enabled = true;
			toolStripMenuItem_8.Enabled = true;
			toolStripMenuItem_12.Enabled = true;
			tabPage_0.smethod_0(bool_0: false);
		}
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		if (comboBox_0.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368095), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (comboBox_0.smethod_10())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368065)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (!checkBox_2.Checked && comboBox_2.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368075), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (!checkBox_2.Checked && comboBox_2.smethod_10())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368065)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (!checkBox_2.Checked && comboBox_1.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435355463), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (!checkBox_2.Checked && comboBox_1.smethod_10())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368065)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (GClass30.smethod_1(textBox_0.Text))
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368103)), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		triangularStrategy_0.autorun = checkBox_1.Checked;
		triangularStrategy_0.singleSession = checkBox_2.Checked;
		triangularStrategy_0.label = textBox_0.Text;
		triangularStrategy_0.TimeToStartTrade = new TimeSpan(0, dateTimePicker_1.Value.Hour, dateTimePicker_1.Value.Minute, 0);
		triangularStrategy_0.TimeToStopTrade = new TimeSpan(0, dateTimePicker_0.Value.Hour, dateTimePicker_0.Value.Minute, 0);
		triangularStrategy_0.MinOrdLifetime = (int)numericUpDown_1.Value;
		triangularStrategy_0.MaxOrdLifetime = (int)numericUpDown_17.Value;
		triangularStrategy_0.TradePause = (int)numericUpDown_0.Value;
		triangularStrategy_0.TradeRealVolume = checkBox_3.Checked;
		triangularStrategy_0.EmulatorMode = checkBox_4.Checked;
		triangularStrategy_0.MaxErrors = (int)numericUpDown_14.Value;
		triangularStrategy_0.MaxDeals = (int)numericUpDown_15.Value;
		triangularStrategy_0.MaxDealsTotal = (int)numericUpDown_16.Value;
		triangularStrategy_0.AllowHedging = checkBox_12.Checked;
		triangularStrategy_0.UseNewsFilter = checkBox_0.Checked;
		triangularStrategy_0.NewsAction = (radioButton_0.Checked ? 1 : 0);
		if (radioButton_4.Checked)
		{
			triangularStrategy_0.closeOption = CloseOptions.Disabled;
		}
		if (radioButton_3.Checked)
		{
			triangularStrategy_0.closeOption = CloseOptions.EndOfDay;
		}
		if (radioButton_2.Checked)
		{
			triangularStrategy_0.closeOption = CloseOptions.Profitable;
		}
		if (!triangularStrategy_0.singleSession)
		{
			triangularStrategy_0.SlowSession1 = (FXSession)comboBox_0.SelectedItem;
			triangularStrategy_0.SlowSessionName1 = triangularStrategy_0.SlowSession1.SessionName;
			triangularStrategy_0.SlowSession2 = (FXSession)comboBox_2.SelectedItem;
			triangularStrategy_0.SlowSessionName2 = triangularStrategy_0.SlowSession2.SessionName;
			triangularStrategy_0.SlowSession3 = (FXSession)comboBox_1.SelectedItem;
			triangularStrategy_0.SlowSessionName3 = triangularStrategy_0.SlowSession3.SessionName;
			triangularStrategy_0.symbolFormat1 = comboBox_3.Text;
			triangularStrategy_0.symbolFormat2 = comboBox_5.Text;
			triangularStrategy_0.symbolFormat3 = comboBox_4.Text;
			triangularStrategy_0.Comment1 = textBox_6.Text;
			triangularStrategy_0.Comment2 = textBox_5.Text;
			triangularStrategy_0.Comment3 = textBox_4.Text;
			triangularStrategy_0.Mapping1 = richTextBox_2.Text;
			triangularStrategy_0.Mapping2 = richTextBox_1.Text;
			triangularStrategy_0.Mapping3 = richTextBox_0.Text;
			triangularStrategy_0.lotOptions1.minLot = (double)numericUpDown_13.Value;
			triangularStrategy_0.lotOptions1.maxLot = (double)numericUpDown_11.Value;
			triangularStrategy_0.lotOptions1.lotStep = (double)numericUpDown_12.Value;
			triangularStrategy_0.lotOptions1.lotMultiplier = (double)numericUpDown_10.Value;
			triangularStrategy_0.lotOptions2.minLot = (double)numericUpDown_9.Value;
			triangularStrategy_0.lotOptions2.maxLot = (double)numericUpDown_7.Value;
			triangularStrategy_0.lotOptions2.lotStep = (double)numericUpDown_8.Value;
			triangularStrategy_0.lotOptions2.lotMultiplier = (double)numericUpDown_6.Value;
			triangularStrategy_0.lotOptions3.minLot = (double)numericUpDown_5.Value;
			triangularStrategy_0.lotOptions3.maxLot = (double)numericUpDown_3.Value;
			triangularStrategy_0.lotOptions3.lotStep = (double)numericUpDown_4.Value;
			triangularStrategy_0.lotOptions3.lotMultiplier = (double)numericUpDown_2.Value;
		}
		else
		{
			triangularStrategy_0.SlowSession1 = (FXSession)comboBox_0.SelectedItem;
			triangularStrategy_0.SlowSessionName1 = triangularStrategy_0.SlowSession1.SessionName;
			triangularStrategy_0.SlowSession2 = (FXSession)comboBox_0.SelectedItem;
			triangularStrategy_0.SlowSessionName2 = triangularStrategy_0.SlowSession1.SessionName;
			triangularStrategy_0.SlowSession3 = (FXSession)comboBox_0.SelectedItem;
			triangularStrategy_0.SlowSessionName3 = triangularStrategy_0.SlowSession1.SessionName;
			triangularStrategy_0.symbolFormat1 = comboBox_3.Text;
			triangularStrategy_0.symbolFormat2 = comboBox_3.Text;
			triangularStrategy_0.symbolFormat3 = comboBox_3.Text;
			triangularStrategy_0.Mapping1 = richTextBox_2.Text;
			triangularStrategy_0.Mapping2 = richTextBox_2.Text;
			triangularStrategy_0.Mapping3 = richTextBox_2.Text;
			triangularStrategy_0.lotOptions1.minLot = (double)numericUpDown_13.Value;
			triangularStrategy_0.lotOptions1.maxLot = (double)numericUpDown_11.Value;
			triangularStrategy_0.lotOptions1.lotStep = (double)numericUpDown_12.Value;
			triangularStrategy_0.lotOptions1.lotMultiplier = (double)numericUpDown_10.Value;
			triangularStrategy_0.lotOptions2.minLot = (double)numericUpDown_13.Value;
			triangularStrategy_0.lotOptions2.maxLot = (double)numericUpDown_11.Value;
			triangularStrategy_0.lotOptions2.lotStep = (double)numericUpDown_12.Value;
			triangularStrategy_0.lotOptions2.lotMultiplier = (double)numericUpDown_10.Value;
			triangularStrategy_0.lotOptions3.minLot = (double)numericUpDown_13.Value;
			triangularStrategy_0.lotOptions3.maxLot = (double)numericUpDown_11.Value;
			triangularStrategy_0.lotOptions3.lotStep = (double)numericUpDown_12.Value;
			triangularStrategy_0.lotOptions3.lotMultiplier = (double)numericUpDown_10.Value;
		}
		triangularStrategy_0.UseTimeForClose = checkBox_11.Checked;
		triangularStrategy_0.CloseOnMonday = checkBox_10.Checked;
		triangularStrategy_0.CloseOnTuesday = checkBox_9.Checked;
		triangularStrategy_0.CloseOnWednesday = checkBox_8.Checked;
		triangularStrategy_0.CloseOnThursday = checkBox_7.Checked;
		triangularStrategy_0.CloseOnFriday = checkBox_6.Checked;
		triangularStrategy_0.CloseOnSaturday = checkBox_5.Checked;
		triangularStrategy_0.CloseTime = new TimeSpan(0, dateTimePicker_2.Value.Hour, dateTimePicker_2.Value.Minute, 0);
		triangularStrategy_0.CloseTimeS = new TimeSpan(0, dateTimePicker_4.Value.Hour, dateTimePicker_4.Value.Minute, 0);
		triangularStrategy_0.CloseTimeF = new TimeSpan(0, dateTimePicker_3.Value.Hour, dateTimePicker_3.Value.Minute, 0);
		GClass17.smethod_1(button_3);
		button_3.Enabled = false;
	}

	private void button_4_Click(object sender, EventArgs e)
	{
		triangularStrategy_0.findAvailableRings();
		dataGridView_0.Rows.Clear();
		for (int i = 0; i < triangularStrategy_0.rings.Count; i++)
		{
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			object[] values = triangularStrategy_0.rings[i].toGridRow();
			rows.Add(values);
		}
	}

	private void numericUpDown_17_ValueChanged(object sender, EventArgs e)
	{
		button_3.Enabled = true;
		GClass17.smethod_0(button_3);
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		GClass30.smethod_11(listBox_0, triangularStrategy_0.ActivityLog);
		if (triangularStrategy_0.status == StrategyStatus.Running && textBox_0.Enabled)
		{
			tabPage_0.smethod_0(bool_0: false);
		}
		if (triangularStrategy_0.status == StrategyStatus.Stopped && !textBox_0.Enabled)
		{
			tabPage_0.smethod_0(bool_0: true);
		}
		string text = ((triangularStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
		if (button_2.Text != text)
		{
			button_2.Text = text;
		}
		if (triangularStrategy_0 != null)
		{
			for (int i = 0; i < triangularStrategy_0.rings.Count; i++)
			{
				try
				{
					Class106 @class = new Class106();
					if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_41.DisplayIndex].Value.ToString() != triangularStrategy_0.rings[i].currSpread1.ToString())
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_41.DisplayIndex].Value = triangularStrategy_0.rings[i].currSpread1.ToString();
					}
					if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_42.DisplayIndex].Value.ToString() != triangularStrategy_0.rings[i].currSpread2.ToString())
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_42.DisplayIndex].Value = triangularStrategy_0.rings[i].currSpread2.ToString();
					}
					if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_43.DisplayIndex].Value.ToString() != triangularStrategy_0.rings[i].currSpread3.ToString())
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_43.DisplayIndex].Value = triangularStrategy_0.rings[i].currSpread3.ToString();
					}
					if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_44.DisplayIndex].Value == null || dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_44.DisplayIndex].Value.ToString() != triangularStrategy_0.rings[i].maxBuy.ToString(Class439.smethod_0(-435391441)))
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_44.DisplayIndex].Value = triangularStrategy_0.rings[i].maxBuy.ToString(Class439.smethod_0(-435401266));
					}
					if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_45.DisplayIndex].Value == null || dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_45.DisplayIndex].Value.ToString() != triangularStrategy_0.rings[i].maxSell.ToString(Class439.smethod_0(-435391441)))
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_45.DisplayIndex].Value = triangularStrategy_0.rings[i].maxSell.ToString(Class439.smethod_0(-435401266));
					}
					@class.string_0 = GClass49.smethod_2(triangularStrategy_0.rings[i].Symbol1, triangularStrategy_0.symbolFormat1, triangularStrategy_0.Mapping1);
					GClass47 gClass = (triangularStrategy_0.SlowSession1.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_0);
					if (gClass == null && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_30.DisplayIndex].Style.BackColor != Color.Yellow)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_30.DisplayIndex].Style.BackColor = Color.Yellow;
					}
					if (gClass != null && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_30.DisplayIndex].Style.BackColor != Color.White)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_30.DisplayIndex].Style.BackColor = Color.White;
					}
					@class.string_1 = GClass49.smethod_2(triangularStrategy_0.rings[i].Symbol2, triangularStrategy_0.symbolFormat2, triangularStrategy_0.Mapping2);
					GClass47 gClass2 = (triangularStrategy_0.SlowSession2.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_1);
					if (gClass2 == null && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_31.DisplayIndex].Style.BackColor != Color.Yellow)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_31.DisplayIndex].Style.BackColor = Color.Yellow;
					}
					if (gClass2 != null && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_31.DisplayIndex].Style.BackColor != Color.White)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_31.DisplayIndex].Style.BackColor = Color.White;
					}
					@class.string_2 = GClass49.smethod_2(triangularStrategy_0.rings[i].Symbol3, triangularStrategy_0.symbolFormat3, triangularStrategy_0.Mapping3);
					GClass47 gClass3 = (triangularStrategy_0.SlowSession3.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_2);
					if (gClass3 == null && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_32.DisplayIndex].Style.BackColor != Color.Yellow)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_32.DisplayIndex].Style.BackColor = Color.Yellow;
					}
					if (gClass3 != null && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_32.DisplayIndex].Style.BackColor != Color.White)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_32.DisplayIndex].Style.BackColor = Color.White;
					}
					if (gClass != null)
					{
						double num = (int)((gClass.double_5 - gClass.double_4) / gClass.double_1);
						if (num > (double)triangularStrategy_0.rings[i].maxSpread1 && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_34.DisplayIndex].Style.BackColor != Color.Red)
						{
							dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_34.DisplayIndex].Style.BackColor = Color.Red;
						}
						if (num <= (double)triangularStrategy_0.rings[i].maxSpread1 && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_34.DisplayIndex].Style.BackColor != Color.White)
						{
							dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_34.DisplayIndex].Style.BackColor = Color.White;
						}
					}
					if (gClass2 != null)
					{
						double num2 = (int)((gClass2.double_5 - gClass2.double_4) / gClass2.double_1);
						if (num2 > (double)triangularStrategy_0.rings[i].maxSpread2 && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_35.DisplayIndex].Style.BackColor != Color.Red)
						{
							dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_35.DisplayIndex].Style.BackColor = Color.Red;
						}
						if (num2 <= (double)triangularStrategy_0.rings[i].maxSpread2 && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_35.DisplayIndex].Style.BackColor != Color.White)
						{
							dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_35.DisplayIndex].Style.BackColor = Color.White;
						}
					}
					if (gClass3 != null)
					{
						double num3 = (int)((gClass3.double_5 - gClass3.double_4) / gClass3.double_1);
						if (num3 > (double)triangularStrategy_0.rings[i].maxSpread3 && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_36.DisplayIndex].Style.BackColor != Color.Red)
						{
							dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_36.DisplayIndex].Style.BackColor = Color.Red;
						}
						if (num3 <= (double)triangularStrategy_0.rings[i].maxSpread3 && dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_36.DisplayIndex].Style.BackColor != Color.White)
						{
							dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_36.DisplayIndex].Style.BackColor = Color.White;
						}
					}
					if (triangularStrategy_0.rings[i].blocked && dataGridView_0.Rows[i].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Style.BackColor != Color.Red)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Style.BackColor = Color.Red;
					}
					if (!triangularStrategy_0.rings[i].blocked && dataGridView_0.Rows[i].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Style.BackColor != Color.White)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Style.BackColor = Color.White;
					}
				}
				catch (Exception)
				{
				}
			}
		}
		try
		{
			if (int_0 != triangularStrategy_0.OpenedDeals.Count || int_1 != triangularStrategy_0.ClosedDeals.Count || int_2 != triangularStrategy_0.PendingDeals.Count || int_3 != triangularStrategy_0.RejectedDeals.Count)
			{
				int_0 = triangularStrategy_0.OpenedDeals.Count;
				int_1 = triangularStrategy_0.ClosedDeals.Count;
				int_2 = triangularStrategy_0.PendingDeals.Count;
				int_3 = triangularStrategy_0.RejectedDeals.Count;
				dataGridView_1.RowCount = 0;
				try
				{
					for (int j = 0; j < triangularStrategy_0.OpenedDeals.Count; j++)
					{
						DataGridViewRowCollection rows = dataGridView_1.Rows;
						object[] values = triangularStrategy_0.OpenedDeals[j].method_1();
						rows.Add(values);
					}
				}
				catch (Exception)
				{
				}
				if (dataGridView_2.RowCount != triangularStrategy_0.ClosedDeals.Count)
				{
					dataGridView_2.RowCount = 0;
					try
					{
						for (int k = 0; k < triangularStrategy_0.ClosedDeals.Count; k++)
						{
							DataGridViewRowCollection rows2 = dataGridView_2.Rows;
							object[] values = triangularStrategy_0.ClosedDeals[k].method_2();
							rows2.Insert(0, values);
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			for (int l = 0; l < triangularStrategy_0.OpenedDeals.Count; l++)
			{
				dataGridView_1.Rows[l].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Style.SelectionForeColor = Color.Black;
				dataGridView_1.Rows[l].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Value = triangularStrategy_0.OpenedDeals[l].string_16;
				if (triangularStrategy_0.OpenedDeals[l].double_23 > 0.0 && dataGridView_1.Rows[l].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Style.BackColor != Color.LightGreen)
				{
					dataGridView_1.Rows[l].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Style.BackColor = Color.LightGreen;
					dataGridView_1.Rows[l].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Style.SelectionBackColor = Color.LightGreen;
				}
				if (triangularStrategy_0.OpenedDeals[l].double_23 < 0.0 && dataGridView_1.Rows[l].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Style.BackColor != Color.IndianRed)
				{
					dataGridView_1.Rows[l].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Style.BackColor = Color.IndianRed;
					dataGridView_1.Rows[l].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Style.SelectionBackColor = Color.IndianRed;
				}
			}
		}
		catch
		{
		}
		if (triangularStrategy_0.ActivityLog.Count > 1000)
		{
			Task.Factory.StartNew(method_5);
		}
	}

	private void comboBox_0_SelectedValueChanged(object sender, EventArgs e)
	{
		FXSession fXSession = (FXSession)comboBox_0.SelectedItem;
		if (fXSession != null)
		{
			if (fXSession.quoteConnectionType == SessionType.FIX)
			{
				comboBox_3.Text = Class439.smethod_0(-435311340);
			}
			if (fXSession.quoteConnectionType == SessionType.MT4 || fXSession.quoteConnectionType == SessionType.MT5 || fXSession.quoteConnectionType == SessionType.TRADELOCKER || fXSession.quoteConnectionType == SessionType.DXTRADE || fXSession.quoteConnectionType == SessionType.PEPPERSTONE)
			{
				comboBox_3.Text = Class439.smethod_0(-435311329);
			}
			if (fXSession.quoteConnectionType == SessionType.CRYPTO_WS)
			{
				comboBox_3.Text = GClass49.smethod_8((fXSession.QuotesSession as Class363).method_8());
			}
		}
	}

	private void comboBox_2_SelectedValueChanged(object sender, EventArgs e)
	{
		FXSession fXSession = (FXSession)comboBox_2.SelectedItem;
		if (fXSession != null)
		{
			if (fXSession.quoteConnectionType == SessionType.FIX)
			{
				comboBox_5.Text = Class439.smethod_0(-435311340);
			}
			if (fXSession.quoteConnectionType == SessionType.MT4 || fXSession.quoteConnectionType == SessionType.MT5 || fXSession.quoteConnectionType == SessionType.TRADELOCKER || fXSession.quoteConnectionType == SessionType.DXTRADE || fXSession.quoteConnectionType == SessionType.PEPPERSTONE)
			{
				comboBox_5.Text = Class439.smethod_0(-435311329);
			}
			if (fXSession.quoteConnectionType == SessionType.CRYPTO_WS)
			{
				comboBox_5.Text = GClass49.smethod_8((fXSession.QuotesSession as Class363).method_8());
			}
		}
	}

	private void comboBox_1_SelectedValueChanged(object sender, EventArgs e)
	{
		FXSession fXSession = (FXSession)comboBox_1.SelectedItem;
		if (fXSession != null)
		{
			if (fXSession.quoteConnectionType == SessionType.FIX)
			{
				comboBox_4.Text = Class439.smethod_0(-435311340);
			}
			if (fXSession.quoteConnectionType == SessionType.MT4 || fXSession.quoteConnectionType == SessionType.MT5 || fXSession.quoteConnectionType == SessionType.TRADELOCKER || fXSession.quoteConnectionType == SessionType.DXTRADE || fXSession.quoteConnectionType == SessionType.PEPPERSTONE)
			{
				comboBox_4.Text = Class439.smethod_0(-435311329);
			}
			if (fXSession.quoteConnectionType == SessionType.CRYPTO_WS)
			{
				comboBox_4.Text = GClass49.smethod_8((fXSession.QuotesSession as Class363).method_8());
			}
		}
	}

	private void dataGridView_0_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		_ = e.ColumnIndex;
		int num = rowIndex;
		if (num < triangularStrategy_0.rings.Count && num >= 0 && e.ColumnIndex == dataGridViewCheckBoxColumn_0.DisplayIndex)
		{
			triangularStrategy_0.rings[num].enabled = Convert.ToBoolean(dataGridView_0.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].EditedFormattedValue);
		}
	}

	private void dataGridView_0_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= triangularStrategy_0.rings.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewTextBoxColumn_29.DisplayIndex)
			{
				if (!dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString().smethod_7())
				{
					triangularStrategy_0.rings[num].label = dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString();
				}
				else
				{
					MessageBox.Show(Class439.smethod_0(-435329362));
					dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value = triangularStrategy_0.rings[num].label;
				}
			}
			if (columnIndex == dataGridViewTextBoxColumn_30.DisplayIndex)
			{
				triangularStrategy_0.rings[num].Symbol1 = dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_31.DisplayIndex)
			{
				triangularStrategy_0.rings[num].Symbol2 = dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_32.DisplayIndex)
			{
				triangularStrategy_0.rings[num].Symbol3 = dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_33.DisplayIndex)
			{
				triangularStrategy_0.rings[num].baseLot = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_34.DisplayIndex)
			{
				triangularStrategy_0.rings[num].maxSpread1 = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_35.DisplayIndex)
			{
				triangularStrategy_0.rings[num].maxSpread2 = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_36.DisplayIndex)
			{
				triangularStrategy_0.rings[num].maxSpread3 = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_37.DisplayIndex)
			{
				triangularStrategy_0.rings[num].minProfit = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_38.DisplayIndex)
			{
				triangularStrategy_0.rings[num].maxProfit = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_39.DisplayIndex)
			{
				triangularStrategy_0.rings[num].deviationOpen = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_40.DisplayIndex)
			{
				triangularStrategy_0.rings[num].deviationClose = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(Class439.smethod_0(-435331645) + ex.Message, Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void checkBox_2_CheckedChanged(object sender, EventArgs e)
	{
		method_1();
		numericUpDown_17_ValueChanged(sender, e);
	}

	private void method_1()
	{
		label_1.Visible = !checkBox_2.Checked;
		comboBox_2.Visible = !checkBox_2.Checked;
		label_0.Visible = !checkBox_2.Checked;
		comboBox_1.Visible = !checkBox_2.Checked;
		label_15.Visible = !checkBox_2.Checked;
		comboBox_5.Visible = !checkBox_2.Checked;
		label_14.Visible = !checkBox_2.Checked;
		comboBox_4.Visible = !checkBox_2.Checked;
		label_17.Visible = !checkBox_2.Checked;
		richTextBox_1.Visible = !checkBox_2.Checked;
		label_16.Visible = !checkBox_2.Checked;
		richTextBox_0.Visible = !checkBox_2.Checked;
		groupBox_5.Visible = !checkBox_2.Checked;
		groupBox_4.Visible = !checkBox_2.Checked;
	}

	private void toolStripMenuItem_3_Click(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedRows.Count == 0)
		{
			return;
		}
		int num = dataGridView_0.SelectedRows[0].Index;
		if (MessageBox.Show(Class439.smethod_0(-435298030), Class439.smethod_0(-435332450), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		dataGridView_0.Rows.RemoveAt(num);
		triangularStrategy_0.rings.RemoveAt(num);
		if (triangularStrategy_0.rings.Count > 0)
		{
			if (num > triangularStrategy_0.rings.Count - 1)
			{
				num = triangularStrategy_0.rings.Count - 1;
			}
			dataGridView_0.CurrentCell = dataGridView_0.Rows[num].Cells[0];
			dataGridView_0.Rows[num].Selected = true;
		}
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		GForm12 gForm = new GForm12(textBox_2.Text);
		if (gForm.ShowDialog() == DialogResult.OK)
		{
			Ring ring = new Ring(gForm.textBox_0.Text, gForm.comboBox_0.Text, gForm.comboBox_1.Text, gForm.comboBox_2.Text);
			triangularStrategy_0.rings.Insert(0, ring);
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			object[] values = ring.toGridRow();
			rows.Insert(0, values);
		}
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedRows.Count != 0)
		{
			int index = dataGridView_0.SelectedRows[0].Index;
			triangularStrategy_0.rings[index].maxBuy = -100.0;
			triangularStrategy_0.rings[index].maxSell = -100.0;
		}
	}

	private void toolStripMenuItem_12_Click(object sender, EventArgs e)
	{
		int index = dataGridView_1.SelectedRows[0].Index;
		if (index < 0)
		{
			return;
		}
		if (!triangularStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435372102)));
			return;
		}
		triangularStrategy_0.WriteLog(Class439.smethod_0(-435331682) + triangularStrategy_0.OpenedDeals[index].string_17);
		GClass64 gClass = triangularStrategy_0.OpenedDeals[index];
		if (triangularStrategy_0.EmulatorMode)
		{
			triangularStrategy_0.WriteLog(Class439.smethod_0(-435330609) + gClass.string_17 + Class439.smethod_0(-435326131));
			gClass.method_10(triangularStrategy_0, bool_2: false);
			triangularStrategy_0.OpenedDeals.Remove(gClass);
			triangularStrategy_0.ClosedDeals.Add(gClass);
			return;
		}
		gClass.bool_0 = true;
		string string_ = string.Empty;
		if (!gClass.method_11(triangularStrategy_0, out string_))
		{
			MessageBox.Show(Class439.smethod_0(-435298105) + string_);
		}
	}

	private void toolStripMenuItem_11_Click(object sender, EventArgs e)
	{
		int num = dataGridView_1.SelectedRows[0].Index;
		if (num < 0 || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435331712)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		triangularStrategy_0.OpenedDeals.RemoveAt(num);
		if (triangularStrategy_0.OpenedDeals.Count > 0)
		{
			if (num > triangularStrategy_0.OpenedDeals.Count - 1)
			{
				num = triangularStrategy_0.OpenedDeals.Count - 1;
			}
			dataGridView_1.CurrentCell = dataGridView_1.Rows[num].Cells[0];
			dataGridView_1.Rows[num].Selected = true;
		}
		int_0 = -1;
	}

	private void toolStripMenuItem_13_Click(object sender, EventArgs e)
	{
		int index = dataGridView_1.SelectedRows[0].Index;
		if (index >= 0 && MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435298119)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			GClass64 gClass = triangularStrategy_0.OpenedDeals[index];
			gClass.dateTime_3 = DateTime.Now;
			gClass.dateTime_4 = DateTime.Now;
			triangularStrategy_0.OpenedDeals.Remove(gClass);
			triangularStrategy_0.ClosedDeals.Add(gClass);
			int_0 = -1;
		}
	}

	private void toolStripMenuItem_7_Click(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedRows.Count != 0)
		{
			int index = dataGridView_0.SelectedRows[0].Index;
			Ring ring = triangularStrategy_0.rings[index];
			triangularStrategy_0.OpenNewDeal(ring, 0.0, ordSide.BUY, ordSide.SELL, ordSide.SELL, checkDelay: false);
		}
	}

	private void toolStripMenuItem_8_Click(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedRows.Count == 0)
		{
			return;
		}
		int index = dataGridView_0.SelectedRows[0].Index;
		Ring ring = triangularStrategy_0.rings[index];
		for (int i = 0; i < triangularStrategy_0.OpenedDeals.Count; i++)
		{
			GClass64 gClass = triangularStrategy_0.OpenedDeals[i];
			if (gClass.string_0 != ring.label)
			{
				continue;
			}
			if (triangularStrategy_0.EmulatorMode)
			{
				triangularStrategy_0.WriteLog(Class439.smethod_0(-435330609) + gClass.string_17 + Class439.smethod_0(-435326131));
				gClass.method_10(triangularStrategy_0, bool_2: false);
				triangularStrategy_0.OpenedDeals.Remove(gClass);
				triangularStrategy_0.ClosedDeals.Add(gClass);
				continue;
			}
			gClass.bool_0 = true;
			string string_ = string.Empty;
			if (!gClass.method_11(triangularStrategy_0, out string_))
			{
				MessageBox.Show(Class439.smethod_0(-435298105) + string_);
			}
		}
	}

	private void toolStripMenuItem_14_Click(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedRows.Count != 0)
		{
			int index = dataGridView_0.SelectedRows[0].Index;
			Ring ring = triangularStrategy_0.rings[index];
			ring.blocked = false;
			ring.errorCounter = 0;
		}
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (triangularStrategy_0.OpenedDeals.Count != 0 && MessageBox.Show(Class439.smethod_0(-435298121), Class439.smethod_0(-435331803), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			triangularStrategy_0.OpenedDeals.Clear();
		}
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368436)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			if (triangularStrategy_0.status != 0)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				Task.Run((Action)method_6);
			}
		}
	}

	private void method_2(object sender, EventArgs e)
	{
	}

	private void method_3(object sender, EventArgs e)
	{
	}

	private void toolStripMenuItem_10_Click(object sender, EventArgs e)
	{
		bool flag = sender != toolStripMenuItem_9;
		for (int i = 0; i < dataGridView_0.RowCount; i++)
		{
			dataGridView_0.Rows[i].Cells[0].Value = flag;
			triangularStrategy_0.rings[i].enabled = flag;
		}
	}

	private void toolStripMenuItem_15_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < dataGridView_0.RowCount - 1; i++)
		{
			triangularStrategy_0.rings[i].enabled = string_1.Contains(dataGridView_0.Rows[i].Cells[2].Value.ToString().Replace(Class439.smethod_0(-435412735), string.Empty).ToUpper()
				.Substring(0, 6)) || string_1.Contains(dataGridView_0.Rows[i].Cells[3].Value.ToString().Replace(Class439.smethod_0(-435412735), string.Empty).ToUpper()
				.Substring(0, 6)) || string_1.Contains(dataGridView_0.Rows[i].Cells[4].Value.ToString().Replace(Class439.smethod_0(-435412735), string.Empty).ToUpper()
				.Substring(0, 6));
			dataGridView_0.Rows[i].Cells[0].Value = triangularStrategy_0.rings[i].enabled;
		}
	}

	private void toolStripMenuItem_16_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Class439.smethod_0(-435298191), Class439.smethod_0(-435332450), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			if (triangularStrategy_0.OpenedDeals.Count > 0)
			{
				MessageBox.Show(Class439.smethod_0(-435298266));
				return;
			}
			triangularStrategy_0.rings.Clear();
			dataGridView_0.Rows.Clear();
		}
	}

	private void dataGridView_0_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (dataGridView_0.SelectedRows.Count == 0)
		{
			return;
		}
		int index = dataGridView_0.SelectedRows[0].Index;
		if (index < 0 || (e.ColumnIndex != dataGridViewTextBoxColumn_33.DisplayIndex && e.ColumnIndex != dataGridViewTextBoxColumn_39.DisplayIndex && e.ColumnIndex != dataGridViewTextBoxColumn_40.DisplayIndex && e.ColumnIndex != dataGridViewTextBoxColumn_37.DisplayIndex && e.ColumnIndex != dataGridViewTextBoxColumn_38.DisplayIndex && e.ColumnIndex != dataGridViewTextBoxColumn_34.DisplayIndex && e.ColumnIndex != dataGridViewTextBoxColumn_35.DisplayIndex && e.ColumnIndex != dataGridViewTextBoxColumn_36.DisplayIndex) || dataGridView_0.Rows[index].Cells[e.ColumnIndex].Value == null)
		{
			return;
		}
		string text = dataGridView_0.Rows[index].Cells[e.ColumnIndex].Value.ToString();
		if (MessageBox.Show(Class439.smethod_0(-435298278) + text + Class439.smethod_0(-435297289) + dataGridView_0.Columns[e.ColumnIndex].HeaderText + Class439.smethod_0(-435297316), Class439.smethod_0(-435332450), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			for (int i = 0; i < dataGridView_0.Rows.Count; i++)
			{
				dataGridView_0.Rows[i].Cells[e.ColumnIndex].Value = text;
			}
		}
	}

	private void dataGridView_0_CellContextMenuStripChanged(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void toolStripMenuItem_4_Click(object sender, EventArgs e)
	{
		string text = string.Empty;
		foreach (object selectedItem in listBox_0.SelectedItems)
		{
			text = text + selectedItem.ToString() + Class439.smethod_0(-435393553);
		}
		try
		{
			Clipboard.SetText(text);
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435342862)) + Class439.smethod_0(-435342904) + ex.Message);
		}
	}

	private void toolStripMenuItem_5_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < listBox_0.Items.Count; i++)
		{
			listBox_0.SetSelected(i, value: true);
		}
	}

	private void toolStripMenuItem_6_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435342881)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			Task.Factory.StartNew(method_7);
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

	private void method_4()
	{
		icontainer_0 = new Container();
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle22 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle23 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle24 = new DataGridViewCellStyle();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm0));
		comboBox_0 = new ComboBox();
		textBox_0 = new TextBox();
		tabPage_0 = new TabPage();
		groupBox_8 = new GroupBox();
		textBox_4 = new TextBox();
		label_37 = new Label();
		textBox_5 = new TextBox();
		label_38 = new Label();
		textBox_6 = new TextBox();
		label_39 = new Label();
		groupBox_7 = new GroupBox();
		dateTimePicker_2 = new DateTimePicker();
		label_33 = new Label();
		checkBox_5 = new CheckBox();
		checkBox_6 = new CheckBox();
		checkBox_7 = new CheckBox();
		checkBox_8 = new CheckBox();
		checkBox_9 = new CheckBox();
		checkBox_10 = new CheckBox();
		webBrowser_0 = new WebBrowser();
		groupBox_6 = new GroupBox();
		label_34 = new Label();
		label_35 = new Label();
		dateTimePicker_3 = new DateTimePicker();
		dateTimePicker_4 = new DateTimePicker();
		radioButton_2 = new RadioButton();
		radioButton_3 = new RadioButton();
		radioButton_4 = new RadioButton();
		groupBox_4 = new GroupBox();
		numericUpDown_2 = new NumericUpDown();
		label_19 = new Label();
		numericUpDown_3 = new NumericUpDown();
		label_20 = new Label();
		numericUpDown_4 = new NumericUpDown();
		label_21 = new Label();
		numericUpDown_5 = new NumericUpDown();
		label_22 = new Label();
		groupBox_5 = new GroupBox();
		numericUpDown_6 = new NumericUpDown();
		label_23 = new Label();
		numericUpDown_7 = new NumericUpDown();
		label_24 = new Label();
		numericUpDown_8 = new NumericUpDown();
		label_25 = new Label();
		numericUpDown_9 = new NumericUpDown();
		label_26 = new Label();
		groupBox_3 = new GroupBox();
		numericUpDown_10 = new NumericUpDown();
		label_27 = new Label();
		numericUpDown_11 = new NumericUpDown();
		label_28 = new Label();
		numericUpDown_12 = new NumericUpDown();
		label_29 = new Label();
		numericUpDown_13 = new NumericUpDown();
		label_30 = new Label();
		groupBox_2 = new GroupBox();
		label_16 = new Label();
		richTextBox_0 = new RichTextBox();
		label_17 = new Label();
		richTextBox_1 = new RichTextBox();
		label_18 = new Label();
		richTextBox_2 = new RichTextBox();
		groupBox_1 = new GroupBox();
		comboBox_4 = new ComboBox();
		label_14 = new Label();
		comboBox_5 = new ComboBox();
		label_15 = new Label();
		comboBox_3 = new ComboBox();
		label_13 = new Label();
		textBox_2 = new TextBox();
		label_11 = new Label();
		textBox_3 = new TextBox();
		label_12 = new Label();
		checkBox_2 = new CheckBox();
		comboBox_1 = new ComboBox();
		label_0 = new Label();
		comboBox_2 = new ComboBox();
		label_1 = new Label();
		label_2 = new Label();
		label_3 = new Label();
		groupBox_0 = new GroupBox();
		checkBox_12 = new CheckBox();
		numericUpDown_16 = new NumericUpDown();
		label_36 = new Label();
		checkBox_11 = new CheckBox();
		numericUpDown_15 = new NumericUpDown();
		label_32 = new Label();
		numericUpDown_14 = new NumericUpDown();
		label_31 = new Label();
		checkBox_4 = new CheckBox();
		checkBox_3 = new CheckBox();
		radioButton_0 = new RadioButton();
		radioButton_1 = new RadioButton();
		checkBox_0 = new CheckBox();
		label_4 = new Label();
		numericUpDown_0 = new NumericUpDown();
		label_5 = new Label();
		label_6 = new Label();
		numericUpDown_1 = new NumericUpDown();
		label_7 = new Label();
		dateTimePicker_0 = new DateTimePicker();
		dateTimePicker_1 = new DateTimePicker();
		label_8 = new Label();
		label_9 = new Label();
		tabControl_0 = new TabControl();
		tabPage_1 = new TabPage();
		panel_2 = new Panel();
		panel_4 = new Panel();
		tabControl_1 = new TabControl();
		tabPage_3 = new TabPage();
		panel_5 = new Panel();
		dataGridView_1 = new DataGridView();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_3 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_4 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_5 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_6 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_7 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_8 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_9 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_10 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_11 = new DataGridViewTextBoxColumn();
		contextMenuStrip_3 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_11 = new ToolStripMenuItem();
		toolStripMenuItem_12 = new ToolStripMenuItem();
		toolStripMenuItem_13 = new ToolStripMenuItem();
		tabPage_4 = new TabPage();
		dataGridView_2 = new DataGridView();
		dataGridViewTextBoxColumn_12 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_13 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_14 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_15 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_16 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_17 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_18 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_19 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_20 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_21 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_22 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_23 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_24 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_25 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_26 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_27 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_28 = new DataGridViewTextBoxColumn();
		splitter_3 = new Splitter();
		dataGridView_0 = new DataGridView();
		dataGridViewCheckBoxColumn_0 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_29 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_30 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_31 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_32 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_33 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_34 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_35 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_36 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_37 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_38 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_39 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_40 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_41 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_42 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_43 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_44 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_45 = new DataGridViewTextBoxColumn();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		toolStripMenuItem_2 = new ToolStripMenuItem();
		toolStripMenuItem_7 = new ToolStripMenuItem();
		toolStripMenuItem_8 = new ToolStripMenuItem();
		toolStripMenuItem_9 = new ToolStripMenuItem();
		toolStripMenuItem_10 = new ToolStripMenuItem();
		toolStripMenuItem_15 = new ToolStripMenuItem();
		toolStripMenuItem_3 = new ToolStripMenuItem();
		toolStripMenuItem_16 = new ToolStripMenuItem();
		toolStripMenuItem_14 = new ToolStripMenuItem();
		panel_3 = new Panel();
		button_4 = new Button();
		splitter_1 = new Splitter();
		splitter_2 = new Splitter();
		tabPage_2 = new TabPage();
		listBox_0 = new ListBox();
		contextMenuStrip_2 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_4 = new ToolStripMenuItem();
		toolStripMenuItem_5 = new ToolStripMenuItem();
		toolStripMenuItem_6 = new ToolStripMenuItem();
		splitter_0 = new Splitter();
		panel_0 = new Panel();
		textBox_1 = new TextBox();
		label_10 = new Label();
		timer_0 = new Timer(icontainer_0);
		panel_1 = new Panel();
		checkBox_1 = new CheckBox();
		button_0 = new Button();
		button_1 = new Button();
		button_2 = new Button();
		button_3 = new Button();
		contextMenuStrip_1 = new ContextMenuStrip(icontainer_0);
		numericUpDown_17 = new NumericUpDown();
		label_41 = new Label();
		label_40 = new Label();
		tabPage_0.SuspendLayout();
		groupBox_8.SuspendLayout();
		groupBox_7.SuspendLayout();
		groupBox_6.SuspendLayout();
		groupBox_4.SuspendLayout();
		((ISupportInitialize)numericUpDown_2).BeginInit();
		((ISupportInitialize)numericUpDown_3).BeginInit();
		((ISupportInitialize)numericUpDown_4).BeginInit();
		((ISupportInitialize)numericUpDown_5).BeginInit();
		groupBox_5.SuspendLayout();
		((ISupportInitialize)numericUpDown_6).BeginInit();
		((ISupportInitialize)numericUpDown_7).BeginInit();
		((ISupportInitialize)numericUpDown_8).BeginInit();
		((ISupportInitialize)numericUpDown_9).BeginInit();
		groupBox_3.SuspendLayout();
		((ISupportInitialize)numericUpDown_10).BeginInit();
		((ISupportInitialize)numericUpDown_11).BeginInit();
		((ISupportInitialize)numericUpDown_12).BeginInit();
		((ISupportInitialize)numericUpDown_13).BeginInit();
		groupBox_2.SuspendLayout();
		groupBox_1.SuspendLayout();
		groupBox_0.SuspendLayout();
		((ISupportInitialize)numericUpDown_16).BeginInit();
		((ISupportInitialize)numericUpDown_15).BeginInit();
		((ISupportInitialize)numericUpDown_14).BeginInit();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		tabControl_0.SuspendLayout();
		tabPage_1.SuspendLayout();
		panel_2.SuspendLayout();
		panel_4.SuspendLayout();
		tabControl_1.SuspendLayout();
		tabPage_3.SuspendLayout();
		panel_5.SuspendLayout();
		((ISupportInitialize)dataGridView_1).BeginInit();
		contextMenuStrip_3.SuspendLayout();
		tabPage_4.SuspendLayout();
		((ISupportInitialize)dataGridView_2).BeginInit();
		((ISupportInitialize)dataGridView_0).BeginInit();
		contextMenuStrip_0.SuspendLayout();
		panel_3.SuspendLayout();
		tabPage_2.SuspendLayout();
		contextMenuStrip_2.SuspendLayout();
		panel_0.SuspendLayout();
		panel_1.SuspendLayout();
		((ISupportInitialize)numericUpDown_17).BeginInit();
		SuspendLayout();
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Location = new Point(132, 32);
		comboBox_0.Name = Class439.smethod_0(-435345232);
		comboBox_0.Size = new Size(402, 21);
		comboBox_0.TabIndex = 78;
		comboBox_0.SelectedIndexChanged += numericUpDown_17_ValueChanged;
		comboBox_0.SelectedValueChanged += comboBox_0_SelectedValueChanged;
		textBox_0.Location = new Point(132, 6);
		textBox_0.Name = Class439.smethod_0(-435351256);
		textBox_0.Size = new Size(402, 20);
		textBox_0.TabIndex = 83;
		textBox_0.TextChanged += numericUpDown_17_ValueChanged;
		tabPage_0.Controls.Add(groupBox_8);
		tabPage_0.Controls.Add(groupBox_7);
		tabPage_0.Controls.Add(webBrowser_0);
		tabPage_0.Controls.Add(groupBox_6);
		tabPage_0.Controls.Add(groupBox_4);
		tabPage_0.Controls.Add(groupBox_5);
		tabPage_0.Controls.Add(groupBox_3);
		tabPage_0.Controls.Add(groupBox_2);
		tabPage_0.Controls.Add(groupBox_1);
		tabPage_0.Controls.Add(textBox_2);
		tabPage_0.Controls.Add(label_11);
		tabPage_0.Controls.Add(textBox_3);
		tabPage_0.Controls.Add(label_12);
		tabPage_0.Controls.Add(checkBox_2);
		tabPage_0.Controls.Add(comboBox_1);
		tabPage_0.Controls.Add(label_0);
		tabPage_0.Controls.Add(comboBox_2);
		tabPage_0.Controls.Add(label_1);
		tabPage_0.Controls.Add(textBox_0);
		tabPage_0.Controls.Add(label_2);
		tabPage_0.Controls.Add(comboBox_0);
		tabPage_0.Controls.Add(label_3);
		tabPage_0.Controls.Add(groupBox_0);
		tabPage_0.Location = new Point(4, 22);
		tabPage_0.Name = Class439.smethod_0(-435346634);
		tabPage_0.Padding = new Padding(3);
		tabPage_0.Size = new Size(1118, 679);
		tabPage_0.TabIndex = 0;
		tabPage_0.Text = Class439.smethod_0(-435363742);
		tabPage_0.UseVisualStyleBackColor = true;
		groupBox_8.Controls.Add(textBox_4);
		groupBox_8.Controls.Add(label_37);
		groupBox_8.Controls.Add(textBox_5);
		groupBox_8.Controls.Add(label_38);
		groupBox_8.Controls.Add(textBox_6);
		groupBox_8.Controls.Add(label_39);
		groupBox_8.Location = new Point(8, 337);
		groupBox_8.Name = Class439.smethod_0(-435297323);
		groupBox_8.Size = new Size(528, 33);
		groupBox_8.TabIndex = 166;
		groupBox_8.TabStop = false;
		groupBox_8.Text = Class439.smethod_0(-435297350);
		textBox_4.Location = new Point(422, 9);
		textBox_4.Name = Class439.smethod_0(-435297355);
		textBox_4.Size = new Size(100, 20);
		textBox_4.TabIndex = 5;
		textBox_4.TextChanged += numericUpDown_17_ValueChanged;
		label_37.AutoSize = true;
		label_37.Location = new Point(361, 12);
		label_37.Name = Class439.smethod_0(-435297403);
		label_37.Size = new Size(60, 13);
		label_37.TabIndex = 4;
		label_37.Text = Class439.smethod_0(-435297429);
		textBox_5.Location = new Point(250, 9);
		textBox_5.Name = Class439.smethod_0(-435297413);
		textBox_5.Size = new Size(100, 20);
		textBox_5.TabIndex = 3;
		textBox_5.TextChanged += numericUpDown_17_ValueChanged;
		label_38.AutoSize = true;
		label_38.Location = new Point(189, 12);
		label_38.Name = Class439.smethod_0(-435327753);
		label_38.Size = new Size(60, 13);
		label_38.TabIndex = 2;
		label_38.Text = Class439.smethod_0(-435297461);
		textBox_6.Location = new Point(82, 10);
		textBox_6.Name = Class439.smethod_0(-435297445);
		textBox_6.Size = new Size(100, 20);
		textBox_6.TabIndex = 1;
		textBox_6.TextChanged += numericUpDown_17_ValueChanged;
		label_39.AutoSize = true;
		label_39.Location = new Point(21, 14);
		label_39.Name = Class439.smethod_0(-435328097);
		label_39.Size = new Size(60, 13);
		label_39.TabIndex = 0;
		label_39.Text = Class439.smethod_0(-435297493);
		groupBox_7.Controls.Add(dateTimePicker_2);
		groupBox_7.Controls.Add(label_33);
		groupBox_7.Controls.Add(checkBox_5);
		groupBox_7.Controls.Add(checkBox_6);
		groupBox_7.Controls.Add(checkBox_7);
		groupBox_7.Controls.Add(checkBox_8);
		groupBox_7.Controls.Add(checkBox_9);
		groupBox_7.Controls.Add(checkBox_10);
		groupBox_7.Location = new Point(355, 373);
		groupBox_7.Name = Class439.smethod_0(-435344377);
		groupBox_7.Size = new Size(181, 164);
		groupBox_7.TabIndex = 165;
		groupBox_7.TabStop = false;
		groupBox_7.Text = Class439.smethod_0(-435343389);
		dateTimePicker_2.Format = DateTimePickerFormat.Time;
		dateTimePicker_2.Location = new Point(71, 100);
		dateTimePicker_2.Name = Class439.smethod_0(-435343417);
		dateTimePicker_2.ShowUpDown = true;
		dateTimePicker_2.Size = new Size(76, 20);
		dateTimePicker_2.TabIndex = 52;
		dateTimePicker_2.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_2.ValueChanged += numericUpDown_17_ValueChanged;
		label_33.AutoSize = true;
		label_33.Location = new Point(10, 104);
		label_33.Name = Class439.smethod_0(-435343403);
		label_33.Size = new Size(55, 13);
		label_33.TabIndex = 51;
		label_33.Text = Class439.smethod_0(-435341795);
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(90, 72);
		checkBox_5.Name = Class439.smethod_0(-435343432);
		checkBox_5.Size = new Size(68, 17);
		checkBox_5.TabIndex = 5;
		checkBox_5.Text = Class439.smethod_0(-435343479);
		checkBox_5.UseVisualStyleBackColor = true;
		checkBox_5.CheckedChanged += numericUpDown_17_ValueChanged;
		checkBox_6.AutoSize = true;
		checkBox_6.Location = new Point(91, 52);
		checkBox_6.Name = Class439.smethod_0(-435343464);
		checkBox_6.Size = new Size(54, 17);
		checkBox_6.TabIndex = 4;
		checkBox_6.Text = Class439.smethod_0(-435343509);
		checkBox_6.UseVisualStyleBackColor = true;
		checkBox_6.CheckedChanged += numericUpDown_17_ValueChanged;
		checkBox_7.AutoSize = true;
		checkBox_7.Location = new Point(91, 30);
		checkBox_7.Name = Class439.smethod_0(-435343516);
		checkBox_7.Size = new Size(70, 17);
		checkBox_7.TabIndex = 3;
		checkBox_7.Text = Class439.smethod_0(-435343499);
		checkBox_7.UseVisualStyleBackColor = true;
		checkBox_7.CheckedChanged += numericUpDown_17_ValueChanged;
		checkBox_8.AutoSize = true;
		checkBox_8.Location = new Point(10, 72);
		checkBox_8.Name = Class439.smethod_0(-435343548);
		checkBox_8.Size = new Size(83, 17);
		checkBox_8.TabIndex = 2;
		checkBox_8.Text = Class439.smethod_0(-435343574);
		checkBox_8.UseVisualStyleBackColor = true;
		checkBox_8.CheckedChanged += numericUpDown_17_ValueChanged;
		checkBox_9.AutoSize = true;
		checkBox_9.Location = new Point(10, 50);
		checkBox_9.Name = Class439.smethod_0(-435343558);
		checkBox_9.Size = new Size(67, 17);
		checkBox_9.TabIndex = 1;
		checkBox_9.Text = Class439.smethod_0(-435343606);
		checkBox_9.UseVisualStyleBackColor = true;
		checkBox_9.CheckedChanged += numericUpDown_17_ValueChanged;
		checkBox_10.AutoSize = true;
		checkBox_10.Location = new Point(10, 29);
		checkBox_10.Name = Class439.smethod_0(-435343612);
		checkBox_10.Size = new Size(64, 17);
		checkBox_10.TabIndex = 0;
		checkBox_10.Text = Class439.smethod_0(-435343593);
		checkBox_10.UseVisualStyleBackColor = true;
		checkBox_10.CheckedChanged += numericUpDown_17_ValueChanged;
		webBrowser_0.Location = new Point(555, 35);
		webBrowser_0.MinimumSize = new Size(20, 20);
		webBrowser_0.Name = Class439.smethod_0(-435352697);
		webBrowser_0.Size = new Size(548, 627);
		webBrowser_0.TabIndex = 164;
		groupBox_6.Controls.Add(label_34);
		groupBox_6.Controls.Add(label_35);
		groupBox_6.Controls.Add(dateTimePicker_3);
		groupBox_6.Controls.Add(dateTimePicker_4);
		groupBox_6.Controls.Add(radioButton_2);
		groupBox_6.Controls.Add(radioButton_3);
		groupBox_6.Controls.Add(radioButton_4);
		groupBox_6.Location = new Point(411, 540);
		groupBox_6.Name = Class439.smethod_0(-435292651);
		groupBox_6.Size = new Size(125, 132);
		groupBox_6.TabIndex = 154;
		groupBox_6.TabStop = false;
		groupBox_6.Text = Class439.smethod_0(-435291656);
		label_34.AutoSize = true;
		label_34.Location = new Point(12, 111);
		label_34.Name = Class439.smethod_0(-435297477);
		label_34.Size = new Size(16, 13);
		label_34.TabIndex = 50;
		label_34.Text = Class439.smethod_0(-435343893);
		label_35.AutoSize = true;
		label_35.Location = new Point(4, 89);
		label_35.Name = Class439.smethod_0(-435297481);
		label_35.Size = new Size(27, 13);
		label_35.TabIndex = 49;
		label_35.Text = Class439.smethod_0(-435332708);
		dateTimePicker_3.CustomFormat = Class439.smethod_0(-435337223);
		dateTimePicker_3.Format = DateTimePickerFormat.Custom;
		dateTimePicker_3.Location = new Point(36, 109);
		dateTimePicker_3.Name = Class439.smethod_0(-435291698);
		dateTimePicker_3.ShowUpDown = true;
		dateTimePicker_3.Size = new Size(60, 20);
		dateTimePicker_3.TabIndex = 48;
		dateTimePicker_3.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_3.ValueChanged += numericUpDown_17_ValueChanged;
		dateTimePicker_4.CustomFormat = Class439.smethod_0(-435337223);
		dateTimePicker_4.Format = DateTimePickerFormat.Custom;
		dateTimePicker_4.Location = new Point(36, 85);
		dateTimePicker_4.Name = Class439.smethod_0(-435291683);
		dateTimePicker_4.ShowUpDown = true;
		dateTimePicker_4.Size = new Size(60, 20);
		dateTimePicker_4.TabIndex = 47;
		dateTimePicker_4.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_4.ValueChanged += numericUpDown_17_ValueChanged;
		radioButton_2.AutoSize = true;
		radioButton_2.Location = new Point(6, 64);
		radioButton_2.Name = Class439.smethod_0(-435291744);
		radioButton_2.Size = new Size(69, 17);
		radioButton_2.TabIndex = 2;
		radioButton_2.TabStop = true;
		radioButton_2.Text = Class439.smethod_0(-435291721);
		radioButton_2.UseVisualStyleBackColor = true;
		radioButton_2.CheckedChanged += numericUpDown_17_ValueChanged;
		radioButton_3.AutoSize = true;
		radioButton_3.Location = new Point(6, 41);
		radioButton_3.Name = Class439.smethod_0(-435291772);
		radioButton_3.Size = new Size(76, 17);
		radioButton_3.TabIndex = 1;
		radioButton_3.TabStop = true;
		radioButton_3.Text = Class439.smethod_0(-435291755);
		radioButton_3.UseVisualStyleBackColor = true;
		radioButton_3.CheckedChanged += numericUpDown_17_ValueChanged;
		radioButton_4.AutoSize = true;
		radioButton_4.Location = new Point(6, 19);
		radioButton_4.Name = Class439.smethod_0(-435291782);
		radioButton_4.Size = new Size(66, 17);
		radioButton_4.TabIndex = 0;
		radioButton_4.TabStop = true;
		radioButton_4.Text = Class439.smethod_0(-435291829);
		radioButton_4.UseVisualStyleBackColor = true;
		radioButton_4.CheckedChanged += numericUpDown_17_ValueChanged;
		groupBox_4.Controls.Add(numericUpDown_2);
		groupBox_4.Controls.Add(label_19);
		groupBox_4.Controls.Add(numericUpDown_3);
		groupBox_4.Controls.Add(label_20);
		groupBox_4.Controls.Add(numericUpDown_4);
		groupBox_4.Controls.Add(label_21);
		groupBox_4.Controls.Add(numericUpDown_5);
		groupBox_4.Controls.Add(label_22);
		groupBox_4.Location = new Point(277, 549);
		groupBox_4.Name = Class439.smethod_0(-435297535);
		groupBox_4.Size = new Size(128, 122);
		groupBox_4.TabIndex = 153;
		groupBox_4.TabStop = false;
		groupBox_4.Text = Class439.smethod_0(-435297558);
		numericUpDown_2.Location = new Point(53, 98);
		numericUpDown_2.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_2.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_2.Name = Class439.smethod_0(-435297546);
		numericUpDown_2.Size = new Size(69, 20);
		numericUpDown_2.TabIndex = 56;
		numericUpDown_2.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_2.ValueChanged += numericUpDown_17_ValueChanged;
		label_19.AutoSize = true;
		label_19.Location = new Point(1, 100);
		label_19.Name = Class439.smethod_0(-435297575);
		label_19.Size = new Size(48, 13);
		label_19.TabIndex = 55;
		label_19.Text = Class439.smethod_0(-435297631);
		numericUpDown_3.DecimalPlaces = 4;
		numericUpDown_3.Location = new Point(53, 49);
		numericUpDown_3.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_3.Name = Class439.smethod_0(-435297610);
		numericUpDown_3.Size = new Size(69, 20);
		numericUpDown_3.TabIndex = 54;
		numericUpDown_3.ValueChanged += numericUpDown_17_ValueChanged;
		label_20.AutoSize = true;
		label_20.Location = new Point(6, 51);
		label_20.Name = Class439.smethod_0(-435297658);
		label_20.Size = new Size(41, 13);
		label_20.TabIndex = 53;
		label_20.Text = Class439.smethod_0(-435297641);
		numericUpDown_4.DecimalPlaces = 4;
		numericUpDown_4.Location = new Point(53, 75);
		numericUpDown_4.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435297695);
		numericUpDown_4.Size = new Size(69, 20);
		numericUpDown_4.TabIndex = 52;
		numericUpDown_4.ValueChanged += numericUpDown_17_ValueChanged;
		label_21.AutoSize = true;
		label_21.Location = new Point(4, 77);
		label_21.Name = Class439.smethod_0(-435297674);
		label_21.Size = new Size(45, 13);
		label_21.TabIndex = 51;
		label_21.Text = Class439.smethod_0(-435307708);
		numericUpDown_5.DecimalPlaces = 4;
		numericUpDown_5.Location = new Point(55, 21);
		numericUpDown_5.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_5.Name = Class439.smethod_0(-435297724);
		numericUpDown_5.Size = new Size(69, 20);
		numericUpDown_5.TabIndex = 50;
		numericUpDown_5.ValueChanged += numericUpDown_17_ValueChanged;
		label_22.AutoSize = true;
		label_22.Location = new Point(8, 23);
		label_22.Name = Class439.smethod_0(-435297708);
		label_22.Size = new Size(38, 13);
		label_22.TabIndex = 0;
		label_22.Text = Class439.smethod_0(-435307689);
		groupBox_5.Controls.Add(numericUpDown_6);
		groupBox_5.Controls.Add(label_23);
		groupBox_5.Controls.Add(numericUpDown_7);
		groupBox_5.Controls.Add(label_24);
		groupBox_5.Controls.Add(numericUpDown_8);
		groupBox_5.Controls.Add(label_25);
		groupBox_5.Controls.Add(numericUpDown_9);
		groupBox_5.Controls.Add(label_26);
		groupBox_5.Location = new Point(142, 550);
		groupBox_5.Name = Class439.smethod_0(-435297755);
		groupBox_5.Size = new Size(128, 122);
		groupBox_5.TabIndex = 152;
		groupBox_5.TabStop = false;
		groupBox_5.Text = Class439.smethod_0(-435297778);
		numericUpDown_6.Location = new Point(53, 98);
		numericUpDown_6.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_6.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_6.Name = Class439.smethod_0(-435296790);
		numericUpDown_6.Size = new Size(69, 20);
		numericUpDown_6.TabIndex = 56;
		numericUpDown_6.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_6.ValueChanged += numericUpDown_17_ValueChanged;
		label_23.AutoSize = true;
		label_23.Location = new Point(1, 100);
		label_23.Name = Class439.smethod_0(-435296771);
		label_23.Size = new Size(48, 13);
		label_23.TabIndex = 55;
		label_23.Text = Class439.smethod_0(-435297631);
		numericUpDown_7.DecimalPlaces = 4;
		numericUpDown_7.Location = new Point(53, 49);
		numericUpDown_7.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_7.Name = Class439.smethod_0(-435296827);
		numericUpDown_7.Size = new Size(69, 20);
		numericUpDown_7.TabIndex = 54;
		numericUpDown_7.ValueChanged += numericUpDown_17_ValueChanged;
		label_24.AutoSize = true;
		label_24.Location = new Point(6, 51);
		label_24.Name = Class439.smethod_0(-435296811);
		label_24.Size = new Size(41, 13);
		label_24.TabIndex = 53;
		label_24.Text = Class439.smethod_0(-435297641);
		numericUpDown_8.DecimalPlaces = 4;
		numericUpDown_8.Location = new Point(53, 75);
		numericUpDown_8.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_8.Name = Class439.smethod_0(-435348636);
		numericUpDown_8.Size = new Size(69, 20);
		numericUpDown_8.TabIndex = 52;
		numericUpDown_8.ValueChanged += numericUpDown_17_ValueChanged;
		label_25.AutoSize = true;
		label_25.Location = new Point(4, 77);
		label_25.Name = Class439.smethod_0(-435296838);
		label_25.Size = new Size(45, 13);
		label_25.TabIndex = 51;
		label_25.Text = Class439.smethod_0(-435307708);
		numericUpDown_9.DecimalPlaces = 4;
		numericUpDown_9.Location = new Point(55, 21);
		numericUpDown_9.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_9.Name = Class439.smethod_0(-435348652);
		numericUpDown_9.Size = new Size(69, 20);
		numericUpDown_9.TabIndex = 50;
		numericUpDown_9.ValueChanged += numericUpDown_17_ValueChanged;
		label_26.AutoSize = true;
		label_26.Location = new Point(8, 23);
		label_26.Name = Class439.smethod_0(-435296888);
		label_26.Size = new Size(38, 13);
		label_26.TabIndex = 0;
		label_26.Text = Class439.smethod_0(-435307689);
		groupBox_3.Controls.Add(numericUpDown_10);
		groupBox_3.Controls.Add(label_27);
		groupBox_3.Controls.Add(numericUpDown_11);
		groupBox_3.Controls.Add(label_28);
		groupBox_3.Controls.Add(numericUpDown_12);
		groupBox_3.Controls.Add(label_29);
		groupBox_3.Controls.Add(numericUpDown_13);
		groupBox_3.Controls.Add(label_30);
		groupBox_3.Location = new Point(8, 550);
		groupBox_3.Name = Class439.smethod_0(-435296871);
		groupBox_3.Size = new Size(128, 122);
		groupBox_3.TabIndex = 151;
		groupBox_3.TabStop = false;
		groupBox_3.Text = Class439.smethod_0(-435296926);
		numericUpDown_10.Location = new Point(53, 98);
		numericUpDown_10.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_10.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_10.Name = Class439.smethod_0(-435296946);
		numericUpDown_10.Size = new Size(69, 20);
		numericUpDown_10.TabIndex = 56;
		numericUpDown_10.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_10.ValueChanged += numericUpDown_17_ValueChanged;
		label_27.AutoSize = true;
		label_27.Location = new Point(1, 100);
		label_27.Name = Class439.smethod_0(-435296943);
		label_27.Size = new Size(48, 13);
		label_27.TabIndex = 55;
		label_27.Text = Class439.smethod_0(-435297631);
		numericUpDown_11.DecimalPlaces = 4;
		numericUpDown_11.Location = new Point(53, 49);
		numericUpDown_11.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_11.Name = Class439.smethod_0(-435296967);
		numericUpDown_11.Size = new Size(69, 20);
		numericUpDown_11.TabIndex = 54;
		numericUpDown_11.ValueChanged += numericUpDown_17_ValueChanged;
		label_28.AutoSize = true;
		label_28.Location = new Point(6, 51);
		label_28.Name = Class439.smethod_0(-435297015);
		label_28.Size = new Size(41, 13);
		label_28.TabIndex = 53;
		label_28.Text = Class439.smethod_0(-435297641);
		numericUpDown_12.DecimalPlaces = 4;
		numericUpDown_12.Location = new Point(53, 75);
		numericUpDown_12.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_12.Name = Class439.smethod_0(-435296994);
		numericUpDown_12.Size = new Size(69, 20);
		numericUpDown_12.TabIndex = 52;
		numericUpDown_12.ValueChanged += numericUpDown_17_ValueChanged;
		label_29.AutoSize = true;
		label_29.Location = new Point(4, 77);
		label_29.Name = Class439.smethod_0(-435297041);
		label_29.Size = new Size(45, 13);
		label_29.TabIndex = 51;
		label_29.Text = Class439.smethod_0(-435307708);
		numericUpDown_13.DecimalPlaces = 4;
		numericUpDown_13.Location = new Point(55, 21);
		numericUpDown_13.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_13.Name = Class439.smethod_0(-435297027);
		numericUpDown_13.Size = new Size(69, 20);
		numericUpDown_13.TabIndex = 50;
		numericUpDown_13.ValueChanged += numericUpDown_17_ValueChanged;
		label_30.AutoSize = true;
		label_30.Location = new Point(8, 23);
		label_30.Name = Class439.smethod_0(-435297075);
		label_30.Size = new Size(38, 13);
		label_30.TabIndex = 0;
		label_30.Text = Class439.smethod_0(-435307689);
		groupBox_2.Controls.Add(label_16);
		groupBox_2.Controls.Add(richTextBox_0);
		groupBox_2.Controls.Add(label_17);
		groupBox_2.Controls.Add(richTextBox_1);
		groupBox_2.Controls.Add(label_18);
		groupBox_2.Controls.Add(richTextBox_2);
		groupBox_2.Location = new Point(6, 373);
		groupBox_2.Name = Class439.smethod_0(-435297070);
		groupBox_2.Size = new Size(343, 164);
		groupBox_2.TabIndex = 150;
		groupBox_2.TabStop = false;
		groupBox_2.Text = Class439.smethod_0(-435346298);
		label_16.AutoSize = true;
		label_16.Location = new Point(8, 116);
		label_16.Name = Class439.smethod_0(-435297118);
		label_16.Size = new Size(53, 13);
		label_16.TabIndex = 16;
		label_16.Text = Class439.smethod_0(-435297104);
		richTextBox_0.Location = new Point(67, 117);
		richTextBox_0.Name = Class439.smethod_0(-435353551);
		richTextBox_0.Size = new Size(270, 41);
		richTextBox_0.TabIndex = 15;
		richTextBox_0.Text = string.Empty;
		richTextBox_0.TextChanged += numericUpDown_17_ValueChanged;
		label_17.AutoSize = true;
		label_17.Location = new Point(8, 69);
		label_17.Name = Class439.smethod_0(-435297152);
		label_17.Size = new Size(53, 13);
		label_17.TabIndex = 14;
		label_17.Text = Class439.smethod_0(-435339143);
		richTextBox_1.Location = new Point(67, 70);
		richTextBox_1.Name = Class439.smethod_0(-435346355);
		richTextBox_1.Size = new Size(270, 41);
		richTextBox_1.TabIndex = 13;
		richTextBox_1.Text = string.Empty;
		richTextBox_1.TextChanged += numericUpDown_17_ValueChanged;
		label_18.AutoSize = true;
		label_18.Location = new Point(8, 22);
		label_18.Name = Class439.smethod_0(-435297130);
		label_18.Size = new Size(53, 13);
		label_18.TabIndex = 12;
		label_18.Text = Class439.smethod_0(-435339170);
		richTextBox_2.Location = new Point(67, 23);
		richTextBox_2.Name = Class439.smethod_0(-435345248);
		richTextBox_2.Size = new Size(270, 41);
		richTextBox_2.TabIndex = 11;
		richTextBox_2.Text = string.Empty;
		richTextBox_2.TextChanged += numericUpDown_17_ValueChanged;
		groupBox_1.Controls.Add(comboBox_4);
		groupBox_1.Controls.Add(label_14);
		groupBox_1.Controls.Add(comboBox_5);
		groupBox_1.Controls.Add(label_15);
		groupBox_1.Controls.Add(comboBox_3);
		groupBox_1.Controls.Add(label_13);
		groupBox_1.Location = new Point(6, 294);
		groupBox_1.Name = Class439.smethod_0(-435297180);
		groupBox_1.Size = new Size(528, 41);
		groupBox_1.TabIndex = 149;
		groupBox_1.TabStop = false;
		groupBox_1.Text = Class439.smethod_0(-435297207);
		comboBox_4.FormattingEnabled = true;
		comboBox_4.Items.AddRange(new object[3]
		{
			Class439.smethod_0(-435311340),
			Class439.smethod_0(-435311329),
			Class439.smethod_0(-435311354)
		});
		comboBox_4.Location = new Point(314, 17);
		comboBox_4.Name = Class439.smethod_0(-435297187);
		comboBox_4.Size = new Size(51, 21);
		comboBox_4.TabIndex = 5;
		comboBox_4.TextChanged += numericUpDown_17_ValueChanged;
		label_14.AutoSize = true;
		label_14.Location = new Point(255, 21);
		label_14.Name = Class439.smethod_0(-435297241);
		label_14.Size = new Size(53, 13);
		label_14.TabIndex = 4;
		label_14.Text = Class439.smethod_0(-435297104);
		comboBox_5.FormattingEnabled = true;
		comboBox_5.Items.AddRange(new object[3]
		{
			Class439.smethod_0(-435311340),
			Class439.smethod_0(-435311329),
			Class439.smethod_0(-435311354)
		});
		comboBox_5.Location = new Point(190, 16);
		comboBox_5.Name = Class439.smethod_0(-435297265);
		comboBox_5.Size = new Size(51, 21);
		comboBox_5.TabIndex = 3;
		comboBox_5.TextChanged += numericUpDown_17_ValueChanged;
		label_15.AutoSize = true;
		label_15.Location = new Point(131, 20);
		label_15.Name = Class439.smethod_0(-435297263);
		label_15.Size = new Size(53, 13);
		label_15.TabIndex = 2;
		label_15.Text = Class439.smethod_0(-435339143);
		comboBox_3.FormattingEnabled = true;
		comboBox_3.Items.AddRange(new object[3]
		{
			Class439.smethod_0(-435311340),
			Class439.smethod_0(-435311329),
			Class439.smethod_0(-435311354)
		});
		comboBox_3.Location = new Point(69, 16);
		comboBox_3.Name = Class439.smethod_0(-435296263);
		comboBox_3.Size = new Size(51, 21);
		comboBox_3.TabIndex = 1;
		comboBox_3.TextChanged += numericUpDown_17_ValueChanged;
		label_13.AutoSize = true;
		label_13.Location = new Point(10, 20);
		label_13.Name = Class439.smethod_0(-435296317);
		label_13.Size = new Size(53, 13);
		label_13.TabIndex = 0;
		label_13.Text = Class439.smethod_0(-435339170);
		textBox_2.Location = new Point(76, 271);
		textBox_2.Name = Class439.smethod_0(-435296341);
		textBox_2.Size = new Size(458, 20);
		textBox_2.TabIndex = 148;
		textBox_2.Text = Class439.smethod_0(-435291581);
		textBox_2.TextChanged += numericUpDown_17_ValueChanged;
		label_11.AutoSize = true;
		label_11.Location = new Point(16, 274);
		label_11.Name = Class439.smethod_0(-435296325);
		label_11.Size = new Size(45, 13);
		label_11.TabIndex = 147;
		label_11.Text = Class439.smethod_0(-435296370);
		textBox_3.Location = new Point(76, 247);
		textBox_3.Name = Class439.smethod_0(-435296353);
		textBox_3.Size = new Size(457, 20);
		textBox_3.TabIndex = 146;
		textBox_3.Text = Class439.smethod_0(-435291471);
		textBox_3.TextChanged += numericUpDown_17_ValueChanged;
		label_12.AutoSize = true;
		label_12.Location = new Point(9, 250);
		label_12.Name = Class439.smethod_0(-435296403);
		label_12.Size = new Size(57, 13);
		label_12.TabIndex = 145;
		label_12.Text = Class439.smethod_0(-435296399);
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(555, 12);
		checkBox_2.Name = Class439.smethod_0(-435344609);
		checkBox_2.Size = new Size(93, 17);
		checkBox_2.TabIndex = 144;
		checkBox_2.Text = Class439.smethod_0(-435344671);
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_2.CheckedChanged += checkBox_2_CheckedChanged;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Location = new Point(132, 86);
		comboBox_1.Name = Class439.smethod_0(-435353599);
		comboBox_1.Size = new Size(402, 21);
		comboBox_1.TabIndex = 88;
		comboBox_1.SelectedIndexChanged += numericUpDown_17_ValueChanged;
		comboBox_1.SelectedValueChanged += comboBox_1_SelectedValueChanged;
		label_0.AutoSize = true;
		label_0.Location = new Point(12, 89);
		label_0.Name = Class439.smethod_0(-435352599);
		label_0.Size = new Size(103, 13);
		label_0.TabIndex = 87;
		label_0.Text = Class439.smethod_0(-435320465);
		comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_2.FormattingEnabled = true;
		comboBox_2.Location = new Point(132, 59);
		comboBox_2.Name = Class439.smethod_0(-435345714);
		comboBox_2.Size = new Size(402, 21);
		comboBox_2.TabIndex = 86;
		comboBox_2.SelectedIndexChanged += numericUpDown_17_ValueChanged;
		comboBox_2.SelectedValueChanged += comboBox_2_SelectedValueChanged;
		label_1.AutoSize = true;
		label_1.Location = new Point(12, 62);
		label_1.Name = Class439.smethod_0(-435345706);
		label_1.Size = new Size(103, 13);
		label_1.TabIndex = 85;
		label_1.Text = Class439.smethod_0(-435320465);
		label_2.AutoSize = true;
		label_2.Location = new Point(77, 9);
		label_2.Name = Class439.smethod_0(-435351259);
		label_2.Size = new Size(33, 13);
		label_2.TabIndex = 82;
		label_2.Text = Class439.smethod_0(-435361930);
		label_3.AutoSize = true;
		label_3.Location = new Point(12, 35);
		label_3.Name = Class439.smethod_0(-435345256);
		label_3.Size = new Size(103, 13);
		label_3.TabIndex = 72;
		label_3.Text = Class439.smethod_0(-435320465);
		groupBox_0.Controls.Add(label_40);
		groupBox_0.Controls.Add(numericUpDown_17);
		groupBox_0.Controls.Add(label_41);
		groupBox_0.Controls.Add(checkBox_12);
		groupBox_0.Controls.Add(numericUpDown_16);
		groupBox_0.Controls.Add(label_36);
		groupBox_0.Controls.Add(checkBox_11);
		groupBox_0.Controls.Add(numericUpDown_15);
		groupBox_0.Controls.Add(label_32);
		groupBox_0.Controls.Add(numericUpDown_14);
		groupBox_0.Controls.Add(label_31);
		groupBox_0.Controls.Add(checkBox_4);
		groupBox_0.Controls.Add(checkBox_3);
		groupBox_0.Controls.Add(radioButton_0);
		groupBox_0.Controls.Add(radioButton_1);
		groupBox_0.Controls.Add(checkBox_0);
		groupBox_0.Controls.Add(label_4);
		groupBox_0.Controls.Add(numericUpDown_0);
		groupBox_0.Controls.Add(label_5);
		groupBox_0.Controls.Add(label_6);
		groupBox_0.Controls.Add(numericUpDown_1);
		groupBox_0.Controls.Add(label_7);
		groupBox_0.Controls.Add(dateTimePicker_0);
		groupBox_0.Controls.Add(dateTimePicker_1);
		groupBox_0.Controls.Add(label_8);
		groupBox_0.Controls.Add(label_9);
		groupBox_0.Location = new Point(6, 113);
		groupBox_0.Name = Class439.smethod_0(-435296442);
		groupBox_0.Size = new Size(528, 128);
		groupBox_0.TabIndex = 71;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435351379);
		checkBox_12.AutoSize = true;
		checkBox_12.Location = new Point(424, 51);
		checkBox_12.Name = Class439.smethod_0(-435296471);
		checkBox_12.Size = new Size(92, 17);
		checkBox_12.TabIndex = 96;
		checkBox_12.Text = Class439.smethod_0(-435296462);
		checkBox_12.UseVisualStyleBackColor = true;
		checkBox_12.CheckedChanged += numericUpDown_17_ValueChanged;
		numericUpDown_16.Location = new Point(338, 104);
		numericUpDown_16.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_16.Name = Class439.smethod_0(-435296506);
		numericUpDown_16.Size = new Size(40, 20);
		numericUpDown_16.TabIndex = 95;
		numericUpDown_16.ValueChanged += numericUpDown_17_ValueChanged;
		label_36.AutoSize = true;
		label_36.Location = new Point(254, 107);
		label_36.Name = Class439.smethod_0(-435296536);
		label_36.Size = new Size(78, 13);
		label_36.TabIndex = 94;
		label_36.Text = Class439.smethod_0(-435296525);
		checkBox_11.AutoSize = true;
		checkBox_11.Location = new Point(379, 22);
		checkBox_11.Name = Class439.smethod_0(-435296571);
		checkBox_11.Size = new Size(95, 17);
		checkBox_11.TabIndex = 93;
		checkBox_11.Text = Class439.smethod_0(-435337406);
		checkBox_11.UseVisualStyleBackColor = true;
		checkBox_11.CheckedChanged += numericUpDown_17_ValueChanged;
		numericUpDown_15.Location = new Point(203, 103);
		numericUpDown_15.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_15.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_15.Name = Class439.smethod_0(-435296595);
		numericUpDown_15.Size = new Size(40, 20);
		numericUpDown_15.TabIndex = 92;
		numericUpDown_15.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_15.ValueChanged += numericUpDown_17_ValueChanged;
		label_32.AutoSize = true;
		label_32.Location = new Point(142, 106);
		label_32.Name = Class439.smethod_0(-435296590);
		label_32.Size = new Size(55, 13);
		label_32.TabIndex = 91;
		label_32.Text = Class439.smethod_0(-435296640);
		numericUpDown_14.Location = new Point(458, 103);
		numericUpDown_14.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_14.Name = Class439.smethod_0(-435337286);
		numericUpDown_14.Size = new Size(40, 20);
		numericUpDown_14.TabIndex = 90;
		numericUpDown_14.ValueChanged += numericUpDown_17_ValueChanged;
		label_31.AutoSize = true;
		label_31.Location = new Point(396, 107);
		label_31.Name = Class439.smethod_0(-435337336);
		label_31.Size = new Size(56, 13);
		label_31.TabIndex = 89;
		label_31.Text = Class439.smethod_0(-435321149);
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(8, 103);
		checkBox_4.Name = Class439.smethod_0(-435334422);
		checkBox_4.Size = new Size(96, 17);
		checkBox_4.TabIndex = 88;
		checkBox_4.Text = Class439.smethod_0(-435335088);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_4.CheckedChanged += numericUpDown_17_ValueChanged;
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(116, 51);
		checkBox_3.Name = Class439.smethod_0(-435296624);
		checkBox_3.Size = new Size(111, 17);
		checkBox_3.TabIndex = 86;
		checkBox_3.Text = Class439.smethod_0(-435296648);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_3.Visible = false;
		checkBox_3.CheckedChanged += numericUpDown_17_ValueChanged;
		radioButton_0.AutoSize = true;
		radioButton_0.Checked = true;
		radioButton_0.Location = new Point(112, 78);
		radioButton_0.Name = Class439.smethod_0(-435343918);
		radioButton_0.Size = new Size(120, 17);
		radioButton_0.TabIndex = 85;
		radioButton_0.TabStop = true;
		radioButton_0.Text = Class439.smethod_0(-435343942);
		radioButton_0.UseVisualStyleBackColor = true;
		radioButton_0.CheckedChanged += numericUpDown_17_ValueChanged;
		radioButton_1.AutoSize = true;
		radioButton_1.Location = new Point(9, 78);
		radioButton_1.Name = Class439.smethod_0(-435344000);
		radioButton_1.Size = new Size(96, 17);
		radioButton_1.TabIndex = 84;
		radioButton_1.Text = Class439.smethod_0(-435343980);
		radioButton_1.UseVisualStyleBackColor = true;
		radioButton_1.CheckedChanged += numericUpDown_17_ValueChanged;
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(9, 51);
		checkBox_0.Name = Class439.smethod_0(-435344297);
		checkBox_0.Size = new Size(107, 17);
		checkBox_0.TabIndex = 55;
		checkBox_0.Text = Class439.smethod_0(-435344321);
		checkBox_0.UseVisualStyleBackColor = true;
		checkBox_0.CheckedChanged += numericUpDown_17_ValueChanged;
		label_4.AutoSize = true;
		label_4.Location = new Point(498, 78);
		label_4.Name = Class439.smethod_0(-435320705);
		label_4.Size = new Size(24, 13);
		label_4.TabIndex = 53;
		label_4.Text = Class439.smethod_0(-435349662);
		numericUpDown_0.Location = new Point(444, 75);
		numericUpDown_0.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435337520);
		numericUpDown_0.Size = new Size(48, 20);
		numericUpDown_0.TabIndex = 52;
		numericUpDown_0.ValueChanged += numericUpDown_17_ValueChanged;
		label_5.AutoSize = true;
		label_5.Location = new Point(371, 78);
		label_5.Name = Class439.smethod_0(-435337561);
		label_5.Size = new Size(67, 13);
		label_5.TabIndex = 51;
		label_5.Text = Class439.smethod_0(-435351521);
		label_6.AutoSize = true;
		label_6.Location = new Point(371, 53);
		label_6.Name = Class439.smethod_0(-435320759);
		label_6.Size = new Size(24, 13);
		label_6.TabIndex = 50;
		label_6.Text = Class439.smethod_0(-435349662);
		numericUpDown_1.Location = new Point(317, 50);
		numericUpDown_1.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435350547);
		numericUpDown_1.Size = new Size(48, 20);
		numericUpDown_1.TabIndex = 49;
		numericUpDown_1.ValueChanged += numericUpDown_17_ValueChanged;
		label_7.AutoSize = true;
		label_7.Location = new Point(226, 53);
		label_7.Name = Class439.smethod_0(-435320798);
		label_7.Size = new Size(89, 13);
		label_7.TabIndex = 48;
		label_7.Text = Class439.smethod_0(-435296704);
		dateTimePicker_0.CustomFormat = Class439.smethod_0(-435350607);
		dateTimePicker_0.Format = DateTimePickerFormat.Custom;
		dateTimePicker_0.Location = new Point(287, 21);
		dateTimePicker_0.Name = Class439.smethod_0(-435350656);
		dateTimePicker_0.ShowUpDown = true;
		dateTimePicker_0.Size = new Size(76, 20);
		dateTimePicker_0.TabIndex = 47;
		dateTimePicker_0.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_0.ValueChanged += numericUpDown_17_ValueChanged;
		dateTimePicker_1.CustomFormat = Class439.smethod_0(-435350607);
		dateTimePicker_1.Format = DateTimePickerFormat.Custom;
		dateTimePicker_1.Location = new Point(105, 21);
		dateTimePicker_1.Name = Class439.smethod_0(-435350679);
		dateTimePicker_1.ShowUpDown = true;
		dateTimePicker_1.Size = new Size(76, 20);
		dateTimePicker_1.TabIndex = 46;
		dateTimePicker_1.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_1.ValueChanged += numericUpDown_17_ValueChanged;
		label_8.AutoSize = true;
		label_8.Location = new Point(187, 25);
		label_8.Name = Class439.smethod_0(-435337467);
		label_8.Size = new Size(92, 13);
		label_8.TabIndex = 45;
		label_8.Text = Class439.smethod_0(-435350691);
		label_9.AutoSize = true;
		label_9.Location = new Point(7, 25);
		label_9.Name = Class439.smethod_0(-435337526);
		label_9.Size = new Size(92, 13);
		label_9.TabIndex = 44;
		label_9.Text = Class439.smethod_0(-435350783);
		tabControl_0.Controls.Add(tabPage_1);
		tabControl_0.Controls.Add(tabPage_2);
		tabControl_0.Controls.Add(tabPage_0);
		tabControl_0.Dock = DockStyle.Fill;
		tabControl_0.Location = new Point(0, 38);
		tabControl_0.Name = Class439.smethod_0(-435342693);
		tabControl_0.SelectedIndex = 0;
		tabControl_0.Size = new Size(1126, 705);
		tabControl_0.TabIndex = 4;
		tabPage_1.Controls.Add(panel_2);
		tabPage_1.Location = new Point(4, 22);
		tabPage_1.Name = Class439.smethod_0(-435342743);
		tabPage_1.Padding = new Padding(3);
		tabPage_1.Size = new Size(1118, 679);
		tabPage_1.TabIndex = 1;
		tabPage_1.Text = Class439.smethod_0(-435342723);
		tabPage_1.UseVisualStyleBackColor = true;
		panel_2.Controls.Add(panel_4);
		panel_2.Controls.Add(splitter_3);
		panel_2.Controls.Add(dataGridView_0);
		panel_2.Controls.Add(panel_3);
		panel_2.Controls.Add(splitter_1);
		panel_2.Controls.Add(splitter_2);
		panel_2.Dock = DockStyle.Fill;
		panel_2.Location = new Point(3, 3);
		panel_2.Name = Class439.smethod_0(-435342760);
		panel_2.Size = new Size(1112, 673);
		panel_2.TabIndex = 5;
		panel_4.Controls.Add(tabControl_1);
		panel_4.Dock = DockStyle.Fill;
		panel_4.Location = new Point(0, 333);
		panel_4.Name = Class439.smethod_0(-435342763);
		panel_4.Size = new Size(1112, 337);
		panel_4.TabIndex = 14;
		tabControl_1.Alignment = TabAlignment.Bottom;
		tabControl_1.Controls.Add(tabPage_3);
		tabControl_1.Controls.Add(tabPage_4);
		tabControl_1.Dock = DockStyle.Fill;
		tabControl_1.Location = new Point(0, 0);
		tabControl_1.Name = Class439.smethod_0(-435342789);
		tabControl_1.SelectedIndex = 0;
		tabControl_1.Size = new Size(1112, 337);
		tabControl_1.TabIndex = 2;
		tabPage_3.Controls.Add(panel_5);
		tabPage_3.Location = new Point(4, 4);
		tabPage_3.Name = Class439.smethod_0(-435342839);
		tabPage_3.Padding = new Padding(3);
		tabPage_3.Size = new Size(1104, 311);
		tabPage_3.TabIndex = 0;
		tabPage_3.Text = Class439.smethod_0(-435342824);
		tabPage_3.UseVisualStyleBackColor = true;
		panel_5.Controls.Add(dataGridView_1);
		panel_5.Dock = DockStyle.Fill;
		panel_5.Location = new Point(3, 3);
		panel_5.Name = Class439.smethod_0(-435362792);
		panel_5.Size = new Size(1098, 305);
		panel_5.TabIndex = 6;
		dataGridView_1.AllowUserToAddRows = false;
		dataGridView_1.AllowUserToDeleteRows = false;
		dataGridView_1.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_1.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewTextBoxColumn_5, dataGridViewTextBoxColumn_6, dataGridViewTextBoxColumn_7, dataGridViewTextBoxColumn_8, dataGridViewTextBoxColumn_9, dataGridViewTextBoxColumn_10, dataGridViewTextBoxColumn_11);
		dataGridView_1.ContextMenuStrip = contextMenuStrip_3;
		dataGridView_1.Dock = DockStyle.Fill;
		dataGridView_1.Location = new Point(0, 0);
		dataGridView_1.Name = Class439.smethod_0(-435336252);
		dataGridView_1.RowHeadersVisible = false;
		dataGridView_1.RowTemplate.Height = 66;
		dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_1.Size = new Size(1098, 305);
		dataGridView_1.TabIndex = 10;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435336286);
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435336257);
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435336306);
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435336289);
		dataGridViewTextBoxColumn_1.Width = 50;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_2.DefaultCellStyle = dataGridViewCellStyle;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435336369);
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435336359);
		dataGridViewTextBoxColumn_2.Width = 150;
		dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_3.DefaultCellStyle = dataGridViewCellStyle2;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_3.MinimumWidth = 20;
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435336416);
		dataGridViewTextBoxColumn_3.Width = 80;
		dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_4.DefaultCellStyle = dataGridViewCellStyle3;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435336395);
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435336448);
		dataGridViewTextBoxColumn_4.Width = 40;
		dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_5.DefaultCellStyle = dataGridViewCellStyle4;
		dataGridViewTextBoxColumn_5.HeaderText = Class439.smethod_0(-435336425);
		dataGridViewTextBoxColumn_5.Name = Class439.smethod_0(-435336467);
		dataGridViewTextBoxColumn_5.Width = 40;
		dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_6.DefaultCellStyle = dataGridViewCellStyle5;
		dataGridViewTextBoxColumn_6.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_6.Name = Class439.smethod_0(-435336464);
		dataGridViewTextBoxColumn_6.Width = 132;
		dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_7.DefaultCellStyle = dataGridViewCellStyle6;
		dataGridViewTextBoxColumn_7.HeaderText = Class439.smethod_0(-435336485);
		dataGridViewTextBoxColumn_7.Name = Class439.smethod_0(-435336530);
		dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_8.DefaultCellStyle = dataGridViewCellStyle7;
		dataGridViewTextBoxColumn_8.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_8.Name = Class439.smethod_0(-435336527);
		dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_9.DefaultCellStyle = dataGridViewCellStyle8;
		dataGridViewTextBoxColumn_9.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_9.Name = Class439.smethod_0(-435336662);
		dataGridViewTextBoxColumn_9.Width = 50;
		dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_10.DefaultCellStyle = dataGridViewCellStyle9;
		dataGridViewTextBoxColumn_10.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_10.Name = Class439.smethod_0(-435336647);
		dataGridViewTextBoxColumn_10.Width = 50;
		dataGridViewTextBoxColumn_11.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_11.Name = Class439.smethod_0(-435336702);
		dataGridViewTextBoxColumn_11.Width = 80;
		contextMenuStrip_3.Items.AddRange(new ToolStripItem[3] { toolStripMenuItem_11, toolStripMenuItem_12, toolStripMenuItem_13 });
		contextMenuStrip_3.Name = Class439.smethod_0(-435347396);
		contextMenuStrip_3.Size = new Size(184, 70);
		toolStripMenuItem_11.Name = Class439.smethod_0(-435331993);
		toolStripMenuItem_11.Size = new Size(183, 22);
		toolStripMenuItem_11.Text = Class439.smethod_0(-435332018);
		toolStripMenuItem_11.Click += toolStripMenuItem_11_Click;
		toolStripMenuItem_12.Name = Class439.smethod_0(-435332015);
		toolStripMenuItem_12.Size = new Size(183, 22);
		toolStripMenuItem_12.Text = Class439.smethod_0(-435332041);
		toolStripMenuItem_12.Click += toolStripMenuItem_12_Click;
		toolStripMenuItem_13.Name = Class439.smethod_0(-435332092);
		toolStripMenuItem_13.Size = new Size(183, 22);
		toolStripMenuItem_13.Text = Class439.smethod_0(-435331076);
		toolStripMenuItem_13.Click += toolStripMenuItem_13_Click;
		tabPage_4.Controls.Add(dataGridView_2);
		tabPage_4.Location = new Point(4, 4);
		tabPage_4.Name = Class439.smethod_0(-435341537);
		tabPage_4.Padding = new Padding(3);
		tabPage_4.Size = new Size(1104, 311);
		tabPage_4.TabIndex = 1;
		tabPage_4.Text = Class439.smethod_0(-435341600);
		tabPage_4.UseVisualStyleBackColor = true;
		dataGridView_2.AllowUserToAddRows = false;
		dataGridView_2.AllowUserToDeleteRows = false;
		dataGridView_2.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_2.Columns.AddRange(dataGridViewTextBoxColumn_12, dataGridViewTextBoxColumn_13, dataGridViewTextBoxColumn_14, dataGridViewTextBoxColumn_15, dataGridViewTextBoxColumn_16, dataGridViewTextBoxColumn_17, dataGridViewTextBoxColumn_18, dataGridViewTextBoxColumn_19, dataGridViewTextBoxColumn_20, dataGridViewTextBoxColumn_21, dataGridViewTextBoxColumn_22, dataGridViewTextBoxColumn_23, dataGridViewTextBoxColumn_24, dataGridViewTextBoxColumn_25, dataGridViewTextBoxColumn_26, dataGridViewTextBoxColumn_27, dataGridViewTextBoxColumn_28);
		dataGridView_2.Dock = DockStyle.Fill;
		dataGridView_2.Location = new Point(3, 3);
		dataGridView_2.Name = Class439.smethod_0(-435335707);
		dataGridView_2.RowHeadersVisible = false;
		dataGridView_2.RowTemplate.Height = 66;
		dataGridView_2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_2.Size = new Size(1098, 305);
		dataGridView_2.TabIndex = 9;
		dataGridViewTextBoxColumn_12.HeaderText = Class439.smethod_0(-435336286);
		dataGridViewTextBoxColumn_12.Name = Class439.smethod_0(-435335741);
		dataGridViewTextBoxColumn_13.HeaderText = Class439.smethod_0(-435336306);
		dataGridViewTextBoxColumn_13.Name = Class439.smethod_0(-435335724);
		dataGridViewTextBoxColumn_13.Width = 50;
		dataGridViewCellStyle10.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_14.DefaultCellStyle = dataGridViewCellStyle10;
		dataGridViewTextBoxColumn_14.HeaderText = Class439.smethod_0(-435336369);
		dataGridViewTextBoxColumn_14.Name = Class439.smethod_0(-435335806);
		dataGridViewTextBoxColumn_14.Width = 150;
		dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_15.DefaultCellStyle = dataGridViewCellStyle11;
		dataGridViewTextBoxColumn_15.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_15.MinimumWidth = 20;
		dataGridViewTextBoxColumn_15.Name = Class439.smethod_0(-435335787);
		dataGridViewTextBoxColumn_15.Width = 80;
		dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_16.DefaultCellStyle = dataGridViewCellStyle12;
		dataGridViewTextBoxColumn_16.HeaderText = Class439.smethod_0(-435336395);
		dataGridViewTextBoxColumn_16.Name = Class439.smethod_0(-435335810);
		dataGridViewTextBoxColumn_16.Width = 40;
		dataGridViewCellStyle13.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_17.DefaultCellStyle = dataGridViewCellStyle13;
		dataGridViewTextBoxColumn_17.HeaderText = Class439.smethod_0(-435336425);
		dataGridViewTextBoxColumn_17.Name = Class439.smethod_0(-435335859);
		dataGridViewTextBoxColumn_17.Width = 40;
		dataGridViewCellStyle14.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_18.DefaultCellStyle = dataGridViewCellStyle14;
		dataGridViewTextBoxColumn_18.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_18.Name = Class439.smethod_0(-435335856);
		dataGridViewTextBoxColumn_18.Width = 132;
		dataGridViewCellStyle15.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_19.DefaultCellStyle = dataGridViewCellStyle15;
		dataGridViewTextBoxColumn_19.HeaderText = Class439.smethod_0(-435336485);
		dataGridViewTextBoxColumn_19.Name = Class439.smethod_0(-435335877);
		dataGridViewCellStyle16.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_20.DefaultCellStyle = dataGridViewCellStyle16;
		dataGridViewTextBoxColumn_20.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_20.Name = Class439.smethod_0(-435335936);
		dataGridViewCellStyle17.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_21.DefaultCellStyle = dataGridViewCellStyle17;
		dataGridViewTextBoxColumn_21.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_21.Name = Class439.smethod_0(-435335973);
		dataGridViewTextBoxColumn_21.Width = 50;
		dataGridViewCellStyle18.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_22.DefaultCellStyle = dataGridViewCellStyle18;
		dataGridViewTextBoxColumn_22.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_22.Name = Class439.smethod_0(-435336020);
		dataGridViewTextBoxColumn_22.Width = 50;
		dataGridViewCellStyle19.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_23.DefaultCellStyle = dataGridViewCellStyle19;
		dataGridViewTextBoxColumn_23.HeaderText = Class439.smethod_0(-435336009);
		dataGridViewTextBoxColumn_23.Name = Class439.smethod_0(-435336060);
		dataGridViewTextBoxColumn_23.Width = 132;
		dataGridViewCellStyle20.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_24.DefaultCellStyle = dataGridViewCellStyle20;
		dataGridViewTextBoxColumn_24.HeaderText = Class439.smethod_0(-435336086);
		dataGridViewTextBoxColumn_24.Name = Class439.smethod_0(-435336065);
		dataGridViewCellStyle21.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_25.DefaultCellStyle = dataGridViewCellStyle21;
		dataGridViewTextBoxColumn_25.HeaderText = Class439.smethod_0(-435336128);
		dataGridViewTextBoxColumn_25.Name = Class439.smethod_0(-435336106);
		dataGridViewCellStyle22.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_26.DefaultCellStyle = dataGridViewCellStyle22;
		dataGridViewTextBoxColumn_26.HeaderText = Class439.smethod_0(-435340887);
		dataGridViewTextBoxColumn_26.Name = Class439.smethod_0(-435336163);
		dataGridViewTextBoxColumn_26.Width = 50;
		dataGridViewCellStyle23.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_27.DefaultCellStyle = dataGridViewCellStyle23;
		dataGridViewTextBoxColumn_27.HeaderText = Class439.smethod_0(-435340926);
		dataGridViewTextBoxColumn_27.Name = Class439.smethod_0(-435335187);
		dataGridViewTextBoxColumn_27.Width = 50;
		dataGridViewTextBoxColumn_28.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_28.Name = Class439.smethod_0(-435335177);
		dataGridViewTextBoxColumn_28.Width = 50;
		splitter_3.Dock = DockStyle.Top;
		splitter_3.Location = new Point(0, 330);
		splitter_3.Name = Class439.smethod_0(-435342223);
		splitter_3.Size = new Size(1112, 3);
		splitter_3.TabIndex = 13;
		splitter_3.TabStop = false;
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewCheckBoxColumn_0, dataGridViewTextBoxColumn_29, dataGridViewTextBoxColumn_30, dataGridViewTextBoxColumn_31, dataGridViewTextBoxColumn_32, dataGridViewTextBoxColumn_33, dataGridViewTextBoxColumn_34, dataGridViewTextBoxColumn_35, dataGridViewTextBoxColumn_36, dataGridViewTextBoxColumn_37, dataGridViewTextBoxColumn_38, dataGridViewTextBoxColumn_39, dataGridViewTextBoxColumn_40, dataGridViewTextBoxColumn_41, dataGridViewTextBoxColumn_42, dataGridViewTextBoxColumn_43, dataGridViewTextBoxColumn_44, dataGridViewTextBoxColumn_45);
		dataGridView_0.ContextMenuStrip = contextMenuStrip_0;
		dataGridViewCellStyle24.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle24.BackColor = SystemColors.Window;
		dataGridViewCellStyle24.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle24.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle24.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle24.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle24.WrapMode = DataGridViewTriState.False;
		dataGridView_0.DefaultCellStyle = dataGridViewCellStyle24;
		dataGridView_0.Dock = DockStyle.Top;
		dataGridView_0.GridColor = SystemColors.ButtonHighlight;
		dataGridView_0.Location = new Point(0, 31);
		dataGridView_0.MultiSelect = false;
		dataGridView_0.Name = Class439.smethod_0(-435296722);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.ShowCellToolTips = false;
		dataGridView_0.Size = new Size(1112, 299);
		dataGridView_0.TabIndex = 12;
		dataGridView_0.CellContentClick += dataGridView_0_CellContentClick;
		dataGridView_0.CellContextMenuStripChanged += dataGridView_0_CellContextMenuStripChanged;
		dataGridView_0.CellValueChanged += dataGridView_0_CellValueChanged;
		dataGridView_0.ColumnHeaderMouseDoubleClick += dataGridView_0_ColumnHeaderMouseDoubleClick;
		dataGridViewCheckBoxColumn_0.HeaderText = Class439.smethod_0(-435340321);
		dataGridViewCheckBoxColumn_0.Name = Class439.smethod_0(-435361946);
		dataGridViewCheckBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_0.Width = 50;
		dataGridViewTextBoxColumn_29.HeaderText = Class439.smethod_0(-435361930);
		dataGridViewTextBoxColumn_29.Name = Class439.smethod_0(-435361982);
		dataGridViewTextBoxColumn_29.Width = 60;
		dataGridViewTextBoxColumn_30.HeaderText = Class439.smethod_0(-435309660);
		dataGridViewTextBoxColumn_30.Name = Class439.smethod_0(-435296718);
		dataGridViewTextBoxColumn_30.Width = 80;
		dataGridViewTextBoxColumn_31.HeaderText = Class439.smethod_0(-435296766);
		dataGridViewTextBoxColumn_31.Name = Class439.smethod_0(-435296739);
		dataGridViewTextBoxColumn_31.Width = 80;
		dataGridViewTextBoxColumn_32.HeaderText = Class439.smethod_0(-435295763);
		dataGridViewTextBoxColumn_32.Name = Class439.smethod_0(-435295748);
		dataGridViewTextBoxColumn_32.Width = 80;
		dataGridViewTextBoxColumn_33.HeaderText = Class439.smethod_0(-435295796);
		dataGridViewTextBoxColumn_33.Name = Class439.smethod_0(-435295777);
		dataGridViewTextBoxColumn_33.Width = 60;
		dataGridViewTextBoxColumn_34.HeaderText = Class439.smethod_0(-435295825);
		dataGridViewTextBoxColumn_34.Name = Class439.smethod_0(-435309913);
		dataGridViewTextBoxColumn_34.Width = 50;
		dataGridViewTextBoxColumn_35.HeaderText = Class439.smethod_0(-435309942);
		dataGridViewTextBoxColumn_35.Name = Class439.smethod_0(-435309927);
		dataGridViewTextBoxColumn_35.Width = 50;
		dataGridViewTextBoxColumn_36.HeaderText = Class439.smethod_0(-435295822);
		dataGridViewTextBoxColumn_36.Name = Class439.smethod_0(-435295871);
		dataGridViewTextBoxColumn_36.Width = 50;
		dataGridViewTextBoxColumn_37.HeaderText = Class439.smethod_0(-435295852);
		dataGridViewTextBoxColumn_37.Name = Class439.smethod_0(-435354409);
		dataGridViewTextBoxColumn_37.Width = 50;
		dataGridViewTextBoxColumn_38.HeaderText = Class439.smethod_0(-435295879);
		dataGridViewTextBoxColumn_38.Name = Class439.smethod_0(-435295934);
		dataGridViewTextBoxColumn_38.Width = 50;
		dataGridViewTextBoxColumn_39.HeaderText = Class439.smethod_0(-435295920);
		dataGridViewTextBoxColumn_39.Name = Class439.smethod_0(-435295961);
		dataGridViewTextBoxColumn_39.Width = 80;
		dataGridViewTextBoxColumn_40.HeaderText = Class439.smethod_0(-435295945);
		dataGridViewTextBoxColumn_40.Name = Class439.smethod_0(-435295973);
		dataGridViewTextBoxColumn_40.Width = 80;
		dataGridViewTextBoxColumn_41.HeaderText = Class439.smethod_0(-435296024);
		dataGridViewTextBoxColumn_41.Name = Class439.smethod_0(-435296004);
		dataGridViewTextBoxColumn_41.ReadOnly = true;
		dataGridViewTextBoxColumn_41.Width = 50;
		dataGridViewTextBoxColumn_42.HeaderText = Class439.smethod_0(-435296057);
		dataGridViewTextBoxColumn_42.Name = Class439.smethod_0(-435296085);
		dataGridViewTextBoxColumn_42.ReadOnly = true;
		dataGridViewTextBoxColumn_42.Width = 50;
		dataGridViewTextBoxColumn_43.HeaderText = Class439.smethod_0(-435296078);
		dataGridViewTextBoxColumn_43.Name = Class439.smethod_0(-435296122);
		dataGridViewTextBoxColumn_43.ReadOnly = true;
		dataGridViewTextBoxColumn_43.Width = 50;
		dataGridViewTextBoxColumn_44.HeaderText = Class439.smethod_0(-435296151);
		dataGridViewTextBoxColumn_44.Name = Class439.smethod_0(-435296141);
		dataGridViewTextBoxColumn_44.ReadOnly = true;
		dataGridViewTextBoxColumn_44.Width = 80;
		dataGridViewTextBoxColumn_45.HeaderText = Class439.smethod_0(-435296190);
		dataGridViewTextBoxColumn_45.Name = Class439.smethod_0(-435296171);
		dataGridViewTextBoxColumn_45.ReadOnly = true;
		dataGridViewTextBoxColumn_45.Width = 80;
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[11]
		{
			toolStripMenuItem_0, toolStripMenuItem_1, toolStripMenuItem_2, toolStripMenuItem_7, toolStripMenuItem_8, toolStripMenuItem_9, toolStripMenuItem_10, toolStripMenuItem_15, toolStripMenuItem_3, toolStripMenuItem_16,
			toolStripMenuItem_14
		});
		contextMenuStrip_0.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_0.Size = new Size(216, 246);
		toolStripMenuItem_0.Name = Class439.smethod_0(-435342968);
		toolStripMenuItem_0.Size = new Size(215, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435342952);
		toolStripMenuItem_0.Visible = false;
		toolStripMenuItem_1.Name = Class439.smethod_0(-435342998);
		toolStripMenuItem_1.Size = new Size(215, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435343026);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_2.Name = Class439.smethod_0(-435343021);
		toolStripMenuItem_2.Size = new Size(215, 22);
		toolStripMenuItem_2.Text = Class439.smethod_0(-435296219);
		toolStripMenuItem_2.Click += toolStripMenuItem_2_Click;
		toolStripMenuItem_7.Name = Class439.smethod_0(-435296204);
		toolStripMenuItem_7.Size = new Size(215, 22);
		toolStripMenuItem_7.Text = Class439.smethod_0(-435295257);
		toolStripMenuItem_7.Click += toolStripMenuItem_7_Click;
		toolStripMenuItem_8.Name = Class439.smethod_0(-435295292);
		toolStripMenuItem_8.Size = new Size(215, 22);
		toolStripMenuItem_8.Text = Class439.smethod_0(-435295305);
		toolStripMenuItem_8.Click += toolStripMenuItem_8_Click;
		toolStripMenuItem_9.Name = Class439.smethod_0(-435342476);
		toolStripMenuItem_9.Size = new Size(215, 22);
		toolStripMenuItem_9.Text = Class439.smethod_0(-435342550);
		toolStripMenuItem_9.Click += toolStripMenuItem_10_Click;
		toolStripMenuItem_10.Name = Class439.smethod_0(-435342458);
		toolStripMenuItem_10.Size = new Size(215, 22);
		toolStripMenuItem_10.Text = Class439.smethod_0(-435342489);
		toolStripMenuItem_10.Click += toolStripMenuItem_10_Click;
		toolStripMenuItem_15.Name = Class439.smethod_0(-435295339);
		toolStripMenuItem_15.Size = new Size(215, 22);
		toolStripMenuItem_15.Text = Class439.smethod_0(-435295412);
		toolStripMenuItem_15.Click += toolStripMenuItem_15_Click;
		toolStripMenuItem_3.Name = Class439.smethod_0(-435343090);
		toolStripMenuItem_3.Size = new Size(215, 22);
		toolStripMenuItem_3.Text = Class439.smethod_0(-435295404);
		toolStripMenuItem_3.Click += toolStripMenuItem_3_Click;
		toolStripMenuItem_16.Name = Class439.smethod_0(-435295430);
		toolStripMenuItem_16.Size = new Size(215, 22);
		toolStripMenuItem_16.Text = Class439.smethod_0(-435295468);
		toolStripMenuItem_16.Click += toolStripMenuItem_16_Click;
		toolStripMenuItem_14.Name = Class439.smethod_0(-435295489);
		toolStripMenuItem_14.Size = new Size(215, 22);
		toolStripMenuItem_14.Text = Class439.smethod_0(-435331423);
		toolStripMenuItem_14.Click += toolStripMenuItem_14_Click;
		panel_3.Controls.Add(button_4);
		panel_3.Dock = DockStyle.Top;
		panel_3.Location = new Point(0, 3);
		panel_3.Name = Class439.smethod_0(-435362801);
		panel_3.Size = new Size(1112, 28);
		panel_3.TabIndex = 11;
		button_4.Location = new Point(411, 2);
		button_4.Name = Class439.smethod_0(-435295522);
		button_4.Size = new Size(127, 23);
		button_4.TabIndex = 0;
		button_4.Text = Class439.smethod_0(-435295578);
		button_4.UseVisualStyleBackColor = true;
		button_4.Click += button_4_Click;
		splitter_1.Dock = DockStyle.Bottom;
		splitter_1.Location = new Point(0, 670);
		splitter_1.Name = Class439.smethod_0(-435359892);
		splitter_1.Size = new Size(1112, 3);
		splitter_1.TabIndex = 10;
		splitter_1.TabStop = false;
		splitter_2.Dock = DockStyle.Top;
		splitter_2.Location = new Point(0, 0);
		splitter_2.Name = Class439.smethod_0(-435361842);
		splitter_2.Size = new Size(1112, 3);
		splitter_2.TabIndex = 8;
		splitter_2.TabStop = false;
		tabPage_2.Controls.Add(listBox_0);
		tabPage_2.Controls.Add(splitter_0);
		tabPage_2.Controls.Add(panel_0);
		tabPage_2.Location = new Point(4, 22);
		tabPage_2.Name = Class439.smethod_0(-435347365);
		tabPage_2.Padding = new Padding(3);
		tabPage_2.Size = new Size(1118, 679);
		tabPage_2.TabIndex = 2;
		tabPage_2.Text = Class439.smethod_0(-435347372);
		tabPage_2.UseVisualStyleBackColor = true;
		listBox_0.ContextMenuStrip = contextMenuStrip_2;
		listBox_0.Dock = DockStyle.Fill;
		listBox_0.FormattingEnabled = true;
		listBox_0.Location = new Point(3, 3);
		listBox_0.Name = Class439.smethod_0(-435347421);
		listBox_0.SelectionMode = SelectionMode.MultiExtended;
		listBox_0.Size = new Size(1112, 640);
		listBox_0.TabIndex = 5;
		contextMenuStrip_2.Items.AddRange(new ToolStripItem[3] { toolStripMenuItem_4, toolStripMenuItem_5, toolStripMenuItem_6 });
		contextMenuStrip_2.Name = Class439.smethod_0(-435347396);
		contextMenuStrip_2.Size = new Size(170, 70);
		toolStripMenuItem_4.Name = Class439.smethod_0(-435347452);
		toolStripMenuItem_4.Size = new Size(169, 22);
		toolStripMenuItem_4.Text = Class439.smethod_0(-435346440);
		toolStripMenuItem_4.Click += toolStripMenuItem_4_Click;
		toolStripMenuItem_5.Name = Class439.smethod_0(-435346496);
		toolStripMenuItem_5.Size = new Size(169, 22);
		toolStripMenuItem_5.Text = Class439.smethod_0(-435346502);
		toolStripMenuItem_5.Click += toolStripMenuItem_5_Click;
		toolStripMenuItem_6.Name = Class439.smethod_0(-435346547);
		toolStripMenuItem_6.Size = new Size(169, 22);
		toolStripMenuItem_6.Text = Class439.smethod_0(-435346591);
		toolStripMenuItem_6.Click += toolStripMenuItem_6_Click;
		splitter_0.Dock = DockStyle.Bottom;
		splitter_0.Location = new Point(3, 643);
		splitter_0.Name = Class439.smethod_0(-435346614);
		splitter_0.Size = new Size(1112, 3);
		splitter_0.TabIndex = 1;
		splitter_0.TabStop = false;
		panel_0.Controls.Add(textBox_1);
		panel_0.Controls.Add(label_10);
		panel_0.Dock = DockStyle.Bottom;
		panel_0.Location = new Point(3, 646);
		panel_0.Name = Class439.smethod_0(-435386940);
		panel_0.Size = new Size(1112, 30);
		panel_0.TabIndex = 0;
		textBox_1.Location = new Point(60, 5);
		textBox_1.Name = Class439.smethod_0(-435346598);
		textBox_1.Size = new Size(223, 20);
		textBox_1.TabIndex = 1;
		label_10.AutoSize = true;
		label_10.Location = new Point(10, 9);
		label_10.Name = Class439.smethod_0(-435346603);
		label_10.Size = new Size(41, 13);
		label_10.TabIndex = 0;
		label_10.Text = Class439.smethod_0(-435346651);
		timer_0.Interval = 500;
		timer_0.Tick += timer_0_Tick;
		panel_1.Controls.Add(checkBox_1);
		panel_1.Controls.Add(button_0);
		panel_1.Controls.Add(button_1);
		panel_1.Controls.Add(button_2);
		panel_1.Controls.Add(button_3);
		panel_1.Dock = DockStyle.Top;
		panel_1.Location = new Point(0, 0);
		panel_1.Name = Class439.smethod_0(-435341274);
		panel_1.Size = new Size(1126, 38);
		panel_1.TabIndex = 5;
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(384, 11);
		checkBox_1.Name = Class439.smethod_0(-435342536);
		checkBox_1.Size = new Size(110, 17);
		checkBox_1.TabIndex = 4;
		checkBox_1.Text = Class439.smethod_0(-435342584);
		checkBox_1.UseVisualStyleBackColor = true;
		checkBox_1.CheckedChanged += numericUpDown_17_ValueChanged;
		button_0.Location = new Point(300, 4);
		button_0.Name = Class439.smethod_0(-435342576);
		button_0.Size = new Size(75, 28);
		button_0.TabIndex = 3;
		button_0.Text = Class439.smethod_0(-435342618);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(219, 4);
		button_1.Name = Class439.smethod_0(-435342602);
		button_1.Size = new Size(75, 28);
		button_1.TabIndex = 2;
		button_1.Text = Class439.smethod_0(-435385976);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		button_2.ImageAlign = ContentAlignment.MiddleLeft;
		button_2.Location = new Point(136, 4);
		button_2.Name = Class439.smethod_0(-435359968);
		button_2.Size = new Size(77, 28);
		button_2.TabIndex = 1;
		button_2.Text = Class439.smethod_0(-435342652);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		button_3.Enabled = false;
		button_3.ImageAlign = ContentAlignment.BottomLeft;
		button_3.Location = new Point(4, 4);
		button_3.Margin = new Padding(3, 0, 3, 0);
		button_3.Name = Class439.smethod_0(-435342711);
		button_3.Size = new Size(126, 28);
		button_3.TabIndex = 0;
		button_3.Text = Class439.smethod_0(-435355575);
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		contextMenuStrip_1.Name = Class439.smethod_0(-435295564);
		contextMenuStrip_1.Size = new Size(61, 4);
		numericUpDown_17.Location = new Point(290, 76);
		numericUpDown_17.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_17.Name = Class439.smethod_0(-435295600);
		numericUpDown_17.Size = new Size(48, 20);
		numericUpDown_17.TabIndex = 98;
		numericUpDown_17.ValueChanged += numericUpDown_17_ValueChanged;
		label_41.AutoSize = true;
		label_41.Location = new Point(227, 78);
		label_41.Name = Class439.smethod_0(-435411506);
		label_41.Size = new Size(62, 13);
		label_41.TabIndex = 97;
		label_41.Text = Class439.smethod_0(-435295621);
		label_40.AutoSize = true;
		label_40.Location = new Point(344, 79);
		label_40.Name = Class439.smethod_0(-435387401);
		label_40.Size = new Size(24, 13);
		label_40.TabIndex = 99;
		label_40.Text = Class439.smethod_0(-435349662);
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(1126, 743);
		base.Controls.Add(tabControl_0);
		base.Controls.Add(panel_1);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435295666);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435295666);
		tabPage_0.ResumeLayout(performLayout: false);
		tabPage_0.PerformLayout();
		groupBox_8.ResumeLayout(performLayout: false);
		groupBox_8.PerformLayout();
		groupBox_7.ResumeLayout(performLayout: false);
		groupBox_7.PerformLayout();
		groupBox_6.ResumeLayout(performLayout: false);
		groupBox_6.PerformLayout();
		groupBox_4.ResumeLayout(performLayout: false);
		groupBox_4.PerformLayout();
		((ISupportInitialize)numericUpDown_2).EndInit();
		((ISupportInitialize)numericUpDown_3).EndInit();
		((ISupportInitialize)numericUpDown_4).EndInit();
		((ISupportInitialize)numericUpDown_5).EndInit();
		groupBox_5.ResumeLayout(performLayout: false);
		groupBox_5.PerformLayout();
		((ISupportInitialize)numericUpDown_6).EndInit();
		((ISupportInitialize)numericUpDown_7).EndInit();
		((ISupportInitialize)numericUpDown_8).EndInit();
		((ISupportInitialize)numericUpDown_9).EndInit();
		groupBox_3.ResumeLayout(performLayout: false);
		groupBox_3.PerformLayout();
		((ISupportInitialize)numericUpDown_10).EndInit();
		((ISupportInitialize)numericUpDown_11).EndInit();
		((ISupportInitialize)numericUpDown_12).EndInit();
		((ISupportInitialize)numericUpDown_13).EndInit();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		((ISupportInitialize)numericUpDown_16).EndInit();
		((ISupportInitialize)numericUpDown_15).EndInit();
		((ISupportInitialize)numericUpDown_14).EndInit();
		((ISupportInitialize)numericUpDown_0).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		tabControl_0.ResumeLayout(performLayout: false);
		tabPage_1.ResumeLayout(performLayout: false);
		panel_2.ResumeLayout(performLayout: false);
		panel_4.ResumeLayout(performLayout: false);
		tabControl_1.ResumeLayout(performLayout: false);
		tabPage_3.ResumeLayout(performLayout: false);
		panel_5.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_1).EndInit();
		contextMenuStrip_3.ResumeLayout(performLayout: false);
		tabPage_4.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_2).EndInit();
		((ISupportInitialize)dataGridView_0).EndInit();
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		panel_3.ResumeLayout(performLayout: false);
		tabPage_2.ResumeLayout(performLayout: false);
		contextMenuStrip_2.ResumeLayout(performLayout: false);
		panel_0.ResumeLayout(performLayout: false);
		panel_0.PerformLayout();
		panel_1.ResumeLayout(performLayout: false);
		panel_1.PerformLayout();
		((ISupportInitialize)numericUpDown_17).EndInit();
		ResumeLayout(performLayout: false);
	}

	private void method_5()
	{
		GClass30.smethod_12(triangularStrategy_0.label, triangularStrategy_0.ActivityLog, string.Empty, bool_0: true);
	}

	private void method_6()
	{
		triangularStrategy_0.CloseAllPositions();
	}

	private void method_7()
	{
		GClass30.smethod_12(triangularStrategy_0.label, triangularStrategy_0.ActivityLog, string.Empty, bool_0: true);
	}
}
