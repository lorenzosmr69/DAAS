using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DAAS.Strategies.MultiHedge;

public sealed class GForm52 : Form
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

	private CheckBox checkBox_4;

	private Label label_13;

	private NumericUpDown numericUpDown_9;

	private NumericUpDown numericUpDown_10;

	private Label label_14;

	private NumericUpDown numericUpDown_11;

	private Label label_15;

	public GForm52(OrderManagmentOptions orderManagmentOptions_1, GClass57 gclass57_1, string string_0)
	{
		orderManagmentOptions_0 = orderManagmentOptions_1;
		method_3();
		gclass57_0 = gclass57_1;
		method_0();
		method_1();
		if (string_0[11] == '0')
		{
			groupBox_0.Visible = false;
			base.Width = 214;
		}
		if (string_0[13] == '0')
		{
			checkBox_4.Visible = false;
			numericUpDown_9.Visible = false;
			label_13.Visible = false;
		}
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
		numericUpDown_5.Value = orderManagmentOptions_0.DelayForOpenFast;
		checkBox_2.Checked = orderManagmentOptions_0.DynamicTakeProfit;
		numericUpDown_6.Value = (decimal)orderManagmentOptions_0.BreakevenLevel;
		comboBox_1.SelectedItem = orderManagmentOptions_0.Priority;
		checkBox_4.Checked = orderManagmentOptions_0.HybridHedgeEnabled;
		numericUpDown_9.Value = orderManagmentOptions_0.HybridTime;
		checkBox_3.Checked = orderManagmentOptions_0.PartialCloseEnabled;
		numericUpDown_8.Value = (decimal)orderManagmentOptions_0.MinLot;
		numericUpDown_7.Value = (decimal)orderManagmentOptions_0.LotStep;
		numericUpDown_11.Value = (decimal)orderManagmentOptions_0.MinLot2;
		numericUpDown_10.Value = (decimal)orderManagmentOptions_0.LotStep2;
		for (int i = 0; i < orderManagmentOptions_0.partialCloseLevels.Count; i++)
		{
			orderManagmentOptions_0.partialCloseLevels[i].level = i + 1;
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			object[] values = orderManagmentOptions_0.partialCloseLevels[i].toGridRow();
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
		orderManagmentOptions_0.DelayForOpenFast = (int)numericUpDown_5.Value;
		orderManagmentOptions_0.DynamicTakeProfit = checkBox_2.Checked;
		orderManagmentOptions_0.BreakevenLevel = (double)numericUpDown_6.Value;
		orderManagmentOptions_0.Priority = comboBox_1.SelectedItem.ToString();
		orderManagmentOptions_0.HybridHedgeEnabled = checkBox_4.Checked;
		orderManagmentOptions_0.HybridTime = (int)numericUpDown_9.Value;
		orderManagmentOptions_0.PartialCloseEnabled = checkBox_3.Checked;
		orderManagmentOptions_0.MinLot = (double)numericUpDown_8.Value;
		orderManagmentOptions_0.LotStep = (double)numericUpDown_7.Value;
		orderManagmentOptions_0.MinLot2 = (double)numericUpDown_11.Value;
		orderManagmentOptions_0.LotStep2 = (double)numericUpDown_10.Value;
		if (orderManagmentOptions_0.partialCloseLevels.Count > 0)
		{
			double num = 0.0;
			for (int i = 0; i < orderManagmentOptions_0.partialCloseLevels.Count; i++)
			{
				num += (double)orderManagmentOptions_0.partialCloseLevels[i].percent;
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
		PartialCloseLevel partialCloseLevel = new PartialCloseLevel();
		partialCloseLevel.level = orderManagmentOptions_0.partialCloseLevels.Count + 1;
		double num = 0.0;
		for (int i = 0; i < orderManagmentOptions_0.partialCloseLevels.Count; i++)
		{
			num += (double)orderManagmentOptions_0.partialCloseLevels[i].percent;
		}
		partialCloseLevel.percent = (int)Math.Max(100.0 - num, 0.0);
		orderManagmentOptions_0.partialCloseLevels.Add(partialCloseLevel);
		DataGridViewRowCollection rows = dataGridView_0.Rows;
		object[] values = partialCloseLevel.toGridRow();
		rows.Add(values);
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedRows.Count != 0)
		{
			int index = dataGridView_0.SelectedRows[0].Index;
			orderManagmentOptions_0.partialCloseLevels.RemoveAt(index);
			dataGridView_0.Rows.Clear();
			for (int i = 0; i < orderManagmentOptions_0.partialCloseLevels.Count; i++)
			{
				orderManagmentOptions_0.partialCloseLevels[i].level = i + 1;
				DataGridViewRowCollection rows = dataGridView_0.Rows;
				object[] values = orderManagmentOptions_0.partialCloseLevels[i].toGridRow();
				rows.Add(values);
			}
		}
	}

	private void dataGridView_0_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= orderManagmentOptions_0.partialCloseLevels.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewTextBoxColumn_1.DisplayIndex)
			{
				orderManagmentOptions_0.partialCloseLevels[num].percent = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_2.DisplayIndex)
			{
				orderManagmentOptions_0.partialCloseLevels[num].TP = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_3.DisplayIndex)
			{
				orderManagmentOptions_0.partialCloseLevels[num].SL = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_4.DisplayIndex)
			{
				orderManagmentOptions_0.partialCloseLevels[num].MinProfit = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
			if (columnIndex == dataGridViewTextBoxColumn_5.DisplayIndex)
			{
				orderManagmentOptions_0.partialCloseLevels[num].TrailingStep = int.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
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
		checkBox_4 = new CheckBox();
		label_13 = new Label();
		numericUpDown_9 = new NumericUpDown();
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
		SuspendLayout();
		numericUpDown_0.Location = new Point(119, 118);
		numericUpDown_0.Margin = new Padding(4);
		numericUpDown_0.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435308870);
		numericUpDown_0.Size = new Size(100, 22);
		numericUpDown_0.TabIndex = 53;
		numericUpDown_0.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		label_0.AutoSize = true;
		label_0.Location = new Point(20, 122);
		label_0.Margin = new Padding(4, 0, 4, 0);
		label_0.Name = Class439.smethod_0(-435349816);
		label_0.Size = new Size(81, 16);
		label_0.TabIndex = 52;
		label_0.Text = Class439.smethod_0(-435349795);
		numericUpDown_1.Location = new Point(119, 91);
		numericUpDown_1.Margin = new Padding(4);
		numericUpDown_1.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435334685);
		numericUpDown_1.Size = new Size(100, 22);
		numericUpDown_1.TabIndex = 51;
		numericUpDown_1.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_1.AutoSize = true;
		label_1.Location = new Point(24, 94);
		label_1.Margin = new Padding(4, 0, 4, 0);
		label_1.Name = Class439.smethod_0(-435349836);
		label_1.Size = new Size(60, 16);
		label_1.TabIndex = 50;
		label_1.Text = Class439.smethod_0(-435349861);
		numericUpDown_2.Location = new Point(119, 64);
		numericUpDown_2.Margin = new Padding(4);
		numericUpDown_2.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_2.Name = Class439.smethod_0(-435308913);
		numericUpDown_2.Size = new Size(100, 22);
		numericUpDown_2.TabIndex = 49;
		numericUpDown_2.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_2.AutoSize = true;
		label_2.Location = new Point(24, 69);
		label_2.Margin = new Padding(4, 0, 4, 0);
		label_2.Name = Class439.smethod_0(-435349895);
		label_2.Size = new Size(68, 16);
		label_2.TabIndex = 48;
		label_2.Text = Class439.smethod_0(-435349939);
		numericUpDown_3.Location = new Point(119, 39);
		numericUpDown_3.Margin = new Padding(4);
		numericUpDown_3.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_3.Name = Class439.smethod_0(-435308897);
		numericUpDown_3.Size = new Size(100, 22);
		numericUpDown_3.TabIndex = 47;
		numericUpDown_3.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		label_3.AutoSize = true;
		label_3.Location = new Point(24, 43);
		label_3.Margin = new Padding(4, 0, 4, 0);
		label_3.Name = Class439.smethod_0(-435349981);
		label_3.Size = new Size(60, 16);
		label_3.TabIndex = 46;
		label_3.Text = Class439.smethod_0(-435349967);
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(24, 15);
		checkBox_0.Margin = new Padding(4);
		checkBox_0.Name = Class439.smethod_0(-435333934);
		checkBox_0.Size = new Size(80, 20);
		checkBox_0.TabIndex = 45;
		checkBox_0.Text = Class439.smethod_0(-435340321);
		checkBox_0.UseVisualStyleBackColor = true;
		button_0.Location = new Point(119, 372);
		button_0.Margin = new Padding(4);
		button_0.Name = Class439.smethod_0(-435388222);
		button_0.Size = new Size(72, 28);
		button_0.TabIndex = 54;
		button_0.Text = Class439.smethod_0(-435391000);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(197, 372);
		button_1.Margin = new Padding(4);
		button_1.Name = Class439.smethod_0(-435388174);
		button_1.Size = new Size(84, 28);
		button_1.TabIndex = 55;
		button_1.Text = Class439.smethod_0(-435380492);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		label_4.AutoSize = true;
		label_4.Location = new Point(55, 151);
		label_4.Margin = new Padding(4, 0, 4, 0);
		label_4.Name = Class439.smethod_0(-435349733);
		label_4.Size = new Size(37, 16);
		label_4.TabIndex = 56;
		label_4.Text = Class439.smethod_0(-435349782);
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435349697),
			Class439.smethod_0(-435370554)
		});
		comboBox_0.Location = new Point(117, 148);
		comboBox_0.Margin = new Padding(4);
		comboBox_0.Name = Class439.smethod_0(-435308945);
		comboBox_0.Size = new Size(99, 24);
		comboBox_0.TabIndex = 57;
		comboBox_0.SelectedIndexChanged += comboBox_0_SelectedIndexChanged;
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(12, 335);
		checkBox_1.Margin = new Padding(4);
		checkBox_1.Name = Class439.smethod_0(-435308935);
		checkBox_1.Size = new Size(145, 20);
		checkBox_1.TabIndex = 58;
		checkBox_1.Text = Class439.smethod_0(-435308977);
		checkBox_1.UseVisualStyleBackColor = true;
		numericUpDown_4.Location = new Point(119, 181);
		numericUpDown_4.Margin = new Padding(4);
		numericUpDown_4.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435337589);
		numericUpDown_4.Size = new Size(99, 22);
		numericUpDown_4.TabIndex = 60;
		label_5.AutoSize = true;
		label_5.Location = new Point(12, 183);
		label_5.Margin = new Padding(4, 0, 4, 0);
		label_5.Name = Class439.smethod_0(-435349693);
		label_5.Size = new Size(86, 16);
		label_5.TabIndex = 59;
		label_5.Text = Class439.smethod_0(-435349718);
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(11, 306);
		checkBox_2.Margin = new Padding(4);
		checkBox_2.Name = Class439.smethod_0(-435308969);
		checkBox_2.Size = new Size(143, 20);
		checkBox_2.TabIndex = 63;
		checkBox_2.Text = Class439.smethod_0(-435308995);
		checkBox_2.UseVisualStyleBackColor = true;
		label_6.AutoSize = true;
		label_6.Location = new Point(225, 183);
		label_6.Margin = new Padding(4, 0, 4, 0);
		label_6.Name = Class439.smethod_0(-435411506);
		label_6.Size = new Size(29, 16);
		label_6.TabIndex = 64;
		label_6.Text = Class439.smethod_0(-435349662);
		label_7.AutoSize = true;
		label_7.Location = new Point(224, 215);
		label_7.Margin = new Padding(4, 0, 4, 0);
		label_7.Name = Class439.smethod_0(-435387473);
		label_7.Size = new Size(25, 16);
		label_7.TabIndex = 68;
		label_7.Text = Class439.smethod_0(-435346665);
		numericUpDown_5.Location = new Point(117, 213);
		numericUpDown_5.Margin = new Padding(4);
		numericUpDown_5.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_5.Name = Class439.smethod_0(-435309029);
		numericUpDown_5.Size = new Size(99, 22);
		numericUpDown_5.TabIndex = 67;
		label_8.AutoSize = true;
		label_8.Location = new Point(11, 215);
		label_8.Margin = new Padding(4, 0, 4, 0);
		label_8.Name = Class439.smethod_0(-435308064);
		label_8.Size = new Size(86, 16);
		label_8.TabIndex = 66;
		label_8.Text = Class439.smethod_0(-435308082);
		numericUpDown_6.Location = new Point(117, 244);
		numericUpDown_6.Margin = new Padding(4);
		numericUpDown_6.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_6.Minimum = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		numericUpDown_6.Name = Class439.smethod_0(-435308068);
		numericUpDown_6.Size = new Size(100, 22);
		numericUpDown_6.TabIndex = 70;
		label_9.AutoSize = true;
		label_9.Location = new Point(-1, 246);
		label_9.Margin = new Padding(4, 0, 4, 0);
		label_9.Name = Class439.smethod_0(-435387401);
		label_9.Size = new Size(105, 16);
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
		groupBox_0.Location = new Point(289, 15);
		groupBox_0.Margin = new Padding(4);
		groupBox_0.Name = Class439.smethod_0(-435308151);
		groupBox_0.Padding = new Padding(4);
		groupBox_0.Size = new Size(497, 385);
		groupBox_0.TabIndex = 71;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435308142);
		numericUpDown_10.DecimalPlaces = 2;
		numericUpDown_10.Location = new Point(295, 342);
		numericUpDown_10.Margin = new Padding(4);
		numericUpDown_10.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_10.Name = Class439.smethod_0(-435348636);
		numericUpDown_10.Size = new Size(99, 22);
		numericUpDown_10.TabIndex = 60;
		numericUpDown_10.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_14.AutoSize = true;
		label_14.Location = new Point(215, 342);
		label_14.Margin = new Padding(4, 0, 4, 0);
		label_14.Name = Class439.smethod_0(-435387769);
		label_14.Size = new Size(64, 16);
		label_14.TabIndex = 59;
		label_14.Text = Class439.smethod_0(-435348665);
		numericUpDown_11.DecimalPlaces = 2;
		numericUpDown_11.Location = new Point(295, 310);
		numericUpDown_11.Margin = new Padding(4);
		numericUpDown_11.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_11.Name = Class439.smethod_0(-435348652);
		numericUpDown_11.Size = new Size(99, 22);
		numericUpDown_11.TabIndex = 58;
		numericUpDown_11.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_15.AutoSize = true;
		label_15.Location = new Point(217, 318);
		label_15.Margin = new Padding(4, 0, 4, 0);
		label_15.Name = Class439.smethod_0(-435344796);
		label_15.Size = new Size(55, 16);
		label_15.TabIndex = 57;
		label_15.Text = Class439.smethod_0(-435348682);
		numericUpDown_7.DecimalPlaces = 2;
		numericUpDown_7.Location = new Point(93, 342);
		numericUpDown_7.Margin = new Padding(4);
		numericUpDown_7.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_7.Name = Class439.smethod_0(-435348730);
		numericUpDown_7.Size = new Size(99, 22);
		numericUpDown_7.TabIndex = 56;
		numericUpDown_7.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_10.AutoSize = true;
		label_10.Location = new Point(13, 342);
		label_10.Margin = new Padding(4, 0, 4, 0);
		label_10.Name = Class439.smethod_0(-435348714);
		label_10.Size = new Size(64, 16);
		label_10.TabIndex = 55;
		label_10.Text = Class439.smethod_0(-435348761);
		numericUpDown_8.DecimalPlaces = 2;
		numericUpDown_8.Location = new Point(93, 310);
		numericUpDown_8.Margin = new Padding(4);
		numericUpDown_8.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_8.Name = Class439.smethod_0(-435348748);
		numericUpDown_8.Size = new Size(99, 22);
		numericUpDown_8.TabIndex = 54;
		numericUpDown_8.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_11.AutoSize = true;
		label_11.Location = new Point(15, 318);
		label_11.Margin = new Padding(4, 0, 4, 0);
		label_11.Name = Class439.smethod_0(-435348793);
		label_11.Size = new Size(55, 16);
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
		dataGridView_0.Location = new Point(20, 54);
		dataGridView_0.Margin = new Padding(4);
		dataGridView_0.MultiSelect = false;
		dataGridView_0.Name = Class439.smethod_0(-435308186);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.RowHeadersWidth = 51;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.ShowCellToolTips = false;
		dataGridView_0.Size = new Size(457, 249);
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
		contextMenuStrip_0.Size = new Size(133, 52);
		toolStripMenuItem_0.Name = Class439.smethod_0(-435355914);
		toolStripMenuItem_0.Size = new Size(132, 24);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435407359);
		toolStripMenuItem_0.Click += toolStripMenuItem_0_Click;
		toolStripMenuItem_1.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_1.Size = new Size(132, 24);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(20, 23);
		checkBox_3.Margin = new Padding(4);
		checkBox_3.Name = Class439.smethod_0(-435308312);
		checkBox_3.Size = new Size(80, 20);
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
		comboBox_1.Location = new Point(116, 273);
		comboBox_1.Margin = new Padding(4);
		comboBox_1.Name = Class439.smethod_0(-435308300);
		comboBox_1.Size = new Size(99, 24);
		comboBox_1.TabIndex = 73;
		label_12.AutoSize = true;
		label_12.Location = new Point(53, 277);
		label_12.Margin = new Padding(4, 0, 4, 0);
		label_12.Name = Class439.smethod_0(-435387676);
		label_12.Size = new Size(48, 16);
		label_12.TabIndex = 72;
		label_12.Text = Class439.smethod_0(-435308347);
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(171, 306);
		checkBox_4.Margin = new Padding(4);
		checkBox_4.Name = Class439.smethod_0(-435308332);
		checkBox_4.Size = new Size(111, 20);
		checkBox_4.TabIndex = 74;
		checkBox_4.Text = Class439.smethod_0(-435308360);
		checkBox_4.UseVisualStyleBackColor = true;
		label_13.AutoSize = true;
		label_13.Location = new Point(249, 335);
		label_13.Margin = new Padding(4, 0, 4, 0);
		label_13.Name = Class439.smethod_0(-435308401);
		label_13.Size = new Size(29, 16);
		label_13.TabIndex = 76;
		label_13.Text = Class439.smethod_0(-435349662);
		numericUpDown_9.Location = new Point(169, 331);
		numericUpDown_9.Margin = new Padding(4);
		numericUpDown_9.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_9.Name = Class439.smethod_0(-435308397);
		numericUpDown_9.Size = new Size(71, 22);
		numericUpDown_9.TabIndex = 75;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(812, 415);
		base.Controls.Add(label_13);
		base.Controls.Add(numericUpDown_9);
		base.Controls.Add(checkBox_4);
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
		base.Margin = new Padding(4);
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
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
