using System;
using System.IO;
using System.Net;
using System.Text;
using System.Windows.Forms;

internal sealed class Class283
{
	private static long smethod_0(string string_0)
	{
		long result = -1L;
		WebRequest webRequest = WebRequest.Create(string_0);
		webRequest.Method = Class439.smethod_0(-435282990);
		using (WebResponse webResponse = webRequest.GetResponse())
		{
			if (long.TryParse(webResponse.Headers.Get(Class439.smethod_0(-435283031)), out var result2))
			{
				result = result2;
			}
		}
		return result;
	}

	public static bool smethod_1(string string_0, string string_1, string string_2)
	{
		Cursor.Current = Cursors.WaitCursor;
		try
		{
			long num = 0L;
			if (File.Exists(string_0))
			{
				num = File.ReadAllBytes(string_0).Length;
			}
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			long num2 = smethod_0(string_1);
			if (num != num2)
			{
				byte[] buffer = new WebClient().DownloadData(string_1);
				BinaryWriter binaryWriter = new BinaryWriter(File.Open(string_0, FileMode.Create));
				try
				{
					binaryWriter.Write(buffer);
					binaryWriter.Close();
				}
				finally
				{
					((IDisposable)binaryWriter).Dispose();
				}
			}
		}
		catch (Exception)
		{
			Cursor.Current = Cursors.Default;
			if (string_2 == string.Empty)
			{
				MessageBox.Show(Class439.smethod_0(-435283022));
			}
			else
			{
				MessageBox.Show(string_2);
			}
			return false;
		}
		Cursor.Current = Cursors.Default;
		return true;
	}

	public static string smethod_2(string string_0, string string_1)
	{
		Cursor.Current = Cursors.WaitCursor;
		string empty = string.Empty;
		try
		{
			byte[] bytes = new WebClient().DownloadData(string_0);
			empty = Encoding.ASCII.GetString(bytes);
		}
		catch (Exception)
		{
			MessageBox.Show(string_1);
			empty = string.Empty;
		}
		Cursor.Current = Cursors.Default;
		return empty;
	}
}
