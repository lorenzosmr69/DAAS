using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace DAAS.Strategies;

public class MqlRates
{
	private DateTime dateTime_0;

	private double double_0;

	private double double_1;

	private double double_2;

	private double double_3;

	private long long_0;

	private int int_0;

	private long long_1;

	public DateTime time
	{
		[CompilerGenerated]
		get
		{
			return dateTime_0;
		}
		[CompilerGenerated]
		set
		{
			dateTime_0 = value;
		}
	}

	public double open
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public double high
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	public double low
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = value;
		}
	}

	public double close
	{
		[CompilerGenerated]
		get
		{
			return double_3;
		}
		[CompilerGenerated]
		set
		{
			double_3 = value;
		}
	}

	public long tick_volume
	{
		[CompilerGenerated]
		get
		{
			return long_0;
		}
		[CompilerGenerated]
		set
		{
			long_0 = value;
		}
	}

	public int spread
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

	public long real_volume
	{
		[CompilerGenerated]
		get
		{
			return long_1;
		}
		[CompilerGenerated]
		set
		{
			long_1 = value;
		}
	}

	public double getPrice(int index = 3)
	{
		return index switch
		{
			0 => open, 
			1 => high, 
			2 => low, 
			3 => close, 
			_ => close, 
		};
	}

	public void Copy(MqlRates r)
	{
		PropertyInfo[] properties = typeof(MqlRates).GetProperties();
		foreach (PropertyInfo obj in properties)
		{
			object value = obj.GetValue(r);
			obj.SetValue(this, value);
		}
	}
}
