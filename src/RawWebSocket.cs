using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text;

// Minimal WebSocket client (RFC 6455) with full control over the handshake headers. ClientWebSocket on .NET Framework
// refuses a User-Agent header, and the DXtrade web platform is talked to like the browser does (Origin, Cookie,
// User-Agent). Receive() is called by one reader thread; Send() may be called from any thread; Close() from any thread
// makes a blocked Receive() throw.
internal sealed class RawWebSocket : IDisposable
{
	public const int OpText = 1;

	public const int OpBinary = 2;

	public const int OpClose = 8;

	public const int OpPing = 9;

	public const int OpPong = 10;

	private readonly NetConnection conn;

	private readonly object sendLock = new object();

	private readonly Random rnd = new Random();

	private bool closed;

	private RawWebSocket(NetConnection c)
	{
		conn = c;
	}

	public static RawWebSocket Connect(string url, IDictionary<string, string> headers, int timeoutMs, string userAgent)
	{
		Uri u = new Uri(url);
		bool tls = u.Scheme == "wss" || u.Scheme == "https";
		int port = u.IsDefaultPort ? (tls ? 443 : 80) : u.Port;
		NetConnection c = new NetConnection(u.Host, port, tls, timeoutMs);
		try
		{
			byte[] keyBytes = new byte[16];
			using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
			{
				rng.GetBytes(keyBytes);
			}
			StringBuilder sb = new StringBuilder();
			sb.Append("GET ").Append(u.PathAndQuery).Append(" HTTP/1.1\r\n");
			sb.Append("Host: ").Append(port == (tls ? 443 : 80) ? u.Host : (u.Host + ":" + port.ToString(CultureInfo.InvariantCulture))).Append("\r\n");
			sb.Append("Upgrade: websocket\r\nConnection: Upgrade\r\n");
			sb.Append("Sec-WebSocket-Key: ").Append(Convert.ToBase64String(keyBytes)).Append("\r\n");
			sb.Append("Sec-WebSocket-Version: 13\r\n");
			if (!string.IsNullOrEmpty(userAgent))
			{
				sb.Append("User-Agent: ").Append(userAgent).Append("\r\n");
			}
			if (headers != null)
			{
				foreach (KeyValuePair<string, string> h in headers)
				{
					if (!string.IsNullOrEmpty(h.Value))
					{
						sb.Append(h.Key).Append(": ").Append(h.Value).Append("\r\n");
					}
				}
			}
			sb.Append("\r\n");
			byte[] req = Encoding.ASCII.GetBytes(sb.ToString());
			c.Write(req, 0, req.Length);
			string status = c.ReadLine() ?? string.Empty;
			while (true)
			{
				string line = c.ReadLine();
				if (line == null || line.Length == 0)
				{
					break;
				}
			}
			if (status.IndexOf(" 101", StringComparison.Ordinal) < 0)
			{
				throw new WebSocketRefusedException(status);
			}
			c.SetTimeout(System.Threading.Timeout.Infinite);
			return new RawWebSocket(c);
		}
		catch
		{
			c.Dispose();
			throw;
		}
	}

	// Reads one complete message (fragments joined). Control frames are returned as they come.
	public byte[] Receive(out int opcode)
	{
		int first = -1;
		MemoryStream parts = null;
		byte[] head = new byte[2];
		while (true)
		{
			conn.ReadExact(head, 0, 2);
			bool fin = (head[0] & 0x80) != 0;
			int op = head[0] & 0x0F;
			bool masked = (head[1] & 0x80) != 0;
			long n = head[1] & 0x7F;
			if (n == 126)
			{
				byte[] e = conn.ReadExact(2);
				n = (e[0] << 8) | e[1];
			}
			else if (n == 127)
			{
				byte[] e = conn.ReadExact(8);
				n = 0L;
				for (int i = 0; i < 8; i++)
				{
					n = (n << 8) | e[i];
				}
			}
			if (n > 64L * 1024 * 1024)
			{
				throw new IOException("websocket message too large (" + n + " bytes)");
			}
			byte[] mask = masked ? conn.ReadExact(4) : null;
			byte[] data = (n == 0L) ? new byte[0] : conn.ReadExact((int)n);
			if (mask != null)
			{
				for (int i = 0; i < data.Length; i++)
				{
					data[i] ^= mask[i & 3];
				}
			}
			if (op >= 8)
			{
				opcode = op;
				return data;
			}
			if (op != 0)
			{
				first = op;
			}
			if (fin && parts == null)
			{
				opcode = first;
				return data;
			}
			if (parts == null)
			{
				parts = new MemoryStream();
			}
			parts.Write(data, 0, data.Length);
			if (fin)
			{
				opcode = first;
				return parts.ToArray();
			}
		}
	}

	public void Send(byte[] payload, int opcode = OpBinary)
	{
		int n = payload.Length;
		int headLen = 2 + ((n < 126) ? 0 : ((n < 65536) ? 2 : 8)) + 4;
		byte[] frame = new byte[headLen + n];
		frame[0] = (byte)(0x80 | opcode);
		int p = 2;
		if (n < 126)
		{
			frame[1] = (byte)(0x80 | n);
		}
		else if (n < 65536)
		{
			frame[1] = 0xFE;
			frame[2] = (byte)(n >> 8);
			frame[3] = (byte)n;
			p = 4;
		}
		else
		{
			frame[1] = 0xFF;
			for (int i = 0; i < 8; i++)
			{
				frame[2 + i] = (byte)((long)n >> (56 - 8 * i));
			}
			p = 10;
		}
		byte[] mask = new byte[4];
		lock (rnd)
		{
			rnd.NextBytes(mask);
		}
		Buffer.BlockCopy(mask, 0, frame, p, 4);
		p += 4;
		for (int i = 0; i < n; i++)
		{
			frame[p + i] = (byte)(payload[i] ^ mask[i & 3]);
		}
		lock (sendLock)
		{
			if (closed)
			{
				throw new IOException("websocket closed");
			}
			conn.Write(frame, 0, frame.Length);
		}
	}

