using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAAS.Strategies;
using DAAS.Strategies.BrightTrio;
using FXCommonObjects;

public sealed class GForm51 : Form
{
	private sealed class Class550
	{
		public string string_0;

		internal bool method_0(BrightTrioInstrument brightTrioInstrument_0)
		{
			return brightTrioInstrument_0.Comment == string_0;
		}
	}

	private sealed class Class551
	{
		public GForm51 gform51_0;

		public int int_0;

		internal void method_0()
		{
			gform51_0.brightTrioStrategy_0.CheckForCloseAll(gform51_0.brightTrioStrategy_0.lstInstruments[int_0]);
		}
	}

	[Serializable]
	private sealed class Class552
	{
		public static readonly Class552 class552_0 = new Class552();

		public static WebBrowserNavigatingEventHandler webBrowserNavigatingEventHandler_0;

		internal void method_0(object sender, WebBrowserNavigatingEventArgs e)
		{
			e.Cancel = true;
			Process.Start(e.Url.AbsoluteUri);
		}
	}

	private sealed class Class553
	{
		public GForm51 gform51_0;

		public int int_0;

		internal void method_0()
		{
			gform51_0.brightTrioStrategy_0.OpenInitialLock(gform51_0.brightTrioStrategy_0.lstInstruments[int_0]);
		}
	}

	private sealed class Class554
	{
		public List<FXOrder> list_0;

		public int int_0;

		public Func<BrightTrioInstrument, bool> func_0;

		internal bool method_0(BrightTrioInstrument brightTrioInstrument_0)
		{
			return brightTrioInstrument_0.Comment == list_0[int_0].Comment;
		}
	}

	private BrightTrioStrategy brightTrioStrategy_0;

	private bool bool_0;

	private List<FXSession> list_0;

	private BindingSource bindingSource_0;

	private BindingSource bindingSource_1;

	private BindingSource bindingSource_2;

	private BindingSource bindingSource_3;

	private bool bool_1;

	private string string_0;

	private GClass57 gclass57_0;

	private IContainer icontainer_0;

	private Panel panel_0;

	private CheckBox checkBox_0;

	private Button button_0;

	private Button button_1;

	private Button button_2;

	private Button button_3;

	private TabControl tabControl_0;

	private TabPage tabPage_0;

	private Panel panel_1;

	private Splitter splitter_0;

	private Splitter splitter_1;

	private Panel panel_2;

	private TabControl tabControl_1;

	private TabPage tabPage_1;

	private Panel panel_3;

	private Splitter splitter_2;

	private Panel panel_4;

	private Label label_0;

	private Label label_1;

	private TabPage tabPage_2;

	private Splitter splitter_3;

	private Panel panel_5;

	private Label label_2;

	private Label label_3;

	public DataGridView dataGridView_0;

	private TabPage tabPage_3;

	public ListBox listBox_0;

	private Splitter splitter_4;

	private Panel panel_6;

	private TextBox textBox_0;

	private Label label_4;

	private TabPage tabPage_4;

	private WebBrowser webBrowser_0;

	private GroupBox groupBox_0;

	private GroupBox groupBox_1;

	private Label label_5;

	private Label label_6;

	private NumericUpDown numericUpDown_0;

	private Label label_7;

	private NumericUpDown numericUpDown_1;

	private Label label_8;

	private CheckBox checkBox_1;

	private CheckBox checkBox_2;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private ComboBox comboBox_0;

	private CheckBox checkBox_5;

	private ComboBox comboBox_1;

	private GroupBox groupBox_2;

	private TextBox textBox_1;

	private Label label_9;

	private RichTextBox richTextBox_0;

	private ComboBox comboBox_2;

	private Label label_10;

	private GroupBox groupBox_3;

	private NumericUpDown numericUpDown_2;

	private Label label_11;

	private GroupBox groupBox_4;

	private GroupBox groupBox_5;

	private Label label_12;

	private Label label_13;

	private NumericUpDown numericUpDown_3;

	private Label label_14;

	private NumericUpDown numericUpDown_4;

	private Label label_15;

	private CheckBox checkBox_6;

	private CheckBox checkBox_7;

	private CheckBox checkBox_8;

	private CheckBox checkBox_9;

	private ComboBox comboBox_3;

	private CheckBox checkBox_10;

	private ComboBox comboBox_4;

	private GroupBox groupBox_6;

	private TextBox textBox_2;

	private Label label_16;

	private RichTextBox richTextBox_1;

	private ComboBox comboBox_5;

	private Label label_17;

	private GroupBox groupBox_7;

	private NumericUpDown numericUpDown_5;

	private Label label_18;

	private GroupBox groupBox_8;

	private CheckBox checkBox_11;

	private NumericUpDown numericUpDown_6;

	private Label label_19;

	private NumericUpDown numericUpDown_7;

	private Label label_20;

	private NumericUpDown numericUpDown_8;

	private Label label_21;

	private Label label_22;

	private Label label_23;

	private GroupBox groupBox_9;

	private RadioButton radioButton_0;

	private RadioButton radioButton_1;

	private GroupBox groupBox_10;

	private CheckBox checkBox_12;

	private CheckBox checkBox_13;

	private ComboBox comboBox_6;

	private Label label_24;

	private NumericUpDown numericUpDown_9;

	private NumericUpDown numericUpDown_10;

	private Label label_25;

	private CheckBox checkBox_14;

	private GroupBox groupBox_11;

	public DateTimePicker dateTimePicker_0;

	private Label label_26;

	private CheckBox checkBox_15;

	private CheckBox checkBox_16;

	private CheckBox checkBox_17;

	private CheckBox checkBox_18;

	private CheckBox checkBox_19;

	private CheckBox checkBox_20;

	private CheckBox checkBox_21;

	private NumericUpDown numericUpDown_11;

	private Label label_27;

	private GroupBox groupBox_12;

	private Label label_28;

	private NumericUpDown numericUpDown_12;

	private Label label_29;

	private NumericUpDown numericUpDown_13;

	private Label label_30;

	private NumericUpDown numericUpDown_14;

	private Label label_31;

	private Label label_32;

	private Label label_33;

	private TextBox textBox_3;

	private Label label_34;

	private ComboBox comboBox_7;

	private Label label_35;

	private GroupBox groupBox_13;

	private NumericUpDown numericUpDown_15;

	private Label label_36;

	private CheckBox checkBox_22;

	private NumericUpDown numericUpDown_16;

	private Label label_37;

	private NumericUpDown numericUpDown_17;

	private Label label_38;

	public DateTimePicker dateTimePicker_1;

	public DateTimePicker dateTimePicker_2;

	private Label label_39;

	private Label label_40;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

	private ContextMenuStrip contextMenuStrip_1;

	private ToolStripMenuItem toolStripMenuItem_1;

	private ToolStripMenuItem toolStripMenuItem_2;

	private ToolStripMenuItem toolStripMenuItem_3;

	private ToolStripMenuItem toolStripMenuItem_4;

	private ToolStripMenuItem toolStripMenuItem_5;

	private ToolStripMenuItem toolStripMenuItem_6;

	private ToolStripMenuItem toolStripMenuItem_7;

	private ToolStripMenuItem toolStripMenuItem_8;

	private ToolStripMenuItem toolStripMenuItem_9;

	private ToolStripMenuItem toolStripMenuItem_10;

	private ToolStripMenuItem toolStripMenuItem_11;

	private ToolStripMenuItem toolStripMenuItem_12;

	private ContextMenuStrip contextMenuStrip_2;

	private ToolStripMenuItem toolStripMenuItem_13;

	private ToolStripMenuItem toolStripMenuItem_14;

	private ToolStripMenuItem toolStripMenuItem_15;

	private System.Windows.Forms.Timer timer_0;

	private ImageList imageList_0;

	private GroupBox groupBox_14;

	private GroupBox groupBox_15;

	private Label label_41;

	private Label label_42;

	private NumericUpDown numericUpDown_18;

	private Label label_43;

	private NumericUpDown numericUpDown_19;

	private Label label_44;

	private CheckBox checkBox_23;

	private CheckBox checkBox_24;

	private CheckBox checkBox_25;

	private CheckBox checkBox_26;

	private ComboBox comboBox_8;

	private CheckBox checkBox_27;

	private ComboBox comboBox_9;

	private GroupBox groupBox_16;

	private TextBox textBox_4;

	private Label label_45;

	private RichTextBox richTextBox_2;

	private ComboBox comboBox_10;

	private Label label_46;

	private GroupBox groupBox_17;

	private NumericUpDown numericUpDown_20;

	private Label label_47;

	public DataGridView dataGridView_1;

	public DataGridView dataGridView_2;

	public DataGridView dataGridView_3;

	private Button button_4;

	private Label label_48;

	private Label label_49;

	private Button button_5;

	public DataGridView dataGridView_4;

	public DataGridView dataGridView_5;

	public DataGridView dataGridView_6;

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

	private DataGridViewButtonColumn dataGridViewButtonColumn_0;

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

	private DataGridViewButtonColumn dataGridViewButtonColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_24;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_25;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_26;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_27;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_28;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_29;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_30;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_31;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_32;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_33;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_34;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_35;

	private DataGridViewButtonColumn dataGridViewButtonColumn_2;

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

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_46;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_47;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_48;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_49;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_50;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_51;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_52;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_53;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_54;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_55;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_56;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_57;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_58;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_59;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_60;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_61;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_62;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_63;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_64;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_65;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_66;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_67;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_68;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_69;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_70;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_71;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_72;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_73;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_74;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_75;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_76;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_77;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_78;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_79;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_80;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_81;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_1;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_82;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_83;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_84;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_85;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_86;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_87;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_88;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_89;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_90;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_91;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_92;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_93;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_94;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_95;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_96;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_97;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_3;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_4;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_98;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_99;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_100;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_101;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_102;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_103;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_104;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_105;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_106;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_107;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_108;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_109;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_110;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_111;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_112;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_113;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_114;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_115;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_116;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_117;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_118;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_119;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_120;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_121;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_122;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_123;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_124;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_125;

	private GroupBox groupBox_18;

	private Label label_50;

	private CheckBox checkBox_28;

	private NumericUpDown numericUpDown_21;

	private CheckBox checkBox_29;

	private NumericUpDown numericUpDown_22;

	private Label label_51;

	private NumericUpDown numericUpDown_23;

	private Label label_52;

