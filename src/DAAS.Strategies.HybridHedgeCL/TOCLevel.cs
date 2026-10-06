using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using RegistryUtilities;

namespace DAAS.Strategies.HybridHedgeCL;

public class TOCLevel : RegistrySaver
{
	private bool bool_0;

	private int int_0;

	private double double_0;

	private double double_1;

	private double double_2;

	private double double_3;

	private int int_1;

	private int int_2;

	[DefaultValue(true)]
	public bool Enabled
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

	[DefaultValue(0)]
	public int NumLayer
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
	public double OpenDiff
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

	[DefaultValue(0)]
	public double CloseDiff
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

	[DefaultValue(1)]
	public double Lots1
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

	[DefaultValue(1)]
	public double Lots2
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

	[DefaultValue(3)]
	public int Slippage1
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

	[DefaultValue(3)]
	public int Slippage2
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

	public TOCLevel()
	{
	}

	public TOCLevel(TOCLevel srcLevel)
	{
		PropertyInfo[] properties = typeof(TOCLevel).GetProperties();
		foreach (PropertyInfo obj in properties)
		{
			object value = obj.GetValue(srcLevel);
			obj.SetValue(this, value);
		}
	}

	public string[] ToGridRow()
	{
		string[] array = new string[8];
		array[0] = string.Empty;
		array[1] = string.Empty;
		array[2] = string.Empty;
		array[3] = string.Empty;
		array[4] = string.Empty;
		array[5] = string.Empty;
		array[6] = string.Empty;
		array[7] = string.Empty;
		array[0] = Enabled.ToString();
		array[1] = NumLayer.ToString();
		array[2] = Lots1.ToString(Class439.smethod_0(-435410750));
		array[3] = Lots2.ToString(Class439.smethod_0(-435410750));
		array[4] = OpenDiff.ToString(Class439.smethod_0(-435330558));
		array[5] = CloseDiff.ToString(Class439.smethod_0(-435330558));
		array[6] = Slippage1.ToString();
		array[7] = Slippage2.ToString();
		return array;
	}

	public bool ReadFromGridRow(DataGridViewRow row)
	{
		try
		{
			Enabled = Convert.ToBoolean(row.Cells[0].EditedFormattedValue);
			NumLayer = int.Parse(row.Cells[1].Value.ToString());
			Lots1 = double.Parse(row.Cells[2].Value.ToString());
			Lots2 = double.Parse(row.Cells[3].Value.ToString());
			OpenDiff = double.Parse(row.Cells[4].Value.ToString());
			CloseDiff = double.Parse(row.Cells[5].Value.ToString());
			Slippage1 = int.Parse(row.Cells[6].Value.ToString());
			Slippage2 = int.Parse(row.Cells[7].Value.ToString());
		}
		catch (Exception)
		{
			MessageBox.Show(Class439.smethod_0(-435330530) + row.ToString(), Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return false;
		}
		return true;
	}
}
