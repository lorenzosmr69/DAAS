using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CryptoConnectors;
using FXCommonObjects;
using Microsoft.Win32;

internal sealed class Class485 : GInterface0
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct102 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class485 class485_0;

		public FXOrder fxorder_0;

		private TaskAwaiter<bool> taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			try
			{
				TaskAwaiter<bool> awaiter;
				if (num != 0)
				{
					awaiter = Task.Run((Func<bool>)new Class487
					{
						class485_0 = class485_0,
						fxorder_0 = fxorder_0
					}.method_0).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = 0;
						int_0 = 0;
						taskAwaiter_0 = awaiter;
						asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = taskAwaiter_0;
					taskAwaiter_0 = default(TaskAwaiter<bool>);
					num = -1;
					int_0 = -1;
				}
				awaiter.GetResult();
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

	private sealed class Class486
	{
		public Class485 class485_0;

		public List<string> list_0;

		public Dictionary<string, string> dictionary_0;

		internal void method_0()
		{
			try
			{
				(class485_0.object_0 as GInterface2).imethod_38(list_0, dictionary_0);
			}
			catch (Exception)
			{
				return;
			}
			class485_0.gdelegate4_0?.Invoke(class485_0, dictionary_0);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct103 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class485 class485_0;

		private void MoveNext()
		{
			Class485 @class = class485_0;
			try
			{
				@class.Status = ConnectionStatus.DISCONNECTED;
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

	private sealed class Class487
	{
		public Class485 class485_0;

		public FXOrder fxorder_0;

		internal bool method_0()
		{
			return class485_0.method_38(fxorder_0);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct104 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class485 class485_0;

		private void MoveNext()
		{
			Class485 @class = class485_0;
			try
			{
				@class.Status = ConnectionStatus.CONNECTED;
				(@class.object_0 as GInterface2).imethod_15(@class.method_12());
				if (@class.method_17() == SessionQualifier.QUOTE)
				{
					@class.thread_0 = new Thread(@class.method_35);
				}
				if (@class.method_17() == SessionQualifier.TRADE)
				{
					@class.thread_0 = new Thread(@class.method_36);
				}
				@class.thread_0.Start();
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

	private sealed class Class488
	{
		public Class485 class485_0;

		public List<GClass74> list_0;

		public List<string> list_1;

		internal void method_0()
		{
			if ((class485_0.object_0 as GInterface2).imethod_39(list_0, list_1))
			{
				class485_0.gdelegate6_0?.Invoke(class485_0, list_0);
			}
		}
	}

	private int int_0 = 1500;

	private string string_0 = string.Empty;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private string string_3 = string.Empty;

	private int int_1 = 1;

	private bool bool_0;

	private WebAPIProvider webAPIProvider_0;

	public object object_0;

	private SessionQualifier sessionQualifier_0;

	private Thread thread_0;

	private bool bool_1;

	private int int_2;

	private int int_3;

	private DateTime dateTime_0 = DateTime.MinValue;

	private bool bool_2;

	private List<GClass36> list_0 = new List<GClass36>();

	private string string_4;

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private GDelegate4 gdelegate4_0;

	private GDelegate6 gdelegate6_0;

	public string Host => method_2();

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

	public ConnectionStatus Status
	{
		get
		{
			if (object_0 != null && object_0 is GInterface2)
			{
				return (object_0 as GInterface2).imethod_16();
			}
			return ConnectionStatus.CONNECTED;
		}
		set
		{
			if (object_0 != null && object_0 is GInterface2)
			{
				(object_0 as GInterface2).imethod_17(value);
			}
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
		get
		{
			if (object_0 != null && object_0 is GInterface2)
			{
				return (object_0 as GInterface2).imethod_20();
			}
			return null;
		}
		set
		{
			if (object_0 != null && object_0 is GInterface2)
			{
				(object_0 as GInterface2).imethod_21(value);
			}
		}
	}

	public List<string> ConnectionLog
	{
		get
		{
			if (object_0 != null && object_0 is GInterface2)
			{
				return (object_0 as GInterface2).imethod_22();
			}
			return null;
		}
		set
		{
			if (object_0 != null && object_0 is GInterface2)
			{
				(object_0 as GInterface2).imethod_23(value);
			}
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

	public Class485(WebAPIProvider webAPIProvider_1, SessionQualifier sessionQualifier_1, int int_4, string string_5, string string_6, string string_7, int int_5 = 1, bool bool_3 = false)
	{
		method_16(webAPIProvider_1);
		method_18(sessionQualifier_1);
		method_1(int_4);
		method_5(string_5);
		method_7(string_6);
		method_9(string_7);
		method_11(int_5);
		method_13(bool_3);
		method_29();
	}

	public Class485()
	{
	}

	public int method_0()
	{
		return int_0;
	}

	public void method_1(int int_4)
	{
		int_0 = int_4;
	}

	public string method_2()
	{
		return string_0;
	}

	public void method_3(string string_5)
	{
		string_0 = string_5;
	}

	public string method_4()
	{
		return string_1;
	}

	public void method_5(string string_5)
	{
		string_1 = string_5;
	}

	public string method_6()
	{
		return string_2;
	}

	public void method_7(string string_5)
	{
		string_2 = string_5;
	}

	public string method_8()
	{
		return string_3;
	}

	public void method_9(string string_5)
	{
		string_3 = string_5;
	}

	public int method_10()
	{
		return int_1;
	}

	public void method_11(int int_4)
	{
		int_1 = int_4;
	}

	public bool method_12()
	{
		return bool_0;
	}

	public void method_13(bool bool_3)
	{
		bool_0 = bool_3;
	}

	public void method_14(string string_5)
	{
	}

	public WebAPIProvider method_15()
	{
		return webAPIProvider_0;
	}

	public void method_16(WebAPIProvider webAPIProvider_1)
	{
		webAPIProvider_0 = webAPIProvider_1;
	}

	public SessionQualifier method_17()
	{
		return sessionQualifier_0;
	}

	public void method_18(SessionQualifier sessionQualifier_1)
	{
		sessionQualifier_0 = sessionQualifier_1;
	}

	public bool method_19()
	{
		return bool_1;
	}

	public void method_20(bool bool_3)
	{
		bool_1 = bool_3;
	}

	public int method_21()
	{
		return int_2;
	}

	public void method_22(int int_4)
	{
		int_2 = int_4;
	}

	public int method_23()
	{
		return int_3;
	}

	public void method_24(int int_4)
	{
		int_3 = int_4;
	}

	public void method_25(GDelegate4 gdelegate4_1)
	{
		GDelegate4 gDelegate = gdelegate4_0;
		GDelegate4 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate4 value = (GDelegate4)Delegate.Combine(gDelegate2, gdelegate4_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate4_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	public void method_26(GDelegate4 gdelegate4_1)
	{
		GDelegate4 gDelegate = gdelegate4_0;
		GDelegate4 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate4 value = (GDelegate4)Delegate.Remove(gDelegate2, gdelegate4_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate4_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	public void method_27(GDelegate6 gdelegate6_1)
	{
		GDelegate6 gDelegate = gdelegate6_0;
		GDelegate6 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate6 value = (GDelegate6)Delegate.Combine(gDelegate2, gdelegate6_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate6_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	public void method_28(GDelegate6 gdelegate6_1)
	{
		GDelegate6 gDelegate = gdelegate6_0;
		GDelegate6 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate6 value = (GDelegate6)Delegate.Remove(gDelegate2, gdelegate6_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate6_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	public void method_29()
	{
		switch (method_15())
		{
		case WebAPIProvider.BINANCE:
			object_0 = new Class528();
			break;
		case WebAPIProvider.BINANCE_USDT_FUTURES:
			object_0 = new Class166();
			break;
		case WebAPIProvider.BINANCE_TR:
			object_0 = new Class321();
			break;
		case WebAPIProvider.BITBANK:
			object_0 = new Class453();
			break;
		case WebAPIProvider.BITFINEX_V1:
		case WebAPIProvider.BITFINEX_V2:
			object_0 = new Class374();
			break;
		case WebAPIProvider.BITFLYER:
			object_0 = new Class241();
			break;
		case WebAPIProvider.BITMEX:
			object_0 = new Class104();
			break;
		case WebAPIProvider.BITTREX:
			object_0 = new Class344();
			break;
		case WebAPIProvider.BITSTAMP:
			object_0 = new Class519();
			break;
		case WebAPIProvider.BTC_ALPHA:
			object_0 = new Class110();
			break;
		case WebAPIProvider.BTCTURK:
			object_0 = new Class477();
			break;
		case WebAPIProvider.BYBIT:
			object_0 = new Class413();
			break;
		case WebAPIProvider.BYBIT_USDT_PERPERTUAL:
			object_0 = new Class263();
			break;
		case WebAPIProvider.COINMETRO:
			object_0 = new Class542();
			break;
		case WebAPIProvider.CEX_IO:
			object_0 = new Class130();
			break;
		case WebAPIProvider.CRYPTO_COM:
			object_0 = new Class193();
			break;
		case WebAPIProvider.DERIBIT:
			object_0 = new Class294();
			break;
		case WebAPIProvider.EXMO:
			object_0 = new Class136();
			break;
		case WebAPIProvider.FTX:
			object_0 = new Class546();
			break;
		case WebAPIProvider.GATE_IO_FUTURES:
			object_0 = new Class446();
			break;
		case WebAPIProvider.GDAX:
			object_0 = new Class371();
			break;
		case WebAPIProvider.GMOCOIN:
			object_0 = new Class315();
			break;
		case WebAPIProvider.HITBTC:
			object_0 = new Class98();
			break;
		case WebAPIProvider.HUOBI:
			object_0 = new Class513();
			break;
		case WebAPIProvider.HUOBI_SWAP:
			object_0 = new Class358();
			break;
		case WebAPIProvider.HUOBI_USDT_SWAP:
			object_0 = new Class197();
			break;
		case WebAPIProvider.INDEPENDENTRESERVE:
			object_0 = new Class493();
			break;
		case WebAPIProvider.KRAKEN:
			object_0 = new Class427();
			break;
		case WebAPIProvider.KRAKEN_FUTURES:
			object_0 = new Class419();
			break;
		case WebAPIProvider.KUKOIN_FUTURES:
			object_0 = new Class304();
			break;
		case WebAPIProvider.MEXC:
			object_0 = new Class555();
			break;
		case WebAPIProvider.NEXO:
			object_0 = new Class158();
			break;
		case WebAPIProvider.OKEX_V5:
			object_0 = new Class233();
			break;
		case WebAPIProvider.POLONIEX:
			object_0 = new Class508();
			break;
		case WebAPIProvider.POLONIEX_FUTURES:
			object_0 = new Class1();
			break;
		case WebAPIProvider.SFOX:
			object_0 = new Class176();
			break;
		case WebAPIProvider.TRADESATOSHI:
			object_0 = new Class459();
			break;
		case WebAPIProvider.YOBIT:
			object_0 = new Class387();
			break;
		}
		(object_0 as GInterface2).imethod_19(method_17());
		(object_0 as GInterface2).imethod_1(method_0());
		(object_0 as GInterface2).imethod_5(method_4());
		(object_0 as GInterface2).imethod_7(method_6());
		(object_0 as GInterface2).imethod_9(method_8());
		(object_0 as GInterface2).imethod_11(method_10());
		(object_0 as GInterface2).imethod_15(method_12());
		(object_0 as GInterface2).imethod_32();
		method_31();
	}

	public void method_30()
	{
		if (object_0 != null)
		{
			(object_0 as GInterface2).imethod_19(method_17());
			(object_0 as GInterface2).imethod_1(method_0());
			(object_0 as GInterface2).imethod_5(method_4());
			(object_0 as GInterface2).imethod_7(method_6());
			(object_0 as GInterface2).imethod_9(method_8());
			(object_0 as GInterface2).imethod_11(method_10());
			(object_0 as GInterface2).imethod_15(method_12());
		}
	}

	private void method_31()
	{
		(object_0 as GInterface2).imethod_30(method_32);
		(object_0 as GInterface2).imethod_26(method_33);
		(object_0 as GInterface2).imethod_28(method_34);
	}

	public void method_32(object object_1, ConnectionStatus connectionStatus_0)
	{
		gdelegate5_0?.Invoke(this, connectionStatus_0);
	}

	public void method_33(object object_1, GClass47 gclass47_0)
	{
		gdelegate2_0?.Invoke(this, gclass47_0);
	}

	public void method_34(object object_1, FXOrder fxorder_0)
	{
		gdelegate7_0?.Invoke(this, fxorder_0);
	}

	public void WriteToLog(string message)
	{
		try
		{
			string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
			ConnectionLog.Insert(0, text + Class439.smethod_0(-435406247) + message);
		}
		catch (Exception)
		{
		}
	}

	public void method_35()
	{
		if (object_0 == null)
		{
			return;
		}
		while ((object_0 as GInterface2).imethod_16() == ConnectionStatus.CONNECTED)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			try
			{
				if (SymbolsList.Count > 0)
				{
					(object_0 as GInterface2).imethod_44();
				}
			}
			catch (Exception)
			{
			}
			stopwatch.Stop();
			Thread.Sleep((int)Math.Max(1L, method_0() - stopwatch.ElapsedMilliseconds));
		}
	}

	public void method_36()
	{
		if (object_0 == null)
		{
			return;
		}
		if (!(object_0 as GInterface2).imethod_40())
		{
			(object_0 as GInterface2).imethod_17(ConnectionStatus.DISCONNECTED);
			return;
		}
		while ((object_0 as GInterface2).imethod_16() == ConnectionStatus.CONNECTED)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			(object_0 as GInterface2).imethod_37();
			Thread.Sleep((int)Math.Max(1L, method_0() - stopwatch.ElapsedMilliseconds));
		}
	}

	public async Task method_37(FXOrder fxorder_0)
	{
		await Task.Run((Func<bool>)new Class487
		{
			class485_0 = this,
			fxorder_0 = fxorder_0
		}.method_0);
	}

	public bool SendOrder(FXOrder Order)
	{
		LastOrderSendTime = DateTime.Now;
		method_37(Order);
		return true;
	}

	public bool method_38(FXOrder fxorder_0)
	{
		fxorder_0.CreationDate = DateTime.Now;
		int num = Math.Abs(Environment.TickCount);
		int num2 = num;
		if (method_15() == WebAPIProvider.KRAKEN && num > 214748)
		{
			num2 = num / 10000;
		}
		int num3 = new Random(Guid.NewGuid().GetHashCode()).Next(1, 10000);
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = num2.ToString() + num3;
		}
		return (object_0 as GInterface2).imethod_33(fxorder_0);
	}

	public bool CancelOrder(FXOrder Order)
	{
		return (object_0 as GInterface2).imethod_34(Order);
	}

	public bool CloseOrder(FXOrder Order)
	{
		if (Order.RealVolume == 0.0)
		{
			Order.RealVolume = Order.Volume * Order.FillPrice;
		}
		Order.Closing = true;
		int num = Math.Abs(Environment.TickCount);
		int num2 = num;
		if (method_15() == WebAPIProvider.KRAKEN && num > 214748)
		{
			num2 = num / 10000;
		}
		int num3 = new Random(Guid.NewGuid().GetHashCode()).Next(1, 10000);
		Order.ClientOrderId = num2.ToString() + num3;
		return SendOrder(Order);
	}

	public bool CloseOrderPart(FXOrder Order, double volume)
	{
		Order.ClientOrderId = Environment.TickCount.ToString();
		return SendOrder(Order);
	}

	public async Task Connect()
	{
		Status = ConnectionStatus.CONNECTED;
		(object_0 as GInterface2).imethod_15(method_12());
		if (method_17() == SessionQualifier.QUOTE)
		{
			thread_0 = new Thread(method_35);
		}
		if (method_17() == SessionQualifier.TRADE)
		{
			thread_0 = new Thread(method_36);
		}
		thread_0.Start();
	}

	public async Task Disconnect()
	{
		Status = ConnectionStatus.DISCONNECTED;
	}

	public void SaveToRegistry(string AppKey)
	{
		try
		{
			RegistryKey currentUser = Registry.CurrentUser;
			RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
			registryKey.SetValue(Class439.smethod_0(-435389092), method_0());
			registryKey.SetValue(Class439.smethod_0(-435389146), method_4());
			registryKey.SetValue(Class439.smethod_0(-435389133), method_6());
			registryKey.SetValue(Class439.smethod_0(-435389181), method_8());
			registryKey.SetValue(Class439.smethod_0(-435389168), method_15().ToString());
			registryKey.SetValue(Class439.smethod_0(-435389215), method_19());
			registryKey.SetValue(Class439.smethod_0(-435389236), method_21());
			registryKey.SetValue(Class439.smethod_0(-435389228), method_23());
			registryKey.SetValue(Class439.smethod_0(-435389261), method_12());
			registryKey.SetValue(Class439.smethod_0(-435412819), SymbolsFilePath);
			try
			{
				currentUser.DeleteSubKeyTree(AppKey + Class439.smethod_0(-435412809));
			}
			catch (Exception)
			{
			}
			for (int i = 0; i < SymbolsList.Count; i++)
			{
				GClass47 gClass = SymbolsList[i];
				gClass.method_8(AppKey + Class439.smethod_0(-435412838) + gClass.UnicId);
			}
		}
		catch (Exception)
		{
		}
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
		method_1(int.Parse(registryKey.GetValue(Class439.smethod_0(-435389092), Class439.smethod_0(-435389310)).ToString()));
		method_5(registryKey.GetValue(Class439.smethod_0(-435389146), string.Empty).ToString());
		method_7(registryKey.GetValue(Class439.smethod_0(-435389133), string.Empty).ToString());
		method_9(registryKey.GetValue(Class439.smethod_0(-435389181), string.Empty).ToString());
		try
		{
			method_16((WebAPIProvider)Enum.Parse(typeof(WebAPIProvider), registryKey.GetValue(Class439.smethod_0(-435389168), Class439.smethod_0(-435389287)).ToString()));
		}
		catch (Exception)
		{
		}
		SymbolsFilePath = registryKey.GetValue(Class439.smethod_0(-435412819), string.Empty).ToString();
		bool result = false;
		bool.TryParse(registryKey.GetValue(Class439.smethod_0(-435389215), Class439.smethod_0(-435413510)).ToString(), out result);
		method_20(result);
		method_22(int.Parse(registryKey.GetValue(Class439.smethod_0(-435389236), Class439.smethod_0(-435408758)).ToString()));
		method_24(int.Parse(registryKey.GetValue(Class439.smethod_0(-435389228), Class439.smethod_0(-435408758)).ToString()));
		bool.TryParse(registryKey.GetValue(Class439.smethod_0(-435389261), Class439.smethod_0(-435413510)).ToString(), out result);
		method_13(result);
		method_29();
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

	public GClass47 GetSymbolByName(string SymbName)
	{
		try
		{
			for (int i = 0; i < SymbolsList.Count; i++)
			{
				GClass47 gClass = SymbolsList[i];
				if (gClass.Name == SymbName)
				{
					return gClass;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public void method_39(List<string> list_1, Dictionary<string, string> dictionary_0)
	{
		Class486 @class = new Class486();
		@class.class485_0 = this;
		@class.list_0 = list_1;
		@class.dictionary_0 = dictionary_0;
		new Thread(@class.method_0).Start();
	}

	public void method_40(List<string> list_1, Dictionary<string, string> dictionary_0)
	{
		(object_0 as GInterface2).imethod_38(list_1, dictionary_0);
	}

	public void method_41(List<GClass74> list_1, List<string> list_2)
	{
		Class488 @class = new Class488();
		@class.class485_0 = this;
		@class.list_0 = list_1;
		@class.list_1 = list_2;
		new Thread(@class.method_0).Start();
	}

	public void SubcribeSymbol(string SymbName)
	{
	}

	public void UnsubcribeSymbol(string SymbName)
	{
	}

	public string method_42(string string_5)
	{
		return (object_0 as GInterface2).imethod_41(string_5);
	}

	public string method_43(string string_5, double double_0, string string_6)
	{
		return (object_0 as GInterface2).imethod_42(string_5, double_0, string_6);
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
