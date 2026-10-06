using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using DAAS.Strategies.Statistical;

public sealed class GForm29 : Form
{
	[Serializable]
	private sealed class Class384
	{
		public static readonly Class384 class384_0 = new Class384();

		public static Func<double, bool> func_0;

		internal bool method_0(double double_0)
		{
			return double_0 != 0.0;
		}
	}

	private StatisticalPair statisticalPair_0;

	public bool bool_0;

	private IContainer icontainer_0;

	private Chart chart_0;

	private Panel panel_0;

	public DataGridView dataGridView_0;

	private Timer timer_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_4;

	public GForm29(StatisticalPair statisticalPair_1)
	{
		method_2();
		statisticalPair_0 = statisticalPair_1;
		if (statisticalPair_0.history1.bars.Count >= statisticalPair_0.CorrelationPeriod && statisticalPair_0.history2.bars.Count >= statisticalPair_0.CorrelationPeriod)
		{
			method_0();
			method_1();
			Text = Class439.smethod_0(-435293404) + statisticalPair_0.Name1 + Class439.smethod_0(-435369519) + statisticalPair_0.Name2;
			timer_0.Enabled = true;
		}
		else
		{
			MessageBox.Show(Class439.smethod_0(-435293291));
			bool_0 = true;
		}
	}

	private void method_0()
	{
		for (int i = 0; i < statisticalPair_0.CorrelationPeriod; i++)
		{
			DataGridViewRowCollection rows = dataGridView_0.Rows;
			object[] values = new string[5]
			{
				statisticalPair_0.history1.bars[i].time.ToString(Class439.smethod_0(-435294090)),
				statisticalPair_0.gd_SpreadMA[i].ToString(Class439.smethod_0(-435391441)),
				statisticalPair_0.gd_SpreadPlusSTD[i].ToString(Class439.smethod_0(-435391441)),
				statisticalPair_0.gd_SpreadMinusSTD[i].ToString(Class439.smethod_0(-435391441)),
				statisticalPair_0.gd_Spread[i].ToString(Class439.smethod_0(-435391441))
			};
			rows.Add(values);
		}
	}

