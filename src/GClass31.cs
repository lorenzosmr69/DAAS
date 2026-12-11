using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Management;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using FXCommonObjects;
using MT5ConnectorClass;
using Microsoft.Win32;
using mtapi.mt5;

public sealed class GClass31 : GInterface0
{
	private sealed class Class271
	{
		public int int_0;

		internal int method_0(long long_0, int int_1)
		{
			return int_0;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct46 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public GClass31 gclass31_0;

		private void MoveNext()
		{
			GClass31 gClass = gclass31_0;
			try
			{
				if (gClass.Status != ConnectionStatus.DISCONNECTED)
				{
					try
					{
						gClass.list_5.Clear();
						gClass.WriteToLog(Class439.smethod_0(-435374618));
						gClass.method_16();
						gClass.Status = ConnectionStatus.DISCONNECTED;
						if (gClass.mt5ConnectionType_0 == MT5ConnectionType.Terminal)
						{
							gClass.method_18();
						}
						if (gClass.mt5ConnectionType_0 == MT5ConnectionType.Direct)
						{
							try
							{
								gClass.mt5API_0.OnConnectProgress -= gClass.method_12;
								gClass.mt5API_0.OnOrderProgress -= gClass.method_11;
								gClass.mt5API_0.OnOrderUpdate -= gClass.method_10;
								gClass.mt5API_0.OnQuote -= gClass.method_13;
								gClass.mt5API_0.Disconnect();
								GC.Collect();
							}
							catch
							{
							}
						}
					}
					catch (Exception)
					{
					}
					if (gClass.gdelegate5_0 != null)
					{
						gClass.gdelegate5_0(gClass, gClass.Status);
					}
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

	private sealed class Class272
	{
		public Process process_0;

		internal bool method_0(ManagementObject managementObject_0)
		{
			if (((uint?)managementObject_0[Class439.smethod_0(-435286732)]).HasValue)
			{
				return ((uint?)managementObject_0[Class439.smethod_0(-435286732)]).Value == process_0.Id;
			}
			return false;
		}
	}

	private sealed class Class273
	{
		public long long_0;

		public double double_0;

		internal bool method_0(Order order_0)
		{
			if (order_0.Ticket == long_0)
			{
				return order_0.Lots == double_0;
			}
			return false;
		}
	}

	private sealed class Class274
	{
		public string string_0;

		internal bool method_0(string string_1)
		{
			return string_1.EndsWith(string_0);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct47 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public GClass31 gclass31_0;

		private void MoveNext()
		{
			int num = int_0;
			GClass31 gClass = gclass31_0;
			try
			{
				gClass.concurrentDictionary_0.Clear();
				gClass.concurrentDictionary_1.Clear();
				gClass.method_16();
				gClass.bool_1 = false;
				gClass.method_15();
				List<GClass47>.Enumerator enumerator = gClass.SymbolsList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						GClass47 current = enumerator.Current;
						current.double_4 = 0.0;
						current.double_5 = 0.0;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator).Dispose();
					}
				}
				try
				{
					gClass.WriteToLog(Class439.smethod_0(-435372648));
					gClass.Status = ConnectionStatus.CONNECTING;
					if (gClass.mt5ConnectionType_0 == MT5ConnectionType.Console)
					{
						gClass.method_17();
					}
					else if (gClass.mt5ConnectionType_0 == MT5ConnectionType.Terminal)
					{
						gClass.method_21();
					}
					else if (gClass.mt5ConnectionType_0 == MT5ConnectionType.Direct && gClass.method_8())
					{
					}
				}
				catch (Exception ex)
				{
					gClass.WriteToLog(Class439.smethod_0(-435286780) + ex.Message);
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

	[Serializable]
	private sealed class Class275
	{
		public static readonly Class275 class275_0 = new Class275();

		public static Func<ManagementObject, Class282> func_0;

		public static Func<ManagementObject, Class282> func_1;

		public static Predicate<GClass54> predicate_0;

		public static Predicate<GClass54> predicate_1;

		internal Class282 method_0(ManagementObject managementObject_0)
		{
			return new Class282
			{
				string_0 = Convert.ToString(managementObject_0[Class439.smethod_0(-435286749)])
			};
		}

		internal Class282 method_1(ManagementObject managementObject_0)
		{
			return new Class282
			{
				string_0 = Convert.ToString(managementObject_0[Class439.smethod_0(-435286749)])
			};
		}

		internal bool method_2(GClass54 gclass54_0)
		{
			return gclass54_0.sessionQualifier_0 == SessionQualifier.QUOTE;
		}

		internal bool method_3(GClass54 gclass54_0)
		{
			return gclass54_0.sessionQualifier_0 == SessionQualifier.TRADE;
		}
	}

	private sealed class Class276
	{
		public int int_0;

		public GClass31 gclass31_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			return fxorder_0.ClientOrderId == gclass31_0.list_5[int_0].ClientOrderId;
		}
	}

	private sealed class Class277
	{
		public string string_0;

		internal bool method_0(string string_1)
		{
			return string_1.EndsWith(string_0);
		}
	}

	private sealed class Class278
	{
		public int int_0;

		public OrderProgress orderProgress_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			return fxorder_0.ClientOrderId == int_0.ToString();
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			return fxorder_0.ClientOrderId == int_0.ToString();
		}

		internal bool method_2(FXOrder fxorder_0)
		{
			return fxorder_0.ClientOrderId == int_0.ToString();
		}

		internal bool method_3(Order order_0)
		{
			return order_0.Ticket == orderProgress_0.TradeRequest.OrderTicket;
		}

		internal bool method_4(FXOrder fxorder_0)
		{
			return fxorder_0.ClientOrderId == int_0.ToString();
		}

		internal bool method_5(Order order_0)
		{
			return order_0.Ticket == orderProgress_0.TradeRequest.OrderTicket;
		}
	}

	private sealed class Class279
	{
		public Process process_0;

		internal bool method_0(ManagementObject managementObject_0)
		{
			if (((uint?)managementObject_0[Class439.smethod_0(-435286732)]).HasValue)
			{
				return ((uint?)managementObject_0[Class439.smethod_0(-435286732)]).Value == process_0.Id;
			}
			return false;
		}
	}

	private sealed class Class280
	{
		public int int_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			return fxorder_0.ClientOrderId == int_0.ToString();
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			return fxorder_0.ClientOrderId == int_0.ToString();
		}
	}

	private sealed class Class281
	{
		public int int_0;

		internal int method_0(long long_0, int int_1)
		{
			return int_0;
		}
	}

	private sealed class Class282
	{
		public string string_0;

		public uint uint_0;
	}

	private TcpListener tcpListener_0;

	public int int_0 = 6001;

	private List<GClass54> list_0 = new List<GClass54>();

	public MT5ConnectionType mt5ConnectionType_0 = MT5ConnectionType.Direct;

	public MT5ExecutionType mt5ExecutionType_0;

	public bool bool_0;

	public FillType fillType_0;

	public List<int> list_1 = new List<int>();

	public List<int> list_2 = new List<int>();

	public string string_0 = Class439.smethod_0(-435286811);

	public bool bool_1;

	public string string_1 = string.Empty;

	public ulong ulong_0;

	public string string_2 = string.Empty;

	public string string_3 = string.Empty;

	public int int_1 = 443;

	public string string_4 = string.Empty;

	public double double_0;

	public double double_1;

	private string string_5 = string.Empty;

	private FXSymbolList fxsymbolList_0;

	private List<GClass36> list_3 = new List<GClass36>();

	private List<string> list_4;

	private ConnectionStatus connectionStatus_0;

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private DateTime dateTime_0 = DateTime.MinValue;

	private bool bool_2;

	private DateTime dateTime_1 = DateTime.MinValue;

	public MT5API mt5API_0;

	private System.Timers.Timer timer_0;

	private System.Timers.Timer timer_1;

	private ConcurrentDictionary<long, int> concurrentDictionary_0 = new ConcurrentDictionary<long, int>();

	private ConcurrentDictionary<long, OrderUpdate> concurrentDictionary_1 = new ConcurrentDictionary<long, OrderUpdate>();

	public List<FXOrder> list_5 = new List<FXOrder>();

	public List<FXOrder> list_6 = new List<FXOrder>();

	private double double_2 = -2147483648.0;

	public GClass92 gclass92_0 = new GClass92();

	private static int int_2 = 10;

	private int int_3;

	public string Host => string_3;

	public string SymbolsFilePath
	{
		[CompilerGenerated]
		get
		{
			return string_5;
		}
		[CompilerGenerated]
		set
		{
			string_5 = value;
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
			return list_3;
		}
		[CompilerGenerated]
		set
		{
			list_3 = value;
		}
	}

	public List<string> ConnectionLog
	{
		[CompilerGenerated]
		get
		{
			return list_4;
		}
		[CompilerGenerated]
		set
		{
			list_4 = value;
		}
	}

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
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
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

	public GClass31()
	{
		method_4();
	}

	public GClass31(ulong ulong_1, string string_6, string string_7, int int_4)
	{
		ulong_0 = ulong_1;
		string_2 = string_6;
		method_0(string_7);
		int_1 = int_4;
		method_4();
	}

	public void method_0(string string_6)
	{
		string_3 = string_6;
	}

	public DateTime method_1()
	{
		return dateTime_1;
	}

	public void method_2(DateTime dateTime_2)
	{
		dateTime_1 = dateTime_2;
	}

	public string method_3()
	{
		if (string_1 == string.Empty)
		{
			byte[] inArray = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(Host + int_1 + ulong_0 + int_0));
			string_1 = Class439.smethod_0(-435302851) + Convert.ToBase64String(inArray).GetHashCode();
		}
		return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435286797) + string_1;
	}

	public void method_4()
	{
		Status = ConnectionStatus.DISCONNECTED;
		SymbolsList = new FXSymbolList();
		ConnectionLog = new List<string>();
		method_7();
		if (File.Exists(SymbolsFilePath))
		{
			SymbolsList.LoadSymbolsListFromFile(SymbolsFilePath);
		}
	}

	public void method_5(object sender, ElapsedEventArgs e)
	{
		Connect();
	}

	public void WriteToLog(string message)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		int num = 0;
		while (num < 3)
		{
			try
			{
				ConnectionLog.Insert(0, text + Class439.smethod_0(-435406247) + message);
				break;
			}
			catch (Exception)
			{
				Thread.Sleep(1);
				num++;
			}
		}
	}

