using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public sealed class GForm49 : Form
{
	private IContainer icontainer_0;

	private RichTextBox richTextBox_0;

	public GForm49()
	{
		method_0();
	}

	private void GForm49_Load(object sender, EventArgs e)
	{
		string text = Class283.smethod_2(Class439.smethod_0(-435387190), Class439.smethod_0(-435387245));
		richTextBox_0.Text = text;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_0()
	{
		richTextBox_0 = new RichTextBox();
		SuspendLayout();
		richTextBox_0.Dock = DockStyle.Fill;
		richTextBox_0.Location = new Point(0, 0);
		richTextBox_0.Name = Class439.smethod_0(-435387270);
		richTextBox_0.Size = new Size(597, 620);
		richTextBox_0.TabIndex = 0;
		richTextBox_0.Text = string.Empty;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(597, 620);
		base.Controls.Add(richTextBox_0);
		base.FormBorderStyle = FormBorderStyle.SizableToolWindow;
		base.Name = Class439.smethod_0(-435387319);
		base.StartPosition = FormStartPosition.CenterScreen;
		base.Load += GForm49_Load;
		ResumeLayout(performLayout: false);
	}
}
