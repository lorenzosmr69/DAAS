using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAAS.Strategies;
using DAAS.Strategies.LPooling;
using FXCommonObjects;

public sealed class GForm41 : Form
{
	private sealed class Class472
	{
		public string string_0;

		internal bool method_0(TLPoolingInstrument tlpoolingInstrument_0)
		{
			return tlpoolingInstrument_0.Comment == string_0;
		}
	}

	private sealed class Class473
	{
		public GForm41 gform41_0;

		public int int_0;

		internal void method_0()
		{
			gform41_0.lpoolingStrategy_0.CheckForCloseAll(gform41_0.lpoolingStrategy_0.lstInstruments[int_0]);
		}
	}

	[Serializable]
	private sealed class Class474
	{
		public static readonly Class474 class474_0 = new Class474();

		public static WebBrowserNavigatingEventHandler webBrowserNavigatingEventHandler_0;

		internal void method_0(object sender, WebBrowserNavigatingEventArgs e)
		{
			e.Cancel = true;
			Process.Start(e.Url.AbsoluteUri);
		}
	}

	private sealed class Class475
	{
		public GForm41 gform41_0;

		public int int_0;

		internal void method_0()
		{
			gform41_0.lpoolingStrategy_0.OpenInitialLock(gform41_0.lpoolingStrategy_0.lstInstruments[int_0]);
		}
	}

	private sealed class Class476
	{
		public List<FXOrder> list_0;

		public int int_0;

		public Func<TLPoolingInstrument, bool> func_0;

		internal bool method_0(TLPoolingInstrument tlpoolingInstrument_0)
		{
			return tlpoolingInstrument_0.Comment == list_0[int_0].Comment;
		}
	}

	private LPoolingStrategy lpoolingStrategy_0;

	private bool bool_0;

	private List<FXSession> list_0;

	private BindingSource bindingSource_0;

	private BindingSource bindingSource_1;

	private BindingSource bindingSource_2;

	private bool bool_1;

	private string string_0;

	private GClass57 gclass57_0;

	private IContainer icontainer_0;

	private TextBox textBox_0;

	private ComboBox comboBox_0;

	private Label label_0;

	private Label label_1;

	private GroupBox groupBox_0;

	private TextBox textBox_1;

	private RichTextBox richTextBox_0;

	private GroupBox groupBox_1;

	private ComboBox comboBox_1;

	private Label label_2;

	private Label label_3;

	private Label label_4;

	private TabPage tabPage_0;

	public ListBox listBox_0;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

	private ToolStripMenuItem toolStripMenuItem_1;

	private ToolStripMenuItem toolStripMenuItem_2;

	private Splitter splitter_0;

	private Panel panel_0;

	private TextBox textBox_2;

	private Label label_5;

	private GroupBox groupBox_2;

	private RichTextBox richTextBox_1;

	private WebBrowser webBrowser_0;

	private GroupBox groupBox_3;

	private TabPage tabPage_1;

	private GroupBox groupBox_4;

	private GroupBox groupBox_5;

	public DateTimePicker dateTimePicker_0;

	private Label label_6;

	private CheckBox checkBox_0;

	private CheckBox checkBox_1;

	private CheckBox checkBox_2;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private CheckBox checkBox_5;

	private TextBox textBox_3;

	private Label label_7;

	private ComboBox comboBox_2;

	private Label label_8;

	private GroupBox groupBox_6;

	public DateTimePicker dateTimePicker_1;

	public DateTimePicker dateTimePicker_2;

	private Label label_9;

	private TabPage tabPage_2;

	public DataGridView dataGridView_0;

	private Splitter splitter_1;

	public DataGridView dataGridView_1;

	private Panel panel_1;

	private Label label_10;

	private Label label_11;

	private ContextMenuStrip contextMenuStrip_1;

	private ToolStripMenuItem toolStripMenuItem_3;

	private Splitter splitter_2;

	public DataGridView dataGridView_2;

	private Panel panel_2;

	private Label label_12;

	private Label label_13;

	private ContextMenuStrip contextMenuStrip_2;

	private ToolStripMenuItem toolStripMenuItem_4;

	private ToolStripMenuItem toolStripMenuItem_5;

	private ToolStripMenuItem toolStripMenuItem_6;

	private ToolStripMenuItem toolStripMenuItem_7;

	private ToolStripMenuItem toolStripMenuItem_8;

	private ToolStripMenuItem toolStripMenuItem_9;

	private ToolStripMenuItem toolStripMenuItem_10;

	private ToolStripMenuItem toolStripMenuItem_11;

	private ToolStripMenuItem toolStripMenuItem_12;

	private ToolStripMenuItem toolStripMenuItem_13;

	private ToolStripMenuItem toolStripMenuItem_14;

	private TabControl tabControl_0;

	private TabPage tabPage_3;

	private Panel panel_3;

	private Splitter splitter_3;

	private Splitter splitter_4;

	private Panel panel_4;

	private TabControl tabControl_1;

	private TabPage tabPage_4;

	private Panel panel_5;

	public DataGridView dataGridView_3;

	public DataGridView dataGridView_4;

	private System.Windows.Forms.Timer timer_0;

	private Panel panel_6;

	private CheckBox checkBox_6;

	private Button button_0;

	private Button button_1;

	private Button button_2;

	private ImageList imageList_0;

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

	private GroupBox groupBox_7;

	private CheckBox checkBox_7;

	private ComboBox comboBox_3;

	private Label label_14;

	private NumericUpDown numericUpDown_0;

	private CheckBox checkBox_8;

	private CheckBox checkBox_9;

	private Label label_15;

	private Label label_16;

	private NumericUpDown numericUpDown_1;

	private Label label_17;

	private Label label_18;

	private NumericUpDown numericUpDown_2;

	private Label label_19;

	private Label label_20;

	private NumericUpDown numericUpDown_3;

	private Label label_21;

	private NumericUpDown numericUpDown_4;

	private Label label_22;

	private GroupBox groupBox_8;

	private Label label_23;

	private NumericUpDown numericUpDown_5;

	private Label label_24;

	private NumericUpDown numericUpDown_6;

	private Label label_25;

	private Label label_26;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_20;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_21;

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

	private NumericUpDown numericUpDown_7;

	private Label label_27;

	private NumericUpDown numericUpDown_8;

	private Label label_28;

	private GroupBox groupBox_9;

	private CheckBox checkBox_10;

	private NumericUpDown numericUpDown_9;

	private Label label_29;

	private NumericUpDown numericUpDown_10;

	private Label label_30;

	private NumericUpDown numericUpDown_11;

	private Label label_31;

	private Label label_32;

	private Label label_33;

	private GroupBox groupBox_10;

	private CheckBox checkBox_11;

	private NumericUpDown numericUpDown_12;

	private Label label_34;

	private NumericUpDown numericUpDown_13;

	private Label label_35;

	private NumericUpDown numericUpDown_14;

	private Label label_36;

	private Label label_37;

	private Label label_38;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_38;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_39;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_1;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_40;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_41;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_42;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_43;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_44;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_3;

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

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_56;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_57;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_58;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_59;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_60;

