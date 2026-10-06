using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAAS.Strategies;
using DAAS.Strategies.Lock;
using FXCommonObjects;
using InstrumentsManagement;

public sealed class GForm32 : Form
{
	private sealed class Class404
	{
		public GForm32 gform32_0;

		public int int_0;

		public string string_0;

		public string string_1;

		public string string_2;

		internal bool method_0(TLockInstrument tlockInstrument_0)
		{
			return tlockInstrument_0.Comment == string_0;
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			if (fxorder_0.Symbol == string_1)
			{
				return fxorder_0.Comment == gform32_0.lockStrategy_0.lstInstruments[int_0].Comment;
			}
			return false;
		}

		internal bool method_2(FXOrder fxorder_0)
		{
			if (fxorder_0.Symbol == string_2)
			{
				return fxorder_0.Comment == gform32_0.lockStrategy_0.lstInstruments[int_0].Comment;
			}
			return false;
		}
	}

	private sealed class Class405
	{
		public GForm32 gform32_0;

		public int int_0;

		internal void method_0()
		{
			gform32_0.lockStrategy_0.CheckForCloseAll(gform32_0.lockStrategy_0.lstInstruments[int_0]);
		}
	}

	[Serializable]
	private sealed class Class406
	{
		public static readonly Class406 class406_0 = new Class406();

		public static Func<GClass47, string> func_0;

