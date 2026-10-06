using System;

internal abstract class Class205
{
	private readonly int int_0;

	private Type type_0;

	protected Class205(int int_1)
	{
		int_0 = int_1;
	}

	public abstract object vmethod_0();

	public abstract void vmethod_1(object object_0);

	public int method_0()
	{
		return int_0;
	}

	public abstract Class205 vmethod_2(Class205 class205_0);

	public abstract Class205 vmethod_3();

	public Type method_1()
	{
		return type_0;
	}

	public void method_2(Type type_1)
	{
		type_0 = type_1;
	}

	public static Class205 smethod_0(object object_0, Type type_1)
	{
		if (object_0 is Class205 result)
		{
			return result;
		}
		if (type_1 == null)
		{
			if (object_0 == null)
			{
				return new Class223();
			}
			type_1 = object_0.GetType();
		}
		type_1 = Class548.smethod_2(type_1);
		Class205 @class;
		switch (Class548.smethod_6(type_1))
		{
		case 0:
			@class = new Class218();
			break;
		case 1:
			@class = new Class228();
			break;
		case 3:
			@class = new Class221();
			break;
		case 5:
		{
			Class223 class2 = new Class223();
			class2.method_2(type_1);
			@class = class2;
			break;
		}
		case 6:
			@class = new Class230();
			break;
		case 7:
			@class = new Class223();
			if (object_0 != null && object_0.GetType() != Class548.type_0)
			{
				@class.method_2(object_0.GetType());
			}
			break;
		case 8:
			@class = new Class227();
			break;
		case 9:
			@class = new Class216();
			break;
		case 10:
			@class = new Class224();
			break;
		case 12:
			@class = new Class231();
			break;
		case 13:
			@class = new Class232();
			break;
		case 14:
			@class = new Class222();
			break;
		case 15:
			@class = new Class226();
			break;
		case 16:
			@class = new Class219();
			break;
		case 17:
			@class = new Class217();
			break;
		case 19:
		{
			Enum enum_ = ((object_0 != null) ? ((Enum)Enum.ToObject(type_1, object_0)) : ((!type_1.IsNested || !type_1.DeclaringType.ContainsGenericParameters) ? ((Enum)Activator.CreateInstance(type_1)) : ((Enum)Enum.Parse(type_1, Class439.smethod_0(-435408758)))));
			return new Class220(enum_);
		}
		case 20:
			@class = new Class229();
			break;
		case 22:
			@class = new Class207();
			break;
		default:
			@class = new Class223();
			break;
		case 25:
			if (object_0 == null)
			{
				if (type_1 != Class548.type_4)
				{
					object_0 = Activator.CreateInstance(type_1);
				}
			}
			else if (object_0.GetType() != type_1)
			{
				try
				{
					object_0 = Convert.ChangeType(object_0, type_1);
				}
				catch
				{
				}
			}
			return new Class208(object_0);
		case 26:
			@class = new Class206();
			break;
		}
		if (object_0 != null)
		{
			@class.vmethod_1(object_0);
		}
		return @class;
	}
}
