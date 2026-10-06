using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using FXCommonObjects;
using Microsoft.Win32;

namespace DAAS.Strategies.Triangular;

public class TriangularStrategy : GInterface3
{
	private sealed class Class678
	{
		public TriangularStrategy triangularStrategy_0;

		public int int_0;

		public Predicate<GClass64> predicate_0;

		public Predicate<GClass64> predicate_1;

		public Predicate<GClass64> predicate_2;

		internal bool method_0(GClass64 gclass64_0)
		{
			if (!(gclass64_0.string_0 == triangularStrategy_0.rings[int_0].label) && gclass64_0.ring_0 != triangularStrategy_0.rings[int_0])
			{
				return false;
			}
			return gclass64_0.string_7 == Class439.smethod_0(-435416937);
		}

		internal bool method_1(GClass64 gclass64_0)
		{
			if (!(gclass64_0.string_0 == triangularStrategy_0.rings[int_0].label) && gclass64_0.ring_0 != triangularStrategy_0.rings[int_0])
			{
				return false;
			}
			return gclass64_0.string_7 == Class439.smethod_0(-435416935);
		}

		internal bool method_2(GClass64 gclass64_0)
		{
			if (!(gclass64_0.string_0 == triangularStrategy_0.rings[int_0].label) && gclass64_0.ring_0 != triangularStrategy_0.rings[int_0])
			{
				return false;
			}
			return gclass64_0.double_23 >= triangularStrategy_0.rings[int_0].maxProfit;
		}
	}

	private sealed class Class679
	{
		public string string_0;

		public string string_1;

		public string string_2;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_0;
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_1;
		}

