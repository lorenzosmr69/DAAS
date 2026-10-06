using System;
using System.Runtime.InteropServices;
using Lec787cf62814252c91aa0f65LaLa895;

internal sealed class Class356
{
	public struct Struct66
	{
		public int int_0;

		public IntPtr intptr_0;

		public bool bool_0;
	}

	public struct Struct67
	{
		public IntPtr intptr_0;

		public IntPtr intptr_1;

		public uint uint_0;

		public uint uint_1;
	}

	public struct Struct68
	{
		public int int_0;

		public string string_0;

		public string string_1;

		public string string_2;

		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;

		public uint uint_6;

		public uint uint_7;

		public short short_0;

		public short short_1;

		public IntPtr intptr_0;

		public IntPtr intptr_1;

		public IntPtr intptr_2;

		public IntPtr intptr_3;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr GetStdHandle(int int_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool CreatePipe(out IntPtr intptr_0, out IntPtr intptr_1, ref Struct66 struct66_0, uint uint_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool CloseHandle(IntPtr intptr_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool SetHandleInformation(IntPtr intptr_0, uint uint_0, uint uint_1);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool ReadFile(IntPtr intptr_0, byte[] byte_0, uint uint_0, out uint uint_1, IntPtr intptr_1);

	internal static bool smethod_0(string string_0, string string_1, string[] string_2, bool bool_0)
	{
		object[] object_ = new object[4] { string_0, string_1, string_2, bool_0 };
		return (bool)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20293\u20296".Replace("\u2029", "")), bool_0: true), object_);
	}

	private static bool smethod_1(string string_0, string string_1)
	{
		if (string_0 != null && string_1 != null)
		{
			int length = string_0.Length;
			int length2 = string_1.Length;
			int num = 0;
			while (true)
			{
				if (num <= length - length2)
				{
					bool flag = true;
					for (int i = 0; i < length2; i++)
					{
						if (string_0[num + i] != string_1[i])
						{
							flag = false;
							break;
						}
					}
					if (flag)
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
		return false;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool CreateProcess(string string_0, string string_1, IntPtr intptr_0, IntPtr intptr_1, bool bool_0, uint uint_0, IntPtr intptr_2, string string_2, [In] ref Struct68 struct68_0, out Struct67 struct67_0);
}
