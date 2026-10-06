using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAAS.Strategies.BrightDuo;
using DAAS.Strategies.BrightTrio;
using DAAS.Strategies.Hedge;
using DAAS.Strategies.Lock;
using DAAS.Strategies.OneLeg;
using DAAS.Strategies.OneLegMartingale;
using DAAS.Strategies.Statistical;
using DAAS.Strategies.Triangular;
using FXCommonObjects;
using ns0;

public sealed class GForm16 : Form
{
	private sealed class Class267
	{
		public string string_0;

		internal bool method_0(object object_0)
		{
			return GClass10.smethod_0(object_0).label == string_0;
		}
	}

	[Serializable]
	private sealed class Class268
	{
		public static readonly Class268 class268_0 = new Class268();

		public static Comparison<FXSession> comparison_0;

		internal int method_0(FXSession fxsession_0, FXSession fxsession_1)
		{
			return fxsession_0.SessionName.CompareTo(fxsession_1.SessionName);
		}
	}

	private sealed class Class269
	{
		public object object_0;

		internal void method_0()
		{
			GClass10.smethod_0(object_0).CloseAllPositions();
		}

		internal void method_1()
		{
			GClass10.smethod_0(object_0).CloseAllPositions();
		}
	}

	private List<object> list_0;

	private GClass57 gclass57_0;

	private List<GClass91> list_1;

	private List<FXSession> list_2;

	private List<string> list_3 = new List<string>();

	private string string_0;

	private string string_1;

	private string string_2;

	private double double_0;

	private double double_1;

	private double double_2;

	private double double_3 = 90.0;

	private StringFormat stringFormat_0 = new StringFormat();

	private GClass18 gclass18_0 = new GClass18();

	private bool bool_0;

	private string string_3 = Class439.smethod_0(-435301673);

	private List<FXSession> list_4 = new List<FXSession>();

	private string string_4 = Class439.smethod_0(-435380482);

	private string string_5 = Class439.smethod_0(-435380482);

	private IContainer icontainer_0;

	private System.Windows.Forms.Timer timer_0;

	private TabControl tabControl_0;

	private TabPage tabPage_0;

	public DataGridView dataGridView_0;

	private TabPage tabPage_1;

	private ListBox listBox_0;

	private ContextMenuStrip contextMenuStrip_0;

	private ToolStripMenuItem toolStripMenuItem_0;

	private ToolStripMenuItem toolStripMenuItem_1;

	private ToolStripMenuItem toolStripMenuItem_2;

	private ToolStripMenuItem toolStripMenuItem_3;

	private Label label_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_4;

	private DataGridViewComboBoxColumn dataGridViewComboBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_5;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_6;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_7;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_8;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_9;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_10;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_11;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_12;

	private DataGridViewButtonColumn dataGridViewButtonColumn_0;

	public GForm16(List<object> list_5, List<FXSession> list_6, List<GClass91> list_7, GClass57 gclass57_1)
	{
		list_0 = list_5;
		list_2 = list_6;
		gclass57_0 = gclass57_1;
		list_1 = list_7;
		method_9();
		method_3();
		GClass30.smethod_10(dataGridView_0);
		int num = list_1.FindIndex(method_10);
		if (num == -1)
		{
			GClass91 gClass = new GClass91();
			gClass.method_6(string_3);
			gClass.method_26(5000.0);
			gClass.method_28(5000.0);
			list_1.Add(gClass);
		}
		else if (num != list_1.Count - 1)
		{
			list_1.smethod_0(num, list_1.Count - 1);
		}
		for (int num2 = list_1.Count - 1; num2 >= 0; num2--)
		{
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			object[] values = list_1[num2].method_31();
			rows.Insert(0, values);
		}
		GClass30.smethod_13(Class439.smethod_0(-435301698), list_3, Class439.smethod_0(-435360175));
		timer_0.Enabled = true;
		stringFormat_0.LineAlignment = StringAlignment.Center;
		stringFormat_0.Alignment = StringAlignment.Center;
	}

	private void method_0(FXSession fxsession_0)
	{
		if (fxsession_0 != null && !list_4.Contains(fxsession_0))
		{
			list_4.Add(fxsession_0);
		}
	}

