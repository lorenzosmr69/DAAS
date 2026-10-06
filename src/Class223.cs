using System.Runtime.CompilerServices;

internal sealed class Class223 : Class205
{
	private object object_0;

	public Class223()
		: base(7)
	{
	}

	public object method_3()
	{
		return object_0;
	}

	public void method_4(object object_1)
	{
		object_0 = object_1;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_1)
	{
		method_4(object_1);
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		method_4(class205_0.vmethod_0());
		return this;
	}

	public override Class205 vmethod_3()
	{
		Class223 @class = new Class223();
		@class.method_4(object_0);
		@class.method_2(method_1());
		return @class;
	}
}
