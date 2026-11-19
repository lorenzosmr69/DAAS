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
using RegistryUtilities;

namespace DAAS.Strategies.LPooling;

public partial class LPoolingStrategy : RegistrySaver, GInterface3
{
	private sealed class Class613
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
			return fxorder_1.APIclientId == fxorder_0.APIclientId;
		}

		internal bool method_3(FXOrder fxorder_1)
		{
			return fxorder_1.APIclientId == fxorder_0.APIclientId;
		}

		internal bool method_4(FXOrder fxorder_1)
		{
			return fxorder_1.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_5(FXOrder fxorder_1)
		{
			return fxorder_1.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_6(FXOrder fxorder_1)
		{
			return fxorder_1.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_7(FXOrder fxorder_1)
		{
			return fxorder_1.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_8(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_9(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_10(TLPoolingInstrument tlpoolingInstrument_0)
		{
			return tlpoolingInstrument_0.tempId1 == fxorder_0.ClientOrderId;
		}

		internal bool method_11(FXOrder fxorder_1)
		{
			if (fxorder_1.ClientOrderId == fxorder_0.ClientOrderId)
			{
				return fxorder_1.Symbol == fxorder_0.Symbol;
			}
			return false;
		}

		internal bool method_12(FXOrder fxorder_1)
		{
			return fxorder_1.CloseOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_13(FXOrder fxorder_1)
		{
			return fxorder_1.APIclientId == fxorder_0.APIclientId;
		}

		internal bool method_14(FXOrder fxorder_1)
		{
			return fxorder_1.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_15(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_16(FXOrder fxorder_1)
		{
			return fxorder_1.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_17(TLPoolingInstrument tlpoolingInstrument_0)
		{
			return tlpoolingInstrument_0.tempId2 == fxorder_0.ClientOrderId;
		}

		internal bool method_18(FXOrder fxorder_1)
		{
			if (fxorder_1.ClientOrderId == fxorder_0.ClientOrderId)
			{
				return fxorder_1.Symbol == fxorder_0.Symbol;
			}
			return false;
		}

		internal bool method_19(FXOrder fxorder_1)
		{
			return fxorder_1.CloseOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_20(FXOrder fxorder_1)
		{
			return fxorder_1.APIclientId == fxorder_0.APIclientId;
		}

		internal bool method_21(FXOrder fxorder_1)
		{
			return fxorder_1.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}
	}

	private sealed class Class614
	{
		public FXOrder fxorder_0;

		internal bool method_0(TLPoolingInstrument tlpoolingInstrument_0)
		{
			return tlpoolingInstrument_0.tempId1 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class615
	{
		public LPoolingStrategy lpoolingStrategy_0;

		public int int_0;

		public Func<FXOrder, bool> func_0;

		public Func<FXOrder, bool> func_1;

		public Func<FXOrder, bool> func_2;

		public Func<FXOrder, bool> func_3;

		internal bool method_0(FXOrder fxorder_0)
		{
			return (DateTime.Now - fxorder_0.CreationDate).TotalSeconds > (double)lpoolingStrategy_0.lstInstruments[int_0].MinTime;
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			return fxorder_0.PipsProfit(lpoolingStrategy_0.lstInstruments[int_0].CurrBid1, lpoolingStrategy_0.lstInstruments[int_0].CurrAsk1, Math.Pow(10.0, -lpoolingStrategy_0.lstInstruments[int_0].Digits)) > (double)lpoolingStrategy_0.lstInstruments[int_0].MinPips;
		}

		internal bool method_2(FXOrder fxorder_0)
		{
			return fxorder_0.Comment == lpoolingStrategy_0.lstInstruments[int_0].Comment;
		}

		internal bool method_3(FXOrder fxorder_0)
		{
			return fxorder_0.Comment == lpoolingStrategy_0.lstInstruments[int_0].Comment;
		}
	}

	[Serializable]
	private sealed class Class616
	{
		public static readonly Class616 class616_0 = new Class616();

		public static Func<FXOrder, double> func_0;

		public static Func<FXOrder, double> func_1;

		public static Func<FXOrder, double> func_2;

		public static Func<FXOrder, double> func_3;

		public static Func<FXOrder, double> func_4;

		public static Comparison<TLPoolingInstrument> comparison_0;

		public static Predicate<GClass47> predicate_0;

		public static Predicate<GClass47> predicate_1;

		internal double method_0(FXOrder fxorder_0)
		{
			return fxorder_0.Volume;
		}

		internal double method_1(FXOrder fxorder_0)
		{
			return fxorder_0.Volume;
		}

		internal double method_2(FXOrder fxorder_0)
		{
			return fxorder_0.Volume;
		}

		internal double method_3(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}

		internal double method_4(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}

		internal int method_5(TLPoolingInstrument tlpoolingInstrument_0, TLPoolingInstrument tlpoolingInstrument_1)
		{
			return tlpoolingInstrument_0.Name.CompareTo(tlpoolingInstrument_1.Name);
		}

		internal bool method_6(GClass47 gclass47_0)
		{
			return gclass47_0.Name.Contains(Class439.smethod_0(-435412735));
		}

		internal bool method_7(GClass47 gclass47_0)
		{
			return gclass47_0.Name.Contains(Class439.smethod_0(-435412735));
		}
	}

	private sealed class Class617
	{
		public int int_0;

		public TLPoolingInstrument tlpoolingInstrument_0;

		public LPoolingStrategy lpoolingStrategy_0;

		internal void method_0()
		{
			lpoolingStrategy_0.OpenInitialLock(tlpoolingInstrument_0, int_0, background: true);
		}
	}

	private sealed class Class618
	{
		public FXOrder fxorder_0;

		internal bool method_0(TLPoolingInstrument tlpoolingInstrument_0)
		{
			return tlpoolingInstrument_0.tempId2 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class619
	{
		public FXOrder fxorder_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == fxorder_0.Symbol;
		}
	}

	private List<PendingAlert> list_0;

	private double double_0;

	private bool bool_0;

	private bool bool_1 = true;

	private string string_0 = string.Empty;

	private StrategyStatus strategyStatus_0 = StrategyStatus.Stopped;

	private StrategyType strategyType_0 = StrategyType.LPooling;

	private int int_0;

	private int int_1;

	private bool bool_2;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private string string_3 = string.Empty;

	private bool bool_3;

	private bool bool_4;

	private bool bool_5;

	private int int_2 = 100;

	private int int_3 = 100;

	private int int_4 = 10;

	private int int_5 = 10;

	private string string_4 = string.Empty;

	private string string_5 = string.Empty;

	private string string_6 = string.Empty;

	private string string_7 = string.Empty;

	private TimeSpan timeSpan_0 = TimeSpan.Zero;

	private TimeSpan timeSpan_1 = TimeSpan.Zero;

	private bool bool_6;

	private bool bool_7;

	private bool bool_8 = true;

	private bool bool_9;

	private bool bool_10;

	private bool bool_11;

	private TimeSpan timeSpan_2 = new TimeSpan(0, 0, 0);

	private int int_6 = 3;

	private int int_7 = 3;

	private int int_8;

	private double double_1;

	private bool bool_12;

	private int int_9;

	private int int_10;

	private double double_2;

	private double double_3;

	private int int_11 = 2;

	private int int_12 = 60;

	private int int_13;

	private bool bool_13;

	private int int_14 = 2;

	private int int_15 = 60;

	private int int_16;

	private bool bool_14;

	public FXSession FastSession;

	public FXSession SlowSession1;

	public FXSession SlowSession2;

	public List<FXOrder> lstOpenedOrders1;

	public List<FXOrder> lstOrdersSent1;

	public List<FXOrder> lstHistoryOrders1;

	public List<FXOrder> lstOpenedOrders2;

	public List<FXOrder> lstOrdersSent2;

	public List<FXOrder> lstHistoryOrders2;

	public List<TLPoolingInstrument> lstInstruments;

	public List<string> ActivityLog;

	public List<string> MappingList1;

	public List<string> MappingList2;

	public bool NewOrder;

	public DateTime OrderSentTime;

	private int int_17;

	private GForm41 gform41_0;

	private object object_0 = new object();

	public DateTime orderLastSentTime1 = DateTime.MinValue;

	public DateTime orderLastSentTime2 = DateTime.MinValue;

	public bool CloseAll;

	private System.Timers.Timer timer_0;

	public bool useSlash1;

	public bool useSlash2;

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

	public string SlowSessionName1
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

	public string SlowSessionName2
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

	public bool allowEquityLoss1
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

	public bool allowEquityLoss2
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

	public int arbCounterRefreshDelay1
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

	public int arbCounterRefreshDelay2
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

	public int pauseAfterArb1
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

	public int pauseAfterArb2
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

	public string suffix1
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

	public string suffix2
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

	public string Mapping1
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

	public string Mapping2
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

	public bool CloseOnMonday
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

	public bool CloseOnTuesday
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

	public bool CloseOnWednesday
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

	public bool CloseOnThursday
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

	public bool CloseOnFriday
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

	public bool CloseOnSaturday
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

	public int PauseBtwCloseLocks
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

	public int PauseBtwOpenLocks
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

	public double MaxLotsTotal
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

	public bool EnableEquityControl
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

	public int MaxEquityLossPercent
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

	public int MaxEquityLossValue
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

	public double InitialEquity1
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

	public double InitialEquity2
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

	public int OffsetCalcPeriod1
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

	public int OffsetCalcInterval1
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

	public int OffsetCalcMinticks1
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

	public bool VerboseOffsetToLog1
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

	public int OffsetCalcPeriod2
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

	public int OffsetCalcInterval2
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

	public int OffsetCalcMinticks2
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

	public bool VerboseOffsetToLog2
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

	public LPoolingStrategy(List<PendingAlert> _pendingAlerts)
	{
		pendingAlerts = _pendingAlerts;
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		lstInstruments = new List<TLPoolingInstrument>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		ActivityLog = new List<string>();
		label = Class439.smethod_0(-435314203) + Guid.NewGuid().ToString();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		TimeSpan timeSpan = DateTime.Now - DateTime.UtcNow;
		CloseTime = new TimeSpan(0, 20, 30, 0) + timeSpan;
	}

	public LPoolingStrategy(LPoolingStrategy srcStrategy)
	{
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		lstInstruments = new List<TLPoolingInstrument>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		ActivityLog = new List<string>();
		timer_0 = new System.Timers.Timer(30000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		PropertyInfo[] properties = typeof(LPoolingStrategy).GetProperties();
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
			label = Class439.smethod_0(-435314203) + Guid.NewGuid().ToString();
		}
		for (int j = 0; j < srcStrategy.lstInstruments.Count; j++)
		{
			lstInstruments.Add(new TLPoolingInstrument(srcStrategy.lstInstruments[j]));
		}
		CreateMappingList(MappingList1, Mapping1);
		CreateMappingList(MappingList2, Mapping2);
		pendingAlerts = srcStrategy.pendingAlerts;
	}

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (status == StrategyStatus.Stopped)
		{
			return;
		}
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			if (!lstInstruments[i].Enabled)
			{
				continue;
			}
			if (lstInstruments[i].ProcessingOrder1 && (DateTime.Now - OrderSentTime).TotalSeconds > 60.0)
			{
				lstInstruments[i].ProcessingOrder1 = false;
			}
			if (lstInstruments[i].ProcessingOrder2 && (DateTime.Now - OrderSentTime).TotalSeconds > 60.0)
			{
				lstInstruments[i].ProcessingOrder2 = false;
			}
			if ((FastSession.QuotesSession as GInterface0).Status != 0 || !lstInstruments[i].OffsetCalc)
			{
				continue;
			}
			if (lstInstruments[i].OffsetCalcTimeStart1 != DateTime.MinValue && (DateTime.Now - lstInstruments[i].OffsetCalcTimeStart1).TotalSeconds > (double)OffsetCalcInterval1 && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast1).TotalMinutes > (double)OffsetCalcPeriod1)
			{
				if (!lstInstruments[i].RecalculateOffsets(1, OffsetCalcMinticks1, out var Message))
				{
					if (VerboseOffsetToLog1)
					{
						WriteLog(Message);
					}
				}
				else if (VerboseOffsetToLog1)
				{
					WriteLog(Message);
				}
			}
			if (lstInstruments[i].OffsetCalcTimeStart2 != DateTime.MinValue && (DateTime.Now - lstInstruments[i].OffsetCalcTimeStart2).TotalSeconds > (double)OffsetCalcInterval2 && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast2).TotalMinutes > (double)OffsetCalcPeriod2)
			{
				if (!lstInstruments[i].RecalculateOffsets(2, OffsetCalcMinticks2, out var Message2))
				{
					if (VerboseOffsetToLog2)
					{
						WriteLog(Message2);
					}
				}
				else if (VerboseOffsetToLog2)
				{
					WriteLog(Message2);
				}
			}
			if (lstInstruments[i].OffsetCalcTimeStart1 == DateTime.MinValue && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast1).TotalMinutes > (double)OffsetCalcPeriod1)
			{
				lstInstruments[i].OffsetCalcTimeStart1 = DateTime.Now;
			}
			if (lstInstruments[i].OffsetCalcTimeStart2 == DateTime.MinValue && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast2).TotalMinutes > (double)OffsetCalcPeriod2)
			{
				lstInstruments[i].OffsetCalcTimeStart2 = DateTime.Now;
			}
		}
		if (ActivityLog.Count > 1000)
		{
			Task.Factory.StartNew(method_9);
		}
		CheckEquity();
		method_3(1);
		method_3(2);
		CheckForOrphanOrders();
		CheckForOpenLocks();
		CheckForCloseLocks();
		CheckForHangedOrders();
		CheckForCloseAllTime();
		for (int j = 0; j < lstInstruments.Count; j++)
		{
			if (lstInstruments[j].CloseAll)
			{
				CheckInstrumentCloseAll(lstInstruments[j], null, null);
			}
		}
		CheckForCloseAll();
	}

	public void CheckEquity()
	{
		try
		{
			if (enabled && AllConnected() && !((SlowSession1.TradeSession as GInterface0).GetEquity() < 1.0) && (SlowSession2.TradeSession as GInterface0).GetEquity() >= 1.0 && IsTradingPeriod(TimeToStartTrade, TimeToStopTrade))
			{
				double equity = (SlowSession1.TradeSession as GInterface0).GetEquity();
				double equity2 = (SlowSession2.TradeSession as GInterface0).GetEquity();
				double num = (1.0 - equity / InitialEquity1) * 100.0;
				double num2 = (1.0 - equity2 / InitialEquity2) * 100.0;
				if (!CloseAll && MaxEquityLossPercent > 0 && num > (double)MaxEquityLossPercent)
				{
					WriteLog(Class439.smethod_0(-435314230) + SlowSession1.SessionName + Class439.smethod_0(-435323320) + equity.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435314220) + ((double)(100 - MaxEquityLossPercent) * InitialEquity1 / 100.0).ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435314287) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)));
					InitialEquity1 = 0.0;
					InitialEquity2 = 0.0;
					CloseAllPositions();
				}
				else if (!CloseAll && MaxEquityLossPercent > 0 && num2 > (double)MaxEquityLossPercent)
				{
					WriteLog(Class439.smethod_0(-435314230) + SlowSession2.SessionName + Class439.smethod_0(-435323320) + equity2.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435314220) + ((double)(100 - MaxEquityLossPercent) * InitialEquity2 / 100.0).ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435314287) + (SlowSession2.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)));
					InitialEquity1 = 0.0;
					InitialEquity2 = 0.0;
					CloseAllPositions();
				}
				else if (!CloseAll && MaxEquityLossValue > 0 && InitialEquity1 - equity > (double)MaxEquityLossValue)
				{
					WriteLog(Class439.smethod_0(-435314230) + SlowSession1.SessionName + Class439.smethod_0(-435314330) + equity.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435314220) + (InitialEquity1 - (double)MaxEquityLossValue).ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435314287) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)));
					InitialEquity1 = 0.0;
					InitialEquity2 = 0.0;
					CloseAllPositions();
				}
				else if (!CloseAll && MaxEquityLossValue > 0 && InitialEquity2 - equity2 > (double)MaxEquityLossValue)
				{
					WriteLog(Class439.smethod_0(-435314230) + SlowSession2.SessionName + Class439.smethod_0(-435314330) + equity2.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435314220) + (InitialEquity2 - (double)MaxEquityLossValue).ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435314287) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)));
					InitialEquity1 = 0.0;
					InitialEquity2 = 0.0;
					CloseAllPositions();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void CheckForCloseAllTime()
	{
		if (!enabled || !AllConnected() || ((!CloseOnMonday || DateTime.Now.DayOfWeek != DayOfWeek.Monday) && (!CloseOnTuesday || DateTime.Now.DayOfWeek != DayOfWeek.Tuesday) && (!CloseOnWednesday || DateTime.Now.DayOfWeek != DayOfWeek.Wednesday) && (!CloseOnThursday || DateTime.Now.DayOfWeek != DayOfWeek.Thursday) && (!CloseOnFriday || DateTime.Now.DayOfWeek != DayOfWeek.Friday) && (!CloseOnSaturday || DateTime.Now.DayOfWeek != DayOfWeek.Saturday)))
		{
			return;
		}
		int hours = CloseTime.Hours;
		int minutes = CloseTime.Minutes;
		int hour = DateTime.Now.Hour;
		int minute = DateTime.Now.Minute;
		int count = lstOpenedOrders1.Count;
		int count2 = lstOpenedOrders2.Count;
		if (count == 0 && count2 == 0 && CloseAll)
		{
			CloseAll = false;
		}
		else if ((count != 0 || count2 != 0) && !CloseAll && hours == hour && minutes == minute)
		{
			if (!CloseAll)
			{
				WriteLog(Class439.smethod_0(-435371991));
			}
			CloseAllPositions();
		}
	}

	public void CheckForHangedOrders()
	{
		if (!enabled || !AllConnected())
		{
			return;
		}
		using (List<FXOrder>.Enumerator enumerator1 = lstOpenedOrders1.GetEnumerator())
		{
			while (enumerator1.MoveNext())
			{
				Class614 @class = new Class614();
				@class.fxorder_0 = enumerator1.Current;
				if ((@class.fxorder_0.ClientOrderId != string.Empty || @class.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - @class.fxorder_0.TimeSent).TotalSeconds > 40.0)
				{
					WriteLog(Class439.smethod_0(-435371861) + @class.fxorder_0.ExchangeOrderId.ToString());
					if ((Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).gclass32_0.bool_2)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435371897), Class439.smethod_0(-435364538) + label + Class439.smethod_0(-435371883) + @class.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371967)));
					}
					@class.fxorder_0.ClientOrderId = string.Empty;
					@class.fxorder_0.CloseOrderId = string.Empty;
					TLPoolingInstrument tLPoolingInstrument = lstInstruments.FirstOrDefault(@class.method_0);
					if (tLPoolingInstrument != null)
					{
						tLPoolingInstrument.ProcessingOrder1 = false;
						tLPoolingInstrument.tempId1 = string.Empty;
					}
				}
			}
		}
		using List<FXOrder>.Enumerator enumerator = lstOpenedOrders2.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Class618 class2 = new Class618();
			class2.fxorder_0 = enumerator.Current;
			if ((class2.fxorder_0.ClientOrderId != string.Empty || class2.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - class2.fxorder_0.TimeSent).TotalSeconds > 40.0)
			{
				WriteLog(Class439.smethod_0(-435371861) + class2.fxorder_0.ExchangeOrderId.ToString());
				if ((Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).gclass32_0.bool_2)
				{
					pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435371897), Class439.smethod_0(-435364538) + label + Class439.smethod_0(-435371883) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371967)));
				}
				class2.fxorder_0.ClientOrderId = string.Empty;
				class2.fxorder_0.CloseOrderId = string.Empty;
				TLPoolingInstrument tLPoolingInstrument2 = lstInstruments.FirstOrDefault(class2.method_0);
				if (tLPoolingInstrument2 != null)
				{
					tLPoolingInstrument2.ProcessingOrder2 = false;
					tLPoolingInstrument2.tempId2 = string.Empty;
				}
			}
		}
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

	public void CheckForOpenLocks()
	{
		if (!enabled || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0 || !IsTradingPeriod(TimeToStartTrade, TimeToStopTrade) || status != 0 || (MaxOrdersTotal > 0 && (lstOpenedOrders1.Count >= MaxOrdersTotal || lstOpenedOrders2.Count >= MaxOrdersTotal)))
		{
			return;
		}
		if (MaxLotsTotal > 0.0)
		{
			double num = ((IEnumerable<FXOrder>)lstOpenedOrders1).Sum((Func<FXOrder, double>)Class616.class616_0.method_0);
			double num2 = ((IEnumerable<FXOrder>)lstOpenedOrders2).Sum((Func<FXOrder, double>)Class616.class616_0.method_1);
			if (num >= MaxLotsTotal || num2 >= MaxLotsTotal)
			{
				return;
			}
		}
		List<FXOrder> list = new List<FXOrder>();
		List<FXOrder> list2 = new List<FXOrder>();
		try
		{
			int num3 = 0;
			while (true)
			{
				if (num3 < lstInstruments.Count)
				{
					if (!lstInstruments[num3].ProcessingOrder1 && !lstInstruments[num3].ProcessingOrder2)
					{
						num3++;
						continue;
					}
					break;
				}
				int num4 = 0;
				Class617 @class;
				int trend;
				string text;
				while (true)
				{
					if (num4 >= lstInstruments.Count)
					{
						return;
					}
					if (lstInstruments[num4].Enabled && (!(lstInstruments[num4].MaxSpreadSlow > 0.0) || !(lstInstruments[num4].CurrSpreadSlow1 >= lstInstruments[num4].MaxSpreadSlow)) && (!(lstInstruments[num4].MaxSpreadSlow > 0.0) || !(lstInstruments[num4].CurrSpreadSlow2 >= lstInstruments[num4].MaxSpreadSlow)) && (!(lstInstruments[num4].MaxSpreadFast > 0.0) || !(lstInstruments[num4].CurrSpreadFast >= lstInstruments[num4].MaxSpreadFast)))
					{
						if ((lstInstruments[num4].OffsetCalc && !lstInstruments[num4].OffsetsetsRecalculated) || num4 >= lstInstruments.Count)
						{
							return;
						}
						list.Clear();
						list2.Clear();
						foreach (FXOrder item in lstOpenedOrders1)
						{
							if (GClass86.smethod_2(item.Comment, lstInstruments[num4].Comment) && item.Symbol == GetNameForInstrument(lstInstruments[num4].Name, suffix1, MappingList1, useSlash1))
							{
								list.Add(item);
							}
						}
						foreach (FXOrder item2 in lstOpenedOrders2)
						{
							if (GClass86.smethod_2(item2.Comment, lstInstruments[num4].Comment) && item2.Symbol == GetNameForInstrument(lstInstruments[num4].Name, suffix2, MappingList2, useSlash2))
							{
								list2.Add(item2);
							}
						}
						if (!(MaxLotsTotal > 0.0) || !(((IEnumerable<FXOrder>)lstOpenedOrders1).Sum((Func<FXOrder, double>)Class616.class616_0.method_2) + lstInstruments[num4].Lots1 >= MaxLotsTotal))
						{
							if (list.Count == 0 && list2.Count == 0)
							{
								@class = new Class617();
								@class.lpoolingStrategy_0 = this;
								trend = lstInstruments[num4].GetTrend();
								text = ((trend == 0) ? Class439.smethod_0(-435419836) : Class439.smethod_0(-435419822));
								@class.int_0 = -1;
								if (trend >= 0 && (DateTime.Now - OrderSentTime).TotalMilliseconds >= (double)(PauseBtwOpenLocks * 1000) && (lstInstruments[num4].lstArbEntries1.Count == 0 || (DateTime.Now - lstInstruments[num4].lstArbEntries1.Last().entryTime).TotalSeconds > (double)pauseAfterArb1) && (lstInstruments[num4].lstArbEntries2.Count == 0 || !((DateTime.Now - lstInstruments[num4].lstArbEntries2.Last().entryTime).TotalSeconds <= (double)pauseAfterArb2)))
								{
									break;
								}
								if (lstInstruments[num4].dateTime_0 > DateTime.Now)
								{
									lstInstruments[num4].dateTime_0 = DateTime.Now;
								}
							}
							else
							{
								lstInstruments[num4].dateTime_0 = DateTime.MaxValue;
							}
						}
					}
					num4++;
				}
				lstInstruments[num4].OpenEquity1 = (SlowSession1.QuotesSession as GInterface0).GetEquity();
				lstInstruments[num4].OpenEquity2 = (SlowSession2.QuotesSession as GInterface0).GetEquity();
				if (allowEquityLoss1 && allowEquityLoss2)
				{
					if (lstInstruments[num4].OpenEquity1 >= lstInstruments[num4].OpenEquity2)
					{
						@class.int_0 = ((trend == 0) ? 1 : 0);
					}
					if (lstInstruments[num4].OpenEquity2 > lstInstruments[num4].OpenEquity1)
					{
						@class.int_0 = ((trend != 0) ? 1 : 0);
					}
				}
				else if (allowEquityLoss1)
				{
					@class.int_0 = ((trend == 0) ? 1 : 0);
				}
				else if (allowEquityLoss2)
				{
					@class.int_0 = ((trend != 0) ? 1 : 0);
				}
				OrderSentTime = DateTime.Now;
				WriteLog(text + Class439.smethod_0(-435314358) + lstInstruments[num4].Name + Class439.smethod_0(-435406984) + lstInstruments[num4].Comment + Class439.smethod_0(-435314351));
				@class.tlpoolingInstrument_0 = lstInstruments[num4];
				new Thread(@class.method_0).Start();
				break;
			}
		}
		catch (Exception)
		{
		}
	}

	public void CheckForCloseLocks()
	{
		Class615 @class = new Class615();
		@class.lpoolingStrategy_0 = this;
		if (!AllConnected() || !enabled)
		{
			return;
		}
		@class.int_0 = 0;
		while (@class.int_0 < lstInstruments.Count)
		{
			bool flag = lstInstruments[@class.int_0].MinTime == 0;
			bool flag2 = lstInstruments[@class.int_0].MinPips == 0;
			bool flag3 = false;
			if (lstInstruments[@class.int_0].MinTime > 0)
			{
				List<FXOrder> openedOrdersByInstrument = GetOpenedOrdersByInstrument(lstInstruments[@class.int_0]);
				if (openedOrdersByInstrument.Count > 1 && openedOrdersByInstrument.All(@class.method_0))
				{
					flag = true;
				}
			}
			if (lstInstruments[@class.int_0].MinPips > 0)
			{
				List<FXOrder> openedOrdersByInstrument2 = GetOpenedOrdersByInstrument(lstInstruments[@class.int_0]);
				if (openedOrdersByInstrument2.Count > 1 && openedOrdersByInstrument2.All(@class.method_1))
				{
					flag2 = true;
				}
			}
			double num = 0.0;
			if (allowEquityLoss1)
			{
				foreach (FXOrder item in lstOpenedOrders1.Where(@class.method_2))
				{
					item.smethod_5(SlowSession1, 1.0);
					item.smethod_6(SlowSession1, 0.0);
					num += item.Profit + item.Comission;
				}
				double num2 = ((lstInstruments[@class.int_0].EquityLossUnits == Class439.smethod_0(-435333279)) ? (lstInstruments[@class.int_0].MaxEquityLoss * lstInstruments[@class.int_0].OpenEquity1 / 100.0) : lstInstruments[@class.int_0].MaxEquityLoss);
				double num3 = ((lstInstruments[@class.int_0].EquityLossUnits == Class439.smethod_0(-435333279)) ? (lstInstruments[@class.int_0].MaxEquityProfit * lstInstruments[@class.int_0].OpenEquity1 / 100.0) : lstInstruments[@class.int_0].MaxEquityProfit);
				if (num <= 0.0 - num2)
				{
					flag3 = true;
				}
				if (num >= num3)
				{
					flag3 = true;
				}
			}
			if (allowEquityLoss2)
			{
				foreach (FXOrder item2 in lstOpenedOrders2.Where(@class.method_3))
				{
					item2.smethod_5(SlowSession2, 1.0);
					item2.smethod_6(SlowSession2, 0.0);
					num += item2.Profit + item2.Comission;
				}
				double num4 = ((lstInstruments[@class.int_0].EquityLossUnits == Class439.smethod_0(-435333279)) ? (lstInstruments[@class.int_0].MaxEquityLoss * lstInstruments[@class.int_0].OpenEquity2 / 100.0) : lstInstruments[@class.int_0].MaxEquityLoss);
				double num5 = ((lstInstruments[@class.int_0].EquityLossUnits == Class439.smethod_0(-435333279)) ? (lstInstruments[@class.int_0].MaxEquityProfit * lstInstruments[@class.int_0].OpenEquity2 / 100.0) : lstInstruments[@class.int_0].MaxEquityProfit);
				if (num <= 0.0 - num4)
				{
					flag3 = true;
				}
				if (num >= num5)
				{
					flag3 = true;
				}
			}
			if (flag && flag2 && flag3 && !lstInstruments[@class.int_0].CloseAll)
			{
				string text = ((num < 0.0) ? Class439.smethod_0(-435314402) : Class439.smethod_0(-435314372));
				WriteLog(text + Class439.smethod_0(-435372007) + lstInstruments[@class.int_0].Name + Class439.smethod_0(-435406984) + lstInstruments[@class.int_0].Comment + Class439.smethod_0(-435314438) + num.ToString(Class439.smethod_0(-435391441)));
				lstInstruments[@class.int_0].CloseAll = true;
				CheckForCloseAll(lstInstruments[@class.int_0]);
			}
			@class.int_0++;
		}
	}

	public List<FXOrder> GetOpenedOrdersByInstrument(TLPoolingInstrument instr)
	{
		List<FXOrder> list = new List<FXOrder>();
		string nameForInstrument = GetNameForInstrument(instr.Name, suffix1, MappingList1, useSlash1);
		string nameForInstrument2 = GetNameForInstrument(instr.Name, suffix2, MappingList2, useSlash2);
		try
		{
			for (int i = 0; i < lstOpenedOrders1.Count; i++)
			{
				if (GClass86.smethod_2(lstOpenedOrders1[i].Comment, instr.Comment) && lstOpenedOrders1[i].Symbol == nameForInstrument)
				{
					list.Add(lstOpenedOrders1[i]);
				}
			}
			for (int j = 0; j < lstOpenedOrders2.Count; j++)
			{
				if (GClass86.smethod_2(lstOpenedOrders2[j].Comment, instr.Comment) && lstOpenedOrders2[j].Symbol == nameForInstrument2)
				{
					list.Add(lstOpenedOrders2[j]);
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	private void method_3(int int_18)
	{
		FXSession fXSession = ((int_18 == 1) ? SlowSession1 : SlowSession2);
		if (!enabled || fXSession == null || (fXSession.quoteConnectionType != SessionType.MT4 && fXSession.quoteConnectionType != SessionType.MT5) || (fXSession.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		List<FXOrder> list = ((int_18 == 1) ? lstOpenedOrders1 : lstOpenedOrders2);
		List<FXOrder> list2 = ((int_18 == 1) ? lstHistoryOrders1 : lstHistoryOrders2);
		for (int i = 0; i < list.Count; i++)
		{
			FXOrder fXOrder = list[i];
			if (fXSession.quoteConnectionType == SessionType.MT4 && GClass13.smethod_8(fXSession.QuotesSession as GClass28, fXOrder, list))
			{
				WriteLog(fXOrder?.ToString() + Class439.smethod_0(-435370322));
				list2.Add(fXOrder);
				NewOrder = true;
				i = -1;
			}
			if (fXSession.quoteConnectionType == SessionType.MT5 && GClass13.smethod_9(fXSession.QuotesSession as GClass31, fXOrder, list))
			{
				WriteLog(fXOrder?.ToString() + Class439.smethod_0(-435370322));
				list2.Add(fXOrder);
				NewOrder = true;
				i = -1;
			}
		}
	}

	public void CheckForCloseAll()
	{
		if (!enabled || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0 || (lstOpenedOrders1.Count == 0 && lstOpenedOrders2.Count == 0))
		{
			return;
		}
		List<FXOrder> list = new List<FXOrder>();
		List<FXOrder> list2 = new List<FXOrder>();
		try
		{
			for (int i = 0; i < lstInstruments.Count; i++)
			{
				if (!lstInstruments[i].CloseAll || lstInstruments[i].ProcessingOrder1 || lstInstruments[i].ProcessingOrder2 || lstInstruments[i].tempId1 != string.Empty || lstInstruments[i].tempId2 != string.Empty)
				{
					continue;
				}
				list.Clear();
				list2.Clear();
				foreach (FXOrder item in lstOpenedOrders1)
				{
					if (GClass86.smethod_2(item.Comment, lstInstruments[i].Comment) && item.Symbol == GetNameForInstrument(lstInstruments[i].Name, suffix1, MappingList1, useSlash1))
					{
						list.Add(item);
					}
				}
				foreach (FXOrder item2 in lstOpenedOrders2)
				{
					if (GClass86.smethod_2(item2.Comment, lstInstruments[i].Comment) && item2.Symbol == GetNameForInstrument(lstInstruments[i].Name, suffix2, MappingList2, useSlash2))
					{
						list2.Add(item2);
					}
				}
				if (list.Count == 1 && list2.Count == 0)
				{
					FXOrder fXOrder = list[0];
					bool flag = PauseBtwCloseLocks == 0 || (PauseBtwCloseLocks > 0 && (DateTime.Now - (SlowSession2.TradeSession as GInterface0).LastOrderSendTime).TotalMilliseconds > (double)((PauseBtwCloseLocks + 2) * 1000));
					if (fXOrder.LockOrderId != string.Empty && fXOrder.ClientOrderId == string.Empty && flag)
					{
						Math.Round(lstInstruments[i].CurrAsk1, lstInstruments[i].Digits);
						if (fXOrder.Side == ordSide.BUY)
						{
							Math.Round(lstInstruments[i].CurrBid1, lstInstruments[i].Digits);
						}
						WriteLog(Class439.smethod_0(-435370390) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435370381));
						fXOrder.Manual = true;
						fXOrder.Slippage = 100.0;
						CloseOrderByMarket(lstInstruments[i], 0, fXOrder);
					}
				}
				if (list2.Count != 1 || list.Count != 0)
				{
					continue;
				}
				FXOrder fXOrder2 = list2[0];
				bool flag2 = PauseBtwCloseLocks == 0 || (PauseBtwCloseLocks > 0 && (DateTime.Now - (SlowSession1.TradeSession as GInterface0).LastOrderSendTime).TotalMilliseconds > (double)((PauseBtwCloseLocks + 2) * 1000));
				if (fXOrder2.LockOrderId != string.Empty && fXOrder2.ClientOrderId == string.Empty && flag2)
				{
					Math.Round(lstInstruments[i].CurrAsk2, lstInstruments[i].Digits);
					if (fXOrder2.Side == ordSide.BUY)
					{
						Math.Round(lstInstruments[i].CurrBid2, lstInstruments[i].Digits);
					}
					WriteLog(Class439.smethod_0(-435370390) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435370381));
					fXOrder2.Manual = true;
					fXOrder2.Slippage = 100.0;
					CloseOrderByMarket(lstInstruments[i], 1, fXOrder2);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void CheckForOrphanOrders()
	{
		if (!enabled || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		List<FXOrder> list = new List<FXOrder>();
		List<FXOrder> list2 = new List<FXOrder>();
		try
		{
			for (int i = 0; i < lstInstruments.Count; i++)
			{
				if (lstInstruments[i].ProcessingOrder1 || lstInstruments[i].ProcessingOrder2 || lstInstruments[i].tempId1 != string.Empty || lstInstruments[i].tempId2 != string.Empty || lstInstruments[i].CloseAll)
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
					if (GClass86.smethod_2(item.Comment, lstInstruments[i].Comment) && item.Symbol == GetNameForInstrument(lstInstruments[i].Name, suffix1, MappingList1, useSlash1))
					{
						list.Add(item);
					}
				}
				foreach (FXOrder item2 in lstOpenedOrders2)
				{
					if (GClass86.smethod_2(item2.Comment, lstInstruments[i].Comment) && item2.Symbol == GetNameForInstrument(lstInstruments[i].Name, suffix2, MappingList2, useSlash2))
					{
						list2.Add(item2);
					}
				}
				if (list.Count == 1 && list2.Count == 0)
				{
					FXOrder fXOrder = list[0];
					bool flag = PauseBtwOpenLocks == 0 || (PauseBtwOpenLocks > 0 && (DateTime.Now - fXOrder.CreationDate).TotalMilliseconds > (double)((PauseBtwOpenLocks + 2) * 1000));
					if (!fXOrder.IsVirtual && fXOrder.LockOrderId != string.Empty && fXOrder.ClientOrderId == string.Empty && flag)
					{
						Math.Round(lstInstruments[i].CurrAsk1, lstInstruments[i].Digits);
						if (fXOrder.Side == ordSide.BUY)
						{
							Math.Round(lstInstruments[i].CurrBid1, lstInstruments[i].Digits);
						}
						WriteLog(Class439.smethod_0(-435370390) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435370464));
						fXOrder.Manual = true;
						fXOrder.Slippage = 100.0;
						CloseOrderByMarket(lstInstruments[i], 0, fXOrder);
					}
				}
				if (list2.Count != 1 || list.Count != 0)
				{
					continue;
				}
				FXOrder fXOrder2 = list2[0];
				bool flag2 = PauseBtwOpenLocks == 0 || (PauseBtwOpenLocks > 0 && (DateTime.Now - fXOrder2.CreationDate).TotalMilliseconds > (double)((PauseBtwOpenLocks + 2) * 1000));
				if (!fXOrder2.IsVirtual && fXOrder2.LockOrderId != string.Empty && fXOrder2.ClientOrderId == string.Empty && flag2)
				{
					Math.Round(lstInstruments[i].CurrAsk2, lstInstruments[i].Digits);
					if (fXOrder2.Side == ordSide.BUY)
					{
						Math.Round(lstInstruments[i].CurrBid2, lstInstruments[i].Digits);
					}
					WriteLog(Class439.smethod_0(-435370390) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435370464));
					fXOrder2.Manual = true;
					fXOrder2.Slippage = 100.0;
					CloseOrderByMarket(lstInstruments[i], 1, fXOrder2);
				}
			}
		}
		catch (Exception)
		{
		}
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

	public void CloseAllPositions()
	{
		WriteLog(Class439.smethod_0(-435369773));
		if ((SlowSession1.QuotesSession as GInterface0).Status != 0)
		{
			WriteLog(Class439.smethod_0(-435369796));
			return;
		}
		if ((SlowSession2.QuotesSession as GInterface0).Status != 0)
		{
			WriteLog(Class439.smethod_0(-435369870));
			return;
		}
		CloseAll = true;
		new Thread(method_10).Start();
	}

	public string connectionsInfo()
	{
		return SlowSessionName1 + Class439.smethod_0(-435369519) + SlowSessionName2;
	}

	public void editParameters(List<object> arbStrategies, List<FXSession> SessionsList, string Permissions, GClass57 pGlobalTranslater)
	{
		if (gform41_0 == null)
		{
			gform41_0 = new GForm41(this, Permissions, SessionsList, pGlobalTranslater);
			if (Permissions[15] == '1')
			{
				gform41_0.Icon = Class492.smethod_3();
			}
			if (Permissions[24] == '1')
			{
				gform41_0.Icon = Class492.smethod_10();
			}
			gform41_0.FormClosed += gform41_0_FormClosed;
			gform41_0.Show();
		}
		else
		{
			if (gform41_0.WindowState == FormWindowState.Minimized)
			{
				gform41_0.WindowState = FormWindowState.Normal;
			}
			gform41_0.BringToFront();
		}
	}

	private void gform41_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform41_0 = null;
	}

	public double getCurrentPnL()
	{
		double num = PnL;
		try
		{
			if (lstOpenedOrders1.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders1).Sum((Func<FXOrder, double>)Class616.class616_0.method_3);
			}
			if (lstOpenedOrders2.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders2).Sum((Func<FXOrder, double>)Class616.class616_0.method_4);
			}
		}
		catch
		{
		}
		return num;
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
			return Class439.smethod_0(-435369758);
		}
		double totalEquity = GetTotalEquity();
		if (SlowSession1 != null && SlowSession2 != null && SlowSession1.QuotesSession != null && SlowSession2.QuotesSession != null)
		{
			return (100.0 * (SlowSession1.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435369730) + (100.0 * (SlowSession2.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435369782);
		}
		return Class439.smethod_0(-435369789);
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

	public int ordersCount()
	{
		return lstOpenedOrders1.Count + lstOpenedOrders2.Count;
	}

	public bool ProcessOrder(FXSession session, FXOrder order)
	{
		Class613 @class = new Class613();
		@class.fxorder_0 = order;
		if (session != SlowSession1 && session != SlowSession2)
		{
			return false;
		}
		FXOrder fXOrder = null;
		FXOrder fXOrder2 = null;
		TLPoolingInstrument tLPoolingInstrument = null;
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
			if (@class.fxorder_0.ClientOrderId != string.Empty)
			{
				flag = lstOrdersSent1.Exists(@class.method_0);
				flag2 = lstOrdersSent2.Exists(@class.method_1);
			}
			if (@class.fxorder_0.APIclientId != string.Empty)
			{
				flag = lstOpenedOrders1.Exists(@class.method_2);
				flag2 = lstOpenedOrders2.Exists(@class.method_3);
			}
		}
		if (!flag && !flag2)
		{
			flag = lstOpenedOrders1.Exists(@class.method_4);
			flag2 = lstOpenedOrders2.Exists(@class.method_5);
			if (flag)
			{
				fXOrder2 = lstOpenedOrders1.FirstOrDefault(@class.method_6);
				list = lstOpenedOrders1;
				list2 = lstHistoryOrders1;
			}
			if (flag2)
			{
				fXOrder2 = lstOpenedOrders2.FirstOrDefault(@class.method_7);
				list = lstOpenedOrders2;
				list2 = lstHistoryOrders2;
			}
		}
		else if (flag)
		{
			if (@class.fxorder_0.ClientOrderId != string.Empty)
			{
				fXOrder = lstOrdersSent1.FirstOrDefault(@class.method_8);
				FXOrder fXOrder3 = lstOpenedOrders2.FirstOrDefault(@class.method_9);
				tLPoolingInstrument = lstInstruments.FirstOrDefault(@class.method_10);
				fXOrder2 = ((fXOrder3 != null) ? lstOpenedOrders1.FirstOrDefault(@class.method_12) : lstOpenedOrders1.FirstOrDefault(@class.method_11));
			}
			if (@class.fxorder_0.APIclientId != string.Empty)
			{
				lstOpenedOrders1.FirstOrDefault(@class.method_13);
			}
			if (fXOrder2 == null)
			{
				fXOrder2 = lstOpenedOrders1.FirstOrDefault(@class.method_14);
			}
			list = lstOpenedOrders1;
			list2 = lstHistoryOrders1;
		}
		else if (flag2)
		{
			if (@class.fxorder_0.ClientOrderId != string.Empty)
			{
				fXOrder = lstOrdersSent2.FirstOrDefault(@class.method_15);
				FXOrder fXOrder4 = lstOpenedOrders1.FirstOrDefault(@class.method_16);
				tLPoolingInstrument = lstInstruments.FirstOrDefault(@class.method_17);
				fXOrder2 = ((fXOrder4 != null) ? lstOpenedOrders2.FirstOrDefault(@class.method_19) : lstOpenedOrders2.FirstOrDefault(@class.method_18));
			}
			if (@class.fxorder_0.APIclientId != string.Empty)
			{
				lstOpenedOrders2.FirstOrDefault(@class.method_20);
			}
			if (fXOrder2 == null)
			{
				fXOrder2 = lstOpenedOrders2.FirstOrDefault(@class.method_21);
			}
			list = lstOpenedOrders2;
			list2 = lstHistoryOrders2;
		}
		if (fXOrder == null)
		{
			return false;
		}
		if (@class.fxorder_0.Status != ordStatus.OPENED && @class.fxorder_0.Status != 0 && @class.fxorder_0.Status != ordStatus.PENDING_CLOSE)
		{
			if (@class.fxorder_0.Status == ordStatus.PARTIALY_FILLED)
			{
				WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + @class.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_0.Symbol + Class439.smethod_0(-435365224) + @class.fxorder_0.FilledQty.ToString(Class439.smethod_0(-435394372)) + Class439.smethod_0(-435365280) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649)));
				return true;
			}
			if (tLPoolingInstrument != null)
			{
				if (flag)
				{
					tLPoolingInstrument.ProcessingOrder1 = false;
					tLPoolingInstrument.tempId1 = string.Empty;
				}
				else
				{
					tLPoolingInstrument.ProcessingOrder2 = false;
					tLPoolingInstrument.tempId2 = string.Empty;
				}
			}
			if (tLPoolingInstrument != null && fXOrder2 != null && fXOrder2.Manual)
			{
				if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
				{
					errorCounter++;
					fXOrder2.ClientOrderId = string.Empty;
					fXOrder2.CloseOrderId = string.Empty;
					fXOrder2.Manual = false;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
					return true;
				}
				if (@class.fxorder_0.Status == ordStatus.FILLED)
				{
					errorCounter = 0;
					int executionTimeClose = (int)(DateTime.Now - fXOrder2.TimeSent).TotalMilliseconds;
					fXOrder2.ExecutionTimeClose = executionTimeClose;
					fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
					fXOrder2.CloseDate = DateTime.Now;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder2.Symbol + Class439.smethod_0(-435355217) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435364624) + fXOrder2.ExecutionTimeClose + Class439.smethod_0(-435364642));
					if (@class.fxorder_0.Profit != 0.0)
					{
						fXOrder2.Profit = @class.fxorder_0.Profit;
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
			}
			if (tLPoolingInstrument != null && fXOrder2 == null && fXOrder != null && fXOrder.Manual)
			{
				if (@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED)
				{
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
					return true;
				}
				if (@class.fxorder_0.Status == ordStatus.FILLED)
				{
					errorCounter = 0;
					int executionTimeOpen = 0;
					int slippageOpen = 0;
					if (fXOrder != null)
					{
						slippageOpen = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -tLPoolingInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tLPoolingInstrument.Digits))));
						executionTimeOpen = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
					}
					@class.fxorder_0.SlippageOpen = slippageOpen;
					@class.fxorder_0.ExecutionTimeOpen = executionTimeOpen;
					@class.fxorder_0.Comment = tLPoolingInstrument.Comment;
					@class.fxorder_0.LockOrderId = Class439.smethod_0(-435364651);
					if (@class.fxorder_0.FilledQty > 0.0)
					{
						@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
					}
					list.Add(@class.fxorder_0);
					@class.fxorder_0.ClientOrderId = string.Empty;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364698) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen + Class439.smethod_0(-435364789));
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public void ProcessTick(FXSession session, GClass47 Symbol)
	{
		if (session == SlowSession1 || session == SlowSession2)
		{
			method_4(session, Symbol);
		}
		if (session == FastSession)
		{
			OnFastNewQuote(Symbol);
		}
	}

	private void method_4(FXSession fxsession_0, GClass47 gclass47_0)
	{
		try
		{
			for (int i = 0; i < lstInstruments.Count; i++)
			{
				if (fxsession_0 == SlowSession1 && gclass47_0.Name.Equals(GetNameForInstrument(lstInstruments[i].Name, suffix1, MappingList1, useSlash1)))
				{
					lstInstruments[i].lastTickReceiveTime1 = DateTime.Now;
					double currBid = lstInstruments[i].CurrBid1;
					double currAsk = lstInstruments[i].CurrAsk1;
					double num = Math.Pow(10.0, -lstInstruments[i].Digits);
					if (Math.Abs(currBid - gclass47_0.double_4) < num / 10.0 && Math.Abs(currAsk - gclass47_0.double_5) < num / 10.0)
					{
						continue;
					}
					lstInstruments[i].CurrBid1 = gclass47_0.double_4;
					lstInstruments[i].CurrAsk1 = gclass47_0.double_5;
					lstInstruments[i].CurrSpreadSlow1 = (gclass47_0.double_5 - gclass47_0.double_4) / num;
					if (lstInstruments[i].MinSpreadSlow1 < 0.0)
					{
						lstInstruments[i].spreads1.AddRecord(lstInstruments[i].CurrSpreadSlow1);
					}
					if ((FastSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast1).TotalMinutes > (double)OffsetCalcPeriod1)
					{
						lstInstruments[i].TicksSlow1.Add(new Tick(DateTime.Now, gclass47_0.double_4, gclass47_0.double_5));
					}
				}
				if (fxsession_0 != SlowSession2 || !gclass47_0.Name.Equals(GetNameForInstrument(lstInstruments[i].Name, suffix2, MappingList2, useSlash2)))
				{
					continue;
				}
				lstInstruments[i].lastTickReceiveTime2 = DateTime.Now;
				double currBid2 = lstInstruments[i].CurrBid2;
				double currAsk2 = lstInstruments[i].CurrAsk2;
				double num2 = Math.Pow(10.0, -lstInstruments[i].Digits);
				if (!(Math.Abs(currBid2 - gclass47_0.double_4) < num2 / 10.0) || !(Math.Abs(currAsk2 - gclass47_0.double_5) < num2 / 10.0))
				{
					lstInstruments[i].CurrBid2 = gclass47_0.double_4;
					lstInstruments[i].CurrAsk2 = gclass47_0.double_5;
					lstInstruments[i].CurrSpreadSlow2 = (gclass47_0.double_5 - gclass47_0.double_4) / num2;
					if (lstInstruments[i].MinSpreadSlow2 < 0.0)
					{
						lstInstruments[i].spreads1.AddRecord(lstInstruments[i].CurrSpreadSlow2);
					}
					if ((FastSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast2).TotalMinutes > (double)OffsetCalcPeriod2)
					{
						lstInstruments[i].TicksSlow2.Add(new Tick(DateTime.Now, gclass47_0.double_4, gclass47_0.double_5));
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void OnFastNewQuote(GClass47 Symbol)
	{
		if (SlowSession1 == null || SlowSession2 == null || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		string autoName = AutoMapping ? AutoFastInstrument(Symbol.Name) : null;
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MaxValue;
		double num4 = double.MaxValue;
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			if (!(lstInstruments[i].Name == Symbol.Name.Replace(Class439.smethod_0(-435412735), string.Empty)) && !(lstInstruments[i].Name == Symbol.Name) && !(autoName != null && lstInstruments[i].Name == autoName))
			{
				continue;
			}
			lstInstruments[i].CurrSpreadFast = (Symbol.double_5 - Symbol.double_4) / Math.Pow(10.0, -lstInstruments[i].Digits);
			if (Math.Abs(lstInstruments[i].CurrAsk1) > 1E-05 && Math.Abs(lstInstruments[i].CurrBid1) > 1E-05)
			{
				num = (Symbol.double_5 - lstInstruments[i].CurrAsk1) / Math.Pow(10.0, -lstInstruments[i].Digits);
				num3 = (lstInstruments[i].CurrBid1 - Symbol.double_4) / Math.Pow(10.0, -lstInstruments[i].Digits);
				num -= (lstInstruments[i].CurrAsk1 - lstInstruments[i].CurrBid1) / Math.Pow(10.0, -lstInstruments[i].Digits);
				num3 -= (lstInstruments[i].CurrAsk1 - lstInstruments[i].CurrBid1) / Math.Pow(10.0, -lstInstruments[i].Digits);
				num -= lstInstruments[i].SlowAskOffset1;
				num3 += lstInstruments[i].SlowBidOffset1;
			}
			if (Math.Abs(lstInstruments[i].CurrAsk2) > 1E-05 && Math.Abs(lstInstruments[i].CurrBid2) > 1E-05)
			{
				num2 = (Symbol.double_5 - lstInstruments[i].CurrAsk2) / Math.Pow(10.0, -lstInstruments[i].Digits);
				num4 = (lstInstruments[i].CurrBid2 - Symbol.double_4) / Math.Pow(10.0, -lstInstruments[i].Digits);
				num2 -= (lstInstruments[i].CurrAsk2 - lstInstruments[i].CurrBid2) / Math.Pow(10.0, -lstInstruments[i].Digits);
				num4 -= (lstInstruments[i].CurrAsk2 - lstInstruments[i].CurrBid2) / Math.Pow(10.0, -lstInstruments[i].Digits);
				num2 -= lstInstruments[i].SlowAskOffset2;
				num4 += lstInstruments[i].SlowBidOffset2;
			}
			if (lstInstruments[i].lstArbEntries1.Count == 0 || (DateTime.Now - lstInstruments[i].lstArbEntries1.Last().entryTime).TotalMilliseconds > (double)arbCounterRefreshDelay1)
			{
				if (num > lstInstruments[i].DiffToOpen)
				{
					lstInstruments[i].lstArbEntries1.Add(new ArbitrageEntry(DateTime.Now, 0, num));
				}
				if (num3 > lstInstruments[i].DiffToOpen)
				{
					lstInstruments[i].lstArbEntries1.Add(new ArbitrageEntry(DateTime.Now, 1, num3));
				}
			}
			if (lstInstruments[i].lstArbEntries2.Count == 0 || (DateTime.Now - lstInstruments[i].lstArbEntries2.Last().entryTime).TotalMilliseconds > (double)arbCounterRefreshDelay2)
			{
				if (num2 > lstInstruments[i].DiffToOpen)
				{
					lstInstruments[i].lstArbEntries2.Add(new ArbitrageEntry(DateTime.Now, 0, num2));
				}
				if (num4 > lstInstruments[i].DiffToOpen)
				{
					lstInstruments[i].lstArbEntries2.Add(new ArbitrageEntry(DateTime.Now, 1, num4));
				}
			}
			if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast1).TotalMinutes > (double)OffsetCalcPeriod1)
			{
				lstInstruments[i].TicksFast1.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
			}
			if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast2).TotalMinutes > (double)OffsetCalcPeriod2)
			{
				lstInstruments[i].TicksFast2.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
			}
		}
	}

	public void saveToRegistry(string Key)
	{
		try
		{
			method_0(Key);
			method_7(Key);
			method_5(Key);
			GClass30.smethod_12(label, ActivityLog, Class439.smethod_0(-435360175), bool_0: false);
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435365076) + ex.Message);
		}
	}

	public void loadFromRegistry(string Key)
	{
		try
		{
			method_2(Key);
			method_8(Key);
			method_6(Key);
			CreateMappingList(MappingList1, Mapping1);
			CreateMappingList(MappingList2, Mapping2);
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

	private void method_5(string string_8)
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			lstInstruments[i].method_0(string_8 + Class439.smethod_0(-435412838) + i);
		}
	}

	private void method_6(string string_8)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_8 + Class439.smethod_0(-435412809));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				TLPoolingInstrument tLPoolingInstrument = new TLPoolingInstrument();
				tLPoolingInstrument.method_2(string_8 + Class439.smethod_0(-435412880) + subKeyNames[i]);
				lstInstruments.Add(tLPoolingInstrument);
			}
			lstInstruments.Sort(Class616.class616_0.method_5);
		}
	}

	private void method_7(string string_8)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_8 + Class439.smethod_0(-435369556), throwOnMissingSubKey: false);
			currentUser.DeleteSubKeyTree(string_8 + Class439.smethod_0(-435369583), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			return;
		}
		for (int i = 0; i < lstOpenedOrders1.Count; i++)
		{
			lstOpenedOrders1[i].WriteToRegistry(string_8 + Class439.smethod_0(-435369632) + i);
		}
		for (int j = 0; j < lstOpenedOrders2.Count; j++)
		{
			lstOpenedOrders2[j].WriteToRegistry(string_8 + Class439.smethod_0(-435369684) + j);
		}
	}

	private void method_8(string string_8)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.OpenSubKey(string_8 + Class439.smethod_0(-435369556));
		if (registryKey == null)
		{
			return;
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		for (int i = 0; i < subKeyNames.Count(); i++)
		{
			FXOrder fXOrder = new FXOrder();
			fXOrder.LoadFromRegistry(string_8 + Class439.smethod_0(-435369674) + subKeyNames[i]);
			fXOrder.ClientOrderId = string.Empty;
			lstOpenedOrders1.Add(fXOrder);
		}
		registryKey = currentUser.OpenSubKey(string_8 + Class439.smethod_0(-435369583));
		if (registryKey != null)
		{
			subKeyNames = registryKey.GetSubKeyNames();
			for (int j = 0; j < subKeyNames.Count(); j++)
			{
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.LoadFromRegistry(string_8 + Class439.smethod_0(-435369722) + subKeyNames[j]);
				lstOpenedOrders2.Add(fXOrder2);
			}
		}
	}

	public void OpenInitialLock(TLPoolingInstrument instr, int InitialDirection1 = -1, bool background = false)
	{
		if (instr.ProcessingOrder1 || instr.ProcessingOrder2 || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		string nameForInstrument = GetNameForInstrument(instr.Name, suffix1, MappingList1, useSlash1);
		string nameForInstrument2 = GetNameForInstrument(instr.Name, suffix2, MappingList2, useSlash2);
		foreach (FXOrder item in lstOpenedOrders1)
		{
			if (GClass86.smethod_2(item.Comment, instr.Comment) && item.Symbol == nameForInstrument)
			{
				if (!background)
				{
					MessageBox.Show(Class439.smethod_0(-435364338) + item.ExchangeOrderId.ToString() + Class439.smethod_0(-435364323), Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					WriteLog(Class439.smethod_0(-435364338) + item.ExchangeOrderId.ToString() + Class439.smethod_0(-435364323));
				}
				return;
			}
		}
		foreach (FXOrder item2 in lstOpenedOrders2)
		{
			if (GClass86.smethod_2(item2.Comment, instr.Comment) && item2.Symbol == nameForInstrument2)
			{
				if (!background)
				{
					MessageBox.Show(Class439.smethod_0(-435364338) + item2.ExchangeOrderId.ToString() + Class439.smethod_0(-435371532), Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					WriteLog(Class439.smethod_0(-435364338) + item2.ExchangeOrderId.ToString() + Class439.smethod_0(-435371532));
				}
				return;
			}
		}
		GClass47 symbolByName = (SlowSession1.QuotesSession as GInterface0).GetSymbolByName(nameForInstrument);
		GClass47 symbolByName2 = (SlowSession2.QuotesSession as GInterface0).GetSymbolByName(nameForInstrument2);
		if (symbolByName != null && symbolByName2 != null)
		{
			if (!(symbolByName.double_4 < 1E-10) && !(symbolByName.double_5 < 1E-10) && !(symbolByName2.double_4 < 1E-10) && symbolByName2.double_5 >= 1E-10)
			{
				WriteLog(Class439.smethod_0(-435371715) + instr.Name + Class439.smethod_0(-435371746));
				FXOrder fXOrder = new FXOrder();
				fXOrder.Symbol = GetNameForInstrument(instr.Name, suffix1, MappingList1, useSlash1);
				fXOrder.Volume = instr.Lots1;
				fXOrder.Side = ((instr.initialSide == InitialDirection.SellOn1.ToString()) ? ordSide.SELL : ordSide.BUY);
				if (InitialDirection1 != -1)
				{
					fXOrder.Side = ((InitialDirection1 == 1) ? ordSide.SELL : ordSide.BUY);
				}
				fXOrder.RequestedPrice = ((fXOrder.Side == ordSide.BUY) ? symbolByName.double_5 : symbolByName.double_4);
				fXOrder.Type = ordType.MARKET;
				fXOrder.Slippage = 1000.0;
				fXOrder.CreationDate = DateTime.Now;
				instr.ProcessingOrder1 = true;
				OrderSentTime = DateTime.Now;
				OrderSentTime = DateTime.Now;
				fXOrder.Manual = true;
				fXOrder.TimeSent = DateTime.Now;
				if (!(SlowSession1.TradeSession as GInterface0).SendOrder(fXOrder))
				{
					instr.ProcessingOrder1 = false;
					WriteLog(Class439.smethod_0(-435367331));
				}
				else
				{
					lstOrdersSent1.Add(fXOrder);
					instr.tempId1 = fXOrder.ClientOrderId;
				}
				if (PauseBtwOpenLocks > 0)
				{
					Thread.Sleep(PauseBtwOpenLocks * 1000);
				}
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.Symbol = GetNameForInstrument(instr.Name, suffix2, MappingList2, useSlash2);
				fXOrder2.Volume = instr.Lots2;
				fXOrder2.Side = ((!(instr.initialSide == InitialDirection.SellOn1.ToString())) ? ordSide.SELL : ordSide.BUY);
				if (InitialDirection1 != -1)
				{
					fXOrder2.Side = ((InitialDirection1 == 0) ? ordSide.SELL : ordSide.BUY);
				}
				fXOrder2.RequestedPrice = ((fXOrder2.Side == ordSide.BUY) ? symbolByName2.double_5 : symbolByName2.double_4);
				fXOrder2.Type = ordType.MARKET;
				fXOrder2.Slippage = 1000.0;
				fXOrder2.CreationDate = DateTime.Now;
				instr.ProcessingOrder2 = true;
				OrderSentTime = DateTime.Now;
				fXOrder2.Manual = true;
				fXOrder2.TimeSent = DateTime.Now;
				if (!(SlowSession2.TradeSession as GInterface0).SendOrder(fXOrder2))
				{
					instr.ProcessingOrder2 = false;
					WriteLog(Class439.smethod_0(-435367331));
				}
				else
				{
					lstOrdersSent2.Add(fXOrder2);
					instr.tempId2 = fXOrder2.ClientOrderId;
				}
			}
			else if (!background)
			{
				MessageBox.Show(Class439.smethod_0(-435371686));
			}
			else
			{
				WriteLog(Class439.smethod_0(-435371686));
			}
		}
		else if (!background)
		{
			MessageBox.Show(Class439.smethod_0(-435371601));
		}
		else
		{
			WriteLog(Class439.smethod_0(-435371617));
		}
	}

	public bool CheckForCloseAll(TLPoolingInstrument instr)
	{
		List<FXOrder> list = new List<FXOrder>();
		List<FXOrder> list2 = new List<FXOrder>();
		if (!CheckInstrumentCloseAll(instr, list, list2))
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (!(list[i].ClientOrderId != string.Empty) || list[i].StopPrice != 0.0)
			{
				if (list[i].IsVirtual)
				{
					lstOpenedOrders1.Remove(list[i]);
					WriteLog(Class439.smethod_0(-435373624) + SlowSession1.SessionName + Class439.smethod_0(-435370259) + list[i].ToString() + Class439.smethod_0(-435370294));
				}
				else
				{
					CloseOrderByMarket(instr, 0, list[i]);
				}
			}
		}
		if (list.Count > 0)
		{
			Thread.Sleep(PauseBtwCloseLocks * 1000);
		}
		for (int j = 0; j < list2.Count; j++)
		{
			if (!(list2[j].ClientOrderId != string.Empty) || list2[j].StopPrice != 0.0)
			{
				if (list2[j].IsVirtual)
				{
					lstOpenedOrders2.Remove(list2[j]);
					WriteLog(Class439.smethod_0(-435373624) + SlowSession2.SessionName + Class439.smethod_0(-435370259) + list2[j].ToString() + Class439.smethod_0(-435370294));
				}
				else
				{
					CloseOrderByMarket(instr, 1, list2[j]);
				}
			}
		}
		return true;
	}

	public bool CheckInstrumentCloseAll(TLPoolingInstrument instr, List<FXOrder> ordersToClose1, List<FXOrder> ordersToClose2)
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession2.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED)
		{
			if (!instr.CloseAll)
			{
				return false;
			}
			if (ordersToClose1 == null)
			{
				ordersToClose1 = new List<FXOrder>();
			}
			if (ordersToClose2 == null)
			{
				ordersToClose2 = new List<FXOrder>();
			}
			string nameForInstrument = GetNameForInstrument(instr.Name, suffix1, MappingList1, useSlash1);
			string nameForInstrument2 = GetNameForInstrument(instr.Name, suffix2, MappingList2, useSlash2);
			for (int i = 0; i < lstOpenedOrders1.Count; i++)
			{
				if (GClass86.smethod_2(lstOpenedOrders1[i].Comment, instr.Comment) && lstOpenedOrders1[i].Symbol == nameForInstrument)
				{
					ordersToClose1.Add(lstOpenedOrders1[i]);
				}
			}
			for (int j = 0; j < lstOpenedOrders2.Count; j++)
			{
				if (GClass86.smethod_2(lstOpenedOrders2[j].Comment, instr.Comment) && lstOpenedOrders2[j].Symbol == nameForInstrument2)
				{
					ordersToClose2.Add(lstOpenedOrders2[j]);
				}
			}
			if (ordersToClose1.Count == 0 && ordersToClose2.Count == 0)
			{
				instr.CloseAll = false;
				return false;
			}
			return true;
		}
		return false;
	}

	public bool CloseOrderByMarket(TLPoolingInstrument instr, int index, FXOrder OpenOrder)
	{
		Class619 @class = new Class619();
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
			fXOrder.Comment = string.Empty;
			fXOrder.ClientOrderId = Environment.TickCount + Class439.smethod_0(-435370217) + @class.fxorder_0.ExchangeOrderId;
			fXOrder.Status = ordStatus.PENDING;
			fXOrder.LimitPrice = 0.0;
			fXOrder.StopPrice = 0.0;
			fXOrder.TimeInForce = ordTimeInForce.GTC;
			fXOrder.Side = ((@class.fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
			fXOrder.Type = ordType.MARKET;
			fXOrder.Slippage = 100000.0;
			@class.fxorder_0.TimeSent = DateTime.Now;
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
				instr.tempId1 = fXOrder.ClientOrderId;
				instr.ProcessingOrder1 = true;
			}
			else
			{
				lstOrdersSent2.Add(fXOrder);
				instr.tempId2 = fXOrder.ClientOrderId;
				instr.ProcessingOrder2 = true;
			}
			@class.fxorder_0.ClientOrderId = fXOrder.ClientOrderId;
			@class.fxorder_0.TimeSent = DateTime.Now;
			@class.fxorder_0.Manual = true;
			return true;
		}
		return false;
	}

	public string GetNameForInstrument(string _name, string suffix, List<string> MappingList, bool useSlash)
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
				array = MappingList[num].Split('=');
				if (array.Length == 2 && array[0] == text)
				{
					break;
				}
				num++;
				continue;
			}
			return (AutoMapping ? AutoSlowName(MappingList, text) : null) ?? result;
		}
		return array[1];
	}

	public void showStatistics()
	{
		throw new NotImplementedException();
	}

	public void start()
	{
		status = StrategyStatus.Running;
		WriteLog(Class439.smethod_0(-435370479));
		timer_0.Enabled = true;
		lstOrdersSent1.Clear();
		lstOrdersSent2.Clear();
		CloseAll = false;
		foreach (TLPoolingInstrument lstInstrument in lstInstruments)
		{
			lstInstrument.ProcessingOrder1 = false;
			lstInstrument.ProcessingOrder2 = false;
			lstInstrument.tempId1 = string.Empty;
			lstInstrument.tempId2 = string.Empty;
			lstInstrument.CloseAll = false;
			lstInstrument.lstArbEntries1.Clear();
			lstInstrument.lstArbEntries2.Clear();
			lstInstrument.OffsetCalcTimeLast1 = DateTime.MinValue;
			lstInstrument.OffsetCalcTimeLast2 = DateTime.MinValue;
			lstInstrument.OffsetsetsRecalculated = false;
		}
		foreach (FXOrder item in lstOpenedOrders1)
		{
			item.ClientOrderId = string.Empty;
		}
		foreach (FXOrder item2 in lstOpenedOrders2)
		{
			item2.ClientOrderId = string.Empty;
		}
		useSlash1 = SlowSession1 != null && SlowSession1.QuotesSession != null && (SlowSession1.QuotesSession as GInterface0).SymbolsList.Exists(Class616.class616_0.method_6);
		useSlash2 = SlowSession2 != null && SlowSession2.QuotesSession != null && (SlowSession2.QuotesSession as GInterface0).SymbolsList.Exists(Class616.class616_0.method_7);
		RefreshAutoMapping();
	}

	public void stop()
	{
		status = StrategyStatus.Stopped;
		WriteLog(Class439.smethod_0(-435369476));
		timer_0.Enabled = false;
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

	public void AssignSessions(List<FXSession> SessionsList)
	{
		foreach (FXSession Sessions in SessionsList)
		{
			if (Sessions.SessionName == FastSessionName)
			{
				FastSession = Sessions;
			}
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

	public void ApplySymbolTemplate()
	{
		GForm50 gForm = new GForm50(Class439.smethod_0(-435314443));
		if (gForm.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] array = File.ReadAllLines(Class439.smethod_0(-435314518) + gForm.string_0, Encoding.ASCII);
		foreach (string text in array)
		{
			if (!text.Trim().StartsWith(Class439.smethod_0(-435370914)))
			{
				TLPoolingInstrument tLPoolingInstrument = new TLPoolingInstrument();
				tLPoolingInstrument.ReadFromString(text);
				lstInstruments.Add(tLPoolingInstrument);
			}
		}
	}

	private void method_9()
	{
		GClass30.smethod_12(label, ActivityLog, string.Empty, bool_0: true);
	}

	private void method_10()
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			string nameForInstrument = GetNameForInstrument(lstInstruments[i].Name, suffix1, MappingList1, useSlash1);
			string nameForInstrument2 = GetNameForInstrument(lstInstruments[i].Name, suffix2, MappingList2, useSlash2);
			int num = 0;
			for (int j = 0; j < lstOpenedOrders1.Count; j++)
			{
				if (GClass86.smethod_2(lstOpenedOrders1[j].Comment, lstInstruments[i].Comment) && lstOpenedOrders1[j].Symbol == nameForInstrument)
				{
					num++;
				}
			}
			for (int k = 0; k < lstOpenedOrders2.Count; k++)
			{
				if (GClass86.smethod_2(lstOpenedOrders2[k].Comment, lstInstruments[i].Comment) && lstOpenedOrders2[k].Symbol == nameForInstrument2)
				{
					num++;
				}
			}
			lstInstruments[i].CloseAll = true;
			CheckForCloseAll(lstInstruments[i]);
			if (num > 0 && i != lstInstruments.Count - 1)
			{
				Thread.Sleep(PauseBtwCloseLocks * 1000);
			}
		}
		CloseAll = false;
	}
}
