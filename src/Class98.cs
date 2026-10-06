using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FXCommonObjects;
using Jayrock.Json;
using Jayrock.Json.Conversion;
using RestSharp;
using RestSharp.Authenticators;

internal sealed class Class98 : GInterface2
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

	private DateTime dateTime_0 = new DateTime(1970, 1, 1);

	private ulong ulong_0;

	private int int_2;

	private bool bool_1;

	private bool bool_2;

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
		return Class439.smethod_0(-435394027);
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
	public void imethod_15(bool bool_3)
	{
		bool_0 = bool_3;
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
		vmethod_0(bool_3: true);
		GC.SuppressFinalize(this);
	}

	protected void vmethod_0(bool bool_3)
	{
	}

	~Class98()
	{
		vmethod_0(bool_3: false);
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

	private void method_4(GClass47 gclass47_0)
	{
		if (Math.Abs(gclass47_0.double_4 - gclass47_0.gclass21_0.list_0[0].double_0) > 1E-06 || Math.Abs(gclass47_0.double_5 - gclass47_0.gclass21_0.list_1[0].double_0) > 1E-06)
		{
			if (gclass47_0.double_4 > gclass47_0.gclass21_0.list_0[0].double_0)
			{
				GClass41 gClass = new GClass41(gclass47_0.double_4, gclass47_0.double_6, string.Empty);
				gClass.long_0 = 0L;
				gclass47_0.gclass21_0.list_0.Insert(0, gClass);
			}
			if (gclass47_0.double_4 < gclass47_0.gclass21_0.list_0[0].double_0)
			{
				gclass47_0.gclass21_0.list_0[0].double_0 = gclass47_0.double_4;
				gclass47_0.gclass21_0.list_0[0].double_1 = gclass47_0.double_6;
				gclass47_0.gclass21_0.list_0[0].long_0 = 0L;
			}
			if (gclass47_0.double_5 < gclass47_0.gclass21_0.list_1[0].double_0)
			{
				GClass41 gClass2 = new GClass41(gclass47_0.double_5, gclass47_0.double_7, string.Empty);
				gClass2.long_0 = 0L;
				gclass47_0.gclass21_0.list_1.Insert(0, gClass2);
			}
			if (gclass47_0.double_5 > gclass47_0.gclass21_0.list_1[0].double_0)
			{
				gclass47_0.gclass21_0.list_1[0].double_0 = gclass47_0.double_5;
				gclass47_0.gclass21_0.list_1[0].double_1 = gclass47_0.double_7;
				gclass47_0.gclass21_0.list_1[0].long_0 = 0L;
			}
		}
		gclass47_0.double_6 = gclass47_0.gclass21_0.list_0[0].double_1;
		gclass47_0.double_7 = gclass47_0.gclass21_0.list_1[0].double_1;
		gclass47_0.double_4 = gclass47_0.gclass21_0.list_0[0].double_0;
		gclass47_0.double_5 = gclass47_0.gclass21_0.list_1[0].double_0;
	}

	public void method_5()
	{
		bool_1 = true;
		for (int i = 0; i < imethod_20().Count; i++)
		{
			string text = imethod_2() + Class439.smethod_0(-435393080) + imethod_20()[i].Name + Class439.smethod_0(-435393068) + imethod_10();
			GClass47 gClass = imethod_20()[i];
			GClass43.smethod_15(text, string.Empty, null, Class439.smethod_0(-435411631), Class439.smethod_0(-435412002), string.Empty, out var string_, out var httpStatusCode_, out var string_2, string.Empty);
			if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
			{
				try
				{
					Jayrock.Json.JsonObject obj = (Jayrock.Json.JsonObject)((Jayrock.Json.JsonObject)((Jayrock.Json.JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435413282)])[imethod_20()[i].Name];
					Jayrock.Json.JsonArray jsonArray = obj[Class439.smethod_0(-435411770)] as Jayrock.Json.JsonArray;
					Jayrock.Json.JsonArray jsonArray2 = obj[Class439.smethod_0(-435411765)] as Jayrock.Json.JsonArray;
					gClass.gclass21_0.list_0.Clear();
					gClass.gclass21_0.list_1.Clear();
					for (int j = 0; j < imethod_10(); j++)
					{
						Jayrock.Json.JsonArray jsonArray3 = (Jayrock.Json.JsonArray)jsonArray[j];
						GClass41 gClass2 = new GClass41(double.Parse((string)jsonArray3[0]), double.Parse((string)jsonArray3[1]), j.ToString());
						gClass2.long_0 = long.Parse(jsonArray3[2].ToString());
						gClass.gclass21_0.list_0.Add(gClass2);
					}
					for (int k = 0; k < imethod_10(); k++)
					{
						Jayrock.Json.JsonArray jsonArray4 = (Jayrock.Json.JsonArray)jsonArray2[k];
						GClass41 gClass3 = new GClass41(double.Parse((string)jsonArray4[0]), double.Parse((string)jsonArray4[1]), k.ToString());
						gClass3.long_0 = long.Parse(jsonArray4[2].ToString());
						gClass.gclass21_0.list_1.Add(gClass3);
					}
					method_4(gClass);
					gdelegate2_0?.Invoke(this, gClass);
				}
				catch (Exception ex)
				{
					imethod_43(string.Format(Class439.smethod_0(-435411747), ex.Message));
				}
			}
			else
			{
				imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, GClass43.smethod_16(string_), string_2));
			}
		}
		bool_1 = false;
	}

	public void method_6()
	{
		bool_2 = true;
		string empty = string.Empty;
		string empty2 = string.Empty;
		string text = null;
		string text2 = Class439.smethod_0(-435411631);
		StringBuilder stringBuilder = new StringBuilder(Class439.smethod_0(-435394656));
		empty2 = imethod_2() + Class439.smethod_0(-435393114);
		empty = string.Empty;
		text2 = Class439.smethod_0(-435412042);
		for (int i = 0; i < imethod_20().Count; i++)
		{
			GClass47 gClass = imethod_20()[i];
			stringBuilder.Append(gClass.Name + Class439.smethod_0(-435414108));
		}
		stringBuilder.Length--;
		text = stringBuilder.ToString();
		GClass43.smethod_15(empty2, empty, text, text2, Class439.smethod_0(-435412002), string.Empty, out var string_, out var httpStatusCode_, out var string_2, string.Empty);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				Jayrock.Json.JsonObject jsonObject = (Jayrock.Json.JsonObject)((Jayrock.Json.JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435413282)];
				for (int j = 0; j < imethod_20().Count; j++)
				{
					GClass47 gClass2 = imethod_20()[j];
					Jayrock.Json.JsonObject jsonObject2 = (Jayrock.Json.JsonObject)jsonObject[gClass2.Name];
					if (jsonObject2 != null)
					{
						Jayrock.Json.JsonArray jsonArray = (Jayrock.Json.JsonArray)jsonObject2[Class439.smethod_0(-435392347)];
						Jayrock.Json.JsonArray jsonArray2 = (Jayrock.Json.JsonArray)jsonObject2[Class439.smethod_0(-435392323)];
						double double_ = gClass2.double_4;
						double double_2 = gClass2.double_5;
						gClass2.double_4 = double.Parse(jsonArray2[0].ToString());
						gClass2.double_5 = double.Parse(jsonArray[0].ToString());
						gClass2.double_6 = double.Parse(jsonArray2[1].ToString());
						gClass2.double_7 = double.Parse(jsonArray[1].ToString());
						gClass2.dateTime_0 = DateTime.Now;
						gClass2.dateTime_1 = DateTime.Now;
						if ((Math.Abs(gClass2.double_4 - double_) > 1E-06 || Math.Abs(gClass2.double_5 - double_2) > 1E-06) && gdelegate2_0 != null)
						{
							gdelegate2_0(this, gClass2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				imethod_43(string.Format(Class439.smethod_0(-435411747), ex.Message));
			}
		}
		else
		{
			imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, GClass43.smethod_16(string_), string_2));
		}
		bool_2 = false;
	}

	public void imethod_44()
	{
		if (imethod_10() == 1)
		{
			method_6();
		}
		else if (imethod_10() > 1)
		{
			Task[] array = new Task[2]
			{
				new Task(method_9),
				new Task(method_10)
			};
			Task[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Start();
			}
			Task.WaitAll(array);
		}
	}

	public void method_7(string string_4, Dictionary<string, string> dictionary_0, Method method_0, out string string_5, out HttpStatusCode httpStatusCode_0)
	{
		try
		{
			RestClient restClient = new RestClient(Class439.smethod_0(-435393143))
			{
				Authenticator = new HttpBasicAuthenticator(imethod_4(), imethod_6())
			};
			RestRequest restRequest = new RestRequest(string_4, method_0)
			{
				RequestFormat = DataFormat.Json
			};
			if (dictionary_0 != null)
			{
				foreach (KeyValuePair<string, string> item in dictionary_0)
				{
					restRequest.AddParameter(item.Key, item.Value);
				}
			}
			IRestResponse restResponse = restClient.Execute(restRequest);
			if (!restResponse.IsSuccessful)
			{
				httpStatusCode_0 = restResponse.StatusCode;
				string_5 = restResponse.Content;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.OK;
				string_5 = restResponse.Content;
			}
		}
		catch (Exception ex)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_5 = Class439.smethod_0(-435416035) + ex.Message;
		}
	}

	private void method_8(FXOrder fxorder_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		method_7(Class439.smethod_0(-435393174) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435393162), null, Method.GET, out var string_, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
		{
			return;
		}
		Jayrock.Json.JsonArray jsonArray = (Jayrock.Json.JsonArray)JsonConvert.Import(string_);
		for (int i = 0; i < jsonArray.Length; i++)
		{
			Jayrock.Json.JsonObject jsonObject = (Jayrock.Json.JsonObject)jsonArray[i];
			try
			{
				double num3 = double.Parse(jsonObject[Class439.smethod_0(-435418556)].ToString());
				num2 += double.Parse(jsonObject[Class439.smethod_0(-435410972)].ToString()) * num3;
				num += num3;
			}
			catch (Exception)
			{
			}
		}
		if (fxorder_0.Status == ordStatus.FILLED)
		{
			fxorder_0.FillPrice = num2 / num;
		}
		else if (num > fxorder_0.FilledQty)
		{
			double num4 = fxorder_0.Volume - num;
			FXOrder fXOrder = new FXOrder(fxorder_0);
			fXOrder.Status = ordStatus.PARTIALY_FILLED;
			fXOrder.Volume = num - fxorder_0.FilledQty;
			fXOrder.FillPrice = num2 / num;
			fxorder_0.NumberOfFills++;
			fxorder_0.FilledQty = num;
			imethod_43(string.Format(Class439.smethod_0(-435416779), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), num4.ToString(Class439.smethod_0(-435411092))));
			gdelegate7_0?.Invoke(this, fXOrder);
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
				string string_ = string.Empty;
				HttpStatusCode httpStatusCode_ = HttpStatusCode.NotFound;
				method_7(Class439.smethod_0(-435393216) + fXOrder.ClientOrderId, null, Method.GET, out string_, out httpStatusCode_);
				Jayrock.Json.JsonObject jsonObject = null;
				if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
				{
					if (imethod_24().IndexOf(fXOrder) < 0)
					{
						break;
					}
					jsonObject = (Jayrock.Json.JsonObject)JsonConvert.Import(string_);
				}
				else
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add(Class439.smethod_0(-435393196), fXOrder.ClientOrderId);
					method_7(Class439.smethod_0(-435393224), dictionary, Method.GET, out string_, out httpStatusCode_);
					if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
					{
						if (imethod_24().IndexOf(fXOrder) < 0)
						{
							break;
						}
						Jayrock.Json.JsonArray jsonArray = (Jayrock.Json.JsonArray)JsonConvert.Import(string_);
						if (jsonArray.Count > 0)
						{
							jsonObject = (Jayrock.Json.JsonObject)jsonArray[0];
						}
					}
				}
				if (jsonObject == null)
				{
					continue;
				}
				string text = jsonObject[Class439.smethod_0(-435412156)].ToString();
				if (text == Class439.smethod_0(-435395777))
				{
					fXOrder.Status = ordStatus.FILLED;
					method_8(fXOrder);
					imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				else if (text == Class439.smethod_0(-435411243))
				{
					double num = double.Parse(jsonObject[Class439.smethod_0(-435393273)].ToString());
					_ = fXOrder.Volume;
					if (num > fXOrder.FilledQty)
					{
						method_8(fXOrder);
					}
					imethod_43(string.Format(Class439.smethod_0(-435411292), fXOrder.ExchangeOrderId, string_));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				else if (text == Class439.smethod_0(-435393259))
				{
					method_8(fXOrder);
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
		string string_ = string.Empty;
		HttpStatusCode httpStatusCode_ = HttpStatusCode.ExpectationFailed;
		imethod_43(Class439.smethod_0(-435410590) + fxorder_0.ToString());
		if (fxorder_0.ClientOrderId == string.Empty)
		{
			fxorder_0.ClientOrderId = Environment.TickCount.ToString();
		}
		_ = fxorder_0.Type;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(Class439.smethod_0(-435393196), fxorder_0.ClientOrderId);
		dictionary.Add(Class439.smethod_0(-435409031), fxorder_0.Symbol);
		dictionary.Add(Class439.smethod_0(-435391893), (fxorder_0.Side == ordSide.SELL) ? Class439.smethod_0(-435410593) : Class439.smethod_0(-435410623));
		dictionary.Add(Class439.smethod_0(-435405616), fxorder_0.Type.ToString().ToLower());
		dictionary.Add(Class439.smethod_0(-435418556), fxorder_0.Volume.ToString(Class439.smethod_0(-435393281)));
		if (fxorder_0.Type == ordType.LIMIT)
		{
			dictionary.Add(Class439.smethod_0(-435410972), fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435409531)));
			dictionary.Add(Class439.smethod_0(-435391929), fxorder_0.TimeInForce.ToString());
		}
		if (fxorder_0.Type == ordType.STOP)
		{
			dictionary.Add(Class439.smethod_0(-435393329), fxorder_0.StopPrice.ToString(Class439.smethod_0(-435409531)));
		}
		method_7(Class439.smethod_0(-435393313), dictionary, Method.POST, out string_, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			try
			{
				Jayrock.Json.JsonObject jsonObject = (Jayrock.Json.JsonObject)JsonConvert.Import(string_);
				Jayrock.Json.JsonObject jsonObject2 = (Jayrock.Json.JsonObject)jsonObject[Class439.smethod_0(-435409468)];
				if (jsonObject2 != null)
				{
					fxorder_0.Comment = jsonObject2[Class439.smethod_0(-435405649)].ToString();
					fxorder_0.Status = ordStatus.REJECTED;
					gdelegate7_0?.Invoke(this, fxorder_0);
					imethod_43(string.Format(Class439.smethod_0(-435410919), string_));
					return false;
				}
				fxorder_0.ExchangeOrderId = jsonObject[Class439.smethod_0(-435409928)].ToString();
				imethod_24().Add(new FXOrder(fxorder_0));
				imethod_43(string.Format(Class439.smethod_0(-435409935), fxorder_0.ExchangeOrderId, string_));
				fxorder_0.Status = ordStatus.OPENED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				return true;
			}
			catch (Exception ex)
			{
				fxorder_0.Comment = string_;
				fxorder_0.Status = ordStatus.REJECTED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_43(Class439.smethod_0(-435410009) + ex.StackTrace);
				return false;
			}
		}
		imethod_43(string.Format(Class439.smethod_0(-435410919), string_));
		fxorder_0.Comment = GClass43.smethod_16(string_);
		fxorder_0.Status = ordStatus.REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		return false;
	}

	public bool imethod_34(FXOrder fxorder_0)
	{
		string string_ = string.Empty;
		HttpStatusCode httpStatusCode_ = HttpStatusCode.ExpectationFailed;
		imethod_43(Class439.smethod_0(-435410082) + fxorder_0.ExchangeOrderId);
		for (int i = 0; i < imethod_24().Count; i++)
		{
			if (imethod_24()[i].ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				imethod_24()[i].CancelationRequested = true;
			}
		}
		method_7(Class439.smethod_0(-435393216) + fxorder_0.ClientOrderId, null, Method.DELETE, out string_, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
		{
			Jayrock.Json.JsonObject jsonObject = (Jayrock.Json.JsonObject)JsonConvert.Import(string_);
			Jayrock.Json.JsonObject jsonObject2 = (Jayrock.Json.JsonObject)jsonObject[Class439.smethod_0(-435409468)];
			if (jsonObject2 != null)
			{
				fxorder_0.Status = ordStatus.CANCEL_REJECTED;
				fxorder_0.Comment = jsonObject2[Class439.smethod_0(-435405649)].ToString();
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), string_));
				return false;
			}
			if (jsonObject[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435411243))
			{
				for (int j = 0; j < imethod_24().Count; j++)
				{
					if (imethod_24()[j].ExchangeOrderId == fxorder_0.ExchangeOrderId || imethod_24()[j].ClientOrderId == fxorder_0.ClientOrderId)
					{
						imethod_43(string.Format(Class439.smethod_0(-435393374), fxorder_0.ExchangeOrderId, string_));
					}
				}
			}
			return true;
		}
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), GClass43.smethod_16(string_)));
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		string string_ = string.Empty;
		HttpStatusCode httpStatusCode_ = HttpStatusCode.ExpectationFailed;
		imethod_2();
		string.Format(Class439.smethod_0(-435393431), 0, Class439.smethod_0(-435393424));
		method_7(Class439.smethod_0(-435393470), null, Method.GET, out string_, out httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
		{
			return;
		}
		Jayrock.Json.JsonArray jsonArray = (Jayrock.Json.JsonArray)JsonConvert.Import(string_);
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				for (int i = 0; i < jsonArray.Length; i++)
				{
					Jayrock.Json.JsonObject jsonObject = (Jayrock.Json.JsonObject)jsonArray[i];
					if (jsonObject[Class439.smethod_0(-435410251)].ToString() == item.ToUpper())
					{
						dictionary_0.Add(item, jsonObject[Class439.smethod_0(-435420353)].ToString());
					}
				}
			}
			return;
		}
		for (int j = 0; j < jsonArray.Length; j++)
		{
			Jayrock.Json.JsonObject jsonObject2 = (Jayrock.Json.JsonObject)jsonArray[j];
			try
			{
				if (double.Parse(jsonObject2[Class439.smethod_0(-435420353)].ToString()) > 0.0)
				{
					dictionary_0.Add(jsonObject2[Class439.smethod_0(-435410251)].ToString(), jsonObject2[Class439.smethod_0(-435420353)].ToString());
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
		string string_5 = string.Empty;
		HttpStatusCode httpStatusCode_ = HttpStatusCode.ExpectationFailed;
		method_7(Class439.smethod_0(-435393489) + string_4, null, Method.GET, out string_5, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_5 != Class439.smethod_0(-435411713))
		{
			return ((Jayrock.Json.JsonObject)JsonConvert.Import(string_5))[Class439.smethod_0(-435416204)].ToString();
		}
		imethod_43(Class439.smethod_0(-435409775) + string_4 + Class439.smethod_0(-435409855) + string_5);
		return string.Empty;
	}

	public string imethod_42(string string_4, double double_0, string string_5)
	{
		string string_6 = string.Empty;
		HttpStatusCode httpStatusCode_ = HttpStatusCode.ExpectationFailed;
		new Dictionary<string, string>
		{
			{
				Class439.smethod_0(-435410251),
				string_4
			},
			{
				Class439.smethod_0(-435410380),
				double_0.ToString(Class439.smethod_0(-435393536))
			},
			{
				Class439.smethod_0(-435416204),
				string_5
			}
		};
		method_7(Class439.smethod_0(-435393511), null, Method.POST, out string_6, out httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_6 != Class439.smethod_0(-435411713))
		{
			string text = ((Jayrock.Json.JsonObject)JsonConvert.Import(string_6))[Class439.smethod_0(-435409928)].ToString();
			imethod_43(Class439.smethod_0(-435416292) + text);
			return text;
		}
		imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_6);
		return string.Empty;
	}

	public bool imethod_40()
	{
		return true;
	}

	private void method_9()
	{
		method_6();
	}

	private void method_10()
	{
		method_5();
	}
}
