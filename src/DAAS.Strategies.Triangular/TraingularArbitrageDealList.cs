using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using FXCommonObjects;

namespace DAAS.Strategies.Triangular;

public class TraingularArbitrageDealList : List<GClass64>
{
	public void SaveToFile(string fileName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass64 current = enumerator.Current;
				stringBuilder.AppendLine(current.method_3());
			}
		}
		File.WriteAllText(fileName, stringBuilder.ToString(), Encoding.Unicode);
	}

	public void LoadFromFile(string fileName, TriangularStrategy triangularStrategy)
	{
		if (!File.Exists(fileName))
		{
			return;
		}
		string[] array = File.ReadAllLines(fileName, Encoding.ASCII);
		for (int i = 0; i < array.Length; i++)
		{
			string[] string_ = array[i].Split(',');
			GClass64 gClass = new GClass64();
			gClass.method_4(string_);
			foreach (Ring ring in triangularStrategy.rings)
			{
				if (gClass.string_0 == ring.label)
				{
					gClass.ring_0 = ring;
					break;
				}
			}
			if (gClass.ring_0 == null && gClass.string_13 == string.Empty && gClass.string_14 == string.Empty)
			{
				MessageBox.Show(Class439.smethod_0(-435291249) + gClass.string_17 + Class439.smethod_0(-435352398), Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				continue;
			}
			if (gClass.string_4 != string.Empty)
			{
				gClass.fxorder_0 = new FXOrder();
				gClass.fxorder_0.ExchangeOrderId = gClass.string_4;
				if (gClass.string_7 == Class439.smethod_0(-435416935))
				{
					gClass.fxorder_0.Side = ordSide.BUY;
				}
				else
				{
					gClass.fxorder_0.Side = ordSide.SELL;
				}
				gClass.fxorder_0.Symbol = gClass.string_10;
				gClass.fxorder_0.Volume = gClass.double_0;
				gClass.fxorder_0.FillPrice = gClass.double_3;
				gClass.fxorder_0.Status = ordStatus.FILLED;
				gClass.fxorder_0.PositionId = gClass.string_4;
			}
			if (gClass.string_5 != string.Empty)
			{
				gClass.fxorder_1 = new FXOrder();
				gClass.fxorder_1.ExchangeOrderId = gClass.string_5;
				if (gClass.string_8 == Class439.smethod_0(-435416935))
				{
					gClass.fxorder_1.Side = ordSide.BUY;
				}
				else
				{
					gClass.fxorder_1.Side = ordSide.SELL;
				}
				gClass.fxorder_1.Symbol = gClass.string_11;
				gClass.fxorder_1.Volume = gClass.double_1;
				gClass.fxorder_1.FillPrice = gClass.double_4;
				gClass.fxorder_1.Status = ordStatus.FILLED;
				gClass.fxorder_1.PositionId = gClass.string_5;
				gClass.dealStatus_0 = DealStatus.OPENED_DEAL;
			}
			if (gClass.string_6 != string.Empty)
			{
				gClass.fxorder_2 = new FXOrder();
				gClass.fxorder_2.ExchangeOrderId = gClass.string_6;
				if (gClass.string_9 == Class439.smethod_0(-435416935))
				{
					gClass.fxorder_2.Side = ordSide.BUY;
				}
				else
				{
					gClass.fxorder_2.Side = ordSide.SELL;
				}
				gClass.fxorder_2.Symbol = gClass.string_12;
				gClass.fxorder_2.Volume = gClass.double_2;
				gClass.fxorder_2.FillPrice = gClass.double_5;
				gClass.fxorder_2.Status = ordStatus.FILLED;
				gClass.fxorder_2.PositionId = gClass.string_6;
				gClass.dealStatus_0 = DealStatus.OPENED_DEAL;
			}
			if (gClass.string_13 != string.Empty)
			{
				gClass.fxorder_3 = new FXOrder();
				gClass.fxorder_3.ExchangeOrderId = gClass.string_13;
				if (gClass.string_7 == Class439.smethod_0(-435416937))
				{
					gClass.fxorder_3.Side = ordSide.BUY;
				}
				else
				{
					gClass.fxorder_3.Side = ordSide.SELL;
				}
				gClass.fxorder_3.Symbol = gClass.string_10;
				gClass.fxorder_3.Volume = gClass.double_0;
				gClass.fxorder_3.FillPrice = gClass.double_12;
				gClass.fxorder_3.Status = ordStatus.FILLED;
			}
			if (gClass.string_14 != string.Empty)
			{
				gClass.fxorder_4 = new FXOrder();
				gClass.fxorder_4.ExchangeOrderId = gClass.string_14;
				if (gClass.string_8 == Class439.smethod_0(-435416937))
				{
					gClass.fxorder_4.Side = ordSide.BUY;
				}
				else
				{
					gClass.fxorder_4.Side = ordSide.SELL;
				}
				gClass.fxorder_4.Symbol = gClass.string_11;
				gClass.fxorder_4.Volume = gClass.double_1;
				gClass.fxorder_4.FillPrice = gClass.double_13;
				gClass.fxorder_4.Status = ordStatus.FILLED;
				gClass.dealStatus_0 = DealStatus.CLOSED_DEAL;
			}
			if (gClass.string_15 != string.Empty)
			{
				gClass.fxorder_5 = new FXOrder();
				gClass.fxorder_5.ExchangeOrderId = gClass.string_15;
				if (gClass.string_9 == Class439.smethod_0(-435416937))
				{
					gClass.fxorder_5.Side = ordSide.BUY;
				}
				else
				{
					gClass.fxorder_5.Side = ordSide.SELL;
				}
				gClass.fxorder_5.Symbol = gClass.string_12;
				gClass.fxorder_5.Volume = gClass.double_2;
				gClass.fxorder_5.FillPrice = gClass.double_14;
				gClass.fxorder_5.Status = ordStatus.FILLED;
				gClass.dealStatus_0 = DealStatus.CLOSED_DEAL;
			}
			if (gClass.ring_0 != null)
			{
				Add(gClass);
			}
		}
	}
}
