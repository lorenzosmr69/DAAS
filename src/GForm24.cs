using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DAAS.Strategies.HybridHedgeCL;

public sealed class GForm24 : Form
{
	private OrderManagmentOptions orderManagmentOptions_0;

	private GClass57 gclass57_0;

	private IContainer icontainer_0;

	private NumericUpDown numericUpDown_0;

	private Label label_0;

	private NumericUpDown numericUpDown_1;

	private Label label_1;

	private NumericUpDown numericUpDown_2;

	private Label label_2;

	private NumericUpDown numericUpDown_3;

	private Label label_3;

	private CheckBox checkBox_0;

	private Button button_0;

	private Button button_1;

	private Label label_4;

	private ComboBox comboBox_0;

	private CheckBox checkBox_1;

	private NumericUpDown numericUpDown_4;

	private Label label_5;

	private CheckBox checkBox_2;

	private Label label_6;

	private Label label_7;

	private NumericUpDown numericUpDown_5;

	private Label label_8;

	private NumericUpDown numericUpDown_6;

	private Label label_9;

	private CheckBox checkBox_3;

	public DataGridView dataGridView_0;

	private NumericUpDown numericUpDown_7;

	private Label label_10;

	private NumericUpDown numericUpDown_8;

	private Label label_11;

	private ComboBox comboBox_1;

	private Label label_12;

	public GroupBox groupBox_0;

	public ContextMenuStrip contextMenuStrip_0;

	public ToolStripMenuItem toolStripMenuItem_0;

	public ToolStripMenuItem toolStripMenuItem_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_5;

	private Label label_13;

	private NumericUpDown numericUpDown_9;

	private NumericUpDown numericUpDown_10;

	private Label label_14;

	private NumericUpDown numericUpDown_11;

	private Label label_15;

	private Label label_16;

	private NumericUpDown numericUpDown_12;

	private CheckBox checkBox_4;

	private CheckBox checkBox_5;

	private Label label_17;

	private Label label_18;

	private NumericUpDown numericUpDown_13;

	private Label label_19;

	private Label label_20;

	private NumericUpDown numericUpDown_14;

	public GForm24(OrderManagmentOptions orderManagmentOptions_1, GClass57 gclass57_1, string string_0)
	{
		orderManagmentOptions_0 = orderManagmentOptions_1;
		method_3();
		gclass57_0 = gclass57_1;
		method_0();
		method_1();
	}