	private void method_6(List<string> list_7, string string_6)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		int num = 0;
		while (num < 3)
		{
			try
			{
				list_7.Insert(0, text + Class439.smethod_0(-435406247) + string_6);
				break;
			}
			catch (Exception)
			{
				Thread.Sleep(1);
				num++;
			}
		}
	}

	public void SaveToRegistry(string AppKey)
	{
		try
		{
			RegistryKey currentUser = Registry.CurrentUser;
			RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
			registryKey.SetValue(Class439.smethod_0(-435275297), ulong_0);
			// DPAPI-encrypted for this Windows user (as TradeLocker / DXtrade): the registry and its .reg backups no longer hold it in plain text.
			string protectedPassword = TradeLockerConnector.Protect(string_2);
			if (protectedPassword != null)
			{
				registryKey.SetValue(Class439.smethod_0(-435388141), protectedPassword);
			}
			registryKey.SetValue(Class439.smethod_0(-435306291), Host);
			registryKey.SetValue(Class439.smethod_0(-435305829), int_1);
			registryKey.SetValue(Class439.smethod_0(-435288075), string_4);
			registryKey.SetValue(Class439.smethod_0(-435412819), SymbolsFilePath);
			registryKey.SetValue(Class439.smethod_0(-435304962), int_0);
			registryKey.SetValue(Class439.smethod_0(-435305977), mt5ConnectionType_0);
			registryKey.SetValue(Class439.smethod_0(-435286847), mt5ExecutionType_0);
			registryKey.SetValue(Class439.smethod_0(-435304984), fillType_0);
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
			try
			{
				currentUser.DeleteSubKeyTree(AppKey + Class439.smethod_0(-435280857));
			}
			catch (Exception)
			{
			}
			foreach (GClass36 indices in indicesList)
			{
				indices.method_2(AppKey + Class439.smethod_0(-435280842) + indices.string_0);
			}
			try
			{
				gclass92_0.method_0(AppKey + Class439.smethod_0(-435288406));
			}
			catch (Exception)
			{
			}
		}
		catch (Exception)
		{
		}
	}

