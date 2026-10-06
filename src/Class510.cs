using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using FXCommonObjects;
using IBApi;
using Microsoft.Win32;

internal sealed class Class510 : GInterface0
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct107 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class510 class510_0;

		private void MoveNext()
		{
			Class510 @class = class510_0;
			try
			{
				Class511 class2 = new Class511();
				class2.class510_0 = class510_0;
				if (!@class.bool_1)
				{
					@class.Status = ConnectionStatus.CONNECTING;
					try
					{
						@class.class3_0.method_3(@class.int_1);
						@class.class3_0.method_4().eConnect(@class.string_0, @class.int_0, @class.int_1);
						if (!@class.class3_0.method_4().IsConnected())
						{
							throw new Exception(string.Format(Class439.smethod_0(-435284902), @class.string_0, @class.int_0));
						}
						class2.ereader_0 = new EReader(@class.class3_0.method_4(), @class.ereaderMonitorSignal_0);
						class2.ereader_0.Start();
						Thread thread = new Thread(class2.method_0);
						thread.IsBackground = true;
						thread.Start();
						@class.timer_0.Enabled = false;
						@class.WriteToLog(Class439.smethod_0(-435284935));
					}
					catch (Exception ex)
					{
						@class.WriteToLog(Class439.smethod_0(-435284961) + ex.Message);
						goto end_IL_0007;
					}
				}
				@class.Status = ConnectionStatus.CONNECTED;
				if (@class.gdelegate5_0 != null)
				{
					@class.gdelegate5_0(@class, @class.Status);
				}
				@class.method_8();
				end_IL_0007:;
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

	private sealed class Class511
	{
		public Class510 class510_0;

		public EReader ereader_0;

		internal void method_0()
		{
			while (class510_0.class3_0.method_4().IsConnected())
			{
				class510_0.ereaderMonitorSignal_0.waitForSignal();
				ereader_0.processMsgs();
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct108 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class510 class510_0;

		private void MoveNext()
		{
			Class510 @class = class510_0;
			try
			{
				@class.Status = ConnectionStatus.DISCONNECTED;
				try
				{
					@class.class3_0.method_4().eDisconnect();
				}
				catch (Exception)
				{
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

	public string string_0;

	public int int_0;

	public int int_1;

	private string string_1;

	private FXSymbolList fxsymbolList_0;

	private List<GClass36> list_0 = new List<GClass36>();

	private List<string> list_1;

	private GClass51 gclass51_0;

	private ConnectionStatus connectionStatus_0;

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private DateTime dateTime_0 = DateTime.MinValue;

	private bool bool_0;

	private System.Timers.Timer timer_0;

	private bool bool_1;

	protected Class3 class3_0;

	private EReaderMonitorSignal ereaderMonitorSignal_0 = new EReaderMonitorSignal();

	public string Host => string_0;

	public string SymbolsFilePath
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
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

	public Class510()
	{
		method_3();
	}

	public void method_0(string string_2)
	{
	}

	private GClass51 method_1()
	{
		return gclass51_0;
	}

	private void method_2(GClass51 gclass51_1)
	{
		gclass51_0 = gclass51_1;
	}

	public void method_3()
	{
		SymbolsList = new FXSymbolList();
		method_2(new GClass51());
		ConnectionLog = new List<string>();
		Status = ConnectionStatus.DISCONNECTED;
		class3_0 = new Class3(ereaderMonitorSignal_0);
		class3_0.method_8(method_6);
		class3_0.method_10(method_7);
		class3_0.method_14(method_5);
		class3_0.method_16(method_4);
		timer_0 = new System.Timers.Timer(30000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		if (File.Exists(SymbolsFilePath))
		{
			SymbolsList.LoadSymbolsListFromFile(SymbolsFilePath);
		}
	}

	private void method_4(Class425 class425_0)
	{
		GClass47 gClass = method_9(class425_0.method_0());
		if (gClass != null)
		{
			if (class425_0.method_2() == 0)
			{
				gClass.double_6 = (double)class425_0.method_4();
			}
			if (class425_0.method_2() == 3)
			{
				gClass.double_7 = (double)class425_0.method_4();
			}
		}
	}

	private void method_5(Class423 class423_0)
	{
		GClass47 gClass = method_9(class423_0.method_0());
		if (gClass != null)
		{
			if (class423_0.method_2() == 1)
			{
				gClass.double_4 = class423_0.method_4();
			}
			if (class423_0.method_2() == 2)
			{
				gClass.double_5 = class423_0.method_4();
			}
			gdelegate2_0?.Invoke(this, gClass);
		}
	}

	private void method_6(int int_2, int int_3, string string_2, string string_3, Exception exception_0)
	{
		if (exception_0 != null)
		{
			WriteToLog(Class439.smethod_0(-435378424) + exception_0.Message + Class439.smethod_0(-435284018) + int_3);
		}
		else if (int_2 != -1)
		{
			WriteToLog(Class439.smethod_0(-435284005) + int_2 + Class439.smethod_0(-435284015) + int_3 + Class439.smethod_0(-435284061) + string_2);
		}
	}

	private void method_7()
	{
		WriteToLog(Class439.smethod_0(-435284036));
		bool_1 = false;
		if (Status != ConnectionStatus.DISCONNECTED)
		{
			Status = ConnectionStatus.BROKEN;
			if (!timer_0.Enabled)
			{
				timer_0.Enabled = true;
				Status = ConnectionStatus.CONNECTING;
				gdelegate5_0(this, Status);
			}
		}
		if (gdelegate5_0 != null)
		{
			gdelegate5_0(this, Status);
		}
	}

	public async Task Connect()
	{
		Class511 @class = new Class511();
		@class.class510_0 = this;
		if (!bool_1)
		{
			Status = ConnectionStatus.CONNECTING;
			try
			{
				class3_0.method_3(int_1);
				class3_0.method_4().eConnect(string_0, int_0, int_1);
				if (!class3_0.method_4().IsConnected())
				{
					throw new Exception(string.Format(Class439.smethod_0(-435284902), string_0, int_0));
				}
				@class.ereader_0 = new EReader(class3_0.method_4(), ereaderMonitorSignal_0);
				@class.ereader_0.Start();
				Thread thread = new Thread(@class.method_0);
				thread.IsBackground = true;
				thread.Start();
				timer_0.Enabled = false;
				WriteToLog(Class439.smethod_0(-435284935));
			}
			catch (Exception ex)
			{
				WriteToLog(Class439.smethod_0(-435284961) + ex.Message);
				return;
			}
		}
		Status = ConnectionStatus.CONNECTED;
		if (gdelegate5_0 != null)
		{
			gdelegate5_0(this, Status);
		}
		method_8();
	}

	public async Task Disconnect()
	{
		Status = ConnectionStatus.DISCONNECTED;
		try
		{
			class3_0.method_4().eDisconnect();
		}
		catch (Exception)
		{
		}
	}

	public void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		Connect();
	}

	private void method_8()
	{
		if (File.Exists(Class439.smethod_0(-435284073)))
		{
			method_1().Clear();
			method_1().method_0(Class439.smethod_0(-435284073));
		}
		foreach (GClass47 symbols in SymbolsList)
		{
			Contract contract = method_10(symbols.Name);
			if (contract == null)
			{
				WriteToLog(Class439.smethod_0(-435284097) + symbols.Name);
				continue;
			}
			string empty = string.Empty;
			try
			{
				class3_0.method_4().reqMktData(symbols.UnicId, contract, empty, snapshot: false, regulatorySnaphsot: false, new List<TagValue>());
				WriteToLog(string.Format(Class439.smethod_0(-435284138), contract.Symbol, contract.Exchange, symbols.UnicId));
			}
			catch (Exception ex)
			{
				WriteToLog(string.Format(Class439.smethod_0(-435284172), contract.Symbol, contract.Exchange, symbols.UnicId) + ex.Message);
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

	public GClass47 method_9(int int_2)
	{
		try
		{
			foreach (GClass47 symbols in SymbolsList)
			{
				if (symbols.UnicId == int_2)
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

	public Contract method_10(string string_2)
	{
		foreach (GClass66 item in method_1())
		{
			if (item.string_0 == string_2)
			{
				Contract contract = new Contract();
				contract.SecType = item.string_4;
				contract.Symbol = item.string_0;
				if (item.string_1 != string.Empty)
				{
					contract.Symbol = item.string_1;
				}
				contract.Exchange = item.string_3;
				contract.Currency = item.string_6;
				if (item.string_5 != string.Empty)
				{
					contract.LastTradeDateOrContractMonth = item.string_5;
				}
				return contract;
			}
		}
		return null;
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
		string_0 = registryKey.GetValue(Class439.smethod_0(-435280545), string.Empty).ToString();
		int_0 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435280598), Class439.smethod_0(-435369095)).ToString());
		int_1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435390554), string.Empty).ToString());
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

	public void SaveToRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
		registryKey.SetValue(Class439.smethod_0(-435280545), string_0);
		registryKey.SetValue(Class439.smethod_0(-435280598), int_0);
		registryKey.SetValue(Class439.smethod_0(-435390554), int_1.ToString());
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

	public bool SendOrder(FXOrder Order)
	{
		throw new NotImplementedException();
	}

	public bool CancelOrder(FXOrder Order)
	{
		throw new NotImplementedException();
	}

	public bool CloseOrder(FXOrder Order)
	{
		throw new NotImplementedException();
	}

	public bool CloseOrderPart(FXOrder Order, double volume)
	{
		throw new NotImplementedException();
	}

	public void SubcribeSymbol(string SymbName)
	{
		throw new NotImplementedException();
	}

	public void UnsubcribeSymbol(string SymbName)
	{
		throw new NotImplementedException();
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
