using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using FXCommonObjects;
using Microsoft.Win32;
using Rithmic;
using com.omnesys.omne.om;
using com.omnesys.rapi;

public sealed class GClass67 : GInterface0
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct96 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public GClass67 gclass67_0;

		private void MoveNext()
		{
			int num = int_0;
			GClass67 gClass = gclass67_0;
			try
			{
				if (gClass.Status != ConnectionStatus.DISCONNECTED)
				{
					if (gClass.method_10() && gClass.list_3.Count > 0)
					{
						string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435258690);
						if (!Directory.Exists(text))
						{
							try
							{
								Directory.CreateDirectory(text);
							}
							catch (Exception ex)
							{
								gClass.WriteToLog(Class439.smethod_0(-435258748) + ex.Message);
								goto end_IL_000f;
							}
						}
						string path = text + Class439.smethod_0(-435258764) + DateTime.Now.ToString(Class439.smethod_0(-435326027)) + Class439.smethod_0(-435380404);
						StringBuilder stringBuilder = new StringBuilder();
						List<string> list_ = gClass.list_3;
						bool lockTaken = false;
						try
						{
							Monitor.Enter(list_, ref lockTaken);
							for (int i = 0; i < gClass.list_3.Count; i++)
							{
								stringBuilder.AppendLine(gClass.list_3[i]);
							}
						}
						finally
						{
							if (num < 0 && lockTaken)
							{
								Monitor.Exit(list_);
							}
						}
						gClass.list_3.Clear();
						try
						{
							File.WriteAllText(path, stringBuilder.ToString(), Encoding.Unicode);
						}
						catch (Exception)
						{
						}
					}
					try
					{
						if (gClass.rengine_0 != null)
						{
							if (gClass.class183_0.method_0() != null)
							{
								gClass.rengine_0.unsubscribeOrder(gClass.class183_0.method_0());
							}
							gClass.rengine_0.logout();
							gClass.rengine_0.shutdown();
						}
					}
					catch (OMException ex3)
					{
						Console.Out.WriteLine(Class439.smethod_0(-435258680) + ex3.Message);
					}
					catch (Exception ex4)
					{
						Console.Out.WriteLine(Class439.smethod_0(-435258669) + ex4.Message);
					}
					gClass.Status = ConnectionStatus.DISCONNECTED;
					gClass.gdelegate5_0?.Invoke(gClass, gClass.Status);
				}
				end_IL_000f:;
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
	private struct Struct97 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public GClass67 gclass67_0;

		private void MoveNext()
		{
			int num = int_0;
			GClass67 gClass = gclass67_0;
			try
			{
				gClass.list_3.Clear();
				gClass.WriteToLog(Class439.smethod_0(-435372648));
				gClass.Status = ConnectionStatus.CONNECTING;
				gClass.dictionary_0.Clear();
				gClass.method_21();
				gClass.class183_0 = new Class183(gClass);
				gClass.rengineParams_0 = new REngineParams();
				gClass.rengineParams_0.AppName = Class439.smethod_0(-435259391);
				gClass.rengineParams_0.AppVersion = Class439.smethod_0(-435258389);
				gClass.rengineParams_0.AdmCallbacks = new Class339();
				gClass.rengineParams_0.DmnSrvrAddr = gClass.string_9;
				gClass.rengineParams_0.DomainName = gClass.string_10;
				gClass.rengineParams_0.LicSrvrAddr = gClass.string_11;
				gClass.rengineParams_0.LocBrokAddr = gClass.string_12;
				gClass.rengineParams_0.LoggerAddr = gClass.string_13;
				string text = Application.StartupPath + Class439.smethod_0(-435258395);
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				gClass.rengineParams_0.LogFilePath = text + Class439.smethod_0(-435258418);
				try
				{
					gClass.rengine_0 = new REngine(gClass.rengineParams_0);
					if (!gClass.method_8())
					{
						gClass.rengine_0.login((RCallbacks)gClass.class183_0, (string)null, gClass.method_0(), gClass.method_2(), gClass.string_14, (string)null, gClass.method_0(), gClass.method_2(), gClass.string_15, (string)null, string.Empty, string.Empty, string.Empty, string.Empty);
					}
					else
					{
						gClass.rengine_0.setEnvironmentVariable(Class439.smethod_0(-435258452), Class439.smethod_0(-435258439), Class439.smethod_0(-435390404));
						gClass.rengine_0.setEnvironmentVariable(Class439.smethod_0(-435258452), Class439.smethod_0(-435258496), Class439.smethod_0(-435390404));
						gClass.rengine_0.login((RCallbacks)gClass.class183_0, (string)null, gClass.method_0(), gClass.method_2(), Class439.smethod_0(-435258517), (string)null, gClass.method_0(), gClass.method_2(), string.Empty, (string)null, string.Empty, gClass.method_0(), gClass.method_2(), Class439.smethod_0(-435258500));
						gClass.class183_0.method_5(bool_5: true);
					}
					DateTime now = DateTime.Now;
					while (true)
					{
						if (!gClass.class183_0.method_3() || !gClass.class183_0.method_4())
						{
							Thread.Sleep(1000);
							if ((DateTime.Now - now).TotalSeconds > 30.0)
							{
								gClass.Status = ConnectionStatus.BROKEN;
								gClass.WriteToLog(Class439.smethod_0(-435258559));
								break;
							}
							continue;
						}
						gClass.WriteToLog(Class439.smethod_0(-435258565));
						List<GClass47>.Enumerator enumerator = gClass.SymbolsList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								GClass47 current = enumerator.Current;
								gClass.WriteToLog(Class439.smethod_0(-435378575) + current.Name);
								gClass.SubcribeSymbol(current.Name);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator).Dispose();
							}
						}
						if (!gClass.method_8())
						{
							now = DateTime.Now;
							while (!gClass.class183_0.method_1())
							{
								Thread.Sleep(1000);
								if ((DateTime.Now - now).TotalSeconds > 30.0)
								{
									gClass.Status = ConnectionStatus.BROKEN;
								}
							}
							if (gClass.class183_0.method_0() == null)
							{
								gClass.WriteToLog(Class439.smethod_0(-435258604));
								gClass.Status = ConnectionStatus.BROKEN;
								break;
							}
							try
							{
								gClass.rengine_0.subscribeOrder(gClass.class183_0.method_0());
							}
							catch
							{
							}
							gClass.class183_0.method_8(gClass.method_4());
							gClass.rengine_0.listTradeRoutes(null);
							while (!gClass.class183_0.method_2())
							{
								Thread.Sleep(1000);
							}
						}
						gClass.Status = ConnectionStatus.CONNECTED;
						gClass.gdelegate5_0?.Invoke(gClass, gClass.Status);
						break;
					}
				}
				catch (OMException ex)
				{
					gClass.Status = ConnectionStatus.BROKEN;
					gClass.WriteToLog(Class439.smethod_0(-435258680) + ex.Message);
				}
				catch (Exception ex2)
				{
					gClass.Status = ConnectionStatus.BROKEN;
					gClass.WriteToLog(Class439.smethod_0(-435258669) + ex2.Message);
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

	private string string_0 = string.Empty;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	public string string_3 = Class439.smethod_0(-435275760);

	public string string_4 = string.Empty;

	private RithmicSystems rithmicSystems_0 = RithmicSystems.Rithmic_Test_Orangeburg;

	private bool bool_0;

	private bool bool_1;

	private string string_5;

	public List<string> list_0;

	private ConnectionStatus connectionStatus_0;

	private string string_6 = string.Empty;

	private FXSymbolList fxsymbolList_0;

	private List<GClass36> list_1 = new List<GClass36>();

	private List<string> list_2;

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private GDelegate1 gdelegate1_0;

	private DateTime dateTime_0 = DateTime.MinValue;

	private bool bool_2;

	private List<string> list_3 = new List<string>();

	private Class183 class183_0;

	private REngineParams rengineParams_0;

	private REngine rengine_0;

	private string string_7 = Class439.smethod_0(-435258810);

	private string string_8 = Class439.smethod_0(-435258838);

	private string string_9 = Class439.smethod_0(-435258828);

	private string string_10 = Class439.smethod_0(-435257946);

	private string string_11 = Class439.smethod_0(-435257981);

	private string string_12 = Class439.smethod_0(-435258051);

	private string string_13 = Class439.smethod_0(-435258089);

	private string string_14 = Class439.smethod_0(-435258240);

	private string string_15 = Class439.smethod_0(-435258262);

	public Dictionary<string, string> dictionary_0 = new Dictionary<string, string>();

	public System.Timers.Timer timer_0;

	public string Host
	{
		[CompilerGenerated]
		get
		{
			return string_5;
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

	public string SymbolsFilePath
	{
		[CompilerGenerated]
		get
		{
			return string_6;
		}
		[CompilerGenerated]
		set
		{
			string_6 = value;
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

	public GClass67()
	{
		method_20();
	}

	public string method_0()
	{
		return string_0;
	}

	public void method_1(string string_16)
	{
		string_0 = string_16;
	}

	public string method_2()
	{
		return string_1;
	}

	public void method_3(string string_16)
	{
		string_1 = string_16;
	}

	public string method_4()
	{
		return string_2;
	}

	public void method_5(string string_16)
	{
		string_2 = string_16;
	}

	public RithmicSystems method_6()
	{
		return rithmicSystems_0;
	}

	public void method_7(RithmicSystems rithmicSystems_1)
	{
		rithmicSystems_0 = rithmicSystems_1;
	}

	public bool method_8()
	{
		return bool_0;
	}

	public void method_9(bool bool_3)
	{
		bool_0 = bool_3;
	}

	public bool method_10()
	{
		return bool_1;
	}

	public void method_11(bool bool_3)
	{
		bool_1 = bool_3;
	}

	public void method_12(string string_16)
	{
		string_5 = string_16;
	}

	public void method_13(GDelegate1 gdelegate1_1)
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

	public void method_14(GDelegate1 gdelegate1_1)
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

	private void method_15()
	{
		timer_0 = new System.Timers.Timer(10000.0);
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.AutoReset = true;
	}

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (Status != ConnectionStatus.CONNECTING)
		{
			if (Status == ConnectionStatus.DISCONNECTED)
			{
				timer_0.Enabled = false;
			}
			else
			{
				Connect();
			}
		}
	}

	public void method_16(string string_16, double double_0, double double_1, int int_0, int int_1)
	{
		if (!method_10())
		{
			return;
		}
		string text = DateTime.UtcNow.ToString(Class439.smethod_0(-435406209));
		string text2 = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(int_0).AddMilliseconds(int_1 / 1000).ToString(Class439.smethod_0(-435406209));
		lock (list_3)
		{
			list_3.Add(text + Class439.smethod_0(-435389691) + text2 + Class439.smethod_0(-435389691) + string_16 + Class439.smethod_0(-435389691) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435389691) + double_1.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435389691) + int_0 + Class439.smethod_0(-435389691) + int_1);
		}
	}

	public void method_17(GClass47 gclass47_0)
	{
		gdelegate2_0?.Invoke(this, gclass47_0);
	}

	public void method_18(FXOrder fxorder_0)
	{
		gdelegate7_0?.Invoke(this, fxorder_0);
	}

	public void method_19(ConnectionStatus connectionStatus_1)
	{
		gdelegate5_0?.Invoke(this, connectionStatus_1);
	}

	private void method_20()
	{
		SymbolsList = new FXSymbolList();
		ConnectionLog = new List<string>();
		if (File.Exists(SymbolsFilePath))
		{
			SymbolsList.LoadSymbolsListFromFile(SymbolsFilePath);
		}
		Status = ConnectionStatus.DISCONNECTED;
		method_15();
	}

	private void method_21()
	{
		if (method_6() == RithmicSystems.Apex_Europe)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435258244);
			string_10 = Class439.smethod_0(-435257403);
			string_11 = Class439.smethod_0(-435257413);
			string_12 = Class439.smethod_0(-435257594);
			string_13 = Class439.smethod_0(-435257627);
			string_15 = Class439.smethod_0(-435257705);
			string_14 = Class439.smethod_0(-435257739);
		}
		if (method_6() == RithmicSystems.Apex_Chicago_Area)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435257627);
			string_15 = Class439.smethod_0(-435265330);
			string_14 = Class439.smethod_0(-435265323);
		}
		if (method_6() == RithmicSystems.Rithmic_Test)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435258828);
			string_10 = Class439.smethod_0(-435257946);
			string_11 = Class439.smethod_0(-435257981);
			string_12 = Class439.smethod_0(-435258051);
			string_13 = Class439.smethod_0(-435258089);
			string_15 = Class439.smethod_0(-435258262);
			string_14 = Class439.smethod_0(-435258240);
		}
		if (method_6() == RithmicSystems.Rithmic_Test_Orangeburg)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435258828);
			string_10 = Class439.smethod_0(-435257946);
			string_11 = Class439.smethod_0(-435257981);
			string_12 = Class439.smethod_0(-435258051);
			string_13 = Class439.smethod_0(-435265360);
			string_14 = Class439.smethod_0(-435258240);
			string_15 = Class439.smethod_0(-435258262);
		}
		if (method_6() == RithmicSystems.Rithmic_Test_Aggregated_Orangeburg)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435258828);
			string_10 = Class439.smethod_0(-435257946);
			string_11 = Class439.smethod_0(-435257981);
			string_12 = Class439.smethod_0(-435258051);
			string_13 = Class439.smethod_0(-435265360);
			string_14 = Class439.smethod_0(-435265491);
			string_15 = Class439.smethod_0(-435258262);
		}
		if (method_6() == RithmicSystems.Rithmic_Test_LAN)
		{
			string_7 = Class439.smethod_0(-435265525);
			string_9 = Class439.smethod_0(-435265505);
			string_10 = Class439.smethod_0(-435264540);
			string_11 = Class439.smethod_0(-435257981);
			string_12 = Class439.smethod_0(-435264563);
			string_13 = Class439.smethod_0(-435264598);
			string_14 = Class439.smethod_0(-435264589);
			string_15 = Class439.smethod_0(-435264615);
		}
		if (method_6() == RithmicSystems.Rithmic_Paper_Trading_Chicago_Area)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435264665);
			string_10 = Class439.smethod_0(-435264819);
			string_11 = Class439.smethod_0(-435264851);
			string_12 = Class439.smethod_0(-435264972);
			string_13 = Class439.smethod_0(-435264018);
			string_14 = Class439.smethod_0(-435264141);
			string_15 = Class439.smethod_0(-435264161);
		}
		if (method_6() == RithmicSystems.Rithmic_Paper_Trading)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435264197);
			string_10 = Class439.smethod_0(-435264819);
			string_11 = Class439.smethod_0(-435264342);
			string_12 = Class439.smethod_0(-435264443);
			string_13 = Class439.smethod_0(-435264449);
			string_15 = Class439.smethod_0(-435264161);
			string_14 = Class439.smethod_0(-435264141);
		}
		if (method_6() == RithmicSystems.Rithmic_Paper_Trading_Europe)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435264197);
			string_10 = Class439.smethod_0(-435264819);
			string_11 = Class439.smethod_0(-435264342);
			string_12 = Class439.smethod_0(-435264443);
			string_13 = Class439.smethod_0(-435264449);
			string_15 = Class439.smethod_0(-435263575);
			string_14 = Class439.smethod_0(-435263602);
		}
		if (method_6() == RithmicSystems.Rithmic_Paper_Trading_Satellite)
		{
			string_7 = Class439.smethod_0(-435263633);
			string_9 = Class439.smethod_0(-435264197);
			string_10 = Class439.smethod_0(-435263628);
			string_11 = Class439.smethod_0(-435264342);
			string_12 = Class439.smethod_0(-435263710);
			string_13 = Class439.smethod_0(-435264449);
			string_15 = Class439.smethod_0(-435263740);
			string_14 = Class439.smethod_0(-435263771);
		}
		if (method_6() == RithmicSystems.Rithmic_01_US_West)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435263782);
			string_15 = Class439.smethod_0(-435263884);
			string_14 = Class439.smethod_0(-435263913);
		}
		if (method_6() == RithmicSystems.Rithmic_01_US_West_Aggregated)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435263782);
			string_15 = Class439.smethod_0(-435263884);
			string_14 = Class439.smethod_0(-435263952);
		}
		if (method_6() == RithmicSystems.Rithmic_01_US_East)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435263782);
			string_15 = Class439.smethod_0(-435263983);
			string_14 = Class439.smethod_0(-435262992);
		}
		if (method_6() == RithmicSystems.Rithmic_01_US_East_Aggregated)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435263782);
			string_15 = Class439.smethod_0(-435263983);
			string_14 = Class439.smethod_0(-435263021);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Singapore)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435263050);
			string_11 = Class439.smethod_0(-435263081);
			string_12 = Class439.smethod_0(-435263238);
			string_13 = Class439.smethod_0(-435257627);
			string_15 = Class439.smethod_0(-435263271);
			string_14 = Class439.smethod_0(-435263299);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Singapore_Aggregated)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435263782);
			string_15 = Class439.smethod_0(-435263271);
			string_14 = Class439.smethod_0(-435263343);
		}
		if (method_6() == RithmicSystems.Rithmic_01_MDP3_Summary)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435263782);
			string_15 = Class439.smethod_0(-435263415);
			string_14 = Class439.smethod_0(-435263407);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Europe)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435263782);
			string_15 = Class439.smethod_0(-435263575);
			string_14 = Class439.smethod_0(-435263602);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Europe_Aggregated)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435263782);
			string_15 = Class439.smethod_0(-435263575);
			string_14 = Class439.smethod_0(-435263427);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Frankfurt)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435263466);
			string_11 = Class439.smethod_0(-435262473);
			string_12 = Class439.smethod_0(-435262631);
			string_13 = Class439.smethod_0(-435257627);
			string_15 = Class439.smethod_0(-435262660);
			string_14 = Class439.smethod_0(-435262704);
		}
		if (method_6() == RithmicSystems.Rithmic_01_HongKong)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435262732);
			string_11 = Class439.smethod_0(-435262763);
			string_12 = Class439.smethod_0(-435262914);
			string_13 = Class439.smethod_0(-435257627);
			string_15 = Class439.smethod_0(-435262947);
			string_14 = Class439.smethod_0(-435261968);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Colo_75)
		{
			string_7 = Class439.smethod_0(-435261993);
			string_9 = Class439.smethod_0(-435262022);
			string_10 = Class439.smethod_0(-435262060);
			string_11 = Class439.smethod_0(-435262095);
			string_12 = Class439.smethod_0(-435262173);
			string_13 = Class439.smethod_0(-435262179);
			string_15 = Class439.smethod_0(-435262257);
			string_14 = Class439.smethod_0(-435262252);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Colo_75_MDP3)
		{
			string_7 = Class439.smethod_0(-435261993);
			string_9 = Class439.smethod_0(-435262022);
			string_10 = Class439.smethod_0(-435262060);
			string_11 = Class439.smethod_0(-435262095);
			string_12 = Class439.smethod_0(-435262173);
			string_13 = Class439.smethod_0(-435262179);
			string_15 = Class439.smethod_0(-435262257);
			string_14 = Class439.smethod_0(-435262282);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Chicago)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435263782);
			string_15 = Class439.smethod_0(-435262313);
			string_14 = Class439.smethod_0(-435262352);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Chicago_Area)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435263782);
			string_15 = Class439.smethod_0(-435263415);
			string_14 = Class439.smethod_0(-435262371);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Chicago_Area_Aggregated)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435257809);
			string_10 = Class439.smethod_0(-435265093);
			string_11 = Class439.smethod_0(-435265128);
			string_12 = Class439.smethod_0(-435265260);
			string_13 = Class439.smethod_0(-435263782);
			string_15 = Class439.smethod_0(-435263415);
			string_14 = Class439.smethod_0(-435262405);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Aurora_Area)
		{
			string_7 = Class439.smethod_0(-435262459);
			string_9 = Class439.smethod_0(-435261460);
			string_10 = Class439.smethod_0(-435261537);
			string_11 = Class439.smethod_0(-435261593);
			string_12 = Class439.smethod_0(-435261674);
			string_13 = Class439.smethod_0(-435261752);
			string_15 = Class439.smethod_0(-435261830);
			string_14 = Class439.smethod_0(-435261885);
		}
		if (method_6() == RithmicSystems.Rithmic_01_Aurora_Area_Aggregated)
		{
			string_7 = Class439.smethod_0(-435262459);
			string_9 = Class439.smethod_0(-435261460);
			string_10 = Class439.smethod_0(-435261537);
			string_11 = Class439.smethod_0(-435261593);
			string_12 = Class439.smethod_0(-435261674);
			string_13 = Class439.smethod_0(-435261752);
			string_15 = Class439.smethod_0(-435261830);
			string_14 = Class439.smethod_0(-435261912);
		}
		if (method_6() == RithmicSystems.TheTradingPit_Frankfurt)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435261899);
			string_10 = Class439.smethod_0(-435263466);
			string_11 = Class439.smethod_0(-435269271);
			string_12 = Class439.smethod_0(-435262631);
			string_13 = Class439.smethod_0(-435269428);
			string_15 = Class439.smethod_0(-435269565);
			string_14 = Class439.smethod_0(-435269593);
		}
		if (method_6() == RithmicSystems.TopstepTrader_Frankfurt)
		{
			string_7 = Class439.smethod_0(-435258810);
			string_9 = Class439.smethod_0(-435264665);
			string_10 = Class439.smethod_0(-435269601);
			string_11 = Class439.smethod_0(-435268611);
			string_12 = Class439.smethod_0(-435268782);
			string_13 = Class439.smethod_0(-435264018);
			string_15 = Class439.smethod_0(-435268815);
			string_14 = Class439.smethod_0(-435268843);
		}
	}

	public async Task Connect()
	{
		list_3.Clear();
		WriteToLog(Class439.smethod_0(-435372648));
		Status = ConnectionStatus.CONNECTING;
		dictionary_0.Clear();
		method_21();
		class183_0 = new Class183(this);
		rengineParams_0 = new REngineParams();
		rengineParams_0.AppName = Class439.smethod_0(-435259391);
		rengineParams_0.AppVersion = Class439.smethod_0(-435258389);
		rengineParams_0.AdmCallbacks = new Class339();
		rengineParams_0.DmnSrvrAddr = string_9;
		rengineParams_0.DomainName = string_10;
		rengineParams_0.LicSrvrAddr = string_11;
		rengineParams_0.LocBrokAddr = string_12;
		rengineParams_0.LoggerAddr = string_13;
		string text = Application.StartupPath + Class439.smethod_0(-435258395);
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		rengineParams_0.LogFilePath = text + Class439.smethod_0(-435258418);
		try
		{
			rengine_0 = new REngine(rengineParams_0);
			if (!method_8())
			{
				rengine_0.login((RCallbacks)class183_0, (string)null, method_0(), method_2(), string_14, (string)null, method_0(), method_2(), string_15, (string)null, string.Empty, string.Empty, string.Empty, string.Empty);
			}
			else
			{
				rengine_0.setEnvironmentVariable(Class439.smethod_0(-435258452), Class439.smethod_0(-435258439), Class439.smethod_0(-435390404));
				rengine_0.setEnvironmentVariable(Class439.smethod_0(-435258452), Class439.smethod_0(-435258496), Class439.smethod_0(-435390404));
				rengine_0.login((RCallbacks)class183_0, (string)null, method_0(), method_2(), Class439.smethod_0(-435258517), (string)null, method_0(), method_2(), string.Empty, (string)null, string.Empty, method_0(), method_2(), Class439.smethod_0(-435258500));
				class183_0.method_5(bool_5: true);
			}
			DateTime now = DateTime.Now;
			do
			{
				if (!class183_0.method_3() || !class183_0.method_4())
				{
					Thread.Sleep(1000);
					continue;
				}
				WriteToLog(Class439.smethod_0(-435258565));
				foreach (GClass47 symbols in SymbolsList)
				{
					WriteToLog(Class439.smethod_0(-435378575) + symbols.Name);
					SubcribeSymbol(symbols.Name);
				}
				if (!method_8())
				{
					now = DateTime.Now;
					while (!class183_0.method_1())
					{
						Thread.Sleep(1000);
						if ((DateTime.Now - now).TotalSeconds > 30.0)
						{
							Status = ConnectionStatus.BROKEN;
						}
					}
					if (class183_0.method_0() == null)
					{
						WriteToLog(Class439.smethod_0(-435258604));
						Status = ConnectionStatus.BROKEN;
						return;
					}
					try
					{
						rengine_0.subscribeOrder(class183_0.method_0());
					}
					catch
					{
					}
					class183_0.method_8(method_4());
					rengine_0.listTradeRoutes(null);
					while (!class183_0.method_2())
					{
						Thread.Sleep(1000);
					}
				}
				Status = ConnectionStatus.CONNECTED;
				gdelegate5_0?.Invoke(this, Status);
				return;
			}
			while (!((DateTime.Now - now).TotalSeconds > 30.0));
			Status = ConnectionStatus.BROKEN;
			WriteToLog(Class439.smethod_0(-435258559));
		}
		catch (OMException ex)
		{
			Status = ConnectionStatus.BROKEN;
			WriteToLog(Class439.smethod_0(-435258680) + ex.Message);
		}
		catch (Exception ex2)
		{
			Status = ConnectionStatus.BROKEN;
			WriteToLog(Class439.smethod_0(-435258669) + ex2.Message);
		}
	}

	public async Task Disconnect()
	{
		if (Status == ConnectionStatus.DISCONNECTED)
		{
			return;
		}
		if (method_10() && list_3.Count > 0)
		{
			string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435258690);
			if (!Directory.Exists(text))
			{
				try
				{
					Directory.CreateDirectory(text);
				}
				catch (Exception ex)
				{
					WriteToLog(Class439.smethod_0(-435258748) + ex.Message);
					return;
				}
			}
			string path = text + Class439.smethod_0(-435258764) + DateTime.Now.ToString(Class439.smethod_0(-435326027)) + Class439.smethod_0(-435380404);
			StringBuilder stringBuilder = new StringBuilder();
			lock (list_3)
			{
				for (int i = 0; i < list_3.Count; i++)
				{
					stringBuilder.AppendLine(list_3[i]);
				}
			}
			list_3.Clear();
			try
			{
				File.WriteAllText(path, stringBuilder.ToString(), Encoding.Unicode);
			}
			catch (Exception)
			{
			}
		}
		try
		{
			if (rengine_0 != null)
			{
				if (class183_0.method_0() != null)
				{
					rengine_0.unsubscribeOrder(class183_0.method_0());
				}
				rengine_0.logout();
				rengine_0.shutdown();
			}
		}
		catch (OMException ex3)
		{
			Console.Out.WriteLine(Class439.smethod_0(-435258680) + ex3.Message);
		}
		catch (Exception ex4)
		{
			Console.Out.WriteLine(Class439.smethod_0(-435258669) + ex4.Message);
		}
		Status = ConnectionStatus.DISCONNECTED;
		gdelegate5_0?.Invoke(this, Status);
	}

	public void SaveToRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(AppKey);
		registryKey.SetValue(Class439.smethod_0(-435390554), method_0());
		// DPAPI-encrypted for this Windows user (as TradeLocker / DXtrade): the registry and its .reg backups no longer hold it in plain text.
		string protectedPassword = TradeLockerConnector.Protect(method_2());
		if (protectedPassword != null)
		{
			registryKey.SetValue(Class439.smethod_0(-435280590), protectedPassword);
		}
		registryKey.SetValue(Class439.smethod_0(-435413480), method_4());
		registryKey.SetValue(Class439.smethod_0(-435268915), string_4);
		registryKey.SetValue(Class439.smethod_0(-435258452), method_6());
		registryKey.SetValue(Class439.smethod_0(-435268897), method_10());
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
		method_1(registryKey.GetValue(Class439.smethod_0(-435390554), string.Empty).ToString());
		method_3(TradeLockerConnector.Unprotect(registryKey.GetValue(Class439.smethod_0(-435280590), string.Empty).ToString()));
		method_5(registryKey.GetValue(Class439.smethod_0(-435413480), string.Empty).ToString());
		string_4 = registryKey.GetValue(Class439.smethod_0(-435268915), string.Empty).ToString();
		method_11(bool.Parse(registryKey.GetValue(Class439.smethod_0(-435268897), Class439.smethod_0(-435404847)).ToString()));
		method_7((RithmicSystems)Enum.Parse(typeof(RithmicSystems), registryKey.GetValue(Class439.smethod_0(-435258452), Class439.smethod_0(-435268948)).ToString()));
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
		string[] array = SymbName.Split('.');
		rengine_0.subscribe(array[1], array[0], SubscriptionFlags.Prints | SubscriptionFlags.Best, null);
	}

	public void UnsubcribeSymbol(string SymbName)
	{
	}

	public bool SendOrder(FXOrder Order)
	{
		Order.ClientOrderId = Environment.TickCount + Class439.smethod_0(-435413699) + Order.GetHashCode();
		WriteToLog(Class439.smethod_0(-435410590) + Order.ToString());
		if (!class183_0.method_4())
		{
			WriteToLog(Class439.smethod_0(-435268978));
			return false;
		}
		if (Order.Type == ordType.MARKET)
		{
			return method_22(Order);
		}
		if (Order.Type == ordType.LIMIT)
		{
			return method_23(Order);
		}
		return true;
	}

	public bool method_22(FXOrder fxorder_0)
	{
		try
		{
			string[] array = fxorder_0.Symbol.Split('.');
			MarketOrderParams marketOrderParams = new MarketOrderParams();
			marketOrderParams.Account = class183_0.method_0();
			marketOrderParams.BuySellType = ((fxorder_0.Side == ordSide.BUY) ? Class439.smethod_0(-435374718) : Class439.smethod_0(-435361017));
			marketOrderParams.Context = null;
			marketOrderParams.Duration = Constants.ORDER_DURATION_DAY;
			marketOrderParams.EntryType = Constants.ORDER_ENTRY_TYPE_MANUAL;
			marketOrderParams.Exchange = array[1];
			marketOrderParams.Qty = (int)fxorder_0.Volume;
			marketOrderParams.Symbol = array[0];
			marketOrderParams.Tag = fxorder_0.ClientOrderId;
			try
			{
				marketOrderParams.TradeRoute = dictionary_0[array[1]];
			}
			catch
			{
			}
			marketOrderParams.UserMsg = null;
			rengine_0.sendOrder(marketOrderParams);
		}
		catch (OMException ex)
		{
			WriteToLog(Class439.smethod_0(-435269046) + ex.Message);
			return false;
		}
		catch (Exception ex2)
		{
			WriteToLog(Class439.smethod_0(-435269033) + ex2.Message);
			return false;
		}
		return true;
	}

	public bool method_23(FXOrder fxorder_0)
	{
		try
		{
			string[] array = fxorder_0.Symbol.Split('.');
			LimitOrderParams limitOrderParams = new LimitOrderParams();
			limitOrderParams.Account = class183_0.method_0();
			limitOrderParams.BuySellType = ((fxorder_0.Side == ordSide.BUY) ? Class439.smethod_0(-435374718) : Class439.smethod_0(-435361017));
			limitOrderParams.Context = null;
			if (fxorder_0.TimeInForce == ordTimeInForce.FOK)
			{
				limitOrderParams.Duration = Constants.ORDER_DURATION_FOK;
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.IOC)
			{
				limitOrderParams.Duration = Constants.ORDER_DURATION_IOC;
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.GTC)
			{
				limitOrderParams.Duration = Constants.ORDER_DURATION_GTC;
			}
			limitOrderParams.EntryType = Constants.ORDER_ENTRY_TYPE_MANUAL;
			limitOrderParams.Exchange = array[1];
			limitOrderParams.Qty = (int)fxorder_0.Volume;
			limitOrderParams.Symbol = array[0];
			limitOrderParams.Price = fxorder_0.LimitPrice;
			limitOrderParams.Tag = fxorder_0.ClientOrderId;
			try
			{
				limitOrderParams.TradeRoute = dictionary_0[array[1]];
			}
			catch
			{
			}
			limitOrderParams.UserMsg = null;
			rengine_0.sendOrder(limitOrderParams);
		}
		catch (OMException ex)
		{
			WriteToLog(Class439.smethod_0(-435269046) + ex.Message);
			return false;
		}
		catch (Exception ex2)
		{
			WriteToLog(Class439.smethod_0(-435269033) + ex2.Message);
			return false;
		}
		return true;
	}

	public bool CloseOrder(FXOrder Order)
	{
		WriteToLog(Class439.smethod_0(-435390263) + Order.ToString());
		if (!class183_0.method_4())
		{
			WriteToLog(Class439.smethod_0(-435269068));
			return false;
		}
		Order.ClientOrderId = Environment.TickCount + Class439.smethod_0(-435413699) + Order.GetHashCode();
		if (Order.Type == ordType.MARKET)
		{
			return method_22(Order);
		}
		if (Order.Type == ordType.LIMIT)
		{
			return method_23(Order);
		}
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
