using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using CryptoWebSocketAPI;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;
using SuperSocket.ClientEngine;
using WebSocket4Net;

internal sealed class Class409 : GInterface1
{
	private sealed class Class410
	{
		public string string_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.string_4 == string_0;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct83 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class409 class409_0;

		private void MoveNext()
		{
			Class409 @class = class409_0;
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

	private sealed class Class411
	{
		public int int_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.string_6 == int_0.ToString();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct84 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class409 class409_0;

		private void MoveNext()
		{
			Class409 @class = class409_0;
			try
			{
				@class.int_1 = 1;
				@class.dictionary_0.Clear();
				@class.imethod_13(ConnectionStatus.CONNECTING);
				@class.webSocket_0 = new WebSocket(@class.imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
				@class.webSocket_0.Opened += @class.method_3;
				@class.webSocket_0.Error += @class.method_6;
				@class.webSocket_0.Closed += @class.method_5;
				@class.webSocket_0.MessageReceived += @class.method_4;
				try
				{
					@class.string_7 = smethod_2(@class.imethod_2(), @class.imethod_4(), @class.string_5, @class.string_6, @class.environmentType_0, @class.imethod_16(), bool_0: true);
					if (@class.string_7 != string.Empty)
					{
						@class.webSocket_0.Open();
					}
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

	private sealed class Class412
	{
		public string string_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_0;
		}
	}

	private string string_0;

	private string string_1;

	private string string_2;

	private string string_3 = Class439.smethod_0(-435401751);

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

	private EnvironmentType environmentType_0 = EnvironmentType.demo;

	private string string_5 = string.Empty;

	private string string_6 = string.Empty;

	private string string_7 = string.Empty;

	private int int_1 = 1;

	private DateTime dateTime_0 = DateTime.MinValue;

	private Dictionary<int, MessageType> dictionary_0 = new Dictionary<int, MessageType>();

	public Class409(SessionQualifier sessionQualifier_1, string string_8, string string_9, string string_10)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_8);
		imethod_5(string_9);
		imethod_7(string_10);
		if (string_10.Contains(Class439.smethod_0(-435406277)))
		{
			string[] array = string_10.Split(':');
			string_5 = array[0];
			string_6 = array[1];
			environmentType_0 = (EnvironmentType)Enum.Parse(typeof(EnvironmentType), array[2]);
		}
	}

	public Class409()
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
	public void imethod_1(string string_8)
	{
		string_0 = string_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_2()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_3(string string_8)
	{
		string_1 = string_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_4()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_5(string string_8)
	{
		string_2 = string_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_6()
	{
		return string_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_7(string string_8)
	{
		string_3 = string_8;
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

	public void method_1(string string_8)
	{
		string_4 = string_8;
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

	public void imethod_25(string string_8)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		try
		{
			imethod_16().Insert(0, text + Class439.smethod_0(-435406247) + string_8);
		}
		catch (Exception)
		{
		}
	}

	public static void smethod_0(List<string> list_1, string string_8)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		try
		{
			list_1.Insert(0, text + Class439.smethod_0(-435406247) + string_8);
		}
		catch (Exception)
		{
		}
	}

	private void method_2()
	{
		if (environmentType_0 == EnvironmentType.demo)
		{
			imethod_1(Class439.smethod_0(-435381713));
		}
		else
		{
			imethod_1(Class439.smethod_0(-435381731));
		}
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
		dictionary_0.Add(int_1, MessageType.Logon);
		string message = string.Format(Class439.smethod_0(-435380786), int_1++, string_7);
		webSocket_0.Send(message);
	}

	private void method_4(object sender, MessageReceivedEventArgs e)
	{
		try
		{
			char num = e.Message[0];
			if (num == 'o')
			{
				imethod_25(Class439.smethod_0(-435380777));
			}
			if (num == 'a')
			{
				JsonObject jsonObject = (JsonObject)((JsonArray)JsonConvert.Import(e.Message.Substring(1)))[0];
				if (jsonObject[Class439.smethod_0(-435374670)] != null)
				{
					Class411 @class = new Class411();
					int num2 = int.Parse(jsonObject[Class439.smethod_0(-435374670)].ToString());
					@class.int_0 = int.Parse(jsonObject[Class439.smethod_0(-435389800)].ToString());
					JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435391303)];
					MessageType messageType = dictionary_0[@class.int_0];
					if (num2 == 200)
					{
						if (messageType == MessageType.Logon)
						{
							imethod_25(Class439.smethod_0(-435380814));
							foreach (GClass47 item in imethod_14())
							{
								try
								{
									imethod_28(item.Name);
								}
								catch (Exception)
								{
									imethod_25(Class439.smethod_0(-435378146) + item.Name);
								}
							}
						}
						if (messageType == MessageType.Subscription)
						{
							if (jsonObject2 != null)
							{
								GClass47 gClass = imethod_14().FirstOrDefault(@class.method_0);
								if (gClass != null)
								{
									gClass.string_4 = jsonObject2[Class439.smethod_0(-435380835)].ToString();
								}
							}
							imethod_25(e.Message);
						}
					}
					else
					{
						imethod_25(Class439.smethod_0(-435378424) + e.Message);
					}
				}
				if (jsonObject[Class439.smethod_0(-435397608)] != null && jsonObject[Class439.smethod_0(-435397608)].ToString() == Class439.smethod_0(-435380890))
				{
					Class410 class2 = new Class410();
					JsonObject jsonObject3 = (JsonObject)(((JsonObject)jsonObject[Class439.smethod_0(-435391303)])[Class439.smethod_0(-435380865)] as JsonArray)[0];
					class2.string_0 = jsonObject3[Class439.smethod_0(-435380920)].ToString();
					GClass47 gClass2 = imethod_14().FirstOrDefault(class2.method_0);
					if (gClass2 != null)
					{
						JsonObject obj = (JsonObject)jsonObject3[Class439.smethod_0(-435380903)];
						JsonObject jsonObject4 = (JsonObject)obj[Class439.smethod_0(-435418425)];
						JsonObject jsonObject5 = (JsonObject)obj[Class439.smethod_0(-435380949)];
						gClass2.dateTime_0 = DateTime.Now;
						gClass2.dateTime_1 = DateTime.Now;
						gClass2.double_4 = double.Parse(jsonObject4[Class439.smethod_0(-435410972)].ToString());
						gClass2.double_5 = double.Parse(jsonObject5[Class439.smethod_0(-435410972)].ToString());
						gClass2.double_6 = double.Parse(jsonObject4[Class439.smethod_0(-435410960)].ToString());
						gClass2.double_7 = double.Parse(jsonObject5[Class439.smethod_0(-435410960)].ToString());
						gdelegate2_0?.Invoke(this, gClass2);
					}
				}
			}
			if (e.Message == Class439.smethod_0(-435380953) || (DateTime.Now - dateTime_0).TotalMilliseconds > 2500.0)
			{
				webSocket_0.Send(Class439.smethod_0(-435406048));
				dateTime_0 = DateTime.Now;
			}
		}
		catch (Exception)
		{
			imethod_25(Class439.smethod_0(-435377290) + e.Message);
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

	private void method_6(object sender, SuperSocket.ClientEngine.ErrorEventArgs e)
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
		int_1 = 1;
		dictionary_0.Clear();
		imethod_13(ConnectionStatus.CONNECTING);
		webSocket_0 = new WebSocket(imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
		webSocket_0.Opened += method_3;
		webSocket_0.Error += method_6;
		webSocket_0.Closed += method_5;
		webSocket_0.MessageReceived += method_4;
		try
		{
			string_7 = smethod_2(imethod_2(), imethod_4(), string_5, string_6, environmentType_0, imethod_16(), bool_0: true);
			if (string_7 != string.Empty)
			{
				webSocket_0.Open();
			}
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

	public GClass47 method_7(string string_8)
	{
		try
		{
			foreach (GClass47 item in imethod_14())
			{
				if (item.Name == string_8)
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

	public void imethod_28(string string_8)
	{
		GClass47 gClass = method_7(string_8);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			dictionary_0.Add(int_1, MessageType.Subscription);
			gClass.string_6 = int_1.ToString();
			string text = string.Format(Class439.smethod_0(-435380929), int_1++, string_8);
			imethod_25(Class439.smethod_0(-435381009) + text);
			webSocket_0.Send(text);
		}
	}

	public void imethod_29(string string_8)
	{
	}

	private static string smethod_1()
	{
		return WinId.GetUniqueIdentifier().ToString();
	}

	public static string smethod_2(string string_8, string string_9, string string_10, string string_11, EnvironmentType environmentType_1, List<string> list_1, bool bool_0)
	{
		string requestUriString = string.Format(Class439.smethod_0(-435380997), environmentType_1);
		HttpWebRequest httpWebRequest = null;
		string text = null;
		try
		{
			text = Class439.smethod_0(-435381083) + string_8 + Class439.smethod_0(-435381067) + string_9 + Class439.smethod_0(-435381089) + string_10 + Class439.smethod_0(-435381179) + smethod_1() + Class439.smethod_0(-435381202) + string_11 + Class439.smethod_0(-435420342);
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			httpWebRequest.Method = Class439.smethod_0(-435412042);
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			httpWebRequest.ContentLength = bytes.Length;
		}
		catch (Exception ex)
		{
			smethod_0(list_1, Class439.smethod_0(-435390820) + ex.Message);
			return string.Empty;
		}
		if (text != null)
		{
			StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			try
			{
				streamWriter.Write(text);
			}
			finally
			{
				((IDisposable)streamWriter).Dispose();
			}
		}
		try
		{
			HttpWebResponse obj = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = obj.GetResponseStream();
			string text2 = new StreamReader(responseStream).ReadToEnd();
			responseStream.Close();
			obj.Close();
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(text2);
			if (bool_0)
			{
				if (jsonObject[Class439.smethod_0(-435381185)] != null)
				{
					return jsonObject[Class439.smethod_0(-435381185)].ToString();
				}
			}
			else if (jsonObject[Class439.smethod_0(-435381245)] != null)
			{
				return jsonObject[Class439.smethod_0(-435381245)].ToString();
			}
		}
		catch (WebException ex2)
		{
			if (ex2.Response != null)
			{
				string text3 = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				_ = ((HttpWebResponse)ex2.Response).StatusCode;
				string text2 = text3;
				smethod_0(list_1, Class439.smethod_0(-435390905) + text2);
			}
			else
			{
				string text2 = ex2.Message;
				smethod_0(list_1, Class439.smethod_0(-435390926) + text2);
			}
		}
		catch (Exception ex3)
		{
			string text2 = ex3.Message;
			smethod_0(list_1, Class439.smethod_0(-435389975) + text2);
		}
		return string.Empty;
	}
}
