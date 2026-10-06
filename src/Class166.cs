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

internal sealed class Class166 : GInterface2
{
	[Serializable]
	private sealed class Class167
	{
		public static readonly Class167 class167_0 = new Class167();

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

	public string string_4 = Class439.smethod_0(-435415789);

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

	public void method_1(string string_6)
	{
		string_3 = string_6;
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

	public void method_5(string string_6)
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

	private void method_6()
	{
		string path = Path.GetDirectoryName(AppContext.BaseDirectory) + Class439.smethod_0(-435415822);
		if (File.Exists(path))
		{
			string[] source = File.ReadAllLines(path);
			if (source.Any(Class167.class167_0.method_0))
			{
				method_1(source.FirstOrDefault(Class167.class167_0.method_1).Split('=')[1]);
			}
			if (source.Any(Class167.class167_0.method_2))
			{
				string_4 = source.FirstOrDefault(Class167.class167_0.method_3).Split('=')[1];
			}
		}
		string text = Class439.smethod_0(-435415871);
		string string_ = imethod_2() + text;
		string string_2 = string.Format(Class439.smethod_0(-435415898), 59000);
		string string_3 = string.Empty;
		HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
		method_12(string_, string.Empty, string_2, Class439.smethod_0(-435411631), out string_3, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_3 != Class439.smethod_0(-435411713))
		{
			string value = ((JsonObject)JsonConvert.Import(string_3))[Class439.smethod_0(-435415925)].ToString();
			bool_1 = bool.Parse(value);
		}
	}

	public void imethod_43(string string_6)
	{
		try
		{
			string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
			imethod_22().Insert(0, text + Class439.smethod_0(-435406247) + string_6);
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

	~Class166()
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
		method_8();
	}

	public static string smethod_0(string string_6)
	{
		if (string_6.Contains('.'))
		{
			return string_6.TrimEnd('0').TrimEnd('.');
		}
		return string_6;
	}

	private void method_8()
	{
		try
		{
			GClass43.smethod_15(Class439.smethod_0(-435415918), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var _, string.Empty);
			if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
			{
				return;
			}
			JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435409041)];
			for (int i = 0; i < jsonArray.Length; i++)
			{
				JsonObject obj = (JsonObject)jsonArray[i];
				string key = obj[Class439.smethod_0(-435409031)].ToString();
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
						string string_3 = jsonObject[Class439.smethod_0(-435409173)].ToString();
						string_3 = smethod_0(string_3).Replace('1', '0');
						dictionary_0.Add(key, string_3);
					}
				}
			}
		}
		catch
		{
		}
	}

	public void method_9(int int_4)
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

	public void method_10(GClass47 gclass47_0)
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
		GClass43.smethod_15(text3, empty, text, text2, Class439.smethod_0(-435411665), Class439.smethod_0(-435411658), out var string_, out var httpStatusCode_, out var string_2, method_0());
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject obj = (JsonObject)JsonConvert.Import(string_);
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
		GClass43.smethod_15(imethod_2() + Class439.smethod_0(-435416004), string.Empty, null, Class439.smethod_0(-435411631), string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_);
				for (int i = 0; i < imethod_20().Count; i++)
				{
					GClass47 gClass = imethod_20()[i];
					for (int j = 0; j < jsonArray.Length; j++)
					{
						JsonObject jsonObject = (JsonObject)jsonArray[j];
						if (jsonObject[Class439.smethod_0(-435409031)].ToString() == gClass.Name)
						{
							double num = double.Parse(jsonObject[Class439.smethod_0(-435409226)].ToString());
							double num2 = double.Parse(jsonObject[Class439.smethod_0(-435409279)].ToString());
							double num3 = double.Parse(jsonObject[Class439.smethod_0(-435409264)].ToString());
							double num4 = double.Parse(jsonObject[Class439.smethod_0(-435409299)].ToString());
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

	private string method_11(Dictionary<string, string> dictionary_2)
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

	public void method_12(string string_6, string string_7, string string_8, string string_9, out string string_10, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string_10 = string.Empty;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			string_8 = ((string_8 == null) ? (Class439.smethod_0(-435409313) + imethod_12()) : (string_8 + Class439.smethod_0(-435409335) + imethod_12()));
			string text = BitConverter.ToString(GClass43.smethod_5(Encoding.UTF8.GetBytes(string_8), Encoding.UTF8.GetBytes(imethod_6()))).Replace(Class439.smethod_0(-435405027), string.Empty);
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_6 + Class439.smethod_0(-435409364) + string_8 + Class439.smethod_0(-435409372) + text);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.Method = string_9;
			if (imethod_14())
			{
				httpWebRequest.Proxy = new WebProxy(method_0(), BypassOnLocal: true);
			}
			else
			{
				httpWebRequest.Proxy = null;
			}
			httpWebRequest.Headers.Add(Class439.smethod_0(-435409398), imethod_4());
		}
		catch (Exception ex)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_10 = Class439.smethod_0(-435416035) + ex.Message;
			return;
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
				string text2 = Class439.smethod_0(-435415056);
				string string_ = imethod_2() + text2;
				text = Class439.smethod_0(-435416595) + fXOrder.Symbol.ToUpper() + Class439.smethod_0(-435416577) + fXOrder.ExchangeOrderId + string.Format(Class439.smethod_0(-435416625), 59000);
				string string_2 = string.Empty;
				HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
				method_12(string_, string.Empty, text, Class439.smethod_0(-435411631), out string_2, out httpStatusCode_);
				if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
				{
					continue;
				}
				if (imethod_24().IndexOf(fXOrder) < 0)
				{
					break;
				}
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				string text3 = jsonObject[Class439.smethod_0(-435412156)].ToString();
				double num = double.Parse(jsonObject[Class439.smethod_0(-435416623)].ToString());
				if (text3 == Class439.smethod_0(-435416665))
				{
					JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435416656)];
					if (jsonArray != null)
					{
						double num2 = 0.0;
						double num3 = 0.0;
						for (int j = 0; j < jsonArray.Count; j++)
						{
							double num4 = double.Parse(((JsonObject)jsonArray[j])[Class439.smethod_0(-435410972)].ToString());
							double num5 = double.Parse(((JsonObject)jsonArray[j])[Class439.smethod_0(-435416692)].ToString());
							double num6 = double.Parse(((JsonObject)jsonArray[j])[Class439.smethod_0(-435416678)].ToString());
							if (((JsonObject)jsonArray[j])[Class439.smethod_0(-435416725)].ToString() != Class439.smethod_0(-435416707))
							{
								num5 -= num6;
							}
							num2 += num4 * num5;
							num3 += num5;
						}
						fXOrder.FillPrice = ((num3 != 0.0) ? (num2 / num3) : 0.0);
					}
					else
					{
						fXOrder.FillPrice = double.Parse(jsonObject[Class439.smethod_0(-435415099)].ToString());
					}
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435416757), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_2));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_9(i);
					i = 0;
					continue;
				}
				if (num > fXOrder.FilledQty)
				{
					double num7 = 0.0;
					double num8 = num;
					JsonArray jsonArray2 = (JsonArray)jsonObject[Class439.smethod_0(-435416656)];
					if (jsonArray2 != null)
					{
						for (int k = 0; k < jsonArray2.Count; k++)
						{
							double num9 = double.Parse(((JsonObject)jsonArray2[k])[Class439.smethod_0(-435410972)].ToString());
							double num10 = double.Parse(((JsonObject)jsonArray2[k])[Class439.smethod_0(-435416692)].ToString());
							num7 += num9 * num10;
						}
						fXOrder.FillPrice = ((num8 != 0.0) ? (num7 / num8) : 0.0);
					}
					else
					{
						fXOrder.FillPrice = double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString());
					}
					double num11 = fXOrder.Volume - num;
					FXOrder fXOrder2 = new FXOrder(fXOrder);
					fXOrder2.Status = ordStatus.PARTIALY_FILLED;
					fXOrder2.Volume = num - fXOrder.FilledQty;
					fXOrder2.FillPrice = fXOrder.FillPrice;
					fXOrder.NumberOfFills++;
					fXOrder.FilledQty = num;
					imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), num11.ToString(Class439.smethod_0(-435411092))));
					gdelegate7_0?.Invoke(this, fXOrder2);
				}
				if (text3 == Class439.smethod_0(-435416895) || text3 == Class439.smethod_0(-435416880))
				{
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_9(i);
					i = 0;
				}
				if (text3 == Class439.smethod_0(-435416926))
				{
					imethod_43(string.Format(Class439.smethod_0(-435411355), fXOrder.ExchangeOrderId, string_2));
					fXOrder.Status = ordStatus.REJECTED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_9(i);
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
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string text2 = Class439.smethod_0(-435415056);
		string string_ = imethod_2() + text2;
		string text3 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435416937) : Class439.smethod_0(-435416935));
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		string text4 = Class439.smethod_0(-435415084);
		try
		{
			if (dictionary_1[fxorder_0.Symbol.ToUpper()] != null)
			{
				text4 = dictionary_1[fxorder_0.Symbol.ToUpper()];
			}
		}
		catch
		{
		}
		string text5 = Class439.smethod_0(-435409531);
		try
		{
			if (dictionary_0[fxorder_0.Symbol.ToUpper()] != null)
			{
				text5 = dictionary_0[fxorder_0.Symbol.ToUpper()];
			}
		}
		catch
		{
		}
		string text6 = Class439.smethod_0(-435416990);
		string text7 = fxorder_0.RequestedPrice.ToString(text5);
		string text8 = fxorder_0.Volume.ToString(text4);
		string text9 = Class439.smethod_0(-435410628);
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text6 = Class439.smethod_0(-435417012);
			text7 = fxorder_0.LimitPrice.ToString(text5);
			if (fxorder_0.TimeInForce == ordTimeInForce.FOK)
			{
				text9 = Class439.smethod_0(-435410784);
			}
			if (fxorder_0.TimeInForce == ordTimeInForce.IOC)
			{
				text9 = Class439.smethod_0(-435410754);
			}
		}
		text = Class439.smethod_0(-435416595) + fxorder_0.Symbol.ToUpper() + Class439.smethod_0(-435417000) + text3 + Class439.smethod_0(-435417003) + text6 + ((fxorder_0.Type == ordType.LIMIT) ? (Class439.smethod_0(-435417061) + text7) : string.Empty) + ((fxorder_0.Type == ordType.LIMIT) ? (Class439.smethod_0(-435417033) + text9) : string.Empty) + Class439.smethod_0(-435415132) + string.Format(Class439.smethod_0(-435416625), 59000);
		text = ((!bool_1) ? (text + (fxorder_0.Closing ? Class439.smethod_0(-435415181) : string.Empty) + Class439.smethod_0(-435417050) + text8) : ((!fxorder_0.Closing) ? (text + Class439.smethod_0(-435415161) + ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435415193) : Class439.smethod_0(-435415192)) + Class439.smethod_0(-435417050) + text8) : (text + Class439.smethod_0(-435415161) + ((fxorder_0.Side == ordSide.BUY) ? Class439.smethod_0(-435415193) : Class439.smethod_0(-435415192)) + Class439.smethod_0(-435417050) + text8)));
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_12(string_, text2, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435416074)].ToString();
				string text10 = jsonObject[Class439.smethod_0(-435412156)].ToString();
				if (!(text10 == Class439.smethod_0(-435416895)) && !(text10 == Class439.smethod_0(-435416880)))
				{
					double num = ((jsonObject[Class439.smethod_0(-435415099)] != null) ? double.Parse(jsonObject[Class439.smethod_0(-435415099)].ToString()) : 0.0);
					if (num == 0.0)
					{
						double num2 = double.Parse(jsonObject[Class439.smethod_0(-435415296)].ToString());
						double num3 = double.Parse(jsonObject[Class439.smethod_0(-435415277)].ToString());
						num = num2 / num3;
					}
					if (text10 == Class439.smethod_0(-435416665) && num != 0.0)
					{
						fxorder_0.FillPrice = num;
						fxorder_0.Status = ordStatus.FILLED;
						imethod_43(string.Format(Class439.smethod_0(-435409491), fxorder_0.ExchangeOrderId, fxorder_0.FillPrice.ToString(Class439.smethod_0(-435411075))));
						gdelegate7_0?.Invoke(this, fxorder_0);
					}
					else
					{
						imethod_43(string.Format(Class439.smethod_0(-435409603), fxorder_0.ExchangeOrderId));
						fxorder_0.Status = ordStatus.OPENED;
						gdelegate7_0?.Invoke(this, fxorder_0);
						imethod_24().Add(new FXOrder(fxorder_0));
					}
					return true;
				}
				imethod_43(string.Format(Class439.smethod_0(-435415206), fxorder_0.ExchangeOrderId, string_2));
				fxorder_0.Status = ordStatus.CANCELED;
				gdelegate7_0?.Invoke(this, fxorder_0);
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
		string text2 = Class439.smethod_0(-435415056);
		string string_ = imethod_2() + text2;
		text = Class439.smethod_0(-435416595) + fxorder_0.Symbol.ToUpper() + Class439.smethod_0(-435416577) + fxorder_0.ExchangeOrderId + string.Format(Class439.smethod_0(-435416625), 59000);
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_12(string_, string.Empty, text, Class439.smethod_0(-435410143), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(string.Format(Class439.smethod_0(-435409665), fxorder_0.ExchangeOrderId, string_2));
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_2));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_2)
	{
		string string_ = imethod_2() + Class439.smethod_0(-435415316);
		method_12(string_, string.Empty, null, Class439.smethod_0(-435411631), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_2);
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				for (int i = 0; i < jsonArray.Length; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[i];
					if (jsonObject[Class439.smethod_0(-435415721)].ToString() == item.ToUpper())
					{
						dictionary_2.Add(item, jsonObject[Class439.smethod_0(-435415773)].ToString());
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
					dictionary_2.Add(jsonObject2[Class439.smethod_0(-435415721)].ToString(), jsonObject2[Class439.smethod_0(-435410300)].ToString());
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

	public string imethod_41(string string_6)
	{
		string text = null;
		string text2 = Class439.smethod_0(-435416158);
		string string_7 = imethod_2() + text2;
		text = Class439.smethod_0(-435416191) + string_6 + Class439.smethod_0(-435416174);
		method_12(string_7, string.Empty, text, Class439.smethod_0(-435411631), out var string_8, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_8 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_8);
			if (bool.Parse(jsonObject[Class439.smethod_0(-435416198)].ToString()))
			{
				return jsonObject[Class439.smethod_0(-435416204)].ToString();
			}
		}
		else
		{
			imethod_43(Class439.smethod_0(-435409775) + string_6 + Class439.smethod_0(-435409855) + string_8);
		}
		return string.Empty;
	}

	public string imethod_42(string string_6, double double_0, string string_7)
	{
		string text = null;
		string text2 = Class439.smethod_0(-435416250);
		string string_8 = imethod_2() + text2;
		text = Class439.smethod_0(-435416191) + string_6 + Class439.smethod_0(-435409871) + string_7 + Class439.smethod_0(-435409882) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435416285);
		method_12(string_8, string.Empty, text, Class439.smethod_0(-435412042), out var string_9, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_9 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_9);
			if (bool.Parse(jsonObject[Class439.smethod_0(-435416198)].ToString()))
			{
				string text3 = jsonObject[Class439.smethod_0(-435409928)].ToString();
				imethod_43(Class439.smethod_0(-435416292) + text3);
				return text3;
			}
			imethod_43(Class439.smethod_0(-435408925) + string_6 + Class439.smethod_0(-435409855) + jsonObject[Class439.smethod_0(-435416370)].ToString());
		}
		else
		{
			imethod_43(Class439.smethod_0(-435408925) + string_6 + Class439.smethod_0(-435409855) + string_9);
		}
		return string.Empty;
	}

	public bool imethod_40()
	{
		method_6();
		return true;
	}
}
