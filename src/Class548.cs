using System;
using System.Collections.Generic;
using System.Reflection;

internal static class Class548
{
	private static class Class549
	{
		public static readonly Dictionary<Type, int> dictionary_0 = new Dictionary<Type, int>
		{
			{
				typeof(object),
				7
			},
			{
				typeof(byte),
				12
			},
			{
				typeof(sbyte),
				17
			},
			{
				typeof(short),
				26
			},
			{
				typeof(int),
				1
			},
			{
				typeof(long),
				13
			},
			{
				typeof(ushort),
				16
			},
			{
				typeof(uint),
				3
			},
			{
				typeof(ulong),
				14
			},
			{
				typeof(IntPtr),
				0
			},
			{
				typeof(UIntPtr),
				20
			},
			{
				typeof(float),
				22
			},
			{
				typeof(double),
				8
			},
			{
				typeof(bool),
				15
			},
			{
				typeof(char),
				6
			},
			{
				typeof(string),
				10
			}
		};
	}

	public static readonly Type type_0 = typeof(object);

	public static readonly Type type_1 = typeof(ValueType);

	public static readonly Type type_2 = typeof(Enum);

	public static readonly Type type_3 = typeof(Nullable<>);

	public static readonly Type type_4 = typeof(void);

	public static readonly Assembly assembly_0 = typeof(Class548).Assembly;

	public static bool smethod_0(Type type_5)
	{
		if (type_5.IsGenericType && !type_5.IsGenericTypeDefinition)
		{
			return type_5.GetGenericTypeDefinition() == type_3;
		}
		return false;
	}

	public static Type smethod_1(Type type_5)
	{
		while (type_5.HasElementType)
		{
			type_5 = type_5.GetElementType();
		}
		return type_5;
	}

	public static Type smethod_2(Type type_5)
	{
		if (type_5.HasElementType && !type_5.IsArray)
		{
			type_5 = type_5.GetElementType();
		}
		return type_5;
	}

	public static Stack<Struct30> smethod_3(Type type_5)
	{
		Stack<Struct30> stack = new Stack<Struct30>();
		Type type = type_5;
		while (true)
		{
			if (!type.IsArray)
			{
				if (type.IsByRef)
				{
					stack.Push(new Struct30
					{
						int_0 = 1
					});
				}
				else
				{
					if (!type.IsPointer)
					{
						break;
					}
					stack.Push(new Struct30
					{
						int_0 = 0
					});
				}
			}
			else
			{
				stack.Push(new Struct30
				{
					int_0 = 2,
					int_1 = type.GetArrayRank()
				});
			}
			type = type.GetElementType();
		}
		return stack;
	}

	public static Stack<Struct30> smethod_4(string string_0)
	{
		string text = string_0;
		Stack<Struct30> stack = new Stack<Struct30>();
		while (true)
		{
			if (!text.EndsWith(Class439.smethod_0(-435406000), StringComparison.Ordinal))
			{
				if (text.EndsWith(Class439.smethod_0(-435406040), StringComparison.Ordinal))
				{
					stack.Push(new Struct30
					{
						int_0 = 0
					});
					text = text.Substring(0, text.Length - 1);
					continue;
				}
				if (text.EndsWith(Class439.smethod_0(-435406048), StringComparison.Ordinal))
				{
					stack.Push(new Struct30
					{
						int_0 = 2,
						int_1 = 1
					});
					text = text.Substring(0, text.Length - 2);
					continue;
				}
				if (!text.EndsWith(Class439.smethod_0(-435406023), StringComparison.Ordinal))
				{
					break;
				}
				int num = 1;
				int num2 = -1;
				for (int num3 = text.Length - 2; num3 >= 0; num3--)
				{
					switch (text[num3])
					{
					case '[':
						num2 = num3;
						num3 = -1;
						break;
					case ',':
						num++;
						break;
					default:
						throw new InvalidOperationException(Class439.smethod_0(-435406026));
					}
				}
				if (num2 < 0)
				{
					throw new InvalidOperationException(Class439.smethod_0(-435406080));
				}
				text = text.Substring(0, num2);
				stack.Push(new Struct30
				{
					int_0 = 2,
					int_1 = num
				});
			}
			else
			{
				stack.Push(new Struct30
				{
					int_0 = 1
				});
				text = text.Substring(0, text.Length - 1);
			}
		}
		return stack;
	}

	public static Type smethod_5(Type type_5, Stack<Struct30> stack_0)
	{
		Type type = type_5;
		while (stack_0.Count > 0)
		{
			Struct30 @struct = stack_0.Pop();
			switch (@struct.int_0)
			{
			case 0:
				type = type.MakePointerType();
				break;
			case 1:
				type = type.MakeByRefType();
				break;
			case 2:
				type = ((@struct.int_1 != 1) ? type.MakeArrayType(@struct.int_1) : type.MakeArrayType());
				break;
			}
		}
		return type;
	}

	public static int smethod_6(Type type_5)
	{
		if (Class549.dictionary_0.TryGetValue(type_5, out var value))
		{
			return value;
		}
		if (type_5.IsArray)
		{
			return 9;
		}
		if (type_5.IsValueType)
		{
			if (type_5.IsSubclassOf(type_2))
			{
				return 19;
			}
			if (smethod_0(type_5))
			{
				return 5;
			}
			return 25;
		}
		return 4;
	}
}
