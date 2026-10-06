using System;
using System.Drawing;
using DAAS.Strategies;

public static class GClass33
{
	public static GInterface3 smethod_0(this object object_0)
	{
		return object_0 as GInterface3;
	}

	public static string smethod_1(this object object_0)
	{
		return (object_0 as GInterface3).type switch
		{
			StrategyType.OneLeg => Class439.smethod_0(-435352990), 
			StrategyType.Lock => Class439.smethod_0(-435353075), 
			StrategyType.LockCL2 => Class439.smethod_0(-435353016), 
			StrategyType.LockCL3 => Class439.smethod_0(-435353005), 
			StrategyType.Hedge => Class439.smethod_0(-435352964), 
			StrategyType.Triangular => Class439.smethod_0(-435352071), 
			StrategyType.BrightDuo => Class439.smethod_0(-435353030), 
			StrategyType.ProfitTrailing => Class439.smethod_0(-435353068), 
			_ => Class439.smethod_0(-435352114), 
		};
	}

	public static double smethod_2(this GClass47 gclass47_0, int int_0, int int_1, double double_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = double_0;
		for (int i = int_0; i <= Math.Min(gclass47_0.gclass21_0.list_0.Count - 1, int_1); i++)
		{
			double num4 = ((num3 >= gclass47_0.gclass21_0.list_0[i].double_1) ? gclass47_0.gclass21_0.list_0[i].double_1 : num3);
			num += gclass47_0.gclass21_0.list_0[i].double_0 * num4;
			num2 += num4;
			num3 -= num4;
			if (num2 >= double_0)
			{
				break;
			}
		}
		return num / num2;
	}

	public static double smethod_3(this GClass47 gclass47_0, int int_0, int int_1, double double_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = double_0;
		for (int i = int_0; i <= Math.Min(gclass47_0.gclass21_0.list_1.Count - 1, int_1); i++)
		{
			double num4 = ((num3 >= gclass47_0.gclass21_0.list_1[i].double_1) ? gclass47_0.gclass21_0.list_1[i].double_1 : num3);
			num += gclass47_0.gclass21_0.list_1[i].double_0 * num4;
			num2 += num4;
			num3 -= num4;
			if (num2 >= double_0)
			{
				break;
			}
		}
		return num / num2;
	}

	public static double smethod_4(this GClass47 gclass47_0, double double_0, UsedPrice usedPrice_0, int int_0, int int_1)
	{
		if (gclass47_0 == null)
		{
			return 0.0;
		}
		return usedPrice_0 switch
		{
			UsedPrice.TOB => gclass47_0.double_4, 
			UsedPrice.VWAP_LEVELS => gclass47_0.smethod_2(int_0, int_1, double.MaxValue), 
			UsedPrice.VWAP_VOLUME => gclass47_0.smethod_2(0, 100, double_0), 
			_ => 0.0, 
		};
	}

	public static double smethod_5(this GClass47 gclass47_0, double double_0, UsedPrice usedPrice_0, int int_0, int int_1)
	{
		if (gclass47_0 == null)
		{
			return 0.0;
		}
		return usedPrice_0 switch
		{
			UsedPrice.TOB => gclass47_0.double_5, 
			UsedPrice.VWAP_LEVELS => gclass47_0.smethod_3(int_0, int_1, double.MaxValue), 
			UsedPrice.VWAP_VOLUME => gclass47_0.smethod_3(0, 100, double_0), 
			_ => 0.0, 
		};
	}

	public static Color smethod_6(this uint uint_0)
	{
		return Color.FromArgb((byte)((uint_0 & -16777216L) >> 24), (byte)((uint_0 & 0xFF0000) >> 16), (byte)((uint_0 & 0xFF00) >> 8), (byte)uint_0);
	}
}