	private void method_1()
	{
		ChartArea chartArea = chart_0.ChartAreas[0];
		chartArea.AxisX.ScaleView.Zoomable = true;
		chartArea.CursorX.AutoScroll = true;
		chartArea.CursorX.IsUserSelectionEnabled = true;
		for (int i = 0; i < chart_0.Series.Count; i++)
		{
			chart_0.Series[i].XValueType = ChartValueType.DateTime;
		}
		chart_0.ChartAreas[0].AxisX.LabelStyle.Format = Class439.smethod_0(-435294062);
		chart_0.ChartAreas[0].AxisX.MajorGrid.IntervalType = DateTimeIntervalType.Hours;
		try
		{
			chart_0.ChartAreas[0].AxisY.Minimum = statisticalPair_0.gd_SpreadMinusSTD.Where(Class384.class384_0.method_0).Min();
			chart_0.ChartAreas[0].AxisY.Maximum = statisticalPair_0.gd_SpreadPlusSTD.Max();
		}
		catch
		{
		}
		for (int j = 0; j < statisticalPair_0.CorrelationPeriod && statisticalPair_0.gd_SpreadMA[j] != 0.0; j++)
		{
			chart_0.Series[Class439.smethod_0(-435293433)].Points.AddXY(statisticalPair_0.history1.bars[j].time, statisticalPair_0.gd_SpreadMA[j]);
			chart_0.Series[Class439.smethod_0(-435335050)].Points.AddXY(statisticalPair_0.history1.bars[j].time, statisticalPair_0.gd_Spread[j]);
			chart_0.Series[Class439.smethod_0(-435293418)].Points.AddXY(statisticalPair_0.history1.bars[j].time, statisticalPair_0.gd_SpreadPlusSTD[j]);
			chart_0.Series[Class439.smethod_0(-435293446)].Points.AddXY(statisticalPair_0.history1.bars[j].time, statisticalPair_0.gd_SpreadMinusSTD[j]);
		}
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (statisticalPair_0 == null || statisticalPair_0.gd_SpreadMA == null)
		{
			return;
		}
		try
		{
			if (statisticalPair_0.gd_SpreadMA[0].ToString(Class439.smethod_0(-435391441)) != dataGridView_0.Rows[0].Cells[1].Value.ToString())
			{
				dataGridView_0.Rows[0].Cells[1].Value = statisticalPair_0.gd_SpreadMA[0].ToString(Class439.smethod_0(-435391441));
			}
			if (statisticalPair_0.gd_SpreadPlusSTD[0].ToString(Class439.smethod_0(-435391441)) != dataGridView_0.Rows[0].Cells[2].Value.ToString())
			{
				dataGridView_0.Rows[0].Cells[2].Value = statisticalPair_0.gd_SpreadPlusSTD[0].ToString(Class439.smethod_0(-435391441));
			}
			if (statisticalPair_0.gd_SpreadMinusSTD[0].ToString(Class439.smethod_0(-435391441)) != dataGridView_0.Rows[0].Cells[3].Value.ToString())
			{
				dataGridView_0.Rows[0].Cells[3].Value = statisticalPair_0.gd_SpreadMinusSTD[0].ToString(Class439.smethod_0(-435391441));
			}
			if (statisticalPair_0.gd_Spread[0].ToString(Class439.smethod_0(-435391441)) != dataGridView_0.Rows[0].Cells[4].Value.ToString())
			{
				dataGridView_0.Rows[0].Cells[4].Value = statisticalPair_0.gd_Spread[0].ToString(Class439.smethod_0(-435391441));
			}
		}
		catch
		{
		}
		try
		{
			if (chart_0.Series[Class439.smethod_0(-435293433)].Points[0].YValues[0] != statisticalPair_0.gd_SpreadMA[0])
			{
				chart_0.Series[Class439.smethod_0(-435293433)].Points[0].YValues[0] = statisticalPair_0.gd_SpreadMA[0];
			}
			if (chart_0.Series[Class439.smethod_0(-435335050)].Points[0].YValues[0] != statisticalPair_0.gd_Spread[0])
			{
				chart_0.Series[Class439.smethod_0(-435335050)].Points[0].YValues[0] = statisticalPair_0.gd_Spread[0];
			}
			if (chart_0.Series[Class439.smethod_0(-435293446)].Points[0].YValues[0] != statisticalPair_0.gd_SpreadMinusSTD[0])
			{
				chart_0.Series[Class439.smethod_0(-435293446)].Points[0].YValues[0] = statisticalPair_0.gd_SpreadMinusSTD[0];
			}
			if (chart_0.Series[Class439.smethod_0(-435293418)].Points[0].YValues[0] != statisticalPair_0.gd_SpreadPlusSTD[0])
			{
				chart_0.Series[Class439.smethod_0(-435293418)].Points[0].YValues[0] = statisticalPair_0.gd_SpreadPlusSTD[0];
			}
		}
		catch
		{
		}
	}

	private void GForm29_Load(object sender, EventArgs e)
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

