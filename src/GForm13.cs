using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAAS.Strategies;
using DAAS.Strategies.Statistical;
using FXCommonObjects;

public sealed class GForm13 : Form
{
	private sealed class Class248
	{
		public GForm13 gform13_0;

		public int int_0;

		internal void method_0()
		{
			ordSide side = ((gform13_0.statisticalStrategy_0.lstPairs[int_0].initialSide == InitialDirection.SellOn1.ToString()) ? ordSide.SELL : ordSide.BUY);
			ordSide side2 = ((!(gform13_0.statisticalStrategy_0.lstPairs[int_0].initialSide == InitialDirection.SellOn1.ToString())) ? ordSide.SELL : ordSide.BUY);
			gform13_0.statisticalStrategy_0.OpenOrders(gform13_0.statisticalStrategy_0.lstPairs[int_0], manual: true, side, side2);
		}
	}

	private sealed class Class249
	{
		public string string_0;

		internal bool method_0(StatisticalPair statisticalPair_0)
		{
			return statisticalPair_0.Comment == string_0;
		}
	}

	private StatisticalStrategy statisticalStrategy_0;

	private List<FXSession> list_0;

	private GClass57 gclass57_0;

	private BindingSource bindingSource_0;

	private BindingSource bindingSource_1;

	private IContainer icontainer_0;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

	private ToolStripMenuItem toolStripMenuItem_1;

	private ToolStripMenuItem toolStripMenuItem_2;

	private ContextMenuStrip contextMenuStrip_1;

	private ToolStripMenuItem toolStripMenuItem_3;

	private ContextMenuStrip contextMenuStrip_2;

	private ToolStripMenuItem toolStripMenuItem_4;

	private ToolStripMenuItem toolStripMenuItem_5;

	private ToolStripMenuItem toolStripMenuItem_6;

	private ToolStripMenuItem toolStripMenuItem_7;

	private ToolStripMenuItem toolStripMenuItem_8;

	private ToolStripMenuItem toolStripMenuItem_9;

	private ToolStripMenuItem toolStripMenuItem_10;

	private ToolStripMenuItem toolStripMenuItem_11;

	private Timer timer_0;

	private ImageList imageList_0;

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

	public DataGridView dataGridView_0;

	private Splitter splitter_2;

	public DataGridView dataGridView_1;

	private Panel panel_4;

	private Label label_0;

	private Label label_1;

	private TabPage tabPage_2;

	public DataGridView dataGridView_2;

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

	private Splitter splitter_3;

	public DataGridView dataGridView_3;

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

	private Panel panel_5;

	private Label label_2;

	private Label label_3;

	private TabPage tabPage_3;

	public ListBox listBox_0;

	private Splitter splitter_4;

	private Panel panel_6;

	private TextBox textBox_0;

	private Label label_4;

	private TabPage tabPage_4;

	private GroupBox groupBox_0;

	private GroupBox groupBox_1;

	private TextBox textBox_1;

	private Label label_5;

	private RichTextBox richTextBox_0;

	private ComboBox comboBox_0;

	private Label label_6;

	private GroupBox groupBox_2;

	private GroupBox groupBox_3;

	private TextBox textBox_2;

	private Label label_7;

	private RichTextBox richTextBox_1;

	private ComboBox comboBox_1;

	private Label label_8;

	private CheckBox checkBox_1;

	private GroupBox groupBox_4;

	private RadioButton radioButton_0;

	private RadioButton radioButton_1;

	private CheckBox checkBox_2;

	private GroupBox groupBox_5;

	public DateTimePicker dateTimePicker_0;

	private Label label_9;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private CheckBox checkBox_5;

	private CheckBox checkBox_6;

	private CheckBox checkBox_7;

	private CheckBox checkBox_8;

	private TextBox textBox_3;

	private Label label_10;

	private GroupBox groupBox_6;

	private NumericUpDown numericUpDown_0;

	private Label label_11;

	private NumericUpDown numericUpDown_1;

	private Label label_12;

	public DateTimePicker dateTimePicker_1;

	public DateTimePicker dateTimePicker_2;

	private Label label_13;

	private Label label_14;

	public DataGridView dataGridView_4;

	private GroupBox groupBox_7;

	private RadioButton radioButton_2;

	private RadioButton radioButton_3;

	private RadioButton radioButton_4;

	private ToolStripMenuItem toolStripMenuItem_12;

	private Button button_4;

	private TextBox textBox_4;

	private Label label_15;

	private Button button_5;

	private TextBox textBox_5;

	private Label label_16;

	private FolderBrowserDialog folderBrowserDialog_0;

	private ToolStripMenuItem toolStripMenuItem_13;

	private NumericUpDown numericUpDown_2;

	private Label label_17;

	private NumericUpDown numericUpDown_3;

	private Label label_18;

	private ToolStripMenuItem toolStripMenuItem_14;

	private ToolStripMenuItem toolStripMenuItem_15;

	private ToolStripMenuItem toolStripMenuItem_16;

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

	private DataGridViewButtonColumn dataGridViewButtonColumn_0;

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

	private DataGridViewButtonColumn dataGridViewButtonColumn_1;

	private ToolStripMenuItem toolStripMenuItem_17;

	private ToolStripMenuItem toolStripMenuItem_18;

	private ToolStripMenuItem toolStripMenuItem_19;

	private CheckBox checkBox_9;

	private Label label_19;

	private Label label_20;

	public DateTimePicker dateTimePicker_3;

	public DateTimePicker dateTimePicker_4;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_0;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_48;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_49;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_50;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_51;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_52;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_53;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_54;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_55;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_56;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_57;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_58;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_59;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_60;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_61;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_62;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_63;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_64;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_65;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_66;

	private Label label_21;

	private NumericUpDown numericUpDown_4;

	private Label label_22;

	private CheckBox checkBox_10;

