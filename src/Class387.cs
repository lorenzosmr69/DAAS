using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class387 : GInterface2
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
		if (imethod_18() == SessionQualifier.QUOTE)
		{
			return Class439.smethod_0(-435375314);
		}
		return Class439.smethod_0(-435375351);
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
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		imethod_22().Insert(0, text + Class439.smethod_0(-435406247) + string_4);
	}

	public void method_2()
	{
		vmethod_0(bool_1: true);
		GC.SuppressFinalize(this);
	}

	protected void vmethod_0(bool bool_1)
	{
	}

	~Class387()
	{
		vmethod_0(bool_1: false);
	}

	[SpecialName]
	public string imethod_12()
	{
		ulong_0 = (ulong)(DateTime.UtcNow - dateTime_0).TotalSeconds;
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

	public void imethod_44()
	{
		string empty = string.Empty;
		string text = null;
		if (imethod_20().Count == 0)
		{
			return;
		}
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		empty = imethod_2() + Class439.smethod_0(-435415344) + imethod_20()[0].Name;
		for (int i = 1; i < imethod_20().Count; i++)
		{
			empty = empty + Class439.smethod_0(-435405027) + imethod_20()[i].Name;
		}
		empty += string.Format(Class439.smethod_0(-435415379), imethod_10());
		GClass43.smethod_15(empty, string.Empty, text, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
				for (int j = 0; j < imethod_20().Count; j++)
				{
					GClass47 gClass = imethod_20()[j];
					if (jsonObject[gClass.Name] != null)
					{
						JsonObject obj = (JsonObject)jsonObject[gClass.Name];
						JsonArray jsonArray = (JsonArray)obj[Class439.smethod_0(-435411765)];
						JsonArray obj2 = (JsonArray)obj[Class439.smethod_0(-435411770)];
						JsonArray jsonArray2 = (JsonArray)jsonArray[0];
						JsonArray obj3 = (JsonArray)obj2[0];
						double num = double.Parse(obj3[0].ToString());
						double num2 = double.Parse(jsonArray2[0].ToString());
						double num3 = double.Parse(obj3[1].ToString());
						double num4 = double.Parse(jsonArray2[1].ToString());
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

	public void method_4(string string_4, string string_5, string string_6, string string_7, out string string_8, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string text = null;
		try
		{
			string arg = imethod_12();
			text = string.Format(Class439.smethod_0(-435375381), string_5, arg);
			if (string_6 != null)
			{
				text = text + Class439.smethod_0(-435406000) + string_6;
			}
			string empty = string.Empty;
			empty = GClass43.smethod_10(text, imethod_6());
			httpWebRequest = (HttpWebRequest)WebRequest.Create(imethod_2());
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			httpWebRequest.Method = string_7;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
			httpWebRequest.Headers.Add(Class439.smethod_0(-435395512), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435395459), empty);
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = Class439.smethod_0(-435412083);
			return;
		}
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
			string text = null;
			for (int i = 0; i < imethod_24().Count; i++)
			{
				FXOrder fXOrder = imethod_24()[i];
				string string_ = imethod_2();
				text = Class439.smethod_0(-435375370) + fXOrder.ExchangeOrderId;
				method_4(string_, Class439.smethod_0(-435401126), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)) || imethod_24().IndexOf(fXOrder) < 0)
				{
					continue;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				if (jsonObject[Class439.smethod_0(-435416198)].ToString() != Class439.smethod_0(-435416498))
				{
					continue;
				}
				JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435414986)];
				if (jsonObject2 == null)
				{
					continue;
				}
				JsonObject jsonObject3 = (JsonObject)jsonObject2[fXOrder.ExchangeOrderId];
				if (jsonObject3[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435408758))
				{
					continue;
				}
				if (jsonObject3[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435416458))
				{
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
					continue;
				}
				text = Class439.smethod_0(-435375417) + fXOrder.Symbol;
				method_4(string.Empty, Class439.smethod_0(-435375449), text, Class439.smethod_0(-435412042), out string_2, out httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				jsonObject = (JsonObject)JsonConvert.Import(string_2);
				if (jsonObject[Class439.smethod_0(-435416198)].ToString() != Class439.smethod_0(-435416498))
				{
					continue;
				}
				jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435414986)];
				if (jsonObject2 == null)
				{
					continue;
				}
				List<string> list = new List<string>();
				jsonObject2.ListNames(list);
				double num = 0.0;
				double num2 = double.Parse(jsonObject3[Class439.smethod_0(-435375478)].ToString()) - double.Parse(jsonObject3[Class439.smethod_0(-435410380)].ToString());
				for (int j = 0; j < list.Count; j++)
				{
					JsonObject jsonObject4 = (JsonObject)jsonObject2[list[j]];
					if (!(jsonObject4[Class439.smethod_0(-435414760)].ToString() != fXOrder.ExchangeOrderId))
					{
						num += double.Parse(jsonObject4[Class439.smethod_0(-435418537)].ToString()) * double.Parse(jsonObject4[Class439.smethod_0(-435410380)].ToString());
					}
				}
				fXOrder.FillPrice = num / num2;
				if (jsonObject3[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435416498))
				{
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435409491), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075))));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				else if (jsonObject3[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435416506))
				{
					fXOrder.Status = ordStatus.PARTIALY_FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435398310), num2.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075))));
					gdelegate7_0?.Invoke(this, fXOrder);
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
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
		return true;
	}

	public bool imethod_33(FXOrder fxorder_0)
	{
		string text = null;
		imethod_2();
		string symbol = fxorder_0.Symbol;
		string text2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
		string text3 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435410750));
		string text4 = fxorder_0.Volume.ToString(Class439.smethod_0(-435411075));
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
			text3 = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410750));
		}
		text = string.Format(Class439.smethod_0(-435375463), symbol, text2, text3, text4);
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_4(string.Empty, Class439.smethod_0(-435375499), text, Class439.smethod_0(-435412042), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
				if (jsonObject[Class439.smethod_0(-435416198)].ToString() != Class439.smethod_0(-435416498))
				{
					object obj = jsonObject[Class439.smethod_0(-435409468)];
					if (obj != null)
					{
						imethod_43(string.Format(Class439.smethod_0(-435410919), obj.ToString()));
						fxorder_0.Comment = obj.ToString();
						fxorder_0.Status = ordStatus.REJECTED;
						gdelegate7_0?.Invoke(this, fxorder_0);
						return false;
					}
				}
				JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435414986)];
				fxorder_0.ExchangeOrderId = jsonObject2[Class439.smethod_0(-435414760)].ToString();
				imethod_43(string.Format(Class439.smethod_0(-435409603), fxorder_0.ExchangeOrderId));
				fxorder_0.Status = ordStatus.OPENED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_24().Add(new FXOrder(fxorder_0));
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
		fxorder_0.Comment = string_;
		fxorder_0.Status = ordStatus.REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410069), httpStatusCode_.ToString(), string_));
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
		text = Class439.smethod_0(-435375370) + fxorder_0.ExchangeOrderId;
		method_4(string.Empty, Class439.smethod_0(-435397438), text, Class439.smethod_0(-435412042), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435416198)]?.ToString();
			}
			catch (Exception)
			{
			}
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		string string_ = imethod_2();
		method_4(string_, Class439.smethod_0(-435375551), null, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
		if (jsonObject[Class439.smethod_0(-435416198)] == null || jsonObject[Class439.smethod_0(-435416198)].ToString() != Class439.smethod_0(-435416498))
		{
			return;
		}
		JsonObject jsonObject2 = (JsonObject)((JsonObject)jsonObject[Class439.smethod_0(-435414986)])[Class439.smethod_0(-435375533)];
		if (jsonObject2 == null)
		{
			return;
		}
		List<string> list = new List<string>();
		jsonObject2.ListNames(list);
		if (list_2 != null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (double.Parse(jsonObject2[list[i]].ToString()) > 0.0)
			{
				dictionary_0.Add(list[i], jsonObject2[list[i]].ToString());
			}
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		return false;
	}

	public string imethod_41(string string_4)
	{
		string string_5 = Class439.smethod_0(-435414946) + string_4;
		imethod_2();
		method_4(string.Empty, Class439.smethod_0(-435414994), string_5, Class439.smethod_0(-435412042), out var string_6, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_6);
			if (jsonObject[Class439.smethod_0(-435416198)].ToString() != Class439.smethod_0(-435416498))
			{
				return string.Empty;
			}
			JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435414986)];
			if (jsonObject2[Class439.smethod_0(-435416204)] == null)
			{
				return string.Empty;
			}
			return jsonObject2[Class439.smethod_0(-435416204)].ToString();
		}
		imethod_43(Class439.smethod_0(-435409775) + string_4 + Class439.smethod_0(-435409855) + string_6);
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		string text = null;
		string string_6 = imethod_2();
		text = Class439.smethod_0(-435415037) + string_4 + Class439.smethod_0(-435409882) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435409871) + string_5;
		method_4(string_6, Class439.smethod_0(-435409919), text, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_7);
			if (jsonObject[Class439.smethod_0(-435416198)].ToString() != Class439.smethod_0(-435416498))
			{
				return string.Empty;
			}
			return ((JsonObject)jsonObject[Class439.smethod_0(-435414986)])[Class439.smethod_0(-435415024)].ToString();
		}
		imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_7);
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
