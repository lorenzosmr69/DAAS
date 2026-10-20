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
using DAAS.Strategies.OneLegMartingale;
using FXCommonObjects;

public sealed partial class GForm22 : Form
{
	private sealed class Class328
	{
		public GForm22 gform22_0;

		public int int_0;

		public Func<TInstrument, bool> func_0;

		internal bool method_0(TInstrument tinstrument_0)
		{
			return tinstrument_0.Comment == gform22_0.oneLegRCStrategy_0.lstOpenedOrders[int_0].Comment;
		}
	}

	[Serializable]
	private sealed class Class329
	{
		public static readonly Class329 class329_0 = new Class329();

		public static Func<object, OneLegRCStrategy> func_0;

		public static Action<TInstrument> action_0;

		public static Func<GClass47, string> func_1;

		internal OneLegRCStrategy method_0(object object_0)
		{
			return (OneLegRCStrategy)object_0;
		}

		internal void method_1(TInstrument tinstrument_0)
		{
			tinstrument_0.IsMartingale = false;
		}

		internal string method_2(GClass47 gclass47_0)
		{
			return gclass47_0.Name;
		}
	}

	private sealed class Class330
	{
		public GForm22 gform22_0;

		public FXOrder fxorder_0;

		public Func<TInstrument, bool> func_0;

		internal void method_0()
		{
			TInstrument masterInstrument = gform22_0.oneLegRCStrategy_0.lstInstruments.FirstOrDefault(method_1);
			gform22_0.oneLegRCStrategy_0.checkForCloseOrdersOnSlaves(masterInstrument, fxorder_0);
			gform22_0.oneLegRCStrategy_0.CloseOrderByMarket(fxorder_0);
		}

		internal bool method_1(TInstrument tinstrument_0)
		{
			return tinstrument_0.Comment == fxorder_0.Comment;
		}
	}

	private sealed class Class331
	{
		public string string_0;

		internal bool method_0(TInstrument tinstrument_0)
		{
			return tinstrument_0.Comment == string_0;
		}
	}

	private OneLegRCStrategy oneLegRCStrategy_0;

	private bool bool_0;

	private List<FXSession> list_0;

	private BindingSource bindingSource_0;

	private BindingSource bindingSource_1;

	private BindingSource bindingSource_2;

	private GClass57 gclass57_0;

	private List<OneLegRCStrategy> list_1 = new List<OneLegRCStrategy>();

	private string string_0;

	private IContainer icontainer_0;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

	private ToolStripMenuItem toolStripMenuItem_1;

	private ToolStripMenuItem toolStripMenuItem_2;

	private ToolStripMenuItem toolStripMenuItem_3;

	private System.Windows.Forms.Timer timer_0;

	private Panel panel_0;

	private Button button_0;

	private Button button_1;

	private Button button_2;

	private Button button_3;

	private TabPage tabPage_0;

	public ListBox listBox_0;

	private Splitter splitter_0;

	private Panel panel_1;

	private TextBox textBox_0;

	private Label label_0;

	private TabPage tabPage_1;

	private Panel panel_2;

	private Splitter splitter_1;

	private Splitter splitter_2;

	private Panel panel_3;

	private TabControl tabControl_0;

	private TabPage tabPage_2;

	private Panel panel_4;

	public DataGridView dataGridView_0;

	private Panel panel_5;

	private TabPage tabPage_3;

	public DataGridView dataGridView_1;

	public DataGridView dataGridView_2;

	private TabPage tabPage_4;

	private GroupBox groupBox_0;

	private Label label_1;

	private Label label_2;

	private CheckBox checkBox_0;

	private ComboBox comboBox_0;

	private CheckBox checkBox_1;

	private ComboBox comboBox_1;

	private TextBox textBox_1;

	private Label label_3;

	private GroupBox groupBox_1;

	private TextBox textBox_2;

	private Label label_4;

	private RichTextBox richTextBox_0;

	private ComboBox comboBox_2;

	private Label label_5;

	private ComboBox comboBox_3;

	private GroupBox groupBox_2;

	private Label label_6;

	private NumericUpDown numericUpDown_0;

	private Label label_7;

	private NumericUpDown numericUpDown_1;

	private Label label_8;

	private NumericUpDown numericUpDown_2;

	private Label label_9;

	private Label label_10;

	private NumericUpDown numericUpDown_3;

	private Label label_11;

	private GroupBox groupBox_3;

	private NumericUpDown numericUpDown_4;

	private Label label_12;

	private CheckBox checkBox_2;

	private NumericUpDown numericUpDown_5;

	private Label label_13;

	private ComboBox comboBox_4;

	private NumericUpDown numericUpDown_6;

	private Label label_14;

	private GroupBox groupBox_4;

	private NumericUpDown numericUpDown_7;

	private Label label_15;

	private NumericUpDown numericUpDown_8;

	private Label label_16;

	private NumericUpDown numericUpDown_9;

	private Label label_17;

	private Label label_18;

	private Label label_19;

	private Label label_20;

	private GroupBox groupBox_5;

	private RadioButton radioButton_0;

	private RadioButton radioButton_1;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private Label label_21;

	private NumericUpDown numericUpDown_10;

	private Label label_22;

	private Label label_23;

	private NumericUpDown numericUpDown_11;

	private Label label_24;

	public DateTimePicker dateTimePicker_0;

	public DateTimePicker dateTimePicker_1;

	private Label label_25;

	private Label label_26;

	private TabControl tabControl_1;

	private CheckBox checkBox_5;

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

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_24;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_25;

	private CheckBox checkBox_6;

	private ContextMenuStrip contextMenuStrip_1;

	private ToolStripMenuItem toolStripMenuItem_4;

	private ToolStripMenuItem toolStripMenuItem_5;

	private ToolStripMenuItem toolStripMenuItem_6;

	private CheckBox checkBox_7;

	private ComboBox comboBox_5;

	private NumericUpDown numericUpDown_12;

	private Label label_27;

	private ToolStripMenuItem toolStripMenuItem_7;

	private ToolStripMenuItem toolStripMenuItem_8;

	private ToolStripMenuItem toolStripMenuItem_9;

	private ContextMenuStrip contextMenuStrip_2;

	private ToolStripMenuItem toolStripMenuItem_10;

	private ToolStripMenuItem toolStripMenuItem_11;

	private NumericUpDown numericUpDown_13;

	private Label label_28;

	private ToolStripMenuItem toolStripMenuItem_12;

	private CheckBox checkBox_8;

	private NumericUpDown numericUpDown_14;

	private Label label_29;

	private CheckBox checkBox_9;

	private Label label_30;

	private NumericUpDown numericUpDown_15;

	private Label label_31;

	private GroupBox groupBox_6;

	private RadioButton radioButton_2;

	private Label label_32;

	private NumericUpDown numericUpDown_16;

	private Label label_33;

	private NumericUpDown numericUpDown_17;

	private RadioButton radioButton_3;

	private RadioButton radioButton_4;

	private GroupBox groupBox_7;

	private Label label_34;

	private NumericUpDown numericUpDown_18;

	private Label label_35;

	private NumericUpDown numericUpDown_19;

	private Label label_36;

	private NumericUpDown numericUpDown_20;

	private CheckBox checkBox_10;

	private CheckBox checkBox_11;

	private Label label_37;

	private NumericUpDown numericUpDown_21;

	private Label label_38;

	private NumericUpDown numericUpDown_22;

	private Label label_39;

	private CheckBox checkBox_12;

	private CheckBox checkBox_13;

	private ComboBox comboBox_6;

	private NumericUpDown numericUpDown_23;

	private Label label_40;

	private NumericUpDown numericUpDown_24;

	private Label label_41;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_26;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_1;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_2;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_27;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_28;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_29;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_30;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_31;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_32;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_33;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_34;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_4;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_35;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_36;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_5;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_6;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_3;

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

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_48;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_49;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_50;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_51;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_52;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_53;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_54;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_55;

