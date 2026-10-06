using System;
using System.Runtime.CompilerServices;

internal sealed class Class229 : Class205
{
	private UIntPtr uintptr_0;

	public Class229()
		: base(20)
	{
	}

	public UIntPtr method_3()
	{
		return uintptr_0;
	}

	public void method_4(UIntPtr uintptr_1)
	{
		uintptr_0 = uintptr_1;
	}

	public override Class205 vmethod_3()
	{
		Class229 @class = new Class229();
		@class.method_4(uintptr_0);
		@class.method_2(method_1());
		return @class;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		method_4((UIntPtr)object_0);
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 7:
			method_4((UIntPtr)((Class223)class205_0).method_3());
			break;
		case 8:
			method_4((UIntPtr)(ulong)((Class227)class205_0).method_3());
			break;
		case 12:
			method_4((UIntPtr)((Class231)class205_0).method_3());
			break;
		case 13:
			method_4((UIntPtr)(ulong)((Class232)class205_0).method_3());
			break;
		case 14:
			method_4((UIntPtr)((Class222)class205_0).method_3());
			break;
		case 16:
			method_4((UIntPtr)((Class219)class205_0).method_3());
			break;
		case 19:
			method_4(new UIntPtr(Convert.ToUInt64(((Class220)class205_0).method_3())));
			break;
		case 20:
			method_4(((Class229)class205_0).method_3());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 22:
			method_4((UIntPtr)(ulong)((Class207)class205_0).method_3());
			break;
		case 3:
			method_4((UIntPtr)((Class221)class205_0).method_3());
			break;
		case 1:
			method_4((UIntPtr)(ulong)((Class228)class205_0).method_3());
			break;
		}
		return this;
	}
}
