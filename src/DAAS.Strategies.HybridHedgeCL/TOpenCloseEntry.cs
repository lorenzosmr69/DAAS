using System.ComponentModel;
using System.Runtime.CompilerServices;
using RegistryUtilities;

namespace DAAS.Strategies.HybridHedgeCL;

public sealed class TOpenCloseEntry : RegistrySaver
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	[DefaultValue(0)]
	public int StartHour
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	[DefaultValue(0)]
	public int EndHour
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	[DefaultValue(0)]
	public int OpenDiff
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			int_2 = value;
		}
	}

	[DefaultValue(0)]
	public int CloseDiff
	{
		[CompilerGenerated]
		get
		{
			return int_3;
		}
		[CompilerGenerated]
		set
		{
			int_3 = value;
		}
	}

	public void method_3(string string_0)
	{
		string[] array = string_0.Split('|');
		StartHour = int.Parse(array[0]);
		EndHour = int.Parse(array[1]);
		OpenDiff = int.Parse(array[2]);
		CloseDiff = int.Parse(array[3]);
	}

	public string method_4()
	{
		return StartHour + Class439.smethod_0(-435388342) + EndHour + Class439.smethod_0(-435388342) + OpenDiff + Class439.smethod_0(-435388342) + CloseDiff;
	}
}
