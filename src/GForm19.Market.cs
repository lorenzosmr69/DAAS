using System;
using System.Drawing;
using System.Windows.Forms;

// One Leg settings window: "Candles & trend" box in the Settings tab (strategy-level market filter
// settings, see OneLegStrategy.Market.cs), below the "Partials" box. Built in code like the Partials
// box: loaded with the other settings, saved by "Apply changes", locked while the strategy runs like
// the rest of the tab. Also adds tool tips that explain the trading hours and news options.
public sealed partial class GForm19
{
	private GroupBox groupBox_Market;

	private CheckBox chkCandleFilters;

	private Label lblMarketNote;

	private NumericUpDown nudCandleTimeframe;

	private NumericUpDown nudCandleAtr;

	private NumericUpDown nudCandleDiffFactor;

	private CheckBox chkTrendFilter;

	private ComboBox cmbTrendMaType;

	private NumericUpDown nudTrendMaPeriod;

	private NumericUpDown nudTrendSwingBars;

	private NumericUpDown nudTrendStrength;

	private void MarketBox_Add()
	{
		ToolTip toolTip = new ToolTip { AutoPopDelay = 20000 };
		groupBox_Market = new GroupBox();
		groupBox_Market.Text = "Candles && trend";
		groupBox_Market.Font = groupBox_0.Font;
		int top = (groupBox_Partial != null) ? (groupBox_Partial.Bottom + PartialBox_S(12)) : groupBox_5.Top;
		int left = (groupBox_Partial != null) ? groupBox_Partial.Left : (groupBox_0.Right + PartialBox_S(14));
		groupBox_Market.Location = new Point(left, top);
		groupBox_Market.Size = new Size(PartialBox_S(340), PartialBox_S(327));
		int y = PartialBox_S(22);
		// Master switch: unticked = no candles, no DiffToOpen floor, no trend filter; the values below are kept.
		chkCandleFilters = new CheckBox();
		chkCandleFilters.Text = "Use candles && trend (ATR / moving average)";
		chkCandleFilters.Location = new Point(PartialBox_S(10), y);
		chkCandleFilters.Size = new Size(PartialBox_S(320), PartialBox_S(20));
		chkCandleFilters.CheckedChanged += dateTimePicker_1_ValueChanged;
		chkCandleFilters.CheckedChanged += delegate
		{
			MarketBox_UpdateEnabled();
		};
		toolTip.SetToolTip(chkCandleFilters, "Switches the whole box on or off. Unticked: no candles are built, no DiffToOpen floor and no trend filter; the settings below are kept for later.");
		groupBox_Market.Controls.Add(chkCandleFilters);
		y += PartialBox_S(27);
		nudCandleTimeframe = MarketBox_Row("Candle length (seconds)", 5m, 3600m, 0, y, toolTip, "Candles are built from the fast feed's mid price. Use about the time a trade stays open (60-120 s).");
		y += PartialBox_S(27);
		nudCandleAtr = MarketBox_Row("Average candle size: ATR period", 1m, 200m, 0, y, toolTip, "Candles of the ATR (14 = ATR(14)), the average candle size.");
		y += PartialBox_S(27);
		nudCandleDiffFactor = MarketBox_Row("DiffToOpen at least x candles (0 = off)", 0m, 100m, 2, y, toolTip, "The difference needed to open is at least this many average candles (ATR). 1 = one average candle. The instrument's DiffToOpen stays the minimum. 0 = off.");
		y += PartialBox_S(32);
		chkTrendFilter = new CheckBox();
		chkTrendFilter.Text = "Trend filter (up: buy only, down: sell only)";
		chkTrendFilter.Location = new Point(PartialBox_S(10), y);
		chkTrendFilter.Size = new Size(PartialBox_S(320), PartialBox_S(20));
		chkTrendFilter.CheckedChanged += dateTimePicker_1_ValueChanged;
		toolTip.SetToolTip(chkTrendFilter, "BULLISH (close above the moving average by the strength below, higher highs and lows or a break of the last swing high): buy only. BEARISH: sell only. Otherwise both. Combined with each instrument's allowed direction.");
		groupBox_Market.Controls.Add(chkTrendFilter);
		y += PartialBox_S(27);
		Label maLabel = MarketBox_Label("Moving average (type, candles)", y);
		toolTip.SetToolTip(maLabel, "EMA or SMA of the candle closes.");
		cmbTrendMaType = new ComboBox();
		cmbTrendMaType.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbTrendMaType.Items.AddRange(new object[] { "EMA", "SMA" });
		cmbTrendMaType.Location = new Point(PartialBox_S(185), y);
		cmbTrendMaType.Size = new Size(PartialBox_S(58), PartialBox_S(20));
		cmbTrendMaType.SelectedIndexChanged += dateTimePicker_1_ValueChanged;
		groupBox_Market.Controls.Add(cmbTrendMaType);
		nudTrendMaPeriod = MarketBox_Nud(groupBox_Market, 2m, 500m, 0, y);
		y += PartialBox_S(27);
		nudTrendSwingBars = MarketBox_Row("Swing high/low: candles each side", 1m, 20m, 0, y, toolTip, "A swing high is a candle whose high is above this many candles before it and not below this many after it (lows mirrored). The last two of each give the market structure.");
		y += PartialBox_S(27);
		nudTrendStrength = MarketBox_Row("Trend strength: min distance from MA (ATR)", 0m, 20m, 2, y, toolTip, "How far the close must be beyond the moving average, in average candles (ATR), for a trend. A trend in place holds down to half of it.");
		y += PartialBox_S(30);
		Label note = new Label();
		note.AutoSize = false;
		note.Location = new Point(PartialBox_S(10), y);
		note.Size = new Size(PartialBox_S(320), PartialBox_S(70));
		note.Text = "Candles are also built while the strategy is stopped (with the fast feed connected). Until there are enough candles the configured DiffToOpen and both directions apply. Trend, DiffToOpen changes and skipped signals are written to the log.";
		note.ForeColor = SystemColors.GrayText;
		groupBox_Market.Controls.Add(note);
		lblMarketNote = note;
		MarketBox_UpdateEnabled();
		tabPage_4.Controls.Add(groupBox_Market);
		groupBox_Market.BringToFront();
		try
		{
			toolTip.SetToolTip(dateTimePicker_1, "Trading hours on the PC clock. Start = stop (e.g. both 00:00) = no limit. Only new entries are limited; open orders are managed at any time.");
			toolTip.SetToolTip(dateTimePicker_0, "Trading hours on the PC clock. Start = stop (e.g. both 00:00) = no limit. 00:00 as start or stop works (e.g. 00:00-08:00, 22:00-00:00).");
			toolTip.SetToolTip(checkBox_3, "News list and window: menu News > Configure news filter. The list is downloaded again every 6 hours while a strategy uses it.");
			toolTip.SetToolTip(radioButton_0, "No new entries from 'seconds before' to 'seconds after' a news event of the instrument's currency (or its indices, gold, oil).");
			toolTip.SetToolTip(radioButton_1, "New entries ONLY inside news windows; no entries the rest of the time.");
		}
		catch
		{
		}
	}

