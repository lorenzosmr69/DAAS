using System;
using System.Collections;
using System.Reflection;
using System.Text;
using System.Threading;

namespace K4966b7beK3Kbdf2f523ff239ff78c;

public class aad58350ed916acc70921bd0d85aa2
{
	public static string ae5ef5bc62573bd5136f1ab8331c456(string string_0, bool bool_0)
	{
		string text = string.Empty;
		Hashtable edc15f29c2c21ed81bbdfeEfEae39cE = default(Hashtable);
		int num8 = default(int);
		StringBuilder stringBuilder = default(StringBuilder);
		char c = default(char);
		StringBuilder stringBuilder2 = default(StringBuilder);
		while (true)
		{
			int num = 1;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)num ^ 0x7BFE441Au) % 6)
				{
				case 4u:
				{
					edc15f29c2c21ed81bbdfeEfEae39cE = global::_003CModule_003E.Edc15f29c2c21ed81bbdfeEfEae39cE;
					uint num30 = num2;
					uint[] array = new uint[5];
					array[0] = 362u;
					array[1] = 55 + array[0];
					array[2] = 966 - array[1] - array[0];
					array[3] = (uint)(-30 + (int)array[2] - (int)array[1]) + array[0];
					array[4] = (uint)(-7 + (int)array[3] + (int)array[2] - (int)array[1]) + array[0];
					uint num31 = (uint)((int)num30 / (int)array[4]);
					num = (int)(num31 - 9164141);
					continue;
				}
				case 3u:
					if (Assembly.GetExecutingAssembly() == Assembly.GetCallingAssembly() && bool_0)
					{
						num = 4;
						continue;
					}
					goto IL_0590;
				case 2u:
				{
					global::_003CModule_003E.Edc15f29c2c21ed81bbdfeEfEae39cE = new Hashtable();
					uint num32 = num2;
					uint[] array = new uint[4];
					array[0] = 486u;
					array[1] = 4294967254u + array[0];
					array[2] = (uint)(-505 + (int)array[1]) + array[0];
					array[3] = 1496 - array[2] - array[1] - array[0];
					uint num33 = (uint)((int)num32 / (int)array[3]);
					num = (int)(num33 - 14753618);
					continue;
				}
				case 1u:
				{
					int num28;
					int num29;
					if (global::_003CModule_003E.Edc15f29c2c21ed81bbdfeEfEae39cE != null)
					{
						num28 = -8;
						num29 = -8;
					}
					else
					{
						num28 = -7;
						num29 = -7;
					}
					num = num28 ^ ((int)num2 / -1604897075);
					continue;
				}
				case 0u:
					break;
				default:
					{
						bool lockTaken = false;
						try
						{
							Monitor.Enter(edc15f29c2c21ed81bbdfeEfEae39cE, ref lockTaken);
							while (true)
							{
								IL_04fe:
								int num3 = 11;
								while (true)
								{
									switch ((num2 = (uint)num3 ^ 0x7BFE441Au) % 16)
									{
									case 14u:
										global::_003CModule_003E.Edc15f29c2c21ed81bbdfeEfEae39cE[string_0] = text;
										num3 = 5;
										continue;
									case 13u:
									{
										int num17;
										if (num8 < string_0.Length)
										{
											num3 = 3;
											num17 = 3;
										}
										else
										{
											num3 = 4;
											num17 = 4;
										}
										continue;
									}
									case 12u:
									{
										num8++;
										uint num9 = num2;
										uint[] array = new uint[3];
										array[0] = 230u;
										array[1] = 590 - array[0];
										array[2] = 112 + array[1] - array[0];
										uint num10 = (uint)((int)num9 / (int)array[2]);
										num3 = (int)(num10 - 8596113);
										continue;
									}
									case 11u:
									{
										text = stringBuilder.Append(c).ToString();
										uint num6 = num2;
										uint[] array = new uint[4];
										array[0] = 358u;
										array[1] = 4294967052u + array[0];
										array[2] = (uint)(-328 + (int)array[1]) + array[0];
										array[3] = 1042 - array[2] - array[1] - array[0];
										uint num7 = (uint)((int)num6 / (int)array[3]);
										num3 = (int)(num7 - 4883236);
										continue;
									}
									case 10u:
									{
										c = (char)(c ^ 1u);
										uint num11 = num2;
										uint[] array = new uint[3];
										array[0] = 262u;
										array[1] = 4294967181u + array[0];
										array[2] = 263 - array[1] + array[0];
										uint num12 = (uint)((int)num11 / (int)array[2]);
										num3 = (int)(num12 - 5503335);
										continue;
									}
									case 9u:
										c = stringBuilder2[num8];
										num3 = 0;
										continue;
									case 8u:
									{
										uint num24 = (uint)((int)num2 / 1049009819);
										num3 = (int)num24 - -6;
										continue;
									}
									case 7u:
									{
										num8 = Convert.ToInt32(new int?(0));
										uint num22 = num2;
										uint[] array = new uint[4];
										array[0] = 481u;
										array[1] = 4294967262u + array[0];
										array[2] = 530 + array[1] - array[0];
										array[3] = 761 + array[2] - array[1] - array[0];
										uint num23 = (uint)((int)num22 / (int)array[3]);
										num3 = (int)(num23 - 6322980);
										continue;
									}
									case 6u:
									{
										stringBuilder = new StringBuilder(string_0.Length);
										uint num20 = num2;
										uint[] array = new uint[4];
										array[0] = 227u;
										array[1] = 4294967239u + array[0];
										array[2] = 610 - array[1] - array[0];
										array[3] = 512 + array[2] - array[1] - array[0];
										uint num21 = (uint)((int)num20 / (int)array[3]);
										num3 = (int)(num21 - 6342246);
										continue;
									}
									case 5u:
									{
										stringBuilder2 = new StringBuilder(string_0);
										uint num18 = num2;
										uint[] array = new uint[3];
										array[0] = 177u;
										array[1] = 513 - array[0];
										array[2] = 670 - array[1] - array[0];
										uint num19 = (uint)((int)num18 / (int)array[2]);
										num3 = (int)(num19 - 13250058);
										continue;
									}
									case 4u:
									{
										int num16;
										if (bool_0)
										{
											num3 = 15;
											num16 = 15;
										}
										else
										{
											num3 = 4;
											num16 = 4;
										}
										continue;
									}
									case 3u:
									{
										uint num15 = (uint)((int)num2 / -492554809);
										num3 = (int)num15 - -8;
										continue;
									}
									case 2u:
									{
										text = (string)global::_003CModule_003E.Edc15f29c2c21ed81bbdfeEfEae39cE[string_0];
										uint num13 = num2;
										uint[] array = new uint[4];
										array[0] = 401u;
										array[1] = 9 + array[0];
										array[2] = 288 + array[1] - array[0];
										array[3] = 1380 - array[2] - array[1] - array[0];
										uint num14 = (uint)((int)num13 / (int)array[3]);
										num3 = (int)(num14 - 7648009);
										continue;
									}
									case 1u:
									{
										int num4;
										int num5;
										if (!global::_003CModule_003E.Edc15f29c2c21ed81bbdfeEfEae39cE.ContainsKey(string_0))
										{
											num4 = 9;
											num5 = 9;
										}
										else
										{
											num4 = 15;
											num5 = 15;
										}
										num3 = num4 ^ ((int)num2 / 267446477);
										continue;
									}
									default:
										goto end_IL_04ab;
									case 0u:
										break;
									case 15u:
										goto end_IL_04ab;
									}
									goto IL_04fe;
									continue;
									end_IL_04ab:
									break;
								}
								break;
							}
						}
						finally
						{
							if (lockTaken)
							{
								while (true)
								{
									IL_058c:
									int num25 = 1;
									while (true)
									{
										switch ((num2 = (uint)num25 ^ 0x7BFE441Au) % 3)
										{
										case 1u:
											goto IL_050f;
										default:
											goto end_IL_056e;
										case 0u:
											break;
										case 2u:
											goto end_IL_056e;
										}
										goto IL_058c;
										IL_050f:
										Monitor.Exit(edc15f29c2c21ed81bbdfeEfEae39cE);
										uint num26 = num2;
										uint[] array = new uint[4];
										array[0] = 233u;
										array[1] = 115 + array[0];
										array[2] = 9 + array[1] - array[0];
										array[3] = 414 - array[2] - array[1] + array[0];
										uint num27 = (uint)((int)num26 / (int)array[3]);
										num25 = (int)(num27 - 11887200);
										continue;
										end_IL_056e:
										break;
									}
									break;
								}
							}
						}
						goto IL_0590;
					}
					IL_0590:
					return text;
				}
				break;
			}
		}
	}
}
