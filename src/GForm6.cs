using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using DAAS.Strategies;
using DAAS.Strategies.BrightDuo;
using Newtonsoft.Json;

public sealed class GForm6 : Form
{
	private BrightDuoInstrument brightDuoInstrument_0;

	private GClass57 gclass57_0;

	private IContainer icontainer_0;

	public ContextMenuStrip contextMenuStrip_0;

	public ToolStripMenuItem toolStripMenuItem_0;

	public ToolStripMenuItem toolStripMenuItem_1;

	private Button button_0;

	private Button button_1;

	private GroupBox groupBox_0;

	private NumericUpDown numericUpDown_0;

	private Label label_0;

	private Label label_1;

	private NumericUpDown numericUpDown_1;

	private Label label_2;

	private ComboBox comboBox_0;

	private Label label_3;

	private NumericUpDown numericUpDown_2;

	private Label label_4;

	private NumericUpDown numericUpDown_3;

	private Label label_5;

	private NumericUpDown numericUpDown_4;

	private Label label_6;

	private NumericUpDown numericUpDown_5;

	private Label label_7;

	private CheckBox checkBox_0;

	private GroupBox groupBox_1;

	private NumericUpDown numericUpDown_6;

	private Label label_8;

	private NumericUpDown numericUpDown_7;

	private Label label_9;

	private ComboBox comboBox_1;

	private Label label_10;

	private NumericUpDown numericUpDown_8;

	private Label label_11;

	private NumericUpDown numericUpDown_9;

	private Label label_12;

	private NumericUpDown numericUpDown_10;

	private Label label_13;

	private NumericUpDown numericUpDown_11;

	private Label label_14;

	private CheckBox checkBox_1;

	private GroupBox groupBox_2;

	private NumericUpDown numericUpDown_12;

	private Label label_15;

	private NumericUpDown numericUpDown_13;

	private Label label_16;

	private ComboBox comboBox_2;

	private Label label_17;

	private NumericUpDown numericUpDown_14;

	private Label label_18;

	private NumericUpDown numericUpDown_15;

	private Label label_19;

	private NumericUpDown numericUpDown_16;

	private Label label_20;

	private NumericUpDown numericUpDown_17;

	private Label label_21;

	private CheckBox checkBox_2;

	private ComboBox comboBox_3;

	private Label label_22;

	private ComboBox comboBox_4;

	private Label label_23;

	private ComboBox comboBox_5;

	private Label label_24;

	private NumericUpDown numericUpDown_18;

	private Label label_25;

	private NumericUpDown numericUpDown_19;

	private Label label_26;

	private NumericUpDown numericUpDown_20;

	private Label label_27;

	private NumericUpDown numericUpDown_21;

	private Label label_28;

	private Label label_29;

	private Label label_30;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private CheckBox checkBox_5;

	private Button button_2;

	private Button button_3;

	public GForm6(BrightDuoInstrument brightDuoInstrument_1, GClass57 gclass57_1)
	{
		method_9();
		brightDuoInstrument_0 = brightDuoInstrument_1;
		gclass57_0 = gclass57_1;
		method_4();
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (method_0())
		{
			method_8();
			base.DialogResult = DialogResult.OK;
		}
	}

	private bool method_0()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (checkBox_0.Checked)
		{
			try
			{
				num = int.Parse(comboBox_3.Text);
			}
			catch (Exception)
			{
				MessageBox.Show(Class439.smethod_0(-435351027));
				return false;
			}
			if (comboBox_0.Text == string.Empty)
			{
				MessageBox.Show(Class439.smethod_0(-435350025));
				return false;
			}
		}
		if (checkBox_1.Checked)
		{
			try
			{
				num2 = int.Parse(comboBox_4.Text);
			}
			catch (Exception)
			{
				MessageBox.Show(Class439.smethod_0(-435350099));
				return false;
			}
			if (comboBox_1.Text == string.Empty)
			{
				MessageBox.Show(Class439.smethod_0(-435350121));
				return false;
			}
		}
		if (checkBox_2.Checked)
		{
			try
			{
				num3 = int.Parse(comboBox_5.Text);
			}
			catch (Exception)
			{
				MessageBox.Show(Class439.smethod_0(-435350195));
				return false;
			}
			if (comboBox_2.Text == string.Empty)
			{
				MessageBox.Show(Class439.smethod_0(-435350217));
				return false;
			}
		}
		if (num + num2 + num3 != 100)
		{
			MessageBox.Show(Class439.smethod_0(-435350291));
			return false;
		}
		return true;
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void method_1(OrderManagmentOptions orderManagmentOptions_0)
	{
		checkBox_0.Checked = orderManagmentOptions_0.Enabled;
		comboBox_3.Text = orderManagmentOptions_0.PercentsToClose.ToString();
		numericUpDown_5.Value = (decimal)orderManagmentOptions_0.StopLoss;
		numericUpDown_4.Value = (decimal)orderManagmentOptions_0.TakeProfit;
		numericUpDown_3.Value = (decimal)orderManagmentOptions_0.MinProfit;
		numericUpDown_0.Value = (decimal)orderManagmentOptions_0.PipsForMinProfit;
		numericUpDown_2.Value = (decimal)orderManagmentOptions_0.TrailingStep;
		comboBox_0.SelectedIndex = comboBox_0.Items.IndexOf(orderManagmentOptions_0.TrailingUnits);
		numericUpDown_1.Value = orderManagmentOptions_0.OrderLifeTime;
		checkBox_3.Checked = orderManagmentOptions_0.SpreadSL;
	}

