using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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

internal sealed class Class136 : GInterface2
{
	private sealed class Class137
	{
		public IDictionary<string, string> idictionary_0;

		internal string method_0(string string_0)
		{
			return string.Format(Class439.smethod_0(-435395322), HttpUtility.UrlEncode(string_0), HttpUtility.UrlEncode(idictionary_0[string_0]));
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
		return Class439.smethod_0(-435395312);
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

	~Class136()
	{
		vmethod_0(bool_1: false);
	}

	[SpecialName]
	public string imethod_12()
	{
		ulong_0 = (ulong)(DateTime.Now - dateTime_0).TotalMilliseconds;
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
		string empty = string.Empty;
		string empty2 = string.Empty;
		string text = null;
		string text2 = Class439.smethod_0(-435411631);
		if (imethod_20().Count == 0)
		{
			return;
		}
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		empty2 = imethod_2() + Class439.smethod_0(-435395341);
		for (int i = 0; i < imethod_20().Count; i++)
		{
			empty2 = empty2 + imethod_20()[i].Name + Class439.smethod_0(-435414108);
		}
		empty2 += string.Format(Class439.smethod_0(-435415379), imethod_10());
		empty = string.Empty;
		text2 = Class439.smethod_0(-435411631);
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(empty2, empty, text, text2, string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
				for (int j = 0; j < imethod_20().Count; j++)
				{
					GClass47 gClass = imethod_20()[j];
					if (jsonObject[gClass.Name] != null)
					{
						JsonObject jsonObject2 = (JsonObject)jsonObject[gClass.Name];
						JsonArray jsonArray = (JsonArray)jsonObject2[Class439.smethod_0(-435395365)];
						JsonArray jsonArray2 = (JsonArray)jsonObject2[Class439.smethod_0(-435395375)];
						gClass.gclass21_0.list_0.Clear();
						gClass.gclass21_0.list_1.Clear();
						for (int k = 0; k < jsonArray2.Length; k++)
						{
							JsonArray jsonArray3 = (JsonArray)jsonArray2[k];
							GClass41 item = new GClass41(double.Parse(jsonArray3[0].ToString()), double.Parse(jsonArray3[1].ToString()), string.Empty);
							gClass.gclass21_0.list_0.Add(item);
						}
						for (int l = 0; l < jsonArray.Length; l++)
						{
							JsonArray jsonArray4 = (JsonArray)jsonArray[l];
							GClass41 item2 = new GClass41(double.Parse(jsonArray4[0].ToString()), double.Parse(jsonArray4[1].ToString()), string.Empty);
							gClass.gclass21_0.list_1.Add(item2);
						}
						double num = double.Parse(jsonObject2[Class439.smethod_0(-435395409)].ToString());
						double num2 = double.Parse(jsonObject2[Class439.smethod_0(-435395399)].ToString());
						double num3 = double.Parse(jsonObject2[Class439.smethod_0(-435395445)].ToString());
						double num4 = double.Parse(jsonObject2[Class439.smethod_0(-435395426)].ToString());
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

	private string method_4(IDictionary<string, string> idictionary_0)
	{
		Class137 @class = new Class137();
		@class.idictionary_0 = idictionary_0;
		string[] value = @class.idictionary_0.Keys.Select(@class.method_0).ToArray();
		return string.Join(Class439.smethod_0(-435406000), value);
	}

	public static string smethod_0(string string_4, string string_5)
	{
		HMACSHA512 hMACSHA = new HMACSHA512(Encoding.UTF8.GetBytes(string_4));
		try
		{
			return smethod_1(hMACSHA.ComputeHash(Encoding.UTF8.GetBytes(string_5)));
		}
		finally
		{
			((IDisposable)hMACSHA).Dispose();
		}
	}

	public static string smethod_1(byte[] byte_0)
	{
		string text = string.Empty;
		for (int i = 0; i < byte_0.Length; i++)
		{
			text += byte_0[i].ToString(Class439.smethod_0(-435420862));
		}
		return text.ToLowerInvariant();
	}

	public void method_5(string string_4, string string_5, string string_6, string string_7, out string string_8, out HttpStatusCode httpStatusCode_0)
	{
		httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
		try
		{
			WebClient webClient = new WebClient();
			try
			{
				string text = string.Format(Class439.smethod_0(-435395475), imethod_12());
				if (string_6 != null)
				{
					text = text + Class439.smethod_0(-435406000) + string_6;
				}
				string value = smethod_0(imethod_6(), text);
				webClient.Headers.Add(Class439.smethod_0(-435395459), value);
				webClient.Headers.Add(Class439.smethod_0(-435395512), imethod_4());
				string[] array = text.Split('&');
				NameValueCollection nameValueCollection = new NameValueCollection();
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					nameValueCollection.Add(text2.Split('=')[0], text2.Split('=')[1]);
				}
				try
				{
					byte[] bytes = webClient.UploadValues(string_4, string_7, nameValueCollection);
					string_8 = Encoding.UTF8.GetString(bytes);
					httpStatusCode_0 = HttpStatusCode.OK;
				}
				catch (Exception ex)
				{
					httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
					string_8 = ex.Message;
				}
			}
			finally
			{
				((IDisposable)webClient).Dispose();
			}
		}
		catch (Exception ex2)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = ex2.Message;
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
			string string_ = string.Empty;
			HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
			string string_2 = imethod_2() + Class439.smethod_0(-435395514);
			text = Class439.smethod_0(-435395550);
			method_5(string_2, string.Empty, text, Class439.smethod_0(-435412042), out string_, out httpStatusCode_);
			if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713) && string_ != Class439.smethod_0(-435395573))
			{
				JsonArray jsonArray = (JsonArray)JsonConvert.Import(string_);
				for (int i = 0; i < jsonArray.Length; i++)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[i];
					for (int j = 0; j < imethod_24().Count; j++)
					{
						FXOrder fXOrder = imethod_24()[j];
						if (jsonObject[Class439.smethod_0(-435414760)].ToString() == fXOrder.ExchangeOrderId)
						{
							imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_));
							fXOrder.Status = ordStatus.CANCELED;
							gdelegate7_0?.Invoke(this, fXOrder);
							method_3(j);
							break;
						}
					}
				}
			}
			string_ = string.Empty;
			httpStatusCode_ = HttpStatusCode.NotFound;
			string_2 = imethod_2() + Class439.smethod_0(-435395584);
			text = Class439.smethod_0(-435395550);
			method_5(string_2, string.Empty, text, Class439.smethod_0(-435412042), out string_, out httpStatusCode_);
			if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
			{
				return;
			}
			int num = 0;
			FXOrder fXOrder2;
			double num2;
			double num3;
			while (true)
			{
				if (num >= imethod_24().Count)
				{
					return;
				}
				fXOrder2 = imethod_24()[num];
				bool flag = false;
				if (string_ != Class439.smethod_0(-435395573))
				{
					JsonObject jsonObject2 = (JsonObject)JsonConvert.Import(string_);
					List<string> list = new List<string>();
					jsonObject2.ListNames(list);
					for (int k = 0; k < list.Count; k++)
					{
						JsonArray jsonArray2 = (JsonArray)jsonObject2[list[k].ToString()];
						for (int l = 0; l < jsonArray2.Length; l++)
						{
							if (((JsonObject)jsonArray2[l])[Class439.smethod_0(-435414760)].ToString() == fXOrder2.ExchangeOrderId)
							{
								flag = true;
								break;
							}
						}
					}
				}
				if (!flag)
				{
					string_ = string.Empty;
					httpStatusCode_ = HttpStatusCode.NotFound;
					string_2 = imethod_2() + Class439.smethod_0(-435394581);
					text = Class439.smethod_0(-435388851) + fXOrder2.ExchangeOrderId;
					method_5(string_2, string.Empty, text, Class439.smethod_0(-435412042), out string_, out httpStatusCode_);
					num2 = 0.0;
					num3 = 0.0;
					if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
					{
						JsonObject jsonObject3 = (JsonObject)JsonConvert.Import(string_);
						if (jsonObject3[Class439.smethod_0(-435413282)] != null && !bool.Parse(jsonObject3[Class439.smethod_0(-435413282)].ToString()))
						{
							imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder2.ExchangeOrderId, string_));
							fXOrder2.Status = ordStatus.CANCELED;
							gdelegate7_0?.Invoke(this, fXOrder2);
							method_3(num);
							num = 0;
						}
						else
						{
							JsonArray jsonArray3 = (JsonArray)jsonObject3[Class439.smethod_0(-435409456)];
							for (int m = 0; m < jsonArray3.Length; m++)
							{
								num2 += double.Parse(((JsonObject)jsonArray3[m])[Class439.smethod_0(-435418556)].ToString());
								num3 += double.Parse(((JsonObject)jsonArray3[m])[Class439.smethod_0(-435418556)].ToString()) * double.Parse(((JsonObject)jsonArray3[m])[Class439.smethod_0(-435410972)].ToString());
							}
							if (num2 < fXOrder2.Volume && !(num2 <= fXOrder2.FilledQty))
							{
								FXOrder fXOrder3 = new FXOrder(fXOrder2);
								fXOrder3.Status = ordStatus.PARTIALY_FILLED;
								fXOrder3.Volume = num2 - fXOrder2.FilledQty;
								fXOrder3.FillPrice = num3 / num2;
								fXOrder2.FilledQty = num2;
								fXOrder2.FillPrice = num3 / num2;
								imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder3.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder2.Volume.ToString(Class439.smethod_0(-435411092)), fXOrder2.ExchangeOrderId, fXOrder3.FillPrice.ToString(Class439.smethod_0(-435411075)), (fXOrder2.Volume - num2).ToString(Class439.smethod_0(-435411092)), string_));
								gdelegate7_0?.Invoke(this, fXOrder3);
								imethod_43(string.Format(Class439.smethod_0(-435395832), fXOrder2.ExchangeOrderId));
								fXOrder2.Status = ordStatus.CANCELED;
								gdelegate7_0?.Invoke(this, fXOrder2);
								method_3(num);
								return;
							}
							if (num2 == fXOrder2.Volume)
							{
								break;
							}
						}
					}
				}
				num++;
			}
			fXOrder2.FillPrice = num3 / num2;
			fXOrder2.Status = ordStatus.FILLED;
			imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder2.ExchangeOrderId, fXOrder2.FillPrice.ToString(Class439.smethod_0(-435411075)), string_));
			gdelegate7_0?.Invoke(this, fXOrder2);
			method_3(num);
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
		string text = null;
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		string text2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
		string string_ = imethod_2() + Class439.smethod_0(-435394562);
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		string text3 = fxorder_0.RequestedPrice.ToString(Class439.smethod_0(-435411092));
		string text4 = fxorder_0.Volume.ToString(Class439.smethod_0(-435417687));
		if (fxorder_0.Type == ordType.MARKET)
		{
			text2 = ((fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435394606) : Class439.smethod_0(-435394611));
			text3 = Class439.smethod_0(-435408758);
		}
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text3 = fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435409531));
		}
		text = Class439.smethod_0(-435394656) + fxorder_0.Symbol + Class439.smethod_0(-435417050) + text4 + Class439.smethod_0(-435417061) + text3 + Class439.smethod_0(-435417003) + text2;
		imethod_43(Class439.smethod_0(-435410888) + text);
		method_5(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			imethod_43(Class439.smethod_0(-435409596) + string_2);
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
				if (bool.Parse(jsonObject[Class439.smethod_0(-435413282)].ToString()))
				{
					fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435414760)].ToString();
					imethod_24().Add(new FXOrder(fxorder_0));
					imethod_43(string.Format(Class439.smethod_0(-435409935), fxorder_0.ExchangeOrderId, string_2));
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					return true;
				}
				fxorder_0.Comment = jsonObject[Class439.smethod_0(-435409468)].ToString();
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
		string text = null;
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string string_ = imethod_2() + Class439.smethod_0(-435394628);
		text = Class439.smethod_0(-435388851) + fxorder_0.ExchangeOrderId;
		method_5(string_, string.Empty, text, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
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
		string string_ = imethod_2() + Class439.smethod_0(-435394685);
		method_5(string_, string.Empty, null, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_2 != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)((JsonObject)JsonConvert.Import(string_2))[Class439.smethod_0(-435415740)];
		if (jsonObject == null)
		{
			return;
		}
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				if (jsonObject[item.ToUpper()] != null)
				{
					dictionary_0.Add(item, jsonObject[item.ToUpper()].ToString());
				}
			}
			return;
		}
		try
		{
			List<string> list = new List<string>();
			jsonObject.ListNames(list);
			for (int i = 0; i < list.Count; i++)
			{
				double num = double.Parse(jsonObject[list[i]].ToString());
				if (num > 0.0)
				{
					dictionary_0.Add(list[i], num.ToString());
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		return false;
	}

	public string imethod_41(string string_4)
	{
		string string_5 = imethod_2() + Class439.smethod_0(-435420401);
		method_5(string_5, string.Empty, null, Class439.smethod_0(-435412042), out var string_6, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_6);
				List<string> list = new List<string>();
				jsonObject.ListNames(list);
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].ToString() == string_4)
					{
						return jsonObject[list[i].ToString()].ToString();
					}
				}
			}
			catch (Exception)
			{
			}
		}
		else
		{
			imethod_43(Class439.smethod_0(-435420399) + string_4 + Class439.smethod_0(-435409855) + string_6);
		}
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		string string_6 = Class439.smethod_0(-435420480) + string_4 + Class439.smethod_0(-435409882) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435409871) + string_5;
		string string_7 = imethod_2() + Class439.smethod_0(-435420464);
		method_5(string_7, string.Empty, string_6, Class439.smethod_0(-435412042), out var string_8, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_8 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_8);
			if (bool.Parse(jsonObject[Class439.smethod_0(-435413282)].ToString()))
			{
				string text = jsonObject[Class439.smethod_0(-435420507)].ToString();
				imethod_43(Class439.smethod_0(-435416292) + text);
				return text;
			}
			imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + jsonObject[Class439.smethod_0(-435409468)].ToString());
		}
		else
		{
			imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_8);
		}
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}
}
