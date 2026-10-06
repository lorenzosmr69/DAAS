using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class371 : GInterface2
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
		return Class439.smethod_0(-435393893);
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

	~Class371()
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
		for (int i = 0; i < imethod_20().Count; i++)
		{
			GClass47 gClass = imethod_20()[i];
			GClass43.smethod_15(imethod_2() + string.Format(Class439.smethod_0(-435411598), gClass.Name, 1), string.Empty, null, Class439.smethod_0(-435411631), Class439.smethod_0(-435411665), Class439.smethod_0(-435411658), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
			if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
			{
				try
				{
					JsonObject obj = (JsonObject)JsonConvert.Import(string_);
					JsonArray jsonArray = (JsonArray)obj[Class439.smethod_0(-435411765)];
					JsonArray obj2 = (JsonArray)obj[Class439.smethod_0(-435411770)];
					JsonArray jsonArray2 = (JsonArray)jsonArray[0];
					JsonArray jsonArray3 = (JsonArray)obj2[0];
					double double_ = gClass.double_4;
					double double_2 = gClass.double_5;
					gClass.double_4 = double.Parse(jsonArray3[0].ToString());
					gClass.double_5 = double.Parse(jsonArray2[0].ToString());
					gClass.dateTime_0 = DateTime.Now;
					gClass.dateTime_1 = DateTime.Now;
					if ((Math.Abs(gClass.double_4 - double_) > 1E-06 || Math.Abs(gClass.double_5 - double_2) > 1E-06) && gdelegate2_0 != null)
					{
						gdelegate2_0(this, gClass);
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
			httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			httpWebRequest.Accept = Class439.smethod_0(-435411665);
			httpWebRequest.Method = string_7;
			httpWebRequest.Proxy = null;
			string text = (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds.ToString();
			byte[] byte_ = Convert.FromBase64String(imethod_6());
			string value = GClass43.smethod_6(text + string_7 + string_5 + string_6, byte_);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435393946), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435393974), value);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435393953), text);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435394011), imethod_8());
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = Class439.smethod_0(-435412083);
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

	private void method_5(FXOrder fxorder_0)
	{
		string text = Class439.smethod_0(-435411939) + fxorder_0.ExchangeOrderId;
		string string_ = imethod_2() + text;
		method_4(string_, text, null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_2);
		if (jsonArray.Length == 0)
		{
			return;
		}
		double num = 0.0;
		fxorder_0.NumberOfFills = 0;
		fxorder_0.AccPrice = 0.0;
		for (int num2 = jsonArray.Length - 1; num2 >= 0; num2--)
		{
			JsonObject obj = (JsonObject)jsonArray[num2];
			double num3 = double.Parse(obj[Class439.smethod_0(-435410972)].ToString());
			double num4 = double.Parse(obj[Class439.smethod_0(-435410960)].ToString());
			num += num4;
			fxorder_0.NumberOfFills++;
			fxorder_0.AccPrice += num3 * num4;
			if (num > fxorder_0.FilledQty + 1E-06 && Math.Abs(num - fxorder_0.Volume) > 1E-06)
			{
				fxorder_0.FilledQty = num;
				FXOrder fXOrder = new FXOrder(fxorder_0);
				fXOrder.Status = ordStatus.PARTIALY_FILLED;
				fXOrder.Volume = num4;
				fXOrder.FillPrice = num3;
				imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), (fxorder_0.Volume - fxorder_0.FilledQty).ToString(Class439.smethod_0(-435411092)), string_2));
				gdelegate7_0?.Invoke(this, fXOrder);
			}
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
				string text = Class439.smethod_0(-435411126) + fXOrder.ExchangeOrderId;
				string string_2 = imethod_2() + text;
				method_4(string_2, text, string_, Class439.smethod_0(-435411631), out var string_3, out var httpStatusCode_);
				if (httpStatusCode_ == HttpStatusCode.OK && string_3 != Class439.smethod_0(-435411713))
				{
					if (imethod_24().IndexOf(fXOrder) < 0)
					{
						break;
					}
					JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_3);
					string text2 = jsonObject[Class439.smethod_0(-435412156)].ToString();
					if (text2 == Class439.smethod_0(-435411131))
					{
						string text3 = jsonObject[Class439.smethod_0(-435411155)].ToString();
						imethod_43(Class439.smethod_0(-435411149) + string_3);
						double num = double.Parse(jsonObject[Class439.smethod_0(-435411174)].ToString());
						if (Math.Abs(num - fXOrder.Volume) >= 1E-06)
						{
							method_5(fXOrder);
						}
						else if (Math.Abs(num - fXOrder.Volume) < 1E-06)
						{
							double num2 = double.Parse(jsonObject[Class439.smethod_0(-435394048)].ToString());
							fXOrder.FillPrice = num2 / num;
							fXOrder.Status = ordStatus.FILLED;
							imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_3));
							gdelegate7_0?.Invoke(this, fXOrder);
							method_3(i);
							i = 0;
							continue;
						}
						if (text3 == Class439.smethod_0(-435411243))
						{
							if (imethod_24().IndexOf(fXOrder) < 0)
							{
								break;
							}
							imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_3));
							fXOrder.Status = ordStatus.CANCELED;
							gdelegate7_0?.Invoke(this, fXOrder);
							method_3(i);
							i = 0;
						}
					}
					else if (text2 == Class439.smethod_0(-435411350))
					{
						if (imethod_24().IndexOf(fXOrder) < 0)
						{
							break;
						}
						imethod_43(string.Format(Class439.smethod_0(-435411355), fXOrder.ExchangeOrderId, string_3));
						fXOrder.Status = ordStatus.REJECTED;
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(i);
						i = 0;
					}
					else
					{
						method_5(fXOrder);
					}
				}
				else if (httpStatusCode_ == HttpStatusCode.NotFound)
				{
					if (imethod_24().IndexOf(fXOrder) < 0)
					{
						break;
					}
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_3));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				else
				{
					imethod_43(string.Format(Class439.smethod_0(-435411413), httpStatusCode_.ToString(), fXOrder.ExchangeOrderId, GClass43.smethod_16(string_3)));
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
		try
		{
			string text = Class439.smethod_0(-435411126) + fxorder_0.ExchangeOrderId;
			string string_ = imethod_2() + text;
			method_4(string_, text, null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
			if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
			{
				imethod_43(string.Format(Class439.smethod_0(-435411292), fxorder_0.ExchangeOrderId, string_2));
				fxorder_0.Status = ordStatus.CANCELED;
				return true;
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
		try
		{
			string text = Class439.smethod_0(-435411939) + fxorder_0.ExchangeOrderId;
			string string_ = imethod_2() + text;
			method_4(string_, text, null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
			if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
			{
				JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_2);
				if (jsonArray.Length == 0)
				{
					return false;
				}
				JsonObject jsonObject = (JsonObject)jsonArray[0];
				fxorder_0.FillPrice = double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString());
				fxorder_0.Status = ordStatus.FILLED;
				imethod_43(string.Format(Class439.smethod_0(-435411224), fxorder_0.ExchangeOrderId, fxorder_0.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
				return true;
			}
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435410505) + ex.StackTrace);
		}
		return false;
	}

	public bool imethod_33(FXOrder fxorder_0)
	{
		string text = null;
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string string_ = imethod_2() + Class439.smethod_0(-435410569);
		string text2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		string text3 = Class439.smethod_0(-435410646);
		string text4 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435410649));
		string text5 = Class439.smethod_0(-435410628);
		text = Class439.smethod_0(-435410678) + string.Format(Class439.smethod_0(-435410686), fxorder_0.Volume.ToString(Class439.smethod_0(-435411075)), text2, text3, fxorder_0.Symbol) + Class439.smethod_0(-435410724);
		if (fxorder_0.Type == ordType.MARKET)
		{
			fxorder_0.PostOnly = false;
		}
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text3 = Class439.smethod_0(-435410732);
			text4 = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410649));
			if (fxorder_0.TimeInForce == ordTimeInForce.FOK)
			{
				fxorder_0.PostOnly = false;
				text5 = Class439.smethod_0(-435410784);
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.IOC)
			{
				fxorder_0.PostOnly = false;
				text5 = Class439.smethod_0(-435410754);
			}
			text = Class439.smethod_0(-435410678) + string.Format(Class439.smethod_0(-435410764), fxorder_0.Volume.ToString(Class439.smethod_0(-435411075)), text2, text3, fxorder_0.Symbol, text4, text5, fxorder_0.PostOnly.ToString().ToLower()) + Class439.smethod_0(-435410724);
		}
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_4(string_, Class439.smethod_0(-435410569), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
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
		string string_ = null;
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string text = Class439.smethod_0(-435411126) + fxorder_0.ExchangeOrderId;
		string string_2 = imethod_2() + text;
		method_4(string_2, text, string_, Class439.smethod_0(-435410143), out var string_3, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_3 != Class439.smethod_0(-435411713))
		{
			imethod_43(string.Format(Class439.smethod_0(-435410126), fxorder_0.ExchangeOrderId, string_3));
			return true;
		}
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), GClass43.smethod_16(string_3)));
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		string text = Class439.smethod_0(-435410267);
		string string_ = imethod_2() + text;
		method_4(string_, text, null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_2);
		if (jsonArray.Length == 0)
		{
			return;
		}
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				for (int i = 0; i < jsonArray.Length; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[i];
					if (jsonObject[Class439.smethod_0(-435410251)].ToString() == item.ToUpper())
					{
						dictionary_0.Add(item, jsonObject[Class439.smethod_0(-435410300)].ToString());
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
				if (double.Parse(jsonObject2[Class439.smethod_0(-435410300)].ToString()) > 0.0)
				{
					dictionary_0.Add(jsonObject2[Class439.smethod_0(-435410251)].ToString(), jsonObject2[Class439.smethod_0(-435410300)].ToString());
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
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		string text = (text = Class439.smethod_0(-435396146) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435396129) + string_4 + Class439.smethod_0(-435396189) + string_5 + Class439.smethod_0(-435420342));
		string text2 = Class439.smethod_0(-435396210);
		string string_6 = imethod_2() + text2;
		method_4(string_6, text2, text, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			string text3 = ((JsonObject)JsonConvert.Import(string_7))[Class439.smethod_0(-435409928)].ToString();
			imethod_43(Class439.smethod_0(-435416292) + text3);
			return text3;
		}
		imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_7);
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
