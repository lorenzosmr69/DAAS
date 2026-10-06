using IBApi;

public sealed class GClass7
{
	private int int_0;

	private PriceIncrement[] priceIncrement_0;

	public GClass7(int int_1, PriceIncrement[] priceIncrement_1)
	{
		method_1(int_1);
		method_3(priceIncrement_1);
	}

	public int method_0()
	{
		return int_0;
	}

	private void method_1(int int_1)
	{
		int_0 = int_1;
	}

	public PriceIncrement[] method_2()
	{
		return priceIncrement_0;
	}

	private void method_3(PriceIncrement[] priceIncrement_1)
	{
		priceIncrement_0 = priceIncrement_1;
	}
}
