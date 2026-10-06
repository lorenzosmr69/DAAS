using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public sealed class GClass21
{
	private sealed class Class190
	{
		public string string_0;

		internal bool method_0(GClass41 gclass41_0)
		{
			return gclass41_0.string_0 == string_0;
		}

		internal bool method_1(GClass41 gclass41_0)
		{
			return gclass41_0.string_0 == string_0;
		}
	}

	[Serializable]
	private sealed class Class191
	{
		public static readonly Class191 class191_0 = new Class191();

		public static Predicate<GClass41> predicate_0;

		public static Predicate<GClass41> predicate_1;

		internal bool method_0(GClass41 gclass41_0)
		{
			return gclass41_0 == null;
		}

		internal bool method_1(GClass41 gclass41_0)
		{
			return gclass41_0 == null;
		}
	}

	public List<GClass41> list_0;

	public List<GClass41> list_1;

	public int int_0 = 10;

	public long long_0;

	private static double double_0 = 1E-10;

	public GClass21(int int_1 = 100)
	{
		list_0 = new List<GClass41>(int_0);
		list_1 = new List<GClass41>(int_0);
		int_0 = int_1;
	}

	public GClass21()
	{
		list_0 = new List<GClass41>();
		list_1 = new List<GClass41>();
	}

	public GClass21(GClass21 gclass21_0)
	{
		list_0 = new List<GClass41>();
		list_1 = new List<GClass41>();
		for (int i = 0; i < gclass21_0.list_1.Count; i++)
		{
			list_1.Add(new GClass41(gclass21_0.list_1[i]));
		}
		for (int j = 0; j < gclass21_0.list_0.Count; j++)
		{
			list_0.Add(new GClass41(gclass21_0.list_0[j]));
		}
	}

	public void method_0(string string_0)
	{
		string text = string.Empty;
		for (int num = list_1.Count - 1; num >= 0; num--)
		{
			text = text + list_1[num].double_0.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435283862);
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			text = text + Class439.smethod_0(-435283872) + list_0[i].double_0.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435393553);
		}
		File.WriteAllText(string_0, text);
	}

	public void method_1(out double double_1, out double double_2)
	{
		double_1 = 0.0;
		double_2 = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i].double_0 > double_1)
			{
				double_1 = list_0[i].double_0;
				double_2 = list_0[i].double_1;
			}
		}
	}

	public void method_2(out double double_1, out double double_2)
	{
		double_1 = 10000000000.0;
		double_2 = 0.0;
		for (int i = 0; i < list_1.Count; i++)
		{
			if (list_1[i].double_0 < double_1)
			{
				double_1 = list_1[i].double_0;
				double_2 = list_1[i].double_1;
			}
		}
	}

	public GClass41 method_3(string string_0, int int_1)
	{
		Class190 @class = new Class190();
		@class.string_0 = string_0;
		if (int_1 == 0)
		{
			return list_0.FirstOrDefault(@class.method_0);
		}
		return list_1.FirstOrDefault(@class.method_1);
	}

	public void method_4(int int_1, string string_0, double double_1, double double_2, int int_2, bool bool_0)
	{
		List<GClass41> list = null;
		list = ((int_1 != 0) ? list_1 : list_0);
		switch (int_2)
		{
		case 0:
		{
			GClass41 gClass = new GClass41(double_2, double_1, string_0);
			if (double_1 > 0.0 && double_2 > 0.0 && bool_0)
			{
				gClass.double_1 = double_1 / double_2;
			}
			method_6(gClass, int_1, 1E-05);
			break;
		}
		case 1:
		{
			if (string_0 != string.Empty)
			{
				int num3 = 0;
				while (true)
				{
					if (num3 < list.Count)
					{
						if (list[num3].string_0 == string_0)
						{
							break;
						}
						num3++;
						continue;
					}
					return;
				}
				list[num3].double_1 = double_1;
				if (bool_0)
				{
					list[num3].double_1 = double_1 / list[num3].double_0;
				}
				break;
			}
			int num4 = 0;
			while (true)
			{
				if (num4 < list.Count)
				{
					if (list[num4].double_0 == double_2)
					{
						break;
					}
					num4++;
					continue;
				}
				return;
			}
			list[num4].double_1 = double_1;
			if (bool_0)
			{
				list[num4].double_1 = double_1 / list[num4].double_0;
			}
			break;
		}
		case 2:
		{
			if (string_0 != string.Empty)
			{
				int num = 0;
				while (true)
				{
					if (num < list.Count)
					{
						if (list[num].string_0 == string_0)
						{
							break;
						}
						num++;
						continue;
					}
					return;
				}
				list.RemoveAt(num);
				break;
			}
			int num2 = 0;
			while (true)
			{
				if (num2 < list.Count)
				{
					if (list[num2].double_0 == double_2)
					{
						break;
					}
					num2++;
					continue;
				}
				return;
			}
			list.RemoveAt(num2);
			break;
		}
		}
	}

	public static void smethod_0(List<GClass41> list_2)
	{
		for (int i = 0; i < list_2.Count; i++)
		{
			if (list_2[i].double_1 < double_0)
			{
				list_2.RemoveAt(i);
				i = -1;
			}
		}
	}

	private void method_5(List<GClass41> list_2, int int_1, GClass41 gclass41_0)
	{
		try
		{
			list_2.Insert(int_1, gclass41_0);
		}
		catch (Exception ex)
		{
			throw new Exception(Class439.smethod_0(-435283847) + int_1 + Class439.smethod_0(-435283881) + ex.Message);
		}
	}

	public void method_6(GClass41 gclass41_0, int int_1, double double_1)
	{
		int num = -1;
		try
		{
			int num2 = -1;
			int num3 = -1;
			list_0.RemoveAll(Class191.class191_0.method_0);
			list_1.RemoveAll(Class191.class191_0.method_1);
			if (int_1 == 0)
			{
				for (int i = 0; i < list_0.Count && i <= list_0.Count - 1; i++)
				{
					if (!(Math.Abs(list_0[i].double_0 - gclass41_0.double_0) > double_1 / 10.0))
					{
						num2 = i;
						break;
					}
				}
			}
			if (int_1 == 1)
			{
				for (int j = 0; j < list_1.Count && j <= list_1.Count - 1; j++)
				{
					if (!(Math.Abs(list_1[j].double_0 - gclass41_0.double_0) > double_1 / 10.0))
					{
						num2 = j;
						break;
					}
				}
			}
			if (int_1 == 0 && num2 == -1)
			{
				for (int k = 0; k < list_0.Count && k <= list_0.Count - 1; k++)
				{
					if (!(gclass41_0.double_0 < list_0[k].double_0))
					{
						num3 = k;
						break;
					}
				}
			}
			if (int_1 == 1 && num2 == -1)
			{
				for (int l = 0; l < list_1.Count && l <= list_1.Count - 1; l++)
				{
					if (!(gclass41_0.double_0 > list_1[l].double_0))
					{
						num3 = l;
						break;
					}
				}
			}
			if (num2 > -1)
			{
				num = num2;
			}
			else if (num3 > -1)
			{
				num = num3;
			}
			if (num == -1)
			{
				if (int_1 == 0 && gclass41_0.double_1 > 1E-05)
				{
					method_5(list_0, list_0.Count, gclass41_0);
				}
				else if (int_1 == 1 && gclass41_0.double_1 > 1E-05)
				{
					method_5(list_1, list_1.Count, gclass41_0);
				}
			}
			else if (int_1 == 0 && Math.Abs(list_0[num].double_0 - gclass41_0.double_0) <= double_1 / 2.0)
			{
				list_0[num].double_1 = gclass41_0.double_1;
				if (list_0[num].double_1 < 1E-05)
				{
					list_0.RemoveAt(num);
				}
			}
			else if (int_1 == 0 && Math.Abs(list_0[num].double_0 - gclass41_0.double_0) > double_1 / 2.0)
			{
				if (gclass41_0.double_1 > 1E-05)
				{
					method_5(list_0, num, gclass41_0);
				}
			}
			else if (int_1 == 1 && Math.Abs(list_1[num].double_0 - gclass41_0.double_0) <= double_1 / 2.0)
			{
				list_1[num].double_1 = gclass41_0.double_1;
				if (list_1[num].double_1 < 1E-05)
				{
					list_1.RemoveAt(num);
				}
			}
			else if (int_1 == 1 && Math.Abs(list_1[num].double_0 - gclass41_0.double_0) > double_1 / 2.0 && gclass41_0.double_1 > 1E-05)
			{
				method_5(list_1, num, gclass41_0);
			}
		}
		catch (Exception ex)
		{
			throw new Exception(Class439.smethod_0(-435283847) + num + Class439.smethod_0(-435283881) + ex.Message);
		}
	}

	public void method_7(GClass21 gclass21_0, int int_1, double double_1, out bool bool_0)
	{
		bool_0 = false;
		double num = 0.0;
		double num2 = 0.0;
		if (list_1.Count < int_1 || list_0.Count < int_1)
		{
			return;
		}
		if (gclass21_0.list_0.Count > 0)
		{
			num = gclass21_0.list_0[0].double_0;
		}
		if (gclass21_0.list_1.Count > 0)
		{
			num2 = gclass21_0.list_1[0].double_0;
		}
		gclass21_0.list_1.Clear();
		gclass21_0.list_0.Clear();
		double num3 = 0.0;
		double num4 = (int)list_1[0].double_0;
		int num5 = 0;
		int i = 0;
		while (i < list_1.Count)
		{
			for (; i < list_1.Count && !(Math.Abs(list_1[i].double_0) > num4); i++)
			{
				num3 += list_1[i].double_1;
			}
			if (num3 > 1E-09)
			{
				gclass21_0.list_1.Add(new GClass41(num4, num3, string.Empty));
				num5++;
				if (num5 > int_1 - 1)
				{
					break;
				}
			}
			num4 += double_1;
			num3 = 0.0;
		}
		num3 = 0.0;
		num5 = 0;
		num4 = Math.Ceiling(list_0[0].double_0);
		i = 0;
		while (i < list_0.Count)
		{
			for (; i < list_0.Count && !(Math.Abs(list_0[i].double_0) < num4); i++)
			{
				num3 += list_0[i].double_1;
			}
			if (num3 > 1E-09)
			{
				gclass21_0.list_0.Add(new GClass41(num4, num3, string.Empty));
				num5++;
				if (num5 > int_1 - 1)
				{
					break;
				}
			}
			num4 -= double_1;
			num3 = 0.0;
		}
		if (num > 1E-05 && num2 > 1E-05 && (Math.Abs(num - gclass21_0.list_0[0].double_0) > 0.001 || Math.Abs(num2 - gclass21_0.list_1[0].double_0) > 0.001))
		{
			bool_0 = true;
		}
	}
}
