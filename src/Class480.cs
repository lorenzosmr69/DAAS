using IBApi;

internal sealed class Class480
{
	private int int_0;

	private string string_0;

	private string string_1;

	private string string_2;

	private HistoricalSession[] historicalSession_0;

	public Class480(int int_1, string string_3, string string_4, string string_5, HistoricalSession[] historicalSession_1)
	{
		method_1(int_1);
		method_3(string_3);
		method_5(string_4);
		method_7(string_5);
		method_9(historicalSession_1);
	}

	public int method_0()
	{
		return int_0;
	}

	public void method_1(int int_1)
	{
		int_0 = int_1;
	}

	public string method_2()
	{
		return string_0;
	}

	public void method_3(string string_3)
	{
		string_0 = string_3;
	}

	public string method_4()
	{
		return string_1;
	}

	public void method_5(string string_3)
	{
		string_1 = string_3;
	}

	public string method_6()
	{
		return string_2;
	}

	public void method_7(string string_3)
	{
		string_2 = string_3;
	}

	public HistoricalSession[] method_8()
	{
		return historicalSession_0;
	}

	private void method_9(HistoricalSession[] historicalSession_1)
	{
		historicalSession_0 = historicalSession_1;
	}
}
