using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using FXCommonObjects;
using Microsoft.Win32;

// XTB connector (src/Xtb.cs, src/XtbWire.cs) against an in-process fake of the xStation5 platform (FakeXtb below):
// wire format checked against bytes captured from the real web platform, login, symbols, prices, market state,
// open / close fills, refusals, lost replies, broker-side closes, stream drops, token renewal, settings.
// No real broker is contacted. From the repository root, after .\build.ps1:
//   dotnet build tests\xtb -o %TEMP%\xtbtest && %TEMP%\xtbtest\xtb-tests.exe
// Expected last line: ALL PASSED (exit code 0).
internal static partial class XtbTest
{
	private static int fails;

	private static void Check(bool ok, string what)
	{
		Console.Error.WriteLine((ok ? "  PASS " : "  FAIL ") + what);
		if (!ok)
		{
			fails++;
		}
	}

	private static bool WaitFor(Func<bool> cond, int ms = 3000)
	{
		Stopwatch sw = Stopwatch.StartNew();
		while (sw.ElapsedMilliseconds < ms)
		{
			if (cond())
			{
				return true;
			}
			Thread.Sleep(10);
		}
		return cond();
	}

	private static byte[] Hex(string h)
	{
		h = h.Replace(" ", string.Empty);
		byte[] b = new byte[h.Length / 2];
		for (int i = 0; i < b.Length; i++)
		{
			b[i] = Convert.ToByte(h.Substring(i * 2, 2), 16);
		}
		return b;
	}

	private static string ToHex(byte[] b)
	{
		return string.Concat(b.Select(x => x.ToString("x2")));
	}

	// ------------------------------------------------------------ fake platform

	internal sealed class FakeStream : IDisposable
	{
		public string Method;

		public PbMsg Request;

		public Action<byte[]> OnMessage;

		public Action<string> OnEnd;

		public volatile bool Closed;

		public void Send(PbWriter w)
		{
			if (!Closed)
			{
				OnMessage(w.ToArray());
			}
		}

		public void End(string why)
		{
			if (!Closed)
			{
				Closed = true;
				OnEnd(why);
			}
		}

		public void Dispose()
		{
			Closed = true;
		}
	}

	internal sealed class FakePos
	{
		public long Id;

		public long OrderId;

		public int Inst;

		public bool Buy;

		public double Lots;

		public double Price;

		public long ProfitCents;
	}

	internal sealed class FakeXtb : IXtbTransport
	{
		public readonly Dictionary<string, int> Tickers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
		{
			["US30"] = 4129,
			["US100"] = 4128,
			["DE40"] = 16886,
			["GOLD"] = 4163,
			["BITCOIN"] = 6593,
			["ETHEREUM"] = 6595
		};

		public XtbLogin LoginResult = new XtbLogin { Http = 201, Phase = "TGT_CREATED", Ticket = "TGT-1-test" };

		public int LoginCalls;

		public int TokenCalls;

		public int TokenWithTgt;

		public int TokenError;

		public bool FailRefreshWithoutTgt;

		public string LastServer;

		public long LastAccount;

		public string LastToken;

		public readonly ConcurrentQueue<PbMsg> Opens = new ConcurrentQueue<PbMsg>();

		public readonly ConcurrentQueue<PbMsg> Closes = new ConcurrentQueue<PbMsg>();

		public readonly ConcurrentQueue<byte[]> RawOpens = new ConcurrentQueue<byte[]>();

		public readonly ConcurrentQueue<byte[]> RawCloses = new ConcurrentQueue<byte[]>();

		public readonly List<FakeStream> Streams = new List<FakeStream>();

		public readonly Dictionary<long, FakePos> Positions = new Dictionary<long, FakePos>();

		// Behaviour of the next open: "fill", "fill-before-reply", "error", "minvalue", "timeout-fill", "timeout-none", "unauth".
		public string OpenMode = "fill";

		// Behaviour of the next close: "close", "notfound", "notclosed", "timeout-close".
		public string CloseMode = "close";

		public long NextId = 935141833;

		private readonly object sync = new object();

		public void Reset()
		{
		}

		public XtbLogin Login(string username, string password, string fingerprint)
		{
			Interlocked.Increment(ref LoginCalls);
			return LoginResult;
		}

		private static XtbCall Reply(PbWriter w)
		{
			return new XtbCall
			{
				Http = 200,
				Grpc = 0,
				Messages = new List<byte[]> { w.ToArray() },
				Ms = 3
			};
		}

		public FakeStream Positionsstream()
		{
			lock (sync)
			{
				return Streams.LastOrDefault(s => s.Method == XtbConnector.MPositions && !s.Closed);
			}
		}

		public FakeStream Quotes(int inst)
		{
			lock (sync)
			{
				return Streams.LastOrDefault(s => s.Method == XtbConnector.MQuotes && !s.Closed && s.Request.Int(2) == inst);
			}
		}

		public int QuoteStreamsOpened(int inst)
		{
			lock (sync)
			{
				return Streams.Count(s => s.Method == XtbConnector.MQuotes && s.Request.Int(2) == inst);
			}
		}

		public static PbWriter Price(double v, int scale)
		{
			return PbMsg.ScaledWriter(v, scale);
		}

