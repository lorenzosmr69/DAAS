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

internal sealed class Class110 : GInterface2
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
		imethod_18();
		return Class439.smethod_0(-435410282);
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

	~Class110()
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
			string text2 = imethod_2() + Class439.smethod_0(-435410358) + imethod_20()[i].Name + Class439.smethod_0(-435410341) + imethod_10() + Class439.smethod_0(-435410394) + imethod_10();
			GClass47 gClass = imethod_20()[i];
			empty = string.Empty;
			text = Class439.smethod_0(-435411631);
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			GClass43.smethod_15(text2, empty, null, text, Class439.smethod_0(-435412002), string.Empty, out var string_, out var httpStatusCode_, out var string_2, string.Empty);
			if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
			{
				try
				{
					JsonObject obj = (JsonObject)JsonConvert.Import(string_);
					JsonArray jsonArray = obj[Class439.smethod_0(-435410623)] as JsonArray;
					JsonArray jsonArray2 = obj[Class439.smethod_0(-435410593)] as JsonArray;
					gClass.gclass21_0.list_0.Clear();
					gClass.gclass21_0.list_1.Clear();
					for (int j = 0; j < imethod_10(); j++)
					{
						JsonObject jsonObject = (JsonObject)jsonArray[j];
						GClass41 item = new GClass41(double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString()), double.Parse(jsonObject[Class439.smethod_0(-435410380)].ToString()), j.ToString());
						gClass.gclass21_0.list_0.Add(item);
					}
					for (int k = 0; k < imethod_10(); k++)
					{
						JsonObject jsonObject2 = (JsonObject)jsonArray2[k];
						GClass41 item2 = new GClass41(double.Parse(jsonObject2[Class439.smethod_0(-435410972)].ToString()), double.Parse(jsonObject2[Class439.smethod_0(-435410380)].ToString()), k.ToString());
						gClass.gclass21_0.list_1.Add(item2);
					}
					double double_ = gClass.gclass21_0.list_0[0].double_0;
					double double_2 = gClass.gclass21_0.list_1[0].double_0;
					double double_3 = gClass.gclass21_0.list_0[0].double_1;
					double double_4 = gClass.gclass21_0.list_1[0].double_1;
					if (Math.Abs(gClass.double_4 - double_) > Math.Pow(10.0, -(gClass.NumDigits + 1)) || Math.Abs(gClass.double_5 - double_2) > Math.Pow(10.0, -(gClass.NumDigits + 1)) || Math.Abs(gClass.double_7 - double_4) > 1E-06 || Math.Abs(gClass.double_6 - double_3) > 1E-06)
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
			else
			{
				imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, GClass43.smethod_16(string_), string_2));
			}
		}
	}

	private string method_4(string string_4)
	{
		return string_4;
	}

	public void method_5(string string_4, string string_5, string string_6, string string_7, out string string_8, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string requestUriString = string_4 + string_5;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			httpWebRequest.Method = string_7;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
			string value = imethod_12();
			string value2 = GClass43.smethod_9(imethod_4() + method_4(string_6), imethod_6());
			if (string_6 != null)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(string_6);
				httpWebRequest.ContentLength = bytes.Length;
			}
			httpWebRequest.Headers.Add(Class439.smethod_0(-435410431), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435410403), value2);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435409426), value);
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
				string text = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				httpStatusCode_0 = ((HttpWebResponse)ex2.Response).StatusCode;
				string_8 = text;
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
				string string_2 = imethod_2();
				method_5(string_2, Class439.smethod_0(-435409416) + fXOrder.ExchangeOrderId + Class439.smethod_0(-435412735), string_, Class439.smethod_0(-435411631), out var string_3, out var httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_3 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_3);
				if (string_3.IndexOf(Class439.smethod_0(-435409419)) >= 0 && jsonObject[Class439.smethod_0(-435409468)] != null)
				{
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_3));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
					continue;
				}
				int num = int.Parse(jsonObject[Class439.smethod_0(-435412156)].ToString());
				if (num == 1)
				{
					continue;
				}
				if (num == 2)
				{
					double num2 = 0.0;
					double num3 = 0.0;
					if (jsonObject[Class439.smethod_0(-435409456)] != null)
					{
						JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435409456)];
						for (int j = 0; j < jsonArray.Count; j++)
						{
							JsonObject jsonObject2 = (JsonObject)jsonArray[j];
							num2 += double.Parse(jsonObject2[Class439.smethod_0(-435410972)].ToString()) * double.Parse(jsonObject2[Class439.smethod_0(-435410380)].ToString());
							num3 += double.Parse(jsonObject2[Class439.smethod_0(-435410380)].ToString());
						}
						FXOrder fXOrder2 = new FXOrder(fXOrder);
						fXOrder2.Status = ordStatus.PARTIALY_FILLED;
						fXOrder2.Volume = num3 - fXOrder.FilledQty;
						fXOrder2.FillPrice = num2;
						double num4 = fXOrder.Volume - fXOrder2.Volume;
						imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num4.ToString(Class439.smethod_0(-435411092)), string_3));
						gdelegate7_0?.Invoke(this, fXOrder2);
					}
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_3));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				if (num != 3)
				{
					continue;
				}
				double num5 = 0.0;
				if (jsonObject[Class439.smethod_0(-435409456)] != null)
				{
					JsonArray jsonArray2 = (JsonArray)jsonObject[Class439.smethod_0(-435409456)];
					for (int k = 0; k < jsonArray2.Count; k++)
					{
						JsonObject jsonObject3 = (JsonObject)jsonArray2[k];
						num5 += double.Parse(jsonObject3[Class439.smethod_0(-435410972)].ToString()) * double.Parse(jsonObject3[Class439.smethod_0(-435410380)].ToString());
					}
				}
				else
				{
					num5 = double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString());
				}
				fXOrder.FillPrice = num5 / fXOrder.Volume;
				fXOrder.Status = ordStatus.FILLED;
				imethod_43(string.Format(Class439.smethod_0(-435409491), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075))));
				gdelegate7_0?.Invoke(this, fXOrder);
				method_3(i);
				i = 0;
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
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string text = null;
		string string_ = imethod_2();
		string text2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
		string text3 = fxorder_0.Volume.ToString(Class439.smethod_0(-435411075));
		string text4 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435409531));
		string symbol = fxorder_0.Symbol;
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text4 = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435411092));
		}
		text = string.Format(Class439.smethod_0(-435409557), text3, symbol, text4, text2);
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_5(string_, Class439.smethod_0(-435409416), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				try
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
				catch (Exception)
				{
				}
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435409625)].ToString();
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
		string text = null;
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string string_ = imethod_2();
		text = Class439.smethod_0(-435409634) + fxorder_0.ExchangeOrderId;
		method_5(string_, Class439.smethod_0(-435409685), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(string.Format(Class439.smethod_0(-435409665), fxorder_0.ExchangeOrderId, string_2));
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_2));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		string string_ = imethod_2();
		method_5(string_, Class439.smethod_0(-435409734), null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_2);
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				for (int i = 0; i < jsonArray.Length; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[i];
					if (jsonObject[Class439.smethod_0(-435410251)].ToString() == item)
					{
						dictionary_0.Add(jsonObject[Class439.smethod_0(-435410251)].ToString(), jsonObject[Class439.smethod_0(-435410300)].ToString());
					}
				}
			}
			return;
		}
		for (int j = 0; j < jsonArray.Length; j++)
		{
			JsonObject jsonObject2 = (JsonObject)jsonArray[j];
			if (double.Parse(jsonObject2[Class439.smethod_0(-435410300)].ToString()) > 0.0)
			{
				dictionary_0.Add(jsonObject2[Class439.smethod_0(-435410251)].ToString(), jsonObject2[Class439.smethod_0(-435410300)].ToString());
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
