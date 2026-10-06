using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace Lec787cf62814252c91aa0f65LaLa895;

public class L8d5379df7e82Lfae6e693fb27Lcaaa
{
	public static string bc9ae2f91925af5fb01259d1a5bec32a(string string_0)
	{
		return global::_003CModule_003E.aafdfe9a05e62fad08e841fd521de96[Convert.ToInt32(string_0)];
	}

	public static string d8fc51646963821d28a648668eeb9d5(string string_0, bool bool_0)
	{
		string text = string.Empty;
		Hashtable sd4ea639b92S41b2a84b4a2e47ce = default(Hashtable);
		ICryptoTransform transform = default(ICryptoTransform);
		Aes aes = default(Aes);
		while (true)
		{
			int num = 4;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)num ^ 0x727CE65u) % 6)
				{
				case 5u:
				{
					sd4ea639b92S41b2a84b4a2e47ce = global::_003CModule_003E.Sd4ea639b92S41b2a84b4a2e47ce1987;
					uint num30 = num2;
					uint[] array = new uint[5];
					array[0] = 350u;
					array[1] = 82 + array[0];
					array[2] = 280 + array[1] - array[0];
					array[3] = 639 - array[2] - array[1] + array[0];
					array[4] = (uint)(-954 + (int)array[3] + (int)array[2] + (int)array[1]) + array[0];
					uint num31 = (uint)((int)num30 / (int)array[4]);
					num = (int)(num31 - 311811);
					continue;
				}
				case 4u:
					if (Assembly.GetExecutingAssembly() == Assembly.GetCallingAssembly() && bool_0)
					{
						num = 0;
						continue;
					}
					goto IL_0649;
				case 3u:
				{
					global::_003CModule_003E.Sd4ea639b92S41b2a84b4a2e47ce1987 = new Hashtable();
					uint num32 = num2;
					uint[] array = new uint[3];
					array[0] = 174u;
					array[1] = 118 + array[0];
					array[2] = (uint)(-163 + (int)array[1]) + array[0];
					uint num33 = (uint)((int)num32 / (int)array[2]);
					num = (int)(num33 - 396201);
					continue;
				}
				case 1u:
				{
					int num28;
					int num29;
					if (global::_003CModule_003E.Sd4ea639b92S41b2a84b4a2e47ce1987 != null)
					{
						num28 = 1;
						num29 = 1;
					}
					else
					{
						num28 = 6;
						num29 = 6;
					}
					num = num28 ^ ((int)num2 / -1604897075);
					continue;
				}
				case 2u:
					break;
				default:
					{
						bool lockTaken = false;
						try
						{
							Monitor.Enter(sd4ea639b92S41b2a84b4a2e47ce, ref lockTaken);
							while (true)
							{
								IL_03c1:
								int num3 = 6;
								while (true)
								{
									switch ((num2 = (uint)num3 ^ 0x727CE65u) % 10)
									{
									case 9u:
									{
										transform = aes.CreateDecryptor(aes.Key, aes.IV);
										uint num23 = num2;
										uint[] array = new uint[3];
										array[0] = 218u;
										array[1] = 359 - array[0];
										array[2] = 98 - array[1] + array[0];
										uint num24 = (uint)((int)num23 / (int)array[2]);
										num3 = (int)(num24 - 685988);
										continue;
									}
									case 8u:
									{
										aes.IV = Encoding.UTF8.GetBytes("\u2029y\u2029R\u2029S\u2029M\u2029F\u2029r\u2029X\u2029j\u2029F\u2029G\u2029H\u2029O\u2029E\u2029s\u2029g\u2029P".Replace("\u2029", ""));
										uint num17 = num2;
										uint[] array = new uint[4];
										array[0] = 172u;
										array[1] = 544 - array[0];
										array[2] = (uint)(-91 + (int)array[1]) + array[0];
										array[3] = 379 - array[2] + array[1] + array[0];
										uint num18 = (uint)((int)num17 / (int)array[3]);
										num3 = (int)(num18 - 255409);
										continue;
									}
									case 7u:
									{
										aes.Key = Encoding.UTF8.GetBytes("\u2029p\u2029S\u2029v\u2029Z\u2029n\u2029U\u2029z\u2029U\u2029W\u2029w\u2029i\u2029L\u2029Y\u2029l\u2029j\u2029J\u2029I\u2029q\u2029D\u2029c\u2029W\u2029s\u2029s\u2029g\u2029Q\u2029L\u2029m\u2029b\u2029S\u2029E\u2029t\u2029X".Replace("\u2029", ""));
										uint num15 = num2;
										uint[] array = new uint[4];
										array[0] = 130u;
										array[1] = 588 - array[0];
										array[2] = 701 - array[1] - array[0];
										array[3] = 973 - array[2] - array[1] - array[0];
										uint num16 = (uint)((int)num15 / (int)array[3]);
										num3 = (int)(num16 - 441342);
										continue;
									}
									case 6u:
									{
										aes = Aes.Create();
										uint num19 = num2;
										uint[] array = new uint[5];
										array[0] = 273u;
										array[1] = 19 + array[0];
										array[2] = (uint)(-184 + (int)array[1]) + array[0];
										array[3] = 6 - array[2] + array[1] + array[0];
										array[4] = (uint)(-18 + (int)array[3] - (int)array[2] + (int)array[1]) + array[0];
										uint num20 = (uint)((int)num19 / (int)array[4]);
										num3 = (int)(num20 - 337205);
										continue;
									}
									case 5u:
										if (bool_0)
										{
											num3 = 13;
											continue;
										}
										goto IL_059a;
									case 3u:
									{
										text = (string)global::_003CModule_003E.Sd4ea639b92S41b2a84b4a2e47ce1987[string_0];
										uint num21 = num2;
										uint[] array = new uint[5];
										array[0] = 342u;
										array[1] = 4294967194u + array[0];
										array[2] = (uint)(-136 + (int)array[1]) + array[0];
										array[3] = (uint)(-864 + (int)array[2] + (int)array[1]) + array[0];
										array[4] = 620 - array[3] + array[2] - array[1] - array[0];
										uint num22 = (uint)((int)num21 / (int)array[4]);
										num3 = (int)(num22 - 375150);
										continue;
									}
									case 1u:
									{
										int num13;
										int num14;
										if (!global::_003CModule_003E.Sd4ea639b92S41b2a84b4a2e47ce1987.ContainsKey(string_0))
										{
											num13 = 2;
											num14 = 2;
										}
										else
										{
											num13 = 0;
											num14 = 0;
										}
										num3 = num13 ^ ((int)num2 / 267446477);
										continue;
									}
									case 2u:
										break;
									default:
									{
										MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(string_0));
										try
										{
											CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Read);
											try
											{
												StreamReader streamReader = new StreamReader(cryptoStream);
												try
												{
													text = streamReader.ReadToEnd();
												}
												finally
												{
													if (streamReader != null)
													{
														while (true)
														{
															IL_045b:
															int num4 = 1;
															while (true)
															{
																switch ((num2 = (uint)num4 ^ 0x727CE65u) % 3)
																{
																case 1u:
																	goto IL_03f9;
																default:
																	goto end_IL_043e;
																case 2u:
																	break;
																case 0u:
																	goto end_IL_043e;
																}
																goto IL_045b;
																IL_03f9:
																((IDisposable)streamReader).Dispose();
																uint num5 = num2;
																uint[] array = new uint[3];
																array[0] = 256u;
																array[1] = 219 + array[0];
																array[2] = (uint)(-396 + (int)array[1]) + array[0];
																uint num6 = (uint)((int)num5 / (int)array[2]);
																num4 = (int)(num6 - 358349);
																continue;
																end_IL_043e:
																break;
															}
															break;
														}
													}
												}
											}
											finally
											{
												if (cryptoStream != null)
												{
													while (true)
													{
														IL_04f6:
														int num7 = 1;
														while (true)
														{
															switch ((num2 = (uint)num7 ^ 0x727CE65u) % 3)
															{
															case 1u:
																goto IL_046b;
															default:
																goto end_IL_04d9;
															case 2u:
																break;
															case 0u:
																goto end_IL_04d9;
															}
															goto IL_04f6;
															IL_046b:
															((IDisposable)cryptoStream).Dispose();
															uint num8 = num2;
															uint[] array = new uint[5];
															array[0] = 289u;
															array[1] = 638 - array[0];
															array[2] = 416 - array[1] + array[0];
															array[3] = (uint)(-46 + (int)array[2] - (int)array[1]) + array[0];
															array[4] = 650 - array[3] + array[2] - array[1] - array[0];
															uint num9 = (uint)((int)num8 / (int)array[4]);
															num7 = (int)(num9 - 1017360);
															continue;
															end_IL_04d9:
															break;
														}
														break;
													}
												}
											}
										}
										finally
										{
											if (memoryStream != null)
											{
												while (true)
												{
													IL_0591:
													int num10 = 1;
													while (true)
													{
														switch ((num2 = (uint)num10 ^ 0x727CE65u) % 3)
														{
														case 1u:
															goto IL_0506;
														default:
															goto end_IL_0574;
														case 2u:
															break;
														case 0u:
															goto end_IL_0574;
														}
														goto IL_0591;
														IL_0506:
														((IDisposable)memoryStream).Dispose();
														uint num11 = num2;
														uint[] array = new uint[5];
														array[0] = 205u;
														array[1] = 4294967249u + array[0];
														array[2] = 667 - array[1] - array[0];
														array[3] = 144 + array[2] + array[1] - array[0];
														array[4] = 195 + array[3] - array[2] - array[1] + array[0];
														uint num12 = (uint)((int)num11 / (int)array[4]);
														num10 = (int)(num12 - 354121);
														continue;
														end_IL_0574:
														break;
													}
													break;
												}
											}
										}
										goto IL_059a;
									}
									case 4u:
										goto end_IL_0387;
										IL_059a:
										global::_003CModule_003E.Sd4ea639b92S41b2a84b4a2e47ce1987[string_0] = text;
										goto end_IL_0387;
									}
									goto IL_03c1;
									continue;
									end_IL_0387:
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
									IL_0645:
									int num25 = 1;
									while (true)
									{
										switch ((num2 = (uint)num25 ^ 0x727CE65u) % 3)
										{
										case 1u:
											goto IL_05b7;
										default:
											goto end_IL_0628;
										case 2u:
											break;
										case 0u:
											goto end_IL_0628;
										}
										goto IL_0645;
										IL_05b7:
										Monitor.Exit(sd4ea639b92S41b2a84b4a2e47ce);
										uint num26 = num2;
										uint[] array = new uint[5];
										array[0] = 457u;
										array[1] = 623 - array[0];
										array[2] = 725 + array[1] - array[0];
										array[3] = 1195 - array[2] + array[1] - array[0];
										array[4] = 1062 + array[3] - array[2] - array[1] - array[0];
										uint num27 = (uint)((int)num26 / (int)array[4]);
										num25 = (int)(num27 - 252729);
										continue;
										end_IL_0628:
										break;
									}
									break;
								}
							}
						}
						goto IL_0649;
					}
					IL_0649:
					return text;
				}
				break;
			}
		}
	}
}
