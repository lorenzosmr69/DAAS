using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using FXCommonObjects;
using Microsoft.Win32;

namespace DAAS.Strategies.MultiHedge;

public class MultiHedgeStrategy : GInterface3
{
	private sealed class Class637
	{
		public FXSession fxsession_0;

		public FXSession fxsession_1;

		internal bool method_0(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == fxsession_0.SessionName;
		}

		internal bool method_1(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == fxsession_1.SessionName;
		}

		internal bool method_2(SessionCombination sessionCombination_0)
		{
			if (sessionCombination_0.leftSessionName == fxsession_0.SessionName)
			{
				return sessionCombination_0.rightSessionName == fxsession_1.SessionName;
			}
			return false;
		}
	}

	private sealed class Class638
	{
		public SessionCombination sessionCombination_0;

		internal bool method_0(FXSession fxsession_0)
		{
			return fxsession_0.SessionName == sessionCombination_0.leftSessionName;
		}

		internal bool method_1(FXSession fxsession_0)
		{
			return fxsession_0.SessionName == sessionCombination_0.rightSessionName;
		}
	}

	private sealed class Class639
	{
		public GClass3 gclass3_0;

		public MultiHedgeStrategy multiHedgeStrategy_0;

		public int int_0;

		internal bool method_0(SessionCombination sessionCombination_0)
		{
			if (sessionCombination_0.leftSession == gclass3_0.fxsession_0)
			{
				return sessionCombination_0.rightSession == gclass3_0.fxsession_1;
			}
			return false;
		}

		internal bool method_1(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == multiHedgeStrategy_0.lstSessionCombination[int_0].leftSession.SessionName;
		}

		internal bool method_2(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == multiHedgeStrategy_0.lstSessionCombination[int_0].rightSession.SessionName;
		}
	}

	private sealed class Class640
	{
		public FXSession fxsession_0;

		internal bool method_0(SessionCombination sessionCombination_0)
		{
			return sessionCombination_0.leftSession == fxsession_0;
		}

		internal bool method_1(SessionCombination sessionCombination_0)
		{
			return sessionCombination_0.rightSession == fxsession_0;
		}
	}

	[Serializable]
	private sealed class Class641
	{
		public static readonly Class641 class641_0 = new Class641();

		public static ThreadStart threadStart_0;

		public static ThreadStart threadStart_1;

		public static Func<GClass3, double> func_0;

		internal void method_0()
		{
			try
			{
				new SoundPlayer(Class439.smethod_0(-435326915)).Play();
			}
			catch (Exception)
			{
			}
		}

		internal void method_1()
		{
			try
			{
				new SoundPlayer(Class439.smethod_0(-435326972)).Play();
			}
			catch (Exception)
			{
			}
		}

		internal double method_2(GClass3 gclass3_0)
		{
			return gclass3_0.fxorder_0.Profit + gclass3_0.fxorder_1.Profit;
		}
	}

	private sealed class Class642
	{
		public HedgePair hedgePair_0;

		public GClass47 gclass47_0;

		public string string_0;

		internal bool method_0(GClass3 gclass3_0)
		{
			if (gclass3_0.string_0 == hedgePair_0.PairLabel && gclass3_0.string_7 == gclass47_0.Name)
			{
				return gclass3_0.string_5 != string_0;
			}
			return false;
		}
	}

	private sealed class Class643
	{
		public GClass3 gclass3_0;

		internal bool method_0(SessionCombination sessionCombination_0)
		{
			if (sessionCombination_0.leftSessionName == gclass3_0.fxsession_0.SessionName)
			{
				return sessionCombination_0.rightSessionName == gclass3_0.fxsession_1.SessionName;
			}
			return false;
		}

		internal bool method_1(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == gclass3_0.fxsession_0.SessionName;
		}

		internal bool method_2(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == gclass3_0.fxsession_1.SessionName;
		}

		internal bool method_3(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == gclass3_0.fxsession_0.SessionName;
		}

		internal bool method_4(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == gclass3_0.fxsession_1.SessionName;
		}

		internal bool method_5(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == gclass3_0.fxsession_0.SessionName;
		}

		internal bool method_6(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == gclass3_0.fxsession_1.SessionName;
		}

		internal bool method_7(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == gclass3_0.fxsession_0.SessionName;
		}

		internal bool method_8(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == gclass3_0.fxsession_1.SessionName;
		}
	}

	private sealed class Class644
	{
		public FXSession fxsession_0;

		internal bool method_0(SessionCombination sessionCombination_0)
		{
			return sessionCombination_0.leftSessionName == fxsession_0.SessionName;
		}

		internal bool method_1(SessionCombination sessionCombination_0)
		{
			return sessionCombination_0.rightSessionName == fxsession_0.SessionName;
		}
	}

	private sealed class Class645
	{
		public GClass3 gclass3_0;

		internal bool method_0(FXSession fxsession_0)
		{
			return fxsession_0.SessionName == gclass3_0.string_1;
		}

		internal bool method_1(FXSession fxsession_0)
		{
			return fxsession_0.SessionName == gclass3_0.string_2;
		}
	}

	private sealed class Class646
	{
		public GClass3 gclass3_0;

		internal bool method_0(PartialCloseLevel partialCloseLevel_0)
		{
			return partialCloseLevel_0.level == gclass3_0.int_5;
		}

		internal bool method_1(PartialCloseLevel partialCloseLevel_0)
		{
			return partialCloseLevel_0.level == gclass3_0.int_5;
		}
	}

	private sealed class Class647
	{
		public MultiHedgeStrategy multiHedgeStrategy_0;

		public int int_0;

		public Func<SessionMapping, bool> func_0;

		public Func<SessionMapping, bool> func_1;

		internal bool method_0(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == multiHedgeStrategy_0.lstSessionCombination[int_0].leftSession.SessionName;
		}

		internal bool method_1(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == multiHedgeStrategy_0.lstSessionCombination[int_0].rightSession.SessionName;
		}
	}

	public List<SessionMapping> lstSessionMappings = new List<SessionMapping>();

	public List<SessionCombination> lstSessionCombination = new List<SessionCombination>();

	private FXSymbolList fxsymbolList_0 = new FXSymbolList();

	private List<PendingAlert> list_0;

	private double double_0;

	private bool bool_0;

	private bool bool_1 = true;

	private string string_0 = string.Empty;

	private StrategyStatus strategyStatus_0 = StrategyStatus.Stopped;

	private StrategyType strategyType_0 = StrategyType.MultiHedge;

	private int int_0;

	private int int_1;

	private bool bool_2;

	private int int_2;

	private int int_3;

	private TimeSpan timeSpan_0;

	private TimeSpan timeSpan_1;

	private TimeSpan timeSpan_2 = TimeSpan.Zero;

	private bool bool_3 = true;

	private bool bool_4;

	private bool bool_5;

	private int int_4;

	private int int_5;

	private bool bool_6;

	private bool bool_7;

	private bool bool_8;

	private bool bool_9;

	private string string_1 = Class439.smethod_0(-435410784);

	private string string_2 = Class439.smethod_0(-435410784);

	private string string_3 = Class439.smethod_0(-435410784);

	private string string_4 = Class439.smethod_0(-435410784);

	private int int_6;

	private int int_7;

	private bool bool_10;

	private bool bool_11;

	private bool bool_12;

	private bool bool_13;

	private double double_1;

	private double double_2;

	private int int_8 = 2;

	private int int_9 = 60;

	private int int_10;

	private int int_11;

	private bool bool_14;

	private bool bool_15;

	private bool bool_16;

	private int int_12 = 3;

	private bool bool_17;

	private bool bool_18;

	private bool bool_19;

	private bool bool_20;

	private bool bool_21;

	private bool bool_22;

	private TimeSpan timeSpan_3 = new TimeSpan(0, 0, 0);

	private int int_13;

	private bool bool_23;

	private int int_14 = 200;

	private int int_15;

	private GForm44 gform44_0;

	public DealRecordsList OpenedDeals;

	public object OpenedDealsObject = new object();

	public DealRecordsList ClosedDeals;

	public DealRecordsList RejectedDeals;

	public DealRecordsList PendingDeals;

	public DealRecordsList PendingCloseDeals;

	public List<CcySummary> CcySummaryList;

	public bool SummaryUpdated;

	public List<OffsetGroup> OffsetGroupList = new List<OffsetGroup>();

	public HedgePairList PairsList;

	public List<string> ActivityLog;

	public bool emulateSlippage;

	private System.Timers.Timer timer_0 = new System.Timers.Timer(1000.0);

	private Thread thread_0;

	private ConcurrentQueue<GClass77> concurrentQueue_0;

	private bool bool_24;

	public FXSymbolList commonSymbolsList
	{
		[CompilerGenerated]
		get
		{
			return fxsymbolList_0;
		}
		[CompilerGenerated]
		set
		{
			fxsymbolList_0 = value;
		}
	}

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

	public int OrderLifeTime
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

	public TimeSpan TimeToStopClose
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

	public bool ApplyTimeSessionForClose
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

	public bool IgnoreTriggers1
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

	public bool IgnoreTriggers2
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

	public int TTL1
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

	public int TTL2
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

	public bool OpenWithLimitOrders1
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

	public bool OpenWithLimitOrders2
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

	public bool CloseWithLimitOrders1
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

	public bool CloseWithLimitOrders2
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

	public string LimitOrdersTypeOpen1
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

	public string LimitOrdersTypeOpen2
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

	public string LimitOrdersTypeClose1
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

	public string LimitOrdersTypeClose2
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

	public int MaxDelay1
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

	public int MaxDelay2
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

	public bool SentMarketIfLimitFails1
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

	public bool SentMarketIfLimitFails2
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

	public bool AccumulateProfit1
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

	public bool AccumulateProfit2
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

	public double VolumeLimit1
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

	public double VolumeLimit2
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

	public int OffsetCalcPeriod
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

	public int OffsetCalcInterval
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

	public int OffsetCalcMinticks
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

	public int OffsetUnits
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

	public bool VerboseToLog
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

	public bool PlaySoundOnOrderRejected
	{
		[CompilerGenerated]
		get
		{
			return bool_15;
		}
		[CompilerGenerated]
		set
		{
			bool_15 = value;
		}
	}

	public bool PlaySoundOnOrder
	{
		[CompilerGenerated]
		get
		{
			return bool_16;
		}
		[CompilerGenerated]
		set
		{
			bool_16 = value;
		}
	}

	public int MaxErrors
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

	public bool CloseOnMonday
	{
		[CompilerGenerated]
		get
		{
			return bool_17;
		}
		[CompilerGenerated]
		set
		{
			bool_17 = value;
		}
	}

	public bool CloseOnTuesday
	{
		[CompilerGenerated]
		get
		{
			return bool_18;
		}
		[CompilerGenerated]
		set
		{
			bool_18 = value;
		}
	}

	public bool CloseOnWednesday
	{
		[CompilerGenerated]
		get
		{
			return bool_19;
		}
		[CompilerGenerated]
		set
		{
			bool_19 = value;
		}
	}

	public bool CloseOnThursday
	{
		[CompilerGenerated]
		get
		{
			return bool_20;
		}
		[CompilerGenerated]
		set
		{
			bool_20 = value;
		}
	}

	public bool CloseOnFriday
	{
		[CompilerGenerated]
		get
		{
			return bool_21;
		}
		[CompilerGenerated]
		set
		{
			bool_21 = value;
		}
	}

	public bool CloseOnSaturday
	{
		[CompilerGenerated]
		get
		{
			return bool_22;
		}
		[CompilerGenerated]
		set
		{
			bool_22 = value;
		}
	}

	public TimeSpan CloseTime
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

	public int ClosePause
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

	public bool RandomClose
	{
		[CompilerGenerated]
		get
		{
			return bool_23;
		}
		[CompilerGenerated]
		set
		{
			bool_23 = value;
		}
	}

	public int RandomCloseRange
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

	public int CloseDelay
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

