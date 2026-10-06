using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using FXCommonObjects;
using H.Socket.IO;
using H.Socket.IO.EventsArgs;
using H.WebSockets.Args;
using H.WebSockets.Utilities;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class397 : GInterface1
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct75 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class397 class397_0;

		private TaskAwaiter<bool> taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			Class397 @class = class397_0;
			try
			{
				if (num != 0)
				{
					@class.socketIoClient_0 = new SocketIoClient();
					@class.socketIoClient_0.Connected += @class.method_7;
					@class.socketIoClient_0.Disconnected += @class.method_3;
					@class.socketIoClient_0.EventReceived += @class.method_6;
					@class.socketIoClient_0.ErrorReceived += @class.method_5;
					@class.socketIoClient_0.ExceptionOccurred += @class.method_4;
				}
				try
				{
					TaskAwaiter<bool> awaiter;
					if (num != 0)
					{
						awaiter = @class.socketIoClient_0.ConnectAsync(new Uri(@class.imethod_0()), default(CancellationToken)).GetAwaiter();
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
					awaiter.GetResult();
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

	private sealed class Class398
	{
		public string string_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return string_0.Contains(gclass47_0.Name);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct76 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public Class397 class397_0;

		private TaskAwaiter taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			Class397 @class = class397_0;
			try
			{
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = @class.socketIoClient_0.DisconnectAsync().GetAwaiter();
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
						taskAwaiter_0 = default(TaskAwaiter);
						num = -1;
						int_0 = -1;
					}
					awaiter.GetResult();
				}
				catch
				{
				}
				@class.imethod_13(ConnectionStatus.DISCONNECTED);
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

	public SessionQualifier sessionQualifier_0;

	private ConnectionStatus connectionStatus_0;

	private string string_4;

	private FXSymbolList fxsymbolList_0;

	private List<string> list_0;

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private System.Timers.Timer timer_0;

	private SocketIoClient socketIoClient_0;

	public Class397(SessionQualifier sessionQualifier_1, string string_5, string string_6)
		: this()
	{
		sessionQualifier_0 = sessionQualifier_1;
		imethod_3(string_5);
		imethod_5(string_6);
	}

	public Class397()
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
			string text = DateTime.Now.ToString(Class439.smethod_0(-435374190));
			imethod_16().Insert(0, text + Class439.smethod_0(-435406247) + string_5);
		}
		catch (Exception)
		{
		}
	}

	private void method_2()
	{
		imethod_1(Class439.smethod_0(-435373846));
	}

	public async Task imethod_26()
	{
		socketIoClient_0 = new SocketIoClient();
		socketIoClient_0.Connected += method_7;
		socketIoClient_0.Disconnected += method_3;
		socketIoClient_0.EventReceived += method_6;
		socketIoClient_0.ErrorReceived += method_5;
		socketIoClient_0.ExceptionOccurred += method_4;
		try
		{
			await socketIoClient_0.ConnectAsync(new Uri(imethod_0()), default(CancellationToken));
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

	private void method_3(object sender, WebSocketCloseEventArgs e)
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

	private void method_4(object sender, DataEventArgs<Exception> e)
	{
		foreach (GClass47 item in imethod_14())
		{
			item.gclass21_0.list_0.Clear();
			item.gclass21_0.list_1.Clear();
		}
		imethod_25(Class439.smethod_0(-435374266) + e.Value);
	}

	private void method_5(object sender, SocketIoErrorEventArgs e)
	{
		foreach (GClass47 item in imethod_14())
		{
			item.gclass21_0.list_0.Clear();
			item.gclass21_0.list_1.Clear();
		}
		imethod_25(Class439.smethod_0(-435374729) + e.Value);
	}

	private void method_6(object sender, SocketIoEventEventArgs e)
	{
		try
		{
			Class398 @class = new Class398();
			JsonArray jsonArray = (JsonArray)JsonConvert.Import(e.Value);
			JsonObject jsonObject = (JsonObject)jsonArray[1];
			@class.string_0 = jsonArray[0].ToString();
			GClass47 gClass = imethod_14().FirstOrDefault(@class.method_0);
			if (gClass == null)
			{
				return;
			}
			if (@class.string_0.Contains(Class439.smethod_0(-435373888)))
			{
				JsonArray jsonArray2 = (JsonArray)jsonObject[Class439.smethod_0(-435411765)];
				JsonArray jsonArray3 = (JsonArray)jsonObject[Class439.smethod_0(-435411770)];
				gClass.gclass21_0.list_0.Clear();
				gClass.gclass21_0.list_1.Clear();
				for (int i = 0; i < jsonArray3.Length; i++)
				{
					JsonObject jsonObject2 = (JsonObject)jsonArray3[i];
					GClass41 gClass2 = new GClass41(double.Parse(jsonObject2[Class439.smethod_0(-435410972)].ToString()), double.Parse(jsonObject2[Class439.smethod_0(-435410960)].ToString()), string.Empty);
					gClass.gclass21_0.list_0.Add(gClass2);
					if (i == 0)
					{
						gClass.double_4 = gClass2.double_0;
						gClass.double_6 = gClass2.double_1;
					}
				}
				for (int j = 0; j < jsonArray2.Length; j++)
				{
					JsonObject jsonObject3 = (JsonObject)jsonArray2[j];
					GClass41 gClass3 = new GClass41(double.Parse(jsonObject3[Class439.smethod_0(-435410972)].ToString()), double.Parse(jsonObject3[Class439.smethod_0(-435410960)].ToString()), string.Empty);
					gClass.gclass21_0.list_1.Add(gClass3);
					if (j == 0)
					{
						gClass.double_5 = gClass3.double_0;
						gClass.double_7 = gClass3.double_1;
					}
				}
				double double_ = gClass.double_4;
				double double_2 = gClass.double_5;
				double double_3 = gClass.double_7;
				double double_4 = gClass.double_6;
				if (Math.Abs(gClass.double_4 - double_) > 1E-06 || Math.Abs(gClass.double_5 - double_2) > 1E-06 || Math.Abs(gClass.double_7 - double_3) > 1E-06 || Math.Abs(gClass.double_6 - double_4) > 1E-06)
				{
					gClass.dateTime_0 = DateTime.Now;
					gClass.dateTime_1 = DateTime.Now;
					gdelegate2_0?.Invoke(this, gClass);
				}
			}
			else
			{
				if (!@class.string_0.Contains(Class439.smethod_0(-435373917)) || gClass.gclass21_0.list_0.Count == 0 || gClass.gclass21_0.list_1.Count == 0)
				{
					return;
				}
				JsonObject obj = (JsonObject)((JsonObject)jsonObject[Class439.smethod_0(-435405649)])[Class439.smethod_0(-435406093)];
				JsonArray jsonArray4 = (JsonArray)obj[Class439.smethod_0(-435392323)];
				JsonArray jsonArray5 = (JsonArray)obj[Class439.smethod_0(-435392347)];
				double double_5 = gClass.double_4;
				double double_6 = gClass.double_5;
				double double_7 = gClass.double_7;
				double double_8 = gClass.double_6;
				if (jsonArray4 != null)
				{
					for (int k = 0; k < jsonArray4.Length; k++)
					{
						JsonArray jsonArray6 = (JsonArray)jsonArray4[k];
						GClass41 gclass41_ = new GClass41(double.Parse((string)jsonArray6[0]), double.Parse((string)jsonArray6[1]), k.ToString());
						gClass.gclass21_0.method_6(gclass41_, 0, gClass.double_1);
					}
				}
				if (jsonArray5 != null)
				{
					for (int num = jsonArray5.Length - 1; num >= 0; num--)
					{
						JsonArray jsonArray7 = (JsonArray)jsonArray5[num];
						GClass41 gclass41_2 = new GClass41(double.Parse((string)jsonArray7[0]), double.Parse((string)jsonArray7[1]), num.ToString());
						gClass.gclass21_0.method_6(gclass41_2, 1, gClass.double_1);
					}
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
				if (Math.Abs(gClass.double_4 - double_5) > 1E-06 || Math.Abs(gClass.double_5 - double_6) > 1E-06 || Math.Abs(gClass.double_7 - double_7) > 1E-06 || Math.Abs(gClass.double_6 - double_8) > 1E-06)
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
			try
			{
				if (socketIoClient_0 != null)
				{
					socketIoClient_0.DisconnectAsync();
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void method_7(object sender, SocketIoEventEventArgs e)
	{
		imethod_25(Class439.smethod_0(-435405097));
		timer_0.Enabled = false;
		imethod_13(ConnectionStatus.CONNECTED);
		if (gdelegate5_0 != null)
		{
			gdelegate5_0(this, imethod_12());
		}
		for (int i = 0; i < imethod_14().Count; i++)
		{
			GClass47 gClass = imethod_14()[i];
			imethod_28(gClass.Name);
		}
	}

	public async Task imethod_27()
	{
		try
		{
			await socketIoClient_0.DisconnectAsync();
		}
		catch
		{
		}
		imethod_13(ConnectionStatus.DISCONNECTED);
		imethod_25(Class439.smethod_0(-435374618));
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

	public void imethod_28(string string_5)
	{
		GClass47 gClass = method_8(string_5);
		if (gClass != null)
		{
			gClass.gclass21_0.list_0.Clear();
			gClass.gclass21_0.list_1.Clear();
			string value = Class439.smethod_0(-435373899) + gClass.Name;
			socketIoClient_0.Emit(Class439.smethod_0(-435373931), value);
		}
	}

	public void imethod_29(string string_5)
	{
	}
}
