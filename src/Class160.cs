using System;
using System.Collections.Generic;

internal sealed class Class160
{
	private Dictionary<int, double> dictionary_0;

	private double double_0;

	private Random random_0;

	public Class160()
	{
		dictionary_0 = new Dictionary<int, double>();
		random_0 = new Random();
	}

	public void method_0(int int_0, double double_1)
	{
		dictionary_0.Add(int_0, double_1);
		double_0 += double_1;
	}

	public void method_1()
	{
		dictionary_0.Clear();
	}

	public int method_2()
	{
		random_0 = new Random(Environment.TickCount);
		double num = random_0.NextDouble();
		double num2 = 1.0 / double_0;
		double num3 = 0.0;
		foreach (int key in dictionary_0.Keys)
		{
			num3 += dictionary_0[key];
			if (!(num / num2 > num3))
			{
				return key;
			}
		}
		return 1;
	}
}
