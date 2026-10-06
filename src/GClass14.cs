using System;
using System.Collections;
using System.IO;

public sealed class GClass14
{
	private struct Struct23
	{
		public string string_0;

		public string string_1;
	}

	private Hashtable hashtable_0 = new Hashtable();

	private string string_0;

	public GClass14(string string_1)
	{
		TextReader textReader = null;
		string text = null;
		string text2 = null;
		string[] array = null;
		string_0 = string_1;
		if (File.Exists(string_1))
		{
			try
			{
				textReader = new StreamReader(string_1);
				Struct23 @struct = default(Struct23);
				for (text = textReader.ReadLine(); text != null; text = textReader.ReadLine())
				{
					text = text.Trim();
					if (text != string.Empty)
					{
						if (text.StartsWith(Class439.smethod_0(-435373624)) && text.EndsWith(Class439.smethod_0(-435383326)))
						{
							text2 = text.Substring(1, text.Length - 2);
						}
						else
						{
							array = text.Split(new char[1] { '=' }, 2);
							string value = null;
							if (text2 == null)
							{
								text2 = Class439.smethod_0(-435284444);
							}
							@struct.string_0 = text2;
							@struct.string_1 = array[0];
							if (array.Length > 1)
							{
								value = array[1];
							}
							hashtable_0.Add(@struct, value);
						}
					}
				}
				return;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				textReader?.Close();
			}
		}
		throw new FileNotFoundException(Class439.smethod_0(-435284429) + string_1);
	}

	public string method_0(string string_1, string string_2)
	{
		Struct23 @struct = default(Struct23);
		@struct.string_0 = string_1;
		@struct.string_1 = string_2;
		return (string)hashtable_0[@struct];
	}

	public string[] method_1(string string_1)
	{
		ArrayList arrayList = new ArrayList();
		foreach (Struct23 key in hashtable_0.Keys)
		{
			if (key.string_0 == string_1)
			{
				arrayList.Add(key.string_1);
			}
		}
		return (string[])arrayList.ToArray(typeof(string));
	}

	public void method_2(string string_1, string string_2, string string_3)
	{
		Struct23 @struct = default(Struct23);
		@struct.string_0 = string_1;
		@struct.string_1 = string_2;
		if (hashtable_0.ContainsKey(@struct))
		{
			hashtable_0.Remove(@struct);
		}
		hashtable_0.Add(@struct, string_3);
	}

	public void method_3(string string_1, string string_2)
	{
		method_2(string_1, string_2, null);
	}

	public void method_4(string string_1, string string_2)
	{
		Struct23 @struct = default(Struct23);
		@struct.string_0 = string_1;
		@struct.string_1 = string_2;
		if (hashtable_0.ContainsKey(@struct))
		{
			hashtable_0.Remove(@struct);
		}
	}

	public void method_5(string string_1)
	{
		ArrayList arrayList = new ArrayList();
		string empty = string.Empty;
		string text = string.Empty;
		foreach (Struct23 key in hashtable_0.Keys)
		{
			if (!arrayList.Contains(key.string_0))
			{
				arrayList.Add(key.string_0);
			}
		}
		foreach (string item in arrayList)
		{
			text = text + Class439.smethod_0(-435373624) + item + Class439.smethod_0(-435284453);
			foreach (Struct23 key2 in hashtable_0.Keys)
			{
				if (key2.string_0 == item)
				{
					empty = (string)hashtable_0[key2];
					if (empty != null)
					{
						empty = Class439.smethod_0(-435389747) + empty;
					}
					text = text + key2.string_1 + empty + Class439.smethod_0(-435405166);
				}
			}
			text += Class439.smethod_0(-435405166);
		}
		try
		{
			StreamWriter streamWriter = new StreamWriter(string_1);
			streamWriter.Write(text);
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void method_6()
	{
		method_5(string_0);
	}
}
