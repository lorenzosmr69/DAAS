using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

internal static class Class431
{
	private static class Class432
	{
		internal static readonly Dictionary<string, Assembly> dictionary_0 = new Dictionary<string, Assembly>(StringComparer.Ordinal);
	}

	private struct Struct86
	{
		public Version version_0;

		public bool bool_0;

		public string string_0;

		public string string_1;

		public bool bool_1;

		public string string_2;

		public bool bool_2;

		public Struct86(string string_3)
		{
			this = default(Struct86);
			version_0 = new Version();
			string_0 = string.Empty;
			string[] array = string_3.Split(',');
			foreach (string text in array)
			{
				string text2 = text.Trim();
				if (text2.StartsWith(Class439.smethod_0(-435268381), StringComparison.OrdinalIgnoreCase))
				{
					version_0 = new Version(text2.Substring(Class439.smethod_0(-435268381).Length));
					bool_0 = true;
				}
				else if (text2.StartsWith(Class439.smethod_0(-435268366), StringComparison.OrdinalIgnoreCase))
				{
					string_1 = text2.Substring(Class439.smethod_0(-435268366).Length);
					if (string_1.Equals(Class439.smethod_0(-435268403), StringComparison.OrdinalIgnoreCase))
					{
						string_1 = null;
					}
					bool_1 = true;
				}
				else if (text2.StartsWith(Class439.smethod_0(-435268385), StringComparison.OrdinalIgnoreCase))
				{
					string_2 = text2.Substring(Class439.smethod_0(-435268385).Length);
					if (string_2.Equals(Class439.smethod_0(-435394885), StringComparison.OrdinalIgnoreCase))
					{
						string_2 = null;
					}
					bool_2 = true;
				}
				else
				{
					string_0 = text2;
				}
			}
		}

