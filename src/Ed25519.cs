using System;
using System.Numerics;
using System.Security.Cryptography;

// Ed25519 signatures (RFC 8032, section 5.1) for the Binance FIX logon. .NET Framework 4.8 has no Ed25519 and DAAS ships
// as a single DAAS.exe (no extra crypto DLL), so this is the RFC's reference algorithm on BigInteger: a few milliseconds
// per signature, done once per connection. Not constant time; it only signs a logon on this PC.
// Checked against the RFC 8032 test vectors and the sample in Binance's FIX API documentation (tests/binance-fix).
internal static class Ed25519
{
	private static readonly BigInteger P = BigInteger.Pow(2, 255) - 19;

	private static readonly BigInteger L = BigInteger.Pow(2, 252) + BigInteger.Parse("27742317777372353535851937790883648493");

	private static readonly BigInteger D = Mod(-121665 * Inv(121666));

	private static readonly BigInteger SqrtM1 = BigInteger.ModPow(2, (P - 1) / 4, P);

	private static readonly BigInteger[] G = BasePoint();

	private static BigInteger Mod(BigInteger x)
	{
		BigInteger r = x % P;
		return (r.Sign < 0) ? (r + P) : r;
	}

	private static BigInteger Inv(BigInteger x)
	{
		return BigInteger.ModPow(x, P - 2, P);
	}

	private static BigInteger[] BasePoint()
	{
		BigInteger y = Mod(4 * Inv(5));
		BigInteger x = RecoverX(y, 0);
		return new BigInteger[4] { x, y, BigInteger.One, Mod(x * y) };
	}

	private static BigInteger RecoverX(BigInteger y, int sign)
	{
		BigInteger x2 = Mod((y * y - 1) * Inv(D * y * y + 1));
		if (x2.IsZero)
		{
			return BigInteger.Zero;
		}
		BigInteger x = BigInteger.ModPow(x2, (P + 3) / 8, P);
		if (!Mod(x * x - x2).IsZero)
		{
			x = Mod(x * SqrtM1);
		}
		if (!x.IsEven != (sign == 1))
		{
			x = P - x;
		}
		return x;
	}

	// Extended coordinates (X, Y, Z, T).
	private static BigInteger[] Add(BigInteger[] p, BigInteger[] q)
	{
		BigInteger a = Mod((p[1] - p[0]) * (q[1] - q[0]));
		BigInteger b = Mod((p[1] + p[0]) * (q[1] + q[0]));
		BigInteger c = Mod(2 * p[3] * q[3] * D);
		BigInteger d = Mod(2 * p[2] * q[2]);
		BigInteger e = b - a;
		BigInteger f = d - c;
		BigInteger g = d + c;
		BigInteger h = b + a;
		return new BigInteger[4] { Mod(e * f), Mod(g * h), Mod(f * g), Mod(e * h) };
	}

	private static BigInteger[] Mul(BigInteger s, BigInteger[] p)
	{
		BigInteger[] q = new BigInteger[4] { BigInteger.Zero, BigInteger.One, BigInteger.One, BigInteger.Zero };
		while (s.Sign > 0)
		{
			if (!s.IsEven)
			{
				q = Add(q, p);
			}
			p = Add(p, p);
			s >>= 1;
		}
		return q;
	}

	private static byte[] Compress(BigInteger[] p)
	{
		BigInteger zi = Inv(p[2]);
		BigInteger x = Mod(p[0] * zi);
		BigInteger y = Mod(p[1] * zi);
		byte[] b = ToBytes32(y);
		if (!x.IsEven)
		{
			b[31] |= 0x80;
		}
		return b;
	}

	private static BigInteger FromLittleEndian(byte[] b, int offset, int count)
	{
		byte[] t = new byte[count + 1];
		Buffer.BlockCopy(b, offset, t, 0, count);
		return new BigInteger(t);
	}

	private static byte[] ToBytes32(BigInteger v)
	{
		byte[] raw = v.ToByteArray();
		byte[] b = new byte[32];
		Buffer.BlockCopy(raw, 0, b, 0, Math.Min(raw.Length, 32));
		return b;
	}

	private static byte[] Sha512(params byte[][] parts)
	{
		using (SHA512 sha = SHA512.Create())
		{
			for (int i = 0; i < parts.Length - 1; i++)
			{
				sha.TransformBlock(parts[i], 0, parts[i].Length, null, 0);
			}
			byte[] last = parts[parts.Length - 1];
			sha.TransformFinalBlock(last, 0, last.Length);
			return sha.Hash;
		}
	}

	private static BigInteger Scalar(byte[] seed, out byte[] prefix)
	{
		if (seed == null || seed.Length != 32)
		{
			throw new ArgumentException("an Ed25519 private key is 32 bytes");
		}
		byte[] h = Sha512(seed);
		h[0] &= 0xF8;
		h[31] &= 0x7F;
		h[31] |= 0x40;
		prefix = new byte[32];
		Buffer.BlockCopy(h, 32, prefix, 0, 32);
		return FromLittleEndian(h, 0, 32);
	}

	// The 32-byte public key of a 32-byte private key (seed).
	public static byte[] PublicKey(byte[] seed)
	{
		return Compress(Mul(Scalar(seed, out byte[] _), G));
	}

