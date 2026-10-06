using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

[DefaultEvent("OnValueChanged")]
public sealed class GControl0 : UserControl
{
	private EventHandler eventHandler_0;

	private bool bool_0;

	private bool bool_1;

	private IContainer icontainer_0;

	private TextBox textBox_0;

	public GControl0()
	{
		method_15();
		textBox_0.LostFocus += GControl0_LostFocus;
		base.LostFocus += GControl0_LostFocus;
	}

	public void method_0(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	public void method_1(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	public int method_2()
	{
		string s = textBox_0.Text.Split(Class439.smethod_0(-435406277).ToCharArray())[0];
		int result = 0;
		int.TryParse(s, out result);
		return result;
	}

	public void method_3(int int_0)
	{
		string[] array = textBox_0.Text.Split(Class439.smethod_0(-435406277).ToCharArray());
		string[] array2 = array[2].Split(Class439.smethod_0(-435407579).ToCharArray());
		array[0] = int_0.ToString(Class439.smethod_0(-435281319));
		method_13(array[0], array[1], array2[0], array2[1]);
	}

	public int method_4()
	{
		string s = textBox_0.Text.Split(Class439.smethod_0(-435406277).ToCharArray())[1];
		int result = 0;
		int.TryParse(s, out result);
		return result;
	}

	public void method_5(int int_0)
	{
		string[] array = textBox_0.Text.Split(Class439.smethod_0(-435406277).ToCharArray());
		string[] array2 = array[2].Split(Class439.smethod_0(-435407579).ToCharArray());
		array[1] = int_0.ToString(Class439.smethod_0(-435281319));
		method_13(array[0], array[1], array2[0], array2[1]);
	}

	public int method_6()
	{
		string s = textBox_0.Text.Split(Class439.smethod_0(-435406277).ToCharArray())[2].Split(Class439.smethod_0(-435407579).ToCharArray())[0];
		int result = 0;
		int.TryParse(s, out result);
		return result;
	}

	public void method_7(int int_0)
	{
		string[] array = textBox_0.Text.Split(Class439.smethod_0(-435406277).ToCharArray());
		string[] array2 = array[2].Split(Class439.smethod_0(-435407579).ToCharArray());
		array2[0] = int_0.ToString(Class439.smethod_0(-435281319));
		method_13(array[0], array[1], array2[0], array2[1]);
	}

	public int method_8()
	{
		string s = textBox_0.Text.Split(Class439.smethod_0(-435406277).ToCharArray())[2].Split(Class439.smethod_0(-435407579).ToCharArray())[1];
		int result = 0;
		int.TryParse(s, out result);
		return result;
	}

	public void method_9(int int_0)
	{
		string[] array = textBox_0.Text.Split(Class439.smethod_0(-435406277).ToCharArray());
		string[] array2 = array[2].Split(Class439.smethod_0(-435407579).ToCharArray());
		array2[1] = int_0.ToString(Class439.smethod_0(-435281322));
		method_13(array[0], array[1], array2[0], array2[1]);
	}

	public TimeSpan method_10()
	{
		return new TimeSpan(0, method_2(), method_4(), method_6(), method_8());
	}

	public void method_11(TimeSpan timeSpan_0)
	{
		method_3(timeSpan_0.Hours);
		method_5(timeSpan_0.Minutes);
		method_7(timeSpan_0.Seconds);
		method_9(timeSpan_0.Milliseconds);
	}

	private void GControl0_LostFocus(object sender, EventArgs e)
	{
		try
		{
			method_12();
		}
		catch
		{
		}
	}

	private void method_12()
	{
		string[] array = textBox_0.Text.Trim().Split(Class439.smethod_0(-435406277).ToCharArray());
		int result = 0;
		if (!int.TryParse(array[0], out result))
		{
			result = 0;
		}
		if (result >= 24)
		{
			result = 0;
		}
		int result2 = 0;
		if (!int.TryParse(array[1], out result2))
		{
			result2 = 0;
		}
		if (result2 >= 60)
		{
			result2 = 0;
		}
		string[] array2 = array[2].Split(Class439.smethod_0(-435407579).ToCharArray());
		int result3 = 0;
		if (!int.TryParse(array2[0], out result3))
		{
			result3 = 0;
		}
		if (result3 >= 60)
		{
			result3 = 0;
		}
		int result4 = 0;
		if (!int.TryParse(array2[1], out result4))
		{
			result4 = 0;
		}
		if (result4 >= 1000)
		{
			result4 = 0;
		}
		method_13(result.ToString(Class439.smethod_0(-435281319)), result2.ToString(Class439.smethod_0(-435281319)), result3.ToString(Class439.smethod_0(-435281319)), result4.ToString(Class439.smethod_0(-435281322)));
		if (eventHandler_0 != null)
		{
			eventHandler_0(null, new EventArgs());
		}
	}

	private void method_13(string string_0, string string_1, string string_2, string string_3)
	{
		int selectionStart = textBox_0.SelectionStart;
		textBox_0.Text = string_0 + Class439.smethod_0(-435406277) + string_1 + Class439.smethod_0(-435406277) + string_2 + Class439.smethod_0(-435407579) + string_3;
		selectionStart = ((selectionStart > textBox_0.Text.Length) ? textBox_0.Text.Length : selectionStart);
		method_14(selectionStart);
		if (!bool_0)
		{
			bool_0 = true;
			method_12();
			bool_0 = false;
		}
	}

	private void textBox_0_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Up)
		{
			string[] array = textBox_0.Text.Split(Class439.smethod_0(-435406277).ToCharArray());
			string[] array2 = array[2].Split(Class439.smethod_0(-435407579).ToCharArray());
			if (textBox_0.SelectionStart <= 2)
			{
				int result = 0;
				if (int.TryParse(array[0], out result))
				{
					result++;
					if (result >= 100)
					{
						result = 0;
					}
					array[0] = result.ToString(Class439.smethod_0(-435281319));
				}
			}
			else if (textBox_0.SelectionStart <= 5)
			{
				int result2 = 0;
				if (int.TryParse(array[1], out result2))
				{
					result2++;
					if (result2 >= 60)
					{
						result2 = 0;
					}
					array[1] = result2.ToString(Class439.smethod_0(-435281319));
				}
			}
			else if (textBox_0.SelectionStart <= 8)
			{
				int result3 = 0;
				if (int.TryParse(array2[0], out result3))
				{
					result3++;
					if (result3 >= 60)
					{
						result3 = 0;
					}
					array2[0] = result3.ToString(Class439.smethod_0(-435281319));
				}
			}
			else
			{
				int result4 = 0;
				if (int.TryParse(array2[1], out result4))
				{
					result4++;
					if (result4 >= 1000)
					{
						result4 = 0;
					}
					array2[1] = result4.ToString(Class439.smethod_0(-435281322));
				}
			}
			method_13(array[0], array[1], array2[0], array2[1]);
			method_12();
			e.Handled = true;
		}
		else if (e.KeyCode == Keys.Down)
		{
			string[] array3 = textBox_0.Text.Split(Class439.smethod_0(-435406277).ToCharArray());
			string[] array4 = array3[2].Split(Class439.smethod_0(-435407579).ToCharArray());
			if (textBox_0.SelectionStart <= 2)
			{
				int result5 = 0;
				if (int.TryParse(array3[0], out result5))
				{
					result5--;
					if (result5 < 0)
					{
						result5 = 23;
					}
					array3[0] = result5.ToString(Class439.smethod_0(-435281319));
				}
			}
			else if (textBox_0.SelectionStart <= 5)
			{
				int result6 = 0;
				if (int.TryParse(array3[1], out result6))
				{
					result6--;
					if (result6 < 0)
					{
						result6 = 59;
					}
					array3[1] = result6.ToString(Class439.smethod_0(-435281319));
				}
			}
			else if (textBox_0.SelectionStart <= 8)
			{
				int result7 = 0;
				if (int.TryParse(array4[0], out result7))
				{
					result7--;
					if (result7 < 0)
					{
						result7 = 59;
					}
					array4[0] = result7.ToString(Class439.smethod_0(-435281319));
				}
			}
			else
			{
				int result8 = 0;
				if (int.TryParse(array4[1], out result8))
				{
					result8--;
					if (result8 < 0)
					{
						result8 = 999;
					}
					array4[1] = result8.ToString(Class439.smethod_0(-435281322));
				}
			}
			method_13(array3[0], array3[1], array4[0], array4[1]);
			method_12();
			e.Handled = true;
		}
		else if (e.KeyCode == Keys.Return)
		{
			method_12();
			e.Handled = true;
		}
		else if (e.KeyCode == Keys.Left)
		{
			method_12();
			if (textBox_0.SelectionStart <= 2)
			{
				textBox_0.Select(9, 3);
			}
			else if (textBox_0.SelectionStart <= 5)
			{
				textBox_0.Select(0, 2);
			}
			else if (textBox_0.SelectionStart <= 8)
			{
				textBox_0.Select(3, 2);
			}
			else
			{
				textBox_0.Select(6, 2);
			}
			e.Handled = true;
		}
		else if (e.KeyCode == Keys.Right)
		{
			method_12();
			if (textBox_0.SelectionStart <= 2)
			{
				textBox_0.Select(3, 2);
			}
			else if (textBox_0.SelectionStart <= 5)
			{
				textBox_0.Select(6, 2);
			}
			else if (textBox_0.SelectionStart <= 8)
			{
				textBox_0.Select(9, 3);
			}
			else
			{
				textBox_0.Select(0, 2);
			}
			e.Handled = true;
		}
		else if ((e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9) && (e.KeyCode < Keys.NumPad0 || e.KeyCode > Keys.NumPad9))
		{
			bool_1 = true;
			e.Handled = true;
		}
	}

