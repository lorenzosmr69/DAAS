using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

internal static class Class196
{
	private static string string_0 = Class439.smethod_0(-435360200);

	[STAThread]
	internal static void smethod_0(string[] string_1)
	{
		if (string_1.Length < 2)
		{
			Application.Exit();
			return;
		}
		string[] array = string_1[0].Split('=');
		string[] array2 = string_1[1].Split('=');
		string_1[2].Split('=');
		if (array.Length >= 2 && array2.Length >= 2)
		{
			string text = array[1];
			string string_2 = array2[1];
			Mutex mutex = new Mutex(initiallyOwned: false, Class439.smethod_0(-435360254) + text + InstanceSeparation.Suffix());
			if (!mutex.WaitOne(TimeSpan.FromSeconds(2.0), exitContext: false))
			{
				MessageBox.Show(Class439.smethod_0(-435360226), Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			Thread.Sleep(100);
			CultureInfo cultureInfo = new CultureInfo(Class439.smethod_0(-435367479));
			cultureInfo.NumberFormat.NumberDecimalSeparator = Class439.smethod_0(-435407579);
			try
			{
				CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
				CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
			}
			catch (Exception)
			{
			}
			try
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
				Thread.CurrentThread.CurrentUICulture = cultureInfo;
			}
			catch (Exception)
			{
			}
			Application.EnableVisualStyles();
			AppDomain.CurrentDomain.AssemblyResolve += smethod_2;
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
			Application.Run(new global::MainForm(text, string_2));
			mutex.ReleaseMutex();
		}
		else
		{
			Environment.Exit(0);
		}
	}

	private static void smethod_1()
	{
		string text = Class439.smethod_0(-435367483);
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		directoryName = Path.Combine(directoryName, Class439.smethod_0(-435367505));
		try
		{
			Directory.CreateDirectory(directoryName);
		}
		catch
		{
		}
		string string_ = Path.Combine(directoryName, Class439.smethod_0(-435367494));
		Path.Combine(directoryName, Class439.smethod_0(-435367552));
		try
		{
			Class461.smethod_4(text);
		}
		catch
		{
		}
		try
		{
			Class461.smethod_0(text);
		}
		catch
		{
		}
		try
		{
			Class461.smethod_2(text, Class439.smethod_0(-435367570), string_);
		}
		catch (Exception)
		{
		}
	}

	private static Assembly smethod_2(object object_0, ResolveEventArgs resolveEventArgs_0)
	{
		if (!resolveEventArgs_0.Name.Contains(Class439.smethod_0(-435367605)) && !resolveEventArgs_0.Name.Contains(Class439.smethod_0(-435367586)))
		{
			if (resolveEventArgs_0.Name.Contains(Class439.smethod_0(-435367635)))
			{
				MemoryStream memoryStream = new MemoryStream(Class492.smethod_14());
				try
				{
					BinaryReader binaryReader = new BinaryReader(memoryStream);
					try
					{
						return Assembly.Load(binaryReader.ReadBytes(1048576));
					}
					finally
					{
						((IDisposable)binaryReader).Dispose();
					}
				}
				finally
				{
					((IDisposable)memoryStream).Dispose();
				}
			}
			return null;
		}
		MemoryStream memoryStream2 = new MemoryStream(Class492.smethod_13());
		try
		{
			BinaryReader binaryReader2 = new BinaryReader(memoryStream2);
			try
			{
				return Assembly.Load(binaryReader2.ReadBytes(1048576));
			}
			finally
			{
				((IDisposable)binaryReader2).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream2).Dispose();
		}
	}

	private static string smethod_3(string string_1)
	{
		string s = string_1 + Class439.smethod_0(-435367618) + string_0;
		byte[] bytes = new UTF8Encoding().GetBytes(s);
		return BitConverter.ToString(((HashAlgorithm)CryptoConfig.CreateFromName(Class439.smethod_0(-435405049))).ComputeHash(bytes)).Replace(Class439.smethod_0(-435405027), string.Empty).ToLower();
	}
}
