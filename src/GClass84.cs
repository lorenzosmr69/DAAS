using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

public sealed class GClass84
{
	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern int GetShortPathNameA([MarshalAs(UnmanagedType.VBByRefStr)] ref string string_0, StringBuilder stringBuilder_0, int int_0);

	public static void smethod_0(string string_0, string string_1)
	{
		string text = Class439.smethod_0(-435414084) + string_0 + Class439.smethod_0(-435414084);
		smethod_1(string_1, string.Empty);
		smethod_4(Class439.smethod_0(-435259120), Class439.smethod_0(-435259162) + string_1 + Class439.smethod_0(-435259139) + text, ProcessWindowStyle.Normal);
	}

	private static void smethod_1(string string_0, string string_1)
	{
		StreamWriter streamWriter = File.AppendText(string_0);
		streamWriter.Write(string_1);
		streamWriter.Close();
	}

	private static string smethod_2(string string_0)
	{
		return smethod_3(string_0);
	}

	private static string smethod_3(string string_0)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		int shortPathNameA = GetShortPathNameA(ref string_0, stringBuilder, stringBuilder.Capacity);
		return stringBuilder.ToString(0, shortPathNameA);
	}

	private static string smethod_4(string string_0, string string_1, ProcessWindowStyle processWindowStyle_0)
	{
		string empty = string.Empty;
		Process process = new Process();
		try
		{
			process.StartInfo.FileName = string_0;
			process.StartInfo.UseShellExecute = false;
			process = Process.Start(string_0, string_1);
			process.WaitForExit();
			return empty;
		}
		finally
		{
			process.Dispose();
		}
	}
}
