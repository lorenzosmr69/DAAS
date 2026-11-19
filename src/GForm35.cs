using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

public sealed class GForm35 : Form
{
	private GClass88 gclass88_0;

	private string string_0;

	private List<GClass16> list_0;

	private List<GClass16> list_1 = new List<GClass16>();

	private GClass57 gclass57_0;

	private IContainer icontainer_0;

	private CheckBox checkBox_0;

	private TextBox textBox_0;

	private TextBox textBox_1;

	private CheckBox checkBox_1;

	private CheckBox checkBox_2;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private CheckBox checkBox_5;

	private Label label_0;

	private NumericUpDown numericUpDown_0;

	private NumericUpDown numericUpDown_1;

	private Label label_1;

	private Button button_0;

	public DataGridView dataGridView_0;

	private Button button_1;

	private Button button_2;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_5;

	private ComboBox comboBox_0;

	private ComboBox comboBox_1;

	public GForm35(GClass88 gclass88_1, List<GClass16> list_2, string string_1, GClass57 gclass57_1)
	{
		method_1();
		gclass57_0 = gclass57_1;
		method_0();
		gclass88_0 = gclass88_1;
		string_0 = string_1;
		list_0 = list_2;
		checkBox_0.Checked = gclass88_0.SymbolsFilterEnabled;
		textBox_0.Text = gclass88_0.SymbolsFilter;
		checkBox_1.Checked = gclass88_0.IgnoreFilterEnabled;
		textBox_1.Text = gclass88_0.IgnoreFilter;
		checkBox_2.Checked = gclass88_0.ShowOnlyCurrentDay;
		checkBox_3.Checked = gclass88_0.IncludeHigh;
		checkBox_4.Checked = gclass88_0.IncludeMedium;
		checkBox_5.Checked = gclass88_0.IncludeLow;
		numericUpDown_0.Value = gclass88_0.SecondsPrior;
		numericUpDown_1.Value = gclass88_0.SecondsAfter;
		comboBox_0.SelectedIndex = gclass88_0.UnitsPrior;
		comboBox_1.SelectedIndex = gclass88_0.UnitsAfter;
		dataGridView_0.CellValueChanged -= dataGridView_0_CellValueChanged;
		for (int i = 0; i < list_0.Count; i++)
		{
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			object[] values = list_0[i].method_0();
			rows.Add(values);
		}
		dataGridView_0.CellValueChanged += dataGridView_0_CellValueChanged;
	}

