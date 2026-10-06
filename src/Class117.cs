using System.Runtime.CompilerServices;

internal sealed class Class117 : Class112
{
	private byte byte_0;

	private Class491 class491_0;

	private string string_0;

	private Class491[] class491_1 = new Class491[0];

	private Class491[] class491_2 = new Class491[0];

	private Class491 class491_3;

	public byte method_0()
	{
		return byte_0;
	}

	public void method_1(byte byte_1)
	{
		byte_0 = byte_1;
	}

	public bool method_2()
	{
		return (method_0() & 1) != 0;
	}

	public bool method_3()
	{
		return (method_0() & 2) != 0;
	}

	public Class491 method_4()
	{
		return class491_0;
	}

	public void method_5(Class491 class491_4)
	{
		class491_0 = class491_4;
	}

	public string method_6()
	{
		return string_0;
	}

	public void method_7(string string_1)
	{
		string_0 = string_1;
	}

	public Class491[] method_8()
	{
		return class491_1;
	}

	public void method_9(Class491[] class491_4)
	{
		class491_1 = class491_4;
	}

	public Class491[] method_10()
	{
		return class491_2;
	}

	public void method_11(Class491[] class491_4)
	{
		class491_2 = class491_4;
	}

	public Class491 method_12()
	{
		return class491_3;
	}

	public void method_13(Class491 class491_4)
	{
		class491_3 = class491_4;
	}

	[SpecialName]
	public override byte vmethod_0()
	{
		return 0;
	}
}