	private Label MarketBox_Label(string text, int y)
	{
		Label label = new Label();
		label.AutoSize = false;
		label.Text = text;
		label.TextAlign = ContentAlignment.MiddleLeft;
		label.Location = new Point(PartialBox_S(10), y);
		label.Size = new Size(PartialBox_S(175), PartialBox_S(20));
		groupBox_Market.Controls.Add(label);
		return label;
	}

	private NumericUpDown MarketBox_Row(string text, decimal min, decimal max, int decimals, int y, ToolTip toolTip, string tip)
	{
		Label label = new Label();
		label.AutoSize = false;
		label.Text = text;
		label.TextAlign = ContentAlignment.MiddleLeft;
		label.Location = new Point(PartialBox_S(10), y);
		label.Size = new Size(PartialBox_S(238), PartialBox_S(20));
		groupBox_Market.Controls.Add(label);
		toolTip.SetToolTip(label, tip);
		NumericUpDown numericUpDown = MarketBox_Nud(groupBox_Market, min, max, decimals, y);
		toolTip.SetToolTip(numericUpDown, tip);
		return numericUpDown;
	}

	private NumericUpDown MarketBox_Nud(GroupBox box, decimal min, decimal max, int decimals, int y)
	{
		NumericUpDown numericUpDown = new NumericUpDown();
		numericUpDown.Minimum = min;
		numericUpDown.Maximum = max;
		numericUpDown.DecimalPlaces = decimals;
		numericUpDown.Increment = (decimals > 0) ? 0.25m : 1m;
		numericUpDown.Location = new Point(PartialBox_S(250), y);
		numericUpDown.Size = new Size(PartialBox_S(75), PartialBox_S(20));
		numericUpDown.ValueChanged += dateTimePicker_1_ValueChanged;
		box.Controls.Add(numericUpDown);
		return numericUpDown;
	}

