using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Win32;
using RegistryUtilities;

namespace DAAS.Strategies.HybridHedgeCL;

public class OrderManagmentOptions : RegistrySaver
{
	private bool bool_0;

	private double double_0;

	private double double_1;

	private double double_2;

	private double double_3;

	private string string_0 = Class439.smethod_0(-435349697);

	private bool bool_1;

	private double double_4;

	private double double_5;

	private bool bool_2;

	private int int_0;

	private int int_1;

	private int int_2;

	private double double_6;

	private string string_1 = Class439.smethod_0(-435330375);

	private bool bool_3;

	private double double_7 = 0.01;

	private double double_8 = 0.01;

	private double double_9 = 0.01;

	private double double_10 = 0.01;

	public List<PartialOpenLevel> partialOpenLevels = new List<PartialOpenLevel>();

	private int int_3;

	private bool bool_4;

	private bool bool_5;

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

	public double SL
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

	public double TP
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

	public double TrailingStep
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

	public string trailingUnits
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

	public bool MovetoBreakEven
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

	public double OrderLifetime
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

	public double HedgeLifetime
	{
		[CompilerGenerated]
		get
		{
			return double_5;
		}
		[CompilerGenerated]
		set
		{
			double_5 = value;
		}
	}

	public bool DynamicTakeProfit
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	public int DelayForOpenFast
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

	public int TPDelay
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

	public int CloseDelay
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

	public double BreakevenLevel
	{
		[CompilerGenerated]
		get
		{
			return double_6;
		}
		[CompilerGenerated]
		set
		{
			double_6 = value;
		}
	}

	public string Priority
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

	public bool PartialOpenEnabled
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	public double MinLot
	{
		[CompilerGenerated]
		get
		{
			return double_7;
		}
		[CompilerGenerated]
		set
		{
			double_7 = value;
		}
	}

	public double LotStep
	{
		[CompilerGenerated]
		get
		{
			return double_8;
		}
		[CompilerGenerated]
		set
		{
			double_8 = value;
		}
	}

	public double MinLot2
	{
		[CompilerGenerated]
		get
		{
			return double_9;
		}
		[CompilerGenerated]
		set
		{
			double_9 = value;
		}
	}

	public double LotStep2
	{
		[CompilerGenerated]
		get
		{
			return double_10;
		}
		[CompilerGenerated]
		set
		{
			double_10 = value;
		}
	}

	public int HedgeTime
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

	public bool HedgeBreakeven
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	public bool HedgeSL
	{
		[CompilerGenerated]
		get
		{
			return bool_5;
		}
		[CompilerGenerated]
		set
		{
			bool_5 = value;
		}
	}

	public OrderManagmentOptions(OrderManagmentOptions src)
	{
		PropertyInfo[] properties = typeof(OrderManagmentOptions).GetProperties();
		foreach (PropertyInfo obj in properties)
		{
			object value = obj.GetValue(src);
			obj.SetValue(this, value);
		}
		foreach (PartialOpenLevel partialOpenLevel in src.partialOpenLevels)
		{
			partialOpenLevels.Add(new PartialOpenLevel(partialOpenLevel));
		}
	}

	public OrderManagmentOptions()
	{
	}

	public void SaveToRegistry(string AppKey)
	{
		method_0(AppKey);
		for (int i = 0; i < partialOpenLevels.Count; i++)
		{
			partialOpenLevels[i].method_0(AppKey + Class439.smethod_0(-435330418) + i);
		}
	}

	public void LoadFromRegistry(string AppKey)
	{
		method_2(AppKey);
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(AppKey + Class439.smethod_0(-435330416));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Length; i++)
			{
				PartialOpenLevel partialOpenLevel = new PartialOpenLevel();
				partialOpenLevel.method_2(AppKey + Class439.smethod_0(-435330464) + subKeyNames[i]);
				partialOpenLevels.Add(partialOpenLevel);
			}
		}
	}
}
