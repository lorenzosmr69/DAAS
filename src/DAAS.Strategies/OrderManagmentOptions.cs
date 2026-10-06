using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using RegistryUtilities;

namespace DAAS.Strategies;

public class OrderManagmentOptions : RegistrySaver
{
	private bool bool_0;

	private bool bool_1;

	private double double_0 = 50.0;

	private double double_1 = 300.0;

	private double double_2 = 10.0;

	private double double_3;

	private double double_4 = 10.0;

	private string string_0 = Class439.smethod_0(-435349697);

	private int int_0 = 600;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	[XmlAttribute("Enabled")]
	public bool Enabled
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

	[XmlAttribute]
	public bool SpreadSL
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	[XmlAttribute]
	public double StopLoss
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

	[XmlAttribute]
	public double TakeProfit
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

	[XmlAttribute]
	public double MinProfit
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

	[XmlAttribute]
	public double PipsForMinProfit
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

	[XmlAttribute]
	public double TrailingStep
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

	[XmlAttribute]
	public string TrailingUnits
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

	[XmlAttribute]
	public int OrderLifeTime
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

	[XmlAttribute]
	public int PercentsToClose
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

	[XmlAttribute]
	public int MaxProfit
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

	[XmlAttribute]
	public int MaxLoss
	{
		[CompilerGenerated]
		get
		{
			return int_3;
		}
		[CompilerGenerated]
		set
		{
			int_3 = value;
		}
	}

	[XmlAttribute]
	public int AdditionalWaitTime
	{
		[CompilerGenerated]
		get
		{
			return int_4;
		}
		[CompilerGenerated]
		set
		{
			int_4 = value;
		}
	}

	public OrderManagmentOptions(OrderManagmentOptions srcOptions)
	{
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo obj in properties)
		{
			object obj2 = obj.GetValue(srcOptions);
			if (obj.PropertyType == typeof(string) && obj2 == null)
			{
				obj2 = string.Empty;
			}
			obj.SetValue(this, obj2);
		}
	}

	public OrderManagmentOptions()
	{
	}
}
