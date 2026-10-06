using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DAAS.Strategies.HybridHedgeCL;

public sealed class GForm48 : Form
{
	private SpreadControl spreadControl_0;

	private GClass57 gclass57_0;

	private IContainer icontainer_0;

	private CheckBox checkBox_0;

	private Label label_0;

	private NumericUpDown numericUpDown_0;

	private Button button_0;

	private Button button_1;

	public GForm48(SpreadControl spreadControl_1, GClass57 gclass57_1)
	{
		spreadControl_0 = spreadControl_1;
		method_1();
		gclass57_0 = gclass57_1;
		method_0();
		checkBox_0.Checked = spreadControl_0.Enabled;
		numericUpDown_0.Value = spreadControl_0.TicksNum;
	}

	private void method_0()
	{
		checkBox_0.Text = gclass57_0.method_3(Class439.smethod_0(-435368514));
		label_0.Text = gclass57_0.method_3(Class439.smethod_0(-435308688));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435329109));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435329119));
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		spreadControl_0.Enabled = checkBox_0.Checked;
		spreadControl_0.TicksNum = (int)numericUpDown_0.Value;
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

	private void method_1()
	{
		checkBox_0 = new CheckBox();
		label_0 = new Label();
		numericUpDown_0 = new NumericUpDown();
		button_0 = new Button();
		button_1 = new Button();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		SuspendLayout();
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(12, 12);
		checkBox_0.Name = Class439.smethod_0(-435333934);
		checkBox_0.Size = new Size(65, 17);
		checkBox_0.TabIndex = 0;
		checkBox_0.Text = Class439.smethod_0(-435340321);
		checkBox_0.UseVisualStyleBackColor = true;
		label_0.AutoSize = true;
		label_0.Location = new Point(9, 35);
		label_0.Name = Class439.smethod_0(-435308722);
		label_0.Size = new Size(124, 13);
		label_0.TabIndex = 2;
		label_0.Text = Class439.smethod_0(-435308706);
		numericUpDown_0.Location = new Point(139, 32);
		numericUpDown_0.Maximum = new decimal(new int[4] { 10, 0, 0, 0 });
		numericUpDown_0.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435308743);
		numericUpDown_0.Size = new Size(35, 20);
		numericUpDown_0.TabIndex = 3;
		numericUpDown_0.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		button_0.Location = new Point(101, 64);
		button_0.Name = Class439.smethod_0(-435388174);
		button_0.Size = new Size(73, 25);
		button_0.TabIndex = 8;
		button_0.Text = Class439.smethod_0(-435380492);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(22, 64);
		button_1.Name = Class439.smethod_0(-435388222);
		button_1.Size = new Size(73, 25);
		button_1.TabIndex = 7;
		button_1.Text = Class439.smethod_0(-435391000);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(207, 100);
		base.Controls.Add(button_0);
		base.Controls.Add(button_1);
		base.Controls.Add(numericUpDown_0);
		base.Controls.Add(label_0);
		base.Controls.Add(checkBox_0);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Name = Class439.smethod_0(-435308786);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435328726);
		((ISupportInitialize)numericUpDown_0).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
