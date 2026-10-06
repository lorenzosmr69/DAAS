using System;
using System.Runtime.CompilerServices;

internal sealed class Class220 : Class205
{
	private enum Q
	{
		Value
	}

	private Enum enum_0;

	public Class220()
		: base(19)
	{
	}

	public Class220(Enum enum_1)
		: this()
	{
		enum_0 = (Enum)(enum_1 ?? ((object)Q.Value));
	}

	public Enum method_3()
	{
		return enum_0;
	}

	public void method_4(Enum enum_1)
	{
		if (enum_1 == null)
		{
			throw new ArgumentException();
		}
		enum_0 = enum_1;
	}

	[SpecialName]
	public override object vmethod_0()
	{
		return method_3();
	}

	[SpecialName]
	public override void vmethod_1(object object_0)
	{
		method_4((Enum)Enum.Parse(method_3().GetType(), object_0.ToString()));
	}

	public override Class205 vmethod_2(Class205 class205_0)
	{
		method_2(class205_0.method_1());
		switch (class205_0.method_0())
		{
		case 3:
			method_4((Enum)Enum.ToObject(enum_0.GetType(), ((Class221)class205_0).method_3()));
			break;
		case 1:
			method_4((Enum)Enum.ToObject(enum_0.GetType(), ((Class228)class205_0).method_3()));
			break;
		case 26:
			method_4((Enum)Enum.ToObject(enum_0.GetType(), ((Class206)class205_0).method_3()));
			break;
		case 7:
			method_4((Enum)Enum.ToObject(enum_0.GetType(), ((Class223)class205_0).method_3()));
			break;
		case 12:
			method_4((Enum)Enum.ToObject(enum_0.GetType(), ((Class231)class205_0).method_3()));
			break;
		case 13:
			method_4((Enum)Enum.ToObject(enum_0.GetType(), ((Class232)class205_0).method_3()));
			break;
		case 14:
			method_4((Enum)Enum.ToObject(enum_0.GetType(), ((Class222)class205_0).method_3()));
			break;
		case 16:
			method_4((Enum)Enum.ToObject(enum_0.GetType(), ((Class219)class205_0).method_3()));
			break;
		case 17:
			method_4((Enum)Enum.ToObject(enum_0.GetType(), ((Class217)class205_0).method_3()));
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 19:
		{
			Type type = enum_0.GetType();
			Enum @enum = ((Class220)class205_0).method_3();
			if (@enum.GetType() == type)
			{
				method_4(@enum);
			}
			else
			{
				method_4((Enum)Enum.ToObject(type, @enum));
			}
			break;
		}
		}
		return this;
	}

	public override Class205 vmethod_3()
	{
		Class220 @class = new Class220(enum_0);
		@class.method_2(method_1());
		return @class;
	}
}
