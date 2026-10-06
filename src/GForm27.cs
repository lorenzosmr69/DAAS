using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public sealed class GForm27 : Form
{
	private GClass48 gclass48_0;

	private IContainer icontainer_0;

	private Panel panel_0;

	private DataGridView dataGridView_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	private Timer timer_0;

	public GForm27(GClass48 gclass48_1)
	{
		method_1();
		gclass48_0 = gclass48_1;
		method_0();
		timer_0.Enabled = true;
	}

	public void method_0()
	{
		int count = dataGridView_0.Rows.Count;
		int count2 = gclass48_0.Count;
		int num = count2 - count;
		if (num < 0)
		{
			dataGridView_0.Rows.Clear();
			num = count2;
		}
		for (int num2 = num - 1; num2 >= 0; num2--)
		{
			try
			{
				DataGridViewRowCollection rows = dataGridView_0.Rows;
				object[] values = gclass48_0[num2].method_1();
				rows.Insert(0, values);
			}
			catch (Exception)
			{
			}
		}
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		method_0();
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
		icontainer_0 = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm27));
		panel_0 = new Panel();
		dataGridView_0 = new DataGridView();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
		timer_0 = new Timer(icontainer_0);
		((ISupportInitialize)dataGridView_0).BeginInit();
		SuspendLayout();
		panel_0.Dock = DockStyle.Top;
		panel_0.Location = new Point(0, 0);
		panel_0.Name = Class439.smethod_0(-435386940);
		panel_0.Size = new Size(1276, 31);
		panel_0.TabIndex = 0;
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToOrderColumns = true;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2);
		dataGridView_0.Dock = DockStyle.Fill;
		dataGridView_0.Location = new Point(0, 31);
		dataGridView_0.MultiSelect = false;
		dataGridView_0.Name = Class439.smethod_0(-435386399);
		dataGridView_0.RowHeadersWidth = 5;
		dataGridView_0.Size = new Size(1276, 434);
		dataGridView_0.TabIndex = 5;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435386420);
		dataGridViewTextBoxColumn_0.Width = 130;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435386416);
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435386449);
		dataGridViewTextBoxColumn_1.Width = 60;
		dataGridViewTextBoxColumn_2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435386435);
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435386481);
		timer_0.Interval = 1000;
		timer_0.Tick += timer_0_Tick;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(1276, 465);
		base.Controls.Add(dataGridView_0);
		base.Controls.Add(panel_0);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435386521);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435386508);
		((ISupportInitialize)dataGridView_0).EndInit();
		ResumeLayout(performLayout: false);
	}
}