	public double method_1()
	{
		double num = 0.0;
		list_4.Clear();
		for (int i = 0; i < list_1.Count - 1; i++)
		{
			if (!list_1[i].method_3())
			{
				continue;
			}
			object obj = method_5(list_1[i].method_5());
			if (obj != null)
			{
				OneLegStrategy oneLegStrategy = obj as OneLegStrategy;
				LockStrategy lockStrategy = obj as LockStrategy;
				OneLegRCStrategy oneLegRCStrategy = obj as OneLegRCStrategy;
				CryptoLockStrategy cryptoLockStrategy = obj as CryptoLockStrategy;
				HedgeStrategy hedgeStrategy = obj as HedgeStrategy;
				TriangularStrategy triangularStrategy = obj as TriangularStrategy;
				StatisticalStrategy statisticalStrategy = obj as StatisticalStrategy;
				BrightTrioStrategy brightTrioStrategy = obj as BrightTrioStrategy;
				BrightDuoStrategy brightDuoStrategy = obj as BrightDuoStrategy;
				if (oneLegStrategy != null)
				{
					method_0(oneLegStrategy.SlowSession);
				}
				if (oneLegRCStrategy != null)
				{
					method_0(oneLegRCStrategy.SlowSession);
				}
				if (lockStrategy != null)
				{
					method_0(lockStrategy.SlowSession1);
					method_0(lockStrategy.SlowSession2);
				}
				if (cryptoLockStrategy != null)
				{
					method_0(cryptoLockStrategy.SlowSession1);
					method_0(cryptoLockStrategy.SlowSession2);
				}
				if (hedgeStrategy != null)
				{
					method_0(hedgeStrategy.FXSession1);
					method_0(hedgeStrategy.FXSession2);
				}
				if (triangularStrategy != null)
				{
					method_0(triangularStrategy.SlowSession1);
					method_0(triangularStrategy.SlowSession2);
					method_0(triangularStrategy.SlowSession3);
				}
				if (statisticalStrategy != null)
				{
					method_0(statisticalStrategy.SlowSession1);
					method_0(statisticalStrategy.SlowSession2);
				}
				if (brightTrioStrategy != null)
				{
					method_0(brightTrioStrategy.SlowSession1);
					method_0(brightTrioStrategy.SlowSession2);
					method_0(brightTrioStrategy.SlowSession3);
				}
				if (brightDuoStrategy != null)
				{
					method_0(brightDuoStrategy.SlowSession1);
					method_0(brightDuoStrategy.SlowSession2);
				}
			}
		}
		if (list_4.Count > 0)
		{
			string_4 = string.Empty;
			string_5 = string.Empty;
		}
		list_4.Sort(Class268.class268_0.method_0);
		foreach (FXSession item in list_4)
		{
			try
			{
				if (item != null)
				{
					double equity = (item.QuotesSession as GInterface0).GetEquity();
					num += equity;
					string_4 = string_4 + equity.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435388342);
				}
			}
			catch
			{
			}
		}
		foreach (FXSession item2 in list_4)
		{
			try
			{
				if (item2 != null)
				{
					double equity2 = (item2.QuotesSession as GInterface0).GetEquity();
					string_5 = string_5 + (100.0 * equity2 / num).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435301757);
				}
			}
			catch
			{
			}
		}
		return num;
	}

	public void method_2(string string_6)
	{
		try
		{
			string text = DateTime.Now.ToString(Class439.smethod_0(-435387385));
			list_3.Insert(0, text + Class439.smethod_0(-435406247) + string_6);
		}
		catch
		{
		}
	}

	private void method_3()
	{
	}

	private void GForm16_Load(object sender, EventArgs e)
	{
	}

	public void method_4(object object_0)
	{
		int num = 0;
		while (true)
		{
			if (num < dataGridView_0.Rows.Count)
			{
				if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_0.DisplayIndex].Value.ToString() == (object_0 as GInterface3).label)
				{
					break;
				}
				num++;
				continue;
			}
			GClass91 gClass = new GClass91();
			gClass.method_6((object_0 as GInterface3).label);
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			int rowIndex = Math.Max(list_1.Count - 2, 0);
			object[] values = gClass.method_31();
			rows.Insert(rowIndex, values);
			list_1.Insert(Math.Max(list_1.Count - 2, 0), gClass);
			return;
		}
		MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435301736)) + Class439.smethod_0(-435368045), gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private object method_5(string string_6)
	{
		Class267 @class = new Class267();
		@class.string_0 = string_6;
		return list_0.FirstOrDefault(@class.method_0);
	}

	private void dataGridView_0_CellValidated(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dataGridView_0_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex >= dataGridViewTextBoxColumn_5.DisplayIndex)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		int num = rowIndex;
		if (num >= list_1.Count || num < 0)
		{
			return;
		}
		try
		{
			if (columnIndex == dataGridViewTextBoxColumn_1.DisplayIndex)
			{
				list_1[num].method_26(double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString()));
				list_1[num].method_10(list_1[num].method_13() - list_1[num].method_25());
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Value = list_1[num].method_9().ToString(Class439.smethod_0(-435391441));
			}
			if (columnIndex == dataGridViewTextBoxColumn_2.DisplayIndex)
			{
				list_1[num].method_28(double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString()));
				list_1[num].method_12(list_1[num].method_13() + list_1[num].method_27());
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Value = list_1[num].method_11().ToString(Class439.smethod_0(-435391441));
			}
			if (columnIndex == dataGridViewTextBoxColumn_3.DisplayIndex)
			{
				list_1[num].method_20(double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString()));
			}
			if (columnIndex == dataGridViewTextBoxColumn_4.DisplayIndex)
			{
				list_1[num].method_22(double.Parse(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString()));
			}
			if (columnIndex == dataGridViewComboBoxColumn_0.DisplayIndex)
			{
				list_1[num].method_24(dataGridView_0.Rows[rowIndex].Cells[columnIndex].Value.ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435368049)) + Class439.smethod_0(-435406247) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void method_6()
	{
		int index = list_1.Count - 1;
		list_1[index].method_14(0.0);
		list_1[index].method_8(0.0);
		list_1[index].method_10(0.0);
		list_1[index].method_12(0.0);
		list_1[index].double_9 = 0.0;
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_9.DisplayIndex].Value = Class439.smethod_0(-435364124);
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_8.DisplayIndex].Value = Class439.smethod_0(-435364124);
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Value = Class439.smethod_0(-435364124);
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Value = Class439.smethod_0(-435364124);
		dataGridView_0.Rows[index].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Value = Class439.smethod_0(-435364124);
		method_2(Class439.smethod_0(-435301738) + string_3 + Class439.smethod_0(-435407579));
		dataGridView_0.Rows[index].Cells[dataGridViewButtonColumn_0.DisplayIndex].Value = Class439.smethod_0(-435301684);
		list_1[index].method_4(bool_2: false);
	}

	private void dataGridView_0_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		_ = e.ColumnIndex;
		if (e.ColumnIndex != dataGridViewButtonColumn_0.DisplayIndex)
		{
			return;
		}
		int rowIndex = e.RowIndex;
		if (rowIndex < 0 || rowIndex == list_1.Count)
		{
			return;
		}
		try
		{
			object obj = method_5(dataGridView_0.Rows[rowIndex].Cells[dataGridViewTextBoxColumn_0.DisplayIndex].Value.ToString());
			if (obj != null)
			{
				if (e.ColumnIndex == dataGridViewButtonColumn_0.DisplayIndex && dataGridView_0.Rows[rowIndex].Cells[dataGridViewButtonColumn_0.DisplayIndex].Value.ToString() == Class439.smethod_0(-435301684))
				{
					list_1[rowIndex].method_14(GClass10.smethod_0(obj).getCurrentPnL());
					list_1[rowIndex].method_8(GClass10.smethod_0(obj).GetTotalEquity());
					if (list_1[rowIndex].method_25() != 0.0)
					{
						list_1[rowIndex].method_10(GClass10.smethod_0(obj).getCurrentPnL() - list_1[rowIndex].method_25());
					}
					if (list_1[rowIndex].method_27() != 0.0)
					{
						list_1[rowIndex].method_12(GClass10.smethod_0(obj).getCurrentPnL() + list_1[rowIndex].method_27());
					}
					method_2(Class439.smethod_0(-435301769) + list_1[rowIndex].method_5() + Class439.smethod_0(-435301804) + list_1[rowIndex].method_13().ToString(Class439.smethod_0(-435391441)));
					dataGridView_0.Rows[rowIndex].Cells[dataGridViewButtonColumn_0.DisplayIndex].Value = Class439.smethod_0(-435301672);
					list_1[rowIndex].method_4(bool_2: true);
				}
				else if (e.ColumnIndex == dataGridViewButtonColumn_0.DisplayIndex && dataGridView_0.Rows[rowIndex].Cells[dataGridViewButtonColumn_0.DisplayIndex].Value.ToString() == Class439.smethod_0(-435301672) && (!list_1.Last().method_3() || MessageBox.Show(Class439.smethod_0(-435301831), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes))
				{
					list_1[rowIndex].method_14(0.0);
					list_1[rowIndex].method_8(0.0);
					list_1[rowIndex].method_10(0.0);
					list_1[rowIndex].method_12(0.0);
					list_1[rowIndex].double_9 = 0.0;
					method_2(Class439.smethod_0(-435301738) + list_1[rowIndex].method_5());
					dataGridView_0.Rows[rowIndex].Cells[dataGridViewButtonColumn_0.DisplayIndex].Value = Class439.smethod_0(-435301684);
					list_1[rowIndex].method_4(bool_2: false);
					method_6();
				}
			}
			else if (rowIndex == list_1.Count - 1)
			{
				if (e.ColumnIndex == dataGridViewButtonColumn_0.DisplayIndex && dataGridView_0.Rows[rowIndex].Cells[dataGridViewButtonColumn_0.DisplayIndex].Value.ToString() == Class439.smethod_0(-435301684))
				{
					list_1[rowIndex].method_14(double_1);
					list_1[rowIndex].method_8(method_1());
					list_1[rowIndex].method_10(double_1 - list_1[rowIndex].method_25());
					list_1[rowIndex].method_12(double_1 + list_1[rowIndex].method_27());
					method_2(Class439.smethod_0(-435301769) + string_3 + Class439.smethod_0(-435301804) + list_1[rowIndex].method_13().ToString(Class439.smethod_0(-435391441)));
					dataGridView_0.Rows[rowIndex].Cells[dataGridViewButtonColumn_0.DisplayIndex].Value = Class439.smethod_0(-435301672);
					list_1[rowIndex].method_4(bool_2: true);
				}
				else if (e.ColumnIndex == dataGridViewButtonColumn_0.DisplayIndex && dataGridView_0.Rows[rowIndex].Cells[dataGridViewButtonColumn_0.DisplayIndex].Value.ToString() == Class439.smethod_0(-435301672))
				{
					method_6();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		bool flag = sender == toolStripMenuItem_0;
		for (int i = 0; i < dataGridView_0.RowCount - 1; i++)
		{
			dataGridView_0.Rows[i].Cells[0].Value = flag;
		}
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		if (dataGridView_0.SelectedRows.Count == 0)
		{
			return;
		}
		int index = dataGridView_0.SelectedRows[0].Index;
		if (index == list_1.Count - 1 || MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356187)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		try
		{
			dataGridView_0.Rows.RemoveAt(index);
			list_1.RemoveAt(index);
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435356174)) + Class439.smethod_0(-435356213) + gclass57_0.method_3(Class439.smethod_0(-435357058)) + Class439.smethod_0(-435406277) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void toolStripMenuItem_3_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435300911)), gclass57_0.method_3(Class439.smethod_0(-435356978)), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
		{
			return;
		}
		try
		{
			if (dataGridView_0.SelectedRows.Count == 0)
			{
				return;
			}
			int index = dataGridView_0.SelectedRows[0].Index;
			object obj = method_5(list_1[index].method_5());
			if (!(list_1[index].method_5() == string_3))
			{
				if (obj == null)
				{
					throw new Exception(Class439.smethod_0(-435300945));
				}
				GClass10.smethod_0(obj).PnL = 0.0;
				list_1[index].method_10(GClass10.smethod_0(obj).getCurrentPnL() - list_1[index].method_25());
				list_1[index].method_12(GClass10.smethod_0(obj).getCurrentPnL() + list_1[index].method_27());
				method_2(Class439.smethod_0(-435300939) + list_1[index].method_5() + Class439.smethod_0(-435300961) + list_1[index].method_9().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435301019) + list_1[index].method_11().ToString(Class439.smethod_0(-435391441)));
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(gclass57_0.method_3(Class439.smethod_0(-435301007)) + Class439.smethod_0(-435393553) + ex.Message, gclass57_0.method_3(Class439.smethod_0(-435357058)), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void dataGridView_0_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
	{
		if (e.ColumnIndex == dataGridViewButtonColumn_0.DisplayIndex && string.IsNullOrEmpty((string)e.FormattedValue))
		{
			e.PaintBackground(e.ClipBounds, cellsPaintSelectionBackground: true);
			e.Handled = true;
		}
		if (e.ColumnIndex != dataGridViewTextBoxColumn_7.DisplayIndex || e.RowIndex != dataGridView_0.Rows.Count - 1)
		{
			return;
		}
		Rectangle rect = new Rectangle(e.CellBounds.X + 1, e.CellBounds.Y + 1, e.CellBounds.Width - 4, e.CellBounds.Height - 4);
		Brush brush = new SolidBrush(dataGridView_0.GridColor);
		try
		{
			Brush brush2 = new SolidBrush(e.CellStyle.BackColor);
			try
			{
				Pen pen = new Pen(brush);
				try
				{
					e.Graphics.FillRectangle(brush2, e.CellBounds);
					e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right - 1, e.CellBounds.Bottom - 1);
					e.Graphics.DrawLine(pen, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
					e.Graphics.DrawRectangle(Pens.Black, rect);
					if (e.Value != null)
					{
						e.Graphics.DrawString((string)e.Value, e.CellStyle.Font, Brushes.Black, e.CellBounds, stringFormat_0);
					}
					e.Handled = true;
				}
				finally
				{
					((IDisposable)pen).Dispose();
				}
			}
			finally
			{
				((IDisposable)brush2).Dispose();
			}
		}
		finally
		{
			((IDisposable)brush).Dispose();
		}
	}

	private void contextMenuStrip_0_Opening(object sender, CancelEventArgs e)
	{
	}

	private void GForm16_FormClosed(object sender, FormClosedEventArgs e)
	{
		GClass30.smethod_12(Class439.smethod_0(-435301698), list_3, Class439.smethod_0(-435360175), bool_0: true);
	}

	private void GForm16_ResizeEnd(object sender, EventArgs e)
	{
		label_0.Top = dataGridView_0.Height - label_0.Height - 5;
	}

	private void method_7()
	{
		Task.Run((Action)method_11);
	}

	private void method_8()
	{
		double_1 = 0.0;
		double_2 = 0.0;
		int num = 0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		bool_0 = false;
		for (num = 0; num < list_1.Count - 1; num++)
		{
			Class269 @class = new Class269();
			if (!list_1[num].method_3())
			{
				continue;
			}
			@class.object_0 = method_5(list_1[num].method_5());
			if (@class.object_0 == null)
			{
				continue;
			}
			if (!GClass10.smethod_0(@class.object_0).AllConnected())
			{
				bool_0 = true;
				continue;
			}
			double currentPnL = GClass10.smethod_0(@class.object_0).getCurrentPnL();
			num4 = currentPnL - list_1[num].method_13();
			double_1 += currentPnL;
			double_2 += list_1[num].method_13();
			if (list_1[num].method_25() != 0.0 && currentPnL < list_1[num].method_9())
			{
				method_2(Class439.smethod_0(-435373624) + list_1[num].method_5() + Class439.smethod_0(-435301041) + list_1[num].method_9().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435301038) + currentPnL.ToString(Class439.smethod_0(-435391441)));
				Task.Run((Action)@class.method_0);
				GClass10.smethod_0(@class.object_0).enabled = false;
				list_1[num].method_4(bool_2: false);
			}
			if (list_1[num].method_27() != 0.0 && currentPnL > list_1[num].method_11())
			{
				method_2(Class439.smethod_0(-435373624) + list_1[num].method_5() + Class439.smethod_0(-435301087) + list_1[num].method_11().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435301038) + currentPnL.ToString(Class439.smethod_0(-435391441)));
				Task.Run((Action)@class.method_1);
				GClass10.smethod_0(@class.object_0).enabled = false;
				list_1[num].method_4(bool_2: false);
			}
			num2 = list_1[num].method_19();
			num3 = list_1[num].method_21();
			if (list_1[num].method_23() == Class439.smethod_0(-435355256))
			{
				num3 = num4 * num3 / 100.0;
			}
			if (list_1[num].method_9() != 0.0 && num3 > 0.0 && num4 >= num2 && num4 > list_1[num].double_9 + 1.0 && list_1[num].method_9() < num4 - num3)
			{
				list_1[num].method_10(num4 - num3);
				list_1[num].double_9 = num4;
				method_2(Class439.smethod_0(-435373624) + list_1[num].method_5() + Class439.smethod_0(-435301110) + list_1[num].method_9().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435319123) + num4);
			}
		}
		num = list_1.Count - 1;
		if (list_1[num].method_13() != 0.0)
		{
			if (list_1[num].method_25() != 0.0 && double_1 < list_1[num].method_9())
			{
				method_2(Class439.smethod_0(-435373624) + list_1[num].method_5() + Class439.smethod_0(-435301041) + list_1[num].method_9().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435301038) + double_1.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435301142));
				list_1[num].method_4(bool_2: false);
				method_7();
			}
			if (list_1[num].method_27() != 0.0 && double_1 > list_1[num].method_11())
			{
				method_2(Class439.smethod_0(-435373624) + list_1[num].method_5() + Class439.smethod_0(-435301087) + list_1[num].method_11().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435301038) + double_1.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435301142));
				list_1[num].method_4(bool_2: false);
				method_7();
			}
			num2 = list_1[num].method_19();
			num3 = list_1[num].method_21();
			if (list_1[num].method_23() == Class439.smethod_0(-435355256))
			{
				num3 = num4 * num3 / 100.0;
			}
			if (list_1[num].method_9() != 0.0 && num3 > 0.0 && num4 >= num2 && num4 > list_1[num].double_9 + 1.0 && list_1[num].method_9() < num4 - num3)
			{
				list_1[num].method_10(num4 - num3);
				list_1[num].double_9 = num4;
				method_2(Class439.smethod_0(-435373624) + list_1[num].method_5() + Class439.smethod_0(-435301110) + list_1[num].method_9().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435319123) + num4);
			}
		}
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		method_8();
		label_0.Visible = bool_0;
		int num = 0;
		for (num = 0; num < dataGridView_0.Rows.Count - 1; num++)
		{
			try
			{
				if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Value.ToString() != list_1[num].method_9().ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Value = list_1[num].method_9().ToString(Class439.smethod_0(-435391441));
				}
				if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Value.ToString() != list_1[num].method_11().ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Value = list_1[num].method_11().ToString(Class439.smethod_0(-435391441));
				}
				if (!list_1[num].method_3())
				{
					continue;
				}
				object obj = method_5(dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_0.DisplayIndex].Value.ToString());
				if (obj != null)
				{
					if (!GClass10.smethod_0(obj).AllConnected() && dataGridView_0.Rows[num].DefaultCellStyle.BackColor != Color.Red)
					{
						dataGridView_0.Rows[num].DefaultCellStyle.BackColor = Color.Red;
						dataGridView_0.Rows[num].DefaultCellStyle.SelectionBackColor = Color.Red;
					}
					else if (GClass10.smethod_0(obj).AllConnected() && dataGridView_0.Rows[num].DefaultCellStyle.BackColor == Color.Red)
					{
						dataGridView_0.Rows[num].DefaultCellStyle.BackColor = Color.White;
						dataGridView_0.Rows[num].DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 255, 192);
					}
					double_0 = GClass10.smethod_0(obj).getCurrentPnL();
					string_0 = GClass10.smethod_0(obj).GetTotalEquity().ToString(Class439.smethod_0(-435391441));
					string_1 = GClass10.smethod_0(obj).getEquityPerBroker();
					string_2 = GClass10.smethod_0(obj).getEquityPercentPerBroker();
					if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_9.DisplayIndex].Value.ToString() != list_1[num].method_7().ToString(Class439.smethod_0(-435391441)))
					{
						dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_9.DisplayIndex].Value = list_1[num].method_7().ToString(Class439.smethod_0(-435391441));
					}
					if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_10.DisplayIndex].Value.ToString() != string_0)
					{
						dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_10.DisplayIndex].Value = string_0;
					}
					if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Value.ToString() != string_1)
					{
						dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Value = string_1;
					}
					if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_12.DisplayIndex].Value.ToString() != string_2)
					{
						dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_12.DisplayIndex].Value = string_2;
					}
					if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_8.DisplayIndex].Value.ToString() != list_1[num].method_13().ToString(Class439.smethod_0(-435391441)))
					{
						dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_8.DisplayIndex].Value = list_1[num].method_13().ToString(Class439.smethod_0(-435391441));
					}
					if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Value.ToString() != double_0.ToString(Class439.smethod_0(-435391441)))
					{
						dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Value = double_0.ToString(Class439.smethod_0(-435391441));
					}
					if (double_0 > list_1[num].method_11() * double_3 / 100.0 && dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Style.BackColor != Color.LightGreen)
					{
						dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Style.BackColor = Color.LightGreen;
						dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Style.SelectionBackColor = Color.LightGreen;
					}
					if (double_0 < list_1[num].method_9() * double_3 / 100.0 && dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Style.BackColor != Color.LightPink)
					{
						dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Style.BackColor = Color.LightPink;
						dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Style.SelectionBackColor = Color.LightPink;
					}
				}
			}
			catch
			{
			}
		}
		if (list_3.Count > 1000)
		{
			Task.Factory.StartNew(method_12);
		}
		GClass30.smethod_11(listBox_0, list_3);
		if (bool_0)
		{
			return;
		}
		num = dataGridView_0.Rows.Count - 1;
		try
		{
			double_0 = double_1;
			string_0 = method_1().ToString(Class439.smethod_0(-435391441));
			string_1 = string_4;
			string_2 = string_5;
			if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Value.ToString() != double_0.ToString(Class439.smethod_0(-435391441)))
			{
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_7.DisplayIndex].Value = double_0.ToString(Class439.smethod_0(-435391441));
			}
			if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_10.DisplayIndex].Value.ToString() != string_0)
			{
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_10.DisplayIndex].Value = string_0;
			}
			if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Value.ToString() != string_1)
			{
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_11.DisplayIndex].Value = string_1;
			}
			if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_12.DisplayIndex].Value.ToString() != string_2)
			{
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_12.DisplayIndex].Value = string_2;
			}
			if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_8.DisplayIndex].Value.ToString() != list_1[num].method_13().ToString(Class439.smethod_0(-435391441)))
			{
				dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_8.DisplayIndex].Value = list_1[num].method_13().ToString(Class439.smethod_0(-435391441));
			}
			if (list_1[num].method_3())
			{
				if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Value.ToString() != list_1[num].method_9().ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Value = list_1[num].method_9().ToString(Class439.smethod_0(-435391441));
				}
				if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Value.ToString() != list_1[num].method_11().ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Value = list_1[num].method_11().ToString(Class439.smethod_0(-435391441));
				}
				if (dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_9.DisplayIndex].Value.ToString() != list_1[num].method_7().ToString(Class439.smethod_0(-435391441)))
				{
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_9.DisplayIndex].Value = list_1[num].method_7().ToString(Class439.smethod_0(-435391441));
				}
				if (double_0 > list_1[num].method_11() * double_3 / 100.0 && dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Style.BackColor != Color.LightGreen)
				{
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Style.BackColor = Color.LightGreen;
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_6.DisplayIndex].Style.SelectionBackColor = Color.LightGreen;
				}
				if (double_0 < list_1[num].method_9() * double_3 / 100.0 && dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Style.BackColor != Color.LightPink)
				{
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Style.BackColor = Color.LightPink;
					dataGridView_0.Rows[num].Cells[dataGridViewTextBoxColumn_5.DisplayIndex].Style.SelectionBackColor = Color.LightPink;
				}
			}
		}
		catch
		{
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_9()
	{
		icontainer_0 = new Container();
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		timer_0 = new System.Windows.Forms.Timer(icontainer_0);
		tabControl_0 = new TabControl();
		tabPage_0 = new TabPage();
		label_0 = new Label();
		dataGridView_0 = new DataGridView();
		contextMenuStrip_0 = new ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new ToolStripMenuItem();
		toolStripMenuItem_1 = new ToolStripMenuItem();
		toolStripMenuItem_2 = new ToolStripMenuItem();
		toolStripMenuItem_3 = new ToolStripMenuItem();
		tabPage_1 = new TabPage();
		listBox_0 = new ListBox();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_3 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_4 = new DataGridViewTextBoxColumn();
		dataGridViewComboBoxColumn_0 = new DataGridViewComboBoxColumn();
		dataGridViewTextBoxColumn_5 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_6 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_7 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_8 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_9 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_10 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_11 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_12 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn_0 = new DataGridViewButtonColumn();
		tabControl_0.SuspendLayout();
		tabPage_0.SuspendLayout();
		((ISupportInitialize)dataGridView_0).BeginInit();
		contextMenuStrip_0.SuspendLayout();
		tabPage_1.SuspendLayout();
		SuspendLayout();
		timer_0.Interval = 1000;
		timer_0.Tick += timer_0_Tick;
		tabControl_0.Alignment = TabAlignment.Bottom;
		tabControl_0.Controls.Add(tabPage_0);
		tabControl_0.Controls.Add(tabPage_1);
		tabControl_0.Dock = DockStyle.Fill;
		tabControl_0.Location = new Point(0, 0);
		tabControl_0.Name = Class439.smethod_0(-435342693);
		tabControl_0.SelectedIndex = 0;
		tabControl_0.Size = new Size(1509, 443);
		tabControl_0.TabIndex = 7;
		tabPage_0.Controls.Add(label_0);
		tabPage_0.Controls.Add(dataGridView_0);
		tabPage_0.Location = new Point(4, 4);
		tabPage_0.Name = Class439.smethod_0(-435301193);
		tabPage_0.Padding = new Padding(3);
		tabPage_0.Size = new Size(1501, 417);
		tabPage_0.TabIndex = 0;
		tabPage_0.Text = Class439.smethod_0(-435301242);
		tabPage_0.UseVisualStyleBackColor = true;
		label_0.AutoSize = true;
		label_0.Font = new Font(Class439.smethod_0(-435412168), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 204);
		label_0.ForeColor = Color.Red;
		label_0.Location = new Point(6, 395);
		label_0.Name = Class439.smethod_0(-435301232);
		label_0.Size = new Size(723, 16);
		label_0.TabIndex = 8;
		label_0.Text = Class439.smethod_0(-435301279);
		label_0.Visible = false;
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4, dataGridViewComboBoxColumn_0, dataGridViewTextBoxColumn_5, dataGridViewTextBoxColumn_6, dataGridViewTextBoxColumn_7, dataGridViewTextBoxColumn_8, dataGridViewTextBoxColumn_9, dataGridViewTextBoxColumn_10, dataGridViewTextBoxColumn_11, dataGridViewTextBoxColumn_12, dataGridViewButtonColumn_0);
		dataGridView_0.ContextMenuStrip = contextMenuStrip_0;
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = SystemColors.Window;
		dataGridViewCellStyle.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle.SelectionBackColor = Color.FromArgb(255, 255, 192);
		dataGridViewCellStyle.SelectionForeColor = SystemColors.ControlText;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.False;
		dataGridView_0.DefaultCellStyle = dataGridViewCellStyle;
		dataGridView_0.Dock = DockStyle.Fill;
		dataGridView_0.GridColor = SystemColors.ButtonHighlight;
		dataGridView_0.Location = new Point(3, 3);
		dataGridView_0.MultiSelect = false;
		dataGridView_0.Name = Class439.smethod_0(-435361905);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.ShowCellToolTips = false;
		dataGridView_0.Size = new Size(1495, 411);
		dataGridView_0.TabIndex = 7;
		dataGridView_0.CellContentClick += dataGridView_0_CellContentClick;
		dataGridView_0.CellPainting += dataGridView_0_CellPainting;
		dataGridView_0.CellValidated += dataGridView_0_CellValidated;
		dataGridView_0.CellValueChanged += dataGridView_0_CellValueChanged;
		contextMenuStrip_0.Items.AddRange(new ToolStripItem[4] { toolStripMenuItem_0, toolStripMenuItem_1, toolStripMenuItem_2, toolStripMenuItem_3 });
		contextMenuStrip_0.Name = Class439.smethod_0(-435386982);
		contextMenuStrip_0.Size = new Size(128, 92);
		contextMenuStrip_0.Opening += contextMenuStrip_0_Opening;
		toolStripMenuItem_0.Name = Class439.smethod_0(-435342458);
		toolStripMenuItem_0.Size = new Size(127, 22);
		toolStripMenuItem_0.Text = Class439.smethod_0(-435342489);
		toolStripMenuItem_0.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_1.Name = Class439.smethod_0(-435342476);
		toolStripMenuItem_1.Size = new Size(127, 22);
		toolStripMenuItem_1.Text = Class439.smethod_0(-435342550);
		toolStripMenuItem_1.Click += toolStripMenuItem_1_Click;
		toolStripMenuItem_2.Name = Class439.smethod_0(-435355980);
		toolStripMenuItem_2.Size = new Size(127, 22);
		toolStripMenuItem_2.Text = Class439.smethod_0(-435342236);
		toolStripMenuItem_2.Click += toolStripMenuItem_2_Click;
		toolStripMenuItem_3.Name = Class439.smethod_0(-435301347);
		toolStripMenuItem_3.Size = new Size(127, 22);
		toolStripMenuItem_3.Text = Class439.smethod_0(-435300355);
		toolStripMenuItem_3.Click += toolStripMenuItem_3_Click;
		tabPage_1.Controls.Add(listBox_0);
		tabPage_1.Location = new Point(4, 4);
		tabPage_1.Name = Class439.smethod_0(-435300403);
		tabPage_1.Padding = new Padding(3);
		tabPage_1.Size = new Size(1563, 417);
		tabPage_1.TabIndex = 1;
		tabPage_1.Text = Class439.smethod_0(-435347372);
		tabPage_1.UseVisualStyleBackColor = true;
		listBox_0.Dock = DockStyle.Fill;
		listBox_0.FormattingEnabled = true;
		listBox_0.Location = new Point(3, 3);
		listBox_0.Name = Class439.smethod_0(-435347421);
		listBox_0.Size = new Size(1557, 411);
		listBox_0.TabIndex = 0;
		dataGridViewTextBoxColumn_0.Frozen = true;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435300388);
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435339778);
		dataGridViewTextBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_0.Width = 300;
		dataGridViewTextBoxColumn_1.Frozen = true;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435300433);
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435354288);
		dataGridViewTextBoxColumn_1.ToolTipText = Class439.smethod_0(-435342036);
		dataGridViewTextBoxColumn_1.Width = 50;
		dataGridViewTextBoxColumn_2.Frozen = true;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435300424);
		dataGridViewTextBoxColumn_2.MinimumWidth = 20;
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435354321);
		dataGridViewTextBoxColumn_2.Width = 50;
		dataGridViewTextBoxColumn_3.Frozen = true;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435292405);
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435354409);
		dataGridViewTextBoxColumn_3.Width = 50;
		dataGridViewTextBoxColumn_4.Frozen = true;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435354520);
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435354499);
		dataGridViewTextBoxColumn_4.Width = 50;
		dataGridViewComboBoxColumn_0.Frozen = true;
		dataGridViewComboBoxColumn_0.HeaderText = Class439.smethod_0(-435354534);
		dataGridViewComboBoxColumn_0.Items.AddRange(Class439.smethod_0(-435417848), Class439.smethod_0(-435355256));
		dataGridViewComboBoxColumn_0.Name = Class439.smethod_0(-435354584);
		dataGridViewComboBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewComboBoxColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewComboBoxColumn_0.Width = 71;
		dataGridViewTextBoxColumn_5.Frozen = true;
		dataGridViewTextBoxColumn_5.HeaderText = Class439.smethod_0(-435300427);
		dataGridViewTextBoxColumn_5.Name = Class439.smethod_0(-435300455);
		dataGridViewTextBoxColumn_5.ReadOnly = true;
		dataGridViewTextBoxColumn_6.Frozen = true;
		dataGridViewTextBoxColumn_6.HeaderText = Class439.smethod_0(-435300497);
		dataGridViewTextBoxColumn_6.Name = Class439.smethod_0(-435300496);
		dataGridViewTextBoxColumn_6.ReadOnly = true;
		dataGridViewTextBoxColumn_7.Frozen = true;
		dataGridViewTextBoxColumn_7.HeaderText = Class439.smethod_0(-435300538);
		dataGridViewTextBoxColumn_7.Name = Class439.smethod_0(-435300565);
		dataGridViewTextBoxColumn_8.Frozen = true;
		dataGridViewTextBoxColumn_8.HeaderText = Class439.smethod_0(-435300546);
		dataGridViewTextBoxColumn_8.Name = Class439.smethod_0(-435300605);
		dataGridViewTextBoxColumn_9.Frozen = true;
		dataGridViewTextBoxColumn_9.HeaderText = Class439.smethod_0(-435300586);
		dataGridViewTextBoxColumn_9.Name = Class439.smethod_0(-435300624);
		dataGridViewTextBoxColumn_9.ReadOnly = true;
		dataGridViewTextBoxColumn_10.Frozen = true;
		dataGridViewTextBoxColumn_10.HeaderText = Class439.smethod_0(-435300646);
		dataGridViewTextBoxColumn_10.Name = Class439.smethod_0(-435300700);
		dataGridViewTextBoxColumn_10.ReadOnly = true;
		dataGridViewTextBoxColumn_11.Frozen = true;
		dataGridViewTextBoxColumn_11.HeaderText = Class439.smethod_0(-435300722);
		dataGridViewTextBoxColumn_11.Name = Class439.smethod_0(-435300758);
		dataGridViewTextBoxColumn_11.ReadOnly = true;
		dataGridViewTextBoxColumn_12.Frozen = true;
		dataGridViewTextBoxColumn_12.HeaderText = Class439.smethod_0(-435300750);
		dataGridViewTextBoxColumn_12.Name = Class439.smethod_0(-435300782);
		dataGridViewTextBoxColumn_12.ReadOnly = true;
		dataGridViewButtonColumn_0.Frozen = true;
		dataGridViewButtonColumn_0.HeaderText = string.Empty;
		dataGridViewButtonColumn_0.Name = Class439.smethod_0(-435300803);
		dataGridViewButtonColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewButtonColumn_0.SortMode = DataGridViewColumnSortMode.Automatic;
		dataGridViewButtonColumn_0.Width = 60;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(1509, 443);
		base.Controls.Add(tabControl_0);
		base.MaximizeBox = false;
		base.Name = Class439.smethod_0(-435300861);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435299857);
		base.TopMost = true;
		base.FormClosed += GForm16_FormClosed;
		base.Load += GForm16_Load;
		base.ResizeEnd += GForm16_ResizeEnd;
		tabControl_0.ResumeLayout(performLayout: false);
		tabPage_0.ResumeLayout(performLayout: false);
		tabPage_0.PerformLayout();
		((ISupportInitialize)dataGridView_0).EndInit();
		contextMenuStrip_0.ResumeLayout(performLayout: false);
		tabPage_1.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}

	private bool method_10(GClass91 gclass91_0)
	{
		return gclass91_0.method_5() == string_3;
	}

	private void method_11()
	{
		for (int i = 0; i < list_1.Count - 1; i++)
		{
			if (list_1[i].method_3())
			{
				object obj = method_5(list_1[i].method_5());
				if (obj != null)
				{
					GClass10.smethod_0(obj).CloseAllPositions();
					GClass10.smethod_0(obj).enabled = false;
					list_1[i].method_4(bool_2: false);
					Thread.Sleep(500);
				}
			}
		}
	}

	private void method_12()
	{
		GClass30.smethod_12(Class439.smethod_0(-435301698), list_3, string.Empty, bool_0: true);
	}
}
