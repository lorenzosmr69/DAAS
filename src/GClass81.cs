using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Jayrock.Json;
using Jayrock.Json.Conversion;

public sealed class GClass81
{
	[StructLayout(LayoutKind.Auto)]
	private struct Struct120 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public long long_0;

		public string string_0;

		public GClass81 gclass81_0;

		private void MoveNext()
		{
			GClass81 gClass = gclass81_0;
			try
			{
				string string_ = Class439.smethod_0(-435268179) + long_0 + Class439.smethod_0(-435268164) + string_0;
				smethod_0(gClass.method_0(), Class439.smethod_0(-435268215), string_, Class439.smethod_0(-435412042), Class439.smethod_0(-435412002), string.Empty, out var _, out var _, out var _, string.Empty);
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

	public string string_0;

	private long long_0;

	public GClass81(string string_1)
	{
		string_0 = string_1;
	}

	public string method_0()
	{
		return Class439.smethod_0(-435268193) + string_0 + Class439.smethod_0(-435412735);
	}

	private string method_1()
	{
		string string_ = null;
		if (long_0 != 0L)
		{
			string_ = string.Format(Class439.smethod_0(-435268238), long_0 + 1L);
		}
		smethod_0(method_0(), Class439.smethod_0(-435268285), string_, Class439.smethod_0(-435412042), Class439.smethod_0(-435412002), string.Empty, out var string_2, out var httpStatusCode_, out var string_3, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			return string_2;
		}
		MessageBox.Show(Class439.smethod_0(-435378424) + string_3);
		return Class439.smethod_0(-435409468);
	}

	public string method_2(string string_1)
	{
		string text = method_1();
		if (text != Class439.smethod_0(-435409468))
		{
			try
			{
				JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(text))[Class439.smethod_0(-435413282)];
				for (int i = 0; i < jsonArray.Length; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[i];
					JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435405649)];
					long_0 = long.Parse(jsonObject[Class439.smethod_0(-435268272)].ToString());
					if (jsonObject2 != null && (jsonObject2[Class439.smethod_0(-435420064)] == null || jsonObject2[Class439.smethod_0(-435420064)].ToString().Contains(string_1)) && jsonObject2[Class439.smethod_0(-435268320)] != null)
					{
						return ((JsonObject)jsonObject2[Class439.smethod_0(-435268320)])[Class439.smethod_0(-435409928)].ToString();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(Class439.smethod_0(-435268289) + ex.Message);
			}
			return string.Empty;
		}
		return Class439.smethod_0(-435409468);
	}

	public async Task method_3(string string_1, long long_1)
	{
		string string_2 = Class439.smethod_0(-435268179) + long_1 + Class439.smethod_0(-435268164) + string_1;
		smethod_0(method_0(), Class439.smethod_0(-435268215), string_2, Class439.smethod_0(-435412042), Class439.smethod_0(-435412002), string.Empty, out var _, out var _, out var _, string.Empty);
	}

	private static void smethod_0(string string_1, string string_2, string string_3, string string_4, string string_5, string string_6, out string string_7, out HttpStatusCode httpStatusCode_0, out string string_8, string string_9)
	{
		string_8 = string.Empty;
		string_7 = string.Empty;
		HttpWebRequest httpWebRequest = null;
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		try
		{
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_1 + string_2);
			httpWebRequest.Method = string_4;
			httpWebRequest.KeepAlive = true;
			httpWebRequest.Timeout = -1;
			if (string_9 != string.Empty)
			{
				httpWebRequest.Proxy = new WebProxy(string_9, BypassOnLocal: true);
			}
			else
			{
				httpWebRequest.Proxy = null;
			}
			httpWebRequest.ContentType = string_5;
			httpWebRequest.UserAgent = string_6;
			if (string_3 != null)
			{
				StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
				try
				{
					streamWriter.Write(string_3);
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			string_8 = ex.Message;
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			return;
		}
		try
		{
			WebResponse response = httpWebRequest.GetResponse();
			Stream responseStream = response.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream);
			string_7 = streamReader.ReadToEnd();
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
				string_8 = ex2.Message;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_7 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = ex3.Message;
		}
	}
}
