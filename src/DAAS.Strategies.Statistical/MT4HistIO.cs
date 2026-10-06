using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Lec787cf62814252c91aa0f65LaLa895;

namespace DAAS.Strategies.Statistical;

public class MT4HistIO
{
	public string symbolName = string.Empty;

	private int int_0 = 60;

	public int digits = 2;

	public List<MqlRates> bars = new List<MqlRates>();

	public bool LoadBarsFromFile(string filename, int UTCshift = 0, int max_bars = 100)
	{
		if (!File.Exists(filename))
		{
			return false;
		}
		bars.Clear();
		try
		{
			using FileStream input = File.OpenRead(filename);
			BinaryReader binaryReader = new BinaryReader(input);
			try
			{
				binaryReader.ReadInt32();
				binaryReader.ReadChars(64);
				binaryReader.ReadChars(12);
				int_0 = binaryReader.ReadInt32();
				digits = binaryReader.ReadInt32();
				binaryReader.ReadInt32();
				binaryReader.ReadInt32();
				binaryReader.ReadChars(52);
				while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length - 59L)
				{
					MqlRates mqlRates = new MqlRates();
					mqlRates.time = GClass34.smethod_0(binaryReader.ReadInt64());
					if (UTCshift != 0)
					{
						mqlRates.time = mqlRates.time - new TimeSpan(UTCshift, 0, 0) + (DateTime.Now - DateTime.UtcNow);
					}
					mqlRates.open = binaryReader.ReadDouble();
					mqlRates.high = binaryReader.ReadDouble();
					mqlRates.low = binaryReader.ReadDouble();
					mqlRates.close = binaryReader.ReadDouble();
					mqlRates.tick_volume = binaryReader.ReadInt64();
					mqlRates.spread = binaryReader.ReadInt32();
					mqlRates.real_volume = binaryReader.ReadInt64();
					bars.Insert(0, mqlRates);
				}
			}
			finally
			{
				((IDisposable)binaryReader).Dispose();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(Class439.smethod_0(-435319922) + filename + Class439.smethod_0(-435319910) + ex.Message);
			return false;
		}
		if (bars.Count > max_bars)
		{
			bars.RemoveRange(max_bars, bars.Count - max_bars);
		}
		return true;
	}

	public void SaveBarsToFile(string filename, int max_bars = 100)
	{
		int value = 401;
		string text = Class439.smethod_0(-435319937);
		using FileStream output = File.OpenWrite(filename);
		BinaryWriter binaryWriter = new BinaryWriter(output);
		try
		{
			binaryWriter.Write(value);
			binaryWriter.Write(text.ToCharArray());
			binaryWriter.Write(new string(' ', 64 - text.Length).ToCharArray());
			binaryWriter.Write(symbolName.ToCharArray());
			binaryWriter.Write(new string(' ', 12 - symbolName.Length).ToCharArray());
			binaryWriter.Write(int_0);
			binaryWriter.Write(digits);
			binaryWriter.Write(0);
			binaryWriter.Write(0);
			binaryWriter.Write(new byte[52]);
			for (int num = Math.Min(bars.Count - 1, max_bars); num >= 0; num--)
			{
				long value2 = (long)GClass34.smethod_1(bars[num].time);
				binaryWriter.Write(value2);
				binaryWriter.Write(bars[num].open);
				binaryWriter.Write(bars[num].high);
				binaryWriter.Write(bars[num].low);
				binaryWriter.Write(bars[num].close);
				binaryWriter.Write(bars[num].tick_volume);
				binaryWriter.Write(bars[num].spread);
				binaryWriter.Write(bars[num].real_volume);
			}
		}
		finally
		{
			((IDisposable)binaryWriter).Dispose();
		}
	}

	private static string smethod_0()
	{
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20294\u20292".Replace("\u2029", "")), bool_0: true), null);
	}

	private static string smethod_1(string string_0, string string_1, string string_2, string string_3)
	{
		string text = Class492.smethod_20();
		string s = text + string_0 + string_2 + string_3 + Class439.smethod_0(-435384431) + DateTime.UtcNow.Month;
		byte[] bytes = new UTF8Encoding().GetBytes(s);
		return BitConverter.ToString(((HashAlgorithm)CryptoConfig.CreateFromName(Class439.smethod_0(-435405049))).ComputeHash(bytes)).Replace(Class439.smethod_0(-435405027), string.Empty).ToLower();
	}

	private static byte[] smethod_2(string string_0, string string_1)
	{
		object[] object_ = new object[2] { string_0, string_1 };
		return (byte[])Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20294\u20293".Replace("\u2029", "")), bool_0: true), object_);
	}

	private static string smethod_3(string string_0, string string_1)
	{
		Encoding uTF = Encoding.UTF8;
		try
		{
			RijndaelManaged rijndaelManaged = new RijndaelManaged();
			rijndaelManaged.KeySize = 256;
			rijndaelManaged.BlockSize = 128;
			rijndaelManaged.Padding = PaddingMode.PKCS7;
			rijndaelManaged.Mode = CipherMode.CBC;
			rijndaelManaged.Key = uTF.GetBytes(string_1);
			rijndaelManaged.GenerateIV();
			ICryptoTransform cryptoTransform = rijndaelManaged.CreateEncryptor(rijndaelManaged.Key, rijndaelManaged.IV);
			byte[] bytes = uTF.GetBytes(string_0);
			string text = Convert.ToBase64String(cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length));
			string empty = string.Empty;
			empty = BitConverter.ToString(smethod_2(Convert.ToBase64String(rijndaelManaged.IV) + text, string_1)).Replace(Class439.smethod_0(-435405027), string.Empty).ToLower();
			Dictionary<string, object> obj = new Dictionary<string, object>
			{
				{
					Class439.smethod_0(-435385325),
					Convert.ToBase64String(rijndaelManaged.IV)
				},
				{
					Class439.smethod_0(-435406139),
					text
				},
				{
					Class439.smethod_0(-435384344),
					empty
				}
			};
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return Convert.ToBase64String(uTF.GetBytes(javaScriptSerializer.Serialize(obj)));
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	private static string smethod_4(string string_0, string string_1)
	{
		object[] object_ = new object[2] { string_0, string_1 };
		return (string)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20294\u20294".Replace("\u2029", "")), bool_0: true), object_);
	}

	public bool loadBarsFromServer(string symbolName)
	{
		object[] object_ = new object[2] { this, symbolName };
		return (bool)Class557.smethod_3().method_63(Class557.smethod_1(), L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20294\u20295".Replace("\u2029", "")), bool_0: true), object_);
	}
}
