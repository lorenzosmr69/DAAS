using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using CryptoWebSocketAPI;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class536 : GInterface1
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct116 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public SocketClient socketClient_0;

		public Class536 class536_0;

		private List<string> list_0;

		private string[] string_0;

		private TaskAwaiter<List<GClass69>> taskAwaiter_0;

		private List<GClass47>.Enumerator enumerator_0;

		private void MoveNext()
		{
			int num = int_0;
			Class536 @class = class536_0;
			try
			{
				TaskAwaiter<List<GClass69>> awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_013e;
					}
					socketClient_0.SetHeartbeatHandler(Class538.class538_0.method_1);
					socketClient_0.AddMessageHandler<object>(Class439.smethod_0(-435372731), @class.method_10);
					socketClient_0.AddMessageHandler<object>(Class439.smethod_0(-435372719), @class.method_11);
					list_0 = new List<string>();
					list_0.Add(Class439.smethod_0(-435372767));
					string_0 = list_0.ToArray();
					awaiter = socketClient_0.Subscribe(string_0).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = 0;
						int_0 = 0;
						taskAwaiter_0 = awaiter;
						asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = taskAwaiter_0;
					taskAwaiter_0 = default(TaskAwaiter<List<GClass69>>);
					num = -1;
					int_0 = -1;
				}
				List<GClass69> result = awaiter.GetResult();
				@class.bool_0 = false;
				enumerator_0 = @class.imethod_14().GetEnumerator();
				goto IL_013e;
				IL_013e:
				try
				{
					if (num != 1)
					{
						goto IL_01ca;
					}
					awaiter = taskAwaiter_0;
					taskAwaiter_0 = default(TaskAwaiter<List<GClass69>>);
					num = -1;
					int_0 = -1;
					goto IL_02ad;
					IL_02ad:
					result = awaiter.GetResult();
					for (int i = 0; i < string_0.Length; i++)
					{
						@class.imethod_25(result[i].method_0() ? (string_0[i] + Class439.smethod_0(-435372823)) : (string_0[i] + Class439.smethod_0(-435406247) + result[i].method_2()));
					}
					goto IL_01ca;
					IL_01ca:
					if (enumerator_0.MoveNext())
					{
						GClass47 current = enumerator_0.Current;
						current.gclass21_0.list_0.Clear();
						current.gclass21_0.list_1.Clear();
						current.gclass21_0.long_0 = 0L;
						list_0.Clear();
						list_0.Add(Class439.smethod_0(-435372751) + current.Name);
						list_0.Add(Class439.smethod_0(-435372798) + current.Name + Class439.smethod_0(-435372781));
						@class.method_3(current.Name);
						string_0 = list_0.ToArray();
						awaiter = socketClient_0.Subscribe(string_0).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = 1;
							int_0 = 1;
							taskAwaiter_0 = awaiter;
							asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_02ad;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator_0).Dispose();
					}
				}
				enumerator_0 = default(List<GClass47>.Enumerator);
				@class.bool_0 = true;
				for (int j = 0; j < @class.list_1.Count; j++)
				{
					@class.method_4(@class.list_1[j]);
				}
			}
			catch (Exception exception)
			{
				int_0 = -2;
				list_0 = null;
				string_0 = null;
				asyncTaskMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			list_0 = null;
			string_0 = null;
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

	private sealed class Class537
	{
		public string string_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_0;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct117 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class536 class536_0;

		private void MoveNext()
		{
			Class536 @class = class536_0;
			try
			{
				@class.imethod_25(Class439.smethod_0(-435374618));
				@class.imethod_13(ConnectionStatus.DISCONNECTED);
				@class.timer_0.Enabled = false;
				if (@class.socketClient_0 != null)
				{
					@class.socketClient_0.Disconnect();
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
	private sealed class Class538
	{
		public static readonly Class538 class538_0 = new Class538();

		public static Comparison<GClass41> comparison_0;

		public static Action action_0;

		internal int method_0(GClass41 gclass41_0, GClass41 gclass41_1)
		{
			return gclass41_0.double_0.CompareTo(gclass41_1.double_0);
		}

		internal void method_1()
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct118 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class536 class536_0;

		private TaskAwaiter<bool> taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			Class536 @class = class536_0;
			try
			{
				TaskAwaiter<bool> awaiter;
				if (num != 0)
				{
					@class.list_1.Clear();
					@class.imethod_25(Class439.smethod_0(-435372617));
					@class.socketClient_0 = new SocketClient(@class.imethod_0());
					@class.socketClient_0.OnConnectionStatusChanged += @class.method_7;
					@class.imethod_25(Class439.smethod_0(-435372648));
					awaiter = @class.socketClient_0.Connect().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = 0;
						int_0 = 0;
						taskAwaiter_0 = awaiter;
						asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = taskAwaiter_0;
					taskAwaiter_0 = default(TaskAwaiter<bool>);
					num = -1;
					int_0 = -1;
				}
				if (awaiter.GetResult())
				{
					@class.imethod_25(Class439.smethod_0(-435372692));
					@class.imethod_13(ConnectionStatus.CONNECTED);
					@class.timer_0.Enabled = false;
					if (@class.gdelegate5_0 != null)
					{
						@class.gdelegate5_0(@class, @class.imethod_12());
					}
					@class.method_9(@class.socketClient_0);
				}
				else
				{
					@class.imethod_25(Class439.smethod_0(-435372676));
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

	[StructLayout(LayoutKind.Auto)]
	private struct Struct119 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public SocketClient socketClient_0;

		public string string_0;

		public string string_1;

		public Class536 class536_0;

		private TaskAwaiter<GClass69> taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			Class536 @class = class536_0;
			try
			{
				TaskAwaiter<GClass69> awaiter;
				if (num != 0)
				{
					awaiter = socketClient_0.Authenticate(string_0, string_1).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = 0;
						int_0 = 0;
						taskAwaiter_0 = awaiter;
						asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = taskAwaiter_0;
					taskAwaiter_0 = default(TaskAwaiter<GClass69>);
					num = -1;
					int_0 = -1;
				}
				GClass69 result = awaiter.GetResult();
				if (result.method_0())
				{
					@class.imethod_25(Class439.smethod_0(-435372607));
				}
				else
				{
					@class.imethod_25(Class439.smethod_0(-435372587) + result.method_2());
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

	private SocketClient socketClient_0;

	private List<string> list_1 = new List<string>();

	private bool bool_0;

	public Class536(SessionQualifier sessionQualifier_1, string string_5, string string_6)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_5);
		imethod_5(string_6);
	}

	public Class536()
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
		imethod_1(Class439.smethod_0(-435372807));
	}

	public static void smethod_0(string string_5, string string_6, string string_7, string string_8, string string_9, string string_10, out string string_11, out HttpStatusCode httpStatusCode_0, out string string_12, string string_13)
	{
		string_12 = string.Empty;
		string_11 = string.Empty;
		HttpWebRequest httpWebRequest = null;
		try
		{
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_5 + string_6);
			httpWebRequest.Method = string_8;
			httpWebRequest.KeepAlive = true;
			httpWebRequest.Timeout = -1;
			if (string_13 != string.Empty)
			{
				httpWebRequest.Proxy = new WebProxy(string_13, BypassOnLocal: true);
			}
			else
			{
				httpWebRequest.Proxy = null;
			}
			httpWebRequest.ContentType = string_9;
			httpWebRequest.UserAgent = string_10;
			if (string_7 != null)
			{
				StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
				try
				{
					streamWriter.Write(string_7);
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			string_12 = ex.Message;
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			return;
		}
		try
		{
			WebResponse response = httpWebRequest.GetResponse();
			Stream responseStream = response.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream);
			string_11 = streamReader.ReadToEnd();
			string_12 = response.Headers[Class439.smethod_0(-435372843)];
			responseStream.Close();
			response.Close();
			httpStatusCode_0 = HttpStatusCode.OK;
		}
		catch (WebException ex2)
		{
			if (ex2.Response != null)
			{
				new StreamReader(ex2.Response.GetResponseStream());
				httpStatusCode_0 = ((HttpWebResponse)ex2.Response).StatusCode;
				string_12 = ex2.Message;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_11 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_12 = ex3.Message;
		}
	}

	private void method_3(string string_5)
	{
		Class537 @class = new Class537();
		@class.string_0 = string_5;
		string string_6 = Class439.smethod_0(-435411631);
		GClass47 gClass = imethod_14().FirstOrDefault(@class.method_0);
		if (gClass == null)
		{
			return;
		}
		gClass.gclass21_0.list_0.Clear();
		gClass.gclass21_0.list_1.Clear();
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		smethod_0(Class439.smethod_0(-435372892) + @class.string_0 + Class439.smethod_0(-435372910), string.Empty, null, string_6, string.Empty, Class439.smethod_0(-435412986), out var string_7, out var httpStatusCode_, out var string_8, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_7);
			gClass.gclass21_0.long_0 = long.Parse(string_8);
			JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435395365)];
			for (int num = jsonArray.Length - 1; num >= 0; num--)
			{
				JsonObject jsonObject2 = (JsonObject)jsonArray[num];
				GClass41 item = new GClass41(double.Parse(jsonObject2[Class439.smethod_0(-435418537)].ToString()), double.Parse(jsonObject2[Class439.smethod_0(-435418556)].ToString()), num.ToString());
				gClass.gclass21_0.list_1.Insert(0, item);
			}
			gClass.gclass21_0.list_1.Sort(Class538.class538_0.method_0);
			JsonArray jsonArray2 = (JsonArray)jsonObject[Class439.smethod_0(-435395375)];
			for (int num2 = jsonArray2.Length - 1; num2 >= 0; num2--)
			{
				JsonObject jsonObject3 = (JsonObject)jsonArray2[num2];
				GClass41 item2 = new GClass41(double.Parse(jsonObject3[Class439.smethod_0(-435418537)].ToString()), double.Parse(jsonObject3[Class439.smethod_0(-435418556)].ToString()), num2.ToString());
				gClass.gclass21_0.list_0.Insert(0, item2);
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

	private void method_4(string string_5)
	{
		try
		{
			if (imethod_12() == ConnectionStatus.BROKEN || imethod_12() == ConnectionStatus.DISCONNECTED)
			{
				return;
			}
			JsonObject obj = (JsonObject)JsonConvert.Import(string_5);
			string text = obj[Class439.smethod_0(-435372936)].ToString();
			JsonArray jsonArray = obj[Class439.smethod_0(-435372977)] as JsonArray;
			JsonArray jsonArray2 = obj[Class439.smethod_0(-435372961)] as JsonArray;
			long num = long.Parse(obj[Class439.smethod_0(-435373009)].ToString());
			foreach (GClass47 item in imethod_14())
			{
				if (!(item.Name == text))
				{
					continue;
				}
				double double_ = item.double_4;
				double double_2 = item.double_5;
				double double_3 = item.double_7;
				double double_4 = item.double_6;
				if (num <= item.gclass21_0.long_0 || item.gclass21_0.long_0 == 0L)
				{
					break;
				}
				new GClass21(item.gclass21_0);
				if (jsonArray != null)
				{
					for (int i = 0; i < jsonArray.Length; i++)
					{
						JsonObject jsonObject = (JsonObject)jsonArray[i];
						GClass41 gclass41_ = new GClass41(double.Parse((string)jsonObject[Class439.smethod_0(-435418537)]), double.Parse((string)jsonObject[Class439.smethod_0(-435418556)]), i.ToString());
						item.gclass21_0.method_6(gclass41_, 0, item.double_1);
					}
				}
				if (jsonArray2 != null)
				{
					for (int j = 0; j < jsonArray2.Length; j++)
					{
						JsonObject jsonObject2 = (JsonObject)jsonArray2[j];
						GClass41 gclass41_2 = new GClass41(double.Parse((string)jsonObject2[Class439.smethod_0(-435418537)]), double.Parse((string)jsonObject2[Class439.smethod_0(-435418556)]), j.ToString());
						item.gclass21_0.method_6(gclass41_2, 1, item.double_1);
					}
				}
				if (item.gclass21_0.list_0.Count == 25 && item.gclass21_0.list_1.Count == 25)
				{
					if (item.gclass21_0.list_1.Count > 0 && item.gclass21_0.list_0.Count > 0)
					{
						item.double_5 = item.gclass21_0.list_1[0].double_0;
						item.double_7 = item.gclass21_0.list_1[0].double_1;
						item.double_4 = item.gclass21_0.list_0[0].double_0;
						item.double_6 = item.gclass21_0.list_0[0].double_1;
						item.dateTime_0 = DateTime.Now;
						item.dateTime_1 = DateTime.Now;
					}
					else
					{
						imethod_25(Class439.smethod_0(-435375078) + item.Name);
					}
					if (item.double_5 < item.double_4)
					{
						imethod_25(Class439.smethod_0(-435374097) + (item.double_5 - item.double_4) + Class439.smethod_0(-435374090) + item.Name + Class439.smethod_0(-435374118));
					}
					if (Math.Abs(item.double_4 - double_) > 1E-06 || Math.Abs(item.double_5 - double_2) > 1E-06 || Math.Abs(item.double_7 - double_3) > 1E-06 || Math.Abs(item.double_6 - double_4) > 1E-06)
					{
						item.dateTime_0 = DateTime.Now;
						item.dateTime_1 = DateTime.Now;
						gdelegate2_0?.Invoke(this, item);
					}
					continue;
				}
				item.gclass21_0.list_0.Clear();
				item.gclass21_0.list_1.Clear();
				item.gclass21_0.long_0 = 0L;
				item.double_5 = 0.0;
				item.double_7 = 0.0;
				item.double_4 = 0.0;
				item.double_6 = 0.0;
				method_3(item.Name);
				break;
			}
		}
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435373063) + string_5);
			imethod_25(Class439.smethod_0(-435372994) + ex.Message);
			imethod_25(Class439.smethod_0(-435373040) + ex.StackTrace);
		}
	}

	private void method_5(string string_5)
	{
		if (bool_0)
		{
			method_4(string_5);
		}
		else
		{
			list_1.Add(string_5);
		}
	}

	private void method_6(string string_5)
	{
	}

	public async Task imethod_26()
	{
		list_1.Clear();
		imethod_25(Class439.smethod_0(-435372617));
		socketClient_0 = new SocketClient(imethod_0());
		socketClient_0.OnConnectionStatusChanged += method_7;
		imethod_25(Class439.smethod_0(-435372648));
		if (await socketClient_0.Connect())
		{
			imethod_25(Class439.smethod_0(-435372692));
			imethod_13(ConnectionStatus.CONNECTED);
			timer_0.Enabled = false;
			if (gdelegate5_0 != null)
			{
				gdelegate5_0(this, imethod_12());
			}
			method_9(socketClient_0);
		}
		else
		{
			imethod_25(Class439.smethod_0(-435372676));
			imethod_13(ConnectionStatus.BROKEN);
			if (gdelegate5_0 != null)
			{
				gdelegate5_0(this, imethod_12());
			}
			timer_0.Enabled = true;
		}
	}

	private void method_7(object object_1, ConnectionStatus connectionStatus_1)
	{
		if (imethod_12() == ConnectionStatus.DISCONNECTED || (connectionStatus_1 != ConnectionStatus.DISCONNECTED && connectionStatus_1 != ConnectionStatus.BROKEN))
		{
			return;
		}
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

	private async Task method_8(SocketClient socketClient_1, string string_5, string string_6)
	{
		GClass69 gClass = await socketClient_1.Authenticate(string_5, string_6);
		if (gClass.method_0())
		{
			imethod_25(Class439.smethod_0(-435372607));
		}
		else
		{
			imethod_25(Class439.smethod_0(-435372587) + gClass.method_2());
		}
	}

	private async Task method_9(SocketClient socketClient_1)
	{
		socketClient_1.SetHeartbeatHandler(Class538.class538_0.method_1);
		socketClient_1.AddMessageHandler<object>(Class439.smethod_0(-435372731), method_10);
		socketClient_1.AddMessageHandler<object>(Class439.smethod_0(-435372719), method_11);
		List<string> list = new List<string> { Class439.smethod_0(-435372767) };
		string[] channels = list.ToArray();
		await socketClient_1.Subscribe(channels);
		bool_0 = false;
		foreach (GClass47 item in imethod_14())
		{
			item.gclass21_0.list_0.Clear();
			item.gclass21_0.list_1.Clear();
			item.gclass21_0.long_0 = 0L;
			list.Clear();
			list.Add(Class439.smethod_0(-435372751) + item.Name);
			list.Add(Class439.smethod_0(-435372798) + item.Name + Class439.smethod_0(-435372781));
			method_3(item.Name);
			channels = list.ToArray();
			List<GClass69> list2 = await socketClient_1.Subscribe(channels);
			for (int i = 0; i < channels.Length; i++)
			{
				imethod_25(list2[i].method_0() ? (channels[i] + Class439.smethod_0(-435372823)) : (channels[i] + Class439.smethod_0(-435406247) + list2[i].method_2()));
			}
		}
		bool_0 = true;
		for (int j = 0; j < list_1.Count; j++)
		{
			method_4(list_1[j]);
		}
	}

	public async Task imethod_27()
	{
		imethod_25(Class439.smethod_0(-435374618));
		imethod_13(ConnectionStatus.DISCONNECTED);
		timer_0.Enabled = false;
		if (socketClient_0 != null)
		{
			socketClient_0.Disconnect();
		}
	}

	public void imethod_28(string string_5)
	{
	}

	public void imethod_29(string string_5)
	{
	}

	private void method_10(string string_5)
	{
		method_6(string_5.ToString());
	}

	private void method_11(string string_5)
	{
		method_5(string_5.ToString());
	}
}
