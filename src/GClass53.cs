using System.Collections.Generic;

public static class GClass53
{
	public static IList<T> smethod_0<T>(this IList<T> ilist_0, int int_0, int int_1)
	{
		T value = ilist_0[int_0];
		ilist_0[int_0] = ilist_0[int_1];
		ilist_0[int_1] = value;
		return ilist_0;
	}
}
