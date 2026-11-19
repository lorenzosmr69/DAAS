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

namespace DAAS.Strategies.BrightTrio;

public partial class BrightTrioStrategy : GInterface3
{
	private sealed class Class576
	{
		public BrightTrioInstrument brightTrioInstrument_0;

		public BrightTrioStrategy brightTrioStrategy_0;

		internal void method_0()
		{
			brightTrioStrategy_0.OpenInitialLock(brightTrioInstrument_0, background: true);
		}
	}

	private sealed class Class577
	{
		public string string_0;

		public string string_1;

		public string string_2;

		public string string_3;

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
			if (fxorder_0.Symbol == string_3 && fxorder_0.Comment == string_1)
			{
				return fxorder_0.IsVirtual;
			}
			return false;
		}
	}

	private sealed class Class578
	{
		public FXOrder fxorder_0;

		internal bool method_0(BrightTrioInstrument brightTrioInstrument_0)
		{
			return brightTrioInstrument_0.Comment == fxorder_0.Comment;
		}
	}

	private sealed class Class579
	{
		public string string_0;

		public List<string> list_0;

		public bool bool_0;

		public Class583 class583_0;

		internal bool method_0(BrightTrioInstrument brightTrioInstrument_0)
		{
			if (brightTrioInstrument_0.Comment == class583_0.fxorder_1.Comment)
			{
				return class583_0.fxorder_1.Symbol == class583_0.brightTrioStrategy_0.GetTradingNameForInstrument(brightTrioInstrument_0, string_0, list_0, bool_0);
			}
			return false;
		}
	}

	private sealed class Class580
	{
		public FXOrder fxorder_0;

		internal bool method_0(BrightTrioInstrument brightTrioInstrument_0)
		{
			return brightTrioInstrument_0.tempId3 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class581
	{
		public FXOrder fxorder_0;

		public int int_0;

		public FXSession fxsession_0;

		public FXOrder fxorder_1;

		public BrightTrioStrategy brightTrioStrategy_0;

		public BrightTrioInstrument brightTrioInstrument_0;

		public List<FXOrder> list_0;

		internal void method_0()
		{
			fxorder_0.ClientOrderId = Class439.smethod_0(-435416498);
			Thread.Sleep(int_0);
			if (!(fxsession_0.TradeSession as GInterface0).SendOrder(fxorder_1))
			{
				fxorder_0.ClientOrderId = string.Empty;
				if (fxsession_0 == brightTrioStrategy_0.SlowSession1)
				{
					brightTrioInstrument_0.ProcessingOrder1 = false;
					brightTrioInstrument_0.tempId1 = string.Empty;
				}
				else if (fxsession_0 == brightTrioStrategy_0.SlowSession2)
				{
					brightTrioInstrument_0.ProcessingOrder2 = false;
					brightTrioInstrument_0.tempId2 = string.Empty;
				}
				else if (fxsession_0 == brightTrioStrategy_0.SlowSession3)
				{
					brightTrioInstrument_0.ProcessingOrder3 = false;
					brightTrioInstrument_0.tempId3 = string.Empty;
				}
				brightTrioStrategy_0.WriteLog(Class439.smethod_0(-435367331));
			}
			else
			{
				list_0.Add(fxorder_1);
				if (fxsession_0 == brightTrioStrategy_0.SlowSession1)
				{
					brightTrioInstrument_0.tempId1 = fxorder_1.ClientOrderId;
				}
				else if (fxsession_0 == brightTrioStrategy_0.SlowSession2)
				{
					brightTrioInstrument_0.tempId2 = fxorder_1.ClientOrderId;
				}
				else if (fxsession_0 == brightTrioStrategy_0.SlowSession3)
				{
					brightTrioInstrument_0.tempId3 = fxorder_1.ClientOrderId;
				}
				fxorder_0.ClientOrderId = fxorder_1.ClientOrderId;
			}
		}
	}

	[Serializable]
	private sealed class Class582
	{
		public static readonly Class582 class582_0 = new Class582();

		public static Predicate<GClass47> predicate_0;

		public static Predicate<GClass47> predicate_1;

		public static Predicate<GClass47> predicate_2;

		public static Comparison<BrightTrioInstrument> comparison_0;

		public static Func<FXOrder, double> func_0;

		public static Func<FXOrder, double> func_1;

		public static Func<FXOrder, double> func_2;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name.Contains(Class439.smethod_0(-435412735));
		}

		internal bool method_1(GClass47 gclass47_0)
		{
			return gclass47_0.Name.Contains(Class439.smethod_0(-435412735));
		}

		internal bool method_2(GClass47 gclass47_0)
		{
			return gclass47_0.Name.Contains(Class439.smethod_0(-435412735));
		}

		internal int method_3(BrightTrioInstrument brightTrioInstrument_0, BrightTrioInstrument brightTrioInstrument_1)
		{
			return brightTrioInstrument_0.Name.CompareTo(brightTrioInstrument_1.Name);
		}

		internal double method_4(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}

		internal double method_5(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}

		internal double method_6(FXOrder fxorder_0)
		{
			return fxorder_0.Profit;
		}
	}

	private sealed class Class583
	{
		public FXOrder fxorder_0;

		public FXOrder fxorder_1;

		public BrightTrioStrategy brightTrioStrategy_0;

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
			return fxorder_2.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_3(BrightTrioInstrument brightTrioInstrument_0)
		{
			return brightTrioInstrument_0.tempId1 == fxorder_0.ClientOrderId;
		}

		internal bool method_4(FXOrder fxorder_2)
		{
			if (fxorder_2.ClientOrderId == fxorder_0.ClientOrderId)
			{
				return fxorder_2.Symbol == fxorder_0.Symbol;
			}
			return false;
		}

		internal bool method_5(FXOrder fxorder_2)
		{
			return fxorder_2.CloseOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_6(FXOrder fxorder_2)
		{
			return fxorder_2.APIclientId == fxorder_0.APIclientId;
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

		internal bool method_10(FXOrder fxorder_2)
		{
			return fxorder_2.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_11(BrightTrioInstrument brightTrioInstrument_0)
		{
			return brightTrioInstrument_0.tempId2 == fxorder_0.ClientOrderId;
		}

		internal bool method_12(FXOrder fxorder_2)
		{
			if (fxorder_2.ClientOrderId == fxorder_0.ClientOrderId)
			{
				return fxorder_2.Symbol == fxorder_0.Symbol;
			}
			return false;
		}

		internal bool method_13(FXOrder fxorder_2)
		{
			return fxorder_2.CloseOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_14(FXOrder fxorder_2)
		{
			return fxorder_2.APIclientId == fxorder_0.APIclientId;
		}

		internal bool method_15(FXOrder fxorder_2)
		{
			return fxorder_2.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_16(FXOrder fxorder_2)
		{
			return fxorder_2.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_17(FXOrder fxorder_2)
		{
			return fxorder_2.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_18(FXOrder fxorder_2)
		{
			return fxorder_2.ClientOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_19(BrightTrioInstrument brightTrioInstrument_0)
		{
			return brightTrioInstrument_0.tempId3 == fxorder_0.ClientOrderId;
		}

		internal bool method_20(FXOrder fxorder_2)
		{
			if (fxorder_2.ClientOrderId == fxorder_0.ClientOrderId)
			{
				return fxorder_2.Symbol == fxorder_0.Symbol;
			}
			return false;
		}

		internal bool method_21(FXOrder fxorder_2)
		{
			return fxorder_2.CloseOrderId == fxorder_0.ClientOrderId;
		}

		internal bool method_22(FXOrder fxorder_2)
		{
			return fxorder_2.APIclientId == fxorder_0.APIclientId;
		}

		internal bool method_23(FXOrder fxorder_2)
		{
			return fxorder_2.ExchangeOrderId == fxorder_0.ExchangeOrderId;
		}

		internal bool method_24(FXOrder fxorder_2)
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

	private sealed class Class584
	{
		public FXOrder fxorder_0;

		internal bool method_0(BrightTrioInstrument brightTrioInstrument_0)
		{
			return brightTrioInstrument_0.tempId2 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class585
	{
		public string string_0;

		public string string_1;

		public Class587 class587_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == class587_0.brightTrioInstrument_0.Comment)
			{
				return fxorder_0.Symbol == string_0;
			}
			return false;
		}

		internal bool method_1(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == class587_0.brightTrioInstrument_0.Comment)
			{
				return fxorder_0.Symbol == string_1;
			}
			return false;
		}
	}

	private sealed class Class586
	{
		public FXOrder fxorder_0;

		internal bool method_0(BrightTrioInstrument brightTrioInstrument_0)
		{
			return brightTrioInstrument_0.tempId1 == fxorder_0.ClientOrderId;
		}
	}

	private sealed class Class587
	{
		public BrightTrioInstrument brightTrioInstrument_0;
	}

	private sealed class Class588
	{
		public FXOrder fxorder_0;

		internal bool method_0(GClass47 gclass47_0)
		{
			return gclass47_0.Name == fxorder_0.Symbol;
		}
	}

	private sealed class Class589
	{
		public ordSide ordSide_0;

		public Class577 class577_0;

		internal bool method_0(FXOrder fxorder_0)
		{
			if (fxorder_0.Comment == class577_0.string_1 && fxorder_0.Symbol == class577_0.string_0)
			{
				return fxorder_0.Side == ordSide_0;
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

	private StrategyType strategyType_0 = StrategyType.BrightTrio;

	private int int_0;

	private int int_1;

	private bool bool_2;

	private string string_1 = string.Empty;

	private string string_2 = string.Empty;

	private string string_3 = string.Empty;

	private string string_4 = string.Empty;

	private bool bool_3;

	private bool bool_4;

	private bool bool_5;

	private bool bool_6 = true;

	private bool bool_7 = true;

	private bool bool_8 = true;

	private bool bool_9 = true;

	private bool bool_10 = true;

	private bool bool_11 = true;

	private int int_2;

	private int int_3;

	private int int_4;

	public FXSession FastSession;

	public FXSession SlowSession1;

	public FXSession SlowSession2;

	public FXSession SlowSession3;

	public List<FXOrder> lstOpenedOrders1;

	public List<FXOrder> lstOrdersSent1;

	public List<FXOrder> lstHistoryOrders1;

	public List<FXOrder> lstOpenedOrders2;

	public List<FXOrder> lstOrdersSent2;

	public List<FXOrder> lstHistoryOrders2;

	public List<FXOrder> lstOpenedOrders3;

	public List<FXOrder> lstOrdersSent3;

	public List<FXOrder> lstHistoryOrders3;

	public List<BrightTrioInstrument> lstInstruments;

	public List<string> ActivityLog;

	public List<string> MappingList1;

	public List<string> MappingList2;

	public List<string> MappingList3;

	private string string_5 = string.Empty;

	private string string_6 = string.Empty;

	private string string_7 = string.Empty;

	private string string_8 = string.Empty;

	private string string_9 = string.Empty;

	private string string_10 = string.Empty;

	private bool bool_12;

	private TimeSpan timeSpan_0 = TimeSpan.Zero;

	private TimeSpan timeSpan_1 = TimeSpan.Zero;

	private int int_5;

	private int int_6;

	private int int_7 = 2;

	private int int_8 = 60;

	private int int_9;

	private bool bool_13;

	private bool bool_14;

	private bool bool_15;

	private string string_11 = Class439.smethod_0(-435410784);

	private string string_12 = Class439.smethod_0(-435410784);

	private bool bool_16;

	private bool bool_17;

	private string string_13 = Class439.smethod_0(-435410784);

	private string string_14 = Class439.smethod_0(-435410784);

	private bool bool_18;

	private bool bool_19;

	private string string_15 = Class439.smethod_0(-435410784);

	private string string_16 = Class439.smethod_0(-435410784);

	private bool bool_20;

	private bool bool_21;

	private bool bool_22 = true;

	private bool bool_23;

	private bool bool_24;

	private bool bool_25;

	private TimeSpan timeSpan_2 = new TimeSpan(0, 0, 0);

	private int int_10 = 3;

	private int int_11 = 3;

	private int int_12 = 3;

	private bool bool_26;

	private int int_13 = 180;

	private int int_14 = 5;

	private int int_15 = 5;

	private int int_16 = 5;

	private int int_17;

	private int int_18;

	private int int_19;

	private bool bool_27;

	private double double_1;

	private int int_20;

	private int int_21;

	private int int_22;

	private bool bool_28;

	private bool bool_29;

	private int int_23;

	private bool bool_30;

	private int int_24;

	private bool bool_31;

	private int int_25;

	private int int_26;

	public bool NewOrder;

	public DateTime OrderSentTime;

	private int int_27;

	private GForm51 gform51_0;

	private object object_0 = new object();

	public DateTime orderLastSentTime1 = DateTime.MinValue;

	public DateTime orderLastSentTime2 = DateTime.MinValue;

	public DateTime orderLastSentTime3 = DateTime.MinValue;

	public bool CloseAll;

	private System.Timers.Timer timer_0;

	public bool useSlash1;

	public bool useSlash2;

	public bool useSlash3;

	private int int_28;

	private int int_29;

	private int int_30;

	private int int_31;

	private int int_32;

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

	public string SlowSessionName3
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

	public bool CloseWithSL1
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

	public bool CloseWithSL2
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

	public bool CloseWithSL3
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

	public bool AllowOpenOnArb1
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

	public bool AllowCloseOnArb1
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

	public bool AllowOpenOnArb2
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

	public bool AllowCloseOnArb2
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

	public bool AllowOpenOnArb3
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

	public bool AllowCloseOnArb3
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

	public int TPDelay3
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

	public string suffix1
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

	public string suffix2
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

	public string suffix3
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

	public string Mapping1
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

	public string Mapping2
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

	public string Mapping3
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

	public int TradePause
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

	public int OffsetCalcPeriod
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

	public int OffsetCalcInterval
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

	public int OffsetCalcMinticks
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

	public bool VerboseOffsetToLog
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

	public bool OpenWithLimitOrders1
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

	public bool CloseWithLimitOrders1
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

	public string LimitOrdersTypeOpen1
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

	public string LimitOrdersTypeClose1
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

	public bool OpenWithLimitOrders2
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

	public bool CloseWithLimitOrders2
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

	public string LimitOrdersTypeOpen2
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

	public string LimitOrdersTypeClose2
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

	public bool OpenWithLimitOrders3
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

	public bool CloseWithLimitOrders3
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

	public string LimitOrdersTypeOpen3
	{
		[CompilerGenerated]
		get
		{
			return string_15;
		}
		[CompilerGenerated]
		set
		{
			string_15 = value;
		}
	}

	public string LimitOrdersTypeClose3
	{
		[CompilerGenerated]
		get
		{
			return string_16;
		}
		[CompilerGenerated]
		set
		{
			string_16 = value;
		}
	}

	public bool CloseOnMonday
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

	public bool CloseOnTuesday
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

	public bool CloseOnWednesday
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

	public bool CloseOnThursday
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

	public bool CloseOnFriday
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

	public bool CloseOnSaturday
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
			return int_10;
		}
		[CompilerGenerated]
		set
		{
			int_10 = value;
		}
	}

	public int PauseBtwOpenLocks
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

	public int PauseBtwArbOrders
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

	public bool ReopenLock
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

	public int ReopenDelay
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

	public int MaxLockAttempts1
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

	public int MaxLockAttempts2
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

	public int MaxLockAttempts3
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

	public int MaxDelay1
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

	public int MaxDelay2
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

	public int MaxDelay3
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
			return bool_27;
		}
		[CompilerGenerated]
		set
		{
			bool_27 = value;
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
			return bool_28;
		}
		[CompilerGenerated]
		set
		{
			bool_28 = value;
		}
	}

	public bool CloseLocks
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
			return bool_30;
		}
		[CompilerGenerated]
		set
		{
			bool_30 = value;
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
			return bool_31;
		}
		[CompilerGenerated]
		set
		{
			bool_31 = value;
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

	public BrightTrioStrategy(List<PendingAlert> _pendingAlerts)
	{
		pendingAlerts = _pendingAlerts;
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		lstOpenedOrders3 = new List<FXOrder>();
		lstOrdersSent3 = new List<FXOrder>();
		lstHistoryOrders3 = new List<FXOrder>();
		lstInstruments = new List<BrightTrioInstrument>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		MappingList3 = new List<string>();
		ActivityLog = new List<string>();
		label = Class439.smethod_0(-435348952) + Guid.NewGuid().ToString();
		timer_0 = new System.Timers.Timer(1000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		TimeSpan timeSpan = DateTime.Now - DateTime.UtcNow;
		CloseTime = new TimeSpan(0, 20, 30, 0) + timeSpan;
	}

	public BrightTrioStrategy(BrightTrioStrategy srcStrategy)
	{
		lstOpenedOrders1 = new List<FXOrder>();
		lstOrdersSent1 = new List<FXOrder>();
		lstHistoryOrders1 = new List<FXOrder>();
		lstOpenedOrders2 = new List<FXOrder>();
		lstOrdersSent2 = new List<FXOrder>();
		lstHistoryOrders2 = new List<FXOrder>();
		lstOpenedOrders3 = new List<FXOrder>();
		lstOrdersSent3 = new List<FXOrder>();
		lstHistoryOrders3 = new List<FXOrder>();
		lstInstruments = new List<BrightTrioInstrument>();
		MappingList1 = new List<string>();
		MappingList2 = new List<string>();
		MappingList3 = new List<string>();
		ActivityLog = new List<string>();
		timer_0 = new System.Timers.Timer(30000.0);
		timer_0.AutoReset = true;
		timer_0.Elapsed += timer_0_Elapsed;
		timer_0.Enabled = false;
		PropertyInfo[] properties = typeof(BrightTrioStrategy).GetProperties();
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
			lstInstruments.Add(new BrightTrioInstrument(srcStrategy.lstInstruments[j]));
		}
		CreateMappingList(MappingList1, Mapping1);
		CreateMappingList(MappingList2, Mapping2);
		pendingAlerts = srcStrategy.pendingAlerts;
	}

	public void editParameters(List<object> arbStrategies, List<FXSession> SessionsList, string Permissions, GClass57 pGlobalTranslater)
	{
		if (gform51_0 == null)
		{
			gform51_0 = new GForm51(this, Permissions, SessionsList, pGlobalTranslater);
			gform51_0.FormClosed += gform51_0_FormClosed;
			gform51_0.Show();
			if (Permissions[15] == '1')
			{
				gform51_0.Icon = Class492.smethod_3();
			}
			if (Permissions[21] == '1')
			{
				gform51_0.Icon = Class492.smethod_12();
			}
			if (Permissions[24] == '1')
			{
				gform51_0.Icon = Class492.smethod_10();
			}
		}
		else
		{
			if (gform51_0.WindowState == FormWindowState.Minimized)
			{
				gform51_0.WindowState = FormWindowState.Normal;
			}
			gform51_0.BringToFront();
		}
	}

	private void gform51_0_FormClosed(object sender, FormClosedEventArgs e)
	{
		gform51_0 = null;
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

	public string GetTradingNameForInstrument(BrightTrioInstrument instr, string suffix, List<string> MappingList, bool useSlash)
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
			return (AutoMapping ? AutoSlowName(MappingList, text2) : null) ?? result;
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
		lstOrdersSent3.Clear();
		CloseAll = false;
		foreach (BrightTrioInstrument lstInstrument in lstInstruments)
		{
			lstInstrument.ProcessingOrder1 = false;
			lstInstrument.ProcessingOrder2 = false;
			lstInstrument.ProcessingOrder3 = false;
			lstInstrument.tempId1 = string.Empty;
			lstInstrument.tempId2 = string.Empty;
			lstInstrument.tempId3 = string.Empty;
			lstInstrument.OffsetCalcTimeLast1 = DateTime.MinValue;
			lstInstrument.OffsetCalcTimeLast2 = DateTime.MinValue;
			lstInstrument.OffsetCalcTimeLast3 = DateTime.MinValue;
			lstInstrument.CloseAll = false;
			lstInstrument.OffsetsetsRecalculated = false;
			method_1();
			lstInstrument.randomShiftOpen = int_31;
		}
		foreach (FXOrder item in lstOpenedOrders1)
		{
			item.ClientOrderId = string.Empty;
		}
		foreach (FXOrder item2 in lstOpenedOrders2)
		{
			item2.ClientOrderId = string.Empty;
		}
		foreach (FXOrder item3 in lstOpenedOrders3)
		{
			item3.ClientOrderId = string.Empty;
		}
		useSlash1 = SlowSession1 != null && SlowSession1.QuotesSession != null && (SlowSession1.QuotesSession as GInterface0).SymbolsList.Exists(Class582.class582_0.method_0);
		useSlash2 = SlowSession2 != null && SlowSession2.QuotesSession != null && (SlowSession2.QuotesSession as GInterface0).SymbolsList.Exists(Class582.class582_0.method_1);
		useSlash3 = SlowSession3 != null && SlowSession3.QuotesSession != null && (SlowSession3.QuotesSession as GInterface0).SymbolsList.Exists(Class582.class582_0.method_2);
		RefreshAutoMapping();
		int_28 = 0;
		int_29 = 0;
		int_30 = 0;
		method_0();
	}

	private void method_0()
	{
		method_1();
		method_2();
	}

	private void method_1()
	{
		if (randomTimeCorrection)
		{
			int_31 = new Random(Guid.NewGuid().GetHashCode()).Next(randomTimeCorrectionFrom, randomTimeCorrectionTo);
		}
		else
		{
			int_31 = 0;
		}
	}

	private void method_2()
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
				if (lstInstruments[i].ProcessingOrder3 && (DateTime.Now - OrderSentTime).TotalSeconds > 60.0)
				{
					lstInstruments[i].ProcessingOrder2 = false;
				}
			}
		}
		if (ActivityLog.Count > 1000)
		{
			Task.Factory.StartNew(method_15);
		}
		CheckEquity();
		if (!label.Contains(Class439.smethod_0(-435369509)))
		{
			method_4(1);
			method_4(2);
			method_4(3);
		}
		method_3(1);
		method_3(2);
		method_3(3);
		CheckForOrphanOrders();
		CheckForOpenLocks();
		CheckForHangedOrders();
		CheckForCloseAllTime();
		for (int j = 0; j < lstInstruments.Count; j++)
		{
			if (lstInstruments[j].CloseAll)
			{
				CheckInstrumentCloseAll(lstInstruments[j], null, null, null);
			}
		}
	}

	public void CheckForCloseAllTime()
	{
		if (!enabled || ((!CloseOnMonday || DateTime.Now.DayOfWeek != DayOfWeek.Monday) && (!CloseOnTuesday || DateTime.Now.DayOfWeek != DayOfWeek.Tuesday) && (!CloseOnWednesday || DateTime.Now.DayOfWeek != DayOfWeek.Wednesday) && (!CloseOnThursday || DateTime.Now.DayOfWeek != DayOfWeek.Thursday) && (!CloseOnFriday || DateTime.Now.DayOfWeek != DayOfWeek.Friday) && (!CloseOnSaturday || DateTime.Now.DayOfWeek != DayOfWeek.Saturday)))
		{
			return;
		}
		TimeSpan timeSpan = CloseTime + TimeSpan.FromSeconds(int_32);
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
			method_2();
		}
	}

	private void method_3(int int_33)
	{
		FXSession fXSession = SlowSession1;
		if (int_33 == 2)
		{
			fXSession = SlowSession2;
		}
		if (int_33 == 3)
		{
			fXSession = SlowSession3;
		}
		if (!enabled || fXSession == null || (fXSession.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		List<FXOrder> list = lstOpenedOrders1;
		if (int_33 == 2)
		{
			list = lstOpenedOrders2;
		}
		if (int_33 == 3)
		{
			list = lstOpenedOrders3;
		}
		int num = 0;
		Class578 @class;
		BrightTrioInstrument brightTrioInstrument;
		while (true)
		{
			if (num >= list.Count)
			{
				return;
			}
			@class = new Class578();
			@class.fxorder_0 = list[num];
			if (@class.fxorder_0.HiddenStopLoss != 0.0 || @class.fxorder_0.HiddenTakeProfit != 0.0)
			{
				brightTrioInstrument = lstInstruments.FirstOrDefault(@class.method_0);
				if (brightTrioInstrument != null && brightTrioInstrument.OrderLifeTime > 0 && (DateTime.Now - @class.fxorder_0.CreationDate).TotalSeconds >= (double)(brightTrioInstrument.OrderLifeTime + 20))
				{
					break;
				}
			}
			num++;
		}
		if (@class.fxorder_0.IsVirtual)
		{
			WriteLog(Class439.smethod_0(-435348930) + @class.fxorder_0.ExchangeOrderId + Class439.smethod_0(-435348992));
			list.Remove(@class.fxorder_0);
		}
		else
		{
			WriteLog(Class439.smethod_0(-435364139) + @class.fxorder_0.ExchangeOrderId + Class439.smethod_0(-435348019));
			CloseOrderByMarket(brightTrioInstrument, int_33 - 1, @class.fxorder_0);
		}
	}

	public void CheckForHangedOrders()
	{
		if (!enabled || !AllConnected())
		{
			return;
		}
		using (List<FXOrder>.Enumerator enumerator = lstOpenedOrders1.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Class586 @class = new Class586();
				@class.fxorder_0 = enumerator.Current;
				if ((@class.fxorder_0.ClientOrderId != string.Empty || @class.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - @class.fxorder_0.TimeSent).TotalSeconds > 40.0)
				{
					WriteLog(Class439.smethod_0(-435371861) + @class.fxorder_0.ExchangeOrderId.ToString());
					if ((Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).gclass32_0.bool_2)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435371897), Class439.smethod_0(-435364538) + label + Class439.smethod_0(-435371883) + @class.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371967)));
					}
					@class.fxorder_0.ClientOrderId = string.Empty;
					@class.fxorder_0.CloseOrderId = string.Empty;
					BrightTrioInstrument brightTrioInstrument = lstInstruments.FirstOrDefault(@class.method_0);
					if (brightTrioInstrument != null)
					{
						brightTrioInstrument.ProcessingOrder1 = false;
						brightTrioInstrument.tempId1 = string.Empty;
					}
					int_28++;
				}
			}
		}
		using (List<FXOrder>.Enumerator enumerator = lstOpenedOrders2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Class584 class2 = new Class584();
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
					BrightTrioInstrument brightTrioInstrument2 = lstInstruments.FirstOrDefault(class2.method_0);
					if (brightTrioInstrument2 != null)
					{
						brightTrioInstrument2.ProcessingOrder2 = false;
						brightTrioInstrument2.tempId2 = string.Empty;
					}
					int_29++;
				}
			}
		}
		using (List<FXOrder>.Enumerator enumerator = lstOpenedOrders3.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Class580 class3 = new Class580();
				class3.fxorder_0 = enumerator.Current;
				if ((class3.fxorder_0.ClientOrderId != string.Empty || class3.fxorder_0.CloseOrderId != string.Empty) && (DateTime.Now - class3.fxorder_0.TimeSent).TotalSeconds > 40.0)
				{
					WriteLog(Class439.smethod_0(-435371861) + class3.fxorder_0.ExchangeOrderId.ToString());
					if ((Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).gclass32_0.bool_2)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435371897), Class439.smethod_0(-435364538) + label + Class439.smethod_0(-435371883) + class3.fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435371967)));
					}
					class3.fxorder_0.ClientOrderId = string.Empty;
					class3.fxorder_0.CloseOrderId = string.Empty;
					BrightTrioInstrument brightTrioInstrument3 = lstInstruments.FirstOrDefault(class3.method_0);
					if (brightTrioInstrument3 != null)
					{
						brightTrioInstrument3.ProcessingOrder3 = false;
						brightTrioInstrument3.tempId3 = string.Empty;
					}
					int_30++;
				}
			}
		}
		if (int_28 > 1 || int_29 > 1 || int_30 > 1)
		{
			WriteLog(Class439.smethod_0(-435371794));
			enabled = false;
			int_28 = 0;
			int_29 = 0;
			int_30 = 0;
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

	public void CheckForOpenLocks()
	{
		if (!enabled || !ReopenLock || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0 || (SlowSession3.QuotesSession as GInterface0).Status != 0 || !IsTradingPeriod(TimeToStartTrade, TimeToStopTrade) || status != 0 || BlockReopen())
		{
			return;
		}
		List<FXOrder> list = new List<FXOrder>();
		List<FXOrder> list2 = new List<FXOrder>();
		List<FXOrder> list3 = new List<FXOrder>();
		try
		{
			for (int i = 0; i < lstInstruments.Count && !lstInstruments[i].ProcessingOrder1 && !lstInstruments[i].ProcessingOrder2 && !lstInstruments[i].ProcessingOrder3; i++)
			{
				if (!lstInstruments[i].Enabled || (lstInstruments[i].MaxSpreadSlow > 0.0 && lstInstruments[i].CurrSpreadSlow1 >= lstInstruments[i].MaxSpreadSlow) || (lstInstruments[i].MaxSpreadSlow > 0.0 && lstInstruments[i].CurrSpreadSlow2 >= lstInstruments[i].MaxSpreadSlow) || (lstInstruments[i].MaxSpreadSlow > 0.0 && lstInstruments[i].CurrSpreadSlow3 >= lstInstruments[i].MaxSpreadSlow) || (lstInstruments[i].MaxSpreadFast > 0.0 && lstInstruments[i].CurrSpreadFast >= lstInstruments[i].MaxSpreadFast))
				{
					continue;
				}
				if (i >= lstInstruments.Count)
				{
					break;
				}
				list.Clear();
				list2.Clear();
				list3.Clear();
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
				foreach (FXOrder item3 in lstOpenedOrders3)
				{
					if (GClass86.smethod_2(item3.Comment, lstInstruments[i].Comment) && item3.Symbol == GetTradingNameForInstrument(lstInstruments[i], suffix3, MappingList3, useSlash3))
					{
						list3.Add(item3);
					}
				}
				if (list.Count == 0 && list2.Count == 0 && list3.Count == 0)
				{
					if ((DateTime.Now - lstInstruments[i].dateTime_0).TotalSeconds > (double)(ReopenDelay + lstInstruments[i].randomShiftOpen) && (DateTime.Now - OrderSentTime).TotalMilliseconds > (double)(PauseBtwOpenLocks * 1000) && !((DateTime.Now - OrderSentTime).TotalMilliseconds <= (double)(PauseBtwOpenLocks * 1000)))
					{
						Class576 @class = new Class576();
						@class.brightTrioStrategy_0 = this;
						OrderSentTime = DateTime.Now;
						WriteLog(Class439.smethod_0(-435364320) + lstInstruments[i].Name + Class439.smethod_0(-435406984) + lstInstruments[i].Comment + Class439.smethod_0(-435406992));
						@class.brightTrioInstrument_0 = lstInstruments[i];
						new Thread(@class.method_0).Start();
						method_1();
						lstInstruments[i].randomShiftOpen = int_31;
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

	public void OpenInitialLock(BrightTrioInstrument instr, bool background = false)
	{
		if (instr.ProcessingOrder1 || instr.ProcessingOrder2 || instr.ProcessingOrder3 || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0 || (SlowSession3.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		string tradingNameForInstrument = GetTradingNameForInstrument(instr, suffix1, MappingList1, useSlash1);
		string tradingNameForInstrument2 = GetTradingNameForInstrument(instr, suffix2, MappingList2, this.useSlash2);
		string tradingNameForInstrument3 = GetTradingNameForInstrument(instr, suffix3, MappingList3, useSlash3);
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
		foreach (FXOrder item3 in lstOpenedOrders3)
		{
			if (GClass86.smethod_2(item3.Comment, instr.Comment) && item3.Symbol == tradingNameForInstrument3)
			{
				if (!background)
				{
					MessageBox.Show(Class439.smethod_0(-435364338) + item3.ExchangeOrderId.ToString() + Class439.smethod_0(-435371532), Class439.smethod_0(-435411713), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					WriteLog(Class439.smethod_0(-435364338) + item3.ExchangeOrderId.ToString() + Class439.smethod_0(-435371532));
				}
				return;
			}
		}
		GClass47 symbolByName = (SlowSession1.QuotesSession as GInterface0).GetSymbolByName(tradingNameForInstrument);
		GClass47 symbolByName2 = (SlowSession2.QuotesSession as GInterface0).GetSymbolByName(tradingNameForInstrument2);
		GClass47 symbolByName3 = (SlowSession3.QuotesSession as GInterface0).GetSymbolByName(tradingNameForInstrument3);
		string empty;
		string empty2;
		bool useSlash;
		bool useSlash2;
		List<string> mappingList;
		List<string> mappingList2;
		FXSession fXSession;
		FXSession fXSession2;
		ordSide side;
		ordSide side2;
		GClass47 gClass;
		GClass47 gClass2;
		List<FXOrder> list;
		List<FXOrder> list2;
		int num;
		int num2;
		double volume;
		double volume2;
		string initialSide;
		if (symbolByName != null && symbolByName2 != null && symbolByName3 != null)
		{
			if (!(symbolByName.double_4 < 1E-10) && !(symbolByName.double_5 < 1E-10) && !(symbolByName2.double_4 < 1E-10) && !(symbolByName2.double_5 < 1E-10) && !(symbolByName3.double_4 < 1E-10) && symbolByName3.double_5 >= 1E-10)
			{
				empty = string.Empty;
				empty2 = string.Empty;
				useSlash = false;
				useSlash2 = false;
				mappingList = null;
				mappingList2 = null;
				fXSession = null;
				fXSession2 = null;
				side = ordSide.BUY;
				side2 = ordSide.SELL;
				gClass = null;
				gClass2 = null;
				list = null;
				list2 = null;
				num = 1;
				num2 = 2;
				volume = 0.0;
				volume2 = 0.0;
				initialSide = instr.initialSide;
				if (initialSide != null)
				{
					int length = initialSide.Length;
					if (length != 7)
					{
						if (length == 9)
						{
							switch (initialSide[3])
							{
							case '1':
								break;
							case '2':
								goto IL_0533;
							case '3':
								goto IL_064d;
							default:
								goto IL_07ec;
							}
							if (initialSide == Class439.smethod_0(-435348045))
							{
								goto IL_077a;
							}
							if (initialSide == Class439.smethod_0(-435348093))
							{
								empty = suffix1;
								useSlash = useSlash1;
								empty2 = suffix3;
								useSlash2 = useSlash3;
								mappingList = MappingList1;
								mappingList2 = MappingList3;
								fXSession = SlowSession1;
								fXSession2 = SlowSession3;
								side = ordSide.BUY;
								side2 = ordSide.SELL;
								gClass = symbolByName;
								gClass2 = symbolByName3;
								list = lstOrdersSent1;
								list2 = lstOrdersSent3;
								num = 1;
								num2 = 3;
								volume = instr.Lots1;
								volume2 = instr.Lots3;
							}
						}
					}
					else if (initialSide == Class439.smethod_0(-435340194))
					{
						goto IL_077a;
					}
				}
				goto IL_07ec;
			}
			if (!background)
			{
				MessageBox.Show(Class439.smethod_0(-435371686));
			}
			else
			{
				WriteLog(Class439.smethod_0(-435371686));
			}
			return;
		}
		if (!background)
		{
			MessageBox.Show(Class439.smethod_0(-435371601));
		}
		else
		{
			WriteLog(Class439.smethod_0(-435371617));
		}
		return;
		IL_064d:
		if (!(initialSide == Class439.smethod_0(-435348109)))
		{
			if (initialSide == Class439.smethod_0(-435348157))
			{
				empty = suffix3;
				useSlash = useSlash3;
				empty2 = suffix2;
				useSlash2 = this.useSlash2;
				mappingList = MappingList3;
				mappingList2 = MappingList2;
				fXSession = SlowSession3;
				fXSession2 = SlowSession2;
				side = ordSide.BUY;
				side2 = ordSide.SELL;
				gClass = symbolByName3;
				gClass2 = symbolByName2;
				list = lstOrdersSent3;
				list2 = lstOrdersSent2;
				num = 3;
				num2 = 2;
				volume = instr.Lots3;
				volume2 = instr.Lots2;
			}
		}
		else
		{
			empty = suffix3;
			useSlash = useSlash3;
			empty2 = suffix1;
			useSlash2 = useSlash1;
			mappingList = MappingList3;
			mappingList2 = MappingList1;
			fXSession = SlowSession3;
			fXSession2 = SlowSession1;
			side = ordSide.BUY;
			side2 = ordSide.SELL;
			gClass = symbolByName3;
			gClass2 = symbolByName;
			list = lstOrdersSent3;
			list2 = lstOrdersSent1;
			num = 3;
			num2 = 1;
			volume = instr.Lots3;
			volume2 = instr.Lots1;
		}
		goto IL_07ec;
		IL_07ec:
		WriteLog(Class439.smethod_0(-435371715) + instr.Name + Class439.smethod_0(-435406984) + instr.Comment + Class439.smethod_0(-435348141));
		FXOrder fXOrder = new FXOrder();
		fXOrder.Symbol = GetTradingNameForInstrument(instr, empty, mappingList, useSlash);
		fXOrder.Volume = volume;
		fXOrder.Side = side;
		fXOrder.RequestedPrice = ((fXOrder.Side == ordSide.BUY) ? gClass.double_5 : gClass.double_4);
		fXOrder.Type = ordType.MARKET;
		fXOrder.Slippage = 0.0;
		fXOrder.CreationDate = DateTime.Now;
		switch (num)
		{
		case 1:
			instr.ProcessingOrder1 = true;
			break;
		case 2:
			instr.ProcessingOrder2 = true;
			break;
		case 3:
			instr.ProcessingOrder3 = true;
			break;
		}
		OrderSentTime = DateTime.Now;
		OrderSentTime = DateTime.Now;
		fXOrder.Manual = true;
		fXOrder.TimeSent = DateTime.Now;
		if (!(fXSession.TradeSession as GInterface0).SendOrder(fXOrder))
		{
			switch (num)
			{
			case 1:
				instr.ProcessingOrder1 = false;
				break;
			case 2:
				instr.ProcessingOrder2 = false;
				break;
			case 3:
				instr.ProcessingOrder3 = false;
				break;
			}
			WriteLog(Class439.smethod_0(-435367331));
		}
		else
		{
			list.Add(fXOrder);
			if (num == 1)
			{
				instr.tempId1 = fXOrder.ClientOrderId;
			}
			if (num == 2)
			{
				instr.tempId2 = fXOrder.ClientOrderId;
			}
			if (num == 3)
			{
				instr.tempId3 = fXOrder.ClientOrderId;
			}
		}
		if (PauseBtwArbOrders > 0)
		{
			Thread.Sleep(PauseBtwArbOrders * 1000);
		}
		FXOrder fXOrder2 = new FXOrder();
		fXOrder2.Symbol = GetTradingNameForInstrument(instr, empty2, mappingList2, useSlash2);
		fXOrder2.Volume = volume2;
		fXOrder2.Side = side2;
		fXOrder2.RequestedPrice = ((fXOrder2.Side == ordSide.BUY) ? gClass2.double_5 : gClass2.double_4);
		fXOrder2.Type = ordType.MARKET;
		fXOrder2.Slippage = 0.0;
		fXOrder2.CreationDate = DateTime.Now;
		switch (num2)
		{
		case 1:
			instr.ProcessingOrder1 = true;
			break;
		case 2:
			instr.ProcessingOrder2 = true;
			break;
		case 3:
			instr.ProcessingOrder3 = true;
			break;
		}
		OrderSentTime = DateTime.Now;
		fXOrder2.Manual = true;
		fXOrder2.TimeSent = DateTime.Now;
		if (!(fXSession2.TradeSession as GInterface0).SendOrder(fXOrder2))
		{
			switch (num2)
			{
			case 1:
				instr.ProcessingOrder1 = false;
				break;
			case 2:
				instr.ProcessingOrder2 = false;
				break;
			case 3:
				instr.ProcessingOrder3 = false;
				break;
			}
			WriteLog(Class439.smethod_0(-435367331));
		}
		else
		{
			list2.Add(fXOrder2);
			if (num2 == 1)
			{
				instr.tempId1 = fXOrder2.ClientOrderId;
			}
			if (num2 == 2)
			{
				instr.tempId2 = fXOrder2.ClientOrderId;
			}
			if (num2 == 3)
			{
				instr.tempId3 = fXOrder2.ClientOrderId;
			}
		}
		return;
		IL_0533:
		if (!(initialSide == Class439.smethod_0(-435348077)))
		{
			if (initialSide == Class439.smethod_0(-435348125))
			{
				empty = suffix2;
				useSlash = this.useSlash2;
				empty2 = suffix3;
				useSlash2 = useSlash3;
				mappingList = MappingList2;
				mappingList2 = MappingList3;
				fXSession = SlowSession2;
				fXSession2 = SlowSession3;
				side = ordSide.BUY;
				side2 = ordSide.SELL;
				gClass = symbolByName2;
				gClass2 = symbolByName3;
				list = lstOrdersSent2;
				list2 = lstOrdersSent3;
				num = 2;
				num2 = 3;
				volume = instr.Lots2;
				volume2 = instr.Lots3;
			}
		}
		else
		{
			empty = suffix2;
			useSlash = this.useSlash2;
			empty2 = suffix1;
			useSlash2 = useSlash1;
			mappingList = MappingList2;
			mappingList2 = MappingList1;
			fXSession = SlowSession2;
			fXSession2 = SlowSession1;
			side = ordSide.BUY;
			side2 = ordSide.SELL;
			gClass = symbolByName2;
			gClass2 = symbolByName;
			list = lstOrdersSent2;
			list2 = lstOrdersSent1;
			num = 2;
			num2 = 1;
			volume = instr.Lots2;
			volume2 = instr.Lots1;
		}
		goto IL_07ec;
		IL_077a:
		empty = suffix1;
		useSlash = useSlash1;
		empty2 = suffix2;
		useSlash2 = this.useSlash2;
		mappingList = MappingList1;
		mappingList2 = MappingList2;
		fXSession = SlowSession1;
		fXSession2 = SlowSession2;
		side = ordSide.BUY;
		side2 = ordSide.SELL;
		gClass = symbolByName;
		gClass2 = symbolByName2;
		list = lstOrdersSent1;
		list2 = lstOrdersSent2;
		num = 1;
		num2 = 2;
		volume = instr.Lots1;
		volume2 = instr.Lots2;
		goto IL_07ec;
	}

	public void CheckForOrphanOrders()
	{
		if (!enabled || (lstOpenedOrders1.Count == 0 && lstOpenedOrders2.Count == 0 && lstOpenedOrders3.Count == 0) || (SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0 || (SlowSession3.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		List<FXOrder> list = new List<FXOrder>();
		List<FXOrder> list2 = new List<FXOrder>();
		List<FXOrder> list3 = new List<FXOrder>();
		try
		{
			int num = 0;
			FXOrder fXOrder3;
			while (true)
			{
				if (num >= lstInstruments.Count)
				{
					return;
				}
				if (!lstInstruments[num].ProcessingOrder1 && !lstInstruments[num].ProcessingOrder2 && !lstInstruments[num].ProcessingOrder3 && !(lstInstruments[num].tempId1 != string.Empty) && !(lstInstruments[num].tempId2 != string.Empty) && !(lstInstruments[num].tempId3 != string.Empty) && !lstInstruments[num].CloseAll)
				{
					list.Clear();
					list2.Clear();
					list3.Clear();
					foreach (FXOrder item in lstOpenedOrders1)
					{
						if (GClass86.smethod_2(item.Comment, lstInstruments[num].Comment) && item.Symbol == GetTradingNameForInstrument(lstInstruments[num], suffix1, MappingList1, useSlash1))
						{
							list.Add(item);
						}
					}
					foreach (FXOrder item2 in lstOpenedOrders2)
					{
						if (GClass86.smethod_2(item2.Comment, lstInstruments[num].Comment) && item2.Symbol == GetTradingNameForInstrument(lstInstruments[num], suffix2, MappingList2, useSlash2))
						{
							list2.Add(item2);
						}
					}
					foreach (FXOrder item3 in lstOpenedOrders3)
					{
						if (GClass86.smethod_2(item3.Comment, lstInstruments[num].Comment) && item3.Symbol == GetTradingNameForInstrument(lstInstruments[num], suffix3, MappingList3, useSlash3))
						{
							list3.Add(item3);
						}
					}
					if (list.Count == 1 && list2.Count == 0 && list3.Count == 0)
					{
						FXOrder fXOrder = list[0];
						bool flag = PauseBtwArbOrders == 0 || (PauseBtwArbOrders > 0 && (DateTime.Now - fXOrder.CreationDate).TotalMilliseconds > (double)((PauseBtwArbOrders + 2) * 1000));
						if (!fXOrder.IsVirtual && fXOrder.LockOrderId != string.Empty && fXOrder.ClientOrderId == string.Empty && flag)
						{
							Math.Round(lstInstruments[num].CurrAsk1, lstInstruments[num].Digits);
							if (fXOrder.Side == ordSide.BUY)
							{
								Math.Round(lstInstruments[num].CurrBid1, lstInstruments[num].Digits);
							}
							WriteLog(Class439.smethod_0(-435370390) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435370464));
							fXOrder.Manual = true;
							fXOrder.Slippage = 100.0;
							CloseOrderByMarket(lstInstruments[num], 0, fXOrder);
							return;
						}
					}
					if (list2.Count == 1 && list.Count == 0 && list3.Count == 0)
					{
						FXOrder fXOrder2 = list2[0];
						bool flag2 = PauseBtwArbOrders == 0 || (PauseBtwArbOrders > 0 && (DateTime.Now - fXOrder2.CreationDate).TotalMilliseconds > (double)((PauseBtwArbOrders + 2) * 1000));
						if (!fXOrder2.IsVirtual && fXOrder2.LockOrderId != string.Empty && fXOrder2.ClientOrderId == string.Empty && flag2)
						{
							Math.Round(lstInstruments[num].CurrAsk2, lstInstruments[num].Digits);
							if (fXOrder2.Side == ordSide.BUY)
							{
								Math.Round(lstInstruments[num].CurrBid2, lstInstruments[num].Digits);
							}
							WriteLog(Class439.smethod_0(-435370390) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435370464));
							fXOrder2.Manual = true;
							fXOrder2.Slippage = 100.0;
							CloseOrderByMarket(lstInstruments[num], 1, fXOrder2);
							return;
						}
					}
					if (list3.Count == 1 && list.Count == 0 && list2.Count == 0)
					{
						fXOrder3 = list3[0];
						bool flag3 = PauseBtwArbOrders == 0 || (PauseBtwArbOrders > 0 && (DateTime.Now - fXOrder3.CreationDate).TotalMilliseconds > (double)((PauseBtwArbOrders + 2) * 1000));
						if (!fXOrder3.IsVirtual && fXOrder3.LockOrderId != string.Empty && fXOrder3.ClientOrderId == string.Empty && flag3)
						{
							break;
						}
					}
				}
				num++;
			}
			Math.Round(lstInstruments[num].CurrAsk3, lstInstruments[num].Digits);
			if (fXOrder3.Side == ordSide.BUY)
			{
				Math.Round(lstInstruments[num].CurrBid3, lstInstruments[num].Digits);
			}
			WriteLog(Class439.smethod_0(-435370390) + fXOrder3.ExchangeOrderId.ToString() + Class439.smethod_0(-435370464));
			fXOrder3.Manual = true;
			fXOrder3.Slippage = 100.0;
			CloseOrderByMarket(lstInstruments[num], 2, fXOrder3);
		}
		catch (Exception)
		{
		}
	}

	private void method_4(int int_33)
	{
		FXSession fXSession = SlowSession1;
		if (int_33 == 2)
		{
			fXSession = SlowSession2;
		}
		if (int_33 == 3)
		{
			fXSession = SlowSession3;
		}
		if (!enabled || fXSession == null || (fXSession.quoteConnectionType != SessionType.MT4 && fXSession.quoteConnectionType != SessionType.MT5) || (fXSession.QuotesSession as GInterface0).Status != 0)
		{
			return;
		}
		List<FXOrder> list = lstOpenedOrders1;
		if (int_33 == 2)
		{
			list = lstOpenedOrders2;
		}
		if (int_33 == 3)
		{
			list = lstOpenedOrders3;
		}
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

	public void DisableAllInstruments()
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			lstInstruments[i].Enabled = false;
		}
	}

	public bool MaxSpreadViolated()
	{
		foreach (BrightTrioInstrument lstInstrument in lstInstruments)
		{
			if (lstInstrument.MaxSpreadSlow > 0.0 && (lstInstrument.CurrSpreadSlow1 >= lstInstrument.MaxSpreadSlow || lstInstrument.CurrSpreadSlow2 >= lstInstrument.MaxSpreadSlow || !(lstInstrument.CurrSpreadSlow3 < lstInstrument.MaxSpreadSlow)))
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
				double num = (SlowSession1.TradeSession as GInterface0).GetEquity() + (SlowSession2.TradeSession as GInterface0).GetEquity() + (SlowSession3.TradeSession as GInterface0).GetEquity();
				double num2 = (1.0 - num / TotalInitialEquity) * 100.0;
				if (!CloseAll && MaxEquityLossPercent > 0 && num2 > (double)MaxEquityLossPercent)
				{
					WriteLog(Class439.smethod_0(-435371045) + num.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371075) + ((double)(100 - MaxEquityLossPercent) * TotalInitialEquity / 100.0).ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371143) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371185) + (SlowSession2.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435348192) + (SlowSession3.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)));
					TotalInitialEquity = 0.0;
					DisableAllInstruments();
					CloseAllPositions();
				}
				else if (!CloseAll && MaxEquityLossValue > 0 && TotalInitialEquity - num > (double)MaxEquityLossValue)
				{
					WriteLog(Class439.smethod_0(-435371045) + num.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371075) + (TotalInitialEquity - (double)MaxEquityLossValue).ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371143) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371185) + (SlowSession2.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435348192) + (SlowSession3.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)));
					TotalInitialEquity = 0.0;
					DisableAllInstruments();
					CloseAllPositions();
				}
				else if (!CloseAll && EquityLowBarrrier > 0 && num < (double)EquityLowBarrrier)
				{
					WriteLog(Class439.smethod_0(-435371171) + num.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371212) + EquityLowBarrrier.ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371143) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435371185) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435348192) + (SlowSession1.TradeSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)));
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

	public string connectionsInfo()
	{
		return SlowSessionName1 + Class439.smethod_0(-435369519) + SlowSessionName2 + Class439.smethod_0(-435369519) + SlowSessionName3;
	}

	public void loadFromRegistry(string Key)
	{
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(Key);
			autorun = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366495), Class439.smethod_0(-435413510)).ToString());
			enabled = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366477), Class439.smethod_0(-435391942)).ToString());
			label = registryKey.GetValue(Class439.smethod_0(-435393750), string.Empty).ToString();
			type = (StrategyType)Enum.Parse(typeof(StrategyType), registryKey.GetValue(Class439.smethod_0(-435405616), Class439.smethod_0(-435366515)).ToString());
			NewsAction = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366504), Class439.smethod_0(-435408758)).ToString());
			FastSessionName = registryKey.GetValue(Class439.smethod_0(-435366551), string.Empty).ToString();
			SlowSessionName1 = registryKey.GetValue(Class439.smethod_0(-435366541), string.Empty).ToString();
			SlowSessionName2 = registryKey.GetValue(Class439.smethod_0(-435366566), string.Empty).ToString();
			SlowSessionName3 = registryKey.GetValue(Class439.smethod_0(-435348170), string.Empty).ToString();
			OpenWithLimitOrders1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366611), Class439.smethod_0(-435413510)).ToString());
			CloseWithLimitOrders1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366648), Class439.smethod_0(-435413510)).ToString());
			LimitOrdersTypeOpen1 = registryKey.GetValue(Class439.smethod_0(-435366636), Class439.smethod_0(-435410784)).ToString();
			LimitOrdersTypeClose1 = registryKey.GetValue(Class439.smethod_0(-435366669), Class439.smethod_0(-435410784)).ToString();
			OpenWithLimitOrders2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366689), Class439.smethod_0(-435413510)).ToString());
			CloseWithLimitOrders2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366726), Class439.smethod_0(-435413510)).ToString());
			LimitOrdersTypeOpen2 = registryKey.GetValue(Class439.smethod_0(-435366778), Class439.smethod_0(-435410784)).ToString();
			LimitOrdersTypeClose2 = registryKey.GetValue(Class439.smethod_0(-435366803), Class439.smethod_0(-435410784)).ToString();
			OpenWithLimitOrders3 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435348199), Class439.smethod_0(-435413510)).ToString());
			CloseWithLimitOrders3 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435348252), Class439.smethod_0(-435413510)).ToString());
			LimitOrdersTypeOpen3 = registryKey.GetValue(Class439.smethod_0(-435348288), Class439.smethod_0(-435410784)).ToString();
			LimitOrdersTypeClose3 = registryKey.GetValue(Class439.smethod_0(-435348305), Class439.smethod_0(-435410784)).ToString();
			TimeToStartTrade = TimeSpan.Parse(registryKey.GetValue(Class439.smethod_0(-435366839), Class439.smethod_0(-435408758)).ToString());
			TimeToStopTrade = TimeSpan.Parse(registryKey.GetValue(Class439.smethod_0(-435366831), Class439.smethod_0(-435408758)).ToString());
			MinOrdLifetime = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366856), Class439.smethod_0(-435408758)).ToString());
			TradePause = int.Parse(registryKey.GetValue(Class439.smethod_0(-435366910), Class439.smethod_0(-435408758)).ToString());
			ReverseTrading = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435366896), Class439.smethod_0(-435413510)).ToString());
			OffsetCalcPeriod = int.Parse(registryKey.GetValue(Class439.smethod_0(-435348341), Class439.smethod_0(-435356985)).ToString());
			OffsetCalcInterval = int.Parse(registryKey.GetValue(Class439.smethod_0(-435348334), Class439.smethod_0(-435365976)).ToString());
			OffsetCalcMinticks = int.Parse(registryKey.GetValue(Class439.smethod_0(-435348357), Class439.smethod_0(-435408758)).ToString());
			VerboseOffsetToLog = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435348416), Class439.smethod_0(-435413510)).ToString());
			suffix1 = registryKey.GetValue(Class439.smethod_0(-435366132), string.Empty).ToString();
			Mapping1 = registryKey.GetValue(Class439.smethod_0(-435366114), string.Empty).ToString();
			suffix2 = registryKey.GetValue(Class439.smethod_0(-435366167), string.Empty).ToString();
			Mapping2 = registryKey.GetValue(Class439.smethod_0(-435366149), string.Empty).ToString();
			suffix3 = registryKey.GetValue(Class439.smethod_0(-435348439), string.Empty).ToString();
			Mapping3 = registryKey.GetValue(Class439.smethod_0(-435348421), string.Empty).ToString();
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
			MaxLockAttempts3 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435348470), Class439.smethod_0(-435416490)).ToString());
			MaxDelay1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365435), Class439.smethod_0(-435408758)).ToString());
			MaxDelay2 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365419), Class439.smethod_0(-435408758)).ToString());
			MaxDelay3 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435348451), Class439.smethod_0(-435408758)).ToString());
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
			AllowOpenOnArb1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435347475), Class439.smethod_0(-435404838)).ToString());
			AllowOpenOnArb2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435347470), Class439.smethod_0(-435404838)).ToString());
			AllowOpenOnArb3 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435347517), Class439.smethod_0(-435404838)).ToString());
			AllowCloseOnArb1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435347504), Class439.smethod_0(-435404838)).ToString());
			AllowCloseOnArb2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435347546), Class439.smethod_0(-435404838)).ToString());
			AllowCloseOnArb3 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435347532), Class439.smethod_0(-435404838)).ToString());
			TPDelay1 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365791), Class439.smethod_0(-435408758)).ToString());
			TPDelay2 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365776), Class439.smethod_0(-435408758)).ToString());
			TPDelay3 = int.Parse(registryKey.GetValue(Class439.smethod_0(-435347558), Class439.smethod_0(-435408758)).ToString());
			CloseWithSL1 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365821), Class439.smethod_0(-435404847)).ToString());
			CloseWithSL2 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365802), Class439.smethod_0(-435404847)).ToString());
			CloseWithSL3 = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435347563), Class439.smethod_0(-435404847)).ToString());
			randomTimeCorrection = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435365837), Class439.smethod_0(-435404847)).ToString());
			randomTimeCorrectionFrom = int.Parse(registryKey.GetValue(Class439.smethod_0(-435365858), Class439.smethod_0(-435408758)).ToString());
			randomTimeCorrectionTo = int.Parse(registryKey.GetValue(Class439.smethod_0(-435364871), Class439.smethod_0(-435408758)).ToString());
			sendExecutionTimeAlerts = bool.Parse(registryKey.GetValue(Class439.smethod_0(-435347592), Class439.smethod_0(-435404847)).ToString());
			maxExecutionTime = int.Parse(registryKey.GetValue(Class439.smethod_0(-435347622), Class439.smethod_0(-435408758)).ToString());
			PnL = double.Parse(registryKey.GetValue(Class439.smethod_0(-435365851), Class439.smethod_0(-435408758)).ToString());
			method_6(Key);
			method_8(Key);
			CreateMappingList(MappingList1, Mapping1);
			CreateMappingList(MappingList2, Mapping2);
			CreateMappingList(MappingList3, Mapping3);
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
			registryKey.SetValue(Class439.smethod_0(-435366541), SlowSessionName1);
			registryKey.SetValue(Class439.smethod_0(-435366566), SlowSessionName2);
			registryKey.SetValue(Class439.smethod_0(-435348170), SlowSessionName3);
			registryKey.SetValue(Class439.smethod_0(-435366611), OpenWithLimitOrders1.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366648), CloseWithLimitOrders1.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366636), LimitOrdersTypeOpen1);
			registryKey.SetValue(Class439.smethod_0(-435366669), LimitOrdersTypeClose1);
			registryKey.SetValue(Class439.smethod_0(-435366689), OpenWithLimitOrders2.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366726), CloseWithLimitOrders2.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366778), LimitOrdersTypeOpen2);
			registryKey.SetValue(Class439.smethod_0(-435366803), LimitOrdersTypeClose2);
			registryKey.SetValue(Class439.smethod_0(-435348199), OpenWithLimitOrders3.ToString());
			registryKey.SetValue(Class439.smethod_0(-435348252), CloseWithLimitOrders3.ToString());
			registryKey.SetValue(Class439.smethod_0(-435348288), LimitOrdersTypeOpen3);
			registryKey.SetValue(Class439.smethod_0(-435348305), LimitOrdersTypeClose3);
			registryKey.SetValue(Class439.smethod_0(-435365397), MaxLockAttempts1);
			registryKey.SetValue(Class439.smethod_0(-435365390), MaxLockAttempts2);
			registryKey.SetValue(Class439.smethod_0(-435348470), MaxLockAttempts3);
			registryKey.SetValue(Class439.smethod_0(-435365435), MaxDelay1);
			registryKey.SetValue(Class439.smethod_0(-435365419), MaxDelay2);
			registryKey.SetValue(Class439.smethod_0(-435348451), MaxDelay3);
			registryKey.SetValue(Class439.smethod_0(-435366839), TimeToStartTrade.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366831), TimeToStopTrade.ToString());
			registryKey.SetValue(Class439.smethod_0(-435366856), MinOrdLifetime);
			registryKey.SetValue(Class439.smethod_0(-435366910), TradePause);
			registryKey.SetValue(Class439.smethod_0(-435366896), ReverseTrading);
			registryKey.SetValue(Class439.smethod_0(-435348341), OffsetCalcPeriod);
			registryKey.SetValue(Class439.smethod_0(-435348334), OffsetCalcInterval);
			registryKey.SetValue(Class439.smethod_0(-435348357), OffsetCalcMinticks);
			registryKey.SetValue(Class439.smethod_0(-435348416), VerboseOffsetToLog);
			registryKey.SetValue(Class439.smethod_0(-435366132), suffix1);
			registryKey.SetValue(Class439.smethod_0(-435366114), Mapping1);
			registryKey.SetValue(Class439.smethod_0(-435366167), suffix2);
			registryKey.SetValue(Class439.smethod_0(-435366149), Mapping2);
			registryKey.SetValue(Class439.smethod_0(-435348439), suffix3);
			registryKey.SetValue(Class439.smethod_0(-435348421), Mapping3);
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
			registryKey.SetValue(Class439.smethod_0(-435347667), AllowOpenOnArb1);
			registryKey.SetValue(Class439.smethod_0(-435347662), AllowOpenOnArb2);
			registryKey.SetValue(Class439.smethod_0(-435347709), AllowOpenOnArb3);
			registryKey.SetValue(Class439.smethod_0(-435347696), AllowCloseOnArb1);
			registryKey.SetValue(Class439.smethod_0(-435347738), AllowCloseOnArb2);
			registryKey.SetValue(Class439.smethod_0(-435347724), AllowCloseOnArb3);
			registryKey.SetValue(Class439.smethod_0(-435365791), TPDelay1);
			registryKey.SetValue(Class439.smethod_0(-435365776), TPDelay2);
			registryKey.SetValue(Class439.smethod_0(-435347558), TPDelay2);
			registryKey.SetValue(Class439.smethod_0(-435365821), CloseWithSL1);
			registryKey.SetValue(Class439.smethod_0(-435365802), CloseWithSL2);
			registryKey.SetValue(Class439.smethod_0(-435347563), CloseWithSL3);
			registryKey.SetValue(Class439.smethod_0(-435365837), randomTimeCorrection);
			registryKey.SetValue(Class439.smethod_0(-435365858), randomTimeCorrectionFrom);
			registryKey.SetValue(Class439.smethod_0(-435364871), randomTimeCorrectionTo);
			registryKey.SetValue(Class439.smethod_0(-435347592), sendExecutionTimeAlerts);
			registryKey.SetValue(Class439.smethod_0(-435347622), maxExecutionTime);
			registryKey.SetValue(Class439.smethod_0(-435365851), PnL);
			method_5(Key);
			method_7(Key);
			GClass30.smethod_12(label, ActivityLog, Class439.smethod_0(-435360175), bool_0: false);
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435365076) + ex.Message);
		}
	}

	private void method_5(string string_17)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(string_17 + Class439.smethod_0(-435369556), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			WriteLog(Class439.smethod_0(-435369537) + string_17 + Class439.smethod_0(-435369556));
			return;
		}
		try
		{
			currentUser.DeleteSubKeyTree(string_17 + Class439.smethod_0(-435369583), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			WriteLog(Class439.smethod_0(-435369537) + string_17 + Class439.smethod_0(-435369583));
			return;
		}
		try
		{
			currentUser.DeleteSubKeyTree(string_17 + Class439.smethod_0(-435347750), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
			WriteLog(Class439.smethod_0(-435369537) + string_17 + Class439.smethod_0(-435347750));
			return;
		}
		for (int i = 0; i < lstOpenedOrders1.Count; i++)
		{
			try
			{
				lstOpenedOrders1[i].WriteToRegistry(string_17 + Class439.smethod_0(-435369632) + i);
			}
			catch (Exception)
			{
				WriteLog(Class439.smethod_0(-435369654) + string_17 + Class439.smethod_0(-435369632) + i);
				return;
			}
		}
		for (int j = 0; j < lstOpenedOrders2.Count; j++)
		{
			try
			{
				lstOpenedOrders2[j].WriteToRegistry(string_17 + Class439.smethod_0(-435369684) + j);
			}
			catch (Exception)
			{
				WriteLog(Class439.smethod_0(-435369654) + string_17 + Class439.smethod_0(-435369684) + j);
				return;
			}
		}
		for (int k = 0; k < lstOpenedOrders3.Count; k++)
		{
			try
			{
				lstOpenedOrders3[k].WriteToRegistry(string_17 + Class439.smethod_0(-435347755) + k);
			}
			catch (Exception)
			{
				WriteLog(Class439.smethod_0(-435369654) + string_17 + Class439.smethod_0(-435347755) + k);
				break;
			}
		}
	}

	private void method_6(string string_17)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.OpenSubKey(string_17 + Class439.smethod_0(-435369556));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				FXOrder fXOrder = new FXOrder();
				fXOrder.LoadFromRegistry(string_17 + Class439.smethod_0(-435369674) + subKeyNames[i]);
				fXOrder.ClientOrderId = string.Empty;
				lstOpenedOrders1.Add(fXOrder);
			}
		}
		registryKey = currentUser.OpenSubKey(string_17 + Class439.smethod_0(-435369583));
		if (registryKey != null)
		{
			string[] subKeyNames2 = registryKey.GetSubKeyNames();
			for (int j = 0; j < subKeyNames2.Count(); j++)
			{
				FXOrder fXOrder2 = new FXOrder();
				fXOrder2.LoadFromRegistry(string_17 + Class439.smethod_0(-435369722) + subKeyNames2[j]);
				lstOpenedOrders2.Add(fXOrder2);
			}
		}
		registryKey = currentUser.OpenSubKey(string_17 + Class439.smethod_0(-435347750));
		if (registryKey != null)
		{
			string[] subKeyNames3 = registryKey.GetSubKeyNames();
			for (int k = 0; k < subKeyNames3.Count(); k++)
			{
				FXOrder fXOrder3 = new FXOrder();
				fXOrder3.LoadFromRegistry(string_17 + Class439.smethod_0(-435347777) + subKeyNames3[k]);
				lstOpenedOrders3.Add(fXOrder3);
			}
		}
	}

	private void method_7(string string_17)
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			lstInstruments[i].SaveToRegistry(string_17 + Class439.smethod_0(-435412838) + i);
		}
	}

	private void method_8(string string_17)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(string_17 + Class439.smethod_0(-435412809));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Count(); i++)
			{
				BrightTrioInstrument brightTrioInstrument = new BrightTrioInstrument();
				brightTrioInstrument.LoadFromRegistry(string_17 + Class439.smethod_0(-435412880) + subKeyNames[i]);
				lstInstruments.Add(brightTrioInstrument);
			}
			lstInstruments.Sort(Class582.class582_0.method_3);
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
			if (Sessions.SessionName == SlowSessionName3)
			{
				SlowSession3 = Sessions;
			}
		}
		RefreshAutoMapping();
	}

	public List<FXOrder> GetOpenedOrdersByInstrument(BrightTrioInstrument instr)
	{
		List<FXOrder> list = new List<FXOrder>();
		string tradingNameForInstrument = GetTradingNameForInstrument(instr, suffix1, MappingList1, useSlash1);
		string tradingNameForInstrument2 = GetTradingNameForInstrument(instr, suffix2, MappingList2, useSlash2);
		string tradingNameForInstrument3 = GetTradingNameForInstrument(instr, suffix3, MappingList3, useSlash3);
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
			for (int k = 0; k < lstOpenedOrders3.Count; k++)
			{
				if (GClass86.smethod_2(lstOpenedOrders3[k].Comment, instr.Comment) && lstOpenedOrders3[k].Symbol == tradingNameForInstrument3)
				{
					list.Add(lstOpenedOrders3[k]);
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
		if (SlowSession1 != null && SlowSession2 != null && SlowSession3 != null && SlowSession1.QuotesSession != null && SlowSession2.QuotesSession != null && SlowSession3.QuotesSession != null)
		{
			return (SlowSession1.QuotesSession as GInterface0).GetEquity() + (SlowSession2.QuotesSession as GInterface0).GetEquity() + (SlowSession3.QuotesSession as GInterface0).GetEquity();
		}
		return 0.0;
	}

	public string getEquityPerBroker()
	{
		if (SlowSession1 != null && SlowSession2 != null && SlowSession3 != null && SlowSession1.QuotesSession != null && SlowSession2.QuotesSession != null && SlowSession3.QuotesSession != null)
		{
			return (SlowSession1.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435388342) + (SlowSession2.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441)) + Class439.smethod_0(-435388342) + (SlowSession3.QuotesSession as GInterface0).GetEquity().ToString(Class439.smethod_0(-435391441));
		}
		return string.Empty;
	}

	public string getEquityPercentPerBroker()
	{
		double totalEquity = GetTotalEquity();
		if (SlowSession1 != null && SlowSession2 != null && SlowSession1.QuotesSession != null && SlowSession2.QuotesSession != null)
		{
			return (100.0 * (SlowSession1.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435369730) + (100.0 * (SlowSession2.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435347825) + (100.0 * (SlowSession3.QuotesSession as GInterface0).GetEquity() / totalEquity).ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435369782);
		}
		return Class439.smethod_0(-435347814);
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
		if ((SlowSession3.QuotesSession as GInterface0).Status != 0)
		{
			WriteLog(Class439.smethod_0(-435347860));
			return;
		}
		CloseAll = true;
		new Thread(method_16).Start();
	}

	public bool CheckForCloseAll(BrightTrioInstrument instr)
	{
		List<FXOrder> list = new List<FXOrder>();
		List<FXOrder> list2 = new List<FXOrder>();
		List<FXOrder> list3 = new List<FXOrder>();
		if (!CheckInstrumentCloseAll(instr, list, list2, list3))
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
		if (list2.Count > 0)
		{
			Thread.Sleep(PauseBtwArbOrders * 1000);
		}
		for (int k = 0; k < list3.Count; k++)
		{
			if (!(list3[k].ClientOrderId != string.Empty) || list3[k].StopPrice != 0.0)
			{
				if (list3[k].IsVirtual)
				{
					lstOpenedOrders3.Remove(list3[k]);
					WriteLog(Class439.smethod_0(-435373624) + SlowSession3.SessionName + Class439.smethod_0(-435370259) + list3[k].ToString() + Class439.smethod_0(-435370294));
				}
				else
				{
					CloseOrderByMarket(instr, 2, list3[k]);
				}
				if (k < list3.Count - 1)
				{
					Thread.Sleep(PauseBtwArbOrders * 1000);
				}
			}
		}
		return true;
	}

	public bool CheckInstrumentCloseAll(BrightTrioInstrument instr, List<FXOrder> ordersToClose1, List<FXOrder> ordersToClose2, List<FXOrder> ordersToClose3)
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession2.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession3.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED)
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
			if (ordersToClose3 == null)
			{
				ordersToClose3 = new List<FXOrder>();
			}
			string tradingNameForInstrument = GetTradingNameForInstrument(instr, suffix1, MappingList1, useSlash1);
			string tradingNameForInstrument2 = GetTradingNameForInstrument(instr, suffix2, MappingList2, useSlash2);
			string tradingNameForInstrument3 = GetTradingNameForInstrument(instr, suffix3, MappingList3, useSlash3);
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
			for (int k = 0; k < lstOpenedOrders3.Count; k++)
			{
				if (GClass86.smethod_2(lstOpenedOrders3[k].Comment, instr.Comment) && lstOpenedOrders3[k].Symbol == tradingNameForInstrument3)
				{
					ordersToClose3.Add(lstOpenedOrders3[k]);
				}
			}
			if (ordersToClose1.Count == 0 && ordersToClose2.Count == 0 && ordersToClose3.Count == 0)
			{
				instr.CloseAll = false;
				return false;
			}
			return true;
		}
		return false;
	}

	public bool CloseOrderByMarket(BrightTrioInstrument instr, int index, FXOrder OpenOrder)
	{
		Class588 @class = new Class588();
		@class.fxorder_0 = OpenOrder;
		FXSession fXSession = null;
		fXSession = index switch
		{
			0 => SlowSession1, 
			1 => SlowSession2, 
			_ => SlowSession3, 
		};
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
			switch (index)
			{
			case 0:
				lstOrdersSent1.Add(fXOrder);
				instr.tempId1 = fXOrder.ClientOrderId;
				instr.ProcessingOrder1 = true;
				break;
			case 1:
				lstOrdersSent2.Add(fXOrder);
				instr.tempId2 = fXOrder.ClientOrderId;
				instr.ProcessingOrder2 = true;
				break;
			case 2:
				lstOrdersSent3.Add(fXOrder);
				instr.tempId3 = fXOrder.ClientOrderId;
				instr.ProcessingOrder3 = true;
				break;
			}
			@class.fxorder_0.ClientOrderId = fXOrder.ClientOrderId;
			@class.fxorder_0.TimeSent = DateTime.Now;
			@class.fxorder_0.Manual = true;
			return true;
		}
		return false;
	}

	public double getCurrentPnL()
	{
		double num = PnL;
		try
		{
			if (lstOpenedOrders1.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders1).Sum((Func<FXOrder, double>)Class582.class582_0.method_4);
			}
			if (lstOpenedOrders2.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders2).Sum((Func<FXOrder, double>)Class582.class582_0.method_5);
			}
			if (lstOpenedOrders3.Count > 0)
			{
				num += ((IEnumerable<FXOrder>)lstOpenedOrders3).Sum((Func<FXOrder, double>)Class582.class582_0.method_6);
			}
		}
		catch
		{
		}
		return num;
	}

	public int ordersCount()
	{
		return lstOpenedOrders1.Count + lstOpenedOrders2.Count + lstOpenedOrders3.Count;
	}

	public bool ProcessOrder(FXSession session, FXOrder order)
	{
		Class583 @class = new Class583();
		@class.fxorder_0 = order;
		@class.brightTrioStrategy_0 = this;
		if (session != SlowSession1 && session != SlowSession2 && session != SlowSession3)
		{
			return false;
		}
		FXOrder fXOrder = null;
		@class.fxorder_1 = null;
		FXOrder fXOrder2 = null;
		FXOrder fXOrder3 = null;
		BrightTrioInstrument brightTrioInstrument = null;
		List<FXOrder> list = null;
		List<FXOrder> list2 = null;
		List<FXOrder> list3 = null;
		List<FXOrder> list4 = null;
		FXSession fxsession_ = SlowSession1;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		int int_ = 1;
		if (session == SlowSession1)
		{
			flag = true;
			int_ = 1;
		}
		if (session == SlowSession2)
		{
			flag2 = true;
			int_ = 2;
		}
		if (session == SlowSession3)
		{
			flag3 = true;
			int_ = 3;
		}
		if (flag)
		{
			if (@class.fxorder_0.ClientOrderId != string.Empty)
			{
				fXOrder = lstOrdersSent1.FirstOrDefault(@class.method_0);
				if (fXOrder != null && @class.fxorder_0.Symbol == string.Empty)
				{
					@class.fxorder_0.Symbol = fXOrder.Symbol;
				}
				fXOrder2 = lstOpenedOrders2.FirstOrDefault(@class.method_1);
				list2 = lstOpenedOrders2;
				list4 = lstHistoryOrders2;
				fxsession_ = SlowSession2;
				if (fXOrder2 == null)
				{
					fXOrder2 = lstOpenedOrders3.FirstOrDefault(@class.method_2);
					list2 = lstOpenedOrders3;
					list4 = lstHistoryOrders3;
					fxsession_ = SlowSession3;
				}
				brightTrioInstrument = lstInstruments.FirstOrDefault(@class.method_3);
				if (fXOrder2 == null)
				{
					@class.fxorder_1 = lstOpenedOrders1.FirstOrDefault(@class.method_4);
				}
				else
				{
					@class.fxorder_1 = lstOpenedOrders1.FirstOrDefault(@class.method_5);
				}
			}
			if (@class.fxorder_0.APIclientId != string.Empty)
			{
				fXOrder3 = lstOpenedOrders1.FirstOrDefault(@class.method_6);
			}
			if (@class.fxorder_1 == null)
			{
				@class.fxorder_1 = lstOpenedOrders1.FirstOrDefault(@class.method_7);
			}
			list = lstOpenedOrders1;
			list3 = lstHistoryOrders1;
		}
		else if (flag2)
		{
			if (@class.fxorder_0.ClientOrderId != string.Empty)
			{
				fXOrder = lstOrdersSent2.FirstOrDefault(@class.method_8);
				if (fXOrder != null && @class.fxorder_0.Symbol == string.Empty)
				{
					@class.fxorder_0.Symbol = fXOrder.Symbol;
				}
				fXOrder2 = lstOpenedOrders1.FirstOrDefault(@class.method_9);
				list4 = lstHistoryOrders1;
				list2 = lstOpenedOrders1;
				if (fXOrder2 == null)
				{
					list4 = lstHistoryOrders3;
					list2 = lstOpenedOrders3;
					fXOrder2 = lstOpenedOrders3.FirstOrDefault(@class.method_10);
					fxsession_ = SlowSession3;
				}
				brightTrioInstrument = lstInstruments.FirstOrDefault(@class.method_11);
				if (fXOrder2 == null)
				{
					@class.fxorder_1 = lstOpenedOrders2.FirstOrDefault(@class.method_12);
				}
				else
				{
					@class.fxorder_1 = lstOpenedOrders2.FirstOrDefault(@class.method_13);
				}
			}
			if (@class.fxorder_0.APIclientId != string.Empty)
			{
				fXOrder3 = lstOpenedOrders2.FirstOrDefault(@class.method_14);
			}
			if (@class.fxorder_1 == null)
			{
				@class.fxorder_1 = lstOpenedOrders2.FirstOrDefault(@class.method_15);
			}
			list = lstOpenedOrders2;
			list3 = lstHistoryOrders2;
		}
		else if (flag3)
		{
			if (@class.fxorder_0.ClientOrderId != string.Empty)
			{
				fXOrder = lstOrdersSent3.FirstOrDefault(@class.method_16);
				if (fXOrder != null && @class.fxorder_0.Symbol == string.Empty)
				{
					@class.fxorder_0.Symbol = fXOrder.Symbol;
				}
				fXOrder2 = lstOpenedOrders1.FirstOrDefault(@class.method_17);
				list2 = lstOpenedOrders1;
				list4 = lstHistoryOrders1;
				if (fXOrder2 == null)
				{
					list2 = lstOpenedOrders2;
					list4 = lstHistoryOrders2;
					fXOrder2 = lstOpenedOrders2.FirstOrDefault(@class.method_18);
					fxsession_ = SlowSession2;
				}
				brightTrioInstrument = lstInstruments.FirstOrDefault(@class.method_19);
				if (fXOrder2 == null)
				{
					@class.fxorder_1 = lstOpenedOrders3.FirstOrDefault(@class.method_20);
				}
				else
				{
					@class.fxorder_1 = lstOpenedOrders3.FirstOrDefault(@class.method_21);
				}
			}
			if (@class.fxorder_0.APIclientId != string.Empty)
			{
				fXOrder3 = lstOpenedOrders3.FirstOrDefault(@class.method_22);
			}
			if (@class.fxorder_1 == null)
			{
				@class.fxorder_1 = lstOpenedOrders3.FirstOrDefault(@class.method_23);
			}
			list = lstOpenedOrders3;
			list3 = lstHistoryOrders3;
		}
		if (@class.fxorder_0.Status == ordStatus.FILLED && list3 != null && list3.Exists(@class.method_24))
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
			Class579 class2 = new Class579();
			class2.class583_0 = @class;
			class2.string_0 = (flag ? suffix1 : suffix2);
			class2.list_0 = (flag ? MappingList1 : MappingList2);
			class2.bool_0 = (flag ? useSlash1 : useSlash2);
			brightTrioInstrument = lstInstruments.FirstOrDefault(class2.method_0);
			if (brightTrioInstrument == null)
			{
				WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + class2.class583_0.fxorder_1.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + class2.class583_0.fxorder_1.Symbol + Class439.smethod_0(-435347934));
				return true;
			}
			if (class2.class583_0.fxorder_0.Profit != 0.0)
			{
				PnL += class2.class583_0.fxorder_0.Profit + class2.class583_0.fxorder_0.Comission;
			}
			else
			{
				class2.class583_0.fxorder_1.smethod_5(session, 1.0);
				class2.class583_0.fxorder_1.smethod_6(session, flag ? brightTrioInstrument.Comission1 : brightTrioInstrument.Comission2);
				PnL += class2.class583_0.fxorder_1.Profit;
			}
			brightTrioInstrument.tempId1 = string.Empty;
			brightTrioInstrument.tempId2 = string.Empty;
			brightTrioInstrument.tempId3 = string.Empty;
			class2.class583_0.fxorder_1.ClientOrderId = string.Empty;
			class2.class583_0.fxorder_1.Manual = false;
			FXOrder fXOrder4 = new FXOrder(class2.class583_0.fxorder_1);
			fXOrder4.FillPrice = class2.class583_0.fxorder_0.FillPrice;
			fXOrder4.Side = ((class2.class583_0.fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
			fXOrder4.IsVirtual = true;
			fXOrder4.CreationDate = DateTime.Now;
			double hiddenStopLoss = 0.0;
			double hiddenTakeProfit = 0.0;
			double num = brightTrioInstrument.StopLoss;
			double takeProfit = brightTrioInstrument.TakeProfit;
			if (brightTrioInstrument.SpreadSL)
			{
				num *= Math.Max(brightTrioInstrument.CurrSpreadSlow1, brightTrioInstrument.CurrSpreadSlow2);
			}
			if (fXOrder4.Side == ordSide.BUY)
			{
				if (num != 0.0)
				{
					hiddenStopLoss = fXOrder4.FillPrice - num * Math.Pow(10.0, -brightTrioInstrument.Digits);
				}
				if (takeProfit != 0.0)
				{
					hiddenTakeProfit = fXOrder4.FillPrice + takeProfit * Math.Pow(10.0, -brightTrioInstrument.Digits);
				}
			}
			else
			{
				if (num != 0.0)
				{
					hiddenStopLoss = fXOrder4.FillPrice + num * Math.Pow(10.0, -brightTrioInstrument.Digits);
				}
				if (takeProfit != 0.0)
				{
					hiddenTakeProfit = fXOrder4.FillPrice - takeProfit * Math.Pow(10.0, -brightTrioInstrument.Digits);
				}
			}
			fXOrder4.HiddenStopLoss = hiddenStopLoss;
			fXOrder4.HiddenTakeProfit = hiddenTakeProfit;
			WriteLog(Class439.smethod_0(-435347948) + fXOrder4.ToString() + Class439.smethod_0(-435355143));
			list.Remove(class2.class583_0.fxorder_1);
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
			if (brightTrioInstrument != null)
			{
				if (flag)
				{
					brightTrioInstrument.ProcessingOrder1 = false;
					brightTrioInstrument.tempId1 = string.Empty;
				}
				else if (flag2)
				{
					brightTrioInstrument.ProcessingOrder2 = false;
					brightTrioInstrument.tempId2 = string.Empty;
				}
				else if (flag3)
				{
					brightTrioInstrument.ProcessingOrder3 = false;
					brightTrioInstrument.tempId3 = string.Empty;
				}
				if (flag && @class.fxorder_0.Status == ordStatus.FILLED)
				{
					int_28 = 0;
				}
				if (flag2 && @class.fxorder_0.Status == ordStatus.FILLED)
				{
					int_29 = 0;
				}
				if (flag3 && @class.fxorder_0.Status == ordStatus.FILLED)
				{
					int_30 = 0;
				}
			}
			if (brightTrioInstrument != null && @class.fxorder_1 != null && @class.fxorder_1.Manual)
			{
				if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
				{
					if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)))
					{
						errorCounter++;
					}
					@class.fxorder_1.ClientOrderId = string.Empty;
					@class.fxorder_1.CloseOrderId = string.Empty;
					@class.fxorder_1.Manual = false;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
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
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + @class.fxorder_1.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_1.Symbol + Class439.smethod_0(-435355217) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435410649)) + Class439.smethod_0(-435364624) + @class.fxorder_1.ExecutionTimeClose + Class439.smethod_0(-435364642));
					if (@class.fxorder_0.Profit != 0.0)
					{
						PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
					}
					else
					{
						@class.fxorder_1.smethod_5(session, 1.0);
						@class.fxorder_1.smethod_6(session, flag ? brightTrioInstrument.Comission1 : brightTrioInstrument.Comission2);
						PnL += @class.fxorder_1.Profit;
					}
					list3.Add(@class.fxorder_1);
					list.Remove(@class.fxorder_1);
					NewOrder = true;
					return true;
				}
			}
			if (brightTrioInstrument != null && @class.fxorder_1 == null && fXOrder != null && fXOrder.Manual)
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
						slippageOpen = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -brightTrioInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -brightTrioInstrument.Digits))));
						num2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
					}
					if (sendExecutionTimeAlerts && num2 >= maxExecutionTime)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), num2, maxExecutionTime)));
					}
					@class.fxorder_0.SlippageOpen = slippageOpen;
					@class.fxorder_0.ExecutionTimeOpen = num2;
					@class.fxorder_0.Comment = brightTrioInstrument.Comment;
					@class.fxorder_0.LockOrderId = Class439.smethod_0(-435364651);
					if (@class.fxorder_0.FilledQty > 0.0)
					{
						@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
					}
					list.Add(@class.fxorder_0);
					@class.fxorder_0.ClientOrderId = string.Empty;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364698) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen + Class439.smethod_0(-435364789));
					method_10(session, @class.fxorder_0, brightTrioInstrument);
					return true;
				}
			}
			if (brightTrioInstrument != null)
			{
				if ((@class.fxorder_0.Status == ordStatus.CANCELED || @class.fxorder_0.Status == ordStatus.REJECTED) && @class.fxorder_0.FilledQty == 0.0)
				{
					if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)))
					{
						errorCounter++;
					}
					if (@class.fxorder_1 == null && fXOrder2 == null && fXOrder != null)
					{
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
					}
					if (@class.fxorder_1 != null)
					{
						if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)))
						{
							@class.fxorder_1.errorCounter++;
						}
						@class.fxorder_1.ClientOrderId = string.Empty;
						@class.fxorder_1.CloseOrderId = string.Empty;
						@class.fxorder_1.Manual = false;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364800) + @class.fxorder_1.ExchangeOrderId + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
						if (@class.fxorder_1.errorCounter > 10 && (session.quoteConnectionType == SessionType.MT4 || session.quoteConnectionType == SessionType.MT5))
						{
							WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364800) + @class.fxorder_1.ExchangeOrderId + Class439.smethod_0(-435364784));
							list.Remove(@class.fxorder_1);
						}
					}
					if (fXOrder2 != null)
					{
						if (!@class.fxorder_0.Comment.ToLower().Contains(Class439.smethod_0(-435365367)))
						{
							fXOrder2.errorCounter++;
						}
						fXOrder2.ClientOrderId = string.Empty;
						fXOrder2.CloseOrderId = string.Empty;
						fXOrder2.Manual = false;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364367) + @class.fxorder_0.Comment);
						if (MaxLockAttempts1 > 0 && fXOrder2.errorCounter >= MaxLockAttempts1)
						{
							WriteLog(string.Format(Class439.smethod_0(-435364834), fXOrder2.errorCounter));
							brightTrioInstrument.Enabled = false;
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
						num4 = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -brightTrioInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -brightTrioInstrument.Digits))));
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
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + @class.fxorder_1.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_1.Symbol + Class439.smethod_0(-435355217) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + brightTrioInstrument.Digits) + Class439.smethod_0(-435363918) + num3 + Class439.smethod_0(-435363943) + num4 + Class439.smethod_0(-435364789));
						list.Remove(@class.fxorder_1);
						list3.Add(@class.fxorder_1);
						if (fXOrder2.IsVirtual)
						{
							fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
							fXOrder2.smethod_5(fxsession_, 1.0);
							WriteLog(Class439.smethod_0(-435348930) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435364088) + fXOrder2.Profit.ToString(Class439.smethod_0(-435364124)));
							list2.Remove(fXOrder2);
							list4.Add(fXOrder2);
						}
					}
					else
					{
						@class.fxorder_0.SlippageOpen = num4;
						@class.fxorder_0.ExecutionTimeOpen = num3;
						@class.fxorder_0.Comment = brightTrioInstrument.Comment;
						@class.fxorder_0.LockOrderId = fXOrder2.ExchangeOrderId;
						if (@class.fxorder_0.FilledQty > 0.0)
						{
							@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
						}
						list.Add(@class.fxorder_0);
						@class.fxorder_0.ClientOrderId = string.Empty;
						WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364109) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + num4 + Class439.smethod_0(-435364789));
						method_10(session, @class.fxorder_0, brightTrioInstrument);
						if (fXOrder2.IsVirtual)
						{
							fXOrder2.ClosePrice = @class.fxorder_0.FillPrice;
							fXOrder2.smethod_5(fxsession_, 1.0);
							WriteLog(Class439.smethod_0(-435348930) + fXOrder2.ExchangeOrderId.ToString() + Class439.smethod_0(-435364088) + fXOrder2.Profit.ToString(Class439.smethod_0(-435364124)));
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
					}
					NewOrder = true;
					return true;
				}
				if (@class.fxorder_0.Status == ordStatus.FILLED && @class.fxorder_1 != null)
				{
					errorCounter = 0;
					int executionTimeClose2 = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
					@class.fxorder_1.ExecutionTimeClose = executionTimeClose2;
					int slippageClose = 0;
					if (brightTrioInstrument != null)
					{
						slippageClose = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -brightTrioInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -brightTrioInstrument.Digits))));
					}
					if (sendExecutionTimeAlerts && @class.fxorder_1.ExecutionTimeClose >= maxExecutionTime)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), @class.fxorder_1.ExecutionTimeClose, maxExecutionTime)));
					}
					@class.fxorder_1.SlippageClose = slippageClose;
					@class.fxorder_1.ClosePrice = @class.fxorder_0.FillPrice;
					@class.fxorder_1.CloseDate = DateTime.Now;
					@class.fxorder_1.Profit = @class.fxorder_0.Profit;
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435365097) + @class.fxorder_1.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + @class.fxorder_1.Symbol + Class439.smethod_0(-435355217) + @class.fxorder_0.FillPrice.ToString(Class439.smethod_0(-435409133) + brightTrioInstrument.Digits) + Class439.smethod_0(-435363918) + @class.fxorder_1.ExecutionTimeClose + Class439.smethod_0(-435363943) + slippageClose + Class439.smethod_0(-435364789));
					list3.Add(@class.fxorder_1);
					list.Remove(@class.fxorder_1);
					if (@class.fxorder_0.Profit != 0.0)
					{
						PnL += @class.fxorder_0.Profit + @class.fxorder_0.Comission;
					}
					else
					{
						@class.fxorder_1.smethod_5(session, 1.0);
						@class.fxorder_1.smethod_6(session, flag ? brightTrioInstrument.Comission1 : brightTrioInstrument.Comission2);
						PnL += @class.fxorder_1.Profit;
					}
					@class.fxorder_0.errorCounter = 0;
					@class.fxorder_0.ClientOrderId = string.Empty;
					@class.fxorder_0.Manual = false;
					@class.fxorder_0.HiddenStopLoss = 0.0;
					@class.fxorder_0.HiddenTakeProfit = 0.0;
					@class.fxorder_0.Comment = brightTrioInstrument.Comment;
					@class.fxorder_0.Side = ((@class.fxorder_1.Side == ordSide.BUY) ? ordSide.SELL : ordSide.BUY);
					@class.fxorder_0.CreationDate = DateTime.Now;
					@class.fxorder_0.IsVirtual = true;
					WriteLog(Class439.smethod_0(-435364286) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364259));
					list.Add(@class.fxorder_0);
					method_9(@class.fxorder_0, brightTrioInstrument, int_);
					NewOrder = true;
					return true;
				}
				if ((@class.fxorder_0.Status == ordStatus.FILLED || (@class.fxorder_0.Status == ordStatus.CANCELED && @class.fxorder_0.FilledQty > 0.0)) && @class.fxorder_1 == null)
				{
					errorCounter = 0;
					int slippageOpen2 = 0;
					if (fXOrder != null)
					{
						int executionTimeOpen = (int)(DateTime.Now - fXOrder.TimeSent).TotalMilliseconds;
						@class.fxorder_0.ExecutionTimeOpen = executionTimeOpen;
						slippageOpen2 = ((@class.fxorder_0.Side != 0) ? ((int)((fXOrder.RequestedPrice - @class.fxorder_0.FillPrice) / Math.Pow(10.0, -brightTrioInstrument.Digits))) : ((int)((@class.fxorder_0.FillPrice - fXOrder.RequestedPrice) / Math.Pow(10.0, -brightTrioInstrument.Digits))));
					}
					if (sendExecutionTimeAlerts && @class.fxorder_0.ExecutionTimeOpen >= maxExecutionTime)
					{
						pendingAlerts.Add(new PendingAlert(Class439.smethod_0(-435364485), Class439.smethod_0(-435364538) + label + string.Format(Class439.smethod_0(-435364522), @class.fxorder_0.ExecutionTimeOpen, maxExecutionTime)));
					}
					@class.fxorder_0.SlippageOpen = slippageOpen2;
					@class.fxorder_0.Comment = brightTrioInstrument.Comment;
					if (@class.fxorder_0.FilledQty > 0.0)
					{
						@class.fxorder_0.Volume = @class.fxorder_0.FilledQty;
					}
					@class.fxorder_0.ClientOrderId = string.Empty;
					list.Add(@class.fxorder_0);
					WriteLog(Class439.smethod_0(-435373624) + session.SessionName + Class439.smethod_0(-435364357) + @class.fxorder_0.ToString() + Class439.smethod_0(-435364228) + @class.fxorder_0.Symbol + Class439.smethod_0(-435364109) + @class.fxorder_0.ExecutionTimeOpen + Class439.smethod_0(-435364762) + slippageOpen2 + Class439.smethod_0(-435364789));
					method_9(@class.fxorder_0, brightTrioInstrument, int_);
					method_10(session, @class.fxorder_0, brightTrioInstrument);
					NewOrder = true;
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private void method_9(FXOrder fxorder_0, BrightTrioInstrument brightTrioInstrument_0, int int_33)
	{
		if (fxorder_0.HiddenStopLoss != 0.0 && fxorder_0.HiddenTakeProfit != 0.0)
		{
			return;
		}
		double hiddenStopLoss = 0.0;
		double hiddenTakeProfit = 0.0;
		double num = brightTrioInstrument_0.StopLoss;
		double num2 = brightTrioInstrument_0.TakeProfit;
		if (int_33 == 2 && brightTrioInstrument_0.StopLoss2 > 0.0)
		{
			num = brightTrioInstrument_0.StopLoss2;
		}
		if (int_33 == 2 && brightTrioInstrument_0.TakeProfit2 > 0.0)
		{
			num2 = brightTrioInstrument_0.TakeProfit2;
		}
		if (int_33 == 3 && brightTrioInstrument_0.StopLoss3 > 0.0)
		{
			num = brightTrioInstrument_0.StopLoss3;
		}
		if (int_33 == 3 && brightTrioInstrument_0.TakeProfit3 > 0.0)
		{
			num2 = brightTrioInstrument_0.TakeProfit3;
		}
		if (brightTrioInstrument_0.SpreadSL)
		{
			num *= Math.Max(brightTrioInstrument_0.CurrSpreadSlow1, brightTrioInstrument_0.CurrSpreadSlow2);
		}
		if (fxorder_0.Side == ordSide.BUY)
		{
			if (num != 0.0)
			{
				hiddenStopLoss = fxorder_0.FillPrice - num * Math.Pow(10.0, -brightTrioInstrument_0.Digits);
			}
			if (num2 != 0.0)
			{
				hiddenTakeProfit = fxorder_0.FillPrice + num2 * Math.Pow(10.0, -brightTrioInstrument_0.Digits);
			}
		}
		else
		{
			if (num != 0.0)
			{
				hiddenStopLoss = fxorder_0.FillPrice + num * Math.Pow(10.0, -brightTrioInstrument_0.Digits);
			}
			if (num2 != 0.0)
			{
				hiddenTakeProfit = fxorder_0.FillPrice - num2 * Math.Pow(10.0, -brightTrioInstrument_0.Digits);
			}
		}
		fxorder_0.HiddenStopLoss = hiddenStopLoss;
		fxorder_0.HiddenTakeProfit = hiddenTakeProfit;
		WriteLog(Class439.smethod_0(-435364139) + fxorder_0.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fxorder_0.Symbol + Class439.smethod_0(-435370966) + hiddenStopLoss.ToString(Class439.smethod_0(-435409133) + brightTrioInstrument_0.Digits) + Class439.smethod_0(-435371008) + hiddenTakeProfit.ToString(Class439.smethod_0(-435409133) + brightTrioInstrument_0.Digits) + Class439.smethod_0(-435370989));
	}

	private void method_10(FXSession fxsession_0, FXOrder fxorder_0, BrightTrioInstrument brightTrioInstrument_0)
	{
		if (fxorder_0.ClientOrderId != string.Empty || fxorder_0.APIclientId != string.Empty || HardSLFactor == 0 || (fxsession_0.tradeConnectionType != SessionType.MT4 && fxsession_0.tradeConnectionType != SessionType.MT5) || (fxorder_0.RealStopLoss != 0.0 && fxorder_0.RealTakeProfit != 0.0))
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = (double)HardSLFactor * brightTrioInstrument_0.StopLoss;
		double num4 = (double)HardSLFactor * brightTrioInstrument_0.TakeProfit;
		if (fxorder_0.Side == ordSide.BUY)
		{
			if (num3 != 0.0)
			{
				num = fxorder_0.FillPrice - num3 * Math.Pow(10.0, -brightTrioInstrument_0.Digits);
			}
			if (num4 != 0.0)
			{
				num2 = fxorder_0.FillPrice + num4 * Math.Pow(10.0, -brightTrioInstrument_0.Digits);
			}
		}
		else
		{
			if (num3 != 0.0)
			{
				num = fxorder_0.FillPrice + num3 * Math.Pow(10.0, -brightTrioInstrument_0.Digits);
			}
			if (num4 != 0.0)
			{
				num2 = fxorder_0.FillPrice - num4 * Math.Pow(10.0, -brightTrioInstrument_0.Digits);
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

	public void ProcessTick(FXSession session, GClass47 Symbol)
	{
		if (session == SlowSession1 || session == SlowSession2 || session == SlowSession3)
		{
			method_11(session, Symbol);
		}
		if (session == FastSession)
		{
			OnFastNewQuote(Symbol);
		}
	}

	private void method_11(FXSession fxsession_0, GClass47 gclass47_0)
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
					if ((FastSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast1).TotalMinutes > (double)OffsetCalcPeriod)
					{
						if (lstInstruments[i].TicksSlow1.Count == 0)
						{
							lstInstruments[i].OffsetCalcTimeStart1 = DateTime.Now;
						}
						lstInstruments[i].TicksSlow1.Add(new Tick(DateTime.Now, gclass47_0.double_4, gclass47_0.double_5));
						if ((DateTime.Now - lstInstruments[i].OffsetCalcTimeStart1).TotalSeconds > (double)OffsetCalcInterval)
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
				}
				if (fxsession_0 == SlowSession1 && gclass47_0.Name.Equals(GetTradingNameForInstrument(lstInstruments[i], suffix1, MappingList1, useSlash1)))
				{
					method_12(1, lstInstruments[i], gclass47_0.Name, gclass47_0.double_5, gclass47_0.double_4);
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
					if ((FastSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast2).TotalMinutes > (double)OffsetCalcPeriod)
					{
						if (lstInstruments[i].TicksSlow2.Count == 0)
						{
							lstInstruments[i].OffsetCalcTimeStart2 = DateTime.Now;
						}
						lstInstruments[i].TicksSlow2.Add(new Tick(DateTime.Now, gclass47_0.double_4, gclass47_0.double_5));
						if ((DateTime.Now - lstInstruments[i].OffsetCalcTimeStart2).TotalSeconds > (double)OffsetCalcInterval)
						{
							if (!lstInstruments[i].RecalculateOffsets(2, OffsetCalcMinticks, out var Message2))
							{
								if (VerboseOffsetToLog)
								{
									WriteLog(Message2);
								}
							}
							else if (VerboseOffsetToLog)
							{
								WriteLog(Message2);
							}
						}
					}
				}
				if (fxsession_0 == SlowSession2 && gclass47_0.Name.Equals(GetTradingNameForInstrument(lstInstruments[i], suffix2, MappingList2, useSlash2)))
				{
					method_12(2, lstInstruments[i], gclass47_0.Name, gclass47_0.double_5, gclass47_0.double_4);
				}
				if (fxsession_0 == SlowSession3 && gclass47_0.Name.Equals(GetNameForInstrument(lstInstruments[i].Name, suffix3, MappingList3, useSlash3)))
				{
					lstInstruments[i].lastTickReceiveTime3 = DateTime.Now;
					double currBid3 = lstInstruments[i].CurrBid3;
					double currAsk3 = lstInstruments[i].CurrAsk3;
					double num3 = Math.Pow(10.0, -lstInstruments[i].Digits);
					if (Math.Abs(currBid3 - gclass47_0.double_4) < num3 / 10.0 && Math.Abs(currAsk3 - gclass47_0.double_5) < num3 / 10.0)
					{
						continue;
					}
					lstInstruments[i].CurrBid3 = gclass47_0.double_4;
					lstInstruments[i].CurrAsk3 = gclass47_0.double_5;
					lstInstruments[i].CurrSpreadSlow3 = (gclass47_0.double_5 - gclass47_0.double_4) / num3;
					if (lstInstruments[i].MinSpreadSlow3 < 0.0)
					{
						lstInstruments[i].spreads1.AddRecord(lstInstruments[i].CurrSpreadSlow3);
					}
					if ((FastSession.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast3).TotalMinutes > (double)OffsetCalcPeriod)
					{
						if (lstInstruments[i].TicksSlow3.Count == 0)
						{
							lstInstruments[i].OffsetCalcTimeStart3 = DateTime.Now;
						}
						lstInstruments[i].TicksSlow3.Add(new Tick(DateTime.Now, gclass47_0.double_4, gclass47_0.double_5));
						if ((DateTime.Now - lstInstruments[i].OffsetCalcTimeStart3).TotalSeconds > (double)OffsetCalcInterval)
						{
							if (!lstInstruments[i].RecalculateOffsets(3, OffsetCalcMinticks, out var Message3))
							{
								if (VerboseOffsetToLog)
								{
									WriteLog(Message3);
								}
							}
							else if (VerboseOffsetToLog)
							{
								WriteLog(Message3);
							}
						}
					}
				}
				if (fxsession_0 == SlowSession3 && gclass47_0.Name.Equals(GetTradingNameForInstrument(lstInstruments[i], suffix3, MappingList3, useSlash3)))
				{
					method_12(3, lstInstruments[i], gclass47_0.Name, gclass47_0.double_5, gclass47_0.double_4);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_12(int int_33, BrightTrioInstrument brightTrioInstrument_0, string string_17, double double_2, double double_3)
	{
		Class587 @class = new Class587();
		@class.brightTrioInstrument_0 = brightTrioInstrument_0;
		if (!enabled || @class.brightTrioInstrument_0.CloseAll || !@class.brightTrioInstrument_0.Enabled || !AllConnected())
		{
			return;
		}
		List<FXOrder> list = null;
		List<FXOrder> source = null;
		List<FXOrder> source2 = null;
		List<FXOrder> list2 = null;
		List<FXOrder> list3 = null;
		FXSession fxsession_ = null;
		FXSession fXSession = null;
		FXSession fXSession2 = null;
		string empty = string.Empty;
		string empty2 = string.Empty;
		List<string> mappingList = null;
		List<string> mappingList2 = null;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		bool useSlash = false;
		bool useSlash2 = false;
		int num4 = 0;
		switch (int_33)
		{
		case 1:
			list = lstOpenedOrders1;
			source = lstOpenedOrders2;
			source2 = lstOpenedOrders3;
			fxsession_ = SlowSession1;
			fXSession = SlowSession2;
			fXSession2 = SlowSession3;
			_ = suffix1;
			empty = suffix2;
			empty2 = suffix3;
			mappingList = MappingList2;
			mappingList2 = MappingList3;
			num = @class.brightTrioInstrument_0.Lots1;
			num2 = @class.brightTrioInstrument_0.Lots2;
			num3 = @class.brightTrioInstrument_0.Lots3;
			list2 = lstOrdersSent2;
			list3 = lstOrdersSent3;
			useSlash = this.useSlash2;
			useSlash2 = useSlash3;
			num4 = TPDelay1;
			break;
		case 2:
			list = lstOpenedOrders2;
			source = lstOpenedOrders1;
			source2 = lstOpenedOrders3;
			fxsession_ = SlowSession2;
			fXSession = SlowSession1;
			fXSession2 = SlowSession3;
			_ = suffix2;
			empty = suffix1;
			empty2 = suffix3;
			mappingList = MappingList1;
			mappingList2 = MappingList3;
			num = @class.brightTrioInstrument_0.Lots2;
			num2 = @class.brightTrioInstrument_0.Lots1;
			num3 = @class.brightTrioInstrument_0.Lots3;
			list2 = lstOrdersSent1;
			list3 = lstOrdersSent3;
			useSlash = useSlash1;
			useSlash2 = useSlash3;
			num4 = TPDelay2;
			break;
		case 3:
			list = lstOpenedOrders3;
			source = lstOpenedOrders1;
			source2 = lstOpenedOrders2;
			fxsession_ = SlowSession3;
			fXSession = SlowSession1;
			fXSession2 = SlowSession2;
			_ = suffix3;
			empty = suffix1;
			empty2 = suffix2;
			mappingList = MappingList1;
			mappingList2 = MappingList2;
			num = @class.brightTrioInstrument_0.Lots3;
			num2 = @class.brightTrioInstrument_0.Lots1;
			num3 = @class.brightTrioInstrument_0.Lots2;
			list2 = lstOrdersSent1;
			list3 = lstOrdersSent2;
			useSlash = useSlash1;
			useSlash2 = this.useSlash2;
			num4 = TPDelay3;
			break;
		}
		try
		{
			double num5 = Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits - 1);
			double num6 = (double_2 - double_3) / Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits);
			for (int i = 0; i < list.Count; i++)
			{
				FXOrder fXOrder = list[i];
				lock (fXOrder.lockObj)
				{
					if (fXOrder.Symbol != string_17 || fXOrder.ClientOrderId != string.Empty || fXOrder.LockOrderId != string.Empty || !GClass86.smethod_2(fXOrder.Comment, @class.brightTrioInstrument_0.Comment))
					{
						continue;
					}
					double num7;
					double num8;
					if (fXOrder.Side == ordSide.BUY)
					{
						num7 = double_3;
						num8 = (double_3 - fXOrder.FillPrice) / Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits);
					}
					else
					{
						num7 = double_2;
						num8 = (fXOrder.FillPrice - double_2) / Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits);
					}
					if (Math.Abs(num7) < 1E-05)
					{
						continue;
					}
					try
					{
						fXOrder.smethod_5(fxsession_, 1.0);
					}
					catch
					{
					}
					bool flag = fXOrder.HiddenStopLoss > 1E-05 && ((fXOrder.Side == ordSide.BUY && !(fXOrder.HiddenStopLoss < num7)) || (fXOrder.Side == ordSide.SELL && fXOrder.HiddenStopLoss <= num7));
					bool flag2 = fXOrder.HiddenTakeProfit > 1E-05 && ((fXOrder.Side == ordSide.BUY && !(num7 < fXOrder.HiddenTakeProfit)) || (fXOrder.Side == ordSide.SELL && num7 <= fXOrder.HiddenTakeProfit));
					bool flag3 = @class.brightTrioInstrument_0.OrderLifeTime > 0 && (DateTime.Now - fXOrder.CreationDate).TotalSeconds >= (double)@class.brightTrioInstrument_0.OrderLifeTime;
					if (flag || flag2 || flag3)
					{
						Class585 class2 = new Class585();
						class2.class587_0 = @class;
						string text = Class439.smethod_0(-435371318);
						string text2 = string.Empty;
						if (flag3)
						{
							text2 = text2 + text + Class439.smethod_0(-435371324) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435371305);
						}
						if (flag)
						{
							text2 = text2 + text + Class439.smethod_0(-435371324) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435371341) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + class2.class587_0.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435371362) + num7.ToString(Class439.smethod_0(-435409133) + class2.class587_0.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435371397) + num6.ToString(Class439.smethod_0(-435409158));
						}
						if (flag2)
						{
							text2 = text2 + text + Class439.smethod_0(-435371324) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435371455) + fXOrder.HiddenTakeProfit.ToString(Class439.smethod_0(-435409133) + class2.class587_0.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435371362) + num7.ToString(Class439.smethod_0(-435409133) + class2.class587_0.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435371397) + num6.ToString(Class439.smethod_0(-435409158));
						}
						int num9 = 0;
						for (int j = 0; j < list.Count; j++)
						{
							if (list[j].Symbol == string_17 && GClass86.smethod_2(list[j].Comment, class2.class587_0.brightTrioInstrument_0.Comment))
							{
								num9++;
							}
						}
						FXOrder fXOrder2 = new FXOrder();
						fXOrder2.TimeSent = DateTime.Now;
						class2.string_0 = GetTradingNameForInstrument(class2.class587_0.brightTrioInstrument_0, empty, mappingList, useSlash);
						class2.string_1 = GetTradingNameForInstrument(class2.class587_0.brightTrioInstrument_0, empty2, mappingList2, useSlash2);
						GClass47 symbolByName = (fXSession.QuotesSession as GInterface0).GetSymbolByName(class2.string_0);
						GClass47 symbolByName2 = (fXSession2.QuotesSession as GInterface0).GetSymbolByName(class2.string_1);
						if (symbolByName == null && symbolByName2 == null)
						{
							continue;
						}
						FXOrder fXOrder3 = source.FirstOrDefault(class2.method_0);
						source2.FirstOrDefault(class2.method_1);
						GClass47 gClass = symbolByName;
						double num10 = num2;
						FXSession fXSession3 = fXSession;
						List<FXOrder> list4 = list2;
						fXOrder2.Symbol = class2.string_0;
						if (fXOrder3 != null)
						{
							gClass = symbolByName2;
							num10 = num3;
							fXSession3 = fXSession2;
							list4 = list3;
							fXOrder2.Symbol = class2.string_1;
						}
						if (fXOrder.Side == ordSide.BUY)
						{
							fXOrder2.Side = ordSide.SELL;
							fXOrder2.RequestedPrice = Math.Round(gClass.double_4, class2.class587_0.brightTrioInstrument_0.Digits);
						}
						else
						{
							fXOrder2.Side = ordSide.BUY;
							fXOrder2.RequestedPrice = Math.Round(gClass.double_5, class2.class587_0.brightTrioInstrument_0.Digits);
						}
						if (num != num10)
						{
							fXOrder2.Volume = num10;
						}
						else
						{
							fXOrder2.Volume = fXOrder.Volume;
						}
						fXOrder2.Type = ordType.MARKET;
						fXOrder2.Slippage = 1000.0;
						fXOrder2.TimeSent = DateTime.Now;
						fXOrder.TimeSent = DateTime.Now;
						if (fXSession3 == SlowSession1)
						{
							class2.class587_0.brightTrioInstrument_0.ProcessingOrder1 = true;
							class2.class587_0.brightTrioInstrument_0.tempId1 = string.Empty;
						}
						else if (fXSession3 == SlowSession2)
						{
							class2.class587_0.brightTrioInstrument_0.ProcessingOrder2 = true;
							class2.class587_0.brightTrioInstrument_0.tempId2 = string.Empty;
						}
						else if (fXSession3 == SlowSession3)
						{
							class2.class587_0.brightTrioInstrument_0.ProcessingOrder3 = true;
							class2.class587_0.brightTrioInstrument_0.tempId3 = string.Empty;
						}
						if (num4 > 0 && flag2)
						{
							WriteLog(text2);
							method_13(fXSession3, fXOrder2, int_33, class2.class587_0.brightTrioInstrument_0, list4, fXOrder, num4);
						}
						else if (!(fXSession3.TradeSession as GInterface0).SendOrder(fXOrder2))
						{
							if (fXSession3 == SlowSession1)
							{
								class2.class587_0.brightTrioInstrument_0.ProcessingOrder1 = false;
								class2.class587_0.brightTrioInstrument_0.tempId1 = string.Empty;
							}
							else if (fXSession3 == SlowSession2)
							{
								class2.class587_0.brightTrioInstrument_0.ProcessingOrder2 = false;
								class2.class587_0.brightTrioInstrument_0.tempId2 = string.Empty;
							}
							else if (fXSession3 == SlowSession3)
							{
								class2.class587_0.brightTrioInstrument_0.ProcessingOrder3 = false;
								class2.class587_0.brightTrioInstrument_0.tempId3 = string.Empty;
							}
							WriteLog(Class439.smethod_0(-435367331));
						}
						else
						{
							list4.Add(fXOrder2);
							if (fXSession3 == SlowSession1)
							{
								class2.class587_0.brightTrioInstrument_0.tempId1 = fXOrder2.ClientOrderId;
							}
							else if (fXSession3 == SlowSession2)
							{
								class2.class587_0.brightTrioInstrument_0.tempId2 = fXOrder2.ClientOrderId;
							}
							else if (fXSession3 == SlowSession3)
							{
								class2.class587_0.brightTrioInstrument_0.tempId3 = fXOrder2.ClientOrderId;
							}
							fXOrder.ClientOrderId = fXOrder2.ClientOrderId;
							WriteLog(text2);
						}
						continue;
					}
					int num11 = Math.Abs((int)@class.brightTrioInstrument_0.MinProfit);
					int num12 = (int)@class.brightTrioInstrument_0.PipsForMinProfit;
					int num13 = (int)@class.brightTrioInstrument_0.TrailingStep;
					int num14 = (int)@class.brightTrioInstrument_0.StopLoss;
					int num15 = (int)@class.brightTrioInstrument_0.TakeProfit;
					if (int_33 == 2 && @class.brightTrioInstrument_0.StopLoss2 > 0.0)
					{
						num14 = (int)@class.brightTrioInstrument_0.StopLoss2;
					}
					if (int_33 == 2 && @class.brightTrioInstrument_0.TakeProfit2 > 0.0)
					{
						num15 = (int)@class.brightTrioInstrument_0.TakeProfit2;
					}
					if (int_33 == 3 && @class.brightTrioInstrument_0.StopLoss3 > 0.0)
					{
						num14 = (int)@class.brightTrioInstrument_0.StopLoss3;
					}
					if (int_33 == 3 && @class.brightTrioInstrument_0.TakeProfit3 > 0.0)
					{
						num15 = (int)@class.brightTrioInstrument_0.TakeProfit3;
					}
					if (@class.brightTrioInstrument_0.TrailingUnits == Class439.smethod_0(-435355256))
					{
						num13 = (int)num8 * num13 / 100;
					}
					double num16 = 0.0;
					double num17 = 0.0;
					if (num14 > 0 && fXOrder.HiddenStopLoss < num5)
					{
						num16 = (fXOrder.HiddenStopLoss = ((fXOrder.Side != 0) ? (fXOrder.FillPrice + (double)num14 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits)) : (fXOrder.FillPrice - (double)num14 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits))));
						WriteLog(Class439.smethod_0(-435370543) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370573) + num16.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435370599) + num7.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits));
					}
					if (num15 > 0 && fXOrder.HiddenTakeProfit < num5)
					{
						num17 = (fXOrder.HiddenTakeProfit = ((fXOrder.Side != 0) ? (fXOrder.FillPrice - (double)num15 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits)) : (fXOrder.FillPrice + (double)num15 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits))));
						WriteLog(Class439.smethod_0(-435370656) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370573) + num17.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435370599) + num7.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits));
					}
					if (fXOrder.HiddenStopLoss > num5 && num13 > 0 && fXOrder.Side == ordSide.BUY && num8 >= (double)num12 && num8 > (double)fXOrder.MaxProfit && num7 > fXOrder.FillPrice + (double)num11 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits) && fXOrder.HiddenStopLoss < num7 - (double)num13 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits))
					{
						fXOrder.HiddenStopLoss = num7 - (double)num13 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits);
						fXOrder.MaxProfit = (int)num8;
						WriteLog(Class439.smethod_0(-435370686) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435370703) + num7.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits));
					}
					if (fXOrder.HiddenStopLoss > num5 && num13 > 0 && fXOrder.Side == ordSide.SELL && num8 >= (double)num12 && num8 > (double)fXOrder.MaxProfit && num7 < fXOrder.FillPrice - (double)num11 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits) && fXOrder.HiddenStopLoss > num7 + (double)num13 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits))
					{
						fXOrder.HiddenStopLoss = num7 + (double)num13 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits);
						fXOrder.MaxProfit = (int)num8;
						WriteLog(Class439.smethod_0(-435370686) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435370703) + num7.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits));
					}
					if (num11 > 0 && num13 == 0 && fXOrder.Side == ordSide.BUY && num8 >= (double)num12 && num8 >= (double)num11 && fXOrder.HiddenStopLoss != fXOrder.FillPrice + (double)num11 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits))
					{
						fXOrder.HiddenStopLoss = fXOrder.FillPrice + (double)num11 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435370761) + num7.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits));
					}
					if (num11 > 0 && num13 == 0 && fXOrder.Side == ordSide.SELL && num8 >= (double)num12 && num8 >= (double)num11 && fXOrder.HiddenStopLoss != fXOrder.FillPrice - (double)num11 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits))
					{
						fXOrder.HiddenStopLoss = fXOrder.FillPrice - (double)num11 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435370761) + num7.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits));
					}
					if (@class.brightTrioInstrument_0.MinProfit < 0.0 && fXOrder.Side == ordSide.BUY && num8 >= (double)num12 && num8 >= (double)num11 && fXOrder.HiddenStopLoss < fXOrder.FillPrice + (double)num11 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits))
					{
						fXOrder.HiddenStopLoss = fXOrder.FillPrice + (double)num11 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435370761) + num7.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits));
					}
					if (@class.brightTrioInstrument_0.MinProfit < 0.0 && fXOrder.Side == ordSide.SELL && num8 >= (double)num12 && num8 >= (double)num11 && fXOrder.HiddenStopLoss > fXOrder.FillPrice - (double)num11 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits))
					{
						fXOrder.HiddenStopLoss = fXOrder.FillPrice - (double)num11 * Math.Pow(10.0, -@class.brightTrioInstrument_0.Digits);
						WriteLog(Class439.smethod_0(-435370729) + fXOrder.ExchangeOrderId.ToString() + Class439.smethod_0(-435373624) + fXOrder.Symbol + Class439.smethod_0(-435370715) + fXOrder.HiddenStopLoss.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits) + Class439.smethod_0(-435370761) + num7.ToString(Class439.smethod_0(-435409133) + @class.brightTrioInstrument_0.Digits));
					}
				}
			}
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435370837) + ex.Message);
		}
	}

	private void method_13(FXSession fxsession_0, FXOrder fxorder_0, int int_33, BrightTrioInstrument brightTrioInstrument_0, List<FXOrder> list_1, FXOrder fxorder_1, int int_34)
	{
		Class581 @class = new Class581();
		@class.fxorder_0 = fxorder_1;
		@class.int_0 = int_34;
		@class.fxsession_0 = fxsession_0;
		@class.fxorder_1 = fxorder_0;
		@class.brightTrioStrategy_0 = this;
		@class.brightTrioInstrument_0 = brightTrioInstrument_0;
		@class.list_0 = list_1;
		new Thread(@class.method_0).Start();
	}

	public void OnFastNewQuote(GClass47 Symbol)
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0 || (SlowSession3.QuotesSession as GInterface0).Status != 0)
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
			if (Math.Abs(lstInstruments[i].CurrAsk3) > 1E-05 && Math.Abs(lstInstruments[i].CurrBid3) > 1E-05)
			{
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.Standard.ToString())
				{
					lstInstruments[i].CurrBuyDiff3 = (Symbol.double_5 - lstInstruments[i].CurrAsk3) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff3 = (lstInstruments[i].CurrBid3 - Symbol.double_4) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.Reversed.ToString())
				{
					lstInstruments[i].CurrBuyDiff3 = (Symbol.double_4 - lstInstruments[i].CurrBid3) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff3 = (lstInstruments[i].CurrAsk3 - Symbol.double_5) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				if (lstInstruments[i].CalcMethod == DiffCalcMethod.SpreadCorrected.ToString())
				{
					lstInstruments[i].CurrBuyDiff3 = (Symbol.double_4 - lstInstruments[i].CurrAsk3) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff3 = (lstInstruments[i].CurrBid3 - Symbol.double_5) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				if (lstInstruments[i].IncludeSpreadInDiffCalc)
				{
					lstInstruments[i].CurrBuyDiff3 -= (lstInstruments[i].CurrAsk3 - lstInstruments[i].CurrBid3) / Math.Pow(10.0, -lstInstruments[i].Digits);
					lstInstruments[i].CurrSellDiff3 -= (lstInstruments[i].CurrAsk3 - lstInstruments[i].CurrBid3) / Math.Pow(10.0, -lstInstruments[i].Digits);
				}
				lstInstruments[i].CurrBuyDiff3 -= lstInstruments[i].SlowAskOffset3;
				lstInstruments[i].CurrSellDiff3 += lstInstruments[i].SlowBidOffset3;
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
			if (lstInstruments[i].CurrBuyDiff3 > lstInstruments[i].MaxDiff3)
			{
				lstInstruments[i].MaxDiff3 = lstInstruments[i].CurrBuyDiff3;
			}
			if (lstInstruments[i].CurrSellDiff3 > lstInstruments[i].MaxDiff3)
			{
				lstInstruments[i].MaxDiff3 = lstInstruments[i].CurrSellDiff3;
			}
			if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast1).TotalMinutes > (double)OffsetCalcPeriod)
			{
				lstInstruments[i].TicksFast1.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
			}
			if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast2).TotalMinutes > (double)OffsetCalcPeriod)
			{
				lstInstruments[i].TicksFast2.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
			}
			if (lstInstruments[i].Enabled && lstInstruments[i].OffsetCalc && (DateTime.Now - lstInstruments[i].OffsetCalcTimeLast3).TotalMinutes > (double)OffsetCalcPeriod)
			{
				lstInstruments[i].TicksFast3.Add(new Tick(DateTime.Now, Symbol.double_4, Symbol.double_5));
			}
			if (enabled)
			{
				method_14(lstInstruments[i], Symbol.double_4, Symbol.double_5, 0);
				method_14(lstInstruments[i], Symbol.double_4, Symbol.double_5, 1);
				method_14(lstInstruments[i], Symbol.double_4, Symbol.double_5, 2);
			}
		}
	}

	private void method_14(BrightTrioInstrument brightTrioInstrument_0, double double_2, double double_3, int int_33)
	{
		if ((SlowSession1.QuotesSession as GInterface0).Status != 0 || (SlowSession2.QuotesSession as GInterface0).Status != 0 || (SlowSession3.QuotesSession as GInterface0).Status != 0 || !brightTrioInstrument_0.Enabled || brightTrioInstrument_0.CloseAll || brightTrioInstrument_0.Comment == string.Empty || (brightTrioInstrument_0.MaxSpreadFast >= 0.0 && brightTrioInstrument_0.CurrSpreadFast >= brightTrioInstrument_0.MaxSpreadFast) || (brightTrioInstrument_0.MaxSpreadSlow >= 0.0 && brightTrioInstrument_0.CurrSpreadSlow1 > brightTrioInstrument_0.MaxSpreadSlow) || (brightTrioInstrument_0.MaxSpreadSlow >= 0.0 && brightTrioInstrument_0.CurrSpreadSlow2 > brightTrioInstrument_0.MaxSpreadSlow) || (brightTrioInstrument_0.MaxSpreadSlow >= 0.0 && brightTrioInstrument_0.CurrSpreadSlow3 > brightTrioInstrument_0.MaxSpreadSlow) || (TradePause > 0 && (DateTime.Now - orderLastSentTime1).TotalSeconds < (double)TradePause) || (TradePause > 0 && (DateTime.Now - orderLastSentTime2).TotalSeconds < (double)TradePause) || (TradePause > 0 && (DateTime.Now - orderLastSentTime3).TotalSeconds < (double)TradePause) || (SlowSession1.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession1.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession1.AllowedTradeInterval) || (SlowSession2.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession2.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession2.AllowedTradeInterval) || (SlowSession3.AllowedTradeInterval > 0 && (DateTime.Now - (SlowSession3.TradeSession as GInterface0).LastOrderSendTime).TotalSeconds < (double)SlowSession3.AllowedTradeInterval) || (brightTrioInstrument_0.OffsetCalc && !brightTrioInstrument_0.OffsetsetsRecalculated))
		{
			return;
		}
		if (int_33 == 0)
		{
			if (brightTrioInstrument_0.MinSpreadSlow1 > 0.0 && brightTrioInstrument_0.CurrSpreadSlow1 < brightTrioInstrument_0.MinSpreadSlow1)
			{
				return;
			}
			if (brightTrioInstrument_0.MinSpreadSlow1 < 0.0)
			{
				double num = brightTrioInstrument_0.spreads1.Average();
				if (brightTrioInstrument_0.CurrSpreadSlow1 < num + brightTrioInstrument_0.MinSpreadSlow1)
				{
					return;
				}
			}
			if (!AllowOpenOnArb1 && !AllowCloseOnArb1)
			{
				return;
			}
		}
		if (int_33 == 1)
		{
			if (brightTrioInstrument_0.MinSpreadSlow2 > 0.0 && brightTrioInstrument_0.CurrSpreadSlow2 < brightTrioInstrument_0.MinSpreadSlow2)
			{
				return;
			}
			if (brightTrioInstrument_0.MinSpreadSlow2 < 0.0)
			{
				double num2 = brightTrioInstrument_0.spreads2.Average();
				if (brightTrioInstrument_0.CurrSpreadSlow2 < num2 + brightTrioInstrument_0.MinSpreadSlow2)
				{
					return;
				}
			}
			if (!AllowOpenOnArb2 && !AllowCloseOnArb2)
			{
				return;
			}
		}
		if (int_33 == 2)
		{
			if (brightTrioInstrument_0.MinSpreadSlow3 > 0.0 && brightTrioInstrument_0.CurrSpreadSlow3 < brightTrioInstrument_0.MinSpreadSlow3)
			{
				return;
			}
			if (brightTrioInstrument_0.MinSpreadSlow3 < 0.0)
			{
				double num3 = brightTrioInstrument_0.spreads3.Average();
				if (brightTrioInstrument_0.CurrSpreadSlow3 < num3 + brightTrioInstrument_0.MinSpreadSlow3)
				{
					return;
				}
			}
			if (!AllowOpenOnArb3 && !AllowCloseOnArb3)
			{
				return;
			}
		}
		try
		{
			Class577 @class = new Class577();
			FXSession fXSession = null;
			List<FXOrder> list = null;
			List<FXOrder> list2 = null;
			List<FXOrder> list3 = null;
			if ((DateTime.Now - brightTrioInstrument_0.lastTickReceiveTime1).TotalSeconds > 30.0 || (DateTime.Now - brightTrioInstrument_0.lastTickReceiveTime2).TotalSeconds > 30.0 || !((DateTime.Now - brightTrioInstrument_0.lastTickReceiveTime3).TotalSeconds <= 30.0))
			{
				return;
			}
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			@class.string_0 = string.Empty;
			@class.string_2 = string.Empty;
			@class.string_3 = string.Empty;
			@class.string_1 = string.Empty;
			string text = string.Empty;
			bool flag = false;
			string text2 = Class439.smethod_0(-435410784);
			bool flag2 = false;
			bool flag3 = true;
			bool flag4 = true;
			double num7 = 1000.0;
			int num8 = 0;
			double num9;
			double num10;
			double num11;
			double num12;
			double num13;
			double num14;
			double num15;
			double num16;
			double volume;
			switch (int_33)
			{
			case 0:
			{
				fXSession = SlowSession1;
				list = lstOpenedOrders1;
				list2 = lstOpenedOrders2;
				list3 = lstOpenedOrders3;
				num7 = brightTrioInstrument_0.DiffToOpen1;
				num9 = brightTrioInstrument_0.CurrBuyDiff1;
				num10 = brightTrioInstrument_0.CurrSellDiff1;
				num11 = brightTrioInstrument_0.CurrBid1;
				num12 = brightTrioInstrument_0.CurrAsk1;
				num5 = brightTrioInstrument_0.CurrBid1;
				num6 = brightTrioInstrument_0.CurrAsk1;
				num13 = brightTrioInstrument_0.CurrSpreadSlow1;
				@class.string_0 = GetTradingNameForInstrument(brightTrioInstrument_0, suffix1, MappingList1, useSlash1);
				@class.string_2 = GetTradingNameForInstrument(brightTrioInstrument_0, suffix2, MappingList2, useSlash2);
				@class.string_3 = GetTradingNameForInstrument(brightTrioInstrument_0, suffix3, MappingList3, useSlash3);
				GClass47 symbolByName2 = (SlowSession1.QuotesSession as GInterface0).GetSymbolByName(@class.string_0);
				if (symbolByName2 != null)
				{
					num5 = symbolByName2.double_4;
					num6 = symbolByName2.double_5;
				}
				num14 = brightTrioInstrument_0.SlowBidOffset1;
				num15 = brightTrioInstrument_0.SlowAskOffset1;
				num16 = brightTrioInstrument_0.Slippage1;
				@class.string_1 = brightTrioInstrument_0.Comment;
				volume = brightTrioInstrument_0.Lots1;
				_ = brightTrioInstrument_0.Lots2;
				flag = OpenWithLimitOrders1;
				_ = CloseWithLimitOrders1;
				text2 = LimitOrdersTypeOpen1;
				_ = LimitOrdersTypeClose1;
				flag2 = CloseWithSL1;
				flag3 = AllowOpenOnArb1;
				flag4 = AllowCloseOnArb1;
				num8 = MaxDelay1;
				break;
			}
			case 1:
			{
				fXSession = SlowSession2;
				list = lstOpenedOrders2;
				list2 = lstOpenedOrders1;
				list3 = lstOpenedOrders3;
				num7 = brightTrioInstrument_0.DiffToOpen2;
				num9 = brightTrioInstrument_0.CurrBuyDiff2;
				num10 = brightTrioInstrument_0.CurrSellDiff2;
				num11 = brightTrioInstrument_0.CurrBid2;
				num12 = brightTrioInstrument_0.CurrAsk2;
				num5 = brightTrioInstrument_0.CurrBid2;
				num6 = brightTrioInstrument_0.CurrAsk2;
				num13 = brightTrioInstrument_0.CurrSpreadSlow2;
				@class.string_0 = GetTradingNameForInstrument(brightTrioInstrument_0, suffix2, MappingList2, useSlash2);
				@class.string_2 = GetTradingNameForInstrument(brightTrioInstrument_0, suffix1, MappingList1, useSlash1);
				@class.string_3 = GetTradingNameForInstrument(brightTrioInstrument_0, suffix3, MappingList3, useSlash3);
				GClass47 symbolByName3 = (SlowSession2.QuotesSession as GInterface0).GetSymbolByName(@class.string_0);
				if (symbolByName3 != null)
				{
					num5 = symbolByName3.double_4;
					num6 = symbolByName3.double_5;
				}
				num14 = brightTrioInstrument_0.SlowBidOffset2;
				num15 = brightTrioInstrument_0.SlowAskOffset2;
				num16 = brightTrioInstrument_0.Slippage2;
				@class.string_1 = brightTrioInstrument_0.Comment;
				volume = brightTrioInstrument_0.Lots2;
				_ = brightTrioInstrument_0.Lots1;
				flag = OpenWithLimitOrders2;
				_ = CloseWithLimitOrders2;
				text2 = LimitOrdersTypeOpen2;
				_ = LimitOrdersTypeClose2;
				flag2 = CloseWithSL2;
				flag3 = AllowOpenOnArb2;
				flag4 = AllowCloseOnArb2;
				num8 = MaxDelay2;
				break;
			}
			default:
			{
				fXSession = SlowSession3;
				list = lstOpenedOrders3;
				list2 = lstOpenedOrders1;
				list3 = lstOpenedOrders2;
				num7 = brightTrioInstrument_0.DiffToOpen3;
				num9 = brightTrioInstrument_0.CurrBuyDiff3;
				num10 = brightTrioInstrument_0.CurrSellDiff3;
				num11 = brightTrioInstrument_0.CurrBid3;
				num12 = brightTrioInstrument_0.CurrAsk3;
				num5 = brightTrioInstrument_0.CurrBid3;
				num6 = brightTrioInstrument_0.CurrAsk3;
				num13 = brightTrioInstrument_0.CurrSpreadSlow3;
				@class.string_0 = GetTradingNameForInstrument(brightTrioInstrument_0, suffix3, MappingList3, useSlash3);
				@class.string_2 = GetTradingNameForInstrument(brightTrioInstrument_0, suffix1, MappingList1, useSlash1);
				@class.string_3 = GetTradingNameForInstrument(brightTrioInstrument_0, suffix2, MappingList2, useSlash2);
				GClass47 symbolByName = (SlowSession3.QuotesSession as GInterface0).GetSymbolByName(@class.string_0);
				if (symbolByName != null)
				{
					num5 = symbolByName.double_4;
					num6 = symbolByName.double_5;
				}
				num14 = brightTrioInstrument_0.SlowBidOffset3;
				num15 = brightTrioInstrument_0.SlowAskOffset3;
				num16 = brightTrioInstrument_0.Slippage3;
				@class.string_1 = brightTrioInstrument_0.Comment;
				volume = brightTrioInstrument_0.Lots3;
				_ = brightTrioInstrument_0.Lots1;
				flag = OpenWithLimitOrders3;
				_ = CloseWithLimitOrders3;
				text2 = LimitOrdersTypeOpen3;
				_ = LimitOrdersTypeClose3;
				flag2 = CloseWithSL3;
				flag3 = AllowOpenOnArb3;
				flag4 = AllowCloseOnArb3;
				num8 = MaxDelay3;
				break;
			}
			}
			if (!IsTradingPeriod(TimeToStartTrade, TimeToStopTrade))
			{
				return;
			}
			if (UseNewsFilter)
			{
				string text3 = ((brightTrioInstrument_0.TradingName != string.Empty) ? brightTrioInstrument_0.TradingName : brightTrioInstrument_0.Name);
				if ((NewsAction == 0 && !(Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(text3)) || (NewsAction == 1 && (Application.OpenForms[Class439.smethod_0(-435360140)] as global::MainForm).method_32(text3)))
				{
					return;
				}
			}
			if (brightTrioInstrument_0.ProcessingOrder1 || brightTrioInstrument_0.ProcessingOrder2 || brightTrioInstrument_0.ProcessingOrder3 || brightTrioInstrument_0.tempId1 != string.Empty || brightTrioInstrument_0.tempId2 != string.Empty || brightTrioInstrument_0.tempId3 != string.Empty)
			{
				return;
			}
			bool flag5 = false;
			double num17 = 0.0;
			if (num9 > num7)
			{
				text = Class439.smethod_0(-435419836);
				flag5 = true;
				num4 = num9;
				num17 = num6;
			}
			if (num10 > num7)
			{
				text = Class439.smethod_0(-435419822);
				flag5 = true;
				num4 = num10;
				num17 = num5;
			}
			if (int_33 == 0 && num9 < 0.0 && num10 < 0.0)
			{
				brightTrioInstrument_0.lastNegativeTime1 = DateTime.Now;
			}
			if (int_33 == 1 && num9 < 0.0 && num10 < 0.0)
			{
				brightTrioInstrument_0.lastNegativeTime2 = DateTime.Now;
			}
			if (int_33 == 2 && num9 < 0.0 && num10 < 0.0)
			{
				brightTrioInstrument_0.lastNegativeTime3 = DateTime.Now;
			}
			if ((Math.Abs(brightTrioInstrument_0.DiffLimit) > 0 && num4 >= (double)brightTrioInstrument_0.DiffLimit) || !flag5 || (num8 > 0 && ((int_33 == 0 && (DateTime.Now - brightTrioInstrument_0.lastNegativeTime1).TotalMilliseconds > (double)num8) || (int_33 == 1 && (DateTime.Now - brightTrioInstrument_0.lastNegativeTime2).TotalMilliseconds > (double)num8))))
			{
				return;
			}
			_ = DateTime.Now;
			string text4 = Class439.smethod_0(-435373624) + fXSession.SessionName + Class439.smethod_0(-435364357) + text + Class439.smethod_0(-435370020) + num4.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435406984) + num7.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370077) + brightTrioInstrument_0.Name + Class439.smethod_0(-435406984) + brightTrioInstrument_0.Comment + Class439.smethod_0(-435370097) + brightTrioInstrument_0.CurrSpreadFast.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + num13.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435370134) + double_2.ToString(Class439.smethod_0(-435409133) + brightTrioInstrument_0.Digits) + Class439.smethod_0(-435412735) + num11.ToString(Class439.smethod_0(-435409133) + brightTrioInstrument_0.Digits) + Class439.smethod_0(-435370115) + double_3.ToString(Class439.smethod_0(-435409133) + brightTrioInstrument_0.Digits) + Class439.smethod_0(-435412735) + num12.ToString(Class439.smethod_0(-435409133) + brightTrioInstrument_0.Digits) + Class439.smethod_0(-435370172) + num14.ToString(Class439.smethod_0(-435367051)) + Class439.smethod_0(-435412735) + num15.ToString(Class439.smethod_0(-435367051));
			int num18 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				if (GClass86.smethod_2(list[i].Comment, @class.string_1) && list[i].Symbol == @class.string_0)
				{
					num18++;
				}
			}
			for (int j = 0; j < list2.Count; j++)
			{
				if (GClass86.smethod_2(list2[j].Comment, @class.string_1) && list2[j].Symbol == @class.string_2)
				{
					num18++;
				}
			}
			for (int k = 0; k < list3.Count; k++)
			{
				if (GClass86.smethod_2(list3[k].Comment, @class.string_1) && list3[k].Symbol == @class.string_3)
				{
					num18++;
				}
			}
			if ((num18 != 0 && num18 != 2) || (PauseBtwArbOrders > 0 && (DateTime.Now - OrderSentTime).TotalSeconds < (double)PauseBtwArbOrders) || list.Exists(@class.method_0) || list2.Exists(@class.method_1) || list3.Exists(@class.method_2))
			{
				return;
			}
			if (num18 == 2)
			{
				Class589 class2 = new Class589();
				class2.class577_0 = @class;
				if (!flag4)
				{
					return;
				}
				class2.ordSide_0 = ((text == Class439.smethod_0(-435419836)) ? ordSide.SELL : ordSide.BUY);
				FXOrder fXOrder = list.FirstOrDefault(class2.method_0);
				if (fXOrder == null || fXOrder.IsVirtual || fXOrder.ClientOrderId != string.Empty || fXOrder.HiddenStopLoss > 0.01 || (MinOrdLifetime > 0 && (DateTime.Now - fXOrder.CreationDate).TotalSeconds < (double)MinOrdLifetime))
				{
					return;
				}
				if (brightTrioInstrument_0.MinPips > 0)
				{
					double value = ((fXOrder.Side != 0) ? ((fXOrder.FillPrice - num6) / Math.Pow(10.0, -brightTrioInstrument_0.Digits)) : ((num5 - fXOrder.FillPrice) / Math.Pow(10.0, -brightTrioInstrument_0.Digits)));
					if (Math.Abs(value) < (double)brightTrioInstrument_0.MinPips)
					{
						return;
					}
				}
				fXOrder.Manual = false;
				switch (int_33)
				{
				case 0:
					brightTrioInstrument_0.ProcessingOrder1 = true;
					break;
				case 1:
					brightTrioInstrument_0.ProcessingOrder2 = true;
					break;
				case 2:
					brightTrioInstrument_0.ProcessingOrder3 = true;
					break;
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
				double num19 = num16 * Math.Pow(10.0, -brightTrioInstrument_0.Digits);
				if (fXSession.quoteConnectionType == SessionType.MT4)
				{
					num19 = 0.0;
				}
				fXOrder2.RequestedPrice = num17;
				if (flag)
				{
					fXOrder2.Type = ordType.LIMIT;
					fXOrder2.TimeInForce = ordTimeInForce.FOK;
					if (fXOrder2.Side == ordSide.BUY)
					{
						fXOrder2.LimitPrice = num17 + num19;
					}
					else
					{
						fXOrder2.LimitPrice = num17 - num19;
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
				fXOrder2.Slippage = num16;
				fXOrder2.CreationDate = DateTime.Now;
				fXOrder.TimeSent = DateTime.Now;
				OrderSentTime = DateTime.Now;
				int tickCount = Environment.TickCount;
				if (!flag2)
				{
					if (!(fXSession.TradeSession as GInterface0).CloseOrder(fXOrder2))
					{
						fXOrder.ClientOrderId = string.Empty;
						switch (int_33)
						{
						case 0:
							brightTrioInstrument_0.ProcessingOrder1 = false;
							break;
						case 1:
							brightTrioInstrument_0.ProcessingOrder2 = false;
							break;
						case 2:
							brightTrioInstrument_0.ProcessingOrder3 = false;
							break;
						}
						WriteLog(Class439.smethod_0(-435367331));
					}
					else
					{
						fXOrder.ClientOrderId = fXOrder2.ClientOrderId;
						switch (int_33)
						{
						case 0:
							orderLastSentTime1 = DateTime.Now;
							lstOrdersSent1.Add(fXOrder2);
							brightTrioInstrument_0.tempId1 = fXOrder2.ClientOrderId;
							break;
						case 1:
							orderLastSentTime2 = DateTime.Now;
							lstOrdersSent2.Add(fXOrder2);
							brightTrioInstrument_0.tempId2 = fXOrder2.ClientOrderId;
							break;
						case 2:
							orderLastSentTime3 = DateTime.Now;
							lstOrdersSent3.Add(fXOrder2);
							brightTrioInstrument_0.tempId3 = fXOrder2.ClientOrderId;
							break;
						}
					}
				}
				else
				{
					if (fXSession.quoteConnectionType != SessionType.MT4)
					{
						return;
					}
					double double_4 = Math.Round(num5 - num16 * Math.Pow(10.0, -brightTrioInstrument_0.Digits), brightTrioInstrument_0.Digits);
					if (text == Class439.smethod_0(-435419836))
					{
						double_4 = Math.Round(num6 + num16 * Math.Pow(10.0, -brightTrioInstrument_0.Digits), brightTrioInstrument_0.Digits);
					}
					(fXSession.TradeSession as GClass28).method_6(fXOrder, double_4);
					switch (int_33)
					{
					case 0:
						brightTrioInstrument_0.tempId1 = fXOrder.ClientOrderId;
						if (fXOrder.ClientOrderId != string.Empty)
						{
							lstOrdersSent1.Add(new FXOrder(fXOrder));
						}
						break;
					case 1:
						brightTrioInstrument_0.tempId2 = fXOrder.ClientOrderId;
						if (fXOrder.ClientOrderId != string.Empty)
						{
							lstOrdersSent2.Add(new FXOrder(fXOrder));
						}
						break;
					case 2:
						brightTrioInstrument_0.tempId3 = fXOrder.ClientOrderId;
						if (fXOrder.ClientOrderId != string.Empty)
						{
							lstOrdersSent3.Add(new FXOrder(fXOrder));
						}
						break;
					}
				}
				int num20 = Environment.TickCount - tickCount;
				WriteLog(text4 + Class439.smethod_0(-435370196) + num20 + Class439.smethod_0(-435380512));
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
				if (brightTrioInstrument_0.initialSide != Class439.smethod_0(-435340194) && ((int_33 == 0 && ((fXOrder3.Side == ordSide.BUY && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348045) && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348093)) || (fXOrder3.Side == ordSide.SELL && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348077) && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348109)))) || (int_33 == 1 && ((fXOrder3.Side == ordSide.BUY && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348077) && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348125)) || (fXOrder3.Side == ordSide.SELL && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348045) && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348157)))) || (int_33 == 2 && ((fXOrder3.Side == ordSide.BUY && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348109) && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348157)) || (fXOrder3.Side == ordSide.SELL && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348093) && brightTrioInstrument_0.initialSide != Class439.smethod_0(-435348125))))))
				{
					return;
				}
				double num21 = num16 * Math.Pow(10.0, -brightTrioInstrument_0.Digits);
				if (fXSession.quoteConnectionType == SessionType.MT4)
				{
					num21 = 0.0;
				}
				fXOrder3.RequestedPrice = num17;
				if (flag)
				{
					fXOrder3.Type = ordType.LIMIT;
					fXOrder3.TimeInForce = ordTimeInForce.FOK;
					if (fXOrder3.Side == ordSide.BUY)
					{
						fXOrder3.LimitPrice = num17 + num21;
					}
					else
					{
						fXOrder3.LimitPrice = num17 - num21;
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
				fXOrder3.Slippage = num16;
				fXOrder3.CreationDate = DateTime.Now;
				switch (int_33)
				{
				case 0:
					brightTrioInstrument_0.ProcessingOrder1 = true;
					break;
				case 1:
					brightTrioInstrument_0.ProcessingOrder2 = true;
					break;
				case 2:
					brightTrioInstrument_0.ProcessingOrder3 = true;
					break;
				}
				OrderSentTime = DateTime.Now;
				int tickCount2 = Environment.TickCount;
				if (!(fXSession.TradeSession as GInterface0).SendOrder(fXOrder3))
				{
					switch (int_33)
					{
					case 0:
						brightTrioInstrument_0.ProcessingOrder1 = false;
						break;
					case 1:
						brightTrioInstrument_0.ProcessingOrder2 = false;
						break;
					case 2:
						brightTrioInstrument_0.ProcessingOrder3 = false;
						break;
					}
					WriteLog(Class439.smethod_0(-435367331));
				}
				else
				{
					switch (int_33)
					{
					case 0:
						orderLastSentTime1 = DateTime.Now;
						lstOrdersSent1.Add(fXOrder3);
						brightTrioInstrument_0.tempId1 = fXOrder3.ClientOrderId;
						break;
					case 1:
						orderLastSentTime2 = DateTime.Now;
						lstOrdersSent2.Add(fXOrder3);
						brightTrioInstrument_0.tempId2 = fXOrder3.ClientOrderId;
						break;
					case 2:
						orderLastSentTime3 = DateTime.Now;
						lstOrdersSent3.Add(fXOrder3);
						brightTrioInstrument_0.tempId3 = fXOrder3.ClientOrderId;
						break;
					}
				}
				int num22 = Environment.TickCount - tickCount2;
				WriteLog(text4 + Class439.smethod_0(-435370196) + num22 + Class439.smethod_0(-435380512));
			}
		}
		catch (Exception ex)
		{
			WriteLog(Class439.smethod_0(-435370192) + ex.Message);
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

	public bool AllConnected()
	{
		if (SlowSession1 != null && SlowSession1.QuotesSession != null && SlowSession1.TradeSession != null)
		{
			if (SlowSession2 != null && SlowSession2.QuotesSession != null && SlowSession2.TradeSession != null)
			{
				if (SlowSession3 != null && SlowSession3.QuotesSession != null && SlowSession3.TradeSession != null)
				{
					if ((SlowSession1.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession1.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession2.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession2.TradeSession as GInterface0).Status == ConnectionStatus.CONNECTED && (SlowSession3.QuotesSession as GInterface0).Status == ConnectionStatus.CONNECTED)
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
				BrightTrioInstrument brightTrioInstrument = new BrightTrioInstrument();
				brightTrioInstrument.ReadFromString(text);
				lstInstruments.Add(brightTrioInstrument);
			}
		}
	}

	private void method_15()
	{
		GClass30.smethod_12(label, ActivityLog, string.Empty, bool_0: true);
	}

	private void method_16()
	{
		for (int i = 0; i < lstInstruments.Count; i++)
		{
			string tradingNameForInstrument = GetTradingNameForInstrument(lstInstruments[i], suffix1, MappingList1, useSlash1);
			string tradingNameForInstrument2 = GetTradingNameForInstrument(lstInstruments[i], suffix2, MappingList2, useSlash2);
			GetTradingNameForInstrument(lstInstruments[i], suffix3, MappingList3, useSlash3);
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
			for (int l = 0; l < lstOpenedOrders3.Count; l++)
			{
				if (GClass86.smethod_2(lstOpenedOrders3[l].Comment, lstInstruments[i].Comment) && lstOpenedOrders3[l].Symbol == tradingNameForInstrument2)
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
