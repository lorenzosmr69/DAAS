using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAAS.Strategies;
using DAAS.Strategies.HybridHedge;
using FXCommonObjects;

public sealed class GForm40 : Form
{
	[Serializable]
	private sealed class Class466
	{
		public static readonly Class466 class466_0 = new Class466();

		public static WebBrowserNavigatingEventHandler webBrowserNavigatingEventHandler_0;

		public static Comparison<TOCLevel> comparison_0;

		internal void method_0(object sender, WebBrowserNavigatingEventArgs e)
		{
			if (!(e.Url.AbsoluteUri == Class439.smethod_0(-435307647)))
			{
				e.Cancel = true;
				Process.Start(e.Url.AbsoluteUri);
			}
		}

		internal int method_1(TOCLevel toclevel_0, TOCLevel toclevel_1)
		{
			return toclevel_0.NumLayer.CompareTo(toclevel_1.NumLayer);
		}
	}

	private HybridHedgeStrategy hybridHedgeStrategy_0;

	private List<FXSession> list_0;

	private GClass57 gclass57_0;

	private BindingSource bindingSource_0;

	private BindingSource bindingSource_1;

	private BindingSource bindingSource_2;

	private HedgePair hedgePair_0;

	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private string string_0;

	private GForm10 gform10_0;

	private IContainer icontainer_0;

	private Panel panel_0;

	private Button button_0;

	private Button button_1;

	private Button button_2;

	private Button button_3;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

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

	private Timer timer_0;

	private ContextMenuStrip contextMenuStrip_1;

	private ToolStripMenuItem toolStripMenuItem_13;

	private ToolStripMenuItem toolStripMenuItem_14;

	private ToolStripMenuItem toolStripMenuItem_15;

	private ContextMenuStrip contextMenuStrip_2;

	private ToolStripMenuItem toolStripMenuItem_16;

	private ToolStripMenuItem toolStripMenuItem_17;

	private ContextMenuStrip contextMenuStrip_3;

	private ToolStripMenuItem toolStripMenuItem_18;

	private ToolStripMenuItem toolStripMenuItem_19;

	private ToolStripMenuItem toolStripMenuItem_20;

	private CheckBox checkBox_0;

	private ContextMenuStrip contextMenuStrip_4;

	private ToolStripMenuItem toolStripMenuItem_21;

	private ToolStripMenuItem toolStripMenuItem_22;

	private TabPage tabPage_0;

	public GroupBox groupBox_0;

	private CheckBox checkBox_1;

	private RadioButton radioButton_0;

	private RadioButton radioButton_1;

	private Label label_0;

	private ComboBox comboBox_0;

	private Label label_1;

	private WebBrowser webBrowser_0;

	private TextBox textBox_0;

	private RadioButton radioButton_2;

	private RadioButton radioButton_3;

	private RadioButton radioButton_4;

	private GroupBox groupBox_1;

	public DateTimePicker dateTimePicker_0;

	private Label label_2;

	private CheckBox checkBox_2;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private CheckBox checkBox_5;

	private CheckBox checkBox_6;

	private CheckBox checkBox_7;

	private RadioButton radioButton_5;

	private CheckBox checkBox_8;

	private CheckBox checkBox_9;

	private GroupBox groupBox_2;

	private RadioButton radioButton_6;

	private RadioButton radioButton_7;

	private RadioButton radioButton_8;

	private GroupBox groupBox_3;

	private RadioButton radioButton_9;

	private RadioButton radioButton_10;

	private RadioButton radioButton_11;

	private RadioButton radioButton_12;

	private RadioButton radioButton_13;

	private GroupBox groupBox_4;

	private CheckBox checkBox_10;

	private NumericUpDown numericUpDown_0;

	private Label label_3;

	private NumericUpDown numericUpDown_1;

	private Label label_4;

	private NumericUpDown numericUpDown_2;

	private Label label_5;

	private NumericUpDown numericUpDown_3;

	private Label label_6;

	private Label label_7;

	private Label label_8;

	private GroupBox groupBox_5;

	private NumericUpDown numericUpDown_4;

	private CheckBox checkBox_11;

	public DateTimePicker dateTimePicker_1;

	private Label label_9;

	private RadioButton radioButton_14;

	private RadioButton radioButton_15;

	private NumericUpDown numericUpDown_5;

	private Label label_10;

	private CheckBox checkBox_12;

	private CheckBox checkBox_13;

	public DateTimePicker dateTimePicker_2;

	public DateTimePicker dateTimePicker_3;

	private Label label_11;

	private Label label_12;

	private NumericUpDown numericUpDown_6;

	private Label label_13;

	private NumericUpDown numericUpDown_7;

	private Label label_14;

	private GroupBox groupBox_6;

	private NumericUpDown numericUpDown_8;

	private Label label_15;

	private RadioButton radioButton_16;

	private RadioButton radioButton_17;

	private Label label_16;

	private GroupBox groupBox_7;

	private Label label_17;

	private ComboBox comboBox_1;

	private Label label_18;

	private ComboBox comboBox_2;

	private Label label_19;

	private NumericUpDown numericUpDown_9;

	private Label label_20;

	private NumericUpDown numericUpDown_10;

	private Label label_21;

	private CheckBox checkBox_14;

	private CheckBox checkBox_15;

	private CheckBox checkBox_16;

	private GroupBox groupBox_8;

	private NumericUpDown numericUpDown_11;

	private Label label_22;

	private RadioButton radioButton_18;

	private RadioButton radioButton_19;

	private Label label_23;

	private GroupBox groupBox_9;

	private Label label_24;

	private ComboBox comboBox_3;

	private Label label_25;

	private ComboBox comboBox_4;

	private Label label_26;

	private NumericUpDown numericUpDown_12;

	private Label label_27;

	private NumericUpDown numericUpDown_13;

	private Label label_28;

	private CheckBox checkBox_17;

	private CheckBox checkBox_18;

	private CheckBox checkBox_19;

	private ComboBox comboBox_5;

	private Label label_29;

	private ComboBox comboBox_6;

	private Label label_30;

	private Label label_31;

	private TabPage tabPage_1;

	public ListBox listBox_0;

	private Splitter splitter_0;

	private Panel panel_1;

	private TextBox textBox_1;

	private Label label_32;

	private TabPage tabPage_2;

	private Panel panel_2;

	private Splitter splitter_1;

	private Splitter splitter_2;

	private Panel panel_3;

	private Panel panel_4;

	private TabControl tabControl_0;

	private TabPage tabPage_3;

	public DataGridView dataGridView_0;

	private TabPage tabPage_4;

	public DataGridView dataGridView_1;

	private TabPage tabPage_5;

	public DataGridView dataGridView_2;

	private TabPage tabPage_6;

	public DataGridView dataGridView_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private Panel panel_5;

	private Label label_33;

	public DataGridView dataGridView_4;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_1;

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

	private TabControl tabControl_1;

	private TabPage tabPage_7;

	public DataGridView dataGridView_5;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_22;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_23;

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

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_78;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_79;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_80;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_81;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_82;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_83;

	private Label label_34;

	private NumericUpDown numericUpDown_14;

	private Label label_35;

	private ContextMenuStrip contextMenuStrip_5;

	private ToolStripMenuItem toolStripMenuItem_23;