	public GForm13(StatisticalStrategy statisticalStrategy_1, List<FXSession> list_1, GClass57 gclass57_1)
	{
		list_0 = list_1;
		statisticalStrategy_0 = statisticalStrategy_1;
		gclass57_0 = gclass57_1;
		method_3();
		Text = Class439.smethod_0(-435293695) + statisticalStrategy_1.label;
		method_1();
		GClass30.smethod_10(dataGridView_1);
		GClass30.smethod_10(dataGridView_0);
		GClass30.smethod_10(dataGridView_3);
		GClass30.smethod_10(dataGridView_2);
		DataGridViewComboBoxColumn obj = dataGridView_4.Columns[dataGridViewComboBoxColumn_2.DisplayIndex] as DataGridViewComboBoxColumn;
		obj.Items.Add(Class439.smethod_0(-435408758));
		obj.Items.Add(Class439.smethod_0(-435416498));
		obj.Items.Add(Class439.smethod_0(-435416458));
		obj.Items.Add(Class439.smethod_0(-435416506));
		obj.Items.Add(Class439.smethod_0(-435390404));
		obj.Items.Add(Class439.smethod_0(-435416490));
		bindingSource_0 = new BindingSource();
		bindingSource_1 = new BindingSource();
		bindingSource_0.DataSource = list_1;
		bindingSource_1.DataSource = list_1;
		comboBox_1.DataSource = bindingSource_0;
		comboBox_0.DataSource = bindingSource_1;
		comboBox_1.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_1.ValueMember = Class439.smethod_0(-435369967);
		comboBox_0.DisplayMember = Class439.smethod_0(-435369967);
		comboBox_0.ValueMember = Class439.smethod_0(-435369967);
		if (statisticalStrategy_0 != null)
		{
			checkBox_1.Checked = statisticalStrategy_0.singleSession;
			checkBox_0.Checked = statisticalStrategy_0.autorun;
			Text = statisticalStrategy_0.type.ToString() + Class439.smethod_0(-435368985) + gclass57_0.method_3(Class439.smethod_0(-435358168)) + Class439.smethod_0(-435406247) + statisticalStrategy_0.label + Class439.smethod_0(-435388342) + gclass57_0.method_3(Class439.smethod_0(-435358175)) + Class439.smethod_0(-435406247) + statisticalStrategy_0.connectionsInfo();
			label_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368973)) + Class439.smethod_0(-435356964) + statisticalStrategy_0.SlowSessionName1;
			label_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368973)) + Class439.smethod_0(-435356964) + statisticalStrategy_0.SlowSessionName2;
			label_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369015)) + Class439.smethod_0(-435356964) + statisticalStrategy_0.SlowSessionName1;
			label_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369015)) + Class439.smethod_0(-435356964) + statisticalStrategy_0.SlowSessionName2;
			button_0.Enabled = statisticalStrategy_0.status == StrategyStatus.Stopped;
			button_1.Enabled = statisticalStrategy_0.status == StrategyStatus.Running;
			toolStripMenuItem_10.Enabled = statisticalStrategy_0.status == StrategyStatus.Running;
			toolStripMenuItem_9.Enabled = statisticalStrategy_0.status == StrategyStatus.Running;
			if (statisticalStrategy_0.status == StrategyStatus.Running)
			{
				tabPage_4.smethod_0(bool_0: false);
			}
			comboBox_1.SelectedItem = statisticalStrategy_0.SlowSession1;
			comboBox_0.SelectedItem = statisticalStrategy_0.SlowSession2;
			textBox_3.Text = statisticalStrategy_0.label;
			textBox_2.Text = statisticalStrategy_0.suffix1;
			richTextBox_1.Text = statisticalStrategy_0.Mapping1.Replace(';', '\n');
			textBox_1.Text = statisticalStrategy_0.suffix2;
			richTextBox_0.Text = statisticalStrategy_0.Mapping2.Replace(';', '\n');
			textBox_5.Text = statisticalStrategy_0.HistoryFilesPath1;
			textBox_4.Text = statisticalStrategy_0.HistoryFilesPath2;
			numericUpDown_2.Value = statisticalStrategy_0.UTCOffset1;
			numericUpDown_3.Value = statisticalStrategy_0.UTCOffset2;
			dateTimePicker_2.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, statisticalStrategy_0.TimeToStartTrade.Hours, statisticalStrategy_0.TimeToStartTrade.Minutes, 0);
			dateTimePicker_1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, statisticalStrategy_0.TimeToStopTrade.Hours, statisticalStrategy_0.TimeToStopTrade.Minutes, 0);
			numericUpDown_1.Value = statisticalStrategy_0.MinOrdLifetime;
			numericUpDown_0.Value = statisticalStrategy_0.TradePause;
			numericUpDown_4.Value = statisticalStrategy_0.PauseBtwOpenOrders;
			checkBox_2.Checked = statisticalStrategy_0.UseNewsFilter;
			radioButton_0.Checked = statisticalStrategy_0.NewsAction == 1;
			radioButton_1.Checked = statisticalStrategy_0.NewsAction == 0;
			checkBox_8.Checked = statisticalStrategy_0.CloseOnMonday;
			checkBox_7.Checked = statisticalStrategy_0.CloseOnTuesday;
			checkBox_6.Checked = statisticalStrategy_0.CloseOnWednesday;
			checkBox_5.Checked = statisticalStrategy_0.CloseOnThursday;
			checkBox_4.Checked = statisticalStrategy_0.CloseOnFriday;
			checkBox_3.Checked = statisticalStrategy_0.CloseOnSaturday;
			dateTimePicker_0.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, statisticalStrategy_0.CloseTime.Hours, statisticalStrategy_0.CloseTime.Minutes, 0);
			checkBox_9.Checked = statisticalStrategy_0.recalculateSecondLot;
			checkBox_10.Checked = statisticalStrategy_0.reverseOpen;
			if (statisticalStrategy_0.closeOption == CloseOptions.Disabled)
			{
				radioButton_4.Checked = true;
			}
			if (statisticalStrategy_0.closeOption == CloseOptions.EndOfDay)
			{
				radioButton_3.Checked = true;
			}
			if (statisticalStrategy_0.closeOption == CloseOptions.Profitable)
			{
				radioButton_2.Checked = true;
			}
			dateTimePicker_4.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, statisticalStrategy_0.CloseTimeS.Hours, statisticalStrategy_0.CloseTimeS.Minutes, 0);
			dateTimePicker_3.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, statisticalStrategy_0.CloseTimeF.Hours, statisticalStrategy_0.CloseTimeF.Minutes, 0);
			button_2.Text = ((statisticalStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
			if (statisticalStrategy_0.label != string.Empty)
			{
				GClass30.smethod_4(global::MainForm.string_3 + Class439.smethod_0(-435369029) + statisticalStrategy_0.label, dataGridView_4);
				GClass30.smethod_5(global::MainForm.string_3 + Class439.smethod_0(-435369029) + statisticalStrategy_0.label, dataGridView_4);
			}
			for (int i = 0; i < statisticalStrategy_0.lstPairs.Count; i++)
			{
				if (!dataGridViewComboBoxColumn_0.Items.Contains(statisticalStrategy_0.lstPairs[i].Name1))
				{
					dataGridViewComboBoxColumn_0.Items.Add(statisticalStrategy_0.lstPairs[i].Name1);
				}
				if (!dataGridViewComboBoxColumn_1.Items.Contains(statisticalStrategy_0.lstPairs[i].Name2))
				{
					dataGridViewComboBoxColumn_1.Items.Add(statisticalStrategy_0.lstPairs[i].Name2);
				}
			}
			foreach (StatisticalPair lstPair in statisticalStrategy_0.lstPairs)
			{
				DataGridViewRowCollection rows = dataGridView_4.Rows;
				object[] values = lstPair.SplitInfo();
				rows.Add(values);
			}
			GClass30.smethod_9(dataGridView_1);
			GClass30.smethod_9(dataGridView_3);
			GClass30.smethod_9(dataGridView_0);
			GClass30.smethod_9(dataGridView_2);
			GClass30.smethod_9(dataGridView_4);
			try
			{
				for (int j = 0; j < statisticalStrategy_0.lstOpenedOrders1.Count; j++)
				{
					FXOrder fxorder_ = statisticalStrategy_0.lstOpenedOrders1[j];
					DataGridViewRowCollection rows2 = dataGridView_1.Rows;
					object[] values = fxorder_.smethod_0();
					rows2.Add(values);
				}
			}
			catch (Exception)
			{
			}
			if (statisticalStrategy_0.SlowSessionName1 == string.Empty || statisticalStrategy_0.SlowSessionName2 == string.Empty)
			{
				tabControl_0.SelectedTab = tabPage_4;
			}
		}
		GClass30.smethod_6(toolStripMenuItem_4, dataGridView_4);
		foreach (ToolStripMenuItem dropDownItem in toolStripMenuItem_4.DropDownItems)
		{
			dropDownItem.Click += method_0;
		}
		GClass30.smethod_8(toolStripMenuItem_4, dataGridView_4);
		timer_0.Enabled = true;
		GClass17.smethod_1(button_3);
		button_3.Enabled = false;
	}

	private void method_0(object sender, EventArgs e)
	{
		ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
		toolStripMenuItem.Checked = !toolStripMenuItem.Checked;
		GClass30.smethod_7(dataGridView_4, toolStripMenuItem.Text, toolStripMenuItem.Checked);
	}

	private void method_1()
	{
		checkBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435357974));
		groupBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369079)) + Class439.smethod_0(-435369081);
		groupBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369079)) + Class439.smethod_0(-435369060);
		checkBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369125));
		button_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369135));
		button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369169));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369179));
		tabPage_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369165));
		tabPage_0.Text = gclass57_0.method_3(Class439.smethod_0(-435369207));
		tabPage_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369209));
		label_10.Text = gclass57_0.method_3(Class439.smethod_0(-435358168));
		label_8.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435369081);
		label_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369237)) + Class439.smethod_0(-435369060);
		groupBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369247));
		label_14.Text = gclass57_0.method_3(Class439.smethod_0(-435369217));
		label_13.Text = gclass57_0.method_3(Class439.smethod_0(-435369227));
		label_12.Text = gclass57_0.method_3(Class439.smethod_0(-435369277));
		label_11.Text = gclass57_0.method_3(Class439.smethod_0(-435369255));
		checkBox_9.Text = gclass57_0.method_3(Class439.smethod_0(-435292679));
		groupBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435369326));
		label_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369368));
		groupBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435369326));
		label_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369368));
		groupBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369388));
		groupBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369438));
		checkBox_8.Text = gclass57_0.method_3(Class439.smethod_0(-435369416));
		checkBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435369418));
		checkBox_6.Text = gclass57_0.method_3(Class439.smethod_0(-435369460));
		checkBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435369446));
		checkBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435369456));
		checkBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435368466));
		label_9.Text = gclass57_0.method_3(Class439.smethod_0(-435368476));
		checkBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368552));
		radioButton_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368554));
		radioButton_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368596));
		tabPage_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368592));
		tabPage_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368626));
		label_4.Text = gclass57_0.method_3(Class439.smethod_0(-435368636));
		groupBox_7.Text = gclass57_0.method_3(Class439.smethod_0(-435292681));
		radioButton_4.Text = gclass57_0.method_3(Class439.smethod_0(-435292723));
		radioButton_3.Text = gclass57_0.method_3(Class439.smethod_0(-435292709));
		radioButton_2.Text = gclass57_0.method_3(Class439.smethod_0(-435292719));
		dataGridViewCheckBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368514));
		dataGridViewComboBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839)) + Class439.smethod_0(-435369081);
		dataGridViewComboBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_48.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355377)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_49.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355377)) + Class439.smethod_0(-435369060);
		dataGridViewComboBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368661));
		dataGridViewTextBoxColumn_52.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355373)) + Class439.smethod_0(-435292753);
		dataGridViewTextBoxColumn_53.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355417));
		dataGridViewComboBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355395));
		dataGridViewTextBoxColumn_54.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435355445));
		dataGridViewTextBoxColumn_55.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435292742));
		dataGridViewTextBoxColumn_56.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368723)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_57.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368723)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_58.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_59.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435292752));
		dataGridViewTextBoxColumn_60.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435292786));
		dataGridViewTextBoxColumn_62.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435292796));
		dataGridViewTextBoxColumn_63.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435292782));
		dataGridViewTextBoxColumn_64.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435292824));
		dataGridViewTextBoxColumn_65.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368821)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_66.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368821)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_38.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_39.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_40.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_41.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_42.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_43.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_44.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_45.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_46.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_47.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
		dataGridViewTextBoxColumn_28.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368801));
		dataGridViewTextBoxColumn_29.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368811));
		dataGridViewTextBoxColumn_30.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435358146));
		dataGridViewTextBoxColumn_31.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861));
		dataGridViewTextBoxColumn_32.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368839));
		dataGridViewTextBoxColumn_33.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368749));
		dataGridViewTextBoxColumn_34.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368841));
		dataGridViewTextBoxColumn_35.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368883));
		dataGridViewTextBoxColumn_36.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368869));
		dataGridViewTextBoxColumn_37.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368879));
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
		toolStripMenuItem_4.Text = gclass57_0.method_3(Class439.smethod_0(-435368951));
		toolStripMenuItem_5.Text = gclass57_0.method_3(Class439.smethod_0(-435368953));
		toolStripMenuItem_6.Text = gclass57_0.method_3(Class439.smethod_0(-435292826));
		toolStripMenuItem_7.Text = gclass57_0.method_3(Class439.smethod_0(-435292804));
		toolStripMenuItem_8.Text = gclass57_0.method_3(Class439.smethod_0(-435367967));
		toolStripMenuItem_9.Text = gclass57_0.method_3(Class439.smethod_0(-435367937));
		toolStripMenuItem_10.Text = gclass57_0.method_3(Class439.smethod_0(-435367947));
		toolStripMenuItem_11.Text = gclass57_0.method_3(Class439.smethod_0(-435367997));
		toolStripMenuItem_13.Text = gclass57_0.method_3(Class439.smethod_0(-435292854));
		toolStripMenuItem_12.Text = gclass57_0.method_3(Class439.smethod_0(-435292864));
		toolStripMenuItem_17.Text = gclass57_0.method_3(Class439.smethod_0(-435292834));
		toolStripMenuItem_18.Text = gclass57_0.method_3(Class439.smethod_0(-435292844));
		toolStripMenuItem_19.Text = gclass57_0.method_3(Class439.smethod_0(-435292894));
		toolStripMenuItem_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368019));
		toolStripMenuItem_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368005));
		toolStripMenuItem_1.Text = gclass57_0.method_3(Class439.smethod_0(-435368015));
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		if (comboBox_1.SelectedItem == null)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368095), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (comboBox_0.SelectedItem == null && !checkBox_1.Checked)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368085)) + Class439.smethod_0(-435368075), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (comboBox_1.smethod_10())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368065)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (!checkBox_1.Checked && comboBox_0.smethod_10())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368065)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (GClass30.smethod_1(textBox_3.Text))
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368103)), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		statisticalStrategy_0.singleSession = checkBox_1.Checked;
		statisticalStrategy_0.autorun = checkBox_0.Checked;
		statisticalStrategy_0.label = textBox_3.Text;
		statisticalStrategy_0.UseNewsFilter = checkBox_2.Checked;
		statisticalStrategy_0.NewsAction = (radioButton_0.Checked ? 1 : 0);
		if (radioButton_4.Checked)
		{
			statisticalStrategy_0.closeOption = CloseOptions.Disabled;
		}
		if (radioButton_3.Checked)
		{
			statisticalStrategy_0.closeOption = CloseOptions.EndOfDay;
		}
		if (radioButton_2.Checked)
		{
			statisticalStrategy_0.closeOption = CloseOptions.Profitable;
		}
		if (statisticalStrategy_0.singleSession)
		{
			statisticalStrategy_0.SlowSession1 = (FXSession)comboBox_1.SelectedItem;
			statisticalStrategy_0.SlowSessionName1 = statisticalStrategy_0.SlowSession1.SessionName;
			statisticalStrategy_0.SlowSession2 = (FXSession)comboBox_1.SelectedItem;
			statisticalStrategy_0.SlowSessionName2 = statisticalStrategy_0.SlowSession1.SessionName;
			statisticalStrategy_0.Mapping1 = richTextBox_1.Text.Replace('\n', ';');
			statisticalStrategy_0.suffix1 = textBox_2.Text;
			statisticalStrategy_0.Mapping2 = richTextBox_1.Text.Replace('\n', ';');
			statisticalStrategy_0.suffix2 = textBox_2.Text;
			statisticalStrategy_0.HistoryFilesPath1 = textBox_5.Text;
			statisticalStrategy_0.HistoryFilesPath2 = textBox_5.Text;
			statisticalStrategy_0.UTCOffset1 = (int)numericUpDown_2.Value;
			statisticalStrategy_0.UTCOffset2 = (int)numericUpDown_2.Value;
		}
		else
		{
			statisticalStrategy_0.SlowSession1 = (FXSession)comboBox_1.SelectedItem;
			statisticalStrategy_0.SlowSessionName1 = statisticalStrategy_0.SlowSession1.SessionName;
			statisticalStrategy_0.SlowSession2 = (FXSession)comboBox_0.SelectedItem;
			statisticalStrategy_0.SlowSessionName2 = statisticalStrategy_0.SlowSession2.SessionName;
			statisticalStrategy_0.Mapping1 = richTextBox_1.Text.Replace('\n', ';');
			statisticalStrategy_0.suffix1 = textBox_2.Text;
			statisticalStrategy_0.Mapping2 = richTextBox_0.Text.Replace('\n', ';');
			statisticalStrategy_0.suffix2 = textBox_1.Text;
			statisticalStrategy_0.HistoryFilesPath1 = textBox_5.Text;
			statisticalStrategy_0.HistoryFilesPath2 = textBox_4.Text;
			statisticalStrategy_0.UTCOffset1 = (int)numericUpDown_2.Value;
			statisticalStrategy_0.UTCOffset2 = (int)numericUpDown_3.Value;
		}
		statisticalStrategy_0.CreateMappingList(statisticalStrategy_0.MappingList1, statisticalStrategy_0.Mapping1);
		statisticalStrategy_0.CreateMappingList(statisticalStrategy_0.MappingList2, statisticalStrategy_0.Mapping2);
		statisticalStrategy_0.TimeToStartTrade = new TimeSpan(0, dateTimePicker_2.Value.Hour, dateTimePicker_2.Value.Minute, 0);
		statisticalStrategy_0.TimeToStopTrade = new TimeSpan(0, dateTimePicker_1.Value.Hour, dateTimePicker_1.Value.Minute, 0);
		statisticalStrategy_0.MinOrdLifetime = (int)numericUpDown_1.Value;
		statisticalStrategy_0.TradePause = (int)numericUpDown_0.Value;
		statisticalStrategy_0.PauseBtwOpenOrders = (int)numericUpDown_4.Value;
		statisticalStrategy_0.UseNewsFilter = checkBox_2.Checked;
		statisticalStrategy_0.NewsAction = (radioButton_0.Checked ? 1 : 0);
		statisticalStrategy_0.CloseOnMonday = checkBox_8.Checked;
		statisticalStrategy_0.CloseOnTuesday = checkBox_7.Checked;
		statisticalStrategy_0.CloseOnWednesday = checkBox_6.Checked;
		statisticalStrategy_0.CloseOnThursday = checkBox_5.Checked;
		statisticalStrategy_0.CloseOnFriday = checkBox_4.Checked;
		statisticalStrategy_0.CloseOnSaturday = checkBox_3.Checked;
		statisticalStrategy_0.CloseTime = new TimeSpan(0, dateTimePicker_0.Value.Hour, dateTimePicker_0.Value.Minute, 0);
		statisticalStrategy_0.recalculateSecondLot = checkBox_9.Checked;
		statisticalStrategy_0.reverseOpen = checkBox_10.Checked;
		statisticalStrategy_0.CloseTimeS = new TimeSpan(0, dateTimePicker_4.Value.Hour, dateTimePicker_4.Value.Minute, 0);
		statisticalStrategy_0.CloseTimeF = new TimeSpan(0, dateTimePicker_3.Value.Hour, dateTimePicker_3.Value.Minute, 0);
		GClass17.smethod_1(button_3);
		button_3.Enabled = false;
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

	private void checkBox_10_CheckedChanged(object sender, EventArgs e)
	{
		button_3.Enabled = true;
		GClass17.smethod_0(button_3);
	}

	private void toolStripMenuItem_0_Click(object sender, EventArgs e)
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

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < listBox_0.Items.Count; i++)
		{
			listBox_0.SetSelected(i, value: true);
		}
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435342881)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			Task.Factory.StartNew(method_4);
		}
	}

	private void toolStripMenuItem_6_Click(object sender, EventArgs e)
	{
		StatisticalPair statisticalPair = new StatisticalPair();
		DataGridViewRowCollection rows = dataGridView_4.Rows;
		object[] values = statisticalPair.SplitInfo();
		rows.Add(values);
		statisticalStrategy_0.lstPairs.Add(statisticalPair);
	}

	private void toolStripMenuItem_7_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435292872)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		try
		{
			if (dataGridView_4.SelectedRows.Count != 0)
			{
				int index = dataGridView_4.SelectedRows[0].Index;
				dataGridView_4.Rows.RemoveAt(index);
				statisticalStrategy_0.lstPairs.RemoveAt(index);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368278)) + Class439.smethod_0(-435368288) + gclass57_0.method_3(Class439.smethod_0(-435357058)) + Class439.smethod_0(-435368263) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void checkBox_1_CheckedChanged(object sender, EventArgs e)
	{
		groupBox_0.Visible = !checkBox_1.Checked;
		checkBox_10_CheckedChanged(sender, e);
		button_3.Enabled = true;
		GClass17.smethod_0(button_3);
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		if (statisticalStrategy_0.status == StrategyStatus.Running)
		{
			statisticalStrategy_0.stop();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369001));
			button_1.Enabled = false;
			toolStripMenuItem_10.Enabled = false;
			toolStripMenuItem_9.Enabled = false;
			button_0.Enabled = true;
			tabPage_4.smethod_0(bool_0: true);
			dataGridViewTextBoxColumn_59.ReadOnly = false;
			dataGridViewTextBoxColumn_60.ReadOnly = false;
			dataGridViewTextBoxColumn_61.ReadOnly = false;
			dataGridViewTextBoxColumn_58.ReadOnly = false;
		}
		else if (statisticalStrategy_0.status == StrategyStatus.Stopped && (!button_3.Enabled || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368374)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes) && statisticalStrategy_0.CheckSetup(silent: false))
		{
			statisticalStrategy_0.start();
			button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435369043));
			button_0.Enabled = false;
			button_1.Enabled = true;
			toolStripMenuItem_10.Enabled = true;
			toolStripMenuItem_9.Enabled = true;
			tabPage_4.smethod_0(bool_0: false);
			dataGridViewTextBoxColumn_59.ReadOnly = true;
			dataGridViewTextBoxColumn_60.ReadOnly = true;
			dataGridViewTextBoxColumn_61.ReadOnly = true;
			dataGridViewTextBoxColumn_58.ReadOnly = true;
		}
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368422)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			statisticalStrategy_0.WriteLog(Class439.smethod_0(-435368432));
			statisticalStrategy_0.lstOpenedOrders1.Clear();
			statisticalStrategy_0.lstOpenedOrders2.Clear();
			statisticalStrategy_0.NewOrder = true;
		}
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368436)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
		{
			if (statisticalStrategy_0.status != 0)
			{
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				Task.Run((Action)method_5);
			}
		}
	}

	private void button_5_Click(object sender, EventArgs e)
	{
		if (folderBrowserDialog_0.ShowDialog() == DialogResult.OK)
		{
			if (sender == button_5)
			{
				textBox_5.Text = folderBrowserDialog_0.SelectedPath;
			}
			else
			{
				textBox_4.Text = folderBrowserDialog_0.SelectedPath;
			}
		}
	}

	private void dataGridView_4_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (statisticalStrategy_0 == null || e.ColumnIndex > dataGridViewTextBoxColumn_61.DisplayIndex)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= statisticalStrategy_0.lstPairs.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewComboBoxColumn_0.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].Name1 = dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewComboBoxColumn_1.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].Name2 = dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_48.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].Lots1 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
				if (statisticalStrategy_0.recalculateSecondLot)
				{
					dataGridView_4.Rows[rowIndex].Cells[dataGridViewTextBoxColumn_49.DisplayIndex].Value = Math.Round(statisticalStrategy_0.CalcLot(statisticalStrategy_0.lstPairs[num].Lots1, statisticalStrategy_0.lstPairs[num].Name1, statisticalStrategy_0.lstPairs[num].Name2), 2);
				}
			}
			if (columnIndex == dataGridViewTextBoxColumn_49.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].Lots2 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_2.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].Digits = int.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_50.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].StopLoss = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_51.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].TakeProfit = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_52.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].MinProfit = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_53.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].TrailingStep = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_3.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].TrailingUnits = dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
			if (columnIndex == dataGridViewTextBoxColumn_54.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].OrderLifeTime = int.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_55.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].StrongCorr = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_56.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].MaxSpreadSlow1 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_57.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].MaxSpreadSlow2 = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_58.DisplayIndex)
			{
				Class249 @class = new Class249();
				@class.string_0 = dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString();
				if (statisticalStrategy_0.lstPairs.Exists(@class.method_0))
				{
					dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value = @class.string_0 + Class439.smethod_0(-435368266);
				}
				statisticalStrategy_0.lstPairs[num].Comment = ((dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value == null) ? string.Empty : dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_59.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].CorrelationPeriod = int.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_60.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].MAPeriod = int.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_61.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].SpreadSTD = double.Parse(dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewComboBoxColumn_4.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].initialSide = dataGridView_4.Rows[rowIndex].Cells[columnIndex].Value.ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406247) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void dataGridView_4_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
	{
		if (dataGridView_4.CurrentCellAddress.X == dataGridViewComboBoxColumn_0.DisplayIndex || dataGridView_4.CurrentCellAddress.X == dataGridViewComboBoxColumn_1.DisplayIndex)
		{
			ComboBox comboBox = (ComboBox)e.Control;
			if (comboBox != null)
			{
				comboBox.DropDownStyle = ComboBoxStyle.DropDown;
			}
		}
	}

	private void dataGridView_4_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
	{
		DataGridViewComboBoxColumn dataGridViewComboBoxColumn = ((e.ColumnIndex == dataGridViewComboBoxColumn_0.DisplayIndex) ? dataGridViewComboBoxColumn_0 : dataGridViewComboBoxColumn_1);
		if ((e.ColumnIndex == dataGridViewComboBoxColumn_0.DisplayIndex || e.ColumnIndex == dataGridViewComboBoxColumn_1.DisplayIndex) && !dataGridViewComboBoxColumn.Items.Contains(e.FormattedValue))
		{
			dataGridViewComboBoxColumn.Items.Add(e.FormattedValue);
		}
	}

	private void dataGridView_4_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (statisticalStrategy_0 == null)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= statisticalStrategy_0.lstPairs.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewCheckBoxColumn_0.DisplayIndex)
			{
				statisticalStrategy_0.lstPairs[num].Enabled = Convert.ToBoolean(dataGridView_4.Rows[e.RowIndex].Cells[dataGridViewCheckBoxColumn_0.DisplayIndex].EditedFormattedValue);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406277) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void toolStripMenuItem_13_Click(object sender, EventArgs e)
	{
	}

	private void toolStripMenuItem_15_Click(object sender, EventArgs e)
	{
		if (statisticalStrategy_0 != null && dataGridView_4.SelectedRows.Count != 0)
		{
			int index = dataGridView_4.SelectedRows[0].Index;
			if (index < statisticalStrategy_0.lstPairs.Count && index >= 0)
			{
				new GForm38((sender == toolStripMenuItem_14) ? statisticalStrategy_0.lstPairs[index].history1 : statisticalStrategy_0.lstPairs[index].history2).Show();
			}
		}
	}

	private void toolStripMenuItem_16_Click(object sender, EventArgs e)
	{
		if (statisticalStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435331595)), gclass57_0.method_3(Class439.smethod_0(-435356936)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			if (statisticalStrategy_0 == null || dataGridView_4.SelectedRows.Count == 0)
			{
				return;
			}
			int index = dataGridView_4.SelectedRows[0].Index;
			if (index < statisticalStrategy_0.lstPairs.Count && index >= 0)
			{
				GForm29 gForm = new GForm29(statisticalStrategy_0.lstPairs[index]);
				if (!gForm.bool_0)
				{
					gForm.Show();
				}
			}
		}
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (statisticalStrategy_0.status == StrategyStatus.Running && textBox_3.Enabled)
		{
			tabPage_4.smethod_0(bool_0: false);
		}
		if (statisticalStrategy_0.status == StrategyStatus.Stopped && !textBox_3.Enabled)
		{
			tabPage_4.smethod_0(bool_0: true);
		}
		string text = ((statisticalStrategy_0.status == StrategyStatus.Running) ? gclass57_0.method_3(Class439.smethod_0(-435369043)) : gclass57_0.method_3(Class439.smethod_0(-435369001)));
		if (button_2.Text != text)
		{
			button_2.Text = text;
		}
		for (int i = 0; i < statisticalStrategy_0.lstPairs.Count; i++)
		{
			try
			{
				if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Value == null || dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Value.ToString() != statisticalStrategy_0.lstPairs[i].CurrCorrelation.ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_62.DisplayIndex].Value = statisticalStrategy_0.lstPairs[i].CurrCorrelation.ToString(Class439.smethod_0(-435391441));
				}
				if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_63.DisplayIndex].Value == null || dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_63.DisplayIndex].Value.ToString() != statisticalStrategy_0.lstPairs[i].MinCorrelation.ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_63.DisplayIndex].Value = statisticalStrategy_0.lstPairs[i].MinCorrelation.ToString(Class439.smethod_0(-435391441));
				}
				if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_64.DisplayIndex].Value == null || dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_64.DisplayIndex].Value.ToString() != statisticalStrategy_0.lstPairs[i].MaxCorrelation.ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_64.DisplayIndex].Value = statisticalStrategy_0.lstPairs[i].MaxCorrelation.ToString(Class439.smethod_0(-435391441));
				}
				if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_65.DisplayIndex].Value == null || dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_65.DisplayIndex].Value.ToString() != statisticalStrategy_0.lstPairs[i].CurrSpreadSlow1.ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_65.DisplayIndex].Value = statisticalStrategy_0.lstPairs[i].CurrSpreadSlow1.ToString(Class439.smethod_0(-435409158));
				}
				if (dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_66.DisplayIndex].Value == null || dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_66.DisplayIndex].Value.ToString() != statisticalStrategy_0.lstPairs[i].CurrSpreadSlow2.ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_66.DisplayIndex].Value = statisticalStrategy_0.lstPairs[i].CurrSpreadSlow2.ToString(Class439.smethod_0(-435409158));
				}
				object value = dataGridView_4.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value;
				if (value.ToString() == Class439.smethod_0(-435404838) && !statisticalStrategy_0.lstPairs[i].Enabled)
				{
					dataGridView_4.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value = Class439.smethod_0(-435404847);
				}
				else if (value.ToString() == Class439.smethod_0(-435404847) && statisticalStrategy_0.lstPairs[i].Enabled)
				{
					dataGridView_4.Rows[i].Cells[dataGridViewCheckBoxColumn_0.Index].Value = Class439.smethod_0(-435404838);
				}
				if (statisticalStrategy_0.lstPairs[i].MaxSpreadSlow1 > 0.0 && statisticalStrategy_0.lstPairs[i].CurrSpreadSlow1 > statisticalStrategy_0.lstPairs[i].MaxSpreadSlow1 && dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Style.BackColor != Color.Red)
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Style.BackColor = Color.Red;
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Style.SelectionBackColor = Color.Red;
				}
				if ((statisticalStrategy_0.lstPairs[i].CurrSpreadSlow1 <= statisticalStrategy_0.lstPairs[i].MaxSpreadSlow1 || statisticalStrategy_0.lstPairs[i].MaxSpreadSlow1 < 0.0) && dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Style.BackColor != Color.White)
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Style.BackColor = Color.White;
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_56.DisplayIndex].Style.SelectionBackColor = SystemColors.Highlight;
				}
				if (statisticalStrategy_0.lstPairs[i].MaxSpreadSlow2 > 0.0 && statisticalStrategy_0.lstPairs[i].CurrSpreadSlow2 > statisticalStrategy_0.lstPairs[i].MaxSpreadSlow2 && dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Style.BackColor != Color.Red)
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Style.BackColor = Color.Red;
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Style.SelectionBackColor = Color.Red;
				}
				if ((statisticalStrategy_0.lstPairs[i].CurrSpreadSlow2 <= statisticalStrategy_0.lstPairs[i].MaxSpreadSlow2 || statisticalStrategy_0.lstPairs[i].MaxSpreadSlow2 < 0.0) && dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Style.BackColor != Color.White)
				{
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Style.BackColor = Color.White;
					dataGridView_4.Rows[i].Cells[dataGridViewTextBoxColumn_57.DisplayIndex].Style.SelectionBackColor = SystemColors.Highlight;
				}
			}
			catch (Exception)
			{
			}
		}
		method_2(1);
		method_2(2);
		statisticalStrategy_0.NewOrder = false;
		GClass30.smethod_11(listBox_0, statisticalStrategy_0.ActivityLog);
	}

	private bool method_2(int int_0)
	{
		DataGridView dataGridView = null;
		DataGridView dataGridView2 = null;
		List<FXOrder> list = null;
		List<FXOrder> list2 = null;
		DataGridViewTextBoxColumn dataGridViewTextBoxColumn = null;
		FXSession fxsession_;
		if (int_0 == 1)
		{
			dataGridView = dataGridView_1;
			dataGridView2 = dataGridView_3;
			list = statisticalStrategy_0.lstOpenedOrders1;
			list2 = statisticalStrategy_0.lstHistoryOrders1;
			dataGridViewTextBoxColumn = dataGridViewTextBoxColumn_47;
			fxsession_ = statisticalStrategy_0.SlowSession1;
		}
		else
		{
			dataGridView = dataGridView_0;
			dataGridView2 = dataGridView_2;
			list = statisticalStrategy_0.lstOpenedOrders2;
			list2 = statisticalStrategy_0.lstHistoryOrders2;
			dataGridViewTextBoxColumn = dataGridViewTextBoxColumn_37;
			fxsession_ = statisticalStrategy_0.SlowSession2;
		}
		if (statisticalStrategy_0 != null)
		{
			try
			{
				if (dataGridView.RowCount != list.Count || dataGridView2.RowCount != list2.Count || statisticalStrategy_0.NewOrder)
				{
					dataGridView.RowCount = 0;
					try
					{
						for (int i = 0; i < list.Count; i++)
						{
							FXOrder fxorder_ = list[i];
							DataGridViewRowCollection rows = dataGridView.Rows;
							object[] values = fxorder_.smethod_2();
							rows.Add(values);
						}
					}
					catch (Exception)
					{
					}
					int num = list2.Count - dataGridView2.RowCount;
					try
					{
						for (int num2 = num; num2 > 0; num2--)
						{
							DataGridViewRowCollection rows2 = dataGridView2.Rows;
							object[] values = list2[list2.Count - num2].smethod_3();
							rows2.Insert(0, values);
						}
					}
					catch (Exception)
					{
					}
				}
				try
				{
					for (int j = 0; j < list.Count; j++)
					{
						_ = list[j];
						list[j].smethod_5(fxsession_, 1.0);
						double num3 = list[j].Profit + list[j].Comission;
						if (num3.ToString(Class439.smethod_0(-435391441)) != dataGridView.Rows[j].Cells[dataGridViewTextBoxColumn.DisplayIndex].Value.ToString())
						{
							dataGridView.Rows[j].Cells[dataGridViewTextBoxColumn.DisplayIndex].Value = num3.ToString(Class439.smethod_0(-435391441));
						}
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

	private void toolStripMenuItem_10_Click(object sender, EventArgs e)
	{
		if (!statisticalStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (statisticalStrategy_0.status != 0)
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
			int rowIndex = dataGridView_4.CurrentCell.RowIndex;
			if (rowIndex < statisticalStrategy_0.lstPairs.Count && rowIndex >= 0)
			{
				StatisticalPair statisticalPair = statisticalStrategy_0.lstPairs[rowIndex];
				if (!statisticalPair.ProcessingOrder1 && !statisticalPair.ProcessingOrder2)
				{
					statisticalStrategy_0.WriteLog(Class439.smethod_0(-435368414) + statisticalPair.GetDescription() + Class439.smethod_0(-435371746));
					statisticalStrategy_0.lstPairs[rowIndex].CloseAll = true;
					statisticalStrategy_0.CheckForCloseAll(statisticalStrategy_0.lstPairs[rowIndex]);
				}
			}
		}
	}

	private void toolStripMenuItem_9_Click(object sender, EventArgs e)
	{
		Class248 @class = new Class248();
		@class.gform13_0 = this;
		if (!statisticalStrategy_0.AllConnected())
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368384)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (statisticalStrategy_0.status != 0)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368354)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (dataGridView_4.SelectedRows.Count != 0)
		{
			_ = dataGridView_4.SelectedRows[0].Index;
			@class.int_0 = dataGridView_4.CurrentCell.RowIndex;
			if (@class.int_0 < statisticalStrategy_0.lstPairs.Count && @class.int_0 >= 0)
			{
				Task.Run((Action)@class.method_0);
			}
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
		if (sourceControl == dataGridView_1)
		{
			if (dataGridView_1.SelectedRows.Count == 0)
			{
				return;
			}
			index = dataGridView_1.SelectedRows[0].Index;
			list = statisticalStrategy_0.lstOpenedOrders1;
			dataGridView = dataGridView_1;
		}
		if (sourceControl == dataGridView_0)
		{
			if (dataGridView_0.SelectedRows.Count == 0)
			{
				return;
			}
			index = dataGridView_0.SelectedRows[0].Index;
			list = statisticalStrategy_0.lstOpenedOrders2;
			dataGridView = dataGridView_0;
		}
		dataGridView.Rows.RemoveAt(index);
		list.RemoveAt(index);
	}

	private void toolStripMenuItem_17_Click(object sender, EventArgs e)
	{
		if (statisticalStrategy_0 == null)
		{
			return;
		}
		if (statisticalStrategy_0.status != StrategyStatus.Stopped)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435372116)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			if (dataGridView_4.SelectedRows.Count == 0)
			{
				return;
			}
			int index = dataGridView_4.SelectedRows[0].Index;
			if (index < statisticalStrategy_0.lstPairs.Count && index >= 0 && MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435292874)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
			{
				if (!statisticalStrategy_0.lstPairs[index].history1.LoadBarsFromFile(statisticalStrategy_0.HistoryFilesPath1 + Class439.smethod_0(-435380371) + statisticalStrategy_0.lstPairs[index].Name1 + Class439.smethod_0(-435319511), statisticalStrategy_0.UTCOffset1))
				{
					MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435292916)) + Class439.smethod_0(-435356964) + statisticalStrategy_0.lstPairs[index].Name1, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (!statisticalStrategy_0.lstPairs[index].history2.LoadBarsFromFile(statisticalStrategy_0.HistoryFilesPath2 + Class439.smethod_0(-435380371) + statisticalStrategy_0.lstPairs[index].Name2 + Class439.smethod_0(-435319511), statisticalStrategy_0.UTCOffset2))
				{
					MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435292916)) + Class439.smethod_0(-435356964) + statisticalStrategy_0.lstPairs[index].Name2, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				statisticalStrategy_0.lstPairs[index].history1.symbolName = statisticalStrategy_0.lstPairs[index].Name1;
				statisticalStrategy_0.lstPairs[index].history2.symbolName = statisticalStrategy_0.lstPairs[index].Name2;
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435292902)), gclass57_0.method_3(Class439.smethod_0(-435356936)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	private void toolStripMenuItem_19_Click(object sender, EventArgs e)
	{
		if (statisticalStrategy_0 != null && dataGridView_4.SelectedRows.Count != 0)
		{
			int index = dataGridView_4.SelectedRows[0].Index;
			if (index < statisticalStrategy_0.lstPairs.Count && index >= 0 && MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435292912)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
			{
				statisticalStrategy_0.lstPairs[index].history1.bars.Clear();
				statisticalStrategy_0.lstPairs[index].history2.bars.Clear();
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435292902)), gclass57_0.method_3(Class439.smethod_0(-435356936)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	private void toolStripMenuItem_18_Click(object sender, EventArgs e)
	{
		if (statisticalStrategy_0 == null)
		{
			return;
		}
		if (statisticalStrategy_0.status != StrategyStatus.Stopped)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435372116)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			if (dataGridView_4.SelectedRows.Count == 0)
			{
				return;
			}
			int index = dataGridView_4.SelectedRows[0].Index;
			if (index < statisticalStrategy_0.lstPairs.Count && index >= 0 && MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435292874)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
			{
				Cursor.Current = Cursors.WaitCursor;
				if (!statisticalStrategy_0.lstPairs[index].history1.loadBarsFromServer(statisticalStrategy_0.lstPairs[index].Name1))
				{
					Cursor.Current = Cursors.Default;
					MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435292916)) + Class439.smethod_0(-435356964) + statisticalStrategy_0.lstPairs[index].Name1, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (!statisticalStrategy_0.lstPairs[index].history2.loadBarsFromServer(statisticalStrategy_0.lstPairs[index].Name2))
				{
					Cursor.Current = Cursors.Default;
					MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435292916)) + Class439.smethod_0(-435356964) + statisticalStrategy_0.lstPairs[index].Name2, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				statisticalStrategy_0.lstPairs[index].history1.symbolName = statisticalStrategy_0.lstPairs[index].Name1;
				statisticalStrategy_0.lstPairs[index].history2.symbolName = statisticalStrategy_0.lstPairs[index].Name2;
				Cursor.Current = Cursors.Default;
				MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435292902)), gclass57_0.method_3(Class439.smethod_0(-435356936)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	private void toolStripMenuItem_5_Click(object sender, EventArgs e)
	{
		if (dataGridView_4.SelectedRows.Count != 0)
		{
			_ = dataGridView_4.SelectedRows[0].Index;
			int rowIndex = dataGridView_4.CurrentCell.RowIndex;
			if (rowIndex < statisticalStrategy_0.lstPairs.Count && rowIndex >= 0)
			{
				StatisticalPair statisticalPair = statisticalStrategy_0.lstPairs[rowIndex];
				statisticalPair.MinCorrelation = 1.0;
				statisticalPair.MaxCorrelation = 0.0;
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

	private void method_3()
	{
		icontainer_0 = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm13));
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		toolStripMenuItem_2 = new ToolStripMenuItem();
		contextMenuStrip_1 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_3 = new ToolStripMenuItem();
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
		toolStripMenuItem_14 = new ToolStripMenuItem();
		toolStripMenuItem_15 = new ToolStripMenuItem();
		toolStripMenuItem_16 = new ToolStripMenuItem();
		toolStripMenuItem_13 = new ToolStripMenuItem();
		toolStripMenuItem_17 = new ToolStripMenuItem();
		toolStripMenuItem_18 = new ToolStripMenuItem();
		toolStripMenuItem_19 = new ToolStripMenuItem();
		timer_0 = new Timer(icontainer_0);
		imageList_0 = new ImageList(icontainer_0);
		panel_0 = new Panel();
		checkBox_0 = new CheckBox();
		button_0 = new Button();
		button_1 = new Button();
		button_2 = new Button();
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
		dataGridViewButtonColumn_0 = new DataGridViewButtonColumn();
		splitter_2 = new Splitter();
		dataGridView_1 = new DataGridView();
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
		dataGridViewButtonColumn_1 = new DataGridViewButtonColumn();
		panel_4 = new Panel();
		label_0 = new Label();
		label_1 = new Label();
		tabPage_2 = new TabPage();
		dataGridView_2 = new DataGridView();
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
		splitter_3 = new Splitter();
		dataGridView_3 = new DataGridView();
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
		panel_5 = new Panel();
		label_2 = new Label();
		label_3 = new Label();
		dataGridView_4 = new DataGridView();
		dataGridViewCheckBoxColumn_0 = new DataGridViewCheckBoxColumn();
		dataGridViewComboBoxColumn_0 = new DataGridViewComboBoxColumn();
		dataGridViewComboBoxColumn_1 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_48 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_49 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_2 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_50 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_51 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_52 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_53 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_3 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_54 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_55 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_56 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_57 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_58 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_4 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_59 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_60 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_61 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_62 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_63 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_64 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_65 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_66 = new DataGridViewTextBoxColumn();
		tabPage_3 = new TabPage();
		listBox_0 = new ListBox();
		splitter_4 = new Splitter();
		panel_6 = new Panel();
		textBox_0 = new TextBox();
		label_4 = new Label();
		tabPage_4 = new TabPage();
		groupBox_7 = new GroupBox();
		label_19 = new Label();
		label_20 = new Label();
		dateTimePicker_3 = new DateTimePicker();
		dateTimePicker_4 = new DateTimePicker();
		radioButton_2 = new RadioButton();
		radioButton_3 = new RadioButton();
		radioButton_4 = new RadioButton();
		groupBox_0 = new GroupBox();
		numericUpDown_3 = new NumericUpDown();
		label_18 = new Label();
		button_4 = new Button();
		textBox_4 = new TextBox();
		label_15 = new Label();
		groupBox_1 = new GroupBox();
		textBox_1 = new TextBox();
		label_5 = new Label();
		richTextBox_0 = new RichTextBox();
		comboBox_0 = new ComboBox();
		label_6 = new Label();
		groupBox_2 = new GroupBox();
		numericUpDown_2 = new NumericUpDown();
		label_17 = new Label();
		button_5 = new Button();
		textBox_5 = new TextBox();
		label_16 = new Label();
		groupBox_3 = new GroupBox();
		textBox_2 = new TextBox();
		label_7 = new Label();
		richTextBox_1 = new RichTextBox();
		comboBox_1 = new ComboBox();
		label_8 = new Label();
		checkBox_1 = new CheckBox();
		groupBox_4 = new GroupBox();
		groupBox_5 = new GroupBox();
		dateTimePicker_0 = new DateTimePicker();
		label_9 = new Label();
		checkBox_3 = new CheckBox();
		checkBox_4 = new CheckBox();
		checkBox_5 = new CheckBox();
		checkBox_6 = new CheckBox();
		checkBox_7 = new CheckBox();
		checkBox_8 = new CheckBox();
		textBox_3 = new TextBox();
		label_10 = new Label();
		groupBox_6 = new GroupBox();
		label_21 = new Label();
		numericUpDown_4 = new NumericUpDown();
		label_22 = new Label();
		checkBox_9 = new CheckBox();
		radioButton_0 = new RadioButton();
		radioButton_1 = new RadioButton();
		numericUpDown_0 = new NumericUpDown();
		checkBox_2 = new CheckBox();
		label_11 = new Label();
		numericUpDown_1 = new NumericUpDown();
		label_12 = new Label();
		dateTimePicker_1 = new DateTimePicker();
		dateTimePicker_2 = new DateTimePicker();
		label_13 = new Label();
		label_14 = new Label();
		folderBrowserDialog_0 = new FolderBrowserDialog();
		checkBox_10 = new CheckBox();
		contextMenuStrip_0.SuspendLayout();
		contextMenuStrip_1.SuspendLayout();
		contextMenuStrip_2.SuspendLayout();
		panel_0.SuspendLayout();
		tabControl_0.SuspendLayout();
		tabPage_0.SuspendLayout();
		panel_1.SuspendLayout();
		panel_2.SuspendLayout();
		tabControl_1.SuspendLayout();
		tabPage_1.SuspendLayout();
		panel_3.SuspendLayout();
		((ISupportInitialize)dataGridView_0).BeginInit();
		((ISupportInitialize)dataGridView_1).BeginInit();
		panel_4.SuspendLayout();
		tabPage_2.SuspendLayout();
		((ISupportInitialize)dataGridView_2).BeginInit();
		((ISupportInitialize)dataGridView_3).BeginInit();
		panel_5.SuspendLayout();
		((ISupportInitialize)dataGridView_4).BeginInit();
		tabPage_3.SuspendLayout();
		panel_6.SuspendLayout();
		tabPage_4.SuspendLayout();
		groupBox_7.SuspendLayout();
		groupBox_0.SuspendLayout();
		((ISupportInitialize)numericUpDown_3).BeginInit();
		groupBox_1.SuspendLayout();
		groupBox_2.SuspendLayout();
		((ISupportInitialize)numericUpDown_2).BeginInit();
		groupBox_3.SuspendLayout();
		groupBox_4.SuspendLayout();
		groupBox_5.SuspendLayout();
		groupBox_6.SuspendLayout();
		((ISupportInitialize)numericUpDown_4).BeginInit();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		SuspendLayout();
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[3] { toolStripMenuItem_0, toolStripMenuItem_1, toolStripMenuItem_2 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435347396);
		contextMenuStrip_0.Size = new Size(170, 70);
		toolStripMenuItem_0.Name = Class439.smethod_0(-435347452);
		toolStripMenuItem_0.Size = new Size(169, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435346440);
		toolStripMenuItem_0.Click += toolStripMenuItem_0_Click;
		toolStripMenuItem_1.Name = Class439.smethod_0(-435346496);
		toolStripMenuItem_1.Size = new Size(169, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435346502);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_2.Name = Class439.smethod_0(-435346547);
		toolStripMenuItem_2.Size = new Size(169, 22);
		toolStripMenuItem_2.Text = Class439.smethod_0(-435346591);
		toolStripMenuItem_2.Click += toolStripMenuItem_2_Click;
		contextMenuStrip_1.Items.AddRange(new ToolStripItem[1] { toolStripMenuItem_3 });
		contextMenuStrip_1.Name = Class439.smethod_0(-435342180);
		contextMenuStrip_1.Size = new Size(118, 26);
		toolStripMenuItem_3.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_3.Size = new Size(117, 22);
		toolStripMenuItem_3.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_3.Click += toolStripMenuItem_3_Click;
		contextMenuStrip_2.Items.AddRange(new ToolStripItem[10] { toolStripMenuItem_4, toolStripMenuItem_5, toolStripMenuItem_6, toolStripMenuItem_7, toolStripMenuItem_8, toolStripMenuItem_9, toolStripMenuItem_10, toolStripMenuItem_11, toolStripMenuItem_12, toolStripMenuItem_13 });
		contextMenuStrip_2.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_2.Size = new Size(268, 224);
		toolStripMenuItem_4.Name = Class439.smethod_0(-435342968);
		toolStripMenuItem_4.Size = new Size(267, 22);
		toolStripMenuItem_4.Text = Class439.smethod_0(-435342952);
		toolStripMenuItem_5.Name = Class439.smethod_0(-435342998);
		toolStripMenuItem_5.Size = new Size(267, 22);
		toolStripMenuItem_5.Text = Class439.smethod_0(-435343026);
		toolStripMenuItem_5.Click += toolStripMenuItem_5_Click;
		toolStripMenuItem_6.Name = Class439.smethod_0(-435331330);
		toolStripMenuItem_6.Size = new Size(267, 22);
		toolStripMenuItem_6.Text = Class439.smethod_0(-435343067);
		toolStripMenuItem_6.Click += toolStripMenuItem_6_Click;
		toolStripMenuItem_7.Name = Class439.smethod_0(-435331378);
		toolStripMenuItem_7.Size = new Size(267, 22);
		toolStripMenuItem_7.Text = Class439.smethod_0(-435343081);
		toolStripMenuItem_7.Click += toolStripMenuItem_7_Click;
		toolStripMenuItem_8.Name = Class439.smethod_0(-435292946);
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
		toolStripMenuItem_12.DropDownItems.AddRange(new ToolStripItem[3] { toolStripMenuItem_14, toolStripMenuItem_15, toolStripMenuItem_16 });
		toolStripMenuItem_12.Name = Class439.smethod_0(-435292932);
		toolStripMenuItem_12.Size = new Size(267, 22);
		toolStripMenuItem_12.Text = Class439.smethod_0(-435292963);
		toolStripMenuItem_14.Name = Class439.smethod_0(-435293010);
		toolStripMenuItem_14.Size = new Size(126, 22);
		toolStripMenuItem_14.Text = Class439.smethod_0(-435309660);
		toolStripMenuItem_14.Click += toolStripMenuItem_15_Click;
		toolStripMenuItem_15.Name = Class439.smethod_0(-435293047);
		toolStripMenuItem_15.Size = new Size(126, 22);
		toolStripMenuItem_15.Text = Class439.smethod_0(-435309672);
		toolStripMenuItem_15.Click += toolStripMenuItem_15_Click;
		toolStripMenuItem_16.Name = Class439.smethod_0(-435293080);
		toolStripMenuItem_16.Size = new Size(126, 22);
		toolStripMenuItem_16.Text = Class439.smethod_0(-435293106);
		toolStripMenuItem_16.Click += toolStripMenuItem_16_Click;
		toolStripMenuItem_13.DropDownItems.AddRange(new ToolStripItem[3] { toolStripMenuItem_17, toolStripMenuItem_18, toolStripMenuItem_19 });
		toolStripMenuItem_13.Name = Class439.smethod_0(-435293089);
		toolStripMenuItem_13.Size = new Size(267, 22);
		toolStripMenuItem_13.Text = Class439.smethod_0(-435293134);
		toolStripMenuItem_13.Click += toolStripMenuItem_13_Click;
		toolStripMenuItem_17.Name = Class439.smethod_0(-435293183);
		toolStripMenuItem_17.Size = new Size(163, 22);
		toolStripMenuItem_17.Text = Class439.smethod_0(-435292187);
		toolStripMenuItem_17.Click += toolStripMenuItem_17_Click;
		toolStripMenuItem_18.Name = Class439.smethod_0(-435292210);
		toolStripMenuItem_18.Size = new Size(163, 22);
		toolStripMenuItem_18.Text = Class439.smethod_0(-435292256);
		toolStripMenuItem_18.Click += toolStripMenuItem_18_Click;
		toolStripMenuItem_19.Name = Class439.smethod_0(-435292277);
		toolStripMenuItem_19.Size = new Size(163, 22);
		toolStripMenuItem_19.Text = Class439.smethod_0(-435292268);
		toolStripMenuItem_19.Click += toolStripMenuItem_19_Click;
		timer_0.Interval = 500;
		timer_0.Tick += timer_0_Tick;
		imageList_0.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(Class439.smethod_0(-435342638));
		imageList_0.TransparentColor = Color.Transparent;
		imageList_0.Images.SetKeyName(0, Class439.smethod_0(-435342657));
		panel_0.Controls.Add(checkBox_0);
		panel_0.Controls.Add(button_0);
		panel_0.Controls.Add(button_1);
		panel_0.Controls.Add(button_2);
		panel_0.Controls.Add(button_3);
		panel_0.Dock = DockStyle.Top;
		panel_0.Location = new Point(0, 0);
		panel_0.Name = Class439.smethod_0(-435386940);
		panel_0.Size = new Size(1333, 38);
		panel_0.TabIndex = 3;
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(389, 12);
		checkBox_0.Name = Class439.smethod_0(-435342536);
		checkBox_0.Size = new Size(110, 17);
		checkBox_0.TabIndex = 5;
		checkBox_0.Text = Class439.smethod_0(-435342584);
		checkBox_0.UseVisualStyleBackColor = true;
		checkBox_0.CheckedChanged += checkBox_10_CheckedChanged;
		checkBox_0.TextChanged += checkBox_10_CheckedChanged;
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
		button_3.Location = new Point(4, 4);
		button_3.Name = Class439.smethod_0(-435342711);
		button_3.Size = new Size(136, 28);
		button_3.TabIndex = 0;
		button_3.Text = Class439.smethod_0(-435363751);
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		tabControl_0.Controls.Add(tabPage_0);
		tabControl_0.Controls.Add(tabPage_3);
		tabControl_0.Controls.Add(tabPage_4);
		tabControl_0.Dock = DockStyle.Fill;
		tabControl_0.Location = new Point(0, 38);
		tabControl_0.Name = Class439.smethod_0(-435342693);
		tabControl_0.SelectedIndex = 0;
		tabControl_0.Size = new Size(1333, 708);
		tabControl_0.TabIndex = 4;
		tabPage_0.Controls.Add(panel_1);
		tabPage_0.Location = new Point(4, 22);
		tabPage_0.Name = Class439.smethod_0(-435342743);
		tabPage_0.Padding = new Padding(3);
		tabPage_0.Size = new Size(1325, 682);
		tabPage_0.TabIndex = 2;
		tabPage_0.Text = Class439.smethod_0(-435342723);
		tabPage_0.UseVisualStyleBackColor = true;
		panel_1.Controls.Add(splitter_0);
		panel_1.Controls.Add(splitter_1);
		panel_1.Controls.Add(panel_2);
		panel_1.Controls.Add(dataGridView_4);
		panel_1.Dock = DockStyle.Fill;
		panel_1.Location = new Point(3, 3);
		panel_1.Name = Class439.smethod_0(-435342760);
		panel_1.Size = new Size(1319, 676);
		panel_1.TabIndex = 5;
		splitter_0.Dock = DockStyle.Bottom;
		splitter_0.Location = new Point(0, 673);
		splitter_0.Name = Class439.smethod_0(-435359892);
		splitter_0.Size = new Size(1319, 3);
		splitter_0.TabIndex = 10;
		splitter_0.TabStop = false;
		splitter_1.Dock = DockStyle.Top;
		splitter_1.Location = new Point(0, 387);
		splitter_1.Name = Class439.smethod_0(-435361842);
		splitter_1.Size = new Size(1319, 3);
		splitter_1.TabIndex = 8;
		splitter_1.TabStop = false;
		panel_2.Controls.Add(tabControl_1);
		panel_2.Dock = DockStyle.Fill;
		panel_2.Location = new Point(0, 387);
		panel_2.Name = Class439.smethod_0(-435342763);
		panel_2.Size = new Size(1319, 289);
		panel_2.TabIndex = 7;
		tabControl_1.Alignment = TabAlignment.Bottom;
		tabControl_1.Controls.Add(tabPage_1);
		tabControl_1.Controls.Add(tabPage_2);
		tabControl_1.Dock = DockStyle.Fill;
		tabControl_1.Location = new Point(0, 0);
		tabControl_1.Name = Class439.smethod_0(-435342789);
		tabControl_1.SelectedIndex = 0;
		tabControl_1.Size = new Size(1319, 289);
		tabControl_1.TabIndex = 2;
		tabPage_1.Controls.Add(panel_3);
		tabPage_1.Location = new Point(4, 4);
		tabPage_1.Name = Class439.smethod_0(-435342839);
		tabPage_1.Padding = new Padding(3);
		tabPage_1.Size = new Size(1311, 263);
		tabPage_1.TabIndex = 0;
		tabPage_1.Text = Class439.smethod_0(-435342824);
		tabPage_1.UseVisualStyleBackColor = true;
		panel_3.Controls.Add(dataGridView_0);
		panel_3.Controls.Add(splitter_2);
		panel_3.Controls.Add(dataGridView_1);
		panel_3.Controls.Add(panel_4);
		panel_3.Dock = DockStyle.Fill;
		panel_3.Location = new Point(3, 3);
		panel_3.Name = Class439.smethod_0(-435362792);
		panel_3.Size = new Size(1305, 257);
		panel_3.TabIndex = 6;
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewTextBoxColumn_28, dataGridViewTextBoxColumn_29, dataGridViewTextBoxColumn_30, dataGridViewTextBoxColumn_31, dataGridViewTextBoxColumn_32, dataGridViewTextBoxColumn_33, dataGridViewTextBoxColumn_34, dataGridViewTextBoxColumn_35, dataGridViewTextBoxColumn_36, dataGridViewTextBoxColumn_37, dataGridViewButtonColumn_0);
		dataGridView_0.ContextMenuStrip = contextMenuStrip_1;
		dataGridView_0.Dock = DockStyle.Fill;
		dataGridView_0.Location = new Point(668, 25);
		dataGridView_0.Name = Class439.smethod_0(-435341844);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.Size = new Size(637, 232);
		dataGridView_0.TabIndex = 11;
		dataGridViewTextBoxColumn_28.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_28.Name = Class439.smethod_0(-435341883);
		dataGridViewTextBoxColumn_29.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_29.Name = Class439.smethod_0(-435341910);
		dataGridViewTextBoxColumn_29.Width = 111;
		dataGridViewTextBoxColumn_30.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_30.Name = Class439.smethod_0(-435341915);
		dataGridViewTextBoxColumn_30.Width = 40;
		dataGridViewTextBoxColumn_31.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_31.Name = Class439.smethod_0(-435341949);
		dataGridViewTextBoxColumn_31.Width = 40;
		dataGridViewTextBoxColumn_32.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_32.MinimumWidth = 20;
		dataGridViewTextBoxColumn_32.Name = Class439.smethod_0(-435341969);
		dataGridViewTextBoxColumn_32.Width = 80;
		dataGridViewTextBoxColumn_33.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_33.Name = Class439.smethod_0(-435342002);
		dataGridViewTextBoxColumn_33.Width = 55;
		dataGridViewTextBoxColumn_34.HeaderText = Class439.smethod_0(-435376187);
		dataGridViewTextBoxColumn_34.Name = Class439.smethod_0(-435341988);
		dataGridViewTextBoxColumn_34.Width = 50;
		dataGridViewTextBoxColumn_35.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_35.Name = Class439.smethod_0(-435342104);
		dataGridViewTextBoxColumn_35.Width = 50;
		dataGridViewTextBoxColumn_36.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_36.Name = Class439.smethod_0(-435342129);
		dataGridViewTextBoxColumn_36.Width = 40;
		dataGridViewTextBoxColumn_37.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_37.Name = Class439.smethod_0(-435342161);
		dataGridViewTextBoxColumn_37.Width = 40;
		dataGridViewButtonColumn_0.HeaderText = string.Empty;
		dataGridViewButtonColumn_0.Name = Class439.smethod_0(-435342148);
		dataGridViewButtonColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewButtonColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewButtonColumn_0.Visible = false;
		dataGridViewButtonColumn_0.Width = 5;
		splitter_2.Location = new Point(665, 25);
		splitter_2.Name = Class439.smethod_0(-435342223);
		splitter_2.Size = new Size(3, 232);
		splitter_2.TabIndex = 10;
		splitter_2.TabStop = false;
		dataGridView_1.AllowUserToAddRows = false;
		dataGridView_1.AllowUserToDeleteRows = false;
		dataGridView_1.AllowUserToResizeRows = false;
		dataGridView_1.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_1.Columns.AddRange(dataGridViewTextBoxColumn_38, dataGridViewTextBoxColumn_39, dataGridViewTextBoxColumn_40, dataGridViewTextBoxColumn_41, dataGridViewTextBoxColumn_42, dataGridViewTextBoxColumn_43, dataGridViewTextBoxColumn_44, dataGridViewTextBoxColumn_45, dataGridViewTextBoxColumn_46, dataGridViewTextBoxColumn_47, dataGridViewButtonColumn_1);
		dataGridView_1.ContextMenuStrip = contextMenuStrip_1;
		dataGridView_1.Dock = DockStyle.Left;
		dataGridView_1.Location = new Point(0, 25);
		dataGridView_1.Name = Class439.smethod_0(-435342271);
		dataGridView_1.RowHeadersVisible = false;
		dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_1.Size = new Size(665, 232);
		dataGridView_1.TabIndex = 9;
		dataGridViewTextBoxColumn_38.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_38.Name = Class439.smethod_0(-435342291);
		dataGridViewTextBoxColumn_39.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_39.Name = Class439.smethod_0(-435342286);
		dataGridViewTextBoxColumn_39.Width = 111;
		dataGridViewTextBoxColumn_40.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_40.Name = Class439.smethod_0(-435342323);
		dataGridViewTextBoxColumn_40.Width = 40;
		dataGridViewTextBoxColumn_41.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_41.Name = Class439.smethod_0(-435342308);
		dataGridViewTextBoxColumn_41.Width = 40;
		dataGridViewTextBoxColumn_42.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_42.MinimumWidth = 20;
		dataGridViewTextBoxColumn_42.Name = Class439.smethod_0(-435341329);
		dataGridViewTextBoxColumn_42.Width = 80;
		dataGridViewTextBoxColumn_43.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_43.Name = Class439.smethod_0(-435341316);
		dataGridViewTextBoxColumn_43.Width = 55;
		dataGridViewTextBoxColumn_44.HeaderText = Class439.smethod_0(-435376187);
		dataGridViewTextBoxColumn_44.Name = Class439.smethod_0(-435341374);
		dataGridViewTextBoxColumn_44.Width = 50;
		dataGridViewTextBoxColumn_45.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_45.Name = Class439.smethod_0(-435341384);
		dataGridViewTextBoxColumn_45.Width = 50;
		dataGridViewTextBoxColumn_46.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_46.Name = Class439.smethod_0(-435341425);
		dataGridViewTextBoxColumn_46.Width = 40;
		dataGridViewTextBoxColumn_47.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_47.Name = Class439.smethod_0(-435341422);
		dataGridViewTextBoxColumn_47.Width = 40;
		dataGridViewButtonColumn_1.HeaderText = string.Empty;
		dataGridViewButtonColumn_1.Name = Class439.smethod_0(-435341469);
		dataGridViewButtonColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewButtonColumn_1.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewButtonColumn_1.Visible = false;
		dataGridViewButtonColumn_1.Width = 5;
		panel_4.BorderStyle = BorderStyle.FixedSingle;
		panel_4.Controls.Add(label_0);
		panel_4.Controls.Add(label_1);
		panel_4.Dock = DockStyle.Top;
		panel_4.Location = new Point(0, 0);
		panel_4.Name = Class439.smethod_0(-435341450);
		panel_4.Size = new Size(1305, 25);
		panel_4.TabIndex = 7;
		label_0.AutoSize = true;
		label_0.Location = new Point(665, 4);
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
		tabPage_2.Controls.Add(dataGridView_2);
		tabPage_2.Controls.Add(splitter_3);
		tabPage_2.Controls.Add(dataGridView_3);
		tabPage_2.Controls.Add(panel_5);
		tabPage_2.Location = new Point(4, 4);
		tabPage_2.Name = Class439.smethod_0(-435341537);
		tabPage_2.Padding = new Padding(3);
		tabPage_2.Size = new Size(1311, 263);
		tabPage_2.TabIndex = 1;
		tabPage_2.Text = Class439.smethod_0(-435341600);
		tabPage_2.UseVisualStyleBackColor = true;
		dataGridView_2.AllowUserToAddRows = false;
		dataGridView_2.AllowUserToDeleteRows = false;
		dataGridView_2.AllowUserToResizeRows = false;
		dataGridView_2.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_2.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewTextBoxColumn_5, dataGridViewTextBoxColumn_6, dataGridViewTextBoxColumn_7, dataGridViewTextBoxColumn_8, dataGridViewTextBoxColumn_9, dataGridViewTextBoxColumn_10, dataGridViewTextBoxColumn_11, dataGridViewTextBoxColumn_12, dataGridViewTextBoxColumn_13);
		dataGridView_2.Dock = DockStyle.Fill;
		dataGridView_2.Location = new Point(666, 28);
		dataGridView_2.Name = Class439.smethod_0(-435341580);
		dataGridView_2.RowHeadersVisible = false;
		dataGridView_2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_2.Size = new Size(642, 232);
		dataGridView_2.TabIndex = 12;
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
		dataGridViewTextBoxColumn_7.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_7.Name = Class439.smethod_0(-435341786);
		dataGridViewTextBoxColumn_7.Width = 50;
		dataGridViewTextBoxColumn_8.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_8.Name = Class439.smethod_0(-435341815);
		dataGridViewTextBoxColumn_8.Width = 40;
		dataGridViewTextBoxColumn_9.HeaderText = Class439.smethod_0(-435341795);
		dataGridViewTextBoxColumn_9.Name = Class439.smethod_0(-435340830);
		dataGridViewTextBoxColumn_9.Width = 111;
		dataGridViewTextBoxColumn_10.HeaderText = Class439.smethod_0(-435340810);
		dataGridViewTextBoxColumn_10.Name = Class439.smethod_0(-435340860);
		dataGridViewTextBoxColumn_10.Width = 80;
		dataGridViewTextBoxColumn_11.HeaderText = Class439.smethod_0(-435340887);
		dataGridViewTextBoxColumn_11.Name = Class439.smethod_0(-435340872);
		dataGridViewTextBoxColumn_11.Width = 50;
		dataGridViewTextBoxColumn_12.HeaderText = Class439.smethod_0(-435340926);
		dataGridViewTextBoxColumn_12.Name = Class439.smethod_0(-435340909);
		dataGridViewTextBoxColumn_12.Width = 40;
		dataGridViewTextBoxColumn_13.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_13.Name = Class439.smethod_0(-435340956);
		dataGridViewTextBoxColumn_13.Width = 49;
		splitter_3.Location = new Point(663, 28);
		splitter_3.Name = Class439.smethod_0(-435340939);
		splitter_3.Size = new Size(3, 232);
		splitter_3.TabIndex = 11;
		splitter_3.TabStop = false;
		dataGridView_3.AllowUserToAddRows = false;
		dataGridView_3.AllowUserToDeleteRows = false;
		dataGridView_3.AllowUserToResizeRows = false;
		dataGridView_3.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_3.Columns.AddRange(dataGridViewTextBoxColumn_14, dataGridViewTextBoxColumn_15, dataGridViewTextBoxColumn_16, dataGridViewTextBoxColumn_17, dataGridViewTextBoxColumn_18, dataGridViewTextBoxColumn_19, dataGridViewTextBoxColumn_20, dataGridViewTextBoxColumn_21, dataGridViewTextBoxColumn_22, dataGridViewTextBoxColumn_23, dataGridViewTextBoxColumn_24, dataGridViewTextBoxColumn_25, dataGridViewTextBoxColumn_26, dataGridViewTextBoxColumn_27);
		dataGridView_3.Dock = DockStyle.Left;
		dataGridView_3.Location = new Point(3, 28);
		dataGridView_3.Name = Class439.smethod_0(-435340987);
		dataGridView_3.RowHeadersVisible = false;
		dataGridView_3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_3.Size = new Size(660, 232);
		dataGridView_3.TabIndex = 10;
		dataGridViewTextBoxColumn_14.HeaderText = Class439.smethod_0(-435341880);
		dataGridViewTextBoxColumn_14.Name = Class439.smethod_0(-435341023);
		dataGridViewTextBoxColumn_15.HeaderText = Class439.smethod_0(-435341663);
		dataGridViewTextBoxColumn_15.Name = Class439.smethod_0(-435341002);
		dataGridViewTextBoxColumn_15.Width = 111;
		dataGridViewTextBoxColumn_16.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_16.Name = Class439.smethod_0(-435341055);
		dataGridViewTextBoxColumn_16.Width = 40;
		dataGridViewTextBoxColumn_17.HeaderText = Class439.smethod_0(-435341900);
		dataGridViewTextBoxColumn_17.Name = Class439.smethod_0(-435341040);
		dataGridViewTextBoxColumn_17.Width = 40;
		dataGridViewTextBoxColumn_18.HeaderText = Class439.smethod_0(-435341934);
		dataGridViewTextBoxColumn_18.MinimumWidth = 20;
		dataGridViewTextBoxColumn_18.Name = Class439.smethod_0(-435341085);
		dataGridViewTextBoxColumn_18.Width = 80;
		dataGridViewTextBoxColumn_19.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_19.Name = Class439.smethod_0(-435341072);
		dataGridViewTextBoxColumn_19.Width = 55;
		dataGridViewTextBoxColumn_20.HeaderText = Class439.smethod_0(-435341759);
		dataGridViewTextBoxColumn_20.Name = Class439.smethod_0(-435341114);
		dataGridViewTextBoxColumn_20.Width = 80;
		dataGridViewTextBoxColumn_21.HeaderText = Class439.smethod_0(-435342050);
		dataGridViewTextBoxColumn_21.Name = Class439.smethod_0(-435341098);
		dataGridViewTextBoxColumn_21.Width = 50;
		dataGridViewTextBoxColumn_22.HeaderText = Class439.smethod_0(-435342081);
		dataGridViewTextBoxColumn_22.Name = Class439.smethod_0(-435341127);
		dataGridViewTextBoxColumn_22.Width = 40;
		dataGridViewTextBoxColumn_23.HeaderText = Class439.smethod_0(-435341795);
		dataGridViewTextBoxColumn_23.Name = Class439.smethod_0(-435341171);
		dataGridViewTextBoxColumn_23.Width = 111;
		dataGridViewTextBoxColumn_24.HeaderText = Class439.smethod_0(-435340810);
		dataGridViewTextBoxColumn_24.Name = Class439.smethod_0(-435341167);
		dataGridViewTextBoxColumn_24.Width = 80;
		dataGridViewTextBoxColumn_25.HeaderText = Class439.smethod_0(-435340887);
		dataGridViewTextBoxColumn_25.Name = Class439.smethod_0(-435341190);
		dataGridViewTextBoxColumn_25.Width = 50;
		dataGridViewTextBoxColumn_26.HeaderText = Class439.smethod_0(-435340926);
		dataGridViewTextBoxColumn_26.Name = Class439.smethod_0(-435341236);
		dataGridViewTextBoxColumn_26.Width = 40;
		dataGridViewTextBoxColumn_27.HeaderText = Class439.smethod_0(-435342126);
		dataGridViewTextBoxColumn_27.Name = Class439.smethod_0(-435341231);
		dataGridViewTextBoxColumn_27.Width = 49;
		panel_5.BorderStyle = BorderStyle.FixedSingle;
		panel_5.Controls.Add(label_2);
		panel_5.Controls.Add(label_3);
		panel_5.Dock = DockStyle.Top;
		panel_5.Location = new Point(3, 3);
		panel_5.Name = Class439.smethod_0(-435341274);
		panel_5.Size = new Size(1305, 25);
		panel_5.TabIndex = 8;
		label_2.AutoSize = true;
		label_2.Location = new Point(665, 5);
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
		dataGridView_4.AllowUserToAddRows = false;
		dataGridView_4.AllowUserToDeleteRows = false;
		dataGridView_4.AllowUserToResizeRows = false;
		dataGridView_4.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_4.Columns.AddRange(dataGridViewCheckBoxColumn_0, dataGridViewComboBoxColumn_0, dataGridViewComboBoxColumn_1, dataGridViewTextBoxColumn_48, dataGridViewTextBoxColumn_49, dataGridViewComboBoxColumn_2, dataGridViewTextBoxColumn_50, dataGridViewTextBoxColumn_51, dataGridViewTextBoxColumn_52, dataGridViewTextBoxColumn_53, dataGridViewComboBoxColumn_3, dataGridViewTextBoxColumn_54, dataGridViewTextBoxColumn_55, dataGridViewTextBoxColumn_56, dataGridViewTextBoxColumn_57, dataGridViewTextBoxColumn_58, dataGridViewComboBoxColumn_4, dataGridViewTextBoxColumn_59, dataGridViewTextBoxColumn_60, dataGridViewTextBoxColumn_61, dataGridViewTextBoxColumn_62, dataGridViewTextBoxColumn_63, dataGridViewTextBoxColumn_64, dataGridViewTextBoxColumn_65, dataGridViewTextBoxColumn_66);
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
		dataGridView_4.Size = new Size(1319, 387);
		dataGridView_4.TabIndex = 5;
		dataGridView_4.CellContentClick += dataGridView_4_CellContentClick;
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
		dataGridViewComboBoxColumn_0.HeaderText = Class439.smethod_0(-435292320);
		dataGridViewComboBoxColumn_0.Items.AddRange(Class439.smethod_0(-435340375), Class439.smethod_0(-435340358), Class439.smethod_0(-435340361), Class439.smethod_0(-435340416), Class439.smethod_0(-435340387), Class439.smethod_0(-435340434), Class439.smethod_0(-435340421), Class439.smethod_0(-435340428), Class439.smethod_0(-435340479), Class439.smethod_0(-435340462), Class439.smethod_0(-435340497), Class439.smethod_0(-435340488), Class439.smethod_0(-435340491), Class439.smethod_0(-435340538), Class439.smethod_0(-435340525), Class439.smethod_0(-435340564), Class439.smethod_0(-435340551), Class439.smethod_0(-435340598), Class439.smethod_0(-435340601), Class439.smethod_0(-435340592), Class439.smethod_0(-435340627), Class439.smethod_0(-435340610), Class439.smethod_0(-435340661), Class439.smethod_0(-435340665), Class439.smethod_0(-435340654), Class439.smethod_0(-435340696), Class439.smethod_0(-435340697), Class439.smethod_0(-435340675), Class439.smethod_0(-435340725), Class439.smethod_0(-435340729), Class439.smethod_0(-435340714), Class439.smethod_0(-435340766), Class439.smethod_0(-435319307), Class439.smethod_0(-435340743), Class439.smethod_0(-435340790), Class439.smethod_0(-435340793), Class439.smethod_0(-435340784), Class439.smethod_0(-435339795));
		dataGridViewComboBoxColumn_0.Name = Class439.smethod_0(-435292301);
		dataGridViewComboBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_0.Width = 80;
		dataGridViewComboBoxColumn_1.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
		dataGridViewComboBoxColumn_1.Frozen = true;
		dataGridViewComboBoxColumn_1.HeaderText = Class439.smethod_0(-435292339);
		dataGridViewComboBoxColumn_1.Items.AddRange(Class439.smethod_0(-435340375), Class439.smethod_0(-435340358), Class439.smethod_0(-435340361), Class439.smethod_0(-435340416), Class439.smethod_0(-435340387), Class439.smethod_0(-435340434), Class439.smethod_0(-435340421), Class439.smethod_0(-435340428), Class439.smethod_0(-435340479), Class439.smethod_0(-435340462), Class439.smethod_0(-435340497), Class439.smethod_0(-435340488), Class439.smethod_0(-435340491), Class439.smethod_0(-435340538), Class439.smethod_0(-435340525), Class439.smethod_0(-435340564), Class439.smethod_0(-435340551), Class439.smethod_0(-435340598), Class439.smethod_0(-435340601), Class439.smethod_0(-435340592), Class439.smethod_0(-435340627), Class439.smethod_0(-435340610), Class439.smethod_0(-435340661), Class439.smethod_0(-435340665), Class439.smethod_0(-435340654), Class439.smethod_0(-435340696), Class439.smethod_0(-435340697), Class439.smethod_0(-435340675), Class439.smethod_0(-435340725), Class439.smethod_0(-435340729), Class439.smethod_0(-435340714), Class439.smethod_0(-435340766), Class439.smethod_0(-435319307), Class439.smethod_0(-435340743), Class439.smethod_0(-435340790), Class439.smethod_0(-435340793), Class439.smethod_0(-435340784), Class439.smethod_0(-435339795));
		dataGridViewComboBoxColumn_1.Name = Class439.smethod_0(-435292323);
		dataGridViewComboBoxColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_1.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_1.Width = 80;
		dataGridViewTextBoxColumn_48.Frozen = true;
		dataGridViewTextBoxColumn_48.HeaderText = Class439.smethod_0(-435354199);
		dataGridViewTextBoxColumn_48.Name = Class439.smethod_0(-435354178);
		dataGridViewTextBoxColumn_48.Width = 40;
		dataGridViewTextBoxColumn_49.Frozen = true;
		dataGridViewTextBoxColumn_49.HeaderText = Class439.smethod_0(-435354225);
		dataGridViewTextBoxColumn_49.Name = Class439.smethod_0(-435354212);
		dataGridViewTextBoxColumn_49.Resizable = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_49.Width = 40;
		dataGridViewComboBoxColumn_2.Frozen = true;
		dataGridViewComboBoxColumn_2.HeaderText = Class439.smethod_0(-435340000);
		dataGridViewComboBoxColumn_2.Name = Class439.smethod_0(-435339971);
		dataGridViewComboBoxColumn_2.Width = 50;
		dataGridViewTextBoxColumn_50.Frozen = true;
		dataGridViewTextBoxColumn_50.HeaderText = Class439.smethod_0(-435292369);
		dataGridViewTextBoxColumn_50.Name = Class439.smethod_0(-435354288);
		dataGridViewTextBoxColumn_50.ToolTipText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_50.Width = 40;
		dataGridViewTextBoxColumn_51.Frozen = true;
		dataGridViewTextBoxColumn_51.HeaderText = Class439.smethod_0(-435292359);
		dataGridViewTextBoxColumn_51.MinimumWidth = 20;
		dataGridViewTextBoxColumn_51.Name = Class439.smethod_0(-435354321);
		dataGridViewTextBoxColumn_51.Width = 40;
		dataGridViewTextBoxColumn_52.Frozen = true;
		dataGridViewTextBoxColumn_52.HeaderText = Class439.smethod_0(-435292405);
		dataGridViewTextBoxColumn_52.Name = Class439.smethod_0(-435354409);
		dataGridViewTextBoxColumn_52.Width = 50;
		dataGridViewTextBoxColumn_53.Frozen = true;
		dataGridViewTextBoxColumn_53.HeaderText = Class439.smethod_0(-435354520);
		dataGridViewTextBoxColumn_53.Name = Class439.smethod_0(-435354499);
		dataGridViewTextBoxColumn_53.Width = 50;
		dataGridViewComboBoxColumn_3.Frozen = true;
		dataGridViewComboBoxColumn_3.HeaderText = Class439.smethod_0(-435354534);
		dataGridViewComboBoxColumn_3.Items.AddRange(Class439.smethod_0(-435417848), Class439.smethod_0(-435355256));
		dataGridViewComboBoxColumn_3.Name = Class439.smethod_0(-435354584);
		dataGridViewComboBoxColumn_3.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_3.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_3.Width = 71;
		dataGridViewTextBoxColumn_54.HeaderText = Class439.smethod_0(-435354574);
		dataGridViewTextBoxColumn_54.Name = Class439.smethod_0(-435354617);
		dataGridViewTextBoxColumn_54.Width = 50;
		dataGridViewTextBoxColumn_55.HeaderText = Class439.smethod_0(-435292388);
		dataGridViewTextBoxColumn_55.Name = Class439.smethod_0(-435292443);
		dataGridViewTextBoxColumn_55.Width = 60;
		dataGridViewTextBoxColumn_56.HeaderText = Class439.smethod_0(-435309872);
		dataGridViewTextBoxColumn_56.Name = Class439.smethod_0(-435339606);
		dataGridViewTextBoxColumn_56.Width = 50;
		dataGridViewTextBoxColumn_57.HeaderText = Class439.smethod_0(-435309942);
		dataGridViewTextBoxColumn_57.Name = Class439.smethod_0(-435339643);
		dataGridViewTextBoxColumn_57.Width = 50;
		dataGridViewTextBoxColumn_58.HeaderText = Class439.smethod_0(-435341956);
		dataGridViewTextBoxColumn_58.Name = Class439.smethod_0(-435347067);
		dataGridViewTextBoxColumn_58.Width = 80;
		dataGridViewComboBoxColumn_4.HeaderText = Class439.smethod_0(-435340170);
		dataGridViewComboBoxColumn_4.Items.AddRange(Class439.smethod_0(-435340194), Class439.smethod_0(-435340248), Class439.smethod_0(-435340251));
		dataGridViewComboBoxColumn_4.Name = Class439.smethod_0(-435340233);
		dataGridViewComboBoxColumn_4.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_4.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_4.Width = 70;
		dataGridViewTextBoxColumn_59.HeaderText = Class439.smethod_0(-435292472);
		dataGridViewTextBoxColumn_59.Name = Class439.smethod_0(-435292463);
		dataGridViewTextBoxColumn_59.Width = 60;
		dataGridViewTextBoxColumn_60.HeaderText = Class439.smethod_0(-435292481);
		dataGridViewTextBoxColumn_60.Name = Class439.smethod_0(-435292529);
		dataGridViewTextBoxColumn_60.Width = 50;
		dataGridViewTextBoxColumn_61.HeaderText = Class439.smethod_0(-435292516);
		dataGridViewTextBoxColumn_61.Name = Class439.smethod_0(-435292563);
		dataGridViewTextBoxColumn_61.Width = 50;
		dataGridViewTextBoxColumn_62.HeaderText = Class439.smethod_0(-435292557);
		dataGridViewTextBoxColumn_62.Name = Class439.smethod_0(-435292605);
		dataGridViewTextBoxColumn_62.ReadOnly = true;
		dataGridViewTextBoxColumn_62.Width = 50;
		dataGridViewTextBoxColumn_63.HeaderText = Class439.smethod_0(-435292629);
		dataGridViewTextBoxColumn_63.Name = Class439.smethod_0(-435292614);
		dataGridViewTextBoxColumn_63.ReadOnly = true;
		dataGridViewTextBoxColumn_63.Width = 50;
		dataGridViewTextBoxColumn_64.HeaderText = Class439.smethod_0(-435292662);
		dataGridViewTextBoxColumn_64.Name = Class439.smethod_0(-435292667);
		dataGridViewTextBoxColumn_64.ReadOnly = true;
		dataGridViewTextBoxColumn_64.Width = 50;
		dataGridViewTextBoxColumn_65.HeaderText = Class439.smethod_0(-435347259);
		dataGridViewTextBoxColumn_65.Name = Class439.smethod_0(-435347284);
		dataGridViewTextBoxColumn_65.ReadOnly = true;
		dataGridViewTextBoxColumn_65.Width = 50;
		dataGridViewTextBoxColumn_66.HeaderText = Class439.smethod_0(-435347280);
		dataGridViewTextBoxColumn_66.Name = Class439.smethod_0(-435347303);
		dataGridViewTextBoxColumn_66.Width = 50;
		tabPage_3.Controls.Add(listBox_0);
		tabPage_3.Controls.Add(splitter_4);
		tabPage_3.Controls.Add(panel_6);
		tabPage_3.Location = new Point(4, 22);
		tabPage_3.Name = Class439.smethod_0(-435347365);
		tabPage_3.Padding = new Padding(3);
		tabPage_3.Size = new Size(1325, 682);
		tabPage_3.TabIndex = 3;
		tabPage_3.Text = Class439.smethod_0(-435347372);
		tabPage_3.UseVisualStyleBackColor = true;
		listBox_0.ContextMenuStrip = contextMenuStrip_0;
		listBox_0.Dock = DockStyle.Fill;
		listBox_0.FormattingEnabled = true;
		listBox_0.Location = new Point(3, 3);
		listBox_0.Name = Class439.smethod_0(-435347421);
		listBox_0.SelectionMode = SelectionMode.MultiExtended;
		listBox_0.Size = new Size(1319, 643);
		listBox_0.TabIndex = 5;
		splitter_4.Dock = DockStyle.Bottom;
		splitter_4.Location = new Point(3, 646);
		splitter_4.Name = Class439.smethod_0(-435346614);
		splitter_4.Size = new Size(1319, 3);
		splitter_4.TabIndex = 1;
		splitter_4.TabStop = false;
		panel_6.Controls.Add(textBox_0);
		panel_6.Controls.Add(label_4);
		panel_6.Dock = DockStyle.Bottom;
		panel_6.Location = new Point(3, 649);
		panel_6.Name = Class439.smethod_0(-435362801);
		panel_6.Size = new Size(1319, 30);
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
		tabPage_4.Controls.Add(groupBox_7);
		tabPage_4.Controls.Add(groupBox_0);
		tabPage_4.Controls.Add(groupBox_2);
		tabPage_4.Controls.Add(checkBox_1);
		tabPage_4.Controls.Add(groupBox_4);
		tabPage_4.Controls.Add(textBox_3);
		tabPage_4.Controls.Add(label_10);
		tabPage_4.Controls.Add(groupBox_6);
		tabPage_4.Location = new Point(4, 22);
		tabPage_4.Name = Class439.smethod_0(-435346634);
		tabPage_4.Padding = new Padding(3);
		tabPage_4.Size = new Size(1325, 682);
		tabPage_4.TabIndex = 0;
		tabPage_4.Text = Class439.smethod_0(-435363742);
		tabPage_4.UseVisualStyleBackColor = true;
		groupBox_7.Controls.Add(label_19);
		groupBox_7.Controls.Add(label_20);
		groupBox_7.Controls.Add(dateTimePicker_3);
		groupBox_7.Controls.Add(dateTimePicker_4);
		groupBox_7.Controls.Add(radioButton_2);
		groupBox_7.Controls.Add(radioButton_3);
		groupBox_7.Controls.Add(radioButton_4);
		groupBox_7.Location = new Point(225, 477);
		groupBox_7.Name = Class439.smethod_0(-435292651);
		groupBox_7.Size = new Size(102, 134);
		groupBox_7.TabIndex = 155;
		groupBox_7.TabStop = false;
		groupBox_7.Text = Class439.smethod_0(-435291656);
		label_19.AutoSize = true;
		label_19.Location = new Point(12, 110);
		label_19.Name = Class439.smethod_0(-435387769);
		label_19.Size = new Size(16, 13);
		label_19.TabIndex = 54;
		label_19.Text = Class439.smethod_0(-435343893);
		label_20.AutoSize = true;
		label_20.Location = new Point(4, 88);
		label_20.Name = Class439.smethod_0(-435344796);
		label_20.Size = new Size(27, 13);
		label_20.TabIndex = 53;
		label_20.Text = Class439.smethod_0(-435332708);
		dateTimePicker_3.CustomFormat = Class439.smethod_0(-435337223);
		dateTimePicker_3.Format = DateTimePickerFormat.Custom;
		dateTimePicker_3.Location = new Point(36, 108);
		dateTimePicker_3.Name = Class439.smethod_0(-435291698);
		dateTimePicker_3.ShowUpDown = true;
		dateTimePicker_3.Size = new Size(60, 20);
		dateTimePicker_3.TabIndex = 52;
		dateTimePicker_3.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_3.ValueChanged += checkBox_10_CheckedChanged;
		dateTimePicker_4.CustomFormat = Class439.smethod_0(-435337223);
		dateTimePicker_4.Format = DateTimePickerFormat.Custom;
		dateTimePicker_4.Location = new Point(36, 84);
		dateTimePicker_4.Name = Class439.smethod_0(-435291683);
		dateTimePicker_4.ShowUpDown = true;
		dateTimePicker_4.Size = new Size(60, 20);
		dateTimePicker_4.TabIndex = 51;
		dateTimePicker_4.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_4.ValueChanged += checkBox_10_CheckedChanged;
		radioButton_2.AutoSize = true;
		radioButton_2.Location = new Point(6, 64);
		radioButton_2.Name = Class439.smethod_0(-435291744);
		radioButton_2.Size = new Size(69, 17);
		radioButton_2.TabIndex = 2;
		radioButton_2.TabStop = true;
		radioButton_2.Text = Class439.smethod_0(-435291721);
		radioButton_2.UseVisualStyleBackColor = true;
		radioButton_2.CheckedChanged += checkBox_10_CheckedChanged;
		radioButton_3.AutoSize = true;
		radioButton_3.Location = new Point(6, 41);
		radioButton_3.Name = Class439.smethod_0(-435291772);
		radioButton_3.Size = new Size(76, 17);
		radioButton_3.TabIndex = 1;
		radioButton_3.TabStop = true;
		radioButton_3.Text = Class439.smethod_0(-435291755);
		radioButton_3.UseVisualStyleBackColor = true;
		radioButton_3.CheckedChanged += checkBox_10_CheckedChanged;
		radioButton_4.AutoSize = true;
		radioButton_4.Location = new Point(6, 19);
		radioButton_4.Name = Class439.smethod_0(-435291782);
		radioButton_4.Size = new Size(66, 17);
		radioButton_4.TabIndex = 0;
		radioButton_4.TabStop = true;
		radioButton_4.Text = Class439.smethod_0(-435291829);
		radioButton_4.UseVisualStyleBackColor = true;
		radioButton_4.CheckedChanged += checkBox_10_CheckedChanged;
		groupBox_0.Controls.Add(numericUpDown_3);
		groupBox_0.Controls.Add(label_18);
		groupBox_0.Controls.Add(button_4);
		groupBox_0.Controls.Add(textBox_4);
		groupBox_0.Controls.Add(label_15);
		groupBox_0.Controls.Add(groupBox_1);
		groupBox_0.Controls.Add(comboBox_0);
		groupBox_0.Controls.Add(label_6);
		groupBox_0.Location = new Point(534, 38);
		groupBox_0.Name = Class439.smethod_0(-435346816);
		groupBox_0.Size = new Size(463, 338);
		groupBox_0.TabIndex = 145;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435346798);
		numericUpDown_3.Location = new Point(298, 286);
		numericUpDown_3.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		numericUpDown_3.Minimum = new decimal(new int[4] { 12, 0, 0, -2147483648 });
		numericUpDown_3.Name = Class439.smethod_0(-435291814);
		numericUpDown_3.Size = new Size(46, 20);
		numericUpDown_3.TabIndex = 152;
		numericUpDown_3.ValueChanged += checkBox_10_CheckedChanged;
		label_18.AutoSize = true;
		label_18.Location = new Point(232, 288);
		label_18.Name = Class439.smethod_0(-435387676);
		label_18.Size = new Size(58, 13);
		label_18.TabIndex = 151;
		label_18.Text = Class439.smethod_0(-435291863);
		button_4.Location = new Point(423, 311);
		button_4.Name = Class439.smethod_0(-435388110);
		button_4.Size = new Size(34, 23);
		button_4.TabIndex = 150;
		button_4.Text = Class439.smethod_0(-435406285);
		button_4.UseVisualStyleBackColor = true;
		button_4.Click += button_5_Click;
		textBox_4.Location = new Point(118, 313);
		textBox_4.Name = Class439.smethod_0(-435291842);
		textBox_4.Size = new Size(299, 20);
		textBox_4.TabIndex = 149;
		textBox_4.TextChanged += checkBox_10_CheckedChanged;
		label_15.AutoSize = true;
		label_15.Location = new Point(8, 315);
		label_15.Name = Class439.smethod_0(-435387401);
		label_15.Size = new Size(74, 13);
		label_15.TabIndex = 148;
		label_15.Text = Class439.smethod_0(-435291897);
		groupBox_1.Controls.Add(textBox_1);
		groupBox_1.Controls.Add(label_5);
		groupBox_1.Controls.Add(richTextBox_0);
		groupBox_1.Location = new Point(19, 42);
		groupBox_1.Name = Class439.smethod_0(-435346241);
		groupBox_1.Size = new Size(202, 266);
		groupBox_1.TabIndex = 145;
		groupBox_1.TabStop = false;
		groupBox_1.Text = Class439.smethod_0(-435346298);
		textBox_1.Location = new Point(41, 33);
		textBox_1.Name = Class439.smethod_0(-435346288);
		textBox_1.Size = new Size(60, 20);
		textBox_1.TabIndex = 13;
		textBox_1.TextChanged += checkBox_10_CheckedChanged;
		label_5.AutoSize = true;
		label_5.Location = new Point(6, 36);
		label_5.Name = Class439.smethod_0(-435346333);
		label_5.Size = new Size(33, 13);
		label_5.TabIndex = 12;
		label_5.Text = Class439.smethod_0(-435346320);
		richTextBox_0.Location = new Point(6, 68);
		richTextBox_0.Name = Class439.smethod_0(-435346355);
		richTextBox_0.Size = new Size(190, 191);
		richTextBox_0.TabIndex = 11;
		richTextBox_0.Text = string.Empty;
		richTextBox_0.TextChanged += checkBox_10_CheckedChanged;
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Location = new Point(166, 16);
		comboBox_0.Name = Class439.smethod_0(-435345714);
		comboBox_0.Size = new Size(291, 21);
		comboBox_0.TabIndex = 143;
		comboBox_0.SelectedIndexChanged += checkBox_10_CheckedChanged;
		label_6.AutoSize = true;
		label_6.Location = new Point(17, 19);
		label_6.Name = Class439.smethod_0(-435345706);
		label_6.Size = new Size(77, 13);
		label_6.TabIndex = 142;
		label_6.Text = Class439.smethod_0(-435345742);
		groupBox_2.Controls.Add(numericUpDown_2);
		groupBox_2.Controls.Add(label_17);
		groupBox_2.Controls.Add(button_5);
		groupBox_2.Controls.Add(textBox_5);
		groupBox_2.Controls.Add(label_16);
		groupBox_2.Controls.Add(groupBox_3);
		groupBox_2.Controls.Add(comboBox_1);
		groupBox_2.Controls.Add(label_8);
		groupBox_2.Location = new Point(16, 37);
		groupBox_2.Name = Class439.smethod_0(-435345920);
		groupBox_2.Size = new Size(512, 339);
		groupBox_2.TabIndex = 144;
		groupBox_2.TabStop = false;
		groupBox_2.Text = Class439.smethod_0(-435345902);
		numericUpDown_2.Location = new Point(317, 287);
		numericUpDown_2.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		numericUpDown_2.Minimum = new decimal(new int[4] { 12, 0, 0, -2147483648 });
		numericUpDown_2.Name = Class439.smethod_0(-435291921);
		numericUpDown_2.Size = new Size(46, 20);
		numericUpDown_2.TabIndex = 149;
		numericUpDown_2.ValueChanged += checkBox_10_CheckedChanged;
		label_17.AutoSize = true;
		label_17.Location = new Point(251, 289);
		label_17.Name = Class439.smethod_0(-435387473);
		label_17.Size = new Size(58, 13);
		label_17.TabIndex = 148;
		label_17.Text = Class439.smethod_0(-435291863);
		button_5.Location = new Point(464, 310);
		button_5.Name = Class439.smethod_0(-435291918);
		button_5.Size = new Size(34, 23);
		button_5.TabIndex = 147;
		button_5.Text = Class439.smethod_0(-435406285);
		button_5.UseVisualStyleBackColor = true;
		button_5.Click += button_5_Click;
		textBox_5.Location = new Point(159, 312);
		textBox_5.Name = Class439.smethod_0(-435291964);
		textBox_5.Size = new Size(299, 20);
		textBox_5.TabIndex = 146;
		textBox_5.TextChanged += checkBox_10_CheckedChanged;
		label_16.AutoSize = true;
		label_16.Location = new Point(10, 316);
		label_16.Name = Class439.smethod_0(-435411506);
		label_16.Size = new Size(74, 13);
		label_16.TabIndex = 145;
		label_16.Text = Class439.smethod_0(-435291897);
		groupBox_3.Controls.Add(textBox_2);
		groupBox_3.Controls.Add(label_7);
		groupBox_3.Controls.Add(richTextBox_1);
		groupBox_3.Location = new Point(17, 45);
		groupBox_3.Name = Class439.smethod_0(-435345159);
		groupBox_3.Size = new Size(215, 264);
		groupBox_3.TabIndex = 144;
		groupBox_3.TabStop = false;
		groupBox_3.Text = Class439.smethod_0(-435346298);
		textBox_2.Location = new Point(61, 33);
		textBox_2.Name = Class439.smethod_0(-435345216);
		textBox_2.Size = new Size(60, 20);
		textBox_2.TabIndex = 13;
		textBox_2.TextChanged += checkBox_10_CheckedChanged;
		label_7.AutoSize = true;
		label_7.Location = new Point(6, 36);
		label_7.Name = Class439.smethod_0(-435345197);
		label_7.Size = new Size(33, 13);
		label_7.TabIndex = 12;
		label_7.Text = Class439.smethod_0(-435346320);
		richTextBox_1.Location = new Point(6, 68);
		richTextBox_1.Name = Class439.smethod_0(-435345248);
		richTextBox_1.Size = new Size(191, 189);
		richTextBox_1.TabIndex = 11;
		richTextBox_1.Text = string.Empty;
		richTextBox_1.TextChanged += checkBox_10_CheckedChanged;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Location = new Point(176, 17);
		comboBox_1.Name = Class439.smethod_0(-435345232);
		comboBox_1.Size = new Size(313, 21);
		comboBox_1.TabIndex = 143;
		comboBox_1.SelectedIndexChanged += checkBox_10_CheckedChanged;
		label_8.AutoSize = true;
		label_8.Location = new Point(15, 21);
		label_8.Name = Class439.smethod_0(-435345256);
		label_8.Size = new Size(77, 13);
		label_8.TabIndex = 142;
		label_8.Text = Class439.smethod_0(-435345308);
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(798, 14);
		checkBox_1.Name = Class439.smethod_0(-435344609);
		checkBox_1.Size = new Size(93, 17);
		checkBox_1.TabIndex = 143;
		checkBox_1.Text = Class439.smethod_0(-435344671);
		checkBox_1.UseVisualStyleBackColor = true;
		checkBox_1.CheckedChanged += checkBox_1_CheckedChanged;
		groupBox_4.Controls.Add(groupBox_5);
		groupBox_4.Location = new Point(16, 476);
		groupBox_4.Name = Class439.smethod_0(-435344694);
		groupBox_4.Size = new Size(201, 160);
		groupBox_4.TabIndex = 135;
		groupBox_4.TabStop = false;
		groupBox_4.Text = Class439.smethod_0(-435344682);
		groupBox_5.Controls.Add(dateTimePicker_0);
		groupBox_5.Controls.Add(label_9);
		groupBox_5.Controls.Add(checkBox_3);
		groupBox_5.Controls.Add(checkBox_4);
		groupBox_5.Controls.Add(checkBox_5);
		groupBox_5.Controls.Add(checkBox_6);
		groupBox_5.Controls.Add(checkBox_7);
		groupBox_5.Controls.Add(checkBox_8);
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
		dateTimePicker_0.ValueChanged += checkBox_10_CheckedChanged;
		label_9.AutoSize = true;
		label_9.Location = new Point(10, 104);
		label_9.Name = Class439.smethod_0(-435343403);
		label_9.Size = new Size(55, 13);
		label_9.TabIndex = 51;
		label_9.Text = Class439.smethod_0(-435341795);
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(90, 72);
		checkBox_3.Name = Class439.smethod_0(-435343432);
		checkBox_3.Size = new Size(68, 17);
		checkBox_3.TabIndex = 5;
		checkBox_3.Text = Class439.smethod_0(-435343479);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_3.CheckedChanged += checkBox_10_CheckedChanged;
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(91, 52);
		checkBox_4.Name = Class439.smethod_0(-435343464);
		checkBox_4.Size = new Size(54, 17);
		checkBox_4.TabIndex = 4;
		checkBox_4.Text = Class439.smethod_0(-435343509);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_4.CheckedChanged += checkBox_10_CheckedChanged;
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(91, 30);
		checkBox_5.Name = Class439.smethod_0(-435343516);
		checkBox_5.Size = new Size(70, 17);
		checkBox_5.TabIndex = 3;
		checkBox_5.Text = Class439.smethod_0(-435343499);
		checkBox_5.UseVisualStyleBackColor = true;
		checkBox_5.CheckedChanged += checkBox_10_CheckedChanged;
		checkBox_6.AutoSize = true;
		checkBox_6.Location = new Point(10, 72);
		checkBox_6.Name = Class439.smethod_0(-435343548);
		checkBox_6.Size = new Size(83, 17);
		checkBox_6.TabIndex = 2;
		checkBox_6.Text = Class439.smethod_0(-435343574);
		checkBox_6.UseVisualStyleBackColor = true;
		checkBox_6.CheckedChanged += checkBox_10_CheckedChanged;
		checkBox_7.AutoSize = true;
		checkBox_7.Location = new Point(10, 50);
		checkBox_7.Name = Class439.smethod_0(-435343558);
		checkBox_7.Size = new Size(67, 17);
		checkBox_7.TabIndex = 1;
		checkBox_7.Text = Class439.smethod_0(-435343606);
		checkBox_7.UseVisualStyleBackColor = true;
		checkBox_7.CheckedChanged += checkBox_10_CheckedChanged;
		checkBox_8.AutoSize = true;
		checkBox_8.Location = new Point(10, 29);
		checkBox_8.Name = Class439.smethod_0(-435343612);
		checkBox_8.Size = new Size(64, 17);
		checkBox_8.TabIndex = 0;
		checkBox_8.Text = Class439.smethod_0(-435343593);
		checkBox_8.UseVisualStyleBackColor = true;
		checkBox_8.CheckedChanged += checkBox_10_CheckedChanged;
		textBox_3.Location = new Point(310, 11);
		textBox_3.Name = Class439.smethod_0(-435351256);
		textBox_3.Size = new Size(356, 20);
		textBox_3.TabIndex = 129;
		textBox_3.TextChanged += checkBox_10_CheckedChanged;
		label_10.AutoSize = true;
		label_10.Location = new Point(266, 14);
		label_10.Name = Class439.smethod_0(-435351259);
		label_10.Size = new Size(33, 13);
		label_10.TabIndex = 128;
		label_10.Text = Class439.smethod_0(-435361930);
		groupBox_6.Controls.Add(checkBox_10);
		groupBox_6.Controls.Add(label_21);
		groupBox_6.Controls.Add(numericUpDown_4);
		groupBox_6.Controls.Add(label_22);
		groupBox_6.Controls.Add(checkBox_9);
		groupBox_6.Controls.Add(radioButton_0);
		groupBox_6.Controls.Add(radioButton_1);
		groupBox_6.Controls.Add(numericUpDown_0);
		groupBox_6.Controls.Add(checkBox_2);
		groupBox_6.Controls.Add(label_11);
		groupBox_6.Controls.Add(numericUpDown_1);
		groupBox_6.Controls.Add(label_12);
		groupBox_6.Controls.Add(dateTimePicker_1);
		groupBox_6.Controls.Add(dateTimePicker_2);
		groupBox_6.Controls.Add(label_13);
		groupBox_6.Controls.Add(label_14);
		groupBox_6.Location = new Point(16, 382);
		groupBox_6.Name = Class439.smethod_0(-435351357);
		groupBox_6.Size = new Size(981, 73);
		groupBox_6.TabIndex = 119;
		groupBox_6.TabStop = false;
		groupBox_6.Text = Class439.smethod_0(-435351379);
		label_21.AutoSize = true;
		label_21.Location = new Point(591, 46);
		label_21.Name = Class439.smethod_0(-435343804);
		label_21.Size = new Size(47, 13);
		label_21.TabIndex = 97;
		label_21.Text = Class439.smethod_0(-435345486);
		numericUpDown_4.Location = new Point(539, 45);
		numericUpDown_4.Maximum = new decimal(new int[4] { 30, 0, 0, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435291987);
		numericUpDown_4.Size = new Size(44, 20);
		numericUpDown_4.TabIndex = 96;
		numericUpDown_4.ValueChanged += checkBox_10_CheckedChanged;
		label_22.AutoSize = true;
		label_22.Location = new Point(375, 47);
		label_22.Name = Class439.smethod_0(-435351110);
		label_22.Size = new Size(153, 13);
		label_22.TabIndex = 95;
		label_22.Text = Class439.smethod_0(-435292024);
		checkBox_9.AutoSize = true;
		checkBox_9.Checked = true;
		checkBox_9.CheckState = CheckState.Checked;
		checkBox_9.Location = new Point(764, 23);
		checkBox_9.Name = Class439.smethod_0(-435292049);
		checkBox_9.Size = new Size(188, 17);
		checkBox_9.TabIndex = 94;
		checkBox_9.Text = Class439.smethod_0(-435292041);
		checkBox_9.UseVisualStyleBackColor = true;
		checkBox_9.CheckedChanged += checkBox_10_CheckedChanged;
		radioButton_0.AutoSize = true;
		radioButton_0.Checked = true;
		radioButton_0.Location = new Point(225, 46);
		radioButton_0.Name = Class439.smethod_0(-435343918);
		radioButton_0.Size = new Size(120, 17);
		radioButton_0.TabIndex = 93;
		radioButton_0.TabStop = true;
		radioButton_0.Text = Class439.smethod_0(-435343942);
		radioButton_0.UseVisualStyleBackColor = true;
		radioButton_0.CheckedChanged += checkBox_10_CheckedChanged;
		radioButton_1.AutoSize = true;
		radioButton_1.Location = new Point(122, 46);
		radioButton_1.Name = Class439.smethod_0(-435344000);
		radioButton_1.Size = new Size(96, 17);
		radioButton_1.TabIndex = 92;
		radioButton_1.Text = Class439.smethod_0(-435343980);
		radioButton_1.UseVisualStyleBackColor = true;
		radioButton_1.CheckedChanged += checkBox_10_CheckedChanged;
		numericUpDown_0.Location = new Point(497, 21);
		numericUpDown_0.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435351514);
		numericUpDown_0.Size = new Size(48, 20);
		numericUpDown_0.TabIndex = 89;
		numericUpDown_0.ValueChanged += checkBox_10_CheckedChanged;
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(7, 46);
		checkBox_2.Name = Class439.smethod_0(-435344297);
		checkBox_2.Size = new Size(107, 17);
		checkBox_2.TabIndex = 91;
		checkBox_2.Text = Class439.smethod_0(-435344321);
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_2.CheckedChanged += checkBox_10_CheckedChanged;
		label_11.AutoSize = true;
		label_11.Location = new Point(414, 23);
		label_11.Name = Class439.smethod_0(-435351542);
		label_11.Size = new Size(67, 13);
		label_11.TabIndex = 88;
		label_11.Text = Class439.smethod_0(-435351521);
		numericUpDown_1.Location = new Point(684, 19);
		numericUpDown_1.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435350547);
		numericUpDown_1.Size = new Size(48, 20);
		numericUpDown_1.TabIndex = 87;
		numericUpDown_1.ValueChanged += checkBox_10_CheckedChanged;
		label_12.AutoSize = true;
		label_12.Location = new Point(569, 23);
		label_12.Name = Class439.smethod_0(-435350539);
		label_12.Size = new Size(104, 13);
		label_12.TabIndex = 86;
		label_12.Text = Class439.smethod_0(-435350572);
		dateTimePicker_1.CustomFormat = Class439.smethod_0(-435350607);
		dateTimePicker_1.Format = DateTimePickerFormat.Custom;
		dateTimePicker_1.Location = new Point(328, 21);
		dateTimePicker_1.Name = Class439.smethod_0(-435350656);
		dateTimePicker_1.ShowUpDown = true;
		dateTimePicker_1.Size = new Size(76, 20);
		dateTimePicker_1.TabIndex = 54;
		dateTimePicker_1.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_1.ValueChanged += checkBox_10_CheckedChanged;
		dateTimePicker_2.CustomFormat = Class439.smethod_0(-435350607);
		dateTimePicker_2.Format = DateTimePickerFormat.Custom;
		dateTimePicker_2.Location = new Point(125, 19);
		dateTimePicker_2.Name = Class439.smethod_0(-435350679);
		dateTimePicker_2.ShowUpDown = true;
		dateTimePicker_2.Size = new Size(76, 20);
		dateTimePicker_2.TabIndex = 53;
		dateTimePicker_2.Value = new DateTime(2017, 4, 19, 0, 0, 0, 0);
		dateTimePicker_2.ValueChanged += checkBox_10_CheckedChanged;
		label_13.AutoSize = true;
		label_13.Location = new Point(213, 23);
		label_13.Name = Class439.smethod_0(-435350665);
		label_13.Size = new Size(92, 13);
		label_13.TabIndex = 52;
		label_13.Text = Class439.smethod_0(-435350691);
		label_14.AutoSize = true;
		label_14.Location = new Point(6, 23);
		label_14.Name = Class439.smethod_0(-435350726);
		label_14.Size = new Size(92, 13);
		label_14.TabIndex = 51;
		label_14.Text = Class439.smethod_0(-435350783);
		checkBox_10.AutoSize = true;
		checkBox_10.Location = new Point(664, 47);
		checkBox_10.Name = Class439.smethod_0(-435292115);
		checkBox_10.Size = new Size(66, 17);
		checkBox_10.TabIndex = 98;
		checkBox_10.Text = Class439.smethod_0(-435292111);
		checkBox_10.UseVisualStyleBackColor = true;
		checkBox_10.CheckedChanged += checkBox_10_CheckedChanged;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(1333, 746);
		base.Controls.Add(tabControl_0);
		base.Controls.Add(panel_0);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435292157);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435360187);
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		contextMenuStrip_1.ResumeLayout(performLayout: false);
		contextMenuStrip_2.ResumeLayout(performLayout: false);
		panel_0.ResumeLayout(performLayout: false);
		panel_0.PerformLayout();
		tabControl_0.ResumeLayout(performLayout: false);
		tabPage_0.ResumeLayout(performLayout: false);
		panel_1.ResumeLayout(performLayout: false);
		panel_2.ResumeLayout(performLayout: false);
		tabControl_1.ResumeLayout(performLayout: false);
		tabPage_1.ResumeLayout(performLayout: false);
		panel_3.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_0).EndInit();
		((ISupportInitialize)dataGridView_1).EndInit();
		panel_4.ResumeLayout(performLayout: false);
		panel_4.PerformLayout();
		tabPage_2.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_2).EndInit();
		((ISupportInitialize)dataGridView_3).EndInit();
		panel_5.ResumeLayout(performLayout: false);
		panel_5.PerformLayout();
		((ISupportInitialize)dataGridView_4).EndInit();
		tabPage_3.ResumeLayout(performLayout: false);
		panel_6.ResumeLayout(performLayout: false);
		panel_6.PerformLayout();
		tabPage_4.ResumeLayout(performLayout: false);
		tabPage_4.PerformLayout();
		groupBox_7.ResumeLayout(performLayout: false);
		groupBox_7.PerformLayout();
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		((ISupportInitialize)numericUpDown_3).EndInit();
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		((ISupportInitialize)numericUpDown_2).EndInit();
		groupBox_3.ResumeLayout(performLayout: false);
		groupBox_3.PerformLayout();
		groupBox_4.ResumeLayout(performLayout: false);
		groupBox_5.ResumeLayout(performLayout: false);
		groupBox_5.PerformLayout();
		groupBox_6.ResumeLayout(performLayout: false);
		groupBox_6.PerformLayout();
		((ISupportInitialize)numericUpDown_4).EndInit();
		((ISupportInitialize)numericUpDown_0).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		ResumeLayout(performLayout: false);
	}

	private void method_4()
	{
		GClass30.smethod_12(statisticalStrategy_0.label, statisticalStrategy_0.ActivityLog, string.Empty, bool_0: true);
	}

	private void method_5()
	{
		statisticalStrategy_0.CloseAllPositions();
	}
}
