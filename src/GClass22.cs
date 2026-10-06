using System;
using System.Collections.Generic;
using DAAS.Strategies.HybridHedgeCL;

public sealed class GClass22 : IComparer<HedgePair>
{
	public int Compare(HedgePair x, HedgePair y)
	{
		try
		{
			if (x == null)
			{
				if (y == null)
				{
					return 0;
				}
				return -1;
			}
			if (y == null)
			{
				return 1;
			}
			if (x.PairLabel == string.Empty && y.PairLabel == string.Empty)
			{
				return 0;
			}
			if (x.PairLabel == string.Empty && y.PairLabel != string.Empty)
			{
				return 1;
			}
			if (y.PairLabel == string.Empty && x.PairLabel != string.Empty)
			{
				return -1;
			}
			return x.PairLabel.CompareTo(y.PairLabel);
		}
		catch (Exception)
		{
			return 0;
		}
	}
}
