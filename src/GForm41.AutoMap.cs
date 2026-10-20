using System;
using System.Drawing;
using System.Windows.Forms;

// LPooling strategy window: Auto-map check box next to the Suffix box of each slow side's Mapping group.
// The strategy has one AutoMapping setting, so the two boxes are kept in step.
public sealed partial class GForm41
{
	private CheckBox autoMapCheck1;

	private CheckBox autoMapCheck2;

	private const string AutoMapTip = "Match each instrument to all feeds automatically when they spell it differently:\r\nsuffixes (XAUUSD.r, US30.cash, EURUSDm), slashes, and common aliases (DJ30 = US30, NAS100 = US100, GOLD = XAUUSD).\r\nLines in the mapping box below always win.";

	private void AutoMap_Init()
	{
		bool on = lpoolingStrategy_0 == null || lpoolingStrategy_0.AutoMapping;
		ToolTip tip = new ToolTip();
		autoMapCheck1 = AutoMap_Create(textBox_1, on, tip);
		autoMapCheck2 = AutoMap_Create(textBox_0, on, tip);
		autoMapCheck1.CheckedChanged += delegate
		{
			AutoMap_Changed(autoMapCheck1, autoMapCheck2);
		};
		autoMapCheck2.CheckedChanged += delegate
		{
			AutoMap_Changed(autoMapCheck2, autoMapCheck1);
		};
	}

	private static CheckBox AutoMap_Create(TextBox suffixBox, bool on, ToolTip tip)
	{
		CheckBox check = new CheckBox
		{
			Text = "Auto-map",
			AutoSize = true,
			Location = new Point(suffixBox.Right + 8, suffixBox.Top + 2),
			Checked = on
		};
		tip.SetToolTip(check, AutoMapTip);
		suffixBox.Parent.Controls.Add(check);
		return check;
	}

	private void AutoMap_Changed(CheckBox changed, CheckBox other)
	{
		if (other.Checked != changed.Checked)
		{
			other.Checked = changed.Checked;
		}
		checkBox_6_CheckedChanged(changed, EventArgs.Empty);
	}

	// From the settings apply (next to suffix / mapping, after the sessions and mapping lists are set).
	private void AutoMap_Apply()
	{
		if (lpoolingStrategy_0 != null && autoMapCheck1 != null)
		{
			lpoolingStrategy_0.AutoMapping = autoMapCheck1.Checked;
			lpoolingStrategy_0.RefreshAutoMapping();
		}
	}
}