		public string method_0(bool bool_3)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string_0);
			if (bool_3)
			{
				stringBuilder.Append(Class439.smethod_0(-435268447)).Append(version_0);
			}
			stringBuilder.Append(Class439.smethod_0(-435268426)).Append(string_1 ?? Class439.smethod_0(-435268473)).Append(Class439.smethod_0(-435268463))
				.Append(string_2 ?? Class439.smethod_0(-435268487));
			return stringBuilder.ToString();
		}
	}

	private static class Class433
	{
		private struct Struct87
		{
			private readonly string string_0;

			private FileStream fileStream_0;

			public Struct87(string string_1)
			{
				this = default(Struct87);
				string_0 = string_1;
			}

			public bool method_0()
			{
				try
				{
					if (fileStream_0 != null)
					{
						return false;
					}
					fileStream_0 = new FileStream(string_0, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None, 128, FileOptions.DeleteOnClose);
				}
				catch
				{
					return false;
				}
				return true;
			}

			public void method_1()
			{
				Stopwatch stopwatch = null;
				int num = 25;
				int num2 = 250;
				while (!method_0())
				{
					if (stopwatch == null)
					{
						stopwatch = Stopwatch.StartNew();
					}
					else
					{
						if (!(stopwatch.Elapsed.TotalSeconds <= 300.0))
						{
							throw new TimeoutException(string.Format(Class439.smethod_0(-435268492), string_0));
						}
						if (num < num2)
						{
							num = Math.Min(num * 2, num2);
						}
					}
					Thread.Sleep(num);
				}
			}

			public void method_2()
			{
				if (fileStream_0 != null)
				{
					fileStream_0.Dispose();
					fileStream_0 = null;
				}
			}
		}

		internal sealed class Class434
		{
			public string string_0;

			private string string_1;

			public string string_2;

			public string string_3;

			public bool bool_0;

			public bool bool_1;

			public bool bool_2;

			public bool bool_3;

			public bool bool_4;

			public bool bool_5;

			public string string_4;

			private string string_5;

			public string method_0()
			{
				if (string_1 == null)
				{
					byte[] array = Convert.FromBase64String(string_0);
					string_1 = Encoding.UTF8.GetString(array, 0, array.Length);
				}
				return string_1;
			}

			public string method_1()
			{
				if (string_5 == null)
				{
					byte[] array = Convert.FromBase64String(string_4);
					string_5 = Encoding.UTF8.GetString(array, 0, array.Length);
				}
				return string_5;
			}
		}

		private sealed class Class435 : IEnumerable<Class434>, IEnumerator<Class434>, IDisposable, IEnumerable, IEnumerator
		{
			private int int_0;

			private Class434 class434_0;

			private int int_1;

			private string string_0;

			public string string_1;

			private string[] string_2;

			private string string_3;

			private int int_2;

			Class434 IEnumerator<Class434>.Current
			{
				[DebuggerHidden]
				get
				{
					return class434_0;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return class434_0;
				}
			}

			[DebuggerHidden]
			public Class435(int int_3)
			{
				int_0 = int_3;
				int_1 = Thread.CurrentThread.ManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			bool IEnumerator.MoveNext()
			{
				int num = int_0;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					int_0 = -1;
					goto IL_008f;
				}
				int_0 = -1;
				string text = Class439.smethod_0(-435268569);
				string_2 = text.Split(',');
				if (string_0 == null && !Class431.smethod_0())
				{
					return false;
				}
				string_3 = string_2[0];
				int_2 = 1;
				goto IL_009d;
				IL_008f:
				int_2 += 4;
				goto IL_009d;
				IL_009d:
				if (int_2 < string_2.Length)
				{
					string text2 = string_2[int_2];
					if (string_0 == null || text2.Equals(string_0, StringComparison.Ordinal))
					{
						Class434 @class = new Class434();
						@class.string_2 = string_3;
						@class.string_0 = text2;
						string text3 = string_2[int_2 + 1];
						int num2 = text3.IndexOf('|');
						if (num2 >= 0)
						{
							string text4 = text3.Substring(0, num2);
							text3 = text3.Substring(num2 + 1);
							@class.bool_0 = text4.IndexOf('a') != -1;
							@class.bool_1 = text4.IndexOf('b') != -1;
							@class.bool_2 = text4.IndexOf('c') != -1;
							@class.bool_5 = text4.IndexOf('f') != -1;
						}
						@class.string_3 = text3;
						@class.string_4 = string_2[int_2 + 2];
						class434_0 = @class;
						int_0 = 1;
						return true;
					}
					goto IL_008f;
				}
				return false;
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<Class434> IEnumerable<Class434>.GetEnumerator()
			{
				Class435 @class;
				if (int_0 == -2 && int_1 == Thread.CurrentThread.ManagedThreadId)
				{
					int_0 = 0;
					@class = this;
				}
				else
				{
					@class = new Class435(0);
				}
				@class.string_0 = string_1;
				return @class;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<Class434>)this).GetEnumerator();
			}
		}

		internal static IEnumerable<Class434> smethod_0(string string_0)
		{
			return new Class435(-2)
			{
				string_1 = string_0
			};
		}

		internal static byte[] smethod_1(Class434 class434_0)
		{
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(class434_0.string_3);
			if (manifestResourceStream == null)
			{
				return null;
			}
			int num = (int)manifestResourceStream.Length;
			byte[] array = new byte[num];
			manifestResourceStream.Read(array, 0, num);
			manifestResourceStream.Dispose();
			if (class434_0.bool_0)
			{
				array = smethod_9(array);
			}
			if (class434_0.bool_1)
			{
				array = smethod_8(array);
			}
			return array;
		}

		internal static string smethod_2(Class434 class434_0, bool bool_0, byte[] byte_0)
		{
			string path = (class434_0.bool_5 ? class434_0.string_3 : class434_0.string_2);
			string text = Path.Combine(Path.GetTempPath(), path);
			try
			{
				Directory.CreateDirectory(text);
			}
			catch
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
				text = Path.Combine(text, Class439.smethod_0(-435244050));
				text = Path.Combine(text, path);
				Directory.CreateDirectory(text);
				if (text == null)
				{
					throw;
				}
			}
			string text2 = Path.Combine(text, class434_0.method_1());
			Struct87 @struct = new Struct87(text2 + Class439.smethod_0(-435244037));
			@struct.method_1();
			try
			{
				if (!File.Exists(text2))
				{
					if (byte_0 == null)
					{
						byte_0 = smethod_1(class434_0);
					}
					File.WriteAllBytes(text2, byte_0);
					if (bool_0)
					{
						try
						{
							MoveFileEx(text2, null, 4);
							MoveFileEx(text, null, 4);
						}
						catch
						{
						}
					}
				}
			}
			finally
			{
				@struct.method_2();
			}
			return text2;
		}

		internal static void smethod_3(string string_0, bool bool_0)
		{
			bool flag = false;
			try
			{
				File.Delete(string_0);
				flag = true;
			}
			catch
			{
			}
			string directoryName = Path.GetDirectoryName(string_0);
			bool flag2 = false;
			try
			{
				Directory.Delete(directoryName);
				flag = true;
			}
			catch
			{
			}
			if (!bool_0)
			{
				return;
			}
			if (!flag)
			{
				try
				{
					MoveFileEx(string_0, null, 4);
				}
				catch
				{
				}
			}
			if (!flag2)
			{
				try
				{
					MoveFileEx(directoryName, null, 4);
				}
				catch
				{
				}
			}
		}
	}

	private sealed class Class436
	{
		private byte[] byte_0 = new byte[256];

		private int int_0;

		private int int_1;

		public Class436(byte[] byte_1)
		{
			int num = byte_1.Length;
			for (int_0 = 0; int_0 < 256; int_0++)
			{
				byte_0[int_0] = (byte)int_0;
			}
			int_1 = 0;
			for (int_0 = 0; int_0 < 256; int_0++)
			{
				int_1 = (int_1 + byte_1[int_0 % num] + byte_0[int_0]) & 0xFF;
				method_0(int_0, int_1);
			}
		}

		private void method_0(int int_2, int int_3)
		{
			byte b2 = byte_0[int_2];
			byte_0[int_2] = byte_0[int_3];
			byte_0[int_3] = b2;
		}

		public byte method_1()
		{
			int_0 = (int_0 + 1) & 0xFF;
			int_1 = (int_1 + byte_0[int_0]) & 0xFF;
			method_0(int_0, int_1);
			return byte_0[(byte)(byte_0[int_0] + byte_0[int_1])];
		}
	}

	private static bool smethod_0()
	{
		if (!smethod_1())
		{
			return false;
		}
		return true;
	}

	private static bool smethod_1()
	{
		StackTrace stackTrace = new StackTrace();
		Type type = (stackTrace.GetFrame(3)?.GetMethod())?.DeclaringType;
		if ((object)type == typeof(RuntimeMethodHandle))
		{
			return false;
		}
		if ((object)type == null)
		{
			return false;
		}
		if ((object)type.Assembly != typeof(Class431).Assembly)
		{
			return false;
		}
		return true;
	}

	internal static void smethod_2()
	{
		AppDomain.CurrentDomain.AssemblyResolve += smethod_4;
	}

	internal static Assembly smethod_3(string string_0)
	{
		return smethod_5(string_0);
	}

	private static Assembly smethod_4(object object_0, ResolveEventArgs resolveEventArgs_0)
	{
		return smethod_5(resolveEventArgs_0.Name);
	}

	private static Assembly smethod_5(string string_0)
	{
		Struct86 @struct = new Struct86(string_0.ToUpperInvariant());
		Class433.Class434 @class = null;
		string s = @struct.method_0(bool_3: false);
		string string_ = Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
		using (IEnumerator<Class433.Class434> enumerator = Class433.smethod_0(string_).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Class433.Class434 current = enumerator.Current;
				@class = current;
			}
		}
		if (@class == null)
		{
			return null;
		}
		Dictionary<string, Assembly> dictionary_ = Class432.dictionary_0;
		Assembly value;
		lock (dictionary_)
		{
			if (!dictionary_.TryGetValue(@class.string_3, out value))
			{
				byte[] array = Class433.smethod_1(@class);
				if (array == null)
				{
					return null;
				}
				bool flag;
				if (!(flag = @class.bool_2))
				{
					try
					{
						value = Assembly.Load(array);
					}
					catch (FileLoadException)
					{
						flag = true;
					}
					catch (BadImageFormatException)
					{
						flag = true;
					}
				}
				if (flag)
				{
					try
					{
						string assemblyFile = Class433.smethod_2(@class, bool_0: true, array);
						value = Assembly.LoadFrom(assemblyFile);
					}
					catch
					{
					}
				}
				dictionary_.Add(@class.string_3, value);
			}
		}
		return value;
	}

	private static int smethod_6(byte[] byte_0, int int_0)
	{
		return byte_0[int_0] | (byte_0[int_0 + 1] << 24) | (byte_0[int_0 + 2] << 8) | (byte_0[int_0 + 3] << 16);
	}

	private static int smethod_7(byte[] byte_0, int int_0)
	{
		return (byte_0[int_0] << 16) | (byte_0[int_0 + 1] << 24) | (byte_0[int_0 + 2] << 8) | byte_0[int_0 + 3];
	}

	private static byte[] smethod_8(byte[] byte_0)
	{
		int num = smethod_6(byte_0, 0);
		if (num != -1686991929)
		{
			throw new Exception();
		}
		int num2 = smethod_7(byte_0, 4);
		Stream stream = new MemoryStream(byte_0, writable: false);
		stream.Position = 8L;
		stream = new DeflateStream(stream, CompressionMode.Decompress);
		BinaryReader binaryReader = new BinaryReader(stream);
		byte_0 = binaryReader.ReadBytes(num2);
		binaryReader.Close();
		int num3 = byte_0.Length;
		if (num3 != num2)
		{
			throw new Exception();
		}
		return byte_0;
	}

	private static byte[] smethod_9(byte[] byte_0)
	{
		string s = Class439.smethod_0(-435244041);
		byte[] array = Convert.FromBase64String(s);
		Class142.smethod_1(array);
		Class436 @class = new Class436(array);
		int num = byte_0.Length;
		byte b2 = 0;
		byte b3 = 121;
		byte[] array2 = new byte[8] { 148, 68, 208, 52, 241, 93, 195, 220 };
		for (int i = 0; i != num; i++)
		{
			if (b2 == 0)
			{
				b3 = @class.method_1();
			}
			b2++;
			if (b2 == 32)
			{
				b2 = 0;
			}
			byte_0[i] ^= (byte)(b3 ^ array2[(i >> 2) & 3] ^ array2[b2 & 3]);
		}
		return byte_0;
	}

	[DllImport("kernel32.dll")]
	private static extern bool MoveFileEx(string string_0, string string_1, int int_0);
}
