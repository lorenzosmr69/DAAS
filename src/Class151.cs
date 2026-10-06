using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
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

internal sealed class Class151 : GInterface1
{
	private sealed class Class152
	{
		public string string_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_0;
		}
	}

	[Serializable]
	private sealed class Class153
	{
		public static readonly Class153 class153_0 = new Class153();

		public static Func<string, bool> func_0;

		public static Func<string, bool> func_1;

		public static Comparison<GClass41> comparison_0;

		internal bool method_0(string string_0)
		{
			return string_0.Contains(Class439.smethod_0(-435374760));
		}

		internal bool method_1(string string_0)
		{
			return string_0.Contains(Class439.smethod_0(-435374760));
		}

		internal int method_2(GClass41 gclass41_0, GClass41 gclass41_1)
		{
			return gclass41_0.double_0.CompareTo(gclass41_1.double_0);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct10 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class151 class151_0;

		private void MoveNext()
		{
			Class151 @class = class151_0;
			try
			{
				@class.imethod_25(Class439.smethod_0(-435374618));
				@class.imethod_13(ConnectionStatus.DISCONNECTED);
				if (@class.webSocket_0 != null)
				{
					@class.webSocket_0.Close();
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

	[StructLayout(LayoutKind.Auto)]
	private struct Struct11 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class151 class151_0;

		private void MoveNext()
		{
			Class151 @class = class151_0;
			try
			{
				@class.imethod_13(ConnectionStatus.CONNECTING);
				@class.imethod_13(ConnectionStatus.CONNECTING);
				@class.webSocket_0 = new WebSocket(@class.imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
				@class.webSocket_0.Opened += @class.method_6;
				@class.webSocket_0.Error += @class.method_11;
				@class.webSocket_0.Closed += @class.method_10;
				@class.webSocket_0.MessageReceived += @class.method_9;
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

	private string string_5 = Class439.smethod_0(-435394558);

	private DateTime dateTime_0 = new DateTime(1970, 1, 1);

	private ulong ulong_0;

	public Class151(SessionQualifier sessionQualifier_1, string string_6, string string_7)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_6);
		imethod_5(string_7);
	}

	public Class151()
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

	public string method_2()
	{
		ulong_0 = (ulong)(DateTime.UtcNow - dateTime_0).TotalSeconds;
		return ulong_0.ToString();
	}

	public void method_3(string string_6)
	{
	}

	public void imethod_24()
	{
		imethod_13(ConnectionStatus.DISCONNECTED);
		timer_0 = new System.Timers.Timer(10000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		method_5();
		method_4();
	}

	private void method_4()
	{
		string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435394535);
		if (File.Exists(path))
		{
			string[] source = File.ReadAllLines(path);
			if (source.Any(Class153.class153_0.method_0))
			{
				imethod_1(source.FirstOrDefault(Class153.class153_0.method_1).Split('=')[1]);
			}
		}
	}

	public void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		imethod_26();
	}

	public void imethod_25(string string_6)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		try
		{
			imethod_16().Insert(0, text + Class439.smethod_0(-435406247) + string_6);
		}
		catch (Exception)
		{
		}
	}

	private void method_5()
	{
		imethod_1(Class439.smethod_0(-435378602) + string_5);
	}

	private void method_6(object sender, EventArgs e)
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
			imethod_28(item.Name);
		}
	}

	private void method_7(string string_6)
	{
		Class152 @class = new Class152();
		@class.string_0 = string_6;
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
		GClass43.smethod_15(Class439.smethod_0(-435374883) + @class.string_0 + Class439.smethod_0(-435374970), string.Empty, null, text, string.Empty, Class439.smethod_0(-435412986), out var string_7, out var httpStatusCode_, out var _, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_7);
			gClass.long_1 = long.Parse(jsonObject[Class439.smethod_0(-435374956)].ToString());
			JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435411765)];
			for (int num = jsonArray.Length - 1; num >= 0; num--)
			{
				JsonArray jsonArray2 = (JsonArray)jsonArray[num];
				GClass41 item = new GClass41(double.Parse(jsonArray2[0].ToString()), double.Parse(jsonArray2[1].ToString()), num.ToString());
				gClass.gclass21_0.list_1.Insert(0, item);
			}
			gClass.gclass21_0.list_1.Sort(Class153.class153_0.method_2);
			JsonArray jsonArray3 = (JsonArray)jsonObject[Class439.smethod_0(-435411770)];
			for (int num2 = jsonArray3.Length - 1; num2 >= 0; num2--)
			{
				JsonArray jsonArray4 = (JsonArray)jsonArray3[num2];
				GClass41 item2 = new GClass41(double.Parse(jsonArray4[0].ToString()), double.Parse(jsonArray4[1].ToString()), num2.ToString());
				gClass.gclass21_0.list_0.Insert(0, item2);
			}
			gClass.double_5 = gClass.gclass21_0.list_1[0].double_0;
			gClass.double_7 = gClass.gclass21_0.list_1[0].double_1;
			gClass.double_4 = gClass.gclass21_0.list_0[0].double_0;
			gClass.double_6 = gClass.gclass21_0.list_0[0].double_1;
			gClass.dateTime_0 = DateTime.Now;
			gClass.dateTime_1 = DateTime.Now;
			gdelegate2_0?.Invoke(this, gClass);
			for (int i = 0; i < gClass.list_2.Count; i++)
			{
				method_8((JsonObject)gClass.list_2[i]);
			}
			gClass.bool_3 = true;
		}
		else
		{
			imethod_25(Class439.smethod_0(-435375014) + gClass.Name);
		}
	}

	private void method_8(JsonObject jsonObject_0)
	{
		try
		{
			string text = jsonObject_0[Class439.smethod_0(-435374458)].ToString();
			JsonObject jsonObject = (JsonObject)jsonObject_0[Class439.smethod_0(-435413282)];
			if (!(text == Class439.smethod_0(-435378635)) || jsonObject_0[Class439.smethod_0(-435374427)].ToString() != Class439.smethod_0(-435378670))
			{
				return;
			}
			string text2 = jsonObject[Class439.smethod_0(-435393679)].ToString();
			foreach (GClass47 item3 in imethod_14())
			{
				if (!(item3.Name.ToUpper() == text2.ToUpper()))
				{
					continue;
				}
				double double_ = item3.double_4;
				double double_2 = item3.double_5;
				double double_3 = item3.double_7;
				double double_4 = item3.double_6;
				JsonArray jsonArray = jsonObject[Class439.smethod_0(-435411770)] as JsonArray;
				JsonArray jsonArray2 = jsonObject[Class439.smethod_0(-435411765)] as JsonArray;
				if (jsonArray != null)
				{
					item3.gclass21_0.list_0.Clear();
					for (int i = 0; i < jsonArray.Length; i++)
					{
						JsonObject jsonObject2 = (JsonObject)jsonArray[i];
						GClass41 item = new GClass41(double.Parse(jsonObject2[Class439.smethod_0(-435377688)].ToString()), double.Parse(jsonObject2[Class439.smethod_0(-435374670)].ToString()), i.ToString());
						item3.gclass21_0.list_0.Add(item);
					}
				}
				if (jsonArray2 != null)
				{
					item3.gclass21_0.list_1.Clear();
					for (int j = 0; j < jsonArray2.Length; j++)
					{
						JsonObject jsonObject3 = (JsonObject)jsonArray2[j];
						GClass41 item2 = new GClass41(double.Parse(jsonObject3[Class439.smethod_0(-435377688)].ToString()), double.Parse(jsonObject3[Class439.smethod_0(-435374670)].ToString()), j.ToString());
						item3.gclass21_0.list_1.Add(item2);
					}
				}
				if (item3.gclass21_0.list_1.Count > 0 && item3.gclass21_0.list_0.Count > 0)
				{
					item3.double_5 = item3.gclass21_0.list_1[0].double_0;
					item3.double_7 = item3.gclass21_0.list_1[0].double_1;
					item3.double_4 = item3.gclass21_0.list_0[0].double_0;
					item3.double_6 = item3.gclass21_0.list_0[0].double_1;
					item3.dateTime_0 = DateTime.Now;
					item3.dateTime_1 = DateTime.Now;
				}
				else
				{
					imethod_25(Class439.smethod_0(-435375078) + item3.Name);
					webSocket_0.Close();
				}
				if (item3.double_5 < item3.double_4)
				{
					imethod_25(Class439.smethod_0(-435374097) + (item3.double_5 - item3.double_4) + Class439.smethod_0(-435374090) + item3.Name + Class439.smethod_0(-435374118));
					webSocket_0.Close();
				}
				if (Math.Abs(item3.double_4 - double_) > 1E-06 || Math.Abs(item3.double_5 - double_2) > 1E-06 || Math.Abs(item3.double_7 - double_3) > 1E-06 || Math.Abs(item3.double_6 - double_4) > 1E-06)
				{
					item3.dateTime_0 = DateTime.Now;
					item3.dateTime_1 = DateTime.Now;
					gdelegate2_0?.Invoke(this, item3);
				}
			}
		}
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435374697) + ex.StackTrace);
		}
	}

	private void method_9(object sender, MessageReceivedEventArgs e)
	{
		JsonObject jsonObject_ = (JsonObject)JsonConvert.Import(e.Message);
		method_8(jsonObject_);
	}

	private void method_10(object sender, EventArgs e)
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

	private void method_11(object sender, SuperSocket.ClientEngine.ErrorEventArgs e)
	{
		imethod_25(Class439.smethod_0(-435374729) + e.Exception.Message);
	}

	public async Task imethod_26()
	{
		imethod_13(ConnectionStatus.CONNECTING);
		imethod_13(ConnectionStatus.CONNECTING);
		webSocket_0 = new WebSocket(imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
		webSocket_0.Opened += method_6;
		webSocket_0.Error += method_11;
		webSocket_0.Closed += method_10;
		webSocket_0.MessageReceived += method_9;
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
		imethod_25(Class439.smethod_0(-435374618));
		imethod_13(ConnectionStatus.DISCONNECTED);
		if (webSocket_0 != null)
		{
			webSocket_0.Close();
		}
	}

	public GClass47 method_12(string string_6)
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
		GClass47 gClass = method_12(string_6);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string message = Class439.smethod_0(-435377696) + method_2() + Class439.smethod_0(-435377680) + gClass.Name + Class439.smethod_0(-435377789);
			webSocket_0.Send(message);
		}
	}

	public void imethod_29(string string_6)
	{
		GClass47 gClass = method_12(string_6);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string message = Class439.smethod_0(-435377696) + method_2() + Class439.smethod_0(-435377772) + gClass.Name + Class439.smethod_0(-435377789);
			webSocket_0.Send(message);
		}
	}
}
