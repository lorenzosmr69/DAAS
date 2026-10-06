using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class413 : GInterface2
{
	private sealed class Class414
	{
		public Dictionary<string, string> dictionary_0;

		internal string method_0(string string_0)
		{
			return dictionary_0[string_0];
		}
	}

	[Serializable]
	private sealed class Class415
	{
		public static readonly Class415 class415_0 = new Class415();

		public static Func<string, string> func_0;

		public static Func<string, string> func_1;

		internal string method_0(string string_0)
		{
			return string_0;
		}

		internal string method_1(string string_0)
		{
			return string_0;
		}
	}

	private SessionQualifier sessionQualifier_0;

	private string string_0;

	private string string_1;

	private string string_2;

	private int int_0;

	private bool bool_0;

	private int int_1;

	private ConnectionStatus connectionStatus_0;

	private string string_3;

	private FXSymbolList fxsymbolList_0;

	private List<string> list_0;

	private List<FXOrder> list_1;

	public object object_0 = new object();

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private DateTime dateTime_0 = new DateTime(1970, 1, 1);

	private ulong ulong_0;

	private int int_2;

	[SpecialName]
	[CompilerGenerated]
	public SessionQualifier imethod_18()
	{
		return sessionQualifier_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_19(SessionQualifier sessionQualifier_1)
	{
		sessionQualifier_0 = sessionQualifier_1;
	}

	[SpecialName]
	public string imethod_2()
	{
		return Class439.smethod_0(-435392225);
	}

	[SpecialName]
	public void imethod_3(string string_4)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_4()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_5(string string_4)
	{
		string_0 = string_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_6()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_7(string string_4)
	{
		string_1 = string_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_8()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_9(string string_4)
	{
		string_2 = string_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_10()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_11(int int_3)
	{
		int_0 = int_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool imethod_14()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_15(bool bool_1)
	{
		bool_0 = bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_0()
	{
		return int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_1(int int_3)
	{
		int_1 = int_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public ConnectionStatus imethod_16()
	{
		return connectionStatus_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_17(ConnectionStatus connectionStatus_1)
	{
		connectionStatus_0 = connectionStatus_1;
	}

	public string method_0()
	{
		return string_3;
	}

	public void method_1(string string_4)
	{
		string_3 = string_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public FXSymbolList imethod_20()
	{
		return fxsymbolList_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_21(FXSymbolList fxsymbolList_1)
	{
		fxsymbolList_0 = fxsymbolList_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<string> imethod_22()
	{
		return list_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_23(List<string> list_2)
	{
		list_0 = list_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<FXOrder> imethod_24()
	{
		return list_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_25(List<FXOrder> list_2)
	{
		list_1 = list_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_26(GDelegate2 gdelegate2_1)
	{
		GDelegate2 gDelegate = gdelegate2_0;
		GDelegate2 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate2 value = (GDelegate2)Delegate.Combine(gDelegate2, gdelegate2_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate2_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_27(GDelegate2 gdelegate2_1)
	{
		GDelegate2 gDelegate = gdelegate2_0;
		GDelegate2 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate2 value = (GDelegate2)Delegate.Remove(gDelegate2, gdelegate2_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate2_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_28(GDelegate7 gdelegate7_1)
	{
		GDelegate7 gDelegate = gdelegate7_0;
		GDelegate7 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate7 value = (GDelegate7)Delegate.Combine(gDelegate2, gdelegate7_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate7_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_29(GDelegate7 gdelegate7_1)
	{
		GDelegate7 gDelegate = gdelegate7_0;
		GDelegate7 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate7 value = (GDelegate7)Delegate.Remove(gDelegate2, gdelegate7_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate7_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_30(GDelegate5 gdelegate5_1)
	{
		GDelegate5 gDelegate = gdelegate5_0;
		GDelegate5 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate5 value = (GDelegate5)Delegate.Combine(gDelegate2, gdelegate5_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate5_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_31(GDelegate5 gdelegate5_1)
	{
		GDelegate5 gDelegate = gdelegate5_0;
		GDelegate5 gDelegate2;
		do
		{
			gDelegate2 = gDelegate;
			GDelegate5 value = (GDelegate5)Delegate.Remove(gDelegate2, gdelegate5_1);
			gDelegate = Interlocked.CompareExchange(ref gdelegate5_0, value, gDelegate2);
		}
		while ((object)gDelegate != gDelegate2);
	}

	public void imethod_43(string string_4)
	{
		try
		{
			string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
			imethod_22().Insert(0, text + Class439.smethod_0(-435406247) + string_4);
		}
		catch (Exception)
		{
		}
	}

	public void method_2()
	{
		vmethod_0(bool_1: true);
		GC.SuppressFinalize(this);
	}

	protected void vmethod_0(bool bool_1)
	{
	}

	~Class413()
	{
		vmethod_0(bool_1: false);
	}

	[SpecialName]
	public string imethod_12()
	{
		ulong_0 = (ulong)(DateTime.UtcNow - dateTime_0).TotalMilliseconds;
		return ulong_0.ToString();
	}

	[SpecialName]
	public void imethod_13(string string_4)
	{
	}

	public void imethod_32()
	{
		imethod_17(ConnectionStatus.DISCONNECTED);
		if (imethod_20() == null)
		{
			imethod_21(new FXSymbolList());
		}
		if (imethod_22() == null)
		{
			imethod_23(new List<string>());
		}
		imethod_25(new List<FXOrder>());
	}

	public void method_3(int int_3)
	{
		lock (object_0)
		{
			try
			{
				imethod_24().RemoveAt(int_3);
			}
			catch (Exception)
			{
			}
		}
	}

	public void method_4(GClass47 gclass47_0)
	{
		string empty = string.Empty;
		string text = Class439.smethod_0(-435411631);
		string text2 = imethod_2() + string.Format(Class439.smethod_0(-435392261), gclass47_0.Name, 10);
		empty = string.Empty;
		text = Class439.smethod_0(-435411631);
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(text2, empty, null, text, Class439.smethod_0(-435411665), Class439.smethod_0(-435411658), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject obj = (JsonObject)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435413282)];
				JsonArray jsonArray = (JsonArray)obj[Class439.smethod_0(-435392347)];
				JsonArray obj2 = (JsonArray)obj[Class439.smethod_0(-435392323)];
				JsonArray jsonArray2 = (JsonArray)jsonArray[0];
				JsonArray jsonArray3 = (JsonArray)obj2[0];
				double double_ = gclass47_0.double_4;
				double double_2 = gclass47_0.double_5;
				gclass47_0.double_4 = double.Parse(jsonArray3[0].ToString());
				gclass47_0.double_5 = double.Parse(jsonArray2[0].ToString());
				gclass47_0.double_6 = double.Parse(jsonArray3[1].ToString());
				gclass47_0.double_7 = double.Parse(jsonArray2[1].ToString());
				gclass47_0.dateTime_0 = DateTime.Now;
				gclass47_0.dateTime_1 = DateTime.Now;
				if ((Math.Abs(gclass47_0.double_4 - double_) > 1E-06 || Math.Abs(gclass47_0.double_5 - double_2) > 1E-06) && gdelegate2_0 != null)
				{
					gdelegate2_0(this, gclass47_0);
				}
				return;
			}
			catch (Exception ex)
			{
				imethod_43(string.Format(Class439.smethod_0(-435411747), ex.Message));
				gclass47_0.double_4 = 0.0;
				gclass47_0.double_5 = 0.0;
				return;
			}
		}
		imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, GClass43.smethod_16(string_), string_2));
	}

	public void imethod_44()
	{
		string empty = string.Empty;
		string text = Class439.smethod_0(-435411631);
		string text2 = imethod_2() + string.Format(Class439.smethod_0(-435392331));
		empty = string.Empty;
		text = Class439.smethod_0(-435411631);
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(text2, empty, null, text, Class439.smethod_0(-435411665), Class439.smethod_0(-435411658), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonArray jsonArray = (JsonArray)((JsonObject)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435413282)])[Class439.smethod_0(-435392404)];
				for (int i = 0; i < imethod_20().Count; i++)
				{
					GClass47 gClass = imethod_20()[i];
					for (int j = 0; j < jsonArray.Length; j++)
					{
						JsonObject jsonObject = (JsonObject)jsonArray[j];
						if (jsonObject[Class439.smethod_0(-435409031)].ToString() == gClass.Name)
						{
							double num = double.Parse(jsonObject[Class439.smethod_0(-435392389)].ToString());
							double num2 = double.Parse(jsonObject[Class439.smethod_0(-435392437)].ToString());
							double num3 = double.Parse(jsonObject[Class439.smethod_0(-435392421)].ToString());
							double num4 = double.Parse(jsonObject[Class439.smethod_0(-435392470)].ToString());
							if (Math.Abs(gClass.double_4 - num) > 1E-06 || Math.Abs(gClass.double_5 - num2) > 1E-06 || Math.Abs(gClass.double_7 - num4) > 1E-06 || Math.Abs(gClass.double_6 - num3) > 1E-06)
							{
								gClass.double_4 = num;
								gClass.double_5 = num2;
								gClass.double_7 = num4;
								gClass.double_6 = num3;
								gClass.dateTime_0 = DateTime.Now;
								gClass.dateTime_1 = DateTime.Now;
								gdelegate2_0?.Invoke(this, gClass);
							}
						}
					}
				}
				return;
			}
			catch (Exception ex)
			{
				imethod_43(string.Format(Class439.smethod_0(-435411747), ex.Message));
				return;
			}
		}
		imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, string_, string_2));
	}

	private Dictionary<string, string> method_5(Dictionary<string, string> dictionary_0)
	{
		Class414 @class = new Class414();
		@class.dictionary_0 = dictionary_0;
		return @class.dictionary_0.Keys.OrderBy(Class415.class415_0.method_0).ToDictionary(Class415.class415_0.method_1, @class.method_0);
	}

	private string method_6(Dictionary<string, string> dictionary_0)
	{
		if (dictionary_0 == null)
		{
			return string.Empty;
		}
		dictionary_0 = method_5(dictionary_0);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> item in dictionary_0)
		{
			stringBuilder.Append(string.Format(Class439.smethod_0(-435409282), item.Key, WebUtility.UrlEncode(item.Value)));
		}
		try
		{
			return stringBuilder.ToString().Substring(1);
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private string method_7(Dictionary<string, string> dictionary_0)
	{
		if (dictionary_0 == null)
		{
			return string.Empty;
		}
		dictionary_0 = method_5(dictionary_0);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('{');
		for (int i = 0; i < dictionary_0.Count; i++)
		{
			string format = ((i != dictionary_0.Count - 1) ? Class439.smethod_0(-435392459) : Class439.smethod_0(-435392475));
			stringBuilder.Append(string.Format(format, dictionary_0.ElementAt(i).Key, dictionary_0.ElementAt(i).Value));
		}
		stringBuilder.Append('}');
		try
		{
			return stringBuilder.ToString();
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public void method_8(string string_4, string string_5, Dictionary<string, string> dictionary_0, string string_6, out string string_7, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string_7 = string.Empty;
		string text = string.Empty;
		string empty = string.Empty;
		try
		{
			string text2 = imethod_12();
			if (string_6 == Class439.smethod_0(-435411631))
			{
				text = method_6(dictionary_0);
				text = text.Replace(Class439.smethod_0(-435392486), string.Empty);
				string_4 = string_4 + Class439.smethod_0(-435409364) + text;
			}
			else if (string_6 == Class439.smethod_0(-435412042))
			{
				text = method_7(dictionary_0);
			}
			empty = text2 + imethod_4() + Class439.smethod_0(-435392496) + text;
			string value = GClass43.smethod_13(GClass43.smethod_5(Encoding.UTF8.GetBytes(empty), Encoding.UTF8.GetBytes(imethod_6())));
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_4);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.Method = string_6;
			httpWebRequest.Proxy = null;
			if (string_6 == Class439.smethod_0(-435411631))
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			}
			else
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			}
			httpWebRequest.Headers.Add(Class439.smethod_0(-435391505), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435391504), text2);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435391525), value);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435391575), Class439.smethod_0(-435392496));
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_7 = Class439.smethod_0(-435412083);
		}
		if (string_6 == Class439.smethod_0(-435412042))
		{
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			httpWebRequest.ContentLength = bytes.Length;
			using Stream stream = httpWebRequest.GetRequestStream();
			stream.Write(bytes, 0, bytes.Length);
		}
		try
		{
			HttpWebResponse obj = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = obj.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream);
			string_7 = streamReader.ReadToEnd();
			responseStream.Close();
			obj.Close();
			httpStatusCode_0 = HttpStatusCode.OK;
		}
		catch (WebException ex2)
		{
			if (ex2.Response != null)
			{
				string text3 = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				httpStatusCode_0 = ((HttpWebResponse)ex2.Response).StatusCode;
				string_7 = text3;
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
			string_7 = ex3.Message;
		}
	}

	public void imethod_37()
	{
		string string_ = string.Empty;
		try
		{
			if (imethod_24().Count < 1)
			{
				return;
			}
			for (int i = 0; i < imethod_24().Count; i++)
			{
				FXOrder fXOrder = imethod_24()[i];
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(Class439.smethod_0(-435391562), Class439.smethod_0(-435391615));
				dictionary.Add(Class439.smethod_0(-435409031), Class439.smethod_0(-435414084) + fXOrder.Symbol + Class439.smethod_0(-435414084));
				dictionary.Add(Class439.smethod_0(-435416074), Class439.smethod_0(-435414084) + fXOrder.ExchangeOrderId + Class439.smethod_0(-435414084));
				dictionary.Add(Class439.smethod_0(-435391598), Class439.smethod_0(-435416498));
				string text = Class439.smethod_0(-435391635);
				string string_2 = imethod_2() + text;
				string_ = string.Empty;
				HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
				method_8(string_2, text, dictionary, Class439.smethod_0(-435411631), out string_, out httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)) || imethod_24().IndexOf(fXOrder) < 0)
				{
					continue;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
				if (jsonObject == null)
				{
					continue;
				}
				string text2 = jsonObject[Class439.smethod_0(-435391670)].ToString();
				jsonObject[Class439.smethod_0(-435391676)].ToString();
				if (text2 != Class439.smethod_0(-435408758))
				{
					continue;
				}
				JsonArray jsonArray = (JsonArray)((JsonObject)jsonObject[Class439.smethod_0(-435413282)])[Class439.smethod_0(-435392404)];
				if (jsonArray == null || jsonArray.Length == 0)
				{
					continue;
				}
				JsonObject jsonObject2 = (JsonObject)jsonArray[0];
				string text3 = jsonObject2[Class439.smethod_0(-435391663)].ToString();
				if (text3 == Class439.smethod_0(-435391705))
				{
					continue;
				}
				double result = 0.0;
				double.TryParse(jsonObject2[Class439.smethod_0(-435391683)].ToString(), out result);
				double result2 = 0.0;
				double.TryParse(jsonObject2[Class439.smethod_0(-435415099)].ToString(), out result2);
				if (text3 == Class439.smethod_0(-435391742) || text3 == Class439.smethod_0(-435391726))
				{
					if (result > fXOrder.FilledQty)
					{
						FXOrder fXOrder2 = new FXOrder(fXOrder);
						fXOrder2.Status = ordStatus.PARTIALY_FILLED;
						fXOrder2.Volume = result - fXOrder.FilledQty;
						fXOrder2.FillPrice = result2;
						fXOrder.FilledQty = result;
						imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), (fXOrder.Volume - fXOrder.FilledQty).ToString(Class439.smethod_0(-435411092)), string_));
						gdelegate7_0?.Invoke(this, fXOrder2);
					}
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				if (text3 == Class439.smethod_0(-435419742))
				{
					fXOrder.FillPrice = result2;
					double result3 = 0.0;
					double.TryParse(jsonObject2[Class439.smethod_0(-435416692)].ToString(), out result3);
					fXOrder.Volume = result3;
					fXOrder.FilledQty = fXOrder.Volume;
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435391748)), string_));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
			}
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435391806) + ex.Message + Class439.smethod_0(-435391789) + string_);
		}
	}

	public bool imethod_36(FXOrder fxorder_0)
	{
		return false;
	}

	public bool imethod_35(FXOrder fxorder_0)
	{
		return false;
	}

	public bool imethod_33(FXOrder fxorder_0)
	{
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text = Class439.smethod_0(-435391872);
		string string_ = imethod_2() + text;
		dictionary.Add(Class439.smethod_0(-435391562), Class439.smethod_0(-435391615));
		string text2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435419822) : Class439.smethod_0(-435419836));
		dictionary.Add(Class439.smethod_0(-435391893), Class439.smethod_0(-435414084) + text2 + Class439.smethod_0(-435414084));
		dictionary.Add(Class439.smethod_0(-435409031), Class439.smethod_0(-435414084) + fxorder_0.Symbol + Class439.smethod_0(-435414084));
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		if (fxorder_0.Margin == 1)
		{
			dictionary.Add(Class439.smethod_0(-435391898), Class439.smethod_0(-435416498));
		}
		string text3 = Class439.smethod_0(-435419863);
		string text4 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435410750));
		double volume = fxorder_0.Volume;
		string text5 = Class439.smethod_0(-435410628);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text3 = Class439.smethod_0(-435419889);
			text4 = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410750));
			text5 = fxorder_0.TimeInForce.ToString();
		}
		dictionary.Add(Class439.smethod_0(-435391881), Class439.smethod_0(-435414084) + text3 + Class439.smethod_0(-435414084));
		dictionary.Add(Class439.smethod_0(-435416692), Class439.smethod_0(-435414084) + volume.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435414084));
		dictionary.Add(Class439.smethod_0(-435391929), Class439.smethod_0(-435414084) + text5 + Class439.smethod_0(-435414084));
		if (fxorder_0.Closing)
		{
			dictionary.Add(Class439.smethod_0(-435391915), Class439.smethod_0(-435391942));
			dictionary.Add(Class439.smethod_0(-435391951), (fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435416498) : Class439.smethod_0(-435416458));
		}
		else
		{
			dictionary.Add(Class439.smethod_0(-435391915), Class439.smethod_0(-435413510));
			dictionary.Add(Class439.smethod_0(-435391951), (fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435416458) : Class439.smethod_0(-435416498));
		}
		dictionary.Add(Class439.smethod_0(-435391993), Class439.smethod_0(-435413510));
		if (fxorder_0.Type == ordType.LIMIT)
		{
			dictionary.Add(Class439.smethod_0(-435410972), Class439.smethod_0(-435414084) + text4 + Class439.smethod_0(-435414084));
		}
		imethod_43(Class439.smethod_0(-435410888) + string.Join(Environment.NewLine, dictionary));
		method_8(string_, text, dictionary, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				string text6 = jsonObject[Class439.smethod_0(-435391670)].ToString();
				string text7 = jsonObject[Class439.smethod_0(-435391676)].ToString();
				if (text6 == Class439.smethod_0(-435408758) && text7 == Class439.smethod_0(-435391000))
				{
					JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435413282)];
					fxorder_0.ExchangeOrderId = jsonObject2[Class439.smethod_0(-435416074)].ToString();
					imethod_43(string.Format(Class439.smethod_0(-435409603), fxorder_0.ExchangeOrderId));
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_24().Add(new FXOrder(fxorder_0));
					return true;
				}
				fxorder_0.Comment = text7;
				fxorder_0.Status = ordStatus.REJECTED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_43(string.Format(Class439.smethod_0(-435416128), text7));
				return false;
			}
			catch (Exception ex)
			{
				imethod_43(Class439.smethod_0(-435410009) + ex.StackTrace);
				fxorder_0.Status = ordStatus.REJECTED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				return false;
			}
		}
		fxorder_0.Comment = string_2;
		fxorder_0.Status = ordStatus.REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410069), httpStatusCode_.ToString(), string_2));
		return false;
	}

	public bool imethod_34(FXOrder fxorder_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string text = Class439.smethod_0(-435391007);
		string string_ = imethod_2() + text;
		dictionary.Add(Class439.smethod_0(-435391562), Class439.smethod_0(-435391032));
		dictionary.Add(Class439.smethod_0(-435409031), Class439.smethod_0(-435414084) + fxorder_0.Symbol + Class439.smethod_0(-435414084));
		dictionary.Add(Class439.smethod_0(-435416074), Class439.smethod_0(-435414084) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435414084));
		method_8(string_, text, dictionary, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			JsonObject obj = (JsonObject)JsonConvert.Import(string_2);
			string text2 = obj[Class439.smethod_0(-435391670)].ToString();
			obj[Class439.smethod_0(-435391676)].ToString();
			if (text2 == Class439.smethod_0(-435408758))
			{
				imethod_43(string.Format(Class439.smethod_0(-435409665), fxorder_0.ExchangeOrderId, string_2));
				return true;
			}
			imethod_43(string.Format(Class439.smethod_0(-435413626), fxorder_0.ExchangeOrderId, string_2));
			return false;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_2));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435391013);
		Dictionary<string, string> dictionary_ = new Dictionary<string, string>();
		method_8(string_, string.Empty, dictionary_, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435413282)];
		try
		{
			List<string> list = new List<string>();
			jsonObject.ListNames(list);
			for (int i = 0; i < list.Count; i++)
			{
				double num = double.Parse(((JsonObject)jsonObject[list[i]])[Class439.smethod_0(-435391048)].ToString());
				if (num > 0.0)
				{
					dictionary_0.Add(list[i], num.ToString());
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435420105);
		method_8(string_, Class439.smethod_0(-435420105), null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_2);
			for (int i = 0; i < jsonArray.Length; i++)
			{
				JsonObject jsonObject = (JsonObject)jsonArray[i];
				GClass74 gClass = new GClass74();
				gClass.method_3(jsonObject[Class439.smethod_0(-435410251)].ToString().ToUpper());
				gClass.method_5(double.Parse(jsonObject[Class439.smethod_0(-435420130)].ToString()));
				gClass.method_25(double.Parse(jsonObject[Class439.smethod_0(-435419154)].ToString()) / 100000000.0);
				if (Math.Abs(gClass.method_4()) > 1E-05)
				{
					list_2.Add(gClass);
				}
			}
			return true;
		}
		return false;
	}

	public string imethod_41(string string_4)
	{
		if (string_4.ToUpper().Contains(Class439.smethod_0(-435416707)))
		{
			string_4 = Class439.smethod_0(-435419150);
		}
		if (string_4 != Class439.smethod_0(-435419150))
		{
			imethod_43(Class439.smethod_0(-435419192) + string_4);
			return string.Empty;
		}
		string string_5 = imethod_2() + Class439.smethod_0(-435419180);
		method_8(string_5, Class439.smethod_0(-435419180), null, Class439.smethod_0(-435411631), out var string_6, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
		{
			return string_6;
		}
		imethod_43(Class439.smethod_0(-435420399) + string_4 + Class439.smethod_0(-435409855) + string_6);
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		if (string_4 != Class439.smethod_0(-435419150))
		{
			imethod_43(Class439.smethod_0(-435413460) + string_4);
			return string.Empty;
		}
		string string_6 = imethod_2() + Class439.smethod_0(-435419257);
		string.Format(Class439.smethod_0(-435419272), Class439.smethod_0(-435419150), double_0.ToString(Class439.smethod_0(-435410649)), string_5);
		method_8(string_6, Class439.smethod_0(-435419257), null, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			string text = ((JsonObject)JsonConvert.Import(string_7))[Class439.smethod_0(-435419346)].ToString();
			imethod_43(Class439.smethod_0(-435416292) + text);
			return text;
		}
		imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_7);
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
