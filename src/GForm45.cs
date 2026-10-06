using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DAAS.Strategies;

public sealed class GForm45 : Form
{
	private StatisticsRecorder statisticsRecorder_0;

	private IContainer icontainer_0;

	private CheckBox checkBox_0;

	private GroupBox groupBox_0;

	private RadioButton radioButton_0;

	private RadioButton radioButton_1;

	private RadioButton radioButton_2;

	private RadioButton radioButton_3;

	private Label label_0;

	private NumericUpDown numericUpDown_0;

	private GroupBox groupBox_1;

	private CheckBox checkBox_1;

	private CheckBox checkBox_2;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private CheckBox checkBox_5;

	private CheckBox checkBox_6;

	private CheckBox checkBox_7;

	private CheckBox checkBox_8;

	private CheckBox checkBox_9;

	private CheckBox checkBox_10;

	private CheckBox checkBox_11;

	private GroupBox groupBox_2;

	private TextBox textBox_0;

	private Label label_1;

	private TextBox textBox_1;

	private Label label_2;

	private Label label_3;

	private NumericUpDown numericUpDown_1;

	private Label label_4;

	private Button button_0;

	private Button button_1;

	private TextBox textBox_2;

	private Label label_5;

	public GForm45(StatisticsRecorder statisticsRecorder_1)
	{
		method_2();
		statisticsRecorder_0 = statisticsRecorder_1;
		method_0();
	}

	private void method_0()
	{
		checkBox_0.Checked = statisticsRecorder_0.Enabled;
		if (statisticsRecorder_0.Trigger == 0)
		{
			radioButton_2.Checked = true;
		}
		if (statisticsRecorder_0.Trigger == 1)
		{
			radioButton_1.Checked = true;
		}
		if (statisticsRecorder_0.Trigger == 2)
		{
			radioButton_0.Checked = true;
		}
		if (statisticsRecorder_0.Trigger == 3)
		{
			radioButton_3.Checked = true;
			numericUpDown_0.Value = statisticsRecorder_0.OffsetInterval;
		}
		checkBox_8.Checked = statisticsRecorder_0.IncludeBid1;
		checkBox_7.Checked = statisticsRecorder_0.IncludeBidVolume1;
		checkBox_6.Checked = statisticsRecorder_0.IncludeAsk1;
		checkBox_5.Checked = statisticsRecorder_0.IncludeAskVolume1;
		checkBox_4.Checked = statisticsRecorder_0.IncludeBid2;
		checkBox_3.Checked = statisticsRecorder_0.IncludeBidVolume2;
		checkBox_2.Checked = statisticsRecorder_0.IncludeAsk2;
		checkBox_1.Checked = statisticsRecorder_0.IncludeAskVolume2;
		checkBox_9.Checked = statisticsRecorder_0.IncludeOffset;
		checkBox_11.Checked = statisticsRecorder_0.IncludeCurrDiff1;
		checkBox_10.Checked = statisticsRecorder_0.IncludeCurrDiff2;
		textBox_0.Text = statisticsRecorder_0.Extension;
		textBox_1.Text = statisticsRecorder_0.Separator;
		numericUpDown_1.Value = statisticsRecorder_0.FlushInterval;
		textBox_2.Text = statisticsRecorder_0.DateFormat;
	}

	private void method_1()
	{
		statisticsRecorder_0.Enabled = checkBox_0.Checked;
		if (radioButton_2.Checked)
		{
			statisticsRecorder_0.Trigger = 0;
		}
		if (radioButton_1.Checked)
		{
			statisticsRecorder_0.Trigger = 1;
		}
		if (radioButton_0.Checked)
		{
			statisticsRecorder_0.Trigger = 2;
		}
		if (radioButton_3.Checked)
		{
			statisticsRecorder_0.Trigger = 3;
			statisticsRecorder_0.OffsetInterval = (int)numericUpDown_0.Value;
		}
		statisticsRecorder_0.IncludeBid1 = checkBox_8.Checked;
		statisticsRecorder_0.IncludeBidVolume1 = checkBox_7.Checked;
		statisticsRecorder_0.IncludeAsk1 = checkBox_6.Checked;
		statisticsRecorder_0.IncludeAskVolume1 = checkBox_5.Checked;
		statisticsRecorder_0.IncludeBid2 = checkBox_4.Checked;
		statisticsRecorder_0.IncludeBidVolume2 = checkBox_3.Checked;
		statisticsRecorder_0.IncludeAsk2 = checkBox_2.Checked;
		statisticsRecorder_0.IncludeAskVolume2 = checkBox_1.Checked;
		statisticsRecorder_0.IncludeOffset = checkBox_9.Checked;
		statisticsRecorder_0.IncludeCurrDiff1 = checkBox_11.Checked;
		statisticsRecorder_0.IncludeCurrDiff2 = checkBox_10.Checked;
		statisticsRecorder_0.Extension = textBox_0.Text;
		statisticsRecorder_0.Separator = textBox_1.Text;
		statisticsRecorder_0.FlushInterval = (int)numericUpDown_1.Value;
		statisticsRecorder_0.DateFormat = textBox_2.Text;
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		method_1();
		base.DialogResult = DialogResult.OK;
	}

