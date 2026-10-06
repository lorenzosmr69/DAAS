using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;
using SuperSocket.ClientEngine;
using WebSocket4Net;
using Websocket.Client;

internal sealed class Class452 : GInterface1
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct90 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class452 class452_0;

		private void MoveNext()
		{
			Class452 @class = class452_0;
			try
			{
				@class.imethod_13(ConnectionStatus.DISCONNECTED);
				@class.websocketClient_0.Stop(WebSocketCloseStatus.NormalClosure, string.Empty);
				@class.imethod_25(Class439.smethod_0(-435374618));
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
	private struct Struct91 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class452 class452_0;

		private void MoveNext()
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			Class452 @class = class452_0;
			try
			{
				@class.imethod_13(ConnectionStatus.CONNECTING);
				Uri uri = new Uri(@class.imethod_0());
				@class.websocketClient_0 = new WebsocketClient(uri, (Func<ClientWebSocket>)null);
				@class.websocketClient_0.ReconnectTimeout = TimeSpan.FromSeconds(30.0);
				@class.websocketClient_0.Start();
				@class.imethod_25(Class439.smethod_0(-435383173));
				Task.Run((Action)@class.method_9);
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

	private string string_0;

	private string string_1;

	private string string_2;

	private string string_3;

	private int int_0;

	private double double_0;

	public object object_0 = new object();

	public SessionQualifier sessionQualifier_0;

	private ConnectionStatus connectionStatus_0;

	private string string_4;

	private FXSymbolList fxsymbolList_0;

	private List<string> list_0;

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private System.Timers.Timer timer_0;

	private DateTime dateTime_0 = new DateTime(1970, 1, 1);

	private WebsocketClient websocketClient_0;

	private ManualResetEvent manualResetEvent_0;

	public Class452(SessionQualifier sessionQualifier_1, string string_5, string string_6)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_5);
		imethod_5(string_6);
	}

	public Class452()
	{
		imethod_24();
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_0()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_1(string string_5)
	{
		string_0 = string_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_2()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_3(string string_5)
	{
		string_1 = string_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_4()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_5(string string_5)
	{
		string_2 = string_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_6()
	{
		return string_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_7(string string_5)
	{
		string_3 = string_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_8()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_9(int int_1)
	{
		int_0 = int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public double imethod_10()
	{
		return double_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_11(double double_1)
	{
		double_0 = double_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public ConnectionStatus imethod_12()
	{
		return connectionStatus_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_13(ConnectionStatus connectionStatus_1)
	{
		connectionStatus_0 = connectionStatus_1;
	}

	public string method_0()
	{
		return string_4;
	}

	public void method_1(string string_5)
	{
		string_4 = string_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public FXSymbolList imethod_14()
	{
		return fxsymbolList_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_15(FXSymbolList fxsymbolList_1)
	{
		fxsymbolList_0 = fxsymbolList_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<string> imethod_16()
	{
		return list_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_17(List<string> list_1)
	{
		list_0 = list_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_18(GDelegate2 gdelegate2_1)
	{
		GDelegate2 gDelegate = gdelegate2_0;
		GDelegate2 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate2 value = (GDelegate2)Delegate.Combine(gDelegate2, gdelegate2_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate2_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_19(GDelegate2 gdelegate2_1)
	{
		GDelegate2 gDelegate = gdelegate2_0;
		GDelegate2 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate2 value = (GDelegate2)Delegate.Remove(gDelegate2, gdelegate2_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate2_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_20(GDelegate7 gdelegate7_1)
	{
		GDelegate7 gDelegate = gdelegate7_0;
		GDelegate7 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate7 value = (GDelegate7)Delegate.Combine(gDelegate2, gdelegate7_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate7_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_21(GDelegate7 gdelegate7_1)
	{
		GDelegate7 gDelegate = gdelegate7_0;
		GDelegate7 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate7 value = (GDelegate7)Delegate.Remove(gDelegate2, gdelegate7_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate7_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_22(GDelegate5 gdelegate5_1)
	{
		GDelegate5 gDelegate = gdelegate5_0;
		GDelegate5 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate5 value = (GDelegate5)Delegate.Combine(gDelegate2, gdelegate5_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate5_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_23(GDelegate5 gdelegate5_1)
	{
		GDelegate5 gDelegate = gdelegate5_0;
		GDelegate5 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate5 value = (GDelegate5)Delegate.Remove(gDelegate2, gdelegate5_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate5_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	public void imethod_24()
	{
		imethod_13(ConnectionStatus.DISCONNECTED);
		timer_0 = new System.Timers.Timer(5000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		method_2();
	}

	public void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		imethod_26();
	}

	public void imethod_25(string string_5)
	{
		try
		{
			string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
			imethod_16().Insert(0, text + Class439.smethod_0(-435406247) + string_5);
		}
		catch (Exception)
		{
		}
	}

	private void method_2()
	{
		imethod_1(Class439.smethod_0(-435383230));
	}

	private void method_3(object sender, MessageReceivedEventArgs e)
	{
	}

	private void method_4(object sender, EventArgs e)
	{
		foreach (GClass47 item in imethod_14())
		{
			item.gclass21_0.list_0.Clear();
			item.gclass21_0.list_1.Clear();
		}
		imethod_25(Class439.smethod_0(-435404936));
		timer_0.Enabled = false;
		if (imethod_12() != ConnectionStatus.DISCONNECTED)
		{
			imethod_13(ConnectionStatus.BROKEN);
			timer_0.Enabled = true;
			imethod_13(ConnectionStatus.CONNECTING);
		}
		if (gdelegate5_0 != null)
		{
			gdelegate5_0(this, imethod_12());
		}
	}

	private void method_5(object sender, ErrorEventArgs e)
	{
		foreach (GClass47 item in imethod_14())
		{
			item.gclass21_0.list_0.Clear();
			item.gclass21_0.list_1.Clear();
		}
		imethod_25(Class439.smethod_0(-435374729) + e.Exception.Message);
	}

	public void method_6(string string_5)
	{
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_5);
		imethod_25(Class439.smethod_0(-435383233) + string_5);
		if (jsonObject[Class439.smethod_0(-435397695)] != null && jsonObject[Class439.smethod_0(-435397695)].ToString() == Class439.smethod_0(-435383286))
		{
			JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435413282)];
			if (jsonObject2[Class439.smethod_0(-435416198)] != null && jsonObject2[Class439.smethod_0(-435416198)].ToString() == Class439.smethod_0(-435391942))
			{
				imethod_25(Class439.smethod_0(-435405097));
				timer_0.Enabled = false;
				imethod_13(ConnectionStatus.CONNECTED);
				if (gdelegate5_0 != null)
				{
					gdelegate5_0(this, imethod_12());
				}
				for (int i = 0; i < imethod_14().Count; i++)
				{
					GClass47 gClass = imethod_14()[i];
					imethod_28(gClass.Name);
				}
				return;
			}
			if (jsonObject2[Class439.smethod_0(-435409468)] != null)
			{
				imethod_25(Class439.smethod_0(-435374729) + jsonObject2[Class439.smethod_0(-435409468)].ToString());
				imethod_13(ConnectionStatus.BROKEN);
				if (gdelegate5_0 != null)
				{
					gdelegate5_0(this, imethod_12());
				}
				return;
			}
		}
		if (jsonObject[Class439.smethod_0(-435374458)] != null && jsonObject[Class439.smethod_0(-435374458)].ToString() == Class439.smethod_0(-435383272))
		{
			jsonObject[Class439.smethod_0(-435383279)].ToString();
		}
	}

	public async Task imethod_26()
	{
		imethod_13(ConnectionStatus.CONNECTING);
		Uri uri = new Uri(imethod_0());
		websocketClient_0 = new WebsocketClient(uri, (Func<ClientWebSocket>)null);
		websocketClient_0.ReconnectTimeout = TimeSpan.FromSeconds(30.0);
		websocketClient_0.Start();
		imethod_25(Class439.smethod_0(-435383173));
		Task.Run((Action)method_9);
	}

	private string method_7()
	{
		ulong num = (ulong)(DateTime.UtcNow - dateTime_0).TotalMilliseconds;
		string value = Class158.smethod_0(num, imethod_4());
		string text = new JsonObject
		{
			{
				Class439.smethod_0(-435409928),
				Class439.smethod_0(-435382299)
			},
			{
				Class439.smethod_0(-435397695),
				Class439.smethod_0(-435383286)
			},
			{
				Class439.smethod_0(-435398200),
				imethod_2()
			},
			{
				Class439.smethod_0(-435398203),
				num
			},
			{
				Class439.smethod_0(-435399143),
				value
			}
		}.ToString();
		imethod_25(Class439.smethod_0(-435382288) + text);
		return text;
	}

	public async Task imethod_27()
	{
		imethod_13(ConnectionStatus.DISCONNECTED);
		websocketClient_0.Stop(WebSocketCloseStatus.NormalClosure, string.Empty);
		imethod_25(Class439.smethod_0(-435374618));
	}

	public GClass47 method_8(string string_5)
	{
		try
		{
			foreach (GClass47 item in imethod_14())
			{
				if (item.Name == string_5)
				{
					return item;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public void imethod_28(string string_5)
	{
		GClass47 gClass = method_8(string_5);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string text = Class439.smethod_0(-435382324) + gClass.UnicId + Class439.smethod_0(-435382308) + gClass.Name + Class439.smethod_0(-435382382);
			websocketClient_0.Send(text);
		}
	}

	public void imethod_29(string string_5)
	{
	}

	private void method_9()
	{
		websocketClient_0.Send(method_7());
	}
}
