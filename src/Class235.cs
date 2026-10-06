using IBApi;

internal sealed class Class235
{
	private int int_0;

	private ContractDescription[] contractDescription_0;

	public Class235(int int_1, ContractDescription[] contractDescription_1)
	{
		method_1(int_1);
		method_3(contractDescription_1);
	}

	public int method_0()
	{
		return int_0;
	}

	private void method_1(int int_1)
	{
		int_0 = int_1;
	}

	public ContractDescription[] method_2()
	{
		return contractDescription_0;
	}

	private void method_3(ContractDescription[] contractDescription_1)
	{
		contractDescription_0 = contractDescription_1;
	}
}