	public GForm22(List<object> list_2, OneLegRCStrategy oneLegRCStrategy_1, string string_1, List<FXSession> list_3, GClass57 gclass57_1)
	{
		list_0 = list_3;
		oneLegRCStrategy_0 = oneLegRCStrategy_1;
		string_0 = string_1;
		method_11();
		gclass57_0 = gclass57_1;
		method_0();
		label_37.Visible = false;
		label_39.Visible = false;
		label_38.Visible = false;
		numericUpDown_21.Visible = false;
		numericUpDown_22.Visible = false;
		checkBox_12.Visible = false;
		Text = gclass57_0.method_3(Class439.smethod_0(-435315569)) + Class439.smethod_0(-435406247) + oneLegRCStrategy_1.label;
		GClass30.smethod_10(dataGridView_2);
		Extras_Init();
		GClass30.smethod_10(dataGridView_0);
		GClass30.smethod_10(dataGridView_1);
		DataGridViewComboBoxColumn obj = dataGridView_2.Columns[dataGridViewComboBoxColumn_2.DisplayIndex] as DataGridViewComboBoxColumn;
		obj.Items.Add(Class439.smethod_0(-435408758));
		obj.Items.Add(Class439.smethod_0(-435416498));
		obj.Items.Add(Class439.smethod_0(-435416458));
		obj.Items.Add(Class439.smethod_0(-435416506));
		obj.Items.Add(Class439.smethod_0(-435390404));
		obj.Items.Add(Class439.smethod_0(-435416490));
		obj.Items.Add(Class439.smethod_0(-435416482));
		obj.Items.Add(Class439.smethod_0(-435358703));
		obj.Items.Add(Class439.smethod_0(-435417647));
		bindingSource_0 = new BindingSource();
		bindingSource_1 = new BindingSource();
		bindingSource_0.DataSource = list_3;
		bindingSource_1.DataSource = list_3;
		comboBox_2.DataSource = bindingSource_0;
		comboBox_3.DataSource = bindingSource_1;
		comboBox_3.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_3.ValueMember = Class439.smethod_0(-435369967);
		comboBox_2.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_2.ValueMember = Class439.smethod_0(-435369967);
		list_1.AddRange(list_2.Where(method_12).Select(Class329.class329_0.method_0));
		bindingSource_2 = new BindingSource();
		bindingSource_2.DataSource = list_1;
		comboBox_5.DataSource = bindingSource_2;
		comboBox_5.DisplayMember = Class439.smethod_0(-435393750);
		comboBox_5.ValueMember = Class439.smethod_0(-435393750);
		comboBox_5.SelectedItem = null;
		comboBox_6.DataSource = bindingSource_2;
		comboBox_6.DisplayMember = Class439.smethod_0(-435393750);
		comboBox_6.ValueMember = Class439.smethod_0(-435393750);
		comboBox_6.SelectedItem = null;
		if (string_0[25] == '0')
		{
			groupBox_7.Visible = false;
		}
		if (oneLegRCStrategy_0 != null)
		{
			method_2();
			checkBox_6.Checked = oneLegRCStrategy_0.autorun;
			Text = Class439.smethod_0(-435315579) + gclass57_0.method_3(Class439.smethod_0(-435358168)) + Class439.smethod_0(-435406247) + oneLegRCStrategy_0.label + Class439.smethod_0(-435388342) + gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435406247) + oneLegRCStrategy_0.connectionsInfo();
			button_0.Enabled = oneLegRCStrategy_0.status == StrategyStatus.Stopped;
			button_1.Enabled = oneLegRCStrategy_0.status == StrategyStatus.Running;
			if (oneLegRCStrategy_0.status == StrategyStatus.Running)
			{
				tabPage_4.smethod_0(bool_0: false);
			}
			comboBox_2.SelectedItem = oneLegRCStrategy_0.FastSession;
			comboBox_3.SelectedItem = oneLegRCStrategy_0.SlowSession;
			textBox_1.Text = oneLegRCStrategy_0.label;
			textBox_2.Text = oneLegRCStrategy_0.suffix;
			richTextBox_0.Text = oneLegRCStrategy_0.Mapping.Replace(';', '\n');
			dateTimePicker_1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, oneLegRCStrategy_0.TimeToStartTrade.Hours, oneLegRCStrategy_0.TimeToStartTrade.Minutes, 0);
			dateTimePicker_0.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, oneLegRCStrategy_0.TimeToStopTrade.Hours, oneLegRCStrategy_0.TimeToStopTrade.Minutes, 0);
			numericUpDown_11.Value = oneLegRCStrategy_0.MinOrdLifetime;
			numericUpDown_10.Value = oneLegRCStrategy_0.TradePause;
			numericUpDown_15.Value = oneLegRCStrategy_0.TrailPause;
			numericUpDown_9.Value = oneLegRCStrategy_0.OffsetCalcPeriod;
			numericUpDown_8.Value = oneLegRCStrategy_0.OffsetCalcInterval;
			numericUpDown_7.Value = oneLegRCStrategy_0.OffsetCalcMinticks;
			checkBox_5.Checked = oneLegRCStrategy_0.VerboseOffsetToLog;
			checkBox_4.Checked = oneLegRCStrategy_0.ReverseTrading;
			checkBox_3.Checked = oneLegRCStrategy_0.UseNewsFilter;
			if (oneLegRCStrategy_0.MaxEquityLossPercent > 0)
			{
				numericUpDown_6.Value = oneLegRCStrategy_0.MaxEquityLossPercent;
				comboBox_4.Text = Class439.smethod_0(-435369017);
			}
			else if (oneLegRCStrategy_0.MaxEquityLossValue > 0)
			{
				numericUpDown_6.Value = oneLegRCStrategy_0.MaxEquityLossValue;
				comboBox_4.Text = Class439.smethod_0(-435368993);
			}
			numericUpDown_24.Value = oneLegRCStrategy_0.MaxEquityValue;
			numericUpDown_5.Value = oneLegRCStrategy_0.EquityLowBarrrier;
			checkBox_2.Checked = oneLegRCStrategy_0.EnableEquityControl;
			bool_0 = oneLegRCStrategy_0.EnableEquityControl;
			numericUpDown_4.Value = (decimal)oneLegRCStrategy_0.MaxAccumulatedLots;
			numericUpDown_3.Value = oneLegRCStrategy_0.MaxDelay;
			numericUpDown_2.Value = oneLegRCStrategy_0.MaxErrors;
			numericUpDown_1.Value = oneLegRCStrategy_0.MaxConsecutiveLoseOrders;
			numericUpDown_0.Value = oneLegRCStrategy_0.SLDelay;
			radioButton_0.Checked = oneLegRCStrategy_0.NewsAction == 1;
			radioButton_1.Checked = oneLegRCStrategy_0.NewsAction == 0;
			checkBox_1.Checked = oneLegRCStrategy_0.OpenWithLimitOrders;
			checkBox_0.Checked = oneLegRCStrategy_0.CloseWithLimitOrders;
			comboBox_1.Text = oneLegRCStrategy_0.LimitOrdersTypeOpen;
			comboBox_0.Text = oneLegRCStrategy_0.LimitOrdersTypeClose;
			checkBox_7.Checked = oneLegRCStrategy_0.copyOpenFrom;
			comboBox_5.SelectedIndex = comboBox_5.FindStringExact(oneLegRCStrategy_0.masterOpenStrategy);
			checkBox_13.Checked = oneLegRCStrategy_0.copyCloseFrom;
			comboBox_6.SelectedIndex = comboBox_5.FindStringExact(oneLegRCStrategy_0.masterCloseStrategy);
			numericUpDown_12.Value = oneLegRCStrategy_0.MaxOrdersTotal;
			numericUpDown_13.Value = oneLegRCStrategy_0.Leverage;
			numericUpDown_14.Value = oneLegRCStrategy_0.HardSLFactor;
			checkBox_9.Checked = oneLegRCStrategy_0.RealComments;
			checkBox_8.Checked = oneLegRCStrategy_0.emulatorMode;
			if (oneLegRCStrategy_0.usedPrice == UsedPrice.TOB)
			{
				radioButton_4.Checked = true;
			}
			if (oneLegRCStrategy_0.usedPrice == UsedPrice.VWAP_LEVELS)
			{
				radioButton_3.Checked = true;
				numericUpDown_17.Value = oneLegRCStrategy_0.LevelStart;
				numericUpDown_16.Value = oneLegRCStrategy_0.LevelFinish;
			}
			if (oneLegRCStrategy_0.usedPrice == UsedPrice.VWAP_VOLUME)
			{
				radioButton_2.Checked = true;
			}
			if (string_0[25] != '0')
			{
				checkBox_10.Checked = oneLegRCStrategy_0.randomLots;
				numericUpDown_20.Value = (decimal)oneLegRCStrategy_0.minRandomLot;
				numericUpDown_19.Value = (decimal)oneLegRCStrategy_0.maxRandomLot;
				numericUpDown_18.Value = (decimal)oneLegRCStrategy_0.stepRandomLot;
			}
			checkBox_11.Checked = oneLegRCStrategy_0.DisableTradingAfterDisconnect;
			numericUpDown_21.Value = oneLegRCStrategy_0.randomTimeCorrectionFrom;
			numericUpDown_22.Value = oneLegRCStrategy_0.randomTimeCorrectionTo;
			numericUpDown_23.Value = (decimal)oneLegRCStrategy_0.increaseRatio;
			button_2.Text = ((oneLegRCStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
			if (oneLegRCStrategy_0.label != string.Empty)
			{
				GClass30.smethod_4(global::MainForm.string_3 + Class439.smethod_0(-435369029) + oneLegRCStrategy_0.label, dataGridView_2);
				GClass30.smethod_5(global::MainForm.string_3 + Class439.smethod_0(-435369029) + oneLegRCStrategy_0.label, dataGridView_2);
			}
			for (int i = 0; i < oneLegRCStrategy_0.lstInstruments.Count; i++)
			{
				if (!dataGridViewComboBoxColumn_0.Items.Contains(oneLegRCStrategy_0.lstInstruments[i].Name))
				{
					dataGridViewComboBoxColumn_0.Items.Add(oneLegRCStrategy_0.lstInstruments[i].Name);
				}
			}
			foreach (TInstrument lstInstrument in oneLegRCStrategy_0.lstInstruments)
			{
				DataGridViewRowCollection rows = dataGridView_2.Rows;
				object[] values = lstInstrument.SplitInfo();
				rows.Add(values);
			}
			GClass30.smethod_9(dataGridView_0);
			GClass30.smethod_9(dataGridView_1);
			GClass30.smethod_9(dataGridView_2);
			try
			{
				for (int j = 0; j < oneLegRCStrategy_0.lstOpenedOrders.Count; j++)
				{
					FXOrder fxorder_ = oneLegRCStrategy_0.lstOpenedOrders[j];
					DataGridViewRowCollection rows2 = dataGridView_0.Rows;
					object[] values = fxorder_.smethod_0();
					rows2.Add(values);
				}
			}
			catch (Exception)
			{
			}
			if (oneLegRCStrategy_0.FastSessionName == string.Empty || oneLegRCStrategy_0.SlowSessionName == string.Empty)
			{
				tabControl_1.SelectedTab = tabPage_4;
			}
		}
		GClass30.smethod_6(toolStripMenuItem_0, dataGridView_2);
		foreach (ToolStripMenuItem dropDownItem in toolStripMenuItem_0.DropDownItems)
		{
			dropDownItem.Click += method_1;
		}
		GClass30.smethod_8(toolStripMenuItem_0, dataGridView_2);
		timer_0.Enabled = true;
		GClass17.smethod_1(button_3);
		button_3.Enabled = false;
	}

	private void method_0()
	{
		checkBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369125));
		button_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369135));
		button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369169));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369179));
		tabPage_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369165));
		tabPage_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369207));
		tabPage_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369209));
		label_3.Text = gclass57_0.method_3(Class439.smethod_0(-435358168));
		label_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369187));
		label_20.Text = gclass57_0.method_3(Class439.smethod_0(-435369237));
		groupBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369247));
		label_26.Text = gclass57_0.method_3(Class439.smethod_0(-435369217));
		label_25.Text = gclass57_0.method_3(Class439.smethod_0(-435369227));
		checkBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435315608));
		checkBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435368552));
		label_24.Text = gclass57_0.method_3(Class439.smethod_0(-435369277));
		radioButton_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368554));
		radioButton_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368596));
		label_22.Text = gclass57_0.method_3(Class439.smethod_0(-435369255));
		label_23.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_21.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		checkBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435315610));
		checkBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435329871));
		label_10.Text = gclass57_0.method_3(Class439.smethod_0(-435369139));
		label_6.Text = gclass57_0.method_3(Class439.smethod_0(-435368651));
		groupBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435315588));
		label_11.Text = gclass57_0.method_3(Class439.smethod_0(-435369097));
		label_9.Text = gclass57_0.method_3(Class439.smethod_0(-435315638));
		label_8.Text = gclass57_0.method_3(Class439.smethod_0(-435315648));
		label_7.Text = gclass57_0.method_3(Class439.smethod_0(-435315618));
		groupBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369398));
		checkBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369408));
		label_2.Text = gclass57_0.method_3(Class439.smethod_0(-435315628));
		checkBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369378));
		label_1.Text = gclass57_0.method_3(Class439.smethod_0(-435315628));
		groupBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369257));
		label_19.Text = gclass57_0.method_3(Class439.smethod_0(-435369299));
		label_16.Text = gclass57_0.method_3(Class439.smethod_0(-435369285));
		label_18.Text = gclass57_0.method_3(Class439.smethod_0(-435369295));
		label_15.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_17.Text = gclass57_0.method_3(Class439.smethod_0(-435369340));
		checkBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435366340));
		groupBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435368544));
		checkBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368514));
		label_14.Text = gclass57_0.method_3(Class439.smethod_0(-435368524));
		label_13.Text = gclass57_0.method_3(Class439.smethod_0(-435368574));
		label_12.Text = gclass57_0.method_3(Class439.smethod_0(-435315678));
		groupBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369326));
		label_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369368));
		tabPage_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368592));
		tabPage_3.Text = gclass57_0.method_3(Class439.smethod_0(-435368626));
		label_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368636));
		checkBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435311683));
		dataGridViewCheckBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368514));
		dataGridViewComboBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368622));
		dataGridViewTextBoxColumn_26.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355377));
		dataGridViewComboBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435315656));
		dataGridViewComboBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368661));
		dataGridViewCheckBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355387));
		dataGridViewTextBoxColumn_29.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355373));
		dataGridViewTextBoxColumn_30.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355415));
		dataGridViewTextBoxColumn_31.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355417));
		dataGridViewComboBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355395));
		dataGridViewTextBoxColumn_32.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355445));
		dataGridViewTextBoxColumn_33.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368671));
		dataGridViewComboBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435398831));
		dataGridViewCheckBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368701));
		dataGridViewTextBoxColumn_35.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368679));
		dataGridViewTextBoxColumn_44.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368723));
		dataGridViewTextBoxColumn_45.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368709));
		dataGridViewTextBoxColumn_46.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368719));
		dataGridViewTextBoxColumn_47.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368753));
		dataGridViewCheckBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368763));
		dataGridViewTextBoxColumn_48.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_49.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368791));
		dataGridViewTextBoxColumn_50.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435315658));
		dataGridViewTextBoxColumn_51.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435315700));
		dataGridViewTextBoxColumn_52.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435315686));
		dataGridViewTextBoxColumn_53.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435315696));
		dataGridViewTextBoxColumn_54.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368821));
		dataGridViewTextBoxColumn_55.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368831));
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
		dataGridViewTextBoxColumn_12.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_13.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_14.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_15.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_16.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_17.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_18.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_19.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_20.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_21.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368476));
		dataGridViewTextBoxColumn_22.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368913));
		dataGridViewTextBoxColumn_23.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368923));
		dataGridViewTextBoxColumn_24.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368909));
		dataGridViewTextBoxColumn_25.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		toolStripMenuItem_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368951));
		toolStripMenuItem_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368953));
		toolStripMenuItem_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368931));
		toolStripMenuItem_3.Text = gclass57_0.method_3(Class439.smethod_0(-435367957));
		toolStripMenuItem_7.Text = gclass57_0.method_3(Class439.smethod_0(-435355435));
		toolStripMenuItem_8.Text = gclass57_0.method_3(Class439.smethod_0(-435367975));
		toolStripMenuItem_9.Text = gclass57_0.method_3(Class439.smethod_0(-435367977));
		toolStripMenuItem_11.Text = gclass57_0.method_3(Class439.smethod_0(-435355485));
		toolStripMenuItem_4.Text = gclass57_0.method_3(Class439.smethod_0(-435368019));
		toolStripMenuItem_6.Text = gclass57_0.method_3(Class439.smethod_0(-435368005));
		toolStripMenuItem_5.Text = gclass57_0.method_3(Class439.smethod_0(-435368015));
	}

	private void method_1(object sender, EventArgs e)
	{
		ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
		toolStripMenuItem.Checked = !toolStripMenuItem.Checked;
		GClass30.smethod_7(dataGridView_2, toolStripMenuItem.Text, toolStripMenuItem.Checked);
	}

	private void tabPage_4_Click(object sender, EventArgs e)
	{
		if (numericUpDown_22.Value < numericUpDown_21.Value)
		{
			MessageBox.Show(Class439.smethod_0(-435314706), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (comboBox_2.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368059)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (comboBox_3.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (comboBox_3.smethod_10())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368065)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (numericUpDown_6.Value != 0m && comboBox_4.Text == string.Empty)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368125)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			comboBox_4.Focus();
			comboBox_4.DroppedDown = true;
			return;
		}
		if (GClass30.smethod_1(textBox_1.Text))
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368103)), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (checkBox_7.Checked && numericUpDown_23.Value == 0m)
		{
			MessageBox.Show(Class439.smethod_0(-435314735), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			numericUpDown_23.Focus();
			return;
		}
		oneLegRCStrategy_0.autorun = checkBox_6.Checked;
		oneLegRCStrategy_0.label = textBox_1.Text;
		oneLegRCStrategy_0.FastSession = (FXSession)comboBox_2.SelectedItem;
		oneLegRCStrategy_0.FastSessionName = oneLegRCStrategy_0.FastSession.SessionName;
		oneLegRCStrategy_0.SlowSession = (FXSession)comboBox_3.SelectedItem;
		oneLegRCStrategy_0.SlowSessionName = oneLegRCStrategy_0.SlowSession.SessionName;
		oneLegRCStrategy_0.Mapping = richTextBox_0.Text.Replace('\n', ';');
		oneLegRCStrategy_0.suffix = textBox_2.Text;
		oneLegRCStrategy_0.TimeToStartTrade = new TimeSpan(0, dateTimePicker_1.Value.Hour, dateTimePicker_1.Value.Minute, 0);
		oneLegRCStrategy_0.TimeToStopTrade = new TimeSpan(0, dateTimePicker_0.Value.Hour, dateTimePicker_0.Value.Minute, 0);
		oneLegRCStrategy_0.MinOrdLifetime = (int)numericUpDown_11.Value;
		oneLegRCStrategy_0.TradePause = (int)numericUpDown_10.Value;
		oneLegRCStrategy_0.TrailPause = (int)numericUpDown_15.Value;
		oneLegRCStrategy_0.OffsetCalcPeriod = (int)numericUpDown_9.Value;
		oneLegRCStrategy_0.OffsetCalcInterval = (int)numericUpDown_8.Value;
		oneLegRCStrategy_0.OffsetCalcMinticks = (int)numericUpDown_7.Value;
		oneLegRCStrategy_0.VerboseOffsetToLog = checkBox_5.Checked;
		oneLegRCStrategy_0.MaxAccumulatedLots = (double)numericUpDown_4.Value;
		oneLegRCStrategy_0.ReverseTrading = checkBox_4.Checked;
		oneLegRCStrategy_0.UseNewsFilter = checkBox_3.Checked;
		oneLegRCStrategy_0.CreateMappingList();
		Extras_Apply();
		if (comboBox_4.Text == Class439.smethod_0(-435369017))
		{
			oneLegRCStrategy_0.MaxEquityLossPercent = (int)numericUpDown_6.Value;
			oneLegRCStrategy_0.MaxEquityLossValue = 0;
		}
		else
		{
			oneLegRCStrategy_0.MaxEquityLossValue = (int)numericUpDown_6.Value;
			oneLegRCStrategy_0.MaxEquityLossPercent = 0;
		}
		oneLegRCStrategy_0.MaxEquityValue = (int)numericUpDown_24.Value;
		oneLegRCStrategy_0.EquityLowBarrrier = (int)numericUpDown_5.Value;
		oneLegRCStrategy_0.EnableEquityControl = checkBox_2.Checked;
		if (!oneLegRCStrategy_0.EnableEquityControl)
		{
			oneLegRCStrategy_0.TotalInitialEquity = 0.0;
		}
		else if (!bool_0)
		{
			oneLegRCStrategy_0.TotalInitialEquity = (oneLegRCStrategy_0.SlowSession.QuotesSession as GInterface0).GetEquity();
			oneLegRCStrategy_0.WriteLog(Class439.smethod_0(-435368169) + oneLegRCStrategy_0.TotalInitialEquity.ToString(Class439.smethod_0(-435391441)));
		}
		oneLegRCStrategy_0.MaxDelay = (int)numericUpDown_3.Value;
		oneLegRCStrategy_0.MaxErrors = (int)numericUpDown_2.Value;
		oneLegRCStrategy_0.MaxConsecutiveLoseOrders = (int)numericUpDown_1.Value;
		oneLegRCStrategy_0.SLDelay = (int)numericUpDown_0.Value;
		oneLegRCStrategy_0.NewsAction = (radioButton_0.Checked ? 1 : 0);
		oneLegRCStrategy_0.CloseWithLimitOrders = checkBox_0.Checked;
		oneLegRCStrategy_0.OpenWithLimitOrders = checkBox_1.Checked;
		oneLegRCStrategy_0.LimitOrdersTypeClose = comboBox_0.Text;
		oneLegRCStrategy_0.LimitOrdersTypeOpen = comboBox_1.Text;
		oneLegRCStrategy_0.copyOpenFrom = checkBox_7.Checked;
		if (comboBox_5.SelectedItem != null)
		{
			oneLegRCStrategy_0.masterOpenStrategy = comboBox_5.SelectedValue.ToString();
		}
		oneLegRCStrategy_0.copyCloseFrom = checkBox_13.Checked;
		if (comboBox_6.SelectedItem != null)
		{
			oneLegRCStrategy_0.masterCloseStrategy = comboBox_6.SelectedValue.ToString();
		}
		oneLegRCStrategy_0.emulatorMode = checkBox_8.Checked;
		oneLegRCStrategy_0.MaxOrdersTotal = (int)numericUpDown_12.Value;
		oneLegRCStrategy_0.Leverage = (int)numericUpDown_13.Value;
		oneLegRCStrategy_0.HardSLFactor = (int)numericUpDown_14.Value;
		oneLegRCStrategy_0.RealComments = checkBox_9.Checked;
		if (radioButton_4.Checked)
		{
			oneLegRCStrategy_0.usedPrice = UsedPrice.TOB;
		}
		if (radioButton_3.Checked)
		{
			oneLegRCStrategy_0.usedPrice = UsedPrice.VWAP_LEVELS;
			oneLegRCStrategy_0.LevelStart = (int)numericUpDown_17.Value;
			oneLegRCStrategy_0.LevelFinish = (int)numericUpDown_16.Value;
		}
		if (radioButton_2.Checked)
		{
			oneLegRCStrategy_0.usedPrice = UsedPrice.VWAP_VOLUME;
		}
		if (string_0[25] != '0')
		{
			oneLegRCStrategy_0.randomLots = checkBox_10.Checked;
			oneLegRCStrategy_0.minRandomLot = (double)numericUpDown_20.Value;
			oneLegRCStrategy_0.maxRandomLot = (double)numericUpDown_19.Value;
			oneLegRCStrategy_0.stepRandomLot = (double)numericUpDown_18.Value;
		}
		oneLegRCStrategy_0.DisableTradingAfterDisconnect = checkBox_11.Checked;
		oneLegRCStrategy_0.randomTimeCorrectionFrom = (int)numericUpDown_21.Value;
		oneLegRCStrategy_0.randomTimeCorrectionTo = (int)numericUpDown_22.Value;
		oneLegRCStrategy_0.IgnoreMinTimeSL = checkBox_12.Checked;
		oneLegRCStrategy_0.increaseRatio = (double)numericUpDown_23.Value;
		if (oneLegRCStrategy_0.copyCloseFrom)
		{
			oneLegRCStrategy_0.lstInstruments.ForEach(Class329.class329_0.method_1);
			for (int i = 0; i < oneLegRCStrategy_0.lstInstruments.Count; i++)
			{
				dataGridView_2.Rows[i].Cells[dataGridViewCheckBoxColumn_3.DisplayIndex].Value = false;
			}
		}
		method_2();
		GClass17.smethod_1(button_3);
		button_3.Enabled = false;
	}

	private void method_2()
	{
		if (oneLegRCStrategy_0.FastSession == null)
		{
			return;
		}
		dataGridViewComboBoxColumn_0.Items.Clear();
		DataGridViewComboBoxCell.ObjectCollection items = dataGridViewComboBoxColumn_0.Items;
		object[] items2 = oneLegRCStrategy_0.FastSession.quoteSession.SymbolsList.Select(Class329.class329_0.method_2).ToArray();
		items.AddRange(items2);
		for (int i = 0; i < oneLegRCStrategy_0.lstInstruments.Count; i++)
		{
			if (!dataGridViewComboBoxColumn_0.Items.Contains(oneLegRCStrategy_0.lstInstruments[i].Name))
			{
				dataGridViewComboBoxColumn_0.Items.Add(oneLegRCStrategy_0.lstInstruments[i].Name);
			}
		}
	}

	private void method_3(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void GForm22_Load(object sender, EventArgs e)
	{
	}

	private void GForm22_FormClosed(object sender, FormClosedEventArgs e)
	{
		if (oneLegRCStrategy_0 != null && oneLegRCStrategy_0.label != string.Empty)
		{
			GClass30.smethod_2(global::MainForm.string_3 + Class439.smethod_0(-435369029) + oneLegRCStrategy_0.label, dataGridView_2);
			GClass30.smethod_3(global::MainForm.string_3 + Class439.smethod_0(-435369029) + oneLegRCStrategy_0.label, dataGridView_2);
		}
	}

	private void method_4(object sender, CancelEventArgs e)
	{
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		int index = dataGridView_2.SelectedRows[0].Index;
		if (index < oneLegRCStrategy_0.lstInstruments.Count && index >= 0)
		{
			oneLegRCStrategy_0.lstInstruments[index].MaxBuyDiff = -2147483647.0;
			oneLegRCStrategy_0.lstInstruments[index].MaxSellDiff = -2147483647.0;
		}
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		TInstrument tInstrument = new TInstrument();
		DataGridViewRowCollection rows = dataGridView_2.Rows;
		object[] values = tInstrument.SplitInfo();
		rows.Add(values);
		oneLegRCStrategy_0.lstInstruments.Add(tInstrument);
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
				oneLegRCStrategy_0.lstInstruments.RemoveAt(index);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368278)) + Class439.smethod_0(-435368288) + gclass57_0.method_3(Class439.smethod_0(-435357058)) + Class439.smethod_0(-435368263) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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

	private void timer_0_Tick(object sender, EventArgs e)
	{
		Class328 @class = new Class328();
		@class.gform22_0 = this;
		if (oneLegRCStrategy_0.status == StrategyStatus.Running && textBox_1.Enabled)
		{
			tabPage_4.smethod_0(bool_0: false);
		}
		if (oneLegRCStrategy_0.status == StrategyStatus.Stopped && !textBox_1.Enabled)
		{
			tabPage_4.smethod_0(bool_0: true);
		}
		string text = ((oneLegRCStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
		if (button_2.Text != text)
		{
			button_2.Text = text;
		}
		if (oneLegRCStrategy_0 != null)
		{
			for (int i = 0; i < oneLegRCStrategy_0.lstInstruments.Count; i++)
			{
				try
				{
					string text2 = ((oneLegRCStrategy_0.lstInstruments[i].DiffUnits == Class439.smethod_0(-435348897)) ? Class439.smethod_0(-435409158) : Class439.smethod_0(-435401266));
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_50.DisplayIndex].Value = oneLegRCStrategy_0.lstInstruments[i].CurrBuyDiff.ToString(text2);
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_51.DisplayIndex].Value = oneLegRCStrategy_0.lstInstruments[i].CurrSellDiff.ToString(text2);
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_52.DisplayIndex].Value = oneLegRCStrategy_0.lstInstruments[i].MaxBuyDiff.ToString(text2);
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_53.DisplayIndex].Value = oneLegRCStrategy_0.lstInstruments[i].MaxSellDiff.ToString(text2);
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_54.DisplayIndex].Value = oneLegRCStrategy_0.lstInstruments[i].CurrSpreadSlow.ToString(Class439.smethod_0(-435409158));
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_55.DisplayIndex].Value = oneLegRCStrategy_0.lstInstruments[i].CurrSpreadFast.ToString(Class439.smethod_0(-435409158));
					object value = dataGridView_2.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value;
					if (value.ToString() == Class439.smethod_0(-435404838) && !oneLegRCStrategy_0.lstInstruments[i].Enabled)
					{
						dataGridView_2.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value = Class439.smethod_0(-435404847);
					}
					else if (value.ToString() == Class439.smethod_0(-435404847) && oneLegRCStrategy_0.lstInstruments[i].Enabled)
					{
						dataGridView_2.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value = Class439.smethod_0(-435404838);
					}
					string text3 = oneLegRCStrategy_0.lstInstruments[i].SlowBidOffset.ToString(Class439.smethod_0(-435409158));
					if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_46.DisplayIndex].Value.ToString() != text3)
					{
						dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_46.DisplayIndex].Value = text3;
					}
					string text4 = oneLegRCStrategy_0.lstInstruments[i].SlowAskOffset.ToString(Class439.smethod_0(-435409158));
					if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_47.DisplayIndex].Value.ToString() != text4)
					{
						dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_47.DisplayIndex].Value = text4;
					}
					if (dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_26.Index].Value.ToString() != oneLegRCStrategy_0.lstInstruments[i].Lots.ToString(Class439.smethod_0(-435394372)))
					{
						dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_26.Index].Value = oneLegRCStrategy_0.lstInstruments[i].Lots.ToString(Class439.smethod_0(-435394372));
					}
				}
				catch (Exception)
				{
				}
			}
		}
		try
		{
			try
			{
				if (oneLegRCStrategy_0.SlowSession != null)
				{
					(oneLegRCStrategy_0.SlowSession.QuotesSession as GInterface0).GetEquity();
				}
			}
			catch
			{
			}
		}
		catch (Exception)
		{
		}
		if (oneLegRCStrategy_0 == null)
		{
			return;
		}
		try
		{
			if (dataGridView_0.RowCount != oneLegRCStrategy_0.lstOpenedOrders.Count || dataGridView_1.RowCount != oneLegRCStrategy_0.lstHistoryOrders.Count || oneLegRCStrategy_0.NewOrder)
			{
				dataGridView_0.RowCount = 0;
				oneLegRCStrategy_0.NewOrder = false;
				try
				{
					for (int j = 0; j < oneLegRCStrategy_0.lstOpenedOrders.Count; j++)
					{
						FXOrder fxorder_ = oneLegRCStrategy_0.lstOpenedOrders[j];
						DataGridViewRowCollection rows = dataGridView_0.Rows;
						object[] values = fxorder_.smethod_0();
						rows.Add(values);
					}
				}
				catch (Exception)
				{
				}
				int num = oneLegRCStrategy_0.lstHistoryOrders.Count - dataGridView_1.RowCount;
				try
				{
					for (int num2 = num; num2 > 0; num2--)
					{
						DataGridViewRowCollection rows2 = dataGridView_1.Rows;
						object[] values = oneLegRCStrategy_0.lstHistoryOrders[oneLegRCStrategy_0.lstHistoryOrders.Count - num2].smethod_3();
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
				while (@class.int_0 < oneLegRCStrategy_0.lstOpenedOrders.Count)
				{
					_ = oneLegRCStrategy_0.lstOpenedOrders[@class.int_0];
					if (oneLegRCStrategy_0.lstOpenedOrders[@class.int_0].HiddenStopLoss.ToString(Class439.smethod_0(-435410649)) != dataGridView_0.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Value.ToString())
					{
						dataGridView_0.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Value = oneLegRCStrategy_0.lstOpenedOrders[@class.int_0].HiddenStopLoss.ToString(Class439.smethod_0(-435410649));
					}
					if (oneLegRCStrategy_0.lstOpenedOrders[@class.int_0].HiddenTakeProfit.ToString(Class439.smethod_0(-435410649)) != dataGridView_0.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_8.DisplayIndex].Value.ToString())
					{
						dataGridView_0.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_8.DisplayIndex].Value = oneLegRCStrategy_0.lstOpenedOrders[@class.int_0].HiddenTakeProfit.ToString(Class439.smethod_0(-435410649));
					}
					TInstrument tInstrument = oneLegRCStrategy_0.lstInstruments.FirstOrDefault(@class.method_0);
					if (tInstrument != null && oneLegRCStrategy_0.lstOpenedOrders[@class.int_0].Comission == 0.0)
					{
						oneLegRCStrategy_0.lstOpenedOrders[@class.int_0].smethod_6(oneLegRCStrategy_0.SlowSession, tInstrument.Comission);
					}
					string text5 = (oneLegRCStrategy_0.lstOpenedOrders[@class.int_0].Profit + oneLegRCStrategy_0.lstOpenedOrders[@class.int_0].Comission).ToString(Class439.smethod_0(-435391441));
					if (text5 != dataGridView_0.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Value.ToString())
					{
						dataGridView_0.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Value = text5;
					}
					@class.int_0++;
				}
			}
			catch (Exception)
			{
			}
			GClass30.smethod_11(listBox_0, oneLegRCStrategy_0.ActivityLog);
		}
		catch (Exception)
		{
		}
	}

	private void dataGridView_2_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (oneLegRCStrategy_0 == null || e.ColumnIndex > dataGridViewTextBoxColumn_49.DisplayIndex)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= oneLegRCStrategy_0.lstInstruments.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewComboBoxColumn_0.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].Name = dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_26.DisplayIndex)
			{
				double lots = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				oneLegRCStrategy_0.lstInstruments[num].Lots = lots;
			}
			if (columnIndex == dataGridViewComboBoxColumn_1.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].LotType = ((!(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString() == Class439.smethod_0(-435316370))) ? 1 : 0);
			}
			if (columnIndex == dataGridViewComboBoxColumn_2.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].Digits = int.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_27.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].StopLoss = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_28.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].TakeProfit = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_29.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].MinProfit = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_30.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].PipsForMinProfit = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_31.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].TrailingStep = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_3.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].TrailingUnits = dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewComboBoxColumn_5.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].DiffUnits = dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_32.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].OrderLifeTime = int.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_33.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].Slippage = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_34.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].Comission = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_4.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].CalcMethod = dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_35.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].DiffToOpen = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_36.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].DiffToClose = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_6.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].allowedDirection = (AllowedOpenDirection)Enum.Parse(typeof(AllowedOpenDirection), dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_43.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].MinSpreadSlow = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_44.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].MaxSpreadSlow = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_45.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].MaxSpreadFast = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_46.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].SlowBidOffset = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_47.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].SlowAskOffset = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_48.DisplayIndex)
			{
				Class331 @class = new Class331();
				@class.string_0 = dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString();
				if (oneLegRCStrategy_0.lstInstruments.Exists(@class.method_0))
				{
					dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value = @class.string_0 + Class439.smethod_0(-435368266);
				}
				oneLegRCStrategy_0.lstInstruments[num].Comment = ((dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value == null) ? string.Empty : dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_49.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].DiffLimit = int.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_37.DisplayIndex)
			{
				int tradesDeep = int.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				oneLegRCStrategy_0.lstInstruments[num].TradesDeep = tradesDeep;
			}
			if (columnIndex == dataGridViewTextBoxColumn_38.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].LotMultiplier = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_39.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].MaxLossMartingale = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_40.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].MaxProfitMartingale = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_41.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].MaxLossLastOrder = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_42.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].MaxProfitLastOrder = double.Parse(dataGridView_2.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406247) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void dataGridView_2_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (oneLegRCStrategy_0 == null)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= oneLegRCStrategy_0.lstInstruments.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewCheckBoxColumn_0.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].Enabled = Convert.ToBoolean(dataGridView_2.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].EditedFormattedValue);
			}
			if (columnIndex == dataGridViewCheckBoxColumn_2.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].IncludeSpreadInDiffCalc = Convert.ToBoolean(dataGridView_2.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_2.DisplayIndex].EditedFormattedValue);
			}
			if (columnIndex == dataGridViewCheckBoxColumn_4.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].OffsetCalc = Convert.ToBoolean(dataGridView_2.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_4.DisplayIndex].EditedFormattedValue);
			}
			if (columnIndex == dataGridViewCheckBoxColumn_1.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].SpreadSL = Convert.ToBoolean(dataGridView_2.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].EditedFormattedValue);
			}
			if (columnIndex == dataGridViewCheckBoxColumn_3.DisplayIndex)
			{
				oneLegRCStrategy_0.lstInstruments[num].IsMartingale = Convert.ToBoolean(dataGridView_2.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_3.DisplayIndex].EditedFormattedValue);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406247) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void textBox_0_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		int num = Math.Max(listBox_0.SelectedIndex, 0) + 1;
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

	private void dataGridView_0_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		Class330 @class = new Class330();
		@class.gform22_0 = this;
		_ = e.ColumnIndex;
		if (e.ColumnIndex != dataGridViewButtonColumn_0.DisplayIndex)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		if (rowIndex < 0)
		{
			return;
		}
		try
		{
			if ((oneLegRCStrategy_0.SlowSession.TradeSession as GInterface0).Status != 0)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045));
				return;
			}
			if (oneLegRCStrategy_0.status != 0)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			@class.fxorder_0 = oneLegRCStrategy_0.lstOpenedOrders[rowIndex];
			oneLegRCStrategy_0.WriteLog(Class439.smethod_0(-435314802) + @class.fxorder_0.ExchangeOrderId);
			@class.fxorder_0.Manual = true;
			new Thread(@class.method_0).Start();
		}
		catch (Exception)
		{
		}
	}

	private void method_5(object sender, EventArgs e)
	{
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		if (oneLegRCStrategy_0.status == StrategyStatus.Running)
		{
			oneLegRCStrategy_0.stop();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
			button_1.Enabled = false;
			button_0.Enabled = true;
			tabPage_4.smethod_0(bool_0: true);
		}
		else if (oneLegRCStrategy_0.status == StrategyStatus.Stopped && (!button_3.Enabled || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368374)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes))
		{
			oneLegRCStrategy_0.start();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369043));
			button_0.Enabled = false;
			button_1.Enabled = true;
			tabPage_4.smethod_0(bool_0: false);
		}
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368422)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			oneLegRCStrategy_0.WriteLog(Class439.smethod_0(-435368432));
			oneLegRCStrategy_0.lstOpenedOrders.Clear();
			oneLegRCStrategy_0.NewOrder = true;
		}
	}

	private void method_6(object sender, EventArgs e)
	{
	}

	private void dateTimePicker_1_ValueChanged(object sender, EventArgs e)
	{
		button_3.Enabled = true;
		GClass17.smethod_0(button_3);
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368436)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			if (oneLegRCStrategy_0.status != 0)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				oneLegRCStrategy_0.CloseAllPositions();
			}
		}
	}

	private void toolStripMenuItem_0_Click(object sender, EventArgs e)
	{
	}

	private void panel_0_Paint(object sender, PaintEventArgs e)
	{
	}

	private void contextMenuStrip_0_Opening(object sender, CancelEventArgs e)
	{
	}

	private void tabPage_0_Click(object sender, EventArgs e)
	{
	}

	private void listBox_0_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void method_7(object sender, CancelEventArgs e)
	{
	}

	private void splitter_0_SplitterMoved(object sender, SplitterEventArgs e)
	{
	}

	private void panel_1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void textBox_0_TextChanged(object sender, EventArgs e)
	{
	}

	private void label_0_Click(object sender, EventArgs e)
	{
	}

	private void tabPage_1_Click(object sender, EventArgs e)
	{
	}

	private void panel_2_Paint(object sender, PaintEventArgs e)
	{
	}

	private void splitter_1_SplitterMoved(object sender, SplitterEventArgs e)
	{
	}

	private void splitter_2_SplitterMoved(object sender, SplitterEventArgs e)
	{
	}

	private void panel_3_Paint(object sender, PaintEventArgs e)
	{
	}

	private void tabControl_0_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void tabPage_2_Click(object sender, EventArgs e)
	{
	}

	private void panel_4_Paint(object sender, PaintEventArgs e)
	{
	}

	private void panel_5_Paint(object sender, PaintEventArgs e)
	{
	}

	private void tabPage_3_Click(object sender, EventArgs e)
	{
	}

	private void dataGridView_1_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void groupBox_0_Enter(object sender, EventArgs e)
	{
	}

	private void label_1_Click(object sender, EventArgs e)
	{
	}

	private void label_2_Click(object sender, EventArgs e)
	{
	}

	private void comboBox_0_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void comboBox_1_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void label_3_Click(object sender, EventArgs e)
	{
	}

	private void groupBox_1_Enter(object sender, EventArgs e)
	{
	}

	private void label_4_Click(object sender, EventArgs e)
	{
	}

	private void comboBox_2_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void label_5_Click(object sender, EventArgs e)
	{
	}

	private void comboBox_3_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void groupBox_2_Enter(object sender, EventArgs e)
	{
	}

	private void label_6_Click(object sender, EventArgs e)
	{
	}

	private void label_7_Click(object sender, EventArgs e)
	{
	}

	private void label_8_Click(object sender, EventArgs e)
	{
	}

	private void label_9_Click(object sender, EventArgs e)
	{
	}

	private void label_10_Click(object sender, EventArgs e)
	{
	}

	private void label_11_Click(object sender, EventArgs e)
	{
	}

	private void groupBox_3_Enter(object sender, EventArgs e)
	{
	}

	private void label_12_Click(object sender, EventArgs e)
	{
	}

	private void label_13_Click(object sender, EventArgs e)
	{
	}

	private void comboBox_4_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void label_14_Click(object sender, EventArgs e)
	{
	}

	private void method_8(object sender, EventArgs e)
	{
	}

	private void groupBox_4_Enter(object sender, EventArgs e)
	{
	}

	private void label_15_Click(object sender, EventArgs e)
	{
	}

	private void label_16_Click(object sender, EventArgs e)
	{
	}

	private void label_17_Click(object sender, EventArgs e)
	{
	}

	private void label_18_Click(object sender, EventArgs e)
	{
	}

	private void label_19_Click(object sender, EventArgs e)
	{
	}

	private void label_20_Click(object sender, EventArgs e)
	{
	}

	private void groupBox_5_Enter(object sender, EventArgs e)
	{
	}

	private void label_21_Click(object sender, EventArgs e)
	{
	}

	private void label_22_Click(object sender, EventArgs e)
	{
	}

	private void label_23_Click(object sender, EventArgs e)
	{
	}

	private void label_24_Click(object sender, EventArgs e)
	{
	}

	private void label_25_Click(object sender, EventArgs e)
	{
	}

	private void label_26_Click(object sender, EventArgs e)
	{
	}

	private void tabControl_1_SelectedIndexChanged(object sender, EventArgs e)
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
			Task.Factory.StartNew(method_13);
		}
	}

	private void toolStripMenuItem_7_Click(object sender, EventArgs e)
	{
		if ((oneLegRCStrategy_0.SlowSession.TradeSession as GInterface0).Status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045));
			return;
		}
		if (oneLegRCStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		for (int i = 0; i < oneLegRCStrategy_0.lstInstruments.Count; i++)
		{
			if (!(oneLegRCStrategy_0.lstInstruments[i].CurrSpreadSlow <= 0.0))
			{
				double currSpreadSlow = oneLegRCStrategy_0.lstInstruments[i].CurrSpreadSlow;
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_27.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow * 2.0, 0), 10.0);
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_28.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow * 20.0, 0), 100.0);
				dataGridView_2.Rows[i].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].Value = Class439.smethod_0(-435404847);
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_29.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow * 2.0, 0), 10.0);
				dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_33.DisplayIndex].Value = Math.Round(currSpreadSlow * 2.0, 0);
				if (oneLegRCStrategy_0.lstInstruments[i].CalcMethod == DiffCalcMethod.SpreadCorrected.ToString())
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_35.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow * 1.2, 0), 10.0);
				}
				else
				{
					dataGridView_2.Rows[i].Cells[dataGridViewTextBoxColumn_35.DisplayIndex].Value = Math.Max(Math.Round(currSpreadSlow * 2.0, 0), 10.0);
				}
			}
		}
	}

	private void toolStripMenuItem_9_Click(object sender, EventArgs e)
	{
		string value = ((sender == toolStripMenuItem_8) ? Class439.smethod_0(-435404838) : Class439.smethod_0(-435404847));
		for (int i = 0; i < oneLegRCStrategy_0.lstInstruments.Count; i++)
		{
			dataGridView_2.Rows[i].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Value = value;
			oneLegRCStrategy_0.lstInstruments[i].Enabled = sender == toolStripMenuItem_8;
		}
	}

	private void method_9(object sender, WebBrowserNavigatingEventArgs e)
	{
	}

	private void method_10(object sender, WebBrowserNavigatingEventArgs e)
	{
		e.Cancel = true;
		Process.Start(e.Url.AbsoluteUri);
	}

	private void toolStripMenuItem_10_Click(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedRows.Count != 0)
		{
			int index = dataGridView_0.SelectedRows[0].Index;
			dataGridView_0.Rows.RemoveAt(index);
			oneLegRCStrategy_0.lstOpenedOrders.RemoveAt(index);
		}
	}

	private void toolStripMenuItem_11_Click(object sender, EventArgs e)
	{
		GForm50 gForm = new GForm50(Class439.smethod_0(-435316263));
		if (gForm.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] array = File.ReadAllLines(Class439.smethod_0(-435316295) + gForm.string_0, Encoding.ASCII);
		foreach (string text in array)
		{
			if (text.Trim().StartsWith(Class439.smethod_0(-435370914)))
			{
				continue;
			}
			TInstrument tInstrument = new TInstrument();
			tInstrument.ReadFromString(text);
			int num = -1;
			foreach (DataGridViewRow item in (IEnumerable)dataGridView_2.Rows)
			{
				if (item.Cells[1].Value.ToString().Equals(tInstrument.Name))
				{
					num = item.Index;
					break;
				}
			}
			if (num != -1)
			{
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_27.DisplayIndex].Value = tInstrument.StopLoss;
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_28.DisplayIndex].Value = tInstrument.TakeProfit;
				dataGridView_2.Rows[num].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].Value = Class439.smethod_0(-435404847);
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_29.DisplayIndex].Value = tInstrument.MinProfit;
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_33.DisplayIndex].Value = tInstrument.Slippage;
				dataGridView_2.Rows[num].Cells[dataGridViewTextBoxColumn_35.DisplayIndex].Value = tInstrument.DiffToOpen;
			}
		}
	}

	private void toolStripMenuItem_12_Click(object sender, EventArgs e)
	{
		string string_ = string.Empty;
		if (GClass30.smethod_16(gclass57_0.method_3(Class439.smethod_0(-435385934)), gclass57_0.method_3(Class439.smethod_0(-435350317)), ref string_) != DialogResult.OK)
		{
			return;
		}
		string path = Class439.smethod_0(-435316295) + string_ + Class439.smethod_0(-435380404);
		string text = string.Empty;
		foreach (TInstrument lstInstrument in oneLegRCStrategy_0.lstInstruments)
		{
			text = text + lstInstrument.WriteToString() + Class439.smethod_0(-435405166);
		}
		File.WriteAllText(path, text);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_11()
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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm22));
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		toolStripMenuItem_2 = new ToolStripMenuItem();
		toolStripMenuItem_3 = new ToolStripMenuItem();
		toolStripMenuItem_7 = new ToolStripMenuItem();
		toolStripMenuItem_11 = new ToolStripMenuItem();
		toolStripMenuItem_12 = new ToolStripMenuItem();
		toolStripMenuItem_8 = new ToolStripMenuItem();
		toolStripMenuItem_9 = new ToolStripMenuItem();
		timer_0 = new System.Windows.Forms.Timer(icontainer_0);
		panel_0 = new Panel();
		checkBox_6 = new CheckBox();
		button_0 = new Button();
		button_1 = new Button();
		button_2 = new Button();
		button_3 = new Button();
		tabPage_0 = new TabPage();
		listBox_0 = new ListBox();
		contextMenuStrip_1 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_4 = new ToolStripMenuItem();
		toolStripMenuItem_5 = new ToolStripMenuItem();
		toolStripMenuItem_6 = new ToolStripMenuItem();
		splitter_0 = new Splitter();
		panel_1 = new Panel();
		textBox_0 = new TextBox();
		label_0 = new Label();
		tabPage_1 = new TabPage();
		panel_2 = new Panel();
		splitter_1 = new Splitter();
		splitter_2 = new Splitter();
		panel_3 = new Panel();
		tabControl_0 = new TabControl();
		tabPage_2 = new TabPage();
		panel_4 = new Panel();
		dataGridView_0 = new DataGridView();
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
		contextMenuStrip_2 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_10 = new ToolStripMenuItem();
		panel_5 = new Panel();
		tabPage_3 = new TabPage();
		dataGridView_1 = new DataGridView();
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
		dataGridView_2 = new DataGridView();
		dataGridViewCheckBoxColumn_0 = new DataGridViewCheckBoxColumn();
		dataGridViewComboBoxColumn_0 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_26 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_1 = new DataGridViewComboBoxColumn();
		dataGridViewComboBoxColumn_2 = new DataGridViewComboBoxColumn();
		dataGridViewCheckBoxColumn_1 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_27 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_28 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_29 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_30 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_31 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_3 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_32 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_33 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_34 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_4 = new DataGridViewComboBoxColumn();
		dataGridViewCheckBoxColumn_2 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_35 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_36 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_5 = new DataGridViewComboBoxColumn();
		dataGridViewComboBoxColumn_6 = new DataGridViewComboBoxColumn();
		dataGridViewCheckBoxColumn_3 = new DataGridViewCheckBoxColumn();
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
		dataGridViewCheckBoxColumn_4 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_48 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_49 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_50 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_51 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_52 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_53 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_54 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_55 = new DataGridViewTextBoxColumn();
		tabPage_4 = new TabPage();
		numericUpDown_23 = new NumericUpDown();
		label_40 = new Label();
		checkBox_13 = new CheckBox();
		comboBox_6 = new ComboBox();
		groupBox_7 = new GroupBox();
		label_34 = new Label();
		numericUpDown_18 = new NumericUpDown();
		label_35 = new Label();
		numericUpDown_19 = new NumericUpDown();
		label_36 = new Label();
		numericUpDown_20 = new NumericUpDown();
		checkBox_10 = new CheckBox();
		groupBox_6 = new GroupBox();
		radioButton_2 = new RadioButton();
		label_32 = new Label();
		numericUpDown_16 = new NumericUpDown();
		label_33 = new Label();
		numericUpDown_17 = new NumericUpDown();
		radioButton_3 = new RadioButton();
		radioButton_4 = new RadioButton();
		checkBox_9 = new CheckBox();
		numericUpDown_14 = new NumericUpDown();
		label_29 = new Label();
		checkBox_8 = new CheckBox();
		checkBox_7 = new CheckBox();
		comboBox_5 = new ComboBox();
		groupBox_0 = new GroupBox();
		label_1 = new Label();
		label_2 = new Label();
		checkBox_0 = new CheckBox();
		comboBox_0 = new ComboBox();
		checkBox_1 = new CheckBox();
		comboBox_1 = new ComboBox();
		textBox_1 = new TextBox();
		label_3 = new Label();
		groupBox_1 = new GroupBox();
		textBox_2 = new TextBox();
		label_4 = new Label();
		richTextBox_0 = new RichTextBox();
		comboBox_2 = new ComboBox();
		label_5 = new Label();
		comboBox_3 = new ComboBox();
		groupBox_2 = new GroupBox();
		label_6 = new Label();
		numericUpDown_0 = new NumericUpDown();
		label_7 = new Label();
		numericUpDown_1 = new NumericUpDown();
		label_8 = new Label();
		numericUpDown_2 = new NumericUpDown();
		label_9 = new Label();
		label_10 = new Label();
		numericUpDown_3 = new NumericUpDown();
		label_11 = new Label();
		groupBox_3 = new GroupBox();
		numericUpDown_24 = new NumericUpDown();
		label_41 = new Label();
		numericUpDown_12 = new NumericUpDown();
		label_27 = new Label();
		numericUpDown_4 = new NumericUpDown();
		label_12 = new Label();
		checkBox_2 = new CheckBox();
		numericUpDown_5 = new NumericUpDown();
		label_13 = new Label();
		comboBox_4 = new ComboBox();
		numericUpDown_6 = new NumericUpDown();
		label_14 = new Label();
		groupBox_4 = new GroupBox();
		checkBox_5 = new CheckBox();
		numericUpDown_7 = new NumericUpDown();
		label_15 = new Label();
		numericUpDown_8 = new NumericUpDown();
		label_16 = new Label();
		numericUpDown_9 = new NumericUpDown();
		label_17 = new Label();
		label_18 = new Label();
		label_19 = new Label();
		label_20 = new Label();
		groupBox_5 = new GroupBox();
		checkBox_12 = new CheckBox();
		numericUpDown_22 = new NumericUpDown();
		label_39 = new Label();
		label_37 = new Label();
		numericUpDown_21 = new NumericUpDown();
		label_38 = new Label();
		checkBox_11 = new CheckBox();
		label_30 = new Label();
		numericUpDown_15 = new NumericUpDown();
		label_31 = new Label();
		numericUpDown_13 = new NumericUpDown();
		label_28 = new Label();
		radioButton_0 = new RadioButton();
		radioButton_1 = new RadioButton();
		checkBox_3 = new CheckBox();
		checkBox_4 = new CheckBox();
		label_21 = new Label();
		numericUpDown_10 = new NumericUpDown();
		label_23 = new Label();
		label_22 = new Label();
		dateTimePicker_0 = new DateTimePicker();
		numericUpDown_11 = new NumericUpDown();
		label_24 = new Label();
		dateTimePicker_1 = new DateTimePicker();
		label_25 = new Label();
		label_26 = new Label();
		tabControl_1 = new TabControl();
		contextMenuStrip_0.SuspendLayout();
		panel_0.SuspendLayout();
		tabPage_0.SuspendLayout();
		contextMenuStrip_1.SuspendLayout();
		panel_1.SuspendLayout();
		tabPage_1.SuspendLayout();
		panel_2.SuspendLayout();
		panel_3.SuspendLayout();
		tabControl_0.SuspendLayout();
		tabPage_2.SuspendLayout();
		panel_4.SuspendLayout();
		((ISupportInitialize)dataGridView_0).BeginInit();
		contextMenuStrip_2.SuspendLayout();
		tabPage_3.SuspendLayout();
		((ISupportInitialize)dataGridView_1).BeginInit();
		((ISupportInitialize)dataGridView_2).BeginInit();
		tabPage_4.SuspendLayout();
		((ISupportInitialize)numericUpDown_23).BeginInit();
		groupBox_7.SuspendLayout();
		((ISupportInitialize)numericUpDown_18).BeginInit();
		((ISupportInitialize)numericUpDown_19).BeginInit();
		((ISupportInitialize)numericUpDown_20).BeginInit();
		groupBox_6.SuspendLayout();
		((ISupportInitialize)numericUpDown_16).BeginInit();
		((ISupportInitialize)numericUpDown_17).BeginInit();
		((ISupportInitialize)numericUpDown_14).BeginInit();
		groupBox_0.SuspendLayout();
		groupBox_1.SuspendLayout();
		groupBox_2.SuspendLayout();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		((ISupportInitialize)numericUpDown_2).BeginInit();
		((ISupportInitialize)numericUpDown_3).BeginInit();
		groupBox_3.SuspendLayout();
		((ISupportInitialize)numericUpDown_24).BeginInit();
		((ISupportInitialize)numericUpDown_12).BeginInit();
		((ISupportInitialize)numericUpDown_4).BeginInit();
		((ISupportInitialize)numericUpDown_5).BeginInit();
		((ISupportInitialize)numericUpDown_6).BeginInit();
		groupBox_4.SuspendLayout();
		((ISupportInitialize)numericUpDown_7).BeginInit();
		((ISupportInitialize)numericUpDown_8).BeginInit();
		((ISupportInitialize)numericUpDown_9).BeginInit();
		groupBox_5.SuspendLayout();
		((ISupportInitialize)numericUpDown_22).BeginInit();
		((ISupportInitialize)numericUpDown_21).BeginInit();
		((ISupportInitialize)numericUpDown_15).BeginInit();
		((ISupportInitialize)numericUpDown_13).BeginInit();
		((ISupportInitialize)numericUpDown_10).BeginInit();
		((ISupportInitialize)numericUpDown_11).BeginInit();
		tabControl_1.SuspendLayout();
		SuspendLayout();
		contextMenuStrip_0.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[9] { toolStripMenuItem_0, toolStripMenuItem_1, toolStripMenuItem_2, toolStripMenuItem_3, toolStripMenuItem_7, toolStripMenuItem_11, toolStripMenuItem_12, toolStripMenuItem_8, toolStripMenuItem_9 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_0.Size = new Size(228, 202);
		contextMenuStrip_0.Opening += contextMenuStrip_0_Opening;
		toolStripMenuItem_0.Name = Class439.smethod_0(-435342968);
		toolStripMenuItem_0.Size = new Size(227, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435342952);
		toolStripMenuItem_0.Click += toolStripMenuItem_0_Click;
		toolStripMenuItem_1.Name = Class439.smethod_0(-435342998);
		toolStripMenuItem_1.Size = new Size(227, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435343026);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_2.Name = Class439.smethod_0(-435343021);
		toolStripMenuItem_2.Size = new Size(227, 22);
		toolStripMenuItem_2.Text = Class439.smethod_0(-435343067);
		toolStripMenuItem_2.Click += toolStripMenuItem_2_Click;
		toolStripMenuItem_3.Name = Class439.smethod_0(-435343090);
		toolStripMenuItem_3.Size = new Size(227, 22);
		toolStripMenuItem_3.Text = Class439.smethod_0(-435343081);
		toolStripMenuItem_3.Click += toolStripMenuItem_3_Click;
		toolStripMenuItem_7.Name = Class439.smethod_0(-435353117);
		toolStripMenuItem_7.Size = new Size(227, 22);
		toolStripMenuItem_7.Text = Class439.smethod_0(-435353130);
		toolStripMenuItem_7.Click += toolStripMenuItem_7_Click;
		toolStripMenuItem_11.Name = Class439.smethod_0(-435353206);
		toolStripMenuItem_11.Size = new Size(227, 22);
		toolStripMenuItem_11.Text = Class439.smethod_0(-435353233);
		toolStripMenuItem_11.Click += toolStripMenuItem_11_Click;
		toolStripMenuItem_12.Name = Class439.smethod_0(-435314848);
		toolStripMenuItem_12.Size = new Size(227, 22);
		toolStripMenuItem_12.Text = Class439.smethod_0(-435348825);
		toolStripMenuItem_12.Click += toolStripMenuItem_12_Click;
		toolStripMenuItem_8.Name = Class439.smethod_0(-435342458);
		toolStripMenuItem_8.Size = new Size(227, 22);
		toolStripMenuItem_8.Text = Class439.smethod_0(-435342489);
		toolStripMenuItem_8.Click += toolStripMenuItem_9_Click;
		toolStripMenuItem_9.Name = Class439.smethod_0(-435342476);
		toolStripMenuItem_9.Size = new Size(227, 22);
		toolStripMenuItem_9.Text = Class439.smethod_0(-435342550);
		toolStripMenuItem_9.Click += toolStripMenuItem_9_Click;
		timer_0.Interval = 500;
		timer_0.Tick += timer_0_Tick;
		panel_0.Controls.Add(checkBox_6);
		panel_0.Controls.Add(button_0);
		panel_0.Controls.Add(button_1);
		panel_0.Controls.Add(button_2);
		panel_0.Controls.Add(button_3);
		panel_0.Dock = DockStyle.Top;
		panel_0.Location = new Point(0, 0);
		panel_0.Name = Class439.smethod_0(-435341274);
		panel_0.Size = new Size(2072, 38);
		panel_0.TabIndex = 3;
		panel_0.Paint += panel_0_Paint;
		checkBox_6.AutoSize = true;
		checkBox_6.Location = new Point(384, 11);
		checkBox_6.Name = Class439.smethod_0(-435342536);
		checkBox_6.Size = new Size(110, 17);
		checkBox_6.TabIndex = 4;
		checkBox_6.Text = Class439.smethod_0(-435342584);
		checkBox_6.UseVisualStyleBackColor = true;
		checkBox_6.CheckedChanged += dateTimePicker_1_ValueChanged;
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
		button_3.Click += tabPage_4_Click;
		tabPage_0.Controls.Add(listBox_0);
		tabPage_0.Controls.Add(splitter_0);
		tabPage_0.Controls.Add(panel_1);
		tabPage_0.Location = new Point(4, 22);
		tabPage_0.Name = Class439.smethod_0(-435347365);
		tabPage_0.Padding = new Padding(3);
		tabPage_0.Size = new Size(2064, 907);
		tabPage_0.TabIndex = 2;
		tabPage_0.Text = Class439.smethod_0(-435347372);
		tabPage_0.UseVisualStyleBackColor = true;
		tabPage_0.Click += tabPage_0_Click;
		listBox_0.ContextMenuStrip = contextMenuStrip_1;
		listBox_0.Dock = DockStyle.Fill;
		listBox_0.FormattingEnabled = true;
		listBox_0.Location = new Point(3, 3);
		listBox_0.Name = Class439.smethod_0(-435347421);
		listBox_0.SelectionMode = SelectionMode.MultiExtended;
		listBox_0.Size = new Size(2058, 868);
		listBox_0.TabIndex = 5;
		listBox_0.SelectedIndexChanged += listBox_0_SelectedIndexChanged;
		contextMenuStrip_1.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_1.Items.AddRange(new ToolStripItem[3] { toolStripMenuItem_4, toolStripMenuItem_5, toolStripMenuItem_6 });
		contextMenuStrip_1.Name = Class439.smethod_0(-435347396);
		contextMenuStrip_1.Size = new Size(170, 70);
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
		splitter_0.Location = new Point(3, 871);
		splitter_0.Name = Class439.smethod_0(-435346614);
		splitter_0.Size = new Size(2058, 3);
		splitter_0.TabIndex = 1;
		splitter_0.TabStop = false;
		splitter_0.SplitterMoved += splitter_0_SplitterMoved;
		panel_1.Controls.Add(textBox_0);
		panel_1.Controls.Add(label_0);
		panel_1.Dock = DockStyle.Bottom;
		panel_1.Location = new Point(3, 874);
		panel_1.Name = Class439.smethod_0(-435386940);
		panel_1.Size = new Size(2058, 30);
		panel_1.TabIndex = 0;
		panel_1.Paint += panel_1_Paint;
		textBox_0.Location = new Point(60, 5);
		textBox_0.Name = Class439.smethod_0(-435346598);
		textBox_0.Size = new Size(223, 20);
		textBox_0.TabIndex = 1;
		textBox_0.TextChanged += textBox_0_TextChanged;
		textBox_0.KeyDown += textBox_0_KeyDown;
		label_0.AutoSize = true;
		label_0.Location = new Point(10, 9);
		label_0.Name = Class439.smethod_0(-435346603);
		label_0.Size = new Size(41, 13);
		label_0.TabIndex = 0;
		label_0.Text = Class439.smethod_0(-435346651);
		label_0.Click += label_0_Click;
		tabPage_1.Controls.Add(panel_2);
		tabPage_1.Location = new Point(4, 22);
		tabPage_1.Name = Class439.smethod_0(-435342743);
		tabPage_1.Padding = new Padding(3);
		tabPage_1.Size = new Size(2064, 907);
		tabPage_1.TabIndex = 1;
		tabPage_1.Text = Class439.smethod_0(-435342723);
		tabPage_1.UseVisualStyleBackColor = true;
		tabPage_1.Click += tabPage_1_Click;
		panel_2.Controls.Add(splitter_1);
		panel_2.Controls.Add(splitter_2);
		panel_2.Controls.Add(panel_3);
		panel_2.Controls.Add(dataGridView_2);
		panel_2.Dock = DockStyle.Fill;
		panel_2.Location = new Point(3, 3);
		panel_2.Name = Class439.smethod_0(-435342760);
		panel_2.Size = new Size(2058, 901);
		panel_2.TabIndex = 5;
		panel_2.Paint += panel_2_Paint;
		splitter_1.Dock = DockStyle.Bottom;
		splitter_1.Location = new Point(0, 898);
		splitter_1.Name = Class439.smethod_0(-435359892);
		splitter_1.Size = new Size(2058, 3);
		splitter_1.TabIndex = 10;
		splitter_1.TabStop = false;
		splitter_1.SplitterMoved += splitter_1_SplitterMoved;
		splitter_2.Dock = DockStyle.Top;
		splitter_2.Location = new Point(0, 387);
		splitter_2.Name = Class439.smethod_0(-435361842);
		splitter_2.Size = new Size(2058, 3);
		splitter_2.TabIndex = 8;
		splitter_2.TabStop = false;
		splitter_2.SplitterMoved += splitter_2_SplitterMoved;
		panel_3.Controls.Add(tabControl_0);
		panel_3.Dock = DockStyle.Fill;
		panel_3.Location = new Point(0, 387);
		panel_3.Name = Class439.smethod_0(-435342763);
		panel_3.Size = new Size(2058, 514);
		panel_3.TabIndex = 7;
		panel_3.Paint += panel_3_Paint;
		tabControl_0.Alignment = TabAlignment.Bottom;
		tabControl_0.Controls.Add(tabPage_2);
		tabControl_0.Controls.Add(tabPage_3);
		tabControl_0.Dock = DockStyle.Fill;
		tabControl_0.Location = new Point(0, 0);
		tabControl_0.Name = Class439.smethod_0(-435342789);
		tabControl_0.SelectedIndex = 0;
		tabControl_0.Size = new Size(2058, 514);
		tabControl_0.TabIndex = 2;
		tabControl_0.SelectedIndexChanged += tabControl_0_SelectedIndexChanged;
		tabPage_2.Controls.Add(panel_4);
		tabPage_2.Location = new Point(4, 4);
		tabPage_2.Name = Class439.smethod_0(-435342839);
		tabPage_2.Padding = new Padding(3);
		tabPage_2.Size = new Size(2050, 488);
		tabPage_2.TabIndex = 0;
		tabPage_2.Text = Class439.smethod_0(-435342824);
		tabPage_2.UseVisualStyleBackColor = true;
		tabPage_2.Click += tabPage_2_Click;
		panel_4.Controls.Add(dataGridView_0);
		panel_4.Controls.Add(panel_5);
		panel_4.Dock = DockStyle.Fill;
		panel_4.Location = new Point(3, 3);
		panel_4.Name = Class439.smethod_0(-435362792);
		panel_4.Size = new Size(2044, 482);
		panel_4.TabIndex = 6;
		panel_4.Paint += panel_4_Paint;
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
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
		dataGridView_0.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewTextBoxColumn_5, dataGridViewTextBoxColumn_6, dataGridViewTextBoxColumn_7, dataGridViewTextBoxColumn_8, dataGridViewTextBoxColumn_9, dataGridViewTextBoxColumn_10, dataGridViewTextBoxColumn_11, dataGridViewButtonColumn_0);
		dataGridView_0.ContextMenuStrip = contextMenuStrip_2;
		dataGridView_0.Cursor = Cursors.Default;
		dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = SystemColors.Window;
		dataGridViewCellStyle2.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
		dataGridView_0.DefaultCellStyle = dataGridViewCellStyle2;
		dataGridView_0.Dock = DockStyle.Fill;
		dataGridView_0.Location = new Point(0, 25);
		dataGridView_0.Name = Class439.smethod_0(-435314853);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.RowHeadersWidth = 51;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.Size = new Size(2044, 457);
		dataGridView_0.TabIndex = 8;
		dataGridView_0.CellContentClick += dataGridView_0_CellContentClick;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_0.MinimumWidth = 6;
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435314906);
		dataGridViewTextBoxColumn_0.Width = 125;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_1.MinimumWidth = 6;
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435314890);
		dataGridViewTextBoxColumn_1.Width = 111;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_2.MinimumWidth = 6;
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435314944);
		dataGridViewTextBoxColumn_2.Width = 40;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_3.MinimumWidth = 6;
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435314926);
		dataGridViewTextBoxColumn_3.Width = 40;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_4.MinimumWidth = 20;
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435314964);
		dataGridViewTextBoxColumn_4.Width = 80;
		dataGridViewTextBoxColumn_5.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_5.MinimumWidth = 6;
		dataGridViewTextBoxColumn_5.Name = Class439.smethod_0(-435314948);
		dataGridViewTextBoxColumn_5.Width = 55;
		dataGridViewTextBoxColumn_6.HeaderText = Class439.smethod_0(-435376187);
		dataGridViewTextBoxColumn_6.MinimumWidth = 6;
		dataGridViewTextBoxColumn_6.Name = Class439.smethod_0(-435314995);
		dataGridViewTextBoxColumn_6.Width = 50;
		dataGridViewTextBoxColumn_7.HeaderText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_7.MinimumWidth = 6;
		dataGridViewTextBoxColumn_7.Name = Class439.smethod_0(-435314980);
		dataGridViewTextBoxColumn_7.Width = 50;
		dataGridViewTextBoxColumn_8.HeaderText = Class439.smethod_0(-435342025);
		dataGridViewTextBoxColumn_8.MinimumWidth = 6;
		dataGridViewTextBoxColumn_8.Name = Class439.smethod_0(-435315032);
		dataGridViewTextBoxColumn_8.Width = 50;
		dataGridViewTextBoxColumn_9.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_9.MinimumWidth = 6;
		dataGridViewTextBoxColumn_9.Name = Class439.smethod_0(-435315036);
		dataGridViewTextBoxColumn_9.Width = 50;
		dataGridViewTextBoxColumn_10.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_10.MinimumWidth = 6;
		dataGridViewTextBoxColumn_10.Name = Class439.smethod_0(-435315062);
		dataGridViewTextBoxColumn_10.Width = 40;
		dataGridViewTextBoxColumn_11.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_11.MinimumWidth = 6;
		dataGridViewTextBoxColumn_11.Name = Class439.smethod_0(-435315048);
		dataGridViewTextBoxColumn_11.Width = 49;
		dataGridViewButtonColumn_0.HeaderText = string.Empty;
		dataGridViewButtonColumn_0.MinimumWidth = 6;
		dataGridViewButtonColumn_0.Name = Class439.smethod_0(-435341469);
		dataGridViewButtonColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewButtonColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewButtonColumn_0.Width = 30;
		contextMenuStrip_2.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_2.Items.AddRange(new ToolStripItem[1] { toolStripMenuItem_10 });
		contextMenuStrip_2.Name = Class439.smethod_0(-435342180);
		contextMenuStrip_2.Size = new Size(118, 26);
		toolStripMenuItem_10.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_10.Size = new Size(117, 22);
		toolStripMenuItem_10.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_10.Click += toolStripMenuItem_10_Click;
		panel_5.BorderStyle = BorderStyle.FixedSingle;
		panel_5.Dock = DockStyle.Top;
		panel_5.Location = new Point(0, 0);
		panel_5.Name = Class439.smethod_0(-435341450);
		panel_5.Size = new Size(2044, 25);
		panel_5.TabIndex = 7;
		panel_5.Paint += panel_5_Paint;
		tabPage_3.Controls.Add(dataGridView_1);
		tabPage_3.Location = new Point(4, 4);
		tabPage_3.Name = Class439.smethod_0(-435341537);
		tabPage_3.Padding = new Padding(3);
		tabPage_3.Size = new Size(2050, 488);
		tabPage_3.TabIndex = 1;
		tabPage_3.Text = Class439.smethod_0(-435341600);
		tabPage_3.UseVisualStyleBackColor = true;
		tabPage_3.Click += tabPage_3_Click;
		dataGridView_1.AllowUserToAddRows = false;
		dataGridView_1.AllowUserToDeleteRows = false;
		dataGridView_1.AllowUserToResizeRows = false;
		dataGridView_1.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = SystemColors.Control;
		dataGridViewCellStyle3.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
		dataGridView_1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		dataGridView_1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_1.Columns.AddRange(dataGridViewTextBoxColumn_12, dataGridViewTextBoxColumn_13, dataGridViewTextBoxColumn_14, dataGridViewTextBoxColumn_15, dataGridViewTextBoxColumn_16, dataGridViewTextBoxColumn_17, dataGridViewTextBoxColumn_18, dataGridViewTextBoxColumn_19, dataGridViewTextBoxColumn_20, dataGridViewTextBoxColumn_21, dataGridViewTextBoxColumn_22, dataGridViewTextBoxColumn_23, dataGridViewTextBoxColumn_24, dataGridViewTextBoxColumn_25);
		dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = SystemColors.Window;
		dataGridViewCellStyle4.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
		dataGridView_1.DefaultCellStyle = dataGridViewCellStyle4;
		dataGridView_1.Dock = DockStyle.Fill;
		dataGridView_1.Location = new Point(3, 3);
		dataGridView_1.Name = Class439.smethod_0(-435315096);
		dataGridView_1.RowHeadersVisible = false;
		dataGridView_1.RowHeadersWidth = 51;
		dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_1.Size = new Size(2044, 482);
		dataGridView_1.TabIndex = 9;
		dataGridView_1.CellContentClick += dataGridView_1_CellContentClick;
		dataGridViewTextBoxColumn_12.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_12.MinimumWidth = 6;
		dataGridViewTextBoxColumn_12.Name = Class439.smethod_0(-435315081);
		dataGridViewTextBoxColumn_12.Width = 125;
		dataGridViewTextBoxColumn_13.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_13.MinimumWidth = 6;
		dataGridViewTextBoxColumn_13.Name = Class439.smethod_0(-435315129);
		dataGridViewTextBoxColumn_13.Width = 111;
		dataGridViewTextBoxColumn_14.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_14.MinimumWidth = 6;
		dataGridViewTextBoxColumn_14.Name = Class439.smethod_0(-435315119);
		dataGridViewTextBoxColumn_14.Width = 40;
		dataGridViewTextBoxColumn_15.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_15.MinimumWidth = 6;
		dataGridViewTextBoxColumn_15.Name = Class439.smethod_0(-435315165);
		dataGridViewTextBoxColumn_15.Width = 40;
		dataGridViewTextBoxColumn_16.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_16.MinimumWidth = 20;
		dataGridViewTextBoxColumn_16.Name = Class439.smethod_0(-435315139);
		dataGridViewTextBoxColumn_16.Width = 80;
		dataGridViewTextBoxColumn_17.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_17.MinimumWidth = 6;
		dataGridViewTextBoxColumn_17.Name = Class439.smethod_0(-435315187);
		dataGridViewTextBoxColumn_17.Width = 55;
		dataGridViewTextBoxColumn_18.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_18.MinimumWidth = 6;
		dataGridViewTextBoxColumn_18.Name = Class439.smethod_0(-435315182);
		dataGridViewTextBoxColumn_18.Width = 80;
		dataGridViewTextBoxColumn_19.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_19.MinimumWidth = 6;
		dataGridViewTextBoxColumn_19.Name = Class439.smethod_0(-435322387);
		dataGridViewTextBoxColumn_19.Width = 50;
		dataGridViewTextBoxColumn_20.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_20.MinimumWidth = 6;
		dataGridViewTextBoxColumn_20.Name = Class439.smethod_0(-435322377);
		dataGridViewTextBoxColumn_20.Width = 40;
		dataGridViewTextBoxColumn_21.HeaderText = Class439.smethod_0(-435341795);
		dataGridViewTextBoxColumn_21.MinimumWidth = 6;
		dataGridViewTextBoxColumn_21.Name = Class439.smethod_0(-435322406);
		dataGridViewTextBoxColumn_21.Width = 111;
		dataGridViewTextBoxColumn_22.HeaderText = Class439.smethod_0(-435340810);
		dataGridViewTextBoxColumn_22.MinimumWidth = 6;
		dataGridViewTextBoxColumn_22.Name = Class439.smethod_0(-435322455);
		dataGridViewTextBoxColumn_22.Width = 80;
		dataGridViewTextBoxColumn_23.HeaderText = Class439.smethod_0(-435340887);
		dataGridViewTextBoxColumn_23.MinimumWidth = 6;
		dataGridViewTextBoxColumn_23.Name = Class439.smethod_0(-435322435);
		dataGridViewTextBoxColumn_23.Width = 50;
		dataGridViewTextBoxColumn_24.HeaderText = Class439.smethod_0(-435340926);
		dataGridViewTextBoxColumn_24.MinimumWidth = 6;
		dataGridViewTextBoxColumn_24.Name = Class439.smethod_0(-435322490);
		dataGridViewTextBoxColumn_24.Width = 40;
		dataGridViewTextBoxColumn_25.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_25.MinimumWidth = 6;
		dataGridViewTextBoxColumn_25.Name = Class439.smethod_0(-435322518);
		dataGridViewTextBoxColumn_25.Width = 49;
		dataGridView_2.AllowUserToAddRows = false;
		dataGridView_2.AllowUserToDeleteRows = false;
		dataGridView_2.AllowUserToResizeRows = false;
		dataGridView_2.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = SystemColors.Control;
		dataGridViewCellStyle5.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
		dataGridView_2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		dataGridView_2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_2.Columns.AddRange(dataGridViewCheckBoxColumn_0, dataGridViewComboBoxColumn_0, dataGridViewTextBoxColumn_26, dataGridViewComboBoxColumn_1, dataGridViewComboBoxColumn_2, dataGridViewCheckBoxColumn_1, dataGridViewTextBoxColumn_27, dataGridViewTextBoxColumn_28, dataGridViewTextBoxColumn_29, dataGridViewTextBoxColumn_30, dataGridViewTextBoxColumn_31, dataGridViewComboBoxColumn_3, dataGridViewTextBoxColumn_32, dataGridViewTextBoxColumn_33, dataGridViewTextBoxColumn_34, dataGridViewComboBoxColumn_4, dataGridViewCheckBoxColumn_2, dataGridViewTextBoxColumn_35, dataGridViewTextBoxColumn_36, dataGridViewComboBoxColumn_5, dataGridViewComboBoxColumn_6, dataGridViewCheckBoxColumn_3, dataGridViewTextBoxColumn_37, dataGridViewTextBoxColumn_38, dataGridViewTextBoxColumn_39, dataGridViewTextBoxColumn_40, dataGridViewTextBoxColumn_41, dataGridViewTextBoxColumn_42, dataGridViewTextBoxColumn_43, dataGridViewTextBoxColumn_44, dataGridViewTextBoxColumn_45, dataGridViewTextBoxColumn_46, dataGridViewTextBoxColumn_47, dataGridViewCheckBoxColumn_4, dataGridViewTextBoxColumn_48, dataGridViewTextBoxColumn_49, dataGridViewTextBoxColumn_50, dataGridViewTextBoxColumn_51, dataGridViewTextBoxColumn_52, dataGridViewTextBoxColumn_53, dataGridViewTextBoxColumn_54, dataGridViewTextBoxColumn_55);
		dataGridView_2.ContextMenuStrip = contextMenuStrip_0;
		dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle6.BackColor = SystemColors.Window;
		dataGridViewCellStyle6.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
		dataGridView_2.DefaultCellStyle = dataGridViewCellStyle6;
		dataGridView_2.Dock = DockStyle.Top;
		dataGridView_2.GridColor = SystemColors.ButtonHighlight;
		dataGridView_2.Location = new Point(0, 0);
		dataGridView_2.MultiSelect = false;
		dataGridView_2.Name = Class439.smethod_0(-435340299);
		dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = SystemColors.Control;
		dataGridViewCellStyle7.Font = new Font(Class439.smethod_0(-435412168), 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
		dataGridView_2.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
		dataGridView_2.RowHeadersVisible = false;
		dataGridView_2.RowHeadersWidth = 51;
		dataGridView_2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_2.ShowCellToolTips = false;
		dataGridView_2.Size = new Size(2058, 387);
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
		dataGridViewTextBoxColumn_26.Frozen = true;
		dataGridViewTextBoxColumn_26.HeaderText = Class439.smethod_0(-435322502);
		dataGridViewTextBoxColumn_26.MinimumWidth = 6;
		dataGridViewTextBoxColumn_26.Name = Class439.smethod_0(-435322507);
		dataGridViewTextBoxColumn_26.Width = 40;
		dataGridViewComboBoxColumn_1.Frozen = true;
		dataGridViewComboBoxColumn_1.HeaderText = Class439.smethod_0(-435322555);
		dataGridViewComboBoxColumn_1.Items.AddRange(Class439.smethod_0(-435316370), Class439.smethod_0(-435316322));
		dataGridViewComboBoxColumn_1.MinimumWidth = 6;
		dataGridViewComboBoxColumn_1.Name = Class439.smethod_0(-435322540);
		dataGridViewComboBoxColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_1.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_1.Width = 80;
		dataGridViewComboBoxColumn_2.Frozen = true;
		dataGridViewComboBoxColumn_2.HeaderText = Class439.smethod_0(-435340000);
		dataGridViewComboBoxColumn_2.MinimumWidth = 6;
		dataGridViewComboBoxColumn_2.Name = Class439.smethod_0(-435339971);
		dataGridViewComboBoxColumn_2.Width = 50;
		dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle8.NullValue = false;
		dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_1.DefaultCellStyle = dataGridViewCellStyle8;
		dataGridViewCheckBoxColumn_1.Frozen = true;
		dataGridViewCheckBoxColumn_1.HeaderText = Class439.smethod_0(-435350528);
		dataGridViewCheckBoxColumn_1.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_1.Name = Class439.smethod_0(-435354301);
		dataGridViewCheckBoxColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_1.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_1.Width = 45;
		dataGridViewTextBoxColumn_27.Frozen = true;
		dataGridViewTextBoxColumn_27.HeaderText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_27.MinimumWidth = 6;
		dataGridViewTextBoxColumn_27.Name = Class439.smethod_0(-435354288);
		dataGridViewTextBoxColumn_27.ToolTipText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_27.Width = 40;
		dataGridViewTextBoxColumn_28.Frozen = true;
		dataGridViewTextBoxColumn_28.HeaderText = Class439.smethod_0(-435342025);
		dataGridViewTextBoxColumn_28.MinimumWidth = 20;
		dataGridViewTextBoxColumn_28.Name = Class439.smethod_0(-435354321);
		dataGridViewTextBoxColumn_28.Width = 40;
		dataGridViewTextBoxColumn_29.Frozen = true;
		dataGridViewTextBoxColumn_29.HeaderText = Class439.smethod_0(-435354426);
		dataGridViewTextBoxColumn_29.MinimumWidth = 6;
		dataGridViewTextBoxColumn_29.Name = Class439.smethod_0(-435354409);
		dataGridViewTextBoxColumn_29.Width = 50;
		dataGridViewTextBoxColumn_30.Frozen = true;
		dataGridViewTextBoxColumn_30.HeaderText = Class439.smethod_0(-435354459);
		dataGridViewTextBoxColumn_30.MinimumWidth = 6;
		dataGridViewTextBoxColumn_30.Name = Class439.smethod_0(-435354493);
		dataGridViewTextBoxColumn_30.Width = 50;
		dataGridViewTextBoxColumn_31.Frozen = true;
		dataGridViewTextBoxColumn_31.HeaderText = Class439.smethod_0(-435354520);
		dataGridViewTextBoxColumn_31.MinimumWidth = 6;
		dataGridViewTextBoxColumn_31.Name = Class439.smethod_0(-435354499);
		dataGridViewTextBoxColumn_31.Width = 50;
		dataGridViewComboBoxColumn_3.Frozen = true;
		dataGridViewComboBoxColumn_3.HeaderText = Class439.smethod_0(-435354534);
		dataGridViewComboBoxColumn_3.Items.AddRange(Class439.smethod_0(-435348897), Class439.smethod_0(-435355256));
		dataGridViewComboBoxColumn_3.MinimumWidth = 6;
		dataGridViewComboBoxColumn_3.Name = Class439.smethod_0(-435354584);
		dataGridViewComboBoxColumn_3.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_3.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_3.Width = 71;
		dataGridViewTextBoxColumn_32.Frozen = true;
		dataGridViewTextBoxColumn_32.HeaderText = Class439.smethod_0(-435354574);
		dataGridViewTextBoxColumn_32.MinimumWidth = 6;
		dataGridViewTextBoxColumn_32.Name = Class439.smethod_0(-435354617);
		dataGridViewTextBoxColumn_32.Width = 50;
		dataGridViewTextBoxColumn_33.Frozen = true;
		dataGridViewTextBoxColumn_33.HeaderText = Class439.smethod_0(-435322588);
		dataGridViewTextBoxColumn_33.MinimumWidth = 6;
		dataGridViewTextBoxColumn_33.Name = Class439.smethod_0(-435322569);
		dataGridViewTextBoxColumn_33.Width = 50;
		dataGridViewTextBoxColumn_34.Frozen = true;
		dataGridViewTextBoxColumn_34.HeaderText = Class439.smethod_0(-435322620);
		dataGridViewTextBoxColumn_34.MinimumWidth = 6;
		dataGridViewTextBoxColumn_34.Name = Class439.smethod_0(-435322604);
		dataGridViewTextBoxColumn_34.Width = 50;
		dataGridViewComboBoxColumn_4.Frozen = true;
		dataGridViewComboBoxColumn_4.HeaderText = Class439.smethod_0(-435340261);
		dataGridViewComboBoxColumn_4.Items.AddRange(Class439.smethod_0(-435339294), Class439.smethod_0(-435339267), Class439.smethod_0(-435339316));
		dataGridViewComboBoxColumn_4.MinimumWidth = 6;
		dataGridViewComboBoxColumn_4.Name = Class439.smethod_0(-435339306);
		dataGridViewComboBoxColumn_4.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_4.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_4.Width = 70;
		dataGridViewCheckBoxColumn_2.Frozen = true;
		dataGridViewCheckBoxColumn_2.HeaderText = Class439.smethod_0(-435339355);
		dataGridViewCheckBoxColumn_2.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_2.Name = Class439.smethod_0(-435339377);
		dataGridViewCheckBoxColumn_2.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_2.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_2.Width = 50;
		dataGridViewTextBoxColumn_35.Frozen = true;
		dataGridViewTextBoxColumn_35.HeaderText = Class439.smethod_0(-435339375);
		dataGridViewTextBoxColumn_35.MinimumWidth = 6;
		dataGridViewTextBoxColumn_35.Name = Class439.smethod_0(-435339420);
		dataGridViewTextBoxColumn_35.Width = 50;
		dataGridViewTextBoxColumn_36.Frozen = true;
		dataGridViewTextBoxColumn_36.HeaderText = Class439.smethod_0(-435334875);
		dataGridViewTextBoxColumn_36.Name = Class439.smethod_0(-435322630);
		dataGridViewTextBoxColumn_36.Width = 50;
		dataGridViewComboBoxColumn_5.Frozen = true;
		dataGridViewComboBoxColumn_5.HeaderText = Class439.smethod_0(-435349782);
		dataGridViewComboBoxColumn_5.Items.AddRange(Class439.smethod_0(-435348897), Class439.smethod_0(-435355256));
		dataGridViewComboBoxColumn_5.MinimumWidth = 6;
		dataGridViewComboBoxColumn_5.Name = Class439.smethod_0(-435322674);
		dataGridViewComboBoxColumn_5.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_5.Width = 71;
		dataGridViewComboBoxColumn_6.HeaderText = Class439.smethod_0(-435322664);
		dataGridViewComboBoxColumn_6.Items.AddRange(Class439.smethod_0(-435322712), Class439.smethod_0(-435322713), Class439.smethod_0(-435322703));
		dataGridViewComboBoxColumn_6.MinimumWidth = 6;
		dataGridViewComboBoxColumn_6.Name = Class439.smethod_0(-435322752);
		dataGridViewComboBoxColumn_6.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_6.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_6.Width = 70;
		dataGridViewCheckBoxColumn_3.HeaderText = Class439.smethod_0(-435322775);
		dataGridViewCheckBoxColumn_3.Name = Class439.smethod_0(-435322753);
		dataGridViewCheckBoxColumn_3.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_3.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_3.Width = 50;
		dataGridViewTextBoxColumn_37.HeaderText = Class439.smethod_0(-435322814);
		dataGridViewTextBoxColumn_37.Name = Class439.smethod_0(-435322797);
		dataGridViewTextBoxColumn_37.Width = 50;
		dataGridViewTextBoxColumn_38.HeaderText = Class439.smethod_0(-435311042);
		dataGridViewTextBoxColumn_38.Name = Class439.smethod_0(-435322847);
		dataGridViewTextBoxColumn_38.Width = 50;
		dataGridViewTextBoxColumn_39.HeaderText = Class439.smethod_0(-435322869);
		dataGridViewTextBoxColumn_39.Name = Class439.smethod_0(-435322854);
		dataGridViewTextBoxColumn_39.Width = 50;
		dataGridViewTextBoxColumn_40.HeaderText = Class439.smethod_0(-435327470);
		dataGridViewTextBoxColumn_40.Name = Class439.smethod_0(-435321888);
		dataGridViewTextBoxColumn_40.Width = 50;
		dataGridViewTextBoxColumn_41.HeaderText = Class439.smethod_0(-435321908);
		dataGridViewTextBoxColumn_41.Name = Class439.smethod_0(-435321898);
		dataGridViewTextBoxColumn_41.Width = 50;
		dataGridViewTextBoxColumn_42.HeaderText = Class439.smethod_0(-435321921);
		dataGridViewTextBoxColumn_42.Name = Class439.smethod_0(-435321977);
		dataGridViewTextBoxColumn_42.Width = 50;
		dataGridViewTextBoxColumn_43.HeaderText = Class439.smethod_0(-435322014);
		dataGridViewTextBoxColumn_43.MinimumWidth = 6;
		dataGridViewTextBoxColumn_43.Name = Class439.smethod_0(-435321996);
		dataGridViewTextBoxColumn_43.Width = 50;
		dataGridViewTextBoxColumn_44.HeaderText = Class439.smethod_0(-435353783);
		dataGridViewTextBoxColumn_44.MinimumWidth = 6;
		dataGridViewTextBoxColumn_44.Name = Class439.smethod_0(-435353773);
		dataGridViewTextBoxColumn_44.Width = 50;
		dataGridViewTextBoxColumn_45.HeaderText = Class439.smethod_0(-435339668);
		dataGridViewTextBoxColumn_45.MinimumWidth = 6;
		dataGridViewTextBoxColumn_45.Name = Class439.smethod_0(-435339658);
		dataGridViewTextBoxColumn_45.Width = 50;
		dataGridViewTextBoxColumn_46.HeaderText = Class439.smethod_0(-435312689);
		dataGridViewTextBoxColumn_46.MinimumWidth = 6;
		dataGridViewTextBoxColumn_46.Name = Class439.smethod_0(-435322018);
		dataGridViewTextBoxColumn_46.Width = 50;
		dataGridViewTextBoxColumn_47.HeaderText = Class439.smethod_0(-435322068);
		dataGridViewTextBoxColumn_47.MinimumWidth = 6;
		dataGridViewTextBoxColumn_47.Name = Class439.smethod_0(-435322051);
		dataGridViewTextBoxColumn_47.Width = 50;
		dataGridViewCheckBoxColumn_4.HeaderText = Class439.smethod_0(-435347040);
		dataGridViewCheckBoxColumn_4.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_4.Name = Class439.smethod_0(-435347018);
		dataGridViewCheckBoxColumn_4.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_4.Width = 60;
		dataGridViewTextBoxColumn_48.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_48.MinimumWidth = 6;
		dataGridViewTextBoxColumn_48.Name = Class439.smethod_0(-435347067);
		dataGridViewTextBoxColumn_48.Width = 40;
		dataGridViewTextBoxColumn_49.HeaderText = Class439.smethod_0(-435347051);
		dataGridViewTextBoxColumn_49.MinimumWidth = 6;
		dataGridViewTextBoxColumn_49.Name = Class439.smethod_0(-435347077);
		dataGridViewTextBoxColumn_49.Width = 50;
		dataGridViewTextBoxColumn_50.HeaderText = Class439.smethod_0(-435322109);
		dataGridViewTextBoxColumn_50.MinimumWidth = 6;
		dataGridViewTextBoxColumn_50.Name = Class439.smethod_0(-435322089);
		dataGridViewTextBoxColumn_50.ReadOnly = true;
		dataGridViewTextBoxColumn_50.Width = 50;
		dataGridViewTextBoxColumn_51.HeaderText = Class439.smethod_0(-435322117);
		dataGridViewTextBoxColumn_51.MinimumWidth = 6;
		dataGridViewTextBoxColumn_51.Name = Class439.smethod_0(-435322164);
		dataGridViewTextBoxColumn_51.ReadOnly = true;
		dataGridViewTextBoxColumn_51.Width = 50;
		dataGridViewTextBoxColumn_52.HeaderText = Class439.smethod_0(-435322159);
		dataGridViewTextBoxColumn_52.MinimumWidth = 6;
		dataGridViewTextBoxColumn_52.Name = Class439.smethod_0(-435322204);
		dataGridViewTextBoxColumn_52.ReadOnly = true;
		dataGridViewTextBoxColumn_52.Width = 50;
		dataGridViewTextBoxColumn_53.HeaderText = Class439.smethod_0(-435322229);
		dataGridViewTextBoxColumn_53.MinimumWidth = 6;
		dataGridViewTextBoxColumn_53.Name = Class439.smethod_0(-435322209);
		dataGridViewTextBoxColumn_53.ReadOnly = true;
		dataGridViewTextBoxColumn_53.Width = 50;
		dataGridViewTextBoxColumn_54.HeaderText = Class439.smethod_0(-435347259);
		dataGridViewTextBoxColumn_54.MinimumWidth = 6;
		dataGridViewTextBoxColumn_54.Name = Class439.smethod_0(-435322269);
		dataGridViewTextBoxColumn_54.ReadOnly = true;
		dataGridViewTextBoxColumn_54.Width = 50;
		dataGridViewTextBoxColumn_55.HeaderText = Class439.smethod_0(-435347347);
		dataGridViewTextBoxColumn_55.MinimumWidth = 6;
		dataGridViewTextBoxColumn_55.Name = Class439.smethod_0(-435347340);
		dataGridViewTextBoxColumn_55.ReadOnly = true;
		dataGridViewTextBoxColumn_55.Width = 50;
		tabPage_4.Controls.Add(numericUpDown_23);
		tabPage_4.Controls.Add(label_40);
		tabPage_4.Controls.Add(checkBox_13);
		tabPage_4.Controls.Add(comboBox_6);
		tabPage_4.Controls.Add(groupBox_7);
		tabPage_4.Controls.Add(groupBox_6);
		tabPage_4.Controls.Add(checkBox_9);
		tabPage_4.Controls.Add(numericUpDown_14);
		tabPage_4.Controls.Add(label_29);
		tabPage_4.Controls.Add(checkBox_8);
		tabPage_4.Controls.Add(checkBox_7);
		tabPage_4.Controls.Add(comboBox_5);
		tabPage_4.Controls.Add(groupBox_0);
		tabPage_4.Controls.Add(textBox_1);
		tabPage_4.Controls.Add(label_3);
		tabPage_4.Controls.Add(groupBox_1);
		tabPage_4.Controls.Add(comboBox_2);
		tabPage_4.Controls.Add(label_5);
		tabPage_4.Controls.Add(comboBox_3);
		tabPage_4.Controls.Add(groupBox_2);
		tabPage_4.Controls.Add(groupBox_3);
		tabPage_4.Controls.Add(groupBox_4);
		tabPage_4.Controls.Add(label_20);
		tabPage_4.Controls.Add(groupBox_5);
		tabPage_4.Location = new Point(4, 22);
		tabPage_4.Name = Class439.smethod_0(-435346634);
		tabPage_4.Padding = new Padding(3);
		tabPage_4.Size = new Size(2064, 907);
		tabPage_4.TabIndex = 0;
		tabPage_4.Text = Class439.smethod_0(-435363742);
		tabPage_4.UseVisualStyleBackColor = true;
		tabPage_4.Click += tabPage_4_Click;
		numericUpDown_23.DecimalPlaces = 2;
		numericUpDown_23.Location = new Point(99, 753);
		numericUpDown_23.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_23.Name = Class439.smethod_0(-435322250);
		numericUpDown_23.Size = new Size(52, 20);
		numericUpDown_23.TabIndex = 101;
		numericUpDown_23.ValueChanged += dateTimePicker_1_ValueChanged;
		label_40.AutoSize = true;
		label_40.Location = new Point(15, 757);
		label_40.Name = Class439.smethod_0(-435387769);
		label_40.Size = new Size(71, 13);
		label_40.TabIndex = 100;
		label_40.Text = Class439.smethod_0(-435322280);
		checkBox_13.AutoSize = true;
		checkBox_13.Location = new Point(11, 720);
		checkBox_13.Name = Class439.smethod_0(-435322323);
		checkBox_13.Size = new Size(101, 17);
		checkBox_13.TabIndex = 99;
		checkBox_13.Text = Class439.smethod_0(-435322313);
		checkBox_13.UseVisualStyleBackColor = true;
		checkBox_13.CheckedChanged += dateTimePicker_1_ValueChanged;
		comboBox_6.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_6.FormattingEnabled = true;
		comboBox_6.Location = new Point(121, 718);
		comboBox_6.Name = Class439.smethod_0(-435322343);
		comboBox_6.Size = new Size(368, 21);
		comboBox_6.TabIndex = 98;
		comboBox_6.SelectedIndexChanged += dateTimePicker_1_ValueChanged;
		groupBox_7.Controls.Add(label_34);
		groupBox_7.Controls.Add(numericUpDown_18);
		groupBox_7.Controls.Add(label_35);
		groupBox_7.Controls.Add(numericUpDown_19);
		groupBox_7.Controls.Add(label_36);
		groupBox_7.Controls.Add(numericUpDown_20);
		groupBox_7.Controls.Add(checkBox_10);
		groupBox_7.Location = new Point(321, 787);
		groupBox_7.Name = Class439.smethod_0(-435332694);
		groupBox_7.Size = new Size(168, 120);
		groupBox_7.TabIndex = 97;
		groupBox_7.TabStop = false;
		groupBox_7.Text = Class439.smethod_0(-435332679);
		label_34.AutoSize = true;
		label_34.Location = new Point(9, 45);
		label_34.Name = Class439.smethod_0(-435332721);
		label_34.Size = new Size(27, 13);
		label_34.TabIndex = 113;
		label_34.Text = Class439.smethod_0(-435332708);
		numericUpDown_18.DecimalPlaces = 2;
		numericUpDown_18.Location = new Point(48, 93);
		numericUpDown_18.Maximum = new decimal(new int[4] { -1530494976, 232830, 0, 0 });
		numericUpDown_18.Name = Class439.smethod_0(-435332757);
		numericUpDown_18.Size = new Size(83, 20);
		numericUpDown_18.TabIndex = 112;
		numericUpDown_18.ValueChanged += dateTimePicker_1_ValueChanged;
		label_35.AutoSize = true;
		label_35.Location = new Point(10, 97);
		label_35.Name = Class439.smethod_0(-435332739);
		label_35.Size = new Size(27, 13);
		label_35.TabIndex = 111;
		label_35.Text = Class439.smethod_0(-435332796);
		numericUpDown_19.DecimalPlaces = 2;
		numericUpDown_19.Location = new Point(48, 68);
		numericUpDown_19.Maximum = new decimal(new int[4] { -1530494976, 232830, 0, 0 });
		numericUpDown_19.Name = Class439.smethod_0(-435332781);
		numericUpDown_19.Size = new Size(83, 20);
		numericUpDown_19.TabIndex = 110;
		numericUpDown_19.ValueChanged += dateTimePicker_1_ValueChanged;
		label_36.AutoSize = true;
		label_36.Location = new Point(15, 72);
		label_36.Name = Class439.smethod_0(-435332828);
		label_36.Size = new Size(16, 13);
		label_36.TabIndex = 109;
		label_36.Text = Class439.smethod_0(-435343893);
		numericUpDown_20.DecimalPlaces = 2;
		numericUpDown_20.Location = new Point(48, 42);
		numericUpDown_20.Maximum = new decimal(new int[4] { -1530494976, 232830, 0, 0 });
		numericUpDown_20.Name = Class439.smethod_0(-435332809);
		numericUpDown_20.Size = new Size(83, 20);
		numericUpDown_20.TabIndex = 108;
		numericUpDown_20.ValueChanged += dateTimePicker_1_ValueChanged;
		checkBox_10.AutoSize = true;
		checkBox_10.Location = new Point(18, 19);
		checkBox_10.Name = Class439.smethod_0(-435332840);
		checkBox_10.Size = new Size(65, 17);
		checkBox_10.TabIndex = 107;
		checkBox_10.Text = Class439.smethod_0(-435340321);
		checkBox_10.UseVisualStyleBackColor = true;
		checkBox_10.CheckedChanged += dateTimePicker_1_ValueChanged;
		groupBox_6.Controls.Add(radioButton_2);
		groupBox_6.Controls.Add(label_32);
		groupBox_6.Controls.Add(numericUpDown_16);
		groupBox_6.Controls.Add(label_33);
		groupBox_6.Controls.Add(numericUpDown_17);
		groupBox_6.Controls.Add(radioButton_3);
		groupBox_6.Controls.Add(radioButton_4);
		groupBox_6.Location = new Point(14, 795);
		groupBox_6.Name = Class439.smethod_0(-435346681);
		groupBox_6.Size = new Size(301, 112);
		groupBox_6.TabIndex = 96;
		groupBox_6.TabStop = false;
		groupBox_6.Text = Class439.smethod_0(-435321371);
		radioButton_2.AutoSize = true;
		radioButton_2.Location = new Point(15, 76);
		radioButton_2.Name = Class439.smethod_0(-435321391);
		radioButton_2.Size = new Size(216, 17);
		radioButton_2.TabIndex = 6;
		radioButton_2.Text = Class439.smethod_0(-435321435);
		radioButton_2.UseVisualStyleBackColor = true;
		radioButton_2.CheckedChanged += dateTimePicker_1_ValueChanged;
		label_32.AutoSize = true;
		label_32.Location = new Point(266, 53);
		label_32.Name = Class439.smethod_0(-435387473);
		label_32.Size = new Size(29, 13);
		label_32.TabIndex = 5;
		label_32.Text = Class439.smethod_0(-435321449);
		numericUpDown_16.Location = new Point(220, 50);
		numericUpDown_16.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_16.Name = Class439.smethod_0(-435321501);
		numericUpDown_16.Size = new Size(38, 20);
		numericUpDown_16.TabIndex = 4;
		numericUpDown_16.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		numericUpDown_16.ValueChanged += dateTimePicker_1_ValueChanged;
		label_33.AutoSize = true;
		label_33.Location = new Point(198, 54);
		label_33.Name = Class439.smethod_0(-435387676);
		label_33.Size = new Size(16, 13);
		label_33.TabIndex = 3;
		label_33.Text = Class439.smethod_0(-435343893);
		numericUpDown_17.Location = new Point(153, 50);
		numericUpDown_17.Name = Class439.smethod_0(-435321481);
		numericUpDown_17.Size = new Size(38, 20);
		numericUpDown_17.TabIndex = 2;
		numericUpDown_17.ValueChanged += dateTimePicker_1_ValueChanged;
		radioButton_3.AutoSize = true;
		radioButton_3.Location = new Point(15, 50);
		radioButton_3.Name = Class439.smethod_0(-435321510);
		radioButton_3.Size = new Size(139, 17);
		radioButton_3.TabIndex = 1;
		radioButton_3.Text = Class439.smethod_0(-435321554);
		radioButton_3.UseVisualStyleBackColor = true;
		radioButton_3.CheckedChanged += dateTimePicker_1_ValueChanged;
		radioButton_4.AutoSize = true;
		radioButton_4.Checked = true;
		radioButton_4.Location = new Point(15, 27);
		radioButton_4.Name = Class439.smethod_0(-435321589);
		radioButton_4.Size = new Size(101, 17);
		radioButton_4.TabIndex = 0;
		radioButton_4.TabStop = true;
		radioButton_4.Text = Class439.smethod_0(-435321593);
		radioButton_4.UseVisualStyleBackColor = true;
		radioButton_4.CheckedChanged += dateTimePicker_1_ValueChanged;
		checkBox_9.AutoSize = true;
		checkBox_9.Location = new Point(391, 755);
		checkBox_9.Name = Class439.smethod_0(-435321624);
		checkBox_9.Size = new Size(99, 17);
		checkBox_9.TabIndex = 95;
		checkBox_9.Text = Class439.smethod_0(-435311823);
		checkBox_9.UseVisualStyleBackColor = true;
		checkBox_9.CheckedChanged += dateTimePicker_1_ValueChanged;
		numericUpDown_14.Location = new Point(344, 752);
		numericUpDown_14.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_14.Name = Class439.smethod_0(-435351369);
		numericUpDown_14.Size = new Size(31, 20);
		numericUpDown_14.TabIndex = 94;
		numericUpDown_14.ValueChanged += dateTimePicker_1_ValueChanged;
		label_29.AutoSize = true;
		label_29.Location = new Point(260, 755);
		label_29.Name = Class439.smethod_0(-435351400);
		label_29.Size = new Size(81, 13);
		label_29.TabIndex = 93;
		label_29.Text = Class439.smethod_0(-435351454);
		checkBox_8.AutoSize = true;
		checkBox_8.Location = new Point(162, 754);
		checkBox_8.Name = Class439.smethod_0(-435321603);
		checkBox_8.Size = new Size(96, 17);
		checkBox_8.TabIndex = 90;
		checkBox_8.Text = Class439.smethod_0(-435335088);
		checkBox_8.UseVisualStyleBackColor = true;
		checkBox_8.CheckedChanged += dateTimePicker_1_ValueChanged;
		checkBox_7.AutoSize = true;
		checkBox_7.Location = new Point(11, 693);
		checkBox_7.Name = Class439.smethod_0(-435321658);
		checkBox_7.Size = new Size(108, 17);
		checkBox_7.TabIndex = 88;
		checkBox_7.Text = Class439.smethod_0(-435321685);
		checkBox_7.UseVisualStyleBackColor = true;
		checkBox_7.CheckedChanged += dateTimePicker_1_ValueChanged;
		comboBox_5.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_5.FormattingEnabled = true;
		comboBox_5.Location = new Point(121, 691);
		comboBox_5.Name = Class439.smethod_0(-435321677);
		comboBox_5.Size = new Size(368, 21);
		comboBox_5.TabIndex = 86;
		comboBox_5.SelectedIndexChanged += dateTimePicker_1_ValueChanged;
		groupBox_0.Controls.Add(label_1);
		groupBox_0.Controls.Add(label_2);
		groupBox_0.Controls.Add(checkBox_0);
		groupBox_0.Controls.Add(comboBox_0);
		groupBox_0.Controls.Add(checkBox_1);
		groupBox_0.Controls.Add(comboBox_1);
		groupBox_0.Location = new Point(257, 254);
		groupBox_0.Name = Class439.smethod_0(-435321698);
		groupBox_0.Size = new Size(233, 88);
		groupBox_0.TabIndex = 84;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435346828);
		groupBox_0.Enter += groupBox_0_Enter;
		label_1.AutoSize = true;
		label_1.Location = new Point(179, 59);
		label_1.Name = Class439.smethod_0(-435321754);
		label_1.Size = new Size(36, 13);
		label_1.TabIndex = 35;
		label_1.Text = Class439.smethod_0(-435417660);
		label_1.Click += label_1_Click;
		label_2.AutoSize = true;
		label_2.Location = new Point(178, 30);
		label_2.Name = Class439.smethod_0(-435321781);
		label_2.Size = new Size(36, 13);
		label_2.TabIndex = 34;
		label_2.Text = Class439.smethod_0(-435417660);
		label_2.Click += label_2_Click;
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(9, 57);
		checkBox_0.Name = Class439.smethod_0(-435321761);
		checkBox_0.Size = new Size(94, 17);
		checkBox_0.TabIndex = 17;
		checkBox_0.Text = Class439.smethod_0(-435346168);
		checkBox_0.UseVisualStyleBackColor = true;
		checkBox_0.CheckedChanged += dateTimePicker_1_ValueChanged;
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_0.Location = new Point(105, 56);
		comboBox_0.Name = Class439.smethod_0(-435321818);
		comboBox_0.Size = new Size(58, 21);
		comboBox_0.TabIndex = 33;
		comboBox_0.SelectedIndexChanged += comboBox_0_SelectedIndexChanged;
		comboBox_0.TextChanged += dateTimePicker_1_ValueChanged;
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(9, 28);
		checkBox_1.Name = Class439.smethod_0(-435321847);
		checkBox_1.Size = new Size(94, 17);
		checkBox_1.TabIndex = 16;
		checkBox_1.Text = Class439.smethod_0(-435346238);
		checkBox_1.UseVisualStyleBackColor = true;
		checkBox_1.CheckedChanged += dateTimePicker_1_ValueChanged;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435410754),
			Class439.smethod_0(-435410784)
		});
		comboBox_1.Location = new Point(106, 26);
		comboBox_1.Name = Class439.smethod_0(-435321837);
		comboBox_1.Size = new Size(58, 21);
		comboBox_1.TabIndex = 31;
		comboBox_1.SelectedIndexChanged += comboBox_1_SelectedIndexChanged;
		comboBox_1.TextChanged += dateTimePicker_1_ValueChanged;
		textBox_1.Location = new Point(121, 6);
		textBox_1.Name = Class439.smethod_0(-435351256);
		textBox_1.Size = new Size(356, 20);
		textBox_1.TabIndex = 83;
		textBox_1.TextChanged += dateTimePicker_1_ValueChanged;
		label_3.AutoSize = true;
		label_3.Location = new Point(77, 9);
		label_3.Name = Class439.smethod_0(-435351259);
		label_3.Size = new Size(33, 13);
		label_3.TabIndex = 82;
		label_3.Text = Class439.smethod_0(-435361930);
		label_3.Click += label_3_Click;
		groupBox_1.Controls.Add(textBox_2);
		groupBox_1.Controls.Add(label_4);
		groupBox_1.Controls.Add(richTextBox_0);
		groupBox_1.Location = new Point(257, 348);
		groupBox_1.Name = Class439.smethod_0(-435320859);
		groupBox_1.Size = new Size(233, 337);
		groupBox_1.TabIndex = 81;
		groupBox_1.TabStop = false;
		groupBox_1.Text = Class439.smethod_0(-435346298);
		groupBox_1.Enter += groupBox_1_Enter;
		textBox_2.Location = new Point(41, 23);
		textBox_2.Name = Class439.smethod_0(-435320881);
		textBox_2.Size = new Size(60, 20);
		textBox_2.TabIndex = 13;
		textBox_2.TextChanged += dateTimePicker_1_ValueChanged;
		label_4.AutoSize = true;
		label_4.Location = new Point(6, 26);
		label_4.Name = Class439.smethod_0(-435320871);
		label_4.Size = new Size(33, 13);
		label_4.TabIndex = 12;
		label_4.Text = Class439.smethod_0(-435346320);
		label_4.Click += label_4_Click;
		richTextBox_0.Location = new Point(6, 58);
		richTextBox_0.Name = Class439.smethod_0(-435320919);
		richTextBox_0.Size = new Size(221, 273);
		richTextBox_0.TabIndex = 11;
		richTextBox_0.Text = string.Empty;
		richTextBox_0.TextChanged += dateTimePicker_1_ValueChanged;
		comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_2.FormattingEnabled = true;
		comboBox_2.Location = new Point(121, 33);
		comboBox_2.Name = Class439.smethod_0(-435351244);
		comboBox_2.Size = new Size(356, 21);
		comboBox_2.TabIndex = 80;
		comboBox_2.SelectedIndexChanged += comboBox_2_SelectedIndexChanged;
		comboBox_2.TextChanged += dateTimePicker_1_ValueChanged;
		label_5.AutoSize = true;
		label_5.Location = new Point(12, 36);
		label_5.Name = Class439.smethod_0(-435351265);
		label_5.Size = new Size(100, 13);
		label_5.TabIndex = 79;
		label_5.Text = Class439.smethod_0(-435351323);
		label_5.Click += label_5_Click;
		comboBox_3.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_3.FormattingEnabled = true;
		comboBox_3.Location = new Point(121, 60);
		comboBox_3.Name = Class439.smethod_0(-435320904);
		comboBox_3.Size = new Size(356, 21);
		comboBox_3.TabIndex = 78;
		comboBox_3.SelectedIndexChanged += comboBox_3_SelectedIndexChanged;
		comboBox_3.TextChanged += dateTimePicker_1_ValueChanged;
		groupBox_2.Controls.Add(label_6);
		groupBox_2.Controls.Add(numericUpDown_0);
		groupBox_2.Controls.Add(label_7);
		groupBox_2.Controls.Add(numericUpDown_1);
		groupBox_2.Controls.Add(label_8);
		groupBox_2.Controls.Add(numericUpDown_2);
		groupBox_2.Controls.Add(label_9);
		groupBox_2.Controls.Add(label_10);
		groupBox_2.Controls.Add(numericUpDown_3);
		groupBox_2.Controls.Add(label_11);
		groupBox_2.Location = new Point(11, 254);
		groupBox_2.Name = Class439.smethod_0(-435320957);
		groupBox_2.Size = new Size(224, 131);
		groupBox_2.TabIndex = 77;
		groupBox_2.TabStop = false;
		groupBox_2.Text = Class439.smethod_0(-435320990);
		groupBox_2.Enter += groupBox_2_Enter;
		label_6.AutoSize = true;
		label_6.Location = new Point(139, 104);
		label_6.Name = Class439.smethod_0(-435346932);
		label_6.Size = new Size(20, 13);
		label_6.TabIndex = 70;
		label_6.Text = Class439.smethod_0(-435346665);
		label_6.Click += label_6_Click;
		numericUpDown_0.Location = new Point(78, 100);
		numericUpDown_0.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435321014);
		numericUpDown_0.Size = new Size(52, 20);
		numericUpDown_0.TabIndex = 69;
		numericUpDown_0.ValueChanged += dateTimePicker_1_ValueChanged;
		label_7.AutoSize = true;
		label_7.Location = new Point(22, 102);
		label_7.Name = Class439.smethod_0(-435320998);
		label_7.Size = new Size(53, 13);
		label_7.TabIndex = 68;
		label_7.Text = Class439.smethod_0(-435321045);
		label_7.Click += label_7_Click;
		numericUpDown_1.Location = new Point(166, 73);
		numericUpDown_1.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435321029);
		numericUpDown_1.Size = new Size(48, 20);
		numericUpDown_1.TabIndex = 67;
		numericUpDown_1.ValueChanged += dateTimePicker_1_ValueChanged;
		label_8.AutoSize = true;
		label_8.Location = new Point(18, 75);
		label_8.Name = Class439.smethod_0(-435321064);
		label_8.Size = new Size(142, 13);
		label_8.TabIndex = 66;
		label_8.Text = Class439.smethod_0(-435321107);
		label_8.Click += label_8_Click;
		numericUpDown_2.Location = new Point(122, 47);
		numericUpDown_2.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_2.Name = Class439.smethod_0(-435337286);
		numericUpDown_2.Size = new Size(48, 20);
		numericUpDown_2.TabIndex = 65;
		numericUpDown_2.ValueChanged += dateTimePicker_1_ValueChanged;
		label_9.AutoSize = true;
		label_9.Location = new Point(18, 49);
		label_9.Name = Class439.smethod_0(-435337336);
		label_9.Size = new Size(56, 13);
		label_9.TabIndex = 64;
		label_9.Text = Class439.smethod_0(-435321149);
		label_9.Click += label_9_Click;
		label_10.AutoSize = true;
		label_10.Location = new Point(175, 24);
		label_10.Name = Class439.smethod_0(-435344955);
		label_10.Size = new Size(32, 13);
		label_10.TabIndex = 63;
		label_10.Text = Class439.smethod_0(-435346912);
		label_10.Click += label_10_Click;
		numericUpDown_3.Location = new Point(86, 21);
		numericUpDown_3.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_3.Name = Class439.smethod_0(-435321136);
		numericUpDown_3.Size = new Size(84, 20);
		numericUpDown_3.TabIndex = 62;
		numericUpDown_3.ValueChanged += dateTimePicker_1_ValueChanged;
		label_11.AutoSize = true;
		label_11.Location = new Point(18, 23);
		label_11.Name = Class439.smethod_0(-435321183);
		label_11.Size = new Size(55, 13);
		label_11.TabIndex = 61;
		label_11.Text = Class439.smethod_0(-435345934);
		label_11.Click += label_11_Click;
		groupBox_3.Controls.Add(numericUpDown_24);
		groupBox_3.Controls.Add(label_41);
		groupBox_3.Controls.Add(numericUpDown_12);
		groupBox_3.Controls.Add(label_27);
		groupBox_3.Controls.Add(numericUpDown_4);
		groupBox_3.Controls.Add(label_12);
		groupBox_3.Controls.Add(checkBox_2);
		groupBox_3.Controls.Add(numericUpDown_5);
		groupBox_3.Controls.Add(label_13);
		groupBox_3.Controls.Add(comboBox_4);
		groupBox_3.Controls.Add(numericUpDown_6);
		groupBox_3.Controls.Add(label_14);
		groupBox_3.Location = new Point(11, 510);
		groupBox_3.Name = Class439.smethod_0(-435344008);
		groupBox_3.Size = new Size(238, 175);
		groupBox_3.TabIndex = 76;
		groupBox_3.TabStop = false;
		groupBox_3.Text = Class439.smethod_0(-435321161);
		groupBox_3.Enter += groupBox_3_Enter;
		numericUpDown_24.Location = new Point(105, 63);
		numericUpDown_24.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_24.Name = Class439.smethod_0(-435321186);
		numericUpDown_24.Size = new Size(69, 20);
		numericUpDown_24.TabIndex = 70;
		label_41.AutoSize = true;
		label_41.Location = new Point(6, 66);
		label_41.Name = Class439.smethod_0(-435344796);
		label_41.Size = new Size(90, 13);
		label_41.TabIndex = 69;
		label_41.Text = Class439.smethod_0(-435321236);
		numericUpDown_12.Location = new Point(178, 145);
		numericUpDown_12.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_12.Name = Class439.smethod_0(-435313271);
		numericUpDown_12.Size = new Size(50, 20);
		numericUpDown_12.TabIndex = 68;
		numericUpDown_12.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_12.ValueChanged += dateTimePicker_1_ValueChanged;
		label_27.AutoSize = true;
		label_27.Location = new Point(7, 148);
		label_27.Name = Class439.smethod_0(-435411506);
		label_27.Size = new Size(169, 13);
		label_27.TabIndex = 67;
		label_27.Text = Class439.smethod_0(-435321228);
		numericUpDown_4.DecimalPlaces = 2;
		numericUpDown_4.Location = new Point(122, 120);
		numericUpDown_4.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435321299);
		numericUpDown_4.Size = new Size(85, 20);
		numericUpDown_4.TabIndex = 66;
		numericUpDown_4.ValueChanged += dateTimePicker_1_ValueChanged;
		label_12.AutoSize = true;
		label_12.Location = new Point(2, 122);
		label_12.Name = Class439.smethod_0(-435321336);
		label_12.Size = new Size(110, 13);
		label_12.TabIndex = 65;
		label_12.Text = Class439.smethod_0(-435321324);
		label_12.Click += label_12_Click;
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(10, 19);
		checkBox_2.Name = Class439.smethod_0(-435344093);
		checkBox_2.Size = new Size(59, 17);
		checkBox_2.TabIndex = 64;
		checkBox_2.Text = Class439.smethod_0(-435344080);
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_2.CheckedChanged += dateTimePicker_1_ValueChanged;
		numericUpDown_5.Location = new Point(110, 94);
		numericUpDown_5.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_5.Name = Class439.smethod_0(-435344250);
		numericUpDown_5.Size = new Size(83, 20);
		numericUpDown_5.TabIndex = 63;
		numericUpDown_5.ValueChanged += dateTimePicker_1_ValueChanged;
		label_13.AutoSize = true;
		label_13.Location = new Point(2, 96);
		label_13.Name = Class439.smethod_0(-435344276);
		label_13.Size = new Size(102, 13);
		label_13.TabIndex = 62;
		label_13.Text = Class439.smethod_0(-435344312);
		label_13.Click += label_13_Click;
		comboBox_4.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_4.FormattingEnabled = true;
		comboBox_4.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435369017),
			Class439.smethod_0(-435368993)
		});
		comboBox_4.Location = new Point(173, 36);
		comboBox_4.Name = Class439.smethod_0(-435344134);
		comboBox_4.Size = new Size(42, 21);
		comboBox_4.TabIndex = 61;
		comboBox_4.SelectedIndexChanged += comboBox_4_SelectedIndexChanged;
		comboBox_4.TextChanged += dateTimePicker_1_ValueChanged;
		numericUpDown_6.Location = new Point(94, 37);
		numericUpDown_6.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_6.Name = Class439.smethod_0(-435344208);
		numericUpDown_6.Size = new Size(69, 20);
		numericUpDown_6.TabIndex = 60;
		numericUpDown_6.ValueChanged += dateTimePicker_1_ValueChanged;
		label_14.AutoSize = true;
		label_14.Location = new Point(6, 40);
		label_14.Name = Class439.smethod_0(-435344139);
		label_14.Size = new Size(82, 13);
		label_14.TabIndex = 59;
		label_14.Text = Class439.smethod_0(-435320333);
		label_14.Click += label_14_Click;
		groupBox_4.Controls.Add(checkBox_5);
		groupBox_4.Controls.Add(numericUpDown_7);
		groupBox_4.Controls.Add(label_15);
		groupBox_4.Controls.Add(numericUpDown_8);
		groupBox_4.Controls.Add(label_16);
		groupBox_4.Controls.Add(numericUpDown_9);
		groupBox_4.Controls.Add(label_17);
		groupBox_4.Controls.Add(label_18);
		groupBox_4.Controls.Add(label_19);
		groupBox_4.Location = new Point(11, 389);
		groupBox_4.Name = Class439.smethod_0(-435352781);
		groupBox_4.Size = new Size(228, 119);
		groupBox_4.TabIndex = 73;
		groupBox_4.TabStop = false;
		groupBox_4.Text = Class439.smethod_0(-435352802);
		groupBox_4.Enter += groupBox_4_Enter;
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(11, 96);
		checkBox_5.Name = Class439.smethod_0(-435352859);
		checkBox_5.Size = new Size(114, 17);
		checkBox_5.TabIndex = 19;
		checkBox_5.Text = Class439.smethod_0(-435345409);
		checkBox_5.UseVisualStyleBackColor = true;
		checkBox_5.CheckedChanged += dateTimePicker_1_ValueChanged;
		numericUpDown_7.Location = new Point(96, 71);
		numericUpDown_7.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_7.Name = Class439.smethod_0(-435344475);
		numericUpDown_7.Size = new Size(44, 20);
		numericUpDown_7.TabIndex = 8;
		numericUpDown_7.ValueChanged += dateTimePicker_1_ValueChanged;
		label_15.AutoSize = true;
		label_15.Location = new Point(146, 49);
		label_15.Name = Class439.smethod_0(-435320358);
		label_15.Size = new Size(47, 13);
		label_15.TabIndex = 7;
		label_15.Text = Class439.smethod_0(-435345486);
		label_15.Click += label_15_Click;
		numericUpDown_8.Location = new Point(96, 48);
		numericUpDown_8.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_8.Name = Class439.smethod_0(-435344494);
		numericUpDown_8.Size = new Size(44, 20);
		numericUpDown_8.TabIndex = 6;
		numericUpDown_8.Value = new decimal(new int[4] { 60, 0, 0, 0 });
		numericUpDown_8.ValueChanged += dateTimePicker_1_ValueChanged;
		label_16.AutoSize = true;
		label_16.Location = new Point(148, 28);
		label_16.Name = Class439.smethod_0(-435320405);
		label_16.Size = new Size(43, 13);
		label_16.TabIndex = 5;
		label_16.Text = Class439.smethod_0(-435345542);
		label_16.Click += label_16_Click;
		numericUpDown_9.Location = new Point(96, 24);
		numericUpDown_9.Name = Class439.smethod_0(-435344568);
		numericUpDown_9.Size = new Size(44, 20);
		numericUpDown_9.TabIndex = 4;
		numericUpDown_9.Value = new decimal(new int[4] { 2, 0, 0, 0 });
		numericUpDown_9.ValueChanged += dateTimePicker_1_ValueChanged;
		label_17.AutoSize = true;
		label_17.Location = new Point(6, 73);
		label_17.Name = Class439.smethod_0(-435320392);
		label_17.Size = new Size(87, 13);
		label_17.TabIndex = 3;
		label_17.Text = Class439.smethod_0(-435345625);
		label_17.Click += label_17_Click;
		label_18.AutoSize = true;
		label_18.Location = new Point(48, 50);
		label_18.Name = Class439.smethod_0(-435338168);
		label_18.Size = new Size(42, 13);
		label_18.TabIndex = 2;
		label_18.Text = Class439.smethod_0(-435345635);
		label_18.Click += label_18_Click;
		label_19.AutoSize = true;
		label_19.Location = new Point(53, 26);
		label_19.Name = Class439.smethod_0(-435338146);
		label_19.Size = new Size(37, 13);
		label_19.TabIndex = 1;
		label_19.Text = Class439.smethod_0(-435345667);
		label_19.Click += label_19_Click;
		label_20.AutoSize = true;
		label_20.Location = new Point(12, 63);
		label_20.Name = Class439.smethod_0(-435320448);
		label_20.Size = new Size(103, 13);
		label_20.TabIndex = 72;
		label_20.Text = Class439.smethod_0(-435320465);
		label_20.Click += label_20_Click;
		groupBox_5.Controls.Add(checkBox_12);
		groupBox_5.Controls.Add(numericUpDown_22);
		groupBox_5.Controls.Add(label_39);
		groupBox_5.Controls.Add(label_37);
		groupBox_5.Controls.Add(numericUpDown_21);
		groupBox_5.Controls.Add(label_38);
		groupBox_5.Controls.Add(checkBox_11);
		groupBox_5.Controls.Add(label_30);
		groupBox_5.Controls.Add(numericUpDown_15);
		groupBox_5.Controls.Add(label_31);
		groupBox_5.Controls.Add(numericUpDown_13);
		groupBox_5.Controls.Add(label_28);
		groupBox_5.Controls.Add(radioButton_0);
		groupBox_5.Controls.Add(radioButton_1);
		groupBox_5.Controls.Add(checkBox_3);
		groupBox_5.Controls.Add(checkBox_4);
		groupBox_5.Controls.Add(label_21);
		groupBox_5.Controls.Add(numericUpDown_10);
		groupBox_5.Controls.Add(label_23);
		groupBox_5.Controls.Add(label_22);
		groupBox_5.Controls.Add(dateTimePicker_0);
		groupBox_5.Controls.Add(numericUpDown_11);
		groupBox_5.Controls.Add(label_24);
		groupBox_5.Controls.Add(dateTimePicker_1);
		groupBox_5.Controls.Add(label_25);
		groupBox_5.Controls.Add(label_26);
		groupBox_5.Location = new Point(11, 87);
		groupBox_5.Name = Class439.smethod_0(-435320459);
		groupBox_5.Size = new Size(479, 161);
		groupBox_5.TabIndex = 71;
		groupBox_5.TabStop = false;
		groupBox_5.Text = Class439.smethod_0(-435351379);
		groupBox_5.Enter += groupBox_5_Enter;
		checkBox_12.AutoSize = true;
		checkBox_12.Location = new Point(188, 132);
		checkBox_12.Name = Class439.smethod_0(-435320490);
		checkBox_12.Size = new Size(146, 17);
		checkBox_12.TabIndex = 100;
		checkBox_12.Text = Class439.smethod_0(-435320514);
		checkBox_12.UseVisualStyleBackColor = true;
		numericUpDown_22.Location = new Point(351, 104);
		numericUpDown_22.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_22.Name = Class439.smethod_0(-435344833);
		numericUpDown_22.Size = new Size(48, 20);
		numericUpDown_22.TabIndex = 99;
		numericUpDown_22.ValueChanged += dateTimePicker_1_ValueChanged;
		label_39.AutoSize = true;
		label_39.Location = new Point(331, 107);
		label_39.Name = Class439.smethod_0(-435320548);
		label_39.Size = new Size(16, 13);
		label_39.TabIndex = 98;
		label_39.Text = Class439.smethod_0(-435343893);
		label_39.TextAlign = ContentAlignment.TopCenter;
		label_37.AutoSize = true;
		label_37.Location = new Point(219, 107);
		label_37.Name = Class439.smethod_0(-435320602);
		label_37.Size = new Size(54, 13);
		label_37.TabIndex = 97;
		label_37.Text = Class439.smethod_0(-435320626);
		numericUpDown_21.Location = new Point(277, 104);
		numericUpDown_21.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_21.Name = Class439.smethod_0(-435343904);
		numericUpDown_21.Size = new Size(48, 20);
		numericUpDown_21.TabIndex = 96;
		numericUpDown_21.ValueChanged += dateTimePicker_1_ValueChanged;
		label_38.AutoSize = true;
		label_38.Location = new Point(406, 107);
		label_38.Name = Class439.smethod_0(-435320610);
		label_38.Size = new Size(47, 13);
		label_38.TabIndex = 95;
		label_38.Text = Class439.smethod_0(-435345486);
		checkBox_11.AutoSize = true;
		checkBox_11.Location = new Point(6, 134);
		checkBox_11.Name = Class439.smethod_0(-435311961);
		checkBox_11.Size = new Size(175, 17);
		checkBox_11.TabIndex = 94;
		checkBox_11.Text = Class439.smethod_0(-435311975);
		checkBox_11.UseVisualStyleBackColor = true;
		checkBox_11.CheckedChanged += dateTimePicker_1_ValueChanged;
		label_30.AutoSize = true;
		label_30.Location = new Point(415, 78);
		label_30.Name = Class439.smethod_0(-435387401);
		label_30.Size = new Size(24, 13);
		label_30.TabIndex = 90;
		label_30.Text = Class439.smethod_0(-435349662);
		numericUpDown_15.Location = new Point(362, 75);
		numericUpDown_15.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_15.Name = Class439.smethod_0(-435320671);
		numericUpDown_15.Size = new Size(48, 20);
		numericUpDown_15.TabIndex = 89;
		numericUpDown_15.ValueChanged += dateTimePicker_1_ValueChanged;
		label_31.AutoSize = true;
		label_31.Location = new Point(282, 78);
		label_31.Name = Class439.smethod_0(-435320652);
		label_31.Size = new Size(59, 13);
		label_31.TabIndex = 88;
		label_31.Text = Class439.smethod_0(-435320680);
		numericUpDown_13.Location = new Point(427, 21);
		numericUpDown_13.Name = Class439.smethod_0(-435320722);
		numericUpDown_13.Size = new Size(41, 20);
		numericUpDown_13.TabIndex = 87;
		numericUpDown_13.ValueChanged += dateTimePicker_1_ValueChanged;
		label_28.AutoSize = true;
		label_28.Location = new Point(369, 23);
		label_28.Name = Class439.smethod_0(-435327701);
		label_28.Size = new Size(52, 13);
		label_28.TabIndex = 86;
		label_28.Text = Class439.smethod_0(-435318223);
		radioButton_0.AutoSize = true;
		radioButton_0.Checked = true;
		radioButton_0.Location = new Point(110, 78);
		radioButton_0.Name = Class439.smethod_0(-435343918);
		radioButton_0.Size = new Size(120, 17);
		radioButton_0.TabIndex = 85;
		radioButton_0.TabStop = true;
		radioButton_0.Text = Class439.smethod_0(-435343942);
		radioButton_0.UseVisualStyleBackColor = true;
		radioButton_0.CheckedChanged += dateTimePicker_1_ValueChanged;
		radioButton_1.AutoSize = true;
		radioButton_1.Location = new Point(7, 78);
		radioButton_1.Name = Class439.smethod_0(-435344000);
		radioButton_1.Size = new Size(96, 17);
		radioButton_1.TabIndex = 84;
		radioButton_1.Text = Class439.smethod_0(-435343980);
		radioButton_1.UseVisualStyleBackColor = true;
		radioButton_1.CheckedChanged += dateTimePicker_1_ValueChanged;
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(7, 49);
		checkBox_3.Name = Class439.smethod_0(-435344297);
		checkBox_3.Size = new Size(107, 17);
		checkBox_3.TabIndex = 55;
		checkBox_3.Text = Class439.smethod_0(-435344321);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_3.CheckedChanged += dateTimePicker_1_ValueChanged;
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(117, 49);
		checkBox_4.Name = Class439.smethod_0(-435312016);
		checkBox_4.Size = new Size(101, 17);
		checkBox_4.TabIndex = 54;
		checkBox_4.Text = Class439.smethod_0(-435351460);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_4.CheckedChanged += dateTimePicker_1_ValueChanged;
		label_21.AutoSize = true;
		label_21.Location = new Point(415, 52);
		label_21.Name = Class439.smethod_0(-435320705);
		label_21.Size = new Size(24, 13);
		label_21.TabIndex = 53;
		label_21.Text = Class439.smethod_0(-435349662);
		label_21.Click += label_21_Click;
		numericUpDown_10.Location = new Point(362, 49);
		numericUpDown_10.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_10.Name = Class439.smethod_0(-435337520);
		numericUpDown_10.Size = new Size(48, 20);
		numericUpDown_10.TabIndex = 52;
		numericUpDown_10.ValueChanged += dateTimePicker_1_ValueChanged;
		label_23.AutoSize = true;
		label_23.Location = new Point(167, 107);
		label_23.Name = Class439.smethod_0(-435320759);
		label_23.Size = new Size(47, 13);
		label_23.TabIndex = 50;
		label_23.Text = Class439.smethod_0(-435345486);
		label_23.Click += label_23_Click;
		label_22.AutoSize = true;
		label_22.Location = new Point(282, 52);
		label_22.Name = Class439.smethod_0(-435337561);
		label_22.Size = new Size(67, 13);
		label_22.TabIndex = 51;
		label_22.Text = Class439.smethod_0(-435351521);
		label_22.Click += label_22_Click;
		dateTimePicker_0.CustomFormat = Class439.smethod_0(-435350607);
		dateTimePicker_0.Format = DateTimePickerFormat.Custom;
		dateTimePicker_0.Location = new Point(287, 21);
		dateTimePicker_0.Name = Class439.smethod_0(-435350656);
		dateTimePicker_0.ShowUpDown = true;
		dateTimePicker_0.Size = new Size(76, 20);
		dateTimePicker_0.TabIndex = 47;
		dateTimePicker_0.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_0.ValueChanged += dateTimePicker_1_ValueChanged;
		numericUpDown_11.Location = new Point(116, 104);
		numericUpDown_11.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_11.Name = Class439.smethod_0(-435320741);
		numericUpDown_11.Size = new Size(48, 20);
		numericUpDown_11.TabIndex = 49;
		numericUpDown_11.ValueChanged += dateTimePicker_1_ValueChanged;
		label_24.AutoSize = true;
		label_24.Location = new Point(6, 107);
		label_24.Name = Class439.smethod_0(-435320798);
		label_24.Size = new Size(104, 13);
		label_24.TabIndex = 48;
		label_24.Text = Class439.smethod_0(-435350572);
		label_24.Click += label_24_Click;
		dateTimePicker_1.CustomFormat = Class439.smethod_0(-435350607);
		dateTimePicker_1.Format = DateTimePickerFormat.Custom;
		dateTimePicker_1.Location = new Point(105, 21);
		dateTimePicker_1.Name = Class439.smethod_0(-435350679);
		dateTimePicker_1.ShowUpDown = true;
		dateTimePicker_1.Size = new Size(76, 20);
		dateTimePicker_1.TabIndex = 46;
		dateTimePicker_1.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_1.ValueChanged += dateTimePicker_1_ValueChanged;
		label_25.AutoSize = true;
		label_25.Location = new Point(187, 25);
		label_25.Name = Class439.smethod_0(-435337467);
		label_25.Size = new Size(92, 13);
		label_25.TabIndex = 45;
		label_25.Text = Class439.smethod_0(-435350691);
		label_25.Click += label_25_Click;
		label_26.AutoSize = true;
		label_26.Location = new Point(7, 25);
		label_26.Name = Class439.smethod_0(-435337526);
		label_26.Size = new Size(92, 13);
		label_26.TabIndex = 44;
		label_26.Text = Class439.smethod_0(-435350783);
		label_26.Click += label_26_Click;
		tabControl_1.Controls.Add(tabPage_1);
		tabControl_1.Controls.Add(tabPage_0);
		tabControl_1.Controls.Add(tabPage_4);
		tabControl_1.Dock = DockStyle.Fill;
		tabControl_1.Location = new Point(0, 38);
		tabControl_1.Name = Class439.smethod_0(-435342693);
		tabControl_1.SelectedIndex = 0;
		tabControl_1.Size = new Size(2072, 933);
		tabControl_1.TabIndex = 0;
		tabControl_1.SelectedIndexChanged += tabControl_1_SelectedIndexChanged;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(2072, 971);
		base.Controls.Add(tabControl_1);
		base.Controls.Add(panel_0);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435320820);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435319830);
		base.FormClosed += GForm22_FormClosed;
		base.Load += GForm22_Load;
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		panel_0.ResumeLayout(performLayout: false);
		panel_0.PerformLayout();
		tabPage_0.ResumeLayout(performLayout: false);
		contextMenuStrip_1.ResumeLayout(performLayout: false);
		panel_1.ResumeLayout(performLayout: false);
		panel_1.PerformLayout();
		tabPage_1.ResumeLayout(performLayout: false);
		panel_2.ResumeLayout(performLayout: false);
		panel_3.ResumeLayout(performLayout: false);
		tabControl_0.ResumeLayout(performLayout: false);
		tabPage_2.ResumeLayout(performLayout: false);
		panel_4.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_0).EndInit();
		contextMenuStrip_2.ResumeLayout(performLayout: false);
		tabPage_3.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_1).EndInit();
		((ISupportInitialize)dataGridView_2).EndInit();
		tabPage_4.ResumeLayout(performLayout: false);
		tabPage_4.PerformLayout();
		((ISupportInitialize)numericUpDown_23).EndInit();
		groupBox_7.ResumeLayout(performLayout: false);
		groupBox_7.PerformLayout();
		((ISupportInitialize)numericUpDown_18).EndInit();
		((ISupportInitialize)numericUpDown_19).EndInit();
		((ISupportInitialize)numericUpDown_20).EndInit();
		groupBox_6.ResumeLayout(performLayout: false);
		groupBox_6.PerformLayout();
		((ISupportInitialize)numericUpDown_16).EndInit();
		((ISupportInitialize)numericUpDown_17).EndInit();
		((ISupportInitialize)numericUpDown_14).EndInit();
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		((ISupportInitialize)numericUpDown_0).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		((ISupportInitialize)numericUpDown_2).EndInit();
		((ISupportInitialize)numericUpDown_3).EndInit();
		groupBox_3.ResumeLayout(performLayout: false);
		groupBox_3.PerformLayout();
		((ISupportInitialize)numericUpDown_24).EndInit();
		((ISupportInitialize)numericUpDown_12).EndInit();
		((ISupportInitialize)numericUpDown_4).EndInit();
		((ISupportInitialize)numericUpDown_5).EndInit();
		((ISupportInitialize)numericUpDown_6).EndInit();
		groupBox_4.ResumeLayout(performLayout: false);
		groupBox_4.PerformLayout();
		((ISupportInitialize)numericUpDown_7).EndInit();
		((ISupportInitialize)numericUpDown_8).EndInit();
		((ISupportInitialize)numericUpDown_9).EndInit();
		groupBox_5.ResumeLayout(performLayout: false);
		groupBox_5.PerformLayout();
		((ISupportInitialize)numericUpDown_22).EndInit();
		((ISupportInitialize)numericUpDown_21).EndInit();
		((ISupportInitialize)numericUpDown_15).EndInit();
		((ISupportInitialize)numericUpDown_13).EndInit();
		((ISupportInitialize)numericUpDown_10).EndInit();
		((ISupportInitialize)numericUpDown_11).EndInit();
		tabControl_1.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}

	private bool method_12(object object_0)
	{
		if (GClass33.smethod_0(object_0).type == StrategyType.OneLegRC)
		{
			return GClass33.smethod_0(object_0).label != oneLegRCStrategy_0.label;
		}
		return false;
	}

	private void method_13()
	{
		GClass30.smethod_12(oneLegRCStrategy_0.label, oneLegRCStrategy_0.ActivityLog, string.Empty, bool_0: true);
	}
}
