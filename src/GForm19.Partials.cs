using System;
using System.Drawing;
using System.Windows.Forms;

// One Leg settings window: "Partials" box in the Settings tab (strategy-level partial-close settings).
// Built in code after InitializeComponent (designer resources untouched), placed to the right of the
// "Open/close parameters" box. Loaded with the other settings, saved by "Apply changes", locked
// while the strategy runs like the rest of the tab.
public sealed partial class GForm19
{
	private GroupBox groupBox_Partial;

	private NumericUpDown nudPartialCount;

	private NumericUpDown nudPartialPercent;

	private NumericUpDown nudPartialDelay;

	private NumericUpDown nudPartialInterval;

	private CheckBox chkPartialOnlyInProfit;

	private NumericUpDown nudPartialMinProfit;

	private CheckBox chkPartialBreakEven;

	private NumericUpDown nudPartialBEOffset;

	private float float_PartialScale = 1f;

	private int PartialBox_S(int v)
	{
		return (int)Math.Round((float)v * float_PartialScale);
	}

	private void PartialBox_Add()
	{
		float_PartialScale = ((groupBox_7 != null && groupBox_7.Width > 0) ? ((float)groupBox_7.Width / 168f) : 1f);
		ToolTip toolTip = new ToolTip();
		groupBox_Partial = new GroupBox();
		groupBox_Partial.Text = "Partials";
		groupBox_Partial.Font = groupBox_0.Font;
		groupBox_Partial.Location = new Point(groupBox_0.Right + PartialBox_S(14), groupBox_5.Top);
		groupBox_Partial.Size = new Size(PartialBox_S(340), PartialBox_S(292));
		int y = PartialBox_S(22);
		nudPartialCount = PartialBox_Row("Partial closes per order (0 = off)", 0m, 50m, 0, y, toolTip, "How many times a part of every order is closed. 0 = classic One Leg, no partials.");
		y += PartialBox_S(27);
		nudPartialPercent = PartialBox_Row("% of the initial lot per partial", 0m, 100m, 1, y, toolTip, "Percentage of the INITIAL lot closed by each partial (e.g. 50).");
		y += PartialBox_S(27);
		nudPartialDelay = PartialBox_Row("First partial after (seconds)", 0m, 86400m, 0, y, toolTip, "Seconds after the order was opened before the first partial. It has to be shorter than the instrument's order lifetime, which still closes everything.");
		y += PartialBox_S(27);
		nudPartialInterval = PartialBox_Row("Next partials every (seconds)", 0m, 86400m, 0, y, toolTip, "Seconds between one partial and the next.");
		y += PartialBox_S(30);
		chkPartialOnlyInProfit = PartialBox_Check("Only in profit, min points", y, toolTip, "Close a partial only when the order is at least this many points in profit; otherwise it waits.");
		nudPartialMinProfit = PartialBox_Nud(0m, 1000000m, 1, y);
		y += PartialBox_S(30);
		chkPartialBreakEven = PartialBox_Check("Break-even stop after 1st, + points", y, toolTip, "After the first partial the hidden stop moves to the open price + these points (only if that is tighter than the current stop and the price is already past it).");
		nudPartialBEOffset = PartialBox_Nud(-1000000m, 1000000m, 1, y);
		y += PartialBox_S(30);
		Label label = new Label();
		label.AutoSize = false;
		label.Location = new Point(PartialBox_S(10), y);
		label.Size = new Size(PartialBox_S(320), PartialBox_S(90));
		label.Text = "Stop loss, take profit, min profit, trailing and order lifetime stay active the whole time: if one of them comes first it closes the whole order. Partials need an MT4, MT5, TradeLocker or FIX trade session. A partial smaller than the minimum lot is skipped, never rounded up or turned into a full close.";
		label.ForeColor = SystemColors.GrayText;
		groupBox_Partial.Controls.Add(label);
		tabPage_4.Controls.Add(groupBox_Partial);
		groupBox_Partial.BringToFront();
	}

