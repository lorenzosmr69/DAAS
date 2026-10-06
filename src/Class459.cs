using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class459 : GInterface2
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
		return Class439.smethod_0(-435375677);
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

	~Class459()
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

	public void imethod_44()
	{
		string empty = string.Empty;
		string text = Class439.smethod_0(-435411631);
		for (int i = 0; i < imethod_20().Count; i++)
		{
			string text2 = imethod_2() + Class439.smethod_0(-435375705) + imethod_20()[i].Name + Class439.smethod_0(-435375739) + imethod_10();
			GClass47 gClass = imethod_20()[i];
			empty = string.Empty;
			text = Class439.smethod_0(-435411631);
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			GClass43.smethod_15(text2, empty, null, text, Class439.smethod_0(-435412002), string.Empty, out var string_, out var httpStatusCode_, out var _, string.Empty);
			if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
			{
				continue;
			}
			try
			{
				JsonObject obj = (JsonObject)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435413282)];
				JsonArray jsonArray = obj[Class439.smethod_0(-435410623)] as JsonArray;
				JsonArray jsonArray2 = obj[Class439.smethod_0(-435410593)] as JsonArray;
				gClass.gclass21_0.list_0.Clear();
				gClass.gclass21_0.list_1.Clear();
				for (int j = 0; j < imethod_10(); j++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[j];
					GClass41 item = new GClass41(double.Parse(jsonObject[Class439.smethod_0(-435418537)].ToString()), double.Parse(jsonObject[Class439.smethod_0(-435418556)].ToString()), j.ToString());
					gClass.gclass21_0.list_0.Add(item);
				}
				for (int k = 0; k < imethod_10(); k++)
				{
					JsonObject jsonObject2 = (JsonObject)jsonArray2[k];
					GClass41 item2 = new GClass41(double.Parse(jsonObject2[Class439.smethod_0(-435418537)].ToString()), double.Parse(jsonObject2[Class439.smethod_0(-435418556)].ToString()), k.ToString());
					gClass.gclass21_0.list_1.Add(item2);
				}
				double double_ = gClass.gclass21_0.list_0[0].double_0;
				double double_2 = gClass.gclass21_0.list_1[0].double_0;
				double double_3 = gClass.gclass21_0.list_0[0].double_1;
				double double_4 = gClass.gclass21_0.list_1[0].double_1;
				if (Math.Abs(gClass.double_4 - double_) > 1E-10 || Math.Abs(gClass.double_5 - double_2) > 1E-10 || Math.Abs(gClass.double_7 - double_4) > 1E-10 || Math.Abs(gClass.double_6 - double_3) > 1E-10)
				{
					gClass.double_4 = double_;
					gClass.double_5 = double_2;
					gClass.double_7 = double_4;
					gClass.double_6 = double_3;
					gClass.dateTime_0 = DateTime.Now;
					gClass.dateTime_1 = DateTime.Now;
					gdelegate2_0?.Invoke(this, gClass);
				}
			}
			catch (Exception ex)
			{
				imethod_43(string.Format(Class439.smethod_0(-435411747), ex.Message));
			}
		}
	}

	public string method_4(Uri uri_0, string string_4, string string_5)
	{
		string text = WebUtility.UrlEncode(uri_0.ToString()).ToLower();
		string_4 = Convert.ToBase64String(Encoding.UTF8.GetBytes(string_4 ?? string.Empty));
		string s = imethod_4() + Class439.smethod_0(-435412042) + text + string_5 + string_4;
		HMACSHA512 hMACSHA = new HMACSHA512(Convert.FromBase64String(imethod_6()));
		try
		{
			return Convert.ToBase64String(hMACSHA.ComputeHash(Encoding.UTF8.GetBytes(s)));
		}
		finally
		{
			((IDisposable)hMACSHA).Dispose();
		}
	}

	public void method_5(string string_4, string string_5, string string_6, string string_7, out string string_8, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_4);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			httpWebRequest.Accept = Class439.smethod_0(-435411665);
			httpWebRequest.Method = string_7;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
			Uri uri_ = new Uri(string_4);
			string text = imethod_12();
			string text2 = method_4(uri_, string_6, text);
			string value = Class439.smethod_0(-435375763) + imethod_4() + Class439.smethod_0(-435406277) + text2 + Class439.smethod_0(-435406277) + text;
			httpWebRequest.Headers.Add(Class439.smethod_0(-435390012), value);
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = Class439.smethod_0(-435412083);
			return;
		}
		if (string_6 != null)
		{
			StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			try
			{
				streamWriter.Write(string_6);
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
				string text3 = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				httpStatusCode_0 = ((HttpWebResponse)ex2.Response).StatusCode;
				string_8 = text3;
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
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				string string_ = imethod_2() + Class439.smethod_0(-435375746);
				text = Class439.smethod_0(-435375807) + fXOrder.ExchangeOrderId + Class439.smethod_0(-435410724);
				method_5(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				object obj = jsonObject[Class439.smethod_0(-435416198)];
				if (obj == null || !(obj.ToString() == Class439.smethod_0(-435404838)))
				{
					continue;
				}
				JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435413282)];
				jsonObject2[Class439.smethod_0(-435409928)].ToString();
				if (jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435375785))
				{
					break;
				}
				if (!(jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435419798)))
				{
					if (jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435375839))
					{
						double num = double.Parse(jsonObject2[Class439.smethod_0(-435375821)].ToString());
						double num2 = fXOrder.Volume - num;
						if (num2 > fXOrder.FilledQty)
						{
							FXOrder fXOrder2 = new FXOrder(fXOrder);
							fXOrder2.Status = ordStatus.PARTIALY_FILLED;
							fXOrder2.Volume = num2 - fXOrder.FilledQty;
							fXOrder2.FillPrice = double.Parse(jsonObject2[Class439.smethod_0(-435418537)].ToString());
							fXOrder.NumberOfFills++;
							fXOrder.FilledQty = num2;
							imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num.ToString(Class439.smethod_0(-435411092))));
							gdelegate7_0?.Invoke(this, fXOrder2);
						}
					}
					if (jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435375869))
					{
						fXOrder.FillPrice = double.Parse(jsonObject2[Class439.smethod_0(-435418537)].ToString());
						fXOrder.Status = ordStatus.FILLED;
						imethod_43(string.Format(Class439.smethod_0(-435416757), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(i);
						break;
					}
					continue;
				}
				imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
				fXOrder.Status = ordStatus.CANCELED;
				gdelegate7_0?.Invoke(this, fXOrder);
				method_3(i);
				break;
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
		string string_ = imethod_2() + Class439.smethod_0(-435375854);
		string text2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
		string text3 = fxorder_0.Volume.ToString(Class439.smethod_0(-435411075));
		string text4 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435409531));
		string symbol = fxorder_0.Symbol;
		text = Class439.smethod_0(-435375886) + symbol + Class439.smethod_0(-435375936) + text2 + Class439.smethod_0(-435375919) + text3 + Class439.smethod_0(-435410724);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			string_ = imethod_2() + Class439.smethod_0(-435375961);
			text4 = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435409531));
			text = Class439.smethod_0(-435375886) + symbol + Class439.smethod_0(-435375936) + text2 + Class439.smethod_0(-435375919) + text3 + Class439.smethod_0(-435375987) + text4 + Class439.smethod_0(-435410724);
		}
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_5(string_, text2, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				try
				{
					if (jsonObject[Class439.smethod_0(-435416198)].ToString() != Class439.smethod_0(-435404838))
					{
						imethod_43(string.Format(Class439.smethod_0(-435410919), string_2));
						fxorder_0.Comment = string_2;
						fxorder_0.Status = ordStatus.REJECTED;
						gdelegate7_0?.Invoke(this, fxorder_0);
						return false;
					}
				}
				catch (Exception)
				{
				}
				JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435413282)];
				string text5 = string.Empty;
				if (jsonObject2[Class439.smethod_0(-435416074)] != null)
				{
					text5 = jsonObject2[Class439.smethod_0(-435416074)].ToString();
				}
				if (text5 != string.Empty)
				{
					fxorder_0.ExchangeOrderId = text5.ToString();
					imethod_43(string.Format(Class439.smethod_0(-435409603), fxorder_0.ExchangeOrderId));
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_24().Add(new FXOrder(fxorder_0));
				}
				else
				{
					JsonArray jsonArray = (JsonArray)jsonObject2[Class439.smethod_0(-435395777)];
					if (jsonArray.Length == 0)
					{
						return false;
					}
					fxorder_0.ExchangeOrderId = Guid.NewGuid().ToString();
					imethod_43(string.Format(Class439.smethod_0(-435375971), fxorder_0.ExchangeOrderId, string_2));
					string_ = imethod_2() + Class439.smethod_0(-435376060);
					text = Class439.smethod_0(-435376090) + fxorder_0.Symbol + Class439.smethod_0(-435420342);
					method_5(string_, string.Empty, text, Class439.smethod_0(-435412042), out string_2, out httpStatusCode_);
					if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
					{
						jsonObject = (JsonObject)JsonConvert.Import(string_2);
						if (jsonObject[Class439.smethod_0(-435416198)].ToString() != Class439.smethod_0(-435404838))
						{
							imethod_43(Class439.smethod_0(-435376075));
							return false;
						}
						JsonArray jsonArray2 = (JsonArray)jsonObject[Class439.smethod_0(-435413282)];
						double num = 0.0;
						double num2 = 0.0;
						for (int i = 0; i < jsonArray.Length; i++)
						{
							string text6 = jsonArray[i].ToString();
							for (int j = 0; j < jsonArray2.Length; j++)
							{
								JsonObject jsonObject3 = (JsonObject)jsonArray2[j];
								if (jsonObject3[Class439.smethod_0(-435409928)].ToString() == text6)
								{
									double num3 = double.Parse(jsonObject3[Class439.smethod_0(-435410380)].ToString());
									double num4 = double.Parse(jsonObject3[Class439.smethod_0(-435418537)].ToString());
									num += num3;
									num2 += num4 * num3;
								}
							}
						}
						if (num != 0.0)
						{
							fxorder_0.FillPrice = num2 / num;
						}
						fxorder_0.Status = ordStatus.FILLED;
						imethod_43(string.Format(Class439.smethod_0(-435375128), fxorder_0.ExchangeOrderId, fxorder_0.FillPrice.ToString(Class439.smethod_0(-435411075)), num.ToString(Class439.smethod_0(-435411075)), string_2));
						gdelegate7_0?.Invoke(this, fxorder_0);
					}
				}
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
		string text = null;
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string string_ = imethod_2() + Class439.smethod_0(-435375169);
		text = Class439.smethod_0(-435375227) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435410724);
		method_5(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			try
			{
				object obj = ((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435416198)];
				if (obj == null || !(obj.ToString() == Class439.smethod_0(-435391942)))
				{
					fxorder_0.Status = ordStatus.CANCEL_REJECTED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_43(string.Format(Class439.smethod_0(-435414868), fxorder_0.ExchangeOrderId, string_2));
					return false;
				}
				imethod_43(string.Format(Class439.smethod_0(-435410126), fxorder_0.ExchangeOrderId, string_2));
			}
			catch (Exception)
			{
			}
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_2));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435375237);
		method_5(string_, string.Empty, Class439.smethod_0(-435375295), Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435413282)];
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				for (int i = 0; i < jsonArray.Length; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[i];
					if (jsonObject[Class439.smethod_0(-435410251)].ToString() == item.ToUpper())
					{
						dictionary_0.Add(item, jsonObject[Class439.smethod_0(-435420353)].ToString());
					}
				}
			}
			return;
		}
		for (int j = 0; j < jsonArray.Length; j++)
		{
			JsonObject jsonObject2 = (JsonObject)jsonArray[j];
			try
			{
				if (double.Parse(jsonObject2[Class439.smethod_0(-435420353)].ToString()) > 0.0)
				{
					dictionary_0.Add(jsonObject2[Class439.smethod_0(-435410251)].ToString(), jsonObject2[Class439.smethod_0(-435420353)].ToString());
				}
			}
			catch (Exception)
			{
			}
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		return false;
	}

	public string imethod_41(string string_4)
	{
		string string_5 = imethod_2();
		method_5(string_5, Class439.smethod_0(-435409740), null, Class439.smethod_0(-435411631), out var string_6, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_6);
			if (jsonObject[string_4] == null)
			{
				return string.Empty;
			}
			return jsonObject[string_4].ToString();
		}
		imethod_43(Class439.smethod_0(-435409775) + string_4 + Class439.smethod_0(-435409855) + string_6);
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		string text = null;
		string string_6 = imethod_2();
		text = Class439.smethod_0(-435409839) + string_4 + Class439.smethod_0(-435409882) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435409871) + string_5;
		method_5(string_6, Class439.smethod_0(-435409919), text, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			return ((JsonObject)JsonConvert.Import(string_7))[Class439.smethod_0(-435409904)].ToString();
		}
		imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_7);
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
