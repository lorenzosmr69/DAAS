using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using DAAS.Strategies;
using DAAS.Strategies.Statistical;

public sealed class GForm38 : Form
{
	[Serializable]
	private sealed class Class457
	{
		public static readonly Class457 class457_0 = new Class457();

		public static Func<DataPoint, double> func_0;

		public static Func<MqlRates, double> func_1;

		public static Func<MqlRates, double> func_2;

		internal double method_0(DataPoint dataPoint_0)
		{
			return dataPoint_0.XValue;
		}

		internal double method_1(MqlRates mqlRates_0)
		{
			return mqlRates_0.low;
		}

		internal double method_2(MqlRates mqlRates_0)
		{
			return mqlRates_0.high;
		}
	}

	private MT4HistIO mt4HistIO_0;

	private IContainer icontainer_0;

	private Panel panel_0;

	private Chart chart_0;

	public DataGridView dataGridView_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_4;

	public GForm38(MT4HistIO mt4HistIO_1)
	{
		method_1();
		mt4HistIO_0 = mt4HistIO_1;
		Text = Class439.smethod_0(-435293978) + mt4HistIO_0.symbolName;
		method_0();
	}

	private void method_0()
	{
		if (mt4HistIO_0.bars.Count == 0)
		{
			return;
		}
		_ = chart_0.Series[0];
		chart_0.DataSource = mt4HistIO_0.bars;
		ChartArea chartArea = chart_0.ChartAreas[0];
		chartArea.AxisX.ScaleView.Zoomable = true;
		chartArea.CursorX.AutoScroll = true;
		chartArea.CursorX.IsUserSelectionEnabled = true;
		chart_0.Series[Class439.smethod_0(-435294005)].XValueMember = Class439.smethod_0(-435389861);
		chart_0.Series[Class439.smethod_0(-435294005)].YValueMembers = Class439.smethod_0(-435294012);
		chart_0.DataBind();
		chart_0.Series[Class439.smethod_0(-435294005)].BorderColor = Color.Black;
		chart_0.Series[Class439.smethod_0(-435294005)].Color = Color.Black;
		chart_0.Series[Class439.smethod_0(-435294005)].CustomProperties = Class439.smethod_0(-435294047);
		chart_0.Series[Class439.smethod_0(-435294005)].XValueType = ChartValueType.DateTime;
		chart_0.Series[Class439.smethod_0(-435294005)].IsXValueIndexed = true;
		List<DataPoint> list = chart_0.Series[Class439.smethod_0(-435294005)].Points.OrderBy(Class457.class457_0.method_0).ToList();
		chart_0.Series[Class439.smethod_0(-435294005)].Points.Clear();
		foreach (DataPoint item in list)
		{
			chart_0.Series[Class439.smethod_0(-435294005)].Points.Add(item);
		}
		chart_0.Legends.Clear();
		chart_0.ChartAreas[0].AxisY.Minimum = ((IEnumerable<MqlRates>)mt4HistIO_0.bars).Min((Func<MqlRates, double>)Class457.class457_0.method_1);
		chart_0.ChartAreas[0].AxisY.Maximum = ((IEnumerable<MqlRates>)mt4HistIO_0.bars).Max((Func<MqlRates, double>)Class457.class457_0.method_2);
		chart_0.DataManipulator.IsStartFromFirst = true;
		chart_0.ChartAreas[0].AxisX.LabelStyle.Format = Class439.smethod_0(-435294062);
		chart_0.ChartAreas[0].AxisX.MajorGrid.IntervalType = DateTimeIntervalType.Hours;
		chart_0.ChartAreas[0].AxisX.MajorGrid.IntervalOffsetType = DateTimeIntervalType.Hours;
		chart_0.ChartAreas[0].AxisX.MajorGrid.Interval = 2.0;
		chart_0.ChartAreas[0].AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
		chart_0.ChartAreas[0].AxisX.Interval = 2.0;
		chart_0.Titles.Add(mt4HistIO_0.symbolName + Class439.smethod_0(-435294111));
		for (int i = 0; i < mt4HistIO_0.bars.Count; i++)
		{
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			object[] values = new string[5]
			{
				mt4HistIO_0.bars[i].time.ToString(Class439.smethod_0(-435294090)),
				mt4HistIO_0.bars[i].open.ToString(Class439.smethod_0(-435409133) + mt4HistIO_0.digits),
				mt4HistIO_0.bars[i].high.ToString(Class439.smethod_0(-435409133) + mt4HistIO_0.digits),
				mt4HistIO_0.bars[i].low.ToString(Class439.smethod_0(-435409133) + mt4HistIO_0.digits),
				mt4HistIO_0.bars[i].close.ToString(Class439.smethod_0(-435409133) + mt4HistIO_0.digits)
			};
			rows.Add(values);
		}
	}

