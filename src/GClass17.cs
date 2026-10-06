using System.Drawing;
using System.Windows.Forms;

public static class GClass17
{
	public static void smethod_0(Button button_0)
	{
		button_0.BackColor = Color.LightGreen;
		button_0.FlatStyle = FlatStyle.Flat;
		button_0.FlatAppearance.BorderColor = Color.Red;
		button_0.FlatAppearance.BorderSize = 2;
	}

	public static void smethod_1(Button button_0)
	{
		button_0.BackColor = SystemColors.ButtonFace;
		button_0.FlatStyle = FlatStyle.Standard;
		button_0.FlatAppearance.BorderColor = SystemColors.InactiveBorder;
		button_0.FlatAppearance.BorderSize = 1;
	}
}
