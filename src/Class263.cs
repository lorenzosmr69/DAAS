using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;

internal sealed class Class263 : GInterface2
{
	private sealed class Class264
	{
		public Dictionary<string, string> dictionary_0;

		internal string method_0(string string_0)
		{
			return dictionary_0[string_0];
		}
	}

	[Serializable]
	private sealed class Class265
	{
		public static readonly Class265 class265_0 = new Class265();

		public static Func<string, string> func_0;

		public static Func<string, string> func_1;

		internal string method_0(string string_0)
		{
			return string_0;
		}

		internal string method_1(string string_0)
		{
			return string_0;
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

	// Server: from the trade session's Passphrase field, which Bybit does not use (BybitServers.cs).
	// Empty = Bybit live, "hyro" = HyroTrader simulator, "demo", "testnet", or a full https:// address.
	public string imethod_2()
	{
		return BybitServers.Rest(imethod_8());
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

	~Class263()
	{
		vmethod_0(bool_1: false);
	}

	// Request timestamp: PC clock corrected by the server clock measured at connect (BybitSyncClock); Bybit refuses
	// a request more than 1 s ahead of its clock or older than the 5 s receive window.
	public string imethod_12()
	{
		ulong_0 = (ulong)((DateTime.UtcNow - dateTime_0).TotalMilliseconds + (double)Interlocked.Read(ref bybitClockOffsetMs));
		return ulong_0.ToString(CultureInfo.InvariantCulture);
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

	public void method_4(GClass47 gclass47_0)
	{
		string empty = string.Empty;
		string text = Class439.smethod_0(-435411631);
		string text2 = imethod_2() + string.Format(Class439.smethod_0(-435391104), gclass47_0.Name, 10);
		empty = string.Empty;
		text = Class439.smethod_0(-435411631);
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(text2, empty, null, text, Class439.smethod_0(-435411665), Class439.smethod_0(-435411658), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonObject obj = (JsonObject)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435413282)];
				JsonArray jsonArray = (JsonArray)obj[Class439.smethod_0(-435392347)];
				JsonArray obj2 = (JsonArray)obj[Class439.smethod_0(-435392323)];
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
		string empty = string.Empty;
		string text = Class439.smethod_0(-435411631);
		string text2 = imethod_2() + string.Format(Class439.smethod_0(-435391168));
		empty = string.Empty;
		text = Class439.smethod_0(-435411631);
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		GClass43.smethod_15(text2, empty, null, text, Class439.smethod_0(-435411665), Class439.smethod_0(-435411658), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				JsonArray jsonArray = (JsonArray)((JsonObject)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435413282)])[Class439.smethod_0(-435392404)];
				for (int i = 0; i < imethod_20().Count; i++)
				{
					GClass47 gClass = imethod_20()[i];
					for (int j = 0; j < jsonArray.Length; j++)
					{
						JsonObject jsonObject = (JsonObject)jsonArray[j];
						if (jsonObject[Class439.smethod_0(-435409031)].ToString() == gClass.Name)
						{
							double num = double.Parse(jsonObject[Class439.smethod_0(-435392389)].ToString());
							double num2 = double.Parse(jsonObject[Class439.smethod_0(-435392437)].ToString());
							double num3 = double.Parse(jsonObject[Class439.smethod_0(-435392421)].ToString());
							double num4 = double.Parse(jsonObject[Class439.smethod_0(-435392470)].ToString());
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

	private Dictionary<string, string> method_5(Dictionary<string, string> dictionary_0)
	{
		Class264 @class = new Class264();
		@class.dictionary_0 = dictionary_0;
		return @class.dictionary_0.Keys.OrderBy(Class265.class265_0.method_0).ToDictionary(Class265.class265_0.method_1, @class.method_0);
	}

	private string method_6(Dictionary<string, string> dictionary_0)
	{
		if (dictionary_0 == null)
		{
			return string.Empty;
		}
		dictionary_0 = method_5(dictionary_0);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> item in dictionary_0)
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

	private string method_7(Dictionary<string, string> dictionary_0)
	{
		if (dictionary_0 == null)
		{
			return string.Empty;
		}
		dictionary_0 = method_5(dictionary_0);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('{');
		for (int i = 0; i < dictionary_0.Count; i++)
		{
			string format = ((i != dictionary_0.Count - 1) ? Class439.smethod_0(-435392459) : Class439.smethod_0(-435392475));
			stringBuilder.Append(string.Format(format, dictionary_0.ElementAt(i).Key, dictionary_0.ElementAt(i).Value));
		}
		stringBuilder.Append('}');
		try
		{
			return stringBuilder.ToString();
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public void method_8(string string_4, string string_5, Dictionary<string, string> dictionary_0, string string_6, out string string_7, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		string_7 = string.Empty;
		string text = string.Empty;
		string empty = string.Empty;
		try
		{
			string text2 = imethod_12();
			if (string_6 == Class439.smethod_0(-435411631))
			{
				text = method_6(dictionary_0);
				text = text.Replace(Class439.smethod_0(-435392486), string.Empty);
				string_4 = string_4 + Class439.smethod_0(-435409364) + text;
			}
			else if (string_6 == Class439.smethod_0(-435412042))
			{
				text = method_7(dictionary_0);
			}
			empty = text2 + imethod_4() + Class439.smethod_0(-435392496) + text;
			string value = GClass43.smethod_13(GClass43.smethod_5(Encoding.UTF8.GetBytes(empty), Encoding.UTF8.GetBytes(imethod_6())));
			httpWebRequest = (HttpWebRequest)WebRequest.Create(string_4);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.Method = string_6;
			httpWebRequest.Proxy = null;
			if (string_6 == Class439.smethod_0(-435411631))
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			}
			else
			{
				httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			}
			httpWebRequest.Headers.Add(Class439.smethod_0(-435391505), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435391504), text2);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435391525), value);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435391575), Class439.smethod_0(-435392496));
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_7 = Class439.smethod_0(-435412083);
		}
		if (string_6 == Class439.smethod_0(-435412042))
		{
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			httpWebRequest.ContentLength = bytes.Length;
			using Stream stream = httpWebRequest.GetRequestStream();
			stream.Write(bytes, 0, bytes.Length);
		}
		try
		{
			HttpWebResponse obj = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = obj.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream);
			string_7 = streamReader.ReadToEnd();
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
				string_7 = text3;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_7 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_7 = ex3.Message;
		}
	}

