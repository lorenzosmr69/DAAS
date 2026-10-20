using System;
using System.Drawing;
using System.Windows.Forms;

// OneLegRC strategy window addition: Auto-map check box next to the suffix box.
public sealed partial class GForm22
{
	private CheckBox autoMapCheck;

	private void Extras_Init()
	{
		autoMapCheck = new CheckBox
		{
			Text = "Auto-map",
			AutoSize = true,
			Location = new Point(textBox_2.Right + 8, textBox_2.Top + 2),
			Checked = oneLegRCStrategy_0 == null || oneLegRCStrategy_0.AutoMapping
		};
		new ToolTip().SetToolTip(autoMapCheck, "Match each instrument to both feeds automatically when they spell it differently:" + Environment.NewLine + "suffixes (XAUUSD.r, US30.cash, EURUSDm), slashes, and common aliases (DJ30 = US30, NAS100 = US100, GOLD = XAUUSD)." + Environment.NewLine + "Lines in the mapping box below always win.");
		textBox_2.Parent.Controls.Add(autoMapCheck);
	}

	// From the settings apply (after suffix / mapping are applied and the mapping list rebuilt).
	private void Extras_Apply()
	{
		if (oneLegRCStrategy_0 != null && autoMapCheck != null)
		{
			oneLegRCStrategy_0.AutoMapping = autoMapCheck.Checked;
			oneLegRCStrategy_0.RefreshAutoMapping();
		}
	}
}
