using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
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

internal sealed class Class243 : GInterface1
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct37 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class243 class243_0;

		private void MoveNext()
		{
			Class243 @class = class243_0;
			try
			{
				@class.imethod_13(ConnectionStatus.CONNECTING);
				@class.webSocket_0 = new WebSocket(@class.imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
				@class.webSocket_0.Opened += @class.method_4;
				@class.webSocket_0.Error += @class.method_8;
				@class.webSocket_0.Closed += @class.method_7;
				@class.webSocket_0.DataReceived += @class.method_5;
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

	[Serializable]
	private sealed class Class244
	{
		public static readonly Class244 class244_0 = new Class244();

		public static Func<string, bool> func_0;

		public static Func<string, bool> func_1;

		internal bool method_0(string string_0)
		{
			return string_0.Contains(Class439.smethod_0(-435374760));
		}

		internal bool method_1(string string_0)
		{
			return string_0.Contains(Class439.smethod_0(-435374760));
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct38 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class243 class243_0;

		private void MoveNext()
		{
			Class243 @class = class243_0;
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

	private string string_0;

	private string string_1;

	private string string_2;

	private string string_3;

	private int int_0;

	private double double_0;

	public object object_0 = new object();

	private string string_4 = Class439.smethod_0(-435376935);

	public SessionQualifier sessionQualifier_0;

	private ConnectionStatus connectionStatus_0;

	private string string_5;

	private FXSymbolList fxsymbolList_0;

	private List<string> list_0;

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private System.Timers.Timer timer_0;

	private WebSocket webSocket_0;

	public Class243(SessionQualifier sessionQualifier_1, string string_6, string string_7)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_6);
		imethod_5(string_7);
	}

	public Class243()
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
		return string_5;
	}

	public void method_1(string string_6)
	{
		string_5 = string_6;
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

	private void method_2()
	{
		string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435392606);
		if (File.Exists(path))
		{
			string[] source = File.ReadAllLines(path);
			if (source.Any(Class244.class244_0.method_0))
			{
				string_4 = Class439.smethod_0(-435376902) + source.FirstOrDefault(Class244.class244_0.method_1).Split('=')[1];
			}
		}
	}

	public void imethod_24()
	{
		imethod_13(ConnectionStatus.DISCONNECTED);
		timer_0 = new System.Timers.Timer(5000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		method_2();
		method_3();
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

	private void method_3()
	{
		imethod_1(string_4);
	}

	private void method_4(object sender, EventArgs e)
	{
		imethod_25(Class439.smethod_0(-435405097));
		timer_0.Enabled = false;
		imethod_13(ConnectionStatus.CONNECTED);
		if (gdelegate5_0 != null)
		{
			gdelegate5_0(this, imethod_12());
		}
		foreach (GClass47 item in imethod_14())
		{
			item.gclass21_0.list_0.Clear();
			item.gclass21_0.list_1.Clear();
			imethod_28(item.Name);
		}
	}

	public void method_5(object sender, WebSocket4Net.DataReceivedEventArgs e)
	{
		string text = Class306.smethod_1(e.Data);
		if (text.IndexOf(Class439.smethod_0(-435379753)) != -1)
		{
			string message = text.Replace(Class439.smethod_0(-435379753), Class439.smethod_0(-435376671));
			webSocket_0.Send(message);
			return;
		}
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(text);
		if (jsonObject[Class439.smethod_0(-435412156)] != null)
		{
			string text2 = jsonObject[Class439.smethod_0(-435409928)].ToString();
			if (jsonObject[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435409468))
			{
				string text3 = jsonObject[Class439.smethod_0(-435376644)].ToString();
				string text4 = jsonObject[Class439.smethod_0(-435400677)].ToString();
				imethod_25(Class439.smethod_0(-435376689) + text2 + Class439.smethod_0(-435376681) + text3 + Class439.smethod_0(-435376709) + text4);
				return;
			}
			if (jsonObject[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435412143))
			{
				imethod_25(Class439.smethod_0(-435376755) + text2);
				return;
			}
		}
		if (jsonObject[Class439.smethod_0(-435376773)] == null)
		{
			return;
		}
		string text5 = jsonObject[Class439.smethod_0(-435376773)].ToString();
		JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435376784)];
		if (jsonObject2 == null)
		{
			return;
		}
		foreach (GClass47 item in imethod_14())
		{
			if (!text5.Contains(Class439.smethod_0(-435376817) + item.Name))
			{
				continue;
			}
			double double_ = item.double_4;
			double double_2 = item.double_5;
			double double_3 = item.double_7;
			double double_4 = item.double_6;
			JsonArray jsonArray = jsonObject2[Class439.smethod_0(-435411770)] as JsonArray;
			JsonArray jsonArray2 = jsonObject2[Class439.smethod_0(-435411765)] as JsonArray;
			if (jsonArray != null)
			{
				item.gclass21_0.list_0.Clear();
				for (int i = 0; i < Math.Min(jsonArray.Length, imethod_8()); i++)
				{
					JsonArray jsonArray3 = (JsonArray)jsonArray[i];
					GClass41 gClass = new GClass41(((JsonNumber)jsonArray3[0]).ToDouble(), ((JsonNumber)jsonArray3[1]).ToDouble(), i.ToString());
					item.gclass21_0.list_0.Add(gClass);
					if (i == 0)
					{
						item.double_4 = gClass.double_0;
						item.double_6 = gClass.double_1;
					}
				}
			}
			if (jsonArray2 != null)
			{
				item.gclass21_0.list_1.Clear();
				for (int j = 0; j < Math.Min(jsonArray2.Length, imethod_8()); j++)
				{
					JsonArray jsonArray4 = (JsonArray)jsonArray2[j];
					GClass41 gClass2 = new GClass41(((JsonNumber)jsonArray4[0]).ToDouble(), ((JsonNumber)jsonArray4[1]).ToDouble(), j.ToString());
					item.gclass21_0.list_1.Add(gClass2);
					if (j == 0)
					{
						item.double_5 = gClass2.double_0;
						item.double_7 = gClass2.double_1;
					}
				}
			}
			if (Math.Abs(item.double_4 - double_) > 1E-06 || Math.Abs(item.double_5 - double_2) > 1E-06 || Math.Abs(item.double_7 - double_3) > 1E-06 || Math.Abs(item.double_6 - double_4) > 1E-06)
			{
				item.dateTime_0 = DateTime.Now;
				item.dateTime_1 = DateTime.Now;
				gdelegate2_0?.Invoke(this, item);
			}
		}
	}

	private void method_6(object sender, MessageReceivedEventArgs e)
	{
		try
		{
			_ = (JsonArray)JsonConvert.Import(e.Message);
		}
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435373063) + e.Message);
			imethod_25(Class439.smethod_0(-435373090) + ex.StackTrace);
		}
	}

	private void method_7(object sender, EventArgs e)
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

	private void method_8(object sender, SuperSocket.ClientEngine.ErrorEventArgs e)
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
		webSocket_0.Opened += method_4;
		webSocket_0.Error += method_8;
		webSocket_0.Closed += method_7;
		webSocket_0.DataReceived += method_5;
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

	public GClass47 method_9(string string_6)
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

	public void imethod_28(string string_6)
	{
		GClass47 gClass = method_9(string_6);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string text = (gClass.string_6 = Class439.smethod_0(-435376807) + gClass.Name);
			string message = Class439.smethod_0(-435376851) + gClass.Name + Class439.smethod_0(-435376841) + text + Class439.smethod_0(-435420342);
			webSocket_0.Send(message);
		}
	}

	public void imethod_29(string string_6)
	{
		GClass47 gClass = method_9(string_6);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string message = Class439.smethod_0(-435376878) + gClass.Name + Class439.smethod_0(-435376841) + gClass.string_6 + Class439.smethod_0(-435420342);
			webSocket_0.Send(message);
		}
	}
}
