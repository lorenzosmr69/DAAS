using System;
using System.Runtime.InteropServices;
using System.Threading;
using FXCommonObjects;

internal static class Class461
{
	[StructLayout(LayoutKind.Sequential)]
	private sealed class Class462
	{
		public int int_0;

		public ServiceState serviceState_0;

		public int int_1;

		public int int_2;

		public int int_3;

		public int int_4;

		public int int_5;
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
	private static extern IntPtr OpenSCManagerW(string string_0, string string_1, ScmAccessRights scmAccessRights_0);

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr OpenService(IntPtr intptr_0, string string_0, ServiceAccessRights serviceAccessRights_0);

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr CreateService(IntPtr intptr_0, string string_0, string string_1, ServiceAccessRights serviceAccessRights_0, int int_0, ServiceBootFlag serviceBootFlag_0, ServiceError serviceError_0, string string_2, string string_3, IntPtr intptr_1, string string_4, string string_5, string string_6);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CloseServiceHandle(IntPtr intptr_0);

	[DllImport("advapi32.dll")]
	private static extern int QueryServiceStatus(IntPtr intptr_0, Class462 class462_0);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DeleteService(IntPtr intptr_0);

	[DllImport("advapi32.dll")]
	private static extern int ControlService(IntPtr intptr_0, ServiceControl serviceControl_0, Class462 class462_0);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern int StartService(IntPtr intptr_0, int int_0, int int_1);

	public static void smethod_0(string string_0)
	{
		IntPtr intptr_ = smethod_10(ScmAccessRights.AllAccess);
		try
		{
			IntPtr intPtr = OpenService(intptr_, string_0, ServiceAccessRights.AllAccess);
			if (intPtr == IntPtr.Zero)
			{
				throw new ApplicationException(Class439.smethod_0(-435284463));
			}
			try
			{
				smethod_6(intPtr);
				if (!DeleteService(intPtr))
				{
					throw new ApplicationException(Class439.smethod_0(-435283470) + Marshal.GetLastWin32Error());
				}
			}
			finally
			{
				CloseServiceHandle(intPtr);
			}
		}
		finally
		{
			CloseServiceHandle(intptr_);
		}
	}

	public static bool smethod_1(string string_0)
	{
		IntPtr intptr_ = smethod_10(ScmAccessRights.Connect);
		try
		{
			IntPtr intPtr = OpenService(intptr_, string_0, ServiceAccessRights.QueryStatus);
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			CloseServiceHandle(intPtr);
			return true;
		}
		finally
		{
			CloseServiceHandle(intptr_);
		}
	}

	public static void smethod_2(string string_0, string string_1, string string_2)
	{
		IntPtr intptr_ = smethod_10(ScmAccessRights.AllAccess);
		try
		{
			IntPtr intPtr = OpenService(intptr_, string_0, ServiceAccessRights.AllAccess);
			if (intPtr == IntPtr.Zero)
			{
				intPtr = CreateService(intptr_, string_0, string_1, ServiceAccessRights.AllAccess, 16, ServiceBootFlag.AutoStart, ServiceError.Normal, string_2, null, IntPtr.Zero, null, null, null);
			}
			if (intPtr == IntPtr.Zero)
			{
				throw new ApplicationException(Class439.smethod_0(-435283502));
			}
			try
			{
				smethod_5(intPtr);
			}
			finally
			{
				CloseServiceHandle(intPtr);
			}
		}
		finally
		{
			CloseServiceHandle(intptr_);
		}
	}

	public static void smethod_3(string string_0)
	{
		IntPtr intptr_ = smethod_10(ScmAccessRights.Connect);
		try
		{
			IntPtr intPtr = OpenService(intptr_, string_0, ServiceAccessRights.QueryStatus | ServiceAccessRights.Start);
			if (intPtr == IntPtr.Zero)
			{
				throw new ApplicationException(Class439.smethod_0(-435283533));
			}
			try
			{
				smethod_5(intPtr);
			}
			finally
			{
				CloseServiceHandle(intPtr);
			}
		}
		finally
		{
			CloseServiceHandle(intptr_);
		}
	}

	public static void smethod_4(string string_0)
	{
		IntPtr intptr_ = smethod_10(ScmAccessRights.Connect);
		try
		{
			IntPtr intPtr = OpenService(intptr_, string_0, ServiceAccessRights.QueryStatus | ServiceAccessRights.Stop);
			if (intPtr == IntPtr.Zero)
			{
				throw new ApplicationException(Class439.smethod_0(-435283533));
			}
			try
			{
				smethod_6(intPtr);
			}
			finally
			{
				CloseServiceHandle(intPtr);
			}
		}
		finally
		{
			CloseServiceHandle(intptr_);
		}
	}

	private static void smethod_5(IntPtr intptr_0)
	{
		new Class462();
		StartService(intptr_0, 0, 0);
		if (!smethod_9(intptr_0, ServiceState.StartPending, ServiceState.Running))
		{
			throw new ApplicationException(Class439.smethod_0(-435283555));
		}
	}

	private static void smethod_6(IntPtr intptr_0)
	{
		Class462 class462_ = new Class462();
		ControlService(intptr_0, ServiceControl.Stop, class462_);
		if (!smethod_9(intptr_0, ServiceState.StopPending, ServiceState.Stopped))
		{
			throw new ApplicationException(Class439.smethod_0(-435283585));
		}
	}

	public static ServiceState smethod_7(string string_0)
	{
		IntPtr intptr_ = smethod_10(ScmAccessRights.Connect);
		try
		{
			IntPtr intPtr = OpenService(intptr_, string_0, ServiceAccessRights.QueryStatus);
			if (!(intPtr == IntPtr.Zero))
			{
				try
				{
					return smethod_8(intPtr);
				}
				finally
				{
					CloseServiceHandle(intPtr);
				}
			}
			return ServiceState.NotFound;
		}
		finally
		{
			CloseServiceHandle(intptr_);
		}
	}

	private static ServiceState smethod_8(IntPtr intptr_0)
	{
		Class462 @class = new Class462();
		if (QueryServiceStatus(intptr_0, @class) == 0)
		{
			throw new ApplicationException(Class439.smethod_0(-435283624));
		}
		return @class.serviceState_0;
	}

	private static bool smethod_9(IntPtr intptr_0, ServiceState serviceState_0, ServiceState serviceState_1)
	{
		Class462 @class = new Class462();
		QueryServiceStatus(intptr_0, @class);
		if (@class.serviceState_0 == serviceState_1)
		{
			return true;
		}
		int tickCount = Environment.TickCount;
		int int_ = @class.int_4;
		while (@class.serviceState_0 == serviceState_0)
		{
			int num = @class.int_5 / 10;
			if (num < 1000)
			{
				num = 1000;
			}
			else if (num > 10000)
			{
				num = 10000;
			}
			Thread.Sleep(num);
			if (QueryServiceStatus(intptr_0, @class) == 0)
			{
				break;
			}
			if (@class.int_4 > int_)
			{
				tickCount = Environment.TickCount;
				int_ = @class.int_4;
			}
			else if (Environment.TickCount - tickCount > @class.int_5)
			{
				break;
			}
		}
		return @class.serviceState_0 == serviceState_1;
	}

	private static IntPtr smethod_10(ScmAccessRights scmAccessRights_0)
	{
		IntPtr intPtr = OpenSCManagerW(null, null, scmAccessRights_0);
		if (intPtr == IntPtr.Zero)
		{
			throw new ApplicationException(Class439.smethod_0(-435283662));
		}
		return intPtr;
	}
}
