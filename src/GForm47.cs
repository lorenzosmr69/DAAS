using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

public sealed class GForm47 : Form
{
	public GClass81 gclass81_0;

	private string string_0 = string.Empty;

	private GClass32 gclass32_0;

	private bool bool_0;

	private IContainer icontainer_0;

	private Label label_0;

	private Label label_1;

	private Button button_0;

	private GroupBox groupBox_0;

	private CheckBox checkBox_0;

	private GroupBox groupBox_1;

	private Button button_1;

	private Button button_2;

	private Label label_2;

	private TextBox textBox_0;

	private TextBox textBox_1;

	private CheckBox checkBox_1;

	private GroupBox groupBox_2;

	private CheckBox checkBox_2;

	private CheckBox checkBox_3;

	private CheckBox checkBox_4;

	private CheckBox checkBox_5;

	private CheckBox checkBox_6;

	public GForm47(GClass81 gclass81_1, string string_1, GClass32 gclass32_1)
	{
		gclass81_0 = gclass81_1;
		string_0 = string_1;
		gclass32_0 = gclass32_1;
		method_2();
		method_0();
	}

	private void method_0()
	{
		label_1.ForeColor = ((gclass32_0.long_0 > 0L) ? Color.Green : Color.Red);
		label_1.Text = gclass32_0.long_0.ToString();
		textBox_0.Text = gclass32_0.string_0;
		checkBox_0.Checked = gclass32_0.bool_3;
		checkBox_1.Checked = gclass32_0.bool_4;
		checkBox_4.Checked = gclass32_0.bool_0;
		checkBox_3.Checked = gclass32_0.bool_1;
		checkBox_6.Checked = gclass32_0.bool_2;
		checkBox_2.Checked = gclass32_0.bool_5;
		checkBox_5.Checked = gclass32_0.bool_6;
		textBox_1.Text = Class439.smethod_0(-435299894) + string_0 + Class439.smethod_0(-435299910);
	}

	private void method_1()
	{
		gclass32_0.long_0 = long.Parse(label_1.Text);
		gclass32_0.string_0 = textBox_0.Text;
		gclass32_0.bool_3 = checkBox_0.Checked;
		gclass32_0.bool_4 = checkBox_1.Checked;
		gclass32_0.bool_0 = checkBox_4.Checked;
		gclass32_0.bool_1 = checkBox_3.Checked;
		gclass32_0.bool_2 = checkBox_6.Checked;
		gclass32_0.bool_5 = checkBox_2.Checked;
		gclass32_0.bool_6 = checkBox_5.Checked;
	}

