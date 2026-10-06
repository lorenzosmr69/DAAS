using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public sealed class GClass2
{
	private static TcpListener tcpListener_0;

	public int int_0 = 9036;

	public bool bool_0;

	public bool bool_1 = true;

	private TcpListener tcpListener_1;

	private TcpClient tcpClient_0;

	public List<string> list_0 = new List<string>();

	public List<string> list_1 = new List<string>();

	private List<TcpClient> list_2 = new List<TcpClient>();

	private void method_0(string string_0)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435405472));
		try
		{
			list_0.Insert(0, text + Class439.smethod_0(-435406247) + string_0);
		}
		catch
		{
		}
	}

	public bool method_1()
	{
		tcpListener_1 = new TcpListener(int_0);
		try
		{
			tcpListener_1.Start();
			bool_1 = true;
			new Thread(method_3).Start();
			method_0(Class439.smethod_0(-435405494));
		}
		catch (Exception ex)
		{
			method_0(Class439.smethod_0(-435405527) + ex.Message);
			return false;
		}
		return true;
	}

	public void method_2()
	{
		try
		{
			if (bool_1)
			{
				tcpListener_1.Stop();
				bool_1 = false;
			}
			method_0(Class439.smethod_0(-435405563));
		}
		catch (Exception ex)
		{
			method_0(Class439.smethod_0(-435405576) + ex.Message);
		}
	}

	private void method_3()
	{
		while (bool_1)
		{
			try
			{
				tcpClient_0 = tcpListener_1.AcceptTcpClient();
				tcpClient_0.NoDelay = true;
				if (bool_0 && !tcpClient_0.Client.RemoteEndPoint.ToString().Contains(Class439.smethod_0(-435406225)))
				{
					tcpClient_0.Close();
				}
				else
				{
					list_2.Add(tcpClient_0);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	public void method_4(string string_0)
	{
		try
		{
			for (int i = 0; i < list_2.Count; i++)
			{
				TcpClient tcpClient = list_2[i];
				try
				{
					NetworkStream stream = tcpClient.GetStream();
					byte[] bytes = Encoding.Unicode.GetBytes(string_0 + GClass60.string_0);
					stream.Write(bytes, 0, bytes.Length);
					stream.Flush();
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
