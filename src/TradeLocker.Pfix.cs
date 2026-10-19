using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;

// PFIX: the binary protocol of TradeLocker's order/position/account push channel
// (wss://<cluster>-ep.tradelocker.com and <cluster>-omsN.tradelocker.com, "/websocket").
// Big-endian. A message is [int32 length][fields]; a field is [int16 id][value], the value's
// encoding fixed by the field id (table pfix_fields.txt, from the web terminal). Field 0 = MSG_TYPE.
internal static class Pfix
{
	public const short MsgType = 0;
	public const short Password = 4;
	public const short Amount = 7;
	public const short Balance = 9;
	public const short Date = 12;
	public const short Price = 13;
	public const short OrderId = 18;
	public const short RequestId = 19;
	public const short Name = 22;
	public const short OperationType = 76;
	public const short AccountId = 89;
	public const short ClientOrderId = 91;
	public const short SequenceId = 92;
	public const short ConnectionMode = 97;
	public const short Text = 115;
	public const short PositionId = 126;
	public const short FilledAmount = 129;
	public const short AverageFilledPrice = 130;
	public const short OrderStatus = 135;
	public const short OpenPrice = 136;
	public const short Swap = 138;
	public const short Commission = 142;
	public const short TradeId = 145;
	public const short Pnl = 146;
	public const short IsOpen = 152;
	public const short Value = 230;
	public const short UsedMargin = 318;
	public const short AddressProtocol = 352;
	public const short AvailableMargin = 358;
	public const short TradableInstrumentId = 655;
	public const short AccessToken = 681;
	public const short ProjectedBalance = 895;
	public const short StrategyId = 912;

	public const short CodeAccountStatus = 14;
	public const short CodeOpenPosition = 17;
	public const short CodeClosePosition = 18;
	public const short CodeOpenOrder = 27;
	public const short CodeLogon = 42;
	public const short CodeTrade = 50;
	public const short CodeLogout = 56;
	public const short CodePing = 57;
	public const short CodeProperty = 68;
	public const short CodeHello = 75;
	public const short CodeInitData = 428;
	public const short CodeCompressed = 432;

	public const int StatusFilled = 31;
	public const int StatusPartFilled = 30;
	public const int StatusCanceled = 40;
	public const int StatusRefused = 41;
	public const int StatusUnplaced = 70;
	public const int StatusRemoved = 80;

	private static readonly Dictionary<short, string> types = LoadTypes();

