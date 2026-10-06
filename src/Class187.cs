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

internal sealed class Class187 : GInterface2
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
			return Class439.smethod_0(-435417934);
		}
		return Class439.smethod_0(-435418006);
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

	~Class187()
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
		string text = null;
		for (int i = 0; i < imethod_20().Count; i++)
		{
			GClass47 gClass = imethod_20()[i];
			string text2 = imethod_2() + Class439.smethod_0(-435410358) + gClass.Name;
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			GClass43.smethod_15(text2, string.Empty, text, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
			if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
			{
				try
				{
					JsonObject obj = (JsonObject)JsonConvert.Import(string_);
					JsonArray jsonArray = (JsonArray)obj[Class439.smethod_0(-435410593)];
					JsonArray jsonArray2 = (JsonArray)obj[Class439.smethod_0(-435410623)];
					if (jsonArray.Length != 0 && jsonArray2.Length != 0)
					{
						JsonObject jsonObject = (JsonObject)jsonArray[0];
						JsonObject obj2 = (JsonObject)jsonArray2[0];
						double num = double.Parse(obj2[Class439.smethod_0(-435418046)].ToString());
						double num2 = double.Parse(jsonObject[Class439.smethod_0(-435418046)].ToString());
						double num3 = double.Parse(obj2[Class439.smethod_0(-435418018)].ToString());
						double num4 = double.Parse(jsonObject[Class439.smethod_0(-435418018)].ToString());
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
				catch (Exception ex)
				{
					imethod_43(string.Format(Class439.smethod_0(-435411747), ex.Message));
				}
			}
			else
			{
				imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, string_, string_2));
			}
		}
	}

	public void method_4(string string_4, string string_5, string string_6, string string_7, out string string_8, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(imethod_2() + string_5);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			httpWebRequest.Method = string_7;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
			byte[] bytes = Encoding.UTF8.GetBytes(string_6);
			httpWebRequest.ContentLength = bytes.Length;
			httpWebRequest.Headers.Add(Class439.smethod_0(-435418065), imethod_4());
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
			string text = null;
			for (int i = 0; i < imethod_24().Count; i++)
			{
				FXOrder fXOrder = imethod_24()[i];
				string string_ = imethod_2();
				text = Class439.smethod_0(-435418064) + fXOrder.Symbol;
				method_4(string_, Class439.smethod_0(-435418107), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
				bool flag = false;
				if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
				{
					JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_2);
					for (int j = 0; j < jsonArray.Count; j++)
					{
						if (((JsonObject)jsonArray[j])[Class439.smethod_0(-435417108)].ToString() == fXOrder.ExchangeOrderId)
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					continue;
				}
				text = Class439.smethod_0(-435417102) + fXOrder.ExchangeOrderId;
				method_4(string_, Class439.smethod_0(-435417146), text, Class439.smethod_0(-435412042), out string_2, out httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				if (string_2.IndexOf(Class439.smethod_0(-435409419)) >= 0 && ((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435409468)] != null)
				{
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
					continue;
				}
				JsonArray jsonArray2 = (JsonArray)JsonConvert.Import(string_2);
				if (jsonArray2.Count != 0)
				{
					double num = 0.0;
					for (int k = 0; k < jsonArray2.Count; k++)
					{
						JsonObject jsonObject = (JsonObject)jsonArray2[k];
						num += double.Parse(jsonObject[Class439.smethod_0(-435418537)].ToString()) * double.Parse(jsonObject[Class439.smethod_0(-435410380)].ToString());
					}
					fXOrder.FillPrice = num / fXOrder.Volume;
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435409491), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075))));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
					continue;
				}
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
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		return method_5(fxorder_0);
	}

	private bool method_5(FXOrder fxorder_0)
	{
		string text = null;
		string string_ = imethod_2();
		string text2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
		string text3 = fxorder_0.Volume.ToString(Class439.smethod_0(-435411075));
		string text4 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435409531));
		string text5 = Class439.smethod_0(-435417170) + fxorder_0.Symbol;
		string text6 = Class439.smethod_0(-435410646);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text6 = Class439.smethod_0(-435417180);
			text4 = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435409531));
		}
		text = string.Format(Class439.smethod_0(-435417162), text5, text2, text6, text3, text4);
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_4(string_, Class439.smethod_0(-435417228), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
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
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435417108)].ToString();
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

	private bool method_6(FXOrder fxorder_0)
	{
		string text = null;
		string string_ = imethod_2();
		string string_2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435417301) : Class439.smethod_0(-435417253));
		string arg = fxorder_0.Volume.ToString(Class439.smethod_0(-435411075));
		string arg2 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435409531));
		string symbol = fxorder_0.Symbol;
		if (fxorder_0.Type == ordType.LIMIT)
		{
			string_2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435417301) : Class439.smethod_0(-435417253));
			arg2 = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435409531));
		}
		if (fxorder_0.Type == ordType.MARKET)
		{
			string_2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435417301) : Class439.smethod_0(-435417253));
			arg2 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435409531));
		}
		text = string.Format(Class439.smethod_0(-435417288), symbol, arg2, arg);
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_4(string_, string_2, text, Class439.smethod_0(-435412042), out var string_3, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_3 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_3);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_3);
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
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435417108)].ToString();
				if (fxorder_0.Type == ordType.MARKET)
				{
					JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435417324)];
					if (jsonArray != null && jsonArray.Count > 0)
					{
						JsonObject jsonObject2 = (JsonObject)jsonArray[0];
						fxorder_0.FillPrice = double.Parse(jsonObject2[Class439.smethod_0(-435418537)].ToString());
						fxorder_0.Status = ordStatus.FILLED;
						imethod_43(string.Format(Class439.smethod_0(-435409491), fxorder_0.ExchangeOrderId, fxorder_0.FillPrice.ToString(Class439.smethod_0(-435411075))));
						gdelegate7_0?.Invoke(this, fxorder_0);
					}
					else
					{
						imethod_43(string.Format(Class439.smethod_0(-435409603), fxorder_0.ExchangeOrderId));
						fxorder_0.Status = ordStatus.OPENED;
						gdelegate7_0?.Invoke(this, fxorder_0);
						imethod_24().Add(fxorder_0);
					}
				}
				else
				{
					imethod_43(string.Format(Class439.smethod_0(-435409603), fxorder_0.ExchangeOrderId));
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_24().Add(fxorder_0);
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
		fxorder_0.Comment = string_3;
		fxorder_0.Status = ordStatus.REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410069), httpStatusCode_.ToString(), string_3));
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
		string string_ = imethod_2() + Class439.smethod_0(-435417346);
		text = Class439.smethod_0(-435417102) + fxorder_0.ExchangeOrderId;
		method_4(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				object obj = jsonObject[Class439.smethod_0(-435416198)];
				if (obj != null && obj.ToString() == Class439.smethod_0(-435416498))
				{
					double num = double.Parse(jsonObject[Class439.smethod_0(-435410380)].ToString());
					for (int j = 0; j < imethod_24().Count; j++)
					{
						if (imethod_24()[j].ExchangeOrderId == fxorder_0.ExchangeOrderId && !(Math.Abs(num - imethod_24()[j].Volume) > 1E-06))
						{
							fxorder_0.ClientOrderId = imethod_24()[j].ClientOrderId;
							fxorder_0.Symbol = imethod_24()[j].Symbol;
							fxorder_0.FillPrice = imethod_24()[j].FillPrice;
							fxorder_0.LimitPrice = imethod_24()[j].LimitPrice;
							fxorder_0.Volume = imethod_24()[j].Volume;
							fxorder_0.Status = ordStatus.CANCELED;
							fxorder_0.Type = imethod_24()[j].Type;
							imethod_43(string.Format(Class439.smethod_0(-435419618), fxorder_0.ExchangeOrderId, string_2));
							gdelegate7_0?.Invoke(this, fxorder_0);
							method_3(j);
							return true;
						}
					}
					imethod_43(string.Format(Class439.smethod_0(-435410126), fxorder_0.ExchangeOrderId, string_2));
				}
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
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		return false;
	}

	public string imethod_41(string string_4)
	{
		string string_5 = imethod_2();
		method_4(string_5, Class439.smethod_0(-435409740), null, Class439.smethod_0(-435411631), out var string_6, out var httpStatusCode_);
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
		method_4(string_6, Class439.smethod_0(-435409919), text, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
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
