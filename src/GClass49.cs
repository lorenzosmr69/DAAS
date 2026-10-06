using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using CryptoWebSocketAPI;
using DAAS.Strategies;

public sealed class GClass49
{
	private sealed class Class378
	{
		public string string_0;

		public string string_1;

		internal string method_0(Match match_0)
		{
			string text = match_0.ToString();
			if (text == Class439.smethod_0(-435392323))
			{
				return string_0.ToLower();
			}
			if (text == Class439.smethod_0(-435311398))
			{
				return string_1.ToLower();
			}
			if (text == Class439.smethod_0(-435374718))
			{
				return string_0.ToUpper();
			}
			if (text == Class439.smethod_0(-435311406))
			{
				return string_1.ToUpper();
			}
			return text.ToString();
		}
	}

	private sealed class Class379
	{
		public string string_0;

		public string string_1;

		internal string method_0(Match match_0)
		{
			string text = match_0.ToString();
			if (text == Class439.smethod_0(-435392323))
			{
				return string_0.ToLower();
			}
			if (text == Class439.smethod_0(-435311398))
			{
				return string_1.ToLower();
			}
			if (text == Class439.smethod_0(-435374718))
			{
				return string_0.ToUpper();
			}
			if (text == Class439.smethod_0(-435311406))
			{
				return string_1.ToUpper();
			}
			return text.ToString();
		}
	}

	private sealed class Class380
	{
		public string string_0;

		public string string_1;

		public string string_2;

		internal string method_0(Match match_0)
		{
			string text = match_0.ToString();
			if (text == Class439.smethod_0(-435392323) && string_0.Contains(Class439.smethod_0(-435311398)))
			{
				return string_1.ToLower();
			}
			if (text == Class439.smethod_0(-435311398) && string_0.Contains(Class439.smethod_0(-435392323)))
			{
				return string_2.ToLower();
			}
			if (text == Class439.smethod_0(-435374718) && string_0.Contains(Class439.smethod_0(-435311406)))
			{
				return string_1.ToUpper();
			}
			if (text == Class439.smethod_0(-435311406) && string_0.Contains(Class439.smethod_0(-435374718)))
			{
				return string_2.ToUpper();
			}
			return text.ToString();
		}
	}

	public static string smethod_0(string string_0, string string_1, string string_2)
	{
		Class379 @class = new Class379();
		@class.string_0 = string_0;
		@class.string_1 = string_1;
		return Regex.Replace(string_2, Class439.smethod_0(-435311437), @class.method_0);
	}

	public static string smethod_1(string string_0, string string_1)
	{
		Class378 @class = new Class378();
		string[] array = string_0.Split('/');
		@class.string_0 = array[0];
		@class.string_1 = array[1];
		return Regex.Replace(string_1, Class439.smethod_0(-435311437), @class.method_0);
	}

	public static string smethod_2(string string_0, string string_1, string string_2)
	{
		Class380 @class = new Class380();
		@class.string_0 = string_1;
		string[] array = string_0.Split('/');
		@class.string_1 = array[0];
		@class.string_2 = array[1];
		@class.string_1 = smethod_3(@class.string_1, string_2, @class.string_1);
		@class.string_2 = smethod_3(@class.string_2, string_2, @class.string_2);
		return Regex.Replace(@class.string_0, Class439.smethod_0(-435311437), @class.method_0);
	}

	public static string smethod_3(string string_0, string string_1, string string_2)
	{
		if (string_1 == string.Empty)
		{
			return string_2;
		}
		try
		{
			string[] array = string_1.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('=');
				if (array2[0] == string_0)
				{
					return array2[1];
				}
			}
		}
		catch (Exception)
		{
		}
		return string_2;
	}

	public static void smethod_4(DataGridView dataGridView_0, string string_0, string string_1, int int_0)
	{
		DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
		if (string_1 != string.Empty)
		{
			dataGridViewTextBoxColumn.Name = string_1;
		}
		dataGridViewTextBoxColumn.HeaderText = string_0;
		dataGridViewTextBoxColumn.Width = int_0;
		dataGridView_0.Columns.Add(dataGridViewTextBoxColumn);
	}

	public static DialogResult smethod_5(string string_0, string string_1, ref string string_2)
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

	public static DateTime smethod_6(double double_0)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		long num = (long)(double_0 * 10000000.0);
		return new DateTime(dateTime.Ticks + num, DateTimeKind.Utc);
	}

	public static double smethod_7(DateTime dateTime_0)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		return (double)(dateTime_0.ToUniversalTime() - dateTime).Ticks / 10000000.0;
	}

	public static string smethod_8(CryptoWebSocketExchange cryptoWebSocketExchange_0)
	{
		string result = Class439.smethod_0(-435311354);
		switch (cryptoWebSocketExchange_0)
		{
		case CryptoWebSocketExchange.WS_BINANCE:
		case CryptoWebSocketExchange.WS_BITFINEX:
		case CryptoWebSocketExchange.WS_HITBTC:
			result = Class439.smethod_0(-435311329);
			break;
		case CryptoWebSocketExchange.WS_GDAX:
		case CryptoWebSocketExchange.WS_HUOBI_SWAP:
			result = Class439.smethod_0(-435311390);
			break;
		case CryptoWebSocketExchange.WS_CEX_IO:
			result = Class439.smethod_0(-435311340);
			break;
		case CryptoWebSocketExchange.WS_BITSTAMP:
		case CryptoWebSocketExchange.WS_HUOBI:
			result = Class439.smethod_0(-435311354);
			break;
		}
		return result;
	}

	public static double smethod_9(double double_0, LotOptions lotOptions_0)
	{
		double_0 = Math.Round(lotOptions_0.lotMultiplier * double_0 / lotOptions_0.lotStep) * lotOptions_0.lotStep;
		if (double_0 < lotOptions_0.minLot)
		{
			double_0 = lotOptions_0.minLot;
		}
		if (double_0 > lotOptions_0.maxLot)
		{
			double_0 = lotOptions_0.maxLot;
		}
		return double_0;
	}
}