	private void method_2()
	{
		icontainer_0 = new Container();
		ChartArea chartArea = new ChartArea();
		Legend legend = new Legend();
		Series series = new Series();
		Series series2 = new Series();
		Series series3 = new Series();
		Series series4 = new Series();
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GForm29));
		chart_0 = new Chart();
		panel_0 = new Panel();
		dataGridView_0 = new DataGridView();
		dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_3 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn_4 = new DataGridViewTextBoxColumn();
		timer_0 = new Timer(icontainer_0);
		((ISupportInitialize)chart_0).BeginInit();
		panel_0.SuspendLayout();
		((ISupportInitialize)dataGridView_0).BeginInit();
		SuspendLayout();
		chartArea.Name = Class439.smethod_0(-435293240);
		chart_0.ChartAreas.Add(chartArea);
		chart_0.Dock = DockStyle.Fill;
		legend.Name = Class439.smethod_0(-435293223);
		chart_0.Legends.Add(legend);
		chart_0.Location = new Point(405, 0);
		chart_0.Name = Class439.smethod_0(-435293269);
		series.ChartArea = Class439.smethod_0(-435293240);
		series.ChartType = SeriesChartType.Line;
		series.Color = Color.DimGray;
		series.Legend = Class439.smethod_0(-435293223);
		series.Name = Class439.smethod_0(-435293433);
		series.XValueType = ChartValueType.DateTime;
		series.YValuesPerPoint = 4;
		series2.ChartArea = Class439.smethod_0(-435293240);
		series2.ChartType = SeriesChartType.Line;
		series2.Color = Color.Red;
		series2.Legend = Class439.smethod_0(-435293223);
		series2.Name = Class439.smethod_0(-435335050);
		series2.XValueType = ChartValueType.DateTime;
		series3.ChartArea = Class439.smethod_0(-435293240);
		series3.ChartType = SeriesChartType.Line;
		series3.Color = Color.FromArgb(0, 192, 0);
		series3.Legend = Class439.smethod_0(-435293223);
		series3.Name = Class439.smethod_0(-435293418);
		series3.XValueType = ChartValueType.DateTime;
		series4.ChartArea = Class439.smethod_0(-435293240);
		series4.ChartType = SeriesChartType.Line;
		series4.Color = Color.FromArgb(0, 192, 0);
		series4.Legend = Class439.smethod_0(-435293223);
		series4.Name = Class439.smethod_0(-435293446);
		series4.XValueType = ChartValueType.DateTime;
		chart_0.Series.Add(series);
		chart_0.Series.Add(series2);
		chart_0.Series.Add(series3);
		chart_0.Series.Add(series4);
		chart_0.Size = new Size(1113, 542);
		chart_0.TabIndex = 3;
		chart_0.Text = Class439.smethod_0(-435293262);
		panel_0.Controls.Add(dataGridView_0);
		panel_0.Dock = DockStyle.Left;
		panel_0.Location = new Point(0, 0);
		panel_0.Name = Class439.smethod_0(-435386940);
		panel_0.Size = new Size(405, 542);
		panel_0.TabIndex = 2;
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
		dataGridView_0.Name = Class439.smethod_0(-435293489);
		dataGridView_0.RowHeadersVisible = false;
		dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		dataGridView_0.ShowCellToolTips = false;
		dataGridView_0.Size = new Size(405, 475);
		dataGridView_0.TabIndex = 6;
		dataGridViewTextBoxColumn_0.Frozen = true;
		dataGridViewTextBoxColumn_0.HeaderText = Class439.smethod_0(-435386383);
		dataGridViewTextBoxColumn_0.Name = Class439.smethod_0(-435294170);
		dataGridViewTextBoxColumn_0.Width = 120;
		dataGridViewTextBoxColumn_1.Frozen = true;
		dataGridViewTextBoxColumn_1.HeaderText = Class439.smethod_0(-435293433);
		dataGridViewTextBoxColumn_1.Name = Class439.smethod_0(-435293484);
		dataGridViewTextBoxColumn_1.Resizable = DataGridViewTriState.True;
		dataGridViewTextBoxColumn_1.Width = 60;
		dataGridViewTextBoxColumn_2.HeaderText = Class439.smethod_0(-435293531);
		dataGridViewTextBoxColumn_2.Name = Class439.smethod_0(-435293558);
		dataGridViewTextBoxColumn_2.Width = 70;
		dataGridViewTextBoxColumn_3.HeaderText = Class439.smethod_0(-435293540);
		dataGridViewTextBoxColumn_3.Name = Class439.smethod_0(-435293587);
		dataGridViewTextBoxColumn_3.Width = 70;
		dataGridViewTextBoxColumn_4.HeaderText = Class439.smethod_0(-435335050);
		dataGridViewTextBoxColumn_4.Name = Class439.smethod_0(-435293580);
		dataGridViewTextBoxColumn_4.Width = 60;
		timer_0.Interval = 500;
		timer_0.Tick += timer_0_Tick;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(1518, 542);
		base.Controls.Add(chart_0);
		base.Controls.Add(panel_0);
		base.Icon = (Icon)componentResourceManager.GetObject(Class439.smethod_0(-435386474));
		base.Name = Class439.smethod_0(-435293625);
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = Class439.smethod_0(-435293658);
		base.Load += GForm29_Load;
		((ISupportInitialize)chart_0).EndInit();
		panel_0.ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView_0).EndInit();
		ResumeLayout(performLayout: false);
	}
}
