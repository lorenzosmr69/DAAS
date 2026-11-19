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
using TradingAPI.MT4Server;
using mtapi.mt5;

namespace DAAS.Strategies.BrightDuo;

public partial class BrightDuoStrategy : GInterface3
{
	private sealed class Class564
	{
		public FXOrder fxorder_0;

		public int int_0;

		public FXSession fxsession_0;

		public FXOrder fxorder_1;

		public int int_1;

		public BrightDuoInstrument brightDuoInstrument_0;

		public BrightDuoStrategy brightDuoStrategy_0;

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
					brightDuoInstrument_0.ProcessingOrder1 = false;
					brightDuoInstrument_0.tempId1 = string.Empty;
				}
				else
				{
					brightDuoInstrument_0.ProcessingOrder2 = false;
					brightDuoInstrument_0.tempId2 = string.Empty;
				}
				brightDuoStrategy_0.WriteLog(Class439.smethod_0(-435367331));
			}
			else
			{
				list_0.Add(fxorder_1);
				if (int_1 == 2)
				{
					brightDuoInstrument_0.tempId1 = fxorder_1.ClientOrderId;
				}
				else
				{
					brightDuoInstrument_0.tempId2 = fxorder_1.ClientOrderId;
				}
				fxorder_0.ClientOrderId = fxorder_1.ClientOrderId;
			}
		}
	}

	private sealed class Class565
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

		internal bool method_10(BrightDuoInstrument brightDuoInstrument_0)
		{
			return brightDuoInstrument_0.tempId1 == fxorder_0.ClientOrderId;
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

		internal bool method_17(BrightDuoInstrument brightDuoInstrument_0)
		{
			return brightDuoInstrument_0.tempId2 == fxorder_0.ClientOrderId;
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

	private sealed class Class566
	{
		public FXOrder fxorder_0;

		public string string_0;

		public Class570 class570_0;

		internal bool method_0(FXOrder fxorder_1)
		{
			if (fxorder_1.Comment == class570_0.brightDuoInstrument_0.Comment && fxorder_1.Symbol == string_0)
			{
				return fxorder_1.Side == fxorder_0.Side;
			}
			return false;
		}
	}

	private sealed class Class567
	{
		public FXOrder fxorder_0;

		internal bool method_0(BrightDuoInstrument brightDuoInstrument_0)
		{
			return brightDuoInstrument_0.tempId2 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class568
	{
		public FXOrder fxorder_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == fxorder_0.Symbol;
		}
	}

	[Serializable]
	private sealed class Class569
	{
		public static readonly Class569 class569_0 = new Class569();

		public static Predicate<GClass47> predicate_0;

		public static Predicate<GClass47> predicate_1;

		public static Comparison<BrightDuoInstrument> comparison_0;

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

		internal int method_2(BrightDuoInstrument brightDuoInstrument_0, BrightDuoInstrument brightDuoInstrument_1)
		{
			return brightDuoInstrument_0.Name.CompareTo(brightDuoInstrument_1.Name);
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

	private sealed class Class570
	{
		public BrightDuoInstrument brightDuoInstrument_0;
	}

	private sealed class Class571
	{
		public FXOrder fxorder_0;

		internal bool method_0(BrightDuoInstrument brightDuoInstrument_0)
		{
			return brightDuoInstrument_0.tempId1 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class572
	{
		public ordSide ordSide_0;

		public Class574 class574_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == class574_0.string_1 && fxorder_0.Symbol == class574_0.string_0)
			{
				return fxorder_0.Side == ordSide_0;
			}
			return false;
		}
	}

	private sealed class Class573
	{
		public BrightDuoInstrument brightDuoInstrument_0;

		public BrightDuoStrategy brightDuoStrategy_0;

		internal void method_0()
		{
			brightDuoStrategy_0.OpenInitialLock(brightDuoInstrument_0, background: true);
		}
	}

	private sealed class Class574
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

	private sealed class Class575
	{
		public FXOrder fxorder_0;

		public FXOrder fxorder_1;

		public int int_0;

		public FXSession fxsession_0;

		public FXOrder fxorder_2;

		public int int_1;

		public BrightDuoInstrument brightDuoInstrument_0;

		public BrightDuoStrategy brightDuoStrategy_0;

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
					brightDuoInstrument_0.ProcessingOrder2 = false;
				}
				else
				{
					brightDuoInstrument_0.ProcessingOrder1 = false;
				}
				brightDuoStrategy_0.WriteLog(Class439.smethod_0(-435367331));
			}
			else
			{
				fxorder_0.ClientOrderId = fxorder_2.ClientOrderId;
				fxorder_1.CloseOrderId = fxorder_2.ClientOrderId;
				if (int_1 == 1)
				{
					brightDuoInstrument_0.tempId2 = fxorder_2.ClientOrderId;
				}
				else
				{
					brightDuoInstrument_0.tempId1 = fxorder_2.ClientOrderId;
				}
				list_0.Add(fxorder_2);
			}
		}
	}

	private List<PendingAlert> list_0;

	private double double_0;

	private bool bool_0;

	private bool bool_1 = true;

	private string string_0 = string.Empty;

	private StrategyStatus strategyStatus_0 = StrategyStatus.Stopped;

	private StrategyType strategyType_0 = StrategyType.BrightDuo;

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

	public List<BrightDuoInstrument> lstInstruments;

	public List<string> ActivityLog;

	public List<string> MappingList1;

	public List<string> MappingList2;

	private string string_4 = string.Empty;

	private string string_5 = string.Empty;

	private string string_6 = string.Empty;

	private string string_7 = string.Empty;

	private bool bool_8;

	private TimeSpan timeSpan_0 = TimeSpan.Zero;

	private TimeSpan timeSpan_1 = TimeSpan.Zero;

	private int int_4;

	private int int_5;

	private int int_6 = 2;

	private int int_7 = 60;

	private int int_8;

	private bool bool_9;

	private int int_9 = 2;

	private int int_10 = 60;

	private int int_11;

	private bool bool_10;

	private bool bool_11;

	private bool bool_12;

	private string string_8 = Class439.smethod_0(-435410784);

	private string string_9 = Class439.smethod_0(-435410784);

	private bool bool_13;

	private bool bool_14;

	private string string_10 = Class439.smethod_0(-435410784);

	private string string_11 = Class439.smethod_0(-435410784);

	private bool bool_15;

	private bool bool_16;

	private bool bool_17 = true;

	private bool bool_18;

	private bool bool_19;

	private bool bool_20;

	private TimeSpan timeSpan_2 = new TimeSpan(0, 0, 0);

	private int int_12 = 3;

	private int int_13 = 3;

	private int int_14 = 3;

	private bool bool_21;

	private int int_15 = 180;

	private bool bool_22;

	private int int_16 = 180;

	private int int_17 = 5;

	private int int_18 = 5;

	private int int_19;

	private int int_20;

	private bool bool_23;

	private double double_1;

	private int int_21;

	private int int_22;

	private int int_23;

	private bool bool_24;

	private bool bool_25;

	private int int_24;

	private bool bool_26;

	private int int_25;

	private bool bool_27;

	private int int_26;

	private int int_27;

	private bool bool_28;

	private int int_28;

	private int int_29;

	public bool NewOrder;

	public DateTime OrderSentTime;

	private int int_30;

	private GForm20 gform20_0;

	private object object_0 = new object();

	public DateTime orderLastSentTime1 = DateTime.MinValue;

	public DateTime orderLastSentTime2 = DateTime.MinValue;

	public bool CloseAll;

	private System.Timers.Timer timer_0;

	public bool useSlash1;

	public bool useSlash2;

	private int int_31;

	private int int_32;

	private int int_33;

	private int int_34;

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
			return bool_8;
		}
		[CompilerGenerated]
		set
		{
			bool_8 = value;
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
			return bool_9;
		}
		[CompilerGenerated]
		set
		{
			bool_9 = value;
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
			return bool_10;
		}
		[CompilerGenerated]
		set
		{
			bool_10 = value;
		}
	}

	public bool OpenWithLimitOrders1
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

	public bool CloseWithLimitOrders1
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
			return bool_13;
		}
		[CompilerGenerated]
		set
		{
			bool_13 = value;
		}
	}

	public bool CloseWithLimitOrders2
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
			return bool_15;
		}
		[CompilerGenerated]
		set
		{
			bool_15 = value;
		}
	}

	public bool CloseOnTuesday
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

	public bool CloseOnWednesday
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

	public bool CloseOnThursday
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

	public bool CloseOnFriday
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

	public bool CloseOnSaturday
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
			return bool_21;
		}
		[CompilerGenerated]
		set
		{
			bool_21 = value;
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

	public bool CloseLock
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

	public int CloseDelay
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

	public int MaxLockAttempts1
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

	public int MaxLockAttempts2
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

	public int MaxDelay1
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

	public int MaxDelay2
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

	public bool EnableEquityControl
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
			return int_21;
		}
		[CompilerGenerated]
		set
		{
			int_21 = value;
		}
	}

	public int MaxEquityLossValue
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

	public int EquityLowBarrrier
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

	public bool CheckSpreads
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

	public bool CloseLocks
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

	public int HardSLFactor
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

	public bool sendExecutionTimeAlerts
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

	public int maxExecutionTime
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

	public bool randomTimeCorrection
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

	public int randomTimeCorrectionFrom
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

	public int randomTimeCorrectionTo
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

	public bool randomPauseCorrection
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

	public int randomPauseCorrectionFrom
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

	public int randomPauseCorrectionTo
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

	public BrightDuoStrategy(List<PendingAlert> _pendingAlerts)
	{
		pendingAlerts = _pendingAlerts;
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		lstInstruments = new List<BrightDuoInstrument>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		ActivityLog = new List<string>();
		label = Class439.smethod_0(-435367407) + Guid.NewGuid().ToString();
		label = Class439.smethod_0(-435366431) + Guid.NewGuid().ToString();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		TimeSpan timeSpan = DateTime.Now - DateTime.UtcNow;
		CloseTime = new TimeSpan(0, 20, 30, 0) + timeSpan;
	}

	public BrightDuoStrategy(BrightDuoStrategy srcStrategy)
	{
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		lstInstruments = new List<BrightDuoInstrument>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		ActivityLog = new List<string>();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		PropertyInfo[] properties = typeof(BrightDuoStrategy).GetProperties();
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
			lstInstruments.Add(new BrightDuoInstrument(srcStrategy.lstInstruments[j]));
		}
		CreateMappingList(MappingList1, Mapping1);
		CreateMappingList(MappingList2, Mapping2);
		RefreshAutoMapping();
		pendingAlerts = srcStrategy.pendingAlerts;
	}

	public void editParameters(List<object> arbStrategies, List<FXSession> SessionsList, string Permissions, GClass57 pGlobalTranslater)
	{
		if (gform20_0 == null)
		{
			gform20_0 = new GForm20(this, Permissions, SessionsList, pGlobalTranslater);
			if (Permissions[15] == '1')
			{
				gform20_0.Icon = Class492.smethod_3();
			}
			if (Permissions[21] == '1')
			{
				gform20_0.Icon = Class492.smethod_12();
			}
			if (Permissions[24] == '1')
			{
				gform20_0.Icon = Class492.smethod_10();
			}
			gform20_0.FormClosed += gform20_0_FormClosed;
			gform20_0.Show();
		}
		else
		{
			if (gform20_0.WindowState == FormWindowState.Minimized)
			{
				gform20_0.WindowState = FormWindowState.Normal;
			}
			gform20_0.BringToFront();
		}
	}

	private void gform20_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform20_0 = null;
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
			CloseLock = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366390), Class439.smethod_0(-435404847)).ToString());
			CloseDelay = Math.Max(int.Parse(registryKey.GetValue(Class439.smethod_0(-435366374), Class439.smethod_0(-435366340)).ToString()), 60);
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
			TPDelay1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365791), Class439.smethod_0(-435408758)).ToString());
			TPDelay2 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365776), Class439.smethod_0(-435408758)).ToString());
			CloseWithSL1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365821), Class439.smethod_0(-435404847)).ToString());
			CloseWithSL2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365802), Class439.smethod_0(-435404847)).ToString());
			PnL = double.Parse(registryKey.GetValue(Class439.smethod_0(-435365851), Class439.smethod_0(-435408758)).ToString());
			randomTimeCorrection = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365837), Class439.smethod_0(-435404847)).ToString());
			randomTimeCorrectionFrom = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365858), Class439.smethod_0(-435408758)).ToString());
			randomTimeCorrectionTo = int.Parse(registryKey.GetValue(Class439.smethod_0(-435364871), Class439.smethod_0(-435408758)).ToString());
			randomPauseCorrection = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435364902), Class439.smethod_0(-435404847)).ToString());
			randomPauseCorrectionFrom = int.Parse(registryKey.GetValue(Class439.smethod_0(-435364954), Class439.smethod_0(-435408758)).ToString());
			randomPauseCorrectionTo = int.Parse(registryKey.GetValue(Class439.smethod_0(-435364986), Class439.smethod_0(-435408758)).ToString());
			method_13(Key);
			method_15(Key);
			CreateMappingList(MappingList1, Mapping1);
			CreateMappingList(MappingList2, Mapping2);
			RefreshAutoMapping();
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
			registryKey.SetValue("AutoMapping", AutoMapping);
			registryKey.SetValue(Class439.smethod_0(-435366149), Mapping2);
			registryKey.SetValue(Class439.smethod_0(-435366198), UseNewsFilter);
			registryKey.SetValue(Class439.smethod_0(-435366178), EnableEquityControl);
			registryKey.SetValue(Class439.smethod_0(-435366236), TotalInitialEquity);
			registryKey.SetValue(Class439.smethod_0(-435366259), MaxEquityLossPercent);
			registryKey.SetValue(Class439.smethod_0(-435366296), MaxEquityLossValue);
			registryKey.SetValue(Class439.smethod_0(-435366287), EquityLowBarrrier);
			registryKey.SetValue(Class439.smethod_0(-435366311), ReopenLock);
			registryKey.SetValue(Class439.smethod_0(-435366354), ReopenDelay);
			registryKey.SetValue(Class439.smethod_0(-435366390), CloseLock);
			registryKey.SetValue(Class439.smethod_0(-435366374), CloseDelay);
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
			registryKey.SetValue(Class439.smethod_0(-435365791), TPDelay1);
			registryKey.SetValue(Class439.smethod_0(-435365776), TPDelay2);
			registryKey.SetValue(Class439.smethod_0(-435365821), CloseWithSL1);
			registryKey.SetValue(Class439.smethod_0(-435365802), CloseWithSL2);
			registryKey.SetValue(Class439.smethod_0(-435365851), PnL);
			registryKey.SetValue(Class439.smethod_0(-435365837), randomTimeCorrection);
			registryKey.SetValue(Class439.smethod_0(-435365858), randomTimeCorrectionFrom);
			registryKey.SetValue(Class439.smethod_0(-435364871), randomTimeCorrectionTo);
			registryKey.SetValue(Class439.smethod_0(-435364902), randomPauseCorrection);
			registryKey.SetValue(Class439.smethod_0(-435364954), randomPauseCorrectionFrom);
			registryKey.SetValue(Class439.smethod_0(-435364986), randomPauseCorrectionTo);
			method_12(Key);
			method_14(Key);
			GClass30.smethod_12(label, ActivityLog, Class439.smethod_0(-435360175), bool_0: false);
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435365076) + ex.Message);
		}
	}

	public bool ProcessOrder(FXSession session, FXOrder order)
	{
		Class565 @class = new Class565();
		@class.fxorder_0 = order;
		if (session != SlowSession1 && session != SlowSession2)
		{
			return false;
		}
		FXOrder fXOrder = null;
		FXOrder fXOrder2 = null;
		FXOrder fXOrder3 = null;
		FXOrder fXOrder4 = null;
		BrightDuoInstrument brightDuoInstrument = null;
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
				fXOrder2 = lstOpenedOrders1.FirstOrDefault(@class.method_6);
				list = lstOpenedOrders1;
				list2 = lstOpenedOrders2;
				list3 = lstHistoryOrders1;
				list4 = lstHistoryOrders2;
			}
			if (flag2)
			{
				fXOrder2 = lstOpenedOrders2.FirstOrDefault(@class.method_7);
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
				fXOrder3 = lstOpenedOrders2.FirstOrDefault(@class.method_9);
				brightDuoInstrument = lstInstruments.FirstOrDefault(@class.method_10);
				fXOrder2 = ((fXOrder3 != null) ? lstOpenedOrders1.FirstOrDefault(@class.method_12) : lstOpenedOrders1.FirstOrDefault(@class.method_11));
			}
			if (@class.fxorder_0.APIclientId != string.Empty)
			{
				fXOrder4 = lstOpenedOrders1.FirstOrDefault(@class.method_13);
			}
			if (fXOrder2 == null)
			{
				fXOrder2 = lstOpenedOrders1.FirstOrDefault(@class.method_14);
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
				fXOrder3 = lstOpenedOrders1.FirstOrDefault(@class.method_16);
				brightDuoInstrument = lstInstruments.FirstOrDefault(@class.method_17);
				fXOrder2 = ((fXOrder3 != null) ? lstOpenedOrders2.FirstOrDefault(@class.method_19) : lstOpenedOrders2.FirstOrDefault(@class.method_18));
			}
			if (@class.fxorder_0.APIclientId != string.Empty)
			{
				fXOrder4 = lstOpenedOrders2.FirstOrDefault(@class.method_20);
			}
			if (fXOrder2 == null)
			{
				fXOrder2 = lstOpenedOrders2.FirstOrDefault(@class.method_21);
			}
			list = lstOpenedOrders2;
			list2 = lstOpenedOrders1;
			list3 = lstHistoryOrders2;
			list4 = lstHistoryOrders1;
		}
		if (@class.fxorder_0.Status == ordStatus.MODIFIED && fXOrder4 != null)
		{
			fXOrder4.APIclientId = string.Empty;
			fXOrder4.RealStopLoss = @class.fxorder_0.StopPrice;
			fXOrder4.RealTakeProfit = @class.fxorder_0.LimitPrice;
			WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder4.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder4.Symbol + Class439.smethod_0(-435365148) + @class.fxorder_0.StopPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365179) + @class.fxorder_0.LimitPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365163));
			return true;
		}
		if (@class.fxorder_0.Status == ordStatus.MODIFIED && fXOrder2 != null)
		{
			fXOrder2.StopPrice = @class.fxorder_0.StopPrice;
			WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder2.Symbol + Class439.smethod_0(-435365192) + @class.fxorder_0.StopPrice.ToString(Class439.smethod_0(-435410750)) + Class439.smethod_0(-435365163));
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
			if (brightDuoInstrument != null)
			{
				if (flag)
				{
					brightDuoInstrument.ProcessingOrder1 = false;
					brightDuoInstrument.tempId1 = string.Empty;
				}
				else
				{
					brightDuoInstrument.ProcessingOrder2 = false;
					brightDuoInstrument.tempId2 = string.Empty;
				}
				if (flag && @class.fxorder_0.Status == ordStatus.FILLED)
				{
					int_31 = 0;
				}
				if (flag2 && @class.fxorder_0.Status == ordStatus.FILLED)
				{
					int_32 = 0;
				}
				if (@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365303)))
				{
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365288));
					enabled = false;
				}
			}
			if (brightDuoInstrument != null && fXOrder2 != null && fXOrder2.Manual)
			{
				if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
				{
					if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
					{
						errorCounter++;
					}
					fXOrder2.ClientOrderId = string.Empty;
					fXOrder2.CloseOrderId = string.Empty;
					fXOrder2.Manual = false;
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
					int executionTimeClose = (int)(DateTime.Now - fXOrder2.TimeSent).TotalMilliseconds;
					fXOrder2.ExecutionTimeClose = executionTimeClose;
					if (sendExecutionTimeAlerts && fXOrder2.ExecutionTimeClose >= maxExecutionTime)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), fXOrder2.ExecutionTimeClose, maxExecutionTime)));
					}
					fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
					fXOrder2.CloseDate = DateTime.Now;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder2.Symbol + Class439.smethod_0(-435364578) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435364624) + fXOrder2.ExecutionTimeClose + Class439.smethod_0(-435364642));
					if (@class.fxorder_0.Profit != 0.0)
					{
						PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
					}
					else
					{
						fXOrder2.smethod_5(session, 1.0);
						fXOrder2.smethod_6(session, flag ? brightDuoInstrument.Comission1 : brightDuoInstrument.Comission2);
						PnL += fXOrder2.Profit;
					}
					list3.Add(fXOrder2);
					list.Remove(fXOrder2);
					NewOrder = true;
					return true;
				}
			}
			if (brightDuoInstrument != null && fXOrder2 == null && fXOrder != null && fXOrder.Manual)
			{
				if (@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED)
				{
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
					errorCounter++;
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
					int num = 0;
					int slippageOpen = 0;
					if (fXOrder != null)
					{
						slippageOpen = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -brightDuoInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -brightDuoInstrument.Digits))));
						num = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
					}
					@class.fxorder_0.SlippageOpen = slippageOpen;
					@class.fxorder_0.ExecutionTimeOpen = num;
					@class.fxorder_0.Comment = brightDuoInstrument.Comment;
					@class.fxorder_0.LockOrderId = Class439.smethod_0(-435364651);
					if (sendExecutionTimeAlerts && num >= maxExecutionTime)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), fXOrder2.ExecutionTimeOpen, maxExecutionTime)));
					}
					if (@class.fxorder_0.FilledQty > 0.0)
					{
						@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
					}
					list.Add(@class.fxorder_0);
					@class.fxorder_0.ClientOrderId = string.Empty;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364698) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen + Class439.smethod_0(-435364789));
					method_6(session, @class.fxorder_0, brightDuoInstrument);
					return true;
				}
			}
			if (brightDuoInstrument != null)
			{
				if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
				{
					if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
					{
						errorCounter++;
					}
					if (fXOrder2 == null && fXOrder3 == null && fXOrder != null)
					{
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
					}
					if (@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435410300)) || @class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435364397)))
					{
						WriteLog(Class439.smethod_0(-435364433));
						enabled = false;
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
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364800) + fXOrder2.ExchangeOrderId + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
						if (fXOrder2.errorCounter > 10 && (session.quoteConnectionType == SessionType.MT4 || session.quoteConnectionType == SessionType.MT5))
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364800) + fXOrder2.ExchangeOrderId + Class439.smethod_0(-435364784));
							list.Remove(fXOrder2);
						}
					}
					if (fXOrder3 != null)
					{
						if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)) && !@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365349)))
						{
							fXOrder3.errorCounter++;
						}
						fXOrder3.ClientOrderId = string.Empty;
						fXOrder3.CloseOrderId = string.Empty;
						fXOrder3.Manual = false;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
						if (MaxLockAttempts1 > 0 && fXOrder3.errorCounter >= MaxLockAttempts1)
						{
							WriteLog(string.Format(Class439.smethod_0(-435364834), fXOrder3.errorCounter));
							brightDuoInstrument.Enabled = false;
							fXOrder3.errorCounter = 0;
						}
					}
					return true;
				}
				if ((@class.fxorder_0.Status == ordStatus.FILLED || (@class.fxorder_0.Status == ordStatus.PARTIALY_FILLED && session.quoteConnectionType == SessionType.MT5)) && fXOrder3 != null)
				{
					errorCounter = 0;
					int num2 = 0;
					int num3 = 0;
					if (fXOrder != null)
					{
						num3 = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -brightDuoInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -brightDuoInstrument.Digits))));
						num2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
						if (sendExecutionTimeAlerts && num2 >= maxExecutionTime)
						{
							pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), num2, maxExecutionTime)));
						}
					}
					if (fXOrder2 != null)
					{
						if (@class.fxorder_0.FilledQty == fXOrder2.Volume)
						{
							fXOrder2.SlippageClose = num3;
							fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
							fXOrder2.CloseDate = DateTime.Now;
							fXOrder2.Profit = @class.fxorder_0.Profit;
							fXOrder2.ExecutionTimeClose = num2;
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder2.Symbol + Class439.smethod_0(-435363879) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + brightDuoInstrument.Digits) + Class439.smethod_0(-435363918) + fXOrder2.ExecutionTimeClose + Class439.smethod_0(-435363943) + num3 + Class439.smethod_0(-435364789));
							list3.Add(fXOrder2);
							list.Remove(fXOrder2);
							if (@class.fxorder_0.Profit != 0.0)
							{
								PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
							}
							else
							{
								fXOrder2.smethod_5(session, 1.0);
								fXOrder2.smethod_6(session, flag ? brightDuoInstrument.Comission1 : brightDuoInstrument.Comission2);
								PnL += fXOrder2.Profit;
							}
						}
						else
						{
							FXOrder fXOrder5 = new FXOrder(fXOrder2);
							fXOrder5.SlippageClose = num3;
							fXOrder5.ClosePrice = @class.fxorder_0.FillPrice;
							fXOrder5.CloseDate = DateTime.Now;
							fXOrder5.Profit = @class.fxorder_0.Profit;
							fXOrder5.Volume = @class.fxorder_0.FilledQty;
							fXOrder5.ExecutionTimeClose = num2;
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435363997) + @class.fxorder_0.FilledQty + Class439.smethod_0(-435363970) + fXOrder2.Volume + Class439.smethod_0(-435364021) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder2.Symbol + Class439.smethod_0(-435363879) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + brightDuoInstrument.Digits) + Class439.smethod_0(-435363918) + fXOrder2.ExecutionTimeClose + Class439.smethod_0(-435363943) + num3 + Class439.smethod_0(-435364789));
							if (@class.fxorder_0.Profit != 0.0)
							{
								PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
							}
							else
							{
								fXOrder5.smethod_5(session, 1.0);
								fXOrder5.smethod_6(session, flag ? brightDuoInstrument.Comission1 : brightDuoInstrument.Comission2);
								PnL += fXOrder5.Profit;
							}
							list3.Add(fXOrder5);
							fXOrder2.Volume -= Math.Round(@class.fxorder_0.FilledQty, 2);
							fXOrder2.ClientOrderId = string.Empty;
							fXOrder2.LockOrderId = string.Empty;
							fXOrder2.CloseOrderId = string.Empty;
							if (@class.fxorder_0.Comment.Contains(Class439.smethod_0(-435364007)))
							{
								fXOrder2.ExchangeOrderId = @class.fxorder_0.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
							}
							if (Math.Abs(fXOrder2.Volume) <= 0.001)
							{
								list.Remove(fXOrder2);
							}
						}
						if (fXOrder3.IsVirtual)
						{
							fXOrder3.ClosePrice = @class.fxorder_0.FillPrice;
							fXOrder3.smethod_5((session == SlowSession1) ? SlowSession2 : SlowSession1, 1.0);
							WriteLog(Class439.smethod_0(-435364012) + fXOrder3.ExchangeOrderId.ToString() + Class439.smethod_0(-435364088) + fXOrder3.Profit.ToString(Class439.smethod_0(-435364124)));
							list2.Remove(fXOrder3);
							list4.Add(fXOrder3);
						}
					}
					else
					{
						@class.fxorder_0.SlippageOpen = num3;
						@class.fxorder_0.ExecutionTimeOpen = num2;
						@class.fxorder_0.Comment = brightDuoInstrument.Comment;
						@class.fxorder_0.LockOrderId = fXOrder3.ExchangeOrderId;
						if (@class.fxorder_0.FilledQty > 0.0)
						{
							@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
						}
						list.Add(@class.fxorder_0);
						@class.fxorder_0.ClientOrderId = string.Empty;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364109) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + num3 + Class439.smethod_0(-435364789));
						method_6(session, @class.fxorder_0, brightDuoInstrument);
						if (fXOrder3.IsVirtual)
						{
							fXOrder3.ClosePrice = @class.fxorder_0.FillPrice;
							fXOrder3.smethod_5((session == SlowSession1) ? SlowSession2 : SlowSession1, 1.0);
							WriteLog(Class439.smethod_0(-435364012) + fXOrder3.ExchangeOrderId.ToString() + Class439.smethod_0(-435364088) + fXOrder3.Profit.ToString(Class439.smethod_0(-435364124)));
							list2.Remove(fXOrder3);
						}
						else
						{
							fXOrder3.errorCounter = 0;
							fXOrder3.ClientOrderId = string.Empty;
							fXOrder3.Manual = false;
							fXOrder3.HiddenStopLoss = 0.0;
							fXOrder3.HiddenTakeProfit = 0.0;
							fXOrder3.LockOrderId = @class.fxorder_0.ExchangeOrderId;
							WriteLog(Class439.smethod_0(-435364139) + fXOrder3.ExchangeOrderId + Class439.smethod_0(-435364185) + @class.fxorder_0.ExchangeOrderId);
						}
					}
					NewOrder = true;
					return true;
				}
				if ((@class.fxorder_0.Status == ordStatus.FILLED || (@class.fxorder_0.Status == ordStatus.PARTIALY_FILLED && session.quoteConnectionType == SessionType.MT5)) && fXOrder2 != null)
				{
					errorCounter = 0;
					int executionTimeClose2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
					fXOrder2.ExecutionTimeClose = executionTimeClose2;
					int slippageClose = 0;
					if (brightDuoInstrument != null)
					{
						slippageClose = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -brightDuoInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -brightDuoInstrument.Digits))));
					}
					if (sendExecutionTimeAlerts && fXOrder2.ExecutionTimeClose >= maxExecutionTime)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), fXOrder2.ExecutionTimeClose, maxExecutionTime)));
					}
					if (@class.fxorder_0.FilledQty == fXOrder2.Volume)
					{
						fXOrder2.SlippageClose = slippageClose;
						fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
						fXOrder2.CloseDate = DateTime.Now;
						fXOrder2.Profit = @class.fxorder_0.Profit;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder2.Symbol + Class439.smethod_0(-435364218) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + brightDuoInstrument.Digits) + Class439.smethod_0(-435363918) + fXOrder2.ExecutionTimeClose + Class439.smethod_0(-435363943) + slippageClose + Class439.smethod_0(-435364789));
						list3.Add(fXOrder2);
						list.Remove(fXOrder2);
						if (@class.fxorder_0.Profit != 0.0)
						{
							PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
						}
						else
						{
							fXOrder2.smethod_5(session, 1.0);
							fXOrder2.smethod_6(session, flag ? brightDuoInstrument.Comission1 : brightDuoInstrument.Comission2);
							PnL += fXOrder2.Profit;
						}
					}
					else
					{
						FXOrder fXOrder6 = new FXOrder(fXOrder2);
						fXOrder6.SlippageClose = slippageClose;
						fXOrder6.ClosePrice = @class.fxorder_0.FillPrice;
						fXOrder6.CloseDate = DateTime.Now;
						fXOrder6.Profit = @class.fxorder_0.Profit;
						fXOrder6.Volume = @class.fxorder_0.FilledQty;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435363997) + @class.fxorder_0.FilledQty + Class439.smethod_0(-435363970) + fXOrder2.Volume + Class439.smethod_0(-435364021) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder2.Symbol + Class439.smethod_0(-435364218) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + brightDuoInstrument.Digits) + Class439.smethod_0(-435363918) + fXOrder2.ExecutionTimeClose + Class439.smethod_0(-435363943) + slippageClose + Class439.smethod_0(-435364789));
						if (@class.fxorder_0.Profit != 0.0)
						{
							PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
						}
						else
						{
							fXOrder6.smethod_5(session, 1.0);
							fXOrder6.smethod_6(session, flag ? brightDuoInstrument.Comission1 : brightDuoInstrument.Comission2);
							PnL += fXOrder6.Profit;
						}
						list3.Add(fXOrder6);
						fXOrder2.Volume -= @class.fxorder_0.FilledQty;
						fXOrder2.ClientOrderId = string.Empty;
						fXOrder2.LockOrderId = string.Empty;
						fXOrder2.level = 0;
						fXOrder2.CloseOrderId = string.Empty;
						if (@class.fxorder_0.Comment.Contains(Class439.smethod_0(-435364007)))
						{
							fXOrder2.ExchangeOrderId = @class.fxorder_0.Comment.Replace(Class439.smethod_0(-435364007), string.Empty);
						}
						if (Math.Abs(fXOrder2.Volume) < 0.001)
						{
							list3.Add(fXOrder2);
							list.Remove(fXOrder2);
						}
					}
					double double_ = @class.fxorder_0.FilledQty;
					double double_2 = (flag ? brightDuoInstrument.MinLot1 : brightDuoInstrument.MinLot2);
					double double_3 = (flag ? brightDuoInstrument.LotStep1 : brightDuoInstrument.LotStep2);
					ordSide ordSide_ = ((fXOrder2.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
					if (brightDuoInstrument.trailingOptions1.Enabled && double_ > 0.0)
					{
						method_0(list, @class.fxorder_0, 1, ordSide_, brightDuoInstrument, double_2, double_3, ref double_);
					}
					if (brightDuoInstrument.trailingOptions2.Enabled && double_ > 0.0)
					{
						method_0(list, @class.fxorder_0, 2, ordSide_, brightDuoInstrument, double_2, double_3, ref double_);
					}
					if (brightDuoInstrument.trailingOptions3.Enabled && double_ > 0.0)
					{
						method_0(list, @class.fxorder_0, 3, ordSide_, brightDuoInstrument, double_2, double_3, ref double_);
					}
					NewOrder = true;
					return true;
				}
				if ((@class.fxorder_0.Status == ordStatus.FILLED || (@class.fxorder_0.Status == ordStatus.CANCELED && @class.fxorder_0.FilledQty > 0.0)) && fXOrder2 == null)
				{
					errorCounter = 0;
					int slippageOpen2 = 0;
					if (fXOrder != null)
					{
						int executionTimeOpen = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
						@class.fxorder_0.ExecutionTimeOpen = executionTimeOpen;
						slippageOpen2 = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -brightDuoInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -brightDuoInstrument.Digits))));
					}
					if (sendExecutionTimeAlerts && @class.fxorder_0.ExecutionTimeOpen >= maxExecutionTime)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), fXOrder2.ExecutionTimeOpen, maxExecutionTime)));
					}
					@class.fxorder_0.SlippageOpen = slippageOpen2;
					@class.fxorder_0.Comment = brightDuoInstrument.Comment;
					if (@class.fxorder_0.FilledQty > 0.0)
					{
						@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
					}
					@class.fxorder_0.ClientOrderId = string.Empty;
					list.Add(@class.fxorder_0);
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364228) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364109) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen2 + Class439.smethod_0(-435364789));
					NewOrder = true;
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private void method_0(List<FXOrder> list_1, FXOrder fxorder_0, int int_35, ordSide ordSide_0, BrightDuoInstrument brightDuoInstrument_0, double double_2, double double_3, ref double double_4)
	{
		OrderManagmentOptions orderManagmentOptions = brightDuoInstrument_0.trailingOptions1;
		if (int_35 == 1)
		{
			orderManagmentOptions = brightDuoInstrument_0.trailingOptions1;
		}
		if (int_35 == 2)
		{
			orderManagmentOptions = brightDuoInstrument_0.trailingOptions2;
		}
		if (int_35 == 3)
		{
			orderManagmentOptions = brightDuoInstrument_0.trailingOptions3;
		}
		FXOrder fXOrder = new FXOrder(fxorder_0);
		double lots = fxorder_0.FilledQty * (double)orderManagmentOptions.PercentsToClose / 100.0;
		fXOrder.Volume = FXOrder.NormalizeLots(lots, double_3, double_2);
		if (fXOrder.Volume > double_4)
		{
			fXOrder.Volume = double_4;
		}
		double_4 -= fXOrder.Volume;
		fXOrder.ExchangeOrderId = fXOrder.ExchangeOrderId + Class439.smethod_0(-435364235) + int_35;
		fXOrder.errorCounter = 0;
		fXOrder.ClientOrderId = string.Empty;
		fXOrder.Manual = false;
		fXOrder.HiddenStopLoss = 0.0;
		fXOrder.HiddenTakeProfit = 0.0;
		fXOrder.Comment = brightDuoInstrument_0.Comment;
		fXOrder.Side = ordSide_0;
		fXOrder.IsVirtual = true;
		fXOrder.level = int_35;
		WriteLog(Class439.smethod_0(-435364286) + fXOrder.ToString() + Class439.smethod_0(-435364259));
		list_1.Add(fXOrder);
		method_5(fXOrder, brightDuoInstrument_0, int_35);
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
				if (!lstInstruments[i].Enabled || (lstInstruments[i].MaxSpreadSlow1 > 0.0 && lstInstruments[i].CurrSpreadSlow1 >= lstInstruments[i].MaxSpreadSlow1) || (lstInstruments[i].MaxSpreadSlow2 > 0.0 && lstInstruments[i].CurrSpreadSlow2 >= lstInstruments[i].MaxSpreadSlow2) || (lstInstruments[i].MaxSpreadFast > 0.0 && lstInstruments[i].CurrSpreadFast >= lstInstruments[i].MaxSpreadFast))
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
						Class573 @class = new Class573();
						@class.brightDuoStrategy_0 = this;
						OrderSentTime = DateTime.Now;
						WriteLog(Class439.smethod_0(-435364320) + lstInstruments[i].Name + Class439.smethod_0(-435406984) + lstInstruments[i].Comment + Class439.smethod_0(-435406992));
						@class.brightDuoInstrument_0 = lstInstruments[i];
						new Thread(@class.method_0).Start();
						method_10();
						lstInstruments[i].randomShiftOpen = int_33;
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

	public void OpenInitialLock(BrightDuoInstrument instr, bool background = false)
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
				ordSide side = ordSide.SELL;
				ordSide side2 = ordSide.BUY;
				if (new Random().Next(0, 2) == 0)
				{
					side = ordSide.BUY;
					side2 = ordSide.SELL;
				}
				if (instr.initialSide == InitialDirection.SellOn1.ToString())
				{
					side = ordSide.SELL;
					side2 = ordSide.BUY;
				}
				if (instr.initialSide == InitialDirection.BuyOn1.ToString())
				{
					side = ordSide.BUY;
					side2 = ordSide.SELL;
				}
				FXOrder fXOrder = new FXOrder();
				fXOrder.Symbol = tradingNameForInstrument;
				fXOrder.Volume = instr.InitialLot * instr.LotMultiplier1;
				fXOrder.Side = side;
				fXOrder.RequestedPrice = ((fXOrder.Side == ordSide.BUY) ? symbolByName.double_5 : symbolByName.double_4);
				fXOrder.Type = ordType.MARKET;
				fXOrder.Slippage = 0.0;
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
				int num = 0;
				if (randomPauseCorrection && randomPauseCorrectionTo > 0)
				{
					num = new Random(Guid.NewGuid().GetHashCode()).Next(randomPauseCorrectionFrom, randomPauseCorrectionTo);
				}
				if (PauseBtwArbOrders > 0)
				{
					Thread.Sleep((PauseBtwArbOrders + num) * 1000);
				}
				if (enabled && status != StrategyStatus.Stopped)
				{
					FXOrder fXOrder2 = new FXOrder();
					fXOrder2.Symbol = tradingNameForInstrument2;
					fXOrder2.Volume = instr.InitialLot * instr.LotMultiplier2;
					fXOrder2.Side = side2;
					fXOrder2.RequestedPrice = ((fXOrder2.Side == ordSide.BUY) ? symbolByName2.double_5 : symbolByName2.double_4);
					fXOrder2.Type = ordType.MARKET;
					fXOrder2.Slippage = 0.0;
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
		if (int_31 > 1 || int_32 > 1)
		{
			WriteLog(Class439.smethod_0(-435371794));
			enabled = false;
			int_31 = 0;
			int_32 = 0;
		}
		using (List<FXOrder>.Enumerator enumerator1 = lstOpenedOrders1.GetEnumerator())
		{
			while (enumerator1.MoveNext())
			{
				Class571 @class = new Class571();
				@class.fxorder_0 = enumerator1.Current;
				if ((@class.fxorder_0.ClientOrderId != string.Empty || @class.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - @class.fxorder_0.TimeSent).TotalSeconds > 120.0)
				{
					int_31++;
					WriteLog(Class439.smethod_0(-435371861) + @class.fxorder_0.ExchangeOrderId.ToString());
					if ((Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).gclass32_0.bool_2)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435371897), Class439.smethod_0(-435364538) + label + Class439.smethod_0(-435371883) + @class.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371967)));
					}
					@class.fxorder_0.ClientOrderId = string.Empty;
					@class.fxorder_0.CloseOrderId = string.Empty;
					@class.fxorder_0.errorCounter++;
					BrightDuoInstrument brightDuoInstrument = lstInstruments.FirstOrDefault(@class.method_0);
					if (brightDuoInstrument != null)
					{
						brightDuoInstrument.ProcessingOrder1 = false;
						brightDuoInstrument.tempId1 = string.Empty;
					}
				}
			}
		}
		using List<FXOrder>.Enumerator enumerator = lstOpenedOrders2.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Class567 class2 = new Class567();
			class2.fxorder_0 = enumerator.Current;
			if ((class2.fxorder_0.ClientOrderId != string.Empty || class2.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - class2.fxorder_0.TimeSent).TotalSeconds > 120.0)
			{
				int_32++;
				WriteLog(Class439.smethod_0(-435371861) + class2.fxorder_0.ExchangeOrderId.ToString());
				if ((Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).gclass32_0.bool_2)
				{
					pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435371897), Class439.smethod_0(-435364538) + label + Class439.smethod_0(-435371883) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371967)));
				}
				class2.fxorder_0.ClientOrderId = string.Empty;
				class2.fxorder_0.CloseOrderId = string.Empty;
				class2.fxorder_0.errorCounter++;
				BrightDuoInstrument brightDuoInstrument2 = lstInstruments.FirstOrDefault(class2.method_0);
				if (brightDuoInstrument2 != null)
				{
					brightDuoInstrument2.ProcessingOrder2 = false;
					brightDuoInstrument2.tempId2 = string.Empty;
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
		TimeSpan timeSpan = CloseTime + TimeSpan.FromSeconds(int_34);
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

	public void CheckForCloseLocks()
	{
		if (!enabled || !CloseLock)
		{
			return;
		}
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			bool flag = false;
			if (!lstInstruments[i].Enabled)
			{
				continue;
			}
			if (CloseDelay > 0)
			{
				List<FXOrder> openedOrdersByInstrument = GetOpenedOrdersByInstrument(lstInstruments[i]);
				if (openedOrdersByInstrument.Count > 1 && openedOrdersByInstrument.All(method_16) && lstInstruments[i].CurrSpreadSlow1 <= lstInstruments[i].MaxSpreadSlow1 && lstInstruments[i].CurrSpreadSlow2 <= lstInstruments[i].MaxSpreadSlow2)
				{
					flag = true;
				}
			}
			if (flag && !lstInstruments[i].CloseAll)
			{
				WriteLog(Class439.smethod_0(-435372007) + lstInstruments[i].Name + Class439.smethod_0(-435406984) + lstInstruments[i].Comment + Class439.smethod_0(-435371035));
				lstInstruments[i].CloseAll = true;
				CheckForCloseAll(lstInstruments[i]);
			}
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
		foreach (BrightDuoInstrument lstInstrument in lstInstruments)
		{
			if (!(lstInstrument.MaxSpreadSlow1 > 0.0) || lstInstrument.CurrSpreadSlow1 < lstInstrument.MaxSpreadSlow1)
			{
				if (lstInstrument.MaxSpreadSlow2 > 0.0 && !(lstInstrument.CurrSpreadSlow2 < lstInstrument.MaxSpreadSlow2))
				{
					return true;
				}
				continue;
			}
			return true;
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

	public void ProcessTick(FXSession session, GClass47 Symbol)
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
			if (AutoMapping)
			{
				RefreshAutoMappingIfDue();
			}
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

	public int ordersCount()
	{
		return lstOpenedOrders1.Count + lstOpenedOrders2.Count;
	}

	private void method_2(FXSession fxsession_0, FXOrder fxorder_0, int int_35, BrightDuoInstrument brightDuoInstrument_0, List<FXOrder> list_1, FXOrder fxorder_1, int int_36)
	{
		Class564 @class = new Class564();
		@class.fxorder_0 = fxorder_1;
		@class.int_0 = int_36;
		@class.fxsession_0 = fxsession_0;
		@class.fxorder_1 = fxorder_0;
		@class.int_1 = int_35;
		@class.brightDuoInstrument_0 = brightDuoInstrument_0;
		@class.brightDuoStrategy_0 = this;
		@class.list_0 = list_1;
		new Thread(@class.method_0).Start();
	}

	private void method_3(FXSession fxsession_0, FXOrder fxorder_0, int int_35, BrightDuoInstrument brightDuoInstrument_0, List<FXOrder> list_1, FXOrder fxorder_1, FXOrder fxorder_2, int int_36)
	{
		Class575 @class = new Class575();
		@class.fxorder_0 = fxorder_1;
		@class.fxorder_1 = fxorder_2;
		@class.int_0 = int_36;
		@class.fxsession_0 = fxsession_0;
		@class.fxorder_2 = fxorder_0;
		@class.int_1 = int_35;
		@class.brightDuoInstrument_0 = brightDuoInstrument_0;
		@class.brightDuoStrategy_0 = this;
		@class.list_0 = list_1;
		new Thread(@class.method_0).Start();
	}

	private void method_4(int int_35, BrightDuoInstrument brightDuoInstrument_0, string string_12, double double_2, double double_3)
	{
		Class570 @class = new Class570();
		@class.brightDuoInstrument_0 = brightDuoInstrument_0;
		if (!enabled || @class.brightDuoInstrument_0.CloseAll || !@class.brightDuoInstrument_0.Enabled || !AllConnected())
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
		if (int_35 == 1)
		{
			list = lstOpenedOrders1;
			list2 = lstOpenedOrders2;
			fXSession = SlowSession1;
			fXSession2 = SlowSession2;
			_ = suffix1;
			empty = suffix2;
			list4 = MappingList2;
			list3 = lstOrdersSent2;
			flag = useSlash2;
			num = TPDelay1;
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
			list3 = lstOrdersSent1;
			flag = useSlash1;
			num = TPDelay2;
		}
		try
		{
			double num2 = Math.Pow(10.0, -@class.brightDuoInstrument_0.Digits - 1);
			double num3 = (double_2 - double_3) / Math.Pow(10.0, -@class.brightDuoInstrument_0.Digits);
			for (int i = 0; i < list.Count; i++)
			{
				Class566 class2 = new Class566();
				class2.class570_0 = @class;
				class2.fxorder_0 = list[i];
				lock (class2.fxorder_0.lockObj)
				{
					if (class2.fxorder_0.Symbol != string_12 || class2.fxorder_0.ClientOrderId != string.Empty || class2.fxorder_0.LockOrderId != string.Empty || !class2.fxorder_0.IsVirtual || !GClass86.smethod_2(class2.fxorder_0.Comment, class2.class570_0.brightDuoInstrument_0.Comment) || class2.class570_0.brightDuoInstrument_0.ProcessingOrder1 || class2.class570_0.brightDuoInstrument_0.ProcessingOrder2)
					{
						continue;
					}
					double num4;
					double num5;
					if (class2.fxorder_0.Side == ordSide.BUY)
					{
						num4 = double_3;
						num5 = (double_3 - class2.fxorder_0.FillPrice) / Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits);
					}
					else
					{
						num4 = double_2;
						num5 = (class2.fxorder_0.FillPrice - double_2) / Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits);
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
					OrderManagmentOptions orderManagmentOptions = class2.class570_0.brightDuoInstrument_0.trailingOptions1;
					if (class2.fxorder_0.level == 1)
					{
						orderManagmentOptions = class2.class570_0.brightDuoInstrument_0.trailingOptions1;
					}
					if (class2.fxorder_0.level == 2)
					{
						orderManagmentOptions = class2.class570_0.brightDuoInstrument_0.trailingOptions2;
					}
					if (class2.fxorder_0.level == 3)
					{
						orderManagmentOptions = class2.class570_0.brightDuoInstrument_0.trailingOptions3;
					}
					bool flag2 = class2.fxorder_0.HiddenStopLoss > 1E-05 && ((class2.fxorder_0.Side == ordSide.BUY && !(class2.fxorder_0.HiddenStopLoss < num4)) || (class2.fxorder_0.Side == ordSide.SELL && class2.fxorder_0.HiddenStopLoss <= num4));
					bool flag3 = class2.fxorder_0.HiddenTakeProfit > 1E-05 && ((class2.fxorder_0.Side == ordSide.BUY && !(num4 < class2.fxorder_0.HiddenTakeProfit)) || (class2.fxorder_0.Side == ordSide.SELL && num4 <= class2.fxorder_0.HiddenTakeProfit));
					bool flag4 = orderManagmentOptions.OrderLifeTime > 0 && (DateTime.Now - class2.fxorder_0.CreationDate).TotalSeconds >= (double)orderManagmentOptions.OrderLifeTime;
					if (!(flag2 || flag3 || flag4))
					{
						goto IL_0a5f;
					}
					string text = Class439.smethod_0(-435371318);
					string text2 = string.Empty;
					if (flag4)
					{
						text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371305);
					}
					if (flag2)
					{
						text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371341) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435371362) + num4.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435371397) + num3.ToString(Class439.smethod_0(-435409158));
					}
					if (flag3)
					{
						text2 = text2 + text + Class439.smethod_0(-435371324) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435371455) + class2.fxorder_0.HiddenTakeProfit.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435371362) + num4.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435371397) + num3.ToString(Class439.smethod_0(-435409158));
					}
					int num6 = 0;
					for (int j = 0; j < list.Count; j++)
					{
						if (list[j].Symbol == string_12 && GClass86.smethod_2(list[j].Comment, class2.class570_0.brightDuoInstrument_0.Comment))
						{
							num6++;
						}
					}
					class2.string_0 = GetTradingNameForInstrument(class2.class570_0.brightDuoInstrument_0, empty, list4, flag);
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
						double volume = class2.fxorder_0.Volume;
						if (int_35 == 1)
						{
							class2.class570_0.brightDuoInstrument_0.ProcessingOrder2 = true;
							volume = class2.class570_0.brightDuoInstrument_0.LotMultiplier2 * volume / class2.class570_0.brightDuoInstrument_0.LotMultiplier1;
						}
						else
						{
							class2.class570_0.brightDuoInstrument_0.ProcessingOrder1 = true;
							volume = class2.class570_0.brightDuoInstrument_0.LotMultiplier1 * volume / class2.class570_0.brightDuoInstrument_0.LotMultiplier2;
						}
						OrderSentTime = DateTime.Now;
						if (num > 0 && flag3)
						{
							WriteLog(text2);
							method_3(fXSession2, fXOrder2, int_35, class2.class570_0.brightDuoInstrument_0, list3, class2.fxorder_0, fXOrder, num);
							continue;
						}
						if (!(fXSession2.TradeSession as GInterface0).CloseOrderPart(fXOrder2, volume))
						{
							class2.fxorder_0.ClientOrderId = string.Empty;
							fXOrder.CloseOrderId = string.Empty;
							if (int_35 == 1)
							{
								class2.class570_0.brightDuoInstrument_0.ProcessingOrder2 = false;
							}
							else
							{
								class2.class570_0.brightDuoInstrument_0.ProcessingOrder1 = false;
							}
							WriteLog(Class439.smethod_0(-435367331));
							continue;
						}
						class2.fxorder_0.ClientOrderId = fXOrder2.ClientOrderId;
						fXOrder.CloseOrderId = fXOrder2.ClientOrderId;
						if (int_35 == 1)
						{
							class2.class570_0.brightDuoInstrument_0.tempId2 = fXOrder2.ClientOrderId;
						}
						else
						{
							class2.class570_0.brightDuoInstrument_0.tempId1 = fXOrder2.ClientOrderId;
						}
						list3.Add(fXOrder2);
						WriteLog(text2);
						continue;
					}
					WriteLog(Class439.smethod_0(-435371486) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371509));
					list.Remove(class2.fxorder_0);
					goto IL_0a5f;
					IL_0a5f:
					int num7 = Math.Abs((int)orderManagmentOptions.MinProfit);
					int num8 = (int)orderManagmentOptions.PipsForMinProfit;
					int num9 = (int)orderManagmentOptions.TrailingStep;
					int num10 = (int)orderManagmentOptions.StopLoss;
					int num11 = (int)orderManagmentOptions.TakeProfit;
					if (orderManagmentOptions.TrailingUnits == Class439.smethod_0(-435370554))
					{
						num9 = (int)num5 * num9 / 100;
					}
					double num12 = 0.0;
					double num13 = 0.0;
					if (num10 > 0 && class2.fxorder_0.HiddenStopLoss < num2)
					{
						num12 = ((class2.fxorder_0.Side != 0) ? (class2.fxorder_0.FillPrice + (double)num10 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits)) : (class2.fxorder_0.FillPrice - (double)num10 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits)));
						class2.fxorder_0.HiddenStopLoss = num12;
						WriteLog(Class439.smethod_0(-435370543) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370573) + num12.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435370599) + num4.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits));
					}
					if (num11 > 0 && class2.fxorder_0.HiddenTakeProfit < num2)
					{
						num13 = ((class2.fxorder_0.Side != 0) ? (class2.fxorder_0.FillPrice - (double)num11 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits)) : (class2.fxorder_0.FillPrice + (double)num11 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits)));
						class2.fxorder_0.HiddenTakeProfit = num13;
						WriteLog(Class439.smethod_0(-435370656) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370573) + num13.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435370599) + num4.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits));
					}
					if (class2.fxorder_0.HiddenStopLoss > num2 && num9 > 0 && class2.fxorder_0.Side == ordSide.BUY && num5 >= (double)num8 && num5 > (double)class2.fxorder_0.MaxProfit && num4 > class2.fxorder_0.FillPrice + (double)num7 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits) && class2.fxorder_0.HiddenStopLoss < num4 - (double)num9 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = num4 - (double)num9 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits);
						class2.fxorder_0.MaxProfit = (int)num5;
						WriteLog(Class439.smethod_0(-435370686) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435370703) + num4.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits));
					}
					if (class2.fxorder_0.HiddenStopLoss > num2 && num9 > 0 && class2.fxorder_0.Side == ordSide.SELL && num5 >= (double)num8 && num5 > (double)class2.fxorder_0.MaxProfit && num4 < class2.fxorder_0.FillPrice - (double)num7 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits) && class2.fxorder_0.HiddenStopLoss > num4 + (double)num9 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = num4 + (double)num9 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits);
						class2.fxorder_0.MaxProfit = (int)num5;
						WriteLog(Class439.smethod_0(-435370686) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435370703) + num4.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits));
					}
					if (num7 > 0 && num9 == 0 && class2.fxorder_0.Side == ordSide.BUY && num5 >= (double)num8 && num5 >= (double)num7 && class2.fxorder_0.HiddenStopLoss != class2.fxorder_0.FillPrice + (double)num7 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice + (double)num7 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits));
					}
					if (num7 > 0 && num9 == 0 && class2.fxorder_0.Side == ordSide.SELL && num5 >= (double)num8 && num5 >= (double)num7 && class2.fxorder_0.HiddenStopLoss != class2.fxorder_0.FillPrice - (double)num7 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice - (double)num7 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits));
					}
					if (orderManagmentOptions.MinProfit < 0.0 && class2.fxorder_0.Side == ordSide.BUY && num5 >= (double)num8 && num5 >= (double)num7 && class2.fxorder_0.HiddenStopLoss < class2.fxorder_0.FillPrice + (double)num7 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice + (double)num7 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits));
					}
					if (orderManagmentOptions.MinProfit < 0.0 && class2.fxorder_0.Side == ordSide.SELL && num5 >= (double)num8 && num5 >= (double)num7 && class2.fxorder_0.HiddenStopLoss > class2.fxorder_0.FillPrice - (double)num7 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits))
					{
						class2.fxorder_0.HiddenStopLoss = class2.fxorder_0.FillPrice - (double)num7 * Math.Pow(10.0, -class2.class570_0.brightDuoInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + class2.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.fxorder_0.Symbol + Class439.smethod_0(-435370715) + class2.fxorder_0.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits) + Class439.smethod_0(-435370761) + num4.ToString(Class439.smethod_0(-435409133) + class2.class570_0.brightDuoInstrument_0.Digits));
					}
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
		GForm50 gForm = new GForm50(Class439.smethod_0(-435370875));
		if (gForm.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] array = File.ReadAllLines(Class439.smethod_0(-435370885) + gForm.string_0, Encoding.ASCII);
		foreach (string text in array)
		{
			if (!text.Trim().StartsWith(Class439.smethod_0(-435370914)))
			{
				BrightDuoInstrument brightDuoInstrument = new BrightDuoInstrument();
				brightDuoInstrument.ReadFromString(text);
				lstInstruments.Add(brightDuoInstrument);
			}
		}
	}

	private void method_5(FXOrder fxorder_0, BrightDuoInstrument brightDuoInstrument_0, int int_35)
	{
		OrderManagmentOptions orderManagmentOptions = brightDuoInstrument_0.trailingOptions1;
		if (int_35 == 1)
		{
			orderManagmentOptions = brightDuoInstrument_0.trailingOptions1;
		}
		if (int_35 == 2)
		{
			orderManagmentOptions = brightDuoInstrument_0.trailingOptions2;
		}
		if (int_35 == 3)
		{
			orderManagmentOptions = brightDuoInstrument_0.trailingOptions3;
		}
		if (fxorder_0.HiddenStopLoss != 0.0 && fxorder_0.HiddenTakeProfit != 0.0)
		{
			return;
		}
		double hiddenStopLoss = 0.0;
		double hiddenTakeProfit = 0.0;
		double num = orderManagmentOptions.StopLoss;
		double takeProfit = orderManagmentOptions.TakeProfit;
		if (orderManagmentOptions.SpreadSL)
		{
			num *= Math.Max(brightDuoInstrument_0.CurrSpreadSlow1, brightDuoInstrument_0.CurrSpreadSlow2);
		}
		if (fxorder_0.Side == ordSide.BUY)
		{
			if (num != 0.0)
			{
				hiddenStopLoss = fxorder_0.FillPrice - num * Math.Pow(10.0, -brightDuoInstrument_0.Digits);
			}
			if (takeProfit != 0.0)
			{
				hiddenTakeProfit = fxorder_0.FillPrice + takeProfit * Math.Pow(10.0, -brightDuoInstrument_0.Digits);
			}
		}
		else
		{
			if (num != 0.0)
			{
				hiddenStopLoss = fxorder_0.FillPrice + num * Math.Pow(10.0, -brightDuoInstrument_0.Digits);
			}
			if (takeProfit != 0.0)
			{
				hiddenTakeProfit = fxorder_0.FillPrice - takeProfit * Math.Pow(10.0, -brightDuoInstrument_0.Digits);
			}
		}
		fxorder_0.HiddenStopLoss = hiddenStopLoss;
		fxorder_0.HiddenTakeProfit = hiddenTakeProfit;
		WriteLog(Class439.smethod_0(-435364139) + fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fxorder_0.Symbol + Class439.smethod_0(-435370966) + hiddenStopLoss.ToString(Class439.smethod_0(-435409133) + brightDuoInstrument_0.Digits) + Class439.smethod_0(-435371008) + hiddenTakeProfit.ToString(Class439.smethod_0(-435409133) + brightDuoInstrument_0.Digits) + Class439.smethod_0(-435370989));
	}

	private void method_6(FXSession fxsession_0, FXOrder fxorder_0, BrightDuoInstrument brightDuoInstrument_0)
	{
		if (fxorder_0.ClientOrderId != string.Empty || fxorder_0.APIclientId != string.Empty || HardSLFactor == 0 || (fxsession_0 == SlowSession1 && !allowArbitrage1) || (fxsession_0 == SlowSession2 && !allowArbitrage2) || (fxsession_0.tradeConnectionType != SessionType.MT4 && fxsession_0.tradeConnectionType != SessionType.MT5) || (fxorder_0.RealStopLoss != 0.0 && fxorder_0.RealTakeProfit != 0.0))
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = (double)HardSLFactor * brightDuoInstrument_0.trailingOptions1.StopLoss;
		double num4 = (double)HardSLFactor * brightDuoInstrument_0.trailingOptions1.TakeProfit;
		if (fxorder_0.Side == ordSide.BUY)
		{
			if (num3 != 0.0)
			{
				num = fxorder_0.FillPrice - num3 * Math.Pow(10.0, -brightDuoInstrument_0.Digits);
			}
			if (num4 != 0.0)
			{
				num2 = fxorder_0.FillPrice + num4 * Math.Pow(10.0, -brightDuoInstrument_0.Digits);
			}
		}
		else
		{
			if (num3 != 0.0)
			{
				num = fxorder_0.FillPrice + num3 * Math.Pow(10.0, -brightDuoInstrument_0.Digits);
			}
			if (num4 != 0.0)
			{
				num2 = fxorder_0.FillPrice - num4 * Math.Pow(10.0, -brightDuoInstrument_0.Digits);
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

	public void OnFastNewQuote(GClass47 Symbol)
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			string autoName = AutoMapping ? AutoFastInstrument(Symbol.Name) : null;
			if (!(lstInstruments[i].Name == Symbol.Name.Replace(Class439.smethod_0(-435412735), string.Empty)) && !(lstInstruments[i].Name == Symbol.Name) && (autoName == null || lstInstruments[i].Name != autoName))
			{
				continue;
			}
			lstInstruments[i].CurrSpreadFast = (Symbol.double_5 - Symbol.double_4) / Math.Pow(10.0, -lstInstruments[i].Digits);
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
			if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast1).TotalMinutes > (double)OffsetCalcPeriod1)
			{
				lstInstruments[i].TicksFast1.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
			}
			if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast2).TotalMinutes > (double)OffsetCalcPeriod2)
			{
				lstInstruments[i].TicksFast2.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
			}
			if (enabled)
			{
				method_7(lstInstruments[i], Symbol.double_4, Symbol.double_5, 0);
				method_7(lstInstruments[i], Symbol.double_4, Symbol.double_5, 1);
			}
		}
	}

	private void method_7(BrightDuoInstrument brightDuoInstrument_0, double double_2, double double_3, int int_35)
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0 || !brightDuoInstrument_0.Enabled || brightDuoInstrument_0.CloseAll || brightDuoInstrument_0.Comment == string.Empty || (brightDuoInstrument_0.MaxSpreadFast >= 0.0 && brightDuoInstrument_0.CurrSpreadFast >= brightDuoInstrument_0.MaxSpreadFast) || (brightDuoInstrument_0.MaxSpreadSlow1 >= 0.0 && brightDuoInstrument_0.CurrSpreadSlow1 > brightDuoInstrument_0.MaxSpreadSlow1) || (brightDuoInstrument_0.MaxSpreadSlow2 >= 0.0 && brightDuoInstrument_0.CurrSpreadSlow2 > brightDuoInstrument_0.MaxSpreadSlow2) || (TradePause > 0 && (DateTime.Now - orderLastSentTime1).TotalSeconds < (double)TradePause) || (TradePause > 0 && (DateTime.Now - orderLastSentTime2).TotalSeconds < (double)TradePause) || (SlowSession1.AllowedTradeInterval > 0 && (DateTime.Now - orderLastSentTime1).TotalSeconds < (double)SlowSession1.AllowedTradeInterval) || (SlowSession2.AllowedTradeInterval > 0 && (DateTime.Now - orderLastSentTime2).TotalSeconds < (double)SlowSession2.AllowedTradeInterval) || (SlowSession1.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession1.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession1.AllowedTradeInterval) || (SlowSession2.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession2.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession2.AllowedTradeInterval) || (brightDuoInstrument_0.OffsetCalc && (!brightDuoInstrument_0.OffsetsetsRecalculated1 || !brightDuoInstrument_0.OffsetsetsRecalculated2)))
		{
			return;
		}
		if (int_35 == 0)
		{
			if (brightDuoInstrument_0.MinSpreadSlow1 > 0.0 && brightDuoInstrument_0.CurrSpreadSlow1 < brightDuoInstrument_0.MinSpreadSlow1)
			{
				return;
			}
			if (brightDuoInstrument_0.MinSpreadSlow1 < 0.0)
			{
				double num = brightDuoInstrument_0.spreads1.Average();
				if (brightDuoInstrument_0.CurrSpreadSlow1 < num + brightDuoInstrument_0.MinSpreadSlow1)
				{
					return;
				}
			}
			if (!allowArbitrage1)
			{
				return;
			}
		}
		if (int_35 == 1)
		{
			if (brightDuoInstrument_0.MinSpreadSlow2 > 0.0 && brightDuoInstrument_0.CurrSpreadSlow2 < brightDuoInstrument_0.MinSpreadSlow2)
			{
				return;
			}
			if (brightDuoInstrument_0.MinSpreadSlow2 < 0.0)
			{
				double num2 = brightDuoInstrument_0.spreads2.Average();
				if (brightDuoInstrument_0.CurrSpreadSlow2 < num2 + brightDuoInstrument_0.MinSpreadSlow2)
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
			Class574 @class = new Class574();
			FXSession fXSession = null;
			List<FXOrder> list = null;
			List<FXOrder> list2 = null;
			if ((DateTime.Now - brightDuoInstrument_0.lastTickReceiveTime1).TotalSeconds > 30.0 || !((DateTime.Now - brightDuoInstrument_0.lastTickReceiveTime2).TotalSeconds <= 30.0))
			{
				return;
			}
			double num3 = 0.0;
			@class.string_0 = string.Empty;
			@class.string_2 = string.Empty;
			@class.string_1 = string.Empty;
			string text = string.Empty;
			bool flag = false;
			bool flag2 = false;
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
			if (int_35 == 0)
			{
				fXSession = SlowSession1;
				list = lstOpenedOrders1;
				list2 = lstOpenedOrders2;
				num4 = brightDuoInstrument_0.DiffToOpen1;
				num6 = brightDuoInstrument_0.CurrBuyDiff1;
				num7 = brightDuoInstrument_0.CurrSellDiff1;
				num8 = brightDuoInstrument_0.CurrBid1;
				num9 = brightDuoInstrument_0.CurrAsk1;
				num10 = brightDuoInstrument_0.CurrSpreadSlow1;
				@class.string_0 = GetTradingNameForInstrument(brightDuoInstrument_0, suffix1, MappingList1, useSlash1);
				@class.string_2 = GetTradingNameForInstrument(brightDuoInstrument_0, suffix2, MappingList2, useSlash2);
				GClass47 symbolByName = (SlowSession1.QuotesSession as GInterface0).GetSymbolByName(@class.string_0);
				if (symbolByName != null)
				{
					num8 = symbolByName.double_4;
					num9 = symbolByName.double_5;
				}
				num11 = brightDuoInstrument_0.SlowBidOffset1;
				num12 = brightDuoInstrument_0.SlowAskOffset1;
				num13 = brightDuoInstrument_0.Slippage1;
				@class.string_1 = brightDuoInstrument_0.Comment;
				_ = brightDuoInstrument_0.InitialLot;
				_ = brightDuoInstrument_0.LotMultiplier1;
				_ = brightDuoInstrument_0.InitialLot;
				_ = brightDuoInstrument_0.LotMultiplier2;
				_ = OpenWithLimitOrders1;
				flag = CloseWithLimitOrders1;
				_ = LimitOrdersTypeOpen1;
				_ = LimitOrdersTypeClose1;
				flag2 = CloseWithSL1;
				num5 = MaxDelay1;
			}
			else
			{
				fXSession = SlowSession2;
				list = lstOpenedOrders2;
				list2 = lstOpenedOrders1;
				num4 = brightDuoInstrument_0.DiffToOpen2;
				num6 = brightDuoInstrument_0.CurrBuyDiff2;
				num7 = brightDuoInstrument_0.CurrSellDiff2;
				num8 = brightDuoInstrument_0.CurrBid2;
				num9 = brightDuoInstrument_0.CurrAsk2;
				num10 = brightDuoInstrument_0.CurrSpreadSlow2;
				@class.string_0 = GetTradingNameForInstrument(brightDuoInstrument_0, suffix2, MappingList2, useSlash2);
				@class.string_2 = GetTradingNameForInstrument(brightDuoInstrument_0, suffix1, MappingList1, useSlash1);
				GClass47 symbolByName2 = (SlowSession2.QuotesSession as GInterface0).GetSymbolByName(@class.string_0);
				if (symbolByName2 != null)
				{
					num8 = symbolByName2.double_4;
					num9 = symbolByName2.double_5;
				}
				num11 = brightDuoInstrument_0.SlowBidOffset2;
				num12 = brightDuoInstrument_0.SlowAskOffset2;
				num13 = brightDuoInstrument_0.Slippage2;
				@class.string_1 = brightDuoInstrument_0.Comment;
				_ = brightDuoInstrument_0.InitialLot;
				_ = brightDuoInstrument_0.LotMultiplier2;
				_ = brightDuoInstrument_0.InitialLot;
				_ = brightDuoInstrument_0.LotMultiplier1;
				_ = OpenWithLimitOrders2;
				flag = CloseWithLimitOrders2;
				_ = LimitOrdersTypeOpen2;
				_ = LimitOrdersTypeClose2;
				flag2 = CloseWithSL2;
				num5 = MaxDelay2;
			}
			if (!IsTradingPeriod(TimeToStartTrade, TimeToStopTrade) || (UseNewsFilter && ((NewsAction == 0 && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(brightDuoInstrument_0.Name)) || (NewsAction == 1 && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(brightDuoInstrument_0.Name)))) || brightDuoInstrument_0.ProcessingOrder1 || brightDuoInstrument_0.ProcessingOrder2 || brightDuoInstrument_0.tempId1 != string.Empty || brightDuoInstrument_0.tempId2 != string.Empty)
			{
				return;
			}
			bool flag3 = false;
			double num14 = 0.0;
			if (num6 > num4)
			{
				text = Class439.smethod_0(-435419836);
				flag3 = true;
				num3 = num6;
				num14 = num9;
			}
			if (num7 > num4)
			{
				text = Class439.smethod_0(-435419822);
				flag3 = true;
				num3 = num7;
				num14 = num8;
			}
			if (int_35 == 0 && num6 < 0.0 && num7 < 0.0)
			{
				brightDuoInstrument_0.lastNegativeTime1 = DateTime.Now;
			}
			if (int_35 == 1 && num6 < 0.0 && num7 < 0.0)
			{
				brightDuoInstrument_0.lastNegativeTime2 = DateTime.Now;
			}
			if ((Math.Abs(brightDuoInstrument_0.DiffLimit) > 0 && num3 >= (double)brightDuoInstrument_0.DiffLimit) || !flag3 || (num5 > 0 && ((int_35 == 0 && (DateTime.Now - brightDuoInstrument_0.lastNegativeTime1).TotalMilliseconds > (double)num5) || (int_35 == 1 && (DateTime.Now - brightDuoInstrument_0.lastNegativeTime2).TotalMilliseconds > (double)num5))))
			{
				return;
			}
			_ = DateTime.Now;
			string text2 = Class439.smethod_0(-435373624) + fXSession.SessionName + Class439.smethod_0(-435364357) + text + Class439.smethod_0(-435370020) + num3.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435406984) + num4.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370077) + brightDuoInstrument_0.Name + Class439.smethod_0(-435406984) + brightDuoInstrument_0.Comment + Class439.smethod_0(-435370097) + brightDuoInstrument_0.CurrSpreadFast.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + num10.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370134) + double_2.ToString(Class439.smethod_0(-435409133) + brightDuoInstrument_0.Digits) + Class439.smethod_0(-435412735) + num8.ToString(Class439.smethod_0(-435409133) + brightDuoInstrument_0.Digits) + Class439.smethod_0(-435370115) + double_3.ToString(Class439.smethod_0(-435409133) + brightDuoInstrument_0.Digits) + Class439.smethod_0(-435412735) + num9.ToString(Class439.smethod_0(-435409133) + brightDuoInstrument_0.Digits) + Class439.smethod_0(-435370172) + num11.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + num12.ToString(Class439.smethod_0(-435367051));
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
			if (((type == StrategyType.LockCL || type == StrategyType.LockCL2 || type == StrategyType.LockCL3) && num15 == 1) || (type == StrategyType.Lock && num15 > 0) || num15 > 2 || (PauseBtwArbOrders > 0 && (DateTime.Now - OrderSentTime).TotalSeconds < (double)PauseBtwArbOrders) || list.Exists(@class.method_0) || list2.Exists(@class.method_1) || num15 != 2)
			{
				return;
			}
			Class572 class2 = new Class572();
			class2.class574_0 = @class;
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
			fXOrder.Manual = false;
			if (int_35 == 0)
			{
				brightDuoInstrument_0.ProcessingOrder1 = true;
			}
			else
			{
				brightDuoInstrument_0.ProcessingOrder2 = true;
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
			double num16 = num13 * Math.Pow(10.0, -brightDuoInstrument_0.Digits);
			if (fXSession.quoteConnectionType == SessionType.MT4)
			{
				num16 = 0.0;
			}
			fXOrder2.RequestedPrice = num14;
			if (flag && fXSession.tradeConnectionType == SessionType.FIX)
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
				fXOrder2.TimeInForce = ordTimeInForce.FOK;
			}
			else
			{
				fXOrder2.Type = ordType.MARKET;
			}
			fXOrder2.Slippage = num13;
			fXOrder2.CreationDate = DateTime.Now;
			fXOrder.TimeSent = DateTime.Now;
			double num17 = brightDuoInstrument_0.TradingLot * brightDuoInstrument_0.LotMultiplier1;
			if (int_35 == 0)
			{
				num17 = brightDuoInstrument_0.TradingLot * brightDuoInstrument_0.LotMultiplier1;
				brightDuoInstrument_0.ProcessingOrder1 = true;
			}
			else
			{
				brightDuoInstrument_0.ProcessingOrder2 = true;
				num17 = brightDuoInstrument_0.TradingLot * brightDuoInstrument_0.LotMultiplier2;
			}
			if (num17 > fXOrder2.Volume)
			{
				num17 = fXOrder2.Volume;
			}
			OrderSentTime = DateTime.Now;
			int tickCount = Environment.TickCount;
			if (!flag2)
			{
				if (!(fXSession.TradeSession as GInterface0).CloseOrderPart(fXOrder2, num17))
				{
					fXOrder.ClientOrderId = string.Empty;
					if (int_35 == 0)
					{
						brightDuoInstrument_0.ProcessingOrder1 = false;
					}
					else
					{
						brightDuoInstrument_0.ProcessingOrder2 = false;
					}
					WriteLog(Class439.smethod_0(-435367331));
				}
				else
				{
					fXOrder.ClientOrderId = fXOrder2.ClientOrderId;
					if (int_35 == 0)
					{
						orderLastSentTime1 = DateTime.Now;
						lstOrdersSent1.Add(fXOrder2);
						brightDuoInstrument_0.tempId1 = fXOrder2.ClientOrderId;
					}
					else
					{
						orderLastSentTime2 = DateTime.Now;
						lstOrdersSent2.Add(fXOrder2);
						brightDuoInstrument_0.tempId2 = fXOrder2.ClientOrderId;
					}
				}
			}
			else
			{
				if (fXSession.quoteConnectionType != SessionType.MT4)
				{
					return;
				}
				double double_4 = Math.Round(num8 - num13 * Math.Pow(10.0, -brightDuoInstrument_0.Digits), brightDuoInstrument_0.Digits);
				if (text == Class439.smethod_0(-435419836))
				{
					double_4 = Math.Round(num9 + num13 * Math.Pow(10.0, -brightDuoInstrument_0.Digits), brightDuoInstrument_0.Digits);
				}
				(fXSession.TradeSession as GClass28).method_6(fXOrder, double_4);
				if (int_35 == 0)
				{
					brightDuoInstrument_0.tempId1 = fXOrder.ClientOrderId;
					if (fXOrder.ClientOrderId != string.Empty)
					{
						lstOrdersSent1.Add(new FXOrder(fXOrder));
					}
				}
				else
				{
					brightDuoInstrument_0.tempId2 = fXOrder.ClientOrderId;
					if (fXOrder.ClientOrderId != string.Empty)
					{
						lstOrdersSent2.Add(new FXOrder(fXOrder));
					}
				}
			}
			int num18 = Environment.TickCount - tickCount;
			WriteLog(text2 + Class439.smethod_0(-435370196) + num18 + Class439.smethod_0(-435380512));
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435370192) + ex.Message);
		}
	}

	public bool CloseOrderByMarket(BrightDuoInstrument instr, int index, FXOrder OpenOrder)
	{
		Class568 @class = new Class568();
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

	public bool CheckInstrumentCloseAll(BrightDuoInstrument instr, List<FXOrder> ordersToClose1, List<FXOrder> ordersToClose2)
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

	public bool CheckForCloseAll(BrightDuoInstrument instr)
	{
		List<FXOrder> list = new List<FXOrder>();
		List<FXOrder> list2 = new List<FXOrder>();
		if (!CheckInstrumentCloseAll(instr, list, list2))
		{
			return false;
		}
		int num = 0;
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
		return true;
	}

	private void method_8(int int_35)
	{
		FXSession fXSession = ((int_35 == 1) ? SlowSession1 : SlowSession2);
		if (!enabled || fXSession == null || (fXSession.quoteConnectionType != SessionType.MT4 && fXSession.quoteConnectionType != SessionType.MT5) || (fXSession.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		List<FXOrder> list = ((int_35 == 1) ? lstOpenedOrders1 : lstOpenedOrders2);
		for (int i = 0; i < list.Count; i++)
		{
			FXOrder fXOrder = list[i];
			if (fXSession.quoteConnectionType == SessionType.MT4 && GClass13.smethod_8(fXSession.QuotesSession as GClass28, fXOrder, list))
			{
				WriteLog(fXOrder?.ToString() + Class439.smethod_0(-435370322));
				i = -1;
			}
			if (fXSession.quoteConnectionType == SessionType.MT5 && GClass13.smethod_9(fXSession.QuotesSession as GClass31, fXOrder, list))
			{
				WriteLog(fXOrder?.ToString() + Class439.smethod_0(-435370322));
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
		if (!enabled || SlowSession1 == null || SlowSession2 == null || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0)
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
				bool flag2 = PauseBtwArbOrders == 0 || (PauseBtwArbOrders > 0 && (DateTime.Now - fXOrder2.CreationDate).TotalMilliseconds > (double)((PauseBtwArbOrders + 2 + randomPauseCorrectionTo) * 1000));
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
			return (AutoMapping ? AutoSlowName(text, MappingList) : null) ?? result;
		}
		return array[1];
	}

	public string GetTradingNameForInstrument(BrightDuoInstrument instr, string suffix, List<string> MappingList, bool useSlash)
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
				array = MappingList[num].Split('=');
				if (array.Length == 2 && array[0] == text2)
				{
					break;
				}
				num++;
				continue;
			}
			return (AutoMapping ? AutoSlowName(text2, MappingList) : null) ?? result;
		}
		return array[1];
	}

	void GInterface3.showStatistics()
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
		foreach (BrightDuoInstrument lstInstrument in lstInstruments)
		{
			lstInstrument.ProcessingOrder1 = false;
			lstInstrument.ProcessingOrder2 = false;
			lstInstrument.tempId1 = string.Empty;
			lstInstrument.tempId2 = string.Empty;
			lstInstrument.OffsetCalcTimeLast1 = DateTime.MinValue;
			lstInstrument.OffsetCalcTimeLast2 = DateTime.MinValue;
			lstInstrument.CloseAll = false;
			lstInstrument.OffsetsetsRecalculated1 = false;
			lstInstrument.OffsetsetsRecalculated2 = false;
			method_10();
			lstInstrument.randomShiftOpen = int_33;
		}
		foreach (FXOrder item in lstOpenedOrders1)
		{
			item.ClientOrderId = string.Empty;
		}
		foreach (FXOrder item2 in lstOpenedOrders2)
		{
			item2.ClientOrderId = string.Empty;
		}
		useSlash1 = SlowSession1 != null && SlowSession1.QuotesSession != null && (SlowSession1.QuotesSession as GInterface0).SymbolsList.Exists(Class569.class569_0.method_0);
		useSlash2 = SlowSession2 != null && SlowSession2.QuotesSession != null && (SlowSession2.QuotesSession as GInterface0).SymbolsList.Exists(Class569.class569_0.method_1);
		RefreshAutoMapping();
		int_31 = 0;
		int_32 = 0;
		method_9();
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
			int_33 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
		}
		else
		{
			int_33 = 0;
		}
	}

	private void method_11()
	{
		if (randomTimeCorrection)
		{
			int_34 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
		}
		else
		{
			int_34 = 0;
		}
	}

	public void stop()
	{
		status = StrategyStatus.Stopped;
		WriteLog(Class439.smethod_0(-435369476));
		timer_0.Enabled = false;
	}

	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (status == StrategyStatus.Stopped)
		{
			return;
		}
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
			Task.Factory.StartNew(method_17);
		}
		CheckEquity();
		if (!label.Contains(Class439.smethod_0(-435369509)))
		{
			method_8(1);
			method_8(2);
		}
		CheckForOrphanOrders();
		CheckForOpenLocks();
		CheckForHangedOrders();
		CheckForCloseAllTime();
		CheckForCloseLocks();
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

	private void method_12(string string_12)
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

	private void method_13(string string_12)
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

	private void method_14(string string_12)
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			lstInstruments[i].SaveToRegistry(string_12 + Class439.smethod_0(-435412838) + i);
		}
	}

	private void method_15(string string_12)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_12 + Class439.smethod_0(-435412809));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				BrightDuoInstrument brightDuoInstrument = new BrightDuoInstrument();
				brightDuoInstrument.LoadFromRegistry(string_12 + Class439.smethod_0(-435412880) + subKeyNames[i]);
				lstInstruments.Add(brightDuoInstrument);
			}
			lstInstruments.Sort(Class569.class569_0.method_2);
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

	public List<FXOrder> GetOpenedOrdersByInstrument(BrightDuoInstrument instr)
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
		new Thread(method_18).Start();
	}

	public double getCurrentPnL()
	{
		double num = PnL;
		try
		{
			if (lstOpenedOrders1.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders1).Sum((Func<FXOrder, double>)Class569.class569_0.method_3);
			}
			if (lstOpenedOrders2.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders2).Sum((Func<FXOrder, double>)Class569.class569_0.method_4);
			}
		}
		catch
		{
		}
		return num;
	}

	private bool method_16(FXOrder fxorder_0)
	{
		return (DateTime.Now - fxorder_0.CreationDate).TotalSeconds > (double)CloseDelay;
	}

	private void method_17()
	{
		GClass30.smethod_12(label, ActivityLog, string.Empty, bool_0: true);
	}

	private void method_18()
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