	public GForm41(LPoolingStrategy lpoolingStrategy_1, string string_1, List<FXSession> list_1, GClass57 gclass57_1)
	{
		list_0 = list_1;
		lpoolingStrategy_0 = lpoolingStrategy_1;
		string_0 = string_1;
		method_5();
		gclass57_0 = gclass57_1;
		method_0();
		Text = Class439.smethod_0(-435314629) + lpoolingStrategy_1.label;
		GClass30.smethod_10(dataGridView_4);
		GClass30.smethod_10(dataGridView_2);
		GClass30.smethod_10(dataGridView_3);
		GClass30.smethod_10(dataGridView_1);
		GClass30.smethod_10(dataGridView_0);
		DataGridViewComboBoxColumn obj = dataGridView_4.Columns[dataGridViewComboBoxColumn_1.DisplayIndex] as DataGridViewComboBoxColumn;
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
		comboBox_2.DataSource = bindingSource_0;
		comboBox_1.DataSource = bindingSource_1;
		comboBox_0.DataSource = bindingSource_2;
		comboBox_2.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_2.ValueMember = Class439.smethod_0(-435369967);
		comboBox_1.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_1.ValueMember = Class439.smethod_0(-435369967);
		comboBox_0.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_0.ValueMember = Class439.smethod_0(-435369967);
		if (lpoolingStrategy_0 != null)
		{
			checkBox_6.Checked = lpoolingStrategy_0.autorun;
			Text = lpoolingStrategy_0.type.ToString() + Class439.smethod_0(-435356964) + gclass57_0.method_3(Class439.smethod_0(-435358168)) + Class439.smethod_0(-435406247) + lpoolingStrategy_0.label + Class439.smethod_0(-435388342) + gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435406247) + lpoolingStrategy_0.connectionsInfo();
			label_13.Text = gclass57_0.method_3(Class439.smethod_0(-435368973)) + Class439.smethod_0(-435356964) + lpoolingStrategy_0.SlowSessionName1;
			label_12.Text = gclass57_0.method_3(Class439.smethod_0(-435368973)) + Class439.smethod_0(-435356964) + lpoolingStrategy_0.SlowSessionName2;
			label_11.Text = gclass57_0.method_3(Class439.smethod_0(-435369015)) + Class439.smethod_0(-435356964) + lpoolingStrategy_0.SlowSessionName1;
			label_10.Text = gclass57_0.method_3(Class439.smethod_0(-435369015)) + Class439.smethod_0(-435356964) + lpoolingStrategy_0.SlowSessionName2;
			button_0.Enabled = lpoolingStrategy_0.status == StrategyStatus.Stopped;
			button_1.Enabled = lpoolingStrategy_0.status == StrategyStatus.Running;
			toolStripMenuItem_10.Enabled = lpoolingStrategy_0.status == StrategyStatus.Running;
			if (lpoolingStrategy_0.status == StrategyStatus.Running)
			{
				tabPage_1.smethod_0(bool_0: true);
			}
			comboBox_2.SelectedItem = lpoolingStrategy_0.FastSession;
			comboBox_1.SelectedItem = lpoolingStrategy_0.SlowSession1;
			comboBox_0.SelectedItem = lpoolingStrategy_0.SlowSession2;
			textBox_3.Text = lpoolingStrategy_0.label;
			textBox_1.Text = lpoolingStrategy_0.suffix1;
			richTextBox_0.Text = lpoolingStrategy_0.Mapping1.Replace(';', '\n');
			textBox_0.Text = lpoolingStrategy_0.suffix2;
			richTextBox_1.Text = lpoolingStrategy_0.Mapping2.Replace(';', '\n');
			dateTimePicker_2.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, lpoolingStrategy_0.TimeToStartTrade.Hours, lpoolingStrategy_0.TimeToStartTrade.Minutes, 0);
			dateTimePicker_1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, lpoolingStrategy_0.TimeToStopTrade.Hours, lpoolingStrategy_0.TimeToStopTrade.Minutes, 0);
			checkBox_8.Checked = lpoolingStrategy_0.allowEquityLoss1;
			checkBox_9.Checked = lpoolingStrategy_0.allowEquityLoss2;
			checkBox_7.Checked = lpoolingStrategy_0.EnableEquityControl;
			bool_0 = lpoolingStrategy_0.EnableEquityControl;
			if (lpoolingStrategy_0.MaxEquityLossPercent > 0)
			{
				numericUpDown_0.Value = lpoolingStrategy_0.MaxEquityLossPercent;
				comboBox_3.Text = Class439.smethod_0(-435369017);
			}
			else if (lpoolingStrategy_0.MaxEquityLossValue > 0)
			{
				numericUpDown_0.Value = lpoolingStrategy_0.MaxEquityLossValue;
				comboBox_3.Text = Class439.smethod_0(-435368993);
			}
			checkBox_5.Checked = lpoolingStrategy_0.CloseOnMonday;
			checkBox_4.Checked = lpoolingStrategy_0.CloseOnTuesday;
			checkBox_3.Checked = lpoolingStrategy_0.CloseOnWednesday;
			checkBox_2.Checked = lpoolingStrategy_0.CloseOnThursday;
			checkBox_1.Checked = lpoolingStrategy_0.CloseOnFriday;
			checkBox_0.Checked = lpoolingStrategy_0.CloseOnSaturday;
			numericUpDown_5.Value = lpoolingStrategy_0.PauseBtwOpenLocks;
			numericUpDown_6.Value = lpoolingStrategy_0.PauseBtwCloseLocks;
			numericUpDown_7.Value = (decimal)lpoolingStrategy_0.MaxLotsTotal;
			numericUpDown_8.Value = lpoolingStrategy_0.MaxOrdersTotal;
			dateTimePicker_0.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, lpoolingStrategy_0.CloseTime.Hours, lpoolingStrategy_0.CloseTime.Minutes, 0);
			numericUpDown_10.Value = lpoolingStrategy_0.pauseAfterArb1;
			numericUpDown_4.Value = lpoolingStrategy_0.pauseAfterArb2;
			numericUpDown_11.Value = lpoolingStrategy_0.OffsetCalcPeriod1;
			numericUpDown_3.Value = lpoolingStrategy_0.OffsetCalcInterval1;
			numericUpDown_9.Value = lpoolingStrategy_0.OffsetCalcMinticks1;
			checkBox_10.Checked = lpoolingStrategy_0.VerboseOffsetToLog1;
			numericUpDown_14.Value = lpoolingStrategy_0.OffsetCalcPeriod2;
			numericUpDown_13.Value = lpoolingStrategy_0.OffsetCalcInterval2;
			numericUpDown_12.Value = lpoolingStrategy_0.OffsetCalcMinticks2;
			checkBox_11.Checked = lpoolingStrategy_0.VerboseOffsetToLog2;
			button_2.Text = ((lpoolingStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
			if (lpoolingStrategy_0.label != string.Empty)
			{
				GClass30.smethod_4(global::MainForm.string_3 + Class439.smethod_0(-435369029) + lpoolingStrategy_0.label, dataGridView_4);
				GClass30.smethod_5(global::MainForm.string_3 + Class439.smethod_0(-435369029) + lpoolingStrategy_0.label, dataGridView_4);
			}
			for (int i = 0; i < lpoolingStrategy_0.lstInstruments.Count; i++)
			{
				if (!dataGridViewComboBoxColumn_0.Items.Contains(lpoolingStrategy_0.lstInstruments[i].Name))
				{
					dataGridViewComboBoxColumn_0.Items.Add(lpoolingStrategy_0.lstInstruments[i].Name);
				}
			}
			foreach (TLPoolingInstrument lstInstrument in lpoolingStrategy_0.lstInstruments)
			{
				DataGridViewRowCollection rows = dataGridView_4.Rows;
				object[] values = lstInstrument.SplitInfo();
				rows.Add(values);
			}
			GClass30.smethod_9(dataGridView_2);
			GClass30.smethod_9(dataGridView_1);
			GClass30.smethod_9(dataGridView_3);
			GClass30.smethod_9(dataGridView_0);
			GClass30.smethod_9(dataGridView_4);
			try
			{
				for (int j = 0; j < lpoolingStrategy_0.lstOpenedOrders1.Count; j++)
				{
					FXOrder fxorder_ = lpoolingStrategy_0.lstOpenedOrders1[j];
					DataGridViewRowCollection rows2 = dataGridView_2.Rows;
					object[] values = fxorder_.smethod_0();
					rows2.Add(values);
				}
			}
			catch (Exception)
			{
			}
			if (lpoolingStrategy_0.SlowSessionName1 == string.Empty || lpoolingStrategy_0.SlowSessionName2 == string.Empty)
			{
				tabControl_0.SelectedTab = tabPage_1;
			}
		}
		GClass30.smethod_6(toolStripMenuItem_4, dataGridView_4);
		foreach (ToolStripMenuItem dropDownItem in toolStripMenuItem_4.DropDownItems)
		{
			dropDownItem.Click += method_1;
		}
		GClass30.smethod_8(toolStripMenuItem_4, dataGridView_4);
		timer_0.Enabled = true;
		GClass17.smethod_1(button_3);
		button_3.Enabled = false;
		webBrowser_0.Navigating += Class474.class474_0.method_0;
	}

	private void method_0()
	{
		groupBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369079)) + Class439.smethod_0(-435369081);
		groupBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369079)) + Class439.smethod_0(-435369060);
		checkBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435314659));
		checkBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435314659));
		label_15.Text = gclass57_0.method_3(Class439.smethod_0(-435313685));
		label_19.Text = gclass57_0.method_3(Class439.smethod_0(-435313685));
		label_16.Text = gclass57_0.method_3(Class439.smethod_0(-435369139));
		label_18.Text = gclass57_0.method_3(Class439.smethod_0(-435369139));
		label_17.Text = gclass57_0.method_3(Class439.smethod_0(-435313695));
		label_22.Text = gclass57_0.method_3(Class439.smethod_0(-435313695));
		label_20.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_21.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_28.Text = gclass57_0.method_3(Class439.smethod_0(-435313665));
		label_27.Text = gclass57_0.method_3(Class439.smethod_0(-435313675));
		checkBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369125));
		button_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369135));
		button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369169));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369179));
		tabPage_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369165));
		tabPage_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369207));
		tabPage_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369209));
		label_7.Text = gclass57_0.method_3(Class439.smethod_0(-435358168));
		label_8.Text = gclass57_0.method_3(Class439.smethod_0(-435369187));
		label_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435369081);
		label_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435369060);
		groupBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369247));
		label_9.Text = gclass57_0.method_3(Class439.smethod_0(-435369217));
		label_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369227));
		groupBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369326));
		label_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369368));
		groupBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369326));
		label_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369368));
		groupBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369388));
		groupBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369438));
		checkBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369416));
		checkBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369418));
		checkBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369460));
		checkBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369446));
		checkBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369456));
		checkBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368466));
		label_6.Text = gclass57_0.method_3(Class439.smethod_0(-435368476));
		groupBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435368462));
		label_26.Text = gclass57_0.method_3(Class439.smethod_0(-435368504));
		label_25.Text = gclass57_0.method_3(Class439.smethod_0(-435368506));
		label_24.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		label_23.Text = gclass57_0.method_3(Class439.smethod_0(-435369329));
		groupBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435368544));
		checkBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435368514));
		label_14.Text = gclass57_0.method_3(Class439.smethod_0(-435368524));
		tabPage_4.Text = gclass57_0.method_3(Class439.smethod_0(-435368592));
		tabPage_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368626));
		label_5.Text = gclass57_0.method_3(Class439.smethod_0(-435368636));
		dataGridViewCheckBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368514));
		dataGridViewComboBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368622));
		dataGridViewTextBoxColumn_38.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355377)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_39.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355377)) + Class439.smethod_0(-435369060);
		dataGridViewComboBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368661));
		dataGridViewComboBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368651));
		dataGridViewTextBoxColumn_40.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368679));
		dataGridViewTextBoxColumn_41.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435313725));
		dataGridViewTextBoxColumn_42.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435313703));
		dataGridViewTextBoxColumn_43.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435313705));
		dataGridViewComboBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435313747));
		dataGridViewTextBoxColumn_45.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368681)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_46.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368681)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_47.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368723));
		dataGridViewTextBoxColumn_48.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368709));
		dataGridViewTextBoxColumn_49.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_50.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355455));
		dataGridViewTextBoxColumn_51.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355425));
		dataGridViewTextBoxColumn_56.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435313733)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_57.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435313733)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_58.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368821)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_59.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368821)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_60.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368831));
		dataGridViewTextBoxColumn_52.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368719)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_53.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368719)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_54.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368753)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_55.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368753)) + Class439.smethod_0(-435369060);
		dataGridViewCheckBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368763));
		dataGridViewTextBoxColumn_20.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_21.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_22.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_23.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_24.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_25.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_26.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_27.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435313743));
		dataGridViewTextBoxColumn_28.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435313777));
		dataGridViewTextBoxColumn_29.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_30.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_31.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_32.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_33.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_34.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_35.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_36.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435313743));
		dataGridViewTextBoxColumn_37.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435313777));
		dataGridViewTextBoxColumn_10.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_11.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_12.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_13.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_14.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_15.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_16.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_17.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368476));
		dataGridViewTextBoxColumn_18.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368913));
		dataGridViewTextBoxColumn_19.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_5.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_6.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_7.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368476));
		dataGridViewTextBoxColumn_8.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368913));
		dataGridViewTextBoxColumn_9.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		toolStripMenuItem_4.Text = gclass57_0.method_3(Class439.smethod_0(-435368951));
		toolStripMenuItem_5.Text = gclass57_0.method_3(Class439.smethod_0(-435313787));
		toolStripMenuItem_6.Text = gclass57_0.method_3(Class439.smethod_0(-435368931));
		toolStripMenuItem_7.Text = gclass57_0.method_3(Class439.smethod_0(-435367957));
		toolStripMenuItem_8.Text = gclass57_0.method_3(Class439.smethod_0(-435367967));
		toolStripMenuItem_9.Text = gclass57_0.method_3(Class439.smethod_0(-435367937));
		toolStripMenuItem_10.Text = gclass57_0.method_3(Class439.smethod_0(-435367947));
		toolStripMenuItem_11.Text = gclass57_0.method_3(Class439.smethod_0(-435367997));
		toolStripMenuItem_13.Text = gclass57_0.method_3(Class439.smethod_0(-435367975));
		toolStripMenuItem_14.Text = gclass57_0.method_3(Class439.smethod_0(-435367977));
		toolStripMenuItem_12.Text = gclass57_0.method_3(Class439.smethod_0(-435355485));
		toolStripMenuItem_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368019));
		toolStripMenuItem_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368005));
		toolStripMenuItem_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368015));
	}

	private void method_1(object sender, EventArgs e)
	{
		ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
		toolStripMenuItem.Checked = !toolStripMenuItem.Checked;
		GClass30.smethod_7(dataGridView_4, toolStripMenuItem.Text, toolStripMenuItem.Checked);
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		if (comboBox_2.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368059)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (comboBox_1.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368095), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (comboBox_0.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368075), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (!comboBox_1.smethod_10() && !comboBox_0.smethod_10())
		{
			if (numericUpDown_0.Value != 0m && comboBox_3.Text == string.Empty)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368125)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				comboBox_3.Focus();
				comboBox_3.DroppedDown = true;
				return;
			}
			if (GClass30.smethod_1(textBox_3.Text))
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368103)), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (!checkBox_8.Checked && !checkBox_9.Checked)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435313773)), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (checkBox_8.Checked && checkBox_9.Checked)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435313815)), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			lpoolingStrategy_0.autorun = checkBox_6.Checked;
			lpoolingStrategy_0.label = textBox_3.Text;
			lpoolingStrategy_0.FastSession = (FXSession)comboBox_2.SelectedItem;
			lpoolingStrategy_0.FastSessionName = lpoolingStrategy_0.FastSession.SessionName;
			lpoolingStrategy_0.SlowSession1 = (FXSession)comboBox_1.SelectedItem;
			lpoolingStrategy_0.SlowSessionName1 = lpoolingStrategy_0.SlowSession1.SessionName;
			lpoolingStrategy_0.SlowSession2 = (FXSession)comboBox_0.SelectedItem;
			lpoolingStrategy_0.SlowSessionName2 = lpoolingStrategy_0.SlowSession2.SessionName;
			lpoolingStrategy_0.Mapping1 = richTextBox_0.Text.Replace('\n', ';');
			lpoolingStrategy_0.suffix1 = textBox_1.Text;
			lpoolingStrategy_0.Mapping2 = richTextBox_1.Text.Replace('\n', ';');
			lpoolingStrategy_0.suffix2 = textBox_0.Text;
			lpoolingStrategy_0.allowEquityLoss1 = checkBox_8.Checked;
			lpoolingStrategy_0.allowEquityLoss2 = checkBox_9.Checked;
			lpoolingStrategy_0.CreateMappingList(lpoolingStrategy_0.MappingList1, lpoolingStrategy_0.Mapping1);
			lpoolingStrategy_0.CreateMappingList(lpoolingStrategy_0.MappingList2, lpoolingStrategy_0.Mapping2);
			lpoolingStrategy_0.TimeToStartTrade = new TimeSpan(0, dateTimePicker_2.Value.Hour, dateTimePicker_2.Value.Minute, 0);
			lpoolingStrategy_0.TimeToStopTrade = new TimeSpan(0, dateTimePicker_1.Value.Hour, dateTimePicker_1.Value.Minute, 0);
			lpoolingStrategy_0.CloseOnMonday = checkBox_5.Checked;
			lpoolingStrategy_0.CloseOnTuesday = checkBox_4.Checked;
			lpoolingStrategy_0.CloseOnWednesday = checkBox_3.Checked;
			lpoolingStrategy_0.CloseOnThursday = checkBox_2.Checked;
			lpoolingStrategy_0.CloseOnFriday = checkBox_1.Checked;
			lpoolingStrategy_0.CloseOnSaturday = checkBox_0.Checked;
			lpoolingStrategy_0.CloseTime = new TimeSpan(0, dateTimePicker_0.Value.Hour, dateTimePicker_0.Value.Minute, 0);
			lpoolingStrategy_0.PauseBtwOpenLocks = (int)numericUpDown_5.Value;
			lpoolingStrategy_0.PauseBtwCloseLocks = (int)numericUpDown_6.Value;
			lpoolingStrategy_0.MaxLotsTotal = (int)numericUpDown_7.Value;
			lpoolingStrategy_0.MaxOrdersTotal = (int)numericUpDown_8.Value;
			lpoolingStrategy_0.EnableEquityControl = checkBox_7.Checked;
			if (comboBox_3.Text == Class439.smethod_0(-435369017))
			{
				lpoolingStrategy_0.MaxEquityLossPercent = (int)numericUpDown_0.Value;
				lpoolingStrategy_0.MaxEquityLossValue = 0;
			}
			else
			{
				lpoolingStrategy_0.MaxEquityLossValue = (int)numericUpDown_0.Value;
				lpoolingStrategy_0.MaxEquityLossPercent = 0;
			}
			if (!lpoolingStrategy_0.EnableEquityControl)
			{
				lpoolingStrategy_0.InitialEquity1 = 0.0;
				lpoolingStrategy_0.InitialEquity2 = 0.0;
			}
			else if (!bool_0)
			{
				lpoolingStrategy_0.InitialEquity1 = (lpoolingStrategy_0.SlowSession1.QuotesSession as GInterface0).GetEquity();
				lpoolingStrategy_0.InitialEquity2 = (lpoolingStrategy_0.SlowSession2.QuotesSession as GInterface0).GetEquity();
				lpoolingStrategy_0.WriteLog(Class439.smethod_0(-435313817) + lpoolingStrategy_0.SlowSession1.SessionName + Class439.smethod_0(-435313835) + lpoolingStrategy_0.InitialEquity1.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435407005) + lpoolingStrategy_0.SlowSession2.SessionName + Class439.smethod_0(-435313835) + lpoolingStrategy_0.InitialEquity2.ToString(Class439.smethod_0(-435391441)));
			}
			lpoolingStrategy_0.pauseAfterArb1 = (int)numericUpDown_10.Value;
			lpoolingStrategy_0.pauseAfterArb2 = (int)numericUpDown_4.Value;
			lpoolingStrategy_0.OffsetCalcPeriod1 = (int)numericUpDown_11.Value;
			lpoolingStrategy_0.OffsetCalcInterval1 = (int)numericUpDown_3.Value;
			lpoolingStrategy_0.OffsetCalcMinticks1 = (int)numericUpDown_9.Value;
			lpoolingStrategy_0.VerboseOffsetToLog1 = checkBox_10.Checked;
			lpoolingStrategy_0.OffsetCalcPeriod2 = (int)numericUpDown_14.Value;
			lpoolingStrategy_0.OffsetCalcInterval2 = (int)numericUpDown_13.Value;
			lpoolingStrategy_0.OffsetCalcMinticks2 = (int)numericUpDown_12.Value;
			lpoolingStrategy_0.VerboseOffsetToLog2 = checkBox_11.Checked;
			GClass17.smethod_1(button_3);
			button_3.Enabled = false;
		}
		else
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368065)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void checkBox_6_CheckedChanged(object sender, EventArgs e)
	{
		button_3.Enabled = true;
		GClass17.smethod_0(button_3);
	}

	private void dataGridView_4_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (lpoolingStrategy_0 == null || e.ColumnIndex > dataGridViewTextBoxColumn_51.DisplayIndex)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= lpoolingStrategy_0.lstInstruments.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewComboBoxColumn_0.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].Name = dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_38.DisplayIndex)
			{
				double lots = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				lpoolingStrategy_0.lstInstruments[num].Lots1 = lots;
			}
			if (columnIndex == dataGridViewTextBoxColumn_39.DisplayIndex)
			{
				double lots2 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				lpoolingStrategy_0.lstInstruments[num].Lots2 = lots2;
			}
			if (columnIndex == dataGridViewComboBoxColumn_1.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].Digits = int.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_40.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].DiffToOpen = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_2.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].initialSide = dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_41.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].ArbCheckPeriod = int.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_42.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].EntryTrigger = int.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_43.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].MaxEquityLoss = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_44.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].MaxEquityProfit = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_3.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].EquityLossUnits = dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_45.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].MinSpreadSlow1 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_46.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].MinSpreadSlow2 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_47.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].MaxSpreadSlow = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_48.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].MaxSpreadFast = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_52.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].SlowBidOffset1 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_54.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].SlowAskOffset1 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_53.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].SlowBidOffset2 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_55.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].SlowAskOffset2 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_49.DisplayIndex)
			{
				Class472 @class = new Class472();
				@class.string_0 = dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString();
				if (lpoolingStrategy_0.lstInstruments.Exists(@class.method_0))
				{
					dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value = @class.string_0 + Class439.smethod_0(-435368266);
				}
				lpoolingStrategy_0.lstInstruments[num].Comment = ((dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value == null) ? string.Empty : dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_50.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].MinTime = int.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_51.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].MinPips = int.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406247) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void dataGridView_4_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
	{
		DataGridViewComboBoxColumn dataGridViewComboBoxColumn = dataGridViewComboBoxColumn_0;
		if (dataGridView_4.CurrentCellAddress.X == dataGridViewComboBoxColumn.DisplayIndex)
		{
			ComboBox comboBox = (ComboBox)e.Control;
			if (comboBox != null)
			{
				comboBox.DropDownStyle = ComboBoxStyle.DropDown;
			}
		}
	}

	private void dataGridView_4_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (lpoolingStrategy_0 == null)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= lpoolingStrategy_0.lstInstruments.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewCheckBoxColumn_0.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].Enabled = Convert.ToBoolean(dataGridView_4.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].EditedFormattedValue);
			}
			if (columnIndex == dataGridViewCheckBoxColumn_1.DisplayIndex)
			{
				lpoolingStrategy_0.lstInstruments[num].OffsetCalc = Convert.ToBoolean(dataGridView_4.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_1.DisplayIndex].EditedFormattedValue);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406277) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void dataGridView_4_CellValidated(object sender, DataGridViewCellEventArgs e)
	{
		DataGridViewComboBoxColumn dataGridViewComboBoxColumn = dataGridViewComboBoxColumn_0;
		_ = e.ColumnIndex;
		_ = dataGridViewComboBoxColumn.DisplayIndex;
	}

	private void dataGridView_4_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
	{
		DataGridViewComboBoxColumn dataGridViewComboBoxColumn = dataGridViewComboBoxColumn_0;
		if (e.ColumnIndex == dataGridViewComboBoxColumn.DisplayIndex && !dataGridViewComboBoxColumn.Items.Contains(e.FormattedValue))
		{
			dataGridViewComboBoxColumn.Items.Add(e.FormattedValue);
		}
	}

	private void toolStripMenuItem_5_Click(object sender, EventArgs e)
	{
		int index = dataGridView_4.SelectedRows[0].Index;
		if (index < lpoolingStrategy_0.lstInstruments.Count && index >= 0)
		{
			lpoolingStrategy_0.lstInstruments[index].lstArbEntries1.Clear();
			lpoolingStrategy_0.lstInstruments[index].lstArbEntries2.Clear();
		}
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (lpoolingStrategy_0.status == StrategyStatus.Running && textBox_3.Enabled)
		{
			tabPage_1.smethod_0(bool_0: false);
		}
		if (lpoolingStrategy_0.status == StrategyStatus.Stopped && !textBox_3.Enabled)
		{
			tabPage_1.smethod_0(bool_0: true);
		}
		string text = ((lpoolingStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
		if (button_2.Text != text)
		{
			button_2.Text = text;
		}
		for (int i = 0; i < lpoolingStrategy_0.lstInstruments.Count; i++)
		{
			try
			{
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_56.Index].Value = lpoolingStrategy_0.lstInstruments[i].GetCounterString(1);
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_57.Index].Value = lpoolingStrategy_0.lstInstruments[i].GetCounterString(2);
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_58.Index].Value = lpoolingStrategy_0.lstInstruments[i].CurrSpreadSlow1.ToString(Class439.smethod_0(-435409158));
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_59.Index].Value = lpoolingStrategy_0.lstInstruments[i].CurrSpreadSlow2.ToString(Class439.smethod_0(-435409158));
				dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_60.Index].Value = lpoolingStrategy_0.lstInstruments[i].CurrSpreadFast.ToString(Class439.smethod_0(-435409158));
				object value = dataGridView_4.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value;
				if (value.ToString() == Class439.smethod_0(-435404838) && !lpoolingStrategy_0.lstInstruments[i].Enabled)
				{
					dataGridView_4.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value = Class439.smethod_0(-435404847);
				}
				else if (value.ToString() == Class439.smethod_0(-435404847) && lpoolingStrategy_0.lstInstruments[i].Enabled)
				{
					dataGridView_4.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value = Class439.smethod_0(-435404838);
				}
				if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_52.Index].Value.ToString() != lpoolingStrategy_0.lstInstruments[i].SlowBidOffset1.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_52.Index].Value = lpoolingStrategy_0.lstInstruments[i].SlowBidOffset1.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_53.Index].Value.ToString() != lpoolingStrategy_0.lstInstruments[i].SlowBidOffset2.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_53.Index].Value = lpoolingStrategy_0.lstInstruments[i].SlowBidOffset2.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_54.Index].Value.ToString() != lpoolingStrategy_0.lstInstruments[i].SlowAskOffset1.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_54.Index].Value = lpoolingStrategy_0.lstInstruments[i].SlowAskOffset1.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_55.Index].Value.ToString() != lpoolingStrategy_0.lstInstruments[i].SlowAskOffset2.ToString(Class439.smethod_0(-435409158)))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_55.Index].Value = lpoolingStrategy_0.lstInstruments[i].SlowAskOffset2.ToString(Class439.smethod_0(-435409158));
				}
			}
			catch (Exception)
			{
			}
		}
		method_2();
		method_4(1);
		method_4(2);
		lpoolingStrategy_0.NewOrder = false;
		GClass30.smethod_11(listBox_0, lpoolingStrategy_0.ActivityLog);
	}

	private void method_2()
	{
		try
		{
			for (int i = 0; i < lpoolingStrategy_0.lstInstruments.Count; i++)
			{
				Color color_ = dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_47.DisplayIndex].Style.BackColor;
				Color color_2 = dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_48.DisplayIndex].Style.BackColor;
				Color color_3 = dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Style.BackColor;
				Color color_4 = dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Style.BackColor;
				Color color_5 = ((dataGridView_4.SelectedRows[0].Index == i) ? SystemColors.Highlight : Color.White);
				if (method_3(lpoolingStrategy_0.lstInstruments[i], color_5, ref color_, ref color_2, ref color_3, ref color_4))
				{
					if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_47.DisplayIndex].Style.BackColor != color_)
					{
						dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_47.DisplayIndex].Style.BackColor = color_;
						dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_47.DisplayIndex].Style.SelectionBackColor = color_;
					}
					if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_48.DisplayIndex].Style.BackColor != color_2)
					{
						dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_48.DisplayIndex].Style.BackColor = color_2;
						dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_48.DisplayIndex].Style.SelectionBackColor = color_2;
					}
					if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Style.BackColor != color_3)
					{
						dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Style.BackColor = color_3;
						dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Style.SelectionBackColor = color_3;
					}
					if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Style.BackColor != color_4)
					{
						dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Style.BackColor = color_4;
						dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Style.SelectionBackColor = color_4;
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private bool method_3(TLPoolingInstrument tlpoolingInstrument_0, Color color_0, ref Color color_1, ref Color color_2, ref Color color_3, ref Color color_4)
	{
		bool result = false;
		if (tlpoolingInstrument_0.MaxSpreadSlow != -1.0 && tlpoolingInstrument_0.CurrSpreadSlow1 > tlpoolingInstrument_0.MaxSpreadSlow && color_1 != Color.Red)
		{
			color_1 = Color.Red;
			result = true;
		}
		else if (tlpoolingInstrument_0.MaxSpreadSlow != -1.0 && tlpoolingInstrument_0.CurrSpreadSlow2 > tlpoolingInstrument_0.MaxSpreadSlow && color_1 != Color.Red)
		{
			color_1 = Color.Red;
			result = true;
		}
		else if (tlpoolingInstrument_0.CurrSpreadSlow1 <= tlpoolingInstrument_0.MaxSpreadSlow && tlpoolingInstrument_0.CurrSpreadSlow2 <= tlpoolingInstrument_0.MaxSpreadSlow && color_1 != color_0)
		{
			color_1 = color_0;
			result = true;
		}
		if (tlpoolingInstrument_0.CurrSpreadFast > tlpoolingInstrument_0.MaxSpreadFast && color_2 != Color.Red)
		{
			color_2 = Color.Red;
			result = true;
		}
		else if (tlpoolingInstrument_0.CurrSpreadFast <= tlpoolingInstrument_0.MaxSpreadFast && color_2 != color_0)
		{
			color_2 = color_0;
			result = true;
		}
		if ((tlpoolingInstrument_0.ProcessingOrder1 || tlpoolingInstrument_0.tempId1 != string.Empty) && color_3 != Color.LightYellow)
		{
			color_3 = Color.LightYellow;
			result = true;
		}
		else if (!tlpoolingInstrument_0.ProcessingOrder1 && tlpoolingInstrument_0.tempId1 == string.Empty && color_3 != color_0)
		{
			color_3 = color_0;
			result = true;
		}
		if ((tlpoolingInstrument_0.ProcessingOrder2 || tlpoolingInstrument_0.tempId2 != string.Empty) && color_4 != Color.LightYellow)
		{
			color_4 = Color.LightYellow;
			result = true;
		}
		else if (!tlpoolingInstrument_0.ProcessingOrder2 && tlpoolingInstrument_0.tempId2 == string.Empty && color_4 != color_0)
		{
			color_4 = color_0;
			result = true;
		}
		return result;
	}

	private bool method_4(int int_0)
	{
		Class476 @class = new Class476();
		DataGridView dataGridView = null;
		DataGridView dataGridView2 = null;
		@class.list_0 = null;
		List<FXOrder> list = null;
		DataGridViewTextBoxColumn dataGridViewTextBoxColumn = null;
		DataGridViewTextBoxColumn dataGridViewTextBoxColumn2 = null;
		bool flag = false;
		FXSession fXSession;
		if (int_0 == 1)
		{
			dataGridView = dataGridView_2;
			dataGridView2 = dataGridView_1;
			@class.list_0 = lpoolingStrategy_0.lstOpenedOrders1;
			list = lpoolingStrategy_0.lstHistoryOrders1;
			dataGridViewTextBoxColumn = dataGridViewTextBoxColumn_27;
			dataGridViewTextBoxColumn2 = dataGridViewTextBoxColumn_28;
			fXSession = lpoolingStrategy_0.SlowSession1;
			flag = lpoolingStrategy_0.allowEquityLoss1;
		}
		else
		{
			dataGridView = dataGridView_3;
			dataGridView2 = dataGridView_0;
			@class.list_0 = lpoolingStrategy_0.lstOpenedOrders2;
			list = lpoolingStrategy_0.lstHistoryOrders2;
			dataGridViewTextBoxColumn = dataGridViewTextBoxColumn_36;
			dataGridViewTextBoxColumn2 = dataGridViewTextBoxColumn_37;
			fXSession = lpoolingStrategy_0.SlowSession2;
			flag = lpoolingStrategy_0.allowEquityLoss2;
		}
		if (lpoolingStrategy_0 != null && fXSession != null)
		{
			try
			{
				if (dataGridView.RowCount != @class.list_0.Count || dataGridView2.RowCount != list.Count || lpoolingStrategy_0.NewOrder)
				{
					dataGridView.RowCount = 0;
					try
					{
						for (int i = 0; i < @class.list_0.Count; i++)
						{
							FXOrder fXOrder = @class.list_0[i];
							DataGridViewRowCollection rows = dataGridView.Rows;
							object[] values = fXOrder.smethod_1();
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
							object[] values = list[list.Count - num2].smethod_4();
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
						TLPoolingInstrument tLPoolingInstrument = lpoolingStrategy_0.lstInstruments.FirstOrDefault(@class.method_0);
						@class.list_0[@class.int_0].smethod_5(fXSession, 1.0);
						double num3 = @class.list_0[@class.int_0].Profit + @class.list_0[@class.int_0].Comission;
						if (num3.ToString(Class439.smethod_0(-435391441)) != dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn.DisplayIndex].Value.ToString())
						{
							dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn.DisplayIndex].Value = num3.ToString(Class439.smethod_0(-435391441));
						}
						if (flag)
						{
							double num4 = ((int_0 == 1) ? tLPoolingInstrument.OpenEquity1 : tLPoolingInstrument.OpenEquity2);
							double num5 = ((tLPoolingInstrument.EquityLossUnits == Class439.smethod_0(-435333279)) ? (tLPoolingInstrument.MaxEquityLoss * num4 / 100.0) : tLPoolingInstrument.MaxEquityLoss) + num3;
							if (num5.ToString(Class439.smethod_0(-435391441)) != dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn2.DisplayIndex].Value.ToString())
							{
								dataGridView.Rows[@class.int_0].Cells[dataGridViewTextBoxColumn2.DisplayIndex].Value = num5.ToString(Class439.smethod_0(-435391441));
							}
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

	private void toolStripMenuItem_6_Click(object sender, EventArgs e)
	{
		TLPoolingInstrument tLPoolingInstrument = new TLPoolingInstrument();
		DataGridViewRowCollection rows = dataGridView_4.Rows;
		object[] values = tLPoolingInstrument.SplitInfo();
		rows.Add(values);
		lpoolingStrategy_0.lstInstruments.Add(tLPoolingInstrument);
	}

	private void toolStripMenuItem_7_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368228)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		try
		{
			if (dataGridView_4.SelectedRows.Count != 0)
			{
				int index = dataGridView_4.SelectedRows[0].Index;
				dataGridView_4.Rows.RemoveAt(index);
				lpoolingStrategy_0.lstInstruments.RemoveAt(index);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368278)) + Class439.smethod_0(-435368288) + gclass57_0.method_3(Class439.smethod_0(-435357058)) + Class439.smethod_0(-435368263) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void toolStripMenuItem_9_Click(object sender, EventArgs e)
	{
		Class475 @class = new Class475();
		@class.gform41_0 = this;
		if (!lpoolingStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (lpoolingStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (dataGridView_4.SelectedRows.Count != 0)
		{
			_ = dataGridView_4.SelectedRows[0].Index;
			@class.int_0 = dataGridView_4.CurrentCell.RowIndex;
			if (@class.int_0 < lpoolingStrategy_0.lstInstruments.Count && @class.int_0 >= 0)
			{
				Task.Run((Action)@class.method_0);
			}
		}
	}

	private void toolStripMenuItem_10_Click(object sender, EventArgs e)
	{
		Class473 @class = new Class473();
		@class.gform41_0 = this;
		if (!lpoolingStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (lpoolingStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			if (dataGridView_4.SelectedRows.Count == 0)
			{
				return;
			}
			_ = dataGridView_4.SelectedRows[0].Index;
			@class.int_0 = dataGridView_4.CurrentCell.RowIndex;
			if (@class.int_0 < lpoolingStrategy_0.lstInstruments.Count && @class.int_0 >= 0)
			{
				TLPoolingInstrument tLPoolingInstrument = lpoolingStrategy_0.lstInstruments[@class.int_0];
				if (!tLPoolingInstrument.ProcessingOrder1 && !tLPoolingInstrument.ProcessingOrder2)
				{
					lpoolingStrategy_0.WriteLog(Class439.smethod_0(-435368414) + tLPoolingInstrument.Name + Class439.smethod_0(-435371746));
					lpoolingStrategy_0.lstInstruments[@class.int_0].CloseAll = true;
					new Thread(@class.method_0).Start();
				}
			}
		}
	}

	private void toolStripMenuItem_12_Click(object sender, EventArgs e)
	{
	}

	private void toolStripMenuItem_14_Click(object sender, EventArgs e)
	{
		string value = ((sender == toolStripMenuItem_13) ? Class439.smethod_0(-435404838) : Class439.smethod_0(-435404847));
		for (int i = 0; i < lpoolingStrategy_0.lstInstruments.Count; i++)
		{
			dataGridView_4.Rows[i].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].Value = value;
			lpoolingStrategy_0.lstInstruments[i].Enabled = sender == toolStripMenuItem_13;
		}
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		if (lpoolingStrategy_0.status == StrategyStatus.Running)
		{
			lpoolingStrategy_0.stop();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
			button_1.Enabled = false;
			toolStripMenuItem_10.Enabled = false;
			toolStripMenuItem_9.Enabled = false;
			toolStripMenuItem_11.Enabled = false;
			button_0.Enabled = true;
			tabPage_1.smethod_0(bool_0: true);
		}
		else if (lpoolingStrategy_0.status == StrategyStatus.Stopped && (!button_3.Enabled || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368374)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes))
		{
			lpoolingStrategy_0.start();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369043));
			button_0.Enabled = false;
			button_1.Enabled = true;
			toolStripMenuItem_10.Enabled = true;
			toolStripMenuItem_9.Enabled = true;
			toolStripMenuItem_11.Enabled = true;
			tabPage_1.smethod_0(bool_0: false);
		}
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368436)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			if (lpoolingStrategy_0.status != 0)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				lpoolingStrategy_0.CloseAllPositions();
			}
		}
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368422)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			lpoolingStrategy_0.WriteLog(Class439.smethod_0(-435368432));
			lpoolingStrategy_0.lstOpenedOrders1.Clear();
			lpoolingStrategy_0.lstOpenedOrders2.Clear();
			lpoolingStrategy_0.NewOrder = true;
		}
	}

	private void toolStripMenuItem_3_Click(object sender, EventArgs e)
	{
		ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
		List<FXOrder> list = null;
		int index = 0;
		DataGridView dataGridView = null;
		if (toolStripMenuItem == null || !(toolStripMenuItem.Owner is ContextMenuStrip { SourceControl: var sourceControl }))
		{
			return;
		}
		if (sourceControl == dataGridView_2)
		{
			if (dataGridView_2.SelectedRows.Count == 0)
			{
				return;
			}
			index = dataGridView_2.SelectedRows[0].Index;
			list = lpoolingStrategy_0.lstOpenedOrders1;
			dataGridView = dataGridView_2;
		}
		if (sourceControl == dataGridView_3)
		{
			if (dataGridView_3.SelectedRows.Count == 0)
			{
				return;
			}
			index = dataGridView_3.SelectedRows[0].Index;
			list = lpoolingStrategy_0.lstOpenedOrders2;
			dataGridView = dataGridView_3;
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

	private void method_5()
	{
		icontainer_0 = new Container();
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm41));
		textBox_0 = new TextBox();
		comboBox_0 = new ComboBox();
		label_0 = new Label();
		label_1 = new Label();
		groupBox_0 = new GroupBox();
		textBox_1 = new TextBox();
		richTextBox_0 = new RichTextBox();
		groupBox_1 = new GroupBox();
		groupBox_9 = new GroupBox();
		checkBox_10 = new CheckBox();
		numericUpDown_9 = new NumericUpDown();
		numericUpDown_3 = new NumericUpDown();
		label_29 = new Label();
		label_30 = new Label();
		numericUpDown_11 = new NumericUpDown();
		label_31 = new Label();
		label_32 = new Label();
		label_33 = new Label();
		label_20 = new Label();
		numericUpDown_10 = new NumericUpDown();
		label_17 = new Label();
		label_16 = new Label();
		numericUpDown_1 = new NumericUpDown();
		label_15 = new Label();
		checkBox_8 = new CheckBox();
		comboBox_1 = new ComboBox();
		label_2 = new Label();
		label_3 = new Label();
		label_4 = new Label();
		tabPage_0 = new TabPage();
		listBox_0 = new ListBox();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		toolStripMenuItem_2 = new ToolStripMenuItem();
		splitter_0 = new Splitter();
		panel_0 = new Panel();
		textBox_2 = new TextBox();
		label_5 = new Label();
		groupBox_2 = new GroupBox();
		richTextBox_1 = new RichTextBox();
		webBrowser_0 = new WebBrowser();
		groupBox_3 = new GroupBox();
		groupBox_10 = new GroupBox();
		checkBox_11 = new CheckBox();
		numericUpDown_12 = new NumericUpDown();
		label_34 = new Label();
		numericUpDown_13 = new NumericUpDown();
		label_35 = new Label();
		numericUpDown_14 = new NumericUpDown();
		label_36 = new Label();
		label_37 = new Label();
		label_38 = new Label();
		label_21 = new Label();
		numericUpDown_4 = new NumericUpDown();
		label_22 = new Label();
		label_18 = new Label();
		numericUpDown_2 = new NumericUpDown();
		label_19 = new Label();
		checkBox_9 = new CheckBox();
		tabPage_1 = new TabPage();
		groupBox_4 = new GroupBox();
		groupBox_8 = new GroupBox();
		label_23 = new Label();
		numericUpDown_5 = new NumericUpDown();
		label_24 = new Label();
		numericUpDown_6 = new NumericUpDown();
		label_25 = new Label();
		label_26 = new Label();
		groupBox_7 = new GroupBox();
		checkBox_7 = new CheckBox();
		comboBox_3 = new ComboBox();
		label_14 = new Label();
		numericUpDown_0 = new NumericUpDown();
		groupBox_5 = new GroupBox();
		dateTimePicker_0 = new DateTimePicker();
		label_6 = new Label();
		checkBox_0 = new CheckBox();
		checkBox_1 = new CheckBox();
		checkBox_2 = new CheckBox();
		checkBox_3 = new CheckBox();
		checkBox_4 = new CheckBox();
		checkBox_5 = new CheckBox();
		textBox_3 = new TextBox();
		label_7 = new Label();
		comboBox_2 = new ComboBox();
		label_8 = new Label();
		groupBox_6 = new GroupBox();
		numericUpDown_7 = new NumericUpDown();
		label_27 = new Label();
		numericUpDown_8 = new NumericUpDown();
		label_28 = new Label();
		dateTimePicker_1 = new DateTimePicker();
		dateTimePicker_2 = new DateTimePicker();
		label_9 = new Label();
		tabPage_2 = new TabPage();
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
		splitter_1 = new Splitter();
		dataGridView_1 = new DataGridView();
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
		panel_1 = new Panel();
		label_10 = new Label();
		label_11 = new Label();
		contextMenuStrip_1 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_3 = new ToolStripMenuItem();
		splitter_2 = new Splitter();
		dataGridView_2 = new DataGridView();
		dataGridViewTextBoxColumn_20 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_21 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_22 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_23 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_24 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_25 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_26 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_27 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_28 = new DataGridViewTextBoxColumn();
		panel_2 = new Panel();
		label_12 = new Label();
		label_13 = new Label();
		contextMenuStrip_2 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_4 = new ToolStripMenuItem();
		toolStripMenuItem_5 = new ToolStripMenuItem();
		toolStripMenuItem_6 = new ToolStripMenuItem();
		toolStripMenuItem_7 = new ToolStripMenuItem();
		toolStripMenuItem_8 = new ToolStripMenuItem();
		toolStripMenuItem_9 = new ToolStripMenuItem();
		toolStripMenuItem_10 = new ToolStripMenuItem();
		toolStripMenuItem_11 = new ToolStripMenuItem();
		toolStripMenuItem_12 = new ToolStripMenuItem();
		toolStripMenuItem_13 = new ToolStripMenuItem();
		toolStripMenuItem_14 = new ToolStripMenuItem();
		tabControl_0 = new TabControl();
		tabPage_3 = new TabPage();
		panel_3 = new Panel();
		splitter_3 = new Splitter();
		splitter_4 = new Splitter();
		panel_4 = new Panel();
		tabControl_1 = new TabControl();
		tabPage_4 = new TabPage();
		panel_5 = new Panel();
		dataGridView_3 = new DataGridView();
		dataGridViewTextBoxColumn_29 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_30 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_31 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_32 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_33 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_34 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_35 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_36 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_37 = new DataGridViewTextBoxColumn();
		dataGridView_4 = new DataGridView();
		dataGridViewCheckBoxColumn_0 = new DataGridViewCheckBoxColumn();
		dataGridViewComboBoxColumn_0 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_38 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_39 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_1 = new DataGridViewComboBoxColumn();
		dataGridViewComboBoxColumn_2 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_40 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_41 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_42 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_43 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_44 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_3 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_45 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_46 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_47 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_48 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_49 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_50 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_51 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_52 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_53 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_54 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_55 = new DataGridViewTextBoxColumn();
		dataGridViewCheckBoxColumn_1 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_56 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_57 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_58 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_59 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_60 = new DataGridViewTextBoxColumn();
		timer_0 = new System.Windows.Forms.Timer(icontainer_0);
		panel_6 = new Panel();
		checkBox_6 = new CheckBox();
		button_0 = new Button();
		button_1 = new Button();
		button_2 = new Button();
		imageList_0 = new ImageList(icontainer_0);
		button_3 = new Button();
		groupBox_0.SuspendLayout();
		groupBox_1.SuspendLayout();
		groupBox_9.SuspendLayout();
		((ISupportInitialize)numericUpDown_9).BeginInit();
		((ISupportInitialize)numericUpDown_3).BeginInit();
		((ISupportInitialize)numericUpDown_11).BeginInit();
		((ISupportInitialize)numericUpDown_10).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		tabPage_0.SuspendLayout();
		contextMenuStrip_0.SuspendLayout();
		panel_0.SuspendLayout();
		groupBox_2.SuspendLayout();
		groupBox_3.SuspendLayout();
		groupBox_10.SuspendLayout();
		((ISupportInitialize)numericUpDown_12).BeginInit();
		((ISupportInitialize)numericUpDown_13).BeginInit();
		((ISupportInitialize)numericUpDown_14).BeginInit();
		((ISupportInitialize)numericUpDown_4).BeginInit();
		((ISupportInitialize)numericUpDown_2).BeginInit();
		tabPage_1.SuspendLayout();
		groupBox_4.SuspendLayout();
		groupBox_8.SuspendLayout();
		((ISupportInitialize)numericUpDown_5).BeginInit();
		((ISupportInitialize)numericUpDown_6).BeginInit();
		groupBox_7.SuspendLayout();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		groupBox_5.SuspendLayout();
		groupBox_6.SuspendLayout();
		((ISupportInitialize)numericUpDown_7).BeginInit();
		((ISupportInitialize)numericUpDown_8).BeginInit();
		tabPage_2.SuspendLayout();
		((ISupportInitialize)dataGridView_0).BeginInit();
		((ISupportInitialize)dataGridView_1).BeginInit();
		panel_1.SuspendLayout();
		contextMenuStrip_1.SuspendLayout();
		((ISupportInitialize)dataGridView_2).BeginInit();
		panel_2.SuspendLayout();
		contextMenuStrip_2.SuspendLayout();
		tabControl_0.SuspendLayout();
		tabPage_3.SuspendLayout();
		panel_3.SuspendLayout();
		panel_4.SuspendLayout();
		tabControl_1.SuspendLayout();
		tabPage_4.SuspendLayout();
		panel_5.SuspendLayout();
		((ISupportInitialize)dataGridView_3).BeginInit();
		((ISupportInitialize)dataGridView_4).BeginInit();
		panel_6.SuspendLayout();
		SuspendLayout();
		textBox_0.Location = new Point(41, 33);
		textBox_0.Name = Class439.smethod_0(-435346288);
		textBox_0.Size = new Size(60, 20);
		textBox_0.TabIndex = 13;
		textBox_0.TextChanged += checkBox_6_CheckedChanged;
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Location = new Point(102, 15);
		comboBox_0.Name = Class439.smethod_0(-435345714);
		comboBox_0.Size = new Size(328, 21);
		comboBox_0.TabIndex = 143;
		comboBox_0.SelectedIndexChanged += checkBox_6_CheckedChanged;
		label_0.AutoSize = true;
		label_0.Location = new Point(17, 19);
		label_0.Name = Class439.smethod_0(-435345706);
		label_0.Size = new Size(77, 13);
		label_0.TabIndex = 142;
		label_0.Text = Class439.smethod_0(-435345742);
		label_1.AutoSize = true;
		label_1.Location = new Point(6, 36);
		label_1.Name = Class439.smethod_0(-435345197);
		label_1.Size = new Size(33, 13);
		label_1.TabIndex = 12;
		label_1.Text = Class439.smethod_0(-435346320);
		groupBox_0.Controls.Add(textBox_1);
		groupBox_0.Controls.Add(label_1);
		groupBox_0.Controls.Add(richTextBox_0);
		groupBox_0.Location = new Point(11, 45);
		groupBox_0.Name = Class439.smethod_0(-435345159);
		groupBox_0.Size = new Size(207, 314);
		groupBox_0.TabIndex = 144;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435346298);
		textBox_1.Location = new Point(41, 33);
		textBox_1.Name = Class439.smethod_0(-435345216);
		textBox_1.Size = new Size(60, 20);
		textBox_1.TabIndex = 13;
		textBox_1.TextChanged += checkBox_6_CheckedChanged;
		richTextBox_0.Location = new Point(6, 68);
		richTextBox_0.Name = Class439.smethod_0(-435345248);
		richTextBox_0.Size = new Size(191, 240);
		richTextBox_0.TabIndex = 11;
		richTextBox_0.Text = string.Empty;
		richTextBox_0.TextChanged += checkBox_6_CheckedChanged;
		groupBox_1.Controls.Add(groupBox_9);
		groupBox_1.Controls.Add(label_20);
		groupBox_1.Controls.Add(numericUpDown_10);
		groupBox_1.Controls.Add(label_17);
		groupBox_1.Controls.Add(label_16);
		groupBox_1.Controls.Add(numericUpDown_1);
		groupBox_1.Controls.Add(label_15);
		groupBox_1.Controls.Add(checkBox_8);
		groupBox_1.Controls.Add(groupBox_0);
		groupBox_1.Controls.Add(comboBox_1);
		groupBox_1.Controls.Add(label_2);
		groupBox_1.Location = new Point(15, 68);
		groupBox_1.Name = Class439.smethod_0(-435345920);
		groupBox_1.Size = new Size(435, 368);
		groupBox_1.TabIndex = 144;
		groupBox_1.TabStop = false;
		groupBox_1.Text = Class439.smethod_0(-435345902);
		groupBox_9.Controls.Add(checkBox_10);
		groupBox_9.Controls.Add(numericUpDown_9);
		groupBox_9.Controls.Add(numericUpDown_3);
		groupBox_9.Controls.Add(label_29);
		groupBox_9.Controls.Add(label_30);
		groupBox_9.Controls.Add(numericUpDown_11);
		groupBox_9.Controls.Add(label_31);
		groupBox_9.Controls.Add(label_32);
		groupBox_9.Controls.Add(label_33);
		groupBox_9.Location = new Point(224, 147);
		groupBox_9.Name = Class439.smethod_0(-435345381);
		groupBox_9.Size = new Size(198, 114);
		groupBox_9.TabIndex = 152;
		groupBox_9.TabStop = false;
		groupBox_9.Text = Class439.smethod_0(-435344409);
		checkBox_10.AutoSize = true;
		checkBox_10.Location = new Point(11, 91);
		checkBox_10.Name = Class439.smethod_0(-435344423);
		checkBox_10.Size = new Size(114, 17);
		checkBox_10.TabIndex = 18;
		checkBox_10.Text = Class439.smethod_0(-435345409);
		checkBox_10.UseVisualStyleBackColor = true;
		checkBox_10.CheckedChanged += checkBox_6_CheckedChanged;
		numericUpDown_9.Location = new Point(96, 67);
		numericUpDown_9.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_9.Name = Class439.smethod_0(-435344475);
		numericUpDown_9.Size = new Size(44, 20);
		numericUpDown_9.TabIndex = 8;
		numericUpDown_9.ValueChanged += checkBox_6_CheckedChanged;
		numericUpDown_3.Location = new Point(96, 43);
		numericUpDown_3.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_3.Name = Class439.smethod_0(-435344494);
		numericUpDown_3.Size = new Size(44, 20);
		numericUpDown_3.TabIndex = 150;
		numericUpDown_3.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_29.AutoSize = true;
		label_29.Location = new Point(146, 45);
		label_29.Name = Class439.smethod_0(-435411506);
		label_29.Size = new Size(47, 13);
		label_29.TabIndex = 7;
		label_29.Text = Class439.smethod_0(-435345486);
		label_30.AutoSize = true;
		label_30.Location = new Point(148, 24);
		label_30.Name = Class439.smethod_0(-435344518);
		label_30.Size = new Size(43, 13);
		label_30.TabIndex = 5;
		label_30.Text = Class439.smethod_0(-435345542);
		numericUpDown_11.Location = new Point(96, 20);
		numericUpDown_11.Name = Class439.smethod_0(-435344568);
		numericUpDown_11.Size = new Size(44, 20);
		numericUpDown_11.TabIndex = 4;
		numericUpDown_11.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		numericUpDown_11.ValueChanged += checkBox_6_CheckedChanged;
		label_31.AutoSize = true;
		label_31.Location = new Point(6, 69);
		label_31.Name = Class439.smethod_0(-435344558);
		label_31.Size = new Size(87, 13);
		label_31.TabIndex = 3;
		label_31.Text = Class439.smethod_0(-435345625);
		label_32.AutoSize = true;
		label_32.Location = new Point(48, 46);
		label_32.Name = Class439.smethod_0(-435344581);
		label_32.Size = new Size(42, 13);
		label_32.TabIndex = 2;
		label_32.Text = Class439.smethod_0(-435345635);
		label_33.AutoSize = true;
		label_33.Location = new Point(53, 22);
		label_33.Name = Class439.smethod_0(-435344626);
		label_33.Size = new Size(37, 13);
		label_33.TabIndex = 1;
		label_33.Text = Class439.smethod_0(-435345667);
		label_20.AutoSize = true;
		label_20.Location = new Point(357, 113);
		label_20.Name = Class439.smethod_0(-435344500);
		label_20.Size = new Size(47, 13);
		label_20.TabIndex = 151;
		label_20.Text = Class439.smethod_0(-435345486);
		numericUpDown_10.Location = new Point(305, 111);
		numericUpDown_10.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_10.Name = Class439.smethod_0(-435313885);
		numericUpDown_10.Size = new Size(44, 20);
		numericUpDown_10.TabIndex = 6;
		numericUpDown_10.Value = new decimal(new int[4] { 120, 0, 0, 0 });
		numericUpDown_10.ValueChanged += checkBox_6_CheckedChanged;
		label_17.AutoSize = true;
		label_17.Location = new Point(223, 113);
		label_17.Name = Class439.smethod_0(-435313910);
		label_17.Size = new Size(79, 13);
		label_17.TabIndex = 149;
		label_17.Text = Class439.smethod_0(-435313902);
		label_16.AutoSize = true;
		label_16.Location = new Point(413, 85);
		label_16.Name = Class439.smethod_0(-435344955);
		label_16.Size = new Size(20, 13);
		label_16.TabIndex = 148;
		label_16.Text = Class439.smethod_0(-435346665);
		numericUpDown_1.Location = new Point(353, 82);
		numericUpDown_1.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435344938);
		numericUpDown_1.Size = new Size(56, 20);
		numericUpDown_1.TabIndex = 147;
		numericUpDown_1.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		numericUpDown_1.ValueChanged += checkBox_6_CheckedChanged;
		label_15.AutoSize = true;
		label_15.Location = new Point(219, 85);
		label_15.Name = Class439.smethod_0(-435313948);
		label_15.Size = new Size(134, 13);
		label_15.TabIndex = 146;
		label_15.Text = Class439.smethod_0(-435313960);
		checkBox_8.AutoSize = true;
		checkBox_8.Location = new Point(222, 53);
		checkBox_8.Name = Class439.smethod_0(-435313985);
		checkBox_8.Size = new Size(103, 17);
		checkBox_8.TabIndex = 145;
		checkBox_8.Text = Class439.smethod_0(-435314044);
		checkBox_8.UseVisualStyleBackColor = true;
		checkBox_8.CheckedChanged += checkBox_6_CheckedChanged;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Location = new Point(103, 18);
		comboBox_1.Name = Class439.smethod_0(-435345232);
		comboBox_1.Size = new Size(313, 21);
		comboBox_1.TabIndex = 143;
		comboBox_1.SelectedIndexChanged += checkBox_6_CheckedChanged;
		label_2.AutoSize = true;
		label_2.Location = new Point(15, 21);
		label_2.Name = Class439.smethod_0(-435345256);
		label_2.Size = new Size(77, 13);
		label_2.TabIndex = 142;
		label_2.Text = Class439.smethod_0(-435345308);
		label_3.AutoSize = true;
		label_3.Location = new Point(6, 36);
		label_3.Name = Class439.smethod_0(-435346333);
		label_3.Size = new Size(33, 13);
		label_3.TabIndex = 12;
		label_3.Text = Class439.smethod_0(-435346320);
		label_4.AutoSize = true;
		label_4.Location = new Point(189, 22);
		label_4.Name = Class439.smethod_0(-435350665);
		label_4.Size = new Size(92, 13);
		label_4.TabIndex = 52;
		label_4.Text = Class439.smethod_0(-435350691);
		tabPage_0.Controls.Add(listBox_0);
		tabPage_0.Controls.Add(splitter_0);
		tabPage_0.Controls.Add(panel_0);
		tabPage_0.Location = new Point(4, 22);
		tabPage_0.Name = Class439.smethod_0(-435347365);
		tabPage_0.Padding = new Padding(3);
		tabPage_0.Size = new Size(1394, 706);
		tabPage_0.TabIndex = 3;
		tabPage_0.Text = Class439.smethod_0(-435347372);
		tabPage_0.UseVisualStyleBackColor = true;
		listBox_0.ContextMenuStrip = contextMenuStrip_0;
		listBox_0.Dock = DockStyle.Fill;
		listBox_0.FormattingEnabled = true;
		listBox_0.Location = new Point(3, 3);
		listBox_0.Name = Class439.smethod_0(-435347421);
		listBox_0.SelectionMode = SelectionMode.MultiExtended;
		listBox_0.Size = new Size(1388, 667);
		listBox_0.TabIndex = 5;
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[3] { toolStripMenuItem_0, toolStripMenuItem_1, toolStripMenuItem_2 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435347396);
		contextMenuStrip_0.Size = new Size(170, 70);
		toolStripMenuItem_0.Name = Class439.smethod_0(-435347452);
		toolStripMenuItem_0.Size = new Size(169, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435346440);
		toolStripMenuItem_1.Name = Class439.smethod_0(-435346496);
		toolStripMenuItem_1.Size = new Size(169, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435346502);
		toolStripMenuItem_2.Name = Class439.smethod_0(-435346547);
		toolStripMenuItem_2.Size = new Size(169, 22);
		toolStripMenuItem_2.Text = Class439.smethod_0(-435346591);
		splitter_0.Dock = DockStyle.Bottom;
		splitter_0.Location = new Point(3, 670);
		splitter_0.Name = Class439.smethod_0(-435346614);
		splitter_0.Size = new Size(1388, 3);
		splitter_0.TabIndex = 1;
		splitter_0.TabStop = false;
		panel_0.Controls.Add(textBox_2);
		panel_0.Controls.Add(label_5);
		panel_0.Dock = DockStyle.Bottom;
		panel_0.Location = new Point(3, 673);
		panel_0.Name = Class439.smethod_0(-435362801);
		panel_0.Size = new Size(1388, 30);
		panel_0.TabIndex = 0;
		textBox_2.Location = new Point(60, 5);
		textBox_2.Name = Class439.smethod_0(-435346598);
		textBox_2.Size = new Size(965, 20);
		textBox_2.TabIndex = 1;
		label_5.AutoSize = true;
		label_5.Location = new Point(10, 9);
		label_5.Name = Class439.smethod_0(-435346603);
		label_5.Size = new Size(41, 13);
		label_5.TabIndex = 0;
		label_5.Text = Class439.smethod_0(-435346651);
		groupBox_2.Controls.Add(textBox_0);
		groupBox_2.Controls.Add(label_3);
		groupBox_2.Controls.Add(richTextBox_1);
		groupBox_2.Location = new Point(20, 48);
		groupBox_2.Name = Class439.smethod_0(-435346241);
		groupBox_2.Size = new Size(202, 313);
		groupBox_2.TabIndex = 145;
		groupBox_2.TabStop = false;
		groupBox_2.Text = Class439.smethod_0(-435346298);
		richTextBox_1.Location = new Point(6, 68);
		richTextBox_1.Name = Class439.smethod_0(-435346355);
		richTextBox_1.Size = new Size(190, 239);
		richTextBox_1.TabIndex = 11;
		richTextBox_1.Text = string.Empty;
		richTextBox_1.TextChanged += checkBox_6_CheckedChanged;
		webBrowser_0.Location = new Point(902, 3);
		webBrowser_0.MinimumSize = new Size(20, 20);
		webBrowser_0.Name = Class439.smethod_0(-435352697);
		webBrowser_0.Size = new Size(429, 646);
		webBrowser_0.TabIndex = 164;
		groupBox_3.Controls.Add(groupBox_10);
		groupBox_3.Controls.Add(label_21);
		groupBox_3.Controls.Add(numericUpDown_4);
		groupBox_3.Controls.Add(label_22);
		groupBox_3.Controls.Add(label_18);
		groupBox_3.Controls.Add(numericUpDown_2);
		groupBox_3.Controls.Add(label_19);
		groupBox_3.Controls.Add(checkBox_9);
		groupBox_3.Controls.Add(groupBox_2);
		groupBox_3.Controls.Add(comboBox_0);
		groupBox_3.Controls.Add(label_0);
		groupBox_3.Location = new Point(461, 69);
		groupBox_3.Name = Class439.smethod_0(-435346816);
		groupBox_3.Size = new Size(435, 367);
		groupBox_3.TabIndex = 145;
		groupBox_3.TabStop = false;
		groupBox_3.Text = Class439.smethod_0(-435346798);
		groupBox_10.Controls.Add(checkBox_11);
		groupBox_10.Controls.Add(numericUpDown_12);
		groupBox_10.Controls.Add(label_34);
		groupBox_10.Controls.Add(numericUpDown_13);
		groupBox_10.Controls.Add(label_35);
		groupBox_10.Controls.Add(numericUpDown_14);
		groupBox_10.Controls.Add(label_36);
		groupBox_10.Controls.Add(label_37);
		groupBox_10.Controls.Add(label_38);
		groupBox_10.Location = new Point(232, 146);
		groupBox_10.Name = Class439.smethod_0(-435346339);
		groupBox_10.Size = new Size(198, 114);
		groupBox_10.TabIndex = 155;
		groupBox_10.TabStop = false;
		groupBox_10.Text = Class439.smethod_0(-435346375);
		checkBox_11.AutoSize = true;
		checkBox_11.Location = new Point(9, 91);
		checkBox_11.Name = Class439.smethod_0(-435346413);
		checkBox_11.Size = new Size(114, 17);
		checkBox_11.TabIndex = 19;
		checkBox_11.Text = Class439.smethod_0(-435345409);
		checkBox_11.UseVisualStyleBackColor = true;
		checkBox_11.CheckedChanged += checkBox_6_CheckedChanged;
		numericUpDown_12.Location = new Point(96, 66);
		numericUpDown_12.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_12.Name = Class439.smethod_0(-435345467);
		numericUpDown_12.Size = new Size(44, 20);
		numericUpDown_12.TabIndex = 8;
		numericUpDown_12.ValueChanged += checkBox_6_CheckedChanged;
		label_34.AutoSize = true;
		label_34.Location = new Point(146, 44);
		label_34.Name = Class439.smethod_0(-435387401);
		label_34.Size = new Size(47, 13);
		label_34.TabIndex = 7;
		label_34.Text = Class439.smethod_0(-435345486);
		numericUpDown_13.Location = new Point(96, 43);
		numericUpDown_13.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_13.Name = Class439.smethod_0(-435345524);
		numericUpDown_13.Size = new Size(44, 20);
		numericUpDown_13.TabIndex = 6;
		numericUpDown_13.Value = new decimal(new int[4] { 120, 0, 0, 0 });
		numericUpDown_13.ValueChanged += checkBox_6_CheckedChanged;
		label_35.AutoSize = true;
		label_35.Location = new Point(148, 23);
		label_35.Name = Class439.smethod_0(-435345516);
		label_35.Size = new Size(43, 13);
		label_35.TabIndex = 5;
		label_35.Text = Class439.smethod_0(-435345542);
		numericUpDown_14.Location = new Point(96, 19);
		numericUpDown_14.Name = Class439.smethod_0(-435345548);
		numericUpDown_14.Size = new Size(44, 20);
		numericUpDown_14.TabIndex = 4;
		numericUpDown_14.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		numericUpDown_14.ValueChanged += checkBox_6_CheckedChanged;
		label_36.AutoSize = true;
		label_36.Location = new Point(6, 68);
		label_36.Name = Class439.smethod_0(-435345570);
		label_36.Size = new Size(87, 13);
		label_36.TabIndex = 3;
		label_36.Text = Class439.smethod_0(-435345625);
		label_37.AutoSize = true;
		label_37.Location = new Point(48, 45);
		label_37.Name = Class439.smethod_0(-435345650);
		label_37.Size = new Size(42, 13);
		label_37.TabIndex = 2;
		label_37.Text = Class439.smethod_0(-435345635);
		label_38.AutoSize = true;
		label_38.Location = new Point(53, 21);
		label_38.Name = Class439.smethod_0(-435345684);
		label_38.Size = new Size(37, 13);
		label_38.TabIndex = 1;
		label_38.Text = Class439.smethod_0(-435345667);
		label_21.AutoSize = true;
		label_21.Location = new Point(362, 112);
		label_21.Name = Class439.smethod_0(-435345492);
		label_21.Size = new Size(47, 13);
		label_21.TabIndex = 154;
		label_21.Text = Class439.smethod_0(-435345486);
		numericUpDown_4.Location = new Point(312, 110);
		numericUpDown_4.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435314068);
		numericUpDown_4.Size = new Size(44, 20);
		numericUpDown_4.TabIndex = 153;
		numericUpDown_4.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		numericUpDown_4.ValueChanged += checkBox_6_CheckedChanged;
		label_22.AutoSize = true;
		label_22.Location = new Point(228, 112);
		label_22.Name = Class439.smethod_0(-435314057);
		label_22.Size = new Size(79, 13);
		label_22.TabIndex = 152;
		label_22.Text = Class439.smethod_0(-435313902);
		label_18.AutoSize = true;
		label_18.Location = new Point(416, 87);
		label_18.Name = Class439.smethod_0(-435346932);
		label_18.Size = new Size(20, 13);
		label_18.TabIndex = 151;
		label_18.Text = Class439.smethod_0(-435346665);
		numericUpDown_2.Location = new Point(356, 84);
		numericUpDown_2.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_2.Name = Class439.smethod_0(-435314081);
		numericUpDown_2.Size = new Size(56, 20);
		numericUpDown_2.TabIndex = 150;
		numericUpDown_2.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		numericUpDown_2.ValueChanged += checkBox_6_CheckedChanged;
		label_19.AutoSize = true;
		label_19.Location = new Point(222, 87);
		label_19.Name = Class439.smethod_0(-435314144);
		label_19.Size = new Size(134, 13);
		label_19.TabIndex = 149;
		label_19.Text = Class439.smethod_0(-435313960);
		checkBox_9.AutoSize = true;
		checkBox_9.Location = new Point(253, 52);
		checkBox_9.Name = Class439.smethod_0(-435314172);
		checkBox_9.Size = new Size(103, 17);
		checkBox_9.TabIndex = 146;
		checkBox_9.Text = Class439.smethod_0(-435314044);
		checkBox_9.UseVisualStyleBackColor = true;
		checkBox_9.CheckedChanged += checkBox_6_CheckedChanged;
		tabPage_1.Controls.Add(webBrowser_0);
		tabPage_1.Controls.Add(groupBox_3);
		tabPage_1.Controls.Add(groupBox_1);
		tabPage_1.Controls.Add(groupBox_4);
		tabPage_1.Controls.Add(textBox_3);
		tabPage_1.Controls.Add(label_7);
		tabPage_1.Controls.Add(comboBox_2);
		tabPage_1.Controls.Add(label_8);
		tabPage_1.Controls.Add(groupBox_6);
		tabPage_1.Location = new Point(4, 22);
		tabPage_1.Name = Class439.smethod_0(-435346634);
		tabPage_1.Padding = new Padding(3);
		tabPage_1.Size = new Size(1394, 706);
		tabPage_1.TabIndex = 0;
		tabPage_1.Text = Class439.smethod_0(-435363742);
		tabPage_1.UseVisualStyleBackColor = true;
		groupBox_4.Controls.Add(groupBox_8);
		groupBox_4.Controls.Add(groupBox_7);
		groupBox_4.Controls.Add(groupBox_5);
		groupBox_4.Location = new Point(16, 490);
		groupBox_4.Name = Class439.smethod_0(-435344694);
		groupBox_4.Size = new Size(880, 160);
		groupBox_4.TabIndex = 135;
		groupBox_4.TabStop = false;
		groupBox_4.Text = Class439.smethod_0(-435344682);
		groupBox_8.Controls.Add(label_23);
		groupBox_8.Controls.Add(numericUpDown_5);
		groupBox_8.Controls.Add(label_24);
		groupBox_8.Controls.Add(numericUpDown_6);
		groupBox_8.Controls.Add(label_25);
		groupBox_8.Controls.Add(label_26);
		groupBox_8.Location = new Point(194, 19);
		groupBox_8.Name = Class439.smethod_0(-435343695);
		groupBox_8.Size = new Size(265, 88);
		groupBox_8.TabIndex = 96;
		groupBox_8.TabStop = false;
		groupBox_8.Text = Class439.smethod_0(-435343718);
		label_23.AutoSize = true;
		label_23.Location = new Point(203, 29);
		label_23.Name = Class439.smethod_0(-435343804);
		label_23.Size = new Size(47, 13);
		label_23.TabIndex = 11;
		label_23.Text = Class439.smethod_0(-435345486);
		numericUpDown_5.Location = new Point(151, 28);
		numericUpDown_5.Maximum = new decimal(new int[4] { 10, 0, 0, 0 });
		numericUpDown_5.Name = Class439.smethod_0(-435343825);
		numericUpDown_5.Size = new Size(44, 20);
		numericUpDown_5.TabIndex = 10;
		numericUpDown_5.ValueChanged += checkBox_6_CheckedChanged;
		label_24.AutoSize = true;
		label_24.Location = new Point(203, 53);
		label_24.Name = Class439.smethod_0(-435343819);
		label_24.Size = new Size(47, 13);
		label_24.TabIndex = 9;
		label_24.Text = Class439.smethod_0(-435345486);
		numericUpDown_6.Location = new Point(151, 52);
		numericUpDown_6.Maximum = new decimal(new int[4] { 10, 0, 0, 0 });
		numericUpDown_6.Name = Class439.smethod_0(-435343844);
		numericUpDown_6.Size = new Size(44, 20);
		numericUpDown_6.TabIndex = 8;
		numericUpDown_6.ValueChanged += checkBox_6_CheckedChanged;
		label_25.AutoSize = true;
		label_25.Location = new Point(25, 29);
		label_25.Name = Class439.smethod_0(-435351110);
		label_25.Size = new Size(118, 13);
		label_25.TabIndex = 1;
		label_25.Text = Class439.smethod_0(-435351161);
		label_26.AutoSize = true;
		label_26.Location = new Point(31, 54);
		label_26.Name = Class439.smethod_0(-435351197);
		label_26.Size = new Size(113, 13);
		label_26.TabIndex = 0;
		label_26.Text = Class439.smethod_0(-435351220);
		groupBox_7.Controls.Add(checkBox_7);
		groupBox_7.Controls.Add(comboBox_3);
		groupBox_7.Controls.Add(label_14);
		groupBox_7.Controls.Add(numericUpDown_0);
		groupBox_7.Location = new Point(474, 19);
		groupBox_7.Name = Class439.smethod_0(-435344008);
		groupBox_7.Size = new Size(351, 88);
		groupBox_7.TabIndex = 95;
		groupBox_7.TabStop = false;
		groupBox_7.Text = Class439.smethod_0(-435344037);
		checkBox_7.AutoSize = true;
		checkBox_7.Location = new Point(11, 19);
		checkBox_7.Name = Class439.smethod_0(-435344093);
		checkBox_7.Size = new Size(59, 17);
		checkBox_7.TabIndex = 99;
		checkBox_7.Text = Class439.smethod_0(-435344080);
		checkBox_7.UseVisualStyleBackColor = true;
		checkBox_7.CheckedChanged += checkBox_6_CheckedChanged;
		comboBox_3.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_3.FormattingEnabled = true;
		comboBox_3.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435369017),
			Class439.smethod_0(-435368993)
		});
		comboBox_3.Location = new Point(224, 40);
		comboBox_3.Name = Class439.smethod_0(-435344134);
		comboBox_3.Size = new Size(42, 21);
		comboBox_3.TabIndex = 79;
		comboBox_3.SelectedIndexChanged += checkBox_6_CheckedChanged;
		label_14.AutoSize = true;
		label_14.Location = new Point(8, 43);
		label_14.Name = Class439.smethod_0(-435344139);
		label_14.Size = new Size(102, 13);
		label_14.TabIndex = 75;
		label_14.Text = Class439.smethod_0(-435313171);
		numericUpDown_0.Location = new Point(121, 40);
		numericUpDown_0.Maximum = new decimal(new int[4] { -727379968, 232, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435344208);
		numericUpDown_0.Size = new Size(94, 20);
		numericUpDown_0.TabIndex = 76;
		numericUpDown_0.ValueChanged += checkBox_6_CheckedChanged;
		groupBox_5.Controls.Add(dateTimePicker_0);
		groupBox_5.Controls.Add(label_6);
		groupBox_5.Controls.Add(checkBox_0);
		groupBox_5.Controls.Add(checkBox_1);
		groupBox_5.Controls.Add(checkBox_2);
		groupBox_5.Controls.Add(checkBox_3);
		groupBox_5.Controls.Add(checkBox_4);
		groupBox_5.Controls.Add(checkBox_5);
		groupBox_5.Location = new Point(7, 18);
		groupBox_5.Name = Class439.smethod_0(-435344377);
		groupBox_5.Size = new Size(181, 130);
		groupBox_5.TabIndex = 93;
		groupBox_5.TabStop = false;
		groupBox_5.Text = Class439.smethod_0(-435343389);
		dateTimePicker_0.Format = DateTimePickerFormat.Time;
		dateTimePicker_0.Location = new Point(71, 100);
		dateTimePicker_0.Name = Class439.smethod_0(-435343417);
		dateTimePicker_0.ShowUpDown = true;
		dateTimePicker_0.Size = new Size(76, 20);
		dateTimePicker_0.TabIndex = 52;
		dateTimePicker_0.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_0.ValueChanged += checkBox_6_CheckedChanged;
		label_6.AutoSize = true;
		label_6.Location = new Point(10, 104);
		label_6.Name = Class439.smethod_0(-435343403);
		label_6.Size = new Size(55, 13);
		label_6.TabIndex = 51;
		label_6.Text = Class439.smethod_0(-435341795);
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(90, 72);
		checkBox_0.Name = Class439.smethod_0(-435343432);
		checkBox_0.Size = new Size(68, 17);
		checkBox_0.TabIndex = 5;
		checkBox_0.Text = Class439.smethod_0(-435343479);
		checkBox_0.UseVisualStyleBackColor = true;
		checkBox_0.CheckedChanged += checkBox_6_CheckedChanged;
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(91, 52);
		checkBox_1.Name = Class439.smethod_0(-435343464);
		checkBox_1.Size = new Size(54, 17);
		checkBox_1.TabIndex = 4;
		checkBox_1.Text = Class439.smethod_0(-435343509);
		checkBox_1.UseVisualStyleBackColor = true;
		checkBox_1.CheckedChanged += checkBox_6_CheckedChanged;
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(91, 30);
		checkBox_2.Name = Class439.smethod_0(-435343516);
		checkBox_2.Size = new Size(70, 17);
		checkBox_2.TabIndex = 3;
		checkBox_2.Text = Class439.smethod_0(-435343499);
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_2.CheckedChanged += checkBox_6_CheckedChanged;
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(10, 72);
		checkBox_3.Name = Class439.smethod_0(-435343548);
		checkBox_3.Size = new Size(83, 17);
		checkBox_3.TabIndex = 2;
		checkBox_3.Text = Class439.smethod_0(-435343574);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_3.CheckedChanged += checkBox_6_CheckedChanged;
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(10, 50);
		checkBox_4.Name = Class439.smethod_0(-435343558);
		checkBox_4.Size = new Size(67, 17);
		checkBox_4.TabIndex = 1;
		checkBox_4.Text = Class439.smethod_0(-435343606);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_4.CheckedChanged += checkBox_6_CheckedChanged;
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(10, 29);
		checkBox_5.Name = Class439.smethod_0(-435343612);
		checkBox_5.Size = new Size(64, 17);
		checkBox_5.TabIndex = 0;
		checkBox_5.Text = Class439.smethod_0(-435343593);
		checkBox_5.UseVisualStyleBackColor = true;
		checkBox_5.CheckedChanged += checkBox_6_CheckedChanged;
		textBox_3.Location = new Point(310, 11);
		textBox_3.Name = Class439.smethod_0(-435351256);
		textBox_3.Size = new Size(356, 20);
		textBox_3.TabIndex = 129;
		textBox_3.TextChanged += checkBox_6_CheckedChanged;
		label_7.AutoSize = true;
		label_7.Location = new Point(266, 14);
		label_7.Name = Class439.smethod_0(-435351259);
		label_7.Size = new Size(33, 13);
		label_7.TabIndex = 128;
		label_7.Text = Class439.smethod_0(-435361930);
		comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_2.FormattingEnabled = true;
		comboBox_2.Location = new Point(311, 39);
		comboBox_2.Name = Class439.smethod_0(-435351244);
		comboBox_2.Size = new Size(356, 21);
		comboBox_2.TabIndex = 127;
		comboBox_2.SelectedIndexChanged += checkBox_6_CheckedChanged;
		label_8.AutoSize = true;
		label_8.Location = new Point(201, 40);
		label_8.Name = Class439.smethod_0(-435351265);
		label_8.Size = new Size(100, 13);
		label_8.TabIndex = 126;
		label_8.Text = Class439.smethod_0(-435351323);
		groupBox_6.Controls.Add(numericUpDown_7);
		groupBox_6.Controls.Add(label_27);
		groupBox_6.Controls.Add(numericUpDown_8);
		groupBox_6.Controls.Add(label_28);
		groupBox_6.Controls.Add(dateTimePicker_1);
		groupBox_6.Controls.Add(dateTimePicker_2);
		groupBox_6.Controls.Add(label_4);
		groupBox_6.Controls.Add(label_9);
		groupBox_6.Location = new Point(16, 436);
		groupBox_6.Name = Class439.smethod_0(-435351357);
		groupBox_6.Size = new Size(880, 49);
		groupBox_6.TabIndex = 119;
		groupBox_6.TabStop = false;
		groupBox_6.Text = Class439.smethod_0(-435351379);
		numericUpDown_7.DecimalPlaces = 2;
		numericUpDown_7.Location = new Point(600, 20);
		numericUpDown_7.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_7.Name = Class439.smethod_0(-435313207);
		numericUpDown_7.Size = new Size(61, 20);
		numericUpDown_7.TabIndex = 156;
		numericUpDown_7.ValueChanged += checkBox_6_CheckedChanged;
		label_27.AutoSize = true;
		label_27.Location = new Point(521, 23);
		label_27.Name = Class439.smethod_0(-435313198);
		label_27.Size = new Size(69, 13);
		label_27.TabIndex = 155;
		label_27.Text = Class439.smethod_0(-435313244);
		numericUpDown_8.Location = new Point(465, 20);
		numericUpDown_8.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_8.Name = Class439.smethod_0(-435313271);
		numericUpDown_8.Size = new Size(44, 20);
		numericUpDown_8.TabIndex = 154;
		numericUpDown_8.ValueChanged += checkBox_6_CheckedChanged;
		label_28.AutoSize = true;
		label_28.Location = new Point(380, 23);
		label_28.Name = Class439.smethod_0(-435313264);
		label_28.Size = new Size(82, 13);
		label_28.TabIndex = 55;
		label_28.Text = Class439.smethod_0(-435313288);
		dateTimePicker_1.CustomFormat = Class439.smethod_0(-435350607);
		dateTimePicker_1.Format = DateTimePickerFormat.Custom;
		dateTimePicker_1.Location = new Point(285, 20);
		dateTimePicker_1.Name = Class439.smethod_0(-435350656);
		dateTimePicker_1.ShowUpDown = true;
		dateTimePicker_1.Size = new Size(76, 20);
		dateTimePicker_1.TabIndex = 54;
		dateTimePicker_1.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_1.ValueChanged += checkBox_6_CheckedChanged;
		dateTimePicker_2.CustomFormat = Class439.smethod_0(-435350607);
		dateTimePicker_2.Format = DateTimePickerFormat.Custom;
		dateTimePicker_2.Location = new Point(104, 19);
		dateTimePicker_2.Name = Class439.smethod_0(-435350679);
		dateTimePicker_2.ShowUpDown = true;
		dateTimePicker_2.Size = new Size(76, 20);
		dateTimePicker_2.TabIndex = 53;
		dateTimePicker_2.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_2.ValueChanged += checkBox_6_CheckedChanged;
		label_9.AutoSize = true;
		label_9.Location = new Point(8, 22);
		label_9.Name = Class439.smethod_0(-435350726);
		label_9.Size = new Size(92, 13);
		label_9.TabIndex = 51;
		label_9.Text = Class439.smethod_0(-435350783);
		tabPage_2.Controls.Add(dataGridView_0);
		tabPage_2.Controls.Add(splitter_1);
		tabPage_2.Controls.Add(dataGridView_1);
		tabPage_2.Controls.Add(panel_1);
		tabPage_2.Location = new Point(4, 4);
		tabPage_2.Name = Class439.smethod_0(-435341537);
		tabPage_2.Padding = new Padding(3);
		tabPage_2.Size = new Size(1380, 287);
		tabPage_2.TabIndex = 1;
		tabPage_2.Text = Class439.smethod_0(-435341600);
		tabPage_2.UseVisualStyleBackColor = true;
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewTextBoxColumn_5, dataGridViewTextBoxColumn_6, dataGridViewTextBoxColumn_7, dataGridViewTextBoxColumn_8, dataGridViewTextBoxColumn_9);
		dataGridView_0.Dock = DockStyle.Fill;
		dataGridView_0.Location = new Point(666, 28);
		dataGridView_0.Name = Class439.smethod_0(-435341580);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.Size = new Size(711, 256);
		dataGridView_0.TabIndex = 12;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435341616);
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435341647);
		dataGridViewTextBoxColumn_1.Width = 111;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435341696);
		dataGridViewTextBoxColumn_2.Width = 40;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435341677);
		dataGridViewTextBoxColumn_3.Width = 40;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_4.MinimumWidth = 20;
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435341726);
		dataGridViewTextBoxColumn_4.Width = 80;
		dataGridViewTextBoxColumn_5.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_5.Name = Class439.smethod_0(-435341709);
		dataGridViewTextBoxColumn_5.Width = 55;
		dataGridViewTextBoxColumn_6.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_6.Name = Class439.smethod_0(-435341738);
		dataGridViewTextBoxColumn_6.Width = 80;
		dataGridViewTextBoxColumn_7.HeaderText = Class439.smethod_0(-435341795);
		dataGridViewTextBoxColumn_7.Name = Class439.smethod_0(-435340830);
		dataGridViewTextBoxColumn_7.Width = 111;
		dataGridViewTextBoxColumn_8.HeaderText = Class439.smethod_0(-435340810);
		dataGridViewTextBoxColumn_8.Name = Class439.smethod_0(-435340860);
		dataGridViewTextBoxColumn_8.Width = 80;
		dataGridViewTextBoxColumn_9.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_9.Name = Class439.smethod_0(-435340956);
		dataGridViewTextBoxColumn_9.Width = 49;
		splitter_1.Location = new Point(663, 28);
		splitter_1.Name = Class439.smethod_0(-435340939);
		splitter_1.Size = new Size(3, 256);
		splitter_1.TabIndex = 11;
		splitter_1.TabStop = false;
		dataGridView_1.AllowUserToAddRows = false;
		dataGridView_1.AllowUserToDeleteRows = false;
		dataGridView_1.AllowUserToResizeRows = false;
		dataGridView_1.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_1.Columns.AddRange(dataGridViewTextBoxColumn_10, dataGridViewTextBoxColumn_11, dataGridViewTextBoxColumn_12, dataGridViewTextBoxColumn_13, dataGridViewTextBoxColumn_14, dataGridViewTextBoxColumn_15, dataGridViewTextBoxColumn_16, dataGridViewTextBoxColumn_17, dataGridViewTextBoxColumn_18, dataGridViewTextBoxColumn_19);
		dataGridView_1.Dock = DockStyle.Left;
		dataGridView_1.Location = new Point(3, 28);
		dataGridView_1.Name = Class439.smethod_0(-435340987);
		dataGridView_1.RowHeadersVisible = false;
		dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_1.Size = new Size(660, 256);
		dataGridView_1.TabIndex = 10;
		dataGridViewTextBoxColumn_10.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_10.Name = Class439.smethod_0(-435341023);
		dataGridViewTextBoxColumn_11.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_11.Name = Class439.smethod_0(-435341002);
		dataGridViewTextBoxColumn_11.Width = 111;
		dataGridViewTextBoxColumn_12.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_12.Name = Class439.smethod_0(-435341055);
		dataGridViewTextBoxColumn_12.Width = 40;
		dataGridViewTextBoxColumn_13.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_13.Name = Class439.smethod_0(-435341040);
		dataGridViewTextBoxColumn_13.Width = 40;
		dataGridViewTextBoxColumn_14.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_14.MinimumWidth = 20;
		dataGridViewTextBoxColumn_14.Name = Class439.smethod_0(-435341085);
		dataGridViewTextBoxColumn_14.Width = 80;
		dataGridViewTextBoxColumn_15.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_15.Name = Class439.smethod_0(-435341072);
		dataGridViewTextBoxColumn_15.Width = 55;
		dataGridViewTextBoxColumn_16.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_16.Name = Class439.smethod_0(-435341114);
		dataGridViewTextBoxColumn_16.Width = 80;
		dataGridViewTextBoxColumn_17.HeaderText = Class439.smethod_0(-435341795);
		dataGridViewTextBoxColumn_17.Name = Class439.smethod_0(-435341171);
		dataGridViewTextBoxColumn_17.Width = 111;
		dataGridViewTextBoxColumn_18.HeaderText = Class439.smethod_0(-435340810);
		dataGridViewTextBoxColumn_18.Name = Class439.smethod_0(-435341167);
		dataGridViewTextBoxColumn_18.Width = 80;
		dataGridViewTextBoxColumn_19.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_19.Name = Class439.smethod_0(-435341231);
		dataGridViewTextBoxColumn_19.Width = 49;
		panel_1.BorderStyle = BorderStyle.FixedSingle;
		panel_1.Controls.Add(label_10);
		panel_1.Controls.Add(label_11);
		panel_1.Dock = DockStyle.Top;
		panel_1.Location = new Point(3, 3);
		panel_1.Name = Class439.smethod_0(-435341274);
		panel_1.Size = new Size(1374, 25);
		panel_1.TabIndex = 8;
		label_10.AutoSize = true;
		label_10.Location = new Point(665, 5);
		label_10.Name = Class439.smethod_0(-435341261);
		label_10.Size = new Size(89, 13);
		label_10.TabIndex = 3;
		label_10.Text = Class439.smethod_0(-435341286);
		label_11.AutoSize = true;
		label_11.Location = new Point(3, 5);
		label_11.Name = Class439.smethod_0(-435340318);
		label_11.Size = new Size(89, 13);
		label_11.TabIndex = 2;
		label_11.Text = Class439.smethod_0(-435341286);
		contextMenuStrip_1.Items.AddRange(new ToolStripItem[1] { toolStripMenuItem_3 });
		contextMenuStrip_1.Name = Class439.smethod_0(-435342180);
		contextMenuStrip_1.Size = new Size(153, 48);
		toolStripMenuItem_3.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_3.Size = new Size(152, 22);
		toolStripMenuItem_3.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_3.Click += toolStripMenuItem_3_Click;
		splitter_2.Location = new Point(665, 25);
		splitter_2.Name = Class439.smethod_0(-435342223);
		splitter_2.Size = new Size(3, 256);
		splitter_2.TabIndex = 10;
		splitter_2.TabStop = false;
		dataGridView_2.AllowUserToAddRows = false;
		dataGridView_2.AllowUserToDeleteRows = false;
		dataGridView_2.AllowUserToResizeRows = false;
		dataGridView_2.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_2.Columns.AddRange(dataGridViewTextBoxColumn_20, dataGridViewTextBoxColumn_21, dataGridViewTextBoxColumn_22, dataGridViewTextBoxColumn_23, dataGridViewTextBoxColumn_24, dataGridViewTextBoxColumn_25, dataGridViewTextBoxColumn_26, dataGridViewTextBoxColumn_27, dataGridViewTextBoxColumn_28);
		dataGridView_2.ContextMenuStrip = contextMenuStrip_1;
		dataGridView_2.Dock = DockStyle.Left;
		dataGridView_2.Location = new Point(0, 25);
		dataGridView_2.Name = Class439.smethod_0(-435342271);
		dataGridView_2.RowHeadersVisible = false;
		dataGridView_2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_2.Size = new Size(665, 256);
		dataGridView_2.TabIndex = 9;
		dataGridViewTextBoxColumn_20.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_20.Name = Class439.smethod_0(-435342291);
		dataGridViewTextBoxColumn_21.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_21.Name = Class439.smethod_0(-435342286);
		dataGridViewTextBoxColumn_21.Width = 111;
		dataGridViewTextBoxColumn_22.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_22.Name = Class439.smethod_0(-435342323);
		dataGridViewTextBoxColumn_22.Width = 40;
		dataGridViewTextBoxColumn_23.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_23.Name = Class439.smethod_0(-435342308);
		dataGridViewTextBoxColumn_23.Width = 40;
		dataGridViewTextBoxColumn_24.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_24.MinimumWidth = 20;
		dataGridViewTextBoxColumn_24.Name = Class439.smethod_0(-435341329);
		dataGridViewTextBoxColumn_24.Width = 80;
		dataGridViewTextBoxColumn_25.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_25.Name = Class439.smethod_0(-435341316);
		dataGridViewTextBoxColumn_25.Width = 55;
		dataGridViewTextBoxColumn_26.HeaderText = Class439.smethod_0(-435376187);
		dataGridViewTextBoxColumn_26.Name = Class439.smethod_0(-435341374);
		dataGridViewTextBoxColumn_26.Width = 50;
		dataGridViewTextBoxColumn_27.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_27.Name = Class439.smethod_0(-435341422);
		dataGridViewTextBoxColumn_27.Width = 50;
		dataGridViewTextBoxColumn_28.HeaderText = Class439.smethod_0(-435313341);
		dataGridViewTextBoxColumn_28.Name = Class439.smethod_0(-435313322);
		dataGridViewTextBoxColumn_28.Width = 50;
		panel_2.BorderStyle = BorderStyle.FixedSingle;
		panel_2.Controls.Add(label_12);
		panel_2.Controls.Add(label_13);
		panel_2.Dock = DockStyle.Top;
		panel_2.Location = new Point(0, 0);
		panel_2.Name = Class439.smethod_0(-435341450);
		panel_2.Size = new Size(1374, 25);
		panel_2.TabIndex = 7;
		label_12.AutoSize = true;
		label_12.Location = new Point(665, 4);
		label_12.Name = Class439.smethod_0(-435341499);
		label_12.Size = new Size(95, 13);
		label_12.TabIndex = 3;
		label_12.Text = Class439.smethod_0(-435341524);
		label_13.AutoSize = true;
		label_13.Location = new Point(3, 4);
		label_13.Name = Class439.smethod_0(-435341516);
		label_13.Size = new Size(95, 13);
		label_13.TabIndex = 2;
		label_13.Text = Class439.smethod_0(-435341524);
		contextMenuStrip_2.Items.AddRange(new ToolStripItem[11]
		{
			toolStripMenuItem_4, toolStripMenuItem_5, toolStripMenuItem_6, toolStripMenuItem_7, toolStripMenuItem_8, toolStripMenuItem_9, toolStripMenuItem_10, toolStripMenuItem_11, toolStripMenuItem_12, toolStripMenuItem_13,
			toolStripMenuItem_14
		});
		contextMenuStrip_2.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_2.Size = new Size(268, 246);
		toolStripMenuItem_4.Name = Class439.smethod_0(-435342968);
		toolStripMenuItem_4.Size = new Size(267, 22);
		toolStripMenuItem_4.Text = Class439.smethod_0(-435342952);
		toolStripMenuItem_5.Name = Class439.smethod_0(-435313349);
		toolStripMenuItem_5.Size = new Size(267, 22);
		toolStripMenuItem_5.Text = Class439.smethod_0(-435313389);
		toolStripMenuItem_5.Click += toolStripMenuItem_5_Click;
		toolStripMenuItem_6.Name = Class439.smethod_0(-435343021);
		toolStripMenuItem_6.Size = new Size(267, 22);
		toolStripMenuItem_6.Text = Class439.smethod_0(-435343067);
		toolStripMenuItem_6.Click += toolStripMenuItem_6_Click;
		toolStripMenuItem_7.Name = Class439.smethod_0(-435343090);
		toolStripMenuItem_7.Size = new Size(267, 22);
		toolStripMenuItem_7.Text = Class439.smethod_0(-435343081);
		toolStripMenuItem_7.Click += toolStripMenuItem_7_Click;
		toolStripMenuItem_8.Name = Class439.smethod_0(-435343175);
		toolStripMenuItem_8.Size = new Size(267, 22);
		toolStripMenuItem_8.Text = Class439.smethod_0(-435343256);
		toolStripMenuItem_9.Name = Class439.smethod_0(-435343288);
		toolStripMenuItem_9.Size = new Size(267, 22);
		toolStripMenuItem_9.Text = Class439.smethod_0(-435343314);
		toolStripMenuItem_9.Click += toolStripMenuItem_9_Click;
		toolStripMenuItem_10.Name = Class439.smethod_0(-435343300);
		toolStripMenuItem_10.Size = new Size(267, 22);
		toolStripMenuItem_10.Text = Class439.smethod_0(-435343341);
		toolStripMenuItem_10.Click += toolStripMenuItem_10_Click;
		toolStripMenuItem_11.Name = Class439.smethod_0(-435342362);
		toolStripMenuItem_11.Size = new Size(267, 22);
		toolStripMenuItem_11.Text = Class439.smethod_0(-435342424);
		toolStripMenuItem_11.Visible = false;
		toolStripMenuItem_12.Name = Class439.smethod_0(-435353206);
		toolStripMenuItem_12.Size = new Size(267, 22);
		toolStripMenuItem_12.Text = Class439.smethod_0(-435353233);
		toolStripMenuItem_12.Visible = false;
		toolStripMenuItem_12.Click += toolStripMenuItem_12_Click;
		toolStripMenuItem_13.Name = Class439.smethod_0(-435342458);
		toolStripMenuItem_13.Size = new Size(267, 22);
		toolStripMenuItem_13.Text = Class439.smethod_0(-435342489);
		toolStripMenuItem_13.Click += toolStripMenuItem_14_Click;
		toolStripMenuItem_14.Name = Class439.smethod_0(-435342476);
		toolStripMenuItem_14.Size = new Size(267, 22);
		toolStripMenuItem_14.Text = Class439.smethod_0(-435342550);
		toolStripMenuItem_14.Click += toolStripMenuItem_14_Click;
		tabControl_0.Controls.Add(tabPage_3);
		tabControl_0.Controls.Add(tabPage_0);
		tabControl_0.Controls.Add(tabPage_1);
		tabControl_0.Dock = DockStyle.Fill;
		tabControl_0.Location = new Point(0, 38);
		tabControl_0.Name = Class439.smethod_0(-435342693);
		tabControl_0.SelectedIndex = 0;
		tabControl_0.Size = new Size(1402, 732);
		tabControl_0.TabIndex = 4;
		tabPage_3.Controls.Add(panel_3);
		tabPage_3.Location = new Point(4, 22);
		tabPage_3.Name = Class439.smethod_0(-435342743);
		tabPage_3.Padding = new Padding(3);
		tabPage_3.Size = new Size(1394, 706);
		tabPage_3.TabIndex = 2;
		tabPage_3.Text = Class439.smethod_0(-435342723);
		tabPage_3.UseVisualStyleBackColor = true;
		panel_3.Controls.Add(splitter_3);
		panel_3.Controls.Add(splitter_4);
		panel_3.Controls.Add(panel_4);
		panel_3.Controls.Add(dataGridView_4);
		panel_3.Dock = DockStyle.Fill;
		panel_3.Location = new Point(3, 3);
		panel_3.Name = Class439.smethod_0(-435342760);
		panel_3.Size = new Size(1388, 700);
		panel_3.TabIndex = 5;
		splitter_3.Dock = DockStyle.Bottom;
		splitter_3.Location = new Point(0, 697);
		splitter_3.Name = Class439.smethod_0(-435359892);
		splitter_3.Size = new Size(1388, 3);
		splitter_3.TabIndex = 10;
		splitter_3.TabStop = false;
		splitter_4.Dock = DockStyle.Top;
		splitter_4.Location = new Point(0, 387);
		splitter_4.Name = Class439.smethod_0(-435361842);
		splitter_4.Size = new Size(1388, 3);
		splitter_4.TabIndex = 8;
		splitter_4.TabStop = false;
		panel_4.Controls.Add(tabControl_1);
		panel_4.Dock = DockStyle.Fill;
		panel_4.Location = new Point(0, 387);
		panel_4.Name = Class439.smethod_0(-435342763);
		panel_4.Size = new Size(1388, 313);
		panel_4.TabIndex = 7;
		tabControl_1.Alignment = TabAlignment.Bottom;
		tabControl_1.Controls.Add(tabPage_4);
		tabControl_1.Controls.Add(tabPage_2);
		tabControl_1.Dock = DockStyle.Fill;
		tabControl_1.Location = new Point(0, 0);
		tabControl_1.Name = Class439.smethod_0(-435342789);
		tabControl_1.SelectedIndex = 0;
		tabControl_1.Size = new Size(1388, 313);
		tabControl_1.TabIndex = 2;
		tabPage_4.Controls.Add(panel_5);
		tabPage_4.Location = new Point(4, 4);
		tabPage_4.Name = Class439.smethod_0(-435342839);
		tabPage_4.Padding = new Padding(3);
		tabPage_4.Size = new Size(1380, 287);
		tabPage_4.TabIndex = 0;
		tabPage_4.Text = Class439.smethod_0(-435342824);
		tabPage_4.UseVisualStyleBackColor = true;
		panel_5.Controls.Add(dataGridView_3);
		panel_5.Controls.Add(splitter_2);
		panel_5.Controls.Add(dataGridView_2);
		panel_5.Controls.Add(panel_2);
		panel_5.Dock = DockStyle.Fill;
		panel_5.Location = new Point(3, 3);
		panel_5.Name = Class439.smethod_0(-435362792);
		panel_5.Size = new Size(1374, 281);
		panel_5.TabIndex = 6;
		dataGridView_3.AllowUserToAddRows = false;
		dataGridView_3.AllowUserToDeleteRows = false;
		dataGridView_3.AllowUserToResizeRows = false;
		dataGridView_3.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_3.Columns.AddRange(dataGridViewTextBoxColumn_29, dataGridViewTextBoxColumn_30, dataGridViewTextBoxColumn_31, dataGridViewTextBoxColumn_32, dataGridViewTextBoxColumn_33, dataGridViewTextBoxColumn_34, dataGridViewTextBoxColumn_35, dataGridViewTextBoxColumn_36, dataGridViewTextBoxColumn_37);
		dataGridView_3.ContextMenuStrip = contextMenuStrip_1;
		dataGridView_3.Dock = DockStyle.Fill;
		dataGridView_3.Location = new Point(668, 25);
		dataGridView_3.Name = Class439.smethod_0(-435341844);
		dataGridView_3.RowHeadersVisible = false;
		dataGridView_3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_3.Size = new Size(706, 256);
		dataGridView_3.TabIndex = 11;
		dataGridViewTextBoxColumn_29.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_29.Name = Class439.smethod_0(-435341883);
		dataGridViewTextBoxColumn_30.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_30.Name = Class439.smethod_0(-435341910);
		dataGridViewTextBoxColumn_30.Width = 111;
		dataGridViewTextBoxColumn_31.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_31.Name = Class439.smethod_0(-435341915);
		dataGridViewTextBoxColumn_31.Width = 40;
		dataGridViewTextBoxColumn_32.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_32.Name = Class439.smethod_0(-435341949);
		dataGridViewTextBoxColumn_32.Width = 40;
		dataGridViewTextBoxColumn_33.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_33.MinimumWidth = 20;
		dataGridViewTextBoxColumn_33.Name = Class439.smethod_0(-435341969);
		dataGridViewTextBoxColumn_33.Width = 80;
		dataGridViewTextBoxColumn_34.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_34.Name = Class439.smethod_0(-435342002);
		dataGridViewTextBoxColumn_34.Width = 55;
		dataGridViewTextBoxColumn_35.HeaderText = Class439.smethod_0(-435376187);
		dataGridViewTextBoxColumn_35.Name = Class439.smethod_0(-435341988);
		dataGridViewTextBoxColumn_35.Width = 50;
		dataGridViewTextBoxColumn_36.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_36.Name = Class439.smethod_0(-435342161);
		dataGridViewTextBoxColumn_36.Width = 50;
		dataGridViewTextBoxColumn_37.HeaderText = Class439.smethod_0(-435313415);
		dataGridViewTextBoxColumn_37.Name = Class439.smethod_0(-435313460);
		dataGridViewTextBoxColumn_37.Width = 50;
		dataGridView_4.AllowUserToAddRows = false;
		dataGridView_4.AllowUserToDeleteRows = false;
		dataGridView_4.AllowUserToResizeRows = false;
		dataGridView_4.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_4.Columns.AddRange(dataGridViewCheckBoxColumn_0, dataGridViewComboBoxColumn_0, dataGridViewTextBoxColumn_38, dataGridViewTextBoxColumn_39, dataGridViewComboBoxColumn_1, dataGridViewComboBoxColumn_2, dataGridViewTextBoxColumn_40, dataGridViewTextBoxColumn_41, dataGridViewTextBoxColumn_42, dataGridViewTextBoxColumn_43, dataGridViewTextBoxColumn_44, dataGridViewComboBoxColumn_3, dataGridViewTextBoxColumn_45, dataGridViewTextBoxColumn_46, dataGridViewTextBoxColumn_47, dataGridViewTextBoxColumn_48, dataGridViewTextBoxColumn_49, dataGridViewTextBoxColumn_50, dataGridViewTextBoxColumn_51, dataGridViewTextBoxColumn_52, dataGridViewTextBoxColumn_53, dataGridViewTextBoxColumn_54, dataGridViewTextBoxColumn_55, dataGridViewCheckBoxColumn_1, dataGridViewTextBoxColumn_56, dataGridViewTextBoxColumn_57, dataGridViewTextBoxColumn_58, dataGridViewTextBoxColumn_59, dataGridViewTextBoxColumn_60);
		dataGridView_4.ContextMenuStrip = contextMenuStrip_2;
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = SystemColors.Window;
		dataGridViewCellStyle.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.False;
		dataGridView_4.DefaultCellStyle = dataGridViewCellStyle;
		dataGridView_4.Dock = DockStyle.Top;
		dataGridView_4.GridColor = SystemColors.ButtonHighlight;
		dataGridView_4.Location = new Point(0, 0);
		dataGridView_4.MultiSelect = false;
		dataGridView_4.Name = Class439.smethod_0(-435340299);
		dataGridView_4.RowHeadersVisible = false;
		dataGridView_4.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_4.ShowCellToolTips = false;
		dataGridView_4.Size = new Size(1388, 387);
		dataGridView_4.TabIndex = 5;
		dataGridView_4.CellContentClick += dataGridView_4_CellContentClick;
		dataGridView_4.CellValidated += dataGridView_4_CellValidated;
		dataGridView_4.CellValidating += dataGridView_4_CellValidating;
		dataGridView_4.CellValueChanged += dataGridView_4_CellValueChanged;
		dataGridView_4.EditingControlShowing += dataGridView_4_EditingControlShowing;
		dataGridViewCheckBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewCheckBoxColumn_0.Frozen = true;
		dataGridViewCheckBoxColumn_0.HeaderText = Class439.smethod_0(-435340321);
		dataGridViewCheckBoxColumn_0.Name = Class439.smethod_0(-435361946);
		dataGridViewCheckBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_0.Width = 50;
		dataGridViewComboBoxColumn_0.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
		dataGridViewComboBoxColumn_0.Frozen = true;
		dataGridViewComboBoxColumn_0.HeaderText = Class439.smethod_0(-435359983);
		dataGridViewComboBoxColumn_0.Items.AddRange(Class439.smethod_0(-435340375), Class439.smethod_0(-435340358), Class439.smethod_0(-435340361), Class439.smethod_0(-435340416), Class439.smethod_0(-435340387), Class439.smethod_0(-435340434), Class439.smethod_0(-435340421), Class439.smethod_0(-435340428), Class439.smethod_0(-435340479), Class439.smethod_0(-435340462), Class439.smethod_0(-435340497), Class439.smethod_0(-435340488), Class439.smethod_0(-435340491), Class439.smethod_0(-435340538), Class439.smethod_0(-435340525), Class439.smethod_0(-435340564), Class439.smethod_0(-435340551), Class439.smethod_0(-435340598), Class439.smethod_0(-435340601), Class439.smethod_0(-435340592), Class439.smethod_0(-435340627), Class439.smethod_0(-435340610), Class439.smethod_0(-435340661), Class439.smethod_0(-435340665), Class439.smethod_0(-435340654), Class439.smethod_0(-435340696), Class439.smethod_0(-435340697), Class439.smethod_0(-435340675), Class439.smethod_0(-435340725), Class439.smethod_0(-435340729), Class439.smethod_0(-435340714), Class439.smethod_0(-435340766), Class439.smethod_0(-435340743), Class439.smethod_0(-435340790), Class439.smethod_0(-435340793), Class439.smethod_0(-435340784), Class439.smethod_0(-435339795));
		dataGridViewComboBoxColumn_0.Name = Class439.smethod_0(-435339778);
		dataGridViewComboBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewTextBoxColumn_38.Frozen = true;
		dataGridViewTextBoxColumn_38.HeaderText = Class439.smethod_0(-435354199);
		dataGridViewTextBoxColumn_38.Name = Class439.smethod_0(-435354178);
		dataGridViewTextBoxColumn_38.Width = 40;
		dataGridViewTextBoxColumn_39.Frozen = true;
		dataGridViewTextBoxColumn_39.HeaderText = Class439.smethod_0(-435354225);
		dataGridViewTextBoxColumn_39.Name = Class439.smethod_0(-435354212);
		dataGridViewTextBoxColumn_39.Resizable = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_39.Width = 40;
		dataGridViewComboBoxColumn_1.Frozen = true;
		dataGridViewComboBoxColumn_1.HeaderText = Class439.smethod_0(-435340000);
		dataGridViewComboBoxColumn_1.Name = Class439.smethod_0(-435339971);
		dataGridViewComboBoxColumn_1.Width = 50;
		dataGridViewComboBoxColumn_2.HeaderText = Class439.smethod_0(-435340170);
		dataGridViewComboBoxColumn_2.Items.AddRange(Class439.smethod_0(-435340194), Class439.smethod_0(-435340248), Class439.smethod_0(-435340251));
		dataGridViewComboBoxColumn_2.Name = Class439.smethod_0(-435340233);
		dataGridViewComboBoxColumn_2.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_2.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_2.Width = 80;
		dataGridViewTextBoxColumn_40.HeaderText = Class439.smethod_0(-435339375);
		dataGridViewTextBoxColumn_40.Name = Class439.smethod_0(-435339420);
		dataGridViewTextBoxColumn_40.Width = 50;
		dataGridViewTextBoxColumn_41.HeaderText = Class439.smethod_0(-435313455);
		dataGridViewTextBoxColumn_41.Name = Class439.smethod_0(-435313482);
		dataGridViewTextBoxColumn_41.Width = 70;
		dataGridViewTextBoxColumn_42.HeaderText = Class439.smethod_0(-435313510);
		dataGridViewTextBoxColumn_42.Name = Class439.smethod_0(-435313554);
		dataGridViewTextBoxColumn_42.Width = 55;
		dataGridViewTextBoxColumn_43.HeaderText = Class439.smethod_0(-435313549);
		dataGridViewTextBoxColumn_43.Name = Class439.smethod_0(-435313595);
		dataGridViewTextBoxColumn_43.Width = 60;
		dataGridViewTextBoxColumn_44.HeaderText = Class439.smethod_0(-435313617);
		dataGridViewTextBoxColumn_44.Name = Class439.smethod_0(-435313609);
		dataGridViewTextBoxColumn_44.Width = 60;
		dataGridViewComboBoxColumn_3.HeaderText = Class439.smethod_0(-435313633);
		dataGridViewComboBoxColumn_3.Items.AddRange(Class439.smethod_0(-435417848), Class439.smethod_0(-435333279));
		dataGridViewComboBoxColumn_3.Name = Class439.smethod_0(-435312665);
		dataGridViewComboBoxColumn_3.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_3.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_3.Width = 80;
		dataGridViewTextBoxColumn_45.HeaderText = Class439.smethod_0(-435339488);
		dataGridViewTextBoxColumn_45.Name = Class439.smethod_0(-435339512);
		dataGridViewTextBoxColumn_45.Width = 50;
		dataGridViewTextBoxColumn_46.HeaderText = Class439.smethod_0(-435339501);
		dataGridViewTextBoxColumn_46.Name = Class439.smethod_0(-435339525);
		dataGridViewTextBoxColumn_46.Width = 50;
		dataGridViewTextBoxColumn_47.HeaderText = Class439.smethod_0(-435353783);
		dataGridViewTextBoxColumn_47.Name = Class439.smethod_0(-435353773);
		dataGridViewTextBoxColumn_47.Width = 50;
		dataGridViewTextBoxColumn_48.HeaderText = Class439.smethod_0(-435339668);
		dataGridViewTextBoxColumn_48.Name = Class439.smethod_0(-435339658);
		dataGridViewTextBoxColumn_48.Width = 50;
		dataGridViewTextBoxColumn_49.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_49.Name = Class439.smethod_0(-435347067);
		dataGridViewTextBoxColumn_49.Width = 60;
		dataGridViewTextBoxColumn_50.HeaderText = Class439.smethod_0(-435353871);
		dataGridViewTextBoxColumn_50.Name = Class439.smethod_0(-435353920);
		dataGridViewTextBoxColumn_50.Width = 50;
		dataGridViewTextBoxColumn_51.HeaderText = Class439.smethod_0(-435353904);
		dataGridViewTextBoxColumn_51.Name = Class439.smethod_0(-435353949);
		dataGridViewTextBoxColumn_51.Width = 40;
		dataGridViewTextBoxColumn_52.HeaderText = Class439.smethod_0(-435312689);
		dataGridViewTextBoxColumn_52.Name = Class439.smethod_0(-435339729);
		dataGridViewTextBoxColumn_52.Width = 50;
		dataGridViewTextBoxColumn_53.HeaderText = Class439.smethod_0(-435312676);
		dataGridViewTextBoxColumn_53.Name = Class439.smethod_0(-435339775);
		dataGridViewTextBoxColumn_53.Width = 50;
		dataGridViewTextBoxColumn_54.HeaderText = Class439.smethod_0(-435312733);
		dataGridViewTextBoxColumn_54.Name = Class439.smethod_0(-435346949);
		dataGridViewTextBoxColumn_54.Width = 50;
		dataGridViewTextBoxColumn_55.HeaderText = Class439.smethod_0(-435346994);
		dataGridViewTextBoxColumn_55.Name = Class439.smethod_0(-435346979);
		dataGridViewTextBoxColumn_55.Width = 50;
		dataGridViewCheckBoxColumn_1.HeaderText = Class439.smethod_0(-435312714);
		dataGridViewCheckBoxColumn_1.Name = Class439.smethod_0(-435347018);
		dataGridViewCheckBoxColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_1.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_1.Width = 60;
		dataGridViewTextBoxColumn_56.HeaderText = Class439.smethod_0(-435312764);
		dataGridViewTextBoxColumn_56.Name = Class439.smethod_0(-435312792);
		dataGridViewTextBoxColumn_56.ReadOnly = true;
		dataGridViewTextBoxColumn_56.Width = 50;
		dataGridViewTextBoxColumn_57.HeaderText = Class439.smethod_0(-435312772);
		dataGridViewTextBoxColumn_57.Name = Class439.smethod_0(-435312832);
		dataGridViewTextBoxColumn_57.ReadOnly = true;
		dataGridViewTextBoxColumn_57.Width = 50;
		dataGridViewTextBoxColumn_58.HeaderText = Class439.smethod_0(-435312812);
		dataGridViewTextBoxColumn_58.Name = Class439.smethod_0(-435347284);
		dataGridViewTextBoxColumn_58.ReadOnly = true;
		dataGridViewTextBoxColumn_58.Width = 50;
		dataGridViewTextBoxColumn_59.HeaderText = Class439.smethod_0(-435347280);
		dataGridViewTextBoxColumn_59.Name = Class439.smethod_0(-435347303);
		dataGridViewTextBoxColumn_59.Width = 50;
		dataGridViewTextBoxColumn_60.HeaderText = Class439.smethod_0(-435347347);
		dataGridViewTextBoxColumn_60.Name = Class439.smethod_0(-435347340);
		dataGridViewTextBoxColumn_60.ReadOnly = true;
		dataGridViewTextBoxColumn_60.Width = 50;
		timer_0.Interval = 500;
		timer_0.Tick += timer_0_Tick;
		panel_6.Controls.Add(checkBox_6);
		panel_6.Controls.Add(button_0);
		panel_6.Controls.Add(button_1);
		panel_6.Controls.Add(button_2);
		panel_6.Controls.Add(button_3);
		panel_6.Dock = DockStyle.Top;
		panel_6.Location = new Point(0, 0);
		panel_6.Name = Class439.smethod_0(-435386940);
		panel_6.Size = new Size(1402, 38);
		panel_6.TabIndex = 3;
		checkBox_6.AutoSize = true;
		checkBox_6.Location = new Point(389, 12);
		checkBox_6.Name = Class439.smethod_0(-435342536);
		checkBox_6.Size = new Size(110, 17);
		checkBox_6.TabIndex = 5;
		checkBox_6.Text = Class439.smethod_0(-435342584);
		checkBox_6.UseVisualStyleBackColor = true;
		checkBox_6.CheckedChanged += checkBox_6_CheckedChanged;
		button_0.Location = new Point(308, 3);
		button_0.Name = Class439.smethod_0(-435342576);
		button_0.Size = new Size(75, 28);
		button_0.TabIndex = 3;
		button_0.Text = Class439.smethod_0(-435342618);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(227, 4);
		button_1.Name = Class439.smethod_0(-435342602);
		button_1.Size = new Size(75, 28);
		button_1.TabIndex = 2;
		button_1.Text = Class439.smethod_0(-435385976);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		button_2.ImageAlign = ContentAlignment.MiddleLeft;
		button_2.ImageList = imageList_0;
		button_2.Location = new Point(144, 4);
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
		button_3.Size = new Size(136, 28);
		button_3.TabIndex = 0;
		button_3.Text = Class439.smethod_0(-435363751);
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(1402, 770);
		base.Controls.Add(tabControl_0);
		base.Controls.Add(panel_6);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435312835);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435312835);
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		groupBox_9.ResumeLayout(performLayout: false);
		groupBox_9.PerformLayout();
		((ISupportInitialize)numericUpDown_9).EndInit();
		((ISupportInitialize)numericUpDown_3).EndInit();
		((ISupportInitialize)numericUpDown_11).EndInit();
		((ISupportInitialize)numericUpDown_10).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		tabPage_0.ResumeLayout(performLayout: false);
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		panel_0.ResumeLayout(performLayout: false);
		panel_0.PerformLayout();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		groupBox_3.ResumeLayout(performLayout: false);
		groupBox_3.PerformLayout();
		groupBox_10.ResumeLayout(performLayout: false);
		groupBox_10.PerformLayout();
		((ISupportInitialize)numericUpDown_12).EndInit();
		((ISupportInitialize)numericUpDown_13).EndInit();
		((ISupportInitialize)numericUpDown_14).EndInit();
		((ISupportInitialize)numericUpDown_4).EndInit();
		((ISupportInitialize)numericUpDown_2).EndInit();
		tabPage_1.ResumeLayout(performLayout: false);
		tabPage_1.PerformLayout();
		groupBox_4.ResumeLayout(performLayout: false);
		groupBox_8.ResumeLayout(performLayout: false);
		groupBox_8.PerformLayout();
		((ISupportInitialize)numericUpDown_5).EndInit();
		((ISupportInitialize)numericUpDown_6).EndInit();
		groupBox_7.ResumeLayout(performLayout: false);
		groupBox_7.PerformLayout();
		((ISupportInitialize)numericUpDown_0).EndInit();
		groupBox_5.ResumeLayout(performLayout: false);
		groupBox_5.PerformLayout();
		groupBox_6.ResumeLayout(performLayout: false);
		groupBox_6.PerformLayout();
		((ISupportInitialize)numericUpDown_7).EndInit();
		((ISupportInitialize)numericUpDown_8).EndInit();
		tabPage_2.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_0).EndInit();
		((ISupportInitialize)dataGridView_1).EndInit();
		panel_1.ResumeLayout(performLayout: false);
		panel_1.PerformLayout();
		contextMenuStrip_1.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_2).EndInit();
		panel_2.ResumeLayout(performLayout: false);
		panel_2.PerformLayout();
		contextMenuStrip_2.ResumeLayout(performLayout: false);
		tabControl_0.ResumeLayout(performLayout: false);
		tabPage_3.ResumeLayout(performLayout: false);
		panel_3.ResumeLayout(performLayout: false);
		panel_4.ResumeLayout(performLayout: false);
		tabControl_1.ResumeLayout(performLayout: false);
		tabPage_4.ResumeLayout(performLayout: false);
		panel_5.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_3).EndInit();
		((ISupportInitialize)dataGridView_4).EndInit();
		panel_6.ResumeLayout(performLayout: false);
		panel_6.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
