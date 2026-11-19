using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using FXCommonObjects;
using Microsoft.Win32;

// Binance FIX connector (src/BinanceFix.cs, src/BinanceFix.Scan.cs) and Ed25519 signing (src/Ed25519.cs).
//  1. Ed25519 against the RFC 8032 test vectors; the logon signature and the complete Logon message against the sample
//     in Binance's FIX API documentation; key formats; timestamp / tick-size helpers.
//  2. The connector against MockBinance below, a plain-TCP fake of Binance's FIX market data server (same messages,
//     zero-padded BodyLength like the real one): logon checks (signature, fields, sequence numbers), book ticker
//     snapshot / refresh rules, refused symbols, heartbeats and TestRequests, a dropped and a silent connection,
//     maintenance (News) with a second connection taking over, a refused key, a skewed PC clock, symbol list changes,
//     instrument list (Test login), scan subscriptions, orders refused, registry round trip, feeder guard.
// No Binance server is contacted. From the repository root, after .\build.ps1:
//   dotnet build tests\binance-fix -o %TEMP%\bnfixtest && %TEMP%\bnfixtest\binance-fix-tests.exe
// Expected last line: ALL PASSED (exit code 0). Takes about a minute (heartbeat timeouts are waited for).
internal static class BinanceFixTest
{
	private static int fails;

	private const string DocKeyPem = "-----BEGIN PRIVATE KEY-----\nMC4CAQAwBQYDK2VwBCIEIIJEYWtGBrhACmb9Dvy+qa8WEf0lQOl1s4CLIAB9m89u\n-----END PRIVATE KEY-----";

	private const string DocApiKey = "sBRXrJx2DsOraMXOaUovEhgVRcjOvCtQwnWj8VxkOh1xqboS02SPGfKi2h8spZJb";

	private static void Check(bool ok, string what)
	{
		Console.Error.WriteLine((ok ? "  PASS " : "  FAIL ") + what);
		if (!ok)
		{
			fails++;
		}
	}

	private static bool WaitFor(Func<bool> cond, int ms)
	{
		Stopwatch sw = Stopwatch.StartNew();
		while (sw.ElapsedMilliseconds < ms)
		{
			if (cond())
			{
				return true;
			}
			Thread.Sleep(20);
		}
		return cond();
	}

	private static byte[] Hex(string h)
	{
		byte[] b = new byte[h.Length / 2];
		for (int i = 0; i < b.Length; i++)
		{
			b[i] = Convert.ToByte(h.Substring(i * 2, 2), 16);
		}
		return b;
	}

	private static string ToHex(byte[] b)
	{
		return BitConverter.ToString(b).Replace("-", string.Empty).ToLowerInvariant();
	}

