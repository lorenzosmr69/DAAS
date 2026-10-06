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

internal sealed class Class477 : GInterface2
{
	private sealed class Class478
	{
		public string string_0;

		internal bool method_0(KeyValuePair<string, string> keyValuePair_0)
		{
			return keyValuePair_0.Key.ToUpper() == string_0.ToUpper();
		}
	}

	private sealed class Class479
	{
		public string string_0;

		internal bool method_0(KeyValuePair<string, string> keyValuePair_0)
		{
			return keyValuePair_0.Key.ToUpper() == string_0.ToUpper();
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

	private string string_4;

	public object object_0 = new object();

	private GDelegate2 gdelegate2_0;

	private GDelegate7 gdelegate7_0;

	private GDelegate5 gdelegate5_0;

	private DateTime dateTime_0 = new DateTime(1970, 1, 1);

	private ulong ulong_0;

	private int int_2;

	private HMACSHA384 hmacsha384_0;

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
		return Class439.smethod_0(-435417396);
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
	public string imethod_12()
	{
		return string_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_13(string string_5)
	{
		string_4 = string_5;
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

	~Class477()
	{
		vmethod_0(bool_1: false);
	}

	public ulong method_3()
	{
		ulong_0 = (ulong)(DateTime.UtcNow - dateTime_0).TotalMilliseconds;
		return ulong_0;
	}

	public void method_4(ulong ulong_1)
	{
	}

	public void imethod_32()
	{
		imethod_17(ConnectionStatus.DISCONNECTED);
		hmacsha384_0 = new HMACSHA384(Encoding.UTF8.GetBytes(imethod_6()));
		if (imethod_20() == null)
		{
			imethod_21(new FXSymbolList());
		}
		if (imethod_22() == null)
		{
			imethod_23(new List<string>());
		}
		imethod_25(new List<FXOrder>());
		method_5();
	}

	private void method_5()
	{
		try
		{
			GClass43.smethod_15(Class439.smethod_0(-435417426), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var _, string.Empty);
			if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
			{
				return;
			}
			JsonArray jsonArray = (JsonArray)((JsonObject)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435406093)])[Class439.smethod_0(-435409041)];
			for (int i = 0; i < jsonArray.Length; i++)
			{
				JsonObject obj = (JsonObject)jsonArray[i];
				string key = obj[Class439.smethod_0(-435417449)].ToString();
				JsonArray jsonArray2 = (JsonArray)obj[Class439.smethod_0(-435409078)];
				for (int j = 0; j < jsonArray2.Length; j++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray2[j];
					if (jsonObject[Class439.smethod_0(-435409084)].ToString() == Class439.smethod_0(-435409067))
					{
						string text = jsonObject[Class439.smethod_0(-435409116)].ToString();
						int num = text.IndexOf('1');
						text = ((num >= 2) ? (Class439.smethod_0(-435409097) + new string('0', num - 1)) : Class439.smethod_0(-435408758));
						dictionary_1.Add(key, text);
					}
					if (jsonObject[Class439.smethod_0(-435409084)].ToString() == Class439.smethod_0(-435409140))
					{
						string text2 = jsonObject[Class439.smethod_0(-435409173)].ToString();
						text2 = text2.Replace('1', '0');
						dictionary_0.Add(key, text2);
					}
				}
			}
		}
		catch
		{
		}
	}

	public void method_6(int int_3)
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
		string empty2 = string.Empty;
		string text = null;
		string text2 = Class439.smethod_0(-435411631);
		StringBuilder stringBuilder = new StringBuilder();
		empty2 = imethod_2() + Class439.smethod_0(-435414074);
		text2 = Class439.smethod_0(-435411631);
		for (int i = 0; i < imethod_20().Count; i++)
		{
			GClass47 gClass = imethod_20()[i];
			stringBuilder.Append(Class439.smethod_0(-435414100) + gClass.Name + Class439.smethod_0(-435414108));
		}
		stringBuilder.Length--;
		GClass43.smethod_15(empty2, empty, text, text2, Class439.smethod_0(-435412002), string.Empty, out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			int j = 1;
			try
			{
				for (; j < string_.Length; j += 2)
				{
					int num = j + 1;
					int num2 = j + 1;
					for (; string_[j] != ']'; j++)
					{
					}
					if (j == string_.Length - 1)
					{
						break;
					}
					num2 = j;
					string[] array = string_.Substring(num, num2 - num).Replace(Class439.smethod_0(-435414084), string.Empty).Split(',');
					for (int k = 0; k < imethod_20().Count; k++)
					{
						GClass47 gClass2 = imethod_20()[k];
						if (Class439.smethod_0(-435414100) + gClass2.Name == array[0])
						{
							double double_ = gClass2.double_4;
							double double_2 = gClass2.double_5;
							gClass2.double_4 = double.Parse(array[1].ToString());
							gClass2.double_6 = double.Parse(array[2].ToString());
							gClass2.double_5 = double.Parse(array[3].ToString());
							gClass2.double_7 = double.Parse(array[4].ToString());
							gClass2.dateTime_0 = DateTime.Now;
							gClass2.dateTime_1 = DateTime.Now;
							if ((Math.Abs(gClass2.double_4 - double_) > 1E-06 || Math.Abs(gClass2.double_5 - double_2) > 1E-06) && gdelegate2_0 != null)
							{
								gdelegate2_0(this, gClass2);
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
		imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, GClass43.smethod_16(string_), string_2));
	}

	private string method_7(ulong ulong_1)
	{
		string result = null;
		try
		{
			string s = string.Format(Class439.smethod_0(-435417502), imethod_4(), ulong_1);
			HMACSHA256 hMACSHA = new HMACSHA256(Convert.FromBase64String(imethod_6()));
			try
			{
				result = Convert.ToBase64String(hMACSHA.ComputeHash(Encoding.UTF8.GetBytes(s)));
			}
			finally
			{
				((IDisposable)hMACSHA).Dispose();
			}
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435417473) + ex.Message);
		}
		return result;
	}

	public void method_8(string string_5, string string_6, string string_7, string string_8, out string string_9, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string_9 = string.Empty;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			string text = string_5;
			if (string_8 == Class439.smethod_0(-435411631))
			{
				text = text + Class439.smethod_0(-435409364) + string_7;
			}
			httpWebRequest = (HttpWebRequest)WebRequest.Create(text);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			if (string_8 == Class439.smethod_0(-435412042))
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435411665);
				httpWebRequest.Accept = Class439.smethod_0(-435411665);
			}
			else
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435412002);
				httpWebRequest.Accept = Class439.smethod_0(-435412002);
			}
			httpWebRequest.Method = string_8;
			httpWebRequest.Proxy = null;
			ulong ulong_ = method_3();
			httpWebRequest.Headers.Add(Class439.smethod_0(-435392025), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435392013), ulong_.ToString());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435392051), method_7(ulong_));
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_9 = Class439.smethod_0(-435412083);
		}
		if (string_7 != null && string_8 == Class439.smethod_0(-435412042))
		{
			StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			try
			{
				streamWriter.Write(string_7);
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
			string_9 = streamReader.ReadToEnd();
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
				string_9 = text2;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_9 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_9 = ex3.Message;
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
				string string_ = imethod_2() + Class439.smethod_0(-435392045);
				text = string.Format(Class439.smethod_0(-435392069), fXOrder.ExchangeOrderId, fXOrder.Symbol);
				string string_2 = string.Empty;
				HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
				method_8(string_, string.Empty, text, Class439.smethod_0(-435411631), out string_2, out httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				if (jsonObject[Class439.smethod_0(-435416198)].ToString() != Class439.smethod_0(-435404838))
				{
					continue;
				}
				JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435406093)];
				if (jsonArray.Length == 0)
				{
					continue;
				}
				for (int j = 0; j < jsonArray.Length; j++)
				{
					JsonObject jsonObject2 = (JsonObject)jsonArray[j];
					if (jsonObject2[Class439.smethod_0(-435409928)].ToString() != fXOrder.ExchangeOrderId)
					{
						continue;
					}
					double fillPrice = double.Parse(jsonObject2[Class439.smethod_0(-435410972)].ToString());
					double num = double.Parse(jsonObject2[Class439.smethod_0(-435418556)].ToString());
					double num2 = double.Parse(jsonObject2[Class439.smethod_0(-435392104)].ToString());
					double num3 = num - num2;
					if (jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435392151))
					{
						fXOrder.FillPrice = fillPrice;
						fXOrder.Status = ordStatus.FILLED;
						imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
						gdelegate7_0?.Invoke(this, fXOrder);
						method_6(i);
						i = 0;
					}
					else if (jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435419798))
					{
						if (num3 > fXOrder.FilledQty)
						{
							FXOrder fXOrder2 = new FXOrder(fXOrder);
							fXOrder2.Status = ordStatus.PARTIALY_FILLED;
							fXOrder2.Volume = num3 - fXOrder.FilledQty;
							fXOrder2.FillPrice = fillPrice;
							imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num2.ToString(Class439.smethod_0(-435411092)), string_2));
							gdelegate7_0?.Invoke(this, fXOrder2);
						}
						imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
						fXOrder.Status = ordStatus.CANCELED;
						gdelegate7_0?.Invoke(this, fXOrder);
						method_6(i);
						i = 0;
					}
					else if (num3 > fXOrder.FilledQty)
					{
						FXOrder fXOrder3 = new FXOrder(fXOrder);
						fXOrder3.Status = ordStatus.PARTIALY_FILLED;
						fXOrder3.Volume = num3 - fXOrder.FilledQty;
						fXOrder3.FillPrice = fillPrice;
						fXOrder.NumberOfFills++;
						fXOrder.FilledQty = num3;
						imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder3.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder3.FillPrice.ToString(Class439.smethod_0(-435411075)), num2.ToString(Class439.smethod_0(-435411092)), string_2));
						gdelegate7_0?.Invoke(this, fXOrder3);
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
		try
		{
			string text = null;
			string string_ = imethod_2() + Class439.smethod_0(-435414187);
			text = Class439.smethod_0(-435414108) + string.Format(Class439.smethod_0(-435414209), fxorder_0.ExchangeOrderId);
			method_8(string_, Class439.smethod_0(-435414272), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
			if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713) && bool.Parse(((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435414299)].ToString()))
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
			string text = null;
			string string_ = imethod_2() + Class439.smethod_0(-435414187);
			text = Class439.smethod_0(-435414108) + string.Format(Class439.smethod_0(-435414209), fxorder_0.ExchangeOrderId);
			method_8(string_, Class439.smethod_0(-435414272), text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
			if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
			{
				JsonObject obj = (JsonObject)JsonConvert.Import(string_2);
				bool flag = bool.Parse(obj[Class439.smethod_0(-435414293)].ToString());
				bool flag2 = bool.Parse(obj[Class439.smethod_0(-435414299)].ToString());
				double.Parse(obj[Class439.smethod_0(-435410972)].ToString());
				double fillPrice = double.Parse(obj[Class439.smethod_0(-435414328)].ToString());
				double.Parse(obj[Class439.smethod_0(-435414314)].ToString());
				double.Parse(obj[Class439.smethod_0(-435414630)].ToString());
				if (!flag && !flag2)
				{
					fxorder_0.FillPrice = fillPrice;
					fxorder_0.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435411224), fxorder_0.ExchangeOrderId, fxorder_0.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
					return true;
				}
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
		string string_ = imethod_2() + Class439.smethod_0(-435419792);
		string text2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		string text3 = Class439.smethod_0(-435409531);
		try
		{
			if (dictionary_0[fxorder_0.Symbol.ToUpper()] != null)
			{
				text3 = dictionary_0[fxorder_0.Symbol.ToUpper()];
			}
		}
		catch
		{
		}
		string text4 = Class439.smethod_0(-435410646);
		string arg = fxorder_0.RequestedPrice.ToString(text3);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text4 = Class439.smethod_0(-435410732);
			arg = fxorder_0.LimitPrice.ToString(text3);
		}
		double num = fxorder_0.Volume;
		if (fxorder_0.Type == ordType.MARKET && fxorder_0.Side == ordSide.BUY)
		{
			num = fxorder_0.RequestedPrice * fxorder_0.Volume;
		}
		text = Class439.smethod_0(-435410678) + string.Format(Class439.smethod_0(-435392134), fxorder_0.Symbol, num.ToString(Class439.smethod_0(-435411092)), text2, text4);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text += string.Format(Class439.smethod_0(-435392246), arg);
		}
		text += Class439.smethod_0(-435410724);
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_8(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				if (jsonObject[Class439.smethod_0(-435416198)].ToString() == Class439.smethod_0(-435404838))
				{
					JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435406093)];
					fxorder_0.ExchangeOrderId = jsonObject2[Class439.smethod_0(-435409928)].ToString();
					imethod_43(string.Format(Class439.smethod_0(-435409603), fxorder_0.ExchangeOrderId));
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_24().Add(new FXOrder(fxorder_0));
					return true;
				}
				fxorder_0.Comment = jsonObject[Class439.smethod_0(-435405649)].ToString();
				fxorder_0.Status = ordStatus.REJECTED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_43(string.Format(Class439.smethod_0(-435410069), httpStatusCode_.ToString(), string_2));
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
		string string_ = imethod_2() + Class439.smethod_0(-435419792);
		text = Class439.smethod_0(-435410678) + string.Format(Class439.smethod_0(-435414209), fxorder_0.ExchangeOrderId) + Class439.smethod_0(-435410724);
		method_8(string_, string.Empty, text, Class439.smethod_0(-435410143), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
			if (jsonObject[Class439.smethod_0(-435416198)].ToString() != Class439.smethod_0(-435404838))
			{
				fxorder_0.Comment = jsonObject[Class439.smethod_0(-435405649)].ToString();
				fxorder_0.Status = ordStatus.CANCEL_REJECTED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_43(string.Format(Class439.smethod_0(-435413626), fxorder_0.ExchangeOrderId, string_2));
				return false;
			}
			imethod_43(string.Format(Class439.smethod_0(-435409665), fxorder_0.ExchangeOrderId, string_2));
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), GClass43.smethod_16(string_2)));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_2)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435413682);
		HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
		method_8(string_, Class439.smethod_0(-435413668), null, Class439.smethod_0(-435412042), out var string_2, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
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
						if (jsonObject[Class439.smethod_0(-435410251)].ToString() == item.ToLower() && jsonObject[Class439.smethod_0(-435405616)].ToString() != Class439.smethod_0(-435413725))
						{
							dictionary_2.Add(item + Class439.smethod_0(-435413699) + jsonObject[Class439.smethod_0(-435405616)].ToString(), jsonObject[Class439.smethod_0(-435410380)].ToString());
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
					if (jsonObject2[Class439.smethod_0(-435405616)].ToString() != Class439.smethod_0(-435413725) && double.Parse(jsonObject2[Class439.smethod_0(-435410380)].ToString()) > 0.0)
					{
						dictionary_2.Add(jsonObject2[Class439.smethod_0(-435410251)].ToString() + Class439.smethod_0(-435413699) + jsonObject2[Class439.smethod_0(-435405616)].ToString(), jsonObject2[Class439.smethod_0(-435410380)].ToString());
					}
				}
				catch (Exception)
				{
				}
			}
		}
		else
		{
			imethod_43(string.Format(Class439.smethod_0(-435413707), string_2));
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		string string_ = null;
		string string_2 = imethod_2() + Class439.smethod_0(-435413787);
		HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
		method_8(string_2, Class439.smethod_0(-435413816), string_, Class439.smethod_0(-435412042), out var string_3, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_3 != Class439.smethod_0(-435411713))
		{
			JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_3);
			for (int i = 0; i < jsonArray.Length; i++)
			{
				JsonObject jsonObject = (JsonObject)jsonArray[i];
				GClass74 gClass = new GClass74();
				gClass.method_3(jsonObject[Class439.smethod_0(-435409031)].ToString());
				gClass.method_5(double.Parse(jsonObject[Class439.smethod_0(-435410380)].ToString()));
				gClass.method_25(double.Parse(jsonObject[Class439.smethod_0(-435413796)].ToString()));
				list_2.Add(gClass);
			}
		}
		method_8(imethod_2() + Class439.smethod_0(-435413803), Class439.smethod_0(-435413825), string_, Class439.smethod_0(-435412042), out string_3, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_3 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject2 = (JsonObject)((JsonArray)JsonConvert.Import(string_3))[0];
			GClass74 gClass2 = new GClass74();
			gClass2.method_3(Class439.smethod_0(-435413882));
			gClass2.method_5(double.Parse(jsonObject2[Class439.smethod_0(-435413869)].ToString()));
			gClass2.method_25(0.0);
			list_2.Add(gClass2);
			GClass74 gClass3 = new GClass74();
			gClass3.method_3(Class439.smethod_0(-435413917));
			gClass3.method_5(double.Parse(jsonObject2[Class439.smethod_0(-435413903)].ToString()));
			gClass3.method_25(0.0);
			list_2.Add(gClass3);
			GClass74 gClass4 = new GClass74();
			gClass4.method_3(Class439.smethod_0(-435413925));
			gClass4.method_5(100.0 * (gClass2.method_4() / gClass3.method_4()));
			gClass4.method_25(0.0);
			list_2.Add(gClass4);
			JsonArray jsonArray2 = (JsonArray)jsonObject2[Class439.smethod_0(-435413970)];
			for (int j = 0; j < jsonArray2.Length; j++)
			{
				JsonObject jsonObject3 = (JsonObject)jsonArray2[j];
				foreach (string item in list_3)
				{
					if (jsonObject3[Class439.smethod_0(-435413966)].ToString() == item)
					{
						GClass74 gClass5 = new GClass74();
						gClass5.method_3(Class439.smethod_0(-435414004) + item);
						gClass5.method_5(double.Parse(jsonObject3[Class439.smethod_0(-435413990)].ToString()));
						gClass5.method_25(0.0);
						list_2.Add(gClass5);
					}
				}
			}
		}
		return true;
	}

	public string imethod_41(string string_5)
	{
		Class479 @class = new Class479();
		@class.string_0 = string_5;
		string text = null;
		string string_6 = imethod_2() + Class439.smethod_0(-435413011);
		HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
		string empty = string.Empty;
		empty = new Dictionary<string, string>
		{
			{
				Class439.smethod_0(-435416707),
				Class439.smethod_0(-435413002)
			},
			{
				Class439.smethod_0(-435413056),
				Class439.smethod_0(-435413026)
			},
			{
				Class439.smethod_0(-435413079),
				Class439.smethod_0(-435413081)
			},
			{
				Class439.smethod_0(-435413066),
				Class439.smethod_0(-435413108)
			},
			{
				Class439.smethod_0(-435413092),
				Class439.smethod_0(-435413142)
			},
			{
				Class439.smethod_0(-435413126),
				Class439.smethod_0(-435413136)
			},
			{
				Class439.smethod_0(-435413172),
				Class439.smethod_0(-435413158)
			},
			{
				Class439.smethod_0(-435413161),
				Class439.smethod_0(-435413214)
			},
			{
				Class439.smethod_0(-435413191),
				Class439.smethod_0(-435413193)
			}
		}.First(@class.method_0).Value;
		if (empty == string.Empty)
		{
			imethod_43(Class439.smethod_0(-435413245) + @class.string_0);
			return string.Empty;
		}
		text = Class439.smethod_0(-435413267) + empty + Class439.smethod_0(-435413251);
		method_8(string_6, Class439.smethod_0(-435413011), text, Class439.smethod_0(-435412042), out var string_7, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_7);
			if (jsonObject[Class439.smethod_0(-435413282)].ToString() == Class439.smethod_0(-435416198))
			{
				return jsonObject[Class439.smethod_0(-435416204)].ToString();
			}
		}
		else
		{
			imethod_43(Class439.smethod_0(-435409775) + @class.string_0 + Class439.smethod_0(-435409855) + string_7);
		}
		return string.Empty;
	}

	public string imethod_42(string string_5, double double_0, string string_6)
	{
		Class478 @class = new Class478();
		@class.string_0 = string_5;
		string text = null;
		string string_7 = imethod_2() + Class439.smethod_0(-435413011);
		HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
		string empty = string.Empty;
		empty = new Dictionary<string, string>
		{
			{
				Class439.smethod_0(-435416707),
				Class439.smethod_0(-435413002)
			},
			{
				Class439.smethod_0(-435413056),
				Class439.smethod_0(-435413026)
			},
			{
				Class439.smethod_0(-435413079),
				Class439.smethod_0(-435413081)
			},
			{
				Class439.smethod_0(-435413066),
				Class439.smethod_0(-435413108)
			},
			{
				Class439.smethod_0(-435413092),
				Class439.smethod_0(-435413142)
			},
			{
				Class439.smethod_0(-435413126),
				Class439.smethod_0(-435413136)
			},
			{
				Class439.smethod_0(-435413172),
				Class439.smethod_0(-435413158)
			},
			{
				Class439.smethod_0(-435413333),
				Class439.smethod_0(-435413338)
			},
			{
				Class439.smethod_0(-435413315),
				Class439.smethod_0(-435413365)
			},
			{
				Class439.smethod_0(-435413372),
				Class439.smethod_0(-435413358)
			},
			{
				Class439.smethod_0(-435413400),
				Class439.smethod_0(-435413402)
			},
			{
				Class439.smethod_0(-435413392),
				Class439.smethod_0(-435413425)
			},
			{
				Class439.smethod_0(-435413414),
				Class439.smethod_0(-435413424)
			}
		}.First(@class.method_0).Value;
		if (empty == string.Empty)
		{
			imethod_43(Class439.smethod_0(-435413460) + @class.string_0);
			return string.Empty;
		}
		string text2 = Class439.smethod_0(-435413480);
		string[] array = @class.string_0.Split('_');
		if (array.Length > 1)
		{
			text2 = array[1];
		}
		text = Class439.smethod_0(-435420693) + empty + Class439.smethod_0(-435420686) + text2 + Class439.smethod_0(-435420709) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435420760) + string_6 + Class439.smethod_0(-435414084);
		method_8(string_7, Class439.smethod_0(-435413011), text, Class439.smethod_0(-435412042), out var string_8, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_8 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_8);
			if (jsonObject[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435416198))
			{
				string text3 = jsonObject[Class439.smethod_0(-435420738)].ToString();
				imethod_43(Class439.smethod_0(-435416292) + text3);
				return text3;
			}
		}
		else
		{
			imethod_43(Class439.smethod_0(-435408925) + @class.string_0 + Class439.smethod_0(-435409855) + string_8);
		}
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
