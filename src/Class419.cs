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

internal sealed class Class419 : GInterface2
{
	private sealed class Class420
	{
		public JsonObject jsonObject_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == jsonObject_0[Class439.smethod_0(-435409031)].ToString();
		}
	}

	private sealed class Class421
	{
		public FXOrder fxorder_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == fxorder_0.Symbol;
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
		return Class439.smethod_0(-435389334);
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

	~Class419()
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
		for (int i = 0; i < imethod_20().Count; i++)
		{
			GClass47 gClass = imethod_20()[i];
			GClass43.smethod_15(imethod_2() + string.Format(Class439.smethod_0(-435411598), gClass.Name, 1), string.Empty, null, Class439.smethod_0(-435411631), Class439.smethod_0(-435411665), Class439.smethod_0(-435411658), out var string_, out var httpStatusCode_, out var string_2, string.Empty);
			if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
			{
				try
				{
					JsonObject obj = (JsonObject)JsonConvert.Import(string_);
					JsonArray jsonArray = (JsonArray)obj[Class439.smethod_0(-435411765)];
					JsonArray obj2 = (JsonArray)obj[Class439.smethod_0(-435411770)];
					JsonArray jsonArray2 = (JsonArray)jsonArray[0];
					JsonArray jsonArray3 = (JsonArray)obj2[0];
					double double_ = gClass.double_4;
					double double_2 = gClass.double_5;
					gClass.double_4 = double.Parse(jsonArray3[0].ToString());
					gClass.double_5 = double.Parse(jsonArray2[0].ToString());
					gClass.dateTime_0 = DateTime.Now;
					gClass.dateTime_1 = DateTime.Now;
					if ((Math.Abs(gClass.double_4 - double_) > 1E-06 || Math.Abs(gClass.double_5 - double_2) > 1E-06) && gdelegate2_0 != null)
					{
						gdelegate2_0(this, gClass);
					}
				}
				catch (Exception ex)
				{
					imethod_43(string.Format(Class439.smethod_0(-435411747), ex.Message));
					gClass.double_4 = 0.0;
					gClass.double_5 = 0.0;
				}
			}
			else
			{
				imethod_43(string.Format(Class439.smethod_0(-435411777), httpStatusCode_, GClass43.smethod_16(string_), string_2));
			}
		}
	}

	private string method_4(string string_4, string string_5, string string_6)
	{
		string s = string_6 + string_5 + string_4;
		byte[] buffer = new SHA256Managed().ComputeHash(Encoding.UTF8.GetBytes(s));
		return Convert.ToBase64String(new HMACSHA512(Convert.FromBase64String(imethod_6())).ComputeHash(buffer));
	}

	public void method_5(string string_4, string string_5, string string_6, string string_7, out string string_8, out HttpStatusCode httpStatusCode_0)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			httpWebRequest = (HttpWebRequest)WebRequest.Create(imethod_2() + string_4 + Class439.smethod_0(-435409364) + string_5);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435412002);
			httpWebRequest.Method = string_7;
			httpWebRequest.Proxy = null;
			string text = imethod_12();
			string string_9 = string_5 + string_6;
			string value = method_4(string_4, text, string_9);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435389369), imethod_4());
			httpWebRequest.Headers.Add(Class439.smethod_0(-435389360), text);
			httpWebRequest.Headers.Add(Class439.smethod_0(-435389396), value);
			byte[] bytes = Encoding.UTF8.GetBytes(string_6);
			httpWebRequest.ContentLength = bytes.Length;
		}
		catch (Exception)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = Class439.smethod_0(-435412083);
		}
		if (string_6 != null)
		{
			StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			try
			{
				streamWriter.Write(string_6);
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
			string_8 = streamReader.ReadToEnd();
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
				string_8 = text2;
			}
			else
			{
				httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
				string_8 = ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			httpStatusCode_0 = HttpStatusCode.ExpectationFailed;
			string_8 = ex3.Message;
		}
	}

	private void method_6(FXOrder fxorder_0, ref double double_0)
	{
		method_5(Class439.smethod_0(-435389378), string.Empty, null, Class439.smethod_0(-435411631), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
		if (jsonObject[Class439.smethod_0(-435413282)].ToString() != Class439.smethod_0(-435416198))
		{
			return;
		}
		JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435416656)];
		fxorder_0.NumberOfFills = 0;
		fxorder_0.AccPrice = 0.0;
		for (int num = jsonArray.Count - 1; num >= 0; num--)
		{
			JsonObject jsonObject2 = (JsonObject)jsonArray[num];
			if (!(jsonObject2[Class439.smethod_0(-435414760)].ToString() != fxorder_0.ExchangeOrderId))
			{
				double num2 = double.Parse(jsonObject2[Class439.smethod_0(-435410972)].ToString());
				double num3 = double.Parse(jsonObject2[Class439.smethod_0(-435410960)].ToString());
				double_0 += num3;
				fxorder_0.NumberOfFills++;
				fxorder_0.AccPrice += num2 * num3;
				if (double_0 > fxorder_0.FilledQty + 1E-06 && Math.Abs(double_0 - fxorder_0.RealVolume) > 1E-06)
				{
					fxorder_0.FilledQty = double_0;
					FXOrder fXOrder = new FXOrder(fxorder_0);
					fXOrder.Status = ordStatus.PARTIALY_FILLED;
					fXOrder.Volume = fxorder_0.Volume * num3 / fxorder_0.RealVolume;
					fXOrder.FillPrice = num2;
					imethod_43(string.Format(Class439.smethod_0(-435410993), fXOrder.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.Volume.ToString(Class439.smethod_0(-435411092)), fxorder_0.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), (fxorder_0.RealVolume - fxorder_0.FilledQty).ToString(Class439.smethod_0(-435411092)), string_));
					gdelegate7_0?.Invoke(this, fXOrder);
				}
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
			method_5(Class439.smethod_0(-435389438), string.Empty, null, Class439.smethod_0(-435411631), out var string_, out var httpStatusCode_);
			if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
			{
				return;
			}
			JsonArray jsonArray = (JsonArray)((JsonObject)JsonConvert.Import(string_))[Class439.smethod_0(-435388437)];
			for (int i = 0; i < imethod_24().Count; i++)
			{
				FXOrder fXOrder = imethod_24()[i];
				bool flag = false;
				double double_ = 0.0;
				for (int j = 0; j < jsonArray.Length; j++)
				{
					if (((JsonObject)jsonArray[j])[Class439.smethod_0(-435414760)].ToString() == fXOrder.ExchangeOrderId)
					{
						flag = true;
						method_6(fXOrder, ref double_);
					}
				}
				if (flag)
				{
					continue;
				}
				method_6(fXOrder, ref double_);
				if (double_ < fXOrder.RealVolume)
				{
					if (imethod_24().IndexOf(fXOrder) < 0)
					{
						break;
					}
					imethod_43(string.Format(Class439.smethod_0(-435388424), fXOrder.ExchangeOrderId));
					fXOrder.Status = ordStatus.CANCELED;
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
				else if (Math.Abs(double_ - fXOrder.RealVolume) < 1E-06)
				{
					fXOrder.FillPrice = ((fXOrder.NumberOfFills > 0) ? (fXOrder.AccPrice / fXOrder.RealVolume) : 0.0);
					fXOrder.Status = ordStatus.FILLED;
					imethod_43(string.Format(Class439.smethod_0(-435411224), fXOrder.ExchangeOrderId, fXOrder.FillPrice.ToString(Class439.smethod_0(-435411075)), string_));
					gdelegate7_0?.Invoke(this, fXOrder);
					method_3(i);
					i = 0;
				}
			}
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435410462) + ex.StackTrace);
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
		Class421 @class = new Class421();
		@class.fxorder_0 = fxorder_0;
		imethod_43(Class439.smethod_0(-435410590) + @class.fxorder_0.ToString());
		GClass47 gClass = imethod_20().FirstOrDefault(@class.method_0);
		if (gClass == null)
		{
			imethod_43(Class439.smethod_0(-435388481));
			return false;
		}
		if (@class.fxorder_0.RealVolume == 0.0)
		{
			if (gClass.bool_2)
			{
				@class.fxorder_0.RealVolume = Math.Round(@class.fxorder_0.Volume * @class.fxorder_0.RequestedPrice, 0);
				if (@class.fxorder_0.Type == ordType.LIMIT)
				{
					@class.fxorder_0.RealVolume = Math.Round(@class.fxorder_0.Volume * @class.fxorder_0.LimitPrice, 0);
				}
			}
			else
			{
				@class.fxorder_0.RealVolume = @class.fxorder_0.Volume;
			}
		}
		else if (gClass.bool_2)
		{
			@class.fxorder_0.RealVolume = Math.Round(@class.fxorder_0.RealVolume);
		}
		string text = @class.fxorder_0.RealVolume.ToString(Class439.smethod_0(-435410649));
		if (gClass.bool_2)
		{
			text = @class.fxorder_0.RealVolume.ToString(Class439.smethod_0(-435409158));
		}
		string text2;
		if (@class.fxorder_0.Type == ordType.LIMIT)
		{
			text2 = string.Format(Class439.smethod_0(-435388519), @class.fxorder_0.Symbol, @class.fxorder_0.Side.ToString().ToLower(), text, @class.fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410649)));
		}
		else if (@class.fxorder_0.Type == ordType.STOP)
		{
			@class.fxorder_0.RealVolume = Math.Round(@class.fxorder_0.Volume * @class.fxorder_0.LimitPrice, 0);
			text2 = string.Format(Class439.smethod_0(-435388583), @class.fxorder_0.Symbol, @class.fxorder_0.Side.ToString().ToLower(), text, @class.fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410649)), @class.fxorder_0.StopPrice.ToString(Class439.smethod_0(-435410649)));
		}
		else
		{
			text2 = string.Format(Class439.smethod_0(-435388693), @class.fxorder_0.Symbol, @class.fxorder_0.Side.ToString().ToLower(), text);
		}
		string string_ = Class439.smethod_0(-435388712);
		imethod_43(Class439.smethod_0(-435410888) + text2);
		method_5(string_, string.Empty, text2, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
			if (jsonObject[Class439.smethod_0(-435413282)].ToString() == Class439.smethod_0(-435409468))
			{
				@class.fxorder_0.Comment = jsonObject[Class439.smethod_0(-435409468)].ToString();
				@class.fxorder_0.Status = ordStatus.REJECTED;
				gdelegate7_0?.Invoke(this, @class.fxorder_0);
				imethod_43(string.Format(Class439.smethod_0(-435416128), @class.fxorder_0.Comment));
				return false;
			}
			try
			{
				JsonObject jsonObject2 = (JsonObject)jsonObject[Class439.smethod_0(-435388768)];
				if (jsonObject2[Class439.smethod_0(-435412156)].ToString() == Class439.smethod_0(-435388751))
				{
					@class.fxorder_0.ExchangeOrderId = jsonObject2[Class439.smethod_0(-435414760)].ToString();
					imethod_24().Add(new FXOrder(@class.fxorder_0));
					imethod_43(string.Format(Class439.smethod_0(-435409935), @class.fxorder_0.ExchangeOrderId, string_2));
					@class.fxorder_0.Status = ordStatus.OPENED;
					gdelegate7_0?.Invoke(this, @class.fxorder_0);
					return true;
				}
				@class.fxorder_0.Comment = Class439.smethod_0(-435388798) + jsonObject2[Class439.smethod_0(-435412156)].ToString();
				@class.fxorder_0.Status = ordStatus.REJECTED;
				gdelegate7_0?.Invoke(this, @class.fxorder_0);
				imethod_43(Class439.smethod_0(-435388771) + @class.fxorder_0.Comment);
				return false;
			}
			catch (Exception ex)
			{
				@class.fxorder_0.Comment = ex.StackTrace;
				@class.fxorder_0.Status = ordStatus.REJECTED;
				gdelegate7_0?.Invoke(this, @class.fxorder_0);
				imethod_43(Class439.smethod_0(-435410009) + ex.StackTrace);
				return false;
			}
		}
		@class.fxorder_0.Comment = GClass43.smethod_16(string_2);
		@class.fxorder_0.Status = ordStatus.REJECTED;
		gdelegate7_0?.Invoke(this, @class.fxorder_0);
		imethod_43(string.Format(Class439.smethod_0(-435410069), httpStatusCode_.ToString(), GClass43.smethod_16(string_2)));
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
		string string_ = Class439.smethod_0(-435388851) + fxorder_0.ExchangeOrderId;
		method_5(Class439.smethod_0(-435388835), string.Empty, string_, Class439.smethod_0(-435412042), out var string_2, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_2 != Class439.smethod_0(-435411713))
		{
			JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_2);
			if (jsonObject[Class439.smethod_0(-435413282)].ToString() == Class439.smethod_0(-435409468))
			{
				fxorder_0.Comment = jsonObject[Class439.smethod_0(-435409468)].ToString();
				fxorder_0.Status = ordStatus.CANCEL_REJECTED;
				gdelegate7_0?.Invoke(this, fxorder_0);
				imethod_43(string.Format(Class439.smethod_0(-435388869), fxorder_0.Comment));
				return false;
			}
			imethod_43(string.Format(Class439.smethod_0(-435410126), fxorder_0.ExchangeOrderId, string_2));
			return true;
		}
		JsonObject jsonObject2 = (JsonObject)JsonConvert.Import(string_2);
		if (jsonObject2[Class439.smethod_0(-435413282)].ToString() == Class439.smethod_0(-435409468))
		{
			fxorder_0.Comment = jsonObject2[Class439.smethod_0(-435409468)].ToString();
			fxorder_0.Status = ordStatus.REJECTED;
			gdelegate7_0?.Invoke(this, fxorder_0);
			imethod_43(string.Format(Class439.smethod_0(-435410069), fxorder_0.Comment));
			return false;
		}
		imethod_43(string.Format(Class439.smethod_0(-435410178), fxorder_0.ExchangeOrderId, httpStatusCode_.ToString(), GClass43.smethod_16(string_2)));
		fxorder_0.Status = ordStatus.CANCEL_REJECTED;
		gdelegate7_0?.Invoke(this, fxorder_0);
		return false;
	}

	public void imethod_38(List<string> list_2, Dictionary<string, string> dictionary_0)
	{
		method_5(Class439.smethod_0(-435388903), string.Empty, null, Class439.smethod_0(-435411631), out var string_, out var httpStatusCode_);
		if (httpStatusCode_ != HttpStatusCode.OK || !(string_ != Class439.smethod_0(-435411713)))
		{
			return;
		}
		JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
		if (jsonObject[Class439.smethod_0(-435413282)].ToString() != Class439.smethod_0(-435416198))
		{
			return;
		}
		JsonObject jsonObject2 = (JsonObject)((JsonObject)((JsonObject)jsonObject[Class439.smethod_0(-435396128)])[Class439.smethod_0(-435396109)])[Class439.smethod_0(-435415740)];
		if (list_2 != null)
		{
			foreach (string item in list_2)
			{
				if (jsonObject2[item] != null)
				{
					dictionary_0.Add(item, jsonObject2[item].ToString());
				}
			}
			return;
		}
		List<string> list = new List<string>();
		jsonObject2.ListNames(list);
		for (int i = 0; i < list.Count; i++)
		{
			double num = double.Parse(jsonObject2[list[i]].ToString());
			if (num > 0.0)
			{
				dictionary_0.Add(list[i], num.ToString());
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
		string text = (text = Class439.smethod_0(-435396146) + double_0.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435396129) + string_4 + Class439.smethod_0(-435396189) + string_5 + Class439.smethod_0(-435420342));
		string text2 = Class439.smethod_0(-435396210);
		string string_6 = imethod_2() + text2;
		method_5(string_6, text2, text, Class439.smethod_0(-435412042), out var string_7, out var httpStatusCode_);
		if (httpStatusCode_ == HttpStatusCode.OK && string_7 != Class439.smethod_0(-435411713))
		{
			string text3 = ((JsonObject)JsonConvert.Import(string_7))[Class439.smethod_0(-435409928)].ToString();
			imethod_43(Class439.smethod_0(-435416292) + text3);
			return text3;
		}
		imethod_43(Class439.smethod_0(-435408925) + string_4 + Class439.smethod_0(-435409855) + string_7);
		return string.Empty;
	}

	private void method_7()
	{
	}

	public bool imethod_40()
	{
		string text = Class439.smethod_0(-435411631);
		try
		{
			GClass43.smethod_15(Class439.smethod_0(-435396204), string.Empty, null, text, string.Empty, Class439.smethod_0(-435412986), out var string_, out var httpStatusCode_, out var _, string.Empty);
			if (httpStatusCode_ == HttpStatusCode.OK && string_ != Class439.smethod_0(-435411713))
			{
				JsonObject jsonObject = (JsonObject)JsonConvert.Import(string_);
				if (jsonObject[Class439.smethod_0(-435413282)] != null && jsonObject[Class439.smethod_0(-435413282)].ToString() != Class439.smethod_0(-435416198))
				{
					return false;
				}
				JsonArray jsonArray = (JsonArray)jsonObject[Class439.smethod_0(-435396268)];
				for (int i = 0; i < jsonArray.Length; i++)
				{
					Class420 @class = new Class420();
					@class.jsonObject_0 = (JsonObject)jsonArray[i];
					if (!(@class.jsonObject_0[Class439.smethod_0(-435396294)].ToString() != Class439.smethod_0(-435404838)))
					{
						GClass47 gClass = imethod_20().FirstOrDefault(@class.method_0);
						if (gClass != null)
						{
							gClass.bool_2 = @class.jsonObject_0[Class439.smethod_0(-435405616)].ToString() == Class439.smethod_0(-435396342);
						}
					}
				}
				return true;
			}
			imethod_43(Class439.smethod_0(-435396324) + httpStatusCode_);
			return false;
		}
		catch (Exception ex)
		{
			imethod_43(Class439.smethod_0(-435396383) + ex.Message);
			return false;
		}
	}
}