	private static object Internal(string name, params object[] args)
	{
		MethodInfo m = typeof(BinanceFixConnector).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static);
		return m.Invoke(null, args);
	}

	private static bool LogHas(BinanceFixConnector c, string text)
	{
		lock (c.ConnectionLog)
		{
			return c.ConnectionLog.Any(l => l.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
		}
	}

	private static int LogCount(BinanceFixConnector c, string text)
	{
		lock (c.ConnectionLog)
		{
			return c.ConnectionLog.Count(l => l.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
		}
	}

	private static void DumpLog(BinanceFixConnector c, string title)
	{
		Console.Error.WriteLine("    --- " + title + " log (oldest first)");
		lock (c.ConnectionLog)
		{
			foreach (string l in Enumerable.Reverse(c.ConnectionLog.Take(80)))
			{
				Console.Error.WriteLine("    " + l);
			}
		}
	}

	private static int Main()
	{
		try
		{
			Crypto();
			FixEncoding();
			Connector();
		}
		catch (Exception ex)
		{
			Console.Error.WriteLine("  FAIL unexpected exception: " + ex);
			fails++;
		}
		Console.Error.WriteLine(fails == 0 ? "ALL PASSED" : (fails + " FAILED"));
		return fails == 0 ? 0 : 1;
	}

	// ------------------------------------------------------------------------------------------- 1. signing, encoding

	private static void Crypto()
	{
		Console.Error.WriteLine("Ed25519 (RFC 8032 section 7.1)");
		string[][] vectors = new string[3][]
		{
			new string[4] { "9d61b19deffd5a60ba844af492ec2cc44449c5697b326919703bac031cae7f60", "d75a980182b10ab7d54bfed3c964073a0ee172f3daa62325af021a68f707511a", "", "e5564300c360ac729086e2cc806e828a84877f1eb8e5d974d873e065224901555fb8821590a33bacc61e39701cf9b46bd25bf5f0595bbe24655141438e7a100b" },
			new string[4] { "4ccd089b28ff96da9db6c346ec114e0f5b8a319f35aba624da8cf6ed4fb8a6fb", "3d4017c3e843895a92b70aa74d1b7ebc9c982ccf2ec4968cc0cd55f12af4660c", "72", "92a009a9f0d4cab8720e820b5f642540a2b27b5416503f8fb3762223ebdb69da085ac1e43e15996e458f3613d0f11d8c387b2eaeb4302aeeb00d291612bb0c00" },
			new string[4] { "c5aa8df43f9f837bedb7442f31dcb7b166d38535076f094b85ce3a2e0b4458f7", "fc51cd8e6218a1a38da47ed00230f0580816ed13ba3303ac5deb911548908025", "af82", "6291d657deec24024827e69c3abe01a30ce548a284743a445e3680d7db5ac3ac18ff9b538d16f290ae67f760984dc6594a7c15e9716ed28dc027beceea1ec40a" }
		};
		for (int i = 0; i < vectors.Length; i++)
		{
			byte[] seed = Hex(vectors[i][0]);
			Check(ToHex(Ed25519.PublicKey(seed)) == vectors[i][1], "RFC test " + (i + 1) + ": public key");
			Check(ToHex(Ed25519.Sign(seed, Hex(vectors[i][2]))) == vectors[i][3], "RFC test " + (i + 1) + ": signature");
		}

		Console.Error.WriteLine("Private key formats");
		byte[] docSeed = Ed25519.ParsePrivateKey(DocKeyPem, out string why);
		Check(docSeed != null && ToHex(docSeed) == "8244616b4606b8400a66fd0efcbea9af1611fd2540e975b3808b20007d9bcf6e", "PEM file (PKCS#8) " + why);
		Check(Ed25519.ParsePrivateKey("MC4CAQAwBQYDK2VwBCIEIIJEYWtGBrhACmb9Dvy+qa8WEf0lQOl1s4CLIAB9m89u", out why) is byte[] b1 && b1.SequenceEqual(docSeed), "the PEM file's base64 line alone");
		Check(Ed25519.ParsePrivateKey(ToHex(docSeed), out why) is byte[] b2 && b2.SequenceEqual(docSeed), "64 hex digits");
		Check(Ed25519.ParsePrivateKey(Convert.ToBase64String(docSeed), out why) is byte[] b3 && b3.SequenceEqual(docSeed), "raw 32 bytes in base64");
		Check(Ed25519.ToPkcs8Base64(docSeed) == "MC4CAQAwBQYDK2VwBCIEIIJEYWtGBrhACmb9Dvy+qa8WEf0lQOl1s4CLIAB9m89u", "stored form = the PEM base64 line");
		string pub = "-----BEGIN PUBLIC KEY-----\n" + Ed25519.PublicKeyPemBody(docSeed) + "\n-----END PUBLIC KEY-----";
		Check(Ed25519.ParsePrivateKey(pub, out why) == null && why.Contains("public key"), "public key refused: " + why);
		Check(Ed25519.ParsePrivateKey(Ed25519.PublicKeyPemBody(docSeed), out why) == null && why.Contains("public key"), "public key base64 line refused: " + why);
		Check(Ed25519.ParsePrivateKey("-----BEGIN ENCRYPTED PRIVATE KEY-----\nAAAA\n-----END ENCRYPTED PRIVATE KEY-----", out why) == null && why.Contains("password"), "encrypted key refused: " + why);
		Check(Ed25519.ParsePrivateKey("-----BEGIN RSA PRIVATE KEY-----\nAAAA\n-----END RSA PRIVATE KEY-----", out why) == null && why.Contains("Ed25519"), "RSA key refused: " + why);
		Check(Ed25519.ParsePrivateKey("not a key!", out why) == null, "garbage refused: " + why);
		// A valid Ed25519 key whose base64 happens to contain "RSA" (about 1 key in 800) is not taken for an RSA key.
		Check(Ed25519.ParsePrivateKey("-----BEGIN PRIVATE KEY-----\nMC4CAQAwBQYDK2VwBCIEIIyQZgKMe9CohaaDm1kYL7I2IRYRSAgKi2oWkuwdPcGA\n-----END PRIVATE KEY-----", out why) is byte[] rsaLike && ToHex(rsaLike) == "8c9066028c7bd0a885a6839b59182fb23621161148080a8b6a1692ec1d3dc180", "Ed25519 key with 'RSA' inside its base64 accepted " + why);
	}

	private static void FixEncoding()
	{
		Console.Error.WriteLine("FIX encoding (Binance FIX API documentation, 'How to sign Logon <A> request')");
		byte[] seed = Ed25519.ParsePrivateKey(DocKeyPem, out string _);
		string payload = string.Join("\u0001", "A", "EXAMPLE", "SPOT", "1", "20240627-11:17:25.223");
		Check(Convert.ToBase64String(Ed25519.Sign(seed, Encoding.ASCII.GetBytes(payload))) == "4MHXelVVcpkdwuLbl6n73HQUXUf1dse2PCgT1DYqW9w8AVZ1RACFGM+5UdlGPrQHrgtS3CvsRURC1oj73j8gCA==", "signature of the documented payload");
		string body = (string)Internal("LogonBody", seed, DocApiKey, "EXAMPLE", 1, "20240627-11:17:25.223", 30);
		byte[] msg = (byte[])Internal("Encode", "A", 1, "EXAMPLE", "20240627-11:17:25.223", body);
		string expected = "8=FIX.4.4|9=247|35=A|34=1|49=EXAMPLE|52=20240627-11:17:25.223|56=SPOT|95=88|96=4MHXelVVcpkdwuLbl6n73HQUXUf1dse2PCgT1DYqW9w8AVZ1RACFGM+5UdlGPrQHrgtS3CvsRURC1oj73j8gCA==|98=0|108=30|141=Y|553=sBRXrJx2DsOraMXOaUovEhgVRcjOvCtQwnWj8VxkOh1xqboS02SPGfKi2h8spZJb|25035=2|10=227|";
		string got = Encoding.ASCII.GetString(msg).Replace('\u0001', '|');
		Check(got == expected, "Logon message byte for byte as documented (BodyLength 247, CheckSum 227)" + (got == expected ? string.Empty : ("\n      got      " + got + "\n      expected " + expected)));
		string sub = (string)Internal("BookTickerRequestBody", "BOOK_TICKER_STREAM", "BTCUSDT", true);
		Check(sub.Replace('\u0001', '|') == "262=BOOK_TICKER_STREAM|263=1|264=1|266=Y|146=1|55=BTCUSDT|267=2|269=0|269=1|", "book ticker subscription as documented");
		Check(((string)Internal("BookTickerRequestBody", "BOOK_TICKER_STREAM", "BTCUSDT", false)).Replace('\u0001', '|') == "262=BOOK_TICKER_STREAM|263=2|264=1|", "unsubscription as documented");
		byte[] uni = (byte[])Internal("Encode", "V", 2, "EXAMPLE", "20240627-11:17:25.223", "55=\u5E01\u5B89USDT\u0001");
		string uniText = Encoding.UTF8.GetString(uni);
		int bodyLen = int.Parse(Regex.Match(uniText, "\u00019=(\\d+)\u0001").Groups[1].Value);
		int start = uniText.IndexOf("35=", StringComparison.Ordinal);
		int end = uniText.IndexOf("10=", StringComparison.Ordinal);
		Check(bodyLen == Encoding.UTF8.GetByteCount(uniText.Substring(start, end - start)), "BodyLength counts UTF-8 bytes of a non-ASCII symbol");

		Console.Error.WriteLine("Helpers");
		long t = (long)Internal("ParseUtcMs", "20240612-08:52:21.636837");
		Check(t == (long)(new DateTime(2024, 6, 12, 8, 52, 21, 636, DateTimeKind.Utc) - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds, "UTCTIMESTAMP with microseconds");
		Check((long)Internal("ParseUtcMs", "20240612-08:52:21") > 0 && (long)Internal("ParseUtcMs", "2024x612-08:52:21") == 0 && (long)Internal("ParseUtcMs", "20241312-08:52:21") == 0, "UTCTIMESTAMP in seconds; malformed ones give 0");
		Check((int)Internal("DigitsOf", "0.01000000") == 2 && (int)Internal("DigitsOf", "1.00000000") == 0 && (int)Internal("DigitsOf", "0.00000001") == 8 && (int)Internal("DigitsOf", "0.00010000") == 4 && (int)Internal("DigitsOf", "0") == -1, "digits of tick sizes");
		Check((string)Internal("BinanceName", "btc/usdt") == "BTCUSDT" && (string)Internal("BinanceName", "ETH-USDT") == "ETHUSDT", "DAAS names to Binance names");
	}

	// ------------------------------------------------------------------------------------------- 2. against the mock

	private static BinanceFixConnector NewConnector(MockBinance mock, string apiKey = DocApiKey)
	{
		BinanceFixConnector c = new BinanceFixConnector
		{
			Server = "127.0.0.1",
			Port = mock.Port,
			UseTls = false,
			ApiKey = apiKey,
			PrivateKey = DocKeyPem,
			HeartbeatSec = 5
		};
		return c;
	}

	private sealed class Quote
	{
		public string Name;

		public double Bid;

		public double Ask;
	}

	private static void Connector()
	{
		using (MockBinance mock = new MockBinance(Ed25519.ParsePrivateKey(DocKeyPem, out string _), DocApiKey))
		{
			Console.Error.WriteLine("Connect, logon, subscriptions");
			BinanceFixConnector c = NewConnector(mock);
			c.SymbolsList.Add(new GClass47(1, "BTCUSDT", 0.0, 2));
			c.SymbolsList.Add(new GClass47(2, "ETH/USDT", 0.0, 3));
			c.SymbolsList.Add(new GClass47(3, "NOPEUSDT", 0.0, 2));
			ConcurrentQueue<Quote> quotes = new ConcurrentQueue<Quote>();
			List<ConnectionStatus> statuses = new List<ConnectionStatus>();
			c.OnNewQuote += delegate(object o, GClass47 g)
			{
				quotes.Enqueue(new Quote { Name = g.Name, Bid = g.double_4, Ask = g.double_5 });
			};
			c.OnConnectionStatusChanged += delegate(object o, ConnectionStatus s)
			{
				lock (statuses)
				{
					statuses.Add(s);
				}
			};
			c.Connect();
			Check(WaitFor(() => c.Status == ConnectionStatus.CONNECTED, 5000), "connected");
			MockBinance.Conn first = mock.LoggedOn().FirstOrDefault();
			Check(first != null && Regex.IsMatch(first.Sender, "^[a-zA-Z0-9-_]{1,8}$"), "SenderCompID valid: " + first?.Sender);
			Check(first != null && first.LogonOk, "logon signature, API key, ResetSeqNumFlag, MessageHandling, HeartBtInt checked by the mock: " + first?.LogonNote);
			Check(WaitFor(() => mock.Subscribed("BTCUSDT") && mock.Subscribed("ETHUSDT"), 3000), "book tickers subscribed (ETH/USDT as ETHUSDT)");
			Check(WaitFor(() => quotes.Any(q => q.Name == "BTCUSDT" && q.Bid == 67000.01 && q.Ask == 67000.02), 3000), "snapshot raised as a quote");
			Check(c.GetSymbolByName("ETH/USDT").double_4 == 3500.5 && c.GetSymbolByName("ETH/USDT").double_5 == 3500.6, "ETH/USDT symbol priced from ETHUSDT");
			Check(WaitFor(() => LogHas(c, "NOPEUSDT: no prices, Binance refused it: Invalid symbol"), 3000), "unknown symbol: Binance's refusal logged");
			Check(WaitFor(() => LogHas(c, "Binance lists 5 spot instruments"), 3000), "instrument list loaded at connect");
			Check(WaitFor(() => LogHas(c, "ETH/USDT: Digits 3 in the session's symbol list, Binance's tick size has 2"), 3000), "digits that differ from the tick size logged");
			Check(!LogHas(c, "NOPEUSDT: not a Binance spot symbol"), "refused symbol not reported twice");

			Console.Error.WriteLine("Book ticker refreshes");
			Thread.Sleep(200);
			while (quotes.TryDequeue(out Quote _))
			{
			}
			mock.SendX("BTCUSDT", true, mock.Entry(1, 0, 67001.00, 101) + mock.Entry(1, 1, 67001.50, 101));
			Check(WaitFor(() => quotes.Count >= 1, 2000), "refresh raised");
			Thread.Sleep(150);
			Quote[] got = quotes.ToArray();
			Check(got.Length == 1 && got[0].Bid == 67001.00 && got[0].Ask == 67001.50, "both sides of one message raised as ONE quote (" + got.Length + ")");
			while (quotes.TryDequeue(out Quote _))
			{
			}
			mock.SendX("BTCUSDT", true, mock.Entry(1, 0, 67001.00, 102, size: 5.0));
			Thread.Sleep(300);
			Check(quotes.IsEmpty, "quantity-only change: no quote");
			mock.SendX("BTCUSDT", true, mock.Entry(1, 0, 66000.00, 90));
			Thread.Sleep(300);
			Check(quotes.IsEmpty && c.GetSymbolByName("BTCUSDT").double_4 == 67001.00, "older book update id dropped");
			mock.SendX("BTCUSDT", true, mock.Entry(1, 0, 67002.00, 103));
			Thread.Sleep(300);
			Check(quotes.IsEmpty, "crossed book (bid >= ask) not raised");
			mock.SendX("BTCUSDT", false, mock.Entry(1, 0, 67001.10, 104) + mock.Entry(1, 1, 67001.60, 104));
			Check(WaitFor(() => quotes.Any(q => q.Bid == 67001.10 && q.Ask == 67001.60), 2000), "entry without Symbol(55): symbol from MDReqID");
			while (quotes.TryDequeue(out Quote _))
			{
			}
			mock.SendX("BTCUSDT", true, mock.Entry(2, 0, 67001.10, 105));
			Thread.Sleep(300);
			Check(quotes.IsEmpty, "bid deleted: no quote with one side");
			mock.SendX("BTCUSDT", true, mock.Entry(0, 0, 67001.20, 106));
			Check(WaitFor(() => quotes.Any(q => q.Bid == 67001.20 && q.Ask == 67001.60), 2000), "new bid after delete: quote again");

			Console.Error.WriteLine("Heartbeats");
			mock.SendTestRequest("MOCKTR1");
			Check(WaitFor(() => mock.HeartbeatsWith("MOCKTR1") > 0, 2000), "server TestRequest answered with its TestReqID");
			Check(WaitFor(() => first.PlainHeartbeats > 0, 7000), "client heartbeat sent while idle");
			Check(WaitFor(() => first.Got("1"), 10000), "client TestRequest after silence; answered by the mock");
			Check(c.Status == ConnectionStatus.CONNECTED, "still connected after the answered TestRequest");

			Console.Error.WriteLine("Symbol list changes while connected");
			GClass47 sol = new GClass47(4, "SOLUSDT", 0.0, 2);
			c.SymbolsList.Add(sol);
			Check(WaitFor(() => mock.Subscribed("SOLUSDT"), 3000), "added symbol subscribed");
			Check(WaitFor(() => quotes.Any(q => q.Name == "SOLUSDT"), 3000), "added symbol priced");
			c.SymbolsList.Remove(sol);
			Check(WaitFor(() => !mock.Subscribed("SOLUSDT") && mock.Unsubscribed("SOLUSDT"), 3000), "removed symbol unsubscribed with its MDReqID");

			Console.Error.WriteLine("Scan (daas scan)");
			ScanChecks(c, mock, quotes);

			Console.Error.WriteLine("Maintenance (News): a new connection takes over");
			lock (statuses)
			{
				statuses.Clear();
			}
			int connsBefore = mock.All().Count(x => x.LoggedOn);
			mock.SendNews("You'll be disconnected in 60 seconds. Please reconnect.");
			Check(WaitFor(() => mock.All().Count(x => x.LoggedOn) > connsBefore, 5000), "second connection logged on");
			MockBinance.Conn second = mock.All().LastOrDefault(x => x.LoggedOn);
			Check(second != null && second != first && second.Sender != first.Sender, "new SenderCompID " + second?.Sender);
			Check(WaitFor(() => first.Got("5"), 8000), "old connection logged out by the client after the switch");
			Check(WaitFor(() => first.Closed, 4000), "old connection closed");
			Check(second != null && second.SubscribedSymbols().Contains("BTCUSDT") && !second.SubscribedSymbols().Contains("NOPEUSDT"), "new connection has the subscriptions (not the refused symbol)");
			lock (statuses)
			{
				Check(!statuses.Contains(ConnectionStatus.BROKEN) && !statuses.Contains(ConnectionStatus.DISCONNECTED), "status never left CONNECTED (" + string.Join(",", statuses) + ")");
			}
			Check(c.Status == ConnectionStatus.CONNECTED && LogHas(c, "Switched to connection"), "switch logged");
			while (quotes.TryDequeue(out Quote _))
			{
			}
			mock.SendX("BTCUSDT", true, mock.Entry(1, 0, 67003.00, 200) + mock.Entry(1, 1, 67003.50, 200));
			Check(WaitFor(() => quotes.Any(q => q.Bid == 67003.00), 2000), "quotes from the new connection");

			Console.Error.WriteLine("Dropped connection");
			lock (statuses)
			{
				statuses.Clear();
			}
			mock.DropAll();
			Check(WaitFor(() => statuses.Contains(ConnectionStatus.BROKEN), 3000), "reported BROKEN");
			Check(WaitFor(() => c.Status == ConnectionStatus.CONNECTED, 5000), "reconnected");
			Check(WaitFor(() => mock.All().Last(x => x.LoggedOn).SubscribedSymbols().Contains("BTCUSDT"), 3000), "resubscribed");
			while (quotes.TryDequeue(out Quote _))
			{
			}
			mock.SendX("BTCUSDT", true, mock.Entry(1, 0, 67004.00, 300) + mock.Entry(1, 1, 67004.50, 300));
			Check(WaitFor(() => quotes.Any(q => q.Bid == 67004.00), 2000), "quotes after reconnect");
			Check(mock.SubscribeCount("NOPEUSDT") == 1, "refused symbol not asked for again (" + mock.SubscribeCount("NOPEUSDT") + ")");

			Console.Error.WriteLine("Silent connection (no answer to TestRequest)");
			mock.AnswerTestRequests = false;
			lock (statuses)
			{
				statuses.Clear();
			}
			Check(WaitFor(() => statuses.Contains(ConnectionStatus.BROKEN), 16000), "silent connection detected and closed");
			Check(LogHas(c, "no answer to a TestRequest"), "reason logged");
			mock.AnswerTestRequests = true;
			Check(WaitFor(() => c.Status == ConnectionStatus.CONNECTED, 5000), "reconnected after the silent one");

			Console.Error.WriteLine("Disconnect + Connect while a replacement is still logging on");
			int opened = LogCount(c, "Opening a new connection");
			mock.LogonDelayMs = 1500;
			mock.SendNews("You'll be disconnected in 50 seconds. Please reconnect.");
			Check(WaitFor(() => LogCount(c, "Opening a new connection") > opened, 3000), "replacement started");
			c.Disconnect();
			c.Connect();
			Check(WaitFor(() => c.Status == ConnectionStatus.CONNECTED, 6000), "Connect not ignored: connected");
			mock.LogonDelayMs = 0;
			Check(WaitFor(() => mock.LoggedOn().Count == 1, 9000), "the stale replacement logged itself out (" + mock.LoggedOn().Count + " connection(s) left)");
			Thread.Sleep(500);
			Check(c.Status == ConnectionStatus.CONNECTED && mock.LoggedOn().Count == 1, "still connected on one connection");
			while (quotes.TryDequeue(out Quote _))
			{
			}
			mock.SendX("BTCUSDT", true, mock.Entry(1, 0, 67005.00, 400) + mock.Entry(1, 1, 67005.50, 400));
			Check(WaitFor(() => quotes.Any(q => q.Bid == 67005.00), 2000), "quotes on the new connection");

			Console.Error.WriteLine("Orders and account");
			Check(!c.SendOrder(null) && !c.CloseOrder(null) && !c.CancelOrder(null) && !c.CloseOrderPart(null, 1.0), "orders refused");
			Check(LogHas(c, "price feed only"), "refusal explained in the log");
			Check(c.GetBalance() == 0.0 && c.GetEquity() == 0.0, "no balance");

			Console.Error.WriteLine("Sequence numbers and message format (all client messages, all connections)");
			Check(mock.Errors.Count == 0, "mock found no protocol errors" + (mock.Errors.Count > 0 ? (": " + string.Join("; ", mock.Errors.Take(5))) : string.Empty));

			Console.Error.WriteLine("Disconnect");
			MockBinance.Conn live = mock.All().Last(x => x.LoggedOn);
			c.Disconnect();
			Check(WaitFor(() => live.Got("5"), 2000), "logout sent");
			Check(c.Status == ConnectionStatus.DISCONNECTED, "DISCONNECTED");
			int count = mock.All().Count;
			Thread.Sleep(1500);
			Check(mock.All().Count == count, "no reconnect after Disconnect");
			// BNFIX_TEST_LOG=1 shows the connector's log even when everything passed.
			if (fails > 0 || Environment.GetEnvironmentVariable("BNFIX_TEST_LOG") == "1")
			{
				DumpLog(c, "main connector");
			}

			Console.Error.WriteLine("Test login (Probe)");
			BinanceFixConnector p = NewConnector(mock);
			string text = p.Probe(out List<string[]> instruments);
			Check(text.Contains("Logged on") && text.Contains("5 instruments"), "probe text: " + text.Split('\n')[0].Trim());
			Check(instruments.Any(i => i[0] == "XRPUSDT" && i[1] == "USDT" && i[2] == "4"), "instrument list with quote asset and digits");
			Check(WaitFor(() => mock.All().Last().Closed, 3000), "probe connection logged out");

			Console.Error.WriteLine("Refused key");
			BinanceFixConnector bad = NewConnector(mock, "WRONGKEY0000000000000000000000000000000000000000000000000000000");
			bad.Connect();
			Check(WaitFor(() => bad.Status == ConnectionStatus.BROKEN, 5000), "BROKEN");
			Check(LogHas(bad, "Invalid API-key") && LogHas(bad, "FIX_API_READ_ONLY"), "Binance's reason and a hint logged");
			Check(LogHas(bad, "waiting at least 60 s"), "slow retries after a refused key");
			bad.Disconnect();

			Console.Error.WriteLine("Skewed PC clock");
			mock.ClockOffsetMs = 20000;
			BinanceFixConnector skew = NewConnector(mock);
			skew.SymbolsList.Add(new GClass47(1, "BTCUSDT", 0.0, 2));
			skew.Connect();
			Check(WaitFor(() => skew.Status == ConnectionStatus.CONNECTED, 6000), "connected with corrected SendingTime");
			Check(LogHas(skew, "20.0 s behind"), "clock difference logged");
			skew.Disconnect();
			mock.ClockOffsetMs = 0;
			Check(mock.Errors.Count == 0, "mock found no protocol errors" + (mock.Errors.Count > 0 ? (": " + string.Join("; ", mock.Errors.Take(5))) : string.Empty));
		}

		Console.Error.WriteLine("Registry");
		RegistryChecks();

		Console.Error.WriteLine("Feeder guard (strategy windows)");
		using (ComboBox cb = new ComboBox())
		{
			cb.Items.Add(new FXSession { quoteConnectionType = SessionType.BINANCE_FIX });
			cb.Items.Add(new FXSession { quoteConnectionType = SessionType.MT5 });
			cb.SelectedIndex = 0;
			bool feed = GClass13.smethod_10(cb);
			cb.SelectedIndex = 1;
			Check(feed && !GClass13.smethod_10(cb), "a Binance FIX session cannot be picked as a trading session");
		}
	}

	private static void ScanChecks(BinanceFixConnector c, MockBinance mock, ConcurrentQueue<Quote> quotes)
	{
		Type iface = typeof(BinanceFixConnector).Assembly.GetType("IScanSource");
		Type catalogType = typeof(BinanceFixConnector).Assembly.GetType("CatalogSymbol");
		object[] args = new object[2] { 3000, null };
		System.Collections.IList list = (System.Collections.IList)iface.GetMethod("ScanCatalog").Invoke(c, args);
		Check(list != null && list.Count == 5, "catalog = Binance's instrument list (" + (list?.Count ?? 0) + ") " + args[1]);
		object xrp = list?.Cast<object>().FirstOrDefault(o => (string)catalogType.GetField("Name").GetValue(o) == "XRPUSDT");
		Check(xrp != null && (int)catalogType.GetField("Digits").GetValue(xrp) == 4, "catalog digits");
		ConcurrentQueue<string> scanQuotes = new ConcurrentQueue<string>();
		GDelegate2 handler = delegate(object o, GClass47 g)
		{
			scanQuotes.Enqueue(g.Name + " " + g.double_4.ToString(CultureInfo.InvariantCulture));
		};
		iface.GetEvent("OnScanQuote").AddEventHandler(c, handler);
		object[] subArgs = new object[2] { xrp, null };
		GClass47 g2 = (GClass47)iface.GetMethod("ScanSubscribe").Invoke(c, subArgs);
		Check(g2 != null && WaitFor(() => mock.Subscribed("XRPUSDT"), 3000), "scan symbol subscribed " + subArgs[1]);
		Check(WaitFor(() => scanQuotes.Any(q => q.StartsWith("XRPUSDT 0.5", StringComparison.Ordinal)), 3000), "scan quote on OnScanQuote");
		Check(!quotes.Any(q => q.Name == "XRPUSDT") && c.GetSymbolByName("XRPUSDT") == null, "not raised on OnNewQuote, not in the session");
		object btc = list.Cast<object>().First(o => (string)catalogType.GetField("Name").GetValue(o) == "BTCUSDT");
		object[] dupArgs = new object[2] { btc, null };
		Check(iface.GetMethod("ScanSubscribe").Invoke(c, dupArgs) == null && ((string)dupArgs[1]).Contains("already"), "session symbol not a scan symbol: " + dupArgs[1]);
		iface.GetMethod("ScanUnsubscribe").Invoke(c, new object[1] { g2 });
		Check(WaitFor(() => !mock.Subscribed("XRPUSDT") && mock.Unsubscribed("XRPUSDT"), 3000), "scan symbol unsubscribed");
		iface.GetEvent("OnScanQuote").RemoveEventHandler(c, handler);
	}

	private static void RegistryChecks()
	{
		string appKey = "Software\\DAAS_test_binancefix_" + Guid.NewGuid().ToString("N");
		try
		{
			BinanceFixConnector c = new BinanceFixConnector
			{
				Server = BinanceFixConnector.TestnetServer,
				Port = 9000,
				UseTls = true,
				ApiKey = DocApiKey,
				PrivateKey = "MC4CAQAwBQYDK2VwBCIEIIJEYWtGBrhACmb9Dvy+qa8WEf0lQOl1s4CLIAB9m89u",
				HeartbeatSec = 15,
				SymbolsFilePath = "sym files\\Binance.sym"
			};
			c.SymbolsList.Add(new GClass47(1, "BTCUSDT", 0.0, 2));
			c.SaveToRegistry(appKey);
			string raw;
			using (RegistryKey k = Registry.CurrentUser.OpenSubKey(appKey))
			{
				raw = k?.GetValue("BNPrivateKey")?.ToString() ?? string.Empty;
			}
			Check(raw.StartsWith("dpapi:", StringComparison.Ordinal) && !raw.Contains("MC4CAQ"), "private key stored encrypted");
			BinanceFixConnector d = new BinanceFixConnector();
			d.LoadFromRegistry(appKey);
			Check(d.Server == c.Server && d.Port == 9000 && d.UseTls && d.ApiKey == DocApiKey && d.PrivateKey == c.PrivateKey && d.HeartbeatSec == 15 && d.SymbolsFilePath == c.SymbolsFilePath, "settings round trip");
			Check(d.SymbolsList.Count == 1 && d.SymbolsList[0].Name == "BTCUSDT" && d.SymbolsList[0].NumDigits == 2, "symbols round trip");
		}
		finally
		{
			try
			{
				Registry.CurrentUser.DeleteSubKeyTree(appKey, false);
			}
			catch
			{
			}
		}
	}
}

// A plain-TCP fake of Binance's FIX market data server: logon (signature verified), book ticker subscriptions with a
// snapshot, Reject for unknown symbols, InstrumentList, heartbeats, Logout; the test pushes refreshes, News,
// TestRequests and drops connections. Every client message is checked (BodyLength, CheckSum, MsgSeqNum + 1, header).
internal sealed class MockBinance : IDisposable
{
	internal sealed class Conn
	{
		public TcpClient Tcp;

		public NetworkStream Stream;

		public string Sender = string.Empty;

		public int InSeq;

		public int OutSeq;

		public volatile bool LoggedOn;

		public volatile bool Closed;

		public bool LogonOk;

		public string LogonNote = string.Empty;

		public readonly object Lock = new object();

		// MDReqID -> symbol of the active subscriptions.
		public readonly Dictionary<string, string> Subs = new Dictionary<string, string>();

		public readonly List<string> ReceivedTypes = new List<string>();

		public readonly List<string> TestReqIdsAnswered = new List<string>();

		// Heartbeats without a TestReqID (sent because the client was idle, not as an answer).
		public volatile int PlainHeartbeats;

		public bool Got(string msgType)
		{
			lock (Lock)
			{
				return ReceivedTypes.Contains(msgType);
			}
		}

		public List<string> SubscribedSymbols()
		{
			lock (Lock)
			{
				return Subs.Values.ToList();
			}
		}
	}

	private readonly TcpListener listener;

	private readonly byte[] seed;

	private readonly string apiKey;

	private readonly List<Conn> conns = new List<Conn>();

	private readonly ConcurrentDictionary<string, int> subscribeCounts = new ConcurrentDictionary<string, int>();

	private readonly ConcurrentDictionary<string, int> unsubscribeCounts = new ConcurrentDictionary<string, int>();

	private volatile bool stopped;

	public readonly List<string> Errors = new List<string>();

	public volatile bool AnswerTestRequests = true;

	public volatile int LogonDelayMs;

	public long ClockOffsetMs;

	public int Port;

	private static readonly Dictionary<string, double[]> Known = new Dictionary<string, double[]>
	{
		{ "BTCUSDT", new double[2] { 67000.01, 67000.02 } },
		{ "ETHUSDT", new double[2] { 3500.5, 3500.6 } },
		{ "SOLUSDT", new double[2] { 150.1, 150.2 } },
		{ "XRPUSDT", new double[2] { 0.5123, 0.5124 } }
	};

	public MockBinance(byte[] seed, string apiKey)
	{
		this.seed = seed;
		this.apiKey = apiKey;
		listener = new TcpListener(IPAddress.Loopback, 0);
		listener.Start();
		Port = ((IPEndPoint)listener.LocalEndpoint).Port;
		new Thread(AcceptLoop)
		{
			IsBackground = true
		}.Start();
	}

	public void Dispose()
	{
		stopped = true;
		try
		{
			listener.Stop();
		}
		catch
		{
		}
		DropAll();
	}

	public List<Conn> All()
	{
		lock (conns)
		{
			return conns.ToList();
		}
	}

	public List<Conn> LoggedOn()
	{
		return All().Where(c => c.LoggedOn && !c.Closed).ToList();
	}

	public bool Subscribed(string symbol)
	{
		return LoggedOn().Any(c => c.SubscribedSymbols().Contains(symbol));
	}

	public bool Unsubscribed(string symbol)
	{
		return unsubscribeCounts.TryGetValue(symbol, out int n) && n > 0;
	}

	public int SubscribeCount(string symbol)
	{
		return subscribeCounts.TryGetValue(symbol, out int n) ? n : 0;
	}

	public int HeartbeatsWith(string id)
	{
		return All().Sum(c =>
		{
			lock (c.Lock)
			{
				return c.TestReqIdsAnswered.Count(x => x == id);
			}
		});
	}

	private void Error(string e)
	{
		lock (Errors)
		{
			Errors.Add(e);
		}
	}

	private void AcceptLoop()
	{
		while (!stopped)
		{
			TcpClient t;
			try
			{
				t = listener.AcceptTcpClient();
			}
			catch
			{
				return;
			}
			Conn c = new Conn
			{
				Tcp = t,
				Stream = t.GetStream()
			};
			lock (conns)
			{
				conns.Add(c);
			}
			new Thread(() => ReadLoop(c))
			{
				IsBackground = true
			}.Start();
		}
	}

	private DateTime Now => DateTime.UtcNow.AddMilliseconds(Interlocked.Read(ref ClockOffsetMs));

	// Binance style: 35, 49, 56, 34, 52 (microseconds) and a zero-padded BodyLength.
	private void Send(Conn c, string type, string body)
	{
		lock (c.Lock)
		{
			if (c.Closed)
			{
				return;
			}
			c.OutSeq++;
			string inner = "35=" + type + "\u000149=SPOT\u000156=" + c.Sender + "\u000134=" + c.OutSeq + "\u000152=" + Now.ToString("yyyyMMdd-HH:mm:ss.ffffff", CultureInfo.InvariantCulture) + "\u0001" + body;
			byte[] innerBytes = Encoding.UTF8.GetBytes(inner);
			string head = "8=FIX.4.4\u00019=" + innerBytes.Length.ToString("0000000", CultureInfo.InvariantCulture) + "\u0001";
			byte[] headBytes = Encoding.ASCII.GetBytes(head);
			int sum = headBytes.Sum(b => (int)b) + innerBytes.Sum(b => (int)b);
			byte[] tail = Encoding.ASCII.GetBytes("10=" + (sum % 256).ToString("000", CultureInfo.InvariantCulture) + "\u0001");
			try
			{
				c.Stream.Write(headBytes, 0, headBytes.Length);
				c.Stream.Write(innerBytes, 0, innerBytes.Length);
				c.Stream.Write(tail, 0, tail.Length);
			}
			catch
			{
				c.Closed = true;
			}
		}
	}

	private void Close(Conn c)
	{
		c.Closed = true;
		try
		{
			c.Tcp.Close();
		}
		catch
		{
		}
	}

	public void DropAll()
	{
		foreach (Conn c in All())
		{
			Close(c);
		}
	}

	private static string ReadField(Stream s)
	{
		StringBuilder sb = new StringBuilder();
		while (true)
		{
			int b = s.ReadByte();
			if (b < 0)
			{
				throw new EndOfStreamException();
			}
			if (b == 1)
			{
				return sb.ToString();
			}
			sb.Append((char)b);
		}
	}

	private void ReadLoop(Conn c)
	{
		try
		{
			while (!c.Closed)
			{
				string begin = ReadField(c.Stream);
				string len = ReadField(c.Stream);
				if (begin != "8=FIX.4.4" || !len.StartsWith("9=", StringComparison.Ordinal))
				{
					Error("bad header " + begin + " " + len);
					Close(c);
					return;
				}
				int n = int.Parse(len.Substring(2), CultureInfo.InvariantCulture);
				byte[] body = new byte[n + 7];
				int off = 0;
				while (off < body.Length)
				{
					int r = c.Stream.Read(body, off, body.Length - off);
					if (r <= 0)
					{
						throw new EndOfStreamException();
					}
					off += r;
				}
				int sum = Encoding.ASCII.GetBytes(begin + "\u0001" + len + "\u0001").Sum(b => (int)b);
				for (int i = 0; i < n; i++)
				{
					sum += body[i];
				}
				string trailer = Encoding.ASCII.GetString(body, n, 7);
				if (trailer != "10=" + (sum % 256).ToString("000", CultureInfo.InvariantCulture) + "\u0001")
				{
					Error("bad checksum/trailer " + trailer.Replace('\u0001', '|'));
				}
				List<KeyValuePair<string, string>> f = Encoding.UTF8.GetString(body, 0, n).Split(new char[1] { '\u0001' }, StringSplitOptions.RemoveEmptyEntries).Select(x =>
				{
					int eq = x.IndexOf('=');
					return new KeyValuePair<string, string>(x.Substring(0, eq), x.Substring(eq + 1));
				}).ToList();
				Handle(c, f);
			}
		}
		catch
		{
		}
		c.Closed = true;
	}

	private static string Get(List<KeyValuePair<string, string>> f, string tag)
	{
		return f.FirstOrDefault(kv => kv.Key == tag).Value;
	}

	private void Handle(Conn c, List<KeyValuePair<string, string>> f)
	{
		string type = Get(f, "35");
		lock (c.Lock)
		{
			c.ReceivedTypes.Add(type);
		}
		if (f.Count < 5 || f[0].Key != "35" || f[1].Key != "34" || f[2].Key != "49" || f[3].Key != "52" || f[4].Key != "56" || f[4].Value != "SPOT")
		{
			Error("header fields: " + string.Join("|", f.Take(5).Select(kv => kv.Key + "=" + kv.Value)));
		}
		int seq = int.Parse(Get(f, "34") ?? "0", CultureInfo.InvariantCulture);
		if (seq != c.InSeq + 1)
		{
			Error("MsgSeqNum " + seq + " after " + c.InSeq + " (" + type + ")");
		}
		c.InSeq = seq;
		if (type != "A" && Get(f, "49") != c.Sender)
		{
			Error("SenderCompID changed");
		}
		switch (type)
		{
		case "A":
			Logon(c, f, seq);
			break;
		case "0":
		{
			string id = Get(f, "112");
			if (id != null)
			{
				lock (c.Lock)
				{
					c.TestReqIdsAnswered.Add(id);
				}
			}
			else
			{
				c.PlainHeartbeats++;
			}
			break;
		}
		case "1":
			if (AnswerTestRequests)
			{
				Send(c, "0", "112=" + Get(f, "112") + "\u0001");
			}
			break;
		case "5":
			Send(c, "5", "58=Logout acknowledgment.\u0001");
			Close(c);
			break;
		case "V":
			MarketDataRequest(c, f, seq);
			break;
		case "x":
		{
			StringBuilder sb = new StringBuilder("320=" + Get(f, "320") + "\u0001146=5\u0001");
			foreach (string[] i in new string[5][]
			{
				new string[3] { "BTCUSDT", "USDT", "0.01000000" },
				new string[3] { "ETHUSDT", "USDT", "0.01000000" },
				new string[3] { "SOLUSDT", "USDT", "0.01000000" },
				new string[3] { "XRPUSDT", "USDT", "0.00010000" },
				new string[3] { "ETHBTC", "BTC", "0.00001000" }
			})
			{
				sb.Append("55=" + i[0] + "\u000115=" + i[1] + "\u0001562=0.00001000\u00011140=9000.00000000\u000125039=0.00001000\u0001969=" + i[2] + "\u0001");
			}
			Send(c, "y", sb.ToString());
			break;
		}
		}
	}

	private void Logon(Conn c, List<KeyValuePair<string, string>> f, int seq)
	{
		c.Sender = Get(f, "49") ?? string.Empty;
		string time = Get(f, "52") ?? string.Empty;
		string sig = Convert.ToBase64String(Ed25519.Sign(seed, Encoding.ASCII.GetBytes(string.Join("\u0001", "A", c.Sender, "SPOT", seq.ToString(CultureInfo.InvariantCulture), time))));
		List<string> problems = new List<string>();
		if (seq != 1)
		{
			problems.Add("MsgSeqNum " + seq);
		}
		if (Get(f, "96") != sig)
		{
			problems.Add("signature");
		}
		if (Get(f, "95") != (Get(f, "96") ?? string.Empty).Length.ToString(CultureInfo.InvariantCulture))
		{
			problems.Add("RawDataLength");
		}
		if (Get(f, "98") != "0" || Get(f, "141") != "Y" || (Get(f, "25035") != "1" && Get(f, "25035") != "2"))
		{
			problems.Add("98/141/25035");
		}
		if (!int.TryParse(Get(f, "108"), out int hb) || hb < 5 || hb > 60)
		{
			problems.Add("HeartBtInt");
		}
		List<string> order = f.Select(kv => kv.Key).ToList();
		if (order.IndexOf("95") + 1 != order.IndexOf("96"))
		{
			problems.Add("RawData must follow RawDataLength");
		}
		DateTime sent = DateTime.ParseExact(time, new string[2] { "yyyyMMdd-HH:mm:ss.fff", "yyyyMMdd-HH:mm:ss.ffffff" }, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
		double ageMs = (Now - sent).TotalMilliseconds;
		if (Get(f, "553") != apiKey)
		{
			Send(c, "3", "45=1\u0001372=A\u0001373=8\u000125016=-2015\u000158=Invalid API-key, IP, or permissions for action.\u0001");
			Send(c, "5", "58=Invalid API-key, IP, or permissions for action.\u0001");
			Close(c);
			return;
		}
		if (ageMs > 5000.0 || ageMs < -1000.0)
		{
			Send(c, "3", "45=1\u0001372=A\u0001373=8\u000125016=-1021\u000158=Timestamp for this request is outside of the recvWindow.\u0001");
			Send(c, "5", "58=Timestamp for this request is outside of the recvWindow.\u0001");
			Close(c);
			return;
		}
		if (problems.Count > 0)
		{
			c.LogonNote = string.Join(", ", problems);
			Error("logon: " + c.LogonNote);
			Send(c, "3", "45=1\u0001372=A\u0001373=8\u000125016=-1022\u000158=Signature for this request is not valid.\u0001");
			Send(c, "5", "58=Signature for this request is not valid.\u0001");
			Close(c);
			return;
		}
		c.LogonOk = true;
		c.LogonNote = "ok";
		if (LogonDelayMs > 0)
		{
			Thread.Sleep(LogonDelayMs);
		}
		Send(c, "A", "98=0\u0001108=" + hb + "\u000125037=4392a152-3481-4499-921a-6d42c50702e2\u0001");
		c.LoggedOn = true;
	}

	private readonly ConcurrentDictionary<string, long> updateIds = new ConcurrentDictionary<string, long>();

	private void MarketDataRequest(Conn c, List<KeyValuePair<string, string>> f, int seq)
	{
		string req = Get(f, "262");
		if (Get(f, "263") == "2")
		{
			string sym;
			lock (c.Lock)
			{
				c.Subs.TryGetValue(req, out sym);
				c.Subs.Remove(req);
			}
			if (sym == null)
			{
				Error("unsubscribe of unknown MDReqID " + req);
			}
			else
			{
				unsubscribeCounts.AddOrUpdate(sym, 1, (k, v) => v + 1);
			}
			return;
		}
		string symbol = Get(f, "55");
		subscribeCounts.AddOrUpdate(symbol, 1, (k, v) => v + 1);
		if (Get(f, "264") != "1" || Get(f, "146") != "1" || f.Count(kv => kv.Key == "269") != 2)
		{
			Error("book ticker request fields");
		}
		lock (c.Lock)
		{
			if (c.Subs.ContainsKey(req) || c.Subs.ContainsValue(symbol))
			{
				Error("duplicate subscription " + symbol + " " + req);
			}
		}
		if (!Known.TryGetValue(symbol, out double[] px))
		{
			Send(c, "3", "45=" + seq + "\u0001372=V\u0001373=5\u000125016=-1121\u000158=Invalid symbol.\u0001");
			return;
		}
		lock (c.Lock)
		{
			c.Subs[req] = symbol;
		}
		long upd = updateIds.GetOrAdd(symbol, 50L);
		Send(c, "W", "262=" + req + "\u000155=" + symbol + "\u000125044=" + upd + "\u0001268=2\u0001269=0\u0001270=" + px[0].ToString(CultureInfo.InvariantCulture) + "\u0001271=1.00000\u0001269=1\u0001270=" + px[1].ToString(CultureInfo.InvariantCulture) + "\u0001271=2.00000\u0001");
	}

	// One entry of a MarketDataIncrementalRefresh: action 0 NEW / 1 CHANGE / 2 DELETE, side 0 bid / 1 offer.
	public string Entry(int action, int side, double price, long updateId, double size = 1.0)
	{
		return "279=" + action + "\u0001270=" + price.ToString("0.00000000", CultureInfo.InvariantCulture) + "\u0001271=" + size.ToString("0.00000", CultureInfo.InvariantCulture) + "\u0001269=" + side + "\u0001{SYM}25044=" + updateId + "\u0001";
	}

	// Sends the entries to every connection subscribed to the symbol; Symbol(55) in the first entry only when withSymbol.
	public void SendX(string symbol, bool withSymbol, string entries)
	{
		int count = Regex.Matches(entries, "279=").Count;
		int first = entries.IndexOf("{SYM}", StringComparison.Ordinal);
		string e = (withSymbol ? (entries.Substring(0, first) + "55=" + symbol + "\u0001" + entries.Substring(first + 5)) : entries.Remove(first, 5)).Replace("{SYM}", string.Empty);
		foreach (Conn c in LoggedOn())
		{
			string req;
			lock (c.Lock)
			{
				req = c.Subs.FirstOrDefault(kv => kv.Value == symbol).Key;
			}
			if (req != null)
			{
				Send(c, "X", "262=" + req + "\u0001268=" + count + "\u0001" + e);
			}
		}
	}

	public void SendTestRequest(string id)
	{
		foreach (Conn c in LoggedOn())
		{
			Send(c, "1", "112=" + id + "\u0001");
		}
	}

	public void SendNews(string headline)
	{
		foreach (Conn c in LoggedOn())
		{
			Send(c, "B", "148=" + headline + "\u0001");
		}
	}
}
