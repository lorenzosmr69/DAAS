using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using RegistryUtilities;

namespace DAAS.Strategies.MultiHedge;

public class SessionMapping : RegistrySaver
{
	private sealed class Class648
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

	private string string_0 = string.Empty;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private string string_3 = string.Empty;

	private double double_0 = 1.0;

	private double double_1;

	private double double_2;

	public List<string> MappingList = new List<string>();

	public Dictionary<string, double> lotMappingDictionary = new Dictionary<string, double>();

	public string sessionName
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public string Mapping
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public string lotMapping
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = value;
		}
	}

	public string nameFormat
	{
		[CompilerGenerated]
		get
		{
			return string_3;
		}
		[CompilerGenerated]
		set
		{
			string_3 = value;
		}
	}

	public double lotMultiplier
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public double MinSpread
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	public double MaxSpread
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = value;
		}
	}

	public SessionMapping()
	{
	}

	public SessionMapping(string _sessionName, double _lotMultiplier, string _nameFormat, string _mapping, string _lotMapping)
	{
		sessionName = _sessionName;
		nameFormat = _nameFormat;
		Mapping = _mapping;
		lotMultiplier = _lotMultiplier;
		lotMapping = _lotMapping;
		createMappingLists();
	}

	public void createMappingLists()
	{
		MappingList.Clear();
		if (Mapping != string.Empty && Mapping != null)
		{
			string[] array = Mapping.Replace(',', '\n').Split('\n');
			for (int i = 0; i < array.Count(); i++)
			{
				MappingList.Add(array[i]);
			}
		}
		lotMappingDictionary.Clear();
		if (!(lotMapping != string.Empty) || lotMapping == null)
		{
			return;
		}
		string[] array2 = lotMapping.Replace(',', '\n').Split('\n');
		for (int j = 0; j < array2.Count(); j++)
		{
			try
			{
				string[] array3 = array2[j].Split('=');
				lotMappingDictionary.Add(array3[0], double.Parse(array3[1]));
				MappingList.Add(array2[j]);
			}
			catch (Exception)
			{
				MessageBox.Show(Class439.smethod_0(-435311446) + array2[j]);
			}
		}
	}

	public string getNameForInstrument(string _name)
	{
		if (_name == string.Empty)
		{
			return string.Empty;
		}
		string result = _name;
		int num = 0;
		string[] array;
		while (true)
		{
			if (num < MappingList.Count)
			{
				array = MappingList[num].Split('=');
				if (array.Length == 2 && array[0] == _name)
				{
					break;
				}
				num++;
				continue;
			}
			if (nameFormat != null && nameFormat != string.Empty)
			{
				result = GetSymbolName(_name, nameFormat);
			}
			return result;
		}
		return array[1];
	}

	public double getLotMuliplierForInstrument(string name)
	{
		if (lotMappingDictionary.ContainsKey(name))
		{
			return lotMappingDictionary[name];
		}
		return lotMultiplier;
	}

	public static string GetSymbolName(string _base_slash_quote, string Format)
	{
		Class648 @class = new Class648();
		if (!_base_slash_quote.Contains(Class439.smethod_0(-435412735)))
		{
			return _base_slash_quote;
		}
		string[] array = _base_slash_quote.Split('/');
		@class.string_0 = array[0];
		@class.string_1 = array[1];
		return Regex.Replace(Format, Class439.smethod_0(-435311437), @class.method_0);
	}
}
