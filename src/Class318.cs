using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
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

internal sealed class Class318 : GInterface1
{
	private sealed class Class319
	{
		public double double_0;

		internal bool method_0(GClass41 gclass41_0)
		{
			return Math.Abs(gclass41_0.double_0 - double_0) < 1E-08;
		}

		internal bool method_1(GClass41 gclass41_0)
		{
			return Math.Abs(gclass41_0.double_0 - double_0) < 1E-08;
		}
	}

	private sealed class Class320
	{
		public string string_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.string_6 == string_0;
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.string_7 == string_0;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct56 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class318 class318_0;

		private void MoveNext()
		{
			Class318 @class = class318_0;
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
	private struct Struct57 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class318 class318_0;

		private void MoveNext()
		{
			Class318 @class = class318_0;
			try
			{
				@class.method_11();
				@class.list_1.Clear();
				@class.imethod_13(ConnectionStatus.CONNECTING);
				@class.webSocket_0 = new WebSocket(@class.imethod_0() + Class439.smethod_0(-435384307) + @class.string_5 + Class439.smethod_0(-435384289) + @class.method_2() + Class439.smethod_0(-435383326), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
				@class.webSocket_0.NoDelay = true;
				@class.webSocket_0.Opened += @class.method_4;
				@class.webSocket_0.Error += @class.method_9;
				@class.webSocket_0.Closed += @class.method_8;
				@class.webSocket_0.MessageReceived += @class.method_7;
				try
				{
					ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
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

	private List<string> list_1 = new List<string>();

	private bool bool_0;

	private string string_5 = string.Empty;

	private int int_1 = 50000;

	private int int_2;

	private ulong ulong_0;

	private DateTime dateTime_0 = new DateTime(1970, 1, 1);

	private DateTime dateTime_1 = DateTime.Now;

	public Class318(SessionQualifier sessionQualifier_1, string string_6, string string_7)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_6);
		imethod_5(string_7);
	}

	public Class318()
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
	public void imethod_1(string string_6)
	{
		string_0 = string_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_2()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_3(string string_6)
	{
		string_1 = string_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_4()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_5(string string_6)
	{
		string_2 = string_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_6()
	{
		return string_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_7(string string_6)
	{
		string_3 = string_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_8()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_9(int int_3)
	{
		int_0 = int_3;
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

	public void method_1(string string_6)
	{
		string_4 = string_6;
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
	public void imethod_17(List<string> list_2)
	{
		list_0 = list_2;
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

	public string method_2()
	{
		ulong_0 = (ulong)(DateTime.UtcNow - dateTime_0).TotalMilliseconds;
		return ulong_0.ToString();
	}

	public void method_3(string string_6)
	{
	}

	public void imethod_24()
	{
		imethod_13(ConnectionStatus.DISCONNECTED);
		timer_0 = new System.Timers.Timer(5000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
	}

	public void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		imethod_26();
	}

	public void imethod_25(string string_6)
	{
		try
		{
			string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
			imethod_16().Insert(0, text + Class439.smethod_0(-435406247) + string_6);
		}
		catch (Exception)
		{
		}
	}

	private void method_4(object sender, EventArgs e)
	{
		imethod_25(Class439.smethod_0(-435405097));
		dateTime_1 = DateTime.Now;
		timer_0.Enabled = false;
		imethod_13(ConnectionStatus.CONNECTED);
		if (gdelegate5_0 != null)
		{
			gdelegate5_0(this, imethod_12());
		}
		bool_0 = false;
		for (int i = 0; i < imethod_14().Count; i++)
		{
			GClass47 gClass = imethod_14()[i];
			imethod_28(gClass.Name);
		}
		bool_0 = true;
		for (int j = 0; j < list_1.Count; j++)
		{
			method_5(list_1[j]);
		}
	}

	private void method_5(string string_6)
	{
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_6);
		try
		{
			Class320 @class = new Class320();
			if (jsonObject[Class439.smethod_0(-435405616)].ToString() != Class439.smethod_0(-435405649))
			{
				return;
			}
			string text = jsonObject[Class439.smethod_0(-435383302)].ToString();
			@class.string_0 = jsonObject[Class439.smethod_0(-435372198)].ToString();
			GClass47 gClass = (@class.string_0.Contains(Class439.smethod_0(-435383308)) ? imethod_14().FirstOrDefault(@class.method_0) : imethod_14().FirstOrDefault(@class.method_1));
			if (gClass == null)
			{
				return;
			}
			double double_ = gClass.double_4;
			double double_2 = gClass.double_5;
			double double_3 = gClass.double_7;
			double double_4 = gClass.double_6;
			if (text == Class439.smethod_0(-435383344))
			{
				Class319 class2 = new Class319();
				JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435406093)];
				if (long.Parse(jsonObject2[Class439.smethod_0(-435373009)].ToString()) <= gClass.gclass21_0.long_0)
				{
					return;
				}
				string[] array = jsonObject2[Class439.smethod_0(-435379086)].ToString().Split(',');
				class2.double_0 = double.Parse(array[0]);
				string text2 = array[1];
				double num = double.Parse(array[2]);
				if (text2 == Class439.smethod_0(-435410593))
				{
					GClass41 gClass2 = gClass.gclass21_0.list_1.FirstOrDefault(class2.method_0);
					if (gClass2 != null)
					{
						if (num < 1E-08)
						{
							gClass.gclass21_0.list_1.Remove(gClass2);
						}
						else
						{
							gClass2.double_1 = num;
						}
					}
					else
					{
						if (num < 1E-08)
						{
							return;
						}
						gClass2 = new GClass41();
						gClass2.double_1 = num;
						gClass2.double_0 = class2.double_0;
						int num2 = 0;
						for (num2 = 0; num2 < gClass.gclass21_0.list_1.Count && !(gClass.gclass21_0.list_1[num2].double_0 > class2.double_0); num2++)
						{
						}
						gClass.gclass21_0.list_1.Insert(num2, gClass2);
					}
					gClass.gclass21_0.method_2(out gClass.double_5, out gClass.double_7);
				}
				if (text2 == Class439.smethod_0(-435410623))
				{
					GClass41 gClass3 = gClass.gclass21_0.list_0.FirstOrDefault(class2.method_1);
					if (gClass3 != null)
					{
						if (num < 1E-08)
						{
							gClass.gclass21_0.list_0.Remove(gClass3);
						}
						else
						{
							gClass3.double_1 = num;
						}
					}
					else
					{
						if (num < 1E-08)
						{
							return;
						}
						gClass3 = new GClass41();
						gClass3.double_1 = num;
						gClass3.double_0 = class2.double_0;
						int num3 = 0;
						for (num3 = 0; num3 < gClass.gclass21_0.list_0.Count && !(gClass.gclass21_0.list_0[num3].double_0 < class2.double_0); num3++)
						{
						}
						gClass.gclass21_0.list_0.Insert(num3, gClass3);
					}
					gClass.gclass21_0.method_1(out gClass.double_4, out gClass.double_6);
				}
			}
			if (text == Class439.smethod_0(-435383379))
			{
				JsonObject jsonObject3 = (JsonObject)jsonObject[Class439.smethod_0(-435406093)];
				if (jsonObject3 == null)
				{
					return;
				}
				double.Parse(jsonObject3[Class439.smethod_0(-435410972)].ToString());
				double.Parse(jsonObject3[Class439.smethod_0(-435410960)].ToString());
			}
			if (Math.Abs(gClass.double_4 - double_) > 1E-06 || Math.Abs(gClass.double_5 - double_2) > 1E-06 || Math.Abs(gClass.double_7 - double_3) > 1E-06 || Math.Abs(gClass.double_6 - double_4) > 1E-06)
			{
				gClass.dateTime_0 = DateTime.Now;
				gClass.dateTime_1 = DateTime.Now;
				gdelegate2_0?.Invoke(this, gClass);
			}
		}
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435383367) + ex.StackTrace);
			imethod_25(Class439.smethod_0(-435383407) + ex.Message);
			imethod_25(Class439.smethod_0(-435372112) + string_6);
		}
	}

	private void method_6()
	{
		string message = Class439.smethod_0(-435383473) + method_2() + Class439.smethod_0(-435383458);
		webSocket_0.Send(message);
	}

	private void method_7(object sender, MessageReceivedEventArgs e)
	{
		if ((DateTime.Now - dateTime_1).TotalMilliseconds >= (double)int_1)
		{
			method_6();
			dateTime_1 = DateTime.Now;
		}
		if (bool_0)
		{
			method_5(e.Message);
		}
		else
		{
			list_1.Add(e.Message);
		}
	}

	private void method_8(object sender, EventArgs e)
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

	private void method_9(object sender, ErrorEventArgs e)
	{
		foreach (GClass47 item in imethod_14())
		{
			item.gclass21_0.list_0.Clear();
			item.gclass21_0.list_1.Clear();
		}
		string text = Class439.smethod_0(-435374729) + e.Exception.Message;
		if (e.Exception.InnerException != null)
		{
			text += e.Exception.InnerException.Message;
		}
		imethod_25(text);
	}

	public async Task imethod_26()
	{
		method_11();
		list_1.Clear();
		imethod_13(ConnectionStatus.CONNECTING);
		webSocket_0 = new WebSocket(imethod_0() + Class439.smethod_0(-435384307) + string_5 + Class439.smethod_0(-435384289) + method_2() + Class439.smethod_0(-435383326), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
		webSocket_0.NoDelay = true;
		webSocket_0.Opened += method_4;
		webSocket_0.Error += method_9;
		webSocket_0.Closed += method_8;
		webSocket_0.MessageReceived += method_7;
		try
		{
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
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

	public GClass47 method_10(string string_6)
	{
		try
		{
			foreach (GClass47 item in imethod_14())
			{
				if (item.Name == string_6)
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

	private void method_11()
	{
		imethod_25(Class439.smethod_0(-435383514));
		string text = Class439.smethod_0(-435412042);
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(Class439.smethod_0(-435383546), string.Empty, null, text, string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var _, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435406093)];
			if (jsonObject == null)
			{
				imethod_25(Class439.smethod_0(-435383604));
				return;
			}
			JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435383593)];
			if (jsonArray == null)
			{
				imethod_25(Class439.smethod_0(-435383623));
				return;
			}
			JsonObject jsonObject2 = (JsonObject)jsonArray[0];
			int_1 = int.Parse(jsonObject2[Class439.smethod_0(-435383653)].ToString());
			imethod_1(jsonObject2[Class439.smethod_0(-435383698)].ToString());
			int_2 = int.Parse(jsonObject2[Class439.smethod_0(-435383687)].ToString());
			string_5 = jsonObject[Class439.smethod_0(-435390901)].ToString();
			imethod_25(string.Format(Class439.smethod_0(-435383729), imethod_0(), int_1, int_2, string_5));
		}
		else
		{
			imethod_25(Class439.smethod_0(-435383756));
		}
	}

	public void method_12(GClass47 gclass47_0)
	{
		imethod_25(Class439.smethod_0(-435376228) + gclass47_0.Name + Class439.smethod_0(-435376258));
		gclass47_0.gclass21_0.list_0.Clear();
		gclass47_0.gclass21_0.list_1.Clear();
		string text = Class439.smethod_0(-435411631);
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(Class439.smethod_0(-435382807) + gclass47_0.Name, string.Empty, null, text, string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var _, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
			if (jsonObject[Class439.smethod_0(-435416370)] != null)
			{
				imethod_25(Class439.smethod_0(-435376426) + gclass47_0.Name + Class439.smethod_0(-435376502) + jsonObject[Class439.smethod_0(-435416370)].ToString());
				return;
			}
			JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435406093)];
			JsonArray jsonArray = (JsonArray)jsonObject2[Class439.smethod_0(-435411765)];
			JsonArray jsonArray2 = (JsonArray)jsonObject2[Class439.smethod_0(-435411770)];
			gclass47_0.gclass21_0.long_0 = long.Parse(jsonObject2[Class439.smethod_0(-435373009)].ToString());
			for (int i = 0; i < jsonArray2.Count; i++)
			{
				GClass41 gClass = new GClass41();
				JsonArray jsonArray3 = (JsonArray)jsonArray2[i];
				gClass.double_0 = double.Parse(jsonArray3[0].ToString());
				gClass.double_1 = double.Parse(jsonArray3[1].ToString());
				gclass47_0.gclass21_0.list_0.Add(gClass);
			}
			gclass47_0.gclass21_0.method_1(out gclass47_0.double_4, out gclass47_0.double_6);
			for (int j = 0; j < jsonArray.Count; j++)
			{
				GClass41 gClass2 = new GClass41();
				JsonArray jsonArray4 = (JsonArray)jsonArray[j];
				gClass2.double_0 = double.Parse(jsonArray4[0].ToString());
				gClass2.double_1 = double.Parse(jsonArray4[1].ToString());
				gclass47_0.gclass21_0.list_1.Add(gClass2);
			}
			gclass47_0.gclass21_0.method_2(out gclass47_0.double_5, out gclass47_0.double_7);
		}
		else
		{
			imethod_25(Class439.smethod_0(-435376426) + gclass47_0.Name + Class439.smethod_0(-435376502) + string_);
		}
	}

	public void imethod_28(string string_6)
	{
		GClass47 gClass = method_10(string_6);
		if (gClass != null)
		{
			gClass.int_6 = 0;
			gClass.string_6 = Class439.smethod_0(-435382867) + gClass.Name;
			string message = Class439.smethod_0(-435379351) + gClass.UnicId + Class439.smethod_0(-435382897) + gClass.string_6 + Class439.smethod_0(-435382943);
			imethod_25(Class439.smethod_0(-435378575) + gClass.Name + Class439.smethod_0(-435376258));
			webSocket_0.Send(message);
			method_12(gClass);
			_ = gClass.UnicId;
		}
	}

	public void imethod_29(string string_6)
	{
		GClass47 gClass = method_10(string_6);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string message = Class439.smethod_0(-435379351) + gClass.UnicId + Class439.smethod_0(-435382961) + gClass.Name + Class439.smethod_0(-435382943);
			imethod_25(Class439.smethod_0(-435378575) + gClass.Name + Class439.smethod_0(-435376258));
			webSocket_0.Send(message);
			_ = gClass.UnicId;
		}
	}
}
