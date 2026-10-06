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

internal sealed class Class193 : GInterface2
{
	[Serializable]
	private sealed class Class194
	{
		public static readonly Class194 class194_0 = new Class194();

		public static Func<KeyValuePair<string, string>, string> func_0;

		public static Converter<byte, string> converter_0;

		public static Func<KeyValuePair<string, string>, string> func_1;

		internal string method_0(KeyValuePair<string, string> keyValuePair_0)
		{
			return keyValuePair_0.Key + keyValuePair_0.Value;
		}

		internal string method_1(byte byte_0)
		{
			return byte_0.ToString(Class439.smethod_0(-435389708));
		}

		internal string method_2(KeyValuePair<string, string> keyValuePair_0)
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
		return Class439.smethod_0(-435389755);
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

	~Class193()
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
		GClass43.smethod_15(imethod_2() + Class439.smethod_0(-435389786), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonArray jsonArray = (JsonArray)((JsonObject)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435413282)])[Class439.smethod_0(-435406093)];
				for (int i = 0; i < imethod_20().Count; i++)
				{
					GClass47 gClass = imethod_20()[i];
					for (int j = 0; j < jsonArray.Length; j++)
					{
						JsonObject jsonObject = (JsonObject)jsonArray[j];
						if (jsonObject[Class439.smethod_0(-435389800)].ToString() == gClass.Name)
						{
							double num = double.Parse(jsonObject[Class439.smethod_0(-435392323)].ToString());
							double num2 = double.Parse(jsonObject[Class439.smethod_0(-435389808)].ToString());
							double num3 = 1000000.0;
							double num4 = 1000000.0;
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

	private static Dictionary<string, string> smethod_0()
	{
		return new Dictionary<string, string>();
	}

	private static string smethod_1()
	{
		return Math.Floor(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds * 1000.0).ToString();
	}

	private string method_4(Dictionary<string, string> dictionary_0)
	{
		string s = string.Join(string.Empty, dictionary_0.Select(Class194.class194_0.method_0)) + imethod_6();
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		return string.Concat(Array.ConvertAll(SHA256.Create().ComputeHash(bytes, 0, bytes.Length), Class194.class194_0.method_1));
	}

	public void method_5(string string_4, string string_5, Dictionary<string, string> dictionary_0, out string string_6, out HttpStatusCode httpStatusCode_0)
	{
		string text = imethod_2() + string_5;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		HttpWebRequest httpWebRequest = null;
		if (dictionary_0 != null && dictionary_0.Count > 0)
		{
			string text2 = string.Join(Class439.smethod_0(-435406000), dictionary_0.Select(Class194.class194_0.method_2));
			Console.WriteLine(Class439.smethod_0(-435389848) + text2);
			if (string_4 == Class439.smethod_0(-435412042))
			{
				httpWebRequest = (HttpWebRequest)WebRequest.Create(text);
				httpWebRequest.Method = string_4;
				byte[] bytes = Encoding.ASCII.GetBytes(text2);
				httpWebRequest.ContentType = Class439.smethod_0(-435412002);
				httpWebRequest.ContentLength = bytes.Length;
				using Stream stream = httpWebRequest.GetRequestStream();
				stream.Write(bytes, 0, bytes.Length);
			}
			else
			{
				text = text + Class439.smethod_0(-435409364) + text2;
				httpWebRequest = (HttpWebRequest)WebRequest.Create(text);
				httpWebRequest.Method = string_4;
			}
		}
		else
		{
			httpWebRequest = (HttpWebRequest)WebRequest.Create(text);
			httpWebRequest.Method = string_4;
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
		catch (WebException ex)
		{
			if (ex.Response != null)
			{
				string text3 = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
				httpStatusCode_0 = ((HttpWebResponse)ex.Response).StatusCode;
				string_6 = text3;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_6 = ex.Message;
			}
		}
		catch (Exception ex2)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_6 = ex2.Message;
		}
	}

	private void method_6(FXOrder fxorder_0, JsonArray jsonArray_0)
	{
		if (jsonArray_0 == null)
		{
			return;
		}
		double num = 0.0;
		fxorder_0.NumberOfFills = 0;
		fxorder_0.AccPrice = 0.0;
		for (int num2 = jsonArray_0.Length - 1; num2 >= 0; num2--)
		{
			JsonObject obj = (JsonObject)jsonArray_0[num2];
			double num3 = double.Parse(obj[Class439.smethod_0(-435410972)].ToString());
			double num4 = double.Parse(obj[Class439.smethod_0(-435389828)].ToString());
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
				imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), (fxorder_0.Volume - fxorder_0.FilledQty).ToString(Class439.smethod_0(-435411092))));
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
				Dictionary<string, string> dictionary = smethod_0();
				dictionary.Add(Class439.smethod_0(-435389879), imethod_4());
				dictionary.Add(Class439.smethod_0(-435414760), fXOrder.ExchangeOrderId);
				dictionary.Add(Class439.smethod_0(-435409031), fXOrder.Symbol);
				dictionary.Add(Class439.smethod_0(-435389861), smethod_1());
				dictionary.Add(Class439.smethod_0(-435389866), method_4(dictionary));
				method_5(Class439.smethod_0(-435412042), Class439.smethod_0(-435389907), dictionary, out var string_, out var httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
				if (int.Parse(jsonObject[Class439.smethod_0(-435414771)].ToString()) == 0)
				{
					JsonObject jsonObject2 = (JsonObject)((JsonObject)jsonObject[Class439.smethod_0(-435406093)])[Class439.smethod_0(-435389903)];
					int num = int.Parse(jsonObject2[Class439.smethod_0(-435412156)].ToString());
					JsonArray jsonArray_ = (JsonArray)jsonObject2[Class439.smethod_0(-435389946)];
					if (num == 2)
					{
						double fillPrice = double.Parse(jsonObject2[Class439.smethod_0(-435389929)].ToString());
						fXOrder.FillPrice = fillPrice;
						fXOrder.Status = ordStatus.FILLED;
						imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_));
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(i);
						i = 0;
					}
					if (num == 3)
					{
						method_6(fXOrder, jsonArray_);
					}
					if (num == 4)
					{
						method_6(fXOrder, jsonArray_);
						imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_));
						fXOrder.Status = ordStatus.CANCELED;
						gdelegate7_0?.Invoke(this, fXOrder);
						method_3(i);
						i = 0;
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
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		Dictionary<string, string> dictionary = smethod_0();
		dictionary.Add(Class439.smethod_0(-435389879), imethod_4());
		string value = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435411092));
		string text = fxorder_0.Volume.ToString(Class439.smethod_0(-435409531));
		if (fxorder_0.Type == ordType.LIMIT)
		{
			value = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435409531));
		}
		dictionary.Add(Class439.smethod_0(-435410972), value);
		string value2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435416937) : Class439.smethod_0(-435416935));
		string value3 = ((fxorder_0.Type == ordType.MARKET) ? Class439.smethod_0(-435416458) : Class439.smethod_0(-435416498));
		if (fxorder_0.Volume != 0.0)
		{
			text = ((fxorder_0.Side == ordSide.SELL) ? text : (fxorder_0.Volume * fxorder_0.RequestedPrice).ToString(Class439.smethod_0(-435420124)));
		}
		dictionary.Add(Class439.smethod_0(-435391893), value2);
		dictionary.Add(Class439.smethod_0(-435409031), fxorder_0.Symbol);
		dictionary.Add(Class439.smethod_0(-435389861), smethod_1());
		dictionary.Add(Class439.smethod_0(-435405616), value3);
		dictionary.Add(Class439.smethod_0(-435389828), text);
		dictionary.Add(Class439.smethod_0(-435389866), method_4(dictionary));
		imethod_43(Class439.smethod_0(-435388953) + dictionary.ToString());
		method_5(Class439.smethod_0(-435412042), Class439.smethod_0(-435388968), dictionary, out var string_, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
				if (jsonObject[Class439.smethod_0(-435414771)] == null || int.Parse(jsonObject[Class439.smethod_0(-435414771)].ToString()) == 0)
				{
					JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435406093)];
					fxorder_0.ExchangeOrderId = jsonObject2[Class439.smethod_0(-435414760)].ToString();
					imethod_24().Add(new FXOrder(fxorder_0));
					imethod_43(string.Format(Class439.smethod_0(-435409935), fxorder_0.ExchangeOrderId, string_));
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					return true;
				}
				fxorder_0.Comment = jsonObject[Class439.smethod_0(-435416370)].ToString();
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
		fxorder_0.Comment = string_;
		fxorder_0.Status = ordStatus.REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410069), httpStatusCode_.ToString(), string_));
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
		Dictionary<string, string> dictionary = smethod_0();
		dictionary.Add(Class439.smethod_0(-435389879), imethod_4());
		dictionary.Add(Class439.smethod_0(-435414760), fxorder_0.ExchangeOrderId);
		dictionary.Add(Class439.smethod_0(-435409031), fxorder_0.Symbol);
		dictionary.Add(Class439.smethod_0(-435389861), smethod_1());
		dictionary.Add(Class439.smethod_0(-435389866), method_4(dictionary));
		imethod_43(Class439.smethod_0(-435389016) + dictionary.ToString());
		method_5(Class439.smethod_0(-435412042), Class439.smethod_0(-435389042), dictionary, out var string_, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
				if (jsonObject[Class439.smethod_0(-435414771)] == null || int.Parse(jsonObject[Class439.smethod_0(-435414771)].ToString()) == 0)
				{
					imethod_43(string.Format(Class439.smethod_0(-435410126), fxorder_0.ExchangeOrderId, string_));
				}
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
		Dictionary<string, string> dictionary = smethod_0();
		dictionary.Add(Class439.smethod_0(-435389879), imethod_4());
		dictionary.Add(Class439.smethod_0(-435389861), smethod_1());
		dictionary.Add(Class439.smethod_0(-435389866), method_4(dictionary));
		method_5(Class439.smethod_0(-435412042), Class439.smethod_0(-435389034), dictionary, out var string_, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
		if (jsonObject == null)
		{
			return;
		}
		JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435406093)];
		if (jsonObject2 == null)
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)jsonObject2[Class439.smethod_0(-435389084)];
		if (jsonArray == null || list_2 != null)
		{
			return;
		}
		for (int i = 0; i < jsonArray.Length; i++)
		{
			JsonObject jsonObject3 = (JsonObject)jsonArray[i];
			double num = double.Parse(jsonObject3[Class439.smethod_0(-435389068)].ToString());
			if (num > 0.0)
			{
				dictionary_0.Add(jsonObject3[Class439.smethod_0(-435389119)].ToString(), num.ToString());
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
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