	public void Close()
	{
		lock (sendLock)
		{
			if (closed)
			{
				return;
			}
			closed = true;
		}
		conn.Dispose();
	}

	public void Dispose()
	{
		Close();
	}
}

internal sealed class WebSocketRefusedException : IOException
{
	public string StatusLine { get; }

	public WebSocketRefusedException(string status)
		: base("websocket refused by the server: " + status)
	{
		StatusLine = status;
	}
}

// One TCP (optionally TLS) connection with its own read buffer. Nagle is off so small frames leave at once.
internal sealed class NetConnection : IDisposable
{
	private TcpClient tcp;

	private Stream stream;

	private readonly byte[] buf = new byte[64 * 1024];

	private int pos;

	private int len;

	public NetConnection(string host, int port, bool tls, int timeoutMs)
	{
		// SslProtocols.None = the best protocol the operating system offers. Asking for TLS 1.3 explicitly breaks on
		// Windows versions without it (Windows Server 2016), so TLS 1.2 is only forced as a second attempt.
		SslProtocols[] attempts = tls ? new SslProtocols[2] { SslProtocols.None, SslProtocols.Tls12 } : new SslProtocols[1] { SslProtocols.None };
		for (int i = 0; ; i++)
		{
			try
			{
				Open(host, port, tls, timeoutMs, attempts[i]);
				break;
			}
			catch (Exception ex) when (tls && i + 1 < attempts.Length && (ex is AuthenticationException || ex is ArgumentException || ex is NotSupportedException || ex is System.ComponentModel.Win32Exception))
			{
				Dispose();
			}
		}
		SetTimeout(timeoutMs);
	}

	private void Open(string host, int port, bool tls, int timeoutMs, SslProtocols protocols)
	{
		tcp = new TcpClient(AddressFamily.InterNetwork);
		tcp.NoDelay = true;
		tcp.ReceiveBufferSize = 256 * 1024;
		IAsyncResult ar = tcp.BeginConnect(host, port, null, null);
		if (!ar.AsyncWaitHandle.WaitOne(timeoutMs))
		{
			try
			{
				tcp.Close();
			}
			catch
			{
			}
			throw new IOException("connection to " + host + ":" + port + " timed out");
		}
		tcp.EndConnect(ar);
		Stream s = tcp.GetStream();
		if (tls)
		{
			SslStream ssl = new SslStream(s, false);
			ssl.ReadTimeout = timeoutMs;
			ssl.WriteTimeout = timeoutMs;
			ssl.AuthenticateAsClient(host, null, protocols, false);
			s = ssl;
		}
		stream = s;
	}

	public void SetTimeout(int ms)
	{
		// Sockets use 0 for "no timeout", streams use Timeout.Infinite (-1).
		tcp.ReceiveTimeout = (ms < 0) ? 0 : ms;
		tcp.SendTimeout = (ms < 0) ? 0 : ms;
		try
		{
			stream.ReadTimeout = ms;
			stream.WriteTimeout = ms;
		}
		catch (InvalidOperationException)
		{
		}
	}

	public void Write(byte[] data, int offset, int count)
	{
		stream.Write(data, offset, count);
		stream.Flush();
	}

	private bool Fill()
	{
		if (pos > 0 && pos == len)
		{
			pos = (len = 0);
		}
		if (len == buf.Length)
		{
			if (pos == 0)
			{
				throw new IOException("header line too long");
			}
			Buffer.BlockCopy(buf, pos, buf, 0, len - pos);
			len -= pos;
			pos = 0;
		}
		int n = stream.Read(buf, len, buf.Length - len);
		if (n <= 0)
		{
			return false;
		}
		len += n;
		return true;
	}

	// One CRLF-terminated line without the CRLF; null at end of stream.
	public string ReadLine()
	{
		int searched = 0;
		while (true)
		{
			for (int i = pos + searched; i < len; i++)
			{
				if (buf[i] == (byte)'\n')
				{
					int end = i;
					if (end > pos && buf[end - 1] == (byte)'\r')
					{
						end--;
					}
					string s = Encoding.ASCII.GetString(buf, pos, end - pos);
					pos = i + 1;
					return s;
				}
			}
			searched = len - pos;
			if (!Fill())
			{
				return null;
			}
		}
	}

	public void ReadExact(byte[] dst, int offset, int count)
	{
		while (count > 0)
		{
			if (pos == len && !Fill())
			{
				throw new EndOfStreamException("connection closed by the server");
			}
			int n = Math.Min(count, len - pos);
			Buffer.BlockCopy(buf, pos, dst, offset, n);
			pos += n;
			offset += n;
			count -= n;
		}
	}

	public byte[] ReadExact(int count)
	{
		byte[] b = new byte[count];
		ReadExact(b, 0, count);
		return b;
	}

	public void Dispose()
	{
		try
		{
			stream?.Dispose();
		}
		catch
		{
		}
		try
		{
			tcp?.Close();
		}
		catch
		{
		}
	}
}
