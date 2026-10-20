using System;
using System.Drawing;
using System.Windows.Forms;

// Statistical strategy window addition: Auto-map check box.
public sealed partial class GForm13
{
	private CheckBox autoMapCheck;

	private void AutoMap_Init()
	{
		autoMapCheck = new CheckBox
		{
			Text = "Auto-map",
			AutoSize = true,
			Location = new Point(textBox_2.Right + 8, textBox_2.Top + 2),
			Checked = statisticalStrategy_0 == null || statisticalStrategy_0.AutoMapping
		};
		new ToolTip().SetToolTip(autoMapCheck, "Match each instrument to both feeds automatically when they spell it differently:" + Environment.NewLine + "suffixes (XAUUSD.r, US30.cash, EURUSDm), slashes, and common aliases (DJ30 = US30, NAS100 = US100, GOLD = XAUUSD)." + Environment.NewLine + "Lines in the mapping box below always win.");
		autoMapCheck.CheckedChanged += checkBox_10_CheckedChanged;
		textBox_2.Parent.Controls.Add(autoMapCheck);
	}

	// From the settings apply (next to suffix / mapping).
	private void AutoMap_Apply()
	{
		if (statisticalStrategy_0 != null && autoMapCheck != null)
		{
			statisticalStrategy_0.AutoMapping = autoMapCheck.Checked;
		}
	}
}
