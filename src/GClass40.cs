using Newtonsoft.Json;

public sealed class GClass40
{
	private int int_0;

	private string string_0;

	private string string_1;

	private bool bool_0;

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

	[JsonProperty("join")]
	public bool Boolean_0
	{
		get
		{
			return bool_0;
		}
		set
		{
			bool_0 = value;
		}
	}

	public GClass40(int int_1, string string_2, string string_3, bool bool_1)
	{
		Int32_0 = int_1;
		String_0 = string_2;
		String_1 = string_3;
		Boolean_0 = bool_1;
	}

	public object[] method_0()
	{
		return new object[2] { Int32_0, this };
	}

	public string method_1()
	{
		return JsonConvert.SerializeObject(method_0());
	}
}