	// The 64-byte signature of message.
	public static byte[] Sign(byte[] seed, byte[] message)
	{
		BigInteger a = Scalar(seed, out byte[] prefix);
		byte[] pub = Compress(Mul(a, G));
		BigInteger r = FromLittleEndian(Sha512(prefix, message), 0, 64) % L;
		byte[] rs = Compress(Mul(r, G));
		BigInteger k = FromLittleEndian(Sha512(rs, pub, message), 0, 64) % L;
		BigInteger s = (r + k * a) % L;
		byte[] sig = new byte[64];
		Buffer.BlockCopy(rs, 0, sig, 0, 32);
		Buffer.BlockCopy(ToBytes32(s), 0, sig, 32, 32);
		return sig;
	}

	// DER prefixes of an Ed25519 key: PKCS#8 private key (RFC 8410) followed by the 32-byte seed, SubjectPublicKeyInfo
	// followed by the 32-byte public key.
	private static readonly byte[] Pkcs8Prefix = new byte[16] { 0x30, 0x2E, 0x02, 0x01, 0x00, 0x30, 0x05, 0x06, 0x03, 0x2B, 0x65, 0x70, 0x04, 0x22, 0x04, 0x20 };

	private static readonly byte[] SpkiPrefix = new byte[12] { 0x30, 0x2A, 0x30, 0x05, 0x06, 0x03, 0x2B, 0x65, 0x70, 0x03, 0x21, 0x00 };

	// The 32-byte seed from what a user may paste: the PEM file Binance's key generator writes ("BEGIN PRIVATE KEY",
	// PKCS#8), only its base64 line, the 32 raw bytes in base64, or 64 hex digits. Null (with why) for anything else.
	public static byte[] ParsePrivateKey(string text, out string why)
	{
		why = null;
		string s = (text ?? string.Empty).Trim();
		if (s.Length == 0)
		{
			why = "no private key";
			return null;
		}
		if (s.IndexOf("ENCRYPTED", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			why = "the private key file is password-protected: export it without a password";
			return null;
		}
		if (s.IndexOf("PUBLIC KEY", StringComparison.OrdinalIgnoreCase) >= 0 && s.IndexOf("PRIVATE KEY", StringComparison.OrdinalIgnoreCase) < 0)
		{
			why = "this is the public key: DAAS needs the private key (the one you did not upload to Binance)";
			return null;
		}
		// Only the PEM headers: "rsa" in any case also occurs in the base64 of valid Ed25519 keys (about 1 in 800).
		if (s.IndexOf("BEGIN RSA", StringComparison.OrdinalIgnoreCase) >= 0 || s.IndexOf("BEGIN EC PRIVATE", StringComparison.OrdinalIgnoreCase) >= 0 || s.IndexOf("BEGIN OPENSSH", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			why = "Binance FIX accepts only Ed25519 keys, this is another key type";
			return null;
		}
		System.Text.StringBuilder body = new System.Text.StringBuilder();
		foreach (string line in s.Replace("\r", "\n").Split('\n'))
		{
			string t = line.Trim();
			if (t.Length > 0 && !t.StartsWith("-----", StringComparison.Ordinal))
			{
				body.Append(t);
			}
		}
		string b = body.ToString().Replace(" ", string.Empty);
		if (b.Length == 64 && IsHex(b))
		{
			byte[] seed = new byte[32];
			for (int i = 0; i < 32; i++)
			{
				seed[i] = Convert.ToByte(b.Substring(i * 2, 2), 16);
			}
			return seed;
		}
		byte[] der;
		try
		{
			der = Convert.FromBase64String(b);
		}
		catch (FormatException)
		{
			why = "not a key: expected the content of the private key .pem file (base64)";
			return null;
		}
		if (der.Length == 32)
		{
			return der;
		}
		if (der.Length == 48 && StartsWith(der, Pkcs8Prefix))
		{
			byte[] seed = new byte[32];
			Buffer.BlockCopy(der, 16, seed, 0, 32);
			return seed;
		}
		if (der.Length == 44 && StartsWith(der, SpkiPrefix))
		{
			why = "this is the public key: DAAS needs the private key (the one you did not upload to Binance)";
			return null;
		}
		why = "not an Ed25519 private key (" + der.Length + " bytes): Binance FIX accepts only Ed25519 keys";
		return null;
	}

	// The private key as the base64 line of a PKCS#8 PEM file (what DAAS stores).
	public static string ToPkcs8Base64(byte[] seed)
	{
		byte[] der = new byte[48];
		Buffer.BlockCopy(Pkcs8Prefix, 0, der, 0, 16);
		Buffer.BlockCopy(seed, 0, der, 16, 32);
		return Convert.ToBase64String(der);
	}

	// The public key as Binance shows it: the base64 line of the PEM file (BEGIN PUBLIC KEY).
	public static string PublicKeyPemBody(byte[] seed)
	{
		byte[] der = new byte[44];
		Buffer.BlockCopy(SpkiPrefix, 0, der, 0, 12);
		Buffer.BlockCopy(PublicKey(seed), 0, der, 12, 32);
		return Convert.ToBase64String(der);
	}

	private static bool IsHex(string s)
	{
		foreach (char c in s)
		{
			if (!Uri.IsHexDigit(c))
			{
				return false;
			}
		}
		return true;
	}

	private static bool StartsWith(byte[] b, byte[] prefix)
	{
		if (b.Length < prefix.Length)
		{
			return false;
		}
		for (int i = 0; i < prefix.Length; i++)
		{
			if (b[i] != prefix[i])
			{
				return false;
			}
		}
		return true;
	}
}