	private void button_0_Click(object sender, EventArgs e)
	{
		button_0.Enabled = false;
		try
		{
			if (gclass32_0.string_0 != textBox_0.Text)
			{
				gclass32_0.string_0 = textBox_0.Text;
				try
				{
					if (gclass81_0 == null)
					{
						gclass81_0 = new GClass81(gclass32_0.string_0);
					}
					else
					{
						gclass81_0.string_0 = gclass32_0.string_0;
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
					return;
				}
			}
			new Thread(method_3).Start();
		}
		catch (Exception ex2)
		{
			MessageBox.Show(Class439.smethod_0(-435299984) + ex2.Message);
		}
	}

	public static string smethod_0()
	{
		try
		{
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			foreach (IPAddress iPAddress in addressList)
			{
				if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
				{
					return iPAddress.ToString();
				}
			}
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		method_1();
		base.DialogResult = DialogResult.OK;
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void GForm47_FormClosed(object sender, FormClosedEventArgs e)
	{
		bool_0 = true;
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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm47));
		label_0 = new Label();
		label_1 = new Label();
		button_0 = new Button();
		groupBox_0 = new GroupBox();
		checkBox_1 = new CheckBox();
		checkBox_0 = new CheckBox();
		groupBox_1 = new GroupBox();
		checkBox_3 = new CheckBox();
		checkBox_4 = new CheckBox();
		button_1 = new Button();
		button_2 = new Button();
		label_2 = new Label();
		textBox_0 = new TextBox();
		textBox_1 = new TextBox();
		groupBox_2 = new GroupBox();
		checkBox_5 = new CheckBox();
		checkBox_2 = new CheckBox();
		checkBox_6 = new CheckBox();
		groupBox_0.SuspendLayout();
		groupBox_1.SuspendLayout();
		groupBox_2.SuspendLayout();
		SuspendLayout();
		label_0.AutoSize = true;
		label_0.Location = new Point(12, 45);
		label_0.Name = Class439.smethod_0(-435411506);
		label_0.Size = new Size(90, 13);
		label_0.TabIndex = 0;
		label_0.Text = Class439.smethod_0(-435300063);
		label_1.AutoSize = true;
		label_1.ForeColor = Color.Red;
		label_1.Location = new Point(104, 45);
		label_1.Name = Class439.smethod_0(-435300088);
		label_1.Size = new Size(13, 13);
		label_1.TabIndex = 1;
		label_1.Text = Class439.smethod_0(-435408758);
		button_0.Location = new Point(173, 40);
		button_0.Name = Class439.smethod_0(-435388110);
		button_0.Size = new Size(78, 23);
		button_0.TabIndex = 2;
		button_0.Text = Class439.smethod_0(-435300072);
		button_0.UseVisualStyleBackColor = true;
		button_0.Click += button_0_Click;
		groupBox_0.Controls.Add(checkBox_1);
		groupBox_0.Controls.Add(checkBox_0);
		groupBox_0.Location = new Point(15, 69);
		groupBox_0.Name = Class439.smethod_0(-435346681);
		groupBox_0.Size = new Size(453, 49);
		groupBox_0.TabIndex = 4;
		groupBox_0.TabStop = false;
		groupBox_0.Text = Class439.smethod_0(-435300114);
		checkBox_1.AutoSize = true;
		checkBox_1.Location = new Point(195, 19);
		checkBox_1.Name = Class439.smethod_0(-435300109);
		checkBox_1.Size = new Size(186, 17);
		checkBox_1.TabIndex = 10;
		checkBox_1.Text = Class439.smethod_0(-435300141);
		checkBox_1.UseVisualStyleBackColor = true;
		checkBox_0.AutoSize = true;
		checkBox_0.Location = new Point(17, 19);
		checkBox_0.Name = Class439.smethod_0(-435300213);
		checkBox_0.Size = new Size(173, 17);
		checkBox_0.TabIndex = 0;
		checkBox_0.Text = Class439.smethod_0(-435300204);
		checkBox_0.UseVisualStyleBackColor = true;
		groupBox_1.Controls.Add(checkBox_6);
		groupBox_1.Controls.Add(checkBox_3);
		groupBox_1.Controls.Add(checkBox_4);
		groupBox_1.Location = new Point(15, 172);
		groupBox_1.Name = Class439.smethod_0(-435349999);
		groupBox_1.Size = new Size(453, 50);
		groupBox_1.TabIndex = 5;
		groupBox_1.TabStop = false;
		groupBox_1.Text = Class439.smethod_0(-435300279);
		checkBox_3.AutoSize = true;
		checkBox_3.Location = new Point(158, 19);
		checkBox_3.Name = Class439.smethod_0(-435300270);
		checkBox_3.Size = new Size(146, 17);
		checkBox_3.TabIndex = 4;
		checkBox_3.Text = Class439.smethod_0(-435300301);
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_4.AutoSize = true;
		checkBox_4.Location = new Point(15, 19);
		checkBox_4.Name = Class439.smethod_0(-435300336);
		checkBox_4.Size = new Size(118, 17);
		checkBox_4.TabIndex = 3;
		checkBox_4.Text = Class439.smethod_0(-435299332);
		checkBox_4.UseVisualStyleBackColor = true;
		button_1.Location = new Point(393, 227);
		button_1.Name = Class439.smethod_0(-435388174);
		button_1.Size = new Size(75, 23);
		button_1.TabIndex = 7;
		button_1.Text = Class439.smethod_0(-435380492);
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		button_2.Location = new Point(312, 227);
		button_2.Name = Class439.smethod_0(-435388222);
		button_2.RightToLeft = RightToLeft.No;
		button_2.Size = new Size(75, 23);
		button_2.TabIndex = 6;
		button_2.Text = Class439.smethod_0(-435388194);
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		label_2.AutoSize = true;
		label_2.Location = new Point(18, 12);
		label_2.Name = Class439.smethod_0(-435343935);
		label_2.Size = new Size(54, 13);
		label_2.TabIndex = 8;
		label_2.Text = Class439.smethod_0(-435299367);
		textBox_0.Location = new Point(78, 9);
		textBox_0.Name = Class439.smethod_0(-435299415);
		textBox_0.Size = new Size(378, 20);
		textBox_0.TabIndex = 9;
		textBox_1.BackColor = SystemColors.Control;
		textBox_1.BorderStyle = BorderStyle.None;
		textBox_1.Location = new Point(260, 35);
		textBox_1.Multiline = true;
		textBox_1.Name = Class439.smethod_0(-435299399);
		textBox_1.ReadOnly = true;
		textBox_1.Size = new Size(199, 56);
		textBox_1.TabIndex = 10;
		textBox_1.Text = Class439.smethod_0(-435299448);
		groupBox_2.Controls.Add(checkBox_5);
		groupBox_2.Controls.Add(checkBox_2);
		groupBox_2.Location = new Point(12, 120);
		groupBox_2.Name = Class439.smethod_0(-435349264);
		groupBox_2.Size = new Size(453, 50);
		groupBox_2.TabIndex = 11;
		groupBox_2.TabStop = false;
		groupBox_2.Text = Class439.smethod_0(-435299468);
		checkBox_5.AutoSize = true;
		checkBox_5.Location = new Point(186, 19);
		checkBox_5.Name = Class439.smethod_0(-435299495);
		checkBox_5.Size = new Size(145, 17);
		checkBox_5.TabIndex = 1;
		checkBox_5.Text = Class439.smethod_0(-435299546);
		checkBox_5.UseVisualStyleBackColor = true;
		checkBox_2.AutoSize = true;
		checkBox_2.Location = new Point(17, 21);
		checkBox_2.Name = Class439.smethod_0(-435299577);
		checkBox_2.Size = new Size(142, 17);
		checkBox_2.TabIndex = 0;
		checkBox_2.Text = Class439.smethod_0(-435299604);
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_6.AutoSize = true;
		checkBox_6.Location = new Point(307, 19);
		checkBox_6.Name = Class439.smethod_0(-435299633);
		checkBox_6.Size = new Size(86, 17);
		checkBox_6.TabIndex = 5;
		checkBox_6.Text = Class439.smethod_0(-435371897);
		checkBox_6.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(477, 262);
		base.Controls.Add(groupBox_2);
		base.Controls.Add(textBox_1);
		base.Controls.Add(textBox_0);
		base.Controls.Add(label_2);
		base.Controls.Add(button_1);
		base.Controls.Add(button_2);
		base.Controls.Add(groupBox_1);
		base.Controls.Add(groupBox_0);
		base.Controls.Add(button_0);
		base.Controls.Add(label_1);
		base.Controls.Add(label_0);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435299630);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435299678);
		base.FormClosed += GForm47_FormClosed;
		groupBox_0.ResumeLayout(performLayout: false);
		groupBox_0.PerformLayout();
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	private void method_3()
	{
		string text;
		while (true)
		{
			if (!bool_0 && gclass81_0 != null)
			{
				text = gclass81_0.method_2(string_0);
				if (!(text == Class439.smethod_0(-435409468)))
				{
					if (text != string.Empty)
					{
						break;
					}
					Thread.Sleep(1000);
					continue;
				}
				return;
			}
			return;
		}
		gclass32_0.long_0 = long.Parse(text);
		gclass81_0.method_3(Class439.smethod_0(-435299660) + global::MainForm.smethod_2() + Class439.smethod_0(-435299690) + string_0 + Class439.smethod_0(-435299727) + gclass32_0.long_0, gclass32_0.long_0);
		this.smethod_0(method_4);
	}

	private void method_4()
	{
		try
		{
			label_1.Text = gclass32_0.long_0.ToString();
			label_1.ForeColor = Color.Green;
		}
		catch
		{
		}
	}
}
