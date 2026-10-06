using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using APIConnectors;

public sealed class GClass29
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct45 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public GClass29 gclass29_0;

		private void MoveNext()
		{
			GClass29 gClass = gclass29_0;
			try
			{
				gClass.method_1(ConnectionStatus.DISCONNECTED);
				gClass.bool_0 = false;
				gClass.method_13();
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

	public string string_0 = Class439.smethod_0(-435406225);

	public int int_0 = 11222;

	private Thread thread_0;

	private Socket socket_0;

	public bool bool_0;

	private ConnectionStatus connectionStatus_0;

	private List<string> list_0 = new List<string>();

	private System.Timers.Timer timer_0;

	private GDelegate8 gdelegate8_0;

	private EventHandler<GClass24> eventHandler_0;

	public ConnectionStatus method_0()
	{
		return connectionStatus_0;
	}

	public void method_1(ConnectionStatus connectionStatus_1)
	{
		connectionStatus_0 = connectionStatus_1;
	}

	public List<string> method_2()
	{
		return list_0;
	}

	public void method_3(List<string> list_1)
	{
		list_0 = list_1;
	}

	public void method_4(GDelegate8 gdelegate8_1)
	{
		GDelegate8 gDelegate = gdelegate8_0;
		GDelegate8 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate8 value = (GDelegate8)Delegate.Combine(gDelegate2, gdelegate8_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate8_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	public void method_5(GDelegate8 gdelegate8_1)
	{
		GDelegate8 gDelegate = gdelegate8_0;
		GDelegate8 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate8 value = (GDelegate8)Delegate.Remove(gDelegate2, gdelegate8_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate8_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	public void method_6(EventHandler<GClass24> eventHandler_1)
	{
		EventHandler<GClass24> eventHandler = eventHandler_0;
		EventHandler<GClass24> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<GClass24> value = (EventHandler<GClass24>)Delegate.Combine(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	public void method_7(EventHandler<GClass24> eventHandler_1)
	{
		EventHandler<GClass24> eventHandler = eventHandler_0;
		EventHandler<GClass24> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<GClass24> value = (EventHandler<GClass24>)Delegate.Remove(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	public void method_8(string string_1)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		try
		{
			method_2().Insert(0, text + Class439.smethod_0(-435406247) + string_1);
		}
		catch
		{
		}
	}

	public void method_9()
	{
		bool_0 = false;
		method_8(Class439.smethod_0(-435406250) + string_0 + Class439.smethod_0(-435406277) + int_0 + Class439.smethod_0(-435406285));
		method_1(ConnectionStatus.CONNECTING);
		try
		{
			socket_0 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			socket_0.NoDelay = true;
			socket_0.ReceiveTimeout = 60000;
			IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(string_0), int_0);
			socket_0.Connect(remoteEP);
			if (socket_0.Connected)
			{
				bool_0 = true;
				method_1(ConnectionStatus.CONNECTED);
				gdelegate8_0?.Invoke(this, method_0());
				timer_0.Enabled = false;
				thread_0 = new Thread(method_11);
				thread_0.Start();
				method_8(Class439.smethod_0(-435406327));
			}
		}
		catch (Exception ex)
		{
			method_8(Class439.smethod_0(-435405343) + ex.ToString());
			bool_0 = false;
			method_1(ConnectionStatus.DISCONNECTED);
			gdelegate8_0?.Invoke(this, method_0());
			method_8(Class439.smethod_0(-435405346));
			if (method_0() != ConnectionStatus.DISCONNECTED)
			{
				timer_0.Enabled = true;
			}
		}
	}

	public async Task method_10()
	{
		method_1(ConnectionStatus.DISCONNECTED);
		bool_0 = false;
		method_13();
	}

	private void method_11()
	{
		Decoder decoder = Encoding.Unicode.GetDecoder();
		byte[] array = new byte[4096];
		int num = 0;
		string text = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		while (method_0() == ConnectionStatus.CONNECTED)
		{
			try
			{
				num = 0;
				stringBuilder.Clear();
				num = socket_0.Receive(array, array.Length, SocketFlags.None);
				if (num == 0)
				{
					method_8(Class439.smethod_0(-435405404));
					socket_0.Close();
					break;
				}
				if (num <= 0)
				{
					continue;
				}
				try
				{
					char[] array2 = new char[decoder.GetCharCount(array, 0, num)];
					decoder.GetChars(array, 0, num, array2, 0);
					stringBuilder.Append(array2);
					if (stringBuilder.ToString(stringBuilder.Length - GClass60.string_0.Length, GClass60.string_0.Length) != GClass60.string_0)
					{
						text += stringBuilder.ToString();
						continue;
					}
					stringBuilder.Insert(0, text);
					text = string.Empty;
				}
				catch (Exception)
				{
				}
				string[] array3 = stringBuilder.ToString().Split(new string[1] { GClass60.string_0 }, StringSplitOptions.None);
				for (int i = 0; i < array3.Length; i++)
				{
					GClass24 gClass = new GClass24();
					if (gClass.method_7(array3[i]))
					{
						eventHandler_0?.Invoke(this, gClass);
					}
				}
			}
			catch (Exception ex2)
			{
				method_8(Class439.smethod_0(-435405413) + ex2.Message);
				method_13();
				break;
			}
		}
		method_1(ConnectionStatus.DISCONNECTED);
		gdelegate8_0?.Invoke(this, method_0());
		if (method_0() != ConnectionStatus.DISCONNECTED)
		{
			timer_0.Enabled = true;
		}
		bool_0 = false;
		thread_0.Abort();
	}

	private void method_12(byte[] byte_0)
	{
	}

	public void method_13()
	{
		if (socket_0 != null)
		{
			try
			{
				socket_0.Shutdown(SocketShutdown.Receive);
				socket_0.Disconnect(reuseSocket: true);
			}
			catch (Exception)
			{
			}
		}
	}
}