	public GForm51(BrightTrioStrategy brightTrioStrategy_1, string string_1, List<FXSession> list_1, GClass57 gclass57_1)
	{
		list_0 = list_1;
		brightTrioStrategy_0 = brightTrioStrategy_1;
		string_0 = string_1;
		method_7();
		dataGridView_0.CellValueChanged -= dataGridView_0_CellValueChanged;
		gclass57_0 = gclass57_1;
		method_0();
		Text = Class439.smethod_0(-435355327) + brightTrioStrategy_1.label;
		GClass30.smethod_10(dataGridView_0);
		GClass30.smethod_10(dataGridView_3);
		GClass30.smethod_10(dataGridView_2);
		GClass30.smethod_10(dataGridView_1);
		GClass30.smethod_10(dataGridView_6);
		GClass30.smethod_10(dataGridView_5);
		GClass30.smethod_10(dataGridView_4);
		DataGridViewComboBoxColumn obj = dataGridView_0.Columns[dataGridViewComboBoxColumn_1.DisplayIndex] as DataGridViewComboBoxColumn;
		obj.Items.Add(Class439.smethod_0(-435408758));
		obj.Items.Add(Class439.smethod_0(-435416498));
		obj.Items.Add(Class439.smethod_0(-435416458));
		obj.Items.Add(Class439.smethod_0(-435416506));
		obj.Items.Add(Class439.smethod_0(-435390404));
		obj.Items.Add(Class439.smethod_0(-435416490));
		bindingSource_0 = new BindingSource();
		bindingSource_1 = new BindingSource();
		bindingSource_2 = new BindingSource();
		bindingSource_3 = new BindingSource();
		bindingSource_0.DataSource = list_1;
		bindingSource_1.DataSource = list_1;
		bindingSource_2.DataSource = list_1;
		bindingSource_3.DataSource = list_1;
		comboBox_7.DataSource = bindingSource_0;
		comboBox_5.DataSource = bindingSource_1;
		comboBox_2.DataSource = bindingSource_2;
		comboBox_10.DataSource = bindingSource_3;
		comboBox_7.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_7.ValueMember = Class439.smethod_0(-435369967);
		comboBox_5.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_5.ValueMember = Class439.smethod_0(-435369967);
		comboBox_2.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_2.ValueMember = Class439.smethod_0(-435369967);
		comboBox_10.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_10.ValueMember = Class439.smethod_0(-435369967);
		if (string_0[14] == '0')
		{
			dataGridViewTextBoxColumn_78.Visible = false;
		}
		if (brightTrioStrategy_0 != null)
		{
			checkBox_0.Checked = brightTrioStrategy_0.autorun;
			Text = brightTrioStrategy_0.type.ToString() + Class439.smethod_0(-435368985) + gclass57_0.method_3(Class439.smethod_0(-435358168)) + Class439.smethod_0(-435406247) + brightTrioStrategy_0.label + Class439.smethod_0(-435388342) + gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435406247) + brightTrioStrategy_0.connectionsInfo();
			label_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368973)) + Class439.smethod_0(-435356964) + brightTrioStrategy_0.SlowSessionName1;
			label_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368973)) + Class439.smethod_0(-435356964) + brightTrioStrategy_0.SlowSessionName2;
			label_48.Text = gclass57_0.method_3(Class439.smethod_0(-435368973)) + Class439.smethod_0(-435356964) + brightTrioStrategy_0.SlowSessionName3;
			label_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369015)) + Class439.smethod_0(-435356964) + brightTrioStrategy_0.SlowSessionName1;
			label_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369015)) + Class439.smethod_0(-435356964) + brightTrioStrategy_0.SlowSessionName2;
			label_49.Text = gclass57_0.method_3(Class439.smethod_0(-435369015)) + Class439.smethod_0(-435356964) + brightTrioStrategy_0.SlowSessionName3;
			button_0.Enabled = brightTrioStrategy_0.status == StrategyStatus.Stopped;
			button_1.Enabled = brightTrioStrategy_0.status == StrategyStatus.Running;
			toolStripMenuItem_6.Enabled = brightTrioStrategy_0.status == StrategyStatus.Running;
			if (brightTrioStrategy_0.status == StrategyStatus.Running)
			{
				tabPage_4.smethod_0(bool_0: true);
			}
			comboBox_7.SelectedItem = brightTrioStrategy_0.FastSession;
			comboBox_5.SelectedItem = brightTrioStrategy_0.SlowSession1;
			comboBox_2.SelectedItem = brightTrioStrategy_0.SlowSession2;
			comboBox_10.SelectedItem = brightTrioStrategy_0.SlowSession3;
			textBox_3.Text = brightTrioStrategy_0.label;
			textBox_2.Text = brightTrioStrategy_0.suffix1;
			richTextBox_1.Text = brightTrioStrategy_0.Mapping1.Replace(';', '\n');
			textBox_1.Text = brightTrioStrategy_0.suffix2;
			richTextBox_0.Text = brightTrioStrategy_0.Mapping2.Replace(';', '\n');
			textBox_4.Text = brightTrioStrategy_0.suffix3;
			richTextBox_2.Text = brightTrioStrategy_0.Mapping3.Replace(';', '\n');
			dateTimePicker_2.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, brightTrioStrategy_0.TimeToStartTrade.Hours, brightTrioStrategy_0.TimeToStartTrade.Minutes, brightTrioStrategy_0.TimeToStartTrade.Seconds);
			dateTimePicker_1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, brightTrioStrategy_0.TimeToStopTrade.Hours, brightTrioStrategy_0.TimeToStopTrade.Minutes, brightTrioStrategy_0.TimeToStopTrade.Seconds);
			numericUpDown_17.Value = brightTrioStrategy_0.MinOrdLifetime;
			numericUpDown_16.Value = brightTrioStrategy_0.TradePause;
			checkBox_22.Checked = brightTrioStrategy_0.ReverseTrading;
			numericUpDown_8.Value = brightTrioStrategy_0.OffsetCalcPeriod;
			numericUpDown_7.Value = brightTrioStrategy_0.OffsetCalcInterval;
			numericUpDown_6.Value = brightTrioStrategy_0.OffsetCalcMinticks;
			checkBox_11.Checked = brightTrioStrategy_0.VerboseOffsetToLog;
			numericUpDown_5.Value = brightTrioStrategy_0.MaxLockAttempts1;
			numericUpDown_2.Value = brightTrioStrategy_0.MaxLockAttempts2;
			numericUpDown_20.Value = brightTrioStrategy_0.MaxLockAttempts3;
			checkBox_14.Checked = brightTrioStrategy_0.UseNewsFilter;
			radioButton_0.Checked = brightTrioStrategy_0.NewsAction == 1;
			radioButton_1.Checked = brightTrioStrategy_0.NewsAction == 0;
			checkBox_10.Checked = brightTrioStrategy_0.OpenWithLimitOrders1;
			checkBox_9.Checked = brightTrioStrategy_0.CloseWithLimitOrders1;
			comboBox_4.Text = brightTrioStrategy_0.LimitOrdersTypeOpen1;
			comboBox_3.Text = brightTrioStrategy_0.LimitOrdersTypeClose1;
			checkBox_5.Checked = brightTrioStrategy_0.OpenWithLimitOrders2;
			checkBox_4.Checked = brightTrioStrategy_0.CloseWithLimitOrders2;
			comboBox_1.Text = brightTrioStrategy_0.LimitOrdersTypeOpen2;
			comboBox_0.Text = brightTrioStrategy_0.LimitOrdersTypeClose2;
			checkBox_27.Checked = brightTrioStrategy_0.OpenWithLimitOrders3;
			checkBox_26.Checked = brightTrioStrategy_0.CloseWithLimitOrders3;
			comboBox_9.Text = brightTrioStrategy_0.LimitOrdersTypeOpen3;
			comboBox_8.Text = brightTrioStrategy_0.LimitOrdersTypeClose3;
			checkBox_7.Checked = brightTrioStrategy_0.AllowOpenOnArb1;
			checkBox_2.Checked = brightTrioStrategy_0.AllowOpenOnArb2;
			checkBox_24.Checked = brightTrioStrategy_0.AllowOpenOnArb3;
			checkBox_6.Checked = brightTrioStrategy_0.AllowCloseOnArb1;
			checkBox_1.Checked = brightTrioStrategy_0.AllowCloseOnArb2;
			checkBox_23.Checked = brightTrioStrategy_0.AllowCloseOnArb3;
			checkBox_8.Checked = brightTrioStrategy_0.CloseWithSL1;
			checkBox_3.Checked = brightTrioStrategy_0.CloseWithSL2;
			checkBox_25.Checked = brightTrioStrategy_0.CloseWithSL3;
			checkBox_12.Checked = brightTrioStrategy_0.EnableEquityControl;
			bool_0 = brightTrioStrategy_0.EnableEquityControl;
			if (brightTrioStrategy_0.MaxEquityLossPercent > 0)
			{
				numericUpDown_9.Value = brightTrioStrategy_0.MaxEquityLossPercent;
				comboBox_6.Text = Class439.smethod_0(-435369017);
			}
			else if (brightTrioStrategy_0.MaxEquityLossValue > 0)
			{
				numericUpDown_9.Value = brightTrioStrategy_0.MaxEquityLossValue;
				comboBox_6.Text = Class439.smethod_0(-435368993);
			}
			numericUpDown_10.Value = brightTrioStrategy_0.EquityLowBarrrier;
			checkBox_21.Checked = brightTrioStrategy_0.ReopenLock;
			numericUpDown_11.Value = brightTrioStrategy_0.ReopenDelay;
			checkBox_20.Checked = brightTrioStrategy_0.CloseOnMonday;
			checkBox_19.Checked = brightTrioStrategy_0.CloseOnTuesday;
			checkBox_18.Checked = brightTrioStrategy_0.CloseOnWednesday;
			checkBox_17.Checked = brightTrioStrategy_0.CloseOnThursday;
			checkBox_16.Checked = brightTrioStrategy_0.CloseOnFriday;
			checkBox_15.Checked = brightTrioStrategy_0.CloseOnSaturday;
			dateTimePicker_0.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, brightTrioStrategy_0.CloseTime.Hours, brightTrioStrategy_0.CloseTime.Minutes, brightTrioStrategy_0.CloseTime.Seconds);
			numericUpDown_12.Value = brightTrioStrategy_0.PauseBtwArbOrders;
			numericUpDown_13.Value = brightTrioStrategy_0.PauseBtwOpenLocks;
			numericUpDown_14.Value = brightTrioStrategy_0.PauseBtwCloseLocks;
			checkBox_13.Checked = brightTrioStrategy_0.CheckSpreads;
			numericUpDown_15.Value = brightTrioStrategy_0.HardSLFactor;
			numericUpDown_4.Value = brightTrioStrategy_0.MaxDelay1;
			numericUpDown_1.Value = brightTrioStrategy_0.MaxDelay2;
			numericUpDown_19.Value = brightTrioStrategy_0.MaxDelay2;
			numericUpDown_3.Value = brightTrioStrategy_0.TPDelay1;
			numericUpDown_0.Value = brightTrioStrategy_0.TPDelay2;
			numericUpDown_18.Value = brightTrioStrategy_0.TPDelay2;
			checkBox_28.Checked = brightTrioStrategy_0.sendExecutionTimeAlerts;
			numericUpDown_21.Value = brightTrioStrategy_0.maxExecutionTime;
			numericUpDown_23.Value = brightTrioStrategy_0.randomTimeCorrectionFrom;
			numericUpDown_22.Value = brightTrioStrategy_0.randomTimeCorrectionTo;
			checkBox_29.Checked = brightTrioStrategy_0.randomTimeCorrection;
			button_2.Text = ((brightTrioStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
			if (brightTrioStrategy_0.label != string.Empty)
			{
				GClass30.smethod_4(global::MainForm.string_3 + Class439.smethod_0(-435369029) + brightTrioStrategy_0.label, dataGridView_0);
				GClass30.smethod_5(global::MainForm.string_3 + Class439.smethod_0(-435369029) + brightTrioStrategy_0.label, dataGridView_0);
			}
			for (int i = 0; i < brightTrioStrategy_0.lstInstruments.Count; i++)
			{
				if (!dataGridViewComboBoxColumn_0.Items.Contains(brightTrioStrategy_0.lstInstruments[i].Name))
				{
					dataGridViewComboBoxColumn_0.Items.Add(brightTrioStrategy_0.lstInstruments[i].Name);
				}
			}
			foreach (BrightTrioInstrument lstInstrument in brightTrioStrategy_0.lstInstruments)
			{
				method_2(lstInstrument);
			}
			GClass30.smethod_9(dataGridView_3);
			GClass30.smethod_9(dataGridView_6);
			GClass30.smethod_9(dataGridView_2);
			GClass30.smethod_9(dataGridView_5);
			GClass30.smethod_9(dataGridView_1);
			GClass30.smethod_9(dataGridView_4);
			GClass30.smethod_9(dataGridView_0);
			try
			{
				for (int j = 0; j < brightTrioStrategy_0.lstOpenedOrders1.Count; j++)
				{
					FXOrder fxorder_ = brightTrioStrategy_0.lstOpenedOrders1[j];
					DataGridViewRowCollection rows = dataGridView_3.Rows;
					object[] values = fxorder_.smethod_0();
					rows.Add(values);
				}
				for (int k = 0; k < brightTrioStrategy_0.lstOpenedOrders2.Count; k++)
				{
					FXOrder fxorder_2 = brightTrioStrategy_0.lstOpenedOrders2[k];
					DataGridViewRowCollection rows2 = dataGridView_2.Rows;
					object[] values = fxorder_2.smethod_0();
					rows2.Add(values);
				}
			}
			catch (Exception)
			{
			}
			if (brightTrioStrategy_0.SlowSessionName1 == string.Empty || brightTrioStrategy_0.SlowSessionName2 == string.Empty)
			{
				tabControl_0.SelectedTab = tabPage_4;
			}
		}
		GClass30.smethod_6(toolStripMenuItem_1, dataGridView_0);
		if (string_0[14] == '0')
		{
			toolStripMenuItem_1.DropDownItems.RemoveAt(dataGridViewTextBoxColumn_78.DisplayIndex);
		}
		foreach (ToolStripMenuItem dropDownItem in toolStripMenuItem_1.DropDownItems)
		{
			dropDownItem.Click += method_1;
		}
		GClass30.smethod_8(toolStripMenuItem_1, dataGridView_0);
		button_4_Click(null, EventArgs.Empty);
		button_5_Click(null, EventArgs.Empty);
		timer_0.Enabled = true;
		GClass17.smethod_1(button_3);
		button_3.Enabled = false;
		webBrowser_0.Navigating += Class552.class552_0.method_0;
		dataGridView_0.CellValueChanged += dataGridView_0_CellValueChanged;
	}

	private void method_0()
	{
		groupBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369079)) + Class439.smethod_0(-435369081);
		groupBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369079)) + Class439.smethod_0(-435369060);
		groupBox_14.Text = gclass57_0.method_3(Class439.smethod_0(-435369079)) + Class439.smethod_0(-435355336);
		checkBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369117));
		checkBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369117));
		checkBox_24.Text = gclass57_0.method_3(Class439.smethod_0(-435369117));
		checkBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435355343));
		checkBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435355343));
		checkBox_23.Text = gclass57_0.method_3(Class439.smethod_0(-435355343));
		checkBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435369095));
		checkBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369095));
		checkBox_25.Text = gclass57_0.method_3(Class439.smethod_0(-435369095));
		label_15.Text = gclass57_0.method_3(Class439.smethod_0(-435369097));
		label_8.Text = gclass57_0.method_3(Class439.smethod_0(-435369097));
		label_44.Text = gclass57_0.method_3(Class439.smethod_0(-435369097));
		label_14.Text = gclass57_0.method_3(Class439.smethod_0(-435369139));
		label_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369139));
		label_43.Text = gclass57_0.method_3(Class439.smethod_0(-435369139));
		checkBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369125));
		button_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369135));
		button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369169));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369179));
		tabPage_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369165));
		tabPage_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369207));
		tabPage_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369209));
		label_34.Text = gclass57_0.method_3(Class439.smethod_0(-435358168));
		label_35.Text = gclass57_0.method_3(Class439.smethod_0(-435369187));
		label_17.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435369081);
		label_10.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435369060);
		label_46.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435355336);
		groupBox_13.Text = gclass57_0.method_3(Class439.smethod_0(-435369247));
		label_40.Text = gclass57_0.method_3(Class439.smethod_0(-435369217));
		label_39.Text = gclass57_0.method_3(Class439.smethod_0(-435369227));
		label_38.Text = gclass57_0.method_3(Class439.smethod_0(-435369277));
		label_37.Text = gclass57_0.method_3(Class439.smethod_0(-435369255));
		groupBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435369257));
		label_23.Text = gclass57_0.method_3(Class439.smethod_0(-435369299));
		label_20.Text = gclass57_0.method_3(Class439.smethod_0(-435369285));
		label_22.Text = gclass57_0.method_3(Class439.smethod_0(-435369295));
		label_19.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_21.Text = gclass57_0.method_3(Class439.smethod_0(-435369340));
		checkBox_11.Text = gclass57_0.method_3(Class439.smethod_0(-435366340));
		groupBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369326));
		label_16.Text = gclass57_0.method_3(Class439.smethod_0(-435369368));
		groupBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369326));
		label_9.Text = gclass57_0.method_3(Class439.smethod_0(-435369368));
		groupBox_16.Text = gclass57_0.method_3(Class439.smethod_0(-435369326));
		label_45.Text = gclass57_0.method_3(Class439.smethod_0(-435369368));
		groupBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369370));
		label_18.Text = gclass57_0.method_3(Class439.smethod_0(-435369348));
		groupBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369370));
		label_11.Text = gclass57_0.method_3(Class439.smethod_0(-435369348));
		groupBox_17.Text = gclass57_0.method_3(Class439.smethod_0(-435369370));
		label_47.Text = gclass57_0.method_3(Class439.smethod_0(-435369348));
		groupBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369398));
		checkBox_10.Text = gclass57_0.method_3(Class439.smethod_0(-435369408));
		checkBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435369378));
		groupBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369398));
		checkBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369408));
		checkBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369378));
		groupBox_15.Text = gclass57_0.method_3(Class439.smethod_0(-435369398));
		checkBox_27.Text = gclass57_0.method_3(Class439.smethod_0(-435369408));
		checkBox_26.Text = gclass57_0.method_3(Class439.smethod_0(-435369378));
		groupBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435369388));
		groupBox_11.Text = gclass57_0.method_3(Class439.smethod_0(-435369438));
		checkBox_20.Text = gclass57_0.method_3(Class439.smethod_0(-435369416));
		checkBox_19.Text = gclass57_0.method_3(Class439.smethod_0(-435369418));
		checkBox_18.Text = gclass57_0.method_3(Class439.smethod_0(-435369460));
		checkBox_17.Text = gclass57_0.method_3(Class439.smethod_0(-435369446));
		checkBox_16.Text = gclass57_0.method_3(Class439.smethod_0(-435369456));
		checkBox_15.Text = gclass57_0.method_3(Class439.smethod_0(-435368466));
		label_26.Text = gclass57_0.method_3(Class439.smethod_0(-435368476));
		groupBox_12.Text = gclass57_0.method_3(Class439.smethod_0(-435368462));
		label_33.Text = gclass57_0.method_3(Class439.smethod_0(-435368504));
		label_32.Text = gclass57_0.method_3(Class439.smethod_0(-435368506));
		label_31.Text = gclass57_0.method_3(Class439.smethod_0(-435368484));
		label_30.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_29.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_28.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		checkBox_21.Text = gclass57_0.method_3(Class439.smethod_0(-435368534));
		label_27.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		groupBox_10.Text = gclass57_0.method_3(Class439.smethod_0(-435368544));
		checkBox_12.Text = gclass57_0.method_3(Class439.smethod_0(-435368514));
		label_24.Text = gclass57_0.method_3(Class439.smethod_0(-435368524));
		label_25.Text = gclass57_0.method_3(Class439.smethod_0(-435368574));
		checkBox_13.Text = gclass57_0.method_3(Class439.smethod_0(-435368574));
		checkBox_14.Text = gclass57_0.method_3(Class439.smethod_0(-435368552));
		radioButton_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368554));
		radioButton_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368596));
		label_36.Text = gclass57_0.method_3(Class439.smethod_0(-435368582));
		tabPage_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368592));
		tabPage_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368626));
		label_4.Text = gclass57_0.method_3(Class439.smethod_0(-435368636));
		dataGridViewCheckBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368514));
		dataGridViewComboBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368622));
		dataGridViewTextBoxColumn_79.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355377)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_80.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355377)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_81.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355377)) + Class439.smethod_0(-435355336);
		dataGridViewComboBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368661));
		dataGridViewCheckBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355387));
		dataGridViewTextBoxColumn_88.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355373));
		dataGridViewTextBoxColumn_89.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355415));
		dataGridViewTextBoxColumn_90.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355417));
		dataGridViewComboBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355395));
		dataGridViewTextBoxColumn_91.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355445));
		dataGridViewTextBoxColumn_92.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368671)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_93.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368671)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_94.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368671)) + Class439.smethod_0(-435355336);
		dataGridViewTextBoxColumn_95.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368641)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_96.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368641)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_97.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368641)) + Class439.smethod_0(-435355336);
		dataGridViewComboBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368651));
		dataGridViewComboBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435398831));
		dataGridViewCheckBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368701));
		dataGridViewTextBoxColumn_98.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368679)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_99.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368679)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_100.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368679)) + Class439.smethod_0(-435355336);
		dataGridViewTextBoxColumn_101.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368681)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_102.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368681)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_103.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368681)) + Class439.smethod_0(-435355336);
		dataGridViewTextBoxColumn_104.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368723));
		dataGridViewTextBoxColumn_105.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368709));
		dataGridViewTextBoxColumn_106.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368719)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_107.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368719)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_108.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368719)) + Class439.smethod_0(-435355336);
		dataGridViewTextBoxColumn_109.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368753)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_110.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368753)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_111.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368753)) + Class439.smethod_0(-435355336);
		dataGridViewCheckBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368763));
		dataGridViewTextBoxColumn_112.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_113.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368791));
		dataGridViewTextBoxColumn_114.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355455));
		dataGridViewTextBoxColumn_115.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355425));
		dataGridViewTextBoxColumn_116.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368793)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_117.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368793)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_118.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368793)) + Class439.smethod_0(-435355336);
		dataGridViewTextBoxColumn_119.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368771)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_120.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368771)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_121.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368771)) + Class439.smethod_0(-435355336);
		dataGridViewTextBoxColumn_122.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368821)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_123.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368821)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_124.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368821)) + Class439.smethod_0(-435355336);
		dataGridViewTextBoxColumn_125.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368831));
		dataGridViewTextBoxColumn_24.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_25.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_26.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_27.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_28.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_29.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_30.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_33.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_34.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_35.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_12.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_13.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_14.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_15.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_16.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_17.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_18.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_21.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_22.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_23.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_5.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_6.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_9.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_10.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_11.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_64.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_65.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_66.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_67.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_68.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_69.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_70.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_71.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_72.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_73.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368476));
		dataGridViewTextBoxColumn_74.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368913));
		dataGridViewTextBoxColumn_75.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368923));
		dataGridViewTextBoxColumn_76.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368909));
		dataGridViewTextBoxColumn_77.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_50.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_51.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_52.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_53.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_54.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_55.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_56.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_57.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_58.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_59.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368476));
		dataGridViewTextBoxColumn_60.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368913));
		dataGridViewTextBoxColumn_61.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368923));
		dataGridViewTextBoxColumn_62.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368909));
		dataGridViewTextBoxColumn_63.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_36.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_37.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_38.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_39.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_40.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_41.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_42.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_43.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_44.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_45.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368476));
		dataGridViewTextBoxColumn_46.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368913));
		dataGridViewTextBoxColumn_47.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368923));
		dataGridViewTextBoxColumn_48.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368909));
		dataGridViewTextBoxColumn_49.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		toolStripMenuItem_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368951));
		toolStripMenuItem_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368953));
		toolStripMenuItem_3.Text = gclass57_0.method_3(Class439.smethod_0(-435368931));
		toolStripMenuItem_4.Text = gclass57_0.method_3(Class439.smethod_0(-435367957));
		toolStripMenuItem_5.Text = gclass57_0.method_3(Class439.smethod_0(-435367937));
		toolStripMenuItem_6.Text = gclass57_0.method_3(Class439.smethod_0(-435367947));
		toolStripMenuItem_7.Text = gclass57_0.method_3(Class439.smethod_0(-435367997));
		toolStripMenuItem_9.Text = gclass57_0.method_3(Class439.smethod_0(-435355435));
		toolStripMenuItem_11.Text = gclass57_0.method_3(Class439.smethod_0(-435367975));
		toolStripMenuItem_12.Text = gclass57_0.method_3(Class439.smethod_0(-435367977));
		toolStripMenuItem_10.Text = gclass57_0.method_3(Class439.smethod_0(-435355485));
		toolStripMenuItem_13.Text = gclass57_0.method_3(Class439.smethod_0(-435368019));
		toolStripMenuItem_15.Text = gclass57_0.method_3(Class439.smethod_0(-435368005));
		toolStripMenuItem_14.Text = gclass57_0.method_3(Class439.smethod_0(-435368015));
	}

	private void method_1(object sender, EventArgs e)
	{
		ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
		toolStripMenuItem.Checked = !toolStripMenuItem.Checked;
		GClass30.smethod_7(dataGridView_0, toolStripMenuItem.Text, toolStripMenuItem.Checked);
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		if (comboBox_7.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368059)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (comboBox_5.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368095), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (comboBox_2.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368075), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (comboBox_10.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435355463), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (!comboBox_5.smethod_10() && !comboBox_2.smethod_10() && !comboBox_2.smethod_10())
		{
			if (numericUpDown_9.Value != 0m && comboBox_6.Text == string.Empty)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368125)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				comboBox_6.Focus();
				comboBox_6.DroppedDown = true;
				return;
			}
			if (GClass30.smethod_1(textBox_3.Text))
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368103)), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (((FXSession)comboBox_5.SelectedItem).quoteConnectionType != SessionType.MT4 && checkBox_8.Checked)
			{
				checkBox_8.Checked = false;
			}
			if (comboBox_2.SelectedItem != null && ((FXSession)comboBox_2.SelectedItem).quoteConnectionType != SessionType.MT4 && checkBox_3.Checked)
			{
				checkBox_3.Checked = false;
			}
			if (comboBox_10.SelectedItem != null && ((FXSession)comboBox_10.SelectedItem).quoteConnectionType != SessionType.MT4 && checkBox_25.Checked)
			{
				checkBox_25.Checked = false;
			}
			if (comboBox_5.SelectedItem != comboBox_2.SelectedItem && comboBox_5.SelectedItem != comboBox_10.SelectedItem && comboBox_2.SelectedItem != comboBox_10.SelectedItem)
			{
				if (checkBox_29.Checked && numericUpDown_23.Value >= numericUpDown_22.Value)
				{
					MessageBox.Show(Class439.smethod_0(-435368105), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				brightTrioStrategy_0.autorun = checkBox_0.Checked;
				brightTrioStrategy_0.label = textBox_3.Text;
				brightTrioStrategy_0.FastSession = (FXSession)comboBox_7.SelectedItem;
				brightTrioStrategy_0.FastSessionName = brightTrioStrategy_0.FastSession.SessionName;
				brightTrioStrategy_0.SlowSession1 = (FXSession)comboBox_5.SelectedItem;
				brightTrioStrategy_0.SlowSessionName1 = brightTrioStrategy_0.SlowSession1.SessionName;
				brightTrioStrategy_0.SlowSession2 = (FXSession)comboBox_2.SelectedItem;
				brightTrioStrategy_0.SlowSessionName2 = brightTrioStrategy_0.SlowSession2.SessionName;
				brightTrioStrategy_0.SlowSession3 = (FXSession)comboBox_10.SelectedItem;
				brightTrioStrategy_0.SlowSessionName3 = brightTrioStrategy_0.SlowSession3.SessionName;
				brightTrioStrategy_0.Mapping1 = richTextBox_1.Text.Replace('\n', ';');
				brightTrioStrategy_0.suffix1 = textBox_2.Text;
				brightTrioStrategy_0.Mapping2 = richTextBox_0.Text.Replace('\n', ';');
				brightTrioStrategy_0.suffix2 = textBox_1.Text;
				brightTrioStrategy_0.Mapping3 = richTextBox_2.Text.Replace('\n', ';');
				brightTrioStrategy_0.suffix3 = textBox_4.Text;
				brightTrioStrategy_0.CloseWithLimitOrders1 = checkBox_9.Checked;
				brightTrioStrategy_0.OpenWithLimitOrders1 = checkBox_10.Checked;
				brightTrioStrategy_0.LimitOrdersTypeClose1 = comboBox_3.Text;
				brightTrioStrategy_0.LimitOrdersTypeOpen1 = comboBox_4.Text;
				brightTrioStrategy_0.CloseWithLimitOrders2 = checkBox_4.Checked;
				brightTrioStrategy_0.OpenWithLimitOrders2 = checkBox_5.Checked;
				brightTrioStrategy_0.LimitOrdersTypeClose2 = comboBox_0.Text;
				brightTrioStrategy_0.LimitOrdersTypeOpen2 = comboBox_1.Text;
				brightTrioStrategy_0.CloseWithLimitOrders3 = checkBox_26.Checked;
				brightTrioStrategy_0.OpenWithLimitOrders3 = checkBox_27.Checked;
				brightTrioStrategy_0.LimitOrdersTypeClose3 = comboBox_8.Text;
				brightTrioStrategy_0.LimitOrdersTypeOpen3 = comboBox_9.Text;
				brightTrioStrategy_0.OffsetCalcPeriod = (int)numericUpDown_8.Value;
				brightTrioStrategy_0.OffsetCalcInterval = (int)numericUpDown_7.Value;
				brightTrioStrategy_0.OffsetCalcMinticks = (int)numericUpDown_6.Value;
				brightTrioStrategy_0.VerboseOffsetToLog = checkBox_11.Checked;
				brightTrioStrategy_0.MaxLockAttempts1 = (int)numericUpDown_5.Value;
				brightTrioStrategy_0.MaxLockAttempts2 = (int)numericUpDown_2.Value;
				brightTrioStrategy_0.MaxLockAttempts3 = (int)numericUpDown_20.Value;
				brightTrioStrategy_0.AllowOpenOnArb1 = checkBox_7.Checked;
				brightTrioStrategy_0.AllowOpenOnArb2 = checkBox_2.Checked;
				brightTrioStrategy_0.AllowOpenOnArb3 = checkBox_24.Checked;
				brightTrioStrategy_0.AllowCloseOnArb1 = checkBox_6.Checked;
				brightTrioStrategy_0.AllowCloseOnArb2 = checkBox_1.Checked;
				brightTrioStrategy_0.AllowCloseOnArb3 = checkBox_23.Checked;
				brightTrioStrategy_0.CloseWithSL1 = checkBox_8.Checked;
				brightTrioStrategy_0.CloseWithSL2 = checkBox_3.Checked;
				brightTrioStrategy_0.CloseWithSL3 = checkBox_25.Checked;
				brightTrioStrategy_0.MaxDelay1 = (int)numericUpDown_4.Value;
				brightTrioStrategy_0.MaxDelay2 = (int)numericUpDown_1.Value;
				brightTrioStrategy_0.MaxDelay3 = (int)numericUpDown_19.Value;
				brightTrioStrategy_0.TPDelay1 = (int)numericUpDown_3.Value;
				brightTrioStrategy_0.TPDelay2 = (int)numericUpDown_0.Value;
				brightTrioStrategy_0.TPDelay3 = (int)numericUpDown_18.Value;
				brightTrioStrategy_0.CreateMappingList(brightTrioStrategy_0.MappingList1, brightTrioStrategy_0.Mapping1);
				brightTrioStrategy_0.CreateMappingList(brightTrioStrategy_0.MappingList2, brightTrioStrategy_0.Mapping2);
				brightTrioStrategy_0.CreateMappingList(brightTrioStrategy_0.MappingList3, brightTrioStrategy_0.Mapping3);
				brightTrioStrategy_0.TimeToStartTrade = new TimeSpan(0, dateTimePicker_2.Value.Hour, dateTimePicker_2.Value.Minute, dateTimePicker_2.Value.Second);
				brightTrioStrategy_0.TimeToStopTrade = new TimeSpan(0, dateTimePicker_1.Value.Hour, dateTimePicker_1.Value.Minute, dateTimePicker_1.Value.Second);
				brightTrioStrategy_0.MinOrdLifetime = (int)numericUpDown_17.Value;
				brightTrioStrategy_0.TradePause = (int)numericUpDown_16.Value;
				brightTrioStrategy_0.ReverseTrading = checkBox_22.Checked;
				brightTrioStrategy_0.UseNewsFilter = checkBox_14.Checked;
				brightTrioStrategy_0.NewsAction = (radioButton_0.Checked ? 1 : 0);
				brightTrioStrategy_0.CloseOnMonday = checkBox_20.Checked;
				brightTrioStrategy_0.CloseOnTuesday = checkBox_19.Checked;
				brightTrioStrategy_0.CloseOnWednesday = checkBox_18.Checked;
				brightTrioStrategy_0.CloseOnThursday = checkBox_17.Checked;
				brightTrioStrategy_0.CloseOnFriday = checkBox_16.Checked;
				brightTrioStrategy_0.CloseOnSaturday = checkBox_15.Checked;
				brightTrioStrategy_0.CloseTime = new TimeSpan(0, dateTimePicker_0.Value.Hour, dateTimePicker_0.Value.Minute, dateTimePicker_0.Value.Second);
				brightTrioStrategy_0.PauseBtwArbOrders = (int)numericUpDown_12.Value;
				brightTrioStrategy_0.PauseBtwOpenLocks = (int)numericUpDown_13.Value;
				brightTrioStrategy_0.PauseBtwCloseLocks = (int)numericUpDown_14.Value;
				brightTrioStrategy_0.ReopenLock = checkBox_21.Checked;
				brightTrioStrategy_0.ReopenDelay = (int)numericUpDown_11.Value;
				brightTrioStrategy_0.randomTimeCorrectionFrom = (int)numericUpDown_23.Value;
				brightTrioStrategy_0.randomTimeCorrectionTo = (int)numericUpDown_22.Value;
				brightTrioStrategy_0.randomTimeCorrection = checkBox_29.Checked;
				brightTrioStrategy_0.EnableEquityControl = checkBox_12.Checked;
				if (comboBox_6.Text == Class439.smethod_0(-435369017))
				{
					brightTrioStrategy_0.MaxEquityLossPercent = (int)numericUpDown_9.Value;
					brightTrioStrategy_0.MaxEquityLossValue = 0;
				}
				else
				{
					brightTrioStrategy_0.MaxEquityLossValue = (int)numericUpDown_9.Value;
					brightTrioStrategy_0.MaxEquityLossPercent = 0;
				}
				brightTrioStrategy_0.EquityLowBarrrier = (int)numericUpDown_10.Value;
				if (!brightTrioStrategy_0.EnableEquityControl)
				{
					brightTrioStrategy_0.TotalInitialEquity = 0.0;
				}
				else if (!bool_0)
				{
					brightTrioStrategy_0.TotalInitialEquity = (brightTrioStrategy_0.SlowSession1.QuotesSession as GInterface0).GetEquity() + (brightTrioStrategy_0.SlowSession2.QuotesSession as GInterface0).GetEquity();
					brightTrioStrategy_0.WriteLog(Class439.smethod_0(-435368169) + brightTrioStrategy_0.TotalInitialEquity.ToString(Class439.smethod_0(-435391441)));
				}
				brightTrioStrategy_0.CheckSpreads = checkBox_13.Checked;
				brightTrioStrategy_0.HardSLFactor = (int)numericUpDown_15.Value;
				brightTrioStrategy_0.sendExecutionTimeAlerts = checkBox_28.Checked;
				brightTrioStrategy_0.maxExecutionTime = (int)numericUpDown_21.Value;
				GClass17.smethod_1(button_3);
				button_3.Enabled = false;
			}
			else
			{
				MessageBox.Show(Class439.smethod_0(-435355465), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		else
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368065)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void GForm51_FormClosed(object sender, FormClosedEventArgs e)
	{
		if (brightTrioStrategy_0 != null && brightTrioStrategy_0.label != string.Empty)
		{
			GClass30.smethod_2(global::MainForm.string_3 + Class439.smethod_0(-435369029) + brightTrioStrategy_0.label, dataGridView_0);
			GClass30.smethod_3(global::MainForm.string_3 + Class439.smethod_0(-435369029) + brightTrioStrategy_0.label, dataGridView_0);
		}
	}

	private void dataGridView_0_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (brightTrioStrategy_0 == null)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= brightTrioStrategy_0.lstInstruments.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewCheckBoxColumn_0.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].Enabled = Convert.ToBoolean(dataGridView_0.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].EditedFormattedValue);
			}
			if (columnIndex == dataGridViewCheckBoxColumn_2.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].IncludeSpreadInDiffCalc = Convert.ToBoolean(dataGridView_0.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_2.DisplayIndex].EditedFormattedValue);
			}
			if (columnIndex == dataGridViewCheckBoxColumn_3.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].OffsetCalc = Convert.ToBoolean(dataGridView_0.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_3.DisplayIndex].EditedFormattedValue);
			}
			if (columnIndex == dataGridViewCheckBoxColumn_1.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].SpreadSL = Convert.ToBoolean(dataGridView_0.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].EditedFormattedValue);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406277) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		int index = dataGridView_0.SelectedRows[0].Index;
		if (index < brightTrioStrategy_0.lstInstruments.Count && index >= 0)
		{
			brightTrioStrategy_0.lstInstruments[index].MaxDiff1 = -2147483647.0;
			brightTrioStrategy_0.lstInstruments[index].MaxDiff2 = -2147483647.0;
			brightTrioStrategy_0.lstInstruments[index].MaxDiff3 = -2147483647.0;
		}
	}

	private void toolStripMenuItem_3_Click(object sender, EventArgs e)
	{
		BrightTrioInstrument brightTrioInstrument = new BrightTrioInstrument();
		method_2(brightTrioInstrument);
		brightTrioStrategy_0.lstInstruments.Add(brightTrioInstrument);
	}

	private void toolStripMenuItem_4_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368228)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		try
		{
			if (dataGridView_0.SelectedRows.Count != 0)
			{
				int index = dataGridView_0.SelectedRows[0].Index;
				dataGridView_0.Rows.RemoveAt(index);
				brightTrioStrategy_0.lstInstruments.RemoveAt(index);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368278)) + Class439.smethod_0(-435368288) + gclass57_0.method_3(Class439.smethod_0(-435357058)) + Class439.smethod_0(-435368263) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void dataGridView_0_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (brightTrioStrategy_0 == null || e.ColumnIndex > dataGridViewTextBoxColumn_115.DisplayIndex)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= brightTrioStrategy_0.lstInstruments.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewComboBoxColumn_0.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].Name = dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_78.DisplayIndex && string_0[14] == '1')
			{
				brightTrioStrategy_0.lstInstruments[num].TradingName = dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_79.DisplayIndex)
			{
				double lots = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				brightTrioStrategy_0.lstInstruments[num].Lots1 = lots;
			}
			if (columnIndex == dataGridViewTextBoxColumn_80.DisplayIndex)
			{
				double lots2 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				brightTrioStrategy_0.lstInstruments[num].Lots2 = lots2;
			}
			if (columnIndex == dataGridViewTextBoxColumn_81.DisplayIndex)
			{
				double lots3 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				brightTrioStrategy_0.lstInstruments[num].Lots3 = lots3;
			}
			if (columnIndex == dataGridViewComboBoxColumn_1.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].Digits = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_82.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].StopLoss = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_83.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].TakeProfit = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_84.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].StopLoss2 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_85.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].TakeProfit2 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_86.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].StopLoss3 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_87.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].TakeProfit3 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_88.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].MinProfit = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_89.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].PipsForMinProfit = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_90.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].TrailingStep = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_2.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].TrailingUnits = dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_91.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].OrderLifeTime = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_92.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].Slippage1 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_93.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].Slippage2 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_94.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].Slippage3 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_95.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].Comission1 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_96.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].Comission2 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_97.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].Comission3 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_4.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].CalcMethod = dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_98.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].DiffToOpen1 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_99.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].DiffToOpen2 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_100.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].DiffToOpen3 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_101.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].MinSpreadSlow1 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_102.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].MinSpreadSlow2 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_103.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].MinSpreadSlow3 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_104.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].MaxSpreadSlow = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_105.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].MaxSpreadFast = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_106.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].SlowBidOffset1 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_109.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].SlowAskOffset1 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_107.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].SlowBidOffset2 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_110.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].SlowAskOffset2 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_108.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].SlowBidOffset3 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_111.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].SlowAskOffset3 = double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_112.DisplayIndex)
			{
				Class550 @class = new Class550();
				@class.string_0 = dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString();
				if (brightTrioStrategy_0.lstInstruments.Exists(@class.method_0))
				{
					dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value = @class.string_0 + Class439.smethod_0(-435368266);
				}
				brightTrioStrategy_0.lstInstruments[num].Comment = ((dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value == null) ? string.Empty : dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_113.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].DiffLimit = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_114.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].MinTime = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_115.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].MinPips = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_3.DisplayIndex)
			{
				brightTrioStrategy_0.lstInstruments[num].initialSide = dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406247) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void dataGridView_0_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
	{
		DataGridViewComboBoxColumn dataGridViewComboBoxColumn = dataGridViewComboBoxColumn_0;
		if (dataGridView_0.CurrentCellAddress.X == dataGridViewComboBoxColumn.DisplayIndex)
		{
			ComboBox comboBox = (ComboBox)e.Control;
			if (comboBox != null)
			{
				comboBox.DropDownStyle = ComboBoxStyle.DropDown;
			}
		}
	}

	private void dataGridView_0_CellValidated(object sender, DataGridViewCellEventArgs e)
	{
		DataGridViewComboBoxColumn dataGridViewComboBoxColumn = dataGridViewComboBoxColumn_0;
		_ = e.ColumnIndex;
		_ = dataGridViewComboBoxColumn.DisplayIndex;
	}

	private void dataGridView_0_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
	{
		DataGridViewComboBoxColumn dataGridViewComboBoxColumn = dataGridViewComboBoxColumn_0;
		if (e.ColumnIndex == dataGridViewComboBoxColumn.DisplayIndex && !dataGridViewComboBoxColumn.Items.Contains(e.FormattedValue))
		{
			dataGridViewComboBoxColumn.Items.Add(e.FormattedValue);
		}
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		if (brightTrioStrategy_0.status == StrategyStatus.Running)
		{
			brightTrioStrategy_0.stop();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
			button_1.Enabled = false;
			toolStripMenuItem_6.Enabled = false;
			toolStripMenuItem_5.Enabled = false;
			toolStripMenuItem_7.Enabled = false;
			button_0.Enabled = true;
			tabPage_4.smethod_0(bool_0: true);
		}
		else if (brightTrioStrategy_0.status == StrategyStatus.Stopped && (!button_3.Enabled || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368374)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes))
		{
			brightTrioStrategy_0.start();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369043));
			button_0.Enabled = false;
			button_1.Enabled = true;
			toolStripMenuItem_6.Enabled = true;
			toolStripMenuItem_5.Enabled = true;
			toolStripMenuItem_7.Enabled = true;
			tabPage_4.smethod_0(bool_0: false);
		}
	}

	private void toolStripMenuItem_15_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435342881)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			Task.Factory.StartNew(method_8);
		}
	}

	private void textBox_0_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		int num = Math.Max(listBox_0.SelectedIndex, -1) + 1;
		while (true)
		{
			if (num < listBox_0.Items.Count)
			{
				if (listBox_0.Items[num].ToString().Contains(textBox_0.Text))
				{
					break;
				}
				num++;
				continue;
			}
			listBox_0.SelectedIndex = -1;
			return;
		}
		listBox_0.ClearSelected();
		listBox_0.SelectedIndex = num;
	}

	private void dateTimePicker_2_ValueChanged(object sender, EventArgs e)
	{
		button_3.Enabled = true;
		GClass17.smethod_0(button_3);
	}

	private void toolStripMenuItem_13_Click(object sender, EventArgs e)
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

	private void toolStripMenuItem_14_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < listBox_0.Items.Count; i++)
		{
			listBox_0.SetSelected(i, value: true);
		}
	}

	private void comboBox_5_SelectionChangeCommitted(object sender, EventArgs e)
	{
		checkBox_8.Visible = ((FXSession)comboBox_5.SelectedItem).tradeConnectionType == SessionType.MT4;
	}

	private void comboBox_2_SelectionChangeCommitted(object sender, EventArgs e)
	{
		checkBox_3.Visible = ((FXSession)comboBox_2.SelectedItem).tradeConnectionType == SessionType.MT4;
	}

	private void comboBox_10_SelectionChangeCommitted(object sender, EventArgs e)
	{
		checkBox_25.Visible = ((FXSession)comboBox_10.SelectedItem).tradeConnectionType == SessionType.MT4;
	}

	private void toolStripMenuItem_12_Click(object sender, EventArgs e)
	{
		string value = ((sender == toolStripMenuItem_11) ? Class439.smethod_0(-435404838) : Class439.smethod_0(-435404847));
		for (int i = 0; i < brightTrioStrategy_0.lstInstruments.Count; i++)
		{
			dataGridView_0.Rows[i].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Value = value;
			brightTrioStrategy_0.lstInstruments[i].Enabled = sender == toolStripMenuItem_11;
		}
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368436)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			if (brightTrioStrategy_0.status != 0)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				brightTrioStrategy_0.CloseAllPositions();
			}
		}
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368422)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			brightTrioStrategy_0.WriteLog(Class439.smethod_0(-435368432));
			brightTrioStrategy_0.lstOpenedOrders1.Clear();
			brightTrioStrategy_0.lstOpenedOrders2.Clear();
			brightTrioStrategy_0.lstOpenedOrders3.Clear();
			brightTrioStrategy_0.NewOrder = true;
		}
	}

	private void method_2(BrightTrioInstrument brightTrioInstrument_0)
	{
		dataGridView_0.Rows.Add();
		int index = dataGridView_0.Rows.Count - 1;
		dataGridView_0.Rows[index].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Value = brightTrioInstrument_0.Enabled.ToString();
		dataGridView_0.Rows[index].Cells[dataGridViewComboBoxColumn_0.DisplayIndex].Value = brightTrioInstrument_0.Name;
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_78.DisplayIndex].Value = brightTrioInstrument_0.TradingName;
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_79.DisplayIndex].Value = brightTrioInstrument_0.Lots1.ToString(Class439.smethod_0(-435391441));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_80.DisplayIndex].Value = brightTrioInstrument_0.Lots2.ToString(Class439.smethod_0(-435391441));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_81.DisplayIndex].Value = brightTrioInstrument_0.Lots3.ToString(Class439.smethod_0(-435391441));
		dataGridView_0.Rows[index].Cells[dataGridViewComboBoxColumn_1.DisplayIndex].Value = brightTrioInstrument_0.Digits.ToString();
		dataGridView_0.Rows[index].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].Value = brightTrioInstrument_0.SpreadSL.ToString();
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_82.DisplayIndex].Value = brightTrioInstrument_0.StopLoss.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_83.DisplayIndex].Value = brightTrioInstrument_0.TakeProfit.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_84.DisplayIndex].Value = brightTrioInstrument_0.StopLoss2.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_85.DisplayIndex].Value = brightTrioInstrument_0.TakeProfit2.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_86.DisplayIndex].Value = brightTrioInstrument_0.StopLoss3.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_87.DisplayIndex].Value = brightTrioInstrument_0.TakeProfit3.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_88.DisplayIndex].Value = brightTrioInstrument_0.MinProfit.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_89.DisplayIndex].Value = brightTrioInstrument_0.PipsForMinProfit.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_90.DisplayIndex].Value = brightTrioInstrument_0.TrailingStep.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewComboBoxColumn_2.DisplayIndex].Value = brightTrioInstrument_0.TrailingUnits;
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_91.DisplayIndex].Value = brightTrioInstrument_0.OrderLifeTime.ToString();
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_92.DisplayIndex].Value = brightTrioInstrument_0.Slippage1.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_93.DisplayIndex].Value = brightTrioInstrument_0.Slippage2.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_94.DisplayIndex].Value = brightTrioInstrument_0.Slippage3.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_95.DisplayIndex].Value = brightTrioInstrument_0.Comission1.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_96.DisplayIndex].Value = brightTrioInstrument_0.Comission2.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_97.DisplayIndex].Value = brightTrioInstrument_0.Comission3.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewComboBoxColumn_3.DisplayIndex].Value = brightTrioInstrument_0.initialSide.ToString();
		dataGridView_0.Rows[index].Cells[dataGridViewComboBoxColumn_4.DisplayIndex].Value = brightTrioInstrument_0.CalcMethod;
		dataGridView_0.Rows[index].Cells[dataGridViewCheckBoxColumn_2.DisplayIndex].Value = brightTrioInstrument_0.IncludeSpreadInDiffCalc.ToString();
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_98.DisplayIndex].Value = brightTrioInstrument_0.DiffToOpen1.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_99.DisplayIndex].Value = brightTrioInstrument_0.DiffToOpen2.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_100.DisplayIndex].Value = brightTrioInstrument_0.DiffToOpen3.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_101.DisplayIndex].Value = brightTrioInstrument_0.MinSpreadSlow1.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_102.DisplayIndex].Value = brightTrioInstrument_0.MinSpreadSlow2.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_103.DisplayIndex].Value = brightTrioInstrument_0.MinSpreadSlow3.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_104.DisplayIndex].Value = brightTrioInstrument_0.MaxSpreadSlow.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_105.DisplayIndex].Value = brightTrioInstrument_0.MaxSpreadFast.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_106.DisplayIndex].Value = brightTrioInstrument_0.SlowBidOffset1.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_109.DisplayIndex].Value = brightTrioInstrument_0.SlowAskOffset1.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_107.DisplayIndex].Value = brightTrioInstrument_0.SlowBidOffset2.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_110.DisplayIndex].Value = brightTrioInstrument_0.SlowAskOffset2.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_108.DisplayIndex].Value = brightTrioInstrument_0.SlowBidOffset3.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_111.DisplayIndex].Value = brightTrioInstrument_0.SlowAskOffset3.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewCheckBoxColumn_3.DisplayIndex].Value = brightTrioInstrument_0.OffsetCalc.ToString();
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_112.DisplayIndex].Value = brightTrioInstrument_0.Comment;
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_113.DisplayIndex].Value = brightTrioInstrument_0.DiffLimit.ToString();
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_114.DisplayIndex].Value = brightTrioInstrument_0.MinTime.ToString();
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_115.DisplayIndex].Value = brightTrioInstrument_0.MinPips.ToString();
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_116.DisplayIndex].Value = brightTrioInstrument_0.CurrBuyDiff1.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + brightTrioInstrument_0.CurrSellDiff1.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_117.DisplayIndex].Value = brightTrioInstrument_0.CurrBuyDiff2.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + brightTrioInstrument_0.CurrSellDiff2.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_118.DisplayIndex].Value = brightTrioInstrument_0.CurrBuyDiff3.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + brightTrioInstrument_0.CurrSellDiff3.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_119.DisplayIndex].Value = brightTrioInstrument_0.MaxDiff1.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_120.DisplayIndex].Value = brightTrioInstrument_0.MaxDiff2.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_121.DisplayIndex].Value = brightTrioInstrument_0.MaxDiff3.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_122.DisplayIndex].Value = brightTrioInstrument_0.CurrSpreadSlow1.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_123.DisplayIndex].Value = brightTrioInstrument_0.CurrSpreadSlow2.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_124.DisplayIndex].Value = brightTrioInstrument_0.CurrSpreadSlow3.ToString(Class439.smethod_0(-435367051));
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_125.DisplayIndex].Value = brightTrioInstrument_0.CurrSpreadFast.ToString(Class439.smethod_0(-435367051));
	}

	private int method_3(DataGridView dataGridView_7)
	{
		int num = 0;
		foreach (DataGridViewColumn column in dataGridView_7.Columns)
		{
			if (column.Visible)
			{
				num += column.Width;
			}
		}
		return num + 10;
	}

	private void button_4_Click(object sender, EventArgs e)
	{
		bool visible;
		if (!(visible = button_4.Text == Class439.smethod_0(-435355537)))
		{
			button_4.Text = Class439.smethod_0(-435355537);
		}
		else
		{
			button_4.Text = Class439.smethod_0(-435355547);
		}
		dataGridViewTextBoxColumn_25.Visible = visible;
		dataGridViewTextBoxColumn_13.Visible = visible;
		dataGridViewTextBoxColumn_1.Visible = visible;
		dataGridViewTextBoxColumn_24.Visible = visible;
		dataGridViewTextBoxColumn_12.Visible = visible;
		dataGridViewTextBoxColumn_0.Visible = visible;
		dataGridViewTextBoxColumn_29.Visible = visible;
		dataGridViewTextBoxColumn_17.Visible = visible;
		dataGridViewTextBoxColumn_5.Visible = visible;
		dataGridViewTextBoxColumn_33.Visible = visible;
		dataGridViewTextBoxColumn_21.Visible = visible;
		dataGridViewTextBoxColumn_9.Visible = visible;
		dataGridViewTextBoxColumn_34.Visible = visible;
		dataGridViewTextBoxColumn_22.Visible = visible;
		dataGridViewTextBoxColumn_10.Visible = visible;
		dataGridView_3.Width = method_3(dataGridView_3);
		dataGridView_2.Width = method_3(dataGridView_2);
		dataGridView_1.Width = method_3(dataGridView_1);
		label_1.Left = dataGridView_3.Left;
		label_0.Left = dataGridView_2.Left;
		label_48.Left = dataGridView_1.Left;
	}

	private void button_5_Click(object sender, EventArgs e)
	{
		bool visible;
		if (!(visible = button_5.Text == Class439.smethod_0(-435355537)))
		{
			button_5.Text = Class439.smethod_0(-435355537);
		}
		else
		{
			button_5.Text = Class439.smethod_0(-435355547);
		}
		dataGridViewTextBoxColumn_65.Visible = visible;
		dataGridViewTextBoxColumn_51.Visible = visible;
		dataGridViewTextBoxColumn_37.Visible = visible;
		dataGridViewTextBoxColumn_64.Visible = visible;
		dataGridViewTextBoxColumn_50.Visible = visible;
		dataGridViewTextBoxColumn_36.Visible = visible;
		dataGridViewTextBoxColumn_69.Visible = visible;
		dataGridViewTextBoxColumn_55.Visible = visible;
		dataGridViewTextBoxColumn_41.Visible = visible;
		dataGridViewTextBoxColumn_71.Visible = visible;
		dataGridViewTextBoxColumn_57.Visible = visible;
		dataGridViewTextBoxColumn_43.Visible = visible;
		dataGridViewTextBoxColumn_72.Visible = visible;
		dataGridViewTextBoxColumn_58.Visible = visible;
		dataGridViewTextBoxColumn_44.Visible = visible;
		dataGridViewTextBoxColumn_75.Visible = visible;
		dataGridViewTextBoxColumn_61.Visible = visible;
		dataGridViewTextBoxColumn_47.Visible = visible;
		dataGridViewTextBoxColumn_76.Visible = visible;
		dataGridViewTextBoxColumn_62.Visible = visible;
		dataGridViewTextBoxColumn_48.Visible = visible;
		dataGridView_6.Width = method_3(dataGridView_6);
		dataGridView_5.Width = method_3(dataGridView_5);
		dataGridView_4.Width = method_3(dataGridView_4);
		label_3.Left = dataGridView_6.Left;
		label_2.Left = dataGridView_5.Left;
		label_49.Left = dataGridView_4.Left;
	}

	private bool method_4(int int_0)
	{
		Class554 @class = new Class554();
		DataGridView dataGridView = null;
		DataGridView dataGridView2 = null;
		@class.list_0 = null;
		List<FXOrder> list = null;
		DataGridViewTextBoxColumn dataGridViewTextBoxColumn = null;
		FXSession fxsession_;
		switch (int_0)
		{
		case 1:
			dataGridView = dataGridView_3;
			dataGridView2 = dataGridView_6;
			@class.list_0 = brightTrioStrategy_0.lstOpenedOrders1;
			list = brightTrioStrategy_0.lstHistoryOrders1;
			dataGridViewTextBoxColumn = dataGridViewTextBoxColumn_35;
			fxsession_ = brightTrioStrategy_0.SlowSession1;
			break;
		case 2:
			dataGridView = dataGridView_2;
			dataGridView2 = dataGridView_5;
			@class.list_0 = brightTrioStrategy_0.lstOpenedOrders2;
			list = brightTrioStrategy_0.lstHistoryOrders2;
			dataGridViewTextBoxColumn = dataGridViewTextBoxColumn_23;
			fxsession_ = brightTrioStrategy_0.SlowSession2;
			break;
		default:
			dataGridView = dataGridView_1;
			dataGridView2 = dataGridView_4;
			@class.list_0 = brightTrioStrategy_0.lstOpenedOrders3;
			list = brightTrioStrategy_0.lstHistoryOrders3;
			dataGridViewTextBoxColumn = dataGridViewTextBoxColumn_11;
			fxsession_ = brightTrioStrategy_0.SlowSession3;
			break;
		}
		if (brightTrioStrategy_0 != null)
		{
			try
			{
				if (dataGridView.RowCount != @class.list_0.Count || dataGridView2.RowCount != list.Count || brightTrioStrategy_0.NewOrder)
				{
					dataGridView.RowCount = 0;
					try
					{
						for (int i = 0; i < @class.list_0.Count; i++)
						{
							FXOrder fXOrder = @class.list_0[i];
							DataGridViewRowCollection rows = dataGridView.Rows;
							object[] values = fXOrder.smethod_0();
							rows.Add(values);
							if (fXOrder.IsVirtual)
							{
								dataGridView.Rows[i].DefaultCellStyle.BackColor = Color.Green;
								dataGridView.Rows[i].DefaultCellStyle.SelectionBackColor = Color.Green;
							}
							else
							{
								dataGridView.Rows[i].DefaultCellStyle.BackColor = Color.White;
								dataGridView.Rows[i].DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
							}
						}
					}
					catch (Exception)
					{
					}
					int num = list.Count - dataGridView2.RowCount;
					try
					{
						for (int num2 = num; num2 > 0; num2--)
						{
							DataGridViewRowCollection rows2 = dataGridView2.Rows;
							object[] values = list[list.Count - num2].smethod_3();
							rows2.Insert(0, values);
						}
					}
					catch (Exception)
					{
					}
				}
				try
				{
					@class.int_0 = 0;
					while (@class.int_0 < @class.list_0.Count)
					{
						_ = @class.list_0[@class.int_0];
						if (@class.list_0[@class.int_0].HiddenStopLoss.ToString(Class439.smethod_0(-435410649)) != dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_31.DisplayIndex].Value.ToString())
						{
							dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_31.DisplayIndex].Value = @class.list_0[@class.int_0].HiddenStopLoss.ToString(Class439.smethod_0(-435410649));
						}
						if (@class.list_0[@class.int_0].HiddenTakeProfit.ToString(Class439.smethod_0(-435410649)) != dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_32.DisplayIndex].Value.ToString())
						{
							dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_32.DisplayIndex].Value = @class.list_0[@class.int_0].HiddenTakeProfit.ToString(Class439.smethod_0(-435410649));
						}
						BrightTrioInstrument brightTrioInstrument = brightTrioStrategy_0.lstInstruments.FirstOrDefault(@class.method_0);
						@class.list_0[@class.int_0].smethod_5(fxsession_, 1.0);
						if (brightTrioInstrument != null)
						{
							@class.list_0[@class.int_0].smethod_6(fxsession_, (int_0 == 1) ? brightTrioInstrument.Comission1 : brightTrioInstrument.Comission2);
						}
						double num3 = @class.list_0[@class.int_0].Profit + @class.list_0[@class.int_0].Comission;
						if (num3.ToString(Class439.smethod_0(-435391441)) != dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn.DisplayIndex].Value.ToString())
						{
							dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn.DisplayIndex].Value = num3.ToString(Class439.smethod_0(-435391441));
						}
						@class.int_0++;
					}
				}
				catch (Exception)
				{
				}
				return true;
			}
			catch (Exception)
			{
			}
		}
		return false;
	}

	private bool method_5(BrightTrioInstrument brightTrioInstrument_0, Color color_0, ref Color color_1, ref Color color_2, ref Color color_3, ref Color color_4, ref Color color_5)
	{
		bool result = false;
		if (brightTrioInstrument_0.MaxSpreadSlow != -1.0 && brightTrioInstrument_0.CurrSpreadSlow1 > brightTrioInstrument_0.MaxSpreadSlow && color_1 != Color.Red)
		{
			color_1 = Color.Red;
			result = true;
		}
		else if (brightTrioInstrument_0.MaxSpreadSlow != -1.0 && brightTrioInstrument_0.CurrSpreadSlow2 > brightTrioInstrument_0.MaxSpreadSlow && color_1 != Color.Red)
		{
			color_1 = Color.Red;
			result = true;
		}
		else if (brightTrioInstrument_0.MaxSpreadSlow != -1.0 && brightTrioInstrument_0.CurrSpreadSlow3 > brightTrioInstrument_0.MaxSpreadSlow && color_1 != Color.Red)
		{
			color_1 = Color.Red;
			result = true;
		}
		else if (brightTrioInstrument_0.CurrSpreadSlow1 <= brightTrioInstrument_0.MaxSpreadSlow && brightTrioInstrument_0.CurrSpreadSlow2 <= brightTrioInstrument_0.MaxSpreadSlow && brightTrioInstrument_0.CurrSpreadSlow3 <= brightTrioInstrument_0.MaxSpreadSlow && color_1 != color_0)
		{
			color_1 = color_0;
			result = true;
		}
		if (brightTrioInstrument_0.MaxSpreadFast != -1.0 && brightTrioInstrument_0.CurrSpreadFast > brightTrioInstrument_0.MaxSpreadFast && color_2 != Color.Red)
		{
			color_2 = Color.Red;
			result = true;
		}
		else if (brightTrioInstrument_0.MaxSpreadFast != -1.0 && brightTrioInstrument_0.CurrSpreadFast <= brightTrioInstrument_0.MaxSpreadFast && color_2 != color_0)
		{
			color_2 = color_0;
			result = true;
		}
		if ((brightTrioInstrument_0.ProcessingOrder1 || brightTrioInstrument_0.tempId1 != string.Empty) && color_3 != Color.LightYellow)
		{
			color_3 = Color.LightYellow;
			result = true;
		}
		else if (!brightTrioInstrument_0.ProcessingOrder1 && brightTrioInstrument_0.tempId1 == string.Empty && color_3 != color_0)
		{
			color_3 = color_0;
			result = true;
		}
		if ((brightTrioInstrument_0.ProcessingOrder2 || brightTrioInstrument_0.tempId2 != string.Empty) && color_4 != Color.LightYellow)
		{
			color_4 = Color.LightYellow;
			result = true;
		}
		else if (!brightTrioInstrument_0.ProcessingOrder2 && brightTrioInstrument_0.tempId2 == string.Empty && color_4 != color_0)
		{
			color_4 = color_0;
			result = true;
		}
		if ((brightTrioInstrument_0.ProcessingOrder3 || brightTrioInstrument_0.tempId3 != string.Empty) && color_5 != Color.LightYellow)
		{
			color_5 = Color.LightYellow;
			result = true;
		}
		else if (!brightTrioInstrument_0.ProcessingOrder3 && brightTrioInstrument_0.tempId3 == string.Empty && color_5 != color_0)
		{
			color_5 = color_0;
			result = true;
		}
		return result;
	}

	private void method_6()
	{
		try
		{
			for (int i = 0; i < brightTrioStrategy_0.lstInstruments.Count; i++)
			{
				Color color_ = dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_104.DisplayIndex].Style.BackColor;
				Color color_2 = dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_105.DisplayIndex].Style.BackColor;
				Color color_3 = dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_116.DisplayIndex].Style.BackColor;
				Color color_4 = dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_117.DisplayIndex].Style.BackColor;
				Color color_5 = dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_118.DisplayIndex].Style.BackColor;
				Color color_6 = ((dataGridView_0.SelectedRows[0].Index == i) ? SystemColors.Highlight : Color.White);
				if (method_5(brightTrioStrategy_0.lstInstruments[i], color_6, ref color_, ref color_2, ref color_3, ref color_4, ref color_5))
				{
					if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_104.DisplayIndex].Style.BackColor != color_)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_104.DisplayIndex].Style.BackColor = color_;
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_104.DisplayIndex].Style.SelectionBackColor = color_;
					}
					if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_105.DisplayIndex].Style.BackColor != color_2)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_105.DisplayIndex].Style.BackColor = color_2;
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_105.DisplayIndex].Style.SelectionBackColor = color_2;
					}
					if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_116.DisplayIndex].Style.BackColor != color_3)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_116.DisplayIndex].Style.BackColor = color_3;
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_116.DisplayIndex].Style.SelectionBackColor = color_3;
					}
					if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_117.DisplayIndex].Style.BackColor != color_4)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_117.DisplayIndex].Style.BackColor = color_4;
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_117.DisplayIndex].Style.SelectionBackColor = color_4;
					}
					if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_118.DisplayIndex].Style.BackColor != color_5)
					{
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_118.DisplayIndex].Style.BackColor = color_5;
						dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_118.DisplayIndex].Style.SelectionBackColor = color_5;
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (brightTrioStrategy_0.status == StrategyStatus.Running && textBox_3.Enabled)
		{
			tabPage_4.smethod_0(bool_0: false);
		}
		if (brightTrioStrategy_0.status == StrategyStatus.Stopped && !textBox_3.Enabled)
		{
			tabPage_4.smethod_0(bool_0: true);
		}
		string text = ((brightTrioStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
		if (button_2.Text != text)
		{
			button_2.Text = text;
		}
		for (int i = 0; i < brightTrioStrategy_0.lstInstruments.Count; i++)
		{
			try
			{
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_116.Index].Value = brightTrioStrategy_0.lstInstruments[i].CurrBuyDiff1.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + brightTrioStrategy_0.lstInstruments[i].CurrSellDiff1.ToString(Class439.smethod_0(-435409158));
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_117.Index].Value = brightTrioStrategy_0.lstInstruments[i].CurrBuyDiff2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + brightTrioStrategy_0.lstInstruments[i].CurrSellDiff2.ToString(Class439.smethod_0(-435409158));
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_118.Index].Value = brightTrioStrategy_0.lstInstruments[i].CurrBuyDiff3.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + brightTrioStrategy_0.lstInstruments[i].CurrSellDiff3.ToString(Class439.smethod_0(-435409158));
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_119.Index].Value = brightTrioStrategy_0.lstInstruments[i].MaxDiff1.ToString(Class439.smethod_0(-435409158));
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_120.Index].Value = brightTrioStrategy_0.lstInstruments[i].MaxDiff2.ToString(Class439.smethod_0(-435409158));
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_121.Index].Value = brightTrioStrategy_0.lstInstruments[i].MaxDiff3.ToString(Class439.smethod_0(-435409158));
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_122.Index].Value = brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow1.ToString(Class439.smethod_0(-435409158));
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_123.Index].Value = brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow2.ToString(Class439.smethod_0(-435409158));
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_124.Index].Value = brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow3.ToString(Class439.smethod_0(-435409158));
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_125.Index].Value = brightTrioStrategy_0.lstInstruments[i].CurrSpreadFast.ToString(Class439.smethod_0(-435409158));
				object value = dataGridView_0.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value;
				if (value.ToString() == Class439.smethod_0(-435404838) && !brightTrioStrategy_0.lstInstruments[i].Enabled)
				{
					dataGridView_0.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value = Class439.smethod_0(-435404847);
				}
				else if (value.ToString() == Class439.smethod_0(-435404847) && brightTrioStrategy_0.lstInstruments[i].Enabled)
				{
					dataGridView_0.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value = Class439.smethod_0(-435404838);
				}
				if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_106.Index].Value.ToString() != brightTrioStrategy_0.lstInstruments[i].SlowBidOffset1.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_106.Index].Value = brightTrioStrategy_0.lstInstruments[i].SlowBidOffset1.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_107.Index].Value.ToString() != brightTrioStrategy_0.lstInstruments[i].SlowBidOffset2.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_107.Index].Value = brightTrioStrategy_0.lstInstruments[i].SlowBidOffset2.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_108.Index].Value.ToString() != brightTrioStrategy_0.lstInstruments[i].SlowBidOffset3.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_108.Index].Value = brightTrioStrategy_0.lstInstruments[i].SlowBidOffset3.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_109.Index].Value.ToString() != brightTrioStrategy_0.lstInstruments[i].SlowAskOffset1.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_109.Index].Value = brightTrioStrategy_0.lstInstruments[i].SlowAskOffset1.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_110.Index].Value.ToString() != brightTrioStrategy_0.lstInstruments[i].SlowAskOffset2.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_110.Index].Value = brightTrioStrategy_0.lstInstruments[i].SlowAskOffset2.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_111.Index].Value.ToString() != brightTrioStrategy_0.lstInstruments[i].SlowAskOffset3.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_111.Index].Value = brightTrioStrategy_0.lstInstruments[i].SlowAskOffset3.ToString(Class439.smethod_0(-435409158));
				}
			}
			catch (Exception)
			{
			}
		}
		method_6();
		method_4(1);
		method_4(2);
		method_4(3);
		brightTrioStrategy_0.NewOrder = false;
		GClass30.smethod_11(listBox_0, brightTrioStrategy_0.ActivityLog);
	}

	private void toolStripMenuItem_5_Click(object sender, EventArgs e)
	{
		Class553 @class = new Class553();
		@class.gform51_0 = this;
		if (!brightTrioStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (brightTrioStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (dataGridView_0.SelectedRows.Count != 0)
		{
			_ = dataGridView_0.SelectedRows[0].Index;
			@class.int_0 = dataGridView_0.CurrentCell.RowIndex;
			if (@class.int_0 < brightTrioStrategy_0.lstInstruments.Count && @class.int_0 >= 0)
			{
				Task.Run((Action)@class.method_0);
			}
		}
	}

	private void toolStripMenuItem_6_Click(object sender, EventArgs e)
	{
		Class551 @class = new Class551();
		@class.gform51_0 = this;
		if (!brightTrioStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (brightTrioStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			if (dataGridView_0.SelectedRows.Count == 0)
			{
				return;
			}
			_ = dataGridView_0.SelectedRows[0].Index;
			@class.int_0 = dataGridView_0.CurrentCell.RowIndex;
			if (@class.int_0 < brightTrioStrategy_0.lstInstruments.Count && @class.int_0 >= 0)
			{
				BrightTrioInstrument brightTrioInstrument = brightTrioStrategy_0.lstInstruments[@class.int_0];
				if (!brightTrioInstrument.ProcessingOrder1 && !brightTrioInstrument.ProcessingOrder2 && !brightTrioInstrument.ProcessingOrder3)
				{
					brightTrioStrategy_0.WriteLog(Class439.smethod_0(-435368414) + brightTrioInstrument.Name + Class439.smethod_0(-435371746));
					brightTrioStrategy_0.lstInstruments[@class.int_0].CloseAll = true;
					new Thread(@class.method_0).Start();
				}
			}
		}
	}

	private void toolStripMenuItem_7_Click(object sender, EventArgs e)
	{
		if (!brightTrioStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (brightTrioStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			Task.Run((Action)method_9);
		}
	}

	private void toolStripMenuItem_10_Click(object sender, EventArgs e)
	{
		GForm50 gForm = new GForm50(Class439.smethod_0(-435355238));
		if (gForm.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] array = File.ReadAllLines(Class439.smethod_0(-435355289) + gForm.string_0, Encoding.ASCII);
		foreach (string text in array)
		{
			if (text.Trim().StartsWith(Class439.smethod_0(-435370914)))
			{
				continue;
			}
			BrightTrioInstrument brightTrioInstrument = new BrightTrioInstrument();
			brightTrioInstrument.ReadFromString(text);
			int num = -1;
			foreach (DataGridViewRow item in (IEnumerable)dataGridView_0.Rows)
			{
				if (item.Cells[1].Value.ToString().Equals(brightTrioInstrument.Name))
				{
					num = item.Index;
					break;
				}
			}
			if (num != -1)
			{
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_82.DisplayIndex].Value = brightTrioInstrument.StopLoss;
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_83.DisplayIndex].Value = brightTrioInstrument.TakeProfit;
				dataGridView_0.Rows[num].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].Value = Class439.smethod_0(-435404847);
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_88.DisplayIndex].Value = brightTrioInstrument.MinProfit;
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_92.DisplayIndex].Value = brightTrioInstrument.Slippage1;
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_93.DisplayIndex].Value = brightTrioInstrument.Slippage2;
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_94.DisplayIndex].Value = brightTrioInstrument.Slippage2;
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_98.DisplayIndex].Value = brightTrioInstrument.DiffToOpen1;
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_99.DisplayIndex].Value = brightTrioInstrument.DiffToOpen1;
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_100.DisplayIndex].Value = brightTrioInstrument.DiffToOpen1;
			}
		}
	}

	private void toolStripMenuItem_9_Click(object sender, EventArgs e)
	{
		if (!brightTrioStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435355533)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (brightTrioStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		for (int i = 0; i < brightTrioStrategy_0.lstInstruments.Count; i++)
		{
			if (!(brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow1 <= 0.0) && !(brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow2 <= 0.0) && !(brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow3 <= 0.0))
			{
				double currSpreadSlow = brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow1;
				double currSpreadSlow2 = brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow2;
				double currSpreadSlow3 = brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow3;
				double num = Math.Max(currSpreadSlow, Math.Max(currSpreadSlow2, currSpreadSlow3));
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_82.DisplayIndex].Value = Math.Max(Math.Round(num * 2.0, 0), 10.0);
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_83.DisplayIndex].Value = Math.Max(Math.Round(num * 20.0, 0), 100.0);
				dataGridView_0.Rows[i].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].Value = Class439.smethod_0(-435404847);
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_88.DisplayIndex].Value = Math.Max(Math.Round(num * 2.0, 0), 10.0);
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_92.DisplayIndex].Value = Math.Round(brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow1 * 2.0, 0);
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_93.DisplayIndex].Value = Math.Round(brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow2 * 2.0, 0);
				dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_94.DisplayIndex].Value = Math.Round(brightTrioStrategy_0.lstInstruments[i].CurrSpreadSlow3 * 2.0, 0);
				if (brightTrioStrategy_0.lstInstruments[i].CalcMethod == DiffCalcMethod.SpreadCorrected.ToString())
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_98.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow * 1.2, 0), 10.0);
				}
				else
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_98.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow * 2.0, 0), 10.0);
				}
				if (brightTrioStrategy_0.lstInstruments[i].CalcMethod == DiffCalcMethod.SpreadCorrected.ToString())
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_99.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow2 * 1.2, 0), 10.0);
				}
				else
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_99.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow2 * 2.0, 0), 10.0);
				}
				if (brightTrioStrategy_0.lstInstruments[i].CalcMethod == DiffCalcMethod.SpreadCorrected.ToString())
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_100.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow3 * 1.2, 0), 10.0);
				}
				else
				{
					dataGridView_0.Rows[i].Cells[dataGridViewTextBoxColumn_100.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow3 * 2.0, 0), 10.0);
				}
			}
		}
	}

	private void toolStripMenuItem_0_Click(object sender, EventArgs e)
	{
		ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
		List<FXOrder> list = null;
		int index = 0;
		DataGridView dataGridView = null;
		if (toolStripMenuItem == null || !(toolStripMenuItem.Owner is ContextMenuStrip { SourceControl: var sourceControl }))
		{
			return;
		}
		if (sourceControl == dataGridView_3)
		{
			if (dataGridView_3.SelectedRows.Count == 0)
			{
				return;
			}
			index = dataGridView_3.SelectedRows[0].Index;
			list = brightTrioStrategy_0.lstOpenedOrders1;
			dataGridView = dataGridView_3;
		}
		if (sourceControl == dataGridView_2)
		{
			if (dataGridView_2.SelectedRows.Count == 0)
			{
				return;
			}
			index = dataGridView_2.SelectedRows[0].Index;
			list = brightTrioStrategy_0.lstOpenedOrders2;
			dataGridView = dataGridView_2;
		}
		if (sourceControl == dataGridView_1)
		{
			if (dataGridView_1.SelectedRows.Count == 0)
			{
				return;
			}
			index = dataGridView_1.SelectedRows[0].Index;
			list = brightTrioStrategy_0.lstOpenedOrders3;
			dataGridView = dataGridView_1;
		}
		dataGridView.Rows.RemoveAt(index);
		list.RemoveAt(index);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_7()
	{
		icontainer_0 = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm51));
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
		panel_0 = new Panel();
		checkBox_0 = new CheckBox();
		button_0 = new Button();
		button_1 = new Button();
		button_2 = new Button();
		imageList_0 = new ImageList(icontainer_0);
		button_3 = new Button();
		tabControl_0 = new TabControl();
		tabPage_0 = new TabPage();
		panel_1 = new Panel();
		splitter_0 = new Splitter();
		splitter_1 = new Splitter();
		panel_2 = new Panel();
		tabControl_1 = new TabControl();
		tabPage_1 = new TabPage();
		panel_3 = new Panel();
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
		dataGridViewButtonColumn_0 = new DataGridViewButtonColumn();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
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
		dataGridViewButtonColumn_1 = new DataGridViewButtonColumn();
		dataGridView_3 = new DataGridView();
		dataGridViewTextBoxColumn_24 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_25 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_26 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_27 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_28 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_29 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_30 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_31 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_32 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_33 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_34 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_35 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn_2 = new DataGridViewButtonColumn();
		button_4 = new Button();
		splitter_2 = new Splitter();
		panel_4 = new Panel();
		label_48 = new Label();
		label_0 = new Label();
		label_1 = new Label();
		tabPage_2 = new TabPage();
		dataGridView_4 = new DataGridView();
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
		dataGridViewTextBoxColumn_46 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_47 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_48 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_49 = new DataGridViewTextBoxColumn();
		dataGridView_5 = new DataGridView();
		dataGridViewTextBoxColumn_50 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_51 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_52 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_53 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_54 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_55 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_56 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_57 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_58 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_59 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_60 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_61 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_62 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_63 = new DataGridViewTextBoxColumn();
		dataGridView_6 = new DataGridView();
		dataGridViewTextBoxColumn_64 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_65 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_66 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_67 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_68 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_69 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_70 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_71 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_72 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_73 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_74 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_75 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_76 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_77 = new DataGridViewTextBoxColumn();
		button_5 = new Button();
		splitter_3 = new Splitter();
		panel_5 = new Panel();
		label_49 = new Label();
		label_2 = new Label();
		label_3 = new Label();
		dataGridView_0 = new DataGridView();
		dataGridViewCheckBoxColumn_0 = new DataGridViewCheckBoxColumn();
		dataGridViewComboBoxColumn_0 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_78 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_79 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_80 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_81 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_1 = new DataGridViewComboBoxColumn();
		dataGridViewCheckBoxColumn_1 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_82 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_83 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_84 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_85 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_86 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_87 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_88 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_89 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_90 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_2 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_91 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_92 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_93 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_94 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_95 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_96 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_97 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_3 = new DataGridViewComboBoxColumn();
		dataGridViewComboBoxColumn_4 = new DataGridViewComboBoxColumn();
		dataGridViewCheckBoxColumn_2 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_98 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_99 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_100 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_101 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_102 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_103 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_104 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_105 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_106 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_107 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_108 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_109 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_110 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_111 = new DataGridViewTextBoxColumn();
		dataGridViewCheckBoxColumn_3 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_112 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_113 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_114 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_115 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_116 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_117 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_118 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_119 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_120 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_121 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_122 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_123 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_124 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_125 = new DataGridViewTextBoxColumn();
		contextMenuStrip_1 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_1 = new ToolStripMenuItem();
		toolStripMenuItem_2 = new ToolStripMenuItem();
		toolStripMenuItem_3 = new ToolStripMenuItem();
		toolStripMenuItem_4 = new ToolStripMenuItem();
		toolStripMenuItem_5 = new ToolStripMenuItem();
		toolStripMenuItem_6 = new ToolStripMenuItem();
		toolStripMenuItem_7 = new ToolStripMenuItem();
		toolStripMenuItem_8 = new ToolStripMenuItem();
		toolStripMenuItem_9 = new ToolStripMenuItem();
		toolStripMenuItem_10 = new ToolStripMenuItem();
		toolStripMenuItem_11 = new ToolStripMenuItem();
		toolStripMenuItem_12 = new ToolStripMenuItem();
		tabPage_3 = new TabPage();
		listBox_0 = new ListBox();
		contextMenuStrip_2 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_13 = new ToolStripMenuItem();
		toolStripMenuItem_14 = new ToolStripMenuItem();
		toolStripMenuItem_15 = new ToolStripMenuItem();
		splitter_4 = new Splitter();
		panel_6 = new Panel();
		textBox_0 = new TextBox();
		label_4 = new Label();
		tabPage_4 = new TabPage();
		groupBox_18 = new GroupBox();
		label_50 = new Label();
		checkBox_28 = new CheckBox();
		numericUpDown_21 = new NumericUpDown();
		groupBox_14 = new GroupBox();
		groupBox_15 = new GroupBox();
		label_41 = new Label();
		label_42 = new Label();
		numericUpDown_18 = new NumericUpDown();
		label_43 = new Label();
		numericUpDown_19 = new NumericUpDown();
		label_44 = new Label();
		checkBox_23 = new CheckBox();
		checkBox_24 = new CheckBox();
		checkBox_25 = new CheckBox();
		checkBox_26 = new CheckBox();
		comboBox_8 = new ComboBox();
		checkBox_27 = new CheckBox();
		comboBox_9 = new ComboBox();
		groupBox_16 = new GroupBox();
		textBox_4 = new TextBox();
		label_45 = new Label();
		richTextBox_2 = new RichTextBox();
		comboBox_10 = new ComboBox();
		label_46 = new Label();
		groupBox_17 = new GroupBox();
		numericUpDown_20 = new NumericUpDown();
		label_47 = new Label();
		webBrowser_0 = new WebBrowser();
		groupBox_0 = new GroupBox();
		groupBox_1 = new GroupBox();
		label_5 = new Label();
		label_6 = new Label();
		numericUpDown_0 = new NumericUpDown();
		label_7 = new Label();
		numericUpDown_1 = new NumericUpDown();
		label_8 = new Label();
		checkBox_1 = new CheckBox();
		checkBox_2 = new CheckBox();
		checkBox_3 = new CheckBox();
		checkBox_4 = new CheckBox();
		comboBox_0 = new ComboBox();
		checkBox_5 = new CheckBox();
		comboBox_1 = new ComboBox();
		groupBox_2 = new GroupBox();
		textBox_1 = new TextBox();
		label_9 = new Label();
		richTextBox_0 = new RichTextBox();
		comboBox_2 = new ComboBox();
		label_10 = new Label();
		groupBox_3 = new GroupBox();
		numericUpDown_2 = new NumericUpDown();
		label_11 = new Label();
		groupBox_4 = new GroupBox();
		groupBox_5 = new GroupBox();
		label_12 = new Label();
		label_13 = new Label();
		numericUpDown_3 = new NumericUpDown();
		label_14 = new Label();
		numericUpDown_4 = new NumericUpDown();
		label_15 = new Label();
		checkBox_6 = new CheckBox();
		checkBox_7 = new CheckBox();
		checkBox_8 = new CheckBox();
		checkBox_9 = new CheckBox();
		comboBox_3 = new ComboBox();
		checkBox_10 = new CheckBox();
		comboBox_4 = new ComboBox();
		groupBox_6 = new GroupBox();
		textBox_2 = new TextBox();
		label_16 = new Label();
		richTextBox_1 = new RichTextBox();
		comboBox_5 = new ComboBox();
		label_17 = new Label();
		groupBox_7 = new GroupBox();
		numericUpDown_5 = new NumericUpDown();
		label_18 = new Label();
		groupBox_8 = new GroupBox();
		checkBox_11 = new CheckBox();
		numericUpDown_6 = new NumericUpDown();
		label_19 = new Label();
		numericUpDown_7 = new NumericUpDown();
		label_20 = new Label();
		numericUpDown_8 = new NumericUpDown();
		label_21 = new Label();
		label_22 = new Label();
		label_23 = new Label();
		groupBox_9 = new GroupBox();
		radioButton_0 = new RadioButton();
		radioButton_1 = new RadioButton();
		groupBox_10 = new GroupBox();
		checkBox_12 = new CheckBox();
		checkBox_13 = new CheckBox();
		comboBox_6 = new ComboBox();
		label_24 = new Label();
		numericUpDown_9 = new NumericUpDown();
		numericUpDown_10 = new NumericUpDown();
		label_25 = new Label();
		checkBox_14 = new CheckBox();
		groupBox_11 = new GroupBox();
		dateTimePicker_0 = new DateTimePicker();
		label_26 = new Label();
		checkBox_15 = new CheckBox();
		checkBox_16 = new CheckBox();
		checkBox_17 = new CheckBox();
		checkBox_18 = new CheckBox();
		checkBox_19 = new CheckBox();
		checkBox_20 = new CheckBox();
		checkBox_21 = new CheckBox();
		numericUpDown_11 = new NumericUpDown();
		label_27 = new Label();
		groupBox_12 = new GroupBox();
		label_28 = new Label();
		numericUpDown_12 = new NumericUpDown();
		label_29 = new Label();
		numericUpDown_13 = new NumericUpDown();
		label_30 = new Label();
		numericUpDown_14 = new NumericUpDown();
		label_31 = new Label();
		label_32 = new Label();
		label_33 = new Label();
		textBox_3 = new TextBox();
		label_34 = new Label();
		comboBox_7 = new ComboBox();
		label_35 = new Label();
		groupBox_13 = new GroupBox();
		numericUpDown_15 = new NumericUpDown();
		label_36 = new Label();
		checkBox_22 = new CheckBox();
		numericUpDown_16 = new NumericUpDown();
		label_37 = new Label();
		numericUpDown_17 = new NumericUpDown();
		label_38 = new Label();
		dateTimePicker_1 = new DateTimePicker();
		dateTimePicker_2 = new DateTimePicker();
		label_39 = new Label();
		label_40 = new Label();
		timer_0 = new System.Windows.Forms.Timer(icontainer_0);
		checkBox_29 = new CheckBox();
		numericUpDown_22 = new NumericUpDown();
		label_51 = new Label();
		numericUpDown_23 = new NumericUpDown();
		label_52 = new Label();
		panel_0.SuspendLayout();
		tabControl_0.SuspendLayout();
		tabPage_0.SuspendLayout();
		panel_1.SuspendLayout();
		panel_2.SuspendLayout();
		tabControl_1.SuspendLayout();
		tabPage_1.SuspendLayout();
		panel_3.SuspendLayout();
		((ISupportInitialize)dataGridView_1).BeginInit();
		contextMenuStrip_0.SuspendLayout();
		((ISupportInitialize)dataGridView_2).BeginInit();
		((ISupportInitialize)dataGridView_3).BeginInit();
		panel_4.SuspendLayout();
		tabPage_2.SuspendLayout();
		((ISupportInitialize)dataGridView_4).BeginInit();
		((ISupportInitialize)dataGridView_5).BeginInit();
		((ISupportInitialize)dataGridView_6).BeginInit();
		panel_5.SuspendLayout();
		((ISupportInitialize)dataGridView_0).BeginInit();
		contextMenuStrip_1.SuspendLayout();
		tabPage_3.SuspendLayout();
		contextMenuStrip_2.SuspendLayout();
		panel_6.SuspendLayout();
		tabPage_4.SuspendLayout();
		groupBox_18.SuspendLayout();
		((ISupportInitialize)numericUpDown_21).BeginInit();
		groupBox_14.SuspendLayout();
		groupBox_15.SuspendLayout();
		((ISupportInitialize)numericUpDown_18).BeginInit();
		((ISupportInitialize)numericUpDown_19).BeginInit();
		groupBox_16.SuspendLayout();
		groupBox_17.SuspendLayout();
		((ISupportInitialize)numericUpDown_20).BeginInit();
		groupBox_0.SuspendLayout();
		groupBox_1.SuspendLayout();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		groupBox_2.SuspendLayout();
		groupBox_3.SuspendLayout();
		((ISupportInitialize)numericUpDown_2).BeginInit();
		groupBox_4.SuspendLayout();
		groupBox_5.SuspendLayout();
		((ISupportInitialize)numericUpDown_3).BeginInit();
		((ISupportInitialize)numericUpDown_4).BeginInit();
		groupBox_6.SuspendLayout();
		groupBox_7.SuspendLayout();
		((ISupportInitialize)numericUpDown_5).BeginInit();
		groupBox_8.SuspendLayout();
		((ISupportInitialize)numericUpDown_6).BeginInit();
		((ISupportInitialize)numericUpDown_7).BeginInit();
		((ISupportInitialize)numericUpDown_8).BeginInit();
		groupBox_9.SuspendLayout();
		groupBox_10.SuspendLayout();
		((ISupportInitialize)numericUpDown_9).BeginInit();
		((ISupportInitialize)numericUpDown_10).BeginInit();
		groupBox_11.SuspendLayout();
		((ISupportInitialize)numericUpDown_11).BeginInit();
		groupBox_12.SuspendLayout();
		((ISupportInitialize)numericUpDown_12).BeginInit();
		((ISupportInitialize)numericUpDown_13).BeginInit();
		((ISupportInitialize)numericUpDown_14).BeginInit();
		groupBox_13.SuspendLayout();
		((ISupportInitialize)numericUpDown_15).BeginInit();
		((ISupportInitialize)numericUpDown_16).BeginInit();
		((ISupportInitialize)numericUpDown_17).BeginInit();
		((ISupportInitialize)numericUpDown_22).BeginInit();
		((ISupportInitialize)numericUpDown_23).BeginInit();
		SuspendLayout();
		panel_0.Controls.Add(checkBox_0);
		panel_0.Controls.Add(button_0);
		panel_0.Controls.Add(button_1);
		panel_0.Controls.Add(button_2);
		panel_0.Controls.Add(button_3);
		panel_0.Dock = DockStyle.Top;
		panel_0.Location = new Point(0, 0);
		panel_0.Name = Class439.smethod_0(-435341274);
		panel_0.Size = new Size(1817, 38);
		panel_0.TabIndex = 6;
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(371, 12);
		checkBox_0.Name = Class439.smethod_0(-435342536);
		checkBox_0.Size = new Size(110, 17);
		checkBox_0.TabIndex = 5;
		checkBox_0.Text = Class439.smethod_0(-435342584);
		checkBox_0.UseVisualStyleBackColor = true;
		checkBox_0.CheckedChanged += dateTimePicker_2_ValueChanged;
		button_0.Location = new Point(290, 4);
		button_0.Name = Class439.smethod_0(-435342576);
		button_0.Size = new Size(75, 28);
		button_0.TabIndex = 3;
		button_0.Text = Class439.smethod_0(-435342618);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(209, 4);
		button_1.Name = Class439.smethod_0(-435342602);
		button_1.Size = new Size(75, 28);
		button_1.TabIndex = 2;
		button_1.Text = Class439.smethod_0(-435385976);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		button_2.ImageAlign = ContentAlignment.MiddleLeft;
		button_2.ImageList = imageList_0;
		button_2.Location = new Point(126, 4);
		button_2.Name = Class439.smethod_0(-435359968);
		button_2.Size = new Size(77, 28);
		button_2.TabIndex = 1;
		button_2.Text = Class439.smethod_0(-435342652);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		imageList_0.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(Class439.smethod_0(-435342638));
		imageList_0.TransparentColor = Color.Transparent;
		imageList_0.Images.SetKeyName(0, Class439.smethod_0(-435342657));
		button_3.Location = new Point(4, 4);
		button_3.Name = Class439.smethod_0(-435342711);
		button_3.Size = new Size(116, 28);
		button_3.TabIndex = 0;
		button_3.Text = Class439.smethod_0(-435355575);
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		tabControl_0.Controls.Add(tabPage_0);
		tabControl_0.Controls.Add(tabPage_3);
		tabControl_0.Controls.Add(tabPage_4);
		tabControl_0.Dock = DockStyle.Fill;
		tabControl_0.Location = new Point(0, 38);
		tabControl_0.Name = Class439.smethod_0(-435342693);
		tabControl_0.SelectedIndex = 0;
		tabControl_0.Size = new Size(1817, 693);
		tabControl_0.TabIndex = 7;
		tabPage_0.Controls.Add(panel_1);
		tabPage_0.Location = new Point(4, 22);
		tabPage_0.Name = Class439.smethod_0(-435342743);
		tabPage_0.Padding = new Padding(3);
		tabPage_0.Size = new Size(1809, 703);
		tabPage_0.TabIndex = 2;
		tabPage_0.Text = Class439.smethod_0(-435342723);
		tabPage_0.UseVisualStyleBackColor = true;
		panel_1.AutoScroll = true;
		panel_1.AutoSize = true;
		panel_1.Controls.Add(splitter_0);
		panel_1.Controls.Add(splitter_1);
		panel_1.Controls.Add(panel_2);
		panel_1.Controls.Add(dataGridView_0);
		panel_1.Dock = DockStyle.Fill;
		panel_1.Location = new Point(3, 3);
		panel_1.Name = Class439.smethod_0(-435342760);
		panel_1.Size = new Size(1803, 697);
		panel_1.TabIndex = 5;
		splitter_0.Dock = DockStyle.Bottom;
		splitter_0.Location = new Point(0, 694);
		splitter_0.Name = Class439.smethod_0(-435359892);
		splitter_0.Size = new Size(1803, 3);
		splitter_0.TabIndex = 10;
		splitter_0.TabStop = false;
		splitter_1.Dock = DockStyle.Top;
		splitter_1.Location = new Point(0, 320);
		splitter_1.Name = Class439.smethod_0(-435361842);
		splitter_1.Size = new Size(1803, 3);
		splitter_1.TabIndex = 8;
		splitter_1.TabStop = false;
		panel_2.AutoSize = true;
		panel_2.Controls.Add(tabControl_1);
		panel_2.Dock = DockStyle.Fill;
		panel_2.Location = new Point(0, 320);
		panel_2.Name = Class439.smethod_0(-435342763);
		panel_2.Size = new Size(1803, 377);
		panel_2.TabIndex = 7;
		tabControl_1.Alignment = TabAlignment.Bottom;
		tabControl_1.Controls.Add(tabPage_1);
		tabControl_1.Controls.Add(tabPage_2);
		tabControl_1.Dock = DockStyle.Fill;
		tabControl_1.Location = new Point(0, 0);
		tabControl_1.Name = Class439.smethod_0(-435342789);
		tabControl_1.SelectedIndex = 0;
		tabControl_1.Size = new Size(1803, 377);
		tabControl_1.TabIndex = 2;
		tabPage_1.AutoScroll = true;
		tabPage_1.Controls.Add(panel_3);
		tabPage_1.Location = new Point(4, 4);
		tabPage_1.Name = Class439.smethod_0(-435342839);
		tabPage_1.Padding = new Padding(3);
		tabPage_1.Size = new Size(1795, 351);
		tabPage_1.TabIndex = 0;
		tabPage_1.Text = Class439.smethod_0(-435342824);
		tabPage_1.UseVisualStyleBackColor = true;
		panel_3.AutoScroll = true;
		panel_3.Controls.Add(dataGridView_1);
		panel_3.Controls.Add(dataGridView_2);
		panel_3.Controls.Add(dataGridView_3);
		panel_3.Controls.Add(button_4);
		panel_3.Controls.Add(splitter_2);
		panel_3.Controls.Add(panel_4);
		panel_3.Dock = DockStyle.Fill;
		panel_3.Location = new Point(3, 3);
		panel_3.Name = Class439.smethod_0(-435362792);
		panel_3.Size = new Size(1789, 345);
		panel_3.TabIndex = 6;
		dataGridView_1.AllowUserToAddRows = false;
		dataGridView_1.AllowUserToDeleteRows = false;
		dataGridView_1.AllowUserToResizeRows = false;
		dataGridView_1.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_1.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewTextBoxColumn_5, dataGridViewTextBoxColumn_6, dataGridViewTextBoxColumn_7, dataGridViewTextBoxColumn_8, dataGridViewTextBoxColumn_9, dataGridViewTextBoxColumn_10, dataGridViewTextBoxColumn_11, dataGridViewButtonColumn_0);
		dataGridView_1.ContextMenuStrip = contextMenuStrip_0;
		dataGridView_1.Dock = DockStyle.Left;
		dataGridView_1.Location = new Point(1457, 25);
		dataGridView_1.Name = Class439.smethod_0(-435355555);
		dataGridView_1.RowHeadersVisible = false;
		dataGridView_1.RowHeadersWidth = 51;
		dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_1.Size = new Size(710, 303);
		dataGridView_1.TabIndex = 15;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_0.MinimumWidth = 6;
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435355591);
		dataGridViewTextBoxColumn_0.Width = 125;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_1.MinimumWidth = 6;
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435355634);
		dataGridViewTextBoxColumn_1.Width = 111;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_2.MinimumWidth = 6;
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435355623);
		dataGridViewTextBoxColumn_2.Width = 40;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_3.MinimumWidth = 6;
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435354648);
		dataGridViewTextBoxColumn_3.Width = 40;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_4.MinimumWidth = 20;
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435354629);
		dataGridViewTextBoxColumn_4.Width = 80;
		dataGridViewTextBoxColumn_5.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_5.MinimumWidth = 6;
		dataGridViewTextBoxColumn_5.Name = Class439.smethod_0(-435354680);
		dataGridViewTextBoxColumn_5.Width = 55;
		dataGridViewTextBoxColumn_6.HeaderText = Class439.smethod_0(-435376187);
		dataGridViewTextBoxColumn_6.MinimumWidth = 6;
		dataGridViewTextBoxColumn_6.Name = Class439.smethod_0(-435354658);
		dataGridViewTextBoxColumn_6.Width = 50;
		dataGridViewTextBoxColumn_7.HeaderText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_7.MinimumWidth = 6;
		dataGridViewTextBoxColumn_7.Name = Class439.smethod_0(-435354706);
		dataGridViewTextBoxColumn_7.Width = 50;
		dataGridViewTextBoxColumn_8.HeaderText = Class439.smethod_0(-435342025);
		dataGridViewTextBoxColumn_8.MinimumWidth = 6;
		dataGridViewTextBoxColumn_8.Name = Class439.smethod_0(-435354693);
		dataGridViewTextBoxColumn_8.Width = 50;
		dataGridViewTextBoxColumn_9.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_9.MinimumWidth = 6;
		dataGridViewTextBoxColumn_9.Name = Class439.smethod_0(-435354700);
		dataGridViewTextBoxColumn_9.Width = 50;
		dataGridViewTextBoxColumn_10.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_10.MinimumWidth = 6;
		dataGridViewTextBoxColumn_10.Name = Class439.smethod_0(-435354725);
		dataGridViewTextBoxColumn_10.Width = 40;
		dataGridViewTextBoxColumn_11.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_11.MinimumWidth = 6;
		dataGridViewTextBoxColumn_11.Name = Class439.smethod_0(-435354770);
		dataGridViewTextBoxColumn_11.Width = 60;
		dataGridViewButtonColumn_0.HeaderText = string.Empty;
		dataGridViewButtonColumn_0.MinimumWidth = 6;
		dataGridViewButtonColumn_0.Name = Class439.smethod_0(-435354753);
		dataGridViewButtonColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewButtonColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewButtonColumn_0.Visible = false;
		dataGridViewButtonColumn_0.Width = 6;
		contextMenuStrip_0.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[1] { toolStripMenuItem_0 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435342180);
		contextMenuStrip_0.Size = new Size(118, 26);
		toolStripMenuItem_0.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_0.Size = new Size(117, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_0.Click += toolStripMenuItem_0_Click;
		dataGridView_2.AllowUserToAddRows = false;
		dataGridView_2.AllowUserToDeleteRows = false;
		dataGridView_2.AllowUserToResizeRows = false;
		dataGridView_2.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_2.Columns.AddRange(dataGridViewTextBoxColumn_12, dataGridViewTextBoxColumn_13, dataGridViewTextBoxColumn_14, dataGridViewTextBoxColumn_15, dataGridViewTextBoxColumn_16, dataGridViewTextBoxColumn_17, dataGridViewTextBoxColumn_18, dataGridViewTextBoxColumn_19, dataGridViewTextBoxColumn_20, dataGridViewTextBoxColumn_21, dataGridViewTextBoxColumn_22, dataGridViewTextBoxColumn_23, dataGridViewButtonColumn_1);
		dataGridView_2.ContextMenuStrip = contextMenuStrip_0;
		dataGridView_2.Dock = DockStyle.Left;
		dataGridView_2.Location = new Point(747, 25);
		dataGridView_2.Name = Class439.smethod_0(-435341844);
		dataGridView_2.RowHeadersVisible = false;
		dataGridView_2.RowHeadersWidth = 51;
		dataGridView_2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_2.Size = new Size(710, 303);
		dataGridView_2.TabIndex = 14;
		dataGridViewTextBoxColumn_12.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_12.MinimumWidth = 6;
		dataGridViewTextBoxColumn_12.Name = Class439.smethod_0(-435341883);
		dataGridViewTextBoxColumn_12.Width = 125;
		dataGridViewTextBoxColumn_13.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_13.MinimumWidth = 6;
		dataGridViewTextBoxColumn_13.Name = Class439.smethod_0(-435341910);
		dataGridViewTextBoxColumn_13.Width = 111;
		dataGridViewTextBoxColumn_14.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_14.MinimumWidth = 6;
		dataGridViewTextBoxColumn_14.Name = Class439.smethod_0(-435341915);
		dataGridViewTextBoxColumn_14.Width = 40;
		dataGridViewTextBoxColumn_15.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_15.MinimumWidth = 6;
		dataGridViewTextBoxColumn_15.Name = Class439.smethod_0(-435341949);
		dataGridViewTextBoxColumn_15.Width = 40;
		dataGridViewTextBoxColumn_16.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_16.MinimumWidth = 20;
		dataGridViewTextBoxColumn_16.Name = Class439.smethod_0(-435341969);
		dataGridViewTextBoxColumn_16.Width = 80;
		dataGridViewTextBoxColumn_17.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_17.MinimumWidth = 6;
		dataGridViewTextBoxColumn_17.Name = Class439.smethod_0(-435342002);
		dataGridViewTextBoxColumn_17.Width = 55;
		dataGridViewTextBoxColumn_18.HeaderText = Class439.smethod_0(-435376187);
		dataGridViewTextBoxColumn_18.MinimumWidth = 6;
		dataGridViewTextBoxColumn_18.Name = Class439.smethod_0(-435341988);
		dataGridViewTextBoxColumn_18.Width = 50;
		dataGridViewTextBoxColumn_19.HeaderText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_19.MinimumWidth = 6;
		dataGridViewTextBoxColumn_19.Name = Class439.smethod_0(-435342022);
		dataGridViewTextBoxColumn_19.Width = 50;
		dataGridViewTextBoxColumn_20.HeaderText = Class439.smethod_0(-435342025);
		dataGridViewTextBoxColumn_20.MinimumWidth = 6;
		dataGridViewTextBoxColumn_20.Name = Class439.smethod_0(-435342067);
		dataGridViewTextBoxColumn_20.Width = 50;
		dataGridViewTextBoxColumn_21.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_21.MinimumWidth = 6;
		dataGridViewTextBoxColumn_21.Name = Class439.smethod_0(-435342104);
		dataGridViewTextBoxColumn_21.Width = 50;
		dataGridViewTextBoxColumn_22.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_22.MinimumWidth = 6;
		dataGridViewTextBoxColumn_22.Name = Class439.smethod_0(-435342129);
		dataGridViewTextBoxColumn_22.Width = 40;
		dataGridViewTextBoxColumn_23.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_23.MinimumWidth = 6;
		dataGridViewTextBoxColumn_23.Name = Class439.smethod_0(-435342161);
		dataGridViewTextBoxColumn_23.Width = 60;
		dataGridViewButtonColumn_1.HeaderText = string.Empty;
		dataGridViewButtonColumn_1.MinimumWidth = 6;
		dataGridViewButtonColumn_1.Name = Class439.smethod_0(-435342148);
		dataGridViewButtonColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewButtonColumn_1.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewButtonColumn_1.Visible = false;
		dataGridViewButtonColumn_1.Width = 6;
		dataGridView_3.AllowUserToAddRows = false;
		dataGridView_3.AllowUserToDeleteRows = false;
		dataGridView_3.AllowUserToResizeRows = false;
		dataGridView_3.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_3.Columns.AddRange(dataGridViewTextBoxColumn_24, dataGridViewTextBoxColumn_25, dataGridViewTextBoxColumn_26, dataGridViewTextBoxColumn_27, dataGridViewTextBoxColumn_28, dataGridViewTextBoxColumn_29, dataGridViewTextBoxColumn_30, dataGridViewTextBoxColumn_31, dataGridViewTextBoxColumn_32, dataGridViewTextBoxColumn_33, dataGridViewTextBoxColumn_34, dataGridViewTextBoxColumn_35, dataGridViewButtonColumn_2);
		dataGridView_3.ContextMenuStrip = contextMenuStrip_0;
		dataGridView_3.Dock = DockStyle.Left;
		dataGridView_3.Location = new Point(39, 25);
		dataGridView_3.Name = Class439.smethod_0(-435342271);
		dataGridView_3.RowHeadersVisible = false;
		dataGridView_3.RowHeadersWidth = 51;
		dataGridView_3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_3.Size = new Size(708, 303);
		dataGridView_3.TabIndex = 13;
		dataGridViewTextBoxColumn_24.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_24.MinimumWidth = 6;
		dataGridViewTextBoxColumn_24.Name = Class439.smethod_0(-435342291);
		dataGridViewTextBoxColumn_24.Width = 125;
		dataGridViewTextBoxColumn_25.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_25.MinimumWidth = 6;
		dataGridViewTextBoxColumn_25.Name = Class439.smethod_0(-435342286);
		dataGridViewTextBoxColumn_25.Width = 111;
		dataGridViewTextBoxColumn_26.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_26.MinimumWidth = 6;
		dataGridViewTextBoxColumn_26.Name = Class439.smethod_0(-435342323);
		dataGridViewTextBoxColumn_26.Width = 40;
		dataGridViewTextBoxColumn_27.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_27.MinimumWidth = 6;
		dataGridViewTextBoxColumn_27.Name = Class439.smethod_0(-435342308);
		dataGridViewTextBoxColumn_27.Width = 40;
		dataGridViewTextBoxColumn_28.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_28.MinimumWidth = 20;
		dataGridViewTextBoxColumn_28.Name = Class439.smethod_0(-435341329);
		dataGridViewTextBoxColumn_28.Width = 80;
		dataGridViewTextBoxColumn_29.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_29.MinimumWidth = 6;
		dataGridViewTextBoxColumn_29.Name = Class439.smethod_0(-435341316);
		dataGridViewTextBoxColumn_29.Width = 55;
		dataGridViewTextBoxColumn_30.HeaderText = Class439.smethod_0(-435376187);
		dataGridViewTextBoxColumn_30.MinimumWidth = 6;
		dataGridViewTextBoxColumn_30.Name = Class439.smethod_0(-435341374);
		dataGridViewTextBoxColumn_30.Width = 50;
		dataGridViewTextBoxColumn_31.HeaderText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_31.MinimumWidth = 6;
		dataGridViewTextBoxColumn_31.Name = Class439.smethod_0(-435341358);
		dataGridViewTextBoxColumn_31.Width = 50;
		dataGridViewTextBoxColumn_32.HeaderText = Class439.smethod_0(-435342025);
		dataGridViewTextBoxColumn_32.MinimumWidth = 6;
		dataGridViewTextBoxColumn_32.Name = Class439.smethod_0(-435341393);
		dataGridViewTextBoxColumn_32.Width = 50;
		dataGridViewTextBoxColumn_33.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_33.MinimumWidth = 6;
		dataGridViewTextBoxColumn_33.Name = Class439.smethod_0(-435341384);
		dataGridViewTextBoxColumn_33.Width = 50;
		dataGridViewTextBoxColumn_34.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_34.MinimumWidth = 6;
		dataGridViewTextBoxColumn_34.Name = Class439.smethod_0(-435341425);
		dataGridViewTextBoxColumn_34.Width = 40;
		dataGridViewTextBoxColumn_35.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_35.MinimumWidth = 6;
		dataGridViewTextBoxColumn_35.Name = Class439.smethod_0(-435341422);
		dataGridViewTextBoxColumn_35.Width = 60;
		dataGridViewButtonColumn_2.HeaderText = string.Empty;
		dataGridViewButtonColumn_2.MinimumWidth = 6;
		dataGridViewButtonColumn_2.Name = Class439.smethod_0(-435341469);
		dataGridViewButtonColumn_2.Resizable = DataGridViewTriState.True;
		dataGridViewButtonColumn_2.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewButtonColumn_2.Visible = false;
		dataGridViewButtonColumn_2.Width = 6;
		button_4.Cursor = Cursors.Hand;
		button_4.Dock = DockStyle.Left;
		button_4.Location = new Point(3, 25);
		button_4.Name = Class439.smethod_0(-435354785);
		button_4.Size = new Size(36, 303);
		button_4.TabIndex = 12;
		button_4.Text = Class439.smethod_0(-435355547);
		button_4.UseVisualStyleBackColor = true;
		button_4.Click += button_4_Click;
		splitter_2.Location = new Point(0, 25);
		splitter_2.Name = Class439.smethod_0(-435342223);
		splitter_2.Size = new Size(3, 303);
		splitter_2.TabIndex = 10;
		splitter_2.TabStop = false;
		panel_4.BorderStyle = BorderStyle.FixedSingle;
		panel_4.Controls.Add(label_48);
		panel_4.Controls.Add(label_0);
		panel_4.Controls.Add(label_1);
		panel_4.Dock = DockStyle.Top;
		panel_4.Location = new Point(0, 0);
		panel_4.Name = Class439.smethod_0(-435341450);
		panel_4.Size = new Size(2167, 25);
		panel_4.TabIndex = 7;
		label_48.AutoSize = true;
		label_48.Location = new Point(1462, 4);
		label_48.Name = Class439.smethod_0(-435354839);
		label_48.Size = new Size(95, 13);
		label_48.TabIndex = 4;
		label_48.Text = Class439.smethod_0(-435341524);
		label_0.AutoSize = true;
		label_0.Location = new Point(753, 4);
		label_0.Name = Class439.smethod_0(-435341499);
		label_0.Size = new Size(95, 13);
		label_0.TabIndex = 3;
		label_0.Text = Class439.smethod_0(-435341524);
		label_1.AutoSize = true;
		label_1.Location = new Point(3, 4);
		label_1.Name = Class439.smethod_0(-435341516);
		label_1.Size = new Size(95, 13);
		label_1.TabIndex = 2;
		label_1.Text = Class439.smethod_0(-435341524);
		tabPage_2.AutoScroll = true;
		tabPage_2.Controls.Add(dataGridView_4);
		tabPage_2.Controls.Add(dataGridView_5);
		tabPage_2.Controls.Add(dataGridView_6);
		tabPage_2.Controls.Add(button_5);
		tabPage_2.Controls.Add(splitter_3);
		tabPage_2.Controls.Add(panel_5);
		tabPage_2.Location = new Point(4, 4);
		tabPage_2.Name = Class439.smethod_0(-435341537);
		tabPage_2.Padding = new Padding(3);
		tabPage_2.Size = new Size(1795, 351);
		tabPage_2.TabIndex = 1;
		tabPage_2.Text = Class439.smethod_0(-435341600);
		tabPage_2.UseVisualStyleBackColor = true;
		dataGridView_4.AllowUserToAddRows = false;
		dataGridView_4.AllowUserToDeleteRows = false;
		dataGridView_4.AllowUserToResizeRows = false;
		dataGridView_4.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_4.Columns.AddRange(dataGridViewTextBoxColumn_36, dataGridViewTextBoxColumn_37, dataGridViewTextBoxColumn_38, dataGridViewTextBoxColumn_39, dataGridViewTextBoxColumn_40, dataGridViewTextBoxColumn_41, dataGridViewTextBoxColumn_42, dataGridViewTextBoxColumn_43, dataGridViewTextBoxColumn_44, dataGridViewTextBoxColumn_45, dataGridViewTextBoxColumn_46, dataGridViewTextBoxColumn_47, dataGridViewTextBoxColumn_48, dataGridViewTextBoxColumn_49);
		dataGridView_4.Dock = DockStyle.Left;
		dataGridView_4.Location = new Point(1338, 28);
		dataGridView_4.Name = Class439.smethod_0(-435354832);
		dataGridView_4.RowHeadersVisible = false;
		dataGridView_4.RowHeadersWidth = 51;
		dataGridView_4.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_4.Size = new Size(876, 303);
		dataGridView_4.TabIndex = 16;
		dataGridViewTextBoxColumn_36.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_36.MinimumWidth = 6;
		dataGridViewTextBoxColumn_36.Name = Class439.smethod_0(-435354852);
		dataGridViewTextBoxColumn_36.Width = 125;
		dataGridViewTextBoxColumn_37.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_37.MinimumWidth = 6;
		dataGridViewTextBoxColumn_37.Name = Class439.smethod_0(-435354899);
		dataGridViewTextBoxColumn_37.Width = 111;
		dataGridViewTextBoxColumn_38.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_38.MinimumWidth = 6;
		dataGridViewTextBoxColumn_38.Name = Class439.smethod_0(-435354884);
		dataGridViewTextBoxColumn_38.Width = 40;
		dataGridViewTextBoxColumn_39.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_39.MinimumWidth = 6;
		dataGridViewTextBoxColumn_39.Name = Class439.smethod_0(-435354929);
		dataGridViewTextBoxColumn_39.Width = 40;
		dataGridViewTextBoxColumn_40.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_40.MinimumWidth = 20;
		dataGridViewTextBoxColumn_40.Name = Class439.smethod_0(-435354914);
		dataGridViewTextBoxColumn_40.Width = 80;
		dataGridViewTextBoxColumn_41.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_41.MinimumWidth = 6;
		dataGridViewTextBoxColumn_41.Name = Class439.smethod_0(-435354961);
		dataGridViewTextBoxColumn_41.Width = 55;
		dataGridViewTextBoxColumn_42.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_42.MinimumWidth = 6;
		dataGridViewTextBoxColumn_42.Name = Class439.smethod_0(-435354947);
		dataGridViewTextBoxColumn_42.Width = 80;
		dataGridViewTextBoxColumn_43.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_43.MinimumWidth = 6;
		dataGridViewTextBoxColumn_43.Name = Class439.smethod_0(-435354995);
		dataGridViewTextBoxColumn_43.Width = 50;
		dataGridViewTextBoxColumn_44.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_44.MinimumWidth = 6;
		dataGridViewTextBoxColumn_44.Name = Class439.smethod_0(-435354988);
		dataGridViewTextBoxColumn_44.Width = 40;
		dataGridViewTextBoxColumn_45.HeaderText = Class439.smethod_0(-435341795);
		dataGridViewTextBoxColumn_45.MinimumWidth = 6;
		dataGridViewTextBoxColumn_45.Name = Class439.smethod_0(-435355016);
		dataGridViewTextBoxColumn_45.Width = 111;
		dataGridViewTextBoxColumn_46.HeaderText = Class439.smethod_0(-435340810);
		dataGridViewTextBoxColumn_46.MinimumWidth = 6;
		dataGridViewTextBoxColumn_46.Name = Class439.smethod_0(-435355060);
		dataGridViewTextBoxColumn_46.Width = 80;
		dataGridViewTextBoxColumn_47.HeaderText = Class439.smethod_0(-435340887);
		dataGridViewTextBoxColumn_47.MinimumWidth = 6;
		dataGridViewTextBoxColumn_47.Name = Class439.smethod_0(-435355055);
		dataGridViewTextBoxColumn_47.Width = 50;
		dataGridViewTextBoxColumn_48.HeaderText = Class439.smethod_0(-435340926);
		dataGridViewTextBoxColumn_48.MinimumWidth = 6;
		dataGridViewTextBoxColumn_48.Name = Class439.smethod_0(-435355077);
		dataGridViewTextBoxColumn_48.Width = 40;
		dataGridViewTextBoxColumn_49.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_49.MinimumWidth = 6;
		dataGridViewTextBoxColumn_49.Name = Class439.smethod_0(-435355124);
		dataGridViewTextBoxColumn_49.Width = 60;
		dataGridView_5.AllowUserToAddRows = false;
		dataGridView_5.AllowUserToDeleteRows = false;
		dataGridView_5.AllowUserToResizeRows = false;
		dataGridView_5.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_5.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_5.Columns.AddRange(dataGridViewTextBoxColumn_50, dataGridViewTextBoxColumn_51, dataGridViewTextBoxColumn_52, dataGridViewTextBoxColumn_53, dataGridViewTextBoxColumn_54, dataGridViewTextBoxColumn_55, dataGridViewTextBoxColumn_56, dataGridViewTextBoxColumn_57, dataGridViewTextBoxColumn_58, dataGridViewTextBoxColumn_59, dataGridViewTextBoxColumn_60, dataGridViewTextBoxColumn_61, dataGridViewTextBoxColumn_62, dataGridViewTextBoxColumn_63);
		dataGridView_5.Dock = DockStyle.Left;
		dataGridView_5.Location = new Point(699, 28);
		dataGridView_5.Name = Class439.smethod_0(-435341580);
		dataGridView_5.RowHeadersVisible = false;
		dataGridView_5.RowHeadersWidth = 51;
		dataGridView_5.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_5.Size = new Size(639, 303);
		dataGridView_5.TabIndex = 15;
		dataGridViewTextBoxColumn_50.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_50.MinimumWidth = 6;
		dataGridViewTextBoxColumn_50.Name = Class439.smethod_0(-435341616);
		dataGridViewTextBoxColumn_50.Width = 125;
		dataGridViewTextBoxColumn_51.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_51.MinimumWidth = 6;
		dataGridViewTextBoxColumn_51.Name = Class439.smethod_0(-435341647);
		dataGridViewTextBoxColumn_51.Width = 111;
		dataGridViewTextBoxColumn_52.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_52.MinimumWidth = 6;
		dataGridViewTextBoxColumn_52.Name = Class439.smethod_0(-435341696);
		dataGridViewTextBoxColumn_52.Width = 40;
		dataGridViewTextBoxColumn_53.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_53.MinimumWidth = 6;
		dataGridViewTextBoxColumn_53.Name = Class439.smethod_0(-435341677);
		dataGridViewTextBoxColumn_53.Width = 40;
		dataGridViewTextBoxColumn_54.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_54.MinimumWidth = 20;
		dataGridViewTextBoxColumn_54.Name = Class439.smethod_0(-435341726);
		dataGridViewTextBoxColumn_54.Width = 80;
		dataGridViewTextBoxColumn_55.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_55.MinimumWidth = 6;
		dataGridViewTextBoxColumn_55.Name = Class439.smethod_0(-435341709);
		dataGridViewTextBoxColumn_55.Width = 55;
		dataGridViewTextBoxColumn_56.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_56.MinimumWidth = 6;
		dataGridViewTextBoxColumn_56.Name = Class439.smethod_0(-435341738);
		dataGridViewTextBoxColumn_56.Width = 80;
		dataGridViewTextBoxColumn_57.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_57.MinimumWidth = 6;
		dataGridViewTextBoxColumn_57.Name = Class439.smethod_0(-435341786);
		dataGridViewTextBoxColumn_57.Width = 50;
		dataGridViewTextBoxColumn_58.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_58.MinimumWidth = 6;
		dataGridViewTextBoxColumn_58.Name = Class439.smethod_0(-435341815);
		dataGridViewTextBoxColumn_58.Width = 40;
		dataGridViewTextBoxColumn_59.HeaderText = Class439.smethod_0(-435341795);
		dataGridViewTextBoxColumn_59.MinimumWidth = 6;
		dataGridViewTextBoxColumn_59.Name = Class439.smethod_0(-435340830);
		dataGridViewTextBoxColumn_59.Width = 111;
		dataGridViewTextBoxColumn_60.HeaderText = Class439.smethod_0(-435340810);
		dataGridViewTextBoxColumn_60.MinimumWidth = 6;
		dataGridViewTextBoxColumn_60.Name = Class439.smethod_0(-435340860);
		dataGridViewTextBoxColumn_60.Width = 80;
		dataGridViewTextBoxColumn_61.HeaderText = Class439.smethod_0(-435340887);
		dataGridViewTextBoxColumn_61.MinimumWidth = 6;
		dataGridViewTextBoxColumn_61.Name = Class439.smethod_0(-435340872);
		dataGridViewTextBoxColumn_61.Width = 50;
		dataGridViewTextBoxColumn_62.HeaderText = Class439.smethod_0(-435340926);
		dataGridViewTextBoxColumn_62.MinimumWidth = 6;
		dataGridViewTextBoxColumn_62.Name = Class439.smethod_0(-435340909);
		dataGridViewTextBoxColumn_62.Width = 40;
		dataGridViewTextBoxColumn_63.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_63.MinimumWidth = 6;
		dataGridViewTextBoxColumn_63.Name = Class439.smethod_0(-435340956);
		dataGridViewTextBoxColumn_63.Width = 60;
		dataGridView_6.AllowUserToAddRows = false;
		dataGridView_6.AllowUserToDeleteRows = false;
		dataGridView_6.AllowUserToResizeRows = false;
		dataGridView_6.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_6.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_6.Columns.AddRange(dataGridViewTextBoxColumn_64, dataGridViewTextBoxColumn_65, dataGridViewTextBoxColumn_66, dataGridViewTextBoxColumn_67, dataGridViewTextBoxColumn_68, dataGridViewTextBoxColumn_69, dataGridViewTextBoxColumn_70, dataGridViewTextBoxColumn_71, dataGridViewTextBoxColumn_72, dataGridViewTextBoxColumn_73, dataGridViewTextBoxColumn_74, dataGridViewTextBoxColumn_75, dataGridViewTextBoxColumn_76, dataGridViewTextBoxColumn_77);
		dataGridView_6.Dock = DockStyle.Left;
		dataGridView_6.Location = new Point(42, 28);
		dataGridView_6.Name = Class439.smethod_0(-435340987);
		dataGridView_6.RowHeadersVisible = false;
		dataGridView_6.RowHeadersWidth = 51;
		dataGridView_6.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_6.Size = new Size(657, 303);
		dataGridView_6.TabIndex = 14;
		dataGridViewTextBoxColumn_64.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_64.MinimumWidth = 6;
		dataGridViewTextBoxColumn_64.Name = Class439.smethod_0(-435341023);
		dataGridViewTextBoxColumn_64.Width = 125;
		dataGridViewTextBoxColumn_65.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_65.MinimumWidth = 6;
		dataGridViewTextBoxColumn_65.Name = Class439.smethod_0(-435341002);
		dataGridViewTextBoxColumn_65.Width = 111;
		dataGridViewTextBoxColumn_66.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_66.MinimumWidth = 6;
		dataGridViewTextBoxColumn_66.Name = Class439.smethod_0(-435341055);
		dataGridViewTextBoxColumn_66.Width = 40;
		dataGridViewTextBoxColumn_67.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_67.MinimumWidth = 6;
		dataGridViewTextBoxColumn_67.Name = Class439.smethod_0(-435341040);
		dataGridViewTextBoxColumn_67.Width = 40;
		dataGridViewTextBoxColumn_68.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_68.MinimumWidth = 20;
		dataGridViewTextBoxColumn_68.Name = Class439.smethod_0(-435341085);
		dataGridViewTextBoxColumn_68.Width = 80;
		dataGridViewTextBoxColumn_69.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_69.MinimumWidth = 6;
		dataGridViewTextBoxColumn_69.Name = Class439.smethod_0(-435341072);
		dataGridViewTextBoxColumn_69.Width = 55;
		dataGridViewTextBoxColumn_70.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_70.MinimumWidth = 6;
		dataGridViewTextBoxColumn_70.Name = Class439.smethod_0(-435341114);
		dataGridViewTextBoxColumn_70.Width = 80;
		dataGridViewTextBoxColumn_71.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_71.MinimumWidth = 6;
		dataGridViewTextBoxColumn_71.Name = Class439.smethod_0(-435341098);
		dataGridViewTextBoxColumn_71.Width = 50;
		dataGridViewTextBoxColumn_72.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_72.MinimumWidth = 6;
		dataGridViewTextBoxColumn_72.Name = Class439.smethod_0(-435341127);
		dataGridViewTextBoxColumn_72.Width = 40;
		dataGridViewTextBoxColumn_73.HeaderText = Class439.smethod_0(-435341795);
		dataGridViewTextBoxColumn_73.MinimumWidth = 6;
		dataGridViewTextBoxColumn_73.Name = Class439.smethod_0(-435341171);
		dataGridViewTextBoxColumn_73.Width = 111;
		dataGridViewTextBoxColumn_74.HeaderText = Class439.smethod_0(-435340810);
		dataGridViewTextBoxColumn_74.MinimumWidth = 6;
		dataGridViewTextBoxColumn_74.Name = Class439.smethod_0(-435341167);
		dataGridViewTextBoxColumn_74.Width = 80;
		dataGridViewTextBoxColumn_75.HeaderText = Class439.smethod_0(-435340887);
		dataGridViewTextBoxColumn_75.MinimumWidth = 6;
		dataGridViewTextBoxColumn_75.Name = Class439.smethod_0(-435341190);
		dataGridViewTextBoxColumn_75.Width = 50;
		dataGridViewTextBoxColumn_76.HeaderText = Class439.smethod_0(-435340926);
		dataGridViewTextBoxColumn_76.MinimumWidth = 6;
		dataGridViewTextBoxColumn_76.Name = Class439.smethod_0(-435341236);
		dataGridViewTextBoxColumn_76.Width = 40;
		dataGridViewTextBoxColumn_77.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_77.MinimumWidth = 6;
		dataGridViewTextBoxColumn_77.Name = Class439.smethod_0(-435341231);
		dataGridViewTextBoxColumn_77.Width = 60;
		button_5.Cursor = Cursors.Hand;
		button_5.Dock = DockStyle.Left;
		button_5.Location = new Point(6, 28);
		button_5.Name = Class439.smethod_0(-435355107);
		button_5.Size = new Size(36, 303);
		button_5.TabIndex = 13;
		button_5.Text = Class439.smethod_0(-435355547);
		button_5.UseVisualStyleBackColor = true;
		button_5.Click += button_5_Click;
		splitter_3.Location = new Point(3, 28);
		splitter_3.Name = Class439.smethod_0(-435340939);
		splitter_3.Size = new Size(3, 303);
		splitter_3.TabIndex = 11;
		splitter_3.TabStop = false;
		panel_5.BorderStyle = BorderStyle.FixedSingle;
		panel_5.Controls.Add(label_49);
		panel_5.Controls.Add(label_2);
		panel_5.Controls.Add(label_3);
		panel_5.Dock = DockStyle.Top;
		panel_5.Location = new Point(3, 3);
		panel_5.Name = Class439.smethod_0(-435386940);
		panel_5.Size = new Size(2208, 25);
		panel_5.TabIndex = 8;
		label_49.AutoSize = true;
		label_49.Location = new Point(1342, 5);
		label_49.Name = Class439.smethod_0(-435354129);
		label_49.Size = new Size(89, 13);
		label_49.TabIndex = 4;
		label_49.Text = Class439.smethod_0(-435341286);
		label_2.AutoSize = true;
		label_2.Location = new Point(692, 5);
		label_2.Name = Class439.smethod_0(-435341261);
		label_2.Size = new Size(89, 13);
		label_2.TabIndex = 3;
		label_2.Text = Class439.smethod_0(-435341286);
		label_3.AutoSize = true;
		label_3.Location = new Point(3, 5);
		label_3.Name = Class439.smethod_0(-435340318);
		label_3.Size = new Size(89, 13);
		label_3.TabIndex = 2;
		label_3.Text = Class439.smethod_0(-435341286);
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewCheckBoxColumn_0, dataGridViewComboBoxColumn_0, dataGridViewTextBoxColumn_78, dataGridViewTextBoxColumn_79, dataGridViewTextBoxColumn_80, dataGridViewTextBoxColumn_81, dataGridViewComboBoxColumn_1, dataGridViewCheckBoxColumn_1, dataGridViewTextBoxColumn_82, dataGridViewTextBoxColumn_83, dataGridViewTextBoxColumn_84, dataGridViewTextBoxColumn_85, dataGridViewTextBoxColumn_86, dataGridViewTextBoxColumn_87, dataGridViewTextBoxColumn_88, dataGridViewTextBoxColumn_89, dataGridViewTextBoxColumn_90, dataGridViewComboBoxColumn_2, dataGridViewTextBoxColumn_91, dataGridViewTextBoxColumn_92, dataGridViewTextBoxColumn_93, dataGridViewTextBoxColumn_94, dataGridViewTextBoxColumn_95, dataGridViewTextBoxColumn_96, dataGridViewTextBoxColumn_97, dataGridViewComboBoxColumn_3, dataGridViewComboBoxColumn_4, dataGridViewCheckBoxColumn_2, dataGridViewTextBoxColumn_98, dataGridViewTextBoxColumn_99, dataGridViewTextBoxColumn_100, dataGridViewTextBoxColumn_101, dataGridViewTextBoxColumn_102, dataGridViewTextBoxColumn_103, dataGridViewTextBoxColumn_104, dataGridViewTextBoxColumn_105, dataGridViewTextBoxColumn_106, dataGridViewTextBoxColumn_107, dataGridViewTextBoxColumn_108, dataGridViewTextBoxColumn_109, dataGridViewTextBoxColumn_110, dataGridViewTextBoxColumn_111, dataGridViewCheckBoxColumn_3, dataGridViewTextBoxColumn_112, dataGridViewTextBoxColumn_113, dataGridViewTextBoxColumn_114, dataGridViewTextBoxColumn_115, dataGridViewTextBoxColumn_116, dataGridViewTextBoxColumn_117, dataGridViewTextBoxColumn_118, dataGridViewTextBoxColumn_119, dataGridViewTextBoxColumn_120, dataGridViewTextBoxColumn_121, dataGridViewTextBoxColumn_122, dataGridViewTextBoxColumn_123, dataGridViewTextBoxColumn_124, dataGridViewTextBoxColumn_125);
		dataGridView_0.ContextMenuStrip = contextMenuStrip_1;
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = SystemColors.Window;
		dataGridViewCellStyle.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.False;
		dataGridView_0.DefaultCellStyle = dataGridViewCellStyle;
		dataGridView_0.Dock = DockStyle.Top;
		dataGridView_0.GridColor = SystemColors.ButtonHighlight;
		dataGridView_0.Location = new Point(0, 0);
		dataGridView_0.MultiSelect = false;
		dataGridView_0.Name = Class439.smethod_0(-435340299);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.RowHeadersWidth = 51;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.ShowCellToolTips = false;
		dataGridView_0.Size = new Size(1803, 320);
		dataGridView_0.TabIndex = 5;
		dataGridView_0.CellContentClick += dataGridView_0_CellContentClick;
		dataGridView_0.CellValidated += dataGridView_0_CellValidated;
		dataGridView_0.CellValidating += dataGridView_0_CellValidating;
		dataGridView_0.CellValueChanged += dataGridView_0_CellValueChanged;
		dataGridView_0.EditingControlShowing += dataGridView_0_EditingControlShowing;
		dataGridViewCheckBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewCheckBoxColumn_0.Frozen = true;
		dataGridViewCheckBoxColumn_0.HeaderText = Class439.smethod_0(-435340321);
		dataGridViewCheckBoxColumn_0.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_0.Name = Class439.smethod_0(-435361946);
		dataGridViewCheckBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_0.Width = 50;
		dataGridViewComboBoxColumn_0.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
		dataGridViewComboBoxColumn_0.Frozen = true;
		dataGridViewComboBoxColumn_0.HeaderText = Class439.smethod_0(-435359983);
		dataGridViewComboBoxColumn_0.Items.AddRange(Class439.smethod_0(-435340375), Class439.smethod_0(-435340358), Class439.smethod_0(-435340361), Class439.smethod_0(-435340416), Class439.smethod_0(-435340387), Class439.smethod_0(-435340434), Class439.smethod_0(-435340421), Class439.smethod_0(-435340428), Class439.smethod_0(-435340479), Class439.smethod_0(-435340462), Class439.smethod_0(-435340497), Class439.smethod_0(-435340488), Class439.smethod_0(-435340491), Class439.smethod_0(-435340538), Class439.smethod_0(-435340525), Class439.smethod_0(-435340564), Class439.smethod_0(-435340551), Class439.smethod_0(-435340598), Class439.smethod_0(-435340601), Class439.smethod_0(-435340592), Class439.smethod_0(-435340627), Class439.smethod_0(-435340610), Class439.smethod_0(-435340661), Class439.smethod_0(-435340665), Class439.smethod_0(-435340654), Class439.smethod_0(-435340696), Class439.smethod_0(-435340697), Class439.smethod_0(-435340675), Class439.smethod_0(-435340725), Class439.smethod_0(-435340729), Class439.smethod_0(-435340714), Class439.smethod_0(-435340766), Class439.smethod_0(-435340743), Class439.smethod_0(-435340790), Class439.smethod_0(-435340793), Class439.smethod_0(-435340784), Class439.smethod_0(-435339795));
		dataGridViewComboBoxColumn_0.MinimumWidth = 6;
		dataGridViewComboBoxColumn_0.Name = Class439.smethod_0(-435339778);
		dataGridViewComboBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_0.Width = 125;
		dataGridViewTextBoxColumn_78.Frozen = true;
		dataGridViewTextBoxColumn_78.HeaderText = Class439.smethod_0(-435354122);
		dataGridViewTextBoxColumn_78.MinimumWidth = 6;
		dataGridViewTextBoxColumn_78.Name = Class439.smethod_0(-435354171);
		dataGridViewTextBoxColumn_78.Width = 125;
		dataGridViewTextBoxColumn_79.Frozen = true;
		dataGridViewTextBoxColumn_79.HeaderText = Class439.smethod_0(-435354199);
		dataGridViewTextBoxColumn_79.MinimumWidth = 6;
		dataGridViewTextBoxColumn_79.Name = Class439.smethod_0(-435354178);
		dataGridViewTextBoxColumn_79.Width = 40;
		dataGridViewTextBoxColumn_80.Frozen = true;
		dataGridViewTextBoxColumn_80.HeaderText = Class439.smethod_0(-435354225);
		dataGridViewTextBoxColumn_80.MinimumWidth = 6;
		dataGridViewTextBoxColumn_80.Name = Class439.smethod_0(-435354212);
		dataGridViewTextBoxColumn_80.Resizable = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_80.Width = 40;
		dataGridViewTextBoxColumn_81.Frozen = true;
		dataGridViewTextBoxColumn_81.HeaderText = Class439.smethod_0(-435354259);
		dataGridViewTextBoxColumn_81.MinimumWidth = 6;
		dataGridViewTextBoxColumn_81.Name = Class439.smethod_0(-435354254);
		dataGridViewTextBoxColumn_81.Width = 40;
		dataGridViewComboBoxColumn_1.Frozen = true;
		dataGridViewComboBoxColumn_1.HeaderText = Class439.smethod_0(-435340000);
		dataGridViewComboBoxColumn_1.MinimumWidth = 6;
		dataGridViewComboBoxColumn_1.Name = Class439.smethod_0(-435339971);
		dataGridViewComboBoxColumn_1.Width = 50;
		dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle2.NullValue = false;
		dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_1.DefaultCellStyle = dataGridViewCellStyle2;
		dataGridViewCheckBoxColumn_1.Frozen = true;
		dataGridViewCheckBoxColumn_1.HeaderText = Class439.smethod_0(-435350528);
		dataGridViewCheckBoxColumn_1.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_1.Name = Class439.smethod_0(-435354301);
		dataGridViewCheckBoxColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_1.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_1.Width = 45;
		dataGridViewTextBoxColumn_82.Frozen = true;
		dataGridViewTextBoxColumn_82.HeaderText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_82.MinimumWidth = 6;
		dataGridViewTextBoxColumn_82.Name = Class439.smethod_0(-435354288);
		dataGridViewTextBoxColumn_82.ToolTipText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_82.Width = 40;
		dataGridViewTextBoxColumn_83.Frozen = true;
		dataGridViewTextBoxColumn_83.HeaderText = Class439.smethod_0(-435342025);
		dataGridViewTextBoxColumn_83.MinimumWidth = 20;
		dataGridViewTextBoxColumn_83.Name = Class439.smethod_0(-435354321);
		dataGridViewTextBoxColumn_83.Width = 40;
		dataGridViewTextBoxColumn_84.Frozen = true;
		dataGridViewTextBoxColumn_84.HeaderText = Class439.smethod_0(-435354310);
		dataGridViewTextBoxColumn_84.Name = Class439.smethod_0(-435354319);
		dataGridViewTextBoxColumn_84.Visible = false;
		dataGridViewTextBoxColumn_84.Width = 40;
		dataGridViewTextBoxColumn_85.Frozen = true;
		dataGridViewTextBoxColumn_85.HeaderText = Class439.smethod_0(-435354355);
		dataGridViewTextBoxColumn_85.Name = Class439.smethod_0(-435354344);
		dataGridViewTextBoxColumn_85.Visible = false;
		dataGridViewTextBoxColumn_85.Width = 40;
		dataGridViewTextBoxColumn_86.Frozen = true;
		dataGridViewTextBoxColumn_86.HeaderText = Class439.smethod_0(-435354348);
		dataGridViewTextBoxColumn_86.Name = Class439.smethod_0(-435354397);
		dataGridViewTextBoxColumn_86.Visible = false;
		dataGridViewTextBoxColumn_86.Width = 40;
		dataGridViewTextBoxColumn_87.Frozen = true;
		dataGridViewTextBoxColumn_87.HeaderText = Class439.smethod_0(-435354369);
		dataGridViewTextBoxColumn_87.Name = Class439.smethod_0(-435354422);
		dataGridViewTextBoxColumn_87.Visible = false;
		dataGridViewTextBoxColumn_87.Width = 40;
		dataGridViewTextBoxColumn_88.Frozen = true;
		dataGridViewTextBoxColumn_88.HeaderText = Class439.smethod_0(-435354426);
		dataGridViewTextBoxColumn_88.MinimumWidth = 6;
		dataGridViewTextBoxColumn_88.Name = Class439.smethod_0(-435354409);
		dataGridViewTextBoxColumn_88.Width = 50;
		dataGridViewTextBoxColumn_89.Frozen = true;
		dataGridViewTextBoxColumn_89.HeaderText = Class439.smethod_0(-435354459);
		dataGridViewTextBoxColumn_89.MinimumWidth = 6;
		dataGridViewTextBoxColumn_89.Name = Class439.smethod_0(-435354493);
		dataGridViewTextBoxColumn_89.Visible = false;
		dataGridViewTextBoxColumn_89.Width = 50;
		dataGridViewTextBoxColumn_90.Frozen = true;
		dataGridViewTextBoxColumn_90.HeaderText = Class439.smethod_0(-435354520);
		dataGridViewTextBoxColumn_90.MinimumWidth = 6;
		dataGridViewTextBoxColumn_90.Name = Class439.smethod_0(-435354499);
		dataGridViewTextBoxColumn_90.Width = 50;
		dataGridViewComboBoxColumn_2.Frozen = true;
		dataGridViewComboBoxColumn_2.HeaderText = Class439.smethod_0(-435354534);
		dataGridViewComboBoxColumn_2.Items.AddRange(Class439.smethod_0(-435348897), Class439.smethod_0(-435355256));
		dataGridViewComboBoxColumn_2.MinimumWidth = 6;
		dataGridViewComboBoxColumn_2.Name = Class439.smethod_0(-435354584);
		dataGridViewComboBoxColumn_2.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_2.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_2.Width = 71;
		dataGridViewTextBoxColumn_91.HeaderText = Class439.smethod_0(-435354574);
		dataGridViewTextBoxColumn_91.MinimumWidth = 6;
		dataGridViewTextBoxColumn_91.Name = Class439.smethod_0(-435354617);
		dataGridViewTextBoxColumn_91.Width = 50;
		dataGridViewTextBoxColumn_92.HeaderText = Class439.smethod_0(-435340057);
		dataGridViewTextBoxColumn_92.MinimumWidth = 6;
		dataGridViewTextBoxColumn_92.Name = Class439.smethod_0(-435340043);
		dataGridViewTextBoxColumn_92.Visible = false;
		dataGridViewTextBoxColumn_92.Width = 50;
		dataGridViewTextBoxColumn_93.HeaderText = Class439.smethod_0(-435340069);
		dataGridViewTextBoxColumn_93.MinimumWidth = 6;
		dataGridViewTextBoxColumn_93.Name = Class439.smethod_0(-435340120);
		dataGridViewTextBoxColumn_93.Visible = false;
		dataGridViewTextBoxColumn_93.Width = 50;
		dataGridViewTextBoxColumn_94.HeaderText = Class439.smethod_0(-435353623);
		dataGridViewTextBoxColumn_94.MinimumWidth = 6;
		dataGridViewTextBoxColumn_94.Name = Class439.smethod_0(-435353602);
		dataGridViewTextBoxColumn_94.Visible = false;
		dataGridViewTextBoxColumn_94.Width = 50;
		dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_95.DefaultCellStyle = dataGridViewCellStyle3;
		dataGridViewTextBoxColumn_95.HeaderText = Class439.smethod_0(-435340098);
		dataGridViewTextBoxColumn_95.MinimumWidth = 6;
		dataGridViewTextBoxColumn_95.Name = Class439.smethod_0(-435340145);
		dataGridViewTextBoxColumn_95.Visible = false;
		dataGridViewTextBoxColumn_95.Width = 40;
		dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_96.DefaultCellStyle = dataGridViewCellStyle4;
		dataGridViewTextBoxColumn_96.HeaderText = Class439.smethod_0(-435340142);
		dataGridViewTextBoxColumn_96.MinimumWidth = 6;
		dataGridViewTextBoxColumn_96.Name = Class439.smethod_0(-435340189);
		dataGridViewTextBoxColumn_96.Visible = false;
		dataGridViewTextBoxColumn_96.Width = 40;
		dataGridViewTextBoxColumn_97.HeaderText = Class439.smethod_0(-435353652);
		dataGridViewTextBoxColumn_97.MinimumWidth = 6;
		dataGridViewTextBoxColumn_97.Name = Class439.smethod_0(-435353646);
		dataGridViewTextBoxColumn_97.Visible = false;
		dataGridViewTextBoxColumn_97.Width = 40;
		dataGridViewComboBoxColumn_3.HeaderText = Class439.smethod_0(-435340170);
		dataGridViewComboBoxColumn_3.Items.AddRange(Class439.smethod_0(-435340194), Class439.smethod_0(-435348045), Class439.smethod_0(-435348093), Class439.smethod_0(-435348077), Class439.smethod_0(-435348125), Class439.smethod_0(-435348109), Class439.smethod_0(-435348157));
		dataGridViewComboBoxColumn_3.MinimumWidth = 6;
		dataGridViewComboBoxColumn_3.Name = Class439.smethod_0(-435340233);
		dataGridViewComboBoxColumn_3.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_3.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_3.Width = 80;
		dataGridViewComboBoxColumn_4.HeaderText = Class439.smethod_0(-435340261);
		dataGridViewComboBoxColumn_4.Items.AddRange(Class439.smethod_0(-435339294), Class439.smethod_0(-435339267), Class439.smethod_0(-435339316));
		dataGridViewComboBoxColumn_4.MinimumWidth = 6;
		dataGridViewComboBoxColumn_4.Name = Class439.smethod_0(-435339306);
		dataGridViewComboBoxColumn_4.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_4.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_4.Width = 70;
		dataGridViewCheckBoxColumn_2.HeaderText = Class439.smethod_0(-435339355);
		dataGridViewCheckBoxColumn_2.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_2.Name = Class439.smethod_0(-435339377);
		dataGridViewCheckBoxColumn_2.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_2.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_2.Width = 50;
		dataGridViewTextBoxColumn_98.HeaderText = Class439.smethod_0(-435339375);
		dataGridViewTextBoxColumn_98.MinimumWidth = 6;
		dataGridViewTextBoxColumn_98.Name = Class439.smethod_0(-435339420);
		dataGridViewTextBoxColumn_98.Width = 50;
		dataGridViewTextBoxColumn_99.HeaderText = Class439.smethod_0(-435339445);
		dataGridViewTextBoxColumn_99.MinimumWidth = 6;
		dataGridViewTextBoxColumn_99.Name = Class439.smethod_0(-435339428);
		dataGridViewTextBoxColumn_99.Width = 50;
		dataGridViewTextBoxColumn_100.HeaderText = Class439.smethod_0(-435353695);
		dataGridViewTextBoxColumn_100.MinimumWidth = 6;
		dataGridViewTextBoxColumn_100.Name = Class439.smethod_0(-435353718);
		dataGridViewTextBoxColumn_100.Width = 50;
		dataGridViewTextBoxColumn_101.HeaderText = Class439.smethod_0(-435339488);
		dataGridViewTextBoxColumn_101.MinimumWidth = 6;
		dataGridViewTextBoxColumn_101.Name = Class439.smethod_0(-435339512);
		dataGridViewTextBoxColumn_101.Visible = false;
		dataGridViewTextBoxColumn_101.Width = 50;
		dataGridViewTextBoxColumn_102.HeaderText = Class439.smethod_0(-435339501);
		dataGridViewTextBoxColumn_102.MinimumWidth = 6;
		dataGridViewTextBoxColumn_102.Name = Class439.smethod_0(-435339525);
		dataGridViewTextBoxColumn_102.Visible = false;
		dataGridViewTextBoxColumn_102.Width = 50;
		dataGridViewTextBoxColumn_103.HeaderText = Class439.smethod_0(-435353698);
		dataGridViewTextBoxColumn_103.MinimumWidth = 6;
		dataGridViewTextBoxColumn_103.Name = Class439.smethod_0(-435353754);
		dataGridViewTextBoxColumn_103.Visible = false;
		dataGridViewTextBoxColumn_103.Width = 50;
		dataGridViewTextBoxColumn_104.HeaderText = Class439.smethod_0(-435353783);
		dataGridViewTextBoxColumn_104.MinimumWidth = 6;
		dataGridViewTextBoxColumn_104.Name = Class439.smethod_0(-435353773);
		dataGridViewTextBoxColumn_104.Width = 50;
		dataGridViewTextBoxColumn_105.HeaderText = Class439.smethod_0(-435339668);
		dataGridViewTextBoxColumn_105.MinimumWidth = 6;
		dataGridViewTextBoxColumn_105.Name = Class439.smethod_0(-435339658);
		dataGridViewTextBoxColumn_105.Width = 50;
		dataGridViewTextBoxColumn_106.HeaderText = Class439.smethod_0(-435339688);
		dataGridViewTextBoxColumn_106.MinimumWidth = 6;
		dataGridViewTextBoxColumn_106.Name = Class439.smethod_0(-435339729);
		dataGridViewTextBoxColumn_106.Width = 50;
		dataGridViewTextBoxColumn_107.HeaderText = Class439.smethod_0(-435339726);
		dataGridViewTextBoxColumn_107.MinimumWidth = 6;
		dataGridViewTextBoxColumn_107.Name = Class439.smethod_0(-435339775);
		dataGridViewTextBoxColumn_107.Width = 50;
		dataGridViewTextBoxColumn_108.HeaderText = Class439.smethod_0(-435353819);
		dataGridViewTextBoxColumn_108.MinimumWidth = 6;
		dataGridViewTextBoxColumn_108.Name = Class439.smethod_0(-435353848);
		dataGridViewTextBoxColumn_108.Width = 50;
		dataGridViewTextBoxColumn_109.HeaderText = Class439.smethod_0(-435339756);
		dataGridViewTextBoxColumn_109.MinimumWidth = 6;
		dataGridViewTextBoxColumn_109.Name = Class439.smethod_0(-435346949);
		dataGridViewTextBoxColumn_109.Width = 50;
		dataGridViewTextBoxColumn_110.HeaderText = Class439.smethod_0(-435346994);
		dataGridViewTextBoxColumn_110.MinimumWidth = 6;
		dataGridViewTextBoxColumn_110.Name = Class439.smethod_0(-435346979);
		dataGridViewTextBoxColumn_110.Width = 50;
		dataGridViewTextBoxColumn_111.HeaderText = Class439.smethod_0(-435353825);
		dataGridViewTextBoxColumn_111.MinimumWidth = 6;
		dataGridViewTextBoxColumn_111.Name = Class439.smethod_0(-435353886);
		dataGridViewTextBoxColumn_111.Width = 50;
		dataGridViewCheckBoxColumn_3.HeaderText = Class439.smethod_0(-435347040);
		dataGridViewCheckBoxColumn_3.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_3.Name = Class439.smethod_0(-435347018);
		dataGridViewCheckBoxColumn_3.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_3.Width = 60;
		dataGridViewTextBoxColumn_112.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_112.MinimumWidth = 6;
		dataGridViewTextBoxColumn_112.Name = Class439.smethod_0(-435347067);
		dataGridViewTextBoxColumn_112.Width = 40;
		dataGridViewTextBoxColumn_113.HeaderText = Class439.smethod_0(-435347051);
		dataGridViewTextBoxColumn_113.MinimumWidth = 6;
		dataGridViewTextBoxColumn_113.Name = Class439.smethod_0(-435347077);
		dataGridViewTextBoxColumn_113.Visible = false;
		dataGridViewTextBoxColumn_113.Width = 50;
		dataGridViewTextBoxColumn_114.HeaderText = Class439.smethod_0(-435353871);
		dataGridViewTextBoxColumn_114.MinimumWidth = 6;
		dataGridViewTextBoxColumn_114.Name = Class439.smethod_0(-435353920);
		dataGridViewTextBoxColumn_114.Visible = false;
		dataGridViewTextBoxColumn_114.Width = 125;
		dataGridViewTextBoxColumn_115.HeaderText = Class439.smethod_0(-435353904);
		dataGridViewTextBoxColumn_115.MinimumWidth = 6;
		dataGridViewTextBoxColumn_115.Name = Class439.smethod_0(-435353949);
		dataGridViewTextBoxColumn_115.Visible = false;
		dataGridViewTextBoxColumn_115.Width = 125;
		dataGridViewTextBoxColumn_116.HeaderText = Class439.smethod_0(-435347127);
		dataGridViewTextBoxColumn_116.MinimumWidth = 6;
		dataGridViewTextBoxColumn_116.Name = Class439.smethod_0(-435347105);
		dataGridViewTextBoxColumn_116.ReadOnly = true;
		dataGridViewTextBoxColumn_116.Width = 50;
		dataGridViewTextBoxColumn_117.HeaderText = Class439.smethod_0(-435347155);
		dataGridViewTextBoxColumn_117.MinimumWidth = 6;
		dataGridViewTextBoxColumn_117.Name = Class439.smethod_0(-435347149);
		dataGridViewTextBoxColumn_117.ReadOnly = true;
		dataGridViewTextBoxColumn_117.Width = 50;
		dataGridViewTextBoxColumn_118.HeaderText = Class439.smethod_0(-435353933);
		dataGridViewTextBoxColumn_118.MinimumWidth = 6;
		dataGridViewTextBoxColumn_118.Name = Class439.smethod_0(-435353983);
		dataGridViewTextBoxColumn_118.ReadOnly = true;
		dataGridViewTextBoxColumn_118.Width = 50;
		dataGridViewTextBoxColumn_119.HeaderText = Class439.smethod_0(-435347199);
		dataGridViewTextBoxColumn_119.MinimumWidth = 6;
		dataGridViewTextBoxColumn_119.Name = Class439.smethod_0(-435347178);
		dataGridViewTextBoxColumn_119.ReadOnly = true;
		dataGridViewTextBoxColumn_119.Width = 50;
		dataGridViewTextBoxColumn_120.HeaderText = Class439.smethod_0(-435347225);
		dataGridViewTextBoxColumn_120.MinimumWidth = 6;
		dataGridViewTextBoxColumn_120.Name = Class439.smethod_0(-435347212);
		dataGridViewTextBoxColumn_120.ReadOnly = true;
		dataGridViewTextBoxColumn_120.Width = 50;
		dataGridViewTextBoxColumn_121.HeaderText = Class439.smethod_0(-435353961);
		dataGridViewTextBoxColumn_121.MinimumWidth = 6;
		dataGridViewTextBoxColumn_121.Name = Class439.smethod_0(-435354012);
		dataGridViewTextBoxColumn_121.Width = 50;
		dataGridViewTextBoxColumn_122.HeaderText = Class439.smethod_0(-435347259);
		dataGridViewTextBoxColumn_122.MinimumWidth = 6;
		dataGridViewTextBoxColumn_122.Name = Class439.smethod_0(-435347284);
		dataGridViewTextBoxColumn_122.ReadOnly = true;
		dataGridViewTextBoxColumn_122.Width = 50;
		dataGridViewTextBoxColumn_123.HeaderText = Class439.smethod_0(-435347280);
		dataGridViewTextBoxColumn_123.MinimumWidth = 6;
		dataGridViewTextBoxColumn_123.Name = Class439.smethod_0(-435347303);
		dataGridViewTextBoxColumn_123.ReadOnly = true;
		dataGridViewTextBoxColumn_123.Width = 50;
		dataGridViewTextBoxColumn_124.HeaderText = Class439.smethod_0(-435353995);
		dataGridViewTextBoxColumn_124.MinimumWidth = 6;
		dataGridViewTextBoxColumn_124.Name = Class439.smethod_0(-435354029);
		dataGridViewTextBoxColumn_124.Width = 50;
		dataGridViewTextBoxColumn_125.HeaderText = Class439.smethod_0(-435347347);
		dataGridViewTextBoxColumn_125.MinimumWidth = 6;
		dataGridViewTextBoxColumn_125.Name = Class439.smethod_0(-435347340);
		dataGridViewTextBoxColumn_125.ReadOnly = true;
		dataGridViewTextBoxColumn_125.Width = 50;
		contextMenuStrip_1.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_1.Items.AddRange(new ToolStripItem[12]
		{
			toolStripMenuItem_1, toolStripMenuItem_2, toolStripMenuItem_3, toolStripMenuItem_4, toolStripMenuItem_5, toolStripMenuItem_6, toolStripMenuItem_7, toolStripMenuItem_8, toolStripMenuItem_9, toolStripMenuItem_10,
			toolStripMenuItem_11, toolStripMenuItem_12
		});
		contextMenuStrip_1.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_1.Size = new Size(268, 268);
		toolStripMenuItem_1.Name = Class439.smethod_0(-435342968);
		toolStripMenuItem_1.Size = new Size(267, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435342952);
		toolStripMenuItem_2.Name = Class439.smethod_0(-435342998);
		toolStripMenuItem_2.Size = new Size(267, 22);
		toolStripMenuItem_2.Text = Class439.smethod_0(-435343026);
		toolStripMenuItem_2.Click += toolStripMenuItem_2_Click;
		toolStripMenuItem_3.Name = Class439.smethod_0(-435343021);
		toolStripMenuItem_3.Size = new Size(267, 22);
		toolStripMenuItem_3.Text = Class439.smethod_0(-435343067);
		toolStripMenuItem_3.Click += toolStripMenuItem_3_Click;
		toolStripMenuItem_4.Name = Class439.smethod_0(-435343090);
		toolStripMenuItem_4.Size = new Size(267, 22);
		toolStripMenuItem_4.Text = Class439.smethod_0(-435343081);
		toolStripMenuItem_4.Click += toolStripMenuItem_4_Click;
		toolStripMenuItem_5.Name = Class439.smethod_0(-435343288);
		toolStripMenuItem_5.Size = new Size(267, 22);
		toolStripMenuItem_5.Text = Class439.smethod_0(-435343314);
		toolStripMenuItem_5.Click += toolStripMenuItem_5_Click;
		toolStripMenuItem_6.Name = Class439.smethod_0(-435343300);
		toolStripMenuItem_6.Size = new Size(267, 22);
		toolStripMenuItem_6.Text = Class439.smethod_0(-435343341);
		toolStripMenuItem_6.Click += toolStripMenuItem_6_Click;
		toolStripMenuItem_7.Name = Class439.smethod_0(-435342362);
		toolStripMenuItem_7.Size = new Size(267, 22);
		toolStripMenuItem_7.Text = Class439.smethod_0(-435342424);
		toolStripMenuItem_7.Click += toolStripMenuItem_7_Click;
		toolStripMenuItem_8.Name = Class439.smethod_0(-435354073);
		toolStripMenuItem_8.Size = new Size(267, 22);
		toolStripMenuItem_8.Text = Class439.smethod_0(-435354087);
		toolStripMenuItem_8.Visible = false;
		toolStripMenuItem_9.Name = Class439.smethod_0(-435353117);
		toolStripMenuItem_9.Size = new Size(267, 22);
		toolStripMenuItem_9.Text = Class439.smethod_0(-435353130);
		toolStripMenuItem_9.Click += toolStripMenuItem_9_Click;
		toolStripMenuItem_10.Name = Class439.smethod_0(-435353206);
		toolStripMenuItem_10.Size = new Size(267, 22);
		toolStripMenuItem_10.Text = Class439.smethod_0(-435353233);
		toolStripMenuItem_10.Click += toolStripMenuItem_10_Click;
		toolStripMenuItem_11.Name = Class439.smethod_0(-435342458);
		toolStripMenuItem_11.Size = new Size(267, 22);
		toolStripMenuItem_11.Text = Class439.smethod_0(-435342489);
		toolStripMenuItem_11.Click += toolStripMenuItem_12_Click;
		toolStripMenuItem_12.Name = Class439.smethod_0(-435342476);
		toolStripMenuItem_12.Size = new Size(267, 22);
		toolStripMenuItem_12.Text = Class439.smethod_0(-435342550);
		toolStripMenuItem_12.Click += toolStripMenuItem_12_Click;
		tabPage_3.Controls.Add(listBox_0);
		tabPage_3.Controls.Add(splitter_4);
		tabPage_3.Controls.Add(panel_6);
		tabPage_3.Location = new Point(4, 22);
		tabPage_3.Name = Class439.smethod_0(-435347365);
		tabPage_3.Padding = new Padding(3);
		tabPage_3.Size = new Size(1809, 703);
		tabPage_3.TabIndex = 3;
		tabPage_3.Text = Class439.smethod_0(-435347372);
		tabPage_3.UseVisualStyleBackColor = true;
		listBox_0.ContextMenuStrip = contextMenuStrip_2;
		listBox_0.Dock = DockStyle.Fill;
		listBox_0.FormattingEnabled = true;
		listBox_0.Location = new Point(3, 3);
		listBox_0.Name = Class439.smethod_0(-435347421);
		listBox_0.SelectionMode = SelectionMode.MultiExtended;
		listBox_0.Size = new Size(1803, 664);
		listBox_0.TabIndex = 5;
		contextMenuStrip_2.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_2.Items.AddRange(new ToolStripItem[3] { toolStripMenuItem_13, toolStripMenuItem_14, toolStripMenuItem_15 });
		contextMenuStrip_2.Name = Class439.smethod_0(-435347396);
		contextMenuStrip_2.Size = new Size(170, 70);
		toolStripMenuItem_13.Name = Class439.smethod_0(-435347452);
		toolStripMenuItem_13.Size = new Size(169, 22);
		toolStripMenuItem_13.Text = Class439.smethod_0(-435346440);
		toolStripMenuItem_13.Click += toolStripMenuItem_13_Click;
		toolStripMenuItem_14.Name = Class439.smethod_0(-435346496);
		toolStripMenuItem_14.Size = new Size(169, 22);
		toolStripMenuItem_14.Text = Class439.smethod_0(-435346502);
		toolStripMenuItem_14.Click += toolStripMenuItem_14_Click;
		toolStripMenuItem_15.Name = Class439.smethod_0(-435346547);
		toolStripMenuItem_15.Size = new Size(169, 22);
		toolStripMenuItem_15.Text = Class439.smethod_0(-435346591);
		toolStripMenuItem_15.Click += toolStripMenuItem_15_Click;
		splitter_4.Dock = DockStyle.Bottom;
		splitter_4.Location = new Point(3, 667);
		splitter_4.Name = Class439.smethod_0(-435346614);
		splitter_4.Size = new Size(1803, 3);
		splitter_4.TabIndex = 1;
		splitter_4.TabStop = false;
		panel_6.Controls.Add(textBox_0);
		panel_6.Controls.Add(label_4);
		panel_6.Dock = DockStyle.Bottom;
		panel_6.Location = new Point(3, 670);
		panel_6.Name = Class439.smethod_0(-435362801);
		panel_6.Size = new Size(1803, 30);
		panel_6.TabIndex = 0;
		textBox_0.Location = new Point(60, 5);
		textBox_0.Name = Class439.smethod_0(-435346598);
		textBox_0.Size = new Size(965, 20);
		textBox_0.TabIndex = 1;
		textBox_0.KeyDown += textBox_0_KeyDown;
		label_4.AutoSize = true;
		label_4.Location = new Point(10, 9);
		label_4.Name = Class439.smethod_0(-435346603);
		label_4.Size = new Size(41, 13);
		label_4.TabIndex = 0;
		label_4.Text = Class439.smethod_0(-435346651);
		tabPage_4.Controls.Add(groupBox_18);
		tabPage_4.Controls.Add(groupBox_14);
		tabPage_4.Controls.Add(webBrowser_0);
		tabPage_4.Controls.Add(groupBox_0);
		tabPage_4.Controls.Add(groupBox_4);
		tabPage_4.Controls.Add(groupBox_8);
		tabPage_4.Controls.Add(groupBox_9);
		tabPage_4.Controls.Add(textBox_3);
		tabPage_4.Controls.Add(label_34);
		tabPage_4.Controls.Add(comboBox_7);
		tabPage_4.Controls.Add(label_35);
		tabPage_4.Controls.Add(groupBox_13);
		tabPage_4.Location = new Point(4, 22);
		tabPage_4.Name = Class439.smethod_0(-435346634);
		tabPage_4.Padding = new Padding(3);
		tabPage_4.Size = new Size(1809, 667);
		tabPage_4.TabIndex = 0;
		tabPage_4.Text = Class439.smethod_0(-435363742);
		tabPage_4.UseVisualStyleBackColor = true;
		groupBox_18.Controls.Add(label_50);
		groupBox_18.Controls.Add(checkBox_28);
		groupBox_18.Controls.Add(numericUpDown_21);
		groupBox_18.Location = new Point(16, 607);
		groupBox_18.Name = Class439.smethod_0(-435346681);
		groupBox_18.Size = new Size(880, 49);
		groupBox_18.TabIndex = 166;
		groupBox_18.TabStop = false;
		groupBox_18.Text = Class439.smethod_0(-435363468);
		label_50.AutoSize = true;
		label_50.Location = new Point(282, 21);
		label_50.Name = Class439.smethod_0(-435343935);
		label_50.Size = new Size(20, 13);
		label_50.TabIndex = 91;
		label_50.Text = Class439.smethod_0(-435346665);
		checkBox_28.AutoSize = true;
		checkBox_28.Location = new Point(13, 21);
		checkBox_28.Name = Class439.smethod_0(-435346708);
		checkBox_28.Size = new Size(196, 17);
		checkBox_28.TabIndex = 90;
		checkBox_28.Text = Class439.smethod_0(-435346740);
		checkBox_28.UseVisualStyleBackColor = true;
		checkBox_28.CheckedChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_21.Location = new Point(215, 18);
		numericUpDown_21.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_21.Name = Class439.smethod_0(-435346757);
		numericUpDown_21.Size = new Size(50, 20);
		numericUpDown_21.TabIndex = 89;
		numericUpDown_21.ValueChanged += dateTimePicker_2_ValueChanged;
		groupBox_14.Controls.Add(groupBox_15);
		groupBox_14.Controls.Add(groupBox_16);
		groupBox_14.Controls.Add(comboBox_10);
		groupBox_14.Controls.Add(label_46);
		groupBox_14.Controls.Add(groupBox_17);
		groupBox_14.Location = new Point(914, 63);
		groupBox_14.Name = Class439.smethod_0(-435353232);
		groupBox_14.Size = new Size(435, 292);
		groupBox_14.TabIndex = 165;
		groupBox_14.TabStop = false;
		groupBox_14.Text = Class439.smethod_0(-435346798);
		groupBox_15.Controls.Add(label_41);
		groupBox_15.Controls.Add(label_42);
		groupBox_15.Controls.Add(numericUpDown_18);
		groupBox_15.Controls.Add(label_43);
		groupBox_15.Controls.Add(numericUpDown_19);
		groupBox_15.Controls.Add(label_44);
		groupBox_15.Controls.Add(checkBox_23);
		groupBox_15.Controls.Add(checkBox_24);
		groupBox_15.Controls.Add(checkBox_25);
		groupBox_15.Controls.Add(checkBox_26);
		groupBox_15.Controls.Add(comboBox_8);
		groupBox_15.Controls.Add(checkBox_27);
		groupBox_15.Controls.Add(comboBox_9);
		groupBox_15.Location = new Point(4, 97);
		groupBox_15.Name = Class439.smethod_0(-435353278);
		groupBox_15.Size = new Size(197, 159);
		groupBox_15.TabIndex = 146;
		groupBox_15.TabStop = false;
		groupBox_15.Text = Class439.smethod_0(-435346828);
		label_41.AutoSize = true;
		label_41.Location = new Point(8, 139);
		label_41.Name = Class439.smethod_0(-435387769);
		label_41.Size = new Size(54, 13);
		label_41.TabIndex = 72;
		label_41.Text = Class439.smethod_0(-435346864);
		label_42.AutoSize = true;
		label_42.Location = new Point(133, 138);
		label_42.Name = Class439.smethod_0(-435344796);
		label_42.Size = new Size(32, 13);
		label_42.TabIndex = 71;
		label_42.Text = Class439.smethod_0(-435346912);
		numericUpDown_18.Location = new Point(68, 136);
		numericUpDown_18.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_18.Name = Class439.smethod_0(-435353301);
		numericUpDown_18.Size = new Size(56, 20);
		numericUpDown_18.TabIndex = 70;
		numericUpDown_18.ValueChanged += dateTimePicker_2_ValueChanged;
		label_43.AutoSize = true;
		label_43.Location = new Point(135, 115);
		label_43.Name = Class439.smethod_0(-435353288);
		label_43.Size = new Size(32, 13);
		label_43.TabIndex = 69;
		label_43.Text = Class439.smethod_0(-435346912);
		numericUpDown_19.Location = new Point(68, 113);
		numericUpDown_19.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_19.Name = Class439.smethod_0(-435353291);
		numericUpDown_19.Size = new Size(56, 20);
		numericUpDown_19.TabIndex = 68;
		numericUpDown_19.ValueChanged += dateTimePicker_2_ValueChanged;
		label_44.AutoSize = true;
		label_44.Location = new Point(8, 115);
		label_44.Name = Class439.smethod_0(-435353317);
		label_44.Size = new Size(55, 13);
		label_44.TabIndex = 67;
		label_44.Text = Class439.smethod_0(-435345934);
		checkBox_23.AutoSize = true;
		checkBox_23.Location = new Point(110, 90);
		checkBox_23.Name = Class439.smethod_0(-435353362);
		checkBox_23.Size = new Size(79, 17);
		checkBox_23.TabIndex = 39;
		checkBox_23.Text = Class439.smethod_0(-435345962);
		checkBox_23.UseVisualStyleBackColor = true;
		checkBox_23.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_24.AutoSize = true;
		checkBox_24.Location = new Point(110, 69);
		checkBox_24.Name = Class439.smethod_0(-435353359);
		checkBox_24.Size = new Size(78, 17);
		checkBox_24.TabIndex = 38;
		checkBox_24.Text = Class439.smethod_0(-435346037);
		checkBox_24.UseVisualStyleBackColor = true;
		checkBox_24.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_25.AutoSize = true;
		checkBox_25.Location = new Point(9, 92);
		checkBox_25.Name = Class439.smethod_0(-435353381);
		checkBox_25.Size = new Size(95, 17);
		checkBox_25.TabIndex = 36;
		checkBox_25.Text = Class439.smethod_0(-435346067);
		checkBox_25.UseVisualStyleBackColor = true;
		checkBox_25.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_26.AutoSize = true;
		checkBox_26.Location = new Point(9, 46);
		checkBox_26.Name = Class439.smethod_0(-435353428);
		checkBox_26.Size = new Size(94, 17);
		checkBox_26.TabIndex = 17;
		checkBox_26.Text = Class439.smethod_0(-435346168);
		checkBox_26.UseVisualStyleBackColor = true;
		checkBox_26.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_8.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_8.FormattingEnabled = true;
		comboBox_8.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_8.Location = new Point(105, 45);
		comboBox_8.Name = Class439.smethod_0(-435353420);
		comboBox_8.Size = new Size(58, 21);
		comboBox_8.TabIndex = 33;
		comboBox_8.TextChanged += dateTimePicker_2_ValueChanged;
		checkBox_27.AutoSize = true;
		checkBox_27.Location = new Point(9, 19);
		checkBox_27.Name = Class439.smethod_0(-435353444);
		checkBox_27.Size = new Size(94, 17);
		checkBox_27.TabIndex = 16;
		checkBox_27.Text = Class439.smethod_0(-435346238);
		checkBox_27.UseVisualStyleBackColor = true;
		checkBox_27.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_9.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_9.FormattingEnabled = true;
		comboBox_9.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_9.Location = new Point(106, 17);
		comboBox_9.Name = Class439.smethod_0(-435353497);
		comboBox_9.Size = new Size(58, 21);
		comboBox_9.TabIndex = 31;
		comboBox_9.TextChanged += dateTimePicker_2_ValueChanged;
		groupBox_16.Controls.Add(textBox_4);
		groupBox_16.Controls.Add(label_45);
		groupBox_16.Controls.Add(richTextBox_2);
		groupBox_16.Location = new Point(222, 48);
		groupBox_16.Name = Class439.smethod_0(-435353522);
		groupBox_16.Size = new Size(202, 235);
		groupBox_16.TabIndex = 145;
		groupBox_16.TabStop = false;
		groupBox_16.Text = Class439.smethod_0(-435346298);
		textBox_4.Location = new Point(41, 33);
		textBox_4.Name = Class439.smethod_0(-435353519);
		textBox_4.Size = new Size(60, 20);
		textBox_4.TabIndex = 13;
		textBox_4.TextChanged += dateTimePicker_2_ValueChanged;
		label_45.AutoSize = true;
		label_45.Location = new Point(6, 36);
		label_45.Name = Class439.smethod_0(-435353568);
		label_45.Size = new Size(33, 13);
		label_45.TabIndex = 12;
		label_45.Text = Class439.smethod_0(-435346320);
		richTextBox_2.Location = new Point(6, 68);
		richTextBox_2.Name = Class439.smethod_0(-435353551);
		richTextBox_2.Size = new Size(190, 161);
		richTextBox_2.TabIndex = 11;
		richTextBox_2.Text = string.Empty;
		richTextBox_2.TextChanged += dateTimePicker_2_ValueChanged;
		comboBox_10.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_10.FormattingEnabled = true;
		comboBox_10.Location = new Point(102, 15);
		comboBox_10.Name = Class439.smethod_0(-435353599);
		comboBox_10.Size = new Size(328, 21);
		comboBox_10.TabIndex = 143;
		comboBox_10.SelectionChangeCommitted += comboBox_10_SelectionChangeCommitted;
		comboBox_10.TextChanged += dateTimePicker_2_ValueChanged;
		label_46.AutoSize = true;
		label_46.Location = new Point(17, 19);
		label_46.Name = Class439.smethod_0(-435352599);
		label_46.Size = new Size(77, 13);
		label_46.TabIndex = 142;
		label_46.Text = Class439.smethod_0(-435345742);
		groupBox_17.Controls.Add(numericUpDown_20);
		groupBox_17.Controls.Add(label_47);
		groupBox_17.Location = new Point(6, 48);
		groupBox_17.Name = Class439.smethod_0(-435352587);
		groupBox_17.Size = new Size(189, 43);
		groupBox_17.TabIndex = 141;
		groupBox_17.TabStop = false;
		groupBox_17.Text = Class439.smethod_0(-435345821);
		numericUpDown_20.Location = new Point(127, 15);
		numericUpDown_20.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_20.Name = Class439.smethod_0(-435352623);
		numericUpDown_20.Size = new Size(44, 20);
		numericUpDown_20.TabIndex = 9;
		numericUpDown_20.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		numericUpDown_20.ValueChanged += dateTimePicker_2_ValueChanged;
		label_47.AutoSize = true;
		label_47.Location = new Point(14, 17);
		label_47.Name = Class439.smethod_0(-435352646);
		label_47.Size = new Size(107, 13);
		label_47.TabIndex = 0;
		label_47.Text = Class439.smethod_0(-435345883);
		webBrowser_0.Location = new Point(1355, 3);
		webBrowser_0.MinimumSize = new Size(20, 20);
		webBrowser_0.Name = Class439.smethod_0(-435352697);
		webBrowser_0.Size = new Size(429, 581);
		webBrowser_0.TabIndex = 164;
		groupBox_0.Controls.Add(groupBox_1);
		groupBox_0.Controls.Add(groupBox_2);
		groupBox_0.Controls.Add(comboBox_2);
		groupBox_0.Controls.Add(label_10);
		groupBox_0.Controls.Add(groupBox_3);
		groupBox_0.Location = new Point(461, 63);
		groupBox_0.Name = Class439.smethod_0(-435346816);
		groupBox_0.Size = new Size(435, 292);
		groupBox_0.TabIndex = 145;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435346798);
		groupBox_1.Controls.Add(label_5);
		groupBox_1.Controls.Add(label_6);
		groupBox_1.Controls.Add(numericUpDown_0);
		groupBox_1.Controls.Add(label_7);
		groupBox_1.Controls.Add(numericUpDown_1);
		groupBox_1.Controls.Add(label_8);
		groupBox_1.Controls.Add(checkBox_1);
		groupBox_1.Controls.Add(checkBox_2);
		groupBox_1.Controls.Add(checkBox_3);
		groupBox_1.Controls.Add(checkBox_4);
		groupBox_1.Controls.Add(comboBox_0);
		groupBox_1.Controls.Add(checkBox_5);
		groupBox_1.Controls.Add(comboBox_1);
		groupBox_1.Location = new Point(4, 97);
		groupBox_1.Name = Class439.smethod_0(-435346833);
		groupBox_1.Size = new Size(197, 159);
		groupBox_1.TabIndex = 146;
		groupBox_1.TabStop = false;
		groupBox_1.Text = Class439.smethod_0(-435346828);
		label_5.AutoSize = true;
		label_5.Location = new Point(8, 139);
		label_5.Name = Class439.smethod_0(-435387473);
		label_5.Size = new Size(54, 13);
		label_5.TabIndex = 72;
		label_5.Text = Class439.smethod_0(-435346864);
		label_6.AutoSize = true;
		label_6.Location = new Point(133, 138);
		label_6.Name = Class439.smethod_0(-435387676);
		label_6.Size = new Size(32, 13);
		label_6.TabIndex = 71;
		label_6.Text = Class439.smethod_0(-435346912);
		numericUpDown_0.Location = new Point(68, 136);
		numericUpDown_0.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435346881);
		numericUpDown_0.Size = new Size(56, 20);
		numericUpDown_0.TabIndex = 70;
		numericUpDown_0.ValueChanged += dateTimePicker_2_ValueChanged;
		label_7.AutoSize = true;
		label_7.Location = new Point(135, 115);
		label_7.Name = Class439.smethod_0(-435346932);
		label_7.Size = new Size(32, 13);
		label_7.TabIndex = 69;
		label_7.Text = Class439.smethod_0(-435346912);
		numericUpDown_1.Location = new Point(68, 113);
		numericUpDown_1.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435346919);
		numericUpDown_1.Size = new Size(56, 20);
		numericUpDown_1.TabIndex = 68;
		numericUpDown_1.ValueChanged += dateTimePicker_2_ValueChanged;
		label_8.AutoSize = true;
		label_8.Location = new Point(8, 115);
		label_8.Name = Class439.smethod_0(-435345937);
		label_8.Size = new Size(55, 13);
		label_8.TabIndex = 67;
		label_8.Text = Class439.smethod_0(-435345934);
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(110, 90);
		checkBox_1.Name = Class439.smethod_0(-435352683);
		checkBox_1.Size = new Size(79, 17);
		checkBox_1.TabIndex = 39;
		checkBox_1.Text = Class439.smethod_0(-435345962);
		checkBox_1.UseVisualStyleBackColor = true;
		checkBox_1.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(110, 69);
		checkBox_2.Name = Class439.smethod_0(-435352708);
		checkBox_2.Size = new Size(78, 17);
		checkBox_2.TabIndex = 38;
		checkBox_2.Text = Class439.smethod_0(-435346037);
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_2.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(9, 92);
		checkBox_3.Name = Class439.smethod_0(-435346024);
		checkBox_3.Size = new Size(95, 17);
		checkBox_3.TabIndex = 36;
		checkBox_3.Text = Class439.smethod_0(-435346067);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_3.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(9, 46);
		checkBox_4.Name = Class439.smethod_0(-435346144);
		checkBox_4.Size = new Size(94, 17);
		checkBox_4.TabIndex = 17;
		checkBox_4.Text = Class439.smethod_0(-435346168);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_4.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_0.Location = new Point(105, 45);
		comboBox_0.Name = Class439.smethod_0(-435346157);
		comboBox_0.Size = new Size(58, 21);
		comboBox_0.TabIndex = 33;
		comboBox_0.TextChanged += dateTimePicker_2_ValueChanged;
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(9, 19);
		checkBox_5.Name = Class439.smethod_0(-435346181);
		checkBox_5.Size = new Size(94, 17);
		checkBox_5.TabIndex = 16;
		checkBox_5.Text = Class439.smethod_0(-435346238);
		checkBox_5.UseVisualStyleBackColor = true;
		checkBox_5.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_1.Location = new Point(106, 17);
		comboBox_1.Name = Class439.smethod_0(-435346220);
		comboBox_1.Size = new Size(58, 21);
		comboBox_1.TabIndex = 31;
		comboBox_1.TextChanged += dateTimePicker_2_ValueChanged;
		groupBox_2.Controls.Add(textBox_1);
		groupBox_2.Controls.Add(label_9);
		groupBox_2.Controls.Add(richTextBox_0);
		groupBox_2.Location = new Point(222, 48);
		groupBox_2.Name = Class439.smethod_0(-435346241);
		groupBox_2.Size = new Size(202, 235);
		groupBox_2.TabIndex = 145;
		groupBox_2.TabStop = false;
		groupBox_2.Text = Class439.smethod_0(-435346298);
		textBox_1.Location = new Point(41, 33);
		textBox_1.Name = Class439.smethod_0(-435346288);
		textBox_1.Size = new Size(60, 20);
		textBox_1.TabIndex = 13;
		textBox_1.TextChanged += dateTimePicker_2_ValueChanged;
		label_9.AutoSize = true;
		label_9.Location = new Point(6, 36);
		label_9.Name = Class439.smethod_0(-435346333);
		label_9.Size = new Size(33, 13);
		label_9.TabIndex = 12;
		label_9.Text = Class439.smethod_0(-435346320);
		richTextBox_0.Location = new Point(6, 68);
		richTextBox_0.Name = Class439.smethod_0(-435346355);
		richTextBox_0.Size = new Size(190, 161);
		richTextBox_0.TabIndex = 11;
		richTextBox_0.Text = string.Empty;
		richTextBox_0.TextChanged += dateTimePicker_2_ValueChanged;
		comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_2.FormattingEnabled = true;
		comboBox_2.Location = new Point(102, 15);
		comboBox_2.Name = Class439.smethod_0(-435345714);
		comboBox_2.Size = new Size(328, 21);
		comboBox_2.TabIndex = 143;
		comboBox_2.SelectionChangeCommitted += comboBox_2_SelectionChangeCommitted;
		comboBox_2.TextChanged += dateTimePicker_2_ValueChanged;
		label_10.AutoSize = true;
		label_10.Location = new Point(17, 19);
		label_10.Name = Class439.smethod_0(-435345706);
		label_10.Size = new Size(77, 13);
		label_10.TabIndex = 142;
		label_10.Text = Class439.smethod_0(-435345742);
		groupBox_3.Controls.Add(numericUpDown_2);
		groupBox_3.Controls.Add(label_11);
		groupBox_3.Location = new Point(6, 48);
		groupBox_3.Name = Class439.smethod_0(-435345785);
		groupBox_3.Size = new Size(189, 43);
		groupBox_3.TabIndex = 141;
		groupBox_3.TabStop = false;
		groupBox_3.Text = Class439.smethod_0(-435345821);
		numericUpDown_2.Location = new Point(127, 15);
		numericUpDown_2.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_2.Name = Class439.smethod_0(-435345801);
		numericUpDown_2.Size = new Size(44, 20);
		numericUpDown_2.TabIndex = 9;
		numericUpDown_2.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		numericUpDown_2.ValueChanged += dateTimePicker_2_ValueChanged;
		label_11.AutoSize = true;
		label_11.Location = new Point(14, 17);
		label_11.Name = Class439.smethod_0(-435345832);
		label_11.Size = new Size(107, 13);
		label_11.TabIndex = 0;
		label_11.Text = Class439.smethod_0(-435345883);
		groupBox_4.Controls.Add(groupBox_5);
		groupBox_4.Controls.Add(groupBox_6);
		groupBox_4.Controls.Add(comboBox_5);
		groupBox_4.Controls.Add(label_17);
		groupBox_4.Controls.Add(groupBox_7);
		groupBox_4.Location = new Point(16, 63);
		groupBox_4.Name = Class439.smethod_0(-435345920);
		groupBox_4.Size = new Size(435, 292);
		groupBox_4.TabIndex = 144;
		groupBox_4.TabStop = false;
		groupBox_4.Text = Class439.smethod_0(-435345902);
		groupBox_5.Controls.Add(label_12);
		groupBox_5.Controls.Add(label_13);
		groupBox_5.Controls.Add(numericUpDown_3);
		groupBox_5.Controls.Add(label_14);
		groupBox_5.Controls.Add(numericUpDown_4);
		groupBox_5.Controls.Add(label_15);
		groupBox_5.Controls.Add(checkBox_6);
		groupBox_5.Controls.Add(checkBox_7);
		groupBox_5.Controls.Add(checkBox_8);
		groupBox_5.Controls.Add(checkBox_9);
		groupBox_5.Controls.Add(comboBox_3);
		groupBox_5.Controls.Add(checkBox_10);
		groupBox_5.Controls.Add(comboBox_4);
		groupBox_5.Location = new Point(11, 101);
		groupBox_5.Name = Class439.smethod_0(-435344913);
		groupBox_5.Size = new Size(197, 158);
		groupBox_5.TabIndex = 145;
		groupBox_5.TabStop = false;
		groupBox_5.Text = Class439.smethod_0(-435346828);
		label_12.AutoSize = true;
		label_12.Location = new Point(12, 138);
		label_12.Name = Class439.smethod_0(-435387401);
		label_12.Size = new Size(54, 13);
		label_12.TabIndex = 69;
		label_12.Text = Class439.smethod_0(-435346864);
		label_13.AutoSize = true;
		label_13.Location = new Point(137, 137);
		label_13.Name = Class439.smethod_0(-435411506);
		label_13.Size = new Size(32, 13);
		label_13.TabIndex = 68;
		label_13.Text = Class439.smethod_0(-435346912);
		numericUpDown_3.Location = new Point(72, 135);
		numericUpDown_3.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_3.Name = Class439.smethod_0(-435344908);
		numericUpDown_3.Size = new Size(56, 20);
		numericUpDown_3.TabIndex = 67;
		numericUpDown_3.ValueChanged += dateTimePicker_2_ValueChanged;
		label_14.AutoSize = true;
		label_14.Location = new Point(137, 113);
		label_14.Name = Class439.smethod_0(-435344955);
		label_14.Size = new Size(32, 13);
		label_14.TabIndex = 66;
		label_14.Text = Class439.smethod_0(-435346912);
		numericUpDown_4.Location = new Point(72, 111);
		numericUpDown_4.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435344938);
		numericUpDown_4.Size = new Size(56, 20);
		numericUpDown_4.TabIndex = 65;
		numericUpDown_4.ValueChanged += dateTimePicker_2_ValueChanged;
		label_15.AutoSize = true;
		label_15.Location = new Point(12, 113);
		label_15.Name = Class439.smethod_0(-435344988);
		label_15.Size = new Size(55, 13);
		label_15.TabIndex = 64;
		label_15.Text = Class439.smethod_0(-435345934);
		checkBox_6.AutoSize = true;
		checkBox_6.Location = new Point(108, 92);
		checkBox_6.Name = Class439.smethod_0(-435352762);
		checkBox_6.Size = new Size(79, 17);
		checkBox_6.TabIndex = 37;
		checkBox_6.Text = Class439.smethod_0(-435345962);
		checkBox_6.UseVisualStyleBackColor = true;
		checkBox_6.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_7.AutoSize = true;
		checkBox_7.Location = new Point(108, 71);
		checkBox_7.Name = Class439.smethod_0(-435352791);
		checkBox_7.Size = new Size(78, 17);
		checkBox_7.TabIndex = 36;
		checkBox_7.Text = Class439.smethod_0(-435346037);
		checkBox_7.UseVisualStyleBackColor = true;
		checkBox_7.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_8.AutoSize = true;
		checkBox_8.Location = new Point(12, 93);
		checkBox_8.Name = Class439.smethod_0(-435345054);
		checkBox_8.Size = new Size(95, 17);
		checkBox_8.TabIndex = 35;
		checkBox_8.Text = Class439.smethod_0(-435346067);
		checkBox_8.UseVisualStyleBackColor = true;
		checkBox_8.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_9.AutoSize = true;
		checkBox_9.Location = new Point(12, 45);
		checkBox_9.Name = Class439.smethod_0(-435345057);
		checkBox_9.Size = new Size(94, 17);
		checkBox_9.TabIndex = 17;
		checkBox_9.Text = Class439.smethod_0(-435346168);
		checkBox_9.UseVisualStyleBackColor = true;
		checkBox_9.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_3.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_3.FormattingEnabled = true;
		comboBox_3.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_3.Location = new Point(108, 44);
		comboBox_3.Name = Class439.smethod_0(-435345113);
		comboBox_3.Size = new Size(58, 21);
		comboBox_3.TabIndex = 33;
		comboBox_3.TextChanged += dateTimePicker_2_ValueChanged;
		checkBox_10.AutoSize = true;
		checkBox_10.Location = new Point(12, 18);
		checkBox_10.Name = Class439.smethod_0(-435345137);
		checkBox_10.Size = new Size(94, 17);
		checkBox_10.TabIndex = 16;
		checkBox_10.Text = Class439.smethod_0(-435346238);
		checkBox_10.UseVisualStyleBackColor = true;
		checkBox_10.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_4.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_4.FormattingEnabled = true;
		comboBox_4.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_4.Location = new Point(109, 16);
		comboBox_4.Name = Class439.smethod_0(-435345130);
		comboBox_4.Size = new Size(58, 21);
		comboBox_4.TabIndex = 31;
		comboBox_4.TextChanged += dateTimePicker_2_ValueChanged;
		groupBox_6.Controls.Add(textBox_2);
		groupBox_6.Controls.Add(label_16);
		groupBox_6.Controls.Add(richTextBox_1);
		groupBox_6.Location = new Point(216, 43);
		groupBox_6.Name = Class439.smethod_0(-435345159);
		groupBox_6.Size = new Size(207, 240);
		groupBox_6.TabIndex = 144;
		groupBox_6.TabStop = false;
		groupBox_6.Text = Class439.smethod_0(-435346298);
		textBox_2.Location = new Point(41, 33);
		textBox_2.Name = Class439.smethod_0(-435345216);
		textBox_2.Size = new Size(60, 20);
		textBox_2.TabIndex = 13;
		textBox_2.TextChanged += dateTimePicker_2_ValueChanged;
		label_16.AutoSize = true;
		label_16.Location = new Point(6, 36);
		label_16.Name = Class439.smethod_0(-435345197);
		label_16.Size = new Size(33, 13);
		label_16.TabIndex = 12;
		label_16.Text = Class439.smethod_0(-435346320);
		richTextBox_1.Location = new Point(6, 68);
		richTextBox_1.Name = Class439.smethod_0(-435345248);
		richTextBox_1.Size = new Size(191, 166);
		richTextBox_1.TabIndex = 11;
		richTextBox_1.Text = string.Empty;
		richTextBox_1.TextChanged += dateTimePicker_2_ValueChanged;
		comboBox_5.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_5.FormattingEnabled = true;
		comboBox_5.Location = new Point(103, 18);
		comboBox_5.Name = Class439.smethod_0(-435345232);
		comboBox_5.Size = new Size(313, 21);
		comboBox_5.TabIndex = 143;
		comboBox_5.SelectionChangeCommitted += comboBox_5_SelectionChangeCommitted;
		comboBox_5.TextChanged += dateTimePicker_2_ValueChanged;
		label_17.AutoSize = true;
		label_17.Location = new Point(15, 21);
		label_17.Name = Class439.smethod_0(-435345256);
		label_17.Size = new Size(77, 13);
		label_17.TabIndex = 142;
		label_17.Text = Class439.smethod_0(-435345308);
		groupBox_7.Controls.Add(numericUpDown_5);
		groupBox_7.Controls.Add(label_18);
		groupBox_7.Location = new Point(17, 48);
		groupBox_7.Name = Class439.smethod_0(-435345335);
		groupBox_7.Size = new Size(196, 46);
		groupBox_7.TabIndex = 141;
		groupBox_7.TabStop = false;
		groupBox_7.Text = Class439.smethod_0(-435345821);
		numericUpDown_5.Location = new Point(122, 19);
		numericUpDown_5.Maximum = new decimal(new int[4] { 1316134912, 2328, 0, 0 });
		numericUpDown_5.Name = Class439.smethod_0(-435345323);
		numericUpDown_5.Size = new Size(44, 20);
		numericUpDown_5.TabIndex = 9;
		numericUpDown_5.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		numericUpDown_5.ValueChanged += dateTimePicker_2_ValueChanged;
		label_18.AutoSize = true;
		label_18.Location = new Point(9, 21);
		label_18.Name = Class439.smethod_0(-435345346);
		label_18.Size = new Size(107, 13);
		label_18.TabIndex = 0;
		label_18.Text = Class439.smethod_0(-435345883);
		groupBox_8.Controls.Add(checkBox_11);
		groupBox_8.Controls.Add(numericUpDown_6);
		groupBox_8.Controls.Add(label_19);
		groupBox_8.Controls.Add(numericUpDown_7);
		groupBox_8.Controls.Add(label_20);
		groupBox_8.Controls.Add(numericUpDown_8);
		groupBox_8.Controls.Add(label_21);
		groupBox_8.Controls.Add(label_22);
		groupBox_8.Controls.Add(label_23);
		groupBox_8.Location = new Point(917, 367);
		groupBox_8.Name = Class439.smethod_0(-435352781);
		groupBox_8.Size = new Size(198, 114);
		groupBox_8.TabIndex = 140;
		groupBox_8.TabStop = false;
		groupBox_8.Text = Class439.smethod_0(-435352802);
		checkBox_11.AutoSize = true;
		checkBox_11.Location = new Point(11, 91);
		checkBox_11.Name = Class439.smethod_0(-435352859);
		checkBox_11.Size = new Size(114, 17);
		checkBox_11.TabIndex = 18;
		checkBox_11.Text = Class439.smethod_0(-435345409);
		checkBox_11.UseVisualStyleBackColor = true;
		checkBox_11.CheckedChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_6.Location = new Point(96, 67);
		numericUpDown_6.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_6.Name = Class439.smethod_0(-435352896);
		numericUpDown_6.Size = new Size(44, 20);
		numericUpDown_6.TabIndex = 8;
		numericUpDown_6.ValueChanged += dateTimePicker_2_ValueChanged;
		label_19.AutoSize = true;
		label_19.Location = new Point(146, 45);
		label_19.Name = Class439.smethod_0(-435344500);
		label_19.Size = new Size(47, 13);
		label_19.TabIndex = 7;
		label_19.Text = Class439.smethod_0(-435345486);
		numericUpDown_7.Location = new Point(96, 44);
		numericUpDown_7.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_7.Name = Class439.smethod_0(-435352918);
		numericUpDown_7.Size = new Size(44, 20);
		numericUpDown_7.TabIndex = 6;
		numericUpDown_7.Value = new decimal(new int[4] { 120, 0, 0, 0 });
		numericUpDown_7.ValueChanged += dateTimePicker_2_ValueChanged;
		label_20.AutoSize = true;
		label_20.Location = new Point(148, 24);
		label_20.Name = Class439.smethod_0(-435344518);
		label_20.Size = new Size(43, 13);
		label_20.TabIndex = 5;
		label_20.Text = Class439.smethod_0(-435345542);
		numericUpDown_8.Location = new Point(96, 20);
		numericUpDown_8.Name = Class439.smethod_0(-435352899);
		numericUpDown_8.Size = new Size(44, 20);
		numericUpDown_8.TabIndex = 4;
		numericUpDown_8.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		numericUpDown_8.ValueChanged += dateTimePicker_2_ValueChanged;
		label_21.AutoSize = true;
		label_21.Location = new Point(6, 69);
		label_21.Name = Class439.smethod_0(-435344558);
		label_21.Size = new Size(87, 13);
		label_21.TabIndex = 3;
		label_21.Text = Class439.smethod_0(-435345625);
		label_22.AutoSize = true;
		label_22.Location = new Point(48, 46);
		label_22.Name = Class439.smethod_0(-435344581);
		label_22.Size = new Size(42, 13);
		label_22.TabIndex = 2;
		label_22.Text = Class439.smethod_0(-435345635);
		label_23.AutoSize = true;
		label_23.Location = new Point(53, 22);
		label_23.Name = Class439.smethod_0(-435344626);
		label_23.Size = new Size(37, 13);
		label_23.TabIndex = 1;
		label_23.Text = Class439.smethod_0(-435345667);
		groupBox_9.Controls.Add(checkBox_29);
		groupBox_9.Controls.Add(numericUpDown_22);
		groupBox_9.Controls.Add(label_51);
		groupBox_9.Controls.Add(numericUpDown_23);
		groupBox_9.Controls.Add(label_52);
		groupBox_9.Controls.Add(radioButton_0);
		groupBox_9.Controls.Add(radioButton_1);
		groupBox_9.Controls.Add(groupBox_10);
		groupBox_9.Controls.Add(checkBox_14);
		groupBox_9.Controls.Add(groupBox_11);
		groupBox_9.Controls.Add(checkBox_21);
		groupBox_9.Controls.Add(numericUpDown_11);
		groupBox_9.Controls.Add(label_27);
		groupBox_9.Controls.Add(groupBox_12);
		groupBox_9.Location = new Point(16, 416);
		groupBox_9.Name = Class439.smethod_0(-435344694);
		groupBox_9.Size = new Size(880, 185);
		groupBox_9.TabIndex = 135;
		groupBox_9.TabStop = false;
		groupBox_9.Text = Class439.smethod_0(-435344682);
		radioButton_0.AutoSize = true;
		radioButton_0.Checked = true;
		radioButton_0.Location = new Point(710, 123);
		radioButton_0.Name = Class439.smethod_0(-435343918);
		radioButton_0.Size = new Size(120, 17);
		radioButton_0.TabIndex = 93;
		radioButton_0.TabStop = true;
		radioButton_0.Text = Class439.smethod_0(-435343942);
		radioButton_0.UseVisualStyleBackColor = true;
		radioButton_0.CheckedChanged += dateTimePicker_2_ValueChanged;
		radioButton_1.AutoSize = true;
		radioButton_1.Location = new Point(607, 123);
		radioButton_1.Name = Class439.smethod_0(-435344000);
		radioButton_1.Size = new Size(96, 17);
		radioButton_1.TabIndex = 92;
		radioButton_1.Text = Class439.smethod_0(-435343980);
		radioButton_1.UseVisualStyleBackColor = true;
		radioButton_1.CheckedChanged += dateTimePicker_2_ValueChanged;
		groupBox_10.Controls.Add(checkBox_12);
		groupBox_10.Controls.Add(checkBox_13);
		groupBox_10.Controls.Add(comboBox_6);
		groupBox_10.Controls.Add(label_24);
		groupBox_10.Controls.Add(numericUpDown_9);
		groupBox_10.Controls.Add(numericUpDown_10);
		groupBox_10.Controls.Add(label_25);
		groupBox_10.Location = new Point(491, 18);
		groupBox_10.Name = Class439.smethod_0(-435344008);
		groupBox_10.Size = new Size(351, 94);
		groupBox_10.TabIndex = 94;
		groupBox_10.TabStop = false;
		groupBox_10.Text = Class439.smethod_0(-435344037);
		checkBox_12.AutoSize = true;
		checkBox_12.Location = new Point(11, 19);
		checkBox_12.Name = Class439.smethod_0(-435344093);
		checkBox_12.Size = new Size(59, 17);
		checkBox_12.TabIndex = 99;
		checkBox_12.Text = Class439.smethod_0(-435344080);
		checkBox_12.UseVisualStyleBackColor = true;
		checkBox_12.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_13.AutoSize = true;
		checkBox_13.Location = new Point(211, 66);
		checkBox_13.Name = Class439.smethod_0(-435344115);
		checkBox_13.Size = new Size(97, 17);
		checkBox_13.TabIndex = 98;
		checkBox_13.Text = Class439.smethod_0(-435344106);
		checkBox_13.UseVisualStyleBackColor = true;
		checkBox_13.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_6.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_6.FormattingEnabled = true;
		comboBox_6.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435369017),
			Class439.smethod_0(-435368993)
		});
		comboBox_6.Location = new Point(255, 40);
		comboBox_6.Name = Class439.smethod_0(-435344134);
		comboBox_6.Size = new Size(42, 21);
		comboBox_6.TabIndex = 79;
		comboBox_6.TextChanged += dateTimePicker_2_ValueChanged;
		label_24.AutoSize = true;
		label_24.Location = new Point(8, 43);
		label_24.Name = Class439.smethod_0(-435344139);
		label_24.Size = new Size(141, 13);
		label_24.TabIndex = 75;
		label_24.Text = Class439.smethod_0(-435344164);
		numericUpDown_9.Location = new Point(155, 41);
		numericUpDown_9.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_9.Name = Class439.smethod_0(-435344208);
		numericUpDown_9.Size = new Size(94, 20);
		numericUpDown_9.TabIndex = 76;
		numericUpDown_9.ValueChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_10.Location = new Point(116, 65);
		numericUpDown_10.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_10.Name = Class439.smethod_0(-435344250);
		numericUpDown_10.Size = new Size(83, 20);
		numericUpDown_10.TabIndex = 81;
		numericUpDown_10.ValueChanged += dateTimePicker_2_ValueChanged;
		label_25.AutoSize = true;
		label_25.Location = new Point(8, 68);
		label_25.Name = Class439.smethod_0(-435344276);
		label_25.Size = new Size(102, 13);
		label_25.TabIndex = 80;
		label_25.Text = Class439.smethod_0(-435344312);
		checkBox_14.AutoSize = true;
		checkBox_14.Location = new Point(492, 123);
		checkBox_14.Name = Class439.smethod_0(-435344297);
		checkBox_14.Size = new Size(107, 17);
		checkBox_14.TabIndex = 91;
		checkBox_14.Text = Class439.smethod_0(-435344321);
		checkBox_14.UseVisualStyleBackColor = true;
		checkBox_14.CheckedChanged += dateTimePicker_2_ValueChanged;
		groupBox_11.Controls.Add(dateTimePicker_0);
		groupBox_11.Controls.Add(label_26);
		groupBox_11.Controls.Add(checkBox_15);
		groupBox_11.Controls.Add(checkBox_16);
		groupBox_11.Controls.Add(checkBox_17);
		groupBox_11.Controls.Add(checkBox_18);
		groupBox_11.Controls.Add(checkBox_19);
		groupBox_11.Controls.Add(checkBox_20);
		groupBox_11.Location = new Point(7, 18);
		groupBox_11.Name = Class439.smethod_0(-435344377);
		groupBox_11.Size = new Size(181, 130);
		groupBox_11.TabIndex = 93;
		groupBox_11.TabStop = false;
		groupBox_11.Text = Class439.smethod_0(-435343389);
		dateTimePicker_0.Format = DateTimePickerFormat.Time;
		dateTimePicker_0.Location = new Point(71, 100);
		dateTimePicker_0.Name = Class439.smethod_0(-435343417);
		dateTimePicker_0.ShowUpDown = true;
		dateTimePicker_0.Size = new Size(76, 20);
		dateTimePicker_0.TabIndex = 52;
		dateTimePicker_0.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_0.ValueChanged += dateTimePicker_2_ValueChanged;
		label_26.AutoSize = true;
		label_26.Location = new Point(10, 104);
		label_26.Name = Class439.smethod_0(-435343403);
		label_26.Size = new Size(55, 13);
		label_26.TabIndex = 51;
		label_26.Text = Class439.smethod_0(-435341795);
		checkBox_15.AutoSize = true;
		checkBox_15.Location = new Point(90, 72);
		checkBox_15.Name = Class439.smethod_0(-435343432);
		checkBox_15.Size = new Size(68, 17);
		checkBox_15.TabIndex = 5;
		checkBox_15.Text = Class439.smethod_0(-435343479);
		checkBox_15.UseVisualStyleBackColor = true;
		checkBox_15.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_16.AutoSize = true;
		checkBox_16.Location = new Point(91, 52);
		checkBox_16.Name = Class439.smethod_0(-435343464);
		checkBox_16.Size = new Size(54, 17);
		checkBox_16.TabIndex = 4;
		checkBox_16.Text = Class439.smethod_0(-435343509);
		checkBox_16.UseVisualStyleBackColor = true;
		checkBox_16.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_17.AutoSize = true;
		checkBox_17.Location = new Point(91, 30);
		checkBox_17.Name = Class439.smethod_0(-435343516);
		checkBox_17.Size = new Size(70, 17);
		checkBox_17.TabIndex = 3;
		checkBox_17.Text = Class439.smethod_0(-435343499);
		checkBox_17.UseVisualStyleBackColor = true;
		checkBox_17.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_18.AutoSize = true;
		checkBox_18.Location = new Point(10, 72);
		checkBox_18.Name = Class439.smethod_0(-435343548);
		checkBox_18.Size = new Size(83, 17);
		checkBox_18.TabIndex = 2;
		checkBox_18.Text = Class439.smethod_0(-435343574);
		checkBox_18.UseVisualStyleBackColor = true;
		checkBox_18.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_19.AutoSize = true;
		checkBox_19.Location = new Point(10, 50);
		checkBox_19.Name = Class439.smethod_0(-435343558);
		checkBox_19.Size = new Size(67, 17);
		checkBox_19.TabIndex = 1;
		checkBox_19.Text = Class439.smethod_0(-435343606);
		checkBox_19.UseVisualStyleBackColor = true;
		checkBox_19.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_20.AutoSize = true;
		checkBox_20.Location = new Point(10, 29);
		checkBox_20.Name = Class439.smethod_0(-435343612);
		checkBox_20.Size = new Size(64, 17);
		checkBox_20.TabIndex = 0;
		checkBox_20.Text = Class439.smethod_0(-435343593);
		checkBox_20.UseVisualStyleBackColor = true;
		checkBox_20.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_21.AutoSize = true;
		checkBox_21.Location = new Point(208, 123);
		checkBox_21.Name = Class439.smethod_0(-435343648);
		checkBox_21.Size = new Size(111, 17);
		checkBox_21.TabIndex = 86;
		checkBox_21.Text = Class439.smethod_0(-435343625);
		checkBox_21.UseVisualStyleBackColor = true;
		checkBox_21.CheckedChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_11.Location = new Point(325, 122);
		numericUpDown_11.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_11.Minimum = new decimal(new int[4] { 60, 0, 0, 0 });
		numericUpDown_11.Name = Class439.smethod_0(-435343649);
		numericUpDown_11.Size = new Size(91, 20);
		numericUpDown_11.TabIndex = 87;
		numericUpDown_11.Value = new decimal(new int[4] { 180, 0, 0, 0 });
		numericUpDown_11.ValueChanged += dateTimePicker_2_ValueChanged;
		label_27.AutoSize = true;
		label_27.Location = new Point(422, 125);
		label_27.Name = Class439.smethod_0(-435343709);
		label_27.Size = new Size(47, 13);
		label_27.TabIndex = 88;
		label_27.Text = Class439.smethod_0(-435345486);
		groupBox_12.Controls.Add(label_28);
		groupBox_12.Controls.Add(numericUpDown_12);
		groupBox_12.Controls.Add(label_29);
		groupBox_12.Controls.Add(numericUpDown_13);
		groupBox_12.Controls.Add(label_30);
		groupBox_12.Controls.Add(numericUpDown_14);
		groupBox_12.Controls.Add(label_31);
		groupBox_12.Controls.Add(label_32);
		groupBox_12.Controls.Add(label_33);
		groupBox_12.Location = new Point(204, 18);
		groupBox_12.Name = Class439.smethod_0(-435343695);
		groupBox_12.Size = new Size(265, 94);
		groupBox_12.TabIndex = 93;
		groupBox_12.TabStop = false;
		groupBox_12.Text = Class439.smethod_0(-435343718);
		label_28.AutoSize = true;
		label_28.Location = new Point(203, 65);
		label_28.Name = Class439.smethod_0(-435343721);
		label_28.Size = new Size(47, 13);
		label_28.TabIndex = 13;
		label_28.Text = Class439.smethod_0(-435345486);
		numericUpDown_12.Location = new Point(151, 64);
		numericUpDown_12.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_12.Name = Class439.smethod_0(-435343746);
		numericUpDown_12.Size = new Size(44, 20);
		numericUpDown_12.TabIndex = 12;
		numericUpDown_12.ValueChanged += dateTimePicker_2_ValueChanged;
		label_29.AutoSize = true;
		label_29.Location = new Point(203, 43);
		label_29.Name = Class439.smethod_0(-435343804);
		label_29.Size = new Size(47, 13);
		label_29.TabIndex = 11;
		label_29.Text = Class439.smethod_0(-435345486);
		numericUpDown_13.Location = new Point(151, 42);
		numericUpDown_13.Maximum = new decimal(new int[4] { 10, 0, 0, 0 });
		numericUpDown_13.Name = Class439.smethod_0(-435343825);
		numericUpDown_13.Size = new Size(44, 20);
		numericUpDown_13.TabIndex = 10;
		numericUpDown_13.ValueChanged += dateTimePicker_2_ValueChanged;
		label_30.AutoSize = true;
		label_30.Location = new Point(203, 21);
		label_30.Name = Class439.smethod_0(-435343819);
		label_30.Size = new Size(47, 13);
		label_30.TabIndex = 9;
		label_30.Text = Class439.smethod_0(-435345486);
		numericUpDown_14.Location = new Point(151, 20);
		numericUpDown_14.Maximum = new decimal(new int[4] { 10, 0, 0, 0 });
		numericUpDown_14.Name = Class439.smethod_0(-435343844);
		numericUpDown_14.Size = new Size(44, 20);
		numericUpDown_14.TabIndex = 8;
		numericUpDown_14.ValueChanged += dateTimePicker_2_ValueChanged;
		label_31.AutoSize = true;
		label_31.Location = new Point(19, 66);
		label_31.Name = Class439.smethod_0(-435351045);
		label_31.Size = new Size(125, 13);
		label_31.TabIndex = 2;
		label_31.Text = Class439.smethod_0(-435351077);
		label_32.AutoSize = true;
		label_32.Location = new Point(25, 43);
		label_32.Name = Class439.smethod_0(-435351110);
		label_32.Size = new Size(118, 13);
		label_32.TabIndex = 1;
		label_32.Text = Class439.smethod_0(-435351161);
		label_33.AutoSize = true;
		label_33.Location = new Point(31, 22);
		label_33.Name = Class439.smethod_0(-435351197);
		label_33.Size = new Size(113, 13);
		label_33.TabIndex = 0;
		label_33.Text = Class439.smethod_0(-435351220);
		textBox_3.Location = new Point(310, 11);
		textBox_3.Name = Class439.smethod_0(-435351256);
		textBox_3.Size = new Size(356, 20);
		textBox_3.TabIndex = 129;
		textBox_3.TextChanged += dateTimePicker_2_ValueChanged;
		label_34.AutoSize = true;
		label_34.Location = new Point(266, 14);
		label_34.Name = Class439.smethod_0(-435351259);
		label_34.Size = new Size(33, 13);
		label_34.TabIndex = 128;
		label_34.Text = Class439.smethod_0(-435361930);
		comboBox_7.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_7.FormattingEnabled = true;
		comboBox_7.Location = new Point(311, 39);
		comboBox_7.Name = Class439.smethod_0(-435351244);
		comboBox_7.Size = new Size(356, 21);
		comboBox_7.TabIndex = 127;
		comboBox_7.TextChanged += dateTimePicker_2_ValueChanged;
		label_35.AutoSize = true;
		label_35.Location = new Point(201, 40);
		label_35.Name = Class439.smethod_0(-435351265);
		label_35.Size = new Size(100, 13);
		label_35.TabIndex = 126;
		label_35.Text = Class439.smethod_0(-435351323);
		groupBox_13.Controls.Add(numericUpDown_15);
		groupBox_13.Controls.Add(label_36);
		groupBox_13.Controls.Add(checkBox_22);
		groupBox_13.Controls.Add(numericUpDown_16);
		groupBox_13.Controls.Add(label_37);
		groupBox_13.Controls.Add(numericUpDown_17);
		groupBox_13.Controls.Add(label_38);
		groupBox_13.Controls.Add(dateTimePicker_1);
		groupBox_13.Controls.Add(dateTimePicker_2);
		groupBox_13.Controls.Add(label_39);
		groupBox_13.Controls.Add(label_40);
		groupBox_13.Location = new Point(16, 361);
		groupBox_13.Name = Class439.smethod_0(-435351357);
		groupBox_13.Size = new Size(880, 49);
		groupBox_13.TabIndex = 119;
		groupBox_13.TabStop = false;
		groupBox_13.Text = Class439.smethod_0(-435351379);
		numericUpDown_15.Location = new Point(838, 21);
		numericUpDown_15.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_15.Name = Class439.smethod_0(-435351369);
		numericUpDown_15.Size = new Size(31, 20);
		numericUpDown_15.TabIndex = 92;
		numericUpDown_15.ValueChanged += dateTimePicker_2_ValueChanged;
		label_36.AutoSize = true;
		label_36.Location = new Point(754, 24);
		label_36.Name = Class439.smethod_0(-435351400);
		label_36.Size = new Size(81, 13);
		label_36.TabIndex = 91;
		label_36.Text = Class439.smethod_0(-435351454);
		checkBox_22.AutoSize = true;
		checkBox_22.Location = new Point(655, 22);
		checkBox_22.Name = Class439.smethod_0(-435351436);
		checkBox_22.Size = new Size(101, 17);
		checkBox_22.TabIndex = 90;
		checkBox_22.Text = Class439.smethod_0(-435351460);
		checkBox_22.UseVisualStyleBackColor = true;
		checkBox_22.Visible = false;
		checkBox_22.CheckedChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_16.Location = new Point(436, 20);
		numericUpDown_16.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_16.Name = Class439.smethod_0(-435351514);
		numericUpDown_16.Size = new Size(48, 20);
		numericUpDown_16.TabIndex = 89;
		numericUpDown_16.ValueChanged += dateTimePicker_2_ValueChanged;
		label_37.AutoSize = true;
		label_37.Location = new Point(368, 22);
		label_37.Name = Class439.smethod_0(-435351542);
		label_37.Size = new Size(67, 13);
		label_37.TabIndex = 88;
		label_37.Text = Class439.smethod_0(-435351521);
		numericUpDown_17.Location = new Point(598, 20);
		numericUpDown_17.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_17.Name = Class439.smethod_0(-435350547);
		numericUpDown_17.Size = new Size(48, 20);
		numericUpDown_17.TabIndex = 87;
		numericUpDown_17.ValueChanged += dateTimePicker_2_ValueChanged;
		label_38.AutoSize = true;
		label_38.Location = new Point(492, 23);
		label_38.Name = Class439.smethod_0(-435350539);
		label_38.Size = new Size(104, 13);
		label_38.TabIndex = 86;
		label_38.Text = Class439.smethod_0(-435350572);
		dateTimePicker_1.CustomFormat = Class439.smethod_0(-435350607);
		dateTimePicker_1.Format = DateTimePickerFormat.Custom;
		dateTimePicker_1.Location = new Point(285, 20);
		dateTimePicker_1.Name = Class439.smethod_0(-435350656);
		dateTimePicker_1.ShowUpDown = true;
		dateTimePicker_1.Size = new Size(76, 20);
		dateTimePicker_1.TabIndex = 54;
		dateTimePicker_1.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_1.ValueChanged += dateTimePicker_2_ValueChanged;
		dateTimePicker_2.CustomFormat = Class439.smethod_0(-435350607);
		dateTimePicker_2.Format = DateTimePickerFormat.Custom;
		dateTimePicker_2.Location = new Point(104, 19);
		dateTimePicker_2.Name = Class439.smethod_0(-435350679);
		dateTimePicker_2.ShowUpDown = true;
		dateTimePicker_2.Size = new Size(76, 20);
		dateTimePicker_2.TabIndex = 53;
		dateTimePicker_2.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_2.ValueChanged += dateTimePicker_2_ValueChanged;
		label_39.AutoSize = true;
		label_39.Location = new Point(189, 22);
		label_39.Name = Class439.smethod_0(-435350665);
		label_39.Size = new Size(92, 13);
		label_39.TabIndex = 52;
		label_39.Text = Class439.smethod_0(-435350691);
		label_40.AutoSize = true;
		label_40.Location = new Point(8, 22);
		label_40.Name = Class439.smethod_0(-435350726);
		label_40.Size = new Size(92, 13);
		label_40.TabIndex = 51;
		label_40.Text = Class439.smethod_0(-435350783);
		timer_0.Interval = 500;
		timer_0.Tick += timer_0_Tick;
		checkBox_29.AutoSize = true;
		checkBox_29.Location = new Point(207, 150);
		checkBox_29.Name = Class439.smethod_0(-435344783);
		checkBox_29.Size = new Size(139, 17);
		checkBox_29.TabIndex = 105;
		checkBox_29.Text = Class439.smethod_0(-435344814);
		checkBox_29.UseVisualStyleBackColor = true;
		numericUpDown_22.Location = new Point(448, 148);
		numericUpDown_22.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_22.Name = Class439.smethod_0(-435344833);
		numericUpDown_22.Size = new Size(57, 20);
		numericUpDown_22.TabIndex = 104;
		label_51.AutoSize = true;
		label_51.Location = new Point(426, 152);
		label_51.Name = Class439.smethod_0(-435344866);
		label_51.Size = new Size(16, 13);
		label_51.TabIndex = 103;
		label_51.Text = Class439.smethod_0(-435343893);
		numericUpDown_23.Location = new Point(355, 148);
		numericUpDown_23.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_23.Name = Class439.smethod_0(-435343904);
		numericUpDown_23.Size = new Size(57, 20);
		numericUpDown_23.TabIndex = 101;
		label_52.AutoSize = true;
		label_52.Location = new Point(520, 152);
		label_52.Name = Class439.smethod_0(-435349193);
		label_52.Size = new Size(47, 13);
		label_52.TabIndex = 102;
		label_52.Text = Class439.smethod_0(-435345486);
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		AutoScroll = true;
		AutoSize = true;
		base.ClientSize = new Size(1817, 731);
		base.Controls.Add(tabControl_0);
		base.Controls.Add(panel_0);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435352954);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435352954);
		base.FormClosed += GForm51_FormClosed;
		panel_0.ResumeLayout(performLayout: false);
		panel_0.PerformLayout();
		tabControl_0.ResumeLayout(performLayout: false);
		tabPage_0.ResumeLayout(performLayout: false);
		tabPage_0.PerformLayout();
		panel_1.ResumeLayout(performLayout: false);
		panel_1.PerformLayout();
		panel_2.ResumeLayout(performLayout: false);
		tabControl_1.ResumeLayout(performLayout: false);
		tabPage_1.ResumeLayout(performLayout: false);
		panel_3.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_1).EndInit();
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_2).EndInit();
		((ISupportInitialize)dataGridView_3).EndInit();
		panel_4.ResumeLayout(performLayout: false);
		panel_4.PerformLayout();
		tabPage_2.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_4).EndInit();
		((ISupportInitialize)dataGridView_5).EndInit();
		((ISupportInitialize)dataGridView_6).EndInit();
		panel_5.ResumeLayout(performLayout: false);
		panel_5.PerformLayout();
		((ISupportInitialize)dataGridView_0).EndInit();
		contextMenuStrip_1.ResumeLayout(performLayout: false);
		tabPage_3.ResumeLayout(performLayout: false);
		contextMenuStrip_2.ResumeLayout(performLayout: false);
		panel_6.ResumeLayout(performLayout: false);
		panel_6.PerformLayout();
		tabPage_4.ResumeLayout(performLayout: false);
		tabPage_4.PerformLayout();
		groupBox_18.ResumeLayout(performLayout: false);
		groupBox_18.PerformLayout();
		((ISupportInitialize)numericUpDown_21).EndInit();
		groupBox_14.ResumeLayout(performLayout: false);
		groupBox_14.PerformLayout();
		groupBox_15.ResumeLayout(performLayout: false);
		groupBox_15.PerformLayout();
		((ISupportInitialize)numericUpDown_18).EndInit();
		((ISupportInitialize)numericUpDown_19).EndInit();
		groupBox_16.ResumeLayout(performLayout: false);
		groupBox_16.PerformLayout();
		groupBox_17.ResumeLayout(performLayout: false);
		groupBox_17.PerformLayout();
		((ISupportInitialize)numericUpDown_20).EndInit();
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		((ISupportInitialize)numericUpDown_0).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		groupBox_3.ResumeLayout(performLayout: false);
		groupBox_3.PerformLayout();
		((ISupportInitialize)numericUpDown_2).EndInit();
		groupBox_4.ResumeLayout(performLayout: false);
		groupBox_4.PerformLayout();
		groupBox_5.ResumeLayout(performLayout: false);
		groupBox_5.PerformLayout();
		((ISupportInitialize)numericUpDown_3).EndInit();
		((ISupportInitialize)numericUpDown_4).EndInit();
		groupBox_6.ResumeLayout(performLayout: false);
		groupBox_6.PerformLayout();
		groupBox_7.ResumeLayout(performLayout: false);
		groupBox_7.PerformLayout();
		((ISupportInitialize)numericUpDown_5).EndInit();
		groupBox_8.ResumeLayout(performLayout: false);
		groupBox_8.PerformLayout();
		((ISupportInitialize)numericUpDown_6).EndInit();
		((ISupportInitialize)numericUpDown_7).EndInit();
		((ISupportInitialize)numericUpDown_8).EndInit();
		groupBox_9.ResumeLayout(performLayout: false);
		groupBox_9.PerformLayout();
		groupBox_10.ResumeLayout(performLayout: false);
		groupBox_10.PerformLayout();
		((ISupportInitialize)numericUpDown_9).EndInit();
		((ISupportInitialize)numericUpDown_10).EndInit();
		groupBox_11.ResumeLayout(performLayout: false);
		groupBox_11.PerformLayout();
		((ISupportInitialize)numericUpDown_11).EndInit();
		groupBox_12.ResumeLayout(performLayout: false);
		groupBox_12.PerformLayout();
		((ISupportInitialize)numericUpDown_12).EndInit();
		((ISupportInitialize)numericUpDown_13).EndInit();
		((ISupportInitialize)numericUpDown_14).EndInit();
		groupBox_13.ResumeLayout(performLayout: false);
		groupBox_13.PerformLayout();
		((ISupportInitialize)numericUpDown_15).EndInit();
		((ISupportInitialize)numericUpDown_16).EndInit();
		((ISupportInitialize)numericUpDown_17).EndInit();
		((ISupportInitialize)numericUpDown_22).EndInit();
		((ISupportInitialize)numericUpDown_23).EndInit();
		ResumeLayout(performLayout: false);
	}

	private void method_8()
	{
		GClass30.smethod_12(brightTrioStrategy_0.label, brightTrioStrategy_0.ActivityLog, string.Empty, bool_0: true);
	}

	private void method_9()
	{
		for (int i = 0; i < brightTrioStrategy_0.lstInstruments.Count; i++)
		{
			if (brightTrioStrategy_0.lstInstruments[i].Enabled)
			{
				brightTrioStrategy_0.OpenInitialLock(brightTrioStrategy_0.lstInstruments[i]);
				Thread.Sleep(brightTrioStrategy_0.PauseBtwOpenLocks * 1000);
			}
		}
	}
}
