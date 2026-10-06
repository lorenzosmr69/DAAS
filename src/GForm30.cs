using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public sealed class GForm30 : Form
{
	private GClass57 gclass57_0;

	private IContainer icontainer_0;

	private Label label_0;

	public ComboBox comboBox_0;

	public ComboBox comboBox_1;

	private Label label_1;

	private Label label_2;

	public NumericUpDown numericUpDown_0;

	public NumericUpDown numericUpDown_1;

	private Label label_3;

	private Button button_0;

	private Button button_1;

	public GForm30(GClass57 gclass57_1)
	{
		method_1();
		gclass57_0 = gclass57_1;
		method_0();
	}

	private void method_0()
	{
		label_0.Text = gclass57_0.method_3(Class439.smethod_0(-435309469));
		label_1.Text = gclass57_0.method_3(Class439.smethod_0(-435309447));
		label_2.Text = gclass57_0.method_3(Class439.smethod_0(-435368679));
		label_3.Text = gclass57_0.method_3(Class439.smethod_0(-435329813));
		button_0.Text = gclass57_0.method_3(Class439.smethod_0(-435329109));
		button_1.Text = gclass57_0.method_3(Class439.smethod_0(-435329119));
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		if (comboBox_0.SelectedItem == null)
		{
			MessageBox.Show(Class439.smethod_0(-435309449));
		}
		else if (comboBox_1.SelectedItem == null)
		{
			MessageBox.Show(Class439.smethod_0(-435309528));
		}
		else
		{
			base.DialogResult = DialogResult.OK;
		}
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

	private void method_1()
	{
		label_0 = new Label();
		comboBox_0 = new ComboBox();
		comboBox_1 = new ComboBox();
		label_1 = new Label();
		label_2 = new Label();
		numericUpDown_0 = new NumericUpDown();
		numericUpDown_1 = new NumericUpDown();
		label_3 = new Label();
		button_0 = new Button();
		button_1 = new Button();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		SuspendLayout();
		label_0.AutoSize = true;
		label_0.Location = new Point(21, 15);
		label_0.Name = Class439.smethod_0(-435309553);
		label_0.Size = new Size(53, 13);
		label_0.TabIndex = 0;
		label_0.Text = Class439.smethod_0(-435309550);
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Items.AddRange(new object[24]
		{
			Class439.smethod_0(-435408758),
			Class439.smethod_0(-435416498),
			Class439.smethod_0(-435416458),
			Class439.smethod_0(-435416506),
			Class439.smethod_0(-435390404),
			Class439.smethod_0(-435416490),
			Class439.smethod_0(-435416482),
			Class439.smethod_0(-435358703),
			Class439.smethod_0(-435417647),
			Class439.smethod_0(-435357719),
			Class439.smethod_0(-435357727),
			Class439.smethod_0(-435357698),
			Class439.smethod_0(-435357705),
			Class439.smethod_0(-435357748),
			Class439.smethod_0(-435357755),
			Class439.smethod_0(-435357742),
			Class439.smethod_0(-435357781),
			Class439.smethod_0(-435357792),
			Class439.smethod_0(-435357879),
			Class439.smethod_0(-435357882),
			Class439.smethod_0(-435357917),
			Class439.smethod_0(-435357896),
			Class439.smethod_0(-435357903),
			Class439.smethod_0(-435357938)
		});
		comboBox_0.Location = new Point(80, 12);
		comboBox_0.Name = Class439.smethod_0(-435308573);
		comboBox_0.Size = new Size(57, 21);
		comboBox_0.TabIndex = 1;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Items.AddRange(new object[24]
		{
			Class439.smethod_0(-435408758),
			Class439.smethod_0(-435416498),
			Class439.smethod_0(-435416458),
			Class439.smethod_0(-435416506),
			Class439.smethod_0(-435390404),
			Class439.smethod_0(-435416490),
			Class439.smethod_0(-435416482),
			Class439.smethod_0(-435358703),
			Class439.smethod_0(-435417647),
			Class439.smethod_0(-435357719),
			Class439.smethod_0(-435357727),
			Class439.smethod_0(-435357698),
			Class439.smethod_0(-435357705),
			Class439.smethod_0(-435357748),
			Class439.smethod_0(-435357755),
			Class439.smethod_0(-435357742),
			Class439.smethod_0(-435357781),
			Class439.smethod_0(-435357792),
			Class439.smethod_0(-435357879),
			Class439.smethod_0(-435357882),
			Class439.smethod_0(-435357917),
			Class439.smethod_0(-435357896),
			Class439.smethod_0(-435357903),
			Class439.smethod_0(-435357938)
		});
		comboBox_1.Location = new Point(80, 39);
		comboBox_1.Name = Class439.smethod_0(-435308559);
		comboBox_1.Size = new Size(57, 21);
		comboBox_1.TabIndex = 3;
		label_1.AutoSize = true;
		label_1.Location = new Point(24, 42);
		label_1.Name = Class439.smethod_0(-435308607);
		label_1.Size = new Size(50, 13);
		label_1.TabIndex = 2;
		label_1.Text = Class439.smethod_0(-435308586);
		label_2.AutoSize = true;
		label_2.Location = new Point(12, 76);
		label_2.Name = Class439.smethod_0(-435334884);
		label_2.Size = new Size(62, 13);
		label_2.TabIndex = 4;
		label_2.Text = Class439.smethod_0(-435339375);
		numericUpDown_0.Location = new Point(80, 74);
		numericUpDown_0.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_0.Minimum = new decimal(new int[4] { 10000000, 0, 0, -2147483648 });
		numericUpDown_0.Name = Class439.smethod_0(-435308639);
		numericUpDown_0.Size = new Size(53, 20);
		numericUpDown_0.TabIndex = 5;
		numericUpDown_0.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		numericUpDown_1.Location = new Point(80, 100);
		numericUpDown_1.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_1.Minimum = new decimal(new int[4] { 10000000, 0, 0, -2147483648 });
		numericUpDown_1.Name = Class439.smethod_0(-435308618);
		numericUpDown_1.Size = new Size(53, 20);
		numericUpDown_1.TabIndex = 7;
		numericUpDown_1.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_3.AutoSize = true;
		label_3.Location = new Point(12, 102);
		label_3.Name = Class439.smethod_0(-435334832);
		label_3.Size = new Size(63, 13);
		label_3.TabIndex = 6;
		label_3.Text = Class439.smethod_0(-435334875);
		button_0.Location = new Point(12, 143);
		button_0.Name = Class439.smethod_0(-435388222);
		button_0.Size = new Size(63, 23);
		button_0.TabIndex = 8;
		button_0.Text = Class439.smethod_0(-435391000);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(89, 143);
		button_1.Name = Class439.smethod_0(-435388174);
		button_1.Size = new Size(63, 23);
		button_1.TabIndex = 9;
		button_1.Text = Class439.smethod_0(-435380492);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(164, 178);
		base.Controls.Add(button_1);
		base.Controls.Add(button_0);
		base.Controls.Add(numericUpDown_1);
		base.Controls.Add(label_3);
		base.Controls.Add(numericUpDown_0);
		base.Controls.Add(label_2);
		base.Controls.Add(comboBox_1);
		base.Controls.Add(label_1);
		base.Controls.Add(comboBox_0);
		base.Controls.Add(label_0);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Name = Class439.smethod_0(-435308668);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435308689);
		((ISupportInitialize)numericUpDown_0).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
