using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class130 : GInterface2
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
		return Class439.smethod_0(-435391175);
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

	~Class130()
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
	}

	private string method_4(string string_4)
	{
		return GClass43.smethod_9(string.Format(Class439.smethod_0(-435391225), string_4, imethod_8(), imethod_4()), imethod_6());
	}

	public void method_5(string string_4, string string_5, string string_6, out string string_7, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string text = Class439.smethod_0(-435410678);
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			string text2 = imethod_12();
			string text3 = method_4(text2);
			text = text + Class439.smethod_0(-435391209) + imethod_4() + Class439.smethod_0(-435391263) + text3 + Class439.smethod_0(-435391285) + text2 + Class439.smethod_0(-435414084);
			if (string_5 != null)
			{
				text = text + Class439.smethod_0(-435414108) + string_5;
			}
			text += Class439.smethod_0(-435410724);
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_4);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			httpWebRequest.Accept = Class439.smethod_0(-435411665);
			httpWebRequest.Method = string_6;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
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
		catch (Exception ex)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_7 = Class439.smethod_0(-435415431) + ex.Message;
			return;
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
				string text4 = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				httpStatusCode_0 = ((HttpWebResponse)ex2.Response).StatusCode;
				string_7 = text4;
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

	private void method_6(JsonArray jsonArray_0, FXOrder fxorder_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < jsonArray_0.Length; i++)
		{
			JsonObject jsonObject = (JsonObject)jsonArray_0[i];
			string key = GClass43.smethod_17(fxorder_0.Symbol, '/');
			try
			{
				double num3 = double.Parse(jsonObject[key].ToString());
				num2 += double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString()) * num3;
				num += num3;
			}
			catch (Exception)
			{
			}
		}
		if (fxorder_0.Status == ordStatus.FILLED)
		{
			fxorder_0.FillPrice = num2 / num;
		}
		else if (num > fxorder_0.FilledQty)
		{
			double num4 = fxorder_0.Volume - num;
			FXOrder fXOrder = new FXOrder(fxorder_0);
			fXOrder.Status = ordStatus.PARTIALY_FILLED;
			fXOrder.Volume = num - fxorder_0.FilledQty;
			fXOrder.FillPrice = num2 / num;
			fxorder_0.NumberOfFills++;
			fxorder_0.FilledQty = num;
			imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), num4.ToString(Class439.smethod_0(-435411092))));
			gdelegate7_0?.Invoke(this, fXOrder);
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
				string string_ = imethod_2() + Class439.smethod_0(-435391271);
				text = Class439.smethod_0(-435391315) + fXOrder.ExchangeOrderId;
				method_5(string_, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
				if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
				{
					if (imethod_24().IndexOf(fXOrder) < 0)
					{
						break;
					}
					JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
					if (jsonObject[Class439.smethod_0(-435412143)].ToString() != Class439.smethod_0(-435412143))
					{
						continue;
					}
					JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435406093)];
					if (jsonObject2[Class439.smethod_0(-435412156)] == null)
					{
						continue;
					}
					string text2 = jsonObject2[Class439.smethod_0(-435412156)].ToString();
					if (text2 == Class439.smethod_0(-435391303))
					{
						imethod_43(Class439.smethod_0(-435391311) + string_2);
						double.Parse(jsonObject2[Class439.smethod_0(-435410380)].ToString());
						double value = double.Parse(jsonObject2[Class439.smethod_0(-435391330)].ToString());
						double fillPrice = ((jsonObject2[Class439.smethod_0(-435410972)] != null) ? double.Parse(jsonObject2[Class439.smethod_0(-435410972)].ToString()) : 0.0);
						string key = Class439.smethod_0(-435391384) + GClass43.smethod_17(fXOrder.Symbol, '/') + Class439.smethod_0(-435391391);
						string key2 = Class439.smethod_0(-435391384) + GClass43.smethod_18(fXOrder.Symbol, '/') + Class439.smethod_0(-435391391);
						if (jsonObject2[key2] == null)
						{
							key2 = Class439.smethod_0(-435391364) + GClass43.smethod_18(fXOrder.Symbol, '/');
						}
						if (jsonObject2[key] != null && jsonObject2[key2] != null)
						{
							fillPrice = double.Parse(jsonObject2[key2].ToString()) / double.Parse(jsonObject2[key].ToString());
						}
						if (Math.Abs(value) < 1E-06)
						{
							fXOrder.FillPrice = fillPrice;
							fXOrder.Status = ordStatus.FILLED;
							imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
							gdelegate7_0?.Invoke(this, fXOrder);
							method_3(i);
							i = 0;
						}
					}
					else if (text2 == Class439.smethod_0(-435391413))
					{
						if (imethod_24().IndexOf(fXOrder) < 0)
						{
							break;
						}
						imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
						fXOrder.Status = ordStatus.CANCELED;
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(i);
						i = 0;
					}
					else if (!(text2 == Class439.smethod_0(-435391421)))
					{
					}
				}
				else if (httpStatusCode_ == HttpStatusCode.NotFound)
				{
					if (imethod_24().IndexOf(fXOrder) < 0)
					{
						break;
					}
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				else
				{
					imethod_43(string.Format(Class439.smethod_0(-435411413), httpStatusCode_.ToString(), fXOrder.ExchangeOrderId, GClass43.smethod_16(string_2)));
				}
			}
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435410462) + ex.StackTrace);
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
		string text = null;
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string string_ = imethod_2() + Class439.smethod_0(-435391400) + GClass43.smethod_17(fxorder_0.Symbol, '/') + Class439.smethod_0(-435412735) + GClass43.smethod_18(fxorder_0.Symbol, '/');
		string text2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		double num = fxorder_0.RequestedPrice;
		string text3 = Class439.smethod_0(-435410732);
		if (fxorder_0.Type == ordType.MARKET)
		{
			fxorder_0.PostOnly = false;
			text3 = Class439.smethod_0(-435410646);
		}
		if (fxorder_0.Type == ordType.LIMIT)
		{
			num = fxorder_0.LimitPrice;
		}
		string text4 = fxorder_0.Volume.ToString(Class439.smethod_0(-435411092));
		if (fxorder_0.Side == ordSide.BUY)
		{
			text4 = (fxorder_0.Volume * num).ToString(Class439.smethod_0(-435391441));
		}
		text = Class439.smethod_0(-435391452) + text3 + Class439.smethod_0(-435391479) + text2 + Class439.smethod_0(-435391458) + text4 + Class439.smethod_0(-435390483) + num.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435414084);
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_5(string_, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
			if (jsonObject[Class439.smethod_0(-435409468)] != null)
			{
				fxorder_0.Comment = GClass43.smethod_16(string_2);
				fxorder_0.Status = ordStatus.REJECTED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_43(string.Format(Class439.smethod_0(-435410069), jsonObject[Class439.smethod_0(-435409468)].ToString(), string_2));
				return false;
			}
			try
			{
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435409928)].ToString();
				imethod_24().Add(new FXOrder(fxorder_0));
				imethod_43(string.Format(Class439.smethod_0(-435409935), fxorder_0.ExchangeOrderId, string_2));
				fxorder_0.Status = ordStatus.OPENED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				return true;
			}
			catch (Exception ex)
			{
				fxorder_0.Comment = ex.StackTrace;
				fxorder_0.Status = ordStatus.REJECTED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_43(Class439.smethod_0(-435410009) + ex.StackTrace);
				return false;
			}
		}
		fxorder_0.Comment = GClass43.smethod_16(string_2);
		fxorder_0.Status = ordStatus.REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410069), httpStatusCode_.ToString(), GClass43.smethod_16(string_2)));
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
		string string_ = imethod_2() + Class439.smethod_0(-435390477);
		text = Class439.smethod_0(-435391315) + fxorder_0.ExchangeOrderId;
		method_5(string_, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(string.Format(Class439.smethod_0(-435410126), fxorder_0.ExchangeOrderId, string_2));
			return true;
		}
		if (!imethod_35(fxorder_0))
		{
			imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), GClass43.smethod_16(string_2)));
			fxorder_0.Status = ordStatus.CANCEL_REJECTED;
			gdelegate7_0?.Invoke(this, fxorder_0);
		}
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435390521);
		method_5(string_, null, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
		List<string> list = new List<string>();
		jsonObject.ListNames(list);
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (!(list[i] == Class439.smethod_0(-435390506)) && !(list[i] == Class439.smethod_0(-435390554)) && !(list[i] == Class439.smethod_0(-435409468)) && !(list[i].ToLower() != item.ToLower()))
					{
						double num = double.Parse(((JsonObject)jsonObject[list[i]])[Class439.smethod_0(-435420353)].ToString());
						if (num > 0.0)
						{
							dictionary_0.Add(list[i], num.ToString());
						}
					}
				}
			}
			return;
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (!(list[j] == Class439.smethod_0(-435390506)) && !(list[j] == Class439.smethod_0(-435390554)) && !(list[j] == Class439.smethod_0(-435409468)))
			{
				double num2 = double.Parse(((JsonObject)jsonObject[list[j]])[Class439.smethod_0(-435420353)].ToString());
				if (num2 > 0.0)
				{
					dictionary_0.Add(list[j], num2.ToString());
				}
			}
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		return false;
	}

	public string imethod_41(string string_4)
	{
		string string_5 = Class439.smethod_0(-435390543) + string_4 + Class439.smethod_0(-435414084);
		string string_6 = imethod_2() + Class439.smethod_0(-435390588);
		method_5(string_6, string_5, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_7);
			string text = jsonObject[Class439.smethod_0(-435412143)].ToString();
			if (text == Class439.smethod_0(-435412143))
			{
				return jsonObject[Class439.smethod_0(-435406093)].ToString();
			}
			if (text == Class439.smethod_0(-435409468))
			{
				imethod_43(string.Format(Class439.smethod_0(-435390613), string_4, jsonObject[Class439.smethod_0(-435409468)]));
			}
		}
		else
		{
			imethod_43(Class439.smethod_0(-435420399) + string_4 + Class439.smethod_0(-435409855) + string_7);
		}
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