		public void Quote(int inst, double bid, double ask, int disabledReason = 0)
		{
			PbWriter state = disabledReason == 0 ? new PbWriter().Msg(1, new PbWriter()) : new PbWriter().Msg(2, new PbWriter().Int(1, disabledReason));
			PbWriter ok = new PbWriter().Int(1, 1).Msg(3, new PbWriter().Msg(1, Price(ask, 1)).Msg(2, state)).Msg(4, new PbWriter().Msg(1, Price(bid, 1)).Msg(2, state));
			Quotes(inst)?.Send(new PbWriter().Msg(1, ok));
		}

		public void QuoteDisabled(int inst, bool closeOnly)
		{
			PbWriter d = new PbWriter().Int(1, 3);
			d.Msg(closeOnly ? 3 : 2, new PbWriter().Int(1, 3));
			Quotes(inst)?.Send(new PbWriter().Msg(3, d));
		}

		private static PbWriter PosMsg(FakePos p, bool detail)
		{
			PbWriter w = new PbWriter().Int(1, p.Id).Msg(2, Valuation(p));
			if (detail)
			{
				w.Msg(3, new PbWriter().Msg(1, PbMsg.ScaledWriter(p.Lots, 2)).Int(7, p.Buy ? 1 : 2).Double(9, p.Price).Int(11, 1797267007620L).Int(14, p.OrderId));
			}
			return w;
		}

		private static PbWriter Valuation(FakePos p)
		{
			return new PbWriter().Int(1, p.ProfitCents).Int(3, p.ProfitCents).Double(4, p.Price + 1.0);
		}

		public static PbWriter Event(int type, IEnumerable<FakePos> list, bool detail)
		{
			PbWriter ok = new PbWriter().Int(1, type);
			foreach (IGrouping<int, FakePos> g in list.GroupBy(x => x.Inst))
			{
				PbWriter grp = new PbWriter();
				foreach (FakePos p in g)
				{
					grp.Msg(2, type == 2 ? new PbWriter().Int(1, p.Id) : PosMsg(p, detail));
				}
				ok.Msg(2, new PbWriter().Msg(1, new PbWriter().Msg(2, new PbWriter().Int(1, g.Key))).Msg(3, grp));
			}
			return new PbWriter().Msg(1, ok);
		}

		public FakePos AddPosition(int inst, bool buy, double lots, double price, long orderId = 0, bool push = true)
		{
			FakePos p;
			lock (sync)
			{
				long oid = orderId != 0 ? orderId : Interlocked.Increment(ref NextId);
				p = new FakePos { Id = oid + 1, OrderId = oid, Inst = inst, Buy = buy, Lots = lots, Price = price, ProfitCents = -27 };
				Positions[p.Id] = p;
			}
			if (push)
			{
				Positionsstream()?.Send(Event(1, new[] { p }, detail: true));
			}
			return p;
		}

		public void RemovePosition(long id, bool push = true)
		{
			FakePos p;
			lock (sync)
			{
				if (!Positions.TryGetValue(id, out p))
				{
					return;
				}
				Positions.Remove(id);
			}
			if (push)
			{
				Positionsstream()?.Send(Event(2, new[] { p }, detail: false));
			}
		}

