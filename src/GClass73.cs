using System.Collections.Generic;
using Newtonsoft.Json;

public sealed class GClass73 : GClass71
{
	private string string_2 = string.Empty;

	private int int_1;

	private List<GClass55> list_0 = new List<GClass55>();

	private List<GClass55> list_1 = new List<GClass55>();

	[JsonProperty("PS")]
	public string String_2
	{
		get
		{
			return string_2;
		}
		set
		{
			string_2 = value;
		}
	}

	[JsonProperty("CS")]
	public int Int32_1
	{
		get
		{
			return int_1;
		}
		set
		{
			int_1 = value;
		}
	}

	[JsonProperty("AO")]
	public List<GClass55> List_0
	{
		get
		{
			return list_0;
		}
		set
		{
			list_0 = value;
		}
	}

	[JsonProperty("BO")]
	public List<GClass55> List_1
	{
		get
		{
			return list_1;
		}
		set
		{
			list_1 = value;
		}
	}
}