	private static Dictionary<short, string> LoadTypes()
	{
		Dictionary<short, string> d = new Dictionary<short, string>();
		try
		{
			using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("pfix_fields.txt"))
			using (StreamReader r = new StreamReader(s, Encoding.UTF8))
			{
				string line;
				while ((line = r.ReadLine()) != null)
				{
					string[] p = line.Split(' ');
					if (p.Length >= 2 && short.TryParse(p[0], out short id))
					{
						d[id] = p[1];
					}
				}
			}
		}
		catch
		{
		}
		return d;
	}

	public static bool Ready => types.Count > 0;

	// ------------------------------------------------------------------ decoded message

	public sealed class Msg
	{
		public short Type = -1;

		public readonly Dictionary<short, object> F = new Dictionary<short, object>();

		// Nested groups: (group id, fields).
		public readonly List<KeyValuePair<int, Msg>> Groups = new List<KeyValuePair<int, Msg>>();

		// Inner messages of a compressed block.
		public List<Msg> Inner;

		public bool Has(short id) => F.ContainsKey(id);

		public long L(short id)
		{
			if (!F.TryGetValue(id, out object v) || v == null)
			{
				return 0L;
			}
			return Convert.ToInt64(v);
		}

		public double D(short id)
		{
			if (!F.TryGetValue(id, out object v) || v == null)
			{
				return 0.0;
			}
			return Convert.ToDouble(v);
		}

		public string S(short id)
		{
			return F.TryGetValue(id, out object v) && v != null ? Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture) : string.Empty;
		}

		public bool B(short id)
		{
			return F.TryGetValue(id, out object v) && v is bool b && b;
		}

		// Fields of this message and of all nested groups, depth-first (first value wins).
		public IEnumerable<Msg> Self()
		{
			yield return this;
			foreach (KeyValuePair<int, Msg> g in Groups)
			{
				foreach (Msg m in g.Value.Self())
				{
					yield return m;
				}
			}
		}

		public double DeepD(short id)
		{
			foreach (Msg m in Self())
			{
				if (m.Has(id))
				{
					return m.D(id);
				}
			}
			return 0.0;
		}

		public bool DeepHas(short id)
		{
			foreach (Msg m in Self())
			{
				if (m.Has(id))
				{
					return true;
				}
			}
			return false;
		}
	}

	// ------------------------------------------------------------------ decoding

	private sealed class Reader
	{
		private readonly byte[] b;

		private int o;

		private readonly int end;

		public Reader(byte[] buf, int start, int count)
		{
			b = buf;
			o = start;
			end = start + count;
		}

		public bool Eof => o >= end;

		public int Pos => o;

		private void Need(int n)
		{
			if (o + n > end)
			{
				throw new EndOfStreamException("PFIX field runs past its message");
			}
		}

		public byte I8()
		{
			Need(1);
			return b[o++];
		}

		public short I16()
		{
			Need(2);
			short v = (short)((b[o] << 8) | b[o + 1]);
			o += 2;
			return v;
		}

		public int I32()
		{
			Need(4);
			int v = (b[o] << 24) | (b[o + 1] << 16) | (b[o + 2] << 8) | b[o + 3];
			o += 4;
			return v;
		}

		public long I64()
		{
			long hi = (uint)I32();
			long lo = (uint)I32();
			return (hi << 32) | lo;
		}

		public double F64()
		{
			return BitConverter.Int64BitsToDouble(I64());
		}

		public float F32()
		{
			return BitConverter.ToSingle(BitConverter.GetBytes(I32()), 0);
		}

		public string Str()
		{
			int n = (ushort)I16();
			Need(n);
			string s = Encoding.UTF8.GetString(b, o, n);
			o += n;
			return s;
		}

		public byte[] Take(int n)
		{
			Need(n);
			byte[] r = new byte[n];
			Buffer.BlockCopy(b, o, r, 0, n);
			o += n;
			return r;
		}

		public void Skip(int n)
		{
			Need(n);
			o += n;
		}
	}

	// All messages in one websocket payload.
	public static List<Msg> Decode(byte[] data, int count)
	{
		List<Msg> list = new List<Msg>();
		int o = 0;
		while (o + 4 <= count)
		{
			int len = (data[o] << 24) | (data[o + 1] << 16) | (data[o + 2] << 8) | data[o + 3];
			o += 4;
			if (len < 0 || o + len > count)
			{
				break;
			}
			try
			{
				list.Add(ReadFields(new Reader(data, o, len)));
			}
			catch (Exception)
			{
				// One malformed message never takes the others (or the connection) down with it.
			}
			o += len;
		}
		return list;
	}

	private static Msg ReadFields(Reader r)
	{
		Msg m = new Msg();
		while (!r.Eof)
		{
			short id = r.I16();
			if (!types.TryGetValue(id, out string t))
			{
				// Unknown field: its length is unknown too, so the rest of this message is lost.
				break;
			}
			object v;
			switch (t)
			{
			case "Short":
				v = r.I16();
				break;
			case "Int":
			case "DerivativeContractDate":
				v = r.I32();
				break;
			case "Long":
			case "Date":
				v = r.I64();
				break;
			case "Double":
				v = r.F64();
				break;
			case "Float":
				v = (double)r.F32();
				break;
			case "Byte":
				v = (int)r.I8();
				break;
			case "Boolean":
				v = r.I8() == 1;
				break;
			case "String":
				v = r.Str();
				break;
			case "IntArray":
			{
				int n = r.I32();
				r.Skip(4 * Math.Max(0, n));
				v = null;
				break;
			}
			case "GetLongArr":
			{
				int n = r.I32();
				r.Skip(8 * Math.Max(0, n));
				v = null;
				break;
			}
			case "GetStringArr":
			{
				int n = r.I32();
				for (int i = 0; i < n; i++)
				{
					r.Str();
				}
				v = null;
				break;
			}
			case "RawBytes":
				r.Skip(r.I32());
				v = null;
				break;
			case "PublicKey":
			case "Signature":
				r.Skip((ushort)r.I16());
				v = null;
				break;
			case "CompressedRawBytes":
			{
				int n = r.I32();
				byte flag = r.I8();
				byte[] raw = r.Take(n);
				byte[] plain = flag == 0 ? Inflate(raw) : raw;
				m.Inner = Decode(plain, plain.Length);
				v = null;
				break;
			}
			case "Group":
			case "LongGroup":
			{
				int gid = r.I32();
				int len = t == "Group" ? (ushort)r.I16() : r.I32();
				byte[] body = r.Take(len);
				m.Groups.Add(new KeyValuePair<int, Msg>(gid, ReadFields(new Reader(body, 0, body.Length))));
				v = null;
				break;
			}
			default:
				// PFSMessage and other nested kinds are never used by this connector.
				return m;
			}
			if (id == MsgType && v is short st)
			{
				m.Type = st;
			}
			else if (v != null && !m.F.ContainsKey(id))
			{
				m.F[id] = v;
			}
		}
		return m;
	}

	// zlib (RFC 1950): 2 header bytes, deflate data, 4-byte Adler-32.
	private static byte[] Inflate(byte[] z)
	{
		using (MemoryStream src = new MemoryStream(z, 2, z.Length - 2))
		using (DeflateStream ds = new DeflateStream(src, CompressionMode.Decompress))
		using (MemoryStream dst = new MemoryStream())
		{
			ds.CopyTo(dst);
			return dst.ToArray();
		}
	}

	// ------------------------------------------------------------------ encoding

	public sealed class Writer
	{
		private readonly MemoryStream body = new MemoryStream();

		private void Raw(params byte[] b)
		{
			body.Write(b, 0, b.Length);
		}

		private void Id(short id)
		{
			Raw((byte)(id >> 8), (byte)id);
		}

		public Writer Short(short id, short v)
		{
			Id(id);
			Raw((byte)(v >> 8), (byte)v);
			return this;
		}

		public Writer Int(short id, int v)
		{
			Id(id);
			Raw((byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v);
			return this;
		}

		public Writer Long(short id, long v)
		{
			Id(id);
			Raw((byte)(v >> 56), (byte)(v >> 48), (byte)(v >> 40), (byte)(v >> 32), (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v);
			return this;
		}

		public Writer Byte(short id, byte v)
		{
			Id(id);
			Raw(v);
			return this;
		}

		public Writer Str(short id, string s)
		{
			byte[] b = Encoding.UTF8.GetBytes(s ?? string.Empty);
			Id(id);
			Raw((byte)(b.Length >> 8), (byte)b.Length);
			Raw(b);
			return this;
		}

		public byte[] Frame()
		{
			byte[] b = body.ToArray();
			byte[] f = new byte[b.Length + 4];
			f[0] = (byte)(b.Length >> 24);
			f[1] = (byte)(b.Length >> 16);
			f[2] = (byte)(b.Length >> 8);
			f[3] = (byte)b.Length;
			Buffer.BlockCopy(b, 0, f, 4, b.Length);
			return f;
		}
	}

	private static readonly byte[] BrandXor = new byte[16] { 73, 50, 118, 97, 110, 32, 17, 77, 101, 100, 118, 101, 100, 101, 96, 118 };

	// LOGON's BRANDING_KEY: "tradelocker" xor the HELLO challenge xor a fixed key, base64.
	public static string BrandingKey(string challenge)
	{
		byte[] key = Encoding.ASCII.GetBytes("tradelocker");
		byte[] ch = Encoding.ASCII.GetBytes(challenge ?? string.Empty);
		byte[] o = new byte[key.Length];
		for (int i = 0; i < key.Length; i++)
		{
			byte c = ch.Length > 0 ? ch[i % ch.Length] : (byte)0;
			o[i] = (byte)(key[i] ^ c ^ BrandXor[i % BrandXor.Length]);
		}
		return Convert.ToBase64String(o);
	}
}
