using System;
using System.Collections.Generic;

public sealed class GClass0 : IComparer<object>
{
	public int Compare(object x, object y)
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
			if (GClass33.smethod_0(x).label == string.Empty && GClass33.smethod_0(y).label == string.Empty)
			{
				return 0;
			}
			if (GClass33.smethod_0(x).label == string.Empty && GClass33.smethod_0(y).label != string.Empty)
			{
				return 1;
			}
			if (GClass33.smethod_0(y).label == string.Empty && GClass33.smethod_0(x).label != string.Empty)
			{
				return -1;
			}
			return GClass33.smethod_0(x).label.CompareTo(GClass33.smethod_0(y).label);
		}
		catch (Exception)
		{
			return 0;
		}
	}
}