	private void method_0()
	{
		checkBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368514));
		label_3.Text = gclass57_0.method_3(Class439.smethod_0(-435308783));
		label_2.Text = gclass57_0.method_3(Class439.smethod_0(-435308817));
		label_1.Text = gclass57_0.method_3(Class439.smethod_0(-435355373));
		label_0.Text = gclass57_0.method_3(Class439.smethod_0(-435355417));
		label_5.Text = gclass57_0.method_3(Class439.smethod_0(-435355445));
		label_4.Text = gclass57_0.method_3(Class439.smethod_0(-435332114));
		checkBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435308827));
		label_8.Text = gclass57_0.method_3(Class439.smethod_0(-435308813));
		checkBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435308855));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435329109));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435329119));
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (method_2())
		{
			base.DialogResult = DialogResult.OK;
		}
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void method_1()
	{
		checkBox_0.Checked = orderManagmentOptions_0.Enabled;
		numericUpDown_3.Value = (decimal)orderManagmentOptions_0.SL;
		numericUpDown_2.Value = (decimal)orderManagmentOptions_0.TP;
		numericUpDown_1.Value = (decimal)orderManagmentOptions_0.MinProfit;
		numericUpDown_0.Value = (decimal)orderManagmentOptions_0.TrailingStep;
		checkBox_1.Checked = orderManagmentOptions_0.MovetoBreakEven;
		comboBox_0.SelectedItem = orderManagmentOptions_0.trailingUnits;
		numericUpDown_4.Value = (decimal)orderManagmentOptions_0.OrderLifetime;
		numericUpDown_13.Value = (decimal)orderManagmentOptions_0.HedgeLifetime;
		numericUpDown_5.Value = orderManagmentOptions_0.DelayForOpenFast;
		checkBox_2.Checked = orderManagmentOptions_0.DynamicTakeProfit;
		numericUpDown_6.Value = (decimal)orderManagmentOptions_0.BreakevenLevel;
		comboBox_1.SelectedItem = orderManagmentOptions_0.Priority;
		numericUpDown_9.Value = orderManagmentOptions_0.HedgeTime;
		checkBox_3.Checked = orderManagmentOptions_0.PartialOpenEnabled;
		numericUpDown_8.Value = (decimal)orderManagmentOptions_0.MinLot;
		numericUpDown_7.Value = (decimal)orderManagmentOptions_0.LotStep;
		numericUpDown_11.Value = (decimal)orderManagmentOptions_0.MinLot2;
		numericUpDown_10.Value = (decimal)orderManagmentOptions_0.LotStep2;
		checkBox_5.Checked = orderManagmentOptions_0.HedgeBreakeven;
		checkBox_4.Checked = orderManagmentOptions_0.HedgeSL;
		numericUpDown_12.Value = orderManagmentOptions_0.TPDelay;
		numericUpDown_14.Value = orderManagmentOptions_0.CloseDelay;
		for (int i = 0; i < orderManagmentOptions_0.partialOpenLevels.Count; i++)
		{
			orderManagmentOptions_0.partialOpenLevels[i].level = i + 1;
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			object[] values = orderManagmentOptions_0.partialOpenLevels[i].toGridRow();
			rows.Add(values);
		}
	}

	private bool method_2()
	{
		orderManagmentOptions_0.Enabled = checkBox_0.Checked;
		orderManagmentOptions_0.SL = (double)numericUpDown_3.Value;
		orderManagmentOptions_0.TP = (double)numericUpDown_2.Value;
		orderManagmentOptions_0.MinProfit = (double)numericUpDown_1.Value;
		orderManagmentOptions_0.TrailingStep = (double)numericUpDown_0.Value;
		orderManagmentOptions_0.MovetoBreakEven = checkBox_1.Checked;
		orderManagmentOptions_0.trailingUnits = comboBox_0.SelectedItem.ToString();
		orderManagmentOptions_0.OrderLifetime = (double)numericUpDown_4.Value;
		orderManagmentOptions_0.HedgeLifetime = (double)numericUpDown_13.Value;
		orderManagmentOptions_0.DelayForOpenFast = (int)numericUpDown_5.Value;
		orderManagmentOptions_0.DynamicTakeProfit = checkBox_2.Checked;
		orderManagmentOptions_0.BreakevenLevel = (double)numericUpDown_6.Value;
		orderManagmentOptions_0.Priority = comboBox_1.SelectedItem.ToString();
		orderManagmentOptions_0.HedgeTime = (int)numericUpDown_9.Value;
		orderManagmentOptions_0.PartialOpenEnabled = checkBox_3.Checked;
		orderManagmentOptions_0.MinLot = (double)numericUpDown_8.Value;
		orderManagmentOptions_0.LotStep = (double)numericUpDown_7.Value;
		orderManagmentOptions_0.MinLot2 = (double)numericUpDown_11.Value;
		orderManagmentOptions_0.LotStep2 = (double)numericUpDown_10.Value;
		orderManagmentOptions_0.HedgeBreakeven = checkBox_5.Checked;
		orderManagmentOptions_0.HedgeSL = checkBox_4.Checked;
		orderManagmentOptions_0.TPDelay = (int)numericUpDown_12.Value;
		orderManagmentOptions_0.CloseDelay = (int)numericUpDown_14.Value;
		if (orderManagmentOptions_0.partialOpenLevels.Count > 0)
		{
			double num = 0.0;
			for (int i = 0; i < orderManagmentOptions_0.partialOpenLevels.Count; i++)
			{
				num += (double)orderManagmentOptions_0.partialOpenLevels[i].percent;
			}
			if (num != 100.0)
			{
				MessageBox.Show(Class439.smethod_0(-435308857));
				return false;
			}
		}
		return true;
	}

	private void comboBox_0_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (comboBox_0.SelectedItem.ToString() == Class439.smethod_0(-435349697))
		{
			numericUpDown_3.DecimalPlaces = 0;
			numericUpDown_2.DecimalPlaces = 0;
			numericUpDown_1.DecimalPlaces = 0;
			numericUpDown_0.DecimalPlaces = 0;
			numericUpDown_6.DecimalPlaces = 0;
		}
		else
		{
			numericUpDown_3.DecimalPlaces = 3;
			numericUpDown_2.DecimalPlaces = 3;
			numericUpDown_1.DecimalPlaces = 3;
			numericUpDown_0.DecimalPlaces = 3;
			numericUpDown_6.DecimalPlaces = 3;
		}
	}

	private void dataGridView_0_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void toolStripMenuItem_0_Click(object sender, EventArgs e)
	{
		PartialOpenLevel partialOpenLevel = new PartialOpenLevel();
		partialOpenLevel.level = orderManagmentOptions_0.partialOpenLevels.Count + 1;
		double num = 0.0;
		for (int i = 0; i < orderManagmentOptions_0.partialOpenLevels.Count; i++)
		{
			num += (double)orderManagmentOptions_0.partialOpenLevels[i].percent;
		}
		partialOpenLevel.percent = (int)Math.Max(100.0 - num, 0.0);
		orderManagmentOptions_0.partialOpenLevels.Add(partialOpenLevel);
		DataGridViewRowCollection rows = dataGridView_0.Rows;
		object[] values = partialOpenLevel.toGridRow();
		rows.Add(values);
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedRows.Count != 0)
		{
			int index = dataGridView_0.SelectedRows[0].Index;
			orderManagmentOptions_0.partialOpenLevels.RemoveAt(index);
			dataGridView_0.Rows.Clear();
			for (int i = 0; i < orderManagmentOptions_0.partialOpenLevels.Count; i++)
			{
				orderManagmentOptions_0.partialOpenLevels[i].level = i + 1;
				DataGridViewRowCollection rows = dataGridView_0.Rows;
				object[] values = orderManagmentOptions_0.partialOpenLevels[i].toGridRow();
				rows.Add(values);
			}
		}
	}

	private void dataGridView_0_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= orderManagmentOptions_0.partialOpenLevels.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewTextBoxColumn_1.DisplayIndex)
			{
				orderManagmentOptions_0.partialOpenLevels[num].percent = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_2.DisplayIndex)
			{
				orderManagmentOptions_0.partialOpenLevels[num].TP = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_3.DisplayIndex)
			{
				orderManagmentOptions_0.partialOpenLevels[num].SL = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_4.DisplayIndex)
			{
				orderManagmentOptions_0.partialOpenLevels[num].MinProfit = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_5.DisplayIndex)
			{
				orderManagmentOptions_0.partialOpenLevels[num].TrailingStep = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406247) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
		numericUpDown_0 = new NumericUpDown();
		label_0 = new Label();
		numericUpDown_1 = new NumericUpDown();
		label_1 = new Label();
		numericUpDown_2 = new NumericUpDown();
		label_2 = new Label();
		numericUpDown_3 = new NumericUpDown();
		label_3 = new Label();
		checkBox_0 = new CheckBox();
		button_0 = new Button();
		button_1 = new Button();
		label_4 = new Label();
		comboBox_0 = new ComboBox();
		checkBox_1 = new CheckBox();
		numericUpDown_4 = new NumericUpDown();
		label_5 = new Label();
		checkBox_2 = new CheckBox();
		label_6 = new Label();
		label_7 = new Label();
		numericUpDown_5 = new NumericUpDown();
		label_8 = new Label();
		numericUpDown_6 = new NumericUpDown();
		label_9 = new Label();
		groupBox_0 = new GroupBox();
		numericUpDown_10 = new NumericUpDown();
		label_14 = new Label();
		numericUpDown_11 = new NumericUpDown();
		label_15 = new Label();
		numericUpDown_7 = new NumericUpDown();
		label_10 = new Label();
		numericUpDown_8 = new NumericUpDown();
		label_11 = new Label();
		dataGridView_0 = new DataGridView();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_3 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_4 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_5 = new DataGridViewTextBoxColumn();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		checkBox_3 = new CheckBox();
		comboBox_1 = new ComboBox();
		label_12 = new Label();
		label_13 = new Label();
		numericUpDown_9 = new NumericUpDown();
		label_16 = new Label();
		numericUpDown_12 = new NumericUpDown();
		checkBox_4 = new CheckBox();
		checkBox_5 = new CheckBox();
		label_17 = new Label();
		label_18 = new Label();
		numericUpDown_13 = new NumericUpDown();
		label_19 = new Label();
		label_20 = new Label();
		numericUpDown_14 = new NumericUpDown();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		((ISupportInitialize)numericUpDown_2).BeginInit();
		((ISupportInitialize)numericUpDown_3).BeginInit();
		((ISupportInitialize)numericUpDown_4).BeginInit();
		((ISupportInitialize)numericUpDown_5).BeginInit();
		((ISupportInitialize)numericUpDown_6).BeginInit();
		groupBox_0.SuspendLayout();
		((ISupportInitialize)numericUpDown_10).BeginInit();
		((ISupportInitialize)numericUpDown_11).BeginInit();
		((ISupportInitialize)numericUpDown_7).BeginInit();
		((ISupportInitialize)numericUpDown_8).BeginInit();
		((ISupportInitialize)dataGridView_0).BeginInit();
		contextMenuStrip_0.SuspendLayout();
		((ISupportInitialize)numericUpDown_9).BeginInit();
		((ISupportInitialize)numericUpDown_12).BeginInit();
		((ISupportInitialize)numericUpDown_13).BeginInit();
		((ISupportInitialize)numericUpDown_14).BeginInit();
		SuspendLayout();
		numericUpDown_0.Location = new Point(89, 96);
		numericUpDown_0.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435308870);
		numericUpDown_0.Size = new Size(75, 20);
		numericUpDown_0.TabIndex = 53;
		numericUpDown_0.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		label_0.AutoSize = true;
		label_0.Location = new Point(15, 99);
		label_0.Name = Class439.smethod_0(-435349816);
		label_0.Size = new Size(64, 13);
		label_0.TabIndex = 52;
		label_0.Text = Class439.smethod_0(-435349795);
		numericUpDown_1.Location = new Point(89, 74);
		numericUpDown_1.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435334685);
		numericUpDown_1.Size = new Size(75, 20);
		numericUpDown_1.TabIndex = 51;
		numericUpDown_1.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_1.AutoSize = true;
		label_1.Location = new Point(18, 76);
		label_1.Name = Class439.smethod_0(-435349836);
		label_1.Size = new Size(50, 13);
		label_1.TabIndex = 50;
		label_1.Text = Class439.smethod_0(-435349861);
		numericUpDown_2.Location = new Point(89, 52);
		numericUpDown_2.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_2.Name = Class439.smethod_0(-435308913);
		numericUpDown_2.Size = new Size(75, 20);
		numericUpDown_2.TabIndex = 49;
		numericUpDown_2.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_2.AutoSize = true;
		label_2.Location = new Point(18, 56);
		label_2.Name = Class439.smethod_0(-435349895);
		label_2.Size = new Size(55, 13);
		label_2.TabIndex = 48;
		label_2.Text = Class439.smethod_0(-435349939);
		numericUpDown_3.Location = new Point(89, 32);
		numericUpDown_3.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_3.Name = Class439.smethod_0(-435308897);
		numericUpDown_3.Size = new Size(75, 20);
		numericUpDown_3.TabIndex = 47;
		numericUpDown_3.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		label_3.AutoSize = true;
		label_3.Location = new Point(18, 35);
		label_3.Name = Class439.smethod_0(-435349981);
		label_3.Size = new Size(47, 13);
		label_3.TabIndex = 46;
		label_3.Text = Class439.smethod_0(-435349967);
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(18, 12);
		checkBox_0.Name = Class439.smethod_0(-435333934);
		checkBox_0.Size = new Size(65, 17);
		checkBox_0.TabIndex = 45;
		checkBox_0.Text = Class439.smethod_0(-435340321);
		checkBox_0.UseVisualStyleBackColor = true;
		button_0.Location = new Point(475, 427);
		button_0.Name = Class439.smethod_0(-435388222);
		button_0.Size = new Size(54, 23);
		button_0.TabIndex = 54;
		button_0.Text = Class439.smethod_0(-435391000);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(534, 427);
		button_1.Name = Class439.smethod_0(-435388174);
		button_1.Size = new Size(63, 23);
		button_1.TabIndex = 55;
		button_1.Text = Class439.smethod_0(-435380492);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		label_4.AutoSize = true;
		label_4.Location = new Point(41, 123);
		label_4.Name = Class439.smethod_0(-435349733);
		label_4.Size = new Size(31, 13);
		label_4.TabIndex = 56;
		label_4.Text = Class439.smethod_0(-435349782);
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435349697),
			Class439.smethod_0(-435370554)
		});
		comboBox_0.Location = new Point(88, 120);
		comboBox_0.Name = Class439.smethod_0(-435308945);
		comboBox_0.Size = new Size(75, 21);
		comboBox_0.TabIndex = 57;
		comboBox_0.SelectedIndexChanged += comboBox_0_SelectedIndexChanged;
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(2, 435);
		checkBox_1.Name = Class439.smethod_0(-435308935);
		checkBox_1.Size = new Size(119, 17);
		checkBox_1.TabIndex = 58;
		checkBox_1.Text = Class439.smethod_0(-435308977);
		checkBox_1.UseVisualStyleBackColor = true;
		numericUpDown_4.Location = new Point(89, 147);
		numericUpDown_4.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435337589);
		numericUpDown_4.Size = new Size(74, 20);
		numericUpDown_4.TabIndex = 60;
		label_5.AutoSize = true;
		label_5.Location = new Point(9, 149);
		label_5.Name = Class439.smethod_0(-435349693);
		label_5.Size = new Size(68, 13);
		label_5.TabIndex = 59;
		label_5.Text = Class439.smethod_0(-435349718);
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(1, 412);
		checkBox_2.Name = Class439.smethod_0(-435308969);
		checkBox_2.Size = new Size(117, 17);
		checkBox_2.TabIndex = 63;
		checkBox_2.Text = Class439.smethod_0(-435308995);
		checkBox_2.UseVisualStyleBackColor = true;
		label_6.AutoSize = true;
		label_6.Location = new Point(169, 149);
		label_6.Name = Class439.smethod_0(-435411506);
		label_6.Size = new Size(24, 13);
		label_6.TabIndex = 64;
		label_6.Text = Class439.smethod_0(-435349662);
		label_7.AutoSize = true;
		label_7.Location = new Point(168, 206);
		label_7.Name = Class439.smethod_0(-435387473);
		label_7.Size = new Size(20, 13);
		label_7.TabIndex = 68;
		label_7.Text = Class439.smethod_0(-435346665);
		numericUpDown_5.Location = new Point(88, 204);
		numericUpDown_5.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_5.Name = Class439.smethod_0(-435309029);
		numericUpDown_5.Size = new Size(74, 20);
		numericUpDown_5.TabIndex = 67;
		label_8.AutoSize = true;
		label_8.Location = new Point(8, 206);
		label_8.Name = Class439.smethod_0(-435308064);
		label_8.Size = new Size(67, 13);
		label_8.TabIndex = 66;
		label_8.Text = Class439.smethod_0(-435308082);
		numericUpDown_6.Location = new Point(88, 229);
		numericUpDown_6.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_6.Minimum = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		numericUpDown_6.Name = Class439.smethod_0(-435308068);
		numericUpDown_6.Size = new Size(75, 20);
		numericUpDown_6.TabIndex = 70;
		label_9.AutoSize = true;
		label_9.Location = new Point(-1, 231);
		label_9.Name = Class439.smethod_0(-435387401);
		label_9.Size = new Size(84, 13);
		label_9.TabIndex = 69;
		label_9.Text = Class439.smethod_0(-435308121);
		groupBox_0.Controls.Add(numericUpDown_10);
		groupBox_0.Controls.Add(label_14);
		groupBox_0.Controls.Add(numericUpDown_11);
		groupBox_0.Controls.Add(label_15);
		groupBox_0.Controls.Add(numericUpDown_7);
		groupBox_0.Controls.Add(label_10);
		groupBox_0.Controls.Add(numericUpDown_8);
		groupBox_0.Controls.Add(label_11);
		groupBox_0.Controls.Add(dataGridView_0);
		groupBox_0.Controls.Add(checkBox_3);
		groupBox_0.Location = new Point(217, 12);
		groupBox_0.Name = Class439.smethod_0(-435308151);
		groupBox_0.Size = new Size(373, 386);
		groupBox_0.TabIndex = 71;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435308142);
		numericUpDown_10.DecimalPlaces = 2;
		numericUpDown_10.Location = new Point(223, 351);
		numericUpDown_10.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_10.Name = Class439.smethod_0(-435348636);
		numericUpDown_10.Size = new Size(74, 20);
		numericUpDown_10.TabIndex = 60;
		numericUpDown_10.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_14.AutoSize = true;
		label_14.Location = new Point(163, 351);
		label_14.Name = Class439.smethod_0(-435387769);
		label_14.Size = new Size(54, 13);
		label_14.TabIndex = 59;
		label_14.Text = Class439.smethod_0(-435348665);
		numericUpDown_11.DecimalPlaces = 2;
		numericUpDown_11.Location = new Point(223, 325);
		numericUpDown_11.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_11.Name = Class439.smethod_0(-435348652);
		numericUpDown_11.Size = new Size(74, 20);
		numericUpDown_11.TabIndex = 58;
		numericUpDown_11.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_15.AutoSize = true;
		label_15.Location = new Point(165, 331);
		label_15.Name = Class439.smethod_0(-435344796);
		label_15.Size = new Size(47, 13);
		label_15.TabIndex = 57;
		label_15.Text = Class439.smethod_0(-435348682);
		numericUpDown_7.DecimalPlaces = 2;
		numericUpDown_7.Location = new Point(72, 351);
		numericUpDown_7.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_7.Name = Class439.smethod_0(-435348730);
		numericUpDown_7.Size = new Size(74, 20);
		numericUpDown_7.TabIndex = 56;
		numericUpDown_7.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_10.AutoSize = true;
		label_10.Location = new Point(12, 351);
		label_10.Name = Class439.smethod_0(-435348714);
		label_10.Size = new Size(54, 13);
		label_10.TabIndex = 55;
		label_10.Text = Class439.smethod_0(-435348761);
		numericUpDown_8.DecimalPlaces = 2;
		numericUpDown_8.Location = new Point(72, 325);
		numericUpDown_8.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_8.Name = Class439.smethod_0(-435348748);
		numericUpDown_8.Size = new Size(74, 20);
		numericUpDown_8.TabIndex = 54;
		numericUpDown_8.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_11.AutoSize = true;
		label_11.Location = new Point(13, 331);
		label_11.Name = Class439.smethod_0(-435348793);
		label_11.Size = new Size(47, 13);
		label_11.TabIndex = 53;
		label_11.Text = Class439.smethod_0(-435348777);
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = SystemColors.Control;
		dataGridViewCellStyle.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.True;
		dataGridView_0.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dataGridView_0.ColumnHeadersHeight = 42;
		dataGridView_0.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewTextBoxColumn_5);
		dataGridView_0.ContextMenuStrip = contextMenuStrip_0;
		dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle2.BackColor = SystemColors.Window;
		dataGridViewCellStyle2.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
		dataGridView_0.DefaultCellStyle = dataGridViewCellStyle2;
		dataGridView_0.GridColor = SystemColors.ButtonHighlight;
		dataGridView_0.Location = new Point(15, 44);
		dataGridView_0.MultiSelect = false;
		dataGridView_0.Name = Class439.smethod_0(-435308186);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.RowHeadersWidth = 51;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.ShowCellToolTips = false;
		dataGridView_0.Size = new Size(343, 275);
		dataGridView_0.TabIndex = 47;
		dataGridView_0.CellContentClick += dataGridView_0_CellContentClick;
		dataGridView_0.CellValueChanged += dataGridView_0_CellValueChanged;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435336349);
		dataGridViewTextBoxColumn_0.MinimumWidth = 6;
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435308213);
		dataGridViewTextBoxColumn_0.ReadOnly = true;
		dataGridViewTextBoxColumn_0.Width = 50;
		dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
		dataGridViewTextBoxColumn_1.DefaultCellStyle = dataGridViewCellStyle3;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435308219);
		dataGridViewTextBoxColumn_1.MinimumWidth = 6;
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435308246);
		dataGridViewTextBoxColumn_1.Width = 70;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435342025);
		dataGridViewTextBoxColumn_2.MinimumWidth = 6;
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435308230);
		dataGridViewTextBoxColumn_2.Width = 50;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435308279);
		dataGridViewTextBoxColumn_3.MinimumWidth = 6;
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435354288);
		dataGridViewTextBoxColumn_3.Width = 50;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435349861);
		dataGridViewTextBoxColumn_4.MinimumWidth = 6;
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435354409);
		dataGridViewTextBoxColumn_4.Width = 50;
		dataGridViewTextBoxColumn_5.HeaderText = Class439.smethod_0(-435349795);
		dataGridViewTextBoxColumn_5.MinimumWidth = 6;
		dataGridViewTextBoxColumn_5.Name = Class439.smethod_0(-435308281);
		dataGridViewTextBoxColumn_5.Width = 50;
		contextMenuStrip_0.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[2] { toolStripMenuItem_0, toolStripMenuItem_1 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_0.Size = new Size(118, 48);
		toolStripMenuItem_0.Name = Class439.smethod_0(-435355914);
		toolStripMenuItem_0.Size = new Size(117, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435407359);
		toolStripMenuItem_0.Click += toolStripMenuItem_0_Click;
		toolStripMenuItem_1.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_1.Size = new Size(117, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(15, 19);
		checkBox_3.Name = Class439.smethod_0(-435306924);
		checkBox_3.Size = new Size(65, 17);
		checkBox_3.TabIndex = 46;
		checkBox_3.Text = Class439.smethod_0(-435340321);
		checkBox_3.UseVisualStyleBackColor = true;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435330375),
			Class439.smethod_0(-435330564)
		});
		comboBox_1.Location = new Point(85, 335);
		comboBox_1.Name = Class439.smethod_0(-435308300);
		comboBox_1.Size = new Size(75, 21);
		comboBox_1.TabIndex = 73;
		label_12.AutoSize = true;
		label_12.Location = new Point(38, 338);
		label_12.Name = Class439.smethod_0(-435387676);
		label_12.Size = new Size(38, 13);
		label_12.TabIndex = 72;
		label_12.Text = Class439.smethod_0(-435308347);
		label_13.AutoSize = true;
		label_13.Location = new Point(149, 310);
		label_13.Name = Class439.smethod_0(-435308401);
		label_13.Size = new Size(24, 13);
		label_13.TabIndex = 76;
		label_13.Text = Class439.smethod_0(-435349662);
		numericUpDown_9.Location = new Point(88, 307);
		numericUpDown_9.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_9.Name = Class439.smethod_0(-435306960);
		numericUpDown_9.Size = new Size(53, 20);
		numericUpDown_9.TabIndex = 75;
		label_16.AutoSize = true;
		label_16.Location = new Point(24, 257);
		label_16.Name = Class439.smethod_0(-435343935);
		label_16.Size = new Size(49, 13);
		label_16.TabIndex = 86;
		label_16.Text = Class439.smethod_0(-435307866);
		numericUpDown_12.Location = new Point(87, 255);
		numericUpDown_12.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_12.Name = Class439.smethod_0(-435307002);
		numericUpDown_12.Size = new Size(73, 20);
		numericUpDown_12.TabIndex = 85;
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(2, 370);
		checkBox_4.Name = Class439.smethod_0(-435307758);
		checkBox_4.Size = new Size(79, 17);
		checkBox_4.TabIndex = 88;
		checkBox_4.Text = Class439.smethod_0(-435307806);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(2, 393);
		checkBox_5.Name = Class439.smethod_0(-435307743);
		checkBox_5.Size = new Size(112, 17);
		checkBox_5.TabIndex = 87;
		checkBox_5.Text = Class439.smethod_0(-435307768);
		checkBox_5.UseVisualStyleBackColor = true;
		label_17.AutoSize = true;
		label_17.Location = new Point(7, 309);
		label_17.Name = Class439.smethod_0(-435344866);
		label_17.Size = new Size(72, 13);
		label_17.TabIndex = 89;
		label_17.Text = Class439.smethod_0(-435306986);
		label_18.AutoSize = true;
		label_18.Location = new Point(166, 178);
		label_18.Name = Class439.smethod_0(-435349193);
		label_18.Size = new Size(24, 13);
		label_18.TabIndex = 92;
		label_18.Text = Class439.smethod_0(-435349662);
		numericUpDown_13.Location = new Point(86, 176);
		numericUpDown_13.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_13.Name = Class439.smethod_0(-435307855);
		numericUpDown_13.Size = new Size(74, 20);
		numericUpDown_13.TabIndex = 91;
		label_19.AutoSize = true;
		label_19.Location = new Point(6, 178);
		label_19.Name = Class439.smethod_0(-435349231);
		label_19.Size = new Size(74, 13);
		label_19.TabIndex = 90;
		label_19.Text = Class439.smethod_0(-435307877);
		label_20.AutoSize = true;
		label_20.Location = new Point(23, 283);
		label_20.Name = Class439.smethod_0(-435349327);
		label_20.Size = new Size(61, 13);
		label_20.TabIndex = 94;
		label_20.Text = Class439.smethod_0(-435307824);
		numericUpDown_14.Location = new Point(86, 281);
		numericUpDown_14.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_14.Name = Class439.smethod_0(-435344751);
		numericUpDown_14.Size = new Size(73, 20);
		numericUpDown_14.TabIndex = 93;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(609, 458);
		base.Controls.Add(label_20);
		base.Controls.Add(numericUpDown_14);
		base.Controls.Add(label_18);
		base.Controls.Add(numericUpDown_13);
		base.Controls.Add(label_19);
		base.Controls.Add(label_17);
		base.Controls.Add(checkBox_4);
		base.Controls.Add(checkBox_5);
		base.Controls.Add(label_16);
		base.Controls.Add(numericUpDown_12);
		base.Controls.Add(label_13);
		base.Controls.Add(numericUpDown_9);
		base.Controls.Add(comboBox_1);
		base.Controls.Add(label_12);
		base.Controls.Add(groupBox_0);
		base.Controls.Add(numericUpDown_6);
		base.Controls.Add(label_9);
		base.Controls.Add(label_7);
		base.Controls.Add(numericUpDown_5);
		base.Controls.Add(label_8);
		base.Controls.Add(label_6);
		base.Controls.Add(checkBox_2);
		base.Controls.Add(numericUpDown_4);
		base.Controls.Add(label_5);
		base.Controls.Add(checkBox_1);
		base.Controls.Add(comboBox_0);
		base.Controls.Add(label_4);
		base.Controls.Add(button_1);
		base.Controls.Add(button_0);
		base.Controls.Add(numericUpDown_0);
		base.Controls.Add(label_0);
		base.Controls.Add(numericUpDown_1);
		base.Controls.Add(label_1);
		base.Controls.Add(numericUpDown_2);
		base.Controls.Add(label_2);
		base.Controls.Add(numericUpDown_3);
		base.Controls.Add(label_3);
		base.Controls.Add(checkBox_0);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Name = Class439.smethod_0(-435308442);
		base.StartPosition = FormStartPosition.CenterParent;
		Text = Class439.smethod_0(-435308428);
		((ISupportInitialize)numericUpDown_0).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		((ISupportInitialize)numericUpDown_2).EndInit();
		((ISupportInitialize)numericUpDown_3).EndInit();
		((ISupportInitialize)numericUpDown_4).EndInit();
		((ISupportInitialize)numericUpDown_5).EndInit();
		((ISupportInitialize)numericUpDown_6).EndInit();
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		((ISupportInitialize)numericUpDown_10).EndInit();
		((ISupportInitialize)numericUpDown_11).EndInit();
		((ISupportInitialize)numericUpDown_7).EndInit();
		((ISupportInitialize)numericUpDown_8).EndInit();
		((ISupportInitialize)dataGridView_0).EndInit();
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		((ISupportInitialize)numericUpDown_9).EndInit();
		((ISupportInitialize)numericUpDown_12).EndInit();
		((ISupportInitialize)numericUpDown_13).EndInit();
		((ISupportInitialize)numericUpDown_14).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
