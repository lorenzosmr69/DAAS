using IBApi;

internal sealed class Class423 : Class422
{
	private TickAttrib tickAttrib_0;

	public Class423(int int_2, int int_3, double double_1, TickAttrib tickAttrib_1)
		: base(int_2, int_3, double_1)
	{
		method_7(tickAttrib_1);
	}

	public TickAttrib method_6()
	{
		return tickAttrib_0;
	}

	public void method_7(TickAttrib tickAttrib_1)
	{
		tickAttrib_0 = tickAttrib_1;
	}
}
