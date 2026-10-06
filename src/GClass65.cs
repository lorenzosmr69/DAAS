using System;
using System.Net.Sockets;
using System.Text;

public sealed class GClass65
{
	public TcpClient tcpClient_0;

	public int int_0;

	public bool bool_0 = true;

	public bool method_0(string string_0)
	{
		if (tcpClient_0 == null)
		{
			return false;
		}
		try
		{
			if (tcpClient_0.Client.Connected)
			{
				NetworkStream stream = tcpClient_0.GetStream();
				byte[] array = null;
				array = Encoding.ASCII.GetBytes(string_0);
				stream.Write(array, 0, array.Length);
				stream.Flush();
				return true;
			}
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}
}
