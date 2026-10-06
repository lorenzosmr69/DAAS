using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using Lec787cf62814252c91aa0f65LaLa895;

internal sealed class Class156
{
	internal struct Struct12
	{
		internal IntPtr intptr_0;

		internal int int_0;

		internal IPAddress method_0()
		{
			AddressFamily addressFamily = ((int_0 > 16) ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork);
			new SocketAddress(addressFamily, int_0);
			byte[] array = new byte[(int_0 / IntPtr.Size + 2) * IntPtr.Size];
			array[0] = (byte)addressFamily;
			array[1] = 0;
			Marshal.Copy(intptr_0, array, 0, int_0);
			switch (addressFamily)
			{
			case AddressFamily.InterNetworkV6:
			{
				byte[] array3 = new byte[16];
				for (int i = 0; i < array3.Length; i++)
				{
					array3[i] = array[i + 8];
				}
				long scopeid = (array[27] << 24) + (array[26] << 16) + (array[25] << 8) + array[24];
				return new IPAddress(array3, scopeid);
			}
			case AddressFamily.InterNetwork:
			{
				byte[] array2 = new byte[4];
				Array.Copy(array, 4, array2, 0, 4);
				return new IPAddress(array2);
			}
			default:
				return IPAddress.None;
			}
		}

		internal string method_1()
		{
			AddressFamily addressFamily = ((int_0 > 16) ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork);
			new SocketAddress(addressFamily, int_0);
			byte[] array = new byte[(int_0 / IntPtr.Size + 2) * IntPtr.Size];
			array[0] = (byte)addressFamily;
			array[1] = 0;
			Marshal.Copy(intptr_0, array, 0, int_0);
			switch (addressFamily)
			{
			case AddressFamily.InterNetworkV6:
				return string.Empty;
			case AddressFamily.InterNetwork:
			{
				byte[] array2 = new byte[4];
				Array.Copy(array, 4, array2, 0, 4);
				return string.Format(Class439.smethod_0(-435381231), array2[0], array2[1], array2[2], array2[3]);
			}
			default:
				return string.Empty;
			}
		}
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct Struct13
	{
		internal uint uint_0;

		internal AdapterAddressFlags adapterAddressFlags_0;

		internal IntPtr intptr_0;

		internal Struct12 struct12_0;
	}

	internal struct Struct14
	{
		internal uint uint_0;

		internal AdapterAddressFlags adapterAddressFlags_0;

		internal IntPtr intptr_0;

		internal Struct12 struct12_0;

		internal PrefixOrigin prefixOrigin_0;

		internal SuffixOrigin suffixOrigin_0;

		internal DuplicateAddressDetectionState duplicateAddressDetectionState_0;

		internal uint uint_1;

		internal uint uint_2;

		internal uint uint_3;

		internal byte byte_0;
	}

	public struct Struct15
	{
		public uint uint_0;

		public uint uint_1;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct Struct16
	{
		internal uint uint_0;

		internal uint uint_1;

		internal IntPtr intptr_0;

		[MarshalAs(UnmanagedType.LPStr)]
		internal string string_0;

		internal IntPtr intptr_1;

		internal IntPtr intptr_2;

		internal IntPtr intptr_3;

		internal IntPtr intptr_4;

		internal string string_1;

		internal string string_2;

		internal string string_3;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		internal byte[] byte_0;

		internal uint uint_2;

		internal AdapterFlags adapterFlags_0;

		internal uint uint_3;

		internal NetworkInterfaceType networkInterfaceType_0;

		internal OperationalStatus operationalStatus_0;

		internal uint uint_4;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		internal uint[] uint_5;

		internal IntPtr intptr_5;

		internal ulong ulong_0;

		internal ulong ulong_1;

		internal IntPtr intptr_6;

		internal IntPtr intptr_7;

		internal uint uint_6;

		internal uint uint_7;

		internal ulong ulong_2;

		internal Struct12 struct12_0;

		internal uint uint_8;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		internal byte[] byte_1;

		internal InterfaceConnectionType interfaceConnectionType_0;

		internal InterfaceTunnelType interfaceTunnelType_0;

		internal Struct12 struct12_1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 130)]
		internal byte[] byte_2;

		internal uint uint_9;

		internal uint uint_10;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct Struct17
	{
		internal uint uint_0;

		internal AdapterAddressFlags adapterAddressFlags_0;

		internal IntPtr intptr_0;

		internal Struct12 struct12_0;
	}

	public struct Struct18
	{
		public uint uint_0;

		public Struct15 struct15_0;

		public Struct15 struct15_1;

		public Struct15 struct15_2;

		public uint uint_1;

		public uint uint_2;
	}

	[Flags]
	internal enum AdapterAddressFlags
	{
		DnsEligible = 1,
		Transient = 2
	}

	[Flags]
	public enum AdapterFlags
	{
		DnsEnabled = 1,
		RegisterAdapterSuffix = 2,
		DhcpEnabled = 4,
		ReceiveOnly = 8,
		NoMulticast = 0x10,
		Ipv6OtherStatefulConfig = 0x20,
		NetBiosOverTcp = 0x40,
		IPv4Enabled = 0x80,
		IPv6Enabled = 0x100,
		IPv6ManagedAddressConfigurationSupported = 0x200
	}

	public enum GET_FILEEX_INFO_LEVELS
	{
		GetFileExInfoStandard,
		GetFileExMaxInfoLevel
	}

	[Flags]
	internal enum GetAdaptersAddressesFlags
	{
		SkipUnicast = 1,
		SkipAnycast = 2,
		SkipMulticast = 4,
		SkipDnsServer = 8,
		IncludePrefix = 0x10,
		SkipFriendlyName = 0x20,
		IncludeWins = 0x40,
		IncludeGateways = 0x80,
		IncludeAllInterfaces = 0x100,
		IncludeAllCompartments = 0x200,
		IncludeTunnelBindingOrder = 0x400
	}

	internal enum InterfaceConnectionType
	{
		Dedicated = 1,
		Passive,
		Demand,
		Maximum
	}

	internal enum InterfaceTunnelType
	{
		None = 0,
		Other = 1,
		Direct = 2,
		SixToFour = 11,
		Isatap = 13,
		Teredo = 14,
		IpHttps = 15
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetFileAttributesEx(string string_0, GET_FILEEX_INFO_LEVELS get_FILEEX_INFO_LEVELS_0, out Struct18 struct18_0);

	[DllImport("iphlpapi.dll", SetLastError = true)]
	private static extern uint GetAdaptersAddresses(uint uint_0, uint uint_1, IntPtr intptr_0, IntPtr intptr_1, ref uint uint_2);

	public static bool smethod_0(string string_0)
	{
		object[] object_ = new object[1] { string_0 };
		return (bool)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20292\u20299".Replace("\u2029", "")), bool_0: true), object_);
	}

	private static bool smethod_1(string string_0, string string_1)
	{
		object[] object_ = new object[2] { string_0, string_1 };
		return (bool)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20293\u20290".Replace("\u2029", "")), bool_0: true), object_);
	}

	private static string smethod_2(IPAddress ipaddress_0)
	{
		object[] object_ = new object[1] { ipaddress_0 };
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20293\u20291".Replace("\u2029", "")), bool_0: true), object_);
	}

	public static bool smethod_3()
	{
		return (bool)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20293\u20292".Replace("\u2029", "")), bool_0: true), null);
	}
}
