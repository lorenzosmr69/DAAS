using IBApi;

internal sealed class Class242
{
	private int int_0;

	private HistogramEntry[] histogramEntry_0;

	public Class242(int int_1, HistogramEntry[] histogramEntry_1)
	{
		method_1(int_1);
		method_3(histogramEntry_1);
	}

	public int method_0()
	{
		return int_0;
	}

	private void method_1(int int_1)
	{
		int_0 = int_1;
	}

	public HistogramEntry[] method_2()
	{
		return histogramEntry_0;
	}

	private void method_3(HistogramEntry[] histogramEntry_1)
	{
		histogramEntry_0 = histogramEntry_1;
	}
}