	private void button_1_Click(object sender, EventArgs e)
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
		checkBox_0 = new CheckBox();
		groupBox_0 = new GroupBox();
		radioButton_2 = new RadioButton();
		radioButton_1 = new RadioButton();
		radioButton_0 = new RadioButton();
		radioButton_3 = new RadioButton();
		label_0 = new Label();
		numericUpDown_0 = new NumericUpDown();
		groupBox_1 = new GroupBox();
		checkBox_8 = new CheckBox();
		checkBox_7 = new CheckBox();
		checkBox_5 = new CheckBox();
		checkBox_6 = new CheckBox();
		checkBox_1 = new CheckBox();
		checkBox_2 = new CheckBox();
		checkBox_3 = new CheckBox();
		checkBox_4 = new CheckBox();
		checkBox_11 = new CheckBox();
		checkBox_10 = new CheckBox();
		checkBox_9 = new CheckBox();
		groupBox_2 = new GroupBox();
		label_2 = new Label();
		textBox_1 = new TextBox();
		textBox_0 = new TextBox();
		label_1 = new Label();
		label_4 = new Label();
		numericUpDown_1 = new NumericUpDown();
		label_3 = new Label();
		button_0 = new Button();
		button_1 = new Button();
		textBox_2 = new TextBox();
		label_5 = new Label();
		groupBox_0.SuspendLayout();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		groupBox_1.SuspendLayout();
		groupBox_2.SuspendLayout();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		SuspendLayout();
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(17, 12);
		checkBox_0.Name = Class439.smethod_0(-435333934);
		checkBox_0.Size = new Size(65, 17);
		checkBox_0.TabIndex = 0;
		checkBox_0.Text = Class439.smethod_0(-435340321);
		checkBox_0.UseVisualStyleBackColor = true;
		groupBox_0.Controls.Add(label_0);
		groupBox_0.Controls.Add(numericUpDown_0);
		groupBox_0.Controls.Add(radioButton_3);
		groupBox_0.Controls.Add(radioButton_0);
		groupBox_0.Controls.Add(radioButton_1);
		groupBox_0.Controls.Add(radioButton_2);
		groupBox_0.Location = new Point(12, 38);
		groupBox_0.Name = Class439.smethod_0(-435346681);
		groupBox_0.Size = new Size(190, 113);
		groupBox_0.TabIndex = 1;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435295702);
		radioButton_2.AutoSize = true;
		radioButton_2.Checked = true;
		radioButton_2.Location = new Point(10, 19);
		radioButton_2.Name = Class439.smethod_0(-435295685);
		radioButton_2.Size = new Size(99, 17);
		radioButton_2.TabIndex = 0;
		radioButton_2.TabStop = true;
		radioButton_2.Text = Class439.smethod_0(-435295735);
		radioButton_2.UseVisualStyleBackColor = true;
		radioButton_1.AutoSize = true;
		radioButton_1.Location = new Point(10, 42);
		radioButton_1.Name = Class439.smethod_0(-435295728);
		radioButton_1.Size = new Size(103, 17);
		radioButton_1.TabIndex = 1;
		radioButton_1.Text = Class439.smethod_0(-435294745);
		radioButton_1.UseVisualStyleBackColor = true;
		radioButton_0.AutoSize = true;
		radioButton_0.Location = new Point(10, 65);
		radioButton_0.Name = Class439.smethod_0(-435294770);
		radioButton_0.Size = new Size(141, 17);
		radioButton_0.TabIndex = 2;
		radioButton_0.Text = Class439.smethod_0(-435294756);
		radioButton_0.UseVisualStyleBackColor = true;
		radioButton_3.AutoSize = true;
		radioButton_3.Location = new Point(10, 88);
		radioButton_3.Name = Class439.smethod_0(-435294785);
		radioButton_3.Size = new Size(50, 17);
		radioButton_3.TabIndex = 3;
		radioButton_3.Text = Class439.smethod_0(-435294840);
		radioButton_3.UseVisualStyleBackColor = true;
		label_0.AutoSize = true;
		label_0.Location = new Point(110, 89);
		label_0.Name = Class439.smethod_0(-435338076);
		label_0.Size = new Size(47, 13);
		label_0.TabIndex = 9;
		label_0.Text = Class439.smethod_0(-435345486);
		numericUpDown_0.Location = new Point(60, 87);
		numericUpDown_0.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435352918);
		numericUpDown_0.Size = new Size(44, 20);
		numericUpDown_0.TabIndex = 8;
		numericUpDown_0.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		groupBox_1.Controls.Add(checkBox_9);
		groupBox_1.Controls.Add(checkBox_10);
		groupBox_1.Controls.Add(checkBox_11);
		groupBox_1.Controls.Add(checkBox_1);
		groupBox_1.Controls.Add(checkBox_2);
		groupBox_1.Controls.Add(checkBox_3);
		groupBox_1.Controls.Add(checkBox_4);
		groupBox_1.Controls.Add(checkBox_5);
		groupBox_1.Controls.Add(checkBox_6);
		groupBox_1.Controls.Add(checkBox_7);
		groupBox_1.Controls.Add(checkBox_8);
		groupBox_1.Location = new Point(12, 157);
		groupBox_1.Name = Class439.smethod_0(-435349999);
		groupBox_1.Size = new Size(190, 180);
		groupBox_1.TabIndex = 2;
		groupBox_1.TabStop = false;
		groupBox_1.Text = Class439.smethod_0(-435294841);
		checkBox_8.AutoSize = true;
		checkBox_8.Location = new Point(10, 19);
		checkBox_8.Name = Class439.smethod_0(-435294832);
		checkBox_8.Size = new Size(50, 17);
		checkBox_8.TabIndex = 0;
		checkBox_8.Text = Class439.smethod_0(-435294867);
		checkBox_8.UseVisualStyleBackColor = true;
		checkBox_7.AutoSize = true;
		checkBox_7.Location = new Point(66, 19);
		checkBox_7.Name = Class439.smethod_0(-435294855);
		checkBox_7.Size = new Size(88, 17);
		checkBox_7.TabIndex = 1;
		checkBox_7.Text = Class439.smethod_0(-435294900);
		checkBox_7.UseVisualStyleBackColor = true;
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(66, 42);
		checkBox_5.Name = Class439.smethod_0(-435294893);
		checkBox_5.Size = new Size(91, 17);
		checkBox_5.TabIndex = 3;
		checkBox_5.Text = Class439.smethod_0(-435294938);
		checkBox_5.UseVisualStyleBackColor = true;
		checkBox_6.AutoSize = true;
		checkBox_6.Location = new Point(10, 42);
		checkBox_6.Name = Class439.smethod_0(-435294923);
		checkBox_6.Size = new Size(50, 17);
		checkBox_6.TabIndex = 2;
		checkBox_6.Text = Class439.smethod_0(-435326757);
		checkBox_6.UseVisualStyleBackColor = true;
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(66, 88);
		checkBox_1.Name = Class439.smethod_0(-435294970);
		checkBox_1.Size = new Size(91, 17);
		checkBox_1.TabIndex = 7;
		checkBox_1.Text = Class439.smethod_0(-435294955);
		checkBox_1.UseVisualStyleBackColor = true;
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(10, 88);
		checkBox_2.Name = Class439.smethod_0(-435294984);
		checkBox_2.Size = new Size(53, 17);
		checkBox_2.TabIndex = 6;
		checkBox_2.Text = Class439.smethod_0(-435294987);
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(66, 65);
		checkBox_3.Name = Class439.smethod_0(-435295039);
		checkBox_3.Size = new Size(88, 17);
		checkBox_3.TabIndex = 5;
		checkBox_3.Text = Class439.smethod_0(-435295020);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(10, 65);
		checkBox_4.Name = Class439.smethod_0(-435295045);
		checkBox_4.Size = new Size(50, 17);
		checkBox_4.TabIndex = 4;
		checkBox_4.Text = Class439.smethod_0(-435295052);
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_11.AutoSize = true;
		checkBox_11.Location = new Point(10, 111);
		checkBox_11.Name = Class439.smethod_0(-435295104);
		checkBox_11.Size = new Size(119, 17);
		checkBox_11.TabIndex = 8;
		checkBox_11.Text = Class439.smethod_0(-435295121);
		checkBox_11.UseVisualStyleBackColor = true;
		checkBox_10.AutoSize = true;
		checkBox_10.Location = new Point(10, 134);
		checkBox_10.Name = Class439.smethod_0(-435295158);
		checkBox_10.Size = new Size(119, 17);
		checkBox_10.TabIndex = 9;
		checkBox_10.Text = Class439.smethod_0(-435295151);
		checkBox_10.UseVisualStyleBackColor = true;
		checkBox_9.AutoSize = true;
		checkBox_9.Location = new Point(10, 157);
		checkBox_9.Name = Class439.smethod_0(-435295172);
		checkBox_9.Size = new Size(54, 17);
		checkBox_9.TabIndex = 10;
		checkBox_9.Text = Class439.smethod_0(-435326865);
		checkBox_9.UseVisualStyleBackColor = true;
		groupBox_2.Controls.Add(textBox_2);
		groupBox_2.Controls.Add(label_5);
		groupBox_2.Controls.Add(label_3);
		groupBox_2.Controls.Add(numericUpDown_1);
		groupBox_2.Controls.Add(label_4);
		groupBox_2.Controls.Add(textBox_0);
		groupBox_2.Controls.Add(label_1);
		groupBox_2.Controls.Add(textBox_1);
		groupBox_2.Controls.Add(label_2);
		groupBox_2.Location = new Point(12, 343);
		groupBox_2.Name = Class439.smethod_0(-435349264);
		groupBox_2.Size = new Size(190, 109);
		groupBox_2.TabIndex = 3;
		groupBox_2.TabStop = false;
		groupBox_2.Text = Class439.smethod_0(-435295217);
		label_2.AutoSize = true;
		label_2.Location = new Point(12, 16);
		label_2.Name = Class439.smethod_0(-435411506);
		label_2.Size = new Size(53, 13);
		label_2.TabIndex = 0;
		label_2.Text = Class439.smethod_0(-435295203);
		textBox_1.Location = new Point(66, 13);
		textBox_1.Name = Class439.smethod_0(-435294227);
		textBox_1.Size = new Size(24, 20);
		textBox_1.TabIndex = 1;
		textBox_1.Text = Class439.smethod_0(-435389691);
		textBox_0.Location = new Point(155, 13);
		textBox_0.Name = Class439.smethod_0(-435294224);
		textBox_0.Size = new Size(24, 20);
		textBox_0.TabIndex = 3;
		textBox_0.Text = Class439.smethod_0(-435291156);
		label_1.AutoSize = true;
		label_1.Location = new Point(101, 16);
		label_1.Name = Class439.smethod_0(-435387401);
		label_1.Size = new Size(53, 13);
		label_1.TabIndex = 2;
		label_1.Text = Class439.smethod_0(-435294265);
		label_4.AutoSize = true;
		label_4.Location = new Point(14, 81);
		label_4.Name = Class439.smethod_0(-435387473);
		label_4.Size = new Size(69, 13);
		label_4.TabIndex = 4;
		label_4.Text = Class439.smethod_0(-435294249);
		numericUpDown_1.Location = new Point(87, 79);
		numericUpDown_1.Maximum = new decimal(new int[4] { 1410065408, 2, 0, 0 });
		numericUpDown_1.Minimum = new decimal(new int[4] { 10, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435294280);
		numericUpDown_1.Size = new Size(51, 20);
		numericUpDown_1.TabIndex = 5;
		numericUpDown_1.Value = new decimal(new int[4] { 300, 0, 0, 0 });
		label_3.AutoSize = true;
		label_3.Location = new Point(144, 82);
		label_3.Name = Class439.smethod_0(-435387676);
		label_3.Size = new Size(12, 13);
		label_3.TabIndex = 6;
		label_3.Text = Class439.smethod_0(-435374670);
		button_0.Location = new Point(35, 458);
		button_0.Name = Class439.smethod_0(-435388110);
		button_0.Size = new Size(75, 23);
		button_0.TabIndex = 4;
		button_0.Text = Class439.smethod_0(-435388194);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(116, 458);
		button_1.Name = Class439.smethod_0(-435388246);
		button_1.Size = new Size(75, 23);
		button_1.TabIndex = 5;
		button_1.Text = Class439.smethod_0(-435380492);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		textBox_2.Location = new Point(14, 53);
		textBox_2.Name = Class439.smethod_0(-435294334);
		textBox_2.Size = new Size(165, 20);
		textBox_2.TabIndex = 8;
		textBox_2.Text = Class439.smethod_0(-435352198);
		label_5.AutoSize = true;
		label_5.Location = new Point(11, 36);
		label_5.Name = Class439.smethod_0(-435387769);
		label_5.Size = new Size(62, 13);
		label_5.TabIndex = 7;
		label_5.Text = Class439.smethod_0(-435294314);
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(209, 487);
		base.Controls.Add(button_1);
		base.Controls.Add(button_0);
		base.Controls.Add(groupBox_2);
		base.Controls.Add(groupBox_1);
		base.Controls.Add(groupBox_0);
		base.Controls.Add(checkBox_0);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Name = Class439.smethod_0(-435294364);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435294400);
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		((ISupportInitialize)numericUpDown_0).EndInit();
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		((ISupportInitialize)numericUpDown_1).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
