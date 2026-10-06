using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

public sealed class GForm50 : Form
{
	public string string_0 = string.Empty;

	private IContainer icontainer_0;

	public ListBox listBox_0;

	public GForm50(string string_1)
	{
		method_0();
		if (!Directory.Exists(string_1))
		{
			return;
		}
		foreach (string item in Directory.EnumerateFiles(string_1, Class439.smethod_0(-435406040), SearchOption.AllDirectories).Select(Path.GetFileName))
		{
			listBox_0.Items.Add(item);
		}
	}

	private void listBox_0_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		if (listBox_0.SelectedIndex < 0)
		{
			MessageBox.Show(Class439.smethod_0(-435281904));
			return;
		}
		string_0 = listBox_0.SelectedItem.ToString();
		base.DialogResult = DialogResult.OK;
	}

	private void GForm50_Load(object sender, EventArgs e)
	{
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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm50));
		listBox_0 = new ListBox();
		SuspendLayout();
		listBox_0.Dock = DockStyle.Fill;
		listBox_0.FormattingEnabled = true;
		listBox_0.Location = new Point(0, 0);
		listBox_0.Name = Class439.smethod_0(-435280912);
		listBox_0.Size = new Size(284, 262);
		listBox_0.TabIndex = 0;
		listBox_0.MouseDoubleClick += listBox_0_MouseDoubleClick;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(284, 262);
		base.Controls.Add(listBox_0);
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435280954);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435280977);
		base.Load += GForm50_Load;
		ResumeLayout(performLayout: false);
	}
}
