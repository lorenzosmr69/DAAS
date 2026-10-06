using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using RegistryUtilities;

namespace DAAS.Strategies.Triangular;

public class Ring : RegistrySaver
{
	private bool bool_0;

	private string string_0 = string.Empty;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private string string_3 = string.Empty;

	private double double_0 = 0.1;

	private int int_0 = 10;

	private int int_1 = 10;

	private int int_2 = 10;

	private double double_1;

	private double double_2 = 999.0;

	private double double_3 = 0.05;

	private double double_4 = 0.05;

	public int currSpread1;

	public int currSpread2;

	public int currSpread3;

	public double maxBuy = -100.0;

	public double maxSell = -100.0;

	public double currBuy = -100.0;

	public double currSell = -100.0;

	public DateTime LastTradeTime = DateTime.MinValue;

	public bool blocked;

	public int errorCounter;

	public bool enabled
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public string label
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

	public string Symbol1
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

	public string Symbol2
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

	public string Symbol3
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

	public double baseLot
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

	public int maxSpread1
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public int maxSpread2
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	public int maxSpread3
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			int_2 = value;
		}
	}

	public double minProfit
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

	public double maxProfit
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

	public double deviationOpen
	{
		[CompilerGenerated]
		get
		{
			return double_3;
		}
		[CompilerGenerated]
		set
		{
			double_3 = value;
		}
	}

	public double deviationClose
	{
		[CompilerGenerated]
		get
		{
			return double_4;
		}
		[CompilerGenerated]
		set
		{
			double_4 = value;
		}
	}

	public Ring(string l, string s1, string s2, string s3)
	{
		enabled = false;
		label = l;
		Symbol1 = s1;
		Symbol2 = s2;
		Symbol3 = s3;
	}

	public Ring()
	{
		enabled = false;
		label = string.Empty;
		Symbol1 = string.Empty;
		Symbol2 = string.Empty;
		Symbol3 = string.Empty;
	}

	public Ring(Ring srcRing)
	{
		PropertyInfo[] properties = typeof(Ring).GetProperties();
		foreach (PropertyInfo obj in properties)
		{
			object value = obj.GetValue(srcRing);
			obj.SetValue(this, value);
		}
	}

	public string getSymbolChain()
	{
		string text = Class439.smethod_0(-435291210);
		return Symbol1 + text + Symbol2 + text + Symbol3;
	}

	public string[] toGridRow()
	{
		string[] array = new string[18];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[3] = string.Empty;
		array[4] = string.Empty;
		array[5] = string.Empty;
		array[6] = string.Empty;
		array[7] = string.Empty;
		array[8] = string.Empty;
		array[9] = string.Empty;
		array[10] = string.Empty;
		array[11] = string.Empty;
		array[12] = string.Empty;
		array[13] = string.Empty;
		array[14] = string.Empty;
		array[15] = string.Empty;
		array[16] = string.Empty;
		array[17] = string.Empty;
		array[0] = enabled.ToString();
		array[1] = label;
		array[2] = Symbol1;
		array[3] = Symbol2;
		array[4] = Symbol3;
		array[5] = baseLot.ToString(Class439.smethod_0(-435394372));
		array[6] = maxSpread1.ToString();
		array[7] = maxSpread2.ToString();
		array[8] = maxSpread3.ToString();
		array[9] = minProfit.ToString(Class439.smethod_0(-435391441));
		array[10] = maxProfit.ToString(Class439.smethod_0(-435391441));
		array[11] = deviationOpen.ToString(Class439.smethod_0(-435394372));
		array[12] = deviationClose.ToString(Class439.smethod_0(-435394372));
		array[13] = currSpread1.ToString();
		array[14] = currSpread2.ToString();
		array[15] = currSpread3.ToString();
		array[16] = maxBuy.ToString(Class439.smethod_0(-435394372));
		array[17] = maxSell.ToString(Class439.smethod_0(-435394372));
		return array;
	}
}
