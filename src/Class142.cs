using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;

internal static class Class142
{
	private sealed class Class143
	{
		internal static int smethod_0()
		{
			return Class144.smethod_2(smethod_4(typeof(Class143)), Class144.smethod_0(smethod_4(typeof(Class149)), Class144.smethod_1(smethod_4(typeof(Class145)), Class144.smethod_2(smethod_4(typeof(Class148)), Class144.smethod_0(smethod_4(typeof(Class150)), smethod_4(typeof(Class147)))))));
		}
	}

	private static class Class144
	{
		internal static int smethod_0(int int_0, int int_1)
		{
			return int_0 ^ (int_1 - 1934846975);
		}

		internal static int smethod_1(int int_0, int int_1)
		{
			return (int_0 - 1225358641) ^ (int_1 + 617015080);
		}

		internal static int smethod_2(int int_0, int int_1)
		{
			return int_0 ^ ((int_1 - 2060225240) ^ (int_0 - int_1));
		}
	}

	private sealed class Class145
	{
		internal static int smethod_0()
		{
			return Class144.smethod_0(smethod_4(typeof(Class148)), smethod_4(typeof(Class143)) ^ Class144.smethod_1(smethod_4(typeof(Class145)), Class144.smethod_2(smethod_4(typeof(Class147)), Class143.smethod_0())));
		}
	}

	private sealed class Class146
	{
		private int int_0;

		private int int_1;

		internal Class146()
		{
			method_1(0L);
		}

		internal long method_0()
		{
			if ((object)Assembly.GetCallingAssembly() != typeof(Class146).Assembly)
			{
				return 2918384L;
			}
			if (!smethod_2())
			{
				return 2918384L;
			}
			int[] array = new int[4];
			array[3] = -819365497;
			array[1] = -1493863694;
			array[2] = -213400021;
			array[0] = 284810805;
			int num = int_0;
			int num2 = int_1;
			int num3 = -1640531527;
			int num4 = -957401312;
			for (int i = 0; i != 32; i++)
			{
				num2 -= (((num << 4) ^ (num >> 5)) + num) ^ (num4 + array[(num4 >> 11) & 3]);
				num4 -= num3;
				num -= (((num2 << 4) ^ (num2 >> 5)) + num2) ^ (num4 + array[num4 & 3]);
			}
			for (int j = 0; j != 4; j++)
			{
				array[j] = 0;
			}
			ulong num5 = (ulong)((long)num2 << 32);
			return (long)(num5 | (uint)num);
		}

		internal void method_1(long long_0)
		{
			if ((object)Assembly.GetCallingAssembly() == typeof(Class146).Assembly && smethod_2())
			{
				int[] array = new int[4];
				array[1] = -1493863694;
				array[0] = 284810805;
				array[2] = -213400021;
				array[3] = -819365497;
				int num = -1640531527;
				int num2 = (int)long_0;
				int num3 = (int)(long_0 >> 32);
				int num4 = 0;
				for (int i = 0; i != 32; i++)
				{
					num2 += (((num3 << 4) ^ (num3 >> 5)) + num3) ^ (num4 + array[num4 & 3]);
					num4 += num;
					num3 += (((num2 << 4) ^ (num2 >> 5)) + num2) ^ (num4 + array[(num4 >> 11) & 3]);
				}
				for (int j = 0; j != 4; j++)
				{
					array[j] = 0;
				}
				int_0 = num2;
				int_1 = num3;
			}
		}
	}

	private sealed class Class147
	{
		internal static int smethod_0()
		{
			return Class144.smethod_0(smethod_4(typeof(Class147)), Class144.smethod_2(Class144.smethod_1(smethod_4(typeof(Class150)), smethod_4(typeof(Class149))), Class144.smethod_2(smethod_4(typeof(Class148)) ^ 0x5823E03, Class150.smethod_0())));
		}
	}

