using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class104 : GInterface2
{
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

	private Dictionary<string, double> dictionary_0 = new Dictionary<string, double>();

	private Dictionary<string, double> dictionary_1 = new Dictionary<string, double>();

	private Dictionary<string, double> dictionary_2 = new Dictionary<string, double>();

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
		return Class439.smethod_0(-435420489);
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

	public void method_2()
	{
		dictionary_0.Clear();
		dictionary_1.Clear();
		dictionary_2.Clear();
		GClass43.smethod_15(Class439.smethod_0(-435420528), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var _, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_);
			for (int i = 0; i < jsonArray.Length; i++)
			{
				JsonObject jsonObject = (JsonObject)jsonArray[i];
				dictionary_0.Add(jsonObject[Class439.smethod_0(-435409031)].ToString(), double.Parse(jsonObject[Class439.smethod_0(-435409173)].ToString()));
				dictionary_1.Add(jsonObject[Class439.smethod_0(-435409031)].ToString(), double.Parse(jsonObject[Class439.smethod_0(-435420582)].ToString()));
				dictionary_2.Add(jsonObject[Class439.smethod_0(-435409031)].ToString(), double.Parse(jsonObject[Class439.smethod_0(-435420588)].ToString()));
			}
		}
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

	public void method_3()
	{
		vmethod_0(bool_1: true);
		GC.SuppressFinalize(this);
	}

	protected void vmethod_0(bool bool_1)
	{
	}

	~Class104()
	{
		vmethod_0(bool_1: false);
	}

	[SpecialName]
	public string imethod_12()
	{
		ulong_0 = (ulong)(DateTime.UtcNow - dateTime_0).TotalMilliseconds + 30000L;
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

	public void method_4(int int_3)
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

	public void imethod_44()
	{
	}

	private string method_5(Dictionary<string, string> dictionary_3)
	{
		if (dictionary_3 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> item in dictionary_3)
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

	public void method_6(string string_4, string string_5, string string_6, string string_7, out string string_8, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string_8 = string.Empty;
		try
		{
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_4);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.Method = string_7;
			httpWebRequest.Proxy = null;
			string text = imethod_12();
			string s = string_7 + string_5 + text + string_6;
			string value = GClass43.smethod_13(GClass43.smethod_5(Encoding.UTF8.GetBytes(s), Encoding.UTF8.GetBytes(imethod_6())));
			httpWebRequest.Headers.Add(Class439.smethod_0(-435420635), text);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435420661), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435420667), value);
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = Class439.smethod_0(-435412083);
		}
		if (string_6 != null)
		{
			httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			byte[] bytes = Encoding.UTF8.GetBytes(string_6);
			httpWebRequest.ContentLength = bytes.Length;
			using Stream stream = httpWebRequest.GetRequestStream();
			stream.Write(bytes, 0, bytes.Length);
		}
		try
		{
			HttpWebResponse obj = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = obj.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream);
			string_8 = streamReader.ReadToEnd();
			responseStream.Close();
			obj.Close();
			httpStatusCode_0 = HttpStatusCode.OK;
		}
		catch (WebException ex2)
		{
			if (ex2.Response != null)
			{
				string text2 = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				httpStatusCode_0 = ((HttpWebResponse)ex2.Response).StatusCode;
				string_8 = text2;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_8 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = ex3.Message;
		}
	}

	public void imethod_37()
	{
		try
		{
			if (imethod_24().Count < 1)
			{
				return;
			}
			string string_ = null;
			for (int i = 0; i < imethod_24().Count; i++)
			{
				FXOrder fXOrder = imethod_24()[i];
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary[Class439.smethod_0(-435419671)] = Class439.smethod_0(-435419654) + fXOrder.ExchangeOrderId + Class439.smethod_0(-435420342);
				string text = Class439.smethod_0(-435419703) + method_5(dictionary);
				string string_2 = imethod_2() + text;
				string string_3 = string.Empty;
				HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
				method_6(string_2, text, string_, Class439.smethod_0(-435411631), out string_3, out httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_3 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_3);
				if (jsonArray == null || jsonArray.Length == 0)
				{
					break;
				}
				JsonObject jsonObject = (JsonObject)jsonArray[0];
				string text2 = jsonObject[Class439.smethod_0(-435419694)].ToString();
				if (text2 != Class439.smethod_0(-435419742))
				{
					double.Parse(jsonObject[Class439.smethod_0(-435419713)].ToString());
					double num = double.Parse(jsonObject[Class439.smethod_0(-435419762)].ToString());
					double num2 = double.Parse(jsonObject[Class439.smethod_0(-435415277)].ToString());
					if (num2 > fXOrder.FilledQty)
					{
						double num3 = double.Parse(jsonObject[Class439.smethod_0(-435419746)].ToString());
						FXOrder fXOrder2 = new FXOrder(fXOrder);
						fXOrder2.Status = ordStatus.PARTIALY_FILLED;
						fXOrder2.Volume = (num2 - fXOrder.FilledQty) * num3;
						fXOrder2.FillPrice = num3;
						fXOrder.NumberOfFills++;
						fXOrder.FilledQty = num2;
						imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num.ToString(Class439.smethod_0(-435411092)), string_3));
						gdelegate7_0?.Invoke(this, fXOrder2);
					}
				}
				if (text2 == Class439.smethod_0(-435419798))
				{
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_3));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_4(i);
					i = 0;
				}
				if (text2 == Class439.smethod_0(-435419742))
				{
					if (jsonObject[Class439.smethod_0(-435419746)] != null)
					{
						fXOrder.FillPrice = double.Parse(jsonObject[Class439.smethod_0(-435419746)].ToString());
					}
					else if (jsonObject[Class439.smethod_0(-435410972)] != null)
					{
						fXOrder.FillPrice = double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString());
					}
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_3));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_4(i);
					i = 0;
				}
			}
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435410470) + ex.StackTrace);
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

	private double method_7(double double_0, double double_1)
	{
		decimal num = (decimal)double_0;
		decimal num2 = (decimal)double_1;
		return (double)(num - num % num2 + ((num % num2 < num2 / 2m) ? 0m : num2));
	}

	private string method_8(string string_4, double double_0)
	{
		string result = double_0.ToString(Class439.smethod_0(-435410750));
		if (dictionary_0.ContainsKey(string_4))
		{
			double double_ = dictionary_0[string_4];
			result = method_7(double_0, double_).ToString(Class439.smethod_0(-435410750));
		}
		return result;
	}

	private double method_9(string string_4, double double_0, double double_1)
	{
		if (dictionary_1.ContainsKey(string_4) && dictionary_2.ContainsKey(string_4))
		{
			double num = dictionary_1[string_4];
			double num2 = dictionary_2[string_4];
			double lots = double_0 * double_1;
			if (string_4.Contains(Class439.smethod_0(-435419803)))
			{
				lots = double_0 * 1000000.0 / num2;
			}
			return FXOrder.NormalizeLots(lots, num, num);
		}
		return double_0;
	}

	public bool imethod_33(FXOrder fxorder_0)
	{
		string text = null;
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string text2 = Class439.smethod_0(-435419792);
		string string_ = imethod_2() + text2;
		string text3 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435419822) : Class439.smethod_0(-435419836));
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		string text4 = Class439.smethod_0(-435419863);
		string text5 = method_8(fxorder_0.Symbol, fxorder_0.RequestedPrice);
		double num = method_9(fxorder_0.Symbol, fxorder_0.Volume, fxorder_0.RequestedPrice);
		string text6 = Class439.smethod_0(-435419846);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text4 = Class439.smethod_0(-435419889);
			text5 = method_8(fxorder_0.Symbol, fxorder_0.LimitPrice);
			num = method_9(fxorder_0.Symbol, fxorder_0.Volume, fxorder_0.LimitPrice);
			if (fxorder_0.TimeInForce == ordTimeInForce.FOK)
			{
				text6 = Class439.smethod_0(-435419877);
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.IOC)
			{
				text6 = Class439.smethod_0(-435419928);
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.GTC)
			{
				text6 = Class439.smethod_0(-435419846);
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.DAY)
			{
				text6 = Class439.smethod_0(-435419920);
			}
		}
		text = string.Format(Class439.smethod_0(-435419954), fxorder_0.Symbol, text3, num.ToString(Class439.smethod_0(-435408758)), text4);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text = text + Class439.smethod_0(-435417061) + text5 + Class439.smethod_0(-435417033) + text6;
		}
		if (fxorder_0.Closing)
		{
			text += Class439.smethod_0(-435419971);
		}
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_6(string_, text2, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435420025)].ToString();
				string text7 = jsonObject[Class439.smethod_0(-435419694)].ToString();
				if (text7 == Class439.smethod_0(-435419742))
				{
					if (jsonObject[Class439.smethod_0(-435410972)] != null)
					{
						fxorder_0.FillPrice = double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString());
					}
					if (jsonObject[Class439.smethod_0(-435419746)] != null)
					{
						fxorder_0.FillPrice = double.Parse(jsonObject[Class439.smethod_0(-435419746)].ToString());
					}
					fxorder_0.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435409491), fxorder_0.ExchangeOrderId, fxorder_0.FillPrice.ToString(Class439.smethod_0(-435411075))));
					gdelegate7_0?.Invoke(this, fxorder_0);
				}
				else
				{
					if (text7 == Class439.smethod_0(-435419798) || text7 == Class439.smethod_0(-435420015))
					{
						string arg = (fxorder_0.Comment = jsonObject[Class439.smethod_0(-435420064)].ToString());
						fxorder_0.Status = ordStatus.REJECTED;
						gdelegate7_0?.Invoke(this, fxorder_0);
						imethod_43(string.Format(Class439.smethod_0(-435416128), arg));
						return false;
					}
					imethod_43(string.Format(Class439.smethod_0(-435409603), fxorder_0.ExchangeOrderId));
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_24().Add(new FXOrder(fxorder_0));
				}
				return true;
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
		string text = null;
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string text2 = Class439.smethod_0(-435419792);
		string string_ = imethod_2() + text2;
		text = string.Format(Class439.smethod_0(-435420033), fxorder_0.ExchangeOrderId);
		method_6(string_, text2, text, Class439.smethod_0(-435410143), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			if (((JsonObject)((JsonArray)JsonConvert.Import(string_2))[0])[Class439.smethod_0(-435419694)].ToString() == Class439.smethod_0(-435419798))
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

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_3)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435420083);
		method_6(string_, Class439.smethod_0(-435420083), null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_2);
		for (int i = 0; i < jsonArray.Length; i++)
		{
			JsonObject jsonObject = (JsonObject)jsonArray[i];
			double num = double.Parse(jsonObject[Class439.smethod_0(-435410380)].ToString()) / 1000000.0;
			if (num > 0.0)
			{
				dictionary_3.Add(jsonObject[Class439.smethod_0(-435410251)].ToString(), num.ToString(Class439.smethod_0(-435420124)));
			}
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435420105);
		method_6(string_, Class439.smethod_0(-435420105), null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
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
		method_6(string_5, Class439.smethod_0(-435419180), null, Class439.smethod_0(-435411631), out var string_6, out var httpStatusCode_);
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
		string text = null;
		string string_6 = imethod_2() + Class439.smethod_0(-435419257);
		text = Class439.smethod_0(-435414108) + string.Format(Class439.smethod_0(-435419272), Class439.smethod_0(-435419150), double_0.ToString(Class439.smethod_0(-435410649)), string_5);
		method_6(string_6, Class439.smethod_0(-435419257), text, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			string text2 = ((JsonObject)JsonConvert.Import(string_7))[Class439.smethod_0(-435419346)].ToString();
			imethod_43(Class439.smethod_0(-435416292) + text2);
			return text2;
		}
		imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_7);
		return string.Empty;
	}

	public bool imethod_40()
	{
		method_2();
		return true;
	}
}
