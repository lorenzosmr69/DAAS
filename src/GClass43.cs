using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using CryptoConnectors;

public sealed class GClass43
{
	protected static string smethod_0(byte[] byte_0)
	{
		string text = string.Empty;
		foreach (byte b2 in byte_0)
		{
			text += b2.ToString(Class439.smethod_0(-435420862));
		}
		return text;
	}

	protected static string smethod_1(byte[] byte_0)
	{
		return Convert.ToBase64String(byte_0);
	}

	public static string smethod_2(string string_0, SignOutputType? nullable_0)
	{
		byte[] byte_ = SHA512.Create().ComputeHash(Encoding.ASCII.GetBytes(string_0));
		if (nullable_0 != SignOutputType.Base64)
		{
			return smethod_0(byte_);
		}
		return smethod_1(byte_);
	}

	public static string smethod_3(string string_0, string string_1, SignOutputType? nullable_0)
	{
		return BitConverter.ToString(new HMACSHA512(Encoding.ASCII.GetBytes(string_1)).ComputeHash(Encoding.ASCII.GetBytes(string_0))).Replace(Class439.smethod_0(-435405027), string.Empty);
	}

	public static byte[] smethod_4(byte[] byte_0, byte[] byte_1)
	{
		HMACSHA512 hMACSHA = new HMACSHA512(byte_1);
		try
		{
			return hMACSHA.ComputeHash(byte_0);
		}
		finally
		{
			((IDisposable)hMACSHA).Dispose();
		}
	}

	public static byte[] smethod_5(byte[] byte_0, byte[] byte_1)
	{
		HMACSHA256 hMACSHA = new HMACSHA256(byte_1);
		try
		{
			return hMACSHA.ComputeHash(byte_0);
		}
		finally
		{
			((IDisposable)hMACSHA).Dispose();
		}
	}

	public static string smethod_6(string string_0, byte[] byte_0)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(string_0);
		HMACSHA256 hMACSHA = new HMACSHA256(byte_0);
		try
		{
			return Convert.ToBase64String(hMACSHA.ComputeHash(bytes));
		}
		finally
		{
			((IDisposable)hMACSHA).Dispose();
		}
	}

	public static string smethod_7(string string_0, string string_1)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		HMACSHA512 hMACSHA = new HMACSHA512(uTF8Encoding.GetBytes(string_1));
		byte[] bytes = uTF8Encoding.GetBytes(string_0);
		return Convert.ToBase64String(hMACSHA.ComputeHash(bytes));
	}

	public static string smethod_8(string string_0, string string_1)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		HMACSHA256 hMACSHA = new HMACSHA256(uTF8Encoding.GetBytes(string_1));
		byte[] bytes = uTF8Encoding.GetBytes(string_0);
		return Convert.ToBase64String(hMACSHA.ComputeHash(bytes));
	}

	public static string smethod_9(string string_0, string string_1)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		HMACSHA256 hMACSHA = new HMACSHA256(uTF8Encoding.GetBytes(string_1));
		byte[] bytes = uTF8Encoding.GetBytes(string_0);
		return smethod_13(hMACSHA.ComputeHash(bytes));
	}

	public static string smethod_10(string string_0, string string_1)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		HMACSHA512 hMACSHA = new HMACSHA512(uTF8Encoding.GetBytes(string_1));
		byte[] bytes = uTF8Encoding.GetBytes(string_0);
		return smethod_13(hMACSHA.ComputeHash(bytes));
	}

	public static byte[] smethod_11(string string_0)
	{
		using SHA256 sHA = SHA256.Create();
		Encoding uTF = Encoding.UTF8;
		return sHA.ComputeHash(uTF.GetBytes(string_0));
	}

	public static string smethod_12(string string_0, string string_1)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		HMACSHA256 hMACSHA = new HMACSHA256(uTF8Encoding.GetBytes(string_0));
		byte[] bytes = uTF8Encoding.GetBytes(string_1);
		return smethod_13(hMACSHA.ComputeHash(bytes));
	}

	public static string smethod_13(byte[] byte_0)
	{
		StringBuilder stringBuilder = new StringBuilder(byte_0.Length * 2);
		foreach (byte b2 in byte_0)
		{
			stringBuilder.AppendFormat(Class439.smethod_0(-435389652), b2);
		}
		return stringBuilder.ToString();
	}

	public static string smethod_14(string string_0)
	{
		return string_0.Replace(Class439.smethod_0(-435412735), Class439.smethod_0(-435389639)).Replace(Class439.smethod_0(-435389641), Class439.smethod_0(-435389681)).Replace(Class439.smethod_0(-435389691), Class439.smethod_0(-435389667));
	}

	public static void smethod_15(string string_0, string string_1, string string_2, string string_3, string string_4, string string_5, out string string_6, out HttpStatusCode httpStatusCode_0, out string string_7, string string_8)
	{
		string_7 = string.Empty;
		string_6 = string.Empty;
		HttpWebRequest httpWebRequest = null;
		try
		{
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_0 + string_1);
			httpWebRequest.Method = string_3;
			httpWebRequest.KeepAlive = true;
			httpWebRequest.Timeout = -1;
			if (string_8 != string.Empty)
			{
				httpWebRequest.Proxy = new WebProxy(string_8, BypassOnLocal: true);
			}
			else
			{
				httpWebRequest.Proxy = null;
			}
			httpWebRequest.ContentType = string_4;
			httpWebRequest.UserAgent = string_5;
			if (string_2 != null)
			{
				StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
				try
				{
					streamWriter.Write(string_2);
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			string_7 = ex.Message;
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			return;
		}
		try
		{
			WebResponse response = httpWebRequest.GetResponse();
			Stream responseStream = response.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream);
			string_6 = streamReader.ReadToEnd();
			responseStream.Close();
			response.Close();
			httpStatusCode_0 = HttpStatusCode.OK;
		}
		catch (WebException ex2)
		{
			if (ex2.Response != null)
			{
				new StreamReader(ex2.Response.GetResponseStream());
				httpStatusCode_0 = ((HttpWebResponse)ex2.Response).StatusCode;
				string_7 = ex2.Message;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_6 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_7 = ex3.Message;
		}
	}

	public static string smethod_16(string string_0)
	{
		int num = string_0.IndexOf(Class439.smethod_0(-435389717));
		if (num <= 0)
		{
			return string_0;
		}
		int num2 = string_0.IndexOf(Class439.smethod_0(-435389723));
		if (num2 > 0 && num2 > num)
		{
			return string_0.Substring(num, num2 - num);
		}
		return string_0;
	}

	public static string smethod_17(string string_0, char char_0)
	{
		string[] array = string_0.Split(char_0);
		if (array.Length > 1)
		{
			return array[0];
		}
		return string_0;
	}

	public static string smethod_18(string string_0, char char_0)
	{
		string[] array = string_0.Split(char_0);
		if (array.Length > 1)
		{
			return array[1];
		}
		return string_0;
	}
}