	private void method_2(OrderManagmentOptions orderManagmentOptions_0)
	{
		checkBox_1.Checked = brightDuoInstrument_0.trailingOptions2.Enabled;
		comboBox_4.Text = orderManagmentOptions_0.PercentsToClose.ToString();
		numericUpDown_11.Value = (decimal)orderManagmentOptions_0.StopLoss;
		numericUpDown_10.Value = (decimal)orderManagmentOptions_0.TakeProfit;
		numericUpDown_9.Value = (decimal)orderManagmentOptions_0.MinProfit;
		numericUpDown_6.Value = (decimal)orderManagmentOptions_0.PipsForMinProfit;
		numericUpDown_8.Value = (decimal)orderManagmentOptions_0.TrailingStep;
		comboBox_1.SelectedIndex = comboBox_0.Items.IndexOf(orderManagmentOptions_0.TrailingUnits);
		numericUpDown_7.Value = orderManagmentOptions_0.OrderLifeTime;
		checkBox_4.Checked = orderManagmentOptions_0.SpreadSL;
	}

	private void method_3(OrderManagmentOptions orderManagmentOptions_0)
	{
		checkBox_2.Checked = orderManagmentOptions_0.Enabled;
		comboBox_5.Text = orderManagmentOptions_0.PercentsToClose.ToString();
		numericUpDown_17.Value = (decimal)orderManagmentOptions_0.StopLoss;
		numericUpDown_16.Value = (decimal)orderManagmentOptions_0.TakeProfit;
		numericUpDown_15.Value = (decimal)orderManagmentOptions_0.MinProfit;
		numericUpDown_12.Value = (decimal)orderManagmentOptions_0.PipsForMinProfit;
		numericUpDown_14.Value = (decimal)orderManagmentOptions_0.TrailingStep;
		comboBox_2.SelectedIndex = comboBox_0.Items.IndexOf(orderManagmentOptions_0.TrailingUnits);
		numericUpDown_13.Value = orderManagmentOptions_0.OrderLifeTime;
		checkBox_5.Checked = orderManagmentOptions_0.SpreadSL;
	}

	private void method_4()
	{
		numericUpDown_21.Value = (decimal)brightDuoInstrument_0.MinLot1;
		numericUpDown_20.Value = (decimal)brightDuoInstrument_0.LotStep1;
		numericUpDown_19.Value = (decimal)brightDuoInstrument_0.MinLot2;
		numericUpDown_18.Value = (decimal)brightDuoInstrument_0.LotStep2;
		method_1(brightDuoInstrument_0.trailingOptions1);
		method_2(brightDuoInstrument_0.trailingOptions2);
		method_3(brightDuoInstrument_0.trailingOptions3);
	}

	private void method_5(OrderManagmentOptions orderManagmentOptions_0)
	{
		orderManagmentOptions_0.Enabled = checkBox_0.Checked;
		if (checkBox_0.Checked)
		{
			orderManagmentOptions_0.PercentsToClose = int.Parse(comboBox_3.Text);
		}
		orderManagmentOptions_0.StopLoss = (double)numericUpDown_5.Value;
		orderManagmentOptions_0.TakeProfit = (double)numericUpDown_4.Value;
		orderManagmentOptions_0.MinProfit = (double)numericUpDown_3.Value;
		orderManagmentOptions_0.PipsForMinProfit = (double)numericUpDown_0.Value;
		orderManagmentOptions_0.TrailingStep = (double)numericUpDown_2.Value;
		orderManagmentOptions_0.TrailingUnits = comboBox_0.Text;
		orderManagmentOptions_0.OrderLifeTime = (int)numericUpDown_1.Value;
		orderManagmentOptions_0.SpreadSL = checkBox_3.Checked;
	}

	private void method_6(OrderManagmentOptions orderManagmentOptions_0)
	{
		orderManagmentOptions_0.Enabled = checkBox_1.Checked;
		if (checkBox_1.Checked)
		{
			orderManagmentOptions_0.PercentsToClose = int.Parse(comboBox_4.Text);
		}
		orderManagmentOptions_0.StopLoss = (double)numericUpDown_11.Value;
		orderManagmentOptions_0.TakeProfit = (double)numericUpDown_10.Value;
		orderManagmentOptions_0.MinProfit = (double)numericUpDown_9.Value;
		orderManagmentOptions_0.PipsForMinProfit = (double)numericUpDown_6.Value;
		orderManagmentOptions_0.TrailingStep = (double)numericUpDown_8.Value;
		orderManagmentOptions_0.TrailingUnits = comboBox_1.Text;
		orderManagmentOptions_0.OrderLifeTime = (int)numericUpDown_7.Value;
		orderManagmentOptions_0.SpreadSL = checkBox_4.Checked;
	}

	private void method_7(OrderManagmentOptions orderManagmentOptions_0)
	{
		orderManagmentOptions_0.Enabled = checkBox_2.Checked;
		if (checkBox_2.Checked)
		{
			orderManagmentOptions_0.PercentsToClose = int.Parse(comboBox_5.Text);
		}
		orderManagmentOptions_0.StopLoss = (double)numericUpDown_17.Value;
		orderManagmentOptions_0.TakeProfit = (double)numericUpDown_16.Value;
		orderManagmentOptions_0.MinProfit = (double)numericUpDown_15.Value;
		orderManagmentOptions_0.PipsForMinProfit = (double)numericUpDown_12.Value;
		orderManagmentOptions_0.TrailingStep = (double)numericUpDown_14.Value;
		orderManagmentOptions_0.TrailingUnits = comboBox_2.Text;
		orderManagmentOptions_0.OrderLifeTime = (int)numericUpDown_13.Value;
		orderManagmentOptions_0.SpreadSL = checkBox_5.Checked;
	}

