using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using FXCommonObjects;
using Microsoft.Win32;

namespace DAAS.Strategies.Statistical;

public partial class StatisticalStrategy : GInterface3
{
	private sealed class Class670
	{
		public StatisticalPair statisticalPair_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == statisticalPair_0.Comment)
			{
				return fxorder_0.Symbol == statisticalPair_0.RealName1;
			}
			return false;
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == statisticalPair_0.Comment)
			{
				return fxorder_0.Symbol == statisticalPair_0.RealName2;
			}
			return false;
		}
	}

	private sealed class Class671
	{
		public FXOrder fxorder_0;

		internal bool method_0(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_1(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_2(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_3(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_4(StatisticalPair statisticalPair_0)
		{
			return statisticalPair_0.tempId1 == fxorder_0.ClientOrderId;
		}

		internal bool method_5(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_6(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_7(StatisticalPair statisticalPair_0)
		{
			return statisticalPair_0.tempId2 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class672
	{
		public StatisticalPair statisticalPair_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == statisticalPair_0.RealName1;
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name == statisticalPair_0.RealName2;
		}

		internal bool method_2(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == statisticalPair_0.Comment)
			{
				return fxorder_0.Symbol == statisticalPair_0.RealName1;
			}
			return false;
		}

		internal bool method_3(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == statisticalPair_0.Comment)
			{
				return fxorder_0.Symbol == statisticalPair_0.RealName2;
			}
			return false;
		}
	}

	[Serializable]
	private sealed class Class673
	{
		public static readonly Class673 class673_0 = new Class673();

		public static Predicate<GClass47> predicate_0;

		public static Predicate<GClass47> predicate_1;

		public static Func<FXOrder, double> func_0;

		public static Func<FXOrder, double> func_1;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name.Contains(Class439.smethod_0(-435412735));
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name.Contains(Class439.smethod_0(-435412735));
		}

		internal double method_2(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}

		internal double method_3(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}
	}

	private sealed class Class674
	{
		public FXOrder fxorder_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == fxorder_0.Symbol;
		}
	}

	private sealed class Class675
	{
		public StatisticalStrategy statisticalStrategy_0;

		public int int_0;

		public Predicate<FXOrder> predicate_0;

		public Predicate<FXOrder> predicate_1;

		internal bool method_0(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == statisticalStrategy_0.lstPairs[int_0].Comment)
			{
				return fxorder_0.Symbol == statisticalStrategy_0.lstPairs[int_0].RealName1;
			}
			return false;
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == statisticalStrategy_0.lstPairs[int_0].Comment)
			{
				return fxorder_0.Symbol == statisticalStrategy_0.lstPairs[int_0].RealName2;
			}
			return false;
		}
	}

	private sealed class Class676
	{
		public string string_0;

		public string string_1;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_0;
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name == string_1;
		}
	}

	private sealed class Class677
	{
		public StatisticalPair statisticalPair_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == statisticalPair_0.Comment)
			{
				return fxorder_0.Symbol == statisticalPair_0.RealName1;
			}
			return false;
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == statisticalPair_0.Comment)
			{
				return fxorder_0.Symbol == statisticalPair_0.RealName2;
			}
			return false;
		}
	}

	private List<PendingAlert> list_0;

	private double double_0;

	private bool bool_0;

	private bool bool_1 = true;

	private string string_0 = string.Empty;

	private StrategyStatus strategyStatus_0 = StrategyStatus.Stopped;

	private StrategyType strategyType_0 = StrategyType.Hedge;

	private int int_0;

	private int int_1;

	private bool bool_2;

	private CloseOptions closeOptions_0;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private bool bool_3;

	private bool bool_4;

	private GForm13 gform13_0;

	public FXSession FastSession;

	public FXSession SlowSession1;

	public FXSession SlowSession2;

	public List<FXOrder> lstOpenedOrders1;

	public List<FXOrder> lstOrdersSent1;

	public List<FXOrder> lstHistoryOrders1;

	public List<FXOrder> lstOpenedOrders2;

	public List<FXOrder> lstOrdersSent2;

	public List<FXOrder> lstHistoryOrders2;

	public List<string> ActivityLog;

	public List<string> MappingList1;

	public List<string> MappingList2;

	public List<StatisticalPair> lstPairs = new List<StatisticalPair>();

	public bool NewOrder;

	private DateTime dateTime_0 = DateTime.MinValue;

	private System.Timers.Timer timer_0;

	private string string_3 = string.Empty;

	private string string_4 = string.Empty;

	private string string_5 = string.Empty;

	private string string_6 = string.Empty;

	private string string_7 = string.Empty;

	private string string_8 = string.Empty;

	private int int_2;

	private int int_3;

	private TimeSpan timeSpan_0 = TimeSpan.Zero;

	private TimeSpan timeSpan_1 = TimeSpan.Zero;

	private TimeSpan timeSpan_2 = new TimeSpan(0, 21, 30, 0);

	private TimeSpan timeSpan_3 = new TimeSpan(0, 22, 30, 0);

	private int int_4;

	private int int_5;

	private int int_6;

	private bool bool_5;

	private bool bool_6;

	private bool bool_7 = true;

	private bool bool_8;

	private bool bool_9;

	private bool bool_10;

	private TimeSpan timeSpan_4 = new TimeSpan(0, 0, 0);

	private bool bool_11 = true;

	public bool useSlash1;

	public bool useSlash2;

	private DateTime dateTime_1 = DateTime.MinValue;

	private DateTime dateTime_2 = DateTime.MinValue;

	private Dictionary<string, double> dictionary_0 = new Dictionary<string, double>
	{
		{
			Class439.smethod_0(-435319328),
			0.1
		},
		{
			Class439.smethod_0(-435319298),
			0.1
		},
		{
			Class439.smethod_0(-435340743),
			1.0
		},
		{
			Class439.smethod_0(-435340790),
			5.0
		},
		{
			Class439.smethod_0(-435319307),
			0.1
		},
		{
			Class439.smethod_0(-435340675),
			1.0
		},
		{
			Class439.smethod_0(-435319359),
			0.1
		}
	};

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

	public int NewsAction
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

	public bool reverseOpen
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

	public string suffix1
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

	public string suffix2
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

	public string Mapping1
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

	public string Mapping2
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

	public string HistoryFilesPath1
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

	public string HistoryFilesPath2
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

	public int UTCOffset1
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

	public int UTCOffset2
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

	public TimeSpan CloseTimeS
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

	public TimeSpan CloseTimeF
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

	public int MinOrdLifetime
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

	public int TradePause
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

	public int PauseBtwOpenOrders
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

	public bool CloseOnMonday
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

	public bool CloseOnTuesday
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

	public bool CloseOnWednesday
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

	public bool CloseOnThursday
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

	public bool CloseOnFriday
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

	public bool CloseOnSaturday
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

	public TimeSpan CloseTime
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

	public bool recalculateSecondLot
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

	public StatisticalStrategy(List<PendingAlert> _pendingAlerts)
	{
		pendingAlerts = _pendingAlerts;
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		ActivityLog = new List<string>();
		label = Class439.smethod_0(-435319332) + Guid.NewGuid().ToString();
		TimeSpan timeSpan = DateTime.Now - DateTime.UtcNow;
		CloseTime = new TimeSpan(0, 20, 30, 0) + timeSpan;
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
	}

	public StatisticalStrategy(StatisticalStrategy srcStrategy)
	{
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		lstPairs = new List<StatisticalPair>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		ActivityLog = new List<string>();
		PropertyInfo[] properties = typeof(StatisticalStrategy).GetProperties();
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
			label = Class439.smethod_0(-435366463) + Guid.NewGuid().ToString();
		}
		for (int j = 0; j < srcStrategy.lstPairs.Count; j++)
		{
			lstPairs.Add(new StatisticalPair(srcStrategy.lstPairs[j]));
		}
		CreateMappingList(MappingList1, Mapping1);
		CreateMappingList(MappingList2, Mapping2);
		pendingAlerts = srcStrategy.pendingAlerts;
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
	}

	public void WriteLog(string LogRecord)
	{
		int num = 0;
		while (num < 4)
		{
			num++;
			try
			{
				string text = DateTime.Now.ToString(Class439.smethod_0(-435387385));
				if (num > 1)
				{
					text += string.Format(Class439.smethod_0(-435369706), num);
				}
				ActivityLog.Insert(0, text + Class439.smethod_0(-435406247) + LogRecord);
				break;
			}
			catch (Exception)
			{
				Thread.Sleep(1);
			}
		}
	}

	public double CalcLot(double lot1, string Symbol1, string Symbol2)
	{
		double result = lot1;
		try
		{
			double num = dictionary_0[Symbol1];
			double num2 = dictionary_0[Symbol2];
			result = lot1 * num / num2;
		}
		catch
		{
		}
		return result;
	}

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (ActivityLog.Count > 1000)
		{
			Task.Factory.StartNew(method_10);
		}
		CheckForOrphanOrders();
	}

	public void ApplySymbolTemplate()
	{
		GForm50 gForm = new GForm50(Class439.smethod_0(-435319389));
		if (gForm.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] array = File.ReadAllLines(Class439.smethod_0(-435319417) + gForm.string_0, Encoding.ASCII);
		foreach (string text in array)
		{
			if (!text.Trim().StartsWith(Class439.smethod_0(-435319432)))
			{
				StatisticalPair statisticalPair = new StatisticalPair();
				statisticalPair.ReadFromString(text);
				lstPairs.Add(statisticalPair);
			}
		}
	}

	public void saveToRegistry(string path)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(path);
		PropertyInfo[] properties = typeof(StatisticalStrategy).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object obj = propertyInfo.GetValue(this);
			if (propertyInfo.PropertyType == typeof(string) && obj == null)
			{
				obj = string.Empty;
			}
			registryKey.SetValue(propertyInfo.Name, obj);
		}
		method_2(path);
		method_0(path);
		GClass30.smethod_12(label, ActivityLog, Class439.smethod_0(-435360175), bool_0: false);
	}

	public void loadFromRegistry(string path)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(path);
		PropertyInfo[] properties = typeof(StatisticalStrategy).GetProperties();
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
		method_3(path);
		method_1(path);
		CreateMappingList(MappingList1, Mapping1);
		CreateMappingList(MappingList2, Mapping2);
		GClass30.smethod_13(label, ActivityLog, Class439.smethod_0(-435360175));
	}

	private void method_0(string string_9)
	{
		string text = Class439.smethod_0(-435319477) + label;
		Directory.CreateDirectory(text);
		for (int i = 0; i < lstPairs.Count; i++)
		{
			lstPairs[i].method_0(string_9 + Class439.smethod_0(-435319462) + i);
			lstPairs[i].history1.SaveBarsToFile(text + Class439.smethod_0(-435380371) + lstPairs[i].Name1 + Class439.smethod_0(-435319511));
			lstPairs[i].history2.SaveBarsToFile(text + Class439.smethod_0(-435380371) + lstPairs[i].Name2 + Class439.smethod_0(-435319511));
		}
	}

	private void method_1(string string_9)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_9 + Class439.smethod_0(-435326912));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				StatisticalPair statisticalPair = new StatisticalPair();
				statisticalPair.method_2(string_9 + Class439.smethod_0(-435326941) + subKeyNames[i]);
				lstPairs.Add(statisticalPair);
				string text = Class439.smethod_0(-435319477) + label;
				lstPairs[i].history1.LoadBarsFromFile(text + Class439.smethod_0(-435380371) + lstPairs[i].Name1 + Class439.smethod_0(-435319511));
				lstPairs[i].history2.LoadBarsFromFile(text + Class439.smethod_0(-435380371) + lstPairs[i].Name2 + Class439.smethod_0(-435319511));
				lstPairs[i].history1.symbolName = lstPairs[i].Name1;
				lstPairs[i].history2.symbolName = lstPairs[i].Name2;
			}
		}
	}

	private void method_2(string string_9)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_9 + Class439.smethod_0(-435369556), throwOnMissingSubKey: false);
			currentUser.DeleteSubKeyTree(string_9 + Class439.smethod_0(-435369583), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			return;
		}
		for (int i = 0; i < lstOpenedOrders1.Count; i++)
		{
			lstOpenedOrders1[i].WriteToRegistry(string_9 + Class439.smethod_0(-435369632) + i);
		}
		for (int j = 0; j < lstOpenedOrders2.Count; j++)
		{
			lstOpenedOrders2[j].WriteToRegistry(string_9 + Class439.smethod_0(-435369684) + j);
		}
	}

	private void method_3(string string_9)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.OpenSubKey(string_9 + Class439.smethod_0(-435369556));
		if (registryKey == null)
		{
			return;
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		for (int i = 0; i < subKeyNames.Count(); i++)
		{
			FXOrder fXOrder = new FXOrder();
			fXOrder.LoadFromRegistry(string_9 + Class439.smethod_0(-435369674) + subKeyNames[i]);
			fXOrder.ClientOrderId = string.Empty;
			lstOpenedOrders1.Add(fXOrder);
		}
		registryKey = currentUser.OpenSubKey(string_9 + Class439.smethod_0(-435369583));
		if (registryKey != null)
		{
			subKeyNames = registryKey.GetSubKeyNames();
			for (int j = 0; j < subKeyNames.Count(); j++)
			{
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.LoadFromRegistry(string_9 + Class439.smethod_0(-435369722) + subKeyNames[j]);
				lstOpenedOrders2.Add(fXOrder2);
			}
		}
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
		}
		RefreshAutoMapping();
	}

	public void editParameters(List<object> arbStrategies, List<FXSession> SessionsList, string Permissions, GClass57 pGlobalTranslater)
	{
		if (gform13_0 == null)
		{
			gform13_0 = new GForm13(this, SessionsList, pGlobalTranslater);
			if (Permissions[15] == '1')
			{
				gform13_0.Icon = Class492.smethod_3();
			}
			if (Permissions[21] == '1')
			{
				gform13_0.Icon = Class492.smethod_12();
			}
			if (Permissions[24] == '1')
			{
				gform13_0.Icon = Class492.smethod_10();
			}
			gform13_0.FormClosed += gform13_0_FormClosed;
			gform13_0.Show();
		}
		else
		{
			if (gform13_0.WindowState == FormWindowState.Minimized)
			{
				gform13_0.WindowState = FormWindowState.Normal;
			}
			gform13_0.BringToFront();
		}
	}

	private void gform13_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform13_0 = null;
	}

	public void showStatistics()
	{
		throw new NotImplementedException();
	}

	public string connectionsInfo()
	{
		return SlowSessionName1 + Class439.smethod_0(-435369519) + SlowSessionName2;
	}

	public int ordersCount()
	{
		return lstOpenedOrders1.Count + lstOpenedOrders2.Count;
	}

	public bool ProcessOrder(FXSession session, FXOrder order)
	{
		Class671 @class = new Class671();
		@class.fxorder_0 = order;
		if (session != SlowSession1 && session != SlowSession2)
		{
			return false;
		}
		FXOrder fXOrder = null;
		FXOrder fXOrder2 = null;
		StatisticalPair statisticalPair = null;
		List<FXOrder> list = null;
		List<FXOrder> list2 = null;
		bool flag = false;
		bool flag2 = false;
		if (session == SlowSession1)
		{
			flag = true;
		}
		if (session == SlowSession2)
		{
			flag2 = true;
		}
		if (SlowSession1 == SlowSession2)
		{
			flag = lstOrdersSent1.Exists(@class.method_0);
			flag2 = lstOrdersSent2.Exists(@class.method_1);
		}
		if (flag)
		{
			fXOrder = lstOrdersSent1.FirstOrDefault(@class.method_2);
			fXOrder2 = lstOpenedOrders1.FirstOrDefault(@class.method_3);
			statisticalPair = lstPairs.FirstOrDefault(@class.method_4);
			list = lstOpenedOrders1;
			list2 = lstHistoryOrders1;
		}
		else if (flag2)
		{
			fXOrder = lstOrdersSent2.FirstOrDefault(@class.method_5);
			fXOrder2 = lstOpenedOrders2.FirstOrDefault(@class.method_6);
			statisticalPair = lstPairs.FirstOrDefault(@class.method_7);
			list = lstOpenedOrders2;
			list2 = lstHistoryOrders2;
		}
		if (fXOrder == null)
		{
			return false;
		}
		if (@class.fxorder_0.Status != ordStatus.OPENED && @class.fxorder_0.Status != ordStatus.PARTIALY_FILLED)
		{
			if (statisticalPair != null)
			{
				if (flag)
				{
					statisticalPair.ProcessingOrder1 = false;
					statisticalPair.tempId1 = string.Empty;
				}
				else
				{
					statisticalPair.ProcessingOrder2 = false;
					statisticalPair.tempId2 = string.Empty;
				}
			}
			if (statisticalPair != null && fXOrder2 != null && fXOrder2.Manual)
			{
				if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
				{
					errorCounter++;
					fXOrder2.ClientOrderId = string.Empty;
					fXOrder2.Manual = false;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
					return true;
				}
				errorCounter = 0;
				int executionTimeClose = (int)(DateTime.Now - fXOrder2.TimeSent).TotalMilliseconds;
				fXOrder2.ExecutionTimeClose = executionTimeClose;
				fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
				fXOrder2.CloseDate = DateTime.Now;
				fXOrder2.Profit = @class.fxorder_0.Profit;
				WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder2.Symbol + Class439.smethod_0(-435355217) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435364624) + fXOrder2.ExecutionTimeClose + Class439.smethod_0(-435364642));
				if (@class.fxorder_0.Profit != 0.0)
				{
					PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
				}
				else
				{
					fXOrder2.smethod_5(session, 1.0);
					PnL += fXOrder2.Profit;
				}
				list2.Add(fXOrder2);
				list.Remove(fXOrder2);
				NewOrder = true;
				return true;
			}
			if (statisticalPair != null && fXOrder2 == null && fXOrder != null && fXOrder.Manual)
			{
				if (@class.fxorder_0.Status != ordStatus.CANCELED && @class.fxorder_0.Status != ordStatus.REJECTED)
				{
					errorCounter = 0;
					int executionTimeOpen = 0;
					int slippageOpen = 0;
					if (fXOrder != null)
					{
						slippageOpen = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -statisticalPair.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -statisticalPair.Digits))));
						executionTimeOpen = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
					}
					@class.fxorder_0.SlippageOpen = slippageOpen;
					@class.fxorder_0.ExecutionTimeOpen = executionTimeOpen;
					@class.fxorder_0.Comment = statisticalPair.Comment;
					@class.fxorder_0.LockOrderId = Class439.smethod_0(-435416498);
					if (@class.fxorder_0.FilledQty > 0.0)
					{
						@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
					}
					@class.fxorder_0.CreationDate = DateTime.Now;
					list.Add(@class.fxorder_0);
					@class.fxorder_0.ClientOrderId = string.Empty;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_0.Symbol + Class439.smethod_0(-435319494) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen + Class439.smethod_0(-435364789));
					return true;
				}
				WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
				return true;
			}
			if (statisticalPair != null)
			{
				if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
				{
					errorCounter++;
					if (fXOrder2 == null && fXOrder != null)
					{
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
					}
					if (fXOrder2 != null)
					{
						fXOrder2.errorCounter++;
						fXOrder2.ClientOrderId = string.Empty;
						fXOrder2.Manual = false;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
					}
					return true;
				}
				if (@class.fxorder_0.Status == ordStatus.FILLED && fXOrder2 != null)
				{
					errorCounter = 0;
					int executionTimeClose2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
					fXOrder2.ExecutionTimeClose = executionTimeClose2;
					int slippageClose = 0;
					if (statisticalPair != null)
					{
						slippageClose = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -statisticalPair.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -statisticalPair.Digits))));
					}
					fXOrder2.SlippageClose = slippageClose;
					fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
					fXOrder2.CloseDate = DateTime.Now;
					fXOrder2.Profit = @class.fxorder_0.Profit;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder2.Symbol + Class439.smethod_0(-435355217) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + statisticalPair.Digits) + Class439.smethod_0(-435363918) + fXOrder2.ExecutionTimeClose + Class439.smethod_0(-435363943) + slippageClose + Class439.smethod_0(-435364789));
					if (@class.fxorder_0.Profit != 0.0)
					{
						PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
					}
					else
					{
						fXOrder2.smethod_5(session, 1.0);
						fXOrder2.smethod_6(session, 0.0);
						PnL += fXOrder2.Profit;
					}
					list2.Add(fXOrder2);
					list.Remove(fXOrder2);
					return true;
				}
				if ((@class.fxorder_0.Status == ordStatus.FILLED || (@class.fxorder_0.Status == ordStatus.CANCELED && @class.fxorder_0.FilledQty > 0.0)) && fXOrder2 == null)
				{
					errorCounter = 0;
					int slippageOpen2 = 0;
					if (fXOrder != null)
					{
						int executionTimeOpen2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
						@class.fxorder_0.ExecutionTimeOpen = executionTimeOpen2;
						slippageOpen2 = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -statisticalPair.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -statisticalPair.Digits))));
					}
					@class.fxorder_0.SlippageOpen = slippageOpen2;
					@class.fxorder_0.Comment = statisticalPair.Comment;
					if (@class.fxorder_0.FilledQty > 0.0)
					{
						@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
					}
					@class.fxorder_0.CreationDate = DateTime.Now;
					@class.fxorder_0.ClientOrderId = string.Empty;
					list.Add(@class.fxorder_0);
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364109) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen2 + Class439.smethod_0(-435364789));
					NewOrder = true;
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public void ProcessTick(FXSession session, GClass47 Symbol)
	{
		if (session != SlowSession1 && session != SlowSession2)
		{
			return;
		}
		AutoMapTick();
		for (int i = 0; i < lstPairs.Count; i++)
		{
			if (session == SlowSession1 && Symbol.Name == lstPairs[i].RealName1)
			{
				if (Symbol.double_4 > lstPairs[i].history1.bars[0].high)
				{
					lstPairs[i].history1.bars[0].high = Symbol.double_4;
				}
				if (Symbol.double_4 < lstPairs[i].history1.bars[0].low)
				{
					lstPairs[i].history1.bars[0].low = Symbol.double_4;
				}
				lstPairs[i].history1.bars[0].close = Symbol.double_4;
				if (lstPairs[i].history1.bars[0].open == 0.0)
				{
					lstPairs[i].history1.bars[0].open = Symbol.double_4;
				}
				if (lstPairs[i].history1.bars[0].time.Hour != DateTime.Now.Hour)
				{
					for (int num = lstPairs[i].history1.bars.Count - 1; num > 0; num--)
					{
						lstPairs[i].history1.bars[num].Copy(lstPairs[i].history1.bars[num - 1]);
					}
					lstPairs[i].history1.bars[0].open = Symbol.double_4;
					lstPairs[i].history1.bars[0].high = Symbol.double_4;
					lstPairs[i].history1.bars[0].low = Symbol.double_4;
					lstPairs[i].history1.bars[0].close = Symbol.double_4;
					lstPairs[i].history1.bars[0].time = DateTime.Now.Date + new TimeSpan(DateTime.Now.Hour, 0, 0);
					lstPairs[i].NewBar1 = true;
				}
				lstPairs[i].CurrBid1 = Symbol.double_4;
				lstPairs[i].CurrAsk1 = Symbol.double_5;
				double num2 = Math.Pow(10.0, -lstPairs[i].Digits);
				lstPairs[i].CurrSpreadSlow1 = (Symbol.double_5 - Symbol.double_4) / num2;
			}
			if (session != SlowSession2 || !(Symbol.Name == lstPairs[i].RealName2))
			{
				continue;
			}
			if (Symbol.double_4 > lstPairs[i].history2.bars[0].high)
			{
				lstPairs[i].history2.bars[0].high = Symbol.double_4;
			}
			if (Symbol.double_4 < lstPairs[i].history2.bars[0].low)
			{
				lstPairs[i].history2.bars[0].low = Symbol.double_4;
			}
			lstPairs[i].history2.bars[0].close = Symbol.double_4;
			if (lstPairs[i].history2.bars[0].open == 0.0)
			{
				lstPairs[i].history2.bars[0].open = Symbol.double_4;
			}
			if (lstPairs[i].history2.bars[0].time.Hour != DateTime.Now.Hour)
			{
				for (int num3 = lstPairs[i].history2.bars.Count - 1; num3 > 0; num3--)
				{
					lstPairs[i].history2.bars[num3].Copy(lstPairs[i].history2.bars[num3 - 1]);
				}
				lstPairs[i].history2.bars[0].open = Symbol.double_4;
				lstPairs[i].history2.bars[0].high = Symbol.double_4;
				lstPairs[i].history2.bars[0].low = Symbol.double_4;
				lstPairs[i].history2.bars[0].close = Symbol.double_4;
				lstPairs[i].history2.bars[0].time = DateTime.Now.Date + new TimeSpan(DateTime.Now.Hour, 0, 0);
				lstPairs[i].NewBar2 = true;
			}
			lstPairs[i].CurrBid2 = Symbol.double_4;
			lstPairs[i].CurrAsk2 = Symbol.double_5;
			double num4 = Math.Pow(10.0, -lstPairs[i].Digits);
			lstPairs[i].CurrSpreadSlow2 = (Symbol.double_5 - Symbol.double_4) / num4;
		}
	}

	private void method_4(string string_9, bool bool_12)
	{
		if (bool_12)
		{
			WriteLog(string_9);
		}
		else
		{
			MessageBox.Show(string_9);
		}
	}

	public bool CheckSetup(bool silent)
	{
		if (SlowSession1 != null && SlowSession2 != null)
		{
			RefreshAutoMapping();
			int num = 0;
			while (true)
			{
				if (num < lstPairs.Count)
				{
					Class676 @class = new Class676();
					if (lstPairs[num].Enabled)
					{
						@class.string_0 = GetNameForInstrument(lstPairs[num].Name1, suffix1, MappingList1, useSlash1);
						if ((SlowSession1.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_0) == null)
						{
							method_4(Class439.smethod_0(-435319558) + @class.string_0 + Class439.smethod_0(-435319564) + SlowSession1.SessionName + Class439.smethod_0(-435319596), silent);
							return false;
						}
						@class.string_1 = GetNameForInstrument(lstPairs[num].Name2, suffix2, MappingList2, useSlash2);
						if ((SlowSession2.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_1) == null)
						{
							method_4(Class439.smethod_0(-435319558) + @class.string_1 + Class439.smethod_0(-435319564) + SlowSession2.SessionName + Class439.smethod_0(-435319596), silent);
							return false;
						}
						int num2 = lstPairs[num].CorrelationPeriod + lstPairs[num].MAPeriod + 1;
						bool flag = false;
						if (lstPairs[num].history1.bars.Count < num2)
						{
							flag = true;
						}
						if (lstPairs[num].history2.bars.Count < num2)
						{
							flag = true;
						}
						if (lstPairs[num].history1.bars.Count > 0 && (DateTime.Now - lstPairs[num].history1.bars[0].time).TotalMinutes > 120.0)
						{
							flag = true;
						}
						if (lstPairs[num].history2.bars.Count > 0 && (DateTime.Now - lstPairs[num].history2.bars[0].time).TotalMinutes > 120.0)
						{
							flag = true;
						}
						if (flag)
						{
							WriteLog(Class439.smethod_0(-435319699) + lstPairs[num].Name1 + Class439.smethod_0(-435369519) + lstPairs[num].Name2 + Class439.smethod_0(-435319730));
							Cursor.Current = Cursors.WaitCursor;
							if (HistoryFilesPath1 != string.Empty)
							{
								if (!lstPairs[num].history1.LoadBarsFromFile(HistoryFilesPath1 + Class439.smethod_0(-435380371) + lstPairs[num].Name1 + Class439.smethod_0(-435319511), UTCOffset1))
								{
									method_4(Class439.smethod_0(-435319739) + label + Class439.smethod_0(-435319762) + lstPairs[num].Name1, silent);
									return false;
								}
							}
							else if (!lstPairs[num].history1.loadBarsFromServer(lstPairs[num].Name1))
							{
								Cursor.Current = Cursors.Default;
								method_4(Class439.smethod_0(-435319739) + label + Class439.smethod_0(-435319783) + lstPairs[num].Name1, silent);
								return false;
							}
							if (HistoryFilesPath2 != string.Empty)
							{
								if (!lstPairs[num].history2.LoadBarsFromFile(HistoryFilesPath2 + Class439.smethod_0(-435380371) + lstPairs[num].Name2 + Class439.smethod_0(-435319511), UTCOffset2))
								{
									method_4(Class439.smethod_0(-435319739) + label + Class439.smethod_0(-435319762) + lstPairs[num].Name2, silent);
									return false;
								}
							}
							else if (!lstPairs[num].history2.loadBarsFromServer(lstPairs[num].Name2))
							{
								break;
							}
							lstPairs[num].history1.symbolName = lstPairs[num].Name1;
							lstPairs[num].history2.symbolName = lstPairs[num].Name2;
							Cursor.Current = Cursors.Default;
						}
					}
					num++;
					continue;
				}
				return true;
			}
			Cursor.Current = Cursors.Default;
			method_4(Class439.smethod_0(-435319739) + label + Class439.smethod_0(-435319783) + lstPairs[num].Name2, silent);
			return false;
		}
		return false;
	}

	public void start()
	{
		if (!CheckSetup(silent: true))
		{
			return;
		}
		status = StrategyStatus.Running;
		WriteLog(Class439.smethod_0(-435370479));
		if (timer_0 != null)
		{
			timer_0.Enabled = true;
		}
		lstOrdersSent1.Clear();
		lstOrdersSent2.Clear();
		dateTime_1 = DateTime.MinValue;
		dateTime_2 = DateTime.MinValue;
		useSlash1 = SlowSession1 != null && SlowSession1.QuotesSession != null && (SlowSession1.QuotesSession as GInterface0).SymbolsList.Exists(Class673.class673_0.method_0);
		useSlash2 = SlowSession2 != null && SlowSession2.QuotesSession != null && (SlowSession2.QuotesSession as GInterface0).SymbolsList.Exists(Class673.class673_0.method_1);
		RefreshAutoMapping();
		foreach (StatisticalPair lstPair in lstPairs)
		{
			lstPair.InitArrays();
			lstPair.RealName1 = GetNameForInstrument(lstPair.Name1, suffix1, MappingList1, useSlash1);
			lstPair.RealName2 = GetNameForInstrument(lstPair.Name2, suffix2, MappingList2, useSlash2);
			lstPair.ProcessingOrder1 = false;
			lstPair.ProcessingOrder2 = false;
		}
		new Thread(method_11).Start();
	}

	public void stop()
	{
		status = StrategyStatus.Stopped;
		WriteLog(Class439.smethod_0(-435369476));
		if (timer_0 != null)
		{
			timer_0.Enabled = false;
		}
		foreach (StatisticalPair lstPair in lstPairs)
		{
			lstPair.DeinitArrays();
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

	public bool AllConnected()
	{
		if (SlowSession1 != null && SlowSession1.QuotesSession != null && SlowSession1.TradeSession != null)
		{
			if (SlowSession2 != null && SlowSession2.QuotesSession != null && SlowSession2.TradeSession != null)
			{
				if ((SlowSession1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession2.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession1.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
				{
					return (SlowSession2.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private void method_5()
	{
		Class675 @class = new Class675();
		@class.statisticalStrategy_0 = this;
		string empty = string.Empty;
		ordSide side = ordSide.BUY;
		ordSide side2 = ordSide.SELL;
		if (enabled)
		{
			CheckForOrphanOrders();
		}
		@class.int_0 = 0;
		while (@class.int_0 < lstPairs.Count)
		{
			if (lstPairs[@class.int_0].Enabled && lstPairs[@class.int_0].history1.bars.Count >= lstPairs[@class.int_0].CorrelationPeriod && lstPairs[@class.int_0].history2.bars.Count >= lstPairs[@class.int_0].CorrelationPeriod && enabled && AllConnected())
			{
				method_7(lstPairs[@class.int_0]);
				method_8(lstPairs[@class.int_0]);
				CheckForCloseAll(lstPairs[@class.int_0]);
				method_6(lstPairs[@class.int_0]);
				empty = string.Empty;
				if (lstPairs[@class.int_0].CheckForArfitrage(ref empty, ref side, ref side2))
				{
					if (!AllConnected() || !lstPairs[@class.int_0].Enabled || lstPairs[@class.int_0].CloseAll || lstPairs[@class.int_0].Comment == string.Empty || (lstPairs[@class.int_0].MaxSpreadSlow1 >= 0.0 && !(lstPairs[@class.int_0].CurrSpreadSlow1 <= lstPairs[@class.int_0].MaxSpreadSlow1)) || (lstPairs[@class.int_0].MaxSpreadSlow2 >= 0.0 && !(lstPairs[@class.int_0].CurrSpreadSlow2 <= lstPairs[@class.int_0].MaxSpreadSlow2)) || (TradePause > 0 && !((DateTime.Now - dateTime_1).TotalSeconds >= (double)TradePause)) || (TradePause > 0 && !((DateTime.Now - dateTime_2).TotalSeconds >= (double)TradePause)) || (SlowSession1.AllowedTradeInterval > 0 && !((DateTime.Now - dateTime_1).TotalSeconds >= (double)SlowSession1.AllowedTradeInterval)) || (SlowSession2.AllowedTradeInterval > 0 && !((DateTime.Now - dateTime_2).TotalSeconds >= (double)SlowSession2.AllowedTradeInterval)) || lstPairs[@class.int_0].tempId1 != string.Empty || lstPairs[@class.int_0].tempId2 != string.Empty || lstOpenedOrders1.Exists(@class.method_0) || lstOpenedOrders2.Exists(@class.method_1) || status != 0 || !IsTradingPeriod(TimeToStartTrade, TimeToStopTrade) || (UseNewsFilter && ((NewsAction == 0 && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(lstPairs[@class.int_0].Name1) && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(lstPairs[@class.int_0].Name2)) || (NewsAction == 1 && ((Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(lstPairs[@class.int_0].Name1) || (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(lstPairs[@class.int_0].Name2))))) || (lstPairs[@class.int_0].initialSide != Class439.smethod_0(-435340194) && ((side == ordSide.BUY && lstPairs[@class.int_0].initialSide != InitialDirection.BuyOn1.ToString()) || (side == ordSide.SELL && lstPairs[@class.int_0].initialSide != InitialDirection.SellOn1.ToString()))))
					{
						break;
					}
					string logRecord = Class439.smethod_0(-435373624) + lstPairs[@class.int_0].GetDescription() + Class439.smethod_0(-435318798) + lstPairs[@class.int_0].CurrSpreadSlow1.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + lstPairs[@class.int_0].CurrSpreadSlow1.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435318870) + lstPairs[@class.int_0].CurrBid1.ToString(Class439.smethod_0(-435318854)) + Class439.smethod_0(-435412735) + lstPairs[@class.int_0].CurrBid1.ToString(Class439.smethod_0(-435318854)) + Class439.smethod_0(-435318860) + lstPairs[@class.int_0].CurrAsk1.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + lstPairs[@class.int_0].CurrAsk2.ToString(Class439.smethod_0(-435410649)) + empty;
					WriteLog(logRecord);
					if (reverseOpen)
					{
						ordSide num = side;
						side = side2;
						side2 = num;
					}
					OpenOrders(lstPairs[@class.int_0], manual: false, side, side2);
				}
				else if (empty != string.Empty)
				{
					WriteLog(empty);
				}
			}
			@class.int_0++;
		}
	}

	private void method_6(StatisticalPair statisticalPair_0)
	{
		Class672 @class = new Class672();
		@class.statisticalPair_0 = statisticalPair_0;
		try
		{
			GClass47 gClass = (SlowSession1.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_0);
			if (gClass == null)
			{
				return;
			}
			GClass47 gClass2 = (SlowSession2.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_1);
			if (gClass2 == null || gClass.double_4 < 1E-10 || gClass.double_5 < 1E-10 || gClass2.double_4 < 1E-10 || !(gClass2.double_5 >= 1E-10))
			{
				return;
			}
			FXOrder fXOrder = lstOpenedOrders1.FirstOrDefault(@class.method_2);
			FXOrder fXOrder2 = lstOpenedOrders2.FirstOrDefault(@class.method_3);
			if (fXOrder == null || fXOrder2 == null)
			{
				return;
			}
			bool flag = @class.statisticalPair_0.CurrBasketStop != 0.0 && @class.statisticalPair_0.CurrBasketProfit > -100000.0 && @class.statisticalPair_0.CurrBasketProfit < @class.statisticalPair_0.CurrBasketStop;
			bool flag2 = @class.statisticalPair_0.TakeProfit != 0.0 && @class.statisticalPair_0.CurrBasketProfit > @class.statisticalPair_0.TakeProfit;
			bool flag3 = @class.statisticalPair_0.OrderLifeTime > 0 && (DateTime.Now - fXOrder.CreationDate).TotalMinutes >= (double)@class.statisticalPair_0.OrderLifeTime;
			if (flag || flag2 || flag3)
			{
				if (method_9(@class.statisticalPair_0))
				{
					string text = Class439.smethod_0(-435318907) + @class.statisticalPair_0.GetDescription();
					string text2 = string.Empty;
					if (flag3)
					{
						text2 = text2 + text + Class439.smethod_0(-435318892);
					}
					if (flag)
					{
						text2 = text2 + text + Class439.smethod_0(-435318925) + @class.statisticalPair_0.CurrBasketStop.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435318973) + @class.statisticalPair_0.CurrBasketProfit.ToString(Class439.smethod_0(-435391441));
					}
					if (flag2)
					{
						text2 = text2 + text + Class439.smethod_0(-435318997) + @class.statisticalPair_0.TakeProfit.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435318973) + @class.statisticalPair_0.CurrBasketProfit.ToString(Class439.smethod_0(-435391441));
					}
					@class.statisticalPair_0.CloseAll = true;
					CheckForCloseAll(@class.statisticalPair_0);
					WriteLog(text2);
				}
			}
			else
			{
				_ = @class.statisticalPair_0.MinProfit;
				double num = @class.statisticalPair_0.TrailingStep;
				double stopLoss = @class.statisticalPair_0.StopLoss;
				_ = @class.statisticalPair_0.TakeProfit;
				if (@class.statisticalPair_0.TrailingUnits == Class439.smethod_0(-435355256))
				{
					num = (double)(int)@class.statisticalPair_0.CurrBasketProfit * num / 100.0;
				}
				if (stopLoss > 0.0 && @class.statisticalPair_0.CurrBasketStop == 0.0)
				{
					@class.statisticalPair_0.CurrBasketStop = 0.0 - stopLoss;
					WriteLog(Class439.smethod_0(-435318977) + @class.statisticalPair_0.GetDescription() + Class439.smethod_0(-435319023) + @class.statisticalPair_0.CurrBasketStop.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435319068) + @class.statisticalPair_0.CurrBasketProfit.ToString(Class439.smethod_0(-435391441)));
				}
				if (@class.statisticalPair_0.CurrBasketStop != 0.0 && num > 0.0 && @class.statisticalPair_0.CurrBasketProfit >= @class.statisticalPair_0.MinProfit && @class.statisticalPair_0.CurrBasketProfit > @class.statisticalPair_0.MaxBasketProfit && @class.statisticalPair_0.CurrBasketStop < @class.statisticalPair_0.CurrBasketProfit - num)
				{
					@class.statisticalPair_0.CurrBasketStop = @class.statisticalPair_0.CurrBasketProfit - num;
					@class.statisticalPair_0.MaxBasketProfit = @class.statisticalPair_0.CurrBasketProfit;
					WriteLog(Class439.smethod_0(-435319101) + @class.statisticalPair_0.GetDescription() + Class439.smethod_0(-435330858) + @class.statisticalPair_0.CurrBasketStop.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435319123) + @class.statisticalPair_0.CurrBasketProfit.ToString(Class439.smethod_0(-435391441)));
				}
			}
		}
		catch (Exception ex)
		{
			if (errorCounter < 10)
			{
				WriteLog(Class439.smethod_0(-435319162) + ex.Message);
			}
			errorCounter++;
		}
	}

	private void method_7(StatisticalPair statisticalPair_0)
	{
		Class670 @class = new Class670();
		@class.statisticalPair_0 = statisticalPair_0;
		FXOrder fXOrder = lstOpenedOrders1.FirstOrDefault(@class.method_0);
		FXOrder fXOrder2 = lstOpenedOrders2.FirstOrDefault(@class.method_1);
		if (fXOrder != null && fXOrder2 != null)
		{
			if (fXOrder.smethod_5(SlowSession1, 1.0) && fXOrder2.smethod_5(SlowSession2, 1.0))
			{
				@class.statisticalPair_0.CurrBasketProfit = fXOrder.Profit + fXOrder2.Profit;
			}
		}
		else
		{
			@class.statisticalPair_0.MaxBasketProfit = 0.0;
			@class.statisticalPair_0.CurrBasketProfit = 0.0;
			@class.statisticalPair_0.CurrBasketStop = 0.0;
		}
	}

	private void method_8(StatisticalPair statisticalPair_0)
	{
		if (closeOption == CloseOptions.Disabled || SlowSession1 == null || SlowSession2 == null || !AllConnected() || !method_9(statisticalPair_0) || statisticalPair_0.tempId1 != string.Empty || statisticalPair_0.tempId2 != string.Empty || !IsTradingPeriod(CloseTimeS, CloseTimeF) || (closeOption == CloseOptions.Profitable && statisticalPair_0.CurrBasketProfit <= 0.0))
		{
			return;
		}
		int num = 0;
		while (true)
		{
			if (num < lstPairs.Count)
			{
				if ((!(lstPairs[num].MaxSpreadSlow1 >= 0.0) || lstPairs[num].CurrSpreadSlow1 <= lstPairs[num].MaxSpreadSlow1) && (!(lstPairs[num].MaxSpreadSlow2 >= 0.0) || lstPairs[num].CurrSpreadSlow2 <= lstPairs[num].MaxSpreadSlow2))
				{
					num++;
					continue;
				}
				break;
			}
			WriteLog(Class439.smethod_0(-435319169) + statisticalPair_0.GetDescription() + Class439.smethod_0(-435319228));
			statisticalPair_0.CloseAll = true;
			CheckForCloseAll(statisticalPair_0);
			break;
		}
	}

	private bool method_9(StatisticalPair statisticalPair_0)
	{
		Class677 @class = new Class677();
		@class.statisticalPair_0 = statisticalPair_0;
		if (MinOrdLifetime == 0)
		{
			return true;
		}
		FXOrder fXOrder = lstOpenedOrders1.FirstOrDefault(@class.method_0);
		FXOrder fXOrder2 = lstOpenedOrders2.FirstOrDefault(@class.method_1);
		if (fXOrder != null && (DateTime.Now - fXOrder.CreationDate).TotalSeconds < (double)MinOrdLifetime)
		{
			return false;
		}
		if (fXOrder2 != null && (DateTime.Now - fXOrder2.CreationDate).TotalSeconds < (double)MinOrdLifetime)
		{
			return false;
		}
		return true;
	}

	public void CheckForOrphanOrders()
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		List<FXOrder> list = new List<FXOrder>();
		List<FXOrder> list2 = new List<FXOrder>();
		try
		{
			for (int i = 0; i < lstPairs.Count; i++)
			{
				if (lstPairs[i].ProcessingOrder1 || lstPairs[i].ProcessingOrder2 || lstPairs[i].tempId1 != string.Empty || lstPairs[i].tempId2 != string.Empty)
				{
					continue;
				}
				list.Clear();
				list2.Clear();
				if (lstOpenedOrders1.Count == 0 && lstOpenedOrders2.Count == 0)
				{
					continue;
				}
				foreach (FXOrder item in lstOpenedOrders1)
				{
					if (GClass86.smethod_2(item.Comment, lstPairs[i].Comment) && item.Symbol == lstPairs[i].RealName1)
					{
						list.Add(item);
					}
				}
				foreach (FXOrder item2 in lstOpenedOrders2)
				{
					if (GClass86.smethod_2(item2.Comment, lstPairs[i].Comment) && item2.Symbol == lstPairs[i].RealName2)
					{
						list2.Add(item2);
					}
				}
				if (list.Count == 1 && list2.Count == 0)
				{
					FXOrder fXOrder = list[0];
					bool flag = PauseBtwOpenOrders == 0 || (PauseBtwOpenOrders > 0 && (DateTime.Now - fXOrder.CreationDate).TotalMilliseconds > (double)((PauseBtwOpenOrders + 2) * 1000));
					if (!fXOrder.IsVirtual && fXOrder.LockOrderId != string.Empty && fXOrder.ClientOrderId == string.Empty && flag)
					{
						Math.Round(lstPairs[i].CurrAsk1, lstPairs[i].Digits);
						if (fXOrder.Side == ordSide.BUY)
						{
							Math.Round(lstPairs[i].CurrBid1, lstPairs[i].Digits);
						}
						WriteLog(Class439.smethod_0(-435370390) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435370464));
						fXOrder.Manual = true;
						fXOrder.Slippage = 100.0;
						CloseOrderByMarket(lstPairs[i], 0, fXOrder);
					}
				}
				if (list2.Count != 1 || list.Count != 0)
				{
					continue;
				}
				FXOrder fXOrder2 = list2[0];
				bool flag2 = PauseBtwOpenOrders == 0 || (PauseBtwOpenOrders > 0 && (DateTime.Now - fXOrder2.CreationDate).TotalMilliseconds > (double)((PauseBtwOpenOrders + 2) * 1000));
				if (!fXOrder2.IsVirtual && fXOrder2.LockOrderId != string.Empty && fXOrder2.ClientOrderId == string.Empty && flag2)
				{
					Math.Round(lstPairs[i].CurrAsk2, lstPairs[i].Digits);
					if (fXOrder2.Side == ordSide.BUY)
					{
						Math.Round(lstPairs[i].CurrBid2, lstPairs[i].Digits);
					}
					WriteLog(Class439.smethod_0(-435370390) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435370464));
					fXOrder2.Manual = true;
					fXOrder2.Slippage = 100.0;
					CloseOrderByMarket(lstPairs[i], 1, fXOrder2);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void OpenOrders(StatisticalPair pair, bool manual, ordSide side1 = ordSide.BUY, ordSide side2 = ordSide.SELL)
	{
		if (pair.ProcessingOrder1 || pair.ProcessingOrder2 || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		GClass47 symbolByName = (SlowSession1.QuotesSession as GInterface0).GetSymbolByName(pair.RealName1);
		GClass47 symbolByName2 = (SlowSession2.QuotesSession as GInterface0).GetSymbolByName(pair.RealName2);
		if (symbolByName != null && symbolByName2 != null)
		{
			if (!(symbolByName.double_4 < 1E-10) && !(symbolByName.double_5 < 1E-10) && !(symbolByName2.double_4 < 1E-10) && symbolByName2.double_5 >= 1E-10)
			{
				WriteLog(Class439.smethod_0(-435293789) + pair.GetDescription() + Class439.smethod_0(-435371746));
				FXOrder fXOrder = new FXOrder();
				fXOrder.Symbol = pair.RealName1;
				fXOrder.Volume = pair.Lots1;
				fXOrder.Side = side1;
				fXOrder.RequestedPrice = ((fXOrder.Side == ordSide.BUY) ? symbolByName.double_5 : symbolByName.double_4);
				fXOrder.Type = ordType.MARKET;
				fXOrder.Slippage = 100.0;
				fXOrder.CreationDate = DateTime.Now;
				pair.ProcessingOrder1 = true;
				dateTime_1 = DateTime.Now;
				fXOrder.Manual = manual;
				fXOrder.TimeSent = DateTime.Now;
				if (!(SlowSession1.TradeSession as GInterface0).SendOrder(fXOrder))
				{
					pair.ProcessingOrder1 = false;
					WriteLog(Class439.smethod_0(-435293822));
				}
				else
				{
					lstOrdersSent1.Add(fXOrder);
					pair.tempId1 = fXOrder.ClientOrderId;
				}
				if (PauseBtwOpenOrders > 0)
				{
					Thread.Sleep(PauseBtwOpenOrders * 1000);
				}
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.Symbol = pair.RealName2;
				fXOrder2.Volume = pair.Lots2;
				fXOrder2.Side = side2;
				fXOrder2.RequestedPrice = ((fXOrder2.Side == ordSide.BUY) ? symbolByName2.double_5 : symbolByName2.double_4);
				fXOrder2.Type = ordType.MARKET;
				fXOrder2.Slippage = 100.0;
				fXOrder2.CreationDate = DateTime.Now;
				pair.ProcessingOrder2 = true;
				dateTime_2 = DateTime.Now;
				fXOrder2.Manual = manual;
				fXOrder2.TimeSent = DateTime.Now;
				if (!(SlowSession2.TradeSession as GInterface0).SendOrder(fXOrder2))
				{
					pair.ProcessingOrder2 = false;
					WriteLog(Class439.smethod_0(-435293872));
				}
				else
				{
					lstOrdersSent2.Add(fXOrder2);
					pair.tempId2 = fXOrder2.ClientOrderId;
				}
			}
			else if (manual)
			{
				MessageBox.Show(Class439.smethod_0(-435293700));
			}
			else
			{
				WriteLog(Class439.smethod_0(-435293700));
			}
		}
		else if (manual)
		{
			MessageBox.Show(Class439.smethod_0(-435371601));
		}
		else
		{
			WriteLog(Class439.smethod_0(-435319259));
		}
	}

	public bool CloseOrderByMarket(StatisticalPair pair, int index, FXOrder OpenOrder)
	{
		Class674 @class = new Class674();
		@class.fxorder_0 = OpenOrder;
		FXSession fXSession = null;
		fXSession = ((index != 0) ? SlowSession2 : SlowSession1);
		if (@class.fxorder_0 == null)
		{
			return false;
		}
		if (fXSession == null)
		{
			return false;
		}
		if (fXSession.QuotesSession == null)
		{
			return false;
		}
		if ((fXSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (fXSession.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
		{
			GClass47 gClass = (fXSession.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_0);
			if (gClass == null)
			{
				return false;
			}
			FXOrder fXOrder = new FXOrder(@class.fxorder_0);
			fXOrder.ClientOrderId = Environment.TickCount + Class439.smethod_0(-435370217) + @class.fxorder_0.ExchangeOrderId;
			fXOrder.Status = ordStatus.PENDING;
			fXOrder.LimitPrice = 0.0;
			fXOrder.StopPrice = 0.0;
			fXOrder.TimeInForce = ordTimeInForce.GTC;
			fXOrder.Side = ((@class.fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
			fXOrder.Type = ordType.MARKET;
			fXOrder.Slippage = 100000.0;
			if (fXOrder.Side == ordSide.BUY)
			{
				fXOrder.RequestedPrice = gClass.double_5;
			}
			else
			{
				fXOrder.RequestedPrice = gClass.double_4;
			}
			fXOrder.CreationDate = DateTime.Now;
			if (gClass.string_7 != string.Empty)
			{
				fXOrder.Comment = gClass.string_7;
			}
			if (!(fXSession.TradeSession as GInterface0).CloseOrder(fXOrder))
			{
				@class.fxorder_0.ClientOrderId = string.Empty;
				@class.fxorder_0.errorCounter++;
				return false;
			}
			if (index == 0)
			{
				lstOrdersSent1.Add(fXOrder);
				pair.tempId1 = fXOrder.ClientOrderId;
				pair.ProcessingOrder1 = true;
			}
			else
			{
				lstOrdersSent2.Add(fXOrder);
				pair.tempId2 = fXOrder.ClientOrderId;
				pair.ProcessingOrder2 = true;
			}
			@class.fxorder_0.ClientOrderId = fXOrder.ClientOrderId;
			@class.fxorder_0.TimeSent = DateTime.Now;
			@class.fxorder_0.Manual = true;
			return true;
		}
		return false;
	}

	public string GetNameForInstrument(string name, string suffix, List<string> MappingList, bool useSlash)
	{
		if (name == string.Empty)
		{
			return string.Empty;
		}
		string result = name + suffix;
		if (useSlash && name.Length >= 6)
		{
			result = name.Substring(0, 3) + Class439.smethod_0(-435412735) + name.Substring(3, 3) + suffix;
		}
		int num = 0;
		string[] array;
		while (true)
		{
			if (num < MappingList.Count)
			{
				array = MappingList[num].Split('=');
				if (array.Length == 2 && array[0] == name)
				{
					break;
				}
				num++;
				continue;
			}
			return AutoSlowName(name, MappingList) ?? result;
		}
		return array[1];
	}

	public bool CheckForCloseAll(StatisticalPair pair)
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession2.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED)
		{
			if (!pair.CloseAll)
			{
				return false;
			}
			string nameForInstrument = GetNameForInstrument(pair.Name1, suffix1, MappingList1, useSlash1);
			string nameForInstrument2 = GetNameForInstrument(pair.Name2, suffix2, MappingList2, useSlash2);
			List<FXOrder> list = new List<FXOrder>();
			List<FXOrder> list2 = new List<FXOrder>();
			for (int i = 0; i < lstOpenedOrders1.Count; i++)
			{
				if (GClass86.smethod_2(lstOpenedOrders1[i].Comment, pair.Comment) && lstOpenedOrders1[i].Symbol == nameForInstrument)
				{
					list.Add(lstOpenedOrders1[i]);
				}
			}
			for (int j = 0; j < lstOpenedOrders2.Count; j++)
			{
				if (GClass86.smethod_2(lstOpenedOrders2[j].Comment, pair.Comment) && lstOpenedOrders2[j].Symbol == nameForInstrument2)
				{
					list2.Add(lstOpenedOrders2[j]);
				}
			}
			if (list.Count == 0 && list2.Count == 0)
			{
				pair.CloseAll = false;
				return false;
			}
			for (int k = 0; k < list.Count; k++)
			{
				if (!(list[k].ClientOrderId != string.Empty) || list[k].StopPrice != 0.0)
				{
					if (list[k].IsVirtual)
					{
						lstOpenedOrders1.Remove(list[k]);
						WriteLog(Class439.smethod_0(-435373624) + SlowSession1.SessionName + Class439.smethod_0(-435370259) + list[k].ToString() + Class439.smethod_0(-435370294));
					}
					else
					{
						CloseOrderByMarket(pair, 0, list[k]);
					}
				}
			}
			for (int l = 0; l < list2.Count; l++)
			{
				if (!(list2[l].ClientOrderId != string.Empty) || list2[l].StopPrice != 0.0)
				{
					if (list2[l].IsVirtual)
					{
						lstOpenedOrders2.Remove(list2[l]);
						WriteLog(Class439.smethod_0(-435373624) + SlowSession2.SessionName + Class439.smethod_0(-435370259) + list2[l].ToString() + Class439.smethod_0(-435370294));
					}
					else
					{
						CloseOrderByMarket(pair, 1, list2[l]);
					}
				}
			}
			return true;
		}
		return false;
	}

	public void CreateMappingList(List<string> MappingList, string Mapping)
	{
		MappingList.Clear();
		string[] array = Mapping.Replace(';', '\n').Split('\n');
		for (int i = 0; i < array.Count(); i++)
		{
			MappingList.Add(array[i]);
		}
	}

	public double GetTotalEquity()
	{
		if (SlowSession1 == SlowSession2 && SlowSession1.QuotesSession != null)
		{
			return (SlowSession1.QuotesSession as GInterface0).GetEquity();
		}
		if (SlowSession1 != null && SlowSession2 != null && SlowSession1.QuotesSession != null && SlowSession2.QuotesSession != null)
		{
			return (SlowSession1.QuotesSession as GInterface0).GetEquity() + (SlowSession2.QuotesSession as GInterface0).GetEquity();
		}
		return 0.0;
	}

	public string getEquityPerBroker()
	{
		if (SlowSession1 == SlowSession2 && SlowSession1.QuotesSession != null)
		{
			return (SlowSession1.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441));
		}
		if (SlowSession1 != null && SlowSession2 != null && SlowSession1.QuotesSession != null && SlowSession2.QuotesSession != null)
		{
			return (SlowSession1.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435388342) + (SlowSession2.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441));
		}
		return string.Empty;
	}

	public string getEquityPercentPerBroker()
	{
		if (SlowSession1 == SlowSession2)
		{
			return Class439.smethod_0(-435330319);
		}
		double totalEquity = GetTotalEquity();
		if (SlowSession1 != null && SlowSession2 != null && SlowSession1.QuotesSession != null && SlowSession2.QuotesSession != null)
		{
			return (100.0 * (SlowSession1.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435388342) + (100.0 * (SlowSession2.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051));
		}
		return Class439.smethod_0(-435330356);
	}

	public void CloseAllPositions()
	{
		WriteLog(Class439.smethod_0(-435369773));
		for (int i = 0; i < lstPairs.Count; i++)
		{
			lstPairs[i].CloseAll = true;
			CheckForCloseAll(lstPairs[i]);
			if (PauseBtwOpenOrders > 0)
			{
				Thread.Sleep(PauseBtwOpenOrders * 1000);
			}
		}
	}

	public double getCurrentPnL()
	{
		double num = PnL;
		try
		{
			if (lstOpenedOrders1.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders1).Sum((Func<FXOrder, double>)Class673.class673_0.method_2);
			}
			if (lstOpenedOrders2.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders2).Sum((Func<FXOrder, double>)Class673.class673_0.method_3);
			}
		}
		catch
		{
		}
		return num;
	}

	private void method_10()
	{
		GClass30.smethod_12(label, ActivityLog, string.Empty, bool_0: true);
	}

	private void method_11()
	{
		for (int i = 0; i < lstPairs.Count; i++)
		{
			if (lstPairs[i].Enabled && lstPairs[i].history1.bars.Count >= lstPairs[i].CorrelationPeriod && lstPairs[i].history2.bars.Count >= lstPairs[i].CorrelationPeriod)
			{
				lstPairs[i].CalcIndicators();
				lstPairs[i].CalcCorellation();
			}
		}
		while (status != StrategyStatus.Stopped)
		{
			try
			{
				method_5();
			}
			catch (Exception exception)
			{
				// Previously an unhandled exception here killed the worker thread while
				// 'status' stayed Running, so the UI showed the strategy as running when it
				// had actually stopped. Log and keep the loop alive instead.
				WriteLog("Worker loop error (strategy kept alive): " + exception.Message);
			}
			Thread.Sleep(100);
		}
	}
}
