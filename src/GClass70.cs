using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

public sealed class GClass70
{
	private sealed class Class481
	{
		public string string_0;

		public IntPtr intptr_0;

		internal bool method_0(IntPtr intptr_1, IntPtr intptr_2)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			if (GetWindowText(intptr_1, stringBuilder, stringBuilder.Capacity) > 0 && stringBuilder.ToString().Contains(string_0))
			{
				intptr_0 = intptr_1;
				return false;
			}
			return true;
		}
	}

	private struct Struct101
	{
		public int int_0;

		public int int_1;

		public int int_2;

		public int int_3;
	}

	private sealed class Class482
	{
		public int int_0;

		public IntPtr intptr_0;

		internal bool method_0(IntPtr intptr_1, IntPtr intptr_2)
		{
			GetWindowThreadProcessId(intptr_1, out var uint_);
			if (uint_ == int_0)
			{
				intptr_0 = intptr_1;
				return false;
			}
			return true;
		}
	}

	private delegate bool Delegate26(IntPtr intptr_0, IntPtr intptr_1);

	private delegate bool Delegate27(IntPtr intptr_0, IntPtr intptr_1);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr SendMessage(IntPtr intptr_0, uint uint_0, IntPtr intptr_1, IntPtr intptr_2);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool PostMessage(IntPtr intptr_0, uint uint_0, IntPtr intptr_1, IntPtr intptr_2);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr GetSystemMenu(IntPtr intptr_0, [MarshalAs(UnmanagedType.Bool)] bool bool_0);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr GetMenu(IntPtr intptr_0);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr GetSubMenu(IntPtr intptr_0, int int_0);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern int GetMenuItemCount(IntPtr intptr_0);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int GetMenuString(IntPtr intptr_0, int int_0, StringBuilder stringBuilder_0, int int_1, uint uint_0);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ShowWindow(IntPtr intptr_0, int int_0);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr FindWindow(string string_0, string string_1);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int GetClassName(IntPtr intptr_0, StringBuilder stringBuilder_0, int int_0);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int GetWindowText(IntPtr intptr_0, StringBuilder stringBuilder_0, int int_0);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr intptr_0, out uint uint_0);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnumWindows(Delegate26 delegate26_0, IntPtr intptr_0);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnumChildWindows(IntPtr intptr_0, Delegate27 delegate27_0, IntPtr intptr_1);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetWindowRect(IntPtr intptr_0, out Struct101 struct101_0);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetClientRect(IntPtr intptr_0, out Struct101 struct101_0);

	private static IntPtr smethod_0(string string_0, int int_0)
	{
		Class482 obj = new Class482
		{
			int_0 = int_0,
			intptr_0 = IntPtr.Zero
		};
		EnumWindows(obj.method_0, IntPtr.Zero);
		return obj.intptr_0;
	}

	private static IntPtr smethod_1(string string_0, IntPtr intptr_0)
	{
		Class481 @class = new Class481();
		@class.string_0 = string_0;
		@class.intptr_0 = IntPtr.Zero;
		EnumChildWindows(intptr_0, @class.method_0, IntPtr.Zero);
		return @class.intptr_0;
	}

	private static bool smethod_2(IntPtr intptr_0, IntPtr intptr_1)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		GetClassName(intptr_0, stringBuilder, stringBuilder.Capacity);
		Console.WriteLine(string.Format(Class439.smethod_0(-435286672), stringBuilder));
		return true;
	}

	public static void smethod_3(IntPtr intptr_0)
	{
		SendMessage(intptr_0, 274u, new IntPtr(61488), IntPtr.Zero);
		Thread.Sleep(500);
		IntPtr intptr_ = smethod_1(Class439.smethod_0(-435286708), intptr_0);
		IntPtr intptr_2 = smethod_1(Class439.smethod_0(-435286692), intptr_);
		if (GetClientRect(intptr_2, out var struct101_))
		{
			int num = struct101_.int_0 + 10;
			IntPtr intptr_3 = (IntPtr)((struct101_.int_1 + 10 << 16) | num);
			PostMessage(intptr_2, 123u, IntPtr.Zero, intptr_3);
		}
	}
}
