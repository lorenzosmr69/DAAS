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

namespace DAAS.Strategies.OneLegMartingale;

public partial class OneLegRCStrategy : GInterface3
{
	private sealed class Class654
	{
		public OneLegRCStrategy oneLegRCStrategy_0;

		public Class659 class659_0;

		internal void method_0()
		{
			for (int i = 0; i < oneLegRCStrategy_0.lstInstruments.Count; i++)
			{
				if (!(class659_0.tinstrument_0.Name != oneLegRCStrategy_0.lstInstruments[i].Name) || !(class659_0.tinstrument_0.Comment != oneLegRCStrategy_0.lstInstruments[i].Comment))
				{
					oneLegRCStrategy_0.CheckForCloseSlaveOrder(oneLegRCStrategy_0.lstInstruments[i], class659_0.fxorder_0.level);
				}
			}
		}
	}

	private sealed class Class655
	{
		public int int_0;

		public Class660 class660_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			return fxorder_0.level == class660_0.list_0[int_0].level;
		}
	}

	private sealed class Class656
	{
		public FXOrder fxorder_0;

		internal bool method_0(FXOrder fxorder_1)
		{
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
			return fxorder_1.APIclientId == fxorder_0.APIclientId;
		}

		internal bool method_5(FXOrder fxorder_1)
		{
			if (fxorder_1.Symbol == fxorder_0.Symbol)
			{
				return fxorder_1.Comment == fxorder_0.Comment;
			}
			return false;
		}
	}

	private sealed class Class657
	{
		public FXOrder fxorder_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == fxorder_0.Symbol;
		}
	}

	private sealed class Class658
	{
		public int int_0;

		public Class663 class663_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			return fxorder_0.level == class663_0.list_0[int_0].level;
		}
	}

	private sealed class Class659
	{
		public TInstrument tinstrument_0;

		public FXOrder fxorder_0;
	}

	private sealed class Class660
	{
		public TInstrument tinstrument_0;

		public string string_0;

		public string string_1;

		public List<FXOrder> list_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == tinstrument_0.Comment)
			{
				return fxorder_0.Symbol == string_0;
			}
			return false;
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == tinstrument_0.Comment)
			{
				return fxorder_0.Symbol == string_1;
			}
			return false;
		}
	}

	[Serializable]
	private sealed class Class661
	{
		public static readonly Class661 class661_0 = new Class661();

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

	private sealed class Class662
	{
		public string string_0;

		public string string_1;

		internal bool method_0(FXOrder fxorder_0)
		{
			if (GClass86.smethod_2(fxorder_0.Comment, string_0))
			{
				return fxorder_0.Symbol == string_1;
			}
			return false;
		}
	}

	private sealed class Class663
	{
		public TInstrument tinstrument_0;

		public string string_0;

		public string string_1;

		public List<FXOrder> list_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == tinstrument_0.Comment)
			{
				return fxorder_0.Symbol == string_0;
			}
			return false;
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == tinstrument_0.Comment)
			{
				return fxorder_0.Symbol == string_1;
			}
			return false;
		}
	}

	private sealed class Class664
	{
		public FXOrder fxorder_0;

		public Class666 class666_0;

		internal bool method_0(FXOrder fxorder_1)
		{
			if (fxorder_1.Symbol == class666_0.string_0 && fxorder_1.Comment == class666_0.tinstrument_0.Comment)
			{
				return fxorder_1.level > fxorder_0.level;
			}
			return false;
		}

		internal bool method_1(FXOrder fxorder_1)
		{
			if (fxorder_1.Symbol == class666_0.string_0 && fxorder_1.Comment == class666_0.tinstrument_0.Comment)
			{
				return fxorder_1.level > fxorder_0.level;
			}
			return false;
		}
	}

	private sealed class Class665
	{
		public int int_0;

		public OneLegRCStrategy oneLegRCStrategy_0;

		internal bool method_0(TInstrument tinstrument_0)
		{
			if (tinstrument_0.Comment == oneLegRCStrategy_0.lstInstruments[int_0].Comment)
			{
				return tinstrument_0.Name == oneLegRCStrategy_0.lstInstruments[int_0].Name;
			}
			return false;
		}
	}

	private sealed class Class666
	{
		public TInstrument tinstrument_0;

		public string string_0;
	}

	private sealed class Class667
	{
		public FXOrder fxorder_0;

		internal bool method_0(TInstrument tinstrument_0)
		{
			return tinstrument_0.tempId == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class668
	{
		public OneLegRCStrategy oneLegRCStrategy_0;

		public TInstrument tinstrument_0;

		internal void method_0()
		{
			for (int i = 0; i < oneLegRCStrategy_0.lstInstruments.Count; i++)
			{
				if (oneLegRCStrategy_0.lstInstruments[i].Enabled && (!(tinstrument_0.Name != oneLegRCStrategy_0.lstInstruments[i].Name) || !(tinstrument_0.Comment != oneLegRCStrategy_0.lstInstruments[i].Comment)))
				{
					oneLegRCStrategy_0.lstInstruments[i].CloseAll = true;
					oneLegRCStrategy_0.WriteLog(Class439.smethod_0(-435316443) + oneLegRCStrategy_0.lstInstruments[i].Name + Class439.smethod_0(-435406984) + oneLegRCStrategy_0.lstInstruments[i].Comment + Class439.smethod_0(-435406992));
					oneLegRCStrategy_0.CheckForCloseAll(oneLegRCStrategy_0.lstInstruments[i]);
				}
			}
		}
	}

	private sealed class Class669
	{
		public int int_0;

		public OneLegRCStrategy oneLegRCStrategy_0;

		internal bool method_0(TInstrument tinstrument_0)
		{
			if (tinstrument_0.Comment == oneLegRCStrategy_0.lstInstruments[int_0].Comment)
			{
				return tinstrument_0.Name == oneLegRCStrategy_0.lstInstruments[int_0].Name;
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

	private StrategyType strategyType_0 = StrategyType.OneLegRC;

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

	private int int_8;

	private double double_1;

	private bool bool_5;

	private string string_5 = string.Empty;

	private bool bool_6;

	private string string_6 = string.Empty;

	private int int_9 = 1;

	private int int_10;

	private bool bool_7;

	private int int_11;

	private bool bool_8;

	private int int_12;

	private int int_13;

	private bool bool_9;

	private double double_2;

	private double double_3;

	private double double_4;

	private bool bool_10;

	private bool bool_11;

	private double double_5;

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

	private int int_14 = 2;

	private int int_15 = 60;

	private int int_16;

	private bool bool_12;

	private bool bool_13;

	private bool bool_14;

	private string string_7 = Class439.smethod_0(-435410784);

	private string string_8 = Class439.smethod_0(-435410784);

	private UsedPrice usedPrice_0;

	private int int_17;

	private int int_18 = 5;

	private int int_19 = 30000;

	private int int_20;

	public int ErrorCounter;

	private int int_21;

	public volatile int TickCounterFast;

	public int MaxConsecutiveLoseOrders;

	public int ConsecutiveLoseOrdersCounter;

	public int SLDelay;

	public TimeSpan ServerTimeShiftFromLocal;

	public DateTime alertLastSentTime = DateTime.MinValue;

	public DateTime orderLastSentTime = DateTime.MinValue;

	public DateTime orderLastCheckTime = DateTime.MinValue;

	private GForm22 gform22_0;

	private object object_0 = new object();

	public bool useSlash;

	private System.Timers.Timer timer_0;

	private int int_22;

	private Random random_0 = new Random(Environment.TickCount);

	private ConnectionStatus connectionStatus_0;

	private string string_9 = Class439.smethod_0(-435316505);

	private ConcurrentQueue<GClass77> concurrentQueue_0;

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

	public int MaxEquityValue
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

	public int EquityLowBarrrier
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

	public bool copyOpenFrom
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

	public string masterOpenStrategy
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

	public bool copyCloseFrom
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

	public string masterCloseStrategy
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

	public int MaxOrdersTotal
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

	public int Leverage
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

	public bool emulatorMode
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

	public int HardSLFactor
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

	public bool RealComments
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

	public int randomTimeCorrectionFrom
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

	public int randomTimeCorrectionTo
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

	public bool randomLots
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
			return bool_10;
		}
		[CompilerGenerated]
		set
		{
			bool_10 = value;
		}
	}

	public bool IgnoreMinTimeSL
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

	public double increaseRatio
	{
		[CompilerGenerated]
		get
		{
			return double_5;
		}
		[CompilerGenerated]
		set
		{
			double_5 = value;
		}
	}

	public int OffsetCalcPeriod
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

	public int OffsetCalcInterval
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

	public int OffsetCalcMinticks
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

	public bool VerboseOffsetToLog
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

	public bool OpenWithLimitOrders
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

	public bool CloseWithLimitOrders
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

	public string LimitOrdersTypeOpen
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

	public string LimitOrdersTypeClose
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
			return int_17;
		}
		[CompilerGenerated]
		set
		{
			int_17 = value;
		}
	}

	public int LevelFinish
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

	public int MaxDelay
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

	public int MaxErrors
	{
		[CompilerGenerated]
		get
		{
			return int_20;
		}
		[CompilerGenerated]
		set
		{
			int_20 = value;
		}
	}

	public OneLegRCStrategy(List<PendingAlert> _pendingAlerts)
	{
		pendingAlerts = _pendingAlerts;
		lstOpenedOrders = new List<FXOrder>();
		lstOrdersSent = new List<FXOrder>();
		lstHistoryOrders = new List<FXOrder>();
		lstInstruments = new List<TInstrument>();
		MappingList = new List<string>();
		ActivityLog = new List<string>();
		label = string_9 + Guid.NewGuid().ToString();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
	}

	public OneLegRCStrategy(OneLegRCStrategy srcStrategy)
	{
		lstOpenedOrders = new List<FXOrder>();
		lstOrdersSent = new List<FXOrder>();
		lstHistoryOrders = new List<FXOrder>();
		lstInstruments = new List<TInstrument>();
		MappingList = new List<string>();
		ActivityLog = new List<string>();
		PropertyInfo[] properties = typeof(OneLegRCStrategy).GetProperties();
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
			label = string_9 + Guid.NewGuid().ToString();
		}
		for (int j = 0; j < srcStrategy.lstInstruments.Count; j++)
		{
			lstInstruments.Add(new TInstrument(srcStrategy.lstInstruments[j]));
		}
		timer_0 = new System.Timers.Timer(100.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		pendingAlerts = srcStrategy.pendingAlerts;
	}

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (ActivityLog.Count > 1000)
		{
			Task.Factory.StartNew(method_13);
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
			method_11();
			orderLastCheckTime = DateTime.Now;
		}
		CheckEquity();
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			if (lstInstruments[i].CloseAll)
			{
				CheckForCloseAll(lstInstruments[i]);
			}
		}
		method_12();
	}

	public void editParameters(List<object> _arbStrategies, List<FXSession> SessionsList, string p_Permissions, GClass57 pGlobalTranslater)
	{
		if (gform22_0 == null)
		{
			gform22_0 = new GForm22(_arbStrategies, this, p_Permissions, SessionsList, pGlobalTranslater);
			if (p_Permissions[15] == '1')
			{
				gform22_0.Icon = Class492.smethod_3();
			}
			if (p_Permissions[21] == '1')
			{
				gform22_0.Icon = Class492.smethod_12();
			}
			if (p_Permissions[24] == '1')
			{
				gform22_0.Icon = Class492.smethod_10();
			}
			gform22_0.FormClosed += gform22_0_FormClosed;
			gform22_0.Show();
		}
		else
		{
			if (gform22_0.WindowState == FormWindowState.Minimized)
			{
				gform22_0.WindowState = FormWindowState.Normal;
			}
			gform22_0.BringToFront();
		}
	}

	private void gform22_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform22_0 = null;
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
			MaxEquityValue = int.Parse(registryKey.GetValue(Class439.smethod_0(-435316492), Class439.smethod_0(-435408758)).ToString());
			EquityLowBarrrier = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366287), Class439.smethod_0(-435408758)).ToString());
			MaxAccumulatedLots = double.Parse(registryKey.GetValue(Class439.smethod_0(-435318028), Class439.smethod_0(-435408758)).ToString());
			MaxDelay = int.Parse(registryKey.GetValue(Class439.smethod_0(-435318051), Class439.smethod_0(-435318100)).ToString());
			MaxErrors = int.Parse(registryKey.GetValue(Class439.smethod_0(-435318088), Class439.smethod_0(-435408758)).ToString());
			MaxConsecutiveLoseOrders = int.Parse(registryKey.GetValue(Class439.smethod_0(-435318136), Class439.smethod_0(-435408758)).ToString());
			SLDelay = int.Parse(registryKey.GetValue(Class439.smethod_0(-435318165), Class439.smethod_0(-435408758)).ToString());
			masterOpenStrategy = registryKey.GetValue(Class439.smethod_0(-435316519), string.Empty).ToString();
			masterCloseStrategy = registryKey.GetValue(Class439.smethod_0(-435316570), string.Empty).ToString();
			copyOpenFrom = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435316596), Class439.smethod_0(-435413510)).ToString());
			copyCloseFrom = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435316589), Class439.smethod_0(-435413510)).ToString());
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
			increaseRatio = double.Parse(registryKey.GetValue(Class439.smethod_0(-435316633), Class439.smethod_0(-435408758)).ToString());
			method_8(Key);
			method_10(Key);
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
			registryKey.SetValue(Class439.smethod_0(-435316492), MaxEquityValue);
			registryKey.SetValue(Class439.smethod_0(-435366287), EquityLowBarrrier);
			registryKey.SetValue(Class439.smethod_0(-435318028), MaxAccumulatedLots);
			registryKey.SetValue(Class439.smethod_0(-435318051), MaxDelay);
			registryKey.SetValue(Class439.smethod_0(-435318088), MaxErrors);
			registryKey.SetValue(Class439.smethod_0(-435318136), MaxConsecutiveLoseOrders);
			registryKey.SetValue(Class439.smethod_0(-435318165), SLDelay);
			registryKey.SetValue(Class439.smethod_0(-435316519), masterOpenStrategy);
			registryKey.SetValue(Class439.smethod_0(-435316570), masterCloseStrategy);
			registryKey.SetValue(Class439.smethod_0(-435316596), copyOpenFrom);
			registryKey.SetValue(Class439.smethod_0(-435316589), copyCloseFrom);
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
			registryKey.SetValue(Class439.smethod_0(-435316633), increaseRatio);
			registryKey.SetValue(Class439.smethod_0(-435313010), DisableTradingAfterDisconnect);
			registryKey.SetValue(Class439.smethod_0(-435318249), IgnoreMinTimeSL);
			registryKey.SetValue(Class439.smethod_0(-435365858), randomTimeCorrectionFrom);
			registryKey.SetValue(Class439.smethod_0(-435364871), randomTimeCorrectionTo);
			method_7(Key);
			method_9(Key);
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
		Class656 @class = new Class656();
		@class.fxorder_0 = order;
		if (@class.fxorder_0.Status != ordStatus.FILLED && @class.fxorder_0.Status != ordStatus.REJECTED && @class.fxorder_0.Status != ordStatus.CANCELED && @class.fxorder_0.Status != ordStatus.CLOSED && @class.fxorder_0.Status != ordStatus.CLOSED_BY_SL && @class.fxorder_0.Status != ordStatus.MODIFIED)
		{
			return false;
		}
		if (@class.fxorder_0.Status != ordStatus.OPENED && @class.fxorder_0.Status != 0 && @class.fxorder_0.Status != ordStatus.PENDING_CLOSE)
		{
			if (@class.fxorder_0.Status == ordStatus.FILLED && lstHistoryOrders != null && lstHistoryOrders.Exists(@class.method_0))
			{
				return false;
			}
			if (session == SlowSession)
			{
				FXOrder fXOrder = lstOrdersSent.FirstOrDefault(@class.method_1);
				FXOrder fXOrder2 = lstOpenedOrders.FirstOrDefault(@class.method_2);
				TInstrument tInstrument = lstInstruments.FirstOrDefault(@class.method_3);
				if (@class.fxorder_0.APIclientId != string.Empty)
				{
					FXOrder fXOrder3 = lstOpenedOrders.FirstOrDefault(@class.method_4);
					if (@class.fxorder_0.Status == ordStatus.MODIFIED && fXOrder3 != null)
					{
						fXOrder3.APIclientId = string.Empty;
						fXOrder3.RealStopLoss = @class.fxorder_0.StopPrice;
						fXOrder3.RealTakeProfit = @class.fxorder_0.LimitPrice;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder3.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder3.Symbol + Class439.smethod_0(-435365148) + @class.fxorder_0.StopPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365179) + @class.fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365163));
						return true;
					}
				}
				if (tInstrument == null && fXOrder2 != null && fXOrder2.Manual)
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
					return true;
				}
				if (tInstrument != null)
				{
					if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
					{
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
						if (@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435410300)) || @class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435364397)) || @class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435375533)))
						{
							WriteLog(Class439.smethod_0(-435316661) + tInstrument.Name + Class439.smethod_0(-435373624) + tInstrument.Comment + Class439.smethod_0(-435316677));
							checkForCloseAllOrdersOnSlaves(tInstrument);
							tInstrument.CloseAll = true;
							CheckForCloseAll(tInstrument);
							tInstrument.Enabled = false;
						}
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
						int_22 = 0;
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
						return true;
					}
					if ((@class.fxorder_0.Status == ordStatus.FILLED || (@class.fxorder_0.Status == ordStatus.CANCELED && @class.fxorder_0.FilledQty > 0.0)) && fXOrder2 == null)
					{
						ErrorCounter = 0;
						if (tInstrument != null)
						{
							tInstrument.ProcessingOrder = false;
							tInstrument.tempId = string.Empty;
						}
						int slippageOpen = 0;
						int num = 0;
						if (fXOrder != null)
						{
							int executionTimeOpen = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
							@class.fxorder_0.ExecutionTimeOpen = executionTimeOpen;
							slippageOpen = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -tInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tInstrument.Digits))));
							num = fXOrder.level;
						}
						@class.fxorder_0.SlippageOpen = slippageOpen;
						@class.fxorder_0.Comment = tInstrument.Comment;
						if (@class.fxorder_0.FilledQty > 0.0)
						{
							@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
						}
						lstOpenedOrders.Add(@class.fxorder_0);
						try
						{
							int num2 = lstOpenedOrders.Count(@class.method_5);
							@class.fxorder_0.level = ((num == 0) ? num2 : num);
						}
						catch (Exception)
						{
							WriteLog(Class439.smethod_0(-435316705) + @class.fxorder_0.ExchangeOrderId);
						}
						NewOrder = true;
						orderLastSentTime = DateTime.Now;
						@class.fxorder_0.ClientOrderId = string.Empty;
						WriteLog(@class.fxorder_0.ToString() + Class439.smethod_0(-435317463) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen + Class439.smethod_0(-435364789));
						if (randomTimeCorrectionTo > 0)
						{
							@class.fxorder_0.int_10 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
						}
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
			Thread.Sleep(1);
		}
	}

	public void ProcessTick(FXSession session, GClass47 Symbol)
	{
		if (session == SlowSession || session == FastSession)
		{
			GClass77 item = new GClass77(session, Symbol);
			concurrentQueue_0.Enqueue(item);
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
			int_21++;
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

	private void method_3(TInstrument tinstrument_0, string string_10, double double_6, double double_7)
	{
		Class666 @class = new Class666();
		@class.tinstrument_0 = tinstrument_0;
		if (@class.tinstrument_0.CloseAll || @class.tinstrument_0.ProcessingOrder)
		{
			return;
		}
		try
		{
			@class.string_0 = string_10;
			double num = Math.Pow(10.0, -@class.tinstrument_0.Digits - 1);
			double num2 = (double_6 - double_7) / Math.Pow(10.0, -@class.tinstrument_0.Digits);
			for (int i = 0; i < lstOpenedOrders.Count; i++)
			{
				Class664 class2 = new Class664();
				class2.class666_0 = @class;
				if (class2.class666_0.tinstrument_0.CloseAll || class2.class666_0.tinstrument_0.ProcessingOrder)
				{
					continue;
				}
				class2.fxorder_0 = lstOpenedOrders[i];
				class2.fxorder_0.smethod_5(SlowSession, 1.0);
				if (copyCloseFrom)
				{
					break;
				}
				if (class2.class666_0.tinstrument_0.IsMartingale && lstOpenedOrders.Exists(class2.method_0))
				{
					continue;
				}
				lock (class2.fxorder_0.lockObj)
				{
					if (class2.fxorder_0.Symbol != class2.class666_0.string_0 || class2.fxorder_0.ClientOrderId != string.Empty)
					{
						continue;
					}
					double num3;
					double num4;
					if (class2.fxorder_0.Side == ordSide.BUY)
					{
						num3 = double_7;
						num4 = (double_7 - class2.fxorder_0.FillPrice) / Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits);
					}
					else
					{
						num3 = double_6;
						num4 = (class2.fxorder_0.FillPrice - double_6) / Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits);
					}
					if (Math.Abs(num3) < 1E-05)
					{
						continue;
					}
					int num5 = 0;
					for (int j = 0; j < lstOpenedOrders.Count; j++)
					{
						if (lstOpenedOrders[j].Symbol == class2.class666_0.string_0 && lstOpenedOrders[j].Comment == class2.class666_0.tinstrument_0.Comment)
						{
							num5++;
						}
					}
					bool flag = class2.fxorder_0.HiddenStopLoss > 1E-05 && ((class2.fxorder_0.Side == ordSide.BUY && !(class2.fxorder_0.HiddenStopLoss < num3)) || (class2.fxorder_0.Side == ordSide.SELL && class2.fxorder_0.HiddenStopLoss <= num3));
					bool flag2 = class2.fxorder_0.HiddenTakeProfit != 0.0 && ((class2.fxorder_0.Side == ordSide.BUY && !(num3 < class2.fxorder_0.HiddenTakeProfit)) || (class2.fxorder_0.Side == ordSide.SELL && num3 <= class2.fxorder_0.HiddenTakeProfit));
					bool flag3 = !class2.class666_0.tinstrument_0.IsMartingale && class2.class666_0.tinstrument_0.OrderLifeTime > 0 && num5 == 1 && (DateTime.Now - class2.fxorder_0.CreationDate).TotalSeconds >= (double)class2.class666_0.tinstrument_0.OrderLifeTime;
					if (flag || flag2 || flag3)
					{
						if ((num5 == 1 && (DateTime.Now - class2.fxorder_0.CreationDate).TotalSeconds < (double)(MinOrdLifetime + class2.fxorder_0.int_10) && (!flag || (flag && !IgnoreMinTimeSL))) || (SlowSession.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession.AllowedTradeInterval))
						{
							continue;
						}
						if (flag && class2.class666_0.tinstrument_0.IsMartingale)
						{
							if (num5 == 1 && num4 > 0.0)
							{
								string logRecord = Class439.smethod_0(-435315723) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435315754) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371362) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371397) + num2.ToString(Class439.smethod_0(-435409158));
								WriteLog(logRecord);
								checkForCloseAllOrdersOnSlaves(class2.class666_0.tinstrument_0);
								class2.class666_0.tinstrument_0.CloseAll = true;
								CheckForCloseAll(class2.class666_0.tinstrument_0);
							}
							else if (num5 < class2.class666_0.tinstrument_0.TradesDeep)
							{
								FXOrder fXOrder = new FXOrder(class2.fxorder_0);
								fXOrder.ClientOrderId = Environment.TickCount + Class439.smethod_0(-435370217) + class2.fxorder_0.ExchangeOrderId;
								fXOrder.Status = ordStatus.PENDING;
								fXOrder.LimitPrice = 0.0;
								fXOrder.StopPrice = 0.0;
								fXOrder.TimeInForce = ordTimeInForce.GTC;
								fXOrder.Type = ordType.MARKET;
								fXOrder.Volume = class2.fxorder_0.Volume * class2.class666_0.tinstrument_0.LotMultiplier;
								fXOrder.Slippage = 100000.0;
								fXOrder.CreationDate = DateTime.Now;
								fXOrder.Margin = Leverage;
								fXOrder.Comment = (RealComments ? class2.class666_0.tinstrument_0.Comment : string.Empty);
								if (class2.fxorder_0.Side == ordSide.BUY)
								{
									class2.fxorder_0.RequestedPrice = Math.Round(double_7, class2.class666_0.tinstrument_0.Digits);
									fXOrder.RequestedPrice = Math.Round(double_7, class2.class666_0.tinstrument_0.Digits);
								}
								else
								{
									class2.fxorder_0.RequestedPrice = Math.Round(double_6, class2.class666_0.tinstrument_0.Digits);
									fXOrder.RequestedPrice = Math.Round(double_6, class2.class666_0.tinstrument_0.Digits);
								}
								class2.class666_0.tinstrument_0.ProcessingOrder = true;
								orderLastSentTime = DateTime.Now;
								string logRecord2 = Class439.smethod_0(-435315783) + class2.fxorder_0.ExchangeOrderId + Class439.smethod_0(-435315810) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371362) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435315871) + num2.ToString(Class439.smethod_0(-435409158));
								for (int k = 0; k < arbStrategies.Count; k++)
								{
									if (GClass33.smethod_0(arbStrategies[k]).type != StrategyType.OneLegRC)
									{
										continue;
									}
									OneLegRCStrategy oneLegRCStrategy = arbStrategies[k] as OneLegRCStrategy;
									if (!oneLegRCStrategy.copyOpenFrom || oneLegRCStrategy.masterOpenStrategy != label || oneLegRCStrategy.status != 0)
									{
										continue;
									}
									int num6 = 0;
									int num7 = 0;
									for (int l = 0; l < lstOpenedOrders.Count; l++)
									{
										if (lstOpenedOrders[l].Symbol == class2.class666_0.string_0 && lstOpenedOrders[l].Comment == class2.class666_0.tinstrument_0.Comment)
										{
											num6++;
										}
									}
									for (int m = 0; m < lstOpenedOrders.Count; m++)
									{
										if (lstOpenedOrders[m].Symbol == class2.class666_0.string_0 && lstOpenedOrders[m].Comment == class2.class666_0.tinstrument_0.Comment)
										{
											num7++;
										}
									}
									if (num6 != num7)
									{
										continue;
									}
									for (int n = 0; n < oneLegRCStrategy.lstInstruments.Count; n++)
									{
										if ((!(oneLegRCStrategy.lstInstruments[n].Name != class2.class666_0.tinstrument_0.Name) || !(oneLegRCStrategy.lstInstruments[n].Comment != class2.class666_0.tinstrument_0.Comment)) && oneLegRCStrategy.lstInstruments[n].Enabled && !oneLegRCStrategy.lstInstruments[n].CloseAll && !oneLegRCStrategy.lstInstruments[n].ProcessingOrder)
										{
											oneLegRCStrategy.WriteLog(string.Format(Class439.smethod_0(-435315890), class2.fxorder_0.level + 1));
											oneLegRCStrategy.method_6(oneLegRCStrategy.lstInstruments[n], class2.fxorder_0.Side, fXOrder.Volume, class2.fxorder_0.level + 1);
										}
									}
								}
								if (emulatorMode)
								{
									class2.class666_0.tinstrument_0.ProcessingOrder = false;
									class2.fxorder_0.ClosePrice = fXOrder.RequestedPrice;
									class2.fxorder_0.CloseDate = DateTime.Now;
									WriteLog(logRecord2);
									WriteLog(Class439.smethod_0(-435364139) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435317527) + class2.fxorder_0.ClosePrice.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits));
									lstHistoryOrders.Add(class2.fxorder_0);
									orderLastSentTime = DateTime.Now;
									lstOpenedOrders.Remove(class2.fxorder_0);
									NewOrder = true;
									if (class2.fxorder_0.Profit != 0.0)
									{
										PnL += class2.fxorder_0.Profit + class2.fxorder_0.Comission;
										continue;
									}
									class2.fxorder_0.smethod_5(SlowSession, 1.0);
									class2.fxorder_0.smethod_6(SlowSession, class2.class666_0.tinstrument_0.Comission);
									PnL += class2.fxorder_0.Profit;
								}
								else
								{
									if (!(SlowSession.TradeSession as GInterface0).SendOrder(fXOrder))
									{
										class2.class666_0.tinstrument_0.ProcessingOrder = false;
										class2.fxorder_0.ClientOrderId = string.Empty;
									}
									else
									{
										class2.class666_0.tinstrument_0.tempId = fXOrder.ClientOrderId;
										lstOrdersSent.Add(fXOrder);
									}
									WriteLog(logRecord2);
								}
							}
							else
							{
								string logRecord3 = Class439.smethod_0(-435315968) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435316024) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371362) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371397) + num2.ToString(Class439.smethod_0(-435409158));
								WriteLog(logRecord3);
								checkForCloseAllOrdersOnSlaves(class2.class666_0.tinstrument_0);
								class2.class666_0.tinstrument_0.CloseAll = true;
								CheckForCloseAll(class2.class666_0.tinstrument_0);
							}
							continue;
						}
						string text = Class439.smethod_0(-435317502);
						string text2 = Class439.smethod_0(-435317476) + int_21 + Class439.smethod_0(-435325647);
						if (flag3)
						{
							text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371305);
						}
						if (flag)
						{
							text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371341) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371362) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371397) + num2.ToString(Class439.smethod_0(-435409158));
						}
						if (flag2)
						{
							text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371455) + class2.fxorder_0.HiddenTakeProfit.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371362) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371397) + num2.ToString(Class439.smethod_0(-435409158));
						}
						if (class2.class666_0.tinstrument_0.IsMartingale && !lstOpenedOrders.Exists(class2.method_1))
						{
							if (flag)
							{
								text2 = Class439.smethod_0(-435316002) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435316090) + class2.fxorder_0.HiddenTakeProfit.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371362) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371397) + num2.ToString(Class439.smethod_0(-435409158));
							}
							if (flag)
							{
								text2 = Class439.smethod_0(-435316002) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435316118) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371362) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435371397) + num2.ToString(Class439.smethod_0(-435409158));
							}
							WriteLog(text2);
							checkForCloseAllOrdersOnSlaves(class2.class666_0.tinstrument_0);
							class2.class666_0.tinstrument_0.CloseAll = true;
							CheckForCloseAll(class2.class666_0.tinstrument_0);
							continue;
						}
						FXOrder fXOrder2 = new FXOrder(class2.fxorder_0);
						fXOrder2.ClientOrderId = Environment.TickCount + Class439.smethod_0(-435370217) + class2.fxorder_0.ExchangeOrderId;
						fXOrder2.Status = ordStatus.PENDING;
						fXOrder2.LimitPrice = 0.0;
						fXOrder2.StopPrice = 0.0;
						fXOrder2.TimeInForce = ordTimeInForce.GTC;
						fXOrder2.Side = ((class2.fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
						fXOrder2.Type = ordType.MARKET;
						fXOrder2.Slippage = 100000.0;
						fXOrder2.CreationDate = DateTime.Now;
						fXOrder2.Margin = Leverage;
						fXOrder2.Comment = (RealComments ? class2.class666_0.tinstrument_0.Comment : string.Empty);
						if (class2.fxorder_0.Side == ordSide.BUY)
						{
							class2.fxorder_0.RequestedPrice = Math.Round(double_7, class2.class666_0.tinstrument_0.Digits);
							fXOrder2.RequestedPrice = Math.Round(double_7, class2.class666_0.tinstrument_0.Digits);
						}
						else
						{
							class2.fxorder_0.RequestedPrice = Math.Round(double_6, class2.class666_0.tinstrument_0.Digits);
							fXOrder2.RequestedPrice = Math.Round(double_6, class2.class666_0.tinstrument_0.Digits);
						}
						class2.class666_0.tinstrument_0.ProcessingOrder = true;
						class2.fxorder_0.ClientOrderId = Class439.smethod_0(-435416498);
						class2.fxorder_0.TimeSent = DateTime.Now;
						orderLastSentTime = DateTime.Now;
						if (emulatorMode)
						{
							class2.class666_0.tinstrument_0.ProcessingOrder = false;
							class2.fxorder_0.ClosePrice = fXOrder2.RequestedPrice;
							class2.fxorder_0.CloseDate = DateTime.Now;
							WriteLog(text2);
							WriteLog(Class439.smethod_0(-435364139) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435317527) + class2.fxorder_0.ClosePrice.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits));
							lstHistoryOrders.Add(class2.fxorder_0);
							orderLastSentTime = DateTime.Now;
							lstOpenedOrders.Remove(class2.fxorder_0);
							NewOrder = true;
							if (class2.fxorder_0.Profit != 0.0)
							{
								PnL += class2.fxorder_0.Profit + class2.fxorder_0.Comission;
								break;
							}
							class2.fxorder_0.smethod_5(SlowSession, 1.0);
							class2.fxorder_0.smethod_6(SlowSession, class2.class666_0.tinstrument_0.Comission);
							PnL += class2.fxorder_0.Profit;
						}
						else
						{
							checkForCloseOrdersOnSlaves(class2.class666_0.tinstrument_0, class2.fxorder_0);
							if (!(SlowSession.TradeSession as GInterface0).CloseOrder(fXOrder2))
							{
								class2.class666_0.tinstrument_0.ProcessingOrder = false;
								class2.fxorder_0.ClientOrderId = string.Empty;
							}
							else
							{
								class2.fxorder_0.ClientOrderId = fXOrder2.ClientOrderId;
								class2.class666_0.tinstrument_0.tempId = class2.fxorder_0.ClientOrderId;
							}
							WriteLog(text2);
						}
						break;
					}
					if ((DateTime.Now - class2.fxorder_0.CreationDate).TotalMilliseconds < (double)SLDelay)
					{
						continue;
					}
					int num8 = Math.Abs((int)class2.class666_0.tinstrument_0.MinProfit);
					int num9 = (int)class2.class666_0.tinstrument_0.PipsForMinProfit;
					int num10 = (int)class2.class666_0.tinstrument_0.TrailingStep;
					int num11 = (int)class2.class666_0.tinstrument_0.StopLoss;
					int num12 = (int)class2.class666_0.tinstrument_0.TakeProfit;
					if (class2.class666_0.tinstrument_0.TrailingUnits == Class439.smethod_0(-435355256))
					{
						num10 = (int)num4 * num10 / 100;
					}
					if (class2.class666_0.tinstrument_0.DiffUnits == Class439.smethod_0(-435355256))
					{
						num8 = (int)(class2.fxorder_0.FillPrice * class2.class666_0.tinstrument_0.MinProfit / 100.0 / Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits));
						num9 = (int)(class2.fxorder_0.FillPrice * class2.class666_0.tinstrument_0.PipsForMinProfit / 100.0 / Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits));
						num11 = (int)(class2.fxorder_0.FillPrice * class2.class666_0.tinstrument_0.StopLoss / 100.0 / Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits));
						num12 = (int)(class2.fxorder_0.FillPrice * class2.class666_0.tinstrument_0.TakeProfit / 100.0 / Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits));
						num10 = (int)(num3 * (class2.class666_0.tinstrument_0.TrailingStep / 100.0) / Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits));
					}
					if (class2.class666_0.tinstrument_0.SpreadSL)
					{
						num11 = (int)(class2.class666_0.tinstrument_0.StopLoss * class2.class666_0.tinstrument_0.CurrSpreadSlow);
					}
					if (class2.class666_0.tinstrument_0.IsMartingale)
					{
						num11 = (int)class2.class666_0.tinstrument_0.MaxLossMartingale;
						num12 = (int)class2.class666_0.tinstrument_0.MaxProfitMartingale;
					}
					if (class2.class666_0.tinstrument_0.IsMartingale && class2.fxorder_0.level == class2.class666_0.tinstrument_0.TradesDeep)
					{
						num11 = (int)class2.class666_0.tinstrument_0.MaxLossLastOrder;
						num12 = (int)class2.class666_0.tinstrument_0.MaxProfitLastOrder;
					}
					double num13 = 0.0;
					double num14 = 0.0;
					if (num11 > 0 && class2.fxorder_0.HiddenStopLoss < num)
					{
						num13 = ((class2.fxorder_0.Side != 0) ? (class2.fxorder_0.FillPrice + (double)num11 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits)) : (class2.fxorder_0.FillPrice - (double)num11 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits)));
						class2.fxorder_0.HiddenStopLoss = num13;
						WriteLog(Class439.smethod_0(-435370543) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370573) + num13.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435370599) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits));
					}
					if (class2.class666_0.tinstrument_0.DiffToClose > 0.0 && num5 == 1)
					{
						continue;
					}
					if (num12 > 0 && class2.fxorder_0.HiddenTakeProfit == 0.0)
					{
						num14 = ((class2.fxorder_0.Side != 0) ? (class2.fxorder_0.FillPrice - (double)num12 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits)) : (class2.fxorder_0.FillPrice + (double)num12 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits)));
						class2.fxorder_0.HiddenTakeProfit = num14;
						WriteLog(Class439.smethod_0(-435370656) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435330784) + num14.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435370599) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits));
					}
					if ((!class2.class666_0.tinstrument_0.IsMartingale || num5 <= 1) && (TrailPause == 0 || (DateTime.Now - class2.fxorder_0.CreationDate).TotalSeconds > (double)TrailPause))
					{
						if (class2.fxorder_0.HiddenStopLoss > num && num10 > 0 && class2.fxorder_0.Side == ordSide.BUY && num4 >= (double)num9 && num4 > (double)class2.fxorder_0.MaxProfit && num3 > class2.fxorder_0.FillPrice + (double)num8 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits) && class2.fxorder_0.HiddenStopLoss < num3 - (double)num10 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = num3 - (double)num10 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits);
							class2.fxorder_0.MaxProfit = (int)num4;
							WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435370703) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits));
						}
						if (class2.fxorder_0.HiddenStopLoss > num && num10 > 0 && class2.fxorder_0.Side == ordSide.SELL && num4 >= (double)num9 && num4 > (double)class2.fxorder_0.MaxProfit && num3 < class2.fxorder_0.FillPrice - (double)num8 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits) && class2.fxorder_0.HiddenStopLoss > num3 + (double)num10 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = num3 + (double)num10 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits);
							class2.fxorder_0.MaxProfit = (int)num4;
							WriteLog(Class439.smethod_0(-435370686) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435370703) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits));
						}
						if (num8 >= 0 && num10 == 0 && class2.fxorder_0.Side == ordSide.BUY && num4 >= (double)num9 && num4 >= (double)num8 && class2.fxorder_0.HiddenStopLoss != class2.fxorder_0.FillPrice + (double)num8 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice + (double)num8 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435370761) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits));
						}
						if (num8 >= 0 && num10 == 0 && class2.fxorder_0.Side == ordSide.SELL && num4 >= (double)num9 && num4 >= (double)num8 && class2.fxorder_0.HiddenStopLoss != class2.fxorder_0.FillPrice - (double)num8 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice - (double)num8 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435370761) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits));
						}
						if (class2.class666_0.tinstrument_0.MinProfit < 0.0 && class2.fxorder_0.Side == ordSide.BUY && num4 >= (double)num9 && num4 >= (double)num8 && class2.fxorder_0.HiddenStopLoss < class2.fxorder_0.FillPrice + (double)num8 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice + (double)num8 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435370761) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits));
						}
						if (class2.class666_0.tinstrument_0.MinProfit < 0.0 && class2.fxorder_0.Side == ordSide.SELL && num4 >= (double)num9 && num4 >= (double)num8 && class2.fxorder_0.HiddenStopLoss > class2.fxorder_0.FillPrice - (double)num8 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice - (double)num8 * Math.Pow(10.0, -class2.class666_0.tinstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits) + Class439.smethod_0(-435370761) + num3.ToString(Class439.smethod_0(-435409133) + class2.class666_0.tinstrument_0.Digits));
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
			if (copyOpenFrom)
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

	public void checkForCloseAllOrdersOnSlaves(TInstrument InstrSender)
	{
		for (int i = 0; i < arbStrategies.Count; i++)
		{
			if (GClass33.smethod_0(arbStrategies[i]).type == StrategyType.OneLegRC)
			{
				OneLegRCStrategy oneLegRCStrategy = arbStrategies[i] as OneLegRCStrategy;
				if (oneLegRCStrategy.copyCloseFrom && !(oneLegRCStrategy.masterCloseStrategy != label) && oneLegRCStrategy.status == StrategyStatus.Running)
				{
					oneLegRCStrategy.CheckForCloseFromMaster(InstrSender);
				}
			}
		}
	}

	public void checkForCloseOrdersOnSlaves(TInstrument masterInstrument, FXOrder order)
	{
		Class659 @class = new Class659();
		@class.tinstrument_0 = masterInstrument;
		@class.fxorder_0 = order;
		if (@class.tinstrument_0 == null)
		{
			return;
		}
		for (int i = 0; i < arbStrategies.Count; i++)
		{
			Class654 class2 = new Class654();
			class2.class659_0 = @class;
			if (GClass33.smethod_0(arbStrategies[i]).type == StrategyType.OneLegRC)
			{
				class2.oneLegRCStrategy_0 = arbStrategies[i] as OneLegRCStrategy;
				if (class2.oneLegRCStrategy_0.copyCloseFrom && !(class2.oneLegRCStrategy_0.masterCloseStrategy != label) && class2.oneLegRCStrategy_0.status == StrategyStatus.Running)
				{
					new Thread(class2.method_0).Start();
				}
			}
		}
	}

	public void CheckForCloseFromMaster(TInstrument masterInstrument)
	{
		Class668 @class = new Class668();
		@class.oneLegRCStrategy_0 = this;
		@class.tinstrument_0 = masterInstrument;
		new Thread(@class.method_0).Start();
	}

	public void CheckForOpen(TInstrument Instrument, double Bid, double Ask, TInstrument masterInstrument = null, string masterDirection = "", double masterDiff = 0.0, double masterLot = 0.0)
	{
		if ((masterInstrument != null && masterInstrument.Name != Instrument.Name && masterInstrument.Comment != Instrument.Comment) || (SlowSession.QuotesSession as GInterface0).Status != 0 || !Instrument.Enabled || Instrument.ProcessingOrder || Instrument.CloseAll || (Instrument.MaxSpreadFast >= 0.0 && Instrument.CurrSpreadFast >= Instrument.MaxSpreadFast) || (Instrument.MaxSpreadSlow >= 0.0 && Instrument.CurrSpreadSlow >= Instrument.MaxSpreadSlow) || (Instrument.MinSpreadSlow > 0.0 && Instrument.CurrSpreadSlow < Instrument.MinSpreadSlow))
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
				if (((IEnumerable<FXOrder>)lstOpenedOrders).Sum((Func<FXOrder, double>)Class661.class661_0.method_0) + Instrument.Lots > MaxAccumulatedLots)
				{
					return;
				}
			}
		}
		catch
		{
		}
		if (TimeToStartTrade != TimeSpan.Zero && TimeToStopTrade != TimeSpan.Zero)
		{
			TimeSpan timeSpan = new TimeSpan(0, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
			if ((TimeToStopTrade < TimeToStartTrade && timeSpan > TimeToStopTrade && timeSpan < TimeToStartTrade) || (TimeToStopTrade >= TimeToStartTrade && (timeSpan > TimeToStopTrade || timeSpan < TimeToStartTrade)))
			{
				return;
			}
		}
		int num2 = 0;
		try
		{
			Class662 @class = new Class662();
			@class.string_1 = string.Empty;
			@class.string_0 = string.Empty;
			string text = Class439.smethod_0(-435317654);
			double num3 = 1000.0;
			num3 = Instrument.DiffToOpen;
			double currBuyDiff = Instrument.CurrBuyDiff;
			double currSellDiff = Instrument.CurrSellDiff;
			double currBid = Instrument.CurrBid;
			double currAsk = Instrument.CurrAsk;
			double currSpreadSlow = Instrument.CurrSpreadSlow;
			@class.string_1 = GetNameForInstrument(Instrument.Name);
			double slowBidOffset = Instrument.SlowBidOffset;
			double slowAskOffset = Instrument.SlowAskOffset;
			double slippage = Instrument.Slippage;
			@class.string_0 = Instrument.Comment;
			double lots = Instrument.Lots;
			num2++;
			if ((DateTime.Now - orderLastSentTime).TotalSeconds < (double)SlowSession.AllowedTradeInterval || (UseNewsFilter && ((NewsAction == 0 && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(Instrument.Name)) || (NewsAction == 1 && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(Instrument.Name)))))
			{
				return;
			}
			num2++;
			bool flag = false;
			double num4 = 0.0;
			double num5 = 0.0;
			num2++;
			if (masterInstrument == null)
			{
				if ((currBuyDiff > num3 && !ReverseTrading && (Instrument.allowedDirection == AllowedOpenDirection.BuyOnly || Instrument.allowedDirection == AllowedOpenDirection.Both)) || (ReverseTrading && currSellDiff > num3))
				{
					text = Class439.smethod_0(-435419836);
					flag = true;
					num4 = currBuyDiff;
					num5 = Instrument.CurrAsk;
				}
				if ((currSellDiff > num3 && !ReverseTrading && (Instrument.allowedDirection == AllowedOpenDirection.SellOnly || Instrument.allowedDirection == AllowedOpenDirection.Both)) || (ReverseTrading && currBuyDiff > num3))
				{
					text = Class439.smethod_0(-435419822);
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
				num5 = ((text == Class439.smethod_0(-435419836)) ? Instrument.CurrAsk : Instrument.CurrBid);
			}
			num2++;
			if (ReverseTrading)
			{
				num4 = 0.0 - num4;
			}
			if ((Math.Abs(Instrument.DiffLimit) > 0 && num4 >= (double)Instrument.DiffLimit) || (text == Class439.smethod_0(-435419836) && Instrument.allowedDirection == AllowedOpenDirection.SellOnly) || (text == Class439.smethod_0(-435419822) && Instrument.allowedDirection == AllowedOpenDirection.BuyOnly))
			{
				return;
			}
			num2++;
			int num6 = 0;
			try
			{
				for (int j = 0; j < lstOpenedOrders.Count; j++)
				{
					if (GClass86.smethod_2(lstOpenedOrders[j].Comment, @class.string_0) && lstOpenedOrders[j].Symbol == @class.string_1)
					{
						num6++;
					}
				}
			}
			catch
			{
				return;
			}
			if (masterInstrument == null && !copyCloseFrom && num6 == 1 && Instrument.DiffToClose > 0.0)
			{
				FXOrder fXOrder = lstOpenedOrders.FirstOrDefault(@class.method_0);
				double num7 = ((fXOrder.Side == ordSide.BUY) ? currSellDiff : currBuyDiff);
				if (fXOrder != null && num7 >= Instrument.DiffToClose)
				{
					if ((DateTime.Now - fXOrder.CreationDate).TotalSeconds < (double)MinOrdLifetime)
					{
						return;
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
						fXOrder.RequestedPrice = Math.Round(Instrument.CurrBid, Instrument.Digits);
						fXOrder2.RequestedPrice = Math.Round(Instrument.CurrBid, Instrument.Digits);
					}
					else
					{
						fXOrder.RequestedPrice = Math.Round(Instrument.CurrAsk, Instrument.Digits);
						fXOrder2.RequestedPrice = Math.Round(Instrument.CurrAsk, Instrument.Digits);
					}
					Instrument.ProcessingOrder = true;
					fXOrder.ClientOrderId = Class439.smethod_0(-435416498);
					fXOrder.TimeSent = DateTime.Now;
					orderLastSentTime = DateTime.Now;
					string text2 = ((Instrument.DiffUnits == Class439.smethod_0(-435348897)) ? Class439.smethod_0(-435367051) : Class439.smethod_0(-435411092));
					string logRecord = Class439.smethod_0(-435317476) + TickCounterFast + Class439.smethod_0(-435316104) + fXOrder.Side.ToString().ToLower() + Class439.smethod_0(-435370020) + num7.ToString(text2) + Class439.smethod_0(-435406984) + Instrument.DiffToClose.ToString(text2) + Class439.smethod_0(-435323482) + Instrument.DiffUnits.ToLower() + Class439.smethod_0(-435316149) + fXOrder.ExchangeOrderId + Class439.smethod_0(-435325304) + Instrument.Name + Class439.smethod_0(-435373624) + Instrument.Comment + Class439.smethod_0(-435317638) + Instrument.CurrSpreadFast.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + currSpreadSlow.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370134) + Bid.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + currBid.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435370115) + Ask.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + currAsk.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435370172) + slowBidOffset.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + slowAskOffset.ToString(Class439.smethod_0(-435367051));
					if (emulatorMode)
					{
						Instrument.ProcessingOrder = false;
						fXOrder.ClosePrice = fXOrder2.RequestedPrice;
						fXOrder.CloseDate = DateTime.Now;
						WriteLog(logRecord);
						WriteLog(Class439.smethod_0(-435364139) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435317527) + fXOrder.ClosePrice.ToString(Class439.smethod_0(-435409133) + Instrument.Digits));
						lstHistoryOrders.Add(fXOrder);
						orderLastSentTime = DateTime.Now;
						lstOpenedOrders.Remove(fXOrder);
						NewOrder = true;
						if (fXOrder.Profit != 0.0)
						{
							PnL += fXOrder.Profit + fXOrder.Comission;
							return;
						}
						fXOrder.smethod_5(SlowSession, 1.0);
						fXOrder.smethod_6(SlowSession, Instrument.Comission);
						PnL += fXOrder.Profit;
					}
					else
					{
						if (!(SlowSession.TradeSession as GInterface0).CloseOrder(fXOrder2))
						{
							Instrument.ProcessingOrder = false;
							fXOrder.ClientOrderId = string.Empty;
						}
						else
						{
							fXOrder.ClientOrderId = fXOrder2.ClientOrderId;
							Instrument.tempId = fXOrder.ClientOrderId;
						}
						WriteLog(logRecord);
					}
					return;
				}
			}
			if (!flag)
			{
				return;
			}
			if (num6 == 0)
			{
				for (int k = 0; k < arbStrategies.Count; k++)
				{
					if (GClass33.smethod_0(arbStrategies[k]).type != StrategyType.OneLegRC)
					{
						continue;
					}
					OneLegRCStrategy oneLegRCStrategy = arbStrategies[k] as OneLegRCStrategy;
					if (oneLegRCStrategy.copyOpenFrom && !(oneLegRCStrategy.masterOpenStrategy != label) && oneLegRCStrategy.status == StrategyStatus.Running)
					{
						for (int l = 0; l < oneLegRCStrategy.lstInstruments.Count; l++)
						{
							oneLegRCStrategy.CheckForOpen(oneLegRCStrategy.lstInstruments[l], Bid, Ask, Instrument, text, num4);
						}
					}
				}
			}
			if (!enabled)
			{
				return;
			}
			num2++;
			string text3 = ((Instrument.DiffUnits == Class439.smethod_0(-435348897)) ? Class439.smethod_0(-435367051) : Class439.smethod_0(-435411092));
			string text4 = Class439.smethod_0(-435317476) + TickCounterFast + Class439.smethod_0(-435325647) + text + Class439.smethod_0(-435370020) + num4.ToString(text3) + Class439.smethod_0(-435406984) + Instrument.DiffToOpen.ToString(text3) + Class439.smethod_0(-435323482) + Instrument.DiffUnits.ToLower() + Class439.smethod_0(-435374090) + Instrument.Name + Class439.smethod_0(-435373624) + Instrument.Comment + Class439.smethod_0(-435317638) + Instrument.CurrSpreadFast.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + currSpreadSlow.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370134) + Bid.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + currBid.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435370115) + Ask.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + currAsk.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435370172) + slowBidOffset.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + slowAskOffset.ToString(Class439.smethod_0(-435367051));
			if (masterInstrument != null)
			{
				text4 = Class439.smethod_0(-435317695) + num4.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435317714) + Instrument.Name + Class439.smethod_0(-435373624) + Instrument.Comment + Class439.smethod_0(-435317638) + Instrument.CurrSpreadFast.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + currSpreadSlow.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370134) + Bid.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + currBid.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435370115) + Ask.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435412735) + currAsk.ToString(Class439.smethod_0(-435410649));
			}
			if ((!Instrument.IsMartingale && !copyOpenFrom && num6 >= MaxOrdersTotal) || (Instrument.IsMartingale && num6 >= 1) || (!(text == Class439.smethod_0(-435419836)) && !(text == Class439.smethod_0(-435419822))))
			{
				return;
			}
			num2++;
			FXOrder fXOrder3 = new FXOrder();
			fXOrder3.TimeSent = DateTime.Now;
			fXOrder3.Symbol = @class.string_1;
			if (Instrument.LotType == 0)
			{
				fXOrder3.Volume = Instrument.Lots;
			}
			else
			{
				fXOrder3.Volume = Math.Max(0.01, Math.Round((SlowSession.QuotesSession as GInterface0).GetBalance() / 1000.0 * lots / 100.0, 2));
				if (SlowSession.quoteConnectionType == SessionType.MT4)
				{
					fXOrder3.Volume = (SlowSession.QuotesSession as GClass28).method_14(fXOrder3.Volume, fXOrder3.Symbol);
				}
				if (SlowSession.quoteConnectionType == SessionType.MT5)
				{
					fXOrder3.Volume = (SlowSession.QuotesSession as GClass31).method_14(fXOrder3.Volume, fXOrder3.Symbol);
				}
				else
				{
					fXOrder3.Volume = Math.Round(fXOrder3.Volume, 2);
				}
			}
			if (masterInstrument != null)
			{
				fXOrder3.Volume = ((masterLot == 0.0) ? (masterInstrument.Lots * increaseRatio) : (masterLot * increaseRatio));
				if (SlowSession.quoteConnectionType == SessionType.MT4)
				{
					fXOrder3.Volume = (SlowSession.QuotesSession as GClass28).method_14(fXOrder3.Volume, fXOrder3.Symbol);
				}
				if (SlowSession.quoteConnectionType == SessionType.MT5)
				{
					fXOrder3.Volume = (SlowSession.QuotesSession as GClass31).method_14(fXOrder3.Volume, fXOrder3.Symbol);
				}
				else
				{
					fXOrder3.Volume = Math.Round(fXOrder3.Volume, 2);
				}
			}
			if (text == Class439.smethod_0(-435419836))
			{
				fXOrder3.Side = ordSide.BUY;
			}
			else
			{
				fXOrder3.Side = ordSide.SELL;
			}
			fXOrder3.RequestedPrice = num5;
			double num8 = Instrument.Slippage * Math.Pow(10.0, -Instrument.Digits);
			if (Instrument.DiffUnits == Class439.smethod_0(-435355256))
			{
				num8 = fXOrder3.RequestedPrice * Instrument.Slippage / 100.0;
			}
			if (SlowSession.quoteConnectionType == SessionType.MT4)
			{
				num8 = 0.0;
			}
			num2++;
			if (OpenWithLimitOrders)
			{
				fXOrder3.Type = ordType.LIMIT;
				fXOrder3.TimeInForce = ordTimeInForce.FOK;
				if (fXOrder3.Side == ordSide.BUY)
				{
					fXOrder3.LimitPrice = num5 + num8;
				}
				else
				{
					fXOrder3.LimitPrice = num5 - num8;
				}
				if (LimitOrdersTypeOpen == Class439.smethod_0(-435410784))
				{
					fXOrder3.TimeInForce = ordTimeInForce.FOK;
				}
				if (LimitOrdersTypeOpen == Class439.smethod_0(-435410754))
				{
					fXOrder3.TimeInForce = ordTimeInForce.IOC;
				}
			}
			else
			{
				fXOrder3.Type = ordType.MARKET;
			}
			fXOrder3.Slippage = slippage;
			fXOrder3.Margin = Leverage;
			fXOrder3.CreationDate = DateTime.Now;
			if (RealComments)
			{
				fXOrder3.Comment = Instrument.Comment;
			}
			Instrument.ProcessingOrder = true;
			orderLastSentTime = DateTime.Now;
			if (SlowSession.tradeConnectionType == SessionType.CRYPTO_REST)
			{
				fXOrder3.ClientOrderId = (Environment.TickCount + Class439.smethod_0(-435413699) + @class.string_0 + Class439.smethod_0(-435413699) + label).GetHashCode().ToString();
			}
			int tickCount = Environment.TickCount;
			if (emulatorMode)
			{
				Instrument.ProcessingOrder = false;
				fXOrder3.FillPrice = fXOrder3.RequestedPrice;
				fXOrder3.Status = ordStatus.FILLED;
				fXOrder3.Comment = @class.string_0;
				fXOrder3.ExchangeOrderId = Class439.smethod_0(-435317707) + tickCount;
				fXOrder3.ClientOrderId = string.Empty;
				lstOpenedOrders.Add(fXOrder3);
				WriteLog(text4);
				WriteLog(fXOrder3.ToString() + Class439.smethod_0(-435325599));
				method_4(fXOrder3, Instrument);
				return;
			}
			num2++;
			double realStopLoss = 0.0;
			double realTakeProfit = 0.0;
			double num9 = (double)HardSLFactor * Instrument.StopLoss;
			double num10 = (double)HardSLFactor * Instrument.TakeProfit;
			if (fXOrder3.Side == ordSide.BUY)
			{
				if (num9 != 0.0)
				{
					realStopLoss = fXOrder3.RequestedPrice - num9 * Math.Pow(10.0, -Instrument.Digits);
				}
				if (num10 != 0.0)
				{
					realTakeProfit = fXOrder3.RequestedPrice + num10 * Math.Pow(10.0, -Instrument.Digits);
				}
			}
			else
			{
				if (num9 != 0.0)
				{
					realStopLoss = fXOrder3.RequestedPrice + num9 * Math.Pow(10.0, -Instrument.Digits);
				}
				if (num10 != 0.0)
				{
					realTakeProfit = fXOrder3.RequestedPrice - num10 * Math.Pow(10.0, -Instrument.Digits);
				}
			}
			fXOrder3.RealTakeProfit = realTakeProfit;
			fXOrder3.RealStopLoss = realStopLoss;
			num2++;
			if (!(SlowSession.TradeSession as GInterface0).SendOrder(fXOrder3))
			{
				Instrument.ProcessingOrder = false;
				WriteLog(Class439.smethod_0(-435367331));
			}
			else
			{
				Instrument.tempId = fXOrder3.ClientOrderId;
				lstOrdersSent.Add(fXOrder3);
			}
			num2++;
			int num11 = Environment.TickCount - tickCount;
			WriteLog(text4 + Class439.smethod_0(-435370196) + num11 + Class439.smethod_0(-435380512));
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435370192) + num2 + Class439.smethod_0(-435323240) + ex.Message);
		}
	}

	public bool CloseOrderByMarket(FXOrder OpenOrder)
	{
		Class657 @class = new Class657();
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
				return true;
			}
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

	private void method_6(TInstrument tinstrument_0, ordSide ordSide_0, double double_6, int int_23)
	{
		int num = 0;
		num = 1;
		FXOrder fXOrder = new FXOrder();
		fXOrder.TimeSent = DateTime.Now;
		fXOrder.Symbol = GetNameForInstrument(tinstrument_0.Name);
		fXOrder.Volume = double_6 * increaseRatio;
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
		fXOrder.Side = ordSide_0;
		fXOrder.RequestedPrice = ((ordSide_0 == ordSide.BUY) ? tinstrument_0.CurrAsk : tinstrument_0.CurrBid);
		_ = tinstrument_0.Slippage;
		Math.Pow(10.0, -tinstrument_0.Digits);
		if (tinstrument_0.DiffUnits == Class439.smethod_0(-435355256))
		{
			_ = fXOrder.RequestedPrice * tinstrument_0.Slippage / 100.0;
		}
		num++;
		fXOrder.Type = ordType.MARKET;
		fXOrder.Slippage = tinstrument_0.Slippage;
		fXOrder.Margin = Leverage;
		fXOrder.CreationDate = DateTime.Now;
		if (RealComments)
		{
			fXOrder.Comment = tinstrument_0.Comment;
		}
		tinstrument_0.ProcessingOrder = true;
		orderLastSentTime = DateTime.Now;
		if (SlowSession.tradeConnectionType == SessionType.CRYPTO_REST)
		{
			fXOrder.ClientOrderId = (Environment.TickCount + Class439.smethod_0(-435413699) + tinstrument_0.Comment + Class439.smethod_0(-435413699) + label).GetHashCode().ToString();
		}
		int tickCount = Environment.TickCount;
		if (emulatorMode)
		{
			tinstrument_0.ProcessingOrder = false;
			fXOrder.FillPrice = fXOrder.RequestedPrice;
			fXOrder.Status = ordStatus.FILLED;
			fXOrder.Comment = tinstrument_0.Comment;
			fXOrder.ExchangeOrderId = Class439.smethod_0(-435317707) + tickCount;
			fXOrder.ClientOrderId = string.Empty;
			lstOpenedOrders.Add(fXOrder);
			WriteLog(fXOrder.ToString() + Class439.smethod_0(-435325599));
			method_4(fXOrder, tinstrument_0);
			return;
		}
		num++;
		double realStopLoss = 0.0;
		double realTakeProfit = 0.0;
		double num2 = (double)HardSLFactor * tinstrument_0.StopLoss;
		double num3 = (double)HardSLFactor * tinstrument_0.TakeProfit;
		if (fXOrder.Side == ordSide.BUY)
		{
			if (num2 != 0.0)
			{
				realStopLoss = fXOrder.RequestedPrice - num2 * Math.Pow(10.0, -tinstrument_0.Digits);
			}
			if (num3 != 0.0)
			{
				realTakeProfit = fXOrder.RequestedPrice + num3 * Math.Pow(10.0, -tinstrument_0.Digits);
			}
		}
		else
		{
			if (num2 != 0.0)
			{
				realStopLoss = fXOrder.RequestedPrice + num2 * Math.Pow(10.0, -tinstrument_0.Digits);
			}
			if (num3 != 0.0)
			{
				realTakeProfit = fXOrder.RequestedPrice - num3 * Math.Pow(10.0, -tinstrument_0.Digits);
			}
		}
		fXOrder.RealTakeProfit = realTakeProfit;
		fXOrder.RealStopLoss = realStopLoss;
		fXOrder.level = int_23;
		num++;
		if (!(SlowSession.TradeSession as GInterface0).SendOrder(fXOrder))
		{
			tinstrument_0.ProcessingOrder = false;
			WriteLog(Class439.smethod_0(-435367331));
		}
		else
		{
			tinstrument_0.tempId = fXOrder.ClientOrderId;
			lstOrdersSent.Add(fXOrder);
		}
		num++;
		_ = Environment.TickCount;
	}

	private static string[] smethod_0(string string_10, char char_0)
	{
		try
		{
			if (!string_10.Contains(char_0))
			{
				return new string[0];
			}
			List<string> list = new List<string>();
			string text = string.Empty;
			int num = string_10.Length - 1;
			while (num >= 0)
			{
				if (string_10[num] != char_0)
				{
					text = string_10[num] + text;
					num--;
					continue;
				}
				list.Add(text);
				if (num > 0)
				{
					list.Insert(0, string_10.Substring(0, num));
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
			return (AutoMapping ? AutoSlowName(text) : null) ?? result;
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
			WriteLog(Class439.smethod_0(-435316137));
			status = StrategyStatus.Stopped;
			return;
		}
		if (FastSession == null)
		{
			WriteLog(Class439.smethod_0(-435316219));
			status = StrategyStatus.Stopped;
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
		int_21 = 0;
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
		useSlash = SlowSession != null && SlowSession.QuotesSession != null && (SlowSession.QuotesSession as GInterface0).SymbolsList.Exists(Class661.class661_0.method_1);
		RefreshAutoMapping();
		Task.Run((Action)method_14);
	}

	public void stop()
	{
		status = StrategyStatus.Stopped;
		WriteLog(Class439.smethod_0(-435369476));
		if (timer_0 != null)
		{
			timer_0.Enabled = false;
		}
	}

	public string connectionsInfo()
	{
		return FastSessionName + Class439.smethod_0(-435369519) + SlowSessionName;
	}

	private void method_7(string string_10)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_10 + Class439.smethod_0(-435316788), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			return;
		}
		for (int i = 0; i < lstOpenedOrders.Count; i++)
		{
			try
			{
				lstOpenedOrders[i].WriteToRegistry(string_10 + Class439.smethod_0(-435316770) + i);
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

	private void method_8(string string_10)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_10 + Class439.smethod_0(-435316788));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				FXOrder fXOrder = new FXOrder();
				fXOrder.LoadFromRegistry(string_10 + Class439.smethod_0(-435317031) + subKeyNames[i]);
				lstOpenedOrders.Add(fXOrder);
			}
		}
	}

	private void method_9(string string_10)
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			lstInstruments[i].method_0(string_10 + Class439.smethod_0(-435412838) + i);
		}
	}

	private void method_10(string string_10)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_10 + Class439.smethod_0(-435412809));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				TInstrument tInstrument = new TInstrument();
				tInstrument.method_2(string_10 + Class439.smethod_0(-435412880) + subKeyNames[i]);
				lstInstruments.Add(tInstrument);
			}
			lstInstruments.Sort(Class661.class661_0.method_2);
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
		RefreshAutoMapping();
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
		if (int_22 > 0)
		{
			WriteLog(Class439.smethod_0(-435371794));
			enabled = false;
			int_22 = 0;
		}
		try
		{
			lstOpenedOrders.RemoveAll(Class661.class661_0.method_3);
		}
		catch
		{
		}
		using List<FXOrder>.Enumerator enumerator = lstOpenedOrders.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Class667 @class = new Class667();
			@class.fxorder_0 = enumerator.Current;
			if ((@class.fxorder_0.ClientOrderId != string.Empty || @class.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - @class.fxorder_0.TimeSent).TotalSeconds > 120.0)
			{
				int_22++;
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

	private void method_11()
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
				if (MaxEquityValue > 0 && num2 > (double)MaxEquityValue)
				{
					WriteLog(Class439.smethod_0(-435315253) + num2.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435317080) + MaxEquityValue.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435317127) + num.ToString(Class439.smethod_0(-435391441)));
					TotalInitialEquity = 0.0;
					EnableEquityControl = false;
					enabled = false;
					CloseAllPositions();
				}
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

	private void method_12()
	{
		if (!copyOpenFrom && !copyCloseFrom)
		{
			return;
		}
		try
		{
			if (copyOpenFrom)
			{
				OneLegRCStrategy oneLegRCStrategy = (OneLegRCStrategy)arbStrategies.FirstOrDefault(method_15);
				if (oneLegRCStrategy != null && oneLegRCStrategy.status == StrategyStatus.Running)
				{
					Class665 @class = new Class665();
					@class.oneLegRCStrategy_0 = this;
					@class.int_0 = 0;
					while (@class.int_0 < lstInstruments.Count)
					{
						Class660 class2 = new Class660();
						if (lstInstruments[@class.int_0].Enabled && !lstInstruments[@class.int_0].ProcessingOrder && !lstInstruments[@class.int_0].CloseAll)
						{
							class2.tinstrument_0 = oneLegRCStrategy.lstInstruments.FirstOrDefault(@class.method_0);
							if (class2.tinstrument_0 != null && !class2.tinstrument_0.ProcessingOrder)
							{
								class2.string_0 = oneLegRCStrategy.GetNameForInstrument(class2.tinstrument_0.Name);
								class2.string_1 = GetNameForInstrument(class2.tinstrument_0.Name);
								class2.list_0 = oneLegRCStrategy.lstOpenedOrders.FindAll(class2.method_0);
								List<FXOrder> list = lstOpenedOrders.FindAll(class2.method_1);
								if (class2.list_0.Count != list.Count)
								{
									Class655 class3 = new Class655();
									class3.class660_0 = class2;
									class3.int_0 = 0;
									while (class3.int_0 < class3.class660_0.list_0.Count)
									{
										if (list.FirstOrDefault(class3.method_0) != null || class3.class660_0.list_0[class3.int_0].errorCounter >= 3 || !((DateTime.Now - class3.class660_0.list_0[class3.int_0].CreationDate).TotalSeconds < 30.0))
										{
											class3.int_0++;
											continue;
										}
										WriteLog(Class439.smethod_0(-435315284) + class3.class660_0.list_0[class3.int_0].ExchangeOrderId + Class439.smethod_0(-435406285));
										class3.class660_0.list_0[class3.int_0].errorCounter++;
										method_6(lstInstruments[@class.int_0], class3.class660_0.list_0[class3.int_0].Side, class3.class660_0.list_0[class3.int_0].Volume, class3.class660_0.list_0[class3.int_0].level);
										break;
									}
								}
							}
						}
						@class.int_0++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435315303) + ex.Message);
		}
		try
		{
			if (!copyCloseFrom)
			{
				return;
			}
			OneLegRCStrategy oneLegRCStrategy2 = (OneLegRCStrategy)arbStrategies.FirstOrDefault(method_16);
			if (oneLegRCStrategy2 == null || oneLegRCStrategy2.status != 0)
			{
				return;
			}
			Class669 class4 = new Class669();
			class4.oneLegRCStrategy_0 = this;
			class4.int_0 = 0;
			while (class4.int_0 < lstInstruments.Count)
			{
				Class663 class5 = new Class663();
				if (lstInstruments[class4.int_0].Enabled && !lstInstruments[class4.int_0].ProcessingOrder && !lstInstruments[class4.int_0].CloseAll)
				{
					class5.tinstrument_0 = oneLegRCStrategy2.lstInstruments.FirstOrDefault(class4.method_0);
					if (class5.tinstrument_0 != null && !class5.tinstrument_0.ProcessingOrder)
					{
						class5.string_0 = oneLegRCStrategy2.GetNameForInstrument(class5.tinstrument_0.Name);
						class5.string_1 = GetNameForInstrument(class5.tinstrument_0.Name);
						List<FXOrder> list2 = oneLegRCStrategy2.lstOpenedOrders.FindAll(class5.method_0);
						class5.list_0 = lstOpenedOrders.FindAll(class5.method_1);
						if (list2.Count < class5.list_0.Count)
						{
							Class658 class6 = new Class658();
							class6.class663_0 = class5;
							class6.int_0 = 0;
							while (class6.int_0 < class6.class663_0.list_0.Count)
							{
								if (list2.FirstOrDefault(class6.method_0) != null || class6.class663_0.list_0[class6.int_0].errorCounter >= 3)
								{
									class6.int_0++;
									continue;
								}
								WriteLog(Class439.smethod_0(-435315391) + class6.class663_0.list_0[class6.int_0].ExchangeOrderId + Class439.smethod_0(-435315417));
								class6.class663_0.list_0[class6.int_0].errorCounter++;
								CloseOrderByMarket(class6.class663_0.list_0[class6.int_0]);
								break;
							}
						}
					}
				}
				class4.int_0++;
			}
		}
		catch (Exception ex2)
		{
			WriteLog(Class439.smethod_0(-435315440) + ex2.Message);
		}
	}

	public void CloseAllPositions()
	{
		WriteLog(Class439.smethod_0(-435369773));
		new Thread(method_17).Start();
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
		if (instr.processingCloseAll)
		{
			return true;
		}
		instr.processingCloseAll = true;
		try
		{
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
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j] != null)
				{
					if (list[j].ClientOrderId != string.Empty)
					{
						return true;
					}
					if (list[j].IsVirtual)
					{
						lstOpenedOrders.Remove(list[j]);
						WriteLog(Class439.smethod_0(-435316234) + list[j].ToString() + Class439.smethod_0(-435370294));
					}
					else
					{
						CloseOrderByMarket(list[j]);
					}
				}
			}
		}
		finally
		{
			instr.processingCloseAll = false;
		}
		return true;
	}

	public bool CheckForCloseSlaveOrder(TInstrument instr, int level)
	{
		if ((SlowSession.QuotesSession as GInterface0).Status != 0)
		{
			return false;
		}
		if (instr.processingCloseAll)
		{
			return true;
		}
		try
		{
			string nameForInstrument = GetNameForInstrument(instr.Name);
			List<FXOrder> list = new List<FXOrder>();
			for (int i = 0; i < lstOpenedOrders.Count; i++)
			{
				if (GClass86.smethod_2(lstOpenedOrders[i].Comment, instr.Comment) && lstOpenedOrders[i].Symbol == nameForInstrument && lstOpenedOrders[i].level == level)
				{
					list.Add(lstOpenedOrders[i]);
				}
			}
			if (list.Count == 0)
			{
				return false;
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j] != null)
				{
					if (list[j].ClientOrderId != string.Empty)
					{
						return true;
					}
					if (list[j].IsVirtual)
					{
						lstOpenedOrders.Remove(list[j]);
						WriteLog(Class439.smethod_0(-435316234) + list[j].ToString() + Class439.smethod_0(-435370294));
					}
					else
					{
						WriteLog(Class439.smethod_0(-435315496) + list[j].ExchangeOrderId + Class439.smethod_0(-435315550));
						CloseOrderByMarket(list[j]);
					}
				}
			}
		}
		finally
		{
			instr.processingCloseAll = false;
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
				num += ((IEnumerable<FXOrder>)lstOpenedOrders).Sum((Func<FXOrder, double>)Class661.class661_0.method_4);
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

	private void method_13()
	{
		GClass30.smethod_12(label, ActivityLog, string.Empty, bool_0: true);
	}

	private void method_14()
	{
		method_1(cancellationTokenSource_0.Token);
	}

	private bool method_15(object object_1)
	{
		return GClass33.smethod_0(object_1).label == masterOpenStrategy;
	}

	private bool method_16(object object_1)
	{
		return GClass33.smethod_0(object_1).label == masterCloseStrategy;
	}

	private void method_17()
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			checkForCloseAllOrdersOnSlaves(lstInstruments[i]);
			lstInstruments[i].CloseAll = true;
			CheckForCloseAll(lstInstruments[i]);
		}
	}
}
