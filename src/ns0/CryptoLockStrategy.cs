using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using DAAS.Strategies;
using FXCommonObjects;
using Microsoft.Win32;

namespace ns0;

public partial class CryptoLockStrategy : GInterface3
{
	private sealed class Class686
	{
		public FXOrder fxorder_0;

		internal bool method_0(TLockInstrument tlockInstrument_0)
		{
			return tlockInstrument_0.tempId2 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class687
	{
		public CryptoLockStrategy cryptoLockStrategy_0;

		public int int_0;

		public Func<FXOrder, bool> func_0;

		public Func<FXOrder, bool> func_1;

		internal bool method_0(FXOrder fxorder_0)
		{
			return (DateTime.Now - fxorder_0.CreationDate).TotalSeconds > (double)cryptoLockStrategy_0.lstInstruments[int_0].MinTime;
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			return fxorder_0.PipsProfit(cryptoLockStrategy_0.lstInstruments[int_0].CurrBid1, cryptoLockStrategy_0.lstInstruments[int_0].CurrAsk1, Math.Pow(10.0, -cryptoLockStrategy_0.lstInstruments[int_0].Digits)) > (double)cryptoLockStrategy_0.lstInstruments[int_0].MinPips;
		}
	}

	private sealed class Class688
	{
		public FXOrder fxorder_0;

		public CryptoLockStrategy cryptoLockStrategy_0;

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

		internal bool method_10(TLockInstrument tlockInstrument_0)
		{
			return tlockInstrument_0.tempId1 == fxorder_0.ClientOrderId;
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

		internal bool method_17(TLockInstrument tlockInstrument_0)
		{
			return tlockInstrument_0.tempId2 == fxorder_0.ClientOrderId;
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

		internal bool method_22(FXOrder fxorder_1)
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
	}

	private sealed class Class689
	{
		public TLockInstrument tlockInstrument_0;
	}

	private sealed class Class690
	{
		public FXOrder fxorder_0;

		internal bool method_0(TLockInstrument tlockInstrument_0)
		{
			return tlockInstrument_0.tempId1 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class691
	{
		public FXOrder fxorder_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == fxorder_0.Symbol;
		}
	}

	[Serializable]
	private sealed class Class692
	{
		public static readonly Class692 class692_0 = new Class692();

		public static Comparison<TLockInstrument> comparison_0;

		public static Func<FXOrder, DateTime> func_0;

		public static Predicate<GClass47> predicate_0;

		public static Predicate<GClass47> predicate_1;

		public static Func<FXOrder, double> func_1;

		public static Func<FXOrder, double> func_2;

		internal int method_0(TLockInstrument tlockInstrument_0, TLockInstrument tlockInstrument_1)
		{
			return tlockInstrument_0.Name1.CompareTo(tlockInstrument_1.Name1);
		}

		internal DateTime method_1(FXOrder fxorder_0)
		{
			return fxorder_0.CreationDate;
		}

		internal bool method_2(GClass47 gclass47_0)
		{
			return gclass47_0.Name.Contains(Class439.smethod_0(-435412735));
		}

		internal bool method_3(GClass47 gclass47_0)
		{
			return gclass47_0.Name.Contains(Class439.smethod_0(-435412735));
		}

		internal double method_4(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}

		internal double method_5(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}
	}

	private sealed class Class693
	{
		public FXOrder fxorder_0;

		public FXOrder fxorder_1;

		public int int_0;

		public FXOrder fxorder_2;

		public CryptoLockStrategy cryptoLockStrategy_0;

		public FXSession fxsession_0;

		public int int_1;

		public TLockInstrument tlockInstrument_0;

		public List<FXOrder> list_0;

		internal void method_0()
		{
			fxorder_0.ClientOrderId = Class439.smethod_0(-435416498);
			fxorder_1.CloseOrderId = Class439.smethod_0(-435416498);
			Thread.Sleep(int_0);
			fxorder_2.StrategyId = cryptoLockStrategy_0.label;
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
				cryptoLockStrategy_0.WriteLog(Class439.smethod_0(-435367331));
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

	private sealed class Class694
	{
		public TLockInstrument tlockInstrument_0;

		public CryptoLockStrategy cryptoLockStrategy_0;

		internal void method_0()
		{
			cryptoLockStrategy_0.OpenInitialLock(tlockInstrument_0, background: true);
		}
	}

	private sealed class Class695
	{
		public string string_0;

		public string string_1;

		public string string_2;

		public ordSide ordSide_0;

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

		internal bool method_2(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == string_1 && fxorder_0.Symbol == string_0)
			{
				return fxorder_0.Side != ordSide_0;
			}
			return false;
		}
	}

	private sealed class Class696
	{
		public FXOrder fxorder_0;

		public bool bool_0;

		public string string_0;

		public List<string> list_0;

		public bool bool_1;

		public Class688 class688_0;

		internal bool method_0(TLockInstrument tlockInstrument_0)
		{
			if (tlockInstrument_0.Comment == fxorder_0.Comment)
			{
				return fxorder_0.Symbol == class688_0.cryptoLockStrategy_0.GetNameForInstrument(bool_0 ? tlockInstrument_0.Name1 : tlockInstrument_0.Name2, string_0, list_0, bool_1);
			}
			return false;
		}
	}

	private sealed class Class697
	{
		public FXOrder fxorder_0;

		public string string_0;

		public Class689 class689_0;

		internal bool method_0(FXOrder fxorder_1)
		{
			if (fxorder_1.Comment == class689_0.tlockInstrument_0.Comment && fxorder_1.Symbol == string_0)
			{
				return fxorder_1.Side == fxorder_0.Side;
			}
			return false;
		}
	}

	private sealed class Class698
	{
		public FXOrder fxorder_0;

		public int int_0;

		public FXOrder fxorder_1;

		public CryptoLockStrategy cryptoLockStrategy_0;

		public FXSession fxsession_0;

		public int int_1;

		public TLockInstrument tlockInstrument_0;

		public List<FXOrder> list_0;

		internal void method_0()
		{
			fxorder_0.ClientOrderId = Class439.smethod_0(-435416498);
			Thread.Sleep(int_0);
			fxorder_1.StrategyId = cryptoLockStrategy_0.label;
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
				cryptoLockStrategy_0.WriteLog(Class439.smethod_0(-435367331));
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

	private int int_0;

	private List<PendingAlert> list_0;

	private bool bool_0;

	private bool bool_1 = true;

	private string string_0 = string.Empty;

	private StrategyStatus strategyStatus_0 = StrategyStatus.Stopped;

	private StrategyType strategyType_0 = StrategyType.CryptoLock;

	private int int_1;

	private int int_2;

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

	private int int_3;

	private int int_4;

	public FXSession FastSession;

	public FXSession SlowSession1;

	public FXSession SlowSession2;

	private List<TLockInstrument> list_1 = new List<TLockInstrument>();

	private List<FXOrder> list_2 = new List<FXOrder>();

	private List<FXOrder> list_3 = new List<FXOrder>();

	public List<FXOrder> lstOrdersSent1;

	public List<FXOrder> lstHistoryOrders1;

	public List<FXOrder> lstOrdersSent2;

	public List<FXOrder> lstHistoryOrders2;

	private readonly List<string> list_4;

	public List<string> MappingList1;

	public List<string> MappingList2;

	private string string_4 = string.Empty;

	private string string_5 = string.Empty;

	private string string_6 = string.Empty;

	private string string_7 = string.Empty;

	private bool bool_12;

	private TimeSpan timeSpan_0 = TimeSpan.Zero;

	private TimeSpan timeSpan_1 = TimeSpan.Zero;

	private int int_5;

	private int int_6;

	private int int_7;

	private int int_8 = 2;

	private int int_9 = 60;

	private int int_10;

	private bool bool_13;

	private int int_11 = 2;

	private int int_12 = 60;

	private int int_13;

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

	private int int_14 = 3;

	private int int_15 = 3;

	private int int_16 = 3;

	private bool bool_25;

	private int int_17 = 180;

	private int int_18 = 5;

	private int int_19 = 5;

	private int int_20;

	private int int_21;

	private bool bool_26;

	private double double_0;

	private int int_22;

	private int int_23;

	private int int_24;

	private bool bool_27;

	private bool bool_28;

	private int int_25;

	private bool bool_29;

	private int int_26;

	private bool bool_30;

	private int int_27;

	private bool bool_31;

	private int int_28;

	private bool bool_32;

	private int int_29;

	private bool bool_33;

	private int int_30;

	private int int_31;

	private bool bool_34;

	private double double_1;

	private double double_2;

	private double double_3;

	private bool bool_35;

	private int int_32 = 1;

	private double double_4;

	private bool bool_36;

	private string string_12 = Class439.smethod_0(-435369017);

	private double double_5;

	private double double_6;

	private double double_7;

	private bool bool_37;

	public bool NewOrder;

	public DateTime OrderSentTime;

	private int int_33;

	private GForm25 gform25_0;

	private object object_0 = new object();

	public DateTime orderLastSentTime1 = DateTime.MinValue;

	public DateTime orderLastSentTime2 = DateTime.MinValue;

	public bool CloseAll;

	private System.Timers.Timer timer_0;

	public bool useSlash1;

	public bool useSlash2;

	private int int_34;

	private int int_35;

	private int int_36;

	private int int_37;

	private Random random_0 = new Random(Environment.TickCount);

	private ConnectionStatus connectionStatus_0;

	private ConnectionStatus connectionStatus_1;

	private CancellationTokenSource cancellationTokenSource_0 = new CancellationTokenSource();

	private ConcurrentQueue<GClass77> concurrentQueue_0;

	public DateTime lastAIStatusRequestTime = DateTime.MinValue;

	public int id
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
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	public int NewsAction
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
			return int_3;
		}
		[CompilerGenerated]
		set
		{
			int_3 = value;
		}
	}

	public int TPDelay2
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

	public List<TLockInstrument> lstInstruments
	{
		[CompilerGenerated]
		get
		{
			return list_1;
		}
		[CompilerGenerated]
		set
		{
			list_1 = value;
		}
	}

	public List<FXOrder> lstOpenedOrders1
	{
		[CompilerGenerated]
		get
		{
			return list_2;
		}
		[CompilerGenerated]
		set
		{
			list_2 = value;
		}
	}

	public List<FXOrder> lstOpenedOrders2
	{
		[CompilerGenerated]
		get
		{
			return list_3;
		}
		[CompilerGenerated]
		set
		{
			list_3 = value;
		}
	}

	public List<string> ActivityLog
	{
		[CompilerGenerated]
		get
		{
			return list_4;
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
			return int_5;
		}
		[CompilerGenerated]
		set
		{
			int_5 = value;
		}
	}

	public int MinTimeUnhedged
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

	public int TradePause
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

	public int OffsetCalcPeriod1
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

	public int OffsetCalcInterval1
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

	public int OffsetCalcMinticks1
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
			return int_11;
		}
		[CompilerGenerated]
		set
		{
			int_11 = value;
		}
	}

	public int OffsetCalcInterval2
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

	public int OffsetCalcMinticks2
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
			return int_14;
		}
		[CompilerGenerated]
		set
		{
			int_14 = value;
		}
	}

	public int PauseBtwOpenLocks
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

	public int PauseBtwArbOrders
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
			return int_17;
		}
		[CompilerGenerated]
		set
		{
			int_17 = value;
		}
	}

	public int MaxLockAttempts1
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

	public int MaxLockAttempts2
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

	public int MaxDelay1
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

	public int MaxDelay2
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
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public int MaxEquityLossPercent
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

	public int MaxEquityLossValue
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

