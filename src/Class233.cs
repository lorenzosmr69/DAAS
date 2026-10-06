using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class233 : GInterface2
{
	[Serializable]
	private sealed class Class234
	{
		public static readonly Class234 class234_0 = new Class234();

		public static Func<string, bool> func_0;

		public static Func<string, bool> func_1;

		public static Func<string, bool> func_2;

		public static Func<string, bool> func_3;

		internal bool method_0(string string_0)
		{
			return string_0.Contains(Class439.smethod_0(-435415746));
		}

		internal bool method_1(string string_0)
		{
			return string_0.Contains(Class439.smethod_0(-435415746));
		}

		internal bool method_2(string string_0)
		{
			return string_0.Contains(Class439.smethod_0(-435415793));
		}

		internal bool method_3(string string_0)
		{
			return string_0.Contains(Class439.smethod_0(-435415793));
		}
	}

	private SessionQualifier sessionQualifier_0;

	private string string_0;

	private string string_1;

	private string string_2;

	private int int_0;

	private bool bool_0;

	private int int_1;

	public string string_3 = string.Empty;

	public string string_4 = Class439.smethod_0(-435402403);

	private ConnectionStatus connectionStatus_0;

	private string string_5;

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

	public bool bool_1;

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
		return string_4;
	}

	[SpecialName]
	public void imethod_3(string string_6)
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
	public void imethod_5(string string_6)
	{
		string_0 = string_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_6()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_7(string string_6)
	{
		string_1 = string_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_8()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_9(string string_6)
	{
		string_2 = string_6;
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
	public void imethod_15(bool bool_2)
	{
		bool_0 = bool_2;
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
		return string_5;
	}

	public void method_1(string string_6)
	{
		string_5 = string_6;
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

	public void imethod_43(string string_6)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		imethod_22().Insert(0, text + Class439.smethod_0(-435406247) + string_6);
	}

	public void method_2()
	{
		vmethod_0(bool_2: true);
		GC.SuppressFinalize(this);
	}

	protected void vmethod_0(bool bool_2)
	{
	}

	~Class233()
	{
		vmethod_0(bool_2: false);
	}

	[SpecialName]
	public string imethod_12()
	{
		ulong_0 = (ulong)(DateTime.UtcNow - dateTime_0).TotalMilliseconds;
		return ulong_0.ToString();
	}

	[SpecialName]
	public void imethod_13(string string_6)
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
		method_3();
	}

	private void method_3()
	{
		string path = Path.GetDirectoryName(AppContext.BaseDirectory) + Class439.smethod_0(-435402437);
		if (File.Exists(path))
		{
			string[] source = File.ReadAllLines(path);
			if (source.Any(Class234.class234_0.method_0))
			{
				string_3 = source.FirstOrDefault(Class234.class234_0.method_1).Split('=')[1];
			}
			if (source.Any(Class234.class234_0.method_2))
			{
				string_4 = source.FirstOrDefault(Class234.class234_0.method_3).Split('=')[1];
			}
		}
		string string_ = imethod_2() + Class439.smethod_0(-435402487);
		method_6(string_, Class439.smethod_0(-435402487), null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			if (((JsonObject)((JsonArray)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435406093)])[0])[Class439.smethod_0(-435402518)].ToString() == Class439.smethod_0(-435402524))
			{
				bool_1 = true;
			}
			else
			{
				bool_1 = false;
			}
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

	public void method_5(GClass47 gclass47_0)
	{
		GClass43.smethod_15(imethod_2() + string.Format(Class439.smethod_0(-435402546), gclass47_0.Name, imethod_10()), string.Empty, null, Class439.smethod_0(-435411631), Class439.smethod_0(-435411665), Class439.smethod_0(-435411658), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject obj = (JsonObject)((JsonArray)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435406093)])[0];
				JsonArray jsonArray = (JsonArray)obj[Class439.smethod_0(-435411765)];
				JsonArray obj2 = (JsonArray)obj[Class439.smethod_0(-435411770)];
				JsonArray jsonArray2 = (JsonArray)jsonArray[0];
				JsonArray jsonArray3 = (JsonArray)obj2[0];
				double double_ = gclass47_0.double_4;
				double double_2 = gclass47_0.double_5;
				gclass47_0.double_4 = double.Parse(jsonArray3[0].ToString());
				gclass47_0.double_5 = double.Parse(jsonArray2[0].ToString());
				gclass47_0.double_6 = double.Parse(jsonArray3[1].ToString());
				gclass47_0.double_7 = double.Parse(jsonArray2[1].ToString());
				gclass47_0.dateTime_0 = DateTime.Now;
				gclass47_0.dateTime_1 = DateTime.Now;
				if ((Math.Abs(gclass47_0.double_4 - double_) > 1E-06 || Math.Abs(gclass47_0.double_5 - double_2) > 1E-06) && gdelegate2_0 != null)
				{
					gdelegate2_0(this, gclass47_0);
				}
				return;
			}
			catch (Exception ex)
			{
				imethod_43(string.Format(Class439.smethod_0(-435411747), ex.Message));
				gclass47_0.double_4 = 0.0;
				gclass47_0.double_5 = 0.0;
				return;
			}
		}
		imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, GClass43.smethod_16(string_), string_2));
	}

	public void imethod_44()
	{
		GClass43.smethod_15(imethod_2() + Class439.smethod_0(-435402565), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435406093)];
				for (int i = 0; i < imethod_20().Count; i++)
				{
					GClass47 gClass = imethod_20()[i];
					for (int j = 0; j < jsonArray.Length; j++)
					{
						JsonObject jsonObject = (JsonObject)jsonArray[j];
						if (jsonObject[Class439.smethod_0(-435402602)].ToString() == gClass.Name)
						{
							double num = double.Parse(jsonObject[Class439.smethod_0(-435402653)].ToString());
							double num2 = double.Parse(jsonObject[Class439.smethod_0(-435402625)].ToString());
							double num3 = double.Parse(jsonObject[Class439.smethod_0(-435402677)].ToString());
							double num4 = double.Parse(jsonObject[Class439.smethod_0(-435402681)].ToString());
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

	public void method_6(string string_6, string string_7, string string_8, string string_9, out string string_10, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_6);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			httpWebRequest.Accept = Class439.smethod_0(-435411665);
			httpWebRequest.Method = string_9;
			httpWebRequest.Proxy = null;
			string text = TimeZoneInfo.ConvertTimeToUtc(DateTime.Now).ToString(Class439.smethod_0(-435403488));
			string pathAndQuery = httpWebRequest.RequestUri.PathAndQuery;
			string empty = string.Empty;
			byte[] bytes = Encoding.UTF8.GetBytes(imethod_6());
			empty = ((string_8 == null) ? GClass43.smethod_6(text + string_9 + pathAndQuery, bytes) : GClass43.smethod_6(text + string_9 + pathAndQuery + string_8, bytes));
			httpWebRequest.Headers.Add(Class439.smethod_0(-435403517), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435403497), empty);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435403528), text);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435403578), imethod_8());
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_10 = Class439.smethod_0(-435412083);
		}
		if (string_8 != null)
		{
			StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			try
			{
				streamWriter.Write(string_8);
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
			string_10 = streamReader.ReadToEnd();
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
				string_10 = text2;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_10 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_10 = ex3.Message;
		}
	}

	private void method_7(FXOrder fxorder_0)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435411939) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435403603) + fxorder_0.Symbol;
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
				string string_ = imethod_2() + Class439.smethod_0(-435402669) + fXOrder.ExchangeOrderId + Class439.smethod_0(-435402704) + fXOrder.Symbol;
				method_6(string_, Class439.smethod_0(-435402749), null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonObject jsonObject = (JsonObject)((JsonArray)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435406093)])[0];
				string text = jsonObject[Class439.smethod_0(-435395850)].ToString();
				if (text == Class439.smethod_0(-435401751))
				{
					continue;
				}
				double.Parse(jsonObject[Class439.smethod_0(-435401756)].ToString());
				double num = double.Parse(jsonObject[Class439.smethod_0(-435401731)].ToString());
				double fillPrice = 0.0;
				if (jsonObject[Class439.smethod_0(-435419746)] != null && jsonObject[Class439.smethod_0(-435419746)].ToString() != string.Empty)
				{
					fillPrice = double.Parse(jsonObject[Class439.smethod_0(-435419746)].ToString());
				}
				if (text == Class439.smethod_0(-435395777))
				{
					fXOrder.FillPrice = fillPrice;
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_4(i);
					i = 0;
				}
				else if (text == Class439.smethod_0(-435411243))
				{
					if (fXOrder.FilledQty < num)
					{
						FXOrder fXOrder2 = new FXOrder(fXOrder);
						fXOrder2.Status = ordStatus.PARTIALY_FILLED;
						fXOrder2.Volume = num - fXOrder.FilledQty;
						fXOrder2.FillPrice = fillPrice;
						fXOrder.FilledQty = num;
						fXOrder.FillPrice = fillPrice;
						imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), (fXOrder.Volume - fXOrder.FilledQty).ToString(Class439.smethod_0(-435411092)), string_2));
						gdelegate7_0?.Invoke(this, fXOrder2);
					}
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_4(i);
					i = 0;
				}
				else if (text == Class439.smethod_0(-435401779) && num > fXOrder.FilledQty)
				{
					FXOrder fXOrder3 = new FXOrder(fXOrder);
					fXOrder3.Status = ordStatus.PARTIALY_FILLED;
					fXOrder3.Volume = num - fXOrder.FilledQty;
					fXOrder3.FillPrice = fillPrice;
					fXOrder.FilledQty = num;
					imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder3.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder3.FillPrice.ToString(Class439.smethod_0(-435411075)), (fXOrder.Volume - fXOrder.FilledQty).ToString(Class439.smethod_0(-435411092)), string_2));
					gdelegate7_0?.Invoke(this, fXOrder3);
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
		string text = ((fxorder_0.Side == ordSide.BUY) ? Class439.smethod_0(-435410623) : Class439.smethod_0(-435410593));
		string string_ = imethod_2() + Class439.smethod_0(-435402749);
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		string text2 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435411092));
		double num = fxorder_0.Volume;
		if (fxorder_0.Side == ordSide.BUY)
		{
			num = fxorder_0.Volume * fxorder_0.RequestedPrice;
			if (fxorder_0.Type == ordType.LIMIT)
			{
				num = fxorder_0.Volume * fxorder_0.LimitPrice;
			}
		}
		string text3 = num.ToString(Class439.smethod_0(-435409531));
		if (fxorder_0.Symbol.Contains(Class439.smethod_0(-435401772)))
		{
			text3 = fxorder_0.Volume.ToString(Class439.smethod_0(-435409158));
		}
		string text4 = Class439.smethod_0(-435410646);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text4 = Class439.smethod_0(-435410732);
		}
		string text5 = Class439.smethod_0(-435396109);
		if (fxorder_0.Margin == 1)
		{
			text5 = Class439.smethod_0(-435401821);
		}
		if (fxorder_0.Margin == 2)
		{
			text5 = Class439.smethod_0(-435399342);
		}
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text2 = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435409531));
			if (fxorder_0.TimeInForce == ordTimeInForce.FOK)
			{
				text4 = Class439.smethod_0(-435393641);
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.IOC)
			{
				text4 = Class439.smethod_0(-435393669);
			}
		}
		empty = Class439.smethod_0(-435401793) + text + Class439.smethod_0(-435401841) + text3 + Class439.smethod_0(-435401826) + text5 + Class439.smethod_0(-435401875) + fxorder_0.Symbol + Class439.smethod_0(-435401872) + text4 + Class439.smethod_0(-435414084);
		if (fxorder_0.Type != 0)
		{
			empty = empty + Class439.smethod_0(-435401916) + text2 + Class439.smethod_0(-435414084);
		}
		if (fxorder_0.Margin > 0)
		{
			empty += Class439.smethod_0(-435401898);
			if (fxorder_0.Closing)
			{
				empty += Class439.smethod_0(-435401926);
				if (fxorder_0.Symbol.Contains(Class439.smethod_0(-435401772)) && bool_1)
				{
					empty = empty + Class439.smethod_0(-435401983) + ((fxorder_0.Side == ordSide.BUY) ? Class439.smethod_0(-435403325) : Class439.smethod_0(-435403297)) + Class439.smethod_0(-435414084);
				}
			}
			else if (fxorder_0.Symbol.Contains(Class439.smethod_0(-435401772)) && bool_1)
			{
				empty = empty + Class439.smethod_0(-435401983) + ((fxorder_0.Side == ordSide.BUY) ? Class439.smethod_0(-435403297) : Class439.smethod_0(-435403325)) + Class439.smethod_0(-435414084);
			}
		}
		empty += Class439.smethod_0(-435410724);
		imethod_43(Class439.smethod_0(-435410888) + empty.ToString());
		method_6(string_, Class439.smethod_0(-435402749), empty, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)((JsonArray)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435406093)])[0];
				if (jsonObject[Class439.smethod_0(-435401964)] != null && int.Parse(jsonObject[Class439.smethod_0(-435401964)].ToString()) == 0)
				{
					fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435402016)].ToString();
					imethod_24().Add(new FXOrder(fxorder_0));
					imethod_43(string.Format(Class439.smethod_0(-435409935), fxorder_0.ExchangeOrderId, string_2));
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					return true;
				}
				fxorder_0.Comment = Class439.smethod_0(-435402762) + jsonObject[Class439.smethod_0(-435401988)].ToString();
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
		string string_ = imethod_2() + Class439.smethod_0(-435402037);
		string text = Class439.smethod_0(-435402072) + fxorder_0.Symbol + Class439.smethod_0(-435402050) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435420342);
		imethod_43(Class439.smethod_0(-435389016) + text.ToString());
		method_6(string_, Class439.smethod_0(-435402037), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject = (JsonObject)((JsonArray)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435406093)])[0];
				if (jsonObject[Class439.smethod_0(-435401964)] != null && int.Parse(jsonObject[Class439.smethod_0(-435401964)].ToString()) == 0)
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
		string string_ = imethod_2() + Class439.smethod_0(-435402100);
		method_6(string_, Class439.smethod_0(-435402100), null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)((JsonObject)((JsonArray)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435406093)])[0])[Class439.smethod_0(-435402130)];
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
			return;
		}
		for (int j = 0; j < jsonArray.Length; j++)
		{
			JsonObject jsonObject2 = (JsonObject)jsonArray[j];
			if (double.Parse(jsonObject2[Class439.smethod_0(-435402120)].ToString()) > 0.0)
			{
				dictionary_0.Add(jsonObject2[Class439.smethod_0(-435402165)].ToString(), jsonObject2[Class439.smethod_0(-435402120)].ToString());
			}
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		return false;
	}

	public string imethod_41(string string_6)
	{
		string string_7 = Class439.smethod_0(-435402928) + string_6;
		method_6(string_7, string.Empty, null, Class439.smethod_0(-435411631), out var string_8, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_8 != Class439.smethod_0(-435411713))
		{
			JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_8);
			if (jsonArray.Count == 0)
			{
				return string.Empty;
			}
			return ((JsonObject)jsonArray[0])[Class439.smethod_0(-435416204)].ToString();
		}
		imethod_43(Class439.smethod_0(-435409775) + string_6 + Class439.smethod_0(-435409855) + string_8);
		return string.Empty;
	}

	public string imethod_42(string string_6, double double_0, string string_7)
	{
		_ = new string[9]
		{
			Class439.smethod_0(-435396146),
			double_0.ToString(Class439.smethod_0(-435410649)),
			Class439.smethod_0(-435402988),
			imethod_8(),
			Class439.smethod_0(-435403023),
			string_6,
			Class439.smethod_0(-435403094),
			string_7,
			Class439.smethod_0(-435420342)
		};
		method_6(Class439.smethod_0(-435403075), string.Empty, null, Class439.smethod_0(-435411631), out var string_8, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_8 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_8);
			if (jsonObject[Class439.smethod_0(-435413282)].ToString() != Class439.smethod_0(-435404838))
			{
				return string.Empty;
			}
			string text = jsonObject[Class439.smethod_0(-435403162)].ToString();
			imethod_43(Class439.smethod_0(-435416292) + text);
			return text;
		}
		imethod_43(Class439.smethod_0(-435408925) + string_6 + Class439.smethod_0(-435409855) + string_8);
		return string.Empty;
	}

	public bool imethod_40()
	{
		method_3();
		return true;
	}
}
