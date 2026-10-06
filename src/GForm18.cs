using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

public sealed class GForm18 : Form
{
	private IContainer icontainer_0;

	private Label label_0;

	private Label label_1;

	private Label label_2;

	private Label label_3;

	private TextBox textBox_0;

	private Label label_4;

	private TextBox textBox_1;

	private Label label_5;

	private LinkLabel linkLabel_0;

	private Label label_6;

	public GForm18(string string_0, string string_1)
	{
		method_0();
		label_1.Text = Class439.smethod_0(-435388290) + string_0;
		textBox_0.Text = string_1;
		textBox_0.Select(0, 0);
		string[] array = string_1.Split('|');
		foreach (string text in array)
		{
			if (text != string.Empty)
			{
				textBox_1.Text = textBox_1.Text.Replace(text + Class439.smethod_0(-435388342), string.Empty);
			}
		}
	}

	private void GForm18_Load(object sender, EventArgs e)
	{
	}

	private void linkLabel_0_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(Class439.smethod_0(-435388350));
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
		label_0 = new Label();
		label_1 = new Label();
		label_2 = new Label();
		label_3 = new Label();
		textBox_0 = new TextBox();
		label_4 = new Label();
		textBox_1 = new TextBox();
		label_5 = new Label();
		linkLabel_0 = new LinkLabel();
		label_6 = new Label();
		SuspendLayout();
		label_0.AutoSize = true;
		label_0.Font = new Font(Class439.smethod_0(-435412168), 20.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		label_0.Location = new Point(2, 21);
		label_0.Name = Class439.smethod_0(-435388373);
		label_0.Size = new Size(528, 31);
		label_0.TabIndex = 1;
		label_0.Text = Class439.smethod_0(-435388360);
		label_1.AutoSize = true;
		label_1.Font = new Font(Class439.smethod_0(-435412168), 20.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		label_1.Location = new Point(168, 71);
		label_1.Name = Class439.smethod_0(-435387413);
		label_1.Size = new Size(64, 31);
		label_1.TabIndex = 2;
		label_1.Text = Class439.smethod_0(-435387400);
		label_2.AutoSize = true;
		label_2.Font = new Font(Class439.smethod_0(-435412168), 12f, FontStyle.Regular, GraphicsUnit.Point, 204);
		label_2.Location = new Point(15, 122);
		label_2.Name = Class439.smethod_0(-435387401);
		label_2.Size = new Size(149, 20);
		label_2.TabIndex = 3;
		label_2.Text = Class439.smethod_0(-435387456);
		label_3.AutoSize = true;
		label_3.Font = new Font(Class439.smethod_0(-435412168), 12f, FontStyle.Bold, GraphicsUnit.Point, 204);
		label_3.Location = new Point(85, 280);
		label_3.Name = Class439.smethod_0(-435387473);
		label_3.Size = new Size(401, 20);
		label_3.TabIndex = 5;
		label_3.Text = Class439.smethod_0(-435387464);
		textBox_0.Font = new Font(Class439.smethod_0(-435412168), 9.75f, FontStyle.Regular, GraphicsUnit.Point, 204);
		textBox_0.Location = new Point(167, 122);
		textBox_0.Multiline = true;
		textBox_0.Name = Class439.smethod_0(-435387550);
		textBox_0.ReadOnly = true;
		textBox_0.Size = new Size(357, 49);
		textBox_0.TabIndex = 6;
		label_4.AutoSize = true;
		label_4.Font = new Font(Class439.smethod_0(-435412168), 12f, FontStyle.Regular, GraphicsUnit.Point, 204);
		label_4.Location = new Point(2, 187);
		label_4.Name = Class439.smethod_0(-435411506);
		label_4.Size = new Size(162, 20);
		label_4.TabIndex = 7;
		label_4.Text = Class439.smethod_0(-435387535);
		textBox_1.Font = new Font(Class439.smethod_0(-435412168), 9.75f, FontStyle.Regular, GraphicsUnit.Point, 204);
		textBox_1.Location = new Point(167, 186);
		textBox_1.Multiline = true;
		textBox_1.Name = Class439.smethod_0(-435387565);
		textBox_1.ReadOnly = true;
		textBox_1.Size = new Size(357, 49);
		textBox_1.TabIndex = 8;
		textBox_1.Text = Class439.smethod_0(-435387611);
		label_5.AutoSize = true;
		label_5.Font = new Font(Class439.smethod_0(-435412168), 12f, FontStyle.Regular, GraphicsUnit.Point, 204);
		label_5.Location = new Point(12, 244);
		label_5.Name = Class439.smethod_0(-435387676);
		label_5.Size = new Size(401, 20);
		label_5.TabIndex = 9;
		label_5.Text = Class439.smethod_0(-435387663);
		linkLabel_0.AutoSize = true;
		linkLabel_0.Font = new Font(Class439.smethod_0(-435412168), 12f, FontStyle.Regular, GraphicsUnit.Point, 204);
		linkLabel_0.Location = new Point(408, 244);
		linkLabel_0.Name = Class439.smethod_0(-435412217);
		linkLabel_0.Size = new Size(89, 20);
		linkLabel_0.TabIndex = 10;
		linkLabel_0.TabStop = true;
		linkLabel_0.Text = Class439.smethod_0(-435387727);
		linkLabel_0.LinkClicked += linkLabel_0_LinkClicked;
		label_6.AutoSize = true;
		label_6.Font = new Font(Class439.smethod_0(-435412168), 12f, FontStyle.Regular, GraphicsUnit.Point, 204);
		label_6.Location = new Point(492, 244);
		label_6.Name = Class439.smethod_0(-435387769);
		label_6.Size = new Size(14, 20);
		label_6.TabIndex = 11;
		label_6.Text = Class439.smethod_0(-435406992);
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(534, 309);
		base.Controls.Add(label_6);
		base.Controls.Add(linkLabel_0);
		base.Controls.Add(label_5);
		base.Controls.Add(textBox_1);
		base.Controls.Add(label_4);
		base.Controls.Add(textBox_0);
		base.Controls.Add(label_3);
		base.Controls.Add(label_2);
		base.Controls.Add(label_1);
		base.Controls.Add(label_0);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Name = Class439.smethod_0(-435387760);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435387805);
		base.Load += GForm18_Load;
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
