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

internal sealed class Class519 : GInterface2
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

	private HMACSHA256 hmacsha256_0;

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
		return Class439.smethod_0(-435419329);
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

	~Class519()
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
		hmacsha256_0 = new HMACSHA256(Encoding.UTF8.GetBytes(imethod_6()));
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
			GClass43.smethod_15(imethod_2() + Class439.smethod_0(-435419375) + gClass.Name + Class439.smethod_0(-435412735), string.Empty, text, Class439.smethod_0(-435411631), Class439.smethod_0(-435412002), string.Empty, out var string_, out var httpStatusCode_, out var string_2, string.Empty);
			if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
			{
				try
				{
					JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
					if (jsonObject[Class439.smethod_0(-435411770)] != null && jsonObject[Class439.smethod_0(-435411765)] != null)
					{
						JsonArray obj = (JsonArray)jsonObject[Class439.smethod_0(-435411770)];
						JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435411765)];
						JsonArray jsonArray2 = (JsonArray)obj[0];
						JsonArray jsonArray3 = (JsonArray)jsonArray[0];
						gClass.double_4 = double.Parse(jsonArray2[0].ToString());
						gClass.double_6 = double.Parse(jsonArray2[1].ToString());
						gClass.double_5 = double.Parse(jsonArray3[0].ToString());
						gClass.double_7 = double.Parse(jsonArray3[1].ToString());
						gClass.dateTime_0 = DateTime.Now;
						gClass.dateTime_1 = DateTime.Now;
						gdelegate2_0?.Invoke(this, gClass);
					}
				}
				catch (Exception ex)
				{
					imethod_43(string.Format(Class439.smethod_0(-435411747), ex.Message));
					gClass.double_4 = 0.0;
					gClass.double_5 = 0.0;
				}
			}
			else
			{
				imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, GClass43.smethod_16(string_), string_2));
			}
		}
	}

	public void method_4(string string_4, string string_5, string string_6, string string_7, out string string_8, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_4);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			httpWebRequest.Method = string_7;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
			string text = imethod_12();
			string s = text + imethod_8() + imethod_4();
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			s = GClass43.smethod_13(hmacsha256_0.ComputeHash(bytes)).ToUpper();
			string_6 = ((string_6 == null) ? string.Format(Class439.smethod_0(-435419420), imethod_4(), text, s) : (string.Format(Class439.smethod_0(-435419420), imethod_4(), text, s) + string_6));
			byte[] bytes2 = Encoding.UTF8.GetBytes(string_6);
			httpWebRequest.ContentLength = bytes2.Length;
			httpWebRequest.Proxy = null;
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

	private void method_5(JsonArray jsonArray_0, FXOrder fxorder_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < jsonArray_0.Length; i++)
		{
			JsonObject jsonObject = (JsonObject)jsonArray_0[i];
			string key = fxorder_0.Symbol.Substring(0, 3);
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
				string string_ = imethod_2() + Class439.smethod_0(-435419426);
				text = Class439.smethod_0(-435419485) + fXOrder.ExchangeOrderId;
				method_4(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				_ = jsonObject[Class439.smethod_0(-435412156)];
				string text2 = jsonObject[Class439.smethod_0(-435412156)].ToString();
				if (text2 == Class439.smethod_0(-435419458))
				{
					JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435419467)];
					if (jsonArray != null && jsonArray.Length > 0)
					{
						method_5(jsonArray, fXOrder);
					}
					continue;
				}
				if (text2 == Class439.smethod_0(-435419798))
				{
					JsonArray jsonArray2 = (JsonArray)jsonObject[Class439.smethod_0(-435419467)];
					if (jsonArray2 != null && jsonArray2.Length > 0)
					{
						method_5(jsonArray2, fXOrder);
					}
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				if (text2 == Class439.smethod_0(-435419496))
				{
					JsonArray jsonArray3 = (JsonArray)jsonObject[Class439.smethod_0(-435419467)];
					fXOrder.Status = ordStatus.FILLED;
					if (jsonArray3 != null && jsonArray3.Length > 0)
					{
						method_5(jsonArray3, fXOrder);
					}
					imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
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
		try
		{
			string text = null;
			string string_ = imethod_2() + Class439.smethod_0(-435419426);
			text = Class439.smethod_0(-435419485) + fxorder_0.ExchangeOrderId;
			method_4(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
			if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
			{
				JsonObject obj = (JsonObject)JsonConvert.Import(string_2);
				_ = obj[Class439.smethod_0(-435412156)];
				string text2 = obj[Class439.smethod_0(-435412156)].ToString();
				if (text2 == Class439.smethod_0(-435419458))
				{
					return false;
				}
				if (text2 == Class439.smethod_0(-435419798))
				{
					imethod_43(string.Format(Class439.smethod_0(-435411292), fxorder_0.ExchangeOrderId, string_2));
					fxorder_0.Status = ordStatus.CANCELED;
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435410470) + ex.StackTrace);
		}
		return false;
	}

	public bool imethod_35(FXOrder fxorder_0)
	{
		return true;
	}

	public bool imethod_33(FXOrder fxorder_0)
	{
		string text = null;
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string arg = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
		string string_ = imethod_2() + string.Format(Class439.smethod_0(-435419541), arg, fxorder_0.Symbol);
		text = Class439.smethod_0(-435409882) + fxorder_0.Volume.ToString(Class439.smethod_0(-435411075));
		if (fxorder_0.Type == ordType.LIMIT)
		{
			string_ = imethod_2() + string.Format(Class439.smethod_0(-435419534), arg, fxorder_0.Symbol);
			text = Class439.smethod_0(-435409882) + fxorder_0.Volume.ToString(Class439.smethod_0(-435411075)) + Class439.smethod_0(-435417061) + fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410750));
		}
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_4(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + GClass43.smethod_16(string_2));
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				try
				{
					if (jsonObject[Class439.smethod_0(-435412156)] != null && jsonObject[Class439.smethod_0(-435412156)].ToString().ToString() == Class439.smethod_0(-435409468))
					{
						string text2 = ((JsonObject)jsonObject[Class439.smethod_0(-435419582)]).ToString();
						imethod_43(string.Format(Class439.smethod_0(-435410919), text2));
						fxorder_0.Comment = text2;
						fxorder_0.Status = ordStatus.REJECTED;
						gdelegate7_0?.Invoke(this, fxorder_0);
						return false;
					}
				}
				catch (Exception)
				{
				}
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435409928)].ToString();
				double num = ((jsonObject[Class439.smethod_0(-435410972)] != null) ? double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString()) : 0.0);
				imethod_43(string.Format(Class439.smethod_0(-435419553), fxorder_0.ExchangeOrderId, num.ToString(Class439.smethod_0(-435411075))));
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
		string string_ = imethod_2() + string.Format(Class439.smethod_0(-435419595));
		text = Class439.smethod_0(-435419485) + fxorder_0.ExchangeOrderId;
		method_4(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
			try
			{
				object obj = jsonObject[Class439.smethod_0(-435409468)];
				if (obj != null)
				{
					imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, obj, string_2));
					fxorder_0.Status = ordStatus.CANCEL_REJECTED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					return false;
				}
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
			catch (Exception)
			{
			}
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), GClass43.smethod_16(string_2)));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		string string_ = null;
		string string_2 = imethod_2() + Class439.smethod_0(-435418686);
		try
		{
			method_4(string_2, string.Empty, string_, Class439.smethod_0(-435412042), out var string_3, out var httpStatusCode_);
			if (httpStatusCode_ != HttpStatusCode.OK || !(string_3 != Class439.smethod_0(-435411713)))
			{
				return;
			}
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_3);
			if (list_2 != null)
			{
				foreach (string item in list_2)
				{
					if (jsonObject[item.ToLower() + Class439.smethod_0(-435418670)] != null)
					{
						dictionary_0.Add(item, jsonObject[item.ToLower() + Class439.smethod_0(-435418670)].ToString());
					}
				}
				return;
			}
			List<string> list = new List<string>();
			jsonObject.ListNames(list);
			for (int i = 0; i < list.Count; i++)
			{
				string key = list[i].Split('_')[0].ToUpper();
				string text = list[i].Split('_')[1];
				double num = double.Parse(jsonObject[list[i]].ToString());
				if (num > 0.0 && text == Class439.smethod_0(-435420353))
				{
					dictionary_0.Add(key, num.ToString());
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		return false;
	}

	public string imethod_41(string string_4)
	{
		string string_5 = null;
		string empty = string.Empty;
		string text = string_4.ToUpper();
		if (!(text == Class439.smethod_0(-435416707)))
		{
			if (!(text == Class439.smethod_0(-435413079)))
			{
				if (!(text == Class439.smethod_0(-435413056)))
				{
					if (!(text == Class439.smethod_0(-435413315)))
					{
						if (!(text == Class439.smethod_0(-435413191)))
						{
							imethod_43(Class439.smethod_0(-435413245) + string_4);
							return string.Empty;
						}
						empty = Class439.smethod_0(-435418890);
					}
					else
					{
						empty = Class439.smethod_0(-435418877);
					}
				}
				else
				{
					empty = Class439.smethod_0(-435418788);
				}
			}
			else
			{
				empty = Class439.smethod_0(-435418775);
			}
		}
		else
		{
			empty = Class439.smethod_0(-435418707);
		}
		try
		{
			method_4(empty, string.Empty, string_5, Class439.smethod_0(-435412042), out var string_6, out var httpStatusCode_);
			if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_6);
				if (jsonObject[Class439.smethod_0(-435409468)] != null)
				{
					imethod_43(Class439.smethod_0(-435409775) + string_4 + Class439.smethod_0(-435409855) + jsonObject[Class439.smethod_0(-435409468)].ToString());
					return string.Empty;
				}
				return jsonObject.ToString();
			}
			imethod_43(Class439.smethod_0(-435409775) + string_4 + Class439.smethod_0(-435409855) + string_6);
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		string text = null;
		string empty = string.Empty;
		string text2 = string.Empty;
		string text3 = string_4.ToUpper();
		if (!(text3 == Class439.smethod_0(-435416707)))
		{
			if (!(text3 == Class439.smethod_0(-435413079)))
			{
				if (!(text3 == Class439.smethod_0(-435413056)))
				{
					if (!(text3 == Class439.smethod_0(-435413315)))
					{
						if (!(text3 == Class439.smethod_0(-435413191)))
						{
							imethod_43(Class439.smethod_0(-435413245) + string_4);
							return string.Empty;
						}
						empty = Class439.smethod_0(-435418157);
					}
					else
					{
						empty = Class439.smethod_0(-435418135);
					}
				}
				else
				{
					empty = Class439.smethod_0(-435419097);
				}
			}
			else
			{
				empty = Class439.smethod_0(-435419011);
			}
		}
		else
		{
			empty = Class439.smethod_0(-435418971);
			text2 = Class439.smethod_0(-435419028);
		}
		text = Class439.smethod_0(-435409882) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435409871) + string_5 + text2;
		method_4(empty, string.Empty, text, Class439.smethod_0(-435412042), out var string_6, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_6);
			if (jsonObject[Class439.smethod_0(-435409468)] != null)
			{
				imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + jsonObject[Class439.smethod_0(-435409468)].ToString());
				return string.Empty;
			}
			string text4 = jsonObject[Class439.smethod_0(-435409928)].ToString();
			imethod_43(Class439.smethod_0(-435416292) + text4);
			return text4;
		}
		imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_6);
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
