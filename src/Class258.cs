using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;
using SuperSocket.ClientEngine;
using WebSocket4Net;

internal sealed class Class258 : GInterface1
{
	private sealed class Class259
	{
		public string string_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_0;
		}
	}

	private sealed class Class260
	{
		public JsonObject jsonObject_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return jsonObject_0[Class439.smethod_0(-435397549)].ToString() == gclass47_0.Name;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct43 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class258 class258_0;

		private void MoveNext()
		{
			Class258 @class = class258_0;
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
	private struct Struct44 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class258 class258_0;

		private void MoveNext()
		{
			int num = int_0;
			Class258 @class = class258_0;
			try
			{
				@class.imethod_13(ConnectionStatus.CONNECTING);
				if (@class.sessionQualifier_0 == SessionQualifier.QUOTE)
				{
					StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435380161));
					List<GClass47>.Enumerator enumerator = @class.imethod_14().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							GClass47 current = enumerator.Current;
							@class.imethod_28(current.Name);
							stringBuilder.Append(current.Name + Class439.smethod_0(-435414108));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator).Dispose();
						}
					}
					stringBuilder.Length--;
					string text = stringBuilder.ToString();
					@class.imethod_13(ConnectionStatus.CONNECTING);
					string uri = @class.imethod_0() + text;
					@class.webSocket_0 = new WebSocket(uri, string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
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

	public Class258(SessionQualifier sessionQualifier_1, string string_5, string string_6)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_5);
		imethod_5(string_6);
	}

	public Class258()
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
		timer_0 = new System.Timers.Timer(10000.0);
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
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		try
		{
			imethod_16().Insert(0, text + Class439.smethod_0(-435406247) + string_5);
		}
		catch (Exception)
		{
		}
	}

	private void method_2()
	{
		imethod_1(Class439.smethod_0(-435380215));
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
	}

	private void method_4(object sender, MessageReceivedEventArgs e)
	{
		try
		{
			Class260 @class = new Class260();
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(e.Message);
			@class.jsonObject_0 = jsonObject[Class439.smethod_0(-435379218)] as JsonObject;
			if (@class.jsonObject_0 == null)
			{
				return;
			}
			GClass47 gClass = imethod_14().FirstOrDefault(@class.method_0);
			if (gClass != null && gClass.gclass21_0.list_0.Count != 0 && gClass.gclass21_0.list_1.Count != 0)
			{
				JsonObject jsonObject2 = (JsonObject)@class.jsonObject_0[Class439.smethod_0(-435395375)];
				JsonObject jsonObject3 = (JsonObject)@class.jsonObject_0[Class439.smethod_0(-435395365)];
				double double_ = gClass.double_4;
				double double_2 = gClass.double_5;
				double double_3 = gClass.double_7;
				double double_4 = gClass.double_6;
				JsonArray namesArray = jsonObject3.GetNamesArray();
				for (int i = 0; i < namesArray.Length; i++)
				{
					JsonNumber jsonNumber = (JsonNumber)jsonObject3[namesArray[i].ToString()];
					GClass41 gclass41_ = new GClass41(double.Parse(namesArray[i].ToString()), double.Parse(jsonNumber.ToString()), i.ToString());
					gClass.gclass21_0.method_6(gclass41_, 1, gClass.double_1);
				}
				JsonArray namesArray2 = jsonObject2.GetNamesArray();
				for (int j = 0; j < namesArray2.Length; j++)
				{
					JsonNumber jsonNumber2 = (JsonNumber)jsonObject2[namesArray2[j].ToString()];
					GClass41 gclass41_2 = new GClass41(double.Parse(namesArray2[j].ToString()), double.Parse(jsonNumber2.ToString()), j.ToString());
					gClass.gclass21_0.method_6(gclass41_2, 0, gClass.double_1);
				}
				if (gClass.gclass21_0.list_1.Count > 0 && gClass.gclass21_0.list_0.Count > 0)
				{
					gClass.double_5 = gClass.gclass21_0.list_1[0].double_0;
					gClass.double_7 = gClass.gclass21_0.list_1[0].double_1;
					gClass.double_4 = gClass.gclass21_0.list_0[0].double_0;
					gClass.double_6 = gClass.gclass21_0.list_0[0].double_1;
					gClass.dateTime_0 = DateTime.Now;
					gClass.dateTime_1 = DateTime.Now;
				}
				else
				{
					imethod_25(Class439.smethod_0(-435375078) + gClass.Name);
				}
				if (gClass.double_5 < gClass.double_4 && webSocket_0.State != WebSocketState.Closed && webSocket_0.State != WebSocketState.Closing)
				{
					imethod_25(Class439.smethod_0(-435374097) + (gClass.double_5 - gClass.double_4) + Class439.smethod_0(-435374090) + gClass.Name + Class439.smethod_0(-435374118));
					webSocket_0.Close();
				}
				if (Math.Abs(gClass.double_4 - double_) > 1E-06 || Math.Abs(gClass.double_5 - double_2) > 1E-06 || Math.Abs(gClass.double_7 - double_3) > 1E-06 || Math.Abs(gClass.double_6 - double_4) > 1E-06)
				{
					gClass.dateTime_0 = DateTime.Now;
					gClass.dateTime_1 = DateTime.Now;
					gdelegate2_0?.Invoke(this, gClass);
				}
			}
		}
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435374697) + ex.StackTrace);
		}
	}

	private void method_5(object sender, EventArgs e)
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

	private void method_6(object sender, ErrorEventArgs e)
	{
		imethod_25(Class439.smethod_0(-435374729) + e.Exception.Message);
	}

	public async Task imethod_26()
	{
		imethod_13(ConnectionStatus.CONNECTING);
		if (sessionQualifier_0 != 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435380161));
		foreach (GClass47 item in imethod_14())
		{
			imethod_28(item.Name);
			stringBuilder.Append(item.Name + Class439.smethod_0(-435414108));
		}
		stringBuilder.Length--;
		string text = stringBuilder.ToString();
		imethod_13(ConnectionStatus.CONNECTING);
		string uri = imethod_0() + text;
		webSocket_0 = new WebSocket(uri, string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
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

	public void imethod_28(string string_5)
	{
		Class259 @class = new Class259();
		@class.string_0 = string_5;
		string text = Class439.smethod_0(-435411631);
		GClass47 gClass = imethod_14().FirstOrDefault(@class.method_0);
		if (gClass == null)
		{
			return;
		}
		gClass.gclass21_0.list_0.Clear();
		gClass.gclass21_0.list_1.Clear();
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(Class439.smethod_0(-435379201) + gClass.Name, string.Empty, null, text, string.Empty, Class439.smethod_0(-435412986), out var string_6, out var httpStatusCode_, out var _, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)((JsonObject)JsonConvert.Import(string_6))[Class439.smethod_0(-435374448)];
			JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435395365)];
			JsonArray namesArray = jsonObject2.GetNamesArray();
			for (int i = 0; i < namesArray.Length; i++)
			{
				JsonNumber jsonNumber = (JsonNumber)jsonObject2[namesArray[i].ToString()];
				GClass41 item = new GClass41(double.Parse(namesArray[i].ToString()), double.Parse(jsonNumber.ToString()), i.ToString());
				gClass.gclass21_0.list_1.Add(item);
			}
			JsonObject jsonObject3 = (JsonObject)jsonObject[Class439.smethod_0(-435395375)];
			JsonArray namesArray2 = jsonObject3.GetNamesArray();
			for (int j = 0; j < namesArray2.Length; j++)
			{
				JsonNumber jsonNumber2 = (JsonNumber)jsonObject3[namesArray2[j].ToString()];
				GClass41 item2 = new GClass41(double.Parse(namesArray2[j].ToString()), double.Parse(jsonNumber2.ToString()), j.ToString());
				gClass.gclass21_0.list_0.Add(item2);
			}
			gClass.double_5 = gClass.gclass21_0.list_1[0].double_0;
			gClass.double_7 = gClass.gclass21_0.list_1[0].double_1;
			gClass.double_4 = gClass.gclass21_0.list_0[0].double_0;
			gClass.double_6 = gClass.gclass21_0.list_0[0].double_1;
			gClass.dateTime_0 = DateTime.Now;
			gClass.dateTime_1 = DateTime.Now;
			gdelegate2_0?.Invoke(this, gClass);
		}
		else
		{
			imethod_25(Class439.smethod_0(-435375014) + gClass.Name);
		}
	}

	public void imethod_29(string string_5)
	{
	}
}
