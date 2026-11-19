using System;
using System.Collections.Concurrent;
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
using TradingAPI.MT4Server;
using mtapi.mt5;

namespace DAAS.Strategies.OneLeg;

public partial class OneLegStrategy : GInterface3
{
	private sealed class Class650
	{
		public FXOrder fxorder_0;

		internal bool method_0(FXOrder fxorder_1)
		{
			if (fxorder_1.IsPartialClose)
			{
				return false;
			}
			if (fxorder_1.ExchangeOrderId != string.Empty && fxorder_1.ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				return true;
			}
			if (fxorder_1.PositionId != string.Empty)
			{
				return fxorder_1.PositionId == fxorder_0.PositionId;
			}
			return false;
		}

		internal bool method_1(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_2(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_3(TInstrument tinstrument_0)
		{
			return tinstrument_0.tempId == fxorder_0.ClientOrderId;
		}

		internal bool method_4(FXOrder fxorder_1)
		{
			return fxorder_1.PositionId == fxorder_0.PositionId;
		}

		internal bool method_5(FXOrder fxorder_1)
		{
			return fxorder_1.APIclientId == fxorder_0.APIclientId;
		}
	}

	[Serializable]
	private sealed class Class651
	{
		public static readonly Class651 class651_0 = new Class651();

		public static Func<FXOrder, double> func_0;

		public static Predicate<GClass47> predicate_0;

		public static Comparison<TInstrument> comparison_0;

		public static Predicate<FXOrder> predicate_1;

		public static Func<FXOrder, double> func_1;

		internal double method_0(FXOrder fxorder_0)
		{
			return fxorder_0.Volume;
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name.Contains(Class439.smethod_0(-435412735));
		}

		internal int method_2(TInstrument tinstrument_0, TInstrument tinstrument_1)
		{
			return tinstrument_0.Name.CompareTo(tinstrument_1.Name);
		}

		internal bool method_3(FXOrder fxorder_0)
		{
			return fxorder_0 == null;
		}

		internal double method_4(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}
	}

	private sealed class Class652
	{
		public FXOrder fxorder_0;

		internal bool method_0(TInstrument tinstrument_0)
		{
			return tinstrument_0.tempId == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class653
	{
		public FXOrder fxorder_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == fxorder_0.Symbol;
		}

		internal bool method_1(TInstrument tinstrument_0)
		{
			return tinstrument_0.Comment == fxorder_0.Comment;
		}
	}

	private List<PendingAlert> list_0;

	private double double_0;

	private bool bool_0;

	private bool bool_1 = true;

	private string string_0 = string.Empty;

	private StrategyStatus strategyStatus_0 = StrategyStatus.Stopped;

	private StrategyType strategyType_0;

	private int int_0;

	private int int_1;

	private bool bool_2;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private string string_3 = string.Empty;

	private string string_4 = string.Empty;

	private bool bool_3;

	private TimeSpan timeSpan_0 = TimeSpan.Zero;

	private TimeSpan timeSpan_1 = TimeSpan.Zero;

	private int int_2;

	private int int_3;

	private int int_4;

	private bool bool_4;

	public double TotalInitialEquity;

	private int int_5;

	private int int_6;

	private int int_7;

	private double double_1;

	private bool bool_5;

	private string string_5 = string.Empty;

	private int int_8 = 1;

	private int int_9;

	private bool bool_6;

	private int int_10;

	private bool bool_7;

	private int int_11;

	private int int_12;

	private bool bool_8;

	private double double_2;

	private double double_3;

	private double double_4;

	private bool bool_9;

	private bool bool_10;

	public FXSession FastSession;

	public FXSession SlowSession;

	public List<FXOrder> lstOpenedOrders;

	public List<FXOrder> lstOrdersSent;

	public List<FXOrder> lstHistoryOrders;

	public List<TInstrument> lstInstruments;

	public List<string> ActivityLog;

	public List<string> MappingList;

	public List<object> arbStrategies;

	public bool Connected;

	public bool DisconnectedManually;

	public bool NewOrder;

	public int reconnection_attepmts;

	public bool RefreshDisplayInfo;

	private int int_13 = 2;

	private int int_14 = 60;

	private int int_15;

	private bool bool_11;

	private bool bool_12;

	private bool bool_13;

	private string string_6 = Class439.smethod_0(-435410784);

	private string string_7 = Class439.smethod_0(-435410784);

	private UsedPrice usedPrice_0;

	private int int_16;

	private int int_17 = 5;

	private int int_18 = 30000;

	private int int_19;

	public int ErrorCounter;

	private int int_20;

	public volatile int TickCounterFast;

	public int MaxConsecutiveLoseOrders;

	public int ConsecutiveLoseOrdersCounter;

	public int SLDelay;

	public TimeSpan ServerTimeShiftFromLocal;

	public DateTime alertLastSentTime = DateTime.MinValue;

	public DateTime orderLastSentTime = DateTime.MinValue;

	public DateTime orderLastCheckTime = DateTime.MinValue;

	private GForm19 gform19_0;

	private object object_0 = new object();

	public bool useSlash;

	private System.Timers.Timer timer_0;

	private int int_21;

	private Random random_0 = new Random(Environment.TickCount);

	private ConnectionStatus connectionStatus_0;

	private string string_8 = Class439.smethod_0(-435317763);

	private ConcurrentQueue<GClass77> concurrentQueue_0;

	// Set when a tick is queued: the MT5 tick worker waits on it instead of polling with Thread.Sleep(1).
	private readonly AutoResetEvent tickQueued = new AutoResetEvent(initialState: false);

	private CancellationTokenSource cancellationTokenSource_0 = new CancellationTokenSource();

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

	public string FastSessionName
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

	public string SlowSessionName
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

	public string suffix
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

	public string Mapping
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

	public bool ReverseTrading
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

	public int MinOrdLifetime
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

	public int TrailPause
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

	public bool EnableEquityControl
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

	public int MaxEquityLossPercent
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

	public int MaxEquityLossValue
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

	public int EquityLowBarrrier
	{
		[CompilerGenerated]
		get
		{
			return int_7;
		}
		[CompilerGenerated]
		set
		{
			int_7 = value;
		}
	}

	public double MaxAccumulatedLots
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

	public bool copyFrom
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

	public string masterStrategy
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

	public int MaxOrdersTotal
	{
		[CompilerGenerated]
		get
		{
			return int_8;
		}
		[CompilerGenerated]
		set
		{
			int_8 = value;
		}
	}

	public int Leverage
	{
		[CompilerGenerated]
		get
		{
			return int_9;
		}
		[CompilerGenerated]
		set
		{
			int_9 = value;
		}
	}

	public bool emulatorMode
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

	public int HardSLFactor
	{
		[CompilerGenerated]
		get
		{
			return int_10;
		}
		[CompilerGenerated]
		set
		{
			int_10 = value;
		}
	}

	public bool RealComments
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

	public int randomTimeCorrectionFrom
	{
		[CompilerGenerated]
		get
		{
			return int_11;
		}
		[CompilerGenerated]
		set
		{
			int_11 = value;
		}
	}

	public int randomTimeCorrectionTo
	{
		[CompilerGenerated]
		get
		{
			return int_12;
		}
		[CompilerGenerated]
		set
		{
			int_12 = value;
		}
	}

	public bool randomLots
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

	public double minRandomLot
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

	public double maxRandomLot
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

	public double stepRandomLot
	{
		[CompilerGenerated]
		get
		{
			return double_4;
		}
		[CompilerGenerated]
		set
		{
			double_4 = value;
		}
	}

	public bool DisableTradingAfterDisconnect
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

	public bool IgnoreMinTimeSL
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

	public int OffsetCalcPeriod
	{
		[CompilerGenerated]
		get
		{
			return int_13;
		}
		[CompilerGenerated]
		set
		{
			int_13 = value;
		}
	}

	public int OffsetCalcInterval
	{
		[CompilerGenerated]
		get
		{
			return int_14;
		}
		[CompilerGenerated]
		set
		{
			int_14 = value;
		}
	}

	public int OffsetCalcMinticks
	{
		[CompilerGenerated]
		get
		{
			return int_15;
		}
		[CompilerGenerated]
		set
		{
			int_15 = value;
		}
	}

	public bool VerboseOffsetToLog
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

	public bool OpenWithLimitOrders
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

	public bool CloseWithLimitOrders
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

	public string LimitOrdersTypeOpen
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

	public string LimitOrdersTypeClose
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

	public UsedPrice usedPrice
	{
		[CompilerGenerated]
		get
		{
			return usedPrice_0;
		}
		[CompilerGenerated]
		set
		{
			usedPrice_0 = value;
		}
	}

	public int LevelStart
	{
		[CompilerGenerated]
		get
		{
			return int_16;
		}
		[CompilerGenerated]
		set
		{
			int_16 = value;
		}
	}

	public int LevelFinish
	{
		[CompilerGenerated]
		get
		{
			return int_17;
		}
		[CompilerGenerated]
		set
		{
			int_17 = value;
		}
	}

	public int MaxDelay
	{
		[CompilerGenerated]
		get
		{
			return int_18;
		}
		[CompilerGenerated]
		set
		{
			int_18 = value;
		}
	}

	public int MaxErrors
	{
		[CompilerGenerated]
		get
		{
			return int_19;
		}
		[CompilerGenerated]
		set
		{
			int_19 = value;
		}
	}

	public OneLegStrategy(List<PendingAlert> _pendingAlerts)
	{
		pendingAlerts = _pendingAlerts;
		lstOpenedOrders = new List<FXOrder>();
		lstOrdersSent = new List<FXOrder>();
		lstHistoryOrders = new List<FXOrder>();
		lstInstruments = new List<TInstrument>();
		MappingList = new List<string>();
		ActivityLog = new List<string>();
		label = string_8 + Guid.NewGuid().ToString();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
	}

	public OneLegStrategy(OneLegStrategy srcStrategy)
	{
		lstOpenedOrders = new List<FXOrder>();
		lstOrdersSent = new List<FXOrder>();
		lstHistoryOrders = new List<FXOrder>();
		lstInstruments = new List<TInstrument>();
		MappingList = new List<string>();
		ActivityLog = new List<string>();
		PropertyInfo[] properties = typeof(OneLegStrategy).GetProperties();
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
			label = string_8 + Guid.NewGuid().ToString();
		}
		for (int j = 0; j < srcStrategy.lstInstruments.Count; j++)
		{
			lstInstruments.Add(new TInstrument(srcStrategy.lstInstruments[j]));
		}
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		pendingAlerts = srcStrategy.pendingAlerts;
	}

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (ActivityLog.Count > 1000)
		{
			Task.Factory.StartNew(method_11);
		}
		ConnectionStatus connectionStatus = (SlowSession.TradeSession as GInterface0).Status;
		if (DisableTradingAfterDisconnect && enabled && connectionStatus_0 == ConnectionStatus.CONNECTED && connectionStatus != connectionStatus_0)
		{
			WriteLog(Class439.smethod_0(-435311644));
			enabled = false;
		}
		if (connectionStatus_0 != 0 && connectionStatus == ConnectionStatus.CONNECTED)
		{
			connectionStatus_0 = ConnectionStatus.CONNECTED;
		}
		method_0();
		CheckForHangedOrders();
		if (!label.Contains(Class439.smethod_0(-435369509)) && (DateTime.Now - orderLastCheckTime).TotalSeconds > 10.0)
		{
			method_10();
			orderLastCheckTime = DateTime.Now;
		}
		CheckEquity();
		try
		{
			MarketTimer();
		}
		catch
		{
		}
	}