		internal string method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name;
		}
	}

	private sealed class Class407
	{
		public GForm32 gform32_0;

		public int int_0;

		internal void method_0()
		{
			gform32_0.lockStrategy_0.OpenInitialLock(gform32_0.lockStrategy_0.lstInstruments[int_0]);
		}
	}

	private sealed class Class408
	{
		public List<FXOrder> list_0;

		public int int_0;

		public Func<TLockInstrument, bool> func_0;

		internal bool method_0(TLockInstrument tlockInstrument_0)
		{
			return tlockInstrument_0.Comment == list_0[int_0].Comment;
		}
	}

	private LockStrategy lockStrategy_0;

	private bool bool_0;

	private List<FXSession> list_0;

	private BindingSource bindingSource_0;

	private BindingSource bindingSource_1;

	private BindingSource bindingSource_2;

	private bool bool_1;

	private string string_0;

	private GClass57 gclass57_0;

	private IContainer icontainer_0;

	private System.Windows.Forms.Timer timer_0;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

	private ToolStripMenuItem toolStripMenuItem_1;

	private ToolStripMenuItem toolStripMenuItem_2;

	private ToolStripMenuItem toolStripMenuItem_3;

	private ToolStripMenuItem toolStripMenuItem_4;

	private ToolStripMenuItem toolStripMenuItem_5;

	private ToolStripMenuItem toolStripMenuItem_6;

	private Panel panel_0;

	private TabControl tabControl_0;

	private TabPage tabPage_0;

	private GroupBox groupBox_0;

	private RadioButton radioButton_0;

	private RadioButton radioButton_1;

	private GroupBox groupBox_1;

	private CheckBox checkBox_0;

	private CheckBox checkBox_1;

	private ComboBox comboBox_0;

	private Label label_0;

	private NumericUpDown numericUpDown_0;

	private NumericUpDown numericUpDown_1;

	private Label label_1;

	private CheckBox checkBox_2;

	private GroupBox groupBox_2;

	public DateTimePicker dateTimePicker_0;

	private Label label_2;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private CheckBox checkBox_5;

	private CheckBox checkBox_6;

	private CheckBox checkBox_7;

	private CheckBox checkBox_8;

	private CheckBox checkBox_9;

	private NumericUpDown numericUpDown_2;

	private Label label_3;

	private GroupBox groupBox_3;

	private Label label_4;

	private NumericUpDown numericUpDown_3;

	private Label label_5;

	private NumericUpDown numericUpDown_4;

	private Label label_6;

	private NumericUpDown numericUpDown_5;

	private Label label_7;

	private Label label_8;

	private Label label_9;

	private TextBox textBox_0;

	private Label label_10;

	private ComboBox comboBox_1;

	private Label label_11;

	private GroupBox groupBox_4;

	private NumericUpDown numericUpDown_6;

	private Label label_12;

	private NumericUpDown numericUpDown_7;

	private Label label_13;

	public DateTimePicker dateTimePicker_1;

	public DateTimePicker dateTimePicker_2;

	private Label label_14;

	private Label label_15;

	private TabPage tabPage_1;

	private Panel panel_1;

	private Splitter splitter_0;

	private Splitter splitter_1;

	private Panel panel_2;

	private TabControl tabControl_1;

	private TabPage tabPage_2;

	private Panel panel_3;

	public DataGridView dataGridView_0;

	private Panel panel_4;

	private Label label_16;

	private Label label_17;

	private TabPage tabPage_3;

	public DataGridView dataGridView_1;

	private Panel panel_5;

	private Label label_18;

	private Label label_19;

	public DataGridView dataGridView_2;

	private TabPage tabPage_4;

	public ListBox listBox_0;

	private Splitter splitter_2;

	private Panel panel_6;

	private TextBox textBox_1;

	private Label label_20;

	private Button button_0;

	private Button button_1;

	private ImageList imageList_0;

	public DataGridView dataGridView_3;

	private Splitter splitter_3;

	public DataGridView dataGridView_4;

	private Splitter splitter_4;

	private ToolStripMenuItem toolStripMenuItem_7;

	private Button button_2;

	private Button button_3;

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

	private CheckBox checkBox_10;

	private ToolStripMenuItem toolStripMenuItem_8;

	private ComboBox comboBox_2;

	private Label label_21;

	private CheckBox checkBox_11;

	private GroupBox groupBox_5;

	private GroupBox groupBox_6;

	private CheckBox checkBox_12;

	private ComboBox comboBox_3;

	private CheckBox checkBox_13;

	private ComboBox comboBox_4;

	private GroupBox groupBox_7;

	private TextBox textBox_2;

	private Label label_22;

	private RichTextBox richTextBox_0;

	private GroupBox groupBox_8;

	private CheckBox checkBox_14;

	private NumericUpDown numericUpDown_8;

	private Label label_23;

	private NumericUpDown numericUpDown_9;

	private Label label_24;

	private NumericUpDown numericUpDown_10;

	private Label label_25;

	private Label label_26;

	private Label label_27;

	private ComboBox comboBox_5;

	private Label label_28;

	private GroupBox groupBox_9;

	private NumericUpDown numericUpDown_11;

	private Label label_29;

	private GroupBox groupBox_10;

	private GroupBox groupBox_11;

	private CheckBox checkBox_15;

	private ComboBox comboBox_6;

	private CheckBox checkBox_16;

	private ComboBox comboBox_7;

	private GroupBox groupBox_12;

	private TextBox textBox_3;

	private Label label_30;

	private RichTextBox richTextBox_1;

	private ComboBox comboBox_8;

	private Label label_31;

	private GroupBox groupBox_13;

	private NumericUpDown numericUpDown_12;

	private Label label_32;

	private GroupBox groupBox_14;

	private CheckBox checkBox_17;

	private NumericUpDown numericUpDown_13;

	private Label label_33;

	private NumericUpDown numericUpDown_14;

	private Label label_34;

	private NumericUpDown numericUpDown_15;

	private Label label_35;

	private Label label_36;

	private Label label_37;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_28;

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

	private DataGridViewButtonColumn dataGridViewButtonColumn_0;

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

	private DataGridViewButtonColumn dataGridViewButtonColumn_1;

	private ContextMenuStrip contextMenuStrip_1;

	private ToolStripMenuItem toolStripMenuItem_9;

	private ToolStripMenuItem toolStripMenuItem_10;

	private ToolStripMenuItem toolStripMenuItem_11;

	private CheckBox checkBox_18;

	private CheckBox checkBox_19;

	private ContextMenuStrip contextMenuStrip_2;

	private ToolStripMenuItem toolStripMenuItem_12;

	private CheckBox checkBox_20;

	private CheckBox checkBox_21;

	private ToolStripMenuItem toolStripMenuItem_13;

	private ToolStripMenuItem toolStripMenuItem_14;

	private ToolStripMenuItem toolStripMenuItem_15;

	private ToolStripMenuItem toolStripMenuItem_16;

	private CheckBox checkBox_22;

	private CheckBox checkBox_23;

	private CheckBox checkBox_24;

	private CheckBox checkBox_25;

	private NumericUpDown numericUpDown_16;

	private Label label_38;

	private Label label_39;

	private NumericUpDown numericUpDown_17;

	private Label label_40;

	private Label label_41;

	private NumericUpDown numericUpDown_18;

	private Label label_42;

	private Label label_43;

	private Label label_44;

	private NumericUpDown numericUpDown_19;

	private Label label_45;

	private Label label_46;

	private NumericUpDown numericUpDown_20;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_52;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_53;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_54;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_1;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_55;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_56;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_57;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_58;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_59;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_60;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_61;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_62;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_63;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_64;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_3;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_4;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_2;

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

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_75;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_76;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_77;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_78;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_79;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_80;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_81;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_82;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_83;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_84;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_85;

	private GroupBox groupBox_15;

	private Label label_47;

	private CheckBox checkBox_26;

	private NumericUpDown numericUpDown_21;

	private Label label_48;

	private CheckBox checkBox_27;

	private NumericUpDown numericUpDown_22;

	private Label label_49;

	private NumericUpDown numericUpDown_23;

	private Label label_50;

	private NumericUpDown numericUpDown_24;

	private CheckBox checkBox_28;

	private ToolStripMenuItem toolStripMenuItem_17;

	private CheckBox checkBox_29;

	private CheckBox checkBox_30;

	private CheckBox checkBox_31;

	private CheckBox checkBox_32;

	private NumericUpDown numericUpDown_25;

	private Label label_51;

	private NumericUpDown numericUpDown_26;

	private Label label_52;

	private CheckBox checkBox_33;

	private NumericUpDown numericUpDown_27;

	private Label label_53;

	private NumericUpDown numericUpDown_28;

	public GForm32(LockStrategy lockStrategy_1, string string_1, List<FXSession> list_1, GClass57 gclass57_1)
	{
		list_0 = list_1;
		lockStrategy_0 = lockStrategy_1;
		string_0 = string_1;
		method_8();
		gclass57_0 = gclass57_1;
		method_0();
		Text = Class439.smethod_0(-435369936) + lockStrategy_1.label;
		GClass30.smethod_10(dataGridView_2);
		GClass30.smethod_10(dataGridView_0);
		GClass30.smethod_10(dataGridView_3);
		GClass30.smethod_10(dataGridView_1);
		GClass30.smethod_10(dataGridView_4);
		DataGridViewComboBoxColumn obj = dataGridView_2.Columns[dataGridViewComboBoxColumn_1.DisplayIndex] as DataGridViewComboBoxColumn;
		obj.Items.Add(Class439.smethod_0(-435408758));
		obj.Items.Add(Class439.smethod_0(-435416498));
		obj.Items.Add(Class439.smethod_0(-435416458));
		obj.Items.Add(Class439.smethod_0(-435416506));
		obj.Items.Add(Class439.smethod_0(-435390404));
		obj.Items.Add(Class439.smethod_0(-435416490));
		bindingSource_0 = new BindingSource();
		bindingSource_1 = new BindingSource();
		bindingSource_2 = new BindingSource();
		bindingSource_0.DataSource = list_1;
		bindingSource_1.DataSource = list_1;
		bindingSource_2.DataSource = list_1;
		comboBox_1.DataSource = bindingSource_0;
		comboBox_8.DataSource = bindingSource_1;
		comboBox_5.DataSource = bindingSource_2;
		comboBox_1.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_1.ValueMember = Class439.smethod_0(-435369967);
		comboBox_8.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_8.ValueMember = Class439.smethod_0(-435369967);
		comboBox_5.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_5.ValueMember = Class439.smethod_0(-435369967);
		if (string_0[1] == '0')
		{
			comboBox_2.Items.Remove(Class439.smethod_0(-435366515));
		}
		if (string_0[2] == '0')
		{
			comboBox_2.Items.Remove(Class439.smethod_0(-435311658));
		}
		if (string_0[3] == '0')
		{
			comboBox_2.Items.Remove(Class439.smethod_0(-435311709));
		}
		if (string_0[7] == '0')
		{
			comboBox_2.Items.Remove(Class439.smethod_0(-435361651));
		}
		if (string_0[14] == '0')
		{
			dataGridViewTextBoxColumn_52.Visible = false;
		}
		if (string_0[25] == '0')
		{
			checkBox_27.Visible = false;
			numericUpDown_24.Visible = false;
			label_50.Visible = false;
			numericUpDown_23.Visible = false;
			label_49.Visible = false;
			numericUpDown_22.Visible = false;
		}
		comboBox_2.Visible = false;
		label_21.Visible = false;
		if (lockStrategy_0 != null)
		{
			method_2();
			comboBox_2.SelectedIndex = comboBox_2.Items.IndexOf(lockStrategy_0.type.ToString());
			checkBox_11.Checked = lockStrategy_0.singleSession;
			checkBox_10.Checked = lockStrategy_0.autorun;
			Text = lockStrategy_0.type.ToString() + Class439.smethod_0(-435368985) + gclass57_0.method_3(Class439.smethod_0(-435358168)) + Class439.smethod_0(-435406247) + lockStrategy_0.label + Class439.smethod_0(-435388342) + gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435406247) + lockStrategy_0.connectionsInfo();
			label_17.Text = gclass57_0.method_3(Class439.smethod_0(-435368973)) + Class439.smethod_0(-435356964) + lockStrategy_0.SlowSessionName1;
			label_16.Text = gclass57_0.method_3(Class439.smethod_0(-435368973)) + Class439.smethod_0(-435356964) + lockStrategy_0.SlowSessionName2;
			label_19.Text = gclass57_0.method_3(Class439.smethod_0(-435369015)) + Class439.smethod_0(-435356964) + lockStrategy_0.SlowSessionName1;
			label_18.Text = gclass57_0.method_3(Class439.smethod_0(-435369015)) + Class439.smethod_0(-435356964) + lockStrategy_0.SlowSessionName2;
			button_3.Enabled = lockStrategy_0.status == StrategyStatus.Stopped;
			button_2.Enabled = lockStrategy_0.status == StrategyStatus.Running;
			toolStripMenuItem_5.Enabled = lockStrategy_0.status == StrategyStatus.Running;
			if (lockStrategy_0.status == StrategyStatus.Running)
			{
				tabPage_0.smethod_0(bool_0: true);
			}
			comboBox_1.SelectedItem = lockStrategy_0.FastSession;
			comboBox_8.SelectedItem = lockStrategy_0.SlowSession1;
			comboBox_5.SelectedItem = lockStrategy_0.SlowSession2;
			textBox_0.Text = lockStrategy_0.label;
			textBox_3.Text = lockStrategy_0.suffix1;
			richTextBox_1.Text = lockStrategy_0.Mapping1.Replace(';', '\n');
			textBox_2.Text = lockStrategy_0.suffix2;
			richTextBox_0.Text = lockStrategy_0.Mapping2.Replace(';', '\n');
			dateTimePicker_2.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, lockStrategy_0.TimeToStartTrade.Hours, lockStrategy_0.TimeToStartTrade.Minutes, lockStrategy_0.TimeToStartTrade.Seconds);
			dateTimePicker_1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, lockStrategy_0.TimeToStopTrade.Hours, lockStrategy_0.TimeToStopTrade.Minutes, lockStrategy_0.TimeToStopTrade.Seconds);
			numericUpDown_7.Value = lockStrategy_0.MinOrdLifetime;
			numericUpDown_6.Value = lockStrategy_0.TradePause;
			checkBox_29.Checked = lockStrategy_0.ReverseTrading;
			numericUpDown_15.Value = lockStrategy_0.OffsetCalcPeriod1;
			numericUpDown_14.Value = lockStrategy_0.OffsetCalcInterval1;
			numericUpDown_13.Value = lockStrategy_0.OffsetCalcMinticks1;
			checkBox_17.Checked = lockStrategy_0.VerboseOffsetToLog1;
			numericUpDown_10.Value = lockStrategy_0.OffsetCalcPeriod2;
			numericUpDown_9.Value = lockStrategy_0.OffsetCalcInterval2;
			numericUpDown_8.Value = lockStrategy_0.OffsetCalcMinticks2;
			checkBox_14.Checked = lockStrategy_0.VerboseOffsetToLog2;
			numericUpDown_12.Value = lockStrategy_0.MaxLockAttempts1;
			numericUpDown_11.Value = lockStrategy_0.MaxLockAttempts2;
			checkBox_2.Checked = lockStrategy_0.UseNewsFilter;
			radioButton_0.Checked = lockStrategy_0.NewsAction == 1;
			radioButton_1.Checked = lockStrategy_0.NewsAction == 0;
			checkBox_16.Checked = lockStrategy_0.OpenWithLimitOrders1;
			checkBox_15.Checked = lockStrategy_0.CloseWithLimitOrders1;
			comboBox_7.Text = lockStrategy_0.LimitOrdersTypeOpen1;
			comboBox_6.Text = lockStrategy_0.LimitOrdersTypeClose1;
			checkBox_13.Checked = lockStrategy_0.OpenWithLimitOrders2;
			checkBox_12.Checked = lockStrategy_0.CloseWithLimitOrders2;
			comboBox_4.Text = lockStrategy_0.LimitOrdersTypeOpen2;
			comboBox_3.Text = lockStrategy_0.LimitOrdersTypeClose2;
			checkBox_19.Checked = lockStrategy_0.allowArbitrage1;
			checkBox_18.Checked = lockStrategy_0.allowArbitrage2;
			checkBox_21.Checked = lockStrategy_0.CloseWithSL1;
			checkBox_20.Checked = lockStrategy_0.CloseWithSL2;
			checkBox_25.Checked = lockStrategy_0.AllowOpen1;
			checkBox_24.Checked = lockStrategy_0.AllowClose1;
			checkBox_23.Checked = lockStrategy_0.AllowOpen2;
			checkBox_22.Checked = lockStrategy_0.AllowClose2;
			checkBox_0.Checked = lockStrategy_0.EnableEquityControl;
			bool_0 = lockStrategy_0.EnableEquityControl;
			if (lockStrategy_0.MaxEquityLossPercent > 0)
			{
				numericUpDown_0.Value = lockStrategy_0.MaxEquityLossPercent;
				comboBox_0.Text = Class439.smethod_0(-435369017);
			}
			else if (lockStrategy_0.MaxEquityLossValue > 0)
			{
				numericUpDown_0.Value = lockStrategy_0.MaxEquityLossValue;
				comboBox_0.Text = Class439.smethod_0(-435368993);
			}
			numericUpDown_1.Value = lockStrategy_0.EquityLowBarrrier;
			checkBox_9.Checked = lockStrategy_0.ReopenLock;
			numericUpDown_2.Value = lockStrategy_0.ReopenDelay;
			checkBox_8.Checked = lockStrategy_0.CloseOnMonday;
			checkBox_7.Checked = lockStrategy_0.CloseOnTuesday;
			checkBox_6.Checked = lockStrategy_0.CloseOnWednesday;
			checkBox_5.Checked = lockStrategy_0.CloseOnThursday;
			checkBox_4.Checked = lockStrategy_0.CloseOnFriday;
			checkBox_3.Checked = lockStrategy_0.CloseOnSaturday;
			dateTimePicker_0.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, lockStrategy_0.CloseTime.Hours, lockStrategy_0.CloseTime.Minutes, lockStrategy_0.CloseTime.Seconds);
			numericUpDown_3.Value = lockStrategy_0.PauseBtwArbOrders;
			numericUpDown_4.Value = lockStrategy_0.PauseBtwOpenLocks;
			numericUpDown_5.Value = lockStrategy_0.PauseBtwCloseLocks;
			checkBox_1.Checked = lockStrategy_0.CheckSpreads;
			numericUpDown_16.Value = lockStrategy_0.HardSLFactor;
			numericUpDown_18.Value = lockStrategy_0.MaxDelay1;
			numericUpDown_17.Value = lockStrategy_0.MaxDelay2;
			numericUpDown_20.Value = lockStrategy_0.TPDelay1;
			numericUpDown_19.Value = lockStrategy_0.TPDelay2;
			checkBox_26.Checked = lockStrategy_0.sendExecutionTimeAlerts;
			numericUpDown_21.Value = lockStrategy_0.maxExecutionTime;
			numericUpDown_28.Value = lockStrategy_0.randomTimeCorrectionFrom;
			numericUpDown_27.Value = lockStrategy_0.randomTimeCorrectionTo;
			checkBox_33.Checked = lockStrategy_0.randomTimeCorrection;
			checkBox_32.Checked = lockStrategy_0.randomPauseCorrection;
			numericUpDown_26.Value = lockStrategy_0.randomPauseCorrectionFrom;
			numericUpDown_25.Value = lockStrategy_0.randomPauseCorrectionTo;
			checkBox_30.Checked = lockStrategy_0.RealComments1;
			checkBox_31.Checked = lockStrategy_0.RealComments2;
			if (string_0[25] != '0')
			{
				checkBox_27.Checked = lockStrategy_0.randomLots;
				numericUpDown_24.Value = (decimal)lockStrategy_0.minRandomLot;
				numericUpDown_23.Value = (decimal)lockStrategy_0.maxRandomLot;
				numericUpDown_22.Value = (decimal)lockStrategy_0.stepRandomLot;
			}
			checkBox_28.Checked = lockStrategy_0.DisableTradingAfterDisconnect;
			checkBox_32.Visible = false;
			numericUpDown_26.Visible = false;
			numericUpDown_25.Visible = false;
			label_51.Visible = false;
			label_52.Visible = false;
			button_1.Text = ((lockStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
			if (lockStrategy_0.label != string.Empty)
			{
				GClass30.smethod_4(global::MainForm.string_3 + Class439.smethod_0(-435369029) + lockStrategy_0.label, dataGridView_2);
				GClass30.smethod_5(global::MainForm.string_3 + Class439.smethod_0(-435369029) + lockStrategy_0.label, dataGridView_2);
			}
			for (int i = 0; i < lockStrategy_0.lstInstruments.Count; i++)
			{
				if (!dataGridViewComboBoxColumn_0.Items.Contains(lockStrategy_0.lstInstruments[i].Name))
				{
					dataGridViewComboBoxColumn_0.Items.Add(lockStrategy_0.lstInstruments[i].Name);
				}
			}
			foreach (TLockInstrument lstInstrument in lockStrategy_0.lstInstruments)
			{
				DataGridViewRowCollection rows = dataGridView_2.Rows;
				object[] values = lstInstrument.SplitInfo();
				rows.Add(values);
			}
			GClass30.smethod_9(dataGridView_0);
			GClass30.smethod_9(dataGridView_1);
			GClass30.smethod_9(dataGridView_3);
			GClass30.smethod_9(dataGridView_4);
			GClass30.smethod_9(dataGridView_2);
			try
			{
				for (int j = 0; j < lockStrategy_0.lstOpenedOrders1.Count; j++)
				{
					FXOrder fxorder_ = lockStrategy_0.lstOpenedOrders1[j];
					DataGridViewRowCollection rows2 = dataGridView_0.Rows;
					object[] values = fxorder_.smethod_0();
					rows2.Add(values);
				}
				for (int k = 0; k < lockStrategy_0.lstOpenedOrders2.Count; k++)
				{
					FXOrder fxorder_2 = lockStrategy_0.lstOpenedOrders2[k];
					DataGridViewRowCollection rows3 = dataGridView_3.Rows;
					object[] values = fxorder_2.smethod_0();
					rows3.Add(values);
				}
			}
			catch (Exception)
			{
			}
			if (lockStrategy_0.SlowSessionName1 == string.Empty || lockStrategy_0.SlowSessionName2 == string.Empty)
			{
				tabControl_0.SelectedTab = tabPage_0;
			}
		}
		GClass30.smethod_6(toolStripMenuItem_0, dataGridView_2);
		if (string_0[14] == '0')
		{
			toolStripMenuItem_0.DropDownItems.RemoveAt(dataGridViewTextBoxColumn_52.DisplayIndex);
		}
		foreach (ToolStripMenuItem dropDownItem in toolStripMenuItem_0.DropDownItems)
		{
			dropDownItem.Click += method_1;
		}
		GClass30.smethod_8(toolStripMenuItem_0, dataGridView_2);
		timer_0.Enabled = true;
		GClass17.smethod_1(button_0);
		button_0.Enabled = false;
	}

	private void method_0()
	{
		checkBox_30.Text = gclass57_0.method_3(Class439.smethod_0(-435311683));
		checkBox_31.Text = gclass57_0.method_3(Class439.smethod_0(-435311683));
		checkBox_11.Text = gclass57_0.method_3(Class439.smethod_0(-435357974));
		groupBox_10.Text = gclass57_0.method_3(Class439.smethod_0(-435369079)) + Class439.smethod_0(-435369081);
		groupBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369079)) + Class439.smethod_0(-435369060);
		checkBox_19.Text = gclass57_0.method_3(Class439.smethod_0(-435369067));
		checkBox_18.Text = gclass57_0.method_3(Class439.smethod_0(-435369067));
		checkBox_25.Text = gclass57_0.method_3(Class439.smethod_0(-435369117));
		checkBox_23.Text = gclass57_0.method_3(Class439.smethod_0(-435369117));
		checkBox_21.Text = gclass57_0.method_3(Class439.smethod_0(-435369095));
		checkBox_20.Text = gclass57_0.method_3(Class439.smethod_0(-435369095));
		label_42.Text = gclass57_0.method_3(Class439.smethod_0(-435369097));
		label_40.Text = gclass57_0.method_3(Class439.smethod_0(-435369097));
		label_41.Text = gclass57_0.method_3(Class439.smethod_0(-435369139));
		label_39.Text = gclass57_0.method_3(Class439.smethod_0(-435369139));
		label_21.Text = gclass57_0.method_3(Class439.smethod_0(-435358146));
		checkBox_10.Text = gclass57_0.method_3(Class439.smethod_0(-435369125));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369135));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
		button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369169));
		button_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369179));
		tabPage_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369165));
		tabPage_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369207));
		tabPage_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369209));
		label_10.Text = gclass57_0.method_3(Class439.smethod_0(-435358168));
		label_11.Text = gclass57_0.method_3(Class439.smethod_0(-435369187));
		label_31.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435369081);
		label_28.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435369060);
		groupBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369247));
		label_15.Text = gclass57_0.method_3(Class439.smethod_0(-435369217));
		label_14.Text = gclass57_0.method_3(Class439.smethod_0(-435369227));
		label_13.Text = gclass57_0.method_3(Class439.smethod_0(-435369277));
		label_12.Text = gclass57_0.method_3(Class439.smethod_0(-435369255));
		groupBox_14.Text = gclass57_0.method_3(Class439.smethod_0(-435369257));
		label_37.Text = gclass57_0.method_3(Class439.smethod_0(-435369299));
		label_34.Text = gclass57_0.method_3(Class439.smethod_0(-435369285));
		label_36.Text = gclass57_0.method_3(Class439.smethod_0(-435369295));
		label_33.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_35.Text = gclass57_0.method_3(Class439.smethod_0(-435369340));
		checkBox_17.Text = gclass57_0.method_3(Class439.smethod_0(-435366340));
		groupBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435369257));
		label_27.Text = gclass57_0.method_3(Class439.smethod_0(-435369299));
		label_24.Text = gclass57_0.method_3(Class439.smethod_0(-435369285));
		label_26.Text = gclass57_0.method_3(Class439.smethod_0(-435369295));
		label_23.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_25.Text = gclass57_0.method_3(Class439.smethod_0(-435369340));
		checkBox_14.Text = gclass57_0.method_3(Class439.smethod_0(-435366340));
		groupBox_12.Text = gclass57_0.method_3(Class439.smethod_0(-435369326));
		label_30.Text = gclass57_0.method_3(Class439.smethod_0(-435369368));
		groupBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369326));
		label_22.Text = gclass57_0.method_3(Class439.smethod_0(-435369368));
		groupBox_13.Text = gclass57_0.method_3(Class439.smethod_0(-435369370));
		label_32.Text = gclass57_0.method_3(Class439.smethod_0(-435369348));
		groupBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435369370));
		label_29.Text = gclass57_0.method_3(Class439.smethod_0(-435369348));
		groupBox_11.Text = gclass57_0.method_3(Class439.smethod_0(-435369398));
		checkBox_16.Text = gclass57_0.method_3(Class439.smethod_0(-435369408));
		checkBox_15.Text = gclass57_0.method_3(Class439.smethod_0(-435369378));
		groupBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369398));
		checkBox_13.Text = gclass57_0.method_3(Class439.smethod_0(-435369408));
		checkBox_12.Text = gclass57_0.method_3(Class439.smethod_0(-435369378));
		groupBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369388));
		groupBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369438));
		checkBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435369416));
		checkBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369418));
		checkBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369460));
		checkBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369446));
		checkBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369456));
		checkBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435368466));
		label_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368476));
		groupBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435368462));
		label_9.Text = gclass57_0.method_3(Class439.smethod_0(-435368504));
		label_8.Text = gclass57_0.method_3(Class439.smethod_0(-435368506));
		label_7.Text = gclass57_0.method_3(Class439.smethod_0(-435368484));
		label_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		checkBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435368534));
		label_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		groupBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368544));
		checkBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368514));
		label_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368524));
		label_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368574));
		checkBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435311733));
		checkBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368552));
		radioButton_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368554));
		radioButton_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368596));
		label_38.Text = gclass57_0.method_3(Class439.smethod_0(-435368582));
		tabPage_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368592));
		tabPage_3.Text = gclass57_0.method_3(Class439.smethod_0(-435368626));
		label_20.Text = gclass57_0.method_3(Class439.smethod_0(-435368636));
		dataGridViewCheckBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368514));
		dataGridViewComboBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368622));
		dataGridViewTextBoxColumn_53.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355377)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_54.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355377)) + Class439.smethod_0(-435369060);
		dataGridViewComboBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368661));
		dataGridViewCheckBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355387));
		dataGridViewTextBoxColumn_57.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355373));
		dataGridViewTextBoxColumn_58.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355415));
		dataGridViewTextBoxColumn_59.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355417));
		dataGridViewComboBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355395));
		dataGridViewTextBoxColumn_60.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355445));
		dataGridViewTextBoxColumn_61.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368671)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_62.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368671)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_63.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368641)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_64.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368641)) + Class439.smethod_0(-435369060);
		dataGridViewComboBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368651));
		dataGridViewComboBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435398831));
		dataGridViewCheckBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368701));
		dataGridViewTextBoxColumn_65.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368679)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_66.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368679)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_67.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368681)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_68.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368681)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_69.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368723));
		dataGridViewTextBoxColumn_70.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368709));
		dataGridViewTextBoxColumn_71.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368719)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_72.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368719)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_73.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368753)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_74.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368753)) + Class439.smethod_0(-435369060);
		dataGridViewCheckBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368763));
		dataGridViewTextBoxColumn_75.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_76.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368791));
		dataGridViewTextBoxColumn_77.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355455));
		dataGridViewTextBoxColumn_78.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355425));
		dataGridViewTextBoxColumn_79.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368793)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_80.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368793)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_81.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368771)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_82.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368771)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_83.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368821)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_84.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368821)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_85.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368831));
		dataGridViewTextBoxColumn_28.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_29.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_30.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_31.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_32.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_33.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_34.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_37.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_38.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_39.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_40.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_41.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_42.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_43.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_44.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_45.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_46.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_49.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_50.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_51.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_5.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_6.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_7.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_8.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_9.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368476));
		dataGridViewTextBoxColumn_10.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368913));
		dataGridViewTextBoxColumn_11.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368923));
		dataGridViewTextBoxColumn_12.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368909));
		dataGridViewTextBoxColumn_13.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_14.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_15.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_16.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_17.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_18.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_19.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_20.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_21.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_22.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_23.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368476));
		dataGridViewTextBoxColumn_24.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368913));
		dataGridViewTextBoxColumn_25.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368923));
		dataGridViewTextBoxColumn_26.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368909));
		dataGridViewTextBoxColumn_27.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		toolStripMenuItem_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368951));
		toolStripMenuItem_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368953));
		toolStripMenuItem_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368931));
		toolStripMenuItem_3.Text = gclass57_0.method_3(Class439.smethod_0(-435367957));
		toolStripMenuItem_4.Text = gclass57_0.method_3(Class439.smethod_0(-435367967));
		toolStripMenuItem_7.Text = gclass57_0.method_3(Class439.smethod_0(-435367937));
		toolStripMenuItem_5.Text = gclass57_0.method_3(Class439.smethod_0(-435367947));
		toolStripMenuItem_8.Text = gclass57_0.method_3(Class439.smethod_0(-435367997));
		toolStripMenuItem_13.Text = gclass57_0.method_3(Class439.smethod_0(-435355435));
		toolStripMenuItem_14.Text = gclass57_0.method_3(Class439.smethod_0(-435367975));
		toolStripMenuItem_15.Text = gclass57_0.method_3(Class439.smethod_0(-435367977));
		toolStripMenuItem_16.Text = gclass57_0.method_3(Class439.smethod_0(-435355485));
		toolStripMenuItem_9.Text = gclass57_0.method_3(Class439.smethod_0(-435368019));
		toolStripMenuItem_11.Text = gclass57_0.method_3(Class439.smethod_0(-435368005));
		toolStripMenuItem_10.Text = gclass57_0.method_3(Class439.smethod_0(-435368015));
	}

	private void method_1(object sender, EventArgs e)
	{
		ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
		toolStripMenuItem.Checked = !toolStripMenuItem.Checked;
		GClass30.smethod_7(dataGridView_2, toolStripMenuItem.Text, toolStripMenuItem.Checked);
	}

	private void dataGridView_2_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (lockStrategy_0 == null)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= lockStrategy_0.lstInstruments.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewCheckBoxColumn_0.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[num].Enabled = Convert.ToBoolean(dataGridView_2.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].EditedFormattedValue);
			}
			if (columnIndex == dataGridViewCheckBoxColumn_2.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[num].IncludeSpreadInDiffCalc = Convert.ToBoolean(dataGridView_2.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_2.DisplayIndex].EditedFormattedValue);
			}
			if (columnIndex == dataGridViewCheckBoxColumn_3.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[num].OffsetCalc = Convert.ToBoolean(dataGridView_2.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_3.DisplayIndex].EditedFormattedValue);
			}
			if (columnIndex == dataGridViewCheckBoxColumn_1.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[num].SpreadSL = Convert.ToBoolean(dataGridView_2.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].EditedFormattedValue);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406277) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (comboBox_1.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368059)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (comboBox_8.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368095), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (comboBox_8.smethod_10())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368065)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (comboBox_5.SelectedItem == null && !checkBox_11.Checked)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368075), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (!checkBox_11.Checked && comboBox_5.smethod_10())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368065)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (numericUpDown_0.Value != 0m && comboBox_0.Text == string.Empty)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368125)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			comboBox_0.Focus();
			comboBox_0.DroppedDown = true;
			return;
		}
		if (GClass30.smethod_1(textBox_0.Text))
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368103)), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (((FXSession)comboBox_8.SelectedItem).quoteConnectionType != SessionType.MT4 && checkBox_21.Checked)
		{
			checkBox_21.Checked = false;
		}
		if (comboBox_5.SelectedItem != null && ((FXSession)comboBox_5.SelectedItem).quoteConnectionType != SessionType.MT4 && checkBox_20.Checked)
		{
			checkBox_20.Checked = false;
		}
		if (checkBox_33.Checked && numericUpDown_28.Value >= numericUpDown_27.Value)
		{
			MessageBox.Show(Class439.smethod_0(-435368105), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		lockStrategy_0.type = (StrategyType)Enum.Parse(typeof(StrategyType), comboBox_2.SelectedItem.ToString());
		lockStrategy_0.singleSession = checkBox_11.Checked;
		lockStrategy_0.autorun = checkBox_10.Checked;
		lockStrategy_0.label = textBox_0.Text;
		lockStrategy_0.FastSession = (FXSession)comboBox_1.SelectedItem;
		lockStrategy_0.FastSessionName = lockStrategy_0.FastSession.SessionName;
		if (lockStrategy_0.singleSession)
		{
			lockStrategy_0.SlowSession1 = (FXSession)comboBox_8.SelectedItem;
			lockStrategy_0.SlowSessionName1 = lockStrategy_0.SlowSession1.SessionName;
			lockStrategy_0.SlowSession2 = (FXSession)comboBox_8.SelectedItem;
			lockStrategy_0.SlowSessionName2 = lockStrategy_0.SlowSession1.SessionName;
			lockStrategy_0.Mapping1 = richTextBox_1.Text.Replace('\n', ';');
			lockStrategy_0.suffix1 = textBox_3.Text;
			lockStrategy_0.Mapping2 = richTextBox_1.Text.Replace('\n', ';');
			lockStrategy_0.suffix2 = textBox_3.Text;
			lockStrategy_0.CloseWithLimitOrders1 = checkBox_15.Checked;
			lockStrategy_0.OpenWithLimitOrders1 = checkBox_16.Checked;
			lockStrategy_0.LimitOrdersTypeClose1 = comboBox_6.Text;
			lockStrategy_0.LimitOrdersTypeOpen1 = comboBox_7.Text;
			lockStrategy_0.CloseWithLimitOrders2 = checkBox_15.Checked;
			lockStrategy_0.OpenWithLimitOrders2 = checkBox_16.Checked;
			lockStrategy_0.LimitOrdersTypeClose2 = comboBox_6.Text;
			lockStrategy_0.LimitOrdersTypeOpen2 = comboBox_7.Text;
			lockStrategy_0.OffsetCalcPeriod1 = (int)numericUpDown_15.Value;
			lockStrategy_0.OffsetCalcInterval1 = (int)numericUpDown_14.Value;
			lockStrategy_0.OffsetCalcMinticks1 = (int)numericUpDown_13.Value;
			lockStrategy_0.VerboseOffsetToLog1 = checkBox_17.Checked;
			lockStrategy_0.OffsetCalcPeriod2 = (int)numericUpDown_15.Value;
			lockStrategy_0.OffsetCalcInterval2 = (int)numericUpDown_14.Value;
			lockStrategy_0.OffsetCalcMinticks2 = (int)numericUpDown_13.Value;
			lockStrategy_0.VerboseOffsetToLog2 = checkBox_17.Checked;
			lockStrategy_0.MaxLockAttempts1 = (int)numericUpDown_12.Value;
			lockStrategy_0.MaxLockAttempts2 = (int)numericUpDown_11.Value;
			lockStrategy_0.allowArbitrage1 = checkBox_19.Checked;
			lockStrategy_0.allowArbitrage2 = checkBox_19.Checked;
			lockStrategy_0.CloseWithSL1 = checkBox_21.Checked;
			lockStrategy_0.CloseWithSL2 = checkBox_21.Checked;
			lockStrategy_0.MaxDelay1 = (int)numericUpDown_18.Value;
			lockStrategy_0.MaxDelay2 = (int)numericUpDown_18.Value;
			lockStrategy_0.TPDelay1 = (int)numericUpDown_20.Value;
			lockStrategy_0.TPDelay2 = (int)numericUpDown_20.Value;
			lockStrategy_0.RealComments1 = checkBox_30.Checked;
			lockStrategy_0.RealComments2 = checkBox_30.Checked;
		}
		else
		{
			lockStrategy_0.SlowSession1 = (FXSession)comboBox_8.SelectedItem;
			lockStrategy_0.SlowSessionName1 = lockStrategy_0.SlowSession1.SessionName;
			lockStrategy_0.SlowSession2 = (FXSession)comboBox_5.SelectedItem;
			lockStrategy_0.SlowSessionName2 = lockStrategy_0.SlowSession2.SessionName;
			lockStrategy_0.Mapping1 = richTextBox_1.Text.Replace('\n', ';');
			lockStrategy_0.suffix1 = textBox_3.Text;
			lockStrategy_0.Mapping2 = richTextBox_0.Text.Replace('\n', ';');
			lockStrategy_0.suffix2 = textBox_2.Text;
			lockStrategy_0.CloseWithLimitOrders1 = checkBox_15.Checked;
			lockStrategy_0.OpenWithLimitOrders1 = checkBox_16.Checked;
			lockStrategy_0.LimitOrdersTypeClose1 = comboBox_6.Text;
			lockStrategy_0.LimitOrdersTypeOpen1 = comboBox_7.Text;
			lockStrategy_0.CloseWithLimitOrders2 = checkBox_12.Checked;
			lockStrategy_0.OpenWithLimitOrders2 = checkBox_13.Checked;
			lockStrategy_0.LimitOrdersTypeClose2 = comboBox_3.Text;
			lockStrategy_0.LimitOrdersTypeOpen2 = comboBox_4.Text;
			lockStrategy_0.OffsetCalcPeriod1 = (int)numericUpDown_15.Value;
			lockStrategy_0.OffsetCalcInterval1 = (int)numericUpDown_14.Value;
			lockStrategy_0.OffsetCalcMinticks1 = (int)numericUpDown_13.Value;
			lockStrategy_0.VerboseOffsetToLog1 = checkBox_17.Checked;
			lockStrategy_0.OffsetCalcPeriod2 = (int)numericUpDown_10.Value;
			lockStrategy_0.OffsetCalcInterval2 = (int)numericUpDown_9.Value;
			lockStrategy_0.OffsetCalcMinticks2 = (int)numericUpDown_8.Value;
			lockStrategy_0.VerboseOffsetToLog2 = checkBox_14.Checked;
			lockStrategy_0.MaxLockAttempts1 = (int)numericUpDown_12.Value;
			lockStrategy_0.MaxLockAttempts2 = (int)numericUpDown_11.Value;
			lockStrategy_0.allowArbitrage1 = checkBox_19.Checked;
			lockStrategy_0.allowArbitrage2 = checkBox_18.Checked;
			lockStrategy_0.CloseWithSL1 = checkBox_21.Checked;
			lockStrategy_0.CloseWithSL2 = checkBox_20.Checked;
			lockStrategy_0.AllowOpen1 = checkBox_25.Checked;
			lockStrategy_0.AllowClose1 = checkBox_24.Checked;
			lockStrategy_0.AllowOpen2 = checkBox_23.Checked;
			lockStrategy_0.AllowClose2 = checkBox_22.Checked;
			lockStrategy_0.MaxDelay1 = (int)numericUpDown_18.Value;
			lockStrategy_0.MaxDelay2 = (int)numericUpDown_17.Value;
			lockStrategy_0.TPDelay1 = (int)numericUpDown_20.Value;
			lockStrategy_0.TPDelay2 = (int)numericUpDown_19.Value;
			lockStrategy_0.RealComments1 = checkBox_30.Checked;
			lockStrategy_0.RealComments2 = checkBox_31.Checked;
		}
		lockStrategy_0.CreateMappingList(lockStrategy_0.MappingList1, lockStrategy_0.Mapping1);
		lockStrategy_0.CreateMappingList(lockStrategy_0.MappingList2, lockStrategy_0.Mapping2);
		lockStrategy_0.TimeToStartTrade = new TimeSpan(0, dateTimePicker_2.Value.Hour, dateTimePicker_2.Value.Minute, dateTimePicker_2.Value.Second);
		lockStrategy_0.TimeToStopTrade = new TimeSpan(0, dateTimePicker_1.Value.Hour, dateTimePicker_1.Value.Minute, dateTimePicker_1.Value.Second);
		lockStrategy_0.MinOrdLifetime = (int)numericUpDown_7.Value;
		lockStrategy_0.TradePause = (int)numericUpDown_6.Value;
		lockStrategy_0.ReverseTrading = checkBox_29.Checked;
		lockStrategy_0.UseNewsFilter = checkBox_2.Checked;
		lockStrategy_0.NewsAction = (radioButton_0.Checked ? 1 : 0);
		lockStrategy_0.CloseOnMonday = checkBox_8.Checked;
		lockStrategy_0.CloseOnTuesday = checkBox_7.Checked;
		lockStrategy_0.CloseOnWednesday = checkBox_6.Checked;
		lockStrategy_0.CloseOnThursday = checkBox_5.Checked;
		lockStrategy_0.CloseOnFriday = checkBox_4.Checked;
		lockStrategy_0.CloseOnSaturday = checkBox_3.Checked;
		lockStrategy_0.CloseTime = new TimeSpan(0, dateTimePicker_0.Value.Hour, dateTimePicker_0.Value.Minute, dateTimePicker_0.Value.Second);
		lockStrategy_0.PauseBtwArbOrders = (int)numericUpDown_3.Value;
		lockStrategy_0.PauseBtwOpenLocks = (int)numericUpDown_4.Value;
		lockStrategy_0.PauseBtwCloseLocks = (int)numericUpDown_5.Value;
		lockStrategy_0.ReopenLock = checkBox_9.Checked;
		lockStrategy_0.ReopenDelay = (int)numericUpDown_2.Value;
		lockStrategy_0.randomTimeCorrectionFrom = (int)numericUpDown_28.Value;
		lockStrategy_0.randomTimeCorrectionTo = (int)numericUpDown_27.Value;
		lockStrategy_0.randomTimeCorrection = checkBox_33.Checked;
		lockStrategy_0.randomPauseCorrectionFrom = (int)numericUpDown_26.Value;
		lockStrategy_0.randomPauseCorrectionTo = (int)numericUpDown_25.Value;
		lockStrategy_0.randomPauseCorrection = checkBox_32.Checked;
		lockStrategy_0.EnableEquityControl = checkBox_0.Checked;
		if (comboBox_0.Text == Class439.smethod_0(-435369017))
		{
			lockStrategy_0.MaxEquityLossPercent = (int)numericUpDown_0.Value;
			lockStrategy_0.MaxEquityLossValue = 0;
		}
		else
		{
			lockStrategy_0.MaxEquityLossValue = (int)numericUpDown_0.Value;
			lockStrategy_0.MaxEquityLossPercent = 0;
		}
		lockStrategy_0.EquityLowBarrrier = (int)numericUpDown_1.Value;
		if (!lockStrategy_0.EnableEquityControl)
		{
			lockStrategy_0.TotalInitialEquity = 0.0;
		}
		else if (!bool_0)
		{
			lockStrategy_0.TotalInitialEquity = (lockStrategy_0.SlowSession1.QuotesSession as GInterface0).GetEquity() + (lockStrategy_0.SlowSession2.QuotesSession as GInterface0).GetEquity();
			lockStrategy_0.WriteLog(Class439.smethod_0(-435368169) + lockStrategy_0.TotalInitialEquity.ToString(Class439.smethod_0(-435391441)));
		}
		lockStrategy_0.CheckSpreads = checkBox_1.Checked;
		lockStrategy_0.HardSLFactor = (int)numericUpDown_16.Value;
		lockStrategy_0.sendExecutionTimeAlerts = checkBox_26.Checked;
		lockStrategy_0.maxExecutionTime = (int)numericUpDown_21.Value;
		if (string_0[25] != '0')
		{
			lockStrategy_0.randomLots = checkBox_27.Checked;
			lockStrategy_0.minRandomLot = (double)numericUpDown_24.Value;
			lockStrategy_0.maxRandomLot = (double)numericUpDown_23.Value;
			lockStrategy_0.stepRandomLot = (double)numericUpDown_22.Value;
		}
		lockStrategy_0.DisableTradingAfterDisconnect = checkBox_28.Checked;
		method_2();
		GClass17.smethod_1(button_0);
		button_0.Enabled = false;
	}

	private void method_2()
	{
		if (lockStrategy_0.FastSession == null)
		{
			return;
		}
		dataGridViewComboBoxColumn_0.Items.Clear();
		DataGridViewComboBoxCell.ObjectCollection items = dataGridViewComboBoxColumn_0.Items;
		object[] items2 = lockStrategy_0.FastSession.quoteSession.SymbolsList.Select(Class406.class406_0.method_0).ToArray();
		items.AddRange(items2);
		for (int i = 0; i < lockStrategy_0.lstInstruments.Count; i++)
		{
			if (!dataGridViewComboBoxColumn_0.Items.Contains(lockStrategy_0.lstInstruments[i].Name))
			{
				dataGridViewComboBoxColumn_0.Items.Add(lockStrategy_0.lstInstruments[i].Name);
			}
		}
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		int index = dataGridView_2.SelectedRows[0].Index;
		if (index < lockStrategy_0.lstInstruments.Count && index >= 0)
		{
			lockStrategy_0.lstInstruments[index].MaxDiff1 = -2147483647.0;
			lockStrategy_0.lstInstruments[index].MaxDiff2 = -2147483647.0;
		}
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		TLockInstrument tLockInstrument = new TLockInstrument();
		DataGridViewRowCollection rows = dataGridView_2.Rows;
		object[] values = tLockInstrument.SplitInfo();
		rows.Add(values);
		lockStrategy_0.lstInstruments.Add(tLockInstrument);
	}

	private void toolStripMenuItem_3_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368228)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		try
		{
			if (dataGridView_2.SelectedRows.Count != 0)
			{
				int index = dataGridView_2.SelectedRows[0].Index;
				dataGridView_2.Rows.RemoveAt(index);
				lockStrategy_0.lstInstruments.RemoveAt(index);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368278)) + Class439.smethod_0(-435368288) + gclass57_0.method_3(Class439.smethod_0(-435357058)) + Class439.smethod_0(-435368263) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void dataGridView_2_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		Class404 @class = new Class404();
		@class.gform32_0 = this;
		if (lockStrategy_0 == null || e.ColumnIndex > dataGridViewTextBoxColumn_78.DisplayIndex)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		@class.int_0 = rowIndex;
		if (@class.int_0 >= lockStrategy_0.lstInstruments.Count || @class.int_0 < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewComboBoxColumn_0.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].Name = dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_52.DisplayIndex && string_0[14] == '1')
			{
				lockStrategy_0.lstInstruments[@class.int_0].TradingName = dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_53.DisplayIndex)
			{
				double lots = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				lockStrategy_0.lstInstruments[@class.int_0].Lots1 = lots;
			}
			if (columnIndex == dataGridViewTextBoxColumn_54.DisplayIndex)
			{
				double lots2 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				lockStrategy_0.lstInstruments[@class.int_0].Lots2 = lots2;
			}
			if (columnIndex == dataGridViewComboBoxColumn_1.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].Digits = int.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_55.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].StopLoss = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_56.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].TakeProfit = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_57.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].MinProfit = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_58.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].PipsForMinProfit = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_59.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].TrailingStep = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_2.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].TrailingUnits = dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_60.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].OrderLifeTime = int.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_61.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].Slippage1 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_62.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].Slippage2 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_63.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].Comission1 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_64.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].Comission2 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_4.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].CalcMethod = dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_65.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].DiffToOpen1 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_66.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].DiffToOpen2 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_67.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].MinSpreadSlow1 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_68.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].MinSpreadSlow2 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_69.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].MaxSpreadSlow = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_70.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].MaxSpreadFast = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_71.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].SlowBidOffset1 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_73.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].SlowAskOffset1 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_72.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].SlowBidOffset2 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_74.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].SlowAskOffset2 = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_75.DisplayIndex)
			{
				@class.string_0 = dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString();
				if (lockStrategy_0.lstInstruments.Exists(@class.method_0))
				{
					dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value = @class.string_0 + Class439.smethod_0(-435368266);
				}
				@class.string_1 = lockStrategy_0.GetNameForInstrument(lockStrategy_0.lstInstruments[@class.int_0].Name, lockStrategy_0.suffix1, lockStrategy_0.MappingList1, lockStrategy_0.useSlash1);
				@class.string_2 = lockStrategy_0.GetNameForInstrument(lockStrategy_0.lstInstruments[@class.int_0].Name, lockStrategy_0.suffix2, lockStrategy_0.MappingList2, lockStrategy_0.useSlash2);
				if (lockStrategy_0.lstOpenedOrders1.Exists(@class.method_1) || lockStrategy_0.lstOpenedOrders2.Exists(@class.method_2))
				{
					MessageBox.Show(Class439.smethod_0(-435368308));
					dataGridView_2.CellValueChanged -= dataGridView_2_CellValueChanged;
					dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value = lockStrategy_0.lstInstruments[@class.int_0].Comment;
					dataGridView_2.CellValueChanged += dataGridView_2_CellValueChanged;
					return;
				}
				lockStrategy_0.lstInstruments[@class.int_0].Comment = ((dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value == null) ? string.Empty : dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_76.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].DiffLimit = int.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_77.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].MinTime = int.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_78.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].MinPips = int.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_3.DisplayIndex)
			{
				lockStrategy_0.lstInstruments[@class.int_0].initialSide = dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406247) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void dataGridView_2_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
	{
		DataGridViewComboBoxColumn dataGridViewComboBoxColumn = dataGridViewComboBoxColumn_0;
		if (dataGridView_2.CurrentCellAddress.X == dataGridViewComboBoxColumn.DisplayIndex)
		{
			ComboBox comboBox = (ComboBox)e.Control;
			if (comboBox != null)
			{
				comboBox.DropDownStyle = ComboBoxStyle.DropDown;
			}
		}
	}

	private void dataGridView_2_CellValidated(object sender, DataGridViewCellEventArgs e)
	{
		DataGridViewComboBoxColumn dataGridViewComboBoxColumn = dataGridViewComboBoxColumn_0;
		_ = e.ColumnIndex;
		_ = dataGridViewComboBoxColumn.DisplayIndex;
	}

	private void dataGridView_2_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
	{
		DataGridViewComboBoxColumn dataGridViewComboBoxColumn = dataGridViewComboBoxColumn_0;
		if (e.ColumnIndex == dataGridViewComboBoxColumn.DisplayIndex && !dataGridViewComboBoxColumn.Items.Contains(e.FormattedValue))
		{
			dataGridViewComboBoxColumn.Items.Add(e.FormattedValue);
		}
	}

	private bool method_3(int int_0)
	{
		Class408 @class = new Class408();
		DataGridView dataGridView = null;
		DataGridView dataGridView2 = null;
		@class.list_0 = null;
		List<FXOrder> list = null;
		DataGridViewTextBoxColumn dataGridViewTextBoxColumn = null;
		FXSession fxsession_;
		if (int_0 == 1)
		{
			dataGridView = dataGridView_0;
			dataGridView2 = dataGridView_1;
			@class.list_0 = lockStrategy_0.lstOpenedOrders1;
			list = lockStrategy_0.lstHistoryOrders1;
			dataGridViewTextBoxColumn = dataGridViewTextBoxColumn_39;
			fxsession_ = lockStrategy_0.SlowSession1;
		}
		else
		{
			dataGridView = dataGridView_3;
			dataGridView2 = dataGridView_4;
			@class.list_0 = lockStrategy_0.lstOpenedOrders2;
			list = lockStrategy_0.lstHistoryOrders2;
			dataGridViewTextBoxColumn = dataGridViewTextBoxColumn_51;
			fxsession_ = lockStrategy_0.SlowSession2;
		}
		if (lockStrategy_0 != null)
		{
			try
			{
				if (dataGridView.RowCount != @class.list_0.Count || dataGridView2.RowCount != list.Count || lockStrategy_0.NewOrder)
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
						if (@class.list_0[@class.int_0].HiddenStopLoss.ToString(Class439.smethod_0(-435410649)) != dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_35.DisplayIndex].Value.ToString())
						{
							dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_35.DisplayIndex].Value = @class.list_0[@class.int_0].HiddenStopLoss.ToString(Class439.smethod_0(-435410649));
						}
						if (@class.list_0[@class.int_0].HiddenTakeProfit.ToString(Class439.smethod_0(-435410649)) != dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_36.DisplayIndex].Value.ToString())
						{
							dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_36.DisplayIndex].Value = @class.list_0[@class.int_0].HiddenTakeProfit.ToString(Class439.smethod_0(-435410649));
						}
						TLockInstrument tLockInstrument = lockStrategy_0.lstInstruments.FirstOrDefault(@class.method_0);
						@class.list_0[@class.int_0].smethod_5(fxsession_, 1.0);
						if (tLockInstrument != null)
						{
							@class.list_0[@class.int_0].smethod_6(fxsession_, (int_0 == 1) ? tLockInstrument.Comission1 : tLockInstrument.Comission2);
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

	private bool method_4(TLockInstrument tlockInstrument_0, Color color_0, ref Color color_1, ref Color color_2, ref Color color_3, ref Color color_4)
	{
		bool result = false;
		if (tlockInstrument_0.MaxSpreadSlow != -1.0 && tlockInstrument_0.CurrSpreadSlow1 > tlockInstrument_0.MaxSpreadSlow && color_1 != Color.Red)
		{
			color_1 = Color.Red;
			result = true;
		}
		else if (tlockInstrument_0.MaxSpreadSlow != -1.0 && tlockInstrument_0.CurrSpreadSlow2 > tlockInstrument_0.MaxSpreadSlow && color_1 != Color.Red)
		{
			color_1 = Color.Red;
			result = true;
		}
		else if (tlockInstrument_0.CurrSpreadSlow1 <= tlockInstrument_0.MaxSpreadSlow && tlockInstrument_0.CurrSpreadSlow2 <= tlockInstrument_0.MaxSpreadSlow && color_1 != color_0)
		{
			color_1 = color_0;
			result = true;
		}
		if (tlockInstrument_0.MaxSpreadFast != -1.0 && tlockInstrument_0.CurrSpreadFast > tlockInstrument_0.MaxSpreadFast && color_2 != Color.Red)
		{
			color_2 = Color.Red;
			result = true;
		}
		else if (tlockInstrument_0.MaxSpreadFast != -1.0 && tlockInstrument_0.CurrSpreadFast <= tlockInstrument_0.MaxSpreadFast && color_2 != color_0)
		{
			color_2 = color_0;
			result = true;
		}
		if ((tlockInstrument_0.ProcessingOrder1 || tlockInstrument_0.tempId1 != string.Empty) && color_3 != Color.LightYellow)
		{
			color_3 = Color.LightYellow;
			result = true;
		}
		else if (!tlockInstrument_0.ProcessingOrder1 && tlockInstrument_0.tempId1 == string.Empty && color_3 != color_0)
		{
			color_3 = color_0;
			result = true;
		}
		if ((tlockInstrument_0.ProcessingOrder2 || tlockInstrument_0.tempId2 != string.Empty) && color_4 != Color.LightYellow)
		{
			color_4 = Color.LightYellow;
			result = true;
		}
		else if (!tlockInstrument_0.ProcessingOrder2 && tlockInstrument_0.tempId2 == string.Empty && color_4 != color_0)
		{
			color_4 = color_0;
			result = true;
		}
		return result;
	}

	private void method_5()
	{
		try
		{
			for (int i = 0; i < lockStrategy_0.lstInstruments.Count; i++)
			{
				Color color_ = dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_69.DisplayIndex].Style.BackColor;
				Color color_2 = dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_70.DisplayIndex].Style.BackColor;
				Color color_3 = dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_79.DisplayIndex].Style.BackColor;
				Color color_4 = dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_80.DisplayIndex].Style.BackColor;
				Color color_5 = ((dataGridView_2.SelectedRows[0].Index == i) ? SystemColors.Highlight : Color.White);
				if (method_4(lockStrategy_0.lstInstruments[i], color_5, ref color_, ref color_2, ref color_3, ref color_4))
				{
					if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_69.DisplayIndex].Style.BackColor != color_)
					{
						dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_69.DisplayIndex].Style.BackColor = color_;
						dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_69.DisplayIndex].Style.SelectionBackColor = color_;
					}
					if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_70.DisplayIndex].Style.BackColor != color_2)
					{
						dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_70.DisplayIndex].Style.BackColor = color_2;
						dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_70.DisplayIndex].Style.SelectionBackColor = color_2;
					}
					if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_79.DisplayIndex].Style.BackColor != color_3)
					{
						dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_79.DisplayIndex].Style.BackColor = color_3;
						dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_79.DisplayIndex].Style.SelectionBackColor = color_3;
					}
					if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_80.DisplayIndex].Style.BackColor != color_4)
					{
						dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_80.DisplayIndex].Style.BackColor = color_4;
						dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_80.DisplayIndex].Style.SelectionBackColor = color_4;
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
		if (lockStrategy_0.status == StrategyStatus.Running && textBox_0.Enabled)
		{
			tabPage_0.smethod_0(bool_0: false);
		}
		if (lockStrategy_0.status == StrategyStatus.Stopped && !textBox_0.Enabled)
		{
			tabPage_0.smethod_0(bool_0: true);
		}
		string text = ((lockStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
		if (button_1.Text != text)
		{
			button_1.Text = text;
		}
		for (int i = 0; i < lockStrategy_0.lstInstruments.Count; i++)
		{
			try
			{
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_79.Index].Value = lockStrategy_0.lstInstruments[i].CurrBuyDiff1.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + lockStrategy_0.lstInstruments[i].CurrSellDiff1.ToString(Class439.smethod_0(-435409158));
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_80.Index].Value = lockStrategy_0.lstInstruments[i].CurrBuyDiff2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + lockStrategy_0.lstInstruments[i].CurrSellDiff2.ToString(Class439.smethod_0(-435409158));
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_81.Index].Value = lockStrategy_0.lstInstruments[i].MaxDiff1.ToString(Class439.smethod_0(-435409158));
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_82.Index].Value = lockStrategy_0.lstInstruments[i].MaxDiff2.ToString(Class439.smethod_0(-435409158));
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_83.Index].Value = lockStrategy_0.lstInstruments[i].CurrSpreadSlow1.ToString(Class439.smethod_0(-435409158));
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_84.Index].Value = lockStrategy_0.lstInstruments[i].CurrSpreadSlow2.ToString(Class439.smethod_0(-435409158));
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_85.Index].Value = lockStrategy_0.lstInstruments[i].CurrSpreadFast.ToString(Class439.smethod_0(-435409158));
				object value = dataGridView_2.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value;
				if (value.ToString() == Class439.smethod_0(-435404838) && !lockStrategy_0.lstInstruments[i].Enabled)
				{
					dataGridView_2.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value = Class439.smethod_0(-435404847);
				}
				else if (value.ToString() == Class439.smethod_0(-435404847) && lockStrategy_0.lstInstruments[i].Enabled)
				{
					dataGridView_2.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value = Class439.smethod_0(-435404838);
				}
				if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_71.Index].Value.ToString() != lockStrategy_0.lstInstruments[i].SlowBidOffset1.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_71.Index].Value = lockStrategy_0.lstInstruments[i].SlowBidOffset1.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_72.Index].Value.ToString() != lockStrategy_0.lstInstruments[i].SlowBidOffset2.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_72.Index].Value = lockStrategy_0.lstInstruments[i].SlowBidOffset2.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_73.Index].Value.ToString() != lockStrategy_0.lstInstruments[i].SlowAskOffset1.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_73.Index].Value = lockStrategy_0.lstInstruments[i].SlowAskOffset1.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_74.Index].Value.ToString() != lockStrategy_0.lstInstruments[i].SlowAskOffset2.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_74.Index].Value = lockStrategy_0.lstInstruments[i].SlowAskOffset2.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_53.Index].Value.ToString() != lockStrategy_0.lstInstruments[i].Lots1.ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_53.Index].Value = lockStrategy_0.lstInstruments[i].Lots1.ToString(Class439.smethod_0(-435391441));
				}
				if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_54.Index].Value.ToString() != lockStrategy_0.lstInstruments[i].Lots2.ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_54.Index].Value = lockStrategy_0.lstInstruments[i].Lots2.ToString(Class439.smethod_0(-435391441));
				}
			}
			catch (Exception)
			{
			}
		}
		method_5();
		method_3(1);
		method_3(2);
		lockStrategy_0.NewOrder = false;
		GClass30.smethod_11(listBox_0, lockStrategy_0.ActivityLog);
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (lockStrategy_0.status == StrategyStatus.Running)
		{
			lockStrategy_0.stop();
			button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
			button_2.Enabled = false;
			toolStripMenuItem_5.Enabled = false;
			toolStripMenuItem_7.Enabled = false;
			toolStripMenuItem_8.Enabled = false;
			button_3.Enabled = true;
			tabPage_0.smethod_0(bool_0: true);
		}
		else if (lockStrategy_0.status == StrategyStatus.Stopped && (!button_0.Enabled || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368374)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes))
		{
			lockStrategy_0.start();
			button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369043));
			button_3.Enabled = false;
			button_2.Enabled = true;
			toolStripMenuItem_5.Enabled = true;
			toolStripMenuItem_7.Enabled = true;
			toolStripMenuItem_8.Enabled = true;
			tabPage_0.smethod_0(bool_0: false);
		}
	}

	private void toolStripMenuItem_7_Click(object sender, EventArgs e)
	{
		Class407 @class = new Class407();
		@class.gform32_0 = this;
		if (!lockStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (lockStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (dataGridView_2.SelectedRows.Count != 0)
		{
			_ = dataGridView_2.SelectedRows[0].Index;
			@class.int_0 = dataGridView_2.CurrentCell.RowIndex;
			if (@class.int_0 < lockStrategy_0.lstInstruments.Count && @class.int_0 >= 0)
			{
				Task.Run((Action)@class.method_0);
			}
		}
	}

	private void method_6(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368364)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			lockStrategy_0.ActivityLog.Clear();
		}
	}

	private void method_7(object sender, CancelEventArgs e)
	{
	}

	private void toolStripMenuItem_5_Click(object sender, EventArgs e)
	{
		Class405 @class = new Class405();
		@class.gform32_0 = this;
		if (!lockStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (lockStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			if (dataGridView_2.SelectedRows.Count == 0)
			{
				return;
			}
			_ = dataGridView_2.SelectedRows[0].Index;
			@class.int_0 = dataGridView_2.CurrentCell.RowIndex;
			if (@class.int_0 < lockStrategy_0.lstInstruments.Count && @class.int_0 >= 0)
			{
				TLockInstrument tLockInstrument = lockStrategy_0.lstInstruments[@class.int_0];
				if (!tLockInstrument.ProcessingOrder1 && !tLockInstrument.ProcessingOrder2)
				{
					lockStrategy_0.WriteLog(Class439.smethod_0(-435368414) + tLockInstrument.Name + Class439.smethod_0(-435371746));
					lockStrategy_0.lstInstruments[@class.int_0].CloseAll = true;
					new Thread(@class.method_0).Start();
				}
			}
		}
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368436)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			if (lockStrategy_0.status != 0)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				lockStrategy_0.CloseAllPositions();
			}
		}
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368422)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			lockStrategy_0.WriteLog(Class439.smethod_0(-435368432));
			lockStrategy_0.lstOpenedOrders1.Clear();
			lockStrategy_0.lstOpenedOrders2.Clear();
			lockStrategy_0.NewOrder = true;
		}
	}

	private void textBox_1_KeyDown(object sender, KeyEventArgs e)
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
				if (listBox_0.Items[num].ToString().Contains(textBox_1.Text))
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

	private void GForm32_FormClosed(object sender, FormClosedEventArgs e)
	{
		if (lockStrategy_0 != null && lockStrategy_0.label != string.Empty)
		{
			GClass30.smethod_2(global::MainForm.string_3 + Class439.smethod_0(-435369029) + lockStrategy_0.label, dataGridView_2);
			GClass30.smethod_3(global::MainForm.string_3 + Class439.smethod_0(-435369029) + lockStrategy_0.label, dataGridView_2);
		}
	}

	private void dateTimePicker_2_ValueChanged(object sender, EventArgs e)
	{
		button_0.Enabled = true;
		GClass17.smethod_0(button_0);
	}

	private void toolStripMenuItem_8_Click(object sender, EventArgs e)
	{
		if (!lockStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (lockStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			Task.Run((Action)method_9);
		}
	}

	private void checkBox_11_CheckedChanged(object sender, EventArgs e)
	{
		groupBox_5.Visible = !checkBox_11.Checked;
		dateTimePicker_2_ValueChanged(sender, e);
	}

	private void toolStripMenuItem_9_Click(object sender, EventArgs e)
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

	private void toolStripMenuItem_10_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < listBox_0.Items.Count; i++)
		{
			listBox_0.SetSelected(i, value: true);
		}
	}

	private void toolStripMenuItem_11_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435342881)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			Task.Factory.StartNew(method_10);
		}
	}

	private void toolStripMenuItem_12_Click(object sender, EventArgs e)
	{
		ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
		List<FXOrder> list = null;
		int index = 0;
		DataGridView dataGridView = null;
		if (toolStripMenuItem == null || !(toolStripMenuItem.Owner is ContextMenuStrip { SourceControl: var sourceControl }))
		{
			return;
		}
		if (sourceControl == dataGridView_0)
		{
			if (dataGridView_0.SelectedRows.Count == 0)
			{
				return;
			}
			index = dataGridView_0.SelectedRows[0].Index;
			list = lockStrategy_0.lstOpenedOrders1;
			dataGridView = dataGridView_0;
		}
		if (sourceControl == dataGridView_3)
		{
			if (dataGridView_3.SelectedRows.Count == 0)
			{
				return;
			}
			index = dataGridView_3.SelectedRows[0].Index;
			list = lockStrategy_0.lstOpenedOrders2;
			dataGridView = dataGridView_3;
		}
		dataGridView.Rows.RemoveAt(index);
		list.RemoveAt(index);
	}

	private void comboBox_8_SelectionChangeCommitted(object sender, EventArgs e)
	{
		checkBox_21.Visible = ((FXSession)comboBox_8.SelectedItem).tradeConnectionType == SessionType.MT4;
	}

	private void comboBox_5_SelectionChangeCommitted(object sender, EventArgs e)
	{
		checkBox_20.Visible = ((FXSession)comboBox_5.SelectedItem).tradeConnectionType == SessionType.MT4;
	}

	private void toolStripMenuItem_13_Click(object sender, EventArgs e)
	{
		if (!lockStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435355533)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (lockStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		for (int i = 0; i < lockStrategy_0.lstInstruments.Count; i++)
		{
			if (!(lockStrategy_0.lstInstruments[i].CurrSpreadSlow1 <= 0.0) && !(lockStrategy_0.lstInstruments[i].CurrSpreadSlow2 <= 0.0))
			{
				double currSpreadSlow = lockStrategy_0.lstInstruments[i].CurrSpreadSlow1;
				double currSpreadSlow2 = lockStrategy_0.lstInstruments[i].CurrSpreadSlow2;
				double num = Math.Max(currSpreadSlow, currSpreadSlow2);
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_55.DisplayIndex].Value = Math.Max(Math.Round(num * 2.0, 0), 10.0);
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Value = Math.Max(Math.Round(num * 20.0, 0), 100.0);
				dataGridView_2.Rows[i].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].Value = Class439.smethod_0(-435404847);
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Value = Math.Max(Math.Round(num * 2.0, 0), 10.0);
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_61.DisplayIndex].Value = Math.Round(lockStrategy_0.lstInstruments[i].CurrSpreadSlow1 * 2.0, 0);
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Value = Math.Round(lockStrategy_0.lstInstruments[i].CurrSpreadSlow2 * 2.0, 0);
				if (lockStrategy_0.lstInstruments[i].CalcMethod == DiffCalcMethod.SpreadCorrected.ToString())
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_65.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow * 1.2, 0), 10.0);
				}
				else
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_65.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow * 2.0, 0), 10.0);
				}
				if (lockStrategy_0.lstInstruments[i].CalcMethod == DiffCalcMethod.SpreadCorrected.ToString())
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_66.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow2 * 1.2, 0), 10.0);
				}
				else
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_66.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow2 * 2.0, 0), 10.0);
				}
			}
		}
	}

	private void toolStripMenuItem_15_Click(object sender, EventArgs e)
	{
		string value = ((sender == toolStripMenuItem_14) ? Class439.smethod_0(-435404838) : Class439.smethod_0(-435404847));
		for (int i = 0; i < lockStrategy_0.lstInstruments.Count; i++)
		{
			dataGridView_2.Rows[i].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Value = value;
			lockStrategy_0.lstInstruments[i].Enabled = sender == toolStripMenuItem_14;
		}
	}

	private void toolStripMenuItem_16_Click(object sender, EventArgs e)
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
			TLockInstrument tLockInstrument = new TLockInstrument();
			tLockInstrument.ReadFromString(text);
			int num = -1;
			foreach (DataGridViewRow item in (IEnumerable)dataGridView_2.Rows)
			{
				if (item.Cells[1].Value.ToString().Equals(tLockInstrument.Name))
				{
					num = item.Index;
					break;
				}
			}
			if (num != -1)
			{
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_55.DisplayIndex].Value = tLockInstrument.StopLoss;
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Value = tLockInstrument.TakeProfit;
				dataGridView_2.Rows[num].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].Value = Class439.smethod_0(-435404847);
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Value = tLockInstrument.MinProfit;
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_61.DisplayIndex].Value = tLockInstrument.Slippage1;
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Value = tLockInstrument.Slippage2;
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_65.DisplayIndex].Value = tLockInstrument.DiffToOpen1;
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_66.DisplayIndex].Value = tLockInstrument.DiffToOpen1;
			}
		}
	}

	private void toolStripMenuItem_4_Click(object sender, EventArgs e)
	{
	}

	private void toolStripMenuItem_17_Click(object sender, EventArgs e)
	{
		string string_ = string.Empty;
		if (GClass30.smethod_16(Class439.smethod_0(-435311743), Class439.smethod_0(-435359983), ref string_) != DialogResult.OK)
		{
			return;
		}
		string text = string.Empty;
		foreach (TLockInstrument lstInstrument in lockStrategy_0.lstInstruments)
		{
			if (lstInstrument.Enabled)
			{
				text = text + lstInstrument.WriteToString() + Class439.smethod_0(-435405166);
			}
		}
		File.WriteAllText(Class439.smethod_0(-435355289) + string_, text, Encoding.ASCII);
	}

	private void groupBox_4_Enter(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_8()
	{
		icontainer_0 = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm32));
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
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		toolStripMenuItem_2 = new ToolStripMenuItem();
		toolStripMenuItem_3 = new ToolStripMenuItem();
		toolStripMenuItem_4 = new ToolStripMenuItem();
		toolStripMenuItem_7 = new ToolStripMenuItem();
		toolStripMenuItem_5 = new ToolStripMenuItem();
		toolStripMenuItem_8 = new ToolStripMenuItem();
		toolStripMenuItem_6 = new ToolStripMenuItem();
		toolStripMenuItem_13 = new ToolStripMenuItem();
		toolStripMenuItem_16 = new ToolStripMenuItem();
		toolStripMenuItem_14 = new ToolStripMenuItem();
		toolStripMenuItem_15 = new ToolStripMenuItem();
		toolStripMenuItem_17 = new ToolStripMenuItem();
		timer_0 = new System.Windows.Forms.Timer(icontainer_0);
		panel_0 = new Panel();
		checkBox_10 = new CheckBox();
		button_3 = new Button();
		button_2 = new Button();
		button_1 = new Button();
		imageList_0 = new ImageList(icontainer_0);
		button_0 = new Button();
		tabControl_0 = new TabControl();
		tabPage_1 = new TabPage();
		panel_1 = new Panel();
		splitter_0 = new Splitter();
		splitter_1 = new Splitter();
		panel_2 = new Panel();
		tabControl_1 = new TabControl();
		tabPage_2 = new TabPage();
		panel_3 = new Panel();
		dataGridView_3 = new DataGridView();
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
		dataGridViewTextBoxColumn_50 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_51 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn_1 = new DataGridViewButtonColumn();
		contextMenuStrip_2 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_12 = new ToolStripMenuItem();
		splitter_3 = new Splitter();
		dataGridView_0 = new DataGridView();
		dataGridViewTextBoxColumn_28 = new DataGridViewTextBoxColumn();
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
		dataGridViewButtonColumn_0 = new DataGridViewButtonColumn();
		panel_4 = new Panel();
		label_16 = new Label();
		label_17 = new Label();
		tabPage_3 = new TabPage();
		dataGridView_4 = new DataGridView();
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
		splitter_4 = new Splitter();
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
		dataGridViewTextBoxColumn_12 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_13 = new DataGridViewTextBoxColumn();
		panel_5 = new Panel();
		label_18 = new Label();
		label_19 = new Label();
		dataGridView_2 = new DataGridView();
		dataGridViewCheckBoxColumn_0 = new DataGridViewCheckBoxColumn();
		dataGridViewComboBoxColumn_0 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_52 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_53 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_54 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_1 = new DataGridViewComboBoxColumn();
		dataGridViewCheckBoxColumn_1 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_55 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_56 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_57 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_58 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_59 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_2 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_60 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_61 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_62 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_63 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_64 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_3 = new DataGridViewComboBoxColumn();
		dataGridViewComboBoxColumn_4 = new DataGridViewComboBoxColumn();
		dataGridViewCheckBoxColumn_2 = new DataGridViewCheckBoxColumn();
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
		dataGridViewCheckBoxColumn_3 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_75 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_76 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_77 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_78 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_79 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_80 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_81 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_82 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_83 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_84 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_85 = new DataGridViewTextBoxColumn();
		tabPage_4 = new TabPage();
		listBox_0 = new ListBox();
		contextMenuStrip_1 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_9 = new ToolStripMenuItem();
		toolStripMenuItem_10 = new ToolStripMenuItem();
		toolStripMenuItem_11 = new ToolStripMenuItem();
		splitter_2 = new Splitter();
		panel_6 = new Panel();
		textBox_1 = new TextBox();
		label_20 = new Label();
		tabPage_0 = new TabPage();
		groupBox_15 = new GroupBox();
		label_47 = new Label();
		checkBox_26 = new CheckBox();
		numericUpDown_21 = new NumericUpDown();
		groupBox_5 = new GroupBox();
		groupBox_6 = new GroupBox();
		checkBox_31 = new CheckBox();
		label_43 = new Label();
		label_44 = new Label();
		numericUpDown_19 = new NumericUpDown();
		label_39 = new Label();
		numericUpDown_17 = new NumericUpDown();
		label_40 = new Label();
		checkBox_22 = new CheckBox();
		checkBox_23 = new CheckBox();
		checkBox_20 = new CheckBox();
		checkBox_18 = new CheckBox();
		checkBox_12 = new CheckBox();
		comboBox_3 = new ComboBox();
		checkBox_13 = new CheckBox();
		comboBox_4 = new ComboBox();
		groupBox_7 = new GroupBox();
		textBox_2 = new TextBox();
		label_22 = new Label();
		richTextBox_0 = new RichTextBox();
		groupBox_8 = new GroupBox();
		checkBox_14 = new CheckBox();
		numericUpDown_8 = new NumericUpDown();
		label_23 = new Label();
		numericUpDown_9 = new NumericUpDown();
		label_24 = new Label();
		numericUpDown_10 = new NumericUpDown();
		label_25 = new Label();
		label_26 = new Label();
		label_27 = new Label();
		comboBox_5 = new ComboBox();
		label_28 = new Label();
		groupBox_9 = new GroupBox();
		numericUpDown_11 = new NumericUpDown();
		label_29 = new Label();
		groupBox_10 = new GroupBox();
		groupBox_11 = new GroupBox();
		checkBox_30 = new CheckBox();
		label_45 = new Label();
		label_46 = new Label();
		numericUpDown_20 = new NumericUpDown();
		label_41 = new Label();
		numericUpDown_18 = new NumericUpDown();
		label_42 = new Label();
		checkBox_24 = new CheckBox();
		checkBox_25 = new CheckBox();
		checkBox_21 = new CheckBox();
		checkBox_19 = new CheckBox();
		checkBox_15 = new CheckBox();
		comboBox_6 = new ComboBox();
		checkBox_16 = new CheckBox();
		comboBox_7 = new ComboBox();
		groupBox_12 = new GroupBox();
		textBox_3 = new TextBox();
		label_30 = new Label();
		richTextBox_1 = new RichTextBox();
		comboBox_8 = new ComboBox();
		label_31 = new Label();
		groupBox_13 = new GroupBox();
		numericUpDown_12 = new NumericUpDown();
		label_32 = new Label();
		groupBox_14 = new GroupBox();
		checkBox_17 = new CheckBox();
		numericUpDown_13 = new NumericUpDown();
		label_33 = new Label();
		numericUpDown_14 = new NumericUpDown();
		label_34 = new Label();
		numericUpDown_15 = new NumericUpDown();
		label_35 = new Label();
		label_36 = new Label();
		label_37 = new Label();
		checkBox_11 = new CheckBox();
		comboBox_2 = new ComboBox();
		label_21 = new Label();
		groupBox_0 = new GroupBox();
		numericUpDown_22 = new NumericUpDown();
		label_49 = new Label();
		numericUpDown_23 = new NumericUpDown();
		label_50 = new Label();
		numericUpDown_24 = new NumericUpDown();
		checkBox_27 = new CheckBox();
		checkBox_33 = new CheckBox();
		numericUpDown_27 = new NumericUpDown();
		label_53 = new Label();
		numericUpDown_28 = new NumericUpDown();
		label_48 = new Label();
		radioButton_0 = new RadioButton();
		radioButton_1 = new RadioButton();
		groupBox_1 = new GroupBox();
		checkBox_0 = new CheckBox();
		checkBox_1 = new CheckBox();
		comboBox_0 = new ComboBox();
		label_0 = new Label();
		numericUpDown_0 = new NumericUpDown();
		numericUpDown_1 = new NumericUpDown();
		label_1 = new Label();
		checkBox_2 = new CheckBox();
		groupBox_2 = new GroupBox();
		dateTimePicker_0 = new DateTimePicker();
		label_2 = new Label();
		checkBox_3 = new CheckBox();
		checkBox_4 = new CheckBox();
		checkBox_5 = new CheckBox();
		checkBox_6 = new CheckBox();
		checkBox_7 = new CheckBox();
		checkBox_8 = new CheckBox();
		checkBox_9 = new CheckBox();
		numericUpDown_2 = new NumericUpDown();
		label_3 = new Label();
		groupBox_3 = new GroupBox();
		label_4 = new Label();
		numericUpDown_3 = new NumericUpDown();
		label_5 = new Label();
		numericUpDown_4 = new NumericUpDown();
		label_6 = new Label();
		numericUpDown_5 = new NumericUpDown();
		label_7 = new Label();
		label_8 = new Label();
		label_9 = new Label();
		textBox_0 = new TextBox();
		label_10 = new Label();
		comboBox_1 = new ComboBox();
		label_11 = new Label();
		groupBox_4 = new GroupBox();
		checkBox_32 = new CheckBox();
		numericUpDown_25 = new NumericUpDown();
		label_51 = new Label();
		numericUpDown_26 = new NumericUpDown();
		label_52 = new Label();
		checkBox_28 = new CheckBox();
		numericUpDown_16 = new NumericUpDown();
		label_38 = new Label();
		checkBox_29 = new CheckBox();
		numericUpDown_6 = new NumericUpDown();
		label_12 = new Label();
		numericUpDown_7 = new NumericUpDown();
		label_13 = new Label();
		dateTimePicker_1 = new DateTimePicker();
		dateTimePicker_2 = new DateTimePicker();
		label_14 = new Label();
		label_15 = new Label();
		contextMenuStrip_0.SuspendLayout();
		panel_0.SuspendLayout();
		tabControl_0.SuspendLayout();
		tabPage_1.SuspendLayout();
		panel_1.SuspendLayout();
		panel_2.SuspendLayout();
		tabControl_1.SuspendLayout();
		tabPage_2.SuspendLayout();
		panel_3.SuspendLayout();
		((ISupportInitialize)dataGridView_3).BeginInit();
		contextMenuStrip_2.SuspendLayout();
		((ISupportInitialize)dataGridView_0).BeginInit();
		panel_4.SuspendLayout();
		tabPage_3.SuspendLayout();
		((ISupportInitialize)dataGridView_4).BeginInit();
		((ISupportInitialize)dataGridView_1).BeginInit();
		panel_5.SuspendLayout();
		((ISupportInitialize)dataGridView_2).BeginInit();
		tabPage_4.SuspendLayout();
		contextMenuStrip_1.SuspendLayout();
		panel_6.SuspendLayout();
		tabPage_0.SuspendLayout();
		groupBox_15.SuspendLayout();
		((ISupportInitialize)numericUpDown_21).BeginInit();
		groupBox_5.SuspendLayout();
		groupBox_6.SuspendLayout();
		((ISupportInitialize)numericUpDown_19).BeginInit();
		((ISupportInitialize)numericUpDown_17).BeginInit();
		groupBox_7.SuspendLayout();
		groupBox_8.SuspendLayout();
		((ISupportInitialize)numericUpDown_8).BeginInit();
		((ISupportInitialize)numericUpDown_9).BeginInit();
		((ISupportInitialize)numericUpDown_10).BeginInit();
		groupBox_9.SuspendLayout();
		((ISupportInitialize)numericUpDown_11).BeginInit();
		groupBox_10.SuspendLayout();
		groupBox_11.SuspendLayout();
		((ISupportInitialize)numericUpDown_20).BeginInit();
		((ISupportInitialize)numericUpDown_18).BeginInit();
		groupBox_12.SuspendLayout();
		groupBox_13.SuspendLayout();
		((ISupportInitialize)numericUpDown_12).BeginInit();
		groupBox_14.SuspendLayout();
		((ISupportInitialize)numericUpDown_13).BeginInit();
		((ISupportInitialize)numericUpDown_14).BeginInit();
		((ISupportInitialize)numericUpDown_15).BeginInit();
		groupBox_0.SuspendLayout();
		((ISupportInitialize)numericUpDown_22).BeginInit();
		((ISupportInitialize)numericUpDown_23).BeginInit();
		((ISupportInitialize)numericUpDown_24).BeginInit();
		((ISupportInitialize)numericUpDown_27).BeginInit();
		((ISupportInitialize)numericUpDown_28).BeginInit();
		groupBox_1.SuspendLayout();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		groupBox_2.SuspendLayout();
		((ISupportInitialize)numericUpDown_2).BeginInit();
		groupBox_3.SuspendLayout();
		((ISupportInitialize)numericUpDown_3).BeginInit();
		((ISupportInitialize)numericUpDown_4).BeginInit();
		((ISupportInitialize)numericUpDown_5).BeginInit();
		groupBox_4.SuspendLayout();
		((ISupportInitialize)numericUpDown_25).BeginInit();
		((ISupportInitialize)numericUpDown_26).BeginInit();
		((ISupportInitialize)numericUpDown_16).BeginInit();
		((ISupportInitialize)numericUpDown_6).BeginInit();
		((ISupportInitialize)numericUpDown_7).BeginInit();
		SuspendLayout();
		contextMenuStrip_0.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[14]
		{
			toolStripMenuItem_0, toolStripMenuItem_1, toolStripMenuItem_2, toolStripMenuItem_3, toolStripMenuItem_4, toolStripMenuItem_7, toolStripMenuItem_5, toolStripMenuItem_8, toolStripMenuItem_6, toolStripMenuItem_13,
			toolStripMenuItem_16, toolStripMenuItem_14, toolStripMenuItem_15, toolStripMenuItem_17
		});
		contextMenuStrip_0.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_0.Size = new Size(268, 312);
		toolStripMenuItem_0.Name = Class439.smethod_0(-435342968);
		toolStripMenuItem_0.Size = new Size(267, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435342952);
		toolStripMenuItem_1.Name = Class439.smethod_0(-435342998);
		toolStripMenuItem_1.Size = new Size(267, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435343026);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_2.Name = Class439.smethod_0(-435343021);
		toolStripMenuItem_2.Size = new Size(267, 22);
		toolStripMenuItem_2.Text = Class439.smethod_0(-435343067);
		toolStripMenuItem_2.Click += toolStripMenuItem_2_Click;
		toolStripMenuItem_3.Name = Class439.smethod_0(-435343090);
		toolStripMenuItem_3.Size = new Size(267, 22);
		toolStripMenuItem_3.Text = Class439.smethod_0(-435343081);
		toolStripMenuItem_3.Click += toolStripMenuItem_3_Click;
		toolStripMenuItem_4.Name = Class439.smethod_0(-435343175);
		toolStripMenuItem_4.Size = new Size(267, 22);
		toolStripMenuItem_4.Text = Class439.smethod_0(-435343256);
		toolStripMenuItem_4.Click += toolStripMenuItem_4_Click;
		toolStripMenuItem_7.Name = Class439.smethod_0(-435343288);
		toolStripMenuItem_7.Size = new Size(267, 22);
		toolStripMenuItem_7.Text = Class439.smethod_0(-435343314);
		toolStripMenuItem_7.Click += toolStripMenuItem_7_Click;
		toolStripMenuItem_5.Name = Class439.smethod_0(-435343300);
		toolStripMenuItem_5.Size = new Size(267, 22);
		toolStripMenuItem_5.Text = Class439.smethod_0(-435343341);
		toolStripMenuItem_5.Click += toolStripMenuItem_5_Click;
		toolStripMenuItem_8.Name = Class439.smethod_0(-435342362);
		toolStripMenuItem_8.Size = new Size(267, 22);
		toolStripMenuItem_8.Text = Class439.smethod_0(-435342424);
		toolStripMenuItem_8.Click += toolStripMenuItem_8_Click;
		toolStripMenuItem_6.Name = Class439.smethod_0(-435354073);
		toolStripMenuItem_6.Size = new Size(267, 22);
		toolStripMenuItem_6.Text = Class439.smethod_0(-435354087);
		toolStripMenuItem_6.Visible = false;
		toolStripMenuItem_13.Name = Class439.smethod_0(-435353117);
		toolStripMenuItem_13.Size = new Size(267, 22);
		toolStripMenuItem_13.Text = Class439.smethod_0(-435353130);
		toolStripMenuItem_13.Click += toolStripMenuItem_13_Click;
		toolStripMenuItem_16.Name = Class439.smethod_0(-435353206);
		toolStripMenuItem_16.Size = new Size(267, 22);
		toolStripMenuItem_16.Text = Class439.smethod_0(-435353233);
		toolStripMenuItem_16.Click += toolStripMenuItem_16_Click;
		toolStripMenuItem_14.Name = Class439.smethod_0(-435342458);
		toolStripMenuItem_14.Size = new Size(267, 22);
		toolStripMenuItem_14.Text = Class439.smethod_0(-435342489);
		toolStripMenuItem_14.Click += toolStripMenuItem_15_Click;
		toolStripMenuItem_15.Name = Class439.smethod_0(-435342476);
		toolStripMenuItem_15.Size = new Size(267, 22);
		toolStripMenuItem_15.Text = Class439.smethod_0(-435342550);
		toolStripMenuItem_15.Click += toolStripMenuItem_15_Click;
		toolStripMenuItem_17.Name = Class439.smethod_0(-435311770);
		toolStripMenuItem_17.Size = new Size(267, 22);
		toolStripMenuItem_17.Text = Class439.smethod_0(-435348825);
		toolStripMenuItem_17.Click += toolStripMenuItem_17_Click;
		timer_0.Interval = 500;
		timer_0.Tick += timer_0_Tick;
		panel_0.Controls.Add(checkBox_10);
		panel_0.Controls.Add(button_3);
		panel_0.Controls.Add(button_2);
		panel_0.Controls.Add(button_1);
		panel_0.Controls.Add(button_0);
		panel_0.Dock = DockStyle.Top;
		panel_0.Location = new Point(0, 0);
		panel_0.Name = Class439.smethod_0(-435386940);
		panel_0.Size = new Size(1372, 38);
		panel_0.TabIndex = 1;
		checkBox_10.AutoSize = true;
		checkBox_10.Location = new Point(389, 12);
		checkBox_10.Name = Class439.smethod_0(-435342536);
		checkBox_10.Size = new Size(110, 17);
		checkBox_10.TabIndex = 5;
		checkBox_10.Text = Class439.smethod_0(-435342584);
		checkBox_10.UseVisualStyleBackColor = true;
		checkBox_10.CheckedChanged += dateTimePicker_2_ValueChanged;
		button_3.Location = new Point(308, 3);
		button_3.Name = Class439.smethod_0(-435342576);
		button_3.Size = new Size(75, 28);
		button_3.TabIndex = 3;
		button_3.Text = Class439.smethod_0(-435342618);
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		button_2.Location = new Point(227, 4);
		button_2.Name = Class439.smethod_0(-435342602);
		button_2.Size = new Size(75, 28);
		button_2.TabIndex = 2;
		button_2.Text = Class439.smethod_0(-435385976);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		button_1.ImageAlign = ContentAlignment.MiddleLeft;
		button_1.ImageList = imageList_0;
		button_1.Location = new Point(144, 4);
		button_1.Name = Class439.smethod_0(-435359968);
		button_1.Size = new Size(77, 28);
		button_1.TabIndex = 1;
		button_1.Text = Class439.smethod_0(-435342652);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		imageList_0.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(Class439.smethod_0(-435342638));
		imageList_0.TransparentColor = Color.Transparent;
		imageList_0.Images.SetKeyName(0, Class439.smethod_0(-435342657));
		button_0.Location = new Point(4, 4);
		button_0.Name = Class439.smethod_0(-435342711);
		button_0.Size = new Size(136, 28);
		button_0.TabIndex = 0;
		button_0.Text = Class439.smethod_0(-435363751);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		tabControl_0.Controls.Add(tabPage_1);
		tabControl_0.Controls.Add(tabPage_4);
		tabControl_0.Controls.Add(tabPage_0);
		tabControl_0.Dock = DockStyle.Fill;
		tabControl_0.Location = new Point(0, 38);
		tabControl_0.Name = Class439.smethod_0(-435342693);
		tabControl_0.SelectedIndex = 0;
		tabControl_0.Size = new Size(1372, 824);
		tabControl_0.TabIndex = 2;
		tabPage_1.Controls.Add(panel_1);
		tabPage_1.Location = new Point(4, 22);
		tabPage_1.Name = Class439.smethod_0(-435342743);
		tabPage_1.Padding = new Padding(3);
		tabPage_1.Size = new Size(1364, 798);
		tabPage_1.TabIndex = 2;
		tabPage_1.Text = Class439.smethod_0(-435342723);
		tabPage_1.UseVisualStyleBackColor = true;
		panel_1.Controls.Add(splitter_0);
		panel_1.Controls.Add(splitter_1);
		panel_1.Controls.Add(panel_2);
		panel_1.Controls.Add(dataGridView_2);
		panel_1.Dock = DockStyle.Fill;
		panel_1.Location = new Point(3, 3);
		panel_1.Name = Class439.smethod_0(-435342760);
		panel_1.Size = new Size(1358, 792);
		panel_1.TabIndex = 5;
		splitter_0.Dock = DockStyle.Bottom;
		splitter_0.Location = new Point(0, 789);
		splitter_0.Name = Class439.smethod_0(-435359892);
		splitter_0.Size = new Size(1358, 3);
		splitter_0.TabIndex = 10;
		splitter_0.TabStop = false;
		splitter_1.Dock = DockStyle.Top;
		splitter_1.Location = new Point(0, 387);
		splitter_1.Name = Class439.smethod_0(-435361842);
		splitter_1.Size = new Size(1358, 3);
		splitter_1.TabIndex = 8;
		splitter_1.TabStop = false;
		panel_2.Controls.Add(tabControl_1);
		panel_2.Dock = DockStyle.Fill;
		panel_2.Location = new Point(0, 387);
		panel_2.Name = Class439.smethod_0(-435342763);
		panel_2.Size = new Size(1358, 405);
		panel_2.TabIndex = 7;
		tabControl_1.Alignment = TabAlignment.Bottom;
		tabControl_1.Controls.Add(tabPage_2);
		tabControl_1.Controls.Add(tabPage_3);
		tabControl_1.Dock = DockStyle.Fill;
		tabControl_1.Location = new Point(0, 0);
		tabControl_1.Name = Class439.smethod_0(-435342789);
		tabControl_1.SelectedIndex = 0;
		tabControl_1.Size = new Size(1358, 405);
		tabControl_1.TabIndex = 2;
		tabPage_2.Controls.Add(panel_3);
		tabPage_2.Location = new Point(4, 4);
		tabPage_2.Name = Class439.smethod_0(-435342839);
		tabPage_2.Padding = new Padding(3);
		tabPage_2.Size = new Size(1350, 379);
		tabPage_2.TabIndex = 0;
		tabPage_2.Text = Class439.smethod_0(-435342824);
		tabPage_2.UseVisualStyleBackColor = true;
		panel_3.Controls.Add(dataGridView_3);
		panel_3.Controls.Add(splitter_3);
		panel_3.Controls.Add(dataGridView_0);
		panel_3.Controls.Add(panel_4);
		panel_3.Dock = DockStyle.Fill;
		panel_3.Location = new Point(3, 3);
		panel_3.Name = Class439.smethod_0(-435362792);
		panel_3.Size = new Size(1344, 373);
		panel_3.TabIndex = 6;
		dataGridView_3.AllowUserToAddRows = false;
		dataGridView_3.AllowUserToDeleteRows = false;
		dataGridView_3.AllowUserToResizeRows = false;
		dataGridView_3.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = SystemColors.Control;
		dataGridViewCellStyle.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.True;
		dataGridView_3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dataGridView_3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_3.Columns.AddRange(dataGridViewTextBoxColumn_40, dataGridViewTextBoxColumn_41, dataGridViewTextBoxColumn_42, dataGridViewTextBoxColumn_43, dataGridViewTextBoxColumn_44, dataGridViewTextBoxColumn_45, dataGridViewTextBoxColumn_46, dataGridViewTextBoxColumn_47, dataGridViewTextBoxColumn_48, dataGridViewTextBoxColumn_49, dataGridViewTextBoxColumn_50, dataGridViewTextBoxColumn_51, dataGridViewButtonColumn_1);
		dataGridView_3.ContextMenuStrip = contextMenuStrip_2;
		dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = SystemColors.Window;
		dataGridViewCellStyle2.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
		dataGridView_3.DefaultCellStyle = dataGridViewCellStyle2;
		dataGridView_3.Dock = DockStyle.Fill;
		dataGridView_3.Location = new Point(668, 25);
		dataGridView_3.Name = Class439.smethod_0(-435341844);
		dataGridView_3.RowHeadersVisible = false;
		dataGridView_3.RowHeadersWidth = 51;
		dataGridView_3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_3.Size = new Size(676, 348);
		dataGridView_3.TabIndex = 11;
		dataGridViewTextBoxColumn_40.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_40.MinimumWidth = 6;
		dataGridViewTextBoxColumn_40.Name = Class439.smethod_0(-435341883);
		dataGridViewTextBoxColumn_40.Width = 125;
		dataGridViewTextBoxColumn_41.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_41.MinimumWidth = 6;
		dataGridViewTextBoxColumn_41.Name = Class439.smethod_0(-435341910);
		dataGridViewTextBoxColumn_41.Width = 111;
		dataGridViewTextBoxColumn_42.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_42.MinimumWidth = 6;
		dataGridViewTextBoxColumn_42.Name = Class439.smethod_0(-435341915);
		dataGridViewTextBoxColumn_42.Width = 40;
		dataGridViewTextBoxColumn_43.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_43.MinimumWidth = 6;
		dataGridViewTextBoxColumn_43.Name = Class439.smethod_0(-435341949);
		dataGridViewTextBoxColumn_43.Width = 40;
		dataGridViewTextBoxColumn_44.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_44.MinimumWidth = 20;
		dataGridViewTextBoxColumn_44.Name = Class439.smethod_0(-435341969);
		dataGridViewTextBoxColumn_44.Width = 80;
		dataGridViewTextBoxColumn_45.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_45.MinimumWidth = 6;
		dataGridViewTextBoxColumn_45.Name = Class439.smethod_0(-435342002);
		dataGridViewTextBoxColumn_45.Width = 55;
		dataGridViewTextBoxColumn_46.HeaderText = Class439.smethod_0(-435376187);
		dataGridViewTextBoxColumn_46.MinimumWidth = 6;
		dataGridViewTextBoxColumn_46.Name = Class439.smethod_0(-435341988);
		dataGridViewTextBoxColumn_46.Width = 50;
		dataGridViewTextBoxColumn_47.HeaderText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_47.MinimumWidth = 6;
		dataGridViewTextBoxColumn_47.Name = Class439.smethod_0(-435342022);
		dataGridViewTextBoxColumn_47.Width = 50;
		dataGridViewTextBoxColumn_48.HeaderText = Class439.smethod_0(-435342025);
		dataGridViewTextBoxColumn_48.MinimumWidth = 6;
		dataGridViewTextBoxColumn_48.Name = Class439.smethod_0(-435342067);
		dataGridViewTextBoxColumn_48.Width = 50;
		dataGridViewTextBoxColumn_49.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_49.MinimumWidth = 6;
		dataGridViewTextBoxColumn_49.Name = Class439.smethod_0(-435342104);
		dataGridViewTextBoxColumn_49.Width = 50;
		dataGridViewTextBoxColumn_50.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_50.MinimumWidth = 6;
		dataGridViewTextBoxColumn_50.Name = Class439.smethod_0(-435342129);
		dataGridViewTextBoxColumn_50.Width = 40;
		dataGridViewTextBoxColumn_51.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_51.MinimumWidth = 6;
		dataGridViewTextBoxColumn_51.Name = Class439.smethod_0(-435342161);
		dataGridViewTextBoxColumn_51.Width = 30;
		dataGridViewButtonColumn_1.HeaderText = string.Empty;
		dataGridViewButtonColumn_1.MinimumWidth = 6;
		dataGridViewButtonColumn_1.Name = Class439.smethod_0(-435342148);
		dataGridViewButtonColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewButtonColumn_1.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewButtonColumn_1.Visible = false;
		dataGridViewButtonColumn_1.Width = 6;
		contextMenuStrip_2.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_2.Items.AddRange(new ToolStripItem[1] { toolStripMenuItem_12 });
		contextMenuStrip_2.Name = Class439.smethod_0(-435342180);
		contextMenuStrip_2.Size = new Size(118, 26);
		toolStripMenuItem_12.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_12.Size = new Size(117, 22);
		toolStripMenuItem_12.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_12.Click += toolStripMenuItem_12_Click;
		splitter_3.Location = new Point(665, 25);
		splitter_3.Name = Class439.smethod_0(-435342223);
		splitter_3.Size = new Size(3, 348);
		splitter_3.TabIndex = 10;
		splitter_3.TabStop = false;
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = SystemColors.Control;
		dataGridViewCellStyle3.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
		dataGridView_0.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewTextBoxColumn_28, dataGridViewTextBoxColumn_29, dataGridViewTextBoxColumn_30, dataGridViewTextBoxColumn_31, dataGridViewTextBoxColumn_32, dataGridViewTextBoxColumn_33, dataGridViewTextBoxColumn_34, dataGridViewTextBoxColumn_35, dataGridViewTextBoxColumn_36, dataGridViewTextBoxColumn_37, dataGridViewTextBoxColumn_38, dataGridViewTextBoxColumn_39, dataGridViewButtonColumn_0);
		dataGridView_0.ContextMenuStrip = contextMenuStrip_2;
		dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = SystemColors.Window;
		dataGridViewCellStyle4.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
		dataGridView_0.DefaultCellStyle = dataGridViewCellStyle4;
		dataGridView_0.Dock = DockStyle.Left;
		dataGridView_0.Location = new Point(0, 25);
		dataGridView_0.Name = Class439.smethod_0(-435342271);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.RowHeadersWidth = 51;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.Size = new Size(665, 348);
		dataGridView_0.TabIndex = 9;
		dataGridViewTextBoxColumn_28.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_28.MinimumWidth = 6;
		dataGridViewTextBoxColumn_28.Name = Class439.smethod_0(-435342291);
		dataGridViewTextBoxColumn_28.Width = 125;
		dataGridViewTextBoxColumn_29.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_29.MinimumWidth = 6;
		dataGridViewTextBoxColumn_29.Name = Class439.smethod_0(-435342286);
		dataGridViewTextBoxColumn_29.Width = 111;
		dataGridViewTextBoxColumn_30.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_30.MinimumWidth = 6;
		dataGridViewTextBoxColumn_30.Name = Class439.smethod_0(-435342323);
		dataGridViewTextBoxColumn_30.Width = 40;
		dataGridViewTextBoxColumn_31.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_31.MinimumWidth = 6;
		dataGridViewTextBoxColumn_31.Name = Class439.smethod_0(-435342308);
		dataGridViewTextBoxColumn_31.Width = 40;
		dataGridViewTextBoxColumn_32.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_32.MinimumWidth = 20;
		dataGridViewTextBoxColumn_32.Name = Class439.smethod_0(-435341329);
		dataGridViewTextBoxColumn_32.Width = 80;
		dataGridViewTextBoxColumn_33.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_33.MinimumWidth = 6;
		dataGridViewTextBoxColumn_33.Name = Class439.smethod_0(-435341316);
		dataGridViewTextBoxColumn_33.Width = 55;
		dataGridViewTextBoxColumn_34.HeaderText = Class439.smethod_0(-435376187);
		dataGridViewTextBoxColumn_34.MinimumWidth = 6;
		dataGridViewTextBoxColumn_34.Name = Class439.smethod_0(-435341374);
		dataGridViewTextBoxColumn_34.Width = 50;
		dataGridViewTextBoxColumn_35.HeaderText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_35.MinimumWidth = 6;
		dataGridViewTextBoxColumn_35.Name = Class439.smethod_0(-435341358);
		dataGridViewTextBoxColumn_35.Width = 50;
		dataGridViewTextBoxColumn_36.HeaderText = Class439.smethod_0(-435342025);
		dataGridViewTextBoxColumn_36.MinimumWidth = 6;
		dataGridViewTextBoxColumn_36.Name = Class439.smethod_0(-435341393);
		dataGridViewTextBoxColumn_36.Width = 50;
		dataGridViewTextBoxColumn_37.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_37.MinimumWidth = 6;
		dataGridViewTextBoxColumn_37.Name = Class439.smethod_0(-435341384);
		dataGridViewTextBoxColumn_37.Width = 50;
		dataGridViewTextBoxColumn_38.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_38.MinimumWidth = 6;
		dataGridViewTextBoxColumn_38.Name = Class439.smethod_0(-435341425);
		dataGridViewTextBoxColumn_38.Width = 40;
		dataGridViewTextBoxColumn_39.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_39.MinimumWidth = 6;
		dataGridViewTextBoxColumn_39.Name = Class439.smethod_0(-435341422);
		dataGridViewTextBoxColumn_39.Width = 30;
		dataGridViewButtonColumn_0.HeaderText = string.Empty;
		dataGridViewButtonColumn_0.MinimumWidth = 6;
		dataGridViewButtonColumn_0.Name = Class439.smethod_0(-435341469);
		dataGridViewButtonColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewButtonColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewButtonColumn_0.Visible = false;
		dataGridViewButtonColumn_0.Width = 6;
		panel_4.BorderStyle = BorderStyle.FixedSingle;
		panel_4.Controls.Add(label_16);
		panel_4.Controls.Add(label_17);
		panel_4.Dock = DockStyle.Top;
		panel_4.Location = new Point(0, 0);
		panel_4.Name = Class439.smethod_0(-435341450);
		panel_4.Size = new Size(1344, 25);
		panel_4.TabIndex = 7;
		label_16.AutoSize = true;
		label_16.Location = new Point(665, 4);
		label_16.Name = Class439.smethod_0(-435341499);
		label_16.Size = new Size(95, 13);
		label_16.TabIndex = 3;
		label_16.Text = Class439.smethod_0(-435341524);
		label_17.AutoSize = true;
		label_17.Location = new Point(3, 4);
		label_17.Name = Class439.smethod_0(-435341516);
		label_17.Size = new Size(95, 13);
		label_17.TabIndex = 2;
		label_17.Text = Class439.smethod_0(-435341524);
		tabPage_3.Controls.Add(dataGridView_4);
		tabPage_3.Controls.Add(splitter_4);
		tabPage_3.Controls.Add(dataGridView_1);
		tabPage_3.Controls.Add(panel_5);
		tabPage_3.Location = new Point(4, 4);
		tabPage_3.Name = Class439.smethod_0(-435341537);
		tabPage_3.Padding = new Padding(3);
		tabPage_3.Size = new Size(1350, 379);
		tabPage_3.TabIndex = 1;
		tabPage_3.Text = Class439.smethod_0(-435341600);
		tabPage_3.UseVisualStyleBackColor = true;
		dataGridView_4.AllowUserToAddRows = false;
		dataGridView_4.AllowUserToDeleteRows = false;
		dataGridView_4.AllowUserToResizeRows = false;
		dataGridView_4.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = SystemColors.Control;
		dataGridViewCellStyle5.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
		dataGridView_4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		dataGridView_4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_4.Columns.AddRange(dataGridViewTextBoxColumn_14, dataGridViewTextBoxColumn_15, dataGridViewTextBoxColumn_16, dataGridViewTextBoxColumn_17, dataGridViewTextBoxColumn_18, dataGridViewTextBoxColumn_19, dataGridViewTextBoxColumn_20, dataGridViewTextBoxColumn_21, dataGridViewTextBoxColumn_22, dataGridViewTextBoxColumn_23, dataGridViewTextBoxColumn_24, dataGridViewTextBoxColumn_25, dataGridViewTextBoxColumn_26, dataGridViewTextBoxColumn_27);
		dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = SystemColors.Window;
		dataGridViewCellStyle6.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
		dataGridView_4.DefaultCellStyle = dataGridViewCellStyle6;
		dataGridView_4.Dock = DockStyle.Fill;
		dataGridView_4.Location = new Point(666, 28);
		dataGridView_4.Name = Class439.smethod_0(-435341580);
		dataGridView_4.RowHeadersVisible = false;
		dataGridView_4.RowHeadersWidth = 51;
		dataGridView_4.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_4.Size = new Size(681, 348);
		dataGridView_4.TabIndex = 12;
		dataGridViewTextBoxColumn_14.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_14.MinimumWidth = 6;
		dataGridViewTextBoxColumn_14.Name = Class439.smethod_0(-435341616);
		dataGridViewTextBoxColumn_14.Width = 125;
		dataGridViewTextBoxColumn_15.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_15.MinimumWidth = 6;
		dataGridViewTextBoxColumn_15.Name = Class439.smethod_0(-435341647);
		dataGridViewTextBoxColumn_15.Width = 111;
		dataGridViewTextBoxColumn_16.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_16.MinimumWidth = 6;
		dataGridViewTextBoxColumn_16.Name = Class439.smethod_0(-435341696);
		dataGridViewTextBoxColumn_16.Width = 40;
		dataGridViewTextBoxColumn_17.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_17.MinimumWidth = 6;
		dataGridViewTextBoxColumn_17.Name = Class439.smethod_0(-435341677);
		dataGridViewTextBoxColumn_17.Width = 40;
		dataGridViewTextBoxColumn_18.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_18.MinimumWidth = 20;
		dataGridViewTextBoxColumn_18.Name = Class439.smethod_0(-435341726);
		dataGridViewTextBoxColumn_18.Width = 80;
		dataGridViewTextBoxColumn_19.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_19.MinimumWidth = 6;
		dataGridViewTextBoxColumn_19.Name = Class439.smethod_0(-435341709);
		dataGridViewTextBoxColumn_19.Width = 55;
		dataGridViewTextBoxColumn_20.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_20.MinimumWidth = 6;
		dataGridViewTextBoxColumn_20.Name = Class439.smethod_0(-435341738);
		dataGridViewTextBoxColumn_20.Width = 80;
		dataGridViewTextBoxColumn_21.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_21.MinimumWidth = 6;
		dataGridViewTextBoxColumn_21.Name = Class439.smethod_0(-435341786);
		dataGridViewTextBoxColumn_21.Width = 50;
		dataGridViewTextBoxColumn_22.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_22.MinimumWidth = 6;
		dataGridViewTextBoxColumn_22.Name = Class439.smethod_0(-435341815);
		dataGridViewTextBoxColumn_22.Width = 40;
		dataGridViewTextBoxColumn_23.HeaderText = Class439.smethod_0(-435341795);
		dataGridViewTextBoxColumn_23.MinimumWidth = 6;
		dataGridViewTextBoxColumn_23.Name = Class439.smethod_0(-435340830);
		dataGridViewTextBoxColumn_23.Width = 111;
		dataGridViewTextBoxColumn_24.HeaderText = Class439.smethod_0(-435340810);
		dataGridViewTextBoxColumn_24.MinimumWidth = 6;
		dataGridViewTextBoxColumn_24.Name = Class439.smethod_0(-435340860);
		dataGridViewTextBoxColumn_24.Width = 80;
		dataGridViewTextBoxColumn_25.HeaderText = Class439.smethod_0(-435340887);
		dataGridViewTextBoxColumn_25.MinimumWidth = 6;
		dataGridViewTextBoxColumn_25.Name = Class439.smethod_0(-435340872);
		dataGridViewTextBoxColumn_25.Width = 50;
		dataGridViewTextBoxColumn_26.HeaderText = Class439.smethod_0(-435340926);
		dataGridViewTextBoxColumn_26.MinimumWidth = 6;
		dataGridViewTextBoxColumn_26.Name = Class439.smethod_0(-435340909);
		dataGridViewTextBoxColumn_26.Width = 40;
		dataGridViewTextBoxColumn_27.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_27.MinimumWidth = 6;
		dataGridViewTextBoxColumn_27.Name = Class439.smethod_0(-435340956);
		dataGridViewTextBoxColumn_27.Width = 49;
		splitter_4.Location = new Point(663, 28);
		splitter_4.Name = Class439.smethod_0(-435340939);
		splitter_4.Size = new Size(3, 348);
		splitter_4.TabIndex = 11;
		splitter_4.TabStop = false;
		dataGridView_1.AllowUserToAddRows = false;
		dataGridView_1.AllowUserToDeleteRows = false;
		dataGridView_1.AllowUserToResizeRows = false;
		dataGridView_1.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = SystemColors.Control;
		dataGridViewCellStyle7.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
		dataGridView_1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		dataGridView_1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_1.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewTextBoxColumn_5, dataGridViewTextBoxColumn_6, dataGridViewTextBoxColumn_7, dataGridViewTextBoxColumn_8, dataGridViewTextBoxColumn_9, dataGridViewTextBoxColumn_10, dataGridViewTextBoxColumn_11, dataGridViewTextBoxColumn_12, dataGridViewTextBoxColumn_13);
		dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = SystemColors.Window;
		dataGridViewCellStyle8.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
		dataGridView_1.DefaultCellStyle = dataGridViewCellStyle8;
		dataGridView_1.Dock = DockStyle.Left;
		dataGridView_1.Location = new Point(3, 28);
		dataGridView_1.Name = Class439.smethod_0(-435340987);
		dataGridView_1.RowHeadersVisible = false;
		dataGridView_1.RowHeadersWidth = 51;
		dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_1.Size = new Size(660, 348);
		dataGridView_1.TabIndex = 10;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_0.MinimumWidth = 6;
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435341023);
		dataGridViewTextBoxColumn_0.Width = 125;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_1.MinimumWidth = 6;
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435341002);
		dataGridViewTextBoxColumn_1.Width = 111;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_2.MinimumWidth = 6;
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435341055);
		dataGridViewTextBoxColumn_2.Width = 40;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_3.MinimumWidth = 6;
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435341040);
		dataGridViewTextBoxColumn_3.Width = 40;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_4.MinimumWidth = 20;
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435341085);
		dataGridViewTextBoxColumn_4.Width = 80;
		dataGridViewTextBoxColumn_5.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_5.MinimumWidth = 6;
		dataGridViewTextBoxColumn_5.Name = Class439.smethod_0(-435341072);
		dataGridViewTextBoxColumn_5.Width = 55;
		dataGridViewTextBoxColumn_6.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_6.MinimumWidth = 6;
		dataGridViewTextBoxColumn_6.Name = Class439.smethod_0(-435341114);
		dataGridViewTextBoxColumn_6.Width = 80;
		dataGridViewTextBoxColumn_7.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_7.MinimumWidth = 6;
		dataGridViewTextBoxColumn_7.Name = Class439.smethod_0(-435341098);
		dataGridViewTextBoxColumn_7.Width = 50;
		dataGridViewTextBoxColumn_8.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_8.MinimumWidth = 6;
		dataGridViewTextBoxColumn_8.Name = Class439.smethod_0(-435341127);
		dataGridViewTextBoxColumn_8.Width = 40;
		dataGridViewTextBoxColumn_9.HeaderText = Class439.smethod_0(-435341795);
		dataGridViewTextBoxColumn_9.MinimumWidth = 6;
		dataGridViewTextBoxColumn_9.Name = Class439.smethod_0(-435341171);
		dataGridViewTextBoxColumn_9.Width = 111;
		dataGridViewTextBoxColumn_10.HeaderText = Class439.smethod_0(-435340810);
		dataGridViewTextBoxColumn_10.MinimumWidth = 6;
		dataGridViewTextBoxColumn_10.Name = Class439.smethod_0(-435341167);
		dataGridViewTextBoxColumn_10.Width = 80;
		dataGridViewTextBoxColumn_11.HeaderText = Class439.smethod_0(-435340887);
		dataGridViewTextBoxColumn_11.MinimumWidth = 6;
		dataGridViewTextBoxColumn_11.Name = Class439.smethod_0(-435341190);
		dataGridViewTextBoxColumn_11.Width = 50;
		dataGridViewTextBoxColumn_12.HeaderText = Class439.smethod_0(-435340926);
		dataGridViewTextBoxColumn_12.MinimumWidth = 6;
		dataGridViewTextBoxColumn_12.Name = Class439.smethod_0(-435341236);
		dataGridViewTextBoxColumn_12.Width = 40;
		dataGridViewTextBoxColumn_13.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_13.MinimumWidth = 6;
		dataGridViewTextBoxColumn_13.Name = Class439.smethod_0(-435341231);
		dataGridViewTextBoxColumn_13.Width = 49;
		panel_5.BorderStyle = BorderStyle.FixedSingle;
		panel_5.Controls.Add(label_18);
		panel_5.Controls.Add(label_19);
		panel_5.Dock = DockStyle.Top;
		panel_5.Location = new Point(3, 3);
		panel_5.Name = Class439.smethod_0(-435341274);
		panel_5.Size = new Size(1344, 25);
		panel_5.TabIndex = 8;
		label_18.AutoSize = true;
		label_18.Location = new Point(665, 5);
		label_18.Name = Class439.smethod_0(-435341261);
		label_18.Size = new Size(89, 13);
		label_18.TabIndex = 3;
		label_18.Text = Class439.smethod_0(-435341286);
		label_19.AutoSize = true;
		label_19.Location = new Point(3, 5);
		label_19.Name = Class439.smethod_0(-435340318);
		label_19.Size = new Size(89, 13);
		label_19.TabIndex = 2;
		label_19.Text = Class439.smethod_0(-435341286);
		dataGridView_2.AllowUserToAddRows = false;
		dataGridView_2.AllowUserToDeleteRows = false;
		dataGridView_2.AllowUserToResizeRows = false;
		dataGridView_2.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = SystemColors.Control;
		dataGridViewCellStyle9.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
		dataGridView_2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
		dataGridView_2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_2.Columns.AddRange(dataGridViewCheckBoxColumn_0, dataGridViewComboBoxColumn_0, dataGridViewTextBoxColumn_52, dataGridViewTextBoxColumn_53, dataGridViewTextBoxColumn_54, dataGridViewComboBoxColumn_1, dataGridViewCheckBoxColumn_1, dataGridViewTextBoxColumn_55, dataGridViewTextBoxColumn_56, dataGridViewTextBoxColumn_57, dataGridViewTextBoxColumn_58, dataGridViewTextBoxColumn_59, dataGridViewComboBoxColumn_2, dataGridViewTextBoxColumn_60, dataGridViewTextBoxColumn_61, dataGridViewTextBoxColumn_62, dataGridViewTextBoxColumn_63, dataGridViewTextBoxColumn_64, dataGridViewComboBoxColumn_3, dataGridViewComboBoxColumn_4, dataGridViewCheckBoxColumn_2, dataGridViewTextBoxColumn_65, dataGridViewTextBoxColumn_66, dataGridViewTextBoxColumn_67, dataGridViewTextBoxColumn_68, dataGridViewTextBoxColumn_69, dataGridViewTextBoxColumn_70, dataGridViewTextBoxColumn_71, dataGridViewTextBoxColumn_72, dataGridViewTextBoxColumn_73, dataGridViewTextBoxColumn_74, dataGridViewCheckBoxColumn_3, dataGridViewTextBoxColumn_75, dataGridViewTextBoxColumn_76, dataGridViewTextBoxColumn_77, dataGridViewTextBoxColumn_78, dataGridViewTextBoxColumn_79, dataGridViewTextBoxColumn_80, dataGridViewTextBoxColumn_81, dataGridViewTextBoxColumn_82, dataGridViewTextBoxColumn_83, dataGridViewTextBoxColumn_84, dataGridViewTextBoxColumn_85);
		dataGridView_2.ContextMenuStrip = contextMenuStrip_0;
		dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle10.BackColor = SystemColors.Window;
		dataGridViewCellStyle10.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle10.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle10.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
		dataGridView_2.DefaultCellStyle = dataGridViewCellStyle10;
		dataGridView_2.Dock = DockStyle.Top;
		dataGridView_2.GridColor = SystemColors.ButtonHighlight;
		dataGridView_2.Location = new Point(0, 0);
		dataGridView_2.MultiSelect = false;
		dataGridView_2.Name = Class439.smethod_0(-435340299);
		dataGridView_2.RowHeadersVisible = false;
		dataGridView_2.RowHeadersWidth = 51;
		dataGridView_2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_2.ShowCellToolTips = false;
		dataGridView_2.Size = new Size(1358, 387);
		dataGridView_2.TabIndex = 5;
		dataGridView_2.CellContentClick += dataGridView_2_CellContentClick;
		dataGridView_2.CellValidated += dataGridView_2_CellValidated;
		dataGridView_2.CellValidating += dataGridView_2_CellValidating;
		dataGridView_2.CellValueChanged += dataGridView_2_CellValueChanged;
		dataGridView_2.EditingControlShowing += dataGridView_2_EditingControlShowing;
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
		dataGridViewTextBoxColumn_52.Frozen = true;
		dataGridViewTextBoxColumn_52.HeaderText = Class439.smethod_0(-435311784);
		dataGridViewTextBoxColumn_52.MinimumWidth = 6;
		dataGridViewTextBoxColumn_52.Name = Class439.smethod_0(-435354171);
		dataGridViewTextBoxColumn_52.Width = 125;
		dataGridViewTextBoxColumn_53.Frozen = true;
		dataGridViewTextBoxColumn_53.HeaderText = Class439.smethod_0(-435354199);
		dataGridViewTextBoxColumn_53.MinimumWidth = 6;
		dataGridViewTextBoxColumn_53.Name = Class439.smethod_0(-435354178);
		dataGridViewTextBoxColumn_53.Width = 40;
		dataGridViewTextBoxColumn_54.Frozen = true;
		dataGridViewTextBoxColumn_54.HeaderText = Class439.smethod_0(-435354225);
		dataGridViewTextBoxColumn_54.MinimumWidth = 6;
		dataGridViewTextBoxColumn_54.Name = Class439.smethod_0(-435354212);
		dataGridViewTextBoxColumn_54.Resizable = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_54.Width = 40;
		dataGridViewComboBoxColumn_1.Frozen = true;
		dataGridViewComboBoxColumn_1.HeaderText = Class439.smethod_0(-435340000);
		dataGridViewComboBoxColumn_1.MinimumWidth = 6;
		dataGridViewComboBoxColumn_1.Name = Class439.smethod_0(-435339971);
		dataGridViewComboBoxColumn_1.Width = 50;
		dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle11.NullValue = false;
		dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_1.DefaultCellStyle = dataGridViewCellStyle11;
		dataGridViewCheckBoxColumn_1.Frozen = true;
		dataGridViewCheckBoxColumn_1.HeaderText = Class439.smethod_0(-435350528);
		dataGridViewCheckBoxColumn_1.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_1.Name = Class439.smethod_0(-435354301);
		dataGridViewCheckBoxColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_1.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_1.Width = 45;
		dataGridViewTextBoxColumn_55.Frozen = true;
		dataGridViewTextBoxColumn_55.HeaderText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_55.MinimumWidth = 6;
		dataGridViewTextBoxColumn_55.Name = Class439.smethod_0(-435354288);
		dataGridViewTextBoxColumn_55.ToolTipText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_55.Width = 40;
		dataGridViewTextBoxColumn_56.Frozen = true;
		dataGridViewTextBoxColumn_56.HeaderText = Class439.smethod_0(-435342025);
		dataGridViewTextBoxColumn_56.MinimumWidth = 20;
		dataGridViewTextBoxColumn_56.Name = Class439.smethod_0(-435354321);
		dataGridViewTextBoxColumn_56.Width = 40;
		dataGridViewTextBoxColumn_57.Frozen = true;
		dataGridViewTextBoxColumn_57.HeaderText = Class439.smethod_0(-435354426);
		dataGridViewTextBoxColumn_57.MinimumWidth = 6;
		dataGridViewTextBoxColumn_57.Name = Class439.smethod_0(-435354409);
		dataGridViewTextBoxColumn_57.Width = 50;
		dataGridViewTextBoxColumn_58.Frozen = true;
		dataGridViewTextBoxColumn_58.HeaderText = Class439.smethod_0(-435354459);
		dataGridViewTextBoxColumn_58.MinimumWidth = 6;
		dataGridViewTextBoxColumn_58.Name = Class439.smethod_0(-435354493);
		dataGridViewTextBoxColumn_58.Width = 50;
		dataGridViewTextBoxColumn_59.Frozen = true;
		dataGridViewTextBoxColumn_59.HeaderText = Class439.smethod_0(-435354520);
		dataGridViewTextBoxColumn_59.MinimumWidth = 6;
		dataGridViewTextBoxColumn_59.Name = Class439.smethod_0(-435354499);
		dataGridViewTextBoxColumn_59.Width = 50;
		dataGridViewComboBoxColumn_2.Frozen = true;
		dataGridViewComboBoxColumn_2.HeaderText = Class439.smethod_0(-435354534);
		dataGridViewComboBoxColumn_2.Items.AddRange(Class439.smethod_0(-435348897), Class439.smethod_0(-435355256));
		dataGridViewComboBoxColumn_2.MinimumWidth = 6;
		dataGridViewComboBoxColumn_2.Name = Class439.smethod_0(-435354584);
		dataGridViewComboBoxColumn_2.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_2.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_2.Width = 71;
		dataGridViewTextBoxColumn_60.HeaderText = Class439.smethod_0(-435354574);
		dataGridViewTextBoxColumn_60.MinimumWidth = 6;
		dataGridViewTextBoxColumn_60.Name = Class439.smethod_0(-435354617);
		dataGridViewTextBoxColumn_60.Width = 50;
		dataGridViewTextBoxColumn_61.HeaderText = Class439.smethod_0(-435340057);
		dataGridViewTextBoxColumn_61.MinimumWidth = 6;
		dataGridViewTextBoxColumn_61.Name = Class439.smethod_0(-435340043);
		dataGridViewTextBoxColumn_61.Width = 50;
		dataGridViewTextBoxColumn_62.HeaderText = Class439.smethod_0(-435340069);
		dataGridViewTextBoxColumn_62.MinimumWidth = 6;
		dataGridViewTextBoxColumn_62.Name = Class439.smethod_0(-435340120);
		dataGridViewTextBoxColumn_62.Width = 50;
		dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_63.DefaultCellStyle = dataGridViewCellStyle12;
		dataGridViewTextBoxColumn_63.HeaderText = Class439.smethod_0(-435340098);
		dataGridViewTextBoxColumn_63.MinimumWidth = 6;
		dataGridViewTextBoxColumn_63.Name = Class439.smethod_0(-435340145);
		dataGridViewTextBoxColumn_63.Width = 40;
		dataGridViewCellStyle13.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_64.DefaultCellStyle = dataGridViewCellStyle13;
		dataGridViewTextBoxColumn_64.HeaderText = Class439.smethod_0(-435340142);
		dataGridViewTextBoxColumn_64.MinimumWidth = 6;
		dataGridViewTextBoxColumn_64.Name = Class439.smethod_0(-435340189);
		dataGridViewTextBoxColumn_64.Width = 40;
		dataGridViewComboBoxColumn_3.HeaderText = Class439.smethod_0(-435340170);
		dataGridViewComboBoxColumn_3.Items.AddRange(Class439.smethod_0(-435340194), Class439.smethod_0(-435340248), Class439.smethod_0(-435340251));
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
		dataGridViewTextBoxColumn_65.HeaderText = Class439.smethod_0(-435339375);
		dataGridViewTextBoxColumn_65.MinimumWidth = 6;
		dataGridViewTextBoxColumn_65.Name = Class439.smethod_0(-435339420);
		dataGridViewTextBoxColumn_65.Width = 50;
		dataGridViewTextBoxColumn_66.HeaderText = Class439.smethod_0(-435339445);
		dataGridViewTextBoxColumn_66.MinimumWidth = 6;
		dataGridViewTextBoxColumn_66.Name = Class439.smethod_0(-435339428);
		dataGridViewTextBoxColumn_66.Width = 50;
		dataGridViewTextBoxColumn_67.HeaderText = Class439.smethod_0(-435339488);
		dataGridViewTextBoxColumn_67.MinimumWidth = 6;
		dataGridViewTextBoxColumn_67.Name = Class439.smethod_0(-435339512);
		dataGridViewTextBoxColumn_67.Width = 50;
		dataGridViewTextBoxColumn_68.HeaderText = Class439.smethod_0(-435339501);
		dataGridViewTextBoxColumn_68.MinimumWidth = 6;
		dataGridViewTextBoxColumn_68.Name = Class439.smethod_0(-435339525);
		dataGridViewTextBoxColumn_68.Width = 50;
		dataGridViewTextBoxColumn_69.HeaderText = Class439.smethod_0(-435353783);
		dataGridViewTextBoxColumn_69.MinimumWidth = 6;
		dataGridViewTextBoxColumn_69.Name = Class439.smethod_0(-435353773);
		dataGridViewTextBoxColumn_69.Width = 50;
		dataGridViewTextBoxColumn_70.HeaderText = Class439.smethod_0(-435339668);
		dataGridViewTextBoxColumn_70.MinimumWidth = 6;
		dataGridViewTextBoxColumn_70.Name = Class439.smethod_0(-435339658);
		dataGridViewTextBoxColumn_70.Width = 50;
		dataGridViewTextBoxColumn_71.HeaderText = Class439.smethod_0(-435339688);
		dataGridViewTextBoxColumn_71.MinimumWidth = 6;
		dataGridViewTextBoxColumn_71.Name = Class439.smethod_0(-435339729);
		dataGridViewTextBoxColumn_71.Width = 50;
		dataGridViewTextBoxColumn_72.HeaderText = Class439.smethod_0(-435339726);
		dataGridViewTextBoxColumn_72.MinimumWidth = 6;
		dataGridViewTextBoxColumn_72.Name = Class439.smethod_0(-435339775);
		dataGridViewTextBoxColumn_72.Width = 50;
		dataGridViewTextBoxColumn_73.HeaderText = Class439.smethod_0(-435339756);
		dataGridViewTextBoxColumn_73.MinimumWidth = 6;
		dataGridViewTextBoxColumn_73.Name = Class439.smethod_0(-435346949);
		dataGridViewTextBoxColumn_73.Width = 50;
		dataGridViewTextBoxColumn_74.HeaderText = Class439.smethod_0(-435346994);
		dataGridViewTextBoxColumn_74.MinimumWidth = 6;
		dataGridViewTextBoxColumn_74.Name = Class439.smethod_0(-435346979);
		dataGridViewTextBoxColumn_74.Width = 50;
		dataGridViewCheckBoxColumn_3.HeaderText = Class439.smethod_0(-435347040);
		dataGridViewCheckBoxColumn_3.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_3.Name = Class439.smethod_0(-435347018);
		dataGridViewCheckBoxColumn_3.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_3.Width = 60;
		dataGridViewTextBoxColumn_75.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_75.MinimumWidth = 6;
		dataGridViewTextBoxColumn_75.Name = Class439.smethod_0(-435347067);
		dataGridViewTextBoxColumn_75.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn_75.Width = 40;
		dataGridViewTextBoxColumn_76.HeaderText = Class439.smethod_0(-435347051);
		dataGridViewTextBoxColumn_76.MinimumWidth = 6;
		dataGridViewTextBoxColumn_76.Name = Class439.smethod_0(-435347077);
		dataGridViewTextBoxColumn_76.Width = 50;
		dataGridViewTextBoxColumn_77.HeaderText = Class439.smethod_0(-435353871);
		dataGridViewTextBoxColumn_77.MinimumWidth = 6;
		dataGridViewTextBoxColumn_77.Name = Class439.smethod_0(-435353920);
		dataGridViewTextBoxColumn_77.Width = 125;
		dataGridViewTextBoxColumn_78.HeaderText = Class439.smethod_0(-435353904);
		dataGridViewTextBoxColumn_78.MinimumWidth = 6;
		dataGridViewTextBoxColumn_78.Name = Class439.smethod_0(-435353949);
		dataGridViewTextBoxColumn_78.Width = 125;
		dataGridViewTextBoxColumn_79.HeaderText = Class439.smethod_0(-435347127);
		dataGridViewTextBoxColumn_79.MinimumWidth = 6;
		dataGridViewTextBoxColumn_79.Name = Class439.smethod_0(-435347105);
		dataGridViewTextBoxColumn_79.ReadOnly = true;
		dataGridViewTextBoxColumn_79.Width = 50;
		dataGridViewTextBoxColumn_80.HeaderText = Class439.smethod_0(-435347155);
		dataGridViewTextBoxColumn_80.MinimumWidth = 6;
		dataGridViewTextBoxColumn_80.Name = Class439.smethod_0(-435347149);
		dataGridViewTextBoxColumn_80.ReadOnly = true;
		dataGridViewTextBoxColumn_80.Width = 50;
		dataGridViewTextBoxColumn_81.HeaderText = Class439.smethod_0(-435347199);
		dataGridViewTextBoxColumn_81.MinimumWidth = 6;
		dataGridViewTextBoxColumn_81.Name = Class439.smethod_0(-435347178);
		dataGridViewTextBoxColumn_81.ReadOnly = true;
		dataGridViewTextBoxColumn_81.Width = 50;
		dataGridViewTextBoxColumn_82.HeaderText = Class439.smethod_0(-435347225);
		dataGridViewTextBoxColumn_82.MinimumWidth = 6;
		dataGridViewTextBoxColumn_82.Name = Class439.smethod_0(-435347212);
		dataGridViewTextBoxColumn_82.ReadOnly = true;
		dataGridViewTextBoxColumn_82.Width = 50;
		dataGridViewTextBoxColumn_83.HeaderText = Class439.smethod_0(-435347259);
		dataGridViewTextBoxColumn_83.MinimumWidth = 6;
		dataGridViewTextBoxColumn_83.Name = Class439.smethod_0(-435347284);
		dataGridViewTextBoxColumn_83.ReadOnly = true;
		dataGridViewTextBoxColumn_83.Width = 50;
		dataGridViewTextBoxColumn_84.HeaderText = Class439.smethod_0(-435347280);
		dataGridViewTextBoxColumn_84.MinimumWidth = 6;
		dataGridViewTextBoxColumn_84.Name = Class439.smethod_0(-435347303);
		dataGridViewTextBoxColumn_84.Width = 125;
		dataGridViewTextBoxColumn_85.HeaderText = Class439.smethod_0(-435347347);
		dataGridViewTextBoxColumn_85.MinimumWidth = 6;
		dataGridViewTextBoxColumn_85.Name = Class439.smethod_0(-435347340);
		dataGridViewTextBoxColumn_85.ReadOnly = true;
		dataGridViewTextBoxColumn_85.Width = 50;
		tabPage_4.Controls.Add(listBox_0);
		tabPage_4.Controls.Add(splitter_2);
		tabPage_4.Controls.Add(panel_6);
		tabPage_4.Location = new Point(4, 22);
		tabPage_4.Name = Class439.smethod_0(-435347365);
		tabPage_4.Padding = new Padding(3);
		tabPage_4.Size = new Size(1364, 798);
		tabPage_4.TabIndex = 3;
		tabPage_4.Text = Class439.smethod_0(-435347372);
		tabPage_4.UseVisualStyleBackColor = true;
		listBox_0.ContextMenuStrip = contextMenuStrip_1;
		listBox_0.Dock = DockStyle.Fill;
		listBox_0.FormattingEnabled = true;
		listBox_0.Location = new Point(3, 3);
		listBox_0.Name = Class439.smethod_0(-435347421);
		listBox_0.SelectionMode = SelectionMode.MultiExtended;
		listBox_0.Size = new Size(1358, 759);
		listBox_0.TabIndex = 5;
		contextMenuStrip_1.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_1.Items.AddRange(new ToolStripItem[3] { toolStripMenuItem_9, toolStripMenuItem_10, toolStripMenuItem_11 });
		contextMenuStrip_1.Name = Class439.smethod_0(-435347396);
		contextMenuStrip_1.Size = new Size(170, 70);
		toolStripMenuItem_9.Name = Class439.smethod_0(-435347452);
		toolStripMenuItem_9.Size = new Size(169, 22);
		toolStripMenuItem_9.Text = Class439.smethod_0(-435346440);
		toolStripMenuItem_9.Click += toolStripMenuItem_9_Click;
		toolStripMenuItem_10.Name = Class439.smethod_0(-435346496);
		toolStripMenuItem_10.Size = new Size(169, 22);
		toolStripMenuItem_10.Text = Class439.smethod_0(-435346502);
		toolStripMenuItem_10.Click += toolStripMenuItem_10_Click;
		toolStripMenuItem_11.Name = Class439.smethod_0(-435346547);
		toolStripMenuItem_11.Size = new Size(169, 22);
		toolStripMenuItem_11.Text = Class439.smethod_0(-435346591);
		toolStripMenuItem_11.Click += toolStripMenuItem_11_Click;
		splitter_2.Dock = DockStyle.Bottom;
		splitter_2.Location = new Point(3, 762);
		splitter_2.Name = Class439.smethod_0(-435346614);
		splitter_2.Size = new Size(1358, 3);
		splitter_2.TabIndex = 1;
		splitter_2.TabStop = false;
		panel_6.Controls.Add(textBox_1);
		panel_6.Controls.Add(label_20);
		panel_6.Dock = DockStyle.Bottom;
		panel_6.Location = new Point(3, 765);
		panel_6.Name = Class439.smethod_0(-435362801);
		panel_6.Size = new Size(1358, 30);
		panel_6.TabIndex = 0;
		textBox_1.Location = new Point(60, 5);
		textBox_1.Name = Class439.smethod_0(-435346598);
		textBox_1.Size = new Size(965, 20);
		textBox_1.TabIndex = 1;
		textBox_1.KeyDown += textBox_1_KeyDown;
		label_20.AutoSize = true;
		label_20.Location = new Point(10, 9);
		label_20.Name = Class439.smethod_0(-435346603);
		label_20.Size = new Size(41, 13);
		label_20.TabIndex = 0;
		label_20.Text = Class439.smethod_0(-435346651);
		tabPage_0.Controls.Add(groupBox_15);
		tabPage_0.Controls.Add(groupBox_5);
		tabPage_0.Controls.Add(groupBox_10);
		tabPage_0.Controls.Add(checkBox_11);
		tabPage_0.Controls.Add(comboBox_2);
		tabPage_0.Controls.Add(label_21);
		tabPage_0.Controls.Add(groupBox_0);
		tabPage_0.Controls.Add(textBox_0);
		tabPage_0.Controls.Add(label_10);
		tabPage_0.Controls.Add(comboBox_1);
		tabPage_0.Controls.Add(label_11);
		tabPage_0.Controls.Add(groupBox_4);
		tabPage_0.Location = new Point(4, 22);
		tabPage_0.Name = Class439.smethod_0(-435346634);
		tabPage_0.Padding = new Padding(3);
		tabPage_0.Size = new Size(1364, 798);
		tabPage_0.TabIndex = 0;
		tabPage_0.Text = Class439.smethod_0(-435363742);
		tabPage_0.UseVisualStyleBackColor = true;
		groupBox_15.Controls.Add(label_47);
		groupBox_15.Controls.Add(checkBox_26);
		groupBox_15.Controls.Add(numericUpDown_21);
		groupBox_15.Location = new Point(17, 723);
		groupBox_15.Name = Class439.smethod_0(-435346681);
		groupBox_15.Size = new Size(347, 49);
		groupBox_15.TabIndex = 165;
		groupBox_15.TabStop = false;
		groupBox_15.Text = Class439.smethod_0(-435363468);
		label_47.AutoSize = true;
		label_47.Location = new Point(282, 21);
		label_47.Name = Class439.smethod_0(-435387769);
		label_47.Size = new Size(20, 13);
		label_47.TabIndex = 91;
		label_47.Text = Class439.smethod_0(-435346665);
		checkBox_26.AutoSize = true;
		checkBox_26.Location = new Point(13, 21);
		checkBox_26.Name = Class439.smethod_0(-435346708);
		checkBox_26.Size = new Size(196, 17);
		checkBox_26.TabIndex = 90;
		checkBox_26.Text = Class439.smethod_0(-435346740);
		checkBox_26.UseVisualStyleBackColor = true;
		checkBox_26.CheckedChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_21.Location = new Point(215, 18);
		numericUpDown_21.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_21.Name = Class439.smethod_0(-435346757);
		numericUpDown_21.Size = new Size(50, 20);
		numericUpDown_21.TabIndex = 89;
		numericUpDown_21.ValueChanged += dateTimePicker_2_ValueChanged;
		groupBox_5.Controls.Add(groupBox_6);
		groupBox_5.Controls.Add(groupBox_7);
		groupBox_5.Controls.Add(groupBox_8);
		groupBox_5.Controls.Add(comboBox_5);
		groupBox_5.Controls.Add(label_28);
		groupBox_5.Controls.Add(groupBox_9);
		groupBox_5.Location = new Point(461, 63);
		groupBox_5.Name = Class439.smethod_0(-435346816);
		groupBox_5.Size = new Size(435, 397);
		groupBox_5.TabIndex = 145;
		groupBox_5.TabStop = false;
		groupBox_5.Text = Class439.smethod_0(-435346798);
		groupBox_6.Controls.Add(checkBox_31);
		groupBox_6.Controls.Add(label_43);
		groupBox_6.Controls.Add(label_44);
		groupBox_6.Controls.Add(numericUpDown_19);
		groupBox_6.Controls.Add(label_39);
		groupBox_6.Controls.Add(numericUpDown_17);
		groupBox_6.Controls.Add(label_40);
		groupBox_6.Controls.Add(checkBox_22);
		groupBox_6.Controls.Add(checkBox_23);
		groupBox_6.Controls.Add(checkBox_20);
		groupBox_6.Controls.Add(checkBox_18);
		groupBox_6.Controls.Add(checkBox_12);
		groupBox_6.Controls.Add(comboBox_3);
		groupBox_6.Controls.Add(checkBox_13);
		groupBox_6.Controls.Add(comboBox_4);
		groupBox_6.Location = new Point(13, 207);
		groupBox_6.Name = Class439.smethod_0(-435346833);
		groupBox_6.Size = new Size(197, 184);
		groupBox_6.TabIndex = 146;
		groupBox_6.TabStop = false;
		groupBox_6.Text = Class439.smethod_0(-435346828);
		checkBox_31.AutoSize = true;
		checkBox_31.Location = new Point(11, 162);
		checkBox_31.Name = Class439.smethod_0(-435311825);
		checkBox_31.Size = new Size(99, 17);
		checkBox_31.TabIndex = 97;
		checkBox_31.Text = Class439.smethod_0(-435311823);
		checkBox_31.UseVisualStyleBackColor = true;
		checkBox_31.CheckedChanged += dateTimePicker_2_ValueChanged;
		label_43.AutoSize = true;
		label_43.Location = new Point(8, 139);
		label_43.Name = Class439.smethod_0(-435387473);
		label_43.Size = new Size(54, 13);
		label_43.TabIndex = 72;
		label_43.Text = Class439.smethod_0(-435346864);
		label_44.AutoSize = true;
		label_44.Location = new Point(133, 138);
		label_44.Name = Class439.smethod_0(-435387676);
		label_44.Size = new Size(32, 13);
		label_44.TabIndex = 71;
		label_44.Text = Class439.smethod_0(-435346912);
		numericUpDown_19.Location = new Point(68, 136);
		numericUpDown_19.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_19.Name = Class439.smethod_0(-435346881);
		numericUpDown_19.Size = new Size(56, 20);
		numericUpDown_19.TabIndex = 70;
		numericUpDown_19.ValueChanged += dateTimePicker_2_ValueChanged;
		label_39.AutoSize = true;
		label_39.Location = new Point(135, 115);
		label_39.Name = Class439.smethod_0(-435346932);
		label_39.Size = new Size(32, 13);
		label_39.TabIndex = 69;
		label_39.Text = Class439.smethod_0(-435346912);
		numericUpDown_17.Location = new Point(68, 113);
		numericUpDown_17.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_17.Name = Class439.smethod_0(-435346919);
		numericUpDown_17.Size = new Size(56, 20);
		numericUpDown_17.TabIndex = 68;
		numericUpDown_17.ValueChanged += dateTimePicker_2_ValueChanged;
		label_40.AutoSize = true;
		label_40.Location = new Point(8, 115);
		label_40.Name = Class439.smethod_0(-435345937);
		label_40.Size = new Size(55, 13);
		label_40.TabIndex = 67;
		label_40.Text = Class439.smethod_0(-435345934);
		checkBox_22.AutoSize = true;
		checkBox_22.Location = new Point(110, 90);
		checkBox_22.Name = Class439.smethod_0(-435345982);
		checkBox_22.Size = new Size(79, 17);
		checkBox_22.TabIndex = 39;
		checkBox_22.Text = Class439.smethod_0(-435345962);
		checkBox_22.UseVisualStyleBackColor = true;
		checkBox_22.Visible = false;
		checkBox_22.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_23.AutoSize = true;
		checkBox_23.Location = new Point(110, 69);
		checkBox_23.Name = Class439.smethod_0(-435346012);
		checkBox_23.Size = new Size(78, 17);
		checkBox_23.TabIndex = 38;
		checkBox_23.Text = Class439.smethod_0(-435346037);
		checkBox_23.UseVisualStyleBackColor = true;
		checkBox_23.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_20.AutoSize = true;
		checkBox_20.Location = new Point(9, 92);
		checkBox_20.Name = Class439.smethod_0(-435346024);
		checkBox_20.Size = new Size(95, 17);
		checkBox_20.TabIndex = 36;
		checkBox_20.Text = Class439.smethod_0(-435346067);
		checkBox_20.UseVisualStyleBackColor = true;
		checkBox_20.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_18.AutoSize = true;
		checkBox_18.Location = new Point(9, 69);
		checkBox_18.Name = Class439.smethod_0(-435346058);
		checkBox_18.Size = new Size(95, 17);
		checkBox_18.TabIndex = 35;
		checkBox_18.Text = Class439.smethod_0(-435346082);
		checkBox_18.UseVisualStyleBackColor = true;
		checkBox_18.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_12.AutoSize = true;
		checkBox_12.Location = new Point(9, 46);
		checkBox_12.Name = Class439.smethod_0(-435346144);
		checkBox_12.Size = new Size(94, 17);
		checkBox_12.TabIndex = 17;
		checkBox_12.Text = Class439.smethod_0(-435346168);
		checkBox_12.UseVisualStyleBackColor = true;
		checkBox_12.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_3.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_3.FormattingEnabled = true;
		comboBox_3.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_3.Location = new Point(105, 45);
		comboBox_3.Name = Class439.smethod_0(-435346157);
		comboBox_3.Size = new Size(58, 21);
		comboBox_3.TabIndex = 33;
		comboBox_3.SelectedIndexChanged += dateTimePicker_2_ValueChanged;
		checkBox_13.AutoSize = true;
		checkBox_13.Location = new Point(9, 19);
		checkBox_13.Name = Class439.smethod_0(-435346181);
		checkBox_13.Size = new Size(94, 17);
		checkBox_13.TabIndex = 16;
		checkBox_13.Text = Class439.smethod_0(-435346238);
		checkBox_13.UseVisualStyleBackColor = true;
		checkBox_13.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_4.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_4.FormattingEnabled = true;
		comboBox_4.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_4.Location = new Point(106, 17);
		comboBox_4.Name = Class439.smethod_0(-435346220);
		comboBox_4.Size = new Size(58, 21);
		comboBox_4.TabIndex = 31;
		comboBox_4.SelectedIndexChanged += dateTimePicker_2_ValueChanged;
		groupBox_7.Controls.Add(textBox_2);
		groupBox_7.Controls.Add(label_22);
		groupBox_7.Controls.Add(richTextBox_0);
		groupBox_7.Location = new Point(222, 48);
		groupBox_7.Name = Class439.smethod_0(-435346241);
		groupBox_7.Size = new Size(202, 343);
		groupBox_7.TabIndex = 145;
		groupBox_7.TabStop = false;
		groupBox_7.Text = Class439.smethod_0(-435346298);
		textBox_2.Location = new Point(41, 33);
		textBox_2.Name = Class439.smethod_0(-435346288);
		textBox_2.Size = new Size(60, 20);
		textBox_2.TabIndex = 13;
		textBox_2.TextChanged += dateTimePicker_2_ValueChanged;
		label_22.AutoSize = true;
		label_22.Location = new Point(6, 36);
		label_22.Name = Class439.smethod_0(-435346333);
		label_22.Size = new Size(33, 13);
		label_22.TabIndex = 12;
		label_22.Text = Class439.smethod_0(-435346320);
		richTextBox_0.Location = new Point(6, 68);
		richTextBox_0.Name = Class439.smethod_0(-435346355);
		richTextBox_0.Size = new Size(190, 269);
		richTextBox_0.TabIndex = 11;
		richTextBox_0.Text = string.Empty;
		richTextBox_0.TextChanged += dateTimePicker_2_ValueChanged;
		groupBox_8.Controls.Add(checkBox_14);
		groupBox_8.Controls.Add(numericUpDown_8);
		groupBox_8.Controls.Add(label_23);
		groupBox_8.Controls.Add(numericUpDown_9);
		groupBox_8.Controls.Add(label_24);
		groupBox_8.Controls.Add(numericUpDown_10);
		groupBox_8.Controls.Add(label_25);
		groupBox_8.Controls.Add(label_26);
		groupBox_8.Controls.Add(label_27);
		groupBox_8.Location = new Point(13, 44);
		groupBox_8.Name = Class439.smethod_0(-435346339);
		groupBox_8.Size = new Size(198, 114);
		groupBox_8.TabIndex = 144;
		groupBox_8.TabStop = false;
		groupBox_8.Text = Class439.smethod_0(-435346375);
		checkBox_14.AutoSize = true;
		checkBox_14.Location = new Point(9, 91);
		checkBox_14.Name = Class439.smethod_0(-435346413);
		checkBox_14.Size = new Size(114, 17);
		checkBox_14.TabIndex = 19;
		checkBox_14.Text = Class439.smethod_0(-435345409);
		checkBox_14.UseVisualStyleBackColor = true;
		checkBox_14.CheckedChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_8.Location = new Point(96, 66);
		numericUpDown_8.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_8.Name = Class439.smethod_0(-435345467);
		numericUpDown_8.Size = new Size(44, 20);
		numericUpDown_8.TabIndex = 8;
		numericUpDown_8.ValueChanged += dateTimePicker_2_ValueChanged;
		label_23.AutoSize = true;
		label_23.Location = new Point(146, 44);
		label_23.Name = Class439.smethod_0(-435345492);
		label_23.Size = new Size(47, 13);
		label_23.TabIndex = 7;
		label_23.Text = Class439.smethod_0(-435345486);
		numericUpDown_9.Location = new Point(96, 43);
		numericUpDown_9.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_9.Name = Class439.smethod_0(-435345524);
		numericUpDown_9.Size = new Size(44, 20);
		numericUpDown_9.TabIndex = 6;
		numericUpDown_9.Value = new decimal(new int[4] { 120, 0, 0, 0 });
		numericUpDown_9.ValueChanged += dateTimePicker_2_ValueChanged;
		label_24.AutoSize = true;
		label_24.Location = new Point(148, 23);
		label_24.Name = Class439.smethod_0(-435345516);
		label_24.Size = new Size(43, 13);
		label_24.TabIndex = 5;
		label_24.Text = Class439.smethod_0(-435345542);
		numericUpDown_10.Location = new Point(96, 19);
		numericUpDown_10.Name = Class439.smethod_0(-435345548);
		numericUpDown_10.Size = new Size(44, 20);
		numericUpDown_10.TabIndex = 4;
		numericUpDown_10.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		numericUpDown_10.ValueChanged += dateTimePicker_2_ValueChanged;
		label_25.AutoSize = true;
		label_25.Location = new Point(6, 68);
		label_25.Name = Class439.smethod_0(-435345570);
		label_25.Size = new Size(87, 13);
		label_25.TabIndex = 3;
		label_25.Text = Class439.smethod_0(-435345625);
		label_26.AutoSize = true;
		label_26.Location = new Point(48, 45);
		label_26.Name = Class439.smethod_0(-435345650);
		label_26.Size = new Size(42, 13);
		label_26.TabIndex = 2;
		label_26.Text = Class439.smethod_0(-435345635);
		label_27.AutoSize = true;
		label_27.Location = new Point(53, 21);
		label_27.Name = Class439.smethod_0(-435345684);
		label_27.Size = new Size(37, 13);
		label_27.TabIndex = 1;
		label_27.Text = Class439.smethod_0(-435345667);
		comboBox_5.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_5.FormattingEnabled = true;
		comboBox_5.Location = new Point(102, 15);
		comboBox_5.Name = Class439.smethod_0(-435345714);
		comboBox_5.Size = new Size(328, 21);
		comboBox_5.TabIndex = 143;
		comboBox_5.SelectedIndexChanged += dateTimePicker_2_ValueChanged;
		comboBox_5.SelectionChangeCommitted += comboBox_5_SelectionChangeCommitted;
		label_28.AutoSize = true;
		label_28.Location = new Point(17, 19);
		label_28.Name = Class439.smethod_0(-435345706);
		label_28.Size = new Size(77, 13);
		label_28.TabIndex = 142;
		label_28.Text = Class439.smethod_0(-435345742);
		groupBox_9.Controls.Add(numericUpDown_11);
		groupBox_9.Controls.Add(label_29);
		groupBox_9.Location = new Point(13, 159);
		groupBox_9.Name = Class439.smethod_0(-435345785);
		groupBox_9.Size = new Size(189, 43);
		groupBox_9.TabIndex = 141;
		groupBox_9.TabStop = false;
		groupBox_9.Text = Class439.smethod_0(-435345821);
		numericUpDown_11.Location = new Point(127, 15);
		numericUpDown_11.Maximum = new decimal(new int[4] { 1316134912, 2328, 0, 0 });
		numericUpDown_11.Name = Class439.smethod_0(-435345801);
		numericUpDown_11.Size = new Size(44, 20);
		numericUpDown_11.TabIndex = 9;
		numericUpDown_11.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		numericUpDown_11.ValueChanged += dateTimePicker_2_ValueChanged;
		label_29.AutoSize = true;
		label_29.Location = new Point(14, 17);
		label_29.Name = Class439.smethod_0(-435345832);
		label_29.Size = new Size(107, 13);
		label_29.TabIndex = 0;
		label_29.Text = Class439.smethod_0(-435345883);
		groupBox_10.Controls.Add(groupBox_11);
		groupBox_10.Controls.Add(groupBox_12);
		groupBox_10.Controls.Add(comboBox_8);
		groupBox_10.Controls.Add(label_31);
		groupBox_10.Controls.Add(groupBox_13);
		groupBox_10.Controls.Add(groupBox_14);
		groupBox_10.Location = new Point(16, 63);
		groupBox_10.Name = Class439.smethod_0(-435345920);
		groupBox_10.Size = new Size(435, 397);
		groupBox_10.TabIndex = 144;
		groupBox_10.TabStop = false;
		groupBox_10.Text = Class439.smethod_0(-435345902);
		groupBox_11.Controls.Add(checkBox_30);
		groupBox_11.Controls.Add(label_45);
		groupBox_11.Controls.Add(label_46);
		groupBox_11.Controls.Add(numericUpDown_20);
		groupBox_11.Controls.Add(label_41);
		groupBox_11.Controls.Add(numericUpDown_18);
		groupBox_11.Controls.Add(label_42);
		groupBox_11.Controls.Add(checkBox_24);
		groupBox_11.Controls.Add(checkBox_25);
		groupBox_11.Controls.Add(checkBox_21);
		groupBox_11.Controls.Add(checkBox_19);
		groupBox_11.Controls.Add(checkBox_15);
		groupBox_11.Controls.Add(comboBox_6);
		groupBox_11.Controls.Add(checkBox_16);
		groupBox_11.Controls.Add(comboBox_7);
		groupBox_11.Location = new Point(13, 207);
		groupBox_11.Name = Class439.smethod_0(-435344913);
		groupBox_11.Size = new Size(197, 184);
		groupBox_11.TabIndex = 145;
		groupBox_11.TabStop = false;
		groupBox_11.Text = Class439.smethod_0(-435346828);
		checkBox_30.AutoSize = true;
		checkBox_30.Location = new Point(15, 161);
		checkBox_30.Name = Class439.smethod_0(-435311867);
		checkBox_30.Size = new Size(99, 17);
		checkBox_30.TabIndex = 96;
		checkBox_30.Text = Class439.smethod_0(-435311823);
		checkBox_30.UseVisualStyleBackColor = true;
		checkBox_30.CheckedChanged += dateTimePicker_2_ValueChanged;
		label_45.AutoSize = true;
		label_45.Location = new Point(12, 138);
		label_45.Name = Class439.smethod_0(-435387401);
		label_45.Size = new Size(54, 13);
		label_45.TabIndex = 69;
		label_45.Text = Class439.smethod_0(-435346864);
		label_46.AutoSize = true;
		label_46.Location = new Point(137, 137);
		label_46.Name = Class439.smethod_0(-435411506);
		label_46.Size = new Size(32, 13);
		label_46.TabIndex = 68;
		label_46.Text = Class439.smethod_0(-435346912);
		numericUpDown_20.Location = new Point(72, 135);
		numericUpDown_20.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_20.Name = Class439.smethod_0(-435344908);
		numericUpDown_20.Size = new Size(56, 20);
		numericUpDown_20.TabIndex = 67;
		numericUpDown_20.ValueChanged += dateTimePicker_2_ValueChanged;
		label_41.AutoSize = true;
		label_41.Location = new Point(137, 113);
		label_41.Name = Class439.smethod_0(-435344955);
		label_41.Size = new Size(32, 13);
		label_41.TabIndex = 66;
		label_41.Text = Class439.smethod_0(-435346912);
		numericUpDown_18.Location = new Point(72, 111);
		numericUpDown_18.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_18.Name = Class439.smethod_0(-435344938);
		numericUpDown_18.Size = new Size(56, 20);
		numericUpDown_18.TabIndex = 65;
		numericUpDown_18.ValueChanged += dateTimePicker_2_ValueChanged;
		label_42.AutoSize = true;
		label_42.Location = new Point(12, 113);
		label_42.Name = Class439.smethod_0(-435344988);
		label_42.Size = new Size(55, 13);
		label_42.TabIndex = 64;
		label_42.Text = Class439.smethod_0(-435345934);
		checkBox_24.AutoSize = true;
		checkBox_24.Location = new Point(108, 92);
		checkBox_24.Name = Class439.smethod_0(-435345013);
		checkBox_24.Size = new Size(79, 17);
		checkBox_24.TabIndex = 37;
		checkBox_24.Text = Class439.smethod_0(-435345962);
		checkBox_24.UseVisualStyleBackColor = true;
		checkBox_24.Visible = false;
		checkBox_24.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_25.AutoSize = true;
		checkBox_25.Location = new Point(108, 71);
		checkBox_25.Name = Class439.smethod_0(-435344993);
		checkBox_25.Size = new Size(78, 17);
		checkBox_25.TabIndex = 36;
		checkBox_25.Text = Class439.smethod_0(-435346037);
		checkBox_25.UseVisualStyleBackColor = true;
		checkBox_25.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_21.AutoSize = true;
		checkBox_21.Location = new Point(12, 93);
		checkBox_21.Name = Class439.smethod_0(-435345054);
		checkBox_21.Size = new Size(95, 17);
		checkBox_21.TabIndex = 35;
		checkBox_21.Text = Class439.smethod_0(-435346067);
		checkBox_21.UseVisualStyleBackColor = true;
		checkBox_21.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_19.AutoSize = true;
		checkBox_19.Location = new Point(12, 70);
		checkBox_19.Name = Class439.smethod_0(-435345033);
		checkBox_19.Size = new Size(95, 17);
		checkBox_19.TabIndex = 34;
		checkBox_19.Text = Class439.smethod_0(-435346082);
		checkBox_19.UseVisualStyleBackColor = true;
		checkBox_19.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_15.AutoSize = true;
		checkBox_15.Location = new Point(12, 45);
		checkBox_15.Name = Class439.smethod_0(-435345057);
		checkBox_15.Size = new Size(94, 17);
		checkBox_15.TabIndex = 17;
		checkBox_15.Text = Class439.smethod_0(-435346168);
		checkBox_15.UseVisualStyleBackColor = true;
		checkBox_15.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_6.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_6.FormattingEnabled = true;
		comboBox_6.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_6.Location = new Point(108, 44);
		comboBox_6.Name = Class439.smethod_0(-435345113);
		comboBox_6.Size = new Size(58, 21);
		comboBox_6.TabIndex = 33;
		comboBox_6.SelectedIndexChanged += dateTimePicker_2_ValueChanged;
		checkBox_16.AutoSize = true;
		checkBox_16.Location = new Point(12, 18);
		checkBox_16.Name = Class439.smethod_0(-435345137);
		checkBox_16.Size = new Size(94, 17);
		checkBox_16.TabIndex = 16;
		checkBox_16.Text = Class439.smethod_0(-435346238);
		checkBox_16.UseVisualStyleBackColor = true;
		checkBox_16.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_7.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_7.FormattingEnabled = true;
		comboBox_7.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_7.Location = new Point(109, 16);
		comboBox_7.Name = Class439.smethod_0(-435345130);
		comboBox_7.Size = new Size(58, 21);
		comboBox_7.TabIndex = 31;
		comboBox_7.SelectedIndexChanged += dateTimePicker_2_ValueChanged;
		groupBox_12.Controls.Add(textBox_3);
		groupBox_12.Controls.Add(label_30);
		groupBox_12.Controls.Add(richTextBox_1);
		groupBox_12.Location = new Point(216, 43);
		groupBox_12.Name = Class439.smethod_0(-435345159);
		groupBox_12.Size = new Size(207, 348);
		groupBox_12.TabIndex = 144;
		groupBox_12.TabStop = false;
		groupBox_12.Text = Class439.smethod_0(-435346298);
		textBox_3.Location = new Point(41, 33);
		textBox_3.Name = Class439.smethod_0(-435345216);
		textBox_3.Size = new Size(60, 20);
		textBox_3.TabIndex = 13;
		textBox_3.TextChanged += dateTimePicker_2_ValueChanged;
		label_30.AutoSize = true;
		label_30.Location = new Point(6, 36);
		label_30.Name = Class439.smethod_0(-435345197);
		label_30.Size = new Size(33, 13);
		label_30.TabIndex = 12;
		label_30.Text = Class439.smethod_0(-435346320);
		richTextBox_1.Location = new Point(6, 68);
		richTextBox_1.Name = Class439.smethod_0(-435345248);
		richTextBox_1.Size = new Size(191, 274);
		richTextBox_1.TabIndex = 11;
		richTextBox_1.Text = string.Empty;
		richTextBox_1.TextChanged += dateTimePicker_2_ValueChanged;
		comboBox_8.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_8.FormattingEnabled = true;
		comboBox_8.Location = new Point(103, 18);
		comboBox_8.Name = Class439.smethod_0(-435345232);
		comboBox_8.Size = new Size(313, 21);
		comboBox_8.TabIndex = 143;
		comboBox_8.SelectedIndexChanged += dateTimePicker_2_ValueChanged;
		comboBox_8.SelectionChangeCommitted += comboBox_8_SelectionChangeCommitted;
		comboBox_8.TextChanged += dateTimePicker_2_ValueChanged;
		label_31.AutoSize = true;
		label_31.Location = new Point(15, 21);
		label_31.Name = Class439.smethod_0(-435345256);
		label_31.Size = new Size(77, 13);
		label_31.TabIndex = 142;
		label_31.Text = Class439.smethod_0(-435345308);
		groupBox_13.Controls.Add(numericUpDown_12);
		groupBox_13.Controls.Add(label_32);
		groupBox_13.Location = new Point(13, 159);
		groupBox_13.Name = Class439.smethod_0(-435345335);
		groupBox_13.Size = new Size(196, 46);
		groupBox_13.TabIndex = 141;
		groupBox_13.TabStop = false;
		groupBox_13.Text = Class439.smethod_0(-435345821);
		numericUpDown_12.Location = new Point(122, 19);
		numericUpDown_12.Maximum = new decimal(new int[4] { 1316134912, 2328, 0, 0 });
		numericUpDown_12.Name = Class439.smethod_0(-435345323);
		numericUpDown_12.Size = new Size(44, 20);
		numericUpDown_12.TabIndex = 9;
		numericUpDown_12.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		numericUpDown_12.ValueChanged += dateTimePicker_2_ValueChanged;
		label_32.AutoSize = true;
		label_32.Location = new Point(9, 21);
		label_32.Name = Class439.smethod_0(-435345346);
		label_32.Size = new Size(107, 13);
		label_32.TabIndex = 0;
		label_32.Text = Class439.smethod_0(-435345883);
		groupBox_14.Controls.Add(checkBox_17);
		groupBox_14.Controls.Add(numericUpDown_13);
		groupBox_14.Controls.Add(label_33);
		groupBox_14.Controls.Add(numericUpDown_14);
		groupBox_14.Controls.Add(label_34);
		groupBox_14.Controls.Add(numericUpDown_15);
		groupBox_14.Controls.Add(label_35);
		groupBox_14.Controls.Add(label_36);
		groupBox_14.Controls.Add(label_37);
		groupBox_14.Location = new Point(11, 44);
		groupBox_14.Name = Class439.smethod_0(-435345381);
		groupBox_14.Size = new Size(198, 114);
		groupBox_14.TabIndex = 140;
		groupBox_14.TabStop = false;
		groupBox_14.Text = Class439.smethod_0(-435344409);
		checkBox_17.AutoSize = true;
		checkBox_17.Location = new Point(11, 91);
		checkBox_17.Name = Class439.smethod_0(-435344423);
		checkBox_17.Size = new Size(114, 17);
		checkBox_17.TabIndex = 18;
		checkBox_17.Text = Class439.smethod_0(-435345409);
		checkBox_17.UseVisualStyleBackColor = true;
		checkBox_17.CheckedChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_13.Location = new Point(96, 67);
		numericUpDown_13.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_13.Name = Class439.smethod_0(-435344475);
		numericUpDown_13.Size = new Size(44, 20);
		numericUpDown_13.TabIndex = 8;
		numericUpDown_13.ValueChanged += dateTimePicker_2_ValueChanged;
		label_33.AutoSize = true;
		label_33.Location = new Point(146, 45);
		label_33.Name = Class439.smethod_0(-435344500);
		label_33.Size = new Size(47, 13);
		label_33.TabIndex = 7;
		label_33.Text = Class439.smethod_0(-435345486);
		numericUpDown_14.Location = new Point(96, 44);
		numericUpDown_14.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_14.Name = Class439.smethod_0(-435344494);
		numericUpDown_14.Size = new Size(44, 20);
		numericUpDown_14.TabIndex = 6;
		numericUpDown_14.Value = new decimal(new int[4] { 120, 0, 0, 0 });
		numericUpDown_14.ValueChanged += dateTimePicker_2_ValueChanged;
		label_34.AutoSize = true;
		label_34.Location = new Point(148, 24);
		label_34.Name = Class439.smethod_0(-435344518);
		label_34.Size = new Size(43, 13);
		label_34.TabIndex = 5;
		label_34.Text = Class439.smethod_0(-435345542);
		numericUpDown_15.Location = new Point(96, 20);
		numericUpDown_15.Name = Class439.smethod_0(-435344568);
		numericUpDown_15.Size = new Size(44, 20);
		numericUpDown_15.TabIndex = 4;
		numericUpDown_15.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		numericUpDown_15.ValueChanged += dateTimePicker_2_ValueChanged;
		label_35.AutoSize = true;
		label_35.Location = new Point(6, 69);
		label_35.Name = Class439.smethod_0(-435344558);
		label_35.Size = new Size(87, 13);
		label_35.TabIndex = 3;
		label_35.Text = Class439.smethod_0(-435345625);
		label_36.AutoSize = true;
		label_36.Location = new Point(48, 46);
		label_36.Name = Class439.smethod_0(-435344581);
		label_36.Size = new Size(42, 13);
		label_36.TabIndex = 2;
		label_36.Text = Class439.smethod_0(-435345635);
		label_37.AutoSize = true;
		label_37.Location = new Point(53, 22);
		label_37.Name = Class439.smethod_0(-435344626);
		label_37.Size = new Size(37, 13);
		label_37.TabIndex = 1;
		label_37.Text = Class439.smethod_0(-435345667);
		checkBox_11.AutoSize = true;
		checkBox_11.Location = new Point(803, 41);
		checkBox_11.Name = Class439.smethod_0(-435344609);
		checkBox_11.Size = new Size(93, 17);
		checkBox_11.TabIndex = 143;
		checkBox_11.Text = Class439.smethod_0(-435344671);
		checkBox_11.UseVisualStyleBackColor = true;
		checkBox_11.CheckedChanged += checkBox_11_CheckedChanged;
		comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_2.FormattingEnabled = true;
		comboBox_2.Items.AddRange(new object[4]
		{
			Class439.smethod_0(-435366515),
			Class439.smethod_0(-435311658),
			Class439.smethod_0(-435311709),
			Class439.smethod_0(-435361651)
		});
		comboBox_2.Location = new Point(818, 10);
		comboBox_2.Name = Class439.smethod_0(-435311889);
		comboBox_2.Size = new Size(73, 21);
		comboBox_2.TabIndex = 142;
		comboBox_2.SelectedIndexChanged += dateTimePicker_2_ValueChanged;
		label_21.AutoSize = true;
		label_21.Location = new Point(780, 13);
		label_21.Name = Class439.smethod_0(-435311880);
		label_21.Size = new Size(31, 13);
		label_21.TabIndex = 141;
		label_21.Text = Class439.smethod_0(-435386416);
		groupBox_0.Controls.Add(numericUpDown_22);
		groupBox_0.Controls.Add(label_49);
		groupBox_0.Controls.Add(numericUpDown_23);
		groupBox_0.Controls.Add(label_50);
		groupBox_0.Controls.Add(numericUpDown_24);
		groupBox_0.Controls.Add(checkBox_27);
		groupBox_0.Controls.Add(checkBox_33);
		groupBox_0.Controls.Add(numericUpDown_27);
		groupBox_0.Controls.Add(label_53);
		groupBox_0.Controls.Add(numericUpDown_28);
		groupBox_0.Controls.Add(label_48);
		groupBox_0.Controls.Add(radioButton_0);
		groupBox_0.Controls.Add(radioButton_1);
		groupBox_0.Controls.Add(groupBox_1);
		groupBox_0.Controls.Add(checkBox_2);
		groupBox_0.Controls.Add(groupBox_2);
		groupBox_0.Controls.Add(checkBox_9);
		groupBox_0.Controls.Add(numericUpDown_2);
		groupBox_0.Controls.Add(label_3);
		groupBox_0.Controls.Add(groupBox_3);
		groupBox_0.Location = new Point(16, 546);
		groupBox_0.Name = Class439.smethod_0(-435344694);
		groupBox_0.Size = new Size(880, 174);
		groupBox_0.TabIndex = 135;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435344682);
		numericUpDown_22.DecimalPlaces = 2;
		numericUpDown_22.Location = new Point(810, 148);
		numericUpDown_22.Maximum = new decimal(new int[4] { -1530494976, 232830, 0, 0 });
		numericUpDown_22.Name = Class439.smethod_0(-435332757);
		numericUpDown_22.Size = new Size(48, 20);
		numericUpDown_22.TabIndex = 106;
		numericUpDown_22.ValueChanged += dateTimePicker_2_ValueChanged;
		label_49.AutoSize = true;
		label_49.Location = new Point(779, 150);
		label_49.Name = Class439.smethod_0(-435332739);
		label_49.Size = new Size(27, 13);
		label_49.TabIndex = 105;
		label_49.Text = Class439.smethod_0(-435332796);
		numericUpDown_23.DecimalPlaces = 2;
		numericUpDown_23.Location = new Point(726, 148);
		numericUpDown_23.Maximum = new decimal(new int[4] { -1530494976, 232830, 0, 0 });
		numericUpDown_23.Name = Class439.smethod_0(-435332781);
		numericUpDown_23.Size = new Size(48, 20);
		numericUpDown_23.TabIndex = 104;
		numericUpDown_23.ValueChanged += dateTimePicker_2_ValueChanged;
		label_50.AutoSize = true;
		label_50.Location = new Point(704, 150);
		label_50.Name = Class439.smethod_0(-435311926);
		label_50.Size = new Size(16, 13);
		label_50.TabIndex = 103;
		label_50.Text = Class439.smethod_0(-435343893);
		numericUpDown_24.DecimalPlaces = 2;
		numericUpDown_24.Location = new Point(649, 148);
		numericUpDown_24.Maximum = new decimal(new int[4] { -1530494976, 232830, 0, 0 });
		numericUpDown_24.Name = Class439.smethod_0(-435332809);
		numericUpDown_24.Size = new Size(48, 20);
		numericUpDown_24.TabIndex = 102;
		numericUpDown_24.ValueChanged += dateTimePicker_2_ValueChanged;
		checkBox_27.AutoSize = true;
		checkBox_27.Location = new Point(540, 150);
		checkBox_27.Name = Class439.smethod_0(-435332840);
		checkBox_27.Size = new Size(108, 17);
		checkBox_27.TabIndex = 101;
		checkBox_27.Text = Class439.smethod_0(-435311908);
		checkBox_27.UseVisualStyleBackColor = true;
		checkBox_27.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_33.AutoSize = true;
		checkBox_33.Location = new Point(208, 149);
		checkBox_33.Name = Class439.smethod_0(-435344783);
		checkBox_33.Size = new Size(139, 17);
		checkBox_33.TabIndex = 100;
		checkBox_33.Text = Class439.smethod_0(-435344814);
		checkBox_33.UseVisualStyleBackColor = true;
		checkBox_33.CheckedChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_27.Location = new Point(427, 147);
		numericUpDown_27.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_27.Name = Class439.smethod_0(-435344833);
		numericUpDown_27.Size = new Size(57, 20);
		numericUpDown_27.TabIndex = 99;
		numericUpDown_27.ValueChanged += dateTimePicker_2_ValueChanged;
		label_53.AutoSize = true;
		label_53.Location = new Point(409, 151);
		label_53.Name = Class439.smethod_0(-435344866);
		label_53.Size = new Size(16, 13);
		label_53.TabIndex = 98;
		label_53.Text = Class439.smethod_0(-435343893);
		numericUpDown_28.Location = new Point(353, 147);
		numericUpDown_28.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_28.Name = Class439.smethod_0(-435343904);
		numericUpDown_28.Size = new Size(50, 20);
		numericUpDown_28.TabIndex = 96;
		numericUpDown_28.ValueChanged += dateTimePicker_2_ValueChanged;
		label_48.AutoSize = true;
		label_48.Location = new Point(490, 151);
		label_48.Name = Class439.smethod_0(-435343935);
		label_48.Size = new Size(47, 13);
		label_48.TabIndex = 97;
		label_48.Text = Class439.smethod_0(-435345486);
		radioButton_0.AutoSize = true;
		radioButton_0.Checked = true;
		radioButton_0.Location = new Point(715, 125);
		radioButton_0.Name = Class439.smethod_0(-435343918);
		radioButton_0.Size = new Size(120, 17);
		radioButton_0.TabIndex = 93;
		radioButton_0.TabStop = true;
		radioButton_0.Text = Class439.smethod_0(-435343942);
		radioButton_0.UseVisualStyleBackColor = true;
		radioButton_0.CheckedChanged += dateTimePicker_2_ValueChanged;
		radioButton_1.AutoSize = true;
		radioButton_1.Location = new Point(610, 123);
		radioButton_1.Name = Class439.smethod_0(-435344000);
		radioButton_1.Size = new Size(96, 17);
		radioButton_1.TabIndex = 92;
		radioButton_1.Text = Class439.smethod_0(-435343980);
		radioButton_1.UseVisualStyleBackColor = true;
		radioButton_1.CheckedChanged += dateTimePicker_2_ValueChanged;
		groupBox_1.Controls.Add(checkBox_0);
		groupBox_1.Controls.Add(checkBox_1);
		groupBox_1.Controls.Add(comboBox_0);
		groupBox_1.Controls.Add(label_0);
		groupBox_1.Controls.Add(numericUpDown_0);
		groupBox_1.Controls.Add(numericUpDown_1);
		groupBox_1.Controls.Add(label_1);
		groupBox_1.Location = new Point(491, 18);
		groupBox_1.Name = Class439.smethod_0(-435344008);
		groupBox_1.Size = new Size(351, 94);
		groupBox_1.TabIndex = 94;
		groupBox_1.TabStop = false;
		groupBox_1.Text = Class439.smethod_0(-435344037);
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(11, 19);
		checkBox_0.Name = Class439.smethod_0(-435344093);
		checkBox_0.Size = new Size(59, 17);
		checkBox_0.TabIndex = 99;
		checkBox_0.Text = Class439.smethod_0(-435344080);
		checkBox_0.UseVisualStyleBackColor = true;
		checkBox_0.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(211, 66);
		checkBox_1.Name = Class439.smethod_0(-435344115);
		checkBox_1.Size = new Size(97, 17);
		checkBox_1.TabIndex = 98;
		checkBox_1.Text = Class439.smethod_0(-435344106);
		checkBox_1.UseVisualStyleBackColor = true;
		checkBox_1.CheckedChanged += dateTimePicker_2_ValueChanged;
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435369017),
			Class439.smethod_0(-435368993)
		});
		comboBox_0.Location = new Point(255, 40);
		comboBox_0.Name = Class439.smethod_0(-435344134);
		comboBox_0.Size = new Size(42, 21);
		comboBox_0.TabIndex = 79;
		comboBox_0.TextChanged += dateTimePicker_2_ValueChanged;
		label_0.AutoSize = true;
		label_0.Location = new Point(8, 43);
		label_0.Name = Class439.smethod_0(-435344139);
		label_0.Size = new Size(141, 13);
		label_0.TabIndex = 75;
		label_0.Text = Class439.smethod_0(-435344164);
		numericUpDown_0.Location = new Point(155, 41);
		numericUpDown_0.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435344208);
		numericUpDown_0.Size = new Size(94, 20);
		numericUpDown_0.TabIndex = 76;
		numericUpDown_0.ValueChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_1.Location = new Point(116, 65);
		numericUpDown_1.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435344250);
		numericUpDown_1.Size = new Size(83, 20);
		numericUpDown_1.TabIndex = 81;
		numericUpDown_1.ValueChanged += dateTimePicker_2_ValueChanged;
		label_1.AutoSize = true;
		label_1.Location = new Point(8, 68);
		label_1.Name = Class439.smethod_0(-435344276);
		label_1.Size = new Size(102, 13);
		label_1.TabIndex = 80;
		label_1.Text = Class439.smethod_0(-435344312);
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(489, 125);
		checkBox_2.Name = Class439.smethod_0(-435344297);
		checkBox_2.Size = new Size(107, 17);
		checkBox_2.TabIndex = 91;
		checkBox_2.Text = Class439.smethod_0(-435344321);
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_2.CheckedChanged += dateTimePicker_2_ValueChanged;
		groupBox_2.Controls.Add(dateTimePicker_0);
		groupBox_2.Controls.Add(label_2);
		groupBox_2.Controls.Add(checkBox_3);
		groupBox_2.Controls.Add(checkBox_4);
		groupBox_2.Controls.Add(checkBox_5);
		groupBox_2.Controls.Add(checkBox_6);
		groupBox_2.Controls.Add(checkBox_7);
		groupBox_2.Controls.Add(checkBox_8);
		groupBox_2.Location = new Point(7, 18);
		groupBox_2.Name = Class439.smethod_0(-435344377);
		groupBox_2.Size = new Size(181, 130);
		groupBox_2.TabIndex = 93;
		groupBox_2.TabStop = false;
		groupBox_2.Text = Class439.smethod_0(-435343389);
		dateTimePicker_0.Format = DateTimePickerFormat.Time;
		dateTimePicker_0.Location = new Point(71, 100);
		dateTimePicker_0.Name = Class439.smethod_0(-435343417);
		dateTimePicker_0.ShowUpDown = true;
		dateTimePicker_0.Size = new Size(76, 20);
		dateTimePicker_0.TabIndex = 52;
		dateTimePicker_0.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_0.ValueChanged += dateTimePicker_2_ValueChanged;
		label_2.AutoSize = true;
		label_2.Location = new Point(10, 104);
		label_2.Name = Class439.smethod_0(-435343403);
		label_2.Size = new Size(55, 13);
		label_2.TabIndex = 51;
		label_2.Text = Class439.smethod_0(-435341795);
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(90, 72);
		checkBox_3.Name = Class439.smethod_0(-435343432);
		checkBox_3.Size = new Size(68, 17);
		checkBox_3.TabIndex = 5;
		checkBox_3.Text = Class439.smethod_0(-435343479);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_3.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(91, 52);
		checkBox_4.Name = Class439.smethod_0(-435343464);
		checkBox_4.Size = new Size(54, 17);
		checkBox_4.TabIndex = 4;
		checkBox_4.Text = Class439.smethod_0(-435343509);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_4.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(91, 30);
		checkBox_5.Name = Class439.smethod_0(-435343516);
		checkBox_5.Size = new Size(70, 17);
		checkBox_5.TabIndex = 3;
		checkBox_5.Text = Class439.smethod_0(-435343499);
		checkBox_5.UseVisualStyleBackColor = true;
		checkBox_5.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_6.AutoSize = true;
		checkBox_6.Location = new Point(10, 72);
		checkBox_6.Name = Class439.smethod_0(-435343548);
		checkBox_6.Size = new Size(83, 17);
		checkBox_6.TabIndex = 2;
		checkBox_6.Text = Class439.smethod_0(-435343574);
		checkBox_6.UseVisualStyleBackColor = true;
		checkBox_6.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_7.AutoSize = true;
		checkBox_7.Location = new Point(10, 50);
		checkBox_7.Name = Class439.smethod_0(-435343558);
		checkBox_7.Size = new Size(67, 17);
		checkBox_7.TabIndex = 1;
		checkBox_7.Text = Class439.smethod_0(-435343606);
		checkBox_7.UseVisualStyleBackColor = true;
		checkBox_7.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_8.AutoSize = true;
		checkBox_8.Location = new Point(10, 29);
		checkBox_8.Name = Class439.smethod_0(-435343612);
		checkBox_8.Size = new Size(64, 17);
		checkBox_8.TabIndex = 0;
		checkBox_8.Text = Class439.smethod_0(-435343593);
		checkBox_8.UseVisualStyleBackColor = true;
		checkBox_8.CheckedChanged += dateTimePicker_2_ValueChanged;
		checkBox_9.AutoSize = true;
		checkBox_9.Location = new Point(208, 123);
		checkBox_9.Name = Class439.smethod_0(-435343648);
		checkBox_9.Size = new Size(111, 17);
		checkBox_9.TabIndex = 86;
		checkBox_9.Text = Class439.smethod_0(-435343625);
		checkBox_9.UseVisualStyleBackColor = true;
		checkBox_9.CheckedChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_2.Location = new Point(325, 122);
		numericUpDown_2.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_2.Minimum = new decimal(new int[4] { 60, 0, 0, 0 });
		numericUpDown_2.Name = Class439.smethod_0(-435343649);
		numericUpDown_2.Size = new Size(91, 20);
		numericUpDown_2.TabIndex = 87;
		numericUpDown_2.Value = new decimal(new int[4] { 180, 0, 0, 0 });
		numericUpDown_2.ValueChanged += dateTimePicker_2_ValueChanged;
		label_3.AutoSize = true;
		label_3.Location = new Point(422, 125);
		label_3.Name = Class439.smethod_0(-435343709);
		label_3.Size = new Size(47, 13);
		label_3.TabIndex = 88;
		label_3.Text = Class439.smethod_0(-435345486);
		groupBox_3.Controls.Add(label_4);
		groupBox_3.Controls.Add(numericUpDown_3);
		groupBox_3.Controls.Add(label_5);
		groupBox_3.Controls.Add(numericUpDown_4);
		groupBox_3.Controls.Add(label_6);
		groupBox_3.Controls.Add(numericUpDown_5);
		groupBox_3.Controls.Add(label_7);
		groupBox_3.Controls.Add(label_8);
		groupBox_3.Controls.Add(label_9);
		groupBox_3.Location = new Point(204, 18);
		groupBox_3.Name = Class439.smethod_0(-435343695);
		groupBox_3.Size = new Size(265, 94);
		groupBox_3.TabIndex = 93;
		groupBox_3.TabStop = false;
		groupBox_3.Text = Class439.smethod_0(-435343718);
		label_4.AutoSize = true;
		label_4.Location = new Point(203, 70);
		label_4.Name = Class439.smethod_0(-435343721);
		label_4.Size = new Size(47, 13);
		label_4.TabIndex = 13;
		label_4.Text = Class439.smethod_0(-435345486);
		numericUpDown_3.Location = new Point(151, 69);
		numericUpDown_3.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_3.Name = Class439.smethod_0(-435343746);
		numericUpDown_3.Size = new Size(44, 20);
		numericUpDown_3.TabIndex = 12;
		numericUpDown_3.ValueChanged += dateTimePicker_2_ValueChanged;
		label_5.AutoSize = true;
		label_5.Location = new Point(203, 48);
		label_5.Name = Class439.smethod_0(-435343804);
		label_5.Size = new Size(47, 13);
		label_5.TabIndex = 11;
		label_5.Text = Class439.smethod_0(-435345486);
		numericUpDown_4.Location = new Point(151, 47);
		numericUpDown_4.Maximum = new decimal(new int[4] { 30, 0, 0, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435343825);
		numericUpDown_4.Size = new Size(44, 20);
		numericUpDown_4.TabIndex = 10;
		numericUpDown_4.ValueChanged += dateTimePicker_2_ValueChanged;
		label_6.AutoSize = true;
		label_6.Location = new Point(203, 26);
		label_6.Name = Class439.smethod_0(-435343819);
		label_6.Size = new Size(47, 13);
		label_6.TabIndex = 9;
		label_6.Text = Class439.smethod_0(-435345486);
		numericUpDown_5.Location = new Point(151, 25);
		numericUpDown_5.Maximum = new decimal(new int[4] { 30, 0, 0, 0 });
		numericUpDown_5.Name = Class439.smethod_0(-435343844);
		numericUpDown_5.Size = new Size(44, 20);
		numericUpDown_5.TabIndex = 8;
		numericUpDown_5.ValueChanged += dateTimePicker_2_ValueChanged;
		label_7.AutoSize = true;
		label_7.Location = new Point(19, 71);
		label_7.Name = Class439.smethod_0(-435351045);
		label_7.Size = new Size(125, 13);
		label_7.TabIndex = 2;
		label_7.Text = Class439.smethod_0(-435351077);
		label_8.AutoSize = true;
		label_8.Location = new Point(25, 48);
		label_8.Name = Class439.smethod_0(-435351110);
		label_8.Size = new Size(118, 13);
		label_8.TabIndex = 1;
		label_8.Text = Class439.smethod_0(-435351161);
		label_9.AutoSize = true;
		label_9.Location = new Point(31, 27);
		label_9.Name = Class439.smethod_0(-435351197);
		label_9.Size = new Size(113, 13);
		label_9.TabIndex = 0;
		label_9.Text = Class439.smethod_0(-435351220);
		textBox_0.Location = new Point(310, 11);
		textBox_0.Name = Class439.smethod_0(-435351256);
		textBox_0.Size = new Size(356, 20);
		textBox_0.TabIndex = 129;
		textBox_0.TextChanged += dateTimePicker_2_ValueChanged;
		label_10.AutoSize = true;
		label_10.Location = new Point(266, 14);
		label_10.Name = Class439.smethod_0(-435351259);
		label_10.Size = new Size(33, 13);
		label_10.TabIndex = 128;
		label_10.Text = Class439.smethod_0(-435361930);
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Location = new Point(311, 39);
		comboBox_1.Name = Class439.smethod_0(-435351244);
		comboBox_1.Size = new Size(356, 21);
		comboBox_1.TabIndex = 127;
		comboBox_1.TextChanged += dateTimePicker_2_ValueChanged;
		label_11.AutoSize = true;
		label_11.Location = new Point(201, 40);
		label_11.Name = Class439.smethod_0(-435351265);
		label_11.Size = new Size(100, 13);
		label_11.TabIndex = 126;
		label_11.Text = Class439.smethod_0(-435351323);
		groupBox_4.Controls.Add(checkBox_32);
		groupBox_4.Controls.Add(numericUpDown_25);
		groupBox_4.Controls.Add(label_51);
		groupBox_4.Controls.Add(numericUpDown_26);
		groupBox_4.Controls.Add(label_52);
		groupBox_4.Controls.Add(checkBox_28);
		groupBox_4.Controls.Add(numericUpDown_16);
		groupBox_4.Controls.Add(label_38);
		groupBox_4.Controls.Add(checkBox_29);
		groupBox_4.Controls.Add(numericUpDown_6);
		groupBox_4.Controls.Add(label_12);
		groupBox_4.Controls.Add(numericUpDown_7);
		groupBox_4.Controls.Add(label_13);
		groupBox_4.Controls.Add(dateTimePicker_1);
		groupBox_4.Controls.Add(dateTimePicker_2);
		groupBox_4.Controls.Add(label_14);
		groupBox_4.Controls.Add(label_15);
		groupBox_4.Location = new Point(16, 466);
		groupBox_4.Name = Class439.smethod_0(-435351357);
		groupBox_4.Size = new Size(880, 74);
		groupBox_4.TabIndex = 119;
		groupBox_4.TabStop = false;
		groupBox_4.Text = Class439.smethod_0(-435351379);
		groupBox_4.Enter += groupBox_4_Enter;
		checkBox_32.AutoSize = true;
		checkBox_32.Location = new Point(307, 48);
		checkBox_32.Name = Class439.smethod_0(-435350801);
		checkBox_32.Size = new Size(171, 17);
		checkBox_32.TabIndex = 105;
		checkBox_32.Text = Class439.smethod_0(-435350839);
		checkBox_32.UseVisualStyleBackColor = true;
		numericUpDown_25.Location = new Point(555, 46);
		numericUpDown_25.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_25.Name = Class439.smethod_0(-435350868);
		numericUpDown_25.Size = new Size(57, 20);
		numericUpDown_25.TabIndex = 104;
		numericUpDown_25.ValueChanged += dateTimePicker_2_ValueChanged;
		label_51.AutoSize = true;
		label_51.Location = new Point(537, 50);
		label_51.Name = Class439.smethod_0(-435350900);
		label_51.Size = new Size(16, 13);
		label_51.TabIndex = 103;
		label_51.Text = Class439.smethod_0(-435343893);
		numericUpDown_26.Location = new Point(481, 46);
		numericUpDown_26.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_26.Name = Class439.smethod_0(-435350883);
		numericUpDown_26.Size = new Size(50, 20);
		numericUpDown_26.TabIndex = 101;
		numericUpDown_26.ValueChanged += dateTimePicker_2_ValueChanged;
		label_52.AutoSize = true;
		label_52.Location = new Point(618, 50);
		label_52.Name = Class439.smethod_0(-435350925);
		label_52.Size = new Size(47, 13);
		label_52.TabIndex = 102;
		label_52.Text = Class439.smethod_0(-435345486);
		checkBox_28.AutoSize = true;
		checkBox_28.Location = new Point(13, 49);
		checkBox_28.Name = Class439.smethod_0(-435311961);
		checkBox_28.Size = new Size(175, 17);
		checkBox_28.TabIndex = 93;
		checkBox_28.Text = Class439.smethod_0(-435311975);
		checkBox_28.UseVisualStyleBackColor = true;
		checkBox_28.CheckedChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_16.Location = new Point(838, 21);
		numericUpDown_16.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_16.Name = Class439.smethod_0(-435351369);
		numericUpDown_16.Size = new Size(31, 20);
		numericUpDown_16.TabIndex = 92;
		numericUpDown_16.ValueChanged += dateTimePicker_2_ValueChanged;
		label_38.AutoSize = true;
		label_38.Location = new Point(754, 24);
		label_38.Name = Class439.smethod_0(-435351400);
		label_38.Size = new Size(81, 13);
		label_38.TabIndex = 91;
		label_38.Text = Class439.smethod_0(-435351454);
		checkBox_29.AutoSize = true;
		checkBox_29.Location = new Point(194, 49);
		checkBox_29.Name = Class439.smethod_0(-435312016);
		checkBox_29.Size = new Size(101, 17);
		checkBox_29.TabIndex = 90;
		checkBox_29.Text = Class439.smethod_0(-435351460);
		checkBox_29.UseVisualStyleBackColor = true;
		checkBox_29.CheckedChanged += dateTimePicker_2_ValueChanged;
		numericUpDown_6.Location = new Point(436, 20);
		numericUpDown_6.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_6.Name = Class439.smethod_0(-435351514);
		numericUpDown_6.Size = new Size(48, 20);
		numericUpDown_6.TabIndex = 89;
		numericUpDown_6.ValueChanged += dateTimePicker_2_ValueChanged;
		label_12.AutoSize = true;
		label_12.Location = new Point(368, 22);
		label_12.Name = Class439.smethod_0(-435351542);
		label_12.Size = new Size(67, 13);
		label_12.TabIndex = 88;
		label_12.Text = Class439.smethod_0(-435351521);
		numericUpDown_7.Location = new Point(598, 20);
		numericUpDown_7.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_7.Name = Class439.smethod_0(-435350547);
		numericUpDown_7.Size = new Size(48, 20);
		numericUpDown_7.TabIndex = 87;
		numericUpDown_7.ValueChanged += dateTimePicker_2_ValueChanged;
		label_13.AutoSize = true;
		label_13.Location = new Point(492, 23);
		label_13.Name = Class439.smethod_0(-435350539);
		label_13.Size = new Size(104, 13);
		label_13.TabIndex = 86;
		label_13.Text = Class439.smethod_0(-435350572);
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
		label_14.AutoSize = true;
		label_14.Location = new Point(189, 22);
		label_14.Name = Class439.smethod_0(-435350665);
		label_14.Size = new Size(92, 13);
		label_14.TabIndex = 52;
		label_14.Text = Class439.smethod_0(-435350691);
		label_15.AutoSize = true;
		label_15.Location = new Point(8, 22);
		label_15.Name = Class439.smethod_0(-435350726);
		label_15.Size = new Size(92, 13);
		label_15.TabIndex = 51;
		label_15.Text = Class439.smethod_0(-435350783);
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(1372, 862);
		base.Controls.Add(tabControl_0);
		base.Controls.Add(panel_0);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435312037);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435351008);
		base.FormClosed += GForm32_FormClosed;
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		panel_0.ResumeLayout(performLayout: false);
		panel_0.PerformLayout();
		tabControl_0.ResumeLayout(performLayout: false);
		tabPage_1.ResumeLayout(performLayout: false);
		panel_1.ResumeLayout(performLayout: false);
		panel_2.ResumeLayout(performLayout: false);
		tabControl_1.ResumeLayout(performLayout: false);
		tabPage_2.ResumeLayout(performLayout: false);
		panel_3.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_3).EndInit();
		contextMenuStrip_2.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_0).EndInit();
		panel_4.ResumeLayout(performLayout: false);
		panel_4.PerformLayout();
		tabPage_3.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_4).EndInit();
		((ISupportInitialize)dataGridView_1).EndInit();
		panel_5.ResumeLayout(performLayout: false);
		panel_5.PerformLayout();
		((ISupportInitialize)dataGridView_2).EndInit();
		tabPage_4.ResumeLayout(performLayout: false);
		contextMenuStrip_1.ResumeLayout(performLayout: false);
		panel_6.ResumeLayout(performLayout: false);
		panel_6.PerformLayout();
		tabPage_0.ResumeLayout(performLayout: false);
		tabPage_0.PerformLayout();
		groupBox_15.ResumeLayout(performLayout: false);
		groupBox_15.PerformLayout();
		((ISupportInitialize)numericUpDown_21).EndInit();
		groupBox_5.ResumeLayout(performLayout: false);
		groupBox_5.PerformLayout();
		groupBox_6.ResumeLayout(performLayout: false);
		groupBox_6.PerformLayout();
		((ISupportInitialize)numericUpDown_19).EndInit();
		((ISupportInitialize)numericUpDown_17).EndInit();
		groupBox_7.ResumeLayout(performLayout: false);
		groupBox_7.PerformLayout();
		groupBox_8.ResumeLayout(performLayout: false);
		groupBox_8.PerformLayout();
		((ISupportInitialize)numericUpDown_8).EndInit();
		((ISupportInitialize)numericUpDown_9).EndInit();
		((ISupportInitialize)numericUpDown_10).EndInit();
		groupBox_9.ResumeLayout(performLayout: false);
		groupBox_9.PerformLayout();
		((ISupportInitialize)numericUpDown_11).EndInit();
		groupBox_10.ResumeLayout(performLayout: false);
		groupBox_10.PerformLayout();
		groupBox_11.ResumeLayout(performLayout: false);
		groupBox_11.PerformLayout();
		((ISupportInitialize)numericUpDown_20).EndInit();
		((ISupportInitialize)numericUpDown_18).EndInit();
		groupBox_12.ResumeLayout(performLayout: false);
		groupBox_12.PerformLayout();
		groupBox_13.ResumeLayout(performLayout: false);
		groupBox_13.PerformLayout();
		((ISupportInitialize)numericUpDown_12).EndInit();
		groupBox_14.ResumeLayout(performLayout: false);
		groupBox_14.PerformLayout();
		((ISupportInitialize)numericUpDown_13).EndInit();
		((ISupportInitialize)numericUpDown_14).EndInit();
		((ISupportInitialize)numericUpDown_15).EndInit();
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		((ISupportInitialize)numericUpDown_22).EndInit();
		((ISupportInitialize)numericUpDown_23).EndInit();
		((ISupportInitialize)numericUpDown_24).EndInit();
		((ISupportInitialize)numericUpDown_27).EndInit();
		((ISupportInitialize)numericUpDown_28).EndInit();
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		((ISupportInitialize)numericUpDown_0).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		((ISupportInitialize)numericUpDown_2).EndInit();
		groupBox_3.ResumeLayout(performLayout: false);
		groupBox_3.PerformLayout();
		((ISupportInitialize)numericUpDown_3).EndInit();
		((ISupportInitialize)numericUpDown_4).EndInit();
		((ISupportInitialize)numericUpDown_5).EndInit();
		groupBox_4.ResumeLayout(performLayout: false);
		groupBox_4.PerformLayout();
		((ISupportInitialize)numericUpDown_25).EndInit();
		((ISupportInitialize)numericUpDown_26).EndInit();
		((ISupportInitialize)numericUpDown_16).EndInit();
		((ISupportInitialize)numericUpDown_6).EndInit();
		((ISupportInitialize)numericUpDown_7).EndInit();
		ResumeLayout(performLayout: false);
	}

	private void method_9()
	{
		for (int i = 0; i < lockStrategy_0.lstInstruments.Count; i++)
		{
			if (lockStrategy_0.lstInstruments[i].Enabled)
			{
				lockStrategy_0.OpenInitialLock(lockStrategy_0.lstInstruments[i]);
				Thread.Sleep(lockStrategy_0.PauseBtwOpenLocks * 1000);
			}
		}
	}

	private void method_10()
	{
		GClass30.smethod_12(lockStrategy_0.label, lockStrategy_0.ActivityLog, string.Empty, bool_0: true);
	}
}