	private void method_14(int int_0)
	{
		if (int_0 <= 2)
		{
			textBox_0.Select(0, 2);
		}
		else if (int_0 <= 5)
		{
			textBox_0.Select(3, 2);
		}
		else if (int_0 <= 8)
		{
			textBox_0.Select(6, 2);
		}
		else
		{
			textBox_0.Select(9, 3);
		}
	}

	private void textBox_0_Click(object sender, EventArgs e)
	{
		method_12();
	}

	private void textBox_0_TextChanged(object sender, EventArgs e)
	{
		if (bool_1)
		{
			bool_1 = false;
			method_12();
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

	private void method_15()
	{
		textBox_0 = new TextBox();
		SuspendLayout();
		textBox_0.Location = new Point(0, 0);
		textBox_0.Name = Class439.smethod_0(-435281361);
		textBox_0.Size = new Size(75, 20);
		textBox_0.TabIndex = 0;
		textBox_0.Text = Class439.smethod_0(-435281348);
		textBox_0.Click += textBox_0_Click;
		textBox_0.TextChanged += textBox_0_TextChanged;
		textBox_0.KeyDown += textBox_0_KeyDown;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.Controls.Add(textBox_0);
		base.Name = Class439.smethod_0(-435281405);
		base.Size = new Size(75, 20);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
