namespace DAAS.Strategies.HybridHedgeCL;

public class CcySummary
{
	public string CcyName = string.Empty;

	public double TotalProfit;

	public void FromFileLine(string[] values)
	{
		CcyName = values[0];
		TotalProfit = double.Parse(values[1]);
	}

	public string ToFileLine()
	{
		return CcyName + Class439.smethod_0(-435414108) + TotalProfit.ToString(Class439.smethod_0(-435411075));
	}

	public string[] ToOpenedGridRow()
	{
		string[] array = new string[2];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[0] = CcyName;
		array[1] = TotalProfit.ToString(Class439.smethod_0(-435411075));
		return array;
	}
}
