using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public sealed class GForm12 : Form
{
	private IContainer icontainer_0;

	private Label label_0;

	private Label label_1;

	private Label label_2;

	private Button button_0;

	private Button button_1;

	public ComboBox comboBox_0;

	public ComboBox comboBox_1;

	public ComboBox comboBox_2;

	private Label label_3;

	public TextBox textBox_0;

	public GForm12(string string_0)
	{
		method_0();
		string[] array = File.ReadAllLines(string_0);
		ComboBox.ObjectCollection items = comboBox_0.Items;
		object[] items2 = array;
		items.AddRange(items2);
		ComboBox.ObjectCollection items3 = comboBox_1.Items;
		items2 = array;
		items3.AddRange(items2);
		ComboBox.ObjectCollection items4 = comboBox_2.Items;
		items2 = array;
		items4.AddRange(items2);
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.OK;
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
		comboBox_0 = new ComboBox();
		comboBox_1 = new ComboBox();
		label_1 = new Label();
		comboBox_2 = new ComboBox();
		label_2 = new Label();
		button_0 = new Button();
		button_1 = new Button();
		label_3 = new Label();
		textBox_0 = new TextBox();
		SuspendLayout();
		label_0.AutoSize = true;
		label_0.Location = new Point(19, 34);
		label_0.Name = Class439.smethod_0(-435411506);
		label_0.Size = new Size(50, 13);
		label_0.TabIndex = 0;
		label_0.Text = Class439.smethod_0(-435292320);
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Location = new Point(75, 31);
		comboBox_0.Name = Class439.smethod_0(-435328659);
		comboBox_0.Size = new Size(121, 21);
		comboBox_0.TabIndex = 1;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Location = new Point(75, 58);
		comboBox_1.Name = Class439.smethod_0(-435328466);
		comboBox_1.Size = new Size(121, 21);
		comboBox_1.TabIndex = 3;
		label_1.AutoSize = true;
		label_1.Location = new Point(19, 61);
		label_1.Name = Class439.smethod_0(-435387401);
		label_1.Size = new Size(50, 13);
		label_1.TabIndex = 2;
		label_1.Text = Class439.smethod_0(-435292320);
		comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_2.FormattingEnabled = true;
		comboBox_2.Location = new Point(75, 85);
		comboBox_2.Name = Class439.smethod_0(-435290503);
		comboBox_2.Size = new Size(121, 21);
		comboBox_2.TabIndex = 5;
		label_2.AutoSize = true;
		label_2.Location = new Point(19, 88);
		label_2.Name = Class439.smethod_0(-435387473);
		label_2.Size = new Size(50, 13);
		label_2.TabIndex = 4;
		label_2.Text = Class439.smethod_0(-435292320);
		button_0.Location = new Point(130, 112);
		button_0.Name = Class439.smethod_0(-435388174);
		button_0.Size = new Size(73, 25);
		button_0.TabIndex = 8;
		button_0.Text = Class439.smethod_0(-435380492);
		button_0.UseVisualStyleBackColor = true;
		button_1.Location = new Point(51, 112);
		button_1.Name = Class439.smethod_0(-435388222);
		button_1.Size = new Size(73, 25);
		button_1.TabIndex = 7;
		button_1.Text = Class439.smethod_0(-435407359);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		label_3.AutoSize = true;
		label_3.Location = new Point(29, 8);
		label_3.Name = Class439.smethod_0(-435387676);
		label_3.Size = new Size(33, 13);
		label_3.TabIndex = 9;
		label_3.Text = Class439.smethod_0(-435361930);
		textBox_0.Location = new Point(75, 5);
		textBox_0.Name = Class439.smethod_0(-435351256);
		textBox_0.Size = new Size(152, 20);
		textBox_0.TabIndex = 10;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(239, 141);
		base.Controls.Add(textBox_0);
		base.Controls.Add(label_3);
		base.Controls.Add(button_0);
		base.Controls.Add(button_1);
		base.Controls.Add(comboBox_2);
		base.Controls.Add(label_2);
		base.Controls.Add(comboBox_1);
		base.Controls.Add(label_1);
		base.Controls.Add(comboBox_0);
		base.Controls.Add(label_0);
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.Name = Class439.smethod_0(-435290551);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435290530);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
