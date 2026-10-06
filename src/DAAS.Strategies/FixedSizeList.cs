using System.Collections.Generic;

namespace DAAS.Strategies;

public class FixedSizeList : List<double>
{
	private int int_0 = 10;

	public void AddRecord(double val)
	{
		if (base.Count >= int_0)
		{
			RemoveAt(base.Count - 1);
		}
		Insert(0, val);
	}
}
