using IBApi;

internal sealed class Class540
{
	private string string_0;

	private string string_1;

	private int int_0;

	private int int_1;

	public Class540(int int_2, int int_3, string string_2, string string_3)
	{
		method_1(string_3);
		method_3(string_2);
		method_7(int_2);
		method_5(int_3);
	}

	public string method_0()
	{
		return string_0;
	}

	public void method_1(string string_2)
	{
		string_0 = string_2;
	}

	public string method_2()
	{
		return string_1;
	}

	public void method_3(string string_2)
	{
		string_1 = string_2;
	}

	public int method_4()
	{
		return int_0;
	}

	public void method_5(int int_2)
	{
		int_0 = int_2;
	}

	public int method_6()
	{
		return int_1;
	}

	public void method_7(int int_2)
	{
		int_1 = int_2;
	}

	public override string ToString()
	{
		string text = Class439.smethod_0(-435282072) + method_6() + Class439.smethod_0(-435282061) + method_4() + Class439.smethod_0(-435282110) + method_2();
		if (!Util.StringIsEmpty(method_0()))
		{
			text = text + Class439.smethod_0(-435282088) + method_0();
		}
		return text;
	}
}
