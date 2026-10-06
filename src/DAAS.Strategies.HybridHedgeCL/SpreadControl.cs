using System;
using System.Runtime.CompilerServices;
using RegistryUtilities;

namespace DAAS.Strategies.HybridHedgeCL;

public class SpreadControl : RegistrySaver
{
	private bool bool_0;

	private int int_0 = 1;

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

	public int TicksNum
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

	public SpreadControl(SpreadControl src)
	{
		Enabled = src.Enabled;
		TicksNum = src.TicksNum;
	}

	public SpreadControl()
	{
	}

	public bool CheckSpreads(FixedSizeList spreads, double currSpread, double setDiff, double detectedDiff, double point)
	{
		double num = -1.0;
		for (int i = 0; i < Math.Min(TicksNum, spreads.Count); i++)
		{
			if (spreads[i] > num)
			{
				num = spreads[i];
			}
		}
		double num2 = currSpread - num / point;
		if (num2 < 0.0 && detectedDiff + num2 < setDiff)
		{
			return false;
		}
		return true;
	}
}