		public XtbCall Unary(string method, byte[] request, string token, int timeoutMs)
		{
			PbMsg req = PbMsg.Parse(request);
			if (method == XtbConnector.MAuth)
			{
				Interlocked.Increment(ref TokenCalls);
				bool withTgt = req.Has(1);
				if (withTgt)
				{
					Interlocked.Increment(ref TokenWithTgt);
				}
				LastAccount = req.Msg(2).Long(1);
				LastServer = req.Msg(2).Str(2);
				if (TokenError != 0)
				{
					return Reply(new PbWriter().Msg(2, new PbWriter().Int(1, TokenError).Str(2, "nope")));
				}
				if (!withTgt && FailRefreshWithoutTgt)
				{
					return new XtbCall { Http = 200, Grpc = 16, GrpcMessage = "unauthenticated" };
				}
				return Reply(new PbWriter().Msg(1, new PbWriter().Str(1, "jwt-" + TokenCalls)));
			}
			LastToken = token;
			if (method == XtbConnector.MSearch)
			{
				string q = req.Str(1);
				PbWriter ok = new PbWriter();
				foreach (KeyValuePair<string, int> t in Tickers.Where(t => t.Key.StartsWith(q, StringComparison.OrdinalIgnoreCase) || q.StartsWith(t.Key, StringComparison.OrdinalIgnoreCase)))
				{
					ok.Msg(1, new PbWriter().Msg(1, new PbWriter().Msg(2, new PbWriter().Int(1, t.Value))).Str(2, t.Key).Str(3, t.Key));
				}
				// A stock with the same start, as the real search returns: never taken for an index.
				ok.Msg(1, new PbWriter().Msg(1, new PbWriter().Msg(1, new PbWriter().Int(1, 99))).Str(2, q + "X.US"));
				return Reply(new PbWriter().Msg(1, ok));
			}
			if (method == XtbConnector.MTicket)
			{
				int id = req.Int(1);
				double min = id == 4128 ? 0.003 : 0.01;
				double step = id == 4128 ? 0.001 : 0.01;
				PbWriter stepper = new PbWriter().Double(1, min).Double(2, 36.0).Double(3, step);
				PbWriter vol = new PbWriter().Msg(1, PbMsg.ScaledWriter(min, 3)).Msg(2, stepper).Int(3, id == 4128 ? 3 : 2);
				PbWriter resp = new PbWriter().Msg(1, new PbWriter().Int(1, 2).Str(2, "X")).Msg(2, new PbWriter().Msg(1, new PbWriter().Msg(1, new PbWriter().Msg(1, vol)))).Msg(4, new PbWriter().Str(1, "EUR")).Msg(5, new PbWriter().Msg(6, PbMsg.ScaledWriter(20, 0)));
				return Reply(resp);
			}
			if (method == XtbConnector.MOpen)
			{
				RawOpens.Enqueue(request);
				Opens.Enqueue(req);
				bool buy = req.Int(3) == 1;
				double lots = PbMsg.Scaled(req.Msg(2).Msg(2));
				string mode = OpenMode;
				long oid = Interlocked.Increment(ref NextId);
				switch (mode)
				{
				case "error":
					return Reply(new PbWriter().Str(1, "trace").Msg(3, new PbWriter().Msg(1, new PbWriter().Int(1, 1032).Str(2, "Market closed"))));
				case "minvalue":
					return Reply(new PbWriter().Str(1, "trace").Msg(3, new PbWriter().Msg(3, new PbWriter().Int(1, 10).Str(2, "EUR"))));
				case "unauth":
					return new XtbCall { Http = 200, Grpc = 16, GrpcMessage = "token expired", Ms = 2 };
				case "timeout-fill":
					AddPosition(req.Int(1), buy, lots, 26289.7, oid);
					return new XtbCall { Http = 0, Error = "A task was canceled.", Ms = timeoutMs };
				case "timeout-none":
					return new XtbCall { Http = 0, Error = "A task was canceled.", Ms = timeoutMs };
				case "notsent":
					return new XtbCall { Http = 0, NotSent = true, Error = "Unable to connect to the remote server" };
				case "fill-before-reply":
					AddPosition(req.Int(1), buy, lots, 26289.7, oid);
					return Reply(new PbWriter().Str(1, "trace").Msg(2, new PbWriter().Int(1, oid)));
				default:
					ThreadPoolLater(30, () => AddPosition(req.Int(1), buy, lots, 26289.7, oid));
					return Reply(new PbWriter().Str(1, "trace").Msg(2, new PbWriter().Int(1, oid)));
				}
			}
			if (method == XtbConnector.MClose)
			{
				RawCloses.Enqueue(request);
				Closes.Enqueue(req);
				long id = req.Msg(1).Long(1);
				switch (CloseMode)
				{
				case "notfound":
					return Reply(new PbWriter().Msg(2, new PbWriter().Int(1, 1)));
				case "notclosed":
					return Reply(new PbWriter().Msg(1, new PbWriter().Msg(1, new PbWriter().Int(1, id).Msg(4, new PbWriter()))));
				case "timeout-close":
					ThreadPoolLater(20, () => RemovePosition(id));
					return new XtbCall { Http = 0, Error = "A task was canceled.", Ms = timeoutMs };
				default:
					ThreadPoolLater(20, () => RemovePosition(id));
					return Reply(new PbWriter().Msg(1, new PbWriter().Msg(1, new PbWriter().Int(1, id).Msg(2, new PbWriter().Int(1, id + 50)))));
				}
			}
			return new XtbCall { Http = 404 };
		}

		private static void ThreadPoolLater(int ms, Action a)
		{
			new Thread((ThreadStart)delegate
			{
				Thread.Sleep(ms);
				a();
			})
			{
				IsBackground = true
			}.Start();
		}

		public IDisposable Stream(string method, byte[] request, string token, Action<byte[]> onMessage, Action<string> onEnd)
		{
			FakeStream s = new FakeStream { Method = method, Request = PbMsg.Parse(request), OnMessage = onMessage, OnEnd = onEnd };
			lock (sync)
			{
				Streams.Add(s);
			}
			if (method == XtbConnector.MPositions)
			{
				List<FakePos> all;
				lock (sync)
				{
					all = Positions.Values.ToList();
				}
				ThreadPoolLater(5, () => s.Send(Event(1, all, detail: true)));
			}
			return s;
		}
	}

	// ------------------------------------------------------------ helpers

	private static XtbConnector NewConnector(FakeXtb fake, ConcurrentQueue<FXOrder> events, ConcurrentQueue<string> quotes = null)
	{
		return NewConnectorWith(fake, events, quotes);
	}

