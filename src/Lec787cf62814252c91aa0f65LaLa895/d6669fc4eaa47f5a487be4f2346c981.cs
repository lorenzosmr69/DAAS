using System;
using System.IO;
using System.Reflection;

namespace Lec787cf62814252c91aa0f65LaLa895;

public class d6669fc4eaa47f5a487be4f2346c981
{
	public static byte[] Sc4e369cc7cb2d2ef796daa27a04Scb(Stream stream_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] result = default(byte[]);
		try
		{
			stream_0.CopyTo(memoryStream);
			while (true)
			{
				IL_0082:
				int num = 1;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)num ^ 0x727CE65u) % 3)
					{
					case 1u:
						goto IL_000f;
					default:
						goto end_IL_0065;
					case 2u:
						break;
					case 0u:
						goto end_IL_0065;
					}
					goto IL_0082;
					IL_000f:
					result = memoryStream.ToArray();
					uint num3 = num2;
					uint[] array = new uint[4];
					array[0] = 434u;
					array[1] = 4294967114u + array[0];
					array[2] = 679 + array[1] - array[0];
					array[3] = (uint)(-95 + (int)array[2] + (int)array[1]) - array[0];
					uint num4 = (uint)((int)num3 / (int)array[3]);
					num = (int)(num4 - 545672);
					continue;
					end_IL_0065:
					break;
				}
				break;
			}
		}
		finally
		{
			if (memoryStream != null)
			{
				while (true)
				{
					IL_0101:
					int num5 = 1;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)num5 ^ 0x727CE65u) % 3)
						{
						case 1u:
							goto IL_008c;
						default:
							goto end_IL_00e4;
						case 2u:
							break;
						case 0u:
							goto end_IL_00e4;
						}
						goto IL_0101;
						IL_008c:
						((IDisposable)memoryStream).Dispose();
						uint num6 = num2;
						uint[] array = new uint[4];
						array[0] = 245u;
						array[1] = 645 - array[0];
						array[2] = 816 - array[1] - array[0];
						array[3] = 380 - array[2] + array[1] - array[0];
						uint num7 = (uint)((int)num6 / (int)array[3]);
						num5 = (int)(num7 - 329799);
						continue;
						end_IL_00e4:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	public static void Se916572424343S5291b4S7305cc65d()
	{
		global::_003CModule_003E.aafdfe9a05e62fad08e841fd521de96 = new string[0];
		string text = default(string);
		StreamReader streamReader = default(StreamReader);
		while (true)
		{
			int num = 1;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)num ^ 0x727CE65u) % 7)
				{
				case 6u:
				{
					int num8;
					if ((text = streamReader.ReadLine()) != null)
					{
						num = 2;
						num8 = 2;
					}
					else
					{
						num = 6;
						num8 = 6;
					}
					continue;
				}
				case 5u:
				{
					global::_003CModule_003E.aafdfe9a05e62fad08e841fd521de96[global::_003CModule_003E.aafdfe9a05e62fad08e841fd521de96.Length - 1] = text;
					uint num6 = num2;
					uint[] array = new uint[5];
					array[0] = 276u;
					array[1] = 425 - array[0];
					array[2] = 802 - array[1] - array[0];
					array[3] = 246 - array[2] + array[1] + array[0];
					array[4] = 673 + array[3] - array[2] - array[1] - array[0];
					uint num7 = (uint)((int)num6 / (int)array[4]);
					num = (int)(num7 - 727559);
					continue;
				}
				case 4u:
					Array.Resize(ref global::_003CModule_003E.aafdfe9a05e62fad08e841fd521de96, global::_003CModule_003E.aafdfe9a05e62fad08e841fd521de96.Length + 1);
					num = 13;
					continue;
				case 3u:
				{
					uint num5 = (uint)((int)num2 / 1463209332);
					num = (int)num5 - -12;
					continue;
				}
				case 1u:
				{
					streamReader = new StreamReader(new MemoryStream(Lb30cf0b4db393e3c6f64489Le3a3.S41ab8a2674d76445d68SSc1885cd0(Sc4e369cc7cb2d2ef796daa27a04Scb(Assembly.GetCallingAssembly().GetManifestResourceStream("\u2029H\u2029b\u2029b\u20291\u20295\u20298\u20294\u2029b\u2029c\u2029b\u2029c\u2029H\u2029a\u2029e\u20297\u20291\u2029d\u2029f\u2029e\u2029b\u2029d\u2029a\u20299\u2029e\u20293\u2029c\u2029b\u20291\u2029c\u2029f\u2029b".Replace("\u2029", ""))), 1)));
					uint num3 = num2;
					uint[] array = new uint[5];
					array[0] = 461u;
					array[1] = 894 - array[0];
					array[2] = 164 + array[1] - array[0];
					array[3] = 383 - array[2] - array[1] + array[0];
					array[4] = 99 + array[3] - array[2] + array[1] - array[0];
					uint num4 = (uint)((int)num3 / (int)array[4]);
					num = (int)(num4 - 571660);
					continue;
				}
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
			}
		}
	}
}
