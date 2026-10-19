using System;
using System.IO;
using System.IO.Pipes;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Local control channel for the `daas` command-line client (cli\daas.py).
//
// A named pipe, \\.\pipe\DAAS.control (\\.\pipe\DAAS.control.<name> for a named instance, see
// InstanceSeparation), that only the Windows user running DAAS can open. Each
// connection carries one JSON request line ({"cmd": "...", ...}) and gets one JSON reply line
// ({"ok": true, "data": ...} or {"ok": false, "error": "..."}). Requests run on the WinForms UI
// thread through MainForm.Cli_Handle, exactly like Telegram commands, so they never race the app.
internal sealed class LocalControl
{
	public static readonly string PipeName = "DAAS.control" + InstanceSeparation.PipeSuffix();

	private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

	private readonly MainForm mainForm_0;

	private volatile bool running;

	// Held for the life of the accept thread (which runs until the process exits).
	private Mutex owner;

	public LocalControl(MainForm form)
	{
		mainForm_0 = form;
	}

	public void Start()
	{
		running = true;
		Thread thread = new Thread(AcceptLoop);
		thread.IsBackground = true;
		thread.Name = "LocalControl";
		thread.Start();
	}

	public void Stop()
	{
		running = false;
	}

	private static PipeSecurity Security()
	{
		PipeSecurity ps = new PipeSecurity();
		ps.AddAccessRule(new PipeAccessRule(WindowsIdentity.GetCurrent().User, PipeAccessRights.FullControl, AccessControlType.Allow));
		return ps;
	}

	private void AcceptLoop()
	{
		// Only one DAAS process may serve the pipe, or the CLI would talk to a random instance.
		// (.NET Framework has no PipeOptions.FirstPipeInstance, hence the mutex.)
		owner = new Mutex(true, "Local\\" + PipeName, out bool createdNew);
		if (!createdNew)
		{
			owner.Dispose();
			owner = null;
			return;
		}
		while (running)
		{
			NamedPipeServerStream pipe;
			try
			{
				pipe = new NamedPipeServerStream(PipeName, PipeDirection.InOut, NamedPipeServerStream.MaxAllowedServerInstances,
					PipeTransmissionMode.Byte, PipeOptions.None, 4096, 65536, Security());
			}
			catch
			{
				Thread.Sleep(1000);
				continue;
			}
			try
			{
				pipe.WaitForConnection();
			}
			catch
			{
				pipe.Dispose();
				Thread.Sleep(200);
				continue;
			}
			// Serve on its own thread so a slow client never blocks the next one.
			NamedPipeServerStream client = pipe;
			Thread worker = new Thread(() => Serve(client));
			worker.IsBackground = true;
			worker.Name = "LocalControl client";
			worker.Start();
		}
	}

	private void Serve(NamedPipeServerStream pipe)
	{
		using (pipe)
		{
			try
			{
				string line;
				using (StreamReader reader = new StreamReader(pipe, Utf8, false, 4096, leaveOpen: true))
				{
					line = reader.ReadLine();
				}
				byte[] reply = Utf8.GetBytes(Execute(line).ToString(Formatting.None) + "\n");
				pipe.Write(reply, 0, reply.Length);
				pipe.Flush();
				pipe.WaitForPipeDrain();
			}
			catch
			{
				// Client went away; nothing to do.
			}
		}
	}

	private JObject Execute(string line)
	{
		JObject request;
		try
		{
			request = JObject.Parse(line ?? string.Empty);
		}
		catch (Exception ex)
		{
			return Error("bad request: " + ex.Message);
		}
		MainForm f = mainForm_0;
		if (f == null || f.IsDisposed || !f.IsHandleCreated)
		{
			return Error("DAAS is still starting up, retry shortly");
		}
		try
		{
			string cmd = ((string)request["cmd"] ?? string.Empty).ToLowerInvariant();
			if (cmd == "update")
			{
				// Network and waiting: runs on this pipe thread; MainForm.Cli_Update invokes the UI for state.
				return f.Cli_Update(request);
			}
			if (cmd == "account" || cmd == "positions" || cmd == "history" || cmd == "tg")
			{
				// These talk to broker servers: only the snapshot runs on the UI thread.
				Func<JObject> work = (Func<JObject>)f.Invoke(new Func<Func<JObject>>(() => f.Cli_Deferred(request)));
				return work();
			}
			return (JObject)f.Invoke(new Func<JObject>(() => f.Cli_Handle(request)));
		}
		catch (Exception ex)
		{
			return Error((ex.InnerException ?? ex).Message);
		}
	}

	internal static JObject Error(string message)
	{
		return new JObject(new JProperty("ok", false), new JProperty("error", message));
	}
}
