using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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

internal sealed class Class108 : GInterface1
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct2 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class108 class108_0;

		private void MoveNext()
		{
			Class108 @class = class108_0;
			try
			{
				@class.list_1.Clear();
				@class.list_2.Clear();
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

	private sealed class Class109
	{
		public string string_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return string_0 == Class439.smethod_0(-435376966) + gclass47_0.Name.ToLower();
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return string_0 == Class439.smethod_0(-435377013) + gclass47_0.Name.ToLower();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct3 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class108 class108_0;

		private void MoveNext()
		{
			Class108 @class = class108_0;
			try
			{
				@class.imethod_13(ConnectionStatus.DISCONNECTED);
				if (@class.webSocket_0 != null)
				{
					@class.webSocket_0.Close();
				}
				@class.imethod_25(Class439.smethod_0(-435374618));
				File.WriteAllLines(Class439.smethod_0(-435377019), @class.list_1.ToArray());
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

	private List<string> list_2 = new List<string>();

	private bool bool_0;

	public Class108(SessionQualifier sessionQualifier_1, string string_5, string string_6)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_5);
		imethod_5(string_6);
	}

	public Class108()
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
	public void imethod_17(List<string> list_3)
	{
		list_0 = list_3;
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
		imethod_1(Class439.smethod_0(-435377048));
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
		bool_0 = false;
		for (int i = 0; i < imethod_14().Count; i++)
		{
			GClass47 gClass = imethod_14()[i];
			imethod_28(gClass.Name);
		}
		bool_0 = true;
		for (int j = 0; j < list_2.Count; j++)
		{
			method_4(list_2[j]);
		}
	}

	private void method_4(string string_5)
	{
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_5);
		try
		{
			Class109 @class = new Class109();
			string text = jsonObject[Class439.smethod_0(-435377062)].ToString();
			if (text == Class439.smethod_0(-435377066) || text == Class439.smethod_0(-435377094))
			{
				return;
			}
			@class.string_0 = jsonObject[Class439.smethod_0(-435377142)].ToString();
			GClass47 gClass = (@class.string_0.Contains(Class439.smethod_0(-435372719)) ? imethod_14().FirstOrDefault(@class.method_0) : imethod_14().FirstOrDefault(@class.method_1));
			if (gClass == null)
			{
				return;
			}
			double double_ = gClass.double_4;
			double double_2 = gClass.double_5;
			double double_3 = gClass.double_7;
			double double_4 = gClass.double_6;
			JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435377148)];
			if (@class.string_0.Contains(Class439.smethod_0(-435372719)))
			{
				int num = -1;
				if (text.ToString() == Class439.smethod_0(-435377133))
				{
					num = 0;
				}
				if (text.ToString() == Class439.smethod_0(-435376158))
				{
					num = 1;
				}
				if (text.ToString() == Class439.smethod_0(-435376143))
				{
					num = 2;
				}
				double double_5 = 0.0;
				double num2 = 0.0;
				if (num == 0)
				{
					double_5 = double.Parse(jsonObject2[Class439.smethod_0(-435376187)].ToString());
				}
				if (num == 0 || num == 1)
				{
					num2 = double.Parse(jsonObject2[Class439.smethod_0(-435376175)].ToString());
				}
				if (num2 == 0.0)
				{
					num = 2;
				}
				string text2 = jsonObject2[Class439.smethod_0(-435398575)].ToString();
				if (jsonObject2[Class439.smethod_0(-435376222)].ToString() == Class439.smethod_0(-435398498))
				{
					gClass.gclass21_0.method_4(1, text2, num2, double_5, num, bool_0: false);
					gClass.gclass21_0.method_2(out gClass.double_5, out gClass.double_7);
				}
				else if (jsonObject2[Class439.smethod_0(-435376222)].ToString() == Class439.smethod_0(-435398513))
				{
					gClass.gclass21_0.method_4(0, text2, num2, double_5, num, bool_0: false);
					gClass.gclass21_0.method_1(out gClass.double_4, out gClass.double_6);
				}
			}
			if (@class.string_0.Contains(Class439.smethod_0(-435374481)))
			{
				string text3 = jsonObject2[Class439.smethod_0(-435376206)].ToString();
				string text4 = jsonObject2[Class439.smethod_0(-435376244)].ToString();
				GClass41 gClass2 = gClass.gclass21_0.method_3(text3, 0);
				GClass41 gClass3 = gClass.gclass21_0.method_3(text4, 1);
				double double_6 = double.Parse(jsonObject2[Class439.smethod_0(-435376187)].ToString());
				double num3 = double.Parse(jsonObject2[Class439.smethod_0(-435376175)].ToString());
				if (gClass2 != null)
				{
					gClass2.double_1 -= num3;
					if (gClass2.double_1 <= 0.0)
					{
						gClass.gclass21_0.method_4(0, text3, num3, double_6, 2, bool_0: false);
					}
				}
				if (gClass3 != null)
				{
					gClass3.double_1 -= num3;
					if (gClass3.double_1 <= 0.0)
					{
						gClass.gclass21_0.method_4(1, text4, num3, double_6, 2, bool_0: false);
					}
				}
			}
			if (gClass.double_5 < gClass.double_4)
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
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435374697) + ex.StackTrace);
			imethod_25(Class439.smethod_0(-435372112) + string_5);
		}
	}

	private void method_5(object sender, MessageReceivedEventArgs e)
	{
		list_1.Add(e.Message);
		if (bool_0)
		{
			method_4(e.Message);
		}
		else
		{
			list_2.Add(e.Message);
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

	private void method_7(object sender, SuperSocket.ClientEngine.ErrorEventArgs e)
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
		list_1.Clear();
		list_2.Clear();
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
		File.WriteAllLines(Class439.smethod_0(-435377019), list_1.ToArray());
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

	public void method_9(GClass47 gclass47_0)
	{
		imethod_25(Class439.smethod_0(-435376228) + gclass47_0.Name + Class439.smethod_0(-435376258));
		gclass47_0.gclass21_0.list_0.Clear();
		gclass47_0.gclass21_0.list_1.Clear();
		string text = Class439.smethod_0(-435411631);
		if (!gclass47_0.Name.Contains(Class439.smethod_0(-435405027)))
		{
			return;
		}
		string text2 = gclass47_0.Name.Split('-')[0];
		string text3 = gclass47_0.Name.Split('-')[1];
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(Class439.smethod_0(-435376310) + text2 + Class439.smethod_0(-435376360) + text3, string.Empty, null, text, string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var _, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			list_1.Add(string_);
			JsonObject obj = (JsonObject)JsonConvert.Import(string_);
			JsonArray jsonArray = (JsonArray)obj[Class439.smethod_0(-435376390)];
			JsonArray jsonArray2 = (JsonArray)obj[Class439.smethod_0(-435376438)];
			for (int i = 0; i < jsonArray.Count; i++)
			{
				GClass41 gClass = new GClass41();
				JsonObject jsonObject = (JsonObject)jsonArray[i];
				gClass.string_0 = jsonObject[Class439.smethod_0(-435376421)].ToString();
				gClass.double_0 = double.Parse(jsonObject[Class439.smethod_0(-435376187)].ToString());
				gClass.double_1 = double.Parse(jsonObject[Class439.smethod_0(-435376175)].ToString());
				gclass47_0.gclass21_0.list_0.Add(gClass);
			}
			gclass47_0.gclass21_0.method_1(out gclass47_0.double_4, out gclass47_0.double_6);
			for (int j = 0; j < jsonArray2.Count; j++)
			{
				GClass41 gClass2 = new GClass41();
				JsonObject jsonObject2 = (JsonObject)jsonArray2[j];
				gClass2.string_0 = jsonObject2[Class439.smethod_0(-435376421)].ToString();
				gClass2.double_0 = double.Parse(jsonObject2[Class439.smethod_0(-435376187)].ToString());
				gClass2.double_1 = double.Parse(jsonObject2[Class439.smethod_0(-435376175)].ToString());
				gclass47_0.gclass21_0.list_1.Add(gClass2);
			}
			gclass47_0.gclass21_0.method_2(out gclass47_0.double_5, out gclass47_0.double_7);
		}
		else
		{
			imethod_25(Class439.smethod_0(-435376426) + gclass47_0.Name + Class439.smethod_0(-435376502) + string_);
		}
	}

	public void imethod_28(string string_5)
	{
		GClass47 gClass = method_8(string_5);
		if (gClass != null)
		{
			gClass.int_6 = 0;
			string text = Class439.smethod_0(-435376507) + gClass.Name + Class439.smethod_0(-435414084);
			string text2 = Class439.smethod_0(-435376533) + gClass.Name + Class439.smethod_0(-435414084);
			string message = Class439.smethod_0(-435376518) + text + Class439.smethod_0(-435414108) + text2 + Class439.smethod_0(-435376548);
			imethod_25(Class439.smethod_0(-435378575) + gClass.Name + Class439.smethod_0(-435376258));
			webSocket_0.Send(message);
			method_9(gClass);
		}
	}

	public void imethod_29(string string_5)
	{
		GClass47 gClass = method_8(string_5);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string text = Class439.smethod_0(-435376507) + gClass.Name + Class439.smethod_0(-435414084);
			string text2 = Class439.smethod_0(-435376533) + gClass.Name + Class439.smethod_0(-435414084);
			string message = Class439.smethod_0(-435376555) + text + Class439.smethod_0(-435414108) + text2 + Class439.smethod_0(-435376548);
			webSocket_0.Send(message);
		}
	}
}
