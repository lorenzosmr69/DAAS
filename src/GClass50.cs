using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using TradingAPI.MT4Server;

public sealed class GClass50
{
	private sealed class Class389
	{
		public int int_0;

		internal bool method_0(Order order_0)
		{
			return order_0.Ticket == int_0;
		}
	}

	private sealed class Class390
	{
		public string string_0;

		public Func<QuoteEventArgs, bool> func_0;

		internal bool method_0(QuoteEventArgs quoteEventArgs_0)
		{
			return quoteEventArgs_0.Symbol == string_0;
		}
	}

	private sealed class Class391
	{
		public int int_0;

		public int int_1;

		internal bool method_0(Order order_0)
		{
			return order_0.Ticket == int_0;
		}

		internal bool method_1(Order order_0)
		{
			return order_0.Ticket == int_1;
		}
	}

	[Serializable]
	private sealed class Class392
	{
		public static readonly Class392 class392_0 = new Class392();

		public static Func<string, bool> func_0;

		public static Func<string, bool> func_1;

		public static Func<string, bool> func_2;

		public static Func<string, bool> func_3;

		public static Func<string, bool> func_4;

		public static Func<string, bool> func_5;

		public static Func<string, bool> func_6;

		public static Func<string, bool> func_7;

		public static Func<string, bool> func_8;

		public static Func<string, bool> func_9;

		public static Func<string, bool> func_10;

		public static Func<string, bool> func_11;

		public static Func<string, bool> func_12;

		public static Func<string, bool> func_13;

		public static Func<string, bool> func_14;

		public static Func<string, bool> func_15;

		public static Func<string, bool> func_16;

		public static Func<string, bool> func_17;

		public static Func<string, bool> func_18;

		public static Func<string, bool> func_19;

		public static Func<string, bool> func_20;

		public static Func<string, bool> func_21;

		public static Func<string, bool> func_22;

		public static Func<string, bool> func_23;

		public static Func<string, bool> func_24;

		public static Func<string, bool> func_25;