	private sealed class Class148
	{
		internal static int smethod_0()
		{
			return Class144.smethod_2(Class144.smethod_0(Class145.smethod_0() ^ 0x1F74F46E, smethod_4(typeof(Class143))), Class144.smethod_1(smethod_4(typeof(Class149)) ^ smethod_4(typeof(Class147)), -988931923));
		}
	}

	private sealed class Class149
	{
		internal static int smethod_0()
		{
			return Class144.smethod_2(Class144.smethod_1(smethod_4(typeof(Class145)), Class144.smethod_2(smethod_4(typeof(Class149)), smethod_4(typeof(Class150)))), Class147.smethod_0());
		}
	}

	private sealed class Class150
	{
		internal static int smethod_0()
		{
			return Class144.smethod_1(Class144.smethod_1(Class148.smethod_0(), Class144.smethod_0(smethod_4(typeof(Class150)), Class145.smethod_0())), smethod_4(typeof(Class147)));
		}
	}

	private static Class146 class146_0 = new Class146();

	internal static long smethod_0()
	{
		if ((object)Assembly.GetCallingAssembly() == typeof(Class142).Assembly && smethod_2())
		{
			lock (class146_0)
			{
				long num = class146_0.method_0();
				if (num == 0L)
				{
					Assembly executingAssembly = Assembly.GetExecutingAssembly();
					List<byte> list = new List<byte>();
					AssemblyName assemblyName;
					try
					{
						assemblyName = executingAssembly.GetName();
					}
					catch
					{
						assemblyName = new AssemblyName(executingAssembly.FullName);
					}
					byte[] array = assemblyName.GetPublicKeyToken();
					if (array != null && array.Length == 0)
					{
						array = null;
					}
					if (array != null)
					{
						list.AddRange(array);
					}
					list.AddRange(Encoding.Unicode.GetBytes(assemblyName.Name));
					int num2 = smethod_4(typeof(Class142));
					int num3 = Class149.smethod_0();
					list.Add((byte)num2);
					list.Add((byte)(num3 >> 8));
					list.Add((byte)(num2 >> 16));
					list.Add((byte)(num3 >> 16));
					list.Add((byte)(num2 >> 24));
					list.Add((byte)num3);
					list.Add((byte)(num2 >> 8));
					list.Add((byte)(num3 >> 24));
					int count = list.Count;
					ulong num4 = 0uL;
					for (int i = 0; i != count; i++)
					{
						num4 += list[i];
						num4 += num4 << 20;
						num4 ^= num4 >> 12;
						list[i] = 0;
					}
					num4 += num4 << 6;
					num4 ^= num4 >> 22;
					num4 += num4 << 30;
					num = (long)num4;
					num ^= -2147337739196447501L;
					class146_0.method_1(num);
				}
				return num;
			}
		}
		return 0L;
	}

	internal static void smethod_1(byte[] byte_0)
	{
		if ((object)Assembly.GetCallingAssembly() == typeof(Class142).Assembly && smethod_2())
		{
			long num = smethod_0();
			byte[] array = new byte[8]
			{
				(byte)num,
				(byte)(num >> 40),
				(byte)(num >> 56),
				(byte)(num >> 48),
				(byte)(num >> 32),
				(byte)(num >> 24),
				(byte)(num >> 16),
				(byte)(num >> 8)
			};
			int num2 = byte_0.Length;
			for (int i = 0; i != num2; i++)
			{
				byte_0[i] ^= (byte)(array[i & 7] + i);
			}
		}
	}

	private static bool smethod_2()
	{
		if (!smethod_3())
		{
			return false;
		}
		return true;
	}

	private static bool smethod_3()
	{
		StackTrace stackTrace = new StackTrace();
		Type type = (stackTrace.GetFrame(3)?.GetMethod())?.DeclaringType;
		if ((object)type == typeof(RuntimeMethodHandle))
		{
			return false;
		}
		if ((object)type == null)
		{
			return false;
		}
		if ((object)type.Assembly != typeof(Class142).Assembly)
		{
			return false;
		}
		return true;
	}

	private static int smethod_4(Type type_0)
	{
		return type_0.MetadataToken;
	}
}
