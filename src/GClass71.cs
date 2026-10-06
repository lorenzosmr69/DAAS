using Newtonsoft.Json;

public class GClass71
{
	private string string_0 = string.Empty;

	private string string_1 = string.Empty;

	private int int_0;

	[JsonProperty("channel")]
	public string String_0
	{
		get
		{
			return string_0;
		}
		set
		{
			string_0 = value;
		}
	}

	[JsonProperty("event")]
	public string String_1
	{
		get
		{
			return string_1;
		}
		set
		{
			string_1 = value;
		}
	}

	[JsonProperty("type")]
	public int Int32_0
	{
		get
		{
			return int_0;
		}
		set
		{
			int_0 = value;
		}
	}
}
