using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;
using SuperSocket.ClientEngine;
using WebSocket4Net;

internal sealed class Class525 : GInterface1
{
	private sealed class Class526
	{
		public string string_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.string_6 == string_0;
		}
	}

	private sealed class Class527
	{
		public JsonObject jsonObject_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.string_7 == jsonObject_0[Class439.smethod_0(-435397549)].ToString();
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.string_7 == jsonObject_0[Class439.smethod_0(-435397549)].ToString();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct112 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class525 class525_0;

		private void MoveNext()
		{
			Class525 @class = class525_0;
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
	private struct Struct113 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class525 class525_0;

		private void MoveNext()
		{
			Class525 @class = class525_0;
			try
			{
				@class.imethod_13(ConnectionStatus.CONNECTING);
				try
				{
					@class.webSocket_0 = new WebSocket(@class.imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
				}
				catch (Exception ex)
				{
					@class.imethod_25(Class439.smethod_0(-435376627) + ex.Message);
					@class.imethod_13(ConnectionStatus.BROKEN);
					if (@class.gdelegate5_0 != null)
					{
						@class.gdelegate5_0(@class, @class.imethod_12());
					}
				}
				@class.webSocket_0.Opened += @class.method_3;
				@class.webSocket_0.Error += @class.method_7;
				@class.webSocket_0.Closed += @class.method_6;
				@class.webSocket_0.MessageReceived += @class.method_5;
				try
				{
					@class.webSocket_0.Open();
				}
				catch (Exception ex2)
				{
					@class.imethod_25(Class439.smethod_0(-435375610) + ex2.Message);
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

	private string string_5 = string.Empty;

	private object object_1 = new object();

	public Class525(SessionQualifier sessionQualifier_1, string string_6, string string_7)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_6);
		imethod_5(string_7);
	}

	public Class525()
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

	private void method_2()
	{
		imethod_1(Class439.smethod_0(-435383838));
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
		method_9();
		for (int i = 0; i < imethod_14().Count; i++)
		{
			GClass47 gClass = imethod_14()[i];
			imethod_28(gClass.Name);
		}
	}

	public void method_4(object sender, WebSocket4Net.DataReceivedEventArgs e)
	{
		byte[] data = e.Data;
		StringBuilder stringBuilder = new StringBuilder();
		int num = data.Length;
		Decoder decoder = Encoding.ASCII.GetDecoder();
		char[] array = new char[decoder.GetCharCount(data, 0, num)];
		decoder.GetChars(data, 0, num, array, 0);
		stringBuilder.Append(array);
	}

	private void method_5(object sender, MessageReceivedEventArgs e)
	{
		try
		{
			if (e.Message.Contains(Class439.smethod_0(-435372767)) || e.Message.Contains(Class439.smethod_0(-435383864)))
			{
				return;
			}
			if (e.Message.Contains(Class439.smethod_0(-435383841)))
			{
				Class527 @class = new Class527();
				@class.jsonObject_0 = (JsonObject)JsonConvert.Import(e.Message);
				if (@class.jsonObject_0[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435374415) && @class.jsonObject_0[Class439.smethod_0(-435383900)].ToString().Contains(Class439.smethod_0(-435374448)))
				{
					imethod_14().Find(@class.method_0).string_6 = @class.jsonObject_0[Class439.smethod_0(-435383926)].ToString();
					imethod_25(Class439.smethod_0(-435383910) + @class.jsonObject_0[Class439.smethod_0(-435397549)].ToString() + Class439.smethod_0(-435383968) + @class.jsonObject_0[Class439.smethod_0(-435383926)].ToString());
				}
				if (@class.jsonObject_0[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435374415) && @class.jsonObject_0[Class439.smethod_0(-435383900)].ToString().Contains(Class439.smethod_0(-435372731)))
				{
					imethod_14().Find(@class.method_1).string_5 = @class.jsonObject_0[Class439.smethod_0(-435383926)].ToString();
					imethod_25(Class439.smethod_0(-435383946) + @class.jsonObject_0[Class439.smethod_0(-435397549)].ToString() + Class439.smethod_0(-435383968) + @class.jsonObject_0[Class439.smethod_0(-435383926)].ToString());
				}
				return;
			}
			lock (object_1)
			{
				Class526 class2 = new Class526();
				JsonArray jsonArray = (JsonArray)JsonConvert.Import(e.Message);
				class2.string_0 = jsonArray[0].ToString();
				GClass47 gClass = imethod_14().Find(class2.method_0);
				if (gClass == null)
				{
					return;
				}
				jsonArray.ToString();
				for (int i = 1; i < jsonArray.Count - 2; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[i];
					foreach (object name in jsonObject.Names)
					{
						JsonArray jsonArray2 = jsonObject[name.ToString()] as JsonArray;
						if (name.ToString() == Class439.smethod_0(-435383971))
						{
							gClass.gclass21_0.list_1.Clear();
							for (int j = 0; j < jsonArray2.Count; j++)
							{
								JsonArray jsonArray3 = (JsonArray)jsonArray2[j];
								GClass41 gClass2 = new GClass41
								{
									double_0 = double.Parse((string)jsonArray3[0]),
									double_1 = double.Parse((string)jsonArray3[1]),
									string_0 = j.ToString()
								};
								gClass.gclass21_0.list_1.Add(gClass2);
								if (j == 0)
								{
									gClass.double_5 = gClass2.double_0;
									gClass.double_7 = gClass2.double_1;
								}
							}
							gClass.dateTime_1 = DateTime.Now;
						}
						else if (name.ToString() == Class439.smethod_0(-435384022))
						{
							gClass.gclass21_0.list_0.Clear();
							for (int k = 0; k < jsonArray2.Count; k++)
							{
								JsonArray jsonArray4 = (JsonArray)jsonArray2[k];
								GClass41 gClass3 = new GClass41
								{
									double_0 = double.Parse((string)jsonArray4[0]),
									double_1 = double.Parse((string)jsonArray4[1]),
									string_0 = k.ToString()
								};
								gClass.gclass21_0.list_0.Add(gClass3);
								if (k == 0)
								{
									gClass.double_4 = gClass3.double_0;
									gClass.double_6 = gClass3.double_1;
								}
							}
							gClass.dateTime_0 = DateTime.Now;
						}
						else if (name.ToString() == Class439.smethod_0(-435392347))
						{
							for (int l = 0; l < jsonArray2.Count; l++)
							{
								JsonArray obj = (JsonArray)jsonArray2[l];
								double num = double.Parse((string)obj[0]);
								double double_ = double.Parse((string)obj[1]);
								GClass41 gclass41_ = new GClass41
								{
									double_0 = num,
									double_1 = double_
								};
								gClass.gclass21_0.method_6(gclass41_, 1, gClass.double_1);
							}
						}
						else if (name.ToString() == Class439.smethod_0(-435392323))
						{
							for (int m = 0; m < jsonArray2.Count; m++)
							{
								JsonArray obj2 = (JsonArray)jsonArray2[m];
								double num2 = double.Parse((string)obj2[0]);
								double double_2 = double.Parse((string)obj2[1]);
								GClass41 gclass41_2 = new GClass41
								{
									double_0 = num2,
									double_1 = double_2
								};
								gClass.gclass21_0.method_6(gclass41_2, 0, gClass.double_1);
							}
						}
					}
				}
				int count = ((gClass.gclass21_0.list_0.Count > imethod_8()) ? imethod_8() : gClass.gclass21_0.list_0.Count);
				gClass.gclass21_0.list_0 = gClass.gclass21_0.list_0.GetRange(0, count);
				count = ((gClass.gclass21_0.list_1.Count > imethod_8()) ? imethod_8() : gClass.gclass21_0.list_1.Count);
				gClass.gclass21_0.list_1 = gClass.gclass21_0.list_1.GetRange(0, count);
				if (gClass.gclass21_0.list_0.Count != 0 && gClass.gclass21_0.list_1.Count != 0 && gClass.gclass21_0.list_0[0].double_0 <= gClass.gclass21_0.list_1[0].double_0)
				{
					if (gClass.gclass21_0.list_1.Count > 0 && gClass.gclass21_0.list_0.Count > 0)
					{
						gClass.double_5 = gClass.gclass21_0.list_1[0].double_0;
						gClass.double_7 = gClass.gclass21_0.list_1[0].double_1;
						gClass.double_4 = gClass.gclass21_0.list_0[0].double_0;
						gClass.double_6 = gClass.gclass21_0.list_0[0].double_1;
						gClass.dateTime_0 = DateTime.Now;
						gClass.dateTime_1 = DateTime.Now;
						gdelegate2_0?.Invoke(this, gClass);
					}
				}
				else
				{
					gClass.gclass21_0.list_1.Clear();
					gClass.gclass21_0.list_0.Clear();
					gClass.double_4 = 0.0;
					gClass.double_6 = 0.0;
					gClass.dateTime_0 = DateTime.Now;
					gClass.double_5 = 0.0;
					gClass.double_7 = 0.0;
					gClass.dateTime_1 = DateTime.Now;
					gdelegate2_0?.Invoke(this, gClass);
					imethod_29(gClass.Name);
					imethod_28(gClass.Name);
				}
			}
		}
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435374697) + ex.StackTrace);
			imethod_25(e.Message);
		}
	}

	private void method_6(object sender, EventArgs e)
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

	private void method_7(object sender, ErrorEventArgs e)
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
		try
		{
			webSocket_0 = new WebSocket(imethod_0(), string.Empty, null, null, string.Empty, string.Empty, WebSocketVersion.None, null, SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12);
		}
		catch (Exception ex)
		{
			imethod_25(Class439.smethod_0(-435376627) + ex.Message);
			imethod_13(ConnectionStatus.BROKEN);
			if (gdelegate5_0 != null)
			{
				gdelegate5_0(this, imethod_12());
			}
		}
		webSocket_0.Opened += method_3;
		webSocket_0.Error += method_7;
		webSocket_0.Closed += method_6;
		webSocket_0.MessageReceived += method_5;
		try
		{
			webSocket_0.Open();
		}
		catch (Exception ex2)
		{
			imethod_25(Class439.smethod_0(-435375610) + ex2.Message);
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

	public GClass47 method_8(string string_6)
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
		GClass47 gClass = method_8(string_6);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			gClass.string_6 = gClass.UnicId.ToString();
			string message = Class439.smethod_0(-435384029) + gClass.string_7 + Class439.smethod_0(-435373204);
			webSocket_0.Send(message);
		}
	}

	public void imethod_29(string string_6)
	{
		GClass47 gClass = method_8(string_6);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string message = Class439.smethod_0(-435384079) + gClass.string_7 + Class439.smethod_0(-435384152);
			webSocket_0.Send(message);
		}
	}

	private void method_9()
	{
		string text = Class439.smethod_0(-435411631);
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(Class439.smethod_0(-435384164), string.Empty, null, text, string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var _, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435413282)];
			JsonArray namesArray = jsonObject.GetNamesArray();
			string empty = string.Empty;
			for (int i = 0; i < namesArray.Length; i++)
			{
				JsonObject jsonObject2 = (JsonObject)jsonObject[namesArray[i].ToString()];
				empty = namesArray[i].ToString();
				foreach (GClass47 item in imethod_14())
				{
					if (item.Name == empty)
					{
						try
						{
							item.string_7 = jsonObject2[Class439.smethod_0(-435384243)].ToString();
						}
						catch
						{
						}
					}
				}
			}
		}
		else
		{
			MessageBox.Show(Class439.smethod_0(-435384226) + string_);
		}
	}
}