	private static XtbConnector NewConnectorWith(IXtbTransport transport, ConcurrentQueue<FXOrder> events, ConcurrentQueue<string> quotes = null, bool twoSymbols = false)
	{
		XtbConnector c = new XtbConnector(transport)
		{
			Username = "user@example.com",
			Password = "secret",
			AccountNumber = "23731368",
			Server = "XS-demo1"
		};
		Set(c, "OpenGiveUpMs", 1500L);
		Set(c, "OpenWarnMs", 600L);
		Set(c, "CloseGiveUpMs", 1500L);
		Set(c, "VanishMs", 300L);
		Set(c, "ReconnectBaseMs", 200);
		c.SymbolsList.Add(new GClass47(1, "US100", 1.0, 1));
		c.SymbolsList.Add(new GClass47(3, "DE40", 1.0, 1));
		if (!twoSymbols)
		{
			c.SymbolsList.Add(new GClass47(2, "US30", 1.0, 1));
			c.SymbolsList.Add(new GClass47(4, "XAUUSD", 1.0, 2));
			c.SymbolsList.Add(new GClass47(5, "BTCUSD", 1.0, 1));
			c.SymbolsList.Add(new GClass47(6, "ETHUSD", 1.0, 2));
		}
		c.OnOrderUpdate += (s, o) => events.Enqueue(o);
		if (quotes != null)
		{
			c.OnNewQuote += (s, sym) => quotes.Enqueue(sym.Name + " " + sym.double_4.ToString("0.0", CultureInfo.InvariantCulture) + "/" + sym.double_5.ToString("0.0", CultureInfo.InvariantCulture));
		}
		return c;
	}

