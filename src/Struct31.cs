internal struct Struct31
{
	private int int_0;

	private readonly byte byte_0;

	public Struct31(int int_1, byte byte_1)
	{
		method_1(int_1);
		byte_0 = byte_1;
	}

	[Attribute3]
	public int method_0()
	{
		return int_0;
	}

	public void method_1(int int_1)
	{
		int_0 = int_1;
	}

	[Attribute3]
	public byte method_2()
	{
		return byte_0;
	}

	public override bool Equals(object obj)
	{
		if (obj is Struct31 struct31_)
		{
			return method_3(struct31_);
		}
		return false;
	}

	public bool method_3(Struct31 struct31_0)
	{
		return struct31_0.method_0() == method_0();
	}

	public static bool operator ==(Struct31 struct31_0, Struct31 struct31_1)
	{
		return struct31_0.method_3(struct31_1);
	}

	public static bool operator !=(Struct31 struct31_0, Struct31 struct31_1)
	{
		return !(struct31_0 == struct31_1);
	}

	public override int GetHashCode()
	{
		return method_0().GetHashCode();
	}

	public override string ToString()
	{
		return method_0().ToString();
	}
}
