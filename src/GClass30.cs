using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

public static class GClass30
{
	public static void smethod_0(this object object_0, bool bool_0)
	{
		foreach (Control control in (object_0 as Control).Controls)
		{
			if (control is WebBrowser)
			{
				control.Enabled = true;
			}
			else
			{
				control.Enabled = bool_0;
			}
		}
	}

	public static bool smethod_1(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			return string_0.IndexOfAny(Path.GetInvalidPathChars()) >= 0;
		}
		return false;
	}

	public static void smethod_2(string string_0, DataGridView dataGridView_0)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_0 + Class439.smethod_0(-435380300) + dataGridView_0.Name);
		for (int i = 0; i < dataGridView_0.ColumnCount; i++)
		{
			registryKey.SetValue(i.ToString(), dataGridView_0.Columns[i].Width.ToString());
		}
	}

	public static void smethod_3(string string_0, DataGridView dataGridView_0)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(string_0 + Class439.smethod_0(-435380300) + dataGridView_0.Name + Class439.smethod_0(-435380346));
		for (int i = 0; i < dataGridView_0.ColumnCount; i++)
		{
			registryKey.SetValue(dataGridView_0.Columns[i].Name, dataGridView_0.Columns[i].Visible.ToString());
		}
	}

	public static void smethod_4(string string_0, DataGridView dataGridView_0)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_0 + Class439.smethod_0(-435380300) + dataGridView_0.Name);
		if (registryKey == null)
		{
			return;
		}
		string[] valueNames = registryKey.GetValueNames();
		for (int i = 0; i < valueNames.Count(); i++)
		{
			try
			{
				dataGridView_0.Columns[int.Parse(valueNames[i])].Width = int.Parse(registryKey.GetValue(valueNames[i], Class439.smethod_0(-435408758)).ToString());
			}
			catch (Exception)
			{
			}
		}
	}

	public static void smethod_5(string string_0, DataGridView dataGridView_0)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_0 + Class439.smethod_0(-435380300) + dataGridView_0.Name + Class439.smethod_0(-435380346));
		if (registryKey == null)
		{
			return;
		}
		string[] valueNames = registryKey.GetValueNames();
		for (int i = 0; i < valueNames.Count(); i++)
		{
			try
			{
				dataGridView_0.Columns[valueNames[i]].Visible = bool.Parse(registryKey.GetValue(valueNames[i], Class439.smethod_0(-435391942)).ToString());
			}
			catch (Exception)
			{
			}
		}
	}

	public static void smethod_6(ToolStripMenuItem toolStripMenuItem_0, DataGridView dataGridView_0)
	{
		for (int i = 0; i < dataGridView_0.ColumnCount; i++)
		{
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(dataGridView_0.Columns[i].HeaderText);
			toolStripMenuItem.Checked = true;
			toolStripMenuItem.CheckState = CheckState.Checked;
			toolStripMenuItem_0.DropDownItems.Add(toolStripMenuItem);
		}
	}

	public static void smethod_7(DataGridView dataGridView_0, string string_0, bool bool_0)
	{
		for (int i = 0; i < dataGridView_0.ColumnCount; i++)
		{
			if (dataGridView_0.Columns[i].HeaderText == string_0)
			{
				dataGridView_0.Columns[i].Visible = bool_0;
			}
		}
	}

	public static void smethod_8(ToolStripMenuItem toolStripMenuItem_0, DataGridView dataGridView_0)
	{
		foreach (ToolStripMenuItem dropDownItem in toolStripMenuItem_0.DropDownItems)
		{
			for (int i = 0; i < dataGridView_0.ColumnCount; i++)
			{
				if (dataGridView_0.Columns[i].HeaderText == dropDownItem.Text)
				{
					dropDownItem.Checked = dataGridView_0.Columns[i].Visible;
				}
			}
		}
	}

	public static void smethod_9(DataGridView dataGridView_0)
	{
		foreach (DataGridViewColumn column in dataGridView_0.Columns)
		{
			column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
		}
	}

	public static void smethod_10(DataGridView dataGridView_0)
	{
		foreach (DataGridViewColumn column in dataGridView_0.Columns)
		{
			column.SortMode = DataGridViewColumnSortMode.NotSortable;
		}
	}

	public static void smethod_11(ListBox listBox_0, List<string> list_0)
	{
		int count = listBox_0.Items.Count;
		int count2 = list_0.Count;
		int num = count2 - count;
		if (num < 0)
		{
			listBox_0.Items.Clear();
			num = count2;
		}
		for (int num2 = num - 1; num2 >= 0; num2--)
		{
			try
			{
				if (list_0[num2] != null)
				{
					listBox_0.Items.Insert(0, list_0[num2]);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	public static void smethod_12(string string_0, List<string> list_0, string string_1, bool bool_0)
	{
		try
		{
			if (list_0.Count != 0)
			{
				Directory.CreateDirectory(Class439.smethod_0(-435380335) + string_0);
				string path = Class439.smethod_0(-435380335) + string_0 + Class439.smethod_0(-435380371) + DateTime.Now.ToString(Class439.smethod_0(-435380379)) + Class439.smethod_0(-435380404);
				if (string_1 != string.Empty)
				{
					path = Class439.smethod_0(-435380335) + string_0 + Class439.smethod_0(-435380371) + string_1;
				}
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < list_0.Count; i++)
				{
					stringBuilder.Append(list_0[i]);
					stringBuilder.AppendLine();
				}
				File.WriteAllText(path, stringBuilder.ToString(), Encoding.ASCII);
				if (bool_0)
				{
					list_0.Clear();
				}
				stringBuilder.Clear();
			}
		}
		catch (Exception)
		{
		}
	}

	public static void smethod_13(string string_0, List<string> list_0, string string_1)
	{
		try
		{
			string path = Class439.smethod_0(-435380335) + string_0 + Class439.smethod_0(-435380371) + string_1;
			if (File.Exists(path))
			{
				string[] collection = File.ReadAllLines(path);
				list_0.AddRange(collection);
			}
		}
		catch (Exception)
		{
		}
	}

	public static void smethod_14(string string_0, string string_1)
	{
		try
		{
			Process process = new Process();
			try
			{
				process.StartInfo.FileName = Class439.smethod_0(-435380389);
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.RedirectStandardError = true;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.Arguments = Class439.smethod_0(-435380395) + string_0 + Class439.smethod_0(-435380444) + string_1 + Class439.smethod_0(-435380430);
				process.Start();
				process.StandardOutput.ReadToEnd();
				process.StandardError.ReadToEnd();
				process.WaitForExit();
			}
			finally
			{
				((IDisposable)process).Dispose();
			}
		}
		catch (Exception)
		{
		}
	}

	public static string smethod_15(string string_0)
	{
		Ping ping = new Ping();
		PingOptions pingOptions = new PingOptions();
		pingOptions.DontFragment = true;
		string s = Class439.smethod_0(-435380471);
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		int timeout = 2000;
		try
		{
			PingReply pingReply = ping.Send(string_0, timeout, bytes, pingOptions);
			if (pingReply.Status == IPStatus.Success)
			{
				return pingReply.RoundtripTime + Class439.smethod_0(-435380512);
			}
			return Class439.smethod_0(-435380482);
		}
		catch (Exception)
		{
			return Class439.smethod_0(-435380482);
		}
	}

	public static DialogResult smethod_16(string string_0, string string_1, ref string string_2)
	{
		Form form = new Form();
		Label label = new Label();
		TextBox textBox = new TextBox();
		Button button = new Button();
		Button button2 = new Button();
		form.Text = string_0;
		label.Text = string_1;
		textBox.Text = string_2;
		button.Text = Class439.smethod_0(-435391000);
		button2.Text = Class439.smethod_0(-435380492);
		button.DialogResult = DialogResult.OK;
		button2.DialogResult = DialogResult.Cancel;
		label.SetBounds(9, 20, 372, 13);
		textBox.SetBounds(12, 36, 372, 20);
		button.SetBounds(228, 72, 75, 23);
		button2.SetBounds(309, 72, 75, 23);
		label.AutoSize = true;
		textBox.Anchor |= AnchorStyles.Right;
		button.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		form.ClientSize = new Size(396, 107);
		form.Controls.AddRange(new Control[4] { label, textBox, button, button2 });
		form.ClientSize = new Size(Math.Max(300, label.Right + 10), form.ClientSize.Height);
		form.FormBorderStyle = FormBorderStyle.FixedDialog;
		form.StartPosition = FormStartPosition.CenterScreen;
		form.MinimizeBox = false;
		form.MaximizeBox = false;
		form.AcceptButton = button;
		form.CancelButton = button2;
		DialogResult result = form.ShowDialog();
		string_2 = textBox.Text;
		return result;
	}
}