	private static void Set(XtbConnector c, string field, object v)
	{
		typeof(XtbConnector).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).SetValue(c, v);
	}

	private static bool Log(XtbConnector c, string part)
	{
		lock (c.ConnectionLog)
		{
			return c.ConnectionLog.Any(l => l.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0);
		}
	}

	private static XtbConnector Connected(FakeXtb fake, ConcurrentQueue<FXOrder> events, ConcurrentQueue<string> quotes = null)
	{
		XtbConnector c = NewConnector(fake, events, quotes);
		c.Connect();
		WaitFor(() => c.IsConnected, 5000);
		// Prices on all six instruments so the market is open.
		foreach (int id in fake.Tickers.Values)
		{
			WaitFor(() => fake.Quotes(id) != null, 2000);
			fake.Quote(id, 26000.0 + id, 26001.0 + id);
		}
		return c;
	}

	private static FXOrder Order(string symbol, ordSide side, double lots)
	{
		FXOrder o = new FXOrder();
		o.Symbol = symbol;
		o.Side = side;
		o.Volume = lots;
		o.Type = ordType.MARKET;
		o.RequestedPrice = 26000.0;
		return o;
	}

	private static FXOrder Next(ConcurrentQueue<FXOrder> q, int ms = 3000)
	{
		FXOrder o = null;
		WaitFor(() => q.TryDequeue(out o), ms);
		return o;
	}

	// ------------------------------------------------------------ cases

	private static void Main()
	{
		Console.Error.WriteLine("1. wire format = what the web platform sends (bytes captured 14 Dec 2026)");
		{
			// NewMarketOrder US100 (4128) 0.01 lots BUY, ClosePositions position 935137792 0.01 lots.
			byte[] open = new PbWriter().Int(1, 4128).Msg(2, new PbWriter().Msg(2, XtbConnector.SizeWriter(0.01, 3))).Int(3, 1).ToArray();
			Check(ToHex(open) == "08a02012061204080110021801", "NewMarketOrder request bytes match the browser (" + ToHex(open) + ")");
			byte[] close = new PbWriter().Msg(1, new PbWriter().Int(1, 935137792L).Msg(2, XtbConnector.SizeWriter(0.01, 3))).ToArray();
			Check(ToHex(close) == "0a0c0880a4f4bd03120408011002", "ClosePositions request bytes match the browser (" + ToHex(close) + ")");
			byte[] frame = GrpcWeb.Frame(open);
			Check(frame[0] == 0 && frame[4] == open.Length && frame.Length == open.Length + 5, "gRPC-web frame header");
			// Real NewMarketOrder reply: {traceId, success {orderId 935133649}} + trailer grpc-status:0.
			byte[] reply = Hex("000000002e0a2464663436303261652d366465652d346636612d383938622d363735653162656562653133120608d183f4bd03800000000f677270632d7374617475733a300d0a");
			List<byte[]> msgs = new List<byte[]>();
			Dictionary<string, string> trailer = null;
			GrpcWeb.Reader rd = new GrpcWeb.Reader();
			// fed in two pieces, as a network read may split it
			rd.Feed(reply, 20, m => msgs.Add(m), t => trailer = t);
			rd.Feed(reply.Skip(20).ToArray(), reply.Length - 20, m => msgs.Add(m), t => trailer = t);
			PbMsg m0 = msgs.Count == 1 ? PbMsg.Parse(msgs[0]) : null;
			Check(m0 != null && m0.Str(1) == "df4602ae-6dee-4f6a-898b-675e1beebe13" && m0.Msg(2).Long(1) == 935133649L, "real NewMarketOrder reply decoded (order id 935133649)");
			Check(trailer != null && trailer["grpc-status"] == "0", "trailer grpc-status:0 read");
			// Real position stream message: new US100 buy 0.01 @ 26289.7, position 935141834, order 935141833.
			PbMsg pos = PbMsg.Parse(Hex("0aee01080112e9010a05120308a0201adf010a9c010a99010a055553313030120555533130301a274e41534441512031303020696e646578206675747572657320636f6e7472616374202843464429221f68747470733a2f2f6c6f676f732e7874622e636f6d2f75733130302e706e67280132034555523a360a02080110011a280a2609fa7e6abc7493683f11000000000000424019fa7e6abc7493683f21fca9f1d24d62503f28032204080110014003123608cac3f4bd031a2e0a04080110021090bf013801400e49cdcccccc6cacd9405884d1d8aba7346080c6a59b9d3570c9c3f4bd038001011a060a0408011002"));
			PbMsg closeEv = PbMsg.Parse(Hex("0a19080212150a05120308a0201a0c120608d3c3f4bd031a020a00"));
			PbMsg p0 = pos.Msg(1)?.Msgs(2).FirstOrDefault()?.Msg(3)?.Msgs(2).FirstOrDefault();
			Check(p0 != null && p0.Long(1) == 935141834L && p0.Msg(3).Long(14) == 935141833L && Math.Abs(p0.Msg(3).Double(9) - 26289.7) < 1e-9 && PbMsg.Scaled(p0.Msg(3).Msg(1)) == 0.01, "real position message decoded (id, order id, price, volume)");
			Check(pos.Msg(1).Msgs(2)[0].Msg(1).Msg(2).Int(1) == 4128 && closeEv.Msg(1).Int(1) == 2 && closeEv.Msg(1).Msgs(2)[0].Msg(3).Msgs(2)[0].Long(1) == 935141843L, "real CLOSE event decoded (instrument 4128, position 935141843)");
			Check(XtbConnector.TickerCandidates("XAUUSD").Contains("GOLD") && XtbConnector.TickerCandidates("BTCUSD").Contains("BITCOIN") && XtbConnector.TickerCandidates("ETHUSD").Contains("ETHEREUM") && XtbConnector.TickerCandidates("NAS100").Contains("US100") && XtbConnector.TickerCandidates("GER40").Contains("DE40"), "symbol aliases (XAUUSD GOLD, BTCUSD BITCOIN, ETHUSD ETHEREUM, NAS100 US100, GER40 DE40)");
		}

		Console.Error.WriteLine("2. login refused: no fast retry loop");
		{
			FakeXtb f = new FakeXtb { LoginResult = new XtbLogin { Http = 401, Error = "Invalid credentials" } };
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = NewConnector(f, ev);
			c.Connect();
			Check(WaitFor(() => c.Status == ConnectionStatus.BROKEN), "status BROKEN");
			Check(Log(c, "login refused") && Log(c, "Invalid credentials"), "log says login refused with XTB's reason");
			Thread.Sleep(600);
			Check(f.LoginCalls == 1, "not retried within the short delay (" + f.LoginCalls + " login)");
			c.Disconnect();
		}

		Console.Error.WriteLine("3. login needs another step (two-factor)");
		{
			FakeXtb f = new FakeXtb { LoginResult = new XtbLogin { Http = 201, Phase = "TWO_FACTOR_REQUIRED" } };
			XtbConnector c = NewConnector(f, new ConcurrentQueue<FXOrder>());
			c.Connect();
			Check(WaitFor(() => c.Status == ConnectionStatus.BROKEN) && Log(c, "TWO_FACTOR_REQUIRED") && Log(c, "two-factor login is not supported"), "explained in the log");
			c.Disconnect();
		}

		Console.Error.WriteLine("4. wrong account or server");
		{
			FakeXtb f = new FakeXtb { TokenError = 2 };
			XtbConnector c = NewConnector(f, new ConcurrentQueue<FXOrder>());
			c.Connect();
			Check(WaitFor(() => c.Status == ConnectionStatus.BROKEN) && Log(c, "is not one of this login's accounts"), "explained in the log");
			Check(f.LastAccount == 23731368L && f.LastServer == "XS-demo1", "account number and server sent");
			c.Disconnect();
		}

		Console.Error.WriteLine("5. connect, symbols, prices");
		{
			FakeXtb f = new FakeXtb();
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			ConcurrentQueue<string> q = new ConcurrentQueue<string>();
			XtbConnector c = Connected(f, ev, q);
			Check(c.IsConnected, "connected");
			Check(f.TokenWithTgt == 1 && f.LastToken == "jwt-1", "token from the login ticket, used on the calls");
			Check(Log(c, "XAUUSD -> XTB GOLD") && Log(c, "BTCUSD -> XTB BITCOIN") && Log(c, "ETHUSD -> XTB ETHEREUM") && Log(c, "US100 -> XTB US100 (id 4128") && Log(c, "DE40 -> XTB DE40") && Log(c, "US30 -> XTB US30"), "all six symbols mapped");
			Check(c.LotRules("US100", out double st, out double mn, out double mx) && st == 0.001 && mn == 0.003 && mx == 36.0, "lot rules from the ticket configuration");
			Check(c.ContractSize("US100") == 20.0 && c.AccountCurrency == "EUR", "contract size and account currency");
			f.Quote(4128, 26285.5, 26287.0);
			Check(WaitFor(() => q.Contains("US100 26285.5/26287.0")), "US100 bid/ask published to DAAS");
			GClass47 g = c.GetSymbolByName("US100");
			Check(g.double_4 == 26285.5 && g.double_5 == 26287.0, "symbol bid = sell price, ask = buy price");
			c.Disconnect();
		}

		Console.Error.WriteLine("6. open filled (position arrives after the reply)");
		{
			FakeXtb f = new FakeXtb();
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			Check(c.SendOrder(Order("US100", ordSide.BUY, 0.01)), "SendOrder accepted");
			FXOrder fill = Next(ev);
			Check(fill != null && fill.Status == ordStatus.FILLED && fill.FillPrice == 26289.7 && fill.Volume == 0.01, "FILLED at the position's open price");
			f.Opens.TryPeek(out PbMsg req);
			Check(req != null && req.Int(1) == 4128 && PbMsg.Scaled(req.Msg(2).Msg(2)) == 0.01 && req.Int(3) == 1, "request: US100 id, 0.01 lots, BUY");
			Check(fill != null && fill.PositionId == (f.NextId + 1).ToString(CultureInfo.InvariantCulture) && fill.ExchangeOrderId == fill.PositionId, "PositionId = XTB position id (order id + 1)");
			Thread.Sleep(300);
			Check(ev.IsEmpty && f.Opens.Count == 1, "one event, one request");
			c.Disconnect();
		}

		Console.Error.WriteLine("7. position arrives BEFORE the reply (the race that left orphans on MT5)");
		{
			FakeXtb f = new FakeXtb { OpenMode = "fill-before-reply" };
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			c.SendOrder(Order("US30", ordSide.SELL, 0.01));
			FXOrder fill = Next(ev);
			Check(fill != null && fill.Status == ordStatus.FILLED && fill.Side == ordSide.SELL, "FILLED");
			Thread.Sleep(300);
			Check(ev.IsEmpty, "exactly one event");
			c.Disconnect();
		}

		Console.Error.WriteLine("8. refused by XTB with a reason: reported at once, never resent");
		{
			FakeXtb f = new FakeXtb { OpenMode = "error" };
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			c.SendOrder(Order("DE40", ordSide.BUY, 0.01));
			FXOrder r = Next(ev);
			Check(r != null && r.Status == ordStatus.REJECTED && r.Comment.Contains("Market closed") && r.Comment.Contains("1032"), "REJECTED with XTB's message and code");
			Thread.Sleep(500);
			Check(f.Opens.Count == 1, "sent once");
			f.OpenMode = "minvalue";
			c.SendOrder(Order("DE40", ordSide.BUY, 0.01));
			r = Next(ev);
			Check(r != null && r.Status == ordStatus.REJECTED && r.Comment.Contains("lower than the minimum 10 EUR"), "order value below the minimum explained");
			c.Disconnect();
		}

		Console.Error.WriteLine("9. market closed / close only from the platform's trading state");
		{
			FakeXtb f = new FakeXtb();
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			c.SendOrder(Order("US100", ordSide.BUY, 0.01));
			FXOrder fill = Next(ev);
			f.Quote(4128, 26285.5, 26287.0, disabledReason: 4);
			Check(WaitFor(() => c.TradingBlocked("US100") == "MARKET_CLOSED"), "button state MARKET_CLOSED read");
			int sent = f.Opens.Count;
			c.SendOrder(Order("US100", ordSide.BUY, 0.01));
			FXOrder r = Next(ev);
			Check(r != null && r.Status == ordStatus.REJECTED && r.Comment.Contains("MARKET_CLOSED") && f.Opens.Count == sent, "open REJECTED with MARKET_CLOSED, nothing sent");
			FXOrder cl = Order("US100", ordSide.SELL, 0.01);
			cl.ExchangeOrderId = fill.PositionId;
			c.CloseOrder(cl);
			r = Next(ev);
			Check(r != null && r.Status == ordStatus.REJECTED && r.Comment.Contains("MARKET_CLOSED") && r.Comment.Contains("STILL OPEN") && f.Closes.Count == 0, "close REJECTED with MARKET_CLOSED, nothing sent");
			f.QuoteDisabled(4128, closeOnly: true);
			Check(WaitFor(() => c.TradingBlocked("US100") == "CLOSE_ONLY"), "close-only state read");
			c.SendOrder(Order("US100", ordSide.BUY, 0.01));
			r = Next(ev);
			Check(r != null && r.Status == ordStatus.REJECTED && r.Comment.Contains("CLOSE_ONLY"), "open refused in close-only");
			c.CloseOrder(cl);
			r = Next(ev);
			Check(r != null && r.Status == ordStatus.FILLED && f.Closes.Count == 1, "close still allowed in close-only");
			f.Quote(4128, 26285.5, 26287.0);
			Check(WaitFor(() => c.TradingBlocked("US100") == null) && Log(c, "trading open again"), "open again with the next normal price");
			c.Disconnect();
		}

		Console.Error.WriteLine("10. reply lost after sending: found in the positions, or given up");
		{
			FakeXtb f = new FakeXtb { OpenMode = "timeout-fill" };
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			c.SendOrder(Order("US100", ordSide.BUY, 0.01));
			FXOrder fill = Next(ev);
			Check(fill != null && fill.Status == ordStatus.FILLED && Log(c, "outcome unknown") && Log(c, "symbol, side and size"), "FILLED from the position list (symbol, side, size)");
			f.OpenMode = "timeout-none";
			c.SendOrder(Order("US100", ordSide.BUY, 0.01));
			FXOrder r = Next(ev, 4000);
			Check(r != null && r.Status == ordStatus.REJECTED && r.Comment.Contains("CHECK THE POSITION AT THE BROKER"), "given up after OpenGiveUpMs with 'check at the broker'");
			Check(f.Opens.Count == 2, "never resent");
			f.OpenMode = "notsent";
			c.SendOrder(Order("US100", ordSide.BUY, 0.01));
			r = Next(ev);
			Check(r != null && r.Status == ordStatus.REJECTED && r.Comment.Contains("not sent"), "connection refused before sending: REJECTED at once");
			c.Disconnect();
		}

		Console.Error.WriteLine("11. sizes follow XTB's lot rules");
		{
			FakeXtb f = new FakeXtb();
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			c.SendOrder(Order("US100", ordSide.BUY, 0.0015));
			FXOrder r = Next(ev);
			Check(r != null && r.Status == ordStatus.REJECTED && r.Comment.Contains("below the minimum") && f.Opens.Count == 0, "below 0.003 refused, not raised to the minimum");
			c.SendOrder(Order("US100", ordSide.BUY, 0.0124));
			r = Next(ev);
			f.Opens.TryPeek(out PbMsg req);
			Check(r != null && r.Status == ordStatus.FILLED && req != null && PbMsg.Scaled(req.Msg(2).Msg(2)) == 0.012, "0.0124 sent as 0.012 (step 0.001)");
			c.Disconnect();
		}

		Console.Error.WriteLine("12. close filled, with XTB's own P/L");
		{
			FakeXtb f = new FakeXtb();
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			c.SendOrder(Order("US100", ordSide.BUY, 0.01));
			FXOrder fill = Next(ev);
			f.Quote(4128, 26280.0, 26281.5);
			FXOrder cl = Order("US100", ordSide.SELL, 0.01);
			cl.ExchangeOrderId = fill.PositionId;
			Check(c.CloseOrder(cl), "CloseOrder accepted");
			FXOrder done = Next(ev);
			f.Closes.TryPeek(out PbMsg req);
			Check(req != null && req.Msg(1).Long(1).ToString(CultureInfo.InvariantCulture) == fill.PositionId && PbMsg.Scaled(req.Msg(1).Msg(2)) == 0.01, "request: position id, full volume");
			Check(done != null && done.Status == ordStatus.FILLED && done.PositionId == fill.PositionId && done.FillPrice == 26280.0, "close FILLED at the bid");
			Check(done != null && done.Profit == -0.27 && c.HasBrokerProfit(done), "P/L = XTB's last net profit (-0.27), marked as broker P/L");
			Check(!c.CloseOrderPart(cl, 0.005), "partial close not supported (false, logged)");
			c.Disconnect();
		}

		Console.Error.WriteLine("13. close answers: not found, not closed, lost reply");
		{
			FakeXtb f = new FakeXtb();
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			c.SendOrder(Order("US100", ordSide.BUY, 0.01));
			FXOrder a = Next(ev);
			c.SendOrder(Order("US100", ordSide.BUY, 0.01));
			FXOrder b = Next(ev);
			c.SendOrder(Order("US100", ordSide.BUY, 0.01));
			FXOrder d = Next(ev);
			f.CloseMode = "notclosed";
			FXOrder cl = Order("US100", ordSide.SELL, 0.01);
			cl.ExchangeOrderId = a.PositionId;
			c.CloseOrder(cl);
			FXOrder r = Next(ev);
			Check(r != null && r.Status == ordStatus.REJECTED && r.Comment.Contains("STILL OPEN"), "not closed by XTB: REJECTED, still open");
			// Closed by someone else just before our close: XTB says not found, the list confirms it is gone.
			f.CloseMode = "notfound";
			f.RemovePosition(long.Parse(b.PositionId), push: false);
			FXOrder cl2 = Order("US100", ordSide.SELL, 0.01);
			cl2.ExchangeOrderId = b.PositionId;
			c.CloseOrder(cl2);
			r = Next(ev, 500);
			Check(r == null, "no event while the position is still in the list");
			f.Positionsstream().Send(FakeXtb.Event(2, new[] { new FakePos { Id = long.Parse(b.PositionId), Inst = 4128 } }, false));
			r = Next(ev);
			Check(r != null && r.Status == ordStatus.FILLED && r.PositionId == b.PositionId, "booked as closed when the CLOSE event comes");
			f.CloseMode = "timeout-close";
			FXOrder cl3 = Order("US100", ordSide.SELL, 0.01);
			cl3.ExchangeOrderId = d.PositionId;
			c.CloseOrder(cl3);
			r = Next(ev);
			Check(r != null && r.Status == ordStatus.FILLED && r.PositionId == d.PositionId, "lost reply: FILLED from the CLOSE event");
			c.Disconnect();
		}

		Console.Error.WriteLine("14. closed outside DAAS (platform, broker SL/TP, stop out)");
		{
			FakeXtb f = new FakeXtb();
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			c.SendOrder(Order("DE40", ordSide.SELL, 0.01));
			FXOrder fill = Next(ev);
			FakePos other = f.AddPosition(16886, true, 0.02, 25000.0);
			Thread.Sleep(100);
			f.RemovePosition(other.Id);
			Thread.Sleep(200);
			Check(ev.IsEmpty, "a position DAAS did not open is not reported");
			f.RemovePosition(long.Parse(fill.PositionId));
			FXOrder r = Next(ev);
			Check(r != null && r.Status == ordStatus.FILLED && r.ClientOrderId.StartsWith("XTX") && r.PositionId == fill.PositionId && r.Side == ordSide.BUY, "reported as a close fill (buy closes the short)");
			Check(Log(c, "was closed outside DAAS"), "logged");
			c.Disconnect();
		}

		Console.Error.WriteLine("15. position stream drops: reopened, a position missing from the new list is a broker close");
		{
			FakeXtb f = new FakeXtb();
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			c.SendOrder(Order("BTCUSD", ordSide.BUY, 0.01));
			FXOrder fill = Next(ev);
			FakeStream old = f.Positionsstream();
			f.RemovePosition(long.Parse(fill.PositionId), push: false);
			old.End("connection reset");
			Check(WaitFor(() => f.Positionsstream() != null && f.Positionsstream() != old), "stream reopened");
			FXOrder r = Next(ev);
			Check(r != null && r.Status == ordStatus.FILLED && r.ClientOrderId.StartsWith("XTX"), "missing position reported as closed");
			c.Disconnect();
		}

		Console.Error.WriteLine("16. token renewed; refused renewal falls back to the login ticket");
		{
			FakeXtb f = new FakeXtb();
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = NewConnector(f, ev);
			Set(c, "TokenRefreshMs", 400L);
			c.Connect();
			WaitFor(() => c.IsConnected);
			Check(WaitFor(() => f.TokenCalls >= 2) && f.TokenWithTgt == 1, "renewed without the ticket (cookie), like the web platform");
			f.FailRefreshWithoutTgt = true;
			int withTgt = f.TokenWithTgt;
			Check(WaitFor(() => f.TokenWithTgt > withTgt) && c.IsConnected, "renewal refused: new token with the ticket, still connected");
			c.Disconnect();
		}

		Console.Error.WriteLine("17. session expired on an order: not executed, reconnects");
		{
			FakeXtb f = new FakeXtb { OpenMode = "unauth" };
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			int logins = f.LoginCalls;
			c.SendOrder(Order("US100", ordSide.BUY, 0.01));
			FXOrder r = Next(ev);
			Check(r != null && r.Status == ordStatus.REJECTED && r.Comment.Contains("not executed"), "REJECTED: not executed");
			f.OpenMode = "fill";
			Check(WaitFor(() => f.LoginCalls > logins && c.IsConnected, 5000), "logged in again");
			c.Disconnect();
		}

		Console.Error.WriteLine("18. silent price stream reopened");
		{
			FakeXtb f = new FakeXtb();
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = NewConnector(f, ev);
			Set(c, "QuoteSilenceMs", 500L);
			c.Connect();
			WaitFor(() => c.IsConnected);
			Check(WaitFor(() => f.QuoteStreamsOpened(4163) >= 2, 4000), "GOLD stream without prices reopened");
			f.Quotes(4129)?.End("server closed");
			Check(WaitFor(() => f.QuoteStreamsOpened(4129) >= 2, 4000), "ended US30 stream reopened");
			c.Disconnect();
		}

		Console.Error.WriteLine("19. orders in flight survive a reconnect");
		{
			FakeXtb f = new FakeXtb { OpenMode = "timeout-none" };
			ConcurrentQueue<FXOrder> ev = new ConcurrentQueue<FXOrder>();
			XtbConnector c = Connected(f, ev);
			Set(c, "OpenGiveUpMs", 4000L);
			c.SendOrder(Order("ETHUSD", ordSide.BUY, 0.01));
			WaitFor(() => Log(c, "outcome unknown"));
			// The order did reach XTB; the connection drops and comes back with the position in the new list.
			f.Positions[999001] = new FakePos { Id = 999001, OrderId = 999000, Inst = 6595, Buy = true, Lots = 0.01, Price = 3100.5 };
			f.Positionsstream().End("connection reset");
			FXOrder r = Next(ev, 5000);
			Check(r != null && r.Status == ordStatus.FILLED && r.PositionId == "999001" && r.FillPrice == 3100.5, "FILLED from the reopened list");
			c.Disconnect();
		}

		Console.Error.WriteLine("20. settings saved and loaded (password encrypted)");
		{
			string key = "Software\\DAAS_xtb_test";
			XtbConnector a = new XtbConnector(new FakeXtb())
			{
				Username = "user@example.com",
				Password = "p@ss wörd",
				AccountNumber = "23731368",
				Server = "XS-demo1",
				Fingerprint = "ab12"
			};
			a.SymbolsList.Add(new GClass47(1, "US100", 1.0, 1));
			a.SaveToRegistry(key);
			string stored = Registry.CurrentUser.OpenSubKey(key).GetValue("XTBPassword").ToString();
			XtbConnector b = new XtbConnector(new FakeXtb());
			b.LoadFromRegistry(key);
			Check(stored.StartsWith("dpapi:") && !stored.Contains("p@ss"), "password stored encrypted");
			Check(b.Username == a.Username && b.Password == a.Password && b.AccountNumber == a.AccountNumber && b.Server == a.Server && b.Fingerprint == "ab12" && b.SymbolsList.Count == 1, "settings and symbols load back");
			Registry.CurrentUser.DeleteSubKeyTree(key, false);
		}

		ChromeCases();

		Console.Error.WriteLine(fails == 0 ? "ALL PASSED" : (fails + " FAILED"));
		Console.WriteLine(fails == 0 ? "ALL PASSED" : (fails + " FAILED"));
		Environment.Exit(fails == 0 ? 0 : 1);
	}
}
