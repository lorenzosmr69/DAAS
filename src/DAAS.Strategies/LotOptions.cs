using System.Runtime.CompilerServices;
using RegistryUtilities;

namespace DAAS.Strategies;

public class LotOptions : RegistrySaver
{
	private double double_0 = 0.01;

	private double double_1 = 100.0;

	private double double_2 = 0.01;

	private double double_3 = 1.0;

	public double minLot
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

	public double maxLot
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

	public double lotStep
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

	public double lotMultiplier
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
}