	// Order status, polled every RefreshInterval ms of the trade session. Recent closed orders first (/v5/order/realtime
	// openOnly=1), then the order history; an order found in neither is still working.
	public void imethod_37()
	{
		string string_ = string.Empty;
		try
		{
			if (imethod_24().Count < 1)
			{
				return;
			}
			for (int i = 0; i < imethod_24().Count; i++)
			{
				FXOrder fXOrder = imethod_24()[i];
				JsonObject jsonObject2 = BybitFindOrder(fXOrder, out string_);
				if (jsonObject2 == null || imethod_24().IndexOf(fXOrder) < 0)
				{
					continue;
				}
				string text3 = BybitS(jsonObject2["orderStatus"]);
				if (text3 == "New" || text3 == "PartiallyFilled" || text3 == "Untriggered" || text3 == "Created" || text3 == "Triggered" || text3.Length == 0)
				{
					continue;
				}
				double result = BybitD(jsonObject2["cumExecQty"]);
				double result2 = BybitD(jsonObject2["avgPrice"]);
				if (text3 == "Filled")
				{
					fXOrder.FillPrice = result2;
					double result3 = BybitD(jsonObject2["qty"]);
					fXOrder.Volume = ((result > 0.0) ? result : result3);
					fXOrder.FilledQty = fXOrder.Volume;
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format("Order {0} was filled at price {1}, server response:{2}", fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString("0.#########", CultureInfo.InvariantCulture), string_));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = -1;
					continue;
				}
				if (text3 == "Cancelled" || text3 == "PartiallyFilledCanceled" || text3 == "Rejected" || text3 == "Deactivated")
				{
					if (result > fXOrder.FilledQty)
					{
						FXOrder fXOrder2 = new FXOrder(fXOrder);
						fXOrder2.Status = ordStatus.PARTIALY_FILLED;
						fXOrder2.Volume = result - fXOrder.FilledQty;
						fXOrder2.FillPrice = result2;
						fXOrder.FilledQty = result;
						imethod_43(string.Format("Partial fill: {0} of {1} of order {2} was filled at {3} ({4} remains),Server response :{5}", fXOrder2.Volume.ToString("0.########", CultureInfo.InvariantCulture), fXOrder.Volume.ToString("0.########", CultureInfo.InvariantCulture), fXOrder.ExchangeOrderId, fXOrder2.FillPrice.ToString("0.########", CultureInfo.InvariantCulture), (fXOrder.Volume - fXOrder.FilledQty).ToString("0.########", CultureInfo.InvariantCulture), string_));
						gdelegate7_0?.Invoke(this, fXOrder2);
					}
					if (result > 0.0)
					{
						// The filled part is what the strategy opens (as on cTrader FIX): it needs the fill price.
						fXOrder.FillPrice = result2;
					}
					string reason = BybitS(jsonObject2["rejectReason"]);
					if (result <= 0.0 && text3 != "Rejected" && (fXOrder.TimeInForce == ordTimeInForce.IOC || fXOrder.TimeInForce == ordTimeInForce.FOK))
					{
						// An IOC/FOK limit that found no price inside its limit: not an error (does not count towards MaxErrors).
						fXOrder.Comment = "failed to fill any volume within the limit price (Bybit: " + reason + ")";
					}
					else if (reason.Length > 0 && reason != "EC_NoError")
					{
						fXOrder.Comment = "Bybit: " + reason;
					}
					fXOrder.Status = ((text3 == "Rejected" && result <= 0.0) ? ordStatus.REJECTED : ordStatus.CANCELED);
					imethod_43(string.Format("Order {0} was {1} ({2} filled), server response:{3}", fXOrder.ExchangeOrderId, text3, result.ToString("0.########", CultureInfo.InvariantCulture), string_));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = -1;
				}
			}
		}
		catch (Exception ex)
		{
			imethod_43("Exception " + ex.Message + " on check order status, server response : " + string_);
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
		imethod_43("Sending order " + fxorder_0.ToString());
		string text = "/v5/order/create";
		string text2 = ((fxorder_0.Side == ordSide.SELL) ? "Sell" : "Buy");
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		string text3 = "Market";
		string text5 = "GTC";
		if (fxorder_0.Type == ordType.LIMIT)
		{
			text3 = "Limit";
			text5 = fxorder_0.TimeInForce.ToString();
			if (text5 != "IOC" && text5 != "FOK" && text5 != "GTC")
			{
				text5 = "GTC";
			}
		}
		// The position index depends on the account's position mode: 0 in one-way mode (Bybit's default), 1 = long side /
		// 2 = short side in hedge mode. While the mode is unknown the order goes out for one-way mode; when Bybit answers
		// that the index does not match the mode, the mode is switched and the order sent once more (a refused order was
		// not placed, so this cannot open twice).
		bool retried = false;
		while (true)
		{
			int positionIdx = 0;
			if (bybitPositionMode == 3)
			{
				positionIdx = (fxorder_0.Closing ? ((fxorder_0.Side == ordSide.SELL) ? 1 : 2) : ((fxorder_0.Side == ordSide.SELL) ? 2 : 1));
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("category", "\"linear\"");
			dictionary.Add("side", "\"" + text2 + "\"");
			dictionary.Add("symbol", "\"" + fxorder_0.Symbol + "\"");
			dictionary.Add("orderType", "\"" + text3 + "\"");
			dictionary.Add("qty", "\"" + BybitNum(fxorder_0.Volume) + "\"");
			dictionary.Add("timeInForce", "\"" + text5 + "\"");
			dictionary.Add("reduceOnly", fxorder_0.Closing ? "true" : "false");
			dictionary.Add("positionIdx", positionIdx.ToString(CultureInfo.InvariantCulture));
			dictionary.Add("closeOnTrigger", "false");
			// Client order id: the HyroTrader simulator refuses orders without one (Bybit itself accepts them). Letters,
			// digits, - and _, at most 36 characters, unique per request (a fresh one for the hedge-mode retry).
			dictionary.Add("orderLinkId", "\"" + BybitLinkId(fxorder_0.ClientOrderId) + "\"");
			if (fxorder_0.Type == ordType.LIMIT)
			{
				dictionary.Add("price", "\"" + BybitNum(fxorder_0.LimitPrice) + "\"");
			}
			imethod_43("Order request parameters: " + string.Join(Environment.NewLine, dictionary));
			method_8(imethod_2() + text, text, dictionary, "POST", out var string_2, out var httpStatusCode_);
			JsonObject jsonObject = BybitParse(string_2);
			string retCode = BybitS(jsonObject?["retCode"]);
			string retMsg = BybitS(jsonObject?["retMsg"]);
			if (httpStatusCode_ == HttpStatusCode.OK && retCode == "0")
			{
				imethod_43("Order request response: " + string_2);
				try
				{
					JsonObject jsonObject2 = (JsonObject)jsonObject["result"];
					fxorder_0.ExchangeOrderId = jsonObject2["orderId"].ToString();
					imethod_43(string.Format("Order {0} was accepted", fxorder_0.ExchangeOrderId));
					if (bybitPositionMode < 0)
					{
						bybitPositionMode = ((positionIdx == 0) ? 0 : 3);
					}
					fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_24().Add(new FXOrder(fxorder_0));
					return true;
				}
				catch (Exception ex)
				{
					imethod_43("Exception on order execution result parsing: " + ex.Message + ", server response: " + string_2);
					fxorder_0.Status = ordStatus.REJECTED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					return false;
				}
			}
			if (!retried && retMsg.IndexOf("position idx", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				retried = true;
				bybitPositionMode = ((positionIdx == 0) ? 3 : 0);
				imethod_43("Bybit: " + retMsg + ". The account is in " + ((bybitPositionMode == 3) ? "hedge" : "one-way") + " mode: sending the order again for that mode");
				continue;
			}
			fxorder_0.Comment = ((retMsg.Length > 0) ? retMsg : string_2);
			fxorder_0.Status = ordStatus.REJECTED;
			gdelegate7_0?.Invoke(this, fxorder_0);
			imethod_43(string.Format("Order sending error {0} (retCode {1}), server response: {2}", httpStatusCode_.ToString(), retCode, string_2));
			return false;
		}
	}

	public bool imethod_34(FXOrder fxorder_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		string text = Class439.smethod_0(-435391007);
		string string_ = imethod_2() + text;
		dictionary.Add(Class439.smethod_0(-435391562), Class439.smethod_0(-435391032));
		dictionary.Add(Class439.smethod_0(-435409031), Class439.smethod_0(-435414084) + fxorder_0.Symbol + Class439.smethod_0(-435414084));
		dictionary.Add(Class439.smethod_0(-435416074), Class439.smethod_0(-435414084) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435414084));
		method_8(string_, text, dictionary, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			JsonObject obj = (JsonObject)JsonConvert.Import(string_2);
			string text2 = obj[Class439.smethod_0(-435391670)].ToString();
			obj[Class439.smethod_0(-435391676)].ToString();
			if (text2 == Class439.smethod_0(-435408758))
			{
				imethod_43(string.Format(Class439.smethod_0(-435409665), fxorder_0.ExchangeOrderId, string_2));
				return true;
			}
			imethod_43(string.Format(Class439.smethod_0(-435413626), fxorder_0.ExchangeOrderId, string_2));
			return false;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_2));
		return false;
	}

