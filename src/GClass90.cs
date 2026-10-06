using System.Runtime.CompilerServices;
using RegistryUtilities;

public sealed class GClass90 : RegistrySaver
{
	private string string_0;

	public string CurrentLanguage
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public GClass90()
	{
		CurrentLanguage = string.Empty;
	}
}
