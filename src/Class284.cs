using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;
using System.Threading;

internal sealed class Class284
{
	private static class Class285
	{
		public static readonly bool bool_0;

		static Class285()
		{
			try
			{
				bool_0 = smethod_0();
			}
			catch
			{
				bool_0 = false;
			}
		}

		private static bool smethod_0()
		{
			if (typeof(DynamicMethod).IsAbstract)
			{
				return false;
			}
			try
			{
				new DynamicMethod(string.Empty, typeof(void), Type.EmptyTypes);
			}
			catch (PlatformNotSupportedException)
			{
				return false;
			}
			return true;
		}
	}

	private struct Struct48
	{
		public readonly byte byte_0;

		public readonly Delegate3 delegate3_0;

		public Struct48(Struct31 struct31_0, Delegate3 delegate3_1)
		{
			byte_0 = struct31_0.method_2();
			delegate3_0 = delegate3_1;
		}
	}

	private struct Struct49
	{
		private readonly uint uint_0;

		private readonly object object_0;

		public Struct49(uint uint_1)
		{
			uint_0 = uint_1;
			object_0 = null;
		}

		public Struct49(uint uint_1, object object_1)
		{
			uint_0 = uint_1;
			object_0 = object_1;
		}

		[Attribute3]
		public uint method_0()
		{
			return uint_0;
		}

		[Attribute3]
		public object method_1()
		{
			return object_0;
		}
	}

	private delegate void Delegate3(Class284 class284_0, Class205 class205_0);

	private static class Class286
	{
		public static Delegate3 delegate3_0;

		public static Delegate3 delegate3_1;

		public static Delegate3 delegate3_2;

		public static Delegate3 delegate3_3;

		public static Delegate3 delegate3_4;

		public static Delegate3 delegate3_5;

		public static Delegate3 delegate3_6;

		public static Delegate3 delegate3_7;

		public static Delegate3 delegate3_8;

		public static Delegate3 delegate3_9;

		public static Delegate3 delegate3_10;

		public static Delegate3 delegate3_11;

		public static Delegate3 delegate3_12;

		public static Delegate3 delegate3_13;

		public static Delegate3 delegate3_14;

		public static Delegate3 delegate3_15;

		public static Delegate3 delegate3_16;

		public static Delegate3 delegate3_17;

		public static Delegate3 delegate3_18;

		public static Delegate3 delegate3_19;

		public static Delegate3 delegate3_20;

		public static Delegate3 delegate3_21;

		public static Delegate3 delegate3_22;

		public static Delegate3 delegate3_23;

		public static Delegate3 delegate3_24;

		public static Delegate3 delegate3_25;

		public static Delegate3 delegate3_26;

		public static Delegate3 delegate3_27;

		public static Delegate3 delegate3_28;

		public static Delegate3 delegate3_29;

		public static Delegate3 delegate3_30;

		public static Delegate3 delegate3_31;

		public static Delegate3 delegate3_32;

		public static Delegate3 delegate3_33;

		public static Delegate3 delegate3_34;

		public static Delegate3 delegate3_35;

		public static Delegate3 delegate3_36;

		public static Delegate3 delegate3_37;

		public static Delegate3 delegate3_38;

		public static Delegate3 delegate3_39;

		public static Delegate3 delegate3_40;

		public static Delegate3 delegate3_41;

		public static Delegate3 delegate3_42;

		public static Delegate3 delegate3_43;

		public static Delegate3 delegate3_44;

		public static Delegate3 delegate3_45;

		public static Delegate3 delegate3_46;

		public static Delegate3 delegate3_47;

		public static Delegate3 delegate3_48;

		public static Delegate3 delegate3_49;

		public static Delegate3 delegate3_50;

		public static Delegate3 delegate3_51;

		public static Delegate3 delegate3_52;

		public static Delegate3 delegate3_53;

		public static Delegate3 delegate3_54;

		public static Delegate3 delegate3_55;

		public static Delegate3 delegate3_56;

		public static Delegate3 delegate3_57;

		public static Delegate3 delegate3_58;

		public static Delegate3 delegate3_59;

		public static Delegate3 delegate3_60;

		public static Delegate3 delegate3_61;

		public static Delegate3 delegate3_62;

		public static Delegate3 delegate3_63;

		public static Delegate3 delegate3_64;

		public static Delegate3 delegate3_65;

		public static Delegate3 delegate3_66;

		public static Delegate3 delegate3_67;

		public static Delegate3 delegate3_68;

		public static Delegate3 delegate3_69;

		public static Delegate3 delegate3_70;

		public static Delegate3 delegate3_71;

		public static Delegate3 delegate3_72;

		public static Delegate3 delegate3_73;

		public static Delegate3 delegate3_74;

		public static Delegate3 delegate3_75;

		public static Delegate3 delegate3_76;

		public static Delegate3 delegate3_77;

		public static Delegate3 delegate3_78;

		public static Delegate3 delegate3_79;

		public static Delegate3 delegate3_80;

		public static Delegate3 delegate3_81;

		public static Delegate3 delegate3_82;

		public static Delegate3 delegate3_83;

		public static Delegate3 delegate3_84;

		public static Delegate3 delegate3_85;

		public static Delegate3 delegate3_86;

		public static Delegate3 delegate3_87;

		public static Delegate3 delegate3_88;

		public static Delegate3 delegate3_89;

		public static Delegate3 delegate3_90;

		public static Delegate3 delegate3_91;

		public static Delegate3 delegate3_92;

		public static Delegate3 delegate3_93;

		public static Delegate3 delegate3_94;

		public static Delegate3 delegate3_95;

		public static Delegate3 delegate3_96;

		public static Delegate3 delegate3_97;

		public static Delegate3 delegate3_98;

		public static Delegate3 delegate3_99;

		public static Delegate3 delegate3_100;

		public static Delegate3 delegate3_101;

		public static Delegate3 delegate3_102;

		public static Delegate3 delegate3_103;

		public static Delegate3 delegate3_104;

		public static Delegate3 delegate3_105;

		public static Delegate3 delegate3_106;

		public static Delegate3 delegate3_107;

		public static Delegate3 delegate3_108;

		public static Delegate3 delegate3_109;

		public static Delegate3 delegate3_110;

		public static Delegate3 delegate3_111;

		public static Delegate3 delegate3_112;

		public static Delegate3 delegate3_113;

		public static Delegate3 delegate3_114;

		public static Delegate3 delegate3_115;

		public static Delegate3 delegate3_116;

		public static Delegate3 delegate3_117;

		public static Delegate3 delegate3_118;

		public static Delegate3 delegate3_119;

		public static Delegate3 delegate3_120;

		public static Delegate3 delegate3_121;

		public static Delegate3 delegate3_122;

		public static Delegate3 delegate3_123;

		public static Delegate3 delegate3_124;

		public static Delegate3 delegate3_125;

		public static Delegate3 delegate3_126;

		public static Delegate3 delegate3_127;

		public static Delegate3 delegate3_128;

		public static Delegate3 delegate3_129;

		public static Delegate3 delegate3_130;

		public static Delegate3 delegate3_131;

		public static Delegate3 delegate3_132;

		public static Delegate3 delegate3_133;

		public static Delegate3 delegate3_134;

		public static Delegate3 delegate3_135;

		public static Delegate3 delegate3_136;

		public static Delegate3 delegate3_137;

		public static Delegate3 delegate3_138;

		public static Delegate3 delegate3_139;

		public static Delegate3 delegate3_140;

		public static Delegate3 delegate3_141;

		public static Delegate3 delegate3_142;

		public static Delegate3 delegate3_143;

		public static Delegate3 delegate3_144;

		public static Delegate3 delegate3_145;

		public static Delegate3 delegate3_146;

		public static Delegate3 delegate3_147;

		public static Delegate3 delegate3_148;

		public static Delegate3 delegate3_149;

		public static Delegate3 delegate3_150;

		public static Delegate3 delegate3_151;

		public static Delegate3 delegate3_152;

		public static Delegate3 delegate3_153;

		public static Delegate3 delegate3_154;

		public static Delegate3 delegate3_155;

		public static Delegate3 delegate3_156;

		public static Delegate3 delegate3_157;

		public static Delegate3 delegate3_158;

		public static Delegate3 delegate3_159;

		public static Delegate3 delegate3_160;

		public static Delegate3 delegate3_161;

		public static Delegate3 delegate3_162;

		public static Delegate3 delegate3_163;

		public static Delegate3 delegate3_164;

		public static Delegate3 delegate3_165;

		public static Delegate3 delegate3_166;

		public static Delegate3 delegate3_167;

		public static Delegate3 delegate3_168;

		public static Delegate3 delegate3_169;

		public static Delegate3 delegate3_170;

		public static Delegate3 delegate3_171;

		public static Delegate3 delegate3_172;

		public static Delegate3 delegate3_173;

		public static Delegate3 delegate3_174;

		public static Delegate3 delegate3_175;

		public static Delegate3 delegate3_176;

		public static Delegate3 delegate3_177;

		public static Delegate3 delegate3_178;

		public static Delegate3 delegate3_179;

		public static Delegate3 delegate3_180;

		public static Delegate3 delegate3_181;

		public static Delegate3 delegate3_182;

		public static Delegate3 delegate3_183;

		public static Delegate3 delegate3_184;

		public static Delegate3 delegate3_185;

		public static Delegate3 delegate3_186;

		public static Delegate3 delegate3_187;

		public static Delegate3 delegate3_188;

		public static Delegate3 delegate3_189;

		public static Delegate3 delegate3_190;

		public static Delegate3 delegate3_191;

		public static Delegate3 delegate3_192;

		public static Delegate3 delegate3_193;

		public static Delegate3 delegate3_194;

		public static Delegate3 delegate3_195;

		public static Delegate3 delegate3_196;

		public static Delegate3 delegate3_197;

		public static Delegate3 delegate3_198;

		public static Delegate3 delegate3_199;

		public static Delegate3 delegate3_200;

		public static Delegate3 delegate3_201;

		public static Delegate3 delegate3_202;

		public static Delegate3 delegate3_203;

		public static Delegate3 delegate3_204;
	}

	private sealed class Class287<T> : IComparer<KeyValuePair<int, T>>
	{
		private readonly Comparison<T> comparison_0;

		public Class287(Comparison<T> comparison_1)
		{
			comparison_0 = comparison_1;
		}

		public int Compare(KeyValuePair<int, T> x, KeyValuePair<int, T> y)
		{
			int num = comparison_0(x.Value, y.Value);
			if (num == 0)
			{
				return y.Key.CompareTo(x.Key);
			}
			return num;
		}
	}

	private struct Struct50 : IEquatable<Struct50>
	{
		private readonly MethodBase methodBase_0;

		private readonly bool bool_0;

		public Struct50(MethodBase methodBase_1, bool bool_1)
		{
			methodBase_0 = methodBase_1;
			bool_0 = bool_1;
		}

		[Attribute3]
		public MethodBase method_0()
		{
			return methodBase_0;
		}

		[Attribute3]
		public bool method_1()
		{
			return bool_0;
		}

		public override int GetHashCode()
		{
			return method_0().GetHashCode() ^ method_1().GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj is Struct50 other)
			{
				return Equals(other);
			}
			return false;
		}

