using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class542 : GInterface2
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

	private string string_4 = string.Empty;

	private DateTime dateTime_1 = DateTime.MinValue;

	private DateTime dateTime_2 = DateTime.MinValue;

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
		return Class439.smethod_0(-435390634);
	}

	[SpecialName]
	public void imethod_3(string string_5)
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
	public void imethod_5(string string_5)
	{
		string_0 = string_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_6()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_7(string string_5)
	{
		string_1 = string_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_8()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_9(string string_5)
	{
		string_2 = string_5;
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

	public void method_1(string string_5)
	{
		string_3 = string_5;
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

	public void imethod_43(string string_5)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		imethod_22().Insert(0, text + Class439.smethod_0(-435406247) + string_5);
	}

	public void method_2()
	{
		vmethod_0(bool_1: true);
		GC.SuppressFinalize(this);
	}

	protected void vmethod_0(bool bool_1)
	{
	}

	~Class542()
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
	public void imethod_13(string string_5)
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

	private string method_4()
	{
		string requestUriString = Class439.smethod_0(-435390666);
		HttpWebRequest httpWebRequest = null;
		string text = null;
		try
		{
			text = Class439.smethod_0(-435390742) + imethod_4() + Class439.smethod_0(-435390745) + imethod_6() + Class439.smethod_0(-435390732);
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			httpWebRequest.Method = Class439.smethod_0(-435412042);
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
			httpWebRequest.Headers.Add(Class439.smethod_0(-435390815), string.Empty);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435390787), Class439.smethod_0(-435390845));
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435390820) + ex.Message);
			return string.Empty;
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
			string text2 = new StreamReader(responseStream).ReadToEnd();
			responseStream.Close();
			obj.Close();
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(text2);
			if (jsonObject[Class439.smethod_0(-435390901)] != null)
			{
				return jsonObject[Class439.smethod_0(-435390901)].ToString();
			}
		}
		catch (WebException ex2)
		{
			if (ex2.Response != null)
			{
				string text3 = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				_ = ((HttpWebResponse)ex2.Response).StatusCode;
				string text2 = text3;
				imethod_43(Class439.smethod_0(-435390905) + text2);
			}
			else
			{
				string text2 = ex2.Message;
				imethod_43(Class439.smethod_0(-435390926) + text2);
			}
		}
		catch (Exception ex3)
		{
			string text2 = ex3.Message;
			imethod_43(Class439.smethod_0(-435389975) + text2);
		}
		return string.Empty;
	}

	public void imethod_44()
	{
	}

	public void method_5(string string_5, string string_6, string string_7, string string_8, out string string_9, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string text = null;
		try
		{
			if (string_7 != null)
			{
				text = string_7;
			}
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_5);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			httpWebRequest.Method = string_8;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
			httpWebRequest.Headers.Add(Class439.smethod_0(-435390012), Class439.smethod_0(-435390040) + string_4);
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_9 = Class439.smethod_0(-435412083);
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
			dateTime_1 = DateTime.Now;
			HttpWebResponse obj = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = obj.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream);
			string_9 = streamReader.ReadToEnd();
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
				string_9 = text2;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_9 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_9 = ex3.Message;
		}
	}

	private void method_6(JsonArray jsonArray_0, FXOrder fxorder_0)
	{
		if (jsonArray_0.Length == 0)
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < jsonArray_0.Length; i++)
		{
			JsonObject jsonObject = (JsonObject)jsonArray_0[i];
			try
			{
				double num3 = double.Parse(jsonObject[Class439.smethod_0(-435416692)].ToString());
				num += double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString()) * num3;
				num2 += num3;
				jsonObject[Class439.smethod_0(-435391893)].ToString();
			}
			catch (Exception)
			{
			}
		}
		fxorder_0.FillPrice = num / num2;
		if (num2 > fxorder_0.FilledQty && num2 != fxorder_0.Volume)
		{
			double num4 = fxorder_0.Volume - num2;
			FXOrder fXOrder = new FXOrder(fxorder_0);
			fXOrder.Status = ordStatus.PARTIALY_FILLED;
			fXOrder.Volume = num2 - fxorder_0.FilledQty;
			fXOrder.FillPrice = num / num2;
			fxorder_0.NumberOfFills++;
			fxorder_0.FilledQty = num2;
			imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), num4.ToString(Class439.smethod_0(-435411092))));
			gdelegate7_0?.Invoke(this, fXOrder);
		}
	}

	public void imethod_37()
	{
		try
		{
			if ((DateTime.Now - dateTime_1).TotalMinutes > 25.0)
			{
				imethod_38(null, null);
				imethod_43(Class439.smethod_0(-435390022));
			}
			else if ((DateTime.Now - dateTime_2).TotalMinutes > 29.0)
			{
				string_4 = method_4();
				imethod_43(Class439.smethod_0(-435390074) + string_4);
				dateTime_2 = DateTime.Now;
			}
			else
			{
				if (imethod_24().Count < 1)
				{
					return;
				}
				string string_ = null;
				for (int i = 0; i < imethod_24().Count; i++)
				{
					FXOrder fXOrder = imethod_24()[i];
					string string_2 = imethod_2() + Class439.smethod_0(-435390099) + fXOrder.ExchangeOrderId;
					method_5(string_2, string.Empty, string_, Class439.smethod_0(-435411631), out var string_3, out var httpStatusCode_);
					if (httpStatusCode_ != HttpStatusCode.OK || !(string_3 != Class439.smethod_0(-435411713)) || imethod_24().IndexOf(fXOrder) < 0)
					{
						continue;
					}
					JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_3);
					JsonArray jsonArray_ = (JsonArray)jsonObject[Class439.smethod_0(-435416656)];
					if (jsonObject[Class439.smethod_0(-435390132)] == null)
					{
						method_6(jsonArray_, fXOrder);
						continue;
					}
					double num = ((jsonObject[Class439.smethod_0(-435390127)] != null) ? double.Parse(jsonObject[Class439.smethod_0(-435390127)].ToString()) : 0.0);
					double num2 = ((jsonObject[Class439.smethod_0(-435390175)] != null) ? double.Parse(jsonObject[Class439.smethod_0(-435390175)].ToString()) : 0.0);
					double num3 = double.Parse(jsonObject[Class439.smethod_0(-435390154)].ToString());
					double num4 = double.Parse(jsonObject[Class439.smethod_0(-435390202)].ToString());
					if ((num != 0.0 && num3 == num) || (num2 != 0.0 && num4 == num2))
					{
						fXOrder.Status = ordStatus.FILLED;
						method_6(jsonArray_, fXOrder);
						imethod_43(string.Format(Class439.smethod_0(-435409491), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075))));
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(i);
						i = 0;
					}
					else
					{
						imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_3));
						fXOrder.Status = ordStatus.CANCELED;
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(i);
						i = 0;
					}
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

	public bool method_7(FXOrder fxorder_0)
	{
		string text = null;
		if (fxorder_0.Side == ordSide.BUY)
		{
			text = string.Format(Class439.smethod_0(-435390192), fxorder_0.Volume);
		}
		if (fxorder_0.Side == ordSide.SELL)
		{
			text += string.Format(Class439.smethod_0(-435390236), fxorder_0.Volume);
		}
		imethod_43(Class439.smethod_0(-435390263) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435390254) + text);
		string string_ = imethod_2() + Class439.smethod_0(-435390298) + fxorder_0.ExchangeOrderId;
		method_5(string_, string.Empty, text, Class439.smethod_0(-435390336), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
			FXOrder fXOrder = new FXOrder(fxorder_0);
			fXOrder.CloseOrderId = jsonObject[Class439.smethod_0(-435420025)].ToString();
			JsonArray jsonArray_ = (JsonArray)jsonObject[Class439.smethod_0(-435416656)];
			method_6(jsonArray_, fXOrder);
			imethod_43(string.Format(Class439.smethod_0(-435390306), fxorder_0.ExchangeOrderId));
			fXOrder.Status = ordStatus.FILLED;
			gdelegate7_0?.Invoke(this, fXOrder);
			return true;
		}
		fxorder_0.Comment = string_2;
		fxorder_0.Status = ordStatus.REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435390363), httpStatusCode_.ToString(), string_2));
		return false;
	}

	public bool imethod_33(FXOrder fxorder_0)
	{
		if (fxorder_0.Closing)
		{
			return method_7(fxorder_0);
		}
		string text = null;
		string text2 = Class439.smethod_0(-435410646);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text2 = Class439.smethod_0(-435410732);
		}
		string text3 = fxorder_0.Symbol.Substring(0, fxorder_0.Symbol.Length - 3);
		string text4 = fxorder_0.Symbol.Substring(fxorder_0.Symbol.Length - 3, 3);
		if (fxorder_0.Symbol.Contains(Class439.smethod_0(-435419803)))
		{
			text4 = Class439.smethod_0(-435419803);
			text3 = fxorder_0.Symbol.Replace(Class439.smethod_0(-435419803), string.Empty);
		}
		else if (fxorder_0.Symbol.Contains(Class439.smethod_0(-435390424)))
		{
			text4 = Class439.smethod_0(-435390424);
			text3 = fxorder_0.Symbol.Replace(Class439.smethod_0(-435390424), string.Empty);
		}
		if (fxorder_0.Symbol.Contains(Class439.smethod_0(-435390426)))
		{
			text4 = Class439.smethod_0(-435390426);
			text3 = fxorder_0.Symbol.Replace(Class439.smethod_0(-435390426), string.Empty);
		}
		double num = ((fxorder_0.Type == ordType.LIMIT) ? fxorder_0.LimitPrice : fxorder_0.RequestedPrice);
		string arg = text3;
		string arg2 = text4;
		string text5 = fxorder_0.Volume.ToString(Class439.smethod_0(-435411075));
		string text6 = ((text2 == Class439.smethod_0(-435410646)) ? string.Empty : (fxorder_0.Volume * num).ToString(Class439.smethod_0(-435411075)));
		if (fxorder_0.Side == ordSide.SELL)
		{
			arg = text4;
			arg2 = text3;
			text6 = fxorder_0.Volume.ToString(Class439.smethod_0(-435411075));
			text5 = ((text2 == Class439.smethod_0(-435410646)) ? string.Empty : (fxorder_0.Volume * num).ToString(Class439.smethod_0(-435411075)));
		}
		string text7 = Class439.smethod_0(-435390404);
		switch (fxorder_0.TimeInForce)
		{
		case ordTimeInForce.GTC:
			text7 = Class439.smethod_0(-435416498);
			break;
		case ordTimeInForce.IOC:
			text7 = Class439.smethod_0(-435416458);
			break;
		case ordTimeInForce.FOK:
			text7 = Class439.smethod_0(-435390404);
			break;
		case ordTimeInForce.GTD:
			text7 = Class439.smethod_0(-435416506);
			break;
		}
		if (fxorder_0.Type == ordType.MARKET)
		{
			text7 = Class439.smethod_0(-435390404);
		}
		text = string.Format(Class439.smethod_0(-435390412), text2, arg, arg2);
		if (text5 != string.Empty)
		{
			text = text + Class439.smethod_0(-435389453) + text5;
		}
		if (text6 != string.Empty)
		{
			text = text + Class439.smethod_0(-435389503) + text6;
		}
		text = text + Class439.smethod_0(-435417033) + text7;
		if (fxorder_0.Margin > 0)
		{
			text += Class439.smethod_0(-435389484);
		}
		imethod_43(Class439.smethod_0(-435410888) + text);
		string string_ = imethod_2() + Class439.smethod_0(-435389509);
		method_5(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435420025)].ToString();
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
		fxorder_0.Comment = string_2;
		fxorder_0.Status = ordStatus.REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410069), httpStatusCode_.ToString(), string_2));
		if (httpStatusCode_ == HttpStatusCode.Unauthorized)
		{
			string_4 = method_4();
		}
		return false;
	}

	public bool imethod_34(FXOrder fxorder_0)
	{
		string string_ = null;
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string string_2 = imethod_2() + Class439.smethod_0(-435389563) + fxorder_0.ExchangeOrderId;
		method_5(string_2, string.Empty, string_, Class439.smethod_0(-435390336), out var string_3, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_3 != Class439.smethod_0(-435411713))
		{
			try
			{
				imethod_43(string.Format(Class439.smethod_0(-435410126), fxorder_0.ExchangeOrderId, string_3));
			}
			catch (Exception)
			{
			}
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_3));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435389596);
		method_5(string_, string.Empty, null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)) || (list_2 == null && dictionary_0 == null))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435389618)];
		if (jsonObject == null)
		{
			return;
		}
		List<string> list = new List<string>();
		jsonObject.ListNames(list);
		for (int i = 0; i < list.Count; i++)
		{
			double num = double.Parse(jsonObject[list[i]].ToString());
			if (num > 0.0)
			{
				dictionary_0.Add(list[i], num.ToString());
			}
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		return false;
	}

	public string imethod_41(string string_5)
	{
		string string_6 = Class439.smethod_0(-435414946) + string_5;
		imethod_2();
		method_5(string.Empty, Class439.smethod_0(-435414994), string_6, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_7);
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
		imethod_43(Class439.smethod_0(-435409775) + string_5 + Class439.smethod_0(-435409855) + string_7);
		return string.Empty;
	}

	public string imethod_42(string string_5, double double_0, string string_6)
	{
		string text = null;
		string string_7 = imethod_2();
		text = Class439.smethod_0(-435415037) + string_5 + Class439.smethod_0(-435409882) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435409871) + string_6;
		method_5(string_7, Class439.smethod_0(-435409919), text, Class439.smethod_0(-435412042), out var string_8, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_8 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_8);
			if (jsonObject[Class439.smethod_0(-435416198)].ToString() != Class439.smethod_0(-435416498))
			{
				return string.Empty;
			}
			return ((JsonObject)jsonObject[Class439.smethod_0(-435414986)])[Class439.smethod_0(-435415024)].ToString();
		}
		imethod_43(Class439.smethod_0(-435408925) + string_5 + Class439.smethod_0(-435409855) + string_8);
		return string.Empty;
	}

	public bool imethod_40()
	{
		string_4 = method_4();
		imethod_43(Class439.smethod_0(-435389606) + string_4);
		if (string_4 != string.Empty)
		{
			dateTime_2 = DateTime.Now;
		}
		return string_4 != string.Empty;
	}
}
