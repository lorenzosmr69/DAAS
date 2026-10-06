using System;
using System.Collections.Generic;
using System.Globalization;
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
using Newtonsoft.Json;

internal sealed class Class493 : GInterface2
{
	[Serializable]
	private sealed class Class494
	{
		public static readonly Class494 class494_0 = new Class494();

		public static Func<string, string> func_0;

		public static Func<KeyValuePair<string, object>, string> func_1;

		internal string method_0(string string_0)
		{
			return string.Format(Class439.smethod_0(-435399086), string_0);
		}

		internal string method_1(KeyValuePair<string, object> keyValuePair_0)
		{
			return keyValuePair_0.Key + Class439.smethod_0(-435389747) + keyValuePair_0.Value;
		}
	}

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
		return Class439.smethod_0(-435399128);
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

	~Class493()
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
	}

	private static byte[] smethod_0(string string_4)
	{
		byte[] array = new byte[string_4.Length];
		for (int i = 0; i < string_4.Length; i++)
		{
			char c = string_4[i];
			if (c <= '\u007f')
			{
				array[i] = (byte)c;
			}
			else
			{
				array[i] = 63;
			}
		}
		return array;
	}

	internal static string smethod_1(string string_4, string string_5)
	{
		byte[] key = smethod_0(string_5);
		byte[] buffer = smethod_0(string_4);
		HMACSHA256 hMACSHA = new HMACSHA256(key);
		try
		{
			return BitConverter.ToString(hMACSHA.ComputeHash(buffer)).Replace(Class439.smethod_0(-435405027), string.Empty);
		}
		finally
		{
			((IDisposable)hMACSHA).Dispose();
		}
	}

	private string method_4(string string_4, IDictionary<string, object> idictionary_0)
	{
		StringBuilder stringBuilder = new StringBuilder(new Uri(imethod_2() + string_4).ToString());
		foreach (string key in idictionary_0.Keys)
		{
			stringBuilder.Append(',');
			object obj = idictionary_0[key];
			stringBuilder.AppendFormat(arg1: (obj != null && obj.GetType().IsArray && typeof(string).IsAssignableFrom(obj.GetType().GetElementType())) ? ((!(obj is string[] array) || !Class483.smethod_0(array)) ? string.Empty : string.Join(Class439.smethod_0(-435414108), array.Select(Class494.class494_0.method_0))) : ((!(obj is string)) ? obj : ((string)obj).Replace(Class439.smethod_0(-435399167), string.Empty).Replace(Class439.smethod_0(-435393553), string.Empty)), provider: CultureInfo.InvariantCulture, format: Class439.smethod_0(-435395322), arg0: key);
		}
		return smethod_1(stringBuilder.ToString(), imethod_6());
	}

	public void method_5(string string_4, IDictionary<string, object> idictionary_0, string string_5, out string string_6, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string text = null;
		try
		{
			string value = method_4(string_4, idictionary_0);
			idictionary_0.Add(Class439.smethod_0(-435399143), value);
			text = Newtonsoft.Json.JsonConvert.SerializeObject(idictionary_0);
			httpWebRequest = (HttpWebRequest)WebRequest.Create(imethod_2() + string_4);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			httpWebRequest.Method = string_5;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_6 = Class439.smethod_0(-435412083);
			return;
		}
		if (text != null)
		{
			StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			try
			{
				streamWriter.Write(text);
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
			string_6 = streamReader.ReadToEnd();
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
				string_6 = text2;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_6 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_6 = ex3.Message;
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
				string string_ = Class439.smethod_0(-435398167);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(Class439.smethod_0(-435398200), imethod_4());
				dictionary.Add(Class439.smethod_0(-435398203), imethod_12());
				dictionary.Add(Class439.smethod_0(-435398191), fXOrder.ExchangeOrderId);
				method_5(string_, dictionary, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)) || imethod_24().IndexOf(fXOrder) < 0)
				{
					continue;
				}
				JsonObject jsonObject = (JsonObject)Jayrock.Json.Conversion.JsonConvert.Import(string_2);
				if (jsonObject[Class439.smethod_0(-435398239)].ToString() == Class439.smethod_0(-435419458))
				{
					continue;
				}
				double num = double.Parse(jsonObject[Class439.smethod_0(-435398222)].ToString());
				double num2 = double.Parse(jsonObject[Class439.smethod_0(-435398266)].ToString());
				double fillPrice = ((jsonObject[Class439.smethod_0(-435398251)] == null) ? 0.0 : double.Parse(jsonObject[Class439.smethod_0(-435398251)].ToString()));
				if (jsonObject[Class439.smethod_0(-435398239)].ToString() == Class439.smethod_0(-435391742))
				{
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
					continue;
				}
				if (jsonObject[Class439.smethod_0(-435398239)].ToString() == Class439.smethod_0(-435398300))
				{
					if (num2 > fXOrder.FilledQty)
					{
						fXOrder.Status = ordStatus.PARTIALY_FILLED;
						fXOrder.FillPrice = fillPrice;
						fXOrder.FilledQty = num2;
						fXOrder.Volume = num2;
						imethod_43(string.Format(Class439.smethod_0(-435398310), num2.ToString(Class439.smethod_0(-435411092)), num.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075))));
						gdelegate7_0?.Invoke(this, fXOrder);
					}
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
					continue;
				}
				if (jsonObject[Class439.smethod_0(-435398239)].ToString() == Class439.smethod_0(-435398396) && num2 > fXOrder.FilledQty)
				{
					double num3 = fXOrder.Volume - num2;
					FXOrder fXOrder2 = new FXOrder(fXOrder);
					fXOrder2.Status = ordStatus.PARTIALY_FILLED;
					fXOrder2.Volume = num2 - fXOrder.FilledQty;
					fXOrder2.FillPrice = fXOrder.FillPrice;
					fXOrder.NumberOfFills++;
					fXOrder.FilledQty = num2;
					imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num3.ToString(Class439.smethod_0(-435411092))));
					gdelegate7_0?.Invoke(this, fXOrder2);
				}
				if (jsonObject[Class439.smethod_0(-435398239)].ToString() == Class439.smethod_0(-435419742))
				{
					fXOrder.FillPrice = fillPrice;
					fXOrder.FilledQty = num2;
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435409491), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075))));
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
		string string_ = Class439.smethod_0(-435398418);
		string symbol = fxorder_0.Symbol;
		string value = symbol.Split('-')[0];
		string value2 = symbol.Split('-')[1];
		string value3 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435398434) : Class439.smethod_0(-435398450));
		string value4 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435410750));
		string value5 = fxorder_0.Volume.ToString(Class439.smethod_0(-435411075));
		if (fxorder_0.Type == ordType.LIMIT)
		{
			string_ = Class439.smethod_0(-435398484);
			value3 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435398498) : Class439.smethod_0(-435398513));
			value4 = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410750));
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(Class439.smethod_0(-435398200), imethod_4());
		dictionary.Add(Class439.smethod_0(-435398203), imethod_12());
		dictionary.Add(Class439.smethod_0(-435398545), value);
		dictionary.Add(Class439.smethod_0(-435398539), value2);
		dictionary.Add(Class439.smethod_0(-435391881), value3);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			dictionary.Add(Class439.smethod_0(-435410972), value4);
		}
		dictionary.Add(Class439.smethod_0(-435389828), value5);
		imethod_43(Class439.smethod_0(-435410888) + string.Join(Class439.smethod_0(-435414108), dictionary.Select(Class494.class494_0.method_1).ToArray()));
		method_5(string_, dictionary, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)Jayrock.Json.Conversion.JsonConvert.Import(string_2);
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435398575)].ToString();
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
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(Class439.smethod_0(-435398200), imethod_4());
		dictionary.Add(Class439.smethod_0(-435398203), imethod_12());
		dictionary.Add(Class439.smethod_0(-435398191), fxorder_0.ExchangeOrderId);
		method_5(Class439.smethod_0(-435398623), dictionary, Class439.smethod_0(-435412042), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		string string_ = Class439.smethod_0(-435398644);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(Class439.smethod_0(-435398200), imethod_4());
		dictionary.Add(Class439.smethod_0(-435398203), imethod_12());
		method_5(string_, dictionary, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)Jayrock.Json.Conversion.JsonConvert.Import(string_2);
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				for (int i = 0; i < jsonArray.Length; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[i];
					if (jsonObject[Class439.smethod_0(-435397653)].ToString() == item.ToUpper())
					{
						dictionary_0.Add(item, jsonObject[Class439.smethod_0(-435397634)].ToString());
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
				if (double.Parse(jsonObject2[Class439.smethod_0(-435397634)].ToString()) > 0.0)
				{
					dictionary_0.Add(jsonObject2[Class439.smethod_0(-435397653)].ToString(), jsonObject2[Class439.smethod_0(-435397634)].ToString());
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
		imethod_2();
		method_5(string.Empty, null, Class439.smethod_0(-435412042), out var string_5, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_5 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)Jayrock.Json.Conversion.JsonConvert.Import(string_5);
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
		imethod_43(Class439.smethod_0(-435409775) + string_4 + Class439.smethod_0(-435409855) + string_5);
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		string string_6 = imethod_2();
		_ = new string[6]
		{
			Class439.smethod_0(-435415037),
			string_4,
			Class439.smethod_0(-435409882),
			double_0.ToString(Class439.smethod_0(-435410649)),
			Class439.smethod_0(-435409871),
			string_5
		};
		method_5(string_6, null, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)Jayrock.Json.Conversion.JsonConvert.Import(string_7);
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
