using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using FXCommonObjects;
using Microsoft.AspNet.SignalR.Client;
using Microsoft.CSharp.RuntimeBinder;

namespace CryptoWebSocketAPI;

public class SocketClient
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct131 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder<List<GClass69>> asyncTaskMethodBuilder_0;

		public SocketClient socketClient_0;

		public string[] string_0;

		private TaskAwaiter<List<GClass69>> taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			SocketClient socketClient = socketClient_0;
			List<GClass69> result;
			try
			{
				TaskAwaiter<List<GClass69>> awaiter;
				if (num != 0)
				{
					awaiter = socketClient.ihubProxy_0.Invoke<List<GClass69>>(Class439.smethod_0(-435381659), new object[1] { string_0 }).GetAwaiter();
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

	private static class Class562<T>
	{
		public static CallSite<Func<CallSite, Type, object, object>> callSite_0;

		public static CallSite<Action<CallSite, Action<string>, object>> callSite_1;
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct132 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public SocketClient socketClient_0;

		private void MoveNext()
		{
			SocketClient socketClient = socketClient_0;
			try
			{
				socketClient.hubConnection_0.Stop(new TimeSpan(0, 0, 1));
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

	private sealed class Class563<T>
	{
		public Action<string> action_0;

		internal void method_0(dynamic object_0)
		{
			if (Class562<T>.callSite_0 == null)
			{
				Class562<T>.callSite_0 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, Class439.smethod_0(-435381605), null, typeof(SocketClient), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
				}));
			}
			dynamic val = Class562<T>.callSite_0.Target(Class562<T>.callSite_0, typeof(DataConverter), (object)object_0);
			action_0(val);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct133 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder_0;

		public SocketClient socketClient_0;

		private TaskAwaiter taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			SocketClient socketClient = socketClient_0;
			bool result;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = socketClient.hubConnection_0.Start().GetAwaiter();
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
				result = socketClient.hubConnection_0.State == ConnectionState.Connected;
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
	private struct Struct134 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder<GClass69> asyncTaskMethodBuilder_0;

		public string string_0;

		public SocketClient socketClient_0;

		public string string_1;

		private TaskAwaiter<GClass69> taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			SocketClient socketClient = socketClient_0;
			GClass69 result;
			try
			{
				TaskAwaiter<GClass69> awaiter;
				if (num != 0)
				{
					string text = string.Format(Class439.smethod_0(-435399086), Guid.NewGuid());
					string string_ = string.Join(string.Empty, 0L, text);
					string text2 = smethod_0(string_0, string_);
					awaiter = socketClient.ihubProxy_0.Invoke<GClass69>(Class439.smethod_0(-435381610), new object[4] { string_1, 0L, text, text2 }).GetAwaiter();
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

	private string string_0;

	private HubConnection hubConnection_0;

	private IHubProxy ihubProxy_0;

	private GDelegate5 gdelegate5_0;

	public event GDelegate5 OnConnectionStatusChanged
	{
		[CompilerGenerated]
		add
		{
			GDelegate5 gDelegate = gdelegate5_0;
			GDelegate5 gDelegate2;
			do
			{
				gDelegate2 = gDelegate;
				GDelegate5 value2 = (GDelegate5)Delegate.Combine(gDelegate2, value);
				gDelegate = Interlocked.CompareExchange(ref gdelegate5_0, value2, gDelegate2);
			}
			while ((object)gDelegate != gDelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GDelegate5 gDelegate = gdelegate5_0;
			GDelegate5 gDelegate2;
			do
			{
				gDelegate2 = gDelegate;
				GDelegate5 value2 = (GDelegate5)Delegate.Remove(gDelegate2, value);
				gDelegate = Interlocked.CompareExchange(ref gdelegate5_0, value2, gDelegate2);
			}
			while ((object)gDelegate != gDelegate2);
		}
	}

	public SocketClient(string url)
	{
		string_0 = url;
		try
		{
			hubConnection_0 = new HubConnection(string_0);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
		ihubProxy_0 = hubConnection_0.CreateHubProxy(Class439.smethod_0(-435381643));
		hubConnection_0.StateChanged += method_0;
	}

	public async Task<bool> Connect()
	{
		await hubConnection_0.Start();
		return hubConnection_0.State == ConnectionState.Connected;
	}

	public async Task Disconnect()
	{
		hubConnection_0.Stop(new TimeSpan(0, 0, 1));
	}

	private void method_0(StateChange stateChange_0)
	{
		if (stateChange_0.NewState == ConnectionState.Disconnected)
		{
			gdelegate5_0(this, ConnectionStatus.BROKEN);
		}
		if (stateChange_0.NewState == ConnectionState.Connected)
		{
			gdelegate5_0(this, ConnectionStatus.CONNECTED);
		}
	}

	public bool Disconnected()
	{
		return hubConnection_0.State == ConnectionState.Disconnected;
	}

	public async Task<GClass69> Authenticate(string apiKey, string apiKeySecret)
	{
		string text = string.Format(Class439.smethod_0(-435399086), Guid.NewGuid());
		string string_ = string.Join(string.Empty, 0L, text);
		string text2 = smethod_0(apiKeySecret, string_);
		return await ihubProxy_0.Invoke<GClass69>(Class439.smethod_0(-435381610), new object[4] { apiKey, 0L, text, text2 });
	}

	public IDisposable AddMessageHandler<Tmessage>(string messageName, Action<string> handler)
	{
		Class563<Tmessage> @class = new Class563<Tmessage>();
		@class.action_0 = handler;
		return ihubProxy_0.On(messageName, new Action<object>(@class.method_0));
	}

	public void SetHeartbeatHandler(Action handler)
	{
		ihubProxy_0.On(Class439.smethod_0(-435372767), handler);
	}

	public void SetAuthExpiringHandler(Action handler)
	{
		ihubProxy_0.On(Class439.smethod_0(-435381694), handler);
	}

	private static string smethod_0(string string_1, string string_2)
	{
		return BitConverter.ToString(new HMACSHA512(Encoding.ASCII.GetBytes(string_1)).ComputeHash(Encoding.ASCII.GetBytes(string_2))).Replace(Class439.smethod_0(-435405027), string.Empty);
	}

	public async Task<List<GClass69>> Subscribe(string[] channels)
	{
		return await ihubProxy_0.Invoke<List<GClass69>>(Class439.smethod_0(-435381659), new object[1] { channels });
	}
}
