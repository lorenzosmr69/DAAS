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

internal sealed class Class315 : GInterface2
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
		return Class439.smethod_0(-435394096);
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

	~Class315()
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

	private static string smethod_0(byte[] byte_0)
	{
		StringBuilder stringBuilder = new StringBuilder(byte_0.Length * 2);
		foreach (byte b2 in byte_0)
		{
			stringBuilder.Append(b2.ToString(Class439.smethod_0(-435389708)));
		}
		return stringBuilder.ToString();
	}

	public void method_4(string string_4, string string_5, string string_6, string string_7, out string string_8, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			string text = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Class439.smethod_0(-435394123);
			string text2 = imethod_2() + string_4;
			if (string_7 == Class439.smethod_0(-435411631))
			{
				text2 = text2 + Class439.smethod_0(-435409364) + string_6;
			}
			string text3 = text + string_7 + string_4;
			if (string_7 == Class439.smethod_0(-435412042))
			{
				text3 += string_6;
			}
			string value = smethod_0(new HMACSHA256(Encoding.UTF8.GetBytes(imethod_6())).ComputeHash(Encoding.UTF8.GetBytes(text3)));
			httpWebRequest = (HttpWebRequest)WebRequest.Create(text2);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			if (string_7 == Class439.smethod_0(-435411631))
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			}
			else
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			}
			httpWebRequest.Method = string_7;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
			httpWebRequest.Headers.Add(Class439.smethod_0(-435394173), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435394147), text);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435394207), value);
		}
		catch (Exception ex)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = Class439.smethod_0(-435415431) + ex.Message;
			return;
		}
		if (string_6 != null && string_7 == Class439.smethod_0(-435412042))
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
				string text4 = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				httpStatusCode_0 = ((HttpWebResponse)ex2.Response).StatusCode;
				string_8 = text4;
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

	private void method_5(FXOrder fxorder_0)
	{
		string text = null;
		text = string.Format(Class439.smethod_0(-435394192), fxorder_0.ExchangeOrderId);
		method_4(Class439.smethod_0(-435394234), string.Empty, text, Class439.smethod_0(-435411631), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
		if (jsonObject[Class439.smethod_0(-435412156)].ToString() != Class439.smethod_0(-435408758))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)((JsonObject)jsonObject[Class439.smethod_0(-435406093)])[Class439.smethod_0(-435392404)];
		if (jsonArray.Length == 0)
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		for (int i = 0; i < jsonArray.Length; i++)
		{
			JsonObject jsonObject2 = (JsonObject)jsonArray[i];
			try
			{
				double num5 = double.Parse(jsonObject2[Class439.smethod_0(-435410960)].ToString());
				num += double.Parse(jsonObject2[Class439.smethod_0(-435410972)].ToString()) * num5;
				num2 += num5;
				if (jsonObject2[Class439.smethod_0(-435391893)].ToString() == Class439.smethod_0(-435410593))
				{
					num4 += num2;
				}
				else
				{
					num3 += num2;
				}
			}
			catch (Exception)
			{
			}
		}
		fxorder_0.FillPrice = num / num2;
		if (num2 > fxorder_0.FilledQty)
		{
			double num6 = fxorder_0.Volume - num2;
			FXOrder fXOrder = new FXOrder(fxorder_0);
			fXOrder.Status = ordStatus.PARTIALY_FILLED;
			fXOrder.Volume = num2 - fxorder_0.FilledQty;
			fXOrder.FillPrice = num / num2;
			fxorder_0.NumberOfFills++;
			fxorder_0.FilledQty = num2;
			imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), num6.ToString(Class439.smethod_0(-435411092))));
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
				text = string.Format(Class439.smethod_0(-435394192), fXOrder.ExchangeOrderId);
				method_4(Class439.smethod_0(-435394261), string.Empty, text, Class439.smethod_0(-435411631), out var string_, out var httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)) || imethod_24().IndexOf(fXOrder) < 0)
				{
					continue;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
				if (jsonObject[Class439.smethod_0(-435412156)].ToString() != Class439.smethod_0(-435408758))
				{
					continue;
				}
				JsonArray jsonArray = (JsonArray)((JsonObject)jsonObject[Class439.smethod_0(-435406093)])[Class439.smethod_0(-435392404)];
				if (jsonArray.Length == 0 || !(jsonArray[0] is JsonObject jsonObject2))
				{
					continue;
				}
				if (!(jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435416895)) && !(jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435416880)))
				{
					if (jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435394248))
					{
						fXOrder.FilledQty = fXOrder.Volume;
						method_5(fXOrder);
						fXOrder.Status = ordStatus.FILLED;
						imethod_43(string.Format(Class439.smethod_0(-435409491), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075))));
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(i);
						i = 0;
					}
					else if (jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435414605))
					{
						double num = double.Parse(jsonObject2[Class439.smethod_0(-435414630)].ToString());
						double num2 = double.Parse(jsonObject2[Class439.smethod_0(-435414676)].ToString());
						FXOrder fXOrder2 = new FXOrder(fXOrder);
						fXOrder2.Status = ordStatus.PARTIALY_FILLED;
						fXOrder2.Volume = num - fXOrder.FilledQty;
						fXOrder2.FillPrice = double.Parse(jsonObject2[Class439.smethod_0(-435414609)].ToString());
						fXOrder.NumberOfFills++;
						fXOrder.FilledQty = num;
						imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num2.ToString(Class439.smethod_0(-435411092))));
						gdelegate7_0?.Invoke(this, fXOrder2);
					}
				}
				else
				{
					method_5(fXOrder);
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_));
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
		string text = Class439.smethod_0(-435410678) + string.Format(Class439.smethod_0(-435394293), fxorder_0.Symbol, fxorder_0.Side.ToString(), fxorder_0.Type.ToString().ToUpper());
		if (fxorder_0.Type == ordType.LIMIT)
		{
			if (fxorder_0.TimeInForce == ordTimeInForce.FOK)
			{
				text += Class439.smethod_0(-435394320);
			}
			text = text + Class439.smethod_0(-435394339) + fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435417744);
		}
		text = text + Class439.smethod_0(-435394387) + fxorder_0.Volume.ToString(Class439.smethod_0(-435394372)) + Class439.smethod_0(-435420342);
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_4(Class439.smethod_0(-435388968), string.Empty, text, Class439.smethod_0(-435412042), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
				if (jsonObject[Class439.smethod_0(-435412156)].ToString() != Class439.smethod_0(-435408758) && jsonObject[Class439.smethod_0(-435394423)] is JsonArray { Length: >0 } jsonArray)
				{
					JsonObject jsonObject2 = jsonArray[0] as JsonObject;
					imethod_43(string.Format(Class439.smethod_0(-435410919), jsonObject2[Class439.smethod_0(-435394408)].ToString()));
					fxorder_0.Comment = jsonObject2[Class439.smethod_0(-435394408)].ToString();
					fxorder_0.Status = ordStatus.REJECTED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					return false;
				}
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435406093)].ToString();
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
		text = Class439.smethod_0(-435410678) + string.Format(Class439.smethod_0(-435394451), fxorder_0.ExchangeOrderId) + Class439.smethod_0(-435410724);
		method_4(Class439.smethod_0(-435394441), string.Empty, text, Class439.smethod_0(-435412042), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				object obj = ((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435412156)];
				if (obj == null || !(obj.ToString() == Class439.smethod_0(-435408758)))
				{
					fxorder_0.Status = ordStatus.CANCEL_REJECTED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_43(string.Format(Class439.smethod_0(-435414868), fxorder_0.ExchangeOrderId, string_));
					return false;
				}
				imethod_43(string.Format(Class439.smethod_0(-435410126), fxorder_0.ExchangeOrderId, string_));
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
		imethod_2();
		method_4(Class439.smethod_0(-435394471), string.Empty, null, Class439.smethod_0(-435411631), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
		if (jsonObject[Class439.smethod_0(-435412156)] == null || jsonObject[Class439.smethod_0(-435412156)].ToString() != Class439.smethod_0(-435408758))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435406093)];
		for (int i = 0; i < jsonArray.Length; i++)
		{
			JsonObject jsonObject2 = (JsonObject)jsonArray[i];
			if (double.Parse(jsonObject2[Class439.smethod_0(-435420353)].ToString()) > 0.0)
			{
				dictionary_0.Add(jsonObject2[Class439.smethod_0(-435409031)].ToString(), jsonObject2[Class439.smethod_0(-435420353)].ToString());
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