	private void method_0()
	{
		checkBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435274652));
		checkBox_1.Text = gclass57_0.method_3(Class439.smethod_0(-435274638));
		checkBox_2.Text = gclass57_0.method_3(Class439.smethod_0(-435274680));
		checkBox_3.Text = gclass57_0.method_3(Class439.smethod_0(-435274682));
		checkBox_4.Text = gclass57_0.method_3(Class439.smethod_0(-435274660));
		checkBox_5.Text = gclass57_0.method_3(Class439.smethod_0(-435274710));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435274720));
		dataGridViewCheckBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368514));
		dataGridViewTextBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435274690));
		dataGridViewTextBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435332251));
		dataGridViewTextBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435274700));
		dataGridViewTextBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435274750));
		dataGridViewTextBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435274728));
		dataGridViewTextBoxColumn_5.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435274730));
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		GClass6 gClass = new GClass6();
		gClass.method_0();
		dataGridView_0.Rows.Clear();
		list_1.Clear();
		for (int i = 0; i < gClass.Count; i++)
		{
			if ((checkBox_2.Checked && gClass[i].dateTime_0.DayOfWeek != DateTime.Now.DayOfWeek) || (!checkBox_3.Checked && gClass[i].impact_0.ToString().ToUpper().Contains(Class439.smethod_0(-435273748))) || (!checkBox_4.Checked && gClass[i].impact_0.ToString().ToUpper().Contains(Class439.smethod_0(-435273733))) || (!checkBox_5.Checked && gClass[i].impact_0.ToString().ToUpper().Contains(Class439.smethod_0(-435273740))) || (checkBox_0.Checked && textBox_0.Text != string.Empty && !textBox_0.Text.Split(',').Contains(gClass[i].string_1.ToUpper())))
			{
				continue;
			}
			if (checkBox_1.Checked && textBox_1.Text != string.Empty)
			{
				string[] array = textBox_1.Text.Split(',');
				bool flag = false;
				string text = gClass[i].string_0;
				for (int j = 0; j < array.Length; j++)
				{
					if (text.ToUpper().Contains(array[j].ToUpper()) || gClass[i].impact_0.ToString().ToUpper().Contains(array[j].ToUpper()))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					continue;
				}
			}
			gClass[i].bool_0 = true;
			list_1.Add(gClass[i]);
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			object[] values = gClass[i].method_0();
			rows.Add(values);
		}
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		// The strategies read the list from their threads (MainForm.NewsEventNow locks it too).
		lock (list_0)
		{
			if (list_1.Count > 0)
			{
				list_0.Clear();
				list_0.AddRange(list_1);
			}
		}
		string text = string.Empty;
		for (int i = 0; i < list_0.Count; i++)
		{
			text = text + list_0[i].method_1() + Class439.smethod_0(-435405166);
		}
		// In the DAAS folder (it used to go to the working directory), where DAAS loads it at start.
		File.WriteAllText(Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? string.Empty, Class439.smethod_0(-435357205)), text);
		gclass88_0.SymbolsFilterEnabled = checkBox_0.Checked;
		gclass88_0.SymbolsFilter = textBox_0.Text;
		gclass88_0.IgnoreFilterEnabled = checkBox_1.Checked;
		gclass88_0.IgnoreFilter = textBox_1.Text;
		gclass88_0.ShowOnlyCurrentDay = checkBox_2.Checked;
		gclass88_0.IncludeHigh = checkBox_3.Checked;
		gclass88_0.IncludeMedium = checkBox_4.Checked;
		gclass88_0.IncludeLow = checkBox_5.Checked;
		gclass88_0.SecondsPrior = (int)numericUpDown_0.Value;
		gclass88_0.SecondsAfter = (int)numericUpDown_1.Value;
		gclass88_0.UnitsPrior = comboBox_0.SelectedIndex;
		gclass88_0.UnitsAfter = comboBox_1.SelectedIndex;
		gclass88_0.method_0(string_0 + Class439.smethod_0(-435358518));
		base.DialogResult = DialogResult.OK;
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void dataGridView_0_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int index = rowIndex;
		if (e.ColumnIndex == dataGridViewCheckBoxColumn_0.DisplayIndex)
		{
			if (list_1.Count > 0)
			{
				list_1[index].bool_0 = Convert.ToBoolean(dataGridView_0.Rows[rowIndex].Cells[columnIndex].EditedFormattedValue);
			}
			else
			{
				list_0[index].bool_0 = Convert.ToBoolean(dataGridView_0.Rows[rowIndex].Cells[columnIndex].EditedFormattedValue);
			}
		}
	}

	private void dataGridView_0_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex != -1 && e.ColumnIndex == dataGridViewTextBoxColumn_1.DisplayIndex)
		{
			((list_1.Count > 0) ? list_1 : list_0)[e.RowIndex].string_1 = dataGridView_0.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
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

	private void method_1()
	{
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		checkBox_0 = new CheckBox();
		textBox_0 = new TextBox();
		textBox_1 = new TextBox();
		checkBox_1 = new CheckBox();
		checkBox_2 = new CheckBox();
		checkBox_3 = new CheckBox();
		checkBox_4 = new CheckBox();
		checkBox_5 = new CheckBox();
		label_0 = new Label();
		numericUpDown_0 = new NumericUpDown();
		numericUpDown_1 = new NumericUpDown();
		label_1 = new Label();
		button_0 = new Button();
		dataGridView_0 = new DataGridView();
		dataGridViewCheckBoxColumn_0 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_3 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_4 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_5 = new DataGridViewTextBoxColumn();
		button_1 = new Button();
		button_2 = new Button();
		comboBox_0 = new ComboBox();
		comboBox_1 = new ComboBox();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		((ISupportInitialize)dataGridView_0).BeginInit();
		SuspendLayout();
		checkBox_0.AutoSize = true;
		checkBox_0.Checked = true;
		checkBox_0.CheckState = CheckState.Checked;
		checkBox_0.Location = new Point(10, 13);
		checkBox_0.Name = Class439.smethod_0(-435273790);
		checkBox_0.Size = new Size(87, 17);
		checkBox_0.TabIndex = 0;
		checkBox_0.Text = Class439.smethod_0(-435273772);
		checkBox_0.UseVisualStyleBackColor = true;
		textBox_0.Location = new Point(103, 12);
		textBox_0.Name = Class439.smethod_0(-435273799);
		textBox_0.Size = new Size(253, 20);
		textBox_0.TabIndex = 1;
		textBox_0.Text = Class439.smethod_0(-435273854);
		textBox_1.Location = new Point(103, 38);
		textBox_1.Name = Class439.smethod_0(-435273888);
		textBox_1.Size = new Size(253, 20);
		textBox_1.TabIndex = 3;
		textBox_1.Text = Class439.smethod_0(-435273868);
		checkBox_1.AutoSize = true;
		checkBox_1.Checked = true;
		checkBox_1.CheckState = CheckState.Checked;
		checkBox_1.Location = new Point(10, 38);
		checkBox_1.Name = Class439.smethod_0(-435273897);
		checkBox_1.Size = new Size(81, 17);
		checkBox_1.TabIndex = 2;
		checkBox_1.Text = Class439.smethod_0(-435273928);
		checkBox_1.UseVisualStyleBackColor = true;
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(382, 13);
		checkBox_2.Name = Class439.smethod_0(-435273972);
		checkBox_2.Size = new Size(136, 17);
		checkBox_2.TabIndex = 4;
		checkBox_2.Text = Class439.smethod_0(-435273964);
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_3.AutoSize = true;
		checkBox_3.Checked = true;
		checkBox_3.CheckState = CheckState.Checked;
		checkBox_3.Location = new Point(524, 13);
		checkBox_3.Name = Class439.smethod_0(-435274000);
		checkBox_3.Size = new Size(86, 17);
		checkBox_3.TabIndex = 5;
		checkBox_3.Text = Class439.smethod_0(-435274044);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_4.AutoSize = true;
		checkBox_4.Checked = true;
		checkBox_4.CheckState = CheckState.Checked;
		checkBox_4.Location = new Point(616, 12);
		checkBox_4.Name = Class439.smethod_0(-435274069);
		checkBox_4.Size = new Size(101, 17);
		checkBox_4.TabIndex = 6;
		checkBox_4.Text = Class439.smethod_0(-435274051);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(722, 12);
		checkBox_5.Name = Class439.smethod_0(-435274106);
		checkBox_5.Size = new Size(84, 17);
		checkBox_5.TabIndex = 7;
		checkBox_5.Text = Class439.smethod_0(-435274091);
		checkBox_5.UseVisualStyleBackColor = true;
		label_0.AutoSize = true;
		label_0.Location = new Point(471, 44);
		label_0.Name = Class439.smethod_0(-435274117);
		label_0.Size = new Size(27, 13);
		label_0.TabIndex = 8;
		label_0.Text = Class439.smethod_0(-435274163);
		numericUpDown_0.Location = new Point(504, 41);
		numericUpDown_0.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_0.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435274151);
		numericUpDown_0.Size = new Size(55, 20);
		numericUpDown_0.TabIndex = 9;
		numericUpDown_0.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		numericUpDown_1.Location = new Point(744, 41);
		numericUpDown_1.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		numericUpDown_1.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435274206);
		numericUpDown_1.Size = new Size(55, 20);
		numericUpDown_1.TabIndex = 11;
		numericUpDown_1.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_1.AutoSize = true;
		label_1.Location = new Point(710, 44);
		label_1.Name = Class439.smethod_0(-435274185);
		label_1.Size = new Size(28, 13);
		label_1.TabIndex = 10;
		label_1.Text = Class439.smethod_0(-435274215);
		button_0.Location = new Point(341, 68);
		button_0.Name = Class439.smethod_0(-435274219);
		button_0.Size = new Size(75, 23);
		button_0.TabIndex = 12;
		button_0.Text = Class439.smethod_0(-435299023);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewCheckBoxColumn_0, dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewTextBoxColumn_5);
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = SystemColors.Window;
		dataGridViewCellStyle.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.False;
		dataGridView_0.DefaultCellStyle = dataGridViewCellStyle;
		dataGridView_0.GridColor = SystemColors.ButtonHighlight;
		dataGridView_0.Location = new Point(0, 93);
		dataGridView_0.MultiSelect = false;
		dataGridView_0.Name = Class439.smethod_0(-435281414);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.RowHeadersWidth = 51;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.ShowCellToolTips = false;
		dataGridView_0.Size = new Size(806, 509);
		dataGridView_0.TabIndex = 13;
		dataGridView_0.CellContentClick += dataGridView_0_CellContentClick;
		dataGridView_0.CellValueChanged += dataGridView_0_CellValueChanged;
		dataGridViewCheckBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewCheckBoxColumn_0.Frozen = true;
		dataGridViewCheckBoxColumn_0.HeaderText = Class439.smethod_0(-435340321);
		dataGridViewCheckBoxColumn_0.MinimumWidth = 6;
		dataGridViewCheckBoxColumn_0.Name = Class439.smethod_0(-435361946);
		dataGridViewCheckBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_0.Width = 70;
		dataGridViewTextBoxColumn_0.Frozen = true;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435281463);
		dataGridViewTextBoxColumn_0.MinimumWidth = 6;
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435281447);
		dataGridViewTextBoxColumn_0.ReadOnly = true;
		dataGridViewTextBoxColumn_0.Width = 107;
		dataGridViewTextBoxColumn_1.Frozen = true;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435417848);
		dataGridViewTextBoxColumn_1.MinimumWidth = 6;
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435281490);
		dataGridViewTextBoxColumn_1.Width = 64;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435281473);
		dataGridViewTextBoxColumn_2.MinimumWidth = 6;
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435281528);
		dataGridViewTextBoxColumn_2.ReadOnly = true;
		dataGridViewTextBoxColumn_2.Width = 48;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435281509);
		dataGridViewTextBoxColumn_3.MinimumWidth = 6;
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435281513);
		dataGridViewTextBoxColumn_3.ReadOnly = true;
		dataGridViewTextBoxColumn_3.Width = 340;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435281567);
		dataGridViewTextBoxColumn_4.MinimumWidth = 6;
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435281552);
		dataGridViewTextBoxColumn_4.ReadOnly = true;
		dataGridViewTextBoxColumn_4.Width = 64;
		dataGridViewTextBoxColumn_5.HeaderText = Class439.smethod_0(-435281599);
		dataGridViewTextBoxColumn_5.MinimumWidth = 6;
		dataGridViewTextBoxColumn_5.Name = Class439.smethod_0(-435281584);
		dataGridViewTextBoxColumn_5.ReadOnly = true;
		dataGridViewTextBoxColumn_5.Width = 64;
		button_1.Location = new Point(731, 608);
		button_1.Name = Class439.smethod_0(-435388174);
		button_1.Size = new Size(75, 23);
		button_1.TabIndex = 80;
		button_1.Text = Class439.smethod_0(-435380492);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		button_2.Location = new Point(650, 608);
		button_2.Name = Class439.smethod_0(-435388222);
		button_2.RightToLeft = RightToLeft.No;
		button_2.Size = new Size(75, 23);
		button_2.TabIndex = 79;
		button_2.Text = Class439.smethod_0(-435388194);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435281631),
			Class439.smethod_0(-435281613)
		});
		comboBox_0.Location = new Point(364, 41);
		comboBox_0.Name = Class439.smethod_0(-435281658);
		comboBox_0.Size = new Size(103, 21);
		comboBox_0.TabIndex = 81;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435281631),
			Class439.smethod_0(-435281613)
		});
		comboBox_1.Location = new Point(601, 40);
		comboBox_1.Name = Class439.smethod_0(-435281643);
		comboBox_1.Size = new Size(103, 21);
		comboBox_1.TabIndex = 82;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(813, 636);
		base.Controls.Add(comboBox_1);
		base.Controls.Add(comboBox_0);
		base.Controls.Add(button_1);
		base.Controls.Add(button_2);
		base.Controls.Add(dataGridView_0);
		base.Controls.Add(button_0);
		base.Controls.Add(numericUpDown_1);
		base.Controls.Add(label_1);
		base.Controls.Add(numericUpDown_0);
		base.Controls.Add(label_0);
		base.Controls.Add(checkBox_5);
		base.Controls.Add(checkBox_4);
		base.Controls.Add(checkBox_3);
		base.Controls.Add(checkBox_2);
		base.Controls.Add(textBox_1);
		base.Controls.Add(checkBox_1);
		base.Controls.Add(textBox_0);
		base.Controls.Add(checkBox_0);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Name = Class439.smethod_0(-435281672);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435281718);
		((ISupportInitialize)numericUpDown_0).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		((ISupportInitialize)dataGridView_0).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
