using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using AsyncHelper;
using FXCommonObjects;
using Microsoft.Win32;

namespace FIX_API_Library;

public partial class FIXConnect : GInterface0
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct135 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncVoidMethodBuilder asyncVoidMethodBuilder_0;

		public FIXConnect fixconnect_0;

		private void MoveNext()
		{
			FIXConnect fIXConnect = fixconnect_0;
			try
			{
				string text = string.Empty;
				for (; fIXConnect.Status != ConnectionStatus.DISCONNECTED && fIXConnect.Status != ConnectionStatus.BROKEN; Thread.Sleep(1))
				{
					try
					{
						if (fIXConnect.ordersQueue == null)
						{
							break;
						}
						GClass76 result;
						while (fIXConnect.ordersQueue.TryDequeue(out result))
						{
							text = string.Empty;
							result.int_0 = fIXConnect.MessageSequenceNumberOut;
							if (result.string_4 != Class439.smethod_0(-435377094))
							{
								text = fIXConnect.NewOrderSingleMessage(result);
								fIXConnect.LastOrderSendTime = DateTime.Now;
							}
							else
							{
								text = fIXConnect.HeartbeatMessage(string.Empty);
							}
							if (!(text == string.Empty))
							{
								fIXConnect.SendMessageSync(text);
							}
						}
						continue;
					}
					catch (Exception ex)
					{
						if (fIXConnect.ordersQueue == null)
						{
							break;
						}
						if (!text.Contains(Class439.smethod_0(-435280446)))
						{
							fIXConnect.WriteToLog(Class439.smethod_0(-435280423) + ex.Message + Class439.smethod_0(-435280454) + text);
						}
						continue;
					}
				}
			}
			catch (Exception exception)
			{
				int_0 = -2;
				asyncVoidMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			asyncVoidMethodBuilder_0.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			asyncVoidMethodBuilder_0.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private sealed class Class699
	{
		public string string_0;

		internal bool method_0(GClass66 gclass66_0)
		{
			return gclass66_0.string_0 == string_0;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct136 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncVoidMethodBuilder asyncVoidMethodBuilder_0;

		public FIXConnect fixconnect_0;

		public string string_0;

		public bool bool_0;

		private TaskAwaiter taskAwaiter_0;

		private TaskAwaiter<bool> taskAwaiter_1;

		private void MoveNext()
		{
			int num = int_0;
			FIXConnect fIXConnect = fixconnect_0;
			try
			{
				if ((uint)num <= 1u || fIXConnect.Status != ConnectionStatus.DISCONNECTED)
				{
					try
					{
						TaskAwaiter awaiter;
						if (num == 0)
						{
							awaiter = taskAwaiter_0;
							taskAwaiter_0 = default(TaskAwaiter);
							num = -1;
							int_0 = -1;
							goto IL_00bb;
						}
						TaskAwaiter<bool> awaiter2;
						if (num == 1)
						{
							awaiter2 = taskAwaiter_1;
							taskAwaiter_1 = default(TaskAwaiter<bool>);
							num = -1;
							int_0 = -1;
							goto IL_011f;
						}
						if (fIXConnect.AsyncConnect != null)
						{
							if (fIXConnect.UseSemaphors)
							{
								awaiter = fIXConnect.semaphore.WaitAsync().GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = 0;
									int_0 = 0;
									taskAwaiter_0 = awaiter;
									asyncVoidMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_00bb;
							}
							goto IL_00c2;
						}
						goto end_IL_0021;
						IL_00c2:
						byte[] bytes = Encoding.ASCII.GetBytes(string_0);
						awaiter2 = fIXConnect.AsyncConnect.SendAsync(bytes).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = 1;
							int_0 = 1;
							taskAwaiter_1 = awaiter2;
							asyncVoidMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_011f;
						IL_011f:
						awaiter2.GetResult();
						if (fIXConnect.UseSemaphors)
						{
							fIXConnect.semaphore.Release();
						}
						string messageType = fIXConnect.GetMessageType(string_0);
						if ((messageType == Class439.smethod_0(-435280386) || messageType == Class439.smethod_0(-435409133)) && !bool_0)
						{
							fIXConnect.SentMessages.Insert(0, string_0);
						}
						if (fIXConnect.saveFixLogs && (fIXConnect.fullLog || (messageType != Class439.smethod_0(-435408758) && messageType != Class439.smethod_0(-435392323))))
						{
							fIXConnect.WriteToLog(Class439.smethod_0(-435280394) + string_0);
						}
						goto end_IL_0021;
						IL_00bb:
						awaiter.GetResult();
						goto IL_00c2;
						end_IL_0021:;
					}
					catch (Exception ex)
					{
						if (!string_0.Contains(Class439.smethod_0(-435280446)))
						{
							fIXConnect.WriteToLog(Class439.smethod_0(-435280423) + ex.Message + Class439.smethod_0(-435280454) + string_0);
						}
					}
				}
			}
			catch (Exception exception)
			{
				int_0 = -2;
				asyncVoidMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			asyncVoidMethodBuilder_0.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			asyncVoidMethodBuilder_0.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Serializable]
	private sealed class Class700
	{
		public static readonly Class700 class700_0 = new Class700();

		public static Func<GClass15, bool> func_0;

		public static Func<GClass15, bool> func_1;

		public static Predicate<GClass41> predicate_0;

		public static Predicate<GClass41> predicate_1;

		internal bool method_0(GClass15 gclass15_0)
		{
			return gclass15_0.string_2 == Class439.smethod_0(-435281392);
		}

		internal bool method_1(GClass15 gclass15_0)
		{
			return gclass15_0.string_2 == Class439.smethod_0(-435280413);
		}

		internal bool method_2(GClass41 gclass41_0)
		{
			return gclass41_0.string_0 == string.Empty;
		}

		internal bool method_3(GClass41 gclass41_0)
		{
			return gclass41_0.string_0 == string.Empty;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct137 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public FIXConnect fixconnect_0;

		private void MoveNext()
		{
			FIXConnect fIXConnect = fixconnect_0;
			try
			{
				if (fIXConnect.TimerHeartBeat != null)
				{
					fIXConnect.TimerHeartBeat.Enabled = false;
				}
				if (fIXConnect.TimerControl != null)
				{
					fIXConnect.TimerControl.Enabled = false;
				}
				if (fIXConnect.AsyncConnect.IsConnected)
				{
					if (fIXConnect.Status != ConnectionStatus.BROKEN)
					{
						if (fIXConnect._sessionType == SessionQualifier.QUOTE)
						{
							fIXConnect.UnsubsribeAllSymbols();
						}
						fIXConnect.SendMessage(fIXConnect.LogoutMessage());
					}
					fIXConnect.Status = ConnectionStatus.DISCONNECTED;
					fIXConnect.AsyncConnect.CloseAsync();
				}
				fIXConnect.Status = ConnectionStatus.DISCONNECTED;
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
	private struct Struct138 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public FIXConnect fixconnect_0;

		private TaskAwaiter taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			FIXConnect fIXConnect = fixconnect_0;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					fIXConnect.RefreshCounter = 1;
					fIXConnect.LoadSecurityInfoList();
					fIXConnect.inMessageList = new ConcurrentQueue<string>();
					if (fIXConnect._sessionType == SessionQualifier.QUOTE && fIXConnect.Options.bool_0)
					{
						fIXConnect.MessageSequenceNumberOut = 1;
						fIXConnect.MessageSequenceNumberIn = 0;
					}
					if (fIXConnect._sessionType == SessionQualifier.TRADE && fIXConnect.Options.bool_1)
					{
						fIXConnect.MessageSequenceNumberOut = 1;
						fIXConnect.MessageSequenceNumberIn = 0;
					}
					List<GClass47>.Enumerator enumerator = fIXConnect.SymbolsList.GetEnumerator();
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
					fIXConnect.Status = ConnectionStatus.CONNECTING;
					if (fIXConnect._Provider == FIXProvider.EASYFIX)
					{
						fIXConnect.TimerControl.Interval = 10000.0;
					}
					SslProtocols enabledSslProtocols = SslProtocols.Default;
					if (fIXConnect._Provider == FIXProvider.SWISSQUOTE || fIXConnect._Provider == FIXProvider.ONEZERO || fIXConnect._Provider == FIXProvider.PRIMEXM || fIXConnect._Provider == FIXProvider.XTRD || fIXConnect._Provider == FIXProvider.CMC || fIXConnect._Provider == FIXProvider.LMAX || fIXConnect._Provider == FIXProvider.FXCUBIC || fIXConnect._Provider == FIXProvider.I_SMART_HIVE || fIXConnect._Provider == FIXProvider.GCEX || fIXConnect._Provider == FIXProvider.YOUR_BOURSE || fIXConnect._Provider == FIXProvider.SOLID_FX || fIXConnect._Provider == FIXProvider.AMTS || fIXConnect._Provider == FIXProvider.EXANTE || fIXConnect._Provider == FIXProvider.TRADING_TECHNOLOGIES)
					{
						enabledSslProtocols = SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12;
					}
					if (fIXConnect._Provider == FIXProvider.DUCASCOPY)
					{
						enabledSslProtocols = (SslProtocols)12288;
					}
					awaiter = fIXConnect.AsyncConnect.ConnectAsync(fIXConnect._host, fIXConnect._port, fIXConnect._useSSL, enabledSslProtocols).GetAwaiter();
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
					taskAwaiter_0 = default(TaskAwaiter);
					num = -1;
					int_0 = -1;
				}
				awaiter.GetResult();
				if (fIXConnect.AsyncConnect.IsConnected)
				{
					fIXConnect.readingThread = new Thread(fIXConnect.AsyncConnect.ReadData);
					fIXConnect.readingThread.IsBackground = true;
					fIXConnect.readingThread.Start();
					fIXConnect.parsingThread = new Thread(fIXConnect.Parse);
					fIXConnect.parsingThread.Start();
					if (fIXConnect.SendOrdersInQuery)
					{
						fIXConnect.UseSemaphors = false;
						fIXConnect.sendingThread = new Thread(fIXConnect.SendOrders);
						fIXConnect.sendingThread.Start();
					}
					fIXConnect.TimerControl.Enabled = false;
					if ((fIXConnect._Provider == FIXProvider.IB || fIXConnect._Provider == FIXProvider.ISPRIME || fIXConnect._Provider == FIXProvider.GCEX || fIXConnect._Provider == FIXProvider.TRADING_TECHNOLOGIES) && GetIso8601WeekOfYear(DateTime.UtcNow) > fIXConnect.LastUpdateWeek)
					{
						fIXConnect.MessageSequenceNumberOut = 1;
					}
					fIXConnect.SendMessage(fIXConnect.LogonMessage());
					fIXConnect.LastUpdateWeek = GetIso8601WeekOfYear(DateTime.UtcNow);
				}
				else
				{
					fIXConnect.TimerControl.Enabled = true;
					fIXConnect.Status = ConnectionStatus.BROKEN;
					if (fIXConnect.OnConnectionStatusChanged != null)
					{
						fIXConnect.OnConnectionStatusChanged(fIXConnect, fIXConnect.Status);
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

	public enum ApplicationMessageType
	{
		QuoteRequest,
		MarketDataRequest,
		MarketDataIncrementalRefresh,
		NewOrderSingle,
		OrderCancelRequest,
		OrderStatusRequest,
		ExecutionReport,
		BusinessMessageReject,
		RequestForPosition,
		PositionReport,
		MassQuoteAknowledgement
	}

	public enum SessionMessageType
	{
		Logon,
		Logout,
		Heartbeat,
		TestRequest,
		Resend,
		Reject,
		SequenceReset
	}

	public string ping = Class439.smethod_0(-435380482);

	public int RefreshType;

	public SessionQualifier _sessionType;

	public GClass59 Options;

	public bool saveFixLogs = true;

	public bool fullLog;

	public bool UseSemaphors = true;

	public bool SendOrdersInQuery;

	private int MessageSequenceNumberIn;

	public GClass51 listSecurityInfo;

	private AsyncTcpClient AsyncConnect;

	private Thread parsingThread;

	private Thread readingThread;

	private Thread sendingThread;

	private ConcurrentQueue<string> inMessageList;

	private ConcurrentQueue<GClass76> ordersQueue = new ConcurrentQueue<GClass76>();

	private System.Timers.Timer TimerControl;

	private System.Timers.Timer TimerHeartBeat;

	private SemaphoreSlim semaphore = new SemaphoreSlim(1);

	private volatile int LastSentRequestTime;

	public double Balance;

	public double Equity;

	public double Leverage = 200.0;

	public double Margin;

	private object sendingLockObject = new object();

	private int RefreshCounter;

	private int Affinity;

	public BRIDGETYPE bridgeType;

	public string _host { get; set; } = string.Empty;


	public int _port { get; set; } = 443;


	public string _username { get; set; } = string.Empty;


	public string _password { get; set; } = string.Empty;


	public string _senderCompID { get; set; } = string.Empty;


	public string _senderSubID { get; set; } = string.Empty;


	public string _targetCompID { get; set; } = string.Empty;


	public string _targetSubID { get; set; } = string.Empty;


	public bool _useSSL { get; set; }

	public string _Account { get; set; } = string.Empty;


	public bool _HedgingAccount { get; set; }

	public string SymbolsFilePath { get; set; } = string.Empty;


	public FIXProvider _Provider { get; set; } = FIXProvider.EASYFIX;


	public int LastUpdateWeek { get; set; }

	public int MessageSequenceNumberOut { get; set; }

	public string Host => _host;

	public ConnectionStatus Status { get; set; }

	public FXSymbolList SymbolsList { get; set; }

	public List<GClass36> indicesList { get; set; } = new List<GClass36>();


	public List<string> ConnectionLog { get; set; }

	private List<string> SentMessages { get; set; }

	public DateTime LastOrderSendTime { get; set; } = DateTime.MinValue;


	public bool ProcessingOrder { get; set; }

	public event GDelegate2 OnNewQuote;

	public event GDelegate7 OnOrderUpdate;

	public event GDelegate5 OnConnectionStatusChanged;

	public event GDelegate1 OnSubscriptionFailed;

	public FIXConnect(FIXProvider Provider, SessionQualifier sessionType, string aSymbolFile, string host, int port, bool useSSL, string username, string password, string senderCompID, string senderSubID, string targetCompID, string targetSubID, string Account)
		: this()
	{
		_Provider = Provider;
		_sessionType = sessionType;
		_host = host;
		_port = port;
		_useSSL = useSSL;
		_username = username;
		_password = password;
		_senderCompID = senderCompID;
		_senderSubID = senderSubID;
		_targetCompID = targetCompID;
		_targetSubID = targetSubID;
		_Account = _Account;
		SymbolsFilePath = aSymbolFile;
		CreateObjects();
		Options.method_0(_Provider);
	}

	public FIXConnect()
	{
		CreateObjects();
	}

	public void ResetObjects()
	{
		TimerHeartBeat.Interval = (Options.int_0 - 1) * 1000;
		if ((_Provider == FIXProvider.IB || _Provider == FIXProvider.ISPRIME || _Provider == FIXProvider.GCEX || _Provider == FIXProvider.TRADING_TECHNOLOGIES) && GetIso8601WeekOfYear(DateTime.UtcNow) > LastUpdateWeek)
		{
			MessageSequenceNumberOut = 1;
		}
	}

	public void CreateObjects()
	{
		SymbolsList = new FXSymbolList();
		ConnectionLog = new List<string>();
		SentMessages = new List<string>();
		Options = new GClass59();
		FillOptions();
		MessageSequenceNumberOut = 1;
		Status = ConnectionStatus.DISCONNECTED;
		AsyncConnect = new AsyncTcpClient();
		AsyncConnect.OnDisconnected += OnTcpClientDisconnect;
		AsyncConnect.OnMessageReceived += OnMessageReceived;
		TimerHeartBeat = new System.Timers.Timer((Options.int_0 - 1) * 1000);
		TimerHeartBeat.AutoReset = true;
		TimerHeartBeat.Elapsed += OnHeartBeatTimer;
		TimerHeartBeat.Enabled = false;
		TimerControl = new System.Timers.Timer(30000.0);
		TimerControl.AutoReset = true;
		TimerControl.Elapsed += OnTimerControlReconnect;
		TimerControl.Enabled = false;
		if (File.Exists(SymbolsFilePath))
		{
			SymbolsList.LoadSymbolsListFromFile(SymbolsFilePath);
		}
		listSecurityInfo = new GClass51();
		LoadSecurityInfoList();
		LastSentRequestTime = Environment.TickCount;
	}

	public void FillOptions()
	{
		if (_Provider == FIXProvider.PFD || _Provider == FIXProvider.CIRCLEMARKETS || _Provider == FIXProvider.IB || _Provider == FIXProvider.CURRENEX || _Provider == FIXProvider.SOLID_FX || _Provider == FIXProvider.FASTMATCH || _Provider == FIXProvider.TRADING_TECHNOLOGIES)
		{
			Options.string_0 = Class439.smethod_0(-435280497);
		}
		if (_Provider == FIXProvider.FXCUBIC || _Provider == FIXProvider.SAXO_BANK || _Provider == FIXProvider.INTEGRAL)
		{
			Options.string_0 = Class439.smethod_0(-435280487);
		}
		if (_Provider == FIXProvider.IGGROUP)
		{
			Options.string_0 = Class439.smethod_0(-435280533);
		}
		if (_Provider == FIXProvider.IB || _Provider == FIXProvider.ISPRIME || _Provider == FIXProvider.TAKEPROFIT_TECHNOLOGY || _Provider == FIXProvider.TRADING_TECHNOLOGIES)
		{
			Options.bool_1 = false;
		}
		if (_Provider == FIXProvider.CURRENEX)
		{
			Options.int_2 = 0;
			Options.int_1 = 1;
		}
		if (_Provider == FIXProvider.IGGROUP || _Provider == FIXProvider.ZFX)
		{
			Options.int_2 = 1;
			Options.int_1 = 1;
		}
		if (_Provider == FIXProvider.GTX_360T || _Provider == FIXProvider.INTEGRAL)
		{
			Options.int_0 = 60;
		}
		if (_Provider == FIXProvider.GCEX || _Provider == FIXProvider.CELER)
		{
			Options.int_1 = 0;
		}
		if (_Provider == FIXProvider.TRADING_TECHNOLOGIES)
		{
			Options.int_1 = 1;
		}
		if (_Provider == FIXProvider.SPOTEX)
		{
			Options.int_1 = RefreshType;
		}
		if (_Provider == FIXProvider.XTRD)
		{
			Options.int_2 = 0;
			Options.int_1 = 1;
			Options.int_0 = 10;
		}
		if (_sessionType == SessionQualifier.TRADE)
		{
			SendOrdersInQuery = true;
			UseSemaphors = false;
		}
	}

	private void SaveInfo()
	{
	}

	public string GetTomorrowDate(string spotSymbol)
	{
		GClass47 symbolByName = GetSymbolByName(spotSymbol);
		if (symbolByName != null)
		{
			GClass15 gClass = symbolByName.list_1.FirstOrDefault(Class700.class700_0.method_0);
			if (gClass != null)
			{
				return gClass.string_3;
			}
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string result = string.Empty;
		string text = Class439.smethod_0(-435280518);
		DateTime utcNow = DateTime.UtcNow;
		utcNow = ((utcNow.DayOfWeek == DayOfWeek.Thursday || utcNow.DayOfWeek == DayOfWeek.Friday) ? utcNow.AddDays(3.0) : utcNow.AddDays(1.0));
		try
		{
			result = utcNow.ToString(text, invariantCulture);
		}
		catch (FormatException)
		{
		}
		return result;
	}

	public string GetSpotDate(string spotSymbol)
	{
		GClass47 symbolByName = GetSymbolByName(spotSymbol);
		if (symbolByName != null)
		{
			GClass15 gClass = symbolByName.list_1.FirstOrDefault(Class700.class700_0.method_1);
			if (gClass != null)
			{
				return gClass.string_3;
			}
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string result = string.Empty;
		string text = Class439.smethod_0(-435280518);
		DateTime utcNow = DateTime.UtcNow;
		utcNow = ((utcNow.DayOfWeek == DayOfWeek.Thursday || utcNow.DayOfWeek == DayOfWeek.Friday) ? utcNow.AddDays(4.0) : utcNow.AddDays(2.0));
		try
		{
			result = utcNow.ToString(text, invariantCulture);
		}
		catch (FormatException)
		{
		}
		return result;
	}

	private void LoadSecurityInfoList()
	{
		if (File.Exists(_Provider.ToString() + Class439.smethod_0(-435280523)))
		{
			listSecurityInfo.Clear();
			listSecurityInfo.method_0(_Provider.ToString() + Class439.smethod_0(-435280523));
		}
	}

	public static int GetIso8601WeekOfYear(DateTime time)
	{
		DayOfWeek dayOfWeek = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
		if (dayOfWeek >= DayOfWeek.Monday && dayOfWeek <= DayOfWeek.Wednesday)
		{
			time = time.AddDays(3.0);
		}
		return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
	}

	public void SaveToRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
		registryKey.SetValue(Class439.smethod_0(-435280545), _host);
		registryKey.SetValue(Class439.smethod_0(-435280598), _port);
		registryKey.SetValue(Class439.smethod_0(-435280607), _useSSL);
		registryKey.SetValue(Class439.smethod_0(-435390554), _username);
		// DPAPI-encrypted for this Windows user (as TradeLocker / DXtrade): the registry and its .reg backups no longer hold it in plain text.
		string protectedPassword = TradeLockerConnector.Protect(_password);
		if (protectedPassword != null)
		{
			registryKey.SetValue(Class439.smethod_0(-435280590), protectedPassword);
		}
		registryKey.SetValue(Class439.smethod_0(-435280627), _senderCompID);
		registryKey.SetValue(Class439.smethod_0(-435280624), _senderSubID);
		registryKey.SetValue(Class439.smethod_0(-435280666), _targetCompID);
		registryKey.SetValue(Class439.smethod_0(-435280651), _targetSubID);
		registryKey.SetValue(Class439.smethod_0(-435305931), _Account);
		registryKey.SetValue(Class439.smethod_0(-435280677), MessageSequenceNumberOut);
		registryKey.SetValue(Class439.smethod_0(-435280722), MessageSequenceNumberIn);
		registryKey.SetValue(Class439.smethod_0(-435280708), _Provider.ToString());
		registryKey.SetValue(Class439.smethod_0(-435412819), SymbolsFilePath);
		registryKey.SetValue(Class439.smethod_0(-435378966), _sessionType.ToString());
		registryKey.SetValue(Class439.smethod_0(-435280753), _HedgingAccount);
		registryKey.SetValue(Class439.smethod_0(-435280752), SendOrdersInQuery);
		registryKey.SetValue(Class439.smethod_0(-435280776), GetIso8601WeekOfYear(DateTime.UtcNow));
		registryKey.SetValue(Class439.smethod_0(-435280819), DateTime.UtcNow.DayOfYear);
		registryKey.SetValue(Class439.smethod_0(-435280819), DateTime.UtcNow.DayOfYear);
		registryKey.SetValue(Class439.smethod_0(-435280815), RefreshType);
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
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
		_host = registryKey.GetValue(Class439.smethod_0(-435280545), string.Empty).ToString();
		_port = int.Parse(registryKey.GetValue(Class439.smethod_0(-435280598), Class439.smethod_0(-435369095)).ToString());
		bool.TryParse(registryKey.GetValue(Class439.smethod_0(-435280607), Class439.smethod_0(-435413510)).ToString(), out var result);
		_useSSL = result;
		_username = registryKey.GetValue(Class439.smethod_0(-435390554), string.Empty).ToString();
		_password = TradeLockerConnector.Unprotect(registryKey.GetValue(Class439.smethod_0(-435280590), string.Empty).ToString());
		_senderCompID = registryKey.GetValue(Class439.smethod_0(-435280627), string.Empty).ToString();
		_senderSubID = registryKey.GetValue(Class439.smethod_0(-435280624), string.Empty).ToString();
		_targetCompID = registryKey.GetValue(Class439.smethod_0(-435280666), string.Empty).ToString();
		_targetSubID = registryKey.GetValue(Class439.smethod_0(-435280651), string.Empty).ToString();
		_Account = registryKey.GetValue(Class439.smethod_0(-435305931), string.Empty).ToString();
		bool.TryParse(registryKey.GetValue(Class439.smethod_0(-435280753), Class439.smethod_0(-435413510)).ToString(), out result);
		_HedgingAccount = result;
		bool.TryParse(registryKey.GetValue(Class439.smethod_0(-435280752), Class439.smethod_0(-435413510)).ToString(), out result);
		SendOrdersInQuery = result;
		RefreshType = int.Parse(registryKey.GetValue(Class439.smethod_0(-435280815), Class439.smethod_0(-435408758)).ToString());
		MessageSequenceNumberOut = int.Parse(registryKey.GetValue(Class439.smethod_0(-435280677), Class439.smethod_0(-435416498)).ToString());
		MessageSequenceNumberIn = int.Parse(registryKey.GetValue(Class439.smethod_0(-435280722), Class439.smethod_0(-435416498)).ToString());
		try
		{
			_Provider = (FIXProvider)Enum.Parse(typeof(FIXProvider), registryKey.GetValue(Class439.smethod_0(-435280708), Class439.smethod_0(-435303924)).ToString());
		}
		catch (Exception)
		{
			_Provider = FIXProvider.BJF;
		}
		LastUpdateWeek = int.Parse(registryKey.GetValue(Class439.smethod_0(-435280776), Class439.smethod_0(-435408758)).ToString());
		if ((_Provider == FIXProvider.IB || _Provider == FIXProvider.ISPRIME || _Provider == FIXProvider.GCEX || _Provider == FIXProvider.TRADING_TECHNOLOGIES) && GetIso8601WeekOfYear(DateTime.UtcNow) > LastUpdateWeek)
		{
			MessageSequenceNumberOut = 1;
		}
		Enum.TryParse<SessionQualifier>(registryKey.GetValue(Class439.smethod_0(-435378966), Class439.smethod_0(-435378947)).ToString(), ignoreCase: true, out _sessionType);
		Options.method_0(_Provider);
		FillOptions();
		ResetObjects();
		SymbolsFilePath = registryKey.GetValue(Class439.smethod_0(-435412819), string.Empty).ToString();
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
		LoadSecurityInfoList();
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

	public void WriteToLog(string message)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		try
		{
			ConnectionLog.Insert(0, text + Class439.smethod_0(-435406247) + message);
		}
		catch
		{
		}
	}

	public async Task Connect()
	{
		RefreshCounter = 1;
		LoadSecurityInfoList();
		inMessageList = new ConcurrentQueue<string>();
		if (_sessionType == SessionQualifier.QUOTE && Options.bool_0)
		{
			MessageSequenceNumberOut = 1;
			MessageSequenceNumberIn = 0;
		}
		if (_sessionType == SessionQualifier.TRADE && Options.bool_1)
		{
			MessageSequenceNumberOut = 1;
			MessageSequenceNumberIn = 0;
		}
		foreach (GClass47 symbols in SymbolsList)
		{
			symbols.double_4 = 0.0;
			symbols.double_5 = 0.0;
		}
		Status = ConnectionStatus.CONNECTING;
		if (_Provider == FIXProvider.EASYFIX)
		{
			TimerControl.Interval = 10000.0;
		}
		SslProtocols enabledSslProtocols = SslProtocols.Default;
		if (_Provider == FIXProvider.SWISSQUOTE || _Provider == FIXProvider.ONEZERO || _Provider == FIXProvider.PRIMEXM || _Provider == FIXProvider.XTRD || _Provider == FIXProvider.CMC || _Provider == FIXProvider.LMAX || _Provider == FIXProvider.FXCUBIC || _Provider == FIXProvider.I_SMART_HIVE || _Provider == FIXProvider.GCEX || _Provider == FIXProvider.YOUR_BOURSE || _Provider == FIXProvider.SOLID_FX || _Provider == FIXProvider.AMTS || _Provider == FIXProvider.EXANTE || _Provider == FIXProvider.TRADING_TECHNOLOGIES)
		{
			enabledSslProtocols = SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12;
		}
		if (_Provider == FIXProvider.DUCASCOPY)
		{
			enabledSslProtocols = (SslProtocols)12288;
		}
		await AsyncConnect.ConnectAsync(_host, _port, _useSSL, enabledSslProtocols);
		if (AsyncConnect.IsConnected)
		{
			readingThread = new Thread(AsyncConnect.ReadData);
			readingThread.IsBackground = true;
			readingThread.Start();
			parsingThread = new Thread(Parse);
			parsingThread.Start();
			if (SendOrdersInQuery)
			{
				UseSemaphors = false;
				sendingThread = new Thread(SendOrders);
				sendingThread.Start();
			}
			TimerControl.Enabled = false;
			if ((_Provider == FIXProvider.IB || _Provider == FIXProvider.ISPRIME || _Provider == FIXProvider.GCEX || _Provider == FIXProvider.TRADING_TECHNOLOGIES) && GetIso8601WeekOfYear(DateTime.UtcNow) > LastUpdateWeek)
			{
				MessageSequenceNumberOut = 1;
			}
			SendMessage(LogonMessage());
			LastUpdateWeek = GetIso8601WeekOfYear(DateTime.UtcNow);
		}
		else
		{
			TimerControl.Enabled = true;
			Status = ConnectionStatus.BROKEN;
			if (this.OnConnectionStatusChanged != null)
			{
				this.OnConnectionStatusChanged(this, Status);
			}
		}
	}

	public async Task Disconnect()
	{
		if (TimerHeartBeat != null)
		{
			TimerHeartBeat.Enabled = false;
		}
		if (TimerControl != null)
		{
			TimerControl.Enabled = false;
		}
		if (AsyncConnect.IsConnected)
		{
			if (Status != ConnectionStatus.BROKEN)
			{
				if (_sessionType == SessionQualifier.QUOTE)
				{
					UnsubsribeAllSymbols();
				}
				SendMessage(LogoutMessage());
			}
			Status = ConnectionStatus.DISCONNECTED;
			AsyncConnect.CloseAsync();
		}
		Status = ConnectionStatus.DISCONNECTED;
	}

	private void SendMessageSync(string message, bool resend = false)
	{
		if (Status == ConnectionStatus.DISCONNECTED || message == string.Empty)
		{
			return;
		}
		try
		{
			if (AsyncConnect == null)
			{
				return;
			}
			byte[] bytes = Encoding.ASCII.GetBytes(message);
			if (AsyncConnect.Send(bytes))
			{
				string messageType = GetMessageType(message);
				if ((messageType == Class439.smethod_0(-435280386) || messageType == Class439.smethod_0(-435409133)) && !resend)
				{
					SentMessages.Insert(0, message);
				}
				if (saveFixLogs && (fullLog || (messageType != Class439.smethod_0(-435408758) && messageType != Class439.smethod_0(-435392323))))
				{
					WriteToLog(Class439.smethod_0(-435280394) + message);
				}
			}
		}
		catch (Exception ex)
		{
			if (!message.Contains(Class439.smethod_0(-435280446)))
			{
				WriteToLog(Class439.smethod_0(-435280423) + ex.Message + Class439.smethod_0(-435280454) + message);
			}
		}
	}

	private async void SendMessage(string message, bool resend = false)
	{
		if (Status == ConnectionStatus.DISCONNECTED)
		{
			return;
		}
		try
		{
			if (AsyncConnect != null)
			{
				if (UseSemaphors)
				{
					await semaphore.WaitAsync();
				}
				byte[] bytes = Encoding.ASCII.GetBytes(message);
				await AsyncConnect.SendAsync(bytes);
				if (UseSemaphors)
				{
					semaphore.Release();
				}
				string messageType = GetMessageType(message);
				if ((messageType == Class439.smethod_0(-435280386) || messageType == Class439.smethod_0(-435409133)) && !resend)
				{
					SentMessages.Insert(0, message);
				}
				if (saveFixLogs && (fullLog || (messageType != Class439.smethod_0(-435408758) && messageType != Class439.smethod_0(-435392323))))
				{
					WriteToLog(Class439.smethod_0(-435280394) + message);
				}
			}
		}
		catch (Exception ex)
		{
			if (!message.Contains(Class439.smethod_0(-435280446)))
			{
				WriteToLog(Class439.smethod_0(-435280423) + ex.Message + Class439.smethod_0(-435280454) + message);
			}
		}
	}

	public void OnTcpClientDisconnect(object sender, EventArgs e)
	{
		SaveInfo();
		if (TimerHeartBeat != null)
		{
			try
			{
				TimerHeartBeat.Enabled = false;
			}
			catch (Exception)
			{
			}
		}
		try
		{
			if (parsingThread != null)
			{
				parsingThread.Abort();
			}
			inMessageList = null;
		}
		catch (Exception)
		{
		}
		if (Status != ConnectionStatus.DISCONNECTED)
		{
			Status = ConnectionStatus.BROKEN;
			if (this.OnConnectionStatusChanged != null)
			{
				this.OnConnectionStatusChanged(this, Status);
			}
			if (!TimerControl.Enabled)
			{
				TimerControl.Enabled = true;
			}
		}
		else if (this.OnConnectionStatusChanged != null)
		{
			this.OnConnectionStatusChanged(this, Status);
		}
	}

	public void OnMessageReceived(object sender, string message)
	{
		inMessageList.Enqueue(message);
	}

	public void OnDataRead(object sender, byte[] bytes_received)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = bytes_received.Length;
		Decoder decoder = Encoding.ASCII.GetDecoder();
		char[] array = new char[decoder.GetCharCount(bytes_received, 0, num)];
		decoder.GetChars(bytes_received, 0, num, array, 0);
		stringBuilder.Append(array);
		inMessageList.Enqueue(stringBuilder.ToString());
	}

	private int GetStrIndex(string[] key_values, string key, int start_index)
	{
		int result = -1;
		for (int i = start_index; i < key_values.Length; i++)
		{
			if (key_values[i].StartsWith(key))
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private string GetStrValue(string[] key_values, string key, int start_index, string default_value = "")
	{
		string result = default_value;
		for (int i = start_index; i < key_values.Length; i++)
		{
			if (key_values[i].StartsWith(key))
			{
				result = key_values[i].Substring(key.Length, key_values[i].Length - key.Length);
				break;
			}
		}
		return result;
	}

	private int GetIntValue(string[] key_values, string key, int start_index, int default_value)
	{
		int result = 0;
		if (int.TryParse(GetStrValue(key_values, key, start_index, string.Empty), out result))
		{
			return result;
		}
		return default_value;
	}

	private double GetDoubleValue(string[] key_values, string key, int start_index, double default_value)
	{
		double result = 0.0;
		if (double.TryParse(GetStrValue(key_values, key, start_index, string.Empty), out result))
		{
			return result;
		}
		return default_value;
	}

	private void CreatePacketList(string recvStr, List<string> Packets)
	{
		int num = 1;
		int num2 = 0;
		string value = Class439.smethod_0(-435404926);
		while (num > 0)
		{
			int num3 = recvStr.IndexOf(value, num, StringComparison.Ordinal);
			if (num3 > 0)
			{
				num2 = recvStr.IndexOf(Class439.smethod_0(-435280890), num3 + 1, StringComparison.Ordinal);
				if (num2 > 0)
				{
					string item = recvStr.Substring(num - 1, num2 - num + 1);
					Packets.Add(item);
					num = num2;
					continue;
				}
				break;
			}
			break;
		}
	}

	private string GetMessageType(string str_pack)
	{
		string result = string.Empty;
		int num = str_pack.IndexOf(Class439.smethod_0(-435280866), 1, StringComparison.Ordinal);
		int num2 = str_pack.IndexOf(Class439.smethod_0(-435280890), num + 1, StringComparison.Ordinal);
		if (num > 0 && num2 > num)
		{
			result = str_pack.Substring(num + 4, num2 - num - 4);
		}
		return result;
	}

	private async void SendOrders()
	{
		string text = string.Empty;
		while (Status != ConnectionStatus.DISCONNECTED && Status != ConnectionStatus.BROKEN)
		{
			try
			{
				if (ordersQueue == null)
				{
					break;
				}
				GClass76 result;
				while (ordersQueue.TryDequeue(out result))
				{
					text = string.Empty;
					result.int_0 = MessageSequenceNumberOut;
					if (result.string_4 != Class439.smethod_0(-435377094))
					{
						text = NewOrderSingleMessage(result);
						LastOrderSendTime = DateTime.Now;
					}
					else
					{
						text = HeartbeatMessage(string.Empty);
					}
					if (!(text == string.Empty))
					{
						SendMessageSync(text);
					}
				}
			}
			catch (Exception ex)
			{
				if (ordersQueue == null)
				{
					break;
				}
				if (!text.Contains(Class439.smethod_0(-435280446)))
				{
					WriteToLog(Class439.smethod_0(-435280423) + ex.Message + Class439.smethod_0(-435280454) + text);
				}
			}
			Thread.Sleep(1);
		}
	}

	private void setAffitinity()
	{
		if (Affinity == 0)
		{
			return;
		}
		Thread currentThread = Thread.CurrentThread;
		Process currentProcess = Process.GetCurrentProcess();
		int managedThreadId = currentThread.ManagedThreadId;
		ProcessThread processThread = null;
		foreach (ProcessThread thread in currentProcess.Threads)
		{
			if (thread.Id == managedThreadId)
			{
				processThread = thread;
				break;
			}
		}
		if (processThread != null)
		{
			processThread.ProcessorAffinity = new IntPtr(Affinity);
		}
	}

	private void Parse()
	{
		string result = string.Empty;
		List<string> list = new List<string>();
		try
		{
			Thread.CurrentThread.Priority = ThreadPriority.Highest;
		}
		catch
		{
		}
		while (Status != ConnectionStatus.DISCONNECTED && Status != ConnectionStatus.BROKEN)
		{
			try
			{
				result = string.Empty;
				if (inMessageList == null)
				{
					break;
				}
				while (inMessageList.TryDequeue(out result))
				{
					list.Clear();
					CreatePacketList(result, list);
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < list.Count; i++)
					{
						string text = list[i];
						string messageType = GetMessageType(text);
						string[] key_values = text.Split('\u0001');
						int messageSequenceNumberIn = MessageSequenceNumberIn;
						MessageSequenceNumberIn = GetIntValue(key_values, Class439.smethod_0(-435280875), 0, 1);
						if (_Provider == FIXProvider.SAXO_BANK && messageSequenceNumberIn + 1 != MessageSequenceNumberIn)
						{
							ResendRequestMessage(messageSequenceNumberIn + 1);
						}
						if (messageType == string.Empty)
						{
							WriteToLog(Class439.smethod_0(-435279901) + text + Class439.smethod_0(-435279884) + result);
							continue;
						}
						if (messageType != null)
						{
							int length = messageType.Length;
							if (length == 1)
							{
								switch (messageType[0])
								{
								case 'B':
								{
									string strValue5 = GetStrValue(key_values, Class439.smethod_0(-435280222), 0, string.Empty);
									if (strValue5.Contains(Class439.smethod_0(-435280199)))
									{
										long.Parse(strValue5.Replace(Class439.smethod_0(-435280254), string.Empty));
										double.Parse(GetStrValue(key_values, Class439.smethod_0(-435279998), 0, string.Empty));
									}
									else
									{
										ping = strValue5;
									}
									break;
								}
								case 'A':
									ScanBeginLogon();
									SentMessages.Clear();
									Status = ConnectionStatus.CONNECTED;
									if (this.OnConnectionStatusChanged != null)
									{
										this.OnConnectionStatusChanged(this, Status);
									}
									TimerHeartBeat.Enabled = true;
									if (_sessionType == SessionQualifier.QUOTE)
									{
										SubsribeAllSymbols();
									}
									ScanResubscribeAll();
									if (_sessionType == SessionQualifier.TRADE && _Provider == FIXProvider.PRICEMARKETS)
									{
										SubsribeAllSymbols();
										UnsubsribeAllSymbols();
									}
									if (_sessionType == SessionQualifier.QUOTE && _Provider == FIXProvider.FASTMATCH)
									{
										SendMessage(SecurityListRequest());
									}
									if (_sessionType == SessionQualifier.TRADE && _Provider == FIXProvider.SOLID_FX)
									{
										SendMessage(OrderStatusRequest());
									}
									if (_sessionType == SessionQualifier.TRADE && _Provider == FIXProvider.EASYFIX)
									{
										try
										{
											bridgeType = (BRIDGETYPE)GetIntValue(key_values, Class439.smethod_0(-435279998), 0, 0);
										}
										catch
										{
										}
									}
									break;
								case '1':
									SendMessage(TestRequestMessage(GetStrValue(key_values, Class439.smethod_0(-435279905), 0, string.Empty)));
									break;
								case '2':
								{
									int intValue = GetIntValue(key_values, Class439.smethod_0(-435279958), 0, -1);
									if (_Provider != FIXProvider.EASYFIX && _Provider != FIXProvider.TRADING_TECHNOLOGIES)
									{
										for (int j = 0; j < SentMessages.Count; j++)
										{
											string[] key_values2 = SentMessages[j].Split('\u0001');
											if (GetIntValue(key_values2, Class439.smethod_0(-435280875), 0, 0) < intValue)
											{
												break;
											}
											SendMessage(SentMessages[j]);
										}
									}
									if (intValue != -1)
									{
										SendMessage(SequenceResetMessage(intValue));
									}
									break;
								}
								case '3':
								{
									if (ScanOnReject(key_values, sessionLevel: true))
									{
										break;
									}
									if (_Provider == FIXProvider.EASYFIX && Status != ConnectionStatus.DISCONNECTED)
									{
										Status = ConnectionStatus.BROKEN;
										Disconnect();
										break;
									}
									if (GetStrValue(key_values, Class439.smethod_0(-435279965), 0, string.Empty) == Class439.smethod_0(-435280386))
									{
										GClass76 gClass = new GClass76();
										gClass.ordStatus_0 = ordStatus.REJECTED;
										gClass.int_0 = GetIntValue(key_values, Class439.smethod_0(-435279938), 0, 0);
										gClass.string_1 = GetStrValue(key_values, Class439.smethod_0(-435279948), 0, string.Empty);
										this.OnOrderUpdate?.Invoke(this, gClass.method_0());
										break;
									}
									string strValue4 = GetStrValue(key_values, Class439.smethod_0(-435279998), 0, string.Empty);
									if (strValue4.IndexOf(Class439.smethod_0(-435279976)) != -1)
									{
										try
										{
											MessageSequenceNumberOut = int.Parse(strValue4.Replace(Class439.smethod_0(-435279976), string.Empty).Trim()) - 1;
										}
										catch (Exception)
										{
										}
										Status = ConnectionStatus.BROKEN;
										if (AsyncConnect.IsConnected)
										{
											AsyncConnect.CloseAsync();
										}
									}
									if (strValue4.IndexOf(Class439.smethod_0(-435280011)) != -1)
									{
										try
										{
											string[] array2 = strValue4.Replace(Class439.smethod_0(-435280011), string.Empty).Trim().Split(' ');
											MessageSequenceNumberOut = int.Parse(array2[0]);
										}
										catch (Exception)
										{
										}
										Status = ConnectionStatus.BROKEN;
										if (AsyncConnect.IsConnected)
										{
											AsyncConnect.CloseAsync();
										}
									}
									Thread.Sleep(5000);
									Connect();
									break;
								}
								case '5':
								{
									if (Status != ConnectionStatus.DISCONNECTED)
									{
										Status = ConnectionStatus.BROKEN;
										Disconnect();
									}
									if (this.OnConnectionStatusChanged != null)
									{
										this.OnConnectionStatusChanged(this, Status);
									}
									string strValue3 = GetStrValue(key_values, Class439.smethod_0(-435279998), 0, string.Empty);
									if (strValue3.IndexOf(Class439.smethod_0(-435280011)) != -1)
									{
										try
										{
											string[] array = strValue3.Replace(Class439.smethod_0(-435280011), string.Empty).Trim().Split(' ');
											MessageSequenceNumberOut = int.Parse(array[0]);
										}
										catch (Exception)
										{
										}
									}
									if (!TimerControl.Enabled)
									{
										TimerControl.Enabled = true;
									}
									break;
								}
								case '8':
									ProcessExecutionReport(key_values);
									break;
								case '9':
								{
									GClass76 gClass2 = new GClass76();
									gClass2.ordStatus_0 = ordStatus.CANCEL_REJECTED;
									gClass2.string_1 = GetStrValue(key_values, Class439.smethod_0(-435279948), 0, string.Empty);
									gClass2.string_2 = GetStrValue(key_values, Class439.smethod_0(-435280087), 0, string.Empty);
									gClass2.string_3 = GetStrValue(key_values, Class439.smethod_0(-435280089), 0, string.Empty);
									gClass2.string_4 = GetStrValue(key_values, Class439.smethod_0(-435279998), 0, string.Empty);
									gClass2.string_5 = GetStrValue(key_values, Class439.smethod_0(-435280067), 0, string.Empty);
									this.OnOrderUpdate?.Invoke(this, gClass2.method_0());
									break;
								}
								case 'j':
									ScanOnReject(key_values, sessionLevel: false);
									ProcessBuisnessRejectMessage(key_values);
									break;
								case 'i':
									ProcessMassQuoteUpdate(key_values);
									break;
								case 'S':
									ProcessQuoteUpdate(key_values);
									break;
								case 'W':
								case 'X':
									RefreshCounter++;
									ProcessMarketDataUpdate(key_values, messageType == Class439.smethod_0(-435280118));
									break;
								case 'Y':
								{
									string text2 = GetStrValue(key_values, Class439.smethod_0(-435279998), 0, string.Empty);
									if (ScanIsScanSymbolReject(key_values))
									{
										break;
									}
									if (text2 == string.Empty)
									{
										string strValue = GetStrValue(key_values, Class439.smethod_0(-435280126), 0, string.Empty);
										string strValue2 = GetStrValue(key_values, Class439.smethod_0(-435280103), 0, string.Empty);
										text2 = ((!(strValue2 == Class439.smethod_0(-435408758))) ? (Class439.smethod_0(-435280182) + strValue + Class439.smethod_0(-435280165) + strValue2) : (Class439.smethod_0(-435280108) + strValue));
									}
									this.OnSubscriptionFailed?.Invoke(this, text2);
									break;
								}
								case 'y':
									ScanOnSecurityList(key_values);
									break;
								}
							}
						}
						if (saveFixLogs && (fullLog || (messageType != Class439.smethod_0(-435319864) && messageType != Class439.smethod_0(-435280118) && messageType != Class439.smethod_0(-435408758) && messageType != Class439.smethod_0(-435389800) && messageType != Class439.smethod_0(-435361017))))
						{
							stringBuilder.Append(text);
						}
					}
					if (saveFixLogs && stringBuilder.Length > 0)
					{
						WriteToLog(Class439.smethod_0(-435280235) + stringBuilder.ToString());
					}
				}
			}
			catch (Exception ex4)
			{
				if (result != null)
				{
					if (!result.Contains(Class439.smethod_0(-435280446)))
					{
						WriteToLog(Class439.smethod_0(-435280287) + ex4.Message + Class439.smethod_0(-435280318) + ex4.StackTrace + Class439.smethod_0(-435280297) + result);
					}
					else
					{
						WriteToLog(Class439.smethod_0(-435280235) + result);
					}
					if (result.Contains(Class439.smethod_0(-435280327)) && ex4.StackTrace.Contains(Class439.smethod_0(-435280332)))
					{
						inMessageList.Enqueue(result);
					}
				}
				if (Status != ConnectionStatus.DISCONNECTED && Status != ConnectionStatus.BROKEN && result != null && !result.Contains(Class439.smethod_0(-435280446)))
				{
					Status = ConnectionStatus.BROKEN;
					if (this.OnConnectionStatusChanged != null)
					{
						this.OnConnectionStatusChanged(this, Status);
					}
					if (!TimerControl.Enabled)
					{
						TimerControl.Enabled = true;
					}
					break;
				}
			}
			Thread.Sleep(1);
		}
	}

	private void ProcessBuisnessRejectMessage(string[] key_values)
	{
		if (_sessionType == SessionQualifier.QUOTE)
		{
			return;
		}
		string strValue = GetStrValue(key_values, Class439.smethod_0(-435279998), 0, Class439.smethod_0(-435408758));
		string strValue2 = GetStrValue(key_values, Class439.smethod_0(-435279379), 0, Class439.smethod_0(-435408758));
		if (_Provider == FIXProvider.CTRADER && strValue2 != Class439.smethod_0(-435408758))
		{
			FXOrder fXOrder = new FXOrder();
			fXOrder.ClientOrderId = strValue2.ToString();
			fXOrder.Status = ordStatus.REJECTED;
			fXOrder.Comment = strValue;
			this.OnOrderUpdate?.Invoke(this, fXOrder);
		}
		string strValue3 = GetStrValue(key_values, Class439.smethod_0(-435279965), 0, string.Empty);
		if ((_Provider != FIXProvider.FORTEX_DIRECT && _Provider != FIXProvider.ISAM) || !(strValue3 == Class439.smethod_0(-435280386)))
		{
			return;
		}
		GClass76 gClass = new GClass76();
		gClass.ordStatus_0 = ordStatus.REJECTED;
		gClass.string_4 = strValue;
		gClass.int_0 = GetIntValue(key_values, Class439.smethod_0(-435279938), 0, 0);
		int num = SentMessages.Count - 1;
		while (num >= 0)
		{
			string[] key_values2 = SentMessages[num].Split('\u0001');
			if (GetIntValue(key_values2, Class439.smethod_0(-435280875), 0, 0) != gClass.int_0)
			{
				num--;
				continue;
			}
			gClass.string_1 = GetStrValue(key_values2, Class439.smethod_0(-435279948), 0, string.Empty);
			gClass.string_0 = GetStrValue(key_values2, Class439.smethod_0(-435279368), 0, string.Empty);
			gClass.ordSide_0 = ((GetIntValue(key_values2, Class439.smethod_0(-435279370), 0, 1) != 1) ? ordSide.SELL : ordSide.BUY);
			break;
		}
		this.OnOrderUpdate?.Invoke(this, gClass.method_0());
	}

	private void ProcessMassQuoteUpdateSaxo(string[] key_values)
	{
		string strValue = GetStrValue(key_values, Class439.smethod_0(-435279412), 0, string.Empty);
		GClass47 symbolByExchangeID = SymbolsList.GetSymbolByExchangeID(strValue);
		if (symbolByExchangeID == null)
		{
			return;
		}
		symbolByExchangeID.gclass21_0.list_0.Clear();
		symbolByExchangeID.gclass21_0.list_1.Clear();
		int intValue = GetIntValue(key_values, Class439.smethod_0(-435279397), 0, 0);
		string key = Class439.smethod_0(-435279402);
		int num = GetStrIndex(key_values, key, 0);
		for (int i = 0; i < intValue; i++)
		{
			int strIndex = GetStrIndex(key_values, key, num + 1);
			string[] array = null;
			if (strIndex == -1)
			{
				array = new string[key_values.Length - num];
				Array.Copy(key_values, num, array, 0, key_values.Length - num);
			}
			else
			{
				array = new string[strIndex - num];
				Array.Copy(key_values, num, array, 0, strIndex - num);
			}
			int intValue2 = GetIntValue(array, Class439.smethod_0(-435279443), 0, 0);
			for (int j = 0; j < intValue2; j++)
			{
				string strValue2 = GetStrValue(array, Class439.smethod_0(-435279432), 0, string.Empty);
				int num2 = (int)GetDoubleValue(array, Class439.smethod_0(-435279433), 0, 0.0);
				int num3 = (int)GetDoubleValue(array, Class439.smethod_0(-435279486), 0, 0.0);
				double doubleValue = GetDoubleValue(array, Class439.smethod_0(-435279463), 0, 0.0);
				double doubleValue2 = GetDoubleValue(array, Class439.smethod_0(-435279468), 0, 0.0);
				if (num2 >= 0 && doubleValue >= 0.0)
				{
					GClass41 item = new GClass41(doubleValue, num2, strValue2.ToString());
					symbolByExchangeID?.gclass21_0.list_0.Add(item);
				}
				if (num3 >= 0 && doubleValue2 >= 0.0)
				{
					GClass41 item2 = new GClass41(doubleValue2, num3, strValue2.ToString());
					symbolByExchangeID?.gclass21_0.list_1.Add(item2);
				}
			}
			num = strIndex;
		}
		if (symbolByExchangeID != null && symbolByExchangeID.method_10())
		{
			this.OnNewQuote?.Invoke(this, symbolByExchangeID);
		}
	}

	private void ProcessMassQuoteUpdate(string[] key_values)
	{
		if (_Provider == FIXProvider.SAXO_BANK)
		{
			ProcessMassQuoteUpdateSaxo(key_values);
			return;
		}
		string strValue = GetStrValue(key_values, Class439.smethod_0(-435279517), 0, string.Empty);
		try
		{
			int intValue = GetIntValue(key_values, Class439.smethod_0(-435279397), 0, 0);
			string key = Class439.smethod_0(-435279402);
			int num = GetStrIndex(key_values, key, 0);
			for (int i = 0; i < intValue; i++)
			{
				int strIndex = GetStrIndex(key_values, key, num + 1);
				string[] array = null;
				if (strIndex == -1)
				{
					array = new string[key_values.Length - num];
					Array.Copy(key_values, num, array, 0, key_values.Length - num);
				}
				else
				{
					array = new string[strIndex - num];
					Array.Copy(key_values, num, array, 0, strIndex - num);
				}
				string strValue2 = GetStrValue(array, Class439.smethod_0(-435279402), 0, string.Empty);
				int intValue2 = GetIntValue(array, Class439.smethod_0(-435279443), 0, 0);
				GClass47 symbolByUnicnum = SymbolsList.GetSymbolByUnicnum(int.Parse(strValue2));
				if (symbolByUnicnum != null)
				{
					for (int j = 0; j < intValue2; j++)
					{
						int intValue3 = GetIntValue(array, Class439.smethod_0(-435279432), 0, 0);
						int num2 = (int)GetDoubleValue(array, Class439.smethod_0(-435279433), 0, -2.0);
						int num3 = (int)GetDoubleValue(array, Class439.smethod_0(-435279486), 0, -2.0);
						double doubleValue = GetDoubleValue(array, Class439.smethod_0(-435279490), 0, -2.0);
						double doubleValue2 = GetDoubleValue(array, Class439.smethod_0(-435279499), 0, -2.0);
						bool flag = false;
						bool flag2 = false;
						for (int k = 0; k < symbolByUnicnum.gclass21_0.list_0.Count; k++)
						{
							if (symbolByUnicnum.gclass21_0.list_0[k].string_0 == intValue3.ToString() && (num2 >= 0 || num2 == -1 || doubleValue > 0.0))
							{
								if (num2 >= 0)
								{
									symbolByUnicnum.gclass21_0.list_0[k].double_1 = num2;
								}
								else if (num2 == -1)
								{
									symbolByUnicnum.gclass21_0.list_0[k].string_0 = string.Empty;
								}
								if (doubleValue >= 0.0)
								{
									symbolByUnicnum.gclass21_0.list_0[k].double_0 = doubleValue;
								}
								flag = true;
							}
						}
						for (int l = 0; l < symbolByUnicnum.gclass21_0.list_1.Count; l++)
						{
							if (symbolByUnicnum.gclass21_0.list_1[l].string_0 == intValue3.ToString() && (num3 >= 0 || num3 == -1 || doubleValue2 > 0.0))
							{
								if (num3 >= 0)
								{
									symbolByUnicnum.gclass21_0.list_1[l].double_1 = num3;
								}
								else if (num3 == -1)
								{
									symbolByUnicnum.gclass21_0.list_1[l].string_0 = string.Empty;
								}
								if (doubleValue2 >= 0.0)
								{
									symbolByUnicnum.gclass21_0.list_1[l].double_0 = doubleValue2;
								}
								flag2 = true;
							}
						}
						if (!flag && (num2 >= 0 || doubleValue >= 0.0))
						{
							GClass41 item = new GClass41(doubleValue, num2, intValue3.ToString());
							symbolByUnicnum?.gclass21_0.list_0.Add(item);
						}
						if (!flag2 && (num3 >= 0 || doubleValue2 >= 0.0))
						{
							GClass41 item2 = new GClass41(doubleValue2, num3, intValue3.ToString());
							symbolByUnicnum?.gclass21_0.list_1.Add(item2);
						}
						symbolByUnicnum.gclass21_0.list_0.RemoveAll(Class700.class700_0.method_2);
						symbolByUnicnum.gclass21_0.list_1.RemoveAll(Class700.class700_0.method_3);
						if (symbolByUnicnum == null)
						{
							continue;
						}
						if (symbolByUnicnum.method_10())
						{
							try
							{
								this.OnNewQuote?.Invoke(this, symbolByUnicnum);
							}
							catch (Exception ex)
							{
								if (!ex.Message.Contains(Class439.smethod_0(-435279552)))
								{
									WriteToLog(Class439.smethod_0(-435279581) + ex.Message);
								}
							}
						}
						if (symbolByUnicnum.double_4 == 0.0 || double.IsNaN(symbolByUnicnum.double_4) || double.IsInfinity(symbolByUnicnum.double_4) || symbolByUnicnum.double_5 == 0.0 || double.IsNaN(symbolByUnicnum.double_5) || double.IsInfinity(symbolByUnicnum.double_5))
						{
							WriteToLog(string.Format(Class439.smethod_0(-435279589), symbolByUnicnum.double_4, symbolByUnicnum.double_5, symbolByUnicnum.Name));
							if (AsyncConnect.IsConnected)
							{
								AsyncConnect.CloseAsync();
							}
							return;
						}
					}
				}
				num = strIndex;
			}
		}
		catch (Exception ex2)
		{
			WriteToLog(Class439.smethod_0(-435279649) + ex2.Message);
		}
		if (strValue != string.Empty)
		{
			SendMessage(MassQuoteAknowledgement(strValue));
		}
	}

	private void ProcessQuoteUpdate(string[] key_values)
	{
		GClass47 gClass = null;
		GetStrValue(key_values, Class439.smethod_0(-435279412), 0, string.Empty);
		string strValue = GetStrValue(key_values, Class439.smethod_0(-435279368), 0, string.Empty);
		gClass = SymbolsList.GetSymbolByName(strValue);
		if (gClass != null)
		{
			double double_ = gClass.double_4;
			double double_2 = gClass.double_5;
			double double_3 = gClass.double_6;
			double double_4 = gClass.double_7;
			if (Math.Abs(gClass.double_4) < 1E-06)
			{
				gClass.double_4 = double_;
				gClass.double_6 = double_3;
			}
			if (Math.Abs(gClass.double_5) < 1E-06)
			{
				gClass.double_5 = double_2;
				gClass.double_7 = double_4;
			}
			gClass.double_4 = GetDoubleValue(key_values, Class439.smethod_0(-435279463), 0, 0.0);
			gClass.double_5 = GetDoubleValue(key_values, Class439.smethod_0(-435279468), 0, 0.0);
			gClass.double_6 = GetDoubleValue(key_values, Class439.smethod_0(-435279433), 0, 0.0);
			gClass.double_7 = GetDoubleValue(key_values, Class439.smethod_0(-435279486), 0, 0.0);
			if (Math.Abs(gClass.double_4 - double_) > 1E-06 || Math.Abs(gClass.double_5 - double_2) > 1E-06 || Math.Abs(gClass.double_7 - double_4) > 1E-06 || Math.Abs(gClass.double_6 - double_3) > 1E-06)
			{
				gClass.dateTime_0 = DateTime.Now;
				gClass.dateTime_1 = DateTime.Now;
				this.OnNewQuote?.Invoke(this, gClass);
			}
		}
	}

	private void ProcessMarketDataUpdate(string[] key_values, bool snapshot)
	{
		GClass47 gClass = null;
		string strValue = GetStrValue(key_values, Class439.smethod_0(-435280126), 0, string.Empty);
		string strValue2 = GetStrValue(key_values, Class439.smethod_0(-435279708), 0, Class439.smethod_0(-435408758));
		string strValue3 = GetStrValue(key_values, Class439.smethod_0(-435279368), 0, string.Empty);
		if (_Provider != FIXProvider.IGGROUP && _Provider != FIXProvider.I_SMART_HIVE)
		{
			if (_Provider != FIXProvider.CMC)
			{
				gClass = ((_Provider == FIXProvider.LMAX) ? SymbolsList.GetSymbolByUnicnum(int.Parse(strValue2)) : ((_Provider == FIXProvider.CTRADER) ? SymbolsList.GetSymbolByUnicnum(int.Parse(strValue3)) : ((_Provider != FIXProvider.XTRD) ? SymbolsList.GetSymbolByName(strValue3) : SymbolsList.FindFirstSymbol(strValue3 + Class439.smethod_0(-435406000) + GetStrValue(key_values, Class439.smethod_0(-435279730), 0, string.Empty)))));
			}
			else if (strValue3 != Class439.smethod_0(-435279694))
			{
				gClass = SymbolsList.GetSymbolByName(strValue3);
			}
			else
			{
				foreach (GClass66 item in listSecurityInfo)
				{
					if (item.string_1 == strValue2)
					{
						gClass = SymbolsList.GetSymbolByName(item.string_0);
					}
				}
			}
		}
		else
		{
			gClass = SymbolsList.GetSymbolByUnicnum(int.Parse(strValue));
		}
		bool isScanSymbol = false;
		if (gClass == null)
		{
			gClass = ScanFindSymbol(strValue3);
			if (gClass == null)
			{
				return;
			}
			isScanSymbol = true;
		}
		if (_Provider != FIXProvider.XTRD || snapshot)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
		}
		int intValue = GetIntValue(key_values, Class439.smethod_0(-435279739), 0, 0);
		string key = Class439.smethod_0(-435279728);
		if (!snapshot && _Provider == FIXProvider.XTRD)
		{
			key = Class439.smethod_0(-435279761);
		}
		int strIndex = GetStrIndex(key_values, key, 0);
		for (int i = 0; i < intValue; i++)
		{
			GClass41 gClass2 = new GClass41(GetDoubleValue(key_values, Class439.smethod_0(-435279750), strIndex, 0.0), GetDoubleValue(key_values, Class439.smethod_0(-435279759), strIndex, 0.0), i.ToString());
			if (_Provider == FIXProvider.PRIMEXM)
			{
				gClass2.string_0 = GetIntValue(key_values, Class439.smethod_0(-435279432), strIndex, 0).ToString();
			}
			if (_Provider == FIXProvider.ADSS || _Provider == FIXProvider.XENFIN)
			{
				if (GetIntValue(key_values, Class439.smethod_0(-435279728), strIndex, 0) == 0)
				{
					gClass.PriceRouteSell = GetStrValue(key_values, Class439.smethod_0(-435279432), strIndex, string.Empty);
				}
				else
				{
					gClass.PriceRouteBuy = GetStrValue(key_values, Class439.smethod_0(-435279432), strIndex, string.Empty);
				}
				gClass.MinOrderSize = GetDoubleValue(key_values, Class439.smethod_0(-435279796), strIndex, 0.0);
				gClass.MaxOrderSize = GetDoubleValue(key_values, Class439.smethod_0(-435279783), strIndex, 0.0);
			}
			if (_Provider == FIXProvider.CTRADER)
			{
				gClass2.string_1 = GetStrValue(key_values, Class439.smethod_0(-435279761), strIndex, Class439.smethod_0(-435408758));
				if (gClass2.string_1 != Class439.smethod_0(-435408758))
				{
					strIndex = GetStrIndex(key_values, key, strIndex + 1);
					continue;
				}
			}
			if (_Provider == FIXProvider.SPOTEX)
			{
				gClass2.string_1 = GetStrValue(key_values, Class439.smethod_0(-435279761), strIndex, Class439.smethod_0(-435408758));
				if (gClass2.string_1 == Class439.smethod_0(-435416458))
				{
					strIndex = GetStrIndex(key_values, key, strIndex + 1);
					continue;
				}
			}
			if (_Provider == FIXProvider.ONEZERO)
			{
				gClass2.string_1 = GetStrValue(key_values, Class439.smethod_0(-435279761), strIndex, Class439.smethod_0(-435374710));
				if (gClass2.string_1 != Class439.smethod_0(-435374710))
				{
					strIndex = GetStrIndex(key_values, key, strIndex + 1);
					continue;
				}
			}
			if (_Provider == FIXProvider.PFD || _Provider == FIXProvider.CIRCLEMARKETS)
			{
				gClass2.string_1 = GetStrValue(key_values, Class439.smethod_0(-435279830), strIndex, Class439.smethod_0(-435374710));
				if (gClass2.string_1 != Class439.smethod_0(-435374710))
				{
					strIndex = GetStrIndex(key_values, key, strIndex + 1);
					continue;
				}
			}
			if (_Provider == FIXProvider.EASYFIX)
			{
				try
				{
					if (GetIntValue(key_values, Class439.smethod_0(-435279728), strIndex, 0) == 0)
					{
						Balance = GetDoubleValue(key_values, Class439.smethod_0(-435279998), strIndex, 0.0);
					}
				}
				catch
				{
				}
				try
				{
					if (GetIntValue(key_values, Class439.smethod_0(-435279728), strIndex, 0) == 1)
					{
						Equity = GetDoubleValue(key_values, Class439.smethod_0(-435279998), strIndex, 0.0);
					}
				}
				catch
				{
				}
			}
			if ((_Provider == FIXProvider.XTRD || _Provider == FIXProvider.TRADING_TECHNOLOGIES) && !snapshot)
			{
				int intValue2 = GetIntValue(key_values, Class439.smethod_0(-435279728), strIndex, 0);
				int intValue3 = GetIntValue(key_values, Class439.smethod_0(-435279761), strIndex, 0);
				gClass.gclass21_0.method_4(intValue2, string.Empty, gClass2.double_1, gClass2.double_0, intValue3, bool_0: false);
			}
			else if (_Provider == FIXProvider.FASTMATCH)
			{
				gClass.double_4 = GetDoubleValue(key_values, Class439.smethod_0(-435279839), strIndex, 0.0);
				gClass.double_5 = GetDoubleValue(key_values, Class439.smethod_0(-435279812), strIndex, 0.0);
				this.OnNewQuote?.Invoke(this, gClass);
			}
			else if (GetIntValue(key_values, Class439.smethod_0(-435279728), strIndex, 0) == 0)
			{
				gClass.gclass21_0.list_0.Add(gClass2);
			}
			else if (GetIntValue(key_values, Class439.smethod_0(-435279728), strIndex, 0) == 1)
			{
				gClass.gclass21_0.list_1.Add(gClass2);
			}
			strIndex = GetStrIndex(key_values, key, strIndex + 1);
		}
		if (!gClass.method_10())
		{
			return;
		}
		try
		{
			if (isScanSymbol)
			{
				ScanRaiseQuote(gClass);
			}
			else
			{
				this.OnNewQuote?.Invoke(this, gClass);
			}
		}
		catch (Exception ex)
		{
			WriteToLog(Class439.smethod_0(-435279581) + ex.Message);
		}
	}

	private void ProcessExecutionReport(string[] key_values)
	{
		GClass47 gClass = null;
		string strValue = GetStrValue(key_values, Class439.smethod_0(-435279708), 0, Class439.smethod_0(-435408758));
		string strValue2 = GetStrValue(key_values, Class439.smethod_0(-435279368), 0, string.Empty);
		if (_Provider == FIXProvider.IB && GetStrValue(key_values, Class439.smethod_0(-435279861), 0, string.Empty) != string.Empty)
		{
			strValue2 = GetStrValue(key_values, Class439.smethod_0(-435279861), 0, string.Empty);
		}
		if (_Provider != FIXProvider.CMC && _Provider != FIXProvider.IGGROUP)
		{
			gClass = ((_Provider == FIXProvider.LMAX) ? SymbolsList.GetSymbolByUnicnum(int.Parse(strValue)) : ((_Provider == FIXProvider.CTRADER) ? SymbolsList.GetSymbolByUnicnum(int.Parse(strValue2)) : ((_Provider == FIXProvider.XTRD) ? SymbolsList.FindFirstSymbol(strValue2 + Class439.smethod_0(-435406000) + GetStrValue(key_values, Class439.smethod_0(-435279865), 0, string.Empty) + Class439.smethod_0(-435406000) + GetStrValue(key_values, Class439.smethod_0(-435279854), 0, string.Empty)) : ((!(_Account == Class439.smethod_0(-435278871)) || _Provider != FIXProvider.PRIMEXM) ? SymbolsList.GetSymbolByName(strValue2) : SymbolsList.FindFirstSymbol(strValue2)))));
		}
		else if (strValue2 != Class439.smethod_0(-435279694))
		{
			gClass = SymbolsList.GetSymbolByName(strValue2);
		}
		else
		{
			foreach (GClass66 item in listSecurityInfo)
			{
				if (item.string_1 == strValue)
				{
					gClass = SymbolsList.GetSymbolByName(item.string_0);
				}
			}
		}
		GClass76 gClass2 = new GClass76();
		if (gClass != null)
		{
			gClass2.string_0 = gClass.Name;
		}
		else
		{
			gClass2.string_0 = strValue2;
		}
		gClass2.string_1 = GetStrValue(key_values, Class439.smethod_0(-435279948), 0, string.Empty);
		gClass2.string_2 = GetStrValue(key_values, Class439.smethod_0(-435280087), 0, string.Empty);
		gClass2.string_3 = GetStrValue(key_values, Class439.smethod_0(-435280089), 0, string.Empty);
		switch (GetIntValue(key_values, Class439.smethod_0(-435279370), 0, 0))
		{
		case 2:
			gClass2.ordSide_0 = ordSide.SELL;
			break;
		case 1:
			gClass2.ordSide_0 = ordSide.BUY;
			break;
		}
		string strValue3 = GetStrValue(key_values, Class439.smethod_0(-435278849), 0, string.Empty);
		if (!(strValue3 == Class439.smethod_0(-435416498)) && !(strValue3 == Class439.smethod_0(-435278859)))
		{
			if (!(strValue3 == Class439.smethod_0(-435416458)) && !(strValue3 == Class439.smethod_0(-435409133)))
			{
				if (strValue3 == Class439.smethod_0(-435416506))
				{
					gClass2.ordType_0 = ordType.STOP;
				}
			}
			else
			{
				gClass2.ordType_0 = ordType.LIMIT;
			}
		}
		else
		{
			gClass2.ordType_0 = ordType.MARKET;
		}
		switch (GetIntValue(key_values, Class439.smethod_0(-435278899), 0, 0))
		{
		case 0:
			gClass2.ordTimeInForce_0 = ordTimeInForce.DAY;
			break;
		case 1:
			gClass2.ordTimeInForce_0 = ordTimeInForce.GTC;
			break;
		case 3:
			gClass2.ordTimeInForce_0 = ordTimeInForce.IOC;
			break;
		case 4:
			gClass2.ordTimeInForce_0 = ordTimeInForce.FOK;
			break;
		}
		gClass2.double_0 = GetDoubleValue(key_values, Class439.smethod_0(-435278885), 0, 0.0);
		gClass2.double_1 = GetDoubleValue(key_values, Class439.smethod_0(-435278895), 0, 0.0);
		gClass2.double_2 = GetDoubleValue(key_values, Class439.smethod_0(-435278929), 0, 0.0);
		gClass2.double_3 = GetDoubleValue(key_values, Class439.smethod_0(-435278918), 0, 0.0);
		gClass2.double_5 = GetDoubleValue(key_values, Class439.smethod_0(-435278928), 0, 0.0);
		gClass2.double_6 = GetDoubleValue(key_values, Class439.smethod_0(-435278962), 0, 0.0);
		gClass2.double_7 = GetDoubleValue(key_values, Class439.smethod_0(-435278969), 0, 0.0);
		gClass2.double_8 = GetDoubleValue(key_values, Class439.smethod_0(-435278947), 0, 0.0);
		string strValue4 = GetStrValue(key_values, Class439.smethod_0(-435278997), 0, Class439.smethod_0(-435408758));
		if (strValue4 != null)
		{
			int length = strValue4.Length;
			if (length == 1)
			{
				switch (strValue4[0])
				{
				case 'C':
					gClass2.ordStatus_0 = ordStatus.CANCELED;
					break;
				case '0':
				case 'A':
					gClass2.ordStatus_0 = ordStatus.OPENED;
					break;
				case '1':
					gClass2.ordStatus_0 = ordStatus.PARTIALY_FILLED;
					break;
				case '2':
					gClass2.ordStatus_0 = ordStatus.FILLED;
					break;
				case '4':
					gClass2.ordStatus_0 = ordStatus.CANCELED;
					break;
				case '8':
					gClass2.ordStatus_0 = ordStatus.REJECTED;
					break;
				}
			}
		}
		if (_Provider == FIXProvider.DUCASCOPY && strValue4 == Class439.smethod_0(-435416458) && gClass2.double_3 < gClass2.double_0)
		{
			gClass2.ordStatus_0 = ordStatus.PARTIALY_FILLED;
		}
		string strValue5 = GetStrValue(key_values, Class439.smethod_0(-435279007), 0, Class439.smethod_0(-435408758));
		if (strValue5 != null)
		{
			int length = strValue5.Length;
			if (length == 1)
			{
				switch (strValue5[0])
				{
				case '4':
					gClass2.execType_0 = ExecType.CANCELED;
					break;
				case '5':
					gClass2.execType_0 = ExecType.REPLACE;
					break;
				case '8':
					gClass2.execType_0 = ExecType.REJECTED;
					break;
				case 'F':
					gClass2.execType_0 = ExecType.TRADE;
					break;
				case 'C':
					gClass2.execType_0 = ExecType.CANCELED;
					break;
				case '0':
				case 'A':
					gClass2.execType_0 = ExecType.NEW;
					break;
				}
			}
		}
		gClass2.string_4 = GetStrValue(key_values, Class439.smethod_0(-435279998), 0, string.Empty);
		gClass2.string_5 = GetStrValue(key_values, Class439.smethod_0(-435280067), 0, string.Empty);
		gClass2.dateTime_0 = DateTime.Now;
		string strValue6 = GetStrValue(key_values, Class439.smethod_0(-435278980), 0, string.Empty);
		if (strValue6 != string.Empty && (_Provider == FIXProvider.CTRADER || _Provider == FIXProvider.BJF || _Provider == FIXProvider.EASYFIX))
		{
			gClass2.string_6 = strValue6;
			if (strValue6 != Class439.smethod_0(-435402251) && strValue6 != Class439.smethod_0(-435294462))
			{
				gClass2.string_2 = strValue6;
			}
			if (!gClass2.string_1.Contains(Class439.smethod_0(-435279029)) && (strValue6 == Class439.smethod_0(-435402251) || strValue6 == Class439.smethod_0(-435294462)))
			{
				gClass2.string_6 = gClass2.string_2;
			}
		}
		if (_Provider == FIXProvider.FXCM)
		{
			if (strValue4 == Class439.smethod_0(-435358703) && gClass2.execType_0 == ExecType.TRADE)
			{
				gClass2.ordStatus_0 = ordStatus.FILLED;
			}
			gClass2.string_6 = GetStrValue(key_values, Class439.smethod_0(-435279022), 0, string.Empty);
		}
		if (_Provider == FIXProvider.KEY_TO_MARKETS)
		{
			gClass2.string_6 = GetStrValue(key_values, Class439.smethod_0(-435280087), 0, string.Empty);
		}
		if (_Provider == FIXProvider.GOLD_I)
		{
			gClass2.string_6 = GetStrValue(key_values, Class439.smethod_0(-435280089), 0, string.Empty);
		}
		if (_Provider == FIXProvider.DXTRADE)
		{
			gClass2.string_6 = GetStrValue(key_values, Class439.smethod_0(-435279058), 0, string.Empty);
		}
		if (_Provider == FIXProvider.EASYFIX && gClass2.string_4 != string.Empty && gClass2.ordStatus_0 == ordStatus.FILLED)
		{
			try
			{
				string[] array = gClass2.string_4.Split(';');
				gClass2.double_11 = Convert.ToDouble(array[0]);
				gClass2.double_12 = Convert.ToDouble(array[1]);
				gClass2.double_10 = Convert.ToDouble(array[2]);
			}
			catch
			{
			}
		}
		this.OnOrderUpdate?.Invoke(this, gClass2.method_0());
	}

	public string LogonMessage()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_Provider == FIXProvider.IGGROUP)
		{
			stringBuilder.Append(Class439.smethod_0(-435279046));
		}
		stringBuilder.Append(Class439.smethod_0(-435279089));
		stringBuilder.Append(Class439.smethod_0(-435279077) + Options.int_0 + Class439.smethod_0(-435388342));
		if ((!Options.bool_0 || _sessionType != 0) && (!Options.bool_1 || _sessionType != SessionQualifier.TRADE) && MessageSequenceNumberOut != 1)
		{
			stringBuilder.Append(Class439.smethod_0(-435279133));
		}
		else
		{
			stringBuilder.Append(Class439.smethod_0(-435279082));
		}
		if (_username != string.Empty)
		{
			stringBuilder.Append(Class439.smethod_0(-435279108) + _username + Class439.smethod_0(-435388342));
		}
		if (_password != string.Empty)
		{
			if (_Provider == FIXProvider.TRADING_TECHNOLOGIES)
			{
				stringBuilder.Append(Class439.smethod_0(-435279157) + _password + Class439.smethod_0(-435388342));
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435279167) + _password + Class439.smethod_0(-435388342));
			}
		}
		if (_Provider == FIXProvider.CMC)
		{
			stringBuilder.Append(Class439.smethod_0(-435279140) + Options.int_3 + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.CURRENEX)
		{
			stringBuilder.Append(Class439.smethod_0(-435279191));
		}
		if (_Provider == FIXProvider.XENFIN)
		{
			stringBuilder.Append(Class439.smethod_0(-435279195));
		}
		if (_Provider == FIXProvider.SOFT_FX)
		{
			stringBuilder.Append(Class439.smethod_0(-435279180));
		}
		if (_Provider == FIXProvider.GCEX)
		{
			stringBuilder.Append(Class439.smethod_0(-435279207) + _username + Class439.smethod_0(-435388342));
			stringBuilder.Append(Class439.smethod_0(-435280067) + _Account + Class439.smethod_0(-435388342));
		}
		string text = ConstructHeader(SessionMessageCode(SessionMessageType.Logon), stringBuilder.ToString());
		string text2 = ConstructTrailer(text + stringBuilder);
		return (text + stringBuilder?.ToString() + text2).Replace('|', '\u0001');
	}

	public void OnTimerControlReconnect(object sender, ElapsedEventArgs e)
	{
		Connect();
	}

	public void OnHeartBeatTimer(object sender, ElapsedEventArgs e)
	{
		if (Status == ConnectionStatus.CONNECTED)
		{
			if (SendOrdersInQuery && _sessionType == SessionQualifier.TRADE)
			{
				GClass76 gClass = new GClass76();
				gClass.string_4 = Class439.smethod_0(-435377094);
				ordersQueue.Enqueue(gClass);
			}
			else
			{
				SendMessage(HeartbeatMessage(string.Empty));
			}
		}
	}

	public string MassQuoteAknowledgement(string quoteID = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (quoteID != string.Empty)
		{
			stringBuilder.Append(Class439.smethod_0(-435279517) + quoteID + Class439.smethod_0(-435388342));
		}
		string text = ConstructHeader(ApplicationMessageCode(ApplicationMessageType.MassQuoteAknowledgement), stringBuilder.ToString());
		string text2 = ConstructTrailer(text + stringBuilder);
		return (text + stringBuilder.ToString() + text2).Replace('|', '\u0001');
	}

	public string HeartbeatMessage(string testRequestID = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (testRequestID != string.Empty)
		{
			stringBuilder.Append(Class439.smethod_0(-435279212));
		}
		string text = ConstructHeader(SessionMessageCode(SessionMessageType.Heartbeat), stringBuilder.ToString());
		string text2 = ConstructTrailer(text);
		return (text + text2).Replace('|', '\u0001');
	}

	public string TestRequestMessage(string testRequestID = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (testRequestID != string.Empty)
		{
			stringBuilder.Append(Class439.smethod_0(-435279905) + testRequestID + Class439.smethod_0(-435388342));
		}
		else
		{
			stringBuilder.Append(Class439.smethod_0(-435279212));
		}
		string text = ConstructHeader(SessionMessageCode(SessionMessageType.TestRequest), stringBuilder.ToString());
		string text2 = ConstructTrailer(text + stringBuilder);
		return (text + stringBuilder.ToString() + text2).Replace('|', '\u0001');
	}

	public string ResendRequestMessage(int startMessageNum)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Class439.smethod_0(-435279958) + startMessageNum + Class439.smethod_0(-435388342));
		stringBuilder.Append(Class439.smethod_0(-435279260));
		string text = ConstructHeader(SessionMessageCode(SessionMessageType.Resend), stringBuilder.ToString());
		string text2 = ConstructTrailer(text + stringBuilder);
		return (text + stringBuilder.ToString() + text2).Replace('|', '\u0001');
	}

	public string LogoutMessage()
	{
		string text = ConstructHeader(SessionMessageCode(SessionMessageType.Logout), string.Empty);
		string text2 = ConstructTrailer(text);
		return (text + text2).Replace('|', '\u0001');
	}

	public string SequenceResetMessage(int rejectSequenceNumber)
	{
		int messageSequenceNumberOut = MessageSequenceNumberOut;
		StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435279248));
		stringBuilder.Append(Class439.smethod_0(-435279283) + (MessageSequenceNumberOut + 2) + Class439.smethod_0(-435388342));
		string text = ConstructHeader(SessionMessageCode(SessionMessageType.SequenceReset), string.Empty);
		string text2 = ConstructTrailer(text + stringBuilder);
		MessageSequenceNumberOut = messageSequenceNumberOut;
		return (text + stringBuilder?.ToString() + text2).Replace('|', '\u0001');
	}

	public string SecurityListRequest()
	{
		StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435279269));
		stringBuilder.Append(Class439.smethod_0(-435279320));
		stringBuilder.Append(Class439.smethod_0(-435279323));
		stringBuilder.Append(Class439.smethod_0(-435279306));
		string text = ConstructHeader(Class439.smethod_0(-435279357), stringBuilder.ToString());
		string text2 = ConstructTrailer(text + stringBuilder);
		return (text + stringBuilder?.ToString() + text2).Replace('|', '\u0001');
	}

	public string OrderStatusRequest()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Class439.smethod_0(-435279333) + Guid.NewGuid().ToString() + Class439.smethod_0(-435388342));
		stringBuilder.Append(Class439.smethod_0(-435279343));
		string text = ConstructHeader(Class439.smethod_0(-435278361), stringBuilder.ToString());
		string text2 = ConstructTrailer(text + stringBuilder);
		return (text + stringBuilder?.ToString() + text2).Replace('|', '\u0001');
	}

	private void SubsribeAllSymbols()
	{
		foreach (GClass47 symbols in SymbolsList)
		{
			symbols.gclass21_0.list_0.Clear();
			symbols.gclass21_0.list_1.Clear();
			int subscriptionRequestType = 1;
			if (_Provider == FIXProvider.NEXUSPRIME)
			{
				subscriptionRequestType = 0;
			}
			if (_Provider == FIXProvider.SAXO_BANK)
			{
				SendMessage(QuoteRequestMessage(symbols, subscriptionRequestType));
			}
			else
			{
				SendMessage(MarketDataRequestMessage(symbols, subscriptionRequestType));
			}
		}
	}

	private void UnsubsribeAllSymbols()
	{
		foreach (GClass47 symbols in SymbolsList)
		{
			int subscriptionRequestType = 2;
			if (_Provider == FIXProvider.NEXUSPRIME)
			{
				subscriptionRequestType = 1;
			}
			SendMessageSync(MarketDataRequestMessage(symbols, subscriptionRequestType));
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

	private string FinishSymbol(string symbolName)
	{
		foreach (GClass66 item in listSecurityInfo)
		{
			if (!(item.string_0 == symbolName))
			{
				continue;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (_Provider == FIXProvider.IB)
			{
				if (!symbolName.Contains(Class439.smethod_0(-435407579)))
				{
					stringBuilder.Append(Class439.smethod_0(-435279368) + symbolName + Class439.smethod_0(-435388342));
				}
				else
				{
					stringBuilder.Append(Class439.smethod_0(-435279861) + symbolName + Class439.smethod_0(-435388342));
				}
				if (item.string_1 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435279708) + item.string_1 + Class439.smethod_0(-435388342));
				}
				if (item.string_2 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278337) + item.string_2 + Class439.smethod_0(-435388342));
				}
				if (item.string_4 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435279854) + item.string_4 + Class439.smethod_0(-435388342));
				}
				if (item.string_5 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278347) + item.string_5 + Class439.smethod_0(-435388342));
				}
				if (item.string_3 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435279865) + item.string_3 + Class439.smethod_0(-435388342));
				}
				if (item.string_6 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278400) + item.string_6 + Class439.smethod_0(-435388342));
				}
			}
			if (_Provider == FIXProvider.CMC)
			{
				if (item.string_1 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278370));
					if (item.string_1 != string.Empty)
					{
						stringBuilder.Append(Class439.smethod_0(-435279708) + item.string_1 + Class439.smethod_0(-435388342));
					}
					if (item.string_2 != string.Empty)
					{
						stringBuilder.Append(Class439.smethod_0(-435278337) + item.string_2 + Class439.smethod_0(-435388342));
					}
					if (item.string_3 != Class439.smethod_0(-435279694))
					{
						stringBuilder.Append(Class439.smethod_0(-435279730) + item.string_3 + Class439.smethod_0(-435388342));
					}
					if (item.string_4 != string.Empty)
					{
						stringBuilder.Append(Class439.smethod_0(-435278418) + item.string_4 + Class439.smethod_0(-435388342));
					}
				}
				else
				{
					stringBuilder.Append(Class439.smethod_0(-435279368) + symbolName + Class439.smethod_0(-435388342));
					stringBuilder.Append(Class439.smethod_0(-435279306));
				}
			}
			if (_Provider == FIXProvider.IGGROUP && item.string_1 != string.Empty)
			{
				stringBuilder.Append(Class439.smethod_0(-435278370));
				if (item.string_1 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435279708) + item.string_1 + Class439.smethod_0(-435388342));
				}
				if (item.string_2 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278337) + item.string_2 + Class439.smethod_0(-435388342));
				}
				if (item.string_6 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278400) + item.string_6 + Class439.smethod_0(-435388342));
				}
			}
			if (_Provider == FIXProvider.SAXO_BANK)
			{
				stringBuilder.Append(Class439.smethod_0(-435279368) + symbolName + Class439.smethod_0(-435388342));
				if (_sessionType == SessionQualifier.TRADE)
				{
					stringBuilder.Append(Class439.smethod_0(-435278427));
					stringBuilder.Append(Class439.smethod_0(-435278409));
				}
				if (item.string_4 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278418) + item.string_4 + Class439.smethod_0(-435388342));
				}
				if (item.string_4 == Class439.smethod_0(-435358703))
				{
					stringBuilder.Append(Class439.smethod_0(-435278463));
					stringBuilder.Append(Class439.smethod_0(-435278446));
				}
				if (item.string_3 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435279865) + item.string_3 + Class439.smethod_0(-435388342));
				}
				if (item.string_1 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435279708) + item.string_1 + Class439.smethod_0(-435388342));
				}
				if (item.string_2 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278337) + item.string_2 + Class439.smethod_0(-435388342));
				}
				if (item.string_6 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278400) + item.string_6 + Class439.smethod_0(-435388342));
				}
			}
			if (_Provider == FIXProvider.GCEX)
			{
				stringBuilder.Append(Class439.smethod_0(-435279368) + symbolName + Class439.smethod_0(-435388342));
				if (_sessionType != SessionQualifier.TRADE)
				{
					stringBuilder.Append(Class439.smethod_0(-435278481));
					if (item.string_5 != string.Empty)
					{
						stringBuilder.Append(Class439.smethod_0(-435278472) + item.string_5 + Class439.smethod_0(-435388342));
					}
					else
					{
						stringBuilder.Append(Class439.smethod_0(-435278474));
					}
				}
				stringBuilder.Append(Class439.smethod_0(-435278525));
				if (item.string_4 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278510) + item.string_4 + Class439.smethod_0(-435388342));
				}
				else
				{
					stringBuilder.Append(Class439.smethod_0(-435278551));
				}
			}
			if (_Provider == FIXProvider.CELER)
			{
				stringBuilder.Append(Class439.smethod_0(-435279368) + symbolName + Class439.smethod_0(-435388342));
				if (_sessionType != SessionQualifier.TRADE)
				{
					stringBuilder.Append(Class439.smethod_0(-435278481));
					if (item.string_5 != string.Empty)
					{
						stringBuilder.Append(Class439.smethod_0(-435278472) + item.string_5 + Class439.smethod_0(-435388342));
					}
					else
					{
						stringBuilder.Append(Class439.smethod_0(-435278474));
					}
				}
				if (_sessionType == SessionQualifier.TRADE)
				{
					stringBuilder.Append(Class439.smethod_0(-435278535) + GetSpotDate(symbolName) + Class439.smethod_0(-435388342));
				}
				if (item.string_4 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435279854) + item.string_4 + Class439.smethod_0(-435388342));
				}
				else
				{
					stringBuilder.Append(Class439.smethod_0(-435278525));
				}
				if (item.string_3 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278510) + item.string_3 + Class439.smethod_0(-435388342));
				}
				else
				{
					stringBuilder.Append(Class439.smethod_0(-435278551));
				}
			}
			if (_Provider == FIXProvider.TRADER_EVOLUTION)
			{
				stringBuilder.Append(Class439.smethod_0(-435279368) + symbolName + Class439.smethod_0(-435388342));
				if (_sessionType == SessionQualifier.TRADE)
				{
					stringBuilder.Append(Class439.smethod_0(-435279730) + item.string_2 + Class439.smethod_0(-435388342));
				}
				else
				{
					stringBuilder.Append(Class439.smethod_0(-435279730) + item.string_1 + Class439.smethod_0(-435388342));
				}
			}
			if (_Provider == FIXProvider.TRADING_TECHNOLOGIES)
			{
				if (!symbolName.Contains(Class439.smethod_0(-435407579)))
				{
					stringBuilder.Append(Class439.smethod_0(-435279368) + symbolName + Class439.smethod_0(-435388342));
				}
				else
				{
					stringBuilder.Append(Class439.smethod_0(-435279861) + symbolName + Class439.smethod_0(-435388342));
				}
				if (item.string_1 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435279708) + item.string_1 + Class439.smethod_0(-435388342));
				}
				if (item.string_3 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435279730) + item.string_3 + Class439.smethod_0(-435388342));
				}
				if (item.string_4 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435279854) + item.string_4 + Class439.smethod_0(-435388342));
				}
				if (item.string_5 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278347) + item.string_5 + Class439.smethod_0(-435388342));
				}
				if (item.string_6 != string.Empty)
				{
					stringBuilder.Append(Class439.smethod_0(-435278400) + item.string_6 + Class439.smethod_0(-435388342));
				}
			}
			return stringBuilder.ToString();
		}
		string text = Class439.smethod_0(-435279368) + symbolName + Class439.smethod_0(-435388342);
		if (_Provider == FIXProvider.SAXO_BANK)
		{
			text += Class439.smethod_0(-435279306);
		}
		if (_Provider == FIXProvider.GCEX || _Provider == FIXProvider.CELER)
		{
			if (_sessionType != SessionQualifier.TRADE)
			{
				text += Class439.smethod_0(-435278537);
			}
			text += Class439.smethod_0(-435278566);
		}
		if (_Provider == FIXProvider.INTEGRAL)
		{
			text += Class439.smethod_0(-435278622);
		}
		return text;
	}

	public bool SendOrder(FXOrder Order)
	{
		if (!SendOrdersInQuery && Environment.TickCount - LastSentRequestTime < 1)
		{
			Thread.Sleep(1);
		}
		LastSentRequestTime = Environment.TickCount;
		Order.ClientOrderId = Math.Abs(Environment.TickCount) + Class439.smethod_0(-435413699) + Order.GetHashCode();
		if (_Provider == FIXProvider.AAA_TRADE || _Provider == FIXProvider.I_SMART_HIVE)
		{
			Order.ClientOrderId = Math.Abs(Environment.TickCount).ToString() + new Random(Guid.NewGuid().GetHashCode()).Next(1, 10000);
		}
		GClass76 gClass = new GClass76(Order);
		if (SendOrdersInQuery)
		{
			ordersQueue.Enqueue(gClass);
			return true;
		}
		gClass.int_0 = MessageSequenceNumberOut;
		string text = NewOrderSingleMessage(gClass);
		if (text == string.Empty)
		{
			return false;
		}
		LastOrderSendTime = DateTime.Now;
		SendMessage(text);
		return true;
	}

	public bool CloseOrder(FXOrder Order)
	{
		if (Environment.TickCount - LastSentRequestTime < 1)
		{
			Thread.Sleep(1);
		}
		LastSentRequestTime = Environment.TickCount;
		Order.ClientOrderId = Environment.TickCount + Class439.smethod_0(-435413699) + Order.GetHashCode();
		if (_Provider == FIXProvider.AAA_TRADE || _Provider == FIXProvider.I_SMART_HIVE)
		{
			Order.ClientOrderId = Math.Abs(Environment.TickCount).ToString() + new Random(Guid.NewGuid().GetHashCode()).Next(1, 10000);
		}
		GClass76 gClass = new GClass76(Order);
		if (SendOrdersInQuery)
		{
			ordersQueue.Enqueue(gClass);
			return true;
		}
		gClass.int_0 = MessageSequenceNumberOut;
		string text = NewOrderSingleMessage(gClass);
		if (text == string.Empty)
		{
			return false;
		}
		LastOrderSendTime = DateTime.Now;
		SendMessage(text);
		return true;
	}

	public bool CloseOrderPart(FXOrder Order, double volume)
	{
		Order.ClientOrderId = Environment.TickCount.ToString() + new Random(Guid.NewGuid().GetHashCode()).Next(1, 10000);
		GClass76 gClass = new GClass76(Order);
		gClass.double_0 = volume;
		if (SendOrdersInQuery)
		{
			ordersQueue.Enqueue(gClass);
			return true;
		}
		gClass.int_0 = MessageSequenceNumberOut;
		string text = NewOrderSingleMessage(gClass);
		if (text == string.Empty)
		{
			return false;
		}
		SendMessage(text);
		return true;
	}

	public bool SendOrder(GClass76 _Order)
	{
		_Order.string_1 = Environment.TickCount.ToString() + new Random(Guid.NewGuid().GetHashCode()).Next(1, 10000);
		_Order.int_0 = MessageSequenceNumberOut;
		string text = NewOrderSingleMessage(_Order);
		if (text == string.Empty)
		{
			return false;
		}
		SendMessage(text);
		return true;
	}

	public bool CancelOrder(FXOrder Order)
	{
		GClass76 gClass = new GClass76(Order);
		gClass.string_3 = gClass.string_1;
		gClass.string_1 = Environment.TickCount.ToString() + new Random(Guid.NewGuid().GetHashCode()).Next(1, 10000);
		gClass.int_0 = MessageSequenceNumberOut;
		string text = OrderCancelRequestMessage(gClass);
		if (text == string.Empty)
		{
			return false;
		}
		SendMessage(text);
		return true;
	}

	public string QuoteRequestMessage(GClass47 Symbol, int subscriptionRequestType)
	{
		string name = Symbol.Name;
		StringBuilder stringBuilder = new StringBuilder();
		Symbol.string_4 = name.Replace(Class439.smethod_0(-435412735), string.Empty) + Class439.smethod_0(-435413699) + Environment.TickCount;
		stringBuilder.Append(Class439.smethod_0(-435279412) + Symbol.string_4 + Class439.smethod_0(-435388342));
		stringBuilder.Append(Class439.smethod_0(-435278601));
		stringBuilder.Append(FinishSymbol(name));
		string text = ConstructHeader(ApplicationMessageCode(ApplicationMessageType.QuoteRequest), stringBuilder.ToString());
		string text2 = ConstructTrailer(text + stringBuilder);
		return (text + stringBuilder?.ToString() + text2).Replace('|', '\u0001');
	}

	public string MarketDataRequestMessage(GClass47 Symbol, int subscriptionRequestType)
	{
		string text = Symbol.Name;
		string text2 = string.Empty;
		if (text.Contains(Class439.smethod_0(-435406277)) && _Provider == FIXProvider.PRIMEXM)
		{
			string[] array = text.Split(':');
			text = array[0];
			text2 = array[1];
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (_Provider != FIXProvider.ADSS && _Provider != FIXProvider.FXCUBIC)
		{
			stringBuilder.Append(Class439.smethod_0(-435280126) + Symbol.UnicId + Class439.smethod_0(-435388342));
		}
		else
		{
			stringBuilder.Append(Class439.smethod_0(-435280126) + text.Replace(Class439.smethod_0(-435412735), string.Empty).Replace(Class439.smethod_0(-435407579), string.Empty) + Environment.TickCount + Class439.smethod_0(-435388342));
		}
		stringBuilder.Append(Class439.smethod_0(-435278656) + subscriptionRequestType + Class439.smethod_0(-435388342));
		stringBuilder.Append(Class439.smethod_0(-435278625) + Options.int_2 + Class439.smethod_0(-435388342));
		if (_Account != string.Empty)
		{
			if (_Provider == FIXProvider.GCEX)
			{
				stringBuilder.Append(Class439.smethod_0(-435279207) + _username + Class439.smethod_0(-435388342));
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435280067) + _Account + Class439.smethod_0(-435388342));
			}
		}
		if (_Provider != FIXProvider.SAXO_PRIME && _Provider != FIXProvider.PRIMEXM && _Provider != FIXProvider.ISPRIME && _Provider != FIXProvider.GCEX && _Provider != FIXProvider.CELER)
		{
			stringBuilder.Append(Class439.smethod_0(-435278678) + Options.int_1 + Class439.smethod_0(-435388342));
			if (_Provider == FIXProvider.CURRENEX || _Provider == FIXProvider.FXCUBIC)
			{
				stringBuilder.Append(Class439.smethod_0(-435278687));
			}
			if (_Provider == FIXProvider.ZFX || _Provider == FIXProvider.I_SMART_HIVE || _Provider == FIXProvider.FASTMATCH || _Provider == FIXProvider.TRADING_TECHNOLOGIES)
			{
				stringBuilder.Append(Class439.smethod_0(-435278670));
			}
			if (_Provider == FIXProvider.SOFT_FX)
			{
				stringBuilder.Append(Class439.smethod_0(-435278705));
			}
			else if (_Provider == FIXProvider.FASTMATCH)
			{
				stringBuilder.Append(Class439.smethod_0(-435278702));
			}
			else if (_Provider == FIXProvider.TRADING_TECHNOLOGIES)
			{
				stringBuilder.Append(Class439.smethod_0(-435278751));
				stringBuilder.Append(Class439.smethod_0(-435278734));
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435278755));
				stringBuilder.Append(Class439.smethod_0(-435278802));
			}
		}
		if (text2 != string.Empty && _Provider == FIXProvider.PRIMEXM)
		{
			stringBuilder.Append(Class439.smethod_0(-435278787) + text2 + Class439.smethod_0(-435388342));
		}
		if (_Provider != FIXProvider.GCEX && _Provider != FIXProvider.CELER)
		{
			stringBuilder.Append(Class439.smethod_0(-435278601));
		}
		if (_Provider != FIXProvider.CMC && _Provider != FIXProvider.IGGROUP && _Provider != FIXProvider.SAXO_BANK && _Provider != FIXProvider.GCEX && _Provider != FIXProvider.INTEGRAL && _Provider != FIXProvider.CELER && _Provider != FIXProvider.TRADER_EVOLUTION && _Provider != FIXProvider.TRADING_TECHNOLOGIES)
		{
			if (_Provider == FIXProvider.LMAX)
			{
				stringBuilder.Append(Class439.smethod_0(-435279708) + Symbol.UnicId + Class439.smethod_0(-435388342));
				stringBuilder.Append(Class439.smethod_0(-435278839));
			}
			else if (_Provider == FIXProvider.CTRADER)
			{
				stringBuilder.Append(Class439.smethod_0(-435279368) + Symbol.UnicId + Class439.smethod_0(-435388342));
			}
			else if (_Provider == FIXProvider.EXANTE)
			{
				stringBuilder.Append(Class439.smethod_0(-435279368) + text + Class439.smethod_0(-435388342));
				stringBuilder.Append(Class439.smethod_0(-435279708) + text + Class439.smethod_0(-435388342));
				stringBuilder.Append(Class439.smethod_0(-435278843));
			}
			else if (_Provider == FIXProvider.XTRD)
			{
				string[] array2 = text.Split('&');
				_ = array2.LongLength;
				text = array2[0];
				string text3 = array2[1];
				stringBuilder.Append(Class439.smethod_0(-435279368) + text + Class439.smethod_0(-435388342));
				stringBuilder.Append(Class439.smethod_0(-435279730) + text3 + Class439.smethod_0(-435388342));
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435279368) + text + Class439.smethod_0(-435388342));
			}
		}
		else
		{
			stringBuilder.Append(FinishSymbol(text));
		}
		if (_Provider == FIXProvider.CURRENEX)
		{
			stringBuilder.Append(Class439.smethod_0(-435278825));
		}
		if (_Provider == FIXProvider.FXCUBIC)
		{
			stringBuilder.Append(Class439.smethod_0(-435279306));
		}
		string text4 = ConstructHeader(ApplicationMessageCode(ApplicationMessageType.MarketDataRequest), stringBuilder.ToString());
		string text5 = ConstructTrailer(text4 + stringBuilder);
		return (text4 + stringBuilder?.ToString() + text5).Replace('|', '\u0001');
	}

	public string OrderCancelRequestMessage(GClass76 _Order)
	{
		string string_ = _Order.string_0;
		StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435279948));
		stringBuilder.Append(_Order.string_1);
		stringBuilder.Append('|');
		stringBuilder.Append(Class439.smethod_0(-435280089));
		stringBuilder.Append(_Order.string_3);
		stringBuilder.Append('|');
		if (_Account != string.Empty)
		{
			stringBuilder.Append(Class439.smethod_0(-435280067) + _Account + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.GCEX)
		{
			stringBuilder.Append(Class439.smethod_0(-435279207) + _username + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.GCEX)
		{
			if (string_.ToLower().Contains(Class439.smethod_0(-435277855)))
			{
				stringBuilder.Append(Class439.smethod_0(-435277825));
			}
			else if (string_.Length <= 7)
			{
				stringBuilder.Append(Class439.smethod_0(-435278400) + string_.Substring(0, 3) + Class439.smethod_0(-435388342));
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435277879));
			}
		}
		if (_Provider == FIXProvider.LMAX)
		{
			GClass47 symbolByName = SymbolsList.GetSymbolByName(string_);
			if (symbolByName == null)
			{
				return string.Empty;
			}
			stringBuilder.Append(Class439.smethod_0(-435279708) + symbolByName.UnicId + Class439.smethod_0(-435388342));
			stringBuilder.Append(Class439.smethod_0(-435278839));
		}
		else if (_Provider == FIXProvider.GCEX)
		{
			stringBuilder.Append(FinishSymbol(string_));
		}
		else
		{
			stringBuilder.Append(Class439.smethod_0(-435279368) + string_ + Class439.smethod_0(-435388342));
		}
		if (_Order.string_2 != string.Empty)
		{
			stringBuilder.Append(Class439.smethod_0(-435280087) + _Order.string_2 + Class439.smethod_0(-435388342));
		}
		switch (_Order.ordSide_0)
		{
		case ordSide.SELL:
			stringBuilder.Append(Class439.smethod_0(-435277865));
			break;
		case ordSide.BUY:
			stringBuilder.Append(Class439.smethod_0(-435277861));
			break;
		}
		if (_Provider == FIXProvider.FORTEX_DIRECT)
		{
			if (string_.Length == 7 && string_.Contains(Class439.smethod_0(-435412735)))
			{
				stringBuilder.Append(Class439.smethod_0(-435278525));
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435277917));
			}
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string empty = string.Empty;
		string text = Class439.smethod_0(-435277902);
		try
		{
			empty = DateTime.UtcNow.ToString(text, invariantCulture);
			stringBuilder.Append(Class439.smethod_0(-435277922) + empty + Class439.smethod_0(-435388342));
		}
		catch (FormatException)
		{
		}
		if (_Provider != FIXProvider.SOLID_FX)
		{
			stringBuilder.Append(Class439.smethod_0(-435278885) + _Order.double_0.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435388342));
		}
		string text2 = ConstructHeader(ApplicationMessageCode(ApplicationMessageType.OrderCancelRequest), stringBuilder.ToString());
		string text3 = ConstructTrailer(text2 + stringBuilder);
		return (text2 + stringBuilder?.ToString() + text3).Replace('|', '\u0001');
	}

	public string NewOrderSingleMessage(GClass76 _Order)
	{
		Class699 @class = new Class699();
		@class.string_0 = _Order.string_0;
		GClass47 symbolByName = SymbolsList.GetSymbolByName(@class.string_0);
		string text = string.Empty;
		string text2 = string.Empty;
		if (@class.string_0.Contains(Class439.smethod_0(-435406277)) && _Provider == FIXProvider.PRIMEXM)
		{
			string[] array = @class.string_0.Split(':');
			@class.string_0 = array[0];
			text = array[1];
			if (array.Length > 2)
			{
				text2 = array[2];
			}
		}
		StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435279948));
		stringBuilder.Append(_Order.string_1);
		stringBuilder.Append('|');
		if (_Provider == FIXProvider.LMAX)
		{
			stringBuilder.Append(Class439.smethod_0(-435277932));
		}
		if (_Provider == FIXProvider.INTEGRAL)
		{
			stringBuilder.Append(Class439.smethod_0(-435277984));
		}
		if (_Provider == FIXProvider.IB)
		{
			stringBuilder.Append(Class439.smethod_0(-435277956));
		}
		if (_Provider == FIXProvider.CURRENEX || _Provider == FIXProvider.SAXO_BANK)
		{
			stringBuilder.Append(Class439.smethod_0(-435279306));
		}
		if (_Provider == FIXProvider.PFD || _Provider == FIXProvider.CIRCLEMARKETS || _Provider == FIXProvider.CURRENEX || _Provider == FIXProvider.FXCUBIC || _Provider == FIXProvider.ZFX || _Provider == FIXProvider.INTEGRAL || _Provider == FIXProvider.TRADER_EVOLUTION || _Provider == FIXProvider.ONEZERO || _Provider == FIXProvider.SOLID_FX)
		{
			stringBuilder.Append(Class439.smethod_0(-435278007));
		}
		if ((_Provider == FIXProvider.SAXO_PRIME || _Provider == FIXProvider.PRIMEXM) && _targetSubID != string.Empty && _Order.string_4 == string.Empty)
		{
			stringBuilder.Append(Class439.smethod_0(-435279207) + _targetSubID + Class439.smethod_0(-435388342));
		}
		if ((_Provider == FIXProvider.ONEZERO || _Provider == FIXProvider.SAXO_PRIME) && _Order.string_4 != string.Empty && _Order.string_4.ToUpper().Contains(Class439.smethod_0(-435279207)))
		{
			string[] array2 = _Order.string_4.Split('=');
			stringBuilder.Append(Class439.smethod_0(-435279207) + array2[1] + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.CFH && _targetSubID != string.Empty)
		{
			stringBuilder.Append(Class439.smethod_0(-435278011) + _targetSubID + Class439.smethod_0(-435278038));
		}
		if (_Provider == FIXProvider.DXTRADE && _targetSubID != string.Empty)
		{
			stringBuilder.Append(Class439.smethod_0(-435278018) + _targetSubID + Class439.smethod_0(-435278038));
		}
		if (_Provider == FIXProvider.ADSS || _Provider == FIXProvider.CURRENEX || _Provider == FIXProvider.PRICEMARKETS || _Provider == FIXProvider.GCEX || _Provider == FIXProvider.SAXO_PRIME || _Provider == FIXProvider.TRADER_TOOLS || _Provider == FIXProvider.INTEGRAL || _Provider == FIXProvider.CELER || _Provider == FIXProvider.XENFIN)
		{
			if (@class.string_0 == Class439.smethod_0(-435278066))
			{
				stringBuilder.Append(Class439.smethod_0(-435277825));
			}
			else if (@class.string_0.Length <= 7)
			{
				stringBuilder.Append(Class439.smethod_0(-435278400) + @class.string_0.Substring(0, 3) + Class439.smethod_0(-435388342));
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435277879));
			}
			if (_Order.string_4 != string.Empty && (_Order.ordTimeInForce_0 == ordTimeInForce.FOK || _Order.ordTimeInForce_0 == ordTimeInForce.IOC || _Provider == FIXProvider.XENFIN))
			{
				stringBuilder.Append(Class439.smethod_0(-435279517) + _Order.string_4 + Class439.smethod_0(-435388342));
			}
		}
		if ((_Provider == FIXProvider.CTRADER || _Provider == FIXProvider.BJF || _Provider == FIXProvider.EASYFIX) && _Order.string_6 != string.Empty && _HedgingAccount)
		{
			stringBuilder.Append(Class439.smethod_0(-435278980) + _Order.string_6 + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.FXCM && _Order.string_6 != string.Empty && _HedgingAccount)
		{
			stringBuilder.Append(Class439.smethod_0(-435279022) + _Order.string_6 + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.KEY_TO_MARKETS && _Order.string_6 != string.Empty && _HedgingAccount)
		{
			stringBuilder.Append(Class439.smethod_0(-435278050) + _Order.string_6 + Class439.smethod_0(-435388342));
			stringBuilder.Append(Class439.smethod_0(-435278059));
		}
		if (_Provider == FIXProvider.DXTRADE && _Order.string_6 != string.Empty && _HedgingAccount)
		{
			stringBuilder.Append(Class439.smethod_0(-435279058) + _Order.string_6 + Class439.smethod_0(-435388342));
			stringBuilder.Append(Class439.smethod_0(-435278059));
		}
		if (_Provider == FIXProvider.GOLD_I && _HedgingAccount)
		{
			if (_Order.string_6 != string.Empty)
			{
				stringBuilder.Append(Class439.smethod_0(-435280089) + _Order.string_6 + Class439.smethod_0(-435388342));
				stringBuilder.Append(Class439.smethod_0(-435278059));
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435278111));
			}
		}
		if (_Account != string.Empty && text == string.Empty)
		{
			stringBuilder.Append(Class439.smethod_0(-435280067) + _Account + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.GCEX)
		{
			stringBuilder.Append(Class439.smethod_0(-435279207) + _username + Class439.smethod_0(-435388342));
		}
		if (_Provider != FIXProvider.IB && _Provider != FIXProvider.CMC && _Provider != FIXProvider.IGGROUP && _Provider != FIXProvider.SAXO_BANK && _Provider != FIXProvider.GCEX && _Provider != FIXProvider.INTEGRAL && _Provider != FIXProvider.CELER && _Provider != FIXProvider.TRADER_EVOLUTION && _Provider != FIXProvider.TRADING_TECHNOLOGIES)
		{
			if (_Provider == FIXProvider.LMAX)
			{
				if (symbolByName == null)
				{
					return string.Empty;
				}
				stringBuilder.Append(Class439.smethod_0(-435279708) + symbolByName.UnicId + Class439.smethod_0(-435388342));
				stringBuilder.Append(Class439.smethod_0(-435278839));
			}
			else if (_Provider == FIXProvider.CTRADER)
			{
				if (symbolByName == null)
				{
					return string.Empty;
				}
				stringBuilder.Append(Class439.smethod_0(-435279368) + symbolByName.UnicId + Class439.smethod_0(-435388342));
			}
			else if (_Provider == FIXProvider.EXANTE)
			{
				stringBuilder.Append(Class439.smethod_0(-435279368) + @class.string_0 + Class439.smethod_0(-435388342));
				stringBuilder.Append(Class439.smethod_0(-435279708) + @class.string_0 + Class439.smethod_0(-435388342));
				stringBuilder.Append(Class439.smethod_0(-435278843));
			}
			else if (_Provider == FIXProvider.XTRD)
			{
				string[] array3 = _Order.string_0.Split('&');
				@class.string_0 = array3[0];
				string text3 = array3[1];
				string text4 = array3[2];
				stringBuilder.Append(Class439.smethod_0(-435279368) + @class.string_0 + Class439.smethod_0(-435388342));
				stringBuilder.Append(Class439.smethod_0(-435279865) + text3 + Class439.smethod_0(-435388342));
				stringBuilder.Append(Class439.smethod_0(-435279854) + text4 + Class439.smethod_0(-435388342));
			}
			else
			{
				if (_Account == Class439.smethod_0(-435278871) && _Provider == FIXProvider.PRIMEXM)
				{
					stringBuilder.Append(Class439.smethod_0(-435280067) + text2 + Class439.smethod_0(-435388342));
				}
				else
				{
					if (text != string.Empty && _Provider == FIXProvider.PRIMEXM)
					{
						stringBuilder.Append(Class439.smethod_0(-435280067) + text + Class439.smethod_0(-435388342));
					}
					if (text2 != string.Empty && _Provider == FIXProvider.PRIMEXM)
					{
						stringBuilder.Append(Class439.smethod_0(-435279207) + text2 + Class439.smethod_0(-435388342));
					}
				}
				stringBuilder.Append(Class439.smethod_0(-435279368) + @class.string_0 + Class439.smethod_0(-435388342));
			}
		}
		else
		{
			stringBuilder.Append(FinishSymbol(@class.string_0));
		}
		if (_Provider == FIXProvider.FORTEX_DIRECT)
		{
			if (@class.string_0.Length == 7 && @class.string_0.Contains(Class439.smethod_0(-435412735)))
			{
				stringBuilder.Append(Class439.smethod_0(-435278525));
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435277917));
			}
		}
		switch (_Order.ordSide_0)
		{
		case ordSide.SELL:
			stringBuilder.Append(Class439.smethod_0(-435277865));
			break;
		case ordSide.BUY:
			stringBuilder.Append(Class439.smethod_0(-435277861));
			break;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string empty = string.Empty;
		string text5 = Class439.smethod_0(-435278083);
		string text6 = Class439.smethod_0(-435391441);
		if (_Provider == FIXProvider.ADSS)
		{
			text6 = Class439.smethod_0(-435409158);
		}
		if (_Provider == FIXProvider.PRIMEXM || _Provider == FIXProvider.SWISSQUOTE)
		{
			text5 = Class439.smethod_0(-435277902);
		}
		try
		{
			empty = DateTime.UtcNow.ToString(text5, invariantCulture);
			stringBuilder.Append(Class439.smethod_0(-435277922) + empty + Class439.smethod_0(-435388342));
		}
		catch (FormatException)
		{
		}
		stringBuilder.Append(Class439.smethod_0(-435278885) + _Order.double_0.ToString(text6) + Class439.smethod_0(-435388342));
		switch (_Order.ordType_0)
		{
		case ordType.MARKET:
			if (_Provider != FIXProvider.CIRCLEMARKETS && _Provider != FIXProvider.CURRENEX && _Provider != FIXProvider.ZFX)
			{
				stringBuilder.Append(Class439.smethod_0(-435278127));
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435278139));
			}
			if (_Provider == FIXProvider.FXPIG || _Provider == FIXProvider.PRIMEXM || _Provider == FIXProvider.ONEZERO || _Provider == FIXProvider.TAKEPROFIT_TECHNOLOGY)
			{
				stringBuilder.Append(Class439.smethod_0(-435278947) + _Order.double_4.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435388342));
			}
			break;
		case ordType.LIMIT:
		{
			string text7 = Class439.smethod_0(-435410649);
			if (symbolByName != null)
			{
				text7 = Class439.smethod_0(-435409133) + symbolByName.NumDigits;
			}
			if (_Provider != FIXProvider.CIRCLEMARKETS && _Provider != FIXProvider.CURRENEX && _Provider != FIXProvider.ZFX)
			{
				if (_Provider == FIXProvider.CMC && (_Order.ordTimeInForce_0 == ordTimeInForce.FOK || _Order.ordTimeInForce_0 == ordTimeInForce.IOC))
				{
					stringBuilder.Append(Class439.smethod_0(-435278127));
					stringBuilder.Append(Class439.smethod_0(-435278947) + _Order.double_8.ToString(text7) + Class439.smethod_0(-435388342));
				}
				else if (_Provider == FIXProvider.LMAX)
				{
					if (symbolByName == null)
					{
						return string.Empty;
					}
					stringBuilder.Append(Class439.smethod_0(-435278151));
					stringBuilder.Append(Class439.smethod_0(-435278947) + _Order.double_8.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435388342));
				}
				else
				{
					stringBuilder.Append(Class439.smethod_0(-435278151));
					stringBuilder.Append(Class439.smethod_0(-435278947) + _Order.double_8.ToString(text7) + Class439.smethod_0(-435388342));
				}
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435278163));
				stringBuilder.Append(Class439.smethod_0(-435278947) + _Order.double_8.ToString(text7) + Class439.smethod_0(-435388342));
			}
			break;
		}
		case ordType.STOP:
			stringBuilder.Append(Class439.smethod_0(-435278155));
			stringBuilder.Append(Class439.smethod_0(-435278969) + _Order.double_7.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435388342));
			break;
		}
		if (_Provider == FIXProvider.ADSS && _Order.ordType_0 == ordType.LIMIT)
		{
			stringBuilder.Append(string.Format(Class439.smethod_0(-435278207), _Order.double_9));
		}
		if (_Provider == FIXProvider.FXPIG || _Provider == FIXProvider.DUCASCOPY)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.FOK;
		}
		if (_Provider == FIXProvider.ONEZERO && (_Order.ordTimeInForce_0 == ordTimeInForce.DAY || _Order.ordTimeInForce_0 == ordTimeInForce.GTC))
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.FOK;
		}
		if ((_Provider == FIXProvider.IGGROUP || _Provider == FIXProvider.ISPRIME || _Provider == FIXProvider.TRADER_TOOLS || _Provider == FIXProvider.ZFX || _Provider == FIXProvider.T4B || _Provider == FIXProvider.FORTEX_DIRECT || _Provider == FIXProvider.INTEGRAL || _Provider == FIXProvider.SAXO_PRIME || _Provider == FIXProvider.TAKEPROFIT_TECHNOLOGY || _Provider == FIXProvider.CELER || _Provider == FIXProvider.FXEDGE || _Provider == FIXProvider.YOUR_BOURSE || _Provider == FIXProvider.AAA_TRADE || _Provider == FIXProvider.NEXUSPRIME || _Provider == FIXProvider.TRADER_EVOLUTION || _Provider == FIXProvider.FX_VIEW || _Provider == FIXProvider.FOREXWARE || _Provider == FIXProvider.XTRD || _Provider == FIXProvider.MATCHTRADE || _Provider == FIXProvider.I_SMART_HIVE || _Provider == FIXProvider.LMAX || _Provider == FIXProvider.SOLID_FX || _Provider == FIXProvider.AMTS || _Provider == FIXProvider.CENTROID || _Provider == FIXProvider.ISAM) && _Order.ordType_0 == ordType.MARKET)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.FOK;
		}
		if (_Provider == FIXProvider.ONEZERO && _Order.ordType_0 == ordType.MARKET)
		{
			if (_Order.int_1 > 0)
			{
				_Order.ordTimeInForce_0 = ordTimeInForce.GTC;
			}
			else
			{
				_Order.ordTimeInForce_0 = ordTimeInForce.FOK;
			}
		}
		if (_Provider == FIXProvider.SOFT_FX && _Order.ordType_0 == ordType.MARKET)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.GTC;
		}
		if (_Provider == FIXProvider.ADSS && _Order.ordType_0 == ordType.MARKET)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.DAY;
		}
		if (_Provider == FIXProvider.PFD && _Order.ordType_0 == ordType.LIMIT)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.IOC;
		}
		if (_Provider == FIXProvider.CENTROID && _Order.ordType_0 == ordType.LIMIT)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.FOK;
		}
		if (_Provider == FIXProvider.FINSTEK && _Order.ordTimeInForce_0 != ordTimeInForce.IOC && _Order.ordTimeInForce_0 != ordTimeInForce.FOK)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.FOK;
		}
		if (_Provider == FIXProvider.GOLD_I || _Provider == FIXProvider.FXCUBIC)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.IOC;
		}
		if (_Provider == FIXProvider.SWISSQUOTE && _Order.ordType_0 == ordType.LIMIT)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.FOK;
		}
		if (_Provider == FIXProvider.SWISSQUOTE && _Order.ordType_0 == ordType.MARKET)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.IOC;
		}
		if (_Provider == FIXProvider.SAXO_BANK && _Order.ordType_0 == ordType.MARKET)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.DAY;
		}
		if (_Provider == FIXProvider.EXANTE && _Order.ordType_0 == ordType.MARKET && @class.string_0.Contains(Class439.smethod_0(-435278192)))
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.FOK;
		}
		if (_Provider == FIXProvider.PRIMEXM && (_Order.ordTimeInForce_0 == ordTimeInForce.DAY || _Order.ordTimeInForce_0 == ordTimeInForce.GTC))
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.FOK;
		}
		if (_Provider == FIXProvider.PRIMEXM && _Order.ordType_0 == ordType.MARKET && _Order.int_1 > 0)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.GTC;
		}
		if (_Provider == FIXProvider.PRIMEXM && _Order.ordType_0 == ordType.MARKET && _Order.string_4.Contains(Class439.smethod_0(-435410754)))
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.IOC;
		}
		if ((_Provider == FIXProvider.ONEZERO || _Provider == FIXProvider.FORTEX_DIRECT) && _Order.ordType_0 == ordType.MARKET && _targetSubID != string.Empty)
		{
			_Order.ordTimeInForce_0 = (ordTimeInForce)Enum.Parse(typeof(ordTimeInForce), _targetSubID);
		}
		if (_Order.string_4.Contains(Class439.smethod_0(-435278228)))
		{
			string[] array4 = _Order.string_4.Split('=');
			_Order.ordTimeInForce_0 = (ordTimeInForce)Enum.Parse(typeof(ordTimeInForce), array4[1]);
		}
		if (_Provider == FIXProvider.CTRADER && _Order.ordType_0 == ordType.LIMIT)
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.GTD;
			string text8 = DateTime.UtcNow.AddSeconds(5.0).ToString(text5, invariantCulture);
			stringBuilder.Append(Class439.smethod_0(-435278214) + text8 + Class439.smethod_0(-435388342));
		}
		if (_Order.ordType_0 == ordType.MARKET && _Order.string_4.Contains(Class439.smethod_0(-435410628)))
		{
			_Order.ordTimeInForce_0 = ordTimeInForce.GTC;
		}
		switch (_Order.ordTimeInForce_0)
		{
		default:
			stringBuilder.Append(Class439.smethod_0(-435278259));
			break;
		case ordTimeInForce.DAY:
			stringBuilder.Append(Class439.smethod_0(-435278223));
			break;
		case ordTimeInForce.GTC:
			stringBuilder.Append(Class439.smethod_0(-435278259));
			break;
		case ordTimeInForce.IOC:
			stringBuilder.Append(Class439.smethod_0(-435278247));
			break;
		case ordTimeInForce.FOK:
			stringBuilder.Append(Class439.smethod_0(-435278251));
			break;
		case ordTimeInForce.GTD:
			stringBuilder.Append(Class439.smethod_0(-435278303));
			break;
		}
		if ((_Provider == FIXProvider.PRIMEXM || _Provider == FIXProvider.SAXO_PRIME || _Provider == FIXProvider.SAXO_BANK) && _Order.int_1 > 0)
		{
			stringBuilder.Append(Class439.smethod_0(-435278275) + _Order.int_1 + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.DUCASCOPY && _Order.double_9 > 0.0 && _Order.ordType_0 != ordType.LIMIT)
		{
			double num = Math.Ceiling(_Order.double_9 / 5.0) * 0.5;
			stringBuilder.Append(Class439.smethod_0(-435278322) + num.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435388342));
		}
		if (_Provider != FIXProvider.PRIMEXM || !(_Order.double_9 > 0.0) || symbolByName == null)
		{
		}
		if (_Provider == FIXProvider.EASYFIX && _Order.double_9 > 0.0)
		{
			stringBuilder.Append(Class439.smethod_0(-435278310) + _Order.double_9.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.SWISSQUOTE && _Order.double_9 > 0.0 && _Order.ordType_0 == ordType.LIMIT)
		{
			double num2 = Math.Max(_Order.double_9 / 10.0, 0.1);
			stringBuilder.Append(Class439.smethod_0(-435278313) + num2.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.GCEX || _Provider == FIXProvider.CELER)
		{
			stringBuilder.Append(Class439.smethod_0(-435285536));
			stringBuilder.Append(Class439.smethod_0(-435285507) + @class.string_0 + Class439.smethod_0(-435388342));
			GClass66 gClass = listSecurityInfo.FirstOrDefault(@class.method_0);
			if (gClass != null)
			{
				stringBuilder.Append(Class439.smethod_0(-435285560) + gClass.string_5 + Class439.smethod_0(-435388342));
			}
			else
			{
				stringBuilder.Append(Class439.smethod_0(-435285561));
			}
			stringBuilder.Append(Class439.smethod_0(-435285551) + GetSpotDate(@class.string_0) + Class439.smethod_0(-435388342));
			if (_Order.ordType_0 == ordType.LIMIT && symbolByName != null)
			{
				stringBuilder.Append(Class439.smethod_0(-435278275) + _Order.double_8.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435388342));
				stringBuilder.Append(Class439.smethod_0(-435285588));
				stringBuilder.Append(Class439.smethod_0(-435285569) + _Order.double_8.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435388342));
			}
			stringBuilder.Append(Class439.smethod_0(-435285622) + _Order.double_0.ToString(text6) + Class439.smethod_0(-435388342));
			switch (_Order.ordSide_0)
			{
			case ordSide.SELL:
				stringBuilder.Append(Class439.smethod_0(-435285614));
				break;
			case ordSide.BUY:
				stringBuilder.Append(Class439.smethod_0(-435285631));
				break;
			}
		}
		string text9 = ConstructHeader(ApplicationMessageCode(ApplicationMessageType.NewOrderSingle), stringBuilder.ToString());
		string text10 = ConstructTrailer(text9 + stringBuilder);
		return (text9 + stringBuilder?.ToString() + text10).Replace('|', '\u0001');
	}

	private string ConstructHeader(string type, string bodyMessage)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Class439.smethod_0(-435285649) + Options.string_0 + Class439.smethod_0(-435388342));
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append(Class439.smethod_0(-435285660) + type + Class439.smethod_0(-435388342));
		stringBuilder2.Append(Class439.smethod_0(-435280875) + MessageSequenceNumberOut++ + Class439.smethod_0(-435388342));
		stringBuilder2.Append(Class439.smethod_0(-435285646) + _senderCompID + Class439.smethod_0(-435388342));
		stringBuilder2.Append(Class439.smethod_0(-435285688) + DateTime.UtcNow.ToString(Class439.smethod_0(-435277902)) + Class439.smethod_0(-435388342));
		stringBuilder2.Append(Class439.smethod_0(-435285690) + _targetCompID + Class439.smethod_0(-435388342));
		if (_senderSubID != string.Empty)
		{
			stringBuilder2.Append(Class439.smethod_0(-435285668) + _senderSubID + Class439.smethod_0(-435388342));
		}
		if (_targetSubID != string.Empty && _Provider != FIXProvider.SAXO_PRIME && _Provider != FIXProvider.CFH && _Provider != FIXProvider.INTEGRAL && _Provider != FIXProvider.ONEZERO && _Provider != FIXProvider.FORTEX_DIRECT)
		{
			stringBuilder2.Append(Class439.smethod_0(-435285718) + _targetSubID.ToString() + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.PRICEMARKETS)
		{
			stringBuilder2.Append(Class439.smethod_0(-435285728));
		}
		if (_Provider == FIXProvider.INTEGRAL)
		{
			stringBuilder2.Append(Class439.smethod_0(-435285709) + _targetSubID.ToString() + Class439.smethod_0(-435388342));
		}
		if (_Provider == FIXProvider.CELER)
		{
			stringBuilder2.Append(Class439.smethod_0(-435279207) + _username + Class439.smethod_0(-435388342));
		}
		int num = stringBuilder2.Length + bodyMessage.Length;
		stringBuilder.Append(Class439.smethod_0(-435285746) + num + Class439.smethod_0(-435388342));
		stringBuilder.Append(stringBuilder2);
		return stringBuilder.Replace(Class439.smethod_0(-435388342), Class439.smethod_0(-435280890)).ToString();
	}

	private string ConstructTrailer(string message)
	{
		return (Class439.smethod_0(-435285753) + CalculateChecksum(message.Replace('|', '\u0001').ToString()) + Class439.smethod_0(-435388342)).Replace('|', '\u0001');
	}

	private string CalculateChecksum(string dataToCalculate)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(dataToCalculate);
		int num = 0;
		for (int i = 0; i < dataToCalculate.Length; i++)
		{
			num += bytes[i];
		}
		return (num % 256).ToString().PadLeft(3, '0');
	}

	private string SessionMessageCode(SessionMessageType type)
	{
		return type switch
		{
			SessionMessageType.Logon => Class439.smethod_0(-435374710), 
			SessionMessageType.Logout => Class439.smethod_0(-435416490), 
			SessionMessageType.Heartbeat => Class439.smethod_0(-435408758), 
			SessionMessageType.TestRequest => Class439.smethod_0(-435416498), 
			SessionMessageType.Resend => Class439.smethod_0(-435416458), 
			SessionMessageType.Reject => Class439.smethod_0(-435416506), 
			SessionMessageType.SequenceReset => Class439.smethod_0(-435390404), 
			_ => Class439.smethod_0(-435408758), 
		};
	}

	private string ApplicationMessageCode(ApplicationMessageType type)
	{
		return type switch
		{
			ApplicationMessageType.QuoteRequest => Class439.smethod_0(-435285731), 
			ApplicationMessageType.MarketDataRequest => Class439.smethod_0(-435285739), 
			ApplicationMessageType.MarketDataIncrementalRefresh => Class439.smethod_0(-435319864), 
			ApplicationMessageType.NewOrderSingle => Class439.smethod_0(-435280386), 
			ApplicationMessageType.OrderCancelRequest => Class439.smethod_0(-435409133), 
			ApplicationMessageType.OrderStatusRequest => Class439.smethod_0(-435285779), 
			ApplicationMessageType.ExecutionReport => Class439.smethod_0(-435417647), 
			ApplicationMessageType.BusinessMessageReject => Class439.smethod_0(-435285787), 
			ApplicationMessageType.RequestForPosition => Class439.smethod_0(-435285763), 
			ApplicationMessageType.PositionReport => Class439.smethod_0(-435285814), 
			ApplicationMessageType.MassQuoteAknowledgement => Class439.smethod_0(-435392323), 
			_ => Class439.smethod_0(-435408758), 
		};
	}

	public void SubcribeSymbol(string SymbName)
	{
	}

	public void UnsubcribeSymbol(string SymbName)
	{
	}

	public double GetBalance()
	{
		return Balance;
	}

	public double GetEquity()
	{
		return Equity;
	}

	public double GetMargin()
	{
		return Margin;
	}

	public double GetLeverage()
	{
		return Leverage;
	}
}
