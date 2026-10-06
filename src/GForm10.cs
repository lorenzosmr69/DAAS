using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public sealed class GForm10 : Form
{
	public List<string> list_0;

	private IContainer icontainer_0;

	public ListBox listBox_0;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

	private ToolStripMenuItem toolStripMenuItem_1;

	private ToolStripMenuItem toolStripMenuItem_2;

	public GForm10(List<string> list_1)
	{
		list_0 = list_1;
		method_1();
		method_0();
	}

	public void method_0()
	{
		int num = listBox_0.Items.Count;
		int num2 = list_0.Count;
		if (num2 > 1000)
		{
			MessageBox.Show(Class439.smethod_0(-435298882));
			num2 = 1000;
			num = 0;
		}
		int num3 = num2 - num;
		if (num3 < 0)
		{
			listBox_0.Items.Clear();
			num3 = num2;
		}
		for (int num4 = num3 - 1; num4 >= 0; num4--)
		{
			try
			{
				if (list_0[num4] != null)
				{
					listBox_0.Items.Insert(0, list_0[num4]);
				}
			}
			catch (Exception)
			{
			}
		}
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
			MessageBox.Show(Class439.smethod_0(-435298958) + ex.Message);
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
		method_0();
	}

	private void contextMenuStrip_0_Opening(object sender, CancelEventArgs e)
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

	private void method_1()
	{
		icontainer_0 = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm10));
		listBox_0 = new ListBox();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		toolStripMenuItem_2 = new ToolStripMenuItem();
		contextMenuStrip_0.SuspendLayout();
		SuspendLayout();
		listBox_0.ContextMenuStrip = contextMenuStrip_0;
		listBox_0.Dock = DockStyle.Fill;
		listBox_0.FormattingEnabled = true;
		listBox_0.HorizontalScrollbar = true;
		listBox_0.Location = new Point(0, 0);
		listBox_0.Name = Class439.smethod_0(-435347421);
		listBox_0.SelectionMode = SelectionMode.MultiExtended;
		listBox_0.Size = new Size(577, 473);
		listBox_0.TabIndex = 3;
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[3] { toolStripMenuItem_0, toolStripMenuItem_1, toolStripMenuItem_2 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435347396);
		contextMenuStrip_0.Size = new Size(170, 70);
		contextMenuStrip_0.Opening += contextMenuStrip_0_Opening;
		toolStripMenuItem_0.Name = Class439.smethod_0(-435347452);
		toolStripMenuItem_0.Size = new Size(169, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435346440);
		toolStripMenuItem_0.Click += toolStripMenuItem_0_Click;
		toolStripMenuItem_1.Name = Class439.smethod_0(-435346496);
		toolStripMenuItem_1.Size = new Size(169, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435346502);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_2.Name = Class439.smethod_0(-435298986);
		toolStripMenuItem_2.Size = new Size(169, 22);
		toolStripMenuItem_2.Text = Class439.smethod_0(-435299023);
		toolStripMenuItem_2.Click += toolStripMenuItem_2_Click;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(577, 473);
		base.Controls.Add(listBox_0);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435299069);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435299069);
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}
}
