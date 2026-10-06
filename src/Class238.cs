using System.Runtime.CompilerServices;
using System.Security.Cryptography;

internal sealed class Class238 : Interface6
{
	private Class507 class507_0;

	private readonly int int_0;

	private readonly int int_1;

	public Class238(bool bool_0, Class399 class399_0)
	{
		class507_0 = new Class507();
		class507_0.method_0(bool_0, class399_0);
		int_0 = class507_0.method_1();
		int_1 = class507_0.method_3();
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_0()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int imethod_1()
	{
		return int_1;
	}

	public int imethod_2(byte[] byte_0, int int_2, int int_3, byte[] byte_1, int int_4, RandomNumberGenerator randomNumberGenerator_0)
	{
		Class157 class157_ = class507_0.method_5(byte_0, int_2, int_3);
		Class157 class157_2 = class507_0.method_7(class157_);
		return class507_0.method_6(class157_2, byte_1, int_4);
	}
}