	public int EquityLowBarrrier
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
			return int_25;
		}
		[CompilerGenerated]
		set
		{
			int_25 = value;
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
			return int_26;
		}
		[CompilerGenerated]
		set
		{
			int_26 = value;
		}
	}

	public bool sendSlippageAlerts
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

	public int maxSlippage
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

	public bool checkMaxExecutionTime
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

	public int ExecutionTimeStop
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

	public bool checkMaxSlippage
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

	public int SlippageStop
	{
		[CompilerGenerated]
		get
		{
			return int_29;
		}
		[CompilerGenerated]
		set
		{
			int_29 = value;
		}
	}

	public bool randomTimeCorrection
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

	public int randomTimeCorrectionFrom
	{
		[CompilerGenerated]
		get
		{
			return int_30;
		}
		[CompilerGenerated]
		set
		{
			int_30 = value;
		}
	}

	public int randomTimeCorrectionTo
	{
		[CompilerGenerated]
		get
		{
			return int_31;
		}
		[CompilerGenerated]
		set
		{
			int_31 = value;
		}
	}

	public bool randomLots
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

	public double minRandomLot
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

	public double maxRandomLot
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

	public double stepRandomLot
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

	public bool DisableTradingAfterDisconnect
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

	public int MaxOrdersOnInstrument
	{
		[CompilerGenerated]
		get
		{
			return int_32;
		}
		[CompilerGenerated]
		set
		{
			int_32 = value;
		}
	}

	public double PnL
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

	public bool equityManagerEnabled
	{
		[CompilerGenerated]
		get
		{
			return bool_36;
		}
		[CompilerGenerated]
		set
		{
			bool_36 = value;
		}
	}

	public string equityManagerUnits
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

	public double maxProfit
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

	public double maxLoss
	{
		[CompilerGenerated]
		get
		{
			return double_6;
		}
		[CompilerGenerated]
		set
		{
			double_6 = value;
		}
	}

	public double initialEquity
	{
		[CompilerGenerated]
		get
		{
			return double_7;
		}
		[CompilerGenerated]
		set
		{
			double_7 = value;
		}
	}

	public bool isBacktesting
	{
		[CompilerGenerated]
		get
		{
			return bool_37;
		}
		[CompilerGenerated]
		set
		{
			bool_37 = value;
		}
	}

	public CryptoLockStrategy()
	{
		id = 0;
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		lstInstruments = new List<TLockInstrument>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		list_4 = new List<string>();
		label = Class439.smethod_0(-435366463) + Guid.NewGuid().ToString();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		TimeSpan timeSpan = DateTime.Now - DateTime.UtcNow;
		CloseTime = new TimeSpan(0, 20, 30, 0) + timeSpan;
	}

	public CryptoLockStrategy(List<PendingAlert> _pendingAlerts)
	{
		id = 0;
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
		list_4 = new List<string>();
		label = Class439.smethod_0(-435366463) + Guid.NewGuid().ToString();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		TimeSpan timeSpan = DateTime.Now - DateTime.UtcNow;
		CloseTime = new TimeSpan(0, 20, 30, 0) + timeSpan;
	}

	public CryptoLockStrategy(CryptoLockStrategy srcStrategy)
	{
		PropertyInfo[] properties = typeof(CryptoLockStrategy).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (!(propertyInfo.SetMethod == null) && (!propertyInfo.PropertyType.IsGenericType || !(propertyInfo.PropertyType.GetGenericTypeDefinition() == typeof(List<>))))
			{
				object value = propertyInfo.GetValue(srcStrategy);
				propertyInfo.SetValue(this, value);
			}
		}
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		lstInstruments = new List<TLockInstrument>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		list_4 = new List<string>();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		status = StrategyStatus.Stopped;
		id = 0;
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
		if (gform25_0 == null)
		{
			gform25_0 = new GForm25(this, Permissions, SessionsList, pGlobalTranslater);
			gform25_0.FormClosed += gform25_0_FormClosed;
			gform25_0.Show();
			return;
		}
		if (gform25_0.WindowState == FormWindowState.Minimized)
		{
			gform25_0.WindowState = FormWindowState.Normal;
		}
		gform25_0.BringToFront();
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
			randomLots = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435312909), Class439.smethod_0(-435404847)).ToString());
			minRandomLot = double.Parse(registryKey.GetValue(Class439.smethod_0(-435312960), Class439.smethod_0(-435408758)).ToString());
			maxRandomLot = double.Parse(registryKey.GetValue(Class439.smethod_0(-435312937), Class439.smethod_0(-435408758)).ToString());
			stepRandomLot = double.Parse(registryKey.GetValue(Class439.smethod_0(-435312966), Class439.smethod_0(-435408758)).ToString());
			DisableTradingAfterDisconnect = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435313010), Class439.smethod_0(-435404847)).ToString());
			MaxOrdersOnInstrument = int.Parse(registryKey.GetValue(Class439.smethod_0(-435294426), Class439.smethod_0(-435416498)).ToString());
			PnL = double.Parse(registryKey.GetValue(Class439.smethod_0(-435365851), Class439.smethod_0(-435408758)).ToString());
			method_1(Key);
			method_3(Key);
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
			registryKey.SetValue(Class439.smethod_0(-435312909), randomLots);
			registryKey.SetValue(Class439.smethod_0(-435312960), minRandomLot);
			registryKey.SetValue(Class439.smethod_0(-435312937), maxRandomLot);
			registryKey.SetValue(Class439.smethod_0(-435312966), stepRandomLot);
			registryKey.SetValue(Class439.smethod_0(-435313010), DisableTradingAfterDisconnect);
			registryKey.SetValue(Class439.smethod_0(-435294426), MaxOrdersOnInstrument);
			registryKey.SetValue(Class439.smethod_0(-435365851), PnL);
			method_0(Key);
			method_2(Key);
			GClass30.smethod_12(label, ActivityLog, Class439.smethod_0(-435360175), bool_0: false);
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435365076) + ex.Message);
		}
	}

	private void method_0(string string_13)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_13 + Class439.smethod_0(-435369556), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			WriteLog(Class439.smethod_0(-435369537) + string_13 + Class439.smethod_0(-435369556));
			return;
		}
		try
		{
			currentUser.DeleteSubKeyTree(string_13 + Class439.smethod_0(-435369583), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			WriteLog(Class439.smethod_0(-435369537) + string_13 + Class439.smethod_0(-435369583));
			return;
		}
		for (int i = 0; i < lstOpenedOrders1.Count; i++)
		{
			try
			{
				lstOpenedOrders1[i].WriteToRegistry(string_13 + Class439.smethod_0(-435369632) + i);
			}
			catch (Exception)
			{
				WriteLog(Class439.smethod_0(-435369654) + string_13 + Class439.smethod_0(-435369632) + i);
				return;
			}
		}
		for (int j = 0; j < lstOpenedOrders2.Count; j++)
		{
			try
			{
				lstOpenedOrders2[j].WriteToRegistry(string_13 + Class439.smethod_0(-435369684) + j);
			}
			catch (Exception)
			{
				WriteLog(Class439.smethod_0(-435369654) + string_13 + Class439.smethod_0(-435369684) + j);
				break;
			}
		}
	}

	private void method_1(string string_13)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.OpenSubKey(string_13 + Class439.smethod_0(-435369556));
		if (registryKey == null)
		{
			return;
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		for (int i = 0; i < subKeyNames.Count(); i++)
		{
			FXOrder fXOrder = new FXOrder();
			fXOrder.LoadFromRegistry(string_13 + Class439.smethod_0(-435369674) + subKeyNames[i]);
			fXOrder.ClientOrderId = string.Empty;
			lstOpenedOrders1.Add(fXOrder);
		}
		registryKey = currentUser.OpenSubKey(string_13 + Class439.smethod_0(-435369583));
		if (registryKey != null)
		{
			subKeyNames = registryKey.GetSubKeyNames();
			for (int j = 0; j < subKeyNames.Count(); j++)
			{
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.LoadFromRegistry(string_13 + Class439.smethod_0(-435369722) + subKeyNames[j]);
				lstOpenedOrders2.Add(fXOrder2);
			}
		}
	}

	private void method_2(string string_13)
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			lstInstruments[i].SaveToRegistry(string_13 + Class439.smethod_0(-435412838) + i);
		}
	}

	private void method_3(string string_13)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_13 + Class439.smethod_0(-435412809));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				TLockInstrument tLockInstrument = new TLockInstrument();
				tLockInstrument.LoadFromRegistry(string_13 + Class439.smethod_0(-435412880) + subKeyNames[i]);
				lstInstruments.Add(tLockInstrument);
			}
			lstInstruments.Sort(Class692.class692_0.method_0);
		}
	}

	private void gform25_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform25_0 = null;
	}

	public bool ProcessOrder(FXSession session, FXOrder order)
	{
		Class688 @class = new Class688();
		@class.fxorder_0 = order;
		@class.cryptoLockStrategy_0 = this;
		if (session != SlowSession1 && session != SlowSession2)
		{
			return false;
		}
		try
		{
			Class696 class2 = new Class696();
			class2.class688_0 = @class;
			FXOrder fXOrder = null;
			class2.fxorder_0 = null;
			FXOrder fXOrder2 = null;
			FXOrder fXOrder3 = null;
			TLockInstrument tLockInstrument = null;
			List<FXOrder> list = null;
			List<FXOrder> list2 = null;
			List<FXOrder> list3 = null;
			List<FXOrder> list4 = null;
			class2.bool_0 = false;
			bool flag = false;
			if (session == SlowSession1)
			{
				class2.bool_0 = true;
			}
			if (session == SlowSession2)
			{
				flag = true;
			}
			if (SlowSession1 == SlowSession2)
			{
				if (class2.class688_0.fxorder_0.ClientOrderId != string.Empty)
				{
					class2.bool_0 = lstOrdersSent1.Count > 0 && lstOrdersSent1.Exists(class2.class688_0.method_0);
					flag = lstOrdersSent2.Count > 0 && lstOrdersSent2.Exists(class2.class688_0.method_1);
				}
				if (class2.class688_0.fxorder_0.APIclientId != string.Empty)
				{
					class2.bool_0 = lstOpenedOrders1.Count > 0 && lstOpenedOrders1.Exists(class2.class688_0.method_2);
					flag = lstOpenedOrders2.Count > 0 && lstOpenedOrders2.Exists(class2.class688_0.method_3);
				}
			}
			if (!class2.bool_0 && !flag)
			{
				class2.bool_0 = lstOpenedOrders1.Count > 0 && lstOpenedOrders1.Exists(class2.class688_0.method_4);
				flag = lstOpenedOrders2.Count > 0 && lstOpenedOrders2.Exists(class2.class688_0.method_5);
				if (class2.bool_0)
				{
					class2.fxorder_0 = lstOpenedOrders1.FirstOrDefault(class2.class688_0.method_6);
					list = lstOpenedOrders1;
					list2 = lstOpenedOrders2;
					list3 = lstHistoryOrders1;
					list4 = lstHistoryOrders2;
				}
				if (flag)
				{
					class2.fxorder_0 = lstOpenedOrders2.FirstOrDefault(class2.class688_0.method_7);
					list = lstOpenedOrders2;
					list2 = lstOpenedOrders1;
					list3 = lstHistoryOrders2;
					list4 = lstHistoryOrders1;
				}
			}
			else if (class2.bool_0)
			{
				if (class2.class688_0.fxorder_0.ClientOrderId != string.Empty)
				{
					fXOrder = lstOrdersSent1.FirstOrDefault(class2.class688_0.method_8);
					if (fXOrder != null && class2.class688_0.fxorder_0.Symbol == string.Empty)
					{
						class2.class688_0.fxorder_0.Symbol = fXOrder.Symbol;
					}
					fXOrder2 = lstOpenedOrders2.FirstOrDefault(class2.class688_0.method_9);
					tLockInstrument = lstInstruments.FirstOrDefault(class2.class688_0.method_10);
					if (fXOrder2 == null)
					{
						class2.fxorder_0 = lstOpenedOrders1.FirstOrDefault(class2.class688_0.method_11);
					}
					else
					{
						class2.fxorder_0 = lstOpenedOrders1.FirstOrDefault(class2.class688_0.method_12);
					}
				}
				if (class2.class688_0.fxorder_0.APIclientId != string.Empty)
				{
					fXOrder3 = lstOpenedOrders1.FirstOrDefault(class2.class688_0.method_13);
				}
				if (class2.fxorder_0 == null)
				{
					class2.fxorder_0 = lstOpenedOrders1.FirstOrDefault(class2.class688_0.method_14);
				}
				list = lstOpenedOrders1;
				list2 = lstOpenedOrders2;
				list3 = lstHistoryOrders1;
				list4 = lstHistoryOrders2;
			}
			else if (flag)
			{
				if (class2.class688_0.fxorder_0.ClientOrderId != string.Empty)
				{
					fXOrder = lstOrdersSent2.FirstOrDefault(class2.class688_0.method_15);
					if (fXOrder != null && class2.class688_0.fxorder_0.Symbol == string.Empty)
					{
						class2.class688_0.fxorder_0.Symbol = fXOrder.Symbol;
					}
					fXOrder2 = lstOpenedOrders1.FirstOrDefault(class2.class688_0.method_16);
					tLockInstrument = lstInstruments.FirstOrDefault(class2.class688_0.method_17);
					if (fXOrder2 == null)
					{
						class2.fxorder_0 = lstOpenedOrders2.FirstOrDefault(class2.class688_0.method_18);
					}
					else
					{
						class2.fxorder_0 = lstOpenedOrders2.FirstOrDefault(class2.class688_0.method_19);
					}
				}
				if (class2.class688_0.fxorder_0.APIclientId != string.Empty)
				{
					fXOrder3 = lstOpenedOrders2.FirstOrDefault(class2.class688_0.method_20);
				}
				if (class2.fxorder_0 == null)
				{
					class2.fxorder_0 = lstOpenedOrders2.FirstOrDefault(class2.class688_0.method_21);
				}
				list = lstOpenedOrders2;
				list2 = lstOpenedOrders1;
				list3 = lstHistoryOrders2;
				list4 = lstHistoryOrders1;
			}
			if (class2.class688_0.fxorder_0.Status == ordStatus.FILLED && list3 != null && list3.Exists(class2.class688_0.method_22))
			{
				return false;
			}
			if (class2.fxorder_0 != null && class2.class688_0.fxorder_0.Status == ordStatus.FILLED && (class2.class688_0.fxorder_0.PositionId == Class439.smethod_0(-435402251) || class2.class688_0.fxorder_0.PositionId == Class439.smethod_0(-435294462)))
			{
				string text = (class2.bool_0 ? SlowSession1.SessionName : SlowSession2.SessionName);
				WriteLog(Class439.smethod_0(-435373624) + text + Class439.smethod_0(-435365097) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435294437) + class2.class688_0.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649)));
				list = (class2.bool_0 ? lstOpenedOrders1 : lstOpenedOrders2);
				list3 = (class2.bool_0 ? lstHistoryOrders1 : lstHistoryOrders2);
				try
				{
					lock (list3)
					{
						list3.Add(class2.fxorder_0);
					}
				}
				catch
				{
				}
				try
				{
					lock (list)
					{
						list.Remove(class2.fxorder_0);
					}
				}
				catch
				{
				}
				return true;
			}
			if (class2.class688_0.fxorder_0.Status == ordStatus.MODIFIED && fXOrder3 != null)
			{
				fXOrder3.APIclientId = string.Empty;
				fXOrder3.RealStopLoss = class2.class688_0.fxorder_0.StopPrice;
				fXOrder3.RealTakeProfit = class2.class688_0.fxorder_0.LimitPrice;
				WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder3.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder3.Symbol + Class439.smethod_0(-435365148) + class2.class688_0.fxorder_0.StopPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365179) + class2.class688_0.fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365163));
				return true;
			}
			if (class2.class688_0.fxorder_0.Status == ordStatus.MODIFIED && class2.fxorder_0 != null)
			{
				class2.fxorder_0.StopPrice = class2.class688_0.fxorder_0.StopPrice;
				WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435365192) + class2.class688_0.fxorder_0.StopPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365163));
				return true;
			}
			if (class2.class688_0.fxorder_0.Status == ordStatus.CLOSED_BY_SL && class2.fxorder_0 != null)
			{
				if (class2.fxorder_0.IsVirtual)
				{
					return true;
				}
				if (class2.bool_0 && !CloseWithSL1)
				{
					WriteLog(Class439.smethod_0(-435386702) + class2.class688_0.fxorder_0.ToString() + Class439.smethod_0(-435313054));
					list.Remove(class2.fxorder_0);
					return true;
				}
				if (flag && !CloseWithSL2)
				{
					WriteLog(Class439.smethod_0(-435386702) + class2.class688_0.fxorder_0.ToString() + Class439.smethod_0(-435313054));
					list.Remove(class2.fxorder_0);
					return true;
				}
				class2.string_0 = (class2.bool_0 ? suffix1 : suffix2);
				class2.list_0 = (class2.bool_0 ? MappingList1 : MappingList2);
				class2.bool_1 = (class2.bool_0 ? useSlash1 : useSlash2);
				if (!class2.bool_0)
				{
					_ = tLockInstrument.Name2;
				}
				else
				{
					_ = tLockInstrument.Name1;
				}
				tLockInstrument = lstInstruments.FirstOrDefault(class2.method_0);
				if (tLockInstrument == null)
				{
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435294479));
					return true;
				}
				if (class2.class688_0.fxorder_0.Profit != 0.0)
				{
					PnL += class2.class688_0.fxorder_0.Profit + class2.class688_0.fxorder_0.Comission;
					class2.fxorder_0.Profit = class2.class688_0.fxorder_0.Profit;
				}
				else
				{
					class2.fxorder_0.smethod_5(session, 1.0);
					class2.fxorder_0.smethod_6(session, class2.bool_0 ? tLockInstrument.Comission1 : tLockInstrument.Comission2);
					PnL += class2.fxorder_0.Profit;
				}
				tLockInstrument.tempId1 = string.Empty;
				tLockInstrument.tempId2 = string.Empty;
				class2.fxorder_0.ClientOrderId = string.Empty;
				class2.fxorder_0.Manual = false;
				FXOrder fXOrder4 = new FXOrder(class2.fxorder_0);
				fXOrder4.FillPrice = class2.class688_0.fxorder_0.FillPrice;
				fXOrder4.Side = ((class2.fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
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
				list.Remove(class2.fxorder_0);
				list.Add(fXOrder4);
				NewOrder = true;
				return true;
			}
			if (fXOrder == null)
			{
				return false;
			}
			if (class2.class688_0.fxorder_0.Status == ordStatus.OPENED || class2.class688_0.fxorder_0.Status == ordStatus.PENDING || class2.class688_0.fxorder_0.Status == ordStatus.PENDING_CLOSE)
			{
				return true;
			}
			if (class2.class688_0.fxorder_0.Status == ordStatus.PARTIALY_FILLED)
			{
				WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + class2.class688_0.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.class688_0.fxorder_0.Symbol + Class439.smethod_0(-435365224) + class2.class688_0.fxorder_0.FilledQty.ToString(Class439.smethod_0(-435394372)) + Class439.smethod_0(-435365280) + class2.class688_0.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649)));
				return true;
			}
			if (class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435375533)) || class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435410300)) || class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435313076)))
			{
				WriteLog(Class439.smethod_0(-435294536));
				CloseAllPositions();
				enabled = false;
			}
			if (tLockInstrument != null)
			{
				if (class2.bool_0)
				{
					tLockInstrument.ProcessingOrder1 = false;
					tLockInstrument.tempId1 = string.Empty;
				}
				else
				{
					tLockInstrument.ProcessingOrder2 = false;
					tLockInstrument.tempId2 = string.Empty;
				}
				if (class2.bool_0 && class2.class688_0.fxorder_0.Status == ordStatus.FILLED)
				{
					int_34 = 0;
				}
				if (flag && class2.class688_0.fxorder_0.Status == ordStatus.FILLED)
				{
					int_35 = 0;
				}
			}
			if (tLockInstrument != null && class2.fxorder_0 != null && class2.fxorder_0.Manual)
			{
				if ((class2.class688_0.fxorder_0.Status == ordStatus.CANCELED || class2.class688_0.fxorder_0.Status == ordStatus.REJECTED) && class2.class688_0.fxorder_0.FilledQty == 0.0)
				{
					if (!class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
					{
						errorCounter++;
					}
					class2.fxorder_0.ClientOrderId = string.Empty;
					class2.fxorder_0.CloseOrderId = string.Empty;
					class2.fxorder_0.Manual = false;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + class2.class688_0.fxorder_0.ToString() + Class439.smethod_0(-435364367) + class2.class688_0.fxorder_0.Comment);
					if (class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435410300)) || class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435364397)))
					{
						WriteLog(Class439.smethod_0(-435364433));
						enabled = false;
					}
					return true;
				}
				if (class2.class688_0.fxorder_0.Status == ordStatus.FILLED)
				{
					errorCounter = 0;
					int executionTimeClose = (int)(DateTime.Now - class2.fxorder_0.TimeSent).TotalMilliseconds;
					class2.fxorder_0.ExecutionTimeClose = executionTimeClose;
					if (sendExecutionTimeAlerts && class2.fxorder_0.ExecutionTimeClose >= maxExecutionTime)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), class2.fxorder_0.ExecutionTimeClose, maxExecutionTime)));
					}
					if (checkMaxExecutionTime && class2.fxorder_0.ExecutionTimeClose >= ExecutionTimeStop)
					{
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + string.Format(Class439.smethod_0(-435294677), class2.fxorder_0.ExecutionTimeClose, ExecutionTimeStop));
						enabled = false;
					}
					class2.fxorder_0.ClosePrice = class2.class688_0.fxorder_0.FillPrice;
					class2.fxorder_0.CloseDate = DateTime.Now;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435312187) + class2.class688_0.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435364624) + class2.fxorder_0.ExecutionTimeClose + Class439.smethod_0(-435364642));
					if (class2.class688_0.fxorder_0.Profit != 0.0)
					{
						PnL += class2.class688_0.fxorder_0.Profit + class2.class688_0.fxorder_0.Comission;
						class2.fxorder_0.Profit = class2.class688_0.fxorder_0.Profit;
					}
					else
					{
						class2.fxorder_0.smethod_5(session, 1.0);
						class2.fxorder_0.smethod_6(session, class2.bool_0 ? tLockInstrument.Comission1 : tLockInstrument.Comission2);
						PnL += class2.fxorder_0.Profit;
					}
					try
					{
						lock (list3)
						{
							list3.Add(class2.fxorder_0);
						}
					}
					catch
					{
					}
					try
					{
						lock (list)
						{
							list.Remove(class2.fxorder_0);
						}
					}
					catch
					{
					}
					NewOrder = true;
					return true;
				}
			}
			if (tLockInstrument != null && class2.fxorder_0 == null && fXOrder != null && fXOrder.Manual)
			{
				if (class2.class688_0.fxorder_0.Status == ordStatus.CANCELED || class2.class688_0.fxorder_0.Status == ordStatus.REJECTED)
				{
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + class2.class688_0.fxorder_0.ToString() + Class439.smethod_0(-435364367) + class2.class688_0.fxorder_0.Comment);
					return true;
				}
				if (class2.class688_0.fxorder_0.Status == ordStatus.FILLED)
				{
					errorCounter = 0;
					int num2 = 0;
					int num3 = 0;
					if (fXOrder != null)
					{
						num3 = ((class2.class688_0.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - class2.class688_0.fxorder_0.FillPrice) / Math.Pow(10.0, -tLockInstrument.Digits))) : ((int)((class2.class688_0.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tLockInstrument.Digits))));
						num2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
						if (sendExecutionTimeAlerts && num2 >= maxExecutionTime)
						{
							pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), num2, maxExecutionTime)));
						}
						if (sendSlippageAlerts && num3 >= maxSlippage)
						{
							pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435301913), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435301944), num3, maxSlippage)));
						}
						if (checkMaxExecutionTime && num2 >= ExecutionTimeStop)
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + string.Format(Class439.smethod_0(-435294677), num2, ExecutionTimeStop));
							enabled = false;
						}
						if (checkMaxSlippage && num3 >= SlippageStop)
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + string.Format(Class439.smethod_0(-435301954), num3, SlippageStop));
							enabled = false;
						}
					}
					class2.class688_0.fxorder_0.SlippageOpen = num3;
					class2.class688_0.fxorder_0.ExecutionTimeOpen = num2;
					class2.class688_0.fxorder_0.Comment = tLockInstrument.Comment;
					class2.class688_0.fxorder_0.LockOrderId = Class439.smethod_0(-435364651);
					if (class2.class688_0.fxorder_0.FilledQty > 0.0)
					{
						class2.class688_0.fxorder_0.Volume = class2.class688_0.fxorder_0.FilledQty;
					}
					list.Add(class2.class688_0.fxorder_0);
					class2.class688_0.fxorder_0.ClientOrderId = string.Empty;
					if (randomTimeCorrection)
					{
						class2.class688_0.fxorder_0.int_10 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
					}
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + class2.class688_0.fxorder_0.ToString() + Class439.smethod_0(-435373624) + class2.class688_0.fxorder_0.Symbol + Class439.smethod_0(-435364698) + class2.class688_0.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + num3 + Class439.smethod_0(-435364789));
					method_10(session, class2.class688_0.fxorder_0, tLockInstrument);
					tLockInstrument.lotsGenerated = false;
					return true;
				}
			}
			if (tLockInstrument != null)
			{
				if ((class2.class688_0.fxorder_0.Status == ordStatus.CANCELED || class2.class688_0.fxorder_0.Status == ordStatus.REJECTED) && class2.class688_0.fxorder_0.FilledQty == 0.0)
				{
					if (!class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
					{
						errorCounter++;
					}
					if (class2.fxorder_0 == null && fXOrder2 == null && fXOrder != null)
					{
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + class2.class688_0.fxorder_0.ToString() + Class439.smethod_0(-435364367) + class2.class688_0.fxorder_0.Comment);
					}
					if (class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435410300)) || class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435364397)))
					{
						WriteLog(Class439.smethod_0(-435364433));
						enabled = false;
					}
					if (class2.fxorder_0 != null)
					{
						if (!class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
						{
							class2.fxorder_0.errorCounter++;
						}
						class2.fxorder_0.ClientOrderId = string.Empty;
						class2.fxorder_0.CloseOrderId = string.Empty;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364800) + class2.fxorder_0.ExchangeOrderId + Class439.smethod_0(-435364367) + class2.class688_0.fxorder_0.Comment);
						if (class2.fxorder_0.Manual && class2.fxorder_0.errorCounter > 10)
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364800) + class2.fxorder_0.ExchangeOrderId + Class439.smethod_0(-435364784));
							list.Remove(class2.fxorder_0);
						}
						class2.fxorder_0.Manual = false;
					}
					if (fXOrder2 != null)
					{
						if (!class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !class2.class688_0.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
						{
							fXOrder2.errorCounter++;
						}
						fXOrder2.ClientOrderId = string.Empty;
						fXOrder2.CloseOrderId = string.Empty;
						fXOrder2.Manual = false;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + class2.class688_0.fxorder_0.ToString() + Class439.smethod_0(-435364367) + class2.class688_0.fxorder_0.Comment);
						if ((flag && MaxLockAttempts1 > 0 && fXOrder2.errorCounter >= MaxLockAttempts1) || (class2.bool_0 && MaxLockAttempts2 > 0 && fXOrder2.errorCounter >= MaxLockAttempts2))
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
				if (class2.class688_0.fxorder_0.Status == ordStatus.FILLED && fXOrder2 != null)
				{
					errorCounter = 0;
					int num4 = 0;
					int num5 = 0;
					if (fXOrder != null)
					{
						num5 = ((class2.class688_0.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - class2.class688_0.fxorder_0.FillPrice) / Math.Pow(10.0, -tLockInstrument.Digits))) : ((int)((class2.class688_0.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tLockInstrument.Digits))));
						num4 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
						if (sendExecutionTimeAlerts && num4 >= maxExecutionTime)
						{
							pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), num4, maxExecutionTime)));
						}
						if (sendSlippageAlerts && num5 >= maxSlippage)
						{
							pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435301913), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435301944), num5, maxSlippage)));
						}
						if (checkMaxExecutionTime && num4 >= ExecutionTimeStop)
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + string.Format(Class439.smethod_0(-435294677), num4, ExecutionTimeStop));
							enabled = false;
						}
						if (checkMaxSlippage && num5 >= SlippageStop)
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + string.Format(Class439.smethod_0(-435301954), num5, SlippageStop));
							enabled = false;
						}
					}
					if (class2.fxorder_0 != null)
					{
						class2.fxorder_0.SlippageClose = num5;
						class2.fxorder_0.ClosePrice = class2.class688_0.fxorder_0.FillPrice;
						class2.fxorder_0.CloseDate = DateTime.Now;
						class2.fxorder_0.Profit = class2.class688_0.fxorder_0.Profit;
						class2.fxorder_0.ExecutionTimeClose = num4;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435363879) + class2.class688_0.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + tLockInstrument.Digits) + Class439.smethod_0(-435363918) + num4 + Class439.smethod_0(-435363943) + num5 + Class439.smethod_0(-435364789));
						try
						{
							list.Remove(class2.fxorder_0);
						}
						catch (Exception)
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435302032) + class2.fxorder_0.ExchangeOrderId);
						}
						list3.Add(class2.fxorder_0);
						if (fXOrder2.IsVirtual)
						{
							fXOrder2.ClosePrice = class2.class688_0.fxorder_0.FillPrice;
							fXOrder2.smethod_5((session == SlowSession1) ? SlowSession2 : SlowSession1, 1.0);
							WriteLog(Class439.smethod_0(-435364012) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435364088) + fXOrder2.Profit.ToString(Class439.smethod_0(-435364124)));
							list2.Remove(fXOrder2);
							list4.Add(fXOrder2);
						}
					}
					else
					{
						tLockInstrument.lotsGenerated = false;
						class2.class688_0.fxorder_0.SlippageOpen = num5;
						class2.class688_0.fxorder_0.ExecutionTimeOpen = num4;
						class2.class688_0.fxorder_0.Comment = tLockInstrument.Comment;
						class2.class688_0.fxorder_0.LockOrderId = fXOrder2.ExchangeOrderId;
						if (class2.class688_0.fxorder_0.FilledQty > 0.0)
						{
							class2.class688_0.fxorder_0.Volume = class2.class688_0.fxorder_0.FilledQty;
						}
						if (randomTimeCorrection)
						{
							class2.class688_0.fxorder_0.int_10 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
						}
						list.Add(class2.class688_0.fxorder_0);
						class2.class688_0.fxorder_0.ClientOrderId = string.Empty;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + class2.class688_0.fxorder_0.ToString() + Class439.smethod_0(-435373624) + class2.class688_0.fxorder_0.Symbol + Class439.smethod_0(-435364109) + class2.class688_0.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + num5 + Class439.smethod_0(-435364789));
						method_10(session, class2.class688_0.fxorder_0, tLockInstrument);
						if (fXOrder2.IsVirtual)
						{
							fXOrder2.ClosePrice = class2.class688_0.fxorder_0.FillPrice;
							fXOrder2.smethod_5((session == SlowSession1) ? SlowSession2 : SlowSession1, 1.0);
							WriteLog(Class439.smethod_0(-435364012) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435364088) + fXOrder2.Profit.ToString(Class439.smethod_0(-435364124)));
							list2.Remove(fXOrder2);
						}
						else
						{
							fXOrder2.ClosePrice = class2.class688_0.fxorder_0.FillPrice;
							fXOrder2.smethod_5((session == SlowSession1) ? SlowSession2 : SlowSession1, 1.0);
							fXOrder2.ClosePrice = 0.0;
							fXOrder2.Profit = 0.0;
							fXOrder2.errorCounter = 0;
							fXOrder2.ClientOrderId = string.Empty;
							fXOrder2.Manual = false;
							fXOrder2.HiddenStopLoss = 0.0;
							fXOrder2.HiddenTakeProfit = 0.0;
							fXOrder2.LockOrderId = class2.class688_0.fxorder_0.ExchangeOrderId;
							WriteLog(Class439.smethod_0(-435364139) + fXOrder2.ExchangeOrderId + Class439.smethod_0(-435364185) + class2.class688_0.fxorder_0.ExchangeOrderId);
						}
						tLockInstrument.lotsGenerated = false;
					}
					NewOrder = true;
					return true;
				}
				if (class2.class688_0.fxorder_0.Status == ordStatus.FILLED && class2.fxorder_0 != null)
				{
					if (class2.fxorder_0.IsVirtual && type == StrategyType.LockCL3)
					{
						errorCounter = 0;
						int num6 = 0;
						if (fXOrder != null)
						{
							int executionTimeOpen = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
							class2.class688_0.fxorder_0.ExecutionTimeOpen = executionTimeOpen;
							num6 = ((class2.class688_0.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - class2.class688_0.fxorder_0.FillPrice) / Math.Pow(10.0, -tLockInstrument.Digits))) : ((int)((class2.class688_0.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tLockInstrument.Digits))));
							if (sendExecutionTimeAlerts && class2.class688_0.fxorder_0.ExecutionTimeOpen >= maxExecutionTime)
							{
								pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), class2.class688_0.fxorder_0.ExecutionTimeOpen, maxExecutionTime)));
							}
							if (sendSlippageAlerts && num6 >= maxSlippage)
							{
								pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435301913), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435301944), num6, maxSlippage)));
							}
							if (checkMaxExecutionTime && class2.class688_0.fxorder_0.ExecutionTimeOpen >= ExecutionTimeStop)
							{
								WriteLog(Class439.smethod_0(-435373624) + session.SessionName + string.Format(Class439.smethod_0(-435294677), class2.class688_0.fxorder_0.ExecutionTimeOpen, ExecutionTimeStop));
								enabled = false;
							}
							if (checkMaxSlippage && num6 >= SlippageStop)
							{
								WriteLog(Class439.smethod_0(-435373624) + session.SessionName + string.Format(Class439.smethod_0(-435301954), num6, SlippageStop));
								enabled = false;
							}
						}
						class2.class688_0.fxorder_0.SlippageOpen = num6;
						class2.class688_0.fxorder_0.Comment = tLockInstrument.Comment;
						if (class2.class688_0.fxorder_0.FilledQty > 0.0)
						{
							class2.class688_0.fxorder_0.Volume = class2.class688_0.fxorder_0.FilledQty;
						}
						class2.fxorder_0.Profit = class2.class688_0.fxorder_0.Profit;
						class2.fxorder_0.ClosePrice = class2.class688_0.fxorder_0.FillPrice;
						class2.fxorder_0.smethod_5((session == SlowSession1) ? SlowSession1 : SlowSession2, 1.0);
						WriteLog(Class439.smethod_0(-435364012) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435302063) + class2.fxorder_0.Profit.ToString(Class439.smethod_0(-435364124)));
						try
						{
							list.Remove(class2.fxorder_0);
						}
						catch (Exception)
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435302032) + class2.fxorder_0.ExchangeOrderId);
						}
						class2.class688_0.fxorder_0.ClientOrderId = string.Empty;
						class2.class688_0.fxorder_0.LockOrderId = Class439.smethod_0(-435364651);
						if (randomTimeCorrection)
						{
							class2.class688_0.fxorder_0.int_10 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
						}
						list.Add(class2.class688_0.fxorder_0);
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + class2.class688_0.fxorder_0.ToString() + Class439.smethod_0(-435373624) + class2.class688_0.fxorder_0.Symbol + Class439.smethod_0(-435364109) + class2.class688_0.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + num6 + Class439.smethod_0(-435364789));
						tLockInstrument.lotsGenerated = false;
						NewOrder = true;
						return true;
					}
					errorCounter = 0;
					int executionTimeClose2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
					class2.fxorder_0.ExecutionTimeClose = executionTimeClose2;
					if (sendExecutionTimeAlerts && class2.class688_0.fxorder_0.ExecutionTimeClose >= maxExecutionTime)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), class2.class688_0.fxorder_0.ExecutionTimeClose, maxExecutionTime)));
					}
					if (checkMaxExecutionTime && class2.fxorder_0.ExecutionTimeClose >= ExecutionTimeStop)
					{
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + string.Format(Class439.smethod_0(-435294677), class2.fxorder_0.ExecutionTimeClose, ExecutionTimeStop));
						enabled = false;
					}
					int num7 = 0;
					if (tLockInstrument != null)
					{
						num7 = ((class2.class688_0.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - class2.class688_0.fxorder_0.FillPrice) / Math.Pow(10.0, -tLockInstrument.Digits))) : ((int)((class2.class688_0.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tLockInstrument.Digits))));
					}
					if (sendSlippageAlerts && num7 >= maxSlippage)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435301913), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435301944), num7, maxSlippage)));
					}
					if (checkMaxSlippage && num7 >= SlippageStop)
					{
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + string.Format(Class439.smethod_0(-435301954), num7, SlippageStop));
						enabled = false;
					}
					class2.fxorder_0.SlippageClose = num7;
					class2.fxorder_0.ClosePrice = class2.class688_0.fxorder_0.FillPrice;
					class2.fxorder_0.CloseDate = DateTime.Now;
					class2.fxorder_0.Profit = class2.class688_0.fxorder_0.Profit;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435364218) + class2.class688_0.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + tLockInstrument.Digits) + Class439.smethod_0(-435363918) + class2.fxorder_0.ExecutionTimeClose + Class439.smethod_0(-435363943) + num7 + Class439.smethod_0(-435364789));
					list3.Add(class2.fxorder_0);
					try
					{
						list.Remove(class2.fxorder_0);
					}
					catch (Exception)
					{
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435302032) + class2.fxorder_0.ExchangeOrderId);
					}
					if (class2.class688_0.fxorder_0.Profit != 0.0)
					{
						PnL += class2.class688_0.fxorder_0.Profit + class2.class688_0.fxorder_0.Comission;
						class2.fxorder_0.Profit = class2.class688_0.fxorder_0.Profit;
					}
					else
					{
						class2.fxorder_0.smethod_5(session, 1.0);
						class2.fxorder_0.smethod_6(session, class2.bool_0 ? tLockInstrument.Comission1 : tLockInstrument.Comission2);
						PnL += class2.fxorder_0.Profit;
					}
					class2.class688_0.fxorder_0.errorCounter = 0;
					class2.class688_0.fxorder_0.ClientOrderId = string.Empty;
					class2.class688_0.fxorder_0.Manual = false;
					class2.class688_0.fxorder_0.HiddenStopLoss = 0.0;
					class2.class688_0.fxorder_0.HiddenTakeProfit = 0.0;
					class2.class688_0.fxorder_0.Comment = tLockInstrument.Comment;
					class2.class688_0.fxorder_0.Side = ((class2.fxorder_0.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
					class2.class688_0.fxorder_0.IsVirtual = true;
					if (randomTimeCorrection)
					{
						class2.class688_0.fxorder_0.int_10 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
					}
					WriteLog(Class439.smethod_0(-435364286) + class2.class688_0.fxorder_0.ToString() + Class439.smethod_0(-435364259));
					list.Add(class2.class688_0.fxorder_0);
					method_9(class2.class688_0.fxorder_0, tLockInstrument);
					NewOrder = true;
					return true;
				}
				if ((class2.class688_0.fxorder_0.Status == ordStatus.FILLED || (class2.class688_0.fxorder_0.Status == ordStatus.CANCELED && class2.class688_0.fxorder_0.FilledQty > 0.0)) && class2.fxorder_0 == null)
				{
					errorCounter = 0;
					int num8 = 0;
					if (fXOrder != null)
					{
						int executionTimeOpen2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
						class2.class688_0.fxorder_0.ExecutionTimeOpen = executionTimeOpen2;
						num8 = ((class2.class688_0.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - class2.class688_0.fxorder_0.FillPrice) / Math.Pow(10.0, -tLockInstrument.Digits))) : ((int)((class2.class688_0.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -tLockInstrument.Digits))));
						if (sendExecutionTimeAlerts && class2.class688_0.fxorder_0.ExecutionTimeOpen >= maxExecutionTime)
						{
							pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), class2.class688_0.fxorder_0.ExecutionTimeOpen, maxExecutionTime)));
						}
						if (sendSlippageAlerts && num8 >= maxSlippage)
						{
							pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435301913), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435301944), num8, maxSlippage)));
						}
						if (checkMaxExecutionTime && class2.class688_0.fxorder_0.ExecutionTimeOpen >= ExecutionTimeStop)
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + string.Format(Class439.smethod_0(-435294677), class2.class688_0.fxorder_0.ExecutionTimeOpen, ExecutionTimeStop));
							enabled = false;
						}
						if (checkMaxSlippage && num8 >= SlippageStop)
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + string.Format(Class439.smethod_0(-435301954), num8, SlippageStop));
							enabled = false;
						}
					}
					class2.class688_0.fxorder_0.SlippageOpen = num8;
					class2.class688_0.fxorder_0.Comment = tLockInstrument.Comment;
					if (class2.class688_0.fxorder_0.FilledQty > 0.0)
					{
						class2.class688_0.fxorder_0.Volume = class2.class688_0.fxorder_0.FilledQty;
					}
					class2.class688_0.fxorder_0.ClientOrderId = string.Empty;
					if (randomTimeCorrection)
					{
						class2.class688_0.fxorder_0.int_10 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
					}
					list.Add(class2.class688_0.fxorder_0);
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + class2.class688_0.fxorder_0.ToString() + Class439.smethod_0(-435364228) + class2.class688_0.fxorder_0.Symbol + Class439.smethod_0(-435364109) + class2.class688_0.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + num8 + Class439.smethod_0(-435364789));
					method_9(class2.class688_0.fxorder_0, tLockInstrument);
					method_10(session, class2.class688_0.fxorder_0, tLockInstrument);
					tLockInstrument.lotsGenerated = false;
					NewOrder = true;
					return true;
				}
			}
		}
		catch (Exception ex4)
		{
			int fileLineNumber = new StackTrace(ex4, fNeedFileInfo: true).GetFrame(0).GetFileLineNumber();
			WriteLog(Class439.smethod_0(-435302142) + fileLineNumber + Class439.smethod_0(-435302171) + ex4.Message);
		}
		return false;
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
				if (!lstInstruments[i].Enabled || (lstInstruments[i].MaxSpreadSlow > 0.0 && lstInstruments[i].CurrSpreadSlow1 >= lstInstruments[i].MaxSpreadSlow) || (lstInstruments[i].MaxSpreadSlow > 0.0 && lstInstruments[i].CurrSpreadSlow2 >= lstInstruments[i].MaxSpreadSlow) || (lstInstruments[i].MaxSpreadFast > 0.0 && lstInstruments[i].CurrSpreadFast1 >= lstInstruments[i].MaxSpreadFast))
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
					if (GClass86.smethod_2(item.Comment, lstInstruments[i].Comment) && item.Symbol == GetNameForInstrument(lstInstruments[i].Name1, suffix1, MappingList1, useSlash1))
					{
						list.Add(item);
					}
				}
				foreach (FXOrder item2 in lstOpenedOrders2)
				{
					if (GClass86.smethod_2(item2.Comment, lstInstruments[i].Comment) && item2.Symbol == GetNameForInstrument(lstInstruments[i].Name2, suffix2, MappingList2, useSlash2))
					{
						list2.Add(item2);
					}
				}
				if (list.Count == 0 && list2.Count == 0)
				{
					if ((DateTime.Now - lstInstruments[i].dateTime_0).TotalSeconds > (double)(ReopenDelay + lstInstruments[i].randomShiftOpen) && (DateTime.Now - OrderSentTime).TotalMilliseconds > (double)(PauseBtwOpenLocks * 1000) && !((DateTime.Now - OrderSentTime).TotalMilliseconds <= (double)(PauseBtwOpenLocks * 1000)))
					{
						Class694 @class = new Class694();
						@class.cryptoLockStrategy_0 = this;
						OrderSentTime = DateTime.Now;
						WriteLog(Class439.smethod_0(-435364320) + lstInstruments[i].Name1 + Class439.smethod_0(-435369519) + lstInstruments[i].Name2 + Class439.smethod_0(-435323240) + lstInstruments[i].Comment + Class439.smethod_0(-435406992));
						@class.tlockInstrument_0 = lstInstruments[i];
						new Thread(@class.method_0).Start();
						method_13();
						lstInstruments[i].randomShiftOpen = int_36;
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
		string nameForInstrument = GetNameForInstrument(instr.Name1, suffix1, MappingList1, useSlash1);
		string nameForInstrument2 = GetNameForInstrument(instr.Name2, suffix2, MappingList2, useSlash2);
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
				if (!enabled)
				{
					return;
				}
				WriteLog(Class439.smethod_0(-435302298) + instr.Name1 + Class439.smethod_0(-435412735) + instr.Name2 + Class439.smethod_0(-435371746));
				FXOrder fXOrder = new FXOrder();
				fXOrder.Symbol = nameForInstrument;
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
				fXOrder.StrategyId = label;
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
				if (PauseBtwArbOrders > 0)
				{
					Thread.Sleep(PauseBtwArbOrders * 1000);
				}
				if (!enabled || status == StrategyStatus.Stopped)
				{
					return;
				}
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.Symbol = nameForInstrument2;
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
				fXOrder2.StrategyId = label;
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
			else
			{
				if (!background)
				{
					MessageBox.Show(Class439.smethod_0(-435371686));
				}
				else
				{
					WriteLog(Class439.smethod_0(-435302197) + instr.Name1 + Class439.smethod_0(-435412735) + instr.Name2 + Class439.smethod_0(-435302268));
				}
				instr.Enabled = false;
			}
		}
		else
		{
			if (!background)
			{
				MessageBox.Show(Class439.smethod_0(-435371601));
			}
			else
			{
				WriteLog(Class439.smethod_0(-435302197) + instr.Name1 + Class439.smethod_0(-435412735) + instr.Name2 + Class439.smethod_0(-435302186));
			}
			instr.Enabled = false;
		}
	}

	public void CheckForHangedOrders()
	{
		if (!enabled || !AllConnected())
		{
			return;
		}
		if (int_34 > 1 || int_35 > 1)
		{
			WriteLog(Class439.smethod_0(-435371794));
			enabled = false;
			int_34 = 0;
			int_35 = 0;
		}
		using (List<FXOrder>.Enumerator enumerator1 = lstOpenedOrders1.GetEnumerator())
		{
			while (enumerator1.MoveNext())
			{
				Class690 @class = new Class690();
				@class.fxorder_0 = enumerator1.Current;
				if ((@class.fxorder_0.ClientOrderId != string.Empty || @class.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - @class.fxorder_0.TimeSent).TotalSeconds > 120.0)
				{
					int_34++;
					WriteLog(Class439.smethod_0(-435371861) + @class.fxorder_0.ExchangeOrderId.ToString());
					@class.fxorder_0.ClientOrderId = string.Empty;
					@class.fxorder_0.CloseOrderId = string.Empty;
					@class.fxorder_0.errorCounter++;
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
			Class686 class2 = new Class686();
			class2.fxorder_0 = enumerator.Current;
			if ((class2.fxorder_0.ClientOrderId != string.Empty || class2.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - class2.fxorder_0.TimeSent).TotalSeconds > 120.0)
			{
				int_35++;
				WriteLog(Class439.smethod_0(-435371861) + class2.fxorder_0.ExchangeOrderId.ToString());
				class2.fxorder_0.ClientOrderId = string.Empty;
				class2.fxorder_0.CloseOrderId = string.Empty;
				class2.fxorder_0.errorCounter++;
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
		TimeSpan timeSpan = CloseTime + TimeSpan.FromSeconds(int_37);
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
			method_14();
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
			if (enabled && AllConnected() && !((SlowSession1.TradeSession as GInterface0).GetEquity() < 1.0) && (SlowSession2.TradeSession as GInterface0).GetEquity() >= 1.0 && (!CheckSpreads || !MaxSpreadViolated()) && IsTradingPeriod(TimeToStartTrade, TimeToStopTrade))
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

	private void method_4(CancellationToken cancellationToken_0)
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
			method_5(session, Symbol);
		}
		if (session == FastSession)
		{
			OnFastNewQuote(Symbol);
		}
	}

	private void method_5(FXSession fxsession_0, GClass47 gclass47_0)
	{
		try
		{
			for (int i = 0; i < lstInstruments.Count; i++)
			{
				if (fxsession_0 == SlowSession1 && gclass47_0.Name.Equals(GetNameForInstrument(lstInstruments[i].Name1, suffix1, MappingList1, useSlash1)))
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
							if (lstInstruments[i].TicksSlow1.Count == 0)
							{
								lstInstruments[i].OffsetCalcTimeStart1 = DateTime.Now;
							}
							lstInstruments[i].TicksSlow1.Add(new Tick(DateTime.Now, gclass47_0.double_4, gclass47_0.double_5));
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
					}
					catch (Exception ex)
					{
						WriteLog(Class439.smethod_0(-435312366) + lstInstruments[i].Name1 + Class439.smethod_0(-435406984) + lstInstruments[i].Comment + Class439.smethod_0(-435312387) + ex.Message);
					}
				}
				if (fxsession_0 == SlowSession1 && gclass47_0.Name.Equals(GetNameForInstrument(lstInstruments[i].Name1, suffix1, MappingList1, useSlash1)))
				{
					method_8(1, lstInstruments[i], gclass47_0.Name, gclass47_0.double_5, gclass47_0.double_4);
				}
				if (fxsession_0 == SlowSession2 && gclass47_0.Name.Equals(GetNameForInstrument(lstInstruments[i].Name2, suffix2, MappingList2, useSlash2)))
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
						if (lstInstruments[i].TicksSlow2.Count == 0)
						{
							lstInstruments[i].OffsetCalcTimeStart2 = DateTime.Now;
						}
						lstInstruments[i].TicksSlow2.Add(new Tick(DateTime.Now, gclass47_0.double_4, gclass47_0.double_5));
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
				}
				if (fxsession_0 == SlowSession2 && gclass47_0.Name.Equals(GetNameForInstrument(lstInstruments[i].Name2, suffix2, MappingList2, useSlash2)))
				{
					method_8(2, lstInstruments[i], gclass47_0.Name, gclass47_0.double_5, gclass47_0.double_4);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public int ordersCount()
	{
		return lstOpenedOrders1.Count + lstOpenedOrders2.Count;
	}

	private void method_6(FXSession fxsession_0, FXOrder fxorder_0, int int_38, TLockInstrument tlockInstrument_0, List<FXOrder> list_5, FXOrder fxorder_1, int int_39)
	{
		Class698 @class = new Class698();
		@class.fxorder_0 = fxorder_1;
		@class.int_0 = int_39;
		@class.fxorder_1 = fxorder_0;
		@class.cryptoLockStrategy_0 = this;
		@class.fxsession_0 = fxsession_0;
		@class.int_1 = int_38;
		@class.tlockInstrument_0 = tlockInstrument_0;
		@class.list_0 = list_5;
		new Thread(@class.method_0).Start();
	}

	private void method_7(FXSession fxsession_0, FXOrder fxorder_0, int int_38, TLockInstrument tlockInstrument_0, List<FXOrder> list_5, FXOrder fxorder_1, FXOrder fxorder_2, int int_39)
	{
		Class693 @class = new Class693();
		@class.fxorder_0 = fxorder_1;
		@class.fxorder_1 = fxorder_2;
		@class.int_0 = int_39;
		@class.fxorder_2 = fxorder_0;
		@class.cryptoLockStrategy_0 = this;
		@class.fxsession_0 = fxsession_0;
		@class.int_1 = int_38;
		@class.tlockInstrument_0 = tlockInstrument_0;
		@class.list_0 = list_5;
		new Thread(@class.method_0).Start();
	}

	private void method_8(int int_38, TLockInstrument tlockInstrument_0, string string_13, double double_8, double double_9)
	{
		Class689 @class = new Class689();
		@class.tlockInstrument_0 = tlockInstrument_0;
		if (!enabled || @class.tlockInstrument_0.CloseAll || !@class.tlockInstrument_0.Enabled || !AllConnected())
		{
			return;
		}
		List<FXOrder> list = null;
		List<FXOrder> list2 = null;
		List<FXOrder> list3 = null;
		FXSession fXSession = null;
		FXSession fXSession2 = null;
		string empty = string.Empty;
		List<string> list4 = null;
		bool flag = false;
		int num = 0;
		string name;
		if (int_38 == 1)
		{
			list = lstOpenedOrders1;
			list2 = lstOpenedOrders2;
			fXSession = SlowSession1;
			fXSession2 = SlowSession2;
			_ = suffix1;
			empty = suffix2;
			list4 = MappingList2;
			_ = @class.tlockInstrument_0.Lots2;
			list3 = lstOrdersSent2;
			flag = useSlash2;
			num = TPDelay1;
			_ = @class.tlockInstrument_0.Name1;
			name = @class.tlockInstrument_0.Name2;
		}
		else
		{
			list = lstOpenedOrders2;
			list2 = lstOpenedOrders1;
			fXSession = SlowSession2;
			fXSession2 = SlowSession1;
			_ = suffix2;
			empty = suffix1;
			list4 = MappingList1;
			_ = @class.tlockInstrument_0.Lots1;
			list3 = lstOrdersSent1;
			flag = useSlash1;
			num = TPDelay2;
			_ = @class.tlockInstrument_0.Name2;
			name = @class.tlockInstrument_0.Name1;
		}
		try
		{
			double num2 = Math.Pow(10.0, -@class.tlockInstrument_0.Digits - 1);
			double num3 = (double_8 - double_9) / Math.Pow(10.0, -@class.tlockInstrument_0.Digits);
			for (int i = 0; i < list.Count; i++)
			{
				Class697 class2 = new Class697();
				class2.class689_0 = @class;
				class2.fxorder_0 = list[i];
				lock (class2.fxorder_0.lockObj)
				{
					if (class2.fxorder_0.Symbol != string_13 || class2.fxorder_0.ClientOrderId != string.Empty || class2.fxorder_0.LockOrderId != string.Empty || !GClass86.smethod_2(class2.fxorder_0.Comment, class2.class689_0.tlockInstrument_0.Comment))
					{
						continue;
					}
					double num4;
					double num5;
					if (class2.fxorder_0.Side == ordSide.BUY)
					{
						num4 = double_9;
						num5 = (double_9 - class2.fxorder_0.FillPrice) / Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
					}
					else
					{
						num4 = double_8;
						num5 = (class2.fxorder_0.FillPrice - double_8) / Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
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
					bool flag2 = class2.fxorder_0.HiddenStopLoss > 1E-05 && ((class2.fxorder_0.Side == ordSide.BUY && !(class2.fxorder_0.HiddenStopLoss < num4)) || (class2.fxorder_0.Side == ordSide.SELL && class2.fxorder_0.HiddenStopLoss <= num4));
					bool flag3 = class2.fxorder_0.HiddenTakeProfit > 1E-05 && ((class2.fxorder_0.Side == ordSide.BUY && !(num4 < class2.fxorder_0.HiddenTakeProfit)) || (class2.fxorder_0.Side == ordSide.SELL && num4 <= class2.fxorder_0.HiddenTakeProfit));
					bool flag4 = class2.class689_0.tlockInstrument_0.OrderLifeTime > 0 && (DateTime.Now - class2.fxorder_0.CreationDate).TotalSeconds >= (double)class2.class689_0.tlockInstrument_0.OrderLifeTime;
					if (!(flag2 || flag3 || flag4))
					{
						goto IL_0f48;
					}
					if (MinTimeUnhedged > 0 && (DateTime.Now - class2.fxorder_0.CreationDate).TotalSeconds < (double)(MinTimeUnhedged + class2.fxorder_0.int_10) && (!flag2 || (flag2 && num5 >= 0.0)))
					{
						continue;
					}
					string text = Class439.smethod_0(-435371318);
					string text2 = string.Empty;
					double num6 = 0.0;
					if (int_38 == 1)
					{
						num6 = ((class2.fxorder_0.Side == ordSide.BUY) ? class2.class689_0.tlockInstrument_0.SlowBidOffset2 : class2.class689_0.tlockInstrument_0.SlowAskOffset2);
					}
					if (int_38 == 2)
					{
						num6 = ((class2.fxorder_0.Side == ordSide.BUY) ? class2.class689_0.tlockInstrument_0.SlowBidOffset1 : class2.class689_0.tlockInstrument_0.SlowAskOffset1);
					}
					if (flag4)
					{
						text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371305);
					}
					if (flag2)
					{
						text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371341) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435371362) + num4.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435371397) + num3.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435312496) + ((num6 != 0.0) ? num6.ToString(Class439.smethod_0(-435409158)) : string.Empty);
					}
					if (flag3)
					{
						text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371455) + class2.fxorder_0.HiddenTakeProfit.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435371362) + num4.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435371397) + num3.ToString(Class439.smethod_0(-435409158)) + Class439.smethod_0(-435312496) + ((num6 != 0.0) ? num6.ToString(Class439.smethod_0(-435409158)) : string.Empty);
					}
					int num7 = 0;
					for (int j = 0; j < list.Count; j++)
					{
						if (list[j].Symbol == string_13 && GClass86.smethod_2(list[j].Comment, class2.class689_0.tlockInstrument_0.Comment))
						{
							num7++;
						}
					}
					if (!class2.fxorder_0.IsVirtual)
					{
						FXOrder fXOrder = new FXOrder();
						fXOrder.TimeSent = DateTime.Now;
						fXOrder.Symbol = GetNameForInstrument(name, empty, list4, flag);
						GClass47 symbolByName = (fXSession2.QuotesSession as GInterface0).GetSymbolByName(fXOrder.Symbol);
						if (symbolByName == null)
						{
							continue;
						}
						if (class2.fxorder_0.Side == ordSide.BUY)
						{
							fXOrder.Side = ordSide.SELL;
							fXOrder.RequestedPrice = Math.Round(symbolByName.double_4, class2.class689_0.tlockInstrument_0.Digits);
						}
						else
						{
							fXOrder.Side = ordSide.BUY;
							fXOrder.RequestedPrice = Math.Round(symbolByName.double_5, class2.class689_0.tlockInstrument_0.Digits);
						}
						if (class2.class689_0.tlockInstrument_0.Lots1 != class2.class689_0.tlockInstrument_0.Lots2)
						{
							if (int_38 == 1)
							{
								fXOrder.Volume = class2.fxorder_0.Volume * class2.class689_0.tlockInstrument_0.Lots2 / class2.class689_0.tlockInstrument_0.Lots1;
							}
							if (int_38 == 2)
							{
								fXOrder.Volume = class2.fxorder_0.Volume * class2.class689_0.tlockInstrument_0.Lots1 / class2.class689_0.tlockInstrument_0.Lots2;
							}
						}
						else
						{
							fXOrder.Volume = class2.fxorder_0.Volume;
						}
						fXOrder.Type = ordType.MARKET;
						fXOrder.Slippage = 1000.0;
						fXOrder.TimeSent = DateTime.Now;
						class2.fxorder_0.TimeSent = DateTime.Now;
						if (int_38 == 2)
						{
							class2.class689_0.tlockInstrument_0.ProcessingOrder1 = true;
							class2.class689_0.tlockInstrument_0.tempId1 = string.Empty;
						}
						else
						{
							class2.class689_0.tlockInstrument_0.ProcessingOrder2 = true;
							class2.class689_0.tlockInstrument_0.tempId2 = string.Empty;
						}
						if (num > 0 && flag3)
						{
							WriteLog(text2);
							method_6(fXSession2, fXOrder, int_38, class2.class689_0.tlockInstrument_0, list3, class2.fxorder_0, num);
							continue;
						}
						double realStopLoss = 0.0;
						double realTakeProfit = 0.0;
						double num8 = (double)HardSLFactor * class2.class689_0.tlockInstrument_0.StopLoss;
						double num9 = (double)HardSLFactor * class2.class689_0.tlockInstrument_0.TakeProfit;
						if (fXOrder.Side == ordSide.BUY)
						{
							if (num8 != 0.0)
							{
								realStopLoss = fXOrder.RequestedPrice - num8 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
							}
							if (num9 != 0.0)
							{
								realTakeProfit = fXOrder.RequestedPrice + num9 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
							}
						}
						else
						{
							if (num8 != 0.0)
							{
								realStopLoss = fXOrder.RequestedPrice + num8 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
							}
							if (num9 != 0.0)
							{
								realTakeProfit = fXOrder.RequestedPrice - num9 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
							}
						}
						fXOrder.RealTakeProfit = realTakeProfit;
						fXOrder.RealStopLoss = realStopLoss;
						fXOrder.StrategyId = label;
						if (!(fXSession2.TradeSession as GInterface0).SendOrder(fXOrder))
						{
							if (int_38 == 2)
							{
								class2.class689_0.tlockInstrument_0.ProcessingOrder1 = false;
								class2.class689_0.tlockInstrument_0.tempId1 = string.Empty;
							}
							else
							{
								class2.class689_0.tlockInstrument_0.ProcessingOrder2 = false;
								class2.class689_0.tlockInstrument_0.tempId2 = string.Empty;
							}
							WriteLog(Class439.smethod_0(-435367331));
						}
						else
						{
							list3.Add(fXOrder);
							if (int_38 == 2)
							{
								class2.class689_0.tlockInstrument_0.tempId1 = fXOrder.ClientOrderId;
							}
							else
							{
								class2.class689_0.tlockInstrument_0.tempId2 = fXOrder.ClientOrderId;
							}
							class2.fxorder_0.ClientOrderId = fXOrder.ClientOrderId;
							WriteLog(text2);
						}
						continue;
					}
					if (!class2.fxorder_0.IsVirtual)
					{
						goto IL_0f48;
					}
					class2.string_0 = GetNameForInstrument(name, empty, list4, flag);
					GClass47 symbolByName2 = (fXSession2.QuotesSession as GInterface0).GetSymbolByName(class2.string_0);
					if (symbolByName2 == null)
					{
						continue;
					}
					FXOrder fXOrder2 = list2.FirstOrDefault(class2.method_0);
					if (fXOrder2 != null)
					{
						class2.fxorder_0.ClientOrderId = Class439.smethod_0(-435364651);
						fXOrder2.CloseOrderId = Class439.smethod_0(-435364651);
						FXOrder fXOrder3 = new FXOrder(fXOrder2);
						fXOrder3.Comment = string.Empty;
						fXOrder3.TimeSent = DateTime.Now;
						fXOrder3.Side = ((fXOrder2.Side != ordSide.SELL) ? ordSide.SELL : ordSide.BUY);
						fXOrder3.Status = ordStatus.PENDING;
						fXOrder3.LimitPrice = 0.0;
						fXOrder3.StopPrice = 0.0;
						fXOrder3.TimeInForce = ordTimeInForce.GTC;
						fXOrder3.RequestedPrice = ((fXOrder2.Side == ordSide.SELL) ? symbolByName2.double_5 : symbolByName2.double_4);
						fXOrder3.Type = ordType.MARKET;
						fXOrder3.Slippage = 100.0;
						fXOrder3.CreationDate = DateTime.Now;
						fXOrder2.TimeSent = DateTime.Now;
						class2.fxorder_0.TimeSent = DateTime.Now;
						if (int_38 == 1)
						{
							class2.class689_0.tlockInstrument_0.ProcessingOrder2 = true;
						}
						else
						{
							class2.class689_0.tlockInstrument_0.ProcessingOrder1 = true;
						}
						OrderSentTime = DateTime.Now;
						if (num > 0 && flag3)
						{
							WriteLog(text2);
							method_7(fXSession2, fXOrder3, int_38, class2.class689_0.tlockInstrument_0, list3, class2.fxorder_0, fXOrder2, num);
							continue;
						}
						fXOrder3.StrategyId = label;
						if (!(fXSession2.TradeSession as GInterface0).CloseOrder(fXOrder3))
						{
							class2.fxorder_0.ClientOrderId = string.Empty;
							fXOrder2.CloseOrderId = string.Empty;
							if (int_38 == 1)
							{
								class2.class689_0.tlockInstrument_0.ProcessingOrder2 = false;
							}
							else
							{
								class2.class689_0.tlockInstrument_0.ProcessingOrder1 = false;
							}
							WriteLog(Class439.smethod_0(-435367331));
							continue;
						}
						class2.fxorder_0.ClientOrderId = fXOrder3.ClientOrderId;
						fXOrder2.CloseOrderId = fXOrder3.ClientOrderId;
						if (int_38 == 1)
						{
							class2.class689_0.tlockInstrument_0.tempId2 = fXOrder3.ClientOrderId;
						}
						else
						{
							class2.class689_0.tlockInstrument_0.tempId1 = fXOrder3.ClientOrderId;
						}
						list3.Add(fXOrder3);
						WriteLog(text2);
						continue;
					}
					WriteLog(Class439.smethod_0(-435371486) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371509));
					list.Remove(class2.fxorder_0);
					goto IL_0f48;
					IL_0f48:
					int num10 = Math.Abs((int)class2.class689_0.tlockInstrument_0.MinProfit);
					int num11 = (int)class2.class689_0.tlockInstrument_0.PipsForMinProfit;
					int num12 = (int)class2.class689_0.tlockInstrument_0.TrailingStep;
					int num13 = (int)class2.class689_0.tlockInstrument_0.StopLoss;
					int num14 = (int)class2.class689_0.tlockInstrument_0.TakeProfit;
					if (class2.class689_0.tlockInstrument_0.TrailingUnits == Class439.smethod_0(-435355256))
					{
						num12 = (int)num5 * num12 / 100;
					}
					double num15 = 0.0;
					double num16 = 0.0;
					if (num13 > 0 && class2.fxorder_0.HiddenStopLoss < num2)
					{
						num15 = ((class2.fxorder_0.Side != 0) ? (class2.fxorder_0.FillPrice + (double)num13 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits)) : (class2.fxorder_0.FillPrice - (double)num13 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits)));
						class2.fxorder_0.HiddenStopLoss = num15;
						WriteLog(Class439.smethod_0(-435370543) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370573) + num15.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370599) + num4.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits));
					}
					if (num14 > 0 && class2.fxorder_0.HiddenTakeProfit < num2)
					{
						num16 = ((class2.fxorder_0.Side != 0) ? (class2.fxorder_0.FillPrice - (double)num14 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits)) : (class2.fxorder_0.FillPrice + (double)num14 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits)));
						class2.fxorder_0.HiddenTakeProfit = num16;
						WriteLog(Class439.smethod_0(-435370656) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370573) + num16.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370599) + num4.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits));
					}
					if (MinTimeUnhedged <= 0 || !((DateTime.Now - class2.fxorder_0.CreationDate).TotalSeconds < (double)(MinTimeUnhedged + class2.fxorder_0.int_10)))
					{
						if (class2.fxorder_0.HiddenStopLoss > num2 && num12 > 0 && class2.fxorder_0.Side == ordSide.BUY && num5 >= (double)num11 && num5 > (double)class2.fxorder_0.MaxProfit && num4 > class2.fxorder_0.FillPrice + (double)num10 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits) && class2.fxorder_0.HiddenStopLoss < num4 - (double)num12 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = num4 - (double)num12 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
							class2.fxorder_0.MaxProfit = (int)num5;
							WriteLog(Class439.smethod_0(-435370686) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370703) + num4.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits));
						}
						if (class2.fxorder_0.HiddenStopLoss > num2 && num12 > 0 && class2.fxorder_0.Side == ordSide.SELL && num5 >= (double)num11 && num5 > (double)class2.fxorder_0.MaxProfit && num4 < class2.fxorder_0.FillPrice - (double)num10 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits) && class2.fxorder_0.HiddenStopLoss > num4 + (double)num12 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = num4 + (double)num12 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
							class2.fxorder_0.MaxProfit = (int)num5;
							WriteLog(Class439.smethod_0(-435370686) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370703) + num4.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits));
						}
						if (num10 > 0 && num12 == 0 && class2.fxorder_0.Side == ordSide.BUY && num5 >= (double)num11 && num5 >= (double)num10 && class2.fxorder_0.HiddenStopLoss != class2.fxorder_0.FillPrice + (double)num10 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice + (double)num10 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits));
						}
						if (num10 > 0 && num12 == 0 && class2.fxorder_0.Side == ordSide.SELL && num5 >= (double)num11 && num5 >= (double)num10 && class2.fxorder_0.HiddenStopLoss != class2.fxorder_0.FillPrice - (double)num10 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice - (double)num10 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits));
						}
						if (class2.class689_0.tlockInstrument_0.MinProfit < 0.0 && class2.fxorder_0.Side == ordSide.BUY && num5 >= (double)num11 && num5 >= (double)num10 && class2.fxorder_0.HiddenStopLoss < class2.fxorder_0.FillPrice + (double)num10 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice + (double)num10 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits));
						}
						if (class2.class689_0.tlockInstrument_0.MinProfit < 0.0 && class2.fxorder_0.Side == ordSide.SELL && num5 >= (double)num11 && num5 >= (double)num10 && class2.fxorder_0.HiddenStopLoss > class2.fxorder_0.FillPrice - (double)num10 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits))
						{
							class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice - (double)num10 * Math.Pow(10.0, -class2.class689_0.tlockInstrument_0.Digits);
							WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class689_0.tlockInstrument_0.Digits));
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435370837) + ex.Message);
			errorCounter++;
			if (errorCounter > 10)
			{
				WriteLog(Class439.smethod_0(-435302336));
				stop();
			}
		}
	}

	public void ApplySymbolTemplate()
	{
		GForm50 gForm = new GForm50(Class439.smethod_0(-435355238));
		if (gForm.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] array = File.ReadAllLines(Class439.smethod_0(-435355289) + gForm.string_0, Encoding.ASCII);
		foreach (string text in array)
		{
			if (!text.Trim().StartsWith(Class439.smethod_0(-435370914)))
			{
				TLockInstrument tLockInstrument = new TLockInstrument();
				tLockInstrument.ReadFromString(text);
				lstInstruments.Add(tLockInstrument);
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

	private void method_9(FXOrder fxorder_0, TLockInstrument tlockInstrument_0)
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

	private void method_10(FXSession fxsession_0, FXOrder fxorder_0, TLockInstrument tlockInstrument_0)
	{
	}

	public void OnFastNewQuote(GClass47 Symbol)
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		string autoName1 = AutoMapping ? AutoFastInstrument(0, Symbol.Name) : null;
		string autoName2 = AutoMapping ? AutoFastInstrument(1, Symbol.Name) : null;
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			if (lstInstruments[i].Name1 == Symbol.Name.Replace(Class439.smethod_0(-435412735), string.Empty) || lstInstruments[i].Name1 == Symbol.Name || (autoName1 != null && lstInstruments[i].Name1 == autoName1))
			{
				lstInstruments[i].CurrSpreadFast1 = (Symbol.double_5 - Symbol.double_4) / Math.Pow(10.0, -lstInstruments[i].Digits);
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
				if (lstInstruments[i].CurrBuyDiff1 > lstInstruments[i].MaxDiff1)
				{
					lstInstruments[i].MaxDiff1 = lstInstruments[i].CurrBuyDiff1;
				}
				if (lstInstruments[i].CurrSellDiff1 > lstInstruments[i].MaxDiff1)
				{
					lstInstruments[i].MaxDiff1 = lstInstruments[i].CurrSellDiff1;
				}
				if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast1).TotalMinutes > (double)OffsetCalcPeriod1)
				{
					lstInstruments[i].TicksFast1.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
				}
				if (enabled)
				{
					method_11(lstInstruments[i], Symbol.double_4, Symbol.double_5, 0);
				}
			}
			if (!(lstInstruments[i].Name2 == Symbol.Name.Replace(Class439.smethod_0(-435412735), string.Empty)) && !(lstInstruments[i].Name2 == Symbol.Name) && !(autoName2 != null && lstInstruments[i].Name2 == autoName2))
			{
				continue;
			}
			lstInstruments[i].CurrSpreadFast2 = (Symbol.double_5 - Symbol.double_4) / Math.Pow(10.0, -lstInstruments[i].Digits);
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
			if (lstInstruments[i].CurrBuyDiff2 > lstInstruments[i].MaxDiff2)
			{
				lstInstruments[i].MaxDiff2 = lstInstruments[i].CurrBuyDiff2;
			}
			if (lstInstruments[i].CurrSellDiff2 > lstInstruments[i].MaxDiff2)
			{
				lstInstruments[i].MaxDiff2 = lstInstruments[i].CurrSellDiff2;
			}
			if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast2).TotalMinutes > (double)OffsetCalcPeriod2)
			{
				lstInstruments[i].TicksFast2.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
			}
			if (enabled)
			{
				method_11(lstInstruments[i], Symbol.double_4, Symbol.double_5, 1);
			}
		}
	}

	private void method_11(TLockInstrument tlockInstrument_0, double double_8, double double_9, int int_38)
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0 || !tlockInstrument_0.Enabled || tlockInstrument_0.CloseAll || tlockInstrument_0.Comment == string.Empty)
		{
			return;
		}
		double num = ((int_38 == 0) ? tlockInstrument_0.CurrSpreadFast1 : tlockInstrument_0.CurrSpreadFast2);
		if ((tlockInstrument_0.MaxSpreadFast >= 0.0 && num >= tlockInstrument_0.MaxSpreadFast) || (tlockInstrument_0.MaxSpreadSlow >= 0.0 && tlockInstrument_0.CurrSpreadSlow1 > tlockInstrument_0.MaxSpreadSlow && allowArbitrage1) || (tlockInstrument_0.MaxSpreadSlow >= 0.0 && tlockInstrument_0.CurrSpreadSlow2 > tlockInstrument_0.MaxSpreadSlow && allowArbitrage2) || (TradePause > 0 && (DateTime.Now - orderLastSentTime1).TotalSeconds < (double)TradePause) || (TradePause > 0 && (DateTime.Now - orderLastSentTime2).TotalSeconds < (double)TradePause) || (SlowSession1.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession1.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession1.AllowedTradeInterval) || (SlowSession2.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession2.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession2.AllowedTradeInterval) || (tlockInstrument_0.OffsetCalc && (!tlockInstrument_0.OffsetsetsRecalculated1 || !tlockInstrument_0.OffsetsetsRecalculated2)))
		{
			return;
		}
		if (int_38 == 0)
		{
			if (tlockInstrument_0.MinSpreadSlow1 > 0.0 && tlockInstrument_0.CurrSpreadSlow1 < tlockInstrument_0.MinSpreadSlow1)
			{
				return;
			}
			if (tlockInstrument_0.MinSpreadSlow1 < 0.0)
			{
				double num2 = tlockInstrument_0.spreads1.Average();
				if (tlockInstrument_0.CurrSpreadSlow1 < num2 + tlockInstrument_0.MinSpreadSlow1)
				{
					return;
				}
			}
			if (!allowArbitrage1)
			{
				return;
			}
		}
		if (int_38 == 1)
		{
			if (tlockInstrument_0.MinSpreadSlow2 > 0.0 && tlockInstrument_0.CurrSpreadSlow2 < tlockInstrument_0.MinSpreadSlow2)
			{
				return;
			}
			if (tlockInstrument_0.MinSpreadSlow2 < 0.0)
			{
				double num3 = tlockInstrument_0.spreads2.Average();
				if (tlockInstrument_0.CurrSpreadSlow2 < num3 + tlockInstrument_0.MinSpreadSlow2)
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
			Class695 @class = new Class695();
			FXSession fXSession = null;
			List<FXOrder> list = null;
			List<FXOrder> list2 = null;
			if ((DateTime.Now - tlockInstrument_0.lastTickReceiveTime1).TotalSeconds > 30.0 || !((DateTime.Now - tlockInstrument_0.lastTickReceiveTime2).TotalSeconds <= 30.0))
			{
				return;
			}
			double num4 = 0.0;
			@class.string_0 = string.Empty;
			@class.string_2 = string.Empty;
			@class.string_1 = string.Empty;
			@class.ordSide_0 = ordSide.BUY;
			bool flag = false;
			string text = Class439.smethod_0(-435410784);
			bool flag2 = false;
			bool flag3 = true;
			double num5 = 1000.0;
			int num6 = 0;
			double num7;
			double num8;
			double num9;
			double num10;
			double num11;
			double num12;
			double num13;
			double num14;
			double volume;
			string text2;
			if (int_38 == 0)
			{
				fXSession = SlowSession1;
				list = lstOpenedOrders1;
				list2 = lstOpenedOrders2;
				num5 = tlockInstrument_0.DiffToOpen1;
				num7 = tlockInstrument_0.CurrBuyDiff1;
				num8 = tlockInstrument_0.CurrSellDiff1;
				num9 = tlockInstrument_0.CurrBid1;
				num10 = tlockInstrument_0.CurrAsk1;
				num11 = tlockInstrument_0.CurrSpreadSlow1;
				@class.string_0 = GetNameForInstrument(tlockInstrument_0.Name1, suffix1, MappingList1, useSlash1);
				@class.string_2 = GetNameForInstrument(tlockInstrument_0.Name2, suffix2, MappingList2, useSlash2);
				GClass47 symbolByName = (SlowSession1.QuotesSession as GInterface0).GetSymbolByName(@class.string_0);
				if (symbolByName != null)
				{
					num9 = symbolByName.double_4;
					num10 = symbolByName.double_5;
				}
				num12 = tlockInstrument_0.SlowBidOffset1;
				num13 = tlockInstrument_0.SlowAskOffset1;
				num14 = tlockInstrument_0.Slippage1;
				@class.string_1 = tlockInstrument_0.Comment;
				volume = tlockInstrument_0.Lots1;
				_ = tlockInstrument_0.Lots2;
				flag = OpenWithLimitOrders1;
				_ = CloseWithLimitOrders1;
				text = LimitOrdersTypeOpen1;
				_ = LimitOrdersTypeClose1;
				flag2 = CloseWithSL1;
				flag3 = AllowOpen1;
				_ = AllowClose1;
				num6 = MaxDelay1;
				text2 = tlockInstrument_0.Name1;
			}
			else
			{
				fXSession = SlowSession2;
				list = lstOpenedOrders2;
				list2 = lstOpenedOrders1;
				num5 = tlockInstrument_0.DiffToOpen2;
				num7 = tlockInstrument_0.CurrBuyDiff2;
				num8 = tlockInstrument_0.CurrSellDiff2;
				num9 = tlockInstrument_0.CurrBid2;
				num10 = tlockInstrument_0.CurrAsk2;
				num11 = tlockInstrument_0.CurrSpreadSlow2;
				@class.string_0 = GetNameForInstrument(tlockInstrument_0.Name2, suffix2, MappingList2, useSlash2);
				@class.string_2 = GetNameForInstrument(tlockInstrument_0.Name1, suffix1, MappingList1, useSlash1);
				GClass47 symbolByName2 = (SlowSession2.QuotesSession as GInterface0).GetSymbolByName(@class.string_0);
				if (symbolByName2 != null)
				{
					num9 = symbolByName2.double_4;
					num10 = symbolByName2.double_5;
				}
				num12 = tlockInstrument_0.SlowBidOffset2;
				num13 = tlockInstrument_0.SlowAskOffset2;
				num14 = tlockInstrument_0.Slippage2;
				@class.string_1 = tlockInstrument_0.Comment;
				volume = tlockInstrument_0.Lots2;
				_ = tlockInstrument_0.Lots1;
				flag = OpenWithLimitOrders2;
				_ = CloseWithLimitOrders2;
				text = LimitOrdersTypeOpen2;
				_ = LimitOrdersTypeClose2;
				flag2 = CloseWithSL2;
				flag3 = AllowOpen2;
				_ = AllowClose2;
				num6 = MaxDelay2;
				text2 = tlockInstrument_0.Name2;
			}
			if (!IsTradingPeriod(TimeToStartTrade, TimeToStopTrade) || (UseNewsFilter && ((NewsAction == 0 && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(tlockInstrument_0.Name1)) || (NewsAction == 1 && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(tlockInstrument_0.Name1)))) || tlockInstrument_0.ProcessingOrder1 || tlockInstrument_0.ProcessingOrder2 || tlockInstrument_0.tempId1 != string.Empty || tlockInstrument_0.tempId2 != string.Empty)
			{
				return;
			}
			bool flag4 = false;
			double num15 = 0.0;
			if ((num7 > num5 && !ReverseTrading) || (ReverseTrading && num8 > num5))
			{
				@class.ordSide_0 = ordSide.BUY;
				flag4 = true;
				num4 = (ReverseTrading ? num8 : num7);
				num15 = num10;
			}
			if ((num8 > num5 && !ReverseTrading) || (ReverseTrading && num7 > num5))
			{
				@class.ordSide_0 = ordSide.SELL;
				flag4 = true;
				num4 = (ReverseTrading ? num7 : num8);
				num15 = num9;
			}
			if (int_38 == 0 && num7 < 0.0 && num8 < 0.0)
			{
				tlockInstrument_0.lastNegativeTime1 = DateTime.Now;
			}
			if (int_38 == 1 && num7 < 0.0 && num8 < 0.0)
			{
				tlockInstrument_0.lastNegativeTime2 = DateTime.Now;
			}
			if ((Math.Abs(tlockInstrument_0.DiffLimit) > 0 && num4 >= (double)tlockInstrument_0.DiffLimit) || !flag4)
			{
				return;
			}
			if (ReverseTrading)
			{
				num4 = 0.0 - num4;
			}
			if (num6 > 0 && ((int_38 == 0 && (DateTime.Now - tlockInstrument_0.lastNegativeTime1).TotalMilliseconds > (double)num6) || (int_38 == 1 && (DateTime.Now - tlockInstrument_0.lastNegativeTime2).TotalMilliseconds > (double)num6)))
			{
				return;
			}
			_ = DateTime.Now;
			string text3 = Class439.smethod_0(-435373624) + fXSession.SessionName + Class439.smethod_0(-435364357) + @class.ordSide_0.ToString() + Class439.smethod_0(-435370020) + num4.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435406984) + num5.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370077) + text2 + Class439.smethod_0(-435406984) + tlockInstrument_0.Comment + Class439.smethod_0(-435370097) + num.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + num11.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370134) + double_8.ToString(Class439.smethod_0(-435409133) + tlockInstrument_0.Digits) + Class439.smethod_0(-435412735) + num9.ToString(Class439.smethod_0(-435409133) + tlockInstrument_0.Digits) + Class439.smethod_0(-435370115) + double_9.ToString(Class439.smethod_0(-435409133) + tlockInstrument_0.Digits) + Class439.smethod_0(-435412735) + num10.ToString(Class439.smethod_0(-435409133) + tlockInstrument_0.Digits) + Class439.smethod_0(-435370172) + num12.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + num13.ToString(Class439.smethod_0(-435367051));
			int num16 = 0;
			int num17 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				if (GClass86.smethod_2(list[i].Comment, @class.string_1) && list[i].Symbol == @class.string_0)
				{
					num16++;
				}
			}
			for (int j = 0; j < list2.Count; j++)
			{
				if (GClass86.smethod_2(list2[j].Comment, @class.string_1) && list2[j].Symbol == @class.string_2)
				{
					num17++;
				}
			}
			if (num16 != num17 || (PauseBtwArbOrders > 0 && (DateTime.Now - OrderSentTime).TotalSeconds < (double)PauseBtwArbOrders) || list.Exists(@class.method_0) || list2.Exists(@class.method_1))
			{
				return;
			}
			FXOrder fXOrder = list.Where(@class.method_2).OrderBy(Class692.class692_0.method_1).FirstOrDefault();
			if (fXOrder != null)
			{
				if (fXOrder.IsVirtual || fXOrder.ClientOrderId != string.Empty || fXOrder.HiddenStopLoss > 0.01 || (MinOrdLifetime > 0 && (DateTime.Now - fXOrder.CreationDate).TotalSeconds < (double)MinOrdLifetime))
				{
					return;
				}
				if (tlockInstrument_0.MinPips > 0)
				{
					double value = ((fXOrder.Side != 0) ? ((fXOrder.FillPrice - num10) / Math.Pow(10.0, -tlockInstrument_0.Digits)) : ((num9 - fXOrder.FillPrice) / Math.Pow(10.0, -tlockInstrument_0.Digits)));
					if (Math.Abs(value) < (double)tlockInstrument_0.MinPips)
					{
						return;
					}
				}
				fXOrder.Manual = false;
				if (int_38 == 0)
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
				double num18 = num14 * Math.Pow(10.0, -tlockInstrument_0.Digits);
				fXOrder2.RequestedPrice = num15;
				if (flag)
				{
					fXOrder2.Type = ordType.LIMIT;
					fXOrder2.TimeInForce = ordTimeInForce.FOK;
					if (fXOrder2.Side == ordSide.BUY)
					{
						fXOrder2.LimitPrice = num15 + num18;
					}
					else
					{
						fXOrder2.LimitPrice = num15 - num18;
					}
					if (text == Class439.smethod_0(-435410784))
					{
						fXOrder2.TimeInForce = ordTimeInForce.FOK;
					}
					if (text == Class439.smethod_0(-435410754))
					{
						fXOrder2.TimeInForce = ordTimeInForce.IOC;
					}
				}
				else
				{
					fXOrder2.Type = ordType.MARKET;
				}
				fXOrder2.Slippage = num14;
				fXOrder2.CreationDate = DateTime.Now;
				fXOrder.TimeSent = DateTime.Now;
				if (int_38 == 0)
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
					fXOrder2.StrategyId = label;
					if (!(fXSession.TradeSession as GInterface0).CloseOrder(fXOrder2))
					{
						fXOrder.ClientOrderId = string.Empty;
						if (int_38 == 0)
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
						if (int_38 == 0)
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
					Math.Round(num9 - num14 * Math.Pow(10.0, -tlockInstrument_0.Digits), tlockInstrument_0.Digits);
					if (@class.ordSide_0 == ordSide.BUY)
					{
						Math.Round(num10 + num14 * Math.Pow(10.0, -tlockInstrument_0.Digits), tlockInstrument_0.Digits);
					}
					if (int_38 == 0)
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
				int num19 = Environment.TickCount - tickCount;
				WriteLog(text3 + Class439.smethod_0(-435370196) + num19 + Class439.smethod_0(-435380512));
			}
			else
			{
				if (!flag3 || num16 >= MaxOrdersOnInstrument || num17 >= MaxOrdersOnInstrument)
				{
					return;
				}
				FXOrder fXOrder3 = new FXOrder();
				fXOrder3.TimeSent = DateTime.Now;
				fXOrder3.Symbol = @class.string_0;
				fXOrder3.Volume = volume;
				fXOrder3.Side = @class.ordSide_0;
				if (tlockInstrument_0.initialSide != Class439.smethod_0(-435340194) && ((int_38 == 0 && ((fXOrder3.Side == ordSide.BUY && tlockInstrument_0.initialSide != InitialDirection.BuyOn1.ToString()) || (fXOrder3.Side == ordSide.SELL && tlockInstrument_0.initialSide != InitialDirection.SellOn1.ToString()))) || (int_38 == 1 && ((fXOrder3.Side == ordSide.BUY && tlockInstrument_0.initialSide != InitialDirection.SellOn1.ToString()) || (fXOrder3.Side == ordSide.SELL && tlockInstrument_0.initialSide != InitialDirection.BuyOn1.ToString())))))
				{
					return;
				}
				double num20 = num14 * Math.Pow(10.0, -tlockInstrument_0.Digits);
				fXOrder3.RequestedPrice = num15;
				if (flag)
				{
					fXOrder3.Type = ordType.LIMIT;
					fXOrder3.TimeInForce = ordTimeInForce.FOK;
					if (fXOrder3.Side == ordSide.BUY)
					{
						fXOrder3.LimitPrice = num15 + num20;
					}
					else
					{
						fXOrder3.LimitPrice = num15 - num20;
					}
					if (text == Class439.smethod_0(-435410784))
					{
						fXOrder3.TimeInForce = ordTimeInForce.FOK;
					}
					if (text == Class439.smethod_0(-435410754))
					{
						fXOrder3.TimeInForce = ordTimeInForce.IOC;
					}
				}
				else
				{
					fXOrder3.Type = ordType.MARKET;
				}
				fXOrder3.Slippage = num14;
				fXOrder3.CreationDate = DateTime.Now;
				if (int_38 == 0)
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
				double num21 = (double)HardSLFactor * tlockInstrument_0.StopLoss;
				double num22 = (double)HardSLFactor * tlockInstrument_0.TakeProfit;
				if (fXOrder3.Side == ordSide.BUY)
				{
					if (num21 != 0.0)
					{
						realStopLoss = fXOrder3.RequestedPrice - num21 * Math.Pow(10.0, -tlockInstrument_0.Digits);
					}
					if (num22 != 0.0)
					{
						realTakeProfit = fXOrder3.RequestedPrice + num22 * Math.Pow(10.0, -tlockInstrument_0.Digits);
					}
				}
				else
				{
					if (num21 != 0.0)
					{
						realStopLoss = fXOrder3.RequestedPrice + num21 * Math.Pow(10.0, -tlockInstrument_0.Digits);
					}
					if (num22 != 0.0)
					{
						realTakeProfit = fXOrder3.RequestedPrice - num22 * Math.Pow(10.0, -tlockInstrument_0.Digits);
					}
				}
				fXOrder3.RealTakeProfit = realTakeProfit;
				fXOrder3.RealStopLoss = realStopLoss;
				fXOrder3.StrategyId = label;
				if (!(fXSession.TradeSession as GInterface0).SendOrder(fXOrder3))
				{
					if (int_38 == 0)
					{
						tlockInstrument_0.ProcessingOrder1 = false;
					}
					else
					{
						tlockInstrument_0.ProcessingOrder2 = false;
					}
					WriteLog(Class439.smethod_0(-435367331));
				}
				else if (int_38 == 0)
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
				int num23 = Environment.TickCount - tickCount2;
				WriteLog(text3 + Class439.smethod_0(-435370196) + num23 + Class439.smethod_0(-435380512));
			}
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435370192) + ex.Message);
		}
	}

	public bool CloseOrderByMarket(TLockInstrument instr, int index, FXOrder OpenOrder)
	{
		Class691 @class = new Class691();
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
			fXOrder.StrategyId = label;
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
			string nameForInstrument = GetNameForInstrument(instr.Name1, suffix1, MappingList1, useSlash1);
			string nameForInstrument2 = GetNameForInstrument(instr.Name2, suffix2, MappingList2, useSlash2);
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

	public bool CheckForCloseAll(TLockInstrument instr)
	{
		if (instr.processingCloseAll)
		{
			return true;
		}
		instr.processingCloseAll = true;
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
					if (i < list.Count - 1)
					{
						Thread.Sleep(PauseBtwArbOrders * 1000);
					}
				}
			}
			if (list.Count > 0)
			{
				Thread.Sleep(PauseBtwArbOrders * 1000);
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
					if (j < list2.Count - 1)
					{
						Thread.Sleep(PauseBtwArbOrders * 1000);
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
					if (GClass86.smethod_2(item.Comment, lstInstruments[i].Comment) && item.Symbol == GetNameForInstrument(lstInstruments[i].Name1, suffix1, MappingList1, useSlash1))
					{
						list.Add(item);
					}
				}
				foreach (FXOrder item2 in lstOpenedOrders2)
				{
					if (GClass86.smethod_2(item2.Comment, lstInstruments[i].Comment) && item2.Symbol == GetNameForInstrument(lstInstruments[i].Name2, suffix2, MappingList2, useSlash2))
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
					if (GClass86.smethod_2(item.Comment, lstInstruments[i].Comment) && item.Symbol == GetNameForInstrument(lstInstruments[i].Name1, suffix1, MappingList1, useSlash1))
					{
						list.Add(item);
					}
				}
				foreach (FXOrder item2 in lstOpenedOrders2)
				{
					if (GClass86.smethod_2(item2.Comment, lstInstruments[i].Comment) && item2.Symbol == GetNameForInstrument(lstInstruments[i].Name2, suffix2, MappingList2, useSlash2))
					{
						list2.Add(item2);
					}
				}
				if (list.Count == 1 && list2.Count == 0)
				{
					FXOrder fXOrder = list[0];
					bool flag = PauseBtwArbOrders == 0 || (PauseBtwArbOrders > 0 && (DateTime.Now - fXOrder.CreationDate).TotalMilliseconds > (double)((PauseBtwArbOrders + 2) * 1000));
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
				bool flag2 = PauseBtwArbOrders == 0 || (PauseBtwArbOrders > 0 && (DateTime.Now - fXOrder2.CreationDate).TotalMilliseconds > (double)((PauseBtwArbOrders + 2) * 1000));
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
		Class687 @class = new Class687();
		@class.cryptoLockStrategy_0 = this;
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
					WriteLog(Class439.smethod_0(-435372007) + lstInstruments[@class.int_0].Name1 + Class439.smethod_0(-435406984) + lstInstruments[@class.int_0].Comment + Class439.smethod_0(-435312606));
					lstInstruments[@class.int_0].CloseAll = true;
					CheckForCloseAll(lstInstruments[@class.int_0]);
				}
			}
			@class.int_0++;
		}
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
					array = MappingList[num].Split('=');
					if (array.Length == 2 && array[0] == text)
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
		errorCounter = 0;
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
			method_13();
			lstInstrument.randomShiftOpen = int_36;
		}
		foreach (FXOrder item in lstOpenedOrders1)
		{
			item.ClientOrderId = string.Empty;
		}
		foreach (FXOrder item2 in lstOpenedOrders2)
		{
			item2.ClientOrderId = string.Empty;
		}
		useSlash1 = SlowSession1 != null && SlowSession1.QuotesSession != null && (SlowSession1.QuotesSession as GInterface0).SymbolsList.Exists(Class692.class692_0.method_2);
		useSlash2 = SlowSession2 != null && SlowSession2.QuotesSession != null && (SlowSession2.QuotesSession as GInterface0).SymbolsList.Exists(Class692.class692_0.method_3);
		RefreshAutoMapping();
		int_34 = 0;
		int_35 = 0;
		method_12();
		Task.Run((Action)method_16);
		if (!randomLots)
		{
			return;
		}
		WriteLog(Class439.smethod_0(-435302389));
		foreach (TLockInstrument lstInstrument2 in lstInstruments)
		{
			if (lstInstrument2.Enabled)
			{
				double lots = (lstInstrument2.Lots1 = getRandomLot());
				lstInstrument2.Lots2 = lots;
			}
		}
	}

	private void method_12()
	{
		method_13();
		method_14();
	}

	private void method_13()
	{
		if (randomTimeCorrection)
		{
			int_36 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
		}
		else
		{
			int_36 = 0;
		}
	}

	private void method_14()
	{
		if (randomTimeCorrection)
		{
			int_37 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
		}
		else
		{
			int_37 = 0;
		}
	}

	private void method_15()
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
			string nameForInstrument = GetNameForInstrument(lstInstrument.Name1, suffix1, MappingList1, useSlash1);
			string nameForInstrument2 = GetNameForInstrument(lstInstrument.Name2, suffix2, MappingList2, useSlash2);
			bool flag = false;
			foreach (FXOrder item in lstOpenedOrders1)
			{
				if (GClass86.smethod_2(item.Comment, lstInstrument.Comment) && item.Symbol == nameForInstrument)
				{
					flag = true;
				}
			}
			foreach (FXOrder item2 in lstOpenedOrders2)
			{
				if (GClass86.smethod_2(item2.Comment, lstInstrument.Comment) && item2.Symbol == nameForInstrument2)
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
				WriteLog(Class439.smethod_0(-435325629) + randomLot.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435312610) + lstInstrument.Name1);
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
		method_15();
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
		CheckForCloseLocks();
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

	public void WriteLog(string LogRecord)
	{
		int num = 0;
		while (num < 4)
		{
			num++;
			try
			{
				string text = DateTime.Now.ToString(Class439.smethod_0(-435406209));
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
		string nameForInstrument = GetNameForInstrument(instr.Name1, suffix1, MappingList1, useSlash1);
		string nameForInstrument2 = GetNameForInstrument(instr.Name2, suffix2, MappingList2, useSlash2);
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

	public double GetTotalEquity()
	{
		if (SlowSession1 != null && SlowSession1 == SlowSession2 && SlowSession1.QuotesSession != null)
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
		if (SlowSession1 != null && SlowSession1 == SlowSession2 && SlowSession1.QuotesSession != null)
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
		new Thread(method_17).Start();
	}

	public double getCurrentPnL()
	{
		double num = PnL;
		try
		{
			if (lstOpenedOrders1.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders1).Sum((Func<FXOrder, double>)Class692.class692_0.method_4);
			}
			if (lstOpenedOrders2.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders2).Sum((Func<FXOrder, double>)Class692.class692_0.method_5);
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

	private void method_16()
	{
		method_4(cancellationTokenSource_0.Token);
	}

	private void method_17()
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			string nameForInstrument = GetNameForInstrument(lstInstruments[i].Name1, suffix1, MappingList1, useSlash1);
			string nameForInstrument2 = GetNameForInstrument(lstInstruments[i].Name2, suffix2, MappingList2, useSlash2);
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
