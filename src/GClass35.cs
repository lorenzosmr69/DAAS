using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using Jayrock.Json;
using Jayrock.Json.Conversion;

public sealed class GClass35 : List<GClass12>
{
	[Serializable]
	private sealed class Class326
	{
		public static readonly Class326 class326_0 = new Class326();

		public static Comparison<GClass12> comparison_0;

		internal int method_0(GClass12 gclass12_0, GClass12 gclass12_1)
		{
			return gclass12_0.string_0.CompareTo(gclass12_1.string_0);
		}
	}

	public bool method_0(int int_0)
	{
		HttpWebRequest httpWebRequest = null;
		string text = string.Format(Class439.smethod_0(-435412924), int_0);
		string empty = string.Empty;
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		try
		{
			httpWebRequest = (HttpWebRequest)WebRequest.Create(Class439.smethod_0(-435412950));
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			httpWebRequest.Method = Class439.smethod_0(-435412042);
			httpWebRequest.Proxy = null;
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			httpWebRequest.ContentLength = bytes.Length;
		}
		catch (Exception)
		{
			empty = Class439.smethod_0(-435412083);
			return false;
		}
		try
		{
			if (text != null)
			{
				StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
				try
				{
					streamWriter.Write(text);
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
		}
		catch
		{
			empty = Class439.smethod_0(-435412126);
			return false;
		}
		try
		{
			HttpWebResponse obj2 = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = obj2.GetResponseStream();
			empty = new StreamReader(responseStream).ReadToEnd();
			responseStream.Close();
			obj2.Close();
		}
		catch (WebException ex2)
		{
			if (ex2.Response != null)
			{
				string text2 = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				_ = ((HttpWebResponse)ex2.Response).StatusCode;
				empty = text2;
				return false;
			}
			empty = ex2.Message;
			return false;
		}
		catch (Exception ex3)
		{
			empty = ex3.Message;
			return false;
		}
		if (empty == string.Empty)
		{
			return false;
		}
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(empty);
		if (jsonObject[Class439.smethod_0(-435412156)].ToString() != Class439.smethod_0(-435412143))
		{
			return false;
		}
		JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435412178)];
		for (int i = 0; i < jsonArray.Count; i++)
		{
			JsonArray jsonArray2 = (JsonArray)jsonArray[i];
			try
			{
				string string_ = jsonArray2[0].ToString();
				string string_2 = jsonArray2[1].ToString();
				int int_ = int.Parse(jsonArray2[2].ToString());
				Add(new GClass12(string_, string_2, int_));
			}
			catch
			{
			}
		}
		Sort(Class326.class326_0.method_0);
		return true;
	}
}
