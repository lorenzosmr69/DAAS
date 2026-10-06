using IBApi;

internal sealed class Class322
{
	private Contract contract_0;

	private Execution execution_0;

	private int int_0;

	public Class322(int int_1, Contract contract_1, Execution execution_1)
	{
		method_5(int_1);
		method_1(contract_1);
		method_3(execution_1);
	}

	public Contract method_0()
	{
		return contract_0;
	}

	public void method_1(Contract contract_1)
	{
		contract_0 = contract_1;
	}

	public Execution method_2()
	{
		return execution_0;
	}

	public void method_3(Execution execution_1)
	{
		execution_0 = execution_1;
	}

	public int method_4()
	{
		return int_0;
	}

	public void method_5(int int_1)
	{
		int_0 = int_1;
	}
}