		internal bool method_2(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_2;
		}
	}

	private sealed class Class680
	{
		public GClass64 gclass64_0;

		internal bool method_0(Ring ring_0)
		{
			return ring_0.label == gclass64_0.string_0;
		}
	}

	[Serializable]
	private sealed class Class681
	{
		public static readonly Class681 class681_0 = new Class681();

		public static Func<Ring, int> func_0;

		public static Comparison<Ring> comparison_0;

		public static Comparison<Ring> comparison_1;

		public static Comparison<Ring> comparison_2;

		public static Func<GClass64, double> func_1;

		internal int method_0(Ring ring_0)
		{
			return ring_0.errorCounter;
		}

		internal int method_1(Ring ring_0, Ring ring_1)
		{
			return ring_0.label.CompareTo(ring_1.label);
		}

		internal int method_2(Ring ring_0, Ring ring_1)
		{
			return string.Compare(ring_0.Symbol1, ring_1.Symbol2);
		}

		internal int method_3(Ring ring_0, Ring ring_1)
		{
			int num = ring_0.Symbol1.CompareTo(ring_1.Symbol1);
			if (num != 0)
			{
				return num;
			}
			return ring_0.Symbol2.CompareTo(ring_1.Symbol2);
		}

		internal double method_4(GClass64 gclass64_0)
		{
			return gclass64_0.double_23;
		}
	}

	private sealed class Class682
	{
		public string string_0;

		public string string_1;

		public string string_2;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_0;
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_1;
		}

		internal bool method_2(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_2;
		}
	}

	private sealed class Class683
	{
		public GClass64 gclass64_0;

		internal bool method_0(Ring ring_0)
		{
			return ring_0.label == gclass64_0.string_0;
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name == gclass64_0.string_10;
		}

		internal bool method_2(GClass47 gclass47_0)
		{
			return gclass47_0.Name == gclass64_0.string_11;
		}

		internal bool method_3(GClass47 gclass47_0)
		{
			return gclass47_0.Name == gclass64_0.string_12;
		}
	}

	private sealed class Class684
	{
		public string string_0;

		public string string_1;

		public string string_2;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_0;
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_1;
		}

		internal bool method_2(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_2;
		}
	}

	private sealed class Class685
	{
		public string string_0;

		public string string_1;

		public string string_2;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_0;
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_1;
		}

		internal bool method_2(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_2;
		}
	}

	private List<PendingAlert> list_0;

	private double double_0;

	private bool bool_0;

	private bool bool_1 = true;

	private string string_0 = string.Empty;

	private StrategyStatus strategyStatus_0 = StrategyStatus.Stopped;

	private StrategyType strategyType_0 = StrategyType.Triangular;

	private int int_0;

	private bool bool_2;

	private bool bool_3;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private string string_3 = string.Empty;

	private TimeSpan timeSpan_0 = TimeSpan.Zero;

	private TimeSpan timeSpan_1 = TimeSpan.Zero;

	private bool bool_4 = true;

	private int int_1;

	private int int_2;

	private int int_3;

	private bool bool_5;

	private bool bool_6;

	private bool bool_7 = true;

	private bool bool_8 = true;

	private string string_4 = Class439.smethod_0(-435291471);

	private string string_5 = Class439.smethod_0(-435291581);

	private string string_6 = Class439.smethod_0(-435311340);

	private string string_7 = Class439.smethod_0(-435311340);

	private string string_8 = Class439.smethod_0(-435311340);

	private string string_9 = string.Empty;

	private string string_10 = string.Empty;

	private string string_11 = string.Empty;

	private string string_12 = string.Empty;

	private string string_13 = string.Empty;

	private string string_14 = string.Empty;

	private int int_4 = 5;

	private int int_5 = 1;

	private int int_6;

	private CloseOptions closeOptions_0;

	private bool bool_9;

	private bool bool_10;

	private bool bool_11;

	private bool bool_12;

	private bool bool_13;

	private bool bool_14;

	private TimeSpan timeSpan_2 = new TimeSpan(0, 0, 0);

	private TimeSpan timeSpan_3 = new TimeSpan(0, 21, 30, 0);

	private TimeSpan timeSpan_4 = new TimeSpan(0, 22, 30, 0);

	public LotOptions lotOptions1 = new LotOptions();

	public LotOptions lotOptions2 = new LotOptions();

	public LotOptions lotOptions3 = new LotOptions();

	public FXSession SlowSession1;

	public FXSession SlowSession2;

	public FXSession SlowSession3;

	public List<string> ActivityLog = new List<string>();

	private GForm0 gform0_0;

	public List<Ring> rings = new List<Ring>();

	public TraingularArbitrageDealList OpenedDeals = new TraingularArbitrageDealList();

	public object OpenedDealsObject = new object();

	public TraingularArbitrageDealList ClosedDeals = new TraingularArbitrageDealList();

	public TraingularArbitrageDealList RejectedDeals = new TraingularArbitrageDealList();

	public TraingularArbitrageDealList PendingDeals = new TraingularArbitrageDealList();

	public TraingularArbitrageDealList PendingCloseDeals = new TraingularArbitrageDealList();

	private TraingularArbitrageDealList traingularArbitrageDealList_0 = new TraingularArbitrageDealList();

	public DateTime lastArbTime = DateTime.Now;

	public bool CloseAll;

	public List<PendingAlert> pendingAlerts
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}

	public double PnL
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

	public bool autorun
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

	public bool enabled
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

	public string label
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

	public StrategyStatus status
	{
		[CompilerGenerated]
		get
		{
			return strategyStatus_0;
		}
		[CompilerGenerated]
		set
		{
			strategyStatus_0 = value;
		}
	}

	public StrategyType type
	{
		[CompilerGenerated]
		get
		{
			return strategyType_0;
		}
		[CompilerGenerated]
		set
		{
			strategyType_0 = value;
		}
	}

	public int errorCounter
	{
		get
		{
			if (rings == null)
			{
				return 0;
			}
			return ((IEnumerable<Ring>)rings).Sum((Func<Ring, int>)Class681.class681_0.method_0);
		}
		set
		{
			if (value != 0 || rings == null)
			{
				return;
			}
			foreach (Ring ring in rings)
			{
				ring.errorCounter = 0;
			}
		}
	}

	public int NewsAction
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

	public bool UseNewsFilter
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

	public bool singleSession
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

	public string SlowSessionName1
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public string SlowSessionName2
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = value;
		}
	}

	public string SlowSessionName3
	{
		[CompilerGenerated]
		get
		{
			return string_3;
		}
		[CompilerGenerated]
		set
		{
			string_3 = value;
		}
	}

	public TimeSpan TimeToStartTrade
	{
		[CompilerGenerated]
		get
		{
			return timeSpan_0;
		}
		[CompilerGenerated]
		set
		{
			timeSpan_0 = value;
		}
	}

	public TimeSpan TimeToStopTrade
	{
		[CompilerGenerated]
		get
		{
			return timeSpan_1;
		}
		[CompilerGenerated]
		set
		{
			timeSpan_1 = value;
		}
	}

	public bool UseTimeForClose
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

	public int MinOrdLifetime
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

	public int MaxOrdLifetime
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

	public int TradePause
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

	public bool TradeRealVolume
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

	public bool EmulatorMode
	{
		[CompilerGenerated]
		get
		{
			return bool_6;
		}
		[CompilerGenerated]
		set
		{
			bool_6 = value;
		}
	}

	public bool AllowHedging
	{
		[CompilerGenerated]
		get
		{
			return bool_7;
		}
		[CompilerGenerated]
		set
		{
			bool_7 = value;
		}
	}

	public bool OpenAll
	{
		[CompilerGenerated]
		get
		{
			return bool_8;
		}
		[CompilerGenerated]
		set
		{
			bool_8 = value;
		}
	}

	public string currencies
	{
		[CompilerGenerated]
		get
		{
			return string_4;
		}
		[CompilerGenerated]
		set
		{
			string_4 = value;
		}
	}

	public string symbolsFile
	{
		[CompilerGenerated]
		get
		{
			return string_5;
		}
		[CompilerGenerated]
		set
		{
			string_5 = value;
		}
	}

	public string symbolFormat1
	{
		[CompilerGenerated]
		get
		{
			return string_6;
		}
		[CompilerGenerated]
		set
		{
			string_6 = value;
		}
	}

	public string symbolFormat2
	{
		[CompilerGenerated]
		get
		{
			return string_7;
		}
		[CompilerGenerated]
		set
		{
			string_7 = value;
		}
	}

	public string symbolFormat3
	{
		[CompilerGenerated]
		get
		{
			return string_8;
		}
		[CompilerGenerated]
		set
		{
			string_8 = value;
		}
	}

	public string Mapping1
	{
		[CompilerGenerated]
		get
		{
			return string_9;
		}
		[CompilerGenerated]
		set
		{
			string_9 = value;
		}
	}

	public string Mapping2
	{
		[CompilerGenerated]
		get
		{
			return string_10;
		}
		[CompilerGenerated]
		set
		{
			string_10 = value;
		}
	}

	public string Mapping3
	{
		[CompilerGenerated]
		get
		{
			return string_11;
		}
		[CompilerGenerated]
		set
		{
			string_11 = value;
		}
	}

	public string Comment1
	{
		[CompilerGenerated]
		get
		{
			return string_12;
		}
		[CompilerGenerated]
		set
		{
			string_12 = value;
		}
	}

	public string Comment2
	{
		[CompilerGenerated]
		get
		{
			return string_13;
		}
		[CompilerGenerated]
		set
		{
			string_13 = value;
		}
	}

	public string Comment3
	{
		[CompilerGenerated]
		get
		{
			return string_14;
		}
		[CompilerGenerated]
		set
		{
			string_14 = value;
		}
	}

	public int MaxErrors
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

	public int MaxDeals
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

	public int MaxDealsTotal
	{
		[CompilerGenerated]
		get
		{
			return int_6;
		}
		[CompilerGenerated]
		set
		{
			int_6 = value;
		}
	}

	public CloseOptions closeOption
	{
		[CompilerGenerated]
		get
		{
			return closeOptions_0;
		}
		[CompilerGenerated]
		set
		{
			closeOptions_0 = value;
		}
	}

	public bool CloseOnMonday
	{
		[CompilerGenerated]
		get
		{
			return bool_9;
		}
		[CompilerGenerated]
		set
		{
			bool_9 = value;
		}
	}

	public bool CloseOnTuesday
	{
		[CompilerGenerated]
		get
		{
			return bool_10;
		}
		[CompilerGenerated]
		set
		{
			bool_10 = value;
		}
	}

	public bool CloseOnWednesday
	{
		[CompilerGenerated]
		get
		{
			return bool_11;
		}
		[CompilerGenerated]
		set
		{
			bool_11 = value;
		}
	}

	public bool CloseOnThursday
	{
		[CompilerGenerated]
		get
		{
			return bool_12;
		}
		[CompilerGenerated]
		set
		{
			bool_12 = value;
		}
	}

	public bool CloseOnFriday
	{
		[CompilerGenerated]
		get
		{
			return bool_13;
		}
		[CompilerGenerated]
		set
		{
			bool_13 = value;
		}
	}

	public bool CloseOnSaturday
	{
		[CompilerGenerated]
		get
		{
			return bool_14;
		}
		[CompilerGenerated]
		set
		{
			bool_14 = value;
		}
	}

	public TimeSpan CloseTime
	{
		[CompilerGenerated]
		get
		{
			return timeSpan_2;
		}
		[CompilerGenerated]
		set
		{
			timeSpan_2 = value;
		}
	}

	public TimeSpan CloseTimeS
	{
		[CompilerGenerated]
		get
		{
			return timeSpan_3;
		}
		[CompilerGenerated]
		set
		{
			timeSpan_3 = value;
		}
	}

	public TimeSpan CloseTimeF
	{
		[CompilerGenerated]
		get
		{
			return timeSpan_4;
		}
		[CompilerGenerated]
		set
		{
			timeSpan_4 = value;
		}
	}

	public TriangularStrategy(List<PendingAlert> _pendingAlerts)
	{
		ActivityLog = new List<string>();
		rings = new List<Ring>();
		label = Class439.smethod_0(-435291607) + Guid.NewGuid().ToString();
		pendingAlerts = _pendingAlerts;
	}

	public TriangularStrategy(TriangularStrategy srcStrategy)
	{
		ActivityLog = new List<string>();
		PropertyInfo[] properties = typeof(TriangularStrategy).GetProperties();
		foreach (PropertyInfo obj in properties)
		{
			object value = obj.GetValue(srcStrategy);
			obj.SetValue(this, value);
		}
		status = StrategyStatus.Stopped;
		if (srcStrategy.label != string.Empty)
		{
			label = srcStrategy.label + Class439.smethod_0(-435366409);
		}
		else
		{
			label = Class439.smethod_0(-435291607) + Guid.NewGuid().ToString();
		}
		for (int j = 0; j < srcStrategy.rings.Count; j++)
		{
			rings.Add(new Ring(srcStrategy.rings[j]));
		}
		pendingAlerts = srcStrategy.pendingAlerts;
	}

	public void WriteLog(string LogRecord)
	{
		try
		{
			string text = DateTime.Now.ToString(Class439.smethod_0(-435387385));
			ActivityLog.Insert(0, text + Class439.smethod_0(-435406247) + LogRecord);
		}
		catch (Exception)
		{
		}
	}

	public string connectionsInfo()
	{
		if (singleSession)
		{
			return SlowSessionName1 + Class439.smethod_0(-435291585);
		}
		return SlowSessionName1 + Class439.smethod_0(-435291633) + SlowSessionName2 + Class439.smethod_0(-435291633) + SlowSessionName3;
	}

	public void editParameters(List<object> arbStrategies, List<FXSession> SessionsList, string Permissions, GClass57 pGlobalTranslater)
	{
		if (gform0_0 == null)
		{
			gform0_0 = new GForm0(this, Permissions, SessionsList, pGlobalTranslater);
			if (Permissions[15] == '1')
			{
				gform0_0.Icon = Class492.smethod_3();
			}
			if (Permissions[21] == '1')
			{
				gform0_0.Icon = Class492.smethod_12();
			}
			if (Permissions[24] == '1')
			{
				gform0_0.Icon = Class492.smethod_10();
			}
			gform0_0.FormClosed += gform0_0_FormClosed;
			gform0_0.Show();
		}
		else
		{
			if (gform0_0.WindowState == FormWindowState.Minimized)
			{
				gform0_0.WindowState = FormWindowState.Normal;
			}
			gform0_0.BringToFront();
		}
	}

	private void gform0_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform0_0 = null;
	}

	public void saveToRegistry(string Key)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(Key);
		PropertyInfo[] properties = typeof(TriangularStrategy).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object obj = propertyInfo.GetValue(this);
			if (propertyInfo.PropertyType == typeof(string) && obj == null)
			{
				obj = string.Empty;
			}
			registryKey.SetValue(propertyInfo.Name, obj);
		}
		method_0(Key);
		lotOptions1.method_0(Key + Class439.smethod_0(-435291621));
		lotOptions2.method_0(Key + Class439.smethod_0(-435290642));
		lotOptions3.method_0(Key + Class439.smethod_0(-435290627));
		string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435325682) + label;
		if (!Directory.Exists(text))
		{
			try
			{
				Directory.CreateDirectory(text);
			}
			catch (Exception ex)
			{
				WriteLog(Class439.smethod_0(-435290688) + ex.Message);
				return;
			}
		}
		try
		{
			OpenedDeals.SaveToFile(text + Class439.smethod_0(-435325752));
			ClosedDeals.SaveToFile(text + Class439.smethod_0(-435325744) + DateTime.Now.ToString(Class439.smethod_0(-435325787)) + Class439.smethod_0(-435325814));
		}
		catch (Exception)
		{
		}
		GClass30.smethod_12(label, ActivityLog, Class439.smethod_0(-435360175), bool_0: false);
	}

	public void loadFromRegistry(string Key)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(Key);
		PropertyInfo[] properties = typeof(TriangularStrategy).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			try
			{
				object value = registryKey.GetValue(propertyInfo.Name);
				if (value != null)
				{
					if (propertyInfo.PropertyType == typeof(bool))
					{
						bool.TryParse((string)value, out var result);
						propertyInfo.SetValue(this, result);
					}
					else if (propertyInfo.PropertyType == typeof(double))
					{
						propertyInfo.SetValue(this, double.Parse((string)value));
					}
					else if (propertyInfo.PropertyType == typeof(TimeSpan))
					{
						propertyInfo.SetValue(this, TimeSpan.Parse((string)value));
					}
					else if (propertyInfo.PropertyType == typeof(StrategyType))
					{
						propertyInfo.SetValue(this, (StrategyType)Enum.Parse(typeof(StrategyType), (string)value));
					}
					else if (propertyInfo.PropertyType == typeof(CloseOptions))
					{
						propertyInfo.SetValue(this, (CloseOptions)Enum.Parse(typeof(CloseOptions), (string)value));
					}
					else
					{
						propertyInfo.SetValue(this, value);
					}
				}
			}
			catch (Exception)
			{
			}
		}
		method_1(Key);
		lotOptions1.method_2(Key + Class439.smethod_0(-435291621));
		lotOptions2.method_2(Key + Class439.smethod_0(-435290642));
		lotOptions3.method_2(Key + Class439.smethod_0(-435290627));
		string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435325682) + label + Class439.smethod_0(-435380371);
		try
		{
			OpenedDeals.LoadFromFile(text + Class439.smethod_0(-435325818), this);
		}
		catch (Exception ex2)
		{
			MessageBox.Show(Class439.smethod_0(-435325847) + ex2.Message, Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		try
		{
			ClosedDeals.LoadFromFile(text + Class439.smethod_0(-435325859) + DateTime.Now.ToString(Class439.smethod_0(-435325787)) + Class439.smethod_0(-435325814), this);
		}
		catch (Exception ex3)
		{
			MessageBox.Show(Class439.smethod_0(-435325919) + ex3.Message, Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		GClass30.smethod_13(label, ActivityLog, Class439.smethod_0(-435360175));
	}

	private void method_0(string string_15)
	{
		for (int i = 0; i < rings.Count; i++)
		{
			rings[i].method_0(string_15 + Class439.smethod_0(-435290699) + i);
		}
	}

	private void method_1(string string_15)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_15 + Class439.smethod_0(-435290728));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				Ring ring = new Ring();
				ring.method_2(string_15 + Class439.smethod_0(-435290731) + subKeyNames[i]);
				rings.Add(ring);
			}
			rings.Sort(Class681.class681_0.method_1);
		}
	}

	public int ordersCount()
	{
		int num = 0;
		try
		{
			for (int i = 0; i < OpenedDeals.Count; i++)
			{
				if (OpenedDeals[i].fxorder_0 != null && OpenedDeals[i].fxorder_0.Status == ordStatus.FILLED)
				{
					num++;
				}
				if (OpenedDeals[i].fxorder_1 != null && OpenedDeals[i].fxorder_1.Status == ordStatus.FILLED)
				{
					num++;
				}
				if (OpenedDeals[i].fxorder_2 != null && OpenedDeals[i].fxorder_2.Status == ordStatus.FILLED)
				{
					num++;
				}
			}
		}
		catch
		{
		}
		return num;
	}

	public GClass64 SearchForSourcedeal(FXSession session, FXOrder Order)
	{
		if (session != SlowSession1 && session != SlowSession2 && session != SlowSession3)
		{
			return null;
		}
		traingularArbitrageDealList_0.Clear();
		try
		{
			lock (PendingDeals)
			{
				traingularArbitrageDealList_0.AddRange(PendingDeals.ToList());
			}
		}
		catch (Exception)
		{
		}
		try
		{
			lock (OpenedDealsObject)
			{
				traingularArbitrageDealList_0.AddRange(OpenedDeals.ToList());
			}
		}
		catch (Exception)
		{
		}
		int num = 0;
		GClass64 gClass;
		while (true)
		{
			if (num < traingularArbitrageDealList_0.Count)
			{
				gClass = traingularArbitrageDealList_0[num];
				if (gClass != null)
				{
					if (gClass.fxorder_0 != null && session == SlowSession1 && gClass.fxorder_0.ClientOrderId == Order.ClientOrderId)
					{
						return gClass;
					}
					if (gClass.fxorder_1 != null && session == SlowSession2 && gClass.fxorder_1.ClientOrderId == Order.ClientOrderId)
					{
						return gClass;
					}
					if (gClass.fxorder_2 != null && session == SlowSession3 && gClass.fxorder_2.ClientOrderId == Order.ClientOrderId)
					{
						return gClass;
					}
					if (session == SlowSession1 && gClass.fxorder_3 != null && gClass.fxorder_3.ClientOrderId == Order.ClientOrderId)
					{
						return gClass;
					}
					if (session == SlowSession2 && gClass.fxorder_4 != null && gClass.fxorder_4.ClientOrderId == Order.ClientOrderId)
					{
						return gClass;
					}
					if (session == SlowSession3 && gClass.fxorder_5 != null && gClass.fxorder_5.ClientOrderId == Order.ClientOrderId)
					{
						break;
					}
				}
				num++;
				continue;
			}
			return null;
		}
		return gClass;
	}

	public bool ProcessOrder(FXSession session, FXOrder Order)
	{
		try
		{
			GClass64 gClass = SearchForSourcedeal(session, Order);
			if (gClass == null)
			{
				return false;
			}
			string text = string.Empty;
			if (gClass != null)
			{
				lock (gClass)
				{
					DateTime now = DateTime.Now;
					switch (Order.Status)
					{
					case ordStatus.FILLED:
						Order.LimitPrice = 0.0;
						if (SlowSession1 == session && gClass.fxorder_0 != null && gClass.fxorder_0.ClientOrderId == Order.ClientOrderId)
						{
							text = SlowSessionName1;
							GClass47 symbolByName = (SlowSession1.QuotesSession as GInterface0).GetSymbolByName(gClass.string_10);
							gClass.string_4 = Order.ExchangeOrderId;
							gClass.dateTime_0 = now;
							gClass.double_3 = Order.FillPrice;
							gClass.double_0 = Order.Volume;
							gClass.int_0 = (int)(now - gClass.fxorder_0.CreationDate).TotalMilliseconds;
							gClass.double_6 = Order.CalcSlippage(gClass.double_24, symbolByName.double_1);
							gClass.fxorder_0 = Order;
							gClass.fxorder_0.Symbol = symbolByName.Name;
						}
						else if (SlowSession2 == session && gClass.fxorder_1 != null && gClass.fxorder_1.ClientOrderId == Order.ClientOrderId)
						{
							text = SlowSessionName2;
							GClass47 symbolByName2 = (SlowSession2.QuotesSession as GInterface0).GetSymbolByName(gClass.string_11);
							gClass.string_5 = Order.ExchangeOrderId;
							gClass.dateTime_1 = now;
							gClass.double_4 = Order.FillPrice;
							gClass.double_1 = Order.Volume;
							gClass.int_1 = (int)(now - gClass.fxorder_1.CreationDate).TotalMilliseconds;
							gClass.double_7 = Order.CalcSlippage(gClass.double_25, symbolByName2.double_1);
							gClass.fxorder_1 = Order;
							gClass.fxorder_1.Symbol = symbolByName2.Name;
						}
						else if (SlowSession3 == session && gClass.fxorder_2 != null && gClass.fxorder_2.ClientOrderId == Order.ClientOrderId)
						{
							text = SlowSessionName3;
							GClass47 symbolByName3 = (SlowSession3.QuotesSession as GInterface0).GetSymbolByName(gClass.string_12);
							gClass.string_6 = Order.ExchangeOrderId;
							gClass.dateTime_2 = now;
							gClass.double_5 = Order.FillPrice;
							gClass.double_2 = Order.Volume;
							gClass.int_2 = (int)(now - gClass.fxorder_2.CreationDate).TotalMilliseconds;
							gClass.double_8 = Order.CalcSlippage(gClass.double_26, symbolByName3.double_1);
							gClass.fxorder_2 = Order;
							gClass.fxorder_2.Symbol = symbolByName3.Name;
						}
						else if (SlowSession1 == session && gClass.fxorder_3 != null && gClass.fxorder_3.ClientOrderId == Order.ClientOrderId)
						{
							text = SlowSessionName1;
							GClass47 symbolByName4 = (SlowSession1.QuotesSession as GInterface0).GetSymbolByName(gClass.string_10);
							gClass.string_13 = Order.ExchangeOrderId;
							gClass.dateTime_3 = now;
							gClass.double_12 = Order.FillPrice;
							gClass.int_3 = (int)(now - gClass.fxorder_3.CreationDate).TotalMilliseconds;
							gClass.double_15 = Order.CalcSlippage(gClass.double_27, symbolByName4.double_1);
							gClass.fxorder_3 = Order;
							gClass.fxorder_3.Symbol = symbolByName4.Name;
							if (Order.Profit != 0.0)
							{
								PnL += Order.Profit + Order.Comission;
								gClass.double_30 = Order.Profit;
							}
							else if (gClass.fxorder_0 != null)
							{
								gClass.fxorder_0.ClosePrice = Order.FillPrice;
								gClass.fxorder_0.smethod_5(SlowSession1, 1.0);
								PnL += gClass.fxorder_0.Profit;
								gClass.double_30 = gClass.fxorder_0.Profit;
							}
						}
						else if (SlowSession2 == session && gClass.fxorder_4 != null && gClass.fxorder_4.ClientOrderId == Order.ClientOrderId)
						{
							text = SlowSessionName2;
							GClass47 symbolByName5 = (SlowSession2.QuotesSession as GInterface0).GetSymbolByName(gClass.string_11);
							gClass.string_14 = Order.ExchangeOrderId;
							gClass.dateTime_4 = now;
							gClass.double_13 = Order.FillPrice;
							gClass.int_4 = (int)(now - gClass.fxorder_4.CreationDate).TotalMilliseconds;
							gClass.double_16 = Order.CalcSlippage(gClass.double_28, symbolByName5.double_1);
							gClass.fxorder_4 = Order;
							gClass.fxorder_4.Symbol = symbolByName5.Name;
							if (Order.Profit != 0.0)
							{
								PnL += Order.Profit + Order.Comission;
								gClass.double_31 = Order.Profit;
							}
							else if (gClass.fxorder_1 != null)
							{
								gClass.fxorder_1.ClosePrice = Order.FillPrice;
								gClass.fxorder_1.smethod_5(SlowSession2, 1.0);
								PnL += gClass.fxorder_1.Profit;
								gClass.double_31 = gClass.fxorder_1.Profit;
							}
						}
						else if (SlowSession3 == session && gClass.fxorder_5 != null && gClass.fxorder_5.ClientOrderId == Order.ClientOrderId)
						{
							text = SlowSessionName3;
							GClass47 symbolByName6 = (SlowSession3.QuotesSession as GInterface0).GetSymbolByName(gClass.string_12);
							gClass.string_15 = Order.ExchangeOrderId;
							gClass.dateTime_5 = now;
							gClass.double_14 = Order.FillPrice;
							gClass.int_5 = (int)(now - gClass.fxorder_5.CreationDate).TotalMilliseconds;
							gClass.double_17 = Order.CalcSlippage(gClass.double_29, symbolByName6.double_1);
							gClass.fxorder_5 = Order;
							gClass.fxorder_5.Symbol = symbolByName6.Name;
							if (Order.Profit != 0.0)
							{
								PnL += Order.Profit + Order.Comission;
								gClass.double_32 = Order.Profit;
							}
							else if (gClass.fxorder_2 != null)
							{
								gClass.fxorder_2.ClosePrice = Order.FillPrice;
								gClass.fxorder_2.smethod_5(SlowSession1, 1.0);
								PnL += gClass.fxorder_2.Profit;
								gClass.double_32 = gClass.fxorder_2.Profit;
							}
						}
						WriteLog(Class439.smethod_0(-435325196) + gClass.string_17 + Class439.smethod_0(-435325247) + Order.Symbol + Class439.smethod_0(-435325217) + Order.ExchangeOrderId + Class439.smethod_0(-435325268) + Order.FillPrice.ToString(Class439.smethod_0(-435409531)) + Class439.smethod_0(-435325304) + text);
						if (gClass.fxorder_0 != null && gClass.fxorder_0.Status == ordStatus.FILLED && gClass.fxorder_1 != null && gClass.fxorder_1.Status == ordStatus.FILLED && gClass.fxorder_2 != null && gClass.fxorder_2.Status == ordStatus.FILLED && gClass.fxorder_3 == null && gClass.fxorder_4 == null && gClass.fxorder_5 == null && PendingDeals.IndexOf(gClass) >= 0)
						{
							WriteLog(Class439.smethod_0(-435373624) + gClass.string_0 + Class439.smethod_0(-435326094) + gClass.string_17 + Class439.smethod_0(-435325305));
							gClass.dealStatus_0 = DealStatus.OPENED_DEAL;
							lock (PendingDeals)
							{
								PendingDeals.Remove(gClass);
							}
							gClass.bool_1 = false;
							OpenedDeals.Add(gClass);
						}
						else
						{
							if (gClass.method_6())
							{
								gClass.dealStatus_0 = DealStatus.CLOSED_DEAL;
								gClass.method_13(this);
								WriteLog(Class439.smethod_0(-435373624) + gClass.string_0 + Class439.smethod_0(-435326094) + gClass.string_17 + Class439.smethod_0(-435386737));
								if (OpenedDeals.IndexOf(gClass) >= 0)
								{
									OpenedDeals.Remove(gClass);
								}
								if (PendingDeals.IndexOf(gClass) >= 0)
								{
									PendingDeals.Remove(gClass);
								}
								ClosedDeals.Add(gClass);
								return true;
							}
							if (gClass.dealStatus_0 != DealStatus.CLOSED_DEAL && !gClass.method_7() && gClass.method_5() && gClass.ring_0.errorCounter < 10)
							{
								WriteLog(Class439.smethod_0(-435373624) + gClass.ring_0.label + Class439.smethod_0(-435325385) + gClass.string_17 + Class439.smethod_0(-435325415));
								gClass.bool_0 = true;
								gClass.method_11(this, out var _);
							}
						}
						gClass.ring_0.LastTradeTime = now;
						break;
					case ordStatus.CANCELED:
					case ordStatus.REJECTED:
						gClass.double_33 = 0.0;
						gClass.double_34 = 0.0;
						if (SlowSession1 == session && gClass.fxorder_0 != null && gClass.fxorder_0.ClientOrderId == Order.ClientOrderId)
						{
							_ = gClass.fxorder_0.Type;
							gClass.fxorder_0 = null;
							gClass.ring_0.errorCounter++;
							text = SlowSessionName1;
						}
						else if (SlowSession2 == session && gClass.fxorder_1 != null && gClass.fxorder_1.ClientOrderId == Order.ClientOrderId)
						{
							_ = gClass.fxorder_1.Type;
							gClass.fxorder_1 = null;
							gClass.ring_0.errorCounter++;
							text = SlowSessionName1;
						}
						else if (SlowSession3 == session && gClass.fxorder_2 != null && gClass.fxorder_2.ClientOrderId == Order.ClientOrderId)
						{
							_ = gClass.fxorder_2.Type;
							gClass.fxorder_2 = null;
							gClass.ring_0.errorCounter++;
							text = SlowSessionName3;
						}
						else if (SlowSession1 == session && gClass.fxorder_3 != null && gClass.fxorder_3.ClientOrderId == Order.ClientOrderId)
						{
							gClass.fxorder_3 = null;
							gClass.ring_0.errorCounter++;
							text = SlowSessionName1;
						}
						else if (SlowSession2 == session && gClass.fxorder_4 != null && gClass.fxorder_4.ClientOrderId == Order.ClientOrderId)
						{
							gClass.fxorder_4 = null;
							gClass.ring_0.errorCounter++;
							text = SlowSessionName2;
						}
						else if (SlowSession3 == session && gClass.fxorder_5 != null && gClass.fxorder_5.ClientOrderId == Order.ClientOrderId)
						{
							gClass.fxorder_5 = null;
							gClass.ring_0.errorCounter++;
							text = SlowSessionName3;
						}
						WriteLog(Class439.smethod_0(-435373624) + gClass.ring_0.label + Class439.smethod_0(-435326094) + gClass.string_17 + Class439.smethod_0(-435324511) + Order.ExchangeOrderId + Class439.smethod_0(-435356927) + Order.Status.ToString().ToLower() + Class439.smethod_0(-435325304) + text + Class439.smethod_0(-435324496) + Order.Comment);
						if (Order.Comment.Trim() == Class439.smethod_0(-435324540))
						{
							if (!gClass.method_7() && gClass.method_5())
							{
								WriteLog(Class439.smethod_0(-435373624) + gClass.ring_0.label + Class439.smethod_0(-435325385) + gClass.string_17 + Class439.smethod_0(-435325415));
								gClass.bool_0 = true;
								gClass.method_11(this, out var _);
							}
							else
							{
								WriteLog(Class439.smethod_0(-435373624) + gClass.ring_0.label + Class439.smethod_0(-435290777));
								gClass.ring_0.blocked = true;
							}
							return true;
						}
						if (!Order.Comment.Trim().ToLower().Contains(Class439.smethod_0(-435410300)) && !Order.Comment.Trim().ToLower().Contains(Class439.smethod_0(-435375533)))
						{
							if (gClass.fxorder_0 == null && gClass.fxorder_1 == null)
							{
								gClass.dealStatus_0 = DealStatus.REJECTED_DEAL;
								lock (PendingDeals)
								{
									PendingDeals.Remove(gClass);
								}
								RejectedDeals.Add(gClass);
								return true;
							}
							if (!gClass.method_7() && gClass.method_5() && !gClass.ring_0.blocked)
							{
								WriteLog(Class439.smethod_0(-435373624) + gClass.ring_0.label + Class439.smethod_0(-435325385) + gClass.string_17 + Class439.smethod_0(-435325415));
								gClass.bool_0 = true;
								string string_2 = Class439.smethod_0(-435352114);
								if (!gClass.method_11(this, out string_2))
								{
									WriteLog(Class439.smethod_0(-435373624) + gClass.ring_0.label + Class439.smethod_0(-435290896) + gClass.string_17 + Class439.smethod_0(-435290928) + string_2);
								}
							}
							if (gClass.ring_0.errorCounter > MaxErrors)
							{
								WriteLog(Class439.smethod_0(-435373624) + gClass.ring_0.label + Class439.smethod_0(-435364357) + string.Format(Class439.smethod_0(-435290976), errorCounter));
								gClass.ring_0.blocked = true;
							}
							break;
						}
						if ((SlowSession1.TradeSession == session && gClass.fxorder_0 != null && gClass.fxorder_3 == null && gClass.fxorder_4 == null) || (SlowSession2.TradeSession == session && gClass.fxorder_1 != null && gClass.fxorder_3 == null && gClass.fxorder_4 == null))
						{
							WriteLog(Class439.smethod_0(-435373624) + gClass.ring_0.label + Class439.smethod_0(-435290839) + gClass.ring_0.label + Class439.smethod_0(-435324715));
							gClass.ring_0.blocked = true;
							return true;
						}
						if (!gClass.method_7() && gClass.method_5())
						{
							WriteLog(Class439.smethod_0(-435373624) + gClass.ring_0.label + Class439.smethod_0(-435325385) + gClass.string_17 + Class439.smethod_0(-435325415));
							gClass.bool_0 = true;
							gClass.method_11(this, out var _);
							return true;
						}
						WriteLog(Class439.smethod_0(-435373624) + gClass.ring_0.label + Class439.smethod_0(-435290824));
						gClass.ring_0.blocked = true;
						lock (PendingDeals)
						{
							if (PendingDeals.IndexOf(gClass) != 0)
							{
								gClass.dealStatus_0 = DealStatus.REJECTED_DEAL;
								PendingDeals.Remove(gClass);
								RejectedDeals.Add(gClass);
							}
						}
						return true;
					case ordStatus.PARTIALY_FILLED:
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435324123) + Order.Symbol + Class439.smethod_0(-435324107) + ex.ToString());
		}
		return true;
	}

	public void ProcessTick(FXSession session, GClass47 Symbol)
	{
	}

	public void showStatistics()
	{
	}

	public void start()
	{
		status = StrategyStatus.Running;
		WriteLog(Class439.smethod_0(-435370479));
		new Thread(method_8).Start();
	}

	public void stop()
	{
		status = StrategyStatus.Stopped;
		WriteLog(Class439.smethod_0(-435369476));
	}

	public void AssignSessionsAndSymbols(List<FXSession> SessionsList)
	{
		foreach (FXSession Sessions in SessionsList)
		{
			if (Sessions.SessionName == SlowSessionName1)
			{
				SlowSession1 = Sessions;
			}
			if (Sessions.SessionName == SlowSessionName2)
			{
				SlowSession2 = Sessions;
			}
			if (Sessions.SessionName == SlowSessionName3)
			{
				SlowSession3 = Sessions;
			}
		}
	}

	public bool IsTradingPeriod(TimeSpan _TimeToStartTrade, TimeSpan _TimeToStopTrade, bool utc = false)
	{
		DateTime dateTime = (utc ? DateTime.UtcNow : DateTime.Now);
		if (_TimeToStartTrade != TimeSpan.Zero || _TimeToStopTrade != TimeSpan.Zero)
		{
			TimeSpan timeSpan = new TimeSpan(0, dateTime.Hour, dateTime.Minute, dateTime.Second);
			if (_TimeToStopTrade < _TimeToStartTrade && timeSpan > _TimeToStopTrade && timeSpan < _TimeToStartTrade)
			{
				return false;
			}
			if (_TimeToStopTrade >= _TimeToStartTrade && (timeSpan > _TimeToStopTrade || timeSpan < _TimeToStartTrade))
			{
				return false;
			}
		}
		return true;
	}

	public void findAvailableRings()
	{
		if (SlowSession1 == null || SlowSession2 == null || SlowSession3 == null)
		{
			return;
		}
		if (!AllConnected())
		{
			MessageBox.Show(Class439.smethod_0(-435290988));
			return;
		}
		if (!File.Exists(symbolsFile))
		{
			MessageBox.Show(Class439.smethod_0(-435291061) + symbolsFile + Class439.smethod_0(-435291068));
			return;
		}
		rings.Clear();
		string[] array = File.ReadAllLines(symbolsFile);
		string[] source = currencies.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('/');
			if (array2.Length < 2 || (!source.Contains(array2[0]) && !source.Contains(array2[1])))
			{
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				string[] array3 = array[j].Split('/');
				if (array3.Length < 2 || (!source.Contains(array3[0]) && !source.Contains(array3[1])) || i == j || !(array2[0] == array3[0]) || !(array2[1] != array3[1]) || !array.Contains(array3[1] + Class439.smethod_0(-435412735) + array2[1]))
				{
					continue;
				}
				Class679 @class = new Class679();
				Ring ring = new Ring();
				ring.Symbol1 = array[i];
				ring.Symbol2 = array[j];
				ring.Symbol3 = array3[1] + Class439.smethod_0(-435412735) + array2[1];
				ring.label = ring.Symbol1.Replace(Class439.smethod_0(-435412735), string.Empty).ToLower() + Class439.smethod_0(-435388342) + ring.Symbol2.Replace(Class439.smethod_0(-435412735), string.Empty).ToLower() + Class439.smethod_0(-435388342) + ring.Symbol3.Replace(Class439.smethod_0(-435412735), string.Empty).ToLower();
				@class.string_0 = GClass49.smethod_2(ring.Symbol1, symbolFormat1, Mapping1);
				GClass47 gClass = (SlowSession1.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_0);
				if (gClass == null)
				{
					continue;
				}
				@class.string_1 = GClass49.smethod_2(ring.Symbol2, symbolFormat2, Mapping2);
				GClass47 gClass2 = (SlowSession2.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_1);
				if (gClass2 == null)
				{
					continue;
				}
				@class.string_2 = GClass49.smethod_2(ring.Symbol3, symbolFormat3, Mapping3);
				GClass47 gClass3 = (SlowSession3.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_2);
				if (gClass3 != null)
				{
					rings.Add(ring);
					if (gClass.method_5() && gClass2.method_5() && gClass3.method_5())
					{
						int num = (int)((gClass.double_5 - gClass.double_4) / gClass.double_1);
						int num2 = (int)((gClass2.double_5 - gClass2.double_4) / gClass2.double_1);
						int num3 = (int)((gClass3.double_5 - gClass3.double_4) / gClass3.double_1);
						ring.maxSpread1 = num + 5;
						ring.maxSpread2 = num2 + 5;
						ring.maxSpread3 = num3 + 5;
					}
				}
			}
		}
		rings.Sort(Class681.class681_0.method_2);
		rings.Sort(Class681.class681_0.method_3);
	}

	public void CalcProfits()
	{
		for (int i = 0; i < OpenedDeals.Count; i++)
		{
			OpenedDeals[i].method_12(this);
		}
	}

	public void CalcDeviations()
	{
		if (SlowSession1 == null || SlowSession2 == null || SlowSession3 == null)
		{
			return;
		}
		try
		{
			for (int i = 0; i < rings.Count; i++)
			{
				Class684 @class = new Class684();
				if (!rings[i].enabled)
				{
					continue;
				}
				@class.string_0 = GClass49.smethod_2(rings[i].Symbol1, symbolFormat1, Mapping1);
				GClass47 gClass = (SlowSession1.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_0);
				if (gClass == null || !gClass.method_5() || gClass.method_6(1000))
				{
					continue;
				}
				@class.string_1 = GClass49.smethod_2(rings[i].Symbol2, symbolFormat2, Mapping2);
				GClass47 gClass2 = (SlowSession2.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_1);
				if (gClass2 == null || !gClass2.method_5() || gClass2.method_6(1000))
				{
					continue;
				}
				@class.string_2 = GClass49.smethod_2(rings[i].Symbol3, symbolFormat3, Mapping3);
				GClass47 gClass3 = (SlowSession3.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_2);
				if (gClass3 == null || !gClass3.method_5() || gClass3.method_6(1000))
				{
					continue;
				}
				rings[i].currSpread1 = (int)((gClass.double_5 - gClass.double_4) / gClass.double_1);
				rings[i].currSpread2 = (int)((gClass2.double_5 - gClass2.double_4) / gClass2.double_1);
				rings[i].currSpread3 = (int)((gClass3.double_5 - gClass3.double_4) / gClass3.double_1);
				if (rings[i].currSpread1 <= rings[i].maxSpread1 && rings[i].currSpread2 <= rings[i].maxSpread2 && rings[i].currSpread3 <= rings[i].maxSpread3)
				{
					double double_ = gClass.double_5;
					double double_2 = gClass2.double_4;
					double double_3 = gClass3.double_4;
					double num = double_ / (double_2 * double_3);
					rings[i].currBuy = (1.0 - num) * 100.0;
					double double_4 = gClass.double_4;
					double_2 = gClass2.double_5;
					double_3 = gClass3.double_5;
					double num2 = double_4 / (double_2 * double_3);
					rings[i].currSell = (num2 - 1.0) * 100.0;
					if (rings[i].currBuy > rings[i].maxBuy)
					{
						rings[i].maxBuy = rings[i].currBuy;
					}
					if (rings[i].currSell > rings[i].maxSell)
					{
						rings[i].maxSell = rings[i].currSell;
					}
				}
			}
		}
		catch
		{
		}
	}

	private void method_2()
	{
		if (!enabled || SlowSession1 == null || SlowSession2 == null || SlowSession3 == null || !AllConnected() || !IsTradingPeriod(TimeToStartTrade, TimeToStopTrade))
		{
			return;
		}
		for (int i = 0; i < rings.Count; i++)
		{
			if (rings[i].enabled && !rings[i].blocked)
			{
				if (UseNewsFilter && ((NewsAction == 0 && (!(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(rings[i].Symbol1) || !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(rings[i].Symbol2) || !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(rings[i].Symbol3))) || (NewsAction == 1 && ((Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(rings[i].Symbol1) || (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(rings[i].Symbol2) || (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(rings[i].Symbol3)))))
				{
					break;
				}
				if (rings[i].currBuy >= rings[i].deviationOpen)
				{
					OpenNewDeal(rings[i], rings[i].currBuy, ordSide.BUY, ordSide.SELL, ordSide.SELL);
				}
				if (rings[i].currSell >= rings[i].deviationOpen)
				{
					OpenNewDeal(rings[i], rings[i].currSell, ordSide.SELL, ordSide.BUY, ordSide.BUY);
				}
			}
		}
	}

	private void method_3()
	{
		try
		{
			if (!enabled || closeOption == CloseOptions.Disabled || SlowSession1 == null || SlowSession2 == null || SlowSession3 == null || !AllConnected())
			{
				return;
			}
			int num = 0;
			Class683 @class;
			while (true)
			{
				if (num < OpenedDeals.Count)
				{
					@class = new Class683();
					@class.gclass64_0 = OpenedDeals[num];
					if (!@class.gclass64_0.method_7() && rings.FirstOrDefault(@class.method_0) != null && (closeOption != CloseOptions.Profitable || !(@class.gclass64_0.double_23 <= rings[num].minProfit)) && IsTradingPeriod(CloseTimeS, CloseTimeF))
					{
						break;
					}
					num++;
					continue;
				}
				return;
			}
			GClass47 gClass = (SlowSession1.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_1);
			if (gClass == null)
			{
				return;
			}
			GClass47 gClass2 = (SlowSession2.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_2);
			if (gClass2 == null)
			{
				return;
			}
			GClass47 gClass3 = (SlowSession3.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_3);
			if (gClass3 == null)
			{
				return;
			}
			int num2 = (int)((gClass.double_5 - gClass.double_4) / gClass.double_1);
			int num3 = (int)((gClass2.double_5 - gClass2.double_4) / gClass2.double_1);
			int num4 = (int)((gClass3.double_5 - gClass3.double_4) / gClass3.double_1);
			string logRecord = Class439.smethod_0(-435373624) + @class.gclass64_0.ring_0.label + Class439.smethod_0(-435291093) + @class.gclass64_0.string_17 + Class439.smethod_0(-435291086) + @class.gclass64_0.string_16 + Class439.smethod_0(-435291132) + gClass.double_4.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435412735) + gClass.double_5.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435325550) + gClass2.double_4.ToString(Class439.smethod_0(-435409133) + gClass2.NumDigits) + Class439.smethod_0(-435412735) + gClass2.double_5.ToString(Class439.smethod_0(-435409133) + gClass2.NumDigits) + Class439.smethod_0(-435290135) + gClass3.double_4.ToString(Class439.smethod_0(-435409133) + gClass3.NumDigits) + Class439.smethod_0(-435412735) + gClass3.double_5.ToString(Class439.smethod_0(-435409133) + gClass3.NumDigits) + Class439.smethod_0(-435290116) + num2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num3.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num4.ToString(Class439.smethod_0(-435409158));
			WriteLog(logRecord);
			if (EmulatorMode)
			{
				@class.gclass64_0.method_10(this, bool_2: false);
				WriteLog(Class439.smethod_0(-435330609) + @class.gclass64_0.string_17 + Class439.smethod_0(-435326131));
				OpenedDeals.Remove(@class.gclass64_0);
				ClosedDeals.Add(@class.gclass64_0);
				return;
			}
			string string_ = Class439.smethod_0(-435352114);
			if (!@class.gclass64_0.method_11(this, out string_))
			{
				WriteLog(Class439.smethod_0(-435373624) + @class.gclass64_0.ring_0.label + Class439.smethod_0(-435290896) + @class.gclass64_0.string_17 + Class439.smethod_0(-435290928) + string_);
			}
		}
		catch
		{
		}
	}

	private void method_4()
	{
		try
		{
			if (MaxOrdLifetime == 0 || SlowSession1 == null || SlowSession2 == null || SlowSession3 == null || !AllConnected())
			{
				return;
			}
			int num = 0;
			Class680 @class;
			while (true)
			{
				if (num >= OpenedDeals.Count)
				{
					return;
				}
				@class = new Class680();
				@class.gclass64_0 = OpenedDeals[num];
				if (!@class.gclass64_0.method_7() && rings.FirstOrDefault(@class.method_0) != null && @class.gclass64_0.fxorder_0 != null && @class.gclass64_0.fxorder_1 != null && @class.gclass64_0.fxorder_2 != null)
				{
					double totalSeconds = (DateTime.Now - @class.gclass64_0.dateTime_0).TotalSeconds;
					double totalSeconds2 = (DateTime.Now - @class.gclass64_0.dateTime_1).TotalSeconds;
					_ = (DateTime.Now - @class.gclass64_0.dateTime_2).TotalSeconds;
					if (!(totalSeconds < (double)MaxOrdLifetime) && !(totalSeconds2 < (double)MaxOrdLifetime) && totalSeconds2 >= (double)MaxOrdLifetime)
					{
						break;
					}
				}
				num++;
			}
			string logRecord = Class439.smethod_0(-435373624) + @class.gclass64_0.ring_0.label + Class439.smethod_0(-435291093) + @class.gclass64_0.string_17 + Class439.smethod_0(-435290147);
			WriteLog(logRecord);
			if (EmulatorMode)
			{
				@class.gclass64_0.method_10(this, bool_2: false);
				WriteLog(Class439.smethod_0(-435330609) + @class.gclass64_0.string_17 + Class439.smethod_0(-435326131));
				OpenedDeals.Remove(@class.gclass64_0);
				ClosedDeals.Add(@class.gclass64_0);
				return;
			}
			string string_ = Class439.smethod_0(-435352114);
			if (!@class.gclass64_0.method_11(this, out string_))
			{
				WriteLog(Class439.smethod_0(-435373624) + @class.gclass64_0.ring_0.label + Class439.smethod_0(-435290896) + @class.gclass64_0.string_17 + Class439.smethod_0(-435290928) + string_);
			}
		}
		catch
		{
		}
	}

	private void method_5()
	{
		Class678 @class = new Class678();
		@class.triangularStrategy_0 = this;
		if (!enabled || SlowSession1 == null || SlowSession2 == null || SlowSession3 == null || !AllConnected() || (UseTimeForClose && !IsTradingPeriod(TimeToStartTrade, TimeToStopTrade)))
		{
			return;
		}
		try
		{
			@class.int_0 = 0;
			while (@class.int_0 < rings.Count)
			{
				if (rings[@class.int_0].enabled)
				{
					List<GClass64> list = new List<GClass64>();
					double num = 0.0;
					if (rings[@class.int_0].currBuy >= rings[@class.int_0].deviationClose)
					{
						num = rings[@class.int_0].currBuy;
						list = OpenedDeals.FindAll(@class.method_0);
					}
					if (rings[@class.int_0].currSell >= rings[@class.int_0].deviationClose)
					{
						num = rings[@class.int_0].currSell;
						list = OpenedDeals.FindAll(@class.method_1);
					}
					if (rings[@class.int_0].maxProfit != 0.0)
					{
						list.AddRange(OpenedDeals.FindAll(@class.method_2));
					}
					foreach (GClass64 item in list)
					{
						Class685 class2 = new Class685();
						if (item.method_7() || item.double_23 < rings[@class.int_0].minProfit)
						{
							continue;
						}
						class2.string_0 = GClass49.smethod_2(rings[@class.int_0].Symbol1, symbolFormat1, Mapping1);
						GClass47 gClass = (SlowSession1.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(class2.method_0);
						if (gClass == null || !gClass.method_5() || gClass.method_6(1000))
						{
							return;
						}
						class2.string_1 = GClass49.smethod_2(rings[@class.int_0].Symbol2, symbolFormat2, Mapping2);
						GClass47 gClass2 = (SlowSession2.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(class2.method_1);
						if (gClass2 == null || !gClass2.method_5() || gClass2.method_6(1000))
						{
							return;
						}
						class2.string_2 = GClass49.smethod_2(rings[@class.int_0].Symbol3, symbolFormat3, Mapping3);
						GClass47 gClass3 = (SlowSession3.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(class2.method_2);
						if (gClass3 == null || !gClass3.method_5() || gClass3.method_6(1000))
						{
							return;
						}
						int num2 = (int)((gClass.double_5 - gClass.double_4) / gClass.double_1);
						int num3 = (int)((gClass2.double_5 - gClass2.double_4) / gClass2.double_1);
						int num4 = (int)((gClass3.double_5 - gClass3.double_4) / gClass3.double_1);
						if (num2 > rings[@class.int_0].maxSpread1 || num3 > rings[@class.int_0].maxSpread2 || num4 > rings[@class.int_0].maxSpread3)
						{
							continue;
						}
						if (!((DateTime.Now - lastArbTime).TotalSeconds >= (double)TradePause))
						{
							return;
						}
						lastArbTime = DateTime.Now;
						string text = Class439.smethod_0(-435290192) + num.ToString(Class439.smethod_0(-435394372)) + Class439.smethod_0(-435290213) + rings[@class.int_0].deviationClose.ToString(Class439.smethod_0(-435394372)) + Class439.smethod_0(-435290218);
						if (rings[@class.int_0].maxProfit != 0.0 && item.double_23 >= rings[@class.int_0].maxProfit)
						{
							text = Class439.smethod_0(-435290267) + item.double_23.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435290249) + item.fxorder_0.Profit.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435290302) + item.fxorder_1.Profit.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435290279) + item.fxorder_2.Profit.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435290284) + rings[@class.int_0].maxProfit.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435323247);
						}
						string logRecord = Class439.smethod_0(-435373624) + rings[@class.int_0].label + Class439.smethod_0(-435290336) + item.string_17 + Class439.smethod_0(-435290320) + text + Class439.smethod_0(-435323338) + gClass.double_4.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435412735) + gClass.double_5.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435325550) + gClass2.double_4.ToString(Class439.smethod_0(-435409133) + gClass2.NumDigits) + Class439.smethod_0(-435412735) + gClass2.double_5.ToString(Class439.smethod_0(-435409133) + gClass2.NumDigits) + Class439.smethod_0(-435290135) + gClass3.double_4.ToString(Class439.smethod_0(-435409133) + gClass3.NumDigits) + Class439.smethod_0(-435412735) + gClass3.double_5.ToString(Class439.smethod_0(-435409133) + gClass3.NumDigits) + Class439.smethod_0(-435290116) + num2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num3.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num4.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323530) + rings[@class.int_0].maxSpread1.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + rings[@class.int_0].maxSpread2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + rings[@class.int_0].maxSpread3.ToString(Class439.smethod_0(-435409158));
						WriteLog(logRecord);
						if (EmulatorMode)
						{
							WriteLog(Class439.smethod_0(-435330609) + item.string_17 + Class439.smethod_0(-435326131));
							item.method_10(this, bool_2: false);
							OpenedDeals.Remove(item);
							ClosedDeals.Add(item);
							continue;
						}
						string string_ = Class439.smethod_0(-435352114);
						if (!item.method_11(this, out string_))
						{
							WriteLog(Class439.smethod_0(-435373624) + item.ring_0.label + Class439.smethod_0(-435290896) + item.string_17 + Class439.smethod_0(-435290928) + text);
						}
					}
				}
				@class.int_0++;
			}
		}
		catch
		{
		}
	}

	public void CloseAllPositions()
	{
		WriteLog(Class439.smethod_0(-435369773));
		if (!AllConnected())
		{
			WriteLog(Class439.smethod_0(-435290353));
			return;
		}
		for (int i = 0; i < OpenedDeals.Count; i++)
		{
			if (OpenedDeals[i].method_7())
			{
				continue;
			}
			if (EmulatorMode)
			{
				WriteLog(Class439.smethod_0(-435330609) + OpenedDeals[i].string_17 + Class439.smethod_0(-435326131));
				OpenedDeals[i].method_10(this, bool_2: false);
				ClosedDeals.Add(OpenedDeals[i]);
				OpenedDeals.Remove(OpenedDeals[i]);
				i = -1;
				continue;
			}
			string string_ = Class439.smethod_0(-435352114);
			if (!OpenedDeals[i].method_11(this, out string_))
			{
				WriteLog(Class439.smethod_0(-435373624) + OpenedDeals[i].ring_0.label + Class439.smethod_0(-435290896) + OpenedDeals[i].string_17 + Class439.smethod_0(-435290373) + string_);
			}
		}
	}

	public void CheckForCloseAllTime()
	{
		if ((!CloseOnMonday || DateTime.Now.DayOfWeek != DayOfWeek.Monday) && (!CloseOnTuesday || DateTime.Now.DayOfWeek != DayOfWeek.Tuesday) && (!CloseOnWednesday || DateTime.Now.DayOfWeek != DayOfWeek.Wednesday) && (!CloseOnThursday || DateTime.Now.DayOfWeek != DayOfWeek.Thursday) && (!CloseOnFriday || DateTime.Now.DayOfWeek != DayOfWeek.Friday) && (!CloseOnSaturday || DateTime.Now.DayOfWeek != DayOfWeek.Saturday))
		{
			return;
		}
		int hours = CloseTime.Hours;
		int minutes = CloseTime.Minutes;
		int hour = DateTime.Now.Hour;
		int minute = DateTime.Now.Minute;
		if (OpenedDeals.Count == 0 && CloseAll)
		{
			CloseAll = false;
		}
		else if (OpenedDeals.Count != 0 && !CloseAll && hours == hour && minutes == minute)
		{
			if (!CloseAll)
			{
				WriteLog(Class439.smethod_0(-435290424));
			}
			CloseAll = true;
			CloseAllPositions();
		}
	}

	private bool method_6(string string_15, string string_16, int int_7)
	{
		traingularArbitrageDealList_0.Clear();
		try
		{
			lock (PendingDeals)
			{
				traingularArbitrageDealList_0.AddRange(PendingDeals.ToList());
			}
		}
		catch (Exception)
		{
		}
		try
		{
			lock (OpenedDealsObject)
			{
				traingularArbitrageDealList_0.AddRange(OpenedDeals.ToList());
			}
		}
		catch (Exception)
		{
		}
		int num = 0;
		while (true)
		{
			if (num < traingularArbitrageDealList_0.Count)
			{
				GClass64 gClass = traingularArbitrageDealList_0[num];
				if (gClass != null)
				{
					if (gClass.string_10 == string_15 && gClass.string_7 != string_16)
					{
						return true;
					}
					if (gClass.string_11 == string_15 && gClass.string_8 != string_16)
					{
						return true;
					}
					if (gClass.string_12 == string_15 && gClass.string_9 != string_16)
					{
						break;
					}
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	public void OpenNewDeal(Ring ring, double curr_diff, ordSide Side1, ordSide Side2, ordSide Side3, bool checkDelay = true)
	{
		Class682 @class = new Class682();
		int num = 0;
		int num2 = OpenedDeals.Count + PendingDeals.Count;
		if (MaxDealsTotal > 0 && num2 >= MaxDealsTotal)
		{
			return;
		}
		lock (OpenedDealsObject)
		{
			for (int i = 0; i < OpenedDeals.Count; i++)
			{
				if (OpenedDeals[i].ring_0 == ring)
				{
					num++;
				}
			}
		}
		int num3 = 0;
		while (true)
		{
			if (num3 < PendingDeals.Count)
			{
				GClass64 gClass = PendingDeals[num3];
				if (gClass.ring_0 == ring)
				{
					num++;
					if (gClass.method_7())
					{
						break;
					}
				}
				num3++;
				continue;
			}
			if (MaxDeals > 0 && num >= MaxDeals)
			{
				break;
			}
			@class.string_0 = GClass49.smethod_2(ring.Symbol1, symbolFormat1, Mapping1);
			GClass47 gClass2 = (SlowSession1.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_0);
			if (gClass2 == null || !gClass2.method_5() || (checkDelay && gClass2.method_6(1000)))
			{
				break;
			}
			@class.string_1 = GClass49.smethod_2(ring.Symbol2, symbolFormat2, Mapping2);
			GClass47 gClass3 = (SlowSession2.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_1);
			if (gClass3 == null || !gClass3.method_5() || (checkDelay && gClass3.method_6(1000)))
			{
				break;
			}
			@class.string_2 = GClass49.smethod_2(ring.Symbol3, symbolFormat3, Mapping3);
			GClass47 gClass4 = (SlowSession3.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_2);
			if (gClass4 == null || !gClass4.method_5() || (checkDelay && gClass4.method_6(1000)) || (!AllowHedging && (method_6(gClass2.Name, Side1.ToString(), 1) || method_6(gClass3.Name, Side2.ToString(), 2) || method_6(gClass4.Name, Side3.ToString(), 3))))
			{
				break;
			}
			int num4 = (int)((gClass2.double_5 - gClass2.double_4) / gClass2.double_1);
			int num5 = (int)((gClass3.double_5 - gClass3.double_4) / gClass3.double_1);
			int num6 = (int)((gClass4.double_5 - gClass4.double_4) / gClass4.double_1);
			if ((DateTime.Now - lastArbTime).TotalSeconds < (double)TradePause)
			{
				break;
			}
			lastArbTime = DateTime.Now;
			string logRecord = Class439.smethod_0(-435373624) + ring.label + Class439.smethod_0(-435290447) + curr_diff.ToString(Class439.smethod_0(-435394372)) + Class439.smethod_0(-435290213) + ring.deviationOpen.ToString(Class439.smethod_0(-435394372)) + Class439.smethod_0(-435290466) + gClass2.double_4.ToString(Class439.smethod_0(-435409133) + gClass2.NumDigits) + Class439.smethod_0(-435412735) + gClass2.double_5.ToString(Class439.smethod_0(-435409133) + gClass2.NumDigits) + Class439.smethod_0(-435325550) + gClass3.double_4.ToString(Class439.smethod_0(-435409133) + gClass3.NumDigits) + Class439.smethod_0(-435412735) + gClass3.double_5.ToString(Class439.smethod_0(-435409133) + gClass3.NumDigits) + Class439.smethod_0(-435290135) + gClass4.double_4.ToString(Class439.smethod_0(-435409133) + gClass4.NumDigits) + Class439.smethod_0(-435412735) + gClass4.double_5.ToString(Class439.smethod_0(-435409133) + gClass4.NumDigits) + Class439.smethod_0(-435290116) + num4.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num5.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num6.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323530) + ring.maxSpread1.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + ring.maxSpread2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + ring.maxSpread3.ToString(Class439.smethod_0(-435409158));
			WriteLog(logRecord);
			GClass64 gClass5 = new GClass64(ring);
			gClass5.string_1 = SlowSessionName1;
			gClass5.string_2 = SlowSessionName2;
			gClass5.string_3 = SlowSessionName3;
			gClass5.string_10 = @class.string_0;
			gClass5.string_11 = @class.string_1;
			gClass5.string_12 = @class.string_2;
			gClass5.dateTime_0 = DateTime.Now;
			gClass5.dateTime_1 = DateTime.Now;
			gClass5.dateTime_2 = DateTime.Now;
			gClass5.double_9 = num4;
			gClass5.double_10 = num5;
			gClass5.double_11 = num6;
			gClass5.double_21 = curr_diff;
			gClass5.string_0 = ring.label;
			gClass5.string_7 = Side1.ToString();
			gClass5.string_8 = Side2.ToString();
			gClass5.string_9 = Side3.ToString();
			gClass5.double_24 = ((Side1 == ordSide.BUY) ? gClass2.double_5 : gClass2.double_4);
			gClass5.double_25 = ((Side2 == ordSide.BUY) ? gClass3.double_5 : gClass3.double_4);
			gClass5.double_26 = ((Side3 == ordSide.BUY) ? gClass4.double_5 : gClass4.double_4);
			double num7 = 1.0;
			double num8 = 1.0;
			if (ring.Symbol1.Contains(Class439.smethod_0(-435319890)) && !ring.Symbol2.Contains(Class439.smethod_0(-435319890)))
			{
				num7 = 0.0010000000474974513;
			}
			if (ring.Symbol2.Contains(Class439.smethod_0(-435319890)) && !ring.Symbol3.Contains(Class439.smethod_0(-435319890)))
			{
				num8 = 0.0010000000474974513;
			}
			if (TradeRealVolume)
			{
				double num9 = 0.0;
				double num10 = 0.0;
				gClass5.double_0 = GClass49.smethod_9(ring.baseLot, lotOptions1);
				if (Side1 == ordSide.BUY)
				{
					gClass5.double_1 = GClass49.smethod_9((1.0 - num9) * gClass5.double_0 / gClass2.double_5, lotOptions2);
				}
				else
				{
					gClass5.double_1 = GClass49.smethod_9((1.0 - num9) * gClass5.double_0 * gClass2.double_4, lotOptions2);
				}
				if (Side2 == ordSide.BUY)
				{
					gClass5.double_2 = GClass49.smethod_9((1.0 - num10) * gClass5.double_2 / gClass3.double_5, lotOptions3);
				}
				else
				{
					gClass5.double_2 = GClass49.smethod_9((1.0 - num10) * gClass5.double_2 * gClass3.double_4, lotOptions3);
				}
				if (Side3 == ordSide.BUY)
				{
					gClass5.double_2 /= gClass4.double_5;
				}
				if (Side2 == ordSide.BUY)
				{
					gClass5.double_1 /= gClass3.double_5;
				}
			}
			else
			{
				gClass5.double_0 = GClass49.smethod_9(ring.baseLot, lotOptions1);
				gClass5.double_1 = GClass49.smethod_9(ring.baseLot * num7, lotOptions2);
				gClass5.double_2 = GClass49.smethod_9(ring.baseLot * gClass5.double_25 * num8, lotOptions3);
			}
			if (EmulatorMode)
			{
				_ = Math.Abs(gClass5.double_24 - gClass5.double_25) / Math.Min(gClass2.double_1, gClass3.double_1);
				int num11 = 0;
				int num12 = 0;
				int num13 = 0;
				string exchangeOrderId = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
				string exchangeOrderId2 = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
				string exchangeOrderId3 = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
				FXOrder fXOrder = new FXOrder();
				fXOrder.IsVirtual = true;
				fXOrder.Symbol = @class.string_0;
				fXOrder.Volume = gClass5.double_0;
				fXOrder.RequestedPrice = gClass5.double_24;
				fXOrder.ExchangeOrderId = exchangeOrderId;
				fXOrder.Status = ordStatus.FILLED;
				fXOrder.Side = Side1;
				if (Side1 == ordSide.BUY)
				{
					fXOrder.FillPrice = fXOrder.RequestedPrice + (double)num11 * gClass2.double_1;
				}
				else
				{
					fXOrder.FillPrice = fXOrder.RequestedPrice - (double)num11 * gClass2.double_1;
				}
				fXOrder.CreationDate = DateTime.Now;
				gClass5.fxorder_0 = fXOrder;
				gClass5.double_3 = fXOrder.FillPrice;
				gClass5.string_4 = fXOrder.ExchangeOrderId;
				gClass5.dateTime_0 = DateTime.Now;
				gClass5.double_6 = num11;
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.IsVirtual = true;
				fXOrder2.Symbol = @class.string_1;
				fXOrder2.Volume = gClass5.double_1;
				fXOrder2.RequestedPrice = gClass5.double_25;
				fXOrder2.ExchangeOrderId = exchangeOrderId2;
				fXOrder2.Status = ordStatus.FILLED;
				fXOrder2.Side = Side2;
				if (Side2 == ordSide.BUY)
				{
					fXOrder2.FillPrice = fXOrder2.RequestedPrice + (double)num12 * gClass2.double_1;
				}
				else
				{
					fXOrder2.FillPrice = fXOrder2.RequestedPrice - (double)num12 * gClass2.double_1;
				}
				fXOrder2.CreationDate = DateTime.Now;
				gClass5.fxorder_1 = fXOrder2;
				gClass5.double_4 = fXOrder2.FillPrice;
				gClass5.string_5 = fXOrder2.ExchangeOrderId;
				gClass5.dateTime_1 = DateTime.Now;
				gClass5.double_7 = num12;
				FXOrder fXOrder3 = new FXOrder();
				fXOrder3.IsVirtual = true;
				fXOrder3.Symbol = @class.string_2;
				fXOrder3.Volume = gClass5.double_2;
				fXOrder3.RequestedPrice = gClass5.double_26;
				fXOrder3.ExchangeOrderId = exchangeOrderId3;
				fXOrder3.Status = ordStatus.FILLED;
				fXOrder3.Side = Side3;
				if (Side3 == ordSide.BUY)
				{
					fXOrder3.FillPrice = fXOrder3.RequestedPrice + (double)num11 * gClass2.double_1;
				}
				else
				{
					fXOrder3.FillPrice = fXOrder3.RequestedPrice - (double)num11 * gClass2.double_1;
				}
				fXOrder3.CreationDate = DateTime.Now;
				gClass5.fxorder_2 = fXOrder3;
				gClass5.double_5 = fXOrder3.FillPrice;
				gClass5.string_6 = fXOrder3.ExchangeOrderId;
				gClass5.dateTime_2 = DateTime.Now;
				gClass5.double_8 = num13;
				gClass5.dealStatus_0 = DealStatus.OPENED_DEAL;
				ring.LastTradeTime = DateTime.Now;
				OpenedDeals.Add(gClass5);
				WriteLog(Class439.smethod_0(-435373624) + ring.label + Class439.smethod_0(-435326094) + gClass5.string_17 + Class439.smethod_0(-435325599));
				break;
			}
			PendingDeals.Add(gClass5);
			FXOrder fXOrder4 = new FXOrder();
			fXOrder4.Symbol = @class.string_0;
			fXOrder4.Volume = gClass5.double_0;
			fXOrder4.Side = Side1;
			fXOrder4.Type = ordType.MARKET;
			double num14 = 0.0;
			if (SlowSession1.quoteConnectionType == SessionType.MT4)
			{
				num14 = 0.0;
			}
			fXOrder4.RequestedPrice = gClass5.double_24;
			if (fXOrder4.Side == ordSide.BUY)
			{
				fXOrder4.LimitPrice = gClass5.double_24 + num14;
			}
			else
			{
				fXOrder4.LimitPrice = gClass5.double_24 - num14;
			}
			fXOrder4.Comment = Comment1;
			fXOrder4.Slippage = 100.0;
			fXOrder4.CreationDate = DateTime.Now;
			gClass5.fxorder_0 = fXOrder4;
			if (gClass2.string_7 != string.Empty)
			{
				fXOrder4.Comment = gClass2.string_7;
			}
			if (!(SlowSession1.TradeSession as GInterface0).SendOrder(fXOrder4))
			{
				WriteLog(Class439.smethod_0(-435373624) + ring.label + Class439.smethod_0(-435364357) + SlowSessionName1 + Class439.smethod_0(-435352316));
				gClass5.fxorder_0 = null;
				ring.errorCounter++;
				PendingDeals.Remove(gClass5);
				break;
			}
			if (OpenAll)
			{
				FXOrder fXOrder5 = new FXOrder();
				fXOrder5.Symbol = @class.string_1;
				fXOrder5.Volume = gClass5.double_1;
				fXOrder5.Side = Side2;
				fXOrder5.Type = ordType.MARKET;
				num14 = 0.0;
				if (SlowSession2.quoteConnectionType == SessionType.MT4)
				{
					num14 = 0.0;
				}
				fXOrder5.RequestedPrice = gClass5.double_25;
				if (fXOrder5.Side == ordSide.BUY)
				{
					fXOrder5.LimitPrice = gClass5.double_25 + num14;
				}
				else
				{
					fXOrder5.LimitPrice = gClass5.double_25 - num14;
				}
				fXOrder5.Comment = Comment2;
				fXOrder5.Slippage = 100.0;
				fXOrder5.CreationDate = DateTime.Now;
				gClass5.fxorder_1 = fXOrder5;
				if (gClass3.string_7 != string.Empty)
				{
					fXOrder5.Comment = gClass3.string_7;
				}
				if (!(SlowSession2.TradeSession as GInterface0).SendOrder(fXOrder5))
				{
					WriteLog(Class439.smethod_0(-435373624) + ring.label + Class439.smethod_0(-435364357) + SlowSessionName2 + Class439.smethod_0(-435352316));
					gClass5.fxorder_1 = null;
					ring.errorCounter++;
					break;
				}
			}
			if (OpenAll)
			{
				FXOrder fXOrder6 = new FXOrder();
				fXOrder6.Symbol = @class.string_2;
				fXOrder6.Volume = gClass5.double_2;
				fXOrder6.Side = Side3;
				fXOrder6.Type = ordType.MARKET;
				num14 = 0.0;
				if (SlowSession3.quoteConnectionType == SessionType.MT4)
				{
					num14 = 0.0;
				}
				fXOrder6.RequestedPrice = gClass5.double_26;
				if (fXOrder6.Side == ordSide.BUY)
				{
					fXOrder6.LimitPrice = gClass5.double_26 + num14;
				}
				else
				{
					fXOrder6.LimitPrice = gClass5.double_26 - num14;
				}
				fXOrder6.Comment = Comment3;
				fXOrder6.Slippage = 100.0;
				fXOrder6.CreationDate = DateTime.Now;
				gClass5.fxorder_2 = fXOrder6;
				if (gClass4.string_7 != string.Empty)
				{
					fXOrder6.Comment = gClass4.string_7;
				}
				if (!(SlowSession3.TradeSession as GInterface0).SendOrder(fXOrder6))
				{
					WriteLog(Class439.smethod_0(-435373624) + ring.label + Class439.smethod_0(-435364357) + SlowSessionName3 + Class439.smethod_0(-435352316));
					gClass5.fxorder_2 = null;
					ring.errorCounter++;
					break;
				}
			}
			WriteLog(Class439.smethod_0(-435373624) + ring.label + Class439.smethod_0(-435324227) + gClass5.string_17 + Class439.smethod_0(-435364259));
			break;
		}
	}

	private void method_7(Ring ring_0)
	{
	}

	public bool AllConnected()
	{
		if (SlowSession1 != null && SlowSession1.QuotesSession != null && SlowSession1.TradeSession != null)
		{
			if (SlowSession2 != null && SlowSession2.QuotesSession != null && SlowSession2.TradeSession != null)
			{
				if (SlowSession3 != null && SlowSession3.QuotesSession != null && SlowSession3.TradeSession != null)
				{
					if (singleSession)
					{
						if ((SlowSession1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED)
						{
							return (SlowSession2.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED;
						}
						return false;
					}
					if ((SlowSession1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession2.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession3.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession1.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession2.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
					{
						return (SlowSession3.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	public double GetTotalEquity()
	{
		double num = 0.0;
		if (SlowSession1 == SlowSession2 && SlowSession2 == SlowSession3 && SlowSession1.QuotesSession != null)
		{
			return (SlowSession1.QuotesSession as GInterface0).GetEquity();
		}
		if (SlowSession1.QuotesSession != null)
		{
			num = (SlowSession1.QuotesSession as GInterface0).GetEquity();
		}
		if (SlowSession1 != SlowSession2 && SlowSession2.QuotesSession != null)
		{
			num += (SlowSession2.QuotesSession as GInterface0).GetEquity();
		}
		if (SlowSession2 != SlowSession3 && SlowSession1 != SlowSession3 && SlowSession3.QuotesSession != null)
		{
			num += (SlowSession3.QuotesSession as GInterface0).GetEquity();
		}
		return num;
	}

	public string getEquityPerBroker()
	{
		if (SlowSession1 == SlowSession2 && SlowSession2 == SlowSession3 && SlowSession1.QuotesSession != null)
		{
			return (SlowSession1.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441));
		}
		if (SlowSession1 != null && SlowSession2 != null && SlowSession3 != null && SlowSession1.QuotesSession != null && SlowSession2.QuotesSession != null && SlowSession3.QuotesSession != null)
		{
			return (SlowSession1.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435388342) + (SlowSession2.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435388342) + (SlowSession3.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441));
		}
		return string.Empty;
	}

	public string getEquityPercentPerBroker()
	{
		if (SlowSession1 == SlowSession2 && SlowSession2 == SlowSession3 && SlowSession1.QuotesSession != null)
		{
			return Class439.smethod_0(-435330319);
		}
		double totalEquity = GetTotalEquity();
		if (SlowSession1 != null && SlowSession2 != null && SlowSession3 != null && SlowSession1.QuotesSession != null && SlowSession2.QuotesSession != null && SlowSession3.QuotesSession != null)
		{
			return (100.0 * (SlowSession1.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435388342) + (100.0 * (SlowSession2.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435388342) + (100.0 * (SlowSession3.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051));
		}
		return Class439.smethod_0(-435330356);
	}

	public double getCurrentPnL()
	{
		double num = PnL;
		try
		{
			if (OpenedDeals.Count > 0)
			{
				num += ((IEnumerable<GClass64>)OpenedDeals).Sum((Func<GClass64, double>)Class681.class681_0.method_4);
			}
		}
		catch
		{
		}
		return num;
	}

	private void method_8()
	{
		while (status == StrategyStatus.Running)
		{
			try
			{
				CalcProfits();
				CalcDeviations();
				method_2();
				method_5();
				method_3();
				CheckForCloseAllTime();
				method_4();
			}
			catch (Exception exception)
			{
				// Previously an unhandled exception here killed the worker thread while
				// 'status' stayed Running, so the UI showed the strategy as running when it
				// had actually stopped. Log and keep the loop alive instead.
				WriteLog("Worker loop error (strategy kept alive): " + exception.Message);
			}
			Thread.Sleep(2);
		}
	}
}
