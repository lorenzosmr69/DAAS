namespace DAAS.Strategies;

public class PendingAlert
{
	public string type;

	public string text;

	public PendingAlert()
	{
	}

	public PendingAlert(string _type, string _text)
	{
		type = _type;
		text = _text;
	}
}
