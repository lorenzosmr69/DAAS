using System;
using System.Drawing;
using System.Windows.Forms;

// Lock strategy window addition: Auto-map check box next to Side 1's Suffix box.
public sealed partial class GForm32
{
	private CheckBox autoMapCheck;

	private void AutoMap_Init()
	{
		autoMapCheck = new CheckBox
		{
			Text = "Auto-map",
			AutoSize = true,
			Location = new Point(textBox_3.Right + 8, textBox_3.Top + 2),
			Checked = lockStrategy_0 == null || lockStrategy_0.AutoMapping
		};
		autoMapCheck.CheckedChanged += dateTimePicker_2_ValueChanged;
		new ToolTip().SetToolTip(autoMapCheck, "Match each instrument to the fast feed and to both sessions automatically when they spell it differently:" + Environment.NewLine + "suffixes (XAUUSD.r, US30.cash, EURUSDm), slashes, and common aliases (DJ30 = US30, NAS100 = US100, GOLD = XAUUSD)." + Environment.NewLine + "Lines in the mapping boxes always win.");
		textBox_3.Parent.Controls.Add(autoMapCheck);
	}

	// From the settings apply, after the mapping lists are rebuilt.
	private void AutoMap_Apply()
	{
		lockStrategy_0.AutoMapping = autoMapCheck.Checked;
		lockStrategy_0.RefreshAutoMapping();
	}
}
