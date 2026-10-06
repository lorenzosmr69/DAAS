using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class513 : GInterface2
{
	[Serializable]
	private sealed class Class514
	{
		public static readonly Class514 class514_0 = new Class514();

		public static Func<string, bool> func_0;

		public static Func<string, bool> func_1;

		public static Func<string, bool> func_2;

		public static Comparison<string> comparison_0;

		internal bool method_0(string string_0)
		{
			return string_0.Contains(Class439.smethod_0(-435415793));
		}

		internal bool method_1(string string_0)
		{
			return string_0.Contains(Class439.smethod_0(-435415793));
		}

		internal bool method_2(string string_0)
		{
			return string_0.Contains(Class439.smethod_0(-435415793));
		}

		internal int method_3(string string_0, string string_1)
		{
			return string.CompareOrdinal(string_0, string_1);
		}
	}

	private string string_0 = Class439.smethod_0(-435392526);

	private SessionQualifier sessionQualifier_0;

	private string string_1;

	private string string_2;

	private string string_3;

	private int int_0;

	private bool bool_0;

	private int int_1;

	public string string_4 = Class439.smethod_0(-435392570);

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

	private string string_6 = string.Empty;

	private string string_7 = string.Empty;

	private Dictionary<string, string> dictionary_0 = new Dictionary<string, string>();

	private Dictionary<string, string> dictionary_1 = new Dictionary<string, string>();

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
	public void imethod_3(string string_8)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_4()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_5(string string_8)
	{
		string_1 = string_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_6()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_7(string string_8)
	{
		string_2 = string_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public string imethod_8()
	{
		return string_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_9(string string_8)
	{
		string_3 = string_8;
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
		return string_5;
	}

	public void method_1(string string_8)
	{
		string_5 = string_8;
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

	private void method_2()
	{
		string path = Path.GetDirectoryName(AppContext.BaseDirectory) + Class439.smethod_0(-435392606);
		if (File.Exists(path))
		{
			string[] source = File.ReadAllLines(path);
			if (source.Any(Class514.class514_0.method_0))
			{
				string_4 = Class439.smethod_0(-435392588) + source.FirstOrDefault(Class514.class514_0.method_1).Split('=')[1];
				string_0 = source.FirstOrDefault(Class514.class514_0.method_2).Split('=')[1];
			}
		}
	}

	public void imethod_43(string string_8)
	{
		string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
		imethod_22().Insert(0, text + Class439.smethod_0(-435406247) + string_8);
	}

	public void method_3()
	{
		vmethod_0(bool_1: true);
		GC.SuppressFinalize(this);
	}

	protected void vmethod_0(bool bool_1)
	{
	}

	~Class513()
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
	public void imethod_13(string string_8)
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

	private void method_4()
	{
		if (dictionary_0.Count > 0)
		{
			return;
		}
		dictionary_0.Clear();
		dictionary_1.Clear();
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(Class439.smethod_0(-435392633), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var text, out var httpStatusCode_, out var _, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && text != Class439.smethod_0(-435411713))
		{
			JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(text))[Class439.smethod_0(-435406093)];
			for (int i = 0; i < jsonArray.Length; i++)
			{
				JsonObject jsonObject = (JsonObject)jsonArray[i];
				string text3 = jsonObject[Class439.smethod_0(-435409031)].ToString();
				string text4 = jsonObject[Class439.smethod_0(-435392655)].ToString();
				if (text4 == Class439.smethod_0(-435408758))
				{
					text4 = jsonObject[Class439.smethod_0(-435392680)].ToString();
				}
				dictionary_0.Add(text3.ToUpper(), text4);
				if (jsonObject[Class439.smethod_0(-435392734)] != null)
				{
					dictionary_1.Add(text3.ToUpper(), Class439.smethod_0(-435409133) + jsonObject[Class439.smethod_0(-435392734)].ToString());
				}
			}
		}
		else
		{
			imethod_43(Class439.smethod_0(-435418336) + text);
		}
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
		GClass43.smethod_15(imethod_2() + Class439.smethod_0(-435392716), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var text, out var httpStatusCode_, out var arg, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && text != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(text))[Class439.smethod_0(-435406093)];
				for (int i = 0; i < imethod_20().Count; i++)
				{
					GClass47 gClass = imethod_20()[i];
					for (int j = 0; j < jsonArray.Length; j++)
					{
						JsonObject jsonObject = (JsonObject)jsonArray[j];
						if (jsonObject[Class439.smethod_0(-435409031)].ToString() == gClass.Name)
						{
							double num = double.Parse(jsonObject[Class439.smethod_0(-435395375)].ToString());
							double num2 = double.Parse(jsonObject[Class439.smethod_0(-435395365)].ToString());
							double num3 = double.Parse(jsonObject[Class439.smethod_0(-435392738)].ToString());
							double num4 = double.Parse(jsonObject[Class439.smethod_0(-435392792)].ToString());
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
		imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, text, arg));
	}

	private string method_6()
	{
		return string.Format(Class439.smethod_0(-435392774), imethod_4(), Class439.smethod_0(-435392841), 2, DateTime.UtcNow.ToString(Class439.smethod_0(-435392892)));
	}

	private string method_7(string string_8)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = string_8.Split('&');
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] source = array2[i].Split('=');
			sortedDictionary.Add(source.First(), method_8(source.Last()));
		}
		foreach (KeyValuePair<string, string> item in sortedDictionary)
		{
			stringBuilder.Append(item.Key).Append('=').Append(item.Value)
				.Append('&');
		}
		return stringBuilder.ToString().TrimEnd('&');
	}

	public string method_8(string string_8)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < string_8.Length; i++)
		{
			char value = string_8[i];
			if (HttpUtility.UrlEncode(value.ToString(), Encoding.UTF8).Length > 1)
			{
				stringBuilder.Append(HttpUtility.UrlEncode(value.ToString(), Encoding.UTF8).ToUpper());
			}
			else
			{
				stringBuilder.Append(value);
			}
		}
		return stringBuilder.ToString();
	}

	private static string smethod_0(string string_8, string string_9)
	{
		HMACSHA256 hMACSHA = new HMACSHA256(Encoding.UTF8.GetBytes(string_9));
		try
		{
			return Convert.ToBase64String(hMACSHA.ComputeHash(Encoding.UTF8.GetBytes(string_8)));
		}
		finally
		{
			((IDisposable)hMACSHA).Dispose();
		}
	}

	private string method_9(string string_8, string string_9, string string_10, string string_11)
	{
		string empty = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string_8.ToString().ToUpper()).Append('\n').Append(string_9)
			.Append('\n')
			.Append(string_10)
			.Append('\n');
		string[] array = string_11.Split('&');
		List<string> list = new List<string>();
		string[] array2 = array;
		foreach (string item in array2)
		{
			list.Add(item);
		}
		list.Sort(Class514.class514_0.method_3);
		foreach (string item2 in list)
		{
			stringBuilder.Append(item2).Append('&');
		}
		empty = stringBuilder.ToString().TrimEnd('&');
		empty = smethod_0(empty, imethod_6());
		return method_8(empty);
	}

	public void method_10(string string_8, string string_9, string string_10, string string_11, out string string_12, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			string text = method_7(method_6() + ((string_11 == Class439.smethod_0(-435411631)) ? string_10 : string.Empty));
			string text2 = method_9(string_11, string_0, string_9, text);
			text = text + Class439.smethod_0(-435392926) + text2;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(imethod_2() + string_9 + Class439.smethod_0(-435409364) + text);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			if (string_11 == Class439.smethod_0(-435411631))
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			}
			else
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			}
			httpWebRequest.Method = string_11;
			httpWebRequest.Timeout = -1;
			httpWebRequest.Proxy = null;
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_12 = Class439.smethod_0(-435412083);
			return;
		}
		if (string_11 == Class439.smethod_0(-435412042) && string_10 != string.Empty)
		{
			StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			try
			{
				streamWriter.Write(string_10);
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
			string_12 = streamReader.ReadToEnd();
			responseStream.Close();
			obj.Close();
			httpStatusCode_0 = HttpStatusCode.OK;
		}
		catch (WebException ex2)
		{
			if (ex2.Response != null)
			{
				string text3 = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				httpStatusCode_0 = ((HttpWebResponse)ex2.Response).StatusCode;
				string_12 = text3;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_12 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_12 = ex3.Message;
		}
	}

	private void method_11()
	{
		imethod_2();
		method_10(string.Empty, Class439.smethod_0(-435392912), string.Empty, Class439.smethod_0(-435411631), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && !(string_ == Class439.smethod_0(-435411713)))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
			if (jsonObject[Class439.smethod_0(-435406093)] == null)
			{
				if (jsonObject[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435409468))
				{
					imethod_43(Class439.smethod_0(-435393012) + string_);
				}
				return;
			}
			JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435406093)];
			for (int i = 0; i < jsonArray.Length; i++)
			{
				JsonObject jsonObject2 = (JsonObject)jsonArray[i];
				if (jsonObject2[Class439.smethod_0(-435405616)].ToString() == Class439.smethod_0(-435400256) && jsonObject2[Class439.smethod_0(-435395850)].ToString() == Class439.smethod_0(-435400225))
				{
					string_6 = jsonObject2[Class439.smethod_0(-435409928)].ToString();
				}
				if (jsonObject2[Class439.smethod_0(-435405616)].ToString() == Class439.smethod_0(-435400279) && jsonObject2[Class439.smethod_0(-435395850)].ToString() == Class439.smethod_0(-435400225))
				{
					string_7 = jsonObject2[Class439.smethod_0(-435409928)].ToString();
				}
			}
		}
		else
		{
			imethod_43(Class439.smethod_0(-435392929));
		}
	}

	private void method_12(FXOrder fxorder_0)
	{
		string empty = string.Empty;
		HttpStatusCode httpStatusCode = HttpStatusCode.NotFound;
		string string_ = Class439.smethod_0(-435400262) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435400318);
		empty = string.Empty;
		httpStatusCode = HttpStatusCode.NotFound;
		method_10(string.Empty, string_, string.Empty, Class439.smethod_0(-435411631), out empty, out httpStatusCode);
		if (httpStatusCode != HttpStatusCode.OK || !(empty != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(empty);
		if (jsonObject[Class439.smethod_0(-435412156)].ToString() != Class439.smethod_0(-435412143))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435406093)];
		double num = 0.0;
		fxorder_0.NumberOfFills = 0;
		fxorder_0.AccPrice = 0.0;
		for (int i = 0; i < jsonArray.Length; i++)
		{
			JsonObject jsonObject2 = (JsonObject)jsonArray[i];
			double num2 = ((jsonObject2[Class439.smethod_0(-435410972)] == null) ? 0.0 : double.Parse(jsonObject2[Class439.smethod_0(-435410972)].ToString()));
			double num3 = ((jsonObject2[Class439.smethod_0(-435400298)] == null) ? 0.0 : double.Parse(jsonObject2[Class439.smethod_0(-435400298)].ToString()));
			double num4 = ((jsonObject2[Class439.smethod_0(-435400326)] == null) ? 0.0 : double.Parse(jsonObject2[Class439.smethod_0(-435400326)].ToString()));
			if (num2 < 1E-08 && num3 > 0.0)
			{
				num2 = num4 / num3;
			}
			num += num3;
			fxorder_0.NumberOfFills++;
			fxorder_0.AccPrice += num2 * num3;
			if (fxorder_0.Status != ordStatus.FILLED && num > fxorder_0.FilledQty && Math.Abs(num - fxorder_0.Volume) > 1E-06)
			{
				fxorder_0.FilledQty = num;
				FXOrder fXOrder = new FXOrder(fxorder_0);
				fXOrder.Status = ordStatus.PARTIALY_FILLED;
				fXOrder.Volume = num3;
				fXOrder.FillPrice = num2;
				imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), (fxorder_0.Volume - fxorder_0.FilledQty).ToString(Class439.smethod_0(-435411092)), empty));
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
				string string_ = Class439.smethod_0(-435400262) + fXOrder.ExchangeOrderId;
				string string_2 = string.Empty;
				HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
				method_10(string.Empty, string_, string.Empty, Class439.smethod_0(-435411631), out string_2, out httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				if (!(jsonObject[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435412143)))
				{
					continue;
				}
				JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435406093)];
				string text = jsonObject2[Class439.smethod_0(-435395850)].ToString();
				if (text.Contains(Class439.smethod_0(-435400382)))
				{
					continue;
				}
				if (text == Class439.smethod_0(-435395777))
				{
					fXOrder.Status = ordStatus.FILLED;
					method_12(fXOrder);
					if (fXOrder.NumberOfFills > 0)
					{
						fXOrder.FillPrice = fXOrder.AccPrice / fXOrder.Volume;
					}
					else
					{
						fXOrder.FillPrice = double.Parse(jsonObject2[Class439.smethod_0(-435410972)].ToString());
					}
					imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_5(i);
					i = 0;
				}
				else if (!(text == Class439.smethod_0(-435411243)) && !(text == Class439.smethod_0(-435400353)))
				{
					if (text == Class439.smethod_0(-435400412))
					{
						method_12(fXOrder);
					}
				}
				else
				{
					method_12(fXOrder);
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_5(i);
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
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string string_ = Class439.smethod_0(-435400439);
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		string text = ((fxorder_0.Margin == 0) ? string_6 : string_7);
		string text2 = ((fxorder_0.Margin == 0) ? Class439.smethod_0(-435400453) : Class439.smethod_0(-435400470));
		if (fxorder_0.RequestedPrice < 1E-08)
		{
			fxorder_0.RequestedPrice = 1.0;
		}
		double num = ((fxorder_0.Side == ordSide.SELL) ? fxorder_0.Volume : (fxorder_0.Volume * fxorder_0.RequestedPrice));
		string text3 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435400506) : Class439.smethod_0(-435400463));
		string text4 = Class439.smethod_0(-435390404);
		if (dictionary_0.ContainsKey(fxorder_0.Symbol.ToUpper()))
		{
			text4 = dictionary_0[fxorder_0.Symbol.ToUpper()];
		}
		string text5 = Class439.smethod_0(-435409531);
		try
		{
			if (dictionary_1[fxorder_0.Symbol.ToUpper()] != null)
			{
				text5 = dictionary_1[fxorder_0.Symbol.ToUpper()];
			}
		}
		catch
		{
		}
		string text6 = string.Empty;
		if (fxorder_0.Type == ordType.LIMIT)
		{
			num = fxorder_0.Volume;
			text3 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435400540) : Class439.smethod_0(-435400492));
			if (fxorder_0.TimeInForce == ordTimeInForce.FOK)
			{
				text3 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435400551) : Class439.smethod_0(-435400523));
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.IOC)
			{
				text3 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435400580) : Class439.smethod_0(-435400606));
			}
			text6 = Class439.smethod_0(-435400625) + fxorder_0.LimitPrice.ToString(text5) + Class439.smethod_0(-435414084);
		}
		string text7 = Class439.smethod_0(-435400612) + text + Class439.smethod_0(-435391458) + num.ToString(Class439.smethod_0(-435409133) + text4) + Class439.smethod_0(-435414084) + text6 + Class439.smethod_0(-435400666) + text2 + Class439.smethod_0(-435400652) + fxorder_0.Symbol + Class439.smethod_0(-435391479) + text3 + Class439.smethod_0(-435420342);
		imethod_43(Class439.smethod_0(-435410888) + text7);
		method_10(string.Empty, string_, text7, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				string text8 = jsonObject[Class439.smethod_0(-435412156)].ToString();
				if (text8 == Class439.smethod_0(-435409468))
				{
					fxorder_0.Comment = jsonObject[Class439.smethod_0(-435400677)].ToString();
					fxorder_0.Status = ordStatus.REJECTED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_43(string.Format(Class439.smethod_0(-435410919), fxorder_0.Comment));
					return false;
				}
				if (text8 == Class439.smethod_0(-435412143))
				{
					fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435406093)].ToString();
					imethod_24().Add(new FXOrder(fxorder_0));
					imethod_43(string.Format(Class439.smethod_0(-435409935), fxorder_0.ExchangeOrderId, string_2));
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					return true;
				}
			}
			catch (Exception ex)
			{
				fxorder_0.Comment = ex.Message;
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
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string string_ = imethod_2() + Class439.smethod_0(-435400683);
		string string_2 = Class439.smethod_0(-435400262) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435399682);
		method_10(string_, string_2, string.Empty, Class439.smethod_0(-435412042), out var string_3, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_3 != Class439.smethod_0(-435411713))
		{
			try
			{
				if (!(((JsonObject)JsonConvert.Import(string_3))[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435412143)))
				{
					fxorder_0.Status = ordStatus.CANCEL_REJECTED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_43(string.Format(Class439.smethod_0(-435399742), fxorder_0.ExchangeOrderId, string_3));
					return false;
				}
				imethod_43(string.Format(Class439.smethod_0(-435410126), fxorder_0.ExchangeOrderId, string_3));
			}
			catch (Exception)
			{
			}
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_3));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_2)
	{
		imethod_2();
		method_10(string.Empty, Class439.smethod_0(-435392912), string.Empty, Class439.smethod_0(-435411631), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || string_ == Class439.smethod_0(-435411713))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
		if (jsonObject[Class439.smethod_0(-435406093)] == null)
		{
			return;
		}
		string text = ((JsonObject)((JsonArray)jsonObject[Class439.smethod_0(-435406093)])[0])[Class439.smethod_0(-435409928)].ToString();
		method_10(string.Empty, Class439.smethod_0(-435399798) + text + Class439.smethod_0(-435399786), string.Empty, Class439.smethod_0(-435411631), out string_, out httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
		{
			return;
		}
		jsonObject = (JsonObject)JsonConvert.Import(string_);
		if (jsonObject[Class439.smethod_0(-435412156)].ToString() != Class439.smethod_0(-435412143))
		{
			return;
		}
		JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435406093)];
		if (jsonObject2 == null)
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)jsonObject2[Class439.smethod_0(-435392404)];
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				for (int i = 0; i < jsonArray.Length; i++)
				{
					JsonObject jsonObject3 = (JsonObject)jsonArray[i];
					try
					{
						if (double.Parse(jsonObject3[Class439.smethod_0(-435410300)].ToString()) > 0.0 && jsonObject3[Class439.smethod_0(-435410251)].ToString() == item)
						{
							dictionary_2.Add(item, jsonObject3[Class439.smethod_0(-435410300)].ToString());
						}
					}
					catch (Exception)
					{
					}
				}
			}
			return;
		}
		for (int j = 0; j < jsonArray.Length; j++)
		{
			JsonObject jsonObject4 = (JsonObject)jsonArray[j];
			try
			{
				if (double.Parse(jsonObject4[Class439.smethod_0(-435410300)].ToString()) > 0.0)
				{
					dictionary_2.Add(jsonObject4[Class439.smethod_0(-435410251)].ToString(), jsonObject4[Class439.smethod_0(-435410300)].ToString());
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

	public string imethod_41(string string_8)
	{
		string string_9 = Class439.smethod_0(-435420480) + string_8;
		string string_10 = imethod_2() + Class439.smethod_0(-435417860);
		method_10(string_10, string.Empty, string_9, Class439.smethod_0(-435411631), out var string_11, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_11 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_11);
			if (bool.Parse(jsonObject[Class439.smethod_0(-435416198)].ToString()))
			{
				return ((JsonObject)jsonObject[Class439.smethod_0(-435413282)])[Class439.smethod_0(-435407097)].ToString();
			}
			imethod_43(Class439.smethod_0(-435408925) + string_8 + Class439.smethod_0(-435409855) + jsonObject[Class439.smethod_0(-435405649)].ToString());
		}
		else
		{
			imethod_43(Class439.smethod_0(-435420399) + string_8 + Class439.smethod_0(-435409855) + string_11);
		}
		return string.Empty;
	}

	public string imethod_42(string string_8, double double_0, string string_9)
	{
		string string_10 = Class439.smethod_0(-435420480) + string_8 + Class439.smethod_0(-435417050) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435409871) + string_9;
		string string_11 = imethod_2() + Class439.smethod_0(-435417892);
		method_10(string_11, string.Empty, string_10, Class439.smethod_0(-435411631), out var string_12, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_12 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_12);
			if (bool.Parse(jsonObject[Class439.smethod_0(-435416198)].ToString()))
			{
				string text = ((JsonObject)jsonObject[Class439.smethod_0(-435413282)])[Class439.smethod_0(-435417945)].ToString();
				imethod_43(Class439.smethod_0(-435416292) + text);
				return text;
			}
			imethod_43(Class439.smethod_0(-435408925) + string_8 + Class439.smethod_0(-435409855) + jsonObject[Class439.smethod_0(-435405649)].ToString());
		}
		else
		{
			imethod_43(Class439.smethod_0(-435408925) + string_8 + Class439.smethod_0(-435409855) + string_12);
		}
		return string.Empty;
	}

	public bool imethod_40()
	{
		method_2();
		method_4();
		method_11();
		if (string_6 == string.Empty && string_7 == string.Empty)
		{
			return false;
		}
		return true;
	}
}
