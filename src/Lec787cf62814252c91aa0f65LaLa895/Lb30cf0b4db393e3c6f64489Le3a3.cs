using System;
using System.Linq;

namespace Lec787cf62814252c91aa0f65LaLa895;

public class Lb30cf0b4db393e3c6f64489Le3a3
{
	public static byte[] S41ab8a2674d76445d68SSc1885cd0(byte[] byte_0, int int_0)
	{
		byte[] second = new byte[1] { (byte)int_0 };
		int num15 = default(int);
		int num22 = default(int);
		uint num19 = default(uint);
		int num16 = default(int);
		byte[] array2 = default(byte[]);
		uint num6 = default(uint);
		int num5 = default(int);
		byte[] array5 = default(byte[]);
		int num41 = default(int);
		int[] array4 = default(int[]);
		int num124 = default(int);
		int num36 = default(int);
		int num29 = default(int);
		uint num7 = default(uint);
		int num12 = default(int);
		uint num96 = default(uint);
		uint num115 = default(uint);
		byte[] array = default(byte[]);
		while (true)
		{
			int num = 122;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)num ^ 0x727CE65u) % 113)
				{
				case 112u:
				{
					int num81;
					if (num15 <= num22 - 1)
					{
						num = 18;
						num81 = 18;
					}
					else
					{
						num = 113;
						num81 = 113;
					}
					continue;
				}
				case 111u:
				{
					num19 >>= 1;
					uint num74 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 337u;
					array3[1] = 4294967164u + array3[0];
					array3[2] = 1023 - array3[1] - array3[0];
					array3[3] = 286 - array3[2] + array3[1] + array3[0];
					array3[4] = 1194 - array3[3] - array3[2] - array3[1] + array3[0];
					uint num75 = (uint)((int)num74 / (int)array3[4]);
					num = (int)(num75 - 241035);
					continue;
				}
				case 110u:
				{
					num16++;
					uint num173 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 412u;
					array3[1] = 9 + array3[0];
					array3[2] = 394 - array3[1] + array3[0];
					array3[3] = 1402 - array3[2] - array3[1] - array3[0];
					uint num174 = (uint)((int)num173 / (int)array3[3]);
					num = (int)(num174 - 652417);
					continue;
				}
				case 109u:
				{
					num15++;
					uint num171 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 122u;
					array3[1] = 330 - array3[0];
					array3[2] = 828 - array3[1] - array3[0];
					uint num172 = (uint)((int)num171 / (int)array3[2]);
					num = (int)(num172 - 241037);
					continue;
				}
				case 108u:
					array2[num15] = byte_0[num16];
					num = 30;
					continue;
				case 107u:
				{
					num19 = 1u;
					uint num101 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 139u;
					array3[1] = 332 + array3[0];
					array3[2] = 859 - array3[1] - array3[0];
					array3[3] = 897 - array3[2] - array3[1] + array3[0];
					uint num102 = (uint)((int)num101 / (int)array3[3]);
					num = (int)(num102 - 379790);
					continue;
				}
				case 106u:
				{
					num16 += 4;
					uint num112 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 193u;
					array3[1] = 137 + array3[0];
					array3[2] = 122 + array3[1] - array3[0];
					array3[3] = (uint)(-573 + (int)array3[2] + (int)array3[1]) + array3[0];
					array3[4] = 764 - array3[3] - array3[2] + array3[1] - array3[0];
					uint num113 = (uint)((int)num112 / (int)array3[4]);
					num = (int)(num113 - 277132);
					continue;
				}
				case 105u:
				{
					int num61;
					if (num19 != 1)
					{
						num = 31;
						num61 = 31;
					}
					else
					{
						num = 29;
						num61 = 29;
					}
					continue;
				}
				case 104u:
				{
					uint num51 = (uint)((int)num2 / -325604167);
					num = (int)num51 - -70;
					continue;
				}
				case 103u:
					num6 = (uint)(((num6 >> 8) & 0xFFFFu) | (byte_0[num16 + 2] << 16) | (byte_0[num16 + 3] << 24));
					num = 19;
					continue;
				case 102u:
				{
					uint num179 = (uint)((int)num2 / 1250653309);
					num = (int)num179 - -70;
					continue;
				}
				case 101u:
				{
					num6 = (uint)(((num6 >> 8) & 0xFFFFu) | (byte_0[num16 + 2] << 16));
					uint num180 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 174u;
					array3[1] = 414 - array3[0];
					array3[2] = 340 + array3[1] - array3[0];
					array3[3] = (uint)(-126 + (int)array3[2] - (int)array3[1]) + array3[0];
					uint num181 = (uint)((int)num180 / (int)array3[3]);
					num = (int)(num181 - 560960);
					continue;
				}
				case 100u:
				{
					int num149;
					if (num5 >= num15 - 3)
					{
						num = 22;
						num149 = 22;
					}
					else
					{
						num = 8;
						num149 = 8;
					}
					continue;
				}
				case 99u:
				{
					array5[num41] = 1;
					uint num147 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 349u;
					array3[1] = 758 - array3[0];
					array3[2] = 442 - array3[1] + array3[0];
					array3[3] = (uint)(-138 + (int)array3[2] + (int)array3[1]) - array3[0];
					array3[4] = 1264 + array3[3] - array3[2] - array3[1] - array3[0];
					uint num148 = (uint)((int)num147 / (int)array3[4]);
					num = (int)(num148 - 280465);
					continue;
				}
				case 98u:
				{
					array4[num41] = num5;
					uint num137 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 398u;
					array3[1] = 4294967106u + array3[0];
					array3[2] = 496 + array3[1] - array3[0];
					array3[3] = 1015 - array3[2] - array3[1] - array3[0];
					uint num138 = (uint)((int)num137 / (int)array3[3]);
					num = (int)(num138 - 1165506);
					continue;
				}
				case 97u:
				{
					num41 = ((num124 >> 12) ^ num124) & 0xFFF;
					uint num135 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 136u;
					array3[1] = 564 - array3[0];
					array3[2] = (uint)(-238 + (int)array3[1]) + array3[0];
					array3[3] = 1362 - array3[2] - array3[1] - array3[0];
					array3[4] = 406 + array3[3] - array3[2] - array3[1] + array3[0];
					uint num136 = (uint)((int)num135 / (int)array3[4]);
					num = (int)(num136 - 461706);
					continue;
				}
				case 96u:
				{
					num124 = array2[num5] | (array2[num5 + 1] << 8) | (array2[num5 + 2] << 16);
					uint num125 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 362u;
					array3[1] = 651 - array3[0];
					array3[2] = 297 + array3[1] - array3[0];
					array3[3] = (uint)(-32 + (int)array3[2] - (int)array3[1]) + array3[0];
					uint num126 = (uint)((int)num125 / (int)array3[3]);
					num = (int)(num126 - 453006);
					continue;
				}
				case 95u:
					num5++;
					num = 11;
					continue;
				case 94u:
				{
					uint num114 = (uint)((int)num2 / -593373304);
					num = (int)num114 - -23;
					continue;
				}
				case 93u:
				{
					int num103;
					int num104;
					if (num36 != 1)
					{
						num103 = 16;
						num104 = 16;
					}
					else
					{
						num103 = 9;
						num104 = 9;
					}
					num = num103 ^ ((int)num2 / -1852106355);
					continue;
				}
				case 92u:
				{
					num19 >>= 1;
					uint num90 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 259u;
					array3[1] = 4294967162u + array3[0];
					array3[2] = 581 - array3[1] - array3[0];
					array3[3] = 721 - array3[2] - array3[1] - array3[0];
					array3[4] = (uint)(-527 + (int)array3[3] + (int)array3[2] + (int)array3[1]) + array3[0];
					uint num91 = (uint)((int)num90 / (int)array3[4]);
					num = (int)(num91 - 618796);
					continue;
				}
				case 91u:
				{
					num16++;
					uint num88 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 105u;
					array3[1] = 237 - array3[0];
					array3[2] = 507 - array3[1] + array3[0];
					array3[3] = 836 - array3[2] - array3[1] + array3[0];
					array3[4] = (uint)(-706 + (int)array3[3] + (int)array3[2] + (int)array3[1]) - array3[0];
					uint num89 = (uint)((int)num88 / (int)array3[4]);
					num = (int)(num89 - 923440);
					continue;
				}
				case 90u:
				{
					num15++;
					uint num92 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 354u;
					array3[1] = 661 - array3[0];
					array3[2] = 349 + array3[1] - array3[0];
					array3[3] = 1116 - array3[2] - array3[1] - array3[0];
					uint num93 = (uint)((int)num92 / (int)array3[3]);
					num = (int)(num93 - 784623);
					continue;
				}
				case 89u:
				{
					num15 = 0;
					uint num82 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 215u;
					array3[1] = 560 - array3[0];
					array3[2] = 935 - array3[1] - array3[0];
					uint num83 = (uint)((int)num82 / (int)array3[2]);
					num = (int)(num83 - 320103);
					continue;
				}
				case 88u:
				{
					int num73;
					if (num15 <= num29)
					{
						num = 119;
						num73 = 119;
					}
					else
					{
						num = 27;
						num73 = 27;
					}
					continue;
				}
				case 87u:
				{
					uint num76 = (uint)((int)num2 / -733318432);
					num = (int)num76 - -70;
					continue;
				}
				case 86u:
					num5 = num15 - 1;
					num = 0;
					continue;
				case 85u:
					num6 = (uint)(byte_0[num16] | (byte_0[num16 + 1] << 8) | (byte_0[num16 + 2] << 16) | (byte_0[num16 + 3] << 24));
					num = 1;
					continue;
				case 84u:
				{
					uint num70 = (uint)((int)num2 / 647071759);
					num = (int)num70 - -1;
					continue;
				}
				case 83u:
				{
					num6 = (uint)(byte_0[num16] | (byte_0[num16 + 1] << 8) | (byte_0[num16 + 2] << 16));
					uint num62 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 132u;
					array3[1] = 130 + array3[0];
					array3[2] = (uint)(-4 + (int)array3[1]) - array3[0];
					uint num63 = (uint)((int)num62 / (int)array3[2]);
					num = (int)(num63 - 952764);
					continue;
				}
				case 82u:
				{
					int num50;
					if (num5 < num15 - num7)
					{
						num = 62;
						num50 = 62;
					}
					else
					{
						num = 4;
						num50 = 4;
					}
					continue;
				}
				case 81u:
				{
					num6 = (uint)(((num6 >> 8) & 0xFFFFu) | (array2[num5 + 3] << 16));
					uint num52 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 392u;
					array3[1] = 4294967025u + array3[0];
					array3[2] = 145 - array3[1] + array3[0];
					array3[3] = 872 - array3[2] + array3[1] - array3[0];
					array3[4] = 265 + array3[3] - array3[2] - array3[1] + array3[0];
					uint num53 = (uint)((int)num52 / (int)array3[4]);
					num = (int)(num53 - 393599);
					continue;
				}
				case 80u:
				{
					array5[num41] = 1;
					uint num44 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 218u;
					array3[1] = 531 - array3[0];
					array3[2] = (uint)(-232 + (int)array3[1]) + array3[0];
					array3[3] = (uint)(-218 + (int)array3[2] + (int)array3[1]) - array3[0];
					array3[4] = 1466 - array3[3] - array3[2] - array3[1] - array3[0];
					uint num45 = (uint)((int)num44 / (int)array3[4]);
					num = (int)(num45 - 260918);
					continue;
				}
				case 79u:
				{
					array4[num41] = num5;
					uint num42 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 307u;
					array3[1] = 546 - array3[0];
					array3[2] = 528 + array3[1] - array3[0];
					uint num43 = (uint)((int)num42 / (int)array3[2]);
					num = (int)(num43 - 260917);
					continue;
				}
				case 78u:
				{
					num41 = (int)(((num6 >> 12) ^ num6) & 0xFFF);
					uint num46 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 295u;
					array3[1] = 728 - array3[0];
					array3[2] = (uint)(-292 + (int)array3[1]) + array3[0];
					array3[3] = 26 + array3[2] - array3[1] + array3[0];
					uint num47 = (uint)((int)num46 / (int)array3[3]);
					num = (int)(num47 - 370466);
					continue;
				}
				case 77u:
					num5++;
					num = 57;
					continue;
				case 76u:
				{
					uint num4 = (uint)((int)num2 / 440849760);
					num = (int)num4 - -5;
					continue;
				}
				case 75u:
				{
					num6 = (uint)(array2[num5 + 1] | (array2[num5 + 2] << 8) | (array2[num5 + 3] << 16));
					uint num182 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 272u;
					array3[1] = 4294967170u + array3[0];
					array3[2] = 563 + array3[1] - array3[0];
					array3[3] = 1080 - array3[2] - array3[1] - array3[0];
					uint num183 = (uint)((int)num182 / (int)array3[3]);
					num = (int)(num183 - 533489);
					continue;
				}
				case 74u:
				{
					int num177;
					int num178;
					if (num36 == 1)
					{
						num177 = 60;
						num178 = 60;
					}
					else
					{
						num177 = 6;
						num178 = 6;
					}
					num = num177 ^ ((int)num2 / -1390832565);
					continue;
				}
				case 73u:
				{
					num15 += (int)num7;
					uint num175 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 134u;
					array3[1] = 424 - array3[0];
					array3[2] = 569 - array3[1] + array3[0];
					array3[3] = (uint)(-586 + (int)array3[2] + (int)array3[1]) + array3[0];
					array3[4] = 23 - array3[3] + array3[2] + array3[1] - array3[0];
					uint num176 = (uint)((int)num175 / (int)array3[4]);
					num = (int)(num176 - 351989);
					continue;
				}
				case 72u:
				{
					int num170;
					if (num12 >= num7)
					{
						num = 50;
						num170 = 50;
					}
					else
					{
						num = 49;
						num170 = 49;
					}
					continue;
				}
				case 71u:
				{
					num16 = ebeb9c2dcfa7618ceb8e06bfbefb6f1(byte_0);
					uint num168 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 160u;
					array3[1] = 75 + array3[0];
					array3[2] = 889 - array3[1] - array3[0];
					array3[3] = 1316 - array3[2] - array3[1] - array3[0];
					uint num169 = (uint)((int)num168 / (int)array3[3]);
					num = (int)(num169 - 281143);
					continue;
				}
				case 70u:
					array2[num15 + num12] = array2[num96 + num12];
					num = 116;
					continue;
				case 69u:
				{
					uint num167 = (uint)((int)num2 / -1625985034);
					num = (int)num167 - -51;
					continue;
				}
				case 68u:
				{
					num12 = 3;
					uint num165 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 456u;
					array3[1] = 4294967280u + array3[0];
					array3[2] = 343 - array3[1] + array3[0];
					array3[3] = 1712 - array3[2] - array3[1] - array3[0];
					array3[4] = (uint)(-393 - (int)array3[3] + (int)array3[2] + (int)array3[1]) + array3[0];
					uint num166 = (uint)((int)num165 / (int)array3[4]);
					num = (int)(num166 - 296363);
					continue;
				}
				case 67u:
				{
					array2[num15 + 2] = array2[num96 + 2];
					uint num163 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 423u;
					array3[1] = 678 - array3[0];
					array3[2] = 838 - array3[1] - array3[0];
					uint num164 = (uint)((int)num163 / (int)array3[2]);
					num = (int)(num164 - 750252);
					continue;
				}
				case 66u:
				{
					array2[num15 + 1] = array2[num96 + 1];
					uint num161 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 277u;
					array3[1] = 551 - array3[0];
					array3[2] = 219 - array3[1] + array3[0];
					uint num162 = (uint)((int)num161 / (int)array3[2]);
					num = (int)(num162 - 540710);
					continue;
				}
				case 65u:
					array2[num15] = array2[num96];
					num = 53;
					continue;
				case 64u:
					num96 = (uint)(num15 - num115);
					num = 42;
					continue;
				case 63u:
				{
					num16 += 4;
					uint num159 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 172u;
					array3[1] = 642 - array3[0];
					array3[2] = (uint)(-146 + (int)array3[1]) - array3[0];
					array3[3] = 1161 - array3[2] - array3[1] - array3[0];
					uint num160 = (uint)((int)num159 / (int)array3[3]);
					num = (int)(num160 - 327066);
					continue;
				}
				case 62u:
				{
					num7 = ((num6 >> 7) & 0xFF) + 3;
					uint num157 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 112u;
					array3[1] = 308 - array3[0];
					array3[2] = 38 + array3[1] + array3[0];
					array3[3] = 602 - array3[2] - array3[1] + array3[0];
					uint num158 = (uint)((int)num157 / (int)array3[3]);
					num = (int)(num158 - 697920);
					continue;
				}
				case 61u:
					num115 = num6 >> 15;
					num = 41;
					continue;
				case 60u:
				{
					uint num156 = (uint)((int)num2 / -1496278149);
					num = (int)num156 - -43;
					continue;
				}
				case 59u:
				{
					num16 += 3;
					uint num154 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 200u;
					array3[1] = 671 - array3[0];
					array3[2] = 519 - array3[1] + array3[0];
					uint num155 = (uint)((int)num154 / (int)array3[2]);
					num = (int)(num155 - 484022);
					continue;
				}
				case 58u:
				{
					num7 = ((num6 >> 2) & 0x1F) + 2;
					uint num152 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 113u;
					array3[1] = 237 - array3[0];
					array3[2] = 422 + array3[1] - array3[0];
					array3[3] = 693 - array3[2] + array3[1] - array3[0];
					uint num153 = (uint)((int)num152 / (int)array3[3]);
					num = (int)(num153 - 442942);
					continue;
				}
				case 57u:
				{
					num115 = (num6 >> 7) & 0x1FFFFu;
					uint num150 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 369u;
					array3[1] = 4294967080u + array3[0];
					array3[2] = 1004 - array3[1] - array3[0];
					array3[3] = 212 + array3[2] - array3[1] - array3[0];
					uint num151 = (uint)((int)num150 / (int)array3[3]);
					num = (int)(num151 - 697915);
					continue;
				}
				case 56u:
				{
					int num146;
					if ((num6 & 0x7F) != 3)
					{
						num = 34;
						num146 = 34;
					}
					else
					{
						num = 46;
						num146 = 46;
					}
					continue;
				}
				case 55u:
				{
					uint num145 = (uint)((int)num2 / -2130437817);
					num = (int)num145 - -43;
					continue;
				}
				case 54u:
				{
					num16 += 2;
					uint num143 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 400u;
					array3[1] = 4294967047u + array3[0];
					array3[2] = (uint)(-144 + (int)array3[1]) + array3[0];
					uint num144 = (uint)((int)num143 / (int)array3[2]);
					num = (int)(num144 - 294929);
					continue;
				}
				case 53u:
				{
					num22 = c7bf45c2fb3a5b8ff85e14700831e8(byte_0);
					uint num141 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 260u;
					array3[1] = 464 - array3[0];
					array3[2] = (uint)(-362 + (int)array3[1]) + array3[0];
					uint num142 = (uint)((int)num141 / (int)array3[2]);
					num = (int)(num142 - 1176905);
					continue;
				}
				case 52u:
				{
					num115 = (num6 & 0xFFFF) >> 6;
					uint num139 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 190u;
					array3[1] = 123 + array3[0];
					array3[2] = 240 + array3[1] - array3[0];
					array3[3] = 280 - array3[2] + array3[1] + array3[0];
					uint num140 = (uint)((int)num139 / (int)array3[3]);
					num = (int)(num140 - 285714);
					continue;
				}
				case 51u:
				{
					int num134;
					if ((num6 & 1) == 0)
					{
						num = 39;
						num134 = 39;
					}
					else
					{
						num = 35;
						num134 = 35;
					}
					continue;
				}
				case 50u:
				{
					uint num133 = (uint)((int)num2 / -885584149);
					num = (int)num133 - -43;
					continue;
				}
				case 49u:
				{
					num16 += 2;
					uint num131 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 412u;
					array3[1] = 536 - array3[0];
					array3[2] = 680 + array3[1] - array3[0];
					uint num132 = (uint)((int)num131 / (int)array3[2]);
					num = (int)(num132 - 306210);
					continue;
				}
				case 48u:
				{
					num7 = 3u;
					uint num129 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 144u;
					array3[1] = 423 - array3[0];
					array3[2] = 326 - array3[1] + array3[0];
					uint num130 = (uint)((int)num129 / (int)array3[2]);
					num = (int)(num130 - 628439);
					continue;
				}
				case 47u:
				{
					num115 = (num6 & 0xFFFF) >> 2;
					uint num127 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 185u;
					array3[1] = 673 - array3[0];
					array3[2] = 42 + array3[1] - array3[0];
					array3[3] = 1026 - array3[2] - array3[1] + array3[0];
					array3[4] = 1658 - array3[3] - array3[2] - array3[1] - array3[0];
					uint num128 = (uint)((int)num127 / (int)array3[4]);
					num = (int)(num128 - 458112);
					continue;
				}
				case 46u:
				{
					int num123;
					if ((num6 & 2u) != 0)
					{
						num = 36;
						num123 = 36;
					}
					else
					{
						num = 88;
						num123 = 88;
					}
					continue;
				}
				case 45u:
				{
					uint num122 = (uint)((int)num2 / 1082871854);
					num = (int)num122 - -43;
					continue;
				}
				case 44u:
				{
					num16++;
					uint num120 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 428u;
					array3[1] = 43 + array3[0];
					array3[2] = (uint)(-650 + (int)array3[1]) + array3[0];
					uint num121 = (uint)((int)num120 / (int)array3[2]);
					num = (int)(num121 - 482031);
					continue;
				}
				case 43u:
				{
					num7 = 3u;
					uint num118 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 397u;
					array3[1] = 505 - array3[0];
					array3[2] = (uint)(-161 - (int)array3[1]) + array3[0];
					array3[3] = (uint)(-312 + (int)array3[2] - (int)array3[1]) + array3[0];
					uint num119 = (uint)((int)num118 / (int)array3[3]);
					num = (int)(num119 - 1143230);
					continue;
				}
				case 42u:
				{
					num115 = (num6 & 0xFF) >> 2;
					uint num116 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 165u;
					array3[1] = 142 + array3[0];
					array3[2] = 28 + array3[1] - array3[0];
					array3[3] = 428 + array3[2] - array3[1] + array3[0];
					uint num117 = (uint)((int)num116 / (int)array3[3]);
					num = (int)(num117 - 263173);
					continue;
				}
				case 41u:
				{
					int num111;
					if ((num6 & 3u) != 0)
					{
						num = 89;
						num111 = 89;
					}
					else
					{
						num = 93;
						num111 = 93;
					}
					continue;
				}
				case 40u:
				{
					uint num110 = (uint)((int)num2 / -101635791);
					num = (int)num110 - -43;
					continue;
				}
				case 39u:
				{
					num16 += 3;
					uint num108 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 371u;
					array3[1] = 813 - array3[0];
					array3[2] = 358 - array3[1] + array3[0];
					array3[3] = (uint)(-139 + (int)array3[2] + (int)array3[1]) - array3[0];
					uint num109 = (uint)((int)num108 / (int)array3[3]);
					num = (int)(num109 - 548086);
					continue;
				}
				case 38u:
					num7 = byte_0[num16 + 2];
					num = 80;
					continue;
				case 37u:
				{
					uint num107 = (uint)((int)num2 / 633797148);
					num = (int)num107 - -42;
					continue;
				}
				case 36u:
				{
					num16 += 2;
					uint num105 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 117u;
					array3[1] = 58 + array3[0];
					array3[2] = 778 - array3[1] - array3[0];
					array3[3] = 10 + array3[2] - array3[1] - array3[0];
					array3[4] = 158 - array3[3] + array3[2] + array3[1] - array3[0];
					uint num106 = (uint)((int)num105 / (int)array3[4]);
					num = (int)(num106 - 240976);
					continue;
				}
				case 34u:
				{
					int num99;
					int num100;
					if ((num6 & 0xFu) != 0)
					{
						num99 = 106;
						num100 = 106;
					}
					else
					{
						num99 = 81;
						num100 = 81;
					}
					num = num99 ^ ((int)num2 / 533324453);
					continue;
				}
				case 33u:
				{
					num96 = (uint)array4[num41];
					uint num97 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 463u;
					array3[1] = 4294967246u + array3[0];
					array3[2] = 98 - array3[1] + array3[0];
					array3[3] = 594 - array3[2] - array3[1] + array3[0];
					uint num98 = (uint)((int)num97 / (int)array3[3]);
					num = (int)(num98 - 241949);
					continue;
				}
				case 32u:
				{
					num41 = ((int)num6 >> 4) & 0xFFF;
					uint num94 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 338u;
					array3[1] = 4294967194u + array3[0];
					array3[2] = 996 - array3[1] - array3[0];
					array3[3] = 497 + array3[2] - array3[1] - array3[0];
					uint num95 = (uint)((int)num94 / (int)array3[3]);
					num = (int)(num95 - 347894);
					continue;
				}
				case 31u:
				{
					int num86;
					int num87;
					if (num36 != 1)
					{
						num86 = 82;
						num87 = 82;
					}
					else
					{
						num86 = 75;
						num87 = 75;
					}
					num = num86 ^ ((int)num2 / -725091362);
					continue;
				}
				case 30u:
				{
					num19 >>= 1;
					uint num84 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 208u;
					array3[1] = 256 + array3[0];
					array3[2] = 188 + array3[1] - array3[0];
					uint num85 = (uint)((int)num84 / (int)array3[2]);
					num = (int)(num85 - 270309);
					continue;
				}
				case 29u:
				{
					int num80;
					if ((num19 & 1) != 1)
					{
						num = 3;
						num80 = 3;
					}
					else
					{
						num = 73;
						num80 = 73;
					}
					continue;
				}
				case 28u:
					num6 = (uint)(byte_0[num16] | (byte_0[num16 + 1] << 8) | (byte_0[num16 + 2] << 16) | (byte_0[num16 + 3] << 24));
					num = 78;
					continue;
				case 27u:
				{
					uint num79 = (uint)((int)num2 / -2074143109);
					num = (int)num79 - -78;
					continue;
				}
				case 26u:
				{
					num6 = (uint)(byte_0[num16] | (byte_0[num16 + 1] << 8) | (byte_0[num16 + 2] << 16));
					uint num77 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 275u;
					array3[1] = 4294967192u + array3[0];
					array3[2] = (uint)(-16 + (int)array3[1]) + array3[0];
					array3[3] = 817 - array3[2] + array3[1] - array3[0];
					array3[4] = (uint)(-134 + (int)array3[3] + (int)array3[2] - (int)array3[1]) - array3[0];
					uint num78 = (uint)((int)num77 / (int)array3[4]);
					num = (int)(num78 - 902549);
					continue;
				}
				case 25u:
				{
					int num71;
					int num72;
					if (num36 != 1)
					{
						num71 = 79;
						num72 = 79;
					}
					else
					{
						num71 = 77;
						num72 = 77;
					}
					num = num71 ^ ((int)num2 / -1095135170);
					continue;
				}
				case 24u:
				{
					int num68;
					int num69;
					if (num15 > num29)
					{
						num68 = 78;
						num69 = 78;
					}
					else
					{
						num68 = 66;
						num69 = 66;
					}
					num = num68 ^ ((int)num2 / -1633975326);
					continue;
				}
				case 23u:
				{
					num16 += 4;
					uint num66 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 403u;
					array3[1] = 4294967216u + array3[0];
					array3[2] = 577 + array3[1] - array3[0];
					array3[3] = 788 - array3[2] - array3[1] + array3[0];
					array3[4] = (uint)(-374 + (int)array3[3] + (int)array3[2] + (int)array3[1]) - array3[0];
					uint num67 = (uint)((int)num66 / (int)array3[4]);
					num = (int)(num67 - 289906);
					continue;
				}
				case 22u:
				{
					num19 = (uint)(byte_0[num16] | (byte_0[num16 + 1] << 8) | (byte_0[num16 + 2] << 16) | (byte_0[num16 + 3] << 24));
					uint num64 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 205u;
					array3[1] = 61 + array3[0];
					array3[2] = 178 + array3[1] - array3[0];
					uint num65 = (uint)((int)num64 / (int)array3[2]);
					num = (int)(num65 - 502233);
					continue;
				}
				case 21u:
				{
					int num60;
					if (num19 == 1)
					{
						num = 65;
						num60 = 65;
					}
					else
					{
						num = 78;
						num60 = 78;
					}
					continue;
				}
				case 19u:
				{
					Array.Copy(byte_0, ebeb9c2dcfa7618ceb8e06bfbefb6f1(byte_0), array, 0, num22);
					uint num58 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 198u;
					array3[1] = 360 - array3[0];
					array3[2] = 197 - array3[1] + array3[0];
					array3[3] = 74 + array3[2] + array3[1] - array3[0];
					uint num59 = (uint)((int)num58 / (int)array3[3]);
					num = (int)(num59 - 442914);
					continue;
				}
				case 18u:
				{
					array = new byte[num22];
					uint num56 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 319u;
					array3[1] = 4294967144u + array3[0];
					array3[2] = 800 - array3[1] - array3[0];
					array3[3] = (uint)(-545 + (int)array3[2] + (int)array3[1]) + array3[0];
					uint num57 = (uint)((int)num56 / (int)array3[3]);
					num = (int)(num57 - 470713);
					continue;
				}
				case 17u:
				{
					byte_0 = byte_0.Concat(second).ToArray();
					uint num54 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 137u;
					array3[1] = 389 - array3[0];
					array3[2] = 230 + array3[1] - array3[0];
					array3[3] = 679 - array3[2] - array3[1] + array3[0];
					array3[4] = (uint)(-213 + (int)array3[3] + (int)array3[2] - (int)array3[1]) + array3[0];
					uint num55 = (uint)((int)num54 / (int)array3[4]);
					num = (int)(num55 - 508644);
					continue;
				}
				case 15u:
				{
					int num48;
					int num49;
					if (num36 == 3)
					{
						num48 = 107;
						num49 = 107;
					}
					else
					{
						num48 = 123;
						num49 = 123;
					}
					num = num48 ^ ((int)num2 / 267446477);
					continue;
				}
				case 14u:
				{
					int num39;
					int num40;
					if (num36 == 1)
					{
						num39 = 107;
						num40 = 107;
					}
					else
					{
						num39 = 120;
						num40 = 120;
					}
					num = num39 ^ ((int)num2 / -1604897075);
					continue;
				}
				case 13u:
				{
					num36 = (byte_0[0] >> 2) & 3;
					uint num37 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 369u;
					array3[1] = 855 - array3[0];
					array3[2] = 1161 - array3[1] - array3[0];
					array3[3] = 722 - array3[2] - array3[1] + array3[0];
					uint num38 = (uint)((int)num37 / (int)array3[3]);
					num = (int)(num38 - 401381);
					continue;
				}
				case 12u:
				{
					num6 = 0u;
					uint num34 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 493u;
					array3[1] = 4294967131u + array3[0];
					array3[2] = 334 + array3[1] - array3[0];
					uint num35 = (uint)((int)num34 / (int)array3[2]);
					num = (int)(num35 - 710224);
					continue;
				}
				case 11u:
				{
					num5 = -1;
					uint num32 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 358u;
					array3[1] = 12 + array3[0];
					array3[2] = 443 - array3[1] + array3[0];
					array3[3] = (uint)(-223 + (int)array3[2] + (int)array3[1]) - array3[0];
					array3[4] = 401 - array3[3] - array3[2] + array3[1] + array3[0];
					uint num33 = (uint)((int)num32 / (int)array3[4]);
					num = (int)(num33 - 251021);
					continue;
				}
				case 10u:
				{
					num29 = num22 - 6 - 4 - 1;
					uint num30 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 166u;
					array3[1] = 503 - array3[0];
					array3[2] = (uint)(-285 + (int)array3[1]) + array3[0];
					uint num31 = (uint)((int)num30 / (int)array3[2]);
					num = (int)(num31 - 550560);
					continue;
				}
				case 9u:
				{
					array5 = new byte[4096];
					uint num27 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 319u;
					array3[1] = 625 - array3[0];
					array3[2] = 456 + array3[1] - array3[0];
					array3[3] = 273 - array3[2] + array3[1] + array3[0];
					array3[4] = (uint)(-213 - (int)array3[3] + (int)array3[2] + (int)array3[1]) + array3[0];
					uint num28 = (uint)((int)num27 / (int)array3[4]);
					num = (int)(num28 - 299997);
					continue;
				}
				case 8u:
				{
					array4 = new int[4096];
					uint num25 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 115u;
					array3[1] = 68 + array3[0];
					array3[2] = 192 + array3[1] - array3[0];
					array3[3] = (uint)(-17 + (int)array3[2] - (int)array3[1]) + array3[0];
					array3[4] = 337 + array3[3] + array3[2] - array3[1] - array3[0];
					uint num26 = (uint)((int)num25 / (int)array3[4]);
					num = (int)(num26 - 253154);
					continue;
				}
				case 7u:
				{
					array2 = new byte[num22];
					uint num23 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 311u;
					array3[1] = 556 - array3[0];
					array3[2] = 274 + array3[1] - array3[0];
					array3[3] = 956 - array3[2] - array3[1] - array3[0];
					array3[4] = 24 + array3[3] + array3[2] - array3[1] + array3[0];
					uint num24 = (uint)((int)num23 / (int)array3[4]);
					num = (int)(num24 - 244883);
					continue;
				}
				case 5u:
				{
					num19 = 2147483648u;
					uint num20 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 374u;
					array3[1] = 612 - array3[0];
					array3[2] = 915 - array3[1] - array3[0];
					array3[3] = 467 + array3[2] - array3[1] - array3[0];
					array3[4] = 960 - array3[3] + array3[2] - array3[1] - array3[0];
					uint num21 = (uint)((int)num20 / (int)array3[4]);
					num = (int)(num21 - 243476);
					continue;
				}
				case 4u:
				{
					array2[num15] = byte_0[num16];
					uint num17 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 427u;
					array3[1] = 880 - array3[0];
					array3[2] = 1070 - array3[1] - array3[0];
					array3[3] = 1508 - array3[2] - array3[1] - array3[0];
					array3[4] = 727 - array3[3] - array3[2] + array3[1] - array3[0];
					uint num18 = (uint)((int)num17 / (int)array3[4]);
					num = (int)(num18 - 960380);
					continue;
				}
				case 3u:
				{
					num12++;
					uint num13 = num2;
					uint[] array3 = new uint[3];
					array3[0] = 364u;
					array3[1] = 4294967216u + array3[0];
					array3[2] = 361 + array3[1] - array3[0];
					uint num14 = (uint)((int)num13 / (int)array3[2]);
					num = (int)(num14 - 427170);
					continue;
				}
				case 2u:
				{
					num7 = ((num6 >> 2) & 0xF) + 3;
					uint num10 = num2;
					uint[] array3 = new uint[4];
					array3[0] = 336u;
					array3[1] = 4294967174u + array3[0];
					array3[2] = (uint)(-231 + (int)array3[1]) + array3[0];
					array3[3] = 5 + array3[2] + array3[1] - array3[0];
					uint num11 = (uint)((int)num10 / (int)array3[3]);
					num = (int)(num11 - 594269);
					continue;
				}
				case 1u:
				{
					num7 = (num6 & 0xF) + 2;
					uint num8 = num2;
					uint[] array3 = new uint[5];
					array3[0] = 448u;
					array3[1] = 750 - array3[0];
					array3[2] = (uint)(-576 + (int)array3[1]) + array3[0];
					array3[3] = 927 + array3[2] - array3[1] - array3[0];
					array3[4] = 872 + array3[3] - array3[2] - array3[1] - array3[0];
					uint num9 = (uint)((int)num8 / (int)array3[4]);
					num = (int)(num9 - 401415);
					continue;
				}
				case 0u:
				{
					int num3;
					if ((byte_0[0] & 1) != 1)
					{
						num = 69;
						num3 = 69;
					}
					else
					{
						num = 70;
						num3 = 70;
					}
					continue;
				}
				case 35u:
					break;
				default:
					return array2;
				case 16u:
					throw new ArgumentException("\u2029C\u2029#\u2029 \u2029v\u2029e\u2029r\u2029s\u2029i\u2029o\u2029n\u2029 \u2029o\u2029n\u2029l\u2029y\u2029 \u2029s\u2029u\u2029p\u2029p\u2029o\u2029r\u2029t\u2029s\u2029 \u2029l\u2029e\u2029v\u2029e\u2029l\u2029 \u20291\u2029 \u2029a\u2029n\u2029d\u2029 \u20293".Replace("\u2029", ""));
				case 20u:
					return array;
				}
				break;
			}
		}
	}

	public static int ebeb9c2dcfa7618ceb8e06bfbefb6f1(byte[] byte_0)
	{
		if ((byte_0[0] & 2) != 2)
		{
			return 3;
		}
		return 9;
	}

	public static int c7bf45c2fb3a5b8ff85e14700831e8(byte[] byte_0)
	{
		if (ebeb9c2dcfa7618ceb8e06bfbefb6f1(byte_0) == 9)
		{
			return byte_0[5] | (byte_0[6] << 8) | (byte_0[7] << 16) | (byte_0[8] << 24);
		}
		return byte_0[2];
	}
}
