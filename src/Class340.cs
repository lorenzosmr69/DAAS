using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;
using Newtonsoft.Json;
using SuperSocket.ClientEngine;
using WebSocket4Net;

internal sealed class Class340 : GInterface1
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct62 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class340 class340_0;

		private void MoveNext()
		{
			Class340 @class = class340_0;
			try
			{
				@class.imethod_13(ConnectionStatus.DISCONNECTED);
				if (@class.webSocket_0 != null)
				{
					@class.webSocket_0.Close();
				}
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
	private struct Struct63 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class340 class340_0;

		private void MoveNext()
		{
			Class340 @class = class340_0;
			try
			{
				@class.imethod_13(ConnectionStatus.CONNECTING);
				@class.webSocket_0 = new WebSocket(@class.imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
				@class.webSocket_0.Opened += @class.method_3;
				@class.webSocket_0.Error += @class.method_7;
				@class.webSocket_0.Closed += @class.method_6;
				@class.webSocket_0.MessageReceived += @class.method_5;
				try
				{
					@class.webSocket_0.Open();
				}
				catch (Exception ex)
				{
					@class.imethod_25(Class439.smethod_0(-435375610) + ex.Message);
					@class.imethod_13(ConnectionStatus.BROKEN);
					if (@class.gdelegate5_0 != null)
					{
						@class.gdelegate5_0(@class, @class.imethod_12());
					}
					@class.timer_0.Enabled = true;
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

	private WebSocket webSocket_0;

	public Class340(SessionQualifier sessionQualifier_1, string string_5, string string_6)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_5);
		imethod_5(string_6);
	}

	public Class340()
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
		imethod_1(Class439.smethod_0(-435372085));
	}

	private void method_3(object sender, EventArgs e)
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
	}

	private int method_4(int int_1)
	{
		return int_1 switch
		{
			0 => 1, 
			1 => 0, 
			3 => 2, 
			_ => 0, 
		};
	}

	private void method_5(object sender, MessageReceivedEventArgs e)
	{
		try
		{
			JsonArray jsonArray = (JsonArray)Jayrock.Json.Conversion.JsonConvert.Import(e.Message);
			if (jsonArray[0].ToString() != Class439.smethod_0(-435372116) && jsonArray[0].ToString() != Class439.smethod_0(-435372102))
			{
				imethod_25(e.Message);
			}
			else if (jsonArray[0].ToString() == Class439.smethod_0(-435372116))
			{
				GClass73 gClass = Newtonsoft.Json.JsonConvert.DeserializeObject<GClass73>(jsonArray[1].ToString());
				GClass47 gClass2 = method_8(gClass.String_2);
				if (gClass2 != null)
				{
					for (int i = 0; i < Math.Min(100, gClass.List_1.Count); i++)
					{
						GClass41 gClass3 = new GClass41();
						GClass55 gClass4 = gClass.List_1[i];
						gClass3.double_1 = (double)gClass4.Decimal_0;
						gClass3.double_0 = (double)gClass4.Decimal_1;
						gClass2.gclass21_0.list_0.Add(gClass3);
					}
					for (int j = 0; j < Math.Min(100, gClass.List_0.Count); j++)
					{
						GClass41 gClass5 = new GClass41();
						GClass55 gClass6 = gClass.List_0[j];
						gClass5.double_1 = (double)gClass6.Decimal_0;
						gClass5.double_0 = (double)gClass6.Decimal_1;
						gClass2.gclass21_0.list_1.Add(gClass5);
					}
					gClass2.double_5 = gClass2.gclass21_0.list_1[0].double_0;
					gClass2.double_7 = gClass2.gclass21_0.list_1[0].double_1;
					gClass2.double_4 = gClass2.gclass21_0.list_0[0].double_0;
					gClass2.double_6 = gClass2.gclass21_0.list_0[0].double_1;
					gClass2.dateTime_0 = DateTime.Now;
					gClass2.dateTime_1 = DateTime.Now;
					gdelegate2_0?.Invoke(this, gClass2);
				}
			}
			else
			{
				if (!(jsonArray[0].ToString() == Class439.smethod_0(-435372102)))
				{
					return;
				}
				GClass72 gClass7 = Newtonsoft.Json.JsonConvert.DeserializeObject<GClass72>(jsonArray[1].ToString());
				GClass47 gClass8 = method_8(gClass7.String_2);
				if (gClass8 == null)
				{
					return;
				}
				double double_ = gClass8.double_4;
				double double_2 = gClass8.double_5;
				double double_3 = gClass8.double_7;
				double double_4 = gClass8.double_6;
				if (gClass7.List_1.Count > 0)
				{
					for (int k = 0; k < gClass7.List_1.Count; k++)
					{
						new GClass41();
						GClass56 gClass9 = gClass7.List_1[k];
						gClass8.gclass21_0.method_4(0, string.Empty, (double)gClass9.Decimal_0, (double)gClass9.Decimal_1, method_4(gClass9.Int32_0), bool_0: false);
					}
					gClass8.gclass21_0.method_1(out gClass8.double_4, out gClass8.double_6);
				}
				if (gClass7.List_0.Count > 0)
				{
					for (int l = 0; l < gClass7.List_0.Count; l++)
					{
						new GClass41();
						GClass56 gClass10 = gClass7.List_0[l];
						gClass8.gclass21_0.method_4(1, string.Empty, (double)gClass10.Decimal_0, (double)gClass10.Decimal_1, method_4(gClass10.Int32_0), bool_0: false);
					}
					gClass8.gclass21_0.method_2(out gClass8.double_5, out gClass8.double_7);
				}
				if (gClass8.double_5 < gClass8.double_4)
				{
					imethod_25(Class439.smethod_0(-435374097) + (gClass8.double_5 - gClass8.double_4) + Class439.smethod_0(-435374090) + gClass8.Name + Class439.smethod_0(-435374118));
					webSocket_0.Close();
				}
				if (Math.Abs(gClass8.double_4 - double_) > 1E-06 || Math.Abs(gClass8.double_5 - double_2) > 1E-06 || Math.Abs(gClass8.double_7 - double_3) > 1E-06 || Math.Abs(gClass8.double_6 - double_4) > 1E-06)
				{
					gClass8.dateTime_0 = DateTime.Now;
					gClass8.dateTime_1 = DateTime.Now;
					gdelegate2_0?.Invoke(this, gClass8);
				}
			}
		}
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435374697) + ex.StackTrace);
			imethod_25(Class439.smethod_0(-435372112) + e.Message);
			try
			{
				if (webSocket_0 != null)
				{
					webSocket_0.Close();
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void method_6(object sender, EventArgs e)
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

	private void method_7(object sender, ErrorEventArgs e)
	{
		foreach (GClass47 item in imethod_14())
		{
			item.gclass21_0.list_0.Clear();
			item.gclass21_0.list_1.Clear();
		}
		imethod_25(Class439.smethod_0(-435374729) + e.Exception.Message);
	}

	public async Task imethod_26()
	{
		imethod_13(ConnectionStatus.CONNECTING);
		webSocket_0 = new WebSocket(imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
		webSocket_0.Opened += method_3;
		webSocket_0.Error += method_7;
		webSocket_0.Closed += method_6;
		webSocket_0.MessageReceived += method_5;
		try
		{
			webSocket_0.Open();
		}
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435375610) + ex.Message);
			imethod_13(ConnectionStatus.BROKEN);
			if (gdelegate5_0 != null)
			{
				gdelegate5_0(this, imethod_12());
			}
			timer_0.Enabled = true;
		}
	}

	public async Task imethod_27()
	{
		imethod_13(ConnectionStatus.DISCONNECTED);
		if (webSocket_0 != null)
		{
			webSocket_0.Close();
		}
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
			string message = new GClass40(151, Class439.smethod_0(-435372129), string_5, bool_1: true).method_1();
			webSocket_0.Send(message);
		}
	}

	public void imethod_29(string string_5)
	{
		GClass47 gClass = method_8(string_5);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string message = new GClass40(151, Class439.smethod_0(-435372129), string_5, bool_1: false).method_1();
			webSocket_0.Send(message);
		}
	}
}
