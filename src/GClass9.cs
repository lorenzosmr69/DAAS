using System;

public static class GClass9
{
	public static double smethod_0(int int_0, double[] double_0, double[] double_1, int int_1)
	{
		double num = 0.0;
		if (int_0 + int_1 < double_0.Length && int_0 < double_1.Length)
		{
			for (int i = int_0; i < int_0 + int_1; i++)
			{
				num += Math.Pow(double_0[i] - double_1[int_0], 2.0);
			}
			num = Math.Sqrt(num / (double)int_1);
		}
		return num;
	}

	public static double smethod_1(int int_0, int int_1, double[] double_0)
	{
		double num = 0.0;
		if (int_0 + int_1 < double_0.Length)
		{
			for (int i = int_0; i < int_0 + int_1; i++)
			{
				num += double_0[i];
			}
			num /= (double)int_1;
		}
		return num;
	}
}
