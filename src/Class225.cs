using System;
using System.Reflection;
using System.Runtime.CompilerServices;

internal sealed class Class225 : Class205
{
	private MethodBase methodBase_0;

	public Class225()
		: base(21)
	{
	}

	public MethodBase method_3()
	{
		return methodBase_0;
	}

	public void method_4(MethodBase methodBase_1)
	{
		methodBase_0 = methodBase_1;
	}

	public IntPtr method_5()
	{
		return method_3().MethodHandle.GetFunctionPointer();
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		method_4((MethodBase)object_0);
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		if (class205_0.method_0() != 21)
		{
			throw new ArgumentOutOfRangeException();
		}
		method_4(((Class225)class205_0).method_3());
		return this;
	}

	public override Class205 vmethod_3()
	{
		Class225 @class = new Class225();
		@class.method_4(methodBase_0);
		@class.method_2(method_1());
		return @class;
	}
}
