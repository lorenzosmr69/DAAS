using System;
using System.Diagnostics;
using System.IO;
using System.Net.Security;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsyncHelper;

public class AsyncTcpClient : IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct127 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public AsyncTcpClient asyncTcpClient_0;

		private YieldAwaitable.YieldAwaiter yieldAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			AsyncTcpClient asyncTcpClient = asyncTcpClient_0;
			try
			{
				YieldAwaitable.YieldAwaiter awaiter;
				if (num != 0)
				{
					awaiter = Task.Yield().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = 0;
						int_0 = 0;
						yieldAwaiter_0 = awaiter;
						asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = yieldAwaiter_0;
					yieldAwaiter_0 = default(YieldAwaitable.YieldAwaiter);
					num = -1;
					int_0 = -1;
				}
				awaiter.GetResult();
				asyncTcpClient.Close();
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
	private struct Struct128 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder_0;

		public AsyncTcpClient asyncTcpClient_0;

		public byte[] byte_0;

		public CancellationToken cancellationToken_0;

		private TaskAwaiter taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			AsyncTcpClient asyncTcpClient = asyncTcpClient_0;
			bool result;
			try
			{
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = taskAwaiter_0;
							taskAwaiter_0 = default(TaskAwaiter);
							num = -1;
							int_0 = -1;
							goto IL_00eb;
						}
						awaiter = asyncTcpClient.stream.WriteAsync(byte_0, 0, byte_0.Length, cancellationToken_0).GetAwaiter();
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
					awaiter = asyncTcpClient.stream.FlushAsync(cancellationToken_0).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = 1;
						int_0 = 1;
						taskAwaiter_0 = awaiter;
						asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00eb;
					IL_00eb:
					awaiter.GetResult();
				}
				catch (Exception ex)
				{
					EventHandler onDisconnected = asyncTcpClient.OnDisconnected;
					if (ex.InnerException != null && ex.InnerException is ObjectDisposedException)
					{
						Console.WriteLine(Class439.smethod_0(-435404883));
					}
					else
					{
						onDisconnected?.Invoke(asyncTcpClient, EventArgs.Empty);
					}
					result = false;
					goto end_IL_000e;
				}
				result = true;
				end_IL_000e:;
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

	[Serializable]
	private sealed class Class561
	{
		public static readonly Class561 class561_0 = new Class561();

		public static RemoteCertificateValidationCallback remoteCertificateValidationCallback_0;

		// FIX over SSL: the server certificate must be valid for the host (it used to accept any certificate,
		// so anyone on the network path could read the FIX logon and change orders). For a broker whose
		// certificate does not validate (self-signed, connecting by IP), DAAS_FIX_INSECURE_TLS=1 restores
		// the old behaviour knowingly.
		internal bool method_0(object object_0, X509Certificate x509Certificate_0, X509Chain x509Chain_0, SslPolicyErrors sslPolicyErrors_0)
		{
			if (sslPolicyErrors_0 == SslPolicyErrors.None)
			{
				return true;
			}
			if (Environment.GetEnvironmentVariable("DAAS_FIX_INSECURE_TLS") == "1")
			{
				Trace.WriteLine("FIX TLS: certificate not valid (" + sslPolicyErrors_0 + "), accepted because DAAS_FIX_INSECURE_TLS=1");
				return true;
			}
			Trace.WriteLine("FIX TLS: certificate refused (" + sslPolicyErrors_0 + ", subject " + (x509Certificate_0?.Subject ?? "none") + "). Set DAAS_FIX_INSECURE_TLS=1 only if the broker uses a self-signed certificate.");
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct Struct129 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public AsyncTcpClient asyncTcpClient_0;

		public CancellationToken cancellationToken_0;

		public string string_0;

		public int int_1;

		public bool bool_0;

		public SslProtocols sslProtocols_0;

		private TaskAwaiter taskAwaiter_0;

		private SslStream sslStream_0;

		private void MoveNext()
		{
			int num = int_0;
			AsyncTcpClient asyncTcpClient = asyncTcpClient_0;
			try
			{
				try
				{
					TaskAwaiter awaiter;
					switch (num)
					{
					default:
						asyncTcpClient.tcpClient = new TcpClient();
						asyncTcpClient.tcpClient.NoDelay = true;
						asyncTcpClient.tcpClient.Client.NoDelay = true;
						asyncTcpClient.tcpClient.Client.ReceiveTimeout = 0;
						asyncTcpClient.tcpClient.Client.Poll(100, SelectMode.SelectRead);
						cancellationToken_0.ThrowIfCancellationRequested();
						awaiter = asyncTcpClient.tcpClient.ConnectAsync(string_0, int_1).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = 0;
							int_0 = 0;
							taskAwaiter_0 = awaiter;
							asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00e5;
					case 0:
						awaiter = taskAwaiter_0;
						taskAwaiter_0 = default(TaskAwaiter);
						num = -1;
						int_0 = -1;
						goto IL_00e5;
					case 1:
						awaiter = taskAwaiter_0;
						taskAwaiter_0 = default(TaskAwaiter);
						num = -1;
						int_0 = -1;
						goto IL_0147;
					case 2:
						awaiter = taskAwaiter_0;
						taskAwaiter_0 = default(TaskAwaiter);
						num = -1;
						int_0 = -1;
						goto IL_01ba;
					case 3:
						awaiter = taskAwaiter_0;
						taskAwaiter_0 = default(TaskAwaiter);
						num = -1;
						int_0 = -1;
						goto IL_0265;
					case 4:
						{
							awaiter = taskAwaiter_0;
							taskAwaiter_0 = default(TaskAwaiter);
							num = -1;
							int_0 = -1;
							break;
						}
						IL_0265:
						awaiter.GetResult();
						asyncTcpClient.stream = sslStream_0;
						awaiter = asyncTcpClient.CloseIfCanceled(cancellationToken_0).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = 4;
							int_0 = 4;
							taskAwaiter_0 = awaiter;
							asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						break;
						IL_00e5:
						awaiter.GetResult();
						awaiter = asyncTcpClient.CloseIfCanceled(cancellationToken_0).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = 1;
							int_0 = 1;
							taskAwaiter_0 = awaiter;
							asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0147;
						IL_01ba:
						awaiter.GetResult();
						if (bool_0)
						{
							sslStream_0 = new SslStream(asyncTcpClient.stream, leaveInnerStreamOpen: false, Class561.class561_0.method_0, null);
							awaiter = sslStream_0.AuthenticateAsClientAsync(string_0, null, sslProtocols_0, checkCertificateRevocation: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = 3;
								int_0 = 3;
								taskAwaiter_0 = awaiter;
								asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0265;
						}
						goto end_IL_000e;
						IL_0147:
						awaiter.GetResult();
						asyncTcpClient.stream = asyncTcpClient.tcpClient.GetStream();
						awaiter = asyncTcpClient.CloseIfCanceled(cancellationToken_0).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = 2;
							int_0 = 2;
							taskAwaiter_0 = awaiter;
							asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01ba;
					}
					awaiter.GetResult();
					sslStream_0 = null;
					end_IL_000e:;
				}
				catch (Exception)
				{
					asyncTcpClient.CloseIfCanceled(cancellationToken_0).Wait();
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
	private struct Struct130 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public CancellationToken cancellationToken_0;

		public AsyncTcpClient asyncTcpClient_0;

		public Action action_0;

		private TaskAwaiter taskAwaiter_0;

		private void MoveNext()
		{
			int num = int_0;
			AsyncTcpClient asyncTcpClient = asyncTcpClient_0;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = taskAwaiter_0;
					taskAwaiter_0 = default(TaskAwaiter);
					num = -1;
					int_0 = -1;
					goto IL_006f;
				}
				if (cancellationToken_0.IsCancellationRequested)
				{
					awaiter = asyncTcpClient.CloseAsync().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = 0;
						int_0 = 0;
						taskAwaiter_0 = awaiter;
						asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_006f;
				}
				goto end_IL_000e;
				IL_006f:
				awaiter.GetResult();
				if (action_0 != null)
				{
					action_0();
				}
				cancellationToken_0.ThrowIfCancellationRequested();
				end_IL_000e:;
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

	private TcpClient tcpClient;

	private Stream stream;

	private int minBufferSize = 8192;

	private int maxBufferSize = 15728640;

	private int bufferSize = 4096;

	private bool disposed;

	private int BufferSize
	{
		get
		{
			return bufferSize;
		}
		set
		{
			bufferSize = value;
			if (tcpClient != null)
			{
				tcpClient.ReceiveBufferSize = value;
			}
		}
	}

	public bool IsReceiving { get; set; }

	public int MinBufferSize
	{
		get
		{
			return minBufferSize;
		}
		set
		{
			minBufferSize = value;
		}
	}

	public int MaxBufferSize
	{
		get
		{
			return maxBufferSize;
		}
		set
		{
			maxBufferSize = value;
		}
	}

	public int SendBufferSize
	{
		get
		{
			if (tcpClient != null)
			{
				return tcpClient.SendBufferSize;
			}
			return 0;
		}
		set
		{
			if (tcpClient != null)
			{
				tcpClient.SendBufferSize = value;
			}
		}
	}

	public bool IsConnected
	{
		get
		{
			if (tcpClient != null)
			{
				return tcpClient.Connected;
			}
			return false;
		}
	}

	public event EventHandler<byte[]> OnDataReceived;

	public event EventHandler<string> OnMessageReceived;

	public event EventHandler OnDisconnected;

	public async Task<bool> SendAsync(byte[] data, CancellationToken token = default(CancellationToken))
	{
		try
		{
			await stream.WriteAsync(data, 0, data.Length, token);
			await stream.FlushAsync(token);
		}
		catch (Exception ex)
		{
			EventHandler onDisconnected = this.OnDisconnected;
			if (ex.InnerException != null && ex.InnerException is ObjectDisposedException)
			{
				Console.WriteLine(Class439.smethod_0(-435404883));
			}
			else
			{
				onDisconnected?.Invoke(this, EventArgs.Empty);
			}
			return false;
		}
		return true;
	}

	public bool Send(byte[] data)
	{
		if (stream == null)
		{
			return false;
		}
		try
		{
			stream.Write(data, 0, data.Length);
			stream.Flush();
		}
		catch (Exception ex)
		{
			EventHandler onDisconnected = this.OnDisconnected;
			if (ex.InnerException != null && ex.InnerException is ObjectDisposedException)
			{
				Console.WriteLine(Class439.smethod_0(-435404883));
			}
			else
			{
				onDisconnected?.Invoke(this, EventArgs.Empty);
			}
			return false;
		}
		return true;
	}

	public async Task ConnectAsync(string host, int port, bool ssl = false, SslProtocols EnabledSslProtocols = (SslProtocols)16368, CancellationToken cancellationToken = default(CancellationToken))
	{
		try
		{
			tcpClient = new TcpClient();
			tcpClient.NoDelay = true;
			tcpClient.Client.NoDelay = true;
			tcpClient.Client.ReceiveTimeout = 0;
			tcpClient.Client.Poll(100, SelectMode.SelectRead);
			cancellationToken.ThrowIfCancellationRequested();
			await tcpClient.ConnectAsync(host, port);
			await CloseIfCanceled(cancellationToken);
			stream = tcpClient.GetStream();
			await CloseIfCanceled(cancellationToken);
			if (ssl)
			{
				SslStream sslStream = new SslStream(stream, leaveInnerStreamOpen: false, Class561.class561_0.method_0, null);
				await sslStream.AuthenticateAsClientAsync(host, null, EnabledSslProtocols, checkCertificateRevocation: false);
				stream = sslStream;
				await CloseIfCanceled(cancellationToken);
			}
		}
		catch (Exception)
		{
			CloseIfCanceled(cancellationToken).Wait();
		}
	}

	public void ReadData()
	{
		Decoder decoder = Encoding.ASCII.GetDecoder();
		try
		{
			if (IsConnected && !IsReceiving)
			{
				IsReceiving = true;
				byte[] array = new byte[bufferSize];
				string text = string.Empty;
				string text2 = Class439.smethod_0(-435404926);
				StringBuilder stringBuilder = new StringBuilder();
				while (IsConnected)
				{
					int num = 0;
					stringBuilder.Clear();
					num = stream.Read(array, 0, array.Length);
					if (num <= 0)
					{
						break;
					}
					try
					{
						char[] array2 = new char[decoder.GetCharCount(array, 0, num)];
						decoder.GetChars(array, 0, num, array2, 0);
						stringBuilder.Append(array2);
						if (stringBuilder.ToString(stringBuilder.Length - 8, 4) != text2)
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
					this.OnMessageReceived?.Invoke(this, stringBuilder.ToString());
					Array.Clear(array, 0, array.Length);
				}
				return;
			}
			throw new InvalidOperationException();
		}
		catch (ObjectDisposedException)
		{
			Console.WriteLine(Class439.smethod_0(-435404903));
		}
		catch (InvalidOperationException)
		{
		}
		catch (IOException ex4)
		{
			if (ex4.InnerException != null && ex4.InnerException is ObjectDisposedException)
			{
				Console.WriteLine(Class439.smethod_0(-435404883));
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			IsReceiving = false;
			this.OnDisconnected?.Invoke(this, EventArgs.Empty);
		}
	}

	public async Task CloseAsync()
	{
		await Task.Yield();
		Close();
	}

	public void Close()
	{
		if (tcpClient != null)
		{
			tcpClient.Close();
			tcpClient = null;
		}
		if (stream != null)
		{
			stream.Dispose();
			stream = null;
		}
	}

	private async Task CloseIfCanceled(CancellationToken token, Action onClosed = null)
	{
		if (token.IsCancellationRequested)
		{
			await CloseAsync();
			onClosed?.Invoke();
			token.ThrowIfCancellationRequested();
		}
	}

	public virtual void Dispose(bool disposing)
	{
		if (disposing && !disposed)
		{
			Close();
		}
		disposed = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
