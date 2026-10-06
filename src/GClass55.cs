using Newtonsoft.Json;

public class GClass55
{
	private decimal decimal_0;

	private decimal decimal_1;

	[JsonProperty("A")]
	public decimal Decimal_0
	{
		get
		{
			return decimal_0;
		}
		set
		{
			decimal_0 = value;
		}
	}

	[JsonProperty("P")]
	public decimal Decimal_1
	{
		get
		{
			return decimal_1;
		}
		set
		{
			decimal_1 = value;
		}
	}
}
