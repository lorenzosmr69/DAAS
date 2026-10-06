using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DAAS.Strategies.HybridHedgeCL;

public sealed class GForm17 : Form
{
	private HedgePair hedgePair_0;

	private List<TOCLevel> list_0 = new List<TOCLevel>();

	private GClass57 gclass57_0;

	private IContainer icontainer_0;

	public DataGridView dataGridView_0;

	private Button button_0;

	private Button button_1;

	private Button button_2;

	private Button button_3;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_5;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_6;

	public GForm17(HedgePair hedgePair_1, GClass57 gclass57_1)
	{
		method_2();
		hedgePair_0 = hedgePair_1;
		gclass57_0 = gclass57_1;
		method_0();
		foreach (TOCLevel lstOCLayer in hedgePair_0.lstOCLayers)
		{
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			object[] values = lstOCLayer.ToGridRow();
			rows.Add(values);
		}
	}

	private void method_0()
	{
		dataGridViewCheckBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368514));
		dataGridViewTextBoxColumn_0.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435309214));
		dataGridViewTextBoxColumn_1.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_2.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368861)) + Class439.smethod_0(-435369060);
		dataGridViewTextBoxColumn_3.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368679));
		dataGridViewTextBoxColumn_4.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435329813));
		dataGridViewTextBoxColumn_5.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368671)) + Class439.smethod_0(-435369081);
		dataGridViewTextBoxColumn_6.HeaderText = gclass57_0.method_3(Class439.smethod_0(-435368671)) + Class439.smethod_0(-435369060);
		button_2.Text = gclass57_0.method_3(Class439.smethod_0(-435416458));
		button_3.Text = gclass57_0.method_3(Class439.smethod_0(-435390404));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435357748));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435329119));
	}

	private bool method_1()
	{
		list_0.Clear();
		foreach (DataGridViewRow item in (IEnumerable)dataGridView_0.Rows)
		{
			TOCLevel tOCLevel = new TOCLevel();
			if (tOCLevel.ReadFromGridRow(item))
			{
				list_0.Add(tOCLevel);
				continue;
			}
			return false;
		}
		for (int i = 0; i < list_0.Count - 1; i++)
		{
			for (int j = i + 1; j < list_0.Count; j++)
			{
				if (!(list_0[j].OpenDiff >= list_0[i].OpenDiff))
				{
					MessageBox.Show(Class439.smethod_0(-435309192), Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return false;
				}
			}
		}
		return true;
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (method_1())
		{
			hedgePair_0.lstOCLayers.Clear();
			hedgePair_0.lstOCLayers.AddRange(list_0);
			base.DialogResult = DialogResult.OK;
		}
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		dataGridView_0.Rows.Add();
		int index = dataGridView_0.Rows.Count - 1;
		dataGridView_0.Rows[index].Cells[0].Value = Class439.smethod_0(-435391942);
		dataGridView_0.Rows[index].Cells[1].Value = dataGridView_0.Rows.Count;
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		int index = dataGridView_0.SelectedRows[0].Index;
		if (index >= 0)
		{
			dataGridView_0.Rows.RemoveAt(index);
		}
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_2()
	{
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		dataGridView_0 = new DataGridView();
		dataGridViewCheckBoxColumn_0 = new DataGridViewCheckBoxColumn();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_3 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_4 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_5 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_6 = new DataGridViewTextBoxColumn();
		button_0 = new Button();
		button_1 = new Button();
		button_2 = new Button();
		button_3 = new Button();
		((ISupportInitialize)dataGridView_0).BeginInit();
		SuspendLayout();
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_0.ColumnHeadersHeight = 42;
		dataGridView_0.Columns.AddRange(dataGridViewCheckBoxColumn_0, dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewTextBoxColumn_5, dataGridViewTextBoxColumn_6);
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
		dataGridView_0.Name = Class439.smethod_0(-435309250);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.ShowCellToolTips = false;
		dataGridView_0.Size = new Size(406, 226);
		dataGridView_0.TabIndex = 6;
		dataGridViewCheckBoxColumn_0.HeaderText = Class439.smethod_0(-435340321);
		dataGridViewCheckBoxColumn_0.Name = Class439.smethod_0(-435361946);
		dataGridViewCheckBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewCheckBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewCheckBoxColumn_0.Width = 50;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435309299);
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435309283);
		dataGridViewTextBoxColumn_0.ReadOnly = true;
		dataGridViewTextBoxColumn_0.Width = 50;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435309700);
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435309752);
		dataGridViewTextBoxColumn_1.Width = 50;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435309734);
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435309738);
		dataGridViewTextBoxColumn_2.Width = 50;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435309792);
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435309769);
		dataGridViewTextBoxColumn_3.Width = 50;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435309798);
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435309842);
		dataGridViewTextBoxColumn_4.Width = 50;
		dataGridViewTextBoxColumn_5.HeaderText = Class439.smethod_0(-435309838);
		dataGridViewTextBoxColumn_5.Name = Class439.smethod_0(-435340043);
		dataGridViewTextBoxColumn_5.Width = 50;
		dataGridViewTextBoxColumn_6.HeaderText = Class439.smethod_0(-435309885);
		dataGridViewTextBoxColumn_6.Name = Class439.smethod_0(-435340120);
		dataGridViewTextBoxColumn_6.Width = 50;
		button_0.Location = new Point(321, 232);
		button_0.Name = Class439.smethod_0(-435388174);
		button_0.Size = new Size(73, 25);
		button_0.TabIndex = 12;
		button_0.Text = Class439.smethod_0(-435380492);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(244, 232);
		button_1.Name = Class439.smethod_0(-435388222);
		button_1.Size = new Size(73, 25);
		button_1.TabIndex = 11;
		button_1.Text = Class439.smethod_0(-435363751);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		button_2.Location = new Point(2, 231);
		button_2.Name = Class439.smethod_0(-435309342);
		button_2.Size = new Size(59, 25);
		button_2.TabIndex = 13;
		button_2.Text = Class439.smethod_0(-435309328);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		button_3.Location = new Point(65, 231);
		button_3.Name = Class439.smethod_0(-435309376);
		button_3.Size = new Size(80, 25);
		button_3.TabIndex = 14;
		button_3.Text = Class439.smethod_0(-435309355);
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(406, 265);
		base.ControlBox = false;
		base.Controls.Add(button_3);
		base.Controls.Add(button_2);
		base.Controls.Add(button_0);
		base.Controls.Add(button_1);
		base.Controls.Add(dataGridView_0);
		base.Name = Class439.smethod_0(-435309384);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435309426);
		((ISupportInitialize)dataGridView_0).EndInit();
		ResumeLayout(performLayout: false);
	}
}
