using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

internal sealed class Class129
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void Delegate1(string string_0, StringBuilder stringBuilder_0);

	public static bool smethod_0(string string_0, ref string string_1)
	{
		MemoryStream memoryStream = null;
		string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435380543);
		try
		{
			memoryStream = new MemoryStream(Class492.smethod_6());
			FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write);
			try
			{
				memoryStream.WriteTo(fileStream);
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
		}
		catch
		{
			return false;
		}
		bool result = true;
		string_1 = string.Empty;
		IntPtr intPtr = Class541.LoadLibrary(text);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		IntPtr procAddress = Class541.GetProcAddress(intPtr, Class439.smethod_0(-435380522));
		if (procAddress == IntPtr.Zero)
		{
			return false;
		}
		Delegate1 @delegate = (Delegate1)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(Delegate1));
		try
		{
			StringBuilder stringBuilder = new StringBuilder(50);
			@delegate(string_0, stringBuilder);
			string_1 = stringBuilder.ToString().ToLower();
		}
		catch (Exception)
		{
			result = false;
		}
		Class541.FreeLibrary(intPtr);
		File.Delete(text);
		return result;
	}

	private static void smethod_1()
	{
		if (!File.Exists(Class439.smethod_0(-435380563)))
		{
			throw new Exception();
		}
		if (!Class401.smethod_0(Class439.smethod_0(-435380563)))
		{
			throw new Exception(string.Empty);
		}
		X509Certificate x509Certificate = X509Certificate.CreateFromSignedFile(Class439.smethod_0(-435380563));
		if (x509Certificate.Issuer != Class439.smethod_0(-435380547))
		{
			throw new Exception();
		}
		if (x509Certificate.Subject != Class439.smethod_0(-435380644))
		{
			throw new Exception();
		}
		x509Certificate.Reset();
	}
}
