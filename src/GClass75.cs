using System;
using System.Windows.Forms;

public static class GClass75
{
	public static void smethod_0(this Control control_0, Action action_0)
	{
		if (control_0.InvokeRequired)
		{
			control_0.BeginInvoke(action_0);
		}
		else
		{
			action_0();
		}
	}
}
