using System;
using System.Runtime.CompilerServices;

internal sealed class Class228 : Class205
{
	private int int_1;

	public Class228()
		: base(1)
	{
	}

	public Class228(int int_2)
		: this()
	{
		int_1 = int_2;
	}

	public int method_3()
	{
		return int_1;
	}

	public void method_4(int int_2)
	{
		int_1 = int_2;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		int int_ = (int)((!(object_0 is ushort num)) ? ((!(object_0 is uint num2)) ? ((!(object_0 is long num3)) ? ((!(object_0 is ulong num4)) ? ((!(object_0 is float num5)) ? ((!(object_0 is double num6)) ? Convert.ToInt32(object_0) : ((int)num6)) : ((int)num5)) : ((int)num4)) : num3) : num2) : num);
		method_4(int_);
	}

	public override Class205 vmethod_3()
	{
		Class228 @class = new Class228();
		@class.method_4(int_1);
		@class.method_2(method_1());
		return @class;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		method_4(class205_0.method_0() switch
		{
			0 => (int)((Class218)class205_0).method_3(), 
			1 => ((Class228)class205_0).method_3(), 
			3 => (int)((Class221)class205_0).method_3(), 
			7 => Convert.ToInt32(((Class223)class205_0).method_3()), 
			8 => (int)((Class227)class205_0).method_3(), 
			12 => ((Class231)class205_0).method_3(), 
			13 => Convert.ToInt32(((Class232)class205_0).method_3()), 
			14 => (int)((Class222)class205_0).method_3(), 
			15 => Convert.ToByte(((Class226)class205_0).method_3()), 
			16 => ((Class219)class205_0).method_3(), 
			17 => ((Class217)class205_0).method_3(), 
			19 => Convert.ToInt32(((Class220)class205_0).method_3()), 
			20 => (int)(uint)((Class229)class205_0).method_3(), 
			22 => (int)((Class207)class205_0).method_3(), 
			26 => ((Class206)class205_0).method_3(), 
			_ => throw new ArgumentOutOfRangeException(), 
		});
		return this;
	}
}
