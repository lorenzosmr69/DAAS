using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

internal sealed class Class138
{
	[Serializable]
	private sealed class Class139
	{
		public static readonly Class139 class139_0 = new Class139();

		public static Func<KeyValuePair<string, string>, string> func_0;

		internal string method_0(KeyValuePair<string, string> keyValuePair_0)
		{
			KeyValuePair<string, string> keyValuePair = keyValuePair_0;
			return keyValuePair.Key;
		}
	}

	private static char[] char_0 = new char[16]
	{
		'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
		'A', 'B', 'C', 'D', 'E', 'F'
	};

	public static string smethod_0(Dictionary<string, string> dictionary_0, string string_0)
	{
		return smethod_3(smethod_2(dictionary_0) + Class439.smethod_0(-435404506) + string_0);
	}

	public static string smethod_1(Dictionary<string, string> dictionary_0, string string_0)
	{
		string empty = string.Empty;
		try
		{
			return smethod_3(smethod_2(dictionary_0) + string_0);
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static string smethod_2(Dictionary<string, string> dictionary_0)
	{
		List<string> source = new List<string>(dictionary_0.Keys);
		IOrderedEnumerable<KeyValuePair<string, string>> orderedEnumerable = dictionary_0.OrderBy(Class139.class139_0.method_0);
		string text = string.Empty;
		int num = 0;
		foreach (KeyValuePair<string, string> item in orderedEnumerable)
		{
			text = ((num != source.Count() - 1) ? (text + item.Key + Class439.smethod_0(-435389747) + item.Value + Class439.smethod_0(-435406000)) : (text + item.Key + Class439.smethod_0(-435389747) + item.Value));
			num++;
			if (num == source.Count())
			{
				break;
			}
		}
		return text;
	}

	public static string smethod_3(string string_0)
	{
		if (string_0 != null && string_0.Trim().Length != 0)
		{
			byte[] bytes = Encoding.Default.GetBytes(string_0);
			bytes = new MD5CryptoServiceProvider().ComputeHash(bytes);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < bytes.Length; i++)
			{
				stringBuilder.Append(char_0[(bytes[i] & 0xF0) >> 4].ToString() + char_0[bytes[i] & 0xF]);
			}
			return stringBuilder.ToString();
		}
		return string.Empty;
	}
}
