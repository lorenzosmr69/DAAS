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
using SuperSocket.ClientEngine;
using WebSocket4Net;

internal sealed class Class402 : GInterface1
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct77 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class402 class402_0;

		private void MoveNext()
		{
			Class402 @class = class402_0;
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
	private struct Struct78 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class402 class402_0;

		private void MoveNext()
		{
			Class402 @class = class402_0;
			try
			{
				@class.imethod_13(ConnectionStatus.CONNECTING);
				@class.webSocket_0 = new WebSocket(@class.imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
				@class.webSocket_0.Opened += @class.method_3;
				@class.webSocket_0.Error += @class.method_6;
				@class.webSocket_0.Closed += @class.method_5;
				@class.webSocket_0.MessageReceived += @class.method_4;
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

	private int int_1 = 1;

	public Class402(SessionQualifier sessionQualifier_1, string string_5, string string_6, string string_7)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_5);
		imethod_5(string_6);
		imethod_7(string_7);
	}

	public Class402()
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
	public void imethod_9(int int_2)
	{
		int_0 = int_2;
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
		imethod_1(Class439.smethod_0(-435372419));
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
		string text = ((ulong)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds).ToString();
		string text2 = method_8(text);
		string text3 = Class439.smethod_0(-435372453) + imethod_2() + Class439.smethod_0(-435372484) + text2 + Class439.smethod_0(-435372537) + text + Class439.smethod_0(-435379735);
		text3 = text3.Replace('(', '{').Replace(')', '}');
		webSocket_0.Send(text3);
	}

	private void method_4(object sender, MessageReceivedEventArgs e)
	{
		try
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(e.Message);
			string text = jsonObject[Class439.smethod_0(-435397608)].ToString();
			if (text == Class439.smethod_0(-435379728))
			{
				return;
			}
			if (text == Class439.smethod_0(-435379776))
			{
				imethod_25(string.Format(Class439.smethod_0(-435379776)));
				return;
			}
			if (text == Class439.smethod_0(-435379753))
			{
				webSocket_0.Send(Class439.smethod_0(-435379806));
				return;
			}
			if (text == Class439.smethod_0(-435379786))
			{
				if (jsonObject[Class439.smethod_0(-435412143)].ToString() == Class439.smethod_0(-435409468))
				{
					imethod_25(string.Format(Class439.smethod_0(-435379827), jsonObject[Class439.smethod_0(-435406093)].ToString()));
				}
				else
				{
					imethod_25(string.Format(Class439.smethod_0(-435379860)));
					foreach (GClass47 item in imethod_14())
					{
						imethod_28(item.Name);
					}
				}
			}
			if (text == Class439.smethod_0(-435379854))
			{
				string text2 = jsonObject[Class439.smethod_0(-435409625)].ToString();
				JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435406093)];
				for (int i = 0; i < imethod_14().Count; i++)
				{
					GClass47 gClass = imethod_14()[i];
					if (!(gClass.string_6 == text2))
					{
						continue;
					}
					double double_ = gClass.double_4;
					double double_2 = gClass.double_5;
					double double_3 = gClass.double_7;
					double double_4 = gClass.double_6;
					JsonArray jsonArray = jsonObject2[Class439.smethod_0(-435411770)] as JsonArray;
					JsonArray jsonArray2 = jsonObject2[Class439.smethod_0(-435411765)] as JsonArray;
					gClass.gclass21_0.list_0.Clear();
					gClass.gclass21_0.list_1.Clear();
					for (int j = 0; j < jsonArray.Length; j++)
					{
						JsonArray jsonArray3 = (JsonArray)jsonArray[j];
						GClass41 gClass2 = new GClass41(double.Parse(jsonArray3[0].ToString()), double.Parse(jsonArray3[1].ToString()), j.ToString());
						gClass.gclass21_0.list_0.Add(gClass2);
						if (j == 0)
						{
							gClass.double_4 = gClass2.double_0;
							gClass.double_6 = gClass2.double_1;
						}
					}
					for (int k = 0; k < jsonArray2.Length; k++)
					{
						JsonArray jsonArray4 = (JsonArray)jsonArray2[k];
						GClass41 gClass3 = new GClass41(double.Parse(jsonArray4[0].ToString()), double.Parse(jsonArray4[1].ToString()), k.ToString());
						gClass.gclass21_0.list_1.Add(gClass3);
						if (k == 0)
						{
							gClass.double_5 = gClass3.double_0;
							gClass.double_7 = gClass3.double_1;
						}
					}
					if (Math.Abs(gClass.double_4 - double_) > 1E-06 || Math.Abs(gClass.double_5 - double_2) > 1E-06 || Math.Abs(gClass.double_7 - double_3) > 1E-06 || Math.Abs(gClass.double_6 - double_4) > 1E-06)
					{
						gClass.dateTime_0 = DateTime.Now;
						gClass.dateTime_1 = DateTime.Now;
						gdelegate2_0?.Invoke(this, gClass);
					}
					gClass.long_0 = long.Parse(jsonObject2[Class439.smethod_0(-435409928)].ToString());
				}
			}
			if (!(text == Class439.smethod_0(-435379879)))
			{
				return;
			}
			JsonObject jsonObject3 = (JsonObject)jsonObject[Class439.smethod_0(-435406093)];
			string text3 = jsonObject3[Class439.smethod_0(-435397549)].ToString().Replace(':', '/');
			int num = 0;
			GClass47 gClass4;
			long num2;
			while (true)
			{
				if (num >= imethod_14().Count)
				{
					return;
				}
				gClass4 = imethod_14()[num];
				if (text3 == gClass4.Name)
				{
					double double_5 = gClass4.double_4;
					double double_6 = gClass4.double_5;
					double double_7 = gClass4.double_7;
					double double_8 = gClass4.double_6;
					num2 = long.Parse(jsonObject3[Class439.smethod_0(-435409928)].ToString());
					if (num2 > gClass4.long_0 + 1L)
					{
						break;
					}
					gClass4.long_0 = num2;
					JsonArray jsonArray5 = jsonObject3[Class439.smethod_0(-435411770)] as JsonArray;
					JsonArray jsonArray6 = jsonObject3[Class439.smethod_0(-435411765)] as JsonArray;
					for (int l = 0; l < jsonArray5.Length; l++)
					{
						JsonArray jsonArray7 = (JsonArray)jsonArray5[l];
						GClass41 gclass41_ = new GClass41(double.Parse(jsonArray7[0].ToString()), double.Parse(jsonArray7[1].ToString()), l.ToString());
						gClass4.gclass21_0.method_6(gclass41_, 0, gClass4.double_1);
					}
					for (int m = 0; m < jsonArray6.Length; m++)
					{
						JsonArray jsonArray8 = (JsonArray)jsonArray6[m];
						GClass41 gclass41_2 = new GClass41(double.Parse(jsonArray8[0].ToString()), double.Parse(jsonArray8[1].ToString()), m.ToString());
						gClass4.gclass21_0.method_6(gclass41_2, 1, gClass4.double_1);
					}
					if (gClass4.gclass21_0.list_1.Count > 0 && gClass4.gclass21_0.list_0.Count > 0)
					{
						gClass4.double_5 = gClass4.gclass21_0.list_1[0].double_0;
						gClass4.double_7 = gClass4.gclass21_0.list_1[0].double_1;
						gClass4.double_4 = gClass4.gclass21_0.list_0[0].double_0;
						gClass4.double_6 = gClass4.gclass21_0.list_0[0].double_1;
						gClass4.dateTime_0 = DateTime.Now;
						gClass4.dateTime_1 = DateTime.Now;
					}
					if (Math.Abs(gClass4.double_4 - double_5) > 1E-06 || Math.Abs(gClass4.double_5 - double_6) > 1E-06 || Math.Abs(gClass4.double_7 - double_7) > 1E-06 || Math.Abs(gClass4.double_6 - double_8) > 1E-06)
					{
						gClass4.dateTime_0 = DateTime.Now;
						gClass4.dateTime_1 = DateTime.Now;
						gdelegate2_0?.Invoke(this, gClass4);
					}
				}
				num++;
			}
			imethod_25(string.Format(Class439.smethod_0(-435379927), gClass4.long_0 + 1L, num2));
			if (webSocket_0 != null)
			{
				webSocket_0.Close();
			}
		}
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435373063) + e.Message);
			imethod_25(Class439.smethod_0(-435373090) + ex.StackTrace);
		}
	}

	private void method_5(object sender, EventArgs e)
	{
		foreach (GClass47 item in imethod_14())
		{
			item.string_6 = string.Empty;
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

	private void method_6(object sender, ErrorEventArgs e)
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
		webSocket_0.Error += method_6;
		webSocket_0.Closed += method_5;
		webSocket_0.MessageReceived += method_4;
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

	public GClass47 method_7(string string_5)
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

	private string method_8(string string_5)
	{
		return GClass43.smethod_9(string.Format(Class439.smethod_0(-435391225), string_5, imethod_6(), imethod_2()), imethod_4());
	}

	public void imethod_28(string string_5)
	{
		GClass47 gClass = method_7(string_5);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			gClass.long_0 = 0L;
			string text = ((ulong)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds).ToString();
			gClass.string_6 = text + Class439.smethod_0(-435413699) + gClass.UnicId + Class439.smethod_0(-435379965);
			string text2 = string.Format(Class439.smethod_0(-435379997), GClass43.smethod_17(string_5, '/'), GClass43.smethod_18(string_5, '/'), imethod_8(), gClass.string_6);
			text2 = text2.Replace('(', '{').Replace(')', '}');
			webSocket_0.Send(text2);
		}
	}

	public void imethod_29(string string_5)
	{
		GClass47 gClass = method_7(string_5);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string text = Class439.smethod_0(-435380078) + GClass43.smethod_17(string_5, '/') + Class439.smethod_0(-435380134) + GClass43.smethod_18(string_5, '/') + Class439.smethod_0(-435380144) + gClass.string_6 + Class439.smethod_0(-435380186);
			text = text.Replace('(', '{').Replace(')', '}');
			webSocket_0.Send(text);
		}
	}
}
