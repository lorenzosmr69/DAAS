using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Cache;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class310 : GInterface2
{
	private sealed class Class311
	{
		[StructLayout(LayoutKind.Auto)]
		private struct Struct52 : IAsyncStateMachine
		{
			public int int_0;

			public AsyncTaskMethodBuilder<string> asyncTaskMethodBuilder_0;

			public Class311 class311_0;

			private TaskAwaiter<string> taskAwaiter_0;

			private void MoveNext()
			{
				int num = int_0;
				Class311 @class = class311_0;
				string result;
				try
				{
					TaskAwaiter<string> awaiter;
					if (num != 0)
					{
						awaiter = @class.httpResponseMessage_0.Content.ReadAsStringAsync().GetAwaiter();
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
						taskAwaiter_0 = default(TaskAwaiter<string>);
						num = -1;
						int_0 = -1;
					}
					result = awaiter.GetResult();
				}
				catch (Exception exception)
				{
					int_0 = -2;
					asyncTaskMethodBuilder_0.SetException(exception);
					return;
				}
				int_0 = -2;
				asyncTaskMethodBuilder_0.SetResult(result);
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
		private struct Struct53 : IAsyncStateMachine
		{
			public int int_0;

			public AsyncTaskMethodBuilder<HttpResponseMessage> asyncTaskMethodBuilder_0;

			public Class311 class311_0;

			private TaskAwaiter<HttpResponseMessage> taskAwaiter_0;

			private void MoveNext()
			{
				int num = int_0;
				Class311 @class = class311_0;
				HttpResponseMessage result;
				try
				{
					TaskAwaiter<HttpResponseMessage> awaiter;
					if (num != 0)
					{
						awaiter = @class.class310_0.method_4(@class.string_0, @class.string_1, HttpMethod.Post).GetAwaiter();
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
						taskAwaiter_0 = default(TaskAwaiter<HttpResponseMessage>);
						num = -1;
						int_0 = -1;
					}
					result = awaiter.GetResult();
				}
				catch (Exception exception)
				{
					int_0 = -2;
					asyncTaskMethodBuilder_0.SetException(exception);
					return;
				}
				int_0 = -2;
				asyncTaskMethodBuilder_0.SetResult(result);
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
		private struct Struct54 : IAsyncStateMachine
		{
			public int int_0;

			public AsyncTaskMethodBuilder<string> asyncTaskMethodBuilder_0;

			public Class311 class311_0;

			private TaskAwaiter<string> taskAwaiter_0;

			private void MoveNext()
			{
				int num = int_0;
				Class311 @class = class311_0;
				string result;
				try
				{
					TaskAwaiter<string> awaiter;
					if (num != 0)
					{
						awaiter = @class.httpResponseMessage_0.Content.ReadAsStringAsync().GetAwaiter();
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
						taskAwaiter_0 = default(TaskAwaiter<string>);
						num = -1;
						int_0 = -1;
					}
					result = awaiter.GetResult();
				}
				catch (Exception exception)
				{
					int_0 = -2;
					asyncTaskMethodBuilder_0.SetException(exception);
					return;
				}
				int_0 = -2;
				asyncTaskMethodBuilder_0.SetResult(result);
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

		public Class310 class310_0;

		public string string_0;

		public string string_1;

		public HttpResponseMessage httpResponseMessage_0;

		internal async Task<HttpResponseMessage> method_0()
		{
			return await class310_0.method_4(string_0, string_1, HttpMethod.Post);
		}

		internal async Task<string> method_1()
		{
			return await httpResponseMessage_0.Content.ReadAsStringAsync();
		}

		internal async Task<string> method_2()
		{
			return await httpResponseMessage_0.Content.ReadAsStringAsync();
		}
	}

	[Serializable]
	private sealed class Class312
	{
		public static readonly Class312 class312_0 = new Class312();

		public static Func<object, string> func_0;

		internal string method_0(object object_0)
		{
			return ((JsonObject)object_0)[Class439.smethod_0(-435397695)].ToString();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct55 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder<HttpResponseMessage> asyncTaskMethodBuilder_0;

		public HttpMethod httpMethod_0;

		public string string_0;

		public string string_1;

		public Class310 class310_0;

		private HttpClient httpClient_0;

		private HttpRequestMessage httpRequestMessage_0;

		private string string_2;

		private string string_3;

		private string string_4;

		private string string_5;

		private TaskAwaiter<byte[]> taskAwaiter_0;

		private TaskAwaiter<HttpResponseMessage> taskAwaiter_1;

		private void MoveNext()
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected O, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Expected O, but got Unknown
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Expected O, but got Unknown
			int num = int_0;
			Class310 @class = class310_0;
			HttpResponseMessage result2;
			try
			{
				TaskAwaiter<HttpResponseMessage> awaiter;
				string text;
				TaskAwaiter<byte[]> awaiter2;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = taskAwaiter_1;
						taskAwaiter_1 = default(TaskAwaiter<HttpResponseMessage>);
						num = -1;
						int_0 = -1;
						goto IL_02c5;
					}
					httpClient_0 = new HttpClient();
					httpRequestMessage_0 = new HttpRequestMessage(httpMethod_0, string_0);
					httpRequestMessage_0.Content = (HttpContent)new StringContent(string_1, Encoding.UTF8, Class439.smethod_0(-435411665));
					text = string.Empty;
					string_2 = HttpUtility.UrlEncode(httpRequestMessage_0.RequestUri.AbsoluteUri.ToLower());
					string_3 = httpRequestMessage_0.Method.Method;
					DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
					string_4 = Convert.ToUInt64((DateTime.UtcNow - dateTime).TotalSeconds).ToString();
					string_5 = Guid.NewGuid().ToString(Class439.smethod_0(-435404740));
					if (httpRequestMessage_0.Content == null)
					{
						goto IL_01a6;
					}
					awaiter2 = httpRequestMessage_0.Content.ReadAsByteArrayAsync().GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = 0;
						int_0 = 0;
						taskAwaiter_0 = awaiter2;
						asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
				else
				{
					awaiter2 = taskAwaiter_0;
					taskAwaiter_0 = default(TaskAwaiter<byte[]>);
					num = -1;
					int_0 = -1;
				}
				byte[] result = awaiter2.GetResult();
				text = Convert.ToBase64String(MD5.Create().ComputeHash(result));
				goto IL_01a6;
				IL_02c5:
				result2 = awaiter.GetResult();
				goto end_IL_000e;
				IL_01a6:
				string s = string.Format(Class439.smethod_0(-435404748), @class.imethod_4(), string_3, string_2, string_4, string_5, text);
				byte[] key = Convert.FromBase64String(@class.imethod_6());
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				HMACSHA256 hMACSHA = new HMACSHA256(key);
				try
				{
					string text2 = Convert.ToBase64String(hMACSHA.ComputeHash(bytes));
					httpRequestMessage_0.Headers.Authorization = new AuthenticationHeaderValue(Class439.smethod_0(-435404771), string.Format(Class439.smethod_0(-435403797), @class.imethod_4(), text2, string_5, string_4));
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)hMACSHA)?.Dispose();
					}
				}
				awaiter = httpClient_0.SendAsync(httpRequestMessage_0).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = 1;
					int_0 = 1;
					taskAwaiter_1 = awaiter;
					asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_02c5;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				int_0 = -2;
				httpClient_0 = null;
				httpRequestMessage_0 = null;
				string_2 = null;
				string_3 = null;
				string_4 = null;
				string_5 = null;
				asyncTaskMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			httpClient_0 = null;
			httpRequestMessage_0 = null;
			string_2 = null;
			string_3 = null;
			string_4 = null;
			string_5 = null;
			asyncTaskMethodBuilder_0.SetResult(result2);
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

	private SessionQualifier sessionQualifier_0;

	private string string_0;

	private string string_1;

	private string string_2;

	private int int_0;

	private bool bool_0;

	private int int_1;

	private ConnectionStatus connectionStatus_0;

	private string string_3;

	private FXSymbolList fxsymbolList_0;

	private List<string> list_0;

	private List<FXOrder> list_1;

	public object object_0 = new object();

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private DateTime dateTime_0 = new DateTime(1970, 1, 1);

	private ulong ulong_0;

	private int int_2;

	private bool bool_1;

	private bool bool_2;

	[SpecialName]
	[CompilerGenerated]
	public SessionQualifier imethod_18()
	{
		return sessionQualifier_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_19(SessionQualifier sessionQualifier_1)
	{
		sessionQualifier_0 = sessionQualifier_1;
	}

	[SpecialName]
	public string imethod_2()
	{
		if (imethod_18() == SessionQualifier.QUOTE)
		{
			return Class439.smethod_0(-435403779);
		}
		return Class439.smethod_0(-435403870);
	}

	[SpecialName]
	public void imethod_3(string string_4)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_4()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_5(string string_4)
	{
		string_0 = string_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_6()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_7(string string_4)
	{
		string_1 = string_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_8()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_9(string string_4)
	{
		string_2 = string_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_10()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_11(int int_3)
	{
		int_0 = int_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool imethod_14()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_15(bool bool_3)
	{
		bool_0 = bool_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_0()
	{
		return int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_1(int int_3)
	{
		int_1 = int_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public ConnectionStatus imethod_16()
	{
		return connectionStatus_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_17(ConnectionStatus connectionStatus_1)
	{
		connectionStatus_0 = connectionStatus_1;
	}

	public string method_0()
	{
		return string_3;
	}

	public void method_1(string string_4)
	{
		string_3 = string_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public FXSymbolList imethod_20()
	{
		return fxsymbolList_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_21(FXSymbolList fxsymbolList_1)
	{
		fxsymbolList_0 = fxsymbolList_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<string> imethod_22()
	{
		return list_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_23(List<string> list_2)
	{
		list_0 = list_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<FXOrder> imethod_24()
	{
		return list_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_25(List<FXOrder> list_2)
	{
		list_1 = list_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_26(GDelegate2 gdelegate2_1)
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
	public void imethod_27(GDelegate2 gdelegate2_1)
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
	public void imethod_28(GDelegate7 gdelegate7_1)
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
	public void imethod_29(GDelegate7 gdelegate7_1)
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
	public void imethod_30(GDelegate5 gdelegate5_1)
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
	public void imethod_31(GDelegate5 gdelegate5_1)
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

	public void imethod_43(string string_4)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		imethod_22().Insert(0, text + Class439.smethod_0(-435406247) + string_4);
	}

	public void method_2()
	{
		vmethod_0(bool_3: true);
		GC.SuppressFinalize(this);
	}

	protected void vmethod_0(bool bool_3)
	{
	}

	~Class310()
	{
		vmethod_0(bool_3: false);
	}

	[SpecialName]
	public string imethod_12()
	{
		ulong_0 = (ulong)(DateTime.UtcNow - dateTime_0).TotalMilliseconds;
		return ulong_0.ToString();
	}

	[SpecialName]
	public void imethod_13(string string_4)
	{
	}

	public void imethod_32()
	{
		imethod_17(ConnectionStatus.DISCONNECTED);
		if (imethod_20() == null)
		{
			imethod_21(new FXSymbolList());
		}
		if (imethod_22() == null)
		{
			imethod_23(new List<string>());
		}
		imethod_25(new List<FXOrder>());
	}

	public void method_3(int int_3)
	{
		lock (object_0)
		{
			try
			{
				imethod_24().RemoveAt(int_3);
			}
			catch (Exception)
			{
			}
		}
	}

	public void imethod_44()
	{
		string empty = string.Empty;
		string text = Class439.smethod_0(-435411631);
		for (int i = 0; i < imethod_20().Count; i++)
		{
			string text2 = imethod_2() + imethod_20()[i].Name + Class439.smethod_0(-435403884);
			GClass47 gClass = imethod_20()[i];
			empty = string.Empty;
			text = Class439.smethod_0(-435411631);
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			GClass43.smethod_15(text2, empty, null, text, Class439.smethod_0(-435412002), string.Empty, out var string_, out var httpStatusCode_, out var _, string.Empty);
			if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
			{
				continue;
			}
			try
			{
				JsonObject obj = (JsonObject)JsonConvert.Import(string_);
				JsonArray jsonArray = obj[Class439.smethod_0(-435395375)] as JsonArray;
				JsonArray jsonArray2 = obj[Class439.smethod_0(-435395365)] as JsonArray;
				gClass.gclass21_0.list_0.Clear();
				gClass.gclass21_0.list_1.Clear();
				for (int j = 0; j < imethod_10(); j++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[j];
					GClass41 item = new GClass41(double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString()), double.Parse(jsonObject[Class439.smethod_0(-435418556)].ToString()), j.ToString());
					gClass.gclass21_0.list_0.Add(item);
				}
				for (int k = 0; k < imethod_10(); k++)
				{
					JsonObject jsonObject2 = (JsonObject)jsonArray2[k];
					GClass41 item2 = new GClass41(double.Parse(jsonObject2[Class439.smethod_0(-435410972)].ToString()), double.Parse(jsonObject2[Class439.smethod_0(-435418556)].ToString()), k.ToString());
					gClass.gclass21_0.list_1.Add(item2);
				}
				JsonObject obj2 = (JsonObject)jsonArray[0];
				JsonObject jsonObject3 = (JsonObject)jsonArray2[0];
				double num = double.Parse(obj2[Class439.smethod_0(-435410972)].ToString());
				double num2 = double.Parse(jsonObject3[Class439.smethod_0(-435410972)].ToString());
				double num3 = double.Parse(obj2[Class439.smethod_0(-435418556)].ToString());
				double num4 = double.Parse(jsonObject3[Class439.smethod_0(-435418556)].ToString());
				if (Math.Abs(gClass.double_4 - num) > 1E-06 || Math.Abs(gClass.double_5 - num2) > 1E-06 || Math.Abs(gClass.double_7 - num4) > 1E-06 || Math.Abs(gClass.double_6 - num3) > 1E-06)
				{
					gClass.double_4 = num;
					gClass.double_5 = num2;
					gClass.double_7 = num4;
					gClass.double_6 = num3;
					gClass.dateTime_0 = DateTime.Now;
					gClass.dateTime_1 = DateTime.Now;
					gdelegate2_0?.Invoke(this, gClass);
				}
			}
			catch (Exception ex)
			{
				imethod_43(string.Format(Class439.smethod_0(-435411747), ex.Message));
			}
		}
		bool_1 = false;
	}

	protected async Task<HttpResponseMessage> method_4(string string_4, string string_5, HttpMethod httpMethod_0)
	{
		HttpClient val = new HttpClient();
		HttpRequestMessage val2 = new HttpRequestMessage(httpMethod_0, string_4);
		val2.Content = (HttpContent)new StringContent(string_5, Encoding.UTF8, Class439.smethod_0(-435411665));
		string text = string.Empty;
		string text2 = HttpUtility.UrlEncode(val2.RequestUri.AbsoluteUri.ToLower());
		string method = val2.Method.Method;
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		string text3 = Convert.ToUInt64((DateTime.UtcNow - dateTime).TotalSeconds).ToString();
		string text4 = Guid.NewGuid().ToString(Class439.smethod_0(-435404740));
		if (val2.Content != null)
		{
			byte[] buffer = await val2.Content.ReadAsByteArrayAsync();
			text = Convert.ToBase64String(MD5.Create().ComputeHash(buffer));
		}
		string s = string.Format(Class439.smethod_0(-435404748), imethod_4(), method, text2, text3, text4, text);
		byte[] key = Convert.FromBase64String(imethod_6());
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		using (HMACSHA256 hMACSHA = new HMACSHA256(key))
		{
			string text5 = Convert.ToBase64String(hMACSHA.ComputeHash(bytes));
			val2.Headers.Authorization = new AuthenticationHeaderValue(Class439.smethod_0(-435404771), string.Format(Class439.smethod_0(-435403797), imethod_4(), text5, text4, text3));
		}
		return await val.SendAsync(val2);
	}

	public void method_5(string string_4, string string_5, string string_6, string string_7, out string string_8, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string text = string.Empty;
		try
		{
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_4);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			httpWebRequest.AllowAutoRedirect = false;
			httpWebRequest.CachePolicy = new RequestCachePolicy(RequestCacheLevel.NoCacheNoStore);
			httpWebRequest.Method = string_7;
			httpWebRequest.Proxy = null;
			httpWebRequest.KeepAlive = true;
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
			string text2 = Convert.ToUInt64((DateTime.UtcNow - dateTime).TotalSeconds).ToString();
			string text3 = Guid.NewGuid().ToString(Class439.smethod_0(-435404740));
			if (string_6 != null)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(string_6);
				text = Convert.ToBase64String(MD5.Create().ComputeHash(bytes));
			}
			string s = string.Format(Class439.smethod_0(-435404748), imethod_4(), string_7, string_4, text2, text3, text);
			byte[] key = Convert.FromBase64String(imethod_6());
			byte[] bytes2 = Encoding.UTF8.GetBytes(s);
			HMACSHA256 hMACSHA = new HMACSHA256(key);
			try
			{
				string value = Convert.ToBase64String(hMACSHA.ComputeHash(bytes2));
				httpWebRequest.Headers.Add(Class439.smethod_0(-435389369), imethod_4());
				httpWebRequest.Headers.Add(Class439.smethod_0(-435389360), text2);
				httpWebRequest.Headers.Add(Class439.smethod_0(-435403931), value);
			}
			finally
			{
				((IDisposable)hMACSHA).Dispose();
			}
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = Class439.smethod_0(-435412083);
			return;
		}
		if (string_6 != null)
		{
			try
			{
				StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
				try
				{
					streamWriter.Write(string_6);
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
			catch (Exception ex2)
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_8 = Class439.smethod_0(-435397776) + ex2.Message;
				return;
			}
		}
		try
		{
			HttpWebResponse obj = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = obj.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream);
			string_8 = streamReader.ReadToEnd();
			responseStream.Close();
			obj.Close();
			httpStatusCode_0 = HttpStatusCode.OK;
		}
		catch (WebException ex3)
		{
			if (ex3.Response != null)
			{
				string text4 = new StreamReader(ex3.Response.GetResponseStream()).ReadToEnd();
				httpStatusCode_0 = ((HttpWebResponse)ex3.Response).StatusCode;
				string_8 = text4;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_8 = ex3.Message;
			}
		}
		catch (Exception ex4)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = ex4.Message;
		}
	}

	public bool imethod_35(FXOrder fxorder_0)
	{
		return true;
	}

	public void imethod_37()
	{
		try
		{
			if (imethod_24().Count < 1)
			{
				return;
			}
			string text = null;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < imethod_24().Count; i++)
			{
				stringBuilder.Append(imethod_24()[i].ExchangeOrderId + Class439.smethod_0(-435414108));
			}
			stringBuilder.Length--;
			string arg = stringBuilder.ToString();
			string string_ = imethod_2() + string.Format(Class439.smethod_0(-435393431), 0, Class439.smethod_0(-435397847));
			text = string.Format(Class439.smethod_0(-435397825), arg);
			method_5(string_, Class439.smethod_0(-435397847), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
			if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
			{
				return;
			}
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
			JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435409468)];
			if (jsonArray.Length > 0)
			{
				imethod_43(string.Format(Class439.smethod_0(-435397873), jsonArray));
				return;
			}
			JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435413282)];
			JsonArray namesArray = jsonObject2.GetNamesArray();
			if (namesArray == null)
			{
				return;
			}
			for (int j = 0; j < imethod_24().Count; j++)
			{
				FXOrder fXOrder = imethod_24()[j];
				for (int k = 0; k < namesArray.Length; k++)
				{
					JsonObject jsonObject3 = (JsonObject)jsonObject2[namesArray[k].ToString()];
					int num = (int)double.Parse(jsonObject3[Class439.smethod_0(-435397915)].ToString());
					DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(num).ToLocalTime();
					if (!(jsonObject3[Class439.smethod_0(-435397898)].ToString() == fXOrder.APIclientId) || (DateTime.Now - dateTime).TotalHours > 48.0)
					{
						continue;
					}
					string text2 = jsonObject3[Class439.smethod_0(-435412156)].ToString();
					if (text2 == Class439.smethod_0(-435396596))
					{
						break;
					}
					if (text2 == Class439.smethod_0(-435411243))
					{
						double num2 = double.Parse(jsonObject3[Class439.smethod_0(-435397952)].ToString());
						double num3 = double.Parse(jsonObject3[Class439.smethod_0(-435397922)].ToString());
						double fillPrice = double.Parse(jsonObject3[Class439.smethod_0(-435410972)].ToString());
						double num4 = num2 - num3;
						if (Math.Abs(num3) > 1E-09)
						{
							FXOrder fXOrder2 = new FXOrder(fXOrder);
							fXOrder2.Status = ordStatus.PARTIALY_FILLED;
							fXOrder2.Volume = num3;
							fXOrder2.FillPrice = fillPrice;
							imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num4.ToString(Class439.smethod_0(-435411092)), string_2));
							gdelegate7_0?.Invoke(this, fXOrder2);
						}
						string arg2 = jsonObject3[Class439.smethod_0(-435419582)].ToString();
						imethod_43(string.Format(Class439.smethod_0(-435397975), fXOrder.ExchangeOrderId, arg2, string_2));
						fXOrder.Status = ordStatus.CANCELED;
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(j);
						j = 0;
					}
					else if (text2 == Class439.smethod_0(-435411120))
					{
						double num5 = double.Parse(jsonObject3[Class439.smethod_0(-435397952)].ToString());
						double num6 = double.Parse(jsonObject3[Class439.smethod_0(-435397922)].ToString());
						fXOrder.FillPrice = double.Parse(jsonObject3[Class439.smethod_0(-435410972)].ToString());
						if (Math.Abs(num6 - num5) > 1E-09)
						{
							fXOrder.Status = ordStatus.PARTIALY_FILLED;
							imethod_43(string.Format(Class439.smethod_0(-435398037), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
						}
						else
						{
							fXOrder.Status = ordStatus.FILLED;
							imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
						}
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(j);
						j = 0;
					}
				}
			}
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435410470) + ex.StackTrace);
		}
	}

	public bool imethod_36(FXOrder fxorder_0)
	{
		try
		{
			string text = null;
			string string_ = imethod_2() + string.Format(Class439.smethod_0(-435393431), 0, Class439.smethod_0(-435398099));
			text = string.Format(Class439.smethod_0(-435398094), fxorder_0.APIclientId);
			method_5(string_, Class439.smethod_0(-435398099), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
			if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				if (((JsonArray)jsonObject[Class439.smethod_0(-435409468)]).Length > 0)
				{
					return false;
				}
				JsonObject jsonObject2 = (JsonObject)((JsonObject)jsonObject[Class439.smethod_0(-435413282)])[Class439.smethod_0(-435396596)];
				JsonArray namesArray = jsonObject2.GetNamesArray();
				if (namesArray.Length == 0)
				{
					imethod_43(string.Format(Class439.smethod_0(-435411292), fxorder_0.ExchangeOrderId, string_2));
					fxorder_0.Status = ordStatus.CANCELED;
					return true;
				}
				for (int i = 0; i < namesArray.Length; i++)
				{
					JsonObject jsonObject3 = (JsonObject)jsonObject2[namesArray[i].ToString()];
					if (jsonObject3[Class439.smethod_0(-435397898)].ToString() == fxorder_0.APIclientId)
					{
						string text2 = jsonObject3[Class439.smethod_0(-435412156)].ToString();
						if (text2 == Class439.smethod_0(-435396596))
						{
							return false;
						}
						if (text2 == Class439.smethod_0(-435411243))
						{
							imethod_43(string.Format(Class439.smethod_0(-435411292), fxorder_0.ExchangeOrderId, string_2));
							fxorder_0.Status = ordStatus.CANCELED;
							return true;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435410470) + ex.StackTrace);
		}
		return false;
	}

	public bool imethod_33(FXOrder fxorder_0)
	{
		Class311 @class = new Class311();
		@class.class310_0 = this;
		@class.string_1 = null;
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		@class.string_0 = imethod_2() + Class439.smethod_0(-435403915);
		fxorder_0.APIclientId = fxorder_0.ClientOrderId;
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Class333.smethod_0().ToString();
			fxorder_0.APIclientId = fxorder_0.ClientOrderId;
		}
		else if (fxorder_0.ClientOrderId.Contains(Class439.smethod_0(-435405027)))
		{
			fxorder_0.APIclientId = Class333.smethod_0().ToString();
		}
		if (fxorder_0.Margin > 0)
		{
			fxorder_0.Margin.ToString();
		}
		string text = Class439.smethod_0(-435410750);
		string text2 = fxorder_0.RequestedPrice.ToString(text);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text2 = fxorder_0.LimitPrice.ToString(text);
		}
		string text3 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
		@class.string_1 = Class439.smethod_0(-435410678) + string.Format(Class439.smethod_0(-435403942), fxorder_0.Symbol, text3, fxorder_0.Volume.ToString(Class439.smethod_0(-435411075)), text2) + Class439.smethod_0(-435410724);
		imethod_43(Class439.smethod_0(-435410888) + @class.string_1);
		Task<HttpResponseMessage> task = Task.Run((Func<Task<HttpResponseMessage>>)@class.method_0);
		@class.httpResponseMessage_0 = task.Result;
		if (@class.httpResponseMessage_0.StatusCode == HttpStatusCode.OK)
		{
			string string_ = Task.Run((Func<Task<string>>)@class.method_1).Result;
			method_5(@class.string_0, string.Empty, @class.string_1, Class439.smethod_0(-435411631), out string_, out var httpStatusCode_);
			method_5(@class.string_0, string.Empty, @class.string_1, Class439.smethod_0(-435412042), out string_, out httpStatusCode_);
			if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
			{
				try
				{
					JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
					JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435409468)];
					if (jsonArray.Length > 0)
					{
						fxorder_0.Comment = string_;
						fxorder_0.Status = ordStatus.REJECTED;
						gdelegate7_0?.Invoke(this, fxorder_0);
						imethod_43(string.Format(Class439.smethod_0(-435410919), GClass43.smethod_16(jsonArray[0].ToString())));
						return false;
					}
					JsonObject obj = (JsonObject)jsonObject[Class439.smethod_0(-435413282)];
					obj[Class439.smethod_0(-435397381)].ToString();
					foreach (string item in (JsonArray)obj[Class439.smethod_0(-435397385)])
					{
						fxorder_0.ExchangeOrderId = item;
					}
					imethod_24().Add(new FXOrder(fxorder_0));
					imethod_43(string.Format(Class439.smethod_0(-435409935), fxorder_0.ExchangeOrderId, string_));
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					return true;
				}
				catch (Exception ex)
				{
					fxorder_0.Comment = string_;
					fxorder_0.Status = ordStatus.REJECTED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_43(Class439.smethod_0(-435410009) + ex.StackTrace);
					return false;
				}
			}
			imethod_43(string.Format(Class439.smethod_0(-435410069), httpStatusCode_.ToString(), GClass43.smethod_16(string_)));
			fxorder_0.Comment = GClass43.smethod_16(string_);
			fxorder_0.Status = ordStatus.REJECTED;
			gdelegate7_0?.Invoke(this, fxorder_0);
			return false;
		}
		Task<string> task2 = Task.Run((Func<Task<string>>)@class.method_2);
		fxorder_0.Comment = task2.Result;
		fxorder_0.Status = ordStatus.REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410919), fxorder_0.Comment));
		return false;
	}

	public bool imethod_34(FXOrder fxorder_0)
	{
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string text = null;
		string string_ = imethod_2() + string.Format(Class439.smethod_0(-435393431), 0, Class439.smethod_0(-435397438));
		text = string.Format(Class439.smethod_0(-435397825), fxorder_0.ExchangeOrderId);
		method_5(string_, Class439.smethod_0(-435397438), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
			if (jsonObject[Class439.smethod_0(-435409468)].ToString() != Class439.smethod_0(-435406048))
			{
				fxorder_0.Status = ordStatus.CANCEL_REJECTED;
				fxorder_0.Comment = jsonObject[Class439.smethod_0(-435409468)].ToString();
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), GClass43.smethod_16(string_2)));
				return false;
			}
			if (jsonObject[Class439.smethod_0(-435413282)] != null)
			{
				JsonObject jsonObject2 = jsonObject[Class439.smethod_0(-435413282)] as JsonObject;
				if (int.Parse(jsonObject2[Class439.smethod_0(-435397424)].ToString()) > 0)
				{
					for (int j = 0; j < imethod_24().Count; j++)
					{
						if (imethod_24()[j].ExchangeOrderId == fxorder_0.ExchangeOrderId || imethod_24()[j].ClientOrderId == fxorder_0.ClientOrderId)
						{
							imethod_43(string.Format(Class439.smethod_0(-435393374), fxorder_0.ExchangeOrderId, string_2));
						}
					}
				}
				else
				{
					int result = 0;
					if (jsonObject2[Class439.smethod_0(-435397460)] != null)
					{
						int.TryParse(jsonObject[Class439.smethod_0(-435397460)].ToString(), out result);
					}
					imethod_43(string.Format(Class439.smethod_0(-435397442), fxorder_0.ExchangeOrderId, string_2));
				}
			}
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), GClass43.smethod_16(string_2)));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435404025);
		method_5(string_, string.Empty, null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435413282)];
		if (jsonObject == null)
		{
			return;
		}
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				if (jsonObject[item.ToUpper()] != null)
				{
					dictionary_0.Add(item, jsonObject[item.ToUpper()].ToString());
				}
			}
			return;
		}
		try
		{
			List<string> list = new List<string>();
			jsonObject.ListNames(list);
			for (int i = 0; i < list.Count; i++)
			{
				double num = double.Parse(jsonObject[list[i]].ToString());
				if (num > 0.0)
				{
					dictionary_0.Add(list[i], num.ToString());
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		string text = null;
		string string_ = imethod_2() + string.Format(Class439.smethod_0(-435393431), 0, Class439.smethod_0(-435397509));
		text = string.Format(Class439.smethod_0(-435397553));
		method_5(string_, Class439.smethod_0(-435397509), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject = (JsonObject)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435413282)];
				if (jsonObject != null && jsonObject.Count > 0)
				{
					List<string> list = new List<string>();
					jsonObject.ListNames(list);
					for (int i = 0; i < list.Count; i++)
					{
						JsonObject jsonObject2 = (JsonObject)jsonObject[list[i]];
						GClass74 gClass = new GClass74();
						string text2 = jsonObject2[Class439.smethod_0(-435405616)].ToString();
						gClass.method_3(jsonObject2[Class439.smethod_0(-435397549)].ToString());
						gClass.method_5(double.Parse(jsonObject2[Class439.smethod_0(-435397952)].ToString()) - double.Parse(jsonObject2[Class439.smethod_0(-435397586)].ToString()));
						if (text2 == Class439.smethod_0(-435410593))
						{
							gClass.method_5(0.0 - gClass.method_4());
						}
						gClass.method_25(double.Parse(jsonObject2[Class439.smethod_0(-435397569)].ToString()));
						list_2.Add(gClass);
					}
				}
			}
			catch (Exception)
			{
			}
		}
		string_ = imethod_2() + string.Format(Class439.smethod_0(-435393431), 0, Class439.smethod_0(-435397579));
		text = null;
		method_5(string_, Class439.smethod_0(-435397579), text, Class439.smethod_0(-435412042), out string_2, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject3 = (JsonObject)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435413282)];
				GClass74 gClass2 = new GClass74();
				gClass2.method_3(Class439.smethod_0(-435413882));
				gClass2.method_5(double.Parse(jsonObject3[Class439.smethod_0(-435397608)].ToString()));
				gClass2.method_25(0.0);
				list_2.Add(gClass2);
				GClass74 gClass3 = new GClass74();
				gClass3.method_3(Class439.smethod_0(-435413917));
				gClass3.method_5(double.Parse(jsonObject3[Class439.smethod_0(-435397616)].ToString()));
				gClass3.method_25(0.0);
				list_2.Add(gClass3);
				GClass74 gClass4 = new GClass74();
				gClass4.method_3(Class439.smethod_0(-435413925));
				gClass4.method_5(double.Parse(jsonObject3[Class439.smethod_0(-435396632)].ToString()));
				gClass4.method_25(0.0);
				list_2.Add(gClass4);
			}
			catch (Exception)
			{
			}
		}
		return true;
	}

	public string[] method_6(string string_4)
	{
		if (string_4.Contains(Class439.smethod_0(-435416707)))
		{
			string_4 = Class439.smethod_0(-435396639);
		}
		string string_5 = Class439.smethod_0(-435396609) + string_4;
		string string_6 = imethod_2() + string.Format(Class439.smethod_0(-435393431), 0, Class439.smethod_0(-435396663));
		method_5(string_6, Class439.smethod_0(-435396663), string_5, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_7);
			if (jsonObject[Class439.smethod_0(-435413282)] == null)
			{
				return null;
			}
			return ((JsonArray)jsonObject[Class439.smethod_0(-435413282)]).Select(Class312.class312_0.method_0).ToArray();
		}
		return null;
	}

	public string imethod_41(string string_4)
	{
		if (string_4.Contains(Class439.smethod_0(-435416707)))
		{
			string_4 = Class439.smethod_0(-435396639);
		}
		string[] array = method_6(string_4);
		if (array == null)
		{
			imethod_43(Class439.smethod_0(-435396654) + string_4);
		}
		string string_5 = Class439.smethod_0(-435396609) + string_4 + Class439.smethod_0(-435396724) + array[0];
		string string_6 = imethod_2() + string.Format(Class439.smethod_0(-435393431), 0, Class439.smethod_0(-435396705));
		method_5(string_6, Class439.smethod_0(-435396705), string_5, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(string_7))[Class439.smethod_0(-435413282)];
			if (jsonArray.Length == 0)
			{
				return string.Empty;
			}
			return ((JsonObject)jsonArray[0])[Class439.smethod_0(-435416204)].ToString();
		}
		imethod_43(Class439.smethod_0(-435409775) + string_4 + Class439.smethod_0(-435409855) + string_7);
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