	public void LoadFromRegistry(string AppKey)
	{
		try
		{
			RegistryKey currentUser = Registry.CurrentUser;
			RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
			ulong_0 = ulong.Parse(registryKey.GetValue(Class439.smethod_0(-435275297), Class439.smethod_0(-435408758)).ToString());
			string_2 = TradeLockerConnector.Unprotect(registryKey.GetValue(Class439.smethod_0(-435388141), string.Empty).ToString());
			method_0(registryKey.GetValue(Class439.smethod_0(-435306291), string.Empty).ToString());
			int_1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435305829), Class439.smethod_0(-435408758)).ToString());
			string_4 = registryKey.GetValue(Class439.smethod_0(-435288075), string.Empty).ToString();
			SymbolsFilePath = registryKey.GetValue(Class439.smethod_0(-435412819), string.Empty).ToString();
			int_0 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435304962), Class439.smethod_0(-435408758)).ToString());
			mt5ConnectionType_0 = (MT5ConnectionType)Enum.Parse(typeof(MT5ConnectionType), registryKey.GetValue(Class439.smethod_0(-435305977), Class439.smethod_0(-435302880)).ToString());
			if (mt5ConnectionType_0 == MT5ConnectionType.Console)
			{
				mt5ConnectionType_0 = MT5ConnectionType.Direct;
			}
			fillType_0 = (FillType)Enum.Parse(typeof(FillType), registryKey.GetValue(Class439.smethod_0(-435304984), Class439.smethod_0(-435410784)).ToString());
			mt5ExecutionType_0 = (MT5ExecutionType)Enum.Parse(typeof(MT5ExecutionType), registryKey.GetValue(Class439.smethod_0(-435286847), Class439.smethod_0(-435419863)).ToString());
			RegistryKey registryKey2 = currentUser.OpenSubKey(AppKey + Class439.smethod_0(-435412809));
			if (registryKey2 == null)
			{
				return;
			}
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Length; i++)
			{
				GClass47 gClass = new GClass47();
				gClass.method_9(AppKey + Class439.smethod_0(-435412880) + subKeyNames[i]);
				SymbolsList.Add(gClass);
			}
			gclass92_0.method_2(AppKey + Class439.smethod_0(-435288406));
			RegistryKey registryKey3 = currentUser.OpenSubKey(AppKey + Class439.smethod_0(-435280857));
			if (registryKey3 != null)
			{
				string[] subKeyNames2 = registryKey3.GetSubKeyNames();
				for (int j = 0; j < subKeyNames2.Length; j++)
				{
					GClass36 gClass2 = new GClass36();
					gClass2.method_3(AppKey + Class439.smethod_0(-435280842) + subKeyNames2[j]);
					indicesList.Add(gClass2);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_7()
	{
		timer_0 = new System.Timers.Timer(20000.0);
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.AutoReset = true;
		timer_0.Enabled = false;
		timer_1 = new System.Timers.Timer(1000.0);
		timer_1.AutoReset = true;
		timer_1.Elapsed += timer_1_Elapsed;
		timer_1.Enabled = false;
	}

	private void timer_1_Elapsed(object sender, ElapsedEventArgs e)
	{
		int num = 10;
		int num2 = 10;
		try
		{
			if (list_5.Count == 0 || mt5API_0 == null || !mt5API_0.Connected)
			{
				return;
			}
			Order[] openedOrders = mt5API_0.GetOpenedOrders();
			for (int i = 0; i < openedOrders.Length; i++)
			{
				Class276 @class = new Class276();
				@class.gclass31_0 = this;
				@class.int_0 = 0;
				while (@class.int_0 < list_5.Count)
				{
					if (Math.Abs((list_5[@class.int_0].CreationDate.AddSeconds(double_2) - openedOrders[i].OpenTime).TotalSeconds) <= (double)num && (DateTime.Now - list_5[@class.int_0].CreationDate).TotalSeconds >= (double)num2 && list_5[@class.int_0].Symbol == openedOrders[i].Symbol && list_5[@class.int_0].Volume == openedOrders[i].Lots && list_5[@class.int_0].Side == ((openedOrders[i].OrderType == OrderType.Sell) ? ordSide.SELL : ordSide.BUY))
					{
						FXOrder fXOrder = new FXOrder();
						fXOrder.ClientOrderId = list_5[@class.int_0].ClientOrderId;
						fXOrder.CreationDate = DateTime.Now;
						try
						{
							list_5.RemoveAll(@class.method_0);
						}
						catch
						{
						}
						fXOrder.ExchangeOrderId = openedOrders[i].Ticket.ToString();
						fXOrder.Symbol = openedOrders[i].Symbol;
						if (openedOrders[i].OrderType == OrderType.Sell)
						{
							fXOrder.Side = ordSide.SELL;
						}
						else
						{
							fXOrder.Side = ordSide.BUY;
						}
						fXOrder.FillPrice = openedOrders[i].OpenPrice;
						fXOrder.Status = ordStatus.FILLED;
						fXOrder.Volume = openedOrders[i].Lots;
						fXOrder.FilledQty = openedOrders[i].Lots;
						fXOrder.Comission = openedOrders[i].Commission;
						fXOrder.Comment = openedOrders[i].Comment;
						fXOrder.RealStopLoss = openedOrders[i].StopLoss;
						fXOrder.RealTakeProfit = openedOrders[i].TakeProfit;
						method_6(ConnectionLog, Class439.smethod_0(-435386702) + fXOrder.ToString() + Class439.smethod_0(-435289082));
						fXOrder.Volume = openedOrders[i].Lots;
						gdelegate7_0?.Invoke(this, fXOrder);
					}
					@class.int_0++;
				}
			}
		}
		catch
		{
		}
	}

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		int_3++;
		if (int_3 >= int_2)
		{
			WriteToLog(Class439.smethod_0(-435286827) + int_2 + Class439.smethod_0(-435286875));
			int_3 = 0;
			Status = ConnectionStatus.DISCONNECTED;
			timer_0.Enabled = false;
		}
		else if (method_8())
		{
			timer_0.Enabled = false;
			int_3 = 0;
		}
	}

	private bool method_8()
	{
		list_1 = new List<int>();
		list_2 = new List<int>();
		List<string> list = new List<string>();
		list.Add(Host + Class439.smethod_0(-435406277) + int_1);
		if (gclass92_0.enabled)
		{
			gclass92_0.method_3();
		}
		if (string_4 != string.Empty)
		{
			try
			{
				Server[] array = MT5API.LoadServersDat(string_4);
				for (int num = array.Count() - 1; num >= 0; num--)
				{
					for (int num2 = array[num].Accesses.Count() - 1; num2 >= 0; num2--)
					{
						for (int num3 = array[num].Accesses[num2].Addresses.Count() - 1; num3 >= 0; num3--)
						{
							list.Add(array[num].Accesses[num2].Addresses[num3].Address);
						}
					}
				}
			}
			catch (Exception ex)
			{
				WriteToLog(Class439.smethod_0(-435286884) + ex.Message);
			}
		}
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			string[] array2 = list[i].Split(':');
			string host = array2[0];
			int port = 443;
			if (array2.Length > 1)
			{
				port = int.Parse(array2[1]);
			}
			WriteToLog(Class439.smethod_0(-435286962) + list[i]);
			try
			{
				mt5API_0 = new MT5API(ulong_0, string_2, host, port);
			}
			catch (Exception ex2)
			{
				WriteToLog(Class439.smethod_0(-435286998) + ex2.Message);
				Status = ConnectionStatus.BROKEN;
				return false;
			}
			mt5API_0.OnConnectProgress += method_12;
			mt5API_0.OnOrderProgress += method_11;
			mt5API_0.OnOrderUpdate += method_10;
			mt5API_0.OnQuote += method_13;
			mt5API_0.ExecutionTimeout = 900000;
			mt5API_0.LoginIdPath = Class439.smethod_0(-435287036);
			mt5API_0.ConnectTimeout = 30000;
			try
			{
				GClass8.smethod_1();
				mt5API_0.Connect();
				flag = true;
				int_3 = 0;
			}
			catch (Exception ex3)
			{
				WriteToLog(Class439.smethod_0(-435286043) + list[i] + Class439.smethod_0(-435386754) + ex3.Message);
				continue;
			}
			break;
		}
		if (!flag)
		{
			Status = ConnectionStatus.BROKEN;
			if (gdelegate5_0 != null)
			{
				gdelegate5_0(this, Status);
			}
			return false;
		}
		bool_0 = true;
		WriteToLog(Class439.smethod_0(-435286076) + mt5API_0.Account.Balance + Class439.smethod_0(-435286108) + bool_0);
		timer_1.Enabled = true;
		double_2 = -2147483648.0;
		return true;
	}

	private bool method_9(long long_0, double double_3)
	{
		Class273 @class = new Class273();
		@class.long_0 = long_0;
		@class.double_0 = double_3;
		try
		{
			return mt5API_0.GetOpenedOrders().ToList().Exists(@class.method_0);
		}
		catch
		{
			return false;
		}
	}

	private void method_10(MT5API mt5API_1, OrderUpdate orderUpdate_0)
	{
		Class280 @class = new Class280();
		if (mt5API_1 != mt5API_0)
		{
			return;
		}
		WriteToLog(Class439.smethod_0(-435286091) + orderUpdate_0.Order.RequestId + Class439.smethod_0(-435286120) + orderUpdate_0.Order.Ticket + Class439.smethod_0(-435286173) + orderUpdate_0.Type.ToString() + Class439.smethod_0(-435286198) + orderUpdate_0.Order.Lots.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435286177) + orderUpdate_0.Order.CloseVolume.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435286239) + orderUpdate_0.Order.CloseLots.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435286219) + orderUpdate_0.Order.OpenPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435286247) + orderUpdate_0.Order.ClosePrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435286302) + orderUpdate_0.Order.ProfitRate.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435286281) + orderUpdate_0.Order.CloseTime.ToString());
		if (orderUpdate_0.Order.RequestId != 0 && !list_2.Contains(orderUpdate_0.Order.RequestId))
		{
			return;
		}
		if (orderUpdate_0.Type != UpdateType.MarketModify && orderUpdate_0.Type != UpdateType.PendingModify)
		{
			if (orderUpdate_0.Order.Ticket != 0L && orderUpdate_0.Order.RequestId != 0 && !concurrentDictionary_0.ContainsKey(orderUpdate_0.Order.Ticket) && !concurrentDictionary_0.TryAdd(orderUpdate_0.Order.Ticket, orderUpdate_0.Order.RequestId))
			{
				WriteToLog(Class439.smethod_0(-435286309) + orderUpdate_0.Order.RequestId + Class439.smethod_0(-435286364) + orderUpdate_0.Order.Ticket);
			}
			@class.int_0 = orderUpdate_0.Order.RequestId;
			if (@class.int_0 == 0)
			{
				if (orderUpdate_0.Order.Ticket == 0L)
				{
					return;
				}
				if (!concurrentDictionary_0.ContainsKey(orderUpdate_0.Order.Ticket))
				{
					if (orderUpdate_0.Type == UpdateType.MarketOpen || orderUpdate_0.Type == UpdateType.MarketClose || orderUpdate_0.Type == UpdateType.PartialClose)
					{
						concurrentDictionary_1.TryAdd(orderUpdate_0.Order.Ticket, orderUpdate_0);
					}
					return;
				}
				@class.int_0 = concurrentDictionary_0[orderUpdate_0.Order.Ticket];
			}
			if (concurrentDictionary_0.ContainsKey(orderUpdate_0.Order.Ticket) && concurrentDictionary_0[orderUpdate_0.Order.Ticket] > @class.int_0)
			{
				@class.int_0 = concurrentDictionary_0[orderUpdate_0.Order.Ticket];
				WriteToLog(Class439.smethod_0(-435286389) + orderUpdate_0.Order.RequestId + Class439.smethod_0(-435286377) + @class.int_0);
			}
			if ((mt5ExecutionType_0 == MT5ExecutionType.Market && orderUpdate_0.Type != UpdateType.MarketOpen && orderUpdate_0.Type != UpdateType.MarketClose && orderUpdate_0.Type != UpdateType.PartialClose) || (mt5ExecutionType_0 == MT5ExecutionType.Instant && orderUpdate_0.Type != UpdateType.MarketOpen && orderUpdate_0.Type != UpdateType.MarketClose && orderUpdate_0.Type != UpdateType.Filled) || (orderUpdate_0.Order.OpenPrice == 0.0 && orderUpdate_0.Order.ClosePrice == 0.0))
			{
				return;
			}
			try
			{
				ProcessingOrder = false;
				FXOrder fXOrder = new FXOrder();
				fXOrder.CreationDate = DateTime.Now;
				fXOrder.ClientOrderId = @class.int_0.ToString();
				if (orderUpdate_0.OrderInternal != null)
				{
					fXOrder.ExchangeOrderId = orderUpdate_0.OrderInternal.TicketNumber.ToString();
				}
				if (orderUpdate_0.OrderInternal == null && orderUpdate_0.Order != null && orderUpdate_0.Order.Ticket != 0L)
				{
					fXOrder.ExchangeOrderId = orderUpdate_0.Order.Ticket.ToString();
				}
				if (orderUpdate_0.Order.OrderType == OrderType.Sell)
				{
					fXOrder.Side = ordSide.SELL;
				}
				else
				{
					fXOrder.Side = ordSide.BUY;
				}
				fXOrder.Symbol = orderUpdate_0.Order.Symbol;
				fXOrder.Volume = orderUpdate_0.Order.Lots;
				fXOrder.FilledQty = orderUpdate_0.Order.Lots;
				if (orderUpdate_0.Deal != null)
				{
					fXOrder.Profit = orderUpdate_0.Deal.Profit;
				}
				else
				{
					fXOrder.Profit = orderUpdate_0.Order.Profit;
				}
				fXOrder.Comission = orderUpdate_0.Order.Commission;
				if (fXOrder.Volume == 0.0)
				{
					fXOrder.Volume = orderUpdate_0.Order.CloseLots;
					fXOrder.FilledQty = orderUpdate_0.Order.CloseLots;
				}
				if (fXOrder.Volume == 0.0 && orderUpdate_0.OrderInternal != null)
				{
					fXOrder.Volume = orderUpdate_0.OrderInternal.Lots;
					fXOrder.FilledQty = orderUpdate_0.OrderInternal.Lots;
				}
				if (fXOrder.Volume == 0.0)
				{
					WriteToLog(Class439.smethod_0(-435286402) + orderUpdate_0.Order.ToString());
				}
				if (orderUpdate_0.Order.CloseTime == DateTime.MinValue)
				{
					fXOrder.FillPrice = orderUpdate_0.Order.OpenPrice;
				}
				else
				{
					fXOrder.Volume = orderUpdate_0.Order.CloseLots;
					fXOrder.FilledQty = orderUpdate_0.Order.CloseLots;
					fXOrder.FillPrice = orderUpdate_0.Order.ClosePrice;
					fXOrder.Side = ((orderUpdate_0.Order.OrderType != OrderType.Sell) ? ordSide.SELL : ordSide.BUY);
				}
				fXOrder.Magic = (int)orderUpdate_0.Order.ExpertId;
				fXOrder.Comment = orderUpdate_0.Order.Comment;
				fXOrder.Status = ordStatus.FILLED;
				FXOrder fXOrder2 = list_5.FirstOrDefault(@class.method_0);
				bool flag = false;
				if (fXOrder2 != null && fXOrder.Volume < fXOrder2.Volume && (orderUpdate_0.Order.CloseTime == DateTime.MinValue || orderUpdate_0.Type == UpdateType.PartialClose))
				{
					fXOrder2.FilledQty += fXOrder.Volume;
					if (fXOrder2.FilledQty < fXOrder2.Volume)
					{
						fXOrder.Status = ordStatus.PARTIALY_FILLED;
					}
					if (orderUpdate_0.Type == UpdateType.MarketOpen && method_9(orderUpdate_0.Order.Ticket, fXOrder2.Volume))
					{
						fXOrder.Status = ordStatus.FILLED;
						fXOrder.Volume = fXOrder2.Volume;
						fXOrder.FilledQty = fXOrder2.Volume;
						WriteToLog(Class439.smethod_0(-435286459) + orderUpdate_0.Order.Ticket + Class439.smethod_0(-435286467));
						flag = true;
					}
				}
				else
				{
					if ((orderUpdate_0.Type == UpdateType.MarketClose || orderUpdate_0.Type == UpdateType.PartialClose) && fXOrder2 != null && fXOrder.Volume != fXOrder2.Volume)
					{
						fXOrder.Volume = fXOrder2.Volume;
						fXOrder.FilledQty = fXOrder2.Volume;
					}
					if (orderUpdate_0.Type == UpdateType.MarketOpen && fXOrder2 != null && fXOrder.Volume < fXOrder2.Volume)
					{
						fXOrder.Volume = fXOrder2.Volume;
					}
					flag = true;
				}
				if (fXOrder2 != null && fXOrder.Volume < fXOrder2.Volume && fXOrder2.FilledQty >= fXOrder2.Volume - 0.01)
				{
					fXOrder.Status = ordStatus.FILLED;
					fXOrder.Volume = fXOrder2.Volume;
					fXOrder.FilledQty = fXOrder2.Volume;
					WriteToLog(Class439.smethod_0(-435386702) + orderUpdate_0.Order.Ticket + string.Format(Class439.smethod_0(-435286503), fXOrder.Volume));
					flag = true;
				}
				if (flag)
				{
					try
					{
						list_5.RemoveAll(@class.method_1);
					}
					catch
					{
					}
					lock (list_1)
					{
						if (list_1.Contains(@class.int_0))
						{
							return;
						}
						list_1.Add(@class.int_0);
					}
					if (concurrentDictionary_0.ContainsKey(orderUpdate_0.Order.Ticket) && !concurrentDictionary_0.TryRemove(orderUpdate_0.Order.Ticket, out var _))
					{
						WriteToLog(Class439.smethod_0(-435260937) + orderUpdate_0.Order.Ticket);
					}
				}
				gdelegate7_0?.Invoke(this, fXOrder);
				return;
			}
			catch (Exception ex)
			{
				WriteToLog(Class439.smethod_0(-435260970) + ex.Message);
				return;
			}
		}
		if (orderUpdate_0.Order.StopLoss != 0.0 || orderUpdate_0.Order.TakeProfit != 0.0)
		{
			FXOrder fXOrder3 = new FXOrder();
			fXOrder3.CreationDate = DateTime.Now;
			fXOrder3.ClientOrderId = orderUpdate_0.Order.RequestId.ToString();
			if (orderUpdate_0.OrderInternal != null)
			{
				fXOrder3.ExchangeOrderId = orderUpdate_0.OrderInternal.TicketNumber.ToString();
			}
			if (orderUpdate_0.OrderInternal == null && orderUpdate_0.Order != null && orderUpdate_0.Order.Ticket != 0L)
			{
				fXOrder3.ExchangeOrderId = orderUpdate_0.Order.Ticket.ToString();
			}
			if (orderUpdate_0.Order.OrderType == OrderType.Sell)
			{
				fXOrder3.Side = ordSide.SELL;
			}
			else
			{
				fXOrder3.Side = ordSide.BUY;
			}
			fXOrder3.Symbol = orderUpdate_0.Order.Symbol;
			fXOrder3.Volume = orderUpdate_0.Order.Lots;
			fXOrder3.FilledQty = orderUpdate_0.Order.Lots;
			if (fXOrder3.Volume == 0.0)
			{
				fXOrder3.Volume = orderUpdate_0.Order.CloseLots;
				fXOrder3.FilledQty = orderUpdate_0.Order.CloseLots;
			}
			if (fXOrder3.Volume == 0.0 && orderUpdate_0.OrderInternal != null)
			{
				fXOrder3.Volume = orderUpdate_0.OrderInternal.Lots;
				fXOrder3.FilledQty = orderUpdate_0.OrderInternal.Lots;
			}
			if (orderUpdate_0.Order.CloseTime == DateTime.MinValue)
			{
				fXOrder3.FillPrice = orderUpdate_0.Order.OpenPrice;
			}
			else
			{
				fXOrder3.Volume = orderUpdate_0.Order.CloseLots;
				fXOrder3.FilledQty = orderUpdate_0.Order.CloseLots;
				fXOrder3.FillPrice = orderUpdate_0.Order.ClosePrice;
				fXOrder3.Side = ((orderUpdate_0.Order.OrderType != OrderType.Sell) ? ordSide.SELL : ordSide.BUY);
			}
			fXOrder3.Magic = (int)orderUpdate_0.Order.ExpertId;
			fXOrder3.Comment = orderUpdate_0.Order.Comment;
			fXOrder3.Status = ordStatus.MODIFIED;
			fXOrder3.RealStopLoss = orderUpdate_0.Order.StopLoss;
			fXOrder3.RealTakeProfit = orderUpdate_0.Order.TakeProfit;
			gdelegate7_0?.Invoke(this, fXOrder3);
		}
	}

	// Server time minus PC time in seconds (int.MinValue until the first quote); used by the One Leg order watchdog.
	public double ServerTimeShift => double_2;

	// Trade results that end a request without execution. The list above this one named only some of them.
	private static readonly string[] FinalFailureParts = new string[]
	{
		"MARKET_CLOSED", "TRADE_DISABLED", "AUTOTRADE_DISABLE", "OFF_QUOTES", "PRICE_CHANGED", "INVALID", "TIMEOUT",
		"LIMIT_REACHED", "PROHIBITED", "FIFO", "BUSY", "TOO_MANY", "TOO_FREQUENT", "NOT_MONEY", "NO_MONEY", "LOCKED",
		"DENIED", "NOT_EXISTS", "REJECT", "CANCEL", "ONLY", "ERROR", "UNSUPPORTED", "NO_CONNECT", "NO_PRICES", "REQUOTE"
	};

	private static bool IsFinalFailure(string status)
	{
		foreach (string part in FinalFailureParts)
		{
			if (status.Contains(part))
			{
				return true;
			}
		}
		return false;
	}

	private void method_11(MT5API mt5API_1, OrderProgress orderProgress_0)
	{
		Class278 @class = new Class278();
		@class.orderProgress_0 = orderProgress_0;
		if (@class.orderProgress_0.TradeResult == null)
		{
			return;
		}
		WriteToLog(Class439.smethod_0(-435286091) + @class.orderProgress_0.TradeRequest.RequestId + Class439.smethod_0(-435261045) + @class.orderProgress_0.TradeResult.Status.ToString() + Class439.smethod_0(-435261038) + @class.orderProgress_0.TradeResult.TicketNumber + Class439.smethod_0(-435261086) + @class.orderProgress_0.TradeRequest.Lots + Class439.smethod_0(-435261070) + @class.orderProgress_0.TradeResult.OpenPrice);
		if (@class.orderProgress_0.TradeRequest.RequestId != 0 && !list_2.Contains(@class.orderProgress_0.TradeRequest.RequestId))
		{
			return;
		}
		if (@class.orderProgress_0.TradeRequest.RequestId != 0 && @class.orderProgress_0.TradeResult.TicketNumber != 0L && !concurrentDictionary_0.ContainsKey(@class.orderProgress_0.TradeResult.TicketNumber) && !concurrentDictionary_0.TryAdd(@class.orderProgress_0.TradeResult.TicketNumber, @class.orderProgress_0.TradeRequest.RequestId))
		{
			WriteToLog(Class439.smethod_0(-435286309) + @class.orderProgress_0.TradeRequest.RequestId + Class439.smethod_0(-435286364) + @class.orderProgress_0.TradeResult.TicketNumber);
		}
		@class.int_0 = @class.orderProgress_0.TradeRequest.RequestId;
		if (@class.int_0 == 0)
		{
			if (@class.orderProgress_0.TradeResult.TicketNumber == 0L)
			{
				return;
			}
			try
			{
				if (concurrentDictionary_0.ContainsKey(@class.orderProgress_0.TradeResult.TicketNumber))
				{
					@class.int_0 = concurrentDictionary_0[@class.orderProgress_0.TradeResult.TicketNumber];
				}
			}
			catch (Exception)
			{
			}
		}
		if (!IsFinalFailure(@class.orderProgress_0.TradeResult.Status.ToString()) && @class.orderProgress_0.TradeResult.Status != Msg.REQUEST_CANCELLED && @class.orderProgress_0.TradeResult.Status != Msg.REQUEST_REJECTED && @class.orderProgress_0.TradeResult.Status != Msg.REQUEST_REJECTED_TO_ABSENCE_CONNECT && @class.orderProgress_0.TradeResult.Status != Msg.REQUEST_TIMEOUT && @class.orderProgress_0.TradeResult.Status != Msg.UNSUPPORTED_FILLING_MODE && @class.orderProgress_0.TradeResult.Status != Msg.POSITION_NOT_EXISTS && @class.orderProgress_0.TradeResult.Status != Msg.POSITION_LIMIT_REACHED && @class.orderProgress_0.TradeResult.Status != Msg.NO_MONEY && @class.orderProgress_0.TradeResult.Status != Msg.NO_PRICES && @class.orderProgress_0.TradeResult.Status != Msg.NO_CONNECTION && @class.orderProgress_0.TradeResult.Status != Msg.REQUOTE && !@class.orderProgress_0.TradeResult.Status.ToString().Contains(Class439.smethod_0(-435261114)) && !@class.orderProgress_0.TradeResult.Status.ToString().Contains(Class439.smethod_0(-435261100)) && !@class.orderProgress_0.TradeResult.Status.ToString().Contains(Class439.smethod_0(-435261146)) && !@class.orderProgress_0.TradeResult.Status.ToString().Contains(Class439.smethod_0(-435261123)))
		{
			if (@class.orderProgress_0.TradeResult.Status == Msg.REQUEST_EXECUTED && @class.orderProgress_0.TradeResult.OpenPrice > 0.0)
			{
				FXOrder fXOrder = list_5.FirstOrDefault(@class.method_1);
				lock (list_1)
				{
					if (list_1.Contains(@class.int_0))
					{
						return;
					}
					list_1.Add(@class.int_0);
				}
				try
				{
					list_5.RemoveAll(@class.method_2);
				}
				catch
				{
				}
				ProcessingOrder = false;
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.CreationDate = DateTime.Now;
				fXOrder2.ClientOrderId = @class.int_0.ToString();
				fXOrder2.ExchangeOrderId = @class.orderProgress_0.TradeResult.TicketNumber.ToString();
				if (fXOrder != null)
				{
					fXOrder2.Side = fXOrder.Side;
				}
				else if (@class.orderProgress_0.TradeRequest.OrderType == OrderType.Sell)
				{
					fXOrder2.Side = ordSide.SELL;
				}
				else
				{
					fXOrder2.Side = ordSide.BUY;
				}
				if (@class.orderProgress_0.TradeResult.TicketNumber != @class.orderProgress_0.TradeRequest.OrderTicket)
				{
					fXOrder2.Side = ((fXOrder2.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
				}
				fXOrder2.Symbol = @class.orderProgress_0.TradeRequest.Currency;
				fXOrder2.Volume = @class.orderProgress_0.TradeRequest.Lots;
				fXOrder2.FilledQty = @class.orderProgress_0.TradeRequest.Lots;
				fXOrder2.FillPrice = @class.orderProgress_0.TradeResult.OpenPrice;
				fXOrder2.Magic = (int)@class.orderProgress_0.TradeRequest.ExpertId;
				fXOrder2.Comment = @class.orderProgress_0.TradeRequest.Comment;
				if (@class.orderProgress_0.TradeResult.OpenPrice == 0.0)
				{
					Order order = mt5API_0.GetOpenedOrders().FirstOrDefault(@class.method_3);
					if (order != null)
					{
						fXOrder2.FillPrice = order.OpenPrice;
					}
				}
				fXOrder2.Status = ordStatus.FILLED;
				if (concurrentDictionary_0.ContainsKey(@class.orderProgress_0.TradeRequest.OrderTicket) && !concurrentDictionary_0.TryRemove(@class.orderProgress_0.TradeRequest.OrderTicket, out var _))
				{
					WriteToLog(Class439.smethod_0(-435260937) + @class.orderProgress_0.TradeRequest.OrderTicket);
				}
				gdelegate7_0?.Invoke(this, fXOrder2);
			}
			else if (@class.orderProgress_0.TradeResult.Status == Msg.REQUEST_EXECUTED && @class.orderProgress_0.TradeResult.OpenPrice == 0.0 && @class.orderProgress_0.TradeResult.TicketNumber > 0L)
			{
				FXOrder fXOrder3 = list_5.FirstOrDefault(@class.method_4);
				if (fXOrder3 != null)
				{
					fXOrder3.FilledQty = @class.orderProgress_0.TradeRequest.Lots;
				}
				if (concurrentDictionary_1.ContainsKey(@class.orderProgress_0.TradeResult.TicketNumber))
				{
					WriteToLog(string.Format(Class439.smethod_0(-435261175), @class.orderProgress_0.TradeResult.TicketNumber));
					OrderUpdate value2 = concurrentDictionary_1[@class.orderProgress_0.TradeResult.TicketNumber];
					value2.Order.RequestId = @class.int_0;
					method_10(mt5API_0, value2);
					concurrentDictionary_1.TryRemove(@class.orderProgress_0.TradeResult.TicketNumber, out value2);
				}
			}
			return;
		}
		try
		{
			list_5.RemoveAll(@class.method_0);
		}
		catch
		{
		}
		lock (list_1)
		{
			if (list_1.Contains(@class.int_0))
			{
				return;
			}
			list_1.Add(@class.int_0);
		}
		ProcessingOrder = false;
		FXOrder fXOrder4 = new FXOrder();
		fXOrder4.CreationDate = DateTime.Now;
		fXOrder4.ClientOrderId = @class.int_0.ToString();
		if (@class.orderProgress_0.TradeRequest.OrderType == OrderType.Sell)
		{
			fXOrder4.Side = ordSide.SELL;
		}
		else
		{
			fXOrder4.Side = ordSide.BUY;
		}
		fXOrder4.Symbol = @class.orderProgress_0.TradeRequest.Currency;
		fXOrder4.Volume = @class.orderProgress_0.TradeRequest.Lots;
		fXOrder4.Comment = @class.orderProgress_0.TradeResult.Status.ToString();
		fXOrder4.Status = ordStatus.REJECTED;
		gdelegate7_0?.Invoke(this, fXOrder4);
	}

	private void method_12(MT5API mt5API_1, ConnectEventArgs connectEventArgs_0)
	{
		string text = Class439.smethod_0(-435261198) + connectEventArgs_0.Progress;
		if (connectEventArgs_0.Exception != null)
		{
			text = text + Class439.smethod_0(-435261218) + connectEventArgs_0.Exception.Message;
		}
		WriteToLog(text);
		if (connectEventArgs_0.Progress.ToString() == Class439.smethod_0(-435261267))
		{
			list_5.Clear();
			if (Status != ConnectionStatus.DISCONNECTED)
			{
				timer_0.Enabled = true;
				timer_1.Enabled = false;
				Status = ConnectionStatus.BROKEN;
				if (gdelegate5_0 != null)
				{
					gdelegate5_0(this, Status);
				}
			}
		}
		if (!(connectEventArgs_0.Progress.ToString() == Class439.smethod_0(-435372692)))
		{
			return;
		}
		if (mt5API_0 == null)
		{
			GC.Collect();
			return;
		}
		method_2(DateTime.Now);
		Status = ConnectionStatus.CONNECTED;
		try
		{
			for (int i = 0; i < SymbolsList.Count; i++)
			{
				WriteToLog(Class439.smethod_0(-435378575) + SymbolsList[i].Name + Class439.smethod_0(-435378597));
				if (mt5API_0.Symbols.Exist(SymbolsList[i].Name) && !mt5API_0.IsSubscribed(SymbolsList[i].Name))
				{
					mt5API_0.Subscribe(SymbolsList[i].Name);
				}
			}
		}
		catch (Exception ex)
		{
			WriteToLog(Class439.smethod_0(-435261262) + ex.Message);
			Disconnect();
		}
		if (gdelegate5_0 != null)
		{
			gdelegate5_0(this, Status);
		}
	}

	private void method_13(MT5API mt5API_1, Quote quote_0)
	{
		if (mt5API_0 != null)
		{
			try
			{
				double_1 = mt5API_0.AccountEquity + mt5API_0.Account.Credit;
				double_0 = mt5API_0.Account.Balance + mt5API_0.Account.Credit;
				if (this.double_2 == -2147483648.0)
				{
					this.double_2 = (mt5API_0.LastQuoteTime - DateTime.Now).TotalSeconds;
				}
			}
			catch
			{
			}
		}
		foreach (GClass47 symbols in SymbolsList)
		{
			if (quote_0.Symbol == symbols.Name)
			{
				double double_ = symbols.double_4;
				double double_2 = symbols.double_5;
				symbols.double_4 = quote_0.Bid;
				symbols.double_5 = quote_0.Ask;
				symbols.dateTime_1 = DateTime.Now;
				symbols.dateTime_0 = DateTime.Now;
				double num = Math.Pow(10.0, -symbols.NumDigits - 1);
				if (!(Math.Abs(symbols.double_4 - double_) > num) && !(Math.Abs(symbols.double_5 - double_2) > num))
				{
					break;
				}
				gdelegate2_0?.Invoke(this, symbols);
			}
		}
	}

	public double method_14(double double_3, string string_6)
	{
		double num = double_3;
		try
		{
			SymGroup group = mt5API_0.Symbols.GetGroup(string_6);
			double num2 = group.LotsStep;
			double num3 = group.MinLots;
			double num4 = group.MaxLots;
			if (Math.Abs(num2) > 0.001)
			{
				num = Math.Round(Math.Round(num / num2) * num2, 2);
			}
			if (num < num3)
			{
				num = num3;
			}
			if (num > num4)
			{
				num = num4;
			}
		}
		catch
		{
		}
		return num;
	}

	// Lot rules of a symbol as the broker publishes them; false when they are not available
	// (max = 0 when there is no upper limit). Unlike method_14 this changes nothing.
	public bool LotRules(string symbol, out double step, out double min, out double max)
	{
		step = 0.01;
		min = 0.0;
		max = 0.0;
		try
		{
			SymGroup group = mt5API_0.Symbols.GetGroup(symbol);
			if (group == null)
			{
				return false;
			}
			step = group.LotsStep;
			min = group.MinLots;
			max = group.MaxLots;
			return true;
		}
		catch
		{
			return false;
		}
	}

	public async Task Connect()
	{
		concurrentDictionary_0.Clear();
		concurrentDictionary_1.Clear();
		method_16();
		bool_1 = false;
		method_15();
		foreach (GClass47 symbols in SymbolsList)
		{
			symbols.double_4 = 0.0;
			symbols.double_5 = 0.0;
		}
		try
		{
			WriteToLog(Class439.smethod_0(-435372648));
			Status = ConnectionStatus.CONNECTING;
			if (mt5ConnectionType_0 == MT5ConnectionType.Console)
			{
				method_17();
			}
			else if (mt5ConnectionType_0 == MT5ConnectionType.Terminal)
			{
				method_21();
			}
			else if (mt5ConnectionType_0 == MT5ConnectionType.Direct && method_8())
			{
			}
		}
		catch (Exception ex)
		{
			WriteToLog(Class439.smethod_0(-435286780) + ex.Message);
		}
	}

	public async Task Disconnect()
	{
		if (Status == ConnectionStatus.DISCONNECTED)
		{
			return;
		}
		try
		{
			list_5.Clear();
			WriteToLog(Class439.smethod_0(-435374618));
			method_16();
			Status = ConnectionStatus.DISCONNECTED;
			if (mt5ConnectionType_0 == MT5ConnectionType.Terminal)
			{
				method_18();
			}
			if (mt5ConnectionType_0 == MT5ConnectionType.Direct)
			{
				try
				{
					mt5API_0.OnConnectProgress -= method_12;
					mt5API_0.OnOrderProgress -= method_11;
					mt5API_0.OnOrderUpdate -= method_10;
					mt5API_0.OnQuote -= method_13;
					mt5API_0.Disconnect();
					GC.Collect();
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
		if (gdelegate5_0 != null)
		{
			gdelegate5_0(this, Status);
		}
	}

	private void method_15()
	{
		if (mt5ConnectionType_0 == MT5ConnectionType.Direct)
		{
			return;
		}
		tcpListener_0 = new TcpListener(int_0);
		tcpListener_0.Server.NoDelay = true;
		try
		{
			tcpListener_0.Start();
			bool_1 = true;
			new Thread(method_28).Start();
			WriteToLog(Class439.smethod_0(-435261336));
		}
		catch (Exception ex)
		{
			WriteToLog(Class439.smethod_0(-435261324) + ex.Message);
		}
	}

	private void method_16()
	{
		if (mt5ConnectionType_0 == MT5ConnectionType.Direct)
		{
			return;
		}
		foreach (GClass54 item in list_0)
		{
			try
			{
				item.bool_0 = false;
				item.tcpClient_0.Close();
			}
			catch (Exception)
			{
			}
		}
		list_0.Clear();
		try
		{
			if (bool_1)
			{
				method_27();
				tcpListener_0.Stop();
				bool_1 = false;
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_17()
	{
		string fileName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435261408);
		string empty = string.Empty;
		string text = Class439.smethod_0(-435261385);
		string arguments = Class439.smethod_0(-435260468) + Host + Class439.smethod_0(-435406277) + int_1 + Class439.smethod_0(-435260449) + ulong_0 + Class439.smethod_0(-435260504) + string_2 + Class439.smethod_0(-435260487) + empty + Class439.smethod_0(-435260535) + int_0 + Class439.smethod_0(-435260518) + text + Class439.smethod_0(-435260568) + string_4 + Class439.smethod_0(-435260551) + string_0;
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = fileName,
				Arguments = arguments,
				WindowStyle = ProcessWindowStyle.Minimized
			});
		}
		catch (Exception ex)
		{
			WriteToLog(Class439.smethod_0(-435260555) + ulong_0 + Class439.smethod_0(-435376502) + ex.Message);
		}
	}

	private void method_18()
	{
		string strB = method_3() + Class439.smethod_0(-435260632);
		Process[] processesByName = Process.GetProcessesByName(Class439.smethod_0(-435260622));
		for (int i = 0; i < processesByName.Length; i++)
		{
			Class272 @class = new Class272();
			@class.process_0 = processesByName[i];
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(Class439.smethod_0(-435260669));
			try
			{
				Class282[] array = managementObjectSearcher.Get().Cast<ManagementObject>().Where(@class.method_0)
					.Select(Class275.class275_0.method_0)
					.ToArray();
				if (array.Length != 0 && string.Compare(array[0].string_0, strB, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					@class.process_0.Kill();
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
	}

	private Process method_19()
	{
		string strB = method_3() + Class439.smethod_0(-435260632);
		Process[] processesByName = Process.GetProcessesByName(Class439.smethod_0(-435260622));
		for (int i = 0; i < processesByName.Length; i++)
		{
			Class279 @class = new Class279();
			@class.process_0 = processesByName[i];
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(Class439.smethod_0(-435260669));
			try
			{
				Class282[] array = managementObjectSearcher.Get().Cast<ManagementObject>().Where(@class.method_0)
					.Select(Class275.class275_0.method_1)
					.ToArray();
				if (array.Length != 0 && string.Compare(array[0].string_0, strB, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					return @class.process_0;
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		return null;
	}

	private void method_20(int int_4)
	{
		Process process = null;
		IntPtr intPtr = IntPtr.Zero;
		int num = 30;
		int num2 = 0;
		while (num2 < num)
		{
			process = method_19();
			if (process != null && process.Id != int_4)
			{
				intPtr = process.MainWindowHandle;
				if (intPtr != IntPtr.Zero)
				{
					break;
				}
			}
			num2++;
			Thread.Sleep(1000);
		}
		GClass70.smethod_3(intPtr);
	}

	private void method_21()
	{
		method_18();
		for (int i = 0; i < 30; i++, Thread.Sleep(1000))
		{
			try
			{
				if (Directory.Exists(method_3()))
				{
					Directory.Delete(method_3(), recursive: true);
				}
				ZipFile.ExtractToDirectory(Class439.smethod_0(-435260703), method_3());
			}
			catch (Exception ex)
			{
				WriteToLog(Class439.smethod_0(-435260725) + ex.Message);
				if (i > 28)
				{
					return;
				}
				continue;
			}
			break;
		}
		method_25();
		method_26();
		try
		{
			Process.Start(new ProcessStartInfo
			{
				WorkingDirectory = method_3(),
				FileName = Class439.smethod_0(-435260768),
				Arguments = Class439.smethod_0(-435260750),
				WindowStyle = ProcessWindowStyle.Minimized
			});
		}
		catch (Exception ex2)
		{
			WriteToLog(Class439.smethod_0(-435260555) + ulong_0 + Class439.smethod_0(-435376502) + ex2.Message);
		}
	}

	private void method_22(List<string> list_7, string string_6, string string_7)
	{
		for (int i = 0; i < list_7.Count; i++)
		{
			if (list_7[i].StartsWith(string_6 + Class439.smethod_0(-435389747)))
			{
				list_7[i] = string_6 + Class439.smethod_0(-435389747) + string_7;
			}
		}
	}

	private string method_23(string string_6)
	{
		Class277 @class = new Class277();
		@class.string_0 = string_6;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = Class362.smethod_1(executingAssembly).Single(@class.method_0);
		using Stream stream = executingAssembly.GetManifestResourceStream(name);
		StreamReader streamReader = new StreamReader(stream);
		try
		{
			return streamReader.ReadToEnd();
		}
		finally
		{
			((IDisposable)streamReader).Dispose();
		}
	}

	public static void smethod_0(Stream stream_0, Stream stream_1)
	{
		byte[] array = new byte[8192];
		int count;
		while ((count = stream_0.Read(array, 0, array.Length)) > 0)
		{
			stream_1.Write(array, 0, count);
		}
	}

	private void method_24(string string_6, string string_7)
	{
		Class274 @class = new Class274();
		@class.string_0 = string_6;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = Class362.smethod_1(executingAssembly).Single(@class.method_0);
		using Stream stream_ = executingAssembly.GetManifestResourceStream(name);
		using Stream stream_2 = File.Create(string_7);
		smethod_0(stream_, stream_2);
	}

	private void method_25()
	{
		if (SymbolsList.Count == 0)
		{
			WriteToLog(Class439.smethod_0(-435260811));
			return;
		}
		try
		{
			List<string> list = new List<string>(method_23(Class439.smethod_0(-435260843)).Split(new string[1] { Environment.NewLine }, StringSplitOptions.None));
			method_22(list, Class439.smethod_0(-435260867), ulong_0.ToString());
			method_22(list, Class439.smethod_0(-435388141), string_2);
			method_22(list, Class439.smethod_0(-435260919), Host + Class439.smethod_0(-435406277) + int_1);
			File.WriteAllLines(method_3() + Class439.smethod_0(-435260902), list);
			List<string> list2 = new List<string>(File.ReadAllText(method_3() + Class439.smethod_0(-435259933)).Split(new string[1] { Environment.NewLine }, StringSplitOptions.None));
			method_22(list2, Class439.smethod_0(-435409031), SymbolsList[0].Name);
			method_22(list2, Class439.smethod_0(-435280598), int_0.ToString());
			File.WriteAllLines(method_3() + Class439.smethod_0(-435259933), list2);
			List<string> list3 = new List<string>(File.ReadAllText(method_3() + Class439.smethod_0(-435259949)).Split(new string[1] { Environment.NewLine }, StringSplitOptions.None));
			method_22(list3, Class439.smethod_0(-435409031), SymbolsList[0].Name);
			method_22(list3, Class439.smethod_0(-435280598), int_0.ToString());
			File.WriteAllLines(method_3() + Class439.smethod_0(-435259949), list3);
			method_24(Class439.smethod_0(-435260029), method_3() + Class439.smethod_0(-435260010));
			method_24(Class439.smethod_0(-435260041), method_3() + Class439.smethod_0(-435260070));
		}
		catch (Exception ex)
		{
			WriteToLog(Class439.smethod_0(-435260101) + ex.Message);
		}
	}

	private void method_26()
	{
		if (SymbolsList.Count == 0 || !Directory.Exists(method_3() + Class439.smethod_0(-435260138)))
		{
			return;
		}
		UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
		string text = Class439.smethod_0(-435260188);
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			try
			{
				binaryWriter.Write(SymbolsList.Count);
				for (int i = 0; i < SymbolsList.Count; i++)
				{
					try
					{
						string name = SymbolsList[i].Name;
						binaryWriter.Write(name.Length);
						binaryWriter.Write(unicodeEncoding.GetBytes(name));
						text = text + name + Class439.smethod_0(-435405166);
					}
					catch (Exception ex)
					{
						WriteToLog(Class439.smethod_0(-435287721) + SymbolsList[i].Name + Class439.smethod_0(-435287746) + ex.Message);
					}
				}
				try
				{
					FileStream fileStream = new FileStream(method_3() + Class439.smethod_0(-435260173), FileMode.Create, FileAccess.Write);
					try
					{
						memoryStream.WriteTo(fileStream);
					}
					finally
					{
						((IDisposable)fileStream).Dispose();
					}
				}
				catch (Exception ex2)
				{
					WriteToLog(Class439.smethod_0(-435260207) + ex2.Message);
				}
				try
				{
					File.WriteAllText(method_3() + Class439.smethod_0(-435260284), text, Encoding.Unicode);
				}
				catch (Exception ex3)
				{
					WriteToLog(Class439.smethod_0(-435260300) + ex3.Message);
				}
				binaryWriter.Close();
			}
			finally
			{
				((IDisposable)binaryWriter).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	private void method_27()
	{
		foreach (GClass54 item in list_0)
		{
			try
			{
				if (item.tcpClient_0.Connected)
				{
					NetworkStream stream = item.tcpClient_0.GetStream();
					byte[] array = null;
					array = Encoding.ASCII.GetBytes(Class439.smethod_0(-435260353));
					stream.Write(array, 0, array.Length);
					stream.Flush();
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void method_28()
	{
		while (bool_1)
		{
			try
			{
				TcpClient tcpClient = tcpListener_0.AcceptTcpClient();
				tcpClient.NoDelay = true;
				GClass54 gClass = new GClass54();
				gClass.sessionQualifier_0 = SessionQualifier.UNKNOWN;
				gClass.tcpClient_0 = tcpClient;
				list_0.Add(gClass);
				new Thread(method_29).Start(gClass);
			}
			catch (Exception)
			{
			}
		}
	}

	private void method_29(object object_0)
	{
		GClass54 gClass = (GClass54)object_0;
		Stream stream = gClass.tcpClient_0.GetStream();
		StringBuilder stringBuilder = new StringBuilder();
		while (gClass.bool_0)
		{
			try
			{
				if (!gClass.tcpClient_0.Connected)
				{
					break;
				}
				byte[] array = new byte[4096];
				int num = stream.Read(array, 0, array.Length);
				if (num > 0)
				{
					stringBuilder.Clear();
					byte[] array2 = new byte[num];
					Array.Copy(array, array2, num);
					int num2 = array2.Length;
					Decoder decoder = Encoding.ASCII.GetDecoder();
					char[] array3 = new char[decoder.GetCharCount(array2, 0, num2)];
					decoder.GetChars(array2, 0, num2, array3, 0);
					stringBuilder.Append(array3);
					method_35(gClass, stringBuilder.ToString());
				}
				if (num == 0)
				{
					break;
				}
			}
			catch (Exception ex)
			{
				if (gClass.bool_0)
				{
					try
					{
						WriteToLog(Class439.smethod_0(-435260402) + ex.Message);
					}
					catch (Exception)
					{
					}
				}
			}
		}
	}

	private int method_30(string[] string_6, string string_7, int int_4)
	{
		int result = -1;
		for (int i = int_4; i < string_6.Length; i++)
		{
			if (string_6[i].StartsWith(string_7))
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private string method_31(string[] string_6, string string_7, int int_4, string string_8)
	{
		string text = string_8;
		for (int i = int_4; i < string_6.Length; i++)
		{
			if (string_6[i].StartsWith(string_7))
			{
				text = string_6[i].Substring(string_7.Length, string_6[i].Length - string_7.Length);
				break;
			}
		}
		return text.Trim();
	}

	private int method_32(string[] string_6, string string_7, int int_4, int int_5)
	{
		int result = 0;
		if (int.TryParse(method_31(string_6, string_7, int_4, string.Empty), out result))
		{
			return result;
		}
		return int_5;
	}

	private long method_33(string[] string_6, string string_7, int int_4, int int_5)
	{
		long result = 0L;
		if (long.TryParse(method_31(string_6, string_7, int_4, string.Empty), out result))
		{
			return result;
		}
		return int_5;
	}

	private double method_34(string[] string_6, string string_7, int int_4, double double_3)
	{
		double result = 0.0;
		if (double.TryParse(method_31(string_6, string_7, int_4, string.Empty), out result))
		{
			return result;
		}
		return double_3;
	}

	private void method_35(GClass54 gclass54_0, string string_6)
	{
		string[] array = string_6.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] string_7 = array[i].Trim().Split('|');
			switch (method_32(string_7, Class439.smethod_0(-435280067), 0, 0))
			{
			case 1:
			{
				ProcessingOrder = false;
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.CreationDate = DateTime.Now;
				fXOrder2.ClientOrderId = method_31(string_7, Class439.smethod_0(-435279865), 0, string.Empty);
				fXOrder2.ExchangeOrderId = method_33(string_7, Class439.smethod_0(-435287415), 0, 0).ToString();
				if (method_32(string_7, Class439.smethod_0(-435287327), 0, 0) == 1)
				{
					fXOrder2.Side = ordSide.SELL;
				}
				else
				{
					fXOrder2.Side = ordSide.BUY;
				}
				fXOrder2.Symbol = method_31(string_7, Class439.smethod_0(-435287300), 0, string.Empty);
				fXOrder2.Volume = method_34(string_7, Class439.smethod_0(-435287349), 0, 0.0);
				fXOrder2.FilledQty = fXOrder2.Volume;
				fXOrder2.FillPrice = method_34(string_7, Class439.smethod_0(-435287354), 0, 0.0);
				fXOrder2.Magic = method_32(string_7, Class439.smethod_0(-435279517), 0, 0);
				fXOrder2.Comment = method_31(string_7, Class439.smethod_0(-435282322), 0, string.Empty);
				fXOrder2.Status = ordStatus.FILLED;
				if (method_32(string_7, Class439.smethod_0(-435279077), 0, 0) == 3)
				{
					fXOrder2.Status = ordStatus.REJECTED;
				}
				WriteToLog(Class439.smethod_0(-435364139) + fXOrder2.ExchangeOrderId + Class439.smethod_0(-435356927) + fXOrder2.Status.ToString() + Class439.smethod_0(-435259423) + fXOrder2.FillPrice);
				gdelegate7_0?.Invoke(this, fXOrder2);
				break;
			}
			case 2:
			{
				string text = method_31(string_7, Class439.smethod_0(-435278347), 0, string.Empty);
				double_1 = method_34(string_7, Class439.smethod_0(-435282331), 0, 0.0);
				double_0 = method_34(string_7, Class439.smethod_0(-435259402), 0, 0.0);
				foreach (GClass47 symbols in SymbolsList)
				{
					if (text == symbols.Name)
					{
						double double_ = symbols.double_4;
						double double_2 = symbols.double_5;
						symbols.double_4 = method_34(string_7, Class439.smethod_0(-435282114), 0, 0.0);
						symbols.double_5 = method_34(string_7, Class439.smethod_0(-435282123), 0, 0.0);
						symbols.dateTime_1 = DateTime.Now;
						symbols.dateTime_0 = DateTime.Now;
						double num = Math.Pow(10.0, -symbols.NumDigits - 1);
						if (!(Math.Abs(symbols.double_4 - double_) > num) && !(Math.Abs(symbols.double_5 - double_2) > num))
						{
							return;
						}
						gdelegate2_0?.Invoke(this, symbols);
					}
				}
				break;
			}
			case 3:
			{
				int num2 = method_32(string_7, Class439.smethod_0(-435282176), 0, 0);
				if (num2 == 0)
				{
					list_0.RemoveAll(Class275.class275_0.method_2);
					gclass54_0.sessionQualifier_0 = SessionQualifier.QUOTE;
					WriteToLog(Class439.smethod_0(-435259443));
					Status = ConnectionStatus.CONNECTED;
					if (gdelegate5_0 != null)
					{
						gdelegate5_0(this, Status);
					}
				}
				if (num2 == 1)
				{
					list_0.RemoveAll(Class275.class275_0.method_3);
					gclass54_0.sessionQualifier_0 = SessionQualifier.TRADE;
					WriteToLog(Class439.smethod_0(-435259476));
					Status = ConnectionStatus.CONNECTED;
					if (gdelegate5_0 != null)
					{
						gdelegate5_0(this, Status);
					}
				}
				break;
			}
			case 6:
			{
				ProcessingOrder = false;
				FXOrder fXOrder = new FXOrder();
				fXOrder.CreationDate = DateTime.Now;
				fXOrder.ClientOrderId = method_31(string_7, Class439.smethod_0(-435279865), 0, string.Empty);
				fXOrder.ExchangeOrderId = method_33(string_7, Class439.smethod_0(-435287415), 0, 0).ToString();
				if (method_32(string_7, Class439.smethod_0(-435287327), 0, 0) == 1)
				{
					fXOrder.Side = ordSide.BUY;
				}
				else
				{
					fXOrder.Side = ordSide.SELL;
				}
				fXOrder.Symbol = method_31(string_7, Class439.smethod_0(-435287300), 0, string.Empty);
				fXOrder.Volume = method_34(string_7, Class439.smethod_0(-435287349), 0, 0.0);
				fXOrder.ClosePrice = method_34(string_7, Class439.smethod_0(-435287451), 0, 0.0);
				fXOrder.FillPrice = method_34(string_7, Class439.smethod_0(-435287451), 0, 0.0);
				fXOrder.Magic = method_32(string_7, Class439.smethod_0(-435279517), 0, 0);
				fXOrder.Comment = method_31(string_7, Class439.smethod_0(-435282322), 0, string.Empty);
				fXOrder.Status = ordStatus.FILLED;
				if (method_32(string_7, Class439.smethod_0(-435279077), 0, 0) == 3)
				{
					fXOrder.Status = ordStatus.REJECTED;
				}
				WriteToLog(Class439.smethod_0(-435364139) + fXOrder.ExchangeOrderId + Class439.smethod_0(-435356927) + fXOrder.Status.ToString() + Class439.smethod_0(-435259423) + fXOrder.FillPrice);
				gdelegate7_0?.Invoke(this, fXOrder);
				break;
			}
			case 8:
			{
				bool_0 = method_32(string_7, Class439.smethod_0(-435259505), 0, 0) == 1;
				for (int j = 0; j < SymbolsList.Count; j++)
				{
					SubcribeSymbol(SymbolsList[j].Name);
				}
				break;
			}
			}
		}
	}

	public bool method_36(byte[] byte_0, SessionQualifier sessionQualifier_0)
	{
		try
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				GClass54 gClass = list_0[i];
				try
				{
					if (gClass.sessionQualifier_0 == sessionQualifier_0)
					{
						lock (gClass)
						{
							NetworkStream stream = gClass.tcpClient_0.GetStream();
							stream.Write(byte_0, 0, byte_0.Length);
							stream.Flush();
						}
					}
				}
				catch (Exception)
				{
					return false;
				}
			}
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	private FillPolicy method_37(FillType fillType_1)
	{
		return fillType_1 switch
		{
			FillType.FOK => FillPolicy.FillOrKill, 
			FillType.IOC => FillPolicy.ImmediateOrCancel, 
			_ => FillPolicy.FlashFill, 
		};
	}

	private PlacedType method_38(int int_4)
	{
		return int_4 switch
		{
			1 => PlacedType.Manually, 
			2 => PlacedType.ByExpert, 
			3 => PlacedType.Mobile, 
			4 => PlacedType.Web, 
			5 => PlacedType.ByExpert, 
			_ => PlacedType.Manually, 
		};
	}

	public bool SendOrder(FXOrder Order)
	{
		if (Status != 0)
		{
			return false;
		}
		LastOrderSendTime = DateTime.Now;
		string text = Class439.smethod_0(-435275165);
		if (mt5ConnectionType_0 == MT5ConnectionType.Direct)
		{
			int requestId = mt5API_0.GetRequestId();
			Order.ClientOrderId = requestId.ToString();
			list_2.Add(requestId);
			OrderType type = ((Order.Side != 0) ? OrderType.Sell : OrderType.Buy);
			try
			{
				if (gclass92_0.enabled)
				{
					mt5API_0.PlacedType = method_38(gclass92_0.method_4());
					if (mt5API_0.PlacedType == PlacedType.ByExpert)
					{
						Order.Magic = gclass92_0.ExpertId;
					}
				}
				text = mt5API_0.PlacedType.ToString();
				Order.TimeSent = DateTime.Now;
				mt5API_0.OrderSendAsync(requestId, Order.Symbol, Order.Volume, Order.RequestedPrice, type, Order.RealStopLoss, Order.RealTakeProfit, (ulong)Order.Slippage, Order.Comment, Order.Magic);
			}
			catch (Exception ex)
			{
				ProcessingOrder = false;
				WriteToLog(Class439.smethod_0(-435259494) + Order.ToString() + Class439.smethod_0(-435406247) + ex.Message);
				return false;
			}
		}
		else
		{
			ProcessingOrder = true;
			try
			{
				string clientOrderId = (Order.ClientOrderId = Environment.TickCount + Class439.smethod_0(-435413699) + Order.Symbol + Class439.smethod_0(-435413699) + Order.GetHashCode());
				Order.ClientOrderId = clientOrderId;
				Order.Volume = Math.Round(Order.Volume, 2);
				string s = method_39(Order);
				byte[] bytes = Encoding.ASCII.GetBytes(s);
				if (!method_36(bytes, SessionQualifier.TRADE))
				{
					throw new Exception(Class439.smethod_0(-435259528));
				}
			}
			catch (Exception ex2)
			{
				WriteToLog(Class439.smethod_0(-435259565) + Order.ToString() + Class439.smethod_0(-435289969) + ex2.Message);
				ProcessingOrder = false;
				return false;
			}
		}
		list_5.Add(new FXOrder(Order));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(text + Class439.smethod_0(-435288427));
		stringBuilder.Append(Order.ClientOrderId);
		stringBuilder.Append(Class439.smethod_0(-435323482));
		stringBuilder.Append(Order.Side.ToString());
		stringBuilder.Append(' ');
		stringBuilder.Append(Order.Volume.ToString(Class439.smethod_0(-435391441)));
		stringBuilder.Append(' ');
		stringBuilder.Append(Order.Symbol);
		stringBuilder.Append(Class439.smethod_0(-435288460));
		stringBuilder.Append(Order.RequestedPrice.ToString(Class439.smethod_0(-435410649)));
		WriteToLog(stringBuilder.ToString());
		return true;
	}

	private string method_39(FXOrder fxorder_0)
	{
		string text = Class439.smethod_0(-435259585) + fxorder_0.ClientOrderId.ToString();
		if (fxorder_0.Type == ordType.MARKET)
		{
			text += Class439.smethod_0(-435259633);
		}
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text += Class439.smethod_0(-435259624);
		}
		if (fxorder_0.Type == ordType.STOP)
		{
			text += Class439.smethod_0(-435259627);
		}
		text = ((fxorder_0.Side != 0) ? (text + Class439.smethod_0(-435259661)) : (text + Class439.smethod_0(-435259674)));
		text = text + Class439.smethod_0(-435259700) + fxorder_0.Symbol;
		text = text + Class439.smethod_0(-435259688) + fxorder_0.Volume.ToString(Class439.smethod_0(-435391441));
		text = text + Class439.smethod_0(-435259692) + fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435410649));
		text = text + Class439.smethod_0(-435259744) + fxorder_0.Slippage;
		text = text + Class439.smethod_0(-435259716) + fxorder_0.Magic;
		text = text + Class439.smethod_0(-435259768) + fxorder_0.Comment;
		text = text + Class439.smethod_0(-435259772) + fxorder_0.RealStopLoss.ToString(Class439.smethod_0(-435410649));
		text = text + Class439.smethod_0(-435259760) + fxorder_0.RealTakeProfit.ToString(Class439.smethod_0(-435410649));
		if (fillType_0 == FillType.FOK)
		{
			text += Class439.smethod_0(-435259796);
		}
		if (fillType_0 == FillType.IOC)
		{
			text += Class439.smethod_0(-435259783);
		}
		if (fillType_0 == FillType.RETURN)
		{
			text += Class439.smethod_0(-435259830);
		}
		return text + Class439.smethod_0(-435405166);
	}

	public bool CloseOrder(FXOrder Order)
	{
		if (Status != 0)
		{
			return false;
		}
		LastOrderSendTime = DateTime.Now;
		if (mt5ConnectionType_0 == MT5ConnectionType.Direct)
		{
			try
			{
				Class271 @class = new Class271();
				@class.int_0 = mt5API_0.GetRequestId();
				Order.ClientOrderId = @class.int_0.ToString();
				list_2.Add(@class.int_0);
				OrderType orderType = ((Order.Side != ordSide.SELL) ? OrderType.Sell : OrderType.Buy);
				long key = long.Parse(Order.ExchangeOrderId);
				if (concurrentDictionary_0.ContainsKey(key))
				{
					int num = 0;
					int value;
					while (!concurrentDictionary_0.TryRemove(key, out value))
					{
						Thread.Sleep(5);
						num++;
						if (num > 10)
						{
							WriteToLog(Class439.smethod_0(-435259833) + Order.ExchangeOrderId + Class439.smethod_0(-435259854));
							return false;
						}
					}
				}
				concurrentDictionary_0.AddOrUpdate(key, @class.int_0, @class.method_0);
				Order.RequestedPrice = ((orderType == OrderType.Buy) ? mt5API_0.GetQuote(Order.Symbol).Bid : mt5API_0.GetQuote(Order.Symbol).Ask);
				Order.Slippage = 0.0;
				mt5API_0.OrderCloseAsync(@class.int_0, long.Parse(Order.ExchangeOrderId), Order.Symbol, Order.RequestedPrice, Order.Volume, orderType, (ulong)Order.Slippage);
				FXOrder fXOrder = new FXOrder(Order);
				fXOrder.Closing = true;
				list_5.Add(fXOrder);
			}
			catch (Exception ex)
			{
				Order.ClientOrderId = string.Empty;
				ProcessingOrder = false;
				if (concurrentDictionary_0.ContainsKey(long.Parse(Order.ExchangeOrderId)))
				{
					concurrentDictionary_0.TryRemove(long.Parse(Order.ExchangeOrderId), out var _);
				}
				WriteToLog(Class439.smethod_0(-435259880) + Order.ToString() + Class439.smethod_0(-435406247) + ex.Message);
				return false;
			}
		}
		else
		{
			ProcessingOrder = true;
			try
			{
				string s = method_40(Order, Order.Volume);
				byte[] bytes = Encoding.ASCII.GetBytes(s);
				if (!method_36(bytes, SessionQualifier.TRADE))
				{
					throw new Exception(Class439.smethod_0(-435259528));
				}
			}
			catch (Exception ex2)
			{
				Order.FillPrice = 0.0;
				Order.ClientOrderId = string.Empty;
				WriteToLog(Class439.smethod_0(-435258882) + Order.ExchangeOrderId.ToString() + Class439.smethod_0(-435289969) + ex2.Message);
				ProcessingOrder = false;
				return false;
			}
		}
		StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435288513));
		stringBuilder.Append(Order.ExchangeOrderId.ToString());
		stringBuilder.Append(Class439.smethod_0(-435288573));
		stringBuilder.Append(Order.ClientOrderId);
		stringBuilder.Append(Class439.smethod_0(-435288554));
		stringBuilder.Append(Order.RequestedPrice.ToString(Class439.smethod_0(-435410649)));
		WriteToLog(stringBuilder.ToString());
		return true;
	}

	private string method_40(FXOrder fxorder_0, double double_3)
	{
		fxorder_0.ClientOrderId = Math.Abs(Environment.TickCount) + Class439.smethod_0(-435413699) + fxorder_0.Symbol + Class439.smethod_0(-435413699) + GetHashCode();
		string text = Class439.smethod_0(-435258928) + fxorder_0.ClientOrderId;
		text = ((fxorder_0.Side != 0) ? (text + Class439.smethod_0(-435259661)) : (text + Class439.smethod_0(-435259674)));
		text = text + Class439.smethod_0(-435259700) + fxorder_0.Symbol;
		text = text + Class439.smethod_0(-435259688) + double_3.ToString(Class439.smethod_0(-435391441));
		text = text + Class439.smethod_0(-435259692) + fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435410649));
		text = text + Class439.smethod_0(-435259744) + fxorder_0.Slippage;
		if (fxorder_0.Magic != 0)
		{
			text = text + Class439.smethod_0(-435259716) + fxorder_0.Magic;
		}
		if (fxorder_0.Comment != string.Empty)
		{
			text = text + Class439.smethod_0(-435259768) + fxorder_0.Comment;
		}
		if (fxorder_0.ExchangeOrderId != string.Empty)
		{
			text = text + Class439.smethod_0(-435258976) + fxorder_0.ExchangeOrderId;
		}
		if (fillType_0 == FillType.FOK)
		{
			text += Class439.smethod_0(-435259796);
		}
		if (fillType_0 == FillType.IOC)
		{
			text += Class439.smethod_0(-435259783);
		}
		if (fillType_0 == FillType.RETURN)
		{
			text += Class439.smethod_0(-435259830);
		}
		return text + Class439.smethod_0(-435405166);
	}

	public bool CloseOrderPart(FXOrder Order, double volume)
	{
		if (Status != 0)
		{
			return false;
		}
		LastOrderSendTime = DateTime.Now;
		double num = Math.Round(volume, 2);
		if (mt5ConnectionType_0 == MT5ConnectionType.Direct)
		{
			try
			{
				Class281 @class = new Class281();
				@class.int_0 = mt5API_0.GetRequestId();
				Order.ClientOrderId = @class.int_0.ToString();
				list_2.Add(@class.int_0);
				OrderType orderType = ((Order.Side != ordSide.SELL) ? OrderType.Sell : OrderType.Buy);
				long key = long.Parse(Order.ExchangeOrderId);
				if (concurrentDictionary_0.ContainsKey(key))
				{
					int num2 = 0;
					int value;
					while (!concurrentDictionary_0.TryRemove(key, out value))
					{
						Thread.Sleep(5);
						num2++;
						if (num2 > 10)
						{
							WriteToLog(Class439.smethod_0(-435259833) + Order.ExchangeOrderId + Class439.smethod_0(-435259854));
							return false;
						}
					}
				}
				concurrentDictionary_0.AddOrUpdate(key, @class.int_0, @class.method_0);
				Order.RequestedPrice = ((orderType == OrderType.Buy) ? mt5API_0.GetQuote(Order.Symbol).Bid : mt5API_0.GetQuote(Order.Symbol).Ask);
				mt5API_0.OrderCloseAsync(@class.int_0, long.Parse(Order.ExchangeOrderId), Order.Symbol, Order.RequestedPrice, num, orderType, (ulong)Order.Slippage);
				FXOrder fXOrder = new FXOrder(Order);
				fXOrder.Volume = num;
				fXOrder.Closing = true;
				list_5.Add(fXOrder);
			}
			catch (Exception ex)
			{
				Order.ClientOrderId = string.Empty;
				ProcessingOrder = false;
				if (concurrentDictionary_0.ContainsKey(long.Parse(Order.ExchangeOrderId)))
				{
					concurrentDictionary_0.TryRemove(long.Parse(Order.ExchangeOrderId), out var _);
				}
				WriteToLog(Class439.smethod_0(-435259880) + Order.ToString() + Class439.smethod_0(-435406247) + ex.Message);
				return false;
			}
		}
		else
		{
			try
			{
				string s = method_40(Order, volume);
				byte[] bytes = Encoding.ASCII.GetBytes(s);
				if (!method_36(bytes, SessionQualifier.TRADE))
				{
					throw new Exception(Class439.smethod_0(-435259528));
				}
			}
			catch (Exception ex2)
			{
				Order.FillPrice = 0.0;
				Order.ClientOrderId = string.Empty;
				WriteToLog(Class439.smethod_0(-435258948) + Order.ExchangeOrderId.ToString() + Class439.smethod_0(-435289969) + ex2.Message);
				return false;
			}
		}
		StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435287594));
		stringBuilder.Append(num.ToString(Class439.smethod_0(-435391441)));
		stringBuilder.Append(Class439.smethod_0(-435287645));
		stringBuilder.Append(Order.ExchangeOrderId.ToString());
		stringBuilder.Append(Class439.smethod_0(-435288573));
		stringBuilder.Append(Order.ClientOrderId);
		stringBuilder.Append(Class439.smethod_0(-435288554));
		stringBuilder.Append(Order.RequestedPrice.ToString(Class439.smethod_0(-435410649)));
		WriteToLog(stringBuilder.ToString());
		return true;
	}

	private void method_41()
	{
		foreach (GClass47 symbols in SymbolsList)
		{
			try
			{
				SubcribeSymbol(symbols.Name);
			}
			catch (Exception)
			{
			}
		}
	}

	private void method_42()
	{
		foreach (GClass47 symbols in SymbolsList)
		{
			try
			{
				UnsubcribeSymbol(symbols.Name);
			}
			catch (Exception ex)
			{
				WriteToLog(Class439.smethod_0(-435287721) + symbols.Name + Class439.smethod_0(-435287746) + ex.Message);
			}
		}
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

	public void SubcribeSymbol(string SymbName)
	{
		string s = Class439.smethod_0(-435259026) + SymbName + Class439.smethod_0(-435259024);
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		method_36(bytes, SessionQualifier.TRADE);
	}

	public void UnsubcribeSymbol(string SymbName)
	{
		string s = Class439.smethod_0(-435259058) + SymbName + Class439.smethod_0(-435388342);
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		method_36(bytes, SessionQualifier.TRADE);
	}

	public bool CancelOrder(FXOrder Order)
	{
		return true;
	}

	public double GetBalance()
	{
		return double_0;
	}

	public double GetEquity()
	{
		return double_1;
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
