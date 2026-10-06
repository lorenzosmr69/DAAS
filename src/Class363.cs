using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using CryptoWebSocketAPI;
using FXCommonObjects;
using Microsoft.Win32;
using WebSocket4Net;

internal sealed class Class363 : GInterface0
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct69 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class363 class363_0;

		private void MoveNext()
		{
			Class363 @class = class363_0;
			try
			{
				@class.Status = ConnectionStatus.DISCONNECTED;
				@class.WriteToLog(Class439.smethod_0(-435374618));
				if (@class.object_1 != null)
				{
					(@class.object_1 as GInterface1).imethod_27();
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
	private struct Struct70 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class363 class363_0;

		private void MoveNext()
		{
			Class363 @class = class363_0;
			try
			{
				@class.Status = ConnectionStatus.CONNECTING;
				@class.method_13();
				(@class.object_1 as GInterface1).imethod_26();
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

	private string string_0 = string.Empty;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private string string_3 = string.Empty;

	private CryptoWebSocketExchange cryptoWebSocketExchange_0;

	private int int_0 = 1;

	public double double_0;

	public object object_0 = new object();

	public SessionQualifier sessionQualifier_0;

	private List<GClass36> list_0 = new List<GClass36>();

	private string string_4;

	private FXSymbolList fxsymbolList_0;

	private List<string> list_1;

	public object object_1;

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private System.Timers.Timer timer_0;

	private static WebSocket webSocket_0;

	private DateTime dateTime_0 = DateTime.MinValue;

	private bool bool_0;

	public string Host => method_0();

	public ConnectionStatus Status
	{
		get
		{
			if (object_1 != null)
			{
				return (object_1 as GInterface1).imethod_12();
			}
			return ConnectionStatus.DISCONNECTED;
		}
		set
		{
			if (object_1 != null)
			{
				(object_1 as GInterface1).imethod_13(value);
			}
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
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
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

	public Class363(CryptoWebSocketExchange cryptoWebSocketExchange_1, SessionQualifier sessionQualifier_1, string string_5, string string_6, string string_7)
		: this()
	{
		method_9(cryptoWebSocketExchange_1);
		sessionQualifier_0 = sessionQualifier_1;
		method_3(string_5);
		method_5(string_6);
		method_7(string_7);
		method_19();
	}

	public Class363()
	{
		if (SymbolsList == null)
		{
			SymbolsList = new FXSymbolList();
		}
		if (ConnectionLog == null)
		{
			ConnectionLog = new List<string>();
		}
	}

	private string method_0()
	{
		return string_0;
	}

	private void method_1(string string_5)
	{
		string_0 = string_5;
	}

	public string method_2()
	{
		return string_1;
	}

	public void method_3(string string_5)
	{
		string_1 = string_5;
	}

	public string method_4()
	{
		return string_2;
	}

	public void method_5(string string_5)
	{
		string_2 = string_5;
	}

	public string method_6()
	{
		return string_3;
	}

	public void method_7(string string_5)
	{
		string_3 = string_5;
	}

	public CryptoWebSocketExchange method_8()
	{
		return cryptoWebSocketExchange_0;
	}

	public void method_9(CryptoWebSocketExchange cryptoWebSocketExchange_1)
	{
		cryptoWebSocketExchange_0 = cryptoWebSocketExchange_1;
	}

	public int method_10()
	{
		return int_0;
	}

	public void method_11(int int_1)
	{
		int_0 = int_1;
	}

	public void method_12(string string_5)
	{
	}

	public void method_13()
	{
		Status = ConnectionStatus.DISCONNECTED;
		switch (method_8())
		{
		case CryptoWebSocketExchange.WS_BINANCE:
			object_1 = new Class338();
			break;
		case CryptoWebSocketExchange.WS_BINANCE_USDT_FUTURES:
			if (sessionQualifier_0 == SessionQualifier.QUOTE)
			{
				object_1 = new Class530();
			}
			else
			{
				object_1 = new Class530(sessionQualifier_0, method_2(), method_4());
			}
			break;
		case CryptoWebSocketExchange.WS_BINANCE_TR:
			object_1 = new Class119();
			break;
		case CryptoWebSocketExchange.WS_BITBANK:
			object_1 = new Class180();
			break;
		case CryptoWebSocketExchange.WS_BITFINEX:
			object_1 = new Class464();
			break;
		case CryptoWebSocketExchange.WS_BITMEX:
			object_1 = new Class255();
			break;
		case CryptoWebSocketExchange.WS_BITSTAMP:
			object_1 = new Class122();
			break;
		case CryptoWebSocketExchange.WS_BITTREX:
			object_1 = new Class536();
			break;
		case CryptoWebSocketExchange.WS_BYBIT:
			object_1 = new Class467();
			break;
		case CryptoWebSocketExchange.WS_BYBIT_USDT_PERPETUAL:
			object_1 = new Class184();
			break;
		case CryptoWebSocketExchange.WS_BTCTURK:
			object_1 = new Class340();
			break;
		case CryptoWebSocketExchange.WS_COINMETRO:
			object_1 = new Class258();
			break;
		case CryptoWebSocketExchange.WS_CEX_IO:
			object_1 = new Class402();
			break;
		case CryptoWebSocketExchange.WS_CRYPTO_COM:
			object_1 = new Class125();
			break;
		case CryptoWebSocketExchange.WS_DERIBIT:
			object_1 = new Class202();
			break;
		case CryptoWebSocketExchange.WS_FTX:
			object_1 = new Class498();
			break;
		case CryptoWebSocketExchange.WS_GATE_IO_FUTURES:
			object_1 = new Class151();
			break;
		case CryptoWebSocketExchange.WS_GDAX:
			object_1 = new Class558();
			break;
		case CryptoWebSocketExchange.WS_GLOBALDATAFEEDS:
			object_1 = new Class324();
			break;
		case CryptoWebSocketExchange.WS_GMOCOIN:
			object_1 = new Class437();
			break;
		case CryptoWebSocketExchange.WS_HITBTC:
			object_1 = new Class170();
			break;
		case CryptoWebSocketExchange.WS_HUOBI:
			object_1 = new Class243();
			break;
		case CryptoWebSocketExchange.WS_HUOBI_SWAP:
			object_1 = new Class455();
			break;
		case CryptoWebSocketExchange.WS_HUOBI_USDT_SWAP:
			object_1 = new Class381();
			break;
		case CryptoWebSocketExchange.WS_INDEPENDENT_RESERVE:
			object_1 = new Class108();
			break;
		case CryptoWebSocketExchange.WS_KRAKEN:
			object_1 = new Class525();
			break;
		case CryptoWebSocketExchange.WS_KRAKEN_FUTURES:
			object_1 = new Class539();
			break;
		case CryptoWebSocketExchange.WS_KUKOIN_FUTURES:
			object_1 = new Class318();
			break;
		case CryptoWebSocketExchange.WS_MEXC:
			object_1 = new Class164();
			break;
		case CryptoWebSocketExchange.WS_OKEX_V5:
			object_1 = new Class101();
			break;
		case CryptoWebSocketExchange.WS_POLONIEX:
			object_1 = new Class342();
			break;
		case CryptoWebSocketExchange.WS_POLONIEX_FUTURES:
			object_1 = new Class516();
			break;
		case CryptoWebSocketExchange.WS_SFOX:
			object_1 = new Class186();
			break;
		}
		(object_1 as GInterface1).imethod_3(method_2());
		(object_1 as GInterface1).imethod_5(method_4());
		(object_1 as GInterface1).imethod_9(method_10());
		(object_1 as GInterface1).imethod_11(double_0);
		(object_1 as GInterface1).imethod_24();
		(object_1 as GInterface1).imethod_15(SymbolsList);
		(object_1 as GInterface1).imethod_17(ConnectionLog);
		method_14();
	}

	private void method_14()
	{
		(object_1 as GInterface1).imethod_22(method_16);
		(object_1 as GInterface1).imethod_18(method_17);
		(object_1 as GInterface1).imethod_20(method_18);
	}

	private void method_15(object object_2, string string_5, double double_1, double double_2)
	{
	}

	public void method_16(object object_2, ConnectionStatus connectionStatus_0)
	{
		gdelegate5_0?.Invoke(this, connectionStatus_0);
	}

	public void method_17(object object_2, GClass47 gclass47_0)
	{
		try
		{
			gdelegate2_0?.Invoke(this, gclass47_0);
		}
		catch
		{
		}
	}

	public void method_18(object object_2, FXOrder fxorder_0)
	{
		gdelegate7_0?.Invoke(this, fxorder_0);
	}

	public void WriteToLog(string message)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		ConnectionLog.Insert(0, text + Class439.smethod_0(-435406247) + message);
	}

	private void method_19()
	{
	}

	public async Task Connect()
	{
		Status = ConnectionStatus.CONNECTING;
		method_13();
		(object_1 as GInterface1).imethod_26();
	}

	public async Task Disconnect()
	{
		Status = ConnectionStatus.DISCONNECTED;
		WriteToLog(Class439.smethod_0(-435374618));
		if (object_1 != null)
		{
			(object_1 as GInterface1).imethod_27();
		}
	}

	public bool SendOrder(FXOrder Order)
	{
		return true;
	}

	public bool CloseOrder(FXOrder Order)
	{
		return true;
	}

	public bool CloseOrderPart(FXOrder Order, double volume)
	{
		return true;
	}

	public void SaveToRegistry(string AppKey)
	{
		try
		{
			RegistryKey currentUser = Registry.CurrentUser;
			RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
			registryKey.SetValue(Class439.smethod_0(-435378860), method_8().ToString());
			registryKey.SetValue(Class439.smethod_0(-435412819), SymbolsFilePath);
			registryKey.SetValue(Class439.smethod_0(-435389146), method_2());
			registryKey.SetValue(Class439.smethod_0(-435389133), method_4());
			registryKey.SetValue(Class439.smethod_0(-435378908), method_6());
			registryKey.SetValue(Class439.smethod_0(-435378890), method_10());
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
		catch (Exception)
		{
		}
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
		try
		{
			method_9((CryptoWebSocketExchange)Enum.Parse(typeof(CryptoWebSocketExchange), registryKey.GetValue(Class439.smethod_0(-435378860), Class439.smethod_0(-435378940)).ToString()));
		}
		catch (Exception)
		{
		}
		Enum.TryParse<SessionQualifier>(registryKey.GetValue(Class439.smethod_0(-435378966), Class439.smethod_0(-435378947)).ToString(), ignoreCase: true, out sessionQualifier_0);
		SymbolsFilePath = registryKey.GetValue(Class439.smethod_0(-435412819), string.Empty).ToString();
		method_3(registryKey.GetValue(Class439.smethod_0(-435389146), string.Empty).ToString());
		method_5(registryKey.GetValue(Class439.smethod_0(-435389133), string.Empty).ToString());
		method_7(registryKey.GetValue(Class439.smethod_0(-435378908), string.Empty).ToString());
		method_11(int.Parse(registryKey.GetValue(Class439.smethod_0(-435378890), Class439.smethod_0(-435416498)).ToString()));
		method_19();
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
		if (object_1 != null)
		{
			(object_1 as GInterface1).imethod_28(SymbName);
		}
	}

	public void UnsubcribeSymbol(string SymbName)
	{
		if (object_1 != null)
		{
			(object_1 as GInterface1).imethod_29(SymbName);
		}
	}

	public bool CancelOrder(FXOrder Order)
	{
		throw new NotImplementedException();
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
