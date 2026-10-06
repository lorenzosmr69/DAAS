using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public sealed class GForm34 : Form
{
	private string string_0;

	private string string_1;

	private IContainer icontainer_0;

	private Button button_0;

	private Label label_0;

	public TextBox textBox_0;

	private Button button_1;

	private Button button_2;

	private Button button_3;

	public GForm34(string string_2, string string_3)
	{
		string_0 = string_2;
		string_1 = string_3;
		method_0();
	}

	private void GForm34_Load(object sender, EventArgs e)
	{
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.OK;
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		if (File.Exists(Class439.smethod_0(-435388003)))
		{
			File.Delete(Class439.smethod_0(-435388003));
		}
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		Process.Start(Class439.smethod_0(-435388049) + string_0 + Class439.smethod_0(-435388125) + string_1);
		label_0.Visible = true;
		button_2.Enabled = true;
		textBox_0.Enabled = true;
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
		button_0 = new Button();
		label_0 = new Label();
		textBox_0 = new TextBox();
		button_1 = new Button();
		button_2 = new Button();
		button_3 = new Button();
		SuspendLayout();
		button_0.Location = new Point(404, 17);
		button_0.Name = Class439.smethod_0(-435388110);
		button_0.Size = new Size(98, 23);
		button_0.TabIndex = 0;
		button_0.Text = Class439.smethod_0(-435388148);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		label_0.AutoSize = true;
		label_0.Location = new Point(8, 22);
		label_0.Name = Class439.smethod_0(-435411506);
		label_0.Size = new Size(53, 13);
		label_0.TabIndex = 1;
		label_0.Text = Class439.smethod_0(-435388141);
		label_0.Visible = false;
		textBox_0.Enabled = false;
		textBox_0.Location = new Point(67, 19);
		textBox_0.Name = Class439.smethod_0(-435388190);
		textBox_0.Size = new Size(323, 20);
		textBox_0.TabIndex = 2;
		button_1.Location = new Point(271, 53);
		button_1.Name = Class439.smethod_0(-435388174);
		button_1.Size = new Size(75, 23);
		button_1.TabIndex = 82;
		button_1.Text = Class439.smethod_0(-435380492);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		button_2.Enabled = false;
		button_2.Location = new Point(190, 53);
		button_2.Name = Class439.smethod_0(-435388222);
		button_2.RightToLeft = RightToLeft.No;
		button_2.Size = new Size(75, 23);
		button_2.TabIndex = 81;
		button_2.Text = Class439.smethod_0(-435388194);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		button_3.Location = new Point(2, 53);
		button_3.Name = Class439.smethod_0(-435388246);
		button_3.Size = new Size(120, 23);
		button_3.TabIndex = 83;
		button_3.Text = Class439.smethod_0(-435388252);
		button_3.UseVisualStyleBackColor = true;
		button_3.Visible = false;
		button_3.Click += button_3_Click;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(511, 88);
		base.Controls.Add(button_3);
		base.Controls.Add(button_1);
		base.Controls.Add(button_2);
		base.Controls.Add(textBox_0);
		base.Controls.Add(label_0);
		base.Controls.Add(button_0);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Name = Class439.smethod_0(-435388286);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435388260);
		base.Load += GForm34_Load;
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
