using System;
using System.Drawing;
using System.Windows.Forms;

// BrightDuo strategy window addition: Auto-map check box.
public sealed partial class GForm20
{
	private CheckBox autoMapCheck;

	private void AutoMap_Init()
	{
		autoMapCheck = new CheckBox
		{
			Text = "Auto-map",
			AutoSize = true,
			Location = new Point(textBox_3.Right + 8, textBox_3.Top + 2),
			Checked = brightDuoStrategy_0 == null || brightDuoStrategy_0.AutoMapping
		};
		autoMapCheck.CheckedChanged += numericUpDown_26_ValueChanged;
		new ToolTip().SetToolTip(autoMapCheck, "Match each instrument to both feeds automatically when they spell it differently:" + Environment.NewLine + "suffixes (XAUUSD.r, US30.cash, EURUSDm), slashes, and common aliases (DJ30 = US30, NAS100 = US100, GOLD = XAUUSD)." + Environment.NewLine + "Lines in the mapping box below always win.");
		textBox_3.Parent.Controls.Add(autoMapCheck);
	}

	// From the settings apply, after the mapping lists are rebuilt.
	private void AutoMap_Apply()
	{
		if (brightDuoStrategy_0 != null && autoMapCheck != null)
		{
			brightDuoStrategy_0.AutoMapping = autoMapCheck.Checked;
			brightDuoStrategy_0.RefreshAutoMapping();
		}
	}
}