	private NumericUpDown PartialBox_Row(string text, decimal min, decimal max, int decimals, int y, ToolTip toolTip, string tip)
	{
		Label label = new Label();
		label.AutoSize = false;
		label.Text = text;
		label.TextAlign = ContentAlignment.MiddleLeft;
		label.Location = new Point(PartialBox_S(10), y);
		label.Size = new Size(PartialBox_S(230), PartialBox_S(20));
		groupBox_Partial.Controls.Add(label);
		toolTip.SetToolTip(label, tip);
		NumericUpDown numericUpDown = PartialBox_Nud(min, max, decimals, y);
		toolTip.SetToolTip(numericUpDown, tip);
		return numericUpDown;
	}

	private CheckBox PartialBox_Check(string text, int y, ToolTip toolTip, string tip)
	{
		CheckBox checkBox = new CheckBox();
		checkBox.Text = text;
		checkBox.Location = new Point(PartialBox_S(10), y);
		checkBox.Size = new Size(PartialBox_S(230), PartialBox_S(20));
		checkBox.CheckedChanged += dateTimePicker_1_ValueChanged;
		groupBox_Partial.Controls.Add(checkBox);
		toolTip.SetToolTip(checkBox, tip);
		return checkBox;
	}

	private NumericUpDown PartialBox_Nud(decimal min, decimal max, int decimals, int y)
	{
		NumericUpDown numericUpDown = new NumericUpDown();
		numericUpDown.Minimum = min;
		numericUpDown.Maximum = max;
		numericUpDown.DecimalPlaces = decimals;
		numericUpDown.Location = new Point(PartialBox_S(250), y);
		numericUpDown.Size = new Size(PartialBox_S(75), PartialBox_S(20));
		numericUpDown.ValueChanged += dateTimePicker_1_ValueChanged;
		groupBox_Partial.Controls.Add(numericUpDown);
		return numericUpDown;
	}

	private static decimal PartialBox_Clamp(NumericUpDown nud, double value)
	{
		decimal num = (decimal)value;
		if (num < nud.Minimum)
		{
			return nud.Minimum;
		}
		if (num > nud.Maximum)
		{
			return nud.Maximum;
		}
		return num;
	}

	// Strategy -> controls (with the other settings when the window opens).
	private void PartialBox_Load()
	{
		if (oneLegStrategy_0 == null || groupBox_Partial == null)
		{
			return;
		}
		nudPartialCount.Value = PartialBox_Clamp(nudPartialCount, oneLegStrategy_0.PartialCount);
		nudPartialPercent.Value = PartialBox_Clamp(nudPartialPercent, oneLegStrategy_0.PartialPercent);
		nudPartialDelay.Value = PartialBox_Clamp(nudPartialDelay, oneLegStrategy_0.PartialDelaySec);
		nudPartialInterval.Value = PartialBox_Clamp(nudPartialInterval, oneLegStrategy_0.PartialIntervalSec);
		chkPartialOnlyInProfit.Checked = oneLegStrategy_0.PartialOnlyInProfit;
		nudPartialMinProfit.Value = PartialBox_Clamp(nudPartialMinProfit, oneLegStrategy_0.PartialMinProfit);
		chkPartialBreakEven.Checked = oneLegStrategy_0.PartialBreakEven;
		nudPartialBEOffset.Value = PartialBox_Clamp(nudPartialBEOffset, oneLegStrategy_0.PartialBEOffset);
	}

	// Controls -> strategy ("Apply changes").
	private void PartialBox_Apply()
	{
		if (oneLegStrategy_0 == null || groupBox_Partial == null)
		{
			return;
		}
		oneLegStrategy_0.PartialCount = (int)nudPartialCount.Value;
		oneLegStrategy_0.PartialPercent = (double)nudPartialPercent.Value;
		oneLegStrategy_0.PartialDelaySec = (int)nudPartialDelay.Value;
		oneLegStrategy_0.PartialIntervalSec = (int)nudPartialInterval.Value;
		oneLegStrategy_0.PartialOnlyInProfit = chkPartialOnlyInProfit.Checked;
		oneLegStrategy_0.PartialMinProfit = (double)nudPartialMinProfit.Value;
		oneLegStrategy_0.PartialBreakEven = chkPartialBreakEven.Checked;
		oneLegStrategy_0.PartialBEOffset = (double)nudPartialBEOffset.Value;
	}
}