	private void method_8()
	{
		brightDuoInstrument_0.MinLot1 = (double)numericUpDown_21.Value;
		brightDuoInstrument_0.LotStep1 = (double)numericUpDown_20.Value;
		brightDuoInstrument_0.MinLot2 = (double)numericUpDown_19.Value;
		brightDuoInstrument_0.LotStep2 = (double)numericUpDown_18.Value;
		method_5(brightDuoInstrument_0.trailingOptions1);
		method_6(brightDuoInstrument_0.trailingOptions2);
		method_7(brightDuoInstrument_0.trailingOptions3);
	}

	private void groupBox_2_Enter(object sender, EventArgs e)
	{
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		string string_ = string.Empty;
		if (GClass30.smethod_16(gclass57_0.method_3(Class439.smethod_0(-435385934)), gclass57_0.method_3(Class439.smethod_0(-435350317)), ref string_) == DialogResult.OK)
		{
			method_8();
			string path = Class439.smethod_0(-435350359) + string_ + Class439.smethod_0(-435350381);
			if (!Directory.Exists(Class439.smethod_0(-435350418)))
			{
				Directory.CreateDirectory(Class439.smethod_0(-435350418));
			}
			b b2 = new b();
			method_5(b2.trailingOptions1);
			method_6(b2.trailingOptions2);
			method_7(b2.trailingOptions3);
			string contents = JsonConvert.SerializeObject(b2);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		GForm50 gForm = new GForm50(Class439.smethod_0(-435350418));
		if (gForm.ShowDialog() == DialogResult.OK)
		{
			string value = File.ReadAllText(Class439.smethod_0(-435350359) + gForm.string_0, Encoding.UTF8);
			b b2 = new b();
			b2 = JsonConvert.DeserializeObject<b>(value);
			method_1(b2.trailingOptions1);
			method_2(b2.trailingOptions2);
			method_3(b2.trailingOptions3);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_9()
	{
		icontainer_0 = new Container();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		button_0 = new Button();
		button_1 = new Button();
		groupBox_0 = new GroupBox();
		checkBox_3 = new CheckBox();
		comboBox_3 = new ComboBox();
		label_22 = new Label();
		numericUpDown_0 = new NumericUpDown();
		label_0 = new Label();
		label_1 = new Label();
		numericUpDown_1 = new NumericUpDown();
		label_2 = new Label();
		comboBox_0 = new ComboBox();
		label_3 = new Label();
		numericUpDown_2 = new NumericUpDown();
		label_4 = new Label();
		numericUpDown_3 = new NumericUpDown();
		label_5 = new Label();
		numericUpDown_4 = new NumericUpDown();
		label_6 = new Label();
		numericUpDown_5 = new NumericUpDown();
		label_7 = new Label();
		checkBox_0 = new CheckBox();
		groupBox_1 = new GroupBox();
		checkBox_4 = new CheckBox();
		label_29 = new Label();
		comboBox_4 = new ComboBox();
		label_23 = new Label();
		numericUpDown_6 = new NumericUpDown();
		label_8 = new Label();
		numericUpDown_7 = new NumericUpDown();
		label_9 = new Label();
		comboBox_1 = new ComboBox();
		label_10 = new Label();
		numericUpDown_8 = new NumericUpDown();
		label_11 = new Label();
		numericUpDown_9 = new NumericUpDown();
		label_12 = new Label();
		numericUpDown_10 = new NumericUpDown();
		label_13 = new Label();
		numericUpDown_11 = new NumericUpDown();
		label_14 = new Label();
		checkBox_1 = new CheckBox();
		groupBox_2 = new GroupBox();
		checkBox_5 = new CheckBox();
		label_30 = new Label();
		comboBox_5 = new ComboBox();
		label_24 = new Label();
		numericUpDown_12 = new NumericUpDown();
		label_15 = new Label();
		numericUpDown_13 = new NumericUpDown();
		label_16 = new Label();
		comboBox_2 = new ComboBox();
		label_17 = new Label();
		numericUpDown_14 = new NumericUpDown();
		label_18 = new Label();
		numericUpDown_15 = new NumericUpDown();
		label_19 = new Label();
		numericUpDown_16 = new NumericUpDown();
		label_20 = new Label();
		numericUpDown_17 = new NumericUpDown();
		label_21 = new Label();
		checkBox_2 = new CheckBox();
		numericUpDown_18 = new NumericUpDown();
		label_25 = new Label();
		numericUpDown_19 = new NumericUpDown();
		label_26 = new Label();
		numericUpDown_20 = new NumericUpDown();
		label_27 = new Label();
		numericUpDown_21 = new NumericUpDown();
		label_28 = new Label();
		button_2 = new Button();
		button_3 = new Button();
		contextMenuStrip_0.SuspendLayout();
		groupBox_0.SuspendLayout();
		((ISupportInitialize)numericUpDown_0).BeginInit();
		((ISupportInitialize)numericUpDown_1).BeginInit();
		((ISupportInitialize)numericUpDown_2).BeginInit();
		((ISupportInitialize)numericUpDown_3).BeginInit();
		((ISupportInitialize)numericUpDown_4).BeginInit();
		((ISupportInitialize)numericUpDown_5).BeginInit();
		groupBox_1.SuspendLayout();
		((ISupportInitialize)numericUpDown_6).BeginInit();
		((ISupportInitialize)numericUpDown_7).BeginInit();
		((ISupportInitialize)numericUpDown_8).BeginInit();
		((ISupportInitialize)numericUpDown_9).BeginInit();
		((ISupportInitialize)numericUpDown_10).BeginInit();
		((ISupportInitialize)numericUpDown_11).BeginInit();
		groupBox_2.SuspendLayout();
		((ISupportInitialize)numericUpDown_12).BeginInit();
		((ISupportInitialize)numericUpDown_13).BeginInit();
		((ISupportInitialize)numericUpDown_14).BeginInit();
		((ISupportInitialize)numericUpDown_15).BeginInit();
		((ISupportInitialize)numericUpDown_16).BeginInit();
		((ISupportInitialize)numericUpDown_17).BeginInit();
		((ISupportInitialize)numericUpDown_18).BeginInit();
		((ISupportInitialize)numericUpDown_19).BeginInit();
		((ISupportInitialize)numericUpDown_20).BeginInit();
		((ISupportInitialize)numericUpDown_21).BeginInit();
		SuspendLayout();
		contextMenuStrip_0.ImageScalingSize = new Size(20, 20);
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[2] { toolStripMenuItem_0, toolStripMenuItem_1 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_0.Size = new Size(118, 48);
		toolStripMenuItem_0.Name = Class439.smethod_0(-435355914);
		toolStripMenuItem_0.Size = new Size(117, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435407359);
		toolStripMenuItem_1.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_1.Size = new Size(117, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435342236);
		button_0.Location = new Point(637, 315);
		button_0.Name = Class439.smethod_0(-435388174);
		button_0.Size = new Size(66, 23);
		button_0.TabIndex = 87;
		button_0.Text = Class439.smethod_0(-435380492);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		button_1.Location = new Point(578, 315);
		button_1.Name = Class439.smethod_0(-435388222);
		button_1.Size = new Size(54, 23);
		button_1.TabIndex = 86;
		button_1.Text = Class439.smethod_0(-435388194);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		groupBox_0.Controls.Add(checkBox_3);
		groupBox_0.Controls.Add(comboBox_3);
		groupBox_0.Controls.Add(label_22);
		groupBox_0.Controls.Add(numericUpDown_0);
		groupBox_0.Controls.Add(label_0);
		groupBox_0.Controls.Add(label_1);
		groupBox_0.Controls.Add(numericUpDown_1);
		groupBox_0.Controls.Add(label_2);
		groupBox_0.Controls.Add(comboBox_0);
		groupBox_0.Controls.Add(label_3);
		groupBox_0.Controls.Add(numericUpDown_2);
		groupBox_0.Controls.Add(label_4);
		groupBox_0.Controls.Add(numericUpDown_3);
		groupBox_0.Controls.Add(label_5);
		groupBox_0.Controls.Add(numericUpDown_4);
		groupBox_0.Controls.Add(label_6);
		groupBox_0.Controls.Add(numericUpDown_5);
		groupBox_0.Controls.Add(label_7);
		groupBox_0.Controls.Add(checkBox_0);
		groupBox_0.Location = new Point(12, 12);
		groupBox_0.Name = Class439.smethod_0(-435346681);
		groupBox_0.Size = new Size(220, 281);
		groupBox_0.TabIndex = 106;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435350445);
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(97, 252);
		checkBox_3.Name = Class439.smethod_0(-435350478);
		checkBox_3.Size = new Size(76, 17);
		checkBox_3.TabIndex = 118;
		checkBox_3.Text = Class439.smethod_0(-435350528);
		checkBox_3.UseVisualStyleBackColor = true;
		comboBox_3.FormattingEnabled = true;
		comboBox_3.Items.AddRange(new object[10]
		{
			Class439.smethod_0(-435357727),
			Class439.smethod_0(-435357917),
			Class439.smethod_0(-435358125),
			Class439.smethod_0(-435385586),
			Class439.smethod_0(-435356985),
			Class439.smethod_0(-435350512),
			Class439.smethod_0(-435349527),
			Class439.smethod_0(-435349530),
			Class439.smethod_0(-435368622),
			Class439.smethod_0(-435349505)
		});
		comboBox_3.Location = new Point(98, 50);
		comboBox_3.Name = Class439.smethod_0(-435349515);
		comboBox_3.Size = new Size(75, 21);
		comboBox_3.TabIndex = 117;
		label_22.AutoSize = true;
		label_22.Location = new Point(51, 53);
		label_22.Name = Class439.smethod_0(-435349550);
		label_22.Size = new Size(44, 13);
		label_22.TabIndex = 116;
		label_22.Text = Class439.smethod_0(-435349588);
		numericUpDown_0.Location = new Point(100, 143);
		numericUpDown_0.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_0.Name = Class439.smethod_0(-435349570);
		numericUpDown_0.Size = new Size(75, 20);
		numericUpDown_0.TabIndex = 115;
		numericUpDown_0.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_0.AutoSize = true;
		label_0.Location = new Point(7, 145);
		label_0.Name = Class439.smethod_0(-435387401);
		label_0.Size = new Size(88, 13);
		label_0.TabIndex = 114;
		label_0.Text = Class439.smethod_0(-435349628);
		label_1.AutoSize = true;
		label_1.Location = new Point(179, 225);
		label_1.Name = Class439.smethod_0(-435411506);
		label_1.Size = new Size(24, 13);
		label_1.TabIndex = 113;
		label_1.Text = Class439.smethod_0(-435349662);
		numericUpDown_1.Location = new Point(99, 223);
		numericUpDown_1.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_1.Name = Class439.smethod_0(-435349640);
		numericUpDown_1.Size = new Size(74, 20);
		numericUpDown_1.TabIndex = 112;
		label_2.AutoSize = true;
		label_2.Location = new Point(19, 225);
		label_2.Name = Class439.smethod_0(-435349693);
		label_2.Size = new Size(68, 13);
		label_2.TabIndex = 111;
		label_2.Text = Class439.smethod_0(-435349718);
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435349697),
			Class439.smethod_0(-435370554)
		});
		comboBox_0.Location = new Point(99, 195);
		comboBox_0.Name = Class439.smethod_0(-435349752);
		comboBox_0.Size = new Size(75, 21);
		comboBox_0.TabIndex = 110;
		label_3.AutoSize = true;
		label_3.Location = new Point(52, 198);
		label_3.Name = Class439.smethod_0(-435349733);
		label_3.Size = new Size(31, 13);
		label_3.TabIndex = 109;
		label_3.Text = Class439.smethod_0(-435349782);
		numericUpDown_2.Location = new Point(100, 169);
		numericUpDown_2.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_2.Name = Class439.smethod_0(-435349786);
		numericUpDown_2.Size = new Size(75, 20);
		numericUpDown_2.TabIndex = 108;
		numericUpDown_2.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		label_4.AutoSize = true;
		label_4.Location = new Point(26, 172);
		label_4.Name = Class439.smethod_0(-435349816);
		label_4.Size = new Size(64, 13);
		label_4.TabIndex = 107;
		label_4.Text = Class439.smethod_0(-435349795);
		numericUpDown_3.Location = new Point(100, 119);
		numericUpDown_3.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_3.Name = Class439.smethod_0(-435349855);
		numericUpDown_3.Size = new Size(75, 20);
		numericUpDown_3.TabIndex = 106;
		numericUpDown_3.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_5.AutoSize = true;
		label_5.Location = new Point(29, 121);
		label_5.Name = Class439.smethod_0(-435349836);
		label_5.Size = new Size(50, 13);
		label_5.TabIndex = 105;
		label_5.Text = Class439.smethod_0(-435349861);
		numericUpDown_4.Location = new Point(100, 97);
		numericUpDown_4.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_4.Name = Class439.smethod_0(-435349912);
		numericUpDown_4.Size = new Size(75, 20);
		numericUpDown_4.TabIndex = 104;
		numericUpDown_4.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_6.AutoSize = true;
		label_6.Location = new Point(29, 101);
		label_6.Name = Class439.smethod_0(-435349895);
		label_6.Size = new Size(55, 13);
		label_6.TabIndex = 103;
		label_6.Text = Class439.smethod_0(-435349939);
		numericUpDown_5.Location = new Point(100, 77);
		numericUpDown_5.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_5.Name = Class439.smethod_0(-435349934);
		numericUpDown_5.Size = new Size(75, 20);
		numericUpDown_5.TabIndex = 102;
		numericUpDown_5.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		label_7.AutoSize = true;
		label_7.Location = new Point(29, 80);
		label_7.Name = Class439.smethod_0(-435349981);
		label_7.Size = new Size(47, 13);
		label_7.TabIndex = 101;
		label_7.Text = Class439.smethod_0(-435349967);
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(29, 27);
		checkBox_0.Name = Class439.smethod_0(-435350016);
		checkBox_0.Size = new Size(65, 17);
		checkBox_0.TabIndex = 100;
		checkBox_0.Text = Class439.smethod_0(-435340321);
		checkBox_0.UseVisualStyleBackColor = true;
		groupBox_1.Controls.Add(checkBox_4);
		groupBox_1.Controls.Add(label_29);
		groupBox_1.Controls.Add(comboBox_4);
		groupBox_1.Controls.Add(label_23);
		groupBox_1.Controls.Add(numericUpDown_6);
		groupBox_1.Controls.Add(label_8);
		groupBox_1.Controls.Add(numericUpDown_7);
		groupBox_1.Controls.Add(label_9);
		groupBox_1.Controls.Add(comboBox_1);
		groupBox_1.Controls.Add(label_10);
		groupBox_1.Controls.Add(numericUpDown_8);
		groupBox_1.Controls.Add(label_11);
		groupBox_1.Controls.Add(numericUpDown_9);
		groupBox_1.Controls.Add(label_12);
		groupBox_1.Controls.Add(numericUpDown_10);
		groupBox_1.Controls.Add(label_13);
		groupBox_1.Controls.Add(numericUpDown_11);
		groupBox_1.Controls.Add(label_14);
		groupBox_1.Controls.Add(checkBox_1);
		groupBox_1.Location = new Point(248, 12);
		groupBox_1.Name = Class439.smethod_0(-435349999);
		groupBox_1.Size = new Size(220, 281);
		groupBox_1.TabIndex = 107;
		groupBox_1.TabStop = false;
		groupBox_1.Text = Class439.smethod_0(-435349023);
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(100, 252);
		checkBox_4.Name = Class439.smethod_0(-435349056);
		checkBox_4.Size = new Size(76, 17);
		checkBox_4.TabIndex = 121;
		checkBox_4.Text = Class439.smethod_0(-435350528);
		checkBox_4.UseVisualStyleBackColor = true;
		label_29.AutoSize = true;
		label_29.Location = new Point(-3, 146);
		label_29.Name = Class439.smethod_0(-435387473);
		label_29.Size = new Size(88, 13);
		label_29.TabIndex = 120;
		label_29.Text = Class439.smethod_0(-435349628);
		comboBox_4.FormattingEnabled = true;
		comboBox_4.Items.AddRange(new object[10]
		{
			Class439.smethod_0(-435357727),
			Class439.smethod_0(-435357917),
			Class439.smethod_0(-435358125),
			Class439.smethod_0(-435385586),
			Class439.smethod_0(-435356985),
			Class439.smethod_0(-435350512),
			Class439.smethod_0(-435349527),
			Class439.smethod_0(-435349530),
			Class439.smethod_0(-435368622),
			Class439.smethod_0(-435349505)
		});
		comboBox_4.Location = new Point(98, 50);
		comboBox_4.Name = Class439.smethod_0(-435349034);
		comboBox_4.Size = new Size(75, 21);
		comboBox_4.TabIndex = 119;
		label_23.AutoSize = true;
		label_23.Location = new Point(51, 53);
		label_23.Name = Class439.smethod_0(-435349057);
		label_23.Size = new Size(44, 13);
		label_23.TabIndex = 118;
		label_23.Text = Class439.smethod_0(-435349588);
		numericUpDown_6.Location = new Point(100, 143);
		numericUpDown_6.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_6.Name = Class439.smethod_0(-435349111);
		numericUpDown_6.Size = new Size(75, 20);
		numericUpDown_6.TabIndex = 115;
		numericUpDown_6.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_8.AutoSize = true;
		label_8.Location = new Point(179, 225);
		label_8.Name = Class439.smethod_0(-435387676);
		label_8.Size = new Size(24, 13);
		label_8.TabIndex = 113;
		label_8.Text = Class439.smethod_0(-435349662);
		numericUpDown_7.Location = new Point(99, 223);
		numericUpDown_7.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_7.Name = Class439.smethod_0(-435349097);
		numericUpDown_7.Size = new Size(74, 20);
		numericUpDown_7.TabIndex = 112;
		label_9.AutoSize = true;
		label_9.Location = new Point(19, 225);
		label_9.Name = Class439.smethod_0(-435387769);
		label_9.Size = new Size(68, 13);
		label_9.TabIndex = 111;
		label_9.Text = Class439.smethod_0(-435349718);
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435349697),
			Class439.smethod_0(-435370554)
		});
		comboBox_1.Location = new Point(99, 195);
		comboBox_1.Name = Class439.smethod_0(-435349122);
		comboBox_1.Size = new Size(75, 21);
		comboBox_1.TabIndex = 110;
		label_10.AutoSize = true;
		label_10.Location = new Point(52, 198);
		label_10.Name = Class439.smethod_0(-435344796);
		label_10.Size = new Size(31, 13);
		label_10.TabIndex = 109;
		label_10.Text = Class439.smethod_0(-435349782);
		numericUpDown_8.Location = new Point(100, 169);
		numericUpDown_8.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_8.Name = Class439.smethod_0(-435349175);
		numericUpDown_8.Size = new Size(75, 20);
		numericUpDown_8.TabIndex = 108;
		numericUpDown_8.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		label_11.AutoSize = true;
		label_11.Location = new Point(26, 172);
		label_11.Name = Class439.smethod_0(-435343935);
		label_11.Size = new Size(64, 13);
		label_11.TabIndex = 107;
		label_11.Text = Class439.smethod_0(-435349795);
		numericUpDown_9.Location = new Point(100, 119);
		numericUpDown_9.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_9.Name = Class439.smethod_0(-435349165);
		numericUpDown_9.Size = new Size(75, 20);
		numericUpDown_9.TabIndex = 106;
		numericUpDown_9.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_12.AutoSize = true;
		label_12.Location = new Point(29, 121);
		label_12.Name = Class439.smethod_0(-435344866);
		label_12.Size = new Size(50, 13);
		label_12.TabIndex = 105;
		label_12.Text = Class439.smethod_0(-435349861);
		numericUpDown_10.Location = new Point(100, 97);
		numericUpDown_10.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_10.Name = Class439.smethod_0(-435349210);
		numericUpDown_10.Size = new Size(75, 20);
		numericUpDown_10.TabIndex = 104;
		numericUpDown_10.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_13.AutoSize = true;
		label_13.Location = new Point(29, 101);
		label_13.Name = Class439.smethod_0(-435349193);
		label_13.Size = new Size(55, 13);
		label_13.TabIndex = 103;
		label_13.Text = Class439.smethod_0(-435349939);
		numericUpDown_11.Location = new Point(100, 77);
		numericUpDown_11.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_11.Name = Class439.smethod_0(-435349248);
		numericUpDown_11.Size = new Size(75, 20);
		numericUpDown_11.TabIndex = 102;
		numericUpDown_11.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		label_14.AutoSize = true;
		label_14.Location = new Point(29, 80);
		label_14.Name = Class439.smethod_0(-435349231);
		label_14.Size = new Size(47, 13);
		label_14.TabIndex = 101;
		label_14.Text = Class439.smethod_0(-435349967);
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(29, 27);
		checkBox_1.Name = Class439.smethod_0(-435349277);
		checkBox_1.Size = new Size(65, 17);
		checkBox_1.TabIndex = 100;
		checkBox_1.Text = Class439.smethod_0(-435340321);
		checkBox_1.UseVisualStyleBackColor = true;
		groupBox_2.Controls.Add(checkBox_5);
		groupBox_2.Controls.Add(label_30);
		groupBox_2.Controls.Add(comboBox_5);
		groupBox_2.Controls.Add(label_24);
		groupBox_2.Controls.Add(numericUpDown_12);
		groupBox_2.Controls.Add(label_15);
		groupBox_2.Controls.Add(numericUpDown_13);
		groupBox_2.Controls.Add(label_16);
		groupBox_2.Controls.Add(comboBox_2);
		groupBox_2.Controls.Add(label_17);
		groupBox_2.Controls.Add(numericUpDown_14);
		groupBox_2.Controls.Add(label_18);
		groupBox_2.Controls.Add(numericUpDown_15);
		groupBox_2.Controls.Add(label_19);
		groupBox_2.Controls.Add(numericUpDown_16);
		groupBox_2.Controls.Add(label_20);
		groupBox_2.Controls.Add(numericUpDown_17);
		groupBox_2.Controls.Add(label_21);
		groupBox_2.Controls.Add(checkBox_2);
		groupBox_2.Location = new Point(486, 12);
		groupBox_2.Name = Class439.smethod_0(-435349264);
		groupBox_2.Size = new Size(220, 281);
		groupBox_2.TabIndex = 108;
		groupBox_2.TabStop = false;
		groupBox_2.Text = Class439.smethod_0(-435349312);
		groupBox_2.Enter += groupBox_2_Enter;
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(100, 252);
		checkBox_5.Name = Class439.smethod_0(-435349341);
		checkBox_5.Size = new Size(76, 17);
		checkBox_5.TabIndex = 123;
		checkBox_5.Text = Class439.smethod_0(-435350528);
		checkBox_5.UseVisualStyleBackColor = true;
		label_30.AutoSize = true;
		label_30.Location = new Point(4, 145);
		label_30.Name = Class439.smethod_0(-435349327);
		label_30.Size = new Size(88, 13);
		label_30.TabIndex = 122;
		label_30.Text = Class439.smethod_0(-435349628);
		comboBox_5.FormattingEnabled = true;
		comboBox_5.Items.AddRange(new object[10]
		{
			Class439.smethod_0(-435357727),
			Class439.smethod_0(-435357917),
			Class439.smethod_0(-435358125),
			Class439.smethod_0(-435385586),
			Class439.smethod_0(-435356985),
			Class439.smethod_0(-435350512),
			Class439.smethod_0(-435349527),
			Class439.smethod_0(-435349530),
			Class439.smethod_0(-435368622),
			Class439.smethod_0(-435349505)
		});
		comboBox_5.Location = new Point(100, 45);
		comboBox_5.Name = Class439.smethod_0(-435349373);
		comboBox_5.Size = new Size(75, 21);
		comboBox_5.TabIndex = 121;
		label_24.AutoSize = true;
		label_24.Location = new Point(53, 48);
		label_24.Name = Class439.smethod_0(-435349400);
		label_24.Size = new Size(44, 13);
		label_24.TabIndex = 120;
		label_24.Text = Class439.smethod_0(-435349588);
		numericUpDown_12.Location = new Point(100, 143);
		numericUpDown_12.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_12.Name = Class439.smethod_0(-435349382);
		numericUpDown_12.Size = new Size(75, 20);
		numericUpDown_12.TabIndex = 115;
		numericUpDown_12.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_15.AutoSize = true;
		label_15.Location = new Point(179, 225);
		label_15.Name = Class439.smethod_0(-435349440);
		label_15.Size = new Size(24, 13);
		label_15.TabIndex = 113;
		label_15.Text = Class439.smethod_0(-435349662);
		numericUpDown_13.Location = new Point(99, 223);
		numericUpDown_13.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_13.Name = Class439.smethod_0(-435349422);
		numericUpDown_13.Size = new Size(74, 20);
		numericUpDown_13.TabIndex = 112;
		label_16.AutoSize = true;
		label_16.Location = new Point(19, 225);
		label_16.Name = Class439.smethod_0(-435349467);
		label_16.Size = new Size(68, 13);
		label_16.TabIndex = 111;
		label_16.Text = Class439.smethod_0(-435349718);
		comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_2.FormattingEnabled = true;
		comboBox_2.Items.AddRange(new object[2]
		{
			Class439.smethod_0(-435349697),
			Class439.smethod_0(-435370554)
		});
		comboBox_2.Location = new Point(99, 195);
		comboBox_2.Name = Class439.smethod_0(-435349449);
		comboBox_2.Size = new Size(75, 21);
		comboBox_2.TabIndex = 110;
		label_17.AutoSize = true;
		label_17.Location = new Point(52, 198);
		label_17.Name = Class439.smethod_0(-435349498);
		label_17.Size = new Size(31, 13);
		label_17.TabIndex = 109;
		label_17.Text = Class439.smethod_0(-435349782);
		numericUpDown_14.Location = new Point(100, 169);
		numericUpDown_14.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_14.Name = Class439.smethod_0(-435349488);
		numericUpDown_14.Size = new Size(75, 20);
		numericUpDown_14.TabIndex = 108;
		numericUpDown_14.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		label_18.AutoSize = true;
		label_18.Location = new Point(26, 172);
		label_18.Name = Class439.smethod_0(-435348486);
		label_18.Size = new Size(64, 13);
		label_18.TabIndex = 107;
		label_18.Text = Class439.smethod_0(-435349795);
		numericUpDown_15.Location = new Point(100, 119);
		numericUpDown_15.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_15.Name = Class439.smethod_0(-435348492);
		numericUpDown_15.Size = new Size(75, 20);
		numericUpDown_15.TabIndex = 106;
		numericUpDown_15.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_19.AutoSize = true;
		label_19.Location = new Point(29, 121);
		label_19.Name = Class439.smethod_0(-435348517);
		label_19.Size = new Size(50, 13);
		label_19.TabIndex = 105;
		label_19.Text = Class439.smethod_0(-435349861);
		numericUpDown_16.Location = new Point(100, 97);
		numericUpDown_16.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_16.Name = Class439.smethod_0(-435348523);
		numericUpDown_16.Size = new Size(75, 20);
		numericUpDown_16.TabIndex = 104;
		numericUpDown_16.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label_20.AutoSize = true;
		label_20.Location = new Point(29, 101);
		label_20.Name = Class439.smethod_0(-435348550);
		label_20.Size = new Size(55, 13);
		label_20.TabIndex = 103;
		label_20.Text = Class439.smethod_0(-435349939);
		numericUpDown_17.Location = new Point(100, 77);
		numericUpDown_17.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		numericUpDown_17.Name = Class439.smethod_0(-435348556);
		numericUpDown_17.Size = new Size(75, 20);
		numericUpDown_17.TabIndex = 102;
		numericUpDown_17.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		label_21.AutoSize = true;
		label_21.Location = new Point(29, 80);
		label_21.Name = Class439.smethod_0(-435348603);
		label_21.Size = new Size(47, 13);
		label_21.TabIndex = 101;
		label_21.Text = Class439.smethod_0(-435349967);
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(29, 27);
		checkBox_2.Name = Class439.smethod_0(-435348585);
		checkBox_2.Size = new Size(65, 17);
		checkBox_2.TabIndex = 100;
		checkBox_2.Text = Class439.smethod_0(-435340321);
		checkBox_2.UseVisualStyleBackColor = true;
		numericUpDown_18.DecimalPlaces = 2;
		numericUpDown_18.Location = new Point(222, 325);
		numericUpDown_18.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_18.Name = Class439.smethod_0(-435348636);
		numericUpDown_18.Size = new Size(74, 20);
		numericUpDown_18.TabIndex = 116;
		numericUpDown_18.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_25.AutoSize = true;
		label_25.Location = new Point(162, 325);
		label_25.Name = Class439.smethod_0(-435348619);
		label_25.Size = new Size(54, 13);
		label_25.TabIndex = 115;
		label_25.Text = Class439.smethod_0(-435348665);
		numericUpDown_19.DecimalPlaces = 2;
		numericUpDown_19.Location = new Point(222, 299);
		numericUpDown_19.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_19.Name = Class439.smethod_0(-435348652);
		numericUpDown_19.Size = new Size(74, 20);
		numericUpDown_19.TabIndex = 114;
		numericUpDown_19.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_26.AutoSize = true;
		label_26.Location = new Point(164, 305);
		label_26.Name = Class439.smethod_0(-435348700);
		label_26.Size = new Size(47, 13);
		label_26.TabIndex = 113;
		label_26.Text = Class439.smethod_0(-435348682);
		numericUpDown_20.DecimalPlaces = 2;
		numericUpDown_20.Location = new Point(71, 325);
		numericUpDown_20.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_20.Name = Class439.smethod_0(-435348730);
		numericUpDown_20.Size = new Size(74, 20);
		numericUpDown_20.TabIndex = 112;
		numericUpDown_20.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_27.AutoSize = true;
		label_27.Location = new Point(11, 325);
		label_27.Name = Class439.smethod_0(-435348714);
		label_27.Size = new Size(54, 13);
		label_27.TabIndex = 111;
		label_27.Text = Class439.smethod_0(-435348761);
		numericUpDown_21.DecimalPlaces = 2;
		numericUpDown_21.Location = new Point(71, 299);
		numericUpDown_21.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		numericUpDown_21.Name = Class439.smethod_0(-435348748);
		numericUpDown_21.Size = new Size(74, 20);
		numericUpDown_21.TabIndex = 110;
		numericUpDown_21.Value = new decimal(new int[4] { 1, 0, 0, 131072 });
		label_28.AutoSize = true;
		label_28.Location = new Point(12, 305);
		label_28.Name = Class439.smethod_0(-435348793);
		label_28.Size = new Size(47, 13);
		label_28.TabIndex = 109;
		label_28.Text = Class439.smethod_0(-435348777);
		button_2.Location = new Point(329, 300);
		button_2.Name = Class439.smethod_0(-435388110);
		button_2.Size = new Size(207, 23);
		button_2.TabIndex = 117;
		button_2.Text = Class439.smethod_0(-435348825);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		button_3.Location = new Point(329, 325);
		button_3.Name = Class439.smethod_0(-435388246);
		button_3.Size = new Size(207, 23);
		button_3.TabIndex = 118;
		button_3.Text = Class439.smethod_0(-435348850);
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(715, 353);
		base.Controls.Add(button_3);
		base.Controls.Add(button_2);
		base.Controls.Add(numericUpDown_18);
		base.Controls.Add(label_25);
		base.Controls.Add(numericUpDown_19);
		base.Controls.Add(label_26);
		base.Controls.Add(numericUpDown_20);
		base.Controls.Add(label_27);
		base.Controls.Add(numericUpDown_21);
		base.Controls.Add(label_28);
		base.Controls.Add(groupBox_2);
		base.Controls.Add(groupBox_1);
		base.Controls.Add(groupBox_0);
		base.Controls.Add(button_0);
		base.Controls.Add(button_1);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Name = Class439.smethod_0(-435348841);
		base.ShowIcon = false;
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435348868);
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		((ISupportInitialize)numericUpDown_0).EndInit();
		((ISupportInitialize)numericUpDown_1).EndInit();
		((ISupportInitialize)numericUpDown_2).EndInit();
		((ISupportInitialize)numericUpDown_3).EndInit();
		((ISupportInitialize)numericUpDown_4).EndInit();
		((ISupportInitialize)numericUpDown_5).EndInit();
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		((ISupportInitialize)numericUpDown_6).EndInit();
		((ISupportInitialize)numericUpDown_7).EndInit();
		((ISupportInitialize)numericUpDown_8).EndInit();
		((ISupportInitialize)numericUpDown_9).EndInit();
		((ISupportInitialize)numericUpDown_10).EndInit();
		((ISupportInitialize)numericUpDown_11).EndInit();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		((ISupportInitialize)numericUpDown_12).EndInit();
		((ISupportInitialize)numericUpDown_13).EndInit();
		((ISupportInitialize)numericUpDown_14).EndInit();
		((ISupportInitialize)numericUpDown_15).EndInit();
		((ISupportInitialize)numericUpDown_16).EndInit();
		((ISupportInitialize)numericUpDown_17).EndInit();
		((ISupportInitialize)numericUpDown_18).EndInit();
		((ISupportInitialize)numericUpDown_19).EndInit();
		((ISupportInitialize)numericUpDown_20).EndInit();
		((ISupportInitialize)numericUpDown_21).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
