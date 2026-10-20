using System;
using System.Drawing;
using System.Windows.Forms;

// BrightTrio strategy window addition: Auto-map check box (next to the first slow side's suffix box).
public sealed partial class GForm51
{
	private CheckBox autoMapCheck;

	private void Extras_Init()
	{
		autoMapCheck = new CheckBox
		{
			Text = "Auto-map",
			AutoSize = true,
			Location = new Point(textBox_2.Right + 8, textBox_2.Top + 2),
			Checked = brightTrioStrategy_0 == null || brightTrioStrategy_0.AutoMapping
		};
		autoMapCheck.CheckedChanged += dateTimePicker_2_ValueChanged;
		new ToolTip().SetToolTip(autoMapCheck, "Match each instrument to the fast and all three slow feeds automatically when they spell it differently:" + Environment.NewLine + "suffixes (XAUUSD.r, US30.cash, EURUSDm), slashes, and common aliases (DJ30 = US30, NAS100 = US100, GOLD = XAUUSD)." + Environment.NewLine + "Lines in the mapping boxes always win.");
		textBox_2.Parent.Controls.Add(autoMapCheck);
	}

	// From the settings apply (next to suffix / mapping).
	private void Extras_Apply()
	{
		if (brightTrioStrategy_0 != null && autoMapCheck != null)
		{
			brightTrioStrategy_0.AutoMapping = autoMapCheck.Checked;
			brightTrioStrategy_0.RefreshAutoMapping();
		}
	}
}
