using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FXCommonObjects;

public class FXSymbolList : List<GClass47>
{
	[Serializable]
	private sealed class Class701
	{
		public static readonly Class701 class701_0 = new Class701();

		public static Comparison<GClass47> comparison_0;

		public static Comparison<GClass47> comparison_1;

		internal int method_0(GClass47 gclass47_0, GClass47 gclass47_1)
		{
			return gclass47_0.Name.CompareTo(gclass47_1.Name);
		}

		internal int method_1(GClass47 gclass47_0, GClass47 gclass47_1)
		{
			return gclass47_0.UnicId.CompareTo(gclass47_1.UnicId);
		}
	}

	public void SaveSymbolsListToFile(string filename)
	{
		string text = string.Empty;
		if (filename == string.Empty)
		{
			return;
		}
		for (int i = 0; i < base.Count; i++)
		{
			text = text + i + Class439.smethod_0(-435414108) + base[i].Name + Class439.smethod_0(-435306090) + base[i].NumDigits + Class439.smethod_0(-435405166);
		}
		try
		{
			File.WriteAllText(filename, text, Encoding.Unicode);
		}
		catch (Exception ex)
		{
			MessageBox.Show(Class439.smethod_0(-435306132) + ex.Message);
		}
	}

	public void LoadSymbolsListFromFile(string Filename, bool sort = true)
	{
		Encoding encoding = GClass25.smethod_0(Filename);
		Clear();
		string[] array = File.ReadAllLines(Filename, encoding);
		foreach (string text in array)
		{
			if (text.IndexOf(';') == -1 && !(text.Trim() == string.Empty))
			{
				string[] array2 = text.Split(',');
				try
				{
					Add(new GClass47(int.Parse(array2[0].Trim()), array2[1].Trim(), double.Parse(array2[2].Trim()), int.Parse(array2[3].Trim())));
				}
				catch (Exception)
				{
				}
			}
		}
		if (sort)
		{
			SortAsc();
		}
	}

	public void LoadSymbolsListFromScreen(RichTextBox textBox)
	{
		Clear();
		for (int i = 0; i < textBox.Lines.Length; i++)
		{
			if (textBox.Lines[i].IndexOf(';') == -1)
			{
				string[] array = textBox.Lines[i].Split(',');
				try
				{
					Add(new GClass47(int.Parse(array[0].Trim()), array[1].Trim(), double.Parse(array[2].Trim()), int.Parse(array[3].Trim())));
				}
				catch (Exception)
				{
				}
			}
		}
	}

	public void SortAsc()
	{
		Sort(Class701.class701_0.method_0);
	}

	public void LoadSymbolsListFromScreen(DataGridView gridView)
	{
		Clear();
		for (int i = 0; i < gridView.RowCount; i++)
		{
			if (gridView.Rows[i].Cells[0] is DataGridViewCheckBoxCell { Value: not null } dataGridViewCheckBoxCell && (bool)dataGridViewCheckBoxCell.Value)
			{
				try
				{
					GClass47 item = new GClass47(int.Parse(gridView.Rows[i].Cells[1].Value.ToString()), gridView.Rows[i].Cells[2].Value.ToString(), 0.0, int.Parse(gridView.Rows[i].Cells[3].Value.ToString()));
					Add(item);
				}
				catch (Exception)
				{
				}
				SortAsc();
			}
		}
	}

	public GClass47 GetSymbolByUnicnum(int Unicnum)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass47 current = enumerator.Current;
				if (current.UnicId == Unicnum)
				{
					return current;
				}
			}
		}
		return null;
	}

	public GClass47 GetSymbolByExchangeID(string ExchangeID)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass47 current = enumerator.Current;
				if (current.string_4 == ExchangeID)
				{
					return current;
				}
			}
		}
		return null;
	}

	public GClass47 GetSymbolByName(string Name, bool partialMatch = false)
	{
		int num = 0;
		while (true)
		{
			if (num < base.Count)
			{
				if (!(base[num].Name == Name))
				{
					if (partialMatch && base[num].Name.Replace(Class439.smethod_0(-435380371), string.Empty).Replace(Class439.smethod_0(-435412735), string.Empty).Replace(Class439.smethod_0(-435407579), string.Empty)
						.Replace(Class439.smethod_0(-435414108), string.Empty)
						.Contains(Name))
					{
						break;
					}
					num++;
					continue;
				}
				return base[num];
			}
			return null;
		}
		return base[num];
	}

	public GClass47 FindFirstSymbol(string Name)
	{
		int num = 0;
		while (true)
		{
			if (num < base.Count)
			{
				if (!(base[num].Name == Name))
				{
					if (base[num].Name.Contains(Name))
					{
						break;
					}
					num++;
					continue;
				}
				return base[num];
			}
			return null;
		}
		return base[num];
	}

	public void SortById()
	{
		Sort(Class701.class701_0.method_1);
	}

	public void LoadSymbolsListFromGrid(DataGridView gridView)
	{
		Clear();
		for (int i = 0; i < gridView.RowCount; i++)
		{
			try
			{
				GClass47 item = new GClass47(int.Parse(gridView.Rows[i].Cells[1].Value.ToString()), gridView.Rows[i].Cells[2].Value.ToString(), 0.0, int.Parse(gridView.Rows[i].Cells[3].Value.ToString()));
				Add(item);
			}
			catch (Exception)
			{
			}
			SortAsc();
		}
	}
}