	public GForm40(HybridHedgeStrategy hybridHedgeStrategy_1, List<FXSession> list_1, GClass57 gclass57_1, string string_1)
	{
		string_0 = string_1;
		method_5();
		list_0 = list_1;
		hybridHedgeStrategy_0 = hybridHedgeStrategy_1;
		gclass57_0 = gclass57_1;
		method_0();
		bindingSource_0 = new BindingSource();
		bindingSource_1 = new BindingSource();
		bindingSource_2 = new BindingSource();
		bindingSource_0.DataSource = list_1;
		bindingSource_1.DataSource = list_1;
		bindingSource_2.DataSource = list_1;
		comboBox_6.DataSource = bindingSource_0;
		comboBox_5.DataSource = bindingSource_1;
		comboBox_0.DataSource = bindingSource_2;
		comboBox_6.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_6.ValueMember = Class439.smethod_0(-435369967);
		comboBox_5.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_5.ValueMember = Class439.smethod_0(-435369967);
		comboBox_0.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_0.ValueMember = Class439.smethod_0(-435369967);
		GClass30.smethod_10(dataGridView_4);
		GClass30.smethod_10(dataGridView_0);
		GClass30.smethod_10(dataGridView_1);
		GClass30.smethod_10(dataGridView_5);
		GClass30.smethod_10(dataGridView_2);
		if (hybridHedgeStrategy_0 != null)
		{
			checkBox_0.Checked = hybridHedgeStrategy_0.autorun;
			Text = Class439.smethod_0(-435385836) + gclass57_0.method_3(Class439.smethod_0(-435358168)) + Class439.smethod_0(-435406247) + hybridHedgeStrategy_0.label + Class439.smethod_0(-435388342) + gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435406247) + hybridHedgeStrategy_0.connectionsInfo();
			button_0.Enabled = hybridHedgeStrategy_0.status == StrategyStatus.Stopped;
			button_1.Enabled = hybridHedgeStrategy_0.status == StrategyStatus.Running;
			toolStripMenuItem_14.Enabled = hybridHedgeStrategy_0.status == StrategyStatus.Running;
			toolStripMenuItem_7.Enabled = hybridHedgeStrategy_0.status == StrategyStatus.Running;
			if (hybridHedgeStrategy_0.status == StrategyStatus.Running)
			{
				tabPage_0.smethod_0(bool_0: false);
			}
			comboBox_6.SelectedItem = hybridHedgeStrategy_0.FXSession1;
			comboBox_5.SelectedItem = hybridHedgeStrategy_0.FXSession2;
			textBox_0.Text = hybridHedgeStrategy_0.label;
			checkBox_18.Checked = hybridHedgeStrategy_0.CloseWithLimitOrders1;
			checkBox_19.Checked = hybridHedgeStrategy_0.OpenWithLimitOrders1;
			comboBox_4.Text = hybridHedgeStrategy_0.LimitOrdersTypeOpen1;
			comboBox_3.Text = hybridHedgeStrategy_0.LimitOrdersTypeClose1;
			checkBox_17.Checked = hybridHedgeStrategy_0.IgnoreTriggers1;
			numericUpDown_13.Value = hybridHedgeStrategy_0.MaxDelay1;
			numericUpDown_12.Value = hybridHedgeStrategy_0.TTL1;
			radioButton_19.Checked = hybridHedgeStrategy_0.SentMarketIfLimitFails1;
			numericUpDown_11.Value = (decimal)hybridHedgeStrategy_0.VolumeLimit1;
			checkBox_15.Checked = hybridHedgeStrategy_0.CloseWithLimitOrders2;
			checkBox_16.Checked = hybridHedgeStrategy_0.OpenWithLimitOrders2;
			comboBox_2.Text = hybridHedgeStrategy_0.LimitOrdersTypeOpen2;
			comboBox_1.Text = hybridHedgeStrategy_0.LimitOrdersTypeClose2;
			checkBox_14.Checked = hybridHedgeStrategy_0.IgnoreTriggers2;
			numericUpDown_10.Value = hybridHedgeStrategy_0.MaxDelay2;
			numericUpDown_9.Value = hybridHedgeStrategy_0.TTL2;
			radioButton_17.Checked = hybridHedgeStrategy_0.SentMarketIfLimitFails2;
			numericUpDown_8.Value = (decimal)hybridHedgeStrategy_0.VolumeLimit2;
			if (hybridHedgeStrategy_0.openMethod == OpenMethod.OPEN_BOTH)
			{
				radioButton_13.Checked = true;
			}
			if (hybridHedgeStrategy_0.openMethod == OpenMethod.OPEN_1LEG)
			{
				radioButton_12.Checked = true;
			}
			if (hybridHedgeStrategy_0.openMethod == OpenMethod.OPEN_2LEG)
			{
				radioButton_11.Checked = true;
			}
			if (hybridHedgeStrategy_0.openMethod == OpenMethod.OPEN_1LEG_PENDING)
			{
				radioButton_5.Checked = true;
			}
			if (hybridHedgeStrategy_0.openMethod == OpenMethod.OPEN_2LEG_PENDING)
			{
				radioButton_3.Checked = true;
			}
			if (hybridHedgeStrategy_0.openMethod == OpenMethod.TRAIL_1LEG)
			{
				radioButton_10.Checked = true;
			}
			if (hybridHedgeStrategy_0.openMethod == OpenMethod.TRAIL_2LEG)
			{
				radioButton_9.Checked = true;
			}
			if (hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_BOTH)
			{
				radioButton_8.Checked = true;
			}
			if (hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_1LEG)
			{
				radioButton_7.Checked = true;
			}
			if (hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_2LEG)
			{
				radioButton_6.Checked = true;
			}
			if (hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_1LEG_PENDING)
			{
				radioButton_4.Checked = true;
			}
			if (hybridHedgeStrategy_0.closeMethod == CloseMethod.CLOSE_2LEG_PENDING)
			{
				radioButton_2.Checked = true;
			}
			numericUpDown_6.Value = hybridHedgeStrategy_0.TradePause;
			numericUpDown_7.Value = hybridHedgeStrategy_0.OrderLifeTime;
			dateTimePicker_3.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hybridHedgeStrategy_0.TimeToStartTrade.Hours, hybridHedgeStrategy_0.TimeToStartTrade.Minutes, hybridHedgeStrategy_0.TimeToStartTrade.Seconds);
			dateTimePicker_2.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hybridHedgeStrategy_0.TimeToStopTrade.Hours, hybridHedgeStrategy_0.TimeToStopTrade.Minutes, 0);
			dateTimePicker_1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hybridHedgeStrategy_0.TimeToStopClose.Hours, hybridHedgeStrategy_0.TimeToStopClose.Minutes, 0);
			checkBox_13.Checked = hybridHedgeStrategy_0.ApplyTimeSessionForClose;
			numericUpDown_5.Value = hybridHedgeStrategy_0.MaxErrors;
			numericUpDown_3.Value = hybridHedgeStrategy_0.OffsetCalcPeriod;
			numericUpDown_2.Value = hybridHedgeStrategy_0.OffsetCalcInterval;
			numericUpDown_1.Value = hybridHedgeStrategy_0.OffsetCalcMinticks;
			numericUpDown_0.Value = hybridHedgeStrategy_0.OffsetUnits;
			checkBox_10.Checked = hybridHedgeStrategy_0.VerboseToLog;
			checkBox_9.Checked = hybridHedgeStrategy_0.PlaySoundOnOrder;
			checkBox_8.Checked = hybridHedgeStrategy_0.PlaySoundOnOrderRejected;
			checkBox_7.Checked = hybridHedgeStrategy_0.CloseOnMonday;
			checkBox_6.Checked = hybridHedgeStrategy_0.CloseOnTuesday;
			checkBox_5.Checked = hybridHedgeStrategy_0.CloseOnWednesday;
			checkBox_4.Checked = hybridHedgeStrategy_0.CloseOnThursday;
			checkBox_3.Checked = hybridHedgeStrategy_0.CloseOnFriday;
			checkBox_2.Checked = hybridHedgeStrategy_0.CloseOnSaturday;
			dateTimePicker_0.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hybridHedgeStrategy_0.CloseTime.Hours, hybridHedgeStrategy_0.CloseTime.Minutes, 0);
			numericUpDown_14.Value = hybridHedgeStrategy_0.ClosePause;
			checkBox_11.Checked = hybridHedgeStrategy_0.RandomClose;
			numericUpDown_4.Value = hybridHedgeStrategy_0.RandomCloseRange;
			checkBox_12.Checked = hybridHedgeStrategy_0.UseNewsFilter;
			radioButton_14.Checked = hybridHedgeStrategy_0.NewsAction == 1;
			radioButton_15.Checked = hybridHedgeStrategy_0.NewsAction == 0;
			checkBox_1.Checked = hybridHedgeStrategy_0.lockEmulatorEnabled;
			comboBox_0.SelectedItem = hybridHedgeStrategy_0.FastSession;
			radioButton_1.Checked = hybridHedgeStrategy_0.lockIndexOpen == 1;
			foreach (HedgePair pairs in hybridHedgeStrategy_0.PairsList)
			{
				DataGridViewRowCollection rows = dataGridView_4.Rows;
				object[] values = pairs.SplitInfo();
				rows.Add(values);
				method_2(dataGridView_4.RowCount - 1);
			}
			if (hybridHedgeStrategy_0.PairsList.Count > 0)
			{
				dataGridView_4.CurrentCell = dataGridView_4.Rows[0].Cells[0];
				dataGridView_4.Rows[0].Selected = true;
				hedgePair_0 = hybridHedgeStrategy_0.PairsList[0];
			}
			dataGridViewTextBoxColumn_15.DefaultCellStyle.Font = new Font(Class439.smethod_0(-435412168), 8f, FontStyle.Regular);
			dataGridViewTextBoxColumn_16.DefaultCellStyle.Font = new Font(Class439.smethod_0(-435412168), 10f, FontStyle.Regular);
			dataGridViewTextBoxColumn_17.DefaultCellStyle.Font = new Font(Class439.smethod_0(-435412168), 10f, FontStyle.Regular);
			dataGridViewTextBoxColumn_18.DefaultCellStyle.Font = new Font(Class439.smethod_0(-435412168), 10f, FontStyle.Bold);
			dataGridViewTextBoxColumn_19.DefaultCellStyle.Font = new Font(Class439.smethod_0(-435412168), 10f, FontStyle.Bold);
			button_2.Text = ((hybridHedgeStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
			if (hybridHedgeStrategy_0.label != string.Empty)
			{
				GClass30.smethod_4(global::MainForm.string_3 + Class439.smethod_0(-435369029) + hybridHedgeStrategy_0.label, dataGridView_4);
				GClass30.smethod_4(global::MainForm.string_3 + Class439.smethod_0(-435369029) + hybridHedgeStrategy_0.label, dataGridView_0);
				GClass30.smethod_4(global::MainForm.string_3 + Class439.smethod_0(-435369029) + hybridHedgeStrategy_0.label, dataGridView_1);
			}
			if (hybridHedgeStrategy_0.FXSession1Name == string.Empty || hybridHedgeStrategy_0.FXSession2Name == string.Empty)
			{
				tabControl_1.SelectedTab = tabPage_0;
			}
		}
		hybridHedgeStrategy_0.PendingDeals.Updated = true;
		hybridHedgeStrategy_0.RejectedDeals.Updated = true;
		GClass17.smethod_1(button_3);
		button_3.Enabled = false;
		webBrowser_0.Navigating += Class466.class466_0.method_0;
	}

	private void method_0()
	{
		checkBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369125));
		button_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369135));
		button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369169));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369179));
		tabPage_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369165));
		tabPage_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369207));
		tabPage_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369209));
		label_31.Text = gclass57_0.method_3(Class439.smethod_0(-435358168));
		label_30.Text = gclass57_0.method_3(Class439.smethod_0(-435332875)) + Class439.smethod_0(-435369081);
		label_29.Text = gclass57_0.method_3(Class439.smethod_0(-435332875)) + Class439.smethod_0(-435369060);
		groupBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435329614));
		checkBox_19.Text = gclass57_0.method_3(Class439.smethod_0(-435369408));
		checkBox_18.Text = gclass57_0.method_3(Class439.smethod_0(-435369378));
		groupBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435358146));
		label_25.Text = gclass57_0.method_3(Class439.smethod_0(-435332926));
		label_24.Text = gclass57_0.method_3(Class439.smethod_0(-435332904));
		label_28.Text = gclass57_0.method_3(Class439.smethod_0(-435369097));
		label_23.Text = gclass57_0.method_3(Class439.smethod_0(-435332906));
		radioButton_19.Text = gclass57_0.method_3(Class439.smethod_0(-435332948));
		radioButton_18.Text = gclass57_0.method_3(Class439.smethod_0(-435332934));
		checkBox_17.Text = gclass57_0.method_3(Class439.smethod_0(-435332944));
		label_26.Text = gclass57_0.method_3(Class439.smethod_0(-435369139));
		groupBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435329788));
		checkBox_16.Text = gclass57_0.method_3(Class439.smethod_0(-435369408));
		checkBox_15.Text = gclass57_0.method_3(Class439.smethod_0(-435369378));
		groupBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435358146));
		label_18.Text = gclass57_0.method_3(Class439.smethod_0(-435332926));
		label_17.Text = gclass57_0.method_3(Class439.smethod_0(-435332904));
		label_21.Text = gclass57_0.method_3(Class439.smethod_0(-435369097));
		label_16.Text = gclass57_0.method_3(Class439.smethod_0(-435332906));
		radioButton_17.Text = gclass57_0.method_3(Class439.smethod_0(-435332948));
		radioButton_16.Text = gclass57_0.method_3(Class439.smethod_0(-435332934));
		checkBox_14.Text = gclass57_0.method_3(Class439.smethod_0(-435332944));
		label_19.Text = gclass57_0.method_3(Class439.smethod_0(-435369139));
		groupBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435332978));
		radioButton_13.Text = gclass57_0.method_3(Class439.smethod_0(-435332988));
		radioButton_12.Text = gclass57_0.method_3(Class439.smethod_0(-435332974));
		radioButton_11.Text = gclass57_0.method_3(Class439.smethod_0(-435333016));
		radioButton_5.Text = gclass57_0.method_3(Class439.smethod_0(-435333018));
		radioButton_3.Text = gclass57_0.method_3(Class439.smethod_0(-435332996));
		radioButton_10.Text = gclass57_0.method_3(Class439.smethod_0(-435333046)) + Class439.smethod_0(-435369081);
		radioButton_9.Text = gclass57_0.method_3(Class439.smethod_0(-435333046)) + Class439.smethod_0(-435369060);
		groupBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435333056));
		radioButton_8.Text = gclass57_0.method_3(Class439.smethod_0(-435333026));
		radioButton_7.Text = gclass57_0.method_3(Class439.smethod_0(-435333036));
		radioButton_6.Text = gclass57_0.method_3(Class439.smethod_0(-435333086));
		radioButton_4.Text = gclass57_0.method_3(Class439.smethod_0(-435333064));
		radioButton_2.Text = gclass57_0.method_3(Class439.smethod_0(-435333066));
		label_22.Text = gclass57_0.method_3(Class439.smethod_0(-435333108));
		label_15.Text = gclass57_0.method_3(Class439.smethod_0(-435333108));
		groupBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435329774));
		label_12.Text = gclass57_0.method_3(Class439.smethod_0(-435369217));
		label_11.Text = gclass57_0.method_3(Class439.smethod_0(-435369227));
		checkBox_13.Text = gclass57_0.method_3(Class439.smethod_0(-435333094));
		label_10.Text = gclass57_0.method_3(Class439.smethod_0(-435333104));
		label_14.Text = gclass57_0.method_3(Class439.smethod_0(-435369277));
		label_13.Text = gclass57_0.method_3(Class439.smethod_0(-435369255));
		checkBox_12.Text = gclass57_0.method_3(Class439.smethod_0(-435368552));
		radioButton_15.Text = gclass57_0.method_3(Class439.smethod_0(-435368554));
		radioButton_14.Text = gclass57_0.method_3(Class439.smethod_0(-435368596));
		groupBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369257));
		label_8.Text = gclass57_0.method_3(Class439.smethod_0(-435369299));
		label_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369295));
		label_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369340));
		checkBox_10.Text = gclass57_0.method_3(Class439.smethod_0(-435366340));
		label_3.Text = gclass57_0.method_3(Class439.smethod_0(-435332114));
		groupBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369438));
		checkBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369416));
		checkBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369418));
		checkBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369460));
		checkBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369446));
		checkBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369456));
		checkBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368466));
		label_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368476));
		checkBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435332124));
		checkBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435332110));
		dataGridViewCheckBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368514));
		dataGridViewCheckBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435369257));
		dataGridViewTextBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358168));
		dataGridViewTextBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_5.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_6.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_7.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368679));
		dataGridViewTextBoxColumn_8.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435329813));
		dataGridViewTextBoxColumn_9.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368671)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_10.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368671)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_11.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435329636)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_12.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435329636)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_13.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332152)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_14.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332152)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_15.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435329853));
		dataGridViewTextBoxColumn_16.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368793)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_17.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368793)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_18.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368771)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_19.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368771)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_20.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332154)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_21.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332154)) + Class439.smethod_0(-435369060);
		label_33.Text = gclass57_0.method_3(Class439.smethod_0(-435332132));
		tabPage_3.Text = gclass57_0.method_3(Class439.smethod_0(-435332182));
		tabPage_4.Text = gclass57_0.method_3(Class439.smethod_0(-435332192));
		tabPage_5.Text = gclass57_0.method_3(Class439.smethod_0(-435332162));
		tabPage_7.Text = gclass57_0.method_3(Class439.smethod_0(-435332172));
		tabPage_6.Text = gclass57_0.method_3(Class439.smethod_0(-435332222));
		dataGridViewTextBoxColumn_49.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332200));
		dataGridViewTextBoxColumn_50.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332202));
		dataGridViewTextBoxColumn_51.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358175));
		dataGridViewTextBoxColumn_52.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332244));
		dataGridViewTextBoxColumn_53.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435369079));
		dataGridViewTextBoxColumn_54.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_55.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_56.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_57.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_60.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_61.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_62.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_64.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332200));
		dataGridViewTextBoxColumn_65.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332202));
		dataGridViewTextBoxColumn_66.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358175));
		dataGridViewTextBoxColumn_67.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332244));
		dataGridViewTextBoxColumn_68.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435369079));
		dataGridViewTextBoxColumn_69.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_70.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_71.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_72.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_75.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_76.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_77.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368476));
		dataGridViewTextBoxColumn_78.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_79.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368913));
		dataGridViewTextBoxColumn_81.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368923));
		dataGridViewTextBoxColumn_82.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368909));
		dataGridViewTextBoxColumn_83.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_23.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332200));
		dataGridViewTextBoxColumn_24.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332202));
		dataGridViewTextBoxColumn_25.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358175));
		dataGridViewTextBoxColumn_26.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332244));
		dataGridViewTextBoxColumn_27.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435369079));
		dataGridViewTextBoxColumn_28.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_29.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_30.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_31.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_32.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_33.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_34.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_36.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332200));
		dataGridViewTextBoxColumn_37.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332202));
		dataGridViewTextBoxColumn_38.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358175));
		dataGridViewTextBoxColumn_39.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332244));
		dataGridViewTextBoxColumn_40.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435369079));
		dataGridViewTextBoxColumn_41.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_42.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_43.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_44.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_45.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_46.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_47.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332251));
		dataGridViewTextBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332237));
		toolStripMenuItem_0.Text = gclass57_0.method_3(Class439.smethod_0(-435332279));
		toolStripMenuItem_1.Text = gclass57_0.method_3(Class439.smethod_0(-435416506));
		toolStripMenuItem_2.Text = gclass57_0.method_3(Class439.smethod_0(-435332281));
		toolStripMenuItem_3.Text = gclass57_0.method_3(Class439.smethod_0(-435416458));
		toolStripMenuItem_4.Text = gclass57_0.method_3(Class439.smethod_0(-435390404));
		toolStripMenuItem_5.Text = gclass57_0.method_3(Class439.smethod_0(-435332259));
		toolStripMenuItem_6.Text = gclass57_0.method_3(Class439.smethod_0(-435332309));
		toolStripMenuItem_7.Text = gclass57_0.method_3(Class439.smethod_0(-435332319));
		toolStripMenuItem_8.Text = gclass57_0.method_3(Class439.smethod_0(-435332289));
		toolStripMenuItem_10.Text = gclass57_0.method_3(Class439.smethod_0(-435332299));
		toolStripMenuItem_11.Text = gclass57_0.method_3(Class439.smethod_0(-435332349));
		toolStripMenuItem_12.Text = gclass57_0.method_3(Class439.smethod_0(-435332327));
		checkBox_11.Text = gclass57_0.method_3(Class439.smethod_0(-435332329));
		label_32.Text = gclass57_0.method_3(Class439.smethod_0(-435368636));
		toolStripMenuItem_18.Text = gclass57_0.method_3(Class439.smethod_0(-435368019));
		toolStripMenuItem_20.Text = gclass57_0.method_3(Class439.smethod_0(-435368005));
		toolStripMenuItem_19.Text = gclass57_0.method_3(Class439.smethod_0(-435368015));
		toolStripMenuItem_22.Text = gclass57_0.method_3(Class439.smethod_0(-435332371));
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		if (comboBox_6.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368095), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (comboBox_5.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368075), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (GClass30.smethod_1(textBox_0.Text))
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368103)), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (checkBox_1.Checked && comboBox_0.SelectedItem == null)
		{
			MessageBox.Show(Class439.smethod_0(-435332357), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		hybridHedgeStrategy_0.autorun = checkBox_0.Checked;
		hybridHedgeStrategy_0.label = textBox_0.Text;
		hybridHedgeStrategy_0.FXSession1 = (FXSession)comboBox_6.SelectedItem;
		hybridHedgeStrategy_0.FXSession1Name = hybridHedgeStrategy_0.FXSession1.SessionName;
		hybridHedgeStrategy_0.FXSession2 = (FXSession)comboBox_5.SelectedItem;
		hybridHedgeStrategy_0.FXSession2Name = hybridHedgeStrategy_0.FXSession2.SessionName;
		hybridHedgeStrategy_0.CloseWithLimitOrders1 = checkBox_18.Checked;
		hybridHedgeStrategy_0.OpenWithLimitOrders1 = checkBox_19.Checked;
		hybridHedgeStrategy_0.LimitOrdersTypeClose1 = comboBox_3.Text;
		hybridHedgeStrategy_0.LimitOrdersTypeOpen1 = comboBox_4.Text;
		hybridHedgeStrategy_0.IgnoreTriggers1 = checkBox_17.Checked;
		hybridHedgeStrategy_0.MaxDelay1 = (int)numericUpDown_13.Value;
		hybridHedgeStrategy_0.TTL1 = (int)numericUpDown_12.Value;
		hybridHedgeStrategy_0.SentMarketIfLimitFails1 = radioButton_19.Checked;
		hybridHedgeStrategy_0.VolumeLimit1 = (double)numericUpDown_11.Value;
		hybridHedgeStrategy_0.CloseWithLimitOrders2 = checkBox_15.Checked;
		hybridHedgeStrategy_0.OpenWithLimitOrders2 = checkBox_16.Checked;
		hybridHedgeStrategy_0.LimitOrdersTypeOpen2 = comboBox_2.Text;
		hybridHedgeStrategy_0.LimitOrdersTypeClose2 = comboBox_1.Text;
		hybridHedgeStrategy_0.IgnoreTriggers2 = checkBox_14.Checked;
		hybridHedgeStrategy_0.MaxDelay2 = (int)numericUpDown_10.Value;
		hybridHedgeStrategy_0.TTL2 = (int)numericUpDown_9.Value;
		hybridHedgeStrategy_0.SentMarketIfLimitFails2 = radioButton_17.Checked;
		hybridHedgeStrategy_0.VolumeLimit2 = (double)numericUpDown_8.Value;
		if (radioButton_13.Checked)
		{
			hybridHedgeStrategy_0.openMethod = OpenMethod.OPEN_BOTH;
		}
		if (radioButton_12.Checked)
		{
			hybridHedgeStrategy_0.openMethod = OpenMethod.OPEN_1LEG;
		}
		if (radioButton_11.Checked)
		{
			hybridHedgeStrategy_0.openMethod = OpenMethod.OPEN_2LEG;
		}
		if (radioButton_5.Checked)
		{
			hybridHedgeStrategy_0.openMethod = OpenMethod.OPEN_1LEG_PENDING;
		}
		if (radioButton_3.Checked)
		{
			hybridHedgeStrategy_0.openMethod = OpenMethod.OPEN_2LEG_PENDING;
		}
		if (radioButton_10.Checked)
		{
			hybridHedgeStrategy_0.openMethod = OpenMethod.TRAIL_1LEG;
		}
		if (radioButton_9.Checked)
		{
			hybridHedgeStrategy_0.openMethod = OpenMethod.TRAIL_2LEG;
		}
		if (radioButton_8.Checked)
		{
			hybridHedgeStrategy_0.closeMethod = CloseMethod.CLOSE_BOTH;
		}
		if (radioButton_7.Checked)
		{
			hybridHedgeStrategy_0.closeMethod = CloseMethod.CLOSE_1LEG;
		}
		if (radioButton_6.Checked)
		{
			hybridHedgeStrategy_0.closeMethod = CloseMethod.CLOSE_2LEG;
		}
		if (radioButton_4.Checked)
		{
			hybridHedgeStrategy_0.closeMethod = CloseMethod.CLOSE_1LEG_PENDING;
		}
		if (radioButton_2.Checked)
		{
			hybridHedgeStrategy_0.closeMethod = CloseMethod.CLOSE_2LEG_PENDING;
		}
		hybridHedgeStrategy_0.TradePause = (int)numericUpDown_6.Value;
		hybridHedgeStrategy_0.OrderLifeTime = (int)numericUpDown_7.Value;
		hybridHedgeStrategy_0.TimeToStartTrade = new TimeSpan(0, dateTimePicker_3.Value.Hour, dateTimePicker_3.Value.Minute, dateTimePicker_3.Value.Second);
		hybridHedgeStrategy_0.TimeToStopTrade = new TimeSpan(0, dateTimePicker_2.Value.Hour, dateTimePicker_2.Value.Minute, 0);
		hybridHedgeStrategy_0.TimeToStopClose = new TimeSpan(0, dateTimePicker_1.Value.Hour, dateTimePicker_1.Value.Minute, 0);
		hybridHedgeStrategy_0.ApplyTimeSessionForClose = checkBox_13.Checked;
		hybridHedgeStrategy_0.MaxErrors = (int)numericUpDown_5.Value;
		hybridHedgeStrategy_0.OffsetCalcPeriod = (int)numericUpDown_3.Value;
		hybridHedgeStrategy_0.OffsetCalcInterval = (int)numericUpDown_2.Value;
		hybridHedgeStrategy_0.OffsetCalcMinticks = (int)numericUpDown_1.Value;
		hybridHedgeStrategy_0.OffsetUnits = (int)numericUpDown_0.Value;
		hybridHedgeStrategy_0.VerboseToLog = checkBox_10.Checked;
		hybridHedgeStrategy_0.PlaySoundOnOrder = checkBox_9.Checked;
		hybridHedgeStrategy_0.PlaySoundOnOrderRejected = checkBox_8.Checked;
		hybridHedgeStrategy_0.CloseOnMonday = checkBox_7.Checked;
		hybridHedgeStrategy_0.CloseOnTuesday = checkBox_6.Checked;
		hybridHedgeStrategy_0.CloseOnWednesday = checkBox_5.Checked;
		hybridHedgeStrategy_0.CloseOnThursday = checkBox_4.Checked;
		hybridHedgeStrategy_0.CloseOnFriday = checkBox_3.Checked;
		hybridHedgeStrategy_0.CloseOnSaturday = checkBox_2.Checked;
		hybridHedgeStrategy_0.CloseTime = new TimeSpan(0, dateTimePicker_0.Value.Hour, dateTimePicker_0.Value.Minute, 0);
		hybridHedgeStrategy_0.ClosePause = (int)numericUpDown_14.Value;
		hybridHedgeStrategy_0.RandomClose = checkBox_11.Checked;
		hybridHedgeStrategy_0.RandomCloseRange = (int)numericUpDown_4.Value;
		hybridHedgeStrategy_0.UseNewsFilter = checkBox_12.Checked;
		hybridHedgeStrategy_0.NewsAction = (radioButton_14.Checked ? 1 : 0);
		hybridHedgeStrategy_0.lockEmulatorEnabled = checkBox_1.Checked;
		if (checkBox_1.Checked)
		{
			hybridHedgeStrategy_0.FastSession = (FXSession)comboBox_0.SelectedItem;
			hybridHedgeStrategy_0.FastSessionName = hybridHedgeStrategy_0.FastSession.SessionName;
			hybridHedgeStrategy_0.lockIndexOpen = (radioButton_1.Checked ? 1 : 2);
		}
		GClass17.smethod_1(button_3);
		button_3.Enabled = false;
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		if (hybridHedgeStrategy_0.status == StrategyStatus.Running)
		{
			hybridHedgeStrategy_0.stop();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
			button_1.Enabled = false;
			toolStripMenuItem_14.Enabled = false;
			toolStripMenuItem_7.Enabled = false;
			button_0.Enabled = true;
			tabPage_0.smethod_0(bool_0: true);
		}
		else if (hybridHedgeStrategy_0.status == StrategyStatus.Stopped && (!button_3.Enabled || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368374)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes))
		{
			hybridHedgeStrategy_0.start();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369043));
			button_0.Enabled = false;
			button_1.Enabled = true;
			toolStripMenuItem_14.Enabled = true;
			toolStripMenuItem_7.Enabled = true;
			tabPage_0.smethod_0(bool_0: false);
		}
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null && new GForm9(hybridHedgeStrategy_0, hedgePair_0, gclass57_0, string_0).ShowDialog() == DialogResult.OK)
		{
			method_1(dataGridView_4.SelectedRows[0].Index);
		}
	}

	private void method_1(int int_4)
	{
		if (int_4 >= 0)
		{
			string text = Class439.smethod_0(-435409158);
			if (hybridHedgeStrategy_0.PairsList[int_4].slippInputMethod == SlippageInputMethod.simPercents)
			{
				text = Class439.smethod_0(-435393536);
			}
			string text2 = Class439.smethod_0(-435409158);
			if (hybridHedgeStrategy_0.PairsList[int_4].diffInputMethod == DiffInputMethod.dimCurrency)
			{
				text2 = Class439.smethod_0(-435391441);
			}
			if (hybridHedgeStrategy_0.PairsList[int_4].diffInputMethod == DiffInputMethod.dimPercents)
			{
				text2 = Class439.smethod_0(-435393536);
			}
			dataGridView_4.Rows[int_4].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].Enabled;
			dataGridView_4.Rows[int_4].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].RecalcOffsets;
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_2.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].PairLabel;
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_3.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].SymbolNameOn1;
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_4.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].SymbolNameOn2;
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].Lots1.ToString(Class439.smethod_0(-435410649));
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].Lots2.ToString(Class439.smethod_0(-435410649));
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].DiffToOpen.ToString(text2);
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_8.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].DiffToClose.ToString(text2);
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_9.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].SlippageOpen1.ToString(text);
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_10.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].SlippageOpen2.ToString(text);
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].MaxSpread1.ToString(Class439.smethod_0(-435409158));
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_12.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].MaxSpread2.ToString(Class439.smethod_0(-435409158));
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_13.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].MinSpread1.ToString(Class439.smethod_0(-435409158));
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_14.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].MinSpread2.ToString(Class439.smethod_0(-435409158));
			dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_15.DisplayIndex].Value = hybridHedgeStrategy_0.PairsList[int_4].Offset.ToString(Class439.smethod_0(-435409158));
		}
	}

	private void method_2(int int_4)
	{
		dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_3.DisplayIndex].ReadOnly = true;
		dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_4.DisplayIndex].ReadOnly = true;
		dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_16.Index].ReadOnly = true;
		dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_17.Index].ReadOnly = true;
		dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_18.Index].ReadOnly = true;
		dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_19.Index].ReadOnly = true;
		dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_20.Index].ReadOnly = true;
		dataGridView_4.Rows[int_4].Cells[dataGridViewTextBoxColumn_21.Index].ReadOnly = true;
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null && MessageBox.Show(Class439.smethod_0(-435332438), Class439.smethod_0(-435332450), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			HedgePair hedgePair = new HedgePair(hedgePair_0);
			hedgePair.Enabled = false;
			if (dataGridView_4.SelectedRows.Count != 0)
			{
				int index = dataGridView_4.SelectedRows[0].Index;
				DataGridViewRowCollection rows = dataGridView_4.Rows;
				int rowIndex = index + 1;
				object[] values = hedgePair.SplitInfo();
				rows.Insert(rowIndex, values);
				method_2(index + 1);
				hybridHedgeStrategy_0.PairsList.Insert(index + 1, hedgePair);
			}
		}
	}

	private void toolStripMenuItem_3_Click(object sender, EventArgs e)
	{
		HedgePair hedgePair = new HedgePair();
		if (new GForm9(hybridHedgeStrategy_0, hedgePair, gclass57_0, string_0).ShowDialog() == DialogResult.OK)
		{
			DataGridViewRowCollection rows = dataGridView_4.Rows;
			object[] values = hedgePair.SplitInfo();
			rows.Add(values);
			method_2(dataGridView_4.RowCount - 1);
			hybridHedgeStrategy_0.PairsList.Add(hedgePair);
			int index = hybridHedgeStrategy_0.PairsList.Count - 1;
			dataGridView_4.CurrentCell = dataGridView_4.Rows[index].Cells[0];
			dataGridView_4.Rows[index].Selected = true;
			hedgePair_0 = hybridHedgeStrategy_0.PairsList[index];
		}
	}

	private void toolStripMenuItem_4_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 == null || MessageBox.Show(Class439.smethod_0(-435332504), Class439.smethod_0(-435332450), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes || dataGridView_4.SelectedRows.Count == 0)
		{
			return;
		}
		int num = dataGridView_4.SelectedRows[0].Index;
		dataGridView_4.Rows.RemoveAt(num);
		hybridHedgeStrategy_0.PairsList.Remove(hedgePair_0);
		hedgePair_0 = null;
		if (hybridHedgeStrategy_0.PairsList.Count > 0)
		{
			if (num > hybridHedgeStrategy_0.PairsList.Count - 1)
			{
				num = hybridHedgeStrategy_0.PairsList.Count - 1;
			}
			dataGridView_4.CurrentCell = dataGridView_4.Rows[num].Cells[0];
			dataGridView_4.Rows[num].Selected = true;
			hedgePair_0 = hybridHedgeStrategy_0.PairsList[num];
		}
	}

	private void toolStripMenuItem_5_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null)
		{
			hedgePair_0.Blocked = false;
			hedgePair_0.errorCounter1 = 0;
			hedgePair_0.errorCounter2 = 0;
		}
	}

	private void toolStripMenuItem_6_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null)
		{
			if (hedgePair_0.PairLabel == string.Empty)
			{
				MessageBox.Show(Class439.smethod_0(-435332515));
			}
			else if (new GForm45(hedgePair_0.sRecorder).ShowDialog() == DialogResult.OK)
			{
				hedgePair_0.sRecorder.Records.Clear();
			}
		}
	}

	private void toolStripMenuItem_7_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null)
		{
			hybridHedgeStrategy_0.CloseAllDealsForPair(hedgePair_0);
		}
	}

	private void toolStripMenuItem_8_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null)
		{
			hybridHedgeStrategy_0.openDealManually(hedgePair_0);
		}
	}

	private void toolStripMenuItem_10_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null && new GForm31(hedgePair_0, gclass57_0).ShowDialog() == DialogResult.OK)
		{
			hedgePair_0.lstOCLayers.Sort(Class466.class466_0.method_1);
		}
	}

	private void toolStripMenuItem_11_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null)
		{
			hedgePair_0.MaxDiff1 = -2147483648.0;
			hedgePair_0.MaxDiff2 = -2147483648.0;
		}
	}

	private void toolStripMenuItem_12_Click(object sender, EventArgs e)
	{
		if (hedgePair_0 != null)
		{
			hedgePair_0.ProfitableDealsNumber = 0;
		}
	}

	private void toolStripMenuItem_0_Click(object sender, EventArgs e)
	{
	}

	private void dataGridView_4_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (hedgePair_0 == null)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= hybridHedgeStrategy_0.PairsList.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewTextBoxColumn_2.DisplayIndex)
			{
				if (!dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString().smethod_7())
				{
					hybridHedgeStrategy_0.PairsList[num].PairLabel = dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString();
				}
				else
				{
					MessageBox.Show(Class439.smethod_0(-435329362));
					dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value = hybridHedgeStrategy_0.PairsList[num].PairLabel;
				}
			}
			if (columnIndex == dataGridViewTextBoxColumn_5.DisplayIndex)
			{
				double lots = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				hybridHedgeStrategy_0.PairsList[num].Lots1 = lots;
			}
			if (columnIndex == dataGridViewTextBoxColumn_6.DisplayIndex)
			{
				double lots2 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				hybridHedgeStrategy_0.PairsList[num].Lots2 = lots2;
			}
			if (columnIndex == dataGridViewTextBoxColumn_7.DisplayIndex)
			{
				hybridHedgeStrategy_0.PairsList[num].DiffToOpen = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_8.DisplayIndex)
			{
				hybridHedgeStrategy_0.PairsList[num].DiffToClose = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_9.DisplayIndex)
			{
				hybridHedgeStrategy_0.PairsList[num].SlippageOpen1 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_10.DisplayIndex)
			{
				hybridHedgeStrategy_0.PairsList[num].SlippageOpen2 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_11.DisplayIndex)
			{
				hybridHedgeStrategy_0.PairsList[num].MaxSpread1 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_12.DisplayIndex)
			{
				hybridHedgeStrategy_0.PairsList[num].MaxSpread2 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_13.DisplayIndex)
			{
				hybridHedgeStrategy_0.PairsList[num].MinSpread1 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_14.DisplayIndex)
			{
				hybridHedgeStrategy_0.PairsList[num].MinSpread2 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex != dataGridViewTextBoxColumn_15.DisplayIndex)
			{
				return;
			}
			hybridHedgeStrategy_0.PairsList[num].Offset = int.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			if (!(hybridHedgeStrategy_0.PairsList[num].offsetGroup != string.Empty))
			{
				return;
			}
			foreach (HedgePair pairs in hybridHedgeStrategy_0.PairsList)
			{
				if (pairs != hybridHedgeStrategy_0.PairsList[num] && pairs.offsetGroup == hybridHedgeStrategy_0.PairsList[num].offsetGroup)
				{
					pairs.Offset = hybridHedgeStrategy_0.PairsList[num].Offset;
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(Class439.smethod_0(-435331645) + ex.Message, Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private bool method_3(HedgePair hedgePair_1, Color color_0, ref Color color_1, ref Color color_2, ref Color color_3, ref Color color_4, ref Color color_5)
	{
		bool result = false;
		if (hedgePair_1.CurrSpread1 > hedgePair_1.MaxSpread1 && color_1 != Color.Red)
		{
			color_1 = Color.Red;
			result = true;
		}
		else if (hedgePair_1.CurrSpread1 <= hedgePair_1.MaxSpread1 && color_1 != color_0)
		{
			color_1 = color_0;
			result = true;
		}
		if (hedgePair_1.CurrSpread2 > hedgePair_1.MaxSpread2 && color_2 != Color.Red)
		{
			color_2 = Color.Red;
			result = true;
		}
		else if (hedgePair_1.CurrSpread2 <= hedgePair_1.MaxSpread2 && color_2 != color_0)
		{
			color_2 = color_0;
			result = true;
		}
		if (hedgePair_1.Blocked && color_3 != Color.Red)
		{
			color_3 = Color.Red;
			result = true;
		}
		else if (!hedgePair_1.Blocked && color_3 != color_0)
		{
			color_3 = color_0;
			result = true;
		}
		if (hedgePair_1.offsetGroup != string.Empty)
		{
			foreach (OffsetGroup offsetGroup in hybridHedgeStrategy_0.OffsetGroupList)
			{
				if (offsetGroup.Name == hedgePair_1.offsetGroup && color_5 != offsetGroup.color)
				{
					color_5 = offsetGroup.color;
					result = true;
				}
			}
		}
		else if (color_5 != color_0)
		{
			color_5 = color_0;
			result = true;
		}
		if (hedgePair_1.ShowProfitIndicator)
		{
			double num = 155.0;
			int num2 = 5;
			if (hedgePair_1.ProfitableDealsNumber > 0)
			{
				int num3 = Convert.ToInt32(num / (double)num2 * (double)Math.Min(hedgePair_1.ProfitableDealsNumber, num2));
				Color color = Color.FromArgb(0, 100 + num3, 0);
				if (color != color_4)
				{
					color_4 = color;
					result = true;
				}
			}
			else if (hedgePair_1.ProfitableDealsNumber < 0)
			{
				int num4 = Convert.ToInt32(num / (double)num2 * (double)Math.Min(Math.Abs(hedgePair_1.ProfitableDealsNumber), num2));
				Color color2 = Color.FromArgb(100 + num4, 0, 0);
				if (color2 != color_4)
				{
					color_4 = color2;
					result = true;
				}
			}
			else
			{
				color_4 = color_0;
			}
		}
		else
		{
			color_4 = color_0;
		}
		return result;
	}

	private void method_4()
	{
		try
		{
			for (int i = 0; i < hybridHedgeStrategy_0.PairsList.Count; i++)
			{
				Color color_ = dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Style.BackColor;
				Color color_2 = dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_12.DisplayIndex].Style.BackColor;
				Color color_3 = dataGridView_4.Rows[i].Cells[0].Style.BackColor;
				Color color_4 = dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Style.BackColor;
				Color color_5 = dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_15.DisplayIndex].Style.BackColor;
				Color color_6 = ((dataGridView_4.SelectedRows[0].Index == i) ? SystemColors.Highlight : Color.White);
				if (method_3(hybridHedgeStrategy_0.PairsList[i], color_6, ref color_, ref color_2, ref color_3, ref color_4, ref color_5))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Style.BackColor = color_;
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Style.SelectionBackColor = color_;
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_12.DisplayIndex].Style.BackColor = color_2;
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_12.DisplayIndex].Style.SelectionBackColor = color_2;
					dataGridView_4.Rows[i].Cells[0].Style.SelectionBackColor = color_3;
					dataGridView_4.Rows[i].Cells[0].Style.BackColor = color_3;
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Style.BackColor = color_4;
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Style.SelectionBackColor = color_4;
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_15.DisplayIndex].Style.BackColor = color_5;
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_15.DisplayIndex].Style.SelectionBackColor = color_5;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void dataGridView_4_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
	{
		if (dataGridView_4.SelectedRows.Count != 0)
		{
			method_4();
		}
	}

	private void dataGridView_4_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
		{
			if (dataGridView_4.SelectedRows.Count == 0)
			{
				return;
			}
			int index = dataGridView_4.SelectedRows[0].Index;
			try
			{
				if (index >= 0 && (hedgePair_0 == null || hedgePair_0 != hybridHedgeStrategy_0.PairsList[index]))
				{
					hedgePair_0 = hybridHedgeStrategy_0.PairsList[index];
					for (int i = 0; i < hybridHedgeStrategy_0.OpenedDeals.Count; i++)
					{
						if (hybridHedgeStrategy_0.OpenedDeals[i].hedgePair_0 == hedgePair_0)
						{
							dataGridView_0.Rows[i].Selected = true;
							dataGridView_0.CurrentCell = dataGridView_0.Rows[i].Cells[0];
							break;
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}
		if (e.KeyCode == Keys.Delete)
		{
			toolStripMenuItem_4_Click(null, EventArgs.Empty);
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

	private void GForm40_FormClosed(object sender, FormClosedEventArgs e)
	{
		if (hybridHedgeStrategy_0 != null && hybridHedgeStrategy_0.label != string.Empty)
		{
			GClass30.smethod_2(global::MainForm.string_3 + Class439.smethod_0(-435369029) + hybridHedgeStrategy_0.label, dataGridView_4);
			GClass30.smethod_2(global::MainForm.string_3 + Class439.smethod_0(-435369029) + hybridHedgeStrategy_0.label, dataGridView_0);
			GClass30.smethod_2(global::MainForm.string_3 + Class439.smethod_0(-435369029) + hybridHedgeStrategy_0.label, dataGridView_1);
		}
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368436)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			if (hybridHedgeStrategy_0.status != 0)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435331595)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			hybridHedgeStrategy_0.WriteLog(Class439.smethod_0(-435331627));
			hybridHedgeStrategy_0.CloseAllPositions();
		}
	}

	private void toolStripMenuItem_13_Click(object sender, EventArgs e)
	{
		int num = dataGridView_0.SelectedRows[0].Index;
		if (num < 0 || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435331712)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		hybridHedgeStrategy_0.OpenedDeals.RemoveAt(num);
		hybridHedgeStrategy_0.OpenedDeals.Updated = true;
		if (hybridHedgeStrategy_0.OpenedDeals.Count > 0)
		{
			if (num > hybridHedgeStrategy_0.OpenedDeals.Count - 1)
			{
				num = hybridHedgeStrategy_0.OpenedDeals.Count - 1;
			}
			dataGridView_0.CurrentCell = dataGridView_0.Rows[num].Cells[0];
			dataGridView_0.Rows[num].Selected = true;
		}
		int_0 = -1;
	}

	private void toolStripMenuItem_14_Click(object sender, EventArgs e)
	{
		int index = dataGridView_0.SelectedRows[0].Index;
		if (index >= 0)
		{
			hybridHedgeStrategy_0.WriteLog(Class439.smethod_0(-435331682) + hybridHedgeStrategy_0.OpenedDeals[index].string_12);
			GClass78 gClass = hybridHedgeStrategy_0.OpenedDeals[index];
			if (gClass.hedgePair_0.EmulatorMode)
			{
				hybridHedgeStrategy_0.WriteLog(Class439.smethod_0(-435330609) + gClass.string_12 + Class439.smethod_0(-435326131));
				gClass.method_14(hybridHedgeStrategy_0, bool_4: false);
				hybridHedgeStrategy_0.OpenedDeals.Remove(gClass);
				hybridHedgeStrategy_0.OpenedDeals.Updated = true;
				hybridHedgeStrategy_0.ClosedDeals.Add(gClass);
				hybridHedgeStrategy_0.AddDealToSummary(gClass);
			}
			else
			{
				gClass.bool_0 = true;
				gClass.method_15(hybridHedgeStrategy_0);
			}
		}
	}

	private void toolStripMenuItem_15_Click(object sender, EventArgs e)
	{
		int index = dataGridView_0.SelectedRows[0].Index;
		if (index >= 0 && MessageBox.Show(Class439.smethod_0(-435331720), Class439.smethod_0(-435331803), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			GClass78 gClass = hybridHedgeStrategy_0.OpenedDeals[index];
			gClass.dateTime_2 = DateTime.Now;
			gClass.dateTime_3 = DateTime.Now;
			hybridHedgeStrategy_0.OpenedDeals.Remove(gClass);
			hybridHedgeStrategy_0.OpenedDeals.Updated = true;
			hybridHedgeStrategy_0.ClosedDeals.Add(gClass);
			hybridHedgeStrategy_0.AddDealToSummary(gClass);
			int_0 = -1;
		}
	}

	private void toolStripMenuItem_18_Click(object sender, EventArgs e)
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
			MessageBox.Show(Class439.smethod_0(-435331788) + ex.Message);
		}
	}

	private void toolStripMenuItem_19_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < listBox_0.Items.Count; i++)
		{
			listBox_0.SetSelected(i, value: true);
		}
	}

	private void toolStripMenuItem_20_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Class439.smethod_0(-435331866), Class439.smethod_0(-435331803), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			Task.Factory.StartNew(method_6);
		}
	}

	private void comboBox_6_TextChanged(object sender, EventArgs e)
	{
		button_3.Enabled = true;
		GClass17.smethod_0(button_3);
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Class439.smethod_0(-435331884), Class439.smethod_0(-435331803), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			hybridHedgeStrategy_0.PendingDeals.Clear();
			hybridHedgeStrategy_0.PendingDeals.Updated = true;
			hybridHedgeStrategy_0.OpenedDeals.Clear();
			hybridHedgeStrategy_0.OpenedDeals.Updated = true;
		}
	}

	private void dataGridView_1_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void toolStripMenuItem_21_Click(object sender, EventArgs e)
	{
		int num = dataGridView_2.SelectedRows[0].Index;
		if (num < 0 || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435331712)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		hybridHedgeStrategy_0.PendingDeals.RemoveAt(num);
		hybridHedgeStrategy_0.PendingDeals.Updated = true;
		if (hybridHedgeStrategy_0.PendingDeals.Count > 0)
		{
			if (num > hybridHedgeStrategy_0.PendingDeals.Count - 1)
			{
				num = hybridHedgeStrategy_0.PendingDeals.Count - 1;
			}
			dataGridView_2.CurrentCell = dataGridView_2.Rows[num].Cells[0];
			dataGridView_2.Rows[num].Selected = true;
		}
		int_2 = -1;
	}

	private void toolStripMenuItem_22_Click(object sender, EventArgs e)
	{
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm.Text == hybridHedgeStrategy_0.label + Class439.smethod_0(-435331989))
			{
				gform10_0 = openForm as GForm10;
			}
		}
		if (gform10_0 == null)
		{
			tabControl_1.TabPages.Remove(tabPage_1);
			gform10_0 = new GForm10(hybridHedgeStrategy_0.ActivityLog);
			gform10_0.Text = hybridHedgeStrategy_0.label + Class439.smethod_0(-435331989);
			gform10_0.Show(this);
			gform10_0.FormClosed += gform10_0_FormClosed;
		}
		else
		{
			gform10_0.method_0();
		}
	}

	private void gform10_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform10_0 = null;
		tabControl_1.TabPages.Insert(1, tabPage_1);
		tabControl_1.TabIndex = 1;
	}

	private void contextMenuStrip_4_Opening(object sender, CancelEventArgs e)
	{
	}

	private void toolStripMenuItem_23_Click(object sender, EventArgs e)
	{
		int num = dataGridView_5.SelectedRows[0].Index;
		if (num < 0 || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435331712)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		hybridHedgeStrategy_0.RejectedDeals.RemoveAt(num);
		hybridHedgeStrategy_0.RejectedDeals.Updated = true;
		if (hybridHedgeStrategy_0.RejectedDeals.Count > 0)
		{
			if (num > hybridHedgeStrategy_0.RejectedDeals.Count - 1)
			{
				num = hybridHedgeStrategy_0.RejectedDeals.Count - 1;
			}
			dataGridView_5.CurrentCell = dataGridView_5.Rows[num].Cells[0];
			dataGridView_5.Rows[num].Selected = true;
		}
		int_3 = -1;
	}

	private void dataGridView_4_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		_ = e.ColumnIndex;
		int num = rowIndex;
		if (num < hybridHedgeStrategy_0.PairsList.Count && num >= 0)
		{
			if (e.ColumnIndex == dataGridViewCheckBoxColumn_0.DisplayIndex)
			{
				hybridHedgeStrategy_0.PairsList[num].Enabled = Convert.ToBoolean(dataGridView_4.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].EditedFormattedValue);
			}
			if (e.ColumnIndex == dataGridViewCheckBoxColumn_1.DisplayIndex)
			{
				hybridHedgeStrategy_0.PairsList[num].RecalcOffsets = Convert.ToBoolean(dataGridView_4.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].EditedFormattedValue);
			}
		}
	}

	private void dataGridView_4_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (dataGridView_4.SelectedRows.Count == 0)
		{
			return;
		}
		int index = dataGridView_4.SelectedRows[0].Index;
		try
		{
			if (index < 0 || (hedgePair_0 != null && hedgePair_0 == hybridHedgeStrategy_0.PairsList[index]))
			{
				return;
			}
			hedgePair_0 = hybridHedgeStrategy_0.PairsList[index];
			int num = 0;
			while (true)
			{
				if (num < hybridHedgeStrategy_0.OpenedDeals.Count)
				{
					if (hybridHedgeStrategy_0.OpenedDeals[num].hedgePair_0 == hedgePair_0)
					{
						break;
					}
					num++;
					continue;
				}
				return;
			}
			dataGridView_0.Rows[num].Selected = true;
			dataGridView_0.CurrentCell = dataGridView_0.Rows[num].Cells[0];
		}
		catch (Exception)
		{
		}
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (hybridHedgeStrategy_0.status == StrategyStatus.Running && textBox_0.Enabled)
		{
			tabPage_0.smethod_0(bool_0: false);
		}
		if (hybridHedgeStrategy_0.status == StrategyStatus.Stopped && !textBox_0.Enabled)
		{
			tabPage_0.smethod_0(bool_0: true);
		}
		string text = ((hybridHedgeStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
		if (button_2.Text != text)
		{
			button_2.Text = text;
		}
		if (tabPage_1.Parent != null)
		{
			GClass30.smethod_11(listBox_0, hybridHedgeStrategy_0.ActivityLog);
		}
		method_4();
		if (gform10_0 != null)
		{
			gform10_0.method_0();
		}
		try
		{
			for (int i = 0; i < hybridHedgeStrategy_0.PairsList.Count; i++)
			{
				string text2 = Class439.smethod_0(-435409158);
				string text3 = string.Empty;
				if (hybridHedgeStrategy_0.PairsList[i].diffInputMethod == DiffInputMethod.dimCurrency)
				{
					text2 = Class439.smethod_0(-435391441);
				}
				if (hybridHedgeStrategy_0.PairsList[i].diffInputMethod == DiffInputMethod.dimPercents)
				{
					text2 = Class439.smethod_0(-435393536);
					text3 = Class439.smethod_0(-435369782);
				}
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_15.Index].Value = hybridHedgeStrategy_0.PairsList[i].Offset.ToString(Class439.smethod_0(-435409158));
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_16.Index].Value = hybridHedgeStrategy_0.PairsList[i].CurrDiff1.ToString(text2) + text3;
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_17.Index].Value = hybridHedgeStrategy_0.PairsList[i].CurrDiff2.ToString(text2) + text3;
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_18.Index].Value = hybridHedgeStrategy_0.PairsList[i].MaxDiff1.ToString(text2) + text3;
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_19.Index].Value = hybridHedgeStrategy_0.PairsList[i].MaxDiff2.ToString(text2) + text3;
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_20.Index].Value = hybridHedgeStrategy_0.PairsList[i].CurrSpread1.ToString(Class439.smethod_0(-435409158));
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_21.Index].Value = hybridHedgeStrategy_0.PairsList[i].CurrSpread2.ToString(Class439.smethod_0(-435409158));
				if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_5.Index].Value.ToString() != hybridHedgeStrategy_0.PairsList[i].Lots1.ToString(Class439.smethod_0(-435410649)))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_5.Index].Value = hybridHedgeStrategy_0.PairsList[i].Lots1.ToString(Class439.smethod_0(-435410649));
				}
				if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_6.Index].Value.ToString() != hybridHedgeStrategy_0.PairsList[i].Lots2.ToString(Class439.smethod_0(-435410649)))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_6.Index].Value = hybridHedgeStrategy_0.PairsList[i].Lots2.ToString(Class439.smethod_0(-435410649));
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (int_0 != hybridHedgeStrategy_0.OpenedDeals.Count || int_1 != hybridHedgeStrategy_0.ClosedDeals.Count || int_2 != hybridHedgeStrategy_0.PendingDeals.Count || int_3 != hybridHedgeStrategy_0.RejectedDeals.Count || hybridHedgeStrategy_0.PendingDeals.Updated || hybridHedgeStrategy_0.OpenedDeals.Updated || hybridHedgeStrategy_0.RejectedDeals.Updated)
			{
				int_0 = hybridHedgeStrategy_0.OpenedDeals.Count;
				int_1 = hybridHedgeStrategy_0.ClosedDeals.Count;
				int_2 = hybridHedgeStrategy_0.PendingDeals.Count;
				int_3 = hybridHedgeStrategy_0.RejectedDeals.Count;
				dataGridView_0.RowCount = 0;
				try
				{
					for (int j = 0; j < hybridHedgeStrategy_0.OpenedDeals.Count; j++)
					{
						DataGridViewRowCollection rows = dataGridView_0.Rows;
						object[] values = hybridHedgeStrategy_0.OpenedDeals[j].method_11();
						rows.Add(values);
					}
					hybridHedgeStrategy_0.OpenedDeals.Updated = false;
				}
				catch (Exception)
				{
				}
				if (dataGridView_1.RowCount != hybridHedgeStrategy_0.ClosedDeals.Count)
				{
					dataGridView_1.RowCount = 0;
					try
					{
						for (int k = 0; k < hybridHedgeStrategy_0.ClosedDeals.Count; k++)
						{
							DataGridViewRowCollection rows2 = dataGridView_1.Rows;
							object[] values = hybridHedgeStrategy_0.ClosedDeals[k].method_12();
							rows2.Insert(0, values);
						}
					}
					catch (Exception)
					{
					}
				}
				if (hybridHedgeStrategy_0.PendingDeals.Updated)
				{
					hybridHedgeStrategy_0.PendingDeals.Updated = false;
					dataGridView_2.RowCount = 0;
					try
					{
						for (int l = 0; l < hybridHedgeStrategy_0.PendingDeals.Count; l++)
						{
							DataGridViewRowCollection rows3 = dataGridView_2.Rows;
							object[] values = hybridHedgeStrategy_0.PendingDeals[l].method_13();
							rows3.Insert(0, values);
						}
					}
					catch (Exception)
					{
					}
				}
				if (hybridHedgeStrategy_0.RejectedDeals.Updated)
				{
					hybridHedgeStrategy_0.RejectedDeals.Updated = false;
					dataGridView_5.RowCount = 0;
					try
					{
						for (int m = 0; m < hybridHedgeStrategy_0.RejectedDeals.Count; m++)
						{
							DataGridViewRowCollection rows4 = dataGridView_5.Rows;
							object[] values = hybridHedgeStrategy_0.RejectedDeals[m].method_13();
							rows4.Insert(0, values);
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
		if (hybridHedgeStrategy_0.SummaryUpdated)
		{
			dataGridView_3.RowCount = 0;
			try
			{
				for (int n = 0; n < hybridHedgeStrategy_0.CcySummaryList.Count; n++)
				{
					DataGridViewRowCollection rows5 = dataGridView_3.Rows;
					object[] values = hybridHedgeStrategy_0.CcySummaryList[n].ToOpenedGridRow();
					rows5.Add(values);
				}
			}
			catch (Exception)
			{
			}
			hybridHedgeStrategy_0.SummaryUpdated = false;
		}
		try
		{
			for (int num = 0; num < hybridHedgeStrategy_0.OpenedDeals.Count; num++)
			{
				hybridHedgeStrategy_0.OpenedDeals[num].method_7(hybridHedgeStrategy_0);
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Style.SelectionForeColor = Color.Black;
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Value = hybridHedgeStrategy_0.OpenedDeals[num].string_11;
				if (hybridHedgeStrategy_0.OpenedDeals[num].double_17 > 0.0 && dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Style.BackColor != Color.LightGreen)
				{
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Style.BackColor = Color.LightGreen;
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Style.SelectionBackColor = Color.LightGreen;
				}
				if (hybridHedgeStrategy_0.OpenedDeals[num].double_17 < 0.0 && dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Style.BackColor != Color.IndianRed)
				{
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Style.BackColor = Color.IndianRed;
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Style.SelectionBackColor = Color.IndianRed;
				}
			}
		}
		catch
		{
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

	private void method_5()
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
		DataGridViewCellStyle dataGridViewCellStyle25 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle26 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle27 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle28 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle29 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle30 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle31 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle32 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle33 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle34 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle35 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle36 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle37 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle38 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle39 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle40 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle41 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle42 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle43 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle44 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle45 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle46 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle47 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle48 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle49 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle50 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle51 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle52 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle53 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle54 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle55 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle56 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle57 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle58 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle59 = new DataGridViewCellStyle();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm40));
		contextMenuStrip_1 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_13 = new ToolStripMenuItem();
		toolStripMenuItem_14 = new ToolStripMenuItem();
		toolStripMenuItem_15 = new ToolStripMenuItem();
		contextMenuStrip_4 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_21 = new ToolStripMenuItem();
		contextMenuStrip_2 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_16 = new ToolStripMenuItem();
		toolStripMenuItem_17 = new ToolStripMenuItem();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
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
		contextMenuStrip_3 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_18 = new ToolStripMenuItem();
		toolStripMenuItem_19 = new ToolStripMenuItem();
		toolStripMenuItem_20 = new ToolStripMenuItem();
		toolStripMenuItem_22 = new ToolStripMenuItem();
		panel_0 = new Panel();
		checkBox_0 = new CheckBox();
		button_0 = new Button();
		button_1 = new Button();
		button_2 = new Button();
		button_3 = new Button();
		timer_0 = new Timer(icontainer_0);
		tabPage_0 = new TabPage();
		groupBox_0 = new GroupBox();
		checkBox_1 = new CheckBox();
		radioButton_0 = new RadioButton();
		radioButton_1 = new RadioButton();
		label_0 = new Label();
		comboBox_0 = new ComboBox();
		label_1 = new Label();
		webBrowser_0 = new WebBrowser();
		textBox_0 = new TextBox();
		radioButton_2 = new RadioButton();
		radioButton_3 = new RadioButton();
		radioButton_4 = new RadioButton();
		groupBox_1 = new GroupBox();
		label_34 = new Label();
		numericUpDown_14 = new NumericUpDown();
		label_35 = new Label();
		dateTimePicker_0 = new DateTimePicker();
		label_2 = new Label();
		checkBox_2 = new CheckBox();
		checkBox_3 = new CheckBox();
		checkBox_4 = new CheckBox();
		checkBox_5 = new CheckBox();
		checkBox_6 = new CheckBox();
		checkBox_7 = new CheckBox();
		radioButton_5 = new RadioButton();
		checkBox_8 = new CheckBox();
		checkBox_9 = new CheckBox();
		groupBox_2 = new GroupBox();
		radioButton_6 = new RadioButton();
		radioButton_7 = new RadioButton();
		radioButton_8 = new RadioButton();
		groupBox_3 = new GroupBox();
		radioButton_9 = new RadioButton();
		radioButton_10 = new RadioButton();
		radioButton_11 = new RadioButton();
		radioButton_12 = new RadioButton();
		radioButton_13 = new RadioButton();
		groupBox_4 = new GroupBox();
		checkBox_10 = new CheckBox();
		numericUpDown_0 = new NumericUpDown();
		label_3 = new Label();
		numericUpDown_1 = new NumericUpDown();
		label_4 = new Label();
		numericUpDown_2 = new NumericUpDown();
		label_5 = new Label();
		numericUpDown_3 = new NumericUpDown();
		label_6 = new Label();
		label_7 = new Label();
		label_8 = new Label();
		groupBox_5 = new GroupBox();
		numericUpDown_4 = new NumericUpDown();
		checkBox_11 = new CheckBox();
		dateTimePicker_1 = new DateTimePicker();
		label_9 = new Label();
		radioButton_14 = new RadioButton();
		radioButton_15 = new RadioButton();
		numericUpDown_5 = new NumericUpDown();
		label_10 = new Label();
		checkBox_12 = new CheckBox();
		checkBox_13 = new CheckBox();
		dateTimePicker_2 = new DateTimePicker();
		dateTimePicker_3 = new DateTimePicker();
		label_11 = new Label();
		label_12 = new Label();
		numericUpDown_6 = new NumericUpDown();
		label_13 = new Label();
		numericUpDown_7 = new NumericUpDown();
		label_14 = new Label();
		groupBox_6 = new GroupBox();
		numericUpDown_8 = new NumericUpDown();
		label_15 = new Label();
		radioButton_16 = new RadioButton();
		radioButton_17 = new RadioButton();
		label_16 = new Label();
		groupBox_7 = new GroupBox();
		label_17 = new Label();
		comboBox_1 = new ComboBox();
		label_18 = new Label();
		comboBox_2 = new ComboBox();
		label_19 = new Label();
		numericUpDown_9 = new NumericUpDown();
		label_20 = new Label();
		numericUpDown_10 = new NumericUpDown();
		label_21 = new Label();
		checkBox_14 = new CheckBox();
		checkBox_15 = new CheckBox();
		checkBox_16 = new CheckBox();
		groupBox_8 = new GroupBox();
		numericUpDown_11 = new NumericUpDown();
		label_22 = new Label();
		radioButton_18 = new RadioButton();
		radioButton_19 = new RadioButton();
		label_23 = new Label();
		groupBox_9 = new GroupBox();
		label_24 = new Label();
		comboBox_3 = new ComboBox();
		label_25 = new Label();
		comboBox_4 = new ComboBox();
		label_26 = new Label();
		numericUpDown_12 = new NumericUpDown();
		label_27 = new Label();
		numericUpDown_13 = new NumericUpDown();
		label_28 = new Label();
		checkBox_17 = new CheckBox();
		checkBox_18 = new CheckBox();
		checkBox_19 = new CheckBox();
		comboBox_5 = new ComboBox();
		label_29 = new Label();
		comboBox_6 = new ComboBox();
		label_30 = new Label();
		label_31 = new Label();
		tabPage_1 = new TabPage();
		listBox_0 = new ListBox();
		splitter_0 = new Splitter();
		panel_1 = new Panel();
		textBox_1 = new TextBox();
		label_32 = new Label();
		tabPage_2 = new TabPage();
		panel_2 = new Panel();
		splitter_1 = new Splitter();
		splitter_2 = new Splitter();
		panel_3 = new Panel();
		panel_4 = new Panel();
		tabControl_0 = new TabControl();
		tabPage_3 = new TabPage();
		dataGridView_0 = new DataGridView();
		dataGridViewTextBoxColumn_48 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_49 = new DataGridViewTextBoxColumn();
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
		tabPage_4 = new TabPage();
		dataGridView_1 = new DataGridView();
		dataGridViewTextBoxColumn_63 = new DataGridViewTextBoxColumn();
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
		dataGridViewTextBoxColumn_78 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_79 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_80 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_81 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_82 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_83 = new DataGridViewTextBoxColumn();
		tabPage_5 = new TabPage();
		dataGridView_2 = new DataGridView();
		dataGridViewTextBoxColumn_22 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_23 = new DataGridViewTextBoxColumn();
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
		tabPage_7 = new TabPage();
		dataGridView_5 = new DataGridView();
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
		dataGridViewTextBoxColumn_46 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_47 = new DataGridViewTextBoxColumn();
		contextMenuStrip_5 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_23 = new ToolStripMenuItem();
		tabPage_6 = new TabPage();
		dataGridView_3 = new DataGridView();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		panel_5 = new Panel();
		label_33 = new Label();
		dataGridView_4 = new DataGridView();
		dataGridViewCheckBoxColumn_0 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn_1 = new DataGridViewCheckBoxColumn();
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
		dataGridViewTextBoxColumn_14 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_15 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_16 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_17 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_18 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_19 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_20 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_21 = new DataGridViewTextBoxColumn();
		tabControl_1 = new TabControl();
		contextMenuStrip_1.SuspendLayout();
		contextMenuStrip_4.SuspendLayout();
		contextMenuStrip_2.SuspendLayout();
		contextMenuStrip_0.SuspendLayout();
		contextMenuStrip_3.SuspendLayout();
		panel_0.SuspendLayout();
		tabPage_0.SuspendLayout();
		groupBox_0.SuspendLayout();
		groupBox_1.SuspendLayout();
		((ISupportInitialize)numericUpDown_14).BeginInit();
		groupBox_2.SuspendLayout();
		groupBox_3.SuspendLayout();
		groupBox_4.SuspendLayout();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		((ISupportInitialize)numericUpDown_2).BeginInit();
		((ISupportInitialize)numericUpDown_3).BeginInit();
		groupBox_5.SuspendLayout();
		((ISupportInitialize)numericUpDown_4).BeginInit();
		((ISupportInitialize)numericUpDown_5).BeginInit();
		((ISupportInitialize)numericUpDown_6).BeginInit();
		((ISupportInitialize)numericUpDown_7).BeginInit();
		groupBox_6.SuspendLayout();
		((ISupportInitialize)numericUpDown_8).BeginInit();
		groupBox_7.SuspendLayout();
		((ISupportInitialize)numericUpDown_9).BeginInit();
		((ISupportInitialize)numericUpDown_10).BeginInit();
		groupBox_8.SuspendLayout();
		((ISupportInitialize)numericUpDown_11).BeginInit();
		groupBox_9.SuspendLayout();
		((ISupportInitialize)numericUpDown_12).BeginInit();
		((ISupportInitialize)numericUpDown_13).BeginInit();
		tabPage_1.SuspendLayout();
		panel_1.SuspendLayout();
		tabPage_2.SuspendLayout();
		panel_2.SuspendLayout();
		panel_3.SuspendLayout();
		panel_4.SuspendLayout();
		tabControl_0.SuspendLayout();
		tabPage_3.SuspendLayout();
		((ISupportInitialize)dataGridView_0).BeginInit();
		tabPage_4.SuspendLayout();
		((ISupportInitialize)dataGridView_1).BeginInit();
		tabPage_5.SuspendLayout();
		((ISupportInitialize)dataGridView_2).BeginInit();
		tabPage_7.SuspendLayout();
		((ISupportInitialize)dataGridView_5).BeginInit();
		contextMenuStrip_5.SuspendLayout();
		tabPage_6.SuspendLayout();
		((ISupportInitialize)dataGridView_3).BeginInit();
		panel_5.SuspendLayout();
		((ISupportInitialize)dataGridView_4).BeginInit();
		tabControl_1.SuspendLayout();
		SuspendLayout();
		contextMenuStrip_1.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_1.Items.AddRange(new ToolStripItem[3] { toolStripMenuItem_13, toolStripMenuItem_14, toolStripMenuItem_15 });
		contextMenuStrip_1.Name = Class439.smethod_0(-435347396);
		contextMenuStrip_1.Size = new Size(184, 70);
		toolStripMenuItem_13.Name = Class439.smethod_0(-435331993);
		toolStripMenuItem_13.Size = new Size(183, 22);
		toolStripMenuItem_13.Text = Class439.smethod_0(-435332018);
		toolStripMenuItem_13.Click += toolStripMenuItem_13_Click;
		toolStripMenuItem_14.Name = Class439.smethod_0(-435332015);
		toolStripMenuItem_14.Size = new Size(183, 22);
		toolStripMenuItem_14.Text = Class439.smethod_0(-435332041);
		toolStripMenuItem_14.Click += toolStripMenuItem_14_Click;
		toolStripMenuItem_15.Name = Class439.smethod_0(-435332092);
		toolStripMenuItem_15.Size = new Size(183, 22);
		toolStripMenuItem_15.Text = Class439.smethod_0(-435331076);
		toolStripMenuItem_15.Click += toolStripMenuItem_15_Click;
		contextMenuStrip_4.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_4.Items.AddRange(new ToolStripItem[1] { toolStripMenuItem_21 });
		contextMenuStrip_4.Name = Class439.smethod_0(-435331112);
		contextMenuStrip_4.Size = new Size(118, 26);
		contextMenuStrip_4.Opening += contextMenuStrip_4_Opening;
		toolStripMenuItem_21.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_21.Size = new Size(117, 22);
		toolStripMenuItem_21.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_21.Click += toolStripMenuItem_21_Click;
		contextMenuStrip_2.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_2.Items.AddRange(new ToolStripItem[2] { toolStripMenuItem_16, toolStripMenuItem_17 });
		contextMenuStrip_2.Name = Class439.smethod_0(-435331162);
		contextMenuStrip_2.Size = new Size(149, 48);
		toolStripMenuItem_16.Name = Class439.smethod_0(-435331191);
		toolStripMenuItem_16.Size = new Size(148, 22);
		toolStripMenuItem_16.Text = Class439.smethod_0(-435331178);
		toolStripMenuItem_17.Name = Class439.smethod_0(-435331205);
		toolStripMenuItem_17.Size = new Size(148, 22);
		toolStripMenuItem_17.Text = Class439.smethod_0(-435331264);
		contextMenuStrip_0.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[7] { toolStripMenuItem_0, toolStripMenuItem_7, toolStripMenuItem_8, toolStripMenuItem_9, toolStripMenuItem_10, toolStripMenuItem_11, toolStripMenuItem_12 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_0.Size = new Size(253, 158);
		toolStripMenuItem_0.DropDownItems.AddRange(new ToolStripItem[6] { toolStripMenuItem_1, toolStripMenuItem_2, toolStripMenuItem_3, toolStripMenuItem_4, toolStripMenuItem_5, toolStripMenuItem_6 });
		toolStripMenuItem_0.Name = Class439.smethod_0(-435331248);
		toolStripMenuItem_0.Size = new Size(252, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435331283);
		toolStripMenuItem_0.Click += toolStripMenuItem_0_Click;
		toolStripMenuItem_1.Name = Class439.smethod_0(-435331280);
		toolStripMenuItem_1.Size = new Size(168, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435333780);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_2.Name = Class439.smethod_0(-435331327);
		toolStripMenuItem_2.Size = new Size(168, 22);
		toolStripMenuItem_2.Text = Class439.smethod_0(-435331358);
		toolStripMenuItem_2.Click += toolStripMenuItem_2_Click;
		toolStripMenuItem_3.Name = Class439.smethod_0(-435331330);
		toolStripMenuItem_3.Size = new Size(168, 22);
		toolStripMenuItem_3.Text = Class439.smethod_0(-435407359);
		toolStripMenuItem_3.Click += toolStripMenuItem_3_Click;
		toolStripMenuItem_4.Name = Class439.smethod_0(-435331378);
		toolStripMenuItem_4.Size = new Size(168, 22);
		toolStripMenuItem_4.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_4.Click += toolStripMenuItem_4_Click;
		toolStripMenuItem_5.Name = Class439.smethod_0(-435331363);
		toolStripMenuItem_5.Size = new Size(168, 22);
		toolStripMenuItem_5.Text = Class439.smethod_0(-435331423);
		toolStripMenuItem_5.Click += toolStripMenuItem_5_Click;
		toolStripMenuItem_6.Name = Class439.smethod_0(-435331405);
		toolStripMenuItem_6.Size = new Size(168, 22);
		toolStripMenuItem_6.Text = Class439.smethod_0(-435331477);
		toolStripMenuItem_6.Click += toolStripMenuItem_6_Click;
		toolStripMenuItem_7.Name = Class439.smethod_0(-435331466);
		toolStripMenuItem_7.Size = new Size(252, 22);
		toolStripMenuItem_7.Text = Class439.smethod_0(-435331497);
		toolStripMenuItem_7.Click += toolStripMenuItem_7_Click;
		toolStripMenuItem_8.Name = Class439.smethod_0(-435331534);
		toolStripMenuItem_8.Size = new Size(252, 22);
		toolStripMenuItem_8.Text = Class439.smethod_0(-435338774);
		toolStripMenuItem_8.Click += toolStripMenuItem_8_Click;
		toolStripMenuItem_9.Name = Class439.smethod_0(-435338765);
		toolStripMenuItem_9.Size = new Size(252, 22);
		toolStripMenuItem_9.Text = Class439.smethod_0(-435338799);
		toolStripMenuItem_9.Visible = false;
		toolStripMenuItem_10.Name = Class439.smethod_0(-435338841);
		toolStripMenuItem_10.Size = new Size(252, 22);
		toolStripMenuItem_10.Text = Class439.smethod_0(-435338862);
		toolStripMenuItem_10.Click += toolStripMenuItem_10_Click;
		toolStripMenuItem_11.Name = Class439.smethod_0(-435342998);
		toolStripMenuItem_11.Size = new Size(252, 22);
		toolStripMenuItem_11.Text = Class439.smethod_0(-435338881);
		toolStripMenuItem_11.Click += toolStripMenuItem_11_Click;
		toolStripMenuItem_12.Name = Class439.smethod_0(-435338944);
		toolStripMenuItem_12.Size = new Size(252, 22);
		toolStripMenuItem_12.Text = Class439.smethod_0(-435338952);
		toolStripMenuItem_12.Click += toolStripMenuItem_12_Click;
		contextMenuStrip_3.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_3.Items.AddRange(new ToolStripItem[4] { toolStripMenuItem_18, toolStripMenuItem_19, toolStripMenuItem_20, toolStripMenuItem_22 });
		contextMenuStrip_3.Name = Class439.smethod_0(-435347396);
		contextMenuStrip_3.Size = new Size(187, 92);
		toolStripMenuItem_18.Name = Class439.smethod_0(-435347452);
		toolStripMenuItem_18.Size = new Size(186, 22);
		toolStripMenuItem_18.Text = Class439.smethod_0(-435346440);
		toolStripMenuItem_18.Click += toolStripMenuItem_18_Click;
		toolStripMenuItem_19.Name = Class439.smethod_0(-435346496);
		toolStripMenuItem_19.Size = new Size(186, 22);
		toolStripMenuItem_19.Text = Class439.smethod_0(-435346502);
		toolStripMenuItem_19.Click += toolStripMenuItem_19_Click;
		toolStripMenuItem_20.Name = Class439.smethod_0(-435346547);
		toolStripMenuItem_20.Size = new Size(186, 22);
		toolStripMenuItem_20.Text = Class439.smethod_0(-435346591);
		toolStripMenuItem_20.Click += toolStripMenuItem_20_Click;
		toolStripMenuItem_22.Name = Class439.smethod_0(-435338991);
		toolStripMenuItem_22.Size = new Size(186, 22);
		toolStripMenuItem_22.Text = Class439.smethod_0(-435339064);
		toolStripMenuItem_22.Click += toolStripMenuItem_22_Click;
		panel_0.Controls.Add(checkBox_0);
		panel_0.Controls.Add(button_0);
		panel_0.Controls.Add(button_1);
		panel_0.Controls.Add(button_2);
		panel_0.Controls.Add(button_3);
		panel_0.Dock = DockStyle.Top;
		panel_0.Location = new Point(0, 0);
		panel_0.Name = Class439.smethod_0(-435341274);
		panel_0.Size = new Size(1255, 38);
		panel_0.TabIndex = 5;
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(371, 12);
		checkBox_0.Name = Class439.smethod_0(-435342536);
		checkBox_0.Size = new Size(110, 17);
		checkBox_0.TabIndex = 5;
		checkBox_0.Text = Class439.smethod_0(-435342584);
		checkBox_0.UseVisualStyleBackColor = true;
		checkBox_0.CheckedChanged += comboBox_6_TextChanged;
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
		button_2.Location = new Point(126, 4);
		button_2.Name = Class439.smethod_0(-435359968);
		button_2.Size = new Size(77, 28);
		button_2.TabIndex = 1;
		button_2.Text = Class439.smethod_0(-435342652);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		button_3.Location = new Point(4, 4);
		button_3.Name = Class439.smethod_0(-435342711);
		button_3.Size = new Size(116, 28);
		button_3.TabIndex = 0;
		button_3.Text = Class439.smethod_0(-435355575);
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		timer_0.Enabled = true;
		timer_0.Interval = 1000;
		timer_0.Tick += timer_0_Tick;
		tabPage_0.Controls.Add(groupBox_0);
		tabPage_0.Controls.Add(webBrowser_0);
		tabPage_0.Controls.Add(textBox_0);
		tabPage_0.Controls.Add(radioButton_2);
		tabPage_0.Controls.Add(radioButton_3);
		tabPage_0.Controls.Add(radioButton_4);
		tabPage_0.Controls.Add(groupBox_1);
		tabPage_0.Controls.Add(radioButton_5);
		tabPage_0.Controls.Add(checkBox_8);
		tabPage_0.Controls.Add(checkBox_9);
		tabPage_0.Controls.Add(groupBox_2);
		tabPage_0.Controls.Add(groupBox_3);
		tabPage_0.Controls.Add(groupBox_4);
		tabPage_0.Controls.Add(groupBox_5);
		tabPage_0.Controls.Add(groupBox_6);
		tabPage_0.Controls.Add(groupBox_8);
		tabPage_0.Controls.Add(comboBox_5);
		tabPage_0.Controls.Add(label_29);
		tabPage_0.Controls.Add(comboBox_6);
		tabPage_0.Controls.Add(label_30);
		tabPage_0.Controls.Add(label_31);
		tabPage_0.Location = new Point(4, 22);
		tabPage_0.Name = Class439.smethod_0(-435346634);
		tabPage_0.Padding = new Padding(3);
		tabPage_0.Size = new Size(1247, 571);
		tabPage_0.TabIndex = 0;
		tabPage_0.Text = Class439.smethod_0(-435363742);
		tabPage_0.UseVisualStyleBackColor = true;
		groupBox_0.Controls.Add(checkBox_1);
		groupBox_0.Controls.Add(radioButton_0);
		groupBox_0.Controls.Add(radioButton_1);
		groupBox_0.Controls.Add(label_0);
		groupBox_0.Controls.Add(comboBox_0);
		groupBox_0.Controls.Add(label_1);
		groupBox_0.Location = new Point(373, 381);
		groupBox_0.Name = Class439.smethod_0(-435339055);
		groupBox_0.Size = new Size(401, 113);
		groupBox_0.TabIndex = 164;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435339077);
		groupBox_0.Visible = false;
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(13, 22);
		checkBox_1.Name = Class439.smethod_0(-435339124);
		checkBox_1.Size = new Size(65, 17);
		checkBox_1.TabIndex = 141;
		checkBox_1.Text = Class439.smethod_0(-435340321);
		checkBox_1.UseVisualStyleBackColor = true;
		checkBox_1.CheckedChanged += comboBox_6_TextChanged;
		radioButton_0.AutoSize = true;
		radioButton_0.Location = new Point(178, 80);
		radioButton_0.Name = Class439.smethod_0(-435339160);
		radioButton_0.Size = new Size(71, 17);
		radioButton_0.TabIndex = 140;
		radioButton_0.Text = Class439.smethod_0(-435339143);
		radioButton_0.UseVisualStyleBackColor = true;
		radioButton_1.AutoSize = true;
		radioButton_1.Checked = true;
		radioButton_1.Location = new Point(101, 80);
		radioButton_1.Name = Class439.smethod_0(-435339191);
		radioButton_1.Size = new Size(71, 17);
		radioButton_1.TabIndex = 139;
		radioButton_1.TabStop = true;
		radioButton_1.Text = Class439.smethod_0(-435339170);
		radioButton_1.UseVisualStyleBackColor = true;
		radioButton_1.CheckedChanged += comboBox_6_TextChanged;
		label_0.AutoSize = true;
		label_0.Location = new Point(12, 82);
		label_0.Name = Class439.smethod_0(-435387473);
		label_0.Size = new Size(83, 13);
		label_0.TabIndex = 138;
		label_0.Text = Class439.smethod_0(-435339218);
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Location = new Point(70, 44);
		comboBox_0.Name = Class439.smethod_0(-435339216);
		comboBox_0.Size = new Size(325, 21);
		comboBox_0.TabIndex = 137;
		comboBox_0.SelectedIndexChanged += comboBox_6_TextChanged;
		label_1.AutoSize = true;
		label_1.Location = new Point(8, 48);
		label_1.Name = Class439.smethod_0(-435387401);
		label_1.Size = new Size(51, 13);
		label_1.TabIndex = 136;
		label_1.Text = Class439.smethod_0(-435339260);
		webBrowser_0.Location = new Point(810, 6);
		webBrowser_0.MinimumSize = new Size(20, 20);
		webBrowser_0.Name = Class439.smethod_0(-435352697);
		webBrowser_0.Size = new Size(429, 551);
		webBrowser_0.TabIndex = 163;
		textBox_0.Location = new Point(292, 15);
		textBox_0.Name = Class439.smethod_0(-435351256);
		textBox_0.Size = new Size(356, 20);
		textBox_0.TabIndex = 83;
		textBox_0.TextChanged += comboBox_6_TextChanged;
		radioButton_2.AutoSize = true;
		radioButton_2.Location = new Point(670, 548);
		radioButton_2.Name = Class439.smethod_0(-435339244);
		radioButton_2.Size = new Size(123, 17);
		radioButton_2.TabIndex = 6;
		radioButton_2.Text = Class439.smethod_0(-435338243);
		radioButton_2.UseVisualStyleBackColor = true;
		radioButton_2.Visible = false;
		radioButton_2.CheckedChanged += comboBox_6_TextChanged;
		radioButton_3.AutoSize = true;
		radioButton_3.Location = new Point(540, 548);
		radioButton_3.Name = Class439.smethod_0(-435338274);
		radioButton_3.Size = new Size(123, 17);
		radioButton_3.TabIndex = 4;
		radioButton_3.Text = Class439.smethod_0(-435338330);
		radioButton_3.UseVisualStyleBackColor = true;
		radioButton_3.Visible = false;
		radioButton_3.CheckedChanged += comboBox_6_TextChanged;
		radioButton_4.AutoSize = true;
		radioButton_4.Location = new Point(670, 525);
		radioButton_4.Name = Class439.smethod_0(-435338356);
		radioButton_4.Size = new Size(120, 17);
		radioButton_4.TabIndex = 5;
		radioButton_4.Text = Class439.smethod_0(-435338347);
		radioButton_4.UseVisualStyleBackColor = true;
		radioButton_4.Visible = false;
		radioButton_4.CheckedChanged += comboBox_6_TextChanged;
		groupBox_1.Controls.Add(label_34);
		groupBox_1.Controls.Add(numericUpDown_14);
		groupBox_1.Controls.Add(label_35);
		groupBox_1.Controls.Add(dateTimePicker_0);
		groupBox_1.Controls.Add(label_2);
		groupBox_1.Controls.Add(checkBox_2);
		groupBox_1.Controls.Add(checkBox_3);
		groupBox_1.Controls.Add(checkBox_4);
		groupBox_1.Controls.Add(checkBox_5);
		groupBox_1.Controls.Add(checkBox_6);
		groupBox_1.Controls.Add(checkBox_7);
		groupBox_1.Location = new Point(166, 381);
		groupBox_1.Name = Class439.smethod_0(-435344377);
		groupBox_1.Size = new Size(181, 146);
		groupBox_1.TabIndex = 162;
		groupBox_1.TabStop = false;
		groupBox_1.Text = Class439.smethod_0(-435343389);
		label_34.AutoSize = true;
		label_34.Location = new Point(124, 122);
		label_34.Name = Class439.smethod_0(-435343819);
		label_34.Size = new Size(47, 13);
		label_34.TabIndex = 55;
		label_34.Text = Class439.smethod_0(-435345486);
		numericUpDown_14.Location = new Point(71, 120);
		numericUpDown_14.Maximum = new decimal(new int[4] { 10, 0, 0, 0 });
		numericUpDown_14.Name = Class439.smethod_0(-435338381);
		numericUpDown_14.Size = new Size(44, 20);
		numericUpDown_14.TabIndex = 54;
		numericUpDown_14.ValueChanged += comboBox_6_TextChanged;
		label_35.AutoSize = true;
		label_35.Location = new Point(4, 121);
		label_35.Name = Class439.smethod_0(-435351197);
		label_35.Size = new Size(65, 13);
		label_35.TabIndex = 53;
		label_35.Text = Class439.smethod_0(-435338426);
		dateTimePicker_0.Format = DateTimePickerFormat.Time;
		dateTimePicker_0.Location = new Point(66, 96);
		dateTimePicker_0.Name = Class439.smethod_0(-435343417);
		dateTimePicker_0.ShowUpDown = true;
		dateTimePicker_0.Size = new Size(76, 20);
		dateTimePicker_0.TabIndex = 52;
		dateTimePicker_0.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_0.ValueChanged += comboBox_6_TextChanged;
		label_2.AutoSize = true;
		label_2.Location = new Point(4, 100);
		label_2.Name = Class439.smethod_0(-435343403);
		label_2.Size = new Size(55, 13);
		label_2.TabIndex = 51;
		label_2.Text = Class439.smethod_0(-435341795);
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(90, 72);
		checkBox_2.Name = Class439.smethod_0(-435343432);
		checkBox_2.Size = new Size(68, 17);
		checkBox_2.TabIndex = 5;
		checkBox_2.Text = Class439.smethod_0(-435343479);
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_2.CheckedChanged += comboBox_6_TextChanged;
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(91, 52);
		checkBox_3.Name = Class439.smethod_0(-435343464);
		checkBox_3.Size = new Size(54, 17);
		checkBox_3.TabIndex = 4;
		checkBox_3.Text = Class439.smethod_0(-435343509);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_3.CheckedChanged += comboBox_6_TextChanged;
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(91, 30);
		checkBox_4.Name = Class439.smethod_0(-435343516);
		checkBox_4.Size = new Size(70, 17);
		checkBox_4.TabIndex = 3;
		checkBox_4.Text = Class439.smethod_0(-435343499);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_4.CheckedChanged += comboBox_6_TextChanged;
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(10, 72);
		checkBox_5.Name = Class439.smethod_0(-435343548);
		checkBox_5.Size = new Size(83, 17);
		checkBox_5.TabIndex = 2;
		checkBox_5.Text = Class439.smethod_0(-435343574);
		checkBox_5.UseVisualStyleBackColor = true;
		checkBox_5.CheckedChanged += comboBox_6_TextChanged;
		checkBox_6.AutoSize = true;
		checkBox_6.Location = new Point(10, 50);
		checkBox_6.Name = Class439.smethod_0(-435343558);
		checkBox_6.Size = new Size(67, 17);
		checkBox_6.TabIndex = 1;
		checkBox_6.Text = Class439.smethod_0(-435343606);
		checkBox_6.UseVisualStyleBackColor = true;
		checkBox_6.CheckedChanged += comboBox_6_TextChanged;
		checkBox_7.AutoSize = true;
		checkBox_7.Location = new Point(10, 29);
		checkBox_7.Name = Class439.smethod_0(-435343612);
		checkBox_7.Size = new Size(64, 17);
		checkBox_7.TabIndex = 0;
		checkBox_7.Text = Class439.smethod_0(-435343593);
		checkBox_7.UseVisualStyleBackColor = true;
		checkBox_7.CheckedChanged += comboBox_6_TextChanged;
		radioButton_5.AutoSize = true;
		radioButton_5.Location = new Point(543, 522);
		radioButton_5.Name = Class439.smethod_0(-435338412);
		radioButton_5.Size = new Size(120, 17);
		radioButton_5.TabIndex = 3;
		radioButton_5.Text = Class439.smethod_0(-435338436);
		radioButton_5.UseVisualStyleBackColor = true;
		radioButton_5.Visible = false;
		radioButton_5.CheckedChanged += comboBox_6_TextChanged;
		checkBox_8.AutoSize = true;
		checkBox_8.Location = new Point(166, 554);
		checkBox_8.Name = Class439.smethod_0(-435338491);
		checkBox_8.Size = new Size(206, 17);
		checkBox_8.TabIndex = 158;
		checkBox_8.Text = Class439.smethod_0(-435338524);
		checkBox_8.UseVisualStyleBackColor = true;
		checkBox_8.CheckedChanged += comboBox_6_TextChanged;
		checkBox_9.AutoSize = true;
		checkBox_9.Location = new Point(166, 534);
		checkBox_9.Name = Class439.smethod_0(-435338538);
		checkBox_9.Size = new Size(201, 17);
		checkBox_9.TabIndex = 154;
		checkBox_9.Text = Class439.smethod_0(-435338561);
		checkBox_9.UseVisualStyleBackColor = true;
		checkBox_9.CheckedChanged += comboBox_6_TextChanged;
		groupBox_2.Controls.Add(radioButton_6);
		groupBox_2.Controls.Add(radioButton_7);
		groupBox_2.Controls.Add(radioButton_8);
		groupBox_2.Location = new Point(155, 239);
		groupBox_2.Name = Class439.smethod_0(-435338645);
		groupBox_2.Size = new Size(134, 132);
		groupBox_2.TabIndex = 46;
		groupBox_2.TabStop = false;
		groupBox_2.Text = Class439.smethod_0(-435338625);
		radioButton_6.AutoSize = true;
		radioButton_6.Location = new Point(5, 66);
		radioButton_6.Name = Class439.smethod_0(-435338686);
		radioButton_6.Size = new Size(101, 17);
		radioButton_6.TabIndex = 2;
		radioButton_6.Text = Class439.smethod_0(-435338672);
		radioButton_6.UseVisualStyleBackColor = true;
		radioButton_6.CheckedChanged += comboBox_6_TextChanged;
		radioButton_7.AutoSize = true;
		radioButton_7.Location = new Point(5, 43);
		radioButton_7.Name = Class439.smethod_0(-435338695);
		radioButton_7.Size = new Size(98, 17);
		radioButton_7.TabIndex = 1;
		radioButton_7.Text = Class439.smethod_0(-435338737);
		radioButton_7.UseVisualStyleBackColor = true;
		radioButton_7.CheckedChanged += comboBox_6_TextChanged;
		radioButton_8.AutoSize = true;
		radioButton_8.Checked = true;
		radioButton_8.Location = new Point(5, 20);
		radioButton_8.Name = Class439.smethod_0(-435338729);
		radioButton_8.Size = new Size(75, 17);
		radioButton_8.TabIndex = 0;
		radioButton_8.TabStop = true;
		radioButton_8.Text = Class439.smethod_0(-435337755);
		radioButton_8.UseVisualStyleBackColor = true;
		radioButton_8.CheckedChanged += comboBox_6_TextChanged;
		groupBox_3.Controls.Add(radioButton_9);
		groupBox_3.Controls.Add(radioButton_10);
		groupBox_3.Controls.Add(radioButton_11);
		groupBox_3.Controls.Add(radioButton_12);
		groupBox_3.Controls.Add(radioButton_13);
		groupBox_3.Location = new Point(10, 234);
		groupBox_3.Name = Class439.smethod_0(-435337782);
		groupBox_3.Size = new Size(136, 137);
		groupBox_3.TabIndex = 44;
		groupBox_3.TabStop = false;
		groupBox_3.Text = Class439.smethod_0(-435337767);
		radioButton_9.AutoSize = true;
		radioButton_9.Location = new Point(8, 111);
		radioButton_9.Name = Class439.smethod_0(-435337809);
		radioButton_9.Size = new Size(76, 17);
		radioButton_9.TabIndex = 4;
		radioButton_9.Text = Class439.smethod_0(-435337807);
		radioButton_9.UseVisualStyleBackColor = true;
		radioButton_9.CheckedChanged += comboBox_6_TextChanged;
		radioButton_10.AutoSize = true;
		radioButton_10.Location = new Point(9, 89);
		radioButton_10.Name = Class439.smethod_0(-435337852);
		radioButton_10.Size = new Size(76, 17);
		radioButton_10.TabIndex = 3;
		radioButton_10.Text = Class439.smethod_0(-435337874);
		radioButton_10.UseVisualStyleBackColor = true;
		radioButton_10.CheckedChanged += comboBox_6_TextChanged;
		radioButton_11.AutoSize = true;
		radioButton_11.Location = new Point(9, 66);
		radioButton_11.Name = Class439.smethod_0(-435337859);
		radioButton_11.Size = new Size(101, 17);
		radioButton_11.TabIndex = 2;
		radioButton_11.Text = Class439.smethod_0(-435337918);
		radioButton_11.UseVisualStyleBackColor = true;
		radioButton_11.CheckedChanged += comboBox_6_TextChanged;
		radioButton_12.AutoSize = true;
		radioButton_12.Location = new Point(9, 43);
		radioButton_12.Name = Class439.smethod_0(-435337942);
		radioButton_12.Size = new Size(98, 17);
		radioButton_12.TabIndex = 1;
		radioButton_12.Text = Class439.smethod_0(-435337925);
		radioButton_12.UseVisualStyleBackColor = true;
		radioButton_12.CheckedChanged += comboBox_6_TextChanged;
		radioButton_13.AutoSize = true;
		radioButton_13.Checked = true;
		radioButton_13.Location = new Point(9, 20);
		radioButton_13.Name = Class439.smethod_0(-435337982);
		radioButton_13.Size = new Size(75, 17);
		radioButton_13.TabIndex = 0;
		radioButton_13.TabStop = true;
		radioButton_13.Text = Class439.smethod_0(-435337965);
		radioButton_13.UseVisualStyleBackColor = true;
		radioButton_13.CheckedChanged += comboBox_6_TextChanged;
		groupBox_4.Controls.Add(checkBox_10);
		groupBox_4.Controls.Add(numericUpDown_0);
		groupBox_4.Controls.Add(label_3);
		groupBox_4.Controls.Add(numericUpDown_1);
		groupBox_4.Controls.Add(label_4);
		groupBox_4.Controls.Add(numericUpDown_2);
		groupBox_4.Controls.Add(label_5);
		groupBox_4.Controls.Add(numericUpDown_3);
		groupBox_4.Controls.Add(label_6);
		groupBox_4.Controls.Add(label_7);
		groupBox_4.Controls.Add(label_8);
		groupBox_4.Location = new Point(14, 381);
		groupBox_4.Name = Class439.smethod_0(-435338013);
		groupBox_4.Size = new Size(136, 189);
		groupBox_4.TabIndex = 144;
		groupBox_4.TabStop = false;
		groupBox_4.Text = Class439.smethod_0(-435352802);
		checkBox_10.AutoSize = true;
		checkBox_10.Location = new Point(7, 96);
		checkBox_10.Name = Class439.smethod_0(-435338033);
		checkBox_10.Size = new Size(114, 17);
		checkBox_10.TabIndex = 17;
		checkBox_10.Text = Class439.smethod_0(-435345409);
		checkBox_10.UseVisualStyleBackColor = true;
		checkBox_10.CheckedChanged += comboBox_6_TextChanged;
		numericUpDown_0.Location = new Point(43, 121);
		numericUpDown_0.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435338032);
		numericUpDown_0.Size = new Size(44, 20);
		numericUpDown_0.TabIndex = 15;
		numericUpDown_0.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		numericUpDown_0.ValueChanged += comboBox_6_TextChanged;
		label_3.AutoSize = true;
		label_3.Location = new Point(10, 123);
		label_3.Name = Class439.smethod_0(-435349733);
		label_3.Size = new Size(31, 13);
		label_3.TabIndex = 14;
		label_3.Text = Class439.smethod_0(-435349782);
		numericUpDown_1.Location = new Point(57, 67);
		numericUpDown_1.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435352896);
		numericUpDown_1.Size = new Size(44, 20);
		numericUpDown_1.TabIndex = 8;
		numericUpDown_1.ValueChanged += comboBox_6_TextChanged;
		label_4.AutoSize = true;
		label_4.Location = new Point(105, 44);
		label_4.Name = Class439.smethod_0(-435338076);
		label_4.Size = new Size(29, 13);
		label_4.TabIndex = 7;
		label_4.Text = Class439.smethod_0(-435338058);
		numericUpDown_2.Location = new Point(57, 43);
		numericUpDown_2.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_2.Name = Class439.smethod_0(-435352918);
		numericUpDown_2.Size = new Size(44, 20);
		numericUpDown_2.TabIndex = 6;
		numericUpDown_2.Value = new decimal(new int[4] { 120, 0, 0, 0 });
		numericUpDown_2.ValueChanged += comboBox_6_TextChanged;
		label_5.AutoSize = true;
		label_5.Location = new Point(106, 21);
		label_5.Name = Class439.smethod_0(-435338099);
		label_5.Size = new Size(28, 13);
		label_5.TabIndex = 5;
		label_5.Text = Class439.smethod_0(-435338081);
		numericUpDown_3.Location = new Point(57, 19);
		numericUpDown_3.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_3.Name = Class439.smethod_0(-435352899);
		numericUpDown_3.Size = new Size(44, 20);
		numericUpDown_3.TabIndex = 4;
		numericUpDown_3.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		numericUpDown_3.ValueChanged += comboBox_6_TextChanged;
		label_6.AutoSize = true;
		label_6.Location = new Point(4, 69);
		label_6.Name = Class439.smethod_0(-435338134);
		label_6.Size = new Size(49, 13);
		label_6.TabIndex = 3;
		label_6.Text = Class439.smethod_0(-435338120);
		label_7.AutoSize = true;
		label_7.Location = new Point(9, 45);
		label_7.Name = Class439.smethod_0(-435338168);
		label_7.Size = new Size(42, 13);
		label_7.TabIndex = 2;
		label_7.Text = Class439.smethod_0(-435345635);
		label_8.AutoSize = true;
		label_8.Location = new Point(14, 22);
		label_8.Name = Class439.smethod_0(-435338146);
		label_8.Size = new Size(37, 13);
		label_8.TabIndex = 1;
		label_8.Text = Class439.smethod_0(-435345667);
		groupBox_5.Controls.Add(numericUpDown_4);
		groupBox_5.Controls.Add(checkBox_11);
		groupBox_5.Controls.Add(dateTimePicker_1);
		groupBox_5.Controls.Add(label_9);
		groupBox_5.Controls.Add(radioButton_14);
		groupBox_5.Controls.Add(radioButton_15);
		groupBox_5.Controls.Add(numericUpDown_5);
		groupBox_5.Controls.Add(label_10);
		groupBox_5.Controls.Add(checkBox_12);
		groupBox_5.Controls.Add(checkBox_13);
		groupBox_5.Controls.Add(dateTimePicker_2);
		groupBox_5.Controls.Add(dateTimePicker_3);
		groupBox_5.Controls.Add(label_11);
		groupBox_5.Controls.Add(label_12);
		groupBox_5.Controls.Add(numericUpDown_6);
		groupBox_5.Controls.Add(label_13);
		groupBox_5.Controls.Add(numericUpDown_7);
		groupBox_5.Controls.Add(label_14);
		groupBox_5.Location = new Point(300, 235);
		groupBox_5.Name = Class439.smethod_0(-435338194);
		groupBox_5.Size = new Size(475, 140);
		groupBox_5.TabIndex = 138;
		groupBox_5.TabStop = false;
		groupBox_5.Text = Class439.smethod_0(-435327945);
		numericUpDown_4.Location = new Point(108, 48);
		numericUpDown_4.Maximum = new decimal(new int[4] { 100000, 0, 0, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435338183);
		numericUpDown_4.Size = new Size(58, 20);
		numericUpDown_4.TabIndex = 161;
		numericUpDown_4.Value = new decimal(new int[4] { 200, 0, 0, 0 });
		numericUpDown_4.ValueChanged += comboBox_6_TextChanged;
		checkBox_11.AutoSize = true;
		checkBox_11.Location = new Point(10, 49);
		checkBox_11.Name = Class439.smethod_0(-435338234);
		checkBox_11.Size = new Size(94, 17);
		checkBox_11.TabIndex = 160;
		checkBox_11.Text = Class439.smethod_0(-435337238);
		checkBox_11.UseVisualStyleBackColor = true;
		checkBox_11.CheckedChanged += comboBox_6_TextChanged;
		dateTimePicker_1.CustomFormat = Class439.smethod_0(-435337223);
		dateTimePicker_1.Format = DateTimePickerFormat.Custom;
		dateTimePicker_1.Location = new Point(275, 48);
		dateTimePicker_1.Name = Class439.smethod_0(-435337227);
		dateTimePicker_1.ShowUpDown = true;
		dateTimePicker_1.Size = new Size(63, 20);
		dateTimePicker_1.TabIndex = 159;
		dateTimePicker_1.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		label_9.AutoSize = true;
		label_9.Location = new Point(177, 52);
		label_9.Name = Class439.smethod_0(-435411506);
		label_9.Size = new Size(93, 13);
		label_9.TabIndex = 158;
		label_9.Text = Class439.smethod_0(-435337251);
		radioButton_14.AutoSize = true;
		radioButton_14.Checked = true;
		radioButton_14.Location = new Point(227, 100);
		radioButton_14.Name = Class439.smethod_0(-435343918);
		radioButton_14.Size = new Size(120, 17);
		radioButton_14.TabIndex = 96;
		radioButton_14.TabStop = true;
		radioButton_14.Text = Class439.smethod_0(-435343942);
		radioButton_14.UseVisualStyleBackColor = true;
		radioButton_14.CheckedChanged += comboBox_6_TextChanged;
		radioButton_15.AutoSize = true;
		radioButton_15.Location = new Point(120, 100);
		radioButton_15.Name = Class439.smethod_0(-435344000);
		radioButton_15.Size = new Size(96, 17);
		radioButton_15.TabIndex = 95;
		radioButton_15.Text = Class439.smethod_0(-435343980);
		radioButton_15.UseVisualStyleBackColor = true;
		radioButton_15.CheckedChanged += comboBox_6_TextChanged;
		numericUpDown_5.Location = new Point(70, 74);
		numericUpDown_5.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_5.Name = Class439.smethod_0(-435337286);
		numericUpDown_5.Size = new Size(40, 20);
		numericUpDown_5.TabIndex = 157;
		numericUpDown_5.Value = new decimal(new int[4] { 3, 0, 0, 0 });
		numericUpDown_5.ValueChanged += comboBox_6_TextChanged;
		label_10.AutoSize = true;
		label_10.Location = new Point(11, 76);
		label_10.Name = Class439.smethod_0(-435337336);
		label_10.Size = new Size(59, 13);
		label_10.TabIndex = 156;
		label_10.Text = Class439.smethod_0(-435337313);
		checkBox_12.AutoSize = true;
		checkBox_12.Location = new Point(11, 100);
		checkBox_12.Name = Class439.smethod_0(-435344297);
		checkBox_12.Size = new Size(107, 17);
		checkBox_12.TabIndex = 94;
		checkBox_12.Text = Class439.smethod_0(-435344321);
		checkBox_12.UseVisualStyleBackColor = true;
		checkBox_12.CheckedChanged += comboBox_6_TextChanged;
		checkBox_13.AutoSize = true;
		checkBox_13.Location = new Point(351, 49);
		checkBox_13.Name = Class439.smethod_0(-435337363);
		checkBox_13.Size = new Size(95, 17);
		checkBox_13.TabIndex = 59;
		checkBox_13.Text = Class439.smethod_0(-435337406);
		checkBox_13.UseVisualStyleBackColor = true;
		checkBox_13.CheckedChanged += comboBox_6_TextChanged;
		dateTimePicker_2.CustomFormat = Class439.smethod_0(-435337223);
		dateTimePicker_2.Format = DateTimePickerFormat.Custom;
		dateTimePicker_2.Location = new Point(298, 21);
		dateTimePicker_2.Name = Class439.smethod_0(-435337388);
		dateTimePicker_2.ShowUpDown = true;
		dateTimePicker_2.Size = new Size(63, 20);
		dateTimePicker_2.TabIndex = 43;
		dateTimePicker_2.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_2.ValueChanged += comboBox_6_TextChanged;
		dateTimePicker_3.CustomFormat = Class439.smethod_0(-435350607);
		dateTimePicker_3.Format = DateTimePickerFormat.Custom;
		dateTimePicker_3.Location = new Point(108, 21);
		dateTimePicker_3.Name = Class439.smethod_0(-435337412);
		dateTimePicker_3.ShowUpDown = true;
		dateTimePicker_3.Size = new Size(77, 20);
		dateTimePicker_3.TabIndex = 42;
		dateTimePicker_3.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_3.ValueChanged += comboBox_6_TextChanged;
		label_11.AutoSize = true;
		label_11.Location = new Point(200, 25);
		label_11.Name = Class439.smethod_0(-435337467);
		label_11.Size = new Size(92, 13);
		label_11.TabIndex = 41;
		label_11.Text = Class439.smethod_0(-435337502);
		label_12.AutoSize = true;
		label_12.Location = new Point(8, 25);
		label_12.Name = Class439.smethod_0(-435337526);
		label_12.Size = new Size(92, 13);
		label_12.TabIndex = 40;
		label_12.Text = Class439.smethod_0(-435350783);
		numericUpDown_6.Location = new Point(410, 74);
		numericUpDown_6.Maximum = new decimal(new int[4] { 100000, 0, 0, 0 });
		numericUpDown_6.Name = Class439.smethod_0(-435337520);
		numericUpDown_6.Size = new Size(58, 20);
		numericUpDown_6.TabIndex = 39;
		numericUpDown_6.Value = new decimal(new int[4] { 121, 0, 0, 0 });
		numericUpDown_6.ValueChanged += comboBox_6_TextChanged;
		label_13.AutoSize = true;
		label_13.Location = new Point(337, 76);
		label_13.Name = Class439.smethod_0(-435337561);
		label_13.Size = new Size(67, 13);
		label_13.TabIndex = 38;
		label_13.Text = Class439.smethod_0(-435351521);
		numericUpDown_7.Location = new Point(227, 74);
		numericUpDown_7.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_7.Name = Class439.smethod_0(-435337589);
		numericUpDown_7.Size = new Size(44, 20);
		numericUpDown_7.TabIndex = 37;
		numericUpDown_7.Value = new decimal(new int[4] { 60, 0, 0, 0 });
		numericUpDown_7.ValueChanged += comboBox_6_TextChanged;
		label_14.AutoSize = true;
		label_14.Location = new Point(117, 76);
		label_14.Name = Class439.smethod_0(-435349693);
		label_14.Size = new Size(68, 13);
		label_14.TabIndex = 36;
		label_14.Text = Class439.smethod_0(-435349718);
		groupBox_6.Controls.Add(numericUpDown_8);
		groupBox_6.Controls.Add(label_15);
		groupBox_6.Controls.Add(radioButton_16);
		groupBox_6.Controls.Add(radioButton_17);
		groupBox_6.Controls.Add(label_16);
		groupBox_6.Controls.Add(groupBox_7);
		groupBox_6.Controls.Add(label_19);
		groupBox_6.Controls.Add(numericUpDown_9);
		groupBox_6.Controls.Add(label_20);
		groupBox_6.Controls.Add(numericUpDown_10);
		groupBox_6.Controls.Add(label_21);
		groupBox_6.Controls.Add(checkBox_14);
		groupBox_6.Controls.Add(checkBox_15);
		groupBox_6.Controls.Add(checkBox_16);
		groupBox_6.Location = new Point(400, 83);
		groupBox_6.Name = Class439.smethod_0(-435328364);
		groupBox_6.Size = new Size(381, 149);
		groupBox_6.TabIndex = 137;
		groupBox_6.TabStop = false;
		groupBox_6.Text = Class439.smethod_0(-435328388);
		numericUpDown_8.DecimalPlaces = 2;
		numericUpDown_8.Location = new Point(87, 120);
		numericUpDown_8.Maximum = new decimal(new int[4] { 1215752192, 23, 0, 0 });
		numericUpDown_8.Name = Class439.smethod_0(-435337571);
		numericUpDown_8.Size = new Size(86, 20);
		numericUpDown_8.TabIndex = 56;
		numericUpDown_8.ValueChanged += comboBox_6_TextChanged;
		label_15.AutoSize = true;
		label_15.Location = new Point(20, 123);
		label_15.Name = Class439.smethod_0(-435337626);
		label_15.Size = new Size(62, 13);
		label_15.TabIndex = 55;
		label_15.Text = Class439.smethod_0(-435337656);
		radioButton_16.AutoSize = true;
		radioButton_16.Checked = true;
		radioButton_16.Location = new Point(218, 96);
		radioButton_16.Name = Class439.smethod_0(-435337633);
		radioButton_16.Size = new Size(113, 17);
		radioButton_16.TabIndex = 54;
		radioButton_16.TabStop = true;
		radioButton_16.Text = Class439.smethod_0(-435337692);
		radioButton_16.UseVisualStyleBackColor = true;
		radioButton_16.CheckedChanged += comboBox_6_TextChanged;
		radioButton_17.AutoSize = true;
		radioButton_17.Location = new Point(127, 97);
		radioButton_17.Name = Class439.smethod_0(-435337716);
		radioButton_17.Size = new Size(85, 17);
		radioButton_17.TabIndex = 53;
		radioButton_17.Text = Class439.smethod_0(-435337712);
		radioButton_17.UseVisualStyleBackColor = true;
		radioButton_17.CheckedChanged += comboBox_6_TextChanged;
		label_16.AutoSize = true;
		label_16.Location = new Point(17, 99);
		label_16.Name = Class439.smethod_0(-435336730);
		label_16.Size = new Size(104, 13);
		label_16.TabIndex = 52;
		label_16.Text = Class439.smethod_0(-435336759);
		groupBox_7.Controls.Add(label_17);
		groupBox_7.Controls.Add(comboBox_1);
		groupBox_7.Controls.Add(label_18);
		groupBox_7.Controls.Add(comboBox_2);
		groupBox_7.Location = new Point(151, 20);
		groupBox_7.Name = Class439.smethod_0(-435336792);
		groupBox_7.Size = new Size(107, 71);
		groupBox_7.TabIndex = 51;
		groupBox_7.TabStop = false;
		groupBox_7.Text = Class439.smethod_0(-435336773);
		label_17.AutoSize = true;
		label_17.Location = new Point(6, 47);
		label_17.Name = Class439.smethod_0(-435336823);
		label_17.Size = new Size(33, 13);
		label_17.TabIndex = 34;
		label_17.Text = Class439.smethod_0(-435336814);
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_1.Location = new Point(43, 44);
		comboBox_1.Name = Class439.smethod_0(-435346157);
		comboBox_1.Size = new Size(58, 21);
		comboBox_1.TabIndex = 33;
		comboBox_1.TextChanged += comboBox_6_TextChanged;
		label_18.AutoSize = true;
		label_18.Location = new Point(6, 22);
		label_18.Name = Class439.smethod_0(-435336850);
		label_18.Size = new Size(33, 13);
		label_18.TabIndex = 32;
		label_18.Text = Class439.smethod_0(-435419458);
		comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_2.FormattingEnabled = true;
		comboBox_2.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_2.Location = new Point(43, 19);
		comboBox_2.Name = Class439.smethod_0(-435346220);
		comboBox_2.Size = new Size(58, 21);
		comboBox_2.TabIndex = 31;
		comboBox_2.TextChanged += comboBox_6_TextChanged;
		label_19.AutoSize = true;
		label_19.Location = new Point(354, 51);
		label_19.Name = Class439.smethod_0(-435346932);
		label_19.Size = new Size(20, 13);
		label_19.TabIndex = 40;
		label_19.Text = Class439.smethod_0(-435346665);
		numericUpDown_9.Location = new Point(302, 50);
		numericUpDown_9.Maximum = new decimal(new int[4] { 100000000, 0, 0, 0 });
		numericUpDown_9.Name = Class439.smethod_0(-435336846);
		numericUpDown_9.Size = new Size(44, 20);
		numericUpDown_9.TabIndex = 39;
		numericUpDown_9.ValueChanged += comboBox_6_TextChanged;
		label_20.AutoSize = true;
		label_20.Location = new Point(272, 53);
		label_20.Name = Class439.smethod_0(-435336881);
		label_20.Size = new Size(27, 13);
		label_20.TabIndex = 38;
		label_20.Text = Class439.smethod_0(-435336871);
		numericUpDown_10.Location = new Point(329, 24);
		numericUpDown_10.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_10.Name = Class439.smethod_0(-435346919);
		numericUpDown_10.Size = new Size(44, 20);
		numericUpDown_10.TabIndex = 21;
		numericUpDown_10.ValueChanged += comboBox_6_TextChanged;
		label_21.AutoSize = true;
		label_21.Location = new Point(268, 26);
		label_21.Name = Class439.smethod_0(-435345937);
		label_21.Size = new Size(55, 13);
		label_21.TabIndex = 20;
		label_21.Text = Class439.smethod_0(-435345934);
		checkBox_14.AutoSize = true;
		checkBox_14.Location = new Point(19, 71);
		checkBox_14.Name = Class439.smethod_0(-435336873);
		checkBox_14.Size = new Size(93, 17);
		checkBox_14.TabIndex = 18;
		checkBox_14.Text = Class439.smethod_0(-435336897);
		checkBox_14.UseVisualStyleBackColor = true;
		checkBox_14.CheckedChanged += comboBox_6_TextChanged;
		checkBox_15.AutoSize = true;
		checkBox_15.Location = new Point(19, 46);
		checkBox_15.Name = Class439.smethod_0(-435346144);
		checkBox_15.Size = new Size(126, 17);
		checkBox_15.TabIndex = 15;
		checkBox_15.Text = Class439.smethod_0(-435336959);
		checkBox_15.UseVisualStyleBackColor = true;
		checkBox_15.CheckedChanged += comboBox_6_TextChanged;
		checkBox_16.AutoSize = true;
		checkBox_16.Location = new Point(19, 25);
		checkBox_16.Name = Class439.smethod_0(-435346181);
		checkBox_16.Size = new Size(126, 17);
		checkBox_16.TabIndex = 14;
		checkBox_16.Text = Class439.smethod_0(-435336989);
		checkBox_16.UseVisualStyleBackColor = true;
		checkBox_16.CheckedChanged += comboBox_6_TextChanged;
		groupBox_8.Controls.Add(numericUpDown_11);
		groupBox_8.Controls.Add(label_22);
		groupBox_8.Controls.Add(radioButton_18);
		groupBox_8.Controls.Add(radioButton_19);
		groupBox_8.Controls.Add(label_23);
		groupBox_8.Controls.Add(groupBox_9);
		groupBox_8.Controls.Add(label_26);
		groupBox_8.Controls.Add(numericUpDown_12);
		groupBox_8.Controls.Add(label_27);
		groupBox_8.Controls.Add(numericUpDown_13);
		groupBox_8.Controls.Add(label_28);
		groupBox_8.Controls.Add(checkBox_17);
		groupBox_8.Controls.Add(checkBox_18);
		groupBox_8.Controls.Add(checkBox_19);
		groupBox_8.Location = new Point(11, 80);
		groupBox_8.Name = Class439.smethod_0(-435328549);
		groupBox_8.Size = new Size(365, 152);
		groupBox_8.TabIndex = 136;
		groupBox_8.TabStop = false;
		groupBox_8.Text = Class439.smethod_0(-435328605);
		numericUpDown_11.DecimalPlaces = 2;
		numericUpDown_11.Location = new Point(80, 120);
		numericUpDown_11.Maximum = new decimal(new int[4] { 1410065408, 2, 0, 0 });
		numericUpDown_11.Name = Class439.smethod_0(-435337012);
		numericUpDown_11.Size = new Size(86, 20);
		numericUpDown_11.TabIndex = 52;
		numericUpDown_11.ValueChanged += comboBox_6_TextChanged;
		label_22.AutoSize = true;
		label_22.Location = new Point(13, 123);
		label_22.Name = Class439.smethod_0(-435337007);
		label_22.Size = new Size(62, 13);
		label_22.TabIndex = 51;
		label_22.Text = Class439.smethod_0(-435337656);
		radioButton_18.AutoSize = true;
		radioButton_18.Checked = true;
		radioButton_18.Location = new Point(214, 97);
		radioButton_18.Name = Class439.smethod_0(-435337029);
		radioButton_18.Size = new Size(113, 17);
		radioButton_18.TabIndex = 50;
		radioButton_18.TabStop = true;
		radioButton_18.Text = Class439.smethod_0(-435337692);
		radioButton_18.UseVisualStyleBackColor = true;
		radioButton_18.CheckedChanged += comboBox_6_TextChanged;
		radioButton_19.AutoSize = true;
		radioButton_19.Location = new Point(123, 98);
		radioButton_19.Name = Class439.smethod_0(-435337088);
		radioButton_19.Size = new Size(85, 17);
		radioButton_19.TabIndex = 49;
		radioButton_19.Text = Class439.smethod_0(-435337712);
		radioButton_19.UseVisualStyleBackColor = true;
		radioButton_19.CheckedChanged += comboBox_6_TextChanged;
		label_23.AutoSize = true;
		label_23.Location = new Point(13, 100);
		label_23.Name = Class439.smethod_0(-435337068);
		label_23.Size = new Size(104, 13);
		label_23.TabIndex = 48;
		label_23.Text = Class439.smethod_0(-435336759);
		groupBox_9.Controls.Add(label_24);
		groupBox_9.Controls.Add(comboBox_3);
		groupBox_9.Controls.Add(label_25);
		groupBox_9.Controls.Add(comboBox_4);
		groupBox_9.Location = new Point(147, 15);
		groupBox_9.Name = Class439.smethod_0(-435337089);
		groupBox_9.Size = new Size(107, 71);
		groupBox_9.TabIndex = 47;
		groupBox_9.TabStop = false;
		groupBox_9.Text = Class439.smethod_0(-435336773);
		label_24.AutoSize = true;
		label_24.Location = new Point(6, 47);
		label_24.Name = Class439.smethod_0(-435337138);
		label_24.Size = new Size(33, 13);
		label_24.TabIndex = 34;
		label_24.Text = Class439.smethod_0(-435336814);
		comboBox_3.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_3.FormattingEnabled = true;
		comboBox_3.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_3.Location = new Point(43, 44);
		comboBox_3.Name = Class439.smethod_0(-435345113);
		comboBox_3.Size = new Size(58, 21);
		comboBox_3.TabIndex = 33;
		comboBox_3.TextChanged += comboBox_6_TextChanged;
		label_25.AutoSize = true;
		label_25.Location = new Point(6, 22);
		label_25.Name = Class439.smethod_0(-435337133);
		label_25.Size = new Size(33, 13);
		label_25.TabIndex = 32;
		label_25.Text = Class439.smethod_0(-435419458);
		comboBox_4.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_4.FormattingEnabled = true;
		comboBox_4.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_4.Location = new Point(43, 19);
		comboBox_4.Name = Class439.smethod_0(-435345130);
		comboBox_4.Size = new Size(58, 21);
		comboBox_4.TabIndex = 31;
		comboBox_4.TextChanged += comboBox_6_TextChanged;
		label_26.AutoSize = true;
		label_26.Location = new Point(339, 53);
		label_26.Name = Class439.smethod_0(-435344955);
		label_26.Size = new Size(20, 13);
		label_26.TabIndex = 37;
		label_26.Text = Class439.smethod_0(-435346665);
		numericUpDown_12.Location = new Point(287, 50);
		numericUpDown_12.Maximum = new decimal(new int[4] { 100000000, 0, 0, 0 });
		numericUpDown_12.Name = Class439.smethod_0(-435337177);
		numericUpDown_12.Size = new Size(44, 20);
		numericUpDown_12.TabIndex = 36;
		numericUpDown_12.ValueChanged += comboBox_6_TextChanged;
		label_27.AutoSize = true;
		label_27.Location = new Point(257, 53);
		label_27.Name = Class439.smethod_0(-435337168);
		label_27.Size = new Size(27, 13);
		label_27.TabIndex = 35;
		label_27.Text = Class439.smethod_0(-435336871);
		numericUpDown_13.Location = new Point(317, 20);
		numericUpDown_13.Maximum = new decimal(new int[4] { 100000000, 0, 0, 0 });
		numericUpDown_13.Name = Class439.smethod_0(-435344938);
		numericUpDown_13.Size = new Size(44, 20);
		numericUpDown_13.TabIndex = 21;
		numericUpDown_13.ValueChanged += comboBox_6_TextChanged;
		label_28.AutoSize = true;
		label_28.Location = new Point(257, 23);
		label_28.Name = Class439.smethod_0(-435344988);
		label_28.Size = new Size(55, 13);
		label_28.TabIndex = 20;
		label_28.Text = Class439.smethod_0(-435345934);
		checkBox_17.AutoSize = true;
		checkBox_17.Location = new Point(12, 68);
		checkBox_17.Name = Class439.smethod_0(-435337214);
		checkBox_17.Size = new Size(93, 17);
		checkBox_17.TabIndex = 18;
		checkBox_17.Text = Class439.smethod_0(-435336897);
		checkBox_17.UseVisualStyleBackColor = true;
		checkBox_17.CheckedChanged += comboBox_6_TextChanged;
		checkBox_18.AutoSize = true;
		checkBox_18.Location = new Point(12, 46);
		checkBox_18.Name = Class439.smethod_0(-435345057);
		checkBox_18.Size = new Size(126, 17);
		checkBox_18.TabIndex = 15;
		checkBox_18.Text = Class439.smethod_0(-435336959);
		checkBox_18.UseVisualStyleBackColor = true;
		checkBox_18.CheckedChanged += comboBox_6_TextChanged;
		checkBox_19.AutoSize = true;
		checkBox_19.Location = new Point(13, 22);
		checkBox_19.Name = Class439.smethod_0(-435345137);
		checkBox_19.Size = new Size(126, 17);
		checkBox_19.TabIndex = 14;
		checkBox_19.Text = Class439.smethod_0(-435336989);
		checkBox_19.UseVisualStyleBackColor = true;
		checkBox_19.CheckedChanged += comboBox_6_TextChanged;
		comboBox_5.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_5.FormattingEnabled = true;
		comboBox_5.Location = new Point(494, 48);
		comboBox_5.Name = Class439.smethod_0(-435345714);
		comboBox_5.Size = new Size(285, 21);
		comboBox_5.TabIndex = 135;
		comboBox_5.TextChanged += comboBox_6_TextChanged;
		label_29.AutoSize = true;
		label_29.Location = new Point(395, 51);
		label_29.Name = Class439.smethod_0(-435345706);
		label_29.Size = new Size(77, 13);
		label_29.TabIndex = 134;
		label_29.Text = Class439.smethod_0(-435345742);
		comboBox_6.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_6.FormattingEnabled = true;
		comboBox_6.Location = new Point(91, 48);
		comboBox_6.Name = Class439.smethod_0(-435345232);
		comboBox_6.Size = new Size(285, 21);
		comboBox_6.TabIndex = 133;
		comboBox_6.TextChanged += comboBox_6_TextChanged;
		label_30.AutoSize = true;
		label_30.Location = new Point(3, 51);
		label_30.Name = Class439.smethod_0(-435345256);
		label_30.Size = new Size(77, 13);
		label_30.TabIndex = 132;
		label_30.Text = Class439.smethod_0(-435345308);
		label_31.AutoSize = true;
		label_31.Location = new Point(248, 18);
		label_31.Name = Class439.smethod_0(-435351259);
		label_31.Size = new Size(33, 13);
		label_31.TabIndex = 82;
		label_31.Text = Class439.smethod_0(-435361930);
		tabPage_1.Controls.Add(listBox_0);
		tabPage_1.Controls.Add(splitter_0);
		tabPage_1.Controls.Add(panel_1);
		tabPage_1.Location = new Point(4, 22);
		tabPage_1.Name = Class439.smethod_0(-435347365);
		tabPage_1.Padding = new Padding(3);
		tabPage_1.Size = new Size(1247, 571);
		tabPage_1.TabIndex = 2;
		tabPage_1.Text = Class439.smethod_0(-435347372);
		tabPage_1.UseVisualStyleBackColor = true;
		listBox_0.ContextMenuStrip = contextMenuStrip_3;
		listBox_0.Dock = DockStyle.Fill;
		listBox_0.FormattingEnabled = true;
		listBox_0.Location = new Point(3, 3);
		listBox_0.Name = Class439.smethod_0(-435347421);
		listBox_0.SelectionMode = SelectionMode.MultiExtended;
		listBox_0.Size = new Size(1241, 532);
		listBox_0.TabIndex = 5;
		splitter_0.Dock = DockStyle.Bottom;
		splitter_0.Location = new Point(3, 535);
		splitter_0.Name = Class439.smethod_0(-435346614);
		splitter_0.Size = new Size(1241, 3);
		splitter_0.TabIndex = 1;
		splitter_0.TabStop = false;
		panel_1.Controls.Add(textBox_1);
		panel_1.Controls.Add(label_32);
		panel_1.Dock = DockStyle.Bottom;
		panel_1.Location = new Point(3, 538);
		panel_1.Name = Class439.smethod_0(-435386940);
		panel_1.Size = new Size(1241, 30);
		panel_1.TabIndex = 0;
		textBox_1.Location = new Point(60, 5);
		textBox_1.Name = Class439.smethod_0(-435346598);
		textBox_1.Size = new Size(896, 20);
		textBox_1.TabIndex = 1;
		textBox_1.KeyDown += textBox_1_KeyDown;
		label_32.AutoSize = true;
		label_32.Location = new Point(10, 9);
		label_32.Name = Class439.smethod_0(-435346603);
		label_32.Size = new Size(41, 13);
		label_32.TabIndex = 0;
		label_32.Text = Class439.smethod_0(-435346651);
		tabPage_2.Controls.Add(panel_2);
		tabPage_2.Location = new Point(4, 22);
		tabPage_2.Name = Class439.smethod_0(-435342743);
		tabPage_2.Padding = new Padding(3);
		tabPage_2.Size = new Size(1247, 571);
		tabPage_2.TabIndex = 1;
		tabPage_2.Text = Class439.smethod_0(-435342723);
		tabPage_2.UseVisualStyleBackColor = true;
		panel_2.Controls.Add(splitter_1);
		panel_2.Controls.Add(splitter_2);
		panel_2.Controls.Add(panel_3);
		panel_2.Controls.Add(dataGridView_4);
		panel_2.Dock = DockStyle.Fill;
		panel_2.Location = new Point(3, 3);
		panel_2.Name = Class439.smethod_0(-435342760);
		panel_2.Size = new Size(1241, 565);
		panel_2.TabIndex = 5;
		splitter_1.Dock = DockStyle.Bottom;
		splitter_1.Location = new Point(0, 562);
		splitter_1.Name = Class439.smethod_0(-435359892);
		splitter_1.Size = new Size(1241, 3);
		splitter_1.TabIndex = 10;
		splitter_1.TabStop = false;
		splitter_2.Dock = DockStyle.Top;
		splitter_2.Location = new Point(0, 313);
		splitter_2.Name = Class439.smethod_0(-435361842);
		splitter_2.Size = new Size(1241, 3);
		splitter_2.TabIndex = 8;
		splitter_2.TabStop = false;
		panel_3.Controls.Add(panel_4);
		panel_3.Dock = DockStyle.Fill;
		panel_3.Location = new Point(0, 313);
		panel_3.Name = Class439.smethod_0(-435342763);
		panel_3.Size = new Size(1241, 252);
		panel_3.TabIndex = 7;
		panel_4.Controls.Add(tabControl_0);
		panel_4.Controls.Add(panel_5);
		panel_4.Dock = DockStyle.Fill;
		panel_4.Location = new Point(0, 0);
		panel_4.Name = Class439.smethod_0(-435336214);
		panel_4.Size = new Size(1241, 252);
		panel_4.TabIndex = 0;
		tabControl_0.Controls.Add(tabPage_3);
		tabControl_0.Controls.Add(tabPage_4);
		tabControl_0.Controls.Add(tabPage_5);
		tabControl_0.Controls.Add(tabPage_7);
		tabControl_0.Controls.Add(tabPage_6);
		tabControl_0.Dock = DockStyle.Fill;
		tabControl_0.Location = new Point(0, 36);
		tabControl_0.Name = Class439.smethod_0(-435342789);
		tabControl_0.SelectedIndex = 0;
		tabControl_0.Size = new Size(1241, 216);
		tabControl_0.TabIndex = 1;
		tabPage_3.Controls.Add(dataGridView_0);
		tabPage_3.Location = new Point(4, 22);
		tabPage_3.Name = Class439.smethod_0(-435336217);
		tabPage_3.Padding = new Padding(3);
		tabPage_3.Size = new Size(1233, 190);
		tabPage_3.TabIndex = 0;
		tabPage_3.Text = Class439.smethod_0(-435336245);
		tabPage_3.UseVisualStyleBackColor = true;
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = SystemColors.Control;
		dataGridViewCellStyle.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.True;
		dataGridView_0.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewTextBoxColumn_48, dataGridViewTextBoxColumn_49, dataGridViewTextBoxColumn_50, dataGridViewTextBoxColumn_51, dataGridViewTextBoxColumn_52, dataGridViewTextBoxColumn_53, dataGridViewTextBoxColumn_54, dataGridViewTextBoxColumn_55, dataGridViewTextBoxColumn_56, dataGridViewTextBoxColumn_57, dataGridViewTextBoxColumn_58, dataGridViewTextBoxColumn_59, dataGridViewTextBoxColumn_60, dataGridViewTextBoxColumn_61, dataGridViewTextBoxColumn_62);
		dataGridView_0.ContextMenuStrip = contextMenuStrip_1;
		dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = SystemColors.Window;
		dataGridViewCellStyle2.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
		dataGridView_0.DefaultCellStyle = dataGridViewCellStyle2;
		dataGridView_0.Dock = DockStyle.Fill;
		dataGridView_0.Location = new Point(3, 3);
		dataGridView_0.Name = Class439.smethod_0(-435336252);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.RowHeadersWidth = 51;
		dataGridView_0.RowTemplate.Height = 44;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.Size = new Size(1227, 184);
		dataGridView_0.TabIndex = 9;
		dataGridViewTextBoxColumn_48.HeaderText = Class439.smethod_0(-435336286);
		dataGridViewTextBoxColumn_48.MinimumWidth = 6;
		dataGridViewTextBoxColumn_48.Name = Class439.smethod_0(-435336257);
		dataGridViewTextBoxColumn_48.Width = 125;
		dataGridViewTextBoxColumn_49.HeaderText = Class439.smethod_0(-435336306);
		dataGridViewTextBoxColumn_49.MinimumWidth = 6;
		dataGridViewTextBoxColumn_49.Name = Class439.smethod_0(-435336289);
		dataGridViewTextBoxColumn_49.Width = 50;
		dataGridViewTextBoxColumn_50.HeaderText = Class439.smethod_0(-435336349);
		dataGridViewTextBoxColumn_50.MinimumWidth = 6;
		dataGridViewTextBoxColumn_50.Name = Class439.smethod_0(-435336321);
		dataGridViewTextBoxColumn_50.Width = 50;
		dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_51.DefaultCellStyle = dataGridViewCellStyle3;
		dataGridViewTextBoxColumn_51.HeaderText = Class439.smethod_0(-435336369);
		dataGridViewTextBoxColumn_51.MinimumWidth = 6;
		dataGridViewTextBoxColumn_51.Name = Class439.smethod_0(-435336359);
		dataGridViewTextBoxColumn_51.Width = 150;
		dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_52.DefaultCellStyle = dataGridViewCellStyle4;
		dataGridViewTextBoxColumn_52.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_52.MinimumWidth = 20;
		dataGridViewTextBoxColumn_52.Name = Class439.smethod_0(-435336416);
		dataGridViewTextBoxColumn_52.Width = 80;
		dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_53.DefaultCellStyle = dataGridViewCellStyle5;
		dataGridViewTextBoxColumn_53.HeaderText = Class439.smethod_0(-435336395);
		dataGridViewTextBoxColumn_53.MinimumWidth = 6;
		dataGridViewTextBoxColumn_53.Name = Class439.smethod_0(-435336448);
		dataGridViewTextBoxColumn_53.Width = 40;
		dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_54.DefaultCellStyle = dataGridViewCellStyle6;
		dataGridViewTextBoxColumn_54.HeaderText = Class439.smethod_0(-435336425);
		dataGridViewTextBoxColumn_54.MinimumWidth = 6;
		dataGridViewTextBoxColumn_54.Name = Class439.smethod_0(-435336467);
		dataGridViewTextBoxColumn_54.Width = 40;
		dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_55.DefaultCellStyle = dataGridViewCellStyle7;
		dataGridViewTextBoxColumn_55.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_55.MinimumWidth = 6;
		dataGridViewTextBoxColumn_55.Name = Class439.smethod_0(-435336464);
		dataGridViewTextBoxColumn_55.Width = 132;
		dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_56.DefaultCellStyle = dataGridViewCellStyle8;
		dataGridViewTextBoxColumn_56.HeaderText = Class439.smethod_0(-435336485);
		dataGridViewTextBoxColumn_56.MinimumWidth = 6;
		dataGridViewTextBoxColumn_56.Name = Class439.smethod_0(-435336530);
		dataGridViewTextBoxColumn_56.Width = 125;
		dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_57.DefaultCellStyle = dataGridViewCellStyle9;
		dataGridViewTextBoxColumn_57.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_57.MinimumWidth = 6;
		dataGridViewTextBoxColumn_57.Name = Class439.smethod_0(-435336527);
		dataGridViewTextBoxColumn_57.Width = 125;
		dataGridViewTextBoxColumn_58.HeaderText = Class439.smethod_0(-435336549);
		dataGridViewTextBoxColumn_58.MinimumWidth = 6;
		dataGridViewTextBoxColumn_58.Name = Class439.smethod_0(-435336599);
		dataGridViewTextBoxColumn_58.Width = 50;
		dataGridViewTextBoxColumn_59.HeaderText = Class439.smethod_0(-435336591);
		dataGridViewTextBoxColumn_59.MinimumWidth = 6;
		dataGridViewTextBoxColumn_59.Name = Class439.smethod_0(-435336639);
		dataGridViewTextBoxColumn_59.Width = 50;
		dataGridViewCellStyle10.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_60.DefaultCellStyle = dataGridViewCellStyle10;
		dataGridViewTextBoxColumn_60.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_60.MinimumWidth = 6;
		dataGridViewTextBoxColumn_60.Name = Class439.smethod_0(-435336662);
		dataGridViewTextBoxColumn_60.Width = 50;
		dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_61.DefaultCellStyle = dataGridViewCellStyle11;
		dataGridViewTextBoxColumn_61.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_61.MinimumWidth = 6;
		dataGridViewTextBoxColumn_61.Name = Class439.smethod_0(-435336647);
		dataGridViewTextBoxColumn_61.Width = 50;
		dataGridViewTextBoxColumn_62.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_62.MinimumWidth = 6;
		dataGridViewTextBoxColumn_62.Name = Class439.smethod_0(-435336702);
		dataGridViewTextBoxColumn_62.Width = 80;
		tabPage_4.Controls.Add(dataGridView_1);
		tabPage_4.Location = new Point(4, 22);
		tabPage_4.Name = Class439.smethod_0(-435336687);
		tabPage_4.Padding = new Padding(3);
		tabPage_4.Size = new Size(1233, 190);
		tabPage_4.TabIndex = 1;
		tabPage_4.Text = Class439.smethod_0(-435392151);
		tabPage_4.UseVisualStyleBackColor = true;
		dataGridView_1.AllowUserToAddRows = false;
		dataGridView_1.AllowUserToDeleteRows = false;
		dataGridView_1.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle12.BackColor = SystemColors.Control;
		dataGridViewCellStyle12.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle12.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle12.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle12.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
		dataGridView_1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
		dataGridView_1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_1.Columns.AddRange(dataGridViewTextBoxColumn_63, dataGridViewTextBoxColumn_64, dataGridViewTextBoxColumn_65, dataGridViewTextBoxColumn_66, dataGridViewTextBoxColumn_67, dataGridViewTextBoxColumn_68, dataGridViewTextBoxColumn_69, dataGridViewTextBoxColumn_70, dataGridViewTextBoxColumn_71, dataGridViewTextBoxColumn_72, dataGridViewTextBoxColumn_73, dataGridViewTextBoxColumn_74, dataGridViewTextBoxColumn_75, dataGridViewTextBoxColumn_76, dataGridViewTextBoxColumn_77, dataGridViewTextBoxColumn_78, dataGridViewTextBoxColumn_79, dataGridViewTextBoxColumn_80, dataGridViewTextBoxColumn_81, dataGridViewTextBoxColumn_82, dataGridViewTextBoxColumn_83);
		dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle13.BackColor = SystemColors.Window;
		dataGridViewCellStyle13.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle13.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle13.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle13.WrapMode = DataGridViewTriState.False;
		dataGridView_1.DefaultCellStyle = dataGridViewCellStyle13;
		dataGridView_1.Dock = DockStyle.Fill;
		dataGridView_1.Location = new Point(3, 3);
		dataGridView_1.Name = Class439.smethod_0(-435335707);
		dataGridView_1.RowHeadersVisible = false;
		dataGridView_1.RowHeadersWidth = 51;
		dataGridView_1.RowTemplate.Height = 44;
		dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_1.Size = new Size(1227, 184);
		dataGridView_1.TabIndex = 8;
		dataGridView_1.CellContentClick += dataGridView_1_CellContentClick;
		dataGridViewTextBoxColumn_63.HeaderText = Class439.smethod_0(-435336286);
		dataGridViewTextBoxColumn_63.MinimumWidth = 6;
		dataGridViewTextBoxColumn_63.Name = Class439.smethod_0(-435335741);
		dataGridViewTextBoxColumn_63.Width = 125;
		dataGridViewTextBoxColumn_64.HeaderText = Class439.smethod_0(-435336306);
		dataGridViewTextBoxColumn_64.MinimumWidth = 6;
		dataGridViewTextBoxColumn_64.Name = Class439.smethod_0(-435335724);
		dataGridViewTextBoxColumn_64.Width = 50;
		dataGridViewTextBoxColumn_65.HeaderText = Class439.smethod_0(-435336349);
		dataGridViewTextBoxColumn_65.MinimumWidth = 6;
		dataGridViewTextBoxColumn_65.Name = Class439.smethod_0(-435335752);
		dataGridViewTextBoxColumn_65.Width = 125;
		dataGridViewCellStyle14.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_66.DefaultCellStyle = dataGridViewCellStyle14;
		dataGridViewTextBoxColumn_66.HeaderText = Class439.smethod_0(-435336369);
		dataGridViewTextBoxColumn_66.MinimumWidth = 6;
		dataGridViewTextBoxColumn_66.Name = Class439.smethod_0(-435335806);
		dataGridViewTextBoxColumn_66.Width = 150;
		dataGridViewCellStyle15.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_67.DefaultCellStyle = dataGridViewCellStyle15;
		dataGridViewTextBoxColumn_67.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_67.MinimumWidth = 20;
		dataGridViewTextBoxColumn_67.Name = Class439.smethod_0(-435335787);
		dataGridViewTextBoxColumn_67.Width = 80;
		dataGridViewCellStyle16.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_68.DefaultCellStyle = dataGridViewCellStyle16;
		dataGridViewTextBoxColumn_68.HeaderText = Class439.smethod_0(-435336395);
		dataGridViewTextBoxColumn_68.MinimumWidth = 6;
		dataGridViewTextBoxColumn_68.Name = Class439.smethod_0(-435335810);
		dataGridViewTextBoxColumn_68.Width = 40;
		dataGridViewCellStyle17.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_69.DefaultCellStyle = dataGridViewCellStyle17;
		dataGridViewTextBoxColumn_69.HeaderText = Class439.smethod_0(-435336425);
		dataGridViewTextBoxColumn_69.MinimumWidth = 6;
		dataGridViewTextBoxColumn_69.Name = Class439.smethod_0(-435335859);
		dataGridViewTextBoxColumn_69.Width = 40;
		dataGridViewCellStyle18.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_70.DefaultCellStyle = dataGridViewCellStyle18;
		dataGridViewTextBoxColumn_70.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_70.MinimumWidth = 6;
		dataGridViewTextBoxColumn_70.Name = Class439.smethod_0(-435335856);
		dataGridViewTextBoxColumn_70.Width = 132;
		dataGridViewCellStyle19.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_71.DefaultCellStyle = dataGridViewCellStyle19;
		dataGridViewTextBoxColumn_71.HeaderText = Class439.smethod_0(-435336485);
		dataGridViewTextBoxColumn_71.MinimumWidth = 6;
		dataGridViewTextBoxColumn_71.Name = Class439.smethod_0(-435335877);
		dataGridViewTextBoxColumn_71.Width = 125;
		dataGridViewCellStyle20.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_72.DefaultCellStyle = dataGridViewCellStyle20;
		dataGridViewTextBoxColumn_72.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_72.MinimumWidth = 6;
		dataGridViewTextBoxColumn_72.Name = Class439.smethod_0(-435335936);
		dataGridViewTextBoxColumn_72.Width = 125;
		dataGridViewTextBoxColumn_73.HeaderText = Class439.smethod_0(-435336549);
		dataGridViewTextBoxColumn_73.MinimumWidth = 6;
		dataGridViewTextBoxColumn_73.Name = Class439.smethod_0(-435335960);
		dataGridViewTextBoxColumn_73.Width = 50;
		dataGridViewTextBoxColumn_74.HeaderText = Class439.smethod_0(-435336591);
		dataGridViewTextBoxColumn_74.MinimumWidth = 6;
		dataGridViewTextBoxColumn_74.Name = Class439.smethod_0(-435335951);
		dataGridViewTextBoxColumn_74.Width = 50;
		dataGridViewCellStyle21.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_75.DefaultCellStyle = dataGridViewCellStyle21;
		dataGridViewTextBoxColumn_75.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_75.MinimumWidth = 6;
		dataGridViewTextBoxColumn_75.Name = Class439.smethod_0(-435335973);
		dataGridViewTextBoxColumn_75.Width = 50;
		dataGridViewCellStyle22.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_76.DefaultCellStyle = dataGridViewCellStyle22;
		dataGridViewTextBoxColumn_76.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_76.MinimumWidth = 6;
		dataGridViewTextBoxColumn_76.Name = Class439.smethod_0(-435336020);
		dataGridViewTextBoxColumn_76.Width = 50;
		dataGridViewCellStyle23.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_77.DefaultCellStyle = dataGridViewCellStyle23;
		dataGridViewTextBoxColumn_77.HeaderText = Class439.smethod_0(-435336009);
		dataGridViewTextBoxColumn_77.MinimumWidth = 6;
		dataGridViewTextBoxColumn_77.Name = Class439.smethod_0(-435336060);
		dataGridViewTextBoxColumn_77.Width = 132;
		dataGridViewCellStyle24.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_78.DefaultCellStyle = dataGridViewCellStyle24;
		dataGridViewTextBoxColumn_78.HeaderText = Class439.smethod_0(-435336086);
		dataGridViewTextBoxColumn_78.MinimumWidth = 6;
		dataGridViewTextBoxColumn_78.Name = Class439.smethod_0(-435336065);
		dataGridViewTextBoxColumn_78.Width = 125;
		dataGridViewCellStyle25.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_79.DefaultCellStyle = dataGridViewCellStyle25;
		dataGridViewTextBoxColumn_79.HeaderText = Class439.smethod_0(-435336128);
		dataGridViewTextBoxColumn_79.MinimumWidth = 6;
		dataGridViewTextBoxColumn_79.Name = Class439.smethod_0(-435336106);
		dataGridViewTextBoxColumn_79.Width = 125;
		dataGridViewTextBoxColumn_80.HeaderText = Class439.smethod_0(-435336155);
		dataGridViewTextBoxColumn_80.MinimumWidth = 6;
		dataGridViewTextBoxColumn_80.Name = Class439.smethod_0(-435336182);
		dataGridViewTextBoxColumn_80.Width = 50;
		dataGridViewCellStyle26.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_81.DefaultCellStyle = dataGridViewCellStyle26;
		dataGridViewTextBoxColumn_81.HeaderText = Class439.smethod_0(-435340887);
		dataGridViewTextBoxColumn_81.MinimumWidth = 6;
		dataGridViewTextBoxColumn_81.Name = Class439.smethod_0(-435336163);
		dataGridViewTextBoxColumn_81.Width = 50;
		dataGridViewCellStyle27.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_82.DefaultCellStyle = dataGridViewCellStyle27;
		dataGridViewTextBoxColumn_82.HeaderText = Class439.smethod_0(-435340926);
		dataGridViewTextBoxColumn_82.MinimumWidth = 6;
		dataGridViewTextBoxColumn_82.Name = Class439.smethod_0(-435335187);
		dataGridViewTextBoxColumn_82.Width = 50;
		dataGridViewTextBoxColumn_83.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_83.MinimumWidth = 6;
		dataGridViewTextBoxColumn_83.Name = Class439.smethod_0(-435335177);
		dataGridViewTextBoxColumn_83.Width = 50;
		tabPage_5.Controls.Add(dataGridView_2);
		tabPage_5.Location = new Point(4, 22);
		tabPage_5.Name = Class439.smethod_0(-435335208);
		tabPage_5.Padding = new Padding(3);
		tabPage_5.Size = new Size(1233, 190);
		tabPage_5.TabIndex = 3;
		tabPage_5.Text = Class439.smethod_0(-435375785);
		tabPage_5.UseVisualStyleBackColor = true;
		dataGridView_2.AllowUserToAddRows = false;
		dataGridView_2.AllowUserToDeleteRows = false;
		dataGridView_2.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle28.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle28.BackColor = SystemColors.Control;
		dataGridViewCellStyle28.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle28.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle28.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle28.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle28.WrapMode = DataGridViewTriState.True;
		dataGridView_2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle28;
		dataGridView_2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_2.Columns.AddRange(dataGridViewTextBoxColumn_22, dataGridViewTextBoxColumn_23, dataGridViewTextBoxColumn_24, dataGridViewTextBoxColumn_25, dataGridViewTextBoxColumn_26, dataGridViewTextBoxColumn_27, dataGridViewTextBoxColumn_28, dataGridViewTextBoxColumn_29, dataGridViewTextBoxColumn_30, dataGridViewTextBoxColumn_31, dataGridViewTextBoxColumn_32, dataGridViewTextBoxColumn_33, dataGridViewTextBoxColumn_34);
		dataGridView_2.ContextMenuStrip = contextMenuStrip_4;
		dataGridViewCellStyle29.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle29.BackColor = SystemColors.Window;
		dataGridViewCellStyle29.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle29.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle29.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle29.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle29.WrapMode = DataGridViewTriState.False;
		dataGridView_2.DefaultCellStyle = dataGridViewCellStyle29;
		dataGridView_2.Dock = DockStyle.Fill;
		dataGridView_2.Location = new Point(3, 3);
		dataGridView_2.Name = Class439.smethod_0(-435335251);
		dataGridView_2.RowHeadersVisible = false;
		dataGridView_2.RowHeadersWidth = 51;
		dataGridView_2.RowTemplate.Height = 44;
		dataGridView_2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_2.Size = new Size(1227, 184);
		dataGridView_2.TabIndex = 10;
		dataGridViewTextBoxColumn_22.HeaderText = Class439.smethod_0(-435336286);
		dataGridViewTextBoxColumn_22.MinimumWidth = 6;
		dataGridViewTextBoxColumn_22.Name = Class439.smethod_0(-435335288);
		dataGridViewTextBoxColumn_22.Width = 125;
		dataGridViewTextBoxColumn_23.HeaderText = Class439.smethod_0(-435336306);
		dataGridViewTextBoxColumn_23.MinimumWidth = 6;
		dataGridViewTextBoxColumn_23.Name = Class439.smethod_0(-435335319);
		dataGridViewTextBoxColumn_23.Width = 50;
		dataGridViewTextBoxColumn_24.HeaderText = Class439.smethod_0(-435336349);
		dataGridViewTextBoxColumn_24.MinimumWidth = 6;
		dataGridViewTextBoxColumn_24.Name = Class439.smethod_0(-435335310);
		dataGridViewTextBoxColumn_24.Width = 50;
		dataGridViewCellStyle30.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_25.DefaultCellStyle = dataGridViewCellStyle30;
		dataGridViewTextBoxColumn_25.HeaderText = Class439.smethod_0(-435336369);
		dataGridViewTextBoxColumn_25.MinimumWidth = 6;
		dataGridViewTextBoxColumn_25.Name = Class439.smethod_0(-435335355);
		dataGridViewTextBoxColumn_25.Width = 150;
		dataGridViewCellStyle31.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_26.DefaultCellStyle = dataGridViewCellStyle31;
		dataGridViewTextBoxColumn_26.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_26.MinimumWidth = 20;
		dataGridViewTextBoxColumn_26.Name = Class439.smethod_0(-435335379);
		dataGridViewTextBoxColumn_26.Width = 80;
		dataGridViewCellStyle32.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_27.DefaultCellStyle = dataGridViewCellStyle32;
		dataGridViewTextBoxColumn_27.HeaderText = Class439.smethod_0(-435336395);
		dataGridViewTextBoxColumn_27.MinimumWidth = 6;
		dataGridViewTextBoxColumn_27.Name = Class439.smethod_0(-435335369);
		dataGridViewTextBoxColumn_27.Width = 40;
		dataGridViewCellStyle33.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_28.DefaultCellStyle = dataGridViewCellStyle33;
		dataGridViewTextBoxColumn_28.HeaderText = Class439.smethod_0(-435336425);
		dataGridViewTextBoxColumn_28.MinimumWidth = 6;
		dataGridViewTextBoxColumn_28.Name = Class439.smethod_0(-435335397);
		dataGridViewTextBoxColumn_28.Width = 40;
		dataGridViewCellStyle34.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_29.DefaultCellStyle = dataGridViewCellStyle34;
		dataGridViewTextBoxColumn_29.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_29.MinimumWidth = 6;
		dataGridViewTextBoxColumn_29.Name = Class439.smethod_0(-435335441);
		dataGridViewTextBoxColumn_29.Width = 132;
		dataGridViewCellStyle35.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_30.DefaultCellStyle = dataGridViewCellStyle35;
		dataGridViewTextBoxColumn_30.HeaderText = Class439.smethod_0(-435336485);
		dataGridViewTextBoxColumn_30.MinimumWidth = 6;
		dataGridViewTextBoxColumn_30.Name = Class439.smethod_0(-435335433);
		dataGridViewTextBoxColumn_30.Width = 125;
		dataGridViewCellStyle36.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_31.DefaultCellStyle = dataGridViewCellStyle36;
		dataGridViewTextBoxColumn_31.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_31.MinimumWidth = 6;
		dataGridViewTextBoxColumn_31.Name = Class439.smethod_0(-435335459);
		dataGridViewTextBoxColumn_31.Width = 125;
		dataGridViewCellStyle37.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_32.DefaultCellStyle = dataGridViewCellStyle37;
		dataGridViewTextBoxColumn_32.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_32.MinimumWidth = 6;
		dataGridViewTextBoxColumn_32.Name = Class439.smethod_0(-435335494);
		dataGridViewTextBoxColumn_32.Width = 50;
		dataGridViewCellStyle38.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_33.DefaultCellStyle = dataGridViewCellStyle38;
		dataGridViewTextBoxColumn_33.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_33.MinimumWidth = 6;
		dataGridViewTextBoxColumn_33.Name = Class439.smethod_0(-435335540);
		dataGridViewTextBoxColumn_33.Width = 50;
		dataGridViewTextBoxColumn_34.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_34.MinimumWidth = 6;
		dataGridViewTextBoxColumn_34.Name = Class439.smethod_0(-435335532);
		dataGridViewTextBoxColumn_34.Width = 80;
		tabPage_7.Controls.Add(dataGridView_5);
		tabPage_7.Location = new Point(4, 22);
		tabPage_7.Name = Class439.smethod_0(-435335566);
		tabPage_7.Padding = new Padding(3);
		tabPage_7.Size = new Size(1233, 190);
		tabPage_7.TabIndex = 4;
		tabPage_7.Text = Class439.smethod_0(-435420015);
		tabPage_7.UseVisualStyleBackColor = true;
		dataGridView_5.AllowUserToAddRows = false;
		dataGridView_5.AllowUserToDeleteRows = false;
		dataGridView_5.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle39.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle39.BackColor = SystemColors.Control;
		dataGridViewCellStyle39.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle39.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle39.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle39.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle39.WrapMode = DataGridViewTriState.True;
		dataGridView_5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle39;
		dataGridView_5.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_5.Columns.AddRange(dataGridViewTextBoxColumn_35, dataGridViewTextBoxColumn_36, dataGridViewTextBoxColumn_37, dataGridViewTextBoxColumn_38, dataGridViewTextBoxColumn_39, dataGridViewTextBoxColumn_40, dataGridViewTextBoxColumn_41, dataGridViewTextBoxColumn_42, dataGridViewTextBoxColumn_43, dataGridViewTextBoxColumn_44, dataGridViewTextBoxColumn_45, dataGridViewTextBoxColumn_46, dataGridViewTextBoxColumn_47);
		dataGridView_5.ContextMenuStrip = contextMenuStrip_5;
		dataGridViewCellStyle40.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle40.BackColor = SystemColors.Window;
		dataGridViewCellStyle40.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle40.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle40.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle40.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle40.WrapMode = DataGridViewTriState.False;
		dataGridView_5.DefaultCellStyle = dataGridViewCellStyle40;
		dataGridView_5.Dock = DockStyle.Fill;
		dataGridView_5.Location = new Point(3, 3);
		dataGridView_5.Name = Class439.smethod_0(-435335612);
		dataGridView_5.RowHeadersVisible = false;
		dataGridView_5.RowHeadersWidth = 51;
		dataGridView_5.RowTemplate.Height = 44;
		dataGridView_5.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_5.Size = new Size(1227, 184);
		dataGridView_5.TabIndex = 11;
		dataGridViewTextBoxColumn_35.HeaderText = Class439.smethod_0(-435336286);
		dataGridViewTextBoxColumn_35.MinimumWidth = 6;
		dataGridViewTextBoxColumn_35.Name = Class439.smethod_0(-435335648);
		dataGridViewTextBoxColumn_35.Width = 125;
		dataGridViewTextBoxColumn_36.HeaderText = Class439.smethod_0(-435336306);
		dataGridViewTextBoxColumn_36.MinimumWidth = 6;
		dataGridViewTextBoxColumn_36.Name = Class439.smethod_0(-435335674);
		dataGridViewTextBoxColumn_36.Width = 50;
		dataGridViewTextBoxColumn_37.HeaderText = Class439.smethod_0(-435336349);
		dataGridViewTextBoxColumn_37.MinimumWidth = 6;
		dataGridViewTextBoxColumn_37.Name = Class439.smethod_0(-435310104);
		dataGridViewTextBoxColumn_37.Width = 50;
		dataGridViewCellStyle41.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_38.DefaultCellStyle = dataGridViewCellStyle41;
		dataGridViewTextBoxColumn_38.HeaderText = Class439.smethod_0(-435336369);
		dataGridViewTextBoxColumn_38.MinimumWidth = 6;
		dataGridViewTextBoxColumn_38.Name = Class439.smethod_0(-435310096);
		dataGridViewTextBoxColumn_38.Width = 150;
		dataGridViewCellStyle42.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_39.DefaultCellStyle = dataGridViewCellStyle42;
		dataGridViewTextBoxColumn_39.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_39.MinimumWidth = 20;
		dataGridViewTextBoxColumn_39.Name = Class439.smethod_0(-435310119);
		dataGridViewTextBoxColumn_39.Width = 80;
		dataGridViewCellStyle43.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_40.DefaultCellStyle = dataGridViewCellStyle43;
		dataGridViewTextBoxColumn_40.HeaderText = Class439.smethod_0(-435336395);
		dataGridViewTextBoxColumn_40.MinimumWidth = 6;
		dataGridViewTextBoxColumn_40.Name = Class439.smethod_0(-435310176);
		dataGridViewTextBoxColumn_40.Width = 40;
		dataGridViewCellStyle44.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_41.DefaultCellStyle = dataGridViewCellStyle44;
		dataGridViewTextBoxColumn_41.HeaderText = Class439.smethod_0(-435336425);
		dataGridViewTextBoxColumn_41.MinimumWidth = 6;
		dataGridViewTextBoxColumn_41.Name = Class439.smethod_0(-435310155);
		dataGridViewTextBoxColumn_41.Width = 40;
		dataGridViewCellStyle45.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_42.DefaultCellStyle = dataGridViewCellStyle45;
		dataGridViewTextBoxColumn_42.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_42.MinimumWidth = 6;
		dataGridViewTextBoxColumn_42.Name = Class439.smethod_0(-435310178);
		dataGridViewTextBoxColumn_42.Width = 132;
		dataGridViewCellStyle46.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_43.DefaultCellStyle = dataGridViewCellStyle46;
		dataGridViewTextBoxColumn_43.HeaderText = Class439.smethod_0(-435336485);
		dataGridViewTextBoxColumn_43.MinimumWidth = 6;
		dataGridViewTextBoxColumn_43.Name = Class439.smethod_0(-435310233);
		dataGridViewTextBoxColumn_43.Width = 125;
		dataGridViewCellStyle47.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_44.DefaultCellStyle = dataGridViewCellStyle47;
		dataGridViewTextBoxColumn_44.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_44.MinimumWidth = 6;
		dataGridViewTextBoxColumn_44.Name = Class439.smethod_0(-435310270);
		dataGridViewTextBoxColumn_44.Width = 125;
		dataGridViewCellStyle48.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_45.DefaultCellStyle = dataGridViewCellStyle48;
		dataGridViewTextBoxColumn_45.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_45.MinimumWidth = 6;
		dataGridViewTextBoxColumn_45.Name = Class439.smethod_0(-435310296);
		dataGridViewTextBoxColumn_45.Width = 50;
		dataGridViewCellStyle49.WrapMode = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_46.DefaultCellStyle = dataGridViewCellStyle49;
		dataGridViewTextBoxColumn_46.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_46.MinimumWidth = 6;
		dataGridViewTextBoxColumn_46.Name = Class439.smethod_0(-435310285);
		dataGridViewTextBoxColumn_46.Width = 50;
		dataGridViewTextBoxColumn_47.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_47.MinimumWidth = 6;
		dataGridViewTextBoxColumn_47.Name = Class439.smethod_0(-435310312);
		dataGridViewTextBoxColumn_47.Width = 80;
		contextMenuStrip_5.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_5.Items.AddRange(new ToolStripItem[1] { toolStripMenuItem_23 });
		contextMenuStrip_5.Name = Class439.smethod_0(-435331112);
		contextMenuStrip_5.Size = new Size(118, 26);
		toolStripMenuItem_23.Name = Class439.smethod_0(-435310361);
		toolStripMenuItem_23.Size = new Size(117, 22);
		toolStripMenuItem_23.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_23.Click += toolStripMenuItem_23_Click;
		tabPage_6.Controls.Add(dataGridView_3);
		tabPage_6.Location = new Point(4, 22);
		tabPage_6.Name = Class439.smethod_0(-435310388);
		tabPage_6.Padding = new Padding(3);
		tabPage_6.Size = new Size(1233, 190);
		tabPage_6.TabIndex = 2;
		tabPage_6.Text = Class439.smethod_0(-435310372);
		tabPage_6.UseVisualStyleBackColor = true;
		dataGridView_3.AllowUserToAddRows = false;
		dataGridView_3.AllowUserToDeleteRows = false;
		dataGridView_3.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle50.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle50.BackColor = SystemColors.Control;
		dataGridViewCellStyle50.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle50.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle50.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle50.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle50.WrapMode = DataGridViewTriState.True;
		dataGridView_3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle50;
		dataGridView_3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_3.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1);
		dataGridView_3.ContextMenuStrip = contextMenuStrip_2;
		dataGridViewCellStyle51.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle51.BackColor = SystemColors.Window;
		dataGridViewCellStyle51.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle51.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle51.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle51.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle51.WrapMode = DataGridViewTriState.False;
		dataGridView_3.DefaultCellStyle = dataGridViewCellStyle51;
		dataGridView_3.Dock = DockStyle.Fill;
		dataGridView_3.Location = new Point(3, 3);
		dataGridView_3.Name = Class439.smethod_0(-435310418);
		dataGridView_3.RowHeadersVisible = false;
		dataGridView_3.RowHeadersWidth = 51;
		dataGridView_3.RowTemplate.Height = 44;
		dataGridView_3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_3.Size = new Size(1227, 184);
		dataGridView_3.TabIndex = 9;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435417848);
		dataGridViewTextBoxColumn_0.MinimumWidth = 6;
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435310416);
		dataGridViewTextBoxColumn_0.Width = 125;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435310464);
		dataGridViewTextBoxColumn_1.MinimumWidth = 6;
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435310441);
		dataGridViewTextBoxColumn_1.Width = 125;
		panel_5.BorderStyle = BorderStyle.FixedSingle;
		panel_5.Controls.Add(label_33);
		panel_5.Dock = DockStyle.Top;
		panel_5.Location = new Point(0, 0);
		panel_5.Name = Class439.smethod_0(-435310491);
		panel_5.Size = new Size(1241, 36);
		panel_5.TabIndex = 0;
		label_33.Anchor = AnchorStyles.Left | AnchorStyles.Right;
		label_33.AutoSize = true;
		label_33.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 204);
		label_33.Location = new Point(515, 13);
		label_33.Name = Class439.smethod_0(-435310520);
		label_33.Size = new Size(39, 13);
		label_33.TabIndex = 0;
		label_33.Text = Class439.smethod_0(-435310501);
		dataGridView_4.AllowUserToAddRows = false;
		dataGridView_4.AllowUserToDeleteRows = false;
		dataGridView_4.AllowUserToResizeRows = false;
		dataGridView_4.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_4.ColumnHeadersHeight = 42;
		dataGridView_4.Columns.AddRange(dataGridViewCheckBoxColumn_0, dataGridViewCheckBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewTextBoxColumn_5, dataGridViewTextBoxColumn_6, dataGridViewTextBoxColumn_7, dataGridViewTextBoxColumn_8, dataGridViewTextBoxColumn_9, dataGridViewTextBoxColumn_10, dataGridViewTextBoxColumn_11, dataGridViewTextBoxColumn_12, dataGridViewTextBoxColumn_13, dataGridViewTextBoxColumn_14, dataGridViewTextBoxColumn_15, dataGridViewTextBoxColumn_16, dataGridViewTextBoxColumn_17, dataGridViewTextBoxColumn_18, dataGridViewTextBoxColumn_19, dataGridViewTextBoxColumn_20, dataGridViewTextBoxColumn_21);
		dataGridView_4.ContextMenuStrip = contextMenuStrip_0;
		dataGridViewCellStyle52.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle52.BackColor = SystemColors.Window;
		dataGridViewCellStyle52.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle52.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle52.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle52.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle52.WrapMode = DataGridViewTriState.False;
		dataGridView_4.DefaultCellStyle = dataGridViewCellStyle52;
		dataGridView_4.Dock = DockStyle.Top;
		dataGridView_4.GridColor = SystemColors.ButtonHighlight;
		dataGridView_4.Location = new Point(0, 0);
		dataGridView_4.MultiSelect = false;
		dataGridView_4.Name = Class439.smethod_0(-435310505);
		dataGridView_4.RowHeadersVisible = false;
		dataGridView_4.RowHeadersWidth = 51;
		dataGridView_4.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_4.ShowCellToolTips = false;
		dataGridView_4.Size = new Size(1241, 313);
		dataGridView_4.TabIndex = 5;
		dataGridView_4.CellContentClick += dataGridView_4_CellContentClick;
		dataGridView_4.CellMouseClick += dataGridView_4_CellMouseClick;
		dataGridView_4.CellValueChanged += dataGridView_4_CellValueChanged;
		dataGridView_4.RowStateChanged += dataGridView_4_RowStateChanged;
		dataGridView_4.KeyUp += dataGridView_4_KeyUp;
		dataGridViewCheckBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewCheckBoxColumn_0.Frozen = true;
		dataGridViewCheckBoxColumn_0.HeaderText = Class439.smethod_0(-435340321);
		dataGridViewCheckBoxColumn_0.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_0.Name = Class439.smethod_0(-435310533);
		dataGridViewCheckBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_0.Width = 50;
		dataGridViewCheckBoxColumn_1.HeaderText = Class439.smethod_0(-435310577);
		dataGridViewCheckBoxColumn_1.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_1.Name = Class439.smethod_0(-435310576);
		dataGridViewCheckBoxColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_1.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_1.ToolTipText = Class439.smethod_0(-435309574);
		dataGridViewCheckBoxColumn_1.Width = 50;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435361930);
		dataGridViewTextBoxColumn_2.MinimumWidth = 6;
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435309610);
		dataGridViewTextBoxColumn_2.Width = 50;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435309660);
		dataGridViewTextBoxColumn_3.MinimumWidth = 6;
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435309642);
		dataGridViewTextBoxColumn_3.Resizable = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_3.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn_3.Width = 125;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435309672);
		dataGridViewTextBoxColumn_4.MinimumWidth = 6;
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435309718);
		dataGridViewTextBoxColumn_4.Resizable = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_4.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn_4.Width = 125;
		dataGridViewTextBoxColumn_5.HeaderText = Class439.smethod_0(-435309700);
		dataGridViewTextBoxColumn_5.MinimumWidth = 6;
		dataGridViewTextBoxColumn_5.Name = Class439.smethod_0(-435309752);
		dataGridViewTextBoxColumn_5.Width = 50;
		dataGridViewTextBoxColumn_6.HeaderText = Class439.smethod_0(-435309734);
		dataGridViewTextBoxColumn_6.MinimumWidth = 6;
		dataGridViewTextBoxColumn_6.Name = Class439.smethod_0(-435309738);
		dataGridViewTextBoxColumn_6.Width = 50;
		dataGridViewTextBoxColumn_7.HeaderText = Class439.smethod_0(-435309792);
		dataGridViewTextBoxColumn_7.MinimumWidth = 6;
		dataGridViewTextBoxColumn_7.Name = Class439.smethod_0(-435309769);
		dataGridViewTextBoxColumn_7.Width = 50;
		dataGridViewTextBoxColumn_8.HeaderText = Class439.smethod_0(-435309798);
		dataGridViewTextBoxColumn_8.MinimumWidth = 6;
		dataGridViewTextBoxColumn_8.Name = Class439.smethod_0(-435309842);
		dataGridViewTextBoxColumn_8.Width = 50;
		dataGridViewTextBoxColumn_9.HeaderText = Class439.smethod_0(-435309838);
		dataGridViewTextBoxColumn_9.MinimumWidth = 6;
		dataGridViewTextBoxColumn_9.Name = Class439.smethod_0(-435340043);
		dataGridViewTextBoxColumn_9.Width = 50;
		dataGridViewTextBoxColumn_10.HeaderText = Class439.smethod_0(-435309885);
		dataGridViewTextBoxColumn_10.MinimumWidth = 6;
		dataGridViewTextBoxColumn_10.Name = Class439.smethod_0(-435340120);
		dataGridViewTextBoxColumn_10.Width = 50;
		dataGridViewCellStyle53.BackColor = Color.White;
		dataGridViewCellStyle53.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle53.SelectionForeColor = Color.White;
		dataGridViewTextBoxColumn_11.DefaultCellStyle = dataGridViewCellStyle53;
		dataGridViewTextBoxColumn_11.HeaderText = Class439.smethod_0(-435309872);
		dataGridViewTextBoxColumn_11.MinimumWidth = 6;
		dataGridViewTextBoxColumn_11.Name = Class439.smethod_0(-435309913);
		dataGridViewTextBoxColumn_11.Width = 50;
		dataGridViewCellStyle54.BackColor = Color.White;
		dataGridViewCellStyle54.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle54.SelectionForeColor = Color.White;
		dataGridViewTextBoxColumn_12.DefaultCellStyle = dataGridViewCellStyle54;
		dataGridViewTextBoxColumn_12.HeaderText = Class439.smethod_0(-435309942);
		dataGridViewTextBoxColumn_12.MinimumWidth = 6;
		dataGridViewTextBoxColumn_12.Name = Class439.smethod_0(-435309927);
		dataGridViewTextBoxColumn_12.Width = 50;
		dataGridViewTextBoxColumn_13.HeaderText = Class439.smethod_0(-435309972);
		dataGridViewTextBoxColumn_13.MinimumWidth = 6;
		dataGridViewTextBoxColumn_13.Name = Class439.smethod_0(-435309965);
		dataGridViewTextBoxColumn_13.Width = 50;
		dataGridViewTextBoxColumn_14.HeaderText = Class439.smethod_0(-435310010);
		dataGridViewTextBoxColumn_14.MinimumWidth = 6;
		dataGridViewTextBoxColumn_14.Name = Class439.smethod_0(-435309995);
		dataGridViewTextBoxColumn_14.Width = 50;
		dataGridViewCellStyle55.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 204);
		dataGridViewTextBoxColumn_15.DefaultCellStyle = dataGridViewCellStyle55;
		dataGridViewTextBoxColumn_15.HeaderText = Class439.smethod_0(-435326865);
		dataGridViewTextBoxColumn_15.MinimumWidth = 6;
		dataGridViewTextBoxColumn_15.Name = Class439.smethod_0(-435310024);
		dataGridViewTextBoxColumn_15.Width = 50;
		dataGridViewCellStyle56.Font = new Font(Class439.smethod_0(-435412168), 9.75f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewTextBoxColumn_16.DefaultCellStyle = dataGridViewCellStyle56;
		dataGridViewTextBoxColumn_16.HeaderText = Class439.smethod_0(-435310069);
		dataGridViewTextBoxColumn_16.MinimumWidth = 6;
		dataGridViewTextBoxColumn_16.Name = Class439.smethod_0(-435347105);
		dataGridViewTextBoxColumn_16.Width = 50;
		dataGridViewCellStyle57.Font = new Font(Class439.smethod_0(-435412168), 9.75f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewTextBoxColumn_17.DefaultCellStyle = dataGridViewCellStyle57;
		dataGridViewTextBoxColumn_17.HeaderText = Class439.smethod_0(-435310056);
		dataGridViewTextBoxColumn_17.MinimumWidth = 6;
		dataGridViewTextBoxColumn_17.Name = Class439.smethod_0(-435347149);
		dataGridViewTextBoxColumn_17.Width = 50;
		dataGridViewCellStyle58.Font = new Font(Class439.smethod_0(-435412168), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 204);
		dataGridViewTextBoxColumn_18.DefaultCellStyle = dataGridViewCellStyle58;
		dataGridViewTextBoxColumn_18.HeaderText = Class439.smethod_0(-435309079);
		dataGridViewTextBoxColumn_18.MinimumWidth = 6;
		dataGridViewTextBoxColumn_18.Name = Class439.smethod_0(-435347178);
		dataGridViewTextBoxColumn_18.Width = 50;
		dataGridViewCellStyle59.Font = new Font(Class439.smethod_0(-435412168), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 204);
		dataGridViewTextBoxColumn_19.DefaultCellStyle = dataGridViewCellStyle59;
		dataGridViewTextBoxColumn_19.HeaderText = Class439.smethod_0(-435309063);
		dataGridViewTextBoxColumn_19.MinimumWidth = 6;
		dataGridViewTextBoxColumn_19.Name = Class439.smethod_0(-435347212);
		dataGridViewTextBoxColumn_19.Width = 50;
		dataGridViewTextBoxColumn_20.HeaderText = Class439.smethod_0(-435309111);
		dataGridViewTextBoxColumn_20.MinimumWidth = 6;
		dataGridViewTextBoxColumn_20.Name = Class439.smethod_0(-435309092);
		dataGridViewTextBoxColumn_20.Width = 50;
		dataGridViewTextBoxColumn_21.HeaderText = Class439.smethod_0(-435309152);
		dataGridViewTextBoxColumn_21.MinimumWidth = 6;
		dataGridViewTextBoxColumn_21.Name = Class439.smethod_0(-435309129);
		dataGridViewTextBoxColumn_21.Width = 50;
		tabControl_1.Controls.Add(tabPage_2);
		tabControl_1.Controls.Add(tabPage_1);
		tabControl_1.Controls.Add(tabPage_0);
		tabControl_1.Dock = DockStyle.Fill;
		tabControl_1.Location = new Point(0, 38);
		tabControl_1.Name = Class439.smethod_0(-435342693);
		tabControl_1.SelectedIndex = 0;
		tabControl_1.Size = new Size(1255, 597);
		tabControl_1.TabIndex = 4;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(1255, 635);
		base.Controls.Add(tabControl_1);
		base.Controls.Add(panel_0);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435309157);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435309157);
		base.FormClosed += GForm40_FormClosed;
		contextMenuStrip_1.ResumeLayout(performLayout: false);
		contextMenuStrip_4.ResumeLayout(performLayout: false);
		contextMenuStrip_2.ResumeLayout(performLayout: false);
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		contextMenuStrip_3.ResumeLayout(performLayout: false);
		panel_0.ResumeLayout(performLayout: false);
		panel_0.PerformLayout();
		tabPage_0.ResumeLayout(performLayout: false);
		tabPage_0.PerformLayout();
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		((ISupportInitialize)numericUpDown_14).EndInit();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		groupBox_3.ResumeLayout(performLayout: false);
		groupBox_3.PerformLayout();
		groupBox_4.ResumeLayout(performLayout: false);
		groupBox_4.PerformLayout();
		((ISupportInitialize)numericUpDown_0).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		((ISupportInitialize)numericUpDown_2).EndInit();
		((ISupportInitialize)numericUpDown_3).EndInit();
		groupBox_5.ResumeLayout(performLayout: false);
		groupBox_5.PerformLayout();
		((ISupportInitialize)numericUpDown_4).EndInit();
		((ISupportInitialize)numericUpDown_5).EndInit();
		((ISupportInitialize)numericUpDown_6).EndInit();
		((ISupportInitialize)numericUpDown_7).EndInit();
		groupBox_6.ResumeLayout(performLayout: false);
		groupBox_6.PerformLayout();
		((ISupportInitialize)numericUpDown_8).EndInit();
		groupBox_7.ResumeLayout(performLayout: false);
		groupBox_7.PerformLayout();
		((ISupportInitialize)numericUpDown_9).EndInit();
		((ISupportInitialize)numericUpDown_10).EndInit();
		groupBox_8.ResumeLayout(performLayout: false);
		groupBox_8.PerformLayout();
		((ISupportInitialize)numericUpDown_11).EndInit();
		groupBox_9.ResumeLayout(performLayout: false);
		groupBox_9.PerformLayout();
		((ISupportInitialize)numericUpDown_12).EndInit();
		((ISupportInitialize)numericUpDown_13).EndInit();
		tabPage_1.ResumeLayout(performLayout: false);
		panel_1.ResumeLayout(performLayout: false);
		panel_1.PerformLayout();
		tabPage_2.ResumeLayout(performLayout: false);
		panel_2.ResumeLayout(performLayout: false);
		panel_3.ResumeLayout(performLayout: false);
		panel_4.ResumeLayout(performLayout: false);
		tabControl_0.ResumeLayout(performLayout: false);
		tabPage_3.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_0).EndInit();
		tabPage_4.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_1).EndInit();
		tabPage_5.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_2).EndInit();
		tabPage_7.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_5).EndInit();
		contextMenuStrip_5.ResumeLayout(performLayout: false);
		tabPage_6.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_3).EndInit();
		panel_5.ResumeLayout(performLayout: false);
		panel_5.PerformLayout();
		((ISupportInitialize)dataGridView_4).EndInit();
		tabControl_1.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}

	private void method_6()
	{
		GClass30.smethod_12(hybridHedgeStrategy_0.label, hybridHedgeStrategy_0.ActivityLog, string.Empty, bool_0: true);
	}
}