	public void editParameters(List<object> _arbStrategies, List<FXSession> SessionsList, string p_Permissions, GClass57 pGlobalTranslater)
	{
		if (gform19_0 == null)
		{
			gform19_0 = new GForm19(_arbStrategies, this, p_Permissions, SessionsList, pGlobalTranslater);
			if (p_Permissions[15] == '1')
			{
				gform19_0.Icon = Class492.smethod_3();
			}
			if (p_Permissions[21] == '1')
			{
				gform19_0.Icon = Class492.smethod_12();
			}
			if (p_Permissions[24] == '1')
			{
				gform19_0.Icon = Class492.smethod_10();
			}
			gform19_0.FormClosed += gform19_0_FormClosed;
			gform19_0.Show();
		}
		else
		{
			if (gform19_0.WindowState == FormWindowState.Minimized)
			{
				gform19_0.WindowState = FormWindowState.Normal;
			}
			gform19_0.BringToFront();
		}
	}

	private void gform19_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform19_0 = null;
	}

	public void loadFromRegistry(string Key)
	{
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(Key);
			autorun = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366495), Class439.smethod_0(-435413510)).ToString());
			enabled = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366477), Class439.smethod_0(-435391942)).ToString());
			label = registryKey.GetValue(Class439.smethod_0(-435393750), string.Empty).ToString();
			type = (StrategyType)Enum.Parse(typeof(StrategyType), registryKey.GetValue(Class439.smethod_0(-435405616), Class439.smethod_0(-435357665)).ToString());
			NewsAction = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366504), Class439.smethod_0(-435408758)).ToString());
			FastSessionName = registryKey.GetValue(Class439.smethod_0(-435366551), string.Empty).ToString();
			SlowSessionName = registryKey.GetValue(Class439.smethod_0(-435317809), string.Empty).ToString();
			OpenWithLimitOrders = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435317807), Class439.smethod_0(-435413510)).ToString());
			CloseWithLimitOrders = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435317825), Class439.smethod_0(-435413510)).ToString());
			LimitOrdersTypeOpen = registryKey.GetValue(Class439.smethod_0(-435317862), Class439.smethod_0(-435410784)).ToString();
			LimitOrdersTypeClose = registryKey.GetValue(Class439.smethod_0(-435317920), Class439.smethod_0(-435410784)).ToString();
			TimeToStartTrade = TimeSpan.Parse(registryKey.GetValue(Class439.smethod_0(-435317937), Class439.smethod_0(-435408758)).ToString());
			TimeToStopTrade = TimeSpan.Parse(registryKey.GetValue(Class439.smethod_0(-435317930), Class439.smethod_0(-435408758)).ToString());
			MinOrdLifetime = int.Parse(registryKey.GetValue(Class439.smethod_0(-435317960), Class439.smethod_0(-435408758)).ToString());
			TradePause = int.Parse(registryKey.GetValue(Class439.smethod_0(-435318003), Class439.smethod_0(-435408758)).ToString());
			TrailPause = int.Parse(registryKey.GetValue(Class439.smethod_0(-435317998), Class439.smethod_0(-435408758)).ToString());
			OffsetCalcPeriod = int.Parse(registryKey.GetValue(Class439.smethod_0(-435348341), Class439.smethod_0(-435356985)).ToString());
			OffsetCalcInterval = int.Parse(registryKey.GetValue(Class439.smethod_0(-435348334), Class439.smethod_0(-435365976)).ToString());
			OffsetCalcMinticks = int.Parse(registryKey.GetValue(Class439.smethod_0(-435348357), Class439.smethod_0(-435408758)).ToString());
			VerboseOffsetToLog = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435348416), Class439.smethod_0(-435413510)).ToString());
			suffix = registryKey.GetValue(Class439.smethod_0(-435346320), string.Empty).ToString();
			Mapping = registryKey.GetValue(Class439.smethod_0(-435346298), string.Empty).ToString();
			AutoMapping = !bool.TryParse(registryKey.GetValue("AutoMapping", "True").ToString(), out bool autoMapping) || autoMapping;
			ReverseTrading = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435318045), Class439.smethod_0(-435413510)).ToString());
			UseNewsFilter = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366198), Class439.smethod_0(-435413510)).ToString());
			EnableEquityControl = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366178), Class439.smethod_0(-435413510)).ToString());
			TotalInitialEquity = double.Parse(registryKey.GetValue(Class439.smethod_0(-435366236), Class439.smethod_0(-435408758)).ToString());
			MaxEquityLossPercent = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366259), Class439.smethod_0(-435408758)).ToString());
			MaxEquityLossValue = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366296), Class439.smethod_0(-435408758)).ToString());
			EquityLowBarrrier = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366287), Class439.smethod_0(-435408758)).ToString());
			MaxAccumulatedLots = double.Parse(registryKey.GetValue(Class439.smethod_0(-435318028), Class439.smethod_0(-435408758)).ToString());
			MaxDelay = int.Parse(registryKey.GetValue(Class439.smethod_0(-435318051), Class439.smethod_0(-435318100)).ToString());
			MaxErrors = int.Parse(registryKey.GetValue(Class439.smethod_0(-435318088), Class439.smethod_0(-435408758)).ToString());
			MaxConsecutiveLoseOrders = int.Parse(registryKey.GetValue(Class439.smethod_0(-435318136), Class439.smethod_0(-435408758)).ToString());
			SLDelay = int.Parse(registryKey.GetValue(Class439.smethod_0(-435318165), Class439.smethod_0(-435408758)).ToString());
			masterStrategy = registryKey.GetValue(Class439.smethod_0(-435318171), string.Empty).ToString();
			copyFrom = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435318194), Class439.smethod_0(-435413510)).ToString());
			emulatorMode = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435318183), Class439.smethod_0(-435413510)).ToString());
			MaxOrdersTotal = int.Parse(registryKey.GetValue(Class439.smethod_0(-435318228), Class439.smethod_0(-435416498)).ToString());
			Leverage = int.Parse(registryKey.GetValue(Class439.smethod_0(-435318223), Class439.smethod_0(-435408758)).ToString());
			PnL = double.Parse(registryKey.GetValue(Class439.smethod_0(-435365851), Class439.smethod_0(-435408758)).ToString());
			HardSLFactor = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365655), Class439.smethod_0(-435408758)).ToString());
			RealComments = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435318272), Class439.smethod_0(-435413510)).ToString());
			randomLots = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435312909), Class439.smethod_0(-435413510)).ToString());
			minRandomLot = double.Parse(registryKey.GetValue(Class439.smethod_0(-435312960), Class439.smethod_0(-435408758)).ToString());
			maxRandomLot = double.Parse(registryKey.GetValue(Class439.smethod_0(-435312937), Class439.smethod_0(-435408758)).ToString());
			stepRandomLot = double.Parse(registryKey.GetValue(Class439.smethod_0(-435312966), Class439.smethod_0(-435408758)).ToString());
			DisableTradingAfterDisconnect = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435313010), Class439.smethod_0(-435404847)).ToString());
			IgnoreMinTimeSL = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435318249), Class439.smethod_0(-435404847)).ToString());
			randomTimeCorrectionFrom = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365858), Class439.smethod_0(-435408758)).ToString());
			randomTimeCorrectionTo = int.Parse(registryKey.GetValue(Class439.smethod_0(-435364871), Class439.smethod_0(-435408758)).ToString());
			usedPrice = (UsedPrice)Enum.Parse(typeof(UsedPrice), registryKey.GetValue(Class439.smethod_0(-435317255), Class439.smethod_0(-435317303)).ToString());
			LevelStart = int.Parse(registryKey.GetValue(Class439.smethod_0(-435317305), Class439.smethod_0(-435408758)).ToString());
			LevelFinish = int.Parse(registryKey.GetValue(Class439.smethod_0(-435317292), Class439.smethod_0(-435416490)).ToString());
			PartialLoad(registryKey);
			MarketLoad(registryKey);
			method_7(Key);
			method_9(Key);
			CreateMappingList();
			GClass30.smethod_13(label, ActivityLog, Class439.smethod_0(-435360175));
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435365024) + ex.Message);
			// Not swallowed: a half-loaded strategy would be saved over its complete settings by the next
			// save (every 5 minutes and on exit). MainForm marks the load as failed and saves nothing.
			throw;
		}
	}

	public void saveToRegistry(string Key)
	{
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(Key);
			registryKey.SetValue(Class439.smethod_0(-435366495), autorun.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366477), enabled.ToString());
			registryKey.SetValue(Class439.smethod_0(-435393750), label);
			registryKey.SetValue(Class439.smethod_0(-435405616), type.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366504), NewsAction.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366551), FastSessionName);
			registryKey.SetValue(Class439.smethod_0(-435317809), SlowSessionName);
			registryKey.SetValue(Class439.smethod_0(-435317807), OpenWithLimitOrders.ToString());
			registryKey.SetValue(Class439.smethod_0(-435317825), CloseWithLimitOrders.ToString());
			registryKey.SetValue(Class439.smethod_0(-435317862), LimitOrdersTypeOpen);
			registryKey.SetValue(Class439.smethod_0(-435317920), LimitOrdersTypeClose);
			registryKey.SetValue(Class439.smethod_0(-435317937), TimeToStartTrade.ToString());
			registryKey.SetValue(Class439.smethod_0(-435317930), TimeToStopTrade.ToString());
			registryKey.SetValue(Class439.smethod_0(-435317960), MinOrdLifetime);
			registryKey.SetValue(Class439.smethod_0(-435318003), TradePause);
			registryKey.SetValue(Class439.smethod_0(-435317998), TrailPause);
			registryKey.SetValue(Class439.smethod_0(-435348341), OffsetCalcPeriod);
			registryKey.SetValue(Class439.smethod_0(-435348334), OffsetCalcInterval);
			registryKey.SetValue(Class439.smethod_0(-435348357), OffsetCalcMinticks);
			registryKey.SetValue(Class439.smethod_0(-435348416), VerboseOffsetToLog);
			registryKey.SetValue(Class439.smethod_0(-435346320), suffix);
			registryKey.SetValue(Class439.smethod_0(-435346298), Mapping);
			registryKey.SetValue("AutoMapping", AutoMapping);
			registryKey.SetValue(Class439.smethod_0(-435318045), ReverseTrading);
			registryKey.SetValue(Class439.smethod_0(-435366198), UseNewsFilter);
			registryKey.SetValue(Class439.smethod_0(-435366178), EnableEquityControl);
			registryKey.SetValue(Class439.smethod_0(-435366236), TotalInitialEquity);
			registryKey.SetValue(Class439.smethod_0(-435366259), MaxEquityLossPercent);
			registryKey.SetValue(Class439.smethod_0(-435366296), MaxEquityLossValue);
			registryKey.SetValue(Class439.smethod_0(-435366287), EquityLowBarrrier);
			registryKey.SetValue(Class439.smethod_0(-435318028), MaxAccumulatedLots);
			registryKey.SetValue(Class439.smethod_0(-435318051), MaxDelay);
			registryKey.SetValue(Class439.smethod_0(-435318088), MaxErrors);
			registryKey.SetValue(Class439.smethod_0(-435318136), MaxConsecutiveLoseOrders);
			registryKey.SetValue(Class439.smethod_0(-435318165), SLDelay);
			registryKey.SetValue(Class439.smethod_0(-435318171), masterStrategy);
			registryKey.SetValue(Class439.smethod_0(-435318194), copyFrom);
			registryKey.SetValue(Class439.smethod_0(-435318183), emulatorMode);
			registryKey.SetValue(Class439.smethod_0(-435318228), MaxOrdersTotal);
			registryKey.SetValue(Class439.smethod_0(-435318223), Leverage);
			registryKey.SetValue(Class439.smethod_0(-435365851), PnL);
			registryKey.SetValue(Class439.smethod_0(-435365655), HardSLFactor);
			registryKey.SetValue(Class439.smethod_0(-435317255), usedPrice);
			registryKey.SetValue(Class439.smethod_0(-435317305), LevelStart);
			registryKey.SetValue(Class439.smethod_0(-435317292), LevelFinish);
			registryKey.SetValue(Class439.smethod_0(-435318272), RealComments);
			registryKey.SetValue(Class439.smethod_0(-435312909), randomLots);
			registryKey.SetValue(Class439.smethod_0(-435312960), minRandomLot);
			registryKey.SetValue(Class439.smethod_0(-435312937), maxRandomLot);
			registryKey.SetValue(Class439.smethod_0(-435312966), stepRandomLot);
			registryKey.SetValue(Class439.smethod_0(-435313010), DisableTradingAfterDisconnect);
			registryKey.SetValue(Class439.smethod_0(-435318249), IgnoreMinTimeSL);
			registryKey.SetValue(Class439.smethod_0(-435365858), randomTimeCorrectionFrom);
			registryKey.SetValue(Class439.smethod_0(-435364871), randomTimeCorrectionTo);
			PartialSave(registryKey);
			MarketSave(registryKey);
			method_6(Key);
			method_8(Key);
			SaveClosedOrders(auto: true);
			GClass30.smethod_12(label, ActivityLog, Class439.smethod_0(-435360175), bool_0: false);
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435365076) + ex.Message);
		}
	}

	public bool ProcessOrder(FXSession session, FXOrder order)
	{
		Class650 @class = new Class650();
		@class.fxorder_0 = order;
		if (@class.fxorder_0.Status != ordStatus.FILLED && @class.fxorder_0.Status != ordStatus.REJECTED && @class.fxorder_0.Status != ordStatus.CANCELED && @class.fxorder_0.Status != ordStatus.CLOSED && @class.fxorder_0.Status != ordStatus.CLOSED_BY_SL && @class.fxorder_0.Status != ordStatus.MODIFIED)
		{
			return false;
		}
		if (@class.fxorder_0.Status != ordStatus.OPENED && @class.fxorder_0.Status != 0 && @class.fxorder_0.Status != ordStatus.PENDING_CLOSE)
		{
			if (@class.fxorder_0.Status == ordStatus.FILLED && PartialRepeatedFill(@class.fxorder_0))
			{
				return false;
			}
			if (@class.fxorder_0.Status == ordStatus.FILLED && lstHistoryOrders != null && lstHistoryOrders.Exists(@class.method_0))
			{
				return false;
			}
			if (session == SlowSession)
			{
				FXOrder fXOrder = lstOrdersSent.FirstOrDefault(@class.method_1);
				FXOrder fXOrder2 = lstOpenedOrders.FirstOrDefault(@class.method_2);
				TInstrument tInstrument = lstInstruments.FirstOrDefault(@class.method_3);
				if (fXOrder2 == null && @class.fxorder_0.PositionId != string.Empty)
				{
					fXOrder2 = lstOpenedOrders.FirstOrDefault(@class.method_4);
				}
				if (@class.fxorder_0.APIclientId != string.Empty)
				{
					FXOrder fXOrder3 = lstOpenedOrders.FirstOrDefault(@class.method_5);
					if (@class.fxorder_0.Status == ordStatus.MODIFIED && fXOrder3 != null)
					{
						fXOrder3.APIclientId = string.Empty;
						fXOrder3.RealStopLoss = @class.fxorder_0.StopPrice;
						fXOrder3.RealTakeProfit = @class.fxorder_0.LimitPrice;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder3.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder3.Symbol + Class439.smethod_0(-435365148) + @class.fxorder_0.StopPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365179) + @class.fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365163));
						return true;
					}
				}
				if (tInstrument == null && fXOrder2 != null && (fXOrder2.Manual || fXOrder == null))
				{
					if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
					{
						fXOrder2.ClientOrderId = string.Empty;
						fXOrder2.Manual = false;
						WriteLog(@class.fxorder_0.ToString() + Class439.smethod_0(-435324885));
						return true;
					}
					int executionTimeClose = (int)(DateTime.Now - fXOrder2.TimeSent).TotalMilliseconds;
					fXOrder2.ExecutionTimeClose = executionTimeClose;
					fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
					fXOrder2.CloseDate = DateTime.Now;
					WriteLog(Class439.smethod_0(-435364139) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435306658) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435364624) + fXOrder2.ExecutionTimeClose + Class439.smethod_0(-435364642));
					if (@class.fxorder_0.Profit != 0.0)
					{
						fXOrder2.Profit = @class.fxorder_0.Profit;
						PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
					}
					else
					{
						fXOrder2.smethod_5(SlowSession, 1.0);
						PnL += fXOrder2.Profit;
					}
					lstHistoryOrders.Add(fXOrder2);
					orderLastSentTime = DateTime.Now;
					lstOpenedOrders.Remove(fXOrder2);
					NewOrder = true;
					MarketLogClose(fXOrder2, MarketInstrumentFor(fXOrder2.Symbol), (@class.fxorder_0.Profit != 0.0) ? @class.fxorder_0.Comission : fXOrder2.Comission);
					return true;
				}
				if (tInstrument != null)
				{
					if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
					{
						if (fXOrder2 != null && fXOrder2.PartialPending)
						{
							PartialOnReject(@class.fxorder_0, fXOrder2, tInstrument);
							return true;
						}
						if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
						{
							ErrorCounter++;
						}
						if (tInstrument != null)
						{
							tInstrument.ProcessingOrder = false;
							tInstrument.tempId = string.Empty;
						}
						WriteLog(@class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
						if (fXOrder2 != null)
						{
							fXOrder2.ClientOrderId = string.Empty;
							fXOrder2.Manual = false;
							if (MaxErrors > 0 && ErrorCounter >= MaxErrors)
							{
								WriteLog(string.Format(Class439.smethod_0(-435317318), ErrorCounter));
								ErrorCounter = 0;
								enabled = false;
							}
						}
						return true;
					}
					if (@class.fxorder_0.Status == ordStatus.FILLED)
					{
						int_21 = 0;
					}
					if (@class.fxorder_0.Status == ordStatus.FILLED && fXOrder2 != null && PartialOnFill(@class.fxorder_0, fXOrder2, tInstrument))
					{
						return true;
					}
					if (@class.fxorder_0.Status == ordStatus.FILLED && fXOrder2 != null)
					{
						ErrorCounter = 0;
						int executionTimeClose2 = (int)(DateTime.Now - fXOrder2.TimeSent).TotalMilliseconds;
						fXOrder2.ExecutionTimeClose = executionTimeClose2;
						int slippageClose = 0;
						if (tInstrument != null)
						{
							tInstrument.ProcessingOrder = false;
							slippageClose = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder2.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -tInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder2.RequestedPrice) / Math.Pow(10.0, -tInstrument.Digits))));
						}
						fXOrder2.SlippageClose = slippageClose;
						fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
						fXOrder2.CloseDate = DateTime.Now;
						fXOrder2.Profit = @class.fxorder_0.Profit;
						WriteLog(Class439.smethod_0(-435364139) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435306658) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + tInstrument.Digits) + Class439.smethod_0(-435363918) + fXOrder2.ExecutionTimeClose + Class439.smethod_0(-435363943) + slippageClose + Class439.smethod_0(-435364789));
						lstHistoryOrders.Add(fXOrder2);
						orderLastSentTime = DateTime.Now;
						if (fXOrder2.CalcProfit() < 0.0)
						{
							ConsecutiveLoseOrdersCounter++;
						}
						else
						{
							ConsecutiveLoseOrdersCounter = 0;
						}
						if (MaxConsecutiveLoseOrders > 0 && ConsecutiveLoseOrdersCounter >= MaxConsecutiveLoseOrders)
						{
							WriteLog(string.Format(Class439.smethod_0(-435317395), ConsecutiveLoseOrdersCounter));
							ConsecutiveLoseOrdersCounter = 0;
							enabled = false;
						}
						lstOpenedOrders.Remove(fXOrder2);
						NewOrder = true;
						if (@class.fxorder_0.Profit != 0.0)
						{
							PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
						}
						else
						{
							fXOrder2.smethod_5(SlowSession, 1.0);
							fXOrder2.smethod_6(SlowSession, tInstrument.Comission);
							PnL += fXOrder2.Profit;
						}
						MarketLogClose(fXOrder2, tInstrument, (@class.fxorder_0.Profit != 0.0) ? @class.fxorder_0.Comission : fXOrder2.Comission);
						return true;
					}
					if ((@class.fxorder_0.Status == ordStatus.FILLED || (@class.fxorder_0.Status == ordStatus.CANCELED && @class.fxorder_0.FilledQty > 0.0)) && fXOrder2 == null)
					{
						ErrorCounter = 0;
						int slippageOpen = 0;
						if (fXOrder != null)
						{
							int executionTimeOpen = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
							@class.fxorder_0.ExecutionTimeOpen = executionTimeOpen;
							slippageOpen = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -tInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tInstrument.Digits))));
						}
						@class.fxorder_0.SlippageOpen = slippageOpen;
						@class.fxorder_0.Comment = tInstrument.Comment;
						if (@class.fxorder_0.FilledQty > 0.0)
						{
							@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
						}
						PartialInit(@class.fxorder_0);
						lstOpenedOrders.Add(@class.fxorder_0);
						// Released only now: the fast-quote thread checks ProcessingOrder and then the open
						// orders, so releasing before the order is listed let one signal open two orders.
						if (tInstrument != null)
						{
							tInstrument.ProcessingOrder = false;
							tInstrument.tempId = string.Empty;
						}
						NewOrder = true;
						orderLastSentTime = DateTime.Now;
						@class.fxorder_0.ClientOrderId = string.Empty;
						WriteLog(@class.fxorder_0.ToString() + Class439.smethod_0(-435317463) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen + Class439.smethod_0(-435364789));
						MarketLogOpen(@class.fxorder_0, tInstrument);
						if (randomTimeCorrectionTo > 0)
						{
							@class.fxorder_0.int_10 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
						}
						method_4(@class.fxorder_0, tInstrument);
						method_5(session, @class.fxorder_0, tInstrument);
						tInstrument.lotsGenerated = false;
						NewOrder = true;
					}
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private void method_0()
	{
		if (!randomLots || (SlowSession.QuotesSession as GInterface0).Status != 0 || (SlowSession.TradeSession as GInterface0).Status != 0)
		{
			return;
		}
		foreach (TInstrument lstInstrument in lstInstruments)
		{
			if (!lstInstrument.Enabled || lstInstrument.lotsGenerated || lstInstrument.ProcessingOrder)
			{
				continue;
			}
			string nameForInstrument = GetNameForInstrument(lstInstrument.Name);
			bool flag = false;
			foreach (FXOrder lstOpenedOrder in lstOpenedOrders)
			{
				if (GClass86.smethod_2(lstOpenedOrder.Comment, lstInstrument.Comment) && lstOpenedOrder.Symbol == nameForInstrument)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				double num = (lstInstrument.Lots = getRandomLot());
				lstInstrument.lotsGenerated = true;
				WriteLog(Class439.smethod_0(-435325629) + num.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435312610) + lstInstrument.Name);
			}
		}
	}

	public double getRandomLot()
	{
		int minValue = (int)(minRandomLot * 100.0);
		int maxValue = (int)(maxRandomLot * 100.0);
		return Math.Round((double)random_0.Next(minValue, maxValue) / 100.0 / stepRandomLot) * stepRandomLot;
	}

	private void method_1(CancellationToken cancellationToken_0)
	{
		while (status != StrategyStatus.Stopped && !cancellationToken_0.IsCancellationRequested)
		{
			try
			{
				GClass77 result;
				while (concurrentQueue_0.TryDequeue(out result))
				{
					ProcessTickInternal(result.fxsession_0, result.gclass47_0);
				}
			}
			catch (Exception ex)
			{
				if (concurrentQueue_0 == null)
				{
					break;
				}
				WriteLog(Class439.smethod_0(-435324186) + ex.Message);
				stop();
			}
			// Wakes as soon as the next tick is queued (the timeout only re-checks stop / cancel).
			tickQueued.WaitOne(50);
		}
	}

	public void ProcessTick(FXSession session, GClass47 Symbol)
	{
		if (session == SlowSession || session == FastSession)
		{
			if (FastSession.quoteConnectionType == SessionType.MT5)
			{
				GClass77 item = new GClass77(session, Symbol);
				concurrentQueue_0.Enqueue(item);
				tickQueued.Set();
			}
			else
			{
				ProcessTickInternal(session, Symbol);
			}
		}
	}

	public void ProcessTickInternal(FXSession session, GClass47 Symbol)
	{
		if (session == SlowSession)
		{
			method_2(Symbol);
		}
		if (session == FastSession)
		{
			OnFastNewQuote(Symbol);
		}
	}

	private void method_2(GClass47 gclass47_0)
	{
		try
		{
			int_20++;
			for (int i = 0; i < lstInstruments.Count; i++)
			{
				if (!gclass47_0.Name.Equals(GetNameForInstrument(lstInstruments[i].Name)))
				{
					continue;
				}
				lstInstruments[i].lastTickReceiveTime = DateTime.Now;
				double currBid = lstInstruments[i].CurrBid;
				double currAsk = lstInstruments[i].CurrAsk;
				double num = Math.Pow(10.0, -lstInstruments[i].Digits);
				if (Math.Abs(currBid - gclass47_0.double_4) < num / 10.0 && Math.Abs(currAsk - gclass47_0.double_5) < num / 10.0)
				{
					continue;
				}
				lstInstruments[i].CurrBid = gclass47_0.smethod_4(lstInstruments[i].Lots, usedPrice, LevelStart, LevelFinish);
				lstInstruments[i].CurrAsk = gclass47_0.smethod_5(lstInstruments[i].Lots, usedPrice, LevelStart, LevelFinish);
				lstInstruments[i].CurrSpreadSlow = Math.Round((gclass47_0.double_5 - gclass47_0.double_4) / num, 0);
				if (lstInstruments[i].MinSpreadSlow < 0.0)
				{
					lstInstruments[i].spreads.AddRecord(lstInstruments[i].CurrSpreadSlow);
				}
				if ((FastSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast).TotalMinutes > (double)OffsetCalcPeriod)
				{
					if (lstInstruments[i].TicksSlow.Count == 0)
					{
						lstInstruments[i].OffsetCalcTimeStart = DateTime.Now;
					}
					lstInstruments[i].TicksSlow.Add(new Tick(DateTime.Now, gclass47_0.double_4, gclass47_0.double_5));
					if ((DateTime.Now - lstInstruments[i].OffsetCalcTimeStart).TotalSeconds > (double)OffsetCalcInterval)
					{
						if (!lstInstruments[i].RecalculateOffsets(1, OffsetCalcMinticks, out var Message))
						{
							if (VerboseOffsetToLog)
							{
								WriteLog(Message);
							}
						}
						else if (VerboseOffsetToLog)
						{
							WriteLog(Message);
						}
					}
				}
				method_3(lstInstruments[i], gclass47_0.Name, lstInstruments[i].CurrAsk, lstInstruments[i].CurrBid);
			}
		}
		catch (Exception)
		{
		}
	}

	public int ordersCount()
	{
		return lstOpenedOrders.Count;
	}

	private void method_3(TInstrument tinstrument_0, string string_9, double double_5, double double_6)
	{
		if (CheckForCloseAll(tinstrument_0))
		{
			return;
		}
		try
		{
			double num = Math.Pow(10.0, -tinstrument_0.Digits - 1);
			double num2 = (double_5 - double_6) / Math.Pow(10.0, -tinstrument_0.Digits);
			for (int i = 0; i < lstOpenedOrders.Count; i++)
			{
				FXOrder fXOrder = lstOpenedOrders[i];
				lock (fXOrder.lockObj)
				{
					if (fXOrder.Symbol != string_9 || fXOrder.ClientOrderId != string.Empty)
					{
						continue;
					}
					double num3;
					double num4;
					if (fXOrder.Side == ordSide.BUY)
					{
						num3 = double_6;
						num4 = (double_6 - fXOrder.FillPrice) / Math.Pow(10.0, -tinstrument_0.Digits);
					}
					else
					{
						num3 = double_5;
						num4 = (fXOrder.FillPrice - double_5) / Math.Pow(10.0, -tinstrument_0.Digits);
					}
					if (Math.Abs(num3) < 1E-05)
					{
						continue;
					}
					fXOrder.smethod_5(SlowSession, 1.0);
					bool flag = fXOrder.HiddenStopLoss > 1E-05 && ((fXOrder.Side == ordSide.BUY && !(fXOrder.HiddenStopLoss < num3)) || (fXOrder.Side == ordSide.SELL && fXOrder.HiddenStopLoss <= num3));
					bool flag2 = fXOrder.HiddenTakeProfit > 1E-05 && ((fXOrder.Side == ordSide.BUY && !(num3 < fXOrder.HiddenTakeProfit)) || (fXOrder.Side == ordSide.SELL && num3 <= fXOrder.HiddenTakeProfit));
					bool flag3 = tinstrument_0.OrderLifeTime > 0 && (DateTime.Now - fXOrder.CreationDate).TotalSeconds >= (double)tinstrument_0.OrderLifeTime;
					if (flag || flag2 || flag3)
					{
						if ((DateTime.Now - fXOrder.CreationDate).TotalSeconds < (double)(MinOrdLifetime + fXOrder.int_10) && (!flag || (flag && !IgnoreMinTimeSL)))
						{
							continue;
						}
						if (SlowSession.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession.AllowedTradeInterval)
						{
							break;
						}
						string text = Class439.smethod_0(-435317502);
						string text2 = Class439.smethod_0(-435317476) + int_20 + Class439.smethod_0(-435325647);
						if (flag3)
						{
							text2 = text2 + text + Class439.smethod_0(-435371324) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435371305);
						}
						if (flag)
						{
							text2 = text2 + text + Class439.smethod_0(-435371324) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435371341) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435371362) + num3.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435371397) + num2.ToString(Class439.smethod_0(-435409158));
						}
						if (flag2)
						{
							text2 = text2 + text + Class439.smethod_0(-435371324) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435371455) + fXOrder.HiddenTakeProfit.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435371362) + num3.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435371397) + num2.ToString(Class439.smethod_0(-435409158));
						}
						int num5 = 0;
						for (int j = 0; j < lstOpenedOrders.Count; j++)
						{
							if (lstOpenedOrders[j].Symbol == string_9 && lstOpenedOrders[j].Comment == tinstrument_0.Comment)
							{
								num5++;
							}
						}
						FXOrder fXOrder2 = new FXOrder(fXOrder);
						fXOrder2.ClientOrderId = Environment.TickCount + Class439.smethod_0(-435370217) + fXOrder.ExchangeOrderId;
						fXOrder2.Status = ordStatus.PENDING;
						fXOrder2.LimitPrice = 0.0;
						fXOrder2.StopPrice = 0.0;
						fXOrder2.TimeInForce = ordTimeInForce.GTC;
						fXOrder2.Side = ((fXOrder.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
						fXOrder2.Type = ordType.MARKET;
						fXOrder2.Slippage = 100000.0;
						fXOrder2.CreationDate = DateTime.Now;
						fXOrder2.Margin = Leverage;
						if (fXOrder.Side == ordSide.BUY)
						{
							fXOrder.RequestedPrice = Math.Round(double_6, tinstrument_0.Digits);
							fXOrder2.RequestedPrice = Math.Round(double_6, tinstrument_0.Digits);
						}
						else
						{
							fXOrder.RequestedPrice = Math.Round(double_5, tinstrument_0.Digits);
							fXOrder2.RequestedPrice = Math.Round(double_5, tinstrument_0.Digits);
						}
						tinstrument_0.ProcessingOrder = true;
						PartialClearInFlight(fXOrder);
						fXOrder.ClientOrderId = Class439.smethod_0(-435416498);
						fXOrder.TimeSent = DateTime.Now;
						orderLastSentTime = DateTime.Now;
						if (emulatorMode)
						{
							tinstrument_0.ProcessingOrder = false;
							fXOrder.ClosePrice = fXOrder2.RequestedPrice;
							fXOrder.CloseDate = DateTime.Now;
							WriteLog(text2);
							WriteLog(Class439.smethod_0(-435364139) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435317527) + fXOrder.ClosePrice.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits));
							lstHistoryOrders.Add(fXOrder);
							orderLastSentTime = DateTime.Now;
							lstOpenedOrders.Remove(fXOrder);
							NewOrder = true;
							if (fXOrder.Profit != 0.0)
							{
								PnL += fXOrder.Profit + fXOrder.Comission;
								MarketLogClose(fXOrder, tinstrument_0, fXOrder.Comission);
								break;
							}
							fXOrder.smethod_5(SlowSession, 1.0);
							fXOrder.smethod_6(SlowSession, tinstrument_0.Comission);
							PnL += fXOrder.Profit;
							MarketLogClose(fXOrder, tinstrument_0, fXOrder.Comission);
						}
						else
						{
							if (!(SlowSession.TradeSession as GInterface0).CloseOrder(fXOrder2))
							{
								tinstrument_0.ProcessingOrder = false;
								fXOrder.ClientOrderId = string.Empty;
							}
							else
							{
								fXOrder.ClientOrderId = fXOrder2.ClientOrderId;
								tinstrument_0.tempId = fXOrder.ClientOrderId;
							}
							WriteLog(text2);
						}
						break;
					}
					if (PartialCheck(fXOrder, tinstrument_0, num3, num4, double_5, double_6))
					{
						break;
					}
					if ((DateTime.Now - fXOrder.CreationDate).TotalMilliseconds < (double)SLDelay)
					{
						break;
					}
					int num6 = Math.Abs((int)tinstrument_0.MinProfit);
					int num7 = (int)tinstrument_0.PipsForMinProfit;
					int num8 = (int)tinstrument_0.TrailingStep;
					int num9 = (int)tinstrument_0.StopLoss;
					int num10 = (int)tinstrument_0.TakeProfit;
					if (tinstrument_0.TrailingUnits == Class439.smethod_0(-435355256))
					{
						num8 = (int)num4 * num8 / 100;
					}
					if (tinstrument_0.DiffUnits == Class439.smethod_0(-435355256))
					{
						num6 = (int)(fXOrder.FillPrice * tinstrument_0.MinProfit / 100.0 / Math.Pow(10.0, -tinstrument_0.Digits));
						num7 = (int)(fXOrder.FillPrice * tinstrument_0.PipsForMinProfit / 100.0 / Math.Pow(10.0, -tinstrument_0.Digits));
						num9 = (int)(fXOrder.FillPrice * tinstrument_0.StopLoss / 100.0 / Math.Pow(10.0, -tinstrument_0.Digits));
						num10 = (int)(fXOrder.FillPrice * tinstrument_0.TakeProfit / 100.0 / Math.Pow(10.0, -tinstrument_0.Digits));
						num8 = (int)(num3 * (tinstrument_0.TrailingStep / 100.0) / Math.Pow(10.0, -tinstrument_0.Digits));
					}
					if (tinstrument_0.SpreadSL)
					{
						num9 = (int)(tinstrument_0.StopLoss * tinstrument_0.CurrSpreadSlow);
					}
					double num11 = 0.0;
					double num12 = 0.0;
					if (num9 > 0 && fXOrder.HiddenStopLoss < num)
					{
						num11 = (fXOrder.HiddenStopLoss = ((fXOrder.Side != 0) ? (fXOrder.FillPrice + (double)num9 * Math.Pow(10.0, -tinstrument_0.Digits)) : (fXOrder.FillPrice - (double)num9 * Math.Pow(10.0, -tinstrument_0.Digits))));
						WriteLog(Class439.smethod_0(-435370543) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370573) + num11.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435370599) + num3.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits));
					}
					if (num10 > 0 && fXOrder.HiddenTakeProfit < num)
					{
						num12 = (fXOrder.HiddenTakeProfit = ((fXOrder.Side != 0) ? (fXOrder.FillPrice - (double)num10 * Math.Pow(10.0, -tinstrument_0.Digits)) : (fXOrder.FillPrice + (double)num10 * Math.Pow(10.0, -tinstrument_0.Digits))));
						WriteLog(Class439.smethod_0(-435370656) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330784) + num12.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435370599) + num3.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits));
					}
					if (TrailPause == 0 || (DateTime.Now - fXOrder.CreationDate).TotalSeconds > (double)TrailPause)
					{
						if (fXOrder.HiddenStopLoss > num && num8 > 0 && fXOrder.Side == ordSide.BUY && num4 >= (double)num7 && num4 > (double)fXOrder.MaxProfit && num3 > fXOrder.FillPrice + (double)num6 * Math.Pow(10.0, -tinstrument_0.Digits) && fXOrder.HiddenStopLoss < num3 - (double)num8 * Math.Pow(10.0, -tinstrument_0.Digits))
						{
							fXOrder.HiddenStopLoss = num3 - (double)num8 * Math.Pow(10.0, -tinstrument_0.Digits);
							fXOrder.MaxProfit = (int)num4;
							WriteLog(Class439.smethod_0(-435370729) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435370703) + num3.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits));
						}
						if (fXOrder.HiddenStopLoss > num && num8 > 0 && fXOrder.Side == ordSide.SELL && num4 >= (double)num7 && num4 > (double)fXOrder.MaxProfit && num3 < fXOrder.FillPrice - (double)num6 * Math.Pow(10.0, -tinstrument_0.Digits) && fXOrder.HiddenStopLoss > num3 + (double)num8 * Math.Pow(10.0, -tinstrument_0.Digits))
						{
							fXOrder.HiddenStopLoss = num3 + (double)num8 * Math.Pow(10.0, -tinstrument_0.Digits);
							fXOrder.MaxProfit = (int)num4;
							WriteLog(Class439.smethod_0(-435370686) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435370703) + num3.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits));
						}
						if (num6 >= 0 && num8 == 0 && fXOrder.Side == ordSide.BUY && num4 >= (double)num7 && num4 >= (double)num6 && fXOrder.HiddenStopLoss != fXOrder.FillPrice + (double)num6 * Math.Pow(10.0, -tinstrument_0.Digits))
						{
							fXOrder.HiddenStopLoss = fXOrder.FillPrice + (double)num6 * Math.Pow(10.0, -tinstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435370761) + num3.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits));
						}
						if (num6 >= 0 && num8 == 0 && fXOrder.Side == ordSide.SELL && num4 >= (double)num7 && num4 >= (double)num6 && fXOrder.HiddenStopLoss != fXOrder.FillPrice - (double)num6 * Math.Pow(10.0, -tinstrument_0.Digits))
						{
							fXOrder.HiddenStopLoss = fXOrder.FillPrice - (double)num6 * Math.Pow(10.0, -tinstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435370761) + num3.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits));
						}
						if (tinstrument_0.MinProfit < 0.0 && fXOrder.Side == ordSide.BUY && num4 >= (double)num7 && num4 >= (double)num6 && fXOrder.HiddenStopLoss < fXOrder.FillPrice + (double)num6 * Math.Pow(10.0, -tinstrument_0.Digits))
						{
							fXOrder.HiddenStopLoss = fXOrder.FillPrice + (double)num6 * Math.Pow(10.0, -tinstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435370761) + num3.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits));
						}
						if (tinstrument_0.MinProfit < 0.0 && fXOrder.Side == ordSide.SELL && num4 >= (double)num7 && num4 >= (double)num6 && fXOrder.HiddenStopLoss > fXOrder.FillPrice - (double)num6 * Math.Pow(10.0, -tinstrument_0.Digits))
						{
							fXOrder.HiddenStopLoss = fXOrder.FillPrice - (double)num6 * Math.Pow(10.0, -tinstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435370761) + num3.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits));
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (errorCounter < 10)
			{
				WriteLog(Class439.smethod_0(-435317567) + ex.Message);
			}
			errorCounter++;
		}
	}

	private void method_4(FXOrder fxorder_0, TInstrument tinstrument_0)
	{
		if (fxorder_0.HiddenStopLoss != 0.0 && fxorder_0.HiddenTakeProfit != 0.0)
		{
			return;
		}
		double hiddenStopLoss = 0.0;
		double hiddenTakeProfit = 0.0;
		if (SLDelay > 0)
		{
			Thread.Sleep(SLDelay);
		}
		double num = tinstrument_0.StopLoss;
		double num2 = tinstrument_0.TakeProfit;
		if (tinstrument_0.DiffUnits == Class439.smethod_0(-435355256))
		{
			num = fxorder_0.FillPrice * tinstrument_0.StopLoss / 100.0 / Math.Pow(10.0, -tinstrument_0.Digits);
			num2 = fxorder_0.FillPrice * tinstrument_0.TakeProfit / 100.0 / Math.Pow(10.0, -tinstrument_0.Digits);
		}
		if (tinstrument_0.SpreadSL)
		{
			num *= tinstrument_0.CurrSpreadSlow;
		}
		if (fxorder_0.Side == ordSide.BUY)
		{
			if (num != 0.0)
			{
				hiddenStopLoss = fxorder_0.FillPrice - num * Math.Pow(10.0, -tinstrument_0.Digits);
			}
			if (num2 != 0.0)
			{
				hiddenTakeProfit = fxorder_0.FillPrice + num2 * Math.Pow(10.0, -tinstrument_0.Digits);
			}
		}
		else
		{
			if (num != 0.0)
			{
				hiddenStopLoss = fxorder_0.FillPrice + num * Math.Pow(10.0, -tinstrument_0.Digits);
			}
			if (num2 != 0.0)
			{
				hiddenTakeProfit = fxorder_0.FillPrice - num2 * Math.Pow(10.0, -tinstrument_0.Digits);
			}
		}
		fxorder_0.HiddenStopLoss = hiddenStopLoss;
		fxorder_0.HiddenTakeProfit = hiddenTakeProfit;
		WriteLog(Class439.smethod_0(-435364139) + fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435317571) + hiddenStopLoss.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435371008) + hiddenTakeProfit.ToString(Class439.smethod_0(-435409133) + tinstrument_0.Digits) + Class439.smethod_0(-435370989));
	}

	private void method_5(FXSession fxsession_0, FXOrder fxorder_0, TInstrument tinstrument_0)
	{
		if (HardSLFactor == 0 || fxorder_0.ClientOrderId != string.Empty || fxorder_0.APIclientId != string.Empty || (fxsession_0.tradeConnectionType != SessionType.MT4 && fxsession_0.tradeConnectionType != SessionType.MT5) || (fxorder_0.RealStopLoss != 0.0 && fxorder_0.RealTakeProfit != 0.0))
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = (double)HardSLFactor * tinstrument_0.StopLoss;
		double num4 = (double)HardSLFactor * tinstrument_0.TakeProfit;
		if (fxorder_0.Side == ordSide.BUY)
		{
			if (num3 != 0.0)
			{
				num = fxorder_0.FillPrice - num3 * Math.Pow(10.0, -tinstrument_0.Digits);
			}
			if (num4 != 0.0)
			{
				num2 = fxorder_0.FillPrice + num4 * Math.Pow(10.0, -tinstrument_0.Digits);
			}
		}
		else
		{
			if (num3 != 0.0)
			{
				num = fxorder_0.FillPrice + num3 * Math.Pow(10.0, -tinstrument_0.Digits);
			}
			if (num4 != 0.0)
			{
				num2 = fxorder_0.FillPrice - num4 * Math.Pow(10.0, -tinstrument_0.Digits);
			}
		}
		WriteLog(Class439.smethod_0(-435386702) + fxorder_0.ExchangeOrderId + Class439.smethod_0(-435370013) + num.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435370047) + num2.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435356964));
		try
		{
			if (fxsession_0.tradeConnectionType == SessionType.MT4)
			{
				fxorder_0.APIclientId = (fxsession_0.TradeSession as GClass28).orderClient_0.OrderModifyAsync(int.Parse(fxorder_0.ExchangeOrderId), fxorder_0.Symbol, (fxorder_0.Side != 0) ? Op.Sell : Op.Buy, fxorder_0.Volume, fxorder_0.FillPrice, num, num2, default(DateTime)).ToString();
			}
			if (fxsession_0.tradeConnectionType == SessionType.MT5)
			{
				int requestId = (fxsession_0.TradeSession as GClass31).mt5API_0.GetRequestId();
				fxorder_0.APIclientId = requestId.ToString();
				(fxsession_0.TradeSession as GClass31).list_2.Add(requestId);
				(fxsession_0.TradeSession as GClass31).mt5API_0.OrderModifyAsync(requestId, int.Parse(fxorder_0.ExchangeOrderId), fxorder_0.Symbol, fxorder_0.Volume, fxorder_0.FillPrice, (fxorder_0.Side != 0) ? OrderType.Sell : OrderType.Buy, num, num2);
			}
		}
		catch
		{
			fxorder_0.APIclientId = string.Empty;
		}
	}

	public void OnFastNewQuote(GClass47 Symbol)
	{
		TickCounterFast++;
		if ((SlowSession.QuotesSession as GInterface0).Status != 0)
		{
			// No trading without the trade account's prices, but the candles and the fast-feed watch keep
			// going (otherwise the log reports the fast feed as silent and the candles have a hole).
			MarketFastOnly(Symbol);
			return;
		}
		string autoName = AutoMapping ? AutoFastInstrument(Symbol.Name) : null;
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			if (!(lstInstruments[i].Name == Symbol.Name.Replace(Class439.smethod_0(-435412735), string.Empty)) && !(lstInstruments[i].Name == Symbol.Name) && !(autoName != null && lstInstruments[i].Name == autoName))
			{
				continue;
			}
			lstInstruments[i].CurrSpreadFast = (Symbol.double_5 - Symbol.double_4) / Math.Pow(10.0, -lstInstruments[i].Digits);
			if (Math.Abs(lstInstruments[i].CurrAsk) > 1E-05 && Math.Abs(lstInstruments[i].CurrBid) > 1E-05)
			{
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.Standard.ToString())
				{
					lstInstruments[i].CurrBuyDiff = (Symbol.double_5 - lstInstruments[i].CurrAsk) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff = (lstInstruments[i].CurrBid - Symbol.double_4) / Math.Pow(10.0, -lstInstruments[i].Digits);
					if (lstInstruments[i].DiffUnits == Class439.smethod_0(-435355256))
					{
						lstInstruments[i].CurrBuyDiff = 100.0 * (Symbol.double_5 - lstInstruments[i].CurrAsk - lstInstruments[i].SlowAskOffset * Math.Pow(10.0, -lstInstruments[i].Digits)) / lstInstruments[i].CurrAsk;
						lstInstruments[i].CurrSellDiff = 100.0 * (lstInstruments[i].CurrBid - Symbol.double_4 + lstInstruments[i].SlowBidOffset * Math.Pow(10.0, -lstInstruments[i].Digits)) / lstInstruments[i].CurrBid;
					}
				}
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.Reversed.ToString())
				{
					lstInstruments[i].CurrBuyDiff = (Symbol.double_4 - lstInstruments[i].CurrBid) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff = (lstInstruments[i].CurrAsk - Symbol.double_5) / Math.Pow(10.0, -lstInstruments[i].Digits);
					if (lstInstruments[i].DiffUnits == Class439.smethod_0(-435355256))
					{
						lstInstruments[i].CurrBuyDiff = 100.0 * (Symbol.double_4 - lstInstruments[i].CurrBid - lstInstruments[i].SlowAskOffset * Math.Pow(10.0, -lstInstruments[i].Digits)) / lstInstruments[i].CurrBid;
						lstInstruments[i].CurrSellDiff = 100.0 * (lstInstruments[i].CurrAsk - Symbol.double_5 + lstInstruments[i].SlowBidOffset * Math.Pow(10.0, -lstInstruments[i].Digits)) / lstInstruments[i].CurrAsk;
					}
				}
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.SpreadCorrected.ToString())
				{
					lstInstruments[i].CurrBuyDiff = (Symbol.double_4 - lstInstruments[i].CurrAsk) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff = (lstInstruments[i].CurrBid - Symbol.double_5) / Math.Pow(10.0, -lstInstruments[i].Digits);
					if (lstInstruments[i].DiffUnits == Class439.smethod_0(-435355256))
					{
						lstInstruments[i].CurrBuyDiff = 100.0 * (Symbol.double_4 - lstInstruments[i].CurrAsk - lstInstruments[i].SlowAskOffset * Math.Pow(10.0, -lstInstruments[i].Digits)) / lstInstruments[i].CurrBid;
						lstInstruments[i].CurrSellDiff = 100.0 * (lstInstruments[i].CurrBid - Symbol.double_5 + lstInstruments[i].SlowBidOffset * Math.Pow(10.0, -lstInstruments[i].Digits)) / lstInstruments[i].CurrAsk;
					}
				}
				if (lstInstruments[i].DiffUnits == Class439.smethod_0(-435348897))
				{
					if (lstInstruments[i].IncludeSpreadInDiffCalc)
					{
						lstInstruments[i].CurrBuyDiff -= (lstInstruments[i].CurrAsk - lstInstruments[i].CurrBid) / Math.Pow(10.0, -lstInstruments[i].Digits);
						lstInstruments[i].CurrSellDiff -= (lstInstruments[i].CurrAsk - lstInstruments[i].CurrBid) / Math.Pow(10.0, -lstInstruments[i].Digits);
					}
					lstInstruments[i].CurrBuyDiff -= lstInstruments[i].SlowAskOffset;
					lstInstruments[i].CurrSellDiff += lstInstruments[i].SlowBidOffset;
				}
				if (lstInstruments[i].CurrBuyDiff > lstInstruments[i].MaxBuyDiff)
				{
					lstInstruments[i].MaxBuyDiff = lstInstruments[i].CurrBuyDiff;
				}
				if (lstInstruments[i].CurrSellDiff > lstInstruments[i].MaxSellDiff)
				{
					lstInstruments[i].MaxSellDiff = lstInstruments[i].CurrSellDiff;
				}
			}
			MarketFastQuote(lstInstruments[i], Symbol.double_4, Symbol.double_5);
			PartialFastDue(lstInstruments[i]);
			if (copyFrom)
			{
				continue;
			}
			if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast).TotalMinutes > (double)OffsetCalcPeriod)
			{
				lstInstruments[i].TicksFast.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
			}
			if (MaxAccumulatedLots > 0.0)
			{
				lock (object_0)
				{
					CheckForOpen(lstInstruments[i], Symbol.double_4, Symbol.double_5, null, string.Empty);
				}
			}
			else
			{
				CheckForOpen(lstInstruments[i], Symbol.double_4, Symbol.double_5, null, string.Empty);
			}
		}
	}

	public void CheckForOpen(TInstrument Instrument, double Bid, double Ask, TInstrument masterInstrument = null, string masterDirection = "", double masterDiff = 0.0)
	{
		if ((masterInstrument != null && masterInstrument.Name != Instrument.Name) || (SlowSession.QuotesSession as GInterface0).Status != 0 || !Instrument.Enabled || Instrument.ProcessingOrder || Instrument.CloseAll || (Instrument.MaxSpreadFast >= 0.0 && Instrument.CurrSpreadFast >= Instrument.MaxSpreadFast) || (Instrument.MaxSpreadSlow >= 0.0 && Instrument.CurrSpreadSlow >= Instrument.MaxSpreadSlow) || (Instrument.MinSpreadSlow > 0.0 && Instrument.CurrSpreadSlow < Instrument.MinSpreadSlow))
		{
			return;
		}
		if (Instrument.MinSpreadSlow < 0.0)
		{
			double num = Instrument.spreads.Average();
			if (Instrument.CurrSpreadSlow < num + Instrument.MinSpreadSlow)
			{
				return;
			}
		}
		if ((TradePause > 0 && (DateTime.Now - orderLastSentTime).TotalSeconds < (double)(TradePause + 1)) || (MaxDelay > 0 && (DateTime.Now - Instrument.lastTickReceiveTime).TotalMilliseconds > (double)MaxDelay) || (MaxErrors > 0 && ErrorCounter >= MaxErrors) || (Instrument.OffsetCalc && Instrument.OffsetCalcTimeLast == DateTime.MinValue) || (SlowSession.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession.AllowedTradeInterval))
		{
			return;
		}
		try
		{
			if (MaxAccumulatedLots > 0.0)
			{
				for (int i = 0; i < lstInstruments.Count; i++)
				{
					if (lstInstruments[i].ProcessingOrder)
					{
						return;
					}
				}
				if (((IEnumerable<FXOrder>)lstOpenedOrders).Sum((Func<FXOrder, double>)Class651.class651_0.method_0) + Instrument.Lots > MaxAccumulatedLots)
				{
					return;
				}
			}
		}
		catch
		{
		}
		int num2 = 0;
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			string text = Class439.smethod_0(-435317654);
			double num3 = 1000.0;
			num3 = Instrument.DiffToOpen;
			double currBuyDiff = Instrument.CurrBuyDiff;
			double currSellDiff = Instrument.CurrSellDiff;
			double currBid = Instrument.CurrBid;
			double currAsk = Instrument.CurrAsk;
			double currSpreadSlow = Instrument.CurrSpreadSlow;
			empty = GetNameForInstrument(Instrument.Name);
			double slowBidOffset = Instrument.SlowBidOffset;
			double slowAskOffset = Instrument.SlowAskOffset;
			double slippage = Instrument.Slippage;
			empty2 = Instrument.Comment;
			double lots = Instrument.Lots;
			num2++;
			if ((DateTime.Now - orderLastSentTime).TotalSeconds < (double)SlowSession.AllowedTradeInterval)
			{
				return;
			}
			// Trading hours and news filter: applied once there is a signal (so that a blocked signal can be
			// logged), and only evaluated then: most ticks carry no signal. As before, a blocked master does
			// not trigger its copiers.
			string entryKind = null;
			string entryBlock = null;
			string EntryBlockNow()
			{
				if (entryKind == null)
				{
					entryKind = "hours";
					entryBlock = EntryTimeBlock();
					if (entryBlock == null)
					{
						entryKind = "news";
						entryBlock = EntryNewsBlock(Instrument);
					}
				}
				return entryBlock;
			}
			num2++;
			bool flag = false;
			double num4 = 0.0;
			double num5 = 0.0;
			num2++;
			// Market filters: DiffToOpen raised to the average candle size, sides allowed by the trend
			// (both have to allow a side: the instrument's direction and the trend).
			MarketCandles.Snapshot market = MarketCandlesUsed ? Instrument.Market.Candles.Get() : null;
			num3 = MarketDiffToOpen(Instrument, market, out double diffFloor);
			MarketTrendSides(market, out bool trendBuy, out bool trendSell);
			bool manualBuy = Instrument.allowedDirection == AllowedOpenDirection.BuyOnly || Instrument.allowedDirection == AllowedOpenDirection.Both;
			bool manualSell = Instrument.allowedDirection == AllowedOpenDirection.SellOnly || Instrument.allowedDirection == AllowedOpenDirection.Both;
			bool allowBuy = manualBuy && trendBuy;
			bool allowSell = manualSell && trendSell;
			string buyText = Class439.smethod_0(-435419836);
			string sellText = Class439.smethod_0(-435419822);
			if (masterInstrument == null)
			{
				if ((currBuyDiff > num3 && !ReverseTrading && allowBuy) || (ReverseTrading && currSellDiff > num3))
				{
					text = buyText;
					flag = true;
					num4 = currBuyDiff;
					num5 = Instrument.CurrAsk;
				}
				if ((currSellDiff > num3 && !ReverseTrading && allowSell) || (ReverseTrading && currBuyDiff > num3))
				{
					text = sellText;
					flag = true;
					num4 = currSellDiff;
					num5 = Instrument.CurrBid;
				}
			}
			else
			{
				text = masterDirection;
				flag = true;
				num4 = masterDiff;
				num5 = ((text == buyText) ? Instrument.CurrAsk : Instrument.CurrBid);
			}
			num2++;
			// DiffLimit applies to the difference itself, also with ReverseTrading (it used to be
			// compared after the sign flip, so it never applied in reverse mode).
			double rawDiff = num4;
			if (ReverseTrading)
			{
				num4 = 0.0 - num4;
			}
			if (Math.Abs(Instrument.DiffLimit) > 0 && rawDiff >= (double)Instrument.DiffLimit)
			{
				return;
			}
			num2++;
			if (!flag || (text == buyText && !allowBuy) || (text == sellText && !allowSell))
			{
				if (TrendFilter && enabled && !(trendBuy && trendSell))
				{
					// Would the instrument's own direction have opened? Then the trend filter stopped it.
					string wouldSide = null;
					double wouldDiff = 0.0;
					if (masterInstrument == null)
					{
						if ((currBuyDiff > num3 && !ReverseTrading && manualBuy) || (ReverseTrading && currSellDiff > num3))
						{
							wouldSide = buyText;
							wouldDiff = ReverseTrading ? currSellDiff : currBuyDiff;
						}
						if ((currSellDiff > num3 && !ReverseTrading && manualSell) || (ReverseTrading && currBuyDiff > num3))
						{
							wouldSide = sellText;
							wouldDiff = ReverseTrading ? currBuyDiff : currSellDiff;
						}
					}
					else
					{
						wouldSide = masterDirection;
						wouldDiff = masterDiff;
					}
					bool manualOk = (wouldSide == buyText && manualBuy) || (wouldSide == sellText && manualSell);
					bool trendStops = (wouldSide == buyText && !trendBuy) || (wouldSide == sellText && !trendSell);
					bool limitOk = !(Math.Abs(Instrument.DiffLimit) > 0 && wouldDiff >= (double)Instrument.DiffLimit);
					if (manualOk && trendStops && limitOk && OpenOrdersFor(empty2, empty) == 0 && EntryBlockNow() == null)
					{
						MarketSkip(Instrument, wouldSide, wouldDiff, "trend", "trend " + TrendName(market.Trend) + ", " + TrendSides(market.Trend));
					}
				}
				return;
			}
			int num6 = OpenOrdersFor(empty2, empty);
			if (num6 < 0)
			{
				return;
			}
			if (EntryBlockNow() != null)
			{
				if (enabled && num6 == 0)
				{
					MarketSkip(Instrument, text, rawDiff, entryKind, entryBlock);
				}
				return;
			}
			if (num6 == 0)
			{
				for (int k = 0; k < arbStrategies.Count; k++)
				{
					if (GClass33.smethod_0(arbStrategies[k]).type != 0)
					{
						continue;
					}
					OneLegStrategy oneLegStrategy = arbStrategies[k] as OneLegStrategy;
					if (oneLegStrategy.copyFrom && !(oneLegStrategy.masterStrategy != label))
					{
						for (int l = 0; l < oneLegStrategy.lstInstruments.Count; l++)
						{
							oneLegStrategy.CheckForOpen(oneLegStrategy.lstInstruments[l], Bid, Ask, Instrument, text, num4);
						}
					}
				}
			}
			if (!enabled)
			{
				return;
			}
			num2++;
			string text2 = ((Instrument.DiffUnits == Class439.smethod_0(-435348897)) ? Class439.smethod_0(-435367051) : Class439.smethod_0(-435411092));
			string text3 = Class439.smethod_0(-435317476) + TickCounterFast + Class439.smethod_0(-435325647) + text + Class439.smethod_0(-435370020) + num4.ToString(text2) + Class439.smethod_0(-435406984) + num3.ToString(text2) + Class439.smethod_0(-435323482) + Instrument.DiffUnits.ToLower() + Class439.smethod_0(-435374090) + Instrument.Name + Class439.smethod_0(-435373624) + Instrument.Comment + Class439.smethod_0(-435317638) + Instrument.CurrSpreadFast.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + currSpreadSlow.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370134) + Bid.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + currBid.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435370115) + Ask.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + currAsk.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435370172) + slowBidOffset.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + slowAskOffset.ToString(Class439.smethod_0(-435367051));
			text3 += MarketSignalNote(Instrument, market, diffFloor);
			if (masterInstrument != null)
			{
				text3 = Class439.smethod_0(-435317695) + num4.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435317714) + Instrument.Name + Class439.smethod_0(-435373624) + Instrument.Comment + Class439.smethod_0(-435317638) + Instrument.CurrSpreadFast.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + currSpreadSlow.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370134) + Bid.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + currBid.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435370115) + Ask.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + currAsk.ToString(Class439.smethod_0(-435410649));
			}
			if (num6 >= 1 || (!(text == Class439.smethod_0(-435419836)) && !(text == Class439.smethod_0(-435419822))))
			{
				return;
			}
			num2++;
			FXOrder fXOrder = new FXOrder();
			fXOrder.TimeSent = DateTime.Now;
			fXOrder.Symbol = empty;
			if (Instrument.LotType == 0)
			{
				fXOrder.Volume = Instrument.Lots;
			}
			else
			{
				fXOrder.Volume = Math.Max(0.01, Math.Round((SlowSession.QuotesSession as GInterface0).GetBalance() / 1000.0 * lots / 100.0, 2));
				if (SlowSession.quoteConnectionType == SessionType.MT4)
				{
					fXOrder.Volume = (SlowSession.QuotesSession as GClass28).method_14(fXOrder.Volume, fXOrder.Symbol);
				}
				if (SlowSession.quoteConnectionType == SessionType.MT5)
				{
					fXOrder.Volume = (SlowSession.QuotesSession as GClass31).method_14(fXOrder.Volume, fXOrder.Symbol);
				}
				else
				{
					fXOrder.Volume = Math.Round(fXOrder.Volume, 2);
				}
			}
			if (text == Class439.smethod_0(-435419836))
			{
				fXOrder.Side = ordSide.BUY;
			}
			else
			{
				fXOrder.Side = ordSide.SELL;
			}
			fXOrder.RequestedPrice = num5;
			double num7 = Instrument.Slippage * Math.Pow(10.0, -Instrument.Digits);
			if (Instrument.DiffUnits == Class439.smethod_0(-435355256))
			{
				num7 = fXOrder.RequestedPrice * Instrument.Slippage / 100.0;
			}
			if (SlowSession.quoteConnectionType == SessionType.MT4)
			{
				num7 = 0.0;
			}
			num2++;
			if (OpenWithLimitOrders)
			{
				fXOrder.Type = ordType.LIMIT;
				fXOrder.TimeInForce = ordTimeInForce.FOK;
				if (fXOrder.Side == ordSide.BUY)
				{
					fXOrder.LimitPrice = num5 + num7;
				}
				else
				{
					fXOrder.LimitPrice = num5 - num7;
				}
				if (LimitOrdersTypeOpen == Class439.smethod_0(-435410784))
				{
					fXOrder.TimeInForce = ordTimeInForce.FOK;
				}
				if (LimitOrdersTypeOpen == Class439.smethod_0(-435410754))
				{
					fXOrder.TimeInForce = ordTimeInForce.IOC;
				}
			}
			else
			{
				fXOrder.Type = ordType.MARKET;
			}
			fXOrder.Slippage = slippage;
			fXOrder.Margin = Leverage;
			fXOrder.CreationDate = DateTime.Now;
			if (RealComments)
			{
				fXOrder.Comment = Instrument.Comment;
			}
			Instrument.ProcessingOrder = true;
			orderLastSentTime = DateTime.Now;
			if (SlowSession.tradeConnectionType == SessionType.CRYPTO_REST)
			{
				fXOrder.ClientOrderId = (Environment.TickCount + Class439.smethod_0(-435413699) + empty2 + Class439.smethod_0(-435413699) + label).GetHashCode().ToString();
			}
			int tickCount = Environment.TickCount;
			if (emulatorMode)
			{
				Instrument.ProcessingOrder = false;
				fXOrder.FillPrice = fXOrder.RequestedPrice;
				fXOrder.Status = ordStatus.FILLED;
				fXOrder.Comment = empty2;
				fXOrder.ExchangeOrderId = Class439.smethod_0(-435317707) + tickCount;
				fXOrder.ClientOrderId = string.Empty;
				PartialInit(fXOrder);
				lstOpenedOrders.Add(fXOrder);
				WriteLog(text3);
				WriteLog(fXOrder.ToString() + Class439.smethod_0(-435325599));
				MarketLogOpen(fXOrder, Instrument);
				method_4(fXOrder, Instrument);
				return;
			}
			num2++;
			double realStopLoss = 0.0;
			double realTakeProfit = 0.0;
			double num8 = (double)HardSLFactor * Instrument.StopLoss;
			double num9 = (double)HardSLFactor * Instrument.TakeProfit;
			if (fXOrder.Side == ordSide.BUY)
			{
				if (num8 != 0.0)
				{
					realStopLoss = fXOrder.RequestedPrice - num8 * Math.Pow(10.0, -Instrument.Digits);
				}
				if (num9 != 0.0)
				{
					realTakeProfit = fXOrder.RequestedPrice + num9 * Math.Pow(10.0, -Instrument.Digits);
				}
			}
			else
			{
				if (num8 != 0.0)
				{
					realStopLoss = fXOrder.RequestedPrice + num8 * Math.Pow(10.0, -Instrument.Digits);
				}
				if (num9 != 0.0)
				{
					realTakeProfit = fXOrder.RequestedPrice - num9 * Math.Pow(10.0, -Instrument.Digits);
				}
			}
			fXOrder.RealTakeProfit = realTakeProfit;
			fXOrder.RealStopLoss = realStopLoss;
			num2++;
			if (!(SlowSession.TradeSession as GInterface0).SendOrder(fXOrder))
			{
				Instrument.ProcessingOrder = false;
				WriteLog(Class439.smethod_0(-435367331));
			}
			else
			{
				Instrument.tempId = fXOrder.ClientOrderId;
				lstOrdersSent.Add(fXOrder);
			}
			num2++;
			int num10 = Environment.TickCount - tickCount;
			WriteLog(text3 + Class439.smethod_0(-435370196) + num10 + Class439.smethod_0(-435380512));
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435370192) + num2 + Class439.smethod_0(-435323240) + ex.Message);
		}
	}

	public bool CloseOrderByMarket(FXOrder OpenOrder)
	{
		Class653 @class = new Class653();
		@class.fxorder_0 = OpenOrder;
		if (@class.fxorder_0 == null)
		{
			return false;
		}
		if (SlowSession == null)
		{
			return false;
		}
		if (SlowSession.QuotesSession == null)
		{
			return false;
		}
		if ((SlowSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
		{
			GClass47 gClass = (SlowSession.QuotesSession as GInterface0).SymbolsList.FirstOrDefault(@class.method_0);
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
			fXOrder.Margin = Leverage;
			if (@class.fxorder_0.Side == ordSide.SELL)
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
			// Claim the order (as the hidden SL/TP path does) so that close-all, the manual close and a slow
			// tick cannot both send a close for it: on FIX the second close would open a reverse position.
			lock (@class.fxorder_0.lockObj)
			{
				if (@class.fxorder_0.ClientOrderId != string.Empty)
				{
					return false;
				}
				@class.fxorder_0.ClientOrderId = Class439.smethod_0(-435416498);
			}
			if (emulatorMode)
			{
				@class.fxorder_0.ClosePrice = fXOrder.RequestedPrice;
				@class.fxorder_0.CloseDate = DateTime.Now;
				WriteLog(Class439.smethod_0(-435364139) + @class.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435317527) + @class.fxorder_0.ClosePrice.ToString(Class439.smethod_0(-435409531)));
				lstHistoryOrders.Add(@class.fxorder_0);
				orderLastSentTime = DateTime.Now;
				lstOpenedOrders.Remove(@class.fxorder_0);
				NewOrder = true;
				if (@class.fxorder_0.Profit != 0.0)
				{
					PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
				}
				else
				{
					@class.fxorder_0.smethod_5(SlowSession, 1.0);
					PnL += @class.fxorder_0.Profit;
				}
				MarketLogClose(@class.fxorder_0, MarketInstrumentFor(@class.fxorder_0.Symbol), @class.fxorder_0.Comission);
				return true;
			}
			if (@class.fxorder_0.Comment != string.Empty)
			{
				lstInstruments.FirstOrDefault(@class.method_1);
			}
			PartialClearInFlight(@class.fxorder_0);
			if (!(SlowSession.TradeSession as GInterface0).CloseOrder(fXOrder))
			{
				@class.fxorder_0.ClientOrderId = string.Empty;
				@class.fxorder_0.errorCounter++;
				return false;
			}
			@class.fxorder_0.ClientOrderId = fXOrder.ClientOrderId;
			@class.fxorder_0.TimeSent = DateTime.Now;
			@class.fxorder_0.Manual = true;
			return true;
		}
		return false;
	}

	private static string[] smethod_0(string string_9, char char_0)
	{
		try
		{
			if (!string_9.Contains(char_0))
			{
				return new string[0];
			}
			List<string> list = new List<string>();
			string text = string.Empty;
			int num = string_9.Length - 1;
			while (num >= 0)
			{
				if (string_9[num] != char_0)
				{
					text = string_9[num] + text;
					num--;
					continue;
				}
				list.Add(text);
				if (num > 0)
				{
					list.Insert(0, string_9.Substring(0, num));
				}
				break;
			}
			return list.ToArray();
		}
		catch
		{
		}
		return new string[0];
	}

	public string GetNameForInstrument(string _name)
	{
		if (_name == string.Empty)
		{
			return string.Empty;
		}
		string text = _name.Replace(Class439.smethod_0(-435412735), string.Empty);
		string result = text + suffix;
		if (useSlash && text.Length == 6)
		{
			result = text.Substring(0, 3) + Class439.smethod_0(-435412735) + text.Substring(3, 3) + suffix;
		}
		int num = 0;
		string[] array;
		while (true)
		{
			if (num < MappingList.Count)
			{
				array = smethod_0(MappingList[num], '=');
				if (array.Length == 2 && array[0] == text)
				{
					break;
				}
				num++;
				continue;
			}
			return (AutoMapping ? AutoSlowName(_name) : null) ?? result;
		}
		return array[1];
	}

	void GInterface3.showStatistics()
	{
		throw new NotImplementedException();
	}

	public void start()
	{
		if (SlowSession == null)
		{
			WriteLog(Class439.smethod_0(-435317758));
			return;
		}
		if (status == StrategyStatus.Running)
		{
			// Restarting would clear ProcessingOrder / tempId of an order in flight (its fill would be
			// lost and the signal could open a second order) and start a second MT5 tick worker.
			WriteLog("Start ignored: the strategy is already running.");
			return;
		}
		concurrentQueue_0 = new ConcurrentQueue<GClass77>();
		cancellationTokenSource_0 = new CancellationTokenSource();
		status = StrategyStatus.Running;
		WriteLog(Class439.smethod_0(-435370479));
		if (timer_0 != null)
		{
			timer_0.Enabled = true;
		}
		connectionStatus_0 = (SlowSession.TradeSession as GInterface0).Status;
		int_20 = 0;
		TickCounterFast = 0;
		foreach (TInstrument lstInstrument in lstInstruments)
		{
			lstInstrument.ProcessingOrder = false;
			lstInstrument.lotsGenerated = false;
			lstInstrument.tempId = string.Empty;
			lstInstrument.OffsetCalcTimeLast = DateTime.MinValue;
			lstInstrument.spreads.Clear();
			lstInstrument.TicksSlow.Clear();
			lstInstrument.TicksFast.Clear();
		}
		useSlash = SlowSession != null && SlowSession.QuotesSession != null && (SlowSession.QuotesSession as GInterface0).SymbolsList.Exists(Class651.class651_0.method_1);
		RefreshAutoMapping();
		MarketStart();
		if (FastSession.quoteConnectionType == SessionType.MT5)
		{
			Task.Run((Action)method_12);
		}
	}

	public void stop()
	{
		status = StrategyStatus.Stopped;
		WriteLog(Class439.smethod_0(-435369476));
		cancellationTokenSource_0.Cancel();
		concurrentQueue_0 = null;
		if (timer_0 != null)
		{
			timer_0.Enabled = false;
		}
	}

	public string connectionsInfo()
	{
		return FastSessionName + Class439.smethod_0(-435369519) + SlowSessionName;
	}

	private void method_6(string string_9)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_9 + Class439.smethod_0(-435316788), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			return;
		}
		for (int i = 0; i < lstOpenedOrders.Count; i++)
		{
			try
			{
				lstOpenedOrders[i].WriteToRegistry(string_9 + Class439.smethod_0(-435316770) + i);
			}
			catch
			{
			}
		}
	}

	public void SaveClosedOrders(bool auto = false)
	{
		try
		{
			if (lstHistoryOrders.Count == 0)
			{
				return;
			}
			string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435325682) + label;
			if (!Directory.Exists(text))
			{
				try
				{
					Directory.CreateDirectory(text);
				}
				catch (Exception ex)
				{
					WriteLog(Class439.smethod_0(-435316829) + label + Class439.smethod_0(-435316833) + ex.Message);
					return;
				}
			}
			string path = text + Class439.smethod_0(-435316883) + DateTime.Now.ToString(Class439.smethod_0(-435316873)) + Class439.smethod_0(-435325814);
			if (auto)
			{
				path = text + Class439.smethod_0(-435316898);
			}
			string text2 = Class439.smethod_0(-435316953);
			for (int i = 0; i < lstHistoryOrders.Count; i++)
			{
				try
				{
					text2 = text2 + lstHistoryOrders[i].ToFileLine(Class439.smethod_0(-435389691)) + Class439.smethod_0(-435405166);
				}
				catch
				{
				}
			}
			File.WriteAllText(path, text2);
		}
		catch
		{
		}
	}

	private void method_7(string string_9)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_9 + Class439.smethod_0(-435316788));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				FXOrder fXOrder = new FXOrder();
				fXOrder.LoadFromRegistry(string_9 + Class439.smethod_0(-435317031) + subKeyNames[i]);
				lstOpenedOrders.Add(fXOrder);
			}
		}
	}

	private void method_8(string string_9)
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			lstInstruments[i].method_0(string_9 + Class439.smethod_0(-435412838) + i);
		}
	}

	private void method_9(string string_9)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_9 + Class439.smethod_0(-435412809));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				TInstrument tInstrument = new TInstrument();
				tInstrument.method_2(string_9 + Class439.smethod_0(-435412880) + subKeyNames[i]);
				lstInstruments.Add(tInstrument);
			}
			lstInstruments.Sort(Class651.class651_0.method_2);
		}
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

	public void CreateMappingList()
	{
		MappingList.Clear();
		string[] array = Mapping.Replace(';', '\n').Split('\n');
		for (int i = 0; i < array.Count(); i++)
		{
			MappingList.Add(array[i]);
		}
		AutoMap.Invalidate();
	}

	public void AssignSessions(List<FXSession> SessionsList)
	{
		foreach (FXSession Sessions in SessionsList)
		{
			if (Sessions.SessionName == FastSessionName)
			{
				FastSession = Sessions;
			}
			if (Sessions.SessionName == SlowSessionName)
			{
				SlowSession = Sessions;
			}
		}
	}

	public void CalcOrderProfit(FXOrder srcOrder)
	{
		if (SlowSession.quoteConnectionType != SessionType.MT4)
		{
			return;
		}
		QuoteClient quoteClient_ = (SlowSession.QuotesSession as GClass28).quoteClient_0;
		if (quoteClient_ == null || !quoteClient_.Connected)
		{
			return;
		}
		try
		{
			TradingAPI.MT4Server.Order[] openedOrders = quoteClient_.GetOpenedOrders();
			foreach (TradingAPI.MT4Server.Order order in openedOrders)
			{
				for (int j = 0; j < lstOpenedOrders.Count; j++)
				{
					if (order.Ticket.ToString() == lstOpenedOrders[j].ExchangeOrderId)
					{
						lstOpenedOrders[j].Profit = order.Profit;
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void CheckForHangedOrders()
	{
		if (!enabled || !AllConnected())
		{
			return;
		}
		if (int_21 > 0)
		{
			WriteLog(Class439.smethod_0(-435371794));
			enabled = false;
			int_21 = 0;
		}
		try
		{
			lstOpenedOrders.RemoveAll(Class651.class651_0.method_3);
		}
		catch
		{
		}
		using List<FXOrder>.Enumerator enumerator = lstOpenedOrders.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Class652 @class = new Class652();
			@class.fxorder_0 = enumerator.Current;
			if ((@class.fxorder_0.ClientOrderId != string.Empty || @class.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - @class.fxorder_0.TimeSent).TotalSeconds > 120.0)
			{
				int_21++;
				WriteLog(Class439.smethod_0(-435371861) + @class.fxorder_0.ExchangeOrderId.ToString());
				if ((Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).gclass32_0.bool_2)
				{
					pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435371897), Class439.smethod_0(-435364538) + label + Class439.smethod_0(-435371883) + @class.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371967)));
				}
				@class.fxorder_0.ClientOrderId = string.Empty;
				@class.fxorder_0.CloseOrderId = string.Empty;
				@class.fxorder_0.errorCounter++;
				TInstrument tInstrument = lstInstruments.FirstOrDefault(@class.method_0);
				if (tInstrument != null)
				{
					tInstrument.ProcessingOrder = false;
					tInstrument.tempId = string.Empty;
				}
			}
		}
	}

	private void method_10()
	{
		FXSession slowSession = SlowSession;
		if (!enabled || emulatorMode || slowSession == null || (slowSession.quoteConnectionType != SessionType.MT4 && slowSession.quoteConnectionType != SessionType.MT5) || (slowSession.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		for (int i = 0; i < lstOpenedOrders.Count; i++)
		{
			FXOrder fXOrder = lstOpenedOrders[i];
			if (slowSession.quoteConnectionType == SessionType.MT4 && GClass13.smethod_8(slowSession.QuotesSession as GClass28, fXOrder, lstOpenedOrders))
			{
				WriteLog(fXOrder?.ToString() + Class439.smethod_0(-435370322));
				i = -1;
			}
			if (slowSession.quoteConnectionType == SessionType.MT5 && GClass13.smethod_9(slowSession.QuotesSession as GClass31, fXOrder, lstOpenedOrders))
			{
				WriteLog(fXOrder?.ToString() + Class439.smethod_0(-435370322));
				i = -1;
			}
		}
	}

	public void CheckEquity()
	{
		try
		{
			if (!enabled || !EnableEquityControl || (SlowSession.QuotesSession as GInterface0).Status != 0)
			{
				return;
			}
			double num = 0.0;
			try
			{
				num = (SlowSession.QuotesSession as GInterface0).GetEquity();
			}
			catch
			{
			}
			if (!(num < 1.0))
			{
				double num2 = num;
				double num3 = (1.0 - num2 / TotalInitialEquity) * 100.0;
				if (MaxEquityLossPercent > 0 && num3 > (double)MaxEquityLossPercent)
				{
					WriteLog(Class439.smethod_0(-435371045) + num2.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435317080) + ((double)(100 - MaxEquityLossPercent) * TotalInitialEquity / 100.0).ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435317127) + num.ToString(Class439.smethod_0(-435391441)));
					TotalInitialEquity = 0.0;
					EnableEquityControl = false;
					enabled = false;
					CloseAllPositions();
				}
				if (MaxEquityLossValue > 0 && TotalInitialEquity - num2 > (double)MaxEquityLossValue)
				{
					WriteLog(Class439.smethod_0(-435371045) + num2.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435317080) + (TotalInitialEquity - (double)MaxEquityLossValue).ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435317127) + num.ToString(Class439.smethod_0(-435391441)));
					TotalInitialEquity = 0.0;
					EnableEquityControl = false;
					enabled = false;
					CloseAllPositions();
				}
				if (EquityLowBarrrier > 0 && num2 < (double)EquityLowBarrrier)
				{
					WriteLog(Class439.smethod_0(-435371171) + num2.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435317178) + EquityLowBarrrier.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435316247) + num.ToString(Class439.smethod_0(-435391441)));
					TotalInitialEquity = 0.0;
					EnableEquityControl = false;
					enabled = false;
					CloseAllPositions();
				}
			}
			else
			{
				MarketEquityUnknown();
			}
		}
		catch (Exception)
		{
		}
	}

	public bool MaxSpreadViolated()
	{
		foreach (TInstrument lstInstrument in lstInstruments)
		{
			if (lstInstrument.MaxSpreadSlow > 0.0 && !(lstInstrument.CurrSpreadSlow < lstInstrument.MaxSpreadSlow))
			{
				return true;
			}
		}
		return false;
	}

	public void CloseAllPositions()
	{
		WriteLog(Class439.smethod_0(-435369773));
		new Thread(method_13).Start();
	}

	public bool CheckForCloseAll(TInstrument instr)
	{
		if ((SlowSession.QuotesSession as GInterface0).Status != 0)
		{
			return false;
		}
		if (!instr.CloseAll)
		{
			return false;
		}
		string nameForInstrument = GetNameForInstrument(instr.Name);
		List<FXOrder> list = new List<FXOrder>();
		for (int i = 0; i < lstOpenedOrders.Count; i++)
		{
			if (GClass86.smethod_2(lstOpenedOrders[i].Comment, instr.Comment) && lstOpenedOrders[i].Symbol == nameForInstrument)
			{
				list.Add(lstOpenedOrders[i]);
			}
		}
		if (list.Count == 0)
		{
			instr.CloseAll = false;
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < list.Count)
			{
				if (list[num] != null)
				{
					if (list[num].ClientOrderId != string.Empty)
					{
						break;
					}
					if (list[num].IsVirtual)
					{
						lstOpenedOrders.Remove(list[num]);
						WriteLog(Class439.smethod_0(-435316234) + list[num].ToString() + Class439.smethod_0(-435370294));
					}
					else
					{
						CloseOrderByMarket(list[num]);
					}
				}
				num++;
				continue;
			}
			return true;
		}
		return true;
	}

	public void ApplySymbolTemplate()
	{
		GForm50 gForm = new GForm50(Class439.smethod_0(-435316263));
		if (gForm.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] array = File.ReadAllLines(Class439.smethod_0(-435316295) + gForm.string_0, Encoding.ASCII);
		foreach (string text in array)
		{
			if (!text.Trim().StartsWith(Class439.smethod_0(-435370914)))
			{
				TInstrument tInstrument = new TInstrument();
				tInstrument.ReadFromString(text);
				lstInstruments.Add(tInstrument);
			}
		}
	}

	public double GetTotalEquity()
	{
		if (SlowSession != null && SlowSession.QuotesSession != null)
		{
			return (SlowSession.QuotesSession as GInterface0).GetEquity();
		}
		return 0.0;
	}

	public string getEquityPerBroker()
	{
		if (SlowSession != null && SlowSession.QuotesSession != null)
		{
			return (SlowSession.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441));
		}
		return string.Empty;
	}

	public string getEquityPercentPerBroker()
	{
		return Class439.smethod_0(-435369758);
	}

	public double getCurrentPnL()
	{
		double num = PnL;
		try
		{
			if (lstOpenedOrders.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders).Sum((Func<FXOrder, double>)Class651.class651_0.method_4);
			}
		}
		catch
		{
		}
		return num;
	}

	public bool AllConnected()
	{
		if (SlowSession == null)
		{
			return false;
		}
		if ((SlowSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED)
		{
			return (SlowSession.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED;
		}
		return false;
	}

	private void method_11()
	{
		GClass30.smethod_12(label, ActivityLog, string.Empty, bool_0: true);
	}

	private void method_12()
	{
		method_1(cancellationTokenSource_0.Token);
	}

	private void method_13()
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			lstInstruments[i].CloseAll = true;
			CheckForCloseAll(lstInstruments[i]);
		}
	}
}
