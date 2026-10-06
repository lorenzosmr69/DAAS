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

namespace DAAS.Strategies.HybridHedge;

public class HybridHedgeStrategy : GInterface3
{
	private sealed class Class596
	{
		public HedgePair hedgePair_0;

		public GClass47 gclass47_0;

		public string string_0;

		internal bool method_0(GClass78 gclass78_0)
		{
			if (gclass78_0.string_0 == hedgePair_0.PairLabel && gclass78_0.string_7 == gclass47_0.Name)
			{
				return gclass78_0.string_5 != string_0;
			}
			return false;
		}
	}

	private sealed class Class597
	{
		public HybridHedgeStrategy hybridHedgeStrategy_0;

		public GClass78 gclass78_0;
	}

	private sealed class Class598
	{
		public HedgePair hedgePair_0;

		public HybridHedgeStrategy hybridHedgeStrategy_0;

		internal void method_0()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(hedgePair_0.GetStatHeader());
			string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435325971) + hedgePair_0.PairLabel;
			if (!Directory.Exists(text))
			{
				try
				{
					Directory.CreateDirectory(text);
				}
				catch (Exception ex)
				{
					hybridHedgeStrategy_0.WriteLog(Class439.smethod_0(-435373624) + hedgePair_0.PairLabel + Class439.smethod_0(-435325968) + ex.Message);
					return;
				}
			}
			string path = text + Class439.smethod_0(-435326024) + DateTime.Now.ToString(Class439.smethod_0(-435326027)) + Class439.smethod_0(-435407579) + hedgePair_0.sRecorder.Extension;
			lock (hedgePair_0.sRecorder)
			{
				for (int i = 0; i < hedgePair_0.sRecorder.Records.Count; i++)
				{
					stringBuilder.AppendLine(hedgePair_0.sRecorder.Records[i]);
				}
				hedgePair_0.sRecorder.Records.Clear();
			}
			try
			{
				File.WriteAllText(path, stringBuilder.ToString(), Encoding.Unicode);
			}
			catch (Exception)
			{
			}
			hedgePair_0.sRecorder.LastSaveTime = DateTime.Now;
		}
	}

	[Serializable]
	private sealed class Class599
	{
		public static readonly Class599 class599_0 = new Class599();

		public static ThreadStart threadStart_0;

		public static ThreadStart threadStart_1;

		public static Func<GClass78, double> func_0;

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

		internal double method_2(GClass78 gclass78_0)
		{
			return gclass78_0.fxorder_0.Profit + gclass78_0.fxorder_1.Profit;
		}
	}

	private sealed class Class600
	{
		public GClass78 gclass78_0;

		internal bool method_0(PartialCloseLevel partialCloseLevel_0)
		{
			return partialCloseLevel_0.level == gclass78_0.int_5;
		}

		internal bool method_1(PartialCloseLevel partialCloseLevel_0)
		{
			return partialCloseLevel_0.level == gclass78_0.int_5;
		}
	}

	private sealed class Class601
	{
		public int int_0;

		public Class597 class597_0;

		internal void method_0()
		{
			class597_0.hybridHedgeStrategy_0.CloseSecondLeg(1, class597_0.gclass78_0, 0.0, int_0);
		}
	}

	private sealed class Class602
	{
		public int int_0;

		public Class597 class597_0;

		internal void method_0()
		{
			class597_0.hybridHedgeStrategy_0.CloseSecondLeg(2, class597_0.gclass78_0, 0.0, int_0);
		}
	}

	private sealed class Class603
	{
		public HedgePair hedgePair_0;

		public GClass47 gclass47_0;

		public string string_0;

		internal bool method_0(GClass78 gclass78_0)
		{
			if (gclass78_0.string_0 == hedgePair_0.PairLabel && gclass78_0.string_7 == gclass47_0.Name)
			{
				return gclass78_0.string_5 != string_0;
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

	private StrategyType strategyType_0 = StrategyType.HybridHedge;

	private int int_0;

	private int int_1;

	private bool bool_2;

	private OpenMethod openMethod_0;

	private CloseMethod closeMethod_0;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private string string_3 = string.Empty;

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

	private string string_4 = Class439.smethod_0(-435410784);

	private string string_5 = Class439.smethod_0(-435410784);

	private string string_6 = Class439.smethod_0(-435410784);

	private string string_7 = Class439.smethod_0(-435410784);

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

	private bool bool_24;

	private int int_15 = 1;

	public FXSession FXSession1;

	public FXSession FXSession2;

	public FXSession FastSession;

	private GForm40 gform40_0;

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

	private bool bool_25;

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

	public OpenMethod openMethod
	{
		[CompilerGenerated]
		get
		{
			return openMethod_0;
		}
		[CompilerGenerated]
		set
		{
			openMethod_0 = value;
		}
	}

	public CloseMethod closeMethod
	{
		[CompilerGenerated]
		get
		{
			return closeMethod_0;
		}
		[CompilerGenerated]
		set
		{
			closeMethod_0 = value;
		}
	}

	public string FXSession1Name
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

	public string FXSession2Name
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

	public string FastSessionName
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
			return string_4;
		}
		[CompilerGenerated]
		set
		{
			string_4 = value;
		}
	}

	public string LimitOrdersTypeOpen2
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

	public string LimitOrdersTypeClose1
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

	public string LimitOrdersTypeClose2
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

	public bool lockEmulatorEnabled
	{
		[CompilerGenerated]
		get
		{
			return bool_24;
		}
		[CompilerGenerated]
		set
		{
			bool_24 = value;
		}
	}

	public int lockIndexOpen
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

	public HybridHedgeStrategy(List<PendingAlert> _pendingAlerts)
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
		label = Class439.smethod_0(-435308449) + Guid.NewGuid().ToString();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
	}

	public HybridHedgeStrategy(HybridHedgeStrategy srcStrategy)
	{
		ActivityLog = new List<string>();
		PairsList = new HedgePairList();
		OpenedDeals = new DealRecordsList();
		ClosedDeals = new DealRecordsList();
		RejectedDeals = new DealRecordsList();
		PendingDeals = new DealRecordsList();
		PendingCloseDeals = new DealRecordsList();
		CcySummaryList = new List<CcySummary>();
		PropertyInfo[] properties = typeof(HybridHedgeStrategy).GetProperties();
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
			label = Class439.smethod_0(-435326061) + Guid.NewGuid().ToString();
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
	}

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		try
		{
			CheckForCloseAll();
			method_8();
			CheckForRandomClose();
			method_2();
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
				Task.Factory.StartNew(method_9);
			}
		}
		catch
		{
		}
	}

	private void method_0(string string_8)
	{
		if (!File.Exists(string_8))
		{
			return;
		}
		try
		{
			string[] array = File.ReadAllLines(string_8, Encoding.ASCII);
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

	private void method_1(string string_8)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (CcySummary ccySummary in CcySummaryList)
		{
			stringBuilder.AppendLine(ccySummary.ToFileLine());
		}
		try
		{
			File.WriteAllText(string_8, stringBuilder.ToString(), Encoding.Unicode);
		}
		catch (Exception)
		{
		}
	}

	public void AddDealToSummary(GClass78 deal)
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
		if (openMethod != OpenMethod.OPEN_1LEG_PENDING && openMethod != OpenMethod.OPEN_2LEG_PENDING && closeMethod != CloseMethod.CLOSE_1LEG_PENDING)
		{
			return closeMethod == CloseMethod.CLOSE_2LEG_PENDING;
		}
		return true;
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
			GClass78 gClass = OpenedDeals[i];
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
					gClass.hedgePair_0.lotsGenerated = false;
				}
				else
				{
					gClass.bool_0 = true;
					gClass.method_15(this);
				}
			}
		}
	}

	public void openDealManually(HedgePair hedgingPair)
	{
		try
		{
			if ((FXSession1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (FXSession2.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (FXSession1.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED && (FXSession2.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
			{
				int maxDealsAtTheSameTime = hedgingPair.MaxDealsAtTheSameTime;
				int num = 0;
				lock (OpenedDealsObject)
				{
					for (int i = 0; i < OpenedDeals.Count; i++)
					{
						if (OpenedDeals[i].hedgePair_0 == hedgingPair)
						{
							num++;
						}
					}
				}
				foreach (GClass78 pendingDeal in PendingDeals)
				{
					if (pendingDeal.hedgePair_0 == hedgingPair)
					{
						num++;
						if (pendingDeal.method_3())
						{
							MessageBox.Show(Class439.smethod_0(-435326196));
							return;
						}
					}
				}
				if (num >= maxDealsAtTheSameTime)
				{
					MessageBox.Show(Class439.smethod_0(-435308509));
					return;
				}
				if (hedgingPair.MaxLotSizeTotal > 1E-06)
				{
					double num2 = 0.0;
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
						GClass78 gClass = dealRecordsList[j];
						if (gClass.hedgePair_0 == hedgingPair && gClass.fxorder_0 != null)
						{
							num2 += gClass.fxorder_0.Volume;
						}
					}
					if (num2 >= hedgingPair.MaxLotSizeTotal)
					{
						MessageBox.Show(Class439.smethod_0(-435326317));
						return;
					}
				}
				GClass47 symbolByName = (FXSession1.QuotesSession as GInterface0).GetSymbolByName(hedgingPair.SymbolNameOn1);
				GClass47 symbolByName2 = (FXSession2.QuotesSession as GInterface0).GetSymbolByName(hedgingPair.SymbolNameOn2);
				if (symbolByName != null && symbolByName2 != null)
				{
					if (!(symbolByName.double_4 < 1E-10) && !(symbolByName.double_5 < 1E-10) && !(symbolByName2.double_4 < 1E-10) && symbolByName2.double_5 >= 1E-10)
					{
						if (hedgingPair.Blocked)
						{
							MessageBox.Show(Class439.smethod_0(-435326372));
							return;
						}
						double double_ = symbolByName.double_4;
						double double_2 = symbolByName.double_5;
						double double_3 = symbolByName2.double_4;
						double double_4 = symbolByName2.double_5;
						double double_5 = (double_2 - double_) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
						double double_6 = (double_4 - double_3) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
						double lots = hedgingPair.Lots1;
						double lots2 = hedgingPair.Lots2;
						double slippageOpen = hedgingPair.SlippageOpen1;
						double slippageOpen2 = hedgingPair.SlippageOpen2;
						int num3 = -1;
						int num4 = -1;
						if ((hedgingPair.AllowBuy1 && !hedgingPair.AllowSell2) || (hedgingPair.AllowSell1 && !hedgingPair.AllowBuy2) || (hedgingPair.AllowBuy2 && !hedgingPair.AllowSell1) || (hedgingPair.AllowSell2 && !hedgingPair.AllowBuy1))
						{
							MessageBox.Show(Class439.smethod_0(-435326425));
							return;
						}
						if (hedgingPair.AllowBuy1)
						{
							num3 = 0;
							num4 = 1;
						}
						if (hedgingPair.AllowSell1)
						{
							num3 = 1;
							num4 = 0;
						}
						if (num3 != -1 && num4 != -1)
						{
							WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435325521) + symbolByName.double_4.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435412735) + symbolByName.double_5.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435325550) + symbolByName2.double_4.ToString(Class439.smethod_0(-435409133) + symbolByName2.NumDigits) + Class439.smethod_0(-435412735) + symbolByName2.double_5.ToString(Class439.smethod_0(-435409133) + symbolByName2.NumDigits));
							GClass78 gClass2 = new GClass78(hedgingPair);
							gClass2.string_1 = FXSession1Name;
							gClass2.string_2 = FXSession2Name;
							gClass2.fxsession_0 = FXSession1;
							gClass2.fxsession_1 = FXSession2;
							gClass2.string_7 = hedgingPair.SymbolNameOn1;
							gClass2.string_8 = hedgingPair.SymbolNameOn2;
							gClass2.dateTime_0 = DateTime.Now;
							gClass2.dateTime_1 = DateTime.Now;
							gClass2.double_6 = double_5;
							gClass2.double_7 = double_6;
							gClass2.double_14 = 0.0;
							gClass2.double_16 = hedgingPair.Offset;
							gClass2.string_0 = hedgingPair.PairLabel;
							gClass2.int_0 = 0;
							if (num3 == 0)
							{
								gClass2.string_5 = Class439.smethod_0(-435416935);
								gClass2.string_6 = Class439.smethod_0(-435416937);
								gClass2.double_18 = symbolByName.double_5;
								gClass2.double_19 = symbolByName2.double_4;
							}
							else
							{
								gClass2.string_5 = Class439.smethod_0(-435416937);
								gClass2.string_6 = Class439.smethod_0(-435416935);
								gClass2.double_18 = symbolByName.double_4;
								gClass2.double_19 = symbolByName2.double_5;
							}
							gClass2.double_0 = lots;
							gClass2.double_1 = lots2;
							if (hedgingPair.EmulatorMode)
							{
								int diff = (int)(Math.Abs(gClass2.double_18 - gClass2.double_19) / Math.Min(symbolByName.double_1, symbolByName2.double_1));
								double res_slip = 0.0;
								double res_time = 0.0;
								double res_slip2 = 0.0;
								double res_time2 = 0.0;
								HedgePair.EmulateSlippageAndExecTime(diff, ref res_slip, ref res_time);
								HedgePair.EmulateSlippageAndExecTime(diff, ref res_slip2, ref res_time2);
								int num5 = hedgingPair.EmulatorSlippageOpenOn1;
								int num6 = hedgingPair.EmulatorSlippageOpenOn2;
								string exchangeOrderId = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
								string exchangeOrderId2 = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
								if (emulateSlippage)
								{
									num5 = (int)res_slip;
									gClass2.int_1 = (int)res_time;
									num6 = (int)res_slip2;
									gClass2.int_2 = (int)res_time2;
									exchangeOrderId = Guid.NewGuid().ToString().Replace(Class439.smethod_0(-435405027), string.Empty);
									exchangeOrderId2 = Guid.NewGuid().ToString().Replace(Class439.smethod_0(-435405027), string.Empty);
								}
								FXOrder fXOrder = new FXOrder();
								fXOrder.Symbol = hedgingPair.SymbolNameOn1;
								fXOrder.Volume = lots;
								fXOrder.RequestedPrice = gClass2.double_18;
								fXOrder.ExchangeOrderId = exchangeOrderId;
								fXOrder.Status = ordStatus.FILLED;
								if (num3 == 0)
								{
									fXOrder.Side = ordSide.BUY;
									fXOrder.FillPrice = fXOrder.RequestedPrice + (double)num5 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
								}
								else
								{
									fXOrder.Side = ordSide.SELL;
									fXOrder.FillPrice = fXOrder.RequestedPrice - (double)num5 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
								}
								fXOrder.Comment = hedgingPair.Comment1;
								fXOrder.Magic = hedgingPair.MagicNumber1;
								fXOrder.CreationDate = DateTime.Now;
								gClass2.fxorder_0 = fXOrder;
								gClass2.double_2 = fXOrder.FillPrice;
								gClass2.string_3 = fXOrder.ExchangeOrderId;
								gClass2.dateTime_0 = DateTime.Now;
								gClass2.double_4 = num5;
								FXOrder fXOrder2 = new FXOrder();
								fXOrder2.Symbol = hedgingPair.SymbolNameOn2;
								fXOrder2.Volume = lots2;
								fXOrder2.RequestedPrice = gClass2.double_19;
								fXOrder2.Status = ordStatus.FILLED;
								fXOrder2.ExchangeOrderId = exchangeOrderId2;
								if (num4 == 0)
								{
									fXOrder2.Side = ordSide.BUY;
									fXOrder2.FillPrice = fXOrder2.RequestedPrice + (double)num6 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
								}
								else
								{
									fXOrder2.Side = ordSide.SELL;
									fXOrder2.FillPrice = fXOrder2.RequestedPrice - (double)num6 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
								}
								fXOrder2.Comment = hedgingPair.Comment2;
								fXOrder2.Magic = hedgingPair.MagicNumber2;
								fXOrder2.CreationDate = DateTime.Now;
								gClass2.fxorder_1 = fXOrder2;
								gClass2.double_3 = fXOrder2.FillPrice;
								gClass2.string_4 = fXOrder2.ExchangeOrderId;
								gClass2.dateTime_1 = DateTime.Now;
								gClass2.double_5 = num6;
								gClass2.dealStatus_0 = DealStatus.OPENED_DEAL;
								gClass2.method_6(this);
								hedgingPair.LastTradeTime = DateTime.Now;
								OpenedDeals.Add(gClass2);
								OpenedDeals.Updated = true;
								WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435326094) + gClass2.string_12 + Class439.smethod_0(-435325599));
								return;
							}
							PendingDeals.Add(gClass2);
							PendingDeals.Updated = true;
							if (hedgingPair.VirtualMode1)
							{
								string exchangeOrderId3 = Class439.smethod_0(-435352267) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
								FXOrder fXOrder3 = new FXOrder();
								fXOrder3.Symbol = hedgingPair.SymbolNameOn1;
								fXOrder3.Volume = lots;
								gClass2.double_24 = lots;
								fXOrder3.RequestedPrice = gClass2.double_18;
								fXOrder3.ExchangeOrderId = exchangeOrderId3;
								fXOrder3.Status = ordStatus.FILLED;
								if (num3 == 0)
								{
									fXOrder3.Side = ordSide.BUY;
									fXOrder3.FillPrice = fXOrder3.RequestedPrice + hedgingPair.SlippageOpen1 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
								}
								else
								{
									fXOrder3.Side = ordSide.SELL;
									fXOrder3.FillPrice = fXOrder3.RequestedPrice - hedgingPair.SlippageOpen2 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
								}
								fXOrder3.Comment = hedgingPair.Comment1;
								fXOrder3.Magic = hedgingPair.MagicNumber1;
								fXOrder3.CreationDate = DateTime.Now;
								gClass2.fxorder_0 = fXOrder3;
								gClass2.double_2 = fXOrder3.FillPrice;
								gClass2.string_3 = fXOrder3.ExchangeOrderId;
								gClass2.dateTime_0 = DateTime.Now;
								gClass2.double_4 = 0.0;
							}
							else
							{
								FXOrder fXOrder4 = new FXOrder();
								fXOrder4.Symbol = hedgingPair.SymbolNameOn1;
								fXOrder4.Volume = lots;
								if (num3 == 0)
								{
									fXOrder4.Side = ordSide.BUY;
								}
								else
								{
									fXOrder4.Side = ordSide.SELL;
								}
								fXOrder4.RequestedPrice = gClass2.double_18;
								fXOrder4.Type = ordType.MARKET;
								fXOrder4.Slippage = slippageOpen;
								fXOrder4.Comment = hedgingPair.Comment1;
								fXOrder4.Magic = hedgingPair.MagicNumber1;
								fXOrder4.CreationDate = DateTime.Now;
								gClass2.fxorder_0 = fXOrder4;
								fXOrder4.Margin = hedgingPair.LeverageOpen1;
								fXOrder4.TTL = TTL1;
								if (symbolByName.string_7 != string.Empty)
								{
									fXOrder4.Comment = symbolByName.string_7;
								}
								if (!(FXSession1.TradeSession as GInterface0).SendOrder(fXOrder4))
								{
									WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435364357) + FXSession1Name + Class439.smethod_0(-435352316));
									gClass2.fxorder_0 = null;
									hedgingPair.errorCounter1++;
									PendingDeals.Remove(gClass2);
									PendingDeals.Updated = true;
									return;
								}
							}
							if (hedgingPair.VirtualMode2)
							{
								string exchangeOrderId4 = Class439.smethod_0(-435352267) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
								FXOrder fXOrder5 = new FXOrder();
								fXOrder5.Symbol = hedgingPair.SymbolNameOn2;
								fXOrder5.Volume = lots2;
								gClass2.double_25 = lots2;
								fXOrder5.RequestedPrice = gClass2.double_19;
								fXOrder5.Status = ordStatus.FILLED;
								fXOrder5.ExchangeOrderId = exchangeOrderId4;
								if (num4 == 0)
								{
									fXOrder5.Side = ordSide.BUY;
									fXOrder5.FillPrice = fXOrder5.RequestedPrice + hedgingPair.SlippageOpen2 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
								}
								else
								{
									fXOrder5.Side = ordSide.SELL;
									fXOrder5.FillPrice = fXOrder5.RequestedPrice - hedgingPair.SlippageOpen2 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
								}
								fXOrder5.Comment = hedgingPair.Comment2;
								fXOrder5.Magic = hedgingPair.MagicNumber2;
								fXOrder5.CreationDate = DateTime.Now;
								gClass2.fxorder_1 = fXOrder5;
								gClass2.double_3 = fXOrder5.FillPrice;
								gClass2.string_4 = fXOrder5.ExchangeOrderId;
								gClass2.dateTime_1 = DateTime.Now;
								gClass2.double_5 = 0.0;
								return;
							}
							FXOrder fXOrder6 = new FXOrder();
							fXOrder6.Symbol = hedgingPair.SymbolNameOn2;
							fXOrder6.Volume = lots2;
							if (num4 == 0)
							{
								fXOrder6.Side = ordSide.BUY;
							}
							else
							{
								fXOrder6.Side = ordSide.SELL;
							}
							fXOrder6.RequestedPrice = gClass2.double_19;
							fXOrder6.Type = ordType.MARKET;
							fXOrder6.Slippage = slippageOpen2;
							fXOrder6.Comment = hedgingPair.Comment2;
							fXOrder6.Magic = hedgingPair.MagicNumber2;
							fXOrder6.CreationDate = DateTime.Now;
							gClass2.fxorder_1 = fXOrder6;
							fXOrder6.Margin = hedgingPair.LeverageOpen2;
							fXOrder6.TTL = TTL2;
							if (symbolByName2.string_7 != string.Empty)
							{
								fXOrder6.Comment = symbolByName2.string_7;
							}
							if (!(FXSession2.TradeSession as GInterface0).SendOrder(fXOrder6))
							{
								WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435364357) + FXSession2Name + Class439.smethod_0(-435352316));
								gClass2.fxorder_1 = null;
								hedgingPair.errorCounter2++;
								PendingDeals.Remove(gClass2);
								PendingDeals.Updated = true;
							}
						}
						else
						{
							MessageBox.Show(Class439.smethod_0(-435325495));
						}
					}
					else
					{
						MessageBox.Show(Class439.smethod_0(-435326352));
					}
				}
				else
				{
					MessageBox.Show(Class439.smethod_0(-435371601));
				}
			}
			else
			{
				MessageBox.Show(Class439.smethod_0(-435326161));
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_2()
	{
		if ((FXSession1.QuotesSession as GInterface0).Status != 0 || (FXSession2.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		foreach (HedgePair pairs in PairsList)
		{
			if (!pairs.Enabled || !pairs.randomLots || pairs.lotsGenerated)
			{
				continue;
			}
			bool flag = false;
			int num = 0;
			lock (OpenedDealsObject)
			{
				for (int i = 0; i < OpenedDeals.Count; i++)
				{
					if (OpenedDeals[i].hedgePair_0 == pairs)
					{
						num++;
					}
				}
			}
			for (int j = 0; j < PendingDeals.Count; j++)
			{
				GClass78 gClass = PendingDeals[j];
				if (gClass.hedgePair_0 == pairs && gClass.method_3())
				{
					flag = true;
				}
			}
			if (!(num > 0 || flag))
			{
				double randomLot = pairs.getRandomLot();
				double num2 = pairs.Lots2 / pairs.Lots1;
				pairs.Lots1 = randomLot;
				pairs.Lots2 = randomLot * num2;
				pairs.lotsGenerated = true;
				WriteLog(Class439.smethod_0(-435325629) + randomLot.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435325615) + pairs.PairLabel + Class439.smethod_0(-435325647) + pairs.SymbolNameOn1 + Class439.smethod_0(-435369519) + pairs.SymbolNameOn2);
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
			pairs.offsetsRecalculated = false;
			pairs.LastOffsetCalculationTime = DateTime.Now;
			pairs.processingDeal = false;
			pairs.lotsGenerated = false;
		}
		thread_0 = new Thread(method_5);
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
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(path);
		PropertyInfo[] properties = typeof(HybridHedgeStrategy).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object obj = propertyInfo.GetValue(this);
			if (propertyInfo.PropertyType == typeof(string) && obj == null)
			{
				obj = string.Empty;
			}
			registryKey.SetValue(propertyInfo.Name, obj);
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
				WriteLog(Class439.smethod_0(-435325672) + ex.Message);
				return;
			}
		}
		try
		{
			method_3(path);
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
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(path);
		PropertyInfo[] properties = typeof(HybridHedgeStrategy).GetProperties();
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
		if (OffsetCalcPeriod < 1)
		{
			OffsetCalcPeriod = 1;
		}
		string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435325682) + label + Class439.smethod_0(-435380371);
		method_0(text + Class439.smethod_0(-435326100));
		method_4(path);
		PairsList.LoadFromRegistry(path);
		GClass37 comparer = new GClass37();
		PairsList.Sort(comparer);
		try
		{
			OpenedDeals.LoadFromFile(text + Class439.smethod_0(-435325818), PairsList);
			OpenedDeals.Updated = true;
		}
		catch (Exception ex2)
		{
			MessageBox.Show(Class439.smethod_0(-435325847) + ex2.Message, Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		try
		{
			ClosedDeals.LoadFromFile(text + Class439.smethod_0(-435325859) + DateTime.Now.ToString(Class439.smethod_0(-435325787)) + Class439.smethod_0(-435325814), PairsList);
		}
		catch (Exception ex3)
		{
			MessageBox.Show(Class439.smethod_0(-435325919) + ex3.Message, Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		GClass30.smethod_13(label, ActivityLog, Class439.smethod_0(-435360175));
	}

	private void method_3(string string_8)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_8 + Class439.smethod_0(-435325931), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
		}
		foreach (OffsetGroup offsetGroup in OffsetGroupList)
		{
			offsetGroup.SaveToRegistry(string_8 + Class439.smethod_0(-435324935) + offsetGroup.Name);
		}
	}

	private void method_4(string string_8)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_8 + Class439.smethod_0(-435325931));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				OffsetGroup offsetGroup = new OffsetGroup();
				offsetGroup.Name = subKeyNames[i];
				offsetGroup.LoadFromRegistry(string_8 + Class439.smethod_0(-435324985) + subKeyNames[i]);
				OffsetGroupList.Add(offsetGroup);
			}
		}
	}

	public void AssignSessionsAndSymbols(List<FXSession> SessionsList)
	{
		foreach (FXSession Sessions in SessionsList)
		{
			if (Sessions.SessionName == FXSession1Name)
			{
				FXSession1 = Sessions;
			}
			if (Sessions.SessionName == FXSession2Name)
			{
				FXSession2 = Sessions;
			}
			if (Sessions.SessionName == FastSessionName)
			{
				FastSession = Sessions;
			}
		}
		foreach (GClass78 openedDeal in OpenedDeals)
		{
			if (openedDeal.string_1 == FXSession1Name)
			{
				openedDeal.fxsession_0 = FXSession1;
			}
			if (openedDeal.string_1 == FXSession2Name)
			{
				openedDeal.fxsession_0 = FXSession2;
			}
			if (openedDeal.string_2 == FXSession1Name)
			{
				openedDeal.fxsession_1 = FXSession1;
			}
			if (openedDeal.string_2 == FXSession2Name)
			{
				openedDeal.fxsession_1 = FXSession2;
			}
		}
	}

	public void editParameters(List<object> arbStrategies, List<FXSession> SessionsList, string p_Permissions, GClass57 pGlobalTranslater)
	{
		if (gform40_0 == null)
		{
			gform40_0 = new GForm40(this, SessionsList, pGlobalTranslater, p_Permissions);
			if (p_Permissions[9] == '1')
			{
				gform40_0.groupBox_0.Visible = true;
			}
			if (p_Permissions[15] == '1')
			{
				gform40_0.Icon = Class492.smethod_3();
			}
			if (p_Permissions[21] == '1')
			{
				gform40_0.Icon = Class492.smethod_12();
			}
			if (p_Permissions[24] == '1')
			{
				gform40_0.Icon = Class492.smethod_10();
			}
			gform40_0.FormClosed += gform40_0_FormClosed;
			gform40_0.Show();
		}
		else
		{
			if (gform40_0.WindowState == FormWindowState.Minimized)
			{
				gform40_0.WindowState = FormWindowState.Normal;
			}
			gform40_0.BringToFront();
		}
	}

	private void gform40_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform40_0 = null;
	}

	public void showStatistics()
	{
		throw new NotImplementedException();
	}

	public string connectionsInfo()
	{
		return FXSession1Name + Class439.smethod_0(-435369519) + FXSession2Name;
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
		Class597 @class = new Class597();
		@class.hybridHedgeStrategy_0 = this;
		try
		{
			@class.gclass78_0 = SearchForSourcedeal(session, Order);
			if (@class.gclass78_0 == null)
			{
				return false;
			}
			string text = string.Empty;
			if (@class.gclass78_0 != null)
			{
				lock (@class.gclass78_0)
				{
					DateTime now = DateTime.Now;
					switch (Order.Status)
					{
					case ordStatus.OPENED:
						if (!@class.gclass78_0.bool_0 && @class.gclass78_0.fxsession_0 == session && @class.gclass78_0.fxorder_0 != null && @class.gclass78_0.fxorder_0.ClientOrderId == Order.ClientOrderId && openMethod == OpenMethod.OPEN_1LEG_PENDING)
						{
							@class.gclass78_0.string_3 = Order.ExchangeOrderId;
							@class.gclass78_0.fxorder_0 = Order;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass78_0.fxsession_0.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435323936) + Order.LimitPrice.ToString(Class439.smethod_0(-435409531)));
						}
						if (!@class.gclass78_0.bool_0 && @class.gclass78_0.fxsession_1 == session && @class.gclass78_0.fxorder_1 != null && @class.gclass78_0.fxorder_1.ClientOrderId == Order.ClientOrderId && openMethod == OpenMethod.OPEN_2LEG_PENDING)
						{
							@class.gclass78_0.string_4 = Order.ExchangeOrderId;
							@class.gclass78_0.fxorder_1 = Order;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass78_0.fxsession_1.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435323936) + Order.LimitPrice.ToString(Class439.smethod_0(-435409531)));
						}
						if (!@class.gclass78_0.bool_0 && @class.gclass78_0.fxsession_0 == session && @class.gclass78_0.fxorder_2 != null && @class.gclass78_0.fxorder_2.ClientOrderId == Order.ClientOrderId && closeMethod == CloseMethod.CLOSE_1LEG_PENDING)
						{
							@class.gclass78_0.string_9 = Order.ExchangeOrderId;
							@class.gclass78_0.fxorder_2 = Order;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass78_0.fxsession_0.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435323936) + Order.LimitPrice.ToString(Class439.smethod_0(-435409531)));
						}
						if (!@class.gclass78_0.bool_0 && @class.gclass78_0.fxsession_1 == session && @class.gclass78_0.fxorder_3 != null && @class.gclass78_0.fxorder_3.ClientOrderId == Order.ClientOrderId && closeMethod == CloseMethod.CLOSE_2LEG_PENDING)
						{
							@class.gclass78_0.string_10 = Order.ExchangeOrderId;
							@class.gclass78_0.fxorder_3 = Order;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass78_0.fxsession_1.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435323936) + Order.LimitPrice.ToString(Class439.smethod_0(-435409531)));
						}
						break;
					case ordStatus.PARTIALY_FILLED:
						if (!@class.gclass78_0.bool_0 && @class.gclass78_0.fxsession_0 == session && @class.gclass78_0.fxorder_0 != null && @class.gclass78_0.fxorder_0.Type == ordType.LIMIT && @class.gclass78_0.fxorder_0.ClientOrderId == Order.ClientOrderId && (openMethod == OpenMethod.OPEN_1LEG_PENDING || IsLimitIOCOpen1()))
						{
							if (Order.Volume < @class.gclass78_0.hedgePair_0.MinFillSize)
							{
								@class.gclass78_0.double_22 += Order.Volume;
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435323956) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass78_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435324000));
								return true;
							}
							GClass78 gClass3 = new GClass78(@class.gclass78_0);
							GClass47 symbolByName5 = (@class.gclass78_0.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(@class.gclass78_0.string_7);
							gClass3.string_3 = Order.ExchangeOrderId;
							gClass3.dateTime_0 = now;
							gClass3.double_2 = Order.FillPrice;
							gClass3.double_0 = Order.Volume + @class.gclass78_0.double_22;
							gClass3.int_1 = (int)(now - @class.gclass78_0.fxorder_0.CreationDate).TotalMilliseconds;
							gClass3.double_4 = Order.CalcSlippage(@class.gclass78_0.double_18, symbolByName5.double_1);
							gClass3.fxorder_0 = Order;
							gClass3.fxorder_0.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
							gClass3.fxorder_0.Volume = gClass3.double_0;
							gClass3.fxorder_0.Status = ordStatus.FILLED;
							gClass3.fxorder_0.StopPrice = 0.0;
							gClass3.fxorder_0.LimitPrice = 0.0;
							string text6 = Class439.smethod_0(-435397460);
							if (@class.gclass78_0.hedgePair_0.VirtualMode2)
							{
								OpenedDeals.Add(gClass3);
								gClass3.dealStatus_0 = DealStatus.OPENED_DEAL;
								OpenedDeals.Updated = true;
								text6 = Class439.smethod_0(-435324031);
							}
							else
							{
								PendingDeals.Add(gClass3);
								PendingDeals.Updated = true;
							}
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + FXSession1Name + Class439.smethod_0(-435324511) + Order.ExchangeOrderId + Class439.smethod_0(-435324014) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435365280) + Order.FillPrice.ToString(Class439.smethod_0(-435409531)));
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324059) + text6 + Class439.smethod_0(-435324041) + gClass3.string_12 + Class439.smethod_0(-435325121) + @class.gclass78_0.string_12 + Class439.smethod_0(-435324096));
							@class.gclass78_0.double_0 = @class.gclass78_0.double_0 - Order.Volume - @class.gclass78_0.double_22;
							@class.gclass78_0.fxorder_0.Volume = @class.gclass78_0.double_0;
							@class.gclass78_0.double_22 = 0.0;
							@class.gclass78_0.double_1 = @class.gclass78_0.double_0 / @class.gclass78_0.hedgePair_0.GetLotRatio();
							@class.gclass78_0.double_23 += Order.Volume;
							@class.gclass78_0.string_12 = @class.gclass78_0.string_12 + Class439.smethod_0(-435325185);
							@class.gclass78_0.hedgePair_0.errorCounter1 = 0;
							if (openMethod != OpenMethod.TRAIL_1LEG)
							{
								OpenSecondLeg(2, gClass3, openWithMarket: false, gClass3.double_0 / @class.gclass78_0.hedgePair_0.GetLotRatio());
							}
							text = @class.gclass78_0.fxsession_0.SessionName;
						}
						if (!@class.gclass78_0.bool_0 && @class.gclass78_0.fxsession_1 == session && @class.gclass78_0.fxorder_1 != null && @class.gclass78_0.fxorder_1.Type == ordType.LIMIT && @class.gclass78_0.fxorder_1.ClientOrderId == Order.ClientOrderId && (openMethod == OpenMethod.OPEN_2LEG_PENDING || IsLimitIOCOpen2()))
						{
							if (Order.Volume < @class.gclass78_0.hedgePair_0.MinFillSize)
							{
								@class.gclass78_0.double_22 += Order.Volume;
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435323956) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass78_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435324000));
								return true;
							}
							GClass78 gClass4 = new GClass78(@class.gclass78_0);
							GClass47 symbolByName6 = (@class.gclass78_0.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(@class.gclass78_0.string_8);
							gClass4.string_4 = Order.ExchangeOrderId;
							gClass4.dateTime_1 = now;
							gClass4.double_3 = Order.FillPrice;
							gClass4.double_1 = Order.Volume + @class.gclass78_0.double_22;
							gClass4.int_2 = (int)(now - @class.gclass78_0.fxorder_1.CreationDate).TotalMilliseconds;
							gClass4.double_5 = Order.CalcSlippage(@class.gclass78_0.double_19, symbolByName6.double_1);
							gClass4.fxorder_1 = Order;
							gClass4.fxorder_1.Volume = gClass4.double_1;
							gClass4.fxorder_1.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
							gClass4.fxorder_1.Status = ordStatus.FILLED;
							gClass4.fxorder_1.StopPrice = 0.0;
							gClass4.fxorder_1.LimitPrice = 0.0;
							string text7 = Class439.smethod_0(-435397460);
							if (@class.gclass78_0.hedgePair_0.VirtualMode1)
							{
								OpenedDeals.Add(gClass4);
								gClass4.dealStatus_0 = DealStatus.OPENED_DEAL;
								OpenedDeals.Updated = true;
								text7 = Class439.smethod_0(-435324031);
							}
							else
							{
								PendingDeals.Add(gClass4);
								PendingDeals.Updated = true;
							}
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass78_0.fxsession_1.SessionName + Class439.smethod_0(-435324511) + Order.ExchangeOrderId + Class439.smethod_0(-435324014) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435365280) + Order.FillPrice.ToString(Class439.smethod_0(-435409531)));
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324059) + text7 + Class439.smethod_0(-435324041) + gClass4.string_12 + Class439.smethod_0(-435325121) + @class.gclass78_0.string_12 + Class439.smethod_0(-435324096));
							@class.gclass78_0.double_1 = @class.gclass78_0.double_1 - Order.Volume - @class.gclass78_0.double_22;
							@class.gclass78_0.fxorder_1.Volume = @class.gclass78_0.double_1;
							@class.gclass78_0.double_22 = 0.0;
							@class.gclass78_0.double_0 = @class.gclass78_0.double_1 * @class.gclass78_0.hedgePair_0.GetLotRatio();
							@class.gclass78_0.double_23 += Order.Volume;
							@class.gclass78_0.string_12 = @class.gclass78_0.string_12 + Class439.smethod_0(-435325185);
							@class.gclass78_0.hedgePair_0.errorCounter2 = 0;
							if (openMethod != OpenMethod.TRAIL_2LEG)
							{
								OpenSecondLeg(1, gClass4, openWithMarket: false, gClass4.double_1 * @class.gclass78_0.hedgePair_0.GetLotRatio());
							}
							text = @class.gclass78_0.fxsession_1.SessionName;
						}
						if (!@class.gclass78_0.bool_0 && @class.gclass78_0.fxsession_0 == session && @class.gclass78_0.fxorder_2 != null && @class.gclass78_0.fxorder_2.Type == ordType.LIMIT && @class.gclass78_0.fxorder_2.ClientOrderId == Order.ClientOrderId && (closeMethod == CloseMethod.CLOSE_1LEG_PENDING || IsLimitIOCClose1()))
						{
							if (Order.Volume < @class.gclass78_0.hedgePair_0.MinFillSize)
							{
								@class.gclass78_0.double_22 += Order.Volume;
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435323956) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass78_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435324000));
								return true;
							}
							GClass78 gClass5 = new GClass78(@class.gclass78_0);
							GClass47 symbolByName7 = (@class.gclass78_0.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(@class.gclass78_0.string_7);
							gClass5.string_9 = Order.ExchangeOrderId;
							gClass5.dateTime_2 = now;
							gClass5.double_8 = Order.FillPrice;
							gClass5.double_0 = Order.Volume + @class.gclass78_0.double_22;
							gClass5.int_3 = (int)(now - @class.gclass78_0.fxorder_2.CreationDate).TotalMilliseconds;
							gClass5.double_10 = Order.CalcSlippage(@class.gclass78_0.double_20, symbolByName7.double_1);
							gClass5.fxorder_2 = Order;
							gClass5.fxorder_2.Volume = gClass5.double_0;
							gClass5.fxorder_2.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
							gClass5.fxorder_2.Status = ordStatus.FILLED;
							string text8 = Class439.smethod_0(-435397460);
							if (@class.gclass78_0.hedgePair_0.VirtualMode2)
							{
								ClosedDeals.Add(gClass5);
								gClass5.dealStatus_0 = DealStatus.CLOSED_DEAL;
								ClosedDeals.Updated = true;
								text8 = Class439.smethod_0(-435411120);
							}
							else
							{
								PendingDeals.Add(gClass5);
								PendingDeals.Updated = true;
							}
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass78_0.fxsession_0.SessionName + Class439.smethod_0(-435324511) + Order.ExchangeOrderId + Class439.smethod_0(-435324014) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435365280) + Order.FillPrice.ToString(Class439.smethod_0(-435409531)));
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324059) + text8 + Class439.smethod_0(-435324041) + gClass5.string_12 + Class439.smethod_0(-435325121) + @class.gclass78_0.string_12 + Class439.smethod_0(-435324096));
							@class.gclass78_0.double_0 = @class.gclass78_0.double_0 - Order.Volume - @class.gclass78_0.double_22;
							@class.gclass78_0.fxorder_2.Volume = @class.gclass78_0.double_0;
							@class.gclass78_0.double_22 = 0.0;
							@class.gclass78_0.double_1 = @class.gclass78_0.double_0 / @class.gclass78_0.hedgePair_0.GetLotRatio();
							@class.gclass78_0.fxorder_0.Volume = @class.gclass78_0.double_0;
							@class.gclass78_0.fxorder_1.Volume = @class.gclass78_0.double_0 / @class.gclass78_0.hedgePair_0.GetLotRatio();
							@class.gclass78_0.double_23 += Order.Volume;
							@class.gclass78_0.string_12 = @class.gclass78_0.string_12 + Class439.smethod_0(-435325185);
							@class.gclass78_0.hedgePair_0.errorCounter1 = 0;
							CloseSecondLeg(2, gClass5, gClass5.double_0 / @class.gclass78_0.hedgePair_0.GetLotRatio());
							text = @class.gclass78_0.fxsession_0.SessionName;
						}
						if (!@class.gclass78_0.bool_0 && @class.gclass78_0.fxsession_1 == session && @class.gclass78_0.fxorder_3 != null && @class.gclass78_0.fxorder_3.Type == ordType.LIMIT && @class.gclass78_0.fxorder_3.ClientOrderId == Order.ClientOrderId && (closeMethod == CloseMethod.CLOSE_2LEG_PENDING || IsLimitIOCClose2()))
						{
							if (Order.Volume < @class.gclass78_0.hedgePair_0.MinFillSize)
							{
								@class.gclass78_0.double_22 += Order.Volume;
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435323956) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass78_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435324000));
								return true;
							}
							GClass78 gClass6 = new GClass78(@class.gclass78_0);
							GClass47 symbolByName8 = (@class.gclass78_0.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(@class.gclass78_0.string_8);
							gClass6.string_10 = Order.ExchangeOrderId;
							gClass6.dateTime_3 = now;
							gClass6.double_9 = Order.FillPrice;
							gClass6.double_1 = Order.Volume + @class.gclass78_0.double_22;
							gClass6.int_4 = (int)(now - @class.gclass78_0.fxorder_3.CreationDate).TotalMilliseconds;
							gClass6.double_11 = Order.CalcSlippage(@class.gclass78_0.double_21, symbolByName8.double_1);
							gClass6.fxorder_3 = Order;
							gClass6.fxorder_3.Volume = gClass6.double_1;
							gClass6.fxorder_3.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
							gClass6.fxorder_3.Status = ordStatus.FILLED;
							string text9 = Class439.smethod_0(-435397460);
							if (@class.gclass78_0.hedgePair_0.VirtualMode1)
							{
								ClosedDeals.Add(gClass6);
								gClass6.dealStatus_0 = DealStatus.CLOSED_DEAL;
								ClosedDeals.Updated = true;
								text9 = Class439.smethod_0(-435411120);
							}
							else
							{
								PendingDeals.Add(gClass6);
								PendingDeals.Updated = true;
							}
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass78_0.fxsession_1.SessionName + Class439.smethod_0(-435324511) + Order.ExchangeOrderId + Class439.smethod_0(-435324014) + Order.Volume.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435365280) + Order.FillPrice.ToString(Class439.smethod_0(-435409531)));
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324059) + text9 + Class439.smethod_0(-435324041) + gClass6.string_12 + Class439.smethod_0(-435325121) + @class.gclass78_0.string_12 + Class439.smethod_0(-435324096));
							@class.gclass78_0.double_1 = @class.gclass78_0.double_1 - Order.Volume - @class.gclass78_0.double_22;
							@class.gclass78_0.fxorder_3.Volume = @class.gclass78_0.double_1;
							@class.gclass78_0.double_22 = 0.0;
							@class.gclass78_0.double_0 = @class.gclass78_0.double_1;
							@class.gclass78_0.fxorder_1.Volume = @class.gclass78_0.double_1;
							@class.gclass78_0.fxorder_0.Volume = @class.gclass78_0.double_1 * @class.gclass78_0.hedgePair_0.GetLotRatio();
							@class.gclass78_0.double_23 += Order.Volume;
							@class.gclass78_0.string_12 = @class.gclass78_0.string_12 + Class439.smethod_0(-435325185);
							@class.gclass78_0.hedgePair_0.errorCounter2 = 0;
							CloseSecondLeg(1, gClass6, gClass6.double_1 * @class.gclass78_0.hedgePair_0.GetLotRatio());
							text = @class.gclass78_0.fxsession_0.SessionName;
						}
						break;
					case ordStatus.FILLED:
						Order.LimitPrice = 0.0;
						if (@class.gclass78_0.fxsession_0 == session && @class.gclass78_0.fxorder_0 != null && @class.gclass78_0.fxorder_0.ClientOrderId == Order.ClientOrderId)
						{
							text = @class.gclass78_0.fxsession_0.SessionName;
							GClass47 symbolByName = (@class.gclass78_0.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(@class.gclass78_0.string_7);
							@class.gclass78_0.string_3 = Order.ExchangeOrderId;
							@class.gclass78_0.dateTime_0 = now;
							@class.gclass78_0.double_2 = Order.FillPrice;
							@class.gclass78_0.double_0 = Order.Volume;
							@class.gclass78_0.int_1 = (int)(now - @class.gclass78_0.fxorder_0.CreationDate).TotalMilliseconds;
							if (@class.gclass78_0.hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints)
							{
								@class.gclass78_0.double_4 = Order.CalcSlippage(@class.gclass78_0.double_18, symbolByName.double_1);
							}
							else
							{
								@class.gclass78_0.double_4 = Order.CalcSlippageInPercents(@class.gclass78_0.double_18);
							}
							@class.gclass78_0.fxorder_0 = Order;
							@class.gclass78_0.fxorder_0.Symbol = symbolByName.Name;
							@class.gclass78_0.hedgePair_0.errorCounter1 = 0;
							if (@class.gclass78_0.double_24 == 0.0)
							{
								@class.gclass78_0.double_24 = Order.Volume;
							}
							if (openMethod == OpenMethod.OPEN_1LEG_PENDING || IsLimitIOCOpen1())
							{
								@class.gclass78_0.double_0 = Order.Volume - @class.gclass78_0.double_23;
								@class.gclass78_0.double_1 = @class.gclass78_0.double_0 / @class.gclass78_0.hedgePair_0.GetLotRatio();
								@class.gclass78_0.fxorder_0.Volume = @class.gclass78_0.double_0;
							}
							@class.gclass78_0.double_22 = 0.0;
							@class.gclass78_0.double_23 = 0.0;
							OpenedDeals.Updated = true;
							if (@class.gclass78_0.double_0 < @class.gclass78_0.hedgePair_0.MinFillSize)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325016) + @class.gclass78_0.double_0.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass78_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325074));
								@class.gclass78_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
								@class.gclass78_0.method_7(this);
								if (OpenedDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass78_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass78_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass78_0);
							}
							else if (Order.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_1 == null && !@class.gclass78_0.hedgePair_0.VirtualMode2 && (openMethod == OpenMethod.OPEN_1LEG || openMethod == OpenMethod.OPEN_1LEG_PENDING))
							{
								OpenSecondLeg(2, @class.gclass78_0, openWithMarket: false);
							}
						}
						else if (@class.gclass78_0.fxsession_1 == session && @class.gclass78_0.fxorder_1 != null && @class.gclass78_0.fxorder_1.ClientOrderId == Order.ClientOrderId)
						{
							GClass47 symbolByName2 = (@class.gclass78_0.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(@class.gclass78_0.string_8);
							@class.gclass78_0.string_4 = Order.ExchangeOrderId;
							@class.gclass78_0.dateTime_1 = now;
							@class.gclass78_0.double_3 = Order.FillPrice;
							@class.gclass78_0.double_1 = Order.Volume;
							@class.gclass78_0.int_2 = (int)(now - @class.gclass78_0.fxorder_1.CreationDate).TotalMilliseconds;
							if (@class.gclass78_0.hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints)
							{
								@class.gclass78_0.double_5 = Order.CalcSlippage(@class.gclass78_0.double_19, symbolByName2.double_1);
							}
							else
							{
								@class.gclass78_0.double_5 = Order.CalcSlippageInPercents(@class.gclass78_0.double_19);
							}
							@class.gclass78_0.fxorder_1 = Order;
							@class.gclass78_0.fxorder_1.Symbol = symbolByName2.Name;
							@class.gclass78_0.hedgePair_0.errorCounter2 = 0;
							if (@class.gclass78_0.double_25 == 0.0)
							{
								@class.gclass78_0.double_25 = Order.Volume;
							}
							if (openMethod == OpenMethod.OPEN_2LEG_PENDING || IsLimitIOCOpen2())
							{
								@class.gclass78_0.double_1 = Order.Volume - @class.gclass78_0.double_23;
								@class.gclass78_0.double_0 = @class.gclass78_0.double_1 * @class.gclass78_0.hedgePair_0.GetLotRatio();
								@class.gclass78_0.fxorder_1.Volume = @class.gclass78_0.double_1;
							}
							@class.gclass78_0.double_22 = 0.0;
							@class.gclass78_0.double_23 = 0.0;
							OpenedDeals.Updated = true;
							if (@class.gclass78_0.double_1 < @class.gclass78_0.hedgePair_0.MinFillSize)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325016) + @class.gclass78_0.double_1.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass78_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325074));
								@class.gclass78_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
								@class.gclass78_0.method_7(this);
								if (OpenedDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass78_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass78_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass78_0);
							}
							else if (Order.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_0 == null && !@class.gclass78_0.hedgePair_0.VirtualMode1 && (openMethod == OpenMethod.OPEN_2LEG || openMethod == OpenMethod.OPEN_2LEG_PENDING))
							{
								OpenSecondLeg(1, @class.gclass78_0, openWithMarket: false);
							}
							text = @class.gclass78_0.fxsession_1.SessionName;
						}
						else if (@class.gclass78_0.fxsession_0 == session && @class.gclass78_0.fxorder_2 != null && @class.gclass78_0.fxorder_2.ClientOrderId == Order.ClientOrderId)
						{
							GClass47 symbolByName3 = (@class.gclass78_0.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(@class.gclass78_0.string_7);
							@class.gclass78_0.string_9 = Order.ExchangeOrderId;
							@class.gclass78_0.dateTime_2 = now;
							@class.gclass78_0.double_8 = Order.FillPrice;
							@class.gclass78_0.int_3 = (int)(now - @class.gclass78_0.fxorder_2.CreationDate).TotalMilliseconds;
							if (@class.gclass78_0.hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints)
							{
								@class.gclass78_0.double_10 = Order.CalcSlippage(@class.gclass78_0.double_20, symbolByName3.double_1);
							}
							else
							{
								@class.gclass78_0.double_10 = Order.CalcSlippageInPercents(@class.gclass78_0.double_20);
							}
							@class.gclass78_0.fxorder_2 = Order;
							@class.gclass78_0.fxorder_2.Symbol = symbolByName3.Name;
							@class.gclass78_0.hedgePair_0.errorCounter1 = 0;
							if (closeMethod == CloseMethod.CLOSE_1LEG_PENDING)
							{
								@class.gclass78_0.double_0 = Order.Volume - @class.gclass78_0.double_23;
								@class.gclass78_0.double_1 = @class.gclass78_0.double_0 / @class.gclass78_0.hedgePair_0.GetLotRatio();
								@class.gclass78_0.fxorder_2.Volume = @class.gclass78_0.double_0;
							}
							@class.gclass78_0.double_22 = 0.0;
							@class.gclass78_0.double_23 = 0.0;
							string text2 = @class.gclass78_0.string_3;
							string text3 = @class.gclass78_0.string_3;
							if (Order.Volume < @class.gclass78_0.hedgePair_0.MinFillSize)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325016) + @class.gclass78_0.double_0.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass78_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325074));
								@class.gclass78_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
								@class.gclass78_0.method_7(this);
								if (OpenedDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass78_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass78_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass78_0);
							}
							else if (Order.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_3 == null && (!@class.gclass78_0.hedgePair_0.VirtualMode2 || (@class.gclass78_0.hedgePair_0.VirtualMode2 && @class.gclass78_0.fxsession_1 == FXSession1)) && (closeMethod == CloseMethod.CLOSE_1LEG || closeMethod == CloseMethod.CLOSE_1LEG_PENDING) && @class.gclass78_0.fxorder_3 == null && @class.gclass78_0.fxorder_1 != null)
							{
								Class602 class2 = new Class602();
								class2.class597_0 = @class;
								class2.int_0 = class2.class597_0.gclass78_0.hedgePair_0.orderMngOptSide1.CloseDelay * 1000;
								if (class2.int_0 > 0)
								{
									new Thread(class2.method_0).Start();
									Thread.Sleep(100);
								}
								else
								{
									CloseSecondLeg(2, class2.class597_0.gclass78_0);
								}
							}
							else if (@class.gclass78_0.hedgePair_0.VirtualMode2 && @class.gclass78_0.hedgePair_0.orderMngOptSide1.PartialCloseEnabled && @class.gclass78_0.fxorder_0 != null && Math.Abs(@class.gclass78_0.fxorder_0.Volume - Order.Volume) > 0.01)
							{
								GClass78 gClass = new GClass78(@class.gclass78_0);
								gClass.string_9 = Order.ExchangeOrderId;
								gClass.dateTime_2 = now;
								gClass.double_8 = Order.FillPrice;
								gClass.double_0 = Order.Volume;
								gClass.double_1 = gClass.double_0 / @class.gclass78_0.hedgePair_0.GetLotRatio();
								gClass.int_3 = (int)(now - @class.gclass78_0.fxorder_2.CreationDate).TotalMilliseconds;
								gClass.double_10 = Order.CalcSlippage(@class.gclass78_0.double_20, symbolByName3.double_1);
								gClass.fxorder_2 = Order;
								gClass.fxorder_2.Volume = gClass.double_0;
								gClass.fxorder_2.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
								gClass.fxorder_2.Status = ordStatus.FILLED;
								gClass.dealStatus_0 = DealStatus.CLOSED_DEAL;
								gClass.method_7(this);
								ClosedDeals.Add(gClass);
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325103) + gClass.string_12 + Class439.smethod_0(-435325121) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325179));
								@class.gclass78_0.int_5++;
								@class.gclass78_0.double_0 = @class.gclass78_0.double_0 - Order.Volume;
								@class.gclass78_0.fxorder_2 = null;
								@class.gclass78_0.fxorder_3 = null;
								@class.gclass78_0.double_1 = @class.gclass78_0.double_0 / @class.gclass78_0.hedgePair_0.GetLotRatio();
								@class.gclass78_0.fxorder_0.Volume = @class.gclass78_0.double_0;
								@class.gclass78_0.fxorder_1.Volume = @class.gclass78_0.double_0 / @class.gclass78_0.hedgePair_0.GetLotRatio();
								@class.gclass78_0.double_23 += Order.Volume;
								@class.gclass78_0.double_26 += Order.Volume;
								@class.gclass78_0.string_12 = @class.gclass78_0.string_12 + Class439.smethod_0(-435325185);
								@class.gclass78_0.fxorder_0.StopPrice = 0.0;
								@class.gclass78_0.fxorder_0.LimitPrice = 0.0;
								@class.gclass78_0.hedgePair_0.errorCounter1 = 0;
								if (Order.Comment.Contains(Class439.smethod_0(-435364007)))
								{
									@class.gclass78_0.fxorder_0.ExchangeOrderId = Order.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
									@class.gclass78_0.string_3 = Order.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
								}
							}
							if (Order.Comment.Contains(Class439.smethod_0(-435364007)))
							{
								text3 = Order.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
							}
							if (text2 != text3)
							{
								for (int i = 0; i < OpenedDeals.Count; i++)
								{
									if (OpenedDeals[i].hedgePair_0 == @class.gclass78_0.hedgePair_0 && OpenedDeals[i].fxorder_0 != null && !(OpenedDeals[i].fxorder_0.ExchangeOrderId != text2))
									{
										OpenedDeals[i].fxorder_0.ExchangeOrderId = text3;
										OpenedDeals[i].string_3 = text3;
									}
								}
							}
							text = @class.gclass78_0.fxsession_0.SessionName;
						}
						else if (@class.gclass78_0.fxsession_1 == session && @class.gclass78_0.fxorder_3 != null && @class.gclass78_0.fxorder_3.ClientOrderId == Order.ClientOrderId)
						{
							GClass47 symbolByName4 = (@class.gclass78_0.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(@class.gclass78_0.string_8);
							@class.gclass78_0.string_10 = Order.ExchangeOrderId;
							@class.gclass78_0.dateTime_3 = now;
							@class.gclass78_0.double_9 = Order.FillPrice;
							@class.gclass78_0.int_4 = (int)(now - @class.gclass78_0.fxorder_3.CreationDate).TotalMilliseconds;
							if (@class.gclass78_0.hedgePair_0.slippInputMethod == SlippageInputMethod.simPoints)
							{
								@class.gclass78_0.double_11 = Order.CalcSlippage(@class.gclass78_0.double_21, symbolByName4.double_1);
							}
							else
							{
								@class.gclass78_0.double_11 = Order.CalcSlippageInPercents(@class.gclass78_0.double_21);
							}
							@class.gclass78_0.fxorder_3 = Order;
							@class.gclass78_0.fxorder_3.Symbol = symbolByName4.Name;
							@class.gclass78_0.hedgePair_0.errorCounter2 = 0;
							if (closeMethod == CloseMethod.CLOSE_2LEG_PENDING)
							{
								@class.gclass78_0.double_1 = Order.Volume - @class.gclass78_0.double_23;
								@class.gclass78_0.double_0 = @class.gclass78_0.double_1 * @class.gclass78_0.hedgePair_0.GetLotRatio();
								@class.gclass78_0.fxorder_3.Volume = @class.gclass78_0.double_1;
							}
							@class.gclass78_0.double_22 = 0.0;
							@class.gclass78_0.double_23 = 0.0;
							string text4 = @class.gclass78_0.string_4;
							string text5 = @class.gclass78_0.string_4;
							if (Order.Volume < @class.gclass78_0.hedgePair_0.MinFillSize)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325016) + @class.gclass78_0.double_1.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325042) + @class.gclass78_0.hedgePair_0.MinFillSize.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435325074));
								@class.gclass78_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
								@class.gclass78_0.method_7(this);
								if (OpenedDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass78_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass78_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass78_0);
							}
							else if (Order.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_2 == null && (!@class.gclass78_0.hedgePair_0.VirtualMode1 || (@class.gclass78_0.hedgePair_0.VirtualMode1 && @class.gclass78_0.fxsession_0 == FXSession2)) && (closeMethod == CloseMethod.CLOSE_2LEG || closeMethod == CloseMethod.CLOSE_2LEG_PENDING) && @class.gclass78_0.fxorder_2 == null && @class.gclass78_0.fxorder_0 != null)
							{
								Class601 class3 = new Class601();
								class3.class597_0 = @class;
								class3.int_0 = class3.class597_0.gclass78_0.hedgePair_0.orderMngOptSide2.CloseDelay * 1000;
								if (class3.int_0 > 0)
								{
									new Thread(class3.method_0).Start();
									Thread.Sleep(100);
								}
								else
								{
									CloseSecondLeg(1, class3.class597_0.gclass78_0);
								}
							}
							else if (@class.gclass78_0.hedgePair_0.VirtualMode1 && @class.gclass78_0.hedgePair_0.orderMngOptSide2.PartialCloseEnabled && @class.gclass78_0.fxorder_1 != null && Math.Abs(@class.gclass78_0.fxorder_1.Volume - Order.Volume) > 0.01)
							{
								GClass78 gClass2 = new GClass78(@class.gclass78_0);
								gClass2.string_10 = Order.ExchangeOrderId;
								gClass2.dateTime_3 = now;
								gClass2.double_9 = Order.FillPrice;
								gClass2.double_1 = Order.Volume;
								gClass2.double_0 = gClass2.double_1 * @class.gclass78_0.hedgePair_0.GetLotRatio();
								gClass2.int_4 = (int)(now - @class.gclass78_0.fxorder_3.CreationDate).TotalMilliseconds;
								gClass2.double_11 = Order.CalcSlippage(@class.gclass78_0.double_21, symbolByName4.double_1);
								gClass2.fxorder_3 = Order;
								gClass2.fxorder_3.Volume = gClass2.double_1;
								gClass2.fxorder_3.ClientOrderId = Order.ClientOrderId + Class439.smethod_0(-435352104);
								gClass2.fxorder_3.Status = ordStatus.FILLED;
								gClass2.dealStatus_0 = DealStatus.CLOSED_DEAL;
								gClass2.method_7(this);
								ClosedDeals.Add(gClass2);
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325103) + gClass2.string_12 + Class439.smethod_0(-435325121) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325179));
								@class.gclass78_0.int_5++;
								@class.gclass78_0.double_1 = @class.gclass78_0.double_1 - Order.Volume;
								@class.gclass78_0.fxorder_3 = null;
								@class.gclass78_0.fxorder_2 = null;
								@class.gclass78_0.double_0 = @class.gclass78_0.double_1 * @class.gclass78_0.hedgePair_0.GetLotRatio();
								@class.gclass78_0.fxorder_1.Volume = @class.gclass78_0.double_1;
								@class.gclass78_0.fxorder_0.Volume = @class.gclass78_0.double_1 * @class.gclass78_0.hedgePair_0.GetLotRatio();
								@class.gclass78_0.double_23 += Order.Volume;
								@class.gclass78_0.double_27 += Order.Volume;
								@class.gclass78_0.string_12 = @class.gclass78_0.string_12 + Class439.smethod_0(-435325185);
								@class.gclass78_0.fxorder_1.StopPrice = 0.0;
								@class.gclass78_0.fxorder_1.LimitPrice = 0.0;
								@class.gclass78_0.hedgePair_0.errorCounter2 = 0;
								if (Order.Comment.Contains(Class439.smethod_0(-435364007)))
								{
									@class.gclass78_0.fxorder_1.ExchangeOrderId = Order.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
									@class.gclass78_0.string_4 = Order.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
								}
							}
							if (Order.Comment.Contains(Class439.smethod_0(-435364007)))
							{
								text5 = Order.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
							}
							if (text4 != text5)
							{
								for (int j = 0; j < OpenedDeals.Count; j++)
								{
									if (OpenedDeals[j].hedgePair_0 == @class.gclass78_0.hedgePair_0 && OpenedDeals[j].fxorder_1 != null && !(OpenedDeals[j].fxorder_1.ExchangeOrderId != text4))
									{
										OpenedDeals[j].fxorder_1.ExchangeOrderId = text5;
										OpenedDeals[j].string_4 = text5;
									}
								}
							}
							text = @class.gclass78_0.fxsession_1.SessionName;
						}
						WriteLog(Class439.smethod_0(-435325196) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325247) + @class.gclass78_0.string_7 + Class439.smethod_0(-435325217) + Order.ExchangeOrderId + Class439.smethod_0(-435325268) + Order.FillPrice.ToString(Class439.smethod_0(-435409531)) + Class439.smethod_0(-435325304) + text);
						if (session.quoteConnectionType != SessionType.MT4 && session.quoteConnectionType != SessionType.MT5)
						{
							Order.smethod_5(session, 1.0);
						}
						PnL += Order.Profit;
						if (PlaySoundOnOrder)
						{
							new Thread(Class599.class599_0.method_0).Start();
						}
						if (@class.gclass78_0.fxorder_0 != null && @class.gclass78_0.fxorder_0.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_1 != null && @class.gclass78_0.fxorder_1.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_2 == null && @class.gclass78_0.fxorder_3 == null && PendingDeals.IndexOf(@class.gclass78_0) >= 0)
						{
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325305));
							@class.gclass78_0.dealStatus_0 = DealStatus.OPENED_DEAL;
							@class.gclass78_0.method_6(this);
							lock (PendingDeals)
							{
								PendingDeals.Remove(@class.gclass78_0);
								PendingDeals.Updated = true;
							}
							@class.gclass78_0.bool_1 = false;
							OpenedDeals.Add(@class.gclass78_0);
							OpenedDeals.Updated = true;
							if (IsPendingOpenClose())
							{
								@class.gclass78_0.hedgePair_0.Lots1 -= Math.Min(@class.gclass78_0.double_0, @class.gclass78_0.double_1);
								@class.gclass78_0.hedgePair_0.Lots2 -= Math.Min(@class.gclass78_0.double_0, @class.gclass78_0.double_1);
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325291) + @class.gclass78_0.hedgePair_0.Lots1.ToString(Class439.smethod_0(-435352279)));
							}
							if (RandomClose)
							{
								@class.gclass78_0.dateTime_5 = DateTime.Now.AddSeconds(OrderLifeTime + new Random(Guid.NewGuid().GetHashCode()).Next(1, RandomCloseRange));
							}
						}
						else
						{
							if ((@class.gclass78_0.fxorder_0 != null && @class.gclass78_0.fxorder_0.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_1 != null && @class.gclass78_0.fxorder_1.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_2 != null && @class.gclass78_0.fxorder_2.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_3 != null && @class.gclass78_0.fxorder_3.Status == ordStatus.FILLED) || (@class.gclass78_0.fxorder_0 != null && @class.gclass78_0.fxorder_0.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_2 != null && @class.gclass78_0.fxorder_2.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_1 == null && @class.gclass78_0.fxorder_3 == null) || (@class.gclass78_0.fxorder_1 != null && @class.gclass78_0.fxorder_1.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_3 != null && @class.gclass78_0.fxorder_3.Status == ordStatus.FILLED && @class.gclass78_0.fxorder_0 == null && @class.gclass78_0.fxorder_2 == null))
							{
								@class.gclass78_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
								@class.gclass78_0.method_7(this);
								AddDealToSummary(@class.gclass78_0);
								@class.gclass78_0.method_6(this);
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435386737));
								@class.gclass78_0.hedgePair_0.lotsGenerated = false;
								if (OpenedDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass78_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass78_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass78_0);
								if (IsPendingOpenClose() && @class.gclass78_0.fxorder_2 != null && @class.gclass78_0.fxorder_3 != null)
								{
									@class.gclass78_0.hedgePair_0.Lots1 += Math.Min(@class.gclass78_0.double_0, @class.gclass78_0.double_1);
									@class.gclass78_0.hedgePair_0.Lots2 += Math.Min(@class.gclass78_0.double_0, @class.gclass78_0.double_1);
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325291) + @class.gclass78_0.hedgePair_0.Lots1.ToString(Class439.smethod_0(-435352279)));
								}
								if ((@class.gclass78_0.hedgePair_0.errorCounter1 > MaxErrors - 1 || @class.gclass78_0.hedgePair_0.errorCounter2 > MaxErrors - 1) && !@class.gclass78_0.hedgePair_0.Blocked)
								{
									int num4 = Math.Max(@class.gclass78_0.hedgePair_0.errorCounter1, @class.gclass78_0.hedgePair_0.errorCounter2);
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + string.Format(Class439.smethod_0(-435325365), num4));
									@class.gclass78_0.hedgePair_0.Blocked = true;
								}
								return true;
							}
							if (@class.gclass78_0.dealStatus_0 != DealStatus.CLOSED_DEAL && !@class.gclass78_0.method_3() && @class.gclass78_0.method_1(this) && @class.gclass78_0.hedgePair_0.errorCounter1 < 10 && @class.gclass78_0.hedgePair_0.errorCounter1 < 10)
							{
								if ((@class.gclass78_0.hedgePair_0.VirtualMode1 && @class.gclass78_0.fxsession_0 == FXSession1) || (@class.gclass78_0.hedgePair_0.VirtualMode2 && @class.gclass78_0.fxsession_1 == FXSession2))
								{
									@class.gclass78_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
									@class.gclass78_0.method_7(this);
									AddDealToSummary(@class.gclass78_0);
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass78_0.string_12 + Class439.smethod_0(-435386737));
									@class.gclass78_0.hedgePair_0.lotsGenerated = false;
									if (OpenedDeals.IndexOf(@class.gclass78_0) >= 0)
									{
										OpenedDeals.Remove(@class.gclass78_0);
										OpenedDeals.Updated = true;
									}
									if (PendingDeals.IndexOf(@class.gclass78_0) >= 0)
									{
										PendingDeals.Remove(@class.gclass78_0);
										PendingDeals.Updated = true;
									}
									RejectedDeals.Add(@class.gclass78_0);
									RejectedDeals.Updated = true;
								}
								else
								{
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325415));
									@class.gclass78_0.bool_0 = true;
									@class.gclass78_0.method_15(this);
								}
							}
						}
						@class.gclass78_0.hedgePair_0.LastTradeTime = now;
						break;
					case ordStatus.CANCELED:
					case ordStatus.REJECTED:
						if (openMethod != 0)
						{
							@class.gclass78_0.hedgePair_0.LastTradeTime = DateTime.Now.AddHours(-12.0);
						}
						@class.gclass78_0.double_22 = 0.0;
						@class.gclass78_0.double_23 = 0.0;
						if (@class.gclass78_0.fxsession_0 == session && @class.gclass78_0.fxorder_0 != null && @class.gclass78_0.fxorder_0.ClientOrderId == Order.ClientOrderId)
						{
							ordType num = @class.gclass78_0.fxorder_0.Type;
							@class.gclass78_0.fxorder_0 = null;
							if (openMethod == OpenMethod.OPEN_BOTH || openMethod == OpenMethod.OPEN_2LEG || openMethod == OpenMethod.TRAIL_2LEG || @class.gclass78_0.bool_0)
							{
								@class.gclass78_0.hedgePair_0.errorCounter1++;
								@class.gclass78_0.hedgePair_0.LastErrorTime = DateTime.Now;
							}
							text = @class.gclass78_0.fxsession_0.SessionName;
							if (num == ordType.LIMIT && SentMarketIfLimitFails1 && @class.gclass78_0.fxorder_1 != null && @class.gclass78_0.fxorder_0 == null && @class.gclass78_0.fxorder_2 == null && @class.gclass78_0.fxorder_3 == null)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435324420) + text);
								OpenSecondLeg(1, @class.gclass78_0, openWithMarket: true, Order.Volume);
							}
						}
						else if (@class.gclass78_0.fxsession_1 == session && @class.gclass78_0.fxorder_1 != null && @class.gclass78_0.fxorder_1.ClientOrderId == Order.ClientOrderId)
						{
							ordType num2 = @class.gclass78_0.fxorder_1.Type;
							@class.gclass78_0.fxorder_1 = null;
							if (openMethod == OpenMethod.OPEN_BOTH || openMethod == OpenMethod.OPEN_1LEG || openMethod == OpenMethod.TRAIL_1LEG || @class.gclass78_0.bool_0)
							{
								@class.gclass78_0.hedgePair_0.errorCounter2++;
								@class.gclass78_0.hedgePair_0.LastErrorTime = DateTime.Now;
							}
							text = @class.gclass78_0.fxsession_1.SessionName;
							if (num2 == ordType.LIMIT && SentMarketIfLimitFails2 && @class.gclass78_0.fxorder_0 != null && @class.gclass78_0.fxorder_1 == null && @class.gclass78_0.fxorder_2 == null && @class.gclass78_0.fxorder_3 == null)
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435324420) + text);
								OpenSecondLeg(2, @class.gclass78_0, openWithMarket: true, Order.Volume);
							}
						}
						else if (@class.gclass78_0.fxsession_0 == session && @class.gclass78_0.fxorder_2 != null && @class.gclass78_0.fxorder_2.ClientOrderId == Order.ClientOrderId)
						{
							@class.gclass78_0.fxorder_2 = null;
							if (closeMethod == CloseMethod.CLOSE_BOTH || closeMethod == CloseMethod.CLOSE_2LEG || @class.gclass78_0.bool_0)
							{
								@class.gclass78_0.hedgePair_0.errorCounter1++;
								@class.gclass78_0.hedgePair_0.LastErrorTime = DateTime.Now;
							}
							text = @class.gclass78_0.fxsession_0.SessionName;
						}
						else if (@class.gclass78_0.fxsession_1 == session && @class.gclass78_0.fxorder_3 != null && @class.gclass78_0.fxorder_3.ClientOrderId == Order.ClientOrderId)
						{
							@class.gclass78_0.fxorder_3 = null;
							if (closeMethod == CloseMethod.CLOSE_BOTH || closeMethod == CloseMethod.CLOSE_1LEG || @class.gclass78_0.bool_0)
							{
								@class.gclass78_0.hedgePair_0.errorCounter2++;
								@class.gclass78_0.hedgePair_0.LastErrorTime = DateTime.Now;
							}
							text = @class.gclass78_0.fxsession_1.SessionName;
						}
						WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435324511) + Order.ExchangeOrderId + Class439.smethod_0(-435356927) + Order.Status.ToString().ToLower() + Class439.smethod_0(-435325304) + text + Class439.smethod_0(-435324496) + Order.Comment);
						if (PlaySoundOnOrderRejected)
						{
							new Thread(Class599.class599_0.method_1).Start();
						}
						if (Order.Comment.Trim() == Class439.smethod_0(-435324540))
						{
							if (@class.gclass78_0.fxorder_0 != null && @class.gclass78_0.fxorder_2 == null && @class.gclass78_0.hedgePair_0.VirtualMode1)
							{
								@class.gclass78_0.fxorder_0 = null;
							}
							if (@class.gclass78_0.fxorder_1 != null && @class.gclass78_0.fxorder_3 == null && @class.gclass78_0.hedgePair_0.VirtualMode2)
							{
								@class.gclass78_0.fxorder_1 = null;
							}
							if (!@class.gclass78_0.method_3() && @class.gclass78_0.method_1(this))
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325415));
								@class.gclass78_0.bool_0 = true;
								@class.gclass78_0.method_15(this);
							}
							else
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324564));
								@class.gclass78_0.hedgePair_0.Blocked = true;
							}
							return true;
						}
						if (!Order.Comment.Trim().ToLower().Contains(Class439.smethod_0(-435410300)) && !Order.Comment.Trim().ToLower().Contains(Class439.smethod_0(-435375533)))
						{
							if (@class.gclass78_0.fxorder_0 == null && @class.gclass78_0.fxorder_1 == null)
							{
								@class.gclass78_0.dealStatus_0 = DealStatus.REJECTED_DEAL;
								lock (PendingDeals)
								{
									PendingDeals.Remove(@class.gclass78_0);
									PendingDeals.Updated = true;
								}
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435324885));
								RejectedDeals.Add(@class.gclass78_0);
								RejectedDeals.Updated = true;
								return true;
							}
							if (!@class.gclass78_0.method_3() && @class.gclass78_0.method_1(this) && !@class.gclass78_0.hedgePair_0.Blocked)
							{
								if ((@class.gclass78_0.hedgePair_0.VirtualMode1 && @class.gclass78_0.fxorder_1 == null) || (@class.gclass78_0.hedgePair_0.VirtualMode2 && @class.gclass78_0.fxorder_0 == null))
								{
									@class.gclass78_0.dealStatus_0 = DealStatus.CLOSED_DEAL;
									@class.gclass78_0.method_7(this);
									AddDealToSummary(@class.gclass78_0);
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass78_0.string_12 + Class439.smethod_0(-435386737));
									@class.gclass78_0.hedgePair_0.lotsGenerated = false;
									if (OpenedDeals.IndexOf(@class.gclass78_0) >= 0)
									{
										OpenedDeals.Remove(@class.gclass78_0);
										OpenedDeals.Updated = true;
									}
									if (PendingDeals.IndexOf(@class.gclass78_0) >= 0)
									{
										PendingDeals.Remove(@class.gclass78_0);
										PendingDeals.Updated = true;
									}
									RejectedDeals.Add(@class.gclass78_0);
									RejectedDeals.Updated = true;
								}
								else
								{
									WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325415));
									@class.gclass78_0.bool_0 = true;
									@class.gclass78_0.method_15(this);
								}
							}
							if ((@class.gclass78_0.hedgePair_0.errorCounter1 > MaxErrors - 1 || @class.gclass78_0.hedgePair_0.errorCounter2 > MaxErrors - 1) && !@class.gclass78_0.hedgePair_0.Blocked)
							{
								int num3 = Math.Max(@class.gclass78_0.hedgePair_0.errorCounter1, @class.gclass78_0.hedgePair_0.errorCounter2);
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + string.Format(Class439.smethod_0(-435325365), num3));
								@class.gclass78_0.hedgePair_0.Blocked = true;
							}
							break;
						}
						if ((@class.gclass78_0.fxsession_0.TradeSession == session && @class.gclass78_0.fxorder_0 != null && @class.gclass78_0.fxorder_2 == null && @class.gclass78_0.fxorder_3 == null && @class.gclass78_0.hedgePair_0.VirtualMode2) || (@class.gclass78_0.fxsession_1.TradeSession == session && @class.gclass78_0.fxorder_1 != null && @class.gclass78_0.fxorder_2 == null && @class.gclass78_0.fxorder_3 == null && @class.gclass78_0.hedgePair_0.VirtualMode1))
						{
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324734) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324715));
							@class.gclass78_0.hedgePair_0.Blocked = true;
							return true;
						}
						if (!@class.gclass78_0.method_3() && @class.gclass78_0.method_1(this))
						{
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass78_0.string_12 + Class439.smethod_0(-435325415));
							@class.gclass78_0.bool_0 = true;
							@class.gclass78_0.method_15(this);
							if (@class.gclass78_0.method_2())
							{
								WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435325385) + @class.gclass78_0.string_12 + Class439.smethod_0(-435386737));
								@class.gclass78_0.hedgePair_0.lotsGenerated = false;
								if (OpenedDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									OpenedDeals.Remove(@class.gclass78_0);
									OpenedDeals.Updated = true;
								}
								if (PendingDeals.IndexOf(@class.gclass78_0) >= 0)
								{
									PendingDeals.Remove(@class.gclass78_0);
									PendingDeals.Updated = true;
								}
								ClosedDeals.Add(@class.gclass78_0);
							}
							return true;
						}
						WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435324773));
						@class.gclass78_0.hedgePair_0.Blocked = true;
						lock (PendingDeals)
						{
							if (PendingDeals.IndexOf(@class.gclass78_0) != 0)
							{
								@class.gclass78_0.dealStatus_0 = DealStatus.REJECTED_DEAL;
								PendingDeals.Remove(@class.gclass78_0);
								PendingDeals.Updated = true;
								RejectedDeals.Add(@class.gclass78_0);
								RejectedDeals.Updated = true;
							}
						}
						return true;
					case ordStatus.CANCEL_REJECTED:
						if (@class.gclass78_0.fxsession_0 == session && @class.gclass78_0.fxorder_0 != null && @class.gclass78_0.fxorder_0.ClientOrderId == Order.ClientOrderId && openMethod == OpenMethod.OPEN_1LEG_PENDING)
						{
							@class.gclass78_0.fxorder_0.CancelationRequested = false;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass78_0.fxsession_0.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435324922));
						}
						if (@class.gclass78_0.fxsession_1 == session && @class.gclass78_0.fxorder_1 != null && @class.gclass78_0.fxorder_1.ClientOrderId == Order.ClientOrderId && openMethod == OpenMethod.OPEN_2LEG_PENDING)
						{
							@class.gclass78_0.fxorder_1.CancelationRequested = false;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass78_0.fxsession_1.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435324922));
						}
						if (@class.gclass78_0.fxsession_0 == session && @class.gclass78_0.fxorder_2 != null && @class.gclass78_0.fxorder_2.ClientOrderId == Order.ClientOrderId && closeMethod == CloseMethod.CLOSE_1LEG_PENDING)
						{
							@class.gclass78_0.fxorder_2.CancelationRequested = false;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass78_0.fxsession_0.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435324922));
						}
						if (@class.gclass78_0.fxsession_1 == session && @class.gclass78_0.fxorder_3 != null && @class.gclass78_0.fxorder_3.ClientOrderId == Order.ClientOrderId && closeMethod == CloseMethod.CLOSE_2LEG_PENDING)
						{
							@class.gclass78_0.fxorder_3.CancelationRequested = false;
							WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + @class.gclass78_0.fxsession_1.SessionName + Class439.smethod_0(-435324865) + Order.ExchangeOrderId + Class439.smethod_0(-435324922));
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

	private void method_5()
	{
		while (status != StrategyStatus.Stopped)
		{
			try
			{
				GClass77 result;
				while (concurrentQueue_0.TryDequeue(out result))
				{
					method_6(result.fxsession_0, result.gclass47_0);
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
			for (int i = 0; i < PairsList.Count; i++)
			{
				Class598 @class = new Class598();
				@class.hybridHedgeStrategy_0 = this;
				@class.hedgePair_0 = PairsList[i];
				try
				{
					if (@class.hedgePair_0.sRecorder.Enabled && @class.hedgePair_0.sRecorder.Records.Count > 0 && (DateTime.Now - @class.hedgePair_0.sRecorder.LastSaveTime).TotalSeconds > (double)@class.hedgePair_0.sRecorder.FlushInterval)
					{
						new Thread(@class.method_0).Start();
					}
				}
				catch (Exception ex2)
				{
					WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435324224) + ex2.Message);
				}
			}
		}
	}

	private void method_6(FXSession fxsession_0, GClass47 gclass47_0)
	{
		fxsession_0.LastTickTime = DateTime.Now;
		if (fxsession_0 != FastSession)
		{
			lock (OpenedDealsObject)
			{
				for (int i = 0; i < OpenedDeals.Count; i++)
				{
					GClass78 gClass = OpenedDeals[i];
					if (gClass.dealStatus_0 == DealStatus.OPENED_DEAL && ((gClass.fxsession_0 == fxsession_0 && gClass.string_7 == gclass47_0.Name && !IgnoreTriggers1) || (gClass.fxsession_1 == fxsession_0 && gClass.string_8 == gclass47_0.Name && !IgnoreTriggers2)))
					{
						CheckDealForClose(gClass);
						CheckDealForCancel(gClass);
					}
				}
			}
		}
		if (fxsession_0 != FastSession)
		{
			lock (PendingDeals)
			{
				for (int j = 0; j < PendingDeals.Count; j++)
				{
					GClass78 gClass2 = PendingDeals[j];
					if (gClass2.dealStatus_0 == DealStatus.PENDING_DEAL)
					{
						if (gClass2.fxsession_0 == fxsession_0 && gClass2.string_7 == gclass47_0.Name && openMethod == OpenMethod.TRAIL_1LEG)
						{
							TrailPendingDeal(gClass2, 1);
						}
						if (gClass2.fxsession_1 == fxsession_0 && gClass2.string_8 == gclass47_0.Name && openMethod == OpenMethod.TRAIL_2LEG)
						{
							TrailPendingDeal(gClass2, 2);
						}
					}
				}
			}
		}
		if (fxsession_0 != FastSession)
		{
			lock (PendingDeals)
			{
				for (int k = 0; k < PendingDeals.Count; k++)
				{
					GClass78 gClass3 = PendingDeals[k];
					if (gClass3.dealStatus_0 == DealStatus.PENDING_DEAL && ((gClass3.fxsession_0 == fxsession_0 && gClass3.string_7 == gclass47_0.Name && !IgnoreTriggers1) || (gClass3.fxsession_1 == fxsession_0 && gClass3.string_8 == gclass47_0.Name && !IgnoreTriggers2)))
					{
						CheckDealForCancel(gClass3);
					}
				}
			}
		}
		for (int l = 0; l < PairsList.Count; l++)
		{
			HedgePair hedgePair = PairsList[l];
			if (hedgePair.RecalcOffsets)
			{
				DateTime dateTime = hedgePair.LastOffsetCalculationTime.AddMinutes(OffsetCalcPeriod).AddSeconds(-OffsetCalcInterval);
				if (DateTime.Now > dateTime && !hedgePair.Recalculating)
				{
					if (FXSession1 == fxsession_0 && hedgePair.SymbolNameOn1 == gclass47_0.Name)
					{
						hedgePair.Ticks1.Add(new FXTick(gclass47_0.double_4, gclass47_0.double_5));
					}
					if (FXSession2 == fxsession_0 && hedgePair.SymbolNameOn2 == gclass47_0.Name)
					{
						hedgePair.Ticks2.Add(new FXTick(gclass47_0.double_4, gclass47_0.double_5));
					}
				}
			}
			if ((FXSession1 != fxsession_0 || !(hedgePair.SymbolNameOn1 == gclass47_0.Name) || IgnoreTriggers1) && (FXSession2 != fxsession_0 || !(hedgePair.SymbolNameOn2 == gclass47_0.Name) || IgnoreTriggers2) && (FastSession != fxsession_0 || !(hedgePair.FastSymbolName == gclass47_0.Name)))
			{
				continue;
			}
			if (VolumeLimit1 > 0.0 || VolumeLimit2 > 0.0)
			{
				DealRecordsList dealRecordsList = new DealRecordsList();
				double num = 0.0;
				double num2 = 0.0;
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
				for (int m = 0; m < dealRecordsList.Count; m++)
				{
					GClass78 gClass4 = dealRecordsList[m];
					if (gClass4 != null)
					{
						num += gClass4.double_0;
						num2 += gClass4.double_1;
					}
				}
				if ((VolumeLimit1 > 0.0 && num >= VolumeLimit1) || (VolumeLimit2 > 0.0 && num2 >= VolumeLimit2))
				{
					continue;
				}
			}
			if (lockEmulatorEnabled)
			{
				if (FastSession == fxsession_0)
				{
					CheckPairForOpenFromFast(hedgePair);
				}
			}
			else
			{
				lock (hedgePair.LockObject)
				{
					CheckPairForOpen(hedgePair);
				}
			}
		}
		for (int n = 0; n < PairsList.Count; n++)
		{
			HedgePair hedgePair2 = PairsList[n];
			if (((FXSession1 != fxsession_0 || !(hedgePair2.SymbolNameOn1 == gclass47_0.Name)) && (FXSession2 != fxsession_0 || !(hedgePair2.SymbolNameOn2 == gclass47_0.Name))) || !hedgePair2.sRecorder.Enabled || ((hedgePair2.sRecorder.Trigger != 0 || FXSession1 != fxsession_0) && (hedgePair2.sRecorder.Trigger != 1 || FXSession2 != fxsession_0) && hedgePair2.sRecorder.Trigger != 2 && (hedgePair2.sRecorder.Trigger != 3 || (DateTime.Now - hedgePair2.sRecorder.LastRecordTime).Seconds < hedgePair2.sRecorder.OffsetInterval)))
			{
				continue;
			}
			lock (hedgePair2.LockObject)
			{
				if (hedgePair2.sRecorder.Enabled)
				{
					hedgePair2.AddStatRecord(this);
				}
			}
		}
		for (int num3 = 0; num3 < PairsList.Count; num3++)
		{
			HedgePair hedgePair3 = PairsList[num3];
			if (FXSession1 == fxsession_0 && hedgePair3.SymbolNameOn1 == gclass47_0.Name)
			{
				hedgePair3.spreads1.AddRecord(gclass47_0.double_5 - gclass47_0.double_4);
			}
			if (FXSession2 == fxsession_0 && hedgePair3.SymbolNameOn2 == gclass47_0.Name)
			{
				hedgePair3.spreads2.AddRecord(gclass47_0.double_5 - gclass47_0.double_4);
			}
		}
	}

	public void ProcessTick(FXSession session, GClass47 Symbol)
	{
		if (session == FXSession1 || session == FXSession2 || session == FastSession)
		{
			GClass77 item = new GClass77(session, Symbol);
			concurrentQueue_0.Enqueue(item);
		}
	}

	public bool OpenNewDeal(HedgePair hedgingPair, GClass47 Symbol1, GClass47 Symbol2, int TrendDirection1, int TrendDirection2, double LotSize1, double LotSize2, double Slippage1, double Slippage2, double Ask1, double Bid1, double Ask2, double Bid2, double spread1, double spread2, double curr_diff, int Level, bool SendOrders)
	{
		GClass78 gClass = new GClass78(hedgingPair);
		gClass.string_1 = FXSession1Name;
		gClass.string_2 = FXSession2Name;
		gClass.fxsession_0 = FXSession1;
		gClass.fxsession_1 = FXSession2;
		gClass.string_7 = hedgingPair.SymbolNameOn1;
		gClass.string_8 = hedgingPair.SymbolNameOn2;
		gClass.dateTime_0 = DateTime.Now;
		gClass.dateTime_1 = DateTime.Now;
		gClass.double_6 = spread1;
		gClass.double_7 = spread2;
		gClass.double_14 = curr_diff;
		gClass.double_16 = hedgingPair.Offset;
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
		gClass.double_0 = LotSize1;
		gClass.double_1 = LotSize2;
		if (hedgingPair.EmulatorMode)
		{
			int diff = (int)(Math.Abs(gClass.double_18 - gClass.double_19) / Math.Min(Symbol1.double_1, Symbol2.double_1));
			double res_slip = 0.0;
			double res_time = 0.0;
			double res_slip2 = 0.0;
			double res_time2 = 0.0;
			HedgePair.EmulateSlippageAndExecTime(diff, ref res_slip, ref res_time);
			HedgePair.EmulateSlippageAndExecTime(diff, ref res_slip2, ref res_time2);
			int num = hedgingPair.EmulatorSlippageOpenOn1;
			int num2 = hedgingPair.EmulatorSlippageOpenOn2;
			string exchangeOrderId = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			string exchangeOrderId2 = Class439.smethod_0(-435352283) + new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000000);
			if (emulateSlippage)
			{
				num = (int)res_slip;
				gClass.int_1 = (int)res_time;
				num2 = (int)res_slip2;
				gClass.int_2 = (int)res_time2;
				exchangeOrderId = Guid.NewGuid().ToString().Replace(Class439.smethod_0(-435405027), string.Empty);
				exchangeOrderId2 = Guid.NewGuid().ToString().Replace(Class439.smethod_0(-435405027), string.Empty);
			}
			FXOrder fXOrder = new FXOrder();
			fXOrder.Symbol = hedgingPair.SymbolNameOn1;
			fXOrder.Volume = LotSize1;
			fXOrder.RequestedPrice = gClass.double_18;
			fXOrder.ExchangeOrderId = exchangeOrderId;
			fXOrder.Status = ordStatus.FILLED;
			if (TrendDirection1 == 0)
			{
				fXOrder.Side = ordSide.BUY;
				fXOrder.FillPrice = fXOrder.RequestedPrice + (double)num * Math.Min(Symbol1.double_1, Symbol2.double_1);
			}
			else
			{
				fXOrder.Side = ordSide.SELL;
				fXOrder.FillPrice = fXOrder.RequestedPrice - (double)num * Math.Min(Symbol1.double_1, Symbol2.double_1);
			}
			fXOrder.Comment = hedgingPair.Comment1;
			fXOrder.Magic = hedgingPair.MagicNumber1;
			fXOrder.CreationDate = DateTime.Now;
			gClass.fxorder_0 = fXOrder;
			gClass.double_2 = fXOrder.FillPrice;
			gClass.string_3 = fXOrder.ExchangeOrderId;
			gClass.dateTime_0 = DateTime.Now;
			gClass.double_4 = num;
			FXOrder fXOrder2 = new FXOrder();
			fXOrder2.Symbol = hedgingPair.SymbolNameOn2;
			fXOrder2.Volume = LotSize2;
			fXOrder2.RequestedPrice = gClass.double_19;
			fXOrder2.Status = ordStatus.FILLED;
			fXOrder2.ExchangeOrderId = exchangeOrderId2;
			if (TrendDirection2 == 0)
			{
				fXOrder2.Side = ordSide.BUY;
				fXOrder2.FillPrice = fXOrder2.RequestedPrice + (double)num2 * Math.Min(Symbol1.double_1, Symbol2.double_1);
			}
			else
			{
				fXOrder2.Side = ordSide.SELL;
				fXOrder2.FillPrice = fXOrder2.RequestedPrice - (double)num2 * Math.Min(Symbol1.double_1, Symbol2.double_1);
			}
			fXOrder2.Comment = hedgingPair.Comment2;
			fXOrder2.Magic = hedgingPair.MagicNumber2;
			fXOrder2.CreationDate = DateTime.Now;
			gClass.fxorder_1 = fXOrder2;
			gClass.double_3 = fXOrder2.FillPrice;
			gClass.string_4 = fXOrder2.ExchangeOrderId;
			gClass.dateTime_1 = DateTime.Now;
			gClass.double_5 = num2;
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
			fXOrder3.Symbol = hedgingPair.SymbolNameOn1;
			fXOrder3.Volume = LotSize1;
			gClass.double_24 = LotSize1;
			fXOrder3.RequestedPrice = gClass.double_18;
			fXOrder3.ExchangeOrderId = exchangeOrderId3;
			fXOrder3.Status = ordStatus.FILLED;
			if (TrendDirection1 == 0)
			{
				fXOrder3.Side = ordSide.BUY;
				fXOrder3.FillPrice = fXOrder3.RequestedPrice + hedgingPair.SlippageOpen1 * Math.Min(Symbol1.double_1, Symbol2.double_1);
			}
			else
			{
				fXOrder3.Side = ordSide.SELL;
				fXOrder3.FillPrice = fXOrder3.RequestedPrice - hedgingPair.SlippageOpen1 * Math.Min(Symbol1.double_1, Symbol2.double_1);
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
			fXOrder4.Symbol = hedgingPair.SymbolNameOn2;
			fXOrder4.Volume = LotSize2;
			gClass.double_25 = LotSize2;
			fXOrder4.RequestedPrice = gClass.double_19;
			fXOrder4.Status = ordStatus.FILLED;
			fXOrder4.ExchangeOrderId = exchangeOrderId4;
			if (TrendDirection2 == 0)
			{
				fXOrder4.Side = ordSide.BUY;
				fXOrder4.FillPrice = fXOrder4.RequestedPrice + hedgingPair.SlippageOpen2 * Math.Min(Symbol1.double_1, Symbol2.double_1);
			}
			else
			{
				fXOrder4.Side = ordSide.SELL;
				fXOrder4.FillPrice = fXOrder4.RequestedPrice - hedgingPair.SlippageOpen2 * Math.Min(Symbol1.double_1, Symbol2.double_1);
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
		if ((openMethod == OpenMethod.OPEN_BOTH || openMethod == OpenMethod.OPEN_1LEG || openMethod == OpenMethod.TRAIL_1LEG) && !hedgingPair.VirtualMode1)
		{
			FXOrder fXOrder5 = new FXOrder();
			fXOrder5.Symbol = hedgingPair.SymbolNameOn1;
			fXOrder5.Volume = LotSize1;
			if (TrendDirection1 == 0)
			{
				fXOrder5.Side = ordSide.BUY;
			}
			else
			{
				fXOrder5.Side = ordSide.SELL;
			}
			double num3 = Slippage1 * Symbol1.double_1;
			if (FXSession1.quoteConnectionType == SessionType.MT4)
			{
				num3 = 0.0;
			}
			fXOrder5.RequestedPrice = gClass.double_18;
			if (fXOrder5.Side == ordSide.BUY)
			{
				fXOrder5.LimitPrice = ((hedgingPair.slippInputMethod == SlippageInputMethod.simPoints) ? (gClass.double_18 + num3) : (gClass.double_18 + gClass.double_18 * Slippage1 / 100.0));
			}
			else
			{
				fXOrder5.LimitPrice = ((hedgingPair.slippInputMethod == SlippageInputMethod.simPoints) ? (gClass.double_18 - num3) : (gClass.double_18 - gClass.double_18 * Slippage1 / 100.0));
			}
			if (OpenWithLimitOrders1)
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
			if (SendOrders && !(FXSession1.TradeSession as GInterface0).SendOrder(fXOrder5))
			{
				WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435364357) + FXSession1Name + Class439.smethod_0(-435352316));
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
			fXOrder6.Symbol = hedgingPair.SymbolNameOn2;
			fXOrder6.Volume = LotSize2;
			if (TrendDirection2 == 0)
			{
				fXOrder6.Side = ordSide.BUY;
			}
			else
			{
				fXOrder6.Side = ordSide.SELL;
			}
			double num4 = Slippage2 * Symbol2.double_1;
			if (FXSession2.quoteConnectionType == SessionType.MT4)
			{
				num4 = 0.0;
			}
			fXOrder6.RequestedPrice = gClass.double_19;
			if (fXOrder6.Side == ordSide.BUY)
			{
				fXOrder6.LimitPrice = ((hedgingPair.slippInputMethod == SlippageInputMethod.simPoints) ? (gClass.double_19 + num4) : (gClass.double_19 + gClass.double_19 * Slippage2 / 100.0));
			}
			else
			{
				fXOrder6.LimitPrice = ((hedgingPair.slippInputMethod == SlippageInputMethod.simPoints) ? (gClass.double_19 - num4) : (gClass.double_19 - gClass.double_19 * Slippage2 / 100.0));
			}
			if (OpenWithLimitOrders2)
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
			if (SendOrders && !(FXSession2.TradeSession as GInterface0).SendOrder(fXOrder6))
			{
				WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435364357) + FXSession2Name + Class439.smethod_0(-435352316));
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
			fXOrder7.Symbol = hedgingPair.SymbolNameOn1;
			fXOrder7.Volume = LotSize1;
			if (TrendDirection1 == 0)
			{
				fXOrder7.Side = ordSide.BUY;
			}
			else
			{
				fXOrder7.Side = ordSide.SELL;
			}
			double num5 = (double)hedgingPair.PendingStep * Symbol1.double_1;
			if (spread1 <= (double)hedgingPair.PendingSpread)
			{
				num5 = 0.0;
			}
			fXOrder7.Type = ordType.LIMIT;
			fXOrder7.TimeInForce = ordTimeInForce.GTC;
			if (fXOrder7.Side == ordSide.BUY)
			{
				fXOrder7.LimitPrice = Bid1 + num5;
			}
			else
			{
				fXOrder7.LimitPrice = Ask1 - num5;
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
			if (!(FXSession1.TradeSession as GInterface0).SendOrder(fXOrder7))
			{
				WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435364357) + FXSession1Name + Class439.smethod_0(-435352316));
				gClass.fxorder_0 = null;
				PendingDeals.Remove(gClass);
				PendingDeals.Updated = true;
				return false;
			}
		}
		if (openMethod == OpenMethod.OPEN_2LEG_PENDING)
		{
			FXOrder fXOrder8 = new FXOrder();
			fXOrder8.Symbol = hedgingPair.SymbolNameOn2;
			fXOrder8.Volume = LotSize2;
			if (TrendDirection2 == 0)
			{
				fXOrder8.Side = ordSide.BUY;
			}
			else
			{
				fXOrder8.Side = ordSide.SELL;
			}
			double num6 = (double)hedgingPair.PendingStep * Symbol2.double_1;
			if (spread2 <= (double)hedgingPair.PendingSpread)
			{
				num6 = 0.0;
			}
			fXOrder8.Type = ordType.LIMIT;
			fXOrder8.TimeInForce = ordTimeInForce.GTC;
			if (fXOrder8.Side == ordSide.BUY)
			{
				fXOrder8.LimitPrice = Bid2 + num6;
			}
			else
			{
				fXOrder8.LimitPrice = Ask2 - num6;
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
			if (!(FXSession2.TradeSession as GInterface0).SendOrder(fXOrder8))
			{
				WriteLog(Class439.smethod_0(-435373624) + hedgingPair.PairLabel + Class439.smethod_0(-435364357) + FXSession2Name + Class439.smethod_0(-435352316));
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

	public bool CheckPairForOpen(HedgePair hedgingPair)
	{
		Class596 @class = new Class596();
		@class.hedgePair_0 = hedgingPair;
		try
		{
			if (!@class.hedgePair_0.Enabled)
			{
				return false;
			}
			if ((FXSession1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (FXSession2.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (FXSession1.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED && (FXSession2.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
			{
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
						GClass78 gClass = PendingDeals[num2];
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
							GClass78 gClass2 = dealRecordsList[j];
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
							GClass78 gClass3 = dealRecordsList2[k];
							if (gClass3.hedgePair_0 == @class.hedgePair_0 && gClass3.method_17())
							{
								return false;
							}
						}
					}
					if (!IsTradingPeriod(TimeToStartTrade, TimeToStopTrade))
					{
						return false;
					}
					@class.gclass47_0 = (FXSession1.QuotesSession as GInterface0).GetSymbolByName(@class.hedgePair_0.SymbolNameOn1);
					GClass47 symbolByName = (FXSession2.QuotesSession as GInterface0).GetSymbolByName(@class.hedgePair_0.SymbolNameOn2);
					if (@class.gclass47_0 != null && symbolByName != null)
					{
						if (!(@class.gclass47_0.double_4 < 1E-10) && !(@class.gclass47_0.double_5 < 1E-10) && !(symbolByName.double_4 < 1E-10) && symbolByName.double_5 >= 1E-10)
						{
							if (IsPendingOpenClose() && (@class.hedgePair_0.Lots1 <= @class.hedgePair_0.MinFillSize || @class.hedgePair_0.Lots2 <= @class.hedgePair_0.MinFillSize))
							{
								return false;
							}
							if (@class.hedgePair_0.RecalcOffsets && !@class.hedgePair_0.offsetsRecalculated)
							{
								return false;
							}
							if (@class.hedgePair_0.Blocked)
							{
								return false;
							}
							double double_ = @class.gclass47_0.double_4;
							double double_2 = @class.gclass47_0.double_5;
							double double_3 = symbolByName.double_4;
							double double_4 = symbolByName.double_5;
							if ((@class.hedgePair_0.errorCounter1 > 0 || @class.hedgePair_0.errorCounter2 > 0) && (DateTime.Now - @class.hedgePair_0.LastErrorTime).TotalSeconds < 20.0)
							{
								return false;
							}
							double num4 = @class.hedgePair_0.DiffToOpen;
							bool flag = false;
							if (@class.hedgePair_0.lstOpenCloseEntry.Count > 0)
							{
								foreach (TOpenCloseEntry item in @class.hedgePair_0.lstOpenCloseEntry)
								{
									TimeSpan timeSpan = new TimeSpan(0, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
									TimeSpan timeSpan2 = new TimeSpan(0, item.StartHour, 0, 0);
									TimeSpan timeSpan3 = new TimeSpan(0, item.EndHour, 0, 0);
									if (timeSpan3 < timeSpan2 && (timeSpan >= timeSpan2 || timeSpan <= timeSpan3))
									{
										num4 = item.OpenDiff;
										flag = true;
									}
									if (timeSpan3 >= timeSpan2 && timeSpan >= timeSpan2 && timeSpan < timeSpan3)
									{
										num4 = item.OpenDiff;
										flag = true;
									}
								}
							}
							double num5 = @class.hedgePair_0.Offset * Math.Min(@class.gclass47_0.double_1, symbolByName.double_1);
							double num6 = num4 * Math.Min(@class.gclass47_0.double_1, symbolByName.double_1);
							double num7 = (double_2 - double_) / Math.Min(@class.gclass47_0.double_1, symbolByName.double_1);
							double num8 = (double_4 - double_3) / Math.Min(@class.gclass47_0.double_1, symbolByName.double_1);
							double num9 = 0.0;
							double num10 = 0.0;
							if (@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimPoints)
							{
								@class.hedgePair_0.CurrDiff1 = (double_ - double_4 - num5) / Math.Min(@class.gclass47_0.double_1, symbolByName.double_1);
								@class.hedgePair_0.CurrDiff2 = (double_3 - double_2 + num5) / Math.Min(@class.gclass47_0.double_1, symbolByName.double_1);
								num9 = double_ - double_4 - num5;
								num10 = double_3 - double_2 + num5;
								num6 = num4 * Math.Min(@class.gclass47_0.double_1, symbolByName.double_1);
							}
							if (@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimCurrency)
							{
								@class.hedgePair_0.CurrDiff1 = double_ * @class.hedgePair_0.Lots1 - 0.01 * double_ * @class.hedgePair_0.Lots1 * @class.hedgePair_0.TradeComission1 - double_4 * @class.hedgePair_0.Lots2 - 0.01 * double_4 * @class.hedgePair_0.Lots2 * @class.hedgePair_0.TradeComission2;
								@class.hedgePair_0.CurrDiff2 = double_3 * @class.hedgePair_0.Lots2 - 0.01 * double_3 * @class.hedgePair_0.Lots2 * @class.hedgePair_0.TradeComission2 - double_2 * @class.hedgePair_0.Lots1 - 0.01 * double_2 * @class.hedgePair_0.Lots1 * @class.hedgePair_0.TradeComission1;
								num9 = @class.hedgePair_0.CurrDiff1;
								num10 = @class.hedgePair_0.CurrDiff2;
								num6 = num4;
							}
							if (@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimPercents)
							{
								@class.hedgePair_0.CurrDiff1 = 100.0 * (double_ - double_4 - num5) / Math.Max(double_, double_4);
								@class.hedgePair_0.CurrDiff2 = 100.0 * (double_3 - double_2 + num5) / Math.Max(double_3, double_2);
								num9 = @class.hedgePair_0.CurrDiff1;
								num10 = @class.hedgePair_0.CurrDiff2;
								num6 = num4;
							}
							@class.hedgePair_0.CurrSpread1 = num7;
							@class.hedgePair_0.CurrSpread2 = num8;
							if (num7 < 0.0)
							{
								return false;
							}
							if (num8 < 0.0)
							{
								return false;
							}
							if (@class.hedgePair_0.MaxSpread1 > 0.0 && num7 >= @class.hedgePair_0.MaxSpread1)
							{
								return false;
							}
							if (@class.hedgePair_0.MaxSpread2 > 0.0 && num8 >= @class.hedgePair_0.MaxSpread2)
							{
								return false;
							}
							if (@class.hedgePair_0.MinSpread1 > 0.0 && num7 <= @class.hedgePair_0.MinSpread1)
							{
								return false;
							}
							if (@class.hedgePair_0.MinSpread2 > 0.0 && num8 <= @class.hedgePair_0.MinSpread2)
							{
								return false;
							}
							if (@class.hedgePair_0.MaxOffsetDeviationOpen != 0.0 && @class.hedgePair_0.DiffToOpen != 0.0 && Math.Abs(@class.hedgePair_0.OffsetDeviation / @class.hedgePair_0.DiffToOpen) * 100.0 > @class.hedgePair_0.MaxOffsetDeviationOpen)
							{
								return false;
							}
							if (@class.hedgePair_0.CurrDiff1 > @class.hedgePair_0.MaxDiff1)
							{
								@class.hedgePair_0.MaxDiff1 = @class.hedgePair_0.CurrDiff1;
							}
							if (@class.hedgePair_0.CurrDiff2 > @class.hedgePair_0.MaxDiff2)
							{
								@class.hedgePair_0.MaxDiff2 = @class.hedgePair_0.CurrDiff2;
							}
							if (Math.Abs(@class.hedgePair_0.MaxDiffToOpen) > 1E-10 && @class.hedgePair_0.CurrDiff1 >= @class.hedgePair_0.MaxDiffToOpen)
							{
								return false;
							}
							if (Math.Abs(@class.hedgePair_0.MaxDiffToOpen) > 1E-10 && @class.hedgePair_0.CurrDiff2 >= @class.hedgePair_0.MaxDiffToOpen)
							{
								return false;
							}
							if (UseNewsFilter)
							{
								if (NewsAction == 0 && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolNameOn1) && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolNameOn2))
								{
									return false;
								}
								if (NewsAction == 1 && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolNameOn1) && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolNameOn2))
								{
									return false;
								}
							}
							if (FXSession1.AllowedTradeInterval > 0 && (DateTime.Now - (FXSession1.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)FXSession1.AllowedTradeInterval)
							{
								return false;
							}
							if (FXSession2.AllowedTradeInterval > 0 && (DateTime.Now - (FXSession2.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)FXSession2.AllowedTradeInterval)
							{
								return false;
							}
							if (!(FXSession1.TradeSession as GInterface0).ProcessingOrder && !(FXSession2.TradeSession as GInterface0).ProcessingOrder)
							{
								if (!enabled)
								{
									return false;
								}
								if (TradePause > 0)
								{
									for (int l = 0; l < PairsList.Count; l++)
									{
										HedgePair hedgePair = PairsList[l];
										if ((@class.hedgePair_0.SymbolNameOn1 == hedgePair.SymbolNameOn1 || @class.hedgePair_0.SymbolNameOn1 == hedgePair.SymbolNameOn2 || @class.hedgePair_0.SymbolNameOn2 == hedgePair.SymbolNameOn2 || @class.hedgePair_0.SymbolNameOn2 == hedgePair.SymbolNameOn1) && !((DateTime.Now - hedgePair.LastTradeTime).TotalSeconds >= (double)TradePause))
										{
											return false;
										}
									}
								}
								double num11 = @class.hedgePair_0.Lots1;
								double num12 = @class.hedgePair_0.Lots2;
								double num13 = @class.hedgePair_0.SlippageOpen1;
								double num14 = @class.hedgePair_0.SlippageOpen2;
								int num15 = -1;
								int num16 = -1;
								double num17 = 0.0;
								int level = 0;
								if (!flag && @class.hedgePair_0.lstOCLayers.Count > 0)
								{
									for (int num18 = @class.hedgePair_0.lstOCLayers.Count - 1; num18 >= 0; num18--)
									{
										bool flag2 = false;
										if (@class.hedgePair_0.lstOCLayers[num18].Enabled)
										{
											lock (OpenedDealsObject)
											{
												for (int m = 0; m < OpenedDeals.Count; m++)
												{
													GClass78 gClass4 = OpenedDeals[m];
													if (gClass4.hedgePair_0 == @class.hedgePair_0 && gClass4.int_0 >= @class.hedgePair_0.lstOCLayers[num18].NumLayer)
													{
														flag2 = true;
														break;
													}
												}
												for (int n = 0; n < PendingDeals.Count; n++)
												{
													GClass78 gClass5 = PendingDeals[n];
													if (gClass5.hedgePair_0 == @class.hedgePair_0 && gClass5.int_0 >= @class.hedgePair_0.lstOCLayers[num18].NumLayer)
													{
														flag2 = true;
														break;
													}
												}
											}
											if (!flag2)
											{
												double num19 = 0.0;
												if (@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimPoints)
												{
													num19 = @class.hedgePair_0.lstOCLayers[num18].OpenDiff * Math.Min(@class.gclass47_0.double_1, symbolByName.double_1);
												}
												if (@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimCurrency || @class.hedgePair_0.diffInputMethod == DiffInputMethod.dimPercents)
												{
													num19 = @class.hedgePair_0.lstOCLayers[num18].OpenDiff;
												}
												if (@class.hedgePair_0.AllowSell1 && @class.hedgePair_0.AllowBuy2 && !(num9 < num19))
												{
													num15 = 1;
													num16 = 0;
													num17 = @class.hedgePair_0.CurrDiff1;
													num11 = @class.hedgePair_0.lstOCLayers[num18].Lots1;
													num12 = @class.hedgePair_0.lstOCLayers[num18].Lots2;
													num13 = @class.hedgePair_0.lstOCLayers[num18].Slippage1;
													num14 = @class.hedgePair_0.lstOCLayers[num18].Slippage2;
													level = @class.hedgePair_0.lstOCLayers[num18].NumLayer;
													break;
												}
												if (@class.hedgePair_0.AllowSell2 && @class.hedgePair_0.AllowBuy1 && !(num10 < num19))
												{
													num15 = 0;
													num16 = 1;
													num17 = @class.hedgePair_0.CurrDiff2;
													num11 = @class.hedgePair_0.lstOCLayers[num18].Lots1;
													num12 = @class.hedgePair_0.lstOCLayers[num18].Lots2;
													num13 = @class.hedgePair_0.lstOCLayers[num18].Slippage1;
													num14 = @class.hedgePair_0.lstOCLayers[num18].Slippage2;
													level = @class.hedgePair_0.lstOCLayers[num18].NumLayer;
													break;
												}
											}
										}
									}
								}
								else if (@class.hedgePair_0.AllowSell1 && @class.hedgePair_0.AllowBuy2 && num9 >= num6)
								{
									num15 = 1;
									num16 = 0;
									num17 = @class.hedgePair_0.CurrDiff1;
								}
								else if (@class.hedgePair_0.AllowSell2 && @class.hedgePair_0.AllowBuy1 && num10 >= num6)
								{
									num15 = 0;
									num16 = 1;
									num17 = @class.hedgePair_0.CurrDiff2;
								}
								if (num15 != -1 && num16 != -1)
								{
									if (@class.hedgePair_0.CheckDirection)
									{
										@class.string_0 = ((num15 == 0) ? Class439.smethod_0(-435416935) : Class439.smethod_0(-435416937));
										if (OpenedDeals.FirstOrDefault(@class.method_0) != null)
										{
											return false;
										}
									}
									if (@class.hedgePair_0.spreadControl1.Enabled && !@class.hedgePair_0.spreadControl1.CheckSpreads(@class.hedgePair_0.spreads1, num7, num4, num17, Math.Min(@class.gclass47_0.double_1, symbolByName.double_1)))
									{
										return false;
									}
									if (@class.hedgePair_0.spreadControl2.Enabled && !@class.hedgePair_0.spreadControl2.CheckSpreads(@class.hedgePair_0.spreads2, num8, num4, num17, Math.Min(@class.gclass47_0.double_1, symbolByName.double_1)))
									{
										return false;
									}
									if (@class.hedgePair_0.ReverseTrading)
									{
										int num20 = num15;
										num15 = num16;
										num16 = num20;
									}
									if (@class.hedgePair_0.DynamicSlippageOpen1)
									{
										num13 = num17 - @class.hedgePair_0.DiffToOpen;
									}
									if (@class.hedgePair_0.DynamicSlippageOpen2)
									{
										num14 = num17 - @class.hedgePair_0.DiffToOpen;
									}
									if (num13 < @class.hedgePair_0.SlippageOpen1)
									{
										num13 = @class.hedgePair_0.SlippageOpen1;
									}
									if (num14 < @class.hedgePair_0.SlippageOpen2)
									{
										num14 = @class.hedgePair_0.SlippageOpen2;
									}
									if ((MaxDelay1 > 0 && (DateTime.Now - @class.gclass47_0.dateTime_0).TotalMilliseconds > (double)MaxDelay1) || (MaxDelay1 > 0 && (DateTime.Now - @class.gclass47_0.dateTime_1).TotalMilliseconds > (double)MaxDelay1))
									{
										WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435324283) + @class.gclass47_0.dateTime_0.ToString(Class439.smethod_0(-435405472)) + Class439.smethod_0(-435324329) + @class.gclass47_0.dateTime_1.ToString(Class439.smethod_0(-435405472)));
										return false;
									}
									if ((MaxDelay2 > 0 && (DateTime.Now - symbolByName.dateTime_0).TotalMilliseconds > (double)MaxDelay2) || (MaxDelay2 > 0 && (DateTime.Now - symbolByName.dateTime_1).TotalMilliseconds > (double)MaxDelay2))
									{
										WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435324283) + symbolByName.dateTime_0.ToString(Class439.smethod_0(-435405472)) + Class439.smethod_0(-435324329) + symbolByName.dateTime_1.ToString(Class439.smethod_0(-435405472)));
										return false;
									}
									if (@class.hedgePair_0.CheckQuantity1 && ((num15 == 0 && @class.gclass47_0.double_7 > 1E-05 && @class.gclass47_0.double_7 < num11) || (num15 == 1 && @class.gclass47_0.double_6 > 1E-05 && @class.gclass47_0.double_6 < num11)))
									{
										WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435324403));
										return false;
									}
									if (@class.hedgePair_0.CheckQuantity2 && ((num16 == 0 && symbolByName.double_7 > 1E-05 && symbolByName.double_7 < num12) || (num16 == 1 && symbolByName.double_6 > 1E-05 && symbolByName.double_6 < num12)))
									{
										WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435324403));
										return false;
									}
									if (@class.hedgePair_0.TradeOnlyAvailableQuantity)
									{
										double num21 = 1000000000000.0;
										double val = 1000000000000.0;
										if (num15 == 0 && @class.gclass47_0.double_7 > 1E-05)
										{
											num21 = @class.gclass47_0.double_7;
										}
										if (num15 == 1 && @class.gclass47_0.double_6 > 1E-05)
										{
											num21 = @class.gclass47_0.double_6;
										}
										if (num16 == 0 && symbolByName.double_7 > 1E-05)
										{
											val = symbolByName.double_7;
										}
										if (num16 == 1 && symbolByName.double_6 > 1E-05)
										{
											val = symbolByName.double_6;
										}
										double num22 = num11 / num12;
										double num23 = Math.Min(val, num21 / num22);
										if (num23 < num11 / num22)
										{
											num11 = num23 * num22;
										}
										if (num23 < num12)
										{
											num12 = num23;
										}
									}
									string text = ((@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimPoints) ? num17.ToString(Class439.smethod_0(-435409158)) : (num17.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435369017)));
									string text2 = Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435323456) + level + Class439.smethod_0(-435323482) + text + Class439.smethod_0(-435323457) + @class.gclass47_0.double_4.ToString(Class439.smethod_0(-435409133) + @class.gclass47_0.NumDigits) + Class439.smethod_0(-435412735) + @class.gclass47_0.double_5.ToString(Class439.smethod_0(-435409133) + @class.gclass47_0.NumDigits) + Class439.smethod_0(-435325550) + symbolByName.double_4.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435412735) + symbolByName.double_5.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435323496) + @class.hedgePair_0.Offset.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323543) + num7.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num8.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323530) + @class.hedgePair_0.MaxSpread1.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + @class.hedgePair_0.MaxSpread2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323563) + num13.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num14.ToString(Class439.smethod_0(-435409158));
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
									if (symbolByName.UsecsBid != 0)
									{
										text2 += string.Format(Class439.smethod_0(-435323729), symbolByName.UsecsBid);
									}
									if (@class.gclass47_0.SsboeBid != 0)
									{
										text2 += string.Format(Class439.smethod_0(-435323728), symbolByName.SsboeBid);
									}
									if (@class.gclass47_0.UsecsAsk != 0)
									{
										text2 += string.Format(Class439.smethod_0(-435323750), symbolByName.UsecsAsk);
									}
									if (@class.gclass47_0.SsboeAsk != 0)
									{
										text2 += string.Format(Class439.smethod_0(-435323793), symbolByName.SsboeAsk);
									}
									WriteLog(text2);
									return OpenNewDeal(@class.hedgePair_0, @class.gclass47_0, symbolByName, num15, num16, num11, num12, num13, num14, double_2, double_, double_4, double_3, num7, num8, num17, level, SendOrders: true);
								}
								return false;
							}
							return false;
						}
						return false;
					}
					return false;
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

	public bool CheckPairForOpenFromFast(HedgePair hedgingPair)
	{
		Class603 @class = new Class603();
		@class.hedgePair_0 = hedgingPair;
		try
		{
			FXSession fXSession = ((lockIndexOpen == 1) ? FXSession1 : FXSession2);
			string symbName = ((lockIndexOpen == 1) ? @class.hedgePair_0.SymbolNameOn1 : @class.hedgePair_0.SymbolNameOn2);
			if (!@class.hedgePair_0.Enabled)
			{
				return false;
			}
			if ((fXSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (fXSession.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
			{
				if (lockEmulatorEnabled && FastSession != null && (FastSession.QuotesSession as GInterface0).Status != 0)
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
						GClass78 gClass = PendingDeals[num2];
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
							GClass78 gClass2 = dealRecordsList[j];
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
							GClass78 gClass3 = dealRecordsList2[k];
							if (gClass3.hedgePair_0 == @class.hedgePair_0 && gClass3.method_17())
							{
								return false;
							}
						}
					}
					if (!IsTradingPeriod(TimeToStartTrade, TimeToStopTrade))
					{
						return false;
					}
					@class.gclass47_0 = (FXSession1.QuotesSession as GInterface0).GetSymbolByName(@class.hedgePair_0.SymbolNameOn1);
					GClass47 symbolByName = (FXSession2.QuotesSession as GInterface0).GetSymbolByName(@class.hedgePair_0.SymbolNameOn2);
					if (@class.gclass47_0 != null && symbolByName != null)
					{
						if (!(@class.gclass47_0.double_4 < 1E-10) && !(@class.gclass47_0.double_5 < 1E-10) && !(symbolByName.double_4 < 1E-10) && symbolByName.double_5 >= 1E-10)
						{
							GClass47 symbolByName2 = (FastSession.QuotesSession as GInterface0).GetSymbolByName(@class.hedgePair_0.FastSymbolName);
							GClass47 symbolByName3 = (fXSession.QuotesSession as GInterface0).GetSymbolByName(symbName);
							if (symbolByName2 != null && symbolByName3 != null)
							{
								if (symbolByName2 != null && symbolByName3 != null)
								{
									if (!(symbolByName2.double_4 < 1E-10) && !(symbolByName2.double_5 < 1E-10) && !(symbolByName3.double_4 < 1E-10) && symbolByName3.double_5 >= 1E-10)
									{
										if (IsPendingOpenClose() && (@class.hedgePair_0.Lots1 <= @class.hedgePair_0.MinFillSize || @class.hedgePair_0.Lots2 <= @class.hedgePair_0.MinFillSize))
										{
											return false;
										}
										if (@class.hedgePair_0.RecalcOffsets && !@class.hedgePair_0.offsetsRecalculated)
										{
											return false;
										}
										if (@class.hedgePair_0.Blocked)
										{
											return false;
										}
										double double_ = symbolByName2.double_4;
										double double_2 = symbolByName2.double_5;
										double double_3 = symbolByName3.double_4;
										double double_4 = symbolByName3.double_5;
										if ((@class.hedgePair_0.errorCounter1 > 0 || @class.hedgePair_0.errorCounter2 > 0) && (DateTime.Now - @class.hedgePair_0.LastErrorTime).TotalSeconds < 20.0)
										{
											return false;
										}
										double num4 = @class.hedgePair_0.DiffToOpen;
										bool flag = false;
										if (@class.hedgePair_0.lstOpenCloseEntry.Count > 0)
										{
											foreach (TOpenCloseEntry item in @class.hedgePair_0.lstOpenCloseEntry)
											{
												TimeSpan timeSpan = new TimeSpan(0, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
												TimeSpan timeSpan2 = new TimeSpan(0, item.StartHour, 0, 0);
												TimeSpan timeSpan3 = new TimeSpan(0, item.EndHour, 0, 0);
												if (timeSpan3 < timeSpan2 && (timeSpan >= timeSpan2 || timeSpan <= timeSpan3))
												{
													num4 = item.OpenDiff;
													flag = true;
												}
												if (timeSpan3 >= timeSpan2 && timeSpan >= timeSpan2 && timeSpan < timeSpan3)
												{
													num4 = item.OpenDiff;
													flag = true;
												}
											}
										}
										double num5 = @class.hedgePair_0.Offset * Math.Min(symbolByName2.double_1, symbolByName3.double_1);
										double num6 = num4 * Math.Min(symbolByName2.double_1, symbolByName3.double_1);
										double num7 = (double_2 - double_) / Math.Min(symbolByName2.double_1, symbolByName3.double_1);
										double num8 = (double_4 - double_3) / Math.Min(symbolByName2.double_1, symbolByName3.double_1);
										double num9 = 0.0;
										double num10 = 0.0;
										if (@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimPoints)
										{
											@class.hedgePair_0.CurrDiff1 = (double_ - double_4 - num5) / Math.Min(symbolByName2.double_1, symbolByName3.double_1);
											@class.hedgePair_0.CurrDiff2 = (double_3 - double_2 + num5) / Math.Min(symbolByName2.double_1, symbolByName3.double_1);
											num9 = double_ - double_4 - num5;
											num10 = double_3 - double_2 + num5;
											num6 = num4 * Math.Min(symbolByName2.double_1, symbolByName3.double_1);
										}
										if (@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimCurrency)
										{
											@class.hedgePair_0.CurrDiff1 = double_ * @class.hedgePair_0.Lots1 - 0.01 * double_ * @class.hedgePair_0.Lots1 * @class.hedgePair_0.TradeComission1 - double_4 * @class.hedgePair_0.Lots2 - 0.01 * double_4 * @class.hedgePair_0.Lots2 * @class.hedgePair_0.TradeComission2;
											@class.hedgePair_0.CurrDiff2 = double_3 * @class.hedgePair_0.Lots2 - 0.01 * double_3 * @class.hedgePair_0.Lots2 * @class.hedgePair_0.TradeComission2 - double_2 * @class.hedgePair_0.Lots1 - 0.01 * double_2 * @class.hedgePair_0.Lots1 * @class.hedgePair_0.TradeComission1;
											num9 = @class.hedgePair_0.CurrDiff1;
											num10 = @class.hedgePair_0.CurrDiff2;
											num6 = num4;
										}
										if (@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimPercents)
										{
											@class.hedgePair_0.CurrDiff1 = 100.0 * (double_ - double_4 - num5) / Math.Max(double_, double_4);
											@class.hedgePair_0.CurrDiff2 = 100.0 * (double_3 - double_2 + num5) / Math.Max(double_3, double_2);
											num9 = @class.hedgePair_0.CurrDiff1;
											num10 = @class.hedgePair_0.CurrDiff2;
											num6 = num4;
										}
										@class.hedgePair_0.CurrSpread1 = num7;
										@class.hedgePair_0.CurrSpread2 = num8;
										if (num7 < 0.0)
										{
											return false;
										}
										if (num8 < 0.0)
										{
											return false;
										}
										if (@class.hedgePair_0.MaxSpread1 > 0.0 && num7 >= @class.hedgePair_0.MaxSpread1)
										{
											return false;
										}
										if (@class.hedgePair_0.MaxSpread2 > 0.0 && num8 >= @class.hedgePair_0.MaxSpread2)
										{
											return false;
										}
										if (@class.hedgePair_0.MinSpread1 > 0.0 && num7 <= @class.hedgePair_0.MinSpread1)
										{
											return false;
										}
										if (@class.hedgePair_0.MinSpread2 > 0.0 && num8 <= @class.hedgePair_0.MinSpread2)
										{
											return false;
										}
										if (@class.hedgePair_0.MaxOffsetDeviationOpen != 0.0 && @class.hedgePair_0.DiffToOpen != 0.0 && Math.Abs(@class.hedgePair_0.OffsetDeviation / @class.hedgePair_0.DiffToOpen) * 100.0 > @class.hedgePair_0.MaxOffsetDeviationOpen)
										{
											return false;
										}
										if (@class.hedgePair_0.CurrDiff1 > @class.hedgePair_0.MaxDiff1)
										{
											@class.hedgePair_0.MaxDiff1 = @class.hedgePair_0.CurrDiff1;
										}
										if (@class.hedgePair_0.CurrDiff2 > @class.hedgePair_0.MaxDiff2)
										{
											@class.hedgePair_0.MaxDiff2 = @class.hedgePair_0.CurrDiff2;
										}
										if (Math.Abs(@class.hedgePair_0.MaxDiffToOpen) > 1E-10 && @class.hedgePair_0.CurrDiff1 >= @class.hedgePair_0.MaxDiffToOpen)
										{
											return false;
										}
										if (Math.Abs(@class.hedgePair_0.MaxDiffToOpen) > 1E-10 && @class.hedgePair_0.CurrDiff2 >= @class.hedgePair_0.MaxDiffToOpen)
										{
											return false;
										}
										if (UseNewsFilter)
										{
											if (NewsAction == 0 && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolNameOn1) && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolNameOn2))
											{
												return false;
											}
											if (NewsAction == 1 && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolNameOn1) && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(@class.hedgePair_0.SymbolNameOn2))
											{
												return false;
											}
										}
										if (fXSession.AllowedTradeInterval > 0 && (DateTime.Now - (FXSession1.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)FXSession1.AllowedTradeInterval)
										{
											return false;
										}
										if ((fXSession.TradeSession as GInterface0).ProcessingOrder)
										{
											return false;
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
												if ((@class.hedgePair_0.SymbolNameOn1 == hedgePair.SymbolNameOn1 || @class.hedgePair_0.SymbolNameOn1 == hedgePair.SymbolNameOn2 || @class.hedgePair_0.SymbolNameOn2 == hedgePair.SymbolNameOn2 || @class.hedgePair_0.SymbolNameOn2 == hedgePair.SymbolNameOn1) && !((DateTime.Now - hedgePair.LastTradeTime).TotalSeconds >= (double)TradePause))
												{
													return false;
												}
											}
										}
										double num11 = @class.hedgePair_0.Lots1;
										double num12 = @class.hedgePair_0.Lots2;
										double num13 = @class.hedgePair_0.SlippageOpen1;
										double num14 = @class.hedgePair_0.SlippageOpen2;
										int num15 = -1;
										int num16 = -1;
										double num17 = 0.0;
										int level = 0;
										if (!flag && @class.hedgePair_0.lstOCLayers.Count > 0)
										{
											for (int num18 = @class.hedgePair_0.lstOCLayers.Count - 1; num18 >= 0; num18--)
											{
												bool flag2 = false;
												if (@class.hedgePair_0.lstOCLayers[num18].Enabled)
												{
													lock (OpenedDealsObject)
													{
														for (int m = 0; m < OpenedDeals.Count; m++)
														{
															GClass78 gClass4 = OpenedDeals[m];
															if (gClass4.hedgePair_0 == @class.hedgePair_0 && gClass4.int_0 >= @class.hedgePair_0.lstOCLayers[num18].NumLayer)
															{
																flag2 = true;
																break;
															}
														}
														for (int n = 0; n < PendingDeals.Count; n++)
														{
															GClass78 gClass5 = PendingDeals[n];
															if (gClass5.hedgePair_0 == @class.hedgePair_0 && gClass5.int_0 >= @class.hedgePair_0.lstOCLayers[num18].NumLayer)
															{
																flag2 = true;
																break;
															}
														}
													}
													if (!flag2)
													{
														double num19 = 0.0;
														if (@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimPoints)
														{
															num19 = @class.hedgePair_0.lstOCLayers[num18].OpenDiff * Math.Min(symbolByName2.double_1, symbolByName3.double_1);
														}
														if (@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimCurrency || @class.hedgePair_0.diffInputMethod == DiffInputMethod.dimPercents)
														{
															num19 = @class.hedgePair_0.lstOCLayers[num18].OpenDiff;
														}
														if (@class.hedgePair_0.AllowSell1 && @class.hedgePair_0.AllowBuy2 && !(num9 < num19))
														{
															num15 = 1;
															num16 = 0;
															num17 = @class.hedgePair_0.CurrDiff1;
															num11 = @class.hedgePair_0.lstOCLayers[num18].Lots1;
															num12 = @class.hedgePair_0.lstOCLayers[num18].Lots2;
															num13 = @class.hedgePair_0.lstOCLayers[num18].Slippage1;
															num14 = @class.hedgePair_0.lstOCLayers[num18].Slippage2;
															level = @class.hedgePair_0.lstOCLayers[num18].NumLayer;
															break;
														}
														if (@class.hedgePair_0.AllowSell2 && @class.hedgePair_0.AllowBuy1 && !(num10 < num19))
														{
															num15 = 0;
															num16 = 1;
															num17 = @class.hedgePair_0.CurrDiff2;
															num11 = @class.hedgePair_0.lstOCLayers[num18].Lots1;
															num12 = @class.hedgePair_0.lstOCLayers[num18].Lots2;
															num13 = @class.hedgePair_0.lstOCLayers[num18].Slippage1;
															num14 = @class.hedgePair_0.lstOCLayers[num18].Slippage2;
															level = @class.hedgePair_0.lstOCLayers[num18].NumLayer;
															break;
														}
													}
												}
											}
										}
										else if (@class.hedgePair_0.AllowSell1 && @class.hedgePair_0.AllowBuy2 && num9 >= num6)
										{
											num15 = 1;
											num16 = 0;
											num17 = @class.hedgePair_0.CurrDiff1;
										}
										else if (@class.hedgePair_0.AllowSell2 && @class.hedgePair_0.AllowBuy1 && num10 >= num6)
										{
											num15 = 0;
											num16 = 1;
											num17 = @class.hedgePair_0.CurrDiff2;
										}
										if (num15 != -1 && num16 != -1)
										{
											if (@class.hedgePair_0.CheckDirection)
											{
												@class.string_0 = ((num15 == 0) ? Class439.smethod_0(-435416935) : Class439.smethod_0(-435416937));
												if (OpenedDeals.FirstOrDefault(@class.method_0) != null)
												{
													return false;
												}
											}
											if (@class.hedgePair_0.spreadControl1.Enabled && !@class.hedgePair_0.spreadControl1.CheckSpreads(@class.hedgePair_0.spreads1, num7, num4, num17, Math.Min(@class.gclass47_0.double_1, symbolByName.double_1)))
											{
												return false;
											}
											if (@class.hedgePair_0.spreadControl2.Enabled && !@class.hedgePair_0.spreadControl2.CheckSpreads(@class.hedgePair_0.spreads2, num8, num4, num17, Math.Min(@class.gclass47_0.double_1, symbolByName.double_1)))
											{
												return false;
											}
											if (@class.hedgePair_0.ReverseTrading)
											{
												int num20 = num15;
												num15 = num16;
												num16 = num20;
											}
											if (@class.hedgePair_0.DynamicSlippageOpen1)
											{
												num13 = num17 - @class.hedgePair_0.DiffToOpen;
											}
											if (@class.hedgePair_0.DynamicSlippageOpen2)
											{
												num14 = num17 - @class.hedgePair_0.DiffToOpen;
											}
											if (num13 < @class.hedgePair_0.SlippageOpen1)
											{
												num13 = @class.hedgePair_0.SlippageOpen1;
											}
											if (num14 < @class.hedgePair_0.SlippageOpen2)
											{
												num14 = @class.hedgePair_0.SlippageOpen2;
											}
											if ((MaxDelay1 > 0 && (DateTime.Now - symbolByName3.dateTime_0).TotalMilliseconds > (double)MaxDelay1) || (MaxDelay1 > 0 && (DateTime.Now - symbolByName3.dateTime_1).TotalMilliseconds > (double)MaxDelay1))
											{
												WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435324283) + symbolByName3.dateTime_0.ToString(Class439.smethod_0(-435405472)) + Class439.smethod_0(-435324329) + symbolByName3.dateTime_1.ToString(Class439.smethod_0(-435405472)));
												return false;
											}
											if ((MaxDelay2 > 0 && (DateTime.Now - symbolByName3.dateTime_0).TotalMilliseconds > (double)MaxDelay2) || (MaxDelay2 > 0 && (DateTime.Now - symbolByName3.dateTime_1).TotalMilliseconds > (double)MaxDelay2))
											{
												WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435324283) + symbolByName3.dateTime_0.ToString(Class439.smethod_0(-435405472)) + Class439.smethod_0(-435324329) + symbolByName3.dateTime_1.ToString(Class439.smethod_0(-435405472)));
												return false;
											}
											if (@class.hedgePair_0.CheckQuantity1 && ((num15 == 0 && symbolByName3.double_7 > 1E-05 && symbolByName3.double_7 < num11) || (num15 == 1 && symbolByName3.double_6 > 1E-05 && symbolByName3.double_6 < num11)))
											{
												WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435324403));
												return false;
											}
											if (@class.hedgePair_0.CheckQuantity2 && ((num16 == 0 && symbolByName3.double_7 > 1E-05 && symbolByName3.double_7 < num12) || (num16 == 1 && symbolByName3.double_6 > 1E-05 && symbolByName3.double_6 < num12)))
											{
												WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435324403));
												return false;
											}
											if (@class.hedgePair_0.TradeOnlyAvailableQuantity)
											{
												double num21 = 1000000000000.0;
												double val = 1000000000000.0;
												if (num15 == 0 && symbolByName3.double_7 > 1E-05)
												{
													num21 = symbolByName3.double_7;
												}
												if (num15 == 1 && symbolByName3.double_6 > 1E-05)
												{
													num21 = symbolByName3.double_6;
												}
												if (num16 == 0 && symbolByName3.double_7 > 1E-05)
												{
													val = symbolByName3.double_7;
												}
												if (num16 == 1 && symbolByName3.double_6 > 1E-05)
												{
													val = symbolByName3.double_6;
												}
												double num22 = num11 / num12;
												double num23 = Math.Min(val, num21 / num22);
												if (num23 < num11 / num22)
												{
													num11 = num23 * num22;
												}
												if (num23 < num12)
												{
													num12 = num23;
												}
											}
											string text = ((@class.hedgePair_0.diffInputMethod == DiffInputMethod.dimPoints) ? num17.ToString(Class439.smethod_0(-435409158)) : (num17.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435369017)));
											WriteLog(Class439.smethod_0(-435373624) + @class.hedgePair_0.PairLabel + Class439.smethod_0(-435323456) + level + Class439.smethod_0(-435323482) + text + Class439.smethod_0(-435323791) + symbolByName2.double_4.ToString(Class439.smethod_0(-435409133) + symbolByName2.NumDigits) + Class439.smethod_0(-435412735) + symbolByName2.double_5.ToString(Class439.smethod_0(-435409133) + symbolByName2.NumDigits) + Class439.smethod_0(-435323862) + symbolByName3.double_4.ToString(Class439.smethod_0(-435409133) + symbolByName3.NumDigits) + Class439.smethod_0(-435412735) + symbolByName3.double_5.ToString(Class439.smethod_0(-435409133) + symbolByName3.NumDigits) + Class439.smethod_0(-435323496) + @class.hedgePair_0.Offset.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323543) + num7.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num8.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323530) + @class.hedgePair_0.MaxSpread1.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + @class.hedgePair_0.MaxSpread2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323563) + num13.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num14.ToString(Class439.smethod_0(-435409158)));
											return OpenNewDeal(@class.hedgePair_0, @class.gclass47_0, symbolByName, num15, num16, num11, num12, num13, num14, double_2, double_, double_4, double_3, num7, num8, num17, level, SendOrders: true);
										}
										return false;
									}
									return false;
								}
								return false;
							}
							return false;
						}
						return false;
					}
					return false;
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

	public bool CheckDealForCancel(GClass78 openedDeal)
	{
		if (openedDeal.bool_0)
		{
			return false;
		}
		HedgePair hedgePair_ = openedDeal.hedgePair_0;
		bool flag = openedDeal.dealStatus_0 == DealStatus.PENDING_DEAL && openMethod == OpenMethod.OPEN_1LEG_PENDING && openedDeal.fxorder_0 != null && openedDeal.fxorder_0.Status == ordStatus.OPENED;
		bool flag2 = openedDeal.dealStatus_0 == DealStatus.PENDING_DEAL && openMethod == OpenMethod.OPEN_2LEG_PENDING && openedDeal.fxorder_1 != null && openedDeal.fxorder_1.Status == ordStatus.OPENED;
		bool flag3 = openedDeal.dealStatus_0 == DealStatus.OPENED_DEAL && closeMethod == CloseMethod.CLOSE_1LEG_PENDING && openedDeal.fxorder_2 != null && openedDeal.fxorder_2.Status == ordStatus.OPENED;
		bool flag4 = openedDeal.dealStatus_0 == DealStatus.OPENED_DEAL && closeMethod == CloseMethod.CLOSE_2LEG_PENDING && openedDeal.fxorder_3 != null && openedDeal.fxorder_3.Status == ordStatus.OPENED;
		GClass47 symbolByName = (openedDeal.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(openedDeal.hedgePair_0.SymbolNameOn1);
		GClass47 symbolByName2 = (openedDeal.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(openedDeal.hedgePair_0.SymbolNameOn2);
		if (symbolByName != null && symbolByName2 != null)
		{
			if ((openedDeal.fxsession_0.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (openedDeal.fxsession_1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (openedDeal.fxsession_0.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED && (openedDeal.fxsession_1.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
			{
				if (!(symbolByName.double_4 < 1E-10) && !(symbolByName.double_5 < 1E-10) && !(symbolByName2.double_4 < 1E-10) && symbolByName2.double_5 >= 1E-10)
				{
					double double_ = symbolByName.double_4;
					double double_2 = symbolByName.double_5;
					double double_3 = symbolByName2.double_4;
					double double_4 = symbolByName2.double_5;
					double num = hedgePair_.Offset * Math.Min(symbolByName.double_1, symbolByName2.double_1);
					_ = (double_2 - double_) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
					_ = (double_4 - double_3) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
					if (hedgePair_.diffInputMethod == DiffInputMethod.dimPoints)
					{
						hedgePair_.CurrDiff1 = (double_ - double_4 - num) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
						hedgePair_.CurrDiff2 = (double_3 - double_2 + num) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
					}
					if (hedgePair_.diffInputMethod == DiffInputMethod.dimCurrency)
					{
						hedgePair_.CurrDiff1 = double_ * hedgePair_.Lots1 - 0.01 * double_ * hedgePair_.Lots1 * hedgePair_.TradeComission1 - double_4 * hedgePair_.Lots2 - 0.01 * double_4 * hedgePair_.Lots2 * hedgePair_.TradeComission2;
						hedgePair_.CurrDiff2 = double_3 * hedgePair_.Lots2 - 0.01 * double_3 * hedgePair_.Lots2 * hedgePair_.TradeComission2 - double_2 * hedgePair_.Lots1 - 0.01 * double_2 * hedgePair_.Lots1 * hedgePair_.TradeComission1;
					}
					if (hedgePair_.diffInputMethod == DiffInputMethod.dimPercents)
					{
						hedgePair_.CurrDiff1 = 100.0 * (double_ - double_4 - num) / Math.Max(double_, double_4);
						hedgePair_.CurrDiff2 = 100.0 * (double_3 - double_2 + num) / Math.Max(double_3, double_2);
					}
					double num2 = 0.0;
					double num3 = 0.0;
					if (openedDeal.string_5 == Class439.smethod_0(-435416937) && openedDeal.string_6 == Class439.smethod_0(-435416935))
					{
						num2 = hedgePair_.CurrDiff1;
						num3 = hedgePair_.CurrDiff2;
					}
					else
					{
						num2 = hedgePair_.CurrDiff2;
						num3 = hedgePair_.CurrDiff1;
					}
					bool flag5 = false;
					double num4 = 0.0;
					double num5 = 0.0;
					string text = string.Empty;
					if (!enabled)
					{
						return false;
					}
					if (flag)
					{
						if (openedDeal.string_5 == Class439.smethod_0(-435416937))
						{
							flag5 = ((hedgePair_.PendingStep >= 0) ? (openedDeal.fxorder_0.LimitPrice > double_2) : (openedDeal.fxorder_0.LimitPrice - (double)Math.Abs(hedgePair_.PendingStep) * Math.Min(symbolByName.double_1, symbolByName2.double_1) != double_2));
							num4 = openedDeal.fxorder_0.LimitPrice;
							num5 = double_2;
							text = openedDeal.fxorder_0.ExchangeOrderId;
						}
						if (openedDeal.string_5 == Class439.smethod_0(-435416935))
						{
							flag5 = ((hedgePair_.PendingStep >= 0) ? (openedDeal.fxorder_0.LimitPrice < double_) : (openedDeal.fxorder_0.LimitPrice + (double)Math.Abs(hedgePair_.PendingStep) * Math.Min(symbolByName.double_1, symbolByName2.double_1) != double_));
							num4 = openedDeal.fxorder_0.LimitPrice;
							num5 = double_;
							text = openedDeal.fxorder_0.ExchangeOrderId;
						}
					}
					if (flag2)
					{
						if (openedDeal.string_6 == Class439.smethod_0(-435416937))
						{
							flag5 = ((hedgePair_.PendingStep >= 0) ? (openedDeal.fxorder_1.LimitPrice > double_4) : (openedDeal.fxorder_1.LimitPrice - (double)Math.Abs(hedgePair_.PendingStep) * Math.Min(symbolByName.double_1, symbolByName2.double_1) != double_4));
							num4 = openedDeal.fxorder_1.LimitPrice;
							num5 = double_4;
							text = openedDeal.fxorder_1.ExchangeOrderId;
						}
						if (openedDeal.string_6 == Class439.smethod_0(-435416935))
						{
							flag5 = ((hedgePair_.PendingStep >= 0) ? (openedDeal.fxorder_1.LimitPrice < double_3) : (openedDeal.fxorder_1.LimitPrice + (double)Math.Abs(hedgePair_.PendingStep) * Math.Min(symbolByName.double_1, symbolByName2.double_1) != double_3));
							num4 = openedDeal.fxorder_1.LimitPrice;
							num5 = double_3;
							text = openedDeal.fxorder_1.ExchangeOrderId;
						}
					}
					if (flag3)
					{
						if (openedDeal.string_5 == Class439.smethod_0(-435416935))
						{
							flag5 = ((hedgePair_.PendingStep >= 0) ? (openedDeal.fxorder_2.LimitPrice > double_2) : (openedDeal.fxorder_2.LimitPrice - (double)Math.Abs(hedgePair_.PendingStep) * Math.Min(symbolByName.double_1, symbolByName2.double_1) != double_2));
							num4 = openedDeal.fxorder_2.LimitPrice;
							num5 = double_2;
							text = openedDeal.fxorder_2.ExchangeOrderId;
						}
						if (openedDeal.string_5 == Class439.smethod_0(-435416937))
						{
							flag5 = ((hedgePair_.PendingStep >= 0) ? (openedDeal.fxorder_2.LimitPrice < double_) : (openedDeal.fxorder_2.LimitPrice + (double)Math.Abs(hedgePair_.PendingStep) * Math.Min(symbolByName.double_1, symbolByName2.double_1) != double_));
							num4 = openedDeal.fxorder_2.LimitPrice;
							num5 = double_;
							text = openedDeal.fxorder_2.ExchangeOrderId;
						}
					}
					if (flag4)
					{
						if (openedDeal.string_6 == Class439.smethod_0(-435416935))
						{
							flag5 = ((hedgePair_.PendingStep >= 0) ? (openedDeal.fxorder_3.LimitPrice > double_4) : (openedDeal.fxorder_3.LimitPrice - (double)Math.Abs(hedgePair_.PendingStep) * Math.Min(symbolByName.double_1, symbolByName2.double_1) != double_4));
							num4 = openedDeal.fxorder_3.LimitPrice;
							num5 = double_4;
							text = openedDeal.fxorder_3.ExchangeOrderId;
						}
						if (openedDeal.string_6 == Class439.smethod_0(-435416937))
						{
							flag5 = ((hedgePair_.PendingStep >= 0) ? (openedDeal.fxorder_3.LimitPrice < double_3) : (openedDeal.fxorder_3.LimitPrice + (double)Math.Abs(hedgePair_.PendingStep) * Math.Min(symbolByName.double_1, symbolByName2.double_1) != double_3));
							num4 = openedDeal.fxorder_3.LimitPrice;
							num5 = double_3;
							text = openedDeal.fxorder_3.ExchangeOrderId;
						}
					}
					string empty = string.Empty;
					empty = ((!flag5) ? Class439.smethod_0(-435322925) : (Class439.smethod_0(-435323855) + num4.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435323900) + num5.ToString(Class439.smethod_0(-435420124)) + Class439.smethod_0(-435322908) + text + Class439.smethod_0(-435322934)));
					if (flag && !openedDeal.fxorder_0.CancelationRequested && (num2 < hedgePair_.DiffToOpen || flag5))
					{
						if (!flag5)
						{
							empty = string.Format(empty, num2, Class439.smethod_0(-435396596), hedgePair_.DiffToOpen, openedDeal.fxorder_0.ExchangeOrderId);
						}
						WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435364357) + empty);
						openedDeal.fxorder_0.CancelationRequested = true;
						if (!(openedDeal.fxsession_0.TradeSession as GInterface0).CancelOrder(new FXOrder(openedDeal.fxorder_0)))
						{
							WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435364800) + openedDeal.fxorder_0.ExchangeOrderId + Class439.smethod_0(-435323061));
							openedDeal.fxorder_0.CancelationRequested = false;
						}
						return false;
					}
					if (flag2 && !openedDeal.fxorder_1.CancelationRequested && (num2 < hedgePair_.DiffToOpen || flag5))
					{
						if (!flag5)
						{
							empty = string.Format(empty, num2, Class439.smethod_0(-435396596), hedgePair_.DiffToOpen, openedDeal.fxorder_1.ExchangeOrderId);
						}
						WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435364357) + empty);
						openedDeal.fxorder_1.CancelationRequested = true;
						if (!(openedDeal.fxsession_1.TradeSession as GInterface0).CancelOrder(new FXOrder(openedDeal.fxorder_1)))
						{
							WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435364800) + openedDeal.fxorder_1.ExchangeOrderId + Class439.smethod_0(-435323061));
							openedDeal.fxorder_1.CancelationRequested = false;
						}
						return false;
					}
					if (flag3 && !openedDeal.fxorder_2.CancelationRequested && (num3 < hedgePair_.DiffToClose || flag5))
					{
						if (!flag5)
						{
							empty = string.Format(empty, num3, Class439.smethod_0(-435393728), hedgePair_.DiffToClose, openedDeal.fxorder_2.ExchangeOrderId);
						}
						WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435364357) + empty);
						openedDeal.fxorder_2.CancelationRequested = true;
						if (!(FXSession1.TradeSession as GInterface0).CancelOrder(new FXOrder(openedDeal.fxorder_2)))
						{
							WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435364800) + openedDeal.fxorder_2.ExchangeOrderId + Class439.smethod_0(-435323061));
							openedDeal.fxorder_2.CancelationRequested = false;
						}
						return false;
					}
					if (flag4 && !openedDeal.fxorder_3.CancelationRequested && (num3 < hedgePair_.DiffToClose || flag5))
					{
						if (!flag5)
						{
							empty = string.Format(empty, num3, Class439.smethod_0(-435393728), hedgePair_.DiffToClose, openedDeal.fxorder_3.ExchangeOrderId);
						}
						WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435364357) + empty);
						openedDeal.fxorder_3.CancelationRequested = true;
						if (!(FXSession2.TradeSession as GInterface0).CancelOrder(new FXOrder(openedDeal.fxorder_3)))
						{
							WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435364800) + openedDeal.fxorder_3.ExchangeOrderId + Class439.smethod_0(-435323061));
							openedDeal.fxorder_3.CancelationRequested = false;
						}
						return false;
					}
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	public bool CheckDealForClose(GClass78 openedDeal)
	{
		lock (OpenedDealsObject)
		{
			if (openedDeal.fxorder_0 != null && openedDeal.fxorder_1 != null)
			{
				if (openedDeal.fxorder_0 != null && openedDeal.fxorder_0.Status != ordStatus.FILLED)
				{
					return false;
				}
				if (openedDeal.fxorder_1 != null && openedDeal.fxorder_1.Status != ordStatus.FILLED)
				{
					return false;
				}
				if (openedDeal.fxorder_2 != null && openedDeal.fxorder_2.Status != ordStatus.FILLED)
				{
					return false;
				}
				if (openedDeal.fxorder_3 != null && openedDeal.fxorder_3.Status != ordStatus.FILLED)
				{
					return false;
				}
				HedgePair hedgePair_ = openedDeal.hedgePair_0;
				if (ApplyTimeSessionForClose && !IsTradingPeriod(TimeToStartTrade, TimeToStopClose))
				{
					return false;
				}
				if (hedgePair_.RecalcOffsets && !hedgePair_.offsetsRecalculated)
				{
					return false;
				}
				bool flag = false;
				GClass47 symbolByName = (FXSession1.QuotesSession as GInterface0).GetSymbolByName(openedDeal.hedgePair_0.SymbolNameOn1);
				GClass47 symbolByName2 = (FXSession2.QuotesSession as GInterface0).GetSymbolByName(openedDeal.hedgePair_0.SymbolNameOn2);
				if (symbolByName != null && symbolByName2 != null)
				{
					try
					{
						if (!openedDeal.hedgePair_0.Enabled && !openedDeal.hedgePair_0.CloseIfsymbolDisabled)
						{
							return false;
						}
						if ((FXSession1.QuotesSession as GInterface0).Status != 0 || (FXSession2.QuotesSession as GInterface0).Status != 0 || (FXSession1.TradeSession as GInterface0).Status != 0 || (FXSession2.TradeSession as GInterface0).Status != 0)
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
						if (hedgePair_.processingDeal)
						{
							return false;
						}
						if (!hedgePair_.CloseMultiplyDeals)
						{
							for (int i = 0; i < OpenedDeals.Count; i++)
							{
								GClass78 gClass = OpenedDeals[i];
								if (gClass.hedgePair_0 == hedgePair_ && gClass.method_3())
								{
									return false;
								}
							}
							for (int j = 0; j < PendingDeals.Count; j++)
							{
								GClass78 gClass2 = PendingDeals[j];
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
						double num = hedgePair_.Offset * Math.Min(symbolByName.double_1, symbolByName2.double_1);
						double num2 = (double_2 - double_) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
						double num3 = (double_4 - double_3) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
						double num4 = 0.0;
						double num5 = 0.0;
						if (hedgePair_.diffInputMethod == DiffInputMethod.dimPoints)
						{
							hedgePair_.CurrDiff1 = (double_ - double_4 - num) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
							hedgePair_.CurrDiff2 = (double_3 - double_2 + num) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
							num4 = double_ - double_4 - num;
							num5 = double_3 - double_2 + num;
						}
						if (hedgePair_.diffInputMethod == DiffInputMethod.dimCurrency)
						{
							hedgePair_.CurrDiff1 = double_ * hedgePair_.Lots1 - 0.01 * double_ * hedgePair_.Lots1 * hedgePair_.TradeComission1 - double_4 * hedgePair_.Lots2 - 0.01 * double_4 * hedgePair_.Lots2 * hedgePair_.TradeComission2;
							hedgePair_.CurrDiff2 = double_3 * hedgePair_.Lots2 - 0.01 * double_3 * hedgePair_.Lots2 * hedgePair_.TradeComission2 - double_2 * hedgePair_.Lots1 - 0.01 * double_2 * hedgePair_.Lots1 * hedgePair_.TradeComission1;
							num4 = hedgePair_.CurrDiff1;
							num5 = hedgePair_.CurrDiff2;
						}
						if (hedgePair_.diffInputMethod == DiffInputMethod.dimPercents)
						{
							hedgePair_.CurrDiff1 = 100.0 * (double_ - double_4 - num) / Math.Max(double_, double_4);
							hedgePair_.CurrDiff2 = 100.0 * (double_3 - double_2 + num) / Math.Max(double_3, double_2);
							num4 = hedgePair_.CurrDiff1;
							num5 = hedgePair_.CurrDiff2;
						}
						hedgePair_.CurrSpread1 = num2;
						hedgePair_.CurrSpread2 = num3;
						if (hedgePair_.CurrDiff1 > hedgePair_.MaxDiff1)
						{
							hedgePair_.MaxDiff1 = hedgePair_.CurrDiff1;
						}
						if (hedgePair_.CurrDiff2 > hedgePair_.MaxDiff2)
						{
							hedgePair_.MaxDiff2 = hedgePair_.CurrDiff2;
						}
						if ((hedgePair_.errorCounter1 > 0 || hedgePair_.errorCounter2 > 0) && (DateTime.Now - hedgePair_.LastErrorTime).TotalSeconds < 20.0)
						{
							return false;
						}
						if (hedgePair_.MaxSpread1 > 0.0 && num2 >= hedgePair_.MaxSpread1)
						{
							return false;
						}
						if (hedgePair_.MaxSpread2 > 0.0 && num3 >= hedgePair_.MaxSpread2)
						{
							return false;
						}
						if (hedgePair_.MinSpread1 > 0.0 && num2 <= hedgePair_.MinSpread1)
						{
							return false;
						}
						if (hedgePair_.MinSpread2 > 0.0 && num3 <= hedgePair_.MinSpread2)
						{
							return false;
						}
						if (Math.Abs(hedgePair_.MaxDiffToClose) > 1E-10 && hedgePair_.CurrDiff1 >= hedgePair_.MaxDiffToClose)
						{
							return false;
						}
						if (Math.Abs(hedgePair_.MaxDiffToClose) > 1E-10 && hedgePair_.CurrDiff2 >= hedgePair_.MaxDiffToClose)
						{
							return false;
						}
						if (hedgePair_.MaxOffsetDeviationClose != 0.0 && hedgePair_.DiffToClose != 0.0 && Math.Abs(hedgePair_.OffsetDeviation / hedgePair_.DiffToClose) * 100.0 > hedgePair_.MaxOffsetDeviationClose)
						{
							return false;
						}
						if (PendingCloseDeals.Contains(openedDeal))
						{
							return false;
						}
						if (FXSession1.AllowedTradeInterval > 0 && (DateTime.Now - (openedDeal.fxsession_0.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)openedDeal.fxsession_0.AllowedTradeInterval)
						{
							return false;
						}
						if (FXSession2.AllowedTradeInterval > 0 && (DateTime.Now - (FXSession2.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)openedDeal.fxsession_1.AllowedTradeInterval)
						{
							return false;
						}
						if ((FXSession1.TradeSession as GInterface0).ProcessingOrder || (FXSession2.TradeSession as GInterface0).ProcessingOrder)
						{
							return false;
						}
						if (!enabled)
						{
							return false;
						}
						if ((closeMethod == CloseMethod.TRAIL_1LEG && openedDeal.fxorder_3 != null && openedDeal.fxorder_3.Status == ordStatus.FILLED) || (closeMethod == CloseMethod.TRAIL_2LEG && openedDeal.fxorder_2 != null && openedDeal.fxorder_2.Status == ordStatus.FILLED))
						{
							TrailDeal(openedDeal);
							return false;
						}
						if (openedDeal.hedgePair_0.orderMngOptSide1.Enabled && openMethod != OpenMethod.TRAIL_1LEG && openMethod != OpenMethod.TRAIL_2LEG)
						{
							TrailVirtualDeal(openedDeal, 1);
						}
						if (openedDeal.hedgePair_0.orderMngOptSide2.Enabled && openMethod != OpenMethod.TRAIL_1LEG && openMethod != OpenMethod.TRAIL_2LEG)
						{
							TrailVirtualDeal(openedDeal, 2);
						}
						if (UseNewsFilter)
						{
							if (NewsAction == 0 && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(hedgePair_.SymbolNameOn1) && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(hedgePair_.SymbolNameOn2))
							{
								return false;
							}
							if (NewsAction == 1 && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(hedgePair_.SymbolNameOn1) && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(hedgePair_.SymbolNameOn2))
							{
								return false;
							}
						}
						if (openedDeal.fxorder_2 != null || openedDeal.fxorder_3 != null)
						{
							return false;
						}
						if (RandomClose)
						{
							return false;
						}
						double num6 = hedgePair_.DiffToClose;
						double num7 = hedgePair_.SlippageClose1;
						double num8 = hedgePair_.SlippageClose2;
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
									num6 = item.CloseDiff;
									flag2 = true;
								}
								if (timeSpan3 >= timeSpan2 && timeSpan >= timeSpan2 && timeSpan < timeSpan3)
								{
									num6 = item.CloseDiff;
									flag2 = true;
								}
							}
						}
						if (!flag2 && openedDeal.int_0 > 0)
						{
							int num9 = hedgePair_.lstOCLayers.Count - 1;
							while (num9 >= 0)
							{
								if (openedDeal.int_0 != hedgePair_.lstOCLayers[num9].NumLayer)
								{
									num9--;
									continue;
								}
								num6 = hedgePair_.lstOCLayers[num9].CloseDiff;
								num7 = hedgePair_.lstOCLayers[num9].Slippage1;
								num8 = hedgePair_.lstOCLayers[num9].Slippage2;
								break;
							}
						}
						double num10 = num6 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
						if (hedgePair_.diffInputMethod == DiffInputMethod.dimPoints)
						{
							num10 = num6 * Math.Min(symbolByName.double_1, symbolByName2.double_1);
						}
						if (hedgePair_.diffInputMethod == DiffInputMethod.dimCurrency || hedgePair_.diffInputMethod == DiffInputMethod.dimPercents)
						{
							num10 = num6;
						}
						if (TradePause > 0 && !hedgePair_.CloseMultiplyDeals)
						{
							for (int k = 0; k < PairsList.Count; k++)
							{
								HedgePair hedgePair = PairsList[k];
								if ((hedgePair_.SymbolNameOn1 == hedgePair.SymbolNameOn1 || hedgePair_.SymbolNameOn1 == hedgePair.SymbolNameOn2 || hedgePair_.SymbolNameOn2 == hedgePair.SymbolNameOn2 || hedgePair_.SymbolNameOn2 == hedgePair.SymbolNameOn1) && !((DateTime.Now - hedgePair.LastTradeTime).TotalSeconds >= (double)TradePause))
								{
									return false;
								}
							}
						}
						if (OrderLifeTime > 0 && openedDeal.fxsession_0 != openedDeal.fxsession_1)
						{
							if (openedDeal.fxorder_0 != null && (DateTime.Now - openedDeal.fxorder_0.CreationDate).TotalSeconds < (double)OrderLifeTime)
							{
								return false;
							}
							if (openedDeal.fxorder_1 != null && (DateTime.Now - openedDeal.fxorder_1.CreationDate).TotalSeconds < (double)OrderLifeTime)
							{
								return false;
							}
						}
						if ((hedgePair_.orderMngOptSide1.HedgeLifetime > 0.0 || hedgePair_.orderMngOptSide2.HedgeLifetime > 0.0) && openedDeal.fxsession_0 == openedDeal.fxsession_1 && openedDeal.fxorder_0 != null && openedDeal.fxorder_1 != null)
						{
							double num11 = Math.Max(hedgePair_.orderMngOptSide1.HedgeLifetime, hedgePair_.orderMngOptSide2.HedgeLifetime);
							double totalSeconds = (DateTime.Now - openedDeal.fxorder_0.CreationDate).TotalSeconds;
							double totalSeconds2 = (DateTime.Now - openedDeal.fxorder_1.CreationDate).TotalSeconds;
							if (totalSeconds <= num11)
							{
								return false;
							}
							if (totalSeconds2 <= num11)
							{
								return false;
							}
						}
						double num12 = 0.0;
						double num13 = 0.0;
						double num14 = Math.Min(symbolByName.double_1, symbolByName.double_1);
						if (openedDeal.fxorder_0 != null)
						{
							num12 = ((openedDeal.fxorder_0.Side != ordSide.SELL) ? ((double_ - openedDeal.fxorder_0.FillPrice) / num14) : ((openedDeal.fxorder_0.FillPrice - double_2) / num14));
						}
						if (openedDeal.fxorder_1 != null)
						{
							num13 = ((openedDeal.fxorder_1.Side != ordSide.SELL) ? ((double_3 - openedDeal.fxorder_1.FillPrice) / num14) : ((openedDeal.fxorder_1.FillPrice - double_4) / num14));
						}
						if (hedgePair_.MinProfit > 0.0 && (Math.Abs(num12) < hedgePair_.MinProfit || Math.Abs(num13) < hedgePair_.MinProfit))
						{
							return false;
						}
						int num15 = 0;
						if (hedgePair_.MaxProfit > 0.0 && num12 > hedgePair_.MaxProfit)
						{
							num15 = 1;
						}
						if (hedgePair_.MaxProfit > 0.0 && num13 > hedgePair_.MaxProfit)
						{
							num15 = 2;
						}
						double num16 = 0.0;
						bool flag3 = false;
						if (hedgePair_.DynamicClose)
						{
							openedDeal.method_7(this);
							if (openedDeal.double_17 >= hedgePair_.Target)
							{
								flag3 = true;
							}
							if (hedgePair_.DynamicSlippageClose1)
							{
								num7 = openedDeal.double_17 - hedgePair_.Target;
							}
							if (hedgePair_.DynamicSlippageClose2)
							{
								num8 = openedDeal.double_17 - hedgePair_.Target;
							}
							if (num7 < hedgePair_.SlippageClose1)
							{
								num7 = hedgePair_.SlippageClose1;
							}
							if (num8 < hedgePair_.SlippageClose2)
							{
								num8 = hedgePair_.SlippageClose2;
							}
						}
						else
						{
							bool flag4 = (hedgePair_.ReverseTradingClose ? (num4 >= num10) : (num5 >= num10));
							bool flag5 = (hedgePair_.ReverseTradingClose ? (num5 >= num10) : (num4 >= num10));
							double num17 = (hedgePair_.ReverseTradingClose ? hedgePair_.CurrDiff1 : hedgePair_.CurrDiff2);
							double num18 = (hedgePair_.ReverseTradingClose ? hedgePair_.CurrDiff2 : hedgePair_.CurrDiff1);
							if (openedDeal.fxorder_0 != null && openedDeal.fxorder_0.Side == ordSide.SELL && (num15 > 0 || flag4))
							{
								num16 = num17;
								flag3 = true;
							}
							if (openedDeal.fxorder_1 != null && openedDeal.fxorder_1.Side == ordSide.SELL && (num15 > 0 || flag5))
							{
								num16 = num18;
								flag3 = true;
							}
							if (hedgePair_.DynamicSlippageClose1)
							{
								num7 = num16 - hedgePair_.DiffToClose;
							}
							if (hedgePair_.DynamicSlippageClose2)
							{
								num8 = num16 - hedgePair_.DiffToClose;
							}
							if (num7 < hedgePair_.SlippageClose1)
							{
								num7 = hedgePair_.SlippageClose1;
							}
							if (num8 < hedgePair_.SlippageClose2)
							{
								num8 = hedgePair_.SlippageClose2;
							}
						}
						if (flag3)
						{
							if (hedgePair_.spreadControl1.Enabled && !hedgePair_.spreadControl1.CheckSpreads(hedgePair_.spreads1, num2, num6, num16, Math.Min(symbolByName.double_1, symbolByName2.double_1)))
							{
								return false;
							}
							if (hedgePair_.spreadControl2.Enabled && !hedgePair_.spreadControl2.CheckSpreads(hedgePair_.spreads2, num3, num6, num16, Math.Min(symbolByName.double_1, symbolByName2.double_1)))
							{
								return false;
							}
							if (hedgePair_.CheckQuantity1 && openedDeal.fxorder_0 != null && ((openedDeal.fxorder_0.Side == ordSide.SELL && symbolByName.double_7 > 1E-05 && symbolByName.double_7 < openedDeal.fxorder_0.Volume) || (openedDeal.fxorder_0.Side == ordSide.BUY && symbolByName.double_6 > 1E-05 && symbolByName.double_6 < openedDeal.fxorder_0.Volume)))
							{
								WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435323055) + openedDeal.string_12 + Class439.smethod_0(-435323073));
								return false;
							}
							if (hedgePair_.CheckQuantity2 && openedDeal.fxorder_1 != null && ((openedDeal.fxorder_1.Side == ordSide.SELL && symbolByName2.double_7 > 1E-05 && symbolByName2.double_7 < openedDeal.fxorder_1.Volume) || (openedDeal.fxorder_1.Side == ordSide.BUY && symbolByName2.double_6 > 1E-05 && symbolByName2.double_6 < openedDeal.fxorder_1.Volume)))
							{
								WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435323055) + openedDeal.string_12 + Class439.smethod_0(-435323073));
								return false;
							}
							if ((MaxDelay1 > 0 && (DateTime.Now - symbolByName.dateTime_0).TotalMilliseconds > (double)MaxDelay1) || (MaxDelay1 > 0 && (DateTime.Now - symbolByName.dateTime_1).TotalMilliseconds > (double)MaxDelay1))
							{
								WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435323055) + openedDeal.string_12 + Class439.smethod_0(-435323153) + symbolByName.dateTime_0.ToString(Class439.smethod_0(-435405472)) + Class439.smethod_0(-435324329) + symbolByName.dateTime_1.ToString(Class439.smethod_0(-435405472)));
								return false;
							}
							if ((MaxDelay2 > 0 && (DateTime.Now - symbolByName2.dateTime_0).TotalMilliseconds > (double)MaxDelay2) || (MaxDelay2 > 0 && (DateTime.Now - symbolByName2.dateTime_1).TotalMilliseconds > (double)MaxDelay2))
							{
								WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435323055) + openedDeal.string_12 + Class439.smethod_0(-435323153) + symbolByName2.dateTime_0.ToString(Class439.smethod_0(-435405472)) + Class439.smethod_0(-435324329) + symbolByName2.dateTime_1.ToString(Class439.smethod_0(-435405472)));
								return false;
							}
							if (openedDeal.hedgePair_0.EmulatorMode)
							{
								WriteLog(Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435326131));
								openedDeal.method_14(this, emulateSlippage);
								OpenedDeals.Remove(openedDeal);
								OpenedDeals.Updated = true;
								ClosedDeals.Add(openedDeal);
								AddDealToSummary(openedDeal);
								openedDeal.hedgePair_0.lotsGenerated = false;
							}
							else
							{
								openedDeal.method_18(this, num7, num8, bool_4: false, openedDeal.double_0, openedDeal.double_1);
							}
							flag = true;
						}
						if (flag)
						{
							string text = ((hedgePair_.diffInputMethod == DiffInputMethod.dimPoints) ? num16.ToString(Class439.smethod_0(-435409158)) : (num16.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435369017)));
							string text2 = Class439.smethod_0(-435323222) + openedDeal.string_12 + Class439.smethod_0(-435323228) + hedgePair_.SymbolNameOn1 + Class439.smethod_0(-435323203) + text + Class439.smethod_0(-435323240) + num6.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435323247);
							if (hedgePair_.DynamicClose)
							{
								text2 = Class439.smethod_0(-435323289) + hedgePair_.Target.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435323320) + openedDeal.double_17.ToString(Class439.smethod_0(-435391441));
							}
							if (num15 == 1)
							{
								text2 = Class439.smethod_0(-435323297) + num12 + Class439.smethod_0(-435323359);
							}
							if (num15 == 2)
							{
								text2 = Class439.smethod_0(-435323297) + num13 + Class439.smethod_0(-435323359);
							}
							string text3 = Class439.smethod_0(-435373624) + hedgePair_.PairLabel + Class439.smethod_0(-435364357) + text2 + Class439.smethod_0(-435323338) + symbolByName.double_4.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435412735) + symbolByName.double_5.ToString(Class439.smethod_0(-435409133) + symbolByName.NumDigits) + Class439.smethod_0(-435325550) + symbolByName2.double_4.ToString(Class439.smethod_0(-435409133) + symbolByName2.NumDigits) + Class439.smethod_0(-435412735) + symbolByName2.double_5.ToString(Class439.smethod_0(-435409133) + symbolByName2.NumDigits) + Class439.smethod_0(-435323496) + hedgePair_.Offset.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323543) + num2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num3.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323530) + hedgePair_.MaxSpread1.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + hedgePair_.MaxSpread2.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435323387) + num7.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435412735) + num8.ToString(Class439.smethod_0(-435409158));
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

	public void TrailPendingDeal(GClass78 openedDeal, int side)
	{
		if (openedDeal.hedgePair_0.Blocked || (openMethod == OpenMethod.TRAIL_1LEG && openedDeal.fxorder_0 == null) || (openMethod == OpenMethod.TRAIL_2LEG && openedDeal.fxorder_1 == null) || (openMethod == OpenMethod.TRAIL_1LEG && openedDeal.fxorder_1 != null) || (openMethod == OpenMethod.TRAIL_2LEG && openedDeal.fxorder_0 != null))
		{
			return;
		}
		GClass47 symbolByName = (openedDeal.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(openedDeal.string_7);
		GClass47 symbolByName2 = (openedDeal.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(openedDeal.string_8);
		if (symbolByName == null || symbolByName2 == null)
		{
			return;
		}
		FXOrder fXOrder = openedDeal.fxorder_0;
		GClass47 gClass = symbolByName;
		if (side == 2)
		{
			fXOrder = openedDeal.fxorder_1;
			gClass = symbolByName2;
		}
		if (fXOrder.Status != ordStatus.FILLED || fXOrder == null || gClass == null)
		{
			return;
		}
		double num;
		double num2;
		if (fXOrder.Side == ordSide.SELL)
		{
			num = gClass.double_5;
			num2 = (fXOrder.FillPrice - num) / Math.Pow(10.0, -gClass.NumDigits);
		}
		else
		{
			num = gClass.double_4;
			num2 = (num - fXOrder.FillPrice) / Math.Pow(10.0, -gClass.NumDigits);
		}
		double num3 = Math.Pow(10.0, -(gClass.NumDigits + 1));
		if (Math.Abs(num) < num3)
		{
			return;
		}
		bool flag = fXOrder.StopPrice > num3 && ((fXOrder.Side == ordSide.BUY && !(fXOrder.StopPrice < num)) || (fXOrder.Side == ordSide.SELL && fXOrder.StopPrice <= num));
		bool flag2 = fXOrder.LimitPrice > num3 && ((fXOrder.Side == ordSide.BUY && !(fXOrder.LimitPrice > num)) || (fXOrder.Side == ordSide.SELL && fXOrder.LimitPrice >= num));
		int num4 = ((side == 1) ? ((int)openedDeal.hedgePair_0.orderMngOptSide1.OrderLifetime) : ((int)openedDeal.hedgePair_0.orderMngOptSide2.OrderLifetime));
		int num5 = ((side == 1) ? openedDeal.hedgePair_0.orderMngOptSide1.DelayForOpenFast : openedDeal.hedgePair_0.orderMngOptSide2.DelayForOpenFast);
		bool flag3 = num4 > 0 && (DateTime.Now - fXOrder.CreationDate).TotalSeconds > (double)num4;
		bool flag4 = num5 > 0 && (DateTime.Now - fXOrder.CreationDate).TotalMilliseconds > (double)num5;
		string text = ((side == 1) ? openedDeal.hedgePair_0.orderMngOptSide1.Priority : openedDeal.hedgePair_0.orderMngOptSide2.Priority);
		if (flag || flag2 || flag3 || flag4)
		{
			if (!flag2 || !(text == Class439.smethod_0(-435330564)) || !((DateTime.Now - fXOrder.CreationDate).TotalSeconds < (double)OrderLifeTime))
			{
				string text2 = string.Empty;
				if (flag)
				{
					text2 = Class439.smethod_0(-435330609) + openedDeal.string_12 + Class439.smethod_0(-435330597) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330653) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330634) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435406992);
				}
				if (flag2)
				{
					text2 = Class439.smethod_0(-435330609) + openedDeal.string_12 + Class439.smethod_0(-435330597) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330657) + fXOrder.LimitPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330634) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435406992);
				}
				if (flag3)
				{
					text2 = Class439.smethod_0(-435330609) + openedDeal.string_12 + Class439.smethod_0(-435330597) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330720);
				}
				if (flag4)
				{
					text2 = Class439.smethod_0(-435330609) + openedDeal.string_12 + Class439.smethod_0(-435330597) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330720);
				}
				double lots = ((side == 1) ? (fXOrder.Volume / openedDeal.hedgePair_0.GetLotRatio()) : (fXOrder.Volume * openedDeal.hedgePair_0.GetLotRatio()));
				OpenSecondLeg((side != 1) ? 1 : 2, openedDeal, openWithMarket: true, lots);
				WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + text2);
			}
			return;
		}
		int num6 = ((side == 1) ? ((int)openedDeal.hedgePair_0.orderMngOptSide1.MinProfit) : ((int)openedDeal.hedgePair_0.orderMngOptSide2.MinProfit));
		int num7 = ((side == 1) ? ((int)openedDeal.hedgePair_0.orderMngOptSide1.TP) : ((int)openedDeal.hedgePair_0.orderMngOptSide2.TP));
		int num8 = ((side == 1) ? ((int)openedDeal.hedgePair_0.orderMngOptSide1.TrailingStep) : ((int)openedDeal.hedgePair_0.orderMngOptSide2.TrailingStep));
		int num9 = ((side == 1) ? ((int)openedDeal.hedgePair_0.orderMngOptSide1.SL) : ((int)openedDeal.hedgePair_0.orderMngOptSide2.SL));
		bool flag5 = ((side == 1) ? openedDeal.hedgePair_0.orderMngOptSide1.MovetoBreakEven : openedDeal.hedgePair_0.orderMngOptSide2.MovetoBreakEven);
		int num10 = ((side == 1) ? ((int)openedDeal.hedgePair_0.orderMngOptSide1.BreakevenLevel) : ((int)openedDeal.hedgePair_0.orderMngOptSide2.BreakevenLevel));
		double num11 = ((side == 1) ? (openedDeal.hedgePair_0.TradeComission1 * Math.Pow(10.0, -gClass.NumDigits)) : (openedDeal.hedgePair_0.TradeComission2 * Math.Pow(10.0, -gClass.NumDigits)));
		bool flag6 = ((side == 1) ? openedDeal.hedgePair_0.orderMngOptSide1.DynamicTakeProfit : openedDeal.hedgePair_0.orderMngOptSide2.DynamicTakeProfit);
		double num12 = 0.0;
		double num13 = 0.0;
		if (side == 1 && openedDeal.hedgePair_0.orderMngOptSide1.trailingUnits == Class439.smethod_0(-435370554))
		{
			double num14 = fXOrder.FillPrice * openedDeal.hedgePair_0.orderMngOptSide1.SL / 100.0;
			double num15 = fXOrder.FillPrice * openedDeal.hedgePair_0.orderMngOptSide1.TP / 100.0;
			double num16 = fXOrder.FillPrice * openedDeal.hedgePair_0.orderMngOptSide1.MinProfit / 100.0;
			double num17 = num * openedDeal.hedgePair_0.orderMngOptSide1.TrailingStep / 100.0;
			double num18 = fXOrder.FillPrice * openedDeal.hedgePair_0.orderMngOptSide1.BreakevenLevel / 100.0;
			num9 = (int)(num14 / Math.Pow(10.0, -gClass.NumDigits));
			num7 = (int)(num15 / Math.Pow(10.0, -gClass.NumDigits));
			num6 = (int)(num16 / Math.Pow(10.0, -gClass.NumDigits));
			num8 = (int)(num17 / Math.Pow(10.0, -gClass.NumDigits));
			num10 = (int)(num18 / Math.Pow(10.0, -gClass.NumDigits));
		}
		if (side == 2 && openedDeal.hedgePair_0.orderMngOptSide2.trailingUnits == Class439.smethod_0(-435370554))
		{
			double num19 = fXOrder.FillPrice * openedDeal.hedgePair_0.orderMngOptSide2.SL / 100.0;
			double num20 = fXOrder.FillPrice * openedDeal.hedgePair_0.orderMngOptSide2.TP / 100.0;
			double num21 = fXOrder.FillPrice * openedDeal.hedgePair_0.orderMngOptSide2.MinProfit / 100.0;
			double num22 = num * openedDeal.hedgePair_0.orderMngOptSide2.TrailingStep / 100.0;
			double num23 = fXOrder.FillPrice * openedDeal.hedgePair_0.orderMngOptSide2.BreakevenLevel / 100.0;
			num9 = (int)(num19 / Math.Pow(10.0, -gClass.NumDigits));
			num7 = (int)(num20 / Math.Pow(10.0, -gClass.NumDigits));
			num6 = (int)(num21 / Math.Pow(10.0, -gClass.NumDigits));
			num8 = (int)(num22 / Math.Pow(10.0, -gClass.NumDigits));
			num10 = (int)(num23 / Math.Pow(10.0, -gClass.NumDigits));
		}
		if (num9 > 0 && fXOrder.StopPrice < num3)
		{
			num12 = (fXOrder.StopPrice = ((fXOrder.Side != 0) ? (fXOrder.FillPrice + (double)num9 * Math.Pow(10.0, -gClass.NumDigits)) : (fXOrder.FillPrice - (double)num9 * Math.Pow(10.0, -gClass.NumDigits))));
			WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435330752) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330784) + num12.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330807) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (num7 > 0 && fXOrder.LimitPrice < num3)
		{
			if (flag6)
			{
				num7 += (int)openedDeal.double_14 - (int)openedDeal.hedgePair_0.DiffToOpen;
				if (side == 1 && openedDeal.hedgePair_0.DynamicSlippageOpen1)
				{
					int num25 = (int)openedDeal.double_4 - (int)openedDeal.hedgePair_0.SlippageOpen1;
					if (num25 > 0)
					{
						num7 -= num25;
					}
				}
				if (side == 2 && openedDeal.hedgePair_0.DynamicSlippageOpen2)
				{
					int num26 = (int)openedDeal.double_5 - (int)openedDeal.hedgePair_0.SlippageOpen2;
					if (num26 > 0)
					{
						num7 -= num26;
					}
				}
			}
			num13 = (fXOrder.LimitPrice = ((fXOrder.Side != 0) ? (fXOrder.FillPrice - (double)num7 * Math.Pow(10.0, -gClass.NumDigits)) : (fXOrder.FillPrice + (double)num7 * Math.Pow(10.0, -gClass.NumDigits))));
			WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435330800) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330784) + num13.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330807) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (flag5 && num2 >= (double)num6 && fXOrder.StopPrice > num3 && fXOrder.Side == ordSide.BUY && fXOrder.StopPrice != fXOrder.FillPrice + num11 + (double)num10 * Math.Pow(10.0, -gClass.NumDigits))
		{
			fXOrder.StopPrice = fXOrder.FillPrice + num11 + (double)num10 * Math.Pow(10.0, -gClass.NumDigits);
			WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435330832) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330899) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (flag5 && num2 >= (double)num6 && fXOrder.StopPrice > num3 && fXOrder.Side == ordSide.SELL && fXOrder.StopPrice != fXOrder.FillPrice - num11 - (double)num10 * Math.Pow(10.0, -gClass.NumDigits))
		{
			fXOrder.StopPrice = fXOrder.FillPrice - num11 - (double)num10 * Math.Pow(10.0, -gClass.NumDigits);
			WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435330944) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330899) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (!flag5 && num2 >= (double)num6 && fXOrder.StopPrice > num3 && num8 > 0 && fXOrder.Side == ordSide.BUY && num > fXOrder.StopPrice + (double)num8 * Math.Pow(10.0, -gClass.NumDigits))
		{
			fXOrder.StopPrice = num - (double)num8 * Math.Pow(10.0, -gClass.NumDigits);
			WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435330832) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330951) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (!flag5 && num2 >= (double)num6 && fXOrder.StopPrice > num3 && num8 > 0 && fXOrder.Side == ordSide.SELL && num < fXOrder.StopPrice - (double)num8 * Math.Pow(10.0, -gClass.NumDigits))
		{
			fXOrder.StopPrice = num + (double)num8 * Math.Pow(10.0, -gClass.NumDigits);
			WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435330944) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330951) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
	}

	public void TrailDeal(GClass78 openedDeal)
	{
		if ((closeMethod == CloseMethod.TRAIL_2LEG && openedDeal.fxorder_2 == null) || (closeMethod == CloseMethod.TRAIL_1LEG && openedDeal.fxorder_3 == null))
		{
			return;
		}
		GClass47 symbolByName = (openedDeal.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(openedDeal.string_7);
		GClass47 symbolByName2 = (openedDeal.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(openedDeal.string_8);
		if (symbolByName == null || symbolByName2 == null)
		{
			return;
		}
		FXOrder fXOrder = openedDeal.fxorder_0;
		GClass47 gClass = symbolByName;
		double num = 0.0;
		double double_ = openedDeal.double_20;
		if (closeMethod == CloseMethod.TRAIL_2LEG)
		{
			fXOrder = openedDeal.fxorder_1;
			gClass = symbolByName2;
			num = openedDeal.fxorder_2.FillPrice;
			double_ = openedDeal.double_21;
		}
		else
		{
			num = openedDeal.fxorder_3.FillPrice;
			double_ = openedDeal.double_20;
		}
		double num2;
		double num3;
		if (fXOrder.Side == ordSide.SELL)
		{
			num2 = gClass.double_5;
			num3 = (double_ - num2) / Math.Pow(10.0, -gClass.NumDigits);
		}
		else
		{
			num2 = gClass.double_4;
			num3 = (num2 - double_) / Math.Pow(10.0, -gClass.NumDigits);
		}
		if (Math.Abs(num2) < 1E-05)
		{
			return;
		}
		bool flag;
		if (flag = fXOrder.StopPrice > 1E-05 && ((fXOrder.Side == ordSide.BUY && !(fXOrder.StopPrice < num2)) || (fXOrder.Side == ordSide.SELL && fXOrder.StopPrice <= num2)))
		{
			if (flag)
			{
				if (openedDeal.hedgePair_0.EmulatorMode)
				{
					WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435326131));
					openedDeal.method_14(this, emulateSlippage);
					OpenedDeals.Remove(openedDeal);
					OpenedDeals.Updated = true;
					ClosedDeals.Add(openedDeal);
					AddDealToSummary(openedDeal);
					openedDeal.hedgePair_0.lotsGenerated = false;
				}
				else
				{
					openedDeal.method_18(this, openedDeal.hedgePair_0.SlippageClose1, openedDeal.hedgePair_0.SlippageClose2, bool_4: true, openedDeal.double_0, openedDeal.double_1);
				}
				WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435330977) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435331033) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435371362) + num2.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435406992));
			}
			return;
		}
		int fixedProfit = openedDeal.hedgePair_0.FixedProfit;
		int pips4FixedProfit = openedDeal.hedgePair_0.Pips4FixedProfit;
		int trailingStep = openedDeal.hedgePair_0.TrailingStep;
		int fixedSL = openedDeal.hedgePair_0.FixedSL;
		double num4 = 0.0;
		if (fXOrder.StopPrice < 0.001)
		{
			num4 = (fXOrder.StopPrice = (openedDeal.hedgePair_0.AutoStop ? num : ((fXOrder.Side != 0) ? (double_ + (double)fixedSL * Math.Pow(10.0, -gClass.NumDigits)) : (double_ - (double)fixedSL * Math.Pow(10.0, -gClass.NumDigits)))));
			WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435330752) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330784) + num4.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435370599) + num2.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (num3 >= (double)pips4FixedProfit && fixedProfit != 0 && fXOrder.Side == ordSide.BUY && num2 > double_ + (double)fixedProfit * Math.Pow(10.0, -gClass.NumDigits))
		{
			num4 = double_ + (double)fixedProfit * Math.Pow(10.0, -gClass.NumDigits);
			if (fXOrder.StopPrice > 1E-05 && fXOrder.StopPrice < double_ && num4 > fXOrder.StopPrice)
			{
				fXOrder.StopPrice = num4;
				WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435330944) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + num4.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435308518) + num2.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
			}
		}
		if (num3 >= (double)pips4FixedProfit && fixedProfit != 0 && fXOrder.Side == ordSide.SELL && num2 < double_ - (double)fixedProfit * Math.Pow(10.0, -gClass.NumDigits))
		{
			num4 = double_ - (double)fixedProfit * Math.Pow(10.0, -gClass.NumDigits);
			if (fXOrder.StopPrice > 1E-05 && fXOrder.StopPrice > double_ && num4 < fXOrder.StopPrice)
			{
				fXOrder.StopPrice = num4;
				WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435330944) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + num4.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435307527) + num2.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
			}
		}
		if (fXOrder.StopPrice > 1E-05 && trailingStep != 0 && fXOrder.Side == ordSide.BUY && fXOrder.StopPrice > double_ && num2 > fXOrder.StopPrice + (double)trailingStep * Math.Pow(10.0, -gClass.NumDigits))
		{
			fXOrder.StopPrice = num2 - (double)trailingStep * Math.Pow(10.0, -gClass.NumDigits);
			WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + openedDeal.string_12 + Class439.smethod_0(-435330944) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435370703) + num2.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (fXOrder.StopPrice > 1E-05 && trailingStep != 0 && fXOrder.Side == ordSide.SELL && fXOrder.StopPrice < double_ && num2 < fXOrder.StopPrice - (double)trailingStep * Math.Pow(10.0, -gClass.NumDigits))
		{
			fXOrder.StopPrice = num2 + (double)trailingStep * Math.Pow(10.0, -gClass.NumDigits);
			WriteLog(Class439.smethod_0(-435373624) + openedDeal.hedgePair_0.PairLabel + Class439.smethod_0(-435330080) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330951) + num2.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
	}

	public void TrailVirtualDeal(GClass78 openedDeal, int side)
	{
		Class600 @class = new Class600();
		@class.gclass78_0 = openedDeal;
		if (@class.gclass78_0.hedgePair_0.Blocked || @class.gclass78_0.bool_2 || @class.gclass78_0.bool_3)
		{
			return;
		}
		GClass47 symbolByName = (@class.gclass78_0.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(@class.gclass78_0.string_7);
		GClass47 symbolByName2 = (@class.gclass78_0.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(@class.gclass78_0.string_8);
		if (symbolByName == null || symbolByName2 == null)
		{
			return;
		}
		FXOrder fXOrder = @class.gclass78_0.fxorder_0;
		GClass47 gClass = symbolByName;
		if (side == 2)
		{
			fXOrder = @class.gclass78_0.fxorder_1;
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
			num2 = (fXOrder.FillPrice - num) / Math.Pow(10.0, -gClass.NumDigits);
		}
		else
		{
			num = gClass.double_4;
			num2 = (num - fXOrder.FillPrice) / Math.Pow(10.0, -gClass.NumDigits);
		}
		if (num > 2.0 * fXOrder.FillPrice)
		{
			return;
		}
		double num3 = Math.Pow(10.0, -(gClass.NumDigits + 1));
		if (Math.Abs(num) < num3)
		{
			return;
		}
		OrderManagmentOptions orderManagmentOptions = ((side == 1) ? @class.gclass78_0.hedgePair_0.orderMngOptSide1 : @class.gclass78_0.hedgePair_0.orderMngOptSide2);
		bool flag = fXOrder.StopPrice > num3 && ((fXOrder.Side == ordSide.BUY && !(fXOrder.StopPrice < num)) || (fXOrder.Side == ordSide.SELL && fXOrder.StopPrice <= num));
		bool flag2 = fXOrder.LimitPrice > num3 && ((fXOrder.Side == ordSide.BUY && !(fXOrder.LimitPrice > num)) || (fXOrder.Side == ordSide.SELL && fXOrder.LimitPrice >= num));
		int num4 = ((side == 1) ? ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide1.OrderLifetime) : ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide2.OrderLifetime));
		int num5 = ((side == 1) ? @class.gclass78_0.hedgePair_0.orderMngOptSide1.DelayForOpenFast : @class.gclass78_0.hedgePair_0.orderMngOptSide2.DelayForOpenFast);
		double totalSeconds = (DateTime.Now - fXOrder.CreationDate).TotalSeconds;
		bool flag3 = num4 > 0 && totalSeconds > (double)num4;
		bool flag4 = num5 > 0 && (DateTime.Now - fXOrder.CreationDate).TotalMilliseconds > (double)num5;
		string text = ((side == 1) ? @class.gclass78_0.hedgePair_0.orderMngOptSide1.Priority : @class.gclass78_0.hedgePair_0.orderMngOptSide2.Priority);
		if (flag || flag2 || flag3 || flag4)
		{
			if ((flag2 && text == Class439.smethod_0(-435330564) && totalSeconds < (double)OrderLifeTime && @class.gclass78_0.int_5 == 1) || (flag2 && orderManagmentOptions.HybridTime > 0 && @class.gclass78_0.int_5 > 1 && totalSeconds < (double)orderManagmentOptions.HybridTime))
			{
				return;
			}
			string text2 = string.Empty;
			bool flag5 = false;
			if (flag)
			{
				text2 = Class439.smethod_0(-435330609) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330977) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330653) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330634) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435406992);
				if (num2 >= 0.0 && orderManagmentOptions.HedgeBreakeven)
				{
					flag5 = true;
				}
				if (num2 < 0.0 && orderManagmentOptions.HedgeSL)
				{
					flag5 = true;
				}
			}
			if (flag2)
			{
				text2 = Class439.smethod_0(-435330609) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330977) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330657) + fXOrder.LimitPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330634) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435406992);
			}
			if (flag3)
			{
				text2 = Class439.smethod_0(-435330609) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330977) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330720);
			}
			if (flag4)
			{
				text2 = Class439.smethod_0(-435330609) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330977) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435307556);
			}
			if (@class.gclass78_0.hedgePair_0.EmulatorMode)
			{
				WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435326131));
				@class.gclass78_0.method_14(this, emulateSlippage);
				OpenedDeals.Remove(@class.gclass78_0);
				OpenedDeals.Updated = true;
				ClosedDeals.Add(@class.gclass78_0);
				AddDealToSummary(@class.gclass78_0);
				@class.gclass78_0.hedgePair_0.lotsGenerated = false;
			}
			else if (orderManagmentOptions.PartialCloseEnabled && orderManagmentOptions.partialCloseLevels.Count > 0 && (flag2 || (flag5 && flag)))
			{
				double num6 = @class.gclass78_0.fxorder_0.Volume;
				double num7 = @class.gclass78_0.fxorder_1.Volume;
				if (side == 1)
				{
					num6 = FXOrder.NormalizeLots(@class.gclass78_0.fxorder_0.Volume, orderManagmentOptions.LotStep, orderManagmentOptions.MinLot);
				}
				if (side == 2)
				{
					num7 = FXOrder.NormalizeLots(@class.gclass78_0.fxorder_1.Volume, orderManagmentOptions.LotStep, orderManagmentOptions.MinLot);
				}
				PartialCloseLevel partialCloseLevel = orderManagmentOptions.partialCloseLevels.FirstOrDefault(@class.method_0);
				double num8 = @class.gclass78_0.double_24 - @class.gclass78_0.double_26;
				double num9 = @class.gclass78_0.double_25 - @class.gclass78_0.double_27;
				if (partialCloseLevel != null)
				{
					num6 = FXOrder.NormalizeLots(@class.gclass78_0.double_24 * (double)partialCloseLevel.percent / 100.0, orderManagmentOptions.LotStep, orderManagmentOptions.MinLot);
					num7 = FXOrder.NormalizeLots(@class.gclass78_0.double_25 * (double)partialCloseLevel.percent / 100.0, orderManagmentOptions.LotStep, orderManagmentOptions.MinLot);
					if (partialCloseLevel.level == orderManagmentOptions.partialCloseLevels.Count)
					{
						num6 = num8;
						num7 = num9;
					}
				}
				if (side == 1)
				{
					@class.gclass78_0.double_0 -= num6;
					@class.gclass78_0.double_1 -= num7;
					@class.gclass78_0.double_26 += num6;
					@class.gclass78_0.double_27 += num7;
					@class.gclass78_0.int_5++;
					if (@class.gclass78_0.fxorder_0 != null)
					{
						@class.gclass78_0.fxorder_0.Volume -= num6;
						@class.gclass78_0.fxorder_0.CreationDate = DateTime.Now;
					}
					GClass78 gClass2 = new GClass78(@class.gclass78_0);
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
					gClass2.string_2 = gClass2.string_1;
					gClass2.fxsession_1 = gClass2.fxsession_0;
					gClass2.string_8 = orderManagmentOptions.HedgeSymbol;
					PendingDeals.Add(gClass2);
					PendingDeals.Updated = true;
					WriteLog(Class439.smethod_0(-435373624) + gClass2.hedgePair_0.PairLabel + Class439.smethod_0(-435330082) + gClass2.string_12 + Class439.smethod_0(-435325121) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330139));
					if (@class.gclass78_0.double_0 <= 0.0 || @class.gclass78_0.double_1 <= 0.0)
					{
						OpenedDeals.Remove(@class.gclass78_0);
						OpenedDeals.Updated = true;
					}
					fXOrder.StopPrice = 0.0;
					fXOrder.LimitPrice = 0.0;
					OpenSecondLeg(2, gClass2, openWithMarket: true);
				}
				else
				{
					@class.gclass78_0.double_0 -= num6;
					@class.gclass78_0.double_1 -= num7;
					@class.gclass78_0.double_26 += num6;
					@class.gclass78_0.double_27 += num7;
					@class.gclass78_0.int_5++;
					if (@class.gclass78_0.fxorder_1 != null)
					{
						@class.gclass78_0.fxorder_1.Volume -= num7;
						@class.gclass78_0.fxorder_1.CreationDate = DateTime.Now;
					}
					GClass78 gClass3 = new GClass78(@class.gclass78_0);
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
					gClass3.string_1 = gClass3.string_2;
					gClass3.fxsession_0 = gClass3.fxsession_1;
					gClass3.string_7 = orderManagmentOptions.HedgeSymbol;
					PendingDeals.Add(gClass3);
					PendingDeals.Updated = true;
					WriteLog(Class439.smethod_0(-435373624) + gClass3.hedgePair_0.PairLabel + Class439.smethod_0(-435330082) + gClass3.string_12 + Class439.smethod_0(-435325121) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330139));
					if (@class.gclass78_0.double_0 <= 0.0 || @class.gclass78_0.double_1 <= 0.0)
					{
						OpenedDeals.Remove(@class.gclass78_0);
						OpenedDeals.Updated = true;
					}
					fXOrder.StopPrice = 0.0;
					fXOrder.LimitPrice = 0.0;
					OpenSecondLeg(1, gClass3, openWithMarket: true);
				}
			}
			else if (flag2)
			{
				if (side == 1)
				{
					@class.gclass78_0.fxorder_1 = null;
					@class.gclass78_0.double_3 = 0.0;
					@class.gclass78_0.string_4 = string.Empty;
					@class.gclass78_0.dateTime_1 = DateTime.Now;
					@class.gclass78_0.double_5 = 0.0;
					@class.gclass78_0.bool_3 = true;
					@class.gclass78_0.string_2 = @class.gclass78_0.string_1;
					@class.gclass78_0.fxsession_1 = @class.gclass78_0.fxsession_0;
					@class.gclass78_0.string_8 = orderManagmentOptions.HedgeSymbol;
					OpenSecondLeg(2, @class.gclass78_0, openWithMarket: true);
				}
				else
				{
					@class.gclass78_0.fxorder_0 = null;
					@class.gclass78_0.double_2 = 0.0;
					@class.gclass78_0.string_3 = string.Empty;
					@class.gclass78_0.dateTime_0 = DateTime.Now;
					@class.gclass78_0.double_4 = 0.0;
					@class.gclass78_0.bool_2 = true;
					@class.gclass78_0.string_1 = @class.gclass78_0.string_2;
					@class.gclass78_0.fxsession_0 = @class.gclass78_0.fxsession_1;
					@class.gclass78_0.string_7 = orderManagmentOptions.HedgeSymbol;
					OpenSecondLeg(1, @class.gclass78_0, openWithMarket: true);
				}
			}
			else
			{
				@class.gclass78_0.method_15(this);
			}
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435364357) + text2);
			return;
		}
		int num10 = ((side == 1) ? ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide1.MinProfit) : ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide2.MinProfit));
		int num11 = ((side == 1) ? ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide1.TP) : ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide2.TP));
		int num12 = ((side == 1) ? ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide1.TrailingStep) : ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide2.TrailingStep));
		int num13 = ((side == 1) ? ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide1.SL) : ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide2.SL));
		bool flag6 = ((side == 1) ? @class.gclass78_0.hedgePair_0.orderMngOptSide1.MovetoBreakEven : @class.gclass78_0.hedgePair_0.orderMngOptSide2.MovetoBreakEven);
		int num14 = ((side == 1) ? ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide1.BreakevenLevel) : ((int)@class.gclass78_0.hedgePair_0.orderMngOptSide2.BreakevenLevel));
		double num15 = ((side == 1) ? (@class.gclass78_0.hedgePair_0.TradeComission1 * Math.Pow(10.0, -gClass.NumDigits)) : (@class.gclass78_0.hedgePair_0.TradeComission2 * Math.Pow(10.0, -gClass.NumDigits)));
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
		if (side == 1 && @class.gclass78_0.hedgePair_0.orderMngOptSide1.trailingUnits == Class439.smethod_0(-435370554))
		{
			double num18 = fXOrder.FillPrice * @class.gclass78_0.hedgePair_0.orderMngOptSide1.SL / 100.0;
			double num19 = fXOrder.FillPrice * @class.gclass78_0.hedgePair_0.orderMngOptSide1.TP / 100.0;
			double num20 = fXOrder.FillPrice * @class.gclass78_0.hedgePair_0.orderMngOptSide1.MinProfit / 100.0;
			double num21 = num * @class.gclass78_0.hedgePair_0.orderMngOptSide1.TrailingStep / 100.0;
			double num22 = fXOrder.FillPrice * @class.gclass78_0.hedgePair_0.orderMngOptSide1.BreakevenLevel / 100.0;
			num13 = (int)(num18 / Math.Pow(10.0, -gClass.NumDigits));
			num11 = (int)(num19 / Math.Pow(10.0, -gClass.NumDigits));
			num10 = (int)(num20 / Math.Pow(10.0, -gClass.NumDigits));
			num12 = (int)(num21 / Math.Pow(10.0, -gClass.NumDigits));
			num14 = (int)(num22 / Math.Pow(10.0, -gClass.NumDigits));
		}
		if (side == 2 && @class.gclass78_0.hedgePair_0.orderMngOptSide2.trailingUnits == Class439.smethod_0(-435370554))
		{
			double num23 = fXOrder.FillPrice * @class.gclass78_0.hedgePair_0.orderMngOptSide2.SL / 100.0;
			double num24 = fXOrder.FillPrice * @class.gclass78_0.hedgePair_0.orderMngOptSide2.TP / 100.0;
			double num25 = fXOrder.FillPrice * @class.gclass78_0.hedgePair_0.orderMngOptSide2.MinProfit / 100.0;
			double num26 = num * @class.gclass78_0.hedgePair_0.orderMngOptSide2.TrailingStep / 100.0;
			double num27 = fXOrder.FillPrice * @class.gclass78_0.hedgePair_0.orderMngOptSide2.BreakevenLevel / 100.0;
			num13 = (int)(num23 / Math.Pow(10.0, -gClass.NumDigits));
			num11 = (int)(num24 / Math.Pow(10.0, -gClass.NumDigits));
			num10 = (int)(num25 / Math.Pow(10.0, -gClass.NumDigits));
			num12 = (int)(num26 / Math.Pow(10.0, -gClass.NumDigits));
			num14 = (int)(num27 / Math.Pow(10.0, -gClass.NumDigits));
		}
		if (num13 > 0 && fXOrder.StopPrice < num3)
		{
			double num28 = fXOrder.FillPrice;
			if (@class.gclass78_0.int_5 > 1)
			{
				num28 = num;
			}
			num16 = (fXOrder.StopPrice = ((fXOrder.Side != 0) ? (num28 + (double)num13 * Math.Pow(10.0, -gClass.NumDigits)) : (num28 - (double)num13 * Math.Pow(10.0, -gClass.NumDigits))));
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330752) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330784) + num16.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330807) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (num11 > 0 && fXOrder.LimitPrice < num3)
		{
			num17 = (fXOrder.LimitPrice = ((fXOrder.Side != 0) ? (fXOrder.FillPrice - (double)num11 * Math.Pow(10.0, -gClass.NumDigits)) : (fXOrder.FillPrice + (double)num11 * Math.Pow(10.0, -gClass.NumDigits))));
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330800) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330784) + num17.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330807) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (flag6 && num2 >= (double)num10 && fXOrder.StopPrice > num3 && fXOrder.Side == ordSide.BUY && fXOrder.StopPrice != fXOrder.FillPrice + num15 + (double)num14 * Math.Pow(10.0, -gClass.NumDigits))
		{
			fXOrder.StopPrice = fXOrder.FillPrice + num15 + (double)num14 * Math.Pow(10.0, -gClass.NumDigits);
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330832) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330899) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (flag6 && num2 >= (double)num10 && fXOrder.StopPrice > num3 && fXOrder.Side == ordSide.SELL && fXOrder.StopPrice != fXOrder.FillPrice - num15 - (double)num14 * Math.Pow(10.0, -gClass.NumDigits))
		{
			fXOrder.StopPrice = fXOrder.FillPrice - num15 - (double)num14 * Math.Pow(10.0, -gClass.NumDigits);
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330944) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330899) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (!flag6 && num2 >= (double)num10 && fXOrder.StopPrice > num3 && num12 > 0 && fXOrder.Side == ordSide.BUY && num > fXOrder.StopPrice + (double)num12 * Math.Pow(10.0, -gClass.NumDigits))
		{
			fXOrder.StopPrice = num - (double)num12 * Math.Pow(10.0, -gClass.NumDigits);
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330832) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330951) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
		if (!flag6 && num2 >= (double)num10 && fXOrder.StopPrice > num3 && num12 > 0 && fXOrder.Side == ordSide.SELL && num < fXOrder.StopPrice - (double)num12 * Math.Pow(10.0, -gClass.NumDigits))
		{
			fXOrder.StopPrice = num + (double)num12 * Math.Pow(10.0, -gClass.NumDigits);
			WriteLog(Class439.smethod_0(-435373624) + @class.gclass78_0.hedgePair_0.PairLabel + Class439.smethod_0(-435326094) + @class.gclass78_0.string_12 + Class439.smethod_0(-435330944) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435330858) + fXOrder.StopPrice.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits) + Class439.smethod_0(-435330951) + num.ToString(Class439.smethod_0(-435409133) + gClass.NumDigits));
		}
	}

	public GClass78 SearchForSourcedeal(FXSession session, FXOrder Order)
	{
		if (session != FXSession1 && session != FXSession2)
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
		GClass78 gClass;
		while (true)
		{
			if (num < dealRecordsList.Count)
			{
				gClass = dealRecordsList[num];
				if (gClass != null)
				{
					if (gClass.fxorder_0 != null && session == gClass.fxsession_0 && gClass.fxorder_0.ClientOrderId == Order.ClientOrderId)
					{
						return gClass;
					}
					if (gClass.fxorder_1 != null && session == gClass.fxsession_1 && gClass.fxorder_1.ClientOrderId == Order.ClientOrderId)
					{
						return gClass;
					}
					if (session == gClass.fxsession_0 && gClass.fxorder_2 != null && gClass.fxorder_2.ClientOrderId == Order.ClientOrderId)
					{
						return gClass;
					}
					if (session == gClass.fxsession_1 && gClass.fxorder_3 != null && gClass.fxorder_3.ClientOrderId == Order.ClientOrderId)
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

	public void OpenSecondLeg(int leg_num, GClass78 sourceDeal, bool openWithMarket, double lots = 0.0)
	{
		if (leg_num == 1)
		{
			if (sourceDeal.hedgePair_0.VirtualMode1 && !sourceDeal.bool_2)
			{
				return;
			}
			FXOrder fXOrder = new FXOrder();
			fXOrder.Symbol = sourceDeal.string_7;
			if (lots == 0.0)
			{
				fXOrder.Volume = sourceDeal.double_0;
			}
			else
			{
				fXOrder.Volume = lots;
			}
			GClass47 symbolByName = (sourceDeal.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(sourceDeal.string_7);
			if (symbolByName == null)
			{
				return;
			}
			if (sourceDeal.string_5 == Class439.smethod_0(-435416935))
			{
				fXOrder.Side = ordSide.BUY;
				fXOrder.RequestedPrice = symbolByName.double_5;
				fXOrder.LimitPrice = symbolByName.double_5 + sourceDeal.hedgePair_0.SlippageOpen1 * symbolByName.double_1;
			}
			else
			{
				fXOrder.Side = ordSide.SELL;
				fXOrder.RequestedPrice = symbolByName.double_4;
				fXOrder.LimitPrice = symbolByName.double_4 - sourceDeal.hedgePair_0.SlippageOpen1 * symbolByName.double_1;
			}
			sourceDeal.double_18 = fXOrder.RequestedPrice;
			if (OpenWithLimitOrders1 && !openWithMarket)
			{
				fXOrder.Type = ordType.LIMIT;
				if (fXOrder.Side == ordSide.BUY)
				{
					fXOrder.LimitPrice = fXOrder.RequestedPrice + sourceDeal.hedgePair_0.SlippageOpen1 * symbolByName.double_1;
				}
				else
				{
					fXOrder.LimitPrice = fXOrder.RequestedPrice - sourceDeal.hedgePair_0.SlippageOpen1 * symbolByName.double_1;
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
		fXOrder2.Symbol = sourceDeal.string_8;
		if (lots == 0.0)
		{
			fXOrder2.Volume = sourceDeal.double_1;
		}
		else
		{
			fXOrder2.Volume = lots;
		}
		GClass47 symbolByName2 = (sourceDeal.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(sourceDeal.string_8);
		if (symbolByName2 == null)
		{
			return;
		}
		if (sourceDeal.string_6 == Class439.smethod_0(-435416935))
		{
			fXOrder2.Side = ordSide.BUY;
			fXOrder2.RequestedPrice = symbolByName2.double_5;
			fXOrder2.LimitPrice = symbolByName2.double_5 + sourceDeal.hedgePair_0.SlippageOpen2 * symbolByName2.double_1;
		}
		else
		{
			fXOrder2.Side = ordSide.SELL;
			fXOrder2.RequestedPrice = symbolByName2.double_4;
			fXOrder2.LimitPrice = symbolByName2.double_4 + sourceDeal.hedgePair_0.SlippageOpen2 * symbolByName2.double_1;
		}
		sourceDeal.double_19 = fXOrder2.RequestedPrice;
		if (OpenWithLimitOrders2 && !openWithMarket)
		{
			fXOrder2.Type = ordType.LIMIT;
			if (fXOrder2.Side == ordSide.BUY)
			{
				fXOrder2.LimitPrice = fXOrder2.RequestedPrice + sourceDeal.hedgePair_0.SlippageOpen2 * symbolByName2.double_1;
			}
			else
			{
				fXOrder2.LimitPrice = fXOrder2.RequestedPrice - sourceDeal.hedgePair_0.SlippageOpen2 * symbolByName2.double_1;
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

	public void CloseSecondLeg(int leg_num, GClass78 sourceDeal, double lots = 0.0, int delay = 0)
	{
		HedgePair hedgePair_ = sourceDeal.hedgePair_0;
		double slippageClose = hedgePair_.SlippageClose1;
		double slippageClose2 = hedgePair_.SlippageClose2;
		GClass47 symbolByName = (sourceDeal.fxsession_0.QuotesSession as GInterface0).GetSymbolByName(sourceDeal.string_7);
		GClass47 symbolByName2 = (sourceDeal.fxsession_1.QuotesSession as GInterface0).GetSymbolByName(sourceDeal.string_8);
		if (symbolByName == null || symbolByName2 == null)
		{
			return;
		}
		double double_ = (symbolByName.double_5 - symbolByName.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
		double double_2 = (symbolByName2.double_5 - symbolByName2.double_4) / Math.Min(symbolByName.double_1, symbolByName2.double_1);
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
			double num = hedgePair_.SlippageClose1 * symbolByName.double_1;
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
			if (CloseWithLimitOrders1)
			{
				fXOrder.Type = ordType.LIMIT;
				fXOrder.TimeInForce = ordTimeInForce.FOK;
				if (fXOrder.Side == ordSide.BUY)
				{
					fXOrder.LimitPrice = symbolByName.double_5 + slippageClose * symbolByName.double_1;
				}
				else
				{
					fXOrder.LimitPrice = symbolByName.double_4 - slippageClose * symbolByName.double_1;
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
			if (delay > 0)
			{
				fXOrder.Status = ordStatus.PENDING;
				Thread.Sleep(delay);
			}
			fXOrder.CreationDate = DateTime.Now;
			if (fXOrder.Side == ordSide.BUY)
			{
				fXOrder.RequestedPrice = symbolByName2.double_5;
			}
			else
			{
				fXOrder.RequestedPrice = symbolByName2.double_4;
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
		double num2 = hedgePair_.SlippageClose2 * symbolByName2.double_1;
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
		if (CloseWithLimitOrders2)
		{
			fXOrder2.Type = ordType.LIMIT;
			fXOrder2.TimeInForce = ordTimeInForce.FOK;
			if (fXOrder2.Side == ordSide.BUY)
			{
				fXOrder2.LimitPrice = symbolByName2.double_5 + slippageClose2 * symbolByName2.double_1;
			}
			else
			{
				fXOrder2.LimitPrice = symbolByName2.double_4 - slippageClose2 * symbolByName2.double_1;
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
		if (delay > 0)
		{
			fXOrder2.Status = ordStatus.PENDING;
			Thread.Sleep(delay);
		}
		fXOrder2.CreationDate = DateTime.Now;
		if (fXOrder2.Side == ordSide.BUY)
		{
			fXOrder2.RequestedPrice = symbolByName2.double_5;
		}
		else
		{
			fXOrder2.RequestedPrice = symbolByName2.double_4;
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
		if ((FXSession1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (FXSession2.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (FXSession1.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED && (FXSession2.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
		{
			new Thread(method_10).Start();
		}
	}

	public void CheckForCloseAll()
	{
		if (CheckForCloseAllTime())
		{
			if (OpenedDeals.Count > 0 && !bool_25)
			{
				bool_25 = true;
				WriteLog(Class439.smethod_0(-435330154));
				CloseAllPositions();
			}
			else
			{
				bool_25 = false;
			}
		}
	}

	public void CheckForRandomClose()
	{
		if (!RandomClose || (FXSession1.QuotesSession as GInterface0).Status != 0 || (FXSession2.QuotesSession as GInterface0).Status != 0 || (FXSession1.TradeSession as GInterface0).Status != 0 || (FXSession2.TradeSession as GInterface0).Status != 0)
		{
			return;
		}
		for (int i = 0; i < OpenedDeals.Count; i++)
		{
			GClass78 gClass = OpenedDeals[i];
			if (gClass.dateTime_5 != DateTime.MinValue && DateTime.Now > gClass.dateTime_5 && gClass.fxorder_2 == null && gClass.fxorder_3 == null)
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
					gClass.hedgePair_0.lotsGenerated = false;
				}
				else
				{
					gClass.method_15(this);
				}
			}
		}
	}

	private void method_7(int int_16)
	{
		FXSession fXSession = ((int_16 == 1) ? FXSession1 : FXSession2);
		if (!enabled || fXSession == null || (fXSession.quoteConnectionType != SessionType.MT4 && fXSession.quoteConnectionType != SessionType.MT5) || (fXSession.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		for (int i = 0; i < OpenedDeals.Count; i++)
		{
			if (OpenedDeals[i].fxorder_2 != null || OpenedDeals[i].fxorder_3 != null || (OpenedDeals[i].hedgePair_0 != null && OpenedDeals[i].hedgePair_0.EmulatorMode) || (int_16 == 1 && OpenedDeals[i].hedgePair_0.VirtualMode1) || (int_16 == 2 && OpenedDeals[i].hedgePair_0.VirtualMode2))
			{
				continue;
			}
			FXOrder fXOrder = ((int_16 == 1) ? OpenedDeals[i].fxorder_0 : OpenedDeals[i].fxorder_1);
			if (fXSession.quoteConnectionType == SessionType.MT4 && GClass13.smethod_8(fXSession.QuotesSession as GClass28, fXOrder, null))
			{
				WriteLog(Class439.smethod_0(-435330609) + OpenedDeals[i].string_12 + Class439.smethod_0(-435406247) + fXOrder?.ToString() + Class439.smethod_0(-435330302));
				OpenedDeals[i].bool_0 = true;
				if (int_16 == 1)
				{
					OpenedDeals[i].fxorder_2 = OpenedDeals[i].fxorder_0;
				}
				else
				{
					OpenedDeals[i].fxorder_3 = OpenedDeals[i].fxorder_1;
				}
				OpenedDeals[i].method_15(this);
			}
			if (fXSession.quoteConnectionType == SessionType.MT5 && GClass13.smethod_9(fXSession.QuotesSession as GClass31, fXOrder, null))
			{
				WriteLog(Class439.smethod_0(-435330609) + OpenedDeals[i].string_12 + Class439.smethod_0(-435406247) + fXOrder?.ToString() + Class439.smethod_0(-435330302));
				OpenedDeals[i].bool_0 = true;
				if (int_16 == 1)
				{
					OpenedDeals[i].fxorder_2 = OpenedDeals[i].fxorder_0;
				}
				else
				{
					OpenedDeals[i].fxorder_3 = OpenedDeals[i].fxorder_1;
				}
				OpenedDeals[i].method_15(this);
			}
		}
	}

	public double GetTotalEquity()
	{
		if (FXSession1 == FXSession2 && FXSession1.QuotesSession != null)
		{
			return (FXSession1.QuotesSession as GInterface0).GetEquity();
		}
		if (FXSession1 != null && FXSession2 != null && FXSession1.QuotesSession != null && FXSession2.QuotesSession != null)
		{
			return (FXSession1.QuotesSession as GInterface0).GetEquity() + (FXSession2.QuotesSession as GInterface0).GetEquity();
		}
		return 0.0;
	}

	public string getEquityPerBroker()
	{
		if (FXSession1 == FXSession2 && FXSession1.QuotesSession != null)
		{
			return (FXSession1.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441));
		}
		if (FXSession1 != null && FXSession2 != null && FXSession1.QuotesSession != null && FXSession2.QuotesSession != null)
		{
			return (FXSession1.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435388342) + (FXSession2.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441));
		}
		return string.Empty;
	}

	public string getEquityPercentPerBroker()
	{
		double totalEquity = GetTotalEquity();
		if (FXSession1 == FXSession2)
		{
			return Class439.smethod_0(-435330319);
		}
		if (FXSession1 != null && FXSession2 != null && FXSession1.QuotesSession != null && FXSession2.QuotesSession != null)
		{
			return (100.0 * (FXSession1.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435388342) + (100.0 * (FXSession2.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051));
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
				num += ((IEnumerable<GClass78>)OpenedDeals).Sum((Func<GClass78, double>)Class599.class599_0.method_2);
			}
		}
		catch
		{
		}
		return num;
	}

	public bool AllConnected()
	{
		if (FXSession1 != null && FXSession1.QuotesSession != null && FXSession1.TradeSession != null)
		{
			if (FXSession2 != null && FXSession2.QuotesSession != null && FXSession2.TradeSession != null)
			{
				if ((FXSession1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (FXSession2.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (FXSession1.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED)
				{
					return (FXSession2.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private void method_8()
	{
		try
		{
			foreach (HedgePair pairs in PairsList)
			{
				if (!pairs.RecalcOffsets || pairs.Recalculating)
				{
					continue;
				}
				DateTime dateTime = pairs.LastOffsetCalculationTime.AddMinutes(OffsetCalcPeriod);
				if (DateTime.Now > dateTime && pairs.Ticks1.Count > 0 && pairs.Ticks2.Count > 0 && (DateTime.Now - pairs.LastOffsetCalculationTime).TotalSeconds >= (double)OffsetCalcInterval)
				{
					string Message = string.Empty;
					GClass47 symbolByName = (FXSession1.QuotesSession as GInterface0).GetSymbolByName(pairs.SymbolNameOn1);
					GClass47 symbolByName2 = (FXSession2.QuotesSession as GInterface0).GetSymbolByName(pairs.SymbolNameOn2);
					double offset = pairs.Offset;
					pairs.Recalculating = true;
					pairs.offsetsRecalculated = pairs.RecalculateOffsets(this, OffsetCalcMinticks, Math.Max(symbolByName.NumDigits, symbolByName2.NumDigits), out Message);
					if (pairs.offsetsRecalculated && offset != 0.0)
					{
						pairs.OffsetDeviation = Math.Abs(offset - pairs.Offset);
					}
					pairs.Recalculating = false;
					if (VerboseToLog)
					{
						WriteLog(Class439.smethod_0(-435373624) + pairs.PairLabel + Class439.smethod_0(-435330344) + Message);
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_9()
	{
		GClass30.smethod_12(label, ActivityLog, string.Empty, bool_0: true);
	}

	private void method_10()
	{
		Cursor.Current = Cursors.WaitCursor;
		for (int i = 0; i < OpenedDeals.Count; i++)
		{
			GClass78 gClass = OpenedDeals[i];
			if (gClass.fxorder_2 != null || gClass.fxorder_3 != null)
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
					gClass.hedgePair_0.lotsGenerated = false;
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
