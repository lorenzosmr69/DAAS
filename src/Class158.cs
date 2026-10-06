using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class158 : GInterface2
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
		return Class439.smethod_0(-435404054);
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

	~Class158()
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

	public static string smethod_0(ulong ulong_1, string string_4)
	{
		return GClass43.smethod_8(ulong_1.ToString(), string_4);
	}

	private ulong method_4()
	{
		return (ulong)(DateTime.UtcNow - dateTime_0).TotalMilliseconds;
	}

	public void method_5(string string_4, string string_5, string string_6, out string string_7, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string_7 = string.Empty;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(imethod_2() + string_4);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			httpWebRequest.Accept = Class439.smethod_0(-435411665);
			httpWebRequest.Method = string_6;
			httpWebRequest.Proxy = null;
			ulong_0 = method_4();
			string value = smethod_0(ulong_0, imethod_6());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435404081), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435404065), value);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435409426), ulong_0.ToString());
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_7 = Class439.smethod_0(-435412083);
		}
		if (string_5 != null)
		{
			StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			try
			{
				streamWriter.Write(string_5);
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
			string_7 = streamReader.ReadToEnd();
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
				string_7 = text;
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
				string string_2 = Class439.smethod_0(-435404115) + imethod_24()[i].ExchangeOrderId;
				if (!fXOrder.Symbol.Contains(Class439.smethod_0(-435412735)))
				{
					string_2 = Class439.smethod_0(-435404148) + fXOrder.Symbol;
				}
				string string_3 = string.Empty;
				HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
				method_5(string_2, string_, Class439.smethod_0(-435411631), out string_3, out httpStatusCode_);
				if (httpStatusCode_ == HttpStatusCode.OK && string_3 != Class439.smethod_0(-435411713))
				{
					if (imethod_24().IndexOf(fXOrder) < 0)
					{
						break;
					}
					JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_3);
					double num = double.Parse(jsonObject[Class439.smethod_0(-435418556)].ToString());
					double num2 = double.Parse(jsonObject[Class439.smethod_0(-435404184)].ToString());
					if (jsonObject[Class439.smethod_0(-435409456)] == null)
					{
						continue;
					}
					JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435409456)];
					double num3 = 0.0;
					double num4 = 0.0;
					bool flag = false;
					for (int j = 0; j < jsonArray.Length; j++)
					{
						JsonObject jsonObject2 = (JsonObject)jsonArray[j];
						if (!(jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435404173)))
						{
							if (jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435396581))
							{
								flag = true;
							}
							else if (jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435404212))
							{
								num3 += double.Parse(jsonObject2[Class439.smethod_0(-435404196)].ToString());
								num4 += num3 * double.Parse(jsonObject2[Class439.smethod_0(-435416478)].ToString());
							}
						}
					}
					if (num3 > 0.0)
					{
						fXOrder.FillPrice = num4 / num3;
					}
					if (num2 > fXOrder.FilledQty && num2 < num)
					{
						double num5 = num - num2;
						FXOrder fXOrder2 = new FXOrder(fXOrder);
						fXOrder2.Status = ordStatus.PARTIALY_FILLED;
						fXOrder2.Volume = num2 - fXOrder.FilledQty;
						fXOrder2.FillPrice = fXOrder.FillPrice;
						fXOrder.NumberOfFills++;
						fXOrder.FilledQty = num2;
						imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num5.ToString(Class439.smethod_0(-435411092))));
						gdelegate7_0?.Invoke(this, fXOrder2);
					}
					else if (num == num2)
					{
						fXOrder.Status = ordStatus.FILLED;
						imethod_43(string.Format(Class439.smethod_0(-435416757), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_3));
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(i);
						i = 0;
						continue;
					}
					if (flag)
					{
						imethod_43(string.Format(Class439.smethod_0(-435394834), fXOrder.ExchangeOrderId, string_3));
						fXOrder.Status = ordStatus.CANCELED;
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(i);
						i = 0;
					}
				}
				else if (httpStatusCode_ == HttpStatusCode.InternalServerError)
				{
					imethod_43(string.Format(Class439.smethod_0(-435394834), fXOrder.ExchangeOrderId, string_3));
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
		return false;
	}

	public bool imethod_33(FXOrder fxorder_0)
	{
		string text = null;
		bool flag = !fxorder_0.Symbol.Contains(Class439.smethod_0(-435412735));
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string string_ = Class439.smethod_0(-435404383);
		JsonObject jsonObject = new JsonObject();
		if (flag)
		{
			string_ = Class439.smethod_0(-435404253);
			jsonObject.Add(Class439.smethod_0(-435404273), fxorder_0.Symbol.Replace(Class439.smethod_0(-435404260), string.Empty));
			jsonObject.Add(Class439.smethod_0(-435403285), fxorder_0.Closing ? Class439.smethod_0(-435393728) : Class439.smethod_0(-435396596));
			jsonObject.Add(Class439.smethod_0(-435403268), (fxorder_0.Side == ordSide.BUY) ? Class439.smethod_0(-435403297) : Class439.smethod_0(-435403325));
			jsonObject.Add(Class439.smethod_0(-435405616), Class439.smethod_0(-435410646));
			jsonObject.Add(Class439.smethod_0(-435418556), fxorder_0.Volume);
			text = jsonObject.ToString();
		}
		else
		{
			jsonObject.Add(Class439.smethod_0(-435397549), fxorder_0.Symbol);
			jsonObject.Add(Class439.smethod_0(-435391893), fxorder_0.Side.ToString().ToLower());
			jsonObject.Add(Class439.smethod_0(-435405616), fxorder_0.Type.ToString().ToLower());
			jsonObject.Add(Class439.smethod_0(-435418556), fxorder_0.Volume);
			if (fxorder_0.Type == ordType.LIMIT)
			{
				jsonObject.Add(Class439.smethod_0(-435410972), fxorder_0.LimitPrice);
			}
			text = jsonObject.ToString();
		}
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_5(string_, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject2 = (JsonObject)JsonConvert.Import(string_2);
				if (!flag)
				{
					fxorder_0.ExchangeOrderId = jsonObject2[Class439.smethod_0(-435416074)].ToString();
				}
				else
				{
					fxorder_0.ExchangeOrderId = jsonObject2[Class439.smethod_0(-435403350)].ToString();
				}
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
				fxorder_0.Symbol = imethod_24()[i].Symbol;
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string string_ = Class439.smethod_0(-435394777) + fxorder_0.ExchangeOrderId;
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_5(string_, text, Class439.smethod_0(-435410143), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			if (((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435416198)].ToString() == Class439.smethod_0(-435404838))
			{
				imethod_43(string.Format(Class439.smethod_0(-435409665), fxorder_0.ExchangeOrderId, string_2));
				return true;
			}
			fxorder_0.Status = ordStatus.CANCEL_REJECTED;
			gdelegate7_0?.Invoke(this, fxorder_0);
			imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_2));
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_2));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_2)
	{
		method_5(Class439.smethod_0(-435403353), null, Class439.smethod_0(-435411631), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435415740)];
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				for (int i = 0; i < jsonArray.Length; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[i];
					if (jsonObject[Class439.smethod_0(-435415721)].ToString() == item.ToUpper())
					{
						dictionary_2.Add(item, jsonObject[Class439.smethod_0(-435415773)].ToString());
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
				if (double.Parse(jsonObject2[Class439.smethod_0(-435404419)].ToString()) > 0.0)
				{
					dictionary_2.Add(jsonObject2[Class439.smethod_0(-435403392)].ToString(), jsonObject2[Class439.smethod_0(-435404419)].ToString());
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
		string text = null;
		string text2 = Class439.smethod_0(-435416158);
		string string_5 = imethod_2() + text2;
		text = Class439.smethod_0(-435416191) + string_4 + Class439.smethod_0(-435416174);
		method_5(string_5, text, Class439.smethod_0(-435411631), out var string_6, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_6);
			if (bool.Parse(jsonObject[Class439.smethod_0(-435416198)].ToString()))
			{
				return jsonObject[Class439.smethod_0(-435416204)].ToString();
			}
		}
		else
		{
			imethod_43(Class439.smethod_0(-435409775) + string_4 + Class439.smethod_0(-435409855) + string_6);
		}
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		string text = null;
		string text2 = Class439.smethod_0(-435416250);
		string string_6 = imethod_2() + text2;
		text = Class439.smethod_0(-435416191) + string_4 + Class439.smethod_0(-435409871) + string_5 + Class439.smethod_0(-435409882) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435416285);
		method_5(string_6, text, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_7);
			if (bool.Parse(jsonObject[Class439.smethod_0(-435416198)].ToString()))
			{
				string text3 = jsonObject[Class439.smethod_0(-435409928)].ToString();
				imethod_43(Class439.smethod_0(-435416292) + text3);
				return text3;
			}
			imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + jsonObject[Class439.smethod_0(-435416370)].ToString());
		}
		else
		{
			imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_7);
		}
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