	// Balances per coin (unified account; the old /v2 wallet endpoint no longer exists).
	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		JsonObject account = BybitWallet(out string string_2);
		if (account == null)
		{
			return;
		}
		try
		{
			JsonArray coins = account["coin"] as JsonArray;
			if (coins == null)
			{
				return;
			}
			for (int i = 0; i < coins.Length; i++)
			{
				JsonObject coin = coins[i] as JsonObject;
				if (coin == null)
				{
					continue;
				}
				string name = BybitS(coin["coin"]);
				double num = BybitD(coin["walletBalance"]);
				if (name.Length > 0 && num > 0.0 && !dictionary_0.ContainsKey(name))
				{
					dictionary_0.Add(name, num.ToString(CultureInfo.InvariantCulture));
				}
			}
		}
		catch (Exception ex)
		{
			imethod_43("Balance parsing error: " + ex.Message + ", server response: " + string_2);
		}
	}

	// Open positions (USDT perpetuals); the old code asked a BitMEX endpoint.
	public bool imethod_39(List<GClass74> list_2, List<string> list_3)
	{
		JsonArray list = BybitPositions(out string string_2);
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Length; i++)
		{
			JsonObject jsonObject = list[i] as JsonObject;
			if (jsonObject == null)
			{
				continue;
			}
			double size = BybitD(jsonObject["size"]);
			if (Math.Abs(size) <= 1E-12)
			{
				continue;
			}
			GClass74 gClass = new GClass74();
			gClass.method_3(BybitS(jsonObject["symbol"]).ToUpperInvariant());
			gClass.method_5((BybitS(jsonObject["side"]) == "Sell") ? (0.0 - size) : size);
			gClass.method_25(BybitD(jsonObject["unrealisedPnl"]));
			list_2.Add(gClass);
		}
		return true;
	}

	public string imethod_41(string string_4)
	{
		if (string_4.ToUpper().Contains(Class439.smethod_0(-435416707)))
		{
			string_4 = Class439.smethod_0(-435419150);
		}
		if (string_4 != Class439.smethod_0(-435419150))
		{
			imethod_43(Class439.smethod_0(-435419192) + string_4);
			return string.Empty;
		}
		string string_5 = imethod_2() + Class439.smethod_0(-435419180);
		method_8(string_5, Class439.smethod_0(-435419180), null, Class439.smethod_0(-435411631), out var string_6, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
		{
			return string_6;
		}
		imethod_43(Class439.smethod_0(-435420399) + string_4 + Class439.smethod_0(-435409855) + string_6);
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		if (string_4 != Class439.smethod_0(-435419150))
		{
			imethod_43(Class439.smethod_0(-435413460) + string_4);
			return string.Empty;
		}
		string string_6 = imethod_2() + Class439.smethod_0(-435419257);
		string.Format(Class439.smethod_0(-435419272), Class439.smethod_0(-435419150), double_0.ToString(Class439.smethod_0(-435410649)), string_5);
		method_8(string_6, Class439.smethod_0(-435419257), null, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			string text = ((JsonObject)JsonConvert.Import(string_7))[Class439.smethod_0(-435419346)].ToString();
			imethod_43(Class439.smethod_0(-435416292) + text);
			return text;
		}
		imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_7);
		return string.Empty;
	}

	// Called once when the trade session connects: server clock, keys, position mode. Refused keys keep the session
	// disconnected (with the reason in its log); any other problem is logged and the session goes on.
	public bool imethod_40()
	{
		string server = imethod_2();
		imethod_43("Server: " + server + (BybitServers.Rest(string.Empty) == server ? " (Bybit live; put hyro, demo, testnet or an https:// address in Passphrase for another server)" : string.Empty));
		BybitSyncClock(server);
		JsonObject account = BybitWallet(out string string_2);
		if (account == null)
		{
			JsonObject reply = BybitParse(string_2);
			string retCode = BybitS(reply?["retCode"]);
			imethod_43("Login check failed: " + (string.IsNullOrEmpty(string_2) ? "no answer" : string_2));
			if (retCode == "10003" || retCode == "10004" || retCode == "10005" || retCode == "10007" || retCode == "10010" || retCode == "33004")
			{
				imethod_43("The API key or secret was refused (retCode " + retCode + "): check them in the session window. Trade session stays disconnected.");
				return false;
			}
			return true;
		}
		imethod_43("Logged in. Wallet balance " + BybitS(account["totalWalletBalance"]) + ", equity " + BybitS(account["totalEquity"]) + " (" + BybitS(account["accountType"]) + ")");
		BybitDetectPositionMode();
		return true;
	}

	// ---------------------------------------------------------------- Bybit V5 helpers (HyroTrader patch)

	private long bybitClockOffsetMs;

	// Bybit position mode: -1 = not known yet, 0 = one-way, 3 = hedge mode.
	private volatile int bybitPositionMode = -1;

	private static int bybitLinkSeq = Environment.TickCount & 0xFFFFF;

	private static string BybitLinkId(string clientOrderId)
	{
		StringBuilder sb = new StringBuilder("daas");
		foreach (char ch in clientOrderId ?? string.Empty)
		{
			if (char.IsLetterOrDigit(ch) || ch == '-' || ch == '_')
			{
				sb.Append(ch);
			}
		}
		if (sb.Length > 26)
		{
			sb.Length = 26;
		}
		sb.Append('_').Append(Interlocked.Increment(ref bybitLinkSeq).ToString(CultureInfo.InvariantCulture));
		return (sb.Length > 36) ? sb.ToString(0, 36) : sb.ToString();
	}

	private static string BybitNum(double v)
	{
		return v.ToString("0.##########", CultureInfo.InvariantCulture);
	}

	private static string BybitS(object o)
	{
		return (o == null) ? string.Empty : o.ToString();
	}

	private static double BybitD(object o)
	{
		double.TryParse(BybitS(o), NumberStyles.Float, CultureInfo.InvariantCulture, out var v);
		return v;
	}

	private static JsonObject BybitParse(string text)
	{
		try
		{
			return (string.IsNullOrEmpty(text) || text[0] != '{') ? null : (JsonConvert.Import(text) as JsonObject);
		}
		catch
		{
			return null;
		}
	}

	// Signed GET; null unless Bybit answered retCode 0. reply = the raw answer.
	private JsonObject BybitGet(string path, Dictionary<string, string> query, out string reply)
	{
		method_8(imethod_2() + path, path, query, "GET", out reply, out var code);
		JsonObject r = BybitParse(reply);
		if (code != HttpStatusCode.OK || r == null || BybitS(r["retCode"]) != "0")
		{
			return null;
		}
		return r["result"] as JsonObject;
	}

	// Server time minus PC time, from /v5/market/time (round trip halved).
	private void BybitSyncClock(string server)
	{
		try
		{
			long before = BybitNowMs();
			HttpWebRequest req = (HttpWebRequest)WebRequest.Create(server + "/v5/market/time");
			req.Method = "GET";
			req.Proxy = null;
			req.Timeout = 10000;
			string text;
			using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
			using (StreamReader rd = new StreamReader(resp.GetResponseStream()))
			{
				text = rd.ReadToEnd();
			}
			long after = BybitNowMs();
			JsonObject r = BybitParse(text);
			long serverMs = (long)BybitD(r?["time"]);
			if (serverMs <= 0)
			{
				JsonObject res = r?["result"] as JsonObject;
				serverMs = (long)(BybitD(res?["timeSecond"]) * 1000.0);
			}
			if (serverMs <= 0)
			{
				imethod_43("Server time not readable: " + text);
				return;
			}
			long offset = serverMs - (before + after) / 2;
			Interlocked.Exchange(ref bybitClockOffsetMs, offset);
			imethod_43("Server clock " + ((offset >= 0) ? "+" : string.Empty) + offset + " ms vs this PC (round trip " + (after - before) + " ms)" + ((Math.Abs(offset) > 1000) ? ": the PC clock is off, request times are corrected" : string.Empty));
		}
		catch (Exception ex)
		{
			imethod_43("Server time request failed: " + ex.Message);
		}
	}

	private static long BybitNowMs()
	{
		return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
	}

	// The unified account (balance, equity, coins), or null.
	private JsonObject BybitWallet(out string reply)
	{
		Dictionary<string, string> q = new Dictionary<string, string>();
		q.Add("accountType", "\"UNIFIED\"");
		JsonObject result = BybitGet("/v5/account/wallet-balance", q, out reply);
		JsonArray list = result?["list"] as JsonArray;
		return (list != null && list.Length > 0) ? (list[0] as JsonObject) : null;
	}

	private JsonArray BybitPositions(out string reply)
	{
		Dictionary<string, string> q = new Dictionary<string, string>();
		q.Add("category", "\"linear\"");
		q.Add("settleCoin", "\"USDT\"");
		q.Add("limit", "200");
		JsonObject result = BybitGet("/v5/position/list", q, out reply);
		return result?["list"] as JsonArray;
	}

	// Position mode from the open positions (positionIdx 1/2 = hedge, 0 = one-way). Without open positions it stays
	// unknown and the first order settles it.
	private void BybitDetectPositionMode()
	{
		JsonArray list = BybitPositions(out string reply);
		if (list == null)
		{
			imethod_43("Positions not readable: " + reply);
			return;
		}
		int mode = -1;
		for (int i = 0; i < list.Length; i++)
		{
			string idx = BybitS((list[i] as JsonObject)?["positionIdx"]);
			if (idx == "1" || idx == "2")
			{
				mode = 3;
			}
			else if (idx == "0" && mode < 0)
			{
				mode = 0;
			}
		}
		if (mode >= 0)
		{
			bybitPositionMode = mode;
		}
		imethod_43("Position mode: " + ((mode == 3) ? "hedge" : ((mode == 0) ? "one-way" : "not known yet (no open positions): orders go out for one-way mode and switch if Bybit answers otherwise")) + ", " + list.Length + " open position(s)");
	}

	// The order's current state: recent closed orders, then the order history. null = not found (still working) or error.
	private JsonObject BybitFindOrder(FXOrder order, out string reply)
	{
		Dictionary<string, string> q = new Dictionary<string, string>();
		q.Add("category", "\"linear\"");
		q.Add("symbol", "\"" + order.Symbol + "\"");
		q.Add("orderId", "\"" + order.ExchangeOrderId + "\"");
		q.Add("openOnly", "1");
		JsonObject result = BybitGet("/v5/order/realtime", q, out reply);
		JsonArray list = result?["list"] as JsonArray;
		if (list != null && list.Length > 0)
		{
			return list[0] as JsonObject;
		}
		q.Remove("openOnly");
		result = BybitGet("/v5/order/history", q, out string reply2);
		list = result?["list"] as JsonArray;
		if (list != null && list.Length > 0)
		{
			reply = reply2;
			return list[0] as JsonObject;
		}
		return null;
	}
}
