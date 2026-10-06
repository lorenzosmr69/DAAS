using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class446 : GInterface2
{
	private sealed class Class447
	{
		public GClass47 gclass47_0;

		public Class446 class446_0;

		internal void method_0()
		{
			class446_0.method_9(gclass47_0);
		}
	}

	[Serializable]
	private sealed class Class448
	{
		public static readonly Class448 class448_0 = new Class448();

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

	private int int_0 = 5;

	private bool bool_0;

	private string string_3 = string.Empty;

	private int int_1;

	public string string_4 = Class439.smethod_0(-435394522);

	private int int_2;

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

	private int int_3;

	public bool bool_1;

	private Dictionary<string, string> dictionary_0 = new Dictionary<string, string>();

	private Dictionary<string, string> dictionary_1 = new Dictionary<string, string>();

	private string string_6 = Class439.smethod_0(-435394558);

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
	public void imethod_3(string string_7)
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
	public void imethod_5(string string_7)
	{
		string_0 = string_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_6()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_7(string string_7)
	{
		string_1 = string_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_8()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_9(string string_7)
	{
		string_2 = string_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_10()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_11(int int_4)
	{
		int_0 = int_4;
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

	public string method_0()
	{
		return string_3;
	}

	public void method_1(string string_7)
	{
		string_3 = string_7;
	}

	public int method_2()
	{
		return int_1;
	}

	public void method_3(int int_4)
	{
		int_1 = int_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_0()
	{
		return int_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_1(int int_4)
	{
		int_2 = int_4;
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

	public string method_4()
	{
		return string_5;
	}

	public void method_5(string string_7)
	{
		string_5 = string_7;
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

	private void method_6()
	{
		string path = Path.GetDirectoryName(AppContext.BaseDirectory) + Class439.smethod_0(-435394535);
		if (File.Exists(path))
		{
			string[] source = File.ReadAllLines(path);
			if (source.Any(Class448.class448_0.method_0))
			{
				method_1(source.FirstOrDefault(Class448.class448_0.method_1).Split('=')[1]);
			}
			if (source.Any(Class448.class448_0.method_2))
			{
				string_4 = source.FirstOrDefault(Class448.class448_0.method_3).Split('=')[1];
			}
		}
	}

	public void imethod_43(string string_7)
	{
		try
		{
			string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
			imethod_22().Insert(0, text + Class439.smethod_0(-435406247) + string_7);
		}
		catch (Exception)
		{
		}
	}

	public void method_7()
	{
		vmethod_0(bool_2: true);
		GC.SuppressFinalize(this);
	}

	protected void vmethod_0(bool bool_2)
	{
	}

	~Class446()
	{
		vmethod_0(bool_2: false);
	}

	[SpecialName]
	public string imethod_12()
	{
		ulong_0 = (ulong)(DateTime.UtcNow - dateTime_0).TotalSeconds;
		return ulong_0.ToString();
	}

	[SpecialName]
	public void imethod_13(string string_7)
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

	public void method_8(int int_4)
	{
		lock (object_0)
		{
			try
			{
				imethod_24().RemoveAt(int_4);
			}
			catch (Exception)
			{
			}
		}
	}

	public void method_9(GClass47 gclass47_0)
	{
		string empty = string.Empty;
		string text = null;
		string text2 = Class439.smethod_0(-435411631);
		string text3 = imethod_2() + string.Format(Class439.smethod_0(-435415994), gclass47_0.Name, 10);
		empty = string.Empty;
		text = null;
		text2 = Class439.smethod_0(-435411631);
		if (!imethod_14())
		{
			method_1(string.Empty);
		}
		GClass43.smethod_15(text3, empty, text, text2, Class439.smethod_0(-435411665), Class439.smethod_0(-435411658), out var text4, out var httpStatusCode_, out var string_, method_0());
		if (httpStatusCode_ == HttpStatusCode.OK && text4 != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject obj = (JsonObject)JsonConvert.Import(text4);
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
		imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, GClass43.smethod_16(text4), string_));
	}

	public void imethod_44()
	{
		if (imethod_20().Count == 1)
		{
			method_9(imethod_20()[0]);
			return;
		}
		for (int i = 0; i < imethod_20().Count; i++)
		{
			Class447 @class = new Class447();
			@class.class446_0 = this;
			@class.gclass47_0 = imethod_20()[i];
			new Thread(@class.method_0).Start();
		}
	}

	private string method_10(Dictionary<string, string> dictionary_2)
	{
		if (dictionary_2 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> item in dictionary_2)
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

	public void method_11(string string_7, string string_8, string string_9, string string_10, out string string_11, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string_11 = string.Empty;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			string text = imethod_12();
			string text2 = imethod_2() + string_8;
			if (string_10 == Class439.smethod_0(-435411631) && string_9 != null)
			{
				text2 = text2 + Class439.smethod_0(-435409364) + string_9;
			}
			httpWebRequest = (HttpWebRequest)WebRequest.Create(text2);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			httpWebRequest.Accept = Class439.smethod_0(-435411665);
			httpWebRequest.Method = string_10;
			if (imethod_14())
			{
				httpWebRequest.Proxy = new WebProxy(method_0(), BypassOnLocal: true);
			}
			else
			{
				httpWebRequest.Proxy = null;
			}
			using (SHA512 sHA = SHA512.Create())
			{
				string text3 = ((string_10 == Class439.smethod_0(-435411631)) ? string_9 : string.Empty);
				string text4 = ((string_10 == Class439.smethod_0(-435412042)) ? string_9 : string.Empty);
				byte[] bytes = Encoding.UTF8.GetBytes(text4 ?? string.Empty);
				string text5 = BitConverter.ToString(sHA.ComputeHash(bytes)).Replace(Class439.smethod_0(-435405027), string.Empty).ToLowerInvariant();
				string s = httpWebRequest.Method + Class439.smethod_0(-435393553) + string_8 + Class439.smethod_0(-435393553) + text3 + Class439.smethod_0(-435393553) + text5 + Class439.smethod_0(-435393553) + text;
				HMACSHA512 hMACSHA = new HMACSHA512(Encoding.UTF8.GetBytes(imethod_6()));
				try
				{
					byte[] array = hMACSHA.ComputeHash(Encoding.UTF8.GetBytes(s));
					httpWebRequest.Headers.Add(Class439.smethod_0(-435393561), BitConverter.ToString(array).Replace(Class439.smethod_0(-435405027), string.Empty).ToLowerInvariant());
				}
				finally
				{
					((IDisposable)hMACSHA).Dispose();
				}
			}
			httpWebRequest.Headers.Add(Class439.smethod_0(-435393550), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435393592), text);
		}
		catch (Exception ex)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_11 = Class439.smethod_0(-435416035) + ex.Message;
			return;
		}
		if (string_9 != null)
		{
			StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			try
			{
				streamWriter.Write(string_9);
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
			string_11 = streamReader.ReadToEnd();
			responseStream.Close();
			obj.Close();
			httpStatusCode_0 = HttpStatusCode.OK;
		}
		catch (WebException ex2)
		{
			if (ex2.Response != null)
			{
				string text6 = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				httpStatusCode_0 = ((HttpWebResponse)ex2.Response).StatusCode;
				string_11 = text6;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_11 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_11 = ex3.Message;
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
				string string_2 = Class439.smethod_0(-435393576) + string_6 + Class439.smethod_0(-435411126) + fXOrder.ExchangeOrderId;
				string string_3 = string.Empty;
				HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
				method_11(string.Empty, string_2, string_, Class439.smethod_0(-435411631), out string_3, out httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_3 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_3);
				string text = jsonObject[Class439.smethod_0(-435412156)].ToString();
				double num = Math.Abs(double.Parse(jsonObject[Class439.smethod_0(-435393629)].ToString()));
				fXOrder.RealVolume = Math.Abs(double.Parse(jsonObject[Class439.smethod_0(-435410960)].ToString()));
				double num2 = fXOrder.RealVolume - num;
				if (text == Class439.smethod_0(-435393602) && num == 0.0)
				{
					fXOrder.FillPrice = double.Parse(jsonObject[Class439.smethod_0(-435393655)].ToString());
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435416757), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_3));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_8(i);
					i = 0;
					continue;
				}
				if (num2 > fXOrder.FilledQty)
				{
					double num3 = fXOrder.Volume - num2;
					FXOrder fXOrder2 = new FXOrder(fXOrder);
					fXOrder2.Status = ordStatus.PARTIALY_FILLED;
					fXOrder2.Volume = (num2 - fXOrder.FilledQty) * fXOrder.Volume / fXOrder.RealVolume;
					fXOrder2.FillPrice = double.Parse(jsonObject[Class439.smethod_0(-435393655)].ToString());
					fXOrder.NumberOfFills++;
					fXOrder.FilledQty = num2;
					imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num3.ToString(Class439.smethod_0(-435411092))));
					gdelegate7_0?.Invoke(this, fXOrder2);
				}
				if (text == Class439.smethod_0(-435393602) && num > 0.0)
				{
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_3));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_8(i);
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
		fxorder_0.Symbol.Contains(Class439.smethod_0(-435412735));
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string string_ = Class439.smethod_0(-435393576) + string_6 + Class439.smethod_0(-435410569);
		JsonObject jsonObject = new JsonObject();
		string value = Class439.smethod_0(-435410628);
		string text2 = Class439.smethod_0(-435393634);
		try
		{
			if (dictionary_1[fxorder_0.Symbol] != null)
			{
				text2 = dictionary_1[fxorder_0.Symbol];
			}
		}
		catch
		{
		}
		string value2 = fxorder_0.RequestedPrice.ToString(text2);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			value2 = fxorder_0.LimitPrice.ToString(text2);
			value = Class439.smethod_0(-435393641);
			if (fxorder_0.TimeInForce == ordTimeInForce.GTC || fxorder_0.TimeInForce == ordTimeInForce.DAY)
			{
				value = Class439.smethod_0(-435393683);
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.IOC)
			{
				value = Class439.smethod_0(-435393669);
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.FOK)
			{
				value = Class439.smethod_0(-435393641);
			}
		}
		double num = 1.0;
		if (dictionary_0[fxorder_0.Symbol] != null)
		{
			num = double.Parse(dictionary_0[fxorder_0.Symbol]);
		}
		jsonObject.Add(Class439.smethod_0(-435393679), fxorder_0.Symbol);
		int num2 = (int)Math.Ceiling(fxorder_0.Volume / num);
		if (fxorder_0.Side == ordSide.SELL)
		{
			num2 = -num2;
		}
		if (fxorder_0.Closing)
		{
			jsonObject.Add(Class439.smethod_0(-435410960), 0);
			jsonObject.Add(Class439.smethod_0(-435393728), true);
		}
		else
		{
			jsonObject.Add(Class439.smethod_0(-435410960), num2);
		}
		if (fxorder_0.Type == ordType.LIMIT)
		{
			jsonObject.Add(Class439.smethod_0(-435410972), value2);
			jsonObject.Add(Class439.smethod_0(-435393700), value);
		}
		else
		{
			jsonObject.Add(Class439.smethod_0(-435410972), 0);
			jsonObject.Add(Class439.smethod_0(-435393700), Class439.smethod_0(-435393641));
		}
		text = jsonObject.ToString();
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_11(string.Empty, string_, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject2 = (JsonObject)JsonConvert.Import(string_2);
				if (jsonObject2[Class439.smethod_0(-435393750)] != null)
				{
					fxorder_0.Comment = string_2;
					fxorder_0.Status = ordStatus.REJECTED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_43(string.Format(Class439.smethod_0(-435410069), httpStatusCode_.ToString(), string_2));
					return false;
				}
				fxorder_0.ExchangeOrderId = jsonObject2[Class439.smethod_0(-435409928)].ToString();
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
		text = new JsonObject { 
		{
			Class439.smethod_0(-435414760),
			fxorder_0.ExchangeOrderId
		} }.ToString();
		method_11(string.Empty, Class439.smethod_0(-435393576) + string_6 + Class439.smethod_0(-435410569), text, Class439.smethod_0(-435410143), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			imethod_43(string.Format(Class439.smethod_0(-435409665), fxorder_0.ExchangeOrderId, string_));
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_2)
	{
		imethod_2();
		method_11(string.Empty, Class439.smethod_0(-435393754), null, Class439.smethod_0(-435411631), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435393787)];
			dictionary_2.Add(jsonObject[Class439.smethod_0(-435410251)].ToString(), jsonObject[Class439.smethod_0(-435410380)].ToString());
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		return false;
	}

	public string imethod_41(string string_7)
	{
		string text = null;
		string text2 = Class439.smethod_0(-435416158);
		string string_8 = imethod_2() + text2;
		text = Class439.smethod_0(-435416191) + string_7 + Class439.smethod_0(-435416174);
		method_11(string_8, string.Empty, text, Class439.smethod_0(-435411631), out var string_9, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_9 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_9);
			if (bool.Parse(jsonObject[Class439.smethod_0(-435416198)].ToString()))
			{
				return jsonObject[Class439.smethod_0(-435416204)].ToString();
			}
		}
		else
		{
			imethod_43(Class439.smethod_0(-435409775) + string_7 + Class439.smethod_0(-435409855) + string_9);
		}
		return string.Empty;
	}

	public string imethod_42(string string_7, double double_0, string string_8)
	{
		string text = null;
		string text2 = Class439.smethod_0(-435416250);
		string string_9 = imethod_2() + text2;
		text = Class439.smethod_0(-435416191) + string_7 + Class439.smethod_0(-435409871) + string_8 + Class439.smethod_0(-435409882) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435416285);
		method_11(string_9, string.Empty, text, Class439.smethod_0(-435412042), out var string_10, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_10 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_10);
			if (bool.Parse(jsonObject[Class439.smethod_0(-435416198)].ToString()))
			{
				string text3 = jsonObject[Class439.smethod_0(-435409928)].ToString();
				imethod_43(Class439.smethod_0(-435416292) + text3);
				return text3;
			}
			imethod_43(Class439.smethod_0(-435408925) + string_7 + Class439.smethod_0(-435409855) + jsonObject[Class439.smethod_0(-435416370)].ToString());
		}
		else
		{
			imethod_43(Class439.smethod_0(-435408925) + string_7 + Class439.smethod_0(-435409855) + string_10);
		}
		return string.Empty;
	}

	private void method_12()
	{
		if (dictionary_0.Count > 0)
		{
			return;
		}
		dictionary_0.Clear();
		dictionary_1.Clear();
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(imethod_2() + Class439.smethod_0(-435393576) + string_6 + Class439.smethod_0(-435393775), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var text, out var httpStatusCode_, out var _, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && text != Class439.smethod_0(-435411713))
		{
			JsonArray jsonArray = (JsonArray)JsonConvert.Import(text);
			for (int i = 0; i < jsonArray.Length; i++)
			{
				JsonObject jsonObject = (JsonObject)jsonArray[i];
				string key = jsonObject[Class439.smethod_0(-435417449)].ToString();
				string value = jsonObject[Class439.smethod_0(-435393818)].ToString();
				dictionary_0.Add(key, value);
				dictionary_1.Add(key, Class439.smethod_0(-435409133) + Math.Abs(Math.Log10(double.Parse(jsonObject[Class439.smethod_0(-435393842)].ToString()))).ToString(Class439.smethod_0(-435409158)));
			}
		}
		else
		{
			imethod_43(Class439.smethod_0(-435393839) + text);
		}
	}

	public bool imethod_40()
	{
		method_12();
		return true;
	}
}
