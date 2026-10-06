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

internal sealed class Class555 : GInterface2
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
		return Class439.smethod_0(-435404491);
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

	~Class555()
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

	private void method_3()
	{
		try
		{
			dictionary_1.Clear();
			dictionary_2.Clear();
			dictionary_0.Clear();
			GClass43.smethod_15(Class439.smethod_0(-435404528), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var _, string.Empty);
			if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
			{
				JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435409041)];
				for (int i = 0; i < jsonArray.Length; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[i];
					string text = jsonObject[Class439.smethod_0(-435409031)].ToString();
					dictionary_1.Add(text, Class439.smethod_0(-435409133) + jsonObject[Class439.smethod_0(-435404605)]);
					dictionary_2.Add(text, Class439.smethod_0(-435409133) + jsonObject[Class439.smethod_0(-435404631)]);
					dictionary_0.Add(text.ToUpper(), Class439.smethod_0(-435409133) + jsonObject[Class439.smethod_0(-435404618)]);
				}
			}
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435409165) + ex.Message);
		}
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
		GClass43.smethod_15(imethod_2() + Class439.smethod_0(-435409240), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_);
				for (int i = 0; i < imethod_20().Count; i++)
				{
					GClass47 gClass = imethod_20()[i];
					for (int j = 0; j < jsonArray.Length; j++)
					{
						JsonObject jsonObject = (JsonObject)jsonArray[j];
						if (jsonObject[Class439.smethod_0(-435409031)].ToString() == gClass.Name)
						{
							double num = double.Parse(jsonObject[Class439.smethod_0(-435409226)].ToString());
							double num2 = double.Parse(jsonObject[Class439.smethod_0(-435409279)].ToString());
							double num3 = double.Parse(jsonObject[Class439.smethod_0(-435409264)].ToString());
							double num4 = double.Parse(jsonObject[Class439.smethod_0(-435409299)].ToString());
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
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			string_6 = ((string_6 == null) ? (Class439.smethod_0(-435409313) + imethod_12()) : (string_6 + Class439.smethod_0(-435409335) + imethod_12()));
			string text = BitConverter.ToString(GClass43.smethod_5(Encoding.UTF8.GetBytes(string_6), Encoding.UTF8.GetBytes(imethod_6()))).Replace(Class439.smethod_0(-435405027), string.Empty);
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_4 + Class439.smethod_0(-435409364) + string_6 + Class439.smethod_0(-435409372) + text);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.Method = string_7;
			httpWebRequest.Proxy = null;
			httpWebRequest.Headers.Add(Class439.smethod_0(-435404645), imethod_4());
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = Class439.smethod_0(-435412083);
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
				string text2 = Class439.smethod_0(-435409383);
				if (imethod_24()[i].Margin != 0)
				{
					text2 = Class439.smethod_0(-435404689);
				}
				string string_ = imethod_2() + text2;
				text = Class439.smethod_0(-435416595) + fXOrder.Symbol.ToUpper() + Class439.smethod_0(-435416577) + fXOrder.ExchangeOrderId + string.Format(Class439.smethod_0(-435416625), 59000);
				string string_2 = string.Empty;
				HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
				method_6(string_, string.Empty, text, Class439.smethod_0(-435411631), out string_2, out httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				string text3 = jsonObject[Class439.smethod_0(-435412156)].ToString();
				double num = double.Parse(jsonObject[Class439.smethod_0(-435416623)].ToString());
				if (text3 == Class439.smethod_0(-435416665))
				{
					fXOrder.FillPrice = double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString());
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435416757), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_4(i);
					i = 0;
					continue;
				}
				if (num > fXOrder.FilledQty)
				{
					fXOrder.FillPrice = double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString());
					double num2 = fXOrder.Volume - num;
					FXOrder fXOrder2 = new FXOrder(fXOrder);
					fXOrder2.Status = ordStatus.PARTIALY_FILLED;
					fXOrder2.Volume = num - fXOrder.FilledQty;
					fXOrder2.FillPrice = fXOrder.FillPrice;
					fXOrder.NumberOfFills++;
					fXOrder.FilledQty = num;
					imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num2.ToString(Class439.smethod_0(-435411092))));
					gdelegate7_0?.Invoke(this, fXOrder2);
				}
				if (text3 == Class439.smethod_0(-435416895) || text3 == Class439.smethod_0(-435416880))
				{
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_4(i);
					i = 0;
				}
				if (text3 == Class439.smethod_0(-435416926))
				{
					imethod_43(string.Format(Class439.smethod_0(-435411355), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.REJECTED;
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

	public bool imethod_33(FXOrder fxorder_0)
	{
		string text = null;
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string text2 = Class439.smethod_0(-435409383);
		if (fxorder_0.Margin != 0)
		{
			text2 = Class439.smethod_0(-435404689);
		}
		string string_ = imethod_2() + text2;
		string text3 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435416937) : Class439.smethod_0(-435416935));
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		string text4 = Class439.smethod_0(-435416990);
		string text5 = Class439.smethod_0(-435409531);
		try
		{
			if (dictionary_0[fxorder_0.Symbol.ToUpper()] != null)
			{
				text5 = dictionary_0[fxorder_0.Symbol.ToUpper()];
			}
		}
		catch
		{
		}
		string text6 = fxorder_0.RequestedPrice.ToString(text5);
		string text7 = Class439.smethod_0(-435416961);
		try
		{
			if (dictionary_2[fxorder_0.Symbol.ToUpper()] != null)
			{
				text7 = dictionary_2[fxorder_0.Symbol.ToUpper()];
			}
		}
		catch
		{
		}
		string text8 = fxorder_0.Volume.ToString(text7);
		if (fxorder_0.Type == ordType.MARKET && fxorder_0.Side == ordSide.BUY)
		{
			try
			{
				if (dictionary_1[fxorder_0.Symbol.ToUpper()] != null)
				{
					text7 = dictionary_1[fxorder_0.Symbol.ToUpper()];
				}
			}
			catch
			{
			}
			text8 = (fxorder_0.Volume * fxorder_0.RequestedPrice).ToString(text7);
		}
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text4 = Class439.smethod_0(-435404726);
			text6 = fxorder_0.LimitPrice.ToString(text5);
			if (fxorder_0.TimeInForce == ordTimeInForce.FOK)
			{
				text4 = Class439.smethod_0(-435417615);
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.IOC)
			{
				text4 = Class439.smethod_0(-435417621);
			}
		}
		string text9 = Class439.smethod_0(-435417050) + text8;
		if (fxorder_0.Type == ordType.MARKET && fxorder_0.Side == ordSide.BUY)
		{
			text9 = Class439.smethod_0(-435416528) + text8;
		}
		text = Class439.smethod_0(-435416595) + fxorder_0.Symbol.ToUpper() + Class439.smethod_0(-435417000) + text3 + Class439.smethod_0(-435417003) + text4 + text9 + Class439.smethod_0(-435417061) + text6 + string.Format(Class439.smethod_0(-435416625), 59000);
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_6(string_, text2, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435416074)].ToString();
				imethod_43(string.Format(Class439.smethod_0(-435409603), fxorder_0.ExchangeOrderId));
				fxorder_0.Status = ordStatus.OPENED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				double num = double.Parse(jsonObject[Class439.smethod_0(-435404712)].ToString());
				if (num != 0.0)
				{
					fxorder_0.Volume = num;
				}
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
		string text2 = Class439.smethod_0(-435409383);
		string string_ = imethod_2() + text2;
		text = Class439.smethod_0(-435416595) + fxorder_0.Symbol.ToUpper() + Class439.smethod_0(-435416577) + fxorder_0.ExchangeOrderId + string.Format(Class439.smethod_0(-435416625), 59000);
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_6(string_, string.Empty, text, Class439.smethod_0(-435410143), out var string_2, out var httpStatusCode_);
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

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_3)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435404758);
		method_6(string_, string.Empty, null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435415740)];
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				for (int i = 0; i < jsonArray.Length; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[i];
					if (jsonObject[Class439.smethod_0(-435415721)].ToString() == item.ToUpper())
					{
						dictionary_3.Add(item, jsonObject[Class439.smethod_0(-435415773)].ToString());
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
				if (double.Parse(jsonObject2[Class439.smethod_0(-435415773)].ToString()) > 0.0)
				{
					dictionary_3.Add(jsonObject2[Class439.smethod_0(-435415721)].ToString(), jsonObject2[Class439.smethod_0(-435415773)].ToString());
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
		method_6(string_5, string.Empty, text, Class439.smethod_0(-435411631), out var string_6, out var httpStatusCode_);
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
		method_6(string_6, string.Empty, text, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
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
		method_3();
		return true;
	}
}
