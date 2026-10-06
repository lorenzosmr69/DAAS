using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Windows.Forms;
using FXCommonObjects;

namespace DAAS.Strategies.HybridHedge;

public class DealRecordsList : List<GClass78>
{
	public bool Updated;

	public bool PostStatement(string destHost, out string ResponseFromServer, out HttpStatusCode StatusCode)
	{
		ResponseFromServer = string.Empty;
		StatusCode = HttpStatusCode.NotFound;
		HttpWebRequest httpWebRequest = null;
		StringBuilder stringBuilder = new StringBuilder();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass78 current = enumerator.Current;
				stringBuilder.Append(current.method_9() + Class439.smethod_0(-435414108));
			}
		}
		stringBuilder.Length--;
		string text = Class439.smethod_0(-435373624) + stringBuilder.ToString() + Class439.smethod_0(-435383326);
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		try
		{
			httpWebRequest = (HttpWebRequest)WebRequest.Create(destHost);
			httpWebRequest.UserAgent = Class439.smethod_0(-435412986);
			httpWebRequest.ContentType = Class439.smethod_0(-435411665);
			httpWebRequest.Accept = Class439.smethod_0(-435411665);
			httpWebRequest.Method = Class439.smethod_0(-435412042);
			httpWebRequest.Proxy = null;
		}
		catch (Exception)
		{
			return false;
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
			ResponseFromServer = streamReader.ReadToEnd();
			responseStream.Close();
			obj.Close();
			StatusCode = HttpStatusCode.OK;
			return true;
		}
		catch (WebException ex2)
		{
			if (ex2.Response != null)
			{
				string text2 = new StreamReader(ex2.Response.GetResponseStream()).ReadToEnd();
				StatusCode = ((HttpWebResponse)ex2.Response).StatusCode;
				ResponseFromServer = text2;
			}
			else
			{
				StatusCode = HttpStatusCode.ExpectationFailed;
				ResponseFromServer = Class439.smethod_0(-435411713);
			}
			return false;
		}
		catch (Exception ex3)
		{
			StatusCode = HttpStatusCode.ExpectationFailed;
			ResponseFromServer = ex3.Message;
			return false;
		}
	}

	public void SaveToFile(string fileName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass78 current = enumerator.Current;
				stringBuilder.AppendLine(current.method_8());
			}
		}
		File.WriteAllText(fileName, stringBuilder.ToString(), Encoding.Unicode);
	}

	public void LoadFromFile(string fileName, HedgePairList PairsList)
	{
		if (!File.Exists(fileName))
		{
			return;
		}
		string[] array = File.ReadAllLines(fileName, Encoding.ASCII);
		for (int i = 0; i < array.Length; i++)
		{
			string[] string_ = array[i].Split(',');
			GClass78 gClass = new GClass78();
			gClass.method_10(string_);
			foreach (HedgePair Pairs in PairsList)
			{
				if ((gClass.string_7 == Pairs.SymbolNameOn1 || (Pairs.orderMngOptSide1.Enabled && gClass.string_7 == Pairs.orderMngOptSide1.HedgeSymbol) || (Pairs.orderMngOptSide2.Enabled && gClass.string_7 == Pairs.orderMngOptSide2.HedgeSymbol)) && (gClass.string_8 == Pairs.SymbolNameOn2 || (Pairs.orderMngOptSide1.Enabled && gClass.string_8 == Pairs.orderMngOptSide1.HedgeSymbol) || (Pairs.orderMngOptSide2.Enabled && gClass.string_8 == Pairs.orderMngOptSide2.HedgeSymbol)) && gClass.string_0 == Pairs.PairLabel)
				{
					gClass.hedgePair_0 = Pairs;
					break;
				}
			}
			if (gClass.hedgePair_0 == null && gClass.string_9 == string.Empty && gClass.string_10 == string.Empty)
			{
				MessageBox.Show(Class439.smethod_0(-435352354) + gClass.string_12 + Class439.smethod_0(-435352398), Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				continue;
			}
			if (gClass.string_3 != string.Empty)
			{
				gClass.fxorder_0 = new FXOrder();
				gClass.fxorder_0.ExchangeOrderId = gClass.string_3;
				if (gClass.string_5 == Class439.smethod_0(-435416935))
				{
					gClass.fxorder_0.Side = ordSide.BUY;
				}
				else
				{
					gClass.fxorder_0.Side = ordSide.SELL;
				}
				gClass.fxorder_0.Symbol = gClass.string_7;
				gClass.fxorder_0.Volume = gClass.double_0;
				gClass.fxorder_0.FillPrice = gClass.double_2;
				gClass.fxorder_0.Status = ordStatus.FILLED;
				gClass.fxorder_0.PositionId = gClass.string_3;
			}
			if (gClass.string_4 != string.Empty)
			{
				gClass.fxorder_1 = new FXOrder();
				gClass.fxorder_1.ExchangeOrderId = gClass.string_4;
				if (gClass.string_6 == Class439.smethod_0(-435416935))
				{
					gClass.fxorder_1.Side = ordSide.BUY;
				}
				else
				{
					gClass.fxorder_1.Side = ordSide.SELL;
				}
				gClass.fxorder_1.Symbol = gClass.string_8;
				gClass.fxorder_1.Volume = gClass.double_1;
				gClass.fxorder_1.FillPrice = gClass.double_3;
				gClass.fxorder_1.Status = ordStatus.FILLED;
				gClass.fxorder_1.PositionId = gClass.string_4;
				gClass.dealStatus_0 = DealStatus.OPENED_DEAL;
			}
			if (gClass.string_9 != string.Empty)
			{
				gClass.fxorder_2 = new FXOrder();
				gClass.fxorder_2.ExchangeOrderId = gClass.string_9;
				if (gClass.string_5 == Class439.smethod_0(-435416937))
				{
					gClass.fxorder_2.Side = ordSide.BUY;
				}
				else
				{
					gClass.fxorder_2.Side = ordSide.SELL;
				}
				gClass.fxorder_2.Symbol = gClass.string_7;
				gClass.fxorder_2.Volume = gClass.double_0;
				gClass.fxorder_2.FillPrice = gClass.double_8;
				gClass.fxorder_2.Status = ordStatus.FILLED;
			}
			if (gClass.string_10 != string.Empty)
			{
				gClass.fxorder_3 = new FXOrder();
				gClass.fxorder_3.ExchangeOrderId = gClass.string_10;
				if (gClass.string_6 == Class439.smethod_0(-435416937))
				{
					gClass.fxorder_3.Side = ordSide.BUY;
				}
				else
				{
					gClass.fxorder_3.Side = ordSide.SELL;
				}
				gClass.fxorder_3.Symbol = gClass.string_8;
				gClass.fxorder_3.Volume = gClass.double_1;
				gClass.fxorder_3.FillPrice = gClass.double_9;
				gClass.fxorder_3.Status = ordStatus.FILLED;
				gClass.dealStatus_0 = DealStatus.CLOSED_DEAL;
			}
			if (gClass.hedgePair_0 != null)
			{
				Add(gClass);
			}
		}
	}
}
