using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using FXCommonObjects;
using Microsoft.Win32;

public sealed class GClass87 : GInterface0
{
	public delegate void GDelegate9(string string_0, float float_0, float float_1);

	[StructLayout(LayoutKind.Auto)]
	private struct Struct125 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public GClass87 gclass87_0;

		private void MoveNext()
		{
			GClass87 gClass = gclass87_0;
			try
			{
				if (gClass.bool_4)
				{
					gClass.method_5();
				}
				else
				{
					gClass.method_6();
				}
			}
			catch (Exception exception)
			{
				int_0 = -2;
				asyncTaskMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			asyncTaskMethodBuilder_0.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public delegate void GDelegate10();

	private sealed class Class559
	{
		public GClass87 gclass87_0;

		public IPEndPoint ipendPoint_0;

		internal void method_0()
		{
			while (gclass87_0.bool_0)
			{
				try
				{
					byte[] byte_ = gclass87_0.udpClient_0.Receive(ref ipendPoint_0);
					smethod_0(byte_, byte_1);
					gclass87_0.method_8(byte_);
				}
				catch (Exception ex)
				{
					gclass87_0.WriteToLog(Class439.smethod_0(-435405413) + ex.Message);
					gclass87_0.Status = ConnectionStatus.DISCONNECTED;
					gclass87_0.gdelegate5_0?.Invoke(gclass87_0, gclass87_0.Status);
					gclass87_0.bool_0 = false;
					break;
				}
			}
		}
	}

	public delegate void GDelegate11();

	[StructLayout(LayoutKind.Auto)]
	private struct Struct126 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public GClass87 gclass87_0;

		private void MoveNext()
		{
			GClass87 gClass = gclass87_0;
			try
			{
				if (gClass.bool_4)
				{
					try
					{
						gClass.udpClient_0.Client.Close();
					}
					catch
					{
					}
					gClass.cancellationTokenSource_0.Cancel();
					gClass.bool_0 = false;
					gClass.WriteToLog(Class439.smethod_0(-435404936));
				}
				else
				{
					gClass.bool_1 = true;
					gClass.bool_0 = false;
					gClass.method_9();
				}
			}
			catch (Exception exception)
			{
				int_0 = -2;
				asyncTaskMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			asyncTaskMethodBuilder_0.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static string string_0 = Class439.smethod_0(-435405009);

	public string string_1 = Class439.smethod_0(-435404980);

	public int int_0 = 10036;

	public string string_2 = string.Empty;

	public string string_3 = Class439.smethod_0(-435404976);

	private Thread thread_0;

	private Socket socket_0;

	public bool bool_0;

	public bool bool_1 = true;

	public bool bool_2;

	private bool bool_3;

	private int int_1;

	public List<string> list_0;

	private System.Timers.Timer timer_0;

	private int int_2 = 1;

	public bool bool_4;

	private int int_3 = 24568;

	private int int_4 = 24569;

	private static IPAddress ipaddress_0 = IPAddress.Parse(Class439.smethod_0(-435404995));

	private CancellationTokenSource cancellationTokenSource_0 = new CancellationTokenSource();

	private UdpClient udpClient_0;

	private static byte[] byte_0 = new byte[18]
	{
		104, 19, 24, 22, 23, 34, 51, 36, 136, 104,
		19, 24, 22, 23, 34, 51, 36, 136
	};

	private static byte[] byte_1 = new byte[18]
	{
		39, 21, 24, 22, 25, 34, 51, 37, 56, 72,
		19, 24, 25, 23, 33, 35, 36, 120
	};

	private static int[] int_5 = new int[3] { 10036, 9036, 9038 };

	private int int_6;

	private ConnectionStatus connectionStatus_0;

	private string string_4 = string.Empty;

	private FXSymbolList fxsymbolList_0;

	private List<GClass36> list_1 = new List<GClass36>();

	private List<string> list_2;

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private GDelegate1 gdelegate1_0;

	private DateTime dateTime_0 = DateTime.MinValue;

	private bool bool_5;

	public string Host => string_1;

	public ConnectionStatus Status
	{
		[CompilerGenerated]
		get
		{
			return connectionStatus_0;
		}
		[CompilerGenerated]
		set
		{
			connectionStatus_0 = value;
		}
	}

	public string SymbolsFilePath
	{
		[CompilerGenerated]
		get
		{
			return string_4;
		}
		[CompilerGenerated]
		set
		{
			string_4 = value;
		}
	}

	public FXSymbolList SymbolsList
	{
		[CompilerGenerated]
		get
		{
			return fxsymbolList_0;
		}
		[CompilerGenerated]
		set
		{
			fxsymbolList_0 = value;
		}
	}

	public List<GClass36> indicesList
	{
		[CompilerGenerated]
		get
		{
			return list_1;
		}
		[CompilerGenerated]
		set
		{
			list_1 = value;
		}
	}

	public List<string> ConnectionLog
	{
		[CompilerGenerated]
		get
		{
			return list_2;
		}
		[CompilerGenerated]
		set
		{
			list_2 = value;
		}
	}

	public DateTime LastOrderSendTime
	{
		[CompilerGenerated]
		get
		{
			return dateTime_0;
		}
		[CompilerGenerated]
		set
		{
			dateTime_0 = value;
		}
	}

	public bool ProcessingOrder
	{
		[CompilerGenerated]
		get
		{
			return bool_5;
		}
		[CompilerGenerated]
		set
		{
			bool_5 = value;
		}
	}

	public event GDelegate2 OnNewQuote
	{
		[CompilerGenerated]
		add
		{
			GDelegate2 gDelegate = gdelegate2_0;
			GDelegate2 gDelegate2;
			do
			{
				gDelegate2 = gDelegate;
				GDelegate2 value2 = (GDelegate2)Delegate.Combine(gDelegate2, value);
				gDelegate = Interlocked.CompareExchange(ref gdelegate2_0, value2, gDelegate2);
			}
			while ((object)gDelegate != gDelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GDelegate2 gDelegate = gdelegate2_0;
			GDelegate2 gDelegate2;
			do
			{
				gDelegate2 = gDelegate;
				GDelegate2 value2 = (GDelegate2)Delegate.Remove(gDelegate2, value);
				gDelegate = Interlocked.CompareExchange(ref gdelegate2_0, value2, gDelegate2);
			}
			while ((object)gDelegate != gDelegate2);
		}
	}

	public event GDelegate7 OnOrderUpdate
	{
		[CompilerGenerated]
		add
		{
			GDelegate7 gDelegate = gdelegate7_0;
			GDelegate7 gDelegate2;
			do
			{
				gDelegate2 = gDelegate;
				GDelegate7 value2 = (GDelegate7)Delegate.Combine(gDelegate2, value);
				gDelegate = Interlocked.CompareExchange(ref gdelegate7_0, value2, gDelegate2);
			}
			while ((object)gDelegate != gDelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GDelegate7 gDelegate = gdelegate7_0;
			GDelegate7 gDelegate2;
			do
			{
				gDelegate2 = gDelegate;
				GDelegate7 value2 = (GDelegate7)Delegate.Remove(gDelegate2, value);
				gDelegate = Interlocked.CompareExchange(ref gdelegate7_0, value2, gDelegate2);
			}
			while ((object)gDelegate != gDelegate2);
		}
	}

	public event GDelegate5 OnConnectionStatusChanged
	{
		[CompilerGenerated]
		add
		{
			GDelegate5 gDelegate = gdelegate5_0;
			GDelegate5 gDelegate2;
			do
			{
				gDelegate2 = gDelegate;
				GDelegate5 value2 = (GDelegate5)Delegate.Combine(gDelegate2, value);
				gDelegate = Interlocked.CompareExchange(ref gdelegate5_0, value2, gDelegate2);
			}
			while ((object)gDelegate != gDelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GDelegate5 gDelegate = gdelegate5_0;
			GDelegate5 gDelegate2;
			do
			{
				gDelegate2 = gDelegate;
				GDelegate5 value2 = (GDelegate5)Delegate.Remove(gDelegate2, value);
				gDelegate = Interlocked.CompareExchange(ref gdelegate5_0, value2, gDelegate2);
			}
			while ((object)gDelegate != gDelegate2);
		}
	}

	public GClass87()
	{
		method_3();
		method_4();
	}

	public GClass87(string string_5, int int_7, string string_6)
	{
		string_1 = string_5;
		int_0 = int_7;
		string_2 = string_6;
		method_3();
		method_4();
	}

	public void method_0(string string_5)
	{
	}

	public void method_1(GDelegate1 gdelegate1_1)
	{
		GDelegate1 gDelegate = gdelegate1_0;
		GDelegate1 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate1 value = (GDelegate1)Delegate.Combine(gDelegate2, gdelegate1_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate1_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	public void method_2(GDelegate1 gdelegate1_1)
	{
		GDelegate1 gDelegate = gdelegate1_0;
		GDelegate1 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate1 value = (GDelegate1)Delegate.Remove(gDelegate2, gdelegate1_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate1_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	private void method_3()
	{
		SymbolsList = new FXSymbolList();
		ConnectionLog = new List<string>();
		if (File.Exists(SymbolsFilePath))
		{
			SymbolsList.LoadSymbolsListFromFile(SymbolsFilePath);
		}
		Status = ConnectionStatus.DISCONNECTED;
	}

	private void method_4()
	{
		timer_0 = new System.Timers.Timer(10000.0);
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.AutoReset = true;
	}

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (bool_1)
		{
			timer_0.Enabled = false;
		}
		else if (!bool_0)
		{
			Connect();
		}
	}

	private static void smethod_0(byte[] byte_2, byte[] byte_3)
	{
		for (int i = 0; i < byte_2.Length; i++)
		{
			byte_2[i] ^= byte_3[i % byte_3.Length];
		}
	}

	private static string smethod_1(string string_5, string string_6)
	{
		string s = string_5 + string_5.Substring(1, 2) + string_6 + string_6.Substring(0, 3);
		byte[] bytes = new UTF8Encoding().GetBytes(s);
		return BitConverter.ToString(((HashAlgorithm)CryptoConfig.CreateFromName(Class439.smethod_0(-435405049))).ComputeHash(bytes)).Replace(Class439.smethod_0(-435405027), string.Empty).ToLower();
	}

	public async Task Connect()
	{
		if (bool_4)
		{
			method_5();
		}
		else
		{
			method_6();
		}
	}

	public static IPAddress smethod_2()
	{
		IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
		int num = 0;
		IPAddress iPAddress;
		while (true)
		{
			if (num < addressList.Length)
			{
				iPAddress = addressList[num];
				if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
				{
					break;
				}
				num++;
				continue;
			}
			throw new Exception(Class439.smethod_0(-435405035));
		}
		return iPAddress;
	}

	public void method_5()
	{
		Class559 @class = new Class559();
		@class.gclass87_0 = this;
		cancellationTokenSource_0 = new CancellationTokenSource();
		bool_3 = true;
		IPAddress iPAddress = smethod_2();
		IPAddress iPAddress2 = IPAddress.Parse(string_1);
		try
		{
			udpClient_0 = new UdpClient();
			udpClient_0.ExclusiveAddressUse = false;
			udpClient_0.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, optionValue: true);
			IPEndPoint localEP = new IPEndPoint(IPAddress.Any, int_4);
			udpClient_0.Client.Bind(localEP);
			@class.ipendPoint_0 = new IPEndPoint(ipaddress_0, int_4);
			byte[] array = new byte[12];
			Buffer.BlockCopy(ipaddress_0.GetAddressBytes(), 0, array, 0, 4);
			Buffer.BlockCopy(iPAddress2.GetAddressBytes(), 0, array, 4, 4);
			Buffer.BlockCopy(iPAddress.GetAddressBytes(), 0, array, 8, 4);
			udpClient_0.Client.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.AddSourceMembership, array);
			bool_0 = true;
			WriteToLog(Class439.smethod_0(-435405097));
			Status = ConnectionStatus.CONNECTED;
			Task.Run((Action)@class.method_0, cancellationTokenSource_0.Token);
		}
		catch (Exception ex)
		{
			WriteToLog(Class439.smethod_0(-435405343) + ex.ToString());
			bool_0 = false;
			Status = ConnectionStatus.DISCONNECTED;
			gdelegate5_0?.Invoke(this, Status);
		}
	}

	public void method_6()
	{
		bool_0 = false;
		bool_3 = true;
		int port = int_0;
		if (int_6 != 0)
		{
			port = int_5[int_6];
		}
		if (string_1 == Class439.smethod_0(-435404980) && Status == ConnectionStatus.BROKEN)
		{
			int_6++;
			if (int_6 > 2)
			{
				int_6 = 0;
			}
			port = int_5[int_6];
		}
		WriteToLog(Class439.smethod_0(-435406250) + string_1 + Class439.smethod_0(-435406277) + port + Class439.smethod_0(-435405148) + int_2++);
		Status = ConnectionStatus.CONNECTING;
		try
		{
			socket_0 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			socket_0.NoDelay = true;
			socket_0.ReceiveTimeout = 60000;
			IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(string_1), port);
			socket_0.Connect(remoteEP);
			if (!socket_0.Connected)
			{
				return;
			}
			int_2 = 1;
			bool_0 = true;
			bool_1 = false;
			Status = ConnectionStatus.CONNECTED;
			gdelegate5_0?.Invoke(this, Status);
			timer_0.Enabled = false;
			if (string_2 != string.Empty)
			{
				try
				{
					byte[] bytes = Encoding.ASCII.GetBytes(Class439.smethod_0(-435405172) + smethod_1(string_2, string_3) + Class439.smethod_0(-435405166));
					socket_0.Send(bytes);
				}
				catch (Exception ex)
				{
					WriteToLog(Class439.smethod_0(-435405205) + ex.ToString());
				}
			}
			thread_0 = new Thread(method_7);
			thread_0.Start();
			WriteToLog(Class439.smethod_0(-435405217));
		}
		catch (Exception ex2)
		{
			WriteToLog(Class439.smethod_0(-435405343) + ex2.ToString());
			bool_0 = false;
			Status = ConnectionStatus.DISCONNECTED;
			gdelegate5_0?.Invoke(this, Status);
			WriteToLog(Class439.smethod_0(-435405346));
			if (!bool_1)
			{
				Status = ConnectionStatus.BROKEN;
				timer_0.Enabled = true;
			}
		}
	}

	private void method_7()
	{
		Class126 @class = new Class126();
		@class.delegate0_0 = method_8;
		while (!bool_1)
		{
			try
			{
				int num = socket_0.Receive(@class.byte_0, @class.int_1, 8192 - @class.int_1, SocketFlags.None);
				@class.method_0(num);
				if (num == 0)
				{
					WriteToLog(Class439.smethod_0(-435405257));
					socket_0.Close();
					break;
				}
			}
			catch (Exception ex)
			{
				WriteToLog(Class439.smethod_0(-435405413) + ex.Message);
				method_9();
				break;
			}
		}
		Status = ConnectionStatus.DISCONNECTED;
		gdelegate5_0?.Invoke(this, Status);
		if (!bool_1)
		{
			Status = ConnectionStatus.BROKEN;
			timer_0.Enabled = true;
		}
		bool_0 = false;
		thread_0.Abort();
	}

	private void method_8(byte[] byte_2)
	{
		int num = byte_2.Length;
		if (num == 31 || num == 8 || num == 52 || num == 14)
		{
			string @string;
			try
			{
				@string = Encoding.ASCII.GetString(byte_2, 0, num);
			}
			catch (Exception ex)
			{
				WriteToLog(Class439.smethod_0(-435405289) + ex.Message);
				return;
			}
			if (@string.Trim().Equals(Class439.smethod_0(-435412492)))
			{
				bool_3 = false;
				throw new Exception(Class439.smethod_0(-435412562));
			}
			if (@string.Trim().Equals(Class439.smethod_0(-435412580)))
			{
				bool_3 = false;
				int_1++;
				if (int_1 > 10)
				{
					bool_1 = true;
				}
				throw new Exception(Class439.smethod_0(-435412645));
			}
			if (@string.Trim().Equals(Class439.smethod_0(-435412691)))
			{
				bool_3 = true;
				int_1 = 0;
				return;
			}
			if (@string.Trim().Equals(Class439.smethod_0(-435412676)))
			{
				int_1 = 0;
				bool_3 = false;
			}
		}
		if (!bool_3 || num <= 0)
		{
			return;
		}
		BitConverter.ToDouble(byte_2, 0);
		int num2 = BitConverter.ToInt32(byte_2, 8);
		int num3 = 12;
		for (int i = 0; i < num2; i++)
		{
			if (byte_2[num3] != 42)
			{
				break;
			}
			num3++;
			int num4 = BitConverter.ToInt32(byte_2, num3);
			num3 += 4;
			string string2 = Encoding.Unicode.GetString(byte_2, num3, num4 * 2);
			num3 += num4 * 2;
			float num5 = BitConverter.ToSingle(byte_2, num3);
			num3 += 4;
			float num6 = BitConverter.ToSingle(byte_2, num3);
			num3 += 4;
			string2 = string2.Replace(Class439.smethod_0(-435412735), string.Empty);
			GClass47 symbolByName = GetSymbolByName(string2);
			if (symbolByName != null)
			{
				symbolByName.double_5 = num6;
				symbolByName.double_4 = num5;
				symbolByName.dateTime_1 = DateTime.Now;
				symbolByName.dateTime_0 = DateTime.Now;
				gdelegate2_0?.Invoke(this, symbolByName);
			}
		}
	}

	public void method_9()
	{
		if (socket_0 != null)
		{
			try
			{
				byte[] bytes = Encoding.ASCII.GetBytes(Class439.smethod_0(-435412711));
				socket_0.Send(bytes);
				socket_0.Shutdown(SocketShutdown.Both);
				socket_0.Disconnect(reuseSocket: true);
			}
			catch (Exception)
			{
			}
		}
	}

	public async Task Disconnect()
	{
		if (bool_4)
		{
			try
			{
				udpClient_0.Client.Close();
			}
			catch
			{
			}
			cancellationTokenSource_0.Cancel();
			bool_0 = false;
			WriteToLog(Class439.smethod_0(-435404936));
		}
		else
		{
			bool_1 = true;
			bool_0 = false;
			method_9();
		}
	}

	public void SaveToRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
		registryKey.SetValue(Class439.smethod_0(-435412755), string_1);
		registryKey.SetValue(Class439.smethod_0(-435412752), int_0);
		registryKey.SetValue(Class439.smethod_0(-435412799), string_2);
		registryKey.SetValue(Class439.smethod_0(-435412784), bool_4);
		registryKey.SetValue(Class439.smethod_0(-435412819), SymbolsFilePath);
		try
		{
			currentUser.DeleteSubKeyTree(AppKey + Class439.smethod_0(-435412809));
		}
		catch (Exception)
		{
		}
		foreach (GClass47 symbols in SymbolsList)
		{
			symbols.method_8(AppKey + Class439.smethod_0(-435412838) + symbols.UnicId);
		}
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
		string_1 = registryKey.GetValue(Class439.smethod_0(-435412755), Class439.smethod_0(-435404980)).ToString();
		int_0 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435412752), Class439.smethod_0(-435412891)).ToString());
		string_2 = registryKey.GetValue(Class439.smethod_0(-435412799), string.Empty).ToString();
		bool_4 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435412784), Class439.smethod_0(-435404847)).ToString());
		SymbolsFilePath = registryKey.GetValue(Class439.smethod_0(-435412819), string.Empty).ToString();
		RegistryKey registryKey2 = currentUser.OpenSubKey(AppKey + Class439.smethod_0(-435412809));
		if (registryKey2 != null)
		{
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Length; i++)
			{
				GClass47 gClass = new GClass47();
				gClass.method_9(AppKey + Class439.smethod_0(-435412880) + subKeyNames[i]);
				SymbolsList.Add(gClass);
			}
		}
	}

	public void SubcribeSymbol(string SymbName)
	{
	}

	public void UnsubcribeSymbol(string SymbName)
	{
	}

	public bool SendOrder(FXOrder Order)
	{
		return true;
	}

	public bool CloseOrder(FXOrder Order)
	{
		return true;
	}

	public bool CancelOrder(FXOrder Order)
	{
		return true;
	}

	public bool CloseOrderPart(FXOrder Order, double volume)
	{
		return true;
	}

	public GClass47 GetSymbolByName(string SymbName)
	{
		try
		{
			foreach (GClass47 symbols in SymbolsList)
			{
				if (symbols.Name == SymbName)
				{
					return symbols;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public void WriteToLog(string message)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		ConnectionLog.Insert(0, text + Class439.smethod_0(-435406247) + message);
	}

	public double GetBalance()
	{
		return 0.0;
	}

	public double GetEquity()
	{
		return 0.0;
	}

	public double GetMargin()
	{
		return 0.0;
	}

	public double GetLeverage()
	{
		return 0.0;
	}
}
