using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Lec787cf62814252c91aa0f65LaLa895;

internal class _003CModule_003E
{
	public static Hashtable Sd4ea639b92S41b2a84b4a2e47ce1987;

	public static string[] aafdfe9a05e62fad08e841fd521de96;

	public static Hashtable Edc15f29c2c21ed81bbdfeEfEae39cE;

	static _003CModule_003E()
	{
		Oab7cO14601261e5cb16258c5ca1O8e5();
		Class200.smethod_0();
		Class431.smethod_2();
		d6669fc4eaa47f5a487be4f2346c981.Se916572424343S5291b4S7305cc65d();
	}

	internal static void Oab7cO14601261e5cb16258c5ca1O8e5()
	{
		// Self-integrity check (MD5 of own file vs appended 32-byte trailer) NEUTRALIZED:
		// the app is legitimately rebuilt from source, so this anti-tamper self-kill is disabled.
	}

	internal static string O67ae112d6c0a98a8e291ccb71a6d8cd(byte[] byte_0)
	{
		byte_0 = new MD5CryptoServiceProvider().ComputeHash(byte_0);
		StringBuilder stringBuilder = default(StringBuilder);
		byte b2 = default(byte);
		int num5 = default(int);
		byte[] array = default(byte[]);
		while (true)
		{
			int num = 1;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)num ^ 0x4E10F162u) % 10)
				{
				case 9u:
				{
					stringBuilder = new StringBuilder();
					uint num12 = num2;
					uint[] array2 = new uint[3];
					array2[0] = 230u;
					array2[1] = 4294967267u + array2[0];
					array2[2] = 778 - array2[1] - array2[0];
					uint num13 = (uint)((int)num12 / (int)array2[2]);
					num = (int)(num13 - 3774390);
					continue;
				}
				case 8u:
				{
					uint num11 = (uint)((int)num2 / 1463209332);
					num = (int)num11 - -61;
					continue;
				}
				case 7u:
				{
					stringBuilder.Append(b2.ToString("x2").ToLower());
					uint num14 = num2;
					uint[] array2 = new uint[5];
					array2[0] = 456u;
					array2[1] = 847 - array2[0];
					array2[2] = (uint)(-442 + (int)array2[1]) + array2[0];
					array2[3] = 1598 - array2[2] - array2[1] - array2[0];
					array2[4] = 368 + array2[3] + array2[2] - array2[1] - array2[0];
					uint num15 = (uint)((int)num14 / (int)array2[4]);
					num = (int)(num15 - 4815135);
					continue;
				}
				case 5u:
				{
					int num10;
					if (num5 < array.Length)
					{
						num = 63;
						num10 = 63;
					}
					else
					{
						num = 2;
						num10 = 2;
					}
					continue;
				}
				case 4u:
				{
					num5++;
					uint num8 = num2;
					uint[] array2 = new uint[5];
					array2[0] = 261u;
					array2[1] = 591 - array2[0];
					array2[2] = 492 - array2[1] + array2[0];
					array2[3] = (uint)(-363 + (int)array2[2] + (int)array2[1]) - array2[0];
					array2[4] = 279 + array2[3] + array2[2] - array2[1] - array2[0];
					uint num9 = (uint)((int)num8 / (int)array2[4]);
					num = (int)(num9 - 5457160);
					continue;
				}
				case 3u:
					b2 = array[num5];
					num = 3;
					continue;
				case 2u:
				{
					num5 = 0;
					uint num6 = num2;
					uint[] array2 = new uint[5];
					array2[0] = 463u;
					array2[1] = 4294967099u + array2[0];
					array2[2] = 610 + array2[1] - array2[0];
					array2[3] = (uint)(-119 - (int)array2[2] + (int)array2[1]) + array2[0];
					array2[4] = 550 + array2[3] - array2[2] + array2[1] - array2[0];
					uint num7 = (uint)((int)num6 / (int)array2[4]);
					num = (int)(num7 - 9560096);
					continue;
				}
				case 1u:
				{
					array = byte_0;
					uint num3 = num2;
					uint[] array2 = new uint[4];
					array2[0] = 426u;
					array2[1] = 13 + array2[0];
					array2[2] = (uint)(-534 + (int)array2[1]) + array2[0];
					array2[3] = (uint)(-170 + (int)array2[2] + (int)array2[1]) - array2[0];
					uint num4 = (uint)((int)num3 / (int)array2[3]);
					num = (int)(num4 - 7527140);
					continue;
				}
				case 0u:
					break;
				default:
					return stringBuilder.ToString();
				}
				break;
			}
		}
	}
}
