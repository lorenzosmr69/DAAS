using System.Collections.Generic;

internal sealed class Class489
{
	private List<string> list_0;

	public Class489(string string_0)
	{
		method_1(new List<string>(string_0.Split(',')));
	}

	public List<string> method_0()
	{
		return list_0;
	}

	public void method_1(List<string> list_1)
	{
		list_0 = list_1;
	}
}