	// Strategy -> controls (with the other settings when the window opens).
	private void MarketBox_Load()
	{
		if (oneLegStrategy_0 == null || groupBox_Market == null)
		{
			return;
		}
		chkCandleFilters.Checked = oneLegStrategy_0.CandleFilters;
		nudCandleTimeframe.Value = PartialBox_Clamp(nudCandleTimeframe, oneLegStrategy_0.CandleTimeframeSec);
		nudCandleAtr.Value = PartialBox_Clamp(nudCandleAtr, oneLegStrategy_0.CandleAtrPeriod);
		nudCandleDiffFactor.Value = PartialBox_Clamp(nudCandleDiffFactor, oneLegStrategy_0.CandleDiffFactor);
		chkTrendFilter.Checked = oneLegStrategy_0.TrendFilter;
		cmbTrendMaType.SelectedIndex = (oneLegStrategy_0.TrendMaType == "SMA") ? 1 : 0;
		nudTrendMaPeriod.Value = PartialBox_Clamp(nudTrendMaPeriod, oneLegStrategy_0.TrendMaPeriod);
		nudTrendSwingBars.Value = PartialBox_Clamp(nudTrendSwingBars, oneLegStrategy_0.TrendSwingBars);
		nudTrendStrength.Value = PartialBox_Clamp(nudTrendStrength, oneLegStrategy_0.TrendStrengthAtr);
		MarketBox_UpdateEnabled();
	}

	// Everything below the master checkbox is greyed out while it is unticked (values kept). Only the
	// box's own controls: locking the tab while the strategy runs disables the box itself.
	private void MarketBox_UpdateEnabled()
	{
		if (groupBox_Market == null || chkCandleFilters == null)
		{
			return;
		}
		foreach (Control c in groupBox_Market.Controls)
		{
			if (c != chkCandleFilters && c != lblMarketNote)
			{
				c.Enabled = chkCandleFilters.Checked;
			}
		}
	}

	// Controls -> strategy ("Apply changes").
	private void MarketBox_Apply()
	{
		if (oneLegStrategy_0 == null || groupBox_Market == null)
		{
			return;
		}
		oneLegStrategy_0.CandleFilters = chkCandleFilters.Checked;
		oneLegStrategy_0.CandleTimeframeSec = (int)nudCandleTimeframe.Value;
		oneLegStrategy_0.CandleAtrPeriod = (int)nudCandleAtr.Value;
		oneLegStrategy_0.CandleDiffFactor = (double)nudCandleDiffFactor.Value;
		oneLegStrategy_0.TrendFilter = chkTrendFilter.Checked;
		oneLegStrategy_0.TrendMaType = (cmbTrendMaType.SelectedIndex == 1) ? "SMA" : "EMA";
		oneLegStrategy_0.TrendMaPeriod = (int)nudTrendMaPeriod.Value;
		oneLegStrategy_0.TrendSwingBars = (int)nudTrendSwingBars.Value;
		oneLegStrategy_0.TrendStrengthAtr = (double)nudTrendStrength.Value;
	}
}
