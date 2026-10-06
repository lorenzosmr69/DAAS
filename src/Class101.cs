using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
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

internal sealed class Class101 : GInterface1
{
	private sealed class Class102
	{
		public JsonObject jsonObject_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == jsonObject_0[Class439.smethod_0(-435402602)].ToString();
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name == jsonObject_0[Class439.smethod_0(-435402602)].ToString();
		}
	}

	[Serializable]
	private sealed class Class103
	{
		public static readonly Class103 class103_0 = new Class103();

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
	private struct Struct0 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class101 class101_0;

		private void MoveNext()
		{
			Class101 @class = class101_0;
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
	private struct Struct1 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class101 class101_0;

		private void MoveNext()
		{
			Class101 @class = class101_0;
			try
			{
				@class.imethod_13(ConnectionStatus.CONNECTING);
				@class.webSocket_0 = new WebSocket(@class.imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
				@class.webSocket_0.Opened += @class.method_4;
				@class.webSocket_0.Error += @class.method_7;
				@class.webSocket_0.Closed += @class.method_6;
				@class.webSocket_0.MessageReceived += @class.method_5;
				@class.webSocket_0.DataReceived += @class.method_8;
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

	public Class101(SessionQualifier sessionQualifier_1, string string_5, string string_6)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_5);
		imethod_5(string_6);
	}

	public Class101()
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
		method_3();
		method_2();
	}

	private void method_2()
	{
		string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435402437);
		if (File.Exists(path))
		{
			string[] source = File.ReadAllLines(path);
			if (source.Any(Class103.class103_0.method_0))
			{
				imethod_1(source.FirstOrDefault(Class103.class103_0.method_1).Split('=')[1]);
			}
		}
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

	private void method_3()
	{
		imethod_1(Class439.smethod_0(-435381854));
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

	private void method_5(object sender, MessageReceivedEventArgs e)
	{
		method_9(e.Message);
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
		imethod_13(ConnectionStatus.CONNECTING);
		webSocket_0 = new WebSocket(imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
		webSocket_0.Opened += method_4;
		webSocket_0.Error += method_7;
		webSocket_0.Closed += method_6;
		webSocket_0.MessageReceived += method_5;
		webSocket_0.DataReceived += method_8;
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

	private void method_8(object sender, WebSocket4Net.DataReceivedEventArgs e)
	{
		try
		{
			string string_ = method_11(e.Data);
			method_9(string_);
		}
		catch
		{
		}
	}

	private void method_9(string string_5)
	{
		try
		{
			Class102 @class = new Class102();
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_5);
			if (jsonObject[Class439.smethod_0(-435374427)] != null)
			{
				if (jsonObject[Class439.smethod_0(-435374427)].ToString() == Class439.smethod_0(-435409468))
				{
					imethod_25(Class439.smethod_0(-435373529) + jsonObject[Class439.smethod_0(-435374427)].ToString());
				}
				else if (jsonObject[Class439.smethod_0(-435374427)].ToString() == Class439.smethod_0(-435373931) && !string_5.Contains(Class439.smethod_0(-435409456)))
				{
					JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435381861)];
					imethod_25(Class439.smethod_0(-435379408) + jsonObject2[Class439.smethod_0(-435402602)].ToString());
				}
			}
			else
			{
				if (jsonObject[Class439.smethod_0(-435381861)] == null)
				{
					return;
				}
				@class.jsonObject_0 = (JsonObject)jsonObject[Class439.smethod_0(-435381861)];
				JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435406093)];
				if (jsonArray == null)
				{
					return;
				}
				if (@class.jsonObject_0[Class439.smethod_0(-435374458)].ToString() == Class439.smethod_0(-435381871))
				{
					JsonObject obj = (JsonObject)jsonArray[0];
					GClass47 gClass = imethod_14().FirstOrDefault(@class.method_0);
					JsonArray jsonArray2 = obj[Class439.smethod_0(-435411770)] as JsonArray;
					JsonArray obj2 = obj[Class439.smethod_0(-435411765)] as JsonArray;
					gClass.gclass21_0.list_1.Clear();
					gClass.gclass21_0.list_0.Clear();
					JsonArray jsonArray3 = (JsonArray)jsonArray2[0];
					GClass41 item = new GClass41(double.Parse((string)jsonArray3[0]), double.Parse((string)jsonArray3[1]), Class439.smethod_0(-435416498));
					gClass.gclass21_0.list_0.Add(item);
					jsonArray3 = (JsonArray)obj2[0];
					item = new GClass41(double.Parse((string)jsonArray3[0]), double.Parse((string)jsonArray3[1]), Class439.smethod_0(-435416498));
					gClass.gclass21_0.list_1.Add(item);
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
					if (jsonObject[Class439.smethod_0(-435374021)] == null)
					{
						return;
					}
					GClass47 gClass2 = imethod_14().FirstOrDefault(@class.method_1);
					if (jsonObject[Class439.smethod_0(-435374021)].ToString() != Class439.smethod_0(-435372202) && jsonObject[Class439.smethod_0(-435374021)].ToString() != Class439.smethod_0(-435374061))
					{
						return;
					}
					for (int i = 0; i < jsonArray.Length; i++)
					{
						JsonObject obj3 = (JsonObject)jsonArray[i];
						double double_ = gClass2.double_4;
						double double_2 = gClass2.double_5;
						double double_3 = gClass2.double_7;
						double double_4 = gClass2.double_6;
						JsonArray jsonArray4 = obj3[Class439.smethod_0(-435411770)] as JsonArray;
						JsonArray jsonArray5 = obj3[Class439.smethod_0(-435411765)] as JsonArray;
						if (jsonArray4 != null)
						{
							for (int j = 0; j < jsonArray4.Length; j++)
							{
								JsonArray jsonArray6 = (JsonArray)jsonArray4[j];
								GClass41 gclass41_ = new GClass41(double.Parse((string)jsonArray6[0]), double.Parse((string)jsonArray6[1]), j.ToString());
								gClass2.gclass21_0.method_6(gclass41_, 0, gClass2.double_1);
							}
						}
						if (jsonArray5 != null)
						{
							for (int num = jsonArray5.Length - 1; num >= 0; num--)
							{
								JsonArray jsonArray7 = (JsonArray)jsonArray5[num];
								GClass41 gclass41_2 = new GClass41(double.Parse((string)jsonArray7[0]), double.Parse((string)jsonArray7[1]), num.ToString());
								gClass2.gclass21_0.method_6(gclass41_2, 1, gClass2.double_1);
							}
						}
						if (gClass2.gclass21_0.list_1.Count > 0 && gClass2.gclass21_0.list_0.Count > 0)
						{
							gClass2.double_5 = gClass2.gclass21_0.list_1[0].double_0;
							gClass2.double_7 = gClass2.gclass21_0.list_1[0].double_1;
							gClass2.double_4 = gClass2.gclass21_0.list_0[0].double_0;
							gClass2.double_6 = gClass2.gclass21_0.list_0[0].double_1;
							gClass2.dateTime_0 = DateTime.Now;
							gClass2.dateTime_1 = DateTime.Now;
						}
						else
						{
							imethod_25(Class439.smethod_0(-435375078) + gClass2.Name);
							webSocket_0.Close();
						}
						if (gClass2.double_5 < gClass2.double_4)
						{
							imethod_25(Class439.smethod_0(-435374097) + (gClass2.double_5 - gClass2.double_4) + Class439.smethod_0(-435374090) + gClass2.Name + Class439.smethod_0(-435374118));
							webSocket_0.Close();
						}
						if (Math.Abs(gClass2.double_4 - double_) > 1E-06 || Math.Abs(gClass2.double_5 - double_2) > 1E-06 || Math.Abs(gClass2.double_7 - double_3) > 1E-06 || Math.Abs(gClass2.double_6 - double_4) > 1E-06)
						{
							gClass2.dateTime_0 = DateTime.Now;
							gClass2.dateTime_1 = DateTime.Now;
							gdelegate2_0?.Invoke(this, gClass2);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435373063) + string_5);
			imethod_25(Class439.smethod_0(-435373090) + ex.StackTrace);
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

	public GClass47 method_10(string string_5)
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

	private string method_11(byte[] byte_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			MemoryStream memoryStream2 = new MemoryStream(byte_0);
			try
			{
				DeflateStream deflateStream = new DeflateStream(memoryStream2, CompressionMode.Decompress);
				try
				{
					deflateStream.CopyTo(memoryStream);
					memoryStream.Position = 0L;
					StreamReader streamReader = new StreamReader(memoryStream);
					try
					{
						return streamReader.ReadToEnd();
					}
					finally
					{
						((IDisposable)streamReader).Dispose();
					}
				}
				finally
				{
					((IDisposable)deflateStream).Dispose();
				}
			}
			finally
			{
				((IDisposable)memoryStream2).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	private static byte[] smethod_0(MemoryStream memoryStream_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionMode.Compress);
			try
			{
				memoryStream_0.CopyTo(deflateStream);
				deflateStream.Close();
				return memoryStream.ToArray();
			}
			finally
			{
				((IDisposable)deflateStream).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	public string method_12()
	{
		string text = Class138.smethod_3(Class439.smethod_0(-435382498) + imethod_2() + Class439.smethod_0(-435404506) + imethod_4());
		return Class439.smethod_0(-435382551) + imethod_2() + Class439.smethod_0(-435382576) + text + Class439.smethod_0(-435382617);
	}

	public void imethod_28(string string_5)
	{
		GClass47 gClass = method_10(string_5);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			gClass.string_6 = Class439.smethod_0(-435381917) + gClass.Name;
			string message = Class439.smethod_0(-435381897) + gClass.Name + Class439.smethod_0(-435382008);
			webSocket_0.Send(message);
		}
	}

	public void imethod_29(string string_5)
	{
		GClass47 gClass = method_10(string_5);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string message = Class439.smethod_0(-435382009) + gClass.Name + Class439.smethod_0(-435373204);
			webSocket_0.Send(message);
		}
	}
}
