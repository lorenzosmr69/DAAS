using System;
using System.Reflection;

internal sealed class Class212 : Class209
{
	private object object_0;

	private FieldInfo fieldInfo_0;

	private Class209 class209_0;

	public Class212(FieldInfo fieldInfo_1, object object_1)
		: this()
	{
		method_6(fieldInfo_1);
		method_4(object_1);
	}

	public Class212(FieldInfo fieldInfo_1, object object_1, Class209 class209_1)
		: this(fieldInfo_1, object_1)
	{
		method_8(class209_1);
	}

	private Class212()
		: base(18)
	{
	}

	public object method_3()
	{
		return object_0;
	}

	private void method_4(object object_1)
	{
		object_0 = object_1;
	}

	public FieldInfo method_5()
	{
		return fieldInfo_0;
	}

	private void method_6(FieldInfo fieldInfo_1)
	{
		fieldInfo_0 = fieldInfo_1;
	}

	public Class209 method_7()
	{
		return class209_0;
	}

	private void method_8(Class209 class209_1)
	{
		class209_0 = class209_1;
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		if (class205_0.method_0() != 18)
		{
			throw new ArgumentOutOfRangeException();
		}
		Class212 @class = (Class212)class205_0;
		method_4(@class.method_3());
		method_6(@class.method_5());
		return this;
	}

	public override Class205 vmethod_3()
	{
		Class212 @class = new Class212();
		@class.method_4(method_3());
		@class.method_6(method_5());
		@class.method_8(method_7());
		@class.method_2(method_1());
		return @class;
	}
}
