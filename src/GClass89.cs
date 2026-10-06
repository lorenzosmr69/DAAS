using System;
using DAAS.Strategies;
using RegistryUtilities;

public sealed class GClass89 : RegistrySaver
{
	private bool bool_0;

	private int int_0 = 1;

	public GClass89(GClass89 gclass89_0)
	{
		method_4(gclass89_0.method_3());
		method_6(gclass89_0.method_5());
	}

	public GClass89()
	{
	}

	public bool method_3()
	{
		return bool_0;
	}

	public void method_4(bool bool_1)
	{
		bool_0 = bool_1;
	}

	public int method_5()
	{
		return int_0;
	}

	public void method_6(int int_1)
	{
		int_0 = int_1;
	}

	public bool method_7(FixedSizeList fixedSizeList_0, double double_0, double double_1)
	{
		double num = 0.0;
		double num2 = 0.0;
		int num3 = Math.Min(method_5(), fixedSizeList_0.Count);
		for (int i = 0; i < num3; i++)
		{
			num2 += fixedSizeList_0[i];
		}
		num = num2 / (double)num3 / double_1;
		if (double_0 < num)
		{
			return true;
		}
		return false;
	}
}
