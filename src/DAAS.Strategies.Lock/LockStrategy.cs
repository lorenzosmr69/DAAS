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
using InstrumentsManagement;
using Microsoft.Win32;
using TradingAPI.MT4Server;
using mtapi.mt5;

namespace DAAS.Strategies.Lock;

public partial class LockStrategy : GInterface3
{
	private sealed class Class621
	{
		public FXOrder fxorder_0;

		internal bool method_0(TLockInstrument tlockInstrument_0)
		{
			return tlockInstrument_0.tempId2 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class622
	{
		public FXOrder fxorder_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == fxorder_0.Symbol;
		}
	}

	private sealed class Class623
	{
		public FXOrder fxorder_0;

		public FXOrder fxorder_1;

		public LockStrategy lockStrategy_0;

		internal bool method_0(FXOrder fxorder_2)
		{
			return fxorder_2.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_1(FXOrder fxorder_2)
		{
			return fxorder_2.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_2(FXOrder fxorder_2)
		{
			return fxorder_2.APIclientId == fxorder_0.APIclientId;
		}

		internal bool method_3(FXOrder fxorder_2)
		{
			return fxorder_2.APIclientId == fxorder_0.APIclientId;
		}

		internal bool method_4(FXOrder fxorder_2)
		{
			return fxorder_2.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_5(FXOrder fxorder_2)
		{
			return fxorder_2.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_6(FXOrder fxorder_2)
		{
			return fxorder_2.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_7(FXOrder fxorder_2)
		{
			return fxorder_2.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_8(FXOrder fxorder_2)
		{
			return fxorder_2.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_9(FXOrder fxorder_2)
		{
			return fxorder_2.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_10(TLockInstrument tlockInstrument_0)
		{
			return tlockInstrument_0.tempId1 == fxorder_0.ClientOrderId;
		}

		internal bool method_11(FXOrder fxorder_2)
		{
			if (fxorder_2.ClientOrderId == fxorder_0.ClientOrderId)
			{
				return fxorder_2.Symbol == fxorder_0.Symbol;
			}
			return false;
		}

		internal bool method_12(FXOrder fxorder_2)
		{
			return fxorder_2.CloseOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_13(FXOrder fxorder_2)
		{
			return fxorder_2.APIclientId == fxorder_0.APIclientId;
		}

		internal bool method_14(FXOrder fxorder_2)
		{
			return fxorder_2.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_15(FXOrder fxorder_2)
		{
			return fxorder_2.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_16(FXOrder fxorder_2)
		{
			return fxorder_2.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_17(TLockInstrument tlockInstrument_0)
		{
			return tlockInstrument_0.tempId2 == fxorder_0.ClientOrderId;
		}

		internal bool method_18(FXOrder fxorder_2)
		{
			if (fxorder_2.ClientOrderId == fxorder_0.ClientOrderId)
			{
				return fxorder_2.Symbol == fxorder_0.Symbol;
			}
			return false;
		}

		internal bool method_19(FXOrder fxorder_2)
		{
			return fxorder_2.CloseOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_20(FXOrder fxorder_2)
		{
			return fxorder_2.APIclientId == fxorder_0.APIclientId;
		}

		internal bool method_21(FXOrder fxorder_2)
		{
			return fxorder_2.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_22(FXOrder fxorder_2)
		{
			if (fxorder_2.ExchangeOrderId != string.Empty && fxorder_2.ExchangeOrderId == fxorder_0.ExchangeOrderId)
			{
				return true;
			}
			if (fxorder_2.PositionId != string.Empty)
			{
				return fxorder_2.PositionId == fxorder_0.PositionId;
			}
			return false;
		}
	}

	private sealed class Class624
	{
		public TLockInstrument tlockInstrument_0;
	}

	private sealed class Class625
	{
		public LockStrategy lockStrategy_0;

		public int int_0;

		public Func<FXOrder, bool> func_0;

		public Func<FXOrder, bool> func_1;

		internal bool method_0(FXOrder fxorder_0)
		{
			return (DateTime.Now - fxorder_0.CreationDate).TotalSeconds > (double)lockStrategy_0.lstInstruments[int_0].MinTime;
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			return fxorder_0.PipsProfit(lockStrategy_0.lstInstruments[int_0].CurrBid1, lockStrategy_0.lstInstruments[int_0].CurrAsk1, Math.Pow(10.0, -lockStrategy_0.lstInstruments[int_0].Digits)) > (double)lockStrategy_0.lstInstruments[int_0].MinPips;
		}
	}

	private sealed class Class626
	{
		public FXOrder fxorder_0;

		internal bool method_0(TLockInstrument tlockInstrument_0)
		{
			return tlockInstrument_0.tempId1 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class627
	{
		public ordSide ordSide_0;

		public Class632 class632_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == class632_0.string_1 && fxorder_0.Symbol == class632_0.string_0)
			{
				return fxorder_0.Side == ordSide_0;
			}
			return false;
		}
	}

	[Serializable]
	private sealed class Class628
	{
		public static readonly Class628 class628_0 = new Class628();

		public static Predicate<GClass47> predicate_0;

		public static Predicate<GClass47> predicate_1;

		public static Comparison<TLockInstrument> comparison_0;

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

		internal int method_2(TLockInstrument tlockInstrument_0, TLockInstrument tlockInstrument_1)
		{
			return tlockInstrument_0.Name.CompareTo(tlockInstrument_1.Name);
		}

		internal double method_3(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}

		internal double method_4(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}
	}

	private sealed class Class629
	{
		public FXOrder fxorder_0;

		public FXOrder fxorder_1;

		public int int_0;

		public FXSession fxsession_0;

		public FXOrder fxorder_2;

		public int int_1;

		public TLockInstrument tlockInstrument_0;

		public LockStrategy lockStrategy_0;

		public List<FXOrder> list_0;

		internal void method_0()
		{
			fxorder_0.ClientOrderId = Class439.smethod_0(-435416498);
			fxorder_1.CloseOrderId = Class439.smethod_0(-435416498);
			Thread.Sleep(int_0);
			if (!(fxsession_0.TradeSession as GInterface0).CloseOrder(fxorder_2))
			{
				fxorder_0.ClientOrderId = string.Empty;
				fxorder_1.CloseOrderId = string.Empty;
				if (int_1 == 1)
				{
					tlockInstrument_0.ProcessingOrder2 = false;
				}
				else
				{
					tlockInstrument_0.ProcessingOrder1 = false;
				}
				lockStrategy_0.WriteLog(Class439.smethod_0(-435367331));
			}
			else
			{
				fxorder_0.ClientOrderId = fxorder_2.ClientOrderId;
				fxorder_1.CloseOrderId = fxorder_2.ClientOrderId;
				if (int_1 == 1)
				{
					tlockInstrument_0.tempId2 = fxorder_2.ClientOrderId;
				}
				else
				{
					tlockInstrument_0.tempId1 = fxorder_2.ClientOrderId;
				}
				list_0.Add(fxorder_2);
			}
		}
	}

	private sealed class Class630
	{
		public FXOrder fxorder_0;

		public Class636 class636_0;

		internal bool method_0(TLockInstrument tlockInstrument_0)
		{
			if (tlockInstrument_0.Comment == fxorder_0.Comment)
			{
				return fxorder_0.Symbol == class636_0.lockStrategy_0.GetTradingNameForInstrument(tlockInstrument_0, class636_0.string_0, class636_0.list_0, class636_0.bool_0);
			}
			return false;
		}

		internal bool method_1(TLockInstrument tlockInstrument_0)
		{
			if (tlockInstrument_0.Comment == fxorder_0.Comment)
			{
				return fxorder_0.Symbol == class636_0.lockStrategy_0.GetTradingNameForInstrument(tlockInstrument_0, class636_0.string_0, class636_0.list_0, class636_0.bool_0);
			}
			return false;
		}
	}

	private sealed class Class631
	{
		public TLockInstrument tlockInstrument_0;

		public LockStrategy lockStrategy_0;

		internal void method_0()
		{
			lockStrategy_0.OpenInitialLock(tlockInstrument_0, background: true);
		}
	}

	private sealed class Class632
	{
		public string string_0;

		public string string_1;

		public string string_2;

		internal bool method_0(FXOrder fxorder_0)
		{
			if (fxorder_0.Symbol == string_0 && fxorder_0.Comment == string_1)
			{
				return fxorder_0.IsVirtual;
			}
			return false;
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			if (fxorder_0.Symbol == string_2 && fxorder_0.Comment == string_1)
			{
				return fxorder_0.IsVirtual;
			}
			return false;
		}
	}

	private sealed class Class633
	{
		public string string_0;

		public List<string> list_0;

		public bool bool_0;

		public Class623 class623_0;

		internal bool method_0(TLockInstrument tlockInstrument_0)
		{
			if (tlockInstrument_0.Comment == class623_0.fxorder_1.Comment)
			{
				return class623_0.fxorder_1.Symbol == class623_0.lockStrategy_0.GetTradingNameForInstrument(tlockInstrument_0, string_0, list_0, bool_0);
			}
			return false;
		}
	}

	private sealed class Class634
	{
		public FXOrder fxorder_0;

		public string string_0;

		public Class624 class624_0;

		internal bool method_0(FXOrder fxorder_1)
		{
			if (fxorder_1.Comment == class624_0.tlockInstrument_0.Comment && fxorder_1.Symbol == string_0)
			{
				return fxorder_1.Side == fxorder_0.Side;
			}
			return false;
		}
	}

	private sealed class Class635
	{
		public FXOrder fxorder_0;

		public int int_0;

		public FXSession fxsession_0;

		public FXOrder fxorder_1;

		public int int_1;

		public TLockInstrument tlockInstrument_0;

		public LockStrategy lockStrategy_0;

		public List<FXOrder> list_0;

		internal void method_0()
		{
			fxorder_0.ClientOrderId = Class439.smethod_0(-435416498);
			Thread.Sleep(int_0);
			if (!(fxsession_0.TradeSession as GInterface0).SendOrder(fxorder_1))
			{
				fxorder_0.ClientOrderId = string.Empty;
				if (int_1 == 2)
				{
					tlockInstrument_0.ProcessingOrder1 = false;
					tlockInstrument_0.tempId1 = string.Empty;
				}
				else
				{
					tlockInstrument_0.ProcessingOrder2 = false;
					tlockInstrument_0.tempId2 = string.Empty;
				}
				lockStrategy_0.WriteLog(Class439.smethod_0(-435367331));
			}
			else
			{
				list_0.Add(fxorder_1);
				if (int_1 == 2)
				{
					tlockInstrument_0.tempId1 = fxorder_1.ClientOrderId;
				}
				else
				{
					tlockInstrument_0.tempId2 = fxorder_1.ClientOrderId;
				}
				fxorder_0.ClientOrderId = fxorder_1.ClientOrderId;
			}
		}
	}

	private sealed class Class636
	{
		public LockStrategy lockStrategy_0;

		public string string_0;

		public List<string> list_0;

		public bool bool_0;
	}

	private List<PendingAlert> list_0;

	private double double_0;

	private bool bool_0;

	private bool bool_1 = true;

	private string string_0 = string.Empty;

	private StrategyStatus strategyStatus_0 = StrategyStatus.Stopped;

	private StrategyType strategyType_0 = StrategyType.Lock;

	private int int_0;

	private int int_1;

	private bool bool_2;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private string string_3 = string.Empty;

	private bool bool_3;

	private bool bool_4 = true;

	private bool bool_5 = true;

	private bool bool_6;

	private bool bool_7;

	private bool bool_8 = true;

	private bool bool_9 = true;

	private bool bool_10 = true;

	private bool bool_11 = true;

	private int int_2;

	private int int_3;

	public FXSession FastSession;

	public FXSession SlowSession1;

	public FXSession SlowSession2;

	public List<FXOrder> lstOpenedOrders1;

	public List<FXOrder> lstOrdersSent1;

	public List<FXOrder> lstHistoryOrders1;

	public List<FXOrder> lstOpenedOrders2;

	public List<FXOrder> lstOrdersSent2;

	public List<FXOrder> lstHistoryOrders2;

	public List<TLockInstrument> lstInstruments;

	public List<string> ActivityLog;

	public List<string> MappingList1;

	public List<string> MappingList2;

	private string string_4 = string.Empty;

	private string string_5 = string.Empty;

	private string string_6 = string.Empty;

	private string string_7 = string.Empty;

	private bool bool_12;

	private TimeSpan timeSpan_0 = TimeSpan.Zero;

	private TimeSpan timeSpan_1 = TimeSpan.Zero;

	private int int_4;

	private int int_5;

	private int int_6 = 2;

	private int int_7 = 60;

	private int int_8;

	private bool bool_13;

	private int int_9 = 2;

	private int int_10 = 60;

	private int int_11;

	private bool bool_14;

	private bool bool_15;

	private bool bool_16;

	private string string_8 = Class439.smethod_0(-435410784);

	private string string_9 = Class439.smethod_0(-435410784);

	private bool bool_17;

	private bool bool_18;

	private string string_10 = Class439.smethod_0(-435410784);

	private string string_11 = Class439.smethod_0(-435410784);

	private bool bool_19;

	private bool bool_20;

	private bool bool_21 = true;

	private bool bool_22;

	private bool bool_23;

	private bool bool_24;

	private TimeSpan timeSpan_2 = new TimeSpan(0, 0, 0);

	private int int_12 = 3;

	private int int_13 = 3;

	private int int_14 = 3;

	private bool bool_25;

	private int int_15 = 180;

	private int int_16 = 5;

	private int int_17 = 5;

	private int int_18;

	private int int_19;

	private bool bool_26;

	private double double_1;

	private int int_20;

	private int int_21;

	private int int_22;

	private bool bool_27;

	private bool bool_28;

	private int int_23;

	private bool bool_29;

	private int int_24;

	private bool bool_30;

	private int int_25;

	private int int_26;

	private bool bool_31;

	private int int_27;

	private int int_28;

	private bool bool_32;

	private double double_2;

	private double double_3;

	private double double_4;

	private bool bool_33;

	private bool bool_34;

	private bool bool_35;

	public bool NewOrder;

	public DateTime OrderSentTime;

	private int int_29;

	private GForm32 gform32_0;

	private object object_0 = new object();

	public DateTime orderLastSentTime1 = DateTime.MinValue;

	public DateTime orderLastSentTime2 = DateTime.MinValue;

	public bool CloseAll;

	private System.Timers.Timer timer_0;

	public bool useSlash1;

	public bool useSlash2;

	private int int_30;

	private int int_31;

	private int int_32;

	private int int_33;

	private Random random_0 = new Random(Environment.TickCount);

	private ConnectionStatus connectionStatus_0;

	private ConnectionStatus connectionStatus_1;

	private CancellationTokenSource cancellationTokenSource_0 = new CancellationTokenSource();

	private ConcurrentQueue<GClass77> concurrentQueue_0;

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

	public bool allowArbitrage1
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

	public bool allowArbitrage2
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

	public bool CloseWithSL1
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

	public bool CloseWithSL2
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

	public bool AllowOpen1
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

	public bool AllowClose1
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

	public bool AllowOpen2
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

	public bool AllowClose2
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

	public int TPDelay1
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

	public int TPDelay2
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

	public bool ReverseTrading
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

	public int OffsetCalcPeriod1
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

	public int OffsetCalcInterval1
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

	public int OffsetCalcMinticks1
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
			return int_9;
		}
		[CompilerGenerated]
		set
		{
			int_9 = value;
		}
	}

	public int OffsetCalcInterval2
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

	public int OffsetCalcMinticks2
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

	public bool OpenWithLimitOrders1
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

	public bool CloseWithLimitOrders1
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

	public string LimitOrdersTypeOpen1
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

	public string LimitOrdersTypeClose1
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

	public bool OpenWithLimitOrders2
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

	public bool CloseWithLimitOrders2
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

	public string LimitOrdersTypeOpen2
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

	public string LimitOrdersTypeClose2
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

	public bool CloseOnMonday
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

	public bool CloseOnTuesday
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

	public bool CloseOnWednesday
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

	public bool CloseOnThursday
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

	public bool CloseOnFriday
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

	public bool CloseOnSaturday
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
			return int_12;
		}
		[CompilerGenerated]
		set
		{
			int_12 = value;
		}
	}

	public int PauseBtwOpenLocks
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

	public int PauseBtwArbOrders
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

	public bool ReopenLock
	{
		[CompilerGenerated]
		get
		{
			return bool_25;
		}
		[CompilerGenerated]
		set
		{
			bool_25 = value;
		}
	}

	public int ReopenDelay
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

	public int MaxLockAttempts1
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

	public int MaxLockAttempts2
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

	public int MaxDelay1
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

	public int MaxDelay2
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

	public bool EnableEquityControl
	{
		[CompilerGenerated]
		get
		{
			return bool_26;
		}
		[CompilerGenerated]
		set
		{
			bool_26 = value;
		}
	}

	public double TotalInitialEquity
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

	public int MaxEquityLossPercent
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

	public int MaxEquityLossValue
	{
		[CompilerGenerated]
		get
		{
			return int_21;
		}
		[CompilerGenerated]
		set
		{
			int_21 = value;
		}
	}

	public int EquityLowBarrrier
	{
		[CompilerGenerated]
		get
		{
			return int_22;
		}
		[CompilerGenerated]
		set
		{
			int_22 = value;
		}
	}

	public bool CheckSpreads
	{
		[CompilerGenerated]
		get
		{
			return bool_27;
		}
		[CompilerGenerated]
		set
		{
			bool_27 = value;
		}
	}

	public bool CloseLocks
	{
		[CompilerGenerated]
		get
		{
			return bool_28;
		}
		[CompilerGenerated]
		set
		{
			bool_28 = value;
		}
	}

	public int HardSLFactor
	{
		[CompilerGenerated]
		get
		{
			return int_23;
		}
		[CompilerGenerated]
		set
		{
			int_23 = value;
		}
	}

	public bool sendExecutionTimeAlerts
	{
		[CompilerGenerated]
		get
		{
			return bool_29;
		}
		[CompilerGenerated]
		set
		{
			bool_29 = value;
		}
	}

	public int maxExecutionTime
	{
		[CompilerGenerated]
		get
		{
			return int_24;
		}
		[CompilerGenerated]
		set
		{
			int_24 = value;
		}
	}

	public bool randomTimeCorrection
	{
		[CompilerGenerated]
		get
		{
			return bool_30;
		}
		[CompilerGenerated]
		set
		{
			bool_30 = value;
		}
	}

	public int randomTimeCorrectionFrom
	{
		[CompilerGenerated]
		get
		{
			return int_25;
		}
		[CompilerGenerated]
		set
		{
			int_25 = value;
		}
	}

	public int randomTimeCorrectionTo
	{
		[CompilerGenerated]
		get
		{
			return int_26;
		}
		[CompilerGenerated]
		set
		{
			int_26 = value;
		}
	}

	public bool randomPauseCorrection
	{
		[CompilerGenerated]
		get
		{
			return bool_31;
		}
		[CompilerGenerated]
		set
		{
			bool_31 = value;
		}
	}

	public int randomPauseCorrectionFrom
	{
		[CompilerGenerated]
		get
		{
			return int_27;
		}
		[CompilerGenerated]
		set
		{
			int_27 = value;
		}
	}

	public int randomPauseCorrectionTo
	{
		[CompilerGenerated]
		get
		{
			return int_28;
		}
		[CompilerGenerated]
		set
		{
			int_28 = value;
		}
	}

	public bool randomLots
	{
		[CompilerGenerated]
		get
		{
			return bool_32;
		}
		[CompilerGenerated]
		set
		{
			bool_32 = value;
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
			return bool_33;
		}
		[CompilerGenerated]
		set
		{
			bool_33 = value;
		}
	}

	public bool RealComments1
	{
		[CompilerGenerated]
		get
		{
			return bool_34;
		}
		[CompilerGenerated]
		set
		{
			bool_34 = value;
		}
	}

	public bool RealComments2
	{
		[CompilerGenerated]
		get
		{
			return bool_35;
		}
		[CompilerGenerated]
		set
		{
			bool_35 = value;
		}
	}

	public LockStrategy(List<PendingAlert> _pendingAlerts)
	{
		pendingAlerts = _pendingAlerts;
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		lstInstruments = new List<TLockInstrument>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		ActivityLog = new List<string>();
		label = Class439.smethod_0(-435366463) + Guid.NewGuid().ToString();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		TimeSpan timeSpan = DateTime.Now - DateTime.UtcNow;
		CloseTime = new TimeSpan(0, 20, 30, 0) + timeSpan;
	}

	public LockStrategy(LockStrategy srcStrategy)
	{
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		lstInstruments = new List<TLockInstrument>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		ActivityLog = new List<string>();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		PropertyInfo[] properties = typeof(LockStrategy).GetProperties();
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
		for (int j = 0; j < srcStrategy.lstInstruments.Count; j++)
		{
			lstInstruments.Add(new TLockInstrument(srcStrategy.lstInstruments[j]));
		}
		CreateMappingList(MappingList1, Mapping1);
		CreateMappingList(MappingList2, Mapping2);
		pendingAlerts = srcStrategy.pendingAlerts;
	}

	public void editParameters(List<object> arbStrategies, List<FXSession> SessionsList, string Permissions, GClass57 pGlobalTranslater)
	{
		if (gform32_0 == null)
		{
			gform32_0 = new GForm32(this, Permissions, SessionsList, pGlobalTranslater);
			if (Permissions[15] == '1')
			{
				gform32_0.Icon = Class492.smethod_3();
			}
			if (Permissions[21] == '1')
			{
				gform32_0.Icon = Class492.smethod_12();
			}
			if (Permissions[24] == '1')
			{
				gform32_0.Icon = Class492.smethod_10();
			}
			gform32_0.FormClosed += gform32_0_FormClosed;
			gform32_0.Show();
		}
		else
		{
			if (gform32_0.WindowState == FormWindowState.Minimized)
			{
				gform32_0.WindowState = FormWindowState.Normal;
			}
			gform32_0.BringToFront();
		}
	}

	private void gform32_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform32_0 = null;
	}

	public void loadFromRegistry(string Key)
	{
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(Key);
			singleSession = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366435), Class439.smethod_0(-435413510)).ToString());
			autorun = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366495), Class439.smethod_0(-435413510)).ToString());
			enabled = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366477), Class439.smethod_0(-435391942)).ToString());
			label = registryKey.GetValue(Class439.smethod_0(-435393750), string.Empty).ToString();
			type = (StrategyType)Enum.Parse(typeof(StrategyType), registryKey.GetValue(Class439.smethod_0(-435405616), Class439.smethod_0(-435366515)).ToString());
			NewsAction = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366504), Class439.smethod_0(-435408758)).ToString());
			FastSessionName = registryKey.GetValue(Class439.smethod_0(-435366551), string.Empty).ToString();
			SlowSessionName1 = registryKey.GetValue(Class439.smethod_0(-435366541), string.Empty).ToString();
			SlowSessionName2 = registryKey.GetValue(Class439.smethod_0(-435366566), string.Empty).ToString();
			OpenWithLimitOrders1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366611), Class439.smethod_0(-435413510)).ToString());
			CloseWithLimitOrders1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366648), Class439.smethod_0(-435413510)).ToString());
			LimitOrdersTypeOpen1 = registryKey.GetValue(Class439.smethod_0(-435366636), Class439.smethod_0(-435410784)).ToString();
			LimitOrdersTypeClose1 = registryKey.GetValue(Class439.smethod_0(-435366669), Class439.smethod_0(-435410784)).ToString();
			OpenWithLimitOrders2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366689), Class439.smethod_0(-435413510)).ToString());
			CloseWithLimitOrders2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366726), Class439.smethod_0(-435413510)).ToString());
			LimitOrdersTypeOpen2 = registryKey.GetValue(Class439.smethod_0(-435366778), Class439.smethod_0(-435410784)).ToString();
			LimitOrdersTypeClose2 = registryKey.GetValue(Class439.smethod_0(-435366803), Class439.smethod_0(-435410784)).ToString();
			TimeToStartTrade = TimeSpan.Parse(registryKey.GetValue(Class439.smethod_0(-435366839), Class439.smethod_0(-435408758)).ToString());
			TimeToStopTrade = TimeSpan.Parse(registryKey.GetValue(Class439.smethod_0(-435366831), Class439.smethod_0(-435408758)).ToString());
			MinOrdLifetime = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366856), Class439.smethod_0(-435408758)).ToString());
			TradePause = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366910), Class439.smethod_0(-435408758)).ToString());
			ReverseTrading = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366896), Class439.smethod_0(-435413510)).ToString());
			OffsetCalcPeriod1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365894), Class439.smethod_0(-435356985)).ToString());
			OffsetCalcInterval1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365950), Class439.smethod_0(-435365976)).ToString());
			OffsetCalcMinticks1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365978), Class439.smethod_0(-435408758)).ToString());
			VerboseOffsetToLog1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366004), Class439.smethod_0(-435413510)).ToString());
			OffsetCalcPeriod2 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366038), Class439.smethod_0(-435356985)).ToString());
			OffsetCalcInterval2 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366030), Class439.smethod_0(-435365976)).ToString());
			OffsetCalcMinticks2 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366056), Class439.smethod_0(-435408758)).ToString());
			VerboseOffsetToLog2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366106), Class439.smethod_0(-435413510)).ToString());
			suffix1 = registryKey.GetValue(Class439.smethod_0(-435366132), string.Empty).ToString();
			Mapping1 = registryKey.GetValue(Class439.smethod_0(-435366114), string.Empty).ToString();
			suffix2 = registryKey.GetValue(Class439.smethod_0(-435366167), string.Empty).ToString();
			Mapping2 = registryKey.GetValue(Class439.smethod_0(-435366149), string.Empty).ToString();
			AutoMapping = !bool.TryParse(registryKey.GetValue("AutoMapping", "True").ToString(), out bool autoMapping) || autoMapping;
			UseNewsFilter = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366198), Class439.smethod_0(-435413510)).ToString());
			EnableEquityControl = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366178), Class439.smethod_0(-435413510)).ToString());
			TotalInitialEquity = double.Parse(registryKey.GetValue(Class439.smethod_0(-435366236), Class439.smethod_0(-435408758)).ToString());
			MaxEquityLossPercent = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366259), Class439.smethod_0(-435408758)).ToString());
			MaxEquityLossValue = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366296), Class439.smethod_0(-435408758)).ToString());
			EquityLowBarrrier = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366287), Class439.smethod_0(-435408758)).ToString());
			ReopenLock = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366311), Class439.smethod_0(-435404847)).ToString());
			ReopenDelay = Math.Max(int.Parse(registryKey.GetValue(Class439.smethod_0(-435366354), Class439.smethod_0(-435366340)).ToString()), 60);
			MaxLockAttempts1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365397), Class439.smethod_0(-435416490)).ToString());
			MaxLockAttempts2 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365390), Class439.smethod_0(-435416490)).ToString());
			MaxDelay1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365435), Class439.smethod_0(-435408758)).ToString());
			MaxDelay2 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365419), Class439.smethod_0(-435408758)).ToString());
			RealComments1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435312869), Class439.smethod_0(-435413510)).ToString());
			RealComments2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435312913), Class439.smethod_0(-435413510)).ToString());
			CloseOnMonday = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365467), Class439.smethod_0(-435404847)).ToString());
			CloseOnTuesday = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365495), Class439.smethod_0(-435404847)).ToString());
			CloseOnWednesday = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365486), Class439.smethod_0(-435404847)).ToString());
			CloseOnThursday = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365531), Class439.smethod_0(-435404847)).ToString());
			CloseOnFriday = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365553), Class439.smethod_0(-435404847)).ToString());
			CloseOnSaturday = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365549), Class439.smethod_0(-435404847)).ToString());
			CloseTime = TimeSpan.Parse(registryKey.GetValue(Class439.smethod_0(-435365595), Class439.smethod_0(-435408758)).ToString());
			CheckSpreads = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365579), Class439.smethod_0(-435404847)).ToString());
			CloseLocks = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365608), Class439.smethod_0(-435404847)).ToString());
			HardSLFactor = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365655), Class439.smethod_0(-435408758)).ToString());
			PauseBtwCloseLocks = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365636), Class439.smethod_0(-435408758)).ToString());
			PauseBtwOpenLocks = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365691), Class439.smethod_0(-435408758)).ToString());
			PauseBtwArbOrders = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365715), Class439.smethod_0(-435408758)).ToString());
			allowArbitrage1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365707), Class439.smethod_0(-435404838)).ToString());
			allowArbitrage2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365729), Class439.smethod_0(-435404838)).ToString());
			AllowOpen1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435347475), Class439.smethod_0(-435404838)).ToString());
			AllowOpen2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435347470), Class439.smethod_0(-435404838)).ToString());
			TPDelay1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365791), Class439.smethod_0(-435408758)).ToString());
			TPDelay2 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365776), Class439.smethod_0(-435408758)).ToString());
			CloseWithSL1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365821), Class439.smethod_0(-435404847)).ToString());
			CloseWithSL2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365802), Class439.smethod_0(-435404847)).ToString());
			sendExecutionTimeAlerts = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435347592), Class439.smethod_0(-435404847)).ToString());
			maxExecutionTime = int.Parse(registryKey.GetValue(Class439.smethod_0(-435347622), Class439.smethod_0(-435408758)).ToString());
			randomTimeCorrection = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365837), Class439.smethod_0(-435404847)).ToString());
			randomTimeCorrectionFrom = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365858), Class439.smethod_0(-435408758)).ToString());
			randomTimeCorrectionTo = int.Parse(registryKey.GetValue(Class439.smethod_0(-435364871), Class439.smethod_0(-435408758)).ToString());
			randomPauseCorrection = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435364902), Class439.smethod_0(-435404847)).ToString());
			randomPauseCorrectionFrom = int.Parse(registryKey.GetValue(Class439.smethod_0(-435364954), Class439.smethod_0(-435408758)).ToString());
			randomPauseCorrectionTo = int.Parse(registryKey.GetValue(Class439.smethod_0(-435364986), Class439.smethod_0(-435408758)).ToString());
			randomLots = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435312909), Class439.smethod_0(-435404847)).ToString());
			minRandomLot = double.Parse(registryKey.GetValue(Class439.smethod_0(-435312960), Class439.smethod_0(-435408758)).ToString());
			maxRandomLot = double.Parse(registryKey.GetValue(Class439.smethod_0(-435312937), Class439.smethod_0(-435408758)).ToString());
			stepRandomLot = double.Parse(registryKey.GetValue(Class439.smethod_0(-435312966), Class439.smethod_0(-435408758)).ToString());
			DisableTradingAfterDisconnect = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435313010), Class439.smethod_0(-435404847)).ToString());
			PnL = double.Parse(registryKey.GetValue(Class439.smethod_0(-435365851), Class439.smethod_0(-435408758)).ToString());
			method_14(Key);
			method_16(Key);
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

	public void saveToRegistry(string Key)
	{
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(Key);
			registryKey.SetValue(Class439.smethod_0(-435366435), singleSession.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366495), autorun.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366477), enabled.ToString());
			registryKey.SetValue(Class439.smethod_0(-435393750), label);
			registryKey.SetValue(Class439.smethod_0(-435405616), type.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366504), NewsAction.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366551), FastSessionName);
			registryKey.SetValue(Class439.smethod_0(-435366541), SlowSessionName1);
			registryKey.SetValue(Class439.smethod_0(-435366566), SlowSessionName2);
			registryKey.SetValue(Class439.smethod_0(-435366611), OpenWithLimitOrders1.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366648), CloseWithLimitOrders1.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366636), LimitOrdersTypeOpen1);
			registryKey.SetValue(Class439.smethod_0(-435366669), LimitOrdersTypeClose1);
			registryKey.SetValue(Class439.smethod_0(-435366689), OpenWithLimitOrders2.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366726), CloseWithLimitOrders2.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366778), LimitOrdersTypeOpen2);
			registryKey.SetValue(Class439.smethod_0(-435366803), LimitOrdersTypeClose2);
			registryKey.SetValue(Class439.smethod_0(-435365397), MaxLockAttempts1);
			registryKey.SetValue(Class439.smethod_0(-435365390), MaxLockAttempts2);
			registryKey.SetValue(Class439.smethod_0(-435365435), MaxDelay1);
			registryKey.SetValue(Class439.smethod_0(-435365419), MaxDelay2);
			registryKey.SetValue(Class439.smethod_0(-435366839), TimeToStartTrade.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366831), TimeToStopTrade.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366856), MinOrdLifetime);
			registryKey.SetValue(Class439.smethod_0(-435366910), TradePause);
			registryKey.SetValue(Class439.smethod_0(-435366896), ReverseTrading);
			registryKey.SetValue(Class439.smethod_0(-435365894), OffsetCalcPeriod1);
			registryKey.SetValue(Class439.smethod_0(-435365950), OffsetCalcInterval1);
			registryKey.SetValue(Class439.smethod_0(-435365978), OffsetCalcMinticks1);
			registryKey.SetValue(Class439.smethod_0(-435366004), VerboseOffsetToLog1);
			registryKey.SetValue(Class439.smethod_0(-435366038), OffsetCalcPeriod2);
			registryKey.SetValue(Class439.smethod_0(-435366030), OffsetCalcInterval2);
			registryKey.SetValue(Class439.smethod_0(-435366056), OffsetCalcMinticks2);
			registryKey.SetValue(Class439.smethod_0(-435366106), VerboseOffsetToLog2);
			registryKey.SetValue(Class439.smethod_0(-435366132), suffix1);
			registryKey.SetValue(Class439.smethod_0(-435366114), Mapping1);
			registryKey.SetValue(Class439.smethod_0(-435366167), suffix2);
			registryKey.SetValue(Class439.smethod_0(-435366149), Mapping2);
			registryKey.SetValue("AutoMapping", AutoMapping);
			registryKey.SetValue(Class439.smethod_0(-435366198), UseNewsFilter);
			registryKey.SetValue(Class439.smethod_0(-435366178), EnableEquityControl);
			registryKey.SetValue(Class439.smethod_0(-435366236), TotalInitialEquity);
			registryKey.SetValue(Class439.smethod_0(-435366259), MaxEquityLossPercent);
			registryKey.SetValue(Class439.smethod_0(-435366296), MaxEquityLossValue);
			registryKey.SetValue(Class439.smethod_0(-435366287), EquityLowBarrrier);
			registryKey.SetValue(Class439.smethod_0(-435366311), ReopenLock);
			registryKey.SetValue(Class439.smethod_0(-435366354), ReopenDelay);
			registryKey.SetValue(Class439.smethod_0(-435365467), CloseOnMonday);
			registryKey.SetValue(Class439.smethod_0(-435365495), CloseOnTuesday);
			registryKey.SetValue(Class439.smethod_0(-435365486), CloseOnWednesday);
			registryKey.SetValue(Class439.smethod_0(-435365531), CloseOnThursday);
			registryKey.SetValue(Class439.smethod_0(-435365553), CloseOnFriday);
			registryKey.SetValue(Class439.smethod_0(-435365549), CloseOnSaturday);
			registryKey.SetValue(Class439.smethod_0(-435365595), CloseTime.ToString());
			registryKey.SetValue(Class439.smethod_0(-435365579), CheckSpreads);
			registryKey.SetValue(Class439.smethod_0(-435365608), CloseLocks);
			registryKey.SetValue(Class439.smethod_0(-435365655), HardSLFactor);
			registryKey.SetValue(Class439.smethod_0(-435365636), PauseBtwCloseLocks);
			registryKey.SetValue(Class439.smethod_0(-435365691), PauseBtwOpenLocks);
			registryKey.SetValue(Class439.smethod_0(-435365715), PauseBtwArbOrders);
			registryKey.SetValue(Class439.smethod_0(-435365707), allowArbitrage1);
			registryKey.SetValue(Class439.smethod_0(-435365729), allowArbitrage2);
			registryKey.SetValue(Class439.smethod_0(-435347475), AllowOpen1);
			registryKey.SetValue(Class439.smethod_0(-435347470), AllowOpen2);
			registryKey.SetValue(Class439.smethod_0(-435365791), TPDelay1);
			registryKey.SetValue(Class439.smethod_0(-435365776), TPDelay2);
			registryKey.SetValue(Class439.smethod_0(-435365821), CloseWithSL1);
			registryKey.SetValue(Class439.smethod_0(-435365802), CloseWithSL2);
			registryKey.SetValue(Class439.smethod_0(-435347592), sendExecutionTimeAlerts);
			registryKey.SetValue(Class439.smethod_0(-435347622), maxExecutionTime);
			registryKey.SetValue(Class439.smethod_0(-435365837), randomTimeCorrection);
			registryKey.SetValue(Class439.smethod_0(-435365858), randomTimeCorrectionFrom);
			registryKey.SetValue(Class439.smethod_0(-435364871), randomTimeCorrectionTo);
			registryKey.SetValue(Class439.smethod_0(-435364902), randomPauseCorrection);
			registryKey.SetValue(Class439.smethod_0(-435364954), randomPauseCorrectionFrom);
			registryKey.SetValue(Class439.smethod_0(-435364986), randomPauseCorrectionTo);
			registryKey.SetValue(Class439.smethod_0(-435312909), randomLots);
			registryKey.SetValue(Class439.smethod_0(-435312960), minRandomLot);
			registryKey.SetValue(Class439.smethod_0(-435312937), maxRandomLot);
			registryKey.SetValue(Class439.smethod_0(-435312966), stepRandomLot);
			registryKey.SetValue(Class439.smethod_0(-435313010), DisableTradingAfterDisconnect);
			registryKey.SetValue(Class439.smethod_0(-435312869), RealComments1);
			registryKey.SetValue(Class439.smethod_0(-435312913), RealComments2);
			registryKey.SetValue(Class439.smethod_0(-435365851), PnL);
			method_13(Key);
			method_15(Key);
			GClass30.smethod_12(label, ActivityLog, Class439.smethod_0(-435360175), bool_0: false);
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435365076) + ex.Message);
		}
	}

	public bool ProcessOrder(FXSession session, FXOrder order)
	{
		Class623 @class = new Class623();
		@class.fxorder_0 = order;
		@class.lockStrategy_0 = this;
		if (session != SlowSession1 && session != SlowSession2)
		{
			return false;
		}
		FXOrder fXOrder = null;
		@class.fxorder_1 = null;
		FXOrder fXOrder2 = null;
		FXOrder fXOrder3 = null;
		TLockInstrument tLockInstrument = null;
		List<FXOrder> list = null;
		List<FXOrder> list2 = null;
		List<FXOrder> list3 = null;
		List<FXOrder> list4 = null;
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
				@class.fxorder_1 = lstOpenedOrders1.FirstOrDefault(@class.method_6);
				list = lstOpenedOrders1;
				list2 = lstOpenedOrders2;
				list3 = lstHistoryOrders1;
				list4 = lstHistoryOrders2;
			}
			if (flag2)
			{
				@class.fxorder_1 = lstOpenedOrders2.FirstOrDefault(@class.method_7);
				list = lstOpenedOrders2;
				list2 = lstOpenedOrders1;
				list3 = lstHistoryOrders2;
				list4 = lstHistoryOrders1;
			}
		}
		else if (flag)
		{
			if (@class.fxorder_0.ClientOrderId != string.Empty)
			{
				fXOrder = lstOrdersSent1.FirstOrDefault(@class.method_8);
				if (fXOrder != null && @class.fxorder_0.Symbol == string.Empty)
				{
					@class.fxorder_0.Symbol = fXOrder.Symbol;
				}
				fXOrder2 = lstOpenedOrders2.FirstOrDefault(@class.method_9);
				tLockInstrument = lstInstruments.FirstOrDefault(@class.method_10);
				if (fXOrder2 == null)
				{
					@class.fxorder_1 = lstOpenedOrders1.FirstOrDefault(@class.method_11);
				}
				else
				{
					@class.fxorder_1 = lstOpenedOrders1.FirstOrDefault(@class.method_12);
				}
			}
			if (@class.fxorder_0.APIclientId != string.Empty)
			{
				fXOrder3 = lstOpenedOrders1.FirstOrDefault(@class.method_13);
			}
			if (@class.fxorder_1 == null)
			{
				@class.fxorder_1 = lstOpenedOrders1.FirstOrDefault(@class.method_14);
			}
			list = lstOpenedOrders1;
			list2 = lstOpenedOrders2;
			list3 = lstHistoryOrders1;
			list4 = lstHistoryOrders2;
		}
		else if (flag2)
		{
			if (@class.fxorder_0.ClientOrderId != string.Empty)
			{
				fXOrder = lstOrdersSent2.FirstOrDefault(@class.method_15);
				if (fXOrder != null && @class.fxorder_0.Symbol == string.Empty)
				{
					@class.fxorder_0.Symbol = fXOrder.Symbol;
				}
				fXOrder2 = lstOpenedOrders1.FirstOrDefault(@class.method_16);
				tLockInstrument = lstInstruments.FirstOrDefault(@class.method_17);
				if (fXOrder2 == null)
				{
					@class.fxorder_1 = lstOpenedOrders2.FirstOrDefault(@class.method_18);
				}
				else
				{
					@class.fxorder_1 = lstOpenedOrders2.FirstOrDefault(@class.method_19);
				}
			}
			if (@class.fxorder_0.APIclientId != string.Empty)
			{
				fXOrder3 = lstOpenedOrders2.FirstOrDefault(@class.method_20);
			}
			if (@class.fxorder_1 == null)
			{
				@class.fxorder_1 = lstOpenedOrders2.FirstOrDefault(@class.method_21);
			}
			list = lstOpenedOrders2;
			list2 = lstOpenedOrders1;
			list3 = lstHistoryOrders2;
			list4 = lstHistoryOrders1;
		}
		if (@class.fxorder_0.Status == ordStatus.FILLED && list3 != null && list3.Exists(@class.method_22))
		{
			return false;
		}
		if (@class.fxorder_0.Status == ordStatus.MODIFIED && fXOrder3 != null)
		{
			fXOrder3.APIclientId = string.Empty;
			fXOrder3.RealStopLoss = @class.fxorder_0.StopPrice;
			fXOrder3.RealTakeProfit = @class.fxorder_0.LimitPrice;
			WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder3.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder3.Symbol + Class439.smethod_0(-435365148) + @class.fxorder_0.StopPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365179) + @class.fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365163));
			return true;
		}
		if (@class.fxorder_0.Status == ordStatus.MODIFIED && @class.fxorder_1 != null)
		{
			@class.fxorder_1.StopPrice = @class.fxorder_0.StopPrice;
			WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + @class.fxorder_1.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_1.Symbol + Class439.smethod_0(-435365192) + @class.fxorder_0.StopPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365163));
			return true;
		}
		if (@class.fxorder_0.Status == ordStatus.CLOSED_BY_SL && @class.fxorder_1 != null)
		{
			Class633 class2 = new Class633();
			class2.class623_0 = @class;
			if (class2.class623_0.fxorder_1.IsVirtual)
			{
				return true;
			}
			if (flag && !CloseWithSL1)
			{
				WriteLog(Class439.smethod_0(-435386702) + class2.class623_0.fxorder_0.ToString() + Class439.smethod_0(-435313054));
				list.Remove(class2.class623_0.fxorder_1);
				return true;
			}
			if (flag2 && !CloseWithSL2)
			{
				WriteLog(Class439.smethod_0(-435386702) + class2.class623_0.fxorder_0.ToString() + Class439.smethod_0(-435313054));
				list.Remove(class2.class623_0.fxorder_1);
				return true;
			}
			class2.string_0 = (flag ? suffix1 : suffix2);
			class2.list_0 = (flag ? MappingList1 : MappingList2);
			class2.bool_0 = (flag ? useSlash1 : useSlash2);
			tLockInstrument = lstInstruments.FirstOrDefault(class2.method_0);
			if (tLockInstrument == null)
			{
				WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + class2.class623_0.fxorder_1.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.class623_0.fxorder_1.Symbol + Class439.smethod_0(-435347934));
				return true;
			}
			if (class2.class623_0.fxorder_0.Profit != 0.0)
			{
				PnL += class2.class623_0.fxorder_0.Profit + class2.class623_0.fxorder_0.Comission;
				class2.class623_0.fxorder_1.Profit = class2.class623_0.fxorder_0.Profit;
			}
			else
			{
				class2.class623_0.fxorder_1.smethod_5(session, 1.0);
				class2.class623_0.fxorder_1.smethod_6(session, flag ? tLockInstrument.Comission1 : tLockInstrument.Comission2);
				PnL += class2.class623_0.fxorder_1.Profit;
			}
			tLockInstrument.tempId1 = string.Empty;
			tLockInstrument.tempId2 = string.Empty;
			class2.class623_0.fxorder_1.ClientOrderId = string.Empty;
			class2.class623_0.fxorder_1.Manual = false;
			FXOrder fXOrder4 = new FXOrder(class2.class623_0.fxorder_1);
			fXOrder4.FillPrice = class2.class623_0.fxorder_0.FillPrice;
			fXOrder4.Side = ((class2.class623_0.fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
			fXOrder4.IsVirtual = true;
			double hiddenStopLoss = 0.0;
			double hiddenTakeProfit = 0.0;
			double num = tLockInstrument.StopLoss;
			double takeProfit = tLockInstrument.TakeProfit;
			if (tLockInstrument.SpreadSL)
			{
				num *= Math.Max(tLockInstrument.CurrSpreadSlow1, tLockInstrument.CurrSpreadSlow2);
			}
			if (fXOrder4.Side == ordSide.BUY)
			{
				if (num != 0.0)
				{
					hiddenStopLoss = fXOrder4.FillPrice - num * Math.Pow(10.0, -tLockInstrument.Digits);
				}
				if (takeProfit != 0.0)
				{
					hiddenTakeProfit = fXOrder4.FillPrice + takeProfit * Math.Pow(10.0, -tLockInstrument.Digits);
				}
			}
			else
			{
				if (num != 0.0)
				{
					hiddenStopLoss = fXOrder4.FillPrice + num * Math.Pow(10.0, -tLockInstrument.Digits);
				}
				if (takeProfit != 0.0)
				{
					hiddenTakeProfit = fXOrder4.FillPrice - takeProfit * Math.Pow(10.0, -tLockInstrument.Digits);
				}
			}
			fXOrder4.HiddenStopLoss = hiddenStopLoss;
			fXOrder4.HiddenTakeProfit = hiddenTakeProfit;
			WriteLog(Class439.smethod_0(-435347948) + fXOrder4.ToString() + Class439.smethod_0(-435355143));
			list.Remove(class2.class623_0.fxorder_1);
			list.Add(fXOrder4);
			NewOrder = true;
			return true;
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
			if (@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435375533)) || @class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435410300)) || @class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435313076)))
			{
				WriteLog(Class439.smethod_0(-435313110));
				CloseAllPositions();
				enabled = false;
			}
			if (tLockInstrument != null)
			{
				if (flag)
				{
					tLockInstrument.ProcessingOrder1 = false;
					tLockInstrument.tempId1 = string.Empty;
				}
				else
				{
					tLockInstrument.ProcessingOrder2 = false;
					tLockInstrument.tempId2 = string.Empty;
				}
				if (flag && @class.fxorder_0.Status == ordStatus.FILLED)
				{
					int_30 = 0;
				}
				if (flag2 && @class.fxorder_0.Status == ordStatus.FILLED)
				{
					int_31 = 0;
				}
			}
			if (tLockInstrument != null && @class.fxorder_1 != null && @class.fxorder_1.Manual)
			{
				if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
				{
					if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
					{
						errorCounter++;
					}
					@class.fxorder_1.ClientOrderId = string.Empty;
					@class.fxorder_1.CloseOrderId = string.Empty;
					@class.fxorder_1.Manual = false;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
					if (@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435410300)) || @class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435364397)))
					{
						WriteLog(Class439.smethod_0(-435364433));
						enabled = false;
					}
					return true;
				}
				if (@class.fxorder_0.Status == ordStatus.FILLED)
				{
					errorCounter = 0;
					int executionTimeClose = (int)(DateTime.Now - @class.fxorder_1.TimeSent).TotalMilliseconds;
					@class.fxorder_1.ExecutionTimeClose = executionTimeClose;
					if (sendExecutionTimeAlerts && @class.fxorder_1.ExecutionTimeClose >= maxExecutionTime)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), @class.fxorder_1.ExecutionTimeClose, maxExecutionTime)));
					}
					@class.fxorder_1.ClosePrice = @class.fxorder_0.FillPrice;
					@class.fxorder_1.CloseDate = DateTime.Now;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + @class.fxorder_1.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_1.Symbol + Class439.smethod_0(-435312187) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435364624) + @class.fxorder_1.ExecutionTimeClose + Class439.smethod_0(-435364642));
					if (@class.fxorder_0.Profit != 0.0)
					{
						PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
						@class.fxorder_1.Profit = @class.fxorder_0.Profit;
					}
					else
					{
						@class.fxorder_1.smethod_5(session, 1.0);
						@class.fxorder_1.smethod_6(session, flag ? tLockInstrument.Comission1 : tLockInstrument.Comission2);
						PnL += @class.fxorder_1.Profit;
					}
					try
					{
						lock (list3)
						{
							list3.Add(@class.fxorder_1);
						}
					}
					catch
					{
					}
					try
					{
						lock (list)
						{
							list.Remove(@class.fxorder_1);
						}
					}
					catch
					{
					}
					NewOrder = true;
					return true;
				}
			}
			if (tLockInstrument != null && @class.fxorder_1 == null && fXOrder != null && fXOrder.Manual)
			{
				if (@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED)
				{
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
					return true;
				}
				if (@class.fxorder_0.Status == ordStatus.FILLED)
				{
					errorCounter = 0;
					int num2 = 0;
					int slippageOpen = 0;
					if (fXOrder != null)
					{
						slippageOpen = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -tLockInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tLockInstrument.Digits))));
						num2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
						if (sendExecutionTimeAlerts && num2 >= maxExecutionTime)
						{
							pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), num2, maxExecutionTime)));
						}
					}
					@class.fxorder_0.SlippageOpen = slippageOpen;
					@class.fxorder_0.ExecutionTimeOpen = num2;
					@class.fxorder_0.Comment = tLockInstrument.Comment;
					@class.fxorder_0.LockOrderId = Class439.smethod_0(-435364651);
					if (@class.fxorder_0.FilledQty > 0.0)
					{
						@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
					}
					list.Add(@class.fxorder_0);
					@class.fxorder_0.ClientOrderId = string.Empty;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364698) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen + Class439.smethod_0(-435364789));
					method_6(session, @class.fxorder_0, tLockInstrument);
					tLockInstrument.lotsGenerated = false;
					return true;
				}
			}
			if (tLockInstrument != null)
			{
				if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
				{
					if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
					{
						errorCounter++;
					}
					if (@class.fxorder_1 == null && fXOrder2 == null && fXOrder != null)
					{
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
					}
					if (@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435410300)) || @class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435364397)))
					{
						WriteLog(Class439.smethod_0(-435364433));
						enabled = false;
					}
					if (@class.fxorder_1 != null)
					{
						if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
						{
							@class.fxorder_1.errorCounter++;
						}
						@class.fxorder_1.ClientOrderId = string.Empty;
						@class.fxorder_1.CloseOrderId = string.Empty;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364800) + @class.fxorder_1.ExchangeOrderId + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
						if (@class.fxorder_1.Manual && @class.fxorder_1.errorCounter > 10 && (session.quoteConnectionType == SessionType.MT4 || session.quoteConnectionType == SessionType.MT5))
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364800) + @class.fxorder_1.ExchangeOrderId + Class439.smethod_0(-435364784));
							list.Remove(@class.fxorder_1);
						}
						@class.fxorder_1.Manual = false;
					}
					if (fXOrder2 != null)
					{
						if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
						{
							fXOrder2.errorCounter++;
						}
						fXOrder2.ClientOrderId = string.Empty;
						fXOrder2.CloseOrderId = string.Empty;
						fXOrder2.Manual = false;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
						if ((flag2 && MaxLockAttempts1 > 0 && fXOrder2.errorCounter >= MaxLockAttempts1) || (flag && MaxLockAttempts2 > 0 && fXOrder2.errorCounter >= MaxLockAttempts2))
						{
							WriteLog(string.Format(Class439.smethod_0(-435312193), fXOrder2.errorCounter));
							tLockInstrument.Enabled = false;
							tLockInstrument.CloseAll = true;
							CheckForCloseAll(tLockInstrument);
							fXOrder2.errorCounter = 0;
						}
					}
					return true;
				}
				if (@class.fxorder_0.Status == ordStatus.FILLED && fXOrder2 != null)
				{
					errorCounter = 0;
					int num3 = 0;
					int num4 = 0;
					if (fXOrder != null)
					{
						num4 = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -tLockInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tLockInstrument.Digits))));
						num3 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
						if (sendExecutionTimeAlerts && num3 >= maxExecutionTime)
						{
							pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), num3, maxExecutionTime)));
						}
					}
					if (@class.fxorder_1 != null)
					{
						@class.fxorder_1.SlippageClose = num4;
						@class.fxorder_1.ClosePrice = @class.fxorder_0.FillPrice;
						@class.fxorder_1.CloseDate = DateTime.Now;
						@class.fxorder_1.Profit = @class.fxorder_0.Profit;
						@class.fxorder_1.ExecutionTimeClose = num3;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + @class.fxorder_1.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_1.Symbol + Class439.smethod_0(-435363879) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + tLockInstrument.Digits) + Class439.smethod_0(-435363918) + num3 + Class439.smethod_0(-435363943) + num4 + Class439.smethod_0(-435364789));
						list.Remove(@class.fxorder_1);
						list3.Add(@class.fxorder_1);
						if (fXOrder2.IsVirtual)
						{
							fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
							fXOrder2.smethod_5((session == SlowSession1) ? SlowSession2 : SlowSession1, 1.0);
							WriteLog(Class439.smethod_0(-435364012) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435312295) + tLockInstrument.Name + Class439.smethod_0(-435312333) + fXOrder2.Profit.ToString(Class439.smethod_0(-435364124)));
							list2.Remove(fXOrder2);
							list4.Add(fXOrder2);
						}
					}
					else
					{
						tLockInstrument.lotsGenerated = false;
						@class.fxorder_0.SlippageOpen = num4;
						@class.fxorder_0.ExecutionTimeOpen = num3;
						@class.fxorder_0.Comment = tLockInstrument.Comment;
						@class.fxorder_0.LockOrderId = fXOrder2.ExchangeOrderId;
						if (@class.fxorder_0.FilledQty > 0.0)
						{
							@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
						}
						list.Add(@class.fxorder_0);
						@class.fxorder_0.ClientOrderId = string.Empty;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364109) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + num4 + Class439.smethod_0(-435364789));
						method_6(session, @class.fxorder_0, tLockInstrument);
						if (fXOrder2.IsVirtual)
						{
							fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
							fXOrder2.smethod_5((session == SlowSession1) ? SlowSession2 : SlowSession1, 1.0);
							WriteLog(Class439.smethod_0(-435364012) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435312295) + tLockInstrument.Name + Class439.smethod_0(-435312381) + fXOrder2.Profit.ToString(Class439.smethod_0(-435364124)));
							list2.Remove(fXOrder2);
						}
						else
						{
							fXOrder2.errorCounter = 0;
							fXOrder2.ClientOrderId = string.Empty;
							fXOrder2.Manual = false;
							fXOrder2.HiddenStopLoss = 0.0;
							fXOrder2.HiddenTakeProfit = 0.0;
							fXOrder2.LockOrderId = @class.fxorder_0.ExchangeOrderId;
							WriteLog(Class439.smethod_0(-435364139) + fXOrder2.ExchangeOrderId + Class439.smethod_0(-435364185) + @class.fxorder_0.ExchangeOrderId);
						}
						tLockInstrument.lotsGenerated = false;
					}
					NewOrder = true;
					return true;
				}
				if (@class.fxorder_0.Status == ordStatus.FILLED && @class.fxorder_1 != null)
				{
					if (@class.fxorder_1.IsVirtual && type == StrategyType.LockCL3)
					{
						errorCounter = 0;
						int slippageOpen2 = 0;
						if (fXOrder != null)
						{
							int executionTimeOpen = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
							@class.fxorder_0.ExecutionTimeOpen = executionTimeOpen;
							slippageOpen2 = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -tLockInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tLockInstrument.Digits))));
							if (sendExecutionTimeAlerts && @class.fxorder_0.ExecutionTimeOpen >= maxExecutionTime)
							{
								pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), @class.fxorder_0.ExecutionTimeOpen, maxExecutionTime)));
							}
						}
						@class.fxorder_0.SlippageOpen = slippageOpen2;
						@class.fxorder_0.Comment = tLockInstrument.Comment;
						if (@class.fxorder_0.FilledQty > 0.0)
						{
							@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
						}
						@class.fxorder_1.ClosePrice = @class.fxorder_0.FillPrice;
						@class.fxorder_1.smethod_5((session == SlowSession1) ? SlowSession1 : SlowSession2, 1.0);
						WriteLog(Class439.smethod_0(-435364012) + @class.fxorder_1.ExchangeOrderId.ToString() + Class439.smethod_0(-435312295) + tLockInstrument.Name + Class439.smethod_0(-435312381) + @class.fxorder_1.Profit.ToString(Class439.smethod_0(-435364124)));
						list.Remove(@class.fxorder_1);
						@class.fxorder_0.ClientOrderId = string.Empty;
						@class.fxorder_0.LockOrderId = Class439.smethod_0(-435364651);
						list.Add(@class.fxorder_0);
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364109) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen2 + Class439.smethod_0(-435364789));
						tLockInstrument.lotsGenerated = false;
						NewOrder = true;
						return true;
					}
					errorCounter = 0;
					int executionTimeClose2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
					@class.fxorder_1.ExecutionTimeClose = executionTimeClose2;
					if (sendExecutionTimeAlerts && @class.fxorder_0.ExecutionTimeClose >= maxExecutionTime)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), @class.fxorder_0.ExecutionTimeClose, maxExecutionTime)));
					}
					int slippageClose = 0;
					if (tLockInstrument != null)
					{
						slippageClose = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -tLockInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tLockInstrument.Digits))));
					}
					@class.fxorder_1.SlippageClose = slippageClose;
					@class.fxorder_1.ClosePrice = @class.fxorder_0.FillPrice;
					@class.fxorder_1.CloseDate = DateTime.Now;
					@class.fxorder_1.Profit = @class.fxorder_0.Profit;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + @class.fxorder_1.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_1.Symbol + Class439.smethod_0(-435364218) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + tLockInstrument.Digits) + Class439.smethod_0(-435363918) + @class.fxorder_1.ExecutionTimeClose + Class439.smethod_0(-435363943) + slippageClose + Class439.smethod_0(-435364789));
					list3.Add(@class.fxorder_1);
					list.Remove(@class.fxorder_1);
					if (@class.fxorder_0.Profit != 0.0)
					{
						PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
					}
					else
					{
						@class.fxorder_1.smethod_5(session, 1.0);
						@class.fxorder_1.smethod_6(session, flag ? tLockInstrument.Comission1 : tLockInstrument.Comission2);
						PnL += @class.fxorder_1.Profit;
					}
					@class.fxorder_0.Profit = 0.0;
					@class.fxorder_0.errorCounter = 0;
					@class.fxorder_0.ClientOrderId = string.Empty;
					@class.fxorder_0.Manual = false;
					@class.fxorder_0.HiddenStopLoss = 0.0;
					@class.fxorder_0.HiddenTakeProfit = 0.0;
					@class.fxorder_0.Comment = tLockInstrument.Comment;
					@class.fxorder_0.Side = ((@class.fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
					@class.fxorder_0.IsVirtual = true;
					WriteLog(Class439.smethod_0(-435364286) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364259));
					list.Add(@class.fxorder_0);
					method_5(@class.fxorder_0, tLockInstrument);
					NewOrder = true;
					return true;
				}
				if ((@class.fxorder_0.Status == ordStatus.FILLED || (@class.fxorder_0.Status == ordStatus.CANCELED && @class.fxorder_0.FilledQty > 0.0)) && @class.fxorder_1 == null)
				{
					errorCounter = 0;
					int slippageOpen3 = 0;
					if (fXOrder != null)
					{
						int executionTimeOpen2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
						@class.fxorder_0.ExecutionTimeOpen = executionTimeOpen2;
						slippageOpen3 = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -tLockInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tLockInstrument.Digits))));
						if (sendExecutionTimeAlerts && @class.fxorder_0.ExecutionTimeOpen >= maxExecutionTime)
						{
							pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), @class.fxorder_0.ExecutionTimeOpen, maxExecutionTime)));
						}
					}
					@class.fxorder_0.SlippageOpen = slippageOpen3;
					@class.fxorder_0.Comment = tLockInstrument.Comment;
					if (@class.fxorder_0.FilledQty > 0.0)
					{
						@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
					}
					@class.fxorder_0.ClientOrderId = string.Empty;
					list.Add(@class.fxorder_0);
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364228) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364109) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen3 + Class439.smethod_0(-435364789));
					method_5(@class.fxorder_0, tLockInstrument);
					method_6(session, @class.fxorder_0, tLockInstrument);
					tLockInstrument.lotsGenerated = false;
					NewOrder = true;
					return true;
				}
			}
			return false;
		}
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

	public void CheckForOpenLocks()
	{
		if (!enabled || !ReopenLock || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0 || !IsTradingPeriod(TimeToStartTrade, TimeToStopTrade) || status != 0 || BlockReopen())
		{
			return;
		}
		List<FXOrder> list = new List<FXOrder>();
		List<FXOrder> list2 = new List<FXOrder>();
		try
		{
			for (int i = 0; i < lstInstruments.Count && !lstInstruments[i].ProcessingOrder1 && !lstInstruments[i].ProcessingOrder2; i++)
			{
				if (!lstInstruments[i].Enabled || (lstInstruments[i].MaxSpreadSlow > 0.0 && lstInstruments[i].CurrSpreadSlow1 >= lstInstruments[i].MaxSpreadSlow) || (lstInstruments[i].MaxSpreadSlow > 0.0 && lstInstruments[i].CurrSpreadSlow2 >= lstInstruments[i].MaxSpreadSlow) || (lstInstruments[i].MaxSpreadFast > 0.0 && lstInstruments[i].CurrSpreadFast >= lstInstruments[i].MaxSpreadFast))
				{
					continue;
				}
				if (i >= lstInstruments.Count)
				{
					break;
				}
				list.Clear();
				list2.Clear();
				foreach (FXOrder item in lstOpenedOrders1)
				{
					if (GClass86.smethod_2(item.Comment, lstInstruments[i].Comment) && item.Symbol == GetTradingNameForInstrument(lstInstruments[i], suffix1, MappingList1, useSlash1))
					{
						list.Add(item);
					}
				}
				foreach (FXOrder item2 in lstOpenedOrders2)
				{
					if (GClass86.smethod_2(item2.Comment, lstInstruments[i].Comment) && item2.Symbol == GetTradingNameForInstrument(lstInstruments[i], suffix2, MappingList2, useSlash2))
					{
						list2.Add(item2);
					}
				}
				if (list.Count == 0 && list2.Count == 0)
				{
					if ((DateTime.Now - lstInstruments[i].dateTime_0).TotalSeconds > (double)(ReopenDelay + lstInstruments[i].randomShiftOpen) && (DateTime.Now - OrderSentTime).TotalMilliseconds > (double)(PauseBtwOpenLocks * 1000) && !((DateTime.Now - OrderSentTime).TotalMilliseconds <= (double)(PauseBtwOpenLocks * 1000)))
					{
						Class631 @class = new Class631();
						@class.lockStrategy_0 = this;
						OrderSentTime = DateTime.Now;
						WriteLog(Class439.smethod_0(-435364320) + lstInstruments[i].Name + Class439.smethod_0(-435406984) + lstInstruments[i].Comment + Class439.smethod_0(-435406992));
						@class.tlockInstrument_0 = lstInstruments[i];
						new Thread(@class.method_0).Start();
						method_10();
						lstInstruments[i].randomShiftOpen = int_32;
						break;
					}
					if (lstInstruments[i].dateTime_0 > DateTime.Now)
					{
						lstInstruments[i].dateTime_0 = DateTime.Now;
					}
				}
				else
				{
					lstInstruments[i].dateTime_0 = DateTime.MaxValue;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void OpenInitialLock(TLockInstrument instr, bool background = false)
	{
		if (instr.ProcessingOrder1 || instr.ProcessingOrder2 || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		string tradingNameForInstrument = GetTradingNameForInstrument(instr, suffix1, MappingList1, useSlash1);
		string tradingNameForInstrument2 = GetTradingNameForInstrument(instr, suffix2, MappingList2, useSlash2);
		foreach (FXOrder item in lstOpenedOrders1)
		{
			if (GClass86.smethod_2(item.Comment, instr.Comment) && item.Symbol == tradingNameForInstrument)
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
			if (GClass86.smethod_2(item2.Comment, instr.Comment) && item2.Symbol == tradingNameForInstrument2)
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
		GClass47 symbolByName = (SlowSession1.QuotesSession as GInterface0).GetSymbolByName(tradingNameForInstrument);
		GClass47 symbolByName2 = (SlowSession2.QuotesSession as GInterface0).GetSymbolByName(tradingNameForInstrument2);
		if (symbolByName != null && symbolByName2 != null)
		{
			if (!(symbolByName.double_4 < 1E-10) && !(symbolByName.double_5 < 1E-10) && !(symbolByName2.double_4 < 1E-10) && symbolByName2.double_5 >= 1E-10)
			{
				if (!enabled)
				{
					return;
				}
				WriteLog(Class439.smethod_0(-435371715) + instr.Name + Class439.smethod_0(-435371746));
				FXOrder fXOrder = new FXOrder();
				fXOrder.Symbol = tradingNameForInstrument;
				fXOrder.Volume = instr.Lots1;
				fXOrder.Side = ((instr.initialSide == InitialDirection.SellOn1.ToString()) ? ordSide.SELL : ordSide.BUY);
				fXOrder.RequestedPrice = ((fXOrder.Side == ordSide.BUY) ? symbolByName.double_5 : symbolByName.double_4);
				fXOrder.Type = ordType.MARKET;
				fXOrder.Slippage = 0.0;
				fXOrder.CreationDate = DateTime.Now;
				instr.ProcessingOrder1 = true;
				OrderSentTime = DateTime.Now;
				OrderSentTime = DateTime.Now;
				fXOrder.Manual = true;
				fXOrder.TimeSent = DateTime.Now;
				double realStopLoss = 0.0;
				double realTakeProfit = 0.0;
				double num = (double)HardSLFactor * instr.StopLoss;
				double num2 = (double)HardSLFactor * instr.TakeProfit;
				if (fXOrder.Side == ordSide.BUY)
				{
					if (num != 0.0)
					{
						realStopLoss = fXOrder.RequestedPrice - num * Math.Pow(10.0, -instr.Digits);
					}
					if (num2 != 0.0)
					{
						realTakeProfit = fXOrder.RequestedPrice + num2 * Math.Pow(10.0, -instr.Digits);
					}
				}
				else
				{
					if (num != 0.0)
					{
						realStopLoss = fXOrder.RequestedPrice + num * Math.Pow(10.0, -instr.Digits);
					}
					if (num2 != 0.0)
					{
						realTakeProfit = fXOrder.RequestedPrice - num2 * Math.Pow(10.0, -instr.Digits);
					}
				}
				fXOrder.RealTakeProfit = realTakeProfit;
				fXOrder.RealStopLoss = realStopLoss;
				if (RealComments1)
				{
					fXOrder.Comment = instr.Comment;
				}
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
				int num3 = 0;
				if (randomPauseCorrection && randomPauseCorrectionTo > 0)
				{
					num3 = new Random(Guid.NewGuid().GetHashCode()).Next(randomPauseCorrectionFrom, randomPauseCorrectionTo);
				}
				if (PauseBtwArbOrders > 0)
				{
					Thread.Sleep((PauseBtwArbOrders + num3) * 1000);
				}
				if (!enabled || status == StrategyStatus.Stopped)
				{
					return;
				}
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.Symbol = tradingNameForInstrument2;
				fXOrder2.Volume = instr.Lots2;
				fXOrder2.Side = ((!(instr.initialSide == InitialDirection.SellOn1.ToString())) ? ordSide.SELL : ordSide.BUY);
				fXOrder2.RequestedPrice = ((fXOrder2.Side == ordSide.BUY) ? symbolByName2.double_5 : symbolByName2.double_4);
				fXOrder2.Type = ordType.MARKET;
				fXOrder2.Slippage = 0.0;
				fXOrder2.CreationDate = DateTime.Now;
				instr.ProcessingOrder2 = true;
				OrderSentTime = DateTime.Now;
				fXOrder2.Manual = true;
				fXOrder2.TimeSent = DateTime.Now;
				realStopLoss = 0.0;
				realTakeProfit = 0.0;
				num = (double)HardSLFactor * instr.StopLoss;
				num2 = (double)HardSLFactor * instr.TakeProfit;
				if (fXOrder2.Side == ordSide.BUY)
				{
					if (num != 0.0)
					{
						realStopLoss = fXOrder2.RequestedPrice - num * Math.Pow(10.0, -instr.Digits);
					}
					if (num2 != 0.0)
					{
						realTakeProfit = fXOrder2.RequestedPrice + num2 * Math.Pow(10.0, -instr.Digits);
					}
				}
				else
				{
					if (num != 0.0)
					{
						realStopLoss = fXOrder2.RequestedPrice + num * Math.Pow(10.0, -instr.Digits);
					}
					if (num2 != 0.0)
					{
						realTakeProfit = fXOrder2.RequestedPrice - num2 * Math.Pow(10.0, -instr.Digits);
					}
				}
				fXOrder2.RealTakeProfit = realTakeProfit;
				fXOrder2.RealStopLoss = realStopLoss;
				if (RealComments2)
				{
					fXOrder2.Comment = instr.Comment;
				}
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

	public void CheckForHangedOrders()
	{
		if (!enabled || !AllConnected())
		{
			return;
		}
		if (int_30 > 0 || int_31 > 0)
		{
			WriteLog(Class439.smethod_0(-435371794));
			enabled = false;
			int_30 = 0;
			int_31 = 0;
		}
		using (List<FXOrder>.Enumerator enumerator1 = lstOpenedOrders1.GetEnumerator())
		{
			while (enumerator1.MoveNext())
			{
				Class626 @class = new Class626();
				@class.fxorder_0 = enumerator1.Current;
				if ((@class.fxorder_0.ClientOrderId != string.Empty || @class.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - @class.fxorder_0.TimeSent).TotalSeconds > 120.0)
				{
					int_30++;
					WriteLog(Class439.smethod_0(-435371861) + @class.fxorder_0.ExchangeOrderId.ToString());
					if ((Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).gclass32_0.bool_2)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435371897), Class439.smethod_0(-435364538) + label + Class439.smethod_0(-435371883) + @class.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371967)));
					}
					@class.fxorder_0.ClientOrderId = string.Empty;
					@class.fxorder_0.CloseOrderId = string.Empty;
					@class.fxorder_0.errorCounter++;
					errorCounter++;
					TLockInstrument tLockInstrument = lstInstruments.FirstOrDefault(@class.method_0);
					if (tLockInstrument != null)
					{
						tLockInstrument.ProcessingOrder1 = false;
						tLockInstrument.tempId1 = string.Empty;
					}
				}
			}
		}
		using List<FXOrder>.Enumerator enumerator = lstOpenedOrders2.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Class621 class2 = new Class621();
			class2.fxorder_0 = enumerator.Current;
			if ((class2.fxorder_0.ClientOrderId != string.Empty || class2.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - class2.fxorder_0.TimeSent).TotalSeconds > 120.0)
			{
				int_31++;
				WriteLog(Class439.smethod_0(-435371861) + class2.fxorder_0.ExchangeOrderId.ToString());
				if ((Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).gclass32_0.bool_2)
				{
					pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435371897), Class439.smethod_0(-435364538) + label + Class439.smethod_0(-435371883) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371967)));
				}
				class2.fxorder_0.ClientOrderId = string.Empty;
				class2.fxorder_0.CloseOrderId = string.Empty;
				class2.fxorder_0.errorCounter++;
				errorCounter++;
				TLockInstrument tLockInstrument2 = lstInstruments.FirstOrDefault(class2.method_0);
				if (tLockInstrument2 != null)
				{
					tLockInstrument2.ProcessingOrder2 = false;
					tLockInstrument2.tempId2 = string.Empty;
				}
			}
		}
	}

	public void CheckForCloseAllTime()
	{
		if (!enabled || ((!CloseOnMonday || DateTime.Now.DayOfWeek != DayOfWeek.Monday) && (!CloseOnTuesday || DateTime.Now.DayOfWeek != DayOfWeek.Tuesday) && (!CloseOnWednesday || DateTime.Now.DayOfWeek != DayOfWeek.Wednesday) && (!CloseOnThursday || DateTime.Now.DayOfWeek != DayOfWeek.Thursday) && (!CloseOnFriday || DateTime.Now.DayOfWeek != DayOfWeek.Friday) && (!CloseOnSaturday || DateTime.Now.DayOfWeek != DayOfWeek.Saturday)))
		{
			return;
		}
		TimeSpan timeSpan = CloseTime + TimeSpan.FromSeconds(int_33);
		int hours = timeSpan.Hours;
		int minutes = timeSpan.Minutes;
		int seconds = timeSpan.Seconds;
		int hour = DateTime.Now.Hour;
		int minute = DateTime.Now.Minute;
		int second = DateTime.Now.Second;
		int count = lstOpenedOrders1.Count;
		int count2 = lstOpenedOrders2.Count;
		if (count == 0 && count2 == 0 && CloseAll)
		{
			CloseAll = false;
		}
		else if ((count != 0 || count2 != 0) && !CloseAll && hours == hour && minutes == minute && second >= seconds)
		{
			if (!CloseAll)
			{
				WriteLog(Class439.smethod_0(-435371991));
			}
			CloseAllPositions();
			method_11();
		}
	}

	public bool BlockReopen()
	{
		if ((!CloseOnMonday || DateTime.Now.DayOfWeek != DayOfWeek.Monday) && (!CloseOnTuesday || DateTime.Now.DayOfWeek != DayOfWeek.Tuesday) && (!CloseOnWednesday || DateTime.Now.DayOfWeek != DayOfWeek.Wednesday) && (!CloseOnThursday || DateTime.Now.DayOfWeek != DayOfWeek.Thursday) && (!CloseOnFriday || DateTime.Now.DayOfWeek != DayOfWeek.Friday) && (!CloseOnSaturday || DateTime.Now.DayOfWeek != DayOfWeek.Saturday))
		{
			return false;
		}
		int hours = CloseTime.Hours;
		int minutes = CloseTime.Minutes;
		int hour = DateTime.Now.Hour;
		int minute = DateTime.Now.Minute;
		TimeSpan timeSpan = new TimeSpan(0, hours, minutes, 0, 0);
		TimeSpan timeSpan2 = new TimeSpan(0, hour, minute, 0, 0);
		if (timeSpan2 > timeSpan && (timeSpan2 - timeSpan).TotalMinutes < 180.0)
		{
			return true;
		}
		return false;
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

	public void DisableAllInstruments()
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			lstInstruments[i].Enabled = false;
		}
	}

	public bool MaxSpreadViolated()
	{
		foreach (TLockInstrument lstInstrument in lstInstruments)
		{
			if (lstInstrument.MaxSpreadSlow > 0.0 && (lstInstrument.CurrSpreadSlow1 >= lstInstrument.MaxSpreadSlow || !(lstInstrument.CurrSpreadSlow2 < lstInstrument.MaxSpreadSlow)))
			{
				return true;
			}
		}
		return false;
	}

	public void CheckEquity()
	{
		try
		{
			if (enabled && AllConnected() && !((SlowSession1.TradeSession as GInterface0).GetEquity() < 1.0) && (SlowSession2.TradeSession as GInterface0).GetEquity() >= 1.0 && (!CheckSpreads || !MaxSpreadViolated()) && IsTradingPeriod(TimeToStartTrade, TimeToStopTrade) && EnableEquityControl)
			{
				double num = (SlowSession1.TradeSession as GInterface0).GetEquity() + (SlowSession2.TradeSession as GInterface0).GetEquity();
				double num2 = (1.0 - num / TotalInitialEquity) * 100.0;
				if (!CloseAll && MaxEquityLossPercent > 0 && num2 > (double)MaxEquityLossPercent)
				{
					WriteLog(Class439.smethod_0(-435371045) + num.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371075) + ((double)(100 - MaxEquityLossPercent) * TotalInitialEquity / 100.0).ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371143) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371185) + (SlowSession2.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)));
					TotalInitialEquity = 0.0;
					DisableAllInstruments();
					CloseAllPositions();
				}
				else if (!CloseAll && MaxEquityLossValue > 0 && TotalInitialEquity - num > (double)MaxEquityLossValue)
				{
					WriteLog(Class439.smethod_0(-435371045) + num.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371075) + (TotalInitialEquity - (double)MaxEquityLossValue).ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371143) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371185) + (SlowSession2.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)));
					TotalInitialEquity = 0.0;
					DisableAllInstruments();
					CloseAllPositions();
				}
				else if (!CloseAll && EquityLowBarrrier > 0 && num < (double)EquityLowBarrrier)
				{
					WriteLog(Class439.smethod_0(-435371171) + num.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371212) + EquityLowBarrrier.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371143) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371185) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)));
					EquityLowBarrrier = 0;
					DisableAllInstruments();
					CloseAllPositions();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_0(CancellationToken cancellationToken_0)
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
		if (session == SlowSession1 || session == SlowSession2 || session == FastSession)
		{
			GClass77 item = new GClass77(session, Symbol);
			concurrentQueue_0.Enqueue(item);
		}
	}

	public void ProcessTickInternal(FXSession session, GClass47 Symbol)
	{
		if (session == SlowSession1 || session == SlowSession2)
		{
			method_1(session, Symbol);
		}
		if (session == FastSession)
		{
			OnFastNewQuote(Symbol);
		}
	}

	private void method_1(FXSession fxsession_0, GClass47 gclass47_0)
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
					try
					{
						if (FastSession.QuotesSession != null && (FastSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast1).TotalMinutes > (double)OffsetCalcPeriod1)
						{
							lstInstruments[i].TicksSlow1.Add(new Tick(DateTime.Now, gclass47_0.double_4, gclass47_0.double_5));
						}
					}
					catch (Exception ex)
					{
						WriteLog(Class439.smethod_0(-435312366) + lstInstruments[i].Name + Class439.smethod_0(-435406984) + lstInstruments[i].Comment + Class439.smethod_0(-435312387) + ex.Message);
					}
				}
				if (fxsession_0 == SlowSession1 && gclass47_0.Name.Equals(GetTradingNameForInstrument(lstInstruments[i], suffix1, MappingList1, useSlash1)))
				{
					method_4(1, lstInstruments[i], gclass47_0.Name, gclass47_0.double_5, gclass47_0.double_4);
				}
				if (fxsession_0 == SlowSession2 && gclass47_0.Name.Equals(GetNameForInstrument(lstInstruments[i].Name, suffix2, MappingList2, useSlash2)))
				{
					lstInstruments[i].lastTickReceiveTime2 = DateTime.Now;
					double currBid2 = lstInstruments[i].CurrBid2;
					double currAsk2 = lstInstruments[i].CurrAsk2;
					double num2 = Math.Pow(10.0, -lstInstruments[i].Digits);
					if (Math.Abs(currBid2 - gclass47_0.double_4) < num2 / 10.0 && Math.Abs(currAsk2 - gclass47_0.double_5) < num2 / 10.0)
					{
						continue;
					}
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
				if (fxsession_0 == SlowSession2 && gclass47_0.Name.Equals(GetTradingNameForInstrument(lstInstruments[i], suffix2, MappingList2, useSlash2)))
				{
					method_4(2, lstInstruments[i], gclass47_0.Name, gclass47_0.double_5, gclass47_0.double_4);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void OnFastNewQuote(GClass47 Symbol)
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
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
			if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast1).TotalMinutes > (double)OffsetCalcPeriod1)
			{
				if (lstInstruments[i].TicksFast1.Count == 0)
				{
					lstInstruments[i].OffsetCalcTimeStart1 = DateTime.Now;
				}
				lstInstruments[i].TicksFast1.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
				try
				{
					if ((DateTime.Now - lstInstruments[i].OffsetCalcTimeStart1).TotalSeconds > (double)OffsetCalcInterval1)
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
				}
				catch (Exception ex)
				{
					WriteLog(Class439.smethod_0(-435312437) + lstInstruments[i].Name + Class439.smethod_0(-435406984) + lstInstruments[i].Comment + Class439.smethod_0(-435312387) + ex.Message);
				}
			}
			if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast2).TotalMinutes > (double)OffsetCalcPeriod2)
			{
				if (lstInstruments[i].TicksFast2.Count == 0)
				{
					lstInstruments[i].OffsetCalcTimeStart2 = DateTime.Now;
				}
				lstInstruments[i].TicksFast2.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
				try
				{
					if ((DateTime.Now - lstInstruments[i].OffsetCalcTimeStart2).TotalSeconds > (double)OffsetCalcInterval2)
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
				}
				catch (Exception ex2)
				{
					WriteLog(Class439.smethod_0(-435312473) + lstInstruments[i].Name + Class439.smethod_0(-435406984) + lstInstruments[i].Comment + Class439.smethod_0(-435312387) + ex2.Message);
				}
			}
			if (Math.Abs(lstInstruments[i].CurrAsk1) > 1E-05 && Math.Abs(lstInstruments[i].CurrBid1) > 1E-05)
			{
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.Standard.ToString())
				{
					lstInstruments[i].CurrBuyDiff1 = (Symbol.double_5 - lstInstruments[i].CurrAsk1) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff1 = (lstInstruments[i].CurrBid1 - Symbol.double_4) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.Reversed.ToString())
				{
					lstInstruments[i].CurrBuyDiff1 = (Symbol.double_4 - lstInstruments[i].CurrBid1) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff1 = (lstInstruments[i].CurrAsk1 - Symbol.double_5) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.SpreadCorrected.ToString())
				{
					lstInstruments[i].CurrBuyDiff1 = (Symbol.double_4 - lstInstruments[i].CurrAsk1) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff1 = (lstInstruments[i].CurrBid1 - Symbol.double_5) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				if (lstInstruments[i].IncludeSpreadInDiffCalc)
				{
					lstInstruments[i].CurrBuyDiff1 -= (lstInstruments[i].CurrAsk1 - lstInstruments[i].CurrBid1) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff1 -= (lstInstruments[i].CurrAsk1 - lstInstruments[i].CurrBid1) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				lstInstruments[i].CurrBuyDiff1 -= lstInstruments[i].SlowAskOffset1;
				lstInstruments[i].CurrSellDiff1 += lstInstruments[i].SlowBidOffset1;
			}
			if (Math.Abs(lstInstruments[i].CurrAsk2) > 1E-05 && Math.Abs(lstInstruments[i].CurrBid2) > 1E-05)
			{
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.Standard.ToString())
				{
					lstInstruments[i].CurrBuyDiff2 = (Symbol.double_5 - lstInstruments[i].CurrAsk2) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff2 = (lstInstruments[i].CurrBid2 - Symbol.double_4) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.Reversed.ToString())
				{
					lstInstruments[i].CurrBuyDiff2 = (Symbol.double_4 - lstInstruments[i].CurrBid2) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff2 = (lstInstruments[i].CurrAsk2 - Symbol.double_5) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.SpreadCorrected.ToString())
				{
					lstInstruments[i].CurrBuyDiff2 = (Symbol.double_4 - lstInstruments[i].CurrAsk2) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff2 = (lstInstruments[i].CurrBid2 - Symbol.double_5) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				if (lstInstruments[i].IncludeSpreadInDiffCalc)
				{
					lstInstruments[i].CurrBuyDiff2 -= (lstInstruments[i].CurrAsk2 - lstInstruments[i].CurrBid2) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff2 -= (lstInstruments[i].CurrAsk2 - lstInstruments[i].CurrBid2) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				lstInstruments[i].CurrBuyDiff2 -= lstInstruments[i].SlowAskOffset2;
				lstInstruments[i].CurrSellDiff2 += lstInstruments[i].SlowBidOffset2;
			}
			if (lstInstruments[i].CurrBuyDiff1 > lstInstruments[i].MaxDiff1)
			{
				lstInstruments[i].MaxDiff1 = lstInstruments[i].CurrBuyDiff1;
			}
			if (lstInstruments[i].CurrSellDiff1 > lstInstruments[i].MaxDiff1)
			{
				lstInstruments[i].MaxDiff1 = lstInstruments[i].CurrSellDiff1;
			}
			if (lstInstruments[i].CurrBuyDiff2 > lstInstruments[i].MaxDiff2)
			{
				lstInstruments[i].MaxDiff2 = lstInstruments[i].CurrBuyDiff2;
			}
			if (lstInstruments[i].CurrSellDiff2 > lstInstruments[i].MaxDiff2)
			{
				lstInstruments[i].MaxDiff2 = lstInstruments[i].CurrSellDiff2;
			}
			if (enabled)
			{
				method_7(lstInstruments[i], Symbol.double_4, Symbol.double_5, 0);
				method_7(lstInstruments[i], Symbol.double_4, Symbol.double_5, 1);
			}
		}
	}

	public int ordersCount()
	{
		return lstOpenedOrders1.Count + lstOpenedOrders2.Count;
	}

	private void method_2(FXSession fxsession_0, FXOrder fxorder_0, int int_34, TLockInstrument tlockInstrument_0, List<FXOrder> list_1, FXOrder fxorder_1, int int_35)
	{
		Class635 @class = new Class635();
		@class.fxorder_0 = fxorder_1;
		@class.int_0 = int_35;
		@class.fxsession_0 = fxsession_0;
		@class.fxorder_1 = fxorder_0;
		@class.int_1 = int_34;
		@class.tlockInstrument_0 = tlockInstrument_0;
		@class.lockStrategy_0 = this;
		@class.list_0 = list_1;
		new Thread(@class.method_0).Start();
	}

	private void method_3(FXSession fxsession_0, FXOrder fxorder_0, int int_34, TLockInstrument tlockInstrument_0, List<FXOrder> list_1, FXOrder fxorder_1, FXOrder fxorder_2, int int_35)
	{
		Class629 @class = new Class629();
		@class.fxorder_0 = fxorder_1;
		@class.fxorder_1 = fxorder_2;
		@class.int_0 = int_35;
		@class.fxsession_0 = fxsession_0;
		@class.fxorder_2 = fxorder_0;
		@class.int_1 = int_34;
		@class.tlockInstrument_0 = tlockInstrument_0;
		@class.lockStrategy_0 = this;
		@class.list_0 = list_1;
		new Thread(@class.method_0).Start();
	}

	private void method_4(int int_34, TLockInstrument tlockInstrument_0, string string_12, double double_5, double double_6)
	{
		Class624 @class = new Class624();
		@class.tlockInstrument_0 = tlockInstrument_0;
		if (!enabled || @class.tlockInstrument_0.CloseAll || !@class.tlockInstrument_0.Enabled || !AllConnected())
		{
			return;
		}
		List<FXOrder> list = null;
		List<FXOrder> list2 = null;
		List<FXOrder> list3 = null;
		List<FXOrder> list4 = null;
		FXSession fXSession = null;
		FXSession fXSession2 = null;
		string empty = string.Empty;
		string empty2 = string.Empty;
		List<string> list5 = null;
		List<string> list6 = null;
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		if (int_34 == 1)
		{
			list = lstOpenedOrders1;
			list2 = lstOpenedOrders2;
			fXSession = SlowSession1;
			fXSession2 = SlowSession2;
			empty = suffix1;
			empty2 = suffix2;
			list5 = MappingList1;
			list6 = MappingList2;
			_ = @class.tlockInstrument_0.Lots2;
			list3 = lstOrdersSent1;
			list4 = lstOrdersSent2;
			flag = useSlash1;
			flag2 = useSlash2;
			num = TPDelay1;
		}
		else
		{
			list = lstOpenedOrders2;
			list2 = lstOpenedOrders1;
			fXSession = SlowSession2;
			fXSession2 = SlowSession1;
			empty = suffix2;
			empty2 = suffix1;
			list5 = MappingList2;
			list6 = MappingList1;
			_ = @class.tlockInstrument_0.Lots1;
			list3 = lstOrdersSent2;
			list4 = lstOrdersSent1;
			flag = useSlash2;
			flag2 = useSlash1;
			num = TPDelay2;
		}
		try
		{
			double num2 = Math.Pow(10.0, -@class.tlockInstrument_0.Digits - 1);
			double num3 = (double_5 - double_6) / Math.Pow(10.0, -@class.tlockInstrument_0.Digits);
			for (int i = 0; i < list.Count; i++)
			{
				Class634 class2 = new Class634();
				class2.class624_0 = @class;
				class2.fxorder_0 = list[i];
				lock (class2.fxorder_0.lockObj)
				{
					if (class2.fxorder_0.Symbol != string_12 || class2.fxorder_0.ClientOrderId != string.Empty || class2.fxorder_0.LockOrderId != string.Empty || !GClass86.smethod_2(class2.fxorder_0.Comment, class2.class624_0.tlockInstrument_0.Comment))
					{
						continue;
					}
					double num4;
					double num5;
					if (class2.fxorder_0.Side == ordSide.BUY)
					{
						num4 = double_6;
						num5 = (double_6 - class2.fxorder_0.FillPrice) / Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
					}
					else
					{
						num4 = double_5;
						num5 = (class2.fxorder_0.FillPrice - double_5) / Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
					}
					if (Math.Abs(num4) < 1E-05)
					{
						continue;
					}
					try
					{
						class2.fxorder_0.smethod_5(fXSession, 1.0);
					}
					catch
					{
					}
					bool flag3 = class2.fxorder_0.HiddenStopLoss > 1E-05 && ((class2.fxorder_0.Side == ordSide.BUY && !(class2.fxorder_0.HiddenStopLoss < num4)) || (class2.fxorder_0.Side == ordSide.SELL && class2.fxorder_0.HiddenStopLoss <= num4));
					bool flag4 = class2.fxorder_0.HiddenTakeProfit > 1E-05 && ((class2.fxorder_0.Side == ordSide.BUY && !(num4 < class2.fxorder_0.HiddenTakeProfit)) || (class2.fxorder_0.Side == ordSide.SELL && num4 <= class2.fxorder_0.HiddenTakeProfit));
					bool flag5 = class2.class624_0.tlockInstrument_0.OrderLifeTime > 0 && (DateTime.Now - class2.fxorder_0.CreationDate).TotalSeconds >= (double)class2.class624_0.tlockInstrument_0.OrderLifeTime;
					if (!(flag3 || flag4 || flag5))
					{
						goto IL_13d8;
					}
					if (fXSession.AllowedTradeInterval > 0 && (DateTime.Now - (fXSession.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)fXSession.AllowedTradeInterval)
					{
						break;
					}
					string text = Class439.smethod_0(-435371318);
					string text2 = string.Empty;
					double num6 = 0.0;
					if (int_34 == 1)
					{
						num6 = ((class2.fxorder_0.Side == ordSide.BUY) ? class2.class624_0.tlockInstrument_0.SlowBidOffset2 : class2.class624_0.tlockInstrument_0.SlowAskOffset2);
					}
					if (int_34 == 2)
					{
						num6 = ((class2.fxorder_0.Side == ordSide.BUY) ? class2.class624_0.tlockInstrument_0.SlowBidOffset1 : class2.class624_0.tlockInstrument_0.SlowAskOffset1);
					}
					if (flag5)
					{
						text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371305);
					}
					if (flag3)
					{
						text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371341) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435371362) + num4.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435371397) + num3.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435312496) + ((num6 != 0.0) ? num6.ToString(Class439.smethod_0(-435409158)) : string.Empty);
					}
					if (flag4)
					{
						text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371455) + class2.fxorder_0.HiddenTakeProfit.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435371362) + num4.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435371397) + num3.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435312496) + ((num6 != 0.0) ? num6.ToString(Class439.smethod_0(-435409158)) : string.Empty);
					}
					int num7 = 0;
					for (int j = 0; j < list.Count; j++)
					{
						if (list[j].Symbol == string_12 && GClass86.smethod_2(list[j].Comment, class2.class624_0.tlockInstrument_0.Comment))
						{
							num7++;
						}
					}
					if (type != StrategyType.Lock && type != StrategyType.LockCL2 && (type != StrategyType.LockCL || class2.fxorder_0.IsVirtual) && (type != StrategyType.LockCL3 || class2.fxorder_0.IsVirtual))
					{
						if (type == StrategyType.LockCL && class2.fxorder_0.IsVirtual)
						{
							class2.string_0 = GetTradingNameForInstrument(class2.class624_0.tlockInstrument_0, empty2, list6, flag2);
							GClass47 symbolByName = (fXSession2.QuotesSession as GInterface0).GetSymbolByName(class2.string_0);
							if (symbolByName == null)
							{
								continue;
							}
							FXOrder fXOrder = list2.FirstOrDefault(class2.method_0);
							if (fXOrder != null)
							{
								class2.fxorder_0.ClientOrderId = Class439.smethod_0(-435364651);
								fXOrder.CloseOrderId = Class439.smethod_0(-435364651);
								FXOrder fXOrder2 = new FXOrder(fXOrder);
								fXOrder2.Comment = string.Empty;
								fXOrder2.TimeSent = DateTime.Now;
								fXOrder2.Side = ((fXOrder.Side != ordSide.SELL) ? ordSide.SELL : ordSide.BUY);
								fXOrder2.Status = ordStatus.PENDING;
								fXOrder2.LimitPrice = 0.0;
								fXOrder2.StopPrice = 0.0;
								fXOrder2.TimeInForce = ordTimeInForce.GTC;
								fXOrder2.RequestedPrice = ((fXOrder.Side == ordSide.SELL) ? symbolByName.double_5 : symbolByName.double_4);
								fXOrder2.Type = ordType.MARKET;
								fXOrder2.Slippage = 100.0;
								fXOrder2.CreationDate = DateTime.Now;
								fXOrder.TimeSent = DateTime.Now;
								class2.fxorder_0.TimeSent = DateTime.Now;
								if (int_34 == 1)
								{
									class2.class624_0.tlockInstrument_0.ProcessingOrder2 = true;
								}
								else
								{
									class2.class624_0.tlockInstrument_0.ProcessingOrder1 = true;
								}
								OrderSentTime = DateTime.Now;
								if (num > 0 && flag4)
								{
									WriteLog(text2);
									method_3(fXSession2, fXOrder2, int_34, class2.class624_0.tlockInstrument_0, list4, class2.fxorder_0, fXOrder, num);
									continue;
								}
								if (!(fXSession2.TradeSession as GInterface0).CloseOrder(fXOrder2))
								{
									class2.fxorder_0.ClientOrderId = string.Empty;
									fXOrder.CloseOrderId = string.Empty;
									if (int_34 == 1)
									{
										class2.class624_0.tlockInstrument_0.ProcessingOrder2 = false;
									}
									else
									{
										class2.class624_0.tlockInstrument_0.ProcessingOrder1 = false;
									}
									WriteLog(Class439.smethod_0(-435367331));
									continue;
								}
								class2.fxorder_0.ClientOrderId = fXOrder2.ClientOrderId;
								fXOrder.CloseOrderId = fXOrder2.ClientOrderId;
								if (int_34 == 1)
								{
									class2.class624_0.tlockInstrument_0.tempId2 = fXOrder2.ClientOrderId;
								}
								else
								{
									class2.class624_0.tlockInstrument_0.tempId1 = fXOrder2.ClientOrderId;
								}
								list4.Add(fXOrder2);
								WriteLog(text2);
								continue;
							}
							WriteLog(Class439.smethod_0(-435371486) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371509));
							list.Remove(class2.fxorder_0);
							goto IL_13d8;
						}
						if (type != StrategyType.LockCL3 || !class2.fxorder_0.IsVirtual)
						{
							goto IL_13d8;
						}
						FXOrder fXOrder3 = new FXOrder();
						fXOrder3.TimeSent = DateTime.Now;
						fXOrder3.Symbol = GetTradingNameForInstrument(class2.class624_0.tlockInstrument_0, empty, list5, flag);
						GClass47 symbolByName2 = (fXSession.QuotesSession as GInterface0).GetSymbolByName(fXOrder3.Symbol);
						if (symbolByName2 == null)
						{
							continue;
						}
						if (class2.fxorder_0.Side == ordSide.BUY)
						{
							fXOrder3.Side = ordSide.SELL;
							fXOrder3.RequestedPrice = Math.Round(symbolByName2.double_4, class2.class624_0.tlockInstrument_0.Digits);
						}
						else
						{
							fXOrder3.Side = ordSide.BUY;
							fXOrder3.RequestedPrice = Math.Round(symbolByName2.double_5, class2.class624_0.tlockInstrument_0.Digits);
						}
						fXOrder3.Volume = class2.fxorder_0.Volume;
						fXOrder3.Type = ordType.MARKET;
						fXOrder3.Slippage = 1000.0;
						fXOrder3.TimeSent = DateTime.Now;
						class2.fxorder_0.TimeSent = DateTime.Now;
						if (int_34 == 1)
						{
							class2.class624_0.tlockInstrument_0.ProcessingOrder1 = true;
							class2.class624_0.tlockInstrument_0.tempId1 = string.Empty;
						}
						else
						{
							class2.class624_0.tlockInstrument_0.ProcessingOrder2 = true;
							class2.class624_0.tlockInstrument_0.tempId2 = string.Empty;
						}
						if (num > 0 && flag4)
						{
							WriteLog(text2);
							method_2(fXSession2, fXOrder3, int_34, class2.class624_0.tlockInstrument_0, list4, class2.fxorder_0, num);
							continue;
						}
						double realStopLoss = 0.0;
						double realTakeProfit = 0.0;
						double num8 = (double)HardSLFactor * class2.class624_0.tlockInstrument_0.StopLoss;
						double num9 = (double)HardSLFactor * class2.class624_0.tlockInstrument_0.TakeProfit;
						if (fXOrder3.Side == ordSide.BUY)
						{
							if (num8 != 0.0)
							{
								realStopLoss = fXOrder3.RequestedPrice - num8 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
							}
							if (num9 != 0.0)
							{
								realTakeProfit = fXOrder3.RequestedPrice + num9 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
							}
						}
						else
						{
							if (num8 != 0.0)
							{
								realStopLoss = fXOrder3.RequestedPrice + num8 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
							}
							if (num9 != 0.0)
							{
								realTakeProfit = fXOrder3.RequestedPrice - num9 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
							}
						}
						fXOrder3.RealTakeProfit = realTakeProfit;
						fXOrder3.RealStopLoss = realStopLoss;
						if (int_34 == 1 && RealComments1)
						{
							fXOrder3.Comment = class2.class624_0.tlockInstrument_0.Comment;
						}
						if (int_34 == 2 && RealComments2)
						{
							fXOrder3.Comment = class2.class624_0.tlockInstrument_0.Comment;
						}
						if (!(fXSession.TradeSession as GInterface0).SendOrder(fXOrder3))
						{
							if (int_34 == 1)
							{
								class2.class624_0.tlockInstrument_0.ProcessingOrder1 = false;
								class2.class624_0.tlockInstrument_0.tempId1 = string.Empty;
							}
							else
							{
								class2.class624_0.tlockInstrument_0.ProcessingOrder2 = false;
								class2.class624_0.tlockInstrument_0.tempId2 = string.Empty;
							}
							WriteLog(Class439.smethod_0(-435367331));
						}
						else
						{
							list3.Add(fXOrder3);
							if (int_34 == 1)
							{
								class2.class624_0.tlockInstrument_0.tempId1 = fXOrder3.ClientOrderId;
							}
							else
							{
								class2.class624_0.tlockInstrument_0.tempId2 = fXOrder3.ClientOrderId;
							}
							class2.fxorder_0.ClientOrderId = fXOrder3.ClientOrderId;
							WriteLog(text2);
						}
						continue;
					}
					FXOrder fXOrder4 = new FXOrder();
					fXOrder4.TimeSent = DateTime.Now;
					fXOrder4.Symbol = GetTradingNameForInstrument(class2.class624_0.tlockInstrument_0, empty2, list6, flag2);
					GClass47 symbolByName3 = (fXSession2.QuotesSession as GInterface0).GetSymbolByName(fXOrder4.Symbol);
					if (symbolByName3 == null)
					{
						continue;
					}
					if (class2.fxorder_0.Side == ordSide.BUY)
					{
						fXOrder4.Side = ordSide.SELL;
						fXOrder4.RequestedPrice = Math.Round(symbolByName3.double_4, class2.class624_0.tlockInstrument_0.Digits);
					}
					else
					{
						fXOrder4.Side = ordSide.BUY;
						fXOrder4.RequestedPrice = Math.Round(symbolByName3.double_5, class2.class624_0.tlockInstrument_0.Digits);
					}
					if (class2.class624_0.tlockInstrument_0.Lots1 != class2.class624_0.tlockInstrument_0.Lots2)
					{
						if (int_34 == 1)
						{
							fXOrder4.Volume = class2.fxorder_0.Volume * class2.class624_0.tlockInstrument_0.Lots2 / class2.class624_0.tlockInstrument_0.Lots1;
						}
						if (int_34 == 2)
						{
							fXOrder4.Volume = class2.fxorder_0.Volume * class2.class624_0.tlockInstrument_0.Lots1 / class2.class624_0.tlockInstrument_0.Lots2;
						}
					}
					else
					{
						fXOrder4.Volume = class2.fxorder_0.Volume;
					}
					fXOrder4.Type = ordType.MARKET;
					fXOrder4.Slippage = 1000.0;
					fXOrder4.TimeSent = DateTime.Now;
					class2.fxorder_0.TimeSent = DateTime.Now;
					if (int_34 == 2)
					{
						class2.class624_0.tlockInstrument_0.ProcessingOrder1 = true;
						class2.class624_0.tlockInstrument_0.tempId1 = string.Empty;
					}
					else
					{
						class2.class624_0.tlockInstrument_0.ProcessingOrder2 = true;
						class2.class624_0.tlockInstrument_0.tempId2 = string.Empty;
					}
					if (num > 0 && flag4)
					{
						WriteLog(text2);
						method_2(fXSession2, fXOrder4, int_34, class2.class624_0.tlockInstrument_0, list4, class2.fxorder_0, num);
						continue;
					}
					double realStopLoss2 = 0.0;
					double realTakeProfit2 = 0.0;
					double num10 = (double)HardSLFactor * class2.class624_0.tlockInstrument_0.StopLoss;
					double num11 = (double)HardSLFactor * class2.class624_0.tlockInstrument_0.TakeProfit;
					if (fXOrder4.Side == ordSide.BUY)
					{
						if (num10 != 0.0)
						{
							realStopLoss2 = fXOrder4.RequestedPrice - num10 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
						}
						if (num11 != 0.0)
						{
							realTakeProfit2 = fXOrder4.RequestedPrice + num11 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
						}
					}
					else
					{
						if (num10 != 0.0)
						{
							realStopLoss2 = fXOrder4.RequestedPrice + num10 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
						}
						if (num11 != 0.0)
						{
							realTakeProfit2 = fXOrder4.RequestedPrice - num11 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
						}
					}
					fXOrder4.RealTakeProfit = realTakeProfit2;
					fXOrder4.RealStopLoss = realStopLoss2;
					if (int_34 == 1 && RealComments1)
					{
						fXOrder4.Comment = class2.class624_0.tlockInstrument_0.Comment;
					}
					if (int_34 == 2 && RealComments2)
					{
						fXOrder4.Comment = class2.class624_0.tlockInstrument_0.Comment;
					}
					if (!(fXSession2.TradeSession as GInterface0).SendOrder(fXOrder4))
					{
						if (int_34 == 2)
						{
							class2.class624_0.tlockInstrument_0.ProcessingOrder1 = false;
							class2.class624_0.tlockInstrument_0.tempId1 = string.Empty;
						}
						else
						{
							class2.class624_0.tlockInstrument_0.ProcessingOrder2 = false;
							class2.class624_0.tlockInstrument_0.tempId2 = string.Empty;
						}
						WriteLog(Class439.smethod_0(-435367331));
					}
					else
					{
						list4.Add(fXOrder4);
						if (int_34 == 2)
						{
							class2.class624_0.tlockInstrument_0.tempId1 = fXOrder4.ClientOrderId;
						}
						else
						{
							class2.class624_0.tlockInstrument_0.tempId2 = fXOrder4.ClientOrderId;
						}
						class2.fxorder_0.ClientOrderId = fXOrder4.ClientOrderId;
						WriteLog(text2);
					}
					goto end_IL_01ec;
					IL_13d8:
					int num12 = Math.Abs((int)class2.class624_0.tlockInstrument_0.MinProfit);
					int num13 = (int)class2.class624_0.tlockInstrument_0.PipsForMinProfit;
					int num14 = (int)class2.class624_0.tlockInstrument_0.TrailingStep;
					int num15 = (int)class2.class624_0.tlockInstrument_0.StopLoss;
					int num16 = (int)class2.class624_0.tlockInstrument_0.TakeProfit;
					if (class2.class624_0.tlockInstrument_0.TrailingUnits == Class439.smethod_0(-435355256))
					{
						num14 = (int)num5 * num14 / 100;
					}
					double num17 = 0.0;
					double num18 = 0.0;
					if (num15 > 0 && class2.fxorder_0.HiddenStopLoss < num2)
					{
						num17 = ((class2.fxorder_0.Side != 0) ? (class2.fxorder_0.FillPrice + (double)num15 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits)) : (class2.fxorder_0.FillPrice - (double)num15 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits)));
						class2.fxorder_0.HiddenStopLoss = num17;
						WriteLog(Class439.smethod_0(-435370543) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370573) + num17.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370599) + num4.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits));
					}
					if (num16 > 0 && class2.fxorder_0.HiddenTakeProfit < num2)
					{
						num18 = ((class2.fxorder_0.Side != 0) ? (class2.fxorder_0.FillPrice - (double)num16 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits)) : (class2.fxorder_0.FillPrice + (double)num16 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits)));
						class2.fxorder_0.HiddenTakeProfit = num18;
						WriteLog(Class439.smethod_0(-435370656) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370573) + num18.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370599) + num4.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits));
					}
					if (class2.fxorder_0.HiddenStopLoss > num2 && num14 > 0 && class2.fxorder_0.Side == ordSide.BUY && num5 >= (double)num13 && num5 > (double)class2.fxorder_0.MaxProfit && num4 > class2.fxorder_0.FillPrice + (double)num12 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits) && class2.fxorder_0.HiddenStopLoss < num4 - (double)num14 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = num4 - (double)num14 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
						class2.fxorder_0.MaxProfit = (int)num5;
						WriteLog(Class439.smethod_0(-435370686) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370703) + num4.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits));
					}
					if (class2.fxorder_0.HiddenStopLoss > num2 && num14 > 0 && class2.fxorder_0.Side == ordSide.SELL && num5 >= (double)num13 && num5 > (double)class2.fxorder_0.MaxProfit && num4 < class2.fxorder_0.FillPrice - (double)num12 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits) && class2.fxorder_0.HiddenStopLoss > num4 + (double)num14 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = num4 + (double)num14 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
						class2.fxorder_0.MaxProfit = (int)num5;
						WriteLog(Class439.smethod_0(-435370686) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370703) + num4.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits));
					}
					if (num12 > 0 && num14 == 0 && class2.fxorder_0.Side == ordSide.BUY && num5 >= (double)num13 && num5 >= (double)num12 && class2.fxorder_0.HiddenStopLoss != class2.fxorder_0.FillPrice + (double)num12 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice + (double)num12 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits));
					}
					if (num12 > 0 && num14 == 0 && class2.fxorder_0.Side == ordSide.SELL && num5 >= (double)num13 && num5 >= (double)num12 && class2.fxorder_0.HiddenStopLoss != class2.fxorder_0.FillPrice - (double)num12 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice - (double)num12 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits));
					}
					if (class2.class624_0.tlockInstrument_0.MinProfit < 0.0 && class2.fxorder_0.Side == ordSide.BUY && num5 >= (double)num13 && num5 >= (double)num12 && class2.fxorder_0.HiddenStopLoss < class2.fxorder_0.FillPrice + (double)num12 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice + (double)num12 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits));
					}
					if (class2.class624_0.tlockInstrument_0.MinProfit < 0.0 && class2.fxorder_0.Side == ordSide.SELL && num5 >= (double)num13 && num5 >= (double)num12 && class2.fxorder_0.HiddenStopLoss > class2.fxorder_0.FillPrice - (double)num12 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice - (double)num12 * Math.Pow(10.0, -class2.class624_0.tlockInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class624_0.tlockInstrument_0.Digits));
					}
					end_IL_01ec:;
				}
			}
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435370837) + ex.Message);
		}
	}

	public void ApplySymbolTemplate()
	{
		GForm50 gForm = new GForm50(Class439.smethod_0(-435355238));
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string[] array = Class362.smethod_1(executingAssembly);
		string text = Class439.smethod_0(-435312540);
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.Contains(text))
			{
				string item = text2.Replace(text, string.Empty);
				gForm.listBox_0.Items.Add(item);
			}
		}
		if (gForm.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] array3 = null;
		if (!gForm.string_0.Contains(Class439.smethod_0(-435312562)) && !gForm.string_0.Contains(Class439.smethod_0(-435312550)))
		{
			array3 = File.ReadAllLines(Class439.smethod_0(-435355289) + gForm.string_0, Encoding.ASCII);
		}
		else
		{
			string name = text + gForm.string_0;
			using Stream stream = executingAssembly.GetManifestResourceStream(name);
			if (stream != null)
			{
				StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
				try
				{
					array3 = streamReader.ReadToEnd().Split(new string[1] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
				}
				finally
				{
					((IDisposable)streamReader).Dispose();
				}
			}
		}
		if (array3 != null)
		{
			array2 = array3;
			foreach (string text3 in array2)
			{
				if (!text3.Trim().StartsWith(Class439.smethod_0(-435370914)))
				{
					TLockInstrument tLockInstrument = new TLockInstrument();
					tLockInstrument.ReadFromString(text3);
					lstInstruments.Add(tLockInstrument);
				}
			}
		}
		if (gForm.string_0.ToLower().Contains(Class439.smethod_0(-435312553)))
		{
			TradePause = 125;
			MinOrdLifetime = 125;
			EnableEquityControl = true;
			MaxEquityLossPercent = 5;
			MaxEquityLossValue = 0;
			HardSLFactor = 100;
		}
	}

	private void method_5(FXOrder fxorder_0, TLockInstrument tlockInstrument_0)
	{
		if (fxorder_0.HiddenStopLoss != 0.0 && fxorder_0.HiddenTakeProfit != 0.0)
		{
			return;
		}
		double hiddenStopLoss = 0.0;
		double hiddenTakeProfit = 0.0;
		double num = tlockInstrument_0.StopLoss;
		double takeProfit = tlockInstrument_0.TakeProfit;
		if (tlockInstrument_0.SpreadSL)
		{
			num *= Math.Max(tlockInstrument_0.CurrSpreadSlow1, tlockInstrument_0.CurrSpreadSlow2);
		}
		if (fxorder_0.Side == ordSide.BUY)
		{
			if (num != 0.0)
			{
				hiddenStopLoss = fxorder_0.FillPrice - num * Math.Pow(10.0, -tlockInstrument_0.Digits);
			}
			if (takeProfit != 0.0)
			{
				hiddenTakeProfit = fxorder_0.FillPrice + takeProfit * Math.Pow(10.0, -tlockInstrument_0.Digits);
			}
		}
		else
		{
			if (num != 0.0)
			{
				hiddenStopLoss = fxorder_0.FillPrice + num * Math.Pow(10.0, -tlockInstrument_0.Digits);
			}
			if (takeProfit != 0.0)
			{
				hiddenTakeProfit = fxorder_0.FillPrice - takeProfit * Math.Pow(10.0, -tlockInstrument_0.Digits);
			}
		}
		fxorder_0.HiddenStopLoss = hiddenStopLoss;
		fxorder_0.HiddenTakeProfit = hiddenTakeProfit;
		WriteLog(Class439.smethod_0(-435364139) + fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fxorder_0.Symbol + Class439.smethod_0(-435370966) + hiddenStopLoss.ToString(Class439.smethod_0(-435409133) + tlockInstrument_0.Digits) + Class439.smethod_0(-435371008) + hiddenTakeProfit.ToString(Class439.smethod_0(-435409133) + tlockInstrument_0.Digits) + Class439.smethod_0(-435370989));
	}

	private void method_6(FXSession fxsession_0, FXOrder fxorder_0, TLockInstrument tlockInstrument_0)
	{
		if (fxorder_0.ClientOrderId != string.Empty || fxorder_0.APIclientId != string.Empty || HardSLFactor == 0 || (fxsession_0 == SlowSession1 && !allowArbitrage1) || (fxsession_0 == SlowSession2 && !allowArbitrage2) || (fxsession_0.tradeConnectionType != SessionType.MT4 && fxsession_0.tradeConnectionType != SessionType.MT5) || (fxorder_0.RealStopLoss != 0.0 && fxorder_0.RealTakeProfit != 0.0))
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = (double)HardSLFactor * tlockInstrument_0.StopLoss;
		double num4 = (double)HardSLFactor * tlockInstrument_0.TakeProfit;
		if (fxorder_0.Side == ordSide.BUY)
		{
			if (num3 != 0.0)
			{
				num = fxorder_0.FillPrice - num3 * Math.Pow(10.0, -tlockInstrument_0.Digits);
			}
			if (num4 != 0.0)
			{
				num2 = fxorder_0.FillPrice + num4 * Math.Pow(10.0, -tlockInstrument_0.Digits);
			}
		}
		else
		{
			if (num3 != 0.0)
			{
				num = fxorder_0.FillPrice + num3 * Math.Pow(10.0, -tlockInstrument_0.Digits);
			}
			if (num4 != 0.0)
			{
				num2 = fxorder_0.FillPrice - num4 * Math.Pow(10.0, -tlockInstrument_0.Digits);
			}
		}
		if (num == 0.0 && num2 == 0.0)
		{
			return;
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

	private void method_7(TLockInstrument tlockInstrument_0, double double_5, double double_6, int int_34)
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0 || !tlockInstrument_0.Enabled || tlockInstrument_0.CloseAll || tlockInstrument_0.Comment == string.Empty || (tlockInstrument_0.MaxSpreadFast >= 0.0 && tlockInstrument_0.CurrSpreadFast >= tlockInstrument_0.MaxSpreadFast) || (tlockInstrument_0.MaxSpreadSlow >= 0.0 && tlockInstrument_0.CurrSpreadSlow1 > tlockInstrument_0.MaxSpreadSlow && allowArbitrage1) || (tlockInstrument_0.MaxSpreadSlow >= 0.0 && tlockInstrument_0.CurrSpreadSlow2 > tlockInstrument_0.MaxSpreadSlow && allowArbitrage2) || (TradePause > 0 && (DateTime.Now - orderLastSentTime1).TotalSeconds < (double)TradePause) || (TradePause > 0 && (DateTime.Now - orderLastSentTime2).TotalSeconds < (double)TradePause) || (SlowSession1.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession1.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession1.AllowedTradeInterval) || (SlowSession2.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession2.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession2.AllowedTradeInterval) || (tlockInstrument_0.OffsetCalc && (!tlockInstrument_0.OffsetsetsRecalculated1 || !tlockInstrument_0.OffsetsetsRecalculated2)))
		{
			return;
		}
		if (int_34 == 0)
		{
			if (tlockInstrument_0.MinSpreadSlow1 > 0.0 && tlockInstrument_0.CurrSpreadSlow1 < tlockInstrument_0.MinSpreadSlow1)
			{
				return;
			}
			if (tlockInstrument_0.MinSpreadSlow1 < 0.0)
			{
				double num = tlockInstrument_0.spreads1.Average();
				if (tlockInstrument_0.CurrSpreadSlow1 < num + tlockInstrument_0.MinSpreadSlow1)
				{
					return;
				}
			}
			if (!allowArbitrage1)
			{
				return;
			}
		}
		if (int_34 == 1)
		{
			if (tlockInstrument_0.MinSpreadSlow2 > 0.0 && tlockInstrument_0.CurrSpreadSlow2 < tlockInstrument_0.MinSpreadSlow2)
			{
				return;
			}
			if (tlockInstrument_0.MinSpreadSlow2 < 0.0)
			{
				double num2 = tlockInstrument_0.spreads2.Average();
				if (tlockInstrument_0.CurrSpreadSlow2 < num2 + tlockInstrument_0.MinSpreadSlow2)
				{
					return;
				}
			}
			if (!allowArbitrage2)
			{
				return;
			}
		}
		try
		{
			Class632 @class = new Class632();
			FXSession fXSession = null;
			List<FXOrder> list = null;
			List<FXOrder> list2 = null;
			if ((DateTime.Now - tlockInstrument_0.lastTickReceiveTime1).TotalSeconds > 30.0 || !((DateTime.Now - tlockInstrument_0.lastTickReceiveTime2).TotalSeconds <= 30.0))
			{
				return;
			}
			double num3 = 0.0;
			@class.string_0 = string.Empty;
			@class.string_2 = string.Empty;
			@class.string_1 = string.Empty;
			string text = string.Empty;
			bool flag = false;
			string text2 = Class439.smethod_0(-435410784);
			bool flag2 = false;
			bool flag3 = true;
			double num4 = 1000.0;
			int num5 = 0;
			double num6;
			double num7;
			double num8;
			double num9;
			double num10;
			double num11;
			double num12;
			double num13;
			double volume;
			if (int_34 == 0)
			{
				fXSession = SlowSession1;
				list = lstOpenedOrders1;
				list2 = lstOpenedOrders2;
				num4 = tlockInstrument_0.DiffToOpen1;
				num6 = tlockInstrument_0.CurrBuyDiff1;
				num7 = tlockInstrument_0.CurrSellDiff1;
				num8 = tlockInstrument_0.CurrBid1;
				num9 = tlockInstrument_0.CurrAsk1;
				num10 = tlockInstrument_0.CurrSpreadSlow1;
				@class.string_0 = GetTradingNameForInstrument(tlockInstrument_0, suffix1, MappingList1, useSlash1);
				@class.string_2 = GetTradingNameForInstrument(tlockInstrument_0, suffix2, MappingList2, useSlash2);
				GClass47 symbolByName = (SlowSession1.QuotesSession as GInterface0).GetSymbolByName(@class.string_0);
				if (symbolByName != null)
				{
					num8 = symbolByName.double_4;
					num9 = symbolByName.double_5;
				}
				num11 = tlockInstrument_0.SlowBidOffset1;
				num12 = tlockInstrument_0.SlowAskOffset1;
				num13 = tlockInstrument_0.Slippage1;
				@class.string_1 = tlockInstrument_0.Comment;
				volume = tlockInstrument_0.Lots1;
				_ = tlockInstrument_0.Lots2;
				flag = OpenWithLimitOrders1;
				_ = CloseWithLimitOrders1;
				text2 = LimitOrdersTypeOpen1;
				_ = LimitOrdersTypeClose1;
				flag2 = CloseWithSL1;
				flag3 = AllowOpen1;
				_ = AllowClose1;
				num5 = MaxDelay1;
			}
			else
			{
				fXSession = SlowSession2;
				list = lstOpenedOrders2;
				list2 = lstOpenedOrders1;
				num4 = tlockInstrument_0.DiffToOpen2;
				num6 = tlockInstrument_0.CurrBuyDiff2;
				num7 = tlockInstrument_0.CurrSellDiff2;
				num8 = tlockInstrument_0.CurrBid2;
				num9 = tlockInstrument_0.CurrAsk2;
				num10 = tlockInstrument_0.CurrSpreadSlow2;
				@class.string_0 = GetTradingNameForInstrument(tlockInstrument_0, suffix2, MappingList2, useSlash2);
				@class.string_2 = GetTradingNameForInstrument(tlockInstrument_0, suffix1, MappingList1, useSlash1);
				GClass47 symbolByName2 = (SlowSession2.QuotesSession as GInterface0).GetSymbolByName(@class.string_0);
				if (symbolByName2 != null)
				{
					num8 = symbolByName2.double_4;
					num9 = symbolByName2.double_5;
				}
				num11 = tlockInstrument_0.SlowBidOffset2;
				num12 = tlockInstrument_0.SlowAskOffset2;
				num13 = tlockInstrument_0.Slippage2;
				@class.string_1 = tlockInstrument_0.Comment;
				volume = tlockInstrument_0.Lots2;
				_ = tlockInstrument_0.Lots1;
				flag = OpenWithLimitOrders2;
				_ = CloseWithLimitOrders2;
				text2 = LimitOrdersTypeOpen2;
				_ = LimitOrdersTypeClose2;
				flag2 = CloseWithSL2;
				flag3 = AllowOpen2;
				_ = AllowClose2;
				num5 = MaxDelay2;
			}
			if (!IsTradingPeriod(TimeToStartTrade, TimeToStopTrade) || (UseNewsFilter && ((NewsAction == 0 && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(tlockInstrument_0.Name)) || (NewsAction == 1 && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(tlockInstrument_0.Name)))) || tlockInstrument_0.ProcessingOrder1 || tlockInstrument_0.ProcessingOrder2 || tlockInstrument_0.tempId1 != string.Empty || tlockInstrument_0.tempId2 != string.Empty)
			{
				return;
			}
			bool flag4 = false;
			double num14 = 0.0;
			if ((num6 > num4 && !ReverseTrading) || (ReverseTrading && num7 > num4))
			{
				text = Class439.smethod_0(-435419836);
				flag4 = true;
				num3 = (ReverseTrading ? num7 : num6);
				num14 = num9;
			}
			if ((num7 > num4 && !ReverseTrading) || (ReverseTrading && num6 > num4))
			{
				text = Class439.smethod_0(-435419822);
				flag4 = true;
				num3 = (ReverseTrading ? num6 : num7);
				num14 = num8;
			}
			if (int_34 == 0 && num6 < 0.0 && num7 < 0.0)
			{
				tlockInstrument_0.lastNegativeTime1 = DateTime.Now;
			}
			if (int_34 == 1 && num6 < 0.0 && num7 < 0.0)
			{
				tlockInstrument_0.lastNegativeTime2 = DateTime.Now;
			}
			if ((Math.Abs(tlockInstrument_0.DiffLimit) > 0 && num3 >= (double)tlockInstrument_0.DiffLimit) || !flag4)
			{
				return;
			}
			if (ReverseTrading)
			{
				num3 = 0.0 - num3;
			}
			if (num5 > 0 && ((int_34 == 0 && (DateTime.Now - tlockInstrument_0.lastNegativeTime1).TotalMilliseconds > (double)num5) || (int_34 == 1 && (DateTime.Now - tlockInstrument_0.lastNegativeTime2).TotalMilliseconds > (double)num5)))
			{
				return;
			}
			_ = DateTime.Now;
			string text3 = Class439.smethod_0(-435373624) + fXSession.SessionName + Class439.smethod_0(-435364357) + text + Class439.smethod_0(-435370020) + num3.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435406984) + num4.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370077) + tlockInstrument_0.Name + Class439.smethod_0(-435406984) + tlockInstrument_0.Comment + Class439.smethod_0(-435370097) + tlockInstrument_0.CurrSpreadFast.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + num10.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370134) + double_5.ToString(Class439.smethod_0(-435409133) + tlockInstrument_0.Digits) + Class439.smethod_0(-435412735) + num8.ToString(Class439.smethod_0(-435409133) + tlockInstrument_0.Digits) + Class439.smethod_0(-435370115) + double_6.ToString(Class439.smethod_0(-435409133) + tlockInstrument_0.Digits) + Class439.smethod_0(-435412735) + num9.ToString(Class439.smethod_0(-435409133) + tlockInstrument_0.Digits) + Class439.smethod_0(-435370172) + num11.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + num12.ToString(Class439.smethod_0(-435367051));
			int num15 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				if (GClass86.smethod_2(list[i].Comment, @class.string_1) && list[i].Symbol == @class.string_0)
				{
					num15++;
				}
			}
			for (int j = 0; j < list2.Count; j++)
			{
				if (GClass86.smethod_2(list2[j].Comment, @class.string_1) && list2[j].Symbol == @class.string_2)
				{
					num15++;
				}
			}
			if (((type == StrategyType.LockCL || type == StrategyType.LockCL2 || type == StrategyType.LockCL3) && num15 == 1) || (type == StrategyType.Lock && num15 > 0) || num15 > 2 || (PauseBtwArbOrders > 0 && (DateTime.Now - OrderSentTime).TotalSeconds < (double)PauseBtwArbOrders) || list.Exists(@class.method_0) || list2.Exists(@class.method_1))
			{
				return;
			}
			if ((type == StrategyType.LockCL || type == StrategyType.LockCL2 || type == StrategyType.LockCL3) && num15 == 2)
			{
				Class627 class2 = new Class627();
				class2.class632_0 = @class;
				class2.ordSide_0 = ordSide.BUY;
				if (text == Class439.smethod_0(-435419836))
				{
					class2.ordSide_0 = ordSide.SELL;
				}
				FXOrder fXOrder = list.FirstOrDefault(class2.method_0);
				if (fXOrder == null || fXOrder.IsVirtual || fXOrder.ClientOrderId != string.Empty || fXOrder.HiddenStopLoss > 0.01 || (MinOrdLifetime > 0 && (DateTime.Now - fXOrder.CreationDate).TotalSeconds < (double)MinOrdLifetime))
				{
					return;
				}
				if (tlockInstrument_0.MinPips > 0)
				{
					double value = ((fXOrder.Side != 0) ? ((fXOrder.FillPrice - num9) / Math.Pow(10.0, -tlockInstrument_0.Digits)) : ((num8 - fXOrder.FillPrice) / Math.Pow(10.0, -tlockInstrument_0.Digits)));
					if (Math.Abs(value) < (double)tlockInstrument_0.MinPips)
					{
						return;
					}
				}
				fXOrder.Manual = false;
				if (int_34 == 0)
				{
					tlockInstrument_0.ProcessingOrder1 = true;
				}
				else
				{
					tlockInstrument_0.ProcessingOrder2 = true;
				}
				fXOrder.ClientOrderId = Class439.smethod_0(-435364651);
				FXOrder fXOrder2 = new FXOrder(fXOrder);
				fXOrder2.Comment = string.Empty;
				fXOrder2.TimeSent = DateTime.Now;
				fXOrder2.Side = ((fXOrder.Side != ordSide.SELL) ? ordSide.SELL : ordSide.BUY);
				fXOrder2.Status = ordStatus.PENDING;
				fXOrder2.LimitPrice = 0.0;
				fXOrder2.StopPrice = 0.0;
				fXOrder2.TimeInForce = ordTimeInForce.GTC;
				double num16 = num13 * Math.Pow(10.0, -tlockInstrument_0.Digits);
				if (fXSession.quoteConnectionType == SessionType.MT4)
				{
					num16 = 0.0;
				}
				fXOrder2.RequestedPrice = num14;
				if (flag)
				{
					fXOrder2.Type = ordType.LIMIT;
					fXOrder2.TimeInForce = ordTimeInForce.FOK;
					if (fXOrder2.Side == ordSide.BUY)
					{
						fXOrder2.LimitPrice = num14 + num16;
					}
					else
					{
						fXOrder2.LimitPrice = num14 - num16;
					}
					if (text2 == Class439.smethod_0(-435410784))
					{
						fXOrder2.TimeInForce = ordTimeInForce.FOK;
					}
					if (text2 == Class439.smethod_0(-435410754))
					{
						fXOrder2.TimeInForce = ordTimeInForce.IOC;
					}
				}
				else
				{
					fXOrder2.Type = ordType.MARKET;
				}
				fXOrder2.Slippage = num13;
				fXOrder2.CreationDate = DateTime.Now;
				fXOrder.TimeSent = DateTime.Now;
				if (int_34 == 0)
				{
					tlockInstrument_0.ProcessingOrder1 = true;
				}
				else
				{
					tlockInstrument_0.ProcessingOrder2 = true;
				}
				OrderSentTime = DateTime.Now;
				int tickCount = Environment.TickCount;
				if (!flag2)
				{
					if (!(fXSession.TradeSession as GInterface0).CloseOrder(fXOrder2))
					{
						fXOrder.ClientOrderId = string.Empty;
						if (int_34 == 0)
						{
							tlockInstrument_0.ProcessingOrder1 = false;
						}
						else
						{
							tlockInstrument_0.ProcessingOrder2 = false;
						}
						WriteLog(Class439.smethod_0(-435367331));
					}
					else
					{
						fXOrder.ClientOrderId = fXOrder2.ClientOrderId;
						if (int_34 == 0)
						{
							orderLastSentTime1 = DateTime.Now;
							lstOrdersSent1.Add(fXOrder2);
							tlockInstrument_0.tempId1 = fXOrder2.ClientOrderId;
						}
						else
						{
							orderLastSentTime2 = DateTime.Now;
							lstOrdersSent2.Add(fXOrder2);
							tlockInstrument_0.tempId2 = fXOrder2.ClientOrderId;
						}
					}
				}
				else
				{
					if (fXSession.quoteConnectionType != SessionType.MT4)
					{
						return;
					}
					double double_7 = Math.Round(num8 - num13 * Math.Pow(10.0, -tlockInstrument_0.Digits), tlockInstrument_0.Digits);
					if (text == Class439.smethod_0(-435419836))
					{
						double_7 = Math.Round(num9 + num13 * Math.Pow(10.0, -tlockInstrument_0.Digits), tlockInstrument_0.Digits);
					}
					(fXSession.TradeSession as GClass28).method_6(fXOrder, double_7);
					if (int_34 == 0)
					{
						tlockInstrument_0.tempId1 = fXOrder.ClientOrderId;
						if (fXOrder.ClientOrderId != string.Empty)
						{
							lstOrdersSent1.Add(new FXOrder(fXOrder));
						}
					}
					else
					{
						tlockInstrument_0.tempId2 = fXOrder.ClientOrderId;
						if (fXOrder.ClientOrderId != string.Empty)
						{
							lstOrdersSent2.Add(new FXOrder(fXOrder));
						}
					}
				}
				int num17 = Environment.TickCount - tickCount;
				WriteLog(text3 + Class439.smethod_0(-435370196) + num17 + Class439.smethod_0(-435380512));
			}
			else
			{
				if (!flag3)
				{
					return;
				}
				FXOrder fXOrder3 = new FXOrder();
				fXOrder3.TimeSent = DateTime.Now;
				fXOrder3.Symbol = @class.string_0;
				fXOrder3.Volume = volume;
				if (text == Class439.smethod_0(-435419836))
				{
					fXOrder3.Side = ordSide.BUY;
				}
				else
				{
					fXOrder3.Side = ordSide.SELL;
				}
				if (tlockInstrument_0.initialSide != Class439.smethod_0(-435340194) && ((int_34 == 0 && ((fXOrder3.Side == ordSide.BUY && tlockInstrument_0.initialSide != InitialDirection.BuyOn1.ToString()) || (fXOrder3.Side == ordSide.SELL && tlockInstrument_0.initialSide != InitialDirection.SellOn1.ToString()))) || (int_34 == 1 && ((fXOrder3.Side == ordSide.BUY && tlockInstrument_0.initialSide != InitialDirection.SellOn1.ToString()) || (fXOrder3.Side == ordSide.SELL && tlockInstrument_0.initialSide != InitialDirection.BuyOn1.ToString())))))
				{
					return;
				}
				double num18 = num13 * Math.Pow(10.0, -tlockInstrument_0.Digits);
				if (fXSession.quoteConnectionType == SessionType.MT4)
				{
					num18 = 0.0;
				}
				fXOrder3.RequestedPrice = num14;
				if (flag)
				{
					fXOrder3.Type = ordType.LIMIT;
					fXOrder3.TimeInForce = ordTimeInForce.FOK;
					if (fXOrder3.Side == ordSide.BUY)
					{
						fXOrder3.LimitPrice = num14 + num18;
					}
					else
					{
						fXOrder3.LimitPrice = num14 - num18;
					}
					if (text2 == Class439.smethod_0(-435410784))
					{
						fXOrder3.TimeInForce = ordTimeInForce.FOK;
					}
					if (text2 == Class439.smethod_0(-435410754))
					{
						fXOrder3.TimeInForce = ordTimeInForce.IOC;
					}
				}
				else
				{
					fXOrder3.Type = ordType.MARKET;
				}
				fXOrder3.Slippage = num13;
				fXOrder3.CreationDate = DateTime.Now;
				if (int_34 == 0)
				{
					tlockInstrument_0.ProcessingOrder1 = true;
				}
				else
				{
					tlockInstrument_0.ProcessingOrder2 = true;
				}
				OrderSentTime = DateTime.Now;
				int tickCount2 = Environment.TickCount;
				double realStopLoss = 0.0;
				double realTakeProfit = 0.0;
				double num19 = (double)HardSLFactor * tlockInstrument_0.StopLoss;
				double num20 = (double)HardSLFactor * tlockInstrument_0.TakeProfit;
				if (fXOrder3.Side == ordSide.BUY)
				{
					if (num19 != 0.0)
					{
						realStopLoss = fXOrder3.RequestedPrice - num19 * Math.Pow(10.0, -tlockInstrument_0.Digits);
					}
					if (num20 != 0.0)
					{
						realTakeProfit = fXOrder3.RequestedPrice + num20 * Math.Pow(10.0, -tlockInstrument_0.Digits);
					}
				}
				else
				{
					if (num19 != 0.0)
					{
						realStopLoss = fXOrder3.RequestedPrice + num19 * Math.Pow(10.0, -tlockInstrument_0.Digits);
					}
					if (num20 != 0.0)
					{
						realTakeProfit = fXOrder3.RequestedPrice - num20 * Math.Pow(10.0, -tlockInstrument_0.Digits);
					}
				}
				fXOrder3.RealTakeProfit = realTakeProfit;
				fXOrder3.RealStopLoss = realStopLoss;
				if (int_34 == 0 && RealComments1)
				{
					fXOrder3.Comment = tlockInstrument_0.Comment;
				}
				if (int_34 == 1 && RealComments2)
				{
					fXOrder3.Comment = tlockInstrument_0.Comment;
				}
				if (!(fXSession.TradeSession as GInterface0).SendOrder(fXOrder3))
				{
					if (int_34 == 0)
					{
						tlockInstrument_0.ProcessingOrder1 = false;
					}
					else
					{
						tlockInstrument_0.ProcessingOrder2 = false;
					}
					WriteLog(Class439.smethod_0(-435367331));
				}
				else if (int_34 == 0)
				{
					orderLastSentTime1 = DateTime.Now;
					lstOrdersSent1.Add(fXOrder3);
					tlockInstrument_0.tempId1 = fXOrder3.ClientOrderId;
				}
				else
				{
					orderLastSentTime2 = DateTime.Now;
					lstOrdersSent2.Add(fXOrder3);
					tlockInstrument_0.tempId2 = fXOrder3.ClientOrderId;
				}
				int num21 = Environment.TickCount - tickCount2;
				WriteLog(text3 + Class439.smethod_0(-435370196) + num21 + Class439.smethod_0(-435380512));
			}
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435370192) + ex.Message);
		}
	}

	public bool CloseOrderByMarket(TLockInstrument instr, int index, FXOrder OpenOrder)
	{
		Class622 @class = new Class622();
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
				orderLastSentTime1 = DateTime.Now;
				lstOrdersSent1.Add(fXOrder);
				instr.tempId1 = fXOrder.ClientOrderId;
				instr.ProcessingOrder1 = true;
			}
			else
			{
				orderLastSentTime2 = DateTime.Now;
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

	public bool CheckInstrumentCloseAll(TLockInstrument instr, List<FXOrder> ordersToClose1, List<FXOrder> ordersToClose2)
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
			string tradingNameForInstrument = GetTradingNameForInstrument(instr, suffix1, MappingList1, useSlash1);
			string tradingNameForInstrument2 = GetTradingNameForInstrument(instr, suffix2, MappingList2, useSlash2);
			for (int i = 0; i < lstOpenedOrders1.Count; i++)
			{
				if (GClass86.smethod_2(lstOpenedOrders1[i].Comment, instr.Comment) && lstOpenedOrders1[i].Symbol == tradingNameForInstrument)
				{
					ordersToClose1.Add(lstOpenedOrders1[i]);
				}
			}
			for (int j = 0; j < lstOpenedOrders2.Count; j++)
			{
				if (GClass86.smethod_2(lstOpenedOrders2[j].Comment, instr.Comment) && lstOpenedOrders2[j].Symbol == tradingNameForInstrument2)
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

	public bool CheckForCloseAll(TLockInstrument instr)
	{
		if (instr.processingCloseAll)
		{
			return true;
		}
		instr.processingCloseAll = true;
		int num = 0;
		try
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
					num = 0;
					if (randomPauseCorrection && randomPauseCorrectionTo > 0)
					{
						num = new Random(Guid.NewGuid().GetHashCode()).Next(randomPauseCorrectionFrom, randomPauseCorrectionTo);
					}
					if (i < list.Count - 1)
					{
						Thread.Sleep((PauseBtwArbOrders + num) * 1000);
					}
				}
			}
			num = 0;
			if (randomPauseCorrection && randomPauseCorrectionTo > 0)
			{
				num = new Random(Guid.NewGuid().GetHashCode()).Next(randomPauseCorrectionFrom, randomPauseCorrectionTo);
			}
			if (list.Count > 0)
			{
				Thread.Sleep((PauseBtwArbOrders + num) * 1000);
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
					num = 0;
					if (randomPauseCorrection && randomPauseCorrectionTo > 0)
					{
						num = new Random(Guid.NewGuid().GetHashCode()).Next(randomPauseCorrectionFrom, randomPauseCorrectionTo);
					}
					if (j < list2.Count - 1)
					{
						Thread.Sleep((PauseBtwArbOrders + num) * 1000);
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

	private void method_8(int int_34)
	{
		Class636 @class = new Class636();
		@class.lockStrategy_0 = this;
		FXSession fXSession = ((int_34 == 1) ? SlowSession1 : SlowSession2);
		@class.string_0 = ((int_34 == 1) ? suffix1 : suffix2);
		@class.list_0 = ((int_34 == 1) ? MappingList1 : MappingList2);
		@class.bool_0 = ((int_34 == 1) ? useSlash1 : useSlash2);
		if (!enabled || fXSession == null || (fXSession.quoteConnectionType != SessionType.MT4 && fXSession.quoteConnectionType != SessionType.MT5) || (fXSession.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		List<FXOrder> list = ((int_34 == 1) ? lstOpenedOrders1 : lstOpenedOrders2);
		for (int i = 0; i < list.Count; i++)
		{
			Class630 class2 = new Class630();
			class2.class636_0 = @class;
			class2.fxorder_0 = list[i];
			if (fXSession.quoteConnectionType == SessionType.MT4 && GClass13.smethod_8(fXSession.QuotesSession as GClass28, class2.fxorder_0, list))
			{
				WriteLog(class2.fxorder_0?.ToString() + Class439.smethod_0(-435370322));
				TLockInstrument tLockInstrument = lstInstruments.FirstOrDefault(class2.method_0);
				if (tLockInstrument != null)
				{
					if (int_34 == 1)
					{
						tLockInstrument.ProcessingOrder1 = false;
						tLockInstrument.tempId1 = string.Empty;
					}
					else
					{
						tLockInstrument.ProcessingOrder2 = false;
						tLockInstrument.tempId2 = string.Empty;
					}
				}
				i = -1;
			}
			if (fXSession.quoteConnectionType != SessionType.MT5 || !GClass13.smethod_9(fXSession.QuotesSession as GClass31, class2.fxorder_0, list))
			{
				continue;
			}
			WriteLog(class2.fxorder_0?.ToString() + Class439.smethod_0(-435370322));
			TLockInstrument tLockInstrument2 = lstInstruments.FirstOrDefault(class2.method_1);
			if (tLockInstrument2 != null)
			{
				if (int_34 == 1)
				{
					tLockInstrument2.ProcessingOrder1 = false;
					tLockInstrument2.tempId1 = string.Empty;
				}
				else
				{
					tLockInstrument2.ProcessingOrder2 = false;
					tLockInstrument2.tempId2 = string.Empty;
				}
			}
			i = -1;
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
					if (GClass86.smethod_2(item.Comment, lstInstruments[i].Comment) && item.Symbol == GetTradingNameForInstrument(lstInstruments[i], suffix1, MappingList1, useSlash1))
					{
						list.Add(item);
					}
				}
				foreach (FXOrder item2 in lstOpenedOrders2)
				{
					if (GClass86.smethod_2(item2.Comment, lstInstruments[i].Comment) && item2.Symbol == GetTradingNameForInstrument(lstInstruments[i], suffix2, MappingList2, useSlash2))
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
		if ((SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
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
					if (GClass86.smethod_2(item.Comment, lstInstruments[i].Comment) && item.Symbol == GetTradingNameForInstrument(lstInstruments[i], suffix1, MappingList1, useSlash1))
					{
						list.Add(item);
					}
				}
				foreach (FXOrder item2 in lstOpenedOrders2)
				{
					if (GClass86.smethod_2(item2.Comment, lstInstruments[i].Comment) && item2.Symbol == GetTradingNameForInstrument(lstInstruments[i], suffix2, MappingList2, useSlash2))
					{
						list2.Add(item2);
					}
				}
				if (list.Count == 1 && list2.Count == 0)
				{
					FXOrder fXOrder = list[0];
					bool flag = PauseBtwArbOrders == 0 || (PauseBtwArbOrders > 0 && (DateTime.Now - fXOrder.CreationDate).TotalMilliseconds > (double)((PauseBtwArbOrders + 2 + randomPauseCorrectionTo) * 1000));
					if (!enabled || (!fXOrder.IsVirtual && fXOrder.LockOrderId != string.Empty && fXOrder.ClientOrderId == string.Empty && flag))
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
				bool flag2 = PauseBtwArbOrders == 0 || (PauseBtwArbOrders > 0 && (DateTime.Now - fXOrder2.CreationDate).TotalMilliseconds > (double)((PauseBtwArbOrders + 2 + randomPauseCorrectionTo) * 1000));
				if (!enabled || (!fXOrder2.IsVirtual && fXOrder2.LockOrderId != string.Empty && fXOrder2.ClientOrderId == string.Empty && flag2))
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

	public void CheckForCloseLocks()
	{
		Class625 @class = new Class625();
		@class.lockStrategy_0 = this;
		if (!enabled)
		{
			return;
		}
		@class.int_0 = 0;
		while (@class.int_0 < lstInstruments.Count)
		{
			if (type == StrategyType.Lock)
			{
				bool flag = lstInstruments[@class.int_0].MinTime == 0;
				bool flag2 = lstInstruments[@class.int_0].MinPips == 0;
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
				if (flag && flag2 && !lstInstruments[@class.int_0].CloseAll)
				{
					WriteLog(Class439.smethod_0(-435372007) + lstInstruments[@class.int_0].Name + Class439.smethod_0(-435406984) + lstInstruments[@class.int_0].Comment + Class439.smethod_0(-435312606));
					lstInstruments[@class.int_0].CloseAll = true;
					CheckForCloseAll(lstInstruments[@class.int_0]);
				}
			}
			@class.int_0++;
		}
	}

	private static string[] smethod_0(string string_12, char char_0)
	{
		try
		{
			if (!string_12.Contains(char_0))
			{
				return new string[0];
			}
			List<string> list = new List<string>();
			string text = string.Empty;
			int num = string_12.Length - 1;
			while (num >= 0)
			{
				if (string_12[num] != char_0)
				{
					text = string_12[num] + text;
					num--;
					continue;
				}
				list.Add(text);
				if (num > 0)
				{
					list.Insert(0, string_12.Substring(0, num));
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
				if (!(MappingList[num].Trim() == string.Empty))
				{
					array = smethod_0(MappingList[num], '=');
					if (array.Length == 2 && array[0] == text)
					{
						break;
					}
				}
				num++;
				continue;
			}
			return (AutoMapping ? AutoSlowName(MappingList, _name) : null) ?? result;
		}
		return array[1];
	}

	public string GetTradingNameForInstrument(TLockInstrument instr, string suffix, List<string> MappingList, bool useSlash)
	{
		string text = ((instr.TradingName != string.Empty) ? instr.TradingName : instr.Name);
		if (text == string.Empty)
		{
			return string.Empty;
		}
		string text2 = text.Replace(Class439.smethod_0(-435412735), string.Empty);
		string result = text2 + suffix;
		if (useSlash && text2.Length == 6)
		{
			result = text2.Substring(0, 3) + Class439.smethod_0(-435412735) + text2.Substring(3, 3) + suffix;
		}
		int num = 0;
		string[] array;
		while (true)
		{
			if (num < MappingList.Count)
			{
				if (!(MappingList[num].Trim() == string.Empty))
				{
					array = MappingList[num].Split('=');
					if (array.Length == 2 && array[0] == text2)
					{
						break;
					}
				}
				num++;
				continue;
			}
			return (AutoMapping ? AutoSlowName(MappingList, text) : null) ?? result;
		}
		return array[1];
	}

	void GInterface3.showStatistics()
	{
		throw new NotImplementedException();
	}

	public void start()
	{
		if (SlowSession1 == null || SlowSession2 == null)
		{
			return;
		}
		concurrentQueue_0 = new ConcurrentQueue<GClass77>();
		cancellationTokenSource_0 = new CancellationTokenSource();
		status = StrategyStatus.Running;
		WriteLog(Class439.smethod_0(-435370479));
		timer_0.Enabled = true;
		connectionStatus_0 = (SlowSession1.TradeSession as GInterface0).Status;
		connectionStatus_1 = (SlowSession2.TradeSession as GInterface0).Status;
		lstOrdersSent1 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		CloseAll = false;
		foreach (TLockInstrument lstInstrument in lstInstruments)
		{
			lstInstrument.processingCloseAll = false;
			lstInstrument.ProcessingOrder1 = false;
			lstInstrument.ProcessingOrder2 = false;
			lstInstrument.lotsGenerated = false;
			lstInstrument.tempId1 = string.Empty;
			lstInstrument.tempId2 = string.Empty;
			lstInstrument.OffsetCalcTimeLast1 = DateTime.MinValue;
			lstInstrument.OffsetCalcTimeLast2 = DateTime.MinValue;
			lstInstrument.CloseAll = false;
			lstInstrument.OffsetsetsRecalculated1 = false;
			lstInstrument.OffsetsetsRecalculated2 = false;
			lstInstrument.TicksSlow1 = new List<Tick>();
			lstInstrument.TicksSlow2 = new List<Tick>();
			lstInstrument.TicksFast1 = new List<Tick>();
			lstInstrument.TicksFast2 = new List<Tick>();
			method_10();
			lstInstrument.randomShiftOpen = int_32;
		}
		foreach (FXOrder item in lstOpenedOrders1)
		{
			item.ClientOrderId = string.Empty;
		}
		foreach (FXOrder item2 in lstOpenedOrders2)
		{
			item2.ClientOrderId = string.Empty;
		}
		useSlash1 = SlowSession1 != null && SlowSession1.QuotesSession != null && (SlowSession1.QuotesSession as GInterface0).SymbolsList.Exists(Class628.class628_0.method_0);
		useSlash2 = SlowSession2 != null && SlowSession2.QuotesSession != null && (SlowSession2.QuotesSession as GInterface0).SymbolsList.Exists(Class628.class628_0.method_1);
		RefreshAutoMapping();
		int_30 = 0;
		int_31 = 0;
		method_9();
		Task.Run((Action)method_17);
	}

	private void method_9()
	{
		method_10();
		method_11();
	}

	private void method_10()
	{
		if (randomTimeCorrection)
		{
			int_32 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
		}
		else
		{
			int_32 = 0;
		}
	}

	private void method_11()
	{
		if (randomTimeCorrection)
		{
			int_33 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
		}
		else
		{
			int_33 = 0;
		}
	}

	private void method_12()
	{
		if (!randomLots || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		foreach (TLockInstrument lstInstrument in lstInstruments)
		{
			if (!lstInstrument.Enabled || lstInstrument.lotsGenerated || lstInstrument.ProcessingOrder1 || lstInstrument.ProcessingOrder2)
			{
				continue;
			}
			string tradingNameForInstrument = GetTradingNameForInstrument(lstInstrument, suffix1, MappingList1, useSlash1);
			string tradingNameForInstrument2 = GetTradingNameForInstrument(lstInstrument, suffix2, MappingList2, useSlash2);
			bool flag = false;
			foreach (FXOrder item in lstOpenedOrders1)
			{
				if (GClass86.smethod_2(item.Comment, lstInstrument.Comment) && item.Symbol == tradingNameForInstrument)
				{
					flag = true;
				}
			}
			foreach (FXOrder item2 in lstOpenedOrders2)
			{
				if (GClass86.smethod_2(item2.Comment, lstInstrument.Comment) && item2.Symbol == tradingNameForInstrument2)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				double randomLot = getRandomLot();
				double num = lstInstrument.Lots2 / lstInstrument.Lots1;
				lstInstrument.Lots1 = randomLot;
				lstInstrument.Lots2 = Math.Round(randomLot * num, 2);
				lstInstrument.lotsGenerated = true;
				WriteLog(Class439.smethod_0(-435325629) + randomLot.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435312610) + lstInstrument.Name);
			}
		}
	}

	public void stop()
	{
		status = StrategyStatus.Stopped;
		WriteLog(Class439.smethod_0(-435369476));
		timer_0.Enabled = false;
		cancellationTokenSource_0.Cancel();
	}

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (status == StrategyStatus.Stopped)
		{
			return;
		}
		ConnectionStatus connectionStatus = (SlowSession1.TradeSession as GInterface0).Status;
		ConnectionStatus connectionStatus2 = (SlowSession2.TradeSession as GInterface0).Status;
		if (DisableTradingAfterDisconnect && enabled && ((connectionStatus_0 == ConnectionStatus.CONNECTED && connectionStatus != connectionStatus_0) || (connectionStatus_1 == ConnectionStatus.CONNECTED && connectionStatus2 != connectionStatus_1)))
		{
			WriteLog(Class439.smethod_0(-435311644));
			enabled = false;
		}
		if (connectionStatus_0 != 0 && connectionStatus == ConnectionStatus.CONNECTED)
		{
			connectionStatus_0 = ConnectionStatus.CONNECTED;
		}
		if (connectionStatus_1 != 0 && connectionStatus2 == ConnectionStatus.CONNECTED)
		{
			connectionStatus_1 = ConnectionStatus.CONNECTED;
		}
		method_12();
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			if (lstInstruments[i].Enabled)
			{
				if (lstInstruments[i].ProcessingOrder1 && (DateTime.Now - OrderSentTime).TotalSeconds > 60.0)
				{
					lstInstruments[i].ProcessingOrder1 = false;
				}
				if (lstInstruments[i].ProcessingOrder2 && (DateTime.Now - OrderSentTime).TotalSeconds > 60.0)
				{
					lstInstruments[i].ProcessingOrder2 = false;
				}
			}
		}
		if (ActivityLog.Count > 1000)
		{
			Task.Factory.StartNew(method_18);
		}
		CheckEquity();
		CheckForCloseLocks();
		if (!label.Contains(Class439.smethod_0(-435369509)))
		{
			method_8(1);
			method_8(2);
		}
		CheckForOrphanOrders();
		CheckForOpenLocks();
		CheckForHangedOrders();
		CheckForCloseAllTime();
		for (int j = 0; j < lstInstruments.Count; j++)
		{
			if (lstInstruments[j].CloseAll)
			{
				CheckForCloseAll(lstInstruments[j]);
			}
		}
	}

	public string connectionsInfo()
	{
		return SlowSessionName1 + Class439.smethod_0(-435369519) + SlowSessionName2;
	}

	private void method_13(string string_12)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_12 + Class439.smethod_0(-435369556), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			WriteLog(Class439.smethod_0(-435369537) + string_12 + Class439.smethod_0(-435369556));
			return;
		}
		try
		{
			currentUser.DeleteSubKeyTree(string_12 + Class439.smethod_0(-435369583), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			WriteLog(Class439.smethod_0(-435369537) + string_12 + Class439.smethod_0(-435369583));
			return;
		}
		for (int i = 0; i < lstOpenedOrders1.Count; i++)
		{
			try
			{
				lstOpenedOrders1[i].WriteToRegistry(string_12 + Class439.smethod_0(-435369632) + i);
			}
			catch (Exception)
			{
				WriteLog(Class439.smethod_0(-435369654) + string_12 + Class439.smethod_0(-435369632) + i);
				return;
			}
		}
		for (int j = 0; j < lstOpenedOrders2.Count; j++)
		{
			try
			{
				lstOpenedOrders2[j].WriteToRegistry(string_12 + Class439.smethod_0(-435369684) + j);
			}
			catch (Exception)
			{
				WriteLog(Class439.smethod_0(-435369654) + string_12 + Class439.smethod_0(-435369684) + j);
				break;
			}
		}
	}

	private void method_14(string string_12)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.OpenSubKey(string_12 + Class439.smethod_0(-435369556));
		if (registryKey == null)
		{
			return;
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		for (int i = 0; i < subKeyNames.Count(); i++)
		{
			FXOrder fXOrder = new FXOrder();
			fXOrder.LoadFromRegistry(string_12 + Class439.smethod_0(-435369674) + subKeyNames[i]);
			fXOrder.ClientOrderId = string.Empty;
			lstOpenedOrders1.Add(fXOrder);
		}
		registryKey = currentUser.OpenSubKey(string_12 + Class439.smethod_0(-435369583));
		if (registryKey != null)
		{
			subKeyNames = registryKey.GetSubKeyNames();
			for (int j = 0; j < subKeyNames.Count(); j++)
			{
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.LoadFromRegistry(string_12 + Class439.smethod_0(-435369722) + subKeyNames[j]);
				lstOpenedOrders2.Add(fXOrder2);
			}
		}
	}

	private void method_15(string string_12)
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			lstInstruments[i].SaveToRegistry(string_12 + Class439.smethod_0(-435412838) + i);
		}
	}

	private void method_16(string string_12)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_12 + Class439.smethod_0(-435412809));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				TLockInstrument tLockInstrument = new TLockInstrument();
				tLockInstrument.LoadFromRegistry(string_12 + Class439.smethod_0(-435412880) + subKeyNames[i]);
				lstInstruments.Add(tLockInstrument);
			}
			lstInstruments.Sort(Class628.class628_0.method_2);
		}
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

	public List<FXOrder> GetOpenedOrdersByInstrument(TLockInstrument instr)
	{
		List<FXOrder> list = new List<FXOrder>();
		string tradingNameForInstrument = GetTradingNameForInstrument(instr, suffix1, MappingList1, useSlash1);
		string tradingNameForInstrument2 = GetTradingNameForInstrument(instr, suffix2, MappingList2, useSlash2);
		try
		{
			for (int i = 0; i < lstOpenedOrders1.Count; i++)
			{
				if (GClass86.smethod_2(lstOpenedOrders1[i].Comment, instr.Comment) && lstOpenedOrders1[i].Symbol == tradingNameForInstrument)
				{
					list.Add(lstOpenedOrders1[i]);
				}
			}
			for (int j = 0; j < lstOpenedOrders2.Count; j++)
			{
				if (GClass86.smethod_2(lstOpenedOrders2[j].Comment, instr.Comment) && lstOpenedOrders2[j].Symbol == tradingNameForInstrument2)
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
			return Class439.smethod_0(-435369758);
		}
		double totalEquity = GetTotalEquity();
		if (SlowSession1 != null && SlowSession2 != null && SlowSession1.QuotesSession != null && SlowSession2.QuotesSession != null)
		{
			return (100.0 * (SlowSession1.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435369730) + (100.0 * (SlowSession2.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435369782);
		}
		return Class439.smethod_0(-435369789);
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
		new Thread(method_19).Start();
	}

	public double getCurrentPnL()
	{
		double num = PnL;
		try
		{
			if (lstOpenedOrders1.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders1).Sum((Func<FXOrder, double>)Class628.class628_0.method_3);
			}
			if (lstOpenedOrders2.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders2).Sum((Func<FXOrder, double>)Class628.class628_0.method_4);
			}
		}
		catch
		{
		}
		return num;
	}

	public double getRandomLot()
	{
		int minValue = (int)(minRandomLot * 100.0);
		int maxValue = (int)(maxRandomLot * 100.0);
		return Math.Round((double)random_0.Next(minValue, maxValue) / 100.0 / stepRandomLot) * stepRandomLot;
	}

	private void method_17()
	{
		method_0(cancellationTokenSource_0.Token);
	}

	private void method_18()
	{
		GClass30.smethod_12(label, ActivityLog, string.Empty, bool_0: true);
	}

	private void method_19()
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			string tradingNameForInstrument = GetTradingNameForInstrument(lstInstruments[i], suffix1, MappingList1, useSlash1);
			string tradingNameForInstrument2 = GetTradingNameForInstrument(lstInstruments[i], suffix2, MappingList2, useSlash2);
			int num = 0;
			for (int j = 0; j < lstOpenedOrders1.Count; j++)
			{
				if (GClass86.smethod_2(lstOpenedOrders1[j].Comment, lstInstruments[i].Comment) && lstOpenedOrders1[j].Symbol == tradingNameForInstrument)
				{
					num++;
				}
			}
			for (int k = 0; k < lstOpenedOrders2.Count; k++)
			{
				if (GClass86.smethod_2(lstOpenedOrders2[k].Comment, lstInstruments[i].Comment) && lstOpenedOrders2[k].Symbol == tradingNameForInstrument2)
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