	public MultiHedgeStrategy(List<PendingAlert> _pendingAlerts)
	{
		pendingAlerts = _pendingAlerts;
		ActivityLog = new List<string>();
		PairsList = new HedgePairList();
		OpenedDeals = new DealRecordsList();
		ClosedDeals = new DealRecordsList();
		RejectedDeals = new DealRecordsList();
		PendingDeals = new DealRecordsList();
		PendingCloseDeals = new DealRecordsList();
		CcySummaryList = new List<CcySummary>();
		label = Class439.smethod_0(-435312083) + Guid.NewGuid().ToString();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435312077);
		if (!File.Exists(text))
		{
			text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435312109);
		}
		if (File.Exists(text))
		{
			commonSymbolsList.LoadSymbolsListFromFile(text);
		}
	}

	public MultiHedgeStrategy(MultiHedgeStrategy srcStrategy)
	{
		ActivityLog = new List<string>();
		PairsList = new HedgePairList();
		OpenedDeals = new DealRecordsList();
		ClosedDeals = new DealRecordsList();
		RejectedDeals = new DealRecordsList();
		PendingDeals = new DealRecordsList();
		PendingCloseDeals = new DealRecordsList();
		CcySummaryList = new List<CcySummary>();
		PropertyInfo[] properties = typeof(MultiHedgeStrategy).GetProperties();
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
			label = Class439.smethod_0(-435312083) + Guid.NewGuid().ToString();
		}
		for (int j = 0; j < srcStrategy.PairsList.Count; j++)
		{
			PairsList.Add(new HedgePair(srcStrategy.PairsList[j]));
		}
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		pendingAlerts = srcStrategy.pendingAlerts;
		string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435312077);
		if (!File.Exists(text))
		{
			text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435312109);
		}
		if (File.Exists(text))
		{
			commonSymbolsList.LoadSymbolsListFromFile(text);
		}
	}

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		try
		{
			CheckForCloseAll();
			method_7();
			CheckForRandomClose();
			method_6(1);
			method_6(2);
			try
			{
				lock (OpenedDealsObject)
				{
					for (int i = 0; i < OpenedDeals.Count; i++)
					{
						if (OpenedDeals[i].dealStatus_0 == DealStatus.CLOSED_DEAL)
						{
							OpenedDeals.RemoveAt(i);
							OpenedDeals.Updated = true;
							break;
						}
					}
				}
			}
			catch
			{
			}
			if (ActivityLog.Count > 1000)
			{
				Task.Factory.StartNew(method_8);
			}
		}
		catch
		{
		}
	}

	private void method_0(string string_5)
	{
		if (!File.Exists(string_5))
		{
			return;
		}
		try
		{
			string[] array = File.ReadAllLines(string_5, Encoding.ASCII);
			foreach (string text in array)
			{
				try
				{
					string[] values = text.Split(',');
					CcySummary ccySummary = new CcySummary();
					ccySummary.FromFileLine(values);
					CcySummaryList.Add(ccySummary);
				}
				catch (Exception)
				{
				}
			}
			SummaryUpdated = true;
		}
		catch (Exception)
		{
		}
	}

	private void method_1(string string_5)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (CcySummary ccySummary in CcySummaryList)
		{
			stringBuilder.AppendLine(ccySummary.ToFileLine());
		}
		try
		{
			File.WriteAllText(string_5, stringBuilder.ToString(), Encoding.Unicode);
		}
		catch (Exception)
		{
		}
	}

	public void AddDealToSummary(GClass3 deal)
	{
		if (deal.hedgePair_0.profitCalcMethod != ProfitCalcMethod.pcmCurrency)
		{
			return;
		}
		CcySummary ccySummary = null;
		string[] array = deal.string_11.Split(' ');
		if (array.Length < 2)
		{
			return;
		}
		string text = array[1].ToUpper();
		if (text.Length == 4 && text[3] == 'T')
		{
			if (!text.Contains(Class439.smethod_0(-435390424)) && !text.Contains(Class439.smethod_0(-435390426)))
			{
				if (deal.string_7.Contains(Class439.smethod_0(-435390424)))
				{
					text = Class439.smethod_0(-435390424);
				}
				if (deal.string_7.Contains(Class439.smethod_0(-435390426)))
				{
					text = Class439.smethod_0(-435390426);
				}
			}
			else
			{
				text = text.Remove(3, 1);
			}
		}
		foreach (CcySummary ccySummary2 in CcySummaryList)
		{
			if (ccySummary2.CcyName == text)
			{
				ccySummary = ccySummary2;
				break;
			}
		}
		if (ccySummary == null)
		{
			ccySummary = new CcySummary();
			ccySummary.CcyName = text;
			CcySummaryList.Add(ccySummary);
		}
		ccySummary.TotalProfit += deal.double_17;
		method_1(Class439.smethod_0(-435326100));
		SummaryUpdated = true;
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

	public bool IsPendingOpenClose()
	{
		return false;
	}

	public bool IsLimitIOCOpen1()
	{
		if (OpenWithLimitOrders1)
		{
			return LimitOrdersTypeOpen1 == Class439.smethod_0(-435410754);
		}
		return false;
	}

	public bool IsLimitIOCOpen2()
	{
		if (OpenWithLimitOrders2)
		{
			return LimitOrdersTypeOpen2 == Class439.smethod_0(-435410754);
		}
		return false;
	}

	public bool IsLimitIOCClose1()
	{
		if (CloseWithLimitOrders1)
		{
			return LimitOrdersTypeClose1 == Class439.smethod_0(-435410754);
		}
		return false;
	}

	public bool IsLimitIOCClose2()
	{
		if (CloseWithLimitOrders2)
		{
			return LimitOrdersTypeClose2 == Class439.smethod_0(-435410754);
		}
		return false;
	}

	public void CloseAllDealsForPair(HedgePair hedgingPair)
	{
		for (int i = 0; i < OpenedDeals.Count; i++)
		{
			GClass3 gClass = OpenedDeals[i];
			if (gClass.hedgePair_0 == hedgingPair)
			{
				if (gClass.hedgePair_0.EmulatorMode)
				{
					WriteLog(Class439.smethod_0(-435373624) + gClass.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + gClass.string_12 + Class439.smethod_0(-435326131));
					gClass.method_14(this, emulateSlippage);
					OpenedDeals.Remove(gClass);
					OpenedDeals.Updated = true;
					ClosedDeals.Add(gClass);
					AddDealToSummary(gClass);
				}
				else
				{
					gClass.bool_0 = true;
					gClass.method_15(this);
				}
			}
		}
	}

	public void start()
	{
		status = StrategyStatus.Running;
		if (timer_0 != null)
		{
			timer_0.Enabled = true;
		}
		concurrentQueue_0 = new ConcurrentQueue<GClass77>();
		WriteLog(Class439.smethod_0(-435370479));
		foreach (HedgePair pairs in PairsList)
		{
			pairs.PointValue = Math.Pow(10.0, -pairs.Digits);
			pairs.bestIndexLeft = -1;
			pairs.bestIndexRight = -1;
			pairs.maxIndexLeft = -1;
			pairs.maxIndexRight = -1;
			pairs.lstCombinationStatistics.Clear();
			for (int i = 0; i < lstSessionCombination.Count; i++)
			{
				pairs.lstCombinationStatistics.Add(new CombinationStatistics());
			}
		}
		thread_0 = new Thread(method_4);
		thread_0.Start();
	}

	public void stop()
	{
		status = StrategyStatus.Stopped;
		if (timer_0 != null)
		{
			timer_0.Enabled = false;
		}
		WriteLog(Class439.smethod_0(-435369476));
		concurrentQueue_0 = null;
	}

	public void saveToRegistry(string path)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(path);
		PropertyInfo[] properties = typeof(MultiHedgeStrategy).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object obj = propertyInfo.GetValue(this);
			if (propertyInfo.PropertyType == typeof(string) && obj == null)
			{
				obj = string.Empty;
			}
			registryKey.SetValue(propertyInfo.Name, obj);
		}
		try
		{
			currentUser.DeleteSubKeyTree(path + Class439.smethod_0(-435311120), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
		}
		for (int j = 0; j < lstSessionCombination.Count; j++)
		{
			lstSessionCombination[j].method_0(path + Class439.smethod_0(-435311140) + j);
		}
		try
		{
			currentUser.DeleteSubKeyTree(path + Class439.smethod_0(-435311179), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
		}
		for (int k = 0; k < lstSessionMappings.Count; k++)
		{
			lstSessionMappings[k].method_0(path + Class439.smethod_0(-435311203) + k);
		}
		string filename = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435312077);
		commonSymbolsList.SaveSymbolsListToFile(filename);
		string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435325682) + label;
		if (!Directory.Exists(text))
		{
			try
			{
				Directory.CreateDirectory(text);
			}
			catch (Exception ex3)
			{
				WriteLog(Class439.smethod_0(-435325672) + ex3.Message);
				return;
			}
		}
		try
		{
			method_2(path);
			PairsList.SaveToRegistry(path);
			OpenedDeals.SaveToFile(text + Class439.smethod_0(-435325752));
			ClosedDeals.SaveToFile(text + Class439.smethod_0(-435325744) + DateTime.Now.ToString(Class439.smethod_0(-435325787)) + Class439.smethod_0(-435325814));
		}
		catch (Exception)
		{
		}
		GClass30.smethod_12(label, ActivityLog, Class439.smethod_0(-435360175), bool_0: false);
	}

	public void loadFromRegistry(string path)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.CreateSubKey(path);
		PropertyInfo[] properties = typeof(MultiHedgeStrategy).GetProperties();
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
					else if (propertyInfo.PropertyType == typeof(OpenMethod))
					{
						propertyInfo.SetValue(this, (OpenMethod)Enum.Parse(typeof(OpenMethod), (string)value));
					}
					else if (propertyInfo.PropertyType == typeof(CloseMethod))
					{
						propertyInfo.SetValue(this, (CloseMethod)Enum.Parse(typeof(CloseMethod), (string)value));
					}
					else if (propertyInfo.PropertyType == typeof(StrategyType))
					{
						propertyInfo.SetValue(this, (StrategyType)Enum.Parse(typeof(StrategyType), (string)value));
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
		string[] subKeyNames = currentUser.CreateSubKey(path + Class439.smethod_0(-435311120)).GetSubKeyNames();
		foreach (string text in subKeyNames)
		{
			SessionCombination sessionCombination = new SessionCombination();
			sessionCombination.method_2(path + Class439.smethod_0(-435311246) + text);
			lstSessionCombination.Add(sessionCombination);
		}
		subKeyNames = currentUser.CreateSubKey(path + Class439.smethod_0(-435311179)).GetSubKeyNames();
		foreach (string text2 in subKeyNames)
		{
			SessionMapping sessionMapping = new SessionMapping();
			sessionMapping.method_2(path + Class439.smethod_0(-435311265) + text2);
			sessionMapping.createMappingLists();
			lstSessionMappings.Add(sessionMapping);
		}
		string text3 = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435312077);
		if (!File.Exists(text3))
		{
			text3 = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435312109);
		}
		if (File.Exists(text3))
		{
			commonSymbolsList.LoadSymbolsListFromFile(text3);
		}
		if (OffsetCalcPeriod < 1)
		{
			OffsetCalcPeriod = 1;
		}
		string text4 = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435325682) + label + Class439.smethod_0(-435380371);
		method_0(text4 + Class439.smethod_0(-435326100));
		method_3(path);
		PairsList.LoadFromRegistry(path);
		GClass83 comparer = new GClass83();
		PairsList.Sort(comparer);
		try
		{
			OpenedDeals.LoadFromFile(text4 + Class439.smethod_0(-435325818), PairsList);
			OpenedDeals.Updated = true;
		}
		catch (Exception ex2)
		{
			MessageBox.Show(Class439.smethod_0(-435325847) + ex2.Message, Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		try
		{
			ClosedDeals.LoadFromFile(text4 + Class439.smethod_0(-435325859) + DateTime.Now.ToString(Class439.smethod_0(-435325787)) + Class439.smethod_0(-435325814), PairsList);
		}
		catch (Exception ex3)
		{
			MessageBox.Show(Class439.smethod_0(-435325919) + ex3.Message, Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		GClass30.smethod_13(label, ActivityLog, Class439.smethod_0(-435360175));
	}

	private void method_2(string string_5)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_5 + Class439.smethod_0(-435325931), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
		}
		foreach (OffsetGroup offsetGroup in OffsetGroupList)
		{
			offsetGroup.SaveToRegistry(string_5 + Class439.smethod_0(-435324935) + offsetGroup.Name);
		}
	}

	private void method_3(string string_5)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_5 + Class439.smethod_0(-435325931));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				OffsetGroup offsetGroup = new OffsetGroup();
				offsetGroup.Name = subKeyNames[i];
				offsetGroup.LoadFromRegistry(string_5 + Class439.smethod_0(-435324985) + subKeyNames[i]);
				OffsetGroupList.Add(offsetGroup);
			}
		}
	}

	public void AssignSessionsAndSymbols(List<FXSession> SessionsList)
	{
		using (List<SessionCombination>.Enumerator enumerator = lstSessionCombination.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Class638 @class = new Class638();
				@class.sessionCombination_0 = enumerator.Current;
				@class.sessionCombination_0.leftSession = SessionsList.FirstOrDefault(@class.method_0);
				@class.sessionCombination_0.rightSession = SessionsList.FirstOrDefault(@class.method_1);
			}
		}
		for (int i = 0; i < OpenedDeals.Count; i++)
		{
			Class645 class2 = new Class645();
			class2.gclass3_0 = OpenedDeals[i];
			class2.gclass3_0.fxsession_0 = SessionsList.FirstOrDefault(class2.method_0);
			class2.gclass3_0.fxsession_1 = SessionsList.FirstOrDefault(class2.method_1);
		}
	}

	public void editParameters(List<object> arbStrategies, List<FXSession> SessionsList, string p_Permissions, GClass57 pGlobalTranslater)
	{
		if (gform44_0 == null)
		{
			gform44_0 = new GForm44(this, SessionsList, pGlobalTranslater, p_Permissions);
			gform44_0.FormClosed += gform44_0_FormClosed;
			gform44_0.Show();
			return;
		}
		if (gform44_0.WindowState == FormWindowState.Minimized)
		{
			gform44_0.WindowState = FormWindowState.Normal;
		}
		gform44_0.BringToFront();
	}

	private void gform44_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform44_0 = null;
	}

	public void showStatistics()
	{
		throw new NotImplementedException();
	}

	public string connectionsInfo()
	{
		string text = Class439.smethod_0(-435388342);
		for (int i = 0; i < lstSessionCombination.Count; i++)
		{
			if (!text.Contains(Class439.smethod_0(-435388342) + lstSessionCombination[i].leftSessionName + Class439.smethod_0(-435388342)))
			{
				text = text + lstSessionCombination[i].leftSessionName + Class439.smethod_0(-435388342);
			}
			if (!text.Contains(Class439.smethod_0(-435388342) + lstSessionCombination[i].rightSessionName + Class439.smethod_0(-435388342)))
			{
				text = text + lstSessionCombination[i].rightSessionName + Class439.smethod_0(-435388342);
			}
		}
		return text;
	}

	public int ordersCount()
	{
		int num = 0;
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
		}
		return num;
	}

	public bool ProcessOrder(FXSession session, FXOrder Order)
	{
		try
		{
			Class643 @class = new Class643();
			@class.gclass3_0 = SearchForSourcedeal(session, Order);
			if (@class.gclass3_0 == null)
			{
				return false;
			}
			string text = string.Empty;
			if (@class.gclass3_0 != null)
			{
				lock (@class.gclass3_0)
				{
					OpenMethod openMethod = OpenMethod.OPEN_BOTH;
					CloseMethod closeMethod = CloseMethod.CLOSE_BOTH;
					SessionCombination sessionCombination = lstSessionCombination.FirstOrDefault(@class.method_0);
					if (sessionCombination != null)
					{
						openMethod = sessionCombination.openMethod;
						closeMethod = sessionCombination.closeMethod;
					}
					DateTime now = DateTime.Now;
					switch (Order.Status)
					{
					case ordStatus.OPENED:
						if (!@class.gclass3_0.bool_0 && @class.gclass3_0.fxsession_0 == session && @class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_0.ClientOrderId == Order.ClientOrderId && openMethod == OpenMethod.OPEN_1LEG_PENDING)
						{
							@class.gclass3_0.string_3 = Order.ExchangeOrderId;
							@class.gclass3_0.fxorder_0 = Order;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_0.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435323936) + Order.LimitPrice.ToString(Class439.smethod_0(-435409531)));
						}
						if (!@class.gclass3_0.bool_0 && @class.gclass3_0.fxsession_1 == session && @class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_1.ClientOrderId == Order.ClientOrderId && openMethod == OpenMethod.OPEN_2LEG_PENDING)
						{
							@class.gclass3_0.string_4 = Order.ExchangeOrderId;
							@class.gclass3_0.fxorder_1 = Order;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_1.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435323936) + Order.LimitPrice.ToString(Class439.smethod_0(-435409531)));
						}
						if (!@class.gclass3_0.bool_0 && @class.gclass3_0.fxsession_0 == session && @class.gclass3_0.fxorder_2 != null && @class.gclass3_0.fxorder_2.ClientOrderId == Order.ClientOrderId && closeMethod == CloseMethod.CLOSE_1LEG_PENDING)
						{
							@class.gclass3_0.string_9 = Order.ExchangeOrderId;
							@class.gclass3_0.fxorder_2 = Order;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_0.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435323936) + Order.LimitPrice.ToString(Class439.smethod_0(-435409531)));
						}
						if (!@class.gclass3_0.bool_0 && @class.gclass3_0.fxsession_1 == session && @class.gclass3_0.fxorder_3 != null && @class.gclass3_0.fxorder_3.ClientOrderId == Order.ClientOrderId && closeMethod == CloseMethod.CLOSE_2LEG_PENDING)
						{
							@class.gclass3_0.string_10 = Order.ExchangeOrderId;
							@class.gclass3_0.fxorder_3 = Order;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_1.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435323936) + Order.LimitPrice.ToString(Class439.smethod_0(-435409531)));
						}
						break;
					case ordStatus.PARTIALY_FILLED:
						if (!@class.gclass3_0.bool_0 && @class.gclass3_0.fxsession_0 == session && @class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_0.Type == ordType.LIMIT && @class.gclass3_0.fxorder_0.ClientOrderId == Order.ClientOrderId && (openMethod == OpenMethod.OPEN_1LEG_PENDING || IsLimitIOCOpen1()))
						{
							if (Order.Volume < @class.gclass3_0.hedgePair_0.MinFillSize)
							{
								@class.gclass3_0.double_22 += Order.Volume;
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435323956) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass3_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435324000));
								return true;
							}
							GClass3 gClass3 = new GClass3(@class.gclass3_0);
							(@class.gclass3_0.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_0.smethod_0(@class.gclass3_0.hedgePair_0.SymbolName1, lstSessionMappings));
							gClass3.string_3 = Order.ExchangeOrderId;
							gClass3.dateTime_0 = now;
							gClass3.double_2 = Order.FillPrice;
							gClass3.double_0 = Order.Volume + @class.gclass3_0.double_22;
							gClass3.int_1 = (int)(now - @class.gclass3_0.fxorder_0.CreationDate).TotalMilliseconds;
							gClass3.double_4 = Order.CalcSlippage(@class.gclass3_0.double_18, @class.gclass3_0.hedgePair_0.PointValue);
							gClass3.fxorder_0 = Order;
							gClass3.fxorder_0.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
							gClass3.fxorder_0.Volume = gClass3.double_0;
							gClass3.fxorder_0.Status = ordStatus.FILLED;
							gClass3.fxorder_0.StopPrice = 0.0;
							gClass3.fxorder_0.LimitPrice = 0.0;
							string text2 = Class439.smethod_0(-435397460);
							if (@class.gclass3_0.hedgePair_0.VirtualMode2)
							{
								OpenedDeals.Add(gClass3);
								gClass3.dealStatus_0 = DealStatus.OPENED_DEAL;
								OpenedDeals.Updated = true;
								text2 = Class439.smethod_0(-435324031);
							}
							else
							{
								PendingDeals.Add(gClass3);
								PendingDeals.Updated = true;
							}
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_0.SessionName + Class439.smethod_0(-435324511) + Order.ExchangeOrderId + Class439.smethod_0(-435324014) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435365280) + Order.FillPrice.ToString(Class439.smethod_0(-435409531)));
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324059) + text2 + Class439.smethod_0(-435324041) + gClass3.string_12 + Class439.smethod_0(-435325121) + @class.gclass3_0.string_12 + Class439.smethod_0(-435324096));
							@class.gclass3_0.double_0 = @class.gclass3_0.double_0 - Order.Volume - @class.gclass3_0.double_22;
							@class.gclass3_0.fxorder_0.Volume = @class.gclass3_0.double_0;
							@class.gclass3_0.double_22 = 0.0;
							@class.gclass3_0.double_1 = @class.gclass3_0.double_0 / @class.gclass3_0.hedgePair_0.GetLotRatio();
							@class.gclass3_0.double_23 += Order.Volume;
							@class.gclass3_0.string_12 = @class.gclass3_0.string_12 + Class439.smethod_0(-435325185);
							@class.gclass3_0.hedgePair_0.errorCounter1 = 0;
							if (openMethod != OpenMethod.TRAIL_1LEG)
							{
								double num5 = 1.0;
								double num6 = 1.0;
								SessionMapping sessionMapping = lstSessionMappings.FirstOrDefault(@class.method_1);
								if (sessionMapping != null)
								{
									num5 = sessionMapping.getLotMuliplierForInstrument(gClass3.string_7);
								}
								SessionMapping sessionMapping2 = lstSessionMappings.FirstOrDefault(@class.method_2);
								if (sessionMapping2 != null)
								{
									num6 = sessionMapping2.getLotMuliplierForInstrument(gClass3.string_8);
								}
								double num7 = num5 / num6;
								OpenSecondLeg(2, gClass3, openWithMarket: false, gClass3.double_0 / @class.gclass3_0.hedgePair_0.GetLotRatio() / num7);
							}
							text = @class.gclass3_0.fxsession_0.SessionName;
						}
						if (!@class.gclass3_0.bool_0 && @class.gclass3_0.fxsession_1 == session && @class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_1.Type == ordType.LIMIT && @class.gclass3_0.fxorder_1.ClientOrderId == Order.ClientOrderId && (openMethod == OpenMethod.OPEN_2LEG_PENDING || IsLimitIOCOpen2()))
						{
							if (Order.Volume < @class.gclass3_0.hedgePair_0.MinFillSize)
							{
								@class.gclass3_0.double_22 += Order.Volume;
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435323956) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass3_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435324000));
								return true;
							}
							GClass3 gClass4 = new GClass3(@class.gclass3_0);
							(@class.gclass3_0.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_1.smethod_0(@class.gclass3_0.hedgePair_0.SymbolName2, lstSessionMappings));
							gClass4.string_4 = Order.ExchangeOrderId;
							gClass4.dateTime_1 = now;
							gClass4.double_3 = Order.FillPrice;
							gClass4.double_1 = Order.Volume + @class.gclass3_0.double_22;
							gClass4.int_2 = (int)(now - @class.gclass3_0.fxorder_1.CreationDate).TotalMilliseconds;
							gClass4.double_5 = Order.CalcSlippage(@class.gclass3_0.double_19, @class.gclass3_0.hedgePair_0.PointValue);
							gClass4.fxorder_1 = Order;
							gClass4.fxorder_1.Volume = gClass4.double_1;
							gClass4.fxorder_1.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
							gClass4.fxorder_1.Status = ordStatus.FILLED;
							gClass4.fxorder_1.StopPrice = 0.0;
							gClass4.fxorder_1.LimitPrice = 0.0;
							string text3 = Class439.smethod_0(-435397460);
							if (@class.gclass3_0.hedgePair_0.VirtualMode1)
							{
								OpenedDeals.Add(gClass4);
								gClass4.dealStatus_0 = DealStatus.OPENED_DEAL;
								OpenedDeals.Updated = true;
								text3 = Class439.smethod_0(-435324031);
							}
							else
							{
								PendingDeals.Add(gClass4);
								PendingDeals.Updated = true;
							}
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_1.SessionName + Class439.smethod_0(-435324511) + Order.ExchangeOrderId + Class439.smethod_0(-435324014) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435365280) + Order.FillPrice.ToString(Class439.smethod_0(-435409531)));
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324059) + text3 + Class439.smethod_0(-435324041) + gClass4.string_12 + Class439.smethod_0(-435325121) + @class.gclass3_0.string_12 + Class439.smethod_0(-435324096));
							@class.gclass3_0.double_1 = @class.gclass3_0.double_1 - Order.Volume - @class.gclass3_0.double_22;
							@class.gclass3_0.fxorder_1.Volume = @class.gclass3_0.double_1;
							@class.gclass3_0.double_22 = 0.0;
							@class.gclass3_0.double_0 = @class.gclass3_0.double_1 * @class.gclass3_0.hedgePair_0.GetLotRatio();
							@class.gclass3_0.double_23 += Order.Volume;
							@class.gclass3_0.string_12 = @class.gclass3_0.string_12 + Class439.smethod_0(-435325185);
							@class.gclass3_0.hedgePair_0.errorCounter2 = 0;
							if (openMethod != OpenMethod.TRAIL_2LEG)
							{
								double num8 = 1.0;
								double num9 = 1.0;
								SessionMapping sessionMapping3 = lstSessionMappings.FirstOrDefault(@class.method_3);
								if (sessionMapping3 != null)
								{
									num8 = sessionMapping3.getLotMuliplierForInstrument(gClass4.string_7);
								}
								SessionMapping sessionMapping4 = lstSessionMappings.FirstOrDefault(@class.method_4);
								if (sessionMapping4 != null)
								{
									num9 = sessionMapping4.getLotMuliplierForInstrument(gClass4.string_8);
								}
								double num10 = num8 / num9;
								OpenSecondLeg(1, gClass4, openWithMarket: false, gClass4.double_1 * @class.gclass3_0.hedgePair_0.GetLotRatio() * num10);
							}
							text = @class.gclass3_0.fxsession_1.SessionName;
						}
						if (!@class.gclass3_0.bool_0 && @class.gclass3_0.fxsession_0 == session && @class.gclass3_0.fxorder_2 != null && @class.gclass3_0.fxorder_2.Type == ordType.LIMIT && @class.gclass3_0.fxorder_2.ClientOrderId == Order.ClientOrderId && (closeMethod == CloseMethod.CLOSE_1LEG_PENDING || IsLimitIOCClose1()))
						{
							if (Order.Volume < @class.gclass3_0.hedgePair_0.MinFillSize)
							{
								@class.gclass3_0.double_22 += Order.Volume;
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435323956) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass3_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435324000));
								return true;
							}
							GClass3 gClass5 = new GClass3(@class.gclass3_0);
							(@class.gclass3_0.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_0.smethod_0(@class.gclass3_0.hedgePair_0.SymbolName1, lstSessionMappings));
							gClass5.string_9 = Order.ExchangeOrderId;
							gClass5.dateTime_2 = now;
							gClass5.double_8 = Order.FillPrice;
							gClass5.double_0 = Order.Volume + @class.gclass3_0.double_22;
							gClass5.int_3 = (int)(now - @class.gclass3_0.fxorder_2.CreationDate).TotalMilliseconds;
							gClass5.double_10 = Order.CalcSlippage(@class.gclass3_0.double_20, @class.gclass3_0.hedgePair_0.PointValue);
							gClass5.fxorder_2 = Order;
							gClass5.fxorder_2.Volume = gClass5.double_0;
							gClass5.fxorder_2.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
							gClass5.fxorder_2.Status = ordStatus.FILLED;
							string text4 = Class439.smethod_0(-435397460);
							if (@class.gclass3_0.hedgePair_0.VirtualMode2)
							{
								ClosedDeals.Add(gClass5);
								gClass5.dealStatus_0 = DealStatus.CLOSED_DEAL;
								ClosedDeals.Updated = true;
								text4 = Class439.smethod_0(-435411120);
							}
							else
							{
								PendingDeals.Add(gClass5);
								PendingDeals.Updated = true;
							}
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_0.SessionName + Class439.smethod_0(-435324511) + Order.ExchangeOrderId + Class439.smethod_0(-435324014) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435365280) + Order.FillPrice.ToString(Class439.smethod_0(-435409531)));
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324059) + text4 + Class439.smethod_0(-435324041) + gClass5.string_12 + Class439.smethod_0(-435325121) + @class.gclass3_0.string_12 + Class439.smethod_0(-435324096));
							@class.gclass3_0.double_0 = @class.gclass3_0.double_0 - Order.Volume - @class.gclass3_0.double_22;
							@class.gclass3_0.fxorder_2.Volume = @class.gclass3_0.double_0;
							@class.gclass3_0.double_22 = 0.0;
							@class.gclass3_0.double_1 = @class.gclass3_0.double_0 / @class.gclass3_0.hedgePair_0.GetLotRatio();
							@class.gclass3_0.fxorder_0.Volume = @class.gclass3_0.double_0;
							@class.gclass3_0.fxorder_1.Volume = @class.gclass3_0.double_0 / @class.gclass3_0.hedgePair_0.GetLotRatio();
							@class.gclass3_0.double_23 += Order.Volume;
							@class.gclass3_0.string_12 = @class.gclass3_0.string_12 + Class439.smethod_0(-435325185);
							@class.gclass3_0.hedgePair_0.errorCounter1 = 0;
							double num11 = 1.0;
							double num12 = 1.0;
							SessionMapping sessionMapping5 = lstSessionMappings.FirstOrDefault(@class.method_5);
							if (sessionMapping5 != null)
							{
								num11 = sessionMapping5.getLotMuliplierForInstrument(gClass5.string_7);
							}
							SessionMapping sessionMapping6 = lstSessionMappings.FirstOrDefault(@class.method_6);
							if (sessionMapping6 != null)
							{
								num12 = sessionMapping6.getLotMuliplierForInstrument(gClass5.string_8);
							}
							double num13 = num11 / num12;
							CloseSecondLeg(2, gClass5, gClass5.double_0 / @class.gclass3_0.hedgePair_0.GetLotRatio() / num13);
							text = @class.gclass3_0.fxsession_0.SessionName;
						}
						if (!@class.gclass3_0.bool_0 && @class.gclass3_0.fxsession_1 == session && @class.gclass3_0.fxorder_3 != null && @class.gclass3_0.fxorder_3.Type == ordType.LIMIT && @class.gclass3_0.fxorder_3.ClientOrderId == Order.ClientOrderId && (closeMethod == CloseMethod.CLOSE_2LEG_PENDING || IsLimitIOCClose2()))
						{
							if (Order.Volume < @class.gclass3_0.hedgePair_0.MinFillSize)
							{
								@class.gclass3_0.double_22 += Order.Volume;
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435323956) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass3_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435324000));
								return true;
							}
							GClass3 gClass6 = new GClass3(@class.gclass3_0);
							(@class.gclass3_0.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_1.smethod_0(@class.gclass3_0.hedgePair_0.SymbolName2, lstSessionMappings));
							gClass6.string_10 = Order.ExchangeOrderId;
							gClass6.dateTime_3 = now;
							gClass6.double_9 = Order.FillPrice;
							gClass6.double_1 = Order.Volume + @class.gclass3_0.double_22;
							gClass6.int_4 = (int)(now - @class.gclass3_0.fxorder_3.CreationDate).TotalMilliseconds;
							gClass6.double_11 = Order.CalcSlippage(@class.gclass3_0.double_21, @class.gclass3_0.hedgePair_0.PointValue);
							gClass6.fxorder_3 = Order;
							gClass6.fxorder_3.Volume = gClass6.double_1;
							gClass6.fxorder_3.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
							gClass6.fxorder_3.Status = ordStatus.FILLED;
							string text5 = Class439.smethod_0(-435397460);
							if (@class.gclass3_0.hedgePair_0.VirtualMode1)
							{
								ClosedDeals.Add(gClass6);
								gClass6.dealStatus_0 = DealStatus.CLOSED_DEAL;
								ClosedDeals.Updated = true;
								text5 = Class439.smethod_0(-435411120);
							}
							else
							{
								PendingDeals.Add(gClass6);
								PendingDeals.Updated = true;
							}
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_1.SessionName + Class439.smethod_0(-435324511) + Order.ExchangeOrderId + Class439.smethod_0(-435324014) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435365280) + Order.FillPrice.ToString(Class439.smethod_0(-435409531)));
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324059) + text5 + Class439.smethod_0(-435324041) + gClass6.string_12 + Class439.smethod_0(-435325121) + @class.gclass3_0.string_12 + Class439.smethod_0(-435324096));
							@class.gclass3_0.double_1 = @class.gclass3_0.double_1 - Order.Volume - @class.gclass3_0.double_22;
							@class.gclass3_0.fxorder_3.Volume = @class.gclass3_0.double_1;
							@class.gclass3_0.double_22 = 0.0;
							@class.gclass3_0.double_0 = @class.gclass3_0.double_1;
							@class.gclass3_0.fxorder_1.Volume = @class.gclass3_0.double_1;
							@class.gclass3_0.fxorder_0.Volume = @class.gclass3_0.double_1 * @class.gclass3_0.hedgePair_0.GetLotRatio();
							@class.gclass3_0.double_23 += Order.Volume;
							@class.gclass3_0.string_12 = @class.gclass3_0.string_12 + Class439.smethod_0(-435325185);
							@class.gclass3_0.hedgePair_0.errorCounter2 = 0;
							double num14 = 1.0;
							double num15 = 1.0;
							SessionMapping sessionMapping7 = lstSessionMappings.FirstOrDefault(@class.method_7);
							if (sessionMapping7 != null)
							{
								num14 = sessionMapping7.getLotMuliplierForInstrument(gClass6.string_7);
							}
							SessionMapping sessionMapping8 = lstSessionMappings.FirstOrDefault(@class.method_8);
							if (sessionMapping8 != null)
							{
								num15 = sessionMapping8.getLotMuliplierForInstrument(gClass6.string_8);
							}
							double num16 = num14 / num15;
							CloseSecondLeg(1, gClass6, gClass6.double_1 * @class.gclass3_0.hedgePair_0.GetLotRatio() * num16);
							text = @class.gclass3_0.fxsession_1.SessionName;
						}
						break;
					case ordStatus.FILLED:
						Order.LimitPrice = 0.0;
						if (@class.gclass3_0.fxsession_0 == session && @class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_0.ClientOrderId == Order.ClientOrderId)
						{
							text = @class.gclass3_0.fxsession_0.SessionName;
							GClass47 symbolByName = (@class.gclass3_0.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_0.smethod_0(@class.gclass3_0.hedgePair_0.SymbolName1, lstSessionMappings));
							@class.gclass3_0.string_3 = Order.ExchangeOrderId;
							@class.gclass3_0.dateTime_0 = now;
							@class.gclass3_0.double_2 = Order.FillPrice;
							@class.gclass3_0.double_0 = Order.Volume;
							@class.gclass3_0.int_1 = (int)(now - @class.gclass3_0.fxorder_0.CreationDate).TotalMilliseconds;
							if (@class.gclass3_0.hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints)
							{
								@class.gclass3_0.double_4 = Order.CalcSlippage(@class.gclass3_0.double_18, @class.gclass3_0.hedgePair_0.PointValue);
							}
							else
							{
								@class.gclass3_0.double_4 = Order.CalcSlippageInPercents(@class.gclass3_0.double_18);
							}
							@class.gclass3_0.fxorder_0 = Order;
							@class.gclass3_0.fxorder_0.Symbol = symbolByName.Name;
							@class.gclass3_0.hedgePair_0.errorCounter1 = 0;
							if (@class.gclass3_0.double_24 == 0.0)
							{
								@class.gclass3_0.double_24 = Order.Volume;
							}
							if (openMethod == OpenMethod.OPEN_1LEG_PENDING || IsLimitIOCOpen1())
							{
								@class.gclass3_0.double_0 = Order.Volume - @class.gclass3_0.double_23;
								@class.gclass3_0.double_1 = @class.gclass3_0.double_0 / @class.gclass3_0.hedgePair_0.GetLotRatio();
								@class.gclass3_0.fxorder_0.Volume = @class.gclass3_0.double_0;
							}
							@class.gclass3_0.double_22 = 0.0;
							@class.gclass3_0.double_23 = 0.0;
							OpenedDeals.Updated = true;
							if (@class.gclass3_0.double_0 < @class.gclass3_0.hedgePair_0.MinFillSize)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325016) + @class.gclass3_0.double_0.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass3_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325074));
								@class.gclass3_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
								@class.gclass3_0.method_7(this);
								if (OpenedDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass3_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass3_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass3_0);
							}
							else if (Order.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_1 == null && !@class.gclass3_0.hedgePair_0.VirtualMode2 && (openMethod == OpenMethod.OPEN_1LEG || openMethod == OpenMethod.OPEN_1LEG_PENDING))
							{
								OpenSecondLeg(2, @class.gclass3_0, openWithMarket: false);
							}
						}
						else if (@class.gclass3_0.fxsession_1 == session && @class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_1.ClientOrderId == Order.ClientOrderId)
						{
							GClass47 symbolByName2 = (@class.gclass3_0.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_1.smethod_0(@class.gclass3_0.hedgePair_0.SymbolName2, lstSessionMappings));
							@class.gclass3_0.string_4 = Order.ExchangeOrderId;
							@class.gclass3_0.dateTime_1 = now;
							@class.gclass3_0.double_3 = Order.FillPrice;
							@class.gclass3_0.double_1 = Order.Volume;
							@class.gclass3_0.int_2 = (int)(now - @class.gclass3_0.fxorder_1.CreationDate).TotalMilliseconds;
							if (@class.gclass3_0.hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints)
							{
								@class.gclass3_0.double_5 = Order.CalcSlippage(@class.gclass3_0.double_19, @class.gclass3_0.hedgePair_0.PointValue);
							}
							else
							{
								@class.gclass3_0.double_5 = Order.CalcSlippageInPercents(@class.gclass3_0.double_19);
							}
							@class.gclass3_0.fxorder_1 = Order;
							@class.gclass3_0.fxorder_1.Symbol = symbolByName2.Name;
							@class.gclass3_0.hedgePair_0.errorCounter2 = 0;
							if (@class.gclass3_0.double_25 == 0.0)
							{
								@class.gclass3_0.double_25 = Order.Volume;
							}
							if (openMethod == OpenMethod.OPEN_2LEG_PENDING || IsLimitIOCOpen2())
							{
								@class.gclass3_0.double_1 = Order.Volume - @class.gclass3_0.double_23;
								@class.gclass3_0.double_0 = @class.gclass3_0.double_1 * @class.gclass3_0.hedgePair_0.GetLotRatio();
								@class.gclass3_0.fxorder_1.Volume = @class.gclass3_0.double_1;
							}
							@class.gclass3_0.double_22 = 0.0;
							@class.gclass3_0.double_23 = 0.0;
							OpenedDeals.Updated = true;
							if (@class.gclass3_0.double_1 < @class.gclass3_0.hedgePair_0.MinFillSize)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325016) + @class.gclass3_0.double_1.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass3_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325074));
								@class.gclass3_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
								@class.gclass3_0.method_7(this);
								if (OpenedDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass3_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass3_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass3_0);
							}
							else if (Order.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_0 == null && !@class.gclass3_0.hedgePair_0.VirtualMode1 && (openMethod == OpenMethod.OPEN_2LEG || openMethod == OpenMethod.OPEN_2LEG_PENDING))
							{
								OpenSecondLeg(1, @class.gclass3_0, openWithMarket: false);
							}
							text = @class.gclass3_0.fxsession_1.SessionName;
						}
						else if (@class.gclass3_0.fxsession_0 == session && @class.gclass3_0.fxorder_2 != null && @class.gclass3_0.fxorder_2.ClientOrderId == Order.ClientOrderId)
						{
							GClass47 symbolByName3 = (@class.gclass3_0.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_0.smethod_0(@class.gclass3_0.hedgePair_0.SymbolName1, lstSessionMappings));
							@class.gclass3_0.string_9 = Order.ExchangeOrderId;
							@class.gclass3_0.dateTime_2 = now;
							@class.gclass3_0.double_8 = Order.FillPrice;
							@class.gclass3_0.int_3 = (int)(now - @class.gclass3_0.fxorder_2.CreationDate).TotalMilliseconds;
							if (@class.gclass3_0.hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints)
							{
								@class.gclass3_0.double_10 = Order.CalcSlippage(@class.gclass3_0.double_20, @class.gclass3_0.hedgePair_0.PointValue);
							}
							else
							{
								@class.gclass3_0.double_10 = Order.CalcSlippageInPercents(@class.gclass3_0.double_20);
							}
							@class.gclass3_0.fxorder_2 = Order;
							@class.gclass3_0.fxorder_2.Symbol = symbolByName3.Name;
							@class.gclass3_0.hedgePair_0.errorCounter1 = 0;
							if (closeMethod == CloseMethod.CLOSE_1LEG_PENDING)
							{
								@class.gclass3_0.double_0 = Order.Volume - @class.gclass3_0.double_23;
								@class.gclass3_0.double_1 = @class.gclass3_0.double_0 / @class.gclass3_0.hedgePair_0.GetLotRatio();
								@class.gclass3_0.fxorder_2.Volume = @class.gclass3_0.double_0;
							}
							@class.gclass3_0.double_22 = 0.0;
							@class.gclass3_0.double_23 = 0.0;
							if (Order.Volume < @class.gclass3_0.hedgePair_0.MinFillSize)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325016) + @class.gclass3_0.double_0.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass3_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325074));
								@class.gclass3_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
								@class.gclass3_0.method_7(this);
								if (OpenedDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass3_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass3_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass3_0);
							}
							else if (Order.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_3 == null && !@class.gclass3_0.hedgePair_0.VirtualMode2 && (closeMethod == CloseMethod.CLOSE_1LEG || closeMethod == CloseMethod.CLOSE_1LEG_PENDING) && @class.gclass3_0.fxorder_3 == null && @class.gclass3_0.fxorder_1 != null)
							{
								CloseSecondLeg(2, @class.gclass3_0);
							}
							else if (@class.gclass3_0.hedgePair_0.VirtualMode2 && @class.gclass3_0.hedgePair_0.orderMngOptSide1.PartialCloseEnabled && @class.gclass3_0.fxorder_0 != null && Math.Abs(@class.gclass3_0.fxorder_0.Volume - Order.Volume) > 0.01)
							{
								GClass3 gClass = new GClass3(@class.gclass3_0);
								gClass.string_9 = Order.ExchangeOrderId;
								gClass.dateTime_2 = now;
								gClass.double_8 = Order.FillPrice;
								gClass.double_0 = Order.Volume;
								gClass.double_1 = gClass.double_0 / @class.gclass3_0.hedgePair_0.GetLotRatio();
								gClass.int_3 = (int)(now - @class.gclass3_0.fxorder_2.CreationDate).TotalMilliseconds;
								gClass.double_10 = Order.CalcSlippage(@class.gclass3_0.double_20, @class.gclass3_0.hedgePair_0.PointValue);
								gClass.fxorder_2 = Order;
								gClass.fxorder_2.Volume = gClass.double_0;
								gClass.fxorder_2.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
								gClass.fxorder_2.Status = ordStatus.FILLED;
								gClass.dealStatus_0 = DealStatus.CLOSED_DEAL;
								gClass.method_7(this);
								ClosedDeals.Add(gClass);
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325103) + gClass.string_12 + Class439.smethod_0(-435325121) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325179));
								@class.gclass3_0.int_5++;
								@class.gclass3_0.double_0 = @class.gclass3_0.double_0 - Order.Volume;
								@class.gclass3_0.fxorder_2 = null;
								@class.gclass3_0.fxorder_3 = null;
								@class.gclass3_0.double_1 = @class.gclass3_0.double_0 / @class.gclass3_0.hedgePair_0.GetLotRatio();
								@class.gclass3_0.fxorder_0.Volume = @class.gclass3_0.double_0;
								@class.gclass3_0.fxorder_1.Volume = @class.gclass3_0.double_0 / @class.gclass3_0.hedgePair_0.GetLotRatio();
								@class.gclass3_0.double_23 += Order.Volume;
								@class.gclass3_0.double_26 += Order.Volume;
								@class.gclass3_0.string_12 = @class.gclass3_0.string_12 + Class439.smethod_0(-435325185);
								@class.gclass3_0.fxorder_0.StopPrice = 0.0;
								@class.gclass3_0.fxorder_0.LimitPrice = 0.0;
								@class.gclass3_0.hedgePair_0.errorCounter1 = 0;
								if (Order.Comment.Contains(Class439.smethod_0(-435364007)))
								{
									@class.gclass3_0.fxorder_0.ExchangeOrderId = Order.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
									@class.gclass3_0.string_3 = Order.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
								}
							}
							text = @class.gclass3_0.fxsession_0.SessionName;
						}
						else if (@class.gclass3_0.fxsession_1 == session && @class.gclass3_0.fxorder_3 != null && @class.gclass3_0.fxorder_3.ClientOrderId == Order.ClientOrderId)
						{
							GClass47 symbolByName4 = (@class.gclass3_0.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_1.smethod_0(@class.gclass3_0.hedgePair_0.SymbolName2, lstSessionMappings));
							@class.gclass3_0.string_10 = Order.ExchangeOrderId;
							@class.gclass3_0.dateTime_3 = now;
							@class.gclass3_0.double_9 = Order.FillPrice;
							@class.gclass3_0.int_4 = (int)(now - @class.gclass3_0.fxorder_3.CreationDate).TotalMilliseconds;
							if (@class.gclass3_0.hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints)
							{
								@class.gclass3_0.double_11 = Order.CalcSlippage(@class.gclass3_0.double_21, @class.gclass3_0.hedgePair_0.PointValue);
							}
							else
							{
								@class.gclass3_0.double_11 = Order.CalcSlippageInPercents(@class.gclass3_0.double_21);
							}
							@class.gclass3_0.fxorder_3 = Order;
							@class.gclass3_0.fxorder_3.Symbol = symbolByName4.Name;
							@class.gclass3_0.hedgePair_0.errorCounter2 = 0;
							if (closeMethod == CloseMethod.CLOSE_2LEG_PENDING)
							{
								@class.gclass3_0.double_1 = Order.Volume - @class.gclass3_0.double_23;
								@class.gclass3_0.double_0 = @class.gclass3_0.double_1 * @class.gclass3_0.hedgePair_0.GetLotRatio();
								@class.gclass3_0.fxorder_3.Volume = @class.gclass3_0.double_1;
							}
							@class.gclass3_0.double_22 = 0.0;
							@class.gclass3_0.double_23 = 0.0;
							if (Order.Volume < @class.gclass3_0.hedgePair_0.MinFillSize)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325016) + @class.gclass3_0.double_1.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass3_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325074));
								@class.gclass3_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
								@class.gclass3_0.method_7(this);
								if (OpenedDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass3_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass3_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass3_0);
							}
							else if (Order.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_2 == null && !@class.gclass3_0.hedgePair_0.VirtualMode1 && (closeMethod == CloseMethod.CLOSE_2LEG || closeMethod == CloseMethod.CLOSE_2LEG_PENDING) && @class.gclass3_0.fxorder_2 == null && @class.gclass3_0.fxorder_0 != null)
							{
								CloseSecondLeg(1, @class.gclass3_0);
							}
							else if (@class.gclass3_0.hedgePair_0.VirtualMode1 && @class.gclass3_0.hedgePair_0.orderMngOptSide2.PartialCloseEnabled && @class.gclass3_0.fxorder_1 != null && Math.Abs(@class.gclass3_0.fxorder_1.Volume - Order.Volume) > 0.01)
							{
								GClass3 gClass2 = new GClass3(@class.gclass3_0);
								gClass2.string_10 = Order.ExchangeOrderId;
								gClass2.dateTime_3 = now;
								gClass2.double_9 = Order.FillPrice;
								gClass2.double_1 = Order.Volume;
								gClass2.double_0 = gClass2.double_1 * @class.gclass3_0.hedgePair_0.GetLotRatio();
								gClass2.int_4 = (int)(now - @class.gclass3_0.fxorder_3.CreationDate).TotalMilliseconds;
								gClass2.double_11 = Order.CalcSlippage(@class.gclass3_0.double_21, @class.gclass3_0.hedgePair_0.PointValue);
								gClass2.fxorder_3 = Order;
								gClass2.fxorder_3.Volume = gClass2.double_1;
								gClass2.fxorder_3.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
								gClass2.fxorder_3.Status = ordStatus.FILLED;
								gClass2.dealStatus_0 = DealStatus.CLOSED_DEAL;
								gClass2.method_7(this);
								ClosedDeals.Add(gClass2);
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325103) + gClass2.string_12 + Class439.smethod_0(-435325121) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325179));
								@class.gclass3_0.int_5++;
								@class.gclass3_0.double_1 = @class.gclass3_0.double_1 - Order.Volume;
								@class.gclass3_0.fxorder_3 = null;
								@class.gclass3_0.fxorder_2 = null;
								@class.gclass3_0.double_0 = @class.gclass3_0.double_1 * @class.gclass3_0.hedgePair_0.GetLotRatio();
								@class.gclass3_0.fxorder_1.Volume = @class.gclass3_0.double_1;
								@class.gclass3_0.fxorder_0.Volume = @class.gclass3_0.double_1 * @class.gclass3_0.hedgePair_0.GetLotRatio();
								@class.gclass3_0.double_23 += Order.Volume;
								@class.gclass3_0.double_27 += Order.Volume;
								@class.gclass3_0.string_12 = @class.gclass3_0.string_12 + Class439.smethod_0(-435325185);
								@class.gclass3_0.fxorder_1.StopPrice = 0.0;
								@class.gclass3_0.fxorder_1.LimitPrice = 0.0;
								@class.gclass3_0.hedgePair_0.errorCounter2 = 0;
								if (Order.Comment.Contains(Class439.smethod_0(-435364007)))
								{
									@class.gclass3_0.fxorder_1.ExchangeOrderId = Order.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
									@class.gclass3_0.string_4 = Order.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
								}
							}
							text = @class.gclass3_0.fxsession_1.SessionName;
						}
						WriteLog(Class439.smethod_0(-435325196) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325247) + @class.gclass3_0.hedgePair_0.SymbolName1 + Class439.smethod_0(-435325217) + Order.ExchangeOrderId + Class439.smethod_0(-435325268) + Order.FillPrice.ToString(Class439.smethod_0(-435409531)) + Class439.smethod_0(-435325304) + text);
						if (session.quoteConnectionType != SessionType.MT4 && session.quoteConnectionType != SessionType.MT5)
						{
							Order.smethod_5(session, 1.0);
						}
						PnL += Order.Profit;
						if (PlaySoundOnOrder)
						{
							new Thread(Class641.class641_0.method_0).Start();
						}
						if (@class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_0.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_1.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_2 == null && @class.gclass3_0.fxorder_3 == null && PendingDeals.IndexOf(@class.gclass3_0) >= 0)
						{
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325305));
							@class.gclass3_0.dealStatus_0 = DealStatus.OPENED_DEAL;
							@class.gclass3_0.method_6(this);
							lock (PendingDeals)
							{
								PendingDeals.Remove(@class.gclass3_0);
								PendingDeals.Updated = true;
							}
							@class.gclass3_0.bool_1 = false;
							OpenedDeals.Add(@class.gclass3_0);
							OpenedDeals.Updated = true;
							if (IsPendingOpenClose())
							{
								@class.gclass3_0.hedgePair_0.Lots1 -= Math.Min(@class.gclass3_0.double_0, @class.gclass3_0.double_1);
								@class.gclass3_0.hedgePair_0.Lots2 -= Math.Min(@class.gclass3_0.double_0, @class.gclass3_0.double_1);
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325291) + @class.gclass3_0.hedgePair_0.Lots1.ToString(Class439.smethod_0(-435352279)));
							}
							if (RandomClose)
							{
								@class.gclass3_0.dateTime_5 = DateTime.Now.AddSeconds(OrderLifeTime + new Random(Guid.NewGuid().GetHashCode()).Next(1, RandomCloseRange));
							}
						}
						else
						{
							if ((@class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_0.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_1.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_2 != null && @class.gclass3_0.fxorder_2.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_3 != null && @class.gclass3_0.fxorder_3.Status == ordStatus.FILLED) || (@class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_0.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_2 != null && @class.gclass3_0.fxorder_2.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_1 == null && @class.gclass3_0.fxorder_3 == null) || (@class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_1.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_3 != null && @class.gclass3_0.fxorder_3.Status == ordStatus.FILLED && @class.gclass3_0.fxorder_0 == null && @class.gclass3_0.fxorder_2 == null))
							{
								@class.gclass3_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
								@class.gclass3_0.method_7(this);
								AddDealToSummary(@class.gclass3_0);
								@class.gclass3_0.method_6(this);
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435386737));
								if (OpenedDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass3_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass3_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass3_0);
								if (IsPendingOpenClose() && @class.gclass3_0.fxorder_2 != null && @class.gclass3_0.fxorder_3 != null)
								{
									@class.gclass3_0.hedgePair_0.Lots1 += Math.Min(@class.gclass3_0.double_0, @class.gclass3_0.double_1);
									@class.gclass3_0.hedgePair_0.Lots2 += Math.Min(@class.gclass3_0.double_0, @class.gclass3_0.double_1);
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325291) + @class.gclass3_0.hedgePair_0.Lots1.ToString(Class439.smethod_0(-435352279)));
								}
								if ((@class.gclass3_0.hedgePair_0.errorCounter1 > MaxErrors - 1 || @class.gclass3_0.hedgePair_0.errorCounter2 > MaxErrors - 1) && !@class.gclass3_0.hedgePair_0.Blocked)
								{
									int num4 = Math.Max(@class.gclass3_0.hedgePair_0.errorCounter1, @class.gclass3_0.hedgePair_0.errorCounter2);
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + string.Format(Class439.smethod_0(-435325365), num4));
									@class.gclass3_0.hedgePair_0.Blocked = true;
								}
								return true;
							}
							if (@class.gclass3_0.dealStatus_0 != DealStatus.CLOSED_DEAL && !@class.gclass3_0.method_3() && @class.gclass3_0.method_1(this) && @class.gclass3_0.hedgePair_0.errorCounter1 < 10 && @class.gclass3_0.hedgePair_0.errorCounter1 < 10)
							{
								if (!@class.gclass3_0.hedgePair_0.VirtualMode1 && !@class.gclass3_0.hedgePair_0.VirtualMode2)
								{
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325415));
									@class.gclass3_0.bool_0 = true;
									@class.gclass3_0.method_15(this);
								}
								else
								{
									@class.gclass3_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
									@class.gclass3_0.method_7(this);
									AddDealToSummary(@class.gclass3_0);
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass3_0.string_12 + Class439.smethod_0(-435386737));
									if (OpenedDeals.IndexOf(@class.gclass3_0) >= 0)
									{
										OpenedDeals.Remove(@class.gclass3_0);
										OpenedDeals.Updated = true;
									}
									if (PendingDeals.IndexOf(@class.gclass3_0) >= 0)
									{
										PendingDeals.Remove(@class.gclass3_0);
										PendingDeals.Updated = true;
									}
									RejectedDeals.Add(@class.gclass3_0);
									RejectedDeals.Updated = true;
								}
							}
						}
						@class.gclass3_0.hedgePair_0.LastTradeTime = now;
						break;
					case ordStatus.CANCELED:
					case ordStatus.REJECTED:
						if (openMethod != 0)
						{
							@class.gclass3_0.hedgePair_0.LastTradeTime = DateTime.Now.AddHours(-12.0);
						}
						@class.gclass3_0.double_22 = 0.0;
						@class.gclass3_0.double_23 = 0.0;
						if (@class.gclass3_0.fxsession_0 == session && @class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_0.ClientOrderId == Order.ClientOrderId)
						{
							ordType num = @class.gclass3_0.fxorder_0.Type;
							@class.gclass3_0.fxorder_0 = null;
							if (openMethod == OpenMethod.OPEN_BOTH || openMethod == OpenMethod.OPEN_2LEG || openMethod == OpenMethod.TRAIL_2LEG || @class.gclass3_0.bool_0)
							{
								@class.gclass3_0.hedgePair_0.errorCounter1++;
								@class.gclass3_0.hedgePair_0.LastErrorTime = DateTime.Now;
							}
							text = @class.gclass3_0.fxsession_0.SessionName;
							if (num == ordType.LIMIT && SentMarketIfLimitFails1 && @class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_0 == null && @class.gclass3_0.fxorder_2 == null && @class.gclass3_0.fxorder_3 == null)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435324420) + @class.gclass3_0.fxsession_0.SessionName);
								OpenSecondLeg(1, @class.gclass3_0, openWithMarket: true, Order.Volume);
							}
						}
						else if (@class.gclass3_0.fxsession_1 == session && @class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_1.ClientOrderId == Order.ClientOrderId)
						{
							ordType num2 = @class.gclass3_0.fxorder_1.Type;
							@class.gclass3_0.fxorder_1 = null;
							if (openMethod == OpenMethod.OPEN_BOTH || openMethod == OpenMethod.OPEN_1LEG || openMethod == OpenMethod.TRAIL_1LEG || @class.gclass3_0.bool_0)
							{
								@class.gclass3_0.hedgePair_0.errorCounter2++;
								@class.gclass3_0.hedgePair_0.LastErrorTime = DateTime.Now;
							}
							text = @class.gclass3_0.fxsession_1.SessionName;
							if (num2 == ordType.LIMIT && SentMarketIfLimitFails2 && @class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_1 == null && @class.gclass3_0.fxorder_2 == null && @class.gclass3_0.fxorder_3 == null)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435324420) + @class.gclass3_0.fxsession_1.SessionName);
								OpenSecondLeg(2, @class.gclass3_0, openWithMarket: true, Order.Volume);
							}
						}
						else if (@class.gclass3_0.fxsession_0 == session && @class.gclass3_0.fxorder_2 != null && @class.gclass3_0.fxorder_2.ClientOrderId == Order.ClientOrderId)
						{
							@class.gclass3_0.fxorder_2 = null;
							if (closeMethod == CloseMethod.CLOSE_BOTH || closeMethod == CloseMethod.CLOSE_2LEG || @class.gclass3_0.bool_0)
							{
								@class.gclass3_0.hedgePair_0.errorCounter1++;
								@class.gclass3_0.hedgePair_0.LastErrorTime = DateTime.Now;
							}
							text = @class.gclass3_0.fxsession_0.SessionName;
						}
						else if (@class.gclass3_0.fxsession_1 == session && @class.gclass3_0.fxorder_3 != null && @class.gclass3_0.fxorder_3.ClientOrderId == Order.ClientOrderId)
						{
							@class.gclass3_0.fxorder_3 = null;
							if (closeMethod == CloseMethod.CLOSE_BOTH || closeMethod == CloseMethod.CLOSE_1LEG || @class.gclass3_0.bool_0)
							{
								@class.gclass3_0.hedgePair_0.errorCounter2++;
								@class.gclass3_0.hedgePair_0.LastErrorTime = DateTime.Now;
							}
							text = @class.gclass3_0.fxsession_1.SessionName;
						}
						WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435324511) + Order.ExchangeOrderId + Class439.smethod_0(-435356927) + Order.Status.ToString().ToLower() + Class439.smethod_0(-435325304) + text + Class439.smethod_0(-435324496) + Order.Comment);
						if (PlaySoundOnOrderRejected)
						{
							new Thread(Class641.class641_0.method_1).Start();
						}
						if (Order.Comment.Trim() == Class439.smethod_0(-435324540))
						{
							if (@class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_2 == null && @class.gclass3_0.hedgePair_0.VirtualMode1)
							{
								@class.gclass3_0.fxorder_0 = null;
							}
							if (@class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_3 == null && @class.gclass3_0.hedgePair_0.VirtualMode2)
							{
								@class.gclass3_0.fxorder_1 = null;
							}
							if (!@class.gclass3_0.method_3() && @class.gclass3_0.method_1(this))
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325415));
								@class.gclass3_0.bool_0 = true;
								@class.gclass3_0.method_15(this);
							}
							else
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324564));
								@class.gclass3_0.hedgePair_0.Blocked = true;
							}
							return true;
						}
						if (!Order.Comment.Trim().ToLower().Contains(Class439.smethod_0(-435410300)) && !Order.Comment.Trim().ToLower().Contains(Class439.smethod_0(-435375533)))
						{
							if (@class.gclass3_0.fxorder_0 == null && @class.gclass3_0.fxorder_1 == null)
							{
								@class.gclass3_0.dealStatus_0 = DealStatus.REJECTED_DEAL;
								lock (PendingDeals)
								{
									PendingDeals.Remove(@class.gclass3_0);
									PendingDeals.Updated = true;
								}
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435324885));
								RejectedDeals.Add(@class.gclass3_0);
								RejectedDeals.Updated = true;
								return true;
							}
							if (!@class.gclass3_0.method_3() && @class.gclass3_0.method_1(this) && !@class.gclass3_0.hedgePair_0.Blocked)
							{
								if ((@class.gclass3_0.hedgePair_0.VirtualMode1 && @class.gclass3_0.fxorder_1 == null) || (@class.gclass3_0.hedgePair_0.VirtualMode2 && @class.gclass3_0.fxorder_0 == null))
								{
									@class.gclass3_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
									@class.gclass3_0.method_7(this);
									AddDealToSummary(@class.gclass3_0);
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass3_0.string_12 + Class439.smethod_0(-435386737));
									if (OpenedDeals.IndexOf(@class.gclass3_0) >= 0)
									{
										OpenedDeals.Remove(@class.gclass3_0);
										OpenedDeals.Updated = true;
									}
									if (PendingDeals.IndexOf(@class.gclass3_0) >= 0)
									{
										PendingDeals.Remove(@class.gclass3_0);
										PendingDeals.Updated = true;
									}
									RejectedDeals.Add(@class.gclass3_0);
									RejectedDeals.Updated = true;
								}
								else
								{
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325415));
									@class.gclass3_0.bool_0 = true;
									@class.gclass3_0.method_15(this);
								}
							}
							if ((@class.gclass3_0.hedgePair_0.errorCounter1 > MaxErrors - 1 || @class.gclass3_0.hedgePair_0.errorCounter2 > MaxErrors - 1) && !@class.gclass3_0.hedgePair_0.Blocked)
							{
								int num3 = Math.Max(@class.gclass3_0.hedgePair_0.errorCounter1, @class.gclass3_0.hedgePair_0.errorCounter2);
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + string.Format(Class439.smethod_0(-435325365), num3));
								@class.gclass3_0.hedgePair_0.Blocked = true;
							}
							break;
						}
						if ((@class.gclass3_0.fxsession_0.TradeSession == session && @class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_2 == null && @class.gclass3_0.fxorder_3 == null && @class.gclass3_0.hedgePair_0.VirtualMode2) || (@class.gclass3_0.fxsession_1.TradeSession == session && @class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_2 == null && @class.gclass3_0.fxorder_3 == null && @class.gclass3_0.hedgePair_0.VirtualMode1))
						{
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324734) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324715));
							@class.gclass3_0.hedgePair_0.Blocked = true;
							return true;
						}
						if (!@class.gclass3_0.method_3() && @class.gclass3_0.method_1(this))
						{
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass3_0.string_12 + Class439.smethod_0(-435325415));
							@class.gclass3_0.bool_0 = true;
							@class.gclass3_0.method_15(this);
							if (@class.gclass3_0.method_2())
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass3_0.string_12 + Class439.smethod_0(-435386737));
								if (OpenedDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass3_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass3_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass3_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass3_0);
							}
							return true;
						}
						WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324773));
						@class.gclass3_0.hedgePair_0.Blocked = true;
						lock (PendingDeals)
						{
							if (PendingDeals.IndexOf(@class.gclass3_0) != 0)
							{
								@class.gclass3_0.dealStatus_0 = DealStatus.REJECTED_DEAL;
								PendingDeals.Remove(@class.gclass3_0);
								PendingDeals.Updated = true;
								RejectedDeals.Add(@class.gclass3_0);
								RejectedDeals.Updated = true;
							}
						}
						return true;
					case ordStatus.CANCEL_REJECTED:
						if (@class.gclass3_0.fxsession_0 == session && @class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_0.ClientOrderId == Order.ClientOrderId && openMethod == OpenMethod.OPEN_1LEG_PENDING)
						{
							@class.gclass3_0.fxorder_0.CancelationRequested = false;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_0.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435324922));
						}
						if (@class.gclass3_0.fxsession_1 == session && @class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_1.ClientOrderId == Order.ClientOrderId && openMethod == OpenMethod.OPEN_2LEG_PENDING)
						{
							@class.gclass3_0.fxorder_1.CancelationRequested = false;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_1.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435324922));
						}
						if (@class.gclass3_0.fxsession_0 == session && @class.gclass3_0.fxorder_2 != null && @class.gclass3_0.fxorder_2.ClientOrderId == Order.ClientOrderId && closeMethod == CloseMethod.CLOSE_1LEG_PENDING)
						{
							@class.gclass3_0.fxorder_2.CancelationRequested = false;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_0.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435324922));
						}
						if (@class.gclass3_0.fxsession_1 == session && @class.gclass3_0.fxorder_3 != null && @class.gclass3_0.fxorder_3.ClientOrderId == Order.ClientOrderId && closeMethod == CloseMethod.CLOSE_2LEG_PENDING)
						{
							@class.gclass3_0.fxorder_3.CancelationRequested = false;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass3_0.fxsession_1.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435324922));
						}
						break;
					case ordStatus.CLOSED:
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

	private void method_4()
	{
		while (status != StrategyStatus.Stopped)
		{
			try
			{
				GClass77 result;
				while (concurrentQueue_0.TryDequeue(out result))
				{
					method_5(result.fxsession_0, result.gclass47_0);
				}
			}
			catch (Exception ex)
			{
				if (concurrentQueue_0 == null)
				{
					break;
				}
				WriteLog(Class439.smethod_0(-435324186) + ex.Message);
			}
			Thread.Sleep(1);
		}
	}

	private void method_5(FXSession fxsession_0, GClass47 gclass47_0)
	{
		fxsession_0.LastTickTime = DateTime.Now;
		lock (OpenedDealsObject)
		{
			for (int i = 0; i < OpenedDeals.Count; i++)
			{
				GClass3 gClass = OpenedDeals[i];
				if (gClass.dealStatus_0 == DealStatus.OPENED_DEAL && ((gClass.fxsession_0 == fxsession_0 && gClass.fxsession_0.smethod_0(gClass.hedgePair_0.SymbolName1, lstSessionMappings) == gclass47_0.Name && !IgnoreTriggers1) || (gClass.fxsession_1 == fxsession_0 && gClass.fxsession_1.smethod_0(gClass.hedgePair_0.SymbolName2, lstSessionMappings) == gclass47_0.Name && !IgnoreTriggers2)))
				{
					CheckDealForClose(gClass);
				}
			}
		}
		for (int j = 0; j < PairsList.Count; j++)
		{
			HedgePair hedgePair = PairsList[j];
			for (int k = 0; k < lstSessionCombination.Count; k++)
			{
				_ = lstSessionCombination[k];
				if (!lstSessionCombination[k].enabled)
				{
					continue;
				}
				if (hedgePair.RecalcOffsets)
				{
					DateTime dateTime = hedgePair.lstCombinationStatistics[k].LastOffsetCalculationTime.AddMinutes(OffsetCalcPeriod).AddSeconds(-OffsetCalcInterval);
					if (DateTime.Now > dateTime && !hedgePair.lstCombinationStatistics[k].Recalculating)
					{
						if (lstSessionCombination[k].leftSession == fxsession_0 && lstSessionCombination[k].leftSession.smethod_0(hedgePair.SymbolName1, lstSessionMappings) == gclass47_0.Name)
						{
							hedgePair.lstCombinationStatistics[k].Ticks1.Add(new FXTick(gclass47_0.double_4, gclass47_0.double_5));
						}
						if (lstSessionCombination[k].rightSession == fxsession_0 && lstSessionCombination[k].rightSession.smethod_0(hedgePair.SymbolName2, lstSessionMappings) == gclass47_0.Name)
						{
							hedgePair.lstCombinationStatistics[k].Ticks2.Add(new FXTick(gclass47_0.double_4, gclass47_0.double_5));
						}
					}
				}
				if ((lstSessionCombination[k].leftSession != fxsession_0 || !(lstSessionCombination[k].leftSession.smethod_0(hedgePair.SymbolName1, lstSessionMappings) == gclass47_0.Name) || IgnoreTriggers1) && lstSessionCombination[k].rightSession == fxsession_0 && lstSessionCombination[k].rightSession.smethod_0(hedgePair.SymbolName2, lstSessionMappings) == gclass47_0.Name)
				{
					_ = IgnoreTriggers2;
				}
			}
			lock (hedgePair.LockObject)
			{
				findBestCombination(hedgePair);
				if (hedgePair.bestIndexLeft != -1 || hedgePair.bestIndexRight != -1)
				{
					CheckPairForOpen(hedgePair);
				}
			}
		}
	}

	public void ProcessTick(FXSession session, GClass47 Symbol)
	{
		Class640 @class = new Class640();
		@class.fxsession_0 = session;
		if (lstSessionCombination.Exists(@class.method_0) || lstSessionCombination.Exists(@class.method_1))
		{
			GClass77 item = new GClass77(@class.fxsession_0, Symbol);
			concurrentQueue_0.Enqueue(item);
		}
	}

	public bool OpenNewDeal(HedgePair hedgingPair, FXSession FXSession1, FXSession FXSession2, GClass47 Symbol1, GClass47 Symbol2, int TrendDirection1, int TrendDirection2, double LotSize1, double LotSize2, double Slippage1, double Slippage2, double Ask1, double Bid1, double Ask2, double Bid2, double spread1, double spread2, double offset, double curr_diff, int Level, bool SendOrders)
	{
		Class637 @class = new Class637();
		@class.fxsession_0 = FXSession1;
		@class.fxsession_1 = FXSession2;
		GClass3 gClass = new GClass3(hedgingPair);
		gClass.string_1 = @class.fxsession_0.SessionName;
		gClass.string_2 = @class.fxsession_1.SessionName;
		gClass.fxsession_0 = @class.fxsession_0;
		gClass.fxsession_1 = @class.fxsession_1;
		gClass.string_7 = @class.fxsession_0.smethod_0(hedgingPair.SymbolName1, lstSessionMappings);
		gClass.string_8 = @class.fxsession_1.smethod_0(hedgingPair.SymbolName2, lstSessionMappings);
		gClass.dateTime_0 = DateTime.Now;
		gClass.dateTime_1 = DateTime.Now;
		gClass.double_6 = spread1;
		gClass.double_7 = spread2;
		gClass.double_14 = curr_diff;
		gClass.double_16 = offset;
		gClass.string_0 = hedgingPair.PairLabel;
		gClass.int_0 = Level;
		if (TrendDirection1 == 0)
		{
			gClass.string_5 = Class439.smethod_0(-435416935);
			gClass.string_6 = Class439.smethod_0(-435416937);
			gClass.double_18 = Symbol1.double_5;
			gClass.double_19 = Symbol2.double_4;
		}
		else
		{
			gClass.string_5 = Class439.smethod_0(-435416937);
			gClass.string_6 = Class439.smethod_0(-435416935);
			gClass.double_18 = Symbol1.double_4;
			gClass.double_19 = Symbol2.double_5;
		}
		double num = 1.0;
		double num2 = 1.0;
		SessionMapping sessionMapping = lstSessionMappings.FirstOrDefault(@class.method_0);
		if (sessionMapping != null)
		{
			num = sessionMapping.getLotMuliplierForInstrument(hedgingPair.SymbolName1);
		}
		SessionMapping sessionMapping2 = lstSessionMappings.FirstOrDefault(@class.method_1);
		if (sessionMapping2 != null)
		{
			num2 = sessionMapping2.getLotMuliplierForInstrument(hedgingPair.SymbolName2);
		}
		gClass.double_0 = LotSize1 * num;
		gClass.double_1 = LotSize2 * num2;
		if (hedgingPair.EmulatorMode)
		{
			int diff = (int)(Math.Abs(gClass.double_18 - gClass.double_19) / hedgingPair.PointValue);
			double res_slip = 0.0;
			double res_time = 0.0;
			double res_slip2 = 0.0;
			double res_time2 = 0.0;
			HedgePair.EmulateSlippageAndExecTime(diff, ref res_slip, ref res_time);
			HedgePair.EmulateSlippageAndExecTime(diff, ref res_slip2, ref res_time2);
			int num3 = hedgingPair.EmulatorSlippageOpenOn1;
			int num4 = hedgingPair.EmulatorSlippageOpenOn2;
			string exchangeOrderId = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			string exchangeOrderId2 = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			if (emulateSlippage)
			{
				num3 = (int)res_slip;
				gClass.int_1 = (int)res_time;
				num4 = (int)res_slip2;
				gClass.int_2 = (int)res_time2;
				exchangeOrderId = Guid.NewGuid().ToString().Replace(Class439.smethod_0(-435405027), string.Empty);
				exchangeOrderId2 = Guid.NewGuid().ToString().Replace(Class439.smethod_0(-435405027), string.Empty);
			}
			FXOrder fXOrder = new FXOrder();
			fXOrder.Symbol = gClass.string_7;
			fXOrder.Volume = LotSize1 * num;
			fXOrder.RequestedPrice = gClass.double_18;
			fXOrder.ExchangeOrderId = exchangeOrderId;
			fXOrder.Status = ordStatus.FILLED;
			if (TrendDirection1 == 0)
			{
				fXOrder.Side = ordSide.BUY;
				fXOrder.FillPrice = fXOrder.RequestedPrice + (double)num3 * hedgingPair.PointValue;
			}
			else
			{
				fXOrder.Side = ordSide.SELL;
				fXOrder.FillPrice = fXOrder.RequestedPrice - (double)num3 * hedgingPair.PointValue;
			}
			fXOrder.Comment = hedgingPair.Comment1;
			fXOrder.Magic = hedgingPair.MagicNumber1;
			fXOrder.CreationDate = DateTime.Now;
			gClass.fxorder_0 = fXOrder;
			gClass.double_2 = fXOrder.FillPrice;
			gClass.string_3 = fXOrder.ExchangeOrderId;
			gClass.dateTime_0 = DateTime.Now;
			gClass.double_4 = num3;
			FXOrder fXOrder2 = new FXOrder();
			fXOrder2.Symbol = gClass.string_8;
			fXOrder2.Volume = LotSize2 * num2;
			fXOrder2.RequestedPrice = gClass.double_19;
			fXOrder2.Status = ordStatus.FILLED;
			fXOrder2.ExchangeOrderId = exchangeOrderId2;
			if (TrendDirection2 == 0)
			{
				fXOrder2.Side = ordSide.BUY;
				fXOrder2.FillPrice = fXOrder2.RequestedPrice + (double)num4 * hedgingPair.PointValue;
			}
			else
			{
				fXOrder2.Side = ordSide.SELL;
				fXOrder2.FillPrice = fXOrder2.RequestedPrice - (double)num4 * hedgingPair.PointValue;
			}
			fXOrder2.Comment = hedgingPair.Comment2;
			fXOrder2.Magic = hedgingPair.MagicNumber2;
			fXOrder2.CreationDate = DateTime.Now;
			gClass.fxorder_1 = fXOrder2;
			gClass.double_3 = fXOrder2.FillPrice;
			gClass.string_4 = fXOrder2.ExchangeOrderId;
			gClass.dateTime_1 = DateTime.Now;
			gClass.double_5 = num4;
			gClass.dealStatus_0 = DealStatus.OPENED_DEAL;
			gClass.method_6(this);
			hedgingPair.LastTradeTime = DateTime.Now;
			OpenedDeals.Add(gClass);
			OpenedDeals.Updated = true;
			WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435326094) + gClass.string_12 + Class439.smethod_0(-435325599));
			return true;
		}
		PendingDeals.Add(gClass);
		PendingDeals.Updated = true;
		if (hedgingPair.VirtualMode1)
		{
			string exchangeOrderId3 = Class439.smethod_0(-435352267) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			FXOrder fXOrder3 = new FXOrder();
			fXOrder3.Symbol = gClass.string_7;
			fXOrder3.Volume = LotSize1 * num;
			gClass.double_24 = LotSize1 * num;
			fXOrder3.RequestedPrice = gClass.double_18;
			fXOrder3.ExchangeOrderId = exchangeOrderId3;
			fXOrder3.Status = ordStatus.FILLED;
			if (TrendDirection1 == 0)
			{
				fXOrder3.Side = ordSide.BUY;
				fXOrder3.FillPrice = fXOrder3.RequestedPrice + hedgingPair.SlippageOpen1 * hedgingPair.PointValue;
			}
			else
			{
				fXOrder3.Side = ordSide.SELL;
				fXOrder3.FillPrice = fXOrder3.RequestedPrice - hedgingPair.SlippageOpen1 * hedgingPair.PointValue;
			}
			fXOrder3.Comment = hedgingPair.Comment1;
			fXOrder3.Magic = hedgingPair.MagicNumber1;
			fXOrder3.CreationDate = DateTime.Now;
			gClass.fxorder_0 = fXOrder3;
			gClass.double_2 = fXOrder3.FillPrice;
			gClass.string_3 = fXOrder3.ExchangeOrderId;
			gClass.dateTime_0 = DateTime.Now;
			gClass.double_4 = hedgingPair.SlippageOpen1;
		}
		if (hedgingPair.VirtualMode2)
		{
			string exchangeOrderId4 = Class439.smethod_0(-435352267) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			FXOrder fXOrder4 = new FXOrder();
			fXOrder4.Symbol = gClass.string_8;
			fXOrder4.Volume = LotSize2 * num2;
			gClass.double_25 = LotSize2 * num2;
			fXOrder4.RequestedPrice = gClass.double_19;
			fXOrder4.Status = ordStatus.FILLED;
			fXOrder4.ExchangeOrderId = exchangeOrderId4;
			if (TrendDirection2 == 0)
			{
				fXOrder4.Side = ordSide.BUY;
				fXOrder4.FillPrice = fXOrder4.RequestedPrice + hedgingPair.SlippageOpen2 * hedgingPair.PointValue;
			}
			else
			{
				fXOrder4.Side = ordSide.SELL;
				fXOrder4.FillPrice = fXOrder4.RequestedPrice - hedgingPair.SlippageOpen2 * hedgingPair.PointValue;
			}
			fXOrder4.Comment = hedgingPair.Comment2;
			fXOrder4.Magic = hedgingPair.MagicNumber2;
			fXOrder4.CreationDate = DateTime.Now;
			gClass.fxorder_1 = fXOrder4;
			gClass.double_3 = fXOrder4.FillPrice;
			gClass.string_4 = fXOrder4.ExchangeOrderId;
			gClass.dateTime_1 = DateTime.Now;
			gClass.double_5 = hedgingPair.SlippageOpen2;
		}
		OpenMethod openMethod = OpenMethod.OPEN_BOTH;
		SessionCombination sessionCombination = lstSessionCombination.FirstOrDefault(@class.method_2);
		if (sessionCombination != null)
		{
			openMethod = sessionCombination.openMethod;
			_ = sessionCombination.closeMethod;
		}
		if ((openMethod == OpenMethod.OPEN_BOTH || openMethod == OpenMethod.OPEN_1LEG || openMethod == OpenMethod.TRAIL_1LEG) && !hedgingPair.VirtualMode1)
		{
			FXOrder fXOrder5 = new FXOrder();
			fXOrder5.Symbol = gClass.string_7;
			fXOrder5.Volume = LotSize1 * num;
			if (TrendDirection1 == 0)
			{
				fXOrder5.Side = ordSide.BUY;
			}
			else
			{
				fXOrder5.Side = ordSide.SELL;
			}
			double num5 = Slippage1 * hedgingPair.PointValue;
			if (@class.fxsession_0.quoteConnectionType == SessionType.MT4)
			{
				num5 = 0.0;
			}
			fXOrder5.RequestedPrice = gClass.double_18;
			if (fXOrder5.Side == ordSide.BUY)
			{
				fXOrder5.LimitPrice = ((hedgingPair.slippInputMethod == SlippageInputMethod.simPoints) ? (gClass.double_18 + num5) : (gClass.double_18 + gClass.double_18 * Slippage1 / 100.0));
			}
			else
			{
				fXOrder5.LimitPrice = ((hedgingPair.slippInputMethod == SlippageInputMethod.simPoints) ? (gClass.double_18 - num5) : (gClass.double_18 - gClass.double_18 * Slippage1 / 100.0));
			}
			if (OpenWithLimitOrders1 && @class.fxsession_0.smethod_1())
			{
				fXOrder5.Type = ordType.LIMIT;
				fXOrder5.TimeInForce = ordTimeInForce.FOK;
				if (LimitOrdersTypeOpen1 == Class439.smethod_0(-435410784))
				{
					fXOrder5.TimeInForce = ordTimeInForce.FOK;
				}
				if (LimitOrdersTypeOpen1 == Class439.smethod_0(-435410754))
				{
					fXOrder5.TimeInForce = ordTimeInForce.IOC;
				}
			}
			else
			{
				fXOrder5.Type = ordType.MARKET;
			}
			fXOrder5.Slippage = Slippage1;
			fXOrder5.Comment = hedgingPair.Comment1;
			fXOrder5.Magic = hedgingPair.MagicNumber1;
			fXOrder5.CreationDate = DateTime.Now;
			fXOrder5.Margin = hedgingPair.LeverageOpen1;
			fXOrder5.TTL = TTL1;
			gClass.fxorder_0 = fXOrder5;
			if (Symbol1.string_7 != string.Empty)
			{
				fXOrder5.Comment = Symbol1.string_7;
			}
			if (SendOrders && !(@class.fxsession_0.TradeSession as GInterface0).SendOrder(fXOrder5))
			{
				WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435364357) + @class.fxsession_0.SessionName + Class439.smethod_0(-435352316));
				gClass.fxorder_0 = null;
				if (openMethod == OpenMethod.OPEN_1LEG || openMethod == OpenMethod.TRAIL_1LEG)
				{
					hedgingPair.errorCounter1++;
					PendingDeals.Remove(gClass);
					PendingDeals.Updated = true;
					return false;
				}
			}
		}
		if ((openMethod == OpenMethod.OPEN_BOTH || openMethod == OpenMethod.OPEN_2LEG || openMethod == OpenMethod.TRAIL_2LEG) && !hedgingPair.VirtualMode2)
		{
			FXOrder fXOrder6 = new FXOrder();
			fXOrder6.Symbol = gClass.string_8;
			fXOrder6.Volume = LotSize2 * num2;
			if (TrendDirection2 == 0)
			{
				fXOrder6.Side = ordSide.BUY;
			}
			else
			{
				fXOrder6.Side = ordSide.SELL;
			}
			double num6 = Slippage2 * hedgingPair.PointValue;
			if (@class.fxsession_1.quoteConnectionType == SessionType.MT4)
			{
				num6 = 0.0;
			}
			fXOrder6.RequestedPrice = gClass.double_19;
			if (fXOrder6.Side == ordSide.BUY)
			{
				fXOrder6.LimitPrice = ((hedgingPair.slippInputMethod == SlippageInputMethod.simPoints) ? (gClass.double_19 + num6) : (gClass.double_19 + gClass.double_19 * Slippage2 / 100.0));
			}
			else
			{
				fXOrder6.LimitPrice = ((hedgingPair.slippInputMethod == SlippageInputMethod.simPoints) ? (gClass.double_19 - num6) : (gClass.double_19 - gClass.double_19 * Slippage2 / 100.0));
			}
			if (OpenWithLimitOrders2 && @class.fxsession_1.smethod_1())
			{
				fXOrder6.Type = ordType.LIMIT;
				fXOrder6.TimeInForce = ordTimeInForce.FOK;
				if (LimitOrdersTypeOpen2 == Class439.smethod_0(-435410784))
				{
					fXOrder6.TimeInForce = ordTimeInForce.FOK;
				}
				if (LimitOrdersTypeOpen2 == Class439.smethod_0(-435410754))
				{
					fXOrder6.TimeInForce = ordTimeInForce.IOC;
				}
			}
			else
			{
				fXOrder6.Type = ordType.MARKET;
			}
			fXOrder6.Slippage = Slippage2;
			fXOrder6.Comment = hedgingPair.Comment2;
			fXOrder6.Magic = hedgingPair.MagicNumber2;
			fXOrder6.CreationDate = DateTime.Now;
			fXOrder6.Margin = hedgingPair.LeverageOpen2;
			fXOrder6.TTL = TTL2;
			gClass.fxorder_1 = fXOrder6;
			if (Symbol2.string_7 != string.Empty)
			{
				fXOrder6.Comment = Symbol2.string_7;
			}
			if (SendOrders && !(@class.fxsession_1.TradeSession as GInterface0).SendOrder(fXOrder6))
			{
				WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435364357) + @class.fxsession_1.SessionName + Class439.smethod_0(-435352316));
				gClass.fxorder_1 = null;
				if (openMethod == OpenMethod.OPEN_2LEG || openMethod == OpenMethod.TRAIL_2LEG)
				{
					hedgingPair.errorCounter2++;
					PendingDeals.Remove(gClass);
					PendingDeals.Updated = true;
					return false;
				}
			}
		}
		if (openMethod == OpenMethod.OPEN_1LEG_PENDING)
		{
			FXOrder fXOrder7 = new FXOrder();
			fXOrder7.Symbol = gClass.string_7;
			fXOrder7.Volume = LotSize1 * num;
			if (TrendDirection1 == 0)
			{
				fXOrder7.Side = ordSide.BUY;
			}
			else
			{
				fXOrder7.Side = ordSide.SELL;
			}
			double num7 = (double)hedgingPair.PendingStep * hedgingPair.PointValue;
			if (spread1 <= (double)hedgingPair.PendingSpread)
			{
				num7 = 0.0;
			}
			fXOrder7.Type = ordType.LIMIT;
			fXOrder7.TimeInForce = ordTimeInForce.GTC;
			if (fXOrder7.Side == ordSide.BUY)
			{
				fXOrder7.LimitPrice = Bid1 + num7;
			}
			else
			{
				fXOrder7.LimitPrice = Ask1 - num7;
			}
			fXOrder7.RequestedPrice = fXOrder7.LimitPrice;
			fXOrder7.Comment = hedgingPair.Comment1;
			fXOrder7.Magic = hedgingPair.MagicNumber1;
			fXOrder7.CreationDate = DateTime.Now;
			gClass.fxorder_0 = fXOrder7;
			fXOrder7.Margin = hedgingPair.LeverageOpen1;
			fXOrder7.TTL = TTL1;
			if (Symbol1.string_7 != string.Empty)
			{
				fXOrder7.Comment = Symbol1.string_7;
			}
			if (!(@class.fxsession_0.TradeSession as GInterface0).SendOrder(fXOrder7))
			{
				WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435364357) + @class.fxsession_0.SessionName + Class439.smethod_0(-435352316));
				gClass.fxorder_0 = null;
				PendingDeals.Remove(gClass);
				PendingDeals.Updated = true;
				return false;
			}
		}
		if (openMethod == OpenMethod.OPEN_2LEG_PENDING)
		{
			FXOrder fXOrder8 = new FXOrder();
			fXOrder8.Symbol = gClass.string_8;
			fXOrder8.Volume = LotSize2 * num2;
			if (TrendDirection2 == 0)
			{
				fXOrder8.Side = ordSide.BUY;
			}
			else
			{
				fXOrder8.Side = ordSide.SELL;
			}
			double num8 = (double)hedgingPair.PendingStep * hedgingPair.PointValue;
			if (spread2 <= (double)hedgingPair.PendingSpread)
			{
				num8 = 0.0;
			}
			fXOrder8.Type = ordType.LIMIT;
			fXOrder8.TimeInForce = ordTimeInForce.GTC;
			if (fXOrder8.Side == ordSide.BUY)
			{
				fXOrder8.LimitPrice = Bid2 + num8;
			}
			else
			{
				fXOrder8.LimitPrice = Ask2 - num8;
			}
			fXOrder8.RequestedPrice = fXOrder8.LimitPrice;
			fXOrder8.Comment = hedgingPair.Comment2;
			fXOrder8.Magic = hedgingPair.MagicNumber2;
			fXOrder8.CreationDate = DateTime.Now;
			gClass.fxorder_1 = fXOrder8;
			fXOrder8.Margin = hedgingPair.LeverageOpen2;
			fXOrder8.TTL = TTL2;
			if (Symbol2.string_7 != string.Empty)
			{
				fXOrder8.Comment = Symbol2.string_7;
			}
			if (!(@class.fxsession_1.TradeSession as GInterface0).SendOrder(fXOrder8))
			{
				WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435364357) + @class.fxsession_1.SessionName + Class439.smethod_0(-435352316));
				gClass.fxorder_1 = null;
				PendingDeals.Remove(gClass);
				PendingDeals.Updated = true;
				return false;
			}
		}
		hedgingPair.LastTradeTime = DateTime.Now;
		WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435324227) + gClass.string_12 + Class439.smethod_0(-435364259));
		return true;
	}

	public bool IsTradingPeriod(TimeSpan TimeToStartTrade, TimeSpan TimeToStopTrade)
	{
		if (TimeToStartTrade != TimeSpan.Zero || TimeToStopTrade != TimeSpan.Zero)
		{
			TimeSpan timeSpan = new TimeSpan(0, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
			if (TimeToStopTrade < TimeToStartTrade && timeSpan > TimeToStopTrade && timeSpan < TimeToStartTrade)
			{
				return false;
			}
			if (TimeToStopTrade >= TimeToStartTrade && (timeSpan > TimeToStopTrade || timeSpan < TimeToStartTrade))
			{
				return false;
			}
		}
		return true;
	}

	public void findBestCombination(HedgePair hedgingPair)
	{
		Class647 @class = new Class647();
		@class.multiHedgeStrategy_0 = this;
		hedgingPair.bestIndexLeft = -1;
		hedgingPair.bestIndexRight = -1;
		double num = -2147483648.0;
		double num2 = -2147483648.0;
		@class.int_0 = 0;
		while (@class.int_0 < lstSessionCombination.Count)
		{
			if (lstSessionCombination[@class.int_0].enabled && (lstSessionCombination[@class.int_0].leftSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (lstSessionCombination[@class.int_0].rightSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (lstSessionCombination[@class.int_0].leftSession.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED && (lstSessionCombination[@class.int_0].rightSession.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
			{
				CombinationStatistics combinationStatistics = hedgingPair.lstCombinationStatistics[@class.int_0];
				if (combinationStatistics != null)
				{
					SessionMapping sessionMapping = lstSessionMappings.FirstOrDefault(@class.method_0);
					SessionMapping sessionMapping2 = lstSessionMappings.FirstOrDefault(@class.method_1);
					GClass47 symbolByName = (lstSessionCombination[@class.int_0].leftSession.QuotesSession as GInterface0).GetSymbolByName(lstSessionCombination[@class.int_0].leftSession.smethod_0(hedgingPair.SymbolName1, lstSessionMappings));
					GClass47 symbolByName2 = (lstSessionCombination[@class.int_0].rightSession.QuotesSession as GInterface0).GetSymbolByName(lstSessionCombination[@class.int_0].rightSession.smethod_0(hedgingPair.SymbolName2, lstSessionMappings));
					if (symbolByName != null && symbolByName2 != null && !(symbolByName.double_4 < 1E-10) && !(symbolByName.double_5 < 1E-10) && !(symbolByName2.double_4 < 1E-10) && !(symbolByName2.double_5 < 1E-10) && (!hedgingPair.RecalcOffsets || combinationStatistics.offsetsRecalculated))
					{
						double double_ = symbolByName.double_4;
						double double_2 = symbolByName.double_5;
						double double_3 = symbolByName2.double_4;
						double double_4 = symbolByName2.double_5;
						double num3 = combinationStatistics.Offset * hedgingPair.PointValue;
						_ = hedgingPair.DiffToOpen;
						if (hedgingPair.lstOpenCloseEntry.Count > 0)
						{
							foreach (TOpenCloseEntry item in hedgingPair.lstOpenCloseEntry)
							{
								TimeSpan timeSpan = new TimeSpan(0, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
								TimeSpan timeSpan2 = new TimeSpan(0, item.StartHour, 0, 0);
								TimeSpan timeSpan3 = new TimeSpan(0, item.EndHour, 0, 0);
								if (timeSpan3 < timeSpan2 && (timeSpan >= timeSpan2 || timeSpan <= timeSpan3))
								{
									_ = item.OpenDiff;
								}
								if (timeSpan3 >= timeSpan2 && timeSpan >= timeSpan2 && timeSpan < timeSpan3)
								{
									_ = item.OpenDiff;
								}
							}
						}
						double num4 = (double_2 - double_) / hedgingPair.PointValue;
						double num5 = (double_4 - double_3) / hedgingPair.PointValue;
						if (hedgingPair.diffInputMethod == DiffInputMethod.dimPoints)
						{
							combinationStatistics.CurrDiff1 = (double_ - double_4 - num3) / hedgingPair.PointValue;
							combinationStatistics.CurrDiff2 = (double_3 - double_2 + num3) / hedgingPair.PointValue;
						}
						if (hedgingPair.diffInputMethod == DiffInputMethod.dimCurrency)
						{
							combinationStatistics.CurrDiff1 = double_ * hedgingPair.Lots1 - 0.01 * double_ * hedgingPair.Lots1 * hedgingPair.TradeComission1 - double_4 * hedgingPair.Lots2 - 0.01 * double_4 * hedgingPair.Lots2 * hedgingPair.TradeComission2;
							combinationStatistics.CurrDiff2 = double_3 * hedgingPair.Lots2 - 0.01 * double_3 * hedgingPair.Lots2 * hedgingPair.TradeComission2 - double_2 * hedgingPair.Lots1 - 0.01 * double_2 * hedgingPair.Lots1 * hedgingPair.TradeComission1;
						}
						if (hedgingPair.diffInputMethod == DiffInputMethod.dimPercents)
						{
							combinationStatistics.CurrDiff1 = 100.0 * (double_ - double_4 - num3) / Math.Max(double_, double_4);
							combinationStatistics.CurrDiff2 = 100.0 * (double_3 - double_2 + num3) / Math.Max(double_3, double_2);
						}
						combinationStatistics.CurrSpread1 = num4;
						combinationStatistics.CurrSpread2 = num5;
						if (!(num4 < 0.0) && !(num5 < 0.0) && (sessionMapping == null || !(sessionMapping.MaxSpread > 0.0) || !(num4 >= sessionMapping.MaxSpread)) && (sessionMapping == null || !(sessionMapping.MinSpread > 0.0) || !(num4 <= sessionMapping.MinSpread)) && (sessionMapping2 == null || !(sessionMapping2.MaxSpread > 0.0) || !(num5 >= sessionMapping2.MaxSpread)) && (sessionMapping2 == null || !(sessionMapping2.MinSpread > 0.0) || !(num5 <= sessionMapping2.MinSpread)) && (hedgingPair.MaxOffsetDeviationOpen == 0.0 || hedgingPair.DiffToOpen == 0.0 || !(Math.Abs(combinationStatistics.OffsetDeviation / hedgingPair.DiffToOpen) * 100.0 > hedgingPair.MaxOffsetDeviationOpen)) && (!(Math.Abs(hedgingPair.MaxDiffToOpen) > 1E-10) || !(combinationStatistics.CurrDiff1 >= hedgingPair.MaxDiffToOpen)) && (!(Math.Abs(hedgingPair.MaxDiffToOpen) > 1E-10) || !(combinationStatistics.CurrDiff2 >= hedgingPair.MaxDiffToOpen)) && (lstSessionCombination[@class.int_0].leftSession.AllowedTradeInterval <= 0 || !((DateTime.Now - (lstSessionCombination[@class.int_0].leftSession.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)lstSessionCombination[@class.int_0].leftSession.AllowedTradeInterval)) && (lstSessionCombination[@class.int_0].rightSession.AllowedTradeInterval <= 0 || !((DateTime.Now - (lstSessionCombination[@class.int_0].rightSession.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)lstSessionCombination[@class.int_0].rightSession.AllowedTradeInterval)) && !(lstSessionCombination[@class.int_0].leftSession.TradeSession as GInterface0).ProcessingOrder && !(lstSessionCombination[@class.int_0].rightSession.TradeSession as GInterface0).ProcessingOrder && (MaxDelay1 <= 0 || !((DateTime.Now - symbolByName.dateTime_0).TotalMilliseconds > (double)MaxDelay1)) && (MaxDelay1 <= 0 || !((DateTime.Now - symbolByName.dateTime_1).TotalMilliseconds > (double)MaxDelay1)) && (MaxDelay2 <= 0 || !((DateTime.Now - symbolByName2.dateTime_0).TotalMilliseconds > (double)MaxDelay2)) && (MaxDelay2 <= 0 || !((DateTime.Now - symbolByName2.dateTime_1).TotalMilliseconds > (double)MaxDelay2)))
						{
							if (combinationStatistics.CurrDiff1 > combinationStatistics.MaxDiff1)
							{
								combinationStatistics.MaxDiff1 = combinationStatistics.CurrDiff1;
							}
							if (combinationStatistics.CurrDiff2 > combinationStatistics.MaxDiff2)
							{
								combinationStatistics.MaxDiff2 = combinationStatistics.CurrDiff2;
							}
							if (combinationStatistics.CurrDiff1 > hedgingPair.MaxDiffLeft)
							{
								hedgingPair.MaxDiffLeft = combinationStatistics.CurrDiff1;
								hedgingPair.maxIndexLeft = @class.int_0;
							}
							if (combinationStatistics.CurrDiff2 > hedgingPair.MaxDiffRight)
							{
								hedgingPair.MaxDiffRight = combinationStatistics.CurrDiff2;
								hedgingPair.maxIndexRight = @class.int_0;
							}
							if (combinationStatistics.CurrDiff1 > num)
							{
								num = combinationStatistics.CurrDiff1;
								hedgingPair.bestIndexLeft = @class.int_0;
							}
							if (combinationStatistics.CurrDiff2 > num2)
							{
								num2 = combinationStatistics.CurrDiff2;
								hedgingPair.bestIndexRight = @class.int_0;
							}
						}
					}
				}
			}
			@class.int_0++;
		}
	}

	public bool CheckPairForOpen(HedgePair hedgingPair)
	{
		Class642 @class = new Class642();
		@class.hedgePair_0 = hedgingPair;
		try
		{
			if (!@class.hedgePair_0.Enabled)
			{
				return false;
			}
			if (@class.hedgePair_0.Blocked)
			{
				return false;
			}
			if (!IsTradingPeriod(TimeToStartTrade, TimeToStopTrade))
			{
				return false;
			}
			if ((@class.hedgePair_0.errorCounter1 > 0 || @class.hedgePair_0.errorCounter2 > 0) && (DateTime.Now - @class.hedgePair_0.LastErrorTime).TotalSeconds < 20.0)
			{
				return false;
			}
			int maxDealsAtTheSameTime = @class.hedgePair_0.MaxDealsAtTheSameTime;
			int num = 0;
			lock (OpenedDealsObject)
			{
				for (int i = 0; i < OpenedDeals.Count; i++)
				{
					if (OpenedDeals[i].hedgePair_0 == @class.hedgePair_0)
					{
						num++;
					}
				}
			}
			int num2 = 0;
			while (true)
			{
				if (num2 < PendingDeals.Count)
				{
					GClass3 gClass = PendingDeals[num2];
					if (gClass.hedgePair_0 == @class.hedgePair_0)
					{
						num++;
						if (gClass.method_3())
						{
							break;
						}
					}
					num2++;
					continue;
				}
				if (num >= maxDealsAtTheSameTime)
				{
					return false;
				}
				if (@class.hedgePair_0.MaxLotSizeTotal > 1E-06)
				{
					double num3 = @class.hedgePair_0.Lots1;
					DealRecordsList dealRecordsList = new DealRecordsList();
					try
					{
						lock (PendingDeals)
						{
							dealRecordsList.AddRange(PendingDeals.ToList());
						}
					}
					catch (Exception)
					{
					}
					try
					{
						lock (OpenedDealsObject)
						{
							dealRecordsList.AddRange(OpenedDeals.ToList());
						}
					}
					catch (Exception)
					{
					}
					for (int j = 0; j < dealRecordsList.Count; j++)
					{
						GClass3 gClass2 = dealRecordsList[j];
						if (gClass2.hedgePair_0 == @class.hedgePair_0 && gClass2.fxorder_0 != null)
						{
							num3 += gClass2.fxorder_0.Volume;
						}
					}
					if (num3 > @class.hedgePair_0.MaxLotSizeTotal)
					{
						return false;
					}
				}
				if (IsPendingOpenClose())
				{
					DealRecordsList dealRecordsList2 = new DealRecordsList();
					try
					{
						lock (PendingDeals)
						{
							dealRecordsList2.AddRange(PendingDeals.ToList());
						}
					}
					catch (Exception)
					{
					}
					try
					{
						lock (OpenedDealsObject)
						{
							dealRecordsList2.AddRange(OpenedDeals.ToList());
						}
					}
					catch (Exception)
					{
					}
					for (int k = 0; k < dealRecordsList2.Count; k++)
					{
						GClass3 gClass3 = dealRecordsList2[k];
						if (gClass3.hedgePair_0 == @class.hedgePair_0 && gClass3.method_17())
						{
							return false;
						}
					}
				}
				if (IsPendingOpenClose() && (@class.hedgePair_0.Lots1 <= @class.hedgePair_0.MinFillSize || @class.hedgePair_0.Lots2 <= @class.hedgePair_0.MinFillSize))
				{
					return false;
				}
				if (UseNewsFilter)
				{
					if (NewsAction == 0 && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolName1) && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolName2))
					{
						return false;
					}
					if (NewsAction == 1 && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolName1) && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolName2))
					{
						return false;
					}
				}
				if (!enabled)
				{
					return false;
				}
				if (TradePause > 0)
				{
					for (int l = 0; l < PairsList.Count; l++)
					{
						HedgePair hedgePair = PairsList[l];
						if ((@class.hedgePair_0.SymbolName1 == hedgePair.SymbolName1 || @class.hedgePair_0.SymbolName1 == hedgePair.SymbolName2 || @class.hedgePair_0.SymbolName2 == hedgePair.SymbolName2 || @class.hedgePair_0.SymbolName2 == hedgePair.SymbolName1) && !((DateTime.Now - hedgePair.LastTradeTime).TotalSeconds >= (double)TradePause))
						{
							return false;
						}
					}
				}
				double num4 = @class.hedgePair_0.Lots1;
				double num5 = @class.hedgePair_0.Lots2;
				double num6 = @class.hedgePair_0.SlippageOpen1;
				double num7 = @class.hedgePair_0.SlippageOpen2;
				int num8 = -1;
				int num9 = -1;
				double num10 = 0.0;
				int level = 0;
				_ = @class.hedgePair_0.DiffToOpen;
				if (@class.hedgePair_0.lstOpenCloseEntry.Count > 0)
				{
					foreach (TOpenCloseEntry item in @class.hedgePair_0.lstOpenCloseEntry)
					{
						TimeSpan timeSpan = new TimeSpan(0, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
						TimeSpan timeSpan2 = new TimeSpan(0, item.StartHour, 0, 0);
						TimeSpan timeSpan3 = new TimeSpan(0, item.EndHour, 0, 0);
						if (timeSpan3 < timeSpan2 && (timeSpan >= timeSpan2 || timeSpan <= timeSpan3))
						{
							_ = item.OpenDiff;
						}
						if (timeSpan3 >= timeSpan2 && timeSpan >= timeSpan2 && timeSpan < timeSpan3)
						{
							_ = item.OpenDiff;
						}
					}
				}
				if (@class.hedgePair_0.diffInputMethod != 0)
				{
				}
				_ = @class.hedgePair_0.diffInputMethod;
				_ = @class.hedgePair_0.diffInputMethod;
				@class.gclass47_0 = null;
				GClass47 gClass4 = null;
				int index = -1;
				CombinationStatistics combinationStatistics = ((@class.hedgePair_0.bestIndexLeft >= 0) ? @class.hedgePair_0.lstCombinationStatistics[@class.hedgePair_0.bestIndexLeft] : null);
				CombinationStatistics combinationStatistics2 = ((@class.hedgePair_0.bestIndexRight >= 0) ? @class.hedgePair_0.lstCombinationStatistics[@class.hedgePair_0.bestIndexRight] : null);
				if (@class.hedgePair_0.AllowSell1 && @class.hedgePair_0.AllowBuy2 && @class.hedgePair_0.bestIndexLeft >= 0 && combinationStatistics.CurrDiff1 >= @class.hedgePair_0.DiffToOpen)
				{
					num8 = 1;
					num9 = 0;
					num10 = combinationStatistics.CurrDiff1;
					@class.gclass47_0 = (lstSessionCombination[@class.hedgePair_0.bestIndexLeft].leftSession.QuotesSession as GInterface0).GetSymbolByName(lstSessionCombination[@class.hedgePair_0.bestIndexLeft].leftSession.smethod_0(@class.hedgePair_0.SymbolName1, lstSessionMappings));
					gClass4 = (lstSessionCombination[@class.hedgePair_0.bestIndexLeft].rightSession.QuotesSession as GInterface0).GetSymbolByName(lstSessionCombination[@class.hedgePair_0.bestIndexLeft].rightSession.smethod_0(@class.hedgePair_0.SymbolName2, lstSessionMappings));
					index = @class.hedgePair_0.bestIndexLeft;
				}
				else if (@class.hedgePair_0.AllowSell2 && @class.hedgePair_0.AllowBuy1 && @class.hedgePair_0.bestIndexRight >= 0 && combinationStatistics2.CurrDiff2 >= @class.hedgePair_0.DiffToOpen)
				{
					num8 = 0;
					num9 = 1;
					num10 = combinationStatistics2.CurrDiff2;
					@class.gclass47_0 = (lstSessionCombination[@class.hedgePair_0.bestIndexRight].leftSession.QuotesSession as GInterface0).GetSymbolByName(lstSessionCombination[@class.hedgePair_0.bestIndexRight].leftSession.smethod_0(@class.hedgePair_0.SymbolName1, lstSessionMappings));
					gClass4 = (lstSessionCombination[@class.hedgePair_0.bestIndexRight].rightSession.QuotesSession as GInterface0).GetSymbolByName(lstSessionCombination[@class.hedgePair_0.bestIndexRight].rightSession.smethod_0(@class.hedgePair_0.SymbolName2, lstSessionMappings));
					index = @class.hedgePair_0.bestIndexRight;
				}
				if (num8 != -1 && num9 != -1)
				{
					if (@class.hedgePair_0.CheckDirection)
					{
						@class.string_0 = ((num8 == 0) ? Class439.smethod_0(-435416935) : Class439.smethod_0(-435416937));
						if (OpenedDeals.FirstOrDefault(@class.method_0) != null)
						{
							return false;
						}
					}
					if (@class.hedgePair_0.ReverseTrading)
					{
						int num11 = num8;
						num8 = num9;
						num9 = num11;
					}
					if (@class.hedgePair_0.DynamicSlippageOpen1)
					{
						num6 = num10 - @class.hedgePair_0.DiffToOpen;
					}
					if (@class.hedgePair_0.DynamicSlippageOpen2)
					{
						num7 = num10 - @class.hedgePair_0.DiffToOpen;
					}
					if (num6 < @class.hedgePair_0.SlippageOpen1)
					{
						num6 = @class.hedgePair_0.SlippageOpen1;
					}
					if (num7 < @class.hedgePair_0.SlippageOpen2)
					{
						num7 = @class.hedgePair_0.SlippageOpen2;
					}
					if (@class.hedgePair_0.CheckQuantity1 && ((num8 == 0 && @class.gclass47_0.double_7 > 1E-05 && @class.gclass47_0.double_7 < num4) || (num8 == 1 && @class.gclass47_0.double_6 > 1E-05 && @class.gclass47_0.double_6 < num4)))
					{
						WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435324403));
						return false;
					}
					if (@class.hedgePair_0.CheckQuantity2 && ((num9 == 0 && gClass4.double_7 > 1E-05 && gClass4.double_7 < num5) || (num9 == 1 && gClass4.double_6 > 1E-05 && gClass4.double_6 < num5)))
					{
						WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435324403));
						return false;
					}
					if (@class.hedgePair_0.TradeOnlyAvailableQuantity)
					{
						double num12 = 1000000000000.0;
						double val = 1000000000000.0;
						if (num8 == 0 && @class.gclass47_0.double_7 > 1E-05)
						{
							num12 = @class.gclass47_0.double_7;
						}
						if (num8 == 1 && @class.gclass47_0.double_6 > 1E-05)
						{
							num12 = @class.gclass47_0.double_6;
						}
						if (num9 == 0 && gClass4.double_7 > 1E-05)
						{
							val = gClass4.double_7;
						}
						if (num9 == 1 && gClass4.double_6 > 1E-05)
						{
							val = gClass4.double_6;
						}
						double num13 = num4 / num5;
						double num14 = Math.Min(val, num12 / num13);
						if (num14 < num4 / num13)
						{
							num4 = num14 * num13;
						}
						if (num14 < num5)
						{
							num5 = num14;
						}
					}
					string text = ((@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimPoints) ? num10.ToString(Class439.smethod_0(-435409158)) : (num10.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435369017)));
					string text2 = Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435323456) + level + Class439.smethod_0(-435323482) + text + Class439.smethod_0(-435374090) + lstSessionCombination[index].leftSessionName + Class439.smethod_0(-435369519) + lstSessionCombination[index].rightSessionName + Class439.smethod_0(-435311324) + @class.gclass47_0.double_4.ToString(Class439.smethod_0(-435409133) + @class.gclass47_0.NumDigits) + Class439.smethod_0(-435412735) + @class.gclass47_0.double_5.ToString(Class439.smethod_0(-435409133) + @class.gclass47_0.NumDigits) + Class439.smethod_0(-435325550) + gClass4.double_4.ToString(Class439.smethod_0(-435409133) + gClass4.NumDigits) + Class439.smethod_0(-435412735) + gClass4.double_5.ToString(Class439.smethod_0(-435409133) + gClass4.NumDigits) + Class439.smethod_0(-435323496) + @class.hedgePair_0.lstCombinationStatistics[index].Offset.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323543) + @class.hedgePair_0.lstCombinationStatistics[index].CurrSpread1.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + @class.hedgePair_0.lstCombinationStatistics[index].CurrSpread2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323563) + num6.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num7.ToString(Class439.smethod_0(-435409158));
					if (@class.gclass47_0.UsecsBid != 0)
					{
						text2 += string.Format(Class439.smethod_0(-435323643), @class.gclass47_0.UsecsBid);
					}
					if (@class.gclass47_0.SsboeBid != 0)
					{
						text2 += string.Format(Class439.smethod_0(-435323666), @class.gclass47_0.SsboeBid);
					}
					if (@class.gclass47_0.UsecsAsk != 0)
					{
						text2 += string.Format(Class439.smethod_0(-435323664), @class.gclass47_0.UsecsAsk);
					}
					if (@class.gclass47_0.SsboeAsk != 0)
					{
						text2 += string.Format(Class439.smethod_0(-435323707), @class.gclass47_0.SsboeAsk);
					}
					if (gClass4.UsecsBid != 0)
					{
						text2 += string.Format(Class439.smethod_0(-435323729), gClass4.UsecsBid);
					}
					if (@class.gclass47_0.SsboeBid != 0)
					{
						text2 += string.Format(Class439.smethod_0(-435323728), gClass4.SsboeBid);
					}
					if (@class.gclass47_0.UsecsAsk != 0)
					{
						text2 += string.Format(Class439.smethod_0(-435323750), gClass4.UsecsAsk);
					}
					if (@class.gclass47_0.SsboeAsk != 0)
					{
						text2 += string.Format(Class439.smethod_0(-435323793), gClass4.SsboeAsk);
					}
					WriteLog(text2);
					return OpenNewDeal(@class.hedgePair_0, lstSessionCombination[index].leftSession, lstSessionCombination[index].rightSession, @class.gclass47_0, gClass4, num8, num9, num4, num5, num6, num7, @class.gclass47_0.double_5, @class.gclass47_0.double_4, gClass4.double_5, gClass4.double_4, @class.hedgePair_0.lstCombinationStatistics[index].CurrSpread1, @class.hedgePair_0.lstCombinationStatistics[index].CurrSpread2, @class.hedgePair_0.lstCombinationStatistics[index].Offset, num10, level, SendOrders: true);
				}
				return false;
			}
			return false;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public bool CheckDealForClose(GClass3 openedDeal)
	{
		Class639 @class = new Class639();
		@class.gclass3_0 = openedDeal;
		@class.multiHedgeStrategy_0 = this;
		@class.int_0 = lstSessionCombination.FindIndex(@class.method_0);
		if (@class.int_0 < 0)
		{
			return false;
		}
		lock (OpenedDealsObject)
		{
			if (@class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_1 != null)
			{
				if (@class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_0.Status != ordStatus.FILLED)
				{
					return false;
				}
				if (@class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_1.Status != ordStatus.FILLED)
				{
					return false;
				}
				if (@class.gclass3_0.fxorder_2 != null && @class.gclass3_0.fxorder_2.Status != ordStatus.FILLED)
				{
					return false;
				}
				if (@class.gclass3_0.fxorder_3 != null && @class.gclass3_0.fxorder_3.Status != ordStatus.FILLED)
				{
					return false;
				}
				HedgePair hedgePair_ = @class.gclass3_0.hedgePair_0;
				CombinationStatistics combinationStatistics = hedgePair_.lstCombinationStatistics[@class.int_0];
				if (ApplyTimeSessionForClose && !IsTradingPeriod(TimeToStartTrade, TimeToStopClose))
				{
					return false;
				}
				if (hedgePair_.RecalcOffsets && !combinationStatistics.offsetsRecalculated)
				{
					return false;
				}
				bool flag = false;
				GClass47 symbolByName = (@class.gclass3_0.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_0.smethod_0(hedgePair_.SymbolName1, lstSessionMappings));
				GClass47 symbolByName2 = (@class.gclass3_0.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_1.smethod_0(hedgePair_.SymbolName2, lstSessionMappings));
				if (symbolByName != null && symbolByName2 != null)
				{
					try
					{
						if (!@class.gclass3_0.hedgePair_0.Enabled && !@class.gclass3_0.hedgePair_0.CloseIfsymbolDisabled)
						{
							return false;
						}
						if ((@class.gclass3_0.fxsession_0.QuotesSession as GInterface0).Status != 0 || (@class.gclass3_0.fxsession_1.QuotesSession as GInterface0).Status != 0 || (@class.gclass3_0.fxsession_0.TradeSession as GInterface0).Status != 0 || (@class.gclass3_0.fxsession_1.TradeSession as GInterface0).Status != 0)
						{
							return false;
						}
						if (symbolByName.double_4 < 1E-10 || symbolByName.double_5 < 1E-10 || symbolByName2.double_4 < 1E-10 || !(symbolByName2.double_5 >= 1E-10))
						{
							return false;
						}
						if (hedgePair_.Blocked)
						{
							return false;
						}
						if (!hedgePair_.CloseMultiplyDeals)
						{
							for (int i = 0; i < OpenedDeals.Count; i++)
							{
								GClass3 gClass = OpenedDeals[i];
								if (gClass.hedgePair_0 == hedgePair_ && gClass.method_3())
								{
									return false;
								}
							}
							for (int j = 0; j < PendingDeals.Count; j++)
							{
								GClass3 gClass2 = PendingDeals[j];
								if (gClass2.hedgePair_0 == hedgePair_ && gClass2.method_3())
								{
									return false;
								}
							}
						}
						double double_ = symbolByName.double_4;
						double double_2 = symbolByName.double_5;
						double double_3 = symbolByName2.double_4;
						double double_4 = symbolByName2.double_5;
						if ((hedgePair_.errorCounter1 > 0 || hedgePair_.errorCounter2 > 0) && (DateTime.Now - hedgePair_.LastErrorTime).TotalSeconds < 20.0)
						{
							return false;
						}
						SessionMapping sessionMapping = lstSessionMappings.FirstOrDefault(@class.method_1);
						SessionMapping sessionMapping2 = lstSessionMappings.FirstOrDefault(@class.method_2);
						if (sessionMapping != null && sessionMapping.MaxSpread > 0.0 && combinationStatistics.CurrSpread1 >= sessionMapping.MaxSpread)
						{
							return false;
						}
						if (sessionMapping != null && sessionMapping.MinSpread > 0.0 && combinationStatistics.CurrSpread1 <= sessionMapping.MinSpread)
						{
							return false;
						}
						if (sessionMapping2 != null && sessionMapping2.MaxSpread > 0.0 && combinationStatistics.CurrSpread2 >= sessionMapping2.MaxSpread)
						{
							return false;
						}
						if (sessionMapping2 != null && sessionMapping2.MinSpread > 0.0 && combinationStatistics.CurrSpread2 <= sessionMapping2.MinSpread)
						{
							return false;
						}
						if (Math.Abs(hedgePair_.MaxDiffToClose) > 1E-10 && combinationStatistics.CurrDiff1 >= hedgePair_.MaxDiffToClose)
						{
							return false;
						}
						if (Math.Abs(hedgePair_.MaxDiffToClose) > 1E-10 && combinationStatistics.CurrDiff2 >= hedgePair_.MaxDiffToClose)
						{
							return false;
						}
						if (hedgePair_.MaxOffsetDeviationClose != 0.0 && hedgePair_.DiffToClose != 0.0 && Math.Abs(combinationStatistics.OffsetDeviation / hedgePair_.DiffToClose) * 100.0 > hedgePair_.MaxOffsetDeviationClose)
						{
							return false;
						}
						if (PendingCloseDeals.Contains(@class.gclass3_0))
						{
							return false;
						}
						if (@class.gclass3_0.fxsession_0.AllowedTradeInterval > 0 && (DateTime.Now - (@class.gclass3_0.fxsession_0.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)@class.gclass3_0.fxsession_0.AllowedTradeInterval)
						{
							return false;
						}
						if (@class.gclass3_0.fxsession_1.AllowedTradeInterval > 0 && (DateTime.Now - (@class.gclass3_0.fxsession_1.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)@class.gclass3_0.fxsession_1.AllowedTradeInterval)
						{
							return false;
						}
						if ((@class.gclass3_0.fxsession_0.TradeSession as GInterface0).ProcessingOrder || (@class.gclass3_0.fxsession_1.TradeSession as GInterface0).ProcessingOrder)
						{
							return false;
						}
						if (!enabled)
						{
							return false;
						}
						if (@class.gclass3_0.hedgePair_0.orderMngOptSide1.Enabled)
						{
							TrailVirtualDeal(@class.gclass3_0, 1);
						}
						if (@class.gclass3_0.hedgePair_0.orderMngOptSide2.Enabled)
						{
							TrailVirtualDeal(@class.gclass3_0, 2);
						}
						if (UseNewsFilter)
						{
							if (NewsAction == 0 && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.gclass3_0.fxsession_0.smethod_0(hedgePair_.SymbolName1, lstSessionMappings)) && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.gclass3_0.fxsession_1.smethod_0(hedgePair_.SymbolName2, lstSessionMappings)))
							{
								return false;
							}
							if (NewsAction == 1 && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.gclass3_0.fxsession_0.smethod_0(hedgePair_.SymbolName1, lstSessionMappings)) && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.gclass3_0.fxsession_1.smethod_0(hedgePair_.SymbolName2, lstSessionMappings)))
							{
								return false;
							}
						}
						if (@class.gclass3_0.fxorder_2 != null || @class.gclass3_0.fxorder_3 != null)
						{
							return false;
						}
						if (RandomClose)
						{
							return false;
						}
						double num = hedgePair_.DiffToClose;
						double num2 = hedgePair_.SlippageClose1;
						double num3 = hedgePair_.SlippageClose2;
						bool flag2 = false;
						if (hedgePair_.lstOpenCloseEntry.Count > 0)
						{
							foreach (TOpenCloseEntry item in hedgePair_.lstOpenCloseEntry)
							{
								TimeSpan timeSpan = new TimeSpan(0, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
								TimeSpan timeSpan2 = new TimeSpan(0, item.StartHour, 0, 0);
								TimeSpan timeSpan3 = new TimeSpan(0, item.EndHour, 0, 0);
								if (timeSpan3 < timeSpan2 && (timeSpan >= timeSpan2 || timeSpan <= timeSpan3))
								{
									num = item.CloseDiff;
									flag2 = true;
								}
								if (timeSpan3 >= timeSpan2 && timeSpan >= timeSpan2 && timeSpan < timeSpan3)
								{
									num = item.CloseDiff;
									flag2 = true;
								}
							}
						}
						if (!flag2 && @class.gclass3_0.int_0 > 0)
						{
							int num4 = hedgePair_.lstOCLayers.Count - 1;
							while (num4 >= 0)
							{
								if (@class.gclass3_0.int_0 != hedgePair_.lstOCLayers[num4].NumLayer)
								{
									num4--;
									continue;
								}
								num = hedgePair_.lstOCLayers[num4].CloseDiff;
								num2 = hedgePair_.lstOCLayers[num4].Slippage1;
								num3 = hedgePair_.lstOCLayers[num4].Slippage2;
								break;
							}
						}
						double num5 = num;
						if (TradePause > 0 && !hedgePair_.CloseMultiplyDeals)
						{
							for (int k = 0; k < PairsList.Count; k++)
							{
								HedgePair hedgePair = PairsList[k];
								if ((hedgePair_.SymbolName1 == hedgePair.SymbolName1 || hedgePair_.SymbolName1 == hedgePair.SymbolName2 || hedgePair_.SymbolName2 == hedgePair.SymbolName2 || hedgePair_.SymbolName2 == hedgePair.SymbolName1) && !((DateTime.Now - hedgePair.LastTradeTime).TotalSeconds >= (double)TradePause))
								{
									return false;
								}
							}
						}
						if (OrderLifeTime > 0)
						{
							if (@class.gclass3_0.fxorder_0 != null && (DateTime.Now - @class.gclass3_0.fxorder_0.CreationDate).TotalSeconds < (double)OrderLifeTime)
							{
								return false;
							}
							if (@class.gclass3_0.fxorder_1 != null && (DateTime.Now - @class.gclass3_0.fxorder_1.CreationDate).TotalSeconds < (double)OrderLifeTime)
							{
								return false;
							}
						}
						double num6 = 0.0;
						double num7 = 0.0;
						double pointValue = hedgePair_.PointValue;
						if (@class.gclass3_0.fxorder_0 != null)
						{
							num6 = ((@class.gclass3_0.fxorder_0.Side != ordSide.SELL) ? ((double_ - @class.gclass3_0.fxorder_0.FillPrice) / pointValue) : ((@class.gclass3_0.fxorder_0.FillPrice - double_2) / pointValue));
						}
						if (@class.gclass3_0.fxorder_1 != null)
						{
							num7 = ((@class.gclass3_0.fxorder_1.Side != ordSide.SELL) ? ((double_3 - @class.gclass3_0.fxorder_1.FillPrice) / pointValue) : ((@class.gclass3_0.fxorder_1.FillPrice - double_4) / pointValue));
						}
						if (hedgePair_.MinProfit > 0.0 && (Math.Abs(num6) < hedgePair_.MinProfit || Math.Abs(num7) < hedgePair_.MinProfit))
						{
							return false;
						}
						int num8 = 0;
						if (hedgePair_.MaxProfit > 0.0 && num6 > hedgePair_.MaxProfit)
						{
							num8 = 1;
						}
						if (hedgePair_.MaxProfit > 0.0 && num7 > hedgePair_.MaxProfit)
						{
							num8 = 2;
						}
						double num9 = 0.0;
						bool flag3 = false;
						if (hedgePair_.DynamicClose)
						{
							@class.gclass3_0.method_7(this);
							if (@class.gclass3_0.double_17 >= hedgePair_.Target)
							{
								flag3 = true;
							}
							if (hedgePair_.DynamicSlippageClose1)
							{
								num2 = @class.gclass3_0.double_17 - hedgePair_.Target;
							}
							if (hedgePair_.DynamicSlippageClose2)
							{
								num3 = @class.gclass3_0.double_17 - hedgePair_.Target;
							}
							if (num2 < hedgePair_.SlippageClose1)
							{
								num2 = hedgePair_.SlippageClose1;
							}
							if (num3 < hedgePair_.SlippageClose2)
							{
								num3 = hedgePair_.SlippageClose2;
							}
						}
						else
						{
							bool flag4 = (hedgePair_.ReverseTradingClose ? (combinationStatistics.CurrDiff1 >= num5) : (combinationStatistics.CurrDiff2 >= num5));
							bool flag5 = (hedgePair_.ReverseTradingClose ? (combinationStatistics.CurrDiff2 >= num5) : (combinationStatistics.CurrDiff1 >= num5));
							double num10 = (hedgePair_.ReverseTradingClose ? combinationStatistics.CurrDiff1 : combinationStatistics.CurrDiff2);
							double num11 = (hedgePair_.ReverseTradingClose ? combinationStatistics.CurrDiff2 : combinationStatistics.CurrDiff1);
							if (@class.gclass3_0.fxorder_0 != null && @class.gclass3_0.fxorder_0.Side == ordSide.SELL && (num8 > 0 || flag4))
							{
								num9 = num10;
								flag3 = true;
							}
							if (@class.gclass3_0.fxorder_1 != null && @class.gclass3_0.fxorder_1.Side == ordSide.SELL && (num8 > 0 || flag5))
							{
								num9 = num11;
								flag3 = true;
							}
							if (hedgePair_.DynamicSlippageClose1)
							{
								num2 = num9 - hedgePair_.DiffToClose;
							}
							if (hedgePair_.DynamicSlippageClose2)
							{
								num3 = num9 - hedgePair_.DiffToClose;
							}
							if (num2 < hedgePair_.SlippageClose1)
							{
								num2 = hedgePair_.SlippageClose1;
							}
							if (num3 < hedgePair_.SlippageClose2)
							{
								num3 = hedgePair_.SlippageClose2;
							}
						}
						if (flag3)
						{
							if (hedgePair_.CheckQuantity1 && @class.gclass3_0.fxorder_0 != null && ((@class.gclass3_0.fxorder_0.Side == ordSide.SELL && symbolByName.double_7 > 1E-05 && symbolByName.double_7 < @class.gclass3_0.fxorder_0.Volume) || (@class.gclass3_0.fxorder_0.Side == ordSide.BUY && symbolByName.double_6 > 1E-05 && symbolByName.double_6 < @class.gclass3_0.fxorder_0.Volume)))
							{
								WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435323055) + @class.gclass3_0.string_12 + Class439.smethod_0(-435323073));
								return false;
							}
							if (hedgePair_.CheckQuantity2 && @class.gclass3_0.fxorder_1 != null && ((@class.gclass3_0.fxorder_1.Side == ordSide.SELL && symbolByName2.double_7 > 1E-05 && symbolByName2.double_7 < @class.gclass3_0.fxorder_1.Volume) || (@class.gclass3_0.fxorder_1.Side == ordSide.BUY && symbolByName2.double_6 > 1E-05 && symbolByName2.double_6 < @class.gclass3_0.fxorder_1.Volume)))
							{
								WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435323055) + @class.gclass3_0.string_12 + Class439.smethod_0(-435323073));
								return false;
							}
							if ((MaxDelay1 > 0 && (DateTime.Now - symbolByName.dateTime_0).TotalMilliseconds > (double)MaxDelay1) || (MaxDelay1 > 0 && (DateTime.Now - symbolByName.dateTime_1).TotalMilliseconds > (double)MaxDelay1))
							{
								WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435323055) + @class.gclass3_0.string_12 + Class439.smethod_0(-435323153) + symbolByName.dateTime_0.ToString(Class439.smethod_0(-435405472)) + Class439.smethod_0(-435324329) + symbolByName.dateTime_1.ToString(Class439.smethod_0(-435405472)));
								return false;
							}
							if ((MaxDelay2 > 0 && (DateTime.Now - symbolByName2.dateTime_0).TotalMilliseconds > (double)MaxDelay2) || (MaxDelay2 > 0 && (DateTime.Now - symbolByName2.dateTime_1).TotalMilliseconds > (double)MaxDelay2))
							{
								WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435323055) + @class.gclass3_0.string_12 + Class439.smethod_0(-435323153) + symbolByName2.dateTime_0.ToString(Class439.smethod_0(-435405472)) + Class439.smethod_0(-435324329) + symbolByName2.dateTime_1.ToString(Class439.smethod_0(-435405472)));
								return false;
							}
							if (@class.gclass3_0.hedgePair_0.EmulatorMode)
							{
								WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435326131));
								@class.gclass3_0.method_14(this, emulateSlippage);
								OpenedDeals.Remove(@class.gclass3_0);
								OpenedDeals.Updated = true;
								ClosedDeals.Add(@class.gclass3_0);
								AddDealToSummary(@class.gclass3_0);
							}
							else
							{
								@class.gclass3_0.method_18(this, num2, num3, bool_4: false, 0.0, 0.0);
							}
							flag = true;
						}
						if (flag)
						{
							string text = ((hedgePair_.diffInputMethod == DiffInputMethod.dimPoints) ? num9.ToString(Class439.smethod_0(-435409158)) : (num9.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435369017)));
							string text2 = Class439.smethod_0(-435323222) + @class.gclass3_0.string_12 + Class439.smethod_0(-435323228) + hedgePair_.SymbolName1 + Class439.smethod_0(-435323203) + text + Class439.smethod_0(-435323240) + num.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435323247);
							if (hedgePair_.DynamicClose)
							{
								text2 = Class439.smethod_0(-435323289) + hedgePair_.Target.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435323320) + @class.gclass3_0.double_17.ToString(Class439.smethod_0(-435391441));
							}
							if (num8 == 1)
							{
								text2 = Class439.smethod_0(-435323297) + num6 + Class439.smethod_0(-435323359);
							}
							if (num8 == 2)
							{
								text2 = Class439.smethod_0(-435323297) + num7 + Class439.smethod_0(-435323359);
							}
							string text3 = Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435364357) + text2 + Class439.smethod_0(-435323338) + symbolByName.double_4.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435412735) + symbolByName.double_5.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435325550) + symbolByName2.double_4.ToString(Class439.smethod_0(-435409133) + symbolByName2.NumDigits) + Class439.smethod_0(-435412735) + symbolByName2.double_5.ToString(Class439.smethod_0(-435409133) + symbolByName2.NumDigits) + Class439.smethod_0(-435323496) + combinationStatistics.Offset.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323543) + combinationStatistics.CurrSpread1.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + combinationStatistics.CurrSpread2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323387) + num2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num3.ToString(Class439.smethod_0(-435409158));
							if (symbolByName.UsecsBid != 0)
							{
								text3 += string.Format(Class439.smethod_0(-435323643), symbolByName.UsecsBid);
							}
							if (symbolByName.SsboeBid != 0)
							{
								text3 += string.Format(Class439.smethod_0(-435323666), symbolByName.SsboeBid);
							}
							if (symbolByName.UsecsAsk != 0)
							{
								text3 += string.Format(Class439.smethod_0(-435323664), symbolByName.UsecsAsk);
							}
							if (symbolByName.SsboeAsk != 0)
							{
								text3 += string.Format(Class439.smethod_0(-435323707), symbolByName.SsboeAsk);
							}
							if (symbolByName2.UsecsBid != 0)
							{
								text3 += string.Format(Class439.smethod_0(-435323729), symbolByName2.UsecsBid);
							}
							if (symbolByName.SsboeBid != 0)
							{
								text3 += string.Format(Class439.smethod_0(-435323728), symbolByName2.SsboeBid);
							}
							if (symbolByName.UsecsAsk != 0)
							{
								text3 += string.Format(Class439.smethod_0(-435323750), symbolByName2.UsecsAsk);
							}
							if (symbolByName.SsboeAsk != 0)
							{
								text3 += string.Format(Class439.smethod_0(-435323793), symbolByName2.SsboeAsk);
							}
							WriteLog(text3);
						}
					}
					catch (Exception)
					{
					}
					return flag;
				}
				return false;
			}
			return false;
		}
	}

	public void TrailVirtualDeal(GClass3 openedDeal, int side)
	{
		Class646 @class = new Class646();
		@class.gclass3_0 = openedDeal;
		if (@class.gclass3_0.hedgePair_0.Blocked || @class.gclass3_0.bool_2 || @class.gclass3_0.bool_3)
		{
			return;
		}
		GClass47 symbolByName = (@class.gclass3_0.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_0.smethod_0(@class.gclass3_0.hedgePair_0.SymbolName1, lstSessionMappings));
		GClass47 symbolByName2 = (@class.gclass3_0.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(@class.gclass3_0.fxsession_1.smethod_0(@class.gclass3_0.hedgePair_0.SymbolName2, lstSessionMappings));
		if (symbolByName == null || symbolByName2 == null)
		{
			return;
		}
		FXOrder fXOrder = @class.gclass3_0.fxorder_0;
		GClass47 gClass = symbolByName;
		if (side == 2)
		{
			fXOrder = @class.gclass3_0.fxorder_1;
			gClass = symbolByName2;
		}
		if (fXOrder == null || gClass == null)
		{
			return;
		}
		double num;
		double num2;
		if (fXOrder.Side == ordSide.SELL)
		{
			num = gClass.double_5;
			num2 = (fXOrder.FillPrice - num) / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits);
		}
		else
		{
			num = gClass.double_4;
			num2 = (num - fXOrder.FillPrice) / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits);
		}
		if (num > 2.0 * fXOrder.FillPrice)
		{
			return;
		}
		double num3 = Math.Pow(10.0, -(@class.gclass3_0.hedgePair_0.Digits + 1));
		if (Math.Abs(num) < num3)
		{
			return;
		}
		OrderManagmentOptions orderManagmentOptions = ((side == 1) ? @class.gclass3_0.hedgePair_0.orderMngOptSide1 : @class.gclass3_0.hedgePair_0.orderMngOptSide2);
		bool flag = fXOrder.StopPrice > num3 && ((fXOrder.Side == ordSide.BUY && !(fXOrder.StopPrice < num)) || (fXOrder.Side == ordSide.SELL && fXOrder.StopPrice <= num));
		bool flag2 = fXOrder.LimitPrice > num3 && ((fXOrder.Side == ordSide.BUY && !(fXOrder.LimitPrice > num)) || (fXOrder.Side == ordSide.SELL && fXOrder.LimitPrice >= num));
		int num4 = ((side == 1) ? ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide1.OrderLifetime) : ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide2.OrderLifetime));
		int num5 = ((side == 1) ? @class.gclass3_0.hedgePair_0.orderMngOptSide1.DelayForOpenFast : @class.gclass3_0.hedgePair_0.orderMngOptSide2.DelayForOpenFast);
		double totalSeconds = (DateTime.Now - fXOrder.CreationDate).TotalSeconds;
		bool flag3 = num4 > 0 && totalSeconds > (double)num4;
		bool flag4 = num5 > 0 && (DateTime.Now - fXOrder.CreationDate).TotalMilliseconds > (double)num5;
		bool flag5 = ((side == 1) ? @class.gclass3_0.hedgePair_0.orderMngOptSide1.HybridHedgeEnabled : @class.gclass3_0.hedgePair_0.orderMngOptSide2.HybridHedgeEnabled);
		string text = ((side == 1) ? @class.gclass3_0.hedgePair_0.orderMngOptSide1.Priority : @class.gclass3_0.hedgePair_0.orderMngOptSide2.Priority);
		if (flag || flag2 || flag3 || flag4)
		{
			if ((!flag5 && flag2 && text == Class439.smethod_0(-435330564) && totalSeconds < (double)OrderLifeTime) || (flag5 && flag2 && text == Class439.smethod_0(-435330564) && totalSeconds < (double)OrderLifeTime && totalSeconds > (double)orderManagmentOptions.HybridTime))
			{
				return;
			}
			string text2 = string.Empty;
			if (flag)
			{
				text2 = Class439.smethod_0(-435330609) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330977) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330653) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits) + Class439.smethod_0(-435330634) + num.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits) + Class439.smethod_0(-435406992);
			}
			if (flag2)
			{
				text2 = Class439.smethod_0(-435330609) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330977) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330657) + fXOrder.LimitPrice.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits) + Class439.smethod_0(-435330634) + num.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits) + Class439.smethod_0(-435406992);
			}
			if (flag3)
			{
				text2 = Class439.smethod_0(-435330609) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330977) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330720);
			}
			if (flag4)
			{
				text2 = Class439.smethod_0(-435330609) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330977) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330720);
			}
			if (@class.gclass3_0.hedgePair_0.EmulatorMode)
			{
				WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435326131));
				@class.gclass3_0.method_14(this, emulateSlippage);
				OpenedDeals.Remove(@class.gclass3_0);
				OpenedDeals.Updated = true;
				ClosedDeals.Add(@class.gclass3_0);
				AddDealToSummary(@class.gclass3_0);
			}
			else if (orderManagmentOptions.PartialCloseEnabled && orderManagmentOptions.partialCloseLevels.Count > 0 && flag2)
			{
				double num6 = @class.gclass3_0.fxorder_0.Volume;
				double num7 = @class.gclass3_0.fxorder_1.Volume;
				if (side == 1)
				{
					num6 = FXOrder.NormalizeLots(@class.gclass3_0.fxorder_0.Volume, orderManagmentOptions.LotStep, orderManagmentOptions.MinLot);
				}
				if (side == 2)
				{
					num7 = FXOrder.NormalizeLots(@class.gclass3_0.fxorder_1.Volume, orderManagmentOptions.LotStep2, orderManagmentOptions.MinLot2);
				}
				PartialCloseLevel partialCloseLevel = orderManagmentOptions.partialCloseLevels.FirstOrDefault(@class.method_0);
				double num8 = @class.gclass3_0.double_24 - @class.gclass3_0.double_26;
				double num9 = @class.gclass3_0.double_25 - @class.gclass3_0.double_27;
				if (partialCloseLevel != null)
				{
					num6 = FXOrder.NormalizeLots(@class.gclass3_0.double_24 * (double)partialCloseLevel.percent / 100.0, orderManagmentOptions.LotStep, orderManagmentOptions.MinLot);
					num7 = FXOrder.NormalizeLots(@class.gclass3_0.double_25 * (double)partialCloseLevel.percent / 100.0, orderManagmentOptions.LotStep2, orderManagmentOptions.MinLot2);
					if (partialCloseLevel.level == orderManagmentOptions.partialCloseLevels.Count)
					{
						num6 = num8;
						num7 = num9;
					}
				}
				if (orderManagmentOptions.HybridHedgeEnabled && totalSeconds < (double)orderManagmentOptions.HybridTime)
				{
					if (side == 1)
					{
						@class.gclass3_0.double_0 -= num6;
						@class.gclass3_0.double_1 -= num7;
						@class.gclass3_0.double_26 += num6;
						@class.gclass3_0.double_27 += num7;
						@class.gclass3_0.int_5++;
						if (@class.gclass3_0.fxorder_0 != null)
						{
							@class.gclass3_0.fxorder_0.Volume -= num6;
						}
						GClass3 gClass2 = new GClass3(@class.gclass3_0);
						gClass2.string_12 = gClass2.string_12 + Class439.smethod_0(-435413699) + partialCloseLevel.level;
						gClass2.fxorder_1 = null;
						gClass2.double_3 = 0.0;
						gClass2.string_4 = string.Empty;
						gClass2.dateTime_1 = DateTime.Now;
						gClass2.double_5 = 0.0;
						gClass2.bool_3 = true;
						gClass2.double_0 = num6;
						gClass2.double_1 = num7;
						gClass2.fxorder_0.Volume = num6;
						PendingDeals.Add(gClass2);
						PendingDeals.Updated = true;
						WriteLog(Class439.smethod_0(-435373624) + gClass2.hedgePair_0.PairLabel + Class439.smethod_0(-435330082) + gClass2.string_12 + Class439.smethod_0(-435325121) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330139));
						if (@class.gclass3_0.double_0 <= 0.0 || @class.gclass3_0.double_1 <= 0.0)
						{
							OpenedDeals.Remove(@class.gclass3_0);
							OpenedDeals.Updated = true;
						}
						OpenSecondLeg(2, gClass2, openWithMarket: true);
					}
					else
					{
						@class.gclass3_0.double_0 -= num6;
						@class.gclass3_0.double_1 -= num7;
						@class.gclass3_0.double_26 += num6;
						@class.gclass3_0.double_27 += num7;
						@class.gclass3_0.int_5++;
						if (@class.gclass3_0.fxorder_1 != null)
						{
							@class.gclass3_0.fxorder_1.Volume -= num7;
						}
						GClass3 gClass3 = new GClass3(@class.gclass3_0);
						gClass3.string_12 = gClass3.string_12 + Class439.smethod_0(-435413699) + partialCloseLevel.level;
						gClass3.fxorder_0 = null;
						gClass3.double_2 = 0.0;
						gClass3.string_3 = string.Empty;
						gClass3.dateTime_0 = DateTime.Now;
						gClass3.double_4 = 0.0;
						gClass3.bool_2 = true;
						gClass3.double_0 = num6;
						gClass3.double_1 = num7;
						gClass3.fxorder_1.Volume = num7;
						PendingDeals.Add(gClass3);
						PendingDeals.Updated = true;
						WriteLog(Class439.smethod_0(-435373624) + gClass3.hedgePair_0.PairLabel + Class439.smethod_0(-435330082) + gClass3.string_12 + Class439.smethod_0(-435325121) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330139));
						if (@class.gclass3_0.double_0 <= 0.0 || @class.gclass3_0.double_1 <= 0.0)
						{
							OpenedDeals.Remove(@class.gclass3_0);
							OpenedDeals.Updated = true;
						}
						OpenSecondLeg(1, gClass3, openWithMarket: true);
					}
				}
				else
				{
					@class.gclass3_0.method_18(this, @class.gclass3_0.hedgePair_0.SlippageClose1, @class.gclass3_0.hedgePair_0.SlippageClose2, bool_4: false, num6, num7);
				}
			}
			else if (orderManagmentOptions.HybridHedgeEnabled && flag2 && totalSeconds < (double)orderManagmentOptions.HybridTime)
			{
				if (side == 1)
				{
					@class.gclass3_0.fxorder_1 = null;
					@class.gclass3_0.double_3 = 0.0;
					@class.gclass3_0.string_4 = string.Empty;
					@class.gclass3_0.dateTime_1 = DateTime.Now;
					@class.gclass3_0.double_5 = 0.0;
					@class.gclass3_0.bool_3 = true;
					OpenSecondLeg(2, @class.gclass3_0, openWithMarket: true);
				}
				else
				{
					@class.gclass3_0.fxorder_0 = null;
					@class.gclass3_0.double_2 = 0.0;
					@class.gclass3_0.string_3 = string.Empty;
					@class.gclass3_0.dateTime_0 = DateTime.Now;
					@class.gclass3_0.double_4 = 0.0;
					@class.gclass3_0.bool_2 = true;
					OpenSecondLeg(1, @class.gclass3_0, openWithMarket: true);
				}
			}
			else
			{
				@class.gclass3_0.method_15(this);
			}
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + text2);
			return;
		}
		int num10 = ((side == 1) ? ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide1.MinProfit) : ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide2.MinProfit));
		int num11 = ((side == 1) ? ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide1.TP) : ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide2.TP));
		int num12 = ((side == 1) ? ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide1.TrailingStep) : ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide2.TrailingStep));
		int num13 = ((side == 1) ? ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide1.SL) : ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide2.SL));
		bool flag6 = ((side == 1) ? @class.gclass3_0.hedgePair_0.orderMngOptSide1.MovetoBreakEven : @class.gclass3_0.hedgePair_0.orderMngOptSide2.MovetoBreakEven);
		int num14 = ((side == 1) ? ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide1.BreakevenLevel) : ((int)@class.gclass3_0.hedgePair_0.orderMngOptSide2.BreakevenLevel));
		double num15 = ((side == 1) ? (@class.gclass3_0.hedgePair_0.TradeComission1 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits)) : (@class.gclass3_0.hedgePair_0.TradeComission2 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits)));
		if (orderManagmentOptions.PartialCloseEnabled && orderManagmentOptions.partialCloseLevels.Count > 0)
		{
			PartialCloseLevel partialCloseLevel2 = orderManagmentOptions.partialCloseLevels.FirstOrDefault(@class.method_1);
			if (partialCloseLevel2 != null)
			{
				if (partialCloseLevel2.MinProfit != 0.0)
				{
					num10 = (int)partialCloseLevel2.MinProfit;
				}
				if (partialCloseLevel2.TrailingStep != 0.0)
				{
					num12 = (int)partialCloseLevel2.TrailingStep;
				}
				num11 = (int)partialCloseLevel2.TP;
				if (partialCloseLevel2.SL != 0.0)
				{
					num13 = (int)partialCloseLevel2.SL;
				}
			}
		}
		double num16 = 0.0;
		double num17 = 0.0;
		if (side == 1 && @class.gclass3_0.hedgePair_0.orderMngOptSide1.trailingUnits == Class439.smethod_0(-435370554))
		{
			double num18 = fXOrder.FillPrice * @class.gclass3_0.hedgePair_0.orderMngOptSide1.SL / 100.0;
			double num19 = fXOrder.FillPrice * @class.gclass3_0.hedgePair_0.orderMngOptSide1.TP / 100.0;
			double num20 = fXOrder.FillPrice * @class.gclass3_0.hedgePair_0.orderMngOptSide1.MinProfit / 100.0;
			double num21 = num * @class.gclass3_0.hedgePair_0.orderMngOptSide1.TrailingStep / 100.0;
			double num22 = fXOrder.FillPrice * @class.gclass3_0.hedgePair_0.orderMngOptSide1.BreakevenLevel / 100.0;
			num13 = (int)(num18 / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits));
			num11 = (int)(num19 / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits));
			num10 = (int)(num20 / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits));
			num12 = (int)(num21 / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits));
			num14 = (int)(num22 / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits));
		}
		if (side == 2 && @class.gclass3_0.hedgePair_0.orderMngOptSide2.trailingUnits == Class439.smethod_0(-435370554))
		{
			double num23 = fXOrder.FillPrice * @class.gclass3_0.hedgePair_0.orderMngOptSide2.SL / 100.0;
			double num24 = fXOrder.FillPrice * @class.gclass3_0.hedgePair_0.orderMngOptSide2.TP / 100.0;
			double num25 = fXOrder.FillPrice * @class.gclass3_0.hedgePair_0.orderMngOptSide2.MinProfit / 100.0;
			double num26 = num * @class.gclass3_0.hedgePair_0.orderMngOptSide2.TrailingStep / 100.0;
			double num27 = fXOrder.FillPrice * @class.gclass3_0.hedgePair_0.orderMngOptSide2.BreakevenLevel / 100.0;
			num13 = (int)(num23 / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits));
			num11 = (int)(num24 / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits));
			num10 = (int)(num25 / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits));
			num12 = (int)(num26 / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits));
			num14 = (int)(num27 / Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits));
		}
		if (num13 > 0 && fXOrder.StopPrice < num3)
		{
			double num28 = fXOrder.FillPrice;
			if (@class.gclass3_0.int_5 > 1)
			{
				num28 = num;
			}
			num16 = (fXOrder.StopPrice = ((fXOrder.Side != 0) ? (num28 + (double)num13 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits)) : (num28 - (double)num13 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits))));
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330752) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330784) + num16.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits) + Class439.smethod_0(-435330807) + num.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits));
		}
		if (num11 > 0 && fXOrder.LimitPrice < num3)
		{
			num17 = (fXOrder.LimitPrice = ((fXOrder.Side != 0) ? (fXOrder.FillPrice - (double)num11 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits)) : (fXOrder.FillPrice + (double)num11 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits))));
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330800) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330784) + num17.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits) + Class439.smethod_0(-435330807) + num.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits));
		}
		if (flag6 && num2 >= (double)num10 && fXOrder.StopPrice > num3 && fXOrder.Side == ordSide.BUY && fXOrder.StopPrice != fXOrder.FillPrice + num15 + (double)num14 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits))
		{
			fXOrder.StopPrice = fXOrder.FillPrice + num15 + (double)num14 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits);
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330832) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits) + Class439.smethod_0(-435330899) + num.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits));
		}
		if (flag6 && num2 >= (double)num10 && fXOrder.StopPrice > num3 && fXOrder.Side == ordSide.SELL && fXOrder.StopPrice != fXOrder.FillPrice - num15 - (double)num14 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits))
		{
			fXOrder.StopPrice = fXOrder.FillPrice - num15 - (double)num14 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits);
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330944) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits) + Class439.smethod_0(-435330899) + num.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits));
		}
		if (!flag6 && num2 >= (double)num10 && fXOrder.StopPrice > num3 && num12 > 0 && fXOrder.Side == ordSide.BUY && num > fXOrder.StopPrice + (double)num12 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits))
		{
			fXOrder.StopPrice = num - (double)num12 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits);
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330832) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits) + Class439.smethod_0(-435330951) + num.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits));
		}
		if (!flag6 && num2 >= (double)num10 && fXOrder.StopPrice > num3 && num12 > 0 && fXOrder.Side == ordSide.SELL && num < fXOrder.StopPrice - (double)num12 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits))
		{
			fXOrder.StopPrice = num + (double)num12 * Math.Pow(10.0, -@class.gclass3_0.hedgePair_0.Digits);
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass3_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass3_0.string_12 + Class439.smethod_0(-435330944) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits) + Class439.smethod_0(-435330951) + num.ToString(Class439.smethod_0(-435409133) + @class.gclass3_0.hedgePair_0.Digits));
		}
	}

	public GClass3 SearchForSourcedeal(FXSession session, FXOrder Order)
	{
		Class644 @class = new Class644();
		@class.fxsession_0 = session;
		if (!lstSessionCombination.Exists(@class.method_0) && !lstSessionCombination.Exists(@class.method_1))
		{
			return null;
		}
		DealRecordsList dealRecordsList = new DealRecordsList();
		try
		{
			lock (PendingDeals)
			{
				dealRecordsList.AddRange(PendingDeals.ToList());
			}
		}
		catch (Exception)
		{
		}
		try
		{
			lock (OpenedDealsObject)
			{
				dealRecordsList.AddRange(OpenedDeals.ToList());
			}
		}
		catch (Exception)
		{
		}
		int num = 0;
		GClass3 gClass;
		while (true)
		{
			if (num < dealRecordsList.Count)
			{
				gClass = dealRecordsList[num];
				if (gClass != null)
				{
					if (gClass.fxorder_0 != null && @class.fxsession_0 == gClass.fxsession_0 && gClass.fxorder_0.ClientOrderId == Order.ClientOrderId)
					{
						return gClass;
					}
					if (gClass.fxorder_1 != null && @class.fxsession_0 == gClass.fxsession_1 && gClass.fxorder_1.ClientOrderId == Order.ClientOrderId)
					{
						return gClass;
					}
					if (@class.fxsession_0 == gClass.fxsession_0 && gClass.fxorder_2 != null && gClass.fxorder_2.ClientOrderId == Order.ClientOrderId)
					{
						return gClass;
					}
					if (@class.fxsession_0 == gClass.fxsession_1 && gClass.fxorder_3 != null && gClass.fxorder_3.ClientOrderId == Order.ClientOrderId)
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

	public void OpenSecondLeg(int leg_num, GClass3 sourceDeal, bool openWithMarket, double lots = 0.0)
	{
		if (leg_num == 1)
		{
			if (sourceDeal.hedgePair_0.VirtualMode1 && !sourceDeal.bool_2)
			{
				return;
			}
			FXOrder fXOrder = new FXOrder();
			fXOrder.Symbol = sourceDeal.fxsession_0.smethod_0(sourceDeal.hedgePair_0.SymbolName1, lstSessionMappings);
			if (lots == 0.0)
			{
				fXOrder.Volume = sourceDeal.double_0;
			}
			else
			{
				fXOrder.Volume = lots;
			}
			GClass47 symbolByName = (sourceDeal.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(sourceDeal.fxsession_0.smethod_0(sourceDeal.hedgePair_0.SymbolName1, lstSessionMappings));
			if (symbolByName == null)
			{
				return;
			}
			if (sourceDeal.string_5 == Class439.smethod_0(-435416935))
			{
				fXOrder.Side = ordSide.BUY;
				fXOrder.RequestedPrice = symbolByName.double_5;
				fXOrder.LimitPrice = symbolByName.double_5 + sourceDeal.hedgePair_0.SlippageOpen1 * sourceDeal.hedgePair_0.PointValue;
			}
			else
			{
				fXOrder.Side = ordSide.SELL;
				fXOrder.RequestedPrice = symbolByName.double_4;
				fXOrder.LimitPrice = symbolByName.double_4 - sourceDeal.hedgePair_0.SlippageOpen1 * sourceDeal.hedgePair_0.PointValue;
			}
			if (OpenWithLimitOrders1 && !openWithMarket && sourceDeal.fxsession_0.smethod_1())
			{
				fXOrder.Type = ordType.LIMIT;
				if (fXOrder.Side == ordSide.BUY)
				{
					fXOrder.LimitPrice = fXOrder.RequestedPrice + sourceDeal.hedgePair_0.SlippageOpen1 * sourceDeal.hedgePair_0.PointValue;
				}
				else
				{
					fXOrder.LimitPrice = fXOrder.RequestedPrice - sourceDeal.hedgePair_0.SlippageOpen1 * sourceDeal.hedgePair_0.PointValue;
				}
				if (LimitOrdersTypeOpen1 == Class439.smethod_0(-435410784))
				{
					fXOrder.TimeInForce = ordTimeInForce.FOK;
				}
			}
			else
			{
				fXOrder.Type = ordType.MARKET;
			}
			fXOrder.Slippage = sourceDeal.hedgePair_0.SlippageOpen1;
			fXOrder.Comment = sourceDeal.hedgePair_0.Comment1;
			fXOrder.Magic = sourceDeal.hedgePair_0.MagicNumber1;
			sourceDeal.fxorder_0 = fXOrder;
			fXOrder.CreationDate = DateTime.Now;
			fXOrder.Margin = sourceDeal.hedgePair_0.LeverageOpen1;
			if (symbolByName.string_7 != string.Empty)
			{
				fXOrder.Comment = symbolByName.string_7;
			}
			if (!(sourceDeal.fxsession_0.TradeSession as GInterface0).SendOrder(fXOrder))
			{
				sourceDeal.fxorder_0 = null;
			}
		}
		if (leg_num != 2 || (sourceDeal.hedgePair_0.VirtualMode2 && !sourceDeal.bool_3))
		{
			return;
		}
		FXOrder fXOrder2 = new FXOrder();
		fXOrder2.Symbol = sourceDeal.fxsession_1.smethod_0(sourceDeal.hedgePair_0.SymbolName2, lstSessionMappings);
		if (lots == 0.0)
		{
			fXOrder2.Volume = sourceDeal.double_1;
		}
		else
		{
			fXOrder2.Volume = lots;
		}
		GClass47 symbolByName2 = (sourceDeal.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(sourceDeal.fxsession_1.smethod_0(sourceDeal.hedgePair_0.SymbolName2, lstSessionMappings));
		if (symbolByName2 == null)
		{
			return;
		}
		if (sourceDeal.string_6 == Class439.smethod_0(-435416935))
		{
			fXOrder2.Side = ordSide.BUY;
			fXOrder2.RequestedPrice = symbolByName2.double_5;
			fXOrder2.LimitPrice = symbolByName2.double_5 + sourceDeal.hedgePair_0.SlippageOpen2 * sourceDeal.hedgePair_0.PointValue;
		}
		else
		{
			fXOrder2.Side = ordSide.SELL;
			fXOrder2.RequestedPrice = symbolByName2.double_4;
			fXOrder2.LimitPrice = symbolByName2.double_4 + sourceDeal.hedgePair_0.SlippageOpen2 * sourceDeal.hedgePair_0.PointValue;
		}
		if (OpenWithLimitOrders2 && !openWithMarket && sourceDeal.fxsession_1.smethod_1())
		{
			fXOrder2.Type = ordType.LIMIT;
			if (fXOrder2.Side == ordSide.BUY)
			{
				fXOrder2.LimitPrice = fXOrder2.RequestedPrice + sourceDeal.hedgePair_0.SlippageOpen2 * sourceDeal.hedgePair_0.PointValue;
			}
			else
			{
				fXOrder2.LimitPrice = fXOrder2.RequestedPrice - sourceDeal.hedgePair_0.SlippageOpen2 * sourceDeal.hedgePair_0.PointValue;
			}
			if (LimitOrdersTypeOpen2 == Class439.smethod_0(-435410784))
			{
				fXOrder2.TimeInForce = ordTimeInForce.FOK;
			}
		}
		else
		{
			fXOrder2.Type = ordType.MARKET;
		}
		fXOrder2.Slippage = sourceDeal.hedgePair_0.SlippageOpen2;
		fXOrder2.Comment = sourceDeal.hedgePair_0.Comment2;
		fXOrder2.Magic = sourceDeal.hedgePair_0.MagicNumber2;
		sourceDeal.fxorder_1 = fXOrder2;
		fXOrder2.CreationDate = DateTime.Now;
		fXOrder2.Margin = sourceDeal.hedgePair_0.LeverageOpen2;
		if (symbolByName2.string_7 != string.Empty)
		{
			fXOrder2.Comment = symbolByName2.string_7;
		}
		if (!(sourceDeal.fxsession_1.TradeSession as GInterface0).SendOrder(fXOrder2))
		{
			sourceDeal.fxorder_1 = null;
		}
	}

	public void CloseSecondLeg(int leg_num, GClass3 sourceDeal, double lots = 0.0)
	{
		HedgePair hedgePair_ = sourceDeal.hedgePair_0;
		double slippageClose = hedgePair_.SlippageClose1;
		double slippageClose2 = hedgePair_.SlippageClose2;
		GClass47 symbolByName = (sourceDeal.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(sourceDeal.fxsession_0.smethod_0(hedgePair_.SymbolName1, lstSessionMappings));
		GClass47 symbolByName2 = (sourceDeal.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(sourceDeal.fxsession_1.smethod_0(hedgePair_.SymbolName2, lstSessionMappings));
		if (symbolByName == null || symbolByName2 == null)
		{
			return;
		}
		double double_ = (symbolByName.double_5 - symbolByName.double_4) / sourceDeal.hedgePair_0.PointValue;
		double double_2 = (symbolByName2.double_5 - symbolByName2.double_4) / sourceDeal.hedgePair_0.PointValue;
		if (leg_num == 1 && sourceDeal.fxorder_0 != null && sourceDeal.fxorder_2 == null)
		{
			if (sourceDeal.string_5 == Class439.smethod_0(-435416935))
			{
				sourceDeal.double_20 = symbolByName.double_4;
			}
			else
			{
				sourceDeal.double_20 = symbolByName.double_5;
			}
			FXOrder fXOrder = new FXOrder(sourceDeal.fxorder_0);
			if (lots != 0.0)
			{
				fXOrder.Volume = lots;
			}
			else
			{
				fXOrder.Volume = sourceDeal.double_0;
			}
			fXOrder.ClientOrderId = string.Empty;
			fXOrder.Status = ordStatus.PENDING;
			fXOrder.LimitPrice = 0.0;
			fXOrder.StopPrice = 0.0;
			fXOrder.TimeInForce = ordTimeInForce.GTC;
			fXOrder.Side = ((sourceDeal.fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
			fXOrder.Type = ordType.MARKET;
			fXOrder.Slippage = slippageClose;
			sourceDeal.double_12 = double_;
			double num = hedgePair_.SlippageClose1 * hedgePair_.PointValue;
			if (sourceDeal.fxsession_0.quoteConnectionType == SessionType.MT4)
			{
				num = 0.0;
			}
			if (fXOrder.Side == ordSide.BUY)
			{
				fXOrder.RequestedPrice = symbolByName.double_5;
				fXOrder.LimitPrice = symbolByName.double_5 + num;
			}
			else
			{
				fXOrder.RequestedPrice = symbolByName.double_4;
				fXOrder.LimitPrice = symbolByName.double_4 - num;
			}
			if (CloseWithLimitOrders1 && sourceDeal.fxsession_0.smethod_1())
			{
				fXOrder.Type = ordType.LIMIT;
				fXOrder.TimeInForce = ordTimeInForce.FOK;
				if (fXOrder.Side == ordSide.BUY)
				{
					fXOrder.LimitPrice = symbolByName.double_5 + slippageClose * hedgePair_.PointValue;
				}
				else
				{
					fXOrder.LimitPrice = symbolByName.double_4 - slippageClose * hedgePair_.PointValue;
				}
				if (LimitOrdersTypeClose1 == Class439.smethod_0(-435410784))
				{
					fXOrder.TimeInForce = ordTimeInForce.FOK;
				}
				else if (LimitOrdersTypeClose1 == Class439.smethod_0(-435410754))
				{
					fXOrder.TimeInForce = ordTimeInForce.IOC;
				}
				else
				{
					fXOrder.TimeInForce = ordTimeInForce.GTC;
				}
			}
			fXOrder.Comment = hedgePair_.Comment1;
			fXOrder.CreationDate = DateTime.Now;
			fXOrder.Margin = hedgePair_.LeverageClose1;
			fXOrder.TTL = TTL1;
			hedgePair_.LastTradeTime = DateTime.Now;
			sourceDeal.fxorder_2 = fXOrder;
			if (symbolByName.string_7 != string.Empty)
			{
				fXOrder.Comment = symbolByName.string_7;
			}
			if (!(sourceDeal.fxsession_0.TradeSession as GInterface0).CloseOrder(fXOrder))
			{
				sourceDeal.hedgePair_0.errorCounter1++;
				sourceDeal.fxorder_2 = null;
			}
		}
		if (leg_num != 2 || sourceDeal.fxorder_1 == null || sourceDeal.fxorder_3 != null)
		{
			return;
		}
		if (sourceDeal.string_5 == Class439.smethod_0(-435416935))
		{
			sourceDeal.double_21 = symbolByName2.double_5;
		}
		else
		{
			sourceDeal.double_21 = symbolByName2.double_4;
		}
		FXOrder fXOrder2 = new FXOrder(sourceDeal.fxorder_1);
		if (lots != 0.0)
		{
			fXOrder2.Volume = lots;
		}
		else
		{
			fXOrder2.Volume = sourceDeal.double_1;
		}
		fXOrder2.ClientOrderId = string.Empty;
		fXOrder2.Status = ordStatus.PENDING;
		fXOrder2.LimitPrice = 0.0;
		fXOrder2.StopPrice = 0.0;
		fXOrder2.TimeInForce = ordTimeInForce.GTC;
		fXOrder2.Side = ((sourceDeal.fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
		fXOrder2.Type = ordType.MARKET;
		fXOrder2.Slippage = slippageClose2;
		sourceDeal.double_13 = double_2;
		double num2 = hedgePair_.SlippageClose2 * hedgePair_.PointValue;
		if (sourceDeal.fxsession_1.quoteConnectionType == SessionType.MT4)
		{
			num2 = 0.0;
		}
		if (fXOrder2.Side == ordSide.BUY)
		{
			fXOrder2.RequestedPrice = symbolByName2.double_5;
			fXOrder2.LimitPrice = symbolByName2.double_5 + num2;
		}
		else
		{
			fXOrder2.RequestedPrice = symbolByName2.double_4;
			fXOrder2.LimitPrice = symbolByName2.double_4 - num2;
		}
		if (CloseWithLimitOrders2 && sourceDeal.fxsession_1.smethod_1())
		{
			fXOrder2.Type = ordType.LIMIT;
			fXOrder2.TimeInForce = ordTimeInForce.FOK;
			if (fXOrder2.Side == ordSide.BUY)
			{
				fXOrder2.LimitPrice = symbolByName2.double_5 + slippageClose2 * hedgePair_.PointValue;
			}
			else
			{
				fXOrder2.LimitPrice = symbolByName2.double_4 - slippageClose2 * hedgePair_.PointValue;
			}
			if (LimitOrdersTypeClose2 == Class439.smethod_0(-435410784))
			{
				fXOrder2.TimeInForce = ordTimeInForce.FOK;
			}
			else if (LimitOrdersTypeClose2 == Class439.smethod_0(-435410754))
			{
				fXOrder2.TimeInForce = ordTimeInForce.IOC;
			}
			else
			{
				fXOrder2.TimeInForce = ordTimeInForce.GTC;
			}
		}
		fXOrder2.Comment = hedgePair_.Comment2;
		fXOrder2.Margin = hedgePair_.LeverageClose2;
		fXOrder2.CreationDate = DateTime.Now;
		fXOrder2.TTL = TTL2;
		sourceDeal.hedgePair_0.LastTradeTime = DateTime.Now;
		sourceDeal.fxorder_3 = fXOrder2;
		if (symbolByName2.string_7 != string.Empty)
		{
			fXOrder2.Comment = symbolByName2.string_7;
		}
		if (!(sourceDeal.fxsession_1.TradeSession as GInterface0).CloseOrder(fXOrder2))
		{
			sourceDeal.hedgePair_0.errorCounter2++;
			sourceDeal.fxorder_3 = null;
		}
	}

	public bool CheckForCloseAllTime()
	{
		if ((!CloseOnMonday || DateTime.Now.DayOfWeek != DayOfWeek.Monday) && (!CloseOnTuesday || DateTime.Now.DayOfWeek != DayOfWeek.Tuesday) && (!CloseOnWednesday || DateTime.Now.DayOfWeek != DayOfWeek.Wednesday) && (!CloseOnThursday || DateTime.Now.DayOfWeek != DayOfWeek.Thursday) && (!CloseOnFriday || DateTime.Now.DayOfWeek != DayOfWeek.Friday) && (!CloseOnSaturday || DateTime.Now.DayOfWeek != DayOfWeek.Saturday))
		{
			return false;
		}
		int hours = CloseTime.Hours;
		int minutes = CloseTime.Minutes;
		int hour = DateTime.Now.Hour;
		int minute = DateTime.Now.Minute;
		if (hours == hour && minutes == minute)
		{
			return true;
		}
		return false;
	}

	public void CloseAllPositions()
	{
		new Thread(method_9).Start();
	}

	public void CheckForCloseAll()
	{
		if (CheckForCloseAllTime())
		{
			if (OpenedDeals.Count > 0 && !bool_24)
			{
				bool_24 = true;
				WriteLog(Class439.smethod_0(-435330154));
				CloseAllPositions();
			}
			else
			{
				bool_24 = false;
			}
		}
	}

	public void CheckForRandomClose()
	{
		if (!RandomClose)
		{
			return;
		}
		for (int i = 0; i < OpenedDeals.Count; i++)
		{
			GClass3 gClass = OpenedDeals[i];
			if ((gClass.fxsession_0.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (gClass.fxsession_1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (gClass.fxsession_0.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED && (gClass.fxsession_1.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED && gClass.dateTime_5 != DateTime.MinValue && DateTime.Now > gClass.dateTime_5 && gClass.fxorder_2 == null && gClass.fxorder_3 == null)
			{
				WriteLog(Class439.smethod_0(-435330222) + gClass.string_12 + Class439.smethod_0(-435330266));
				if (gClass.hedgePair_0.EmulatorMode)
				{
					WriteLog(Class439.smethod_0(-435330609) + gClass.string_12 + Class439.smethod_0(-435326131));
					gClass.method_14(this, emulateSlippage);
					OpenedDeals.Remove(gClass);
					OpenedDeals.Updated = true;
					ClosedDeals.Add(gClass);
					AddDealToSummary(gClass);
				}
				else
				{
					gClass.method_15(this);
				}
			}
		}
	}

	private void method_6(int int_16)
	{
	}

	public double GetTotalEquity()
	{
		return 0.0;
	}

	public string getEquityPerBroker()
	{
		return string.Empty;
	}

	public string getEquityPercentPerBroker()
	{
		return Class439.smethod_0(-435330356);
	}

	public double getCurrentPnL()
	{
		double num = PnL;
		try
		{
			if (OpenedDeals.Count > 0)
			{
				num += ((IEnumerable<GClass3>)OpenedDeals).Sum((Func<GClass3, double>)Class641.class641_0.method_2);
			}
		}
		catch
		{
		}
		return num;
	}

	public bool AllConnected()
	{
		return true;
	}

	private void method_7()
	{
		try
		{
			foreach (HedgePair pairs in PairsList)
			{
				for (int i = 0; i < lstSessionCombination.Count; i++)
				{
					CombinationStatistics combinationStatistics = pairs.lstCombinationStatistics[i];
					if (!pairs.RecalcOffsets || combinationStatistics.Recalculating || !lstSessionCombination[i].enabled)
					{
						continue;
					}
					DateTime dateTime = combinationStatistics.LastOffsetCalculationTime.AddMinutes(OffsetCalcPeriod);
					if (DateTime.Now > dateTime && combinationStatistics.Ticks1.Count > 0 && combinationStatistics.Ticks2.Count > 0 && (DateTime.Now - combinationStatistics.LastOffsetCalculationTime).TotalSeconds >= (double)OffsetCalcInterval)
					{
						string Message = string.Empty;
						(lstSessionCombination[i].leftSession.QuotesSession as GInterface0).GetSymbolByName(lstSessionCombination[i].leftSession.smethod_0(pairs.SymbolName1, lstSessionMappings));
						(lstSessionCombination[i].rightSession.QuotesSession as GInterface0).GetSymbolByName(lstSessionCombination[i].rightSession.smethod_0(pairs.SymbolName2, lstSessionMappings));
						double offset = combinationStatistics.Offset;
						combinationStatistics.Recalculating = true;
						combinationStatistics.offsetsRecalculated = combinationStatistics.RecalculateOffsets(this, OffsetCalcMinticks, pairs.Digits, out Message);
						if (combinationStatistics.offsetsRecalculated && offset != 0.0)
						{
							combinationStatistics.OffsetDeviation = Math.Abs(offset - combinationStatistics.Offset);
						}
						combinationStatistics.Recalculating = false;
						if (VerboseToLog)
						{
							WriteLog(Class439.smethod_0(-435373624) + pairs.PairLabel + Class439.smethod_0(-435311352) + lstSessionCombination[i].leftSessionName + Class439.smethod_0(-435369519) + lstSessionCombination[i].rightSessionName + Class439.smethod_0(-435406992) + Message);
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_8()
	{
		GClass30.smethod_12(label, ActivityLog, string.Empty, bool_0: true);
	}

	private void method_9()
	{
		Cursor.Current = Cursors.WaitCursor;
		for (int i = 0; i < OpenedDeals.Count; i++)
		{
			GClass3 gClass = OpenedDeals[i];
			if ((gClass.fxsession_0.QuotesSession as GInterface0).Status != 0 || (gClass.fxsession_1.QuotesSession as GInterface0).Status != 0 || (gClass.fxsession_0.TradeSession as GInterface0).Status != 0 || (gClass.fxsession_1.TradeSession as GInterface0).Status != 0 || gClass.fxorder_2 != null || gClass.fxorder_3 != null)
			{
				continue;
			}
			if (gClass.fxorder_2 == null && gClass.fxorder_3 == null)
			{
				WriteLog(Class439.smethod_0(-435330222) + gClass.string_12);
				if (gClass.hedgePair_0.EmulatorMode)
				{
					WriteLog(Class439.smethod_0(-435330609) + gClass.string_12 + Class439.smethod_0(-435326131));
					gClass.method_14(this, emulateSlippage);
					OpenedDeals.Remove(gClass);
					OpenedDeals.Updated = true;
					ClosedDeals.Add(gClass);
					AddDealToSummary(gClass);
				}
				else
				{
					gClass.method_15(this);
				}
			}
			if (ClosePause > 0)
			{
				Thread.Sleep(ClosePause * 1000);
				i = -1;
			}
		}
		Cursor.Current = Cursors.Default;
	}
}