		public bool Equals(Struct50 other)
		{
			if (method_0() == other.method_0())
			{
				return method_1() == other.method_1();
			}
			return false;
		}
	}

	private static class Class288
	{
		private static readonly Dictionary<MethodBase, MethodInfo> dictionary_0 = new Dictionary<MethodBase, MethodInfo>();

		public static MethodBase smethod_0(Class284 class284_0, Class192 class192_0, MethodBase methodBase_0, bool bool_0)
		{
			lock (dictionary_0)
			{
				if (dictionary_0.TryGetValue(methodBase_0, out var value))
				{
					return value;
				}
				Type returnType = ((!(methodBase_0 is MethodInfo methodInfo)) ? type_9 : methodInfo.ReturnType);
				ParameterInfo[] parameters = methodBase_0.GetParameters();
				Type[] array;
				if (methodBase_0.IsStatic)
				{
					array = new Type[parameters.Length];
					for (int i = 0; i < parameters.Length; i++)
					{
						array[i] = parameters[i].ParameterType;
					}
				}
				else
				{
					array = new Type[parameters.Length + 1];
					Type type = methodBase_0.DeclaringType;
					if (type.IsValueType)
					{
						type = type.MakeByRefType();
						bool_0 = false;
					}
					array[0] = type;
					for (int j = 0; j < parameters.Length; j++)
					{
						array[j + 1] = parameters[j].ParameterType;
					}
				}
				string empty = string.Empty;
				if (value == null)
				{
					value = new DynamicMethod(empty, returnType, array, class284_0.method_76(class192_0.method_6(), bool_2: true), skipVisibility: true);
				}
				ILGenerator iLGenerator = ((DynamicMethod)value).GetILGenerator();
				for (int k = 0; k < array.Length; k++)
				{
					iLGenerator.Emit(OpCodes.Ldarg, k);
				}
				if (methodBase_0 is ConstructorInfo con)
				{
					iLGenerator.Emit(bool_0 ? OpCodes.Callvirt : OpCodes.Call, con);
				}
				else
				{
					iLGenerator.Emit(bool_0 ? OpCodes.Callvirt : OpCodes.Call, (MethodInfo)methodBase_0);
				}
				iLGenerator.Emit(OpCodes.Ret);
				dictionary_0.Add(methodBase_0, value);
				return value;
			}
		}
	}

	private static class Class289
	{
		private delegate void Delegate4<in T, in U, in V>(T gparam_0, U gparam_1, V gparam_2);

		private delegate T8 Delegate5<in T, in U, in V, in W, in X, in Y, in Z, in T7, out T8>(T gparam_0, U gparam_1, V gparam_2, W gparam_3, X gparam_4, Y gparam_5, Z gparam_6, T7 gparam_7);

		private delegate void Delegate6<in T, in U, in V, in W, in X, in Y, in Z, in T7, in T8>(T gparam_0, U gparam_1, V gparam_2, W gparam_3, X gparam_4, Y gparam_5, Z gparam_6, T7 gparam_7, T8 gparam_8);

		private delegate void Delegate7<in T, in U, in V, in W>(T gparam_0, U gparam_1, V gparam_2, W gparam_3);

		private delegate U Delegate8<in T, out U>(T gparam_0);

		private delegate Y Delegate9<in T, in U, in V, in W, in X, out Y>(T gparam_0, U gparam_1, V gparam_2, W gparam_3, X gparam_4);

		private delegate void Delegate10();

		private delegate void Delegate11<in T>(T gparam_0);

		private delegate void Delegate12<in T, in U>(T gparam_0, U gparam_1);

		private delegate T9 Delegate13<in T, in U, in V, in W, in X, in Y, in Z, in T7, in T8, out T9>(T gparam_0, U gparam_1, V gparam_2, W gparam_3, X gparam_4, Y gparam_5, Z gparam_6, T7 gparam_7, T8 gparam_8);

		private delegate Z Delegate14<in T, in U, in V, in W, in X, in Y, out Z>(T gparam_0, U gparam_1, V gparam_2, W gparam_3, X gparam_4, Y gparam_5);

		private delegate W Delegate15<in T, in U, in V, out W>(T gparam_0, U gparam_1, V gparam_2);

		private delegate void Delegate16<in T, in U, in V, in W, in X, in Y>(T gparam_0, U gparam_1, V gparam_2, W gparam_3, X gparam_4, Y gparam_5);

		private delegate void Delegate17<in T, in U, in V, in W, in X, in Y, in Z>(T gparam_0, U gparam_1, V gparam_2, W gparam_3, X gparam_4, Y gparam_5, Z gparam_6);

		private delegate T7 Delegate18<in T, in U, in V, in W, in X, in Y, in Z, out T7>(T gparam_0, U gparam_1, V gparam_2, W gparam_3, X gparam_4, Y gparam_5, Z gparam_6);

		private delegate void Delegate19<in T, in U, in V, in W, in X>(T gparam_0, U gparam_1, V gparam_2, W gparam_3, X gparam_4);

		private delegate T Delegate20<out T>();

		private delegate void Delegate21<in T, in U, in V, in W, in X, in Y, in Z, in T7>(T gparam_0, U gparam_1, V gparam_2, W gparam_3, X gparam_4, Y gparam_5, Z gparam_6, T7 gparam_7);

		private delegate X Delegate22<in T, in U, in V, in W, out X>(T gparam_0, U gparam_1, V gparam_2, W gparam_3);

		private delegate V Delegate23<in T, in U, out V>(T gparam_0, U gparam_1);

		private static readonly Dictionary<MethodBase, KeyValuePair<Type, MethodInfo>> dictionary_0 = new Dictionary<MethodBase, KeyValuePair<Type, MethodInfo>>();

		public static object smethod_0(object object_0, MethodBase methodBase_0, out MethodInfo methodInfo_0)
		{
			KeyValuePair<Type, MethodInfo> keyValuePair = smethod_1(methodBase_0);
			Delegate result = (Delegate)Activator.CreateInstance(keyValuePair.Key, object_0, methodBase_0.MethodHandle.GetFunctionPointer());
			methodInfo_0 = keyValuePair.Value;
			return result;
		}

		private static KeyValuePair<Type, MethodInfo> smethod_1(MethodBase methodBase_0)
		{
			lock (dictionary_0)
			{
				if (dictionary_0.TryGetValue(methodBase_0, out var value))
				{
					return value;
				}
				MethodInfo obj = methodBase_0 as MethodInfo;
				object obj2;
				if ((object)obj == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = obj.ReturnType;
					if (obj2 != null)
					{
						goto IL_0046;
					}
				}
				obj2 = type_9;
				goto IL_0046;
				IL_0046:
				Type type = (Type)obj2;
				bool flag = type != type_9;
				ParameterInfo[] parameters = methodBase_0.GetParameters();
				if (parameters.Length > 9)
				{
					throw new Exception(string.Format(Class439.smethod_0(-435408247), parameters.Length));
				}
				Type[] array = new Type[parameters.Length + (flag ? 1 : 0)];
				int num = 0;
				Type obj3;
				while (true)
				{
					if (num < parameters.Length)
					{
						Type parameterType = parameters[num].ParameterType;
						if (!parameterType.IsByRef && !parameterType.IsPointer)
						{
							array[num] = parameterType;
							num++;
							continue;
						}
						throw new Exception(Class439.smethod_0(-435408289));
					}
					if (flag)
					{
						array[array.Length - 1] = type;
					}
					obj3 = (flag ? smethod_2(array) : smethod_3(array));
					break;
				}
				Type type2 = obj3;
				MethodInfo method = type2.GetMethod(Class439.smethod_0(-435407378));
				value = new KeyValuePair<Type, MethodInfo>(type2, method);
				dictionary_0.Add(methodBase_0, value);
				return value;
			}
		}

		private static Type smethod_2(Type[] type_0)
		{
			return type_0.Length switch
			{
				1 => typeof(Delegate20<>).MakeGenericType(type_0), 
				2 => typeof(Delegate8<, >).MakeGenericType(type_0), 
				3 => typeof(Delegate23<, , >).MakeGenericType(type_0), 
				4 => typeof(Delegate15<, , , >).MakeGenericType(type_0), 
				5 => typeof(Delegate22<, , , , >).MakeGenericType(type_0), 
				6 => typeof(Delegate9<, , , , , >).MakeGenericType(type_0), 
				7 => typeof(Delegate14<, , , , , , >).MakeGenericType(type_0), 
				8 => typeof(Delegate18<, , , , , , , >).MakeGenericType(type_0), 
				9 => typeof(Delegate5<, , , , , , , , >).MakeGenericType(type_0), 
				10 => typeof(Delegate13<, , , , , , , , , >).MakeGenericType(type_0), 
				_ => null, 
			};
		}

		private static Type smethod_3(Type[] type_0)
		{
			return type_0.Length switch
			{
				0 => typeof(Delegate10), 
				1 => typeof(Delegate11<>).MakeGenericType(type_0), 
				2 => typeof(Delegate12<, >).MakeGenericType(type_0), 
				3 => typeof(Delegate4<, , >).MakeGenericType(type_0), 
				4 => typeof(Delegate7<, , , >).MakeGenericType(type_0), 
				5 => typeof(Delegate19<, , , , >).MakeGenericType(type_0), 
				6 => typeof(Delegate16<, , , , , >).MakeGenericType(type_0), 
				7 => typeof(Delegate17<, , , , , , >).MakeGenericType(type_0), 
				8 => typeof(Delegate21<, , , , , , , >).MakeGenericType(type_0), 
				9 => typeof(Delegate6<, , , , , , , , >).MakeGenericType(type_0), 
				_ => null, 
			};
		}
	}

	private sealed class Class290
	{
		private string string_0;

		private Type type_0;

		public string method_0()
		{
			return string_0;
		}

		public void method_1(string string_1)
		{
			string_0 = string_1;
		}

		public Type method_2()
		{
			return type_0;
		}

		public void method_3(Type type_1)
		{
			type_0 = type_1;
		}
	}

	private sealed class Class291 : IDisposable
	{
		public Class270 class270_0;

		public Class351 class351_0;

		public Class443 class443_0;

		public long long_0;

		public void Dispose()
		{
			IDisposable disposable = class351_0;
			if (disposable != null)
			{
				disposable.Dispose();
				disposable = null;
			}
			if (class443_0 != null)
			{
				class443_0.Dispose();
				class443_0 = null;
			}
		}
	}

	private delegate object Delegate24(object object_0, object[] object_1);

	[Serializable]
	private sealed class Class292
	{
		public static readonly Class292 class292_0 = new Class292();

		public static Comparison<Class317> comparison_0;

		internal int method_0(Class317 class317_0, Class317 class317_1)
		{
			if (class317_0.method_6() == class317_1.method_6())
			{
				return class317_1.method_8().CompareTo(class317_0.method_8());
			}
			return class317_0.method_6().CompareTo(class317_1.method_6());
		}
	}

	private sealed class Class293
	{
	}

	private struct Struct51
	{
		public bool bool_0;
	}

	private static readonly Dictionary<Struct50, Delegate24> dictionary_0 = new Dictionary<Struct50, Delegate24>(256);

	private static readonly Dictionary<MethodBase, int> dictionary_1 = new Dictionary<MethodBase, int>(256);

	private readonly Stack<Struct49> stack_0 = new Stack<Struct49>();

	private Class351 class351_0;

	private Type[] type_0;

	private Class205 class205_0;

	private static Type type_1 = typeof(IntPtr);

	private static Type type_2 = typeof(object[]);

	private bool bool_0;

	private static readonly Dictionary<int, object> dictionary_2 = new Dictionary<int, object>();

	private static Dictionary<int, Struct48> dictionary_3;

	private static Type type_3 = typeof(MethodBase);

	private Stack<Class291> stack_1;

	private static Type type_4 = typeof(Class293);

	private uint uint_0;

	private object[] object_0;

	private byte[] byte_0;

	private static Type type_5 = typeof(RuntimeHelpers);

	private Class192 class192_0;

	private object object_1;

	private Class205 class205_1;

	private Class351 class351_1;

	private static Type type_6 = typeof(Assembly);

	private Class205[] class205_2;

	private Class317[] class317_0;

	private Class205[] class205_3;

	private uint? nullable_0;

	private Type type_7;

	private bool bool_1;

	private static readonly Dictionary<MethodBase, object> dictionary_4 = new Dictionary<MethodBase, object>();

	private long long_0;

	private uint uint_1;

	private readonly Stack<Class205> stack_2 = new Stack<Class205>(16);

	private Stream stream_0;

	private Type[] type_8;

	private uint uint_2;

	private static Type type_9 = typeof(void);

	private readonly Module module_0;

	private readonly Class309 class309_0;

	private static object object_2 = new object();

	public Class284(Class309 class309_1, Module module_1)
	{
		class309_0 = class309_1;
		module_0 = module_1;
		method_11();
	}

	public Class284(Class309 class309_1)
		: this(class309_1, typeof(Class284).Module)
	{
	}

	private void method_0(bool bool_2)
	{
		Class205 class205_ = method_4();
		Class205 class205_2 = method_4();
		method_59(smethod_169(class205_2, class205_, bool_2));
	}

	private void method_1(int int_0)
	{
		method_59(class205_2[int_0].vmethod_3());
	}

	[Conditional("DEBUG")]
	public static void smethod_0(string string_0)
	{
	}

	private static void smethod_1(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		Class205 class205_6 = class284_0.method_4();
		class284_0.method_59(new Class228(smethod_159(class205_6, class205_5) ? 1 : 0));
	}

	private void method_2(Stream stream_1, string string_0)
	{
		method_66(stream_1, 0L, string_0);
	}

	private static void smethod_2(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		uint num = @class.method_0() switch
		{
			19 => (uint)Convert.ToInt64(@class.vmethod_0()), 
			13 => (uint)((Class232)@class).method_3(), 
			1 => (uint)((Class228)@class).method_3(), 
			_ => throw new InvalidOperationException(), 
		};
		Class228[] array = (Class228[])((Class216)class205_4).method_3();
		if (num < array.Length)
		{
			uint uint_ = (uint)array[num].method_3();
			class284_0.method_81(uint_);
		}
	}

	private void method_3()
	{
		bool_0 = true;
	}

	private Class205 method_4()
	{
		Class205 @class = class205_0;
		if (@class != null)
		{
			class205_0 = class205_1;
			class205_1 = null;
			return @class;
		}
		return stack_2.Pop();
	}

	private Stack<Class291> method_5()
	{
		Stack<Class291> stack = stack_1;
		if (stack == null)
		{
			stack = (stack_1 = new Stack<Class291>());
			stack.Push(new Class291
			{
				class351_0 = class351_1,
				class443_0 = class351_1.method_0(),
				long_0 = long_0
			});
		}
		return stack;
	}

	[Attribute1(2)]
	private bool method_6([Attribute2(1)] MethodBase methodBase_0, object object_3, ref object object_4, [Attribute2(new byte[] { 1, 2 })] object[] object_5)
	{
		Type declaringType = methodBase_0.DeclaringType;
		if (declaringType == null)
		{
			return false;
		}
		if (Class548.smethod_0(declaringType))
		{
			string name = methodBase_0.Name;
			if (name.Equals(Class439.smethod_0(-435407188), StringComparison.Ordinal))
			{
				object_4 = object_3 != null;
			}
			else if (name.Equals(Class439.smethod_0(-435407181), StringComparison.Ordinal))
			{
				if (object_3 == null)
				{
					return ((bool?)null).Value;
				}
				object_4 = object_3;
			}
			else if (name.Equals(Class439.smethod_0(-435407229), StringComparison.Ordinal))
			{
				switch (object_5.Length)
				{
				case 0:
					object_4 = object_3;
					break;
				case 1:
					if (object_3 != null)
					{
						object_4 = object_3;
					}
					else
					{
						object_4 = object_5[0];
					}
					break;
				default:
					return false;
				}
			}
			else
			{
				if (object_3 != null || methodBase_0.IsStatic)
				{
					return false;
				}
				object_4 = null;
			}
			return true;
		}
		if (declaringType == type_6)
		{
			string name2 = methodBase_0.Name;
			if (name2.Equals(Class439.smethod_0(-435407253), StringComparison.Ordinal))
			{
				object_4 = Class548.assembly_0;
				return true;
			}
			if (object_0 != null && name2.Equals(Class439.smethod_0(-435407242), StringComparison.Ordinal))
			{
				object[] array = object_0;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] is Assembly assembly)
					{
						object_4 = assembly;
						return true;
					}
				}
			}
		}
		else if (declaringType == type_3)
		{
			if (methodBase_0.Name.Equals(Class439.smethod_0(-435407265), StringComparison.Ordinal))
			{
				if (object_0 != null)
				{
					object[] array = object_0;
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] is MethodBase methodBase)
						{
							object_4 = methodBase;
							return true;
						}
					}
				}
				object_4 = MethodBase.GetCurrentMethod();
				return true;
			}
		}
		else if (declaringType.IsArray && declaringType.GetArrayRank() >= 2)
		{
			return method_57(methodBase_0, object_3, ref object_4, object_5);
		}
		return false;
	}

	private static void smethod_3(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		class284_0.method_59(new Class228(checked(@class.method_0() switch
		{
			1 => (byte)(uint)((Class228)@class).method_3(), 
			0 => (IntPtr.Size != 4) ? ((byte)(ulong)(long)((Class218)@class).method_3()) : ((byte)(uint)(int)((Class218)@class).method_3()), 
			19 => (byte)Convert.ToUInt64(((Class220)@class).method_3()), 
			13 => (byte)(ulong)((Class232)@class).method_3(), 
			8 => (byte)((Class227)@class).method_3(), 
			_ => throw new InvalidOperationException(), 
		})));
	}

	private static void smethod_4(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_40(bool_2: true, bool_3: true);
	}

	private static void smethod_5(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_85(Class548.type_0);
	}

	private static void smethod_6(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_53(2);
	}

	private static void smethod_7(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_85(typeof(long));
	}

	private static void smethod_8(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_74(bool_2: false);
	}

	private static void smethod_9(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_38(((Class231)class205_4).method_3());
	}

	private static Class205 smethod_10(Class205 class205_4, Class205 class205_5, bool bool_2, bool bool_3)
	{
		if (!bool_3)
		{
			long num = ((Class232)class205_4).method_3();
			long num2 = ((Class232)class205_5).method_3();
			long long_ = ((!bool_2) ? (num + num2) : checked(num + num2));
			return new Class232(long_);
		}
		ulong num3 = (ulong)((Class232)class205_4).method_3();
		ulong num4 = (ulong)((Class232)class205_5).method_3();
		ulong long_2 = ((!bool_2) ? (num3 + num4) : checked(num3 + num4));
		return new Class232((long)long_2);
	}

	private static void smethod_11(Class284 class284_0, Class205 class205_4)
	{
		throw new NotSupportedException(Class439.smethod_0(-435407754));
	}

	private static void smethod_12(Exception exception_0)
	{
		ExceptionDispatchInfo.Capture(exception_0).Throw();
	}

	private static Delegate24 smethod_13(MethodBase methodBase_0, bool bool_2)
	{
		DynamicMethod dynamicMethod = null;
		if (dynamicMethod == null)
		{
			dynamicMethod = new DynamicMethod(string.Empty, Class548.type_0, new Type[2]
			{
				Class548.type_0,
				type_2
			}, typeof(Class284).Module, skipVisibility: true);
		}
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		ParameterInfo[] parameters = methodBase_0.GetParameters();
		Type[] array = new Type[parameters.Length];
		bool flag = false;
		for (int i = 0; i < parameters.Length; i++)
		{
			Type type = parameters[i].ParameterType;
			if (type.IsByRef)
			{
				flag = true;
				type = type.GetElementType();
			}
			array[i] = type;
		}
		LocalBuilder[] array2 = new LocalBuilder[array.Length];
		if (array2.Length != 0)
		{
			dynamicMethod.InitLocals = true;
		}
		for (int j = 0; j < array.Length; j++)
		{
			array2[j] = iLGenerator.DeclareLocal(array[j]);
		}
		for (int k = 0; k < array.Length; k++)
		{
			iLGenerator.Emit(OpCodes.Ldarg_1);
			smethod_156(iLGenerator, k);
			iLGenerator.Emit(OpCodes.Ldelem_Ref);
			smethod_117(iLGenerator, array[k]);
			iLGenerator.Emit(OpCodes.Stloc, array2[k]);
		}
		if (flag)
		{
			iLGenerator.BeginExceptionBlock();
		}
		if (!methodBase_0.IsStatic && !methodBase_0.IsConstructor)
		{
			iLGenerator.Emit(OpCodes.Ldarg_0);
			Type declaringType = methodBase_0.DeclaringType;
			if (declaringType.IsValueType)
			{
				iLGenerator.Emit(OpCodes.Unbox, declaringType);
				bool_2 = false;
			}
			else
			{
				smethod_210(iLGenerator, declaringType);
			}
		}
		for (int l = 0; l < array.Length; l++)
		{
			if (parameters[l].ParameterType.IsByRef)
			{
				iLGenerator.Emit(OpCodes.Ldloca_S, array2[l]);
			}
			else
			{
				iLGenerator.Emit(OpCodes.Ldloc, array2[l]);
			}
		}
		if (methodBase_0.IsConstructor)
		{
			iLGenerator.Emit(OpCodes.Newobj, (ConstructorInfo)methodBase_0);
			smethod_232(iLGenerator, methodBase_0.DeclaringType);
		}
		else
		{
			MethodInfo methodInfo = (MethodInfo)methodBase_0;
			if (bool_2 && !methodBase_0.IsStatic)
			{
				iLGenerator.EmitCall(OpCodes.Callvirt, methodInfo, null);
			}
			else
			{
				iLGenerator.EmitCall(OpCodes.Call, methodInfo, null);
			}
			if (methodInfo.ReturnType == type_9)
			{
				iLGenerator.Emit(OpCodes.Ldnull);
			}
			else
			{
				smethod_232(iLGenerator, methodInfo.ReturnType);
			}
		}
		if (flag)
		{
			LocalBuilder local = iLGenerator.DeclareLocal(Class548.type_0);
			iLGenerator.Emit(OpCodes.Stloc, local);
			iLGenerator.BeginFinallyBlock();
			for (int m = 0; m < array.Length; m++)
			{
				if (parameters[m].ParameterType.IsByRef)
				{
					iLGenerator.Emit(OpCodes.Ldarg_1);
					smethod_156(iLGenerator, m);
					iLGenerator.Emit(OpCodes.Ldloc, array2[m]);
					if (array2[m].LocalType.IsValueType || Class548.smethod_1(array2[m].LocalType).IsGenericParameter)
					{
						iLGenerator.Emit(OpCodes.Box, array2[m].LocalType);
					}
					iLGenerator.Emit(OpCodes.Stelem_Ref);
				}
			}
			iLGenerator.EndExceptionBlock();
			iLGenerator.Emit(OpCodes.Ldloc, local);
		}
		iLGenerator.Emit(OpCodes.Ret);
		return (Delegate24)dynamicMethod.CreateDelegate(typeof(Delegate24));
	}

	private static void smethod_14(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		if (smethod_120(class284_0.method_4(), class205_5))
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private static void smethod_15(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_85(typeof(uint));
	}

	private static void smethod_16(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_21(class205_4);
	}

	private bool method_7(Class212 class212_0)
	{
		if (!class212_0.method_5().IsInitOnly)
		{
			return true;
		}
		if (class212_0.method_5().IsStatic != class192_0.method_12())
		{
			return false;
		}
		if (class192_0.method_12() && class192_0.method_4() != Class439.smethod_0(-435406749))
		{
			return false;
		}
		Type type = class212_0.method_5().DeclaringType;
		if (type.IsGenericType)
		{
			type = type.GetGenericTypeDefinition();
		}
		return method_76(class192_0.method_6(), bool_2: true) == type;
	}

	private static void smethod_17(Class284 class284_0, Class205 class205_4)
	{
		MethodBase methodBase_ = ((Class225)class284_0.method_4()).method_3();
		class284_0.method_44(methodBase_, bool_2: false);
	}

	private static void smethod_18(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_0(bool_2: true);
	}

	private Class205 method_8(Class205 class205_4, Class205 class205_5)
	{
		if (class205_4.method_0() == 1)
		{
			if (class205_5.method_0() == 1)
			{
				int num = ((Class228)class205_4).method_3();
				int num2 = ((Class228)class205_5).method_3();
				return new Class228(num << num2);
			}
			if (class205_5.method_0() == 19)
			{
				return method_8(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())));
			}
		}
		if (class205_4.method_0() == 13)
		{
			if (class205_5.method_0() == 1)
			{
				long num3 = ((Class232)class205_4).method_3();
				int num4 = ((Class228)class205_5).method_3();
				return new Class232(num3 << num4);
			}
			if (class205_5.method_0() == 19)
			{
				return method_8(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())));
			}
		}
		if (class205_4.method_0() == 19)
		{
			Type underlyingType = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
			if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
			{
				return method_8(new Class228(Convert.ToInt32(class205_4.vmethod_0())), class205_5);
			}
			return method_8(new Class232(Convert.ToInt64(class205_4.vmethod_0())), class205_5);
		}
		throw new InvalidOperationException();
	}

	private Class192 method_9(Class351 class351_2)
	{
		Class192 @class = new Class192();
		@class.method_3(method_17(class351_2));
		@class.method_1(method_28(class351_2));
		@class.method_9(class351_2.method_19());
		@class.method_11(class351_2.method_6());
		@class.method_7(class351_2.method_19());
		@class.method_5(class351_2.method_9());
		return @class;
	}

	private static void smethod_19(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_33(((Class231)class205_4).method_3());
	}

	private void method_10()
	{
		class205_0 = null;
		class205_1 = null;
		stack_2.Clear();
	}

	private static object smethod_20(MethodBase methodBase_0, object object_3, object[] object_4, bool bool_2)
	{
		Struct50 struct50_ = new Struct50(methodBase_0, bool_2);
		Delegate24 @delegate = smethod_50(struct50_);
		if (@delegate == null)
		{
			bool flag;
			lock (dictionary_1)
			{
				dictionary_1.TryGetValue(methodBase_0, out var value);
				if (!(flag = value >= 50))
				{
					dictionary_1[methodBase_0] = value + 1;
				}
			}
			if (!(flag = flag || (!bool_2 && object_3 == null && !methodBase_0.IsStatic && !methodBase_0.IsConstructor) || smethod_54(methodBase_0) || (methodBase_0.CallingConvention & CallingConventions.Any) == CallingConventions.VarArgs))
			{
				return smethod_227(methodBase_0, object_3, object_4);
			}
			@delegate = smethod_164(struct50_);
			lock (dictionary_1)
			{
				dictionary_1.Remove(methodBase_0);
			}
		}
		return @delegate(object_3, object_4);
	}

	private static void smethod_21(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		double double_ = @class.method_0() switch
		{
			19 => Convert.ToUInt64(((Class220)@class).method_3()), 
			13 => (ulong)((Class232)@class).method_3(), 
			1 => (uint)((Class228)@class).method_3(), 
			_ => throw new InvalidOperationException(), 
		};
		Class227 class2 = new Class227();
		class2.method_4(double_);
		class284_0.method_59(class2);
	}

	private void method_11()
	{
		if (!class309_0.method_0())
		{
			lock (class309_0)
			{
				if (!class309_0.method_0())
				{
					dictionary_3 = smethod_49(class309_0);
					method_73();
					class309_0.method_1(bool_1: true);
				}
			}
		}
		if (dictionary_3 == null)
		{
			dictionary_3 = smethod_49(class309_0);
		}
	}

	private static bool smethod_22()
	{
		return false;
	}

	private static void smethod_23(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_3();
	}

	private static Class205 smethod_24(Class205 class205_4, Class205 class205_5, bool bool_2, bool bool_3)
	{
		if (!bool_3)
		{
			long num = ((Class232)class205_4).method_3();
			long num2 = ((Class232)class205_5).method_3();
			long long_ = ((!bool_2) ? (num * num2) : checked(num * num2));
			return new Class232(long_);
		}
		ulong num3 = (ulong)((Class232)class205_4).method_3();
		ulong num4 = (ulong)((Class232)class205_5).method_3();
		ulong long_2 = ((!bool_2) ? (num3 * num4) : checked(num3 * num4));
		return new Class232((long)long_2);
	}

	private static void smethod_25(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_88(bool_2: false);
	}

	private static void smethod_26(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_85(typeof(byte));
	}

	private static void smethod_27(Class284 class284_0, Class205 class205_4)
	{
		throw new NotSupportedException(Class439.smethod_0(-435407735));
	}

	private static void smethod_28(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_23(typeof(double));
	}

	private static void smethod_29(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_101(bool_2: false, bool_3: false);
	}

	private static void smethod_30(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_16(bool_2: false);
	}

	private static void smethod_31(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_67(bool_2: false);
	}

	private static void smethod_32(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_94(class205_4);
	}

	private static bool smethod_33()
	{
		return false;
	}

	private bool method_12()
	{
		if (class205_0 == null)
		{
			return stack_2.Count != 0;
		}
		return true;
	}

	private static void smethod_34(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_35(typeof(short));
	}

	private void method_13(Class291 class291_0)
	{
		class351_1 = class291_0.class351_0;
		long_0 = class291_0.long_0;
	}

	private static void smethod_35(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_0(bool_2: false);
	}

	private Class0 method_14(Class351 class351_2)
	{
		Class0 @class = new Class0();
		@class.method_1(class351_2.method_19());
		return @class;
	}

	private static void smethod_36(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_89(bool_2: true);
	}

	private static void smethod_37(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_59(class205_4);
	}

	private static void smethod_38(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_77();
	}

	private static void smethod_39(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		checked
		{
			class284_0.method_59(new Class232(@class.method_0() switch
			{
				1 => unchecked((uint)((Class228)@class).method_3()), 
				0 => (IntPtr.Size != 4) ? ((long)(ulong)(long)((Class218)@class).method_3()) : unchecked((uint)(int)((Class218)@class).method_3()), 
				19 => (long)Convert.ToUInt64(((Class220)@class).method_3()), 
				13 => (long)(ulong)((Class232)@class).method_3(), 
				8 => (long)((Class227)@class).method_3(), 
				_ => throw new InvalidOperationException(), 
			}));
		}
	}

	private static void smethod_40(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_35(Class548.type_0);
	}

	private static void smethod_41(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_77();
	}

	private static Exception smethod_42(string string_0, string string_1)
	{
		return new TypeLoadException(smethod_247(Class439.smethod_0(-435407864) + string_0 + Class439.smethod_0(-435406868), Class439.smethod_0(-435407322) + string_1 + Class439.smethod_0(-435406868)));
	}

	private static void smethod_43(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Type type_ = class284_0.method_76(int_, bool_2: true);
		class284_0.method_23(type_);
	}

	private static void smethod_44(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_74(bool_2: true);
	}

	private static void smethod_45(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		if (smethod_57(class284_0.method_4(), class205_5))
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private static void smethod_46(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		class284_0.method_20(@class.vmethod_0());
	}

	private static object smethod_47(MethodBase methodBase_0, object object_3, object[] object_4, bool bool_2)
	{
		if (!Class285.bool_0)
		{
			return smethod_227(methodBase_0, object_3, object_4);
		}
		return smethod_20(methodBase_0, object_3, object_4, bool_2);
	}

	private void method_15(bool bool_2)
	{
		Class205 @class = method_4();
		method_59(new Class232(@class.method_0() switch
		{
			8 => (long)((!bool_2) ? ((ulong)((Class227)@class).method_3()) : checked((ulong)((Class227)@class).method_3())), 
			1 => (!bool_2) ? ((uint)((Class228)@class).method_3()) : checked((uint)((Class228)@class).method_3()), 
			0 => (IntPtr.Size != 4) ? ((!bool_2) ? ((long)((Class218)@class).method_3()) : ((long)checked((ulong)(long)((Class218)@class).method_3()))) : ((!bool_2) ? ((uint)(int)((Class218)@class).method_3()) : checked((uint)(int)((Class218)@class).method_3())), 
			20 => (long)((UIntPtr.Size != 4) ? ((!bool_2) ? ((ulong)((Class229)@class).method_3()) : ((ulong)((Class229)@class).method_3())) : ((!bool_2) ? ((uint)((Class229)@class).method_3()) : ((uint)((Class229)@class).method_3()))), 
			19 => (long)((!bool_2) ? Convert.ToUInt64(((Class220)@class).method_3()) : Convert.ToUInt64(((Class220)@class).method_3())), 
			13 => (!bool_2) ? ((Class232)@class).method_3() : ((long)checked((ulong)((Class232)@class).method_3())), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	private void method_16(bool bool_2)
	{
		Class205 class205_ = method_4();
		Class205 class205_2 = method_4();
		method_59(method_84(class205_2, class205_, bool_2));
	}

	private static void smethod_48(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		if (smethod_145(class284_0.method_4(), class205_5))
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private static Dictionary<int, Struct48> smethod_49(Class309 class309_1)
	{
		return new Dictionary<int, Struct48>(256)
		{
			{
				class309_1.struct31_201.method_0(),
				new Struct48(class309_1.struct31_201, smethod_207)
			},
			{
				class309_1.struct31_98.method_0(),
				new Struct48(class309_1.struct31_98, smethod_119)
			},
			{
				class309_1.struct31_40.method_0(),
				new Struct48(class309_1.struct31_40, smethod_91)
			},
			{
				class309_1.struct31_106.method_0(),
				new Struct48(class309_1.struct31_106, smethod_6)
			},
			{
				class309_1.struct31_32.method_0(),
				new Struct48(class309_1.struct31_32, smethod_186)
			},
			{
				class309_1.struct31_38.method_0(),
				new Struct48(class309_1.struct31_38, smethod_84)
			},
			{
				class309_1.struct31_136.method_0(),
				new Struct48(class309_1.struct31_136, smethod_45)
			},
			{
				class309_1.struct31_60.method_0(),
				new Struct48(class309_1.struct31_60, smethod_44)
			},
			{
				class309_1.struct31_210.method_0(),
				new Struct48(class309_1.struct31_210, smethod_90)
			},
			{
				class309_1.struct31_12.method_0(),
				new Struct48(class309_1.struct31_12, smethod_66)
			},
			{
				class309_1.struct31_161.method_0(),
				new Struct48(class309_1.struct31_161, smethod_199)
			},
			{
				class309_1.struct31_51.method_0(),
				new Struct48(class309_1.struct31_51, smethod_105)
			},
			{
				class309_1.struct31_3.method_0(),
				new Struct48(class309_1.struct31_3, smethod_115)
			},
			{
				class309_1.struct31_16.method_0(),
				new Struct48(class309_1.struct31_16, smethod_9)
			},
			{
				class309_1.struct31_207.method_0(),
				new Struct48(class309_1.struct31_207, smethod_241)
			},
			{
				class309_1.struct31_199.method_0(),
				new Struct48(class309_1.struct31_199, smethod_205)
			},
			{
				class309_1.struct31_160.method_0(),
				new Struct48(class309_1.struct31_160, smethod_180)
			},
			{
				class309_1.struct31_58.method_0(),
				new Struct48(class309_1.struct31_58, smethod_21)
			},
			{
				class309_1.struct31_125.method_0(),
				new Struct48(class309_1.struct31_125, smethod_108)
			},
			{
				class309_1.struct31_95.method_0(),
				new Struct48(class309_1.struct31_95, smethod_133)
			},
			{
				class309_1.struct31_30.method_0(),
				new Struct48(class309_1.struct31_30, smethod_212)
			},
			{
				class309_1.struct31_203.method_0(),
				new Struct48(class309_1.struct31_203, smethod_62)
			},
			{
				class309_1.struct31_17.method_0(),
				new Struct48(class309_1.struct31_17, smethod_222)
			},
			{
				class309_1.struct31_127.method_0(),
				new Struct48(class309_1.struct31_127, smethod_123)
			},
			{
				class309_1.struct31_131.method_0(),
				new Struct48(class309_1.struct31_131, smethod_70)
			},
			{
				class309_1.struct31_20.method_0(),
				new Struct48(class309_1.struct31_20, smethod_220)
			},
			{
				class309_1.struct31_13.method_0(),
				new Struct48(class309_1.struct31_13, smethod_17)
			},
			{
				class309_1.struct31_143.method_0(),
				new Struct48(class309_1.struct31_143, smethod_174)
			},
			{
				class309_1.struct31_26.method_0(),
				new Struct48(class309_1.struct31_26, smethod_132)
			},
			{
				class309_1.struct31_141.method_0(),
				new Struct48(class309_1.struct31_141, smethod_39)
			},
			{
				class309_1.struct31_206.method_0(),
				new Struct48(class309_1.struct31_206, smethod_206)
			},
			{
				class309_1.struct31_123.method_0(),
				new Struct48(class309_1.struct31_123, smethod_243)
			},
			{
				class309_1.struct31_120.method_0(),
				new Struct48(class309_1.struct31_120, smethod_25)
			},
			{
				class309_1.struct31_124.method_0(),
				new Struct48(class309_1.struct31_124, smethod_53)
			},
			{
				class309_1.struct31_147.method_0(),
				new Struct48(class309_1.struct31_147, smethod_193)
			},
			{
				class309_1.struct31_181.method_0(),
				new Struct48(class309_1.struct31_181, smethod_226)
			},
			{
				class309_1.struct31_110.method_0(),
				new Struct48(class309_1.struct31_110, smethod_1)
			},
			{
				class309_1.struct31_118.method_0(),
				new Struct48(class309_1.struct31_118, smethod_219)
			},
			{
				class309_1.struct31_175.method_0(),
				new Struct48(class309_1.struct31_175, smethod_218)
			},
			{
				class309_1.struct31_64.method_0(),
				new Struct48(class309_1.struct31_64, smethod_167)
			},
			{
				class309_1.struct31_101.method_0(),
				new Struct48(class309_1.struct31_101, smethod_191)
			},
			{
				class309_1.struct31_111.method_0(),
				new Struct48(class309_1.struct31_111, smethod_201)
			},
			{
				class309_1.struct31_41.method_0(),
				new Struct48(class309_1.struct31_41, smethod_236)
			},
			{
				class309_1.struct31_165.method_0(),
				new Struct48(class309_1.struct31_165, smethod_122)
			},
			{
				class309_1.struct31_92.method_0(),
				new Struct48(class309_1.struct31_92, smethod_87)
			},
			{
				class309_1.struct31_200.method_0(),
				new Struct48(class309_1.struct31_200, smethod_114)
			},
			{
				class309_1.struct31_50.method_0(),
				new Struct48(class309_1.struct31_50, smethod_71)
			},
			{
				class309_1.struct31_205.method_0(),
				new Struct48(class309_1.struct31_205, smethod_165)
			},
			{
				class309_1.struct31_79.method_0(),
				new Struct48(class309_1.struct31_79, smethod_100)
			},
			{
				class309_1.struct31_122.method_0(),
				new Struct48(class309_1.struct31_122, smethod_250)
			},
			{
				class309_1.struct31_113.method_0(),
				new Struct48(class309_1.struct31_113, smethod_129)
			},
			{
				class309_1.struct31_70.method_0(),
				new Struct48(class309_1.struct31_70, smethod_175)
			},
			{
				class309_1.struct31_198.method_0(),
				new Struct48(class309_1.struct31_198, smethod_178)
			},
			{
				class309_1.struct31_149.method_0(),
				new Struct48(class309_1.struct31_149, smethod_203)
			},
			{
				class309_1.struct31_56.method_0(),
				new Struct48(class309_1.struct31_56, smethod_83)
			},
			{
				class309_1.struct31_129.method_0(),
				new Struct48(class309_1.struct31_129, smethod_110)
			},
			{
				class309_1.struct31_174.method_0(),
				new Struct48(class309_1.struct31_174, smethod_18)
			},
			{
				class309_1.struct31_100.method_0(),
				new Struct48(class309_1.struct31_100, smethod_88)
			},
			{
				class309_1.struct31_96.method_0(),
				new Struct48(class309_1.struct31_96, smethod_61)
			},
			{
				class309_1.struct31_66.method_0(),
				new Struct48(class309_1.struct31_66, smethod_112)
			},
			{
				class309_1.struct31_9.method_0(),
				new Struct48(class309_1.struct31_9, smethod_192)
			},
			{
				class309_1.struct31_29.method_0(),
				new Struct48(class309_1.struct31_29, smethod_51)
			},
			{
				class309_1.struct31_169.method_0(),
				new Struct48(class309_1.struct31_169, smethod_76)
			},
			{
				class309_1.struct31_168.method_0(),
				new Struct48(class309_1.struct31_168, smethod_182)
			},
			{
				class309_1.struct31_6.method_0(),
				new Struct48(class309_1.struct31_6, smethod_77)
			},
			{
				class309_1.struct31_52.method_0(),
				new Struct48(class309_1.struct31_52, smethod_146)
			},
			{
				class309_1.struct31_105.method_0(),
				new Struct48(class309_1.struct31_105, smethod_130)
			},
			{
				class309_1.struct31_151.method_0(),
				new Struct48(class309_1.struct31_151, smethod_187)
			},
			{
				class309_1.struct31_211.method_0(),
				new Struct48(class309_1.struct31_211, smethod_141)
			},
			{
				class309_1.struct31_209.method_0(),
				new Struct48(class309_1.struct31_209, smethod_74)
			},
			{
				class309_1.struct31_132.method_0(),
				new Struct48(class309_1.struct31_132, smethod_30)
			},
			{
				class309_1.struct31_104.method_0(),
				new Struct48(class309_1.struct31_104, smethod_37)
			},
			{
				class309_1.struct31_176.method_0(),
				new Struct48(class309_1.struct31_176, smethod_151)
			},
			{
				class309_1.struct31_130.method_0(),
				new Struct48(class309_1.struct31_130, smethod_196)
			},
			{
				class309_1.struct31_183.method_0(),
				new Struct48(class309_1.struct31_183, smethod_160)
			},
			{
				class309_1.struct31_117.method_0(),
				new Struct48(class309_1.struct31_117, smethod_48)
			},
			{
				class309_1.struct31_23.method_0(),
				new Struct48(class309_1.struct31_23, smethod_78)
			},
			{
				class309_1.struct31_148.method_0(),
				new Struct48(class309_1.struct31_148, smethod_3)
			},
			{
				class309_1.struct31_86.method_0(),
				new Struct48(class309_1.struct31_86, smethod_154)
			},
			{
				class309_1.struct31_177.method_0(),
				new Struct48(class309_1.struct31_177, smethod_43)
			},
			{
				class309_1.struct31_85.method_0(),
				new Struct48(class309_1.struct31_85, smethod_67)
			},
			{
				class309_1.struct31_121.method_0(),
				new Struct48(class309_1.struct31_121, smethod_221)
			},
			{
				class309_1.struct31_167.method_0(),
				new Struct48(class309_1.struct31_167, smethod_2)
			},
			{
				class309_1.struct31_84.method_0(),
				new Struct48(class309_1.struct31_84, smethod_32)
			},
			{
				class309_1.struct31_55.method_0(),
				new Struct48(class309_1.struct31_55, smethod_177)
			},
			{
				class309_1.struct31_14.method_0(),
				new Struct48(class309_1.struct31_1, smethod_106)
			},
			{
				class309_1.struct31_156.method_0(),
				new Struct48(class309_1.struct31_156, smethod_95)
			},
			{
				class309_1.struct31_144.method_0(),
				new Struct48(class309_1.struct31_144, smethod_140)
			},
			{
				class309_1.struct31_68.method_0(),
				new Struct48(class309_1.struct31_68, smethod_26)
			},
			{
				class309_1.struct31_202.method_0(),
				new Struct48(class309_1.struct31_202, smethod_98)
			},
			{
				class309_1.struct31_140.method_0(),
				new Struct48(class309_1.struct31_140, smethod_41)
			},
			{
				class309_1.struct31_90.method_0(),
				new Struct48(class309_1.struct31_90, smethod_229)
			},
			{
				class309_1.struct31_192.method_0(),
				new Struct48(class309_1.struct31_192, smethod_161)
			},
			{
				class309_1.struct31_109.method_0(),
				new Struct48(class309_1.struct31_109, smethod_144)
			},
			{
				class309_1.struct31_213.method_0(),
				new Struct48(class309_1.struct31_213, smethod_245)
			},
			{
				class309_1.struct31_155.method_0(),
				new Struct48(class309_1.struct31_155, smethod_216)
			},
			{
				class309_1.struct31_94.method_0(),
				new Struct48(class309_1.struct31_94, smethod_233)
			},
			{
				class309_1.struct31_162.method_0(),
				new Struct48(class309_1.struct31_162, smethod_234)
			},
			{
				class309_1.struct31_133.method_0(),
				new Struct48(class309_1.struct31_133, smethod_158)
			},
			{
				class309_1.struct31_159.method_0(),
				new Struct48(class309_1.struct31_159, smethod_8)
			},
			{
				class309_1.struct31_53.method_0(),
				new Struct48(class309_1.struct31_53, smethod_31)
			},
			{
				class309_1.struct31_187.method_0(),
				new Struct48(class309_1.struct31_187, smethod_34)
			},
			{
				class309_1.struct31_31.method_0(),
				new Struct48(class309_1.struct31_31, smethod_237)
			},
			{
				class309_1.struct31_44.method_0(),
				new Struct48(class309_1.struct31_44, smethod_173)
			},
			{
				class309_1.struct31_97.method_0(),
				new Struct48(class309_1.struct31_97, smethod_195)
			},
			{
				class309_1.struct31_146.method_0(),
				new Struct48(class309_1.struct31_146, smethod_126)
			},
			{
				class309_1.struct31_173.method_0(),
				new Struct48(class309_1.struct31_173, smethod_136)
			},
			{
				class309_1.struct31_115.method_0(),
				new Struct48(class309_1.struct31_115, smethod_143)
			},
			{
				class309_1.struct31_47.method_0(),
				new Struct48(class309_1.struct31_47, smethod_93)
			},
			{
				class309_1.struct31_35.method_0(),
				new Struct48(class309_1.struct31_35, smethod_52)
			},
			{
				class309_1.struct31_184.method_0(),
				new Struct48(class309_1.struct31_184, smethod_16)
			},
			{
				class309_1.struct31_182.method_0(),
				new Struct48(class309_1.struct31_182, smethod_248)
			},
			{
				class309_1.struct31_119.method_0(),
				new Struct48(class309_1.struct31_119, smethod_162)
			},
			{
				class309_1.struct31_212.method_0(),
				new Struct48(class309_1.struct31_212, smethod_181)
			},
			{
				class309_1.struct31_42.method_0(),
				new Struct48(class309_1.struct31_42, smethod_36)
			},
			{
				class309_1.struct31_150.method_0(),
				new Struct48(class309_1.struct31_150, smethod_168)
			},
			{
				class309_1.struct31_75.method_0(),
				new Struct48(class309_1.struct31_75, smethod_11)
			},
			{
				class309_1.struct31_28.method_0(),
				new Struct48(class309_1.struct31_28, smethod_208)
			},
			{
				class309_1.struct31_145.method_0(),
				new Struct48(class309_1.struct31_145, smethod_86)
			},
			{
				class309_1.struct31_179.method_0(),
				new Struct48(class309_1.struct31_179, smethod_94)
			},
			{
				class309_1.struct31_21.method_0(),
				new Struct48(class309_1.struct31_21, smethod_134)
			},
			{
				class309_1.struct31_189.method_0(),
				new Struct48(class309_1.struct31_189, smethod_102)
			},
			{
				class309_1.struct31_8.method_0(),
				new Struct48(class309_1.struct31_8, smethod_104)
			},
			{
				class309_1.struct31_157.method_0(),
				new Struct48(class309_1.struct31_157, smethod_29)
			},
			{
				class309_1.struct31_188.method_0(),
				new Struct48(class309_1.struct31_188, smethod_101)
			},
			{
				class309_1.struct31_18.method_0(),
				new Struct48(class309_1.struct31_18, smethod_142)
			},
			{
				class309_1.struct31_195.method_0(),
				new Struct48(class309_1.struct31_195, smethod_128)
			},
			{
				class309_1.struct31_71.method_0(),
				new Struct48(class309_1.struct31_71, smethod_200)
			},
			{
				class309_1.struct31_57.method_0(),
				new Struct48(class309_1.struct31_57, smethod_27)
			},
			{
				class309_1.struct31_73.method_0(),
				new Struct48(class309_1.struct31_73, smethod_14)
			},
			{
				class309_1.struct31_139.method_0(),
				new Struct48(class309_1.struct31_139, smethod_240)
			},
			{
				class309_1.struct31_1.method_0(),
				new Struct48(class309_1.struct31_1, smethod_139)
			},
			{
				class309_1.struct31_22.method_0(),
				new Struct48(class309_1.struct31_22, smethod_171)
			},
			{
				class309_1.struct31_33.method_0(),
				new Struct48(class309_1.struct31_33, smethod_230)
			},
			{
				class309_1.struct31_7.method_0(),
				new Struct48(class309_1.struct31_7, smethod_60)
			},
			{
				class309_1.struct31_107.method_0(),
				new Struct48(class309_1.struct31_107, smethod_150)
			},
			{
				class309_1.struct31_166.method_0(),
				new Struct48(class309_1.struct31_166, smethod_65)
			},
			{
				class309_1.struct31_15.method_0(),
				new Struct48(class309_1.struct31_15, smethod_204)
			},
			{
				class309_1.struct31_142.method_0(),
				new Struct48(class309_1.struct31_142, smethod_103)
			},
			{
				class309_1.struct31_196.method_0(),
				new Struct48(class309_1.struct31_196, smethod_176)
			},
			{
				class309_1.struct31_208.method_0(),
				new Struct48(class309_1.struct31_208, smethod_96)
			},
			{
				class309_1.struct31_4.method_0(),
				new Struct48(class309_1.struct31_4, smethod_244)
			},
			{
				class309_1.struct31_45.method_0(),
				new Struct48(class309_1.struct31_45, smethod_131)
			},
			{
				class309_1.struct31_88.method_0(),
				new Struct48(class309_1.struct31_88, smethod_163)
			},
			{
				class309_1.struct31_2.method_0(),
				new Struct48(class309_1.struct31_2, smethod_149)
			},
			{
				class309_1.struct31_103.method_0(),
				new Struct48(class309_1.struct31_103, smethod_138)
			},
			{
				class309_1.struct31_108.method_0(),
				new Struct48(class309_1.struct31_108, smethod_246)
			},
			{
				class309_1.struct31_171.method_0(),
				new Struct48(class309_1.struct31_171, smethod_58)
			},
			{
				class309_1.struct31_194.method_0(),
				new Struct48(class309_1.struct31_194, smethod_152)
			},
			{
				class309_1.struct31_36.method_0(),
				new Struct48(class309_1.struct31_36, smethod_56)
			},
			{
				class309_1.struct31_62.method_0(),
				new Struct48(class309_1.struct31_62, smethod_184)
			},
			{
				class309_1.struct31_138.method_0(),
				new Struct48(class309_1.struct31_138, smethod_214)
			},
			{
				class309_1.struct31_81.method_0(),
				new Struct48(class309_1.struct31_81, smethod_198)
			},
			{
				class309_1.struct31_11.method_0(),
				new Struct48(class309_1.struct31_11, smethod_209)
			},
			{
				class309_1.struct31_180.method_0(),
				new Struct48(class309_1.struct31_180, smethod_111)
			},
			{
				class309_1.struct31_80.method_0(),
				new Struct48(class309_1.struct31_80, smethod_183)
			},
			{
				class309_1.struct31_112.method_0(),
				new Struct48(class309_1.struct31_112, smethod_28)
			},
			{
				class309_1.struct31_46.method_0(),
				new Struct48(class309_1.struct31_46, smethod_75)
			},
			{
				class309_1.struct31_204.method_0(),
				new Struct48(class309_1.struct31_204, smethod_124)
			},
			{
				class309_1.struct31_116.method_0(),
				new Struct48(class309_1.struct31_116, smethod_59)
			},
			{
				class309_1.struct31_190.method_0(),
				new Struct48(class309_1.struct31_190, smethod_40)
			},
			{
				class309_1.struct31_170.method_0(),
				new Struct48(class309_1.struct31_170, smethod_19)
			},
			{
				class309_1.struct31_93.method_0(),
				new Struct48(class309_1.struct31_93, smethod_72)
			},
			{
				class309_1.struct31_99.method_0(),
				new Struct48(class309_1.struct31_99, smethod_80)
			},
			{
				class309_1.struct31_152.method_0(),
				new Struct48(class309_1.struct31_152, smethod_116)
			},
			{
				class309_1.struct31_114.method_0(),
				new Struct48(class309_1.struct31_114, smethod_225)
			},
			{
				class309_1.struct31_48.method_0(),
				new Struct48(class309_1.struct31_48, smethod_92)
			},
			{
				class309_1.struct31_126.method_0(),
				new Struct48(class309_1.struct31_126, smethod_46)
			},
			{
				class309_1.struct31_154.method_0(),
				new Struct48(class309_1.struct31_154, smethod_242)
			},
			{
				class309_1.struct31_43.method_0(),
				new Struct48(class309_1.struct31_43, smethod_35)
			},
			{
				class309_1.struct31_153.method_0(),
				new Struct48(class309_1.struct31_153, smethod_249)
			},
			{
				class309_1.struct31_163.method_0(),
				new Struct48(class309_1.struct31_163, smethod_64)
			},
			{
				class309_1.struct31_37.method_0(),
				new Struct48(class309_1.struct31_37, smethod_235)
			},
			{
				class309_1.struct31_186.method_0(),
				new Struct48(class309_1.struct31_186, smethod_73)
			},
			{
				class309_1.struct31_69.method_0(),
				new Struct48(class309_1.struct31_69, smethod_23)
			},
			{
				class309_1.struct31_158.method_0(),
				new Struct48(class309_1.struct31_158, smethod_113)
			},
			{
				class309_1.struct31_63.method_0(),
				new Struct48(class309_1.struct31_63, smethod_5)
			},
			{
				class309_1.struct31_172.method_0(),
				new Struct48(class309_1.struct31_172, smethod_185)
			},
			{
				class309_1.struct31_193.method_0(),
				new Struct48(class309_1.struct31_193, smethod_7)
			},
			{
				class309_1.struct31_10.method_0(),
				new Struct48(class309_1.struct31_10, smethod_153)
			},
			{
				class309_1.struct31_67.method_0(),
				new Struct48(class309_1.struct31_67, smethod_85)
			},
			{
				class309_1.struct31_34.method_0(),
				new Struct48(class309_1.struct31_34, smethod_190)
			},
			{
				class309_1.struct31_83.method_0(),
				new Struct48(class309_1.struct31_83, smethod_4)
			},
			{
				class309_1.struct31_91.method_0(),
				new Struct48(class309_1.struct31_91, smethod_189)
			},
			{
				class309_1.struct31_178.method_0(),
				new Struct48(class309_1.struct31_178, smethod_179)
			},
			{
				class309_1.struct31_65.method_0(),
				new Struct48(class309_1.struct31_65, smethod_55)
			},
			{
				class309_1.struct31_197.method_0(),
				new Struct48(class309_1.struct31_197, smethod_79)
			},
			{
				class309_1.struct31_87.method_0(),
				new Struct48(class309_1.struct31_87, smethod_147)
			},
			{
				class309_1.struct31_25.method_0(),
				new Struct48(class309_1.struct31_25, smethod_166)
			},
			{
				class309_1.struct31_0.method_0(),
				new Struct48(class309_1.struct31_0, smethod_148)
			},
			{
				class309_1.struct31_5.method_0(),
				new Struct48(class309_1.struct31_5, smethod_99)
			},
			{
				class309_1.struct31_82.method_0(),
				new Struct48(class309_1.struct31_82, smethod_89)
			},
			{
				class309_1.struct31_49.method_0(),
				new Struct48(class309_1.struct31_49, smethod_224)
			},
			{
				class309_1.struct31_78.method_0(),
				new Struct48(class309_1.struct31_78, smethod_82)
			},
			{
				class309_1.struct31_128.method_0(),
				new Struct48(class309_1.struct31_128, smethod_121)
			},
			{
				class309_1.struct31_74.method_0(),
				new Struct48(class309_1.struct31_74, smethod_137)
			},
			{
				class309_1.struct31_77.method_0(),
				new Struct48(class309_1.struct31_77, smethod_38)
			},
			{
				class309_1.struct31_24.method_0(),
				new Struct48(class309_1.struct31_24, smethod_223)
			},
			{
				class309_1.struct31_89.method_0(),
				new Struct48(class309_1.struct31_89, smethod_15)
			},
			{
				class309_1.struct31_191.method_0(),
				new Struct48(class309_1.struct31_191, smethod_68)
			},
			{
				class309_1.struct31_135.method_0(),
				new Struct48(class309_1.struct31_135, smethod_127)
			},
			{
				class309_1.struct31_76.method_0(),
				new Struct48(class309_1.struct31_76, smethod_125)
			},
			{
				class309_1.struct31_185.method_0(),
				new Struct48(class309_1.struct31_185, smethod_157)
			},
			{
				class309_1.struct31_102.method_0(),
				new Struct48(class309_1.struct31_102, smethod_69)
			},
			{
				class309_1.struct31_61.method_0(),
				new Struct48(class309_1.struct31_61, smethod_215)
			}
		};
	}

	private static Delegate24 smethod_50(Struct50 struct50_0)
	{
		lock (dictionary_0)
		{
			dictionary_0.TryGetValue(struct50_0, out var value);
			return value;
		}
	}

	private static void smethod_51(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_1(2);
	}

	private static void smethod_52(Class284 class284_0, Class205 class205_4)
	{
		Debugger.Break();
	}

	private static void smethod_53(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_100(class205_4);
	}

	private Class256[] method_17(Class351 class351_2)
	{
		Class256[] array = new Class256[class351_2.method_23()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = method_37(class351_2);
		}
		return array;
	}

	private static bool smethod_54(MethodBase methodBase_0)
	{
		ParameterInfo[] parameters = methodBase_0.GetParameters();
		int num = 0;
		while (true)
		{
			if (num < parameters.Length)
			{
				if (parameters[num].ParameterType.IsByRef)
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	private string method_18(Class192 class192_1)
	{
		Type type = method_76(class192_1.method_6(), bool_2: false);
		Class256[] array = class192_1.method_2();
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = method_76(array[i].method_0(), bool_2: false)?.FullName;
		}
		string text = string.Join(Class439.smethod_0(-435407005), array2);
		return type.FullName + Class439.smethod_0(-435407579) + class192_1.method_4() + Class439.smethod_0(-435406984) + text + Class439.smethod_0(-435406992);
	}

	private Class205[] method_19()
	{
		Class0[] array = class192_0.method_0();
		int num = array.Length;
		Class205[] array2 = new Class205[num];
		for (int i = 0; i < num; i++)
		{
			array2[i] = Class205.smethod_0(null, method_76(array[i].method_0(), bool_2: false));
		}
		return array2;
	}

	private static void smethod_55(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_1(((Class231)class205_4).method_3());
	}

	private static void smethod_56(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_77();
	}

	private static bool smethod_57(Class205 class205_4, Class205 class205_5)
	{
		bool result = false;
		switch (class205_4.method_0())
		{
		case 13:
			result = ((class205_5.method_0() != 19) ? ((class205_5.method_0() != 7 || class205_5.vmethod_0() != null) ? (((Class232)class205_4).method_3() == ((Class232)class205_5).method_3()) : (((Class232)class205_4).method_3() == 0L)) : (((Class232)class205_4).method_3() == Convert.ToInt64(((Class220)class205_5).method_3())));
			break;
		case 18:
		{
			Class212 @class = (Class212)class205_4;
			Class212 class2 = (Class212)class205_5;
			result = @class.method_3() == class2.method_3() && @class.method_5() == class2.method_5();
			break;
		}
		case 19:
		{
			Class220 class3 = (Class220)class205_4;
			if (class205_5.method_0() == 19)
			{
				result = Convert.ToInt64(class3.method_3()) == Convert.ToInt64(((Class220)class205_5).method_3());
			}
			else if (class3.method_3() == null)
			{
				result = class205_5.vmethod_0() == null;
			}
			else if (class205_5.vmethod_0() != null)
			{
				result = Convert.ToInt64(class3.method_3()) == Convert.ToInt64(class205_5.vmethod_0());
			}
			break;
		}
		case 20:
			result = ((class205_5.method_0() == 7 && class205_5.vmethod_0() == null) ? (((Class229)class205_4).method_3() == UIntPtr.Zero) : ((class205_5.method_0() != 1) ? ((class205_5.method_0() != 13) ? (((Class229)class205_4).method_3() == ((Class229)class205_5).method_3()) : (((Class229)class205_4).method_3() == new UIntPtr((ulong)((Class232)class205_5).method_3()))) : (((Class229)class205_4).method_3() == new UIntPtr((uint)((Class228)class205_5).method_3()))));
			break;
		case 23:
		{
			Class211 obj2 = (Class211)class205_4;
			Class211 class4 = (Class211)class205_5;
			result = obj2.method_3() == class4.method_3();
			break;
		}
		case 11:
		case 24:
		{
			Class213 obj3 = (Class213)class205_4;
			Class213 class213_ = (Class213)class205_5;
			result = obj3.vmethod_6(class213_);
			break;
		}
		case 25:
			result = (class205_5.method_0() != 7 || class205_5.vmethod_0() != null) && ((Class208)class205_4).method_3() == ((Class208)class205_5).method_3();
			break;
		case 0:
			result = ((class205_5.method_0() == 7 && class205_5.vmethod_0() == null) ? (((Class218)class205_4).method_3() == IntPtr.Zero) : ((class205_5.method_0() != 1) ? ((class205_5.method_0() != 13) ? (((Class218)class205_4).method_3() == ((Class218)class205_5).method_3()) : (((Class218)class205_4).method_3() == new IntPtr(((Class232)class205_5).method_3()))) : (((Class218)class205_4).method_3() == new IntPtr(((Class228)class205_5).method_3()))));
			break;
		case 1:
			result = ((class205_5.method_0() != 19) ? ((class205_5.method_0() != 7 || class205_5.vmethod_0() != null) ? (((Class228)class205_4).method_3() == ((Class228)class205_5).method_3()) : (((Class228)class205_4).method_3() == 0)) : (((Class228)class205_4).method_3() == Convert.ToInt64(((Class220)class205_5).method_3())));
			break;
		case 2:
		{
			Class210 obj = (Class210)class205_4;
			result = smethod_57(class205_5: ((Class210)class205_5).method_3(), class205_4: obj.method_3());
			break;
		}
		default:
			result = class205_4.vmethod_0() == class205_5.vmethod_0();
			break;
		case 7:
			result = class205_4.vmethod_0() == class205_5.vmethod_0();
			break;
		case 8:
		{
			double d = ((Class227)class205_4).method_3();
			double num = ((Class227)class205_5).method_3();
			result = !double.IsNaN(d) && !double.IsNaN(num) && d.Equals(num);
			break;
		}
		}
		return result;
	}

	private static void smethod_58(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_51(bool_2: false);
	}

	private void method_20(object object_3)
	{
		if (object_3 is Exception exception_)
		{
			smethod_12(exception_);
		}
		smethod_135(object_3);
	}

	private static void smethod_59(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_85(typeof(sbyte));
	}

	private static void smethod_60(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_33(0);
	}

	private static void smethod_61(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Type type_ = class284_0.method_76(int_, bool_2: true);
		class284_0.method_35(type_);
	}

	private static void smethod_62(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_40(bool_2: true, bool_3: false);
	}

	private void method_21(Class205 class205_4)
	{
		Class228 @class = (Class228)class205_4;
		MethodBase methodBase = method_47(@class.method_3());
		if (type_7 != null)
		{
			ParameterInfo[] parameters = methodBase.GetParameters();
			Type[] array = new Type[parameters.Length];
			int num = 0;
			ParameterInfo[] array2 = parameters;
			foreach (ParameterInfo parameterInfo in array2)
			{
				array[num++] = parameterInfo.ParameterType;
			}
			MethodInfo method = type_7.GetMethod(methodBase.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod | BindingFlags.GetProperty | BindingFlags.SetProperty, null, array, null);
			if (method != null)
			{
				methodBase = method;
			}
			type_7 = null;
		}
		method_44(methodBase, bool_2: true);
	}

	private static Class205 smethod_63(Class205 class205_4, Class205 class205_5, bool bool_2)
	{
		if (!bool_2)
		{
			long num = ((Class232)class205_4).method_3();
			long num2 = ((Class232)class205_5).method_3();
			return new Class232(num % num2);
		}
		long num3 = ((Class232)class205_4).method_3();
		ulong num4 = (ulong)((Class232)class205_5).method_3();
		return new Class232((long)((ulong)num3 % num4));
	}

	private string method_22(int int_0)
	{
		lock (dictionary_2)
		{
			bool flag = true;
			if (dictionary_2.TryGetValue(int_0, out var value))
			{
				return (string)value;
			}
			Class491 @class = method_27(int_0);
			if (@class.method_0() == 0)
			{
				return module_0.ResolveString(@class.method_2());
			}
			string text = ((Class113)@class.method_4()).method_0();
			if (flag)
			{
				dictionary_2.Add(int_0, text);
			}
			return text;
		}
	}

	private static void smethod_64(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_35(type_1);
	}

	private static void smethod_65(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		float num = @class.method_0() switch
		{
			8 => (float)((Class227)@class).method_3(), 
			1 => ((Class228)@class).method_3(), 
			19 => Convert.ToUInt64(((Class220)@class).method_3()), 
			13 => ((Class232)@class).method_3(), 
			_ => throw new InvalidOperationException(), 
		};
		Class227 class2 = new Class227();
		class2.method_4(num);
		class284_0.method_59(class2);
	}

	private void method_23(Type type_10)
	{
		object object_ = method_4().vmethod_0();
		long long_ = method_52();
		Array array_ = (Array)method_4().vmethod_0();
		method_30(type_10, object_, long_, array_);
	}

	private static void smethod_66(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_53(6);
	}

	private static void smethod_67(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		if (smethod_118(class284_0.method_4(), class205_5))
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private static void smethod_68(Class284 class284_0, Class205 class205_4)
	{
		Class219 @class = (Class219)class205_4;
		class284_0.method_41(@class.method_3());
	}

	private Class205 method_24(Class205 class205_4, Class205 class205_5)
	{
		if (class205_4.method_0() == 1)
		{
			if (class205_5.method_0() == 1)
			{
				int num = ((Class228)class205_4).method_3();
				int num2 = ((Class228)class205_5).method_3();
				return new Class228(num ^ num2);
			}
			if (class205_5.method_0() == 19)
			{
				int num3 = ((Class228)class205_4).method_3();
				Type underlyingType = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
				{
					int num4 = Convert.ToInt32(class205_5.vmethod_0());
					return new Class228(num3 ^ num4);
				}
				long num5 = Convert.ToInt64(class205_5.vmethod_0());
				return new Class232(num3 ^ num5);
			}
		}
		if (class205_4.method_0() == 13)
		{
			if (class205_5.method_0() == 13)
			{
				long num6 = ((Class232)class205_4).method_3();
				long num7 = ((Class232)class205_5).method_3();
				return new Class232(num6 ^ num7);
			}
			if (class205_5.method_0() == 19)
			{
				int num8 = ((Class228)class205_4).method_3();
				long num9 = Convert.ToInt64(class205_5.vmethod_0());
				return new Class232(num8 ^ num9);
			}
		}
		if (class205_4.method_0() == 19)
		{
			if (class205_5.method_0() == 1)
			{
				int num10 = ((Class228)class205_5).method_3();
				Type underlyingType2 = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
				if (!(underlyingType2 == typeof(long)) && !(underlyingType2 == typeof(ulong)))
				{
					return new Class228(Convert.ToInt32(class205_4.vmethod_0()) ^ num10);
				}
				return new Class232(Convert.ToInt64(class205_5.vmethod_0()) ^ num10);
			}
			if (class205_5.method_0() == 13)
			{
				long num11 = Convert.ToInt64(class205_4.vmethod_0());
				long num12 = ((Class232)class205_5).method_3();
				return new Class232(num11 ^ num12);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType3 = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
				Type underlyingType4 = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType3 == typeof(long)) && !(underlyingType3 == typeof(ulong)) && !(underlyingType4 == typeof(long)) && !(underlyingType4 == typeof(ulong)))
				{
					int num13 = Convert.ToInt32(class205_4.vmethod_0());
					int num14 = Convert.ToInt32(class205_5.vmethod_0());
					return new Class228(num13 ^ num14);
				}
				long num15 = Convert.ToInt64(class205_4.vmethod_0());
				long num16 = Convert.ToInt64(class205_5.vmethod_0());
				return new Class232(num15 ^ num16);
			}
		}
		throw new InvalidOperationException();
	}

	private Type method_25(int int_0, Class491 class491_0, ref bool bool_2, bool bool_3)
	{
		if (class491_0.method_0() == 0)
		{
			return module_0.ResolveType(class491_0.method_2());
		}
		Class116 @class = (Class116)class491_0.method_4();
		Type type = null;
		if (@class.method_2())
		{
			if (@class.method_10() != -1)
			{
				if (type_8 == null)
				{
					throw new InvalidOperationException(Class439.smethod_0(-435406807));
				}
				type = type_8[@class.method_10()];
			}
			else
			{
				if (@class.method_8() == -1)
				{
					throw new Exception();
				}
				if (type_0 == null)
				{
					throw new InvalidOperationException(Class439.smethod_0(-435406786));
				}
				type = type_0[@class.method_8()];
			}
			Stack<Struct30> stack = Class548.smethod_4(@class.method_0());
			type = Class548.smethod_5(type, stack);
			bool_2 = false;
			return type;
		}
		string text = @class.method_0();
		try
		{
			type = Type.GetType(text);
		}
		catch (BadImageFormatException)
		{
		}
		if (type == null)
		{
			int num = text.IndexOf(',');
			string text2 = text.Substring(0, num);
			// Agile.NET code-virtualized methods (interpreted by this VM) reference application types
			// by their ORIGINAL obfuscated names — invisible/whitespace strings that de4dot renamed to
			// Class0/Class1/... Map the original name back to the current one. The map values already
			// fold in the one manual source rename (H -> MainForm), so this also covers the main form
			// and its nested types. See TypeNameMap / typemap.dat.
			text2 = TypeNameMap.Resolve(text2);
			// Defensive fallback for the main-form rename in case the map is unavailable.
			if (text2 == "H" || text2.StartsWith("H+", StringComparison.Ordinal))
			{
				text2 = "MainForm" + text2.Substring(1);
			}
			string text3 = text.Substring(num + 1).Trim();
			Assembly assembly_ = Class548.assembly_0;
			if (text3.Equals(assembly_.FullName, StringComparison.OrdinalIgnoreCase))
			{
				type = ((!text2.Equals(Class439.smethod_0(-435406833), StringComparison.Ordinal)) ? assembly_.GetType(text2) : type_4);
			}
			else
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly in assemblies)
				{
					string value = null;
					try
					{
						value = assembly.Location;
					}
					catch (NotSupportedException)
					{
					}
					if (string.IsNullOrEmpty(value) && assembly.FullName.Equals(text3, StringComparison.OrdinalIgnoreCase))
					{
						type = assembly.GetType(text2);
						if (type != null)
						{
							break;
						}
					}
				}
			}
			if (type == null && text2.StartsWith(Class439.smethod_0(-435406818), StringComparison.Ordinal) && text2.Contains(Class439.smethod_0(-435407579)))
			{
				try
				{
					Type[] types = Assembly.Load(text3).GetTypes();
					foreach (Type type2 in types)
					{
						if (type2.FullName == text2)
						{
							type = type2;
							break;
						}
					}
				}
				catch
				{
				}
			}
		}
		if (type == null)
		{
			throw new TypeLoadException(string.Format(Class439.smethod_0(-435405840), text));
		}
		if (@class.method_4())
		{
			if (@class.method_6().Length != 0)
			{
				Type[] array = new Type[@class.method_6().Length];
				for (int j = 0; j < @class.method_6().Length; j++)
				{
					array[j] = method_76(@class.method_6()[j].method_2(), bool_3);
				}
				Type genericTypeDefinition = Class548.smethod_1(type).GetGenericTypeDefinition();
				Stack<Struct30> stack2 = Class548.smethod_3(type);
				type = genericTypeDefinition.MakeGenericType(array);
				type = Class548.smethod_5(type, stack2);
			}
			bool_2 = false;
		}
		return type;
	}

	private void method_26(bool bool_2)
	{
		Class205 @class = method_4();
		method_59(new Class228(@class.method_0() switch
		{
			8 => (!bool_2) ? ((byte)((Class227)@class).method_3()) : checked((byte)((Class227)@class).method_3()), 
			1 => (!bool_2) ? ((byte)((Class228)@class).method_3()) : checked((byte)(uint)((Class228)@class).method_3()), 
			0 => (IntPtr.Size != 4) ? ((!bool_2) ? ((byte)(long)((Class218)@class).method_3()) : checked((byte)(ulong)(long)((Class218)@class).method_3())) : ((!bool_2) ? ((byte)(int)((Class218)@class).method_3()) : checked((byte)(int)((Class218)@class).method_3())), 
			20 => (UIntPtr.Size != 4) ? ((!bool_2) ? ((byte)(ulong)((Class229)@class).method_3()) : checked((byte)(ulong)((Class229)@class).method_3())) : ((!bool_2) ? ((byte)(uint)((Class229)@class).method_3()) : checked((byte)(uint)((Class229)@class).method_3())), 
			19 => (!bool_2) ? ((byte)Convert.ToUInt64(((Class220)@class).method_3())) : checked((byte)Convert.ToUInt64(((Class220)@class).method_3())), 
			13 => (!bool_2) ? ((byte)((Class232)@class).method_3()) : checked((byte)(ulong)((Class232)@class).method_3()), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	private static void smethod_69(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_46(((Class231)class205_4).method_3());
	}

	private static void smethod_70(Class284 class284_0, Class205 class205_4)
	{
		throw new NotSupportedException(Class439.smethod_0(-435407671));
	}

	private Class491 method_27(int int_0)
	{
		if (class351_0 == null)
		{
			throw new InvalidOperationException();
		}
		lock (class351_0.method_0())
		{
			class351_0.method_0().vmethod_9(int_0, 0);
			Class491 @class = new Class491();
			@class.method_1(class351_0.method_6());
			if (@class.method_0() == 0)
			{
				@class.method_3(class351_0.method_19());
			}
			else
			{
				@class.method_5(method_49(class351_0));
			}
			return @class;
		}
	}

	private static void smethod_71(Class284 class284_0, Class205 class205_4)
	{
	}

	private Class0[] method_28(Class351 class351_2)
	{
		Class0[] array = new Class0[class351_2.method_23()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = method_14(class351_2);
		}
		return array;
	}

	private static void smethod_72(Class284 class284_0, Class205 class205_4)
	{
	}

	private long method_29(string string_0)
	{
		MemoryStream memoryStream = new MemoryStream(Class252.smethod_0(string_0));
		long result = new Class351(new Class445(memoryStream, method_70())).method_21();
		memoryStream.Dispose();
		return result;
	}

	private static void smethod_73(Class284 class284_0, Class205 class205_4)
	{
		object object_ = class284_0.method_4().vmethod_0();
		long num = class284_0.method_52();
		Array array = (Array)class284_0.method_4().vmethod_0();
		Type elementType = array.GetType().GetElementType();
		if (elementType == typeof(long))
		{
			Class205 @class = Class205.smethod_0(object_, typeof(long));
			((long[])array)[num] = (long)@class.vmethod_0();
		}
		else if (elementType == typeof(ulong))
		{
			Class205 class2 = Class205.smethod_0(object_, typeof(ulong));
			((ulong[])array)[num] = (ulong)class2.vmethod_0();
		}
		else if (elementType.IsEnum)
		{
			class284_0.method_30(elementType, object_, num, array);
		}
		else
		{
			class284_0.method_30(typeof(long), object_, num, array);
		}
	}

	private static void smethod_74(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_23(type_1);
	}

	private void method_30(Type type_10, object object_3, long long_1, Array array_0)
	{
		Class205 @class = Class205.smethod_0(object_3, type_10);
		array_0.SetValue(@class.vmethod_0(), long_1);
	}

	private static void smethod_75(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_53(1);
	}

	private static void smethod_76(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_41(3);
	}

	private void method_31(object object_3, uint uint_3)
	{
		bool flag = object_3 != null;
		object_1 = object_3;
		if (flag)
		{
			stack_0.Clear();
		}
		bool_1 = flag;
		if (!flag)
		{
			stack_0.Push(new Struct49(uint_3));
		}
		Class317[] array = class317_0;
		foreach (Class317 @class in array)
		{
			if (!smethod_231(uint_2, @class.method_6(), @class.method_8()))
			{
				continue;
			}
			switch (@class.method_2())
			{
			case 0:
				if (flag)
				{
					Type type = object_3.GetType();
					Type type2 = method_76(@class.method_0(), bool_2: true);
					if (type == type2 || type.IsSubclassOf(type2))
					{
						stack_0.Push(new Struct49(@class.method_4(), object_3));
						bool_1 = false;
					}
				}
				break;
			case 1:
				if (flag)
				{
					stack_0.Push(new Struct49(@class.method_4()));
				}
				break;
			case 2:
				if (flag || !smethod_231(uint_3, @class.method_6(), @class.method_8()))
				{
					stack_0.Push(new Struct49(@class.method_4()));
				}
				break;
			case 4:
				if (flag)
				{
					stack_0.Push(new Struct49(@class.method_10(), object_3));
				}
				break;
			}
		}
		method_62();
	}

	private static void smethod_77(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_72(bool_2: true, bool_3: true);
	}

	private object method_32(int int_0)
	{
		switch (Class451.smethod_0(int_0))
		{
		case 67108864:
			return module_0.ModuleHandle.ResolveFieldHandle(int_0);
		case 167772160:
			try
			{
				return module_0.ModuleHandle.ResolveFieldHandle(int_0);
			}
			catch
			{
				try
				{
					return module_0.ModuleHandle.ResolveMethodHandle(int_0);
				}
				catch
				{
					throw new InvalidOperationException();
				}
			}
		default:
			throw new InvalidOperationException();
		case 100663296:
		case 721420288:
			return module_0.ModuleHandle.ResolveMethodHandle(int_0);
		case 16777216:
		case 33554432:
		case 452984832:
			return module_0.ModuleHandle.ResolveTypeHandle(int_0);
		}
	}

	private static void smethod_78(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_26(bool_2: false);
	}

	private static void smethod_79(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_35(typeof(float));
	}

	private static void smethod_80(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_35(typeof(ushort));
	}

	private void method_33(int int_0)
	{
		method_59(class205_3[int_0].vmethod_3());
	}

	private static Class205 smethod_81(Class205 class205_4, Class205 class205_5, bool bool_2)
	{
		if (class205_4.method_0() == 1)
		{
			if (class205_5.method_0() == 1)
			{
				if (!bool_2)
				{
					int num = ((Class228)class205_4).method_3();
					int num2 = ((Class228)class205_5).method_3();
					return new Class228(num % num2);
				}
				int num3 = ((Class228)class205_4).method_3();
				uint num4 = (uint)((Class228)class205_5).method_3();
				return new Class228((int)((uint)num3 % num4));
			}
			if (class205_5.method_0() == 13)
			{
				return smethod_63(new Class232(((Class228)class205_4).method_3()), class205_5, bool_2);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
				{
					return smethod_81(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2);
				}
				return smethod_63(new Class232(((Class228)class205_4).method_3()), new Class232(Convert.ToInt64(class205_5.vmethod_0())), bool_2);
			}
		}
		if (class205_4.method_0() == 13)
		{
			if (class205_5.method_0() == 13)
			{
				return smethod_63(class205_4, class205_5, bool_2);
			}
			if (class205_5.method_0() == 1)
			{
				return smethod_63(class205_4, new Class232(((Class228)class205_5).method_3()), bool_2);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType2 = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType2 == typeof(long)) && !(underlyingType2 == typeof(ulong)))
				{
					return smethod_63(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2);
				}
				return smethod_63(class205_4, new Class232(Convert.ToInt64(class205_5.vmethod_0())), bool_2);
			}
		}
		if (class205_4.method_0() == 8 && class205_5.method_0() == 8)
		{
			Class227 @class = new Class227();
			@class.method_4(((Class227)class205_4).method_3() % ((Class227)class205_5).method_3());
			return @class;
		}
		if (class205_4.method_0() == 19)
		{
			Type underlyingType3 = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
			if (!(underlyingType3 == typeof(long)) && !(underlyingType3 == typeof(ulong)))
			{
				return smethod_81(new Class228(Convert.ToInt32(class205_4.vmethod_0())), class205_5, bool_2);
			}
			return smethod_81(new Class232(Convert.ToInt64(class205_4.vmethod_0())), class205_5, bool_2);
		}
		throw new InvalidOperationException();
	}

	private void method_34(bool bool_2)
	{
		uint num = uint_0;
		while (true)
		{
			try
			{
				while (!bool_0)
				{
					if (nullable_0.HasValue)
					{
						uint_1 = nullable_0.Value;
						method_39(uint_1);
						nullable_0 = null;
					}
					else if (uint_1 >= num)
					{
						break;
					}
					method_93();
				}
				break;
			}
			catch (Exception object_)
			{
				method_31(object_, 0u);
				if (!bool_2)
				{
					method_34(bool_2: true);
					break;
				}
			}
		}
	}

	private static void smethod_82(Class284 class284_0, Class205 class205_4)
	{
		Array array = (Array)class284_0.method_4().vmethod_0();
		class284_0.method_59(new Class228(array.Length));
	}

	private static void smethod_83(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_53(7);
	}

	private void method_35(Type type_10)
	{
		long index = method_52();
		Array array = (Array)method_4().vmethod_0();
		method_59(Class205.smethod_0(array.GetValue(index), type_10));
	}

	private static void smethod_84(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_75(bool_2: true);
	}

	private static void smethod_85(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		class284_0.method_59(class284_0.method_78(class205_5));
	}

	private void method_36(ref Struct51 struct51_0)
	{
		if (struct51_0.bool_0)
		{
			Monitor.Exit(object_2);
		}
	}

	private static void smethod_86(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		bool flag = false;
		if (@class.method_0() switch
		{
			7 => ((Class223)@class).method_3() == null, 
			1 => ((Class228)@class).method_3() == 0, 
			0 => ((Class218)@class).method_3() == IntPtr.Zero, 
			20 => ((Class229)@class).method_3() == UIntPtr.Zero, 
			19 => !Convert.ToBoolean(((Class220)@class).method_3()), 
			13 => ((Class232)@class).method_3() == 0L, 
			_ => @class.vmethod_0() == null, 
		})
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private static void smethod_87(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Type elementType = class284_0.method_76(int_, bool_2: true);
		Class205 @class = class284_0.method_4();
		int length;
		if (@class is Class228 class2)
		{
			length = class2.method_3();
		}
		else if (@class is Class218 class3)
		{
			length = class3.method_3().ToInt32();
		}
		else
		{
			if (!(@class is Class229 class4))
			{
				throw new Exception();
			}
			length = (int)class4.method_3().ToUInt32();
		}
		Array array_ = Array.CreateInstance(elementType, length);
		Class216 class5 = new Class216();
		class5.method_4(array_);
		class284_0.method_59(class5);
	}

	private Class256 method_37(Class351 class351_2)
	{
		Class256 @class = new Class256();
		@class.method_1(class351_2.method_19());
		@class.method_3(class351_2.method_5());
		return @class;
	}

	private static void smethod_88(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_35(typeof(int));
	}

	private static void smethod_89(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		if (smethod_159(class284_0.method_4(), class205_5))
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private void method_38(int int_0)
	{
		Class211 @class = new Class211();
		@class.method_4(int_0);
		method_59(@class);
	}

	private static void smethod_90(Class284 class284_0, Class205 class205_4)
	{
		object object_ = class284_0.method_4().vmethod_0();
		long num = class284_0.method_52();
		Array array = (Array)class284_0.method_4().vmethod_0();
		Type elementType = array.GetType().GetElementType();
		if (elementType == typeof(short))
		{
			Class205 @class = Class205.smethod_0(object_, typeof(short));
			((short[])array)[num] = (short)@class.vmethod_0();
		}
		else if (elementType == typeof(ushort))
		{
			Class205 class2 = Class205.smethod_0(object_, typeof(ushort));
			((ushort[])array)[num] = (ushort)class2.vmethod_0();
		}
		else if (elementType == typeof(char))
		{
			Class205 class3 = Class205.smethod_0(object_, typeof(char));
			((char[])array)[num] = (char)class3.vmethod_0();
		}
		else if (elementType.IsEnum)
		{
			class284_0.method_30(elementType, object_, num, array);
		}
		else
		{
			class284_0.method_30(typeof(short), object_, num, array);
		}
	}

	private static void smethod_91(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_51(bool_2: true);
	}

	private void method_39(long long_1)
	{
		class351_1.method_0().vmethod_5(long_1 - long_0);
	}

	private void method_40(bool bool_2, bool bool_3)
	{
		Class205 class205_ = method_4();
		Class205 class205_2 = method_4();
		method_59(smethod_109(class205_2, class205_, bool_2, bool_3));
	}

	private static void smethod_92(Class284 class284_0, Class205 class205_4)
	{
		Class228 @class = (Class228)class205_4;
		MethodBase methodBase_ = class284_0.method_47(@class.method_3());
		Class225 class2 = new Class225();
		class2.method_4(methodBase_);
		class284_0.method_59(class2);
	}

	private void method_41(int int_0)
	{
		Class205 @class = method_4();
		if (@class is Class209)
		{
			class205_2[int_0] = @class;
		}
		else
		{
			class205_2[int_0].vmethod_2(@class);
		}
	}

	private static void smethod_93(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		Class205 @class = class284_0.method_4();
		if ((@class.method_0() != 8) ? (!smethod_145(@class, class205_5)) : (!smethod_118(@class, class205_5)))
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private static void smethod_94(Class284 class284_0, Class205 class205_4)
	{
		Class231 @class = (Class231)class205_4;
		Class210 class2 = new Class210();
		class2.method_4(class284_0.class205_3[@class.method_3()]);
		class284_0.method_59(class2);
	}

	private static void smethod_95(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_106(bool_2: true);
	}

	private static void smethod_96(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_15(bool_2: false);
	}

	private MethodBase method_42(Class117 class117_0)
	{
		Type type = method_76(class117_0.method_4().method_2(), bool_2: false);
		BindingFlags bindingAttr = smethod_107(class117_0.method_2());
		Type[] array = null;
		Class491[] array2 = class117_0.method_10();
		if (array2 != null)
		{
			array = new Type[array2.Length];
			for (int i = 0; i < array.Length; i++)
			{
				Class491 @class = array2[i];
				if (@class != null)
				{
					array[i] = method_76(@class.method_2(), bool_2: true);
				}
			}
		}
		MemberInfo[] member = type.GetMember(class117_0.method_6(), MemberTypes.Method, bindingAttr);
		MethodInfo methodInfo = null;
		int num = -1;
		MemberInfo[] array3 = member;
		for (int j = 0; j < array3.Length; j++)
		{
			MethodInfo methodInfo2 = (MethodInfo)array3[j];
			if (method_60(methodInfo2, class117_0, array, out var int_) && int_ > num)
			{
				methodInfo = methodInfo2;
				num = int_;
			}
		}
		if (methodInfo == null)
		{
			throw new Exception(string.Format(Class439.smethod_0(-435407123), type.Name, class117_0.method_6()));
		}
		return methodInfo.MakeGenericMethod(array);
	}

	private static Exception smethod_97(string string_0, string string_1)
	{
		return new MethodAccessException(smethod_247(Class439.smethod_0(-435407864) + string_0 + Class439.smethod_0(-435406868), Class439.smethod_0(-435406876) + string_1 + Class439.smethod_0(-435406868)));
	}

	private bool method_43(MethodBase methodBase_0, object object_3, Class205[] class205_4, object[] object_4, bool bool_2, ref object object_5)
	{
		Type declaringType = methodBase_0.DeclaringType;
		if (declaringType == null)
		{
			return false;
		}
		if (declaringType == type_5 && methodBase_0.Name == Class439.smethod_0(-435406907) && object_4.Length == 2 && methodBase_0.ToString() == Class439.smethod_0(-435406929))
		{
			Class323.smethod_0((Array)object_4[0], (RuntimeFieldHandle)object_4[1]);
			return true;
		}
		return false;
	}

	private static void smethod_98(Class284 class284_0, Class205 class205_4)
	{
		Class228 @class = (Class228)class205_4;
		MethodBase methodBase_ = class284_0.method_47(@class.method_3());
		Class205[] array = class284_0.class205_3;
		foreach (Class205 class205_5 in array)
		{
			class284_0.method_59(class205_5);
		}
		class284_0.method_44(methodBase_, bool_2: false);
	}

	private static void smethod_99(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Type type = class284_0.method_76(int_, bool_2: true);
		long long_ = class284_0.method_52();
		Array array_ = (Array)class284_0.method_4().vmethod_0();
		Class215 @class = new Class215();
		@class.method_6(array_);
		@class.method_4(type);
		@class.method_8(long_);
		class284_0.method_59(@class);
	}

	private static void smethod_100(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_62();
	}

	private static void smethod_101(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Type t = class284_0.method_76(int_, bool_2: true);
		class284_0.method_59(new Class228(Marshal.SizeOf(t)));
	}

	private void method_44(MethodBase methodBase_0, bool bool_2)
	{
		bool flag;
		if ((flag = !bool_2 && method_56(methodBase_0)) && Class285.bool_0)
		{
			methodBase_0 = Class288.smethod_0(this, class192_0, methodBase_0, bool_2);
		}
		ParameterInfo[] parameters = methodBase_0.GetParameters();
		int num = parameters.Length;
		Class205[] array = new Class205[num];
		object[] array2 = new object[num];
		Struct51 struct51_ = default(Struct51);
		try
		{
			method_92(ref struct51_, methodBase_0, bool_2);
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				Class205 @class = (array[num2] = method_4());
				if (@class is Class209 class209_)
				{
					@class = method_102(class209_);
				}
				if (@class.method_1() != null)
				{
					@class = Class205.smethod_0(null, @class.method_1()).vmethod_2(@class);
				}
				Class205 class2 = Class205.smethod_0(null, parameters[num2].ParameterType).vmethod_2(@class);
				array2[num2] = class2.vmethod_0();
			}
			Class205 class3 = null;
			if (!methodBase_0.IsStatic)
			{
				class3 = method_4();
				if (class3 != null && class3.method_1() != null)
				{
					class3 = Class205.smethod_0(null, class3.method_1()).vmethod_2(class3);
				}
			}
			object object_ = null;
			object obj = null;
			try
			{
				if (methodBase_0.IsConstructor)
				{
					object_ = Activator.CreateInstance(methodBase_0.DeclaringType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, array2, null);
					if (!(class3 is Class209))
					{
						throw new InvalidOperationException();
					}
					obj = object_;
				}
				else
				{
					if (class3 != null)
					{
						Class205 class4 = class3;
						if (class3 is Class209 class209_2)
						{
							class4 = method_102(class209_2);
						}
						obj = class4.vmethod_0();
					}
					try
					{
						if (!method_6(methodBase_0, obj, ref object_, array2))
						{
							if (bool_2 && !methodBase_0.IsStatic && obj == null)
							{
								throw new NullReferenceException();
							}
							if (!method_43(methodBase_0, obj, array, array2, bool_2, ref object_))
							{
								MethodBase methodBase_ = methodBase_0;
								object object_2 = obj;
								if (flag && !Class285.bool_0)
								{
									object_2 = Class289.smethod_0(obj, methodBase_0, out var methodInfo_);
									methodBase_ = methodInfo_;
								}
								object_ = smethod_47(methodBase_, object_2, array2, bool_2);
							}
						}
					}
					catch (TargetInvocationException ex)
					{
						Exception object_3 = ex.InnerException ?? ex;
						method_20(object_3);
					}
				}
			}
			finally
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] is Class209 class209_3)
					{
						object obj2 = array2[i];
						method_71(class209_3, Class205.smethod_0(obj2, null));
					}
				}
				if (obj != null && class3 is Class209 class5)
				{
					bool flag2 = true;
					if (class5 is Class212 class212_)
					{
						flag2 = method_7(class212_);
					}
					if (flag2)
					{
						method_71(class5, Class205.smethod_0(obj, methodBase_0.DeclaringType));
					}
				}
			}
			MethodInfo methodInfo = methodBase_0 as MethodInfo;
			if (methodInfo != null)
			{
				Type returnType = methodInfo.ReturnType;
				if (returnType != type_9)
				{
					method_59(Class205.smethod_0(object_, returnType));
				}
			}
		}
		finally
		{
			method_36(ref struct51_);
		}
	}

	private static void smethod_102(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_75(bool_2: false);
	}

	private static void smethod_103(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		class284_0.method_59(new Class228(checked(@class.method_0() switch
		{
			1 => (ushort)(uint)((Class228)@class).method_3(), 
			0 => (IntPtr.Size != 4) ? ((ushort)(ulong)(long)((Class218)@class).method_3()) : ((ushort)(uint)(int)((Class218)@class).method_3()), 
			19 => (ushort)Convert.ToUInt64(((Class220)@class).method_3()), 
			13 => (ushort)(ulong)((Class232)@class).method_3(), 
			8 => (ushort)((Class227)@class).method_3(), 
			_ => throw new InvalidOperationException(), 
		})));
	}

	private static void smethod_104(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_77();
	}

	private int method_45()
	{
		return 1803986146;
	}

	private static void smethod_105(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		FieldInfo fieldInfo = class284_0.method_69(int_);
		Class205 @class = Class205.smethod_0(class284_0.method_4().vmethod_0(), fieldInfo.FieldType);
		fieldInfo.SetValue(null, @class.vmethod_0());
	}

	private void method_46(int int_0)
	{
		Class205 @class = method_4();
		class205_3[int_0].vmethod_2(@class);
	}

	private static void smethod_106(Class284 class284_0, Class205 class205_4)
	{
		Thread.MemoryBarrier();
	}

	[DebuggerNonUserCode]
	private MethodBase method_47(int int_0)
	{
		Class491 class491_ = method_27(int_0);
		MethodBase methodBase = method_68(int_0, class491_);
		method_80(methodBase);
		return methodBase;
	}

	private FieldInfo method_48(int int_0, Class491 class491_0, ref bool bool_2)
	{
		if (class491_0.method_0() == 0)
		{
			bool_2 = false;
			return module_0.ResolveField(class491_0.method_2());
		}
		Class115 @class = (Class115)class491_0.method_4();
		Type type = method_76(@class.method_0().method_2(), bool_2: false);
		if (type.IsGenericType)
		{
			bool_2 = false;
		}
		return type.GetField(bindingAttr: smethod_107(@class.method_4()), name: @class.method_2());
	}

	private static BindingFlags smethod_107(bool bool_2)
	{
		BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.NonPublic;
		if (bool_2)
		{
			return bindingFlags | BindingFlags.Static;
		}
		return bindingFlags | BindingFlags.Instance;
	}

	private static void smethod_108(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_35(typeof(double));
	}

	private Class112 method_49(Class351 class351_2)
	{
		switch (class351_2.method_6())
		{
		default:
			throw new ArgumentOutOfRangeException();
		case 0:
		{
			Class117 class6 = new Class117();
			Class491 class7 = new Class491();
			class7.method_1(1);
			class7.method_3(class351_2.method_19());
			class6.method_5(class7);
			class6.method_1(class351_2.method_6());
			class6.method_7(class351_2.method_9());
			Class491 class8 = new Class491();
			class8.method_1(1);
			class8.method_3(class351_2.method_19());
			class6.method_13(class8);
			int num3 = class351_2.method_18();
			Class491[] array2 = new Class491[num3];
			for (int j = 0; j < num3; j++)
			{
				int num4 = j;
				Class491 class9 = new Class491();
				class9.method_1(1);
				class9.method_3(class351_2.method_19());
				array2[num4] = class9;
			}
			class6.method_9(array2);
			int num5 = class351_2.method_18();
			Class491[] array3 = new Class491[num5];
			for (int k = 0; k < num5; k++)
			{
				int num6 = k;
				Class491 class10 = new Class491();
				class10.method_1(1);
				class10.method_3(class351_2.method_19());
				array3[num6] = class10;
			}
			class6.method_11(array3);
			return class6;
		}
		case 1:
		{
			Class115 class11 = new Class115();
			Class491 class12 = new Class491();
			class12.method_1(1);
			class12.method_3(class351_2.method_19());
			class11.method_1(class12);
			class11.method_3(class351_2.method_9());
			class11.method_5(class351_2.method_5());
			return class11;
		}
		case 2:
		{
			Class116 class3 = new Class116();
			class3.method_1(class351_2.method_9());
			class3.method_5(class351_2.method_5());
			class3.method_3(class351_2.method_5());
			class3.method_11(class351_2.method_19());
			class3.method_9(class351_2.method_19());
			Class116 class4 = class3;
			int num = class351_2.method_18();
			Class491[] array = new Class491[num];
			for (int i = 0; i < num; i++)
			{
				int num2 = i;
				Class491 class5 = new Class491();
				class5.method_1(1);
				class5.method_3(class351_2.method_19());
				array[num2] = class5;
			}
			class4.method_7(array);
			return class4;
		}
		case 3:
		{
			Class114 class2 = new Class114();
			class2.method_1(class351_2.method_19());
			class2.method_3(class351_2.method_19());
			return class2;
		}
		case 4:
		{
			Class113 @class = new Class113();
			@class.method_1(class351_2.method_9());
			return @class;
		}
		}
	}

	private static Class205 smethod_109(Class205 class205_4, Class205 class205_5, bool bool_2, bool bool_3)
	{
		if (class205_4.method_0() == 1)
		{
			if (class205_5.method_0() == 1)
			{
				if (!bool_3)
				{
					int num = ((Class228)class205_4).method_3();
					int num2 = ((Class228)class205_5).method_3();
					int int_ = ((!bool_2) ? (num + num2) : checked(num + num2));
					return new Class228(int_);
				}
				uint num3 = (uint)((Class228)class205_4).method_3();
				uint num4 = (uint)((Class228)class205_5).method_3();
				uint int_2 = ((!bool_2) ? (num3 + num4) : checked(num3 + num4));
				return new Class228((int)int_2);
			}
			if (class205_5.method_0() == 13)
			{
				return smethod_10(new Class232(((Class228)class205_4).method_3()), class205_5, bool_2, bool_3);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
				{
					return smethod_109(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2, bool_3);
				}
				return smethod_10(new Class232(((Class228)class205_4).method_3()), new Class232(Convert.ToInt64(class205_5.vmethod_0())), bool_2, bool_3);
			}
		}
		if (class205_4.method_0() == 13)
		{
			if (class205_5.method_0() == 13)
			{
				return smethod_10(class205_4, class205_5, bool_2, bool_3);
			}
			if (class205_5.method_0() == 1)
			{
				return smethod_10(class205_4, new Class232(((Class228)class205_5).method_3()), bool_2, bool_3);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType2 = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType2 == typeof(long)) && !(underlyingType2 == typeof(ulong)))
				{
					return smethod_10(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2, bool_3);
				}
				return smethod_10(class205_4, new Class232(Convert.ToInt64(class205_5.vmethod_0())), bool_2, bool_3);
			}
		}
		if (class205_4.method_0() == 8 && class205_5.method_0() == 8)
		{
			Class227 @class = new Class227();
			@class.method_4(((Class227)class205_4).method_3() + ((Class227)class205_5).method_3());
			return @class;
		}
		if (class205_4.method_0() == 19)
		{
			Type underlyingType3 = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
			if (!(underlyingType3 == typeof(long)) && !(underlyingType3 == typeof(ulong)))
			{
				return smethod_109(new Class228(Convert.ToInt32(class205_4.vmethod_0())), class205_5, bool_2, bool_3);
			}
			return smethod_109(new Class232(Convert.ToInt64(class205_4.vmethod_0())), class205_5, bool_2, bool_3);
		}
		throw new InvalidOperationException();
	}

	[Conditional("DEBUG")]
	private void method_50(object object_3)
	{
	}

	private static void smethod_110(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		if (!smethod_120(class284_0.method_4(), class205_5))
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private void method_51(bool bool_2)
	{
		Class205 class205_ = method_4();
		Class205 class205_2 = method_4();
		method_59(smethod_81(class205_2, class205_, bool_2));
	}

	private static void smethod_111(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_77();
	}

	private static void smethod_112(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_35(typeof(byte));
	}

	private static void smethod_113(Class284 class284_0, Class205 class205_4)
	{
		Class231 @class = (Class231)class205_4;
		class284_0.method_41(@class.method_3());
	}

	private static void smethod_114(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_53(-1);
	}

	private long method_52()
	{
		Class205 @class = method_4();
		return @class.method_0() switch
		{
			1 => ((Class228)@class).method_3(), 
			0 => ((Class218)@class).method_3().ToInt64(), 
			20 => (long)((Class229)@class).method_3().ToUInt64(), 
			19 => Convert.ToInt64(((Class220)@class).method_3()), 
			_ => throw new Exception(Class439.smethod_0(-435407785)), 
		};
	}

	private void method_53(int int_0)
	{
		method_59(new Class228(int_0));
	}

	private static void smethod_115(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_33(1);
	}

	private static void smethod_116(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Type type = class284_0.method_76(int_, bool_2: true);
		Class209 class209_ = (Class209)class284_0.method_4();
		if (type.IsValueType)
		{
			object obj = class284_0.method_102(class209_).vmethod_0();
			if (Class548.smethod_0(type))
			{
				Class223 @class = new Class223();
				@class.method_2(type);
				class284_0.method_71(class209_, @class);
				return;
			}
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
			foreach (FieldInfo fieldInfo in fields)
			{
				fieldInfo.SetValue(obj, smethod_155(fieldInfo.FieldType));
			}
		}
		else
		{
			class284_0.method_71(class209_, new Class223());
		}
	}

	private static void smethod_117(ILGenerator ilgenerator_0, Type type_10)
	{
		if (!type_10.IsValueType && !Class548.smethod_1(type_10).IsGenericParameter)
		{
			smethod_210(ilgenerator_0, type_10);
		}
		else
		{
			ilgenerator_0.Emit(OpCodes.Unbox_Any, type_10);
		}
	}

	private Class205 method_54(Class351 class351_2, byte byte_1)
	{
		switch (byte_1)
		{
		default:
			throw new Exception(Class439.smethod_0(-435405870));
		case 0:
		{
			uint_1++;
			Class217 class3 = new Class217();
			class3.method_4(class351_2.method_7());
			return class3;
		}
		case 1:
		{
			uint_1 += 4u;
			Class221 class7 = new Class221();
			class7.method_4(class351_2.method_20());
			return class7;
		}
		case 4:
		{
			uint_1 += 4u;
			Class207 class6 = new Class207();
			class6.method_4(class351_2.method_26());
			return class6;
		}
		case 2:
		case 6:
			uint_1 += 4u;
			return new Class228(class351_2.method_19());
		case 3:
		case 7:
		{
			uint_1++;
			Class231 class5 = new Class231();
			class5.method_4(class351_2.method_6());
			return class5;
		}
		case 8:
		{
			uint_1 += 8u;
			Class227 class4 = new Class227();
			class4.method_4(class351_2.method_27());
			return class4;
		}
		case 9:
		{
			int num = class351_2.method_19();
			Class228[] array = new Class228[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = new Class228(class351_2.method_19());
			}
			uint_1 += (uint)((num + 1) * 4);
			Class216 class2 = new Class216();
			class2.method_4(array);
			return class2;
		}
		case 10:
			uint_1 += 8u;
			return new Class232(class351_2.method_21());
		case 11:
			return null;
		case 5:
		case 12:
		{
			uint_1 += 2u;
			Class219 @class = new Class219();
			@class.method_4(class351_2.method_24());
			return @class;
		}
		}
	}

	private static bool smethod_118(Class205 class205_4, Class205 class205_5)
	{
		bool result = false;
		switch (class205_4.method_0())
		{
		case 8:
		{
			double num = ((Class227)class205_4).method_3();
			double num2 = ((Class227)class205_5).method_3();
			result = !double.IsNaN(num) && !double.IsNaN(num2) && num > num2;
			break;
		}
		case 1:
			if (class205_5.method_0() == 19)
			{
				return smethod_118(class205_4, new Class228(Convert.ToInt32(((Class220)class205_5).method_3())));
			}
			result = ((Class228)class205_4).method_3() > ((Class228)class205_5).method_3();
			break;
		case 19:
			return smethod_118(new Class232(Convert.ToInt64(((Class220)class205_4).method_3())), class205_5);
		case 13:
			if (class205_5.method_0() == 19)
			{
				return smethod_118(class205_4, new Class232(Convert.ToInt64(((Class220)class205_5).method_3())));
			}
			if (class205_5.method_0() == 1)
			{
				return smethod_118(class205_4, new Class232(((Class228)class205_5).method_3()));
			}
			result = ((Class232)class205_4).method_3() > ((Class232)class205_5).method_3();
			break;
		}
		return result;
	}

	private static void smethod_119(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		FieldInfo fieldInfo = class284_0.method_69(int_);
		Class205 @class = class284_0.method_4();
		if (@class is Class209 class209_)
		{
			@class = class284_0.method_102(class209_);
		}
		object obj = @class.vmethod_0();
		if (obj == null)
		{
			throw new NullReferenceException();
		}
		class284_0.method_59(Class205.smethod_0(fieldInfo.GetValue(obj), fieldInfo.FieldType));
	}

	private void method_55(Class114 class114_0)
	{
		Class491 class491_ = method_27(class114_0.method_2());
		MethodBase methodBase = method_68(class114_0.method_2(), class491_);
		int num = class114_0.method_0();
		bool bool_ = (num & 0x40000000) != 0;
		num &= -1073741825;
		Type[] array = type_8;
		Type[] array2 = type_0;
		try
		{
			type_8 = ((methodBase is ConstructorInfo) ? null : methodBase.GetGenericArguments());
			type_0 = methodBase.DeclaringType.GetGenericArguments();
			method_99(num, type_8, type_0, bool_);
		}
		finally
		{
			type_8 = array;
			type_0 = array2;
		}
	}

	private static bool smethod_120(Class205 class205_4, Class205 class205_5)
	{
		bool result = false;
		switch (class205_4.method_0())
		{
		case 8:
			result = ((Class227)class205_4).method_3() < ((Class227)class205_5).method_3();
			break;
		case 1:
			if (class205_5.method_0() == 19)
			{
				return smethod_120(class205_4, new Class228(Convert.ToInt32(((Class220)class205_5).method_3())));
			}
			result = ((Class228)class205_4).method_3() < ((Class228)class205_5).method_3();
			break;
		case 19:
			return smethod_120(new Class232(Convert.ToInt64(((Class220)class205_4).method_3())), class205_5);
		case 13:
			if (class205_5.method_0() == 19)
			{
				return smethod_120(class205_4, new Class232(Convert.ToInt64(((Class220)class205_5).method_3())));
			}
			if (class205_5.method_0() == 1)
			{
				return smethod_120(class205_4, new Class232(((Class228)class205_5).method_3()));
			}
			result = ((Class232)class205_4).method_3() < ((Class232)class205_5).method_3();
			break;
		}
		return result;
	}

	private static void smethod_121(Class284 class284_0, Class205 class205_4)
	{
		Class270 @class = smethod_213(class284_0);
		Class443 class443_ = class284_0.class351_1.method_0();
		long num = class284_0.method_65();
		byte[] array = new Class251(@class.imethod_1(), @class.imethod_2()).method_1(class443_, @class);
		Class291 class2 = new Class291
		{
			class270_0 = @class,
			long_0 = num
		};
		@class.method_4(Class250.smethod_1(array.Length) - array.Length);
		class2.class351_0 = new Class351(class2.class443_0 = new Class444(array, 0, array.Length, bool_4: false));
		class284_0.method_5().Push(class2);
		class284_0.method_13(class2);
	}

	private static void smethod_122(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_1(((Class219)class205_4).method_3());
	}

	private static void smethod_123(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_40(bool_2: false, bool_3: false);
	}

	private static void smethod_124(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_38(((Class219)class205_4).method_3());
	}

	private bool method_56(MethodBase methodBase_0)
	{
		if (!methodBase_0.IsVirtual)
		{
			return false;
		}
		if (method_76(class192_0.method_6(), bool_2: true).IsSubclassOf(methodBase_0.DeclaringType))
		{
			return true;
		}
		return false;
	}

	private static void smethod_125(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		class284_0.method_59(new Class232(@class.method_0() switch
		{
			1 => (uint)((Class228)@class).method_3(), 
			0 => (IntPtr.Size != 4) ? ((long)((Class218)@class).method_3()) : ((uint)(int)((Class218)@class).method_3()), 
			19 => (long)Convert.ToUInt64(((Class220)@class).method_3()), 
			13 => ((Class232)@class).method_3(), 
			8 => (long)checked((ulong)((Class227)@class).method_3()), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	[Attribute1(2)]
	private bool method_57([Attribute2(1)] MethodBase methodBase_0, object object_3, ref object object_4, [Attribute2(new byte[] { 1, 2 })] object[] object_5)
	{
		if (!methodBase_0.IsStatic && object_3 != null && methodBase_0.Name.Equals(Class439.smethod_0(-435407097), StringComparison.Ordinal) && methodBase_0 is MethodInfo { ReturnType: var returnType } && returnType.IsByRef)
		{
			Type elementType = returnType.GetElementType();
			int num = object_5.Length;
			if (num >= 1 && object_5[0] is int)
			{
				int[] array = new int[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = (int)object_5[i];
				}
				Class214 @class = new Class214();
				@class.method_6((Array)object_3);
				@class.method_8(array);
				@class.method_4(elementType);
				object_4 = @class;
				return true;
			}
		}
		return false;
	}

	private static void smethod_126(Class284 class284_0, Class205 class205_4)
	{
		Class227 @class = (Class227)class284_0.method_4();
		if (double.IsNaN(@class.method_3()) || double.IsInfinity(@class.method_3()))
		{
			throw new OverflowException(Class439.smethod_0(-435407064));
		}
		class284_0.method_59(@class);
	}

	private static void smethod_127(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_85(typeof(double));
	}

	private void method_58(Class192 class192_1)
	{
		if (smethod_22() && !class192_0.method_13() && class192_1.method_13() && !class192_1.method_14())
		{
			string string_ = method_18(class192_1);
			throw smethod_97(method_18(class192_0), string_);
		}
	}

	private static void smethod_128(Class284 class284_0, Class205 class205_4)
	{
		throw new NotSupportedException(Class439.smethod_0(-435407724));
	}

	private static void smethod_129(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		UIntPtr uintptr_ = @class.method_0() switch
		{
			8 => new UIntPtr((ulong)((Class227)@class).method_3()), 
			1 => new UIntPtr((uint)((Class228)@class).method_3()), 
			19 => new UIntPtr(Convert.ToUInt64(((Class220)@class).method_3())), 
			13 => new UIntPtr((ulong)((Class232)@class).method_3()), 
			_ => throw new InvalidOperationException(), 
		};
		Class229 class2 = new Class229();
		class2.method_4(uintptr_);
		class284_0.method_59(class2);
	}

	private static void smethod_130(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		class284_0.method_59(new Class228(@class.method_0() switch
		{
			1 => ((Class228)@class).method_3(), 
			0 => (IntPtr.Size != 4) ? ((int)checked((uint)(ulong)(long)((Class218)@class).method_3())) : ((int)((Class218)@class).method_3()), 
			19 => (int)checked((uint)Convert.ToUInt64(((Class220)@class).method_3())), 
			13 => (int)checked((uint)(ulong)((Class232)@class).method_3()), 
			8 => (int)checked((uint)((Class227)@class).method_3()), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	private static void smethod_131(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Type type_ = class284_0.method_76(int_, bool_2: true);
		Class205 class205_5 = class284_0.method_4();
		if (!class284_0.method_82(class205_5, type_))
		{
			throw new InvalidCastException();
		}
		class284_0.method_59(class205_5);
	}

	private static void smethod_132(Class284 class284_0, Class205 class205_4)
	{
		if (class284_0.object_1 == null)
		{
			throw new InvalidOperationException();
		}
		class284_0.method_20(class284_0.object_1);
	}

	private static void smethod_133(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		Class205 @class = class284_0.method_4();
		if ((@class.method_0() != 8) ? (!smethod_118(@class, class205_5)) : (!smethod_145(@class, class205_5)))
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private static void smethod_134(Class284 class284_0, Class205 class205_4)
	{
		Class219 @class = (Class219)class205_4;
		Class210 class2 = new Class210();
		class2.method_4(class284_0.class205_3[@class.method_3()]);
		class284_0.method_59(class2);
	}

	private static void smethod_135(object object_3)
	{
		throw (Exception)object_3;
	}

	private static void smethod_136(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_85(typeof(int));
	}

	private static void smethod_137(Class284 class284_0, Class205 class205_4)
	{
		throw new NotSupportedException(Class439.smethod_0(-435407365));
	}

	private void method_59(Class205 class205_4)
	{
		if (class205_4 == null)
		{
			throw new ArgumentNullException(Class439.smethod_0(-435406724));
		}
		Class205 @class;
		if (class205_4.method_1() != null)
		{
			@class = class205_4;
		}
		else
		{
			switch (class205_4.method_0())
			{
			case 26:
			{
				Class228 class9 = new Class228(((Class206)class205_4).method_3());
				class9.method_2(class205_4.method_1());
				@class = class9;
				break;
			}
			case 22:
			{
				Class227 class7 = new Class227();
				class7.method_4(((Class207)class205_4).method_3());
				class7.method_2(class205_4.method_1());
				@class = class7;
				break;
			}
			case 3:
			{
				Class228 class8 = new Class228((int)((Class221)class205_4).method_3());
				class8.method_2(class205_4.method_1());
				@class = class8;
				break;
			}
			case 6:
			{
				Class228 class10 = new Class228(((Class230)class205_4).method_3());
				class10.method_2(class205_4.method_1());
				@class = class10;
				break;
			}
			case 7:
			{
				object obj = class205_4.vmethod_0();
				if (obj == null)
				{
					@class = class205_4;
					break;
				}
				Type type = obj.GetType();
				if (type.HasElementType && !type.IsArray)
				{
					type = type.GetElementType();
				}
				@class = ((!(type != null) || type.IsValueType || type.IsEnum) ? Class205.smethod_0(obj, type) : class205_4);
				break;
			}
			case 12:
			{
				Class228 class6 = new Class228(((Class231)class205_4).method_3());
				class6.method_2(class205_4.method_1());
				@class = class6;
				break;
			}
			default:
				@class = class205_4;
				break;
			case 14:
			{
				Class232 class5 = new Class232((long)((Class222)class205_4).method_3());
				class5.method_2(class205_4.method_1());
				@class = class5;
				break;
			}
			case 15:
			{
				Class228 class4 = new Class228(((Class226)class205_4).method_3() ? 1 : 0);
				class4.method_2(class205_4.method_1());
				@class = class4;
				break;
			}
			case 16:
			{
				Class228 class3 = new Class228(((Class219)class205_4).method_3());
				class3.method_2(class205_4.method_1());
				@class = class3;
				break;
			}
			case 17:
			{
				Class228 class2 = new Class228(((Class217)class205_4).method_3());
				class2.method_2(class205_4.method_1());
				@class = class2;
				break;
			}
			}
		}
		if (class205_0 != null)
		{
			if (class205_1 != null)
			{
				stack_2.Push(class205_1);
			}
			class205_1 = class205_0;
		}
		class205_0 = @class;
	}

	private static void smethod_138(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_33(3);
	}

	private static void smethod_139(Class284 class284_0, Class205 class205_4)
	{
	}

	private bool method_60(MethodInfo methodInfo_0, Class117 class117_0, Type[] type_10, out int int_0)
	{
		int_0 = 0;
		if (!methodInfo_0.IsGenericMethodDefinition)
		{
			return false;
		}
		ParameterInfo[] parameters = methodInfo_0.GetParameters();
		if (parameters.Length != class117_0.method_8().Length)
		{
			return false;
		}
		if (methodInfo_0.GetGenericArguments().Length != class117_0.method_10().Length)
		{
			return false;
		}
		int num = -1;
		while (true)
		{
			if (num < parameters.Length)
			{
				Type type = ((num == -1) ? methodInfo_0.ReturnType : parameters[num].ParameterType);
				if (type_10 != null && type.IsGenericParameter && type.DeclaringMethod != null)
				{
					type = type_10[type.GenericParameterPosition] ?? type;
				}
				Class491 @class = ((num == -1) ? class117_0.method_12() : class117_0.method_8()[num]);
				if (@class != null)
				{
					if (!method_97(type, @class, out var int_))
					{
						break;
					}
					if (num >= 0)
					{
						int_0 += int_;
					}
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	private object method_61(Stream stream_1, int int_0, object[] object_3, Type[] type_10, Type[] type_11, object[] object_4)
	{
		stream_0 = stream_1;
		method_66(stream_1, int_0, null);
		return method_90(object_3, type_10, type_11, object_4);
	}

	private static void smethod_140(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_1(1);
	}

	private static void smethod_141(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		class284_0.method_59(new Class228(checked(@class.method_0() switch
		{
			1 => (sbyte)(uint)((Class228)@class).method_3(), 
			0 => (IntPtr.Size != 4) ? ((sbyte)(ulong)(long)((Class218)@class).method_3()) : ((sbyte)(uint)(int)((Class218)@class).method_3()), 
			19 => (sbyte)Convert.ToUInt64(((Class220)@class).method_3()), 
			13 => (sbyte)(ulong)((Class232)@class).method_3(), 
			8 => (sbyte)((Class227)@class).method_3(), 
			_ => throw new InvalidOperationException(), 
		})));
	}

	private static void smethod_142(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_105();
		class284_0.method_59(@class.vmethod_3());
	}

	private static void smethod_143(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_26(bool_2: true);
	}

	private static void smethod_144(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Class491 @class = class284_0.method_27(int_);
		object obj = ((@class.method_0() == 0) ? class284_0.method_32(@class.method_2()) : (@class.method_4().vmethod_0() switch
		{
			0 => class284_0.method_47(int_).MethodHandle, 
			1 => class284_0.method_69(int_).FieldHandle, 
			2 => class284_0.method_76(int_, bool_2: true).TypeHandle, 
			_ => throw new InvalidOperationException(), 
		}));
		Class223 class2 = new Class223();
		class2.method_4(obj);
		class284_0.method_59(class2);
	}

	private static bool smethod_145(Class205 class205_4, Class205 class205_5)
	{
		bool flag = false;
		switch (class205_4.method_0())
		{
		case 1:
			return (uint)((Class228)class205_4).method_3() > (uint)((Class228)class205_5).method_3();
		case 0:
			if (class205_5.method_0() == 7 && class205_5.vmethod_0() == null)
			{
				return ((Class218)class205_4).method_3() != IntPtr.Zero;
			}
			return ((Class218)class205_4).method_3() != ((Class218)class205_5).method_3();
		case 8:
		{
			double num3 = ((Class227)class205_4).method_3();
			double num4 = ((Class227)class205_5).method_3();
			return num3 > num4 || double.IsNaN(num3) || double.IsNaN(num4);
		}
		case 7:
			return ((Class223)class205_4).method_3() != ((Class223)class205_5).method_3();
		case 19:
		{
			long num = Convert.ToInt64(((Class220)class205_4).method_3());
			long num2 = ((class205_5.method_0() != 1) ? Convert.ToInt64(((Class220)class205_5).method_3()) : ((Class228)class205_5).method_3());
			return num > num2;
		}
		case 13:
			return (ulong)((Class232)class205_4).method_3() > (ulong)((Class232)class205_5).method_3();
		default:
			return class205_4.vmethod_0() != class205_5.vmethod_0();
		case 25:
			if (class205_5.method_0() == 7 && class205_5.vmethod_0() == null)
			{
				return true;
			}
			return ((Class208)class205_4).method_3() != ((Class208)class205_5).method_3();
		case 20:
			if (class205_5.method_0() == 7 && class205_5.vmethod_0() == null)
			{
				return ((Class229)class205_4).method_3() != UIntPtr.Zero;
			}
			return ((Class229)class205_4).method_3() != ((Class229)class205_5).method_3();
		}
	}

	private void method_62()
	{
		if (stack_0.Count == 0)
		{
			if (bool_1)
			{
				method_20(object_1);
			}
			return;
		}
		Struct49 @struct = stack_0.Pop();
		if (@struct.method_1() != null)
		{
			Class223 @class = new Class223();
			@class.vmethod_1(@struct.method_1());
			method_59(@class);
		}
		else
		{
			method_10();
		}
		method_81(@struct.method_0());
	}

	private static void smethod_146(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		if (!smethod_57(class284_0.method_4(), class205_5))
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private static void smethod_147(Class284 class284_0, Class205 class205_4)
	{
		object object_ = class284_0.method_4().vmethod_0();
		long num = class284_0.method_52();
		Array array = (Array)class284_0.method_4().vmethod_0();
		Type elementType = array.GetType().GetElementType();
		if (elementType == typeof(sbyte))
		{
			Class205 @class = Class205.smethod_0(object_, typeof(sbyte));
			((sbyte[])array)[num] = (sbyte)@class.vmethod_0();
		}
		else if (elementType == typeof(byte))
		{
			Class205 class2 = Class205.smethod_0(object_, typeof(byte));
			((byte[])array)[num] = (byte)class2.vmethod_0();
		}
		else if (elementType == typeof(bool))
		{
			Class205 class3 = Class205.smethod_0(object_, typeof(bool));
			((bool[])array)[num] = (bool)class3.vmethod_0();
		}
		else if (elementType.IsEnum)
		{
			class284_0.method_30(elementType, object_, num, array);
		}
		else
		{
			class284_0.method_30(typeof(sbyte), object_, num, array);
		}
	}

	public object method_63(Stream stream_1, string string_0, object[] object_3)
	{
		return method_104(stream_1, string_0, object_3, null, null, null);
	}

	private void method_64(bool bool_2)
	{
		Class205 @class = method_4();
		bool flag = IntPtr.Size == 4;
		IntPtr intptr_;
		switch (@class.method_0())
		{
		case 8:
		{
			double num2 = ((Class227)@class).method_3();
			intptr_ = ((!flag) ? ((!bool_2) ? new IntPtr((long)num2) : new IntPtr(checked((long)num2))) : ((!bool_2) ? new IntPtr((int)num2) : new IntPtr(checked((int)num2))));
			break;
		}
		case 1:
		{
			int value = ((Class228)@class).method_3();
			intptr_ = ((!bool_2) ? new IntPtr(value) : new IntPtr(value));
			break;
		}
		default:
			throw new InvalidOperationException();
		case 19:
			intptr_ = ((!bool_2) ? new IntPtr((long)Convert.ToUInt64(((Class220)@class).method_3())) : new IntPtr(checked((long)Convert.ToUInt64(((Class220)@class).method_3()))));
			break;
		case 13:
		{
			long num = ((Class232)@class).method_3();
			intptr_ = ((!flag) ? ((!bool_2) ? new IntPtr(num) : new IntPtr(num)) : ((!bool_2) ? new IntPtr((int)num) : new IntPtr(checked((int)num))));
			break;
		}
		}
		Class218 class2 = new Class218();
		class2.method_4(intptr_);
		method_59(class2);
	}

	private long method_65()
	{
		return class351_1.method_0().vmethod_4() + long_0;
	}

	private static void smethod_148(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		if (@class.method_0() != 1)
		{
			throw new InvalidOperationException();
		}
		int num = ((Class228)@class).method_3();
		Stack<Class291> stack = class284_0.method_5();
		if (stack.Count < 2)
		{
			throw new InvalidOperationException();
		}
		using Class291 class2 = stack.Pop();
		if (class2 == null || class2.class270_0.imethod_0() != num)
		{
			throw new InvalidOperationException();
		}
		Class291 class291_ = stack.Peek();
		class284_0.method_13(class291_);
		class284_0.uint_1 += (uint)class2.class270_0.method_3();
		class284_0.method_39(class284_0.uint_1);
	}

	private static void smethod_149(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_4();
	}

	private static void smethod_150(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_41(0);
	}

	private static void smethod_151(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_59(class205_4);
	}

	private static void smethod_152(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_53(5);
	}

	private static void smethod_153(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		Class205 class205_6 = class284_0.method_4();
		class284_0.method_59(new Class228(smethod_145(class205_6, class205_5) ? 1 : 0));
	}

	private static void smethod_154(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_85(typeof(ushort));
	}

	public static object smethod_155(Type type_10)
	{
		if (type_10.IsValueType)
		{
			return Activator.CreateInstance(type_10);
		}
		return null;
	}

	private void method_66(Stream stream_1, long long_1, string string_0)
	{
		int int_ = method_45();
		Class445 class443_ = new Class445(stream_1, int_);
		class351_0 = new Class351(class443_);
		if (string_0 != null)
		{
			long_1 = method_29(string_0);
		}
		Class443 @class = class351_0.method_0();
		lock (@class)
		{
			@class.vmethod_9(long_1, 0);
			method_91(class351_0);
			class192_0 = method_9(class351_0);
			class317_0 = smethod_194(class351_0);
			byte_0 = smethod_202(class351_0);
		}
		method_95();
	}

	private void method_67(bool bool_2)
	{
		Class205 @class = method_4();
		bool flag = IntPtr.Size == 4;
		checked
		{
			IntPtr intptr_;
			switch (@class.method_0())
			{
			case 8:
			{
				double num2 = ((Class227)@class).method_3();
				intptr_ = ((!flag) ? ((!bool_2) ? new IntPtr(unchecked((long)num2)) : new IntPtr((long)(ulong)num2)) : ((!bool_2) ? new IntPtr(unchecked((int)(ulong)num2)) : new IntPtr((int)(ulong)num2)));
				break;
			}
			case 1:
			{
				int num3 = ((Class228)@class).method_3();
				intptr_ = ((!flag) ? ((!bool_2) ? new IntPtr(unchecked((uint)num3)) : new IntPtr((uint)num3)) : ((!bool_2) ? new IntPtr(num3) : new IntPtr((int)(uint)num3)));
				break;
			}
			default:
				throw new InvalidOperationException();
			case 19:
				intptr_ = ((!bool_2) ? new IntPtr(Convert.ToInt64(((Class220)@class).method_3())) : new IntPtr(Convert.ToInt64(((Class220)@class).method_3())));
				break;
			case 13:
			{
				long num = ((Class232)@class).method_3();
				intptr_ = ((!flag) ? ((!bool_2) ? new IntPtr(num) : new IntPtr((long)(ulong)num)) : ((!bool_2) ? new IntPtr(unchecked((int)num)) : new IntPtr((int)(ulong)num)));
				break;
			}
			}
			Class218 class2 = new Class218();
			class2.method_4(intptr_);
			method_59(class2);
		}
	}

	private static void smethod_156(ILGenerator ilgenerator_0, int int_0)
	{
		switch (int_0)
		{
		case -1:
			ilgenerator_0.Emit(OpCodes.Ldc_I4_M1);
			return;
		case 0:
			ilgenerator_0.Emit(OpCodes.Ldc_I4_0);
			return;
		case 1:
			ilgenerator_0.Emit(OpCodes.Ldc_I4_1);
			return;
		case 2:
			ilgenerator_0.Emit(OpCodes.Ldc_I4_2);
			return;
		case 3:
			ilgenerator_0.Emit(OpCodes.Ldc_I4_3);
			return;
		case 4:
			ilgenerator_0.Emit(OpCodes.Ldc_I4_4);
			return;
		case 5:
			ilgenerator_0.Emit(OpCodes.Ldc_I4_5);
			return;
		case 6:
			ilgenerator_0.Emit(OpCodes.Ldc_I4_6);
			return;
		case 7:
			ilgenerator_0.Emit(OpCodes.Ldc_I4_7);
			return;
		case 8:
			ilgenerator_0.Emit(OpCodes.Ldc_I4_8);
			return;
		}
		if (int_0 > -129 && int_0 < 128)
		{
			ilgenerator_0.Emit(OpCodes.Ldc_I4_S, (sbyte)int_0);
		}
		else
		{
			ilgenerator_0.Emit(OpCodes.Ldc_I4, int_0);
		}
	}

	private static void smethod_157(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_64(bool_2: false);
	}

	private static void smethod_158(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_72(bool_2: true, bool_3: false);
	}

	private static bool smethod_159(Class205 class205_4, Class205 class205_5)
	{
		bool result = false;
		switch (class205_4.method_0())
		{
		case 8:
		{
			double num = ((Class227)class205_4).method_3();
			double num2 = ((Class227)class205_5).method_3();
			result = num < num2 || double.IsNaN(num) || double.IsNaN(num2);
			break;
		}
		case 1:
			if (class205_5.method_0() == 19)
			{
				return smethod_159(class205_4, new Class228(Convert.ToInt32(((Class220)class205_5).method_3())));
			}
			result = (uint)((Class228)class205_4).method_3() < (uint)((Class228)class205_5).method_3();
			break;
		case 19:
			return smethod_159(new Class232(Convert.ToInt64(((Class220)class205_4).method_3())), class205_5);
		case 13:
			if (class205_5.method_0() == 19)
			{
				return smethod_159(class205_4, new Class232(Convert.ToInt64(((Class220)class205_5).method_3())));
			}
			if (class205_5.method_0() == 1)
			{
				return smethod_159(class205_4, new Class232(((Class228)class205_5).method_3()));
			}
			result = (ulong)((Class232)class205_4).method_3() < (ulong)((Class232)class205_5).method_3();
			break;
		}
		return result;
	}

	private static void smethod_160(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		Class205 class205_6 = class284_0.method_4();
		class284_0.method_59(class284_0.method_96(class205_6, class205_5));
	}

	private static void smethod_161(Class284 class284_0, Class205 class205_4)
	{
		Class228 @class = (Class228)class205_4;
		MethodBase methodBase_ = class284_0.method_47(@class.method_3());
		class284_0.method_44(methodBase_, bool_2: false);
	}

	private static void smethod_162(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		FieldInfo fieldInfo_ = class284_0.method_69(int_);
		class284_0.method_59(new Class212(fieldInfo_, null));
	}

	private static void smethod_163(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_89(bool_2: false);
	}

	private static Delegate24 smethod_164(Struct50 struct50_0)
	{
		Delegate24 value;
		lock (dictionary_0)
		{
			dictionary_0.TryGetValue(struct50_0, out value);
		}
		if (value != null)
		{
			return value;
		}
		MethodBase methodBase = struct50_0.method_0();
		lock (dictionary_4)
		{
			while (dictionary_4.ContainsKey(methodBase))
			{
				Monitor.Wait(dictionary_4);
			}
			dictionary_4[methodBase] = null;
		}
		try
		{
			lock (dictionary_0)
			{
				dictionary_0.TryGetValue(struct50_0, out value);
			}
			if (value == null)
			{
				value = smethod_13(methodBase, struct50_0.method_1());
				lock (dictionary_0)
				{
					dictionary_0[struct50_0] = value;
				}
			}
			return value;
		}
		finally
		{
			lock (dictionary_4)
			{
				dictionary_4.Remove(methodBase);
				Monitor.PulseAll(dictionary_4);
			}
		}
	}

	[DebuggerNonUserCode]
	private MethodBase method_68(int int_0, Class491 class491_0)
	{
		lock (dictionary_2)
		{
			bool flag = true;
			if (dictionary_2.TryGetValue(int_0, out var value))
			{
				return (MethodBase)value;
			}
			if (class491_0.method_0() == 0)
			{
				MethodBase methodBase = module_0.ResolveMethod(class491_0.method_2());
				if (flag)
				{
					dictionary_2.Add(int_0, methodBase);
				}
				return methodBase;
			}
			Class117 @class = (Class117)class491_0.method_4();
			if (@class.method_3())
			{
				return method_42(@class);
			}
			Type type = method_76(@class.method_4().method_2(), bool_2: false);
			Type type2 = method_76(@class.method_12().method_2(), bool_2: true);
			Type[] array = new Type[@class.method_8().Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = method_76(@class.method_8()[i].method_2(), bool_2: true);
			}
			if (type.IsGenericType)
			{
				flag = false;
			}
			if (@class.method_6() == Class439.smethod_0(-435407087))
			{
				ConstructorInfo constructorInfo = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, CallingConventions.Any, array, null) ?? throw new Exception();
				if (flag)
				{
					dictionary_2.Add(int_0, constructorInfo);
				}
				return constructorInfo;
			}
			BindingFlags bindingAttr = smethod_107(@class.method_2());
			MethodBase methodBase2 = null;
			try
			{
				methodBase2 = type.GetMethod(@class.method_6(), bindingAttr, null, CallingConventions.Any, array, null);
			}
			catch (AmbiguousMatchException)
			{
				MethodInfo[] methods = type.GetMethods(bindingAttr);
				foreach (MethodInfo methodInfo in methods)
				{
					if (methodInfo.Name != @class.method_6() || methodInfo.ReturnType != type2)
					{
						continue;
					}
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length != array.Length)
					{
						continue;
					}
					bool flag2 = false;
					for (int k = 0; k < array.Length; k++)
					{
						if (parameters[k].ParameterType != array[k])
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						methodBase2 = methodInfo;
						break;
					}
				}
			}
			if (methodBase2 == null)
			{
				throw new Exception(string.Format(Class439.smethod_0(-435407123), type.Name, @class.method_6()));
			}
			if (flag)
			{
				dictionary_2.Add(int_0, methodBase2);
			}
			return methodBase2;
		}
	}

	private FieldInfo method_69(int int_0)
	{
		lock (dictionary_2)
		{
			bool bool_ = true;
			FieldInfo fieldInfo;
			if (dictionary_2.TryGetValue(int_0, out var value))
			{
				fieldInfo = (FieldInfo)value;
			}
			else
			{
				Class491 class491_ = method_27(int_0);
				fieldInfo = method_48(int_0, class491_, ref bool_);
				if (bool_)
				{
					dictionary_2.Add(int_0, fieldInfo);
				}
			}
			method_80(fieldInfo);
			return fieldInfo;
		}
	}

	private static void smethod_165(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_46(((Class219)class205_4).method_3());
	}

	private int method_70()
	{
		return 349460460;
	}

	private static void smethod_166(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_59(class205_4);
	}

	private static void smethod_167(Class284 class284_0, Class205 class205_4)
	{
		Class228 @class = (Class228)class205_4;
		MethodBase methodBase = class284_0.method_47(@class.method_3());
		Type declaringType = methodBase.DeclaringType;
		Type type = class284_0.method_4().vmethod_0().GetType();
		ParameterInfo[] parameters = methodBase.GetParameters();
		Type[] array = new Type[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			array[i] = parameters[i].ParameterType;
		}
		MethodBase methodBase2 = null;
		Type type2 = type;
		while (type2 != null && type2 != declaringType)
		{
			MethodInfo method = type2.GetMethod(methodBase.Name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetProperty | BindingFlags.SetProperty | BindingFlags.ExactBinding, null, CallingConventions.Any, array, null);
			if (!(method != null) || !(method.GetBaseDefinition() == methodBase))
			{
				type2 = type2.BaseType;
				continue;
			}
			methodBase2 = method;
			break;
		}
		if (methodBase2 == null)
		{
			methodBase2 = methodBase;
		}
		Class225 class2 = new Class225();
		class2.method_4(methodBase2);
		class284_0.method_59(class2);
	}

	private static void smethod_168(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		string string_ = class284_0.method_22(int_);
		Class224 @class = new Class224();
		@class.method_4(string_);
		class284_0.method_59(@class);
	}

	private static Class205 smethod_169(Class205 class205_4, Class205 class205_5, bool bool_2)
	{
		if (class205_4.method_0() == 1)
		{
			if (class205_5.method_0() == 1)
			{
				if (!bool_2)
				{
					int num = ((Class228)class205_4).method_3();
					int num2 = ((Class228)class205_5).method_3();
					return new Class228(num >> num2);
				}
				int num3 = ((Class228)class205_4).method_3();
				int num4 = ((Class228)class205_5).method_3();
				return new Class228(num3 >>> num4);
			}
			if (class205_5.method_0() == 19)
			{
				return smethod_169(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2);
			}
		}
		if (class205_4.method_0() == 13)
		{
			if (class205_5.method_0() == 1)
			{
				if (!bool_2)
				{
					long num5 = ((Class232)class205_4).method_3();
					int num6 = ((Class228)class205_5).method_3();
					return new Class232(num5 >> num6);
				}
				long num7 = ((Class232)class205_4).method_3();
				int num8 = ((Class228)class205_5).method_3();
				return new Class232(num7 >>> num8);
			}
			if (class205_5.method_0() == 19)
			{
				return smethod_169(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2);
			}
		}
		if (class205_4.method_0() == 19)
		{
			Type underlyingType = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
			if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
			{
				return smethod_169(new Class228(Convert.ToInt32(class205_4.vmethod_0())), class205_5, bool_2);
			}
			return smethod_169(new Class232(Convert.ToInt64(class205_4.vmethod_0())), class205_5, bool_2);
		}
		throw new InvalidOperationException();
	}

	private static bool smethod_170(object object_3)
	{
		return RemotingServices.IsTransparentProxy(object_3);
	}

	private static void smethod_171(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_35(typeof(long));
	}

	private void method_71(Class209 class209_0, Class205 class205_4)
	{
		switch (class209_0.method_0())
		{
		case 2:
			((Class210)class209_0).method_3().vmethod_2(class205_4);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case 11:
		case 24:
		{
			Class213 class4 = (Class213)class209_0;
			Class205 class5 = Class205.smethod_0(class205_4.vmethod_0(), class4.method_3());
			class4.vmethod_5(class5.vmethod_0());
			break;
		}
		case 23:
			class205_2[((Class211)class209_0).method_3()].vmethod_2(class205_4);
			break;
		case 18:
		{
			Class212 @class = (Class212)class209_0;
			FieldInfo fieldInfo = @class.method_5();
			Class205 class2 = Class205.smethod_0(class205_4.vmethod_0(), fieldInfo.FieldType);
			fieldInfo.SetValue(@class.method_3(), class2.vmethod_0());
			Class209 class3 = @class.method_7();
			if (class3 != null && fieldInfo.DeclaringType.IsValueType)
			{
				method_71(class3, Class205.smethod_0(@class.method_3(), null));
			}
			break;
		}
		}
	}

	private void method_72(bool bool_2, bool bool_3)
	{
		Class205 class205_ = method_4();
		Class205 class205_2 = method_4();
		method_59(smethod_238(class205_2, class205_, bool_2, bool_3));
	}

	private static string smethod_172(MethodBase methodBase_0)
	{
		Type declaringType = methodBase_0.DeclaringType;
		ParameterInfo[] parameters = methodBase_0.GetParameters();
		string[] array = new string[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameterInfo = parameters[i];
			array[i] = string.Format(Class439.smethod_0(-435406703), parameterInfo.ParameterType, parameterInfo.Name);
		}
		string text = string.Join(Class439.smethod_0(-435407005), array);
		return declaringType.FullName + Class439.smethod_0(-435407579) + methodBase_0.Name + Class439.smethod_0(-435406984) + text + Class439.smethod_0(-435406992);
	}

	private static void smethod_173(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Type type_ = class284_0.method_76(int_, bool_2: true);
		Class205 class205_5 = class284_0.method_4();
		if (class284_0.method_82(class205_5, type_))
		{
			class284_0.method_59(class205_5);
		}
		else
		{
			class284_0.method_59(new Class223());
		}
	}

	private void method_73()
	{
	}

	private static void smethod_174(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_1(3);
	}

	private static void smethod_175(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		Class205 class205_6 = class284_0.method_4();
		class284_0.method_59(class284_0.method_107(class205_6, class205_5));
	}

	private void method_74(bool bool_2)
	{
		Class205 @class = method_4();
		sbyte int_ = @class.method_0() switch
		{
			1 => (!bool_2) ? ((sbyte)((Class228)@class).method_3()) : checked((sbyte)((Class228)@class).method_3()), 
			0 => (IntPtr.Size != 4) ? ((!bool_2) ? ((sbyte)(long)((Class218)@class).method_3()) : checked((sbyte)(long)((Class218)@class).method_3())) : ((!bool_2) ? ((sbyte)(int)((Class218)@class).method_3()) : checked((sbyte)(int)((Class218)@class).method_3())), 
			19 => (!bool_2) ? ((sbyte)Convert.ToUInt64(((Class220)@class).method_3())) : checked((sbyte)Convert.ToUInt64(((Class220)@class).method_3())), 
			13 => (!bool_2) ? ((sbyte)((Class232)@class).method_3()) : checked((sbyte)((Class232)@class).method_3()), 
			8 => (!bool_2) ? ((sbyte)((Class227)@class).method_3()) : checked((sbyte)((Class227)@class).method_3()), 
			_ => throw new InvalidOperationException(), 
		};
		Class228 class2 = new Class228();
		class2.method_4(int_);
		method_59(class2);
	}

	private static void smethod_176(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_85(type_1);
	}

	private void method_75(bool bool_2)
	{
		Class205 @class = method_4();
		method_59(new Class228(@class.method_0() switch
		{
			8 => (!bool_2) ? ((ushort)((Class227)@class).method_3()) : checked((ushort)((Class227)@class).method_3()), 
			1 => (!bool_2) ? ((ushort)((Class228)@class).method_3()) : checked((ushort)(uint)((Class228)@class).method_3()), 
			0 => (IntPtr.Size != 4) ? ((!bool_2) ? ((ushort)(long)((Class218)@class).method_3()) : checked((ushort)(ulong)(long)((Class218)@class).method_3())) : ((!bool_2) ? ((ushort)(int)((Class218)@class).method_3()) : checked((ushort)(int)((Class218)@class).method_3())), 
			20 => (UIntPtr.Size != 4) ? ((!bool_2) ? ((ushort)(ulong)((Class229)@class).method_3()) : checked((ushort)(ulong)((Class229)@class).method_3())) : ((!bool_2) ? ((ushort)(uint)((Class229)@class).method_3()) : checked((ushort)(uint)((Class229)@class).method_3())), 
			19 => (!bool_2) ? ((ushort)Convert.ToUInt64(((Class220)@class).method_3())) : checked((ushort)Convert.ToUInt64(((Class220)@class).method_3())), 
			13 => (!bool_2) ? ((ushort)((Class232)@class).method_3()) : checked((ushort)(ulong)((Class232)@class).method_3()), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	private static void smethod_177(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_23(typeof(float));
	}

	private static void smethod_178(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_72(bool_2: false, bool_3: false);
	}

	private static void smethod_179(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_101(bool_2: true, bool_3: true);
	}

	private static void smethod_180(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_35(typeof(sbyte));
	}

	private Type method_76(int int_0, bool bool_2)
	{
		Type type;
		lock (dictionary_2)
		{
			bool bool_3 = true;
			if (dictionary_2.TryGetValue(int_0, out var value))
			{
				type = (Type)value;
			}
			else
			{
				Class491 class491_ = method_27(int_0);
				type = method_25(int_0, class491_, ref bool_3, bool_2);
				if (bool_3)
				{
					dictionary_2.Add(int_0, type);
				}
			}
		}
		if (bool_2)
		{
			method_80(type);
		}
		return type;
	}

	private static void smethod_181(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_83(bool_2: true);
	}

	private static void smethod_182(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_1(0);
	}

	private static void smethod_183(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		class284_0.method_59(new Class228(checked(@class.method_0() switch
		{
			1 => (int)(uint)((Class228)@class).method_3(), 
			0 => (IntPtr.Size != 4) ? ((int)(ulong)(long)((Class218)@class).method_3()) : ((int)(uint)(int)((Class218)@class).method_3()), 
			19 => (int)Convert.ToUInt64(((Class220)@class).method_3()), 
			13 => (int)(ulong)((Class232)@class).method_3(), 
			8 => (int)((Class227)@class).method_3(), 
			_ => throw new InvalidOperationException(), 
		})));
	}

	private static void smethod_184(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_85(typeof(float));
	}

	private static void smethod_185(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_16(bool_2: true);
	}

	private void method_77()
	{
		Class205 class205_ = method_4();
		Class209 class209_ = (Class209)method_4();
		method_71(class209_, class205_);
	}

	private static void smethod_186(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		FieldInfo fieldInfo = class284_0.method_69(int_);
		Class205 @class = class284_0.method_4();
		Class205 class2 = class284_0.method_4();
		Class209 class3 = class2 as Class209;
		object obj = ((class3 == null) ? class2.vmethod_0() : class284_0.method_102(class3).vmethod_0());
		if (obj == null)
		{
			throw new NullReferenceException();
		}
		Class205 class4 = Class205.smethod_0(@class.vmethod_0(), fieldInfo.FieldType);
		fieldInfo.SetValue(obj, class4.vmethod_0());
		if (class3 != null && obj != null && obj.GetType().IsValueType)
		{
			class284_0.method_71(class3, Class205.smethod_0(obj, null));
		}
	}

	private Class205 method_78(Class205 class205_4)
	{
		if (class205_4.method_0() == 1)
		{
			return new Class228(-((Class228)class205_4).method_3());
		}
		if (class205_4.method_0() == 13)
		{
			return new Class232(-((Class232)class205_4).method_3());
		}
		if (class205_4.method_0() == 8)
		{
			Class227 @class = new Class227();
			@class.method_4(0.0 - ((Class227)class205_4).method_3());
			return @class;
		}
		if (class205_4.method_0() == 19)
		{
			Type underlyingType = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
			if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
			{
				return method_78(new Class228(Convert.ToInt32(class205_4.vmethod_0())));
			}
			return method_78(new Class232(Convert.ToInt64(class205_4.vmethod_0())));
		}
		throw new InvalidOperationException();
	}

	private static void smethod_187(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_77();
	}

	private static Class205 smethod_188(Class205 class205_4, Class205 class205_5, bool bool_2)
	{
		if (!bool_2)
		{
			long num = ((Class232)class205_4).method_3();
			long num2 = ((Class232)class205_5).method_3();
			return new Class232(num / num2);
		}
		long num3 = ((Class232)class205_4).method_3();
		ulong num4 = (ulong)((Class232)class205_5).method_3();
		return new Class232((long)((ulong)num3 / num4));
	}

	private static void smethod_189(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Type type = class284_0.method_76(int_, bool_2: true);
		Class205 @class = Class205.smethod_0(class284_0.method_4().vmethod_0(), type);
		@class.method_2(type);
		class284_0.method_59(@class);
	}

	private static void smethod_190(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_67(bool_2: true);
	}

	private Class205[] method_79(object[] object_3)
	{
		Class256[] array = class192_0.method_2();
		int num = array.Length;
		Class205[] array2 = new Class205[num];
		int num2 = 0;
		while (true)
		{
			if (num2 < num)
			{
				object obj = object_3[num2];
				Type type = method_76(array[num2].method_0(), bool_2: false);
				Type type2 = null;
				Type type3 = Class548.smethod_2(type);
				type2 = ((type3 == Class548.type_0 || Class548.smethod_0(type3)) ? type : ((obj != null) ? obj.GetType() : type));
				if (obj == null || type.IsAssignableFrom(type2) || !type.IsByRef || type.GetElementType().IsAssignableFrom(type2))
				{
					array2[num2] = Class205.smethod_0(obj, type2);
					num2++;
					continue;
				}
				throw new ArgumentException(string.Format(Class439.smethod_0(-435407397), type2, type));
			}
			if (!class192_0.method_12() && method_76(class192_0.method_6(), bool_2: false).IsValueType)
			{
				Class210 @class = new Class210();
				@class.method_4(array2[0]);
				array2[0] = @class;
			}
			for (int i = 0; i < num; i++)
			{
				if (array[i].method_2())
				{
					int num3 = i;
					Class210 class2 = new Class210();
					class2.method_4(array2[i]);
					array2[num3] = class2;
				}
			}
			break;
		}
		return array2;
	}

	private static void smethod_191(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_53(8);
	}

	private void method_80(MemberInfo memberInfo_0)
	{
		if (!smethod_22() || class192_0.method_13())
		{
			return;
		}
		bool flag = false;
		Assembly assembly = typeof(SecurityCriticalAttribute).Assembly;
		MemberInfo memberInfo = memberInfo_0;
		while (memberInfo != null)
		{
			object[] customAttributes = memberInfo.GetCustomAttributes(inherit: false);
			for (int i = 0; i < customAttributes.Length; i++)
			{
				Type type = customAttributes[i].GetType();
				if (type.Assembly == assembly)
				{
					string fullName = type.FullName;
					if (Class439.smethod_0(-435407487).Equals(fullName, StringComparison.Ordinal))
					{
						flag = true;
						goto end_IL_009c;
					}
					if (Class439.smethod_0(-435407503).Equals(fullName, StringComparison.Ordinal))
					{
						goto end_IL_009c;
					}
				}
			}
			memberInfo = memberInfo.DeclaringType;
			continue;
			end_IL_009c:
			break;
		}
		if (flag)
		{
			if (memberInfo_0 is MethodBase)
			{
				string string_ = smethod_172((MethodBase)memberInfo_0);
				throw smethod_97(method_18(class192_0), string_);
			}
			if (memberInfo_0 is FieldInfo)
			{
				string string_2 = memberInfo_0.DeclaringType.FullName + Class439.smethod_0(-435407579) + memberInfo_0.Name;
				throw smethod_239(method_18(class192_0), string_2);
			}
			if (memberInfo_0 is Type)
			{
				string fullName2 = ((Type)memberInfo_0).FullName;
				throw smethod_42(method_18(class192_0), fullName2);
			}
			throw new SecurityException(Class439.smethod_0(-435407555));
		}
	}

	private static void smethod_192(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_53(4);
	}

	private static void smethod_193(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_77();
	}

	private static Class317[] smethod_194(Class351 class351_2)
	{
		int num = class351_2.method_23();
		Class317[] array = new Class317[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = smethod_197(class351_2);
		}
		return array;
	}

	private static void smethod_195(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		bool flag = false;
		if (@class.method_0() switch
		{
			7 => ((Class223)@class).method_3() != null, 
			1 => ((Class228)@class).method_3() != 0, 
			0 => ((Class218)@class).method_3() != IntPtr.Zero, 
			20 => ((Class229)@class).method_3() != UIntPtr.Zero, 
			19 => Convert.ToBoolean(((Class220)@class).method_3()), 
			13 => (ulong)((Class232)@class).method_3() > 0uL, 
			_ => @class.vmethod_0() != null, 
		})
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private static void smethod_196(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_41(2);
	}

	private static Class317 smethod_197(Class351 class351_2)
	{
		Class317 @class = new Class317();
		@class.method_3(class351_2.method_6());
		@class.method_1(class351_2.method_19());
		@class.method_5(class351_2.method_20());
		@class.method_7(class351_2.method_20());
		@class.method_9(class351_2.method_20());
		@class.method_11(class351_2.method_20());
		return @class;
	}

	private static void smethod_198(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		FieldInfo fieldInfo = class284_0.method_69(int_);
		class284_0.method_59(Class205.smethod_0(fieldInfo.GetValue(null), fieldInfo.FieldType));
	}

	private static void smethod_199(Class284 class284_0, Class205 class205_4)
	{
		uint uint_ = ((Class221)class205_4).method_3();
		class284_0.method_31(null, uint_);
	}

	private static void smethod_200(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_77();
	}

	private void method_81(uint uint_3)
	{
		nullable_0 = uint_3;
	}

	private static void smethod_201(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_23(Class548.type_0);
	}

	private static byte[] smethod_202(Class351 class351_2)
	{
		int num = class351_2.method_19();
		byte[] array = new byte[num];
		class351_2.method_14(array, 0, num);
		return array;
	}

	private static void smethod_203(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		class284_0.type_7 = class284_0.method_76(int_, bool_2: true);
	}

	private static void smethod_204(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Type type_ = class284_0.method_76(int_, bool_2: true);
		class284_0.method_85(type_);
	}

	private bool method_82(Class205 class205_4, Type type_10)
	{
		object obj = class205_4.vmethod_0();
		if (obj == null)
		{
			return true;
		}
		Type type = class205_4.method_1() ?? obj.GetType();
		if (!(type == type_10) && !type_10.IsAssignableFrom(type))
		{
			if (!type.IsValueType && !type_10.IsValueType)
			{
				if (Marshal.IsComObject(obj))
				{
					IntPtr intPtr = IntPtr.Zero;
					try
					{
						intPtr = Marshal.GetComInterfaceForObject(obj, type_10);
					}
					catch (ArgumentException)
					{
					}
					catch (InvalidCastException)
					{
					}
					if (intPtr != IntPtr.Zero)
					{
						try
						{
							Marshal.Release(intPtr);
						}
						catch
						{
						}
						return true;
					}
				}
				else if (smethod_170(obj))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private void method_83(bool bool_2)
	{
		Class205 @class = method_4();
		int int_ = @class.method_0() switch
		{
			1 => (!bool_2) ? ((Class228)@class).method_3() : ((Class228)@class).method_3(), 
			0 => (int)((IntPtr.Size != 4) ? ((!bool_2) ? ((long)((Class218)@class).method_3()) : checked((int)(long)((Class218)@class).method_3())) : ((!bool_2) ? ((int)((Class218)@class).method_3()) : ((int)((Class218)@class).method_3()))), 
			19 => (!bool_2) ? ((int)Convert.ToUInt64(((Class220)@class).method_3())) : checked((int)Convert.ToUInt64(((Class220)@class).method_3())), 
			13 => (int)((!bool_2) ? ((Class232)@class).method_3() : checked((int)((Class232)@class).method_3())), 
			8 => (!bool_2) ? ((int)((Class227)@class).method_3()) : checked((int)((Class227)@class).method_3()), 
			_ => throw new InvalidOperationException(), 
		};
		Class228 class2 = new Class228();
		class2.method_4(int_);
		method_59(class2);
	}

	private static void smethod_205(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		class284_0.method_59(class284_0.method_98(class205_5));
	}

	private Class205 method_84(Class205 class205_4, Class205 class205_5, bool bool_2)
	{
		if (class205_4.method_0() == 1)
		{
			if (class205_5.method_0() == 1)
			{
				if (!bool_2)
				{
					int num = ((Class228)class205_4).method_3();
					int num2 = ((Class228)class205_5).method_3();
					return new Class228(num / num2);
				}
				int num3 = ((Class228)class205_4).method_3();
				uint num4 = (uint)((Class228)class205_5).method_3();
				return new Class228((int)((uint)num3 / num4));
			}
			if (class205_5.method_0() == 13)
			{
				return smethod_188(new Class232(((Class228)class205_4).method_3()), class205_5, bool_2);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
				{
					return method_84(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2);
				}
				return smethod_188(new Class232(((Class228)class205_4).method_3()), new Class232(Convert.ToInt64(class205_5.vmethod_0())), bool_2);
			}
		}
		if (class205_4.method_0() == 13)
		{
			if (class205_5.method_0() == 13)
			{
				return smethod_188(class205_4, class205_5, bool_2);
			}
			if (class205_5.method_0() == 1)
			{
				return smethod_188(class205_4, new Class232(((Class228)class205_5).method_3()), bool_2);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType2 = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType2 == typeof(long)) && !(underlyingType2 == typeof(ulong)))
				{
					return smethod_188(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2);
				}
				return smethod_188(class205_4, new Class232(Convert.ToInt64(class205_5.vmethod_0())), bool_2);
			}
		}
		if (class205_4.method_0() == 8 && class205_5.method_0() == 8)
		{
			Class227 @class = new Class227();
			@class.method_4(((Class227)class205_4).method_3() / ((Class227)class205_5).method_3());
			return @class;
		}
		if (class205_4.method_0() == 19)
		{
			Type underlyingType3 = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
			if (!(underlyingType3 == typeof(long)) && !(underlyingType3 == typeof(ulong)))
			{
				return method_84(new Class228(Convert.ToInt32(class205_4.vmethod_0())), class205_5, bool_2);
			}
			return method_84(new Class232(Convert.ToInt64(class205_4.vmethod_0())), class205_5, bool_2);
		}
		throw new InvalidOperationException();
	}

	private void method_85(Type type_10)
	{
		Class209 class209_ = (Class209)method_4();
		method_59(Class205.smethod_0(method_102(class209_).vmethod_0(), type_10));
	}

	private static void smethod_206(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_33(((Class219)class205_4).method_3());
	}

	private static void smethod_207(Class284 class284_0, Class205 class205_4)
	{
		object object_ = class284_0.method_4().vmethod_0();
		long num = class284_0.method_52();
		Array array = (Array)class284_0.method_4().vmethod_0();
		Type elementType = array.GetType().GetElementType();
		if (elementType == typeof(int))
		{
			Class205 @class = Class205.smethod_0(object_, typeof(int));
			((int[])array)[num] = (int)@class.vmethod_0();
		}
		else if (elementType == typeof(uint))
		{
			Class205 class2 = Class205.smethod_0(object_, typeof(uint));
			((uint[])array)[num] = (uint)class2.vmethod_0();
		}
		else if (elementType.IsEnum)
		{
			class284_0.method_30(elementType, object_, num, array);
		}
		else
		{
			class284_0.method_30(typeof(int), object_, num, array);
		}
	}

	private static void smethod_208(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_88(bool_2: true);
	}

	public void method_86(Stream stream_1, string string_0, object[] object_3)
	{
		method_63(stream_1, string_0, object_3);
	}

	private static void smethod_209(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		Class205 class205_6 = class284_0.method_4();
		Class228 @class = new Class228();
		@class.method_4(smethod_57(class205_6, class205_5) ? 1 : 0);
		class284_0.method_59(@class);
	}

	private static void smethod_210(ILGenerator ilgenerator_0, Type type_10)
	{
		if (!(type_10 == Class548.type_0))
		{
			ilgenerator_0.Emit(OpCodes.Castclass, type_10);
		}
	}

	private void method_87()
	{
		method_34(bool_2: false);
	}

	private void method_88(bool bool_2)
	{
		Class205 @class = method_4();
		short int_ = @class.method_0() switch
		{
			1 => (!bool_2) ? ((short)((Class228)@class).method_3()) : checked((short)((Class228)@class).method_3()), 
			0 => (IntPtr.Size != 4) ? ((!bool_2) ? ((short)(long)((Class218)@class).method_3()) : checked((short)(long)((Class218)@class).method_3())) : ((!bool_2) ? ((short)(int)((Class218)@class).method_3()) : checked((short)(int)((Class218)@class).method_3())), 
			19 => (!bool_2) ? ((short)Convert.ToUInt64(((Class220)@class).method_3())) : checked((short)Convert.ToUInt64(((Class220)@class).method_3())), 
			13 => (!bool_2) ? ((short)((Class232)@class).method_3()) : checked((short)((Class232)@class).method_3()), 
			8 => (!bool_2) ? ((short)((Class227)@class).method_3()) : checked((short)((Class227)@class).method_3()), 
			_ => throw new InvalidOperationException(), 
		};
		Class228 class2 = new Class228();
		class2.method_4(int_);
		method_59(class2);
	}

	private static Class205 smethod_211(Class205 class205_4, Class205 class205_5, bool bool_2, bool bool_3)
	{
		if (class205_4.method_0() == 1)
		{
			if (class205_5.method_0() == 1)
			{
				if (!bool_3)
				{
					int num = ((Class228)class205_4).method_3();
					int num2 = ((Class228)class205_5).method_3();
					int int_ = ((!bool_2) ? (num - num2) : checked(num - num2));
					return new Class228(int_);
				}
				uint num3 = (uint)((Class228)class205_4).method_3();
				uint num4 = (uint)((Class228)class205_5).method_3();
				uint int_2 = ((!bool_2) ? (num3 - num4) : checked(num3 - num4));
				return new Class228((int)int_2);
			}
			if (class205_5.method_0() == 13)
			{
				return smethod_228(new Class232(((Class228)class205_4).method_3()), class205_5, bool_2, bool_3);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
				{
					return smethod_211(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2, bool_3);
				}
				return smethod_228(new Class232(((Class228)class205_4).method_3()), new Class232(Convert.ToInt64(class205_5.vmethod_0())), bool_2, bool_3);
			}
		}
		if (class205_4.method_0() == 13)
		{
			if (class205_5.method_0() == 13)
			{
				return smethod_228(class205_4, class205_5, bool_2, bool_3);
			}
			if (class205_5.method_0() == 1)
			{
				return smethod_228(class205_4, new Class232(((Class228)class205_5).method_3()), bool_2, bool_3);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType2 = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType2 == typeof(long)) && !(underlyingType2 == typeof(ulong)))
				{
					return smethod_228(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2, bool_3);
				}
				return smethod_228(class205_4, new Class232(Convert.ToInt64(class205_5.vmethod_0())), bool_2, bool_3);
			}
		}
		if (class205_4.method_0() == 8 && class205_5.method_0() == 8)
		{
			Class227 @class = new Class227();
			@class.method_4(((Class227)class205_4).method_3() - ((Class227)class205_5).method_3());
			return @class;
		}
		if (class205_4.method_0() == 19)
		{
			Type underlyingType3 = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
			if (!(underlyingType3 == typeof(long)) && !(underlyingType3 == typeof(ulong)))
			{
				return smethod_211(new Class228(Convert.ToInt32(class205_4.vmethod_0())), class205_5, bool_2, bool_3);
			}
			return smethod_211(new Class232(Convert.ToInt64(class205_4.vmethod_0())), class205_5, bool_2, bool_3);
		}
		throw new InvalidOperationException();
	}

	private static void smethod_212(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_85(typeof(short));
	}

	private static Class270 smethod_213(Class284 class284_0)
	{
		Class205 @class = class284_0.method_4();
		Class205 class2 = class284_0.method_4();
		Class205 class3 = class284_0.method_4();
		if (@class.method_0() != 13)
		{
			throw new InvalidOperationException();
		}
		long long_ = ((Class232)@class).method_3();
		int num = class2.method_0();
		if (num != 7 && num != 9)
		{
			throw new InvalidOperationException();
		}
		byte[] byte_ = Class496.smethod_3(class2.vmethod_0());
		if (class3.method_0() != 1)
		{
			throw new InvalidOperationException();
		}
		int int_ = ((Class228)class3).method_3();
		Class270 class4 = new Class270();
		class4.method_0(int_);
		class4.method_1(byte_);
		class4.method_2(long_);
		return class4;
	}

	private void method_89(bool bool_2)
	{
		Class205 @class = method_4();
		method_59(new Class228(@class.method_0() switch
		{
			8 => (int)((!bool_2) ? ((uint)((Class227)@class).method_3()) : checked((uint)((Class227)@class).method_3())), 
			1 => (int)((!bool_2) ? ((ushort)((Class228)@class).method_3()) : checked((uint)((Class228)@class).method_3())), 
			0 => (int)((IntPtr.Size != 4) ? ((!bool_2) ? ((long)((Class218)@class).method_3()) : checked((uint)(ulong)(long)((Class218)@class).method_3())) : ((!bool_2) ? ((int)((Class218)@class).method_3()) : ((int)checked((uint)(int)((Class218)@class).method_3())))), 
			20 => (int)((UIntPtr.Size != 4) ? ((!bool_2) ? ((ulong)((Class229)@class).method_3()) : checked((uint)(ulong)((Class229)@class).method_3())) : ((!bool_2) ? ((uint)((Class229)@class).method_3()) : ((uint)((Class229)@class).method_3()))), 
			19 => (int)((!bool_2) ? Convert.ToUInt64(((Class220)@class).method_3()) : checked((uint)Convert.ToUInt64(((Class220)@class).method_3()))), 
			13 => (int)((!bool_2) ? ((Class232)@class).method_3() : checked((uint)((Class232)@class).method_3())), 
			_ => throw new InvalidOperationException(), 
		}));
	}

	private static void smethod_214(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_59(class205_4);
	}

	private static void smethod_215(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_53(0);
	}

	private object method_90(object[] object_3, Type[] type_10, Type[] type_11, object[] object_4)
	{
		method_103();
		if (object_3 == null)
		{
			object_3 = Class545<object>.gparam_0;
		}
		object_0 = object_4;
		type_8 = type_10;
		type_0 = type_11;
		class205_3 = method_79(object_3);
		class205_2 = method_19();
		try
		{
			Class444 @class = new Class444(byte_0);
			try
			{
				using (class351_1 = new Class351(@class))
				{
					uint_0 = (uint)@class.vmethod_3();
					bool_0 = false;
					nullable_0 = null;
					uint_2 = 0u;
					uint_1 = 0u;
					method_10();
					method_87();
				}
			}
			finally
			{
				((IDisposable)@class).Dispose();
			}
			Type type = method_76(class192_0.method_8(), bool_2: false);
			if (type != type_9 && method_12())
			{
				return Class205.smethod_0(null, type).vmethod_2(method_4()).vmethod_0();
			}
			return null;
		}
		finally
		{
			for (int i = 0; i < class192_0.method_2().Length; i++)
			{
				Class256 class3 = class192_0.method_2()[i];
				if (class3.method_2())
				{
					Class210 class4 = (Class210)class205_3[i];
					Type type2 = method_76(class3.method_0(), bool_2: false);
					object_3[i] = Class205.smethod_0(null, type2.GetElementType()).vmethod_2(class4.method_3()).vmethod_0();
				}
			}
			object_0 = null;
			class205_3 = null;
			class205_2 = null;
		}
	}

	private static void smethod_216(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_33(2);
	}

	public static void smethod_217<T>(T[] gparam_0, Comparison<T> comparison_0)
	{
		KeyValuePair<int, T>[] array = new KeyValuePair<int, T>[gparam_0.Length];
		for (int i = 0; i < gparam_0.Length; i++)
		{
			array[i] = new KeyValuePair<int, T>(i, gparam_0[i]);
		}
		Array.Sort(array, gparam_0, new Class287<T>(comparison_0));
	}

	private void method_91(Class351 class351_2)
	{
	}

	private static void smethod_218(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		Class205 class205_6 = class284_0.method_4();
		class284_0.method_59(new Class228(smethod_118(class205_6, class205_5) ? 1 : 0));
	}

	private static void smethod_219(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		if (!smethod_159(class284_0.method_4(), class205_5))
		{
			uint uint_ = ((Class221)class205_4).method_3();
			class284_0.method_81(uint_);
		}
	}

	private static void smethod_220(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_64(bool_2: true);
	}

	private static void smethod_221(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_35(typeof(uint));
	}

	private void method_92(ref Struct51 struct51_0, MethodBase methodBase_0, bool bool_2)
	{
		bool flag = false;
		if (methodBase_0.DeclaringType == typeof(Interlocked) && methodBase_0.IsStatic)
		{
			string name = methodBase_0.Name;
			if (name == Class439.smethod_0(-435407359) || name == Class439.smethod_0(-435407329) || name == Class439.smethod_0(-435406367) || name == Class439.smethod_0(-435406351) || name == Class439.smethod_0(-435406400) || name == Class439.smethod_0(-435406384))
			{
				flag = true;
			}
		}
		if (flag)
		{
			try
			{
			}
			finally
			{
				Monitor.Enter(object_2);
				struct51_0.bool_0 = true;
			}
		}
	}

	private static void smethod_222(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_83(bool_2: false);
	}

	private static void smethod_223(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_15(bool_2: true);
	}

	private static void smethod_224(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_59(new Class223());
	}

	private void method_93()
	{
		uint_2 = uint_1;
		int key = class351_1.method_19();
		uint_1 += 4u;
		dictionary_3.TryGetValue(key, out var value);
		value.delegate3_0(this, method_54(class351_1, value.byte_0));
	}

	private void method_94(Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		MethodBase methodBase = method_47(int_);
		Type declaringType = methodBase.DeclaringType;
		ParameterInfo[] parameters = methodBase.GetParameters();
		int num = parameters.Length;
		object[] array = new object[num];
		Dictionary<int, Class209> dictionary = new Dictionary<int, Class209>();
		for (int num2 = num - 1; num2 >= 0; num2--)
		{
			Class205 @class = method_4();
			if (@class is Class209 class2)
			{
				dictionary.Add(num2, class2);
				@class = method_102(class2);
			}
			if (@class.method_1() != null)
			{
				@class = Class205.smethod_0(null, @class.method_1()).vmethod_2(@class);
			}
			Class205 class3 = Class205.smethod_0(null, parameters[num2].ParameterType).vmethod_2(@class);
			array[num2] = class3.vmethod_0();
		}
		object obj;
		try
		{
			obj = smethod_47(methodBase, null, array, bool_2: false);
		}
		catch (TargetInvocationException ex)
		{
			Exception object_ = ex.InnerException ?? ex;
			method_20(object_);
			return;
		}
		foreach (KeyValuePair<int, Class209> item in dictionary)
		{
			method_71(item.Value, Class205.smethod_0(array[item.Key], null));
		}
		method_59(Class205.smethod_0(obj, declaringType));
	}

	private static void smethod_225(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		Class205 class205_6 = class284_0.method_4();
		class284_0.method_59(class284_0.method_24(class205_6, class205_5));
	}

	private static void smethod_226(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		class284_0.method_59(new Class228(checked(@class.method_0() switch
		{
			1 => (short)(uint)((Class228)@class).method_3(), 
			0 => (IntPtr.Size != 4) ? ((short)(ulong)(long)((Class218)@class).method_3()) : ((short)(uint)(int)((Class218)@class).method_3()), 
			19 => (short)Convert.ToUInt64(((Class220)@class).method_3()), 
			13 => (short)(ulong)((Class232)@class).method_3(), 
			8 => (short)((Class227)@class).method_3(), 
			_ => throw new InvalidOperationException(), 
		})));
	}

	private static object smethod_227(MethodBase methodBase_0, object object_3, object[] object_4)
	{
		if (methodBase_0.IsConstructor)
		{
			try
			{
				return Activator.CreateInstance(methodBase_0.DeclaringType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, object_4, null);
			}
			catch (AmbiguousMatchException)
			{
				return ((ConstructorInfo)methodBase_0).Invoke(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, object_4, null);
			}
		}
		return methodBase_0.Invoke(object_3, object_4);
	}

	private void method_95()
	{
		smethod_217(class317_0, Class292.class292_0.method_0);
	}

	private static Class205 smethod_228(Class205 class205_4, Class205 class205_5, bool bool_2, bool bool_3)
	{
		if (!bool_3)
		{
			long num = ((Class232)class205_4).method_3();
			long num2 = ((Class232)class205_5).method_3();
			long long_ = ((!bool_2) ? (num - num2) : checked(num - num2));
			return new Class232(long_);
		}
		ulong num3 = (ulong)((Class232)class205_4).method_3();
		ulong num4 = (ulong)((Class232)class205_5).method_3();
		ulong long_2 = ((!bool_2) ? (num3 - num4) : checked(num3 - num4));
		return new Class232((long)long_2);
	}

	private Class205 method_96(Class205 class205_4, Class205 class205_5)
	{
		if (class205_4.method_0() == 1)
		{
			if (class205_5.method_0() == 1)
			{
				int num = ((Class228)class205_4).method_3();
				int num2 = ((Class228)class205_5).method_3();
				return new Class228(num | num2);
			}
			if (class205_5.method_0() == 19)
			{
				int num3 = ((Class228)class205_4).method_3();
				Type underlyingType = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
				{
					int num4 = Convert.ToInt32(class205_5.vmethod_0());
					return new Class228(num3 | num4);
				}
				long num5 = Convert.ToInt64(class205_5.vmethod_0());
				return new Class232(num3 | num5);
			}
		}
		if (class205_4.method_0() == 13)
		{
			if (class205_5.method_0() == 13)
			{
				long num6 = ((Class232)class205_4).method_3();
				long num7 = ((Class232)class205_5).method_3();
				return new Class232(num6 | num7);
			}
			if (class205_5.method_0() == 19)
			{
				int num8 = ((Class228)class205_4).method_3();
				long num9 = Convert.ToInt64(class205_5.vmethod_0());
				return new Class232(num8 | num9);
			}
		}
		if (class205_4.method_0() == 19)
		{
			if (class205_5.method_0() == 1)
			{
				int num10 = ((Class228)class205_5).method_3();
				Type underlyingType2 = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
				if (!(underlyingType2 == typeof(long)) && !(underlyingType2 == typeof(ulong)))
				{
					return new Class228(Convert.ToInt32(class205_4.vmethod_0()) | num10);
				}
				return new Class232(Convert.ToInt64(class205_5.vmethod_0()) | num10);
			}
			if (class205_5.method_0() == 13)
			{
				long num11 = Convert.ToInt64(class205_4.vmethod_0());
				long num12 = ((Class232)class205_5).method_3();
				return new Class232(num11 | num12);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType3 = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
				Type underlyingType4 = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType3 == typeof(long)) && !(underlyingType3 == typeof(ulong)) && !(underlyingType4 == typeof(long)) && !(underlyingType4 == typeof(ulong)))
				{
					int num13 = Convert.ToInt32(class205_4.vmethod_0());
					int num14 = Convert.ToInt32(class205_5.vmethod_0());
					return new Class228(num13 | num14);
				}
				long num15 = Convert.ToInt64(class205_4.vmethod_0());
				long num16 = Convert.ToInt64(class205_5.vmethod_0());
				return new Class232(num15 | num16);
			}
		}
		throw new InvalidOperationException();
	}

	private static void smethod_229(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		FieldInfo fieldInfo_ = class284_0.method_69(int_);
		Class205 @class = class284_0.method_4();
		Class209 class2 = @class as Class209;
		object obj = ((class2 == null) ? @class.vmethod_0() : class284_0.method_102(class2).vmethod_0());
		class284_0.method_59(new Class212(fieldInfo_, obj, class2));
	}

	private static void smethod_230(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_41(1);
	}

	private static bool smethod_231(uint uint_3, uint uint_4, uint uint_5)
	{
		if (uint_3 >= uint_4)
		{
			return uint_3 <= uint_4 + uint_5;
		}
		return false;
	}

	private static void smethod_232(ILGenerator ilgenerator_0, Type type_10)
	{
		if (type_10.IsValueType || Class548.smethod_1(type_10).IsGenericParameter)
		{
			ilgenerator_0.Emit(OpCodes.Box, type_10);
		}
	}

	private bool method_97(Type type_10, Class491 class491_0, out int int_0)
	{
		int_0 = 0;
		Class116 @class = (Class116)class491_0.method_4();
		if (Class548.smethod_1(type_10).IsGenericParameter)
		{
			if (@class != null && !@class.method_2())
			{
				return false;
			}
			return true;
		}
		Type type = method_76(class491_0.method_2(), bool_2: false);
		if (!Class463.smethod_0(type_10, type, out int_0))
		{
			return false;
		}
		return true;
	}

	private static void smethod_233(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_59(class205_4);
	}

	private static void smethod_234(Class284 class284_0, Class205 class205_4)
	{
		uint uint_ = ((Class221)class205_4).method_3();
		class284_0.method_81(uint_);
	}

	private static void smethod_235(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		Class205 class205_6 = class284_0.method_4();
		class284_0.method_59(new Class228(smethod_120(class205_6, class205_5) ? 1 : 0));
	}

	private static void smethod_236(Class284 class284_0, Class205 class205_4)
	{
		int num = ((Class228)class205_4).method_3();
		bool num2 = (num & int.MinValue) != 0;
		bool bool_ = (num & 0x40000000) != 0;
		num &= 0x3FFFFFFF;
		if (num2)
		{
			class284_0.method_99(num, null, null, bool_);
			return;
		}
		Class114 class114_ = (Class114)class284_0.method_27(num).method_4();
		class284_0.method_55(class114_);
	}

	private Class205 method_98(Class205 class205_4)
	{
		if (class205_4.method_0() == 1)
		{
			int num = ((Class228)class205_4).method_3();
			Class228 @class = new Class228();
			@class.method_4(~num);
			return @class;
		}
		if (class205_4.method_0() == 13)
		{
			long num2 = ((Class232)class205_4).method_3();
			Class232 class2 = new Class232();
			class2.method_4(~num2);
			return class2;
		}
		if (class205_4.method_0() == 19)
		{
			Type underlyingType = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
			if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
			{
				return new Class228(~Convert.ToInt32(class205_4.vmethod_0()));
			}
			return new Class232(~Convert.ToInt64(class205_4.vmethod_0()));
		}
		throw new InvalidOperationException();
	}

	private static void smethod_237(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		double double_ = @class.method_0() switch
		{
			8 => ((Class227)@class).method_3(), 
			1 => ((Class228)@class).method_3(), 
			19 => Convert.ToUInt64(((Class220)@class).method_3()), 
			13 => ((Class232)@class).method_3(), 
			_ => throw new InvalidOperationException(), 
		};
		Class227 class2 = new Class227();
		class2.method_4(double_);
		class284_0.method_59(class2);
	}

	private static Class205 smethod_238(Class205 class205_4, Class205 class205_5, bool bool_2, bool bool_3)
	{
		if (class205_4.method_0() == 1)
		{
			if (class205_5.method_0() == 1)
			{
				if (!bool_3)
				{
					int num = ((Class228)class205_4).method_3();
					int num2 = ((Class228)class205_5).method_3();
					int int_ = ((!bool_2) ? (num * num2) : checked(num * num2));
					return new Class228(int_);
				}
				uint num3 = (uint)((Class228)class205_4).method_3();
				uint num4 = (uint)((Class228)class205_5).method_3();
				uint int_2 = ((!bool_2) ? (num3 * num4) : checked(num3 * num4));
				return new Class228((int)int_2);
			}
			if (class205_5.method_0() == 13)
			{
				return smethod_24(new Class232(((Class228)class205_4).method_3()), class205_5, bool_2, bool_3);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
				{
					return smethod_238(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2, bool_3);
				}
				return smethod_24(new Class232(((Class228)class205_4).method_3()), new Class232(Convert.ToInt64(class205_5.vmethod_0())), bool_2, bool_3);
			}
		}
		if (class205_4.method_0() == 13)
		{
			if (class205_5.method_0() == 13)
			{
				return smethod_24(class205_4, class205_5, bool_2, bool_3);
			}
			if (class205_5.method_0() == 1)
			{
				return smethod_24(class205_4, new Class232(((Class228)class205_5).method_3()), bool_2, bool_3);
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType2 = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType2 == typeof(long)) && !(underlyingType2 == typeof(ulong)))
				{
					return smethod_24(class205_4, new Class228(Convert.ToInt32(class205_5.vmethod_0())), bool_2, bool_3);
				}
				return smethod_24(class205_4, new Class232(Convert.ToInt64(class205_5.vmethod_0())), bool_2, bool_3);
			}
		}
		if (class205_4.method_0() == 8 && class205_5.method_0() == 8)
		{
			Class227 @class = new Class227();
			@class.method_4(((Class227)class205_4).method_3() * ((Class227)class205_5).method_3());
			return @class;
		}
		if (class205_4.method_0() == 19)
		{
			Type underlyingType3 = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
			if (!(underlyingType3 == typeof(long)) && !(underlyingType3 == typeof(ulong)))
			{
				return smethod_238(new Class228(Convert.ToInt32(class205_4.vmethod_0())), class205_5, bool_2, bool_3);
			}
			return smethod_238(new Class232(Convert.ToInt64(class205_4.vmethod_0())), class205_5, bool_2, bool_3);
		}
		throw new InvalidOperationException();
	}

	private void method_99(int int_0, Type[] type_10, Type[] type_11, bool bool_2)
	{
		class351_0.method_0().vmethod_9(int_0, 0);
		method_91(class351_0);
		Class192 @class = method_9(class351_0);
		method_58(@class);
		int num = @class.method_2().Length;
		object[] array = new object[num];
		Class205[] array2 = new Class205[num];
		if (type_7 != null && bool_2)
		{
			int num2 = ((!@class.method_12()) ? 1 : 0);
			Type[] array3 = new Type[num - num2];
			for (int num3 = num - 1; num3 >= num2; num3--)
			{
				array3[num3] = method_76(@class.method_2()[num3].method_0(), bool_2: true);
			}
			MethodInfo method = type_7.GetMethod(@class.method_4(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod | BindingFlags.GetProperty | BindingFlags.SetProperty, null, array3, null);
			type_7 = null;
			if (method != null)
			{
				method_44(method, bool_2: true);
				return;
			}
		}
		int num4 = num - 1;
		while (true)
		{
			if (num4 < 0)
			{
				Class284 class2 = new Class284(class309_0);
				object[] object_ = new object[1] { module_0.Assembly };
				object obj;
				try
				{
					obj = class2.method_61(stream_0, int_0, array, type_10, type_11, object_);
				}
				finally
				{
					bool flag = !@class.method_12();
					for (int i = 0; i < num; i++)
					{
						int num5;
						if (flag)
						{
							num5 = i + 1;
							if (num5 == num)
							{
								num5 = 0;
							}
						}
						else
						{
							num5 = i;
						}
						if (array2[num5] is Class209 class209_)
						{
							method_71(class209_, Class205.smethod_0(array[num5], null));
						}
					}
				}
				Type type = class2.method_76(class2.class192_0.method_8(), bool_2: true);
				if (type != type_9)
				{
					method_59(Class205.smethod_0(obj, type));
				}
				break;
			}
			Class205 class3 = (array2[num4] = method_4());
			if (class3 is Class209 class209_2)
			{
				class3 = method_102(class209_2);
			}
			if (class3.method_1() != null)
			{
				class3 = Class205.smethod_0(null, class3.method_1()).vmethod_2(class3);
			}
			Class205 class4 = Class205.smethod_0(null, method_76(@class.method_2()[num4].method_0(), bool_2: true)).vmethod_2(class3);
			array[num4] = class4.vmethod_0();
			if (!(num4 == 0 && bool_2) || @class.method_12() || array[num4] != null)
			{
				num4--;
				continue;
			}
			throw new NullReferenceException();
		}
	}

	private void method_100(Class205 class205_4)
	{
		if (((Class228)method_4()).method_3() != 0)
		{
			stack_0.Push(new Struct49(uint_1, object_1));
			bool_1 = false;
		}
		method_62();
	}

	private static Exception smethod_239(string string_0, string string_1)
	{
		return new FieldAccessException(smethod_247(Class439.smethod_0(-435407864) + string_0 + Class439.smethod_0(-435406868), Class439.smethod_0(-435407032) + string_1 + Class439.smethod_0(-435406868)));
	}

	private void method_101(bool bool_2, bool bool_3)
	{
		Class205 class205_ = method_4();
		Class205 class205_2 = method_4();
		method_59(smethod_211(class205_2, class205_, bool_2, bool_3));
	}

	private static void smethod_240(Class284 class284_0, Class205 class205_4)
	{
		int int_ = ((Class228)class205_4).method_3();
		Type type = class284_0.method_76(int_, bool_2: true);
		Class205 class205_5 = Class205.smethod_0(class284_0.method_4().vmethod_0(), type);
		class284_0.method_59(class205_5);
	}

	private static void smethod_241(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_106(bool_2: false);
	}

	private static void smethod_242(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_53(3);
	}

	private Class205 method_102(Class209 class209_0)
	{
		switch (class209_0.method_0())
		{
		case 2:
			return ((Class210)class209_0).method_3();
		default:
			throw new ArgumentOutOfRangeException();
		case 11:
		case 24:
		{
			Class213 class2 = (Class213)class209_0;
			return Class205.smethod_0(class2.vmethod_4(), class2.method_3());
		}
		case 23:
			return class205_2[((Class211)class209_0).method_3()];
		case 18:
		{
			Class212 @class = (Class212)class209_0;
			return Class205.smethod_0(@class.method_5().GetValue(@class.method_3()), null);
		}
		}
	}

	private void method_103()
	{
		if (class192_0.method_12())
		{
			Type type = method_76(class192_0.method_6(), bool_2: false);
			if (type != null)
			{
				RuntimeHelpers.RunClassConstructor(type.TypeHandle);
			}
		}
	}

	private static void smethod_243(Class284 class284_0, Class205 class205_4)
	{
		throw new NotSupportedException(Class439.smethod_0(-435407697));
	}

	private static void smethod_244(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_101(bool_2: true, bool_3: false);
	}

	private static void smethod_245(Class284 class284_0, Class205 class205_4)
	{
		throw new NotSupportedException(Class439.smethod_0(-435406774));
	}

	private static void smethod_246(Class284 class284_0, Class205 class205_4)
	{
		Class205 class205_5 = class284_0.method_4();
		Class205 class205_6 = class284_0.method_4();
		class284_0.method_59(class284_0.method_8(class205_6, class205_5));
	}

	private static string smethod_247(string string_0, string string_1)
	{
		string fullName = typeof(Class284).Assembly.FullName;
		return Class439.smethod_0(-435406417) + string_0 + Class439.smethod_0(-435406403) + string_1 + Class439.smethod_0(-435406461) + Environment.NewLine + Environment.NewLine + Class439.smethod_0(-435406446) + fullName + Class439.smethod_0(-435406493);
	}

	private static void smethod_248(Class284 class284_0, Class205 class205_4)
	{
		Class205 @class = class284_0.method_4();
		IntPtr intptr_ = checked(@class.method_0() switch
		{
			8 => new IntPtr((long)((Class227)@class).method_3()), 
			1 => new IntPtr((uint)((Class228)@class).method_3()), 
			19 => new IntPtr((long)Convert.ToUInt64(((Class220)@class).method_3())), 
			13 => new IntPtr((long)(ulong)((Class232)@class).method_3()), 
			_ => throw new InvalidOperationException(), 
		});
		Class218 class2 = new Class218();
		class2.method_4(intptr_);
		class284_0.method_59(class2);
	}

	private static void smethod_249(Class284 class284_0, Class205 class205_4)
	{
		throw new NotSupportedException(Class439.smethod_0(-435407165));
	}

	public object method_104(Stream stream_1, string string_0, object[] object_3, Type[] type_10, Type[] type_11, object[] object_4)
	{
		stream_0 = stream_1;
		method_2(stream_1, string_0);
		return method_90(object_3, type_10, type_11, object_4);
	}

	private Class205 method_105()
	{
		return class205_0 ?? stack_2.Peek();
	}

	private void method_106(bool bool_2)
	{
		Class205 @class = method_4();
		long long_ = @class.method_0() switch
		{
			1 => (!bool_2) ? ((Class228)@class).method_3() : ((Class228)@class).method_3(), 
			0 => (!bool_2) ? ((long)((Class218)@class).method_3()) : ((long)((Class218)@class).method_3()), 
			19 => (!bool_2) ? ((long)Convert.ToUInt64(((Class220)@class).method_3())) : checked((long)Convert.ToUInt64(((Class220)@class).method_3())), 
			13 => (!bool_2) ? ((Class232)@class).method_3() : ((Class232)@class).method_3(), 
			8 => (!bool_2) ? ((long)((Class227)@class).method_3()) : checked((long)((Class227)@class).method_3()), 
			_ => throw new InvalidOperationException(), 
		};
		Class232 class2 = new Class232();
		class2.method_4(long_);
		method_59(class2);
	}

	private static void smethod_250(Class284 class284_0, Class205 class205_4)
	{
		class284_0.method_77();
	}

	private Class205 method_107(Class205 class205_4, Class205 class205_5)
	{
		if (class205_4.method_0() == 1)
		{
			if (class205_5.method_0() == 1)
			{
				int num = ((Class228)class205_4).method_3();
				int num2 = ((Class228)class205_5).method_3();
				Class228 @class = new Class228();
				@class.method_4(num & num2);
				return @class;
			}
			if (class205_5.method_0() == 19)
			{
				int num3 = ((Class228)class205_4).method_3();
				Type underlyingType = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType == typeof(long)) && !(underlyingType == typeof(ulong)))
				{
					int num4 = Convert.ToInt32(class205_5.vmethod_0());
					Class228 class2 = new Class228();
					class2.method_4(num3 & num4);
					return class2;
				}
				long num5 = Convert.ToInt64(class205_5.vmethod_0());
				return new Class232(num3 & num5);
			}
		}
		if (class205_4.method_0() == 13)
		{
			if (class205_5.method_0() == 13)
			{
				long num6 = ((Class232)class205_4).method_3();
				long num7 = ((Class232)class205_5).method_3();
				Class232 class3 = new Class232();
				class3.method_4(num6 & num7);
				return class3;
			}
			if (class205_5.method_0() == 19)
			{
				int num8 = ((Class228)class205_4).method_3();
				long num9 = Convert.ToInt64(class205_5.vmethod_0());
				return new Class232(num8 & num9);
			}
		}
		if (class205_4.method_0() == 19)
		{
			if (class205_5.method_0() == 1)
			{
				int num10 = ((Class228)class205_5).method_3();
				Type underlyingType2 = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
				if (!(underlyingType2 == typeof(long)) && !(underlyingType2 == typeof(ulong)))
				{
					int num11 = Convert.ToInt32(class205_4.vmethod_0());
					Class228 class4 = new Class228();
					class4.method_4(num11 & num10);
					return class4;
				}
				return new Class232(Convert.ToInt64(class205_5.vmethod_0()) & num10);
			}
			if (class205_5.method_0() == 13)
			{
				long num12 = Convert.ToInt64(class205_4.vmethod_0());
				long num13 = ((Class232)class205_5).method_3();
				Class232 class5 = new Class232();
				class5.method_4(num12 & num13);
				return class5;
			}
			if (class205_5.method_0() == 19)
			{
				Type underlyingType3 = Enum.GetUnderlyingType(class205_4.vmethod_0().GetType());
				Type underlyingType4 = Enum.GetUnderlyingType(class205_5.vmethod_0().GetType());
				if (!(underlyingType3 == typeof(long)) && !(underlyingType3 == typeof(ulong)) && !(underlyingType4 == typeof(long)) && !(underlyingType4 == typeof(ulong)))
				{
					int num14 = Convert.ToInt32(class205_4.vmethod_0());
					int num15 = Convert.ToInt32(class205_5.vmethod_0());
					return new Class228(num14 & num15);
				}
				long num16 = Convert.ToInt64(class205_4.vmethod_0());
				long num17 = Convert.ToInt64(class205_5.vmethod_0());
				return new Class232(num16 & num17);
			}
		}
		throw new InvalidOperationException();
	}
}
