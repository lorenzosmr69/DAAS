using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// The strategy windows' button image list ("imageList1.ImageStream", one picture "run.png") did not survive
// the rebuild: those forms' .resources are empty, so ImageStream was null and SetKeyName(0, ...) threw
// "Index was outside the bounds of the array" when the window opened. The same picture is in the app
// resources ("run"), so it is used when the form's own stream is missing.
internal static class FormImages
{
	internal static void LoadRunImage(ImageList list, ComponentResourceManager resources)
	{
		string key = Class439.smethod_0(-435342657);
		if (resources.GetObject(Class439.smethod_0(-435342638)) is ImageListStreamer stream)
		{
			list.ImageStream = stream;
			list.TransparentColor = Color.Transparent;
			list.Images.SetKeyName(0, key);
			return;
		}
		list.TransparentColor = Color.Transparent;
		Bitmap run = Class492.smethod_18();
		if (run != null)
		{
			list.Images.Add(key, run);
		}
	}
}
