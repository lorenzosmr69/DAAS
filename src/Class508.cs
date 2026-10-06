using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class508 : GInterface2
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

	private Dictionary<string, string> dictionary_0 = new Dictionary<string, string>();

	private Dictionary<string, string> dictionary_1 = new Dictionary<string, string>();

	private Dictionary<string, string> dictionary_2 = new Dictionary<string, string>();

	public static string string_4 = Class439.smethod_0(-435411631);

	public static string string_5 = Class439.smethod_0(-435412042);

	public static string string_6 = Class439.smethod_0(-435410143);

	public static string string_7 = Class439.smethod_0(-435401425);

	public static string string_8 = Class439.smethod_0(-435401421);

	public static string string_9 = Class439.smethod_0(-435401463);

	public static string string_10 = Class439.smethod_0(-435401453);

	public static string string_11 = Class439.smethod_0(-435399143);

	public static string string_12 = Class439.smethod_0(-435392841);

	public static string string_13 = Class439.smethod_0(-435416458);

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
		return Class439.smethod_0(-435401478);
	}

	[SpecialName]
	public void imethod_3(string string_14)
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
	public void imethod_5(string string_14)
	{
		string_0 = string_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_6()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_7(string string_14)
	{
		string_1 = string_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_8()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_9(string string_14)
	{
		string_2 = string_14;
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

	public void method_1(string string_14)
	{
		string_3 = string_14;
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

	public void imethod_43(string string_14)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		imethod_22().Insert(0, text + Class439.smethod_0(-435406247) + string_14);
	}

	public void method_2()
	{
		vmethod_0(bool_1: true);
		GC.SuppressFinalize(this);
	}

	protected void vmethod_0(bool bool_1)
	{
	}

	~Class508()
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
	public void imethod_13(string string_14)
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
		string text = imethod_2() + Class439.smethod_0(-435401531);
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(text, string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var text2, out var httpStatusCode_, out var arg, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && text2 != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(text2);
				for (int i = 0; i < imethod_20().Count; i++)
				{
					GClass47 gClass = imethod_20()[i];
					if (jsonObject[gClass.Name] != null)
					{
						JsonObject obj = (JsonObject)jsonObject[gClass.Name];
						JsonArray jsonArray = (JsonArray)obj[Class439.smethod_0(-435411765)];
						JsonArray jsonArray2 = (JsonArray)obj[Class439.smethod_0(-435411770)];
						if (jsonArray.Length != 0 && jsonArray2.Length != 0)
						{
							JsonArray jsonArray3 = (JsonArray)jsonArray[0];
							JsonArray obj2 = (JsonArray)jsonArray2[0];
							double num = double.Parse(obj2[0].ToString());
							double num2 = double.Parse(jsonArray3[0].ToString());
							double num3 = double.Parse(obj2[1].ToString());
							double num4 = double.Parse(jsonArray3[1].ToString());
							if (Math.Abs(gClass.double_4 - num) > Math.Pow(10.0, -(gClass.NumDigits + 1)) || Math.Abs(gClass.double_5 - num2) > Math.Pow(10.0, -(gClass.NumDigits + 1)) || Math.Abs(gClass.double_7 - num4) > 1E-06 || Math.Abs(gClass.double_6 - num3) > 1E-06)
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
		imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, text2, arg));
	}

	private string method_4(string string_14, string string_15, string string_16, string string_17)
	{
		string text = string_16 + Class439.smethod_0(-435393553);
		text = text + string_14 + Class439.smethod_0(-435393553);
		text = ((string_16 == string_4) ? ((string_15 == null) ? (text + Class439.smethod_0(-435401577) + string_17) : (text + string_15 + Class439.smethod_0(-435401587) + string_17)) : ((string_15 == null) ? (text + Class439.smethod_0(-435401577) + string_17) : (text + Class439.smethod_0(-435401608) + string_15 + Class439.smethod_0(-435401587) + string_17)));
		return GClass43.smethod_8(text, imethod_6());
	}

	public void method_5(string string_14, string string_15, string string_16, string string_17, out string string_18, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			string text = imethod_12();
			string text2 = imethod_2() + string_15;
			if (string_17 == string_4)
			{
				text2 = ((string_16 == null) ? (text2 + Class439.smethod_0(-435401649) + text) : (text2 + Class439.smethod_0(-435409364) + string_16 + Class439.smethod_0(-435401587) + text));
			}
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(text2);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			if (string_17 == string_4)
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			}
			else
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			}
			httpWebRequest.Method = string_17;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
			string value = method_4(string_15, string_16, string_17, text);
			httpWebRequest.Headers.Add(string_8, imethod_4());
			httpWebRequest.Headers.Add(string_9, string_12);
			httpWebRequest.Headers.Add(string_10, string_13);
			httpWebRequest.Headers.Add(string_7, text);
			httpWebRequest.Headers.Add(string_11, value);
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_18 = Class439.smethod_0(-435412083);
			return;
		}
		if (string_16 != null && string_17 != string_4)
		{
			StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			try
			{
				streamWriter.Write(string_16);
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
			string_18 = streamReader.ReadToEnd();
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
				string_18 = text3;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_18 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_18 = ex3.Message;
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
				string string_2 = imethod_2();
				method_5(string_2, Class439.smethod_0(-435411126) + imethod_24()[i].ExchangeOrderId, string_, Class439.smethod_0(-435411631), out var string_3, out var httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_3 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_3);
				string text = jsonObject[Class439.smethod_0(-435395850)].ToString();
				if (text == Class439.smethod_0(-435401647) || text == Class439.smethod_0(-435401681))
				{
					continue;
				}
				double fillPrice = double.Parse(jsonObject[Class439.smethod_0(-435415099)].ToString());
				double num = double.Parse(jsonObject[Class439.smethod_0(-435418556)].ToString());
				double num2 = double.Parse(jsonObject[Class439.smethod_0(-435410380)].ToString());
				double num3 = double.Parse(jsonObject[Class439.smethod_0(-435401680)].ToString());
				double num4 = double.Parse(jsonObject[Class439.smethod_0(-435401723)].ToString());
				double num5 = ((num > 0.0) ? num3 : num4);
				fXOrder.RealVolume = ((num > 0.0) ? num : num2);
				if (text == Class439.smethod_0(-435416895) || text == Class439.smethod_0(-435400728))
				{
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_3));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				if (text == Class439.smethod_0(-435416665))
				{
					fXOrder.FillPrice = fillPrice;
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_3));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				if (text == Class439.smethod_0(-435414605) && num5 > fXOrder.FilledQty)
				{
					double num6 = fXOrder.RealVolume - num5;
					FXOrder fXOrder2 = new FXOrder(fXOrder);
					fXOrder2.Status = ordStatus.PARTIALY_FILLED;
					fXOrder2.Volume = num5 - fXOrder.FilledQty;
					fXOrder2.FillPrice = fillPrice;
					fXOrder.FilledQty = num5;
					imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num6.ToString(Class439.smethod_0(-435411092)), string_3));
					gdelegate7_0?.Invoke(this, fXOrder2);
				}
				if (text == Class439.smethod_0(-435400731))
				{
					if (num5 > fXOrder.FilledQty)
					{
						double num7 = fXOrder.RealVolume - num5;
						FXOrder fXOrder3 = new FXOrder(fXOrder);
						fXOrder3.Status = ordStatus.PARTIALY_FILLED;
						fXOrder3.Volume = num5 - fXOrder.FilledQty;
						fXOrder3.FillPrice = fillPrice;
						fXOrder.FilledQty = num5;
						imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder3.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder3.FillPrice.ToString(Class439.smethod_0(-435411075)), num7.ToString(Class439.smethod_0(-435411092)), string_3));
						gdelegate7_0?.Invoke(this, fXOrder3);
					}
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_3));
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
		string string_ = imethod_2();
		string text2 = Class439.smethod_0(-435411075);
		if (dictionary_1.ContainsKey(fxorder_0.Symbol))
		{
			text2 = dictionary_1[fxorder_0.Symbol];
		}
		string text3 = Class439.smethod_0(-435411075);
		if (dictionary_0.ContainsKey(fxorder_0.Symbol))
		{
			text3 = dictionary_0[fxorder_0.Symbol];
		}
		string text4 = Class439.smethod_0(-435391441);
		try
		{
			if (dictionary_2[fxorder_0.Symbol] != null)
			{
				text4 = dictionary_2[fxorder_0.Symbol];
			}
		}
		catch
		{
		}
		string text5 = fxorder_0.Type.ToString();
		string text6 = fxorder_0.Side.ToString();
		string text7 = fxorder_0.Volume.ToString(text3);
		string text8 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435409531));
		string symbol = fxorder_0.Symbol;
		string text9 = fxorder_0.TimeInForce.ToString();
		if (fxorder_0.Type == ordType.MARKET)
		{
			if (fxorder_0.Side == ordSide.BUY)
			{
				text7 = (fxorder_0.Volume * fxorder_0.RequestedPrice).ToString(text2);
			}
			text = Class439.smethod_0(-435410678) + string.Format(Class439.smethod_0(-435400766), symbol, (fxorder_0.Side == ordSide.BUY) ? Class439.smethod_0(-435410380) : Class439.smethod_0(-435418556), text7, text6) + Class439.smethod_0(-435410724);
		}
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text8 = fxorder_0.LimitPrice.ToString(text4);
			text = Class439.smethod_0(-435410678) + string.Format(Class439.smethod_0(-435400783), symbol, text5, text7, text6, text8, text9) + Class439.smethod_0(-435410724);
		}
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_5(string_, Class439.smethod_0(-435410569), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				try
				{
					object obj2 = jsonObject[Class439.smethod_0(-435409468)];
					if (obj2 != null)
					{
						imethod_43(string.Format(Class439.smethod_0(-435410919), obj2.ToString()));
						fxorder_0.Comment = obj2.ToString();
						fxorder_0.Status = ordStatus.REJECTED;
						gdelegate7_0?.Invoke(this, fxorder_0);
						return false;
					}
				}
				catch (Exception)
				{
				}
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435409928)].ToString();
				imethod_43(string.Format(Class439.smethod_0(-435409603), fxorder_0.ExchangeOrderId));
				fxorder_0.Status = ordStatus.OPENED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_24().Add(new FXOrder(fxorder_0));
				return true;
			}
			catch (Exception ex2)
			{
				imethod_43(Class439.smethod_0(-435410009) + ex2.StackTrace);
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
		string string_ = null;
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string string_2 = imethod_2();
		method_5(string_2, Class439.smethod_0(-435411126) + fxorder_0.ExchangeOrderId, string_, Class439.smethod_0(-435410143), out var string_3, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_3 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435400916) + string_3);
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_3));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_3)
	{
		string string_ = imethod_2();
		method_5(string_, Class439.smethod_0(-435400950), Class439.smethod_0(-435400941), Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_2);
		if (jsonArray.Length == 0)
		{
			return;
		}
		JsonArray jsonArray2 = (JsonArray)((JsonObject)jsonArray[0])[Class439.smethod_0(-435415740)];
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				for (int i = 0; i < jsonArray2.Length; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray2[i];
					if (jsonObject[Class439.smethod_0(-435410251)].ToString() == item)
					{
						string value = jsonObject[Class439.smethod_0(-435420353)].ToString();
						dictionary_3.Add(item, value);
					}
				}
			}
			return;
		}
		for (int j = 0; j < jsonArray2.Length; j++)
		{
			JsonObject jsonObject2 = (JsonObject)jsonArray2[j];
			string text = jsonObject2[Class439.smethod_0(-435420353)].ToString();
			if (double.Parse(text) > 0.0)
			{
				dictionary_3.Add(jsonObject2[Class439.smethod_0(-435410251)].ToString(), text);
			}
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		return false;
	}

	public string imethod_41(string string_14)
	{
		string string_15 = imethod_2();
		method_5(string_15, Class439.smethod_0(-435409740), null, Class439.smethod_0(-435411631), out var string_16, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_16 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_16);
			if (jsonObject[string_14] == null)
			{
				return string.Empty;
			}
			return jsonObject[string_14].ToString();
		}
		imethod_43(Class439.smethod_0(-435409775) + string_14 + Class439.smethod_0(-435409855) + string_16);
		return string.Empty;
	}

	public string imethod_42(string string_14, double double_0, string string_15)
	{
		string text = null;
		string string_16 = imethod_2();
		text = Class439.smethod_0(-435409839) + string_14 + Class439.smethod_0(-435409882) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435409871) + string_15;
		method_5(string_16, Class439.smethod_0(-435409919), text, Class439.smethod_0(-435412042), out var string_17, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_17 != Class439.smethod_0(-435411713))
		{
			return ((JsonObject)JsonConvert.Import(string_17))[Class439.smethod_0(-435409904)].ToString();
		}
		imethod_43(Class439.smethod_0(-435408925) + string_14 + Class439.smethod_0(-435409855) + string_17);
		return string.Empty;
	}

	private void method_6()
	{
		if (dictionary_2.Count > 0)
		{
			return;
		}
		dictionary_1.Clear();
		dictionary_0.Clear();
		dictionary_2.Clear();
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(imethod_2() + Class439.smethod_0(-435400966), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var text, out var httpStatusCode_, out var _, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && text != Class439.smethod_0(-435411713))
		{
			JsonArray jsonArray = (JsonArray)JsonConvert.Import(text);
			for (int i = 0; i < jsonArray.Length; i++)
			{
				JsonObject obj = (JsonObject)jsonArray[i];
				string key = obj[Class439.smethod_0(-435409031)].ToString();
				JsonObject jsonObject = (JsonObject)obj[Class439.smethod_0(-435400971)];
				string value = Class439.smethod_0(-435409133) + jsonObject[Class439.smethod_0(-435400996)].ToString();
				dictionary_1.Add(key, value);
				value = Class439.smethod_0(-435409133) + jsonObject[Class439.smethod_0(-435401054)].ToString();
				dictionary_0.Add(key, value);
				if (jsonObject[Class439.smethod_0(-435401034)] != null)
				{
					dictionary_2.Add(key, Class439.smethod_0(-435409133) + jsonObject[Class439.smethod_0(-435401034)].ToString());
				}
			}
		}
		else
		{
			imethod_43(Class439.smethod_0(-435418336) + text);
		}
	}

	public bool imethod_40()
	{
		method_6();
		return true;
	}
}