		internal bool method_0(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435280067));
		}

		internal bool method_1(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435278347));
		}

		internal bool method_2(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282114));
		}

		internal bool method_3(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282123));
		}

		internal bool method_4(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282176));
		}

		internal bool method_5(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282145));
		}

		internal bool method_6(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282198));
		}

		internal bool method_7(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282207));
		}

		internal bool method_8(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282180));
		}

		internal bool method_9(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282229));
		}

		internal bool method_10(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282234));
		}

		internal bool method_11(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282211));
		}

		internal bool method_12(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282264));
		}

		internal bool method_13(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282265));
		}

		internal bool method_14(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282254));
		}

		internal bool method_15(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282295));
		}

		internal bool method_16(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282300));
		}

		internal bool method_17(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435279517));
		}

		internal bool method_18(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282285));
		}

		internal bool method_19(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282322));
		}

		internal bool method_20(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435278347));
		}

		internal bool method_21(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282114));
		}

		internal bool method_22(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282123));
		}

		internal bool method_23(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282331));
		}

		internal bool method_24(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435282295));
		}

		internal bool method_25(string string_0)
		{
			return string_0.StartsWith(Class439.smethod_0(-435279207));
		}
	}

	private sealed class Class393
	{
		public string string_0;

		internal bool method_0(string string_1)
		{
			return string_1.EndsWith(string_0);
		}
	}

	private sealed class Class394
	{
		public string string_0;

		internal bool method_0(SymbolInfo symbolInfo_0)
		{
			return symbolInfo_0.Currency == string_0;
		}
	}

	private sealed class Class395
	{
		public GClass1 gclass1_0;

		internal bool method_0(Order order_0)
		{
			return order_0.Ticket == gclass1_0.Ticket;
		}
	}

	private sealed class Class396
	{
		public string string_0;

		internal bool method_0(string string_1)
		{
			return string_1.EndsWith(string_0);
		}
	}

	public string string_0 = Class439.smethod_0(-435302813);

	public string string_1 = string.Empty;

	public string string_2 = string.Empty;

	public string string_3 = string.Empty;

	public string string_4;

	public int int_0;

	public string string_5;

	public string string_6;

	public string string_7 = string.Empty;

	public int int_1;

	public string string_8 = Class439.smethod_0(-435340387);

	public List<string> list_0 = new List<string>();

	private TcpListener tcpListener_0;

	public List<string> list_1;

	private List<GClass65> list_2 = new List<GClass65>();

	public bool bool_0;

	private TcpClient tcpClient_0;

	public GClass79 gclass79_0 = new GClass79();

	public GClass39 gclass39_0 = new GClass39();

	public void method_0(string string_9, bool bool_1)
	{
		if (list_1 != null)
		{
			string text = DateTime.Now.ToString(Class439.smethod_0(-435405472));
			list_1.Add(text + Class439.smethod_0(-435406247) + string_9);
		}
	}

	private static long smethod_0(string string_9)
	{
		long result = -1L;
		WebRequest webRequest = WebRequest.Create(string_9);
		webRequest.Method = Class439.smethod_0(-435282990);
		using (WebResponse webResponse = webRequest.GetResponse())
		{
			if (long.TryParse(webResponse.Headers.Get(Class439.smethod_0(-435283031)), out var result2))
			{
				result = result2;
			}
		}
		return result;
	}

	public static void smethod_1(string string_9)
	{
		Cursor.Current = Cursors.WaitCursor;
		try
		{
			long num = 0L;
			if (File.Exists(string_9))
			{
				num = File.ReadAllBytes(string_9).Length;
			}
			long num2 = smethod_0(Class439.smethod_0(-435282320));
			if (num != num2)
			{
				byte[] buffer = new WebClient().DownloadData(Class439.smethod_0(-435282320));
				BinaryWriter binaryWriter = new BinaryWriter(File.Open(string_9, FileMode.Create));
				try
				{
					binaryWriter.Write(buffer);
					binaryWriter.Close();
				}
				finally
				{
					((IDisposable)binaryWriter).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(Class439.smethod_0(-435282419) + ex.Message);
		}
		Cursor.Current = Cursors.Default;
	}

	public bool method_1()
	{
		tcpListener_0 = new TcpListener(int_1);
		try
		{
			tcpListener_0.Start();
			bool_0 = true;
			new Thread(method_3).Start();
			method_0(Class439.smethod_0(-435289631), bool_1: true);
		}
		catch (Exception ex)
		{
			method_0(Class439.smethod_0(-435289638) + string_4 + Class439.smethod_0(-435289673) + int_0 + Class439.smethod_0(-435289728) + ex.Message, bool_1: true);
			return false;
		}
		return true;
	}

	public bool method_2()
	{
		if (tcpListener_0 == null)
		{
			return false;
		}
		try
		{
			tcpListener_0.Stop();
			tcpListener_0.Server.Close();
			tcpListener_0 = null;
			bool_0 = false;
			method_0(Class439.smethod_0(-435289706), bool_1: true);
		}
		catch (Exception ex)
		{
			method_0(Class439.smethod_0(-435289781) + ex.Message, bool_1: true);
			return false;
		}
		return true;
	}

	private void method_3()
	{
		while (bool_0)
		{
			try
			{
				tcpClient_0 = tcpListener_0.AcceptTcpClient();
				tcpClient_0.NoDelay = true;
				GClass65 gClass = new GClass65();
				gClass.tcpClient_0 = tcpClient_0;
				list_2.Add(gClass);
				new Thread(method_4).Start(gClass);
			}
			catch (Exception)
			{
			}
		}
	}

	private void method_4(object object_0)
	{
		Class390 @class = new Class390();
		GClass65 gClass = (GClass65)object_0;
		Stream stream = gClass.tcpClient_0.GetStream();
		int num = -1;
		DateTime now = DateTime.Now;
		while (gClass.bool_0)
		{
			try
			{
				if (!gClass.tcpClient_0.Connected)
				{
					break;
				}
				byte[] array = new byte[1024];
				int num2 = stream.Read(array, 0, array.Length);
				if (num2 == 0)
				{
					break;
				}
				_ = (DateTime.Now - now).TotalSeconds;
				if (num2 <= 0)
				{
					continue;
				}
				try
				{
					string[] array2 = Encoding.ASCII.GetString(array, 0, num2).Split(new string[3]
					{
						Class439.smethod_0(-435405166),
						Class439.smethod_0(-435399167),
						Class439.smethod_0(-435393553)
					}, StringSplitOptions.None);
					foreach (string text in array2)
					{
						if (text == string.Empty)
						{
							continue;
						}
						string[] source = text.Split('|');
						string text2 = source.First(Class392.class392_0.method_0).Split('=')[1];
						if (text2 == Class439.smethod_0(-435408758))
						{
							now = DateTime.Now;
						}
						if (text2 == Class439.smethod_0(-435416498))
						{
							Class395 class2 = new Class395();
							class2.gclass1_0 = new GClass1();
							class2.gclass1_0.method_0(source);
							Order order = gclass39_0.list_0.FirstOrDefault(class2.method_0);
							if (class2.gclass1_0.int_1 == 1)
							{
								if (order == null)
								{
									gclass39_0.list_0.Add(class2.gclass1_0);
								}
								OrderUpdateEventArgs update = default(OrderUpdateEventArgs);
								update.Order = class2.gclass1_0;
								update.Action = UpdateAction.PositionOpen;
								gclass39_0.orderUpdateEventHandler_0?.Invoke(gclass39_0, update);
							}
							if (class2.gclass1_0.int_1 == 11)
							{
								OrderProgressEventArgs args = default(OrderProgressEventArgs);
								args.Order = class2.gclass1_0;
								args.TempID = class2.gclass1_0.int_0;
								args.Exception = null;
								args.Type = ProgressType.Opened;
								gclass79_0.bool_1 = false;
								gclass79_0.gclass1_0 = class2.gclass1_0;
								gclass79_0.orderProgressEventHandler_0?.Invoke(gclass79_0, args);
							}
							if (class2.gclass1_0.int_1 == 2)
							{
								if (order != null)
								{
									gclass39_0.list_0.Remove(order);
								}
								OrderUpdateEventArgs update2 = default(OrderUpdateEventArgs);
								update2.Order = class2.gclass1_0;
								update2.Action = UpdateAction.PositionClose;
								gclass39_0.orderUpdateEventHandler_0?.Invoke(gclass39_0, update2);
							}
							if (class2.gclass1_0.int_1 == 12)
							{
								OrderProgressEventArgs args2 = default(OrderProgressEventArgs);
								args2.Order = class2.gclass1_0;
								args2.TempID = class2.gclass1_0.int_0;
								args2.Exception = null;
								args2.Type = ProgressType.Closed;
								gclass79_0.bool_1 = false;
								gclass79_0.gclass1_0 = class2.gclass1_0;
								gclass79_0.orderProgressEventHandler_0?.Invoke(gclass79_0, args2);
							}
							if (class2.gclass1_0.int_1 == 3)
							{
								if (order != null)
								{
									order.StopLoss = class2.gclass1_0.StopLoss;
									order.TakeProfit = class2.gclass1_0.TakeProfit;
									order.OpenPrice = class2.gclass1_0.OpenPrice;
								}
								OrderUpdateEventArgs update3 = default(OrderUpdateEventArgs);
								update3.Order = class2.gclass1_0;
								update3.Action = UpdateAction.PositionModify;
								gclass39_0.orderUpdateEventHandler_0?.Invoke(gclass39_0, update3);
							}
							if (class2.gclass1_0.int_1 == 13)
							{
								if (order != null)
								{
									order.StopLoss = class2.gclass1_0.StopLoss;
									order.TakeProfit = class2.gclass1_0.TakeProfit;
									order.OpenPrice = class2.gclass1_0.OpenPrice;
								}
								OrderUpdateEventArgs update4 = default(OrderUpdateEventArgs);
								update4.Order = class2.gclass1_0;
								update4.Action = UpdateAction.PositionModify;
								gclass39_0.orderUpdateEventHandler_0?.Invoke(gclass39_0, update4);
								OrderProgressEventArgs args3 = default(OrderProgressEventArgs);
								args3.Order = class2.gclass1_0;
								args3.TempID = class2.gclass1_0.int_0;
								args3.Exception = null;
								args3.Type = ProgressType.Modified;
								gclass79_0.bool_1 = false;
								gclass79_0.gclass1_0 = class2.gclass1_0;
								gclass79_0.orderProgressEventHandler_0?.Invoke(gclass79_0, args3);
							}
							if (class2.gclass1_0.int_1 == -1)
							{
								OrderProgressEventArgs args4 = default(OrderProgressEventArgs);
								args4.Order = class2.gclass1_0;
								args4.TempID = class2.gclass1_0.int_0;
								args4.Exception = new Exception(class2.gclass1_0.string_0);
								args4.Type = ProgressType.Rejected;
								gclass79_0.bool_1 = false;
								gclass79_0.orderProgressEventHandler_0?.Invoke(gclass79_0, args4);
							}
							if (class2.gclass1_0.int_1 == -2)
							{
								OrderProgressEventArgs args5 = default(OrderProgressEventArgs);
								args5.Order = class2.gclass1_0;
								args5.TempID = class2.gclass1_0.int_0;
								args5.Exception = new Exception(class2.gclass1_0.string_0);
								args5.Type = ProgressType.Rejected;
								gclass79_0.bool_1 = false;
								gclass79_0.orderProgressEventHandler_0?.Invoke(gclass79_0, args5);
							}
							if (class2.gclass1_0.int_1 == -3)
							{
								OrderProgressEventArgs args6 = default(OrderProgressEventArgs);
								args6.Order = class2.gclass1_0;
								args6.TempID = class2.gclass1_0.int_0;
								args6.Exception = new Exception(class2.gclass1_0.string_0);
								args6.Type = ProgressType.Rejected;
								gclass79_0.bool_1 = false;
								gclass79_0.orderProgressEventHandler_0?.Invoke(gclass79_0, args6);
							}
						}
						if (text2 == Class439.smethod_0(-435416458))
						{
							@class.string_0 = source.First(Class392.class392_0.method_1).Split('=')[1];
							double bid = double.Parse(source.First(Class392.class392_0.method_2).Split('=')[1]);
							double ask = double.Parse(source.First(Class392.class392_0.method_3).Split('=')[1]);
							QuoteEventArgs quoteEventArgs = new QuoteEventArgs();
							quoteEventArgs.Symbol = @class.string_0;
							quoteEventArgs.Bid = bid;
							quoteEventArgs.Ask = ask;
							quoteEventArgs.Time = DateTime.Now;
							gclass39_0.quoteEventHandler_0?.Invoke(gclass39_0, quoteEventArgs);
							QuoteEventArgs quoteEventArgs2 = gclass39_0.list_1.FirstOrDefault(@class.method_0);
							if (quoteEventArgs2 != null)
							{
								quoteEventArgs2.Ask = quoteEventArgs.Ask;
								quoteEventArgs2.Bid = quoteEventArgs.Bid;
								quoteEventArgs2.Time = quoteEventArgs.Time;
							}
							else
							{
								gclass39_0.list_1.Add(quoteEventArgs);
							}
						}
						if (text2 == Class439.smethod_0(-435416506))
						{
							now = DateTime.Now;
							num = int.Parse(source.First(Class392.class392_0.method_4).Split('=')[1]);
							if (num == 0)
							{
								gclass39_0.gclass65_0 = gClass;
								gclass39_0.bool_0 = true;
								gclass39_0.connectEventHandler_0?.Invoke(gclass39_0, new ConnectEventArgs());
							}
							if (num == 1)
							{
								gclass79_0.gclass65_0 = gClass;
								gclass79_0.bool_0 = true;
								gclass79_0.connectEventHandler_0?.Invoke(gclass79_0, new ConnectEventArgs());
							}
						}
						if (text2 == Class439.smethod_0(-435390404))
						{
							string text3 = source.FirstOrDefault(Class392.class392_0.method_5);
							if (text3 != null)
							{
								DateTime minValue = DateTime.MinValue;
								int result = 0;
								if (int.TryParse(text3.Split('=')[1], out result) && result != 0)
								{
									minValue = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(result).ToUniversalTime();
									gclass39_0.timeSpan_0 = DateTime.Now - minValue;
								}
								else
								{
									minValue = DateTime.Now;
								}
							}
						}
						if (text2 == Class439.smethod_0(-435416490))
						{
							Class394 class3 = new Class394();
							class3.string_0 = source.FirstOrDefault(Class392.class392_0.method_6).Split('=')[1];
							SymbolInfo item = gclass39_0.list_2.FirstOrDefault(class3.method_0);
							if (item.Currency == string.Empty)
							{
								item = default(SymbolInfo);
								gclass39_0.list_2.Add(item);
							}
							item.Currency = class3.string_0;
							item.ContractSize = double.Parse(source.FirstOrDefault(Class392.class392_0.method_7).Split('=')[1]);
							item.Digits = int.Parse(source.FirstOrDefault(Class392.class392_0.method_8).Split('=')[1]);
							item.FreezeLevel = int.Parse(source.FirstOrDefault(Class392.class392_0.method_9).Split('=')[1]);
							item.Point = double.Parse(source.FirstOrDefault(Class392.class392_0.method_10).Split('=')[1]);
							item.Spread = int.Parse(source.FirstOrDefault(Class392.class392_0.method_11).Split('=')[1]);
							item.StopsLevel = int.Parse(source.FirstOrDefault(Class392.class392_0.method_12).Split('=')[1]);
							item.SwapLong = double.Parse(source.FirstOrDefault(Class392.class392_0.method_13).Split('=')[1]);
							item.SwapShort = double.Parse(source.FirstOrDefault(Class392.class392_0.method_14).Split('=')[1]);
						}
						if (text2 == Class439.smethod_0(-435358703))
						{
							Class391 class4 = new Class391();
							class4.int_0 = int.Parse(source.FirstOrDefault(Class392.class392_0.method_15).Split('=')[1]);
							class4.int_1 = int.Parse(source.FirstOrDefault(Class392.class392_0.method_16).Split('=')[1]);
							int tempID = int.Parse(source.FirstOrDefault(Class392.class392_0.method_17).Split('=')[1]);
							int num3 = int.Parse(source.FirstOrDefault(Class392.class392_0.method_18).Split('=')[1]);
							string message = source.FirstOrDefault(Class392.class392_0.method_19).Split('=')[1];
							if (num3 == 0)
							{
								OrderProgressEventArgs args7 = default(OrderProgressEventArgs);
								args7.Order = null;
								args7.TempID = tempID;
								args7.Exception = new Exception(message);
								args7.Type = ProgressType.Rejected;
								gclass79_0.bool_1 = false;
								gclass79_0.orderProgressEventHandler_0?.Invoke(gclass79_0, args7);
							}
							else
							{
								OrderProgressEventArgs args8 = default(OrderProgressEventArgs);
								args8.Order = null;
								args8.TempID = tempID;
								args8.Exception = null;
								args8.Type = ProgressType.ClosedBy;
								gclass79_0.bool_1 = false;
								gclass79_0.orderProgressEventHandler_0?.Invoke(gclass79_0, args8);
							}
							Order order2 = gclass39_0.list_0.FirstOrDefault(class4.method_0);
							try
							{
								if (order2 == null)
								{
									gclass39_0.list_0.Remove(order2);
								}
							}
							catch (Exception)
							{
							}
							order2 = gclass39_0.list_0.FirstOrDefault(class4.method_1);
							try
							{
								if (order2 == null)
								{
									gclass39_0.list_0.Remove(order2);
								}
							}
							catch (Exception)
							{
							}
						}
						if (text2 == Class439.smethod_0(-435417647))
						{
							gclass39_0.double_1 = double.Parse(source.First(Class392.class392_0.method_20).Split('=')[1]);
							gclass39_0.double_2 = double.Parse(source.First(Class392.class392_0.method_21).Split('=')[1]);
							gclass39_0.double_0 = double.Parse(source.First(Class392.class392_0.method_22).Split('=')[1]);
							gclass39_0.double_3 = double.Parse(source.First(Class392.class392_0.method_23).Split('=')[1]);
						}
						if (text2 == Class439.smethod_0(-435357719))
						{
							Class389 class5 = new Class389();
							class5.int_0 = int.Parse(source.First(Class392.class392_0.method_24).Split('=')[1]);
							double profit = double.Parse(source.First(Class392.class392_0.method_25).Split('=')[1]);
							Order order3 = gclass39_0.list_0.FirstOrDefault(class5.method_0);
							if (order3 != null)
							{
								order3.Profit = profit;
							}
						}
					}
				}
				catch (Exception)
				{
					method_0(Class439.smethod_0(-435289823) + Encoding.ASCII.GetString(array, 0, num2), bool_1: false);
				}
				continue;
			}
			catch (Exception ex4)
			{
				if (gClass.bool_0)
				{
					try
					{
						method_0(Class439.smethod_0(-435289851) + ex4.Message, bool_1: false);
					}
					catch (Exception)
					{
					}
				}
				continue;
			}
		}
		if (num == 0)
		{
			gclass39_0.bool_0 = false;
			if (!gclass79_0.bool_0)
			{
				method_2();
				gclass79_0.disconnectEventHandler_0?.Invoke(gclass79_0, default(DisconnectEventArgs));
				gclass39_0.disconnectEventHandler_0?.Invoke(gclass39_0, default(DisconnectEventArgs));
			}
		}
		if (num == 1)
		{
			gclass79_0.bool_0 = false;
			if (!gclass39_0.bool_0)
			{
				method_2();
				gclass79_0.disconnectEventHandler_0?.Invoke(gclass79_0, default(DisconnectEventArgs));
				gclass39_0.disconnectEventHandler_0?.Invoke(gclass39_0, default(DisconnectEventArgs));
			}
		}
		try
		{
			list_2.Remove(object_0 as GClass65);
		}
		catch (Exception)
		{
		}
	}

	public void method_5()
	{
		method_8();
		if (tcpListener_0 != null && tcpListener_0.Server.Connected)
		{
			method_2();
			tcpListener_0 = null;
		}
		while (!method_1())
		{
			Thread.Sleep(5000);
		}
		method_11();
		ProcessStartInfo processStartInfo = new ProcessStartInfo();
		processStartInfo.CreateNoWindow = true;
		processStartInfo.UseShellExecute = false;
		processStartInfo.FileName = Class439.smethod_0(-435284482);
		processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
		processStartInfo.WorkingDirectory = string_6;
		processStartInfo.Arguments = Class439.smethod_0(-435289887);
		try
		{
			Process.Start(processStartInfo);
		}
		catch (Exception ex)
		{
			MessageBox.Show(Class439.smethod_0(-435289944) + string_6 + Class439.smethod_0(-435289969) + ex.Message);
		}
	}

	public void method_6()
	{
		method_8();
		method_2();
	}

	public void method_7()
	{
	}

	private void method_8()
	{
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			if (process.ProcessName == Class439.smethod_0(-435289954) && process.MainModule != null && string.Compare(process.MainModule.FileName, string_6 + Class439.smethod_0(-435290007), StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				process.Kill();
			}
		}
	}

	private void method_9(string string_9, string string_10, string string_11, string string_12)
	{
		Class396 @class = new Class396();
		@class.string_0 = string_10;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = Class362.smethod_1(executingAssembly).Single(@class.method_0);
		using Stream stream = executingAssembly.GetManifestResourceStream(name);
		StreamReader streamReader = new StreamReader(stream);
		try
		{
			string text = streamReader.ReadToEnd();
			if (string_11 != string.Empty)
			{
				text = text.Replace(Class439.smethod_0(-435289987), Class439.smethod_0(-435290036) + string_11 + Class439.smethod_0(-435290019));
			}
			if (string_12 != string.Empty)
			{
				text = text.Replace(Class439.smethod_0(-435416595), Class439.smethod_0(-435416595) + string_12);
			}
			try
			{
				File.WriteAllText(string_6 + Class439.smethod_0(-435380371) + string_9 + Class439.smethod_0(-435380371) + @class.string_0, text, Encoding.ASCII);
			}
			catch (Exception ex)
			{
				MessageBox.Show(Class439.smethod_0(-435290067) + @class.string_0 + Class439.smethod_0(-435289969) + ex.Message);
			}
		}
		finally
		{
			((IDisposable)streamReader).Dispose();
		}
	}

	private void method_10(string string_9, string string_10, string string_11)
	{
		Class393 @class = new Class393();
		@class.string_0 = string_10;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = Class362.smethod_1(executingAssembly).Single(@class.method_0);
		string text = ((string_11 == string.Empty) ? @class.string_0 : string_11);
		try
		{
			FileStream fileStream = new FileStream(string_6 + Class439.smethod_0(-435380371) + string_9 + Class439.smethod_0(-435380371) + text, FileMode.Create, FileAccess.Write);
			try
			{
				executingAssembly.GetManifestResourceStream(name).CopyTo(fileStream);
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(Class439.smethod_0(-435290067) + @class.string_0 + Class439.smethod_0(-435289969) + ex.Message);
		}
	}

	private static void smethod_2(string string_9)
	{
		if (Directory.Exists(string_9))
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(string_9);
			FileInfo[] files = directoryInfo.GetFiles();
			for (int i = 0; i < files.Length; i++)
			{
				files[i].Delete();
			}
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			for (int i = 0; i < directories.Length; i++)
			{
				directories[i].Delete(recursive: true);
			}
		}
	}

	public bool method_11()
	{
		if (!Directory.Exists(string_6))
		{
			try
			{
				Directory.CreateDirectory(string_6);
			}
			catch (Exception ex)
			{
				MessageBox.Show(Class439.smethod_0(-435290098) + ex.Message);
				return false;
			}
		}
		string text = Class439.smethod_0(-435289104) + string_4 + Class439.smethod_0(-435289150) + int_0 + Class439.smethod_0(-435289124) + string_5 + Class439.smethod_0(-435289171);
		if (string_1 != string.Empty)
		{
			text += Class439.smethod_0(-435289279);
			text = text + Class439.smethod_0(-435289303) + string_1 + Class439.smethod_0(-435393553);
			text = text + Class439.smethod_0(-435289284) + string_0 + Class439.smethod_0(-435393553);
			if (string_2 != string.Empty)
			{
				text = text + Class439.smethod_0(-435289331) + string_2 + Class439.smethod_0(-435393553);
			}
			if (string_3 != string.Empty)
			{
				text = text + Class439.smethod_0(-435289325) + string_3 + Class439.smethod_0(-435393553);
			}
		}
		try
		{
			File.WriteAllText(string_6 + Class439.smethod_0(-435289372), text, Encoding.ASCII);
		}
		catch (Exception ex2)
		{
			MessageBox.Show(Class439.smethod_0(-435289398) + ex2.Message);
			return false;
		}
		try
		{
			ZipArchive val = ZipFile.Open(string_7, (ZipArchiveMode)0);
			try
			{
				val.smethod_0(string_6, bool_0: true);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex3)
		{
			MessageBox.Show(Class439.smethod_0(-435289419) + ex3.Message);
			return false;
		}
		smethod_2(string_6 + Class439.smethod_0(-435289498));
		smethod_2(string_6 + Class439.smethod_0(-435289522));
		method_9(Class439.smethod_0(-435289512), Class439.smethod_0(-435289565), Class439.smethod_0(-435289551) + int_1 + Class439.smethod_0(-435289587), string_8);
		method_9(Class439.smethod_0(-435289512), Class439.smethod_0(-435289583), Class439.smethod_0(-435289551) + int_1 + Class439.smethod_0(-435289587), string_8);
		method_9(Class439.smethod_0(-435289512), Class439.smethod_0(-435288601), string.Empty, string.Empty);
		method_10(Class439.smethod_0(-435288585), Class439.smethod_0(-435288614), string.Empty);
		method_10(Class439.smethod_0(-435288585), Class439.smethod_0(-435288666), string.Empty);
		method_10(Class439.smethod_0(-435288702), Class439.smethod_0(-435288681), Class439.smethod_0(-435288717));
		method_10(Class439.smethod_0(-435288702), Class439.smethod_0(-435288681), Class439.smethod_0(-435288750));
		method_10(Class439.smethod_0(-435288702), Class439.smethod_0(-435288771), string.Empty);
		method_12();
		return true;
	}

	public bool method_12()
	{
		try
		{
			BinaryWriter binaryWriter = new BinaryWriter(File.Open(string_6 + Class439.smethod_0(-435288830), FileMode.Create));
			try
			{
				byte[] array = null;
				byte[] array2 = null;
				array = BitConverter.GetBytes(list_0.Count);
				for (int i = 0; i < list_0.Count; i++)
				{
					array2 = BitConverter.GetBytes(list_0[i].Length);
					array = array.Concat(array2).ToArray();
					array2 = Encoding.Unicode.GetBytes(list_0[i]);
					array = array.Concat(array2).ToArray();
				}
				binaryWriter.Write(array);
				binaryWriter.Close();
				return true;
			}
			catch (Exception ex)
			{
				method_0(Class439.smethod_0(-435288864) + ex.Message, bool_1: false);
				return false;
			}
			finally
			{
				((IDisposable)binaryWriter).Dispose();
			}
		}
		catch (Exception ex2)
		{
			method_0(Class439.smethod_0(-435288874) + ex2.Message, bool_1: false);
			return false;
		}
	}
}
