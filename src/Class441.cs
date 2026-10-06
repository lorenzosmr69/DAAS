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
using PennedObjects.RateLimiting;

internal sealed class Class441 : GInterface2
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

	public RateGate rateGate_0;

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
		return Class439.smethod_0(-435403376);
	}

	[SpecialName]
	public void imethod_3(string string_4)
	{
	}

	public string method_0()
	{
		return Class439.smethod_0(-435403445);
	}

	public void method_1(string string_4)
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

	public string method_2()
	{
		return string_3;
	}

	public void method_3(string string_4)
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
		string text = DateTime.Now.ToString(Class439.smethod_0(-435411601));
		imethod_22().Insert(0, text + Class439.smethod_0(-435406247) + string_4);
	}

	public void method_4()
	{
		vmethod_0(bool_1: true);
		GC.SuppressFinalize(this);
	}

	protected void vmethod_0(bool bool_1)
	{
		if (bool_1 && rateGate_0 != null)
		{
			rateGate_0.Dispose();
		}
		rateGate_0 = null;
	}

	~Class441()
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
		rateGate_0 = new RateGate(1, TimeSpan.FromMilliseconds(imethod_0()));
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

	public void method_5(int int_3)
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

	public void method_6(string string_4, string string_5, string string_6, string string_7, out string string_8, out HttpStatusCode httpStatusCode_0)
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
			httpWebRequest.Proxy = null;
			string text = TimeZoneInfo.ConvertTimeToUtc(DateTime.Now).ToString(Class439.smethod_0(-435403488));
			string pathAndQuery = httpWebRequest.RequestUri.PathAndQuery;
			string empty = string.Empty;
			byte[] bytes = Encoding.UTF8.GetBytes(imethod_6());
			empty = ((string_6 == null) ? GClass43.smethod_6(text + string_7 + pathAndQuery, bytes) : GClass43.smethod_6(text + string_7 + pathAndQuery + string_6, bytes));
			httpWebRequest.Headers.Add(Class439.smethod_0(-435403517), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435403497), empty);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435403528), text);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435403578), imethod_8());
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

	private void method_7(FXOrder fxorder_0)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435411939) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435403603) + fxorder_0.Symbol;
		if (fxorder_0.Margin > 0)
		{
			string_ = method_0() + Class439.smethod_0(-435411939) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435403603) + fxorder_0.Symbol;
		}
		method_6(string_, string.Empty, null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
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
			for (int i = 0; i < imethod_24().Count; i++)
			{
				FXOrder fXOrder = imethod_24()[i];
				string string_ = imethod_2() + Class439.smethod_0(-435403593) + fXOrder.Symbol + Class439.smethod_0(-435403632);
				if (fXOrder.Margin > 0)
				{
					string_ = method_0() + Class439.smethod_0(-435403593) + fXOrder.Symbol + Class439.smethod_0(-435403632);
				}
				method_6(string_, string.Empty, null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_2);
				if (jsonArray == null || jsonArray.Count <= 0)
				{
					continue;
				}
				for (int j = 0; j < jsonArray.Length; j++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[j];
					string text = jsonObject[Class439.smethod_0(-435412156)].ToString();
					if (text == Class439.smethod_0(-435396596) || jsonObject[Class439.smethod_0(-435414760)].ToString() != fXOrder.ExchangeOrderId)
					{
						continue;
					}
					double.Parse(jsonObject[Class439.smethod_0(-435410960)].ToString());
					double num = double.Parse(jsonObject[Class439.smethod_0(-435411174)].ToString());
					if (text == Class439.smethod_0(-435395777))
					{
						double fillPrice = 0.0;
						if (jsonObject[Class439.smethod_0(-435403649)] != null)
						{
							fillPrice = double.Parse(jsonObject[Class439.smethod_0(-435403649)].ToString());
						}
						else if (jsonObject[Class439.smethod_0(-435394048)] != null)
						{
							fillPrice = double.Parse(jsonObject[Class439.smethod_0(-435394048)].ToString()) / num;
						}
						fXOrder.FillPrice = fillPrice;
						fXOrder.Status = ordStatus.FILLED;
						imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
						gdelegate7_0?.Invoke(this, fXOrder);
						method_5(i);
						i = 0;
					}
					else if (text == Class439.smethod_0(-435396581))
					{
						method_7(fXOrder);
						imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
						fXOrder.Status = ordStatus.CANCELED;
						gdelegate7_0?.Invoke(this, fXOrder);
						method_5(i);
						i = 0;
					}
					else if (text == Class439.smethod_0(-435403697) && num > fXOrder.FilledQty)
					{
						method_7(fXOrder);
					}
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
		string empty = string.Empty;
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		_ = fxorder_0.Side;
		string string_ = imethod_2() + Class439.smethod_0(-435410569);
		int num = 1;
		if (fxorder_0.Margin > 0)
		{
			string_ = method_0() + Class439.smethod_0(-435410569);
			num = 2;
		}
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		string text = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435411092));
		string text2 = fxorder_0.Volume.ToString(Class439.smethod_0(-435409531));
		_ = fxorder_0.Type;
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435409531));
		}
		empty = Class439.smethod_0(-435403683) + fxorder_0.Symbol + Class439.smethod_0(-435403718) + fxorder_0.Side.ToString().ToLower() + Class439.smethod_0(-435403765) + text2 + Class439.smethod_0(-435390483) + text + Class439.smethod_0(-435402773) + num + Class439.smethod_0(-435420342);
		imethod_43(Class439.smethod_0(-435410888) + empty.ToString());
		method_6(string_, string.Empty, empty, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				if (jsonObject[Class439.smethod_0(-435413282)] != null && bool.Parse(jsonObject[Class439.smethod_0(-435413282)].ToString()))
				{
					fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435414760)].ToString();
					imethod_24().Add(new FXOrder(fxorder_0));
					imethod_43(string.Format(Class439.smethod_0(-435409935), fxorder_0.ExchangeOrderId, string_2));
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					return true;
				}
				fxorder_0.Comment = Class439.smethod_0(-435402762) + jsonObject[Class439.smethod_0(-435402811)].ToString();
				fxorder_0.Status = ordStatus.REJECTED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_43(string.Format(Class439.smethod_0(-435410919), fxorder_0.Comment));
				return false;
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
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string string_ = imethod_2() + Class439.smethod_0(-435402838) + fxorder_0.ExchangeOrderId;
		if (fxorder_0.Margin > 0)
		{
			string_ = method_0() + Class439.smethod_0(-435402838) + fxorder_0.ExchangeOrderId;
		}
		string text = Class439.smethod_0(-435403683) + fxorder_0.Symbol + Class439.smethod_0(-435420342);
		imethod_43(Class439.smethod_0(-435389016) + text.ToString());
		method_6(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			try
			{
				object obj = ((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435413282)];
				if (obj != null && obj.ToString() == Class439.smethod_0(-435391942))
				{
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
		string string_ = imethod_2() + Class439.smethod_0(-435410267);
		method_6(string_, Class439.smethod_0(-435402820), null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_2);
			if (jsonArray == null)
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
						if (jsonObject[Class439.smethod_0(-435410251)].ToString().ToLower() == item.ToLower())
						{
							dictionary_0.Add(jsonObject[Class439.smethod_0(-435410251)].ToString() + Class439.smethod_0(-435402856), jsonObject[Class439.smethod_0(-435420353)].ToString());
						}
					}
				}
			}
			else
			{
				for (int j = 0; j < jsonArray.Length; j++)
				{
					JsonObject jsonObject2 = (JsonObject)jsonArray[j];
					dictionary_0.Add(jsonObject2[Class439.smethod_0(-435410251)].ToString(), jsonObject2[Class439.smethod_0(-435420353)].ToString());
				}
			}
		}
		string_ = method_0() + Class439.smethod_0(-435410267);
		method_6(string_, Class439.smethod_0(-435402860), null, Class439.smethod_0(-435411631), out string_2, out httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray2 = (JsonArray)JsonConvert.Import(string_2);
		if (jsonArray2 == null)
		{
			return;
		}
		if (list_2 != null)
		{
			foreach (string item2 in list_2)
			{
				for (int k = 0; k < jsonArray2.Length; k++)
				{
					JsonObject jsonObject3 = (JsonObject)jsonArray2[k];
					List<string> list = new List<string>();
					jsonObject3.ListNames(list);
					for (int l = 0; l < list.Count; l++)
					{
						if (list[l].IndexOf(Class439.smethod_0(-435410251)) != -1)
						{
							JsonObject jsonObject4 = (JsonObject)jsonObject3[list[l]];
							string text = list[l].Replace(Class439.smethod_0(-435402890), string.Empty);
							if (!(text.ToLower() != item2.ToLower()) && double.Parse(jsonObject4[Class439.smethod_0(-435410300)].ToString()) > 0.0)
							{
								dictionary_0.Add(text + Class439.smethod_0(-435402938), jsonObject4[Class439.smethod_0(-435410300)].ToString());
							}
						}
					}
				}
			}
			return;
		}
		for (int m = 0; m < jsonArray2.Length; m++)
		{
			JsonObject jsonObject5 = (JsonObject)jsonArray2[m];
			List<string> list2 = new List<string>();
			jsonObject5.ListNames(list2);
			for (int n = 0; n < list2.Count; n++)
			{
				if (list2[n].IndexOf(Class439.smethod_0(-435410251)) != -1)
				{
					JsonObject jsonObject6 = (JsonObject)jsonObject5[list2[n]];
					string text2 = list2[n].Replace(Class439.smethod_0(-435402890), string.Empty);
					if (double.Parse(jsonObject6[Class439.smethod_0(-435410300)].ToString()) > 0.0)
					{
						dictionary_0.Add(text2 + Class439.smethod_0(-435402938), jsonObject6[Class439.smethod_0(-435410300)].ToString());
					}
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
		string string_5 = Class439.smethod_0(-435402928) + string_4;
		method_6(string_5, string.Empty, null, Class439.smethod_0(-435411631), out var string_6, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
		{
			JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_6);
			if (jsonArray.Count == 0)
			{
				return string.Empty;
			}
			return ((JsonObject)jsonArray[0])[Class439.smethod_0(-435416204)].ToString();
		}
		imethod_43(Class439.smethod_0(-435409775) + string_4 + Class439.smethod_0(-435409855) + string_6);
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		_ = new string[9]
		{
			Class439.smethod_0(-435396146),
			double_0.ToString(Class439.smethod_0(-435410649)),
			Class439.smethod_0(-435402988),
			imethod_8(),
			Class439.smethod_0(-435403023),
			string_4,
			Class439.smethod_0(-435403094),
			string_5,
			Class439.smethod_0(-435420342)
		};
		method_6(Class439.smethod_0(-435403075), string.Empty, null, Class439.smethod_0(-435411631), out var string_6, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_6);
			if (jsonObject[Class439.smethod_0(-435413282)].ToString() != Class439.smethod_0(-435404838))
			{
				return string.Empty;
			}
			string text = jsonObject[Class439.smethod_0(-435403162)].ToString();
			imethod_43(Class439.smethod_0(-435416292) + text);
			return text;
		}
		imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_6);
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
