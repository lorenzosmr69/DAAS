using System.Runtime.CompilerServices;
using RegistryUtilities;

public sealed class GClass92 : RegistrySaver
{
	private bool bool_0;

	private bool bool_1;

	private int int_0;

	private bool bool_2;

	private int int_1;

	private bool bool_3;

	private int int_2;

	private bool bool_4;

	private int int_3;

	private bool bool_5;

	private int int_4;

	private int int_5 = 1;

	private Class160 class160_0 = new Class160();

	public bool enabled
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public bool ManualEnabled
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	public int ManualPercent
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

	public bool ExpertEnabled
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	public int ExpertPercent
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

	public bool MobileEnabled
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	public int MobilePercent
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

	public bool WebEnabled
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	public int WebPercent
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

	public bool SignalEnabled
	{
		[CompilerGenerated]
		get
		{
			return bool_5;
		}
		[CompilerGenerated]
		set
		{
			bool_5 = value;
		}
	}

	public int SignalPercent
	{
		[CompilerGenerated]
		get
		{
			return int_4;
		}
		[CompilerGenerated]
		set
		{
			int_4 = value;
		}
	}

	public int ExpertId
	{
		[CompilerGenerated]
		get
		{
			return int_5;
		}
		[CompilerGenerated]
		set
		{
			int_5 = value;
		}
	}

	public void method_3()
	{
		class160_0 = new Class160();
		if (ManualEnabled)
		{
			class160_0.method_0(1, (double)ManualPercent / 100.0);
		}
		if (ExpertEnabled)
		{
			class160_0.method_0(2, (double)ExpertPercent / 100.0);
		}
		if (MobileEnabled)
		{
			class160_0.method_0(3, (double)MobilePercent / 100.0);
		}
		if (WebEnabled)
		{
			class160_0.method_0(4, (double)WebPercent / 100.0);
		}
		if (SignalEnabled)
		{
			class160_0.method_0(5, (double)SignalPercent / 100.0);
		}
	}

	public int method_4()
	{
		if (ManualEnabled && ManualPercent == 100)
		{
			return 1;
		}
		if (ExpertEnabled && ExpertPercent == 100)
		{
			return 2;
		}
		if (MobileEnabled && MobilePercent == 100)
		{
			return 3;
		}
		if (WebEnabled && WebPercent == 100)
		{
			return 4;
		}
		if (SignalEnabled && SignalPercent == 100)
		{
			return 5;
		}
		return class160_0.method_2();
	}
}
