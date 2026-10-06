using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

public sealed class GForm28 : Form
{
	private IContainer icontainer_0;

	private Panel panel_0;

	private LinkLabel linkLabel_0;

	private Label label_0;

	private Label label_1;

	public RichTextBox richTextBox_0;

	public GForm28()
	{
		method_1();
		method_0();
	}

	private void method_0()
	{
	}

	private void linkLabel_0_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(Class439.smethod_0(-435281022));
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
		panel_0 = new Panel();
		linkLabel_0 = new LinkLabel();
		label_0 = new Label();
		label_1 = new Label();
		richTextBox_0 = new RichTextBox();
		panel_0.SuspendLayout();
		SuspendLayout();
		panel_0.Controls.Add(linkLabel_0);
		panel_0.Controls.Add(label_0);
		panel_0.Controls.Add(label_1);
		panel_0.Dock = DockStyle.Top;
		panel_0.Location = new Point(0, 0);
		panel_0.Name = Class439.smethod_0(-435386940);
		panel_0.Size = new Size(723, 53);
		panel_0.TabIndex = 1;
		linkLabel_0.AutoSize = true;
		linkLabel_0.Location = new Point(484, 31);
		linkLabel_0.Name = Class439.smethod_0(-435412217);
		linkLabel_0.Size = new Size(129, 13);
		linkLabel_0.TabIndex = 2;
		linkLabel_0.TabStop = true;
		linkLabel_0.Text = Class439.smethod_0(-435281076);
		linkLabel_0.LinkClicked += linkLabel_0_LinkClicked;
		label_0.AutoSize = true;
		label_0.Location = new Point(155, 31);
		label_0.Name = Class439.smethod_0(-435387401);
		label_0.Size = new Size(363, 13);
		label_0.TabIndex = 1;
		label_0.Text = Class439.smethod_0(-435281105);
		label_0.TextAlign = ContentAlignment.MiddleRight;
		label_1.AutoSize = true;
		label_1.ForeColor = Color.Red;
		label_1.Location = new Point(146, 9);
		label_1.Name = Class439.smethod_0(-435411506);
		label_1.Size = new Size(439, 13);
		label_1.TabIndex = 0;
		label_1.Text = Class439.smethod_0(-435281162);
		richTextBox_0.Dock = DockStyle.Fill;
		richTextBox_0.Location = new Point(0, 53);
		richTextBox_0.Name = Class439.smethod_0(-435387270);
		richTextBox_0.Size = new Size(723, 464);
		richTextBox_0.TabIndex = 2;
		richTextBox_0.Text = string.Empty;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(723, 517);
		base.Controls.Add(richTextBox_0);
		base.Controls.Add(panel_0);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = Class439.smethod_0(-435281257);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435281284);
		panel_0.ResumeLayout(performLayout: false);
		panel_0.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