	private void GForm38_Load(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_1()
	{
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		ChartArea chartArea = new ChartArea();
		Legend legend = new Legend();
		Series series = new Series();
		panel_0 = new Panel();
		dataGridView_0 = new DataGridView();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_3 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_4 = new DataGridViewTextBoxColumn();
		chart_0 = new Chart();
		panel_0.SuspendLayout();
		((ISupportInitialize)dataGridView_0).BeginInit();
		((ISupportInitialize)chart_0).BeginInit();
		SuspendLayout();
		panel_0.Controls.Add(dataGridView_0);
		panel_0.Dock = DockStyle.Left;
		panel_0.Location = new Point(0, 0);
		panel_0.Name = Class439.smethod_0(-435386940);
		panel_0.Size = new Size(350, 517);
		panel_0.TabIndex = 0;
		dataGridView_0.AllowUserToAddRows = false;
		dataGridView_0.AllowUserToDeleteRows = false;
		dataGridView_0.AllowUserToResizeRows = false;
		dataGridView_0.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView_0.Columns.AddRange(dataGridViewTextBoxColumn_0, dataGridViewTextBoxColumn_1, dataGridViewTextBoxColumn_2, dataGridViewTextBoxColumn_3, dataGridViewTextBoxColumn_4);
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = SystemColors.Window;
		dataGridViewCellStyle.Font = new Font(Class439.smethod_0(-435412168), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = DataGridViewTriState.False;
		dataGridView_0.DefaultCellStyle = dataGridViewCellStyle;
		dataGridView_0.Dock = DockStyle.Top;
		dataGridView_0.GridColor = SystemColors.ButtonHighlight;
		dataGridView_0.Location = new Point(0, 0);
		dataGridView_0.MultiSelect = false;
		dataGridView_0.Name = Class439.smethod_0(-435294116);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.ShowCellToolTips = false;
		dataGridView_0.Size = new Size(350, 475);
		dataGridView_0.TabIndex = 6;
		dataGridViewTextBoxColumn_0.Frozen = true;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435294170);
		dataGridViewTextBoxColumn_0.Width = 120;
		dataGridViewTextBoxColumn_1.Frozen = true;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435419458);
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435294157);
		dataGridViewTextBoxColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_1.Width = 50;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435294196);
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435294181);
		dataGridViewTextBoxColumn_2.Width = 50;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435294188);
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435293214);
		dataGridViewTextBoxColumn_3.Width = 50;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435336814);
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435293186);
		dataGridViewTextBoxColumn_4.Width = 50;
		chartArea.Name = Class439.smethod_0(-435293240);
		chart_0.ChartAreas.Add(chartArea);
		chart_0.Dock = DockStyle.Fill;
		legend.Name = Class439.smethod_0(-435293223);
		chart_0.Legends.Add(legend);
		chart_0.Location = new Point(350, 0);
		chart_0.Name = Class439.smethod_0(-435293269);
		series.ChartArea = Class439.smethod_0(-435293240);
		series.ChartType = SeriesChartType.Candlestick;
		series.Legend = Class439.smethod_0(-435293223);
		series.Name = Class439.smethod_0(-435294005);
		series.YValuesPerPoint = 4;
		chart_0.Series.Add(series);
		chart_0.Size = new Size(1080, 517);
		chart_0.TabIndex = 1;
		chart_0.Text = Class439.smethod_0(-435293262);
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(1430, 517);
		base.Controls.Add(chart_0);
		base.Controls.Add(panel_0);
		base.FormBorderStyle = FormBorderStyle.SizableToolWindow;
		base.Name = Class439.smethod_0(-435293297);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435293297);
		base.Load += GForm38_Load;
		panel_0.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_0).EndInit();
		((ISupportInitialize)chart_0).EndInit();
		ResumeLayout(performLayout: false);
	}
}
