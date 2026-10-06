using System.Reflection;
using System.Runtime.CompilerServices;
using RegistryUtilities;

namespace DAAS.Strategies.HybridHedge;

public class PartialCloseLevel : RegistrySaver
{
	private int int_0 = 1;

	private int int_1 = 50;

	private double double_0;

	private double double_1 = 200.0;

	private double double_2;

	private double double_3;

	public int level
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

	public int percent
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

	public PartialCloseLevel(PartialCloseLevel src)
	{
		PropertyInfo[] properties = typeof(PartialCloseLevel).GetProperties();
		foreach (PropertyInfo obj in properties)
		{
			object value = obj.GetValue(src);
			obj.SetValue(this, value);
		}
	}

	public PartialCloseLevel()
	{
	}

	public string[] toGridRow()
	{
		string[] array = new string[6];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[3] = string.Empty;
		array[4] = string.Empty;
		array[5] = string.Empty;
		array[0] = level.ToString();
		array[1] = percent.ToString();
		array[2] = TP.ToString();
		array[3] = SL.ToString();
		array[4] = MinProfit.ToString();
		array[5] = TrailingStep.ToString();
		return array;
	}
}
