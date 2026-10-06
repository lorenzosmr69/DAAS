using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Timers;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class294 : GInterface2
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

	private Dictionary<string, double> dictionary_0 = new Dictionary<string, double>();

	private DateTime dateTime_0 = new DateTime(1970, 1, 1);

	private ulong ulong_0;

	private int int_2;

	private string string_4 = string.Empty;

	private System.Timers.Timer timer_0;

	public Class294()
	{
		timer_0 = new System.Timers.Timer(900000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		timer_0.AutoReset = false;
	}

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
		return Class439.smethod_0(-435396406);
	}

	[SpecialName]
	public void imethod_3(string string_5)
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
	public void imethod_5(string string_5)
	{
		string_0 = string_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_6()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_7(string string_5)
	{
		string_1 = string_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_8()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_9(string string_5)
	{
		string_2 = string_5;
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

	public void method_1(string string_5)
	{
		string_3 = string_5;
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

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		method_7();
	}

	public void imethod_43(string string_5)
	{
		try
		{
			string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
			imethod_22().Insert(0, text + Class439.smethod_0(-435406247) + string_5);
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

	~Class294()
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
	public void imethod_13(string string_5)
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

	private string method_4(string string_5, string string_6, string string_7)
	{
		string text = string.Format(Class439.smethod_0(-435396396), string_5, imethod_4(), imethod_6(), string_6);
		if (string_7 != string.Empty)
		{
			text = text + Class439.smethod_0(-435406000) + string_7;
		}
		using (SHA256 sHA = SHA256.Create())
		{
			Encoding uTF = Encoding.UTF8;
			text = Convert.ToBase64String(sHA.ComputeHash(uTF.GetBytes(text)));
		}
		return imethod_4() + Class439.smethod_0(-435407579) + string_5 + Class439.smethod_0(-435407579) + text;
	}

	public void imethod_44()
	{
		string text = null;
		for (int i = 0; i < imethod_20().Count; i++)
		{
			GClass47 gClass = imethod_20()[i];
			GClass43.smethod_15(imethod_2() + Class439.smethod_0(-435396474) + gClass.Name, string.Empty, text, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
			if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
			{
				try
				{
					JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
					if (!bool.Parse(jsonObject[Class439.smethod_0(-435416198)].ToString()))
					{
						continue;
					}
					JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435413282)];
					if (jsonObject2 == null)
					{
						continue;
					}
					double double_ = gClass.double_4;
					double double_2 = gClass.double_5;
					double double_3 = gClass.double_7;
					double double_4 = gClass.double_6;
					JsonArray jsonArray = jsonObject2[Class439.smethod_0(-435411770)] as JsonArray;
					JsonArray jsonArray2 = jsonObject2[Class439.smethod_0(-435411765)] as JsonArray;
					gClass.gclass21_0.list_0.Clear();
					gClass.gclass21_0.list_1.Clear();
					for (int j = 0; j < jsonArray.Length; j++)
					{
						JsonObject jsonObject3 = (JsonObject)jsonArray[j];
						GClass41 gClass2 = new GClass41(((JsonNumber)jsonObject3[Class439.smethod_0(-435410972)]).ToDouble(), ((JsonNumber)jsonObject3[Class439.smethod_0(-435418556)]).ToDouble(), j.ToString());
						gClass.gclass21_0.list_0.Add(gClass2);
						if (j == 0)
						{
							gClass.double_4 = gClass2.double_0;
							gClass.double_6 = gClass2.double_1;
						}
					}
					for (int k = 0; k < jsonArray2.Length; k++)
					{
						JsonObject jsonObject4 = (JsonObject)jsonArray2[k];
						GClass41 gClass3 = new GClass41(((JsonNumber)jsonObject4[Class439.smethod_0(-435410972)]).ToDouble(), ((JsonNumber)jsonObject4[Class439.smethod_0(-435418556)]).ToDouble(), k.ToString());
						gClass.gclass21_0.list_1.Add(gClass3);
						if (k == 0)
						{
							gClass.double_5 = gClass3.double_0;
							gClass.double_7 = gClass3.double_1;
						}
					}
					if (Math.Abs(gClass.double_4 - double_) > 1E-06 || Math.Abs(gClass.double_5 - double_2) > 1E-06 || Math.Abs(gClass.double_7 - double_3) > 1E-06 || Math.Abs(gClass.double_6 - double_4) > 1E-06)
					{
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
				imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, string_, string_2));
			}
		}
	}

	public void method_5(string string_5, string string_6, string string_7, string string_8, string string_9, out string string_10, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			method_4(imethod_12(), string_6, string_7);
			if (string_7 != string.Empty)
			{
				string_8 = string_7;
			}
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_5);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			httpWebRequest.Method = string_9;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
			httpWebRequest.Headers.Add(Class439.smethod_0(-435390012), Class439.smethod_0(-435390040) + string_4);
		}
		catch (Exception ex)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_10 = Class439.smethod_0(-435415431) + ex.Message;
			return;
		}
		if (string_8 != null && string_9 == Class439.smethod_0(-435412042))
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
				string text = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				httpStatusCode_0 = ((HttpWebResponse)ex2.Response).StatusCode;
				string_10 = text;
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
				string text = Class439.smethod_0(-435396496);
				string text2 = Class439.smethod_0(-435388851) + fXOrder.ExchangeOrderId;
				string string_ = imethod_2() + text + Class439.smethod_0(-435409364) + text2;
				string string_2 = string.Empty;
				HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
				method_5(string_, text, text2, null, Class439.smethod_0(-435411631), out string_2, out httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				if (jsonObject[Class439.smethod_0(-435413282)] == null)
				{
					continue;
				}
				JsonObject obj = (JsonObject)jsonObject[Class439.smethod_0(-435413282)];
				string text3 = obj[Class439.smethod_0(-435396566)].ToString();
				double fillPrice = double.Parse(obj[Class439.smethod_0(-435414609)].ToString());
				double num = double.Parse(obj[Class439.smethod_0(-435410380)].ToString());
				double num2 = double.Parse(obj[Class439.smethod_0(-435396552)].ToString());
				double num3 = num - num2;
				if (text3 != Class439.smethod_0(-435396596) && num3 == 0.0)
				{
					fXOrder.FillPrice = fillPrice;
					fXOrder.Status = ordStatus.FILLED;
					fXOrder.RealVolume = num;
					imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				else if (text3 == Class439.smethod_0(-435396581))
				{
					if (num2 > fXOrder.FilledQty)
					{
						FXOrder fXOrder2 = new FXOrder(fXOrder);
						fXOrder2.Status = ordStatus.PARTIALY_FILLED;
						fXOrder2.Volume = num2 - fXOrder.FilledQty;
						fXOrder2.FillPrice = fillPrice;
						imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num3.ToString(Class439.smethod_0(-435411092)), string_2));
						gdelegate7_0?.Invoke(this, fXOrder2);
					}
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				else if (text3 == Class439.smethod_0(-435396596) && num2 > fXOrder.FilledQty)
				{
					FXOrder fXOrder3 = new FXOrder(fXOrder);
					fXOrder3.Status = ordStatus.PARTIALY_FILLED;
					fXOrder3.Volume = num2 - fXOrder.FilledQty;
					fXOrder3.FillPrice = fillPrice;
					fXOrder.NumberOfFills++;
					fXOrder.FilledQty = num2;
					imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder3.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder3.FillPrice.ToString(Class439.smethod_0(-435411075)), num3.ToString(Class439.smethod_0(-435411092)), string_2));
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
		return true;
	}

	public bool imethod_33(FXOrder fxorder_0)
	{
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string text = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435395599) : Class439.smethod_0(-435395605));
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		string text2 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435411092));
		if (fxorder_0.RealVolume == 0.0)
		{
			fxorder_0.RealVolume = fxorder_0.Volume;
		}
		else if (dictionary_0.ContainsKey(fxorder_0.Symbol) && dictionary_0[fxorder_0.Symbol] < 1.0)
		{
			fxorder_0.RealVolume = fxorder_0.Volume;
		}
		string text3 = fxorder_0.RealVolume.ToString();
		string text4 = string.Empty;
		if (fxorder_0.Type == ordType.MARKET)
		{
			text2 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435411092));
			text4 = Class439.smethod_0(-435395620) + fxorder_0.Symbol + Class439.smethod_0(-435395673) + fxorder_0.ClientOrderId + Class439.smethod_0(-435409882) + text3 + Class439.smethod_0(-435417003) + fxorder_0.Type.ToString().ToLower();
		}
		if (fxorder_0.Type == ordType.LIMIT)
		{
			string text5 = Class439.smethod_0(-435395663);
			text2 = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435409531));
			if (fxorder_0.TimeInForce == ordTimeInForce.FOK)
			{
				text5 = Class439.smethod_0(-435395682);
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.IOC)
			{
				text5 = Class439.smethod_0(-435395731);
			}
			text4 = Class439.smethod_0(-435395620) + fxorder_0.Symbol + Class439.smethod_0(-435395673) + fxorder_0.ClientOrderId + Class439.smethod_0(-435395765) + fxorder_0.PostOnly.ToString().ToLower() + Class439.smethod_0(-435417061) + text2 + Class439.smethod_0(-435409882) + text3 + Class439.smethod_0(-435395751) + text5 + Class439.smethod_0(-435417003) + fxorder_0.Type.ToString().ToLower();
		}
		string string_ = imethod_2() + text + Class439.smethod_0(-435409364) + text4;
		imethod_43(Class439.smethod_0(-435410888) + text4);
		method_5(string_, text, text4, null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435413282)];
				if (jsonObject2[Class439.smethod_0(-435395805)] != null)
				{
					JsonObject jsonObject3 = (JsonObject)jsonObject2[Class439.smethod_0(-435395805)];
					fxorder_0.ExchangeOrderId = jsonObject3[Class439.smethod_0(-435414760)].ToString();
					if (jsonObject3[Class439.smethod_0(-435396566)].ToString() == Class439.smethod_0(-435395777))
					{
						FXOrder fXOrder = new FXOrder(fxorder_0);
						fXOrder.Status = ordStatus.FILLED;
						fXOrder.FillPrice = double.Parse(jsonObject3[Class439.smethod_0(-435414609)].ToString());
						fXOrder.RealVolume = double.Parse(jsonObject3[Class439.smethod_0(-435410380)].ToString());
						imethod_43(string.Format(Class439.smethod_0(-435409491), fxorder_0.ExchangeOrderId, fxorder_0.FillPrice.ToString(Class439.smethod_0(-435411075))));
						gdelegate7_0?.Invoke(this, fXOrder);
						return true;
					}
					if (!(jsonObject3[Class439.smethod_0(-435396566)].ToString() == Class439.smethod_0(-435396581)) && !(jsonObject3[Class439.smethod_0(-435396566)].ToString() == Class439.smethod_0(-435411350)))
					{
						imethod_24().Add(new FXOrder(fxorder_0));
						imethod_43(string.Format(Class439.smethod_0(-435409935), fxorder_0.ExchangeOrderId, string_2));
						fxorder_0.Status = ordStatus.OPENED;
						gdelegate7_0?.Invoke(this, fxorder_0);
						return true;
					}
					FXOrder fXOrder2 = new FXOrder(fxorder_0);
					fXOrder2.Status = ordStatus.CANCELED;
					fXOrder2.Comment = string.Empty;
					imethod_43(string.Format(Class439.smethod_0(-435395832), fxorder_0.ExchangeOrderId));
					gdelegate7_0?.Invoke(this, fXOrder2);
					return true;
				}
				if (jsonObject2[Class439.smethod_0(-435409468)] != null)
				{
					fxorder_0.Comment = jsonObject[Class439.smethod_0(-435409468)].ToString();
					fxorder_0.Status = ordStatus.REJECTED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_43(string.Format(Class439.smethod_0(-435410919), fxorder_0.Comment));
					return false;
				}
			}
			catch (Exception ex)
			{
				imethod_43(Class439.smethod_0(-435410009) + ex.StackTrace);
				fxorder_0.Status = ordStatus.REJECTED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				return false;
			}
			return true;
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
		string text = Class439.smethod_0(-435395819);
		string text2 = Class439.smethod_0(-435416447) + fxorder_0.ExchangeOrderId;
		string string_ = imethod_2() + text + Class439.smethod_0(-435409364) + text2;
		string string_2 = string.Empty;
		HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
		method_5(string_, text, text2, null, Class439.smethod_0(-435412042), out string_2, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				if (bool.Parse(jsonObject[Class439.smethod_0(-435416198)].ToString()) && ((JsonObject)jsonObject[Class439.smethod_0(-435395805)])[Class439.smethod_0(-435395850)].ToString() == Class439.smethod_0(-435396581))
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

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_1)
	{
		string string_ = null;
		string text = Class439.smethod_0(-435395902);
		string string_2 = imethod_2() + text;
		try
		{
			method_5(string_2, text, string.Empty, string_, Class439.smethod_0(-435411631), out var string_3, out var httpStatusCode_);
			if (httpStatusCode_ == HttpStatusCode.OK && string_3 != Class439.smethod_0(-435411713))
			{
				JsonObject jsonObject = (JsonObject)((JsonObject)JsonConvert.Import(string_3))[Class439.smethod_0(-435413282)];
				if (jsonObject != null)
				{
					dictionary_1.Add(Class439.smethod_0(-435413079), jsonObject[Class439.smethod_0(-435395964)].ToString());
				}
			}
		}
		catch
		{
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		return false;
	}

	public string imethod_41(string string_5)
	{
		return string.Empty;
	}

	public string imethod_42(string string_5, double double_0, string string_6)
	{
		return string.Empty;
	}

	private void method_6()
	{
		dictionary_0.Clear();
		string text = Class439.smethod_0(-435411631);
		string[] array = new string[4]
		{
			Class439.smethod_0(-435416707),
			Class439.smethod_0(-435413079),
			Class439.smethod_0(-435395986),
			Class439.smethod_0(-435395996)
		};
		for (int i = 0; i < array.Length; i++)
		{
			GClass43.smethod_15(Class439.smethod_0(-435395981) + array[i] + Class439.smethod_0(-435396043), string.Empty, null, text, string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var _, string.Empty);
			if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
			{
				continue;
			}
			JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435413282)];
			for (int j = 0; j < jsonArray.Length; j++)
			{
				JsonObject jsonObject = (JsonObject)jsonArray[j];
				if (bool.Parse(jsonObject[Class439.smethod_0(-435395094)].ToString()))
				{
					dictionary_0.Add(jsonObject[Class439.smethod_0(-435395078)].ToString(), double.Parse(jsonObject[Class439.smethod_0(-435395124)].ToString()));
				}
			}
		}
	}

	private void method_7()
	{
		GClass43.smethod_15(imethod_2() + Class439.smethod_0(-435395120) + imethod_4() + Class439.smethod_0(-435395147) + imethod_6() + Class439.smethod_0(-435395169), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var _, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435413282)];
			string_4 = jsonObject[Class439.smethod_0(-435395216)].ToString();
			timer_0.Enabled = false;
			timer_0.Interval = int.Parse(jsonObject[Class439.smethod_0(-435395257)].ToString()) * 1000 - 30000;
			timer_0.Enabled = true;
		}
		else
		{
			imethod_43(Class439.smethod_0(-435395244) + string_);
		}
	}

	public bool imethod_40()
	{
		method_7();
		method_6();
		return true;
	}
}
