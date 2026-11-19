using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using FXCommonObjects;
using MT4ConnectorClass;
using Microsoft.Win32;
using TradingAPI.MT4Server;

public sealed class GClass28 : GInterface0
{
	private sealed class Class253
	{
		public OrderProgressEventArgs orderProgressEventArgs_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			return fxorder_0.ClientOrderId == orderProgressEventArgs_0.TempID.ToString();
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			return fxorder_0.ClientOrderId == orderProgressEventArgs_0.TempID.ToString();
		}

		internal bool method_2(FXOrder fxorder_0)
		{
			return fxorder_0.ClientOrderId == orderProgressEventArgs_0.TempID.ToString();
		}
	}

	private sealed class Class254
	{
		public int int_0;

		public GClass28 gclass28_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			return fxorder_0.ClientOrderId == gclass28_0.list_2[int_0].ClientOrderId;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct39 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public GClass28 gclass28_0;

		private void MoveNext()
		{
			GClass28 gClass = gclass28_0;
			try
			{
				try
				{
					gClass.list_2.Clear();
					gClass.timer_1.Enabled = false;
					if (gClass.mt4ConnectionType_0 == MT4ConnectionType.Direct)
					{
						gClass.timer_0.Enabled = false;
						gClass.Status = ConnectionStatus.DISCONNECTED;
						gClass.method_8();
						if (gClass.quoteClient_0 != null)
						{
							gClass.quoteClient_0.Disconnect();
						}
					}
					if (gClass.mt4ConnectionType_0 == MT4ConnectionType.Terminal)
					{
						gClass.gclass50_0.gclass39_0.bool_0 = false;
						gClass.gclass50_0.gclass79_0.bool_0 = false;
						gClass.WriteToLog(Class439.smethod_0(-435374618));
						gClass.Status = ConnectionStatus.DISCONNECTED;
						gClass.gclass50_0?.method_6();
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

	[StructLayout(LayoutKind.Auto)]
	private struct Struct40 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public GClass28 gclass28_0;

		private void MoveNext()
		{
			int num = int_0;
			GClass28 gClass = gclass28_0;
			try
			{
				if (gClass.mt4ConnectionType_0 == MT4ConnectionType.Direct)
				{
					if (gClass.gclass92_0.enabled)
					{
						gClass.gclass92_0.method_3();
					}
					string empty = string.Empty;
					try
					{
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
						gClass.method_4(gClass.ConnectionLog, Class439.smethod_0(-435406250) + gClass.Host + Class439.smethod_0(-435406277) + gClass.int_1);
						gClass.Status = ConnectionStatus.CONNECTING;
						gClass.quoteClient_0 = new QuoteClient((int)gClass.uint_0, gClass.string_6, gClass.Host, gClass.int_1);
						gClass.quoteClient_0.OnDisconnect += gClass.method_10;
						gClass.quoteClient_0.OnQuote += gClass.method_11;
						gClass.quoteClient_0.OnOrderUpdate += gClass.method_13;
						gClass.quoteClient_0.ConnectTimeout = 30000;
						GClass8.smethod_0();
						empty = Class439.smethod_0(-435288937);
						if (empty != string.Empty)
						{
							gClass.quoteClient_0.LoginIdExPath = empty;
						}
						gClass.quoteClient_0.Connect();
						int num2 = 0;
						while (gClass.quoteClient_0.ServerTime == DateTime.MinValue && num2++ <= 100)
						{
							Thread.Sleep(10);
						}
						gClass.orderClient_0 = new OrderClient(gClass.quoteClient_0);
						gClass.orderClient_0.TradeTimeout = 90000;
						gClass.orderClient_0.OnOrderProgress += gClass.method_12;
						gClass.Status = ConnectionStatus.CONNECTED;
						gClass.method_4(gClass.ConnectionLog, Class439.smethod_0(-435405097));
						gClass.method_7();
						gClass.timer_0.Enabled = false;
						gClass.timer_1.Enabled = true;
					}
					catch (Exception ex)
					{
						gClass.Status = ConnectionStatus.BROKEN;
						gClass.method_4(gClass.ConnectionLog, Class439.smethod_0(-435288972) + ex.Message);
						gClass.Status = ConnectionStatus.BROKEN;
						gClass.timer_0.Enabled = true;
					}
					if (gClass.gdelegate5_0 != null)
					{
						gClass.gdelegate5_0(gClass, gClass.Status);
					}
				}
				if (gClass.mt4ConnectionType_0 == MT4ConnectionType.Terminal)
				{
					if (gClass.gclass50_0 != null)
					{
						gClass.gclass50_0.method_2();
					}
					gClass.gclass50_0 = new GClass50();
					GClass39 gclass39_ = gClass.gclass50_0.gclass39_0;
					gclass39_.connectEventHandler_0 = (ConnectEventHandler)Delegate.Combine(gclass39_.connectEventHandler_0, new ConnectEventHandler(gClass.method_9));
					GClass39 gclass39_2 = gClass.gclass50_0.gclass39_0;
					gclass39_2.disconnectEventHandler_0 = (DisconnectEventHandler)Delegate.Combine(gclass39_2.disconnectEventHandler_0, new DisconnectEventHandler(gClass.method_10));
					GClass39 gclass39_3 = gClass.gclass50_0.gclass39_0;
					gclass39_3.quoteEventHandler_0 = (QuoteEventHandler)Delegate.Combine(gclass39_3.quoteEventHandler_0, new QuoteEventHandler(gClass.method_11));
					gClass.gclass50_0.string_4 = gClass.Host + Class439.smethod_0(-435406277) + gClass.int_1;
					gClass.gclass50_0.int_0 = (int)gClass.uint_0;
					gClass.gclass50_0.string_5 = gClass.string_6;
					gClass.gclass50_0.int_1 = gClass.int_0;
					gClass.gclass50_0.int_1 = gClass.int_0;
					gClass.gclass50_0.string_8 = gClass.string_4;
					gClass.gclass50_0.string_7 = AppDomain.CurrentDomain.BaseDirectory + Class439.smethod_0(-435289041);
					byte[] byte_ = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(gClass.Host + gClass.uint_0 + gClass.string_6 + gClass.int_0));
					gClass.gclass50_0.string_6 = AppDomain.CurrentDomain.BaseDirectory + Class439.smethod_0(-435289039) + smethod_0(byte_);
					gClass.gclass50_0.string_0 = gClass.string_0;
					gClass.gclass50_0.string_1 = gClass.string_1;
					gClass.gclass50_0.string_2 = gClass.string_2;
					gClass.gclass50_0.string_3 = gClass.string_3;
					new Thread(gClass.method_15).Start();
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

	public MT4ConnectionType mt4ConnectionType_0;

	public QuoteClient quoteClient_0;

	public OrderClient orderClient_0;

	public GClass50 gclass50_0;

	public int int_0 = 9101;

	public string string_0 = Class439.smethod_0(-435302813);

	public string string_1 = string.Empty;

	public string string_2 = string.Empty;

	public string string_3 = string.Empty;

	public string string_4 = Class439.smethod_0(-435340387);

	public string string_5 = string.Empty;

	public uint uint_0;

	public string string_6 = string.Empty;

	public string string_7 = string.Empty;

	public int int_1;

	public string string_8 = string.Empty;

	public double double_0;

	public double double_1;

	public double double_2;

	public double double_3;

	public bool bool_0;

	public int int_2;

	public bool bool_1;

	private System.Timers.Timer timer_0;

	private System.Timers.Timer timer_1;

	private string string_9;

	private FXSymbolList fxsymbolList_0;

	private List<GClass36> list_0 = new List<GClass36>();

	private List<string> list_1;

	private ConnectionStatus connectionStatus_0;

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private DateTime dateTime_0 = DateTime.MinValue;

	private bool bool_2;

	private DateTime dateTime_1 = DateTime.MinValue;

	public List<FXOrder> list_2 = new List<FXOrder>();

	private double double_4 = -2147483648.0;

	public GClass92 gclass92_0 = new GClass92();

	public string Host => string_7;

	public string SymbolsFilePath
	{
		[CompilerGenerated]
		get
		{
			return string_9;
		}
		[CompilerGenerated]
		set
		{
			string_9 = value;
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
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}

	public List<string> ConnectionLog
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

	public GClass28()
	{
		method_3();
	}

	public GClass28(uint uint_1, string string_10, string string_11, int int_3, string string_12)
	{
		uint_0 = uint_1;
		string_6 = string_10;
		method_0(string_11);
		int_1 = int_3;
		string_8 = string_12;
		method_3();
	}

	public void method_0(string string_10)
	{
		string_7 = string_10;
	}

	public DateTime method_1()
	{
		return dateTime_1;
	}

	public void method_2(DateTime dateTime_2)
	{
		dateTime_1 = dateTime_2;
	}

	public void method_3()
	{
		Status = ConnectionStatus.DISCONNECTED;
		SymbolsList = new FXSymbolList();
		ConnectionLog = new List<string>();
		timer_0 = new System.Timers.Timer(30000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		timer_1 = new System.Timers.Timer(1000.0);
		timer_1.AutoReset = true;
		timer_1.Elapsed += timer_1_Elapsed;
		timer_1.Enabled = false;
		if (File.Exists(SymbolsFilePath))
		{
			SymbolsList.LoadSymbolsListFromFile(SymbolsFilePath);
		}
	}

	private void timer_1_Elapsed(object sender, ElapsedEventArgs e)
	{
		int num = 10;
		int num2 = 20;
		try
		{
			if (list_2.Count == 0 || quoteClient_0 == null || !quoteClient_0.Connected)
			{
				return;
			}
			Order[] openedOrders = quoteClient_0.GetOpenedOrders();
			for (int i = 0; i < openedOrders.Length; i++)
			{
				Class254 @class = new Class254();
				@class.gclass28_0 = this;
				@class.int_0 = 0;
				while (@class.int_0 < list_2.Count)
				{
					if (Math.Abs((list_2[@class.int_0].CreationDate.AddSeconds(double_4) - openedOrders[i].OpenTime).TotalSeconds) <= (double)num && (DateTime.Now - list_2[@class.int_0].CreationDate).TotalSeconds >= (double)num2 && list_2[@class.int_0].Symbol == openedOrders[i].Symbol && list_2[@class.int_0].Volume == openedOrders[i].Lots && list_2[@class.int_0].Side == ((openedOrders[i].Type == Op.Sell) ? ordSide.SELL : ordSide.BUY))
					{
						FXOrder fXOrder = new FXOrder();
						fXOrder.ClientOrderId = list_2[@class.int_0].ClientOrderId;
						fXOrder.CreationDate = DateTime.Now;
						try
						{
							list_2.RemoveAll(@class.method_0);
						}
						catch
						{
						}
						fXOrder.ExchangeOrderId = openedOrders[i].Ticket.ToString();
						fXOrder.Symbol = openedOrders[i].Symbol;
						if (openedOrders[i].Type == Op.Sell)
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
						method_4(ConnectionLog, Class439.smethod_0(-435386702) + fXOrder.ToString() + Class439.smethod_0(-435289082));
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

	public void timer_0_Elapsed(object sender, ElapsedEventArgs e)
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

	private void method_4(List<string> list_3, string string_10)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		int num = 0;
		while (num < 3)
		{
			try
			{
				list_3.Insert(0, text + Class439.smethod_0(-435406247) + string_10);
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
			registryKey.SetValue(Class439.smethod_0(-435288089), string_5);
			registryKey.SetValue(Class439.smethod_0(-435275297), uint_0);
			// DPAPI-encrypted for this Windows user (as TradeLocker / DXtrade): the registry and its .reg backups no longer hold it in plain text.
			string protectedPassword = TradeLockerConnector.Protect(string_6);
			if (protectedPassword != null)
			{
				registryKey.SetValue(Class439.smethod_0(-435388141), protectedPassword);
			}
			registryKey.SetValue(Class439.smethod_0(-435306291), Host);
			registryKey.SetValue(Class439.smethod_0(-435305829), int_1);
			registryKey.SetValue(Class439.smethod_0(-435288075), string_8);
			registryKey.SetValue(Class439.smethod_0(-435412819), SymbolsFilePath);
			registryKey.SetValue(Class439.smethod_0(-435288101), double_0);
			registryKey.SetValue(Class439.smethod_0(-435288145), double_1);
			registryKey.SetValue(Class439.smethod_0(-435288144), double_2);
			registryKey.SetValue(Class439.smethod_0(-435288168), double_3);
			registryKey.SetValue(Class439.smethod_0(-435288217), bool_0);
			registryKey.SetValue(Class439.smethod_0(-435288242), int_2);
			registryKey.SetValue(Class439.smethod_0(-435288233), bool_1);
			registryKey.SetValue(Class439.smethod_0(-435305977), mt4ConnectionType_0);
			registryKey.SetValue(Class439.smethod_0(-435288263), int_0);
			registryKey.SetValue(Class439.smethod_0(-435288306), string_0);
			registryKey.SetValue(Class439.smethod_0(-435288290), string_1);
			registryKey.SetValue(Class439.smethod_0(-435288339), string_2);
			registryKey.SetValue(Class439.smethod_0(-435288334), string_3);
			registryKey.SetValue(Class439.smethod_0(-435288378), string_4);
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
			gclass92_0.method_0(AppKey + Class439.smethod_0(-435288406));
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
			string_5 = registryKey.GetValue(Class439.smethod_0(-435288089), string.Empty).ToString();
			uint_0 = uint.Parse(registryKey.GetValue(Class439.smethod_0(-435275297), Class439.smethod_0(-435408758)).ToString());
			string_6 = TradeLockerConnector.Unprotect(registryKey.GetValue(Class439.smethod_0(-435388141), string.Empty).ToString());
			method_0(registryKey.GetValue(Class439.smethod_0(-435306291), string.Empty).ToString());
			int_1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435305829), Class439.smethod_0(-435408758)).ToString());
			string_8 = registryKey.GetValue(Class439.smethod_0(-435288075), string.Empty).ToString();
			SymbolsFilePath = registryKey.GetValue(Class439.smethod_0(-435412819), string.Empty).ToString();
			double_0 = double.Parse(registryKey.GetValue(Class439.smethod_0(-435288101), Class439.smethod_0(-435408758)).ToString());
			double_1 = double.Parse(registryKey.GetValue(Class439.smethod_0(-435288145), Class439.smethod_0(-435408758)).ToString());
			double_2 = double.Parse(registryKey.GetValue(Class439.smethod_0(-435288144), Class439.smethod_0(-435408758)).ToString());
			double_3 = double.Parse(registryKey.GetValue(Class439.smethod_0(-435288168), Class439.smethod_0(-435408758)).ToString());
			bool_0 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435288217), Class439.smethod_0(-435413510)).ToString());
			int_2 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435288242), Class439.smethod_0(-435408758)).ToString());
			bool_1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435288233), Class439.smethod_0(-435413510)).ToString());
			mt4ConnectionType_0 = (MT4ConnectionType)Enum.Parse(typeof(MT4ConnectionType), registryKey.GetValue(Class439.smethod_0(-435305977), Class439.smethod_0(-435302880)).ToString());
			int_0 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435288263), Class439.smethod_0(-435288392)).ToString());
			string_0 = registryKey.GetValue(Class439.smethod_0(-435288306), Class439.smethod_0(-435302813)).ToString();
			string_1 = registryKey.GetValue(Class439.smethod_0(-435288290), string.Empty).ToString();
			string_2 = registryKey.GetValue(Class439.smethod_0(-435288339), string.Empty).ToString();
			string_3 = registryKey.GetValue(Class439.smethod_0(-435288334), string.Empty).ToString();
			string_4 = registryKey.GetValue(Class439.smethod_0(-435288378), string.Empty).ToString();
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
			gclass92_0.method_2(AppKey + Class439.smethod_0(-435288406));
		}
		catch (Exception)
		{
		}
	}

	private static string smethod_0(byte[] byte_0)
	{
		StringBuilder stringBuilder = new StringBuilder(byte_0.Length * 2);
		foreach (byte b2 in byte_0)
		{
			stringBuilder.Append(b2.ToString(Class439.smethod_0(-435389708)));
		}
		return stringBuilder.ToString();
	}

	public async Task Connect()
	{
		if (mt4ConnectionType_0 == MT4ConnectionType.Direct)
		{
			if (gclass92_0.enabled)
			{
				gclass92_0.method_3();
			}
			_ = string.Empty;
			try
			{
				foreach (GClass47 symbols in SymbolsList)
				{
					symbols.double_4 = 0.0;
					symbols.double_5 = 0.0;
				}
				method_4(ConnectionLog, Class439.smethod_0(-435406250) + Host + Class439.smethod_0(-435406277) + int_1);
				Status = ConnectionStatus.CONNECTING;
				quoteClient_0 = new QuoteClient((int)uint_0, string_6, Host, int_1);
				quoteClient_0.OnDisconnect += method_10;
				quoteClient_0.OnQuote += method_11;
				quoteClient_0.OnOrderUpdate += method_13;
				quoteClient_0.ConnectTimeout = 30000;
				GClass8.smethod_0();
				string text = Class439.smethod_0(-435288937);
				if (text != string.Empty)
				{
					quoteClient_0.LoginIdExPath = text;
				}
				quoteClient_0.Connect();
				int num = 0;
				while (quoteClient_0.ServerTime == DateTime.MinValue && num++ <= 100)
				{
					Thread.Sleep(10);
				}
				orderClient_0 = new OrderClient(quoteClient_0);
				orderClient_0.TradeTimeout = 90000;
				orderClient_0.OnOrderProgress += method_12;
				Status = ConnectionStatus.CONNECTED;
				method_4(ConnectionLog, Class439.smethod_0(-435405097));
				method_7();
				timer_0.Enabled = false;
				timer_1.Enabled = true;
			}
			catch (Exception ex)
			{
				Status = ConnectionStatus.BROKEN;
				method_4(ConnectionLog, Class439.smethod_0(-435288972) + ex.Message);
				Status = ConnectionStatus.BROKEN;
				timer_0.Enabled = true;
			}
			if (gdelegate5_0 != null)
			{
				gdelegate5_0(this, Status);
			}
		}
		if (mt4ConnectionType_0 == MT4ConnectionType.Terminal)
		{
			if (gclass50_0 != null)
			{
				gclass50_0.method_2();
			}
			gclass50_0 = new GClass50();
			GClass39 gclass39_ = gclass50_0.gclass39_0;
			gclass39_.connectEventHandler_0 = (ConnectEventHandler)Delegate.Combine(gclass39_.connectEventHandler_0, new ConnectEventHandler(method_9));
			GClass39 gclass39_2 = gclass50_0.gclass39_0;
			gclass39_2.disconnectEventHandler_0 = (DisconnectEventHandler)Delegate.Combine(gclass39_2.disconnectEventHandler_0, new DisconnectEventHandler(method_10));
			GClass39 gclass39_3 = gclass50_0.gclass39_0;
			gclass39_3.quoteEventHandler_0 = (QuoteEventHandler)Delegate.Combine(gclass39_3.quoteEventHandler_0, new QuoteEventHandler(method_11));
			gclass50_0.string_4 = Host + Class439.smethod_0(-435406277) + int_1;
			gclass50_0.int_0 = (int)uint_0;
			gclass50_0.string_5 = string_6;
			gclass50_0.int_1 = int_0;
			gclass50_0.int_1 = int_0;
			gclass50_0.string_8 = string_4;
			gclass50_0.string_7 = AppDomain.CurrentDomain.BaseDirectory + Class439.smethod_0(-435289041);
			byte[] byte_ = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(Host + uint_0 + string_6 + int_0));
			gclass50_0.string_6 = AppDomain.CurrentDomain.BaseDirectory + Class439.smethod_0(-435289039) + smethod_0(byte_);
			gclass50_0.string_0 = string_0;
			gclass50_0.string_1 = string_1;
			gclass50_0.string_2 = string_2;
			gclass50_0.string_3 = string_3;
			new Thread(method_15).Start();
		}
	}

	public async Task Disconnect()
	{
		try
		{
			list_2.Clear();
			timer_1.Enabled = false;
			if (mt4ConnectionType_0 == MT4ConnectionType.Direct)
			{
				timer_0.Enabled = false;
				Status = ConnectionStatus.DISCONNECTED;
				method_8();
				if (quoteClient_0 != null)
				{
					quoteClient_0.Disconnect();
				}
			}
			if (mt4ConnectionType_0 == MT4ConnectionType.Terminal)
			{
				gclass50_0.gclass39_0.bool_0 = false;
				gclass50_0.gclass79_0.bool_0 = false;
				WriteToLog(Class439.smethod_0(-435374618));
				Status = ConnectionStatus.DISCONNECTED;
				gclass50_0?.method_6();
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

	private PlacedType method_5(int int_3)
	{
		return int_3 switch
		{
			1 => PlacedType.Client, 
			2 => PlacedType.Dealer, 
			3 => PlacedType.Default, 
			4 => (PlacedType)16, 
			5 => PlacedType.Expert, 
			_ => PlacedType.Client, 
		};
	}

	public bool SendOrder(FXOrder Order)
	{
		Op op = Op.Buy;
		if (Order.Side == ordSide.SELL)
		{
			op = Op.Sell;
		}
		double volume = Math.Round(Order.Volume, 2);
		LastOrderSendTime = DateTime.Now;
		string text = Class439.smethod_0(-435275165);
		try
		{
			if (mt4ConnectionType_0 == MT4ConnectionType.Direct)
			{
				if (gclass92_0.enabled)
				{
					orderClient_0.PlacedType = method_5(gclass92_0.method_4());
					if (orderClient_0.PlacedType == PlacedType.Dealer)
					{
						Order.Magic = gclass92_0.ExpertId;
					}
				}
				text = orderClient_0.PlacedType.ToString();
				Order.ClientOrderId = orderClient_0.OrderSendAsync(Order.Symbol, op, volume, Order.RequestedPrice, (int)Order.Slippage, Order.RealStopLoss, Order.RealTakeProfit, Order.Comment, Order.Magic, default(DateTime)).ToString();
			}
			if (mt4ConnectionType_0 == MT4ConnectionType.Terminal)
			{
				Order.ClientOrderId = gclass50_0.gclass79_0.method_0(Order.Symbol, op, volume, Order.RequestedPrice, (int)Order.Slippage, 0.0, 0.0, Order.Comment, Order.Magic, default(DateTime)).ToString();
			}
		}
		catch (Exception ex)
		{
			method_4(ConnectionLog, Class439.smethod_0(-435288393) + ex.Message);
			return false;
		}
		list_2.Add(new FXOrder(Order));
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
		method_4(ConnectionLog, stringBuilder.ToString());
		return true;
	}

	public bool CloseOrder(FXOrder Order)
	{
		LastOrderSendTime = DateTime.Now;
		double volume = Math.Round(Order.Volume, 2);
		try
		{
			if (mt4ConnectionType_0 == MT4ConnectionType.Direct)
			{
				Order.ClientOrderId = orderClient_0.OrderCloseAsync(Order.Symbol, int.Parse(Order.ExchangeOrderId), volume, Order.RequestedPrice, (int)Order.Slippage).ToString();
			}
			if (mt4ConnectionType_0 == MT4ConnectionType.Terminal)
			{
				Order.ClientOrderId = gclass50_0.gclass79_0.method_2(Order.Symbol, int.Parse(Order.ExchangeOrderId), volume, Order.RequestedPrice, (int)Order.Slippage).ToString();
			}
		}
		catch (Exception ex)
		{
			method_4(ConnectionLog, Class439.smethod_0(-435288488) + ex.Message);
			return false;
		}
		StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435288513));
		stringBuilder.Append(Order.ExchangeOrderId.ToString());
		stringBuilder.Append(Class439.smethod_0(-435288573));
		stringBuilder.Append(Order.ClientOrderId);
		stringBuilder.Append(Class439.smethod_0(-435288554));
		stringBuilder.Append(Order.RequestedPrice.ToString(Class439.smethod_0(-435410649)));
		method_4(ConnectionLog, stringBuilder.ToString());
		return true;
	}

	public bool CloseOrderPart(FXOrder Order, double volume)
	{
		double volume2 = Math.Round(volume, 2);
		try
		{
			if (mt4ConnectionType_0 == MT4ConnectionType.Direct)
			{
				Order.ClientOrderId = orderClient_0.OrderCloseAsync(Order.Symbol, int.Parse(Order.ExchangeOrderId), volume2, Order.RequestedPrice, (int)Order.Slippage).ToString();
			}
			if (mt4ConnectionType_0 == MT4ConnectionType.Terminal)
			{
				Order.ClientOrderId = gclass50_0.gclass79_0.method_2(Order.Symbol, int.Parse(Order.ExchangeOrderId), volume2, Order.RequestedPrice, (int)Order.Slippage).ToString();
			}
		}
		catch (Exception ex)
		{
			method_4(ConnectionLog, Class439.smethod_0(-435287557) + ex.Message);
			return false;
		}
		FXOrder fXOrder = new FXOrder(Order);
		fXOrder.Volume = volume;
		list_2.Add(fXOrder);
		StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435287594));
		stringBuilder.Append(volume2.ToString(Class439.smethod_0(-435391441)));
		stringBuilder.Append(Class439.smethod_0(-435287645));
		stringBuilder.Append(Order.ExchangeOrderId.ToString());
		stringBuilder.Append(Class439.smethod_0(-435288573));
		stringBuilder.Append(Order.ClientOrderId);
		stringBuilder.Append(Class439.smethod_0(-435288554));
		stringBuilder.Append(Order.RequestedPrice.ToString(Class439.smethod_0(-435410649)));
		method_4(ConnectionLog, stringBuilder.ToString());
		return true;
	}

	public string method_6(FXOrder fxorder_0, double double_5)
	{
		try
		{
			if (mt4ConnectionType_0 == MT4ConnectionType.Direct)
			{
				fxorder_0.ClientOrderId = orderClient_0.OrderModifyAsync(int.Parse(fxorder_0.ExchangeOrderId), fxorder_0.Symbol, (fxorder_0.Side != 0) ? Op.Sell : Op.Buy, fxorder_0.Volume, fxorder_0.FillPrice, double_5, 0.0, default(DateTime)).ToString();
			}
		}
		catch (Exception ex)
		{
			fxorder_0.Manual = false;
			fxorder_0.ClientOrderId = string.Empty;
			WriteToLog(Class439.smethod_0(-435287672) + fxorder_0.ToString() + Class439.smethod_0(-435289969) + ex.Message);
			return string.Empty;
		}
		WriteToLog(Class439.smethod_0(-435287698) + fxorder_0.ToString() + Class439.smethod_0(-435287735) + double_5.ToString(Class439.smethod_0(-435410649)));
		return fxorder_0.ClientOrderId;
	}

	private void method_7()
	{
		foreach (GClass47 symbols in SymbolsList)
		{
			try
			{
				if (mt4ConnectionType_0 == MT4ConnectionType.Direct && quoteClient_0.Symbols.Contains(symbols.Name))
				{
					quoteClient_0.Subscribe(symbols.Name);
				}
				if (mt4ConnectionType_0 == MT4ConnectionType.Terminal)
				{
					gclass50_0.list_0.Add(symbols.Name);
				}
			}
			catch (Exception ex)
			{
				WriteToLog(Class439.smethod_0(-435287721) + symbols.Name + Class439.smethod_0(-435287746) + ex.Message);
			}
		}
		if (mt4ConnectionType_0 == MT4ConnectionType.Terminal)
		{
			gclass50_0.method_12();
		}
	}

	private void method_8()
	{
		if (mt4ConnectionType_0 == MT4ConnectionType.Terminal || quoteClient_0 == null)
		{
			return;
		}
		foreach (GClass47 symbols in SymbolsList)
		{
			try
			{
				quoteClient_0.Unsubscribe(symbols.Name);
			}
			catch (Exception ex)
			{
				method_4(ConnectionLog, Class439.smethod_0(-435287781) + symbols.Name + Class439.smethod_0(-435287746) + ex.Message);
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

	private void method_9(object sender, ConnectEventArgs e)
	{
		if (e.Exception != null)
		{
			method_4(ConnectionLog, Class439.smethod_0(-435287833) + e.Exception.Message);
			return;
		}
		method_4(ConnectionLog, Class439.smethod_0(-435287869));
		timer_0.Enabled = false;
		Status = ConnectionStatus.CONNECTED;
		method_2(DateTime.Now);
	}

	private void method_10(object sender, DisconnectEventArgs e)
	{
		method_4(ConnectionLog, Class439.smethod_0(-435287890));
		timer_1.Enabled = false;
		if (Status != ConnectionStatus.DISCONNECTED)
		{
			Status = ConnectionStatus.BROKEN;
			timer_0.Enabled = true;
			if (gdelegate5_0 != null)
			{
				gdelegate5_0(this, Status);
			}
		}
		else if (Status == ConnectionStatus.DISCONNECTED)
		{
			timer_0.Enabled = false;
		}
	}

	private void method_11(object sender, QuoteEventArgs e)
	{
		if (mt4ConnectionType_0 == MT4ConnectionType.Direct)
		{
			if (double_4 == -2147483648.0)
			{
				double_4 = (quoteClient_0.ServerTime - DateTime.Now).TotalSeconds;
			}
		}
		else
		{
			double_4 = gclass50_0.gclass39_0.timeSpan_0.TotalSeconds;
		}
		foreach (GClass47 symbols in SymbolsList)
		{
			if (e.Symbol == symbols.Name)
			{
				double num = symbols.double_4;
				double double_ = symbols.double_5;
				symbols.double_4 = e.Bid;
				symbols.double_5 = e.Ask;
				symbols.dateTime_1 = DateTime.Now;
				symbols.dateTime_0 = DateTime.Now;
				double num2 = Math.Pow(10.0, -symbols.NumDigits - 1);
				if (!(Math.Abs(symbols.double_4 - num) > num2) && !(Math.Abs(symbols.double_5 - double_) > num2))
				{
					break;
				}
				gdelegate2_0?.Invoke(this, symbols);
			}
		}
	}

	private void method_12(object sender, OrderProgressEventArgs e)
	{
		Class253 @class = new Class253();
		@class.orderProgressEventArgs_0 = e;
		FXOrder fXOrder = new FXOrder();
		fXOrder.ClientOrderId = @class.orderProgressEventArgs_0.TempID.ToString();
		fXOrder.CreationDate = DateTime.Now;
		FXOrder fXOrder2 = list_2.FirstOrDefault(@class.method_0);
		try
		{
			if (@class.orderProgressEventArgs_0.Exception == null)
			{
				list_2.RemoveAll(@class.method_1);
			}
		}
		catch
		{
		}
		if (@class.orderProgressEventArgs_0.Exception != null)
		{
			fXOrder.Status = ordStatus.REJECTED;
			fXOrder.Comment = @class.orderProgressEventArgs_0.Exception.Message;
			method_4(ConnectionLog, Class439.smethod_0(-435287924) + fXOrder.ClientOrderId + Class439.smethod_0(-435287919) + fXOrder.Comment);
			if (@class.orderProgressEventArgs_0.Exception.Message.IndexOf(Class439.smethod_0(-435287989)) < 0 && @class.orderProgressEventArgs_0.Exception.Message.IndexOf(Class439.smethod_0(-435287978)) < 0 && @class.orderProgressEventArgs_0.Exception.Message.IndexOf(Class439.smethod_0(-435288056)) < 0 && @class.orderProgressEventArgs_0.Exception.Message.IndexOf(Class439.smethod_0(-435324540)) < 0)
			{
				list_2.RemoveAll(@class.method_2);
			}
			else
			{
				method_4(ConnectionLog, Class439.smethod_0(-435287045));
				try
				{
					Status = ConnectionStatus.BROKEN;
					if (gdelegate5_0 != null)
					{
						gdelegate5_0(this, Status);
					}
					if (quoteClient_0 != null)
					{
						quoteClient_0.Disconnect();
					}
				}
				catch (Exception)
				{
				}
			}
		}
		else
		{
			if (@class.orderProgressEventArgs_0.Order == null)
			{
				return;
			}
			fXOrder.ExchangeOrderId = @class.orderProgressEventArgs_0.Order.Ticket.ToString();
			fXOrder.Symbol = @class.orderProgressEventArgs_0.Order.Symbol;
			fXOrder.CreationDate = DateTime.Now;
			fXOrder.Volume = @class.orderProgressEventArgs_0.Order.Lots;
			if (@class.orderProgressEventArgs_0.Type == ProgressType.Closed)
			{
				if (@class.orderProgressEventArgs_0.Order.Type == Op.Buy)
				{
					fXOrder.Side = ordSide.SELL;
				}
				else
				{
					fXOrder.Side = ordSide.BUY;
				}
				fXOrder.FillPrice = @class.orderProgressEventArgs_0.Order.ClosePrice;
				fXOrder.Status = ordStatus.FILLED;
				fXOrder.Volume = @class.orderProgressEventArgs_0.Order.Lots;
				fXOrder.FilledQty = @class.orderProgressEventArgs_0.Order.Lots;
				fXOrder.Comment = @class.orderProgressEventArgs_0.Order.Comment;
				fXOrder.Profit = @class.orderProgressEventArgs_0.Order.Profit;
				fXOrder.Comission = @class.orderProgressEventArgs_0.Order.Commission;
				method_4(ConnectionLog, Class439.smethod_0(-435386702) + fXOrder.ToString() + Class439.smethod_0(-435306658) + @class.orderProgressEventArgs_0.Order.ClosePrice + Class439.smethod_0(-435287077) + @class.orderProgressEventArgs_0.Order.Profit.ToString(Class439.smethod_0(-435391441)));
			}
			else if (@class.orderProgressEventArgs_0.Type == ProgressType.Opened)
			{
				if (@class.orderProgressEventArgs_0.Order.Type == Op.Sell)
				{
					fXOrder.Side = ordSide.SELL;
				}
				else
				{
					fXOrder.Side = ordSide.BUY;
				}
				fXOrder.FillPrice = @class.orderProgressEventArgs_0.Order.OpenPrice;
				fXOrder.Status = ordStatus.FILLED;
				fXOrder.Volume = @class.orderProgressEventArgs_0.Order.Lots;
				fXOrder.FilledQty = @class.orderProgressEventArgs_0.Order.Lots;
				fXOrder.Comission = @class.orderProgressEventArgs_0.Order.Commission;
				fXOrder.Comment = @class.orderProgressEventArgs_0.Order.Comment;
				fXOrder.RealStopLoss = @class.orderProgressEventArgs_0.Order.StopLoss;
				fXOrder.RealTakeProfit = @class.orderProgressEventArgs_0.Order.TakeProfit;
				method_4(ConnectionLog, Class439.smethod_0(-435386702) + fXOrder.ToString() + Class439.smethod_0(-435325305));
			}
			else if (@class.orderProgressEventArgs_0.Type != 0 && @class.orderProgressEventArgs_0.Type != ProgressType.Timeout)
			{
				if (@class.orderProgressEventArgs_0.Type == ProgressType.Modified)
				{
					if (@class.orderProgressEventArgs_0.Order.Type == Op.Sell)
					{
						fXOrder.Side = ordSide.SELL;
					}
					else
					{
						fXOrder.Side = ordSide.BUY;
					}
					fXOrder.FillPrice = @class.orderProgressEventArgs_0.Order.OpenPrice;
					fXOrder.Status = ordStatus.MODIFIED;
					fXOrder.Volume = @class.orderProgressEventArgs_0.Order.Lots;
					fXOrder.FilledQty = @class.orderProgressEventArgs_0.Order.Lots;
					fXOrder.Comission = @class.orderProgressEventArgs_0.Order.Commission;
					fXOrder.Comment = @class.orderProgressEventArgs_0.Order.Comment;
					fXOrder.StopPrice = @class.orderProgressEventArgs_0.Order.StopLoss;
					fXOrder.LimitPrice = @class.orderProgressEventArgs_0.Order.TakeProfit;
					fXOrder.APIclientId = @class.orderProgressEventArgs_0.TempID.ToString();
					if (fXOrder2 != null && @class.orderProgressEventArgs_0.Order.ClosePrice != 0.0)
					{
						if (@class.orderProgressEventArgs_0.Order.Type == Op.Buy)
						{
							fXOrder.Side = ordSide.SELL;
						}
						else
						{
							fXOrder.Side = ordSide.BUY;
						}
						fXOrder.FillPrice = @class.orderProgressEventArgs_0.Order.ClosePrice;
						fXOrder.Status = ordStatus.FILLED;
						fXOrder.Volume = fXOrder2.Volume;
						fXOrder.FilledQty = fXOrder2.Volume;
						fXOrder.Comment = @class.orderProgressEventArgs_0.Order.Comment;
						fXOrder.Profit = @class.orderProgressEventArgs_0.Order.Profit;
						fXOrder.Comission = @class.orderProgressEventArgs_0.Order.Commission;
						method_4(ConnectionLog, fXOrder2.Volume + Class439.smethod_0(-435287128) + fXOrder.ToString() + Class439.smethod_0(-435306658) + @class.orderProgressEventArgs_0.Order.ClosePrice + Class439.smethod_0(-435287077) + @class.orderProgressEventArgs_0.Order.Profit.ToString(Class439.smethod_0(-435391441)));
					}
					else
					{
						method_4(ConnectionLog, Class439.smethod_0(-435364139) + fXOrder.ExchangeOrderId + Class439.smethod_0(-435287118) + @class.orderProgressEventArgs_0.Order.StopLoss.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435287143) + @class.orderProgressEventArgs_0.Order.TakeProfit.ToString(Class439.smethod_0(-435410750)));
					}
				}
			}
			else
			{
				method_4(ConnectionLog, Class439.smethod_0(-435364139) + fXOrder.ExchangeOrderId + Class439.smethod_0(-435324885));
				fXOrder.Status = ordStatus.REJECTED;
				fXOrder.Comment = @class.orderProgressEventArgs_0.Order.Comment;
			}
		}
		gdelegate7_0?.Invoke(this, fXOrder);
	}

	private void method_13(object sender, OrderUpdateEventArgs e)
	{
		if (e.Action == UpdateAction.PositionClose && !(e.Order.StopLoss < 0.01) && ((e.Order.Type == Op.Buy && e.Order.ClosePrice <= e.Order.StopLoss) || (e.Order.Type == Op.Sell && e.Order.ClosePrice >= e.Order.StopLoss)))
		{
			FXOrder fXOrder = new FXOrder();
			fXOrder.ClientOrderId = string.Empty;
			fXOrder.CreationDate = DateTime.Now;
			if (e.Order.Type == Op.Sell)
			{
				fXOrder.Side = ordSide.SELL;
			}
			else
			{
				fXOrder.Side = ordSide.BUY;
			}
			fXOrder.ExchangeOrderId = e.Order.Ticket.ToString();
			fXOrder.FillPrice = e.Order.ClosePrice;
			fXOrder.Status = ordStatus.CLOSED_BY_SL;
			fXOrder.Volume = e.Order.Lots;
			fXOrder.FilledQty = e.Order.Lots;
			fXOrder.Comission = e.Order.Commission;
			fXOrder.Comment = e.Order.Comment;
			fXOrder.StopPrice = e.Order.StopLoss;
			fXOrder.LimitPrice = e.Order.TakeProfit;
			fXOrder.Profit = e.Order.Profit;
			method_4(ConnectionLog, Class439.smethod_0(-435364139) + fXOrder.ExchangeOrderId + Class439.smethod_0(-435287190) + e.Order.ClosePrice.ToString(Class439.smethod_0(-435410750)));
			gdelegate7_0?.Invoke(this, fXOrder);
		}
	}

	public double method_14(double double_5, string string_10)
	{
		double num = double_5;
		try
		{
			ConGroupSec symbolGroupParams = quoteClient_0.GetSymbolGroupParams(string_10);
			double num2 = (double)symbolGroupParams.lot_step / 100.0;
			double num3 = (double)symbolGroupParams.lot_min / 100.0;
			double num4 = (double)symbolGroupParams.lot_max / 100.0;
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
			ConGroupSec symbolGroupParams = quoteClient_0.GetSymbolGroupParams(symbol);
			if (symbolGroupParams.lot_step <= 0)
			{
				return false;
			}
			step = (double)symbolGroupParams.lot_step / 100.0;
			min = (double)symbolGroupParams.lot_min / 100.0;
			max = (double)symbolGroupParams.lot_max / 100.0;
			return true;
		}
		catch
		{
			return false;
		}
	}

	public void SubcribeSymbol(string SymbName)
	{
	}

	public void UnsubcribeSymbol(string SymbName)
	{
	}

	public bool CancelOrder(FXOrder Order)
	{
		return true;
	}

	public double GetBalance()
	{
		try
		{
			if (mt4ConnectionType_0 == MT4ConnectionType.Direct && quoteClient_0 != null && quoteClient_0.Connected)
			{
				return quoteClient_0.AccountBalance + quoteClient_0.AccountCredit;
			}
			if (mt4ConnectionType_0 == MT4ConnectionType.Terminal && gclass50_0 != null && gclass50_0.gclass39_0 != null && gclass50_0.gclass39_0.bool_0)
			{
				return gclass50_0.gclass39_0.double_0;
			}
		}
		catch
		{
			return 0.0;
		}
		return 0.0;
	}

	public double GetEquity()
	{
		try
		{
			if (mt4ConnectionType_0 == MT4ConnectionType.Direct && quoteClient_0 != null && quoteClient_0.Connected)
			{
				return quoteClient_0.AccountEquity + quoteClient_0.AccountCredit;
			}
			if (mt4ConnectionType_0 == MT4ConnectionType.Terminal && gclass50_0 != null && gclass50_0.gclass39_0 != null && gclass50_0.gclass39_0.bool_0)
			{
				return gclass50_0.gclass39_0.double_1;
			}
		}
		catch
		{
			return 0.0;
		}
		return 0.0;
	}

	public double GetMargin()
	{
		try
		{
			if (mt4ConnectionType_0 == MT4ConnectionType.Direct && quoteClient_0 != null && quoteClient_0.Connected)
			{
				return quoteClient_0.AccountMargin;
			}
			if (mt4ConnectionType_0 == MT4ConnectionType.Terminal && gclass50_0 != null && gclass50_0.gclass39_0 != null && gclass50_0.gclass39_0.bool_0)
			{
				return gclass50_0.gclass39_0.double_2;
			}
		}
		catch
		{
			return 0.0;
		}
		return 0.0;
	}

	public double GetLeverage()
	{
		try
		{
			if (mt4ConnectionType_0 == MT4ConnectionType.Direct && quoteClient_0 != null && quoteClient_0.Connected)
			{
				return quoteClient_0.AccountLeverage;
			}
			if (mt4ConnectionType_0 == MT4ConnectionType.Terminal && gclass50_0 != null && gclass50_0.gclass39_0 != null && gclass50_0.gclass39_0.bool_0)
			{
				return gclass50_0.gclass39_0.double_3;
			}
		}
		catch
		{
			return 0.0;
		}
		return 0.0;
	}

	private void method_15()
	{
		gclass50_0.method_5();
		while (!gclass50_0.gclass39_0.bool_0)
		{
			Thread.Sleep(100);
		}
		WriteToLog(Class439.smethod_0(-435287224));
		WriteToLog(Class439.smethod_0(-435287251));
		int num = 0;
		while (gclass50_0.gclass39_0.timeSpan_0 == TimeSpan.MinValue && num++ <= 100)
		{
			Thread.Sleep(10);
		}
		GClass79 gclass79_ = gclass50_0.gclass79_0;
		gclass79_.orderProgressEventHandler_0 = (OrderProgressEventHandler)Delegate.Combine(gclass79_.orderProgressEventHandler_0, new OrderProgressEventHandler(method_12));
		while (!gclass50_0.gclass79_0.bool_0)
		{
			Thread.Sleep(100);
		}
		method_7();
		WriteToLog(Class439.smethod_0(-435287284));
		if (gdelegate5_0 != null)
		{
			gdelegate5_0(this, ConnectionStatus.CONNECTED);
		}
	}
}
